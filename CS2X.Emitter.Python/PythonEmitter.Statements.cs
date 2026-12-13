using System.Globalization;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.Python;

// Functions and their statements.
public sealed partial class PythonEmitter
{
    // ---------------------------------------------------------------------------------------------
    // Functions
    // ---------------------------------------------------------------------------------------------

    /// <summary>The state of the function that is being written.</summary>
    private sealed class FunctionState
    {
        public FunctionState(IRMethod method) => Method = method;

        public IRMethod Method { get; }

        public Dictionary<IRLocal, string> Locals { get; } = new();
        public Dictionary<IRParameter, string> Parameters { get; } = new();
        public HashSet<string> Names { get; } = new(StringComparer.Ordinal);

        /// <summary>Locals and parameters that are passed by reference somewhere: each lives in a list of one element.</summary>
        public HashSet<object> Held { get; } = new();

        /// <summary>The names of those lists.</summary>
        public Dictionary<object, string> Holders { get; } = new();

        /// <summary>Struct locals that take over the object of a new value instead of copying it into an object of their own.</summary>
        public HashSet<IRLocal> Adopting { get; } = new();

        /// <summary>
        /// Temporaries of a struct that is made field by field and then read once (a tuple literal),
        /// with the store that comes first. The temporary gets a new object at that store, each time
        /// it runs, so the value it makes is a new one: nothing else has its object.
        /// </summary>
        public Dictionary<IRLocal, IRAssignment> Made { get; } = new();

        /// <summary>
        /// The locals a lowered compound assignment, "++" or "--" takes its value from
        /// (IRCompoundWrite.Old, IRAssignedValue.Held): written once, where the write is, and
        /// read after it, so nothing that is evaluated later changes them.
        /// </summary>
        public HashSet<IRLocal> Settled { get; } = new();

        /// <summary>
        /// For a lowered compound assignment, "++" or "--" to a field of a struct that is itself
        /// in a field or an array element: the first assignment of the lowered form that reads
        /// or writes the place, and the two nodes that name the struct there (HoldStructPlace).
        /// </summary>
        public Dictionary<IRAssignment, (IRExpression First, IRExpression Second)> StructPlaces { get; } = new(ReferenceEqualityComparer.Instance);

        /// <summary>Nodes whose value is in a temporary already, and the name of that temporary.</summary>
        public Dictionary<IRExpression, string> Kept { get; } = new(ReferenceEqualityComparer.Instance);

        /// <summary>
        /// Locals of a lowered compound write that hold what a struct place is found with and are
        /// read only where the object of that struct is taken: what each holds is written there,
        /// and the assignment that fills it (<see cref="Skipped"/>) is not.
        /// </summary>
        public Dictionary<IRLocal, IRExpression> Inlined { get; } = new();

        public HashSet<IRExpression> Skipped { get; } = new(ReferenceEqualityComparer.Instance);

        /// <summary>The locals the code names.</summary>
        public HashSet<IRLocal> Used { get; } = new();

        /// <summary>The statics the function assigns: Python has to be told that they are not locals.</summary>
        public SortedSet<string> Globals { get; } = new(StringComparer.Ordinal);

        public int Temporaries;
        public int Catches;
        public bool HasGoto;

        /// <summary>The variable of the innermost catch clause, for "throw;".</summary>
        public string? Caught;

        /// <summary>What "break" of C# leaves, innermost last.</summary>
        public List<PTarget> Breaks { get; } = new();

        /// <summary>What "continue" of C# continues, innermost last.</summary>
        public List<PLoop> Continues { get; } = new();

        /// <summary>The lists of statements whose labels are blocks and loops (the lowered form of their jumps, <see cref="IRJumps"/>).</summary>
        public Dictionary<IReadOnlyList<IRStatement>, IRJumps> JumpLists { get; } = new(ReferenceEqualityComparer.Instance);

        /// <summary>The block or the loop of each such block and loop.</summary>
        public Dictionary<IRJumpBlock, PTarget> JumpTargets { get; } = new();

        /// <summary>The state variable and the loop of the parts of a list that is being written.</summary>
        public Dictionary<IRJumpStates, (string State, PLoop Loop)> JumpStates { get; } = new();

        /// <summary>The selector, the loop and the value that enters a section of a switch that a "goto case" runs again and that is being written.</summary>
        public Dictionary<IRSwitch, (string Selector, PLoop Loop, Func<IRSwitchSection, string> Entry)> Reentered { get; } = new();
    }

    private FunctionState _fn = null!;

    /// <summary>The name of the variable a function has when a jump of it leaves more than one loop.</summary>
    private const string JumpVariable = "_j";

    /// <summary>A variable of the function that the emitter needs. No name made from C# begins with "_".</summary>
    private string NewTemporary() => "_t" + (++_fn.Temporaries).ToString(CultureInfo.InvariantCulture);

    private string UniqueLocal(string name)
    {
        string candidate = PythonNames.Local(name);
        string result = candidate;
        int counter = 2;
        while (_names.IsGlobal(result) || !_fn.Names.Add(result)) result = candidate + "_" + (counter++).ToString(CultureInfo.InvariantCulture);
        return result;
    }

    /// <summary>
    /// Writes a method: a function of the file. One with a receiver takes it first, as "self",
    /// and a constructor returns it.
    /// </summary>
    private void WriteMethod(PythonWriter w, IRMethod method)
    {
        bool constructor = method.Kind == IRMethodKind.Constructor;
        IRType owner = method.DeclaringType;
        _fn = new FunctionState(method);
        FindLoweredWrites(method);
        Analyze(method);

        var parameters = new List<string>();
        if (method.HasThis) parameters.Add("self");
        foreach (IRParameter parameter in method.Parameters)
        {
            string name = UniqueLocal(parameter.Name);
            _fn.Parameters.Add(parameter, name);
            parameters.Add(name);
        }
        foreach (IRLocal local in method.Locals) _fn.Locals.Add(local, UniqueLocal(local.Name));
        foreach (object held in _fn.Held)
        {
            string name = held is IRLocal heldLocal ? _fn.Locals[heldLocal] : _fn.Parameters[(IRParameter)held];
            _fn.Holders.Add(held, UniqueLocal(name + "_h"));
        }

        var body = new PBlock();

        if (constructor) WriteFieldDefaults(method, body);
        WriteEntryChecks(method, body);
        foreach (IRJumps jumps in method.Jumps)
        {
            if (jumps.IsLowered && jumps.Statements != null) _fn.JumpLists.Add(jumps.Statements, jumps);
        }
        StatementList(method.Body!.Statements, body);
        if (constructor && !(body.Nodes.Count > 0 && body.Nodes[^1] is PJump { Kind: PJumpKind.Return })) body.Add(new PJump(PJumpKind.Return, "self", null));

        var code = new PythonCode(body, JumpVariable, method.DisplayName);
        w.Comment(method.DisplayName);
        w.Open($"def {_names.Method(method)}({string.Join(", ", parameters)})");
        if (_fn.Globals.Count > 0) w.Line("global " + string.Join(", ", _fn.Globals));

        foreach (IRParameter parameter in method.Parameters)
        {
            if (_fn.Held.Contains(parameter)) w.Line($"{_fn.Holders[parameter]} = [{_fn.Parameters[parameter]}]");
        }
        foreach (IRLocal local in method.Locals)
        {
            if (!_fn.Used.Contains(local)) continue;
            if (_fn.Held.Contains(local))
            {
                w.Line($"{_fn.Holders[local]} = [{ZeroText(local.Type)}]");
            }
            else if (local.Type.Kind == IRTypeKind.Struct && !_fn.Adopting.Contains(local) && !_fn.Made.ContainsKey(local))
            {
                // A struct local has one object for as long as the function runs, unless it takes the object of each value it is assigned.
                w.Line($"{_fn.Locals[local]} = {ZeroText(local.Type)}");
            }
        }
        if (code.UsesJumpVariable) w.Line($"{JumpVariable} = 0");
        code.Write(w);
        w.Close();
    }

    /// <summary>
    /// The fields a constructor starts with: an object of Python has no attribute until one is
    /// stored. Every field the class declares gets its default, a struct field its object. A
    /// field that the first statements of the constructor store a simple value into is left to
    /// them. The fields of a base class are those of its constructor, which this one calls.
    /// </summary>
    private void WriteFieldDefaults(IRMethod constructor, PBlock body)
    {
        IRType type = constructor.DeclaringType;
        if (type.Kind is not (IRTypeKind.Class or IRTypeKind.Struct) || !IsInstanceForm(type)) return;
        List<IRStatement> statements = constructor.Body!.Statements;

        // A constructor that begins with another one of the class leaves the fields to it.
        if (statements.Count > 0 && statements[0] is IRExpressionStatement { Expression: IRCall { Method: { Kind: IRMethodKind.Constructor } other, Instance: IRThis } }
            && ReferenceEquals(other.DeclaringType, type))
        {
            return;
        }

        static bool IsSimple(IRExpression value)
        {
            return value switch
            {
                IRLiteral => true,
                IRParameterReference { Parameter.IsByReference: false } => true,
                IRDefault => value.Type.Kind != IRTypeKind.Struct,
                IRCast { Kind: IRCastKind.Upcast } cast => IsSimple(cast.Operand),
                _ => false
            };
        }

        var stored = new HashSet<IRField>();
        foreach (IRStatement statement in statements)
        {
            if (statement is IRExpressionStatement { Expression: IRAssignment { Target: IRFieldAccess { Instance: IRThis, Field: var field }, Value: var value } }
                && field.Type.Kind != IRTypeKind.Struct && IsSimple(value))
            {
                stored.Add(field);
                continue;
            }
            break;
        }

        // The constructor of the base class is not called where the class has none: its fields are set here.
        bool callsBase = IRWalk.AllExpressions(constructor.Body).Any(expression =>
            expression is IRCall { Method: { Kind: IRMethodKind.Constructor } called, Instance: IRThis } && !ReferenceEquals(called.DeclaringType, type));
        for (IRType? current = type; current != null && IsInstanceForm(current); current = callsBase || type.Kind == IRTypeKind.Struct ? null : current.BaseType)
        {
            foreach (IRField field in current.Fields)
            {
                if (!stored.Contains(field)) body.Add($"self.{_names.Field(field)} = {ZeroText(field.Type)}");
            }
        }
    }

    /// <summary>
    /// What has to be known about the variables of a method before its code is written:
    ///
    ///  * which are passed by reference (and are not structs): they live in a list;
    ///  * which struct locals can take over the object of a new value. Such a local otherwise
    ///    has one object for as long as the function runs, and assigning copies into it. A local
    ///    that is only ever assigned new values (the result of a call, "new S(...)", default)
    ///    takes the object of each instead, and has none before. It cannot when something
    ///    refers to its object across an assignment (it is passed by reference), or when its
    ///    fields can be stored before it has an object (a local that is assigned field by field);
    ///  * which temporaries are a struct made field by field (FunctionState.Made).
    /// </summary>
    private void Analyze(IRMethod method)
    {
        var assigned = new HashSet<IRLocal>();
        var declared = new HashSet<IRLocal>();
        var fixedLocals = new HashSet<IRLocal>();
        var storedByField = new HashSet<IRLocal>();
        FindMade(method);

        void NoteAssignment(IRLocal local, IRExpression value)
        {
            if (local.Type.Kind != IRTypeKind.Struct) return;
            assigned.Add(local);
            if (!IsFresh(value)) fixedLocals.Add(local);
        }

        void NoteFieldStore(IRExpression target)
        {
            target = StripSequences(target);
            if (target is IRFieldAccess { Instance: not null } && IRWalk.Root(target) is IRLocal local) storedByField.Add(local);
        }

        void NoteArguments(IRMethod target, IReadOnlyList<IRExpression> arguments)
        {
            for (int i = 0; i < arguments.Count && i < target.Parameters.Count; i++)
            {
                IRParameter parameter = target.Parameters[i];
                if (!parameter.IsByReference) continue;
                IRExpression argument = StripSequences(arguments[i]);
                if (parameter.Type.Kind == IRTypeKind.Struct)
                {
                    if (IRWalk.Root(argument) is IRLocal local) fixedLocals.Add(local);
                }
                else if (!IsHolder(parameter))
                {
                    // "in" of something that is no struct: passed by value.
                }
                else if (argument is IRLocalReference reference)
                {
                    _fn.Held.Add(reference.Local);
                }
                else if (argument is IRParameterReference { Parameter.IsByReference: false } byValue)
                {
                    _fn.Held.Add(byValue.Parameter);
                }
                else if (IRWalk.Root(argument) is IRLocal root)
                {
                    // A field of the local's value is passed: it is written back into the object the local has now.
                    fixedLocals.Add(root);
                }
            }
        }

        foreach (IRStatement statement in IRWalk.StatementsAndSelf(method.Body))
        {
            switch (statement)
            {
                case IRGoto:
                    _fn.HasGoto = true;
                    break;
                case IRLocalDeclaration { Initializer: { } initializer } declaration:
                    declared.Add(declaration.Local);
                    NoteAssignment(declaration.Local, initializer);
                    break;
                case IRSwitch switchStatement:
                    // A local declared in one section is in scope in the others, where its declaration has not run.
                    foreach (IRSwitchSection section in switchStatement.Sections)
                    {
                        foreach (IRStatement child in section.Body)
                        {
                            if (child is IRLocalDeclaration declaration) fixedLocals.Add(declaration.Local);
                        }
                    }
                    break;
            }
        }

        foreach (IRExpression expression in IRWalk.AllExpressions(method.Body))
        {
            switch (expression)
            {
                case IRAssignment assignment:
                    if (StripSequences(assignment.Target) is IRLocalReference target) NoteAssignment(target.Local, assignment.Value);
                    else NoteFieldStore(assignment.Target);
                    break;
                case IRCompoundAssignment compound:
                    NoteFieldStore(compound.Target);
                    break;
                case IRIncrement increment:
                    NoteFieldStore(increment.Target);
                    break;
                case IRCall call:
                    NoteArguments(call.Method, call.Arguments);
                    if (call.Instance != null && call.Method.DeclaringType.Kind == IRTypeKind.Struct && IRWalk.Root(call.Instance) is IRLocal receiver)
                    {
                        // "s.M(s = ...)": the method runs on the object the local had before.
                        foreach (IRExpression argument in call.Arguments)
                        {
                            if (IRWalk.Writes(argument, receiver)) fixedLocals.Add(receiver);
                        }
                    }
                    break;
                case IRNewObject { Constructor: { } constructor } creation:
                    NoteArguments(constructor, creation.Arguments);
                    break;
            }
        }

        // A temporary that something refers to after all is an ordinary local.
        foreach (IRLocal local in _fn.Made.Keys.Where(local => fixedLocals.Contains(local) || assigned.Contains(local) || _fn.Held.Contains(local)).ToList()) _fn.Made.Remove(local);

        foreach (IRLocal local in assigned)
        {
            if (fixedLocals.Contains(local)) continue;
            if (storedByField.Contains(local) && !declared.Contains(local) && !local.IsTemporary) continue;
            _fn.Adopting.Add(local);
        }
    }

    /// <summary>
    /// The temporaries of a tuple literal: a struct temporary that the code names once for each
    /// of its fields, as the target of a store, and once more, as the value of the expression
    /// that made it. Without this each would have an object from the start of the function to
    /// its end, whether the literal is reached or not, and the value would be copied out of it.
    /// </summary>
    private void FindMade(IRMethod method)
    {
        var references = new Dictionary<IRLocal, int>();
        var stores = new Dictionary<IRLocal, List<IRAssignment>>();
        var values = new HashSet<IRLocal>();
        foreach (IRExpression expression in IRWalk.AllExpressions(method.Body))
        {
            switch (expression)
            {
                case IRLocalReference { Local: { IsTemporary: true, Type.Kind: IRTypeKind.Struct } local }:
                    references[local] = references.GetValueOrDefault(local) + 1;
                    break;
                case IRAssignment { Target: IRFieldAccess { Instance: IRLocalReference { Local: { IsTemporary: true, Type.Kind: IRTypeKind.Struct } local } } } store:
                    if (!stores.TryGetValue(local, out List<IRAssignment>? list)) stores.Add(local, list = new List<IRAssignment>());
                    list.Add(store);
                    break;
                case IRSequence { Value: IRLocalReference { Local: { IsTemporary: true, Type.Kind: IRTypeKind.Struct } local } }:
                    values.Add(local);
                    break;
            }
        }

        foreach ((IRLocal local, List<IRAssignment> list) in stores)
        {
            int fields = local.Type.Fields.Count(field => !field.IsStatic);
            if (list.Count != fields || references[local] != fields + 1 || !values.Contains(local)) continue;
            if (list.Select(store => ((IRFieldAccess)store.Target).Field).Distinct().Count() != fields) continue;
            _fn.Made.Add(local, list[0]);
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Statements
    // ---------------------------------------------------------------------------------------------

    private void Body(IRStatement statement, PBlock block)
    {
        if (statement is IRBlock nested) StatementList(nested.Statements, block);
        else StatementList(new[] { statement }, block);
    }

    /// <summary>
    /// A loop with the condition of C#. One that needs statements before it is evaluated is
    /// tested inside the loop, where they can stand.
    /// </summary>
    private PLoop ConditionLoop(IRExpression? condition)
    {
        if (condition == null || condition is IRLiteral { Value: true }) return new PLoop(null);
        var before = new PBlock();
        Py text = Expr(condition, before);
        if (before.Count == 0) return new PLoop(text.Text);

        var loop = new PLoop(null);
        loop.Body.Append(before);
        var exit = new PIf("not " + P(text, PrecNot));
        exit.Then.Add(new PJump(PJumpKind.Break, null, loop));
        loop.Body.Add(exit);
        return loop;
    }

    private void Loop(PLoop loop, IRStatement body)
    {
        _fn.Breaks.Add(loop);
        _fn.Continues.Add(loop);
        Body(body, loop.Body);
        _fn.Continues.RemoveAt(_fn.Continues.Count - 1);
        _fn.Breaks.RemoveAt(_fn.Breaks.Count - 1);
    }

    private void Statement(IRStatement statement, PBlock block)
    {
        switch (statement)
        {
            case IRBlock nested:
                StatementList(nested.Statements, block);
                break;

            case IREmptyStatement:
            case IRLabel:
                // A label that is jumped to was dealt with by the list it is in.
                break;

            case IRExpressionStatement expressionStatement:
                Effect(expressionStatement.Expression, block);
                break;

            case IRLocalDeclaration declaration:
                if (declaration.Initializer != null) Effect(new IRAssignment(new IRLocalReference(declaration.Local), declaration.Initializer), block);
                break;

            case IRIf conditional:
                {
                    var choice = new PIf(Expr(conditional.Condition, block).Text);
                    Body(conditional.WhenTrue, choice.Then);
                    if (conditional.WhenFalse != null)
                    {
                        choice.Else = new PBlock();
                        Body(conditional.WhenFalse, choice.Else);
                    }
                    block.Add(choice);
                    break;
                }

            case IRWhile loop:
                {
                    if (loop.Condition is IRLiteral { Value: false }) break;
                    PLoop written = ConditionLoop(loop.Condition);
                    Loop(written, loop.Body);
                    block.Add(written);
                    break;
                }

            case IRDoWhile loop:
                {
                    // The test stands at the end of every round, where "continue" goes as well.
                    var written = new PLoop(null);
                    if (loop.Condition is not IRLiteral { Value: true })
                    {
                        var tail = new PBlock();
                        if (loop.Condition is IRLiteral { Value: false })
                        {
                            tail.Add(new PJump(PJumpKind.Break, null, written));
                        }
                        else
                        {
                            var exit = new PIf("not " + P(Expr(loop.Condition, tail), PrecNot));
                            exit.Then.Add(new PJump(PJumpKind.Break, null, written));
                            tail.Add(exit);
                        }
                        written.Tail = tail;
                    }
                    Loop(written, loop.Body);
                    block.Add(written);
                    break;
                }

            case IRFor loop:
                {
                    foreach (IRStatement initializer in loop.Initializers) Statement(initializer, block);
                    if (loop.Condition is IRLiteral { Value: false }) break;
                    PLoop written = ConditionLoop(loop.Condition);

                    // What is done after each round also follows "continue".
                    var tail = new PBlock();
                    foreach (IRExpression increment in loop.Increments) Effect(increment, tail);
                    if (tail.Count > 0) written.Tail = tail;
                    Loop(written, loop.Body);
                    block.Add(written);
                    break;
                }

            case IRSwitch switchStatement:
                WriteSwitch(switchStatement, block);
                break;

            case IRBreak:
                if (_fn.Breaks.Count == 0) throw new PythonEmitException($"Internal error: a break outside a loop in '{_fn.Method.DisplayName}'.");
                block.Add(new PJump(PJumpKind.Break, null, _fn.Breaks[^1]));
                break;

            case IRContinue:
                if (_fn.Continues.Count == 0) throw new PythonEmitException($"Internal error: a continue outside a loop in '{_fn.Method.DisplayName}'.");
                block.Add(new PJump(PJumpKind.Continue, null, _fn.Continues[^1]) { IsWritten = true });
                break;

            case IRReturn returned:
                if (returned.Value == null)
                {
                    block.Add(new PJump(PJumpKind.Return, _fn.Method.Kind == IRMethodKind.Constructor ? "self" : null, null));
                }
                else
                {
                    string value = ReturnValue(returned.Value, block).Text;
                    block.Add(new PJump(PJumpKind.Return, value, null));
                }
                break;

            case IRJumpBlock jumpBlock:
                {
                    PTarget target = _fn.JumpTargets[jumpBlock];
                    StatementList(jumpBlock.Statements, target.Body);

                    // The loop runs once unless a goto continues it.
                    if (jumpBlock.IsLoop) target.Body.Add(new PJump(PJumpKind.Break, null, target));
                    block.Add(target);
                    break;
                }

            case IRJumpStates states:
                WriteJumpStates(states, block);
                break;

            case IRGoto jump:
                switch (jump.Target)
                {
                    case IRJumpBlock jumpBlock:
                        block.Add(new PJump(jumpBlock.IsLoop ? PJumpKind.Continue : PJumpKind.Break, null, _fn.JumpTargets[jumpBlock]));
                        break;
                    case IRJumpStates states:
                        {
                            (string state, PLoop again) = _fn.JumpStates[states];
                            block.Add($"{state} = {jump.Part.ToString(CultureInfo.InvariantCulture)}");
                            block.Add(new PJump(PJumpKind.Continue, null, again));
                            break;
                        }
                    case IRSwitch entered:
                        {
                            (string selector, PLoop again, Func<IRSwitchSection, string> entry) = _fn.Reentered[entered];
                            block.Add($"{selector} = {entry(jump.Section!)}");
                            block.Add(new PJump(PJumpKind.Continue, null, again));
                            break;
                        }
                    default:
                        throw new PythonEmitException(
                            $"'{_fn.Method.DisplayName}' has a goto to the label '{jump.Label}', which is inside another switch section and not at its start. The Python target does not support that jump yet.");
                }
                break;

            case IRThrow thrown:
                if (thrown.Value != null)
                {
                    string value = Thrown(thrown.Value, block);
                    block.Add(new PJump(PJumpKind.Raise, value, null));
                }
                else if (_fn.Caught != null)
                {
                    block.Add(new PJump(PJumpKind.Raise, _fn.Caught, null));
                }
                else
                {
                    throw new PythonEmitException($"Internal error: a rethrow outside a catch clause in '{_fn.Method.DisplayName}'.");
                }
                break;

            case IRTry tryStatement:
                WriteTry(tryStatement, block);
                break;

            case IRUsing usingStatement:
                {
                    // "try: body finally: dispose": Python runs the finally block however the body is left.
                    var attempt = new PTry();
                    StatementList(usingStatement.Body.Statements, attempt.Body);
                    attempt.Finally = new PBlock();
                    Statement(usingStatement.Dispose, attempt.Finally);
                    block.Add(attempt);
                    break;
                }

            case IRLock lockStatement:
                WriteLock(lockStatement, block);
                break;

            default:
                throw new PythonEmitException($"Statement '{statement.GetType().Name}' is not handled by the Python emitter.");
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Exceptions
    //
    // System.Exception is a Python exception (its class also derives from Exception), so
    // "throw", "try", "catch" and "finally" are "raise", "try", "except" and "finally". A catch
    // clause of C# only sees an exception of C#: an error of Python itself (the use of a null
    // reference in a build without null checks, a division by zero) is no System.Exception and
    // passes every clause, and "finally" still runs.
    // ---------------------------------------------------------------------------------------------

    private void WriteTry(IRTry tryStatement, PBlock block)
    {
        var attempt = new PTry();
        StatementList(tryStatement.Body.Statements, attempt.Body);

        var caught = new List<IRType>();
        foreach (IRCatch handler in tryStatement.Catches)
        {
            // "catch" without a type catches every exception of C#, not everything Python can raise.
            IRType type = ReferenceEquals(handler.ExceptionType, _program.ObjectType) && _program.ExceptionType != null ? _program.ExceptionType : handler.ExceptionType;

            // A clause that an earlier one leaves nothing for is never reached.
            if (caught.Exists(earlier => ReferenceEquals(earlier, type) || type.IsSubclassOf(earlier))) continue;
            caught.Add(type);

            string name = "_e" + (++_fn.Catches).ToString(CultureInfo.InvariantCulture);
            string? outer = _fn.Caught;
            _fn.Caught = name;
            var body = new PBlock();
            if (handler.Local != null) body.Add($"{LocalPlace(handler.Local)} = {name}");
            StatementList(handler.Body.Statements, body);
            _fn.Caught = outer;
            attempt.Handlers.Add(($"{_names.Type(type)} as {name}", body));
        }

        if (tryStatement.Finally != null)
        {
            attempt.Finally = new PBlock();
            StatementList(tryStatement.Finally.Statements, attempt.Finally);
        }
        block.Add(attempt);
    }

    // ---------------------------------------------------------------------------------------------
    // switch, and goto
    //
    // Python has no switch that fits and no goto. A switch is a chain of "if" and "elif" inside
    // a block that "break" leaves (PythonCode.cs drops a "break" at the end of a section, which
    // is nearly all of them). For a goto this emitter takes the lowered form of every jump,
    // which IntermediateSyntax has (IRJumps) and which says what a goto is by where its label is:
    //
    //   forward, to a label later in the same list of statements (or out of statements nested in
    //   that list): the statements from the goto up to the label are a block (IRJumpBlock), and
    //   the goto leaves it.
    //
    //   backward: the statements from the label on are a block that is a loop and runs once, and
    //   the goto continues it.
    //
    //   Where the blocks and loops of a list do not nest (a jump into the statements a backward
    //   jump repeats), the list is parts (IRJumpStates), written as a loop over a state
    //   variable: each part is an "if" that is entered when the state is at most the number of
    //   the part, so that the code runs on from one part into the next as it did, and a goto
    //   sets the state and continues the loop.
    //
    //       _t1 = 0
    //       while True:
    //           if _t1 <= 0:
    //               ...
    //           if _t1 <= 1:
    //               ...
    //           break
    //
    //   "goto case" and "goto default": the goto names the switch and the section. The value
    //   the switch is over is kept in a variable, the goto sets it to the value of that case and
    //   runs the switch again.
    //
    // A function without goto has none of this: its code is what it would be if the emitter
    // knew no goto. How a jump out of several loops is written is decided afterwards
    // (PythonCode.cs).
    // ---------------------------------------------------------------------------------------------

    private void StatementList(IReadOnlyList<IRStatement> statements, PBlock block)
    {
        // The blocks and loops of a list are made before anything in the list is written.
        if (_fn.JumpLists.Count > 0 && _fn.JumpLists.TryGetValue(statements, out IRJumps? jumps))
        {
            foreach (IRJumpBlock jumpBlock in jumps.Blocks) _fn.JumpTargets[jumpBlock] = jumpBlock.IsLoop ? new PLoop(null) : new PLabeled();
        }
        foreach (IRStatement statement in statements) Statement(statement, block);
    }

    private void WriteJumpStates(IRJumpStates states, PBlock block)
    {
        string state = NewTemporary();
        var loop = new PLoop(null);
        _fn.JumpStates[states] = (state, loop);

        // Each part is entered from the part before it, or by a goto to its label.
        for (int i = 0; i < states.Parts.Count; i++)
        {
            var current = new PIf($"{state} <= {i.ToString(CultureInfo.InvariantCulture)}");
            loop.Body.Add(current);
            StatementList(states.Parts[i].Statements, current.Then);
        }

        block.Add($"{state} = 0");
        loop.Body.Add(new PJump(PJumpKind.Break, null, loop));
        block.Add(loop);
    }
    /// <summary>A value of the type a switch is over that is none of its cases: what "goto default" sets.</summary>
    private static string UnusedLabel(IRSwitch switchStatement, Func<IRLiteral, string> caseLabel)
    {
        IRType type = switchStatement.Value.Type;
        var taken = new HashSet<string>(StringComparer.Ordinal);
        foreach (IRSwitchSection section in switchStatement.Sections)
        {
            foreach (IRLiteral label in section.Labels) taken.Add(caseLabel(label));
        }
        for (long candidate = 0; candidate < 70000; candidate++)
        {
            string text = Literal(type, candidate).Text;
            if (!taken.Contains(text)) return text;
            if (Kind(type) == Number.Bool && candidate == 1) break;
        }
        throw new PythonEmitException("A switch that has a case for every value of its type and a 'goto default' is not supported by the Python target.");
    }

    private void WriteSwitch(IRSwitch switchStatement, PBlock block)
    {
        IRType valueType = switchStatement.Value.Type;

        // A label is written in the type of the value, whatever type the constant has.
        Func<IRLiteral, string> caseLabel = label => Literal(valueType, label.Value).Text;

        // The value is tested once for each section, so it is a name.
        Py value = Expr(switchStatement.Value, block);
        string selector = value.Text;
        if (switchStatement.IsReentered || !IsSimpleText(value))
        {
            selector = NewTemporary();
            block.Add($"{selector} = {value.Text}");
        }

        PBlock into = block;
        PLoop? loop = null;
        if (switchStatement.IsReentered)
        {
            // "goto case" and "goto default" in it: the value is kept, and the switch can run again.
            // A value that is no case of the switch reaches "default".
            loop = new PLoop(null);
            _fn.Reentered[switchStatement] = (selector, loop, section => section.Labels.Count > 0 ? caseLabel(section.Labels[0]) : UnusedLabel(switchStatement, caseLabel));
            into = loop.Body;
        }

        // A block that "break" leaves, with one test for each section; "default" is what is left.
        var choice = new PLabeled();
        _fn.Breaks.Add(choice);
        PBlock current = choice.Body;
        int fallback = -1;
        for (int i = 0; i < switchStatement.Sections.Count; i++)
        {
            IRSwitchSection section = switchStatement.Sections[i];
            if (section.IsDefault)
            {
                fallback = i;
                continue;
            }
            string condition = section.Labels.Count == 1
                ? $"{selector} == {P(Literal(valueType, section.Labels[0].Value), PrecCompare + 1)}"
                : $"{selector} in ({string.Join(", ", section.Labels.Select(caseLabel))})";
            var test = new PIf(condition);
            StatementList(section.Body, test.Then);
            test.Else = new PBlock();
            current.Add(test);
            current = test.Else;
        }
        if (fallback >= 0) StatementList(switchStatement.Sections[fallback].Body, current);
        _fn.Breaks.RemoveAt(_fn.Breaks.Count - 1);
        into.Add(choice);

        if (loop != null)
        {
            loop.Body.Add(new PJump(PJumpKind.Break, null, loop));
            block.Add(loop);
        }
    }
}

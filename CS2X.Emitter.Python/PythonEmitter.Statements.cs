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

        /// <summary>The locals the code names.</summary>
        public HashSet<IRLocal> Used { get; } = new();

        /// <summary>The statics the function assigns: Python has to be told that they are not locals.</summary>
        public SortedSet<string> Globals { get; } = new(StringComparer.Ordinal);

        /// <summary>The steps of for loops that cannot take their counter out of the range of its type.</summary>
        public HashSet<IRIncrement> Counters { get; } = new();

        public int Temporaries;
        public int Catches;
        public bool HasGoto;

        /// <summary>The variable of the innermost catch clause, for "throw;".</summary>
        public string? Caught;

        /// <summary>What "break" of C# leaves, innermost last.</summary>
        public List<PTarget> Breaks { get; } = new();

        /// <summary>What "continue" of C# continues, innermost last.</summary>
        public List<PLoop> Continues { get; } = new();

        /// <summary>What a goto to a label is, for the labels in scope.</summary>
        public Dictionary<string, Action<PBlock>> Gotos { get; } = new(StringComparer.Ordinal);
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
        if (AsksOnEntry(method))
        {
            // An instance method of a value type can be the first code of the type that runs.
            body.Add(AskText(owner));
        }
        if (method.Kind == IRMethodKind.StaticConstructor)
        {
            WriteStaticConstructorStart(owner, body);
        }
        if (constructor) WriteFieldDefaults(method, body);
        WriteEntryChecks(method, body);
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
    ///  * which temporaries are a struct made field by field (FunctionState.Made);
    ///  * which for loops count in a way that cannot leave the range of the counter.
    /// </summary>
    private void Analyze(IRMethod method)
    {
        var assigned = new HashSet<IRLocal>();
        var declared = new HashSet<IRLocal>();
        var fixedLocals = new HashSet<IRLocal>();
        var storedByField = new HashSet<IRLocal>();
        var loops = new List<IRFor>();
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
                case IRFor loop:
                    loops.Add(loop);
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

        foreach (IRFor loop in loops) FindCounter(loop);
    }

    /// <summary>
    /// "for (...; i &lt; n; i++)" where the body leaves i alone: i + 1 is at most n, which is a
    /// value of the type of i, so the step needs nothing that brings it back into range. The
    /// same holds for "i--" under "i &gt; n".
    /// </summary>
    private void FindCounter(IRFor loop)
    {
        if (loop.Increments.Count != 1 || loop.Increments[0] is not IRIncrement { Target: IRLocalReference { Local: var local } } step) return;
        if (_fn.Held.Contains(local) || !IsInteger(Kind(local.Type))) return;
        if (loop.Condition is not IRBinary { Left: IRLocalReference { Local: var tested } } condition || !ReferenceEquals(tested, local)) return;

        bool bounded = step.IsDecrement
            ? condition.Operator == IRBinaryOperator.GreaterThan
                || (condition.Operator == IRBinaryOperator.GreaterThanOrEqual && IsSigned(Kind(local.Type)) && condition.Right is IRLiteral { Value: not null } low && ToInt64(low.Value!) > int.MinValue)
            : condition.Operator == IRBinaryOperator.LessThan;
        if (!bounded || IRWalk.Writes(condition.Right, local)) return;
        foreach (IRExpression expression in IRWalk.TopLevelExpressions(loop.Body))
        {
            if (IRWalk.Writes(expression, local)) return;
        }
        _fn.Counters.Add(step);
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
                block.Add(new PJump(PJumpKind.Continue, null, _fn.Continues[^1]));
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

            case IRGoto jump:
                if (!_fn.Gotos.TryGetValue(jump.Label, out Action<PBlock>? write))
                {
                    throw new PythonEmitException(
                        $"'{_fn.Method.DisplayName}' has a goto to the label '{jump.Label}', which is inside another switch section and not at its start. The Python target does not support that jump yet.");
                }
                write(block);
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
    // is nearly all of them). What a goto becomes depends on where its label is:
    //
    //   forward, to a label later in the same list of statements (or out of statements nested in
    //   that list): the statements from the goto up to the label are a block, and the goto
    //   leaves it.
    //
    //   backward: the statements from the label on are a loop that runs once, and the goto
    //   continues it.
    //
    //   Blocks and loops of several labels must nest. A block is made to begin early enough for
    //   that, so jumps forward always nest, and so does a jump forward out of a loop. Where they
    //   still do not (a jump into the statements a backward jump repeats), that one list becomes
    //   a loop over a state variable: the statements after each label are an "if" that is
    //   entered when the state is at most the number of the label, so that the code runs on
    //   from one part into the next as it did, and a goto sets the state and continues the loop.
    //
    //       _t1 = 0
    //       while True:
    //           if _t1 <= 0:
    //               ...
    //           if _t1 <= 1:
    //               ...
    //           break
    //
    //   "goto case" and "goto default": the label is the start of a switch section. The value
    //   the switch is over is kept in a variable, the goto sets it to the value of that case and
    //   runs the switch again.
    //
    // A label's scope is the block it is in, so every goto to it is in that list of statements
    // or nested in it. A function without goto has none of this: its code is what it would be if
    // the emitter knew no goto. How a jump out of several loops is written is decided afterwards
    // (PythonCode.cs).
    // ---------------------------------------------------------------------------------------------

    /// <summary>The statements of a list, with a labeled statement (a block of a label and its statement) taken apart so the label is in the list.</summary>
    private static List<IRStatement> Flatten(IReadOnlyList<IRStatement> statements)
    {
        var result = new List<IRStatement>(statements.Count);
        void Add(IRStatement statement)
        {
            if (statement is IRBlock { Statements.Count: 2 } block && block.Statements[0] is IRLabel)
            {
                result.Add(block.Statements[0]);
                Add(block.Statements[1]);
            }
            else
            {
                result.Add(statement);
            }
        }
        foreach (IRStatement statement in statements) Add(statement);
        return result;
    }

    private sealed class Interval
    {
        public int Start;
        public int End;
        public bool IsLoop;
        public PTarget Target = null!;
    }

    /// <summary>
    /// True when <paramref name="b"/> begins inside <paramref name="a"/> and does not end inside
    /// it. A block leads to the statement after its end, so a block that ends where a loop ends
    /// leads out of the loop: it is not inside it either.
    /// </summary>
    private static bool Crosses(Interval a, Interval b)
    {
        if (!(a.Start < b.Start && b.Start <= a.End)) return false;
        return a.End < b.End || (a.End == b.End && a.IsLoop && !b.IsLoop);
    }

    private void StatementList(IReadOnlyList<IRStatement> statements, PBlock block)
    {
        if (!_fn.HasGoto)
        {
            foreach (IRStatement statement in statements) Statement(statement, block);
            return;
        }

        List<IRStatement> list = Flatten(statements);
        var positions = new Dictionary<string, int>(StringComparer.Ordinal);
        for (int i = 0; i < list.Count; i++)
        {
            // A label a switch already took as the start of one of its sections is not this list's.
            if (list[i] is IRLabel label && !_fn.Gotos.ContainsKey(label.Name)) positions[label.Name] = i;
        }

        var intervals = new List<Interval>();
        var blocks = new Dictionary<string, Interval>(StringComparer.Ordinal);
        var loops = new Dictionary<string, Interval>(StringComparer.Ordinal);
        if (positions.Count > 0)
        {
            for (int i = 0; i < list.Count; i++)
            {
                foreach (IRStatement nested in IRWalk.StatementsAndSelf(list[i]))
                {
                    if (nested is not IRGoto jump || !positions.TryGetValue(jump.Label, out int position)) continue;
                    if (i < position)
                    {
                        if (!blocks.TryGetValue(jump.Label, out Interval? forward))
                        {
                            forward = new Interval { Start = i, End = position - 1 };
                            blocks.Add(jump.Label, forward);
                            intervals.Add(forward);
                        }
                    }
                    else
                    {
                        if (!loops.TryGetValue(jump.Label, out Interval? backward))
                        {
                            backward = new Interval { Start = position, End = i, IsLoop = true };
                            loops.Add(jump.Label, backward);
                            intervals.Add(backward);
                        }
                        backward.End = Math.Max(backward.End, i);
                    }
                }
            }
        }

        if (intervals.Count == 0)
        {
            foreach (IRStatement statement in list) Statement(statement, block);
            return;
        }

        // A block may begin earlier than the first jump out of it: where it crosses something
        // that begins before it (another block, or a loop the jump leaves), it begins there
        // instead, and the two nest. Jumps forward alone therefore always nest. What is left
        // crossing is a jump into a loop of a backward jump, which only a state expresses.
        bool moved = true;
        while (moved)
        {
            moved = false;
            foreach (Interval a in intervals)
            {
                foreach (Interval b in intervals)
                {
                    if (b.IsLoop || !Crosses(a, b)) continue;
                    b.Start = a.Start;
                    moved = true;
                }
            }
        }

        var saved = new Dictionary<string, Action<PBlock>>(_fn.Gotos, StringComparer.Ordinal);
        bool nests = true;
        foreach (Interval a in intervals)
        {
            foreach (Interval b in intervals)
            {
                if (Crosses(a, b)) nests = false;
            }
        }

        if (nests) WriteNestedJumps(list, intervals, blocks, loops, block);
        else WriteStateMachine(list, blocks.Keys.Concat(loops.Keys).Distinct().OrderBy(name => positions[name]).ToList(), positions, block);

        _fn.Gotos.Clear();
        foreach (KeyValuePair<string, Action<PBlock>> entry in saved) _fn.Gotos.Add(entry.Key, entry.Value);
    }

    private void WriteNestedJumps(List<IRStatement> list, List<Interval> intervals, Dictionary<string, Interval> blocks, Dictionary<string, Interval> loops, PBlock block)
    {
        foreach (Interval interval in intervals) interval.Target = interval.IsLoop ? new PLoop(null) : new PLabeled();

        // Which goto means what depends on where it is: before the label it leaves the block, after it it continues the loop.
        void SetGotos(int index)
        {
            foreach (KeyValuePair<string, Interval> forward in blocks)
            {
                PTarget target = forward.Value.Target;
                if (index <= forward.Value.End) _fn.Gotos[forward.Key] = into => into.Add(new PJump(PJumpKind.Break, null, target));
            }
            foreach (KeyValuePair<string, Interval> backward in loops)
            {
                PTarget target = backward.Value.Target;
                if (index >= backward.Value.Start) _fn.Gotos[backward.Key] = into => into.Add(new PJump(PJumpKind.Continue, null, target));
            }
        }

        var open = new HashSet<Interval>();
        void Range(int from, int to, PBlock into)
        {
            int i = from;
            while (i <= to)
            {
                Interval? next = null;
                foreach (Interval interval in intervals)
                {
                    if (interval.Start != i || open.Contains(interval)) continue;

                    // The longest first; of a block and a loop with the same end the block, which leads out of the loop.
                    if (next == null || interval.End > next.End || (interval.End == next.End && next.IsLoop && !interval.IsLoop)) next = interval;
                }

                if (next == null)
                {
                    SetGotos(i);
                    Statement(list[i], into);
                    i++;
                    continue;
                }

                open.Add(next);
                Range(next.Start, next.End, next.Target.Body);

                // The loop runs once unless a goto continues it.
                if (next.IsLoop) next.Target.Body.Add(new PJump(PJumpKind.Break, null, next.Target));
                into.Add(next.Target);
                i = next.End + 1;
            }
        }

        Range(0, list.Count - 1, block);
    }

    private void WriteStateMachine(List<IRStatement> list, List<string> labels, Dictionary<string, int> positions, PBlock block)
    {
        string state = NewTemporary();
        var loop = new PLoop(null);
        var cases = new Dictionary<int, int>();
        for (int i = 0; i < labels.Count; i++)
        {
            string number = (i + 1).ToString(CultureInfo.InvariantCulture);
            cases[positions[labels[i]]] = i + 1;
            _fn.Gotos[labels[i]] = into =>
            {
                into.Add($"{state} = {number}");
                into.Add(new PJump(PJumpKind.Continue, null, loop));
            };
        }

        // Each part is entered from the part before it, or by a goto to its label.
        var current = new PIf($"{state} <= 0");
        loop.Body.Add(current);
        for (int i = 0; i < list.Count; i++)
        {
            if (cases.TryGetValue(i, out int number))
            {
                current = new PIf($"{state} <= {number.ToString(CultureInfo.InvariantCulture)}");
                loop.Body.Add(current);
            }
            else
            {
                Statement(list[i], current.Then);
            }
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
        // The labels at the start of a section that something in the switch jumps to: "goto case" and "goto default".
        var bodies = new List<IReadOnlyList<IRStatement>>();
        var entries = new Dictionary<string, IRSwitchSection>(StringComparer.Ordinal);
        if (_fn.HasGoto)
        {
            var used = new HashSet<string>(StringComparer.Ordinal);
            foreach (IRStatement nested in IRWalk.StatementsAndSelf(switchStatement))
            {
                if (nested is IRGoto jump) used.Add(jump.Label);
            }
            foreach (IRSwitchSection section in switchStatement.Sections)
            {
                List<IRStatement> body = Flatten(section.Body);
                bodies.Add(body);
                for (int i = 0; i < body.Count && body[i] is IRLabel label; i++)
                {
                    if (used.Contains(label.Name) && !_fn.Gotos.ContainsKey(label.Name)) entries[label.Name] = section;
                }
            }
        }
        else
        {
            foreach (IRSwitchSection section in switchStatement.Sections) bodies.Add(section.Body);
        }

        var saved = new Dictionary<string, Action<PBlock>>(_fn.Gotos, StringComparer.Ordinal);
        IRType valueType = switchStatement.Value.Type;

        // A label is written in the type of the value, whatever type the constant has.
        Func<IRLiteral, string> caseLabel = label => Literal(valueType, label.Value).Text;

        // The value is tested once for each section, so it is a name.
        Py value = Expr(switchStatement.Value, block);
        string selector = value.Text;
        if (entries.Count > 0 || !IsSimpleText(value))
        {
            selector = NewTemporary();
            block.Add($"{selector} = {value.Text}");
        }

        PBlock into = block;
        PLoop? loop = null;
        if (entries.Count > 0)
        {
            PLoop again = loop = new PLoop(null);
            foreach (KeyValuePair<string, IRSwitchSection> entry in entries)
            {
                // A value that is no case of the switch reaches "default".
                string target = entry.Value.Labels.Count > 0 ? caseLabel(entry.Value.Labels[0]) : UnusedLabel(switchStatement, caseLabel);
                _fn.Gotos[entry.Key] = jump =>
                {
                    jump.Add($"{selector} = {target}");
                    jump.Add(new PJump(PJumpKind.Continue, null, again));
                };
            }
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
                ? $"{selector} == {caseLabel(section.Labels[0])}"
                : $"{selector} in ({string.Join(", ", section.Labels.Select(caseLabel))})";
            var test = new PIf(condition);
            StatementList(bodies[i], test.Then);
            test.Else = new PBlock();
            current.Add(test);
            current = test.Else;
        }
        if (fallback >= 0) StatementList(bodies[fallback], current);
        _fn.Breaks.RemoveAt(_fn.Breaks.Count - 1);
        into.Add(choice);

        if (loop != null)
        {
            loop.Body.Add(new PJump(PJumpKind.Break, null, loop));
            block.Add(loop);
        }

        _fn.Gotos.Clear();
        foreach (KeyValuePair<string, Action<PBlock>> entry in saved) _fn.Gotos.Add(entry.Key, entry.Value);
    }
}

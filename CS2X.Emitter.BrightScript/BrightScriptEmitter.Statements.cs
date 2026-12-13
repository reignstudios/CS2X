using System.Globalization;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.BrightScript;

// Functions and their statements.
public sealed partial class BrightScriptEmitter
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

        /// <summary>The names of the function. BrightScript does not tell "Total" from "total".</summary>
        public HashSet<string> Names { get; } = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>Locals and parameters that are passed by reference somewhere: each lives in an array of one element.</summary>
        public HashSet<object> Held { get; } = new();

        /// <summary>The names of those arrays.</summary>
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

        /// <summary>
        /// True for a function that is called from an associative array (the table of a class, a
        /// delegate): its "m" is that array, and the statics are in <see cref="Global"/>.
        /// </summary>
        public bool Indirect;

        /// <summary>The variable that has the global associative array in such a function.</summary>
        public string Global = "";

        /// <summary>True when the function names a static through <see cref="Global"/>.</summary>
        public bool UsesGlobal;

        /// <summary>The variables the emitter made: nothing the program wrote changes one.</summary>
        public HashSet<string> Temporaries { get; } = new(StringComparer.OrdinalIgnoreCase);

        public int Counter;
        public bool HasGoto;

        /// <summary>The variable that counts loop rounds down to the next yield check; null until a loop needs it (BrightScriptEmitter.Threads.cs).</summary>
        public string? YieldCounter;

        /// <summary>The variable of the innermost catch clause, for "throw;".</summary>
        public string? Caught;

        /// <summary>The try statements with a finally block the code that is being written is inside, innermost last.</summary>
        public List<FinallyFrame> Finally { get; } = new();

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
    }

    /// <summary>
    /// A try statement with a finally block, while its body is written. BrightScript has no
    /// finally: the block is written after the try statement, and every way out of the body
    /// leads there first (WriteFinally).
    /// </summary>
    private sealed class FinallyFrame
    {
        public FinallyFrame(string flag) => Flag = flag;

        /// <summary>The variable that says how the body was left: 0 at its end, 1 by something thrown, more by a jump.</summary>
        public string Flag { get; }

        /// <summary>The block around the try statement, which a jump out of the body leaves.</summary>
        public PLabeled Label { get; } = new();

        /// <summary>The variable that keeps what a "return" in the body returns.</summary>
        public string? Result;

        /// <summary>The loops and blocks inside the body: a jump to one of them does not leave it.</summary>
        public HashSet<PTarget> Inside { get; } = new();

        /// <summary>The jumps that leave the body. The number of one is its place here plus 2.</summary>
        public List<(PJumpKind Kind, PTarget? Target, bool IsWritten)> Exits { get; } = new();
    }

    private FunctionState _fn = null!;

    /// <summary>
    /// A variable of the function that the emitter needs: "t1", "t2". A name of BrightScript
    /// begins with a letter, so what tells it from a name of the program is that the function
    /// has no other variable of that name (and the file no function).
    /// </summary>
    private string NewTemporary() => NewName("t");

    private string NewName(string prefix)
    {
        while (true)
        {
            string name = prefix + (++_fn.Counter).ToString(CultureInfo.InvariantCulture);
            if (_names.IsGlobal(name) || !_fn.Names.Add(name)) continue;
            _fn.Temporaries.Add(name);
            return name;
        }
    }

    /// <summary>A loop or a block that jumps can name. A try statement with a finally block it is in knows that it is inside.</summary>
    private T Track<T>(T target) where T : PTarget
    {
        foreach (FinallyFrame frame in _fn.Finally) frame.Inside.Add(target);
        return target;
    }

    private string UniqueLocal(string name)
    {
        string candidate = BrightScriptNames.Local(name);
        string result = candidate;
        int counter = 2;
        while (_names.IsGlobal(result) || !_fn.Names.Add(result)) result = candidate + "_" + (counter++).ToString(CultureInfo.InvariantCulture);
        return result;
    }

    /// <summary>
    /// Writes a method: a function of the file. One with a receiver takes it first, as "self",
    /// and a constructor returns it. A parameter and a result that is a number or a bool says
    /// which ("as integer"), so that BrightScript keeps the kind of number C# has there; an
    /// object, a string and a struct can be null or have no word in BrightScript, and say nothing.
    /// </summary>
    private void WriteMethod(BrightScriptWriter w, IRMethod method)
    {
        bool constructor = method.Kind == IRMethodKind.Constructor;
        _fn = new FunctionState(method) { Indirect = _indirect.Contains(method) };
        FindLoweredWrites(method);
        Analyze(method);

        var parameters = new List<string>();
        if (method.HasThis)
        {
            _fn.Names.Add("self");
            parameters.Add("self");
        }
        foreach (IRParameter parameter in method.Parameters)
        {
            string name = UniqueLocal(parameter.Name);
            _fn.Parameters.Add(parameter, name);
            string? declared = IsHolder(parameter) ? null : DeclaredAs(parameter.Type);
            parameters.Add(declared != null ? $"{name} as {declared}" : name);
        }
        foreach (IRLocal local in method.Locals) _fn.Locals.Add(local, UniqueLocal(local.Name));
        foreach (object held in _fn.Held)
        {
            string name = held is IRLocal heldLocal ? _fn.Locals[heldLocal] : _fn.Parameters[(IRParameter)held];
            _fn.Holders.Add(held, UniqueLocal(name + "_h"));
        }
        if (_fn.Indirect) _fn.Global = UniqueLocal("g");
        string jumpVariable = UniqueLocal("j");

        var body = new PBlock();
        WriteEntryChecks(method, body);
        foreach (IRJumps jumps in method.Jumps)
        {
            if (jumps.IsLowered && jumps.Statements != null) _fn.JumpLists.Add(jumps.Statements, jumps);
        }
        StatementList(method.Body!.Statements, body);
        PJump? last = body.Nodes.Count > 0 ? body.Nodes[^1] as PJump : null;

        // The function returns at its end (yield checks, form 2).
        if (last is not { Kind: PJumpKind.Return or PJumpKind.Raise }) YieldFlush(body);
        if (constructor && last is not { Kind: PJumpKind.Return }) body.Add(new PJump(PJumpKind.Return, "self", null));

        var code = new BrightScriptCode(body, jumpVariable, method.DisplayName, _tryCatch ? null : UnhandledFunction, _continue);
        string? result = constructor ? null : DeclaredAs(method.ReturnType);
        bool sub = !constructor && method.ReturnType.IsVoid;
        w.Comment(method.DisplayName);
        w.Open($"{(sub ? "sub" : "function")} {_names.Method(method)}({string.Join(", ", parameters)}){(result != null ? " as " + result : "")}");
        if (_fn.UsesGlobal) w.Line($"{_fn.Global} = GetGlobalAA()");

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
        if (code.UsesJumpVariable) w.Line($"{jumpVariable} = 0");

        // Yield checks: a function that can call itself counts its calls (form 3), and one with a loop has its count (form 1).
        if (Threaded && RecursiveMethods().Contains(method)) w.Line($"{RuntimeFunction(method.DisplayName, "cs2x_yield_entry")}()");
        if (_fn.YieldCounter != null) w.Line($"{_fn.YieldCounter} = {YieldInterval.ToString(CultureInfo.InvariantCulture)}");
        code.Write(w);
        w.Close(sub ? "end sub" : "end function");
    }
    /// <summary>
    /// What has to be known about the variables of a method before its code is written:
    ///
    ///  * which are passed by reference (and are not structs): they live in an array;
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
            }
        }

        // A local declared in one section of a switch is in scope in the others, where its declaration
        // has not run. Every switch is a chain of tests (IRSwitchChain), and its sections are the branches.
        foreach (IRSwitchChain chain in method.SwitchChains)
        {
            foreach (IRSwitchSection section in chain.Switch.Sections)
            {
                foreach (IRStatement child in section.Body)
                {
                    if (child is IRLocalDeclaration declaration) fixedLocals.Add(declaration.Local);
                }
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
        if (condition == null || condition is IRLiteral { Value: true }) return Track(new PLoop(null));
        var before = new PBlock();
        Brs text = Expr(condition, before);
        if (before.Count == 0) return Track(new PLoop(text.Text));

        var loop = Track(new PLoop(null));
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
        YieldCheck(loop.Body);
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
                    var choice = new PIf(conditional.SwitchTest is { Values.Count: > 1 } test ? OneOf(test, block) : Expr(conditional.Condition, block).Text);
                    Body(conditional.WhenTrue, choice.Then);
                    if (conditional.WhenFalse != null)
                    {
                        choice.Else = new PBlock();
                        Body(conditional.WhenFalse, choice.Else);
                    }
                    block.Add(choice);
                    break;
                }

            case IRWhile or IRDoWhile or IRFor:
                {
                    // BrightScript has one loop with a test, "while": every loop is written from its parts in
                    // that form (IRWhileForm), with the end of a round where "continue" goes as well.
                    IRWhileForm form = IRWhileForm.Of(statement)!;
                    foreach (IRStatement before in form.Before) Statement(before, block);
                    if (!form.Runs) break;
                    PLoop written = ConditionLoop(form.Test);

                    var tail = new PBlock();
                    foreach (IRExpression step in form.Step) Effect(step, tail);
                    if (form.LeavesAtEnd)
                    {
                        tail.Add(new PJump(PJumpKind.Break, null, written));
                    }
                    else if (form.Again != null)
                    {
                        var exit = new PIf("not " + P(Expr(form.Again, tail), PrecNot));
                        exit.Then.Add(new PJump(PJumpKind.Break, null, written));
                        tail.Add(exit);
                    }
                    if (tail.Count > 0) written.Tail = tail;
                    Loop(written, form.Body);
                    block.Add(written);
                    break;
                }
            case IRSwitch switchStatement:
                // Every switch is a chain of tests by now (IRSwitchChain).
                throw new BrightScriptEmitException($"Internal error: a switch over '{switchStatement.Value.Type.FullName}' in '{_fn.Method.DisplayName}' that is not a chain of tests.");

            case IRBreak { Target: { } left }:
                // The break of a switch: it leaves the block around the chain of tests.
                Jump(PJumpKind.Break, null, _fn.JumpTargets[left], block);
                break;

            case IRBreak:
                if (_fn.Breaks.Count == 0) throw new BrightScriptEmitException($"Internal error: a break outside a loop in '{_fn.Method.DisplayName}'.");
                Jump(PJumpKind.Break, null, _fn.Breaks[^1], block);
                break;

            case IRContinue:
                if (_fn.Continues.Count == 0) throw new BrightScriptEmitException($"Internal error: a continue outside a loop in '{_fn.Method.DisplayName}'.");
                Jump(PJumpKind.Continue, null, _fn.Continues[^1], block, isWritten: true);
                break;

            case IRReturn returned:
                if (returned.Value == null)
                {
                    Jump(PJumpKind.Return, _fn.Method.Kind == IRMethodKind.Constructor ? "self" : null, null, block);
                }
                else
                {
                    string value = ReturnValue(returned.Value, block).Text;
                    Jump(PJumpKind.Return, value, null, block);
                }
                break;

            case IRJumpBlock jumpBlock:
                {
                    // The blocks of labels were made by the list they are in; the ones of a switch are made here.
                    if (!_fn.JumpTargets.TryGetValue(jumpBlock, out PTarget? target))
                    {
                        target = Track<PTarget>(jumpBlock.IsLoop ? new PLoop(null) : new PLabeled());
                        _fn.JumpTargets.Add(jumpBlock, target);
                    }

                    // A jump backward is a loop (yield checks, form 1).
                    if (jumpBlock.IsLoop) YieldCheck(target.Body);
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
                        Jump(jumpBlock.IsLoop ? PJumpKind.Continue : PJumpKind.Break, null, _fn.JumpTargets[jumpBlock], block);
                        break;
                    case IRJumpStates states:
                        {
                            (string state, PLoop again) = _fn.JumpStates[states];
                            block.Add($"{state} = {jump.Part.ToString(CultureInfo.InvariantCulture)}");
                            Jump(PJumpKind.Continue, null, again, block);
                            break;
                        }
                    case IRSwitch:
                        // The chain has no value that reaches "default" (IRSwitchChain).
                        throw new BrightScriptEmitException("A switch that has a case for every value of its type and a 'goto default' is not supported by the BrightScript target.");
                    default:
                        throw new BrightScriptEmitException(
                            $"'{_fn.Method.DisplayName}' has a goto to the label '{jump.Label}', which is inside another switch section and not at its start. The BrightScript target does not support that jump yet.");
                }
                break;

            case IRThrow thrown:
                if (!_tryCatch)
                {
                    // Nothing catches it: the exception itself is what is reported (BrightScriptCode.cs writes the call).
                    if (thrown.Value == null) throw new BrightScriptEmitException($"Internal error: a rethrow in '{_fn.Method.DisplayName}', which is built without try and catch and has no catch clause.");
                    block.Add(new PJump(PJumpKind.Raise, NotNull(thrown.Value, block).Text, null));
                }
                else if (thrown.Value != null)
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
                    throw new BrightScriptEmitException($"Internal error: a rethrow outside a catch clause in '{_fn.Method.DisplayName}'.");
                }
                break;

            case IRTry or IRUsing when !_tryCatch:
                // Every one of them is plain statements by now (IRWithoutCatch).
                throw new BrightScriptEmitException($"Internal error: a {(statement is IRTry ? "try" : "using")} statement in '{_fn.Method.DisplayName}', which is built without try and catch.");

            case IRTry tryStatement:
                WriteTry(tryStatement, block);
                break;

            case IRUsing usingStatement:
                // The body, and Dispose as its finally block.
                WriteFinally(inner => StatementList(usingStatement.Body.Statements, inner), after => Statement(usingStatement.Dispose, after), block);
                break;

            case IRLock lockStatement:
                WriteLock(lockStatement, block);
                break;

            default:
                throw new BrightScriptEmitException($"Statement '{statement.GetType().Name}' is not handled by the BrightScript emitter.");
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Exceptions
    //
    // BrightScript throws an associative array and has one catch block, which gets whatever was
    // thrown. "throw e" of C# throws an array that has the exception as "ex":
    //
    //       throw {ex: e}
    //
    // and a try statement with catch clauses tests what it caught, clause by clause, and throws
    // on what no clause is for:
    //
    //       try
    //           ...
    //       catch e1
    //           if cs2x_is_object(e1.ex, "t7") then        ' catch (FormatException e)
    //               e = e1.ex
    //               ...
    //           else if e1.ex <> invalid then              ' catch (Exception), catch
    //               ...
    //           else
    //               throw e1
    //           end if
    //       end try
    //
    // A catch clause of C# only sees an exception of C#: an error of BrightScript itself (a member
    // of a null reference in a build without null checks) has no "ex", passes every clause, and
    // ends the program unless the build has the check that throws the exception of C#. "finally"
    // still runs for it.
    //
    // BrightScript has no finally. The block is written once, after the try statement, and every
    // way out of the body leads to it: the end of the body, something thrown (a catch block
    // notes it), and a jump out of the body (return, break, continue, goto), which notes what
    // it is and leaves the body instead. After the block what was noted happens:
    //
    //       f1 = 0
    //       try
    //           ...
    //           t2 = total          ' return total;
    //           f1 = 2
    //       catch e3
    //           f1 = 1
    //       end try
    //       ...                     ' the finally block
    //       if f1 = 1 then
    //           throw e3
    //       else if f1 = 2 then
    //           return t2
    //       end if
    //
    // A function without finally, using or a jump out of one has none of this.
    //
    // Without try and catch (a platform before Roku OS 9.4, whose BrightScript has neither, or
    // "--no-try-catch"): none of the above is written. Every try statement and every using
    // statement is plain statements before this emitter reads the method (IRWithoutCatch, the
    // form IntermediateSyntax has for such a build): the body, then the finally block or the
    // Dispose, on every way out of the body that is no error. No catch clause is entered. What
    // C# throws is reported as an exception nothing caught and ends the program:
    //
    //       cs2x_unhandled(e)           ' throw e;
    //
    // which calls what Main calls for such an exception in a build with try (it prints
    // "Unhandled exception. " and the exception) and ends the program with exit code 1.
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// Writes a jump. One that leaves the body of a try statement with a finally block notes
    /// what it is in the variable of that statement and leaves the body; the jump itself is
    /// written after the finally block (WriteFinally).
    /// </summary>
    private void Jump(PJumpKind kind, string? value, PTarget? target, PBlock block, bool isWritten = false)
    {
        FinallyFrame? frame = _fn.Finally.Count > 0 ? _fn.Finally[^1] : null;
        if (frame == null || kind == PJumpKind.Raise || (target != null && frame.Inside.Contains(target)))
        {
            // The function returns here (yield checks, form 2).
            if (kind == PJumpKind.Return) YieldFlush(block);
            block.Add(new PJump(kind, value, target) { IsWritten = isWritten });
            return;
        }

        if (kind == PJumpKind.Return && value != null)
        {
            frame.Result ??= NewTemporary();
            block.Add($"{frame.Result} = {value}");
        }
        int index = frame.Exits.FindIndex(exit => exit.Kind == kind && ReferenceEquals(exit.Target, target));
        if (index < 0)
        {
            index = frame.Exits.Count;
            frame.Exits.Add((kind, target, isWritten));
        }
        block.Add($"{frame.Flag} = {(index + 2).ToString(CultureInfo.InvariantCulture)}");
        block.Add(new PJump(PJumpKind.Break, null, frame.Label));
    }

    /// <summary>A body, and a block that runs however the body is left.</summary>
    private void WriteFinally(Action<PBlock> body, Action<PBlock> after, PBlock block)
    {
        var frame = new FinallyFrame(NewName("f"));
        string caught = NewName("e");
        var attempt = new PTry(caught);
        block.Add($"{frame.Flag} = 0");

        _fn.Finally.Add(frame);
        body(attempt.Body);
        _fn.Finally.RemoveAt(_fn.Finally.Count - 1);

        attempt.Catch.Add($"{frame.Flag} = 1");
        frame.Label.Body.Add(attempt);
        block.Add(Track(frame.Label));
        after(block);

        // What the body was left for. A jump is written as it would be here: it can leave the body of another finally block.
        bool hasReturn = frame.Exits.Exists(exit => exit.Kind == PJumpKind.Return);
        var first = new PIf($"{frame.Flag} = 1");
        first.Then.Add(new PJump(PJumpKind.Raise, caught, null));
        PIf last = first;
        for (int i = 0; i < frame.Exits.Count; i++)
        {
            (PJumpKind kind, PTarget? target, bool isWritten) = frame.Exits[i];
            var next = new PIf($"{frame.Flag} = {(i + 2).ToString(CultureInfo.InvariantCulture)}");
            Jump(kind, kind == PJumpKind.Return ? frame.Result : null, target, next.Then, isWritten);
            last.Else = new PBlock();
            last.Else.Add(next);
            last = next;
        }
        block.Add(first);
    }

    private void WriteTry(IRTry tryStatement, PBlock block)
    {
        if (tryStatement.Finally == null)
        {
            WriteCatches(tryStatement, block);
            return;
        }
        WriteFinally(
            inner =>
            {
                if (tryStatement.Catches.Count > 0) WriteCatches(tryStatement, inner);
                else StatementList(tryStatement.Body.Statements, inner);
            },
            after => StatementList(tryStatement.Finally.Statements, after),
            block);
    }

    private void WriteCatches(IRTry tryStatement, PBlock block)
    {
        string name = NewName("e");
        var attempt = new PTry(name);
        StatementList(tryStatement.Body.Statements, attempt.Body);

        var caught = new List<IRType>();
        var clauses = new List<(string Test, PBlock Body)>();
        bool all = false;
        foreach (IRCatch handler in tryStatement.Catches)
        {
            // "catch" without a type catches every exception of C#, not everything BrightScript can throw.
            IRType type = ReferenceEquals(handler.ExceptionType, _program.ObjectType) && _program.ExceptionType != null ? _program.ExceptionType : handler.ExceptionType;

            // A clause that an earlier one leaves nothing for is never reached.
            if (caught.Exists(earlier => ReferenceEquals(earlier, type) || type.IsSubclassOf(earlier))) continue;
            caught.Add(type);

            string? outer = _fn.Caught;
            _fn.Caught = name;
            var body = new PBlock();
            if (handler.Local != null) body.Add($"{LocalPlace(handler.Local)} = {name}.ex");
            StatementList(handler.Body.Statements, body);
            _fn.Caught = outer;

            bool every = ReferenceEquals(type, _program.ExceptionType);
            clauses.Add((every ? $"{name}.ex <> invalid" : $"cs2x_is_object({name}.ex, \"{_names.TypeKey(type)}\")", body));
            all |= every;
        }

        if (clauses.Count == 1 && all)
        {
            // One clause for every exception: what is none goes on, and the clause is the rest of the block.
            var other = new PIf($"{name}.ex = invalid");
            other.Then.Add(new PJump(PJumpKind.Raise, name, null));
            attempt.Catch.Add(other);
            attempt.Catch.Append(clauses[0].Body);
        }
        else
        {
            PIf? first = null;
            PIf? last = null;
            foreach ((string test, PBlock body) in clauses)
            {
                var next = new PIf(test);
                next.Then.Append(body);
                if (last == null)
                {
                    first = next;
                }
                else
                {
                    last.Else = new PBlock();
                    last.Else.Add(next);
                }
                last = next;
            }
            if (last != null)
            {
                last.Else = new PBlock();
                last.Else.Add(new PJump(PJumpKind.Raise, name, null));
                attempt.Catch.Add(first!);
            }
            else
            {
                attempt.Catch.Add(new PJump(PJumpKind.Raise, name, null));
            }
        }
        block.Add(attempt);
    }
    // ---------------------------------------------------------------------------------------------
    // switch, and goto
    //
    // BrightScript has no switch, and a goto that cannot enter or leave a try block. A switch is a chain of "if" and "else if" inside
    // a block that "break" leaves (BrightScriptCode.cs drops a "break" at the end of a section, which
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
    //       t1 = 0
    //       while true
    //           if t1 <= 0 then
    //               ...
    //           end if
    //           if t1 <= 1 then
    //               ...
    //           end if
    //           exit while
    //       end while
    //
    //   A switch is a chain of tests (IRSwitchChain) in a block that "break" leaves. "goto
    //   case" and "goto default" are a store to the local that holds the value of the switch
    //   and a jump to a loop around that block, as any other jump is.
    //
    // A function without goto has none of this: its code is what it would be if the emitter
    // knew no goto. How a jump out of several loops is written is decided afterwards
    // (BrightScriptCode.cs).
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// The test of a section of a switch that has two values or more: "(value = 1) or
    /// (value = 2)". The chain says which values belong to the section (IRSwitchTest). A switch
    /// is over an integer or a bool (one over strings is over the number of the string that
    /// matched). A section with one value is "value = 5".
    /// </summary>
    private string OneOf(IRSwitchTest test, PBlock block)
    {
        Brs value = Expr(test.Value, block);
        if (!IsSimpleText(value))
        {
            string held = NewTemporary();
            block.Add($"{held} = {value.Text}");
            value = Atom(held);
        }
        return string.Join(" or ", test.Values.Select(constant => $"({value.Text} = {Expr(constant, block).Text})"));
    }
    private void StatementList(IReadOnlyList<IRStatement> statements, PBlock block)
    {
        // The blocks and loops of a list are made before anything in the list is written.
        if (_fn.JumpLists.Count > 0 && _fn.JumpLists.TryGetValue(statements, out IRJumps? jumps))
        {
            foreach (IRJumpBlock jumpBlock in jumps.Blocks) _fn.JumpTargets[jumpBlock] = Track<PTarget>(jumpBlock.IsLoop ? new PLoop(null) : new PLabeled());
        }
        foreach (IRStatement statement in statements) Statement(statement, block);
    }

    private void WriteJumpStates(IRJumpStates states, PBlock block)
    {
        string state = NewTemporary();
        var loop = Track(new PLoop(null));
        _fn.JumpStates[states] = (state, loop);

        // A goto to a part that came before is a loop (yield checks, form 1).
        YieldCheck(loop.Body);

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
}

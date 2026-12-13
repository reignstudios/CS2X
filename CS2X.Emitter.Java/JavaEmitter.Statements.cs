using System.Globalization;
using System.Text.RegularExpressions;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.Java;

// Methods and their statements.
public sealed partial class JavaEmitter
{
    // ---------------------------------------------------------------------------------------------
    // Methods
    // ---------------------------------------------------------------------------------------------

    /// <summary>The state of the method that is being written.</summary>
    private sealed class FunctionState
    {
        public FunctionState(IRMethod method, bool isInstance)
        {
            Method = method;
            IsInstance = isInstance;
        }

        public IRMethod Method { get; }

        /// <summary>True for a Java instance method: "this" is the receiver, and "super" exists.</summary>
        public bool IsInstance { get; }

        /// <summary>What the receiver is called: "this", or the first parameter of a static method.</summary>
        public string This => IsInstance ? "this" : "$this";

        /// <summary>The conversions C# made in this method that Java makes by itself, and that are therefore not written (FindUnwrittenConversions).</summary>
        public HashSet<IRExpression>? Unwritten { get; set; }

        public Dictionary<IRLocal, string> Locals { get; } = new();
        public Dictionary<IRParameter, string> Parameters { get; } = new();
        public HashSet<string> Names { get; } = new(StringComparer.Ordinal);

        /// <summary>Locals and parameters that are passed by reference somewhere: each lives in a holder object, as its field "v".</summary>
        public HashSet<object> Held { get; } = new();

        /// <summary>Struct locals that take over the object of a new value instead of copying it into an object of their own.</summary>
        public HashSet<IRLocal> Adopting { get; } = new();

        /// <summary>
        /// Temporaries of a struct that is made field by field and then read once (a tuple literal),
        /// with the store that comes first. The temporary gets a new object at that store, each time
        /// it runs, so the value it makes is a new one: nothing else has its object.
        /// </summary>
        public Dictionary<IRLocal, IRAssignment> Made { get; } = new();

        /// <summary>The locals the code names: only those are declared.</summary>
        public HashSet<IRLocal> Used { get; } = new();

        /// <summary>The locals that are declared where the program declared them, in their block (FindScopes).</summary>
        public Dictionary<IRLocal, IRLocalScope> Scoped { get; } = new();

        /// <summary>The names that more than one of those locals has: each is in a block of its own.</summary>
        public HashSet<string> SharedNames { get; } = new(StringComparer.Ordinal);

        /// <summary>Variables the emitter needs, with their Java type and the value they start with.</summary>
        public List<(string Type, string Name, string Zero)> Temporaries { get; } = new();

        /// <summary>How many names for pattern variables and for the variables of lambdas were given out.</summary>
        public int Captures;
        public int Catches;
        public bool HasGoto;

        /// <summary>The variable of the innermost catch clause, for "throw;".</summary>
        public string? Caught;

        /// <summary>What "break" of C# leaves, innermost last.</summary>
        public List<JTarget> Breaks { get; } = new();

        /// <summary>What "continue" of C# continues, innermost last; or the block it leaves, where what follows the block is the rest of the round.</summary>
        public List<(JTarget Target, bool Leaves)> Continues { get; } = new();

        /// <summary>The lists of statements whose labels are blocks and loops (the lowered form of their jumps, <see cref="IRJumps"/>).</summary>
        public Dictionary<IReadOnlyList<IRStatement>, IRJumps> JumpLists { get; } = new(ReferenceEqualityComparer.Instance);

        /// <summary>The labeled block or the loop of each such block and loop.</summary>
        public Dictionary<IRJumpBlock, JTarget> JumpTargets { get; } = new();

        /// <summary>The state variable and the loop of the parts of a list that is being written.</summary>
        public Dictionary<IRJumpStates, (string State, JLoop Loop)> JumpStates { get; } = new();

        /// <summary>The selector, the loop and the value that enters a section of a switch that a "goto case" runs again and that is being written.</summary>
        public Dictionary<IRSwitch, (string Selector, JLoop Loop, Func<IRSwitchSection, string> Entry)> Reentered { get; } = new();
    }

    private FunctionState _fn = null!;

    /// <summary>A variable of the method that the emitter needs. It is declared at the top of the method.</summary>
    private string NewTemporary(string javaType, string zero)
    {
        string name = "$t" + (_fn.Temporaries.Count + 1).ToString(CultureInfo.InvariantCulture);
        _fn.Temporaries.Add((javaType, name, zero));
        return name;
    }

    private string UniqueLocal(string name)
    {
        string candidate = _names.Local(name);
        string result = candidate;
        int counter = 2;
        while (!_fn.Names.Add(result)) result = candidate + "_" + (counter++).ToString(CultureInfo.InvariantCulture);
        return result;
    }

    /// <summary>
    /// Writes a method. An instance method of a class or a struct of the program is a Java
    /// instance method. Every other method is static: one of a type whose values are not its
    /// objects takes the receiver as "$this", and so does a constructor, which returns it.
    /// </summary>
    private void WriteMethod(JavaWriter w, IRMethod method)
    {
        bool instance = IsInstanceMethod(method);
        bool constructor = method.Kind == IRMethodKind.Constructor;
        IRType owner = method.DeclaringType;
        _fn = new FunctionState(method, instance);
        _fn.Unwritten = FindUnwrittenConversions(method);
        Analyze(method);

        var parameters = new List<string>();
        if (method.HasThis && !instance) parameters.Add($"{JType(owner)} $this");
        foreach (IRParameter parameter in method.Parameters)
        {
            string name = UniqueLocal(parameter.Name);
            _fn.Parameters.Add(parameter, name);
            parameters.Add($"{ParameterType(parameter)} {name}");
        }
        FindScopes(method);

        // Two locals of C# with one name are in two blocks, of which neither is inside the other.
        // Declared in those blocks they keep the name in Java; a variable of the whole method has a name of its own.
        var shared = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (IRLocal local in method.Locals)
        {
            if (!_fn.Scoped.ContainsKey(local))
            {
                _fn.Locals.Add(local, UniqueLocal(local.Name));
                continue;
            }
            if (shared.TryGetValue(local.Name, out string? name)) _fn.SharedNames.Add(name);
            else shared.Add(local.Name, name = UniqueLocal(local.Name));
            _fn.Locals.Add(local, name);
        }

        var body = new JBlock();

        if (_options.NullChecks && method.HasThis && !instance && !constructor && owner.IsReferenceType)
        {
            // A call on a null reference fails after its arguments were evaluated: when the method is entered.
            // A Java instance method does that by itself; this one is static and takes the receiver.
            body.Add($"if ($this == null) {Runtime}.Hooks.nullReference();");
        }
        foreach (IRJumps jumps in method.Jumps)
        {
            if (jumps.IsLowered && jumps.Statements != null) _fn.JumpLists.Add(jumps.Statements, jumps);
        }
        StatementList(method.Body!.Statements, body);

        // What Java says about the end of the method decides whether something is returned there.
        IRType result = constructor ? owner : method.ReturnType;
        if (JavaCode.Prune(body))
        {
            if (constructor) body.Add(new JJump(JJumpKind.Return, "$this", null));
            else if (!result.IsVoid) body.Add(new JJump(JJumpKind.Return, ZeroText(result), null));
        }

        w.Comment(method.DisplayName);
        w.Open($"public {(instance ? "" : "static ")}{JType(result)} {_names.Method(method)}({string.Join(", ", parameters)})");

        // A variable that is not declared in its block (FindScopes) is declared at the top, with a
        // value: Java wants to see that a variable has a value before it is read.
        foreach (IRParameter parameter in method.Parameters)
        {
            if (!_fn.Held.Contains(parameter)) continue;
            string name = _fn.Parameters[parameter];
            w.Line($"{HolderClass(parameter.Type)} {name}$h = new {HolderClass(parameter.Type)}({name});");
        }
        foreach (IRLocal local in method.Locals)
        {
            if (!_fn.Used.Contains(local) || _fn.Scoped.ContainsKey(local)) continue;
            string name = _fn.Locals[local];
            if (_fn.Held.Contains(local))
            {
                w.Line($"{HolderClass(local.Type)} {name}$h = new {HolderClass(local.Type)}();");
            }
            else if (local.Type.Kind == IRTypeKind.Struct)
            {
                // A local that takes the object of each value it is assigned has none before.
                w.Line(_fn.Adopting.Contains(local) || _fn.Made.ContainsKey(local) ? $"{JType(local.Type)} {name} = null;" : $"{JType(local.Type)} {name} = new {JType(local.Type)}();");
            }
            else
            {
                w.Line($"{JType(local.Type)} {name} = {ZeroText(local.Type)};");
            }
        }
        foreach ((string type, string name, string zero) in _fn.Temporaries) w.Line($"{type} {name} = {zero};");

        JavaCode.Write(body, w);
        w.Close();
    }

    /// <summary>
    /// The locals that are declared where the program declared them: "int over = item - limit;"
    /// in the block of C# it is in, so that the blocks of the program are the scopes of Java.
    /// IntermediateSyntax says which locals are named only from their declaration on
    /// (IRLocalScope); of those, the ones Java can declare there without a cost:
    ///
    ///  * not a local in a holder object (it is passed by reference), and not a struct local that
    ///    has one object for as long as the method runs: in a loop, each would be a new object
    ///    every round. They are declared at the top of the method, where they are made once.
    ///
    /// Everything else is declared at the top as well: the temporaries, the variable of a catch
    /// clause, a variable declared inside an expression ("out var x", a deconstruction), and a
    /// local that a lowered jump separates from its declaration.
    ///
    /// A declaration without a value gets the zero of its type, "int x = 0;": Java does not
    /// follow every path the way C# does, and the value is never read (C# has seen to it that
    /// the local is assigned on every path from its declaration to a read).
    /// </summary>
    private void FindScopes(IRMethod method)
    {
        foreach ((IRLocal local, IRLocalScope scope) in IRLocalScope.Of(method))
        {
            if (_fn.Held.Contains(local)) continue;
            if (local.Type.Kind == IRTypeKind.Struct && !_fn.Adopting.Contains(local) && !_fn.Made.ContainsKey(local)) continue;
            _fn.Scoped.Add(local, scope);
        }
    }

    /// <summary>
    /// Makes the lines that give a local its first value the declaration of the local:
    /// "x = f();" becomes "int x = f();". Where no line is that (the declaration has no value, or
    /// the value needs statements that name the local), the declaration comes first, with the
    /// zero of the type.
    /// </summary>
    private void Declare(IRLocal local, List<string> lines)
    {
        string name = _fn.Locals[local];
        string type = JType(local.Type);
        string start = name + " = ";
        int at = lines.FindIndex(line => line.StartsWith(start, StringComparison.Ordinal));
        if (at >= 0 && !lines.Take(at).Any(line => NamesVariable(line, name)))
        {
            lines[at] = type + " " + lines[at];
            return;
        }
        if (lines.Count == 0 && !_fn.Scoped[local].IsUsed) return;
        string zero = local.Type.Kind == IRTypeKind.Struct ? "null" : ZeroText(local.Type);
        lines.Insert(0, $"{type} {name} = {zero};");
    }

    private static bool NamesVariable(string text, string name)
    {
        return Regex.IsMatch(text, @"(?<![\w$])" + Regex.Escape(name) + @"(?![\w$])");
    }

    /// <summary>True when a list declares a local whose name another local has as well, in itself or in a block that is written without braces.</summary>
    private bool NeedsScope(IReadOnlyList<IRStatement> statements)
    {
        if (_fn.SharedNames.Count == 0) return false;
        foreach (IRStatement statement in statements)
        {
            switch (statement)
            {
                case IRLocalDeclaration declaration when _fn.Scoped.ContainsKey(declaration.Local) && _fn.SharedNames.Contains(_fn.Locals[declaration.Local]):
                    return true;
                case IRBlock block when NeedsScope(block.Statements):
                    return true;
                case IRJumpBlock block when NeedsScope(block.Statements):
                    return true;
            }
        }
        return false;
    }

    /// <summary>
    /// What has to be known about the variables of a method before its code is written:
    ///
    ///  * which are passed by reference (and are not structs): they live in a holder object;
    ///  * which struct locals can take over the object of a new value. Such a local otherwise
    ///    has one object for as long as the method runs, and assigning writes into it. A local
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

        // The same for a switch that is a chain of tests: its sections are the branches.
        foreach (IRSwitchChain chain in method.SwitchChains)
        {
            if (!chain.IsLowered) continue;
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
    /// that made it. Without this each would have an object from the start of the method to its
    /// end, whether the literal is reached or not, and the value would be copied out of it.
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
    private static void Lines(JBlock block, List<string> lines)
    {
        foreach (string line in lines) block.Add(line);
    }

    private void Body(IRStatement statement, JBlock block)
    {
        if (statement is IRBlock nested) StatementList(nested.Statements, block);
        else StatementList(new[] { statement }, block);
    }

    /// <summary>A condition that is evaluated where it stands, every time: what it needs is written with it.</summary>
    private string Condition(IRExpression condition) => Unwrap(Val(condition));

    private void Statement(IRStatement statement, JBlock block)
    {
        switch (statement)
        {
            case IRBlock nested:
                // A block that needs braces was written by the list it is in.
                StatementList(nested.Statements, block);
                break;

            case IREmptyStatement:
            case IRLabel:
                // A label that is jumped to was dealt with by the list it is in.
                break;

            case IRExpressionStatement expressionStatement:
                {
                    var lines = new List<string>();
                    Effects(expressionStatement.Expression, lines);
                    Lines(block, lines);
                    break;
                }

            case IRLocalDeclaration declaration:
                {
                    var lines = new List<string>();
                    if (declaration.Initializer != null) Effects(new IRAssignment(new IRLocalReference(declaration.Local), declaration.Initializer), lines);
                    if (_fn.Scoped.ContainsKey(declaration.Local)) Declare(declaration.Local, lines);
                    Lines(block, lines);
                    break;
                }

            case IRIf conditional:
                {
                    var before = new List<string>();
                    var choice = new JIf(Unwrap(Expr(conditional.Condition, before)));
                    Lines(block, before);
                    Body(conditional.WhenTrue, choice.Then);
                    if (conditional.WhenFalse != null)
                    {
                        choice.Else = new JBlock();
                        Body(conditional.WhenFalse, choice.Else);
                    }
                    block.Add(choice);
                    break;
                }

            case IRWhile loop:
                {
                    // Java refuses the body of a loop whose condition is the constant false.
                    if (loop.Condition is IRLiteral { Value: false }) break;
                    bool forever = loop.Condition is IRLiteral { Value: true };
                    var written = new JLoop(JLoopKind.While, forever ? null : Condition(loop.Condition));
                    Loop(written, loop.Body);
                    block.Add(written);
                    break;
                }

            case IRDoWhile loop:
                {
                    bool forever = loop.Condition is IRLiteral { Value: true };
                    var written = new JLoop(JLoopKind.DoWhile, forever ? null : Condition(loop.Condition));
                    Loop(written, loop.Body);
                    block.Add(written);
                    break;
                }

            case IRFor loop:
                WriteFor(loop, block);
                break;

            case IRSwitch switchStatement:
                WriteSwitch(switchStatement, block);
                break;

            case IRBreak { Target: { } left }:
                // The break of a switch that is a chain of tests: it leaves the block around the chain.
                block.Add(new JJump(JJumpKind.Break, null, _fn.JumpTargets[left]));
                break;

            case IRBreak:
                if (_fn.Breaks.Count == 0) throw new JavaEmitException($"Internal error: a break outside a loop in '{_fn.Method.DisplayName}'.");
                block.Add(new JJump(JJumpKind.Break, null, _fn.Breaks[^1]));
                break;

            case IRContinue:
                {
                    if (_fn.Continues.Count == 0) throw new JavaEmitException($"Internal error: a continue outside a loop in '{_fn.Method.DisplayName}'.");
                    (JTarget target, bool leaves) = _fn.Continues[^1];
                    block.Add(new JJump(leaves ? JJumpKind.Break : JJumpKind.Continue, null, target));
                    break;
                }

            case IRReturn returned:
                if (returned.Value == null)
                {
                    block.Add(new JJump(JJumpKind.Return, _fn.Method.Kind == IRMethodKind.Constructor ? "$this" : null, null));
                }
                else
                {
                    var before = new List<string>();
                    string value = Unwrap(ReturnValue(returned.Value, before));
                    Lines(block, before);
                    block.Add(new JJump(JJumpKind.Return, value, null));
                }
                break;

            case IRJumpBlock jumpBlock:
                {
                    // The blocks of labels were made by the list they are in; the ones of a switch that is a chain are made here.
                    if (!_fn.JumpTargets.TryGetValue(jumpBlock, out JTarget? target))
                    {
                        target = jumpBlock.IsLoop ? new JLoop(JLoopKind.While, null) : new JLabeled();
                        _fn.JumpTargets.Add(jumpBlock, target);
                    }
                    StatementList(jumpBlock.Statements, target.Body, own: jumpBlock.IsLoop);

                    // The loop runs once unless a goto continues it. Where Java cannot reach this, it is taken out again.
                    if (jumpBlock.IsLoop) target.Body.Add(new JJump(JJumpKind.Break, null, target));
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
                        block.Add(new JJump(jumpBlock.IsLoop ? JJumpKind.Continue : JJumpKind.Break, null, _fn.JumpTargets[jumpBlock]));
                        break;
                    case IRJumpStates states:
                        {
                            (string state, JLoop again) = _fn.JumpStates[states];
                            block.Add($"{state} = {jump.Part.ToString(CultureInfo.InvariantCulture)};");
                            block.Add(new JJump(JJumpKind.Continue, null, again));
                            break;
                        }
                    case IRSwitch { Chain.IsLowered: true }:
                        // The chain has no value that reaches "default" (IRSwitchChain).
                        throw new JavaEmitException("A switch that has a case for every value of its type and a 'goto default' is not supported by the Java target.");
                    case IRSwitch entered:
                        {
                            (string selector, JLoop again, Func<IRSwitchSection, string> entry) = _fn.Reentered[entered];
                            block.Add($"{selector} = {entry(jump.Section!)};");
                            block.Add(new JJump(JJumpKind.Continue, null, again));
                            break;
                        }
                    default:
                        throw new JavaEmitException(
                            $"'{_fn.Method.DisplayName}' has a goto to the label '{jump.Label}', which is inside another switch section and not at its start. The Java target does not support that jump yet.");
                }
                break;

            case IRThrow thrown:
                if (thrown.Value != null)
                {
                    var before = new List<string>();
                    string value = Unwrap(Expr(thrown.Value, before));
                    Lines(block, before);
                    block.Add(new JJump(JJumpKind.Throw, value, null));
                }
                else if (_fn.Caught != null)
                {
                    block.Add(new JJump(JJumpKind.Throw, _fn.Caught, null));
                }
                else
                {
                    throw new JavaEmitException($"Internal error: a rethrow outside a catch clause in '{_fn.Method.DisplayName}'.");
                }
                break;

            case IRTry tryStatement:
                WriteTry(tryStatement, block);
                break;

            case IRUsing usingStatement:
                {
                    // "try { body } finally { dispose }": Java runs the finally block however the body is left.
                    var attempt = new JTry();
                    StatementList(usingStatement.Body.Statements, attempt.Body);
                    attempt.Finally = new JBlock();
                    Statement(usingStatement.Dispose, attempt.Finally);
                    block.Add(attempt);
                    break;
                }

            case IRLock lockStatement:
                WriteLock(lockStatement, block);
                break;

            default:
                throw new JavaEmitException($"Statement '{statement.GetType().Name}' is not handled by the Java emitter.");
        }
    }

    private void Loop(JLoop loop, IRStatement body)
    {
        _fn.Breaks.Add(loop);
        _fn.Continues.Add((loop, false));
        Body(body, loop.Body);
        _fn.Continues.RemoveAt(_fn.Continues.Count - 1);
        _fn.Breaks.RemoveAt(_fn.Breaks.Count - 1);
    }

    private void WriteFor(IRFor loop, JBlock block)
    {
        var declarations = new List<IRLocalDeclaration>();
        foreach (IRStatement initializer in loop.Initializers)
        {
            if (initializer is IRLocalDeclaration declaration && _fn.Scoped.ContainsKey(declaration.Local)) declarations.Add(declaration);
        }
        if (declarations.Count == 0)
        {
            WriteFor(loop, block, declarations);
            return;
        }

        // The loop declares variables. "for (int i = 0; ...)" where the header can declare them all;
        // otherwise they are declared in front of the loop, in a block of their own: they end with the loop.
        var scope = new JBlock();
        if (WriteFor(loop, scope, declarations))
        {
            foreach (JStatement statement in scope.Statements) block.Add(statement);
        }
        else
        {
            scope.Braces = true;
            block.Add(scope);
        }
    }

    /// <summary>Writes a "for". True when its header declares the variables of the loop.</summary>
    private bool WriteFor(IRFor loop, JBlock block, List<IRLocalDeclaration> declarations)
    {
        // "for (i = 0; ...)": what the program wrote in the header stays there, where each part is one expression
        // Java accepts there.
        var starts = new List<string>();
        bool inHeader = loop.Initializers.Count > 0 && loop.Initializers.All(initializer => initializer is IRLocalDeclaration { Initializer: not null });
        foreach (IRStatement initializer in loop.Initializers)
        {
            if (!inHeader)
            {
                Statement(initializer, block);
                continue;
            }
            var declaration = (IRLocalDeclaration)initializer;
            Effects(new IRAssignment(new IRLocalReference(declaration.Local), declaration.Initializer!), starts);
        }
        static bool IsOneExpression(string step) => step.EndsWith(';') && !step.Contains('{') && step.IndexOf(';') == step.Length - 1;
        bool asStarts = inHeader;
        inHeader = inHeader && starts.Count == loop.Initializers.Count && starts.TrueForAll(IsOneExpression);

        // The variables as statements: each is declared where it gets its value.
        void DeclareInFront()
        {
            foreach (IRLocalDeclaration declaration in declarations)
            {
                if (asStarts) Declare(declaration.Local, starts);
            }
        }

        if (loop.Condition is IRLiteral { Value: false })
        {
            DeclareInFront();
            Lines(block, starts);
            return false;
        }
        bool forever = loop.Condition == null || loop.Condition is IRLiteral { Value: true };
        string? condition = forever ? null : Condition(loop.Condition!);

        // What is done after each round is in the header of the loop where each part is one
        // expression Java accepts there, so that "continue" is the one of Java.
        var steps = new List<string>();
        foreach (IRExpression increment in loop.Increments) Effects(increment, steps);
        if (steps.TrueForAll(IsOneExpression))
        {
            // "for (int i = 0, n = 5; ...)": one type, and every part gives its variable a value.
            bool declares = inHeader && declarations.Count == loop.Initializers.Count;
            for (int i = 0; declares && i < declarations.Count; i++)
            {
                declares = JType(declarations[i].Local.Type) == JType(declarations[0].Local.Type)
                    && starts[i].StartsWith(_fn.Locals[declarations[i].Local] + " = ", StringComparison.Ordinal);
            }
            if (declares)
            {
                starts[0] = JType(declarations[0].Local.Type) + " " + starts[0];
            }
            else if (declarations.Count > 0)
            {
                DeclareInFront();
                inHeader = false;
            }

            var written = new JLoop(JLoopKind.For, condition) { Update = string.Join(", ", steps.Select(step => step.Substring(0, step.Length - 1))) };
            if (inHeader) written.Initializers = string.Join(", ", starts.Select(start => start.Substring(0, start.Length - 1)));
            else Lines(block, starts);
            Loop(written, loop.Body);
            block.Add(written);
            return declares;
        }
        DeclareInFront();
        Lines(block, starts);

        // Otherwise the body is a block that "continue" leaves, and the rest of the round follows it.
        var outer = new JLoop(JLoopKind.While, condition);
        var round = new JLabeled();
        _fn.Breaks.Add(outer);
        _fn.Continues.Add((round, true));
        Body(loop.Body, round.Body);
        _fn.Continues.RemoveAt(_fn.Continues.Count - 1);
        _fn.Breaks.RemoveAt(_fn.Breaks.Count - 1);
        outer.Body.Add(round);
        Lines(outer.Body, steps);
        block.Add(outer);
        return false;
    }

    // ---------------------------------------------------------------------------------------------
    // Exceptions
    //
    // System.Exception is a Java exception (it extends cs2x.runtime.Thrown, which is a
    // RuntimeException), so "throw", "try", "catch" and "finally" are those of Java. A catch
    // clause of C# only sees an exception of C#: an error of Java itself (the use of a null
    // reference in a build without null checks, a stack that is full) is no System.Exception
    // and passes every clause, and "finally" still runs.
    // ---------------------------------------------------------------------------------------------

    private void WriteTry(IRTry tryStatement, JBlock block)
    {
        var attempt = new JTry();
        if (TranslatesErrors && tryStatement.Catches.Count > 0)
        {
            // An error of Java that a check option of the build stands for becomes the exception of C# here,
            // before the clauses see it (JavaEmitter.Checks.cs).
            string error = "$e" + (++_fn.Catches).ToString(CultureInfo.InvariantCulture);
            var inner = new JTry();
            StatementList(tryStatement.Body.Statements, inner.Body);
            var translate = new JBlock();
            translate.Add(new JJump(JJumpKind.Throw, $"{Runtime}.Hooks.translate({error})", null));
            inner.Catches.Add(($"java.lang.RuntimeException {error}", translate));
            attempt.Body.Add(inner);
        }
        else
        {
            StatementList(tryStatement.Body.Statements, attempt.Body);
        }

        var caught = new List<IRType>();
        foreach (IRCatch handler in tryStatement.Catches)
        {
            // "catch" without a type catches every exception of C#, not everything Java can throw.
            IRType type = ReferenceEquals(handler.ExceptionType, _program.ObjectType) && _program.ExceptionType != null ? _program.ExceptionType : handler.ExceptionType;

            // Java refuses a clause that an earlier one leaves nothing for.
            if (caught.Exists(earlier => ReferenceEquals(earlier, type) || type.IsSubclassOf(earlier))) continue;
            caught.Add(type);

            string name = "$e" + (++_fn.Catches).ToString(CultureInfo.InvariantCulture);
            string? outer = _fn.Caught;
            _fn.Caught = name;
            var body = new JBlock();
            if (handler.Local != null) body.Add($"{LocalPlace(handler.Local)} = {name};");
            StatementList(handler.Body.Statements, body);
            _fn.Caught = outer;

            string javaType = IsEmittedClass(type) ? _names.Type(type) : Runtime + ".Thrown";
            attempt.Catches.Add(($"{javaType} {name}", body));
        }

        if (tryStatement.Finally != null)
        {
            attempt.Finally = new JBlock();
            StatementList(tryStatement.Finally.Statements, attempt.Finally);
        }

        if (attempt.Catches.Count == 0 && attempt.Finally == null)
        {
            attempt.Body.Braces = NeedsScope(tryStatement.Body.Statements);
            block.Add(attempt.Body);
        }
        else
        {
            block.Add(attempt);
        }
    }

    // ---------------------------------------------------------------------------------------------
    // switch, and goto
    //
    // Java has no goto. This emitter takes the lowered form of every jump, which
    // IntermediateSyntax has (IRJumps) and which says what a goto is by where its label is:
    //
    //   forward, to a label later in the same list of statements (or out of statements nested in
    //   that list): the statements from the goto up to the label are a block (IRJumpBlock),
    //   written as a labeled block, and the goto is a "break" out of it.
    //
    //       $j1: {                         if (x) goto done;
    //           if (x) break $j1;          work();
    //           work();                done:
    //       }                              ...
    //
    //   backward: the statements from the label on are a block that is a loop and runs once,
    //   written as a labeled loop, and the goto is a "continue" of it.
    //
    //       $j1: while (true) {        again:
    //           work();                    work();
    //           if (x) continue $j1;       if (x) goto again;
    //           break;
    //       }
    //
    //   Where the blocks and loops of a list do not nest (a jump into the statements a backward
    //   jump repeats), the list is parts (IRJumpStates), written as a loop around a switch over a
    //   state variable: every part is a case, and a goto sets the state and continues the loop.
    //
    //       $t1 = 0;
    //       $j1: while (true) {
    //           switch ($t1) {
    //               case 0: ...
    //               case 1: ...            (falls through from case 0, as the code did)
    //           }
    //           break;
    //       }
    //
    //   "goto case" and "goto default": the goto names the switch and the section. The value
    //   the switch is over is kept in a variable, the goto sets it to the value of that case and
    //   runs the switch again. That is for a switch Java has. One over a type it has no switch
    //   for is a chain of tests (IRSwitchChain) in a block that "break" leaves, and its "goto
    //   case" is a store and a jump to a loop around that block, as any other jump is.
    //
    // "break"/"continue" with a label reach their statement from any depth, through try blocks
    // too (Java runs their finally blocks). A method without goto has none of this: its code is
    // what it would be if the emitter knew no goto.
    //
    // What Java can reach of the result is decided afterwards, on the statements (JavaCode.cs).
    // ---------------------------------------------------------------------------------------------

    /// <param name="own">
    /// True when the Java block the list is written into holds this list and nothing else. False
    /// where what follows the list can be in the same block (a labeled block that is written
    /// without its braces when nothing leaves it, the parts of a list, which are the cases of one switch).
    /// </param>
    private void StatementList(IReadOnlyList<IRStatement> statements, JBlock block, bool own = true)
    {
        // The blocks and loops of a list are made before anything in the list is written.
        if (_fn.JumpLists.Count > 0 && _fn.JumpLists.TryGetValue(statements, out IRJumps? jumps))
        {
            foreach (IRJumpBlock jumpBlock in jumps.Blocks) _fn.JumpTargets[jumpBlock] = jumpBlock.IsLoop ? new JLoop(JLoopKind.While, null) : new JLabeled();
        }
        for (int i = 0; i < statements.Count; i++)
        {
            if (statements[i] is IRBlock nested)
            {
                // A block between other statements has braces where the program wrote them, and where
                // it declares a variable whose name is declared again after it. A block that is all
                // of its list, or the end of it, needs none for that: the braces of the list are its own.
                bool last = own && i == statements.Count - 1;
                bool braces = nested.IsWritten ? !(own && statements.Count == 1) : !last && NeedsScope(nested.Statements);
                if (braces)
                {
                    var scope = new JBlock { Braces = true };
                    StatementList(nested.Statements, scope);
                    block.Add(scope);
                    continue;
                }
            }
            Statement(statements[i], block);
        }
    }

    private void WriteJumpStates(IRJumpStates states, JBlock block)
    {
        string state = NewTemporary("int", "0");
        var loop = new JLoop(JLoopKind.While, null);
        var choice = new JSwitch(state, arrows: false);
        _fn.JumpStates[states] = (state, loop);

        for (int i = 0; i < states.Parts.Count; i++)
        {
            var current = new JCase();
            current.Labels.Add(i.ToString(CultureInfo.InvariantCulture));
            choice.Cases.Add(current);
            StatementList(states.Parts[i].Statements, current.Body, own: false);
        }

        block.Add($"{state} = 0;");
        loop.Body.Add(choice);
        loop.Body.Add(new JJump(JJumpKind.Break, null, loop));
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
            string text = Unwrap(Literal(type, candidate));
            if (!taken.Contains(text)) return text;
            if (Kind(type) == Number.Bool && candidate == 1) break;
        }
        throw new JavaEmitException("A switch that has a case for every value of its type and a 'goto default' is not supported by the Java target.");
    }

    /// <summary>
    /// True for a type Java has a switch over: byte, short, char and int. A switch over anything
    /// else reaches the emitter as a chain of tests (the lowered form, IRSwitchChain).
    /// </summary>
    private static bool HasJavaSwitch(IRType type) => Kind(type) is Number.I8 or Number.U8 or Number.I16 or Number.U16 or Number.I32 or Number.U32;

    private void WriteSwitch(IRSwitch switchStatement, JBlock block)
    {
        IRType valueType = switchStatement.Value.Type;
        if (!HasJavaSwitch(valueType)) throw new JavaEmitException($"Internal error: a switch over '{valueType.FullName}' in '{_fn.Method.DisplayName}' that is not a chain of tests.");

        // A label is written in the type of the value, whatever type the constant has.
        Func<IRLiteral, string> caseLabel = label => Unwrap(Literal(valueType, label.Value));

        var before = new List<string>();
        string value = Unwrap(Expr(switchStatement.Value, before));
        Lines(block, before);

        JBlock into = block;
        JLoop? loop = null;
        if (switchStatement.IsReentered)
        {
            // "goto case" and "goto default" in it: the value is kept, and the switch can run again.
            // A value that is no case of the switch reaches "default".
            string selector = NewTemporary(JType(valueType), ZeroText(valueType));
            block.Add($"{selector} = {value};");
            value = selector;
            loop = new JLoop(JLoopKind.While, null);
            _fn.Reentered[switchStatement] = (value, loop, section => section.Labels.Count > 0 ? caseLabel(section.Labels[0]) : UnusedLabel(switchStatement, caseLabel));
            into = loop.Body;
        }

        // With arrows: no section falls into the next, as in C#.
        var choice = new JSwitch(value, arrows: true);
        _fn.Breaks.Add(choice);
        for (int i = 0; i < switchStatement.Sections.Count; i++)
        {
            IRSwitchSection section = switchStatement.Sections[i];
            var each = new JCase { IsDefault = section.IsDefault };
            foreach (IRLiteral label in section.Labels) each.Labels.Add(caseLabel(label));
            StatementList(section.Body, each.Body);
            choice.Cases.Add(each);
        }
        _fn.Breaks.RemoveAt(_fn.Breaks.Count - 1);
        if (choice.Cases.Count > 0) into.Add(choice);

        if (loop != null)
        {
            loop.Body.Add(new JJump(JJumpKind.Break, null, loop));
            block.Add(loop);
        }
    }
}

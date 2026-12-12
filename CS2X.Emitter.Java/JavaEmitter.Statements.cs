using System.Globalization;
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

        /// <summary>What a goto to a label is, for the labels in scope.</summary>
        public Dictionary<string, Action<JBlock>> Gotos { get; } = new(StringComparer.Ordinal);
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
        Analyze(method);

        var parameters = new List<string>();
        if (method.HasThis && !instance) parameters.Add($"{JType(owner)} $this");
        foreach (IRParameter parameter in method.Parameters)
        {
            string name = UniqueLocal(parameter.Name);
            _fn.Parameters.Add(parameter, name);
            parameters.Add($"{ParameterType(parameter)} {name}");
        }
        foreach (IRLocal local in method.Locals) _fn.Locals.Add(local, UniqueLocal(local.Name));

        var body = new JBlock();
        if (AsksOnEntry(method))
        {
            // An instance method of a value type can be the first code of the type that runs; a static method that
            // a delegate is made from can run on another thread while the static constructor still does.
            body.Add($"{_names.Type(owner)}.$init();");
        }
        if (_options.NullChecks && method.HasThis && !instance && !constructor && owner.IsReferenceType)
        {
            // A call on a null reference fails after its arguments were evaluated: when the method is entered.
            // A Java instance method does that by itself; this one is static and takes the receiver.
            body.Add($"if ($this == null) {Runtime}.Hooks.nullReference();");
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

        // Every variable is declared at the top, with a value: the code has no blocks of its own
        // for them, and Java wants to see that a variable has a value before it is read.
        foreach (IRParameter parameter in method.Parameters)
        {
            if (!_fn.Held.Contains(parameter)) continue;
            string name = _fn.Parameters[parameter];
            w.Line($"{HolderClass(parameter.Type)} {name}$h = new {HolderClass(parameter.Type)}({name});");
        }
        foreach (IRLocal local in method.Locals)
        {
            if (!_fn.Used.Contains(local)) continue;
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
                // No braces: every variable is declared at the top of the method.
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
                if (declaration.Initializer != null)
                {
                    var lines = new List<string>();
                    Effects(new IRAssignment(new IRLocalReference(declaration.Local), declaration.Initializer), lines);
                    Lines(block, lines);
                }
                break;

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

            case IRGoto jump:
                if (!_fn.Gotos.TryGetValue(jump.Label, out Action<JBlock>? write))
                {
                    throw new JavaEmitException(
                        $"'{_fn.Method.DisplayName}' has a goto to the label '{jump.Label}', which is inside another switch section and not at its start. The Java target does not support that jump yet.");
                }
                write(block);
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
        foreach (IRStatement initializer in loop.Initializers) Statement(initializer, block);
        if (loop.Condition is IRLiteral { Value: false }) return;
        bool forever = loop.Condition == null || loop.Condition is IRLiteral { Value: true };
        string? condition = forever ? null : Condition(loop.Condition!);

        // What is done after each round is in the header of the loop where each part is one
        // expression Java accepts there, so that "continue" is the one of Java.
        var steps = new List<string>();
        foreach (IRExpression increment in loop.Increments) Effects(increment, steps);
        if (steps.TrueForAll(step => step.EndsWith(';') && !step.Contains('{') && step.IndexOf(';') == step.Length - 1))
        {
            var written = new JLoop(JLoopKind.For, condition) { Update = string.Join(", ", steps.Select(step => step.Substring(0, step.Length - 1))) };
            Loop(written, loop.Body);
            block.Add(written);
            return;
        }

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

        if (attempt.Catches.Count == 0 && attempt.Finally == null) block.Add(attempt.Body);
        else block.Add(attempt);
    }

    // ---------------------------------------------------------------------------------------------
    // switch, and goto
    //
    // Java has no goto. What a goto becomes depends on where its label is:
    //
    //   forward, to a label later in the same list of statements (or out of statements nested in
    //   that list): the statements from the goto up to the label are a labeled block, and the
    //   goto is a "break" out of it.
    //
    //       $j1: {                         if (x) goto done;
    //           if (x) break $j1;          work();
    //           work();                done:
    //       }                              ...
    //
    //   backward: the statements from the label on are a labeled loop that runs once, and the
    //   goto is a "continue" of it.
    //
    //       $j1: while (true) {        again:
    //           work();                    work();
    //           if (x) continue $j1;       if (x) goto again;
    //           break;
    //       }
    //
    //   Blocks and loops of several labels must nest. A block is made to begin early enough for
    //   that, so jumps forward always nest, and so does a jump forward out of a loop. Where they
    //   still do not (a jump into the statements a backward jump repeats), that one list becomes
    //   a loop around a switch over a state variable: every label is a case, and a goto sets
    //   the state and continues the loop.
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
    //   "goto case" and "goto default": the label is the start of a switch section. The value
    //   the switch is over is kept in a variable, the goto sets it to the value of that case and
    //   runs the switch again.
    //
    // A label's scope is the block it is in, so every goto to it is in that list of statements
    // or nested in it, and "break"/"continue" with a label reach it from any depth, through try
    // blocks too (Java runs their finally blocks). A method without goto has none of this: its
    // code is what it would be if the emitter knew no goto.
    //
    // What Java can reach of the result is decided afterwards, on the statements (JavaCode.cs).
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
        public JTarget Target = null!;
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

    private void StatementList(IReadOnlyList<IRStatement> statements, JBlock block)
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

        var saved = new Dictionary<string, Action<JBlock>>(_fn.Gotos, StringComparer.Ordinal);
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
        foreach (KeyValuePair<string, Action<JBlock>> entry in saved) _fn.Gotos.Add(entry.Key, entry.Value);
    }

    private void WriteNestedJumps(List<IRStatement> list, List<Interval> intervals, Dictionary<string, Interval> blocks, Dictionary<string, Interval> loops, JBlock block)
    {
        foreach (Interval interval in intervals) interval.Target = interval.IsLoop ? new JLoop(JLoopKind.While, null) : new JLabeled();

        // Which goto means what depends on where it is: before the label it leaves the block, after it it continues the loop.
        void SetGotos(int index)
        {
            foreach (KeyValuePair<string, Interval> forward in blocks)
            {
                JTarget target = forward.Value.Target;
                if (index <= forward.Value.End) _fn.Gotos[forward.Key] = into => into.Add(new JJump(JJumpKind.Break, null, target));
            }
            foreach (KeyValuePair<string, Interval> backward in loops)
            {
                JTarget target = backward.Value.Target;
                if (index >= backward.Value.Start) _fn.Gotos[backward.Key] = into => into.Add(new JJump(JJumpKind.Continue, null, target));
            }
        }

        var open = new HashSet<Interval>();
        void Range(int from, int to, JBlock into)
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

                // The loop runs once unless a goto continues it. Where Java cannot reach this, it is taken out again.
                if (next.IsLoop) next.Target.Body.Add(new JJump(JJumpKind.Break, null, next.Target));
                into.Add(next.Target);
                i = next.End + 1;
            }
        }

        Range(0, list.Count - 1, block);
    }

    private void WriteStateMachine(List<IRStatement> list, List<string> labels, Dictionary<string, int> positions, JBlock block)
    {
        string state = NewTemporary("int", "0");
        var loop = new JLoop(JLoopKind.While, null);
        var choice = new JSwitch(state, arrows: false);
        var cases = new Dictionary<int, int>();
        for (int i = 0; i < labels.Count; i++)
        {
            string number = (i + 1).ToString(CultureInfo.InvariantCulture);
            cases[positions[labels[i]]] = i + 1;
            _fn.Gotos[labels[i]] = into =>
            {
                into.Add($"{state} = {number};");
                into.Add(new JJump(JJumpKind.Continue, null, loop));
            };
        }

        var current = new JCase();
        current.Labels.Add("0");
        choice.Cases.Add(current);
        for (int i = 0; i < list.Count; i++)
        {
            if (cases.TryGetValue(i, out int number))
            {
                current = new JCase();
                current.Labels.Add(number.ToString(CultureInfo.InvariantCulture));
                choice.Cases.Add(current);
            }
            else
            {
                Statement(list[i], current.Body);
            }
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

    private void WriteSwitch(IRSwitch switchStatement, JBlock block)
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

        var saved = new Dictionary<string, Action<JBlock>>(_fn.Gotos, StringComparer.Ordinal);
        IRType valueType = switchStatement.Value.Type;

        // A label is written in the type of the value, whatever type the constant has.
        Func<IRLiteral, string> caseLabel = label => Unwrap(Literal(valueType, label.Value));

        // Java has a switch over byte, short, char and int. Over anything else it is a chain of ifs.
        bool native = Kind(valueType) is Number.I8 or Number.U8 or Number.I16 or Number.U16 or Number.I32 or Number.U32;

        var before = new List<string>();
        string value = Unwrap(Expr(switchStatement.Value, before));
        Lines(block, before);

        JBlock into = block;
        JLoop? loop = null;
        if (entries.Count > 0 || !native)
        {
            string selector = NewTemporary(JType(valueType), ZeroText(valueType));
            block.Add($"{selector} = {value};");
            value = selector;
        }
        if (entries.Count > 0)
        {
            JLoop again = loop = new JLoop(JLoopKind.While, null);
            string selector = value;
            foreach (KeyValuePair<string, IRSwitchSection> entry in entries)
            {
                // A value that is no case of the switch reaches "default".
                string target = entry.Value.Labels.Count > 0 ? caseLabel(entry.Value.Labels[0]) : UnusedLabel(switchStatement, caseLabel);
                _fn.Gotos[entry.Key] = jump =>
                {
                    jump.Add($"{selector} = {target};");
                    jump.Add(new JJump(JJumpKind.Continue, null, again));
                };
            }
            into = loop.Body;
        }

        if (native)
        {
            // With arrows: no section falls into the next, as in C#.
            var choice = new JSwitch(value, arrows: true);
            _fn.Breaks.Add(choice);
            for (int i = 0; i < switchStatement.Sections.Count; i++)
            {
                IRSwitchSection section = switchStatement.Sections[i];
                var each = new JCase { IsDefault = section.IsDefault };
                foreach (IRLiteral label in section.Labels) each.Labels.Add(caseLabel(label));
                StatementList(bodies[i], each.Body);
                choice.Cases.Add(each);
            }
            _fn.Breaks.RemoveAt(_fn.Breaks.Count - 1);
            if (choice.Cases.Count > 0) into.Add(choice);
        }
        else
        {
            // A block that "break" leaves, with one if for each section; "default" is what is left.
            var choice = new JLabeled();
            _fn.Breaks.Add(choice);
            JBlock current = choice.Body;
            int fallback = -1;
            for (int i = 0; i < switchStatement.Sections.Count; i++)
            {
                IRSwitchSection section = switchStatement.Sections[i];
                if (section.IsDefault)
                {
                    fallback = i;
                    continue;
                }
                var test = new JIf(string.Join(" || ", section.Labels.Select(label => $"{value} == {caseLabel(label)}")));
                StatementList(bodies[i], test.Then);
                test.Else = new JBlock();
                current.Add(test);
                current = test.Else;
            }
            if (fallback >= 0) StatementList(bodies[fallback], current);
            _fn.Breaks.RemoveAt(_fn.Breaks.Count - 1);
            into.Add(choice);
        }

        if (loop != null)
        {
            loop.Body.Add(new JJump(JJumpKind.Break, null, loop));
            block.Add(loop);
        }

        _fn.Gotos.Clear();
        foreach (KeyValuePair<string, Action<JBlock>> entry in saved) _fn.Gotos.Add(entry.Key, entry.Value);
    }
}

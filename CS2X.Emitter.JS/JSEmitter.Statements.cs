using System.Globalization;
using System.Text.RegularExpressions;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.JS;

public sealed partial class JSEmitter
{
    // ---------------------------------------------------------------------------------------------
    // Functions
    // ---------------------------------------------------------------------------------------------

    /// <summary>What a JavaScript "break" or "continue" without a label would leave or continue.</summary>
    private sealed class JumpTarget
    {
        /// <summary>True for a loop or a switch the emitter wrote for a goto: C#'s break and continue do not mean it.</summary>
        public bool Synthetic;
        public bool IsLoop;

        /// <summary>The line of its header in the function's writer, where a label goes when one is needed.</summary>
        public int Line;
        public string? Label;
    }

    /// <summary>The state of the function that is being written.</summary>
    private sealed class FunctionState
    {
        public FunctionState(IRMethod method) => Method = method;

        public IRMethod Method { get; }

        /// <summary>The statements of the function. One writer for all of them, so a line that is written can still get a label.</summary>
        public JSWriter Body { get; } = new();
        public Dictionary<IRLocal, string> Locals { get; } = new();
        public Dictionary<IRParameter, string> Parameters { get; } = new();
        public HashSet<string> Names { get; } = new(StringComparer.Ordinal);

        /// <summary>Locals and parameters that are passed by reference somewhere: each lives in a holder object, as its field "v".</summary>
        public HashSet<object> Held { get; } = new();

        /// <summary>Struct locals that take over the object of a new value instead of copying it into an object of their own.</summary>
        public HashSet<IRLocal> Adopting { get; } = new();

        /// <summary>True when the function can be running more than once at the same time (JSEmitter.Results.cs).</summary>
        public bool Reentrant;

        /// <summary>Struct locals whose object is made once, when the program starts.</summary>
        public HashSet<IRLocal> StaticLocals { get; } = new();

        /// <summary>The expressions whose temporary object must be a new one each time.</summary>
        public HashSet<IRExpression> FreshSites { get; } = new();

        /// <summary>The temporary objects of the function that are made once, by type, and how many of each the statement that is being written has taken.</summary>
        public Dictionary<IRType, List<string>> Scratch { get; } = new();
        public Dictionary<IRType, int> ScratchUsed { get; } = new();
        public int ScratchCount;

        /// <summary>The objects of locals that are made once, by the name the code has for them; one the code does not name in the end is not made.</summary>
        public List<(string Name, IRLocal Local)> Made { get; } = new();

        /// <summary>How often each local is referred to, counted when it is first asked for.</summary>
        public Dictionary<IRLocal, int>? Uses;

        /// <summary>Where a "return" of a struct puts the value: "$r", or the object the body of a function with a try statement returns.</summary>
        public string Result = "$r";
        public bool ResultIsExclusive;

        /// <summary>Temporaries that hold the result of integer arithmetic: the engine knows them to be 32-bit integers (JSEmitter.Wide.cs).</summary>
        public HashSet<string> Integers { get; } = new(StringComparer.Ordinal);

        /// <summary>How many try statements with a finally block (and using statements) the statement that is being written is inside.</summary>
        public int Finally;

        /// <summary>True when a 64-bit result is returned from inside such a statement: the body is a block the return leaves (<see cref="WideReturn"/>).</summary>
        public bool ReturnBlock;

        /// <summary>Variables the emitter needs: temporaries, and the state of a goto.</summary>
        public List<string> Variables { get; } = new();
        public int Temporaries;
        public int Labels;
        public int Catches;
        public int States;
        public bool HasGoto;

        /// <summary>The variable of the innermost catch clause, for "throw;".</summary>
        public string? Caught;

        public List<JumpTarget> Targets { get; } = new();

        /// <summary>What a goto to a label is, for the labels in scope.</summary>
        public Dictionary<string, string> Gotos { get; } = new(StringComparer.Ordinal);
    }

    private FunctionState _fn = null!;

    private string NewTemporary()
    {
        string name = "$t" + (++_fn.Temporaries).ToString(CultureInfo.InvariantCulture);
        _fn.Variables.Add(name);
        return name;
    }

    private string NewLabel() => "$j" + (++_fn.Labels).ToString(CultureInfo.InvariantCulture);

    private string NewState(string prefix)
    {
        string name = prefix + (++_fn.States).ToString(CultureInfo.InvariantCulture);
        _fn.Variables.Add(name);
        return name;
    }

    private string UniqueLocal(string name)
    {
        string candidate = JSNames.Local(name);
        string result = candidate;
        int counter = 2;
        while (_fn.Names.Contains(result) || _names.IsGlobal(result)) result = candidate + "_" + (counter++).ToString(CultureInfo.InvariantCulture);
        _fn.Names.Add(result);
        return result;
    }

    private string GenerateCode()
    {
        var w = new JSWriter();
        foreach (IRType type in _types)
        {
            foreach (IRMethod method in type.Methods)
            {
                if (HasBody(method)) WriteFunction(w, method);
            }
        }
        return w.ToString();
    }

    private void WriteFunction(JSWriter w, IRMethod method)
    {
        _fn = new FunctionState(method) { Reentrant = IsReentrant(method) };
        Analyze(method);

        // The body of a function that returns a struct and has a try statement returns an object of its own (JSEmitter.Results.cs, 1).
        string function = _names.Method(method);
        bool resultBody = HasResultBody(method);
        if (resultBody)
        {
            _fn.ResultIsExclusive = true;
            if (_fn.Reentrant)
            {
                _fn.Result = $"new {_names.Type(method.ReturnType)}()";
            }
            else
            {
                _fn.Result = function + "$$0";
                _storage.Line($"var {_fn.Result} = new {_names.Type(method.ReturnType)}();");
            }
        }

        var parameters = new List<string>();
        if (method.HasThis) parameters.Add("$this");

        // The value of a long or ulong is two parameters (JSEmitter.Wide.cs).
        if (method.HasThis && IsWide(method.DeclaringType)) parameters.Add("$this$hi");
        if (ReturnsStruct(method) && !resultBody) parameters.Add("$r");
        foreach (IRParameter parameter in method.Parameters)
        {
            string name = UniqueLocal(parameter.Name);
            _fn.Parameters.Add(parameter, name);
            if (parameter.IsByReference && parameter.Type.Kind != IRTypeKind.Struct)
            {
                parameters.Add(name + "$o");
                parameters.Add(name + "$k");
                if (IsWide(parameter.Type)) parameters.Add(name + "$j");
            }
            else
            {
                parameters.Add(name);
                if (IsWide(parameter.Type)) parameters.Add(High(name));
            }
        }
        JSWriter body = _fn.Body;
        foreach (IRLocal local in method.Locals)
        {
            string name = UniqueLocal(local.Name);
            if (_fn.StaticLocals.Contains(local))
            {
                // The object is made once, and the code names it where it is.
                name = function + "$$" + name;
                _fn.Made.Add((name, local));
            }
            _fn.Locals.Add(local, name);
        }

        IRType owner = method.DeclaringType;
        if (method.HasThis && method.Kind != IRMethodKind.Constructor && owner.IsValueType && owner.HasExplicitStaticConstructor && HasStaticConstructor(owner))
        {
            // An instance method of a value type can be the first code of the type that runs.
            body.Line($"if (!{_names.StaticConstructorState(owner)}) {_names.StaticConstructorRun(owner)}();");
        }
        if (method.Kind == IRMethodKind.Constructor && ZeroesFirst(method))
        {
            // The object may have held another value, and the constructor does not store every field.
            body.Line($"{Zero(owner)}($this);");
        }
        StatementList(method.Body!.Statements, body);
        if (method.Kind == IRMethodKind.Constructor && !EndsWithJump(method.Body.Statements)) body.Line("return $this;");
        if (_fn.ReturnBlock)
        {
            _fn.Variables.Add("$rl");
            _fn.Variables.Add("$rh");
        }

        // All variables of a function are declared at its top: "var" has no block scope.
        string code = body.ToString();
        var declarations = new List<string>();
        foreach (IRParameter parameter in method.Parameters)
        {
            if (!_fn.Held.Contains(parameter)) continue;
            string name = _fn.Parameters[parameter];
            declarations.Add(IsWide(parameter.Type) ? $"{name}$h = {{ v: {name}, v$hi: {High(name)} }}" : $"{name}$h = {{ v: {name} }}");
        }
        foreach (IRLocal local in method.Locals)
        {
            string name = _fn.Locals[local];
            if (_fn.StaticLocals.Contains(local))
            {
                // Not a variable of the function.
            }
            else if (_fn.Held.Contains(local))
            {
                declarations.Add(IsWide(local.Type) ? $"{name}$h = {{ v: 0, v$hi: 0 }}" : $"{name}$h = {{ v: {ZeroValue(local.Type)} }}");
            }
            else if (IsWide(local.Type))
            {
                declarations.Add(_options.StackNulling ? $"{name} = 0, {High(name)} = 0" : $"{name}, {High(name)}");
            }
            else if (local.Type.Kind == IRTypeKind.Struct)
            {
                // A local the code does not name in the end (the value of a tuple literal that was written where it goes) has no object.
                if (_fn.Adopting.Contains(local)) declarations.Add(name);
                else if (Regex.IsMatch(code, @"(?<![\w$])" + Regex.Escape(name) + @"(?![\w$])")) declarations.Add($"{name} = {ZeroValue(local.Type)}");
            }
            else
            {
                declarations.Add(_options.StackNulling ? $"{name} = {ZeroValue(local.Type)}" : name);
            }
        }
        declarations.AddRange(_fn.Variables);

        w.Comment(method.DisplayName);
        w.Open($"function {function}{(resultBody ? "$t" : "")}({string.Join(", ", parameters)})");
        if (declarations.Count > 0) w.Line("var " + string.Join(", ", declarations) + ";");
        foreach ((string name, IRLocal local) in _fn.Made)
        {
            // A local the code does not name in the end (the value of a tuple literal that was written where it goes) has no object.
            if (!code.Contains(name, StringComparison.Ordinal)) continue;
            _storage.Line($"var {name} = new {_names.Type(local.Type)}();");

            // With stack nulling it starts every run as zero, like any other local.
            if (_options.StackNulling) w.Line($"{Zero(local.Type)}({name});");
        }
        if (_fn.ReturnBlock)
        {
            // A return inside a try statement with a finally block leaves this block: the result is handed over after the finally blocks have run.
            w.Open("$ret:");
            w.Append(body);
            w.Close();
            w.Line($"{HighResult} = $rh;");
            w.Line("return $rl;");
        }
        else
        {
            w.Append(body);
        }
        w.Close();
        w.Line();

        if (resultBody)
        {
            // The result is written when everything else is done, the finally blocks included.
            var outer = new List<string>(parameters);
            outer.Insert(method.HasThis ? 1 : 0, "$r");
            w.Open($"function {function}({string.Join(", ", outer)})");
            w.Line($"return {_names.Copy(method.ReturnType)}($r, {function}$t({string.Join(", ", parameters)}));");
            w.Close();
            w.Line();
        }
    }

    /// <summary>
    /// What has to be known about the variables of a method before its code is written:
    ///
    ///  * which are passed by reference (and are not structs): they live in a holder object;
    ///  * which struct locals have an object that is made once, and which temporaries must be
    ///    new objects (JSEmitter.Results.cs);
    ///  * which of the other struct locals can take over the object of a new value. Such a local
    ///    otherwise has one object for as long as the function runs, and assigning writes into
    ///    it. A local that is only ever assigned new values (the result of a call, "new S(...)",
    ///    default) takes a new object with each instead, and has none before. It cannot when
    ///    something refers to its object across an assignment (it is passed by reference), or
    ///    when its fields can be stored before it has an object (a local that is assigned field
    ///    by field).
    /// </summary>
    private void Analyze(IRMethod method)
    {
        var assigned = new HashSet<IRLocal>();
        var declared = new HashSet<IRLocal>();
        var fixedLocals = new HashSet<IRLocal>();
        var storedByField = new HashSet<IRLocal>();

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
                if (!target.Parameters[i].IsByReference) continue;
                IRExpression argument = StripSequences(arguments[i]);
                if (target.Parameters[i].Type.Kind == IRTypeKind.Struct)
                {
                    if (IRWalk.Root(argument) is IRLocal local) fixedLocals.Add(local);
                }
                else if (argument is IRLocalReference reference)
                {
                    _fn.Held.Add(reference.Local);
                }
                else if (argument is IRParameterReference { Parameter.IsByReference: false } parameter)
                {
                    _fn.Held.Add(parameter.Parameter);
                }
                else if (IRWalk.Root(argument) is IRLocal root)
                {
                    // A field of the local's value is passed: the callee keeps the object.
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

        FindStaticLocals(method);
        FindFreshSites(method);

        foreach (IRLocal local in assigned)
        {
            if (fixedLocals.Contains(local) || _fn.StaticLocals.Contains(local)) continue;
            if (storedByField.Contains(local) && !declared.Contains(local) && !local.IsTemporary) continue;
            _fn.Adopting.Add(local);
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Statements
    // ---------------------------------------------------------------------------------------------

    /// <summary>Writes an expression that is evaluated for what it does, not for its value.</summary>
    private void Effect(IRExpression expression, JSWriter w)
    {
        switch (expression)
        {
            case IRSequence sequence:
                foreach (IRExpression effect in sequence.Effects) Effect(effect, w);
                Effect(sequence.Value, w);
                return;
            case IRLiteral:
            case IRDefault:
            case IRLocalReference:
            case IRParameterReference:
            case IRThis:
                return;
            case IRConditional { Type.IsVoid: true } conditional:
                // A conditional that is evaluated for what it does ("?." or "??=" as a statement) is an if statement.
                w.Open($"if ({Unwrap(Val(conditional.Condition))})");
                Effect(conditional.WhenTrue, w);
                if (IRAnalysis.HasSideEffects(conditional.WhenFalse))
                {
                    w.Reopen("else");
                    Effect(conditional.WhenFalse, w);
                }
                w.Close();
                return;
            default:
                {
                    if (IsWide(expression.Type))
                    {
                        // What a 64-bit expression does is a statement each.
                        var effects = new List<string>();
                        WideEffect(expression, effects);
                        foreach (string effect in effects) w.Line(UnwrapAll(effect) + ";");
                        return;
                    }
                    string text = EffectText(expression);
                    if (!IsIdentifier(text)) w.Line(text + ";");
                    return;
                }
        }
    }

    private string EffectText(IRExpression expression)
    {
        if (IsWide(expression.Type))
        {
            var effects = new List<string>();
            WideEffect(expression, effects);
            return effects.Count == 0 ? "0" : Join(effects);
        }
        return UnwrapAll(expression is IRIncrement increment ? Increment(increment, valueUsed: false) : Val(expression));
    }

    private static bool EndsWithJump(IReadOnlyList<IRStatement> statements)
    {
        for (int i = statements.Count - 1; i >= 0; i--)
        {
            switch (statements[i])
            {
                case IREmptyStatement:
                    continue;
                case IRBreak:
                case IRContinue:
                case IRReturn:
                case IRThrow:
                case IRGoto:
                    return true;
                case IRBlock block:
                    return EndsWithJump(block.Statements);
                default:
                    return false;
            }
        }
        return false;
    }

    private void Body(IRStatement statement, JSWriter w)
    {
        if (statement is IRBlock block) StatementList(block.Statements, w);
        else StatementList(new[] { statement }, w);
    }

    private void Statement(IRStatement statement, JSWriter w)
    {
        // The temporaries of the statements before this one are free again.
        _fn.ScratchUsed.Clear();
        switch (statement)
        {
            case IRBlock block:
                // No braces: every variable is declared at the top of the function.
                StatementList(block.Statements, w);
                break;

            case IREmptyStatement:
            case IRLabel:
                // A label that is jumped to was dealt with by the list it is in.
                break;

            case IRExpressionStatement expressionStatement:
                Effect(expressionStatement.Expression, w);
                break;

            case IRLocalDeclaration declaration:
                if (declaration.Initializer != null)
                {
                    Effect(new IRAssignment(new IRLocalReference(declaration.Local), declaration.Initializer), w);
                }
                break;

            case IRIf conditional:
                WriteIf(conditional, w);
                break;

            case IRWhile loop:
                {
                    bool forever = loop.Condition is IRLiteral { Value: true };
                    int line = w.Open(forever ? "for (;;)" : $"while ({Unwrap(Val(loop.Condition))})");
                    Loop(loop.Body, line, w);
                    w.Close();
                    break;
                }

            case IRDoWhile loop:
                {
                    int line = w.Open("do");
                    Loop(loop.Body, line, w);
                    w.Close($" while ({Unwrap(Val(loop.Condition))});");
                    break;
                }

            case IRFor loop:
                {
                    foreach (IRStatement initializer in loop.Initializers) Statement(initializer, w);
                    string condition = loop.Condition == null ? "" : " " + Unwrap(Val(loop.Condition));
                    string increments = loop.Increments.Count == 0 ? "" : " " + string.Join(", ", loop.Increments.Select(EffectText));
                    int line = w.Open($"for (;{condition};{increments})");
                    Loop(loop.Body, line, w);
                    w.Close();
                    break;
                }

            case IRSwitch switchStatement:
                WriteSwitch(switchStatement, w);
                break;

            case IRBreak:
                w.Line(Jump(isContinue: false));
                break;

            case IRContinue:
                w.Line(Jump(isContinue: true));
                break;

            case IRReturn returned:
                if (returned.Value == null) w.Line(_fn.Method.Kind == IRMethodKind.Constructor ? "return $this;" : "return;");
                else if (IsWide(_fn.Method.ReturnType)) WideReturn(returned.Value, w);
                else w.Line($"return {ReturnValue(returned.Value)};");
                break;

            case IRGoto jump:
                if (!_fn.Gotos.TryGetValue(jump.Label, out string? text))
                {
                    throw new JSEmitException(
                        $"'{_fn.Method.DisplayName}' has a goto to the label '{jump.Label}', which is inside another switch section and not at its start. The JS target does not support that jump yet.");
                }
                w.Line(text);
                break;

            case IRThrow thrown:
                // "throw null" raises NullReferenceException in a build with null checks.
                if (thrown.Value != null) w.Line($"throw {Unwrap(NotNull(thrown.Value))};");
                else if (_fn.Caught != null) w.Line($"throw {_fn.Caught};");
                else throw new JSEmitException($"Internal error: a rethrow outside a catch clause in '{_fn.Method.DisplayName}'.");
                break;

            case IRTry tryStatement:
                WriteTry(tryStatement, w);
                break;

            case IRUsing usingStatement:
                // "try { body } finally { dispose }": JavaScript runs the finally block however the body is left.
                w.Open("try");
                _fn.Finally++;
                StatementList(usingStatement.Body.Statements, w);
                _fn.Finally--;
                w.Reopen("finally");
                Statement(usingStatement.Dispose, w);
                w.Close();
                break;

            case IRLock lockStatement:
                // One thread: a lock is never contended, so only the body is left.
                StatementList(lockStatement.Body.Statements, w);
                break;

            default:
                throw new JSEmitException($"Statement '{statement.GetType().Name}' is not handled by the JS emitter.");
        }
    }

    private void Loop(IRStatement body, int line, JSWriter w)
    {
        _fn.Targets.Add(new JumpTarget { IsLoop = true, Line = line });
        Body(body, w);
        _fn.Targets.RemoveAt(_fn.Targets.Count - 1);
    }

    private void WriteIf(IRIf conditional, JSWriter w)
    {
        w.Open($"if ({Unwrap(Val(conditional.Condition))})");
        Body(conditional.WhenTrue, w);
        IRStatement? other = conditional.WhenFalse;
        while (other != null)
        {
            // "else if" where the else part is one if statement whose condition needs nothing before it.
            IRStatement inner = other;
            while (inner is IRBlock { Statements.Count: 1 } block) inner = block.Statements[0];
            if (inner is IRIf chained)
            {
                w.Reopen($"else if ({Unwrap(Val(chained.Condition))})");
                Body(chained.WhenTrue, w);
                other = chained.WhenFalse;
                continue;
            }
            if (other is IREmptyStatement or IRBlock { Statements.Count: 0 }) break;
            w.Reopen("else");
            Body(other, w);
            break;
        }
        w.Close();
    }

    /// <summary>The result of a function. A struct is written into the object the caller gave for it (JSEmitter.Results.cs, 1).</summary>
    private string ReturnValue(IRExpression value)
    {
        if (value.Type.Kind != IRTypeKind.Struct) return Unwrap(Val(value));
        return Unwrap(StructInto(value, _fn.Result, _fn.ResultIsExclusive));
    }

    /// <summary>
    /// The result of a function that returns a long or ulong: the low half is returned, and the
    /// high half is left in cs2x_hi, where the caller reads it at once. Nothing may run between
    /// the two, and a finally block would: inside a try statement that has one, the halves go
    /// to variables and the return leaves the block the body of the function is in, at the end
    /// of which the result is handed over.
    /// </summary>
    private void WideReturn(IRExpression value, JSWriter w)
    {
        if (_fn.Finally == 0 && StripSequences(value) is IRCall call && ReferenceEquals(value, call))
        {
            // The result of a call is passed on as it is.
            w.Line($"return {Unwrap(Call(call))};");
            return;
        }

        var pre = new List<string>();
        Pair pair = ToWide(value, _fn.Method.ReturnType, pre);
        if (_fn.Finally == 0)
        {
            pre.Add($"{HighResult} = {Unwrap(pair.Hi)}");
            w.Line($"return {Unwrap(Comma(pre, pair.Lo))};");
            return;
        }

        _fn.ReturnBlock = true;
        foreach (string effect in pre) w.Line(UnwrapAll(effect) + ";");
        w.Line($"$rl = {Unwrap(pair.Lo)};");
        w.Line($"$rh = {Unwrap(pair.Hi)};");
        w.Line("break $ret;");
    }

    /// <summary>
    /// C#'s break and continue. JavaScript's mean the innermost loop or switch, and that can be
    /// one the emitter wrote for a goto: then the statement names the one C# means by a label.
    /// </summary>
    private string Jump(bool isContinue)
    {
        bool needsLabel = false;
        for (int i = _fn.Targets.Count - 1; i >= 0; i--)
        {
            JumpTarget target = _fn.Targets[i];
            if (target.Synthetic)
            {
                // "continue" passes a switch without a label, but not a loop.
                if (!isContinue || target.IsLoop) needsLabel = true;
                continue;
            }
            if (isContinue && !target.IsLoop) continue;
            if (!needsLabel) return isContinue ? "continue;" : "break;";
            if (target.Label == null)
            {
                target.Label = NewLabel();
                _fn.Body.Prefix(target.Line, target.Label + ": ");
            }
            return $"{(isContinue ? "continue" : "break")} {target.Label};";
        }
        throw new JSEmitException($"Internal error: a {(isContinue ? "continue" : "break")} outside a loop in '{_fn.Method.DisplayName}'.");
    }

    // ---------------------------------------------------------------------------------------------
    // Exceptions
    //
    // "throw" and "try" are those of JavaScript. A catch clause of JavaScript catches everything,
    // so it tests what it has caught and throws on what no clause of C# is for. That includes
    // the errors of the engine itself (TypeError for the use of a null reference in a build
    // without null checks, RangeError for a stack that is full) and the signal Environment.Exit
    // ends a program with in a browser: neither is a System.Exception, and no clause sees them.
    // ---------------------------------------------------------------------------------------------

    private void WriteTry(IRTry tryStatement, JSWriter w)
    {
        // Until its finally block has run: the body and the catch clauses.
        if (tryStatement.Finally != null) _fn.Finally++;
        w.Open("try");
        StatementList(tryStatement.Body.Statements, w);

        if (tryStatement.Catches.Count > 0)
        {
            string caught = "$e" + (++_fn.Catches).ToString(CultureInfo.InvariantCulture);
            string? outer = _fn.Caught;
            _fn.Caught = caught;
            w.Reopen($"catch ({caught})");
            bool first = true;
            foreach (IRCatch handler in tryStatement.Catches)
            {
                // "catch" without a type catches every exception of C#, not everything JavaScript can throw.
                IRType type = ReferenceEquals(handler.ExceptionType, _program.ObjectType) && _program.ExceptionType != null ? _program.ExceptionType : handler.ExceptionType;
                string test = Unwrap(TypeTest(caught, type));
                if (first) w.Open($"if ({test})");
                else w.Reopen($"else if ({test})");
                first = false;
                if (handler.Local != null) w.Line($"{LocalPlace(handler.Local)} = {caught};");
                StatementList(handler.Body.Statements, w);
            }
            w.Reopen("else");
            w.Line($"throw {caught};");
            w.Close();
            _fn.Caught = outer;
        }

        if (tryStatement.Finally != null)
        {
            _fn.Finally--;
            w.Reopen("finally");
            StatementList(tryStatement.Finally.Statements, w);
        }
        w.Close();
    }

    // ---------------------------------------------------------------------------------------------
    // switch, and goto
    //
    // JavaScript has no goto. What a goto becomes depends on where its label is:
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
    //       $j1: for (;;) {            again:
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
    //       $g1 = 0;
    //       $j1: for (;;) {
    //           switch ($g1) {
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
    // blocks too (JavaScript runs their finally blocks). A function without goto has none of
    // this: its code is what it would be if the emitter knew no goto.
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
        public string Label = "";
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

    private void StatementList(IReadOnlyList<IRStatement> statements, JSWriter w)
    {
        if (!_fn.HasGoto)
        {
            foreach (IRStatement statement in statements) Statement(statement, w);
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
                        if (!blocks.TryGetValue(jump.Label, out Interval? block))
                        {
                            block = new Interval { Start = i, End = position - 1 };
                            blocks.Add(jump.Label, block);
                            intervals.Add(block);
                        }
                    }
                    else
                    {
                        if (!loops.TryGetValue(jump.Label, out Interval? loop))
                        {
                            loop = new Interval { Start = position, End = i, IsLoop = true };
                            loops.Add(jump.Label, loop);
                            intervals.Add(loop);
                        }
                        loop.End = Math.Max(loop.End, i);
                    }
                }
            }
        }

        if (intervals.Count == 0)
        {
            foreach (IRStatement statement in list) Statement(statement, w);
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

        var saved = new Dictionary<string, string>(_fn.Gotos, StringComparer.Ordinal);
        bool nests = true;
        foreach (Interval a in intervals)
        {
            foreach (Interval b in intervals)
            {
                if (Crosses(a, b)) nests = false;
            }
        }

        if (nests) WriteNestedJumps(list, intervals, blocks, loops, w);
        else WriteStateMachine(list, blocks.Keys.Concat(loops.Keys).Distinct().OrderBy(name => positions[name]).ToList(), positions, w);

        _fn.Gotos.Clear();
        foreach (KeyValuePair<string, string> entry in saved) _fn.Gotos.Add(entry.Key, entry.Value);
    }

    private void WriteNestedJumps(List<IRStatement> list, List<Interval> intervals, Dictionary<string, Interval> blocks, Dictionary<string, Interval> loops, JSWriter w)
    {
        foreach (Interval interval in intervals) interval.Label = NewLabel();

        // Which goto means what depends on where it is: before the label it leaves the block, after it it continues the loop.
        void SetGotos(int index)
        {
            foreach (KeyValuePair<string, Interval> block in blocks)
            {
                if (index <= block.Value.End) _fn.Gotos[block.Key] = $"break {block.Value.Label};";
            }
            foreach (KeyValuePair<string, Interval> loop in loops)
            {
                if (index >= loop.Value.Start) _fn.Gotos[loop.Key] = $"continue {loop.Value.Label};";
            }
        }

        var open = new HashSet<Interval>();
        void Range(int from, int to)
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
                    Statement(list[i], w);
                    i++;
                    continue;
                }

                open.Add(next);
                if (next.IsLoop)
                {
                    w.Open($"{next.Label}: for (;;)");
                    _fn.Targets.Add(new JumpTarget { Synthetic = true, IsLoop = true, Label = next.Label });
                    Range(next.Start, next.End);
                    _fn.Targets.RemoveAt(_fn.Targets.Count - 1);
                    if (!EndsWithJump(list.GetRange(next.Start, next.End - next.Start + 1))) w.Line("break;");
                }
                else
                {
                    w.Open($"{next.Label}:");
                    Range(next.Start, next.End);
                }
                w.Close();
                i = next.End + 1;
            }
        }

        Range(0, list.Count - 1);
    }

    private void WriteStateMachine(List<IRStatement> list, List<string> labels, Dictionary<string, int> positions, JSWriter w)
    {
        string state = NewState("$g");
        string loop = NewLabel();
        var cases = new Dictionary<int, int>();
        for (int i = 0; i < labels.Count; i++)
        {
            cases[positions[labels[i]]] = i + 1;
            _fn.Gotos[labels[i]] = $"{state} = {(i + 1).ToString(CultureInfo.InvariantCulture)}; continue {loop};";
        }

        w.Line($"{state} = 0;");
        w.Open($"{loop}: for (;;)");
        w.Open($"switch ({state})");
        _fn.Targets.Add(new JumpTarget { Synthetic = true, IsLoop = true, Label = loop });
        _fn.Targets.Add(new JumpTarget { Synthetic = true });
        w.Line("case 0:");
        w.Indent();
        for (int i = 0; i < list.Count; i++)
        {
            if (cases.TryGetValue(i, out int number))
            {
                w.Unindent();
                w.Line($"case {number.ToString(CultureInfo.InvariantCulture)}:");
                w.Indent();
            }
            else
            {
                Statement(list[i], w);
            }
        }
        w.Unindent();
        _fn.Targets.RemoveRange(_fn.Targets.Count - 2, 2);
        w.Close();
        w.Line("break;");
        w.Close();
    }

    private void WriteSwitch(IRSwitch switchStatement, JSWriter w)
    {
        // The labels at the start of a section that something in the switch jumps to: "goto case" and "goto default".
        var bodies = new List<List<IRStatement>>();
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

        var saved = new Dictionary<string, string>(_fn.Gotos, StringComparer.Ordinal);

        // A switch over a long or ulong is over one number that says which case the value is (JSEmitter.Wide.cs).
        Func<IRLiteral, string> caseLabel = label => Unwrap(Literal(label));
        string value = IsWide(switchStatement.Value.Type) ? Unwrap(WideSwitchValue(switchStatement, out caseLabel)) : Unwrap(Val(switchStatement.Value));
        string? loop = null;
        if (entries.Count > 0)
        {
            string selector = NewState("$s");
            loop = NewLabel();
            w.Line($"{selector} = {value};");
            w.Open($"{loop}: for (;;)");
            _fn.Targets.Add(new JumpTarget { Synthetic = true, IsLoop = true, Label = loop });
            foreach (KeyValuePair<string, IRSwitchSection> entry in entries)
            {
                // A value that is no case of the switch reaches "default".
                string target = entry.Value.Labels.Count > 0 ? caseLabel(entry.Value.Labels[0]) : "void 0";
                _fn.Gotos[entry.Key] = $"{selector} = {target}; continue {loop};";
            }
            value = selector;
        }

        int line = w.Open($"switch ({value})");
        _fn.Targets.Add(new JumpTarget { Line = line });
        for (int i = 0; i < switchStatement.Sections.Count; i++)
        {
            IRSwitchSection section = switchStatement.Sections[i];
            foreach (IRLiteral label in section.Labels) w.Line($"case {caseLabel(label)}:");
            if (section.IsDefault) w.Line("default:");
            w.Indent();
            StatementList(bodies[i], w);

            // Sections never fall through in C#.
            if (!EndsWithJump(bodies[i])) w.Line("break;");
            w.Unindent();
        }
        _fn.Targets.RemoveAt(_fn.Targets.Count - 1);
        w.Close();

        if (loop != null)
        {
            _fn.Targets.RemoveAt(_fn.Targets.Count - 1);
            w.Line("break;");
            w.Close();
        }

        _fn.Gotos.Clear();
        foreach (KeyValuePair<string, string> entry in saved) _fn.Gotos.Add(entry.Key, entry.Value);
    }
}

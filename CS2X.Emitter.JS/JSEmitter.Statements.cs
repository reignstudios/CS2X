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

        /// <summary>The locals whose "var" can stand where the program declared them (FindScopes).</summary>
        public Dictionary<IRLocal, IRLocalScope> Scoped { get; } = new();

        /// <summary>Those of them whose "var" was written there; every other local is declared at the top of the function.</summary>
        public HashSet<IRLocal> DeclaredInPlace { get; } = new();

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

        /// <summary>The lists of statements whose labels are blocks and loops (the lowered form of their jumps, <see cref="IRJumps"/>).</summary>
        public Dictionary<IReadOnlyList<IRStatement>, IRJumps> JumpLists { get; } = new(ReferenceEqualityComparer.Instance);

        /// <summary>The label of each such block and loop.</summary>
        public Dictionary<IRJumpBlock, string> JumpLabels { get; } = new();

        /// <summary>The state variable and the loop of the parts of a list that is being written.</summary>
        public Dictionary<IRJumpStates, (string State, string Loop)> JumpStates { get; } = new();

        /// <summary>The selector, the loop and the case labels of a switch that a "goto case" runs again and that is being written.</summary>
        public Dictionary<IRSwitch, (string Selector, string Loop, Func<IRLiteral, string> CaseLabel)> Reentered { get; } = new();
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
        FindScopes(method);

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

        if (method.Kind == IRMethodKind.Constructor && ZeroesFirst(method))
        {
            // The object may have held another value, and the constructor does not store every field.
            body.Line($"{Zero(method.DeclaringType)}($this);");
        }
        foreach (IRJumps jumps in method.Jumps)
        {
            if (jumps.IsLowered && jumps.Statements != null) _fn.JumpLists.Add(jumps.Statements, jumps);
        }
        StatementList(method.Body!.Statements, body);
        if (method.Kind == IRMethodKind.Constructor && !EndsWithJump(method.Body.Statements)) body.Line("return $this;");
        if (_fn.ReturnBlock)
        {
            _fn.Variables.Add("$rl");
            _fn.Variables.Add("$rh");
        }

        // A variable that is not declared where the program declared it (FindScopes) is declared at the top.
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
            if (_fn.StaticLocals.Contains(local) || _fn.DeclaredInPlace.Contains(local))
            {
                // Not a variable of the function, or declared in it already.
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
    /// The locals whose declaration stands where the program declared them: "var over = ...;" in
    /// the block of C# it is in, so that the code reads as the program does.
    ///
    /// It is "var", which belongs to the whole function whatever block it stands in, and not
    /// "let": the file is ES5 syntax, so that an engine too old for the program can read it and
    /// say so, and "let" is missing or not the one of the standard in engines the platforms name
    /// (Safari 9, Firefox 40). So the names stay unique in the function, and nothing changes
    /// when the program runs: an engine gives "var" its place when it reads the function.
    ///
    /// IntermediateSyntax says which locals are named only from their declaration on
    /// (IRLocalScope). Of those, not a local in a holder object or with an object of its own that
    /// is made once: the top of the function is where that object is made. The temporaries and
    /// every other local are declared at the top as well.
    /// </summary>
    private void FindScopes(IRMethod method)
    {
        foreach ((IRLocal local, IRLocalScope scope) in IRLocalScope.Of(method))
        {
            if (_fn.Held.Contains(local) || _fn.StaticLocals.Contains(local)) continue;
            if (local.Type.Kind == IRTypeKind.Struct && !_fn.Adopting.Contains(local)) continue;
            _fn.Scoped.Add(local, scope);
        }
    }

    /// <summary>
    /// Writes the declaration of a local where it stands: the statement that gives the local its
    /// first value becomes "var x = ...;". Where no statement is that, "var x;" comes first.
    /// </summary>
    private void Declare(IRLocalDeclaration declaration, IRLocalScope scope, JSWriter w)
    {
        IRLocal local = declaration.Local;
        string name = _fn.Locals[local];
        bool wide = IsWide(local.Type);
        var lines = new List<string>();
        if (declaration.Initializer != null)
        {
            var assignment = new IRAssignment(new IRLocalReference(local), declaration.Initializer);
            if (wide)
            {
                var effects = new List<string>();
                WideEffect(assignment, effects);
                foreach (string effect in effects) lines.Add(UnwrapAll(effect));
            }
            else
            {
                string text = EffectText(assignment);
                if (!IsIdentifier(text)) lines.Add(text);
            }
        }
        else if (!scope.IsUsed)
        {
            // Nothing names it.
            _fn.DeclaredInPlace.Add(local);
            return;
        }

        var bare = new List<string>();
        foreach (string each in wide ? new[] { name, High(name) } : new[] { name })
        {
            int at = lines.FindIndex(line => IsFirstValue(line, each));
            if (at >= 0 && !lines.Take(at).Any(line => NamesVariable(line, each))) lines[at] = "var " + lines[at];
            else bare.Add(_options.StackNulling && declaration.Initializer == null ? $"{each} = {(wide ? "0" : ZeroValue(local.Type))}" : each);
        }
        if (bare.Count > 0) w.Line("var " + string.Join(", ", bare) + ";");
        foreach (string line in lines) w.Line(line + ";");
        _fn.DeclaredInPlace.Add(local);
    }

    /// <summary>True for "x = value" that is one expression: with "var" in front it declares x and nothing else.</summary>
    private static bool IsFirstValue(string text, string name)
    {
        if (!text.StartsWith(name + " = ", StringComparison.Ordinal)) return false;
        int depth = 0;
        for (int i = name.Length + 3; i < text.Length; i++)
        {
            char c = text[i];
            if (c == '"' || c == '\'')
            {
                // A string: to the quote that ends it.
                for (i++; i < text.Length && text[i] != c; i++)
                {
                    if (text[i] == '\\') i++;
                }
            }
            else if (c is '(' or '[' or '{') depth++;
            else if (c is ')' or ']' or '}') depth--;
            else if (c == ',' && depth == 0) return false;
        }
        return true;
    }

    private static bool NamesVariable(string text, string name)
    {
        return Regex.IsMatch(text, @"(?<![\w$])" + Regex.Escape(name) + @"(?![\w$])");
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
                case IRJumpBlock { IsLoop: true } loop:
                    // A block that is left by a jump goes on after it; a loop goes on where its statements do.
                    return EndsWithJump(loop.Statements);
                case IRJumpStates states:
                    return EndsWithJump(states.Parts[^1].Statements);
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
                if (block.IsWritten)
                {
                    // A block the program wrote between other statements keeps its braces.
                    w.Line("{");
                    w.Indent();
                    StatementList(block.Statements, w);
                    w.Unindent();
                    w.Line("}");
                    break;
                }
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
                if (_fn.Scoped.TryGetValue(declaration.Local, out IRLocalScope? scope) && !_fn.DeclaredInPlace.Contains(declaration.Local))
                {
                    Declare(declaration, scope, w);
                }
                else if (declaration.Initializer != null)
                {
                    Effect(new IRAssignment(new IRLocalReference(declaration.Local), declaration.Initializer), w);
                }
                break;

            case IRIf conditional:
                WriteIf(conditional, w);
                break;

            case IRWhile loop:
                {
                    int line = w.Open($"while ({Unwrap(Val(loop.Condition))})");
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
                    // "for (var i = 0; ...)": what the program wrote in the header stays there, where each part is a
                    // variable that gets a number.
                    string initializers = "";
                    if (loop.Initializers.Count > 0 && loop.Initializers.All(initializer => initializer is IRLocalDeclaration { Initializer: { Type.IsScalar: true } value } && !IsWide(value.Type)))
                    {
                        var parts = new List<string>();
                        bool declares = true;
                        foreach (IRStatement initializer in loop.Initializers)
                        {
                            var declaration = (IRLocalDeclaration)initializer;
                            string part = EffectText(new IRAssignment(new IRLocalReference(declaration.Local), declaration.Initializer!));
                            declares = declares && _fn.Scoped.ContainsKey(declaration.Local) && !_fn.DeclaredInPlace.Contains(declaration.Local)
                                && IsFirstValue(part, _fn.Locals[declaration.Local]);
                            parts.Add(part);
                        }
                        initializers = string.Join(", ", parts);
                        if (declares)
                        {
                            // Every part declares its variable: one "var" for all of them.
                            initializers = "var " + initializers;
                            foreach (IRStatement initializer in loop.Initializers) _fn.DeclaredInPlace.Add(((IRLocalDeclaration)initializer).Local);
                        }
                    }
                    else
                    {
                        foreach (IRStatement initializer in loop.Initializers) Statement(initializer, w);
                    }
                    string condition = loop.Condition == null ? "" : " " + Unwrap(Val(loop.Condition));
                    string increments = loop.Increments.Count == 0 ? "" : " " + string.Join(", ", loop.Increments.Select(EffectText));
                    int line = w.Open($"for ({initializers};{condition};{increments})");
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

            case IRJumpBlock block:
                WriteJumpBlock(block, w);
                break;

            case IRJumpStates states:
                WriteJumpStates(states, w);
                break;

            case IRGoto jump:
                switch (jump.Target)
                {
                    case IRJumpBlock block:
                        w.Line($"{(block.IsLoop ? "continue" : "break")} {_fn.JumpLabels[block]};");
                        break;
                    case IRJumpStates states:
                        (string state, string again) = _fn.JumpStates[states];
                        w.Line($"{state} = {jump.Part.ToString(CultureInfo.InvariantCulture)}; continue {again};");
                        break;
                    case IRSwitch entered:
                        {
                            (string selector, string loop, Func<IRLiteral, string> caseLabel) = _fn.Reentered[entered];

                            // A value that is no case of the switch reaches "default".
                            string target = jump.Section!.Labels.Count > 0 ? caseLabel(jump.Section.Labels[0]) : "void 0";
                            w.Line($"{selector} = {target}; continue {loop};");
                            break;
                        }
                    default:
                        throw new JSEmitException(
                            $"'{_fn.Method.DisplayName}' has a goto to the label '{jump.Label}', which is inside another switch section and not at its start. The JS target does not support that jump yet.");
                }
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
    // JavaScript has no goto. This emitter takes the lowered form of every jump, which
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
    //       $j1: for (;;) {            again:
    //           work();                    work();
    //           if (x) continue $j1;       if (x) goto again;
    //           break;
    //       }
    //
    //   Where the blocks and loops of a list do not nest (a jump into the statements a backward
    //   jump repeats), the list is parts (IRJumpStates), written as a loop around a switch over a
    //   state variable: every part is a case, and a goto sets the state and continues the loop.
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
    //   "goto case" and "goto default": the goto names the switch and the section. The value
    //   the switch is over is kept in a variable, the goto sets it to the value of that case and
    //   runs the switch again.
    //
    // "break"/"continue" with a label reach their statement from any depth, through try blocks
    // too (JavaScript runs their finally blocks). A function without goto has none of this: its
    // code is what it would be if the emitter knew no goto.
    // ---------------------------------------------------------------------------------------------

    private void StatementList(IReadOnlyList<IRStatement> statements, JSWriter w)
    {
        // The blocks and loops of a list get their labels before anything in the list is written.
        if (_fn.JumpLists.Count > 0 && _fn.JumpLists.TryGetValue(statements, out IRJumps? jumps))
        {
            foreach (IRJumpBlock block in jumps.Blocks) _fn.JumpLabels[block] = NewLabel();
        }
        foreach (IRStatement statement in statements) Statement(statement, w);
    }

    private void WriteJumpBlock(IRJumpBlock block, JSWriter w)
    {
        string label = _fn.JumpLabels[block];
        if (block.IsLoop)
        {
            w.Open($"{label}: for (;;)");
            _fn.Targets.Add(new JumpTarget { Synthetic = true, IsLoop = true, Label = label });
            StatementList(block.Statements, w);
            _fn.Targets.RemoveAt(_fn.Targets.Count - 1);
            if (!EndsWithJump(block.Statements)) w.Line("break;");
        }
        else
        {
            w.Open($"{label}:");
            StatementList(block.Statements, w);
        }
        w.Close();
    }

    private void WriteJumpStates(IRJumpStates states, JSWriter w)
    {
        string state = NewState("$g");
        string loop = NewLabel();
        _fn.JumpStates[states] = (state, loop);

        w.Line($"{state} = 0;");
        w.Open($"{loop}: for (;;)");
        w.Open($"switch ({state})");
        _fn.Targets.Add(new JumpTarget { Synthetic = true, IsLoop = true, Label = loop });
        _fn.Targets.Add(new JumpTarget { Synthetic = true });
        for (int i = 0; i < states.Parts.Count; i++)
        {
            w.Line($"case {i.ToString(CultureInfo.InvariantCulture)}:");
            w.Indent();
            StatementList(states.Parts[i].Statements, w);
            w.Unindent();
        }
        _fn.Targets.RemoveRange(_fn.Targets.Count - 2, 2);
        w.Close();
        w.Line("break;");
        w.Close();
    }

    private void WriteSwitch(IRSwitch switchStatement, JSWriter w)
    {
        // A switch over a long or ulong is over one number that says which case the value is (JSEmitter.Wide.cs).
        Func<IRLiteral, string> caseLabel = label => Unwrap(Literal(label));
        string value = IsWide(switchStatement.Value.Type) ? Unwrap(WideSwitchValue(switchStatement, out caseLabel)) : Unwrap(Val(switchStatement.Value));
        string? loop = null;
        if (switchStatement.IsReentered)
        {
            // "goto case" and "goto default" in it: the value is kept, and the switch can run again.
            string selector = NewState("$s");
            loop = NewLabel();
            w.Line($"{selector} = {value};");
            w.Open($"{loop}: for (;;)");
            _fn.Targets.Add(new JumpTarget { Synthetic = true, IsLoop = true, Label = loop });
            _fn.Reentered[switchStatement] = (selector, loop, caseLabel);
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
            StatementList(section.Body, w);

            // Sections never fall through in C#.
            if (!EndsWithJump(section.Body)) w.Line("break;");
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
    }
}

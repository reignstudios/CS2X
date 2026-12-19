using System.Text;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.C;

public sealed partial class CEmitter
{
    /// <summary>The C names of a method's parameters and locals.</summary>
    private sealed class Scope
    {
        public readonly HashSet<string> Used = new(StringComparer.Ordinal) { "self", "self_slot" };
        public readonly Dictionary<IRParameter, string> Parameters = new();

        /// <summary>
        /// Signature names of parameters that are copied into a local of the real name: a volatile
        /// one in a function with a try statement (a scalar the function assigns to), and with a
        /// shadow stack a member of the function's frame (see "Shadow stack" in CEmitter.Collector.cs).
        /// </summary>
        public readonly Dictionary<IRParameter, string> Incoming = new();
        public readonly Dictionary<IRLocal, string> Locals = new();
    }

    /// <summary>An enclosing try statement of the code being emitted.</summary>
    private sealed class TryEntry
    {
        public string Frame = "";

        /// <summary>True while the code being emitted runs with this frame pushed on the runtime's frame stack.</summary>
        public bool FrameActive;
        public IRBlock? Finally;

        /// <summary>For the frame of a lock statement: the C statement that exits the lock, which runs where a finally block would.</summary>
        public string? Exit;
    }

    /// <summary>State of the function being emitted.</summary>
    private sealed class FunctionState
    {
        public IRMethod Method = null!;
        public Scope Scope = null!;
        public CWriter Body = new();

        /// <summary>The conversions C# made in this method that C makes by itself, and that are therefore not written (FindUnwrittenConversions).</summary>
        public HashSet<IRExpression>? Unwritten;

        /// <summary>The temporaries, with the text each is used by: its name, or "roots.name" for one in the frame of the function (shadow stack).</summary>
        public readonly List<(string Type, string Name, string Text)> Temporaries = new();

        /// <summary>Shadow stack: the members of the frame that are neither locals nor temporaries (a caught exception).</summary>
        public readonly List<(string Type, string Name)> Slots = new();

        /// <summary>Shadow stack: the code of the function can be running when a collection starts, so its frame is on the chain.</summary>
        public bool Safepoint;

        /// <summary>Shadow stack: how often the code emitted so far reached a point where something can collect.</summary>
        public int Safepoints;

        /// <summary>Shadow stack: the locals that hold references but are not in the frame (LocalsOffFrame); null when there are none.</summary>
        public HashSet<IRLocal>? OffFrame;

        /// <summary>Shadow stack: the statements <see cref="OffFrame"/> relies on to contain nothing that can collect.</summary>
        public HashSet<IRStatement>? Quiet;

        /// <summary>
        /// True when the method has a try statement: its locals must survive the jump of an
        /// exception into it (setjmp/longjmp rule). Scalars are volatile, structs are members of
        /// "kept" (see "Locals of a function with a try statement" in CEmitter.Kept.cs).
        /// </summary>
        public bool IsVolatile;

        /// <summary>
        /// In such a method: the locals and parameters (IRLocal, IRParameter) the code takes the
        /// address of. They are not volatile; "kept" holds their addresses instead.
        /// </summary>
        public readonly HashSet<object> AddressTaken = new(ReferenceEqualityComparer.Instance);
        public readonly List<TryEntry> TryStack = new();
        public readonly Stack<int> BreakDepths = new();
        public readonly Stack<int> ContinueDepths = new();

        /// <summary>Parallel to BreakDepths: the label a "break" jumps to, or null where it is a C "break".</summary>
        public readonly Stack<string?> BreakLabels = new();
        public readonly Stack<string> CaughtExceptions = new();
        public readonly Dictionary<string, int> LabelDepths = new(StringComparer.Ordinal);

        /// <summary>The local that counts loop rounds down to the next yield check; null until a loop needs it.</summary>
        public string? YieldCounter;

        /// <summary>Shadow stack: the local a value is returned through after the frame is off the chain; null until a return needs it.</summary>
        public string? ReturnValue;

        /// <summary>The labels emitted so far: a goto to one of them jumps backward.</summary>
        public readonly HashSet<string> EmittedLabels = new(StringComparer.Ordinal);

        /// <summary>The locals that can be declared in the block the program declared them in (FindBlockLocals); null when there are none.</summary>
        public HashSet<IRLocal>? Scoped;

        /// <summary>The locals that were declared at the top of a block of the function, not at the top of the function.</summary>
        public readonly HashSet<IRLocal> InBlock = new();
    }

    private FunctionState _fn = null!;

    // ---------------------------------------------------------------------------------------------
    // Names and signatures
    // ---------------------------------------------------------------------------------------------

    private string UniqueLocal(Scope scope, string candidate)
    {
        string name = CNames.Local(candidate);
        string result = name;
        int counter = 2;
        while (scope.Used.Contains(result) || _names.IsGlobal(result)) result = name + "_" + counter++;
        scope.Used.Add(result);
        _names.NoteLocal(result);
        return result;
    }

    private Scope GetScope(IRMethod method)
    {
        if (_scopes.TryGetValue(method, out Scope? scope)) return scope;
        scope = new Scope();
        if (_shadow)
        {
            // The struct of the function, and the member of it that is not a variable.
            scope.Used.Add(Roots);
            scope.Used.Add("link");
        }
        if (method.HasTry) scope.Used.Add(Kept);
        _scopes.Add(method, scope);

        HashSet<IRParameter>? assigned = null;
        if (method.HasTry && method.Body != null)
        {
            assigned = new HashSet<IRParameter>();
            foreach (IRExpression expression in IRWalk.AllExpressions(method.Body))
            {
                IRExpression? target = expression switch
                {
                    IRAssignment assignment => assignment.Target,
                    IRCompoundAssignment compound => compound.Target,
                    IRIncrement increment => increment.Target,
                    _ => null
                };
                // A struct needs no copy: the parameter itself is kept (CEmitter.Kept.cs).
                if (target != null && IRWalk.Root(target) is IRParameter { IsByReference: false, Type.Kind: not IRTypeKind.Struct } parameter) assigned.Add(parameter);
            }
        }
        if (_shadow && HasBody(method) && !IsAtomicOperation(method))
        {
            // The caller holds the value a parameter arrives with, not one the function gives it
            // later (by assigning to it or to a part of it, by passing it by reference, by calling
            // a method of the struct it is): such a parameter is kept in the function's own frame.
            assigned ??= new HashSet<IRParameter>();
            foreach (IRParameter parameter in method.Parameters)
            {
                if (parameter.IsByReference || !parameter.Type.ContainsReferences || assigned.Contains(parameter)) continue;
                if (IRWalk.TopLevelExpressions(method.Body).Any(expression => IRWalk.Writes(expression, parameter))) assigned.Add(parameter);
            }
        }

        foreach (IRParameter parameter in method.Parameters)
        {
            scope.Parameters[parameter] = UniqueLocal(scope, parameter.Name);
        }
        if (assigned != null)
        {
            foreach (IRParameter parameter in assigned)
            {
                scope.Incoming[parameter] = UniqueLocal(scope, scope.Parameters[parameter] + "_in");
            }
        }
        return scope;
    }

    private string LocalName(IRLocal local)
    {
        Scope scope = _fn.Scope;
        if (!scope.Locals.TryGetValue(local, out string? name))
        {
            name = UniqueLocal(scope, local.Name);
            scope.Locals.Add(local, name);
        }
        return InFrame(local) ? RootsPrefix + name : IsKept(local) ? KeptPrefix + name : name;
    }

    /// <summary>
    /// A new temporary of a C type; returns the text it is used by. With a shadow stack one
    /// that can hold a reference is a member of the function's frame, unless the caller knows
    /// that nothing can collect while it is in use (<paramref name="slot"/> false).
    /// </summary>
    private string NewTemporary(string cType, bool slot = true)
    {
        string name = UniqueLocal(_fn.Scope, "t" + (_fn.Temporaries.Count + 1));
        string text = slot && IsSlotCType(cType) ? RootsPrefix + name : name;
        _fn.Temporaries.Add((cType, name, text));
        return text;
    }

    /// <summary>The text of a parameter that is not passed by reference: its name, or the member of the frame it was copied into.</summary>
    private string ParameterText(IRParameter parameter)
    {
        string name = _fn.Scope.Parameters[parameter];
        return _shadow && _fn.Scope.Incoming.ContainsKey(parameter) && IsSlotType(parameter.Type) ? RootsPrefix + name : name;
    }

    /// <summary>
    /// Stack nulling: the initializer that makes a local or temporary of a C type start as zero
    /// when the build enables it (CEmitterOptions.StackNulling), and nothing by default.
    ///
    /// C89 lowering: all locals of a function are declared at its top, so one initializer per
    /// declaration zeroes the whole frame on entry, like ".locals init" in .NET. Structs use the
    /// "{0}" form, which C89 allows for automatic aggregates and which zeroes every member.
    /// Code never depends on it: C# assigns a local before reading it. It keeps values the program
    /// did not write (and stale pointers the conservative collector would follow) out of the frame.
    /// Try frames and the parameters are not covered: both are always written before use.
    /// </summary>
    private string StackNulling(string cType)
    {
        if (!_options.StackNulling) return "";
        if (cType.EndsWith("*", StringComparison.Ordinal)) return " = NULL";

        _structNames ??= new HashSet<string>(_types.Where(type => type.Kind == IRTypeKind.Struct).Select(CType), StringComparer.Ordinal);
        return _structNames.Contains(cType) ? " = {0}" : " = 0";
    }

    private HashSet<string>? _structNames;

    /// <summary>
    /// The type of "self" in a method of a reference type. An override takes the type that introduced
    /// the virtual slot, which makes the function directly storable in the virtual table.
    /// </summary>
    private static IRType SelfType(IRMethod method)
    {
        return method.VirtualSlot >= 0 && method.SlotDeclaringType != null ? method.SlotDeclaringType : method.DeclaringType;
    }

    private static bool HasSelfShim(IRMethod method)
    {
        return method.HasThis && method.DeclaringType.IsReferenceType && !ReferenceEquals(SelfType(method), method.DeclaringType);
    }

    private string SelfCType(IRMethod method)
    {
        IRType type = method.DeclaringType;
        if (type.IsReferenceType) return method.IsExtern ? NativeCType(type) : CType(SelfType(method));
        return type.Kind == IRTypeKind.Struct ? CType(type) + "*" : CType(type);
    }

    private string ParameterCType(IRParameter parameter) => CType(parameter.Type) + (parameter.IsByReference ? "*" : "");

    private string ParameterList(IRMethod method, bool withNames, bool withSelf = true, string? selfOverride = null)
    {
        Scope scope = GetScope(method);
        var parts = new List<string>();
        if (method.HasThis && withSelf)
        {
            string selfType = selfOverride ?? SelfCType(method);
            parts.Add(withNames ? $"{selfType} {(HasSelfShim(method) && selfOverride == null ? "self_slot" : "self")}" : selfType);
        }
        foreach (IRParameter parameter in method.Parameters)
        {
            string name = scope.Incoming.TryGetValue(parameter, out string? incoming) ? incoming : scope.Parameters[parameter];
            parts.Add(withNames ? $"{ParameterCType(parameter)} {name}" : ParameterCType(parameter));
        }
        return parts.Count == 0 ? "void" : string.Join(", ", parts);
    }

    private string Signature(IRMethod method)
    {
        return $"{NeverReturns(method)}{_linkage}{InlineWish(method)}{CType(method.ReturnType)} {_names.Method(method)}({ParameterList(method, withNames: true)})";
    }

    /// <summary>
    /// What passes [MethodImpl(MethodImplOptions.AggressiveInlining)] on to the C compiler
    /// (IRMethod.IsAggressiveInlining): CS2X_AGGRESSIVE_INLINING, which the native runtime
    /// defines for each compiler (cs2x_runtime.h, with the measurements): the "inline" of C99
    /// for GCC and Clang, a hint with which the compiler still decides; __forceinline for
    /// Visual C++; nothing in C89.
    ///
    /// Only where the function is static, which is single-file output. In multi-file output a
    /// function is defined in one translation unit and called from others, where the compiler
    /// does not see its body, and "inline" without "static" is another thing in C.
    /// </summary>
    private string InlineWish(IRMethod method)
    {
        return _linkage.Length != 0 && method.IsAggressiveInlining ? "CS2X_AGGRESSIVE_INLINING " : "";
    }

    /// <summary>
    /// What tells the C compiler that a method the loader made for a throw expression never
    /// returns (IRMethod.NeverReturns): C11 _Noreturn through CS2X_NORETURN, which is nothing in
    /// C89. A caller then keeps nothing for the side that throws, as with the statement.
    /// </summary>
    private static string NeverReturns(IRMethod method) => method.NeverReturns ? "CS2X_NORETURN " : "";

    // ---------------------------------------------------------------------------------------------
    // Functions
    // ---------------------------------------------------------------------------------------------

    private string GenerateCode()
    {
        var w = new CWriter();
        foreach (IRType type in _types) WriteTypeCode(w, type);
        WriteDisposers(w);
        return w.ToString();
    }

    /// <summary>The functions of one type.</summary>
    private void WriteTypeCode(CWriter w, IRType type)
    {
        foreach (IRMethod method in type.Methods)
        {
            if (method.Kind == IRMethodKind.DelegateInvoke) WriteDelegateInvoke(w, method);
            else if (IsAtomicOperation(method)) WriteAtomicFunction(w, method);
            else if (HasBody(method)) WriteFunction(w, method);
        }
    }

    /// <summary>
    /// A method of Interlocked or Volatile where threads are real. Calls of it are written as the
    /// atomic operation directly (CallText); the function only exists for a delegate made from
    /// the method, and does the same operation, not the method's C# body.
    /// </summary>
    private void WriteAtomicFunction(CWriter w, IRMethod method)
    {
        Scope scope = GetScope(method);
        var arguments = new List<string>();
        foreach (IRParameter parameter in method.Parameters)
        {
            arguments.Add(scope.Incoming.TryGetValue(parameter, out string? incoming) ? incoming : scope.Parameters[parameter]);
        }
        string call = $"{method.AtomicName}({string.Join(", ", arguments)})";

        w.Comment(method.DisplayName);
        w.Line(Signature(method));
        w.Open();
        if (method.ReturnType.IsVoid) w.Line(call + ";");
        else if (method.ReturnType.IsReferenceType) w.Line($"return ({CType(method.ReturnType)}){call};");
        else w.Line($"return {call};");
        w.Close();
        w.Line();
    }

    private void WriteFunction(CWriter w, IRMethod method)
    {
        Scope scope = GetScope(method);
        _fn = new FunctionState { Method = method, Scope = scope, IsVolatile = method.HasTry };
        _fn.Unwritten = FindUnwrittenConversions(method);
        _fn.Body.Indent();
        if (method.HasTry || method.HasUsing || method.HasLock) ComputeLabelDepths(method.Body!, 0);

        // Shadow stack: a catch or a finally block sets the top of the chain to the frame of its function, so there is one.
        if (_shadow && method.HasTry) _fn.Safepoint = true;
        if (_shadow) _fn.OffFrame = LocalsOffFrame(method, out _fn.Quiet);
        FindBlockLocals(method);

        foreach (IRLocal local in method.Locals) LocalName(local);
        Statements(method.Body!.Statements);

        // A function that falls off its end returns there (yield checks, form 3).
        if (LastStatement(method.Body.Statements) is not (IRReturn or IRThrow or IRGoto))
        {
            YieldFlush();
            PopFrame();
        }

        bool yieldEntry = Yields && RecursiveMethods().Contains(method);
        if (yieldEntry) Safepoint();

        w.Comment(method.DisplayName);
        w.Line(Signature(method));
        w.Open();
        bool hasDeclarations = false;
        var members = new List<string>(); // of the frame (shadow stack)
        var kept = new List<string>();    // of "kept" (a function with a try statement)
        var entry = new List<string>();
        if (HasSelfShim(method) && IRWalk.AllExpressions(method.Body).Any(expression => expression is IRThis))
        {
            string type = CType(method.DeclaringType);
            w.Line($"{type} self = ({type})self_slot;");
            hasDeclarations = true;
        }
        foreach (IRParameter parameter in method.Parameters)
        {
            if (!scope.Incoming.TryGetValue(parameter, out string? incoming)) continue;
            if (IsSlotType(parameter.Type))
            {
                members.Add($"{CType(parameter.Type)}{Qualifier(parameter.Type, parameter)} {scope.Parameters[parameter]};");
                entry.Add($"{RootsPrefix}{scope.Parameters[parameter]} = {incoming};");
                continue;
            }
            w.Line($"{CType(parameter.Type)}{Qualifier(parameter.Type, parameter)} {scope.Parameters[parameter]} = {incoming};");
            hasDeclarations = true;
        }
        foreach (KeyValuePair<IRLocal, string> local in scope.Locals)
        {
            // "T volatile name" rather than "volatile T name": for pointer types the pointer itself must be volatile.
            if (_fn.InBlock.Contains(local.Key)) continue;
            string type = LocalCType(local.Key);
            if (InFrame(local.Key))
            {
                members.Add($"{type}{Qualifier(local.Key.Type, local.Key)} {local.Value};");
                continue;
            }
            if (IsKept(local.Key))
            {
                kept.Add($"{type} {local.Value};");
                continue;
            }
            w.Line($"{type}{Qualifier(local.Key.Type, local.Key)} {local.Value}{StackNulling(type)};");
            hasDeclarations = true;
        }
        if (_fn.IsVolatile)
        {
            // What is not a member of "kept" or of the frame, and must be kept as well: its address is a member.
            foreach (IRParameter parameter in method.Parameters)
            {
                if (!KeptByAddress(parameter)) continue;
                string name = scope.Parameters[parameter];
                kept.Add($"{CType(parameter.Type)}* {name};");
                entry.Add($"{KeptPrefix}{name} = &{name};");
            }
            foreach (KeyValuePair<IRLocal, string> local in scope.Locals)
            {
                if (!KeptByAddress(local.Key)) continue;
                kept.Add($"{CType(local.Key.Type)}* {local.Value};");
                entry.Add($"{KeptPrefix}{local.Value} = &{local.Value};");
            }
        }
        foreach ((string type, string name, string text) in _fn.Temporaries)
        {
            if (text != name)
            {
                members.Add($"{type} {name};");
                continue;
            }
            w.Line($"{type} {name}{StackNulling(type)};");
            hasDeclarations = true;
        }
        foreach ((string type, string name) in _fn.Slots) members.Add($"{type} {name};");

        // Shadow stack: the frame, on the chain when the code can be running while something collects.
        bool onChain = _fn.Safepoint && (members.Count > 0 || method.HasTry);
        if (members.Count > 0 || onChain)
        {
            w.Line("struct");
            w.Open();
            if (onChain) w.Line("cs2x_shadow_frame link;");
            foreach (string member in members) w.Line(member);
            w.Close($" {Roots}{(_options.StackNulling ? " = {0}" : "")};");
            hasDeclarations = true;
        }
        if (onChain && _fn.ReturnValue != null)
        {
            string type = CType(method.ReturnType);
            w.Line($"{type} {_fn.ReturnValue}{StackNulling(type)};");
        }
        if (_fn.YieldCounter != null)
        {
            // Volatile in a function with a try statement, like every scalar local there (setjmp/longjmp rule).
            w.Line($"int{(_fn.IsVolatile ? " volatile" : "")} {_fn.YieldCounter} = CS2X_YIELD_INTERVAL;");
            hasDeclarations = true;
        }
        if (kept.Count > 0)
        {
            w.Line("struct");
            w.Open();
            foreach (string member in kept) w.Line(member);
            w.Close($" {Kept}{(_options.StackNulling ? " = {0}" : "")};");
            hasDeclarations = true;
        }
        if (hasDeclarations && _fn.Body.Length > 0) w.Line();
        if (onChain) w.Line($"CS2X_SHADOW_PUSH({Roots});");
        foreach (string line in entry) w.Line(line);

        if (yieldEntry) w.Line("CS2X_YIELD_ENTRY();");
        w.Raw(WithFrame(_fn.Body.ToString(), onChain, kept.Count > 0));
        w.Close();
        w.Line();
        _fn = null!;
    }

    /// <summary>
    /// Shadow stack: a line of a function body that is there only when the function has a frame
    /// on the chain (<see cref="ChainMark"/>), or only when it has none (<see cref="PlainMark"/>).
    /// A function with a try statement: a line that is there only when the function has the
    /// struct "kept" (<see cref="KeptMark"/>). Which it is, is known when the whole body has
    /// been emitted.
    /// </summary>
    private const string ChainMark = "\u0001chain:";
    private const string PlainMark = "\u0001plain:";
    private const string KeptMark = "\u0001kept:";

    /// <summary>Where a function returns: its frame goes off the chain.</summary>
    private void PopFrame()
    {
        if (_shadow) Line($"{ChainMark}CS2X_SHADOW_POP({Roots});");
    }

    private static string WithFrame(string body, bool onChain, bool hasKept)
    {
        if (!body.Contains('\u0001')) return body;
        var result = new StringBuilder(body.Length);
        foreach (string line in body.Split('\n'))
        {
            int mark = line.IndexOf('\u0001');
            if (mark < 0)
            {
                result.Append(line).Append('\n');
                continue;
            }
            string rest = line.Substring(mark);
            string used;
            if (rest.StartsWith(KeptMark, StringComparison.Ordinal))
            {
                if (!hasKept) continue;
                used = KeptMark;
            }
            else
            {
                bool forChain = rest.StartsWith(ChainMark, StringComparison.Ordinal);
                if (forChain != onChain) continue;
                used = forChain ? ChainMark : PlainMark;
            }
            result.Append(line, 0, mark).Append(rest, used.Length, rest.Length - used.Length).Append('\n');
        }
        // The body ended with a line end, which the split turned into one empty line more.
        if (result.Length > 0) result.Length--;
        return result.ToString();
    }

    /// <summary>
    /// Delegate invocation. A delegate stores the function as a generic function pointer; it is cast
    /// back to its signature here. When the delegate has a target the function is an instance method
    /// and receives the target as "self". C89 lowering note: the cast names "self" as cs2x_object*
    /// while the method declares its own class pointer; all object pointers share one representation.
    /// </summary>
    private void WriteDelegateInvoke(CWriter w, IRMethod method)
    {
        Scope scope = GetScope(method);
        string returnType = CType(method.ReturnType);
        string parameterTypes = ParameterList(method, withNames: false, withSelf: false);
        string withTarget = parameterTypes == "void" ? "cs2x_object*" : "cs2x_object*, " + parameterTypes;
        string arguments = string.Join(", ", method.Parameters.Select(parameter => scope.Parameters[parameter]));
        string prefix = method.ReturnType.IsVoid ? "" : "return ";
        string local = UniqueLocal(scope, "delegate");

        w.Comment(method.DisplayName);
        w.Line(Signature(method));
        w.Open();
        w.Line($"cs2x_delegate* {local} = (cs2x_delegate*)self;");
        w.Line($"if ({local}->target != NULL)");
        w.Open();
        w.Line($"{prefix}(({returnType} (*)({withTarget})){local}->method)({local}->target{(arguments.Length > 0 ? ", " + arguments : "")});");
        if (method.ReturnType.IsVoid) w.Line("return;");
        w.Close();
        w.Line($"{prefix}(({returnType} (*)({parameterTypes})){local}->method)({arguments});");
        w.Close();
        w.Line();
    }

    // ---------------------------------------------------------------------------------------------
    // Statements
    // ---------------------------------------------------------------------------------------------

    private void Line(string text) => _fn.Body.Line(text);

    // ---------------------------------------------------------------------------------------------
    // Locals in their blocks
    //
    // A local of C# belongs to the block it is declared in, and the C follows the blocks of the
    // program: the local is declared at the top of the C block its declaration is written in,
    // which is where C89 wants a declaration (C99 could declare it at the statement; the same C
    // must compile as C89).
    //
    //     for (i = 0; i < n; i++)            for (int i = 0; i < n; i++)
    //     {                                  {
    //         cs2x_int32 item;                   int item = items[i];
    //         item = items->data[i];             ...
    //         ...
    //
    // IntermediateSyntax says which locals are named only from their declaration on
    // (IRLocalScope). The variable of a "for" is declared in the block the loop is in: a "for"
    // of C89 declares nothing. The names stay unique in the function, so a block never hides a
    // variable of another.
    //
    // What stays at the top of the function, declared once for all of it:
    //
    //  * every local of a function with a try statement. Its locals must survive the jump of an
    //    exception (volatile scalars, the struct "kept" with the addresses of the others,
    //    CEmitter.Kept.cs), and that form is the safe one, not the one that follows the program;
    //  * a local in the frame of the function (shadow stack): the frame is one struct;
    //  * the temporaries, and the locals IntermediateSyntax does not return (no declaration
    //    statement, or named outside the statements that follow it).
    //
    // With stack nulling a local starts as zero where it is declared, so every time its block is
    // entered. The one block that is entered without passing its top is a section of a switch
    // that a "goto case" jumps to: in such a build a local of a section is declared in the block
    // the switch is in, and nothing skips its zero.
    //
    // The compilers give a local the same register or stack slot wherever it is declared, so
    // this costs nothing when the program runs.
    // ---------------------------------------------------------------------------------------------

    private void FindBlockLocals(IRMethod method)
    {
        if (_fn.IsVolatile) return;
        foreach (IRLocal local in IRLocalScope.Of(method).Keys)
        {
            if (InFrame(local)) continue;
            _fn.Scoped ??= new HashSet<IRLocal>();
            _fn.Scoped.Add(local);
        }
    }

    /// <summary>Declares a local at the top of the block that is open, where it is one of those (FindBlockLocals). At the top of the function otherwise, with the others.</summary>
    /// <summary>The C type of a local: a pointer to the type of its storage for a ref local.</summary>
    private string LocalCType(IRLocal local) => CType(local.Type) + (local.IsByReference ? "*" : "");

    private void DeclareInBlock(IRLocal local)
    {
        if (_fn.Scoped == null || !_fn.Scoped.Contains(local)) return;
        if (_fn.InBlock.Contains(local))
        {
            throw new CEmitException($"Internal error: the declaration of the local '{local.Name}' of '{_fn.Method.DisplayName}' is written twice.");
        }
        string type = LocalCType(local);
        if (_fn.Body.Declare($"{type} {LocalName(local)}{StackNulling(type)};")) _fn.InBlock.Add(local);
    }

    private void Statements(IEnumerable<IRStatement> statements)
    {
        foreach (IRStatement statement in statements) Statement(statement);
    }

    /// <summary>Emits a statement as the body of a control statement, always inside braces.</summary>
    private void Braced(IRStatement? statement)
    {
        _fn.Body.Open();
        if (statement is IRBlock block) Statements(block.Statements);
        else if (statement != null) Statement(statement);
        _fn.Body.Close();
    }

    /// <summary>Writes the side effects that must happen before the statement that uses an expression.</summary>
    private void Flush(List<string> effects)
    {
        foreach (string effect in effects) Line(Unwrap(effect) + ";");
        effects.Clear();
    }

    private readonly Dictionary<IRJumpBlock, string> _jumpBlockLabels = new(ReferenceEqualityComparer.Instance);

    /// <summary>The C label of a block a jump leaves (it stands after the block) or starts again (before it).</summary>
    private string JumpBlockLabel(IRJumpBlock block)
    {
        if (!_jumpBlockLabels.TryGetValue(block, out string? name))
        {
            name = "cs2x_block_" + _jumpBlockLabels.Count;
            _jumpBlockLabels.Add(block, name);
        }
        return name;
    }

    private void Statement(IRStatement statement)
    {
        if (_fn.Quiet != null && _fn.Quiet.Contains(statement))
        {
            // Shadow stack: a local is off the frame because nothing in this statement can collect.
            int before = _fn.Safepoints;
            StatementCore(statement);
            if (_fn.Safepoints != before)
            {
                throw new CEmitException($"Internal error: a statement of '{_fn.Method.DisplayName}' that was taken to be unable to start a collection can start one (CEmitter.Frames.cs).");
            }
            return;
        }
        StatementCore(statement);
    }

    private void StatementCore(IRStatement statement)
    {
        switch (statement)
        {
            case IRBlock block:
                if (block.IsWritten)
                {
                    // A block the program wrote between other statements: its braces are a scope in C as well.
                    _fn.Body.Open();
                    Statements(block.Statements);
                    _fn.Body.Close();
                    break;
                }
                Statements(block.Statements);
                break;

            case IREmptyStatement:
                break;

            case IRExpressionStatement expression:
                ExpressionStatement(expression.Expression);
                break;

            case IRLocalDeclaration declaration:
                DeclareInBlock(declaration.Local);
                if (declaration.Initializer != null)
                {
                    var effects = new List<string>();
                    // A ref local is given the address of its storage, which is found once, here.
                    string value = declaration.Local.IsByReference ? Address(declaration.Initializer, effects) : ValueCore(declaration.Initializer, effects);
                    Flush(effects);
                    Line($"{LocalName(declaration.Local)} = {Unwrap(value)};");
                }
                break;

            case IRIf conditional:
                If(conditional);
                break;

            case IRWhile loop:
                Line($"while ({Unwrap(Value(loop.Condition))})");
                Loop(loop.Body);
                break;

            case IRDoWhile loop:
                Line("do");
                Loop(loop.Body);
                Line($"while ({Unwrap(Value(loop.Condition))});");
                break;

            case IRFor loop:
                // "for (i = 0; ...)": what the program wrote in the header stays there, where each part is one
                // expression of C. (The declaration itself is at the top of the block the loop is in, as C89
                // wants it.) A loop with yield checks is rebuilt below, and starts after its initializers.
                string initializers = Yields ? "" : ForInitializers(loop);
                if (initializers.Length == 0) Statements(loop.Initializers);
                bool checkEveryRound = Yields;
                if (Yields && CountedLoop(loop) is { } counted)
                {
                    if (ShortLoopRounds(loop, counted.Index, counted.Bound) is not { } rounds)
                    {
                        SplitLoop(loop, counted.Index, counted.Bound);
                        break;
                    }
                    // Yield checks, form 2 for a short loop: counted once, in front of a loop that stays as it is.
                    ShortLoopCheck(rounds);
                    checkEveryRound = false;
                }
                string condition = loop.Condition != null ? Unwrap(Value(loop.Condition)) : "";
                string increments = string.Join(", ", loop.Increments.Select(increment => Unwrap(StatementExpression(increment))));
                Line($"for ({initializers}; {condition}; {increments})".Replace("; )", ";)"));
                Loop(loop.Body, yieldCheck: checkEveryRound);
                break;

            case IRSwitch switchStatement:
                Switch(switchStatement);
                break;

            case IRJumpBlock block:
                {
                    // Statements a jump leaves or starts again. Only a program without try and
                    // catch has one (IRWithoutCatch): C keeps the labels of the program otherwise.
                    string name = JumpBlockLabel(block);
                    if (block.IsLoop) _fn.Body.Flush(name + ": ;");
                    _fn.Body.Open();
                    Statements(block.Statements);
                    _fn.Body.Close();
                    if (!block.IsLoop) _fn.Body.Flush(name + ": ;");
                    break;
                }

            case IRBreak { Target: { } left }:
                Line($"goto {JumpBlockLabel(left)};");
                break;

            case IRGoto { Target: IRJumpBlock target }:
                Line($"goto {JumpBlockLabel(target)};");
                break;

            case IRBreak:
                Unwind(_fn.BreakDepths.Count > 0 ? _fn.BreakDepths.Peek() : 0);
                Line(_fn.BreakLabels.Count > 0 && _fn.BreakLabels.Peek() is { } after ? $"goto {after};" : "break;");
                break;

            case IRContinue:
                Unwind(_fn.ContinueDepths.Count > 0 ? _fn.ContinueDepths.Peek() : 0);
                Line("continue;");
                break;

            case IRReturn returned:
                Return(returned);
                break;

            case IRLabel label:
                // A label must be followed by a statement, hence the empty one.
                _fn.Body.Flush(LabelName(label.Name) + ": ;");
                _fn.EmittedLabels.Add(label.Name);
                break;

            case IRGoto jump:
                // A jump backward is a loop (yield checks, form 1).
                if (Yields && _fn.EmittedLabels.Contains(jump.Label)) YieldCheck();
                Unwind(_fn.LabelDepths.TryGetValue(jump.Label, out int depth) ? depth : 0);
                Line($"goto {LabelName(jump.Label)};");
                break;

            case IRThrow thrown:
                Throw(thrown);
                break;

            case IRTry tryStatement:
                Try(tryStatement);
                break;

            case IRUsing usingStatement:
                Using(usingStatement);
                break;

            case IRLock lockStatement:
                Lock(lockStatement);
                break;

            default:
                throw new CEmitException($"Statement '{statement.GetType().Name}' is not handled by the C emitter.");
        }
    }

    private static string LabelName(string name) => "L_" + CNames.Sanitize(name);

    private void ExpressionStatement(IRExpression expression)
    {
        switch (expression)
        {
            case IRSequence sequence:
                foreach (IRExpression effect in sequence.Effects) ExpressionStatement(effect);
                if (IRAnalysis.HasSideEffects(sequence.Value)) ExpressionStatement(sequence.Value);
                break;

            case IRConditional { Type.IsVoid: true } conditional:
                {
                    // A conditional that is evaluated for what it does ("?." or "??=" as a statement) is an if statement.
                    var effects = new List<string>();
                    string condition = ValueCore(conditional.Condition, effects);
                    Flush(effects);
                    Line($"if ({Unwrap(condition)})");
                    _fn.Body.Open();
                    ExpressionStatement(conditional.WhenTrue);
                    _fn.Body.Close();
                    if (IRAnalysis.HasSideEffects(conditional.WhenFalse))
                    {
                        Line("else");
                        _fn.Body.Open();
                        ExpressionStatement(conditional.WhenFalse);
                        _fn.Body.Close();
                    }
                    break;
                }

            case IRIncrement increment:
                {
                    var effects = new List<string>();
                    if (IsVolatileFieldPlace(increment.Target))
                    {
                        // Prefix: the write is the expression itself, and nothing is left over to compute.
                        string write = VolatileIncrement(increment.Target, increment.IsDecrement, postfix: false, effects);
                        Flush(effects);
                        Line(write + ";");
                        break;
                    }
                    string target = Place(increment.Target, effects);
                    Flush(effects);
                    Line(Step(increment, target) + ";");
                    break;
                }

            default:
                {
                    var effects = new List<string>();
                    string value = ValueCore(expression, effects);
                    Flush(effects);
                    if (expression is IRAssignment or IRCompoundAssignment or IRCall) Line(Unwrap(value) + ";");
                    else if (!IsIdentifier(value)) Line($"(void){value};");
                    break;
                }
        }
    }

    /// <summary>An expression used only for its effect, in a place where a statement cannot go (a for increment).</summary>
    private string StatementExpression(IRExpression expression)
    {
        if (expression is IRIncrement increment)
        {
            var effects = new List<string>();
            if (IsVolatileFieldPlace(increment.Target))
            {
                string write = VolatileIncrement(increment.Target, increment.IsDecrement, postfix: false, effects);
                return Comma(effects, write);
            }
            string target = Place(increment.Target, effects);
            return Comma(effects, Step(increment, target));
        }
        return Value(expression);
    }

    /// <summary>
    /// The initializers of a "for" as the first part of its header ("i = 0, n = count"), where
    /// every one is a variable that gets a value which is one expression. Otherwise they are
    /// written as statements, here, and the text that comes back is empty.
    /// </summary>
    private string ForInitializers(IRFor loop)
    {
        if (loop.Initializers.Count == 0) return "";
        foreach (IRStatement initializer in loop.Initializers)
        {
            if (initializer is not IRLocalDeclaration { Initializer: not null, Local.IsByReference: false }) return "";
        }

        var parts = new List<(List<string> Effects, string Text)>();
        foreach (IRStatement initializer in loop.Initializers)
        {
            var declaration = (IRLocalDeclaration)initializer;
            DeclareInBlock(declaration.Local);
            var effects = new List<string>();
            string value = ValueCore(declaration.Initializer!, effects);
            parts.Add((effects, $"{LocalName(declaration.Local)} = {Unwrap(value)}"));
        }
        if (parts.TrueForAll(part => part.Effects.Count == 0)) return string.Join(", ", parts.Select(part => part.Text));

        foreach ((List<string> effects, string text) in parts)
        {
            Flush(effects);
            Line(text + ";");
        }
        return " ";
    }

    /// <summary>A step whose value is not used, as the program wrote it: "x++" or "++x".</summary>
    private static string Step(IRIncrement increment, string target)
    {
        string op = increment.IsDecrement ? "--" : "++";
        return increment.IsWrittenPostfix ? target + op : op + target;
    }

    /// <summary>True when the text is a variable: a name, with a shadow stack a member of the function's frame, or a member of "kept".</summary>
    private bool IsIdentifier(string text)
    {
        int start = _shadow && text.StartsWith(RootsPrefix, StringComparison.Ordinal) ? RootsPrefix.Length
            : _fn is { IsVolatile: true } && text.StartsWith(KeptPrefix, StringComparison.Ordinal) ? KeptPrefix.Length
            : 0;
        for (int i = start; i < text.Length; i++)
        {
            char c = text[i];
            if (!(char.IsAsciiLetterOrDigit(c) || c == '_')) return false;
        }
        return text.Length > start;
    }

    private void If(IRIf conditional)
    {
        var effects = new List<string>();
        string condition = ValueCore(conditional.Condition, effects);
        Flush(effects);
        Line($"if ({Unwrap(condition)})");
        Braced(conditional.WhenTrue);

        IRStatement? other = conditional.WhenFalse;
        while (other != null)
        {
            if (other is IRBlock { Statements.Count: 0 }) break;
            IRIf? chained = other as IRIf ?? (other is IRBlock { Statements.Count: 1 } block ? block.Statements[0] as IRIf : null);
            if (chained == null)
            {
                Line("else");
                Braced(other);
                break;
            }

            // "else if" only when the condition needs no statements of its own in front of it.
            var chainedEffects = new List<string>();
            string chainedCondition = ValueCore(chained.Condition, chainedEffects);
            if (chainedEffects.Count > 0)
            {
                Line("else");
                _fn.Body.Open();
                Flush(chainedEffects);
                Line($"if ({Unwrap(chainedCondition)})");
                Braced(chained.WhenTrue);
                if (chained.WhenFalse != null && chained.WhenFalse is not IRBlock { Statements.Count: 0 })
                {
                    Line("else");
                    Braced(chained.WhenFalse);
                }
                _fn.Body.Close();
                break;
            }

            Line($"else if ({Unwrap(chainedCondition)})");
            Braced(chained.WhenTrue);
            other = chained.WhenFalse;
        }
    }

    /// <summary>
    /// The body of a loop. In a program with emulated threads every round begins with a yield
    /// check, unless the caller makes the checks itself (see "Yield checks" in CEmitter.Threads.cs).
    /// </summary>
    private void Loop(IRStatement body, bool yieldCheck = true, string? breakLabel = null)
    {
        _fn.BreakDepths.Push(_fn.TryStack.Count);
        _fn.ContinueDepths.Push(_fn.TryStack.Count);
        _fn.BreakLabels.Push(breakLabel);
        _fn.Body.Open();
        if (yieldCheck && Yields) YieldCheck();
        if (body is IRBlock block) Statements(block.Statements);
        else if (body != null) Statement(body);
        _fn.Body.Close();
        _fn.BreakLabels.Pop();
        _fn.ContinueDepths.Pop();
        _fn.BreakDepths.Pop();
    }

    private void Switch(IRSwitch switchStatement)
    {
        var effects = new List<string>();
        string value = ValueCore(switchStatement.Value, effects);
        Flush(effects);
        Line($"switch ({Unwrap(value)})");

        // The braces of the switch take no declaration: what stands in front of the first "case"
        // is never run, so a local that starts as zero would not.
        _fn.Body.Open(declares: false);
        _fn.BreakDepths.Push(_fn.TryStack.Count);
        _fn.BreakLabels.Push(null);
        foreach (IRSwitchSection section in switchStatement.Sections)
        {
            foreach (IRLiteral label in section.Labels) Line($"case {Unwrap(Literal(label))}:");
            if (section.IsDefault) Line("default:");
            _fn.Body.Open(declares: !_options.StackNulling);

            // "case 1: { ... }": the braces of the section are the ones the program wrote.
            if (section.Body.Count == 1 && section.Body[0] is IRBlock { IsWritten: true } only) Statements(only.Statements);
            else Statements(section.Body);

            // C# sections never fall through; make that explicit unless the section already jumps away.
            IRStatement? last = LastStatement(section.Body);
            if (last is not (IRBreak or IRReturn or IRContinue or IRGoto or IRThrow)) Line("break;");
            _fn.Body.Close();
        }
        _fn.BreakLabels.Pop();
        _fn.BreakDepths.Pop();
        _fn.Body.Close();
    }

    private static IRStatement? LastStatement(IReadOnlyList<IRStatement> statements)
    {
        IRStatement? last = statements.Count > 0 ? statements[^1] : null;
        while (last is IRBlock { Statements.Count: > 0 } block) last = block.Statements[^1];
        return last;
    }

    private void Return(IRReturn returned)
    {
        YieldFlush();
        if (returned.Value == null)
        {
            Unwind(0);
            PopFrame();
            Line("return;");
            return;
        }

        var effects = new List<string>();
        string value = ValueCore(returned.Value, effects);
        Flush(effects);
        if (_fn.TryStack.Count == 0)
        {
            if (_shadow && !IsIdentifier(value) && HasSafepoint(returned.Value))
            {
                // Shadow stack: computing the value can collect, so it is computed while the frame
                // is on the chain. From there to the caller's store nothing can.
                _fn.ReturnValue ??= UniqueLocal(_fn.Scope, "result");
                Line($"{ChainMark}{_fn.ReturnValue} = {Unwrap(value)};");
                PopFrame();
                Line($"{ChainMark}return {_fn.ReturnValue};");
                Line($"{PlainMark}return {Unwrap(value)};");
                return;
            }
            PopFrame();
            Line($"return {Unwrap(value)};");
            return;
        }

        // Leaving try blocks: the value is computed first, then frames are popped and finally blocks run.
        string result = NewTemporary(CType(_fn.Method.ReturnType));
        Line($"{result} = {Unwrap(value)};");
        Unwind(0);
        PopFrame();
        Line($"return {result};");
    }

    /// <summary>True when evaluating the expression can start a collection: it calls something or makes an object.</summary>
    private static bool HasSafepoint(IRExpression expression)
    {
        foreach (IRExpression part in IRWalk.DescendantsAndSelf(expression))
        {
            if (part is IRCall or IRNewObject or IRNewArray or IRDelegateCreation) return true;
        }
        return false;
    }

    private void Throw(IRThrow thrown)
    {
        if (thrown.Value == null)
        {
            if (_fn.CaughtExceptions.Count == 0) throw new CEmitException($"A rethrow outside a catch block in '{_fn.Method.DisplayName}'.");
            Line($"cs2x_throw({_fn.CaughtExceptions.Peek()});");
            return;
        }

        var effects = new List<string>();
        int mark = _fn.Temporaries.Count;
        string value = ValueCore(thrown.Value, effects);
        Flush(effects);
        if (_shadow)
        {
            // cs2x_throw disposes the resources of the using statements on the way, which can
            // collect, before the exception is anywhere but in this function.
            Safepoint();
            if (!IsIdentifier(value) && !IsHeldTemporary(value, mark) && !HeldValue(thrown.Value, Array.Empty<Operand>()))
            {
                string held = NewTemporary(CType(thrown.Value.Type));
                Line($"{held} = {Unwrap(value)};");
                value = held;
            }
        }
        Line($"cs2x_throw({AsObject(thrown.Value.Type, value)});");
    }

    // ---------------------------------------------------------------------------------------------
    // try / catch / finally
    //
    // C89 lowering: a try block pushes a cs2x_try_frame and calls setjmp. cs2x_throw pops the top frame
    // and longjmps to it. Code that leaves a try block in any other way (falling out, return, break,
    // continue, goto) pops the frame itself and runs the finally blocks it leaves, which are simply
    // emitted again at each such exit.
    //
    // Frames of try statements and of using statements (see "using" below) are on one chain,
    // cs2x_try_top; "link.cleanup" is NULL in the frame of a try statement.
    //
    //   try { A } catch (E e) { B } finally { C }
    //
    // becomes
    //
    //   {
    //       frame f; pending = NULL;
    //       push f;                                  (f.link.previous = cs2x_try_top; f.link.cleanup = NULL; cs2x_try_top = &f.link;
    //                                                 and f.kept = &kept; when the function has that struct: CEmitter.Kept.cs)
    //       if (setjmp(f) == 0) {
    //           { frame g; push g;
    //             if (setjmp(g) == 0) { A; pop g; }
    //             else { caught = cs2x_exception; if (caught is E) { e = caught; B } else cs2x_throw(caught); } }
    //           pop f;
    //       } else pending = cs2x_exception;
    //       C
    //       if (pending != NULL) cs2x_throw(pending);
    //   }
    // ---------------------------------------------------------------------------------------------

    /// <summary>Records how many try regions enclose each label, so a goto knows what it leaves.</summary>
    private void ComputeLabelDepths(IRStatement? statement, int depth)
    {
        switch (statement)
        {
            case IRBlock block:
                foreach (IRStatement child in block.Statements) ComputeLabelDepths(child, depth);
                break;
            case IRLabel label:
                _fn.LabelDepths[label.Name] = depth;
                break;
            case IRIf conditional:
                ComputeLabelDepths(conditional.WhenTrue, depth);
                ComputeLabelDepths(conditional.WhenFalse, depth);
                break;
            case IRWhile loop:
                ComputeLabelDepths(loop.Body, depth);
                break;
            case IRDoWhile loop:
                ComputeLabelDepths(loop.Body, depth);
                break;
            case IRFor loop:
                ComputeLabelDepths(loop.Body, depth);
                break;
            case IRSwitch switchStatement:
                foreach (IRSwitchSection section in switchStatement.Sections)
                {
                    foreach (IRStatement child in section.Body) ComputeLabelDepths(child, depth);
                }
                break;
            case IRTry tryStatement:
                int outer = tryStatement.Finally != null ? depth + 1 : depth;
                ComputeLabelDepths(tryStatement.Body, tryStatement.Catches.Count > 0 ? outer + 1 : outer);
                foreach (IRCatch handler in tryStatement.Catches) ComputeLabelDepths(handler.Body, outer);
                ComputeLabelDepths(tryStatement.Finally, depth);
                break;
            case IRUsing usingStatement:
                ComputeLabelDepths(usingStatement.Body, depth + 1);
                break;
            case IRLock lockStatement:
                // Only a program that can start a thread has a frame for it (see Lock).
                ComputeLabelDepths(lockStatement.Body, _threaded ? depth + 1 : depth);
                break;
        }
    }

    /// <summary>Emits the code that leaves every try region deeper than <paramref name="depth"/>.</summary>
    private void Unwind(int depth)
    {
        List<TryEntry> stack = _fn.TryStack;
        if (stack.Count <= depth) return;

        // Finally blocks run in the context outside their try statement, so the stack is cut back
        // while they are emitted and restored afterwards.
        var saved = new List<TryEntry>(stack);
        for (int i = saved.Count - 1; i >= depth; i--)
        {
            TryEntry entry = saved[i];
            if (entry.FrameActive) Line($"cs2x_try_top = {entry.Frame}.link.previous;");
            if (entry.Exit != null) Line(entry.Exit);
            if (entry.Finally != null)
            {
                stack.RemoveRange(i, stack.Count - i);
                Statements(entry.Finally.Statements);
            }
        }
        stack.Clear();
        stack.AddRange(saved);
    }

    private void Try(IRTry tryStatement)
    {
        if (tryStatement.Finally == null)
        {
            TryCatch(tryStatement);
            return;
        }

        string frame = UniqueLocal(_fn.Scope, "frame");
        string pending = UniqueLocal(_fn.Scope, "pending");
        _fn.Body.Open();
        Line($"cs2x_try_frame {frame};");
        if (_shadow)
        {
            _fn.Slots.Add(("cs2x_object* volatile", pending));
            pending = RootsPrefix + pending;
            Line($"{pending} = NULL;");
        }
        else
        {
            Line($"cs2x_object* volatile {pending} = NULL;");
        }
        PushTryFrame(frame);
        Line($"if (setjmp({frame}.buffer) == 0)");
        _fn.Body.Open();
        var entry = new TryEntry { Frame = frame, FrameActive = true, Finally = tryStatement.Finally };
        _fn.TryStack.Add(entry);
        if (tryStatement.Catches.Count > 0) TryCatch(tryStatement);
        else Statements(tryStatement.Body.Statements);
        _fn.TryStack.Remove(entry);
        Line($"cs2x_try_top = {frame}.link.previous;");
        _fn.Body.Close();
        Line("else");
        _fn.Body.Open();
        if (_shadow) Line($"CS2X_SHADOW_RESET({Roots});");
        Line($"{pending} = cs2x_exception;");
        _fn.Body.Close();
        Statements(tryStatement.Finally.Statements);
        Line($"if ({pending} != NULL) cs2x_throw({pending});");
        _fn.Body.Close();
    }

    private void TryCatch(IRTry tryStatement)
    {
        string frame = UniqueLocal(_fn.Scope, "frame");
        _fn.Body.Open();
        Line($"cs2x_try_frame {frame};");
        PushTryFrame(frame);
        Line($"if (setjmp({frame}.buffer) == 0)");
        _fn.Body.Open();
        var entry = new TryEntry { Frame = frame, FrameActive = true };
        _fn.TryStack.Add(entry);
        Statements(tryStatement.Body.Statements);
        _fn.TryStack.Remove(entry);
        Line($"cs2x_try_top = {frame}.link.previous;");
        _fn.Body.Close();
        Line("else");
        _fn.Body.Open();

        // cs2x_throw popped the frame before jumping here.
        string caught = UniqueLocal(_fn.Scope, "caught");
        if (_shadow)
        {
            // longjmp left the top of the chain at the frame of the function that threw.
            _fn.Slots.Add(("cs2x_object*", caught));
            caught = RootsPrefix + caught;
            Line($"CS2X_SHADOW_RESET({Roots});");
            Line($"{caught} = cs2x_exception;");
        }
        else
        {
            Line($"cs2x_object* {caught} = cs2x_exception;");
        }
        _fn.CaughtExceptions.Push(caught);
        bool first = true;
        foreach (IRCatch handler in tryStatement.Catches)
        {
            Line($"{(first ? "if" : "else if")} (cs2x_is_instance({caught}, {TypeInfo(handler.ExceptionType)}))");
            _fn.Body.Open();
            if (handler.Local != null) Line($"{LocalName(handler.Local)} = ({CType(handler.Local.Type)}){caught};");
            Statements(handler.Body.Statements);
            _fn.Body.Close();
            first = false;
        }
        Line("else");
        _fn.Body.Open();
        Line($"cs2x_throw({caught});");
        _fn.Body.Close();
        _fn.CaughtExceptions.Pop();
        _fn.Body.Close();
        _fn.Body.Close();
    }

    private void PushTryFrame(string frame)
    {
        Line($"{frame}.link.previous = cs2x_try_top;");
        Line($"{frame}.link.cleanup = NULL;");
        Line($"{KeptMark}{frame}.kept = &{Kept};");
        Line($"cs2x_try_top = &{frame}.link;");
    }

    // ---------------------------------------------------------------------------------------------
    // using
    //
    // C89 lowering: a using statement means "try { body } finally { resource.Dispose(); }", and it
    // is not emitted as one. A try statement costs a setjmp on entry and makes every scalar local of
    // the function volatile, because longjmp returns into the function. A using statement needs neither:
    // all that must happen when an exception passes is one call that is known at compile time. So it
    // pushes a cs2x_using_frame, which holds that call and the resource and has no jmp_buf, onto the
    // chain of try frames. cs2x_throw pops the frames above the try statement it jumps to and
    // disposes the resource of each; it does that before the jump, while the function that holds
    // the resource is still on the stack. Nothing jumps into a function for its using statements, so
    // its locals stay ordinary locals. Entering and leaving a using statement is four stores and a
    // load. Measured on x64 with 300 million rounds of a loop whose body is a using statement on a
    // struct around a virtual call: 414 to 450 ms with GCC, Clang and MSVC, the same as the loop
    // without any statement around the call (442 to 445 ms), against 1208 to 1211 ms for the same
    // loop written with try/finally.
    //
    //   using (R r = E) { A }
    //
    // becomes
    //
    //   r = E;
    //   {
    //       cs2x_using_frame u;
    //       u.link.previous = cs2x_try_top;
    //       u.link.cleanup = R_Dispose_using;        (a function that takes the resource as void*)
    //       u.resource = r;                          (&r for a struct: Dispose runs on the variable itself)
    //       cs2x_try_top = &u.link;
    //       A
    //       cs2x_try_top = u.link.previous;
    //       if (r != NULL) R_Dispose(r);             (no test for a struct or a new object)
    //   }
    //
    // Code that leaves A in any other way (return, break, continue, goto) pops the frame and makes
    // the same call there, exactly as it runs a finally block (Unwind). The call is direct when the
    // implementation is known: always for a struct, and for a class when its Dispose is not virtual
    // or the class is sealed. Nothing is boxed and there is no interface dispatch, on either path.
    //
    // The order is that of C#: the innermost resource is disposed first; an exception thrown by a
    // Dispose while another exception is passing replaces it.
    // ---------------------------------------------------------------------------------------------

    private void Using(IRUsing statement)
    {
        IRType type = statement.Resource.Type;
        if (type.Kind != IRTypeKind.Struct && !type.IsReferenceType)
        {
            throw new CEmitException($"A using statement over a value of type '{type.FullName}' in '{_fn.Method.DisplayName}' is not handled by the C emitter.");
        }

        string frame = UniqueLocal(_fn.Scope, "frame");
        _fn.Body.Open();
        Line($"cs2x_using_frame {frame};");

        var effects = new List<string>();
        string resource = type.Kind == IRTypeKind.Struct ? Address(statement.Resource, effects) : ValueCore(statement.Resource, effects);
        Flush(effects);
        if (_shadow)
        {
            // The frame of the using statement is not one the collector reads.
            Safepoint();
            if (type.Kind != IRTypeKind.Struct && !IsIdentifier(resource))
            {
                string held = NewTemporary(CType(type));
                Line($"{held} = {Unwrap(resource)};");
                resource = held;
            }
        }
        Line($"{frame}.link.previous = cs2x_try_top;");
        Line($"{frame}.link.cleanup = {Disposer(statement.DisposeMethod, statement.IsVirtualDispose, type)};");
        Line($"{frame}.resource = (void*){resource};");
        Line($"cs2x_try_top = &{frame}.link;");

        var dispose = new IRBlock();
        dispose.Statements.Add(statement.Dispose);
        var entry = new TryEntry { Frame = frame, FrameActive = true, Finally = dispose };
        _fn.TryStack.Add(entry);
        Statements(statement.Body.Statements);
        _fn.TryStack.Remove(entry);

        Line($"cs2x_try_top = {frame}.link.previous;");
        Statement(statement.Dispose);
        _fn.Body.Close();
    }

    /// <summary>
    /// The function cs2x_throw calls to dispose the resource of a using statement: it takes the
    /// resource as "void*" (the object, or a pointer to the struct variable) and calls Dispose on
    /// it. One per Dispose implementation, written by <see cref="WriteDisposers"/>. It exists
    /// because calling Dispose itself through a pointer to a function that takes void* would not
    /// be C: the types of the two functions differ.
    /// </summary>
    private string Disposer(IRMethod method, bool isVirtual, IRType receiverType)
    {
        IRMethod target = BindCall(method, receiverType, isVirtual, out bool dispatch);
        if (!_disposers.TryGetValue((target, dispatch), out string? name))
        {
            name = _names.Global((target.IsExtern ? target.NativeName ?? "cs2x_missing_native" : _names.Method(target)) + (dispatch ? "__using_virtual" : "__using"));
            _disposers.Add((target, dispatch), name);
            _disposerOrder.Add((target, dispatch, name));
        }
        return name;
    }

    private readonly Dictionary<(IRMethod Method, bool Dispatch), string> _disposers = new();
    private readonly List<(IRMethod Method, bool Dispatch, string Name)> _disposerOrder = new();

    private string DisposerSignature(string name) => $"{_linkage}void {name}(void* resource)";

    /// <summary>The functions of <see cref="Disposer"/>. Emitting function bodies discovers them, so this comes after.</summary>
    private void WriteDisposers(CWriter w)
    {
        foreach ((IRMethod method, bool dispatch, string name) in _disposerOrder)
        {
            string self = $"({SelfCType(method)})resource";
            string function = dispatch
                ? VirtualFunction(method, "resource")
                : method.IsExtern ? method.NativeName ?? "cs2x_missing_native" : _names.Method(method);

            w.Comment($"{method.DisplayName} for cs2x_throw: disposes the resource of a using statement an exception passes");
            w.Line(DisposerSignature(name));
            w.Open();
            w.Line($"{function}({self});");
            w.Close();
            w.Line();
        }
    }
}

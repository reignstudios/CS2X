using System.Globalization;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.JS;

// -------------------------------------------------------------------------------------------------
// Struct results without a new object
//
// A struct value is an object. A function that returns a struct does not make one: it is given
// the object its result goes into as a parameter, "$r" (after "$this"), writes the result into
// it and returns it. So "a = f(x)" is "f(a, x)": no object is made and nothing is copied. The
// same holds for "new S(...)", which runs the constructor on the object the value goes into.
//
// 1. When a function writes its result
//
//    Only as the last thing it does, in one step in which no code of the program runs and
//    nothing can fail:
//
//        return place;        S$copy($r, place)           the value is evaluated first
//        return default;      S$zero($r)
//        return f(...);       f($r, ...)                  f does the same, by this rule
//        return new S(...);   S__ctor($r, ...)            when the constructor is "atomic": its body
//                                                         only stores numbers and references that
//                                                         are its parameters into every field
//                             S$copy($r, S__ctor(temporary, ...))   for any other constructor
//        return (a, b);       $r.Item1 = a, $r.Item2 = b  a tuple literal of numbers and references:
//                                                         the values are evaluated first
//
//    A function with a try or using statement could run a finally block after that step. Its
//    body is a function of its own (name$t) that returns an object, and the function itself only
//    copies that into $r.
//
//    Every function is written this way, the ones behind a virtual call or a delegate included.
//    So whatever the caller passes is unchanged for as long as any code of the callee runs, and
//    is never left half written: the caller may pass the object of the variable, field or
//    element the value is assigned to, also when the callee reads that very object ("a = f(a)")
//    and also when the call fails.
//
// 2. Temporaries
//
//    A result that is not assigned (an argument, the receiver of a call, "f().X") needs an
//    object for the moment. So does an argument of a struct type that the callee may change
//    (a parameter the callee only reads gets the caller's object, see JSEmitter.Borrow.cs).
//    That object is made once, when the program starts, and used again every time the code
//    runs: a variable outside the function (Function$$1). It is given up when the statement
//    ends, so the statements of a function share them.
//
//    The same goes for a local of a struct type: its object is made once (Function$$name) and
//    the code of the function names that object.
//
// 3. When that is not possible
//
//    A function can run again before it has returned: it calls itself, directly or through
//    others. The second run would use the same objects. What can call what is known for the
//    whole program (a virtual call can reach every implementation of its slot, a delegate every
//    method a delegate is made of, a use of a static member the static constructor, and
//    anything the hooks of the core library that a failed check calls), so the
//    emitter knows the functions that can be running twice and, in them, the calls that can
//    lead back into the function ("calls back" below).
//
//      * A temporary must not hold a value while such a call runs: one that is written before
//        a call back in the same statement is a new object (new S()), as it was before any of
//        this. A temporary written by the call back itself is fine, because of rule 1: the
//        callee writes it when all its code has run.
//      * A local keeps its one object when, in the statements from its first use to its last,
//        every call back is the whole right side of an assignment to the local (rule 1 again)
//        and does not use the local. A local declared in a loop is new in every round, so the
//        statements are those of the loop body. Any other local of such a function has an
//        object of its own in every run, as before, or takes over new objects
//        (FunctionState.Adopting).
//
//    A function that cannot run twice at once has none of these limits.
//
// What it costs: the objects stay alive, and so does what their fields refer to, until the
// code runs again. That is at most one value for each temporary and each local of the program.
//
// One thread: with thread emulation (later) a function can be running in two threads, and all
// of 2 and 3 has to be looked at again; rule 1 does not depend on it.
// -------------------------------------------------------------------------------------------------
public sealed partial class JSEmitter
{
    /// <summary>The methods that can run for a virtual slot, by the method that introduced the slot.</summary>
    private readonly Dictionary<IRMethod, List<IRMethod>> _implementations = new();

    /// <summary>The methods a delegate is made of somewhere: what a delegate call can run.</summary>
    private readonly List<IRMethod> _delegateTargets = new();

    /// <summary>The group of functions that can reach each other, for every function with a body.</summary>
    private readonly Dictionary<IRMethod, int> _component = new();

    /// <summary>The groups whose functions can be running more than once at the same time.</summary>
    private readonly HashSet<int> _reentrant = new();

    /// <summary>The objects that are made once: temporaries and locals of struct types.</summary>
    private readonly JSWriter _storage = new();

    /// <summary>The struct types that need the function that sets a value to zero.</summary>
    private readonly HashSet<IRType> _zeroed = new();

    private readonly Dictionary<IRMethod, bool> _atomicConstructors = new();
    private readonly Dictionary<IRMethod, bool> _zeroingConstructors = new();

    /// <summary>True for a function that is given the object its result goes into.</summary>
    private static bool ReturnsStruct(IRMethod method)
    {
        return method.ReturnType is { Kind: IRTypeKind.Struct } && !method.IsExtern && method.Kind != IRMethodKind.Constructor;
    }

    /// <summary>The body of a function that returns a struct and has a try or using statement is a function of its own.</summary>
    private static bool HasResultBody(IRMethod method) => ReturnsStruct(method) && (method.HasTry || method.HasUsing);

    // ---------------------------------------------------------------------------------------------
    // What can call what
    // ---------------------------------------------------------------------------------------------

    /// <summary>The functions an expression itself, its operands aside, can run when it is evaluated in <paramref name="within"/>.</summary>
    private IEnumerable<IRMethod> Callees(IRExpression expression, IRMethod within)
    {
        switch (expression)
        {
            case IRCall call:
                {
                    if (call.Method.Kind == IRMethodKind.DelegateInvoke)
                    {
                        foreach (IRMethod target in _delegateTargets) yield return target;
                        break;
                    }
                    bool hasReceiver = call.Instance != null && call.Method.HasThis;
                    IRMethod bound = BindCall(call.Method, hasReceiver ? call.Instance!.Type : null, call.IsVirtual, out bool dispatch);
                    if (dispatch)
                    {
                        foreach (IRMethod implementation in Implementations(bound)) yield return implementation;
                        break;
                    }
                    yield return bound;
                    if ((bound.IsStatic || bound.Kind == IRMethodKind.Constructor) && TriggeredStaticConstructor(bound.DeclaringType, within) is { } run) yield return run;
                    break;
                }

            case IRNewObject { Constructor: { } constructor }:
                {
                    yield return constructor;
                    if (TriggeredStaticConstructor(constructor.DeclaringType, within) is { } run) yield return run;
                    break;
                }

            case IRFieldAccess { Instance: null } access:
                {
                    if (TriggeredStaticConstructor(access.Field.DeclaringType, within) is { } run) yield return run;
                    break;
                }

            case IRDelegateCreation { Target: null } creation:
                {
                    if (TriggeredStaticConstructor(creation.Method.DeclaringType, within) is { } run) yield return run;
                    break;
                }
        }
    }

    private static IRMethod? TriggeredStaticConstructor(IRType type, IRMethod within)
    {
        return NeedsStaticConstructor(type, within) ? type.StaticConstructor : null;
    }

    private IReadOnlyList<IRMethod> Implementations(IRMethod method)
    {
        return _implementations.TryGetValue(method.SlotMethod ?? method, out List<IRMethod>? list) ? list : Array.Empty<IRMethod>();
    }

    /// <summary>
    /// Finds, for the whole program, the functions that can be running more than once at the
    /// same time: those that can reach themselves through calls.
    /// </summary>
    private void FindReentrantFunctions()
    {
        foreach (IRType type in _types)
        {
            foreach (IRMethod implementation in type.VirtualTable)
            {
                IRMethod slot = implementation.SlotMethod ?? implementation;
                if (!_implementations.TryGetValue(slot, out List<IRMethod>? list)) _implementations.Add(slot, list = new List<IRMethod>());
                if (!list.Contains(implementation)) list.Add(implementation);
            }
        }

        var bodies = new List<IRMethod>();
        var targets = new HashSet<IRMethod>();
        foreach (IRMethod method in _program.AllMethods)
        {
            if (!HasBody(method)) continue;
            bodies.Add(method);
            foreach (IRExpression expression in IRWalk.AllExpressions(method.Body))
            {
                if (expression is not IRDelegateCreation creation) continue;
                IRMethod bound = BindCall(creation.Method, creation.Target?.Type, creation.Target != null && creation.IsVirtual, out bool dispatch);
                if (!dispatch) targets.Add(bound);
                else foreach (IRMethod implementation in Implementations(bound)) targets.Add(implementation);
            }
        }
        _delegateTargets.AddRange(targets);

        // A check that fails, in the code or in the runtime file, calls a hook of the core library, from anywhere.
        var hooks = new List<IRMethod>();
        foreach (string name in CheckHooks)
        {
            if (_program.RuntimeHooks.TryGetValue(name, out IRMethod? hook) && HasBody(hook)) hooks.Add(hook);
        }

        var edges = new Dictionary<IRMethod, List<IRMethod>>();
        foreach (IRMethod method in bodies)
        {
            var callees = new HashSet<IRMethod>(hooks);
            callees.Remove(method);
            foreach (IRExpression expression in IRWalk.AllExpressions(method.Body))
            {
                foreach (IRMethod callee in Callees(expression, method))
                {
                    if (HasBody(callee)) callees.Add(callee);
                }
            }

            // An instance method of a value type can be the first code of the type that runs.
            IRType owner = method.DeclaringType;
            if (method.HasThis && method.Kind != IRMethodKind.Constructor && owner.IsValueType && owner.HasExplicitStaticConstructor && HasStaticConstructor(owner))
            {
                callees.Add(owner.StaticConstructor!);
            }
            edges.Add(method, callees.ToList());
        }

        // Tarjan's algorithm, without recursion: a program can have long chains of calls.
        var index = new Dictionary<IRMethod, int>();
        var low = new Dictionary<IRMethod, int>();
        var onStack = new HashSet<IRMethod>();
        var stack = new Stack<IRMethod>();
        var work = new Stack<(IRMethod Method, int Next)>();
        int counter = 0;
        int components = 0;

        foreach (IRMethod root in bodies)
        {
            if (index.ContainsKey(root)) continue;
            work.Push((root, 0));
            while (work.Count > 0)
            {
                (IRMethod method, int next) = work.Pop();
                if (next == 0)
                {
                    index[method] = low[method] = counter++;
                    stack.Push(method);
                    onStack.Add(method);
                }

                List<IRMethod> callees = edges[method];
                bool descended = false;
                for (int i = next; i < callees.Count; i++)
                {
                    IRMethod callee = callees[i];
                    if (!index.ContainsKey(callee))
                    {
                        work.Push((method, i + 1));
                        work.Push((callee, 0));
                        descended = true;
                        break;
                    }
                    if (onStack.Contains(callee)) low[method] = Math.Min(low[method], index[callee]);
                }
                if (descended) continue;

                if (low[method] == index[method])
                {
                    int component = components++;
                    int size = 0;
                    IRMethod member;
                    do
                    {
                        member = stack.Pop();
                        onStack.Remove(member);
                        _component[member] = component;
                        size++;
                    }
                    while (!ReferenceEquals(member, method));
                    if (size > 1 || callees.Contains(method)) _reentrant.Add(component);
                }
                if (work.Count > 0)
                {
                    IRMethod caller = work.Peek().Method;
                    low[caller] = Math.Min(low[caller], low[method]);
                }
            }
        }
    }

    /// <summary>True when the function can be running more than once at the same time.</summary>
    private bool IsReentrant(IRMethod method) => _component.TryGetValue(method, out int component) && _reentrant.Contains(component);

    /// <summary>True when evaluating the expression itself, its operands aside, can lead back into the function that is being written.</summary>
    private bool CallsBack(IRExpression expression)
    {
        if (!_fn.Reentrant) return false;
        int component = _component[_fn.Method];
        foreach (IRMethod callee in Callees(expression, _fn.Method))
        {
            if (_component.TryGetValue(callee, out int other) && other == component) return true;
        }
        return false;
    }

    // ---------------------------------------------------------------------------------------------
    // Constructors of structs
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// A value made of numbers and references the constructor was given, and of static fields
    /// that are set up by then: evaluating it runs nothing and cannot fail.
    /// </summary>
    private static bool IsPlainOperand(IRExpression expression, IRMethod constructor)
    {
        switch (expression)
        {
            case IRLiteral:
                return expression.Type.Kind != IRTypeKind.Struct;
            case IRParameterReference { Parameter.IsByReference: false }:
                return expression.Type.Kind != IRTypeKind.Struct;
            case IRFieldAccess { Instance: null } access:
                return expression.Type.Kind != IRTypeKind.Struct && !NeedsStaticConstructor(access.Field.DeclaringType, constructor);
            case IRUnary unary:
                return IsPlainOperand(unary.Operand, constructor);
            case IRBinary binary:
                return binary.Operator is not (IRBinaryOperator.Divide or IRBinaryOperator.Remainder) && IsPlainOperand(binary.Left, constructor) && IsPlainOperand(binary.Right, constructor);
            case IRCast { Kind: IRCastKind.Numeric or IRCastKind.Upcast } cast:
                return IsPlainOperand(cast.Operand, constructor);
            case IRConditional conditional:
                return IsPlainOperand(conditional.Condition, constructor) && IsPlainOperand(conditional.WhenTrue, constructor) && IsPlainOperand(conditional.WhenFalse, constructor);
            default:
                return false;
        }
    }

    /// <summary>The field a statement of a constructor stores into, when the statement is "this.field = value".</summary>
    private static IRField? StoredField(IRStatement statement, out IRExpression? value)
    {
        value = null;
        if (statement is not IRExpressionStatement { Expression: IRAssignment { Target: IRFieldAccess { Instance: IRThis } access } assignment }) return null;
        value = assignment.Value;
        return access.Field;
    }

    /// <summary>
    /// True for a constructor of a struct that writes the whole value in one step: every
    /// statement stores a plain operand into a field, and every field is stored. It may run on
    /// an object other code can see (rule 1 above).
    /// </summary>
    private bool IsAtomicConstructor(IRMethod constructor)
    {
        if (_atomicConstructors.TryGetValue(constructor, out bool known)) return known;
        bool atomic = false;
        IRType type = constructor.DeclaringType;
        if (type.Kind == IRTypeKind.Struct && HasBody(constructor))
        {
            var stored = new HashSet<IRField>();
            atomic = true;
            foreach (IRStatement statement in constructor.Body!.Statements)
            {
                if (statement is IREmptyStatement) continue;
                IRField? field = StoredField(statement, out IRExpression? value);
                if (field == null || !IsPlainOperand(value!, constructor))
                {
                    atomic = false;
                    break;
                }
                stored.Add(field);
            }
            atomic = atomic && type.Fields.All(stored.Contains);
        }
        _atomicConstructors.Add(constructor, atomic);
        return atomic;
    }

    /// <summary>
    /// True for a constructor of a struct that has to set the value to zero first: it may run on
    /// an object that held another value, and C# sets the fields a constructor leaves out to
    /// zero, and those it reads before it stores them. It need not when every field is stored
    /// before anything uses the object or leaves the constructor, when it begins with
    /// "this(...)", which does what is needed, or when it begins by assigning the whole value.
    /// </summary>
    private bool ZeroesFirst(IRMethod constructor)
    {
        if (_zeroingConstructors.TryGetValue(constructor, out bool known)) return known;
        IRType type = constructor.DeclaringType;
        bool zeroes = false;
        if (type.Kind == IRTypeKind.Struct && HasBody(constructor))
        {
            static bool UsesThis(IRExpression value) => IRWalk.DescendantsAndSelf(value).Any(expression => expression is IRThis);

            var stored = new HashSet<IRField>();
            bool complete = type.Fields.Count == 0;
            foreach (IRStatement statement in constructor.Body!.Statements)
            {
                if (complete) break;
                if (statement is IREmptyStatement) continue;
                if (stored.Count == 0 && statement is IRExpressionStatement { Expression: IRCall { Method.Kind: IRMethodKind.Constructor, Instance: IRThis } chained }
                    && ReferenceEquals(chained.Method.DeclaringType, type))
                {
                    complete = true;
                    break;
                }
                if (statement is IRExpressionStatement { Expression: IRAssignment { Target: IRThis } whole })
                {
                    complete = !UsesThis(whole.Value);
                    break;
                }
                IRField? field = StoredField(statement, out IRExpression? value);
                if (field != null)
                {
                    if (UsesThis(value!)) break;
                    stored.Add(field);
                    complete = type.Fields.All(stored.Contains);
                    continue;
                }

                // Any other statement must not use the object, and must not end the constructor.
                if (IRWalk.AllExpressions(statement).Any(expression => expression is IRThis)) break;
                if (IRWalk.StatementsAndSelf(statement).Any(nested => nested is IRReturn)) break;
            }
            zeroes = !complete;
        }
        _zeroingConstructors.Add(constructor, zeroes);
        return zeroes;
    }

    // ---------------------------------------------------------------------------------------------
    // Objects that are made once
    // ---------------------------------------------------------------------------------------------

    private string Zero(IRType type)
    {
        _zeroed.Add(type);
        foreach (IRField field in type.Fields)
        {
            if (field.Type.Kind == IRTypeKind.Struct && !_zeroed.Contains(field.Type)) Zero(field.Type);
        }
        return _names.Type(type) + "$zero";
    }

    /// <summary>True for the text of a new, zeroed value: "new S()".</summary>
    private static bool IsNewValue(string text)
    {
        return text.StartsWith("new ", StringComparison.Ordinal) && text.EndsWith("()", StringComparison.Ordinal) && IsIdentifier(text.Substring(4, text.Length - 6));
    }

    /// <summary>
    /// True when the text of a destination gives the same object whenever it is evaluated, so it
    /// may be written after what C# evaluates after it: a name, or a new value.
    /// </summary>
    private static bool IsMovable(string destination) => IsIdentifier(destination) || IsNewValue(destination);

    /// <summary>A destination that is evaluated now, before what follows: a temporary holds the object when the text is not movable.</summary>
    private string Early(string destination, List<string> pre)
    {
        if (IsMovable(destination)) return destination;
        string temporary = NewTemporary();
        pre.Add($"{temporary} = {destination}");
        return temporary;
    }

    /// <summary>The value of a struct type set to zero in <paramref name="destination"/>.</summary>
    private string ZeroInto(IRType type, string destination)
    {
        return IsNewValue(destination) ? destination : $"{Zero(type)}({destination})";
    }

    /// <summary>A copy of the value in the object <paramref name="value"/> in <paramref name="destination"/>.</summary>
    private string CopyInto(IRType type, string destination, string value)
    {
        if (IsNewValue(destination)) return $"{_names.Clone(type)}({value})";
        return $"{_names.Copy(type)}({destination}, {value})";
    }

    /// <summary>
    /// The object a struct value is in for the moment (2 above): one that is made once, or a new
    /// one when a call back runs while it holds the value (3 above).
    /// </summary>
    private string Temporary(IRExpression site)
    {
        IRType type = site.Type;
        if (_fn.FreshSites.Contains(site)) return $"new {_names.Type(type)}()";

        if (!_fn.Scratch.TryGetValue(type, out List<string>? pool)) _fn.Scratch.Add(type, pool = new List<string>());
        _fn.ScratchUsed.TryGetValue(type, out int used);
        if (used == pool.Count)
        {
            string name = _names.Method(_fn.Method) + "$$" + (++_fn.ScratchCount).ToString(CultureInfo.InvariantCulture);
            _storage.Line($"var {name} = new {_names.Type(type)}();");
            pool.Add(name);
        }
        _fn.ScratchUsed[type] = used + 1;
        return pool[used];
    }


    /// <summary>
    /// The value of a struct type in the object <paramref name="destination"/>; the result is
    /// that object. The text of the destination is evaluated once, before the value.
    /// <paramref name="exclusive"/>: nothing else can see the object until the value is complete,
    /// and nothing sees it when that fails, so it may be written piece by piece. Otherwise it
    /// is written in one step, after everything else (rule 1 above).
    /// </summary>
    private string StructInto(IRExpression expression, string destination, bool exclusive)
    {
        IRType type = expression.Type;
        switch (expression)
        {
            case IRSequence literal when FieldValues(literal) is { } values:
                {
                    // A value that is made field by field (a tuple literal): the values are evaluated, and then stored in one step.
                    var pre = new List<string>();
                    if (IsNewValue(destination))
                    {
                        string made = NewTemporary();
                        pre.Add($"{made} = {destination}");
                        destination = made;
                    }
                    else
                    {
                        destination = Early(destination, pre);
                    }

                    // A value is written where it is stored when no other can change it and it cannot fail: all of them are made of variables and constants.
                    bool inPlace = values.All(value => IsSimpleValue(value.Value));
                    var stores = new List<string>();
                    foreach ((IRField field, IRExpression value) in values)
                    {
                        if (IsWide(field.Type))
                        {
                            Pair pair = ToWide(value, field.Type, pre);
                            if (!inPlace) pair = Hold(pair, pre);
                            stores.Add($"{destination}.{_names.Field(field)} = {Unwrap(pair.Lo)}");
                            stores.Add($"{destination}.{High(_names.Field(field))} = {Unwrap(pair.Hi)}");
                            continue;
                        }
                        string text = Unwrap(Val(value));
                        if (!inPlace && value is not IRLiteral)
                        {
                            string held = NewTemporary();
                            pre.Add($"{held} = {text}");
                            text = held;
                        }
                        stores.Add($"{destination}.{_names.Field(field)} = {text}");
                    }
                    pre.AddRange(stores);
                    return Comma(pre, destination);
                }

            case IRSequence sequence:
                {
                    var pre = new List<string>();
                    if (sequence.Effects.Count > 0) destination = Early(destination, pre);
                    foreach (IRExpression effect in sequence.Effects) AddEffect(effect, pre);
                    return Comma(pre, StructInto(sequence.Value, destination, exclusive));
                }

            case IRConditional conditional:
                {
                    var pre = new List<string>();
                    destination = Early(destination, pre);
                    string condition = Val(conditional.Condition);
                    string whenTrue = Unwrap(StructInto(conditional.WhenTrue, destination, exclusive));
                    string whenFalse = Unwrap(StructInto(conditional.WhenFalse, destination, exclusive));
                    return Comma(pre, $"({condition} ? {whenTrue} : {whenFalse})");
                }

            case IRCall call when ReturnsStruct(call.Method):
                return Call(call, destination);

            case IRNewObject { Constructor: { IsNativeFactory: false } constructor } creation when type.Kind == IRTypeKind.Struct:
                if (exclusive || IsAtomicConstructor(constructor)) return CallText(constructor, null, destination, creation.Arguments, false);
                return CopyInto(type, destination, CallText(constructor, null, Temporary(creation), creation.Arguments, false));

            case IRNewObject { Constructor: null }:
            case IRDefault:
            case IRLiteral { Value: null }:
                return ZeroInto(type, destination);

            default:
                {
                    string value = Unwrap(Val(expression));
                    return value == destination ? value : CopyInto(type, destination, value);
                }
        }
    }

    /// <summary>A number or a reference made of constants and the variables of the function: evaluating it changes nothing, and cannot fail.</summary>
    private static bool IsSimpleValue(IRExpression expression)
    {
        switch (expression)
        {
            case IRLiteral:
            case IRLocalReference:
            case IRParameterReference { Parameter.IsByReference: false }:
                return expression.Type.Kind != IRTypeKind.Struct;
            case IRUnary unary:
                return IsSimpleValue(unary.Operand);
            case IRBinary binary:
                return binary.Operator is not (IRBinaryOperator.Divide or IRBinaryOperator.Remainder) && IsSimpleValue(binary.Left) && IsSimpleValue(binary.Right);
            case IRCast { Kind: IRCastKind.Numeric or IRCastKind.Upcast } cast:
                return IsSimpleValue(cast.Operand);
            case IRConditional conditional:
                return IsSimpleValue(conditional.Condition) && IsSimpleValue(conditional.WhenTrue) && IsSimpleValue(conditional.WhenFalse);
            default:
                return false;
        }
    }

    /// <summary>
    /// The fields and their values when the expression makes a value field by field, in a local
    /// nothing else uses, and no field is a struct: what a tuple literal is lowered to. Such a
    /// value can be written straight into the object it goes into. Null for anything else.
    /// </summary>
    private List<(IRField Field, IRExpression Value)>? FieldValues(IRSequence sequence)
    {
        if (sequence.Value is not IRLocalReference { Local: { IsTemporary: true } local }) return null;
        IRType type = local.Type;
        if (type.Kind != IRTypeKind.Struct || sequence.Effects.Count != type.Fields.Count || type.Fields.Count == 0) return null;

        var values = new List<(IRField Field, IRExpression Value)>();
        foreach (IRExpression effect in sequence.Effects)
        {
            if (effect is not IRAssignment { Target: IRFieldAccess { Instance: IRLocalReference instance } access } assignment) return null;
            if (!ReferenceEquals(instance.Local, local) || access.Field.Type.Kind == IRTypeKind.Struct) return null;
            if (values.Any(value => ReferenceEquals(value.Field, access.Field)) || Refers(assignment.Value, local)) return null;
            values.Add((access.Field, assignment.Value));
        }
        if (!type.Fields.All(field => values.Any(value => ReferenceEquals(value.Field, field)))) return null;

        // Nothing else reads the local: it is referred to once for every field, and once for the value.
        if (_fn.Uses == null)
        {
            _fn.Uses = new Dictionary<IRLocal, int>();
            foreach (IRExpression expression in IRWalk.AllExpressions(_fn.Method.Body))
            {
                if (expression is not IRLocalReference reference) continue;
                _fn.Uses.TryGetValue(reference.Local, out int count);
                _fn.Uses[reference.Local] = count + 1;
            }
        }
        return _fn.Uses.TryGetValue(local, out int uses) && uses == values.Count + 1 ? values : null;
    }

    /// <summary>True when an assignment to this local of a struct type may write its object piece by piece (see <see cref="StructInto"/>).</summary>
    private bool IsExclusive(IRExpression target, IRExpression value)
    {
        if (target is not IRLocalReference reference || _fn.Method.HasTry || _fn.Method.HasUsing) return false;
        foreach (IRExpression expression in IRWalk.DescendantsAndSelf(value))
        {
            if (expression is IRLocalReference other && ReferenceEquals(other.Local, reference.Local)) return false;
        }
        return true;
    }

    // ---------------------------------------------------------------------------------------------
    // What a function can keep in objects that are made once
    // ---------------------------------------------------------------------------------------------

    private static void Order(IRExpression expression, List<IRExpression> order)
    {
        foreach (IRExpression child in IRWalk.Children(expression)) Order(child, order);
        order.Add(expression);
    }

    /// <summary>
    /// Finds the temporaries of the function that must be new objects: those written before a
    /// call back in the same statement. The operands of an expression are evaluated before it, so
    /// "before" is the order in which the expressions complete.
    /// </summary>
    private void FindFreshSites(IRMethod method)
    {
        if (!_fn.Reentrant) return;
        var order = new List<IRExpression>();
        foreach (IRExpression top in IRWalk.TopLevelExpressions(method.Body))
        {
            order.Clear();
            Order(top, order);
            int last = -1;
            for (int i = order.Count - 1; i >= 0; i--)
            {
                if (!CallsBack(order[i])) continue;
                last = i;
                break;
            }
            for (int i = 0; i < last; i++) _fn.FreshSites.Add(order[i]);
        }
    }

    private static bool Refers(IRExpression expression, IRLocal local)
    {
        foreach (IRExpression each in IRWalk.DescendantsAndSelf(expression))
        {
            if (each is IRLocalReference reference && ReferenceEquals(reference.Local, local)) return true;
        }
        return false;
    }

    private static bool Refers(IRStatement? statement, IRLocal local)
    {
        foreach (IRStatement each in IRWalk.StatementsAndSelf(statement))
        {
            if (each is IRLocalDeclaration declaration && ReferenceEquals(declaration.Local, local)) return true;
        }
        foreach (IRExpression expression in IRWalk.AllExpressions(statement))
        {
            if (expression is IRLocalReference reference && ReferenceEquals(reference.Local, local)) return true;
        }
        return false;
    }

    /// <summary>
    /// The one list of statements inside a statement that has every use of the local, or null
    /// when the statement itself uses it or more than one of its parts does.
    /// </summary>
    private static IReadOnlyList<IRStatement>? Inner(IRStatement statement, IRLocal local)
    {
        var parts = new List<IRStatement?>();
        switch (statement)
        {
            case IRBlock block:
                return block.Statements;
            case IRIf conditional:
                if (Refers(conditional.Condition, local)) return null;
                parts.Add(conditional.WhenTrue);
                parts.Add(conditional.WhenFalse);
                break;
            case IRWhile loop:
                if (Refers(loop.Condition, local)) return null;
                parts.Add(loop.Body);
                break;
            case IRDoWhile loop:
                if (Refers(loop.Condition, local)) return null;
                parts.Add(loop.Body);
                break;
            case IRFor loop:
                if (loop.Initializers.Any(initializer => Refers(initializer, local))) return null;
                if (loop.Condition != null && Refers(loop.Condition, local)) return null;
                if (loop.Increments.Any(increment => Refers(increment, local))) return null;
                parts.Add(loop.Body);
                break;
            case IRSwitch switchStatement:
                {
                    if (Refers(switchStatement.Value, local)) return null;
                    IRSwitchSection? only = null;
                    foreach (IRSwitchSection section in switchStatement.Sections)
                    {
                        if (!section.Body.Any(child => Refers(child, local))) continue;
                        if (only != null) return null;
                        only = section;
                    }
                    return only?.Body;
                }
            case IRTry tryStatement:
                parts.Add(tryStatement.Body);
                foreach (IRCatch handler in tryStatement.Catches) parts.Add(handler.Body);
                parts.Add(tryStatement.Finally);
                break;
            case IRUsing usingStatement:
                if (Refers(usingStatement.Resource, local) || Refers(usingStatement.Dispose, local)) return null;
                parts.Add(usingStatement.Body);
                break;
            case IRLock lockStatement:
                if (Refers(lockStatement.Resource, local)) return null;
                parts.Add(lockStatement.Body);
                break;
            default:
                return null;
        }

        IRStatement? found = null;
        foreach (IRStatement? part in parts)
        {
            if (part == null || !Refers(part, local)) continue;
            if (found != null) return null;
            found = part;
        }
        return found == null ? null : found is IRBlock inner ? inner.Statements : new[] { found };
    }

    /// <summary>The statements from the first use of a local to its last, in the innermost list of statements that has them all.</summary>
    private static List<IRStatement> Span(IReadOnlyList<IRStatement> list, IRLocal local)
    {
        for (;;)
        {
            int first = -1;
            int last = -1;
            for (int i = 0; i < list.Count; i++)
            {
                if (!Refers(list[i], local)) continue;
                if (first < 0) first = i;
                last = i;
            }
            if (first < 0) return new List<IRStatement>();
            if (first == last && Inner(list[first], local) is { } inner)
            {
                list = inner;
                continue;
            }
            var span = new List<IRStatement>();
            for (int i = first; i <= last; i++) span.Add(list[i]);
            return span;
        }
    }

    /// <summary>
    /// Finds the locals of struct types whose object is made once (2 and 3 above). In a function
    /// that cannot run twice at once that is every one of them.
    /// </summary>
    private void FindStaticLocals(IRMethod method)
    {
        var used = new List<IRLocal>();
        var seen = new HashSet<IRLocal>();
        foreach (IRExpression expression in IRWalk.AllExpressions(method.Body))
        {
            if (expression is IRLocalReference { Local.Type.Kind: IRTypeKind.Struct } reference && seen.Add(reference.Local)) used.Add(reference.Local);
        }

        foreach (IRLocal local in used)
        {
            if (!_fn.Reentrant)
            {
                _fn.StaticLocals.Add(local);
                continue;
            }

            // A jump backward repeats statements no loop is written for: where a value of the local is still needed is not known.
            if (_fn.HasGoto) continue;

            // A call back that fails leaves the local as the runs inside it left it, and a catch or finally block could read that.
            bool mayFail = method.HasTry || method.HasUsing;

            List<IRStatement> span = Span(method.Body!.Statements, local);
            var producers = new HashSet<IRExpression>();
            foreach (IRStatement statement in span)
            {
                foreach (IRStatement nested in IRWalk.StatementsAndSelf(statement))
                {
                    if (nested is IRLocalDeclaration { Initializer: IRCall initializer } declaration && ReferenceEquals(declaration.Local, local)) producers.Add(initializer);
                }
                foreach (IRExpression expression in IRWalk.AllExpressions(statement))
                {
                    if (expression is IRAssignment { Target: IRLocalReference target, Value: IRCall value } && ReferenceEquals(target.Local, local)) producers.Add(value);
                }
            }

            bool safe = true;
            foreach (IRStatement statement in span)
            {
                foreach (IRExpression expression in IRWalk.AllExpressions(statement))
                {
                    if (!CallsBack(expression)) continue;
                    if (!mayFail && expression is IRCall call && producers.Contains(call) && ReturnsStruct(call.Method) && !Refers(call, local)) continue;
                    safe = false;
                    break;
                }
                if (!safe) break;
            }
            if (safe) _fn.StaticLocals.Add(local);
        }
    }
}

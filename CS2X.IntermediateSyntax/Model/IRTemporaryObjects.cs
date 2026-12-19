namespace CS2X.IntermediateSyntax;

/// <summary>
/// The objects an expression makes and gives to no one, for a program that frees its objects
/// itself: <c>Take(a + b)</c>, <c>a + b + c</c>, <c>Print(value.ToString())</c>,
/// <c>new Reader().Read()</c>. In C# nothing names such an object, so only the compiler can free
/// it.
///
/// This is no lowering with two forms that mean the same (<see cref="IRLowering"/>): like
/// <see cref="IRWithoutCatch"/> it is a form an emitter takes by name, for the whole program,
/// where the core library frees objects by hand. Such a core library has the runtime hook
/// <see cref="FreeHook"/> (<c>CS2X.RuntimeHooks.FreeTemporary(object)</c>), which frees one
/// object and does nothing for null and for what is no allocated object. A program whose core
/// library has no such hook has a collector, and <see cref="Free"/> changes nothing in it.
/// IntermediateSyntax knows no target here either: it reads two attributes of the core library
/// and the hook.
///
/// What makes a new object: <c>new</c> of a class or an array, a delegate that is made, and a
/// call of a method marked <c>[CS2X.ReturnsNew]</c> (an override of a marked method is marked;
/// <c>+</c> of strings is a call of <c>String.Concat</c>, and the text of a value that is joined
/// to a string a call of <c>ToString()</c>).
///
/// Who owns it is decided by where it stands. The program owns it where it is the value a
/// local is declared with, the value of an assignment (also to a property or an indexer with
/// accessors), what is returned and what is thrown, and
/// where it is the argument of a parameter marked <c>[CS2X.Keeps]</c>, which says that the
/// method keeps the object or frees it. A cast, a branch of <c>?:</c> and the value of a
/// sequence pass it on to where they stand, and an element of an array initializer has the
/// owner of its array. Everywhere else nothing owns it: as a receiver, as an operand, as the
/// argument of any other parameter, as an expression whose value is not used. Such an object is
/// lent for the expression: it is held in a local of its own, and freed when the full expression
/// it stands in (the expression of a statement, a condition, an initializer) has been evaluated,
/// after the value of that expression was taken.
///
/// A local the loader made inside an expression (a held receiver, the arguments of a call
/// written in another order) is no owner: an object stored in one is freed as well, unless the
/// local is then read where the program owns the value.
///
/// A local of a temporary that is not always made (in a branch of <c>?:</c>, on the right of
/// <c>&amp;&amp;</c>) is set to null first, and the hook does nothing for null. What is not covered:
/// an exception that is thrown in the middle of an expression and caught leaves the temporaries
/// that were made before it. The one runtime that takes this form has no catch for that reason:
/// there a throw ends the program.
/// </summary>
public static class IRTemporaryObjects
{
    /// <summary>The runtime hook that frees one object: <c>CS2X.RuntimeHooks.FreeTemporary(object)</c>.</summary>
    public const string FreeHook = "FreeTemporary";

    /// <summary>The attribute of a method that returns an object its caller owns.</summary>
    public const string ReturnsNewAttribute = "CS2X.ReturnsNew";

    /// <summary>The attribute of a parameter whose method keeps the object it is given, or frees it.</summary>
    public const string KeepsAttribute = "CS2X.Keeps";

    /// <summary>True when the core library of the program frees objects by hand, so that <see cref="Free"/> has work to do.</summary>
    public static bool AreFreedByHand(IRProgram program) => program.RuntimeHooks.ContainsKey(FreeHook);

    /// <summary>True when the method, or a method it overrides, is marked <c>[CS2X.ReturnsNew]</c>.</summary>
    public static bool ReturnsNew(IRMethod method)
    {
        return IRAttribute.Find(method.Attributes, ReturnsNewAttribute) != null || IRAttribute.Find(method.OverriddenAttributes, ReturnsNewAttribute) != null;
    }

    /// <summary>True when the expression makes a new object each time it is evaluated.</summary>
    public static bool MakesObject(IRExpression expression)
    {
        switch (expression)
        {
            case IRNewObject creation:
                return creation.Type.IsReferenceType;
            case IRNewArray:
            case IRDelegateCreation:
                return true;
            case IRCall call:
                return call.Type.IsReferenceType && (call.Method.IsNativeFactory || ReturnsNew(call.Method));
            default:
                return false;
        }
    }

    /// <summary>
    /// Makes every object of the program that nothing owns a temporary that is freed after the
    /// full expression it stands in, and returns how many there were. An emitter calls it once,
    /// after it chose its forms of the lowerings and before it reads the method bodies. It does
    /// nothing in a program whose core library has no <see cref="FreeHook"/>.
    /// </summary>
    public static int Free(IRProgram program)
    {
        if (!program.RuntimeHooks.TryGetValue(FreeHook, out IRMethod? hook) || hook.Parameters.Count != 1) return 0;
        int count = 0;
        foreach (IRMethod method in program.AllMethods)
        {
            if (method.Body == null || ReferenceEquals(method, hook)) continue;
            var pass = new Pass(method, hook);
            pass.Statement(method.Body);
            count += pass.Count;
        }
        return count;
    }

    private enum OwnerKind
    {
        /// <summary>Nothing owns the value: a new object here is a temporary.</summary>
        None,

        /// <summary>The program owns the value.</summary>
        Program,

        /// <summary>The value is stored in a local the loader made inside the expression.</summary>
        Held
    }

    private readonly struct Owner
    {
        public Owner(OwnerKind kind, IRLocal? local = null)
        {
            Kind = kind;
            Local = local;
        }

        public OwnerKind Kind { get; }
        public IRLocal? Local { get; }

        public static readonly Owner None = new(OwnerKind.None);
        public static readonly Owner Program = new(OwnerKind.Program);
    }

    private sealed class Temporary
    {
        public Temporary(IRExpression node, bool isConditional)
        {
            Node = node;
            IsConditional = isConditional;
        }

        public IRExpression Node { get; }
        public bool IsConditional { get; }
        public bool IsKept { get; set; }
        public IRLocal? Local { get; set; }
    }

    private sealed class Pass
    {
        private readonly IRMethod _method;
        private readonly IRMethod _hook;
        private int _names;

        // The state of one full expression.
        private readonly List<Temporary> _temporaries = new();
        private readonly Dictionary<IRLocal, List<Temporary>> _held = new();
        private readonly Dictionary<IRExpression, Temporary> _byNode = new(ReferenceEqualityComparer.Instance);

        public Pass(IRMethod method, IRMethod hook)
        {
            _method = method;
            _hook = hook;
        }

        public int Count { get; private set; }

        // ---- Statements: every full expression, with who owns its value ----------------------

        public void Statement(IRStatement? statement)
        {
            switch (statement)
            {
                case IRBlock block:
                    foreach (IRStatement child in block.Statements) Statement(child);
                    break;
                case IRJumpBlock block:
                    foreach (IRStatement child in block.Statements) Statement(child);
                    break;
                case IRJumpStates states:
                    foreach (IRBlock part in states.Parts) Statement(part);
                    break;
                case IRExpressionStatement expressionStatement:
                    expressionStatement.Expression = Full(expressionStatement.Expression, Owner.None, valueIsUsed: false);
                    break;
                case IRLocalDeclaration declaration:
                    // A ref local names storage, which has no value to hold.
                    if (declaration.Initializer != null && !declaration.Local.IsByReference)
                    {
                        declaration.Initializer = Full(declaration.Initializer, Owner.Program, valueIsUsed: true);
                    }
                    break;
                case IRIf conditional:
                    conditional.Condition = Full(conditional.Condition, Owner.None, valueIsUsed: true);
                    Statement(conditional.WhenTrue);
                    Statement(conditional.WhenFalse);
                    break;
                case IRWhile loop:
                    loop.Condition = Full(loop.Condition, Owner.None, valueIsUsed: true);
                    Statement(loop.Body);
                    break;
                case IRDoWhile loop:
                    Statement(loop.Body);
                    loop.Condition = Full(loop.Condition, Owner.None, valueIsUsed: true);
                    break;
                case IRFor loop:
                    foreach (IRStatement initializer in loop.Initializers) Statement(initializer);
                    if (loop.Condition != null) loop.Condition = Full(loop.Condition, Owner.None, valueIsUsed: true);
                    for (int i = 0; i < loop.Increments.Count; i++) loop.Increments[i] = Full(loop.Increments[i], Owner.None, valueIsUsed: false);
                    Statement(loop.Body);
                    break;
                case IRSwitch switchStatement:
                    switchStatement.Value = Full(switchStatement.Value, Owner.Program, valueIsUsed: true);
                    foreach (IRSwitchSection section in switchStatement.Sections)
                    {
                        foreach (IRStatement child in section.Body) Statement(child);
                    }
                    break;
                case IRReturn returned:
                    if (returned.Value != null) returned.Value = Full(returned.Value, Owner.Program, valueIsUsed: true);
                    break;
                case IRThrow thrown:
                    if (thrown.Value != null) thrown.Value = Full(thrown.Value, Owner.Program, valueIsUsed: true);
                    break;
                case IRTry tryStatement:
                    Statement(tryStatement.Body);
                    foreach (IRCatch handler in tryStatement.Catches) Statement(handler.Body);
                    Statement(tryStatement.Finally);
                    break;
                case IRUsing usingStatement:
                    // The resource is storage that holds the object already.
                    Statement(usingStatement.Body);
                    Statement(usingStatement.Dispose);
                    break;
                case IRLock lockStatement:
                    Statement(lockStatement.Body);
                    break;
            }
        }

        /// <summary>One full expression: finds its temporaries, holds each in a local and frees them after it.</summary>
        private IRExpression Full(IRExpression expression, Owner owner, bool valueIsUsed)
        {
            _temporaries.Clear();
            _held.Clear();
            _byNode.Clear();
            Visit(expression, owner, isConditional: false, isStatement: true);

            var freed = _temporaries.Where(temporary => !temporary.IsKept).ToList();
            if (freed.Count == 0) return expression;

            _byNode.Clear();
            foreach (Temporary temporary in freed)
            {
                temporary.Local = NewLocal("lent", temporary.Node.Type);
                _byNode.Add(temporary.Node, temporary);
            }
            Count += freed.Count;

            var effects = new List<IRExpression>();
            foreach (Temporary temporary in freed)
            {
                if (temporary.IsConditional) effects.Add(new IRAssignment(new IRLocalReference(temporary.Local!), new IRLiteral(temporary.Local!.Type, null)));
            }

            IRExpression held = Rewrite(expression);
            var frees = new List<IRExpression>();
            for (int i = freed.Count - 1; i >= 0; i--) frees.Add(FreeCall(freed[i].Local!));

            if (valueIsUsed && !expression.Type.IsVoid)
            {
                IRLocal result = NewLocal("value", expression.Type);
                effects.Add(new IRAssignment(new IRLocalReference(result), held));
                effects.AddRange(frees);
                return new IRSequence(effects, new IRLocalReference(result));
            }

            effects.Add(held);
            effects.AddRange(frees.Take(frees.Count - 1));
            return new IRSequence(effects, frees[frees.Count - 1]);
        }

        private IRLocal NewLocal(string name, IRType type)
        {
            var local = new IRLocal(name + _names++, type, isTemporary: true);
            _method.Locals.Add(local);
            return local;
        }

        private IRExpression FreeCall(IRLocal local)
        {
            IRType parameter = _hook.Parameters[0].Type;
            IRExpression value = new IRLocalReference(local);
            if (!ReferenceEquals(local.Type, parameter)) value = new IRCast(parameter, value, IRCastKind.Upcast);
            return new IRCall(_hook, null, new[] { value }, false);
        }

        // ---- Finding: who owns each new object -----------------------------------------------

        private void Visit(IRExpression? expression, Owner owner, bool isConditional, bool isStatement = false)
        {
            if (expression == null) return;

            if (MakesObject(expression) && owner.Kind != OwnerKind.Program)
            {
                var temporary = new Temporary(expression, isConditional);
                _temporaries.Add(temporary);
                if (owner.Kind == OwnerKind.Held) HeldBy(owner.Local!).Add(temporary);
            }

            switch (expression)
            {
                case IRLocalReference local:
                    if (_held.TryGetValue(local.Local, out List<Temporary>? held))
                    {
                        if (owner.Kind == OwnerKind.Program)
                        {
                            foreach (Temporary temporary in held) temporary.IsKept = true;
                        }
                        else if (owner.Kind == OwnerKind.Held && !ReferenceEquals(owner.Local, local.Local))
                        {
                            HeldBy(owner.Local!).AddRange(held);
                        }
                    }
                    break;

                case IRFieldAccess field:
                    Visit(field.Instance, Owner.None, isConditional);
                    break;
                case IRArrayElement element:
                    Visit(element.Array, Owner.None, isConditional);
                    Visit(element.Index, Owner.None, isConditional);
                    break;
                case IRCall call:
                    Visit(call.Instance, Owner.None, isConditional);
                    Arguments(call.Method, call.Arguments, isConditional);
                    break;
                case IRNewObject creation:
                    if (creation.Constructor != null) Arguments(creation.Constructor, creation.Arguments, isConditional);
                    else foreach (IRExpression argument in creation.Arguments) Visit(argument, Owner.None, isConditional);
                    break;
                case IRNewArray array:
                    Visit(array.Length, Owner.None, isConditional);
                    if (array.Elements != null)
                    {
                        // An element belongs to whoever has the array.
                        foreach (IRExpression element in array.Elements) Visit(element, owner, isConditional);
                    }
                    break;
                case IRUnary unary:
                    Visit(unary.Operand, Owner.None, isConditional);
                    break;
                case IRBinary binary:
                    Visit(binary.Left, Owner.None, isConditional);
                    Visit(binary.Right, Owner.None, isConditional || binary.Operator is IRBinaryOperator.LogicalAnd or IRBinaryOperator.LogicalOr);
                    break;
                case IRAssignment assignment:
                    {
                        Visit(assignment.Target, Owner.None, isConditional);
                        // A local the loader made is no owner inside an expression. As a statement
                        // of its own it holds its value for the statements that follow.
                        bool isHeld = !isStatement && assignment.Target is IRLocalReference { Local.IsTemporary: true };
                        if (!isHeld)
                        {
                            Visit(assignment.Value, Owner.Program, isConditional);
                            break;
                        }
                        IRLocal target = ((IRLocalReference)assignment.Target).Local;
                        Visit(assignment.Value, new Owner(OwnerKind.Held, target), isConditional);
                        // The assignment is a value as well: "x = (held = new A())".
                        if (_held.TryGetValue(target, out List<Temporary>? stored))
                        {
                            if (owner.Kind == OwnerKind.Program)
                            {
                                foreach (Temporary temporary in stored) temporary.IsKept = true;
                            }
                            else if (owner.Kind == OwnerKind.Held && !ReferenceEquals(owner.Local, target))
                            {
                                HeldBy(owner.Local!).AddRange(stored);
                            }
                        }
                        break;
                    }
                case IRCompoundAssignment compound:
                    Visit(compound.Target, Owner.None, isConditional);
                    Visit(compound.Value, Owner.None, isConditional);
                    break;
                case IRIncrement increment:
                    Visit(increment.Target, Owner.None, isConditional);
                    break;
                case IRConditional conditional:
                    Visit(conditional.Condition, Owner.None, isConditional);
                    Visit(conditional.WhenTrue, owner, isConditional: true);
                    Visit(conditional.WhenFalse, owner, isConditional: true);
                    break;
                case IRCast cast:
                    Visit(cast.Operand, owner, isConditional);
                    break;
                case IRIsInstance isInstance:
                    Visit(isInstance.Operand, Owner.None, isConditional);
                    break;
                case IRAsInstance asInstance:
                    Visit(asInstance.Operand, owner, isConditional);
                    break;
                case IRDelegateCreation creation:
                    Visit(creation.Target, Owner.None, isConditional);
                    break;
                case IRSequence sequence:
                    foreach (IRExpression effect in sequence.Effects) Visit(effect, Owner.None, isConditional);
                    Visit(sequence.Value, owner, isConditional);
                    break;
            }
        }

        private void Arguments(IRMethod method, IReadOnlyList<IRExpression> arguments, bool isConditional)
        {
            for (int i = 0; i < arguments.Count; i++)
            {
                // The value a property or an indexer is set to is the value of an assignment.
                bool isSetValue = method.IsAccessor && i == arguments.Count - 1 && method.Name.StartsWith("set_", StringComparison.Ordinal);
                // The attribute on a parameter of an indexer is about what is stored: reading lends its arguments.
                bool isGet = method.IsAccessor && method.Name.StartsWith("get_", StringComparison.Ordinal);
                bool keeps = isSetValue || (!isGet && i < method.Parameters.Count && IRAttribute.Find(method.Parameters[i].Attributes, KeepsAttribute) != null);
                Visit(arguments[i], keeps ? Owner.Program : Owner.None, isConditional);
            }
        }

        private List<Temporary> HeldBy(IRLocal local)
        {
            if (!_held.TryGetValue(local, out List<Temporary>? list))
            {
                list = new List<Temporary>();
                _held.Add(local, list);
            }
            return list;
        }

        // ---- Holding: each temporary in its local ------------------------------------------

        private IRExpression Rewrite(IRExpression expression)
        {
            switch (expression)
            {
                case IRFieldAccess field:
                    if (field.Instance != null) field.Instance = Rewrite(field.Instance);
                    break;
                case IRArrayElement element:
                    element.Array = Rewrite(element.Array);
                    element.Index = Rewrite(element.Index);
                    break;
                case IRCall call:
                    if (call.Instance != null) call.Instance = Rewrite(call.Instance);
                    call.Arguments = Rewrite(call.Arguments);
                    break;
                case IRNewObject creation:
                    creation.Arguments = Rewrite(creation.Arguments);
                    break;
                case IRNewArray array:
                    array.Length = Rewrite(array.Length);
                    if (array.Elements != null) array.Elements = Rewrite(array.Elements);
                    break;
                case IRUnary unary:
                    unary.Operand = Rewrite(unary.Operand);
                    break;
                case IRBinary binary:
                    binary.Left = Rewrite(binary.Left);
                    binary.Right = Rewrite(binary.Right);
                    break;
                case IRAssignment assignment:
                    assignment.Target = Rewrite(assignment.Target);
                    assignment.Value = Rewrite(assignment.Value);
                    break;
                case IRCompoundAssignment compound:
                    compound.Target = Rewrite(compound.Target);
                    compound.Value = Rewrite(compound.Value);
                    break;
                case IRIncrement increment:
                    increment.Target = Rewrite(increment.Target);
                    break;
                case IRConditional conditional:
                    conditional.Condition = Rewrite(conditional.Condition);
                    conditional.WhenTrue = Rewrite(conditional.WhenTrue);
                    conditional.WhenFalse = Rewrite(conditional.WhenFalse);
                    break;
                case IRCast cast:
                    cast.Operand = Rewrite(cast.Operand);
                    break;
                case IRIsInstance isInstance:
                    isInstance.Operand = Rewrite(isInstance.Operand);
                    break;
                case IRAsInstance asInstance:
                    asInstance.Operand = Rewrite(asInstance.Operand);
                    break;
                case IRDelegateCreation creation:
                    if (creation.Target != null) creation.Target = Rewrite(creation.Target);
                    break;
                case IRSequence sequence:
                    sequence.Effects = Rewrite(sequence.Effects);
                    sequence.Value = Rewrite(sequence.Value);
                    break;
            }

            if (_byNode.TryGetValue(expression, out Temporary? temporary))
            {
                return new IRAssignment(new IRLocalReference(temporary.Local!), expression);
            }
            return expression;
        }

        private IReadOnlyList<IRExpression> Rewrite(IReadOnlyList<IRExpression> expressions)
        {
            IRExpression[]? changed = null;
            for (int i = 0; i < expressions.Count; i++)
            {
                IRExpression replaced = Rewrite(expressions[i]);
                if (ReferenceEquals(replaced, expressions[i])) continue;
                changed ??= expressions.ToArray();
                changed[i] = replaced;
            }
            return changed ?? expressions;
        }
    }
}

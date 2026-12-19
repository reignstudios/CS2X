namespace CS2X.IntermediateSyntax;

/// <summary>
/// A place in a method body that IntermediateSyntax has in two forms: a lowering helper.
///
/// C# writes some things in one piece that another language has to take apart to keep the order
/// C# evaluates them in: arguments named out of parameter order (<see cref="IRWrittenOrder"/>),
/// a write through an indexer or a property with accessors that is also read or whose value is
/// used (<see cref="IRAccessorWrite"/>), a value that is tested for null and then used
/// (<see cref="IRNullTest"/>: <c>??</c>, <c>?.</c>, <c>?[]</c>, <c>??=</c>), a deconstruction
/// into targets that are found with something (<see cref="IRDeconstruction"/>), an assignment,
/// a compound assignment or a <c>++</c> to a place another thread can reach whose value is used
/// (<see cref="IRAssignedValue"/>), any other compound assignment, <c>++</c> or <c>--</c>,
/// which a language without the operator writes as a read, an operation and a write
/// (<see cref="IRCompoundWrite"/>).
/// Those are places that are an expression (<see cref="IRExpressionLowering"/>). A place can
/// also be statements: the labels of a list of statements and the jumps to them, which a
/// language without <c>goto</c> writes as blocks and loops it can leave and repeat
/// (<see cref="IRJumps"/>), and a switch, which a language without one writes as a chain of
/// tests (<see cref="IRSwitchChain"/>). A ref local is one as well, a declaration and its uses
/// (<see cref="IRRefLocal"/>). The
/// rule for all of them is the same, and every such
/// form of C# that an emitter cannot write down as it stands gets a helper of this kind here, in
/// IntermediateSyntax, not a fix in one emitter:
///
/// The direct form is the one in the method body, the simple one, which costs nothing. The
/// lowered form is the same thing with its parts taken apart. Both
/// forms always exist, and neither is refused. IntermediateSyntax does not choose between them
/// and knows no target: an emitter does, place by place, with <c>UseLowered</c>, which puts the
/// lowered form where the direct form was for the places the emitter names. A place it does not
/// name stays exactly as it is, with no local added.
///
/// A try, using or lock statement in a build without try and catch (<see cref="IRWithoutCatch"/>)
/// is offered the same way but is no lowering: its two forms do not mean the same, because in
/// such a build nothing that is thrown is caught. No <c>UseLowered</c> here takes it.
/// </summary>
public abstract class IRLowering
{
    internal IRLowering(IRMethod method, IReadOnlyList<IRLocal> locals)
    {
        Method = method;
        Locals = locals;
    }

    /// <summary>The method whose body contains the place.</summary>
    public IRMethod Method { get; }

    /// <summary>
    /// The locals only the lowered form uses. They are not in <see cref="IRMethod.Locals"/> until the
    /// lowered form is used.
    /// </summary>
    public virtual IReadOnlyList<IRLocal> Locals { get; }

    /// <summary>True once the lowered form has taken the place of the direct form in the method body.</summary>
    public bool IsLowered { get; private protected set; }

    /// <summary>
    /// Puts the lowered form in the place of the direct form for every place of the program that
    /// <paramref name="useLowered"/> names, of whatever kind, and returns how many places that
    /// were. An emitter calls it, or the one of a kind (<see cref="IRWrittenOrder.UseLowered(IRProgram, Func{IRWrittenOrder, bool})"/>,
    /// <see cref="IRJumps.UseLowered(IRProgram, Func{IRJumps, bool})"/>), before it reads the method bodies.
    /// Jumps are lowered before switches (<see cref="IRSwitchChain"/>).
    /// </summary>
    public static int UseLowered(IRProgram program, Func<IRLowering, bool> useLowered)
    {
        int count = 0;
        foreach (IRMethod method in program.AllMethods) count += UseLowered(method, useLowered);
        return count;
    }

    /// <summary>The same for the places in the body of one method.</summary>
    public static int UseLowered(IRMethod method, Func<IRLowering, bool> useLowered)
    {
        return IRExpressionLowering.UseLowered(method, useLowered) + IRRefLocal.UseLowered(method, useLowered)
            + IRJumps.UseLowered(method, useLowered) + IRSwitchChain.UseLowered(method, useLowered);
    }
}

/// <summary>
/// A place that is an expression, in two forms (<see cref="IRLowering"/>).
///
/// <see cref="Direct"/> is the form in the method body, the simple one, which costs nothing and
/// which evaluates its parts in an order of its own. <see cref="Lowered"/> is the same thing with
/// its parts taken apart: what has to be evaluated early is stored in compiler-generated locals
/// (<see cref="IRLowering.Locals"/>), in the order C# evaluates it, and the rest uses those
/// locals. <see cref="OrderCanBeObserved"/> tells an emitter whether a program can tell the two
/// forms apart.
/// </summary>
public abstract class IRExpressionLowering : IRLowering
{
    private bool? _canBeObserved;

    internal IRExpressionLowering(IRMethod method, IRExpression direct, IRExpression lowered, IReadOnlyList<IRLocal> locals)
        : base(method, locals)
    {
        Direct = direct;
        Lowered = lowered;
    }

    /// <summary>The form in the method body.</summary>
    public IRExpression Direct { get; }

    /// <summary>
    /// The form that evaluates in the order of C#. It is <see cref="Direct"/> itself when nothing
    /// needs a local (constants, and variables that nothing in the place changes).
    /// </summary>
    public IRExpression Lowered { get; }

    /// <summary>
    /// True when a program can tell the order the direct form evaluates its parts in from the order
    /// of C#: two parts that change places do something to each other
    /// (<see cref="IRAnalysis.OrderMatters"/>). False means the direct form already behaves as C#
    /// does wherever a call evaluates its receiver first and its arguments after it in the order
    /// of its argument list.
    /// </summary>
    public bool OrderCanBeObserved
    {
        get
        {
            _canBeObserved ??= ComputeOrderCanBeObserved();
            return _canBeObserved.Value;
        }
    }

    private protected abstract bool ComputeOrderCanBeObserved();

    /// <summary>
    /// For a node inside the place that is not the place itself and that the lowered form has in
    /// another shape (it carries this lowering in <see cref="IRExpression.Lowering"/>): what stands
    /// there in the lowered form. Null when the place has no such node.
    /// </summary>
    private protected virtual IRExpression? LoweredPart(IRExpression part) => null;

    /// <summary>
    /// Puts the lowered form in the place of the direct form for every place of the method that
    /// is an expression and that <paramref name="useLowered"/> names, and returns how many places
    /// that were.
    /// </summary>
    internal static int UseLowered(IRMethod method, Func<IRExpressionLowering, bool> useLowered)
    {
        if (!method.HasLowerings || method.Body == null) return 0;
        var replacer = new Replacer(method, useLowered);
        replacer.Statement(method.Body);
        return replacer.Count;
    }

    private sealed class Replacer
    {
        private readonly IRMethod _method;
        private readonly Func<IRExpressionLowering, bool> _useLowered;

        public Replacer(IRMethod method, Func<IRExpressionLowering, bool> useLowered)
        {
            _method = method;
            _useLowered = useLowered;
        }

        public int Count { get; private set; }

        private IRExpression Choose(IRExpression expression)
        {
            if (expression.Lowering is not { } lowering) return expression;
            if (!ReferenceEquals(lowering.Direct, expression))
            {
                // A node inside a place, which is reached after the place itself: it follows the
                // form that was chosen there.
                return lowering.IsLowered ? lowering.LoweredPart(expression) ?? expression : expression;
            }
            if (ReferenceEquals(lowering.Lowered, lowering.Direct)) return expression;
            if (!lowering.IsLowered)
            {
                if (!_useLowered(lowering)) return expression;
                lowering.IsLowered = true;
                _method.Locals.AddRange(lowering.Locals);
                Count++;
            }

            // Also for a place that was lowered before: the two forms of the place around it hold
            // the same node, and the one that is reached now may be the other one.
            return lowering.Lowered;
        }

        private IRExpression Expression(IRExpression expression)
        {
            // The outer place first: its lowered form holds the same parts, so the places among
            // them are reached once, in the form that stays.
            expression = Choose(expression);
            switch (expression)
            {
                case IRFieldAccess field:
                    if (field.Instance != null) field.Instance = Expression(field.Instance);
                    break;
                case IRArrayElement element:
                    element.Array = Expression(element.Array);
                    element.Index = Expression(element.Index);
                    break;
                case IRCall call:
                    if (call.Instance != null) call.Instance = Expression(call.Instance);
                    call.Arguments = List(call.Arguments);
                    break;
                case IRNewObject creation:
                    creation.Arguments = List(creation.Arguments);
                    break;
                case IRNewArray array:
                    array.Length = Expression(array.Length);
                    if (array.Elements != null) array.Elements = List(array.Elements);
                    break;
                case IRUnary unary:
                    unary.Operand = Expression(unary.Operand);
                    break;
                case IRBinary binary:
                    binary.Left = Expression(binary.Left);
                    binary.Right = Expression(binary.Right);
                    break;
                case IRAssignment assignment:
                    assignment.Target = Expression(assignment.Target);
                    assignment.Value = Expression(assignment.Value);
                    break;
                case IRCompoundAssignment compound:
                    compound.Target = Expression(compound.Target);
                    compound.Value = Expression(compound.Value);
                    break;
                case IRIncrement increment:
                    increment.Target = Expression(increment.Target);
                    break;
                case IRConditional conditional:
                    conditional.Condition = Expression(conditional.Condition);
                    conditional.WhenTrue = Expression(conditional.WhenTrue);
                    conditional.WhenFalse = Expression(conditional.WhenFalse);
                    break;
                case IRCast cast:
                    cast.Operand = Expression(cast.Operand);
                    break;
                case IRIsInstance isInstance:
                    isInstance.Operand = Expression(isInstance.Operand);
                    break;
                case IRAsInstance asInstance:
                    asInstance.Operand = Expression(asInstance.Operand);
                    break;
                case IRDelegateCreation creation:
                    if (creation.Target != null) creation.Target = Expression(creation.Target);
                    break;
                case IRSequence sequence:
                    sequence.Effects = List(sequence.Effects);
                    sequence.Value = Expression(sequence.Value);
                    break;
            }
            return expression;
        }

        private IReadOnlyList<IRExpression> List(IReadOnlyList<IRExpression> expressions)
        {
            IRExpression[]? changed = null;
            for (int i = 0; i < expressions.Count; i++)
            {
                IRExpression replaced = Expression(expressions[i]);
                if (ReferenceEquals(replaced, expressions[i])) continue;
                changed ??= expressions.ToArray();
                changed[i] = replaced;
            }
            return changed ?? expressions;
        }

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
                    expressionStatement.Expression = Expression(expressionStatement.Expression);
                    break;
                case IRLocalDeclaration declaration:
                    if (declaration.Initializer != null) declaration.Initializer = Expression(declaration.Initializer);
                    break;
                case IRIf conditional:
                    conditional.Condition = Expression(conditional.Condition);
                    Statement(conditional.WhenTrue);
                    Statement(conditional.WhenFalse);
                    break;
                case IRWhile loop:
                    loop.Condition = Expression(loop.Condition);
                    Statement(loop.Body);
                    break;
                case IRDoWhile loop:
                    Statement(loop.Body);
                    loop.Condition = Expression(loop.Condition);
                    break;
                case IRFor loop:
                    foreach (IRStatement initializer in loop.Initializers) Statement(initializer);
                    if (loop.Condition != null) loop.Condition = Expression(loop.Condition);
                    for (int i = 0; i < loop.Increments.Count; i++) loop.Increments[i] = Expression(loop.Increments[i]);
                    Statement(loop.Body);
                    break;
                case IRSwitch switchStatement:
                    switchStatement.Value = Expression(switchStatement.Value);
                    foreach (IRSwitchSection section in switchStatement.Sections)
                    {
                        foreach (IRStatement child in section.Body) Statement(child);
                    }
                    break;
                case IRReturn returned:
                    if (returned.Value != null) returned.Value = Expression(returned.Value);
                    break;
                case IRThrow thrown:
                    if (thrown.Value != null) thrown.Value = Expression(thrown.Value);
                    break;
                case IRTry tryStatement:
                    Statement(tryStatement.Body);
                    foreach (IRCatch handler in tryStatement.Catches) Statement(handler.Body);
                    Statement(tryStatement.Finally);
                    break;
                case IRUsing usingStatement:
                    usingStatement.Resource = Expression(usingStatement.Resource);
                    Statement(usingStatement.Body);
                    Statement(usingStatement.Dispose);
                    break;
                case IRLock lockStatement:
                    lockStatement.Resource = Expression(lockStatement.Resource);
                    Statement(lockStatement.Body);
                    break;
            }
        }
    }
}

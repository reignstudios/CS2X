namespace CS2X.IntermediateSyntax;

/// <summary>One argument of a call whose arguments are not written in parameter order.</summary>
public sealed class IRWrittenArgument
{
    internal IRWrittenArgument(int position, IRExpression value, bool isByReference)
    {
        Position = position;
        Value = value;
        IsByReference = isByReference;
    }

    /// <summary>The index of the argument in the argument list of the call (parameter order).</summary>
    public int Position { get; }

    /// <summary>The argument as the direct form passes it: a value, or a storage location when it is passed by reference.</summary>
    public IRExpression Value { get; }

    public bool IsByReference { get; }

    /// <summary>
    /// What is evaluated where the argument is written: its value, or, for an argument passed by
    /// reference, what its storage location is found with (the array and the index, the object of a
    /// field). A variable passed by reference evaluates nothing.
    /// </summary>
    public IReadOnlyList<IRExpression> Evaluated
    {
        get
        {
            var result = new List<IRExpression>();
            if (IsByReference) AddStorageOperands(Value, result);
            else result.Add(Value);
            return result;
        }
    }

    private static void AddStorageOperands(IRExpression storage, List<IRExpression> result)
    {
        switch (storage)
        {
            case IRLocalReference:
            case IRParameterReference:
            case IRThis:
                break;
            case IRFieldAccess { Instance: null } field:
                if (field.Field.DeclaringType.StaticConstructor != null) result.Add(storage);
                break;
            case IRFieldAccess { Instance: { } instance }:
                if (instance.Type.IsValueType) AddStorageOperands(instance, result);
                else result.Add(instance);
                break;
            case IRArrayElement element:
                result.Add(element.Array);
                result.Add(element.Index);
                break;
            default:
                result.Add(storage);
                break;
        }
    }
}

/// <summary>
/// A call whose arguments are written in another order than the parameters (named arguments),
/// in both forms an emitter can read. C# evaluates the receiver and then the arguments in the
/// order they are written; the call takes them in parameter order.
///
/// <see cref="Direct"/> is the form in the method body, and it is an ordinary node: the receiver
/// and the arguments in parameter order, as for any other call, so whatever evaluates them in
/// that order evaluates them in another order than C#. <see cref="Lowered"/> is the same call
/// with nothing left to the order of its argument list: what the arguments written too early
/// evaluate is stored in locals of its own (<see cref="Locals"/>), in written order, and the call
/// passes those locals in parameter order.
///
/// Every such call has both forms, whatever its arguments do, and neither is refused. The loader
/// does not choose between them: an emitter does, call by call, with
/// <see cref="UseLowered(IRProgram, Func{IRWrittenOrder, bool})"/>, which puts the lowered form in
/// the place of the direct form for the calls the emitter names. A call it does not name stays as
/// it is, with no local added. <see cref="ParameterOrderCanBeObserved"/> tells an emitter that
/// evaluates the direct form in parameter order whether the program can tell the difference.
///
/// The forms of C# that take named arguments all have it: calls of methods (static, instance,
/// virtual, generic, with Type Class parameters, extension methods, local functions), delegate
/// invocations, object creation, constructor initializers (<c>: base(...)</c>, <c>: this(...)</c>)
/// and indexers (read, written, and read and written by a compound assignment or an increment).
/// </summary>
public sealed class IRWrittenOrder
{
    private bool? _canBeObserved;

    internal IRWrittenOrder(
        IRMethod method,
        IRExpression direct,
        IRExpression lowered,
        IReadOnlyList<IRWrittenArgument> arguments,
        IReadOnlyList<IRLocal> locals)
    {
        Method = method;
        Direct = direct;
        Lowered = lowered;
        Arguments = arguments;
        Locals = locals;
    }

    /// <summary>The method whose body contains the call.</summary>
    public IRMethod Method { get; }

    /// <summary>
    /// The form in the method body: an <see cref="IRCall"/> or an <see cref="IRNewObject"/> with its
    /// arguments in parameter order. For a compound assignment or an increment of an indexer it is
    /// the <see cref="IRSequence"/> that holds the receiver and the arguments in temporaries, reads
    /// the indexer and writes it.
    /// </summary>
    public IRExpression Direct { get; }

    /// <summary>
    /// The form that evaluates in written order: an <see cref="IRSequence"/> whose effects store, in
    /// written order, what the arguments written before their turn evaluate (and the receiver before
    /// them, where it is not a variable that stays what it is), and whose value is the call with
    /// those locals in parameter order. The arguments written last that are in parameter order among
    /// themselves stay in the call. It is <see cref="Direct"/> itself when nothing needs a local
    /// (constants, and variables that no argument changes).
    /// </summary>
    public IRExpression Lowered { get; }

    /// <summary>The arguments that are written, in the order they are written. An omitted optional argument is not among them.</summary>
    public IReadOnlyList<IRWrittenArgument> Arguments { get; }

    /// <summary>
    /// The locals only the lowered form uses. They are not in <see cref="IRMethod.Locals"/> until the
    /// lowered form is used.
    /// </summary>
    public IReadOnlyList<IRLocal> Locals { get; }

    /// <summary>True once <see cref="Lowered"/> has taken the place of <see cref="Direct"/> in the method body.</summary>
    public bool IsLowered { get; private set; }

    /// <summary>
    /// True when a program can tell arguments evaluated in parameter order from arguments evaluated
    /// in written order: two arguments that change places do something to each other
    /// (<see cref="IRAnalysis.OrderMatters"/>). False means the direct form already behaves as C#
    /// does wherever the receiver is evaluated first and the arguments after it in parameter order.
    /// </summary>
    public bool ParameterOrderCanBeObserved
    {
        get
        {
            _canBeObserved ??= ComputeCanBeObserved();
            return _canBeObserved.Value;
        }
    }

    private bool ComputeCanBeObserved()
    {
        for (int i = 0; i < Arguments.Count; i++)
        {
            for (int j = i + 1; j < Arguments.Count; j++)
            {
                if (Arguments[i].Position < Arguments[j].Position) continue;
                foreach (IRExpression first in Arguments[i].Evaluated)
                {
                    foreach (IRExpression second in Arguments[j].Evaluated)
                    {
                        if (IRAnalysis.OrderMatters(first, second)) return true;
                    }
                }
            }
        }
        return false;
    }

    /// <summary>
    /// Puts the lowered form in the place of the direct form for every call of the program that
    /// <paramref name="useLowered"/> names, and returns how many calls that were. An emitter calls
    /// it once, before it reads the method bodies.
    /// </summary>
    public static int UseLowered(IRProgram program, Func<IRWrittenOrder, bool> useLowered)
    {
        int count = 0;
        foreach (IRMethod method in program.AllMethods) count += UseLowered(method, useLowered);
        return count;
    }

    /// <summary>The same for the calls in the body of one method.</summary>
    public static int UseLowered(IRMethod method, Func<IRWrittenOrder, bool> useLowered)
    {
        if (method.WrittenOrders.Count == 0 || method.Body == null) return 0;
        var replacer = new Replacer(method, useLowered);
        replacer.Statement(method.Body);
        return replacer.Count;
    }

    private sealed class Replacer
    {
        private readonly IRMethod _method;
        private readonly Func<IRWrittenOrder, bool> _useLowered;

        public Replacer(IRMethod method, Func<IRWrittenOrder, bool> useLowered)
        {
            _method = method;
            _useLowered = useLowered;
        }

        public int Count { get; private set; }

        private IRExpression Choose(IRExpression expression)
        {
            if (expression.WrittenOrder is not { } order || !ReferenceEquals(order.Direct, expression)) return expression;
            if (ReferenceEquals(order.Lowered, order.Direct)) return expression;
            if (!order.IsLowered)
            {
                if (!_useLowered(order)) return expression;
                order.IsLowered = true;
                _method.Locals.AddRange(order.Locals);
                Count++;
            }
            return order.Lowered;
        }

        private IRExpression Expression(IRExpression expression)
        {
            // The outer call first: its lowered form holds the same arguments, so the calls among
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

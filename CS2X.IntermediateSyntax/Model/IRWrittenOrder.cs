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

    /// <summary>What finding a storage location evaluates, in the order it is evaluated.</summary>
    internal static void AddStorageOperands(IRExpression storage, List<IRExpression> result)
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
/// in both forms an emitter can read (<see cref="IRLowering"/>). C# evaluates the receiver and
/// then the arguments in the order they are written; the call takes them in parameter order.
///
/// <see cref="IRLowering.Direct"/> is the form in the method body, and it is an ordinary node:
/// the receiver and the arguments in parameter order, as for any other call, so whatever
/// evaluates them in that order evaluates them in another order than C#.
/// <see cref="IRLowering.Lowered"/> is the same call with nothing left to the order of its
/// argument list: an <see cref="IRSequence"/> whose effects store, in written order, what the
/// arguments written before their turn evaluate (and the receiver before them, where it is not a
/// variable that stays what it is), in locals of its own, and whose value is the call with those
/// locals in parameter order. The arguments written last that are in parameter order among
/// themselves stay in the call.
///
/// Every such call has both forms, whatever its arguments do, and neither is refused. The loader
/// does not choose between them: an emitter does, call by call, with
/// <see cref="UseLowered(IRProgram, Func{IRWrittenOrder, bool})"/>. A call it does not name stays
/// as it is, with no local added. <see cref="ParameterOrderCanBeObserved"/> tells an emitter that
/// evaluates the direct form in parameter order whether the program can tell the difference.
///
/// The forms of C# that take named arguments all have it: calls of methods (static, instance,
/// virtual, generic, with Type Class parameters, extension methods, local functions), delegate
/// invocations, object creation, constructor initializers (<c>: base(...)</c>, <c>: this(...)</c>)
/// and indexers that are read, or written by an assignment that is a statement. An indexer that
/// is read and written by one expression, or written by an assignment whose value is used, is
/// an <see cref="IRAccessorWrite"/>, with named arguments and without.
/// </summary>
public sealed class IRWrittenOrder : IRLowering
{
    internal IRWrittenOrder(
        IRMethod method,
        IRExpression direct,
        IRExpression lowered,
        IReadOnlyList<IRWrittenArgument> arguments,
        IReadOnlyList<IRLocal> locals)
        : base(method, direct, lowered, locals)
    {
        Arguments = arguments;
    }

    /// <summary>The arguments that are written, in the order they are written. An omitted optional argument is not among them.</summary>
    public IReadOnlyList<IRWrittenArgument> Arguments { get; }

    /// <summary>
    /// True when a program can tell arguments evaluated in parameter order from arguments evaluated
    /// in written order: two arguments that change places do something to each other
    /// (<see cref="IRAnalysis.OrderMatters"/>). False means the direct form already behaves as C#
    /// does wherever the receiver is evaluated first and the arguments after it in parameter order.
    /// It is <see cref="IRLowering.OrderCanBeObserved"/> of a call.
    /// </summary>
    public bool ParameterOrderCanBeObserved => OrderCanBeObserved;

    private protected override bool ComputeOrderCanBeObserved() => OutOfOrder(Arguments);

    /// <summary>True when two of the arguments are written in another order than their parameters and a program can tell which is evaluated first.</summary>
    internal static bool OutOfOrder(IReadOnlyList<IRWrittenArgument> arguments)
    {
        for (int i = 0; i < arguments.Count; i++)
        {
            for (int j = i + 1; j < arguments.Count; j++)
            {
                if (arguments[i].Position < arguments[j].Position) continue;
                foreach (IRExpression first in arguments[i].Evaluated)
                {
                    foreach (IRExpression second in arguments[j].Evaluated)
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
        if (method.WrittenOrders.Count == 0) return 0;
        return IRLowering.UseLowered(method, lowering => lowering is IRWrittenOrder order && useLowered(order));
    }
}
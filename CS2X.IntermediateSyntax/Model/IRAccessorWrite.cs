namespace CS2X.IntermediateSyntax;

/// <summary>What a write through accessors does besides writing.</summary>
public enum IRAccessorWriteKind
{
    /// <summary><c>x = box[i] = value</c>: an assignment whose value is used.</summary>
    Assignment,

    /// <summary><c>box[i] += value</c>: the current value is read, combined with the value and written.</summary>
    CompoundAssignment,

    /// <summary><c>box[i]++</c>, <c>--box[i]</c>: the current value is read, stepped and written.</summary>
    Increment,

    /// <summary><c>box[i] ??= value</c>: the current value is read, and only when it is null the value is evaluated and written.</summary>
    CoalesceAssignment
}

/// <summary>
/// A write through accessors that is more than one call: an indexer, or a property with accessor
/// methods, that is read and written by one expression (a compound assignment, <c>++</c>,
/// <c>--</c>, <c>??=</c>) or written by an assignment whose value is used. In both forms an emitter can read
/// (<see cref="IRLowering"/>).
///
/// C# evaluates the parts of such a write once each and in this order: the receiver, the index
/// arguments in the order they are written, the current value (a call of the get accessor, for a
/// compound assignment, an increment or <c>??=</c>), the right-hand value, and then it calls the
/// set accessor. For <c>??=</c> the last two happen only when the current value is null.
/// No target language has that in one piece; it is a read, a computation and a write that share
/// the receiver and the arguments.
///
/// <see cref="IRExpressionLowering.Direct"/> is the form in the method body, the cheap one. It holds in a
/// temporary only what cannot be evaluated twice (a call, an increment), in parameter order, and
/// leaves a variable or a field where it is, to be read by the get call and again by the set call;
/// an assignment whose value is used computes the value first and then makes the set call. So it
/// evaluates in another order than C# when a part changes what a part after it reads.
///
/// <see cref="IRExpressionLowering.Lowered"/> is the statement with its parts separated: an
/// <see cref="IRSequence"/> whose effects store the receiver, then the index arguments in written
/// order, in locals of its own (<see cref="IRLowering.Locals"/>), then read, compute and write
/// with those locals. A part that nothing in the write can change (a constant, a variable that no
/// other part writes, <c>this</c>) needs no local and stays where it is. A receiver that is a
/// struct is not copied: what its storage is found with (the array and the index, the object of
/// the field) is what is stored.
///
/// Every such write has both forms, whatever its parts do. The loader does not choose between
/// them: an emitter does, write by write, with
/// <see cref="UseLowered(IRProgram, Func{IRAccessorWrite, bool})"/>. A write it does not name
/// stays as it is, with no local added. <see cref="IRLowering.OrderCanBeObserved"/> tells an
/// emitter whether a program can tell the direct form from what C# does.
///
/// An assignment that is a statement (<c>box[i] = value;</c>) is not one of these: it is the call
/// of the set accessor and nothing else, an <see cref="IRWrittenOrder"/> when its index arguments
/// are named out of parameter order.
/// </summary>
public sealed class IRAccessorWrite : IRExpressionLowering
{
    /// <summary>One thing the write evaluates, and when the direct form evaluates it.</summary>
    internal sealed class Evaluation
    {
        public Evaluation(IRExpression expression, bool isRead = false)
        {
            Expression = expression;
            IsRead = isRead;
        }

        /// <summary>A part as it is written, or the call of the get accessor in the direct form.</summary>
        public IRExpression Expression { get; }

        /// <summary>True for the call of the get accessor.</summary>
        public bool IsRead { get; }

        /// <summary>The first and the last time the direct form evaluates it, counted from the start of the write.</summary>
        public int First { get; set; } = -1;
        public int Last { get; set; } = -1;

        public void At(int time)
        {
            if (First < 0) First = time;
            Last = time;
        }
    }

    private readonly IReadOnlyList<Evaluation> _evaluations;

    internal IRAccessorWrite(
        IRMethod method,
        IRExpression direct,
        IRExpression lowered,
        IReadOnlyList<IRLocal> locals,
        IRAccessorWriteKind kind,
        bool isResultUsed,
        IRMethod? getter,
        IRMethod setter,
        IRExpression? receiver,
        IReadOnlyList<IRWrittenArgument> arguments,
        IRExpression? value,
        IReadOnlyList<Evaluation> evaluations)
        : base(method, direct, lowered, locals)
    {
        Kind = kind;
        IsResultUsed = isResultUsed;
        Getter = getter;
        Setter = setter;
        Receiver = receiver;
        Arguments = arguments;
        Value = value;
        _evaluations = evaluations;
    }

    public IRAccessorWriteKind Kind { get; }

    /// <summary>True when the value of the expression is used: what was written, or for a postfix increment what was read.</summary>
    public bool IsResultUsed { get; }

    /// <summary>The get accessor that reads the current value. Null for an assignment.</summary>
    public IRMethod? Getter { get; }

    /// <summary>The set accessor.</summary>
    public IRMethod Setter { get; }

    /// <summary>The receiver as it is written. Null for a static property.</summary>
    public IRExpression? Receiver { get; }

    /// <summary>The index arguments that are written, in the order they are written. None for a property.</summary>
    public IReadOnlyList<IRWrittenArgument> Arguments { get; }

    /// <summary>
    /// The right-hand value as it is written: what is assigned, or the operand of a compound
    /// assignment or of <c>??=</c>. Null for an increment.
    /// </summary>
    public IRExpression? Value { get; }

    /// <summary>
    /// The direct form evaluates in the order of C# unless something C# evaluates later is
    /// evaluated before a part is read (for the last time), and the two do something to each other.
    /// </summary>
    private protected override bool ComputeOrderCanBeObserved()
    {
        // _evaluations is in the order of C#.
        for (int i = 0; i < _evaluations.Count; i++)
        {
            Evaluation early = _evaluations[i];
            for (int j = i + 1; j < _evaluations.Count; j++)
            {
                Evaluation late = _evaluations[j];
                if (late.First >= early.Last) continue;
                if (Matters(early, late)) return true;
            }
        }
        return false;
    }

    private bool Matters(Evaluation early, Evaluation late)
    {
        // A part that is read again after the get accessor ran: the accessor reaches it only by
        // changing something, which an accessor that changes nothing does not.
        if ((early.IsRead || late.IsRead) && ReadChangesNothing(early.IsRead ? early : late)) return false;
        return IRAnalysis.OrderMatters(early.Expression, late.Expression);
    }

    private bool ReadChangesNothing(Evaluation read)
    {
        return read.Expression is IRCall { IsVirtual: false } call && ReferenceEquals(call.Method, Getter) && IRAnalysis.ChangesNothing(call.Method);
    }

    /// <summary>
    /// Puts the lowered form in the place of the direct form for every write of the program that
    /// <paramref name="useLowered"/> names, and returns how many writes that were. An emitter calls
    /// it once, before it reads the method bodies.
    /// </summary>
    public static int UseLowered(IRProgram program, Func<IRAccessorWrite, bool> useLowered)
    {
        int count = 0;
        foreach (IRMethod method in program.AllMethods) count += UseLowered(method, useLowered);
        return count;
    }

    /// <summary>The same for the writes in the body of one method.</summary>
    public static int UseLowered(IRMethod method, Func<IRAccessorWrite, bool> useLowered)
    {
        if (method.AccessorWrites.Count == 0) return 0;
        return IRExpressionLowering.UseLowered(method, lowering => lowering is IRAccessorWrite write && useLowered(write));
    }
}

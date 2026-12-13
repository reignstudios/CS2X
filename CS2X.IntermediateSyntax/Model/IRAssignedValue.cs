namespace CS2X.IntermediateSyntax;

/// <summary>What writes the place of an <see cref="IRAssignedValue"/>.</summary>
public enum IRAssignedValueKind
{
    /// <summary><c>place = value</c>, an <see cref="IRAssignment"/>.</summary>
    Assignment,

    /// <summary><c>place += value</c> with a built-in operator, an <see cref="IRCompoundAssignment"/>.</summary>
    CompoundAssignment,

    /// <summary><c>++place</c>, <c>--place</c>, <c>place++</c>, <c>place--</c> with a built-in operator, an <see cref="IRIncrement"/>.</summary>
    Increment
}

/// <summary>
/// A write to a place another thread can reach (a field, an array element, what a by-reference
/// parameter refers to) whose value is used: <c>x = node.Count = v;</c>,
/// <c>a.Next = b.Next = c;</c>, the write of <c>x = node.Next ??= v;</c>, and with a built-in
/// operator <c>x = node.Count += v;</c>, <c>x = ++node.Count;</c>, <c>x = node.Count++;</c>
/// (<see cref="Kind"/>). In both forms an emitter can read (<see cref="IRLowering"/>).
///
/// In C# the value of an assignment, of a compound assignment and of <c>++place</c> is the value
/// that was written, and the value of <c>place++</c> is the value the new one was made from: the
/// place is read once at most, before the write, and never after it. A target language need not
/// say the same: in C the value of an assignment is the value of the place after it, and a
/// compiler may read the place again to get it, or read it once for the value of <c>place++</c>
/// and once more for the value it stores. Another thread can write the place between the two,
/// and then the value is not the one C# gives.
///
/// <see cref="IRExpressionLowering.Direct"/> is the form in the method body, the cheap one: the
/// <see cref="IRAssignment"/>, <see cref="IRCompoundAssignment"/> or <see cref="IRIncrement"/>
/// itself, used as a value. A program with one thread cannot tell it from what C# does
/// (<see cref="IRLowering.OrderCanBeObserved"/> is false).
///
/// <see cref="IRExpressionLowering.Lowered"/> takes the value from where nothing else writes: an
/// <see cref="IRSequence"/> whose value is a local of its own (<see cref="Held"/>).
/// For an assignment it makes the same assignment with the value stored in the local on the way
/// (<c>place = (written0 = value)</c>). The assignment stays in one piece, so its parts are
/// evaluated in the order they are in the direct form. A value that is a constant or a variable
/// of the method needs no local: it is written, and read again where it is.
/// For a compound assignment and for <c>++place</c> the place is read once, in a plain
/// assignment that stores the new value in the local on the way
/// (<c>place = (written0 = (T)(place + value))</c>), and for <c>place++</c> the value that is
/// there is read into the local and the new one is made from the local
/// (<c>read0 = place; place = (T)(read0 + 1)</c>). The place is named twice there, so what it is
/// found with (the object of a field, the array and the index of an element) is evaluated once,
/// ahead of it, into locals of the lowered form where it is not a constant or a variable that
/// nothing in the value writes (<c>part0</c>, <c>part1</c>, ...).
///
/// The lowered form of a compound assignment, <c>++</c> or <c>--</c> has one node that reads
/// the place (<see cref="Read"/>) and one assignment that writes it (<see cref="Write"/>),
/// which is what C# does. An emitter whose target language may read or write a place more often
/// than a program says (C: a compiler may add to the place where it is and read the sum back)
/// writes those two nodes as accesses its compiler has to make once each.
///
/// Every such write has both forms. The loader does not choose between them and knows no
/// target: an emitter does, write by write, with
/// <see cref="UseLowered(IRProgram, Func{IRAssignedValue, bool})"/>. One it does not name stays as
/// it is, with no local added.
///
/// A write that is a statement, and one to a variable of the method, are not among these: they
/// have one form. A compound assignment and <c>++</c> with an operator a type declares, and
/// <c>+=</c> on a string, are an assignment of what the operator gives, and are among these as
/// an assignment.
/// </summary>
public sealed class IRAssignedValue : IRExpressionLowering
{
    internal IRAssignedValue(IRMethod method, IRAssignment direct, IRExpression lowered, IRAssignment write, IRLocal? held)
        : base(method, direct, lowered, held != null ? new[] { held } : Array.Empty<IRLocal>())
    {
        Kind = IRAssignedValueKind.Assignment;
        Assignment = direct;
        Target = direct.Target;
        Write = write;
        Held = held;
    }

    internal IRAssignedValue(
        IRMethod method, IRExpression direct, IRAssignedValueKind kind, IRExpression target, IRExpression lowered,
        IRExpression read, IRAssignment write, IRLocal held, IReadOnlyList<IRLocal> locals)
        : base(method, direct, lowered, locals)
    {
        Kind = kind;
        Target = target;
        Read = read;
        Write = write;
        Held = held;
    }

    /// <summary>What writes the place: the kind of node the direct form is.</summary>
    public IRAssignedValueKind Kind { get; }

    /// <summary>The assignment as it is written, which is the direct form, for <see cref="IRAssignedValueKind.Assignment"/>. Null for the other kinds.</summary>
    public IRAssignment? Assignment { get; }

    /// <summary>The place that is written, as the direct form names it.</summary>
    public IRExpression Target { get; }

    /// <summary>
    /// The one node of the lowered form that reads the place, for a compound assignment,
    /// <c>++</c> and <c>--</c>. Null for an assignment, which does not read it.
    /// </summary>
    public IRExpression? Read { get; }

    /// <summary>The one assignment of the lowered form that writes the place.</summary>
    public IRAssignment Write { get; }

    /// <summary>True for <c>place++</c> and <c>place--</c>, whose value is the one the place had.</summary>
    public bool IsPostfix => Direct is IRIncrement { IsPostfix: true };

    /// <summary>
    /// The local the lowered form takes the value from, or null when the value of an assignment
    /// is a constant or a variable of the method, which the lowered form reads again. It is no
    /// local of the method until the lowered form is used, like the locals that hold what the
    /// place is found with, which are before it in <see cref="IRLowering.Locals"/>.
    /// </summary>
    public IRLocal? Held { get; }

    /// <summary>Never with one thread: nothing is evaluated between the write and the use of its value.</summary>
    private protected override bool ComputeOrderCanBeObserved() => false;

    /// <summary>
    /// Puts the lowered form in the place of the direct form for every such write of the
    /// program that <paramref name="useLowered"/> names, and returns how many that were. An emitter
    /// calls it once, before it reads the method bodies.
    /// </summary>
    public static int UseLowered(IRProgram program, Func<IRAssignedValue, bool> useLowered)
    {
        int count = 0;
        foreach (IRMethod method in program.AllMethods) count += UseLowered(method, useLowered);
        return count;
    }

    /// <summary>The same for the writes in the body of one method.</summary>
    public static int UseLowered(IRMethod method, Func<IRAssignedValue, bool> useLowered)
    {
        if (method.AssignedValues.Count == 0) return 0;
        return IRExpressionLowering.UseLowered(method, lowering => lowering is IRAssignedValue value && useLowered(value));
    }
}

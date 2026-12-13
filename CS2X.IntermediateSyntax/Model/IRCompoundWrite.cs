namespace CS2X.IntermediateSyntax;

/// <summary>
/// A compound assignment, a <c>++</c> or a <c>--</c> with a built-in operator:
/// <c>node.Count += v;</c>, <c>values[i]++;</c>, <c>x = total -= v;</c>, <c>y = i++;</c>. In both
/// forms an emitter can read (<see cref="IRLowering"/>).
///
/// In C# such a write reads the place once, makes the new value in the type of the operation,
/// converts it to the type of the place and writes the place once, and what the place is found
/// with (the object of a field, the array and the index of an element) is evaluated once, before
/// the right-hand value. A target language that has the operator writes exactly that with it
/// (C: <c>place += v</c>). One that has not (Python has no <c>++</c> and no assignment that is
/// a value), or whose operator computes something else (an integer that is kept in another
/// form, a division the language has with the other sign), has to write the read, the
/// operation and the write itself, and then it names the place twice.
///
/// <see cref="IRExpressionLowering.Direct"/> is the form in the method body, the cheap one: the
/// <see cref="IRCompoundAssignment"/> or <see cref="IRIncrement"/> itself.
///
/// <see cref="IRExpressionLowering.Lowered"/> is the same write taken apart. What the place is found with
/// is evaluated once, ahead of it, into locals of the lowered form (<c>place0</c>,
/// <c>place1</c>, ...) where it is not a constant or a variable that nothing in the right-hand
/// value writes. Then the place is read once (<see cref="Read"/>) and written once, by a plain
/// assignment (<see cref="Write"/>): <c>place = (T)(place + v)</c>, whose value is the value of
/// the write, and for a <c>place++</c> whose value is used
/// <c>old0 = place; place = (T)(old0 + 1)</c>, whose value is the local (<see cref="Old"/>).
/// The lowered form is the assignment itself where it needs no local, and an
/// <see cref="IRSequence"/> otherwise.
///
/// Every such write has both forms, also one that is a statement and one to a variable of the
/// method. The loader does not choose between them and knows no target: an emitter does, write
/// by write, with <see cref="UseLowered(IRProgram, Func{IRCompoundWrite, bool})"/>. One it does
/// not name stays as it is, with no local added.
///
/// Not among these: a write to a place another thread can reach whose value is used, which is
/// an <see cref="IRAssignedValue"/> (its lowered form reads and writes the place once as well,
/// and takes the value from a local); a write through an indexer or a property with accessors
/// (<see cref="IRAccessorWrite"/>); and a compound assignment or <c>++</c> with an operator a
/// type declares, and <c>+=</c> on a string, which the loader writes as an assignment of what
/// the operator gives.
/// </summary>
public sealed class IRCompoundWrite : IRExpressionLowering
{
    internal IRCompoundWrite(
        IRMethod method, IRExpression direct, IRExpression target, IRExpression lowered,
        IRExpression read, IRAssignment write, IRLocal? old, bool isValueUsed, IReadOnlyList<IRLocal> locals)
        : base(method, direct, lowered, locals)
    {
        Target = target;
        Read = read;
        Write = write;
        Old = old;
        IsValueUsed = isValueUsed;
    }

    /// <summary>The place that is written, as the direct form names it.</summary>
    public IRExpression Target { get; }

    /// <summary>The one node of the lowered form that reads the place.</summary>
    public IRExpression Read { get; }

    /// <summary>The one assignment of the lowered form that writes the place.</summary>
    public IRAssignment Write { get; }

    /// <summary>
    /// The local the lowered form of a <c>place++</c> or <c>place--</c> whose value is used reads
    /// the place into, and takes the value from. Null for every other write.
    /// </summary>
    public IRLocal? Old { get; }

    /// <summary>False for a write that is a statement, whose value nothing reads.</summary>
    public bool IsValueUsed { get; }

    /// <summary>True for <c>++</c> and <c>--</c>, false for a compound assignment.</summary>
    public bool IsIncrement => Direct is IRIncrement;

    /// <summary>Never: both forms evaluate what the place is found with, the place and the right-hand value in the order of C#.</summary>
    private protected override bool ComputeOrderCanBeObserved() => false;

    /// <summary>
    /// Puts the lowered form in the place of the direct form for every such write of the
    /// program that <paramref name="useLowered"/> names, and returns how many that were. An emitter
    /// calls it once, before it reads the method bodies.
    /// </summary>
    public static int UseLowered(IRProgram program, Func<IRCompoundWrite, bool> useLowered)
    {
        int count = 0;
        foreach (IRMethod method in program.AllMethods) count += UseLowered(method, useLowered);
        return count;
    }

    /// <summary>The same for the writes in the body of one method.</summary>
    public static int UseLowered(IRMethod method, Func<IRCompoundWrite, bool> useLowered)
    {
        if (method.CompoundWrites.Count == 0) return 0;
        return IRExpressionLowering.UseLowered(method, lowering => lowering is IRCompoundWrite write && useLowered(write));
    }
}

namespace CS2X.IntermediateSyntax;

/// <summary>
/// A deconstruction into targets that are found with something: a field of an object, an array
/// element, an indexer, a property with accessors (<c>(a[i], node.Total) = (1, 2);</c>). In both
/// forms an emitter can read (<see cref="IRLowering"/>).
///
/// C# evaluates a deconstruction in three steps. First what the targets are found with, target
/// by target from the left: the object of a field, the array and the index of an element, the
/// receiver and the index arguments (in the order they are written) of an indexer or a property.
/// Then the value: the elements of a tuple written in source from the left, or the one value that
/// is taken apart. Then it writes the targets from the left, a set accessor being called where
/// the target has one. No target language has that in one piece.
///
/// <see cref="IRExpressionLowering.Direct"/> is the form in the method body, the cheap one. It holds in a
/// temporary only what cannot be evaluated twice (a call, an increment), and leaves a variable or
/// a field where it is, to be read when its target is written: after the value was evaluated and
/// after the targets before it were written. So it finds another target than C# when the value,
/// or a write to an earlier target, changes what a later target is found with:
/// <c>(i, a[i]) = (5, 7);</c> writes <c>a[5]</c>.
///
/// <see cref="IRExpressionLowering.Lowered"/> is the deconstruction with those parts separated: an
/// <see cref="IRSequence"/> whose effects first store what the targets are found with in locals
/// of its own (<see cref="IRLowering.Locals"/>), in the order of C#, and then evaluate the value
/// and write the targets with those locals. A part that nothing in the deconstruction can change
/// (a constant, a variable that nothing in it writes, <c>this</c>) needs no local and stays where
/// it is. A target that is a struct is not copied: what its storage is found with is what is
/// stored.
///
/// Every such deconstruction has both forms, whatever its parts do. The loader does not choose
/// between them: an emitter does, deconstruction by deconstruction, with
/// <see cref="UseLowered(IRProgram, Func{IRDeconstruction, bool})"/>. One it does not name stays
/// as it is, with no local added. <see cref="IRLowering.OrderCanBeObserved"/> tells an emitter
/// whether a program can tell the direct form from what C# does.
///
/// A deconstruction into variables only (<c>(a, b) = (b, a);</c>, <c>var (x, y) = t;</c>) is not
/// one of these: its targets are found with nothing, and it has one form.
/// </summary>
public sealed class IRDeconstruction : IRExpressionLowering
{
    /// <summary>One thing a target is found with.</summary>
    internal sealed class Part
    {
        public Part(IRExpression expression, int target, bool isInPlace)
        {
            Expression = expression;
            Target = target;
            IsInPlace = isInPlace;
        }

        /// <summary>The part as it is written.</summary>
        public IRExpression Expression { get; }

        /// <summary>The position of its target among the targets that are written, from the left.</summary>
        public int Target { get; }

        /// <summary>True when the direct form reads it where it is, when its target is written; false when it holds it in a temporary before the value.</summary>
        public bool IsInPlace { get; }
    }

    private readonly IReadOnlyList<Part> _parts;
    private readonly IReadOnlyList<IRExpression> _values;
    private readonly IReadOnlyList<IRExpression> _writes;

    internal IRDeconstruction(
        IRMethod method,
        IRExpression direct,
        IRExpression lowered,
        IReadOnlyList<IRLocal> locals,
        IReadOnlyList<Part> parts,
        IReadOnlyList<IRExpression> values,
        IReadOnlyList<IRExpression> writes)
        : base(method, direct, lowered, locals)
    {
        _parts = parts;
        _values = values;
        _writes = writes;
        Parts = parts.Select(part => part.Expression).ToList();
    }

    /// <summary>
    /// What the targets are found with, as it is written and in the order C# evaluates it: for each
    /// target from the left, the object of a field, the array and the index of an element, or the
    /// receiver and the written index arguments of an indexer or a property. A target that is a
    /// variable has none.
    /// </summary>
    public IReadOnlyList<IRExpression> Parts { get; }

    /// <summary>The number of targets that are written, from the left: every target but the discards.</summary>
    public int TargetCount => _writes.Count;

    /// <summary>
    /// The direct form evaluates in the order of C# unless a part it reads in place is read after
    /// something C# evaluates later (a part of a later target that is held in a temporary, the
    /// value, the write of an earlier target), and the two do something to each other
    /// (<see cref="IRAnalysis.OrderMatters"/>).
    /// </summary>
    private protected override bool ComputeOrderCanBeObserved()
    {
        for (int i = 0; i < _parts.Count; i++)
        {
            Part part = _parts[i];
            if (!part.IsInPlace) continue;

            for (int j = i + 1; j < _parts.Count; j++)
            {
                if (!_parts[j].IsInPlace && IRAnalysis.OrderMatters(part.Expression, _parts[j].Expression)) return true;
            }
            foreach (IRExpression value in _values)
            {
                if (IRAnalysis.OrderMatters(part.Expression, value)) return true;
            }
            for (int target = 0; target < part.Target; target++)
            {
                if (IRAnalysis.OrderMatters(part.Expression, _writes[target])) return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Puts the lowered form in the place of the direct form for every deconstruction of the
    /// program that <paramref name="useLowered"/> names, and returns how many that were. An emitter
    /// calls it once, before it reads the method bodies.
    /// </summary>
    public static int UseLowered(IRProgram program, Func<IRDeconstruction, bool> useLowered)
    {
        int count = 0;
        foreach (IRMethod method in program.AllMethods) count += UseLowered(method, useLowered);
        return count;
    }

    /// <summary>The same for the deconstructions in the body of one method.</summary>
    public static int UseLowered(IRMethod method, Func<IRDeconstruction, bool> useLowered)
    {
        if (method.Deconstructions.Count == 0) return 0;
        return IRExpressionLowering.UseLowered(method, lowering => lowering is IRDeconstruction deconstruction && useLowered(deconstruction));
    }
}

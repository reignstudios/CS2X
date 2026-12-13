namespace CS2X.IntermediateSyntax;

/// <summary>What is done with a value that is tested for null.</summary>
public enum IRNullTestKind
{
    /// <summary><c>value ?? other</c>: the value when it is not null.</summary>
    Coalesce,

    /// <summary><c>value?.Member</c>, <c>value?[index]</c>: the member of the value when it is not null.</summary>
    ConditionalAccess,

    /// <summary><c>storage ??= other</c>, with its value used: what the storage holds when that is not null.</summary>
    CoalesceAssignment
}

/// <summary>
/// A value that is tested for null and used again when it is not null: the left side of
/// <c>??</c>, the receiver of <c>?.</c> and <c>?[]</c>, the target of a <c>??=</c> whose value is
/// used. In both forms an emitter can read (<see cref="IRLowering"/>).
///
/// C# reads such a value once. A target language need not have the test and the use in one
/// piece, so it is a test and, after it, a use of the same value.
///
/// The place with two forms is the test. <see cref="IRExpressionLowering.Direct"/> is the form in the
/// method body, the cheap one: <c>value != null</c>, with the value read where it is, and the
/// use (<see cref="Use"/>) reads it there a second time. Nothing is evaluated between the two
/// reads, so a program with one thread cannot tell (<see cref="IRLowering.OrderCanBeObserved"/>
/// is false); another thread can change the value between them, and then the use sees a null the
/// test did not see.
///
/// <see cref="IRExpressionLowering.Lowered"/> reads the value once: an <see cref="IRSequence"/> that
/// stores it in a local of its own (<see cref="Held"/>, the only one of
/// <see cref="IRLowering.Locals"/>) and tests the local. <c>UseLowered</c> puts that test in the
/// place of the direct one and, with it, a reference to the local wherever the use reads the
/// value: the test and the use always change together.
///
/// Only a value another thread can reach has the two forms: a field, an array element, what a
/// by-reference parameter refers to. A variable of the method is read in place and a value that
/// has to be computed (a call) is held in a temporary, whatever an emitter wants, and neither is
/// an <see cref="IRNullTest"/>. IntermediateSyntax does not choose between the forms and knows no
/// target: an emitter does, test by test, with
/// <see cref="UseLowered(IRProgram, Func{IRNullTest, bool})"/>. A test it does not name stays as
/// it is, with no local added.
///
/// <c>??=</c> on an indexer or on a property with accessors is an <see cref="IRAccessorWrite"/>.
/// The write of a <c>??=</c> whose value is used is a place of its own, an
/// <see cref="IRAssignedValue"/>.
/// </summary>
public sealed class IRNullTest : IRExpressionLowering
{
    internal IRNullTest(IRMethod method, IRExpression direct, IRExpression lowered, IRLocal held, IRNullTestKind kind, IRExpression tested, IRExpression use)
        : base(method, direct, lowered, new[] { held })
    {
        Kind = kind;
        Tested = tested;
        Use = use;
    }

    public IRNullTestKind Kind { get; }

    /// <summary>The value as it is written: what the direct test reads, and what the lowered form stores in <see cref="Held"/>.</summary>
    public IRExpression Tested { get; }

    /// <summary>
    /// The node that reads the value again in the direct form: the same expression as
    /// <see cref="Tested"/>, in a node of its own, whose <see cref="IRExpression.Lowering"/> is
    /// this test. Where the value is used as the receiver of a second <c>?.</c> that reads its
    /// own value in place, that read holds a copy of the node, which follows the form as well.
    /// </summary>
    public IRExpression Use { get; }

    /// <summary>The local the lowered form holds the value in. It is no local of the method until the lowered form is used.</summary>
    public IRLocal Held => Locals[0];

    /// <summary>Never with one thread: nothing is evaluated between the test and the use.</summary>
    private protected override bool ComputeOrderCanBeObserved() => false;

    private protected override IRExpression? LoweredPart(IRExpression part) => new IRLocalReference(Held);

    /// <summary>
    /// Puts the lowered form in the place of the direct form for every test of the program that
    /// <paramref name="useLowered"/> names, and returns how many tests that were. An emitter calls
    /// it once, before it reads the method bodies.
    /// </summary>
    public static int UseLowered(IRProgram program, Func<IRNullTest, bool> useLowered)
    {
        int count = 0;
        foreach (IRMethod method in program.AllMethods) count += UseLowered(method, useLowered);
        return count;
    }

    /// <summary>The same for the tests in the body of one method.</summary>
    public static int UseLowered(IRMethod method, Func<IRNullTest, bool> useLowered)
    {
        if (method.NullTests.Count == 0) return 0;
        return IRExpressionLowering.UseLowered(method, lowering => lowering is IRNullTest test && useLowered(test));
    }
}

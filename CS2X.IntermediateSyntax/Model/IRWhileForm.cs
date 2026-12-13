namespace CS2X.IntermediateSyntax;

/// <summary>
/// A loop as a loop that tests before each round: a <c>for</c> with its parts and a <c>do</c>
/// with its test at the end, taken apart for a language whose only loop with a test is
/// <c>while</c> (Python, BrightScript). A <c>while</c> has the form as well, so that such an
/// emitter writes every loop one way.
///
/// The direct form is the statement in the method body (<see cref="Loop"/>), for a target that
/// has it. This form is the same loop in the order C# runs it:
///
/// <code>
/// for (init; test; step) body        init; while (test) { body; step; }
/// do body while (test);              while (true) { body; if (!test) break; }
/// </code>
///
/// What stands after the body is the end part of a round (<see cref="Step"/>, then
/// <see cref="Again"/>). A <c>continue</c> of the loop does not skip it: an emitter writes the end
/// part where <c>continue</c> goes, in the way that is fastest in its language (Python and
/// BrightScript write it again in front of each <c>continue</c>). A statement of
/// IntermediateSyntax stands in one place, so the form names the parts and makes no statements,
/// and it adds no local. IntermediateSyntax does not choose and knows no target.
/// </summary>
public sealed class IRWhileForm
{
    private static readonly IReadOnlyList<IRStatement> NoStatements = Array.Empty<IRStatement>();
    private static readonly IReadOnlyList<IRExpression> NoExpressions = Array.Empty<IRExpression>();

    private IRWhileForm(IRStatement loop, IReadOnlyList<IRStatement> before, IRExpression? test, IRStatement body, IReadOnlyList<IRExpression> step, IRExpression? again, bool runs, bool leavesAtEnd)
    {
        Loop = loop;
        Before = before;
        Test = test;
        Body = body;
        Step = step;
        Again = again;
        Runs = runs;
        LeavesAtEnd = leavesAtEnd;
    }

    /// <summary>The parts of <paramref name="loop"/>, or null when it is not a <c>while</c>, a <c>do</c> or a <c>for</c>.</summary>
    public static IRWhileForm? Of(IRStatement loop)
    {
        switch (loop)
        {
            case IRWhile tested:
                return new IRWhileForm(tested, NoStatements, Always(tested.Condition) ? null : tested.Condition, tested.Body, NoExpressions, null, !Never(tested.Condition), false);
            case IRFor counted:
                return new IRWhileForm(counted, counted.Initializers, counted.Condition == null || Always(counted.Condition) ? null : counted.Condition, counted.Body, counted.Increments, null, counted.Condition == null || !Never(counted.Condition), false);
            case IRDoWhile repeated:
                return new IRWhileForm(repeated, NoStatements, null, repeated.Body, NoExpressions, Always(repeated.Condition) || Never(repeated.Condition) ? null : repeated.Condition, true, Never(repeated.Condition));
            default:
                return null;
        }
    }

    private static bool Always(IRExpression condition) => condition is IRLiteral { Value: true };

    private static bool Never(IRExpression condition) => condition is IRLiteral { Value: false };

    /// <summary>The direct form: the loop as it is in the method body.</summary>
    public IRStatement Loop { get; }

    /// <summary>What runs once before the loop, in order: the initializers of a <c>for</c>. They run also where the loop does not (<see cref="Runs"/>).</summary>
    public IReadOnlyList<IRStatement> Before { get; }

    /// <summary>
    /// False for a loop whose test before the first round is the constant false: no round runs,
    /// and there is no loop to write.
    /// </summary>
    public bool Runs { get; }

    /// <summary>
    /// The test before each round, evaluated once for each round: the loop is left when it is
    /// false. Null where every round begins without a test: a <c>do</c>, a <c>for</c> without a
    /// test, and a test that is the constant true.
    /// </summary>
    public IRExpression? Test { get; }

    public IRStatement Body { get; }

    /// <summary>
    /// The first part of the end of a round, in order: the step of a <c>for</c>. It runs after the
    /// body and where a <c>continue</c> of the loop goes.
    /// </summary>
    public IReadOnlyList<IRExpression> Step { get; }

    /// <summary>
    /// The test at the end of each round, after <see cref="Step"/> and also where a
    /// <c>continue</c> of the loop goes: the test of a <c>do</c>. The loop is left when it is
    /// false. Null where a round ends without a test.
    /// </summary>
    public IRExpression? Again { get; }

    /// <summary>A <c>do</c> whose test is the constant false: the end of the first round leaves the loop, also for a <c>continue</c>.</summary>
    public bool LeavesAtEnd { get; }
}

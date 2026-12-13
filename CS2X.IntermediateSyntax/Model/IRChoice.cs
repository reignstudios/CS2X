namespace CS2X.IntermediateSyntax;

/// <summary>
/// A value that is chosen: <c>a &amp;&amp; b</c>, <c>a || b</c> and <c>c ? a : b</c>, taken apart
/// for a language that cannot write it in one piece.
///
/// C# evaluates the first part always and of what follows only what the first part asks for. The
/// direct form is the expression in the method body (<see cref="Expression"/>), for a target that
/// has the operator and can write the later part as an expression. A language without a
/// conditional expression (BrightScript), and any language where the later part needs statements
/// of its own (an assignment or a call that is a statement there, in Python and BrightScript),
/// writes statements that store the value in a variable. This is that form, the same for every
/// such emitter:
///
/// <code>
/// c ? a : b      if (c) result = a; else result = b;
/// a &amp;&amp; b         result = a; if (result) result = b;
/// a || b         result = a; if (!result) result = b;
/// </code>
///
/// <see cref="Test"/> is evaluated first, once. <see cref="Chosen"/> is evaluated only when the
/// test is <see cref="ChosenWhen"/>, and <see cref="Otherwise"/> only when it is not. The value of
/// <c>&amp;&amp;</c> and <c>||</c> is the test itself where the other operand is not evaluated
/// (<see cref="TestIsValue"/>).
///
/// The helper names the parts and their order and adds no local: whether a part needs statements
/// depends on the target language, and an emitter knows it only once it has written the part. So
/// the emitter makes the variable, with a name of its own, and only where it takes this form.
/// IntermediateSyntax does not choose and knows no target.
/// </summary>
public sealed class IRChoice
{
    private IRChoice(IRExpression expression, IRExpression test, bool testIsValue, bool chosenWhen, IRExpression chosen, IRExpression? otherwise)
    {
        Expression = expression;
        Test = test;
        TestIsValue = testIsValue;
        ChosenWhen = chosenWhen;
        Chosen = chosen;
        Otherwise = otherwise;
    }

    /// <summary>The parts of <paramref name="expression"/>, or null when it is not <c>&amp;&amp;</c>, <c>||</c> or <c>?:</c>.</summary>
    public static IRChoice? Of(IRExpression expression)
    {
        switch (expression)
        {
            case IRConditional conditional:
                return new IRChoice(conditional, conditional.Condition, false, true, conditional.WhenTrue, conditional.WhenFalse);
            case IRBinary { Operator: IRBinaryOperator.LogicalAnd } and:
                return new IRChoice(and, and.Left, true, true, and.Right, null);
            case IRBinary { Operator: IRBinaryOperator.LogicalOr } or:
                return new IRChoice(or, or.Left, true, false, or.Right, null);
            default:
                return null;
        }
    }

    /// <summary>The direct form: the expression as it is in the method body.</summary>
    public IRExpression Expression { get; }

    /// <summary>What is evaluated first, always and once: the condition of <c>?:</c>, the left operand of <c>&amp;&amp;</c> and <c>||</c>.</summary>
    public IRExpression Test { get; }

    /// <summary>
    /// <c>&amp;&amp;</c> and <c>||</c>: the value of the test is the value of the whole, unless
    /// <see cref="Chosen"/> is evaluated. False for <c>?:</c>, whose test only decides.
    /// </summary>
    public bool TestIsValue { get; }

    /// <summary>The value of the test for which <see cref="Chosen"/> is evaluated: false for <c>||</c>, true for the other two.</summary>
    public bool ChosenWhen { get; }

    /// <summary>Evaluated only when the test is <see cref="ChosenWhen"/>, and then the value of the whole: the right operand, or the first branch of <c>?:</c>.</summary>
    public IRExpression Chosen { get; }

    /// <summary>The second branch of <c>?:</c>, evaluated only when the test is false. Null for <c>&amp;&amp;</c> and <c>||</c>.</summary>
    public IRExpression? Otherwise { get; }
}

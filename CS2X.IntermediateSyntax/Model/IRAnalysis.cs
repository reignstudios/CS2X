namespace CS2X.IntermediateSyntax;

/// <summary>Small queries over IR trees shared by the loader and the emitters.</summary>
public static class IRAnalysis
{
    /// <summary>
    /// True when evaluating the expression has no side effects and reads no storage: its value cannot
    /// change no matter what is evaluated around it.
    /// </summary>
    public static bool IsConstant(IRExpression expression)
    {
        switch (expression)
        {
            case IRLiteral:
            case IRDefault:
                return true;
            case IRCast { Kind: IRCastKind.Numeric or IRCastKind.Upcast } cast:
                return IsConstant(cast.Operand);
            default:
                return false;
        }
    }

    /// <summary>
    /// True when the expression can be evaluated more than once with the same result and without side
    /// effects, as long as no assignment or call happens in between: literals, locals, parameters,
    /// <c>this</c> and field chains over those.
    /// </summary>
    public static bool IsRepeatable(IRExpression expression)
    {
        switch (expression)
        {
            case IRLiteral:
            case IRDefault:
            case IRLocalReference:
            case IRParameterReference:
            case IRThis:
                return true;
            case IRFieldAccess field:
                return field.Instance == null
                    ? field.Field.DeclaringType.StaticConstructor == null
                    : IsRepeatable(field.Instance);
            case IRCast { Kind: IRCastKind.Numeric or IRCastKind.Upcast } cast:
                return IsRepeatable(cast.Operand);
            default:
                return false;
        }
    }

    /// <summary>True when evaluating the expression may change program state or fail.</summary>
    public static bool HasSideEffects(IRExpression expression)
    {
        switch (expression)
        {
            case IRLiteral:
            case IRDefault:
            case IRLocalReference:
            case IRParameterReference:
            case IRThis:
                return false;
            case IRFieldAccess field:
                if (field.Instance == null) return field.Field.DeclaringType.StaticConstructor != null;
                return HasSideEffects(field.Instance);
            case IRArrayElement element:
                return HasSideEffects(element.Array) || HasSideEffects(element.Index);
            case IRUnary unary:
                return HasSideEffects(unary.Operand);
            case IRBinary binary:
                return HasSideEffects(binary.Left) || HasSideEffects(binary.Right);
            case IRConditional conditional:
                return HasSideEffects(conditional.Condition) || HasSideEffects(conditional.WhenTrue) || HasSideEffects(conditional.WhenFalse);
            case IRCast cast:
                return cast.Kind is IRCastKind.Box or IRCastKind.Unbox or IRCastKind.Downcast || HasSideEffects(cast.Operand);
            case IRIsInstance isInstance:
                return HasSideEffects(isInstance.Operand);
            case IRAsInstance asInstance:
                return HasSideEffects(asInstance.Operand);
            default:
                return true;
        }
    }

    /// <summary>
    /// True when a program can tell which of two expressions is evaluated first. It cannot when one
    /// of them only computes with variables of its own method that the other does not change, or
    /// when neither changes anything and they cannot fail in two different ways.
    /// </summary>
    public static bool OrderMatters(IRExpression first, IRExpression second)
    {
        if (IsApart(first, second) || IsApart(second, first)) return false;
        if (HasSideEffects(first) || HasSideEffects(second)) return true;

        Failures firstFailures = FailuresOf(first);
        Failures secondFailures = FailuresOf(second);
        if (firstFailures == Failures.None || secondFailures == Failures.None) return false;
        // Both can fail. The same single way gives the same failure whichever comes first.
        return firstFailures != secondFailures || (firstFailures & (firstFailures - 1)) != Failures.None;
    }

    /// <summary>
    /// True when the expression changes nothing, cannot fail, and reads only locals and by-value
    /// parameters that <paramref name="other"/> does not change: nothing <paramref name="other"/>
    /// does reaches it, and it does nothing <paramref name="other"/> can see.
    /// </summary>
    private static bool IsApart(IRExpression expression, IRExpression other)
    {
        var variables = new List<object>();
        if (!ReadsOnlyOwnVariables(expression, variables)) return false;
        foreach (object variable in variables)
        {
            if (IRWalk.Writes(other, variable)) return false;
        }
        return true;
    }

    private static bool ReadsOnlyOwnVariables(IRExpression expression, List<object> variables)
    {
        switch (expression)
        {
            case IRLiteral:
            case IRDefault:
                return true;
            case IRLocalReference local:
                variables.Add(local.Local);
                return true;
            case IRParameterReference parameter:
                // What a by-reference parameter refers to is storage of the caller.
                if (parameter.Parameter.IsByReference) return false;
                variables.Add(parameter.Parameter);
                return true;
            case IRThis:
                // The reference itself. "this" of a struct is storage of the caller.
                return expression.Type.IsReferenceType;
            case IRFieldAccess { Instance: { } instance }:
                return instance.Type.IsValueType && ReadsOnlyOwnVariables(instance, variables);
            case IRUnary unary:
                return ReadsOnlyOwnVariables(unary.Operand, variables);
            case IRBinary binary:
                return binary.Operator is not (IRBinaryOperator.Divide or IRBinaryOperator.Remainder)
                    && ReadsOnlyOwnVariables(binary.Left, variables) && ReadsOnlyOwnVariables(binary.Right, variables);
            case IRConditional conditional:
                return ReadsOnlyOwnVariables(conditional.Condition, variables)
                    && ReadsOnlyOwnVariables(conditional.WhenTrue, variables)
                    && ReadsOnlyOwnVariables(conditional.WhenFalse, variables);
            case IRCast { Kind: IRCastKind.Numeric or IRCastKind.Upcast } cast:
                return ReadsOnlyOwnVariables(cast.Operand, variables);
            default:
                return false;
        }
    }

    [Flags]
    private enum Failures
    {
        None = 0,
        Null = 1,
        Range = 2,
        Divide = 4
    }

    /// <summary>The ways an expression without side effects can fail: a null reference, an index out of range, a division by zero.</summary>
    private static Failures FailuresOf(IRExpression expression)
    {
        Failures result = Failures.None;
        foreach (IRExpression node in IRWalk.DescendantsAndSelf(expression))
        {
            switch (node)
            {
                case IRArrayElement:
                    result |= Failures.Null | Failures.Range;
                    break;
                case IRFieldAccess { Instance: { } instance } when instance.Type.IsReferenceType && instance is not IRThis:
                    result |= Failures.Null;
                    break;
                case IRBinary { Operator: IRBinaryOperator.Divide or IRBinaryOperator.Remainder }:
                    result |= Failures.Divide;
                    break;
            }
        }
        return result;
    }
}

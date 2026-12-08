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
}

using System.Globalization;
using CS2X.IntermediateSyntax;

namespace CS2X.Tests;

/// <summary>
/// An IntermediateSyntax expression as one line of text, for tests that compare the two forms of
/// a lowering helper: <c>{ a; b; => v }</c> is a sequence (its effects, then its value),
/// <c>(c ? a : b)</c> a conditional, and everything else reads as the C# it came from.
/// </summary>
internal static class IRShape
{
    public static string Of(IRExpression expression)
    {
        switch (expression)
        {
            case IRLiteral literal:
                return literal.Value switch
                {
                    null => "null",
                    string text => "\"" + text + "\"",
                    bool flag => flag ? "true" : "false",
                    IFormattable number => number.ToString(null, CultureInfo.InvariantCulture),
                    object value => value.ToString()!
                };
            case IRDefault:
                return "default";
            case IRLocalReference local:
                return local.Local.Name;
            case IRParameterReference parameter:
                return parameter.Parameter.Name;
            case IRThis:
                return "this";
            case IRFieldAccess field:
                return (field.Instance != null ? Of(field.Instance) : field.Field.DeclaringType.Name) + "." + field.Field.Name;
            case IRArrayElement element:
                return Of(element.Array) + "[" + Of(element.Index) + "]";
            case IRCall call:
                return (call.Instance != null ? Of(call.Instance) + "." : "") + call.Method.Name + "(" + List(call.Arguments) + ")";
            case IRNewObject creation:
                return "new " + creation.Type.Name + "(" + List(creation.Arguments) + ")";
            case IRUnary unary:
                return unary.Operator + "(" + Of(unary.Operand) + ")";
            case IRBinary binary:
                return "(" + Of(binary.Left) + " " + Symbol(binary.Operator) + " " + Of(binary.Right) + ")";
            case IRAssignment assignment:
                return Of(assignment.Target) + " = " + Of(assignment.Value);
            case IRCompoundAssignment compound:
                return Of(compound.Target) + " " + Symbol(compound.Operator) + "= " + Of(compound.Value);
            case IRIncrement increment:
                string step = increment.IsDecrement ? "--" : "++";
                return increment.IsPostfix ? Of(increment.Target) + step : step + Of(increment.Target);
            case IRConditional conditional:
                return "(" + Of(conditional.Condition) + " ? " + Of(conditional.WhenTrue) + " : " + Of(conditional.WhenFalse) + ")";
            case IRCast cast:
                return "(" + cast.Type.Name + ")" + Of(cast.Operand);
            case IRIsInstance instance:
                return "(" + Of(instance.Operand) + " is " + instance.TargetType.Name + ")";
            case IRSequence sequence:
                return "{ " + string.Concat(sequence.Effects.Select(effect => Of(effect) + "; ")) + "=> " + Of(sequence.Value) + " }";
            default:
                return expression.GetType().Name;
        }
    }

    private static string List(IEnumerable<IRExpression> expressions) => string.Join(", ", expressions.Select(Of));

    private static string Symbol(IRBinaryOperator op)
    {
        return op switch
        {
            IRBinaryOperator.Add => "+",
            IRBinaryOperator.Subtract => "-",
            IRBinaryOperator.Multiply => "*",
            IRBinaryOperator.LogicalAnd => "&&",
            IRBinaryOperator.LogicalOr => "||",
            IRBinaryOperator.Equal => "==",
            IRBinaryOperator.NotEqual => "!=",
            _ => op.ToString()
        };
    }
}

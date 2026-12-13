using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace CS2X.IntermediateSyntax.Loading;

/// <summary>
/// Nullable value types: "int?", System.Nullable&lt;T&gt;.
///
/// A nullable value is a boxing type: the value in a box, or null for no value. IntermediateSyntax
/// has no type for it. "T?" is the type of <c>object</c> wherever a type is asked for, and what
/// C# does with one is written with what every emitter already has:
///
///  - a value that becomes nullable is boxed (<see cref="IRCastKind.Box"/>), and null is the null reference;
///  - "x.Value" and a cast to T unbox (<see cref="IRCastKind.Unbox"/>), "x.HasValue" is "x != null";
///  - "x ?? y", "x.GetValueOrDefault()" and "leaf?.Count" are a test for null and a conditional;
///  - an operator on nullable operands (a lifted operator) tests them, works on the values and boxes
///    the result: "a + b" is "a != null &amp;&amp; b != null ? box(unbox(a) + unbox(b)) : null". An operand
///    that is no variable is held in a temporary, so it is evaluated once;
///  - a nullable that becomes an <c>object</c> is the box itself, as in C#.
///
/// A box is never written to, so two variables that hold the same box cannot tell. Emitters see
/// objects, boxes and null tests, and need nothing for nullable value types.
///
/// Nullable reference types ("string?", "#nullable enable") are not part of CS2X: the analyzers
/// and the front end refuse them, so a "?" after a type always means this.
/// </summary>
public sealed partial class RoslynLoader
{
    /// <summary>T of "T?", or null for a type that is no nullable value type.</summary>
    private static ITypeSymbol? NullableUnderlying(ITypeSymbol? type)
    {
        return type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } named ? named.TypeArguments[0] : null;
    }

    /// <summary>The type of an operation in this copy of the method: with the type parameters replaced.</summary>
    private ITypeSymbol? SymbolOf(IOperation? operation)
    {
        return operation?.Type == null ? null : Substitute(operation.Type, _ctx.TypeMap);
    }

    /// <summary>The name a nullable value type has as a type argument ("List&lt;int?&gt;"), where its type alone would say object.</summary>
    private string TypeArgumentName(ITypeSymbol argument)
    {
        return NullableUnderlying(argument) is { } underlying
            ? "System.Nullable<" + TypeArgumentName(underlying) + ">"
            : GetType(argument).FullName;
    }

    private IRExpression NoValue() => new IRLiteral(_program.ObjectType!, null);

    private IRExpression BoxValue(IRExpression value) => new IRCast(_program.ObjectType!, value, IRCastKind.Box);

    /// <summary>The value in a box that is known not to be null.</summary>
    private IRExpression UnboxValue(IRExpression box, ITypeSymbol underlying)
    {
        IRType type = GetType(underlying);
        if (box is IRCast { Kind: IRCastKind.Box } made && ReferenceEquals(made.Operand.Type, type)) return made.Operand;
        return new IRCast(type, box, IRCastKind.Unbox);
    }

    private IRExpression HasValue(IRExpression box)
    {
        return new IRBinary(BooleanType, IRBinaryOperator.NotEqual, box, NoValue());
    }

    private IRExpression HasNoValue(IRExpression box)
    {
        return new IRBinary(BooleanType, IRBinaryOperator.Equal, box, NoValue());
    }

    /// <summary>
    /// A value that is read more than once (tested, then used): itself when it is a constant or a
    /// variable of the method, else a temporary that is given it by <paramref name="effects"/>.
    /// A field or an array element is read once in this way, whatever another thread does.
    /// </summary>
    private IRExpression Hold(IRExpression value, List<IRExpression> effects)
    {
        if (value is IRLiteral or IRLocalReference or IRParameterReference { Parameter.IsByReference: false }) return value;
        var temporary = new IRLocalReference(NewTemporary(value.Type));
        effects.Add(new IRAssignment(temporary, value));
        return temporary;
    }

    private static bool IsNullLiteral(IOperation operation)
    {
        while (operation is IParenthesizedOperation parenthesized) operation = parenthesized.Operand;
        return operation.Type == null || operation is IDefaultValueOperation
            || (operation.ConstantValue.HasValue && operation.ConstantValue.Value == null);
    }

    // ---------------------------------------------------------------------------------------------
    // Conversions
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// A conversion where the type before or after it is a nullable value type. The two types are
    /// those of C#: the types of IntermediateSyntax cannot tell "int?" from "long?".
    /// </summary>
    /// <param name="isWritten">True for a cast the program wrote: a conversion between two number types is marked as one (IRCast.IsWritten).</param>
    private IRExpression ConvertNullable(IRExpression expression, ITypeSymbol? from, ITypeSymbol to, bool isExplicit, bool isWritten = false)
    {
        ITypeSymbol? source = NullableUnderlying(from);
        ITypeSymbol? target = NullableUnderlying(to);

        IRExpression Value(IRExpression value, IRType type)
        {
            IRExpression converted = Convert(value, type, isExplicit);
            return isWritten ? WrittenCast(converted, value, type, keepSameType: false) : converted;
        }

        if (target == null)
        {
            // "(int)x", "(long)x": the value in the box. "(object)x": the box.
            if (source == null || !to.IsValueType) return Convert(expression, GetType(to), isExplicit);
            return Value(UnboxValue(expression, source), GetType(to));
        }

        if (source == null)
        {
            // An object that is unboxed to "T?" is the box it is; null stays null.
            if (from == null || !from.IsValueType) return Convert(expression, _program.ObjectType!, isExplicit);
            return BoxValue(Value(expression, GetType(target)));
        }

        if (SymbolComparer.Equals(source, target)) return expression;

        // "int?" to "long?": the value is converted, and no value stays no value.
        var effects = new List<IRExpression>();
        IRExpression held = Hold(expression, effects);
        IRExpression converted = BoxValue(Value(UnboxValue(Repeat(held), source), GetType(target)));
        return Sequence(effects, new IRConditional(_program.ObjectType!, HasValue(held), converted, NoValue()));
    }

    private IRExpression LowerNullableConversion(IConversionOperation conversion, ITypeSymbol? from, ITypeSymbol to)
    {
        if (conversion.OperatorMethod != null)
        {
            Unsupported("A conversion operator on a nullable value type (convert the value: 'x.Value', or test it first)");
            return new IRDefault(GetType(to));
        }

        IRExpression operand = Expr(conversion.Operand);
        if (!conversion.IsTryCast)
        {
            bool isWritten = !conversion.IsImplicit && conversion.Syntax is CastExpressionSyntax;
            return ConvertNullable(operand, from, to, !conversion.Conversion.IsImplicit, isWritten);
        }

        // "o as int?": the box when it holds an int, else null.
        ITypeSymbol? target = NullableUnderlying(to);
        if (target == null || NullableUnderlying(from) != null || !operand.Type.IsReferenceType)
        {
            if (target != null && NullableUnderlying(from) is { } same && SymbolComparer.Equals(same, target)) return operand;
            Unsupported("This use of 'as' with a nullable value type");
            return new IRDefault(GetType(to));
        }

        var effects = new List<IRExpression>();
        IRExpression held = Hold(Coerce(operand, _program.ObjectType!), effects);
        var test = new IRIsInstance(BooleanType, held, GetType(target));
        return Sequence(effects, new IRConditional(_program.ObjectType!, test, Repeat(held), NoValue()));
    }

    // ---------------------------------------------------------------------------------------------
    // Members of System.Nullable<T>
    // ---------------------------------------------------------------------------------------------

    private IMethodSymbol? FindObjectMethod(string name, int parameterCount)
    {
        IMethodSymbol? method = _main.GetSpecialType(SpecialType.System_Object).GetMembers(name)
            .OfType<IMethodSymbol>().FirstOrDefault(candidate => !candidate.IsStatic && candidate.Parameters.Length == parameterCount);
        if (method == null) Report(InternalId, $"CoreLib is missing 'object.{name}'.", _currentLocation);
        return method;
    }

    /// <summary>"new int?(5)" is the box of 5, and "new int?()" is null.</summary>
    private IRExpression LowerNullableCreation(IObjectCreationOperation creation, ITypeSymbol underlying)
    {
        if (creation.Arguments.Length == 0) return NoValue();
        return BoxValue(Coerce(Expr(creation.Arguments[0].Value), GetType(underlying)));
    }

    /// <summary>"x.HasValue" and "x.Value".</summary>
    private IRExpression LowerNullableProperty(IPropertyReferenceOperation reference, IPropertySymbol property)
    {
        ITypeSymbol underlying = property.ContainingType.TypeArguments[0];
        IRExpression box = reference.Instance != null ? Expr(reference.Instance) : NoValue();
        switch (property.Name)
        {
            case "HasValue":
                return HasValue(box);
            case "Value":
                return UnboxValue(box, underlying);
            default:
                Unsupported($"'{property.Name}' of a nullable value type");
                return new IRDefault(TypeOf(reference.Type));
        }
    }

    /// <summary>
    /// The methods of a nullable value: GetValueOrDefault, ToString, GetHashCode and Equals. Each
    /// tests for null and then asks the value in the box, which is an object as any other.
    /// </summary>
    private IRExpression LowerNullableCall(IInvocationOperation invocation, IMethodSymbol target)
    {
        ITypeSymbol underlying = target.ContainingType.TypeArguments[0];
        IRType type = GetType(underlying);
        var effects = new List<IRExpression>();
        IRExpression held = Hold(invocation.Instance != null ? Expr(invocation.Instance) : NoValue(), effects);

        IRExpression Argument(IRType parameterType)
        {
            IRExpression argument = Coerce(Expr(invocation.Arguments[0].Value), parameterType);
            return IRAnalysis.IsRepeatable(argument) ? argument : Hold(argument, effects);
        }

        IRExpression Ask(string name, params IRExpression[] arguments)
        {
            IMethodSymbol? method = FindObjectMethod(name, arguments.Length);
            if (method == null) return new IRDefault(TypeOf(invocation.Type));
            return MakeCall(method, Repeat(held), arguments, ImmutableArray<ITypeSymbol>.Empty, true);
        }

        switch (target.Name)
        {
            case "GetValueOrDefault" when invocation.Arguments.Length <= 1:
                {
                    IRExpression otherwise = invocation.Arguments.Length == 1 ? Argument(type) : MakeLiteral(type, null);
                    return Sequence(effects, new IRConditional(type, HasValue(held), UnboxValue(Repeat(held), underlying), otherwise));
                }

            case "ToString" when invocation.Arguments.Length == 0:
                return Sequence(effects, new IRConditional(_program.StringType!, HasValue(held), Ask("ToString"), new IRLiteral(_program.StringType!, "")));

            case "GetHashCode" when invocation.Arguments.Length == 0:
                return Sequence(effects, new IRConditional(Int32Type, HasValue(held), Ask("GetHashCode"), new IRLiteral(Int32Type, 0)));

            case "Equals" when invocation.Arguments.Length == 1:
                {
                    IRExpression other = Argument(_program.ObjectType!);
                    return Sequence(effects, new IRConditional(BooleanType, HasValue(held), Ask("Equals", other), HasNoValue(Repeat(other))));
                }

            default:
                Unsupported($"'{target.Name}' of a nullable value type");
                return new IRDefault(TypeOf(invocation.Type));
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Operators on nullable values (lifted operators)
    // ---------------------------------------------------------------------------------------------

    /// <summary>An operand of an operator on nullable values.</summary>
    private sealed class Lifted
    {
        /// <summary>True for the null literal: the operand never has a value.</summary>
        public bool IsNull;

        /// <summary>"box != null", or null for an operand that always has a value ("x + 1").</summary>
        public IRExpression? Test;

        /// <summary>The value of the operand, of the type the operator works on. It is evaluated only where <see cref="Test"/> holds.</summary>
        public IRExpression Value = null!;

        /// <summary>The box that <see cref="Test"/> tests.</summary>
        public IRExpression? Box;
    }

    /// <summary>
    /// An operand of a lifted operator: its test and its value. C# converts an operand that is not
    /// nullable to the nullable type first ("x + 1" is "x + (int?)1"); such an operand is not
    /// boxed here, it has its value and no test. What an operand does is done by
    /// <paramref name="effects"/>, in the order the operands are written.
    /// </summary>
    private Lifted Lift(IOperation operation, List<IRExpression> effects)
    {
        while (operation is IParenthesizedOperation parenthesized) operation = parenthesized.Operand;

        IRExpression Always(IRExpression value)
        {
            if (!IRAnalysis.HasSideEffects(value)) return value;
            var temporary = new IRLocalReference(NewTemporary(value.Type));
            effects.Add(new IRAssignment(temporary, value));
            return temporary;
        }

        ITypeSymbol? underlying = NullableUnderlying(SymbolOf(operation));
        if (underlying == null)
        {
            if (IsNullLiteral(operation)) return new Lifted { IsNull = true };
            return new Lifted { Value = Always(Expr(operation)) };
        }
        if (IsNullLiteral(operation)) return new Lifted { IsNull = true };

        if (operation is IConversionOperation { OperatorMethod: null, IsTryCast: false } conversion)
        {
            IOperation inner = conversion.Operand;
            ITypeSymbol? from = SymbolOf(inner);
            bool isExplicit = !conversion.Conversion.IsImplicit;
            if (IsNullLiteral(inner)) return new Lifted { IsNull = true };
            if (NullableUnderlying(from) != null)
            {
                Lifted lifted = Lift(inner, effects);
                if (!lifted.IsNull) lifted.Value = Convert(lifted.Value, GetType(underlying), isExplicit);
                return lifted;
            }
            if (from != null && from.IsValueType)
            {
                return new Lifted { Value = Always(Convert(Expr(inner), GetType(underlying), isExplicit)) };
            }
        }

        IRExpression held = Hold(Expr(operation), effects);
        return new Lifted { Test = HasValue(held), Value = UnboxValue(Repeat(held), underlying), Box = held };
    }

    private IRExpression? BothHaveValues(Lifted left, Lifted right)
    {
        if (left.Test == null) return right.Test;
        if (right.Test == null) return left.Test;
        return new IRBinary(BooleanType, IRBinaryOperator.LogicalAnd, left.Test, right.Test);
    }

    private static IRUnaryOperator? MapUnaryOperator(UnaryOperatorKind kind)
    {
        return kind switch
        {
            UnaryOperatorKind.Plus => IRUnaryOperator.Plus,
            UnaryOperatorKind.Minus => IRUnaryOperator.Negate,
            UnaryOperatorKind.Not => IRUnaryOperator.LogicalNot,
            UnaryOperatorKind.BitwiseNegation => IRUnaryOperator.BitwiseNot,
            _ => null
        };
    }

    /// <summary>
    /// "a + b", "a &lt; b", "a == b" where an operand is nullable. An arithmetic operator gives no
    /// value when an operand has none; "&lt;" and the like give false; "==" says whether both have
    /// no value or both have the same one.
    /// </summary>
    private IRExpression LowerLiftedBinary(IBinaryOperation binary)
    {
        BinaryOperatorKind kind = binary.OperatorKind;
        bool isEquality = kind is BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals;
        bool isComparison = kind is BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual
            or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual;
        ITypeSymbol? resultUnderlying = NullableUnderlying(SymbolOf(binary));

        IRBinaryOperator? op = MapBinaryOperator(kind);
        if (binary.OperatorMethod == null && (op == null || op is IRBinaryOperator.LogicalAnd or IRBinaryOperator.LogicalOr))
        {
            Unsupported($"Operator '{kind}' on nullable value types");
            return new IRDefault(TypeOf(binary.Type));
        }
        if (binary.OperatorMethod == null && kind is BinaryOperatorKind.And or BinaryOperatorKind.Or
            && resultUnderlying?.SpecialType == SpecialType.System_Boolean)
        {
            // "null & false" is false in C#: three-valued logic, which is not part of the subset.
            Unsupported("'&' and '|' on 'bool?' (test the values with '==')");
            return NoValue();
        }
        if (!isEquality && !isComparison && resultUnderlying == null)
        {
            Unsupported($"Operator '{kind}' on nullable value types");
            return new IRDefault(TypeOf(binary.Type));
        }

        var effects = new List<IRExpression>();
        Lifted left = Lift(binary.LeftOperand, effects);
        Lifted right = Lift(binary.RightOperand, effects);

        IRExpression Operate(IRExpression leftValue, IRExpression rightValue)
        {
            if (binary.OperatorMethod != null) return CallOperator(binary.OperatorMethod, leftValue, rightValue);
            IRType type = isEquality || isComparison ? BooleanType : GetType(resultUnderlying!);
            return new IRBinary(type, op!.Value, leftValue, rightValue);
        }

        if (isEquality) return Sequence(effects, LiftedEquality(left, right, kind == BinaryOperatorKind.Equals, Operate));

        if (left.IsNull || right.IsNull)
        {
            return Sequence(effects, isComparison ? new IRLiteral(BooleanType, false) : NoValue());
        }

        IRExpression? test = BothHaveValues(left, right);
        IRExpression value = Operate(left.Value, right.Value);
        if (isComparison)
        {
            return Sequence(effects, test == null ? value : new IRBinary(BooleanType, IRBinaryOperator.LogicalAnd, test, value));
        }

        IRExpression boxed = BoxValue(Convert(value, GetType(resultUnderlying!), isExplicit: true));
        return Sequence(effects, test == null ? boxed : new IRConditional(_program.ObjectType!, test, boxed, NoValue()));
    }

    /// <summary>
    /// "a == b" and "a != b" on nullable operands. <paramref name="operate"/> compares two values
    /// with the operator that is written, so "!=" needs no negation of its own.
    /// </summary>
    private IRExpression LiftedEquality(Lifted left, Lifted right, bool isEqual, Func<IRExpression, IRExpression, IRExpression> operate)
    {
        IRExpression Missing(Lifted operand)
        {
            // "x == null" / "x != null"
            if (operand.IsNull) return new IRLiteral(BooleanType, isEqual);
            if (operand.Test == null) return new IRLiteral(BooleanType, !isEqual);
            return isEqual ? HasNoValue(Repeat(operand.Box!)) : HasValue(Repeat(operand.Box!));
        }

        if (left.IsNull) return Missing(right);
        if (right.IsNull) return Missing(left);

        IRExpression compared = operate(left.Value, right.Value);
        if (left.Test == null && right.Test == null) return compared;

        if (left.Test != null && right.Test != null)
        {
            // Equal: both have a value and the values are equal, or neither has one.
            IRExpression whenLeft = isEqual
                ? new IRBinary(BooleanType, IRBinaryOperator.LogicalAnd, right.Test, compared)
                : new IRBinary(BooleanType, IRBinaryOperator.LogicalOr, HasNoValue(Repeat(right.Box!)), compared);
            IRExpression whenNoLeft = isEqual ? HasNoValue(Repeat(right.Box!)) : HasValue(Repeat(right.Box!));
            return new IRConditional(BooleanType, left.Test, whenLeft, whenNoLeft);
        }

        Lifted nullable = left.Test != null ? left : right;
        return isEqual
            ? new IRBinary(BooleanType, IRBinaryOperator.LogicalAnd, nullable.Test!, compared)
            : new IRBinary(BooleanType, IRBinaryOperator.LogicalOr, HasNoValue(Repeat(nullable.Box!)), compared);
    }

    /// <summary>"-x", "!x", "~x" on a nullable operand: no value stays no value.</summary>
    private IRExpression LowerLiftedUnary(IUnaryOperation unary)
    {
        ITypeSymbol? underlying = NullableUnderlying(SymbolOf(unary));
        IRUnaryOperator? op = MapUnaryOperator(unary.OperatorKind);
        if (underlying == null || (unary.OperatorMethod == null && op == null))
        {
            Unsupported($"Operator '{unary.OperatorKind}' on a nullable value type");
            return new IRDefault(TypeOf(unary.Type));
        }

        var effects = new List<IRExpression>();
        Lifted operand = Lift(unary.Operand, effects);
        if (operand.IsNull) return Sequence(effects, NoValue());

        IRType type = GetType(underlying);
        IRExpression value = unary.OperatorMethod != null
            ? CallOperator(unary.OperatorMethod, operand.Value)
            : new IRUnary(type, op!.Value, operand.Value);
        IRExpression boxed = BoxValue(Convert(value, type, isExplicit: true));
        return Sequence(effects, operand.Test == null ? boxed : new IRConditional(_program.ObjectType!, operand.Test, boxed, NoValue()));
    }

    /// <summary>
    /// "x += v", "x++" and "--x" on a nullable variable: the variable is read once, and given the
    /// box of the new value, or null when it or the operand has no value. The value of "x++" is
    /// what the variable held. <paramref name="operand"/> lowers the right side (null for "++"),
    /// and <paramref name="next"/> makes the new value from the one that is there and it.
    /// </summary>
    private IRExpression LowerLiftedWrite(
        IOperation targetOperation, ITypeSymbol underlying, bool isValueUsed, bool isPostfix,
        IOperation? operand, Func<IRExpression, IRExpression?, IRExpression> next)
    {
        if (IsAccessorProperty(targetOperation, out _))
        {
            Unsupported("An operator that writes a nullable value through an indexer or a property with accessors (read the value, and assign the new one)");
            return NoValue();
        }

        IRExpression target = Expr(targetOperation);
        var effects = new List<IRExpression>();
        IRExpression storage = StabilizeStorage(target, effects);

        IRExpression held;
        bool keepsOld = isPostfix && isValueUsed;
        if (keepsOld)
        {
            var old = new IRLocalReference(NewTemporary(storage.Type));
            effects.Add(new IRAssignment(old, Repeat(storage)));
            held = old;
        }
        else
        {
            held = Hold(Repeat(storage), effects);
        }

        Lifted? right = operand != null ? Lift(operand, effects) : null;
        IRExpression made;
        if (right is { IsNull: true })
        {
            made = NoValue();
        }
        else
        {
            IRExpression test = HasValue(held);
            if (right?.Test != null) test = new IRBinary(BooleanType, IRBinaryOperator.LogicalAnd, test, right.Test);
            IRExpression value = next(UnboxValue(Repeat(held), underlying), right?.Value);
            made = new IRConditional(_program.ObjectType!, test, BoxValue(Convert(value, GetType(underlying), isExplicit: true)), NoValue());
        }

        IRExpression write = AssignedValue(new IRAssignment(storage, made), isValueUsed && !isPostfix);
        if (!keepsOld) return Sequence(effects, write);
        effects.Add(write);
        return new IRSequence(effects, Repeat(held));
    }
}

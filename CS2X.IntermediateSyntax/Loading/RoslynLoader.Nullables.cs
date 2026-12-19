using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace CS2X.IntermediateSyntax.Loading;

/// <summary>
/// Nullable value types: "int?", System.Nullable&lt;T&gt;.
///
/// A nullable value is a value with a flag: the struct System.Nullable&lt;T&gt; of the core library,
/// with the two fields "hasValue" and "value" (<see cref="IRType.NullableUnderlying"/>). It is a
/// value type as any other struct: nothing is allocated for one, it is copied when it is assigned,
/// and no value is the default of the struct. CS2X has no boxing, so a nullable value is never an
/// object and never null; what C# writes with null is written here with the flag:
///
///  - a value that becomes nullable is the struct made from it, and null is its default;
///  - "x.HasValue" and "x == null" read the flag, "x.Value" and a cast to T read the value;
///  - "x ?? y", "x.GetValueOrDefault()" and "leaf?.Count" are a test of the flag and a conditional;
///  - an operator on nullable operands (a lifted operator) tests them, works on the values and
///    makes a nullable of the result: "a + b" is "a.hasValue &amp;&amp; b.hasValue ? new int?(a.value +
///    b.value) : default". An operand that is no variable is held in a temporary, so it is
///    evaluated once;
///  - the other members (ToString, GetHashCode, GetValueOrDefault(T)) are the methods the struct
///    has in the core library, called as those of any struct;
///  - a nullable value does not become an <c>object</c>, and no object becomes one: both are errors.
///
/// Emitters see a struct with two fields and need nothing for nullable value types.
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

    /// <summary>The name a type has as a type argument ("List&lt;int?&gt;").</summary>
    private string TypeArgumentName(ITypeSymbol argument) => GetType(argument).FullName;

    /// <summary>The two fields of a nullable value type, which the core library declares: the flag, then the value.</summary>
    private bool HasNullableFields(IRType nullable)
    {
        SetUp(nullable);
        if (nullable.IsNullable && nullable.Fields.Count == 2 && nullable.Fields[0].Type.Primitive == IRPrimitive.Boolean
            && ReferenceEquals(nullable.Fields[1].Type, nullable.NullableUnderlying))
        {
            return true;
        }
        Report(InternalId, "CoreLib must declare System.Nullable<T> with the two fields 'bool hasValue' and 'T value', in this order.", _currentLocation);
        return false;
    }

    /// <summary>The nullable value that has no value: the default of its struct.</summary>
    private static IRExpression NoValue(IRType nullable) => new IRDefault(nullable);

    /// <summary>The nullable value that holds <paramref name="value"/>: "new T?(value)".</summary>
    private IRExpression MakeNullable(IRExpression value, IRType nullable)
    {
        IMethodSymbol? constructor = (nullable.Symbol as INamedTypeSymbol)?.InstanceConstructors
            .FirstOrDefault(candidate => candidate.Parameters.Length == 1 && !candidate.IsImplicitlyDeclared);
        if (constructor == null || !HasNullableFields(nullable))
        {
            Report(InternalId, "CoreLib is missing the constructor 'System.Nullable<T>(T value)'.", _currentLocation);
            return new IRDefault(nullable);
        }
        return new IRNewObject(nullable, GetMethod(constructor), new[] { Coerce(value, nullable.NullableUnderlying!) });
    }

    /// <summary>True for the nullable value <see cref="MakeNullable"/> makes of a value.</summary>
    private static bool IsMadeNullable(IRExpression expression, out IRExpression value)
    {
        if (expression is IRNewObject { Type.IsNullable: true, Arguments.Count: 1 } made)
        {
            value = made.Arguments[0];
            return true;
        }
        value = expression;
        return false;
    }

    /// <summary>The value of a nullable value that is known to have one.</summary>
    private IRExpression ValueOf(IRExpression nullable)
    {
        if (IsMadeNullable(nullable, out IRExpression value)) return value;
        if (!HasNullableFields(nullable.Type)) return new IRDefault(nullable.Type.NullableUnderlying ?? nullable.Type);
        return new IRFieldAccess(nullable, nullable.Type.NullableValue);
    }

    /// <summary>
    /// The value a program reads with "x.Value" or a cast, "(int)x", without a test of its own.
    /// It is the value field, as everywhere. Only a build with --null-checks reads it through the
    /// method the core library then has for it (System.Nullable&lt;T&gt;.CheckedValue), which
    /// throws when there is no value; the loader takes the method when it is there and knows no option.
    /// </summary>
    private IRExpression ReadValue(IRExpression nullable)
    {
        if (IsMadeNullable(nullable, out IRExpression value)) return value;
        IMethodSymbol? check = (nullable.Type.Symbol as INamedTypeSymbol)?.GetMembers("CheckedValue").OfType<IMethodSymbol>()
            .FirstOrDefault(candidate => !candidate.IsStatic && candidate.Parameters.Length == 0);
        if (check == null) return ValueOf(nullable);
        return MakeCall(check, nullable, Array.Empty<IRExpression>(), ImmutableArray<ITypeSymbol>.Empty, false);
    }

    private IRExpression HasValue(IRExpression nullable)
    {
        if (!HasNullableFields(nullable.Type)) return new IRLiteral(BooleanType, false);
        return new IRFieldAccess(nullable, nullable.Type.NullableHasValue);
    }

    private IRExpression HasNoValue(IRExpression nullable)
    {
        return new IRUnary(BooleanType, IRUnaryOperator.LogicalNot, HasValue(nullable));
    }

    /// <summary>
    /// A value that is read more than once (tested, then used): itself when it is a constant or a
    /// variable of the method, else a temporary that is given it by <paramref name="effects"/>.
    /// A field or an array element is read once in this way, whatever another thread does.
    /// </summary>
    private IRExpression Hold(IRExpression value, List<IRExpression> effects)
    {
        if (value is IRLiteral or IRDefault or IRLocalReference { Local.IsByReference: false } or IRParameterReference { Parameter.IsByReference: false }) return value;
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

    /// <summary>
    /// What CS2X says where a value type would have to become an object, or an object a value
    /// type: there is no boxing, so the conversion does not exist.
    /// </summary>
    private void ReportBoxing(string from, string to, bool unboxing = false)
    {
        Report(UnsupportedId,
            unboxing
                ? $"'{from}' cannot be converted to the value type '{to}': CS2X has no boxing, so an object never holds a value type."
                : $"A value of type '{from}' cannot be converted to '{to}': CS2X has no boxing, and a value type is not an object.",
            _currentLocation);
    }

    // ---------------------------------------------------------------------------------------------
    // Conversions
    // ---------------------------------------------------------------------------------------------

    /// <summary>A conversion where the type before or after it is a nullable value type.</summary>
    /// <param name="isWritten">True for a cast the program wrote: a conversion between two number types is marked as one (IRCast.IsWritten).</param>
    private IRExpression ConvertNullable(IRExpression expression, ITypeSymbol? from, ITypeSymbol to, bool isExplicit, bool isWritten = false)
    {
        ITypeSymbol? source = NullableUnderlying(from);
        ITypeSymbol? target = NullableUnderlying(to);
        IRType type = GetType(to);

        IRExpression Value(IRExpression value, IRType valueType)
        {
            IRExpression converted = Convert(value, valueType, isExplicit);
            return isWritten ? WrittenCast(converted, value, valueType, keepSameType: false) : converted;
        }

        if (target == null)
        {
            if (source == null) return Convert(expression, type, isExplicit);
            if (!to.IsValueType)
            {
                // "(object)x": a nullable value is no object either.
                ReportBoxing(from!.ToDisplayString(), to.ToDisplayString());
                return new IRDefault(type);
            }
            // "(int)x", "(long)x": the value.
            return Value(isExplicit ? ReadValue(expression) : ValueOf(expression), type);
        }

        if (source == null)
        {
            // "int? x = null;"
            if (from == null || expression is IRLiteral { Value: null }) return NoValue(type);
            if (!from.IsValueType)
            {
                // "(int?)o"
                ReportBoxing(from.ToDisplayString(), to.ToDisplayString(), unboxing: true);
                return NoValue(type);
            }
            return MakeNullable(Value(expression, GetType(target)), type);
        }

        if (SymbolComparer.Equals(source, target)) return expression;

        // "int?" to "long?": the value is converted, and no value stays no value.
        var effects = new List<IRExpression>();
        IRExpression held = Hold(expression, effects);
        IRExpression converted = MakeNullable(Value(ValueOf(Repeat(held)), GetType(target)), type);
        return Sequence(effects, new IRConditional(type, HasValue(held), converted, NoValue(type)));
    }

    private IRExpression LowerNullableConversion(IConversionOperation conversion, ITypeSymbol? from, ITypeSymbol to)
    {
        if (conversion.OperatorMethod != null)
        {
            Unsupported("A conversion operator on a nullable value type (convert the value: 'x.Value', or test it first)");
            return new IRDefault(GetType(to));
        }

        if (conversion.IsTryCast)
        {
            // "o as int?" asks an object whether it is a boxed int.
            ITypeSymbol? target = NullableUnderlying(to);
            if (target != null && NullableUnderlying(from) is { } same && SymbolComparer.Equals(same, target)) return Expr(conversion.Operand);
            if (target != null && from != null && !from.IsValueType) ReportBoxing(from.ToDisplayString(), to.ToDisplayString(), unboxing: true);
            else Unsupported("This use of 'as' with a nullable value type");
            return new IRDefault(GetType(to));
        }

        IRExpression operand = Expr(conversion.Operand);
        bool isWritten = !conversion.IsImplicit && conversion.Syntax is CastExpressionSyntax;
        return ConvertNullable(operand, from, to, !conversion.Conversion.IsImplicit, isWritten);
    }

    // ---------------------------------------------------------------------------------------------
    // Members of System.Nullable<T>
    // ---------------------------------------------------------------------------------------------

    /// <summary>"new int?(5)" is the nullable value of 5, and "new int?()" has no value.</summary>
    private IRExpression LowerNullableCreation(IObjectCreationOperation creation, ITypeSymbol underlying)
    {
        IRType type = TypeOf(creation.Type);
        if (creation.Arguments.Length == 0) return NoValue(type);
        return MakeNullable(Coerce(Expr(creation.Arguments[0].Value), GetType(underlying)), type);
    }

    /// <summary>"x.HasValue" and "x.Value": the two fields.</summary>
    private IRExpression LowerNullableProperty(IPropertyReferenceOperation reference, IPropertySymbol property)
    {
        IRExpression nullable = reference.Instance != null ? Expr(reference.Instance) : NoValue(GetType(property.ContainingType));
        switch (property.Name)
        {
            case "HasValue":
                return HasValue(nullable);
            case "Value":
                return ReadValue(nullable);
            default:
                Unsupported($"'{property.Name}' of a nullable value type");
                return new IRDefault(TypeOf(reference.Type));
        }
    }

    /// <summary>
    /// "x.GetValueOrDefault()" is the value field, which holds the default of its type when there
    /// is no value. Every other method of a nullable value is a method of the struct in the core
    /// library and is called as one: null is returned for it.
    /// </summary>
    private IRExpression? LowerNullableCall(IInvocationOperation invocation, IMethodSymbol target)
    {
        if (target.Name != "GetValueOrDefault" || invocation.Arguments.Length != 0 || invocation.Instance == null) return null;
        IRExpression nullable = Expr(invocation.Instance);
        if (IsMadeNullable(nullable, out IRExpression value)) return value;
        if (!HasNullableFields(nullable.Type)) return new IRDefault(TypeOf(invocation.Type));
        return new IRFieldAccess(nullable, nullable.Type.NullableValue);
    }

    // ---------------------------------------------------------------------------------------------
    // Operators on nullable values (lifted operators)
    // ---------------------------------------------------------------------------------------------

    /// <summary>An operand of an operator on nullable values.</summary>
    private sealed class Lifted
    {
        /// <summary>True for the null literal: the operand never has a value.</summary>
        public bool IsNull;

        /// <summary>"x.hasValue", or null for an operand that always has a value ("x + 1").</summary>
        public IRExpression? Test;

        /// <summary>The value of the operand, of the type the operator works on. It is evaluated only where <see cref="Test"/> holds.</summary>
        public IRExpression Value = null!;

        /// <summary>The nullable value that <see cref="Test"/> tests.</summary>
        public IRExpression? Nullable;
    }

    /// <summary>
    /// An operand of a lifted operator: its test and its value. C# converts an operand that is not
    /// nullable to the nullable type first ("x + 1" is "x + (int?)1"); such an operand is not
    /// made nullable here, it has its value and no test. What an operand does is done by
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

        IRExpression made = Expr(operation);
        if (IsMadeNullable(made, out IRExpression always)) return new Lifted { Value = Always(always) };
        IRExpression held = Hold(made, effects);
        return new Lifted { Test = HasValue(held), Value = ValueOf(Repeat(held)), Nullable = held };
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
        IRType resultType = TypeOf(binary.Type);

        IRBinaryOperator? op = MapBinaryOperator(kind);
        if (binary.OperatorMethod == null && (op == null || op is IRBinaryOperator.LogicalAnd or IRBinaryOperator.LogicalOr))
        {
            Unsupported($"Operator '{kind}' on nullable value types");
            return new IRDefault(resultType);
        }
        if (binary.OperatorMethod == null && kind is BinaryOperatorKind.And or BinaryOperatorKind.Or
            && resultUnderlying?.SpecialType == SpecialType.System_Boolean)
        {
            // "null & false" is false in C#: three-valued logic, which is not part of the subset.
            Unsupported("'&' and '|' on 'bool?' (test the values with '==')");
            return new IRDefault(resultType);
        }
        if (!isEquality && !isComparison && resultUnderlying == null)
        {
            Unsupported($"Operator '{kind}' on nullable value types");
            return new IRDefault(resultType);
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
            return Sequence(effects, isComparison ? new IRLiteral(BooleanType, false) : NoValue(resultType));
        }

        IRExpression? test = BothHaveValues(left, right);
        IRExpression value = Operate(left.Value, right.Value);
        if (isComparison)
        {
            return Sequence(effects, test == null ? value : new IRBinary(BooleanType, IRBinaryOperator.LogicalAnd, test, value));
        }

        IRExpression made = MakeNullable(Convert(value, GetType(resultUnderlying!), isExplicit: true), resultType);
        return Sequence(effects, test == null ? made : new IRConditional(resultType, test, made, NoValue(resultType)));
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
            return isEqual ? HasNoValue(Repeat(operand.Nullable!)) : HasValue(Repeat(operand.Nullable!));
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
                : new IRBinary(BooleanType, IRBinaryOperator.LogicalOr, HasNoValue(Repeat(right.Nullable!)), compared);
            IRExpression whenNoLeft = isEqual ? HasNoValue(Repeat(right.Nullable!)) : HasValue(Repeat(right.Nullable!));
            return new IRConditional(BooleanType, left.Test, whenLeft, whenNoLeft);
        }

        Lifted nullable = left.Test != null ? left : right;
        return isEqual
            ? new IRBinary(BooleanType, IRBinaryOperator.LogicalAnd, nullable.Test!, compared)
            : new IRBinary(BooleanType, IRBinaryOperator.LogicalOr, HasNoValue(Repeat(nullable.Nullable!)), compared);
    }

    /// <summary>"-x", "!x", "~x" on a nullable operand: no value stays no value.</summary>
    private IRExpression LowerLiftedUnary(IUnaryOperation unary)
    {
        ITypeSymbol? underlying = NullableUnderlying(SymbolOf(unary));
        IRUnaryOperator? op = MapUnaryOperator(unary.OperatorKind);
        IRType resultType = TypeOf(unary.Type);
        if (underlying == null || (unary.OperatorMethod == null && op == null))
        {
            Unsupported($"Operator '{unary.OperatorKind}' on a nullable value type");
            return new IRDefault(resultType);
        }

        var effects = new List<IRExpression>();
        Lifted operand = Lift(unary.Operand, effects);
        if (operand.IsNull) return Sequence(effects, NoValue(resultType));

        IRType type = GetType(underlying);
        IRExpression value = unary.OperatorMethod != null
            ? CallOperator(unary.OperatorMethod, operand.Value)
            : new IRUnary(type, op!.Value, operand.Value);
        IRExpression made = MakeNullable(Convert(value, type, isExplicit: true), resultType);
        return Sequence(effects, operand.Test == null ? made : new IRConditional(resultType, operand.Test, made, NoValue(resultType)));
    }

    /// <summary>
    /// "x += v", "x++" and "--x" on a nullable variable: the variable is read once, and given the
    /// nullable of the new value, or no value when it or the operand has none. The value of "x++"
    /// is what the variable held. <paramref name="operand"/> lowers the right side (null for
    /// "++"), and <paramref name="next"/> makes the new value from the one that is there and it.
    /// </summary>
    private IRExpression LowerLiftedWrite(
        IOperation targetOperation, ITypeSymbol underlying, bool isValueUsed, bool isPostfix,
        IOperation? operand, Func<IRExpression, IRExpression?, IRExpression> next)
    {
        if (IsAccessorProperty(targetOperation, out _))
        {
            Unsupported("An operator that writes a nullable value through an indexer or a property with accessors (read the value, and assign the new one)");
            return new IRDefault(TypeOf(targetOperation.Type));
        }

        IRExpression target = Expr(targetOperation);
        IRType type = target.Type;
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
            made = NoValue(type);
        }
        else
        {
            IRExpression test = HasValue(held);
            if (right?.Test != null) test = new IRBinary(BooleanType, IRBinaryOperator.LogicalAnd, test, right.Test);
            IRExpression value = next(ValueOf(Repeat(held)), right?.Value);
            made = new IRConditional(type, test, MakeNullable(Convert(value, GetType(underlying), isExplicit: true), type), NoValue(type));
        }

        IRExpression write = AssignedValue(new IRAssignment(storage, made), isValueUsed && !isPostfix);
        if (!keepsOld) return Sequence(effects, write);
        effects.Add(write);
        return new IRSequence(effects, Repeat(held));
    }
}

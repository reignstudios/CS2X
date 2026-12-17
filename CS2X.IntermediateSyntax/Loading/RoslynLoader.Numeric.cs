using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace CS2X.IntermediateSyntax.Loading;

/// <summary>
/// CS2X.Numeric&lt;T&gt;: the operators of a type parameter that is a number type.
///
/// C# has no operator for a value of a type parameter, so generic code of a core library that
/// computes with such values (the vector types of a target that computes them in C#) names the
/// operation: "CS2X.Numeric&lt;T&gt;.Add(a, b)". A generic type or method unfolds into one copy
/// per combination of type arguments, and in each copy the type is known, so the call becomes
/// the operator of that type, exactly as a program writes it for that type:
///
///   Add, Subtract, Multiply, Divide    "(T)(a + b)" and the like for an integer type: the cast
///                                      a program writes where it relies on a number that wraps
///                                      around. A program has no place to write it for the
///                                      elements of a vector, so it is written here. "a + b"
///                                      for float and double: the numbers of the target.
///   Negate                             "(T)(-a)"; "(T)(0 - a)" for an unsigned type.
///   And, Or, Xor, Not                  "a &amp; b", "a | b", "a ^ b" and "(T)(~a)", for the integer
///                                      types. float and double have no such operators: an
///                                      error.
///   Equal, Less, LessOrEqual           "a == b", "a &lt; b", "a &lt;= b"
///   ToDouble, FromDouble, FromInt32    "(double)a", "(T)value"
///   Size                               the size of the type in bytes, a constant. An "if" over
///                                      "Size == 4" keeps the branch that runs, as one over a
///                                      property of CS2X.TypeTraits&lt;T&gt; does.
///   AllBitsSet                         the value with every bit set: -1, the largest value of
///                                      an unsigned type, NaN for float and double
///
/// Nothing is called when the program runs, and an emitter sees the operators and conversions it
/// knows: each target computes them by its own rules ("Numbers on each target" in SPEC.md). T
/// is sbyte, byte, short, ushort, int, uint, long, ulong, float or double; a call for another
/// type is an error. The class itself is declared by the core library that uses it and has no
/// code (as CS2X.TypeTraits&lt;T&gt;).
///
/// A generic type whose code computes with its type arguments this way says so with
/// [CS2X.NumericTypeArguments]: a copy of it for another type argument is an error where the
/// copy is made, whatever the program does with it.
/// </summary>
public sealed partial class RoslynLoader
{
    /// <summary>
    /// [CS2X.NumericTypeArguments] on a generic type: its type arguments are primitive number
    /// types, the ones CS2X.Numeric&lt;T&gt; computes with. A copy for any other type argument
    /// is an error, as it is for a type that is native code for those types
    /// (<see cref="NativeNameFor"/>).
    /// </summary>
    private void CheckNumericTypeArguments(INamedTypeSymbol symbol)
    {
        if (symbol.TypeArguments.Length == 0) return;

        bool marked = false;
        foreach (AttributeData attribute in symbol.OriginalDefinition.GetAttributes())
        {
            INamedTypeSymbol? attributeClass = attribute.AttributeClass;
            if (attributeClass != null && attributeClass.Name == "NumericTypeArgumentsAttribute" && attributeClass.ContainingNamespace?.ToDisplayString() == "CS2X") marked = true;
        }
        if (!marked) return;

        foreach (ITypeSymbol argument in symbol.TypeArguments)
        {
            if (argument.TypeKind == TypeKind.TypeParameter || NativeTypeName(argument) != null) continue;
            Report(UnsupportedId,
                $"'{symbol.OriginalDefinition.ToDisplayString()}' cannot have the type argument '{argument.ToDisplayString()}': its code computes with its elements, which is for the primitive number types only " +
                "(sbyte, byte, short, ushort, int, uint, long, ulong, float, double).",
                _currentLocation);
        }
    }

    /// <summary>The type argument of CS2X.Numeric&lt;T&gt; in this copy of the method, or null when the type is not that class.</summary>
    private ITypeSymbol? NumericArgument(INamedTypeSymbol? container)
    {
        if (container == null || container.Name != "Numeric" || container.TypeArguments.Length != 1) return null;
        if (container.ContainingNamespace.ToDisplayString() != "CS2X") return null;
        return Substitute(container.TypeArguments[0], _ctx.TypeMap);
    }

    /// <summary>The number type a call of CS2X.Numeric&lt;T&gt; is for, or null and an error when T is no such type.</summary>
    private IRType? NumericType(ITypeSymbol argument, string member)
    {
        bool isNumber = argument.SpecialType is SpecialType.System_SByte or SpecialType.System_Byte
            or SpecialType.System_Int16 or SpecialType.System_UInt16
            or SpecialType.System_Int32 or SpecialType.System_UInt32
            or SpecialType.System_Int64 or SpecialType.System_UInt64
            or SpecialType.System_Single or SpecialType.System_Double;
        if (isNumber) return GetType(argument);

        string name = argument.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat);
        Report(UnsupportedId,
            argument.TypeKind == TypeKind.TypeParameter
                ? $"'CS2X.Numeric<{name}>.{member}' was used where '{name}' is not known."
                : $"'{name}' is not a type that is computed with here: the elements of a vector are sbyte, byte, short, ushort, int, uint, long, ulong, float or double.",
            _currentLocation);
        return null;
    }

    /// <summary>The type C# computes an operator of the type in: int for the types smaller than int, the type itself for the others.</summary>
    private IRType ComputedIn(IRType type)
    {
        bool isSmall = type.ScalarPrimitive is IRPrimitive.SByte or IRPrimitive.Byte or IRPrimitive.Int16 or IRPrimitive.UInt16;
        return isSmall ? GetType(_main.GetSpecialType(SpecialType.System_Int32)) : type;
    }

    /// <summary>
    /// "CS2X.Numeric&lt;T&gt;.Size == 4" and "!=": a condition the type arguments decide, as a
    /// property of CS2X.TypeTraits&lt;T&gt; is, so that an "if" over it keeps one branch. Null
    /// for every other comparison.
    /// </summary>
    private bool? NumericSizeTest(IBinaryOperation comparison)
    {
        if (comparison.OperatorMethod != null || comparison.OperatorKind is not (BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals)) return null;
        if (comparison.LeftOperand is not IPropertyReferenceOperation { Instance: null, Property.Name: "Size" } size) return null;
        if (NumericArgument(size.Property.ContainingType) is not { } argument) return null;
        if (comparison.RightOperand.ConstantValue is not { HasValue: true, Value: int other }) return null;
        if (NumericType(argument, "Size") is not { } type) return false;
        return (SizeOf(type) == other) == (comparison.OperatorKind == BinaryOperatorKind.Equals);
    }

    /// <summary>The size of a number type in bytes.</summary>
    private static int SizeOf(IRType type)
    {
        return type.ScalarPrimitive switch
        {
            IRPrimitive.SByte or IRPrimitive.Byte => 1,
            IRPrimitive.Int16 or IRPrimitive.UInt16 => 2,
            IRPrimitive.Int64 or IRPrimitive.UInt64 or IRPrimitive.Double => 8,
            _ => 4
        };
    }

    /// <summary>
    /// The result of an operator as a value of the type. For an integer type that is the cast a
    /// program writes where it relies on a number that wraps around, "(byte)(a + b)" and
    /// "(uint)(a + b)": a program that computes with single numbers can write that cast, and has
    /// no place to write it for the elements of a vector. A float and a double are what the
    /// target computes.
    /// </summary>
    private IRExpression InRange(IRExpression value, IRType type)
    {
        if (type.IsFloatingPoint) return value;
        return WrittenCast(Convert(value, type, isExplicit: true), value, type, keepSameType: true);
    }

    /// <summary>"CS2X.Numeric&lt;T&gt;.Size" and ".AllBitsSet": constants of this copy of the method. Null for every other property.</summary>
    private IRExpression? NumericConstant(IPropertyReferenceOperation reference)
    {
        if (reference.Instance != null || NumericArgument(reference.Property.ContainingType) is not { } argument) return null;
        string member = reference.Property.Name;
        IRType int32 = GetType(_main.GetSpecialType(SpecialType.System_Int32));
        if (NumericType(argument, member) is not { } type) return new IRDefault(member == "Size" ? int32 : GetType(argument));

        switch (member)
        {
            case "Size":
                return new IRLiteral(int32, SizeOf(type));

            case "AllBitsSet":
                return new IRLiteral(type, type.ScalarPrimitive switch
                {
                    IRPrimitive.SByte => (sbyte)-1,
                    IRPrimitive.Byte => byte.MaxValue,
                    IRPrimitive.Int16 => (short)-1,
                    IRPrimitive.UInt16 => ushort.MaxValue,
                    IRPrimitive.Int32 => -1,
                    IRPrimitive.UInt32 => uint.MaxValue,
                    IRPrimitive.Int64 => -1L,
                    IRPrimitive.UInt64 => ulong.MaxValue,
                    IRPrimitive.Single => float.NaN,
                    _ => (object)double.NaN
                });

            default:
                Report(UnsupportedId, $"'{reference.Property.ToDisplayString()}' is not a member of CS2X.Numeric<T> that CS2X knows.", _currentLocation);
                return new IRDefault(TypeOf(reference.Type));
        }
    }

    /// <summary>A call of a method of CS2X.Numeric&lt;T&gt;: the operator of the type of this copy of the method. Null for every other call.</summary>
    private IRExpression? LowerNumericCall(IInvocationOperation invocation, IMethodSymbol target)
    {
        if (!target.IsStatic || NumericArgument(target.ContainingType) is not { } argument) return null;
        string member = target.Name;
        IRType result = GetType(target.ReturnType);
        if (NumericType(argument, member) is not { } type) return new IRDefault(result);

        // The arguments in the order of the parameters, which is the order C# evaluates them in here.
        var operands = new IRExpression[invocation.Arguments.Length];
        foreach (IArgumentOperation operand in invocation.Arguments)
        {
            int index = operand.Parameter?.Ordinal ?? 0;
            operands[index] = Coerce(Expr(operand.Value), GetType(target.Parameters[index].Type));
        }

        IRType computed = ComputedIn(type);
        IRExpression Operand(int index) => Coerce(operands[index], computed);
        IRExpression Binary(IRBinaryOperator op) => InRange(new IRBinary(computed, op, Operand(0), Operand(1)), type);
        IRExpression Compare(IRBinaryOperator op) => new IRBinary(BooleanType, op, Operand(0), Operand(1));
        bool isUnsigned = type.ScalarPrimitive is IRPrimitive.Byte or IRPrimitive.UInt16 or IRPrimitive.UInt32 or IRPrimitive.UInt64;

        switch (member)
        {
            case "Add" when operands.Length == 2: return Binary(IRBinaryOperator.Add);
            case "Subtract" when operands.Length == 2: return Binary(IRBinaryOperator.Subtract);
            case "Multiply" when operands.Length == 2: return Binary(IRBinaryOperator.Multiply);
            case "Divide" when operands.Length == 2: return Binary(IRBinaryOperator.Divide);

            case "Negate" when operands.Length == 1:
                return isUnsigned
                    ? InRange(new IRBinary(computed, IRBinaryOperator.Subtract, new IRLiteral(computed, 0), Operand(0)), type)
                    : InRange(new IRUnary(computed, IRUnaryOperator.Negate, Operand(0)), type);

            case "And" or "Or" or "Xor" when operands.Length == 2:
            case "Not" when operands.Length == 1:
                if (type.IsFloatingPoint)
                {
                    Report(UnsupportedId, $"'CS2X.Numeric<{argument.ToDisplayString()}>.{member}': a '{argument.ToDisplayString()}' has no operators on its bits. '&', '|', '^' and '~' of a vector of float or double elements are not available for this target.", _currentLocation);
                    return new IRDefault(result);
                }
                return member switch
                {
                    // The bits of two values of the type are a value of the type: nothing wraps around.
                    "And" => Convert(new IRBinary(computed, IRBinaryOperator.BitwiseAnd, Operand(0), Operand(1)), type, isExplicit: true),
                    "Or" => Convert(new IRBinary(computed, IRBinaryOperator.BitwiseOr, Operand(0), Operand(1)), type, isExplicit: true),
                    "Xor" => Convert(new IRBinary(computed, IRBinaryOperator.ExclusiveOr, Operand(0), Operand(1)), type, isExplicit: true),
                    _ => InRange(new IRUnary(computed, IRUnaryOperator.BitwiseNot, Operand(0)), type)
                };

            case "Equal" when operands.Length == 2: return Compare(IRBinaryOperator.Equal);
            case "Less" when operands.Length == 2: return Compare(IRBinaryOperator.LessThan);
            case "LessOrEqual" when operands.Length == 2: return Compare(IRBinaryOperator.LessThanOrEqual);

            case "ToDouble" when operands.Length == 1:
                return Coerce(operands[0], result);

            case "FromDouble" or "FromInt32" when operands.Length == 1:
                // "(T)value" is a cast a program writes, and gives a value of the type on every target.
                return WrittenCast(Convert(operands[0], type, isExplicit: true), operands[0], type, keepSameType: true);

            default:
                Report(UnsupportedId, $"'{target.ToDisplayString()}' is not a member of CS2X.Numeric<T> that CS2X knows.", _currentLocation);
                return new IRDefault(result);
        }
    }
}

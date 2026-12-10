using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace CS2X.IntermediateSyntax.Loading;

/// <summary>
/// Tuples and deconstruction.
///
/// A C# tuple type is System.ValueTuple&lt;...&gt; of the core library, so in IntermediateSyntax a
/// tuple is an ordinary struct (<see cref="IRTypeKind.Struct"/>) with the fields Item1, Item2, ...
/// and nothing about tuples is left for an emitter to know:
///  - the element names are only C#'s: "(int a, int b)" and "(int, int)" are one type, and "t.a" is
///    the field Item1;
///  - a tuple written in source, "(x, y)", assigns the fields of a temporary. No constructor is
///    called and nothing is allocated;
///  - deconstruction, "var (a, b) = t" and "(a, b) = (b, a)", is plain assignments, with
///    temporaries where C#'s order of evaluation needs them;
///  - == and != compare the elements.
/// </summary>
public sealed partial class RoslynLoader
{
    // ---------------------------------------------------------------------------------------------
    // Tuple types
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// The type without tuple element names, anywhere in it; the type itself when it has none.
    /// Roslyn tells "(int a, int b)" from "(int, int)", and the loader must not: its tables of
    /// types, methods and fields are keyed by symbol.
    /// </summary>
    private ITypeSymbol StripTupleNames(ITypeSymbol type)
    {
        switch (type)
        {
            case IArrayTypeSymbol array:
                {
                    ITypeSymbol element = StripTupleNames(array.ElementType);
                    return ReferenceEquals(element, array.ElementType) ? type : _main.CreateArrayTypeSymbol(element, array.Rank);
                }

            case INamedTypeSymbol named:
                {
                    INamedTypeSymbol result = named.IsTupleType && named.TupleUnderlyingType is { } underlying ? underlying : named;

                    INamedTypeSymbol? container = result.ContainingType;
                    INamedTypeSymbol? plainContainer = container != null ? (INamedTypeSymbol)StripTupleNames(container) : null;
                    bool containerChanged = !ReferenceEquals(container, plainContainer);

                    ImmutableArray<ITypeSymbol> arguments = result.TypeArguments;
                    ITypeSymbol[]? plainArguments = null;
                    for (int i = 0; i < arguments.Length; i++)
                    {
                        ITypeSymbol plain = StripTupleNames(arguments[i]);
                        if (ReferenceEquals(plain, arguments[i])) continue;
                        plainArguments ??= arguments.ToArray();
                        plainArguments[i] = plain;
                    }
                    if (!containerChanged && plainArguments == null) return result;

                    INamedTypeSymbol definition = containerChanged
                        ? plainContainer!.GetTypeMembers(result.Name, result.Arity).First(member => SymbolComparer.Equals(member.OriginalDefinition, result.OriginalDefinition))
                        : result.ConstructedFrom;
                    return result.Arity == 0 ? definition : definition.Construct(plainArguments ?? arguments.ToArray());
                }

            default:
                return type;
        }
    }

    /// <summary>The method without tuple element names in its containing type and type arguments; the method itself when there are none.</summary>
    private IMethodSymbol StripTupleNames(IMethodSymbol method)
    {
        if (method.MethodKind == MethodKind.LocalFunction || method.ContainingType == null) return method;

        var container = (INamedTypeSymbol)StripTupleNames(method.ContainingType);
        bool containerChanged = !ReferenceEquals(container, method.ContainingType);

        ITypeSymbol[]? plainArguments = null;
        if (method.IsGenericMethod)
        {
            ImmutableArray<ITypeSymbol> arguments = method.TypeArguments;
            for (int i = 0; i < arguments.Length; i++)
            {
                ITypeSymbol plain = StripTupleNames(arguments[i]);
                if (ReferenceEquals(plain, arguments[i])) continue;
                plainArguments ??= arguments.ToArray();
                plainArguments[i] = plain;
            }
        }
        if (!containerChanged && plainArguments == null) return method;

        IMethodSymbol result = containerChanged ? FindMember(container, method) : method.ConstructedFrom;
        return method.IsGenericMethod ? result.Construct(plainArguments ?? method.TypeArguments.ToArray()) : result;
    }

    /// <summary>The field Item1, Item2, ... of a tuple type (without names) that an element of the tuple is, whatever C# calls it.</summary>
    private static IFieldSymbol? TupleField(INamedTypeSymbol tupleType, IFieldSymbol element)
    {
        string name = (element.CorrespondingTupleField ?? element).Name;
        foreach (IFieldSymbol candidate in tupleType.GetMembers(name).OfType<IFieldSymbol>())
        {
            if (!candidate.IsStatic) return candidate;
        }
        return null;
    }

    /// <summary>The fields Item1, Item2, ... of a tuple type in order, or null when the type is not a tuple.</summary>
    private IReadOnlyList<IRField>? TupleFields(IRType type)
    {
        if (type.Kind != IRTypeKind.Struct || type.Symbol is not INamedTypeSymbol { IsTupleType: true } symbol) return null;
        SetUp(type);

        int count = symbol.TupleElements.Length;
        var fields = new IRField[count];
        for (int i = 0; i < count; i++)
        {
            string name = "Item" + (i + 1);
            IRField? field = type.Fields.FirstOrDefault(candidate => candidate.Name == name);
            if (field == null)
            {
                // C# nests the elements after the seventh in an eighth field; the core library has no such type.
                Unsupported("A tuple of more than seven elements");
                return null;
            }
            fields[i] = field;
        }
        return fields;
    }

    // ---------------------------------------------------------------------------------------------
    // Tuple values
    // ---------------------------------------------------------------------------------------------

    /// <summary>A tuple written in source: "(x, y)".</summary>
    private IRExpression LowerTuple(ITupleOperation tuple)
    {
        IRType type = TypeOf(tuple.Type ?? tuple.NaturalType);
        IReadOnlyList<IRField>? fields = TupleFields(type);
        if (fields == null || fields.Count != tuple.Elements.Length)
        {
            Unsupported("This tuple");
            return new IRDefault(type);
        }

        var values = new IRExpression[fields.Count];
        for (int i = 0; i < values.Length; i++) values[i] = Expr(tuple.Elements[i]);
        return MakeTuple(type, fields, values, new List<IRExpression>(), isExplicit: false);
    }

    /// <summary>
    /// A tuple value made of the given element values, which are evaluated in order. The fields of
    /// a temporary are assigned, so the result does not alias anything the values read.
    /// </summary>
    private IRExpression MakeTuple(IRType type, IReadOnlyList<IRField> fields, IReadOnlyList<IRExpression> values, List<IRExpression> effects, bool isExplicit)
    {
        var temporary = new IRLocalReference(NewTemporary(type));
        for (int i = 0; i < fields.Count; i++)
        {
            effects.Add(new IRAssignment(new IRFieldAccess(temporary, fields[i]), Convert(values[i], fields[i].Type, isExplicit)));
        }
        return new IRSequence(effects, temporary);
    }

    /// <summary>
    /// A tuple value that can be read more than once: the value itself when that is safe, else a
    /// temporary that holds it. A tuple that was just made already is one.
    /// </summary>
    private IRExpression StabilizeTuple(IRExpression value, List<IRExpression> effects)
    {
        if (value is IRSequence { Value: IRLocalReference { Local.IsTemporary: true } made } sequence)
        {
            effects.AddRange(sequence.Effects);
            return made;
        }
        return Stabilize(value, effects);
    }

    /// <summary>Converts a tuple to another tuple type, element by element. Null when the two are not tuples of the same length.</summary>
    private IRExpression? ConvertTuple(IRExpression expression, IRType target, bool isExplicit)
    {
        IReadOnlyList<IRField>? sourceFields = TupleFields(expression.Type);
        IReadOnlyList<IRField>? targetFields = sourceFields != null ? TupleFields(target) : null;
        if (sourceFields == null || targetFields == null || sourceFields.Count != targetFields.Count) return null;

        var effects = new List<IRExpression>();
        IRExpression stable = StabilizeTuple(expression, effects);
        var values = new IRExpression[sourceFields.Count];
        for (int i = 0; i < values.Length; i++) values[i] = new IRFieldAccess(stable, sourceFields[i]);
        return MakeTuple(target, targetFields, values, effects, isExplicit);
    }

    // ---------------------------------------------------------------------------------------------
    // == and != on tuples
    // ---------------------------------------------------------------------------------------------

    private IRExpression LowerTupleComparison(ITupleBinaryOperation operation)
    {
        bool isEquality = operation.OperatorKind == BinaryOperatorKind.Equals;
        if (!isEquality && operation.OperatorKind != BinaryOperatorKind.NotEquals)
        {
            Unsupported($"Operator '{operation.OperatorKind}' on tuples");
            return new IRLiteral(BooleanType, false);
        }

        // C# evaluates both tuples completely, and then compares the elements from the left
        // until one pair decides the result.
        var effects = new List<IRExpression>();
        IRExpression left = StabilizeTuple(Expr(operation.LeftOperand), effects);
        IRExpression right = StabilizeTuple(Expr(operation.RightOperand), effects);
        return Sequence(effects, CompareTuples(left, right, isEquality));
    }

    private IRExpression CompareTuples(IRExpression left, IRExpression right, bool isEquality)
    {
        IReadOnlyList<IRField>? leftFields = TupleFields(left.Type);
        IReadOnlyList<IRField>? rightFields = TupleFields(right.Type);
        if (leftFields == null || rightFields == null || leftFields.Count != rightFields.Count)
        {
            Unsupported($"Comparing '{left.Type.FullName}' with '{right.Type.FullName}'");
            return new IRLiteral(BooleanType, false);
        }

        IRExpression? result = null;
        for (int i = 0; i < leftFields.Count; i++)
        {
            IRExpression element = CompareTupleElements(new IRFieldAccess(left, leftFields[i]), new IRFieldAccess(right, rightFields[i]), isEquality);
            result = result == null
                ? element
                : new IRBinary(BooleanType, isEquality ? IRBinaryOperator.LogicalAnd : IRBinaryOperator.LogicalOr, result, element);
        }
        return result ?? new IRLiteral(BooleanType, isEquality);
    }

    private IRExpression CompareTupleElements(IRExpression left, IRExpression right, bool isEquality)
    {
        IRBinaryOperator op = isEquality ? IRBinaryOperator.Equal : IRBinaryOperator.NotEqual;

        if (TupleFields(left.Type) != null && TupleFields(right.Type) != null) return CompareTuples(left, right, isEquality);

        if (ReferenceEquals(left.Type, right.Type))
        {
            if (left.Type.IsScalar) return new IRBinary(BooleanType, op, left, right);

            if (ReferenceEquals(left.Type, _program.StringType))
            {
                IRExpression equal = StringEquals(left, right, BooleanType);
                return isEquality ? equal : new IRUnary(BooleanType, IRUnaryOperator.LogicalNot, equal);
            }

            // The operator the element type declares, as C# uses for each pair of elements.
            IMethodSymbol? declared = FindComparisonOperator(left.Type.Symbol as ITypeSymbol, isEquality ? "op_Equality" : "op_Inequality");
            if (declared != null) return new IRCall(GetMethod(declared), null, new[] { left, right }, false);
            if (left.Type.IsReferenceType) return new IRBinary(BooleanType, op, left, right);
        }
        else if (left.Type.IsReferenceType && right.Type.IsReferenceType)
        {
            return new IRBinary(BooleanType, op, Coerce(left, _program.ObjectType!), Coerce(right, _program.ObjectType!));
        }

        Unsupported($"Comparing tuple elements of type '{left.Type.FullName}' and '{right.Type.FullName}' (convert one tuple to the type of the other first)");
        return new IRLiteral(BooleanType, false);
    }

    private static IMethodSymbol? FindComparisonOperator(ITypeSymbol? type, string name)
    {
        for (ITypeSymbol? current = type; current != null; current = current.BaseType)
        {
            foreach (IMethodSymbol candidate in current.GetMembers(name).OfType<IMethodSymbol>())
            {
                if (candidate.IsStatic && candidate.Parameters.Length == 2
                    && SymbolComparer.Equals(candidate.Parameters[0].Type, current)
                    && SymbolComparer.Equals(candidate.Parameters[1].Type, current)
                    && candidate.ReturnType.SpecialType == SpecialType.System_Boolean)
                {
                    return candidate;
                }
            }
        }
        return null;
    }

    // ---------------------------------------------------------------------------------------------
    // Deconstruction
    // ---------------------------------------------------------------------------------------------

    /// <summary>The left side of a deconstruction: a variable to assign, a discard, or nested targets.</summary>
    private sealed class DeconstructionTarget
    {
        /// <summary>Where the value goes; null for a discard and for nested targets.</summary>
        public IRExpression? Storage;

        public List<DeconstructionTarget>? Nested;
    }

    /// <summary>
    /// Reads the left side of a deconstruction. A target that is not a new variable is made safe
    /// to assign later (<paramref name="effects"/> evaluates what it is made of now, as C# does
    /// before the right side), and clears <paramref name="onlyNewVariables"/>.
    /// </summary>
    private DeconstructionTarget DeconstructionTargetOf(IOperation operation, bool isDeclaration, List<IRExpression> effects, ref bool onlyNewVariables)
    {
        switch (operation)
        {
            case IDeclarationExpressionOperation declaration:
                return DeconstructionTargetOf(declaration.Expression, true, effects, ref onlyNewVariables);

            case IParenthesizedOperation parenthesized:
                return DeconstructionTargetOf(parenthesized.Operand, isDeclaration, effects, ref onlyNewVariables);

            case ITupleOperation tuple:
                {
                    var target = new DeconstructionTarget { Nested = new List<DeconstructionTarget>() };
                    foreach (IOperation element in tuple.Elements)
                    {
                        target.Nested.Add(DeconstructionTargetOf(element, isDeclaration, effects, ref onlyNewVariables));
                    }
                    return target;
                }

            case IDiscardOperation:
                return new DeconstructionTarget();

            case ILocalReferenceOperation local when isDeclaration || local.IsDeclaration:
                return new DeconstructionTarget { Storage = LocalStorage(local.Local) };

            default:
                onlyNewVariables = false;
                if (IsAccessorProperty(operation, out _))
                {
                    Unsupported("Deconstruction into a property with accessors or an indexer", operation.Syntax);
                    return new DeconstructionTarget();
                }
                return new DeconstructionTarget { Storage = StabilizeStorage(Expr(operation), effects) };
        }
    }

    private IRExpression LowerDeconstruction(IDeconstructionAssignmentOperation operation)
    {
        if (!IsResultUnused(operation))
        {
            Unsupported("Using the value of a deconstruction");
            return new IRDefault(TypeOf(operation.Type));
        }

        var effects = new List<IRExpression>();
        bool onlyNewVariables = true;
        DeconstructionTarget target = DeconstructionTargetOf(operation.Target, false, effects, ref onlyNewVariables);

        // New variables cannot be read by the right side, so each is assigned as its value is
        // evaluated. Otherwise C# evaluates the whole right side before it assigns anything:
        // "(a, b) = (b, a)" swaps.
        List<IRExpression> assignments = onlyNewVariables ? effects : new List<IRExpression>();
        Deconstruct(target, operation.Value, onlyNewVariables, effects, assignments);
        if (!onlyNewVariables) effects.AddRange(assignments);

        return new IRSequence(effects, new IRLiteral(Int32Type, 0));
    }

    /// <summary>Deconstructs the value of an operation, taking a tuple written in source apart element by element without making it.</summary>
    private void Deconstruct(DeconstructionTarget target, IOperation value, bool direct, List<IRExpression> effects, List<IRExpression> assignments)
    {
        while (true)
        {
            if (value is IParenthesizedOperation parenthesized) value = parenthesized.Operand;
            else if (value is IConversionOperation { OperatorMethod: null, Operand: ITupleOperation } conversion && target.Nested != null) value = conversion.Operand;
            else break;
        }

        if (target.Nested != null && value is ITupleOperation tuple && tuple.Elements.Length == target.Nested.Count)
        {
            for (int i = 0; i < target.Nested.Count; i++) Deconstruct(target.Nested[i], tuple.Elements[i], direct, effects, assignments);
            return;
        }

        Location? saved = _currentLocation;
        _currentLocation = value.Syntax.GetLocation();
        DeconstructValue(target, Expr(value), isStable: false, direct, effects, assignments);
        _currentLocation = saved;
    }

    /// <summary>
    /// Assigns a value to a target, or its elements to the nested targets. <paramref name="isStable"/>
    /// says that the value is an element of a tuple that is already held and can be read at any time.
    /// </summary>
    private void DeconstructValue(DeconstructionTarget target, IRExpression value, bool isStable, bool direct, List<IRExpression> effects, List<IRExpression> assignments)
    {
        if (target.Nested == null)
        {
            if (target.Storage == null)
            {
                // A discard: the value is evaluated for what it does, and dropped.
                if (!isStable && IRAnalysis.HasSideEffects(value)) effects.Add(value);
                return;
            }

            IRExpression converted = Coerce(value, target.Storage.Type);
            if (!direct && !isStable && !IRAnalysis.IsConstant(converted))
            {
                var held = new IRLocalReference(NewTemporary(converted.Type));
                effects.Add(new IRAssignment(held, converted));
                converted = held;
            }
            assignments.Add(new IRAssignment(target.Storage, converted));
            return;
        }

        IReadOnlyList<IRField>? fields = TupleFields(value.Type);
        if (fields == null || fields.Count != target.Nested.Count)
        {
            Unsupported($"Deconstruction of a value of type '{value.Type.FullName}' (only a tuple of as many elements can be deconstructed; a Deconstruct method is not used)");
            return;
        }

        if (!isStable)
        {
            if (direct)
            {
                value = StabilizeTuple(value, effects);
            }
            else if (!IRAnalysis.IsConstant(value))
            {
                // What is assigned may be part of the value: "(t.Item2, t.Item1) = t" reads the old t.
                IRExpression made = value is IRSequence ? StabilizeTuple(value, effects) : value;
                if (ReferenceEquals(made, value))
                {
                    var held = new IRLocalReference(NewTemporary(value.Type));
                    effects.Add(new IRAssignment(held, value));
                    made = held;
                }
                value = made;
            }
        }

        for (int i = 0; i < fields.Count; i++)
        {
            DeconstructValue(target.Nested[i], new IRFieldAccess(value, fields[i]), isStable: true, direct, effects, assignments);
        }
    }
}

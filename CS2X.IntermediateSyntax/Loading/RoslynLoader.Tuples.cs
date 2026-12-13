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
///    temporaries where C#'s order of evaluation needs them, and where its value is used
///    ("x = (a, b) = t") a tuple made of the values that were written;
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
        for (int i = 0; i < values.Length; i++)
        {
            values[i] = new IRFieldAccess(stable, sourceFields[i]);

            // An element that is or becomes a nullable value: the types of C# say what is boxed.
            ITypeSymbol? from = TupleElementSymbol(expression.Type, i);
            ITypeSymbol? to = TupleElementSymbol(target, i);
            if (to != null && (NullableUnderlying(from) != null || NullableUnderlying(to) != null))
            {
                values[i] = ConvertNullable(values[i], from, to, isExplicit);
            }
        }
        return MakeTuple(target, targetFields, values, effects, isExplicit);
    }

    /// <summary>The type C# gives an element of a tuple type, which tells "int?" from object.</summary>
    private static ITypeSymbol? TupleElementSymbol(IRType type, int index)
    {
        return type.Symbol is INamedTypeSymbol { IsTupleType: true } symbol && index < symbol.TupleElements.Length ? symbol.TupleElements[index].Type : null;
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
            IRExpression element = CompareTupleElements(
                new IRFieldAccess(left, leftFields[i]), new IRFieldAccess(right, rightFields[i]), isEquality,
                TupleElementSymbol(left.Type, i), TupleElementSymbol(right.Type, i));
            result = result == null
                ? element
                : new IRBinary(BooleanType, isEquality ? IRBinaryOperator.LogicalAnd : IRBinaryOperator.LogicalOr, result, element);
        }
        return result ?? new IRLiteral(BooleanType, isEquality);
    }

    private IRExpression CompareTupleElements(IRExpression left, IRExpression right, bool isEquality, ITypeSymbol? leftSymbol = null, ITypeSymbol? rightSymbol = null)
    {
        IRBinaryOperator op = isEquality ? IRBinaryOperator.Equal : IRBinaryOperator.NotEqual;

        // Elements that are nullable values: equal when neither has a value, or both have the same one.
        ITypeSymbol? leftValue = NullableUnderlying(leftSymbol);
        ITypeSymbol? rightValue = NullableUnderlying(rightSymbol);
        if (leftValue != null || rightValue != null)
        {
            Lifted Element(IRExpression element, ITypeSymbol? underlying)
            {
                return underlying == null
                    ? new Lifted { Value = element }
                    : new Lifted { Test = HasValue(element), Value = UnboxValue(Repeat(element), underlying), Box = element };
            }
            return LiftedEquality(
                Element(left, leftValue), Element(right, rightValue), isEquality,
                (leftElement, rightElement) => CompareTupleElements(leftElement, rightElement, isEquality));
        }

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

    /// <summary>The left side of a deconstruction: a target to write, a discard, or nested targets.</summary>
    private sealed class DeconstructionTarget
    {
        /// <summary>The type of the target; null for a discard and for nested targets.</summary>
        public IRType? Type;

        /// <summary>
        /// The type of the target as C# has it, which says what its IntermediateSyntax type does
        /// not: that it is a nullable value type, and of what (see RoslynLoader.Nullables.cs).
        /// </summary>
        public ITypeSymbol? Symbol;

        /// <summary>The position of the target among the targets that are written, from the left.</summary>
        public int Index;

        /// <summary>The write of a value to the target in the direct form: an assignment, or the call of a set accessor.</summary>
        public Func<IRExpression, IRExpression>? Write;

        /// <summary>
        /// Makes <see cref="WriteLowered"/>, with what the target is found with held by the given
        /// holder. Null for a target that is found with nothing (a variable).
        /// </summary>
        public Action<Holder>? Lower;

        /// <summary>The same write in the lowered form. It is <see cref="Write"/> for a target that is found with nothing.</summary>
        public Func<IRExpression, IRExpression>? WriteLowered;

        public List<DeconstructionTarget>? Nested;

        /// <summary>
        /// Where the value of the deconstruction is used (<see cref="DeconstructionParts.KeepsValues"/>):
        /// the value that was written to the target, or that a discard dropped, as something that
        /// can be read again after the writes (a constant, a temporary, an element of a tuple
        /// that a temporary holds).
        /// </summary>
        public IRExpression? Value;
    }

    /// <summary>What the targets of the deconstruction being lowered are, for its two forms (<see cref="IRDeconstruction"/>).</summary>
    private sealed class DeconstructionParts
    {
        /// <summary>The targets that are written, from the left.</summary>
        public readonly List<DeconstructionTarget> Targets = new();

        /// <summary>What they are found with, in the order of C#.</summary>
        public readonly List<IRDeconstruction.Part> Parts = new();

        /// <summary>The values that are written, each with its target, in the order they are written.</summary>
        public readonly List<(DeconstructionTarget Target, IRExpression Value)> Written = new();

        /// <summary>True when the value of the deconstruction is used: every value is kept, the one of a discard too.</summary>
        public bool KeepsValues;
    }

    private void AddStorageParts(IRExpression storage, int target, DeconstructionParts parts)
    {
        var operands = new List<IRExpression>();
        IRWrittenArgument.AddStorageOperands(storage, operands);
        foreach (IRExpression operand in operands)
        {
            // What StabilizeStorage leaves where it is: a static field is never copied to a temporary.
            bool isInPlace = IRAnalysis.IsRepeatable(operand) || operand is IRFieldAccess { Instance: null };
            parts.Parts.Add(new IRDeconstruction.Part(operand, target, isInPlace));
        }
    }

    /// <summary>
    /// Reads the left side of a deconstruction. A target that is not a new variable is made safe
    /// to write later: <paramref name="effects"/> evaluates now, as C# does before the right side,
    /// what it is found with and cannot be evaluated twice, and the rest stays where it is (the
    /// direct form). It clears <paramref name="onlyNewVariables"/>.
    /// </summary>
    private DeconstructionTarget DeconstructionTargetOf(IOperation operation, bool isDeclaration, List<IRExpression> effects, DeconstructionParts parts, ref bool onlyNewVariables)
    {
        switch (operation)
        {
            case IDeclarationExpressionOperation declaration:
                return DeconstructionTargetOf(declaration.Expression, true, effects, parts, ref onlyNewVariables);

            case IParenthesizedOperation parenthesized:
                return DeconstructionTargetOf(parenthesized.Operand, isDeclaration, effects, parts, ref onlyNewVariables);

            case ITupleOperation tuple:
                {
                    var target = new DeconstructionTarget { Nested = new List<DeconstructionTarget>() };
                    foreach (IOperation element in tuple.Elements)
                    {
                        target.Nested.Add(DeconstructionTargetOf(element, isDeclaration, effects, parts, ref onlyNewVariables));
                    }
                    return target;
                }

            case IDiscardOperation:
                return new DeconstructionTarget();

            case ILocalReferenceOperation local when isDeclaration || local.IsDeclaration:
                return Typed(StorageTarget(LocalStorage(local.Local), effects, parts));

            default:
                onlyNewVariables = false;
                if (IsAccessorProperty(operation, out IPropertyReferenceOperation property)) return Typed(AccessorTarget(property, effects, parts));
                return Typed(StorageTarget(Expr(operation), effects, parts));
        }

        DeconstructionTarget Typed(DeconstructionTarget target)
        {
            target.Symbol = SymbolOf(operation);
            return target;
        }
    }

    /// <summary>A target that is storage: a variable, a field, an array element.</summary>
    private DeconstructionTarget StorageTarget(IRExpression storage, List<IRExpression> effects, DeconstructionParts parts)
    {
        var target = new DeconstructionTarget { Type = storage.Type, Index = parts.Targets.Count };
        parts.Targets.Add(target);

        IRExpression direct = StabilizeStorage(storage, effects);
        target.Write = value => new IRAssignment(direct, value);
        target.WriteLowered = target.Write;

        int count = parts.Parts.Count;
        AddStorageParts(storage, target.Index, parts);
        if (parts.Parts.Count > count)
        {
            target.Lower = held =>
            {
                IRExpression lowered = held.Storage(storage);
                target.WriteLowered = value => new IRAssignment(lowered, value);
            };
        }
        return target;
    }

    /// <summary>A target that is an indexer or a property with accessors: it is written by a call of its set accessor.</summary>
    private DeconstructionTarget AccessorTarget(IPropertyReferenceOperation reference, List<IRExpression> effects, DeconstructionParts parts)
    {
        IPropertySymbol property = ResolveProperty(reference, out IRExpression? instance);
        if (property.SetMethod == null)
        {
            Unsupported($"Writing property '{property.Name}'");
            return new DeconstructionTarget();
        }

        var target = new DeconstructionTarget { Type = GetType(property.Type), Index = parts.Targets.Count };
        parts.Targets.Add(target);

        IRExpression[] arguments = LowerIndexArguments(property, reference.Arguments, out _, out int[] written);
        bool isVirtual = !IsBaseAccess(reference.Instance);
        bool receiverIsStorage = instance != null && instance.Type.IsValueType && IsStorage(instance);

        IRExpression Set(IRExpression? receiver, IRExpression[] indexArguments, IRExpression value)
        {
            var setterArguments = new IRExpression[indexArguments.Length + 1];
            indexArguments.CopyTo(setterArguments, 0);
            setterArguments[indexArguments.Length] = value;
            return MakeCall(property.SetMethod!, receiver, setterArguments, ImmutableArray<ITypeSymbol>.Empty, isVirtual);
        }

        // The direct form: the receiver and the index arguments that cannot be evaluated twice go
        // into temporaries now, in the order they are written, and the others stay where they are
        // for the set call to read.
        IRExpression? directInstance = instance == null ? null
            : instance.Type.IsValueType ? StabilizeStorage(instance, effects) : Stabilize(instance, effects);
        if (instance != null)
        {
            if (receiverIsStorage) AddStorageParts(instance, target.Index, parts);
            else parts.Parts.Add(new IRDeconstruction.Part(instance, target.Index, IRAnalysis.IsRepeatable(instance)));
        }
        var directArguments = (IRExpression[])arguments.Clone();
        foreach (int position in written)
        {
            directArguments[position] = Stabilize(arguments[position], effects);
            parts.Parts.Add(new IRDeconstruction.Part(arguments[position], target.Index, ReferenceEquals(directArguments[position], arguments[position])));
        }
        target.Write = value => Set(directInstance, directArguments, value);

        // The lowered form: the receiver, then the arguments as they are written, each in a local
        // unless nothing in the deconstruction can change it.
        target.Lower = held =>
        {
            IRExpression? loweredInstance = instance == null ? null : receiverIsStorage ? held.Storage(instance) : held.Value(instance);
            var loweredArguments = (IRExpression[])arguments.Clone();
            foreach (int position in written) loweredArguments[position] = held.Value(arguments[position]);
            target.WriteLowered = value => Set(loweredInstance, loweredArguments, value);
        };
        return target;
    }

    /// <summary>
    /// A deconstruction. Into variables only it has one form. Into anything that is found with
    /// something it is an <see cref="IRDeconstruction"/>: the direct form is what is returned and
    /// stays in the body, and the lowered form, with what the targets are found with separated into
    /// locals in the order of C#, is built next to it for an emitter to take or leave. Nothing is
    /// decided here.
    ///
    /// The value of a deconstruction ("x = (a, b) = t;", "F((a, b) = (b, a))") is a tuple of the
    /// type of the targets, made of the values that were written: each as it was converted for
    /// its target, and for a discard the value it dropped. No target is read again for it, so it
    /// is what was written whatever a set accessor or another thread does to the target. Where
    /// it is used every value is held until the writes are done (a constant stays one), and the
    /// tuple is made after them, in both forms alike. No emitter is asked anything for it.
    /// </summary>
    private IRExpression LowerDeconstruction(IDeconstructionAssignmentOperation operation)
    {
        var effects = new List<IRExpression>();
        var parts = new DeconstructionParts { KeepsValues = !IsResultUnused(operation) };
        bool onlyNewVariables = true;
        DeconstructionTarget target = DeconstructionTargetOf(operation.Target, false, effects, parts, ref onlyNewVariables);
        int partEffects = effects.Count;
        // C# declares no variable in a deconstruction whose value is used, so only discards are left here.
        if (parts.KeepsValues) onlyNewVariables = false;

        // New variables cannot be read by the right side, so each is assigned as its value is
        // evaluated. Otherwise C# evaluates the whole right side before it assigns anything:
        // "(a, b) = (b, a)" swaps.
        List<IRExpression> assignments = onlyNewVariables ? effects : new List<IRExpression>();
        Deconstruct(target, operation.Value, onlyNewVariables, effects, assignments, parts);
        List<IRExpression> values = effects.GetRange(partEffects, effects.Count - partEffects);
        if (!onlyNewVariables) effects.AddRange(assignments);

        // What the deconstruction gives: nothing anyone reads, or the tuple of what was written,
        // which is made after the writes.
        var made = new List<IRExpression>();
        IRExpression result = parts.KeepsValues ? DeconstructedValue(target, TypeOf(operation.Type), made) : new IRLiteral(Int32Type, 0);
        effects.AddRange(made);

        var direct = new IRSequence(effects, result);
        if (onlyNewVariables || parts.Parts.Count == 0 || assignments.Count != parts.Targets.Count) return direct;

        // The lowered form: what the targets are found with, in the order of C#, each in a local
        // unless nothing the deconstruction evaluates or writes can change it; then the same
        // values and the same writes.
        var others = new List<IRExpression>(parts.Parts.Select(part => part.Expression));
        others.AddRange(values);
        others.AddRange(assignments);
        var held = new Holder(this, others, isPart: true);
        foreach (DeconstructionTarget written in parts.Targets) written.Lower?.Invoke(held);

        IRExpression lowered = direct;
        if (held.Effects.Count > 0)
        {
            var loweredEffects = new List<IRExpression>(held.Effects);
            loweredEffects.AddRange(values);
            foreach ((DeconstructionTarget written, IRExpression value) in parts.Written) loweredEffects.Add(written.WriteLowered!(value));
            loweredEffects.AddRange(made);
            lowered = new IRSequence(loweredEffects, result);
        }

        // The writes by target: a tuple written in source is written in the order of the targets.
        var writes = new IRExpression[parts.Targets.Count];
        for (int i = 0; i < parts.Written.Count; i++) writes[parts.Written[i].Target.Index] = assignments[i];

        var offer = new IRDeconstruction(_ctx.Method, direct, lowered, held.Locals, parts.Parts, values, writes);
        direct.Lowering = offer;
        _ctx.Method.Deconstructions.Add(offer);
        return direct;
    }

    /// <summary>
    /// The value of a deconstruction: the values its targets kept (<see cref="DeconstructionTarget.Value"/>),
    /// read again, as a tuple of the given type, nested as the targets are. The fields of a
    /// temporary are assigned by <paramref name="effects"/>, which come after the writes.
    /// </summary>
    private IRExpression DeconstructedValue(DeconstructionTarget target, IRType type, List<IRExpression> effects)
    {
        if (target.Nested == null) return target.Value != null ? Repeat(target.Value) : new IRDefault(type);

        IReadOnlyList<IRField>? fields = TupleFields(type);
        if (fields == null || fields.Count != target.Nested.Count)
        {
            Unsupported("Using the value of this deconstruction");
            return new IRDefault(type);
        }

        var values = new IRExpression[fields.Count];
        for (int i = 0; i < values.Length; i++) values[i] = DeconstructedValue(target.Nested[i], fields[i].Type, effects);
        var tuple = (IRSequence)MakeTuple(type, fields, values, effects, isExplicit: false);
        return new IRLocalReference(((IRLocalReference)tuple.Value).Local);
    }

    /// <summary>Deconstructs the value of an operation, taking a tuple written in source apart element by element without making it.</summary>
    private void Deconstruct(DeconstructionTarget target, IOperation value, bool direct, List<IRExpression> effects, List<IRExpression> assignments, DeconstructionParts parts)
    {
        while (true)
        {
            if (value is IParenthesizedOperation parenthesized) value = parenthesized.Operand;
            else if (value is IConversionOperation { OperatorMethod: null, Operand: ITupleOperation } conversion && target.Nested != null) value = conversion.Operand;
            else break;
        }

        if (target.Nested != null && value is ITupleOperation tuple && tuple.Elements.Length == target.Nested.Count)
        {
            for (int i = 0; i < target.Nested.Count; i++) Deconstruct(target.Nested[i], tuple.Elements[i], direct, effects, assignments, parts);
            return;
        }

        Location? saved = _currentLocation;
        _currentLocation = value.Syntax.GetLocation();
        DeconstructValue(target, Expr(value), SymbolOf(value), isStable: false, direct, effects, assignments, parts);
        _currentLocation = saved;
    }

    /// <summary>
    /// Assigns a value to a target, or its elements to the nested targets. <paramref name="isStable"/>
    /// says that the value is an element of a tuple that is already held and can be read at any time.
    /// <paramref name="symbol"/> is the type of the value as C# has it, where that is known.
    /// </summary>
    private void DeconstructValue(DeconstructionTarget target, IRExpression value, ITypeSymbol? symbol, bool isStable, bool direct, List<IRExpression> effects, List<IRExpression> assignments, DeconstructionParts parts)
    {
        if (target.Nested == null)
        {
            if (target.Write == null)
            {
                if (parts.KeepsValues)
                {
                    // A discard whose value is part of the value of the deconstruction.
                    if (!isStable && !IRAnalysis.IsConstant(value))
                    {
                        var kept = new IRLocalReference(NewTemporary(value.Type));
                        effects.Add(new IRAssignment(kept, value));
                        value = kept;
                    }
                    target.Value = value;
                    return;
                }

                // A discard: the value is evaluated for what it does, and dropped.
                if (!isStable && IRAnalysis.HasSideEffects(value)) effects.Add(value);
                return;
            }

            // A nullable value type on either side is converted as one: "(long? a, int b) = (1, 2)".
            bool isNullable = target.Symbol != null && symbol != null && (NullableUnderlying(target.Symbol) != null || NullableUnderlying(symbol) != null);
            IRExpression converted = isNullable ? ConvertNullable(value, symbol, target.Symbol!, false) : Coerce(value, target.Type!);
            // An element of a held tuple is read when it is written. Where the value of the
            // deconstruction is used it is read again for that, so one that is converted in a
            // way that must happen once (a box, a tuple that is made) is held as well.
            bool isReadAgain = isStable && (!parts.KeepsValues || ReferenceEquals(converted, value)
                || converted is IRCast { Kind: IRCastKind.Numeric or IRCastKind.Upcast } cast && ReferenceEquals(cast.Operand, value));
            if (!direct && !isReadAgain && !IRAnalysis.IsConstant(converted))
            {
                var held = new IRLocalReference(NewTemporary(converted.Type));
                effects.Add(new IRAssignment(held, converted));
                converted = held;
            }
            assignments.Add(target.Write(converted));
            parts.Written.Add((target, converted));
            if (parts.KeepsValues) target.Value = converted;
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
            DeconstructValue(target.Nested[i], new IRFieldAccess(value, fields[i]), TupleElementSymbol(value.Type, i), isStable: true, direct, effects, assignments, parts);
        }
    }
}

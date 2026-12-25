using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace CS2X.IntermediateSyntax.Loading;

public sealed partial class RoslynLoader
{
    private IRType BooleanType => GetType(_main.GetSpecialType(SpecialType.System_Boolean));
    private IRType Int32Type => GetType(_main.GetSpecialType(SpecialType.System_Int32));
    private IRType VoidType => GetType(_main.GetSpecialType(SpecialType.System_Void));

    private IRExpression MakeLiteral(IRType type, object? value)
    {
        if (value == null) return type.IsReferenceType ? new IRLiteral(type, null) : new IRDefault(type);
        // A constant of a nullable value type ("int? limit = 5" as the default of a parameter).
        if (type.IsNullable) return MakeNullable(new IRLiteral(type.NullableUnderlying!, value), type);
        return new IRLiteral(type, value);
    }

    private IRExpression Expr(IOperation operation)
    {
        Location? saved = _currentLocation;
        _currentLocation = operation.Syntax.GetLocation();
        try
        {
            if (_throwTest != null && ReferenceEquals(_throwTest.Operation, operation)) return _throwTest.Value();
            if (operation.ConstantValue.HasValue)
            {
                if (operation.Type == null) return new IRLiteral(_program.ObjectType!, null);
                ITypeSymbol constantType = Substitute(operation.Type, _ctx.TypeMap);
                if (constantType.TypeKind != TypeKind.Interface && constantType.TypeKind != TypeKind.TypeParameter)
                {
                    IRExpression constant = MakeLiteral(GetType(constantType), operation.ConstantValue.Value);

                    // "wide + 1", "c - '0'": a constant C# converted by itself keeps the type it was written in.
                    if (constant is IRLiteral { Value: not null and not string } converted && converted.Type.Kind == IRTypeKind.Primitive
                        && operation is IConversionOperation { IsImplicit: true, Operand: { ConstantValue.HasValue: true, Type: { } writtenSymbol } }
                        && GetType(Substitute(writtenSymbol, _ctx.TypeMap)) is { Kind: IRTypeKind.Primitive } written && !ReferenceEquals(written, converted.Type))
                    {
                        converted.WrittenType = written;
                    }
                    return constant;
                }
            }
            return ExprCore(operation);
        }
        finally
        {
            _currentLocation = saved;
        }
    }

    private IRExpression ExprCore(IOperation operation)
    {
        switch (operation)
        {
            case ILiteralOperation literal:
                return MakeLiteral(TypeOf(literal.Type), literal.ConstantValue.Value);

            case ILocalReferenceOperation local:
                return LocalStorage(local.Local);

            case IParameterReferenceOperation parameter:
                return ParameterStorage(parameter.Parameter);

            case IInstanceReferenceOperation instance:
                if (instance.ReferenceKind == InstanceReferenceKind.ImplicitReceiver)
                {
                    if (_ctx.ImplicitReceivers.Count > 0) return _ctx.ImplicitReceivers.Peek()();
                    Unsupported("This initializer");
                    return new IRDefault(TypeOf(instance.Type));
                }
                return ThisReference();

            case IFieldReferenceOperation field:
                return new IRFieldAccess(
                    field.Instance != null ? Expr(field.Instance) : null,
                    GetField(Substitute(field.Field, _ctx.TypeMap)));

            case IPropertyReferenceOperation property:
                return LowerPropertyRead(property);

            case IArrayElementReferenceOperation element:
                if (element.Indices.Length != 1)
                {
                    Unsupported("Multi-dimensional arrays");
                    return new IRDefault(TypeOf(element.Type));
                }
                IRExpression array = Expr(element.ArrayReference);
                if (array.Type.Kind != IRTypeKind.Array)
                {
                    Unsupported("Indexing this value");
                    return new IRDefault(TypeOf(element.Type));
                }
                return new IRArrayElement(array, Convert(Expr(element.Indices[0]), Int32Type, isExplicit: true));

            case IInvocationOperation invocation:
                return LowerInvocation(invocation);

            case IObjectCreationOperation creation:
                return LowerObjectCreation(creation);

            case IArrayCreationOperation creation:
                return LowerArrayCreation(creation);

            case IBinaryOperation binary:
                return LowerBinary(binary);

            case IUnaryOperation unary:
                return LowerUnary(unary);

            case ISimpleAssignmentOperation assignment:
                return LowerAssignment(assignment);

            case ICompoundAssignmentOperation compound:
                return LowerCompoundAssignment(compound);

            case IIncrementOrDecrementOperation increment:
                return LowerIncrement(increment);

            case IConditionalOperation conditional:
                {
                    IRType type = TypeOf(conditional.Type);
                    if (conditional.WhenFalse == null)
                    {
                        Unsupported("This conditional expression");
                        return new IRDefault(type);
                    }
                    return new IRConditional(type, Expr(conditional.Condition), Coerce(Expr(conditional.WhenTrue), type), Coerce(Expr(conditional.WhenFalse), type));
                }

            case ICoalesceOperation coalesce:
                return LowerCoalesce(coalesce);

            case IConversionOperation conversion:
                return LowerConversion(conversion);

            case IIsTypeOperation isType:
                {
                    IRExpression operand = Expr(isType.ValueOperand);

                    // "x is int?" asks what "x is int" asks: whether there is a value of the type.
                    ITypeSymbol tested = Substitute(isType.TypeOperand, _ctx.TypeMap);
                    IRType target = GetType(NullableUnderlying(tested) ?? tested);
                    IRExpression result;
                    if (operand.Type.IsValueType)
                    {
                        // The type of a value is known where it is used: it is no object that could be
                        // of another type. What C# answers for "value is object" is known as well, and
                        // nothing is boxed for it: any value is one, and "T?" is one when it has a value.
                        IRType held = operand.Type.NullableUnderlying ?? operand.Type;
                        bool matches = tested.TypeKind == TypeKind.Class
                            ? tested.SpecialType is SpecialType.System_Object or SpecialType.System_ValueType || (tested.SpecialType == SpecialType.System_Enum && held.Kind == IRTypeKind.Enum)
                            : ReferenceEquals(held, target);
                        if (matches && operand.Type.IsNullable) result = HasValue(operand);
                        else if (IRAnalysis.HasSideEffects(operand)) result = new IRSequence(new[] { operand }, new IRLiteral(BooleanType, matches));
                        else result = new IRLiteral(BooleanType, matches);
                    }
                    else if (target.IsValueType)
                    {
                        // "o is int": no object is an int.
                        ReportBoxing(operand.Type.FullName, target.FullName, unboxing: true);
                        result = new IRLiteral(BooleanType, false);
                    }
                    else
                    {
                        result = new IRIsInstance(BooleanType, operand, target);
                    }
                    return isType.IsNegated ? new IRUnary(BooleanType, IRUnaryOperator.LogicalNot, result) : result;
                }

            case IDefaultValueOperation defaultValue:
                {
                    IRType type = TypeOf(defaultValue.Type);
                    return type.IsReferenceType ? new IRLiteral(type, null) : new IRDefault(type);
                }

            case IDelegateCreationOperation delegateCreation:
                return LowerDelegateCreation(delegateCreation);

            case IDeclarationExpressionOperation declaration:
                return Expr(declaration.Expression);

            case IDiscardOperation discard:
                return new IRLocalReference(NewTemporary(TypeOf(discard.Type)));

            case IInterpolatedStringOperation interpolated:
                return LowerInterpolatedString(interpolated);

            case IParenthesizedOperation parenthesized:
                return Expr(parenthesized.Operand);

            case IAnonymousFunctionOperation:
                Unsupported("Lambdas and anonymous methods (use a local function or a method instead)");
                return new IRDefault(ErrorType());

            case IThrowOperation thrown:
                return LowerThrowValue(thrown, ThrowValueType(thrown));

            case IAwaitOperation:
                Unsupported("async/await");
                return new IRDefault(ErrorType());

            case IIsPatternOperation:
            case ISwitchExpressionOperation:
                Unsupported("Pattern matching");
                return new IRDefault(TypeOf(operation.Type));

            case ITupleOperation tuple:
                return LowerTuple(tuple);

            case ITupleBinaryOperation tupleComparison:
                return LowerTupleComparison(tupleComparison);

            case IDeconstructionAssignmentOperation deconstruction:
                return LowerDeconstruction(deconstruction);

            case IConditionalAccessOperation conditionalAccess:
                return LowerConditionalAccess(conditionalAccess, null);

            case IConditionalAccessInstanceOperation:
                if (_ctx.ConditionalReceivers.Count > 0) return _ctx.ConditionalReceivers.Peek();
                Unsupported("This use of '?.'");
                return new IRDefault(ErrorType());

            case ICoalesceAssignmentOperation coalesceAssignment:
                return LowerCoalesceAssignment(coalesceAssignment);

            case ITypeOfOperation:
                Unsupported("typeof");
                return new IRDefault(ErrorType());

            case ISizeOfOperation:
                Unsupported("sizeof of this type");
                return new IRDefault(Int32Type);

            default:
                Unsupported($"This expression ({operation.Kind})");
                return new IRDefault(ErrorType());
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Conversions
    // ---------------------------------------------------------------------------------------------

    /// <summary>Applies an implicit conversion to <paramref name="target"/> when the types differ.</summary>
    private IRExpression Coerce(IRExpression expression, IRType target) => Convert(expression, target, isExplicit: false);

    private IRExpression Convert(IRExpression expression, IRType target, bool isExplicit)
    {
        IRType source = expression.Type;
        if (ReferenceEquals(source, target) || target.IsVoid) return expression;

        if (expression is IRLiteral { Value: null } && target.IsReferenceType) return new IRLiteral(target, null);
        if (expression is IRLiteral { Value: null } && target.IsNullable) return NoValue(target);

        if (source.IsScalar && target.IsScalar)
        {
            if (expression is IRLiteral literal && !target.IsFloatingPoint == !source.IsFloatingPoint && !isExplicit)
            {
                return new IRLiteral(target, literal.Value);
            }
            return new IRCast(target, expression, IRCastKind.Numeric);
        }

        if (source.IsReferenceType && target.IsReferenceType)
        {
            if (source.IsSubclassOf(target)) return new IRCast(target, expression, IRCastKind.Upcast);
            if (target.IsSubclassOf(source)) return new IRCast(target, expression, IRCastKind.Downcast);
            Unsupported($"Converting '{source.FullName}' to '{target.FullName}'");
            return new IRLiteral(target, null);
        }

        // CS2X has no boxing: a value type is not an object, so a value does not become a
        // reference ("object o = 5") and a reference does not become a value ("(int)o").
        if (source.IsValueType && target.IsReferenceType)
        {
            ReportBoxing(source.FullName, target.FullName);
            return new IRLiteral(target, null);
        }
        if (source.IsReferenceType && target.IsValueType)
        {
            ReportBoxing(source.FullName, target.FullName, unboxing: true);
            return new IRDefault(target);
        }

        // A value that becomes a nullable value, and the value of one (RoslynLoader.Nullables.cs).
        if (target.IsNullable && source.IsNullable)
        {
            // "int?" to "long?": the value is converted, and no value stays no value.
            var effects = new List<IRExpression>();
            IRExpression held = Hold(expression, effects);
            IRExpression converted = MakeNullable(Convert(ValueOf(Repeat(held)), target.NullableUnderlying!, isExplicit), target);
            return Sequence(effects, new IRConditional(target, HasValue(held), converted, NoValue(target)));
        }
        if (target.IsNullable && !source.IsNullable)
        {
            return MakeNullable(Convert(expression, target.NullableUnderlying!, isExplicit), target);
        }
        if (source.IsNullable && !target.IsNullable)
        {
            return Convert(ValueOf(expression), target, isExplicit);
        }

        if (ConvertTuple(expression, target, isExplicit) is { } tuple)
        {
            // (int, string) to (long, object): the elements are converted.
            return tuple;
        }

        Unsupported($"Converting '{source.FullName}' to '{target.FullName}'");
        return new IRDefault(target);
    }

    private IRExpression LowerConversion(IConversionOperation conversion)
    {
        ITypeSymbol targetSymbol = Substitute(conversion.Type!, _ctx.TypeMap);

        // "a ?? throw e": the throw has no type of its own, and C# converts it to the type of the value it stands for.
        if (conversion.Operand is IThrowOperation thrown) return LowerThrowValue(thrown, ThrowValueType(thrown));

        if (conversion.OperatorMethod != null)
        {
            IMethodSymbol method = Substitute(conversion.OperatorMethod, _ctx.TypeMap);
            if (method.ContainingType.TypeKind == TypeKind.Interface)
            {
                Unsupported("Static interface members");
                return new IRDefault(GetType(targetSymbol));
            }
            if (NullableUnderlying(targetSymbol) != null || NullableUnderlying(SymbolOf(conversion.Operand)) != null)
            {
                return LowerNullableConversion(conversion, SymbolOf(conversion.Operand), targetSymbol);
            }
            IRMethod irMethod = GetMethod(method);
            IRExpression argument = Convert(Expr(conversion.Operand), irMethod.Parameters[0].Type, isExplicit: true);
            return Convert(new IRCall(irMethod, null, new[] { argument }, false), GetType(targetSymbol), isExplicit: true);
        }

        if (targetSymbol.TypeKind == TypeKind.Interface)
        {
            Report(TypeClassId,
                $"Cannot convert a value to interface '{targetSymbol.ToDisplayString()}'. Interfaces are Type Classes: pass the value to a parameter of the interface type instead.",
                _currentLocation);
            return Expr(conversion.Operand);
        }

        ITypeSymbol? sourceSymbol = SymbolOf(conversion.Operand);
        if (NullableUnderlying(targetSymbol) != null || NullableUnderlying(sourceSymbol) != null)
        {
            return LowerNullableConversion(conversion, sourceSymbol, targetSymbol);
        }

        IRExpression operand = Expr(conversion.Operand);
        IRType target = GetType(targetSymbol);

        if (conversion.IsTryCast)
        {
            if (!target.IsReferenceType || !operand.Type.IsReferenceType)
            {
                Unsupported("'as' with a value type");
                return new IRDefault(target);
            }
            if (ReferenceEquals(operand.Type, target) || operand.Type.IsSubclassOf(target)) return Coerce(operand, target);
            return new IRAsInstance(operand, target);
        }

        IRExpression converted = Convert(operand, target, !conversion.Conversion.IsImplicit);
        // A conversion C# adds has the syntax of what it converts, which can be a cast too: "long x = (int)y;".
        return !conversion.IsImplicit && conversion.Syntax is CastExpressionSyntax ? WrittenCast(converted, operand, target, keepSameType: true) : converted;
    }

    /// <summary>
    /// Marks the conversion of a cast the program wrote (IRCast.IsWritten): an emitter writes
    /// such a cast where the program has it, also where its target does not need it. "(int)x"
    /// where x is an int is no conversion in C#; it stays in the tree as one, since the program
    /// wrote it, and since it is how a program asks for a value in the range of int on a target
    /// whose integers do not overflow. The same holds for a cast to the type a reference has
    /// already. A struct has no such cast: C has no cast to a struct type.
    /// </summary>
    private static IRExpression WrittenCast(IRExpression converted, IRExpression operand, IRType target, bool keepSameType)
    {
        if (converted is IRCast cast && ReferenceEquals(cast.Operand, operand))
        {
            cast.IsWritten = true;
            return cast;
        }
        if (keepSameType && ReferenceEquals(converted, operand) && ReferenceEquals(operand.Type, target) && operand is not IRLiteral)
        {
            if (target.IsScalar) return new IRCast(target, operand, IRCastKind.Numeric) { IsWritten = true };
            if (target.IsReferenceType) return new IRCast(target, operand, IRCastKind.Upcast) { IsWritten = true };
        }
        return converted;
    }

    private static bool IsNullableValue(ITypeSymbol? type)
    {
        return type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T };
    }

    /// <summary>The member a "?." chain ends in: what it gives when no receiver is null.</summary>
    private static IOperation LastOfChain(IConditionalAccessOperation access)
    {
        IOperation current = access;
        while (current is IConditionalAccessOperation link) current = link.WhenNotNull;
        return current;
    }

    private IRExpression LowerCoalesce(ICoalesceOperation coalesce)
    {
        ITypeSymbol? valueSymbol = SymbolOf(coalesce.Value);
        ITypeSymbol? resultSymbol = SymbolOf(coalesce);

        // "node?.Count ?? 0": the member of a value type has no null of its own, so the right side
        // is what "?." gives without a receiver, and no nullable value is made of the member.
        if (coalesce.Value is IConditionalAccessOperation access && NullableUnderlying(valueSymbol) != null && NullableUnderlying(resultSymbol) == null
            && NullableUnderlying(SymbolOf(LastOfChain(access))) == null)
        {
            return LowerConditionalAccess(access, coalesce);
        }

        IRExpression value = Expr(coalesce.Value);
        IRType type = TypeOf(coalesce.Type);
        if (!value.Type.IsReferenceType && !value.Type.IsNullable)
        {
            Unsupported("'??' on this value");
            return new IRDefault(type);
        }

        bool isNullable = resultSymbol != null && (NullableUnderlying(valueSymbol) != null || NullableUnderlying(resultSymbol) != null);

        // "(a + b) ?? 0": the value was made nullable where there is one, only to be taken out here.
        if (isNullable && NullableUnderlying(resultSymbol) == null && resultSymbol!.IsValueType)
        {
            var before = new List<IRExpression>();
            IRExpression made = value;
            if (made is IRSequence sequence)
            {
                before.AddRange(sequence.Effects);
                made = sequence.Value;
            }
            if (made is IRConditional { WhenFalse: IRDefault } conditional && IsMadeNullable(conditional.WhenTrue, out _))
            {
                IRExpression taken = ConvertNullable(conditional.WhenTrue, valueSymbol, resultSymbol, isExplicit: false);
                return Sequence(before, new IRConditional(type, conditional.Condition, taken, Coerce(Expr(coalesce.WhenNull), type)));
            }
        }

        var effects = new List<IRExpression>();
        IRExpression test = LowerNullTest(IRNullTestKind.Coalesce, value, IRAnalysis.IsRepeatable(value), effects, out IRExpression use);
        IRExpression kept = isNullable ? ConvertNullable(use, valueSymbol, resultSymbol!, isExplicit: false) : Coerce(use, type);
        var result = new IRConditional(type, test, kept, Coerce(Expr(coalesce.WhenNull), type));
        return effects.Count > 0 ? new IRSequence(effects, result) : result;
    }

    // ---------------------------------------------------------------------------------------------
    // Values that are tested for null and then used: "??", "?.", "?[]", "??="
    // ---------------------------------------------------------------------------------------------

    /// <summary>What an expression that is evaluated for what it does gives where it does nothing.</summary>
    private IRExpression Nothing() => new IRLiteral(Int32Type, 0);

    /// <summary>True when another thread can change what the expression reads: it reads a field, an array element or what a by-reference parameter refers to.</summary>
    private static bool ReadsSharedStorage(IRExpression expression)
    {
        switch (expression)
        {
            case IRFieldAccess { Instance: null }:
            case IRArrayElement:
            case IRParameterReference { Parameter.IsByReference: true }:
            case IRLocalReference { Local.IsByReference: true }:
                return true;
            case IRFieldAccess { Instance: { } instance }:
                // A field of a struct is where the struct is.
                return !instance.Type.IsValueType || instance is IRThis || ReadsSharedStorage(instance);
            case IRCast cast:
                return ReadsSharedStorage(cast.Operand);
            default:
                return false;
        }
    }

    /// <summary>
    /// The same expression in nodes of its own, for one that can be evaluated twice: a variable, a
    /// field chain, an array element whose array and index are such. Where it reads the value of a
    /// "?." before it in place, the copy of that read follows the form of its test as the read does.
    /// </summary>
    private static IRExpression Repeat(IRExpression expression)
    {
        IRExpression copy = expression switch
        {
            IRLiteral literal => new IRLiteral(literal.Type, literal.Value) { WrittenType = literal.WrittenType },
            IRDefault defaultValue => new IRDefault(defaultValue.Type),
            IRLocalReference local => new IRLocalReference(local.Local),
            IRParameterReference parameter => new IRParameterReference(parameter.Parameter),
            IRThis instance => new IRThis(instance.Type),
            IRFieldAccess field => new IRFieldAccess(field.Instance != null ? Repeat(field.Instance) : null, field.Field),
            IRArrayElement element => new IRArrayElement(Repeat(element.Array), Repeat(element.Index)),
            IRCast cast => new IRCast(cast.Type, Repeat(cast.Operand), cast.Kind) { IsWritten = cast.IsWritten },
            _ => throw new InvalidOperationException($"'{expression.GetType().Name}' cannot be evaluated twice.")
        };
        if (expression.Lowering is IRNullTest test && !ReferenceEquals(test.Direct, expression)) copy.Lowering = test;
        return copy;
    }

    /// <summary>
    /// The test "value != null" of a value that is used again when it is not null, and in
    /// <paramref name="use"/> the expression that reads the value for that use. C# reads the value
    /// once.
    ///
    /// A value that cannot be evaluated twice (<paramref name="isRepeatable"/> is false) is stored
    /// in a temporary by <paramref name="effects"/>, and a variable of the method is read where it
    /// is: one form each. A value another thread can reach is an <see cref="IRNullTest"/>: the
    /// direct form, which is what is returned and stays in the body, reads it where it is for the
    /// test and again for the use, and the lowered form, which reads it once into a local, is
    /// built next to it for an emitter to take or leave. Nothing is decided here.
    /// </summary>
    private IRExpression LowerNullTest(IRNullTestKind kind, IRExpression value, bool isRepeatable, List<IRExpression> effects, out IRExpression use)
    {
        IRExpression Test(IRExpression tested)
        {
            // A nullable value has a flag for it; a reference is compared with null.
            if (tested.Type.IsNullable) return HasValue(tested);
            return new IRBinary(BooleanType, IRBinaryOperator.NotEqual, tested, new IRLiteral(tested.Type, null));
        }

        if (!isRepeatable)
        {
            var temporary = new IRLocalReference(NewTemporary(value.Type));
            effects.Add(new IRAssignment(temporary, value));
            use = temporary;
            return Test(temporary);
        }

        if (!ReadsSharedStorage(value))
        {
            use = value;
            return Test(value);
        }

        IRExpression direct = Test(value);
        use = Repeat(value);
        var held = new IRLocal("held" + _ctx.HeldLocalCount++, value.Type, isTemporary: true);
        IRExpression lowered = new IRSequence(
            new IRExpression[] { new IRAssignment(new IRLocalReference(held), value) },
            Test(new IRLocalReference(held)));

        var offer = new IRNullTest(_ctx.Method, direct, lowered, held, kind, value, use);
        direct.Lowering = offer;
        use.Lowering = offer;
        _ctx.Method.NullTests.Add(offer);
        return direct;
    }

    /// <summary>
    /// "value?.Member", "value?[index]" and chains of them ("a?.b?.c", "a?.b.c"): the access after
    /// the operator when the value is not null. What it gives otherwise depends on where it stands:
    /// nothing as a statement, null for a member of a reference type, and the right side of the
    /// "??" it is the left side of (<paramref name="coalesce"/>) for a member of a value type.
    /// A member of a value type anywhere else is a nullable value: the member, or no value.
    /// A receiver that is a nullable value is tested for its flag, and the member is asked of
    /// its value.
    ///
    /// The whole chain is one conditional: every "?." in it adds a test, and the tests are joined
    /// with "&amp;&amp;" in the order they are written, so nothing after a null is evaluated.
    /// </summary>
    private IRExpression LowerConditionalAccess(IConditionalAccessOperation access, ICoalesceOperation? coalesce)
    {
        bool unused = coalesce == null && IsResultUnused(access);

        IRExpression? condition = null;
        IOperation current = access;
        int pushed = 0;
        try
        {
            while (current is IConditionalAccessOperation link)
            {
                ITypeSymbol? underlying = NullableUnderlying(SymbolOf(link.Operation));
                IRExpression receiver = Expr(link.Operation);
                if (!receiver.Type.IsReferenceType && !receiver.Type.IsNullable)
                {
                    // A struct where the code says an interface or a type parameter (this copy of
                    // the method is the one for the struct): it is never null, so there is no test.
                    _ctx.ConditionalReceivers.Push(receiver);
                    pushed++;
                    current = link.WhenNotNull;
                    continue;
                }

                var effects = new List<IRExpression>();
                IRExpression test = LowerNullTest(IRNullTestKind.ConditionalAccess, receiver, IRAnalysis.IsRepeatable(receiver), effects, out IRExpression use);
                test = Sequence(effects, test);
                condition = condition == null ? test : new IRBinary(BooleanType, IRBinaryOperator.LogicalAnd, condition, test);

                _ctx.ConditionalReceivers.Push(underlying != null ? ValueOf(use) : use);
                pushed++;
                current = link.WhenNotNull;
            }

            IRExpression member = Expr(current);
            if (condition == null) return unused ? member : Coerce(member, TypeOf(coalesce != null ? coalesce.Type : access.Type));
            if (unused) return new IRConditional(VoidType, condition, member, Nothing());

            IRType type = TypeOf(coalesce != null ? coalesce.Type : access.Type);
            IRExpression whenNull;
            if (coalesce != null)
            {
                // The right side is outside the chain: an "?." in it has its own value.
                for (; pushed > 0; pushed--) _ctx.ConditionalReceivers.Pop();
                whenNull = Coerce(Expr(coalesce.WhenNull), type);
            }
            else
            {
                whenNull = type.IsNullable ? NoValue(type) : new IRLiteral(type, null);
            }
            return new IRConditional(type, condition, Coerce(member, type), whenNull);
        }
        finally
        {
            for (; pushed > 0; pushed--) _ctx.ConditionalReceivers.Pop();
        }
    }

    /// <summary>
    /// "target ??= value": the value is evaluated and assigned only when the target holds null.
    /// A target with accessors (an indexer, a property) is an <see cref="IRAccessorWrite"/>. A
    /// target that is storage is found once, tested, and written when the test says so; when the
    /// value of the expression is used, what the target holds is read for the test and again as
    /// that value, which is an <see cref="IRNullTest"/>.
    /// </summary>
    private IRExpression LowerCoalesceAssignment(ICoalesceAssignmentOperation assignment)
    {
        bool unused = IsResultUnused(assignment);
        if (IsAccessorProperty(assignment.Target, out IPropertyReferenceOperation property))
        {
            return LowerAccessorWrite(
                property, IRAccessorWriteKind.CoalesceAssignment, unused, isPostfix: false,
                () => Expr(assignment.Value), (_, value) => value!);
        }

        IRExpression target = Expr(assignment.Target);
        if (!target.Type.IsReferenceType && !target.Type.IsNullable)
        {
            Unsupported("'??=' on this value");
            return new IRDefault(target.Type);
        }

        // "x ??= 5" on an "int?": the value is made nullable, and the value of the expression is an int.
        ITypeSymbol? targetSymbol = SymbolOf(assignment.Target);
        ITypeSymbol? nullable = NullableUnderlying(targetSymbol);
        IRExpression Value()
        {
            IRExpression value = Expr(assignment.Value);
            return nullable != null ? ConvertNullable(value, SymbolOf(assignment.Value), targetSymbol!, isExplicit: false) : Coerce(value, target.Type);
        }

        var effects = new List<IRExpression>();
        IRExpression storage = StabilizeStorage(target, effects);
        if (unused)
        {
            // "if (storage == null) storage = value;"
            IRExpression isNull = storage.Type.IsNullable
                ? HasNoValue(storage)
                : new IRBinary(BooleanType, IRBinaryOperator.Equal, storage, new IRLiteral(storage.Type, null));
            var write = new IRAssignment(Repeat(storage), Value());
            return Sequence(effects, new IRConditional(VoidType, isNull, write, Nothing()));
        }

        IRExpression test = LowerNullTest(IRNullTestKind.CoalesceAssignment, storage, isRepeatable: true, effects, out IRExpression use);
        if (ReferenceEquals(use, storage)) use = Repeat(storage);
        IRExpression store = AssignedValue(new IRAssignment(Repeat(storage), Value()), isValueUsed: true);
        IRExpression result = Sequence(effects, new IRConditional(storage.Type, test, use, store));
        ITypeSymbol? resultSymbol = SymbolOf(assignment);
        if (nullable != null && resultSymbol != null && NullableUnderlying(resultSymbol) == null && resultSymbol.IsValueType)
        {
            result = ConvertNullable(result, targetSymbol, resultSymbol, isExplicit: false);
        }
        return result;
    }

    // ---------------------------------------------------------------------------------------------
    // "throw" where a value stands: "a ?? throw e", "c ? x : throw e"
    // ---------------------------------------------------------------------------------------------

    private IRType? _throwExpressionType;
    private readonly Dictionary<IRType, IRMethod> _throwExpressionMethods = new();

    /// <summary>
    /// The type of the value a throw stands for: that of the conversion C# puts around it, or of
    /// the "??" or "?:" it is a side of.
    /// </summary>
    private IRType ThrowValueType(IThrowOperation thrown)
    {
        for (IOperation? parent = thrown.Parent; parent != null; parent = parent.Parent)
        {
            if (parent is IParenthesizedOperation) continue;
            if (parent is IConversionOperation or ICoalesceOperation or IConditionalOperation && parent.Type != null)
            {
                ITypeSymbol symbol = Substitute(parent.Type, _ctx.TypeMap);
                if (symbol.TypeKind is not (TypeKind.Interface or TypeKind.TypeParameter or TypeKind.Error) && symbol.SpecialType != SpecialType.System_Void)
                {
                    return GetType(symbol);
                }
            }
            break;
        }
        return ErrorType();
    }

    /// <summary>
    /// A throw where a value stands. No target language has one: in each of them "throw" is a
    /// statement. So it is the call of a method that throws what it is given and returns the type
    /// of the value the throw stands for, which every emitter can write as it stands: one form,
    /// and no choice. Nothing is evaluated for it unless the throw is reached, so the side of the
    /// "??" or "?:" that does not throw costs what it costs without the throw.
    /// </summary>
    private IRExpression LowerThrowValue(IThrowOperation thrown, IRType type)
    {
        if (thrown.Exception == null)
        {
            Unsupported("This throw expression");
            return new IRDefault(type);
        }

        IRExpression value = Expr(thrown.Exception);
        IRMethod method = ThrowExpressionMethod(type);
        return new IRCall(method, null, new[] { Coerce(value, method.Parameters[0].Type) }, false);
    }

    /// <summary>
    /// The method a throw expression of a type calls: <c>static T Of(Exception exception) { throw
    /// exception; }</c>, one for each type T a throw stands for, made here because no source has
    /// it. They are the static methods of one class the loader adds to the program,
    /// <c>CS2X.ThrowExpression</c>, and each has T as its type argument, as a generic method
    /// that was specialized has.
    /// </summary>
    private IRMethod ThrowExpressionMethod(IRType type)
    {
        if (_throwExpressionMethods.TryGetValue(type, out IRMethod? existing)) return existing;

        if (_throwExpressionType == null)
        {
            var owner = new IRType(UniqueTypeName("CS2X.ThrowExpression"), "CS2X", "ThrowExpression", IRTypeKind.Class)
            {
                BaseType = _program.ObjectType,
                IsAbstract = true,
                IsSealed = true,
                IsStatic = true,
                IsSetUp = true
            };
            SetUp(_program.ObjectType!);
            owner.VirtualTable.AddRange(_program.ObjectType!.VirtualTable);
            _program.Types.Add(owner);
            _throwExpressionType = owner;
        }

        var method = new IRMethod("Of", _throwExpressionType, IRMethodKind.Ordinary, isStatic: true)
        {
            ReturnType = type,
            NeverReturns = true
        };
        method.TypeArguments.Add(type);
        var exception = new IRParameter("exception", _program.ExceptionType ?? _program.ObjectType!, IRRefKind.None, 0);
        method.Parameters.Add(exception);

        var body = new IRBlock();
        body.Statements.Add(new IRThrow(new IRParameterReference(exception)));
        method.Body = body;

        _throwExpressionType.Methods.Add(method);
        _throwExpressionMethods.Add(type, method);
        return method;
    }

    // ---------------------------------------------------------------------------------------------
    // Temporaries
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// Returns an expression that yields the same value every time it is evaluated, copying the value to
    /// a temporary (as an effect) when needed.
    /// </summary>
    private IRExpression Stabilize(IRExpression expression, List<IRExpression> effects)
    {
        if (IRAnalysis.IsRepeatable(expression)) return expression;
        var temporary = new IRLocalReference(NewTemporary(expression.Type));
        effects.Add(new IRAssignment(temporary, expression));
        return temporary;
    }

    /// <summary>Returns a storage location equivalent to <paramref name="target"/> that can be evaluated twice.</summary>
    private IRExpression StabilizeStorage(IRExpression target, List<IRExpression> effects)
    {
        switch (target)
        {
            case IRLocalReference:
            case IRParameterReference:
            case IRThis:
                return target;

            case IRFieldAccess field:
                if (field.Instance == null) return target;
                return new IRFieldAccess(
                    field.Instance.Type.IsValueType ? StabilizeStorage(field.Instance, effects) : Stabilize(field.Instance, effects),
                    field.Field);

            case IRArrayElement element:
                return new IRArrayElement(Stabilize(element.Array, effects), Stabilize(element.Index, effects));

            default:
                Unsupported("This assignment target");
                return target;
        }
    }

    private static IRExpression Sequence(List<IRExpression> effects, IRExpression value)
    {
        return effects.Count > 0 ? new IRSequence(effects, value) : value;
    }

    // ---------------------------------------------------------------------------------------------
    // Calls
    // ---------------------------------------------------------------------------------------------

    private IOperation StripInterfaceConversions(IOperation operation)
    {
        while (operation is IConversionOperation { OperatorMethod: null } conversion
            && conversion.Type != null
            && Substitute(conversion.Type, _ctx.TypeMap).TypeKind == TypeKind.Interface)
        {
            operation = conversion.Operand;
        }
        return operation;
    }

    private IRExpression[] LowerArguments(
        IMethodSymbol target,
        ImmutableArray<IArgumentOperation> arguments,
        out ImmutableArray<ITypeSymbol> typeClassArguments,
        out int[]? writtenOrder,
        int offset = 0,
        IRExpression? receiverArgument = null)
    {
        int count = target.Parameters.Length;
        var result = new IRExpression?[count];
        var typeClass = new ITypeSymbol?[count];
        var written = new List<int>();

        if (receiverArgument != null && count > 0)
        {
            result[0] = LowerArgument(target.Parameters[0], receiverArgument, null, typeClass);
            written.Add(0);
        }

        // Roslyn lists the arguments in the order they are evaluated, which is the order they are written.
        foreach (IArgumentOperation argument in arguments)
        {
            if (argument.Parameter == null) continue;
            int ordinal = argument.Parameter.Ordinal + offset;
            if (ordinal >= count) continue;
            result[ordinal] = LowerArgument(target.Parameters[ordinal], null, argument.Value, typeClass);
            if (argument.ArgumentKind != ArgumentKind.DefaultValue) written.Add(ordinal);
        }

        for (int i = 0; i < count; i++)
        {
            result[i] ??= new IRDefault(TypeOf(target.Parameters[i].Type));
        }

        typeClassArguments = typeClass.Where(symbol => symbol != null).Select(symbol => symbol!).ToImmutableArray();
        writtenOrder = OutOfParameterOrder(written);
        return result!;
    }

    // ---------------------------------------------------------------------------------------------
    // Arguments written in another order than the parameters (IRWrittenOrder)
    // ---------------------------------------------------------------------------------------------

    /// <summary>The positions as an array when they are not in parameter order, null when they are.</summary>
    private static int[]? OutOfParameterOrder(List<int> written)
    {
        for (int i = 1; i < written.Count; i++)
        {
            if (written[i] < written[i - 1]) return written.ToArray();
        }
        return null;
    }

    /// <summary>
    /// Gives a call whose arguments are written in another order than the parameters its second
    /// form (<see cref="IRWrittenOrder"/>) and returns the call as it is. Nothing is decided here:
    /// the call stays in the body in its direct form, and the lowered form is built for every such
    /// call, whatever its arguments do, for an emitter to take or leave.
    ///
    /// The lowered form: the arguments written last that are in parameter order among themselves
    /// stay in the call. What every argument written before them evaluates goes into a local of
    /// the lowered form, in written order: its value, or, for an argument passed by reference, the
    /// array and the index or the object its storage is found with (the storage itself is still
    /// what the call gets). Before those, the receiver goes into a local in the same way, since C#
    /// evaluates it first and the stores now come before the call. A constant, and a variable that
    /// no argument changes, need no local and stay where they are.
    /// </summary>
    private IRExpression OfferWrittenOrder(IRExpression direct, int[]? written)
    {
        if (written == null) return direct;

        IRMethod method;
        IRExpression? receiver;
        IReadOnlyList<IRExpression> arguments;
        switch (direct)
        {
            case IRCall call:
                method = call.Method;
                receiver = call.Instance;
                arguments = call.Arguments;
                break;
            case IRNewObject { Constructor: { } constructor } creation:
                method = constructor;
                receiver = null;
                arguments = creation.Arguments;
                break;
            default:
                return direct;
        }

        var order = new List<IRWrittenArgument>();
        foreach (int position in written)
        {
            bool isByReference = position < method.Parameters.Count && method.Parameters[position].IsByReference;
            order.Add(new IRWrittenArgument(position, arguments[position], isByReference));
        }

        int kept = written.Length - 1;
        while (kept > 0 && written[kept - 1] < written[kept]) kept--;

        var held = new Holder(this, order.Select(argument => argument.Value).ToList());
        IRExpression[] lowered = arguments.ToArray();
        for (int i = 0; i < kept; i++)
        {
            lowered[written[i]] = order[i].IsByReference ? held.Storage(order[i].Value) : held.Value(order[i].Value);
        }

        IRExpression result = direct;
        if (held.Effects.Count > 0)
        {
            var effects = new List<IRExpression>();
            IRExpression? loweredReceiver = receiver;
            if (receiver != null)
            {
                var receiverHeld = new Holder(this, held.Others, held.Locals);
                loweredReceiver = receiver.Type.IsValueType && IsStorage(receiver) ? receiverHeld.Storage(receiver) : receiverHeld.Value(receiver);
                effects.AddRange(receiverHeld.Effects);
            }
            effects.AddRange(held.Effects);
            IRExpression loweredCall = direct is IRCall directCall
                ? new IRCall(directCall.Method, loweredReceiver, lowered, directCall.IsVirtual)
                : new IRNewObject(direct.Type, method, lowered);
            result = new IRSequence(effects, loweredCall);
        }

        AddWrittenOrder(direct, result, order, held.Locals);
        return direct;
    }

    private void AddWrittenOrder(IRExpression direct, IRExpression lowered, List<IRWrittenArgument> order, List<IRLocal> locals)
    {
        var offer = new IRWrittenOrder(_ctx.Method, direct, lowered, order, locals);
        direct.Lowering = offer;
        _ctx.Method.WrittenOrders.Add(offer);
    }

    private static bool IsStorage(IRExpression expression)
    {
        return expression is IRLocalReference or IRParameterReference or IRThis or IRFieldAccess or IRArrayElement;
    }

    /// <summary>
    /// Stores what a lowered form (<see cref="IRLowering.Lowered"/>) evaluates ahead of its call.
    /// Its locals are not locals of the method until an emitter takes the lowered form, and they
    /// have names of their own ("arg0", "arg1", ... for the arguments of a call, "part0", "part1",
    /// ... for the parts of a write through accessors, "place0", "place1", ... for what the
    /// place of a compound assignment is found with), so a method whose places all stay direct
    /// is exactly what it was, and the names of one kind do not depend on the places of another.
    /// </summary>
    private sealed class Holder
    {
        private readonly RoslynLoader _loader;
        private readonly bool _isPart;
        private readonly bool _isPlace;

        public Holder(RoslynLoader loader, List<IRExpression> others, List<IRLocal>? locals = null, bool isPart = false, bool isPlace = false)
        {
            _loader = loader;
            _isPart = isPart;
            _isPlace = isPlace;
            Others = others;
            Locals = locals ?? new List<IRLocal>();
        }

        /// <summary>Everything the arguments of the call evaluate: what may change a variable before the call is made.</summary>
        public List<IRExpression> Others { get; }
        public List<IRLocal> Locals { get; }
        public List<IRExpression> Effects { get; } = new();

        /// <summary>The value as it is where it is evaluated now: itself when nothing can change it, a local that is given it otherwise.</summary>
        public IRExpression Value(IRExpression expression)
        {
            // A conversion of a variable is computed where it is evaluated, into the local.
            if (IRAnalysis.IsConstant(expression)) return expression;
            if (expression is IRThis ? expression.Type.IsReferenceType : expression is not IRCast && IRAnalysis.IsUnchangedBy(expression, Others)) return expression;

            string name = _isPlace ? "place" + _loader._ctx.PlaceLocalCount++
                : _isPart ? "part" + _loader._ctx.PartLocalCount++
                : "arg" + _loader._ctx.ArgumentLocalCount++;
            var held = new IRLocal(name, expression.Type, isTemporary: true);
            Locals.Add(held);
            var reference = new IRLocalReference(held);
            Effects.Add(new IRAssignment(reference, expression));
            return reference;
        }

        /// <summary>The same storage location, found with what is evaluated now.</summary>
        public IRExpression Storage(IRExpression storage)
        {
            switch (storage)
            {
                case IRLocalReference:
                case IRParameterReference:
                case IRThis:
                case IRFieldAccess { Instance: null }:
                    return storage;

                case IRFieldAccess { Instance: { } instance } field:
                    IRExpression heldInstance = instance.Type.IsValueType && IsStorage(instance) ? Storage(instance) : Value(instance);
                    return ReferenceEquals(heldInstance, instance) ? storage : new IRFieldAccess(heldInstance, field.Field);

                case IRArrayElement element:
                    IRExpression array = Value(element.Array);
                    IRExpression index = Value(element.Index);
                    return ReferenceEquals(array, element.Array) && ReferenceEquals(index, element.Index) ? storage : new IRArrayElement(array, index);

                default:
                    // A value passed to an "in" parameter.
                    return Value(storage);
            }
        }
    }

    private IRExpression LowerArgument(IParameterSymbol parameter, IRExpression? lowered, IOperation? value, ITypeSymbol?[] typeClass)
    {
        if (parameter.Type.TypeKind == TypeKind.Interface)
        {
            IRExpression concrete = lowered ?? Expr(StripInterfaceConversions(value!));
            if (concrete.Type.Symbol is ITypeSymbol { TypeKind: not TypeKind.Interface } symbol && concrete is not IRLiteral { Value: null })
            {
                typeClass[parameter.Ordinal] = symbol;
            }
            else
            {
                Report(TypeClassId,
                    $"Cannot tell which concrete type is passed for interface (Type Class) parameter '{parameter.Name}'. Pass a value of a class or struct type.",
                    _currentLocation);
            }
            return concrete;
        }

        IRExpression argument = lowered ?? Expr(value!);
        return parameter.RefKind == RefKind.None ? Coerce(argument, TypeOf(parameter.Type)) : argument;
    }

    private static IMethodSymbol? FindOverride(ITypeSymbol type, IMethodSymbol baseMethod)
    {
        for (ITypeSymbol? current = type; current != null; current = current.BaseType)
        {
            foreach (IMethodSymbol candidate in current.GetMembers(baseMethod.Name).OfType<IMethodSymbol>())
            {
                for (IMethodSymbol? overridden = candidate; overridden != null; overridden = overridden.OverriddenMethod)
                {
                    if (SymbolComparer.Equals(overridden, baseMethod)) return candidate;
                }
            }
        }
        return null;
    }

    private static bool IsVirtualMember(IMethodSymbol method) => method.IsVirtual || method.IsAbstract || method.IsOverride;

    /// <summary>
    /// Resolves which concrete method a call binds to: an interface (Type Class) member becomes the
    /// receiver type's implementation, and calls on value types bind statically.
    ///
    /// A value type is not an object, so it has the methods it declares and no other: a call C#
    /// binds to a member of System.Object, System.ValueType or System.Enum ("point.ToString()",
    /// "value.GetHashCode()" where the type parameter is a struct) is the method of that name the
    /// value type declares with "override", and an error when it declares none. False is
    /// returned for such an error.
    /// </summary>
    private bool ResolveDispatch(ref IMethodSymbol target, ref IRExpression? instance, ref bool isVirtual)
    {
        if (instance == null || target.IsStatic)
        {
            isVirtual = false;
            return true;
        }

        var receiverSymbol = instance.Type.Symbol as ITypeSymbol;
        if (target.ContainingType.TypeKind == TypeKind.Interface)
        {
            IMethodSymbol member = target.IsGenericMethod ? target.ConstructedFrom : target;
            IMethodSymbol? implementation = receiverSymbol?.FindImplementationForInterfaceMember(member) as IMethodSymbol;
            if (implementation == null)
            {
                Report(TypeClassId,
                    $"Type '{instance.Type.FullName}' does not implement '{target.ToDisplayString()}'. Default interface methods are not supported.",
                    _currentLocation);
                return true;
            }
            if (target.IsGenericMethod) implementation = implementation.Construct(target.TypeArguments.ToArray());
            target = implementation;
            isVirtual = true;
        }

        if (instance.Type.IsValueType)
        {
            isVirtual = false;
            if (target.ContainingType.TypeKind == TypeKind.Class && receiverSymbol != null)
            {
                // The hash code of an enum value is that of the number it is, as in .NET.
                if (receiverSymbol is INamedTypeSymbol { TypeKind: TypeKind.Enum, EnumUnderlyingType: { } number } && target.Name == "GetHashCode" && target.Parameters.Length == 0)
                {
                    instance = new IRCast(GetType(number), instance, IRCastKind.Numeric);
                    receiverSymbol = number;
                }
                IMethodSymbol? resolved = FindOverride(receiverSymbol, target);
                if (resolved == null || resolved.ContainingType.TypeKind == TypeKind.Class)
                {
                    Report(UnsupportedId,
                        $"'{instance.Type.FullName}' has no method '{target.Name}': a value type is not an object in CS2X and does not inherit the members of " +
                        $"'{target.ContainingType.ToDisplayString()}'. " +
                        (receiverSymbol.TypeKind == TypeKind.Enum
                            ? "An enum has no methods: convert the value to its number."
                            : "Declare the method in the type."),
                        _currentLocation);
                    return false;
                }
                target = resolved;
            }
        }
        else
        {
            isVirtual = isVirtual && IsVirtualMember(target);
        }
        return true;
    }

    /// <summary>
    /// "value.Equals(something)" where C# binds the call to Equals(object): the method of
    /// System.Object, or the override a value type declares to satisfy C#. Equals(object) is for
    /// classes. A value type is not an object, so the method is not part of a program: it is
    /// never compiled, for no target, and calling it on a value is an error. This reports the
    /// error and returns true. What is called instead names the type: "==", the
    /// "bool Equals(T other)" the type declares, or EqualityComparer&lt;T&gt;.Default where the
    /// type is a type parameter.
    /// </summary>
    private bool RefusesObjectEquals(IMethodSymbol target, ITypeSymbol? receiver)
    {
        if (receiver == null || !receiver.IsValueType || target.IsStatic) return false;
        if (target.Name != "Equals" || target.Parameters.Length != 1 || target.Parameters[0].Type.SpecialType != SpecialType.System_Object) return false;
        string name = receiver.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat);
        Report(UnsupportedId,
            $"'{name}.Equals(object)' cannot be called: a value type is not an object in CS2X, so it has no Equals(object). " +
            $"Compare with '==', with a method 'bool Equals({name} other)' of the type, or with " +
            "System.Collections.Generic.EqualityComparer<T>.Default.Equals(a, b) where the type is a type parameter.",
            _currentLocation);
        return true;
    }

    /// <summary>
    /// "ToString()" of a struct that does not declare it: the name of the type, as in .NET. It
    /// needs nothing of an object. Null for every other call.
    /// </summary>
    private IRExpression? InheritedToString(IMethodSymbol target, IRExpression? instance)
    {
        if (instance == null || target.IsStatic || instance.Type.Kind != IRTypeKind.Struct || instance.Type.IsNullable) return null;
        if (target.Name != "ToString" || target.Parameters.Length != 0) return null;
        if (target.ContainingType.TypeKind != TypeKind.Class || instance.Type.Symbol is not ITypeSymbol receiver) return null;
        if (FindOverride(receiver, target) is { ContainingType.TypeKind: not TypeKind.Class }) return null;

        var name = new IRLiteral(_program.StringType!, instance.Type.FullName);
        return IRAnalysis.HasSideEffects(instance) ? new IRSequence(new[] { instance }, name) : name;
    }

    /// <summary>
    /// EqualityComparer&lt;T&gt;.Default.Equals(a, b) and .GetHashCode(a): how two values of a type
    /// parameter are compared and hashed, since a value type has no Equals(object). There is no
    /// comparer object. In each copy of the calling method the type is known, and the call
    /// becomes what that type has: for a number or an enum "==" and the hash of the number, for
    /// a nullable value the test of both flags and then the values, for a struct the
    /// "bool Equals(T other)" and the "GetHashCode()" it declares, which are errors when it has
    /// none, and for a class object.Equals(a, b) and the virtual GetHashCode of a non-null
    /// object. Null for every other call.
    /// </summary>
    private IRExpression? LowerEqualityComparerCall(IInvocationOperation invocation, IMethodSymbol target)
    {
        if (target.IsStatic || invocation.Instance == null) return null;
        INamedTypeSymbol comparer = target.ContainingType;
        if (comparer.Name != "EqualityComparer" || comparer.TypeArguments.Length != 1 || comparer.ContainingNamespace.ToDisplayString() != "System.Collections.Generic") return null;
        bool isEquals = target.Name == "Equals" && invocation.Arguments.Length == 2;
        if (!isEquals && !(target.Name == "GetHashCode" && invocation.Arguments.Length == 1)) return null;

        var effects = new List<IRExpression>();
        if (invocation.Instance is not IPropertyReferenceOperation { Property.Name: "Default" })
        {
            IRExpression instance = Expr(invocation.Instance);
            if (IRAnalysis.HasSideEffects(instance)) effects.Add(instance);
        }

        IRType type = GetType(Substitute(comparer.TypeArguments[0], _ctx.TypeMap));
        var arguments = new IRExpression[invocation.Arguments.Length];
        foreach (IArgumentOperation argument in invocation.Arguments)
        {
            int index = argument.Parameter?.Ordinal ?? 0;
            arguments[index] = Coerce(Expr(argument.Value), type);
        }
        if (!isEquals) return Sequence(effects, HashOf(arguments[0], effects));

        // Both arguments are evaluated once and in order before anything is compared.
        IRExpression left = Hold(arguments[0], effects);
        IRExpression right = Hold(arguments[1], effects);
        return Sequence(effects, ValuesEqual(left, right));
    }

    /// <summary>Whether two values of one type are equal, for EqualityComparer&lt;T&gt;. Both expressions can be repeated.</summary>
    private IRExpression ValuesEqual(IRExpression left, IRExpression right)
    {
        IRType type = left.Type;
        if (ReferenceEquals(type, _program.StringType)) return StringEquals(left, right, BooleanType);
        if (type.IsReferenceType)
        {
            // As in .NET: the same object, or two objects whose Equals(object) says they are equal.
            IMethodSymbol? equals = _main.GetSpecialType(SpecialType.System_Object).GetMembers("Equals")
                .OfType<IMethodSymbol>().FirstOrDefault(method => method.IsStatic && method.Parameters.Length == 2);
            if (equals == null)
            {
                Report(InternalId, "CoreLib is missing 'object.Equals(object, object)'.", _currentLocation);
                return new IRLiteral(BooleanType, false);
            }
            return new IRCall(GetMethod(equals), null, new[] { Coerce(left, _program.ObjectType!), Coerce(right, _program.ObjectType!) }, false);
        }

        if (type.IsNullable)
        {
            // Both have a value and the values are equal, or neither has one.
            IRExpression same = new IRBinary(BooleanType, IRBinaryOperator.Equal, HasValue(left), HasValue(Repeat(right)));
            IRExpression values = ValuesEqual(ValueOf(Repeat(left)), ValueOf(Repeat(right)));
            return new IRBinary(BooleanType, IRBinaryOperator.LogicalAnd, same,
                new IRBinary(BooleanType, IRBinaryOperator.LogicalOr, HasNoValue(Repeat(left)), values));
        }

        if (type.IsScalar) return new IRBinary(BooleanType, IRBinaryOperator.Equal, left, right);

        if (TypedEquals(type.Symbol as ITypeSymbol) is { } own) return MakeCall(own, left, new[] { right }, ImmutableArray<ITypeSymbol>.Empty, false);

        Report(UnsupportedId,
            $"Two values of '{type.FullName}' cannot be compared here: the struct has no method 'bool Equals({type.Name} other)'. " +
            "A value type has no Equals(object) in CS2X. Declare the method.",
            _currentLocation);
        return new IRLiteral(BooleanType, false);
    }

    /// <summary>The method "bool Equals(T other)" a value type declares for values of its own type, or null.</summary>
    private static IMethodSymbol? TypedEquals(ITypeSymbol? type)
    {
        return type?.GetMembers("Equals").OfType<IMethodSymbol>().FirstOrDefault(candidate =>
            !candidate.IsStatic && candidate.Parameters.Length == 1 && candidate.Parameters[0].RefKind == RefKind.None
            && candidate.ReturnType.SpecialType == SpecialType.System_Boolean
            && SymbolComparer.Equals(candidate.Parameters[0].Type, type));
    }

    /// <summary>The hash code of a value, for EqualityComparer&lt;T&gt;: 0 for null.</summary>
    private IRExpression HashOf(IRExpression value, List<IRExpression> effects)
    {
        IMethodSymbol? getHashCode = _main.GetSpecialType(SpecialType.System_Object).GetMembers("GetHashCode")
            .OfType<IMethodSymbol>().FirstOrDefault(method => !method.IsStatic && method.Parameters.Length == 0);
        IRType int32 = GetType(_main.GetSpecialType(SpecialType.System_Int32));
        if (getHashCode == null)
        {
            Report(InternalId, "CoreLib is missing 'object.GetHashCode()'.", _currentLocation);
            return new IRLiteral(int32, 0);
        }
        if (value.Type.IsValueType) return MakeCall(getHashCode, value, Array.Empty<IRExpression>(), ImmutableArray<ITypeSymbol>.Empty, false);

        IRExpression stable = Stabilize(value, effects);
        return new IRConditional(int32,
            new IRBinary(BooleanType, IRBinaryOperator.Equal, stable, new IRLiteral(stable.Type, null)),
            new IRLiteral(int32, 0),
            MakeCall(getHashCode, Repeat(stable), Array.Empty<IRExpression>(), ImmutableArray<ITypeSymbol>.Empty, true));
    }

    private IRExpression MakeCall(IMethodSymbol target, IRExpression? instance, IRExpression[] arguments, ImmutableArray<ITypeSymbol> typeClassArguments, bool isVirtual)
    {

        if (instance != null && RefusesObjectEquals(target, instance.Type.Symbol as ITypeSymbol)) return new IRLiteral(BooleanType, false);
        if (InheritedToString(target, instance) is { } inherited) return inherited;
        if (!ResolveDispatch(ref target, ref instance, ref isVirtual)) return new IRDefault(GetType(target.ReturnType));
        if (target.ContainingType.TypeKind == TypeKind.Interface)
        {
            if (target.IsStatic) Unsupported("Static interface members");
            return new IRDefault(GetType(target.ReturnType.TypeKind == TypeKind.Interface ? _main.GetSpecialType(SpecialType.System_Object) : target.ReturnType));
        }
        IRMethod method = GetMethod(target, typeClassArguments);
        return new IRCall(method, method.IsStatic ? null : instance, arguments, isVirtual && method.IsVirtual);
    }

    /// <summary>
    /// An argument for a parameter with [ConstantExpected] has to be a constant where the method
    /// has no body: such a parameter is the immediate operand of an instruction (the intrinsics
    /// classes), which is written into the instruction itself. .NET takes a value that is only
    /// known while the program runs and picks the instruction then; CS2X refuses it.
    /// </summary>
    private void CheckConstantArguments(IInvocationOperation invocation)
    {
        if (!invocation.TargetMethod.IsExtern) return;
        foreach (IArgumentOperation argument in invocation.Arguments)
        {
            if (argument.Parameter is not IParameterSymbol parameter || argument.Value.ConstantValue.HasValue) continue;
            foreach (AttributeData attribute in parameter.GetAttributes())
            {
                if (attribute.AttributeClass is not { Name: "ConstantExpectedAttribute" } type || type.ContainingNamespace.ToDisplayString() != "System.Diagnostics.CodeAnalysis") continue;
                Report("CS2X2001", "The argument for '" + parameter.Name + "' of '" + invocation.TargetMethod.ContainingType.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat) + "." + invocation.TargetMethod.Name +
                    "' has to be a constant: it is the immediate operand of an instruction, which is part of the instruction itself", argument.Syntax.GetLocation());
            }
        }
    }

    private IRExpression LowerInvocation(IInvocationOperation invocation)
    {
        IMethodSymbol original = invocation.TargetMethod;
        IMethodSymbol target = Substitute(original, _ctx.TypeMap);

        if (target.MethodKind == MethodKind.LocalFunction)
        {
            IRMethod localFunction = GetLocalFunction(target);
            IRExpression[] localArguments = LowerArguments(target.OriginalDefinition, invocation.Arguments, out _, out int[]? localWritten);
            for (int i = 0; i < localArguments.Length; i++)
            {
                if (!localFunction.Parameters[i].IsByReference) localArguments[i] = Coerce(localArguments[i], localFunction.Parameters[i].Type);
            }
            return OfferWrittenOrder(
                new IRCall(localFunction, localFunction.IsStatic ? null : EnvironmentReference(localFunction.DeclaringType), localArguments, false),
                localWritten);
        }

        CheckConstantArguments(invocation);

        if (NullableUnderlying(target.ContainingType) != null && LowerNullableCall(invocation, target) is { } nullableCall) return nullableCall;

        if (invocation.Instance != null && RefusesObjectEquals(target, SymbolOf(invocation.Instance))) return new IRLiteral(BooleanType, false);
        if (LowerEqualityComparerCall(invocation, target) is { } compared) return compared;
        if (LowerNumericCall(invocation, target) is { } computed) return computed;

        bool reduced = original.ReducedFrom != null && invocation.Instance != null;
        IRExpression? instance = invocation.Instance != null ? Expr(invocation.Instance) : null;
        IRExpression[] arguments = reduced
            ? LowerArguments(target, invocation.Arguments, out ImmutableArray<ITypeSymbol> typeClassArguments, out int[]? written, 1, instance)
            : LowerArguments(target, invocation.Arguments, out typeClassArguments, out written);
        if (reduced) instance = null;

        return OfferWrittenOrder(MakeCall(target, instance, arguments, typeClassArguments, invocation.IsVirtual), written);
    }

    private IRExpression LowerObjectCreation(IObjectCreationOperation creation)
    {
        if (NullableUnderlying(SymbolOf(creation)) is { } nullable) return LowerNullableCreation(creation, nullable);

        IRType type = TypeOf(creation.Type);
        IRExpression result;
        if (creation.Constructor == null || (type.IsValueType && creation.Constructor.IsImplicitlyDeclared))
        {
            result = new IRDefault(type);
        }
        else
        {
            IMethodSymbol constructor = Substitute(creation.Constructor, _ctx.TypeMap);
            IRExpression[] arguments = LowerArguments(constructor, creation.Arguments, out ImmutableArray<ITypeSymbol> typeClassArguments, out int[]? written);
            IRMethod method = GetMethod(constructor, typeClassArguments);
            result = method.IsNativeFactory
                ? new IRCall(method, null, arguments, false)
                : new IRNewObject(type, method, arguments);
            OfferWrittenOrder(result, written);
        }

        if (creation.Initializer == null || creation.Initializer.Initializers.Length == 0) return result;

        var temporary = new IRLocalReference(NewTemporary(type));
        var effects = new List<IRExpression> { new IRAssignment(temporary, result) };
        _ctx.ImplicitReceivers.Push(() => temporary);
        try
        {
            LowerInitializers(creation.Initializer, effects);
        }
        finally
        {
            _ctx.ImplicitReceivers.Pop();
        }
        return new IRSequence(effects, temporary);
    }

    /// <summary>
    /// The members of an object initializer, as effects on the object on top of the receivers. A
    /// nested initializer ("Inner = { A = 1, B = 2 }") makes no object: it initializes the one the
    /// member holds, and C# reads the member once for each of its members ("temp.Inner.A = 1;
    /// temp.Inner.B = 2;"). The index arguments of a member that is an indexer are evaluated once.
    /// </summary>
    private void LowerInitializers(IObjectOrCollectionInitializerOperation initializers, List<IRExpression> effects)
    {
        foreach (IOperation initializer in initializers.Initializers)
        {
            if (initializer is not IMemberInitializerOperation member)
            {
                effects.Add(Expr(initializer));
                continue;
            }

            Func<IRExpression>? receiver = MemberReceiver(member.InitializedMember, effects);
            if (receiver == null)
            {
                Unsupported("This nested initializer", initializer.Syntax);
                continue;
            }
            _ctx.ImplicitReceivers.Push(receiver);
            try
            {
                LowerInitializers(member.Initializer, effects);
            }
            finally
            {
                _ctx.ImplicitReceivers.Pop();
            }
        }
    }

    /// <summary>What reads the member a nested initializer initializes, each time it is asked: the member of the object the enclosing initializer writes to.</summary>
    private Func<IRExpression>? MemberReceiver(IOperation member, List<IRExpression> effects)
    {
        Func<IRExpression> outer = _ctx.ImplicitReceivers.Peek();

        // The member is lowered as any read of it, with the enclosing object as the implicit receiver.
        T Read<T>(Func<T> read)
        {
            _ctx.ImplicitReceivers.Push(outer);
            try
            {
                return read();
            }
            finally
            {
                _ctx.ImplicitReceivers.Pop();
            }
        }

        switch (member)
        {
            case IFieldReferenceOperation:
            case IPropertyReferenceOperation { Arguments.Length: 0 }:
                return () => Read(() => Expr(member));

            case IPropertyReferenceOperation indexer:
                {
                    IPropertySymbol property = Substitute(indexer.Property, _ctx.TypeMap);
                    if (property.GetMethod == null) return null;
                    IRExpression[] arguments = Read(() => LowerIndexArguments(property, indexer.Arguments, out _, out _));
                    for (int i = 0; i < arguments.Length; i++) arguments[i] = Stabilize(arguments[i], effects);
                    return () => Read(() =>
                    {
                        IPropertySymbol resolved = ResolveProperty(indexer, out IRExpression? instance);
                        var held = new IRExpression[arguments.Length];
                        for (int i = 0; i < held.Length; i++) held[i] = Repeat(arguments[i]);
                        return MakeCall(resolved.GetMethod!, instance, held, ImmutableArray<ITypeSymbol>.Empty, !IsBaseAccess(indexer.Instance));
                    });
                }

            default:
                return null;
        }
    }

    private IRExpression LowerArrayCreation(IArrayCreationOperation creation)
    {
        IRType type = TypeOf(creation.Type);
        if (creation.DimensionSizes.Length != 1 || type.Kind != IRTypeKind.Array)
        {
            Unsupported("Multi-dimensional arrays");
            return new IRLiteral(type, null);
        }

        IRExpression length = Convert(Expr(creation.DimensionSizes[0]), Int32Type, isExplicit: true);
        List<IRExpression>? elements = null;
        if (creation.Initializer != null)
        {
            elements = new List<IRExpression>();
            foreach (IOperation element in creation.Initializer.ElementValues)
            {
                elements.Add(Coerce(Expr(element), type.ElementType!));
            }
        }
        return new IRNewArray(type, length, elements);
    }

    private IRExpression LowerDelegateCreation(IDelegateCreationOperation creation)
    {
        IRType delegateType = TypeOf(creation.Type);
        if (creation.Target is not IMethodReferenceOperation reference)
        {
            Unsupported("Lambdas and anonymous methods (use a local function or a method instead)");
            return new IRLiteral(delegateType, null);
        }

        IMethodSymbol target = Substitute(reference.Method, _ctx.TypeMap);
        if (target.MethodKind == MethodKind.LocalFunction)
        {
            IRMethod localFunction = GetLocalFunction(target);
            return new IRDelegateCreation(delegateType, localFunction.IsStatic ? null : EnvironmentReference(localFunction.DeclaringType), localFunction, false);
        }

        if (reference.Method.ReducedFrom != null)
        {
            Unsupported("Creating a delegate from an extension method called on an instance");
            return new IRLiteral(delegateType, null);
        }

        IRExpression? instance = reference.Instance != null && !target.IsStatic ? Expr(reference.Instance) : null;
        bool isVirtual = reference.IsVirtual;
        ResolveDispatch(ref target, ref instance, ref isVirtual);
        if (instance != null && instance.Type.IsValueType)
        {
            Unsupported("Creating a delegate from an instance method of a value type");
            return new IRLiteral(delegateType, null);
        }
        if (target.Parameters.Any(parameter => parameter.Type.TypeKind == TypeKind.Interface))
        {
            Report(TypeClassId, "A method with an interface (Type Class) parameter cannot be converted to a delegate.", _currentLocation);
            return new IRLiteral(delegateType, null);
        }

        IRMethod method = GetMethod(target);
        return new IRDelegateCreation(delegateType, instance, method, isVirtual && method.IsVirtual);
    }

    // ---------------------------------------------------------------------------------------------
    // Properties
    // ---------------------------------------------------------------------------------------------

    private IPropertySymbol ResolveProperty(IPropertyReferenceOperation reference, out IRExpression? instance)
    {
        IPropertySymbol property = Substitute(reference.Property, _ctx.TypeMap);
        instance = reference.Instance != null && !property.IsStatic ? Expr(reference.Instance) : null;

        if (property.ContainingType.TypeKind == TypeKind.Interface && instance?.Type.Symbol is ITypeSymbol receiver)
        {
            if (receiver.FindImplementationForInterfaceMember(property) is IPropertySymbol implementation)
            {
                property = implementation;
            }
            else
            {
                Report(TypeClassId, $"Type '{instance.Type.FullName}' does not implement '{property.ToDisplayString()}'.", _currentLocation);
            }
        }
        return property;
    }

    private IRField? BackingField(IPropertySymbol property)
    {
        IFieldSymbol? definition = FindBackingField(property);
        if (definition == null) return null;
        return GetField(FindMember(property.ContainingType, definition));
    }

    private static bool IsBaseAccess(IOperation? instance) => instance?.Syntax is BaseExpressionSyntax;

    private IRExpression[] LowerIndexArguments(IPropertySymbol property, ImmutableArray<IArgumentOperation> arguments, out int[]? writtenOrder)
    {
        return LowerIndexArguments(property, arguments, out writtenOrder, out _);
    }

    /// <summary>
    /// The index arguments in parameter order. <paramref name="writtenPositions"/> is the positions of
    /// those that are written, in the order they are written; <paramref name="writtenOrder"/> is the
    /// same when that is not parameter order, and null when it is.
    /// </summary>
    private IRExpression[] LowerIndexArguments(IPropertySymbol property, ImmutableArray<IArgumentOperation> arguments, out int[]? writtenOrder, out int[] writtenPositions)
    {
        var result = new IRExpression[property.Parameters.Length];
        var written = new List<int>();
        foreach (IArgumentOperation argument in arguments)
        {
            if (argument.Parameter == null) continue;
            int ordinal = argument.Parameter.Ordinal;
            result[ordinal] = Coerce(Expr(argument.Value), GetType(property.Parameters[ordinal].Type));
            if (argument.ArgumentKind != ArgumentKind.DefaultValue) written.Add(ordinal);
        }
        for (int i = 0; i < result.Length; i++) result[i] ??= new IRDefault(GetType(property.Parameters[i].Type));
        writtenOrder = OutOfParameterOrder(written);
        writtenPositions = written.ToArray();
        return result;
    }

    /// <summary>
    /// The value of a condition that the type arguments of the method being compiled decide, or
    /// null when it is an ordinary condition. Such a condition is a property of
    /// CS2X.TypeTraits&lt;T&gt; ("CS2X.TypeTraits&lt;TKey&gt;.IsString"), or those joined with
    /// "!", "&amp;&amp;" and "||". Generic types unfold into one copy per combination of type
    /// arguments, so in each copy the answer is a constant, and an "if" over it keeps one branch
    /// (see the statement lowering). A core library uses it where a collection has a faster
    /// form for some types, a native map with string keys for example.
    ///   IsString          T is string.
    ///   IsInteger         T is bool, char, an integer type of any width, or an enum.
    ///   IsFloatingPoint   T is float or double.
    ///   IsReferenceType   T is a class, string and arrays included.
    /// </summary>
    private bool? TypeTraitOf(IOperation condition)
    {
        switch (condition)
        {
            case IParenthesizedOperation parenthesized:
                return TypeTraitOf(parenthesized.Operand);

            case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not, OperatorMethod: null } not:
                return TypeTraitOf(not.Operand) is bool operand ? !operand : null;

            case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr, OperatorMethod: null } binary:
                {
                    if (TypeTraitOf(binary.LeftOperand) is not bool left || TypeTraitOf(binary.RightOperand) is not bool right) return null;
                    return binary.OperatorKind == BinaryOperatorKind.ConditionalAnd ? left && right : left || right;
                }

            case IBinaryOperation comparison:
                return NumericSizeTest(comparison);

            case IPropertyReferenceOperation { Instance: null } reference:
                {
                    INamedTypeSymbol traits = reference.Property.ContainingType;
                    if (traits.Name != "TypeTraits" || traits.TypeArguments.Length != 1 || traits.ContainingNamespace.ToDisplayString() != "CS2X") return null;

                    ITypeSymbol type = Substitute(traits.TypeArguments[0], _ctx.TypeMap);
                    if (type.TypeKind == TypeKind.TypeParameter)
                    {
                        Report(InternalId, $"'{reference.Property.ToDisplayString()}' was read where '{type.Name}' is not known.", _currentLocation);
                        return false;
                    }
                    SpecialType special = type.TypeKind == TypeKind.Enum && type is INamedTypeSymbol { EnumUnderlyingType: { } underlying }
                        ? underlying.SpecialType
                        : type.SpecialType;
                    switch (reference.Property.Name)
                    {
                        case "IsString":
                            return special == SpecialType.System_String;
                        case "IsInteger":
                            return special is SpecialType.System_Boolean or SpecialType.System_Char
                                or SpecialType.System_SByte or SpecialType.System_Byte
                                or SpecialType.System_Int16 or SpecialType.System_UInt16
                                or SpecialType.System_Int32 or SpecialType.System_UInt32
                                or SpecialType.System_Int64 or SpecialType.System_UInt64;
                        case "IsFloatingPoint":
                            return special is SpecialType.System_Single or SpecialType.System_Double;
                        case "IsReferenceType":
                            return type.IsReferenceType;
                        default:
                            Report(UnsupportedId, $"'{reference.Property.ToDisplayString()}' is not a type trait CS2X knows: IsString, IsInteger, IsFloatingPoint and IsReferenceType are.", _currentLocation);
                            return false;
                    }
                }

            default:
                return null;
        }
    }

    private IRExpression LowerPropertyRead(IPropertyReferenceOperation reference)
    {
        if (TypeTraitOf(reference) is bool trait) return new IRLiteral(BooleanType, trait);
        if (NumericConstant(reference) is { } constant) return constant;

        IPropertySymbol member = Substitute(reference.Property, _ctx.TypeMap);
        if (NullableUnderlying(member.ContainingType) != null) return LowerNullableProperty(reference, member);

        IPropertySymbol property = ResolveProperty(reference, out IRExpression? instance);
        if (GetNativeFieldName(property) is string path)
        {
            // C# lets a constructor assign a property written "{ get; }". This one has no storage, and
            // an assignment through the path would change the field it names (the length of an array).
            if (IsWritten(reference))
            {
                Report(UnsupportedId, $"Property '{property.ToDisplayString()}' is the field '{path}' under another name ([NativeFieldName]) and has no storage of its own: it cannot be assigned. Assign the field it names.", _currentLocation);
                return new IRDefault(GetType(property.Type));
            }
            return NativeField(property, instance, path);
        }
        IRField? field = BackingField(property);
        if (field != null) return new IRFieldAccess(field.IsStatic ? null : instance, field);

        if (property.GetMethod == null)
        {
            Unsupported($"Reading property '{property.Name}'");
            return new IRDefault(TypeOf(reference.Type));
        }

        IRExpression[] arguments = LowerIndexArguments(property, reference.Arguments, out int[]? written);
        return OfferWrittenOrder(MakeCall(property.GetMethod, instance, arguments, ImmutableArray<ITypeSymbol>.Empty, !IsBaseAccess(reference.Instance)), written);
    }

    /// <summary>
    /// Reads a property that has no index arguments, of an instance that is already lowered: its
    /// field when it is one, the field its [NativeFieldName] names, or a call of its get method.
    /// </summary>
    private IRExpression ReadProperty(IPropertySymbol property, IRExpression instance)
    {
        if (GetNativeFieldName(property) is string path) return NativeField(property, instance, path);
        IRField? field = BackingField(property);
        if (field != null) return new IRFieldAccess(field.IsStatic ? null : instance, field);
        if (property.GetMethod == null)
        {
            Unsupported($"Reading property '{property.Name}'");
            return new IRDefault(GetType(property.Type));
        }
        return MakeCall(property.GetMethod, instance, Array.Empty<IRExpression>(), ImmutableArray<ITypeSymbol>.Empty, isVirtual: true);
    }

    /// <summary>
    /// A property with [CS2X.NativeFieldName("a.b")] is another field under its own name: it has no
    /// storage and no accessor, and reading it reads field "a" of the instance and field "b" of that.
    /// Each part of the path is the name of a field (or of a property that is a field), in C# or
    /// as [CS2X.Native] names it for the target: "_items.length" is the length field of the array
    /// in "_items". The path is resolved here, so every emitter writes ordinary field accesses its
    /// own way and none knows the attribute.
    /// </summary>
    private IRExpression NativeField(IPropertySymbol property, IRExpression? instance, string path)
    {
        if (property.IsStatic || instance == null)
        {
            Report(UnsupportedId, $"[NativeFieldName] on the static property '{property.ToDisplayString()}' is not supported by CS2X: the path starts at an instance.", _currentLocation);
            return new IRDefault(GetType(property.Type));
        }

        IRExpression current = instance;
        foreach (string part in path.Split('.'))
        {
            IRExpression? next = NativeFieldPart(current, part.Trim());
            if (next == null)
            {
                Report(UnsupportedId, $"[NativeFieldName(\"{path}\")] on '{property.ToDisplayString()}': '{current.Type.FullName}' has no field '{part.Trim()}'.", _currentLocation);
                return new IRDefault(GetType(property.Type));
            }
            current = next;
        }

        IRType type = GetType(property.Type);
        if (!ReferenceEquals(current.Type, type) && !(current.Type.IsScalar && type.IsScalar))
        {
            Report(UnsupportedId, $"[NativeFieldName(\"{path}\")] on '{property.ToDisplayString()}': the field is a '{current.Type.FullName}', and the property a '{type.FullName}'.", _currentLocation);
            return new IRDefault(type);
        }
        return Coerce(current, type);
    }

    /// <summary>True for the target of an assignment of any kind, of "++" or "--", or of a deconstruction.</summary>
    private static bool IsWritten(IOperation operation)
    {
        IOperation child = operation;
        IOperation? parent = operation.Parent;
        while (parent is IParenthesizedOperation or ITupleOperation or IConversionOperation { IsImplicit: true })
        {
            child = parent;
            parent = parent.Parent;
        }
        return parent switch
        {
            IAssignmentOperation assignment => ReferenceEquals(assignment.Target, child),
            IIncrementOrDecrementOperation increment => ReferenceEquals(increment.Target, child),
            _ => false
        };
    }

    private IRExpression? NativeFieldPart(IRExpression target, string name)
    {
        ITypeSymbol? owner = target.Type.Kind == IRTypeKind.Array ? _main.GetSpecialType(SpecialType.System_Array) : target.Type.Symbol as ITypeSymbol;
        for (; owner != null; owner = owner.BaseType)
        {
            foreach (ISymbol member in owner.GetMembers())
            {
                if (member.IsStatic) continue;
                if (member.Name != name && GetNativeName(member.OriginalDefinition) != name) continue;
                IRField? field = member switch
                {
                    IFieldSymbol { IsImplicitlyDeclared: false, IsConst: false } declared => GetField(declared),
                    IPropertySymbol { IsIndexer: false } property when GetNativeFieldName(property) == null => BackingField(property),
                    _ => null
                };
                if (field != null) return new IRFieldAccess(target, field);
            }
        }
        return null;
    }

    private bool IsAccessorProperty(IOperation target, out IPropertyReferenceOperation reference)
    {
        reference = (target as IPropertyReferenceOperation)!;
        if (reference == null) return false;
        return !HasBackingFieldAfterResolution(reference);
    }

    private bool HasBackingFieldAfterResolution(IPropertyReferenceOperation reference)
    {
        IPropertySymbol property = Substitute(reference.Property, _ctx.TypeMap);
        if (property.ContainingType.TypeKind != TypeKind.Interface) return FindBackingField(property) != null;
        if (reference.Instance == null) return false;
        IOperation instanceOperation = reference.Instance;
        ITypeSymbol? receiver = instanceOperation is IParameterReferenceOperation parameter && _ctx.Parameters.TryGetValue(parameter.Parameter, out IRParameter? irParameter)
            ? irParameter.Type.Symbol as ITypeSymbol
            : instanceOperation.Type != null ? Substitute(instanceOperation.Type, _ctx.TypeMap) : null;
        return receiver?.FindImplementationForInterfaceMember(property) is IPropertySymbol implementation && FindBackingField(implementation) != null;
    }

    /// <summary>
    /// Writes a property that has accessor methods (an indexer, or a property with a get and a set
    /// method of its own). <paramref name="makeOperand"/> lowers the right-hand value, once; null
    /// for an increment. <paramref name="combine"/> makes the value to store from the current
    /// value (null for an assignment) and that operand; it is called once for each form and must
    /// lower nothing itself.
    ///
    /// For "??=" the current value is read, and the right-hand value is evaluated and written only
    /// when the current value is null.
    ///
    /// An assignment that is a statement is the call of the set accessor. Every other write is an
    /// <see cref="IRAccessorWrite"/>: the direct form is what is returned and stays in the body,
    /// and the lowered form, with the parts separated into locals in the order of C#, is built
    /// next to it for an emitter to take or leave. Nothing is decided here.
    /// </summary>
    private IRExpression LowerAccessorWrite(
        IPropertyReferenceOperation reference,
        IRAccessorWriteKind kind,
        bool resultUnused,
        bool isPostfix,
        Func<IRExpression>? makeOperand,
        Func<IRExpression?, IRExpression?, IRExpression> combine)
    {
        IPropertySymbol property = ResolveProperty(reference, out IRExpression? instance);
        IRType propertyType = GetType(property.Type);
        bool needsCurrent = kind != IRAccessorWriteKind.Assignment;
        if (property.SetMethod == null || (needsCurrent && property.GetMethod == null))
        {
            Unsupported($"Writing property '{property.Name}'");
            return new IRDefault(propertyType);
        }

        IRExpression[] arguments = LowerIndexArguments(property, reference.Arguments, out int[]? written, out int[] writtenPositions);
        bool isVirtual = !IsBaseAccess(reference.Instance);

        IRMethod? setter = null;
        IRExpression Setter(IRExpression? receiver, IRExpression[] indexArguments, IRExpression value)
        {
            var setterArguments = new IRExpression[indexArguments.Length + 1];
            indexArguments.CopyTo(setterArguments, 0);
            setterArguments[indexArguments.Length] = value;
            IRExpression call = MakeCall(property.SetMethod!, receiver, setterArguments, ImmutableArray<ITypeSymbol>.Empty, isVirtual);
            setter = (call as IRCall)?.Method;
            return call;
        }

        IRExpression Stored(IRExpression? currentValue, IRExpression? operandValue)
        {
            return Convert(combine(currentValue, operandValue), propertyType, isExplicit: true);
        }

        if (!needsCurrent && resultUnused)
        {
            IRExpression call = Setter(instance, arguments, Stored(null, makeOperand!()));
            if (written == null) return call;

            // The value is the last parameter of the setter, and it is written last.
            var setterWritten = new int[written.Length + 1];
            written.CopyTo(setterWritten, 0);
            setterWritten[written.Length] = arguments.Length;
            return OfferWrittenOrder(call, setterWritten);
        }

        // What the write evaluates, in the order of C#: the receiver (for a struct, what its storage
        // is found with), the index arguments as they are written, the current value, the operand.
        // Each is given the time the direct form evaluates it at, below.
        var receiverParts = new List<IRAccessorWrite.Evaluation>();
        bool receiverIsStorage = instance != null && instance.Type.IsValueType && IsStorage(instance);
        if (instance != null)
        {
            var operands = new List<IRExpression>();
            if (receiverIsStorage) IRWrittenArgument.AddStorageOperands(instance, operands);
            else operands.Add(instance);
            foreach (IRExpression part in operands) receiverParts.Add(new IRAccessorWrite.Evaluation(part));
        }
        var argumentParts = new IRAccessorWrite.Evaluation?[arguments.Length];
        var order = new List<IRWrittenArgument>();
        foreach (int position in writtenPositions)
        {
            argumentParts[position] = new IRAccessorWrite.Evaluation(arguments[position]);
            order.Add(new IRWrittenArgument(position, arguments[position], isByReference: false));
        }

        // The direct form. With the current value needed, the receiver and the arguments that
        // cannot be evaluated twice go into temporaries, in parameter order, and the others stay
        // where they are for the two calls to read. Without it (an assignment whose value is used)
        // the value is computed first and the set call made with it.
        int time = 0;
        var effects = new List<IRExpression>();
        IRExpression? directInstance = instance;
        IRExpression[] directArguments = (IRExpression[])arguments.Clone();
        var inPlace = new List<IRAccessorWrite.Evaluation>();
        if (needsCurrent)
        {
            if (instance != null)
            {
                directInstance = instance.Type.IsValueType ? StabilizeStorage(instance, effects) : Stabilize(instance, effects);
                foreach (IRAccessorWrite.Evaluation part in receiverParts)
                {
                    // A static field that is the storage of a struct is never copied to a temporary.
                    bool staysInPlace = IRAnalysis.IsRepeatable(part.Expression)
                        || (receiverIsStorage && part.Expression is IRFieldAccess { Instance: null });
                    if (staysInPlace) inPlace.Add(part);
                    else part.At(time++);
                }
            }
            for (int i = 0; i < arguments.Length; i++)
            {
                directArguments[i] = Stabilize(arguments[i], effects);
                if (argumentParts[i] is not { } part) continue;
                if (ReferenceEquals(directArguments[i], arguments[i])) inPlace.Add(part);
                else part.At(time++);
            }
            foreach (IRAccessorWrite.Evaluation part in inPlace) part.At(time++);
        }

        IRExpression? current = needsCurrent
            ? MakeCall(property.GetMethod!, directInstance, (IRExpression[])directArguments.Clone(), ImmutableArray<ITypeSymbol>.Empty, isVirtual)
            : null;
        var read = current != null ? new IRAccessorWrite.Evaluation(current, isRead: true) : null;
        read?.At(time++);

        // "??=": the write, with what is read first, for one form. The value is evaluated and the
        // set call made only when the current value is null.
        bool isCoalesce = kind == IRAccessorWriteKind.CoalesceAssignment;
        IRExpression Coalesce(List<IRExpression> formEffects, IRExpression? formInstance, IRExpression[] formArguments, IRExpression formCurrent, IRExpression value, IRLocalReference? held)
        {
            if (held == null)
            {
                var isNull = new IRBinary(BooleanType, IRBinaryOperator.Equal, formCurrent, new IRLiteral(propertyType, null));
                return Sequence(formEffects, new IRConditional(VoidType, isNull, Setter(formInstance, formArguments, Stored(null, value)), Nothing()));
            }
            formEffects.Add(new IRAssignment(held, formCurrent));
            var write = new IRSequence(
                new[] { new IRAssignment(held, Stored(null, value)), Setter(formInstance, formArguments, held) },
                held);
            var isSet = new IRBinary(BooleanType, IRBinaryOperator.NotEqual, held, new IRLiteral(propertyType, null));
            return new IRSequence(formEffects, new IRConditional(propertyType, isSet, held, write));
        }

        IRExpression? operand;
        IRLocalReference? result = null;
        IRExpression direct;
        if (isCoalesce)
        {
            if (!resultUnused) result = new IRLocalReference(NewTemporary(propertyType));
            operand = makeOperand!();
            direct = Coalesce(effects, directInstance, directArguments, current!, operand, result);
        }
        else if (resultUnused)
        {
            operand = makeOperand?.Invoke();
            direct = Sequence(effects, Setter(directInstance, directArguments, Stored(current, operand)));
        }
        else if (isPostfix && current != null)
        {
            result = new IRLocalReference(NewTemporary(propertyType));
            effects.Add(new IRAssignment(result, current));
            operand = makeOperand?.Invoke();
            effects.Add(Setter(directInstance, directArguments, Stored(result, operand)));
            direct = new IRSequence(effects, result);
        }
        else
        {
            result = new IRLocalReference(NewTemporary(propertyType));
            operand = makeOperand?.Invoke();
            effects.Add(new IRAssignment(result, Stored(current, operand)));
            effects.Add(Setter(directInstance, directArguments, result));
            direct = new IRSequence(effects, result);
        }

        var value = operand != null ? new IRAccessorWrite.Evaluation(operand) : null;
        value?.At(time++);
        if (needsCurrent)
        {
            // With the value of the expression used, and for "??=", the set call is a step of its
            // own, after the value: it reads again what stayed in place.
            if (!resultUnused || isCoalesce)
            {
                foreach (IRAccessorWrite.Evaluation part in inPlace) part.At(time++);
            }
        }
        else
        {
            // The set call, after the value: its receiver, then its arguments in parameter order.
            foreach (IRAccessorWrite.Evaluation part in receiverParts) part.At(time++);
            foreach (IRAccessorWrite.Evaluation? part in argumentParts) part?.At(time++);
        }

        var evaluations = new List<IRAccessorWrite.Evaluation>(receiverParts);
        foreach (int position in writtenPositions) evaluations.Add(argumentParts[position]!);
        if (read != null) evaluations.Add(read);
        if (value != null) evaluations.Add(value);

        // The lowered form: the receiver, then the arguments as they are written, each in a local
        // unless nothing in the write can change it, then the same read, value and write.
        var parts = new List<IRExpression>();
        if (instance != null) parts.Add(instance);
        foreach (int position in writtenPositions) parts.Add(arguments[position]);
        if (operand != null) parts.Add(operand);
        var held = new Holder(this, parts, isPart: true);
        IRExpression? loweredInstance = instance == null ? null : receiverIsStorage ? held.Storage(instance) : held.Value(instance);
        IRExpression[] loweredArguments = (IRExpression[])arguments.Clone();
        foreach (int position in writtenPositions) loweredArguments[position] = held.Value(arguments[position]);

        IRExpression lowered = direct;
        if (held.Effects.Count > 0)
        {
            var loweredEffects = new List<IRExpression>(held.Effects);
            IRExpression? loweredCurrent = needsCurrent
                ? MakeCall(property.GetMethod!, loweredInstance, (IRExpression[])loweredArguments.Clone(), ImmutableArray<ITypeSymbol>.Empty, isVirtual)
                : null;
            if (isCoalesce)
            {
                lowered = Coalesce(loweredEffects, loweredInstance, loweredArguments, loweredCurrent!, operand!, result);
            }
            else if (resultUnused)
            {
                lowered = new IRSequence(loweredEffects, Setter(loweredInstance, loweredArguments, Stored(loweredCurrent, operand)));
            }
            else if (isPostfix && loweredCurrent != null)
            {
                loweredEffects.Add(new IRAssignment(result!, loweredCurrent));
                loweredEffects.Add(Setter(loweredInstance, loweredArguments, Stored(result, operand)));
                lowered = new IRSequence(loweredEffects, result!);
            }
            else
            {
                loweredEffects.Add(new IRAssignment(result!, Stored(loweredCurrent, operand)));
                loweredEffects.Add(Setter(loweredInstance, loweredArguments, result!));
                lowered = new IRSequence(loweredEffects, result!);
            }
        }

        // Without the accessors as methods (an error that was reported) there is nothing to offer.
        if (setter == null || (needsCurrent && current is not IRCall)) return direct;

        var offer = new IRAccessorWrite(
            _ctx.Method, direct, lowered, held.Locals, kind, !resultUnused, (current as IRCall)?.Method, setter, instance, order, operand, evaluations);
        direct.Lowering = offer;
        _ctx.Method.AccessorWrites.Add(offer);
        return direct;
    }

    // ---------------------------------------------------------------------------------------------
    // Assignments
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// True when nothing uses the value of the expression: it is a statement, or what stands after
    /// the "?." of one ("node?.Count++;").
    /// </summary>
    private static bool IsResultUnused(IOperation operation)
    {
        IOperation current = operation;
        while (current.Parent is IConditionalAccessOperation access && ReferenceEquals(access.WhenNotNull, current)) current = access;
        return current.Parent is IExpressionStatementOperation;
    }

    private IRExpression LowerAssignment(ISimpleAssignmentOperation assignment)
    {
        if (assignment.IsRef) Unsupported("ref assignment");

        if (IsAccessorProperty(assignment.Target, out IPropertyReferenceOperation property))
        {
            return LowerAccessorWrite(
                property, IRAccessorWriteKind.Assignment, IsResultUnused(assignment), isPostfix: false,
                () => Expr(assignment.Value), (_, value) => value!);
        }

        if (assignment.Target is IDiscardOperation) return Expr(assignment.Value);

        IRExpression target = Expr(assignment.Target);
        return AssignedValue(new IRAssignment(target, Coerce(Expr(assignment.Value), target.Type)), IsValueUsed(assignment));
    }

    /// <summary>
    /// False for an expression that is a statement, and for the assignment of a member in an
    /// object initializer, whose value nothing reads.
    /// </summary>
    private static bool IsValueUsed(IOperation operation)
    {
        return !IsResultUnused(operation) && operation.Parent is not IObjectOrCollectionInitializerOperation;
    }

    /// <summary>
    /// An assignment that may be used as a value. In C# its value is the value that was written.
    /// Where the place is one another thread can reach and the value is used, a target language
    /// that takes the value from the place (C: a compiler may read it again) can give another one,
    /// so the assignment is an <see cref="IRAssignedValue"/>: the direct form, which is what is
    /// returned and stays in the body, is the assignment itself, and the lowered form, which takes
    /// the value from a local or from the constant or variable that was written, is built next to
    /// it for an emitter to take or leave. Nothing is decided here.
    /// </summary>
    private IRExpression AssignedValue(IRAssignment assignment, bool isValueUsed)
    {
        if (!isValueUsed || !ReadsSharedStorage(assignment.Target)) return assignment;

        IRExpression value = assignment.Value;
        IRLocal? held = null;
        IRExpression lowered;
        IRAssignment store;
        bool isReadAgain = value is IRLiteral or IRLocalReference { Local.IsByReference: false } or IRThis or IRParameterReference { Parameter.IsByReference: false };
        if (isReadAgain && ReferenceEquals(value.Type, assignment.Type))
        {
            store = new IRAssignment(assignment.Target, value);
            lowered = new IRSequence(new IRExpression[] { store }, Repeat(value));
        }
        else
        {
            held = new IRLocal("written" + _ctx.WrittenLocalCount++, assignment.Type, isTemporary: true);
            store = new IRAssignment(assignment.Target, new IRAssignment(new IRLocalReference(held), value));
            lowered = new IRSequence(new IRExpression[] { store }, new IRLocalReference(held));
        }

        var offer = new IRAssignedValue(_ctx.Method, assignment, lowered, store, held);
        assignment.Lowering = offer;
        _ctx.Method.AssignedValues.Add(offer);
        return assignment;
    }

    /// <summary>
    /// A compound assignment or a "++"/"--" with a built-in operator (<paramref name="direct"/>,
    /// one node) that may be used as a value. In C# the value of "place += v" and of "++place" is
    /// the value that was written, and the value of "place++" the one the new value was made
    /// from: the place is read once. Where the place is one another thread can reach and the
    /// value is used, a target language that takes the value from the place, or reads the place
    /// once for the value and once more for what it stores (C: a compiler may), can give another
    /// one, so the node is an <see cref="IRAssignedValue"/>: the direct form, which is what is
    /// returned and stays in the body, is the node itself, and the lowered form is built next to
    /// it for an emitter to take or leave. Nothing is decided here.
    ///
    /// The lowered form names the place twice, to read it and to write it, so what the place is
    /// found with is evaluated once, ahead of both, into locals of the lowered form where
    /// <paramref name="value"/> could change it or it is no variable ("part0", ...). Then
    /// "place = written0 = (T)next(place)", whose value is written0, or for "place++"
    /// "read0 = place; place = (T)next(read0)", whose value is read0. <paramref name="next"/>
    /// makes the new value from the one that is there and lowers nothing.
    ///
    /// Every other such write (a statement, a write to a variable of the method) is an
    /// <see cref="IRCompoundWrite"/>, built by <see cref="CompoundWrite"/>.
    /// </summary>
    private IRExpression CompoundValue(
        IRExpression direct, IRAssignedValueKind kind, IRExpression target, IRExpression? value, bool isPostfix, bool isValueUsed,
        Func<IRExpression, IRExpression> next)
    {
        if (!isValueUsed || !ReadsSharedStorage(target) || target is not (IRFieldAccess or IRArrayElement or IRParameterReference))
        {
            return CompoundWrite(direct, target, value, isPostfix && isValueUsed, isValueUsed, next);
        }

        var parts = new Holder(this, value != null ? new List<IRExpression> { value } : new List<IRExpression>(), isPart: true);
        IRExpression storage = parts.Storage(target);
        var effects = new List<IRExpression>(parts.Effects);
        IRLocal held;
        IRExpression read = Repeat(storage);
        IRAssignment write;
        if (isPostfix)
        {
            held = new IRLocal("read" + _ctx.ReadLocalCount++, target.Type, isTemporary: true);
            effects.Add(new IRAssignment(new IRLocalReference(held), read));
            write = new IRAssignment(storage, Convert(next(new IRLocalReference(held)), target.Type, isExplicit: true));
        }
        else
        {
            held = new IRLocal("written" + _ctx.WrittenLocalCount++, target.Type, isTemporary: true);
            IRExpression made = Convert(next(read), target.Type, isExplicit: true);
            write = new IRAssignment(storage, new IRAssignment(new IRLocalReference(held), made));
        }
        effects.Add(write);

        var locals = new List<IRLocal>(parts.Locals) { held };
        var offer = new IRAssignedValue(_ctx.Method, direct, kind, target, new IRSequence(effects, new IRLocalReference(held)), read, write, held, locals);
        direct.Lowering = offer;
        _ctx.Method.AssignedValues.Add(offer);
        return direct;
    }

    /// <summary>
    /// A compound assignment or a "++"/"--" with a built-in operator (<paramref name="direct"/>,
    /// one node) that is a statement, or that writes a place no other thread reaches. A target
    /// language that has the operator writes the node as it is. One that has not, or whose
    /// operator computes something else, writes the read, the operation and the write, so the
    /// node is an <see cref="IRCompoundWrite"/>: the direct form, which is what is returned and
    /// stays in the body, is the node itself, and the lowered form is built next to it for an
    /// emitter to take or leave. Nothing is decided here.
    ///
    /// The lowered form names the place twice, so what the place is found with is evaluated
    /// once, ahead of both, into locals of the lowered form where <paramref name="value"/> could
    /// change it or it is no variable ("place0", ...). Then "place = (T)next(place)", a plain
    /// assignment, or for a "place++" whose value is used "old0 = place; place = (T)next(old0)",
    /// whose value is old0. What a target evaluates before it names the place (a sequence) is
    /// evaluated first in both forms.
    /// </summary>
    private IRExpression CompoundWrite(
        IRExpression direct, IRExpression target, IRExpression? value, bool isPostfix, bool isValueUsed,
        Func<IRExpression, IRExpression> next)
    {
        var effects = new List<IRExpression>();
        IRExpression place = target;
        while (place is IRSequence sequence)
        {
            effects.AddRange(sequence.Effects);
            place = sequence.Value;
        }
        if (place is not (IRLocalReference or IRParameterReference or IRFieldAccess or IRArrayElement)) return direct;

        var parts = new Holder(this, value != null ? new List<IRExpression> { value } : new List<IRExpression>(), isPlace: true);
        IRExpression storage = parts.Storage(place);
        effects.AddRange(parts.Effects);
        var locals = new List<IRLocal>(parts.Locals);
        IRExpression read = Repeat(storage);
        IRAssignment write;
        IRLocal? old = null;
        IRExpression lowered;
        if (isPostfix)
        {
            old = new IRLocal("old" + _ctx.OldLocalCount++, place.Type, isTemporary: true);
            locals.Add(old);
            effects.Add(new IRAssignment(new IRLocalReference(old), read));
            write = new IRAssignment(storage, Convert(next(new IRLocalReference(old)), place.Type, isExplicit: true));
            effects.Add(write);
            lowered = new IRSequence(effects, new IRLocalReference(old));
        }
        else
        {
            write = new IRAssignment(storage, Convert(next(read), place.Type, isExplicit: true));
            lowered = effects.Count > 0 ? new IRSequence(effects, write) : write;
        }

        var offer = new IRCompoundWrite(_ctx.Method, direct, target, lowered, read, write, old, isValueUsed, locals);
        direct.Lowering = offer;
        _ctx.Method.CompoundWrites.Add(offer);
        return direct;
    }

    private static IRBinaryOperator? MapBinaryOperator(BinaryOperatorKind kind)
    {
        return kind switch
        {
            BinaryOperatorKind.Add => IRBinaryOperator.Add,
            BinaryOperatorKind.Subtract => IRBinaryOperator.Subtract,
            BinaryOperatorKind.Multiply => IRBinaryOperator.Multiply,
            BinaryOperatorKind.Divide => IRBinaryOperator.Divide,
            BinaryOperatorKind.Remainder => IRBinaryOperator.Remainder,
            BinaryOperatorKind.LeftShift => IRBinaryOperator.ShiftLeft,
            BinaryOperatorKind.RightShift => IRBinaryOperator.ShiftRight,
            BinaryOperatorKind.And => IRBinaryOperator.BitwiseAnd,
            BinaryOperatorKind.Or => IRBinaryOperator.BitwiseOr,
            BinaryOperatorKind.ExclusiveOr => IRBinaryOperator.ExclusiveOr,
            BinaryOperatorKind.ConditionalAnd => IRBinaryOperator.LogicalAnd,
            BinaryOperatorKind.ConditionalOr => IRBinaryOperator.LogicalOr,
            BinaryOperatorKind.Equals => IRBinaryOperator.Equal,
            BinaryOperatorKind.NotEquals => IRBinaryOperator.NotEqual,
            BinaryOperatorKind.LessThan => IRBinaryOperator.LessThan,
            BinaryOperatorKind.LessThanOrEqual => IRBinaryOperator.LessThanOrEqual,
            BinaryOperatorKind.GreaterThan => IRBinaryOperator.GreaterThan,
            BinaryOperatorKind.GreaterThanOrEqual => IRBinaryOperator.GreaterThanOrEqual,
            _ => null
        };
    }

    private IRExpression CallOperator(IMethodSymbol operatorMethod, params IRExpression[] operands)
    {
        IMethodSymbol method = Substitute(operatorMethod, _ctx.TypeMap);
        if (method.ContainingType.TypeKind == TypeKind.Interface)
        {
            Unsupported("Static interface members");
            return new IRDefault(ErrorType());
        }
        IRMethod irMethod = GetMethod(method);
        for (int i = 0; i < operands.Length; i++) operands[i] = Convert(operands[i], irMethod.Parameters[i].Type, isExplicit: true);
        return new IRCall(irMethod, null, operands, false);
    }

    private IRExpression LowerBinary(IBinaryOperation binary)
    {
        if (binary.IsLifted) return LowerLiftedBinary(binary);

        IRType type = TypeOf(binary.Type);
        if (binary.OperatorMethod != null)
        {
            return CallOperator(binary.OperatorMethod, Expr(binary.LeftOperand), Expr(binary.RightOperand));
        }

        if (binary.OperatorKind == BinaryOperatorKind.Add && ReferenceEquals(type, _program.StringType))
        {
            return StringConcat(ToStringOperand(binary.LeftOperand), ToStringOperand(binary.RightOperand));
        }

        IRBinaryOperator? op = MapBinaryOperator(binary.OperatorKind);
        if (op == null || type.Kind == IRTypeKind.Delegate)
        {
            Unsupported(type.Kind == IRTypeKind.Delegate ? "Combining delegates (multicast delegates)" : $"Operator '{binary.OperatorKind}'");
            return new IRDefault(type);
        }

        if (op is IRBinaryOperator.Equal or IRBinaryOperator.NotEqual && LowerValueNullComparison(binary, op == IRBinaryOperator.Equal) is { } known)
        {
            return known;
        }

        IRExpression left = Expr(binary.LeftOperand);
        IRExpression right = Expr(binary.RightOperand);
        if (op is IRBinaryOperator.Equal or IRBinaryOperator.NotEqual
            && ReferenceEquals(left.Type, _program.StringType) && ReferenceEquals(right.Type, _program.StringType)
            && left is not IRLiteral { Value: null } && right is not IRLiteral { Value: null })
        {
            // Roslyn treats == on strings as a built-in operator, so no operator method is attached.
            // It compares the text; a comparison with the null literal stays a pointer comparison.
            IRExpression equal = StringEquals(left, right, type);
            return op == IRBinaryOperator.Equal ? equal : new IRUnary(type, IRUnaryOperator.LogicalNot, equal);
        }
        if (op is IRBinaryOperator.Equal or IRBinaryOperator.NotEqual && left.Type.IsReferenceType && right.Type.IsReferenceType
            && !ReferenceEquals(left.Type, right.Type))
        {
            left = Coerce(left, _program.ObjectType!);
            right = Coerce(right, _program.ObjectType!);
        }
        return new IRBinary(type, op.Value, left, right);
    }

    /// <summary>
    /// "value == null" where the value is of a type parameter that is a value type in this copy of
    /// the method. C# compares such a value as an object; here it is no object: a nullable value
    /// is asked for its flag, and any other value type is never null. Null for every other comparison.
    /// </summary>
    private IRExpression? LowerValueNullComparison(IBinaryOperation binary, bool isEqual)
    {
        static IOperation Plain(IOperation operation)
        {
            while (true)
            {
                if (operation is IParenthesizedOperation parenthesized) operation = parenthesized.Operand;
                else if (operation is IConversionOperation { OperatorMethod: null, IsTryCast: false } conversion && conversion.Conversion.IsImplicit
                    && conversion.Type?.SpecialType == SpecialType.System_Object) operation = conversion.Operand;
                else return operation;
            }
        }

        static bool IsNull(IOperation operation) => operation.Type == null || (operation.ConstantValue.HasValue && operation.ConstantValue.Value == null);

        IOperation left = Plain(binary.LeftOperand);
        IOperation right = Plain(binary.RightOperand);
        IOperation? other = IsNull(right) ? left : IsNull(left) ? right : null;
        if (other == null || IsNull(other)) return null;
        ITypeSymbol? symbol = SymbolOf(other);
        if (symbol == null || !symbol.IsValueType) return null;

        IRExpression value = Expr(other);
        if (value.Type.IsNullable) return isEqual ? HasNoValue(value) : HasValue(value);
        var result = new IRLiteral(BooleanType, !isEqual);
        return IRAnalysis.HasSideEffects(value) ? new IRSequence(new[] { value }, result) : result;
    }

    private IRExpression LowerUnary(IUnaryOperation unary)
    {
        if (unary.IsLifted) return LowerLiftedUnary(unary);

        IRType type = TypeOf(unary.Type);
        if (unary.OperatorMethod != null) return CallOperator(unary.OperatorMethod, Expr(unary.Operand));

        IRUnaryOperator? op = MapUnaryOperator(unary.OperatorKind);
        if (op == null)
        {
            Unsupported($"Operator '{unary.OperatorKind}'");
            return new IRDefault(type);
        }
        return new IRUnary(type, op.Value, Expr(unary.Operand));
    }

    private IRExpression LowerCompoundAssignment(ICompoundAssignmentOperation compound)
    {
        IRType resultType = TypeOf(compound.Type);
        bool isStringConcat = compound.OperatorMethod == null && compound.OperatorKind == BinaryOperatorKind.Add && ReferenceEquals(resultType, _program.StringType);
        if (resultType.Kind == IRTypeKind.Delegate && compound.OperatorMethod == null)
        {
            Unsupported("Combining delegates (multicast delegates and events)");
            return new IRDefault(resultType);
        }

        // The right-hand value, lowered once, and what the operator makes of the current value
        // and it. The second lowers nothing, so a write through accessors can make it twice.
        IRExpression Operand()
        {
            return isStringConcat ? ToStringOperand(compound.Value) : Expr(compound.Value);
        }

        IRExpression CombineWith(IRExpression current, IRExpression value)
        {
            if (compound.OperatorMethod != null) return CallOperator(compound.OperatorMethod, current, value);
            if (isStringConcat) return StringConcat(current, value);
            IRBinaryOperator? binaryOperator = MapBinaryOperator(compound.OperatorKind);
            if (binaryOperator == null)
            {
                Unsupported($"Operator '{compound.OperatorKind}'");
                return current;
            }
            IRType operationType = value.Type.IsScalar && current.Type.IsScalar && binaryOperator is not (IRBinaryOperator.ShiftLeft or IRBinaryOperator.ShiftRight)
                ? value.Type
                : current.Type;
            return new IRBinary(operationType, binaryOperator.Value, Convert(current, operationType, isExplicit: true), value);
        }

        IRExpression Combine(IRExpression current) => CombineWith(current, Operand());

        if (compound.IsLifted && NullableUnderlying(SymbolOf(compound.Target)) is { } nullable)
        {
            return LowerLiftedWrite(
                compound.Target, nullable, IsValueUsed(compound), isPostfix: false,
                compound.Value, (current, value) => CombineWith(current, value!));
        }

        if (IsAccessorProperty(compound.Target, out IPropertyReferenceOperation property))
        {
            return LowerAccessorWrite(
                property, IRAccessorWriteKind.CompoundAssignment, IsResultUnused(compound), isPostfix: false,
                Operand, (current, value) => CombineWith(current!, value!));
        }

        IRExpression target = Expr(compound.Target);
        if (compound.OperatorMethod == null && !isStringConcat)
        {
            IRBinaryOperator? binaryOperator = MapBinaryOperator(compound.OperatorKind);
            if (binaryOperator == null || binaryOperator is IRBinaryOperator.LogicalAnd or IRBinaryOperator.LogicalOr)
            {
                Unsupported($"Operator '{compound.OperatorKind}'");
                return target;
            }
            IRExpression operand = Expr(compound.Value);
            return CompoundValue(
                new IRCompoundAssignment(binaryOperator.Value, target, operand), IRAssignedValueKind.CompoundAssignment, target, operand,
                isPostfix: false, IsValueUsed(compound), current => CombineWith(current, operand));
        }

        var effects = new List<IRExpression>();
        IRExpression storage = StabilizeStorage(target, effects);
        return Sequence(effects, AssignedValue(new IRAssignment(storage, Convert(Combine(storage), storage.Type, isExplicit: true)), IsValueUsed(compound)));
    }

    private IRExpression LowerIncrement(IIncrementOrDecrementOperation increment)
    {
        bool isDecrement = increment.Kind == OperationKind.Decrement;
        bool unused = IsResultUnused(increment);
        IRExpression Step(IRExpression current)
        {
            if (increment.OperatorMethod != null) return CallOperator(increment.OperatorMethod, current);
            IRType stepType = current.Type.IsFloatingPoint || current.Type.ScalarPrimitive is IRPrimitive.Int64 or IRPrimitive.UInt64 or IRPrimitive.UInt32
                ? current.Type
                : Int32Type;
            object one = stepType.ScalarPrimitive switch
            {
                IRPrimitive.Single => 1f,
                IRPrimitive.Double => 1d,
                _ => 1
            };
            return new IRBinary(stepType, isDecrement ? IRBinaryOperator.Subtract : IRBinaryOperator.Add, Convert(current, stepType, isExplicit: true), new IRLiteral(stepType, one));
        }

        if (increment.IsLifted && NullableUnderlying(SymbolOf(increment.Target)) is { } nullable)
        {
            return LowerLiftedWrite(increment.Target, nullable, IsValueUsed(increment), increment.IsPostfix, operand: null, (current, _) => Step(current));
        }

        if (IsAccessorProperty(increment.Target, out IPropertyReferenceOperation property))
        {
            return LowerAccessorWrite(
                property, IRAccessorWriteKind.Increment, unused, increment.IsPostfix,
                makeOperand: null, (current, _) => Step(current!));
        }

        IRExpression target = Expr(increment.Target);
        if (increment.OperatorMethod == null)
        {
            bool isPostfix = increment.IsPostfix && !unused;
            return CompoundValue(
                new IRIncrement(target, isDecrement, isPostfix) { IsWrittenPostfix = increment.IsPostfix }, IRAssignedValueKind.Increment, target, value: null,
                isPostfix, IsValueUsed(increment), Step);
        }

        var effects = new List<IRExpression>();
        IRExpression storage = StabilizeStorage(target, effects);
        if (!increment.IsPostfix || unused)
        {
            return Sequence(effects, AssignedValue(new IRAssignment(storage, Convert(Step(storage), storage.Type, isExplicit: true)), !unused));
        }

        var old = new IRLocalReference(NewTemporary(storage.Type));
        effects.Add(new IRAssignment(old, storage));
        effects.Add(new IRAssignment(storage, Convert(Step(old), storage.Type, isExplicit: true)));
        return new IRSequence(effects, old);
    }

    // ---------------------------------------------------------------------------------------------
    // Strings
    // ---------------------------------------------------------------------------------------------

    private IMethodSymbol? FindStringMethod(string name, int parameterCount)
    {
        INamedTypeSymbol stringType = _main.GetSpecialType(SpecialType.System_String);
        foreach (IMethodSymbol method in stringType.GetMembers(name).OfType<IMethodSymbol>())
        {
            if (method.IsStatic && method.Parameters.Length == parameterCount
                && method.Parameters.All(parameter => parameter.Type.SpecialType == SpecialType.System_String))
            {
                return method;
            }
        }
        return null;
    }

    private IRExpression StringConcat(IRExpression left, IRExpression right)
    {
        IMethodSymbol? concat = FindStringMethod("Concat", 2);
        if (concat == null)
        {
            Report(InternalId, "CoreLib is missing 'string.Concat(string, string)'.", _currentLocation);
            return left;
        }
        return new IRCall(GetMethod(concat), null, new[] { left, right }, false);
    }

    private IRExpression StringEquals(IRExpression left, IRExpression right, IRType boolean)
    {
        IMethodSymbol? equals = FindStringMethod("op_Equality", 2) ?? FindStringMethod("Equals", 2);
        if (equals == null)
        {
            Report(InternalId, "CoreLib is missing 'string.Equals(string, string)'.", _currentLocation);
            return new IRLiteral(boolean, false);
        }
        return new IRCall(GetMethod(equals), null, new[] { left, right }, false);
    }

    private IRExpression ToStringOperand(IOperation operation)
    {
        while (operation is IConversionOperation { OperatorMethod: null } conversion
            && conversion.Conversion.IsImplicit
            && conversion.Type?.SpecialType == SpecialType.System_Object)
        {
            operation = conversion.Operand;
        }

        if (operation.Type != null && Substitute(operation.Type, _ctx.TypeMap).TypeKind == TypeKind.Interface)
        {
            operation = StripInterfaceConversions(operation);
        }

        IRExpression value = Expr(operation);
        if (ReferenceEquals(value.Type, _program.StringType)) return value;
        if (value is IRLiteral { Value: null }) return new IRLiteral(_program.StringType!, null);
        return CallToString(value);
    }

    private IRExpression CallToString(IRExpression value)
    {
        IMethodSymbol? toString = _main.GetSpecialType(SpecialType.System_Object).GetMembers("ToString")
            .OfType<IMethodSymbol>().FirstOrDefault(method => method.Parameters.Length == 0);
        if (toString == null)
        {
            Report(InternalId, "CoreLib is missing 'object.ToString()'.", _currentLocation);
            return new IRLiteral(_program.StringType!, null);
        }

        if (value.Type.IsValueType)
        {
            return MakeCall(toString, value, Array.Empty<IRExpression>(), ImmutableArray<ITypeSymbol>.Empty, true);
        }

        var effects = new List<IRExpression>();
        IRExpression stable = Stabilize(value, effects);
        IRExpression call = MakeCall(toString, stable, Array.Empty<IRExpression>(), ImmutableArray<ITypeSymbol>.Empty, true);
        var result = new IRConditional(
            _program.StringType!,
            new IRBinary(BooleanType, IRBinaryOperator.Equal, stable, new IRLiteral(stable.Type, null)),
            new IRLiteral(_program.StringType!, null),
            call);
        return Sequence(effects, result);
    }

    private IRExpression LowerInterpolatedString(IInterpolatedStringOperation interpolated)
    {
        IRExpression? result = null;
        foreach (IInterpolatedStringContentOperation part in interpolated.Parts)
        {
            IRExpression piece;
            switch (part)
            {
                case IInterpolatedStringTextOperation text:
                    piece = Expr(text.Text);
                    break;
                case IInterpolationOperation interpolation:
                    if (interpolation.Alignment != null || interpolation.FormatString != null)
                    {
                        Unsupported("Alignment and format specifiers in interpolated strings", interpolation.Syntax);
                    }
                    piece = ToStringOperand(interpolation.Expression);
                    break;
                default:
                    Unsupported("This interpolated string");
                    continue;
            }
            result = result == null ? piece : StringConcat(result, piece);
        }
        return result ?? new IRLiteral(_program.StringType!, "");
    }

    private IRExpression LengthOf(IRExpression arrayOrString)
    {
        INamedTypeSymbol owner = arrayOrString.Type.Kind == IRTypeKind.Array
            ? _main.GetSpecialType(SpecialType.System_Array)
            : _main.GetSpecialType(SpecialType.System_String);
        IPropertySymbol? length = owner.GetMembers("Length").OfType<IPropertySymbol>().FirstOrDefault();
        if (length == null)
        {
            Report(InternalId, $"CoreLib is missing '{owner.Name}.Length'.", _currentLocation);
            return new IRLiteral(Int32Type, 0);
        }

        IRField? field = BackingField(length);
        if (field != null) return new IRFieldAccess(arrayOrString, field);
        return MakeCall(length.GetMethod!, arrayOrString, Array.Empty<IRExpression>(), ImmutableArray<ITypeSymbol>.Empty, false);
    }

    private IRExpression StringCharAt(IRExpression text, IRExpression index)
    {
        IPropertySymbol? indexer = _main.GetSpecialType(SpecialType.System_String).GetMembers().OfType<IPropertySymbol>()
            .FirstOrDefault(property => property.IsIndexer && property.Parameters.Length == 1);
        if (indexer?.GetMethod == null)
        {
            Report(InternalId, "CoreLib is missing the 'string' indexer.", _currentLocation);
            return new IRDefault(GetType(_main.GetSpecialType(SpecialType.System_Char)));
        }
        return MakeCall(indexer.GetMethod, text, new[] { index }, ImmutableArray<ITypeSymbol>.Empty, false);
    }
}

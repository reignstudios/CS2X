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

    private static IRExpression MakeLiteral(IRType type, object? value)
    {
        if (value == null) return type.IsReferenceType ? new IRLiteral(type, null) : new IRDefault(type);
        return new IRLiteral(type, value);
    }

    private IRExpression Expr(IOperation operation)
    {
        Location? saved = _currentLocation;
        _currentLocation = operation.Syntax.GetLocation();
        try
        {
            if (operation.ConstantValue.HasValue)
            {
                if (operation.Type == null) return new IRLiteral(_program.ObjectType!, null);
                ITypeSymbol constantType = Substitute(operation.Type, _ctx.TypeMap);
                if (constantType.TypeKind != TypeKind.Interface && constantType.TypeKind != TypeKind.TypeParameter)
                {
                    return MakeLiteral(GetType(constantType), operation.ConstantValue.Value);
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
                    if (_ctx.ImplicitReceivers.Count > 0) return _ctx.ImplicitReceivers.Peek();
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
                    IRType target = TypeOf(isType.TypeOperand);
                    IRExpression result = operand.Type.IsValueType
                        ? new IRLiteral(BooleanType, ReferenceEquals(operand.Type, target))
                        : new IRIsInstance(BooleanType, operand, target);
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

            case IThrowOperation:
                Unsupported("Throw expressions (use a throw statement)");
                return new IRDefault(ErrorType());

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

            case IConditionalAccessOperation:
                Unsupported("The null-conditional operator (?.)");
                return new IRDefault(ErrorType());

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

        if (source.IsValueType && target.IsReferenceType)
        {
            if (ReferenceEquals(target, _program.ObjectType) || ReferenceEquals(target, _program.ValueTypeType) || source.IsSubclassOf(target))
            {
                return new IRCast(target, expression, IRCastKind.Box);
            }
        }
        else if (source.IsReferenceType && target.IsValueType)
        {
            return new IRCast(target, expression, IRCastKind.Unbox);
        }
        else if (ConvertTuple(expression, target, isExplicit) is { } tuple)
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

        if (conversion.OperatorMethod != null)
        {
            IMethodSymbol method = Substitute(conversion.OperatorMethod, _ctx.TypeMap);
            if (method.ContainingType.TypeKind == TypeKind.Interface)
            {
                Unsupported("Static interface members");
                return new IRDefault(GetType(targetSymbol));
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

        return Convert(operand, target, !conversion.Conversion.IsImplicit);
    }

    private IRExpression LowerCoalesce(ICoalesceOperation coalesce)
    {
        IRExpression value = Expr(coalesce.Value);
        IRType type = TypeOf(coalesce.Type);
        if (!value.Type.IsReferenceType)
        {
            Unsupported("'??' on a nullable value type");
            return new IRDefault(type);
        }

        var effects = new List<IRExpression>();
        IRExpression stable = Stabilize(value, effects);
        var result = new IRConditional(
            type,
            new IRBinary(BooleanType, IRBinaryOperator.NotEqual, stable, new IRLiteral(stable.Type, null)),
            Coerce(stable, type),
            Coerce(Expr(coalesce.WhenNull), type));
        return effects.Count > 0 ? new IRSequence(effects, result) : result;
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
    /// ... for the parts of a write through accessors), so a method whose places all stay direct
    /// is exactly what it was.
    /// </summary>
    private sealed class Holder
    {
        private readonly RoslynLoader _loader;
        private readonly bool _isPart;

        public Holder(RoslynLoader loader, List<IRExpression> others, List<IRLocal>? locals = null, bool isPart = false)
        {
            _loader = loader;
            _isPart = isPart;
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
            if (IRAnalysis.IsConstant(expression)) return expression;
            if (expression is IRThis && expression.Type.IsReferenceType) return expression;

            object? variable = expression switch
            {
                IRLocalReference local => local.Local,
                IRParameterReference { Parameter.IsByReference: false } parameter => parameter.Parameter,
                _ => null
            };
            if (variable != null && !Others.Any(other => IRWalk.Writes(other, variable))) return expression;

            string name = _isPart ? "part" + _loader._ctx.PartLocalCount++ : "arg" + _loader._ctx.ArgumentLocalCount++;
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
    /// </summary>
    private void ResolveDispatch(ref IMethodSymbol target, ref IRExpression? instance, ref bool isVirtual)
    {
        if (instance == null || target.IsStatic)
        {
            isVirtual = false;
            return;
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
                return;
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
                IMethodSymbol resolved = FindOverride(receiverSymbol, target) ?? target;
                target = resolved;
                if (resolved.ContainingType.TypeKind == TypeKind.Class)
                {
                    instance = new IRCast(GetType(resolved.ContainingType), instance, IRCastKind.Box);
                }
            }
        }
        else
        {
            isVirtual = isVirtual && IsVirtualMember(target);
        }
    }

    private IRExpression MakeCall(IMethodSymbol target, IRExpression? instance, IRExpression[] arguments, ImmutableArray<ITypeSymbol> typeClassArguments, bool isVirtual)
    {
        ResolveDispatch(ref target, ref instance, ref isVirtual);
        if (target.ContainingType.TypeKind == TypeKind.Interface)
        {
            if (target.IsStatic) Unsupported("Static interface members");
            return new IRDefault(GetType(target.ReturnType.TypeKind == TypeKind.Interface ? _main.GetSpecialType(SpecialType.System_Object) : target.ReturnType));
        }
        IRMethod method = GetMethod(target, typeClassArguments);
        return new IRCall(method, method.IsStatic ? null : instance, arguments, isVirtual && method.IsVirtual);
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
        _ctx.ImplicitReceivers.Push(temporary);
        try
        {
            foreach (IOperation initializer in creation.Initializer.Initializers)
            {
                if (initializer is IMemberInitializerOperation)
                {
                    Unsupported("Nested object initializers", initializer.Syntax);
                    continue;
                }
                effects.Add(Expr(initializer));
            }
        }
        finally
        {
            _ctx.ImplicitReceivers.Pop();
        }
        return new IRSequence(effects, temporary);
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

    private IRExpression LowerPropertyRead(IPropertyReferenceOperation reference)
    {
        IPropertySymbol property = ResolveProperty(reference, out IRExpression? instance);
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

        IRExpression? operand;
        IRLocalReference? result = null;
        IRExpression direct;
        if (resultUnused)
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
            // With the value of the expression used, the set call is a step of its own, after the
            // value: it reads again what stayed in place.
            if (!resultUnused)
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
            if (resultUnused)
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

    private static bool IsResultUnused(IOperation operation) => operation.Parent is IExpressionStatementOperation;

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
        return new IRAssignment(target, Coerce(Expr(assignment.Value), target.Type));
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
        IRType type = TypeOf(binary.Type);
        if (binary.IsLifted)
        {
            Unsupported("Operators on nullable value types");
            return new IRDefault(type);
        }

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

    private IRExpression LowerUnary(IUnaryOperation unary)
    {
        IRType type = TypeOf(unary.Type);
        if (unary.IsLifted)
        {
            Unsupported("Operators on nullable value types");
            return new IRDefault(type);
        }
        if (unary.OperatorMethod != null) return CallOperator(unary.OperatorMethod, Expr(unary.Operand));

        IRUnaryOperator? op = unary.OperatorKind switch
        {
            UnaryOperatorKind.Plus => IRUnaryOperator.Plus,
            UnaryOperatorKind.Minus => IRUnaryOperator.Negate,
            UnaryOperatorKind.Not => IRUnaryOperator.LogicalNot,
            UnaryOperatorKind.BitwiseNegation => IRUnaryOperator.BitwiseNot,
            _ => null
        };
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
        if (compound.IsLifted)
        {
            Unsupported("Operators on nullable value types");
            return new IRDefault(resultType);
        }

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
            return new IRCompoundAssignment(binaryOperator.Value, target, Expr(compound.Value));
        }

        var effects = new List<IRExpression>();
        IRExpression storage = StabilizeStorage(target, effects);
        return Sequence(effects, new IRAssignment(storage, Convert(Combine(storage), storage.Type, isExplicit: true)));
    }

    private IRExpression LowerIncrement(IIncrementOrDecrementOperation increment)
    {
        bool isDecrement = increment.Kind == OperationKind.Decrement;
        bool unused = IsResultUnused(increment);
        IRType type = TypeOf(increment.Type);
        if (increment.IsLifted)
        {
            Unsupported("Operators on nullable value types");
            return new IRDefault(type);
        }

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

        if (IsAccessorProperty(increment.Target, out IPropertyReferenceOperation property))
        {
            return LowerAccessorWrite(
                property, IRAccessorWriteKind.Increment, unused, increment.IsPostfix,
                makeOperand: null, (current, _) => Step(current!));
        }

        IRExpression target = Expr(increment.Target);
        if (increment.OperatorMethod == null)
        {
            return new IRIncrement(target, isDecrement, increment.IsPostfix && !unused);
        }

        var effects = new List<IRExpression>();
        IRExpression storage = StabilizeStorage(target, effects);
        if (!increment.IsPostfix || unused)
        {
            return Sequence(effects, new IRAssignment(storage, Convert(Step(storage), storage.Type, isExplicit: true)));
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

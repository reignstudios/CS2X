using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace CS2X.IntermediateSyntax.Loading;

public sealed partial class RoslynLoader
{
    /// <summary>
    /// Closure conversion state of one method. Variables captured by local functions live in heap
    /// allocated environment objects; capturing local functions become instance methods of an
    /// environment.
    ///
    /// The root environment is created once per invocation of the outer method and holds captured
    /// parameters, 'this' and captured locals that are not declared in a loop body. A loop whose body
    /// declares captured variables gets its own environment type: a new instance is created at the
    /// start of every iteration and points to the enclosing environment through a "parent" field, so
    /// each iteration has fresh variables, as C# requires. A local function lives in the environment
    /// of the innermost such loop around its declaration and reaches outer variables through the
    /// parent chain.
    ///
    /// Not handled: a block that is re-entered with a backward 'goto' shares its captured variables.
    /// </summary>
    private sealed class ClosureInfo
    {
        /// <summary>The root environment.</summary>
        public IRType? EnvironmentType;
        public IRField? ThisField;
        public readonly Dictionary<ISymbol, IRField> Captured = new(SymbolComparer);
        public readonly Dictionary<IMethodSymbol, IRMethod> LocalFunctions = new(SymbolComparer);

        /// <summary>Environment types of loops, by the syntax of the loop statement.</summary>
        public readonly Dictionary<SyntaxNode, IRType> LoopEnvironments = new();

        /// <summary>The enclosing environment of a loop environment, and the field that points to it.</summary>
        public readonly Dictionary<IRType, IRType> Parents = new();
        public readonly Dictionary<IRType, IRField> ParentFields = new();

        /// <summary>The local of the outer method that holds the current instance of each environment.</summary>
        public readonly Dictionary<IRType, IRLocal> Locals = new();

        /// <summary>The environment each local function lives in.</summary>
        public readonly Dictionary<IMethodSymbol, IRType> FunctionEnvironments = new(SymbolComparer);
    }

    private sealed class BodyContext
    {
        public IRMethod Method = null!;
        public IRType ThisType = null!;
        public Dictionary<ITypeParameterSymbol, ITypeSymbol> TypeMap = null!;
        public readonly Dictionary<IParameterSymbol, IRParameter> Parameters = new(SymbolComparer);
        public readonly Dictionary<ILocalSymbol, IRLocal> Locals = new(SymbolComparer);
        public readonly Dictionary<ILabelSymbol, string> Labels = new(SymbolComparer);

        /// <summary>Case labels that a 'goto case' or 'goto default' jumps to and that still need an IRLabel.</summary>
        public readonly HashSet<ILabelSymbol> CaseLabelTargets = new(SymbolComparer);

        /// <summary>
        /// The objects the initializers being lowered write to, innermost last: each gives the
        /// expression for its object, anew every time, since a nested initializer
        /// ("Inner = { A = 1, B = 2 }") reads the member it initializes once for each member.
        /// </summary>
        public readonly Stack<Func<IRExpression>> ImplicitReceivers = new();

        /// <summary>The values that "?." and "?[]" being lowered have tested, innermost last: what the access after the operator reads.</summary>
        public readonly Stack<IRExpression> ConditionalReceivers = new();
        public ClosureInfo? Closure;
        public bool IsLocalFunction;
        public IMethodSymbol? OwnerSymbol;
        public int TemporaryCount;

        /// <summary>Counts the locals of lowered forms (IRWrittenOrder), which are apart from the temporaries.</summary>
        public int ArgumentLocalCount;

        /// <summary>Counts the locals of lowered writes through accessors (IRAccessorWrite) and deconstructions (IRDeconstruction), apart from both.</summary>
        public int PartLocalCount;

        /// <summary>Counts the locals of lowered null tests (IRNullTest), apart from all three.</summary>
        public int HeldLocalCount;

        /// <summary>Counts the locals that hold what a lowered assignment, compound assignment or "++place" wrote (IRAssignedValue), apart from all four.</summary>
        public int WrittenLocalCount;

        /// <summary>Counts the locals that hold the value a lowered "place++" read (IRAssignedValue), apart from all five.</summary>
        public int ReadLocalCount;

        /// <summary>Counts the locals that hold what the place of a lowered compound assignment, "++" or "--" is found with (IRCompoundWrite), apart from all six.</summary>
        public int PlaceLocalCount;

        /// <summary>Counts the locals that hold the value a lowered "place++" read (IRCompoundWrite), apart from all seven.</summary>
        public int OldLocalCount;
    }

    private BodyContext _ctx = null!;

    private void LoadRuntimeHelpers()
    {
        INamedTypeSymbol? hooks = _main.GetTypeByMetadataName("CS2X.RuntimeHooks");
        if (hooks == null) return;
        foreach (IMethodSymbol method in hooks.GetMembers().OfType<IMethodSymbol>())
        {
            if (method.MethodKind != MethodKind.Ordinary || !method.IsStatic || method.IsGenericMethod) continue;
            _program.RuntimeHooks[method.Name] = GetMethod(method);
        }
    }

    private void CompileBody(PendingBody pending)
    {
        var context = new BodyContext
        {
            Method = pending.Method,
            ThisType = pending.Method.DeclaringType,
            TypeMap = BuildTypeMap(pending.ContainingType, pending.Symbol),
            OwnerSymbol = pending.Symbol?.OriginalDefinition
        };

        BodyContext savedContext = _ctx;
        Location? savedLocation = _currentLocation;
        _ctx = context;
        try
        {
            var block = new IRBlock();
            if (pending.Method.Kind == IRMethodKind.StaticConstructor)
            {
                CompileStaticConstructor(pending, block);
            }
            else
            {
                IMethodSymbol definition = pending.Symbol!.OriginalDefinition;
                _currentLocation = definition.Locations.FirstOrDefault();
                for (int i = 0; i < definition.Parameters.Length; i++)
                {
                    context.Parameters[definition.Parameters[i]] = pending.Method.Parameters[i];
                }

                if (pending.Method.Kind == IRMethodKind.Constructor)
                {
                    CompileConstructor(pending, definition, block);
                }
                else
                {
                    SyntaxNode? syntax = definition.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax();
                    if (syntax == null)
                    {
                        Report(UnsupportedId, $"Method '{definition.ToDisplayString()}' has no source body. All source must be available to CS2X.", _currentLocation);
                    }
                    else
                    {
                        IOperation? operation = GetModel(syntax.SyntaxTree).GetOperation(syntax);
                        LowerMethodBody(operation, block, syntax);
                    }
                }
            }
            pending.Method.Body = block;
        }
        finally
        {
            _ctx = savedContext;
            _currentLocation = savedLocation;
        }
    }

    private void LowerMethodBody(IOperation? operation, IRBlock block, SyntaxNode syntax)
    {
        IOperation? body = operation switch
        {
            IMethodBodyOperation method => (IOperation?)method.BlockBody ?? method.ExpressionBody,
            IConstructorBodyOperation constructor => (IOperation?)constructor.BlockBody ?? constructor.ExpressionBody,
            ILocalFunctionOperation local => local.Body,
            _ => operation
        };

        if (body == null)
        {
            // The accessor of a property without bodies is only asked for when the property is
            // virtual: the property is a field, and every read and write of it is one of the field.
            if (_ctx.OwnerSymbol?.AssociatedSymbol is IPropertySymbol property && FindBackingField(property) != null)
            {
                Report(UnsupportedId,
                    $"Property '{property.ToDisplayString()}' cannot be '{(property.IsOverride ? "override" : "virtual")}': its accessors have no body, so it is a field in CS2X, and a field cannot be overridden. " +
                    "Give the accessors bodies, or write a virtual method.",
                    property.Locations.FirstOrDefault());
                return;
            }
            Unsupported("A method without a body", syntax);
            return;
        }

        PrepareClosures(body, block);

        if (body is IBlockOperation blockOperation)
        {
            LowerStatements(blockOperation.Operations, block.Statements);
        }
        else if (_ctx.Method.ReturnType.IsVoid)
        {
            block.Statements.Add(new IRExpressionStatement(Expr(body)));
        }
        else
        {
            block.Statements.Add(new IRReturn(Coerce(Expr(body), _ctx.Method.ReturnType)));
        }
    }

    private void CompileStaticConstructor(PendingBody pending, IRBlock block)
    {
        foreach ((IFieldSymbol field, EqualsValueClauseSyntax syntax) in pending.StaticInitializers!)
        {
            _currentLocation = syntax.GetLocation();
            IRField irField = GetField(Substitute(field, _ctx.TypeMap));
            IRExpression value = LowerInitializer(syntax, irField.Type);
            block.Statements.Add(new IRExpressionStatement(new IRAssignment(new IRFieldAccess(null, irField), value))
            {
                Location = ToSourceLocation(syntax.GetLocation())
            });
        }

        if (pending.Symbol != null)
        {
            SyntaxNode? syntax = pending.Symbol.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax();
            if (syntax != null)
            {
                _ctx.OwnerSymbol = pending.Symbol;
                LowerMethodBody(GetModel(syntax.SyntaxTree).GetOperation(syntax), block, syntax);
            }
        }
    }

    private IRExpression LowerInitializer(EqualsValueClauseSyntax syntax, IRType targetType)
    {
        SemanticModel model = GetModel(syntax.SyntaxTree);
        IOperation? operation = model.GetOperation(syntax);
        IOperation? value = operation is ISymbolInitializerOperation initializer ? initializer.Value : model.GetOperation(syntax.Value);
        if (value == null)
        {
            Unsupported("This initializer", syntax);
            return new IRDefault(targetType);
        }
        return Coerce(Expr(value), targetType);
    }

    private void CompileConstructor(PendingBody pending, IMethodSymbol definition, IRBlock block)
    {
        INamedTypeSymbol typeDefinition = definition.ContainingType;
        SyntaxNode? syntax = definition.IsImplicitlyDeclared ? null : definition.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax();
        IConstructorBodyOperation? body = null;
        if (syntax != null)
        {
            body = GetModel(syntax.SyntaxTree).GetOperation(syntax) as IConstructorBodyOperation;
            if (body == null)
            {
                Unsupported("This kind of constructor (primary constructors are not part of the CS2X subset)", syntax);
                return;
            }
        }

        IInvocationOperation? initializer = body?.Initializer switch
        {
            IExpressionStatementOperation { Operation: IInvocationOperation invocation } => invocation,
            IInvocationOperation invocation => invocation,
            _ => null
        };

        bool chainsToThis = initializer != null
            && SymbolComparer.Equals(initializer.TargetMethod.ContainingType.OriginalDefinition, typeDefinition);

        if (!chainsToThis)
        {
            foreach (ISymbol member in typeDefinition.GetMembers())
            {
                if (member.IsStatic) continue;
                IFieldSymbol? field = member switch
                {
                    IFieldSymbol { IsConst: false, IsImplicitlyDeclared: false } f => f,
                    IPropertySymbol p => FindBackingField(p),
                    _ => null
                };
                if (field == null) continue;
                EqualsValueClauseSyntax? initializerSyntax = GetInitializerSyntax(member);
                if (initializerSyntax == null) continue;

                _currentLocation = initializerSyntax.GetLocation();
                IRField irField = GetField(Substitute(field, _ctx.TypeMap));
                IRExpression value = LowerInitializer(initializerSyntax, irField.Type);
                block.Statements.Add(new IRExpressionStatement(new IRAssignment(new IRFieldAccess(new IRThis(_ctx.ThisType), irField), value))
                {
                    Location = ToSourceLocation(initializerSyntax.GetLocation())
                });
            }
        }

        if (initializer != null)
        {
            if (initializer.TargetMethod.ContainingType.SpecialType != SpecialType.System_Object)
            {
                _currentLocation = initializer.Syntax.GetLocation();
                block.Statements.Add(new IRExpressionStatement(Expr(initializer)));
            }
        }
        else if (typeDefinition.TypeKind == TypeKind.Class && pending.ContainingType.BaseType is { SpecialType: not SpecialType.System_Object } baseType)
        {
            IMethodSymbol? baseConstructor = baseType.InstanceConstructors.FirstOrDefault(c => c.Parameters.Length == 0);
            if (baseConstructor == null)
            {
                Report(InternalId, $"Base type '{baseType.ToDisplayString()}' has no parameterless constructor.", _currentLocation);
            }
            else
            {
                block.Statements.Add(new IRExpressionStatement(
                    new IRCall(GetMethod(baseConstructor), new IRThis(_ctx.ThisType), Array.Empty<IRExpression>(), false)));
            }
        }

        if (body != null) LowerMethodBody(body, block, syntax!);
    }

    // ---------------------------------------------------------------------------------------------
    // Closures (capturing local functions)
    // ---------------------------------------------------------------------------------------------

    private static ISymbol? EnclosingFunction(IOperation operation)
    {
        for (IOperation? current = operation.Parent; current != null; current = current.Parent)
        {
            if (current is ILocalFunctionOperation local) return local.Symbol;
        }
        return null;
    }

    private void PrepareClosures(IOperation body, IRBlock block)
    {
        if (_ctx.IsLocalFunction) return;

        List<ILocalFunctionOperation> localFunctions = body.DescendantsAndSelf().OfType<ILocalFunctionOperation>().ToList();
        if (localFunctions.Count == 0) return;

        var closure = new ClosureInfo();
        _ctx.Closure = closure;

        var captured = new List<ISymbol>();
        bool capturesThis = false;
        foreach (ILocalFunctionOperation localFunction in localFunctions)
        {
            if (localFunction.Symbol.IsGenericMethod) Unsupported("Generic local functions", localFunction.Syntax);
            if (localFunction.Body == null) continue;

            foreach (IOperation operation in localFunction.Body.Descendants())
            {
                ISymbol? variable = operation switch
                {
                    ILocalReferenceOperation local => local.Local,
                    IParameterReferenceOperation parameter => parameter.Parameter,
                    _ => null
                };

                if (variable != null)
                {
                    ISymbol? enclosing = EnclosingFunction(operation);
                    if (SymbolComparer.Equals(variable.ContainingSymbol, enclosing)) continue;
                    if (variable.ContainingSymbol is IMethodSymbol { MethodKind: MethodKind.LocalFunction })
                    {
                        Unsupported("Capturing a variable that belongs to another local function", operation.Syntax);
                        continue;
                    }
                    if (variable is IParameterSymbol { RefKind: not RefKind.None })
                    {
                        Unsupported("Capturing a ref/out parameter", operation.Syntax);
                        continue;
                    }
                    if (!captured.Contains(variable, SymbolComparer)) captured.Add(variable);
                }
                else if (operation is IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance })
                {
                    capturesThis = true;
                }
            }
        }

        if (captured.Count == 0 && !capturesThis) return;

        IRType environment = NewEnvironmentType();
        closure.EnvironmentType = environment;

        if (capturesThis)
        {
            if (_ctx.ThisType.IsValueType) Unsupported("Capturing 'this' of a struct in a local function");
            closure.ThisField = new IRField("this", _ctx.ThisType, environment, isStatic: false);
            environment.Fields.Add(closure.ThisField);
        }

        // Loops whose body declares a captured variable: every iteration needs fresh variables.
        SyntaxNode bodySyntax = body.Syntax;
        var declaringLoops = new Dictionary<ISymbol, SyntaxNode>(SymbolComparer);
        foreach (ISymbol variable in captured)
        {
            SyntaxNode? declaration = variable is ILocalSymbol ? variable.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() : null;
            if (declaration == null) continue;
            SyntaxNode? loop = declaration is CommonForEachStatementSyntax ? declaration : ForEachThatDeclares(declaration, bodySyntax) ?? EnclosingLoop(declaration, bodySyntax);
            if (loop == null) continue;
            declaringLoops[variable] = loop;
            if (!closure.LoopEnvironments.ContainsKey(loop)) closure.LoopEnvironments.Add(loop, NewEnvironmentType());
        }

        foreach ((SyntaxNode loop, IRType loopEnvironment) in closure.LoopEnvironments)
        {
            IRType parent = EnvironmentAround(loop, bodySyntax);
            var parentField = new IRField("parent", parent, loopEnvironment, isStatic: false);
            loopEnvironment.Fields.Add(parentField);
            closure.Parents[loopEnvironment] = parent;
            closure.ParentFields[loopEnvironment] = parentField;

            var loopLocal = new IRLocal("closure", loopEnvironment, isTemporary: true);
            _ctx.Method.Locals.Add(loopLocal);
            closure.Locals[loopEnvironment] = loopLocal;
        }

        foreach (ILocalFunctionOperation localFunction in localFunctions)
        {
            closure.FunctionEnvironments[localFunction.Symbol.OriginalDefinition] = EnvironmentAround(localFunction.Syntax, bodySyntax);
        }

        foreach (ISymbol variable in captured)
        {
            ITypeSymbol variableType = variable is ILocalSymbol local ? local.Type : ((IParameterSymbol)variable).Type;
            IRType fieldType = variable is IParameterSymbol parameter && _ctx.Parameters.TryGetValue(parameter, out IRParameter? irParameter)
                ? irParameter.Type
                : TypeOf(variableType);
            IRType holder = declaringLoops.TryGetValue(variable, out SyntaxNode? declaringLoop) ? closure.LoopEnvironments[declaringLoop] : environment;
            var field = new IRField(variable.Name, fieldType, holder, isStatic: false);
            holder.Fields.Add(field);
            closure.Captured[variable] = field;
        }

        var environmentLocal = new IRLocal("closure", environment, isTemporary: true);
        _ctx.Method.Locals.Add(environmentLocal);
        closure.Locals[environment] = environmentLocal;
        var environmentReference = new IRLocalReference(environmentLocal);
        block.Statements.Add(new IRExpressionStatement(new IRAssignment(environmentReference, new IRNewObject(environment, null, Array.Empty<IRExpression>()))));

        if (closure.ThisField != null)
        {
            block.Statements.Add(new IRExpressionStatement(
                new IRAssignment(new IRFieldAccess(environmentReference, closure.ThisField), new IRThis(_ctx.ThisType))));
        }

        foreach (ISymbol variable in captured)
        {
            if (variable is IParameterSymbol parameter && _ctx.Parameters.TryGetValue(parameter, out IRParameter? irParameter))
            {
                block.Statements.Add(new IRExpressionStatement(
                    new IRAssignment(new IRFieldAccess(environmentReference, closure.Captured[variable]), new IRParameterReference(irParameter))));
            }
        }
    }

    private static string SanitizeName(string name)
    {
        var builder = new System.Text.StringBuilder(name.Length);
        foreach (char c in name) builder.Append(char.IsLetterOrDigit(c) || c == '_' ? c : '_');
        return builder.ToString();
    }

    private IRType NewEnvironmentType()
    {
        IRType owner = OutermostMethod().DeclaringType;
        string name = $"{owner.Name}.{SanitizeName(OutermostMethod().Name)}$Closure";
        string fullName = owner.Namespace.Length == 0 ? name : owner.Namespace + "." + name;
        var environment = new IRType(UniqueTypeName(fullName), owner.Namespace, name, IRTypeKind.Class)
        {
            BaseType = _program.ObjectType,
            IsSealed = true,
            IsSetUp = true
        };
        SetUp(_program.ObjectType!);
        environment.VirtualTable.AddRange(_program.ObjectType!.VirtualTable);
        _program.Types.Add(environment);
        return environment;
    }

    /// <summary>The foreach statement that declares a variable by deconstruction ("foreach (var (a, b) in ...)"), or null.</summary>
    private static SyntaxNode? ForEachThatDeclares(SyntaxNode declaration, SyntaxNode stop)
    {
        for (SyntaxNode? child = declaration, parent = declaration.Parent; parent != null && child != stop; child = parent, parent = parent.Parent)
        {
            if (parent is ForEachVariableStatementSyntax loop) return ReferenceEquals(loop.Variable, child) ? parent : null;
            if (parent is StatementSyntax) return null;
        }
        return null;
    }

    /// <summary>The innermost loop statement whose body contains the node, searching up to <paramref name="stop"/>.</summary>
    private static SyntaxNode? EnclosingLoop(SyntaxNode node, SyntaxNode stop)
    {
        for (SyntaxNode? child = node, parent = node.Parent; parent != null && child != stop; child = parent, parent = parent.Parent)
        {
            StatementSyntax? loopBody = parent switch
            {
                WhileStatementSyntax loop => loop.Statement,
                DoStatementSyntax loop => loop.Statement,
                ForStatementSyntax loop => loop.Statement,
                CommonForEachStatementSyntax loop => loop.Statement,
                _ => null
            };
            if (loopBody != null && ReferenceEquals(loopBody, child)) return parent;
        }
        return null;
    }

    /// <summary>The environment that is current at a syntax node of the outer method: that of the innermost loop with one, or the root.</summary>
    private IRType EnvironmentAround(SyntaxNode node, SyntaxNode stop)
    {
        ClosureInfo closure = _ctx.Closure!;
        for (SyntaxNode? loop = EnclosingLoop(node, stop); loop != null; loop = EnclosingLoop(loop, stop))
        {
            if (closure.LoopEnvironments.TryGetValue(loop, out IRType? environment)) return environment;
        }
        return closure.EnvironmentType!;
    }

    /// <summary>Starts a loop iteration: creates the loop's environment (if it has one) and links it to the enclosing one.</summary>
    private void BeginLoopIteration(SyntaxNode loopSyntax, IRBlock body)
    {
        ClosureInfo? closure = _ctx.Closure;
        if (closure == null || _ctx.IsLocalFunction) return;
        if (!closure.LoopEnvironments.TryGetValue(loopSyntax, out IRType? environment)) return;

        var reference = new IRLocalReference(closure.Locals[environment]);
        body.Statements.Insert(0, new IRExpressionStatement(
            new IRAssignment(reference, new IRNewObject(environment, null, Array.Empty<IRExpression>()))));
        body.Statements.Insert(1, new IRExpressionStatement(
            new IRAssignment(new IRFieldAccess(reference, closure.ParentFields[environment]), EnvironmentReference(closure.Parents[environment]))));
    }

    /// <summary>An expression for the current instance of an environment, from the outer method or from a local function.</summary>
    private IRExpression EnvironmentReference(IRType environment)
    {
        ClosureInfo closure = _ctx.Closure!;
        if (!_ctx.IsLocalFunction)
        {
            if (closure.Locals.TryGetValue(environment, out IRLocal? local)) return new IRLocalReference(local);
            Report(InternalId, "A closure environment is not available here.", _currentLocation);
            return new IRDefault(environment);
        }

        // A local function is a method of its own environment; outer environments are reached through "parent".
        IRType current = _ctx.Method.DeclaringType;
        IRExpression reference = new IRThis(current);
        while (!ReferenceEquals(current, environment))
        {
            if (!closure.Parents.TryGetValue(current, out IRType? parent))
            {
                Report(InternalId, "A closure environment is not reachable from this local function.", _currentLocation);
                return new IRDefault(environment);
            }
            reference = new IRFieldAccess(reference, closure.ParentFields[current]);
            current = parent;
        }
        return reference;
    }

    private IRMethod GetLocalFunction(IMethodSymbol symbol)
    {
        ClosureInfo closure = _ctx.Closure ??= new ClosureInfo();
        IMethodSymbol definition = symbol.OriginalDefinition;
        if (closure.LocalFunctions.TryGetValue(definition, out IRMethod? existing)) return existing;

        bool hasEnvironment = closure.EnvironmentType != null;
        IRType declaringType = !hasEnvironment
            ? OutermostMethod().DeclaringType
            : closure.FunctionEnvironments.TryGetValue(definition, out IRType? functionEnvironment) ? functionEnvironment : closure.EnvironmentType!;
        var method = new IRMethod($"{SanitizeName(OutermostMethod().Name)}${definition.Name}", declaringType, IRMethodKind.Ordinary, isStatic: !hasEnvironment)
        {
            ReturnType = TypeOf(definition.ReturnType),
            Location = ToSourceLocation(definition.Locations.FirstOrDefault()),
            IsOverloaded = true
        };

        foreach (IParameterSymbol parameter in definition.Parameters)
        {
            IRRefKind refKind = parameter.RefKind switch
            {
                RefKind.None => IRRefKind.None,
                RefKind.Ref => IRRefKind.Ref,
                RefKind.Out => IRRefKind.Out,
                _ => IRRefKind.In
            };
            method.Parameters.Add(new IRParameter(parameter.Name, TypeOf(parameter.Type), refKind, parameter.Ordinal));
        }

        closure.LocalFunctions.Add(definition, method);
        declaringType.Methods.Add(method);
        return method;
    }

    private IRMethod _outermostMethod = null!;

    private IRMethod OutermostMethod() => _ctx.IsLocalFunction ? _outermostMethod : _ctx.Method;

    private void CompileLocalFunction(ILocalFunctionOperation operation)
    {
        IRMethod method = GetLocalFunction(operation.Symbol);
        if (method.Body != null) return;

        BodyContext outer = _ctx;
        IRMethod savedOutermost = _outermostMethod;
        if (!outer.IsLocalFunction) _outermostMethod = outer.Method;

        var context = new BodyContext
        {
            Method = method,
            ThisType = outer.ThisType,
            TypeMap = outer.TypeMap,
            Closure = outer.Closure,
            IsLocalFunction = true,
            OwnerSymbol = operation.Symbol.OriginalDefinition
        };

        for (int i = 0; i < operation.Symbol.Parameters.Length; i++)
        {
            context.Parameters[operation.Symbol.Parameters[i]] = method.Parameters[i];
        }

        Location? savedLocation = _currentLocation;
        _ctx = context;
        try
        {
            var block = new IRBlock();
            LowerMethodBody(operation, block, operation.Syntax);
            method.Body = block;
        }
        finally
        {
            _ctx = outer;
            _outermostMethod = savedOutermost;
            _currentLocation = savedLocation;
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Variables
    // ---------------------------------------------------------------------------------------------

    private IRType TypeOf(ITypeSymbol? symbol)
    {
        if (symbol == null) return ErrorType();
        return GetType(Substitute(symbol, _ctx.TypeMap));
    }

    private IRLocal GetLocal(ILocalSymbol symbol)
    {
        if (_ctx.Locals.TryGetValue(symbol, out IRLocal? local)) return local;
        local = new IRLocal(symbol.Name, TypeOf(symbol.Type), isTemporary: false);
        if (symbol.IsRef)
        {
            // A ref local (ref var p = ref items[i];) or a ref readonly local (IRRefLocal).
            local.RefKind = symbol.RefKind == RefKind.RefReadOnly ? IRRefKind.In : IRRefKind.Ref;
            _ctx.Method.HasRefLocals = true;
        }
        _ctx.Locals.Add(symbol, local);
        _ctx.Method.Locals.Add(local);
        return local;
    }

    private IRLocal NewTemporary(IRType type)
    {
        var local = new IRLocal("temp" + _ctx.TemporaryCount++, type, isTemporary: true);
        _ctx.Method.Locals.Add(local);
        return local;
    }

    /// <summary>The storage of a source local: the local itself, or its field in the closure environment.</summary>
    private IRExpression LocalStorage(ILocalSymbol symbol)
    {
        if (_ctx.Closure != null && _ctx.Closure.Captured.TryGetValue(symbol, out IRField? field))
        {
            return new IRFieldAccess(EnvironmentReference(field.DeclaringType), field);
        }
        return new IRLocalReference(GetLocal(symbol));
    }

    private IRExpression ParameterStorage(IParameterSymbol symbol)
    {
        if (_ctx.Closure != null && _ctx.Closure.Captured.TryGetValue(symbol, out IRField? field))
        {
            return new IRFieldAccess(EnvironmentReference(field.DeclaringType), field);
        }
        if (_ctx.Parameters.TryGetValue(symbol, out IRParameter? parameter)) return new IRParameterReference(parameter);
        Report(InternalId, $"Parameter '{symbol.Name}' is not available here.", _currentLocation);
        return new IRDefault(TypeOf(symbol.Type));
    }

    private IRExpression ThisReference()
    {
        if (_ctx.IsLocalFunction)
        {
            ClosureInfo? closure = _ctx.Closure;
            if (closure?.ThisField != null) return new IRFieldAccess(EnvironmentReference(closure.EnvironmentType!), closure.ThisField);
            Report(InternalId, "'this' is not available in this local function.", _currentLocation);
        }
        return new IRThis(_ctx.ThisType);
    }

    private string LabelName(ILabelSymbol label)
    {
        if (!_ctx.Labels.TryGetValue(label, out string? name))
        {
            name = SanitizeName(label.Name) + "_" + _ctx.Labels.Count;
            _ctx.Labels.Add(label, name);
        }
        return name;
    }

    // ---------------------------------------------------------------------------------------------
    // Statements
    // ---------------------------------------------------------------------------------------------

    /// <param name="isInBlock">
    /// False where the statements are not those of a block (the initializers of "for"), so that
    /// none may be added before the one that is lowered.
    /// </param>
    private void LowerInto(IOperation operation, List<IRStatement> statements, bool isInBlock = true)
    {
        Location? saved = _currentLocation;
        _currentLocation = operation.Syntax.GetLocation();
        try
        {
            switch (operation)
            {
                case IVariableDeclarationGroupOperation group:
                    foreach (IVariableDeclarationOperation declaration in group.Declarations)
                    {
                        foreach (IVariableDeclaratorOperation declarator in declaration.Declarators)
                        {
                            LowerDeclarator(declarator, declaration, statements, isInBlock);
                        }
                    }
                    break;

                case IVariableDeclarationOperation declaration:
                    foreach (IVariableDeclaratorOperation declarator in declaration.Declarators)
                    {
                        LowerDeclarator(declarator, declaration, statements, isInBlock);
                    }
                    break;

                case ILocalFunctionOperation localFunction:
                    CompileLocalFunction(localFunction);
                    break;

                default:
                    ThrowTest? outerTest = _throwTest;
                    if (isInBlock) TestThrowOfStatement(operation, statements);
                    try
                    {
                        IRStatement statement = Stmt(operation);
                        statement.Location ??= ToSourceLocation(operation.Syntax.GetLocation());
                        statements.Add(statement);
                    }
                    finally
                    {
                        _throwTest = outerTest;
                    }
                    break;
            }
        }
        finally
        {
            _currentLocation = saved;
        }
    }

    private void LowerDeclarator(IVariableDeclaratorOperation declarator, IVariableDeclarationOperation declaration, List<IRStatement> statements, bool isInBlock = true)
    {
        ILocalSymbol symbol = declarator.Symbol;
        if (symbol.IsConst) return;

        IOperation? initializer = (declarator.Initializer ?? declaration.Initializer)?.Value;
        IRExpression storage = LocalStorage(symbol);
        IRSourceLocation? location = ToSourceLocation(declarator.Syntax.GetLocation());
        if (symbol.IsRef)
        {
            LowerRefLocal(symbol, initializer, storage, location, statements);
            return;
        }
        if (isInBlock && initializer != null && storage is IRLocalReference tested && DeclareTested(tested.Local, initializer, location, statements)) return;

        ThrowTest? outerTest = _throwTest;
        if (isInBlock && initializer != null) TestThrow(initializer, statements);
        IRExpression? value;
        try
        {
            value = initializer != null ? Coerce(Expr(initializer), storage.Type) : null;
        }
        finally
        {
            _throwTest = outerTest;
        }

        if (storage is IRLocalReference local)
        {
            statements.Add(new IRLocalDeclaration(local.Local, value) { Location = location });
        }
        else if (value != null)
        {
            statements.Add(new IRExpressionStatement(new IRAssignment(storage, value)) { Location = location });
        }
    }

    /// <summary>
    /// A ref local: its declaration names the storage it is another name for, and nothing is
    /// copied (<see cref="IRRefLocal"/>). It can only name a variable, a field or an array
    /// element; what C# allows beyond that needs a ref return, which is refused.
    /// </summary>
    private void LowerRefLocal(ILocalSymbol symbol, IOperation? initializer, IRExpression storage, IRSourceLocation? location, List<IRStatement> statements)
    {
        if (initializer == null || storage is not IRLocalReference local)
        {
            Unsupported("a ref local without the storage it refers to");
            return;
        }
        IRExpression place = Expr(initializer);
        if (!IRRefLocal.IsPlace(place))
        {
            Unsupported("a ref local that refers to anything but a variable, a field or an array element");
            return;
        }
        if (local.Local.RefKind == IRRefKind.Ref)
        {
            // The variable the storage is, or is in, is written through this local from here on.
            // (A ref local it is found through was noted where that one was declared.)
            switch (IRWalk.Root(place))
            {
                case IRLocal aliased:
                    aliased.IsAliased = true;
                    break;
                case IRParameter aliased:
                    aliased.IsAliased = true;
                    break;
            }
        }
        statements.Add(new IRLocalDeclaration(local.Local, place) { Location = location });
    }

    private IRBlock Block(IOperation? operation)
    {
        var block = new IRBlock();
        if (operation == null) return block;
        block.Location = ToSourceLocation(operation.Syntax.GetLocation());
        if (operation is IBlockOperation blockOperation)
        {
            LowerStatements(blockOperation.Operations, block.Statements);
        }
        else
        {
            LowerInto(operation, block.Statements);
        }
        return block;
    }

    /// <summary>
    /// Lowers the statements of a block. A using declaration ("using var x = ...;") owns the rest of
    /// its block: the statements after it become the body of its <see cref="IRUsing"/>.
    /// </summary>
    private void LowerStatements(IEnumerable<IOperation> operations, List<IRStatement> statements)
    {
        foreach (IOperation operation in operations)
        {
            if (operation is IUsingDeclarationOperation declaration) statements = LowerUsingDeclaration(declaration, statements);
            else LowerInto(operation, statements);
        }
    }

    private IRStatement Stmt(IOperation operation)
    {
        switch (operation)
        {
            case IBlockOperation:
                {
                    // A block that is a statement of its own: the program wrote these braces.
                    IRBlock written = Block(operation);
                    written.IsWritten = !operation.IsImplicit;
                    return written;
                }

            case IExpressionStatementOperation { Operation: IThrowOperation thrown }:
                return LowerThrow(thrown);

            case IExpressionStatementOperation expression:
                return new IRExpressionStatement(Expr(expression.Operation));

            case IConditionalOperation conditional:
                if (TypeTraitOf(conditional.Condition) is bool known)
                {
                    // A condition the type arguments decide (CS2X.TypeTraits<T>): only the branch
                    // that runs is part of this copy of the method. The other one is not lowered,
                    // so it may hold what its own types alone can do.
                    IOperation? taken = known ? conditional.WhenTrue : conditional.WhenFalse;
                    return taken != null ? Block(taken) : new IREmptyStatement();
                }
                return new IRIf(
                    Expr(conditional.Condition),
                    Block(conditional.WhenTrue),
                    conditional.WhenFalse != null ? Block(conditional.WhenFalse) : null);

            case IWhileLoopOperation loop:
                if (loop.Condition == null)
                {
                    Unsupported("A loop without a condition");
                    return new IREmptyStatement();
                }
                {
                    IRBlock whileBody = Block(loop.Body);
                    BeginLoopIteration(loop.Syntax, whileBody);
                    return loop.ConditionIsTop
                        ? new IRWhile(Expr(loop.Condition), whileBody)
                        : new IRDoWhile(whileBody, Expr(loop.Condition));
                }

            case IForLoopOperation loop:
                var forLoop = new IRFor();
                foreach (IOperation before in loop.Before) LowerInto(before, forLoop.Initializers, isInBlock: false);
                if (loop.Condition != null) forLoop.Condition = Expr(loop.Condition);
                foreach (IOperation bottom in loop.AtLoopBottom)
                {
                    forLoop.Increments.Add(Expr(bottom is IExpressionStatementOperation statement ? statement.Operation : bottom));
                }
                IRBlock forBody = Block(loop.Body);
                BeginLoopIteration(loop.Syntax, forBody);
                forLoop.Body = forBody;
                return forLoop;

            case IForEachLoopOperation loop:
                return LowerForEach(loop);

            case ISwitchOperation switchOperation:
                return LowerSwitch(switchOperation);

            case IBranchOperation branch:
                switch (branch.BranchKind)
                {
                    case BranchKind.Break: return new IRBreak();
                    case BranchKind.Continue: return new IRContinue();
                    default:
                        if (branch.Syntax is GotoStatementSyntax { CaseOrDefaultKeyword.RawKind: not 0 })
                        {
                            // 'goto case' and 'goto default' become a plain goto; LowerSwitch puts the
                            // label at the start of the section that owns the case.
                            _ctx.CaseLabelTargets.Add(branch.Target);
                        }
                        return new IRGoto(LabelName(branch.Target));
                }

            case ILabeledOperation labeled:
                var labeledBlock = new IRBlock();
                labeledBlock.Statements.Add(new IRLabel(LabelName(labeled.Label)));
                if (labeled.Operation != null) LowerInto(labeled.Operation, labeledBlock.Statements);
                return labeledBlock;

            case IReturnOperation returned:
                if (returned.Kind != OperationKind.Return)
                {
                    Unsupported("Iterators (yield)");
                    return new IREmptyStatement();
                }
                // "int F() => throw e;": the throw is the whole statement.
                if (returned.ReturnedValue != null && ThrowOf(returned.ReturnedValue) is { } only) return LowerThrow(only);
                return new IRReturn(returned.ReturnedValue != null ? Coerce(Expr(returned.ReturnedValue), _ctx.Method.ReturnType) : null);

            case IEmptyOperation:
                return new IREmptyStatement();

            case IThrowOperation thrown:
                return LowerThrow(thrown);

            case ITryOperation tryOperation:
                return LowerTry(tryOperation);

            case IUsingOperation usingOperation:
                return LowerUsing(usingOperation);

            case IUsingDeclarationOperation:
                // In a block it is lowered with the statements after it (LowerStatements); C# allows it nowhere else.
                Unsupported("A using declaration that is not a statement of a block");
                return new IREmptyStatement();

            case ILockOperation lockOperation:
                return LowerLock(lockOperation);

            default:
                Unsupported($"This statement ({operation.Kind})");
                return new IREmptyStatement();
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Throw expressions that a statement tests first
    // ---------------------------------------------------------------------------------------------

    /// <summary>The "??" or "?:" whose throw a statement has tested, and what it gives after the test.</summary>
    private sealed class ThrowTest
    {
        public ThrowTest(IOperation operation, Func<IRExpression> value)
        {
            Operation = operation;
            Value = value;
        }

        public IOperation Operation { get; }
        public Func<IRExpression> Value { get; }
    }

    /// <summary>Set while the statement that tested a throw expression is lowered: <see cref="Expr"/> gives the value of that test for its operation.</summary>
    private ThrowTest? _throwTest;

    /// <summary>The throw that the operation is, behind parentheses and the conversion C# gives a throw expression.</summary>
    private static IThrowOperation? ThrowOf(IOperation operation)
    {
        while (true)
        {
            switch (operation)
            {
                case IThrowOperation thrown:
                    return thrown;
                case IParenthesizedOperation parenthesized:
                    operation = parenthesized.Operand;
                    break;
                case IConversionOperation { OperatorMethod: null } conversion:
                    operation = conversion.Operand;
                    break;
                default:
                    return null;
            }
        }
    }

    /// <summary>"if (condition) throw e;" for a throw expression.</summary>
    private IRStatement ThrowWhen(IRExpression condition, IThrowOperation thrown)
    {
        IRSourceLocation? location = ToSourceLocation(thrown.Syntax.GetLocation());
        var block = new IRBlock { Location = location };
        IRStatement statement = LowerThrow(thrown);
        statement.Location = location;
        block.Statements.Add(statement);
        return new IRIf(condition, block, null) { Location = location };
    }

    /// <summary>
    /// A throw expression that is one side of the "??" or "?:" a statement takes its value from:
    /// "return c ? a : throw e;", "name = given ?? throw e;", "var x = a ?? throw e;". The test
    /// comes first as a statement of its own, "if (!c) throw e;", and the statement follows with
    /// the other side as its value. That is the same code without a throw expression: nothing is
    /// evaluated in another order, the side that does not throw pays for the test alone, and
    /// every target has the statements. One form, no choice. A throw expression anywhere else in
    /// an expression is the call of a method that throws (LowerThrowValue).
    ///
    /// The value is looked for behind parentheses and conversions, which do nothing before their
    /// operand is evaluated. When it is found the tests are added to
    /// <paramref name="statements"/> and <see cref="_throwTest"/> is set, which the caller puts
    /// back when its statement is lowered.
    /// </summary>
    private void TestThrow(IOperation value, List<IRStatement> statements)
    {
        IOperation node = value;
        while (true)
        {
            if (node is IParenthesizedOperation parenthesized) node = parenthesized.Operand;
            else if (node is IConversionOperation { OperatorMethod: null } conversion) node = conversion.Operand;
            else break;
        }

        switch (node)
        {
            case IConditionalOperation { WhenFalse: { } whenFalse } conditional:
                {
                    IThrowOperation? whenTrueThrows = ThrowOf(conditional.WhenTrue);
                    IThrowOperation? whenFalseThrows = ThrowOf(whenFalse);
                    if ((whenTrueThrows == null) == (whenFalseThrows == null)) return;

                    IRExpression condition = Expr(conditional.Condition);
                    if (whenFalseThrows != null) condition = new IRUnary(BooleanType, IRUnaryOperator.LogicalNot, condition);
                    statements.Add(ThrowWhen(condition, whenTrueThrows ?? whenFalseThrows!));

                    IOperation kept = whenTrueThrows != null ? whenFalse : conditional.WhenTrue;
                    IRType type = TypeOf(conditional.Type);
                    _throwTest = new ThrowTest(node, () => Coerce(Expr(kept), type));
                    return;
                }

            case ICoalesceOperation coalesce when ThrowOf(coalesce.WhenNull) is { } thrown && IsTestedForNull(coalesce):
                {
                    IRExpression tested = Expr(coalesce.Value);
                    if (!IRAnalysis.IsRepeatable(tested) || ReadsSharedStorage(tested))
                    {
                        // The value is read once, as C# reads it.
                        var temporary = new IRLocalReference(NewTemporary(tested.Type));
                        statements.Add(new IRExpressionStatement(new IRAssignment(temporary, tested)) { Location = ToSourceLocation(coalesce.Syntax.GetLocation()) });
                        tested = temporary;
                    }
                    statements.Add(ThrowWhen(new IRBinary(BooleanType, IRBinaryOperator.Equal, Repeat(tested), new IRLiteral(tested.Type, null)), thrown));

                    IRType type = TypeOf(coalesce.Type);
                    _throwTest = new ThrowTest(node, () => Coerce(Repeat(tested), type));
                    return;
                }
        }
    }

    /// <summary>True for a "??" whose left side is a reference that is compared with null: not the value of a "?." on a member of a value type.</summary>
    private bool IsTestedForNull(ICoalesceOperation coalesce)
    {
        if (coalesce.Value.Type == null || coalesce.Value.ConstantValue.HasValue) return false;
        if (coalesce.Value is IConditionalAccessOperation || IsNullableValue(coalesce.Value.Type)) return false;
        ITypeSymbol type = Substitute(coalesce.Value.Type, _ctx.TypeMap);
        return type.IsReferenceType && type.TypeKind is not (TypeKind.Interface or TypeKind.TypeParameter or TypeKind.Error);
    }

    /// <summary>
    /// "var x = a ?? throw e;" for a local of the type of "a": the local is declared with "a" and
    /// then tested, "T x = a; if (x == null) throw e;", so nothing else holds the value. Nothing
    /// can read the local after the throw: it is declared here.
    /// </summary>
    private bool DeclareTested(IRLocal local, IOperation initializer, IRSourceLocation? location, List<IRStatement> statements)
    {
        IOperation node = initializer;
        while (node is IParenthesizedOperation parenthesized) node = parenthesized.Operand;
        if (node is not ICoalesceOperation coalesce || ThrowOf(coalesce.WhenNull) is not { } thrown || !IsTestedForNull(coalesce)) return false;
        if (!ReferenceEquals(TypeOf(coalesce.Value.Type), local.Type) || !ReferenceEquals(TypeOf(coalesce.Type), local.Type)) return false;

        statements.Add(new IRLocalDeclaration(local, Expr(coalesce.Value)) { Location = location });
        statements.Add(ThrowWhen(new IRBinary(BooleanType, IRBinaryOperator.Equal, new IRLocalReference(local), new IRLiteral(local.Type, null)), thrown));
        return true;
    }

    /// <summary>
    /// The statements whose value can be tested for its throw first (<see cref="TestThrow"/>): a
    /// return, and an assignment that is a statement and whose target takes nothing to find (a
    /// local, a parameter, a member of "this", a discard), so that nothing of the statement comes
    /// before its value.
    /// </summary>
    private void TestThrowOfStatement(IOperation operation, List<IRStatement> statements)
    {
        switch (operation)
        {
            case IReturnOperation { Kind: OperationKind.Return, ReturnedValue: { } returned } when ThrowOf(returned) == null:
                TestThrow(returned, statements);
                break;

            case IExpressionStatementOperation { Operation: ISimpleAssignmentOperation { IsRef: false } assignment }:
                bool takesNothing = assignment.Target switch
                {
                    ILocalReferenceOperation or IParameterReferenceOperation or IDiscardOperation => true,
                    IFieldReferenceOperation { Instance: IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance } } => true,
                    IPropertyReferenceOperation { Arguments.Length: 0, Instance: IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance } } => true,
                    _ => false
                };
                if (takesNothing) TestThrow(assignment.Value, statements);
                break;
        }
    }

    private IRStatement LowerThrow(IThrowOperation operation)
    {
        if (operation.Exception == null) return new IRThrow(null);
        IRExpression value = Expr(operation.Exception);
        if (_program.ExceptionType != null) value = Coerce(value, _program.ExceptionType);
        return new IRThrow(value);
    }

    private IRStatement LowerTry(ITryOperation operation)
    {
        _ctx.Method.HasTry = true;
        var result = new IRTry(Block(operation.Body));
        foreach (ICatchClauseOperation clause in operation.Catches)
        {
            if (clause.Filter != null) Unsupported("Exception filters", clause.Filter.Syntax);
            IRType exceptionType = clause.ExceptionType != null && clause.ExceptionType.SpecialType != SpecialType.System_Object
                ? TypeOf(clause.ExceptionType)
                : _program.ExceptionType ?? ErrorType();

            IRLocal? local = null;
            if (clause.ExceptionDeclarationOrExpression is IVariableDeclaratorOperation declarator)
            {
                if (_ctx.Closure != null && _ctx.Closure.Captured.ContainsKey(declarator.Symbol))
                {
                    Unsupported("Capturing a catch variable in a local function", declarator.Syntax);
                }
                local = GetLocal(declarator.Symbol);
            }
            result.Catches.Add(new IRCatch(exceptionType, local, Block(clause.Handler)));
        }
        if (operation.Finally != null) result.Finally = Block(operation.Finally);
        WithoutCatch(result);
        return result;
    }

    // ---------------------------------------------------------------------------------------------
    // lock
    // ---------------------------------------------------------------------------------------------

    private IRStatement LowerLock(ILockOperation operation)
    {
        var result = new IRBlock();
        IRExpression value = Expr(operation.LockedValue);
        if (!value.Type.IsReferenceType)
        {
            // C# has already rejected a value type; this is only reached after another error.
            result.Statements.Add(Block(operation.Body));
            return result;
        }

        // The object is held in a temporary of its own, as C# does: what is exited is what was
        // entered, whatever the body assigns.
        var temporary = new IRLocalReference(NewTemporary(value.Type));
        result.Statements.Add(new IRExpressionStatement(new IRAssignment(temporary, value)));

        bool isLockObject = operation.LockedValue.Type is INamedTypeSymbol type && IsThreadingType(type.OriginalDefinition, "Lock");
        var locked = new IRLock(temporary, isLockObject) { Location = ToSourceLocation(operation.Syntax.GetLocation()) };
        locked.Body.Statements.Add(Block(operation.Body));
        WithoutCatch(locked);
        result.Statements.Add(locked);
        _ctx.Method.HasLock = true;
        return result;
    }

    // ---------------------------------------------------------------------------------------------
    // using
    // ---------------------------------------------------------------------------------------------

    private IRStatement LowerUsing(IUsingOperation operation)
    {
        if (operation.IsAsynchronous)
        {
            Unsupported("await using");
            return new IREmptyStatement();
        }

        var result = new IRBlock();
        List<IRStatement> statements = result.Statements;
        if (operation.Resources is IVariableDeclarationGroupOperation group)
        {
            // using (T a = ..., b = ...): each variable is assigned and then guarded, in order.
            statements = LowerUsingVariables(group, statements);
        }
        else
        {
            // using (expression): the value is held in a temporary of its own, so assigning the
            // variable it came from inside the body does not change what is disposed.
            IRExpression value = Expr(StripInterfaceConversions(operation.Resources));
            if (value is IRLiteral { Value: null })
            {
                // "using (null)" is allowed and disposes nothing.
            }
            else
            {
                var temporary = new IRLocalReference(NewTemporary(value.Type));
                statements.Add(new IRExpressionStatement(new IRAssignment(temporary, value)));
                statements = AddUsing(temporary, IsNeverNull(value), statements);
            }
        }

        statements.Add(Block(operation.Body));
        return result;
    }

    /// <summary>Lowers a using declaration into <paramref name="statements"/> and returns the list the rest of the block goes to.</summary>
    private List<IRStatement> LowerUsingDeclaration(IUsingDeclarationOperation operation, List<IRStatement> statements)
    {
        Location? saved = _currentLocation;
        _currentLocation = operation.Syntax.GetLocation();
        try
        {
            if (operation.IsAsynchronous)
            {
                Unsupported("await using");
                return statements;
            }
            return LowerUsingVariables(operation.DeclarationGroup, statements);
        }
        finally
        {
            _currentLocation = saved;
        }
    }

    private List<IRStatement> LowerUsingVariables(IVariableDeclarationGroupOperation group, List<IRStatement> statements)
    {
        foreach (IVariableDeclarationOperation declaration in group.Declarations)
        {
            foreach (IVariableDeclaratorOperation declarator in declaration.Declarators)
            {
                int before = statements.Count;
                LowerDeclarator(declarator, declaration, statements, isInBlock: false);
                bool neverNull = statements.Count > before && statements[^1] switch
                {
                    IRLocalDeclaration { Initializer: { } initializer } => IsNeverNull(initializer),
                    IRExpressionStatement { Expression: IRAssignment assignment } => IsNeverNull(assignment.Value),
                    _ => false
                };
                statements = AddUsing(LocalStorage(declarator.Symbol), neverNull, statements);
            }
        }
        return statements;
    }

    /// <summary>True for a value that is a new object: disposing it needs no null test.</summary>
    private static bool IsNeverNull(IRExpression value)
    {
        return value switch
        {
            IRNewObject or IRNewArray => true,
            IRCast { Kind: IRCastKind.Upcast } cast => IsNeverNull(cast.Operand),
            _ => false
        };
    }

    /// <summary>
    /// Adds the <see cref="IRUsing"/> that guards <paramref name="resource"/>, which already holds its
    /// value, and returns the statement list of its body. On an error the list itself comes back,
    /// so the body is still lowered and its own errors are reported.
    /// </summary>
    private List<IRStatement> AddUsing(IRExpression resource, bool neverNull, List<IRStatement> statements)
    {
        INamedTypeSymbol disposable = _main.GetSpecialType(SpecialType.System_IDisposable);
        IMethodSymbol? dispose = disposable.TypeKind == TypeKind.Interface
            ? disposable.GetMembers("Dispose").OfType<IMethodSymbol>().FirstOrDefault(method => method.Parameters.Length == 0)
            : null;
        if (dispose == null)
        {
            Report(InternalId, "The core library has no System.IDisposable with a Dispose method, which 'using' needs.", _currentLocation);
            return statements;
        }

        if (resource.Type.Symbol is not ITypeSymbol symbol) return statements; // an error was reported for the type

        // Interfaces are Type Classes: the resource must be a class or struct that implements
        // IDisposable. (A Dispose method that only has the right shape counts for ref structs
        // alone in C#, and CS2X has no ref structs.)
        if (!symbol.AllInterfaces.Contains(disposable, SymbolComparer))
        {
            Unsupported($"'using' with a resource of type '{symbol.ToDisplayString()}', which does not implement System.IDisposable,");
            return statements;
        }

        // The same binding as any call of an interface member: the implementation of the static
        // type, called directly unless it is a virtual method of a class.
        if (MakeCall(dispose, resource, Array.Empty<IRExpression>(), ImmutableArray<ITypeSymbol>.Empty, isVirtual: true) is not IRCall call)
        {
            return statements;
        }

        IRStatement disposeStatement = new IRExpressionStatement(call);
        if (resource.Type.IsReferenceType && !neverNull)
        {
            var whenNotNull = new IRBlock();
            whenNotNull.Statements.Add(disposeStatement);
            disposeStatement = new IRIf(
                new IRBinary(BooleanType, IRBinaryOperator.NotEqual, resource, new IRLiteral(resource.Type, null)), whenNotNull, null);
        }

        _ctx.Method.HasUsing = true;
        var result = new IRUsing(resource, call.Method, call.IsVirtual, disposeStatement) { Location = ToSourceLocation(_currentLocation) };
        WithoutCatch(result);
        statements.Add(result);
        return result.Body.Statements;
    }

    /// <summary>Notes a try, using or lock statement of the method: it has a second form, for a build without try and catch (<see cref="IRWithoutCatch"/>).</summary>
    private void WithoutCatch(IRStatement statement)
    {
        var place = new IRWithoutCatch(_ctx.Method, statement, BooleanType, Int32Type);
        switch (statement)
        {
            case IRTry tryStatement: tryStatement.WithoutCatch = place; break;
            case IRUsing usingStatement: usingStatement.WithoutCatch = place; break;
            case IRLock lockStatement: lockStatement.WithoutCatch = place; break;
        }
        _ctx.Method.WithoutCatch.Add(place);
    }

    private IRStatement LowerForEach(IForEachLoopOperation loop)
    {
        if (loop.IsAsynchronous) Unsupported("await foreach");

        IOperation collectionOperation = loop.Collection;
        while (collectionOperation is IConversionOperation conversion
            && conversion.OperatorMethod == null
            && (conversion.IsImplicit || conversion.Conversion.IsIdentity || Substitute(conversion.Type!, _ctx.TypeMap).TypeKind == TypeKind.Interface))
        {
            collectionOperation = conversion.Operand;
        }

        IRExpression collection = Expr(collectionOperation);
        IRType int32 = GetType(_main.GetSpecialType(SpecialType.System_Int32));
        IRType boolean = GetType(_main.GetSpecialType(SpecialType.System_Boolean));

        // foreach (var (a, b) in tuples): the element is deconstructed into new variables.
        bool deconstructs = loop.LoopControlVariable is ITupleOperation or IDeclarationExpressionOperation { Expression: ITupleOperation };
        ILocalSymbol? loopVariable = loop.LoopControlVariable is IVariableDeclaratorOperation declarator ? declarator.Symbol : loop.Locals.FirstOrDefault();
        if (loopVariable == null && !deconstructs)
        {
            Unsupported("This form of foreach");
            return new IREmptyStatement();
        }
        if (loopVariable is { IsRef: true })
        {
            Unsupported("a ref foreach variable");
            return new IREmptyStatement();
        }

        bool isArray = collection.Type.Kind == IRTypeKind.Array;
        bool isString = ReferenceEquals(collection.Type, _program.StringType);
        if (!isArray && !isString) return LowerForEachOverCollection(loop, collection, deconstructs, loopVariable);
        ITypeSymbol? elementSymbol = SymbolOf(collectionOperation) is IArrayTypeSymbol arraySymbol ? arraySymbol.ElementType : null;

        IRLocal collectionLocal = NewTemporary(collection.Type);
        IRLocal indexLocal = NewTemporary(int32);
        var collectionReference = new IRLocalReference(collectionLocal);
        var indexReference = new IRLocalReference(indexLocal);

        IRExpression element = isArray
            ? new IRArrayElement(collectionReference, indexReference)
            : StringCharAt(collectionReference, indexReference);

        var result = new IRFor();
        result.Initializers.Add(new IRExpressionStatement(new IRAssignment(collectionReference, collection)));
        result.Initializers.Add(new IRExpressionStatement(new IRAssignment(indexReference, new IRLiteral(int32, 0))));
        result.Condition = new IRBinary(boolean, IRBinaryOperator.LessThan, indexReference, LengthOf(collectionReference));
        result.Increments.Add(new IRIncrement(indexReference, isDecrement: false, isPostfix: false) { IsWrittenPostfix = true });

        result.Body = ForEachBody(loop, element, elementSymbol, deconstructs, loopVariable);
        return result;
    }

    /// <summary>
    /// The body of a foreach loop: the element goes into the loop variable, or is deconstructed
    /// into the variables of the loop, and the statements of the loop follow.
    /// </summary>
    private IRBlock ForEachBody(IForEachLoopOperation loop, IRExpression element, ITypeSymbol? elementSymbol, bool deconstructs, ILocalSymbol? loopVariable)
    {
        var body = new IRBlock();
        if (deconstructs)
        {
            var effects = new List<IRExpression>();
            bool onlyNewVariables = true;
            var parts = new DeconstructionParts();
            DeconstructionTarget target = DeconstructionTargetOf(loop.LoopControlVariable, true, effects, parts, ref onlyNewVariables);
            DeconstructValue(target, element, elementSymbol, isStable: false, direct: true, effects, effects, parts);
            foreach (IRExpression effect in effects) body.Statements.Add(new IRExpressionStatement(effect));
        }
        else
        {
            IRExpression storage = LocalStorage(loopVariable!);

            // "foreach (int? x in numbers)": an element that is or becomes a nullable value.
            ITypeSymbol variableSymbol = Substitute(loopVariable!.Type, _ctx.TypeMap);
            IRExpression value = elementSymbol != null && (NullableUnderlying(elementSymbol) != null || NullableUnderlying(variableSymbol) != null)
                ? ConvertNullable(element, elementSymbol, variableSymbol, isExplicit: true)
                : Coerce(element, storage.Type);
            if (storage is IRLocalReference local)
            {
                body.Statements.Add(new IRLocalDeclaration(local.Local, value));
            }
            else
            {
                body.Statements.Add(new IRExpressionStatement(new IRAssignment(storage, value)));
            }
        }
        body.Statements.Add(Block(loop.Body));
        BeginLoopIteration(loop.Syntax, body);
        return body;
    }

    /// <summary>
    /// foreach over a collection, which is any class or struct with a public GetEnumerator() whose
    /// result is a class or struct with "bool MoveNext()" and "Current": the pattern of C#, bound
    /// to the type the collection has here. A parameter of an interface type (IEnumerable&lt;T&gt;)
    /// has the type of its argument, as in every method that is compiled per argument type, so
    /// the loop is
    ///
    ///     enumerator = collection.GetEnumerator();
    ///     while (enumerator.MoveNext()) { T item = enumerator.Current; ... }
    ///
    /// with direct calls of the methods of the collection and of its enumerator. The enumerator
    /// is the struct or class itself and is never an interface, so nothing is boxed and nothing is
    /// dispatched. "Current" is a field read when the enumerator declares it as a property that
    /// is a field. An enumerator that implements IDisposable is disposed when the loop ends, as
    /// by a using statement.
    /// </summary>
    private IRStatement LowerForEachOverCollection(IForEachLoopOperation loop, IRExpression collection, bool deconstructs, ILocalSymbol? loopVariable)
    {
        ITypeSymbol? type = collection.Type.Symbol as ITypeSymbol;
        IMethodSymbol? getEnumerator = type == null || type.TypeKind == TypeKind.Interface ? null : FindEnumerationMethod(type, "GetEnumerator");
        ITypeSymbol? enumeratorType = getEnumerator?.ReturnType;
        if (enumeratorType != null && enumeratorType.TypeKind is not (TypeKind.Class or TypeKind.Struct)) enumeratorType = null;
        IMethodSymbol? moveNext = enumeratorType == null ? null : FindEnumerationMethod(enumeratorType, "MoveNext");
        IPropertySymbol? current = enumeratorType == null ? null : FindEnumerationCurrent(enumeratorType);
        if (getEnumerator == null || moveNext == null || current == null || moveNext.ReturnType.SpecialType != SpecialType.System_Boolean)
        {
            Unsupported($"foreach over '{collection.Type.FullName}' (what can be enumerated is an array, a string, and a class or struct with a public 'GetEnumerator()' whose result is a class or struct with 'bool MoveNext()' and 'Current')");
            return new IREmptyStatement();
        }

        IRExpression made = MakeCall(getEnumerator, collection, Array.Empty<IRExpression>(), ImmutableArray<ITypeSymbol>.Empty, isVirtual: true);
        var enumerator = new IRLocalReference(NewTemporary(made.Type));
        var result = new IRBlock();
        List<IRStatement> statements = result.Statements;
        statements.Add(new IRExpressionStatement(new IRAssignment(enumerator, made)));
        if (enumeratorType!.AllInterfaces.Contains(_main.GetSpecialType(SpecialType.System_IDisposable), SymbolComparer))
        {
            statements = AddUsing(enumerator, IsNeverNull(made), statements);
        }

        IRExpression condition = MakeCall(moveNext, enumerator, Array.Empty<IRExpression>(), ImmutableArray<ITypeSymbol>.Empty, isVirtual: true);
        IRBlock body = ForEachBody(loop, ReadProperty(current, enumerator), current.Type, deconstructs, loopVariable);
        statements.Add(new IRWhile(condition, body));
        return result;
    }

    /// <summary>The public method without parameters that the foreach pattern of C# finds in a type or in a class it derives from.</summary>
    private static IMethodSymbol? FindEnumerationMethod(ITypeSymbol type, string name)
    {
        for (ITypeSymbol? owner = type; owner != null; owner = owner.BaseType)
        {
            foreach (IMethodSymbol method in owner.GetMembers(name).OfType<IMethodSymbol>())
            {
                if (!method.IsStatic && method.Parameters.Length == 0 && !method.IsGenericMethod
                    && method.MethodKind == MethodKind.Ordinary && method.DeclaredAccessibility == Accessibility.Public) return method;
            }
        }
        return null;
    }

    private static IPropertySymbol? FindEnumerationCurrent(ITypeSymbol type)
    {
        for (ITypeSymbol? owner = type; owner != null; owner = owner.BaseType)
        {
            foreach (IPropertySymbol property in owner.GetMembers("Current").OfType<IPropertySymbol>())
            {
                if (!property.IsStatic && !property.IsIndexer && property.GetMethod != null && property.DeclaredAccessibility == Accessibility.Public) return property;
            }
        }
        return null;
    }

    private IRStatement LowerSwitch(ISwitchOperation operation)
    {
        if (NullableUnderlying(SymbolOf(operation.Value)) != null)
        {
            Unsupported("switch over a nullable value type (switch over its value: 'x.Value', or 'x ?? other')");
            return new IREmptyStatement();
        }

        IRExpression value = Expr(operation.Value);
        bool isString = ReferenceEquals(value.Type, _program.StringType);
        if (!isString && !value.Type.IsIntegral && value.Type.ScalarPrimitive != IRPrimitive.Boolean)
        {
            Unsupported($"switch over '{value.Type.FullName}'");
            return new IREmptyStatement();
        }

        IRType int32 = GetType(_main.GetSpecialType(SpecialType.System_Int32));
        IRType boolean = GetType(_main.GetSpecialType(SpecialType.System_Boolean));
        var sections = new List<IRSwitchSection>();
        var stringLabels = new List<IRLiteral>();

        foreach (ISwitchCaseOperation switchCase in operation.Cases)
        {
            var section = new IRSwitchSection();
            foreach (ICaseClauseOperation clause in switchCase.Clauses)
            {
                IOperation? labelValue = null;
                switch (clause)
                {
                    case IDefaultCaseClauseOperation:
                        section.IsDefault = true;
                        continue;
                    case ISingleValueCaseClauseOperation single:
                        labelValue = single.Value;
                        break;
                    case IPatternCaseClauseOperation { Guard: null, Pattern: IConstantPatternOperation constant }:
                        labelValue = constant.Value;
                        break;
                }

                if (labelValue == null || !labelValue.ConstantValue.HasValue)
                {
                    Unsupported("Pattern matching in a switch", clause.Syntax);
                    continue;
                }

                if (isString)
                {
                    section.Labels.Add(new IRLiteral(int32, stringLabels.Count));
                    stringLabels.Add(new IRLiteral(value.Type, labelValue.ConstantValue.Value));
                }
                else
                {
                    section.Labels.Add(new IRLiteral(value.Type, labelValue.ConstantValue.Value));
                }
            }

            LowerStatements(switchCase.Body, section.Body);
            sections.Add(section);
        }

        // Targets of 'goto case' / 'goto default' inside this switch get a label at their section.
        for (int i = 0; i < operation.Cases.Length; i++)
        {
            foreach (ICaseClauseOperation clause in operation.Cases[i].Clauses)
            {
                if (clause.Label != null && _ctx.CaseLabelTargets.Remove(clause.Label))
                {
                    sections[i].Body.Insert(0, new IRLabel(LabelName(clause.Label)));
                }
            }
        }

        IRExpression selector = value;
        if (isString)
        {
            // C89 lowering note: a string switch becomes a switch over the index of the matching label,
            // so 'break' and 'continue' inside the sections keep their meaning.
            var effects = new List<IRExpression>();
            IRExpression stable = Stabilize(value, effects);
            IRExpression chain = new IRLiteral(int32, -1);
            for (int i = stringLabels.Count - 1; i >= 0; i--)
            {
                chain = new IRConditional(int32, StringEquals(stable, stringLabels[i], boolean), new IRLiteral(int32, i), chain);
            }
            selector = effects.Count > 0 ? new IRSequence(effects, chain) : chain;
        }

        var result = new IRSwitch(selector);
        result.Sections.AddRange(sections);

        // The switch in its other form, a chain of tests, for an emitter whose language lacks the switch.
        result.Chain = new IRSwitchChain(_ctx.Method, result, boolean);
        _ctx.Method.SwitchChains.Add(result.Chain);
        return result;
    }
}

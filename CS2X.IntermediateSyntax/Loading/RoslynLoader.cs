using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CS2X.IntermediateSyntax.Loading;

public sealed class IRLoadResult
{
    public IRLoadResult(IRProgram program, IReadOnlyList<IRDiagnostic> diagnostics)
    {
        Program = program;
        Diagnostics = diagnostics;
    }

    public IRProgram Program { get; }
    public IReadOnlyList<IRDiagnostic> Diagnostics { get; }
    public bool Success => !Diagnostics.Any(d => d.Severity == IRDiagnosticSeverity.Error);
}

/// <summary>
/// Loads Roslyn compilations into IntermediateSyntax.
///
/// The loader binds through Roslyn's IOperation tree, starts at the entry point and follows everything
/// that is reachable. While doing so it specializes:
///  - generic types and methods, per set of type arguments;
///  - methods with interface-typed parameters (Type Classes), per concrete argument type.
/// The resulting program therefore has no type parameters and no interfaces.
/// </summary>
public sealed partial class RoslynLoader
{
    public const string UnsupportedId = "CS2X2001";
    public const string TypeClassId = "CS2X2002";
    public const string InternalId = "CS2X2999";

    private static readonly SymbolEqualityComparer SymbolComparer = SymbolEqualityComparer.Default;

    private readonly IReadOnlyList<CSharpCompilation> _compilations;
    private readonly CSharpCompilation _main;
    private readonly Dictionary<SyntaxTree, SemanticModel> _models = new();
    private readonly Dictionary<ITypeSymbol, IRType> _types = new(SymbolComparer);
    private readonly Dictionary<MethodKey, IRMethod> _methods = new(new MethodKeyComparer());
    private readonly Dictionary<IFieldSymbol, IRField> _fields = new(SymbolComparer);
    private readonly Queue<IRType> _pendingTypes = new();
    private readonly Queue<PendingBody> _pendingBodies = new();
    private readonly List<IRDiagnostic> _diagnostics = new();
    private readonly HashSet<string> _reported = new();
    private readonly IRProgram _program = new();
    private readonly HashSet<string> _typeNames = new();
    private Location? _currentLocation;

    private readonly IRRoots? _roots;
    private readonly bool _library;

    private RoslynLoader(IReadOnlyList<CSharpCompilation> compilations, IRRoots? roots, bool library)
    {
        _compilations = compilations;
        _main = compilations[^1];
        _roots = roots;
        _library = library;
    }

    /// <summary>
    /// Loads a set of compilations. The last compilation is the application and must contain the entry
    /// point; the others are the libraries it references, CoreLib included. With
    /// <paramref name="roots"/> the application has no entry point and is loaded from its root
    /// classes (<see cref="IRRoots"/>). With <paramref name="library"/> the program is one a
    /// host embeds: the methods it exports are loaded as <c>Main</c> is
    /// (<see cref="IRProgram.Exports"/>).
    /// </summary>
    public static IRLoadResult Load(IReadOnlyList<CSharpCompilation> compilations, IRRoots? roots = null, bool library = false)
    {
        var loader = new RoslynLoader(compilations, roots, library);
        loader.Run();
        return new IRLoadResult(loader._program, loader._diagnostics);
    }

    private void Run()
    {
        if (_roots != null)
        {
            RunRoots(_roots);
            return;
        }

        IMethodSymbol? entry = _main.GetEntryPoint(CancellationToken.None);
        if (entry == null)
        {
            Report(InternalId, "The program has no entry point. Add a static Main method.", null);
            return;
        }

        _program.ObjectType = GetType(_main.GetSpecialType(SpecialType.System_Object));
        _program.StringType = GetType(_main.GetSpecialType(SpecialType.System_String));
        _program.ArrayType = GetType(_main.GetSpecialType(SpecialType.System_Array));

        INamedTypeSymbol? exception = _main.GetTypeByMetadataName("System.Exception");
        if (exception != null) _program.ExceptionType = GetType(exception);

        LoadRuntimeHelpers();

        _currentLocation = entry.Locations.FirstOrDefault();
        if (entry.Parameters.Length > 1 || entry.IsGenericMethod)
        {
            Report(UnsupportedId, "The entry point must be 'static void Main()', 'static int Main()' or take a single 'string[] args' parameter.", _currentLocation);
            return;
        }

        _program.EntryPoint = GetMethod(entry);
        if (_library) LoadExports();
        Drain();
        LoadThreadEntry();
        OrderStaticConstructors();
    }

    /// <summary>
    /// Loads a program without an entry point (<see cref="IRRoots"/>): every class of the
    /// application that derives from the named class, in the order the application declares
    /// them, with its marked methods and its constructor, and what those reach.
    /// </summary>
    private void RunRoots(IRRoots roots)
    {
        _program.ObjectType = GetType(_main.GetSpecialType(SpecialType.System_Object));
        _program.StringType = GetType(_main.GetSpecialType(SpecialType.System_String));
        _program.ArrayType = GetType(_main.GetSpecialType(SpecialType.System_Array));

        INamedTypeSymbol? exception = _main.GetTypeByMetadataName("System.Exception");
        if (exception != null) _program.ExceptionType = GetType(exception);

        LoadRuntimeHelpers();

        INamedTypeSymbol? baseType = _main.GetTypeByMetadataName(roots.BaseType);
        if (baseType == null)
        {
            Report(InternalId, $"The core library has no class '{roots.BaseType}', which the classes of this kind of program derive from.", null);
            return;
        }

        var candidates = new List<INamedTypeSymbol>();
        CollectTypes(_main.Assembly.GlobalNamespace, candidates);
        candidates.Sort((a, b) =>
        {
            Location? first = a.Locations.FirstOrDefault(), second = b.Locations.FirstOrDefault();
            int order = string.Compare(first?.SourceTree?.FilePath, second?.SourceTree?.FilePath, StringComparison.OrdinalIgnoreCase);
            if (order == 0) order = (first?.SourceSpan.Start ?? 0).CompareTo(second?.SourceSpan.Start ?? 0);
            return order != 0 ? order : string.CompareOrdinal(a.ToDisplayString(), b.ToDisplayString());
        });

        foreach (INamedTypeSymbol candidate in candidates)
        {
            if (candidate.TypeKind != TypeKind.Class || candidate.IsAbstract || candidate.IsStatic) continue;
            if (candidate.IsGenericType || candidate.ContainingType is { IsGenericType: true }) continue;
            if (roots.TypeAttribute != null && !candidate.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString() == roots.TypeAttribute)) continue;

            var chain = new List<INamedTypeSymbol>();
            bool derives = false;
            for (INamedTypeSymbol? type = candidate; type != null; type = type.BaseType)
            {
                if (SymbolComparer.Equals(type, baseType))
                {
                    derives = true;
                    break;
                }
                chain.Add(type);
            }
            if (!derives) continue;
            chain.Reverse();

            _currentLocation = candidate.Locations.FirstOrDefault();
            var root = new IRRoot(GetType(candidate));
            _program.Roots.Add(root);
            SetUp(root.Type);

            foreach (INamedTypeSymbol type in chain)
            {
                foreach (IMethodSymbol method in type.GetMembers().OfType<IMethodSymbol>())
                {
                    if (method.MethodKind != MethodKind.Ordinary || !IsRootMethod(method, roots)) continue;
                    _currentLocation = method.Locations.FirstOrDefault();
                    if (method.IsGenericMethod)
                    {
                        Unsupported($"A generic method that something outside the program calls ('{method.ToDisplayString()}')");
                        continue;
                    }
                    root.Methods.Add(GetMethod(method));
                }
            }

            IMethodSymbol? constructor = candidate.InstanceConstructors.FirstOrDefault(each => each.Parameters.Length == 0);
            if (constructor != null) root.Constructor = GetMethod(constructor);
        }

        _currentLocation = null;
        Drain();
        OrderStaticConstructors();
    }

    /// <summary>
    /// Loads the methods a library exports (<see cref="IRExport"/>): every static method of the
    /// projects of the program that has the attribute with a name. Each is a root, like Main.
    /// A name is the name of one method of the whole program; the analyzers see one project at
    /// a time, so two methods of different projects with one name are found here.
    /// </summary>
    private void LoadExports()
    {
        var byName = new Dictionary<string, IMethodSymbol>(StringComparer.Ordinal);
        foreach (CSharpCompilation compilation in _compilations)
        {
            var types = new List<INamedTypeSymbol>();
            CollectTypes(compilation.Assembly.GlobalNamespace, types);
            var exported = new List<(IMethodSymbol Method, string Name, Location? Location)>();
            foreach (INamedTypeSymbol type in types)
            {
                if (type.IsGenericType || type.ContainingType is { IsGenericType: true }) continue;
                foreach (IMethodSymbol method in type.GetMembers().OfType<IMethodSymbol>())
                {
                    if (method.MethodKind != MethodKind.Ordinary || !method.IsStatic || method.IsGenericMethod) continue;
                    foreach (AttributeData attribute in method.GetAttributes())
                    {
                        if (attribute.AttributeClass?.ToDisplayString() != IRExport.AttributeName) continue;
                        foreach (KeyValuePair<string, TypedConstant> argument in attribute.NamedArguments)
                        {
                            if (argument.Key != IRExport.EntryPointName || argument.Value.Value is not string name || name.Length == 0) continue;
                            exported.Add((method, name, attribute.ApplicationSyntaxReference?.GetSyntax().GetLocation() ?? method.Locations.FirstOrDefault()));
                        }
                    }
                }
            }
            exported.Sort((a, b) =>
            {
                int order = string.Compare(a.Location?.SourceTree?.FilePath, b.Location?.SourceTree?.FilePath, StringComparison.OrdinalIgnoreCase);
                if (order == 0) order = (a.Location?.SourceSpan.Start ?? 0).CompareTo(b.Location?.SourceSpan.Start ?? 0);
                return order != 0 ? order : string.CompareOrdinal(a.Method.ToDisplayString(), b.Method.ToDisplayString());
            });

            foreach ((IMethodSymbol method, string name, Location? location) in exported)
            {
                _currentLocation = location;
                if (byName.TryGetValue(name, out IMethodSymbol? other))
                {
                    Report(UnsupportedId,
                        $"'{method.ToDisplayString()}' and '{other.ToDisplayString()}' are both exported under the name '{name}' (EntryPoint): a host calls one method by a name.", location);
                    continue;
                }
                byName.Add(name, method);
                _program.Exports.Add(new IRExport(GetMethod(method), name) { Location = ToSourceLocation(location) });
            }
        }
        _currentLocation = null;
    }

    private static void CollectTypes(INamespaceOrTypeSymbol container, List<INamedTypeSymbol> types)
    {
        foreach (ISymbol member in container.GetMembers())
        {
            if (member is INamespaceSymbol @namespace)
            {
                CollectTypes(@namespace, types);
            }
            else if (member is INamedTypeSymbol type)
            {
                types.Add(type);
                CollectTypes(type, types);
            }
        }
    }

    private static bool IsRootMethod(IMethodSymbol method, IRRoots roots)
    {
        foreach (AttributeData attribute in method.GetAttributes())
        {
            string? name = attribute.AttributeClass?.ToDisplayString();
            if (name != null && roots.MethodAttributes.Contains(name)) return true;
        }
        return false;
    }

    /// <summary>Records the attributes written on a symbol as data (<see cref="IRAttribute"/>). No type is loaded for them.</summary>
    private static void LoadAttributes(ISymbol? symbol, List<IRAttribute> attributes)
    {
        if (symbol == null) return;
        foreach (AttributeData attribute in symbol.GetAttributes())
        {
            if (attribute.AttributeClass == null) continue;
            var named = new Dictionary<string, object?>();
            foreach (KeyValuePair<string, TypedConstant> argument in attribute.NamedArguments) named[argument.Key] = AttributeValue(argument.Value);
            attributes.Add(new IRAttribute(attribute.AttributeClass.ToDisplayString(), attribute.ConstructorArguments.Select(AttributeValue).ToArray(), named)
            {
                Location = ToSourceLocation(attribute.ApplicationSyntaxReference?.GetSyntax().GetLocation())
            });
        }
    }

    private static object? AttributeValue(TypedConstant constant)
    {
        return constant.Kind switch
        {
            TypedConstantKind.Array => constant.IsNull ? null : constant.Values.Select(AttributeValue).ToArray(),
            TypedConstantKind.Type => (constant.Value as ITypeSymbol)?.ToDisplayString(),
            TypedConstantKind.Error => null,
            _ => constant.Value
        };
    }

    /// <summary>
    /// Fills in <see cref="IRProgram.StaticConstructorOrder"/> once everything reachable is loaded.
    /// The loader says in which order the program declares its types, which only the C# has
    /// (<see cref="IRStartup"/>, rule 1); the rest of the order comes from the IntermediateSyntax.
    /// </summary>
    private void OrderStaticConstructors()
    {
        var projects = new Dictionary<SyntaxTree, int>();
        for (int i = 0; i < _compilations.Count; i++)
        {
            foreach (SyntaxTree tree in _compilations[i].SyntaxTrees) projects[tree] = i;
        }

        (int Project, string File, int Position) Declared(IRType type)
        {
            (int Project, string File, int Position) first = (int.MaxValue, "", 0);
            if (type.Symbol is not ISymbol symbol) return first;
            // A partial type is declared where its first part is.
            foreach (Location location in symbol.OriginalDefinition.Locations)
            {
                if (location.SourceTree == null || !projects.TryGetValue(location.SourceTree, out int project)) continue;
                var candidate = (project, location.SourceTree.FilePath, location.SourceSpan.Start);
                if (candidate.project < first.Project
                    || candidate.project == first.Project && (first.File.Length == 0
                        || string.Compare(candidate.FilePath, first.File, StringComparison.OrdinalIgnoreCase) < 0
                        || string.Equals(candidate.FilePath, first.File, StringComparison.OrdinalIgnoreCase) && candidate.Start < first.Position))
                {
                    first = candidate;
                }
            }
            return first;
        }

        var declared = new List<(IRType Type, (int Project, string File, int Position) Place)>();
        foreach (IRType type in _program.Types)
        {
            if (IRStartup.HasStaticConstructor(type)) declared.Add((type, Declared(type)));
        }
        declared.Sort((a, b) =>
        {
            int order = a.Place.Project.CompareTo(b.Place.Project);
            if (order == 0) order = string.Compare(a.Place.File, b.Place.File, StringComparison.OrdinalIgnoreCase);
            if (order == 0) order = a.Place.Position.CompareTo(b.Place.Position);
            // The types made from one generic type.
            return order != 0 ? order : string.CompareOrdinal(a.Type.FullName, b.Type.FullName);
        });

        _program.StaticConstructorOrder.AddRange(IRStartup.Order(declared.Select(entry => entry.Type).ToList(), _program.AllMethods));
    }

    private const string ThreadingNamespace = "System.Threading";

    /// <summary>
    /// A program that can reach Thread.Start also needs the method a new thread begins in. Nothing
    /// in the program calls it (the target's runtime does), so it is loaded here, after everything
    /// reachable is known, and only then: a program that starts no thread must not change.
    /// </summary>
    private void LoadThreadEntry()
    {
        if (!_program.CanStartThreads) return;
        IMethodSymbol? run = _main.GetTypeByMetadataName(ThreadingNamespace + ".Thread")?.GetMembers("Run").OfType<IMethodSymbol>()
            .FirstOrDefault(method => method.IsStatic && !method.IsGenericMethod && method.Parameters.Length == 1);
        if (run == null)
        {
            Report(InternalId, "The core library has no static System.Threading.Thread.Run(Thread) method, which starting a thread needs.", null);
            return;
        }
        _program.ThreadEntry = GetMethod(run);
        Drain();
    }

    /// <summary>The members of the core library that depend on which thread holds a lock (<see cref="IRProgram.ObservesLocks"/>).</summary>
    private static bool ObservesLocks(IMethodSymbol symbol)
    {
        INamedTypeSymbol type = symbol.ContainingType.OriginalDefinition;
        if (symbol.IsStatic) return symbol.Name is "Wait" or "Pulse" or "PulseAll" or "IsEntered" && IsThreadingType(type, "Monitor");
        return symbol.Name == "get_IsHeldByCurrentThread" && IsThreadingType(type, "Lock");
    }

    private static bool IsThreadingType(INamedTypeSymbol symbol, string name)
    {
        return symbol.Name == name && symbol.Arity == 0 && symbol.ContainingType == null
            && symbol.ContainingNamespace?.ToDisplayString() == ThreadingNamespace;
    }

    private void Drain()
    {
        while (_pendingTypes.Count > 0 || _pendingBodies.Count > 0)
        {
            while (_pendingTypes.Count > 0) SetUp(_pendingTypes.Dequeue());
            if (_pendingBodies.Count > 0) CompileBody(_pendingBodies.Dequeue());
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Diagnostics
    // ---------------------------------------------------------------------------------------------

    private void Report(string id, string message, Location? location)
    {
        IRSourceLocation? source = ToSourceLocation(location);
        string key = $"{id}|{message}|{source}";
        if (!_reported.Add(key)) return;
        _diagnostics.Add(new IRDiagnostic(id, IRDiagnosticSeverity.Error, message, source));
    }

    private void Unsupported(string what, SyntaxNode? node = null)
    {
        Report(UnsupportedId, $"{what} is not supported by CS2X.", node?.GetLocation() ?? _currentLocation);
    }

    private static IRSourceLocation? ToSourceLocation(Location? location)
    {
        if (location == null || !location.IsInSource) return null;
        FileLinePositionSpan span = location.GetLineSpan();
        return new IRSourceLocation(span.Path, span.StartLinePosition.Line + 1, span.StartLinePosition.Character + 1);
    }

    private SemanticModel GetModel(SyntaxTree tree)
    {
        if (_models.TryGetValue(tree, out SemanticModel? model)) return model;
        foreach (CSharpCompilation compilation in _compilations)
        {
            if (compilation.ContainsSyntaxTree(tree))
            {
                model = compilation.GetSemanticModel(tree);
                _models.Add(tree, model);
                return model;
            }
        }
        throw new InvalidOperationException($"Syntax tree '{tree.FilePath}' does not belong to any loaded compilation.");
    }

    // ---------------------------------------------------------------------------------------------
    // Types
    // ---------------------------------------------------------------------------------------------

    private IRType GetType(ITypeSymbol symbol)
    {
        if (_types.TryGetValue(symbol, out IRType? existing)) return existing;


        // A tuple type with element names is the same type as the one without them.
        ITypeSymbol plain = StripTupleNames(symbol);
        if (!ReferenceEquals(plain, symbol))
        {
            IRType type = GetType(plain);
            _types[symbol] = type;
            return type;
        }

        switch (symbol.TypeKind)
        {
            case TypeKind.Array:
                return CreateArrayType((IArrayTypeSymbol)symbol);

            case TypeKind.Class:
            case TypeKind.Struct:
            case TypeKind.Enum:
            case TypeKind.Delegate:
                return CreateNamedType((INamedTypeSymbol)symbol);

            case TypeKind.Interface:
                Report(TypeClassId,
                    $"Interface '{symbol.ToDisplayString()}' is a Type Class and cannot be used as the type of a value here. " +
                    "Interfaces may only constrain generic parameters or be the type of a method parameter.",
                    _currentLocation);
                return ErrorType();

            case TypeKind.TypeParameter:
                Report(InternalId, $"Type parameter '{symbol.Name}' was not specialized.", _currentLocation);
                return ErrorType();

            case TypeKind.Pointer:
            case TypeKind.FunctionPointer:
                Unsupported("Pointer types");
                return ErrorType();

            case TypeKind.Dynamic:
                Unsupported("'dynamic'");
                return ErrorType();

            default:
                Unsupported($"Type '{symbol.ToDisplayString()}'");
                return ErrorType();
        }
    }

    private IRType ErrorType() => _program.ObjectType ?? GetType(_main.GetSpecialType(SpecialType.System_Object));

    private IRType Register(ITypeSymbol symbol, IRType type)
    {
        type.Symbol = symbol;
        _types.Add(symbol, type);
        _program.Types.Add(type);
        _pendingTypes.Enqueue(type);
        return type;
    }

    private IRType CreateArrayType(IArrayTypeSymbol symbol)
    {
        if (symbol.Rank != 1)
        {
            Unsupported("Multi-dimensional arrays");
        }

        IRType element = GetType(symbol.ElementType);
        if (_types.TryGetValue(symbol, out IRType? existing)) return existing;

        var type = new IRType(element.FullName + "[]", element.Namespace, element.Name + "[]", IRTypeKind.Array)
        {
            ElementType = element,
            IsSealed = true
        };
        Register(symbol, type);
        type.BaseType = GetType(_main.GetSpecialType(SpecialType.System_Array));
        return type;
    }

    private IRType CreateNamedType(INamedTypeSymbol symbol)
    {
        IRTypeKind kind;
        IRPrimitive primitive = IRPrimitive.None;
        switch (symbol.SpecialType)
        {
            case SpecialType.System_Void: kind = IRTypeKind.Void; break;
            case SpecialType.System_Boolean: kind = IRTypeKind.Primitive; primitive = IRPrimitive.Boolean; break;
            case SpecialType.System_Char: kind = IRTypeKind.Primitive; primitive = IRPrimitive.Char; break;
            case SpecialType.System_SByte: kind = IRTypeKind.Primitive; primitive = IRPrimitive.SByte; break;
            case SpecialType.System_Byte: kind = IRTypeKind.Primitive; primitive = IRPrimitive.Byte; break;
            case SpecialType.System_Int16: kind = IRTypeKind.Primitive; primitive = IRPrimitive.Int16; break;
            case SpecialType.System_UInt16: kind = IRTypeKind.Primitive; primitive = IRPrimitive.UInt16; break;
            case SpecialType.System_Int32: kind = IRTypeKind.Primitive; primitive = IRPrimitive.Int32; break;
            case SpecialType.System_UInt32: kind = IRTypeKind.Primitive; primitive = IRPrimitive.UInt32; break;
            case SpecialType.System_Int64: kind = IRTypeKind.Primitive; primitive = IRPrimitive.Int64; break;
            case SpecialType.System_UInt64: kind = IRTypeKind.Primitive; primitive = IRPrimitive.UInt64; break;
            case SpecialType.System_Single: kind = IRTypeKind.Primitive; primitive = IRPrimitive.Single; break;
            case SpecialType.System_Double: kind = IRTypeKind.Primitive; primitive = IRPrimitive.Double; break;
            case SpecialType.System_IntPtr: kind = IRTypeKind.Primitive; primitive = IRPrimitive.IntPtr; break;
            case SpecialType.System_UIntPtr: kind = IRTypeKind.Primitive; primitive = IRPrimitive.UIntPtr; break;
            default:
                kind = symbol.TypeKind switch
                {
                    TypeKind.Enum => IRTypeKind.Enum,
                    TypeKind.Struct => IRTypeKind.Struct,
                    TypeKind.Delegate => IRTypeKind.Delegate,
                    _ => IRTypeKind.Class
                };
                break;
        }

        // The one ref struct there is: C# only accepts "lock" on a System.Threading.Lock when the
        // core library declares Lock.Scope as one. It is used as an ordinary struct.
        if (symbol.IsRefLikeType && !(symbol.Name == "Scope" && symbol.ContainingType is { } outer && IsThreadingType(outer, "Lock")))
        {
            Unsupported("ref structs");
        }

        string @namespace = symbol.ContainingNamespace is { IsGlobalNamespace: false } ns ? ns.ToDisplayString() : "";
        string name = TypeDisplayName(symbol);
        string fullName = @namespace.Length == 0 ? name : @namespace + "." + name;

        var type = new IRType(UniqueTypeName(fullName), @namespace, name, kind)
        {
            Primitive = primitive,
            IsAbstract = symbol.IsAbstract,
            IsSealed = symbol.IsSealed || symbol.IsValueType || symbol.IsStatic,
            IsStatic = symbol.IsStatic,
            IsCoreLibrary = SymbolEqualityComparer.Default.Equals(symbol.ContainingAssembly, _main.GetSpecialType(SpecialType.System_Object).ContainingAssembly),
            NativeName = NativeNameFor(GetNativeName(symbol.OriginalDefinition), symbol, null)
        };
        LoadAttributes(symbol.OriginalDefinition, type.Attributes);
        Register(symbol, type);
        foreach (ITypeSymbol argument in symbol.TypeArguments)
        {
            if (argument.TypeKind != TypeKind.TypeParameter && argument.TypeKind != TypeKind.Error) type.TypeArguments.Add(GetType(argument));
        }
        CheckNumericTypeArguments(symbol);
        if (type.NativeName != null && @namespace == ThreadingNamespace) _program.UsesThreadingRuntime = true;

        // A value type is not an object: what C# says it inherits from (System.ValueType,
        // System.Enum, System.Object) is not part of it here (IRType.BaseType).
        if (symbol.BaseType != null && !symbol.IsValueType) type.BaseType = GetType(symbol.BaseType);
        if (kind == IRTypeKind.Enum && symbol.EnumUnderlyingType != null)
        {
            type.EnumUnderlyingType = GetType(symbol.EnumUnderlyingType);
            foreach (IFieldSymbol member in symbol.GetMembers().OfType<IFieldSymbol>())
            {
                if (member.HasConstantValue && member.ConstantValue != null) type.EnumMembers.Add(new IREnumMember(member.Name, member.ConstantValue));
            }
        }
        if (NullableUnderlying(symbol) is { } underlying) type.NullableUnderlying = GetType(underlying);
        return type;
    }

    private string UniqueTypeName(string fullName)
    {
        string candidate = fullName;
        int counter = 1;
        while (!_typeNames.Add(candidate)) candidate = fullName + "$" + counter++;
        return candidate;
    }

    private string TypeDisplayName(INamedTypeSymbol symbol)
    {
        string name = symbol.Name;
        if (symbol.TypeArguments.Length > 0)
        {
            name += "<" + string.Join(", ", symbol.TypeArguments.Select(TypeArgumentName)) + ">";
        }
        return symbol.ContainingType != null ? TypeDisplayName(symbol.ContainingType) + "." + name : name;
    }

    private string? GetNativeName(ISymbol symbol)
    {
        // A target whose core library is one source for several languages names the attribute of its own (IRRoots.NativeAttribute).
        if (_roots?.NativeAttribute is { } own && GetNameAttribute(symbol, own) is { } name) return name;
        return GetNameAttribute(symbol, "NativeAttribute");
    }

    /// <summary>
    /// The native name of one copy of a generic type, or of a member of it or of a generic method.
    /// A native runtime is written by hand and has no generics, so it has one name for every
    /// type argument it serves. Where the name written in [CS2X.Native] has the name of a type
    /// parameter in braces, that part becomes the name of the type argument of this copy, in
    /// lower case:
    ///
    ///     [CS2X.Native("cs2x_vector_{T}")]
    ///     public struct Vector&lt;T&gt;          cs2x_vector_single for Vector&lt;float&gt;
    ///
    ///     [CS2X.Native("cs2x_vector_{T}_add")]
    ///     public static extern Vector&lt;T&gt; operator +(...)
    ///                                     cs2x_vector_int32_add for Vector&lt;int&gt;
    ///
    /// The type argument is a primitive number type (<see cref="NativeTypeName"/>): those are
    /// the types a native runtime has names for. Any other one is an error here, where the copy
    /// is made, because there is nothing native it could be bound to. A name without braces is
    /// the same for every copy, as before.
    /// </summary>
    private string? NativeNameFor(string? name, INamedTypeSymbol? containingType, IMethodSymbol? method)
    {
        if (name == null || name.IndexOf('{') < 0) return name;

        Dictionary<ITypeParameterSymbol, ITypeSymbol> map = BuildTypeMap(containingType, method);
        var result = new System.Text.StringBuilder();
        int position = 0;
        while (position < name.Length)
        {
            int open = name.IndexOf('{', position);
            int close = open < 0 ? -1 : name.IndexOf('}', open);
            if (close < 0)
            {
                result.Append(name, position, name.Length - position);
                break;
            }

            result.Append(name, position, open - position);
            string parameter = name.Substring(open + 1, close - open - 1);
            position = close + 1;

            ITypeSymbol? argument = null;
            foreach (KeyValuePair<ITypeParameterSymbol, ITypeSymbol> entry in map)
            {
                if (entry.Key.Name == parameter) argument = entry.Value;
            }

            string owner = (method ?? (ISymbol?)containingType)?.ToDisplayString() ?? name;
            if (argument == null)
            {
                Report(UnsupportedId, $"The native name '{name}' of '{owner}' has '{{{parameter}}}', and neither the member nor its type has a type parameter of that name.", _currentLocation);
                result.Append(parameter);
            }
            else if (NativeTypeName(argument) is string native)
            {
                result.Append(native);
            }
            else
            {
                Report(UnsupportedId,
                    $"'{owner}' cannot have the type argument '{argument.ToDisplayString()}': it is native code ('{name}'), which exists for the primitive number types only " +
                    "(sbyte, byte, short, ushort, int, uint, long, ulong, float, double).",
                    _currentLocation);
                result.Append(parameter);
            }
        }
        return result.ToString();
    }

    /// <summary>
    /// What a native name has for a type argument (<see cref="NativeNameFor"/>): the name of a
    /// primitive number type as System declares it, in lower case ("int32", "single", "sbyte"),
    /// and null for every other type. The integers of the size of a pointer are not among them:
    /// their size is the platform's, and one native name could not stand for both.
    /// </summary>
    private static string? NativeTypeName(ITypeSymbol type)
    {
        switch (type.SpecialType)
        {
            case SpecialType.System_SByte:
            case SpecialType.System_Byte:
            case SpecialType.System_Int16:
            case SpecialType.System_UInt16:
            case SpecialType.System_Int32:
            case SpecialType.System_UInt32:
            case SpecialType.System_Int64:
            case SpecialType.System_UInt64:
            case SpecialType.System_Single:
            case SpecialType.System_Double:
                return type.Name.ToLowerInvariant();
            default:
                return null;
        }
    }

    /// <summary>
    /// The path given by [CS2X.NativeFieldName("path")] on a property, or null. Such a property has
    /// no storage and no accessor: reading it reads the field the path names (<see cref="NativeField"/>).
    /// </summary>
    private static string? GetNativeFieldName(IPropertySymbol property) => GetNameAttribute(property.OriginalDefinition, "NativeFieldNameAttribute");

    /// <summary>The name given by a [CS2X.Native("name")] or [CS2X.NativeAtomic("name")] attribute, or null.</summary>
    private static string? GetNameAttribute(ISymbol symbol, string attributeName)
    {
        foreach (AttributeData attribute in symbol.GetAttributes())
        {
            INamedTypeSymbol? attributeClass = attribute.AttributeClass;
            if (attributeClass != null && attributeClass.Name == attributeName && attributeClass.ContainingNamespace?.ToDisplayString() == "CS2X"
                && attribute.ConstructorArguments.Length == 1 && attribute.ConstructorArguments[0].Value is string name)
            {
                return name;
            }
        }
        return null;
    }

    private static bool IsThreadStatic(IFieldSymbol symbol)
    {
        foreach (AttributeData attribute in symbol.GetAttributes())
        {
            if (attribute.AttributeClass is { Name: "ThreadStaticAttribute" } attributeClass
                && attributeClass.ContainingNamespace?.ToDisplayString() == "System")
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>Fills in the members of a type: fields, virtual table and static initialization.</summary>
    private void SetUp(IRType type)
    {
        if (type.IsSetUp) return;
        type.IsSetUp = true;

        if (type.BaseType != null)
        {
            SetUp(type.BaseType);
            type.VirtualTable.AddRange(type.BaseType.VirtualTable);
        }

        if (type.Symbol is not INamedTypeSymbol symbol) return;
        Location? savedLocation = _currentLocation;
        _currentLocation = symbol.Locations.FirstOrDefault();

        if (type.Kind is not (IRTypeKind.Enum or IRTypeKind.Void))
        {
            foreach (IFieldSymbol field in symbol.GetMembers().OfType<IFieldSymbol>())
            {
                if (field.IsConst) continue;
                if (type.Kind == IRTypeKind.Primitive && !field.IsStatic) continue;
                // A property that is another field under its own name has no storage ([NativeFieldName]).
                if (field.AssociatedSymbol is IPropertySymbol named && GetNativeFieldName(named) != null) continue;
                if (field.AssociatedSymbol is IPropertySymbol hidden && HasAccessorBody(hidden))
                {
                    // The analyzers refuse this first (CS2X1028). A build without them must not read
                    // the property as a field and drop the bodies of its accessors.
                    Report(UnsupportedId,
                        $"Property '{hidden.OriginalDefinition.ToDisplayString()}' has an accessor with a body and the hidden field C# gives such a property (the 'field' keyword, or one accessor with a body and one without), which is not supported by CS2X. " +
                        "The accessors of a property all have bodies and are methods, or none has and the property is a field; keep the value in a field the type declares.",
                        hidden.Locations.FirstOrDefault());
                }
                CreateField(type, field);
            }
        }

        foreach (IMethodSymbol method in symbol.GetMembers().OfType<IMethodSymbol>())
        {
            // A value type has no virtual table: a method it declares with "override" is a method of its own.
            if (type.IsValueType) break;
            if (!(method.IsVirtual || method.IsAbstract || method.IsOverride)) continue;
            if (method.MethodKind is not (MethodKind.Ordinary or MethodKind.PropertyGet or MethodKind.PropertySet)) continue;
            if (method.IsGenericMethod)
            {
                Report(UnsupportedId, $"Generic virtual method '{method.ToDisplayString()}' is not supported by CS2X.", method.Locations.FirstOrDefault());
                continue;
            }

            IRMethod ir = GetMethod(method);
            IRMethod? overridden = null;
            if (method.IsOverride && method.OverriddenMethod != null)
            {
                overridden = GetMethod(method.OverriddenMethod);
                SetUp(overridden.DeclaringType);
            }

            if (overridden != null && overridden.VirtualSlot >= 0 && overridden.VirtualSlot < type.VirtualTable.Count)
            {
                ir.VirtualSlot = overridden.VirtualSlot;
                ir.SlotMethod = overridden.SlotMethod;
                ir.SlotDeclaringType = overridden.SlotDeclaringType;
                type.VirtualTable[ir.VirtualSlot] = ir;
            }
            else
            {
                ir.VirtualSlot = type.VirtualTable.Count;
                ir.SlotMethod = ir;
                ir.SlotDeclaringType = type;
                type.VirtualTable.Add(ir);
            }
        }

        if (type.Kind == IRTypeKind.Delegate && symbol.DelegateInvokeMethod != null)
        {
            type.DelegateInvoke = GetMethod(symbol.DelegateInvokeMethod);
        }

        SetUpStaticInitialization(type, symbol);
        _currentLocation = savedLocation;
    }

    private IRField CreateField(IRType type, IFieldSymbol symbol)
    {
        string name = symbol.AssociatedSymbol is IPropertySymbol property ? property.Name : symbol.Name;
        var field = new IRField(name, GetType(symbol.Type), type, symbol.IsStatic)
        {
            IsReadOnly = symbol.IsReadOnly,
            IsProperty = symbol.AssociatedSymbol is IPropertySymbol,
            NativeName = NativeNameFor(GetNativeName(symbol.OriginalDefinition.AssociatedSymbol ?? symbol.OriginalDefinition), symbol.ContainingType, null),
            IsVolatile = symbol.IsVolatile,
            IsThreadStatic = symbol.IsStatic && IsThreadStatic(symbol.OriginalDefinition)
        };
        LoadAttributes(symbol.OriginalDefinition.AssociatedSymbol, field.Attributes);
        LoadAttributes(symbol.OriginalDefinition, field.Attributes);
        _fields[symbol] = field;
        (symbol.IsStatic ? type.StaticFields : type.Fields).Add(field);
        return field;
    }

    private IRField GetField(IFieldSymbol symbol)
    {
        IRType declaringType = GetType(symbol.ContainingType);
        SetUp(declaringType);
        if (_fields.TryGetValue(symbol, out IRField? field)) return field;
        if (symbol.AssociatedSymbol is IPropertySymbol named && GetNativeFieldName(named) is string path)
        {
            // Only an assignment gets here: every read is the field the path names.
            Report(UnsupportedId, $"Property '{named.ToDisplayString()}' is the field '{path}' under another name ([NativeFieldName]) and has no storage of its own: it cannot be assigned. Assign the field it names.", _currentLocation);
            return new IRField(named.Name, GetType(symbol.Type), declaringType, symbol.IsStatic);
        }
        Report(InternalId, $"Field '{symbol.ToDisplayString()}' was not found.", _currentLocation);
        return CreateField(declaringType, symbol);
    }

    /// <summary>
    /// Decides how the statics of a type are initialized. Constant initializers become static data;
    /// anything else (or an explicit static constructor) makes the type get a static constructor method
    /// that the program runs when it starts (<see cref="IRProgram.StaticConstructorOrder"/>).
    /// </summary>
    private void SetUpStaticInitialization(IRType type, INamedTypeSymbol symbol)
    {
        INamedTypeSymbol definition = symbol.OriginalDefinition;
        IMethodSymbol? explicitConstructor = definition.StaticConstructors.FirstOrDefault(c => !c.IsImplicitlyDeclared);
        var initializers = new List<(IFieldSymbol Field, EqualsValueClauseSyntax Syntax)>();
        var typeMap = BuildTypeMap(symbol, null);

        foreach (ISymbol member in definition.GetMembers())
        {
            if (!member.IsStatic) continue;
            IFieldSymbol? field = member switch
            {
                IFieldSymbol { IsConst: false, IsImplicitlyDeclared: false } f => f,
                IPropertySymbol p => FindBackingField(p),
                _ => null
            };
            if (field == null) continue;
            EqualsValueClauseSyntax? syntax = GetInitializerSyntax(member);
            if (syntax == null) continue;

            IOperation? operation = GetModel(syntax.SyntaxTree).GetOperation(syntax.Value);
            IRField irField = GetField(Substitute(field, typeMap));
            if (operation != null && operation.ConstantValue.HasValue
                && (irField.Type.IsScalar || ReferenceEquals(irField.Type, _program.StringType))
                && MakeLiteral(irField.Type, operation.ConstantValue.Value) is IRLiteral constant)
            {
                irField.ConstantInitializer = constant;
            }
            else
            {
                initializers.Add((field, syntax));
            }
        }

        if (explicitConstructor == null && initializers.Count == 0) return;

        var constructor = new IRMethod(".cctor", type, IRMethodKind.StaticConstructor, isStatic: true)
        {
            ReturnType = GetType(_main.GetSpecialType(SpecialType.System_Void)),
            Location = ToSourceLocation(symbol.Locations.FirstOrDefault())
        };
        type.StaticConstructor = constructor;
        type.Methods.Add(constructor);
        _pendingBodies.Enqueue(new PendingBody(constructor, explicitConstructor, symbol, ImmutableArray<ITypeSymbol>.Empty, initializers));
    }

    private static EqualsValueClauseSyntax? GetInitializerSyntax(ISymbol member)
    {
        SyntaxNode? node = member.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax();
        return node switch
        {
            VariableDeclaratorSyntax declarator => declarator.Initializer,
            PropertyDeclarationSyntax property => property.Initializer,
            _ => null
        };
    }

    /// <summary>
    /// Whether the property is written with a body: an expression body, or an accessor that has
    /// one. A property is a field (no accessor has a body, <see cref="FindBackingField"/>) or it
    /// is methods (every accessor has one); one with a body and a field of the compiler as well
    /// is neither, and is refused where the fields of its type are made.
    /// </summary>
    private static bool HasAccessorBody(IPropertySymbol property)
    {
        foreach (SyntaxReference reference in property.OriginalDefinition.DeclaringSyntaxReferences)
        {
            if (reference.GetSyntax() is not PropertyDeclarationSyntax declaration) continue;
            if (declaration.ExpressionBody != null) return true;
            if (declaration.AccessorList == null) continue;
            foreach (AccessorDeclarationSyntax accessor in declaration.AccessorList.Accessors)
            {
                if (accessor.Body != null || accessor.ExpressionBody != null) return true;
            }
        }
        return false;
    }

    /// <summary>The compiler-generated storage of an auto-property, or null when the property has accessor bodies.</summary>
    private static IFieldSymbol? FindBackingField(IPropertySymbol property)
    {
        IPropertySymbol definition = property.OriginalDefinition;
        foreach (IFieldSymbol field in definition.ContainingType.GetMembers().OfType<IFieldSymbol>())
        {
            if (SymbolComparer.Equals(field.AssociatedSymbol, definition)) return field;
        }
        return null;
    }

    // ---------------------------------------------------------------------------------------------
    // Methods
    // ---------------------------------------------------------------------------------------------

    private readonly record struct MethodKey(IMethodSymbol Method, ImmutableArray<ITypeSymbol> TypeClassArguments);

    private sealed class MethodKeyComparer : IEqualityComparer<MethodKey>
    {
        public bool Equals(MethodKey x, MethodKey y)
        {
            if (!SymbolComparer.Equals(x.Method, y.Method)) return false;
            if (x.TypeClassArguments.Length != y.TypeClassArguments.Length) return false;
            for (int i = 0; i < x.TypeClassArguments.Length; i++)
            {
                if (!SymbolComparer.Equals(x.TypeClassArguments[i], y.TypeClassArguments[i])) return false;
            }
            return true;
        }

        public int GetHashCode(MethodKey key)
        {
            int hash = SymbolComparer.GetHashCode(key.Method);
            foreach (ITypeSymbol argument in key.TypeClassArguments) hash = hash * 31 + SymbolComparer.GetHashCode(argument);
            return hash;
        }
    }

    private sealed record PendingBody(
        IRMethod Method,
        IMethodSymbol? Symbol,
        INamedTypeSymbol ContainingType,
        ImmutableArray<ITypeSymbol> TypeClassArguments,
        List<(IFieldSymbol Field, EqualsValueClauseSyntax Syntax)>? StaticInitializers);

    /// <summary>
    /// Gets the IR method for a concrete method symbol. <paramref name="typeClassArguments"/> holds the
    /// concrete type for each interface-typed parameter, in parameter order.
    /// </summary>
    private IRMethod GetMethod(IMethodSymbol symbol, ImmutableArray<ITypeSymbol> typeClassArguments = default)
    {
        if (typeClassArguments.IsDefault) typeClassArguments = ImmutableArray<ITypeSymbol>.Empty;
        var key = new MethodKey(symbol, typeClassArguments);
        if (_methods.TryGetValue(key, out IRMethod? existing)) return existing;

        // A method of a type, or with type arguments, that only differ in tuple element names is the same method.
        IMethodSymbol plain = StripTupleNames(symbol);
        if (!ReferenceEquals(plain, symbol))
        {
            IRMethod same = GetMethod(plain, typeClassArguments);
            _methods[key] = same;
            return same;
        }

        IRType declaringType = GetType(symbol.ContainingType);
        IRMethodKind kind = symbol.MethodKind switch
        {
            MethodKind.Constructor => IRMethodKind.Constructor,
            MethodKind.StaticConstructor => IRMethodKind.StaticConstructor,
            MethodKind.DelegateInvoke => IRMethodKind.DelegateInvoke,
            _ => IRMethodKind.Ordinary
        };

        var method = new IRMethod(symbol.Name, declaringType, kind, symbol.IsStatic)
        {
            Location = ToSourceLocation(symbol.Locations.FirstOrDefault())
        };
        _methods.Add(key, method);

        Location? savedLocation = _currentLocation;
        if (symbol.Locations.FirstOrDefault() is { IsInSource: true } location) _currentLocation = location;

        method.ReturnType = GetType(symbol.ReturnType);
        if (symbol.ReturnsByRef || symbol.ReturnsByRefReadonly) Unsupported("Returning by reference");

        int typeClassIndex = 0;
        foreach (IParameterSymbol parameter in symbol.Parameters)
        {
            ITypeSymbol parameterType = parameter.Type;
            if (parameterType.TypeKind == TypeKind.Interface && typeClassIndex < typeClassArguments.Length)
            {
                parameterType = typeClassArguments[typeClassIndex++];
            }

            IRRefKind refKind = parameter.RefKind switch
            {
                RefKind.None => IRRefKind.None,
                RefKind.Ref => IRRefKind.Ref,
                RefKind.Out => IRRefKind.Out,
                _ => IRRefKind.In
            };
            var irParameter = new IRParameter(parameter.Name, GetType(parameterType), refKind, parameter.Ordinal);
            LoadAttributes(parameter.OriginalDefinition, irParameter.Attributes);
            method.Parameters.Add(irParameter);
        }

        method.IsAccessor = symbol.MethodKind is MethodKind.PropertyGet or MethodKind.PropertySet;
        if (method.IsAccessor) LoadAttributes(symbol.OriginalDefinition.AssociatedSymbol, method.Attributes);
        LoadAttributes(symbol.OriginalDefinition, method.Attributes);
        for (IMethodSymbol? overridden = symbol.OriginalDefinition.OverriddenMethod; overridden != null; overridden = overridden.OverriddenMethod)
        {
            LoadAttributes(overridden.OriginalDefinition, method.OverriddenAttributes);
        }

        foreach (ITypeSymbol argument in symbol.TypeArguments) method.TypeArguments.Add(GetType(argument));
        foreach (ITypeSymbol argument in typeClassArguments) method.TypeArguments.Add(GetType(argument));

        bool isClassMember = symbol.ContainingType.TypeKind == TypeKind.Class;
        method.IsVirtual = isClassMember && (symbol.IsVirtual || symbol.IsAbstract || symbol.IsOverride);
        method.IsAbstract = symbol.IsAbstract;
        method.IsOverloaded = symbol.ContainingType.GetMembers(symbol.Name).Length > 1;

        if (method.IsVirtual && typeClassArguments.Length > 0)
        {
            Report(TypeClassId, $"Virtual method '{symbol.ToDisplayString()}' cannot take an interface (Type Class) parameter.", _currentLocation);
        }

        if (symbol.Name == "Start" && kind == IRMethodKind.Ordinary && !symbol.IsStatic && IsThreadingType(symbol.ContainingType.OriginalDefinition, "Thread"))
        {
            _program.CanStartThreads = true;
        }
        if (ObservesLocks(symbol)) _program.ObservesLocks = true;

        if (symbol.IsExtern)
        {
            if (declaringType.Namespace == ThreadingNamespace) _program.UsesThreadingRuntime = true;
            method.IsExtern = true;
            method.NativeName = NativeNameFor(
                GetNativeName(symbol.OriginalDefinition) ?? GetNativeName(symbol.OriginalDefinition.AssociatedSymbol ?? symbol.OriginalDefinition), symbol.ContainingType, symbol);
            method.IsNativeFactory = kind == IRMethodKind.Constructor;
            if (method.NativeName == null)
            {
                Report(UnsupportedId, $"Extern method '{symbol.ToDisplayString()}' needs a [CS2X.Native(\"name\")] attribute naming the native function.", _currentLocation);
            }
            else if (method.IsNativeFactory && declaringType.NativeName == null)
            {
                // What an extern constructor makes is a value of the target, and only a native type says what that is.
                Report(UnsupportedId, $"Extern constructor '{symbol.ToDisplayString()}' needs a [CS2X.Native(\"name\")] attribute on its type '{declaringType.Name}' as well: it makes a value of the target, and the type has to name what that is.", _currentLocation);
            }
        }
        else if (kind == IRMethodKind.Ordinary)
        {
            method.AtomicName = GetNameAttribute(symbol.OriginalDefinition, "NativeAtomicAttribute");
        }

        declaringType.Methods.Add(method);
        _currentLocation = savedLocation;

        if (!symbol.IsAbstract && !symbol.IsExtern && kind != IRMethodKind.DelegateInvoke)
        {
            _pendingBodies.Enqueue(new PendingBody(method, symbol, symbol.ContainingType, typeClassArguments, null));
        }
        return method;
    }

    // ---------------------------------------------------------------------------------------------
    // Substitution of type parameters
    // ---------------------------------------------------------------------------------------------

    private static Dictionary<ITypeParameterSymbol, ITypeSymbol> BuildTypeMap(INamedTypeSymbol? containingType, IMethodSymbol? method)
    {
        var map = new Dictionary<ITypeParameterSymbol, ITypeSymbol>(SymbolComparer);
        for (INamedTypeSymbol? type = containingType; type != null; type = type.ContainingType)
        {
            ImmutableArray<ITypeParameterSymbol> parameters = type.OriginalDefinition.TypeParameters;
            for (int i = 0; i < parameters.Length; i++) map[parameters[i]] = type.TypeArguments[i];
        }

        if (method != null)
        {
            ImmutableArray<ITypeParameterSymbol> parameters = method.OriginalDefinition.TypeParameters;
            for (int i = 0; i < parameters.Length; i++) map[parameters[i]] = method.TypeArguments[i];
        }
        return map;
    }

    private static bool ContainsTypeParameter(ITypeSymbol type)
    {
        switch (type)
        {
            case ITypeParameterSymbol:
                return true;
            case IArrayTypeSymbol array:
                return ContainsTypeParameter(array.ElementType);
            case IPointerTypeSymbol pointer:
                return ContainsTypeParameter(pointer.PointedAtType);
            case INamedTypeSymbol named:
                foreach (ITypeSymbol argument in named.TypeArguments)
                {
                    if (ContainsTypeParameter(argument)) return true;
                }
                return named.ContainingType != null && ContainsTypeParameter(named.ContainingType);
            default:
                return false;
        }
    }

    private ITypeSymbol Substitute(ITypeSymbol type, Dictionary<ITypeParameterSymbol, ITypeSymbol> map)
    {
        if (map.Count == 0 || !ContainsTypeParameter(type)) return type;
        switch (type)
        {
            case ITypeParameterSymbol parameter:
                return map.TryGetValue(parameter, out ITypeSymbol? replacement) ? replacement : type;

            case IArrayTypeSymbol array:
                return _main.CreateArrayTypeSymbol(Substitute(array.ElementType, map), array.Rank);

            case IPointerTypeSymbol pointer:
                return _main.CreatePointerTypeSymbol(Substitute(pointer.PointedAtType, map));

            case INamedTypeSymbol named:
                INamedTypeSymbol definition = named.OriginalDefinition;
                if (named.ContainingType != null && ContainsTypeParameter(named.ContainingType))
                {
                    var container = (INamedTypeSymbol)Substitute(named.ContainingType, map);
                    definition = container.GetTypeMembers(named.Name, named.Arity)
                        .First(member => SymbolComparer.Equals(member.OriginalDefinition, named.OriginalDefinition));
                }
                else if (named.ContainingType != null)
                {
                    definition = named.ConstructedFrom;
                }

                if (named.Arity == 0) return definition;
                return definition.Construct(named.TypeArguments.Select(argument => Substitute(argument, map)).ToArray());

            default:
                return type;
        }
    }

    /// <summary>Finds the member of a constructed type that corresponds to a member of its definition.</summary>
    private static TSymbol FindMember<TSymbol>(INamedTypeSymbol constructedType, TSymbol member) where TSymbol : class, ISymbol
    {
        ISymbol definition = member.OriginalDefinition;
        if (SymbolComparer.Equals(constructedType, definition.ContainingType)) return (TSymbol)definition;
        foreach (ISymbol candidate in constructedType.GetMembers(definition.Name))
        {
            if (SymbolComparer.Equals(candidate.OriginalDefinition, definition)) return (TSymbol)candidate;
        }
        throw new InvalidOperationException($"Member '{member.ToDisplayString()}' was not found in '{constructedType.ToDisplayString()}'.");
    }

    private IFieldSymbol Substitute(IFieldSymbol field, Dictionary<ITypeParameterSymbol, ITypeSymbol> map)
    {
        var containingType = (INamedTypeSymbol)StripTupleNames(Substitute(field.ContainingType, map));
        if (containingType.IsTupleType && !field.IsStatic && TupleField(containingType, field) is { } element) return element;
        return FindMember(containingType, field);
    }

    private IPropertySymbol Substitute(IPropertySymbol property, Dictionary<ITypeParameterSymbol, ITypeSymbol> map)
    {
        var containingType = (INamedTypeSymbol)StripTupleNames(Substitute(property.ContainingType, map));
        return FindMember(containingType, property);
    }

    private IMethodSymbol Substitute(IMethodSymbol method, Dictionary<ITypeParameterSymbol, ITypeSymbol> map)
    {
        if (method.ReducedFrom != null)
        {
            IMethodSymbol reduced = method.ReducedFrom;
            if (reduced.IsGenericMethod && method.TypeArguments.Length == reduced.TypeParameters.Length)
            {
                reduced = reduced.Construct(method.TypeArguments.ToArray());
            }
            method = reduced;
        }

        if (method.MethodKind == MethodKind.LocalFunction) return method;

        var containingType = (INamedTypeSymbol)StripTupleNames(Substitute(method.ContainingType, map));
        IMethodSymbol result = FindMember(containingType, method);
        if (method.IsGenericMethod)
        {
            result = result.Construct(method.TypeArguments.Select(argument => StripTupleNames(Substitute(argument, map))).ToArray());
        }
        return result;
    }
}

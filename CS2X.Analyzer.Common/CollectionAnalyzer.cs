using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

#if CS2X_ANALYZER_JS
namespace CS2X.Analyzer.JS;
#elif CS2X_ANALYZER_JAVA
namespace CS2X.Analyzer.Java;
#elif CS2X_ANALYZER_PYTHON
namespace CS2X.Analyzer.Python;
#elif CS2X_ANALYZER_BRIGHTSCRIPT
namespace CS2X.Analyzer.BrightScript;
#elif CS2X_ANALYZER_HLSL
namespace CS2X.Analyzer.HLSL;
#elif CS2X_ANALYZER_GLSL
namespace CS2X.Analyzer.GLSL;
#elif CS2X_ANALYZER_METAL
namespace CS2X.Analyzer.Metal;
#elif CS2X_ANALYZER_C_MICRO
namespace CS2X.Analyzer.C.Micro;
#else
namespace CS2X.Analyzer.C;
#endif

/// <summary>
/// Enforces the CS2X rules of collections.
///
/// Non-generic collections are not supported (CS2X1037). A collection of objects cannot hold a
/// value type, because nothing is boxed, so CS2X has the collections of
/// System.Collections.Generic only. Naming a type of the namespace System.Collections is the
/// error: IEnumerable, IEnumerator and whatever else a core library declares there. The core
/// library itself declares System.Collections.IEnumerable because the C# compiler asks for it
/// before it accepts a foreach statement; it is the project that declares System.Object and is
/// not checked.
///
/// A property with [CS2X.NativeFieldName("path")] is another field under its own name: it has no
/// storage and no accessor, and reading it reads the field the path names. Such a property is an
/// instance property of a class or struct written "{ get; }" and nothing else (CS2X1038). The
/// path is checked by the compiler, which knows the fields of the target.
///
/// A struct that is the key of a Dictionary&lt;TKey, TValue&gt; or the item of a HashSet&lt;T&gt;
/// declares its own equality (CS2X1039): "bool Equals(T other)" and "int GetHashCode()". A value
/// type has no Equals(object) and inherits nothing from object, so there is nothing else two keys
/// could be compared by. Numbers, bool, char, enums, tuples and nullable values of those need
/// nothing. The rule sees a struct that is written as the type argument; one that arrives through
/// a type parameter is reported by the compiler, where the collection compares its keys.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class CollectionAnalyzer : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(Rules.NonGenericCollection, Rules.NativeFieldName, Rules.KeyEquality);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterSymbolAction(CheckNativeFieldName, SymbolKind.Property);
        context.RegisterCompilationStartAction(start =>
        {
            INamedTypeSymbol objectType = start.Compilation.GetSpecialType(SpecialType.System_Object);
            if (SymbolEqualityComparer.Default.Equals(objectType.ContainingAssembly, start.Compilation.Assembly)) return;
            start.RegisterSyntaxNodeAction(CheckTypeName, SyntaxKind.IdentifierName);
            start.RegisterSyntaxNodeAction(CheckKey, SyntaxKind.GenericName);
        });
    }

    private static void CheckKey(SyntaxNodeAnalysisContext context)
    {
        var name = (GenericNameSyntax)context.Node;
        string text = name.Identifier.ValueText;
        if (text != "Dictionary" && text != "HashSet") return;
        ISymbol? symbol = context.SemanticModel.GetSymbolInfo(name, context.CancellationToken).Symbol;
        if (symbol is IMethodSymbol { MethodKind: MethodKind.Constructor } constructor) symbol = constructor.ContainingType;
        if (symbol is not INamedTypeSymbol { ContainingType: null, TypeArguments.Length: 1 or 2 } collection) return;
        if (collection.ContainingNamespace?.ToDisplayString() != "System.Collections.Generic") return;

        ITypeSymbol key = collection.TypeArguments[0];
        while (key is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable) key = nullable.TypeArguments[0];
        // A number, a bool, a char or an enum is compared with "==", and a tuple declares both methods.
        if (key.TypeKind != TypeKind.Struct || key.SpecialType != SpecialType.None || key.IsTupleType) return;

        string? missing = null;
        if (!HasGetHashCode(key)) missing = "int GetHashCode()";
        if (!HasTypedEquals(key)) missing = "bool Equals(" + key.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat) + " other)";
        if (missing == null) return;

        Location location = name.TypeArgumentList.Arguments.Count > 0 ? name.TypeArgumentList.Arguments[0].GetLocation() : name.GetLocation();
        context.ReportDiagnostic(Diagnostic.Create(Rules.KeyEquality, location,
            key.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat),
            collection.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat),
            collection.TypeArguments.Length == 2 ? "key" : "item",
            missing));
    }

    private static bool HasTypedEquals(ITypeSymbol type)
    {
        foreach (ISymbol member in type.GetMembers("Equals"))
        {
            if (member is IMethodSymbol { IsStatic: false, Parameters.Length: 1 } method
                && method.Parameters[0].RefKind == RefKind.None
                && method.ReturnType.SpecialType == SpecialType.System_Boolean
                && SymbolEqualityComparer.Default.Equals(method.Parameters[0].Type, type)) return true;
        }
        return false;
    }

    private static bool HasGetHashCode(ITypeSymbol type)
    {
        foreach (ISymbol member in type.GetMembers("GetHashCode"))
        {
            if (member is IMethodSymbol { IsStatic: false, Parameters.Length: 0 }) return true;
        }
        return false;
    }

    private static bool IsNonGenericCollection(ISymbol? symbol)
    {
        return symbol is INamedTypeSymbol { ContainingType: null, ContainingNamespace: { Name: "Collections", ContainingNamespace: { Name: "System", ContainingNamespace.IsGlobalNamespace: true } } };
    }

    private static void CheckTypeName(SyntaxNodeAnalysisContext context)
    {
        var name = (IdentifierNameSyntax)context.Node;
        ISymbol? symbol = context.SemanticModel.GetSymbolInfo(name, context.CancellationToken).Symbol;
        if (!IsNonGenericCollection(symbol)) return;
        context.ReportDiagnostic(Diagnostic.Create(Rules.NonGenericCollection, name.GetLocation(), symbol!.ToDisplayString()));
    }

    private static void CheckNativeFieldName(SymbolAnalysisContext context)
    {
        var property = (IPropertySymbol)context.Symbol;
        AttributeData? attribute = null;
        foreach (AttributeData candidate in property.GetAttributes())
        {
            if (candidate.AttributeClass is { Name: "NativeFieldNameAttribute", ContainingNamespace.Name: "CS2X" }) attribute = candidate;
        }
        if (attribute == null) return;

        string? wrong = Wrong(property, attribute, context.CancellationToken);
        if (wrong == null) return;
        Location location = property.Locations.Length > 0 ? property.Locations[0] : Location.None;
        context.ReportDiagnostic(Diagnostic.Create(Rules.NativeFieldName, location, property.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat), wrong));
    }

    private static string? Wrong(IPropertySymbol property, AttributeData attribute, System.Threading.CancellationToken cancellation)
    {
        if (property.ContainingType?.TypeKind == TypeKind.Interface) return "it is the property of an interface";
        if (property.IsStatic) return "it is static, and the path starts at an instance";
        if (property.IsIndexer) return "it is an indexer";
        if (property.IsAbstract || property.IsVirtual || property.IsOverride) return "it is abstract, virtual or an override";
        if (property.SetMethod != null) return "it can be set, and it has no storage of its own";
        if (property.ExplicitInterfaceImplementations.Length > 0) return "it is an explicit implementation of an interface property";
        if (attribute.ConstructorArguments.Length != 1 || attribute.ConstructorArguments[0].Value is not string path || path.Trim().Length == 0) return "it names no field";

        foreach (SyntaxReference reference in property.DeclaringSyntaxReferences)
        {
            if (reference.GetSyntax(cancellation) is not PropertyDeclarationSyntax declaration) continue;
            if (declaration.ExpressionBody != null) return "it has a body";
            if (declaration.Initializer != null) return "it has an initializer, and it has no storage of its own";
            if (declaration.AccessorList == null) continue;
            foreach (AccessorDeclarationSyntax accessor in declaration.AccessorList.Accessors)
            {
                if (accessor.Body != null || accessor.ExpressionBody != null) return "it has a body";
            }
        }
        return null;
    }
}

using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CS2X.Analyzer.Metal;

/// <summary>
/// Rejects an extern member that has neither a [CS2X.Msl] nor a [CS2X.Native] attribute (CS2X1040). An extern member is
/// what its attribute names in the Metal Shading Language: a function, a type or an operator.
/// The core library declares most of them, and a project can declare its own: CS2X writes what
/// the attribute says and does not check that the language has it. Without the attribute there is
/// nothing to write.
///
/// Rejects an extern constructor of a type that has neither of the two as well
/// (CS2X1041): what such a constructor makes is a value of the target, and only the type can
/// say what that is.
///
/// The core library is not checked: it is the project that declares System.Object.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NativeCodeAnalyzer : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = ImmutableArray.Create(Rules.NativeCode, Rules.NativeConstructor);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start =>
        {
            INamedTypeSymbol objectType = start.Compilation.GetSpecialType(SpecialType.System_Object);
            if (SymbolEqualityComparer.Default.Equals(objectType.ContainingAssembly, start.Compilation.Assembly)) return;
            start.RegisterSymbolAction(Check, SymbolKind.Method);
        });
    }

    private static void Check(SymbolAnalysisContext context)
    {
        var method = (IMethodSymbol)context.Symbol;
        if (!method.IsExtern || method.Locations.Length == 0) return;
        string name = method.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat);
        if (!HasNativeName(method) && (method.AssociatedSymbol == null || !HasNativeName(method.AssociatedSymbol)))
        {
            context.ReportDiagnostic(Diagnostic.Create(Rules.NativeCode, method.Locations[0], name));
        }
        else if (method.MethodKind == MethodKind.Constructor && !HasNativeName(method.ContainingType))
        {
            // What an extern constructor makes is a value of the target, and only a native type says what that is.
            context.ReportDiagnostic(Diagnostic.Create(Rules.NativeConstructor, method.Locations[0], name, method.ContainingType.Name));
        }
    }

    /// <summary>
    /// [CS2X.Msl("...")] or [CS2X.Native("...")] on the member, or on the property of an accessor:
    /// what it is in the Metal Shading Language, or in every shader language.
    /// </summary>
    private static bool HasNativeName(ISymbol symbol)
    {
        foreach (AttributeData attribute in symbol.GetAttributes())
        {
            if (attribute.AttributeClass is { Name: "MslAttribute" or "NativeAttribute", ContainingNamespace: { Name: "CS2X", ContainingNamespace.IsGlobalNamespace: true } }) return true;
        }
        return false;
    }
}

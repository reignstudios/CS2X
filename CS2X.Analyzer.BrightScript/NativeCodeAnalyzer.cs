using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CS2X.Analyzer.BrightScript;

/// <summary>
/// Rejects extern members outside the core library (CS2X1040). An extern member is bound to
/// native code with [CS2X.Native]. For the BrightScript target that code is the BrightScript runtime of
/// CS2X.CoreLib.BrightScript and nothing else: a project cannot bring BrightScript code of its own yet, so
/// an extern member of a project has nothing to be bound to.
///
/// The core library is the project that declares System.Object.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NativeCodeAnalyzer : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = ImmutableArray.Create(Rules.NativeCode);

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
        context.ReportDiagnostic(Diagnostic.Create(Rules.NativeCode, method.Locations[0], method.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)));
    }
}

using System.Collections.Immutable;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CS2X.Analyzer.Metal;

/// <summary>The analyzers that limit C# to the subset supported by the CS2X Metal target.</summary>
public static class MetalAnalyzers
{
    public static ImmutableArray<DiagnosticAnalyzer> Create()
    {
        return ImmutableArray.Create<DiagnosticAnalyzer>(new UnsupportedSyntaxAnalyzer(), new TypeClassAnalyzer(), new BoxingAnalyzer(), new CollectionAnalyzer(), new NativeCodeAnalyzer(), new ShaderAnalyzer());
    }
}

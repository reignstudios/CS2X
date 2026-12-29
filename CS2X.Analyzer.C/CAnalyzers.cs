using System.Collections.Immutable;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CS2X.Analyzer.C;

/// <summary>The analyzers that limit C# to the subset supported by the CS2X C target.</summary>
public static class CAnalyzers
{
    public static ImmutableArray<DiagnosticAnalyzer> Create()
    {
        return ImmutableArray.Create<DiagnosticAnalyzer>(new UnsupportedSyntaxAnalyzer(), new TypeClassAnalyzer(), new BoxingAnalyzer(), new CollectionAnalyzer(), new ExportAnalyzer());
    }
}

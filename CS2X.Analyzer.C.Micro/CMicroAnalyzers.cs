using System.Collections.Immutable;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CS2X.Analyzer.C.Micro;

/// <summary>The analyzers that limit C# to the subset of the Micro runtime of the CS2X C target.</summary>
public static class CMicroAnalyzers
{
    public static ImmutableArray<DiagnosticAnalyzer> Create()
    {
        return ImmutableArray.Create<DiagnosticAnalyzer>(new UnsupportedSyntaxAnalyzer(), new TypeClassAnalyzer(), new BoxingAnalyzer(), new CollectionAnalyzer(), new ExportAnalyzer(), new MicroAnalyzer());
    }
}

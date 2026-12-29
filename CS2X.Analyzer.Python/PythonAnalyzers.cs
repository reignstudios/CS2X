using System.Collections.Immutable;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CS2X.Analyzer.Python;

/// <summary>The analyzers that limit C# to the subset supported by the CS2X Python target.</summary>
public static class PythonAnalyzers
{
    public static ImmutableArray<DiagnosticAnalyzer> Create()
    {
        return ImmutableArray.Create<DiagnosticAnalyzer>(new UnsupportedSyntaxAnalyzer(), new TypeClassAnalyzer(), new BoxingAnalyzer(), new CollectionAnalyzer(), new ExportAnalyzer(), new NativeCodeAnalyzer());
    }
}

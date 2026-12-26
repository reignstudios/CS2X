using System.Collections.Immutable;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CS2X.Analyzer.GLSL;

/// <summary>The analyzers that limit C# to the subset supported by the CS2X GLSL target.</summary>
public static class GlslAnalyzers
{
    public static ImmutableArray<DiagnosticAnalyzer> Create()
    {
        return ImmutableArray.Create<DiagnosticAnalyzer>(new UnsupportedSyntaxAnalyzer(), new TypeClassAnalyzer(), new BoxingAnalyzer(), new CollectionAnalyzer(), new NativeCodeAnalyzer(), new ShaderAnalyzer());
    }
}

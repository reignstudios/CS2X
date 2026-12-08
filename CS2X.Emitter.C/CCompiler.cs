using CS2X.Analyzer.C;
using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Core.Targets;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CS2X.Emitter.C;

public sealed class CCompileResult
{
    public CCompileResult(IReadOnlyList<CompilerDiagnostic> diagnostics, CEmitResult? emit)
    {
        Diagnostics = diagnostics;
        Emit = emit;
    }

    public IReadOnlyList<CompilerDiagnostic> Diagnostics { get; }

    /// <summary>The emitted files, or null when the program has errors.</summary>
    public CEmitResult? Emit { get; }

    public bool Success => Emit != null && !Diagnostics.Any(diagnostic => diagnostic.IsError);
}

/// <summary>The whole C89 pipeline for one project: front end, then the C emitter.</summary>
public static class CCompiler
{
    public const string EmitErrorId = "CS2X3001";

    /// <summary>The target is not one the C emitter supports.</summary>
    public const string TargetErrorId = "CS2X3002";

    /// <summary>
    /// The analyzers that restrict C# to what the C target supports (CS2X.Analyzer.C). They run on every
    /// project of the program, CoreLib included, before anything is lowered. A host may replace them.
    /// </summary>
    public static Func<IEnumerable<DiagnosticAnalyzer>>? Analyzers { get; set; } = () => CAnalyzers.Create();

    public static CCompileResult Compile(string projectPath, string outputDirectory, CEmitterOptions? options = null)
    {
        if (UnsupportedTarget(options) is CCompileResult unsupported) return unsupported;
        FrontEndResult front = FrontEnd.Load(projectPath, Analyzers?.Invoke(), CEmitter.BuildSymbols(options));
        return Emit(front, outputDirectory, options);
    }

    public static CCompileResult Compile(ProjectInfo project, string outputDirectory, CEmitterOptions? options = null)
    {
        if (UnsupportedTarget(options) is CCompileResult unsupported) return unsupported;
        FrontEndResult front = FrontEnd.Load(project, Analyzers?.Invoke(), CEmitter.BuildSymbols(options));
        return Emit(front, outputDirectory, options);
    }

    /// <summary>A target of a kind the C emitter has nothing for is refused before any work is done.</summary>
    private static CCompileResult? UnsupportedTarget(CEmitterOptions? options)
    {
        Target? target = options?.Target;
        if (target == null || CTargetSettings.Supports(target)) return null;
        string message = $"Target '{target.Name}' is a {target.KindName}. The C emitter supports {CTargetSettings.Emitter.SupportedTargets} only.";
        return new CCompileResult(new[] { CompilerDiagnostic.Error(TargetErrorId, message) }, null);
    }

    private static CCompileResult Emit(FrontEndResult front, string outputDirectory, CEmitterOptions? options)
    {
        var diagnostics = new List<CompilerDiagnostic>(front.Diagnostics);
        if (!front.Success || front.Program == null || front.Project == null) return new CCompileResult(diagnostics, null);

        try
        {
            CEmitResult emit = CEmitter.Emit(front.Program, front.Project, outputDirectory, options);
            return new CCompileResult(diagnostics, emit);
        }
        catch (CEmitException exception)
        {
            diagnostics.Add(CompilerDiagnostic.Error(EmitErrorId, exception.Message));
            return new CCompileResult(diagnostics, null);
        }
    }
}

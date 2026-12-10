using CS2X.Analyzer.C;
using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Core.Platforms;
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
    /// <summary>
    /// The target of this pipeline, as "cs2x --target" names it: C. It is for native platforms
    /// (an operating system on a CPU) and for hosted platforms (WebAssembly, asm.js, Native
    /// Client: whatever a C compiler exists for), and for nothing else.
    /// </summary>
    public static Target Target { get; } = new(
        "c",
        "C source (C89 as the baseline) and, with a C compiler, a program built from it",
        "native platforms (an operating system on a CPU) and hosted platforms (WebAssembly, asm.js, Native Client)",
        CPlatformSettings.Supports);

    public const string EmitErrorId = "CS2X3001";

    /// <summary>The platform is not one the C target supports.</summary>
    public const string PlatformErrorId = "CS2X3002";

    /// <summary>
    /// The analyzers that restrict C# to what the C target supports (CS2X.Analyzer.C). They run on every
    /// project of the program, CoreLib included, before anything is lowered. A host may replace them.
    /// </summary>
    public static Func<IEnumerable<DiagnosticAnalyzer>>? Analyzers { get; set; } = () => CAnalyzers.Create();

    public static CCompileResult Compile(string projectPath, string outputDirectory, CEmitterOptions? options = null)
    {
        if (UnsupportedPlatform(options) is CCompileResult unsupported) return unsupported;
        FrontEndResult front = FrontEnd.Load(projectPath, Analyzers?.Invoke(), CEmitter.BuildSymbols(options));
        return Emit(front, outputDirectory, options);
    }

    public static CCompileResult Compile(ProjectInfo project, string outputDirectory, CEmitterOptions? options = null)
    {
        if (UnsupportedPlatform(options) is CCompileResult unsupported) return unsupported;
        FrontEndResult front = FrontEnd.Load(project, Analyzers?.Invoke(), CEmitter.BuildSymbols(options));
        return Emit(front, outputDirectory, options);
    }

    /// <summary>A platform of a kind the C target has nothing for is refused before any work is done.</summary>
    private static CCompileResult? UnsupportedPlatform(CEmitterOptions? options)
    {
        Platform? platform = options?.Platform;
        string? refusal = platform == null ? null : Target.CannotBuildFor(platform);
        return refusal == null ? null : new CCompileResult(new[] { CompilerDiagnostic.Error(PlatformErrorId, refusal) }, null);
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

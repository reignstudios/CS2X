using CS2X.Analyzer.HLSL;
using CS2X.Core;
using CS2X.Core.Platforms;
using CS2X.Core.Projects;
using CS2X.Core.Targets;
using CS2X.IntermediateSyntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CS2X.Emitter.HLSL;

public sealed class HlslCompileResult
{
    public HlslCompileResult(IReadOnlyList<CompilerDiagnostic> diagnostics, HlslEmitResult? emit)
    {
        Diagnostics = diagnostics;
        Emit = emit;
    }

    public IReadOnlyList<CompilerDiagnostic> Diagnostics { get; }

    /// <summary>The shaders that were written, or null when the project has errors.</summary>
    public HlslEmitResult? Emit { get; }

    public bool Success => Emit != null && !Diagnostics.Any(diagnostic => diagnostic.IsError);
}

/// <summary>The whole HLSL pipeline for one project: front end, then the HLSL emitter.</summary>
public static class HlslCompiler
{
    /// <summary>The name of the HLSL platform a project gets when it names none.</summary>
    public const string DefaultPlatformName = "hlsl-5.0";

    /// <summary>
    /// The platform of "cs2x --target hlsl" without "--platform": HLSL 5.0, the shader model of
    /// Direct3D 11. It is not the machine CS2X runs on: graphics hardware runs a shader.
    /// </summary>
    public static HlslPlatform DefaultPlatform { get; } = (HlslPlatform)PlatformCatalog.Find(DefaultPlatformName)!;

    /// <summary>
    /// The target of this pipeline, as "cs2x --target" names it: HLSL. It is for HLSL platforms
    /// (a version of HLSL, which is a shader model) and for nothing else.
    /// </summary>
    public static Target Target { get; } = new(
        "hlsl",
        "HLSL source: the shaders of a project, each as one file with its vertex and its pixel function, which fxc or dxc compiles into one binary file with the metadata of the shader and the compiled program of each stage",
        "HLSL platforms (a version of HLSL: hlsl-1.1, hlsl-1.2, hlsl-1.3, hlsl-1.4, hlsl-2.0, hlsl-3.0, hlsl-4.0, hlsl-4.1, hlsl-5.0, hlsl-5.1, hlsl-6.0)",
        platform => platform is HlslPlatform,
        DefaultPlatform) { CoreLibrary = "CS2X.CoreLib.HLSL", StartsAtMain = false };

    public const string EmitErrorId = "CS2X8001";

    /// <summary>The platform is not one the HLSL target supports.</summary>
    public const string PlatformErrorId = "CS2X8002";

    /// <summary>A stage could not be compiled: the compiler was not found, or it refused the HLSL.</summary>
    public const string BuildErrorId = "CS2X8003";

    /// <summary>
    /// The conditional compilation symbol every project of an HLSL build has, the core library
    /// included. CS2X.CoreLib.HLSL is its extern declarations with it; without it, built by
    /// .NET, the same types have C# bodies, so that a shader can be run and debugged on the CPU.
    /// </summary>
    public const string TargetSymbol = "CS2X_HLSL";

    /// <summary>
    /// What a program of this target is loaded from, since it has no Main: the classes that
    /// derive from CS2X.Shader and are marked [ShaderEmit], each with its [Vertex] and [Pixel] methods.
    /// </summary>
    public static IRRoots Roots { get; } = new("CS2X.Shader", new[] { "CS2X.VertexAttribute", "CS2X.PixelAttribute" }, "CS2X.ShaderEmitAttribute");

    /// <summary>
    /// The analyzers that restrict C# to what the HLSL target supports (CS2X.Analyzer.HLSL). They run
    /// on every project of the program, CoreLib included, before anything is lowered. A host may replace them.
    /// </summary>
    public static Func<IEnumerable<DiagnosticAnalyzer>>? Analyzers { get; set; } = () => HlslAnalyzers.Create();

    /// <summary>What every project file of an HLSL build sees: the name of the target, so that a project references CS2X.CoreLib.HLSL.</summary>
    public static IReadOnlyDictionary<string, string> BuildProperties { get; } = new Dictionary<string, string> { [ProjectLoader.TargetProperty] = Target.Name };

    public static HlslCompileResult Compile(string projectPath, string outputDirectory, HlslEmitterOptions? options = null, IReadOnlyDictionary<string, string>? solution = null)
    {
        if (UnsupportedPlatform(options) is HlslCompileResult unsupported) return unsupported;
        FrontEndResult front = FrontEnd.Load(projectPath, Analyzers?.Invoke(), HlslEmitter.BuildSymbols(options), ProjectLoader.WithProperties(BuildProperties, solution), Roots);
        return Emit(front, outputDirectory, options);
    }

    /// <summary>A platform of a kind the HLSL target has nothing for is refused before any work is done.</summary>
    private static HlslCompileResult? UnsupportedPlatform(HlslEmitterOptions? options)
    {
        Platform? platform = options?.Platform;
        string? refusal = platform == null ? null : Target.CannotBuildFor(platform);
        if (refusal == null && options != null)
        {
            refusal = HlslToolchain.CannotCompile(new HlslVersion(platform as HlslPlatform ?? DefaultPlatform), options.Compiler);
        }
        return refusal == null ? null : new HlslCompileResult(new[] { CompilerDiagnostic.Error(PlatformErrorId, refusal) }, null);
    }

    private static HlslCompileResult Emit(FrontEndResult front, string outputDirectory, HlslEmitterOptions? options)
    {
        var diagnostics = new List<CompilerDiagnostic>(front.Diagnostics);
        if (!front.Success || front.Program == null || front.Project == null) return new HlslCompileResult(diagnostics, null);

        try
        {
            HlslEmitResult emit = HlslEmitter.Emit(front.Program, front.Project, outputDirectory, options);
            return new HlslCompileResult(diagnostics, emit);
        }
        catch (HlslEmitException exception)
        {
            diagnostics.Add(CompilerDiagnostic.Error(EmitErrorId, exception.Message));
            return new HlslCompileResult(diagnostics, null);
        }
    }
}

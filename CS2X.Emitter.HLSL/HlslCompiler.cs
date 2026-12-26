using CS2X.Analyzer.HLSL;
using CS2X.Core;
using CS2X.Core.Platforms;
using CS2X.Core.Projects;
using CS2X.Core.Targets;
using CS2X.IntermediateSyntax;
using CS2X.Shaders;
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
    /// <summary>The name of the standard a project gets when it names none: HLSL 5.0.</summary>
    public const string DefaultStandardName = "hlsl-5.0";

    /// <summary>The standard of "cs2x --arch hlsl", which is "hlsl-5.0", and of a command line without "--arch": HLSL 5.0, the shader model of Direct3D 11.</summary>
    public static HlslStandard DefaultStandard { get; } = (HlslStandard)LanguageStandards.Find(DefaultStandardName)!;

    /// <summary>The name of the standard a project gets with dxc when it names none: HLSL 6.0, the one version dxc compiles.</summary>
    public const string DefaultStandardNameOfDxc = "hlsl-6.0";

    /// <summary>
    /// The standard of a build that names none, which follows its compiler: HLSL 6.0 with dxc,
    /// which compiles no other, and HLSL 5.0 with fxc and with no compiler named.
    /// </summary>
    public static HlslStandard DefaultStandardOf(HlslCompilerChoice compiler)
    {
        return compiler == HlslCompilerChoice.Dxc ? (HlslStandard)LanguageStandards.Find(DefaultStandardNameOfDxc)! : DefaultStandard;
    }

    /// <summary>The standard of a build with these options: the one they name, or the one of their compiler.</summary>
    public static HlslStandard StandardOf(HlslEmitterOptions? options)
    {
        return options?.Standard ?? DefaultStandardOf(options?.Compiler ?? HlslCompilerChoice.Auto);
    }

    /// <summary>
    /// The graphics APIs of "cs2x --target", a table: Direct3D is the default, and Vulkan is
    /// what dxc compiles a shader of HLSL 6.0 for as SPIR-V (<see cref="HlslToolchain.CannotCompile"/>
    /// says which version and which compiler). OpenGL is known by name and refused: its shaders
    /// are GLSL, which is the target of the compilers "driver" and "glslc".
    /// </summary>
    public static IReadOnlyList<GraphicsApi> GraphicsApis { get; } = new[]
    {
        new GraphicsApi("d3d", "Direct3D", Supported: true),
        new GraphicsApi("vulkan", "Vulkan", Supported: true),
        new GraphicsApi("opengl", "OpenGL", Supported: false)
    };

    /// <summary>The graphics API of the command line as the emitter and the file of a shader name it. Null is the one of a command line without "--target".</summary>
    public static ShaderApi ApiOf(GraphicsApi? api)
    {
        return (api ?? DefaultGraphicsApi).Name switch
        {
            "vulkan" => ShaderApi.Vulkan,
            "opengl" => ShaderApi.OpenGL,
            _ => ShaderApi.Direct3D
        };
    }

    /// <summary>The graphics API of a command line without "--target": Direct3D.</summary>
    public static GraphicsApi DefaultGraphicsApi { get; } = GraphicsApis[0];

    /// <summary>What "cs2x --arch" is for this target: a shader is made for graphics hardware that runs HLSL, not for a processor. With a version behind it (hlsl-3.0) the version of HLSL, since one compiler takes several.</summary>
    public const string ArchitectureName = "hlsl";

    /// <summary>
    /// The target of this pipeline: HLSL. Its platforms are the
    /// systems, as for C, and no other; without "--platform" the shaders are for
    /// the machine that builds. Its architecture is "hlsl" on every platform ("cs2x --arch
    /// hlsl"): no processor runs a shader. The version of HLSL, which is the shader model, is
    /// part of that name ("cs2x --arch hlsl-3.0"), never a platform: it is not in the name of
    /// the compiler, because fxc and dxc each compile several versions.
    /// </summary>
    public static Target Target { get; } = new(
        "hlsl",
        "HLSL source: the shaders of a project, each as one file with its vertex and its pixel function, which fxc or dxc compiles into one binary file with the metadata of the shader and the compiled program of each stage",
        Target.Systems,
        Target.IsSystem)
    {
        CoreLibrary = "CS2X.CoreLib.HLSL",
        StartsAtMain = false,
        Standards = LanguageStandards.All.OfType<HlslStandard>().ToArray(),
        DefaultStandard = DefaultStandard,
        StandardIn = StandardPlace.Architecture,
        Architecture = ArchitectureName,
        ArchitectureWords = "a shader is made for graphics hardware that runs HLSL, not for a processor",
        Compilers = new[] { "fxc", "dxc" },
        CompilerDefaultStandards = new Dictionary<string, LanguageStandard>(StringComparer.OrdinalIgnoreCase) { ["dxc"] = LanguageStandards.Find(DefaultStandardNameOfDxc)! },
        GraphicsApis = GraphicsApis,
        CompilerWords = "a shader is compiled by a compiler of HLSL: fxc up to HLSL 5.1, dxc for HLSL 6.0"
    };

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
            refusal = HlslToolchain.CannotCompile(new HlslVersion(StandardOf(options)), options.Compiler, options.Api);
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

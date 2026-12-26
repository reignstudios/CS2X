using CS2X.Analyzer.GLSL;
using CS2X.Core;
using CS2X.Core.Platforms;
using CS2X.Core.Projects;
using CS2X.Core.Targets;
using CS2X.IntermediateSyntax;
using CS2X.Shaders;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CS2X.Emitter.GLSL;

public sealed class GlslCompileResult
{
    public GlslCompileResult(IReadOnlyList<CompilerDiagnostic> diagnostics, GlslEmitResult? emit)
    {
        Diagnostics = diagnostics;
        Emit = emit;
    }

    public IReadOnlyList<CompilerDiagnostic> Diagnostics { get; }

    /// <summary>The shaders that were written, or null when the project has errors.</summary>
    public GlslEmitResult? Emit { get; }

    public bool Success => Emit != null && !Diagnostics.Any(diagnostic => diagnostic.IsError);
}

/// <summary>The whole GLSL pipeline for one project: front end, then the GLSL emitter.</summary>
public static class GlslCompiler
{
    /// <summary>The name of the language as a project file sees it (<see cref="ProjectLoader.TargetProperty"/>): "glsl", for GLSL and for GLSL ES.</summary>
    public const string TargetName = "glsl";

    /// <summary>The core library of a GLSL build.</summary>
    public const string CoreLibrary = "CS2X.CoreLib.GLSL";

    /// <summary>The name of the standard of "cs2x --arch glsl" and of a build for OpenGL without "--arch": GLSL 3.30.</summary>
    public const string DefaultStandardName = "glsl-3.30";

    /// <summary>GLSL 3.30, the language of OpenGL 3.3: what a shader for OpenGL is written in that names no version. One for Vulkan is written in GLSL 4.50 (<see cref="GlslVersion.DefaultForVulkan"/>).</summary>
    public static GlslStandard DefaultStandard { get; } = (GlslStandard)LanguageStandards.Find(DefaultStandardName)!;

    /// <summary>What "cs2x --arch" is for this target: a shader is made for graphics hardware that runs GLSL, not for a processor. With a version behind it the version of GLSL (glsl-3.30) or of GLSL ES (glsl-es-3.00).</summary>
    public const string ArchitectureName = "glsl";

    /// <summary>The compiler of a build for OpenGL ("cs2x --compiler driver"): the OpenGL driver of the machine a program runs on, which compiles the GLSL when the program loads the shader. Nothing compiles in the build.</summary>
    public const string DriverCompiler = "driver";

    /// <summary>The compiler of a build for Vulkan ("cs2x --compiler glslc"): glslc of the Vulkan SDK, which compiles each stage to a SPIR-V module.</summary>
    public const string GlslcCompiler = "glslc";

    /// <summary>
    /// The graphics APIs of "cs2x --target", a table: OpenGL, whose driver is the compiler, and
    /// Vulkan, for which glslc compiles. Direct3D is known by name and refused: its shaders are
    /// HLSL, the target of the compilers fxc and dxc. Each compiler is of one API
    /// (<see cref="Target.CompilerGraphicsApis"/>).
    /// </summary>
    public static IReadOnlyList<GraphicsApi> GraphicsApis { get; } = new[]
    {
        new GraphicsApi("opengl", "OpenGL", Supported: true),
        new GraphicsApi("vulkan", "Vulkan", Supported: true),
        new GraphicsApi("d3d", "Direct3D", Supported: false)
    };

    /// <summary>
    /// The target of this pipeline: GLSL, and GLSL ES. Its platforms are the systems, as for C,
    /// and "hosted" for any system; without "--platform" the shaders are for the machine that
    /// builds. Its architecture is "glsl" on every platform, or one version of GLSL or of GLSL
    /// ES ("cs2x --arch glsl-3.30", "glsl-es-3.00"): the version is not in the name of the
    /// compiler, because each compiler takes several.
    /// </summary>
    public static Target Target { get; } = new(
        TargetName,
        "GLSL source: the shaders of a project, each as one file for its vertex and one for its pixel function, built into one binary file with the metadata of the shader and, for each stage, its GLSL for OpenGL, which the driver compiles, or the SPIR-V glslc compiled it to for Vulkan",
        Target.SystemsAndHosted,
        Target.IsSystemOrHosted)
    {
        CoreLibrary = CoreLibrary,
        StartsAtMain = false,
        Standards = LanguageStandards.All.OfType<GlslStandard>().ToArray(),
        DefaultStandard = DefaultStandard,
        StandardIn = StandardPlace.Architecture,
        Architecture = ArchitectureName,
        ArchitectureWords = "a shader is made for graphics hardware that runs GLSL, not for a processor",
        ArchitectureHint = NotAVersion,
        Compilers = new[] { DriverCompiler, GlslcCompiler },
        GraphicsApis = GraphicsApis,
        CompilerGraphicsApis = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { [DriverCompiler] = "opengl", [GlslcCompiler] = "vulkan" },
        CompilerDefaultStandards = new Dictionary<string, LanguageStandard>(StringComparer.OrdinalIgnoreCase) { [GlslcCompiler] = LanguageStandards.Find(GlslVersion.DefaultForVulkan.Name)! },
        CompilerWords = "a shader of GLSL is compiled by the OpenGL driver when a program loads it (driver), or by glslc for Vulkan"
    };

    /// <summary>
    /// What a word of "--arch" that begins with "glsl-" and is no version was meant to be, or
    /// null. GLSL and GLSL ES count their versions apart, so "glsl-3.00" is no version, and
    /// what is meant is GLSL ES 3.00: "glsl-es-3.00". The same the other way round.
    /// </summary>
    public static string? NotAVersion(string word)
    {
        const string desktop = "glsl-";
        const string es = "glsl-es-";
        if (word.StartsWith(es, StringComparison.OrdinalIgnoreCase))
        {
            string number = word.Substring(es.Length);
            return GlslVersion.Find(desktop + number) is GlslVersion other
                ? $"{number} is a version of GLSL and none of GLSL ES, whose versions are counted apart: GLSL {number}, the language of {other.Api}, is --arch {other.Name}."
                : null;
        }
        if (word.StartsWith(desktop, StringComparison.OrdinalIgnoreCase))
        {
            string number = word.Substring(desktop.Length);
            return GlslVersion.Find(es + number) is GlslVersion other
                ? $"{number} is a version of GLSL ES and none of GLSL, whose versions are counted apart: GLSL ES {number}, the language of {other.Api}, is --arch {other.Name}."
                : null;
        }
        return null;
    }

    /// <summary>The version of a command line as the emitter has it. Null stays null: the default of the graphics API.</summary>
    public static GlslVersion? VersionOf(GlslStandard? standard) => standard == null ? null : GlslVersion.Find(standard.Name);

    /// <summary>
    /// The graphics API of a command line as the emitter has it: the one "--target" named, or
    /// the one of the compiler (BuildSelection.ResolveGraphicsApi has refused a command line
    /// whose compiler and API do not fit: the driver compiles for OpenGL alone, glslc for Vulkan alone).
    /// </summary>
    public static ShaderApi ApiOf(GraphicsApi? api, string? compiler = null)
    {
        return (api ?? Target.DefaultGraphicsApiOf(compiler))?.Name switch
        {
            "vulkan" => ShaderApi.Vulkan,
            "d3d" => ShaderApi.Direct3D,
            _ => ShaderApi.OpenGL
        };
    }

    public const string EmitErrorId = "CS2X9001";

    /// <summary>The version of GLSL is not one for the graphics API.</summary>
    public const string PlatformErrorId = "CS2X9002";

    /// <summary>A stage could not be compiled or was refused: the compiler was not found, or it refused the GLSL.</summary>
    public const string BuildErrorId = "CS2X9003";

    /// <summary>
    /// The conditional compilation symbol every project of a GLSL build has, the core library
    /// included. CS2X.CoreLib.GLSL is its extern declarations with it; without it, built by
    /// .NET, the same types have C# bodies, so that a shader can be run and debugged on the CPU.
    /// </summary>
    public const string TargetSymbol = "CS2X_GLSL";

    /// <summary>
    /// What a program of this target is loaded from, since it has no Main: the classes that
    /// derive from CS2X.Shader and are marked [ShaderEmit], each with its [Vertex] and [Pixel] methods.
    /// </summary>
    public static IRRoots Roots { get; } = new("CS2X.Shader", new[] { "CS2X.VertexAttribute", "CS2X.PixelAttribute" }, "CS2X.ShaderEmitAttribute");

    /// <summary>
    /// The analyzers that restrict C# to what the GLSL target supports (CS2X.Analyzer.GLSL). They run
    /// on every project of the program, CoreLib included, before anything is lowered. A host may replace them.
    /// </summary>
    public static Func<IEnumerable<DiagnosticAnalyzer>>? Analyzers { get; set; } = () => GlslAnalyzers.Create();

    /// <summary>What every project file of a GLSL build sees: the name of the language, so that a project references CS2X.CoreLib.GLSL.</summary>
    public static IReadOnlyDictionary<string, string> BuildProperties { get; } = new Dictionary<string, string> { [ProjectLoader.TargetProperty] = Target.Name };

    public static GlslCompileResult Compile(string projectPath, string outputDirectory, GlslEmitterOptions? options = null, IReadOnlyDictionary<string, string>? solution = null)
    {
        options ??= new GlslEmitterOptions();

        // A platform of a kind the target has nothing for, and a version that is not for the graphics API, are refused before any work is done.
        if ((options.Platform == null ? null : Target.CannotBuildFor(options.Platform)) is string unsupported)
        {
            return new GlslCompileResult(new[] { CompilerDiagnostic.Error(PlatformErrorId, unsupported) }, null);
        }
        if (GlslEmitter.CannotWrite(options.VersionOrDefault, options.Api) is string refusal)
        {
            return new GlslCompileResult(new[] { CompilerDiagnostic.Error(PlatformErrorId, refusal) }, null);
        }
        FrontEndResult front = FrontEnd.Load(projectPath, Analyzers?.Invoke(), GlslEmitter.BuildSymbols(options), ProjectLoader.WithProperties(BuildProperties, solution), Roots);
        return Emit(front, outputDirectory, options);
    }

    private static GlslCompileResult Emit(FrontEndResult front, string outputDirectory, GlslEmitterOptions options)
    {
        var diagnostics = new List<CompilerDiagnostic>(front.Diagnostics);
        if (!front.Success || front.Program == null || front.Project == null) return new GlslCompileResult(diagnostics, null);

        try
        {
            GlslEmitResult emit = GlslEmitter.Emit(front.Program, front.Project, outputDirectory, options);
            return new GlslCompileResult(diagnostics, emit);
        }
        catch (GlslEmitException exception)
        {
            diagnostics.Add(CompilerDiagnostic.Error(EmitErrorId, exception.Message));
            return new GlslCompileResult(diagnostics, null);
        }
    }
}

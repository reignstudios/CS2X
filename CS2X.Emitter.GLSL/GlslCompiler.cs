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
    /// The graphics APIs of "cs2x --target", a table: each version of OpenGL and of OpenGL ES,
    /// whose driver is the compiler, with the versions of GLSL its specification makes a
    /// driver compile, and each version of Vulkan, for which glslc compiles. Each compiler is
    /// of its APIs alone (<see cref="Target.CompilerGraphicsApis"/>). The rows of one API are in
    /// the order of its versions: a command line without "--target" has the oldest API of its
    /// compiler that takes its version of GLSL, which is the OpenGL the version came with.
    ///
    /// What a version of OpenGL takes is what its specification guarantees, and nothing a
    /// driver compiles beyond that: OpenGL 2.0 GLSL 1.10, OpenGL 2.1 also 1.20, OpenGL 3.0 also
    /// 1.30; OpenGL 3.1, which has none of what 3.0 deprecated, 1.30 and 1.40; OpenGL 3.2 and
    /// later, in the core profile, every version from 1.40 up to its own. OpenGL ES takes every
    /// version of GLSL ES up to its own. Vulkan takes the versions with the words for a
    /// binding (<see cref="GlslVersion.IsForVulkan"/>), whatever its own version is.
    ///
    /// A command line that names an API and no version of GLSL has the version the API came
    /// with ("--target opengl-2.1" is GLSL 1.20, "--target gles-3.0" GLSL ES 3.00), and GLSL
    /// 4.50 for Vulkan.
    /// </summary>
    public static IReadOnlyList<GraphicsApi> GraphicsApis { get; } = BuildGraphicsApis();

    /// <summary>The name of OpenGL in "cs2x --target", in front of its version: "opengl-3.3".</summary>
    public const string OpenGLFamily = "opengl";

    /// <summary>The name of OpenGL ES in "cs2x --target", in front of its version: "gles-3.0".</summary>
    public const string OpenGLESFamily = "gles";

    /// <summary>The name of Vulkan in "cs2x --target", in front of its version: "vulkan-1.2".</summary>
    public const string VulkanFamily = "vulkan";

    /// <summary>The versions of Vulkan there are rows for: 1.0 to 1.4.</summary>
    public const int NewestVulkanMinor = 4;

    private static IReadOnlyList<GraphicsApi> BuildGraphicsApis()
    {
        var apis = new List<GraphicsApi>();
        GlslVersion[] desktop = GlslVersion.All.Where(version => !version.Es).OrderBy(version => version.Number).ToArray();
        GlslVersion[] es = GlslVersion.All.Where(version => version.Es).OrderBy(version => version.Number).ToArray();
        foreach (GlslVersion own in desktop)
        {
            // The oldest version the OpenGL of this one still has to compile.
            int oldest = own.Number <= 130 ? 110 : own.Number == 140 ? 130 : 140;
            apis.Add(new GraphicsApi($"{OpenGLFamily}-{own.ApiMajor}.{own.ApiMinor}", OpenGLFamily, own.ApiMajor, own.ApiMinor, $"OpenGL {own.ApiMajor}.{own.ApiMinor}", Supported: true)
            {
                FamilyDescription = "OpenGL",
                // macOS has OpenGL 2.1 and, in the core profile, 3.2 to 4.1: no context there is 3.0 or 3.1, and none is newer than 4.1.
                Systems = own.Number <= 120 || (own.Number >= 150 && own.Number <= 410) ? new[] { ApiSystem.Windows, ApiSystem.Linux, ApiSystem.MacOS } : new[] { ApiSystem.Windows, ApiSystem.Linux },
                Standards = desktop.Where(version => version.Number >= oldest && version.Number <= own.Number).Select(version => version.Name).ToArray()
            });
        }
        foreach (GlslVersion own in es)
        {
            apis.Add(new GraphicsApi($"{OpenGLESFamily}-{own.ApiMajor}.{own.ApiMinor}", OpenGLESFamily, own.ApiMajor, own.ApiMinor, $"OpenGL ES {own.ApiMajor}.{own.ApiMinor}", Supported: true)
            {
                FamilyDescription = "OpenGL ES",
                // The drivers of Windows and Linux have OpenGL ES; macOS has none of its own, and a program there brings ANGLE, which runs it on Metal.
                Systems = new[] { ApiSystem.Windows, ApiSystem.Linux, ApiSystem.MacOSWith("ANGLE") },
                Standards = es.Where(version => version.Number <= own.Number).Select(version => version.Name).ToArray()
            });
        }
        string[] forVulkan = desktop.Concat(es).Where(version => version.IsForVulkan).Select(version => version.Name).ToArray();
        for (int minor = 0; minor <= NewestVulkanMinor; minor++)
        {
            apis.Add(new GraphicsApi($"{VulkanFamily}-1.{minor}", VulkanFamily, 1, minor, $"Vulkan 1.{minor}", Supported: true) { FamilyDescription = "Vulkan", Systems = ApiSystem.OfVulkan, Standards = forVulkan, DefaultStandard = GlslVersion.DefaultForVulkan.Name });
        }
        return apis;
    }

    /// <summary>
    /// The target of this pipeline: GLSL, and GLSL ES. Its platforms are the systems, as for C,
    /// and no other; without "--platform" the shaders are for the machine that
    /// builds. Its architecture is "glsl" on every platform, or one version of GLSL or of GLSL
    /// ES ("cs2x --arch glsl-3.30", "glsl-es-3.00"): the version is not in the name of the
    /// compiler, because each compiler takes several.
    /// </summary>
    public static Target Target { get; } = new(
        TargetName,
        "GLSL source: the shaders of a project, each as one file for its vertex and one for its pixel function, built into one binary file with the metadata of the shader and, for each stage, its GLSL for OpenGL, which the driver compiles, or the SPIR-V glslc compiled it to for Vulkan",
        Target.Systems,
        Target.IsSystem)
    {
        CoreLibrary = CoreLibrary,
        StartsAtMain = false,
        OutputTypes = OutputSelection.OfShaders,
        Standards = LanguageStandards.All.OfType<GlslStandard>().ToArray(),
        DefaultStandard = DefaultStandard,
        StandardIn = StandardPlace.Architecture,
        Architecture = ArchitectureName,
        ArchitectureWords = "a shader is made for graphics hardware that runs GLSL, not for a processor",
        ArchitectureHint = NotAVersion,
        Compilers = new[] { DriverCompiler, GlslcCompiler },
        GraphicsApis = GraphicsApis,
        Extensions = GlslExtensions.All,
        CompilerGraphicsApis = new Dictionary<string, IReadOnlyList<string>>(StringComparer.OrdinalIgnoreCase) { [DriverCompiler] = new[] { OpenGLFamily, OpenGLESFamily }, [GlslcCompiler] = new[] { VulkanFamily } },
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
    /// The graphics API of a command line as the emitter has it, without its version: Vulkan,
    /// or OpenGL, which to the emitter is OpenGL ES too (the GLSL is written the same way for
    /// both; the version of GLSL says which language it is). Null is the one of the compiler.
    /// </summary>
    public static ShaderApi ApiOf(GraphicsApi? api, string? compiler = null)
    {
        return (api ?? Target.DefaultGraphicsApiOf(compiler))?.Family == VulkanFamily ? ShaderApi.Vulkan : ShaderApi.OpenGL;
    }

    /// <summary>
    /// The graphics API of a build with these options, in its version: the one they name
    /// (<see cref="GlslEmitterOptions.ApiVersion"/>), or the oldest version of their API that
    /// takes their version of GLSL, which is what a command line without "--target" has:
    /// OpenGL for a version of GLSL, OpenGL ES for one of GLSL ES, and Vulkan 1.0.
    /// </summary>
    public static GraphicsApi GraphicsApiOf(GlslEmitterOptions? options)
    {
        options ??= new GlslEmitterOptions();
        if (options.ApiVersion is GraphicsApi named) return named;
        GlslVersion version = options.VersionOrDefault;
        string family = options.Api == ShaderApi.Vulkan ? VulkanFamily : version.Es ? OpenGLESFamily : OpenGLFamily;
        GraphicsApi[] versions = GraphicsApis.Where(api => api.Supported && api.Family == family).ToArray();
        return versions.FirstOrDefault(api => api.Standards.Contains(version.Name)) ?? versions[0];
    }

    /// <summary>
    /// Why a build with these options cannot be: a version of GLSL that is not written for the
    /// graphics API (<see cref="GlslEmitter.CannotWrite"/>), or one the version of the API
    /// does not take ("--target gles-2.0" with GLSL ES 3.00). Null when it can.
    /// </summary>
    public static string? CannotBuild(GlslEmitterOptions? options)
    {
        options ??= new GlslEmitterOptions();
        GlslVersion version = options.VersionOrDefault;
        if (GlslEmitter.CannotWrite(version, options.Api) is string refusal) return refusal;
        // An extension is for the version that leaves something off, and a name that is no extension is not passed over.
        LanguageStandard? language = Target.Standards.FirstOrDefault(each => each.Name == version.Name);
        foreach (string name in options.Extensions)
        {
            if (GlslExtensions.Find(name) is not TargetExtension extension) return $"unknown extension '{name}' ({BuildSelection.ExtensionOption}). The extensions of the target {Target.Name} are: {string.Join(", ", GlslExtensions.All.Select(each => each.Name))}.";
            if (BuildSelection.WrongExtension(Target, extension, language, GraphicsApiOf(options)) is string wrong) return wrong;
        }
        return Target.Standards.FirstOrDefault(each => each.Name == version.Name) is LanguageStandard standard ? BuildSelection.WrongVersion(Target, GraphicsApiOf(options), standard, "--arch") : null;
    }

    /// <summary>The graphics API as the file of a shader names it: OpenGL ES apart from OpenGL.</summary>
    public static ShaderApi FileApiOf(GraphicsApi api)
    {
        return api.Family == VulkanFamily ? ShaderApi.Vulkan : api.Family == OpenGLESFamily ? ShaderApi.OpenGLES : ShaderApi.OpenGL;
    }

    public const string EmitErrorId = "CS2X9001";

    /// <summary>The version of GLSL is not one for the graphics API.</summary>
    public const string PlatformErrorId = "CS2X9002";

    /// <summary>A stage could not be compiled or was refused: the compiler was not found, or it refused the GLSL.</summary>
    public const string BuildErrorId = "CS2X9003";

    /// <summary>
    /// The conditional compilation symbol every project of a GLSL build has, the core library
    /// included: a shader tests it to know its language (#if CS2X_GLSL), and the source the shader
    /// core libraries share (CS2X.CoreLib.Shaders) for what one language does not have. Whether
    /// that source is extern declarations or C# bodies, for a build with .NET that runs a shader
    /// on the CPU, is another symbol, CS2X_SHADER, which each of those core library projects defines.
    /// </summary>
    public const string TargetSymbol = "CS2X_GLSL";

    /// <summary>
    /// What a program of this target is loaded from, since it has no Main: the classes that
    /// derive from CS2X.Shader and are marked [ShaderEmit], each with its [Vertex] and [Pixel] methods.
    /// What a declaration is in the language of this target is what its [Glsl] attribute says,
    /// and [Native] where it has none: the core library is source that every shader language
    /// compiles (CS2X.CoreLib.Shaders), with what a declaration is in each language side by side.
    /// </summary>
    public static IRRoots Roots { get; } = new("CS2X.Shader", new[] { "CS2X.VertexAttribute", "CS2X.PixelAttribute", "CS2X.ComputeAttribute", "CS2X.GeometryAttribute", "CS2X.HullAttribute", "CS2X.PatchConstantAttribute", "CS2X.DomainAttribute", "CS2X.MeshAttribute", "CS2X.AmplificationAttribute", "CS2X.RayGenerationAttribute", "CS2X.IntersectionAttribute", "CS2X.AnyHitAttribute", "CS2X.ClosestHitAttribute", "CS2X.MissAttribute", "CS2X.CallableAttribute" }, "CS2X.ShaderEmitAttribute")
    {
        NativeAttribute = "GlslAttribute"
    };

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
        if (CannotBuild(options) is string refusal)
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
            foreach (GlslRefusal refusal in exception.Refusals)
            {
                diagnostics.Add(refusal.Location is { } location
                    ? new CompilerDiagnostic(EmitErrorId, CompilerDiagnosticSeverity.Error, refusal.Message, location.File, location.Line, location.Column)
                    : CompilerDiagnostic.Error(EmitErrorId, refusal.Message));
            }
            return new GlslCompileResult(diagnostics, null);
        }
    }
}

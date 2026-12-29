using CS2X.Analyzer.Metal;
using CS2X.Core;
using CS2X.Core.Platforms;
using CS2X.Core.Projects;
using CS2X.Core.Targets;
using CS2X.IntermediateSyntax;
using CS2X.Shaders;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CS2X.Emitter.Metal;

public sealed class MetalCompileResult
{
    public MetalCompileResult(IReadOnlyList<CompilerDiagnostic> diagnostics, MetalEmitResult? emit)
    {
        Diagnostics = diagnostics;
        Emit = emit;
    }

    public IReadOnlyList<CompilerDiagnostic> Diagnostics { get; }

    /// <summary>The shaders that were written, or null when the project has errors.</summary>
    public MetalEmitResult? Emit { get; }

    public bool Success => Emit != null && !Diagnostics.Any(diagnostic => diagnostic.IsError);
}

/// <summary>The whole Metal pipeline for one project: front end, then the emitter of the Metal Shading Language.</summary>
public static class MetalCompiler
{
    /// <summary>The name of the target as a project file sees it (<see cref="ProjectLoader.TargetProperty"/>): "metal".</summary>
    public const string TargetName = "metal";

    /// <summary>The core library of a Metal build.</summary>
    public const string CoreLibrary = "CS2X.CoreLib.Metal";

    /// <summary>The name of the standard of "cs2x --arch msl" and of a build without "--arch" and "--target": MSL 2.3.</summary>
    public const string DefaultStandardName = "msl-2.3";

    /// <summary>MSL 2.3, the language of the Metal of macOS 11: what a shader for Metal is written in that names no version.</summary>
    public static MslStandard DefaultStandard { get; } = (MslStandard)LanguageStandards.Find(DefaultStandardName)!;

    /// <summary>What "cs2x --arch" is for this target: a shader is made for graphics hardware that runs Metal, not for a processor. With a version behind it the version of the Metal Shading Language (msl-2.3).</summary>
    public const string ArchitectureName = "msl";

    /// <summary>
    /// The compiler of the target ("cs2x --compiler metal"), and its only one (a decision of
    /// the owner): Apple's compiler of the Metal Shading Language, "metal", which compiles
    /// each stage to the library Metal loads as it is (newLibraryWithData). Metal on a device
    /// runs such a library as Direct3D runs the program fxc compiled; it does not compile the
    /// source of a shader the way an OpenGL driver does, so there is no compiler "driver" here.
    /// </summary>
    public const string CompilerName = "metal";

    /// <summary>The name of Metal in "cs2x --target", in front of its version: "metal-2.3".</summary>
    public const string MetalFamily = "metal";

    /// <summary>
    /// The graphics APIs of "cs2x --target", a table: Metal in each of its versions on a Mac,
    /// "metal-1.1" to "metal-4.1". The version of Metal and the version of its language have
    /// one number (Metal 2.3 came with MSL 2.3, in macOS 11), and a Metal compiles its own
    /// version of the language and every older one. So "--target metal-2.4" takes msl-1.1 to
    /// msl-2.4, without "--arch" it is msl-2.4, and a command line without "--target" has the
    /// Metal its version of the language came with.
    /// </summary>
    public static IReadOnlyList<GraphicsApi> GraphicsApis { get; } = BuildGraphicsApis();

    private static IReadOnlyList<GraphicsApi> BuildGraphicsApis()
    {
        var apis = new List<GraphicsApi>();
        foreach (MetalVersion own in MetalVersion.All)
        {
            apis.Add(new GraphicsApi($"{MetalFamily}-{own.Text}", MetalFamily, own.Major, own.Minor, $"Metal {own.Text} of {own.FirstSystem}", Supported: true)
            {
                FamilyDescription = "Metal",
                // A Mac from the macOS the version came with on, and no other system: a platform that is named has to be one.
                Systems = new[] { new ApiSystem(OperatingSystemFamily.MacOS, own.FirstSystem + " and later") { From = own.FirstMacOS } },
                Standards = MetalVersion.All.Where(version => version.Number <= own.Number).Select(version => version.Name).ToArray()
            });
        }
        return apis;
    }

    /// <summary>
    /// The target of this pipeline: the Metal Shading Language. Its platforms are the systems,
    /// as for the other shader targets; without "--platform" the shaders are for the machine
    /// that builds. Its
    /// architecture is "msl" on every platform, or one version of the language
    /// ("cs2x --arch msl-2.3"): the version is not in the name of the compiler, because each
    /// compiler takes all of them.
    /// </summary>
    public static Target Target { get; } = new(
        TargetName,
        "Metal Shading Language source: the shaders of a project, each as one file for its vertex and one for its pixel function, built into one binary file with the metadata of the shader and, for each stage, the Metal library Apple's compiler made of it",
        Target.Systems,
        Target.IsSystem)
    {
        CoreLibrary = CoreLibrary,
        StartsAtMain = false,
        OutputTypes = OutputSelection.OfShaders,
        Standards = LanguageStandards.All.OfType<MslStandard>().ToArray(),
        DefaultStandard = DefaultStandard,
        StandardIn = StandardPlace.Architecture,
        Architecture = ArchitectureName,
        ArchitectureWords = "a shader is made for graphics hardware that runs Metal, not for a processor",
        ArchitectureHint = NotAVersion,
        Compilers = new[] { CompilerName },
        GraphicsApis = GraphicsApis,
        CompilerWords = "a shader of the Metal Shading Language is compiled by Apple's compiler, metal, when it is built"
    };

    /// <summary>
    /// What a word of "--arch" that is no version was meant to be, or null. MSL 1.0 is a
    /// version of the language, of iOS alone.
    /// </summary>
    public static string? NotAVersion(string word)
    {
        if (string.Equals(word, "msl-1.0", StringComparison.OrdinalIgnoreCase))
        {
            return "MSL 1.0 is the language of the first Metal of iOS, and no Mac has it: Metal came to the Mac with MSL 1.1 (OS X 10.11), and CS2X has no platform of iOS.";
        }
        return null;
    }

    /// <summary>The version of a command line as the emitter has it. Null stays null: the default.</summary>
    public static MetalVersion? VersionOf(MslStandard? standard) => standard == null ? null : MetalVersion.Find(standard.Name);

    /// <summary>
    /// The graphics API of a build with these options, in its version: the one they name
    /// (<see cref="MetalEmitterOptions.ApiVersion"/>), or the oldest Metal that takes their
    /// version of the language, which is the Metal that version came with: what a command
    /// line without "--target" has.
    /// </summary>
    public static GraphicsApi GraphicsApiOf(MetalEmitterOptions? options)
    {
        options ??= new MetalEmitterOptions();
        if (options.ApiVersion is GraphicsApi named) return named;
        MetalVersion version = options.VersionOrDefault;
        return GraphicsApis.FirstOrDefault(api => api.Supported && api.Standards.Contains(version.Name)) ?? GraphicsApis[0];
    }

    /// <summary>
    /// Why a build with these options cannot be: a version of the language the version of
    /// Metal does not take ("--target metal-2.3" with MSL 3.0). Null when it can.
    /// </summary>
    public static string? CannotBuild(MetalEmitterOptions? options)
    {
        options ??= new MetalEmitterOptions();
        MetalVersion version = options.VersionOrDefault;
        return Target.Standards.FirstOrDefault(each => each.Name == version.Name) is LanguageStandard standard ? BuildSelection.WrongVersion(Target, GraphicsApiOf(options), standard, "--arch") : null;
    }

    public const string EmitErrorId = "CS2X9501";

    /// <summary>The version of the language is not one for the graphics API, or the platform is none of the target.</summary>
    public const string PlatformErrorId = "CS2X9502";

    /// <summary>A stage could not be compiled: the compiler was not found, or it refused the source.</summary>
    public const string BuildErrorId = "CS2X9503";

    /// <summary>
    /// The conditional compilation symbol every project of a Metal build has, the core library
    /// included: a shader tests it to know its language (#if CS2X_METAL), and the source the shader
    /// core libraries share (CS2X.CoreLib.Shaders) for what one language does not have. Whether
    /// that source is extern declarations or C# bodies, for a build with .NET that runs a shader
    /// on the CPU, is another symbol, CS2X_SHADER, which each of those core library projects defines.
    /// </summary>
    public const string TargetSymbol = "CS2X_METAL";

    /// <summary>
    /// What a program of this target is loaded from, since it has no Main: the classes that
    /// derive from CS2X.Shader and are marked [ShaderEmit], each with its [Vertex] and [Pixel] methods.
    /// What a declaration is in the language of this target is what its [Msl] attribute says,
    /// and [Native] where it has none: the core library is source that every shader language
    /// compiles (CS2X.CoreLib.Shaders), with what a declaration is in each language side by side.
    /// </summary>
    public static IRRoots Roots { get; } = new("CS2X.Shader", new[] { "CS2X.VertexAttribute", "CS2X.PixelAttribute", "CS2X.ComputeAttribute", "CS2X.DomainAttribute", "CS2X.MeshAttribute", "CS2X.AmplificationAttribute" }, "CS2X.ShaderEmitAttribute")
    {
        NativeAttribute = "MslAttribute"
    };

    /// <summary>
    /// The analyzers that restrict C# to what the Metal target supports (CS2X.Analyzer.Metal). They run
    /// on every project of the program, CoreLib included, before anything is lowered. A host may replace them.
    /// </summary>
    public static Func<IEnumerable<DiagnosticAnalyzer>>? Analyzers { get; set; } = () => MetalAnalyzers.Create();

    /// <summary>What every project file of a Metal build sees: the name of the target, so that a project references CS2X.CoreLib.Metal.</summary>
    public static IReadOnlyDictionary<string, string> BuildProperties { get; } = new Dictionary<string, string> { [ProjectLoader.TargetProperty] = Target.Name };

    public static MetalCompileResult Compile(string projectPath, string outputDirectory, MetalEmitterOptions? options = null, IReadOnlyDictionary<string, string>? solution = null)
    {
        options ??= new MetalEmitterOptions();

        // A platform of a kind the target has nothing for, and a version the graphics API does not take, are refused before any work is done.
        if ((options.Platform == null ? null : Target.CannotBuildFor(options.Platform)) is string unsupported)
        {
            return new MetalCompileResult(new[] { CompilerDiagnostic.Error(PlatformErrorId, unsupported) }, null);
        }
        if (CannotBuild(options) is string refusal)
        {
            return new MetalCompileResult(new[] { CompilerDiagnostic.Error(PlatformErrorId, refusal) }, null);
        }
        FrontEndResult front = FrontEnd.Load(projectPath, Analyzers?.Invoke(), MetalEmitter.BuildSymbols(options), ProjectLoader.WithProperties(BuildProperties, solution), Roots);
        return Emit(front, outputDirectory, options);
    }

    private static MetalCompileResult Emit(FrontEndResult front, string outputDirectory, MetalEmitterOptions options)
    {
        var diagnostics = new List<CompilerDiagnostic>(front.Diagnostics);
        if (!front.Success || front.Program == null || front.Project == null) return new MetalCompileResult(diagnostics, null);

        try
        {
            MetalEmitResult emit = MetalEmitter.Emit(front.Program, front.Project, outputDirectory, options);
            return new MetalCompileResult(diagnostics, emit);
        }
        catch (MetalEmitException exception)
        {
            diagnostics.Add(CompilerDiagnostic.Error(EmitErrorId, exception.Message));
            return new MetalCompileResult(diagnostics, null);
        }
    }
}

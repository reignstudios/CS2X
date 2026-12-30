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

    /// <summary>
    /// The standard of a build with these options: the one they name, or the one of their
    /// compiler. Where the vertex and the pixel functions have different ones, the lower of
    /// the two, which is what both have (<see cref="VersionOf"/>).
    /// </summary>
    public static HlslStandard StandardOf(HlslEmitterOptions? options) => VersionOf(options).Standard;

    /// <summary>
    /// The version of a build with these options, with the one of each stage: a stage that
    /// names none has the one of the build ("--arch"), and without that the one the other
    /// stage names.
    /// </summary>
    public static HlslVersion VersionOf(HlslEmitterOptions? options)
    {
        HlslStandard? vertex = options?.VertexStandard, pixel = options?.PixelStandard;
        HlslCompilerChoice compiler = options?.Compiler ?? HlslCompilerChoice.Auto;
        // A build that names a graphics API and no version has the version of the API ("--target d3d-9": HLSL 3.0).
        HlslStandard? ofApi = options?.ApiVersion is GraphicsApi api ? Target.StandardOf(api, compiler switch { HlslCompilerChoice.Dxc => "dxc", HlslCompilerChoice.Fxc => "fxc", _ => null }) as HlslStandard : null;
        HlslStandard both = options?.Standard ?? vertex ?? pixel ?? ofApi ?? DefaultStandardOf(compiler);
        if (vertex == null && pixel == null) return new HlslVersion(both);
        return new HlslVersion(both, vertex ?? both, pixel ?? both);
    }

    /// <summary>
    /// Why a vertex function of one version cannot be built with a pixel function of another
    /// for a graphics API, or null when it can, and when the two are the same. Direct3D 9
    /// alone runs such a pair (a decision of the owner, who has the hardware: a vertex shader
    /// of 3.0 with a pixel shader of 2.0), with every version it takes, but a pixel shader of
    /// 3.0, which runs with a vertex shader of 3.0 alone. For any other API it is an error.
    /// </summary>
    public static string? CannotMix(HlslStandard vertex, HlslStandard pixel, GraphicsApi api)
    {
        if (vertex.Name == pixel.Name) return null;
        string pair = $"'{VertexOption} {Target.WordOf(vertex)}' with '{PixelOption} {Target.WordOf(pixel)}'";
        GraphicsApi nine = GraphicsApis.First(each => each.Family == Direct3DFamily && each.Major == 9);
        if (!ReferenceEquals(api, nine) && api.Name != nine.Name)
        {
            return $"{pair} is a vertex shader of one version of HLSL with a pixel shader of another, which {nine.Description} alone runs ({BuildSelection.GraphicsApiOption} {nine.Name}): " +
                $"{api.Description} takes one version for both. Give one version with --arch, or {BuildSelection.GraphicsApiOption} {nine.Name} with versions up to {Target.WordOf(Target.Standards.First(each => each.Name == nine.Standards[nine.Standards.Count - 1]))}.";
        }
        if (BuildSelection.WrongVersion(Target, api, vertex, VertexOption) is string wrongVertex) return wrongVertex;
        if (!HasVertexShader(vertex))
        {
            // The version named for the vertex functions alone is one Direct3D has no vertex shader of: nothing is built as another version without a word.
            string[] with = nine.Standards.Select(name => Target.Standards.First(each => each.Name == name)).OfType<HlslStandard>().Where(HasVertexShader).Select(each => Target.WordOf(each)).ToArray();
            return $"'{VertexOption} {Target.WordOf(vertex)}' names a version that has no vertex shader of its own: with --arch {Target.WordOf(vertex)} the vertex functions are compiled for {HlslVersion.ProfileOf(vertex, vertex: true)}, " +
                $"and HLSL {vertex.Version} is the version of the pixel functions. {nine.Description} has vertex shaders of {string.Join(", ", with)}.";
        }
        if (BuildSelection.WrongVersion(Target, api, pixel, PixelOption) is string wrongPixel) return wrongPixel;
        if (pixel.Major >= 3 && vertex.Major < 3)
        {
            return $"{pair} is not a pair {nine.Description} runs: a pixel shader of HLSL {pixel.Version} runs with a vertex shader of HLSL {pixel.Version} alone. " +
                $"The other way round runs: a vertex shader of HLSL {pixel.Version} with a pixel shader of any version before it.";
        }
        return null;
    }

    /// <summary>
    /// Whether Direct3D has a vertex shader of this version: not of HLSL 1.2 to 1.4 and 2.b,
    /// which are versions of the pixel shader with the vertex shader of 1.1 and of 2.0.
    /// </summary>
    public static bool HasVertexShader(HlslStandard standard)
    {
        return HlslVersion.ProfileOf(standard, vertex: true).Substring(3) == HlslVersion.ProfileOf(standard, vertex: false).Substring(3);
    }

    /// <summary>
    /// Why a build with these options cannot be: a compiler that does not compile the version
    /// or for the graphics API (<see cref="HlslToolchain.CannotCompile"/>), a version the
    /// version of the API does not take, or different versions for the two stages where the
    /// API is not Direct3D 9 (<see cref="CannotMix"/>). Null when it can.
    /// </summary>
    public static string? CannotBuild(HlslEmitterOptions? options)
    {
        HlslVersion version = VersionOf(options);
        if (HlslToolchain.CannotCompile(version, options?.Compiler ?? HlslCompilerChoice.Auto, options?.Api ?? ShaderApi.Direct3D) is string refusal) return refusal;
        GraphicsApi api = GraphicsApiOf(options);
        // An extension is for its graphics API and for the versions that have its type, and a name that is no extension is not passed over.
        if (options != null)
        {
            foreach (string name in options.Extensions)
            {
                if (HlslExtensions.Find(name) is not TargetExtension extension) return $"unknown extension '{name}' ({BuildSelection.ExtensionOption}). The extensions of the target {Target.Name} are: {string.Join(", ", HlslExtensions.All.Select(each => each.Name))}.";
                if (BuildSelection.WrongExtension(Target, extension, version.Standard, api) is string wrong) return wrong;
            }
        }
        return version.IsMixed ? CannotMix(version.VertexStandard, version.PixelStandard, api) : BuildSelection.WrongVersion(Target, api, version.Standard, "--arch");
    }

    /// <summary>The option that names the version of the vertex functions alone.</summary>
    public const string VertexOption = "--arch-vs";

    /// <summary>The option that names the version of the pixel functions alone.</summary>
    public const string PixelOption = "--arch-ps";

    /// <summary>
    /// The graphics APIs of "cs2x --target", a table: each version of Direct3D with the
    /// versions of HLSL its runtime takes, and each version of Vulkan, for which dxc compiles a
    /// shader of HLSL 6.0 or later as SPIR-V (<see cref="HlslToolchain.CannotCompile"/> says
    /// which compiler compiles what). The rows of one API are in the order of its versions, and
    /// Direct3D is first: a command line without "--target" has the oldest Direct3D that
    /// takes its version of HLSL.
    ///
    /// Direct3D 9 takes the shader models 1.1 to 3.0. Direct3D 10 takes 4.0, Direct3D 10.1
    /// also 4.1, Direct3D 11 also 5.0 (its runtime refuses 5.1). Direct3D 12 takes 5.0, 5.1 and
    /// every 6.x. Direct3D 8 takes 1.1 and Direct3D 8.1 also 1.2 to 1.4 (its pixel shaders
    /// 1.2, 1.3 and 1.4); both are built only for a command line that names them, since their
    /// vertex program is not the one of Direct3D 9 (<see cref="HlslDirect3D8"/>).
    ///
    /// A command line that names an API and no version of HLSL has the newest one the API
    /// takes, but for Direct3D 12 and Vulkan, where it is HLSL 6.0, the version every dxc has.
    ///
    /// Vulkan 1.4 is in the table as a version that is not built: dxc writes SPIR-V for Vulkan
    /// 1.0 to 1.3 (<see cref="HlslVulkanBindings.NewestEnvironmentOfDxc"/>), and a shader is
    /// never built for another version than the command line names.
    /// </summary>
    public static IReadOnlyList<GraphicsApi> GraphicsApis { get; } = new[]
    {
        Direct3D("d3d-8", 8, 0, true, "hlsl-1.1") with { OnlyWhenNamed = true },
        Direct3D("d3d-8.1", 8, 1, true, "hlsl-1.1", "hlsl-1.2", "hlsl-1.3", "hlsl-1.4") with { OnlyWhenNamed = true },
        Direct3D("d3d-9", 9, 0, true, "hlsl-1.1", "hlsl-1.2", "hlsl-1.3", "hlsl-1.4", "hlsl-2.0", "hlsl-2.b", "hlsl-2.a", "hlsl-3.0"),
        Direct3D("d3d-10", 10, 0, true, "hlsl-4.0"),
        Direct3D("d3d-10.1", 10, 1, true, "hlsl-4.0", "hlsl-4.1"),
        Direct3D("d3d-11", 11, 0, true, "hlsl-4.0", "hlsl-4.1", "hlsl-5.0"),
        Direct3D("d3d-12", 12, 0, true, new[] { "hlsl-5.0", "hlsl-5.1" }.Concat(ShaderModel6).ToArray()) with
        {
            DefaultStandard = DefaultStandardNameOfDxc,
            CompilerDefaultStandards = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { ["fxc"] = DefaultStandardName }
        },
        Vulkan(0), Vulkan(1), Vulkan(2), Vulkan(3), Vulkan(4)
    };

    /// <summary>hlsl-6.0 to the newest 6.x, oldest first: what dxc compiles.</summary>
    private static IEnumerable<string> ShaderModel6 => LanguageStandards.All.OfType<HlslStandard>().Where(standard => standard.Major >= 6).OrderBy(standard => standard.Major).ThenBy(standard => standard.Minor).Select(standard => standard.Name);

    private static GraphicsApi Direct3D(string name, int major, int minor, bool supported, params string[] standards)
    {
        return new GraphicsApi(name, Direct3DFamily, major, minor, "Direct3D " + name.Substring(Direct3DFamily.Length + 1), supported)
        {
            FamilyDescription = "Direct3D",
            Standards = standards,
            // Direct3D is of Windows alone: 8 and 9 of every Windows there is a platform for, 10 and 10.1 came with
            // Windows Vista, which has 11 too (with its Platform Update), and 12 came with Windows 10.
            Systems = new[] { major >= 12 ? ApiSystem.Windows10 : major >= 10 ? ApiSystem.WindowsVista : ApiSystem.Windows }
        };
    }

    private static GraphicsApi Vulkan(int minor)
    {
        bool built = minor <= HlslVulkanBindings.NewestEnvironmentOfDxc;
        return new GraphicsApi($"{VulkanFamily}-1.{minor}", VulkanFamily, 1, minor, $"Vulkan 1.{minor}", Supported: built)
        {
            FamilyDescription = "Vulkan",
            Systems = ApiSystem.OfVulkan,
            Standards = ShaderModel6.ToArray(),
            DefaultStandard = DefaultStandardNameOfDxc,
            NotBuiltBecause = built ? null : $"dxc, which compiles HLSL for Vulkan, writes SPIR-V for no Vulkan after 1.{HlslVulkanBindings.NewestEnvironmentOfDxc} (its option -fspv-target-env has no vulkan1.{minor})"
        };
    }

    /// <summary>The name of Direct3D in "cs2x --target", in front of its version: "d3d-11".</summary>
    public const string Direct3DFamily = "d3d";

    /// <summary>The name of Vulkan in "cs2x --target", in front of its version: "vulkan-1.2".</summary>
    public const string VulkanFamily = "vulkan";

    /// <summary>The graphics API of the command line as the emitter and the file of a shader name it, without its version. Null is Direct3D.</summary>
    public static ShaderApi ApiOf(GraphicsApi? api)
    {
        return api?.Family == VulkanFamily ? ShaderApi.Vulkan : ShaderApi.Direct3D;
    }

    /// <summary>
    /// The graphics API of a build with these options, in its version: the one they name
    /// (<see cref="HlslEmitterOptions.ApiVersion"/>), or the oldest version of their API that
    /// takes their version of HLSL, which is what a command line without "--target" has.
    /// </summary>
    public static GraphicsApi GraphicsApiOf(HlslEmitterOptions? options)
    {
        if (options?.ApiVersion is GraphicsApi named) return named;
        string family = (options?.Api ?? ShaderApi.Direct3D) == ShaderApi.Vulkan ? VulkanFamily : Direct3DFamily;
        HlslStandard standard = StandardOf(options);
        GraphicsApi[] versions = GraphicsApis.Where(api => api.Supported && !api.OnlyWhenNamed && api.Family == family).ToArray();
        return versions.FirstOrDefault(api => api.Takes(standard)) ?? versions[0];
    }

    /// <summary>The graphics API of a command line without "--target" and without "--arch": Direct3D 11, the oldest that takes HLSL 5.0.</summary>
    public static GraphicsApi DefaultGraphicsApi => Target.DefaultGraphicsApi!;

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
        OutputTypes = OutputSelection.OfShaders,
        Standards = LanguageStandards.All.OfType<HlslStandard>().ToArray(),
        DefaultStandard = DefaultStandard,
        StandardIn = StandardPlace.Architecture,
        Architecture = ArchitectureName,
        ArchitectureWords = "a shader is made for graphics hardware that runs HLSL, not for a processor",
        Compilers = new[] { "fxc", "dxc" },
        CompilersHaveVersions = true,
        CompilerVersionWords = "--compiler fxc and dxc may each have the version of the compiler behind the name, in numbers (fxc-10.0.22621, dxc-1.9): the version of its file, which for the fxc of a Windows SDK " +
            "is the version of that SDK. By as many numbers as are given, the newest compiler of that version on this machine, and no other. The fxc of the DirectX SDK of June 2010 is fxc-9.29. " +
            "Run 'cs2x toolchains' for the versions this machine has.",
        CompilerDefaultStandards = new Dictionary<string, LanguageStandard>(StringComparer.OrdinalIgnoreCase) { ["dxc"] = LanguageStandards.Find(DefaultStandardNameOfDxc)! },
        GraphicsApis = GraphicsApis,
        Extensions = HlslExtensions.All,
        CompilerWords = "a shader is compiled by a compiler of HLSL: fxc up to HLSL 5.1, dxc for HLSL 6.0"
    };

    public const string EmitErrorId = "CS2X8001";

    /// <summary>The platform is not one the HLSL target supports.</summary>
    public const string PlatformErrorId = "CS2X8002";

    /// <summary>A stage could not be compiled: the compiler was not found, or it refused the HLSL.</summary>
    public const string BuildErrorId = "CS2X8003";

    /// <summary>
    /// The conditional compilation symbol every project of an HLSL build has, the core library
    /// included: a shader tests it to know its language (#if CS2X_HLSL), and the source the shader
    /// core libraries share (CS2X.CoreLib.Shaders) for what one language does not have. Whether
    /// that source is extern declarations or C# bodies, for a build with .NET that runs a shader
    /// on the CPU, is another symbol, CS2X_SHADER, which each of those core library projects defines.
    /// </summary>
    public const string TargetSymbol = "CS2X_HLSL";

    /// <summary>
    /// What a program of this target is loaded from, since it has no Main: the classes that
    /// derive from CS2X.Shader and are marked [ShaderEmit], each with its [Vertex] and [Pixel] methods.
    /// What a declaration is in the language of this target is what its [Hlsl] attribute says,
    /// and [Native] where it has none: the core library is source that every shader language
    /// compiles (CS2X.CoreLib.Shaders), with what a declaration is in each language side by side.
    /// </summary>
    public static IRRoots Roots { get; } = new("CS2X.Shader", new[] { "CS2X.VertexAttribute", "CS2X.PixelAttribute", "CS2X.ComputeAttribute", "CS2X.GeometryAttribute", "CS2X.HullAttribute", "CS2X.PatchConstantAttribute", "CS2X.DomainAttribute", "CS2X.MeshAttribute", "CS2X.AmplificationAttribute", "CS2X.NodeAttribute", "CS2X.RayGenerationAttribute", "CS2X.IntersectionAttribute", "CS2X.AnyHitAttribute", "CS2X.ClosestHitAttribute", "CS2X.MissAttribute", "CS2X.CallableAttribute" }, "CS2X.ShaderEmitAttribute")
    {
        NativeAttribute = "HlslAttribute"
    };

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
            refusal = CannotBuild(options);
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

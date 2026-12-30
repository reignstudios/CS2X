using System.Collections.Concurrent;
using System.Globalization;
using System.Text.RegularExpressions;
using CS2X.Core.Platforms;
using CS2X.Core.Targets;
using CS2X.Core.Tools;
using CS2X.Emitter.HLSL;
using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// What the tests of the HLSL target share: writing a test shader project (Tests/Shaders) as
/// HLSL once per version, and building its shaders: compiling the stages and writing each
/// shader as one file.
///
/// The stages are compiled by the compilers "cs2x --compiler fxc" or "dxc" uses, found the way it finds
/// them (HlslToolchain): fxc and dxc of the Windows SDK, and for the pixel shaders of HLSL 1.1
/// to 1.4 the fxc of the DirectX SDK of June 2010. A test that needs a compiler this machine
/// does not have reports as skipped, with what is missing, never as passed. The tests that
/// only look at the HLSL and the metadata need nothing.
///
/// A shader has no collector, so a test run with BoehmGC (CS2X_TEST_GC=boehm) has nothing to
/// add; the tests are the same in every run.
/// </summary>
internal static class HlslTestEnvironment
{
    private static readonly ConcurrentDictionary<string, Lazy<HlslCompileResult>> Transpiled = new(StringComparer.OrdinalIgnoreCase);
    private static readonly ConcurrentDictionary<string, Lazy<HlslBuildResult>> Built = new(StringComparer.OrdinalIgnoreCase);

    public const string StandardName = HlslCompiler.DefaultStandardName;

    /// <summary>Tests/Shaders: the shader projects of the tests.</summary>
    public static string ShadersDirectory => Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Shaders");

    /// <summary>Where the HLSL of the test shaders is written: artifacts/tests/hlsl.</summary>
    public static string ArtifactsDirectory => Path.Combine(TestEnvironment.ArtifactsDirectory, "hlsl");

    /// <summary>Every version of HLSL the target has, oldest first.</summary>
    public static IEnumerable<string> Standards()
    {
        return LanguageStandards.All.OfType<HlslStandard>().OrderBy(standard => standard.Major).ThenBy(standard => standard.Minor).ThenBy(standard => standard.Step).Select(standard => standard.Name);
    }

    /// <summary>The versions from <paramref name="major"/>.<paramref name="minor"/> on.</summary>
    public static IEnumerable<string> StandardsFrom(int major, int minor)
    {
        return Standards().Where(name => Find(name).IsAtLeast(major, minor));
    }

    public static HlslStandard Find(string standard) => Assert.IsType<HlslStandard>(LanguageStandards.Find(standard));

    private static readonly ConcurrentDictionary<string, string> Changed = new(StringComparer.OrdinalIgnoreCase);

    public static string ProjectDirectory(string project)
    {
        return Changed.TryGetValue(project, out string? directory) ? directory : Path.Combine(ShadersDirectory, project.Replace('/', Path.DirectorySeparatorChar));
    }

    /// <summary>
    /// A shader project of the tests with some of its lines changed, as a project of its own
    /// under artifacts/tests/hlsl/changed: what the helpers here take as the project
    /// <paramref name="name"/> from then on. The original is not touched.
    /// </summary>
    public static string ChangedProject(string project, string name, Func<string, string> change)
    {
        return Changed.GetOrAdd(name, _ =>
        {
            string original = ProjectDirectory(project);
            string directory = Path.Combine(ArtifactsDirectory, "changed", name);
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
            Directory.CreateDirectory(directory);
            foreach (string file in Directory.GetFiles(original, "*.csproj")) File.Copy(file, Path.Combine(directory, Path.GetFileName(file)));
            foreach (string file in Directory.GetFiles(original, "*.cs")) File.WriteAllLines(Path.Combine(directory, Path.GetFileName(file)), File.ReadAllLines(file).Select(change));
            File.WriteAllText(Path.Combine(directory, "Directory.Build.props"),
                File.ReadAllText(Path.Combine(ShadersDirectory, "Directory.Build.props")).Replace(@"$(MSBuildThisFileDirectory)..\..\", TestEnvironment.RepositoryRoot + Path.DirectorySeparatorChar));
            return directory;
        });
    }

    /// <summary>
    /// A shader project a test writes itself, under artifacts/tests/hlsl/written: one source
    /// file with the settings of the shader projects of the tests. What the helpers here take
    /// as the project <paramref name="name"/> from then on.
    /// </summary>
    public static string WrittenProject(string name, string source)
    {
        return Changed.GetOrAdd(name, _ =>
        {
            string directory = Path.Combine(ArtifactsDirectory, "written", name);
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
            Directory.CreateDirectory(directory);
            File.WriteAllText(Path.Combine(directory, name + ".csproj"), "<Project Sdk=\"Microsoft.NET.Sdk\">\n</Project>\n");
            File.WriteAllText(Path.Combine(directory, "Shaders.cs"), source);
            File.WriteAllText(Path.Combine(directory, "Directory.Build.props"),
                File.ReadAllText(Path.Combine(ShadersDirectory, "Directory.Build.props")).Replace(@"$(MSBuildThisFileDirectory)..\..\", TestEnvironment.RepositoryRoot + Path.DirectorySeparatorChar));
            return directory;
        });
    }

    private static string Folder(string project, string standard, ShaderApi api = ShaderApi.Direct3D)
    {
        // The folders of Direct3D are named as they were before there was another API.
        return project.Replace('/', '-') + "-" + standard + (api == ShaderApi.Direct3D ? "" : "-" + api.ToString().ToLowerInvariant());
    }

    /// <summary>The version of HLSL that is compiled for Vulkan: dxc writes SPIR-V, and it compiles HLSL 6.0.</summary>
    public const string VulkanStandardName = "hlsl-6.0";

    /// <summary>
    /// The extensions a test project is built with ("--target-extension"): the types a device
    /// computes with only where it has a feature for them, which a build without the name
    /// refuses. Arrays, Language and Long have a double from HLSL 5.0 on, and Long (and what a
    /// test makes of it, "Long-without-Sign") is all about the integers of 64 bits of HLSL 6.0.
    /// The name is the one of the graphics API.
    /// </summary>
    public static IReadOnlyList<string> Extensions(string project, string standard, ShaderApi api)
    {
        HlslStandard version = Find(standard);
        bool vulkan = api == ShaderApi.Vulkan;
        var extensions = new List<string>();
        // The projects of the diagnostics are about what the analyzer reports, so they have every type their version has.
        bool longs = project.StartsWith("Long", StringComparison.Ordinal) || project.StartsWith("Diagnostics/", StringComparison.Ordinal);
        if ((project is "Arrays" or "Language" || longs) && version.Major >= 5) extensions.Add(vulkan ? HlslExtensions.VulkanDouble : HlslExtensions.Direct3DDouble);
        if (longs && version.Major >= 6) extensions.Add(vulkan ? HlslExtensions.VulkanInt64 : HlslExtensions.Direct3DInt64);
        // A vertex and a pixel function that write, which Vulkan lets them do only on a device that has the feature of each:
        // a project a test writes says by its name which of the two it is built with ("...-stores" both, "...-vertex-stores" the one).
        if (vulkan && project.EndsWith("-stores", StringComparison.Ordinal))
        {
            extensions.Add(HlslExtensions.VulkanVertexStores);
            if (!project.EndsWith("-vertex-stores", StringComparison.Ordinal)) extensions.Add(HlslExtensions.VulkanFragmentStores);
        }
        // A geometry function, which Vulkan runs only on a device that has the feature.
        if (project.StartsWith("Geometry", StringComparison.Ordinal) && vulkan) extensions.Add(HlslExtensions.VulkanGeometry);
        // A hull and a domain function, which Vulkan runs only on a device that has the feature. One shader of the project has a geometry function behind them.
        if (project.StartsWith("Tessellation", StringComparison.Ordinal) && vulkan) extensions.AddRange(new[] { HlslExtensions.VulkanGeometry, HlslExtensions.VulkanTessellation });
        // A mesh and an amplification function, which Direct3D 12 and Vulkan run only on a device that has the feature.
        // (The name is for the versions with mesh functions alone, and so is not given to a build for an older one, which the analyzer refuses.)
        if (IsOfMeshFunctions(project) && (version.Major > 6 || (version.Major == 6 && version.Minor >= 5))) extensions.Add(vulkan ? HlslExtensions.VulkanMeshShader : HlslExtensions.Direct3DMeshShader);
        // A function that traces rays itself, which Direct3D 12 and Vulkan let one do only on a device that has the feature.
        if (IsOfRayQueries(project) && (version.Major > 6 || (version.Major == 6 && version.Minor >= 5))) extensions.Add(vulkan ? HlslExtensions.VulkanRayQuery : HlslExtensions.Direct3DRayTracing);
        // The stages of ray tracing, which Direct3D 12 and Vulkan run only on a device that has the feature. For Vulkan dxc names ray queries in every
        // program of ray tracing that names a scene, so such a build names both extensions.
        if (IsOfRayTracing(project) && (version.Major > 6 || (version.Major == 6 && version.Minor >= 3)))
        {
            extensions.AddRange(vulkan ? new[] { HlslExtensions.VulkanRayTracing, HlslExtensions.VulkanRayQuery } : new[] { HlslExtensions.Direct3DRayTracing });
        }
        // The nodes of a work graph, which Direct3D 12 runs only on a device that has the feature.
        if (IsOfWorkGraphs(project) && !vulkan && (version.Major > 6 || (version.Major == 6 && version.Minor >= 8))) extensions.Add(HlslExtensions.Direct3DWorkGraphs);
        return extensions;
    }

    /// <summary>True for the projects with the nodes of a work graph (WorkGraphs, WorkGraphRun and what a test makes of them, "WorkGraphs-..."), which only HLSL has, for Direct3D 12.</summary>
    public static bool IsOfWorkGraphs(string project) => project.StartsWith("WorkGraph", StringComparison.Ordinal);

    /// <summary>The first version of HLSL with work graphs.</summary>
    public const string WorkGraphStandardName = "hlsl-6.8";

    /// <summary>True for the projects with functions that trace rays themselves (RayQuery, RayQueryRun and what a test makes of them, "RayQuery-..."): they are built for Vulkan 1.2, the first with ray queries.</summary>
    public static bool IsOfRayQueries(string project) => project.StartsWith("RayQuery", StringComparison.Ordinal);

    /// <summary>True for the projects with the stages of ray tracing (RayTracing, RayTracingRun and what a test makes of them, "RayTracing-..."): they are built for Vulkan 1.2, the first with them.</summary>
    public static bool IsOfRayTracing(string project) => project.StartsWith("RayTracing", StringComparison.Ordinal);

    /// <summary>The first version of HLSL with the stages of ray tracing.</summary>
    public const string RayTracingStandardName = "hlsl-6.3";

    /// <summary>The first version of HLSL with ray queries.</summary>
    public const string RayQueryStandardName = "hlsl-6.5";

    /// <summary>True for the projects with mesh functions (Mesh, MeshDraw and what a test makes of them, "Mesh-..."): they are built for Vulkan 1.2, the first with mesh functions.</summary>
    public static bool IsOfMeshFunctions(string project) => project.StartsWith("Mesh", StringComparison.Ordinal);

    /// <summary>The first version of HLSL with mesh functions.</summary>
    public const string MeshStandardName = "hlsl-6.5";

    /// <summary>The first Vulkan with mesh functions, as the HLSL target has it.</summary>
    public static GraphicsApi MeshVulkan => HlslCompiler.GraphicsApis.Single(each => each.Name == "vulkan-1.2");

    private static HlslEmitterOptions Options(string project, string standard, ShaderApi api)
    {
        var options = new HlslEmitterOptions { Standard = Find(standard), Api = api };
        if ((IsOfMeshFunctions(project) || IsOfRayQueries(project) || IsOfRayTracing(project)) && api == ShaderApi.Vulkan) options.ApiVersion = MeshVulkan;
        foreach (string extension in Extensions(project, standard, api)) options.Extensions.Add(extension);
        return options;
    }

    /// <summary>Writes the shaders of a project ("Simple", "Diagnostics/Classes") for a version, once: artifacts/tests/hlsl/Simple-hlsl-5.0.</summary>
    public static HlslCompileResult Transpile(string project, string standard = StandardName, ShaderApi api = ShaderApi.Direct3D)
    {
        string folder = Folder(project, standard, api);
        return Transpiled.GetOrAdd(folder, _ => new Lazy<HlslCompileResult>(() =>
        {
            string output = Path.Combine(ArtifactsDirectory, folder);
            if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
            return HlslCompiler.Compile(ProjectDirectory(project), output, Options(project, standard, api));
        })).Value;
    }

    /// <summary>The same, for a project that must be written without an error.</summary>
    public static HlslEmitResult Emit(string project, string standard = StandardName, ShaderApi api = ShaderApi.Direct3D)
    {
        HlslCompileResult compiled = Transpile(project, standard, api);
        Assert.True(compiled.Success, string.Join("\n", compiled.Diagnostics));
        return compiled.Emit!;
    }

    public static HlslShaderOutput Shader(string project, string shader, string standard = StandardName, ShaderApi api = ShaderApi.Direct3D)
    {
        return Assert.Single(Emit(project, standard, api).Shaders, each => each.Name == shader);
    }

    /// <summary>The HLSL of one shader of a project.</summary>
    public static string Source(string project, string shader, string standard = StandardName, ShaderApi api = ShaderApi.Direct3D)
    {
        return File.ReadAllText(Shader(project, shader, standard, api).SourceFile);
    }

    /// <summary>
    /// The metadata of one shader of a project, as a program reads it: what the emitter described,
    /// written as the file of a shader without programs and read back. It needs no compiler,
    /// and it is the same whether or not another test has built the shader.
    /// </summary>
    public static ShaderMetadata Metadata(string project, string shader, string standard = StandardName, ShaderApi api = ShaderApi.Direct3D)
    {
        return ShaderBinaryReader.ReadMetadata(ShaderText.MetadataAlone(Shader(project, shader, standard, api).Metadata));
    }

    /// <summary>The file of one shader of a project, built as "cs2x --compiler fxc" or "dxc" builds it and read back. Skips the test without the compiler of the version.</summary>
    public static ShaderBinary Binary(string project, string shader, string standard = StandardName, ShaderApi api = ShaderApi.Direct3D)
    {
        SkipWithoutCompiler(standard, api);
        HlslBuildResult built = Build(project, standard, api);
        Assert.True(built.Success, string.Join("\n", built.Diagnostics));
        return ShaderBinaryReader.Read(Shader(project, shader, standard, api).BinaryFile);
    }

    /// <summary>Skips the test when a stage of the version has no compiler for the graphics API on this machine.</summary>
    public static void SkipWithoutCompiler(string standard, ShaderApi api = ShaderApi.Direct3D)
    {
        var version = new HlslVersion(Find(standard));
        foreach (string profile in new[] { version.VertexProfile, version.PixelProfile })
        {
            Assert.SkipWhen(HlslToolchain.CompilerFor(profile, api: api) == null, HlslToolchain.MissingMessage(profile, api: api));
        }
        if (api == ShaderApi.Vulkan) Assert.SkipUnless(VulkanCompilerWritesSpirv.Value, HlslToolchain.MissingMessage(version.VertexProfile, api: api));
    }

    /// <summary>
    /// True when the dxc that was found for Vulkan writes SPIR-V. One that does not (CS2X_DXC
    /// naming the dxc of the Windows SDK, or that one alone on PATH) is a machine without the
    /// compiler: what the build says then has a test of its own.
    /// </summary>
    private static readonly Lazy<bool> VulkanCompilerWritesSpirv = new(() =>
    {
        string? compiler = HlslToolchain.FindDxc(ShaderApi.Vulkan);
        if (compiler == null) return false;
        string folder = Path.Combine(ArtifactsDirectory, "spirv-probe");
        Directory.CreateDirectory(folder);
        string source = Path.Combine(folder, "probe.hlsl");
        File.WriteAllText(source, "float4 main() : SV_Target { return 0; }\n");
        var build = new HlslStageBuild(source, "ps_6_0", "main", Path.Combine(folder, "probe.spv")) { Vulkan = HlslVulkanBindings.Of(default) };
        return HlslToolchain.Compile(compiler, build).Success;
    });

    /// <summary>Compiles the stages of the shaders of a project and writes the file of each shader, once, as "cs2x --compiler fxc" or "dxc" does.</summary>
    public static HlslBuildResult Build(string project, string standard = StandardName, ShaderApi api = ShaderApi.Direct3D)
    {
        HlslEmitResult emit = Emit(project, standard, api);
        return Built.GetOrAdd(Folder(project, standard, api), _ => new Lazy<HlslBuildResult>(() => HlslBuilder.Build(emit, Options(project, standard, api)))).Value;
    }

    /// <summary>
    /// Compiles one stage of a shader with a listing, and returns the listing: what the
    /// compiler itself says of the constants, registers and bindings of the stage.
    /// </summary>
    public static string Listing(string project, string shader, string standard, ShaderStage stage)
    {
        HlslShaderOutput output = Shader(project, shader, standard);
        var version = new HlslVersion(Find(standard));
        string profile = stage switch { ShaderStage.Vertex => version.VertexProfile, ShaderStage.Pixel => version.PixelProfile, ShaderStage.Geometry => version.GeometryProfile, ShaderStage.Hull => version.HullProfile, ShaderStage.Domain => version.DomainProfile, ShaderStage.Mesh => version.MeshProfile, ShaderStage.Amplification => version.AmplificationProfile, _ => version.ComputeProfile };
        string? compiler = HlslToolchain.CompilerFor(profile);
        Assert.SkipWhen(compiler == null, HlslToolchain.MissingMessage(profile));

        ShaderStageInfo info = Assert.Single(output.Metadata.Stages, each => each.Stage == stage);
        string name = Path.Combine(Path.GetDirectoryName(output.SourceFile)!, shader + (stage switch { ShaderStage.Vertex => ".vs", ShaderStage.Pixel => ".ps", ShaderStage.Geometry => ".gs", ShaderStage.Hull => ".hs", ShaderStage.Domain => ".ds", ShaderStage.Mesh => ".ms", ShaderStage.Amplification => ".as", _ => ".cs" }) + ".listing");
        var build = new HlslStageBuild(output.SourceFile, profile, info.EntryPoint, name + ".compiled") { ListingFile = name + ".txt" };
        ProcessResult result = HlslToolchain.Compile(compiler!, build);
        Assert.True(result.Success, result.CommandLine + "\n" + result.Output);
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(build.ListingFile));
    }

    /// <summary>
    /// One value of a listing of fxc or dxc: the path to it ("Lamp.Color"), where it starts, its
    /// size where the listing gives one, and the length of the array it is ("Lights[3]": 3, and
    /// 0 for a value that is none). A member of a struct that is an array is listed once, for
    /// the first element ("Rigs[0].Lights[0].Color"): <see cref="Lengths"/> has the length of
    /// each such array of the path, the outermost first.
    /// </summary>
    public sealed record ListedConstant(string Buffer, string Name, int Offset, int? Size, int ArrayLength = 0)
    {
        public IReadOnlyList<int> Lengths { get; init; } = Array.Empty<int>();
    }

    private static readonly Regex Member = new(@"^//\s+(?<close>\}\s*)?(?:[A-Za-z_][\w.]*\s+)*(?<name>\$?[A-Za-z_]\w*)(?:\[(?<length>\d+)\])?;+\s+// Offset:\s+(?<offset>\d+)(?:\s+Size:\s+(?<size>\d+))?", RegexOptions.Compiled);

    /// <summary>True for a listing of dxc (HLSL 6.0): its lines start with ";", those of fxc with "//".</summary>
    public static bool IsDxcListing(string listing) => listing.StartsWith(";", StringComparison.Ordinal);

    /// <summary>
    /// The constants of the "Buffer Definitions" of a listing of fxc for HLSL 4.0 and later, or
    /// of dxc: every value that is not a struct, named with the path to it.
    ///
    /// dxc writes the same table with ";" for "//", and with one struct more around the members
    /// of each buffer ("struct $Globals { ... } $Globals;"), which is taken off here, so both
    /// compilers give the same names. It gives no size for a member.
    /// </summary>
    public static IReadOnlyList<ListedConstant> ListedConstants(string listing)
    {
        bool dxc = IsDxcListing(listing);
        if (dxc) listing = string.Join("\n", listing.Split('\n').Select(line => line.StartsWith(";", StringComparison.Ordinal) ? "//" + line.Substring(1).Replace("; Offset:", "// Offset:") : line));
        IReadOnlyList<ListedConstant> constants = ReadListedConstants(listing, ConstantBufferStart);
        if (!dxc) return constants;

        // "$Globals.Lead" is "Lead", and "Scene.Scene.Sun" is "Scene.Sun".
        return constants.Select(each => each with { Name = each.Name.Substring(each.Name.IndexOf('.') + 1) }).ToList();
    }

    private const string ConstantBufferStart = @"^// cbuffer (?<name>\S+)\s*$";
    private const string ElementsStart = @"^// Resource bind info for (?<name>\S+)\s*$";

    /// <summary>
    /// The elements of the buffers of elements of a listing of fxc for HLSL 5.0 and later, or of
    /// dxc ("Resource bind info for Particles"): every value of one element that is not a
    /// struct, named with the path to it ("Inside.Color"; "" for an element that is one value),
    /// under the name of its buffer.
    /// </summary>
    public static IReadOnlyList<ListedConstant> ListedElements(string listing)
    {
        if (IsDxcListing(listing)) listing = string.Join("\n", listing.Split('\n').Select(line => line.StartsWith(";", StringComparison.Ordinal) ? "//" + line.Substring(1).Replace("; Offset:", "// Offset:") : line));

        // Both compilers call an element "$Element": "$Element.Inside.Color" is "Inside.Color" of an element.
        return ReadListedConstants(listing, ElementsStart).Select(each => each with { Name = each.Name == "$Element" ? "" : each.Name.Substring("$Element.".Length) }).ToList();
    }

    /// <summary>How far one element of each buffer of elements is from the next, by the name of the buffer: the size the listing gives "$Element".</summary>
    public static IReadOnlyDictionary<string, int> ListedStrides(string listing)
    {
        var strides = new Dictionary<string, int>(StringComparer.Ordinal);
        string? buffer = null;
        foreach (string each in listing.Split('\n'))
        {
            string line = each.StartsWith(";", StringComparison.Ordinal) ? "//" + each.Substring(1).Replace("; Offset:", "// Offset:") : each;
            Match start = Regex.Match(line, ElementsStart);
            if (start.Success) buffer = start.Groups["name"].Value;
            Match size = Regex.Match(line, @"\$Element;+\s+// Offset:\s+0\s+Size:\s+(?<size>\d+)");
            if (buffer != null && size.Success) strides[buffer] = int.Parse(size.Groups["size"].Value, CultureInfo.InvariantCulture);
        }
        return strides;
    }

    private static IReadOnlyList<ListedConstant> ReadListedConstants(string listing, string startOfBuffer)
    {
        var constants = new List<ListedConstant>();
        string? buffer = null;

        // Where the members of each struct that is still open began in the list.
        var open = new Stack<int>();
        foreach (string line in listing.Split('\n'))
        {
            Match start = Regex.Match(line, startOfBuffer);
            if (start.Success)
            {
                buffer = start.Groups["name"].Value;
                continue;
            }
            if (buffer == null) continue;
            if (Regex.IsMatch(line, @"^// \}\s*$"))
            {
                buffer = null;
                continue;
            }
            if (Regex.IsMatch(line, @"^//\s+struct\b") && !line.Contains(';'))
            {
                open.Push(constants.Count);
                continue;
            }

            Match member = Member.Match(line);
            if (!member.Success) continue;
            string name = member.Groups["name"].Value;
            int length = member.Groups["length"].Success ? int.Parse(member.Groups["length"].Value, CultureInfo.InvariantCulture) : 0;
            int? size = member.Groups["size"].Success ? int.Parse(member.Groups["size"].Value, CultureInfo.InvariantCulture) : null;
            if (member.Groups["close"].Success)
            {
                // The end of a struct: its members are named through it, and it is no value itself.
                // Of an array of the struct the listing has the first element only.
                for (int i = open.Pop(); i < constants.Count; i++)
                {
                    ListedConstant inner = constants[i];
                    constants[i] = inner with
                    {
                        Name = name + (length > 0 ? "[0]." : ".") + inner.Name,
                        Lengths = length > 0 ? inner.Lengths.Prepend(length).ToArray() : inner.Lengths
                    };
                }
                continue;
            }
            int offset = int.Parse(member.Groups["offset"].Value, CultureInfo.InvariantCulture);
            constants.Add(new ListedConstant(buffer, name, offset, size, length));
        }
        return constants;
    }

    /// <summary>The "Registers" of a listing of fxc for HLSL before 4.0: the name of each constant and sampler the stage uses, and its register ("c13", "s0").</summary>
    public static IReadOnlyDictionary<string, string> ListedRegisters(string listing)
    {
        var registers = new Dictionary<string, string>(StringComparer.Ordinal);
        bool inTable = false;
        foreach (string line in listing.Split('\n'))
        {
            if (line.StartsWith("// Registers:", StringComparison.Ordinal))
            {
                inTable = true;
                continue;
            }
            if (!inTable) continue;
            Match row = Regex.Match(line, @"^//\s+(?<name>[A-Za-z_]\w*)\s+(?<register>[cs]\d+)\s+\d+\s*$");
            if (row.Success) registers[row.Groups["name"].Value] = row.Groups["register"].Value;
            else if (!line.StartsWith("//", StringComparison.Ordinal)) break;
        }
        return registers;
    }

    /// <summary>
    /// The "Resource Bindings" of a listing of fxc for HLSL 5.0 and later, or of dxc: the name of
    /// each thing the stage writes ("UAV"), with what the compiler says its numbers are
    /// ("float4", "sint", "uint"; dxc: "f32", "i32", "u32"; "struct" for a buffer of elements)
    /// and its kind ("2d", "3d", "2darray"; "r/w" for a buffer).
    /// </summary>
    public static IReadOnlyDictionary<string, (string Numbers, string Kind)> ListedWritten(string listing)
    {
        var written = new Dictionary<string, (string, string)>(StringComparer.Ordinal);
        foreach (string each in listing.Split('\n'))
        {
            string line = each.StartsWith(";", StringComparison.Ordinal) ? "//" + each.Substring(1) : each;
            Match row = Regex.Match(line, @"^// (?<name>\S+)\s+UAV\s+(?<numbers>\S+)\s+(?<kind>\S+)\s");
            if (row.Success) written[row.Groups["name"].Value] = (row.Groups["numbers"].Value, row.Groups["kind"].Value);
        }
        return written;
    }

    /// <summary>The "Resource Bindings" of a listing of fxc for HLSL 4.0 and later, or of dxc: the name of each texture the stage uses, and its kind as the compiler names it ("2d", "3d", "cube", "2darray").</summary>
    public static IReadOnlyDictionary<string, string> ListedTextureKinds(string listing)
    {
        var kinds = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (string each in listing.Split('\n'))
        {
            string line = each.StartsWith(";", StringComparison.Ordinal) ? "//" + each.Substring(1) : each;
            Match row = Regex.Match(line, @"^// (?<name>\S+)\s+texture\s+\S+\s+(?<kind>\S+)\s");
            if (row.Success) kinds[row.Groups["name"].Value] = row.Groups["kind"].Value;
        }
        return kinds;
    }

    /// <summary>
    /// The "Resource Bindings" of a listing of fxc for HLSL 4.0 and later, or of dxc: the name of each buffer, texture and sampler the stage uses, and what it is bound to ("cb2", "t3", "s0").
    /// A buffer of elements that is read is listed as a texture ("t1"), and what the stage writes, a buffer or a texture, with "u" ("u2").
    /// </summary>
    public static IReadOnlyDictionary<string, string> ListedBindings(string listing)
    {
        var bindings = new Dictionary<string, string>(StringComparer.Ordinal);
        bool inTable = false;
        foreach (string each in listing.Split('\n'))
        {
            string line = each.StartsWith(";", StringComparison.Ordinal) ? "//" + each.Substring(1) : each;
            if (line.StartsWith("// Resource Bindings:", StringComparison.Ordinal))
            {
                inTable = true;
                continue;
            }
            if (!inTable) continue;
            if (line.Contains("signature:", StringComparison.Ordinal)) break;
            Match row = Regex.Match(line, @"^// (?<name>\S+)\s+(?:cbuffer|texture|sampler|UAV)\s+.*\s(?<bind>(?:cb|t|s|u)\d+)\s+\d+\s*$");
            if (row.Success) bindings[row.Groups["name"].Value] = row.Groups["bind"].Value;
        }
        return bindings;
    }
}

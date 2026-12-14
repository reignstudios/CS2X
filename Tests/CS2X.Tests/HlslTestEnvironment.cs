using System.Collections.Concurrent;
using System.Globalization;
using System.Text.RegularExpressions;
using CS2X.Core.Platforms;
using CS2X.Core.Tools;
using CS2X.Emitter.HLSL;
using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// What the tests of the HLSL target share: writing a test shader project (Tests/Shaders) as
/// HLSL once per version, and compiling its stages.
///
/// The stages are compiled by the compilers "cs2x --target hlsl" uses, found the way it finds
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

    public const string PlatformName = HlslCompiler.DefaultPlatformName;

    /// <summary>Tests/Shaders: the shader projects of the tests.</summary>
    public static string ShadersDirectory => Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Shaders");

    /// <summary>Where the HLSL of the test shaders is written: artifacts/tests/hlsl.</summary>
    public static string ArtifactsDirectory => Path.Combine(TestEnvironment.ArtifactsDirectory, "hlsl");

    /// <summary>Every version of HLSL the target has, oldest first.</summary>
    public static IEnumerable<string> Platforms()
    {
        return PlatformCatalog.All.OfType<HlslPlatform>().OrderBy(platform => platform.Major).ThenBy(platform => platform.Minor).Select(platform => platform.Name);
    }

    /// <summary>The versions from <paramref name="major"/>.<paramref name="minor"/> on.</summary>
    public static IEnumerable<string> PlatformsFrom(int major, int minor)
    {
        return Platforms().Where(name => Find(name).IsAtLeast(major, minor));
    }

    public static HlslPlatform Find(string platform) => Assert.IsType<HlslPlatform>(PlatformCatalog.Find(platform));

    public static string ProjectDirectory(string project) => Path.Combine(ShadersDirectory, project.Replace('/', Path.DirectorySeparatorChar));

    private static string Folder(string project, string platform) => project.Replace('/', '-') + "-" + platform;

    /// <summary>Writes the shaders of a project ("Simple", "Diagnostics/Classes") for a version, once: artifacts/tests/hlsl/Simple-hlsl-5.0.</summary>
    public static HlslCompileResult Transpile(string project, string platform = PlatformName)
    {
        string folder = Folder(project, platform);
        return Transpiled.GetOrAdd(folder, _ => new Lazy<HlslCompileResult>(() =>
        {
            string output = Path.Combine(ArtifactsDirectory, folder);
            if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
            return HlslCompiler.Compile(ProjectDirectory(project), output, new HlslEmitterOptions { Platform = Find(platform) });
        })).Value;
    }

    /// <summary>The same, for a project that must be written without an error.</summary>
    public static HlslEmitResult Emit(string project, string platform = PlatformName)
    {
        HlslCompileResult compiled = Transpile(project, platform);
        Assert.True(compiled.Success, string.Join("\n", compiled.Diagnostics));
        return compiled.Emit!;
    }

    public static HlslShaderOutput Shader(string project, string shader, string platform = PlatformName)
    {
        return Assert.Single(Emit(project, platform).Shaders, each => each.Name == shader);
    }

    /// <summary>The HLSL of one shader of a project.</summary>
    public static string Source(string project, string shader, string platform = PlatformName)
    {
        return File.ReadAllText(Shader(project, shader, platform).SourceFile);
    }

    /// <summary>The metadata of one shader of a project, read back from its file.</summary>
    public static ShaderMetadata Metadata(string project, string shader, string platform = PlatformName)
    {
        return ShaderMetadataReader.Read(Shader(project, shader, platform).MetadataFile);
    }

    /// <summary>Skips the test when a stage of the version has no compiler on this machine.</summary>
    public static void SkipWithoutCompiler(string platform)
    {
        var version = new HlslVersion(Find(platform));
        foreach (string profile in new[] { version.VertexProfile, version.PixelProfile })
        {
            Assert.SkipWhen(HlslToolchain.CompilerFor(profile) == null, HlslToolchain.MissingMessage(profile));
        }
    }

    /// <summary>Compiles the stages of the shaders of a project, once, as "cs2x --target hlsl" does.</summary>
    public static HlslBuildResult Build(string project, string platform = PlatformName)
    {
        HlslEmitResult emit = Emit(project, platform);
        return Built.GetOrAdd(Folder(project, platform), _ => new Lazy<HlslBuildResult>(() => HlslBuilder.Build(emit, new HlslEmitterOptions { Platform = Find(platform) }))).Value;
    }

    /// <summary>
    /// Compiles one stage of a shader with a listing, and returns the listing: what the
    /// compiler itself says of the constants, registers and bindings of the stage.
    /// </summary>
    public static string Listing(string project, string shader, string platform, ShaderStage stage)
    {
        HlslShaderOutput output = Shader(project, shader, platform);
        var version = new HlslVersion(Find(platform));
        string profile = stage == ShaderStage.Vertex ? version.VertexProfile : version.PixelProfile;
        string? compiler = HlslToolchain.CompilerFor(profile);
        Assert.SkipWhen(compiler == null, HlslToolchain.MissingMessage(profile));

        ShaderStageInfo info = Assert.Single(output.Metadata.Stages, each => each.Stage == stage);
        string name = Path.Combine(Path.GetDirectoryName(output.SourceFile)!, shader + (stage == ShaderStage.Vertex ? ".vs" : ".ps") + ".listing");
        var build = new HlslStageBuild(output.SourceFile, profile, info.EntryPoint, name + ".cso") { ListingFile = name + ".txt" };
        ProcessResult result = HlslToolchain.Compile(compiler!, build);
        Assert.True(result.Success, result.CommandLine + "\n" + result.Output);
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(build.ListingFile));
    }

    /// <summary>One value of a listing of fxc: the path to it ("Lamp.Color"), where it starts, and its size where the listing gives one.</summary>
    public sealed record ListedConstant(string Buffer, string Name, int Offset, int? Size);

    private static readonly Regex Member = new(@"^//\s+(?<close>\}\s*)?(?:[A-Za-z_][\w]*\s+)?(?<name>[A-Za-z_]\w*)(?:\[\d+\])?;\s+// Offset:\s+(?<offset>\d+)(?:\s+Size:\s+(?<size>\d+))?", RegexOptions.Compiled);

    /// <summary>
    /// The constants of the "Buffer Definitions" of a listing of fxc for HLSL 4.0 and later:
    /// every value that is not a struct, named with the path to it.
    /// </summary>
    public static IReadOnlyList<ListedConstant> ListedConstants(string listing)
    {
        var constants = new List<ListedConstant>();
        string? buffer = null;

        // Where the members of each struct that is still open began in the list.
        var open = new Stack<int>();
        foreach (string line in listing.Split('\n'))
        {
            Match start = Regex.Match(line, @"^// cbuffer (?<name>\S+)\s*$");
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
            if (Regex.IsMatch(line, @"^//\s+struct\b"))
            {
                open.Push(constants.Count);
                continue;
            }

            Match member = Member.Match(line);
            if (!member.Success) continue;
            string name = member.Groups["name"].Value;
            if (member.Groups["close"].Success)
            {
                // The end of a struct: its members are named through it, and it is no value itself.
                for (int i = open.Pop(); i < constants.Count; i++) constants[i] = constants[i] with { Name = name + "." + constants[i].Name };
                continue;
            }
            int offset = int.Parse(member.Groups["offset"].Value, CultureInfo.InvariantCulture);
            int? size = member.Groups["size"].Success ? int.Parse(member.Groups["size"].Value, CultureInfo.InvariantCulture) : null;
            constants.Add(new ListedConstant(buffer, name, offset, size));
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

    /// <summary>The "Resource Bindings" of a listing of fxc for HLSL 4.0 and later: the name of each buffer, texture and sampler the stage uses, and what it is bound to ("cb2", "t3", "s0").</summary>
    public static IReadOnlyDictionary<string, string> ListedBindings(string listing)
    {
        var bindings = new Dictionary<string, string>(StringComparer.Ordinal);
        bool inTable = false;
        foreach (string line in listing.Split('\n'))
        {
            if (line.StartsWith("// Resource Bindings:", StringComparison.Ordinal))
            {
                inTable = true;
                continue;
            }
            if (!inTable) continue;
            if (line.Contains("signature:", StringComparison.Ordinal)) break;
            Match row = Regex.Match(line, @"^// (?<name>\S+)\s+(?:cbuffer|texture|sampler)\s+.*\s(?<bind>(?:cb|t|s)\d+)\s+\d+\s*$");
            if (row.Success) bindings[row.Groups["name"].Value] = row.Groups["bind"].Value;
        }
        return bindings;
    }
}

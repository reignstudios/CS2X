using CS2X.Core.Platforms;
using CS2X.Core.Targets;
using CS2X.Emitter.Metal;
using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The command line of the Metal target: its one compiler names it ("--compiler metal",
/// Apple's compiler of the Metal Shading Language, which compiles each stage into a library
/// of Metal when the shader is built), the architecture is the version of the language
/// ("--arch msl-2.3"), and "--target" names Metal in one of its versions
/// ("--target metal-3.1"), which says what versions of the language it takes.
///
/// What a command line is refused with, and what "--output-type", "source" writes, needs nothing on the
/// machine. A build needs the compiler, which a Mac with Xcode has: those tests report as
/// skipped without it.
/// </summary>
public sealed class MetalCommandLineTests
{
    private const string VersionList = "msl-4.1, msl-4.0, msl-3.2, msl-3.1, msl-3.0, msl-2.4, msl-2.3, msl-2.2, msl-2.1, msl-2.0, msl-1.2, msl-1.1";
    private const string OwnArchitecture = "Its architecture is --arch msl, which is also what it has without the option and is msl-2.3, or one version of it: " + VersionList + ".";
    private const string ApiNames = "metal-1.1, metal-1.2, metal-2.0, metal-2.1, metal-2.2, metal-2.3, metal-2.4, metal-3.0, metal-3.1, metal-3.2, metal-4.0, metal-4.1";
    private const string ApiList = "The graphics APIs of the target metal are: " + ApiNames + " (Metal); without the option it is the oldest one that takes the version of the language.";
    private const string CompilerWords = "a shader of the Metal Shading Language is compiled by Apple's compiler, metal, when it is built. It is --compiler metal.";

    private static string Fresh(string name)
    {
        string output = Path.Combine(MetalTestEnvironment.ArtifactsDirectory, "cli-" + name);
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
        return output;
    }

    private static string Project(string name) => HlslTestEnvironment.ProjectDirectory(name);

    [Fact]
    public void The_target_is_named_by_its_one_compiler_and_has_the_versions_of_the_emitter()
    {
        Target metal = MetalCompiler.Target;
        Assert.Contains(metal, CS2X.CLI.Program.Targets);
        Assert.Equal("metal", metal.Name);
        // One compiler, by the decision of the owner: Apple's compiler compiles the source to a library of Metal when the
        // shader is built, as fxc compiles HLSL. No driver compiles the source, so there is no second word.
        Assert.Equal(new[] { "metal" }, metal.Compilers);
        Assert.Equal("--compiler metal", metal.NamedBy);
        foreach (string compiler in new[] { "metal", "Metal", "METAL" })
        {
            Assert.Same(metal, BuildSelection.TargetOf(CS2X.CLI.Program.Targets, compiler));
        }
        Assert.Equal("msl", metal.Architecture);
        Assert.Equal(StandardPlace.Architecture, metal.StandardIn);
        Assert.Equal("CS2X.CoreLib.Metal", metal.CoreLibrary);
        Assert.False(metal.StartsAtMain);

        // The versions of the command line are the versions of the emitter, one for one, and each word leads to its version.
        Assert.Equal(MetalVersion.All.Select(version => version.Name).OrderBy(name => name, StringComparer.Ordinal), metal.Standards.Select(standard => standard.Name).OrderBy(name => name, StringComparer.Ordinal));
        Assert.Equal(VersionList, string.Join(", ", metal.Standards.Select(standard => metal.WordOf(standard))));
        foreach (MslStandard standard in metal.Standards.Cast<MslStandard>())
        {
            MetalVersion version = MetalCompiler.VersionOf(standard)!;
            Assert.Equal(standard.Name, version.Name);
            Assert.Equal((standard.Major, standard.Minor), (version.Major, version.Minor));
            Assert.Equal(standard.FirstMacOS, version.FirstMacOS);
            Assert.Equal(standard.VersionName, version.DisplayName);
            Assert.True(metal.TakesArchitecture(standard.Name, out LanguageStandard? named));
            Assert.Same(standard, named);
            Assert.Same(standard, LanguageStandards.Find(standard.Name));
        }
        Assert.Null(MetalCompiler.VersionOf(null));

        // Without a version: MSL 2.3, the language of the Metal of macOS 11.
        Assert.Equal("msl-2.3", metal.DefaultStandard!.Name);
        Assert.Same(MetalCompiler.DefaultStandard, metal.DefaultStandard);
        Assert.Same(metal.DefaultStandard, metal.DefaultStandardOf("metal"));
        Assert.Same(metal.DefaultStandard, metal.DefaultStandardOf(null));
        Assert.Equal(MetalVersion.Default.Name, metal.DefaultStandard.Name);
    }

    [Fact]
    public void A_version_of_Metal_takes_the_language_of_its_number_and_every_one_before_it()
    {
        Target metal = MetalCompiler.Target;
        Assert.Same(MetalCompiler.GraphicsApis, metal.GraphicsApis);
        Assert.Equal(ApiNames, string.Join(", ", metal.GraphicsApis.Select(api => api.Name)));
        Assert.Equal(MetalVersion.All.Count, metal.GraphicsApis.Count);
        for (int i = 0; i < MetalVersion.All.Count; i++)
        {
            MetalVersion version = MetalVersion.All[i];
            GraphicsApi api = metal.GraphicsApis[i];
            Assert.Equal("metal-" + version.Text, api.Name);
            Assert.Equal("metal", api.Family);
            Assert.Equal("Metal", api.FamilyDescription);
            Assert.Equal((version.Major, version.Minor), (api.Major, api.Minor));
            Assert.Equal($"Metal {version.Text} of {version.FirstSystem}", api.Description);
            Assert.True(api.Supported);
            Assert.False(api.OnlyWhenNamed);
            Assert.Equal(MetalVersion.All.Take(i + 1).Select(each => each.Name), api.Standards);

            // With the API and no version of the language it is the language the API came with, and with the
            // version and no API the Metal of the same number: the oldest that takes it.
            Assert.Equal(version.Name, metal.StandardOf(api, "metal")!.Name);
            Assert.Same(api, metal.DefaultGraphicsApiOf("metal", metal.Standards.First(standard => standard.Name == version.Name)));
            Assert.Same(api, MetalCompiler.GraphicsApiOf(new MetalEmitterOptions { Version = version }));
            Assert.Null(MetalCompiler.CannotBuild(new MetalEmitterOptions { Version = version, ApiVersion = api }));

            // The library of a stage is compiled for the oldest macOS that has the Metal of the build.
            Assert.Equal(version.FirstMacOS.ToString(), MetalToolchain.MacOSOf(api));
        }
        Assert.Equal("Metal 1.1 of OS X 10.11", metal.GraphicsApis[0].Description);
        Assert.Equal("Metal 2.2 of macOS 10.15", metal.GraphicsApis[4].Description);
        Assert.Equal("Metal 2.3 of macOS 11", metal.GraphicsApis[5].Description);
        Assert.Equal("metal-2.3", MetalCompiler.GraphicsApiOf(null).Name);

        // A version of the language that is newer than the Metal of the build is refused by the emitter as by the command line.
        string? refused = MetalCompiler.CannotBuild(new MetalEmitterOptions { Version = MetalTestEnvironment.Find("msl-2.3"), ApiVersion = metal.GraphicsApis[4] });
        Assert.NotNull(refused);
        Assert.Contains("msl-2.3", refused);
        Assert.Contains("metal-2.2", refused);
    }

    [Theory]
    [InlineData(null, null, "Simple")]
    [InlineData("msl", null, "Simple")]
    [InlineData("msl-1.1", null, "Textured")]
    [InlineData("MSL-2.3", "Metal-2.3", "Textured")]
    [InlineData("msl-2.0", "metal-4.1", "Features")]
    [InlineData(null, "metal-3.1", "Language")]
    [InlineData("msl-4.1", null, "Long")]
    public void With_source_only_the_sources_are_written_and_no_compiler_is_run(string? architecture, string? api, string project)
    {
        string output = Fresh("source-" + architecture + "-" + api);
        var arguments = new List<string> { Project(project), "-o", output, "--compiler", "metal", "--output-type", "source" };
        if (architecture != null) arguments.AddRange(new[] { "--arch", architecture });
        if (api != null) arguments.AddRange(new[] { "--target", api });
        TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.True(built.ExitCode == 0, built.Output + built.Error);
        Assert.Equal("", built.Error);

        // One file for each stage, in the order of the shaders, and nothing else: no shader has a file without its libraries.
        string[] written = built.Output.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Assert.NotEmpty(written);
        Assert.All(written, line => Assert.StartsWith("cs2x: wrote " + output + Path.DirectorySeparatorChar, line));
        Assert.All(written, line => Assert.True(line.EndsWith(".vert.metal", StringComparison.Ordinal) || line.EndsWith(".frag.metal", StringComparison.Ordinal), line));
        Assert.Equal(written.Select(line => line.Substring("cs2x: wrote ".Length)).OrderBy(file => file, StringComparer.Ordinal), Directory.GetFiles(output).OrderBy(file => file, StringComparer.Ordinal));
        Assert.All(Directory.GetFiles(output), file => Assert.StartsWith("#include <metal_stdlib>", File.ReadAllText(file)));
    }

    [Fact]
    public void A_shader_is_the_same_for_every_Mac_that_has_its_Metal_and_without_a_platform()
    {
        // The shaders are for the graphics hardware and not for the machine that builds them: the same sources without a platform and for every platform that has the Metal of the build.
        var sources = new List<string>();
        foreach (string? platform in new[] { null, "auto", "macos-11", "macos-15", "macos-27" })
        {
            string output = Fresh("platform-" + (platform ?? "none"));
            var arguments = new List<string> { Project("Simple"), "-o", output, "--compiler", "metal", "--output-type", "source" };
            if (platform != null) arguments.AddRange(new[] { "--platform", platform });
            TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(arguments.ToArray());
            Assert.True(built.ExitCode == 0, built.Output + built.Error);
            sources.Add(File.ReadAllText(Path.Combine(output, "Simple.vert.metal")) + File.ReadAllText(Path.Combine(output, "Simple.frag.metal")));
        }
        Assert.Single(sources.Distinct());
    }

    private const string NoSystem = "Without --platform a shader build is held to no system.\n";

    [Theory]
    // Metal is of the Mac: no other system has it, whatever the version.
    [InlineData(new[] { "--platform", "win-11", "--target", "metal-3.0" },
        "cs2x: option '--target metal-3.0' is not for the platform 'win-11' (Windows 11): Metal 3.0 of macOS 13 is for macOS 13 and later. No graphics API of the target metal is for win-11. " + NoSystem)]
    [InlineData(new[] { "--platform", "linux-standard-6" },
        "cs2x: the graphics API 'metal-2.3', which the build has without --target, is not for the platform 'linux-standard-6' (Linux with a standard kernel and C library, as on a PC, kernel 6 and later): " +
        "Metal 2.3 of macOS 11 is for macOS 11 and later. No graphics API of the target metal is for linux-standard-6. " + NoSystem)]
    [InlineData(new[] { "--platform", "linux-embedded-7", "--target", "metal-1.1" },
        "cs2x: option '--target metal-1.1' is not for the platform 'linux-embedded-7' (Linux on an embedded device, kernel 7 and later): Metal 1.1 of OS X 10.11 is for OS X 10.11 and later. No graphics API of the target metal is for linux-embedded-7. " + NoSystem)]
    // A Mac has the Metal of its macOS and every one before it: the message lists them.
    [InlineData(new[] { "--platform", "macos-12", "--target", "metal-3.0" },
        "cs2x: option '--target metal-3.0' is not for the platform 'macos-12' (macOS 12): Metal 3.0 of macOS 13 is for macOS 13 and later. " +
        "For macos-12, the target metal builds: metal-1.1, metal-1.2, metal-2.0, metal-2.1, metal-2.2, metal-2.3, metal-2.4. " + NoSystem)]
    [InlineData(new[] { "--platform", "macos-26", "--target", "metal-4.1", "--arch", "msl-2.3" },
        "cs2x: option '--target metal-4.1' is not for the platform 'macos-26' (macOS 26): Metal 4.1 of macOS 27 is for macOS 27 and later. " +
        "For macos-26, the target metal builds: metal-1.1, metal-1.2, metal-2.0, metal-2.1, metal-2.2, metal-2.3, metal-2.4, metal-3.0, metal-3.1, metal-3.2, metal-4.0. " + NoSystem)]
    // And so for the Metal a build has without "--target", which is the one its version of the language came with.
    [InlineData(new[] { "--platform", "macos-11", "--arch", "msl-2.4" },
        "cs2x: the graphics API 'metal-2.4', which the build has without --target, is not for the platform 'macos-11' (macOS 11): Metal 2.4 of macOS 12 is for macOS 12 and later. " +
        "For macos-11, the target metal builds: metal-1.1, metal-1.2, metal-2.0, metal-2.1, metal-2.2, metal-2.3. " + NoSystem)]
    public void A_version_of_Metal_is_refused_for_a_platform_whose_system_does_not_have_it(string[] options, string message)
    {
        string output = Fresh("api-not-on-platform");
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(new[] { Project("Simple"), "--output-type", "source", "-o", output, "--compiler", "metal" }.Concat(options).ToArray());
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal("", refused.Output);
        Assert.Equal(message, refused.Error);
        Assert.False(Directory.Exists(output));
    }

    [Theory]
    // Every Mac of the platforms has the Metal of OS X 10.11 to macOS 11, and each later Metal from its macOS on.
    [InlineData("macos-11", "metal-1.1")]
    [InlineData("macos-11", "metal-2.3")]
    [InlineData("macos-12", "metal-2.4")]
    [InlineData("macos-13", "metal-3.0")]
    [InlineData("macos-14", "metal-3.1")]
    [InlineData("macos-15", "metal-3.2")]
    [InlineData("macos-26", "metal-4.0")]
    [InlineData("macos-27", "metal-4.1")]
    [InlineData("macos-27", "metal-1.1")]
    public void A_shader_is_written_for_a_Mac_that_has_its_Metal(string platform, string api)
    {
        string output = Fresh("on-" + platform + "-" + api);
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(Project("Simple"), "--output-type", "source", "-q", "-o", output, "--compiler", "metal", "--platform", platform, "--target", api);
        Assert.True(written.ExitCode == 0, written.Output + written.Error);
        Assert.Equal("", written.Error);
        Assert.True(File.Exists(Path.Combine(output, "Simple.frag.metal")));
    }

    [Fact]
    public void Every_version_of_Metal_says_which_Macs_have_it()
    {
        Target metal = MetalCompiler.Target;
        static string[] On(Target target, GraphicsApi api) => PlatformCatalog.All.Where(platform => target.Supports(platform) && api.IsOn(platform)).Select(platform => platform.Name).Distinct().ToArray();
        string[] mac = PlatformCatalog.Names.Where(name => name.StartsWith("macos-", StringComparison.Ordinal)).ToArray();
        Assert.Equal(new[] { "macos-11", "macos-12", "macos-13", "macos-14", "macos-15", "macos-26", "macos-27" }, mac);

        // The first platform of a Mac that has each Metal: the macOS the version came with, and macOS 11 for the ones that are older than every platform.
        var first = new Dictionary<string, string>
        {
            ["metal-1.1"] = "macos-11", ["metal-1.2"] = "macos-11", ["metal-2.0"] = "macos-11", ["metal-2.1"] = "macos-11", ["metal-2.2"] = "macos-11", ["metal-2.3"] = "macos-11",
            ["metal-2.4"] = "macos-12", ["metal-3.0"] = "macos-13", ["metal-3.1"] = "macos-14", ["metal-3.2"] = "macos-15", ["metal-4.0"] = "macos-26", ["metal-4.1"] = "macos-27"
        };
        Assert.Equal(first.Keys, metal.GraphicsApis.Select(api => api.Name));
        foreach (GraphicsApi api in metal.GraphicsApis)
        {
            // One system, a Mac from one macOS on, which is the one the table of versions names.
            ApiSystem system = Assert.Single(api.Systems);
            Assert.Equal(OperatingSystemFamily.MacOS, system.Family);
            MetalVersion version = MetalVersion.All.Single(each => each.Major == api.Major && each.Minor == api.Minor);
            Assert.Equal(version.FirstMacOS, system.From);
            Assert.Equal(version.FirstSystem + " and later", api.SystemsDescription);
            Assert.Equal(mac.SkipWhile(name => name != first[api.Name]), On(metal, api));
        }
        Assert.Equal("OS X 10.11 and later", metal.GraphicsApis[0].SystemsDescription);
        Assert.Equal("macOS 27 and later", metal.GraphicsApis[^1].SystemsDescription);
    }

    private const string WithExtensions = "The targets with extensions are: hlsl (--compiler fxc or dxc) with ";

    [Theory]
    [InlineData("metal-wide-textures")]
    [InlineData("vulkan-double")]
    [InlineData("gles-while-loop")]
    [InlineData("")]
    public void The_target_has_no_extensions_and_one_that_is_named_is_refused(string name)
    {
        // No part of the language is left off until it is named, so there is no name to give: an extension of another target is refused the same way.
        Assert.Empty(MetalCompiler.Target.Extensions);
        string output = Fresh("extension");
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Project("Simple"), "--output-type", "source", "-o", output, "--compiler", "metal", "--target-extension", name);
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal("", refused.Output);
        Assert.StartsWith($"cs2x: option '--target-extension{(name.Length > 0 ? " " + name : "")}' is not for the target 'metal', which has no extensions. " + WithExtensions, refused.Error);
        Assert.False(Directory.Exists(output));
    }

    [Fact]
    public void Without_the_compiler_a_build_writes_the_sources_and_ends_with_an_error()
    {
        Assert.SkipWhen(MetalToolchain.Find() != null, "This machine has the compiler of the Metal Shading Language, so a build finds it.");
        string output = Fresh("no-compiler");
        TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(Project("Simple"), "-o", output, "--compiler", "metal");
        Assert.Equal(3, built.ExitCode);
        string vertex = Path.Combine(output, "Simple.vert.metal");
        string pixel = Path.Combine(output, "Simple.frag.metal");
        Assert.Equal($"cs2x: wrote {vertex}\ncs2x: wrote {pixel}\n", built.Output);
        Assert.Equal("CS2X: error CS2X9503: " + MetalToolchain.Missing + "\ncs2x: the sources of the shaders were written and their stages could not be compiled here, so no shader has a file. With --output-type source a build writes the sources alone.\n", built.Error);
        Assert.Contains("With --output-type source the sources are written and no compiler is run.", MetalToolchain.Missing);
        Assert.Contains(MetalToolchain.MetalVariable, MetalToolchain.Missing);
        Assert.False(File.Exists(Path.Combine(output, "Simple.shader")));
    }

    [Theory]
    [InlineData(null, null, "2.3", "2.3", "macos-metal2.3")]
    [InlineData("msl-1.1", null, "1.1", "1.1", "macos-metal1.1")]
    [InlineData("msl-2.0", "metal-3.0", "2.0", "3.0", "macos-metal2.0")]
    [InlineData(null, "metal-3.1", "3.1", "3.1", "metal3.1")]
    [InlineData("msl-4.0", null, "4.0", "4.0", "metal4.0")]
    public void The_compiler_builds_a_shader_into_one_file_with_the_library_of_each_stage(string? architecture, string? api, string language, string metalVersion, string profile)
    {
        MetalTestEnvironment.Toolchain(MetalTestEnvironment.Find("msl-" + language));
        string output = Fresh("built-" + architecture + "-" + api);
        var arguments = new List<string> { Project("Textured"), "-o", output, "--compiler", "metal" };
        if (architecture != null) arguments.AddRange(new[] { "--arch", architecture });
        if (api != null) arguments.AddRange(new[] { "--target", api });
        TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.True(built.ExitCode == 0, built.Output + built.Error);
        Assert.Equal("", built.Error);
        string vertex = Path.Combine(output, "Textured.vert.metal");
        string pixel = Path.Combine(output, "Textured.frag.metal");
        string file = Path.Combine(output, "Textured.shader");
        Assert.Equal($"cs2x: wrote {vertex}\ncs2x: wrote {pixel}\ncs2x: built {file}\n", built.Output);

        // The file of the shader names Metal with its version, and the program of a stage is its library: the compiled stage, never its source.
        ShaderBinary shader = ShaderBinaryReader.Read(file);
        Assert.Equal(ShaderApi.Metal, shader.Metadata.Api);
        Assert.Equal(metalVersion, shader.Metadata.ApiMajor + "." + shader.Metadata.ApiMinor);
        Assert.Equal("msl", shader.Metadata.Language);
        Assert.Equal(language, shader.Metadata.LanguageVersion);
        foreach (ShaderStage stage in new[] { ShaderStage.Vertex, ShaderStage.Pixel })
        {
            Assert.True(shader.TryGetProgram(stage, out byte[] code));
            Assert.Equal("MTLB", System.Text.Encoding.ASCII.GetString(code, 0, 4));
            Assert.True(shader.Metadata.TryGetStage(stage, out ShaderStageInfo info));
            Assert.Equal(profile, info.Profile);
            Assert.Equal(language, info.LanguageVersion);
            Assert.Equal(stage == ShaderStage.Vertex ? "vertex_main" : "fragment_main", info.EntryPoint);
        }
        // Nothing of the build is left beside the sources and the shader.
        Assert.Equal(new[] { file, pixel, vertex }.OrderBy(each => each, StringComparer.Ordinal), Directory.GetFiles(output).OrderBy(each => each, StringComparer.Ordinal));
    }

    [Theory]
    // MSL 1.0 is the language of the first Metal of iOS.
    [InlineData("msl-1.0", null, "cs2x: unknown architecture 'msl-1.0' (--arch) of the target metal. MSL 1.0 is the language of the first Metal of iOS, and no Mac has it: Metal came to the Mac with MSL 1.1 (OS X 10.11), and CS2X has no platform of iOS. " + OwnArchitecture)]
    [InlineData("MSL-9.9", null, "cs2x: unknown architecture 'MSL-9.9' (--arch) of the target metal. " + OwnArchitecture)]
    [InlineData("msl-23", "metal-2.3", "cs2x: unknown architecture 'msl-23' (--arch) of the target metal. " + OwnArchitecture)]
    // An API is named with its version.
    [InlineData(null, "metal", "cs2x: graphics API 'metal' (--target) has no version: --target names Metal in one of its versions, which says what the shaders may be written in. The versions are: " + ApiNames + ".")]
    [InlineData("msl-2.3", "METAL", "cs2x: graphics API 'metal' (--target) has no version: --target names Metal in one of its versions, which says what the shaders may be written in. The versions are: " + ApiNames + ".")]
    [InlineData(null, "metal-1.0", "cs2x: unknown graphics API 'metal-1.0' (--target). " + ApiList)]
    [InlineData(null, "metal-9.9", "cs2x: unknown graphics API 'metal-9.9' (--target). " + ApiList)]
    [InlineData(null, "msl-2.3", "cs2x: unknown graphics API 'msl-2.3' (--target). " + ApiList)]
    // The version of the API says which versions of the language it takes.
    [InlineData("msl-2.3", "METAL-2.2", "cs2x: option '--arch msl-2.3' does not go with '--target metal-2.2': Metal 2.2 of macOS 10.15 takes msl-1.1, msl-1.2, msl-2.0, msl-2.1 and msl-2.2. msl-2.3 is for metal-2.3, metal-2.4, metal-3.0, metal-3.1, metal-3.2, metal-4.0 and metal-4.1.")]
    [InlineData("msl-4.1", "metal-4.0", "cs2x: option '--arch msl-4.1' does not go with '--target metal-4.0': Metal 4.0 of macOS 26 takes msl-1.1, msl-1.2, msl-2.0, msl-2.1, msl-2.2, msl-2.3, msl-2.4, msl-3.0, msl-3.1, msl-3.2 and msl-4.0. msl-4.1 is for metal-4.1.")]
    [InlineData("msl-1.2", "metal-1.1", "cs2x: option '--arch msl-1.2' does not go with '--target metal-1.1': Metal 1.1 of OS X 10.11 takes msl-1.1. msl-1.2 is for metal-1.2, metal-2.0, metal-2.1, metal-2.2, metal-2.3, metal-2.4, metal-3.0, metal-3.1, metal-3.2, metal-4.0 and metal-4.1.")]
    // The APIs of the other shader targets, each with the compilers that compile for it.
    [InlineData(null, "opengl-3.3", "cs2x: graphics API 'opengl-3.3' (--target), which is OpenGL 3.3, is not one the target metal is compiled for: the target glsl is (--compiler driver or glslc). " + ApiList)]
    [InlineData(null, "gles", "cs2x: graphics API 'gles' (--target), which is OpenGL ES, is not one the target metal is compiled for: the target glsl is (--compiler driver or glslc). " + ApiList)]
    [InlineData("msl-2.3", "d3d-11", "cs2x: graphics API 'd3d-11' (--target), which is Direct3D 11, is not one the target metal is compiled for: the target hlsl is (--compiler fxc or dxc). " + ApiList)]
    [InlineData(null, "vulkan-1.0", "cs2x: graphics API 'vulkan-1.0' (--target), which is Vulkan 1.0, is not one the target metal is compiled for: the targets hlsl (--compiler fxc or dxc) and glsl (--compiler driver or glslc) are. " + ApiList)]
    [InlineData(null, "vulkan", "cs2x: graphics API 'vulkan' (--target), which is Vulkan, is not one the target metal is compiled for: the targets hlsl (--compiler fxc or dxc) and glsl (--compiler driver or glslc) are. " + ApiList)]
    // The architecture of another shader target, a processor and none.
    [InlineData("glsl-3.30", null, "cs2x: option '--arch glsl-3.30' is for the target glsl (--compiler driver or glslc), not for the target 'metal'. ")]
    [InlineData("hlsl", null, "cs2x: option '--arch hlsl' is for the target hlsl (--compiler fxc or dxc), not for the target 'metal'. ")]
    [InlineData("x64", null, "cs2x: option '--arch x64' is not for the target 'metal': a shader is made for graphics hardware that runs Metal, not for a processor. " + OwnArchitecture)]
    [InlineData("arm64", "metal-2.3", "cs2x: option '--arch arm64' is not for the target 'metal': a shader is made for graphics hardware that runs Metal, not for a processor. " + OwnArchitecture)]
    [InlineData("none", null, "cs2x: option '--arch none' is not for the target 'metal': a shader is made for graphics hardware that runs Metal, not for a processor. " + OwnArchitecture)]
    // The name of the API is no architecture.
    [InlineData("metal-2.3", null, "cs2x: unknown processor 'metal-2.3' (--arch). ")]
    public void A_command_line_that_does_not_fit_is_refused_with_what_does(string? architecture, string? api, string message)
    {
        string output = Fresh("refused");
        var arguments = new List<string> { Project("Simple"), "-o", output, "--compiler", "metal" };
        if (architecture != null) arguments.AddRange(new[] { "--arch", architecture });
        if (api != null) arguments.AddRange(new[] { "--target", api });
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal("", refused.Output);
        if (message.EndsWith(' ')) Assert.StartsWith(message, refused.Error);
        else Assert.Equal(message + "\n", refused.Error);
        // A word of "--arch" that is none of this target is answered with what every target has, the target metal included.
        if (message.EndsWith(' ')) Assert.EndsWith("The target metal has msl, or one version of it (" + VersionList + ").\n", refused.Error);
        Assert.False(Directory.Exists(output));
    }

    [Theory]
    [InlineData("driver", "glsl-3.30", "metal-2.3", "cs2x: graphics API 'metal-2.3' (--target), which is Metal 2.3 of macOS 11, is not one the target glsl is compiled for: the target metal is (--compiler metal). ")]
    [InlineData("glslc", null, "metal", "cs2x: graphics API 'metal' (--target), which is Metal, is not one the target glsl is compiled for: the target metal is (--compiler metal). ")]
    [InlineData("fxc", "hlsl-5.0", "metal-4.1", "cs2x: graphics API 'metal-4.1' (--target), which is Metal 4.1 of macOS 27, is not one the target hlsl is compiled for: the target metal is (--compiler metal). ")]
    [InlineData("dxc", null, "METAL", "cs2x: graphics API 'metal' (--target), which is Metal, is not one the target hlsl is compiled for: the target metal is (--compiler metal). ")]
    [InlineData("driver", "msl-2.3", null, "cs2x: option '--arch msl-2.3' is for the target metal (--compiler metal), not for the target 'glsl'. ")]
    [InlineData("fxc", "msl", null, "cs2x: option '--arch msl' is for the target metal (--compiler metal), not for the target 'hlsl'. ")]
    [InlineData("javac", "msl-4.1", null, "cs2x: option '--arch msl-4.1' is for the target metal (--compiler metal), not for the target 'java'. ")]
    [InlineData(null, "MSL", null, "cs2x: option '--arch MSL' is for the target metal (--compiler metal), not for the target 'c'. ")]
    public void Metal_with_the_compiler_of_another_target_names_the_compiler_of_Metal(string? compiler, string? architecture, string? api, string start)
    {
        string output = Fresh("other-compiler");
        var arguments = new List<string> { Project("Simple"), "-o", output };
        if (compiler != null) arguments.AddRange(new[] { "--compiler", compiler });
        if (architecture != null) arguments.AddRange(new[] { "--arch", architecture });
        if (api != null) arguments.AddRange(new[] { "--target", api });
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal("", refused.Output);
        Assert.StartsWith(start, refused.Error);
        Assert.False(Directory.Exists(output));
    }

    [Theory]
    // The target has one compiler, and its name has no second part: not the version of the language, which is the
    // architecture, and no other word. A word of that shape is refused as it is for every target (fxc-hlsl-5.0, glslc-4.50).
    [InlineData("metal-2.3")]
    [InlineData("metal-driver")]
    [InlineData("METAL-Driver")]
    [InlineData("metal-offline")]
    [InlineData("metal-9")]
    public void A_word_behind_the_name_of_the_compiler_is_refused_as_for_every_target(string compiler)
    {
        string output = Fresh("compiler-word");
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Project("Simple"), "-o", output, "--compiler", compiler);
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal("", refused.Output);
        Assert.Equal($"cs2x: compiler '{compiler}' is not for target 'metal': {CompilerWords}\n", refused.Error);
        Assert.False(Directory.Exists(output));

        // The same form as for the compilers of the other shader targets: no word of its own, and no message of its own.
        TestEnvironment.CommandLineResult other = TestEnvironment.CommandLine(Project("Simple"), "-o", output, "--compiler", "glslc-9");
        Assert.StartsWith("cs2x: compiler 'glslc-9' is not for target 'glsl': ", other.Error);
        Assert.DoesNotContain("driver", refused.Error.Substring("cs2x: compiler '".Length + compiler.Length));
    }

    [Theory]
    [InlineData("msl")]
    [InlineData("metallib")]
    [InlineData("xcrun")]
    [InlineData("apple")]
    public void A_word_that_is_no_compiler_is_refused_with_the_compilers_there_are(string compiler)
    {
        string output = Fresh("no-compiler-word");
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Project("Simple"), "-o", output, "--compiler", compiler);
        Assert.Equal(2, refused.ExitCode);
        Assert.StartsWith($"cs2x: unknown compiler '{compiler}' (--compiler). The compilers are: ", refused.Error);
        Assert.Contains("; driver, glslc (the target glsl); metal (the target metal); and auto, the compiler found for the platform.", refused.Error);
        Assert.False(Directory.Exists(output));
    }

    [Theory]
    [InlineData("--run", null, "a shader is not a program that runs by itself: graphics hardware runs it when a program draws with it")]
    [InlineData("--gc", "portable", "a shader allocates nothing, so it has no garbage collector")]
    [InlineData("--multi-file", null, "a shader is always one file of the Metal Shading Language for each of its stages")]
    [InlineData("--collections", "memory", "a shader has no collections")]
    [InlineData("--optimization-level", "3", "the compiler of the Metal Shading Language optimizes a shader as it always does")]
    [InlineData("--no-simd", null, "the vectors of a shader are the ones of the Metal Shading Language, which the graphics hardware computes")]
    [InlineData("--no-try-catch", null, "a shader has no exceptions, so there is no try and catch to leave out")]
    [InlineData("--null-checks", null, "a shader has no exceptions and no references, so there is nothing such a check could report")]
    [InlineData("--thread-emulation", null, "a shader has no threads")]
    public void An_option_a_shader_has_no_use_for_is_refused(string option, string? value, string reason)
    {
        string output = Fresh("option");
        var arguments = new List<string> { Project("Simple"), "-o", output, "--compiler", "metal", option };
        if (value != null) arguments.Add(value);
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal($"cs2x: option '{option}' is not for target 'metal': {reason}.\n", refused.Error);
        Assert.False(Directory.Exists(output));
    }

    [Theory]
    [InlineData("--arch-vs")]
    [InlineData("--arch-ps")]
    public void The_stages_of_a_shader_of_Metal_have_one_version(string option)
    {
        string output = Fresh("stage-version");
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Project("Simple"), "-o", output, "--compiler", "metal", option, "msl-2.3");
        Assert.Equal(2, refused.ExitCode);
        Assert.StartsWith($"cs2x: option '{option}' is not for the target 'metal': it names the version of HLSL of the vertex functions (--arch-vs) or of the pixel functions (--arch-ps) alone", refused.Error);
        Assert.False(Directory.Exists(output));
    }

    [Fact]
    public void A_version_of_the_language_is_no_platform()
    {
        string output = Fresh("platform");
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Project("Simple"), "-o", output, "--compiler", "metal", "--platform", "msl-2.3");
        Assert.Equal(2, refused.ExitCode);
        Assert.StartsWith("cs2x: 'msl-2.3' is not a platform: for the target metal it is given as --arch msl-2.3. --platform names what the program runs on, a system or a host; the platforms are: ", refused.Error);
        Assert.False(Directory.Exists(output));
    }

    [Fact]
    public void An_error_of_a_shader_is_an_error_of_the_command_line()
    {
        // What a version does not have: the project is not written, and the exit code is the one of an error in the C#.
        string output = Fresh("diagnostics");
        TestEnvironment.CommandLineResult failed = TestEnvironment.CommandLine(Project("MetalDiagnostics/Versions"), "-o", output, "--compiler", "metal", "--arch", "msl-2.0", "--output-type", "source");
        Assert.Equal(1, failed.ExitCode);
        Assert.Equal("", failed.Output);
        Assert.Contains("CS2X1054", failed.Error);
        Assert.Contains("'long' needs MSL 2.3 (before it the integers of a shader are int and uint, of 32 bits), and the shaders are built for MSL 2.0", failed.Error);
        Assert.Contains("CS2X1055", failed.Error);
        Assert.EndsWith(" error(s). No source of the Metal Shading Language was generated.\n", failed.Error);
        Assert.False(Directory.Exists(output) && Directory.EnumerateFiles(output).Any());

        // A project without a shader to write.
        failed = TestEnvironment.CommandLine(Project("Unmarked"), "-o", output, "--compiler", "metal", "--output-type", "source");
        Assert.Equal(1, failed.ExitCode);
        Assert.Contains("CS2X9501", failed.Error);
        Assert.Contains("has no shader to write", failed.Error);
    }

    [Fact]
    public void The_lists_of_the_command_line_have_the_target_and_its_compiler()
    {
        TestEnvironment.CommandLineResult targets = TestEnvironment.CommandLine("targets");
        Assert.Equal(0, targets.ExitCode);
        string line = targets.Output.Split('\n').Single(each => each.StartsWith("metal ", StringComparison.Ordinal));
        Assert.StartsWith("metal         Metal Shading Language source: the shaders of a project, each as one file for its vertex and one for its pixel function, built into one binary file with the metadata of the shader and, for each stage, the Metal library Apple's compiler made of it; for native platforms (an operating system on a CPU)", line);
        Assert.EndsWith("; architecture (--arch): msl; named by: --compiler metal; graphics APIs (--target): " + ApiNames + "; versions (--arch): " + VersionList, line);
        Assert.Contains("\nFor the target metal, --arch msl, and no --arch, is msl-2.3 (MSL 2.3: Metal 2.3, macOS 11, and what a shader for Metal is written in that names no version: the first with long and ulong).\n", targets.Output);
        // The table of what goes with what, and what a command line has without the option.
        Assert.Contains("\nFor the target metal, --target names the graphics API the shaders are compiled for, always with its version, which says what --arch it takes:\n  --target metal-1.1    Metal 1.1 of OS X 10.11: msl-1.1; without --arch: msl-1.1\n  --target metal-1.2    Metal 1.2 of macOS 10.12: msl-1.1, msl-1.2; without --arch: msl-1.2\n", targets.Output);
        Assert.Contains("\n  --target metal-2.3    Metal 2.3 of macOS 11: msl-1.1, msl-1.2, msl-2.0, msl-2.1, msl-2.2, msl-2.3; without --arch: msl-2.3\n", targets.Output);
        Assert.Contains("\n  --target metal-4.1    Metal 4.1 of macOS 27: msl-1.1, msl-1.2, msl-2.0, msl-2.1, msl-2.2, msl-2.3, msl-2.4, msl-3.0, msl-3.1, msl-3.2, msl-4.0, msl-4.1; without --arch: msl-4.1\n", targets.Output);
        Assert.Contains("\nFor the target metal, no --target is the oldest graphics API that takes the version of the language: --target metal-2.3 (Metal 2.3 of macOS 11) for msl-2.3.\n", targets.Output);
        // One compiler: nothing says which compiler is of which API.
        Assert.DoesNotContain("For the target metal, each compiler", targets.Output);

        TestEnvironment.CommandLineResult toolchains = TestEnvironment.CommandLine("toolchains");
        Assert.Equal(0, toolchains.ExitCode);
        string metal = toolchains.Output.Split('\n').Single(each => each.StartsWith("metal: ", StringComparison.Ordinal));
        if (MetalToolchain.Find() is MetalToolchain found)
        {
            Assert.StartsWith("metal: " + found.Description + " (", metal);
            Assert.EndsWith("); compiles the target metal, each stage into a library of Metal", metal);
        }
        else
        {
            Assert.Equal("metal: not found. " + MetalToolchain.Missing, metal);
        }

        TestEnvironment.CommandLineResult help = TestEnvironment.CommandLine("--help");
        Assert.Contains("HLSL, GLSL or the Metal Shading Language), which the compiler names, for a platform\n", help.Output);
        Assert.Contains(" metal: source of the Metal Shading Language, the\n", help.Output);
        Assert.Contains(" metal is Apple's compiler of the\n                             language, the one compiler of the target: with\n                             metallib it compiles each stage into a library when\n                             the shader is built, as fxc compiles HLSL, and no\n                             driver compiles the source.", help.Output);
        Assert.Contains(" metal-4.0, metal-4.1 (each msl-1.1 to the MSL of its\n", help.Output);
        Assert.Contains(" For the target metal it is msl on every platform, which\n", help.Output);
        Assert.Contains(" There is no msl-1.0: it is the language\n                             of the first Metal of iOS, which no Mac has.", help.Output);
        Assert.Contains(" the .vert.metal and\n                             .frag.metal files), and the compiler is not run.\n", help.Output);
        foreach (MetalVersion version in MetalVersion.All) Assert.Matches("[ (]" + System.Text.RegularExpressions.Regex.Escape(version.Name) + "[ ,:)\n]", help.Output);
        Assert.DoesNotContain("metal-driver", help.Output + targets.Output + toolchains.Output);
    }
}

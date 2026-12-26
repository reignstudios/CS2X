using System.Text;
using CS2X.Core.Targets;
using CS2X.Emitter.GLSL;
using CS2X.Emitter.HLSL;
using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The command line of the GLSL target: the compiler names the target and its graphics API
/// ("--compiler driver" is GLSL for OpenGL, "--compiler glslc" GLSL for Vulkan), the
/// architecture is the version ("--arch glsl-3.30", "--arch glsl-es-3.00"), and "--target"
/// may name the API the compiler has ("--target opengl", "--target vulkan").
///
/// A build for OpenGL needs nothing on the machine, since the driver compiles when a program
/// runs; a build for Vulkan needs glslc and reports as skipped without it.
/// </summary>
public sealed class GlslCommandLineTests
{
    private const string VersionList = "glsl-4.60, glsl-4.50, glsl-4.40, glsl-4.30, glsl-4.20, glsl-4.10, glsl-4.00, glsl-3.30, glsl-1.50, glsl-1.40, glsl-1.30, glsl-1.20, glsl-1.10, glsl-es-3.20, glsl-es-3.10, glsl-es-3.00, glsl-es-1.00";
    private const string OwnArchitecture = "Its architecture is --arch glsl, which is also what it has without the option and is glsl-3.30 (glsl-4.50 with --compiler glslc), or one version of it: " + VersionList + ".";
    private const string ApiList = "The graphics APIs of the target glsl are: opengl (OpenGL, with --compiler driver), vulkan (Vulkan, with --compiler glslc); without the option it is the one of the compiler.";

    private static string Fresh(string name)
    {
        string output = Path.Combine(GlslTestEnvironment.ArtifactsDirectory, "cli-" + name);
        if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
        return output;
    }

    private static string Project(string name) => HlslTestEnvironment.ProjectDirectory(name);

    [Fact]
    public void The_target_is_named_by_its_two_compilers_and_has_the_versions_of_the_emitter()
    {
        Target glsl = GlslCompiler.Target;
        Assert.Contains(glsl, CS2X.CLI.Program.Targets);
        Assert.Equal("glsl", glsl.Name);
        Assert.Equal(new[] { "driver", "glslc" }, glsl.Compilers);
        foreach (string compiler in new[] { "driver", "glslc", "Driver", "GLSLC" })
        {
            Assert.Same(glsl, BuildSelection.TargetOf(CS2X.CLI.Program.Targets, compiler));
        }
        Assert.Equal("glsl", glsl.Architecture);
        Assert.Equal(StandardPlace.Architecture, glsl.StandardIn);
        Assert.Equal("CS2X.CoreLib.GLSL", glsl.CoreLibrary);
        Assert.False(glsl.StartsAtMain);

        // The versions of the command line are the versions of the emitter, one for one, and each word leads to its version.
        Assert.Equal(GlslVersion.All.Select(version => version.Name).OrderBy(name => name, StringComparer.Ordinal), glsl.Standards.Select(standard => standard.Name).OrderBy(name => name, StringComparer.Ordinal));
        Assert.Equal(VersionList, string.Join(", ", glsl.Standards.Select(standard => glsl.WordOf(standard))));
        foreach (GlslStandard standard in glsl.Standards.Cast<GlslStandard>())
        {
            GlslVersion version = GlslCompiler.VersionOf(standard)!;
            Assert.Equal(standard.Name, version.Name);
            Assert.Equal(standard.Es, version.Es);
            Assert.Equal(standard.Major * 100 + standard.Minor, version.Number);
            Assert.Equal(standard.VersionName, version.DisplayName);
            Assert.True(glsl.TakesArchitecture(standard.Name, out LanguageStandard? named));
            Assert.Same(standard, named);
            Assert.Same(standard, LanguageStandards.Find(standard.Name));
        }
        Assert.Null(GlslCompiler.VersionOf(null));

        // Without a version: GLSL 3.30, and GLSL 4.50 for the compiler of Vulkan.
        Assert.Equal("glsl-3.30", glsl.DefaultStandard!.Name);
        Assert.Same(GlslCompiler.DefaultStandard, glsl.DefaultStandard);
        Assert.Same(glsl.DefaultStandard, glsl.DefaultStandardOf("driver"));
        Assert.Same(glsl.DefaultStandard, glsl.DefaultStandardOf(null));
        Assert.Equal("glsl-4.50", glsl.DefaultStandardOf("glslc")!.Name);
        Assert.Equal(GlslVersion.Default.Name, glsl.DefaultStandard.Name);
        Assert.Equal(GlslVersion.DefaultForVulkan.Name, glsl.DefaultStandardOf("glslc")!.Name);
    }

    [Fact]
    public void Each_compiler_is_of_one_graphics_API()
    {
        Target glsl = GlslCompiler.Target;
        Assert.Equal(new[] { ("opengl", "OpenGL", true), ("vulkan", "Vulkan", true), ("d3d", "Direct3D", false) }, glsl.GraphicsApis.Select(api => (api.Name, api.Description, api.Supported)));
        Assert.Equal("opengl", glsl.DefaultGraphicsApiOf("driver")!.Name);
        Assert.Equal("vulkan", glsl.DefaultGraphicsApiOf("glslc")!.Name);
        Assert.Equal(ShaderApi.OpenGL, GlslCompiler.ApiOf(null, "driver"));
        Assert.Equal(ShaderApi.Vulkan, GlslCompiler.ApiOf(null, "glslc"));
        Assert.Equal(ShaderApi.OpenGL, GlslCompiler.ApiOf(null));

        GraphicsApi? api = BuildSelection.ResolveGraphicsApi(glsl, CS2X.CLI.Program.Targets, null, "glslc", out string? error);
        Assert.Null(error);
        Assert.Equal("vulkan", api!.Name);
        api = BuildSelection.ResolveGraphicsApi(glsl, CS2X.CLI.Program.Targets, "OpenGL", "driver", out error);
        Assert.Null(error);
        Assert.Equal("opengl", api!.Name);
        Assert.Equal(ShaderApi.OpenGL, GlslCompiler.ApiOf(api, "driver"));
        Assert.Null(BuildSelection.ResolveGraphicsApi(glsl, CS2X.CLI.Program.Targets, "opengl", "glslc", out error));
        Assert.Equal("--compiler glslc compiles the target glsl for Vulkan (--target vulkan), not for OpenGL: for OpenGL it is --compiler driver --target opengl. " + ApiList, error);

        // The HLSL target has no compiler that is tied to an API: its compilers and the option are apart.
        Assert.Empty(HlslCompiler.Target.CompilerGraphicsApis);
        Assert.Equal("d3d", HlslCompiler.Target.DefaultGraphicsApiOf("dxc")!.Name);
    }

    [Theory]
    [InlineData("glsl-3.30", "330 core", "glsl", "3.30")]
    [InlineData("glsl-4.10", "410 core", "glsl", "4.10")]
    [InlineData("glsl-4.60", "460 core", "glsl", "4.60")]
    [InlineData("glsl-es-3.00", "300 es", "glsl-es", "3.00")]
    [InlineData("glsl-es-3.20", "320 es", "glsl-es", "3.20")]
    public void The_driver_is_the_compiler_of_a_shader_for_OpenGL(string architecture, string profile, string language, string languageVersion)
    {
        // The command line the owner asked for: a system as the platform, also for GLSL ES, which the drivers of desktop systems compile too.
        string output = Fresh("opengl-" + architecture);
        TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(Project("Textured"), "-o", output, "--platform", "win-11", "--compiler", "driver", "--arch", architecture, "--target", "opengl");
        Assert.True(built.ExitCode == 0, built.Output + built.Error);
        Assert.Equal("", built.Error);
        string vertex = Path.Combine(output, "Textured.vert");
        string pixel = Path.Combine(output, "Textured.frag");
        string file = Path.Combine(output, "Textured.shader");
        Assert.Equal($"cs2x: wrote {vertex}\ncs2x: wrote {pixel}\ncs2x: built {file}\n", built.Output);

        Assert.StartsWith("#version " + profile + "\n", File.ReadAllText(vertex).Replace("\r\n", "\n"));
        Assert.StartsWith("#version " + profile + "\n", File.ReadAllText(pixel).Replace("\r\n", "\n"));

        // The file of the shader names OpenGL, and the program of a stage is its GLSL: the driver compiles it when a program runs.
        ShaderBinary shader = ShaderBinaryReader.Read(file);
        Assert.Equal(ShaderApi.OpenGL, shader.Metadata.Api);
        Assert.Equal(language, shader.Metadata.Language);
        Assert.Equal(languageVersion, shader.Metadata.LanguageVersion);
        Assert.True(shader.TryGetProgram(ShaderStage.Vertex, out byte[] vertexCode));
        Assert.True(shader.TryGetProgram(ShaderStage.Pixel, out byte[] pixelCode));
        Assert.Equal(File.ReadAllText(vertex), new UTF8Encoding(false).GetString(vertexCode));
        Assert.Equal(File.ReadAllText(pixel), new UTF8Encoding(false).GetString(pixelCode));
        Assert.True(shader.Metadata.TryGetStage(ShaderStage.Vertex, out ShaderStageInfo stage));
        Assert.Equal(profile, stage.Profile);
    }

    [Theory]
    [InlineData("glsl-4.50", "450 core")]
    [InlineData("glsl-4.20", "420 core")]
    [InlineData("glsl-es-3.10", "310 es")]
    public void Glslc_is_the_compiler_of_a_shader_for_Vulkan(string architecture, string profile)
    {
        GlslTestEnvironment.SkipWithoutGlslc();
        string output = Fresh("vulkan-" + architecture);
        TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(Project("Textured"), "-o", output, "--platform", "win-11", "--compiler", "glslc", "--arch", architecture, "--target", "vulkan");
        Assert.True(built.ExitCode == 0, built.Output + built.Error);
        Assert.Equal("", built.Error);
        string file = Path.Combine(output, "Textured.shader");
        Assert.EndsWith($"cs2x: built {file}\n", built.Output);
        Assert.StartsWith("#version " + profile + "\n", File.ReadAllText(Path.Combine(output, "Textured.vert")).Replace("\r\n", "\n"));

        ShaderBinary shader = ShaderBinaryReader.Read(file);
        Assert.Equal(ShaderApi.Vulkan, shader.Metadata.Api);
        Assert.All(shader.Metadata.Textures, texture => Assert.Equal(0, texture.Set));
        foreach (ShaderStage stage in new[] { ShaderStage.Vertex, ShaderStage.Pixel })
        {
            Assert.True(shader.TryGetProgram(stage, out byte[] code));
            Assert.Equal(0x07230203u, BitConverter.ToUInt32(code, 0)); // a SPIR-V module
        }
    }

    [Fact]
    public void Without_the_options_a_shader_has_the_API_and_the_version_of_its_compiler()
    {
        // The driver: OpenGL, GLSL 3.30. "--arch glsl" says the same, and so does "--target opengl" alone.
        foreach (string[] more in new[] { Array.Empty<string>(), new[] { "--arch", "glsl" }, new[] { "--target", "opengl" }, new[] { "--platform", "linux-embedded-7" } })
        {
            string output = Fresh("driver-default-" + string.Join("", more).Replace("-", ""));
            TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(new[] { Project("Simple"), "-o", output, "--compiler", "driver", "-q" }.Concat(more).ToArray());
            Assert.True(built.ExitCode == 0, built.Output + built.Error);
            Assert.Equal("", built.Output);
            ShaderBinary shader = ShaderBinaryReader.Read(Path.Combine(output, "Simple.shader"));
            Assert.Equal(ShaderApi.OpenGL, shader.Metadata.Api);
            Assert.Equal("3.30", shader.Metadata.LanguageVersion);
        }

        // glslc: Vulkan, GLSL 4.50. The GLSL is written without the compiler, so this half needs no glslc.
        foreach (string[] more in new[] { Array.Empty<string>(), new[] { "--arch", "glsl" }, new[] { "--target", "vulkan" } })
        {
            string output = Fresh("glslc-default-" + string.Join("", more).Replace("-", ""));
            TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(new[] { Project("Textured"), "-o", output, "--compiler", "glslc", "--source-only" }.Concat(more).ToArray());
            Assert.True(written.ExitCode == 0, written.Output + written.Error);
            string pixel = Path.Combine(output, "Textured.frag");
            Assert.Equal($"cs2x: wrote {Path.Combine(output, "Textured.vert")}\ncs2x: wrote {pixel}\n", written.Output);
            string source = File.ReadAllText(pixel).Replace("\r\n", "\n");
            Assert.StartsWith("#version 450 core\n", source);
            Assert.Contains("layout(set = 0, binding = ", source); // what only a shader for Vulkan says
            // The source alone: no shader file.
            Assert.False(File.Exists(Path.Combine(output, "Textured.shader")));
        }
    }

    [Theory]
    // GLSL and GLSL ES count apart: the number of one is no version of the other, and the message names the one that was meant.
    [InlineData("driver", "glsl-3.00", null, "cs2x: unknown architecture 'glsl-3.00' (--arch) of the target glsl. 3.00 is a version of GLSL ES and none of GLSL, whose versions are counted apart: GLSL ES 3.00, the language of OpenGL ES 3.0 and WebGL 2, is --arch glsl-es-3.00. " + OwnArchitecture)]
    [InlineData("driver", "GLSL-3.10", "opengl", "cs2x: unknown architecture 'GLSL-3.10' (--arch) of the target glsl. 3.10 is a version of GLSL ES and none of GLSL, whose versions are counted apart: GLSL ES 3.10, the language of OpenGL ES 3.1, is --arch glsl-es-3.10. " + OwnArchitecture)]
    [InlineData("glslc", "glsl-es-4.50", null, "cs2x: unknown architecture 'glsl-es-4.50' (--arch) of the target glsl. 4.50 is a version of GLSL and none of GLSL ES, whose versions are counted apart: GLSL 4.50, the language of OpenGL 4.5, is --arch glsl-4.50. " + OwnArchitecture)]
    [InlineData("driver", "glsl-2.00", null, "cs2x: unknown architecture 'glsl-2.00' (--arch) of the target glsl. " + OwnArchitecture)]
    [InlineData("driver", "glsl-es-2.00", null, "cs2x: unknown architecture 'glsl-es-2.00' (--arch) of the target glsl. " + OwnArchitecture)]
    [InlineData("driver", "glsl-330", null, "cs2x: unknown architecture 'glsl-330' (--arch) of the target glsl. " + OwnArchitecture)]
    // A version without the words a shader for Vulkan needs.
    [InlineData("glslc", "glsl-3.30", null, "cs2x: GLSL 3.30 is not compiled for Vulkan: a shader for Vulkan says in its source where everything is bound, which GLSL has from 4.20 on and GLSL ES from 3.10 on. The versions for Vulkan are: glsl-4.20, glsl-4.30, glsl-4.40, glsl-4.50, glsl-4.60, glsl-es-3.10, glsl-es-3.20.")]
    [InlineData("glslc", "glsl-es-3.00", "vulkan", "cs2x: GLSL ES 3.00 is not compiled for Vulkan: a shader for Vulkan says in its source where everything is bound, which GLSL has from 4.20 on and GLSL ES from 3.10 on. The versions for Vulkan are: glsl-4.20, glsl-4.30, glsl-4.40, glsl-4.50, glsl-4.60, glsl-es-3.10, glsl-es-3.20.")]
    // Each compiler is of one API.
    [InlineData("driver", "glsl-4.50", "vulkan", "cs2x: --compiler driver compiles the target glsl for OpenGL (--target opengl), not for Vulkan: for Vulkan it is --compiler glslc --target vulkan. " + ApiList)]
    [InlineData("glslc", "glsl-4.50", "opengl", "cs2x: --compiler glslc compiles the target glsl for Vulkan (--target vulkan), not for OpenGL: for OpenGL it is --compiler driver --target opengl. " + ApiList)]
    [InlineData("glslc", null, "OpenGL", "cs2x: --compiler glslc compiles the target glsl for Vulkan (--target vulkan), not for OpenGL: for OpenGL it is --compiler driver --target opengl. " + ApiList)]
    // Direct3D is the API of the other shader target.
    [InlineData("driver", null, "d3d", "cs2x: graphics API 'd3d' (--target), which is Direct3D, is not one the target glsl is compiled for: the target hlsl is (--compiler fxc or dxc). " + ApiList)]
    [InlineData("glslc", "glsl-4.50", "metal", "cs2x: unknown graphics API 'metal' (--target). " + ApiList)]
    // The architecture of the other shader target, a processor and none.
    [InlineData("driver", "hlsl-5.0", null, "cs2x: option '--arch hlsl-5.0' is for the target hlsl (--compiler fxc or dxc), not for the target 'glsl'. ")]
    [InlineData("driver", "x64", null, "cs2x: option '--arch x64' is not for the target 'glsl': a shader is made for graphics hardware that runs GLSL, not for a processor. " + OwnArchitecture)]
    [InlineData("glslc", "none", null, "cs2x: option '--arch none' is not for the target 'glsl': a shader is made for graphics hardware that runs GLSL, not for a processor. " + OwnArchitecture)]
    public void A_command_line_that_does_not_fit_is_refused_with_what_does(string compiler, string? architecture, string? api, string message)
    {
        string output = Fresh("refused");
        var arguments = new List<string> { Project("Simple"), "-o", output, "--compiler", compiler };
        if (architecture != null) arguments.AddRange(new[] { "--arch", architecture });
        if (api != null) arguments.AddRange(new[] { "--target", api });
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal("", refused.Output);
        if (message.EndsWith(' ')) Assert.StartsWith(message, refused.Error);
        else Assert.Equal(message + "\n", refused.Error);
        Assert.False(Directory.Exists(output));
    }

    [Theory]
    [InlineData("fxc", "hlsl-5.0")]
    [InlineData("dxc", "hlsl-6.0")]
    public void OpenGL_with_a_compiler_of_HLSL_names_the_compilers_of_GLSL(string compiler, string architecture)
    {
        string output = Fresh("hlsl-opengl");
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Project("Simple"), "-o", output, "--compiler", compiler, "--arch", architecture, "--target", "opengl");
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal("cs2x: graphics API 'opengl' (--target), which is OpenGL, is not one the target hlsl is compiled for: the target glsl is (--compiler driver or glslc). The graphics APIs of the target hlsl are: d3d (Direct3D), vulkan (Vulkan); without the option it is d3d.\n", refused.Error);
        Assert.False(Directory.Exists(output));

        // The architecture of GLSL is not one of HLSL either.
        refused = TestEnvironment.CommandLine(Project("Simple"), "-o", output, "--compiler", compiler, "--arch", "glsl-3.30");
        Assert.Equal(2, refused.ExitCode);
        Assert.StartsWith("cs2x: option '--arch glsl-3.30' is for the target glsl (--compiler driver or glslc), not for the target 'hlsl'. ", refused.Error);
    }

    [Theory]
    [InlineData("glslc-4.50", "cs2x: compiler 'glslc-4.50' is not for target 'glsl': a shader of GLSL is compiled by the OpenGL driver when a program loads it (driver), or by glslc for Vulkan. It is --compiler driver, glslc.")]
    [InlineData("driver-3.30", "cs2x: compiler 'driver-3.30' is not for target 'glsl': a shader of GLSL is compiled by the OpenGL driver when a program loads it (driver), or by glslc for Vulkan. It is --compiler driver, glslc.")]
    public void The_version_is_not_part_of_the_name_of_the_compiler(string compiler, string message)
    {
        string output = Fresh("compiler-version");
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Project("Simple"), "-o", output, "--compiler", compiler);
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal(message + "\n", refused.Error);
    }

    [Theory]
    [InlineData("--run", null, "a shader is not a program that runs by itself: graphics hardware runs it when a program draws with it")]
    [InlineData("--gc", "portable", "a shader allocates nothing, so it has no garbage collector")]
    [InlineData("--multi-file", null, "a shader is always one file of GLSL for each of its stages")]
    [InlineData("--collections", "memory", "a shader has no collections")]
    [InlineData("--no-simd", null, "the vectors of a shader are the ones of GLSL, which the graphics hardware computes")]
    [InlineData("--no-try-catch", null, "a shader has no exceptions, so there is no try and catch to leave out")]
    [InlineData("--null-checks", null, "a shader has no exceptions and no references, so there is nothing such a check could report")]
    [InlineData("--thread-emulation", null, "a shader has no threads")]
    public void An_option_a_shader_has_no_use_for_is_refused(string option, string? value, string reason)
    {
        foreach (string compiler in new[] { "driver", "glslc" })
        {
            string output = Fresh("option");
            var arguments = new List<string> { Project("Simple"), "-o", output, "--compiler", compiler, option };
            if (value != null) arguments.Add(value);
            TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());
            Assert.Equal(2, refused.ExitCode);
            Assert.Equal($"cs2x: option '{option}' is not for target 'glsl': {reason}.\n", refused.Error);
            Assert.False(Directory.Exists(output));
        }
    }

    [Fact]
    public void An_error_of_a_shader_is_an_error_of_the_command_line()
    {
        // What a version does not have: the project is not written, and the exit code is the one of an error in the C#.
        string output = Fresh("diagnostics");
        TestEnvironment.CommandLineResult failed = TestEnvironment.CommandLine(Project("GlslDiagnostics/Versions"), "-o", output, "--compiler", "driver", "--arch", "glsl-es-3.00");
        Assert.Equal(1, failed.ExitCode);
        Assert.Equal("", failed.Output);
        Assert.Contains("CS2X1054", failed.Error);
        Assert.Contains("'double' needs GLSL 4.00 (no version of GLSL ES has it), and the shaders are built for GLSL ES 3.00", failed.Error);
        Assert.EndsWith(" error(s). No GLSL was generated.\n", failed.Error);
        Assert.False(Directory.Exists(output) && Directory.EnumerateFiles(output).Any());
    }

    [Fact]
    public void The_lists_of_the_command_line_have_the_target_and_its_compilers()
    {
        TestEnvironment.CommandLineResult targets = TestEnvironment.CommandLine("targets");
        Assert.Equal(0, targets.ExitCode);
        string line = targets.Output.Split('\n').Single(each => each.StartsWith("glsl ", StringComparison.Ordinal));
        Assert.EndsWith("; architecture (--arch): glsl; named by: --compiler driver or glslc; graphics APIs (--target): opengl, vulkan; versions (--arch): " + VersionList, line);
        Assert.Contains("\nFor the target glsl, --arch glsl, and no --arch, is glsl-3.30 (GLSL 3.30: OpenGL 3.3, and what a shader for OpenGL is written in that names no version).\n", targets.Output);
        Assert.Contains("\nFor the target glsl with --compiler glslc, --arch glsl, and no --arch, is glsl-4.50 (GLSL 4.50: OpenGL 4.5, and what a shader for Vulkan is written in that names no version).\n", targets.Output);
        Assert.Contains("\nFor the target glsl, no --target is the graphics API of the compiler: --compiler driver is --target opengl (OpenGL), --compiler glslc is --target vulkan (Vulkan).\n", targets.Output);

        TestEnvironment.CommandLineResult toolchains = TestEnvironment.CommandLine("toolchains");
        Assert.Equal(0, toolchains.ExitCode);
        string[] lines = toolchains.Output.Split('\n');
        Assert.Single(lines, each => each.StartsWith("driver: the OpenGL driver of the machine a program runs on; compiles the target glsl for OpenGL and OpenGL ES", StringComparison.Ordinal));
        string glslc = lines.Single(each => each.StartsWith("glslc: ", StringComparison.Ordinal));
        if (GlslToolchain.FindGlslc() is string found)
        {
            Assert.StartsWith("glslc: " + found + " (", glslc);
            Assert.EndsWith("); compiles the target glsl for Vulkan as SPIR-V, for glsl-4.20, glsl-4.30, glsl-4.40, glsl-4.50, glsl-4.60, glsl-es-3.10, glsl-es-3.20", glslc);
        }
        else
        {
            Assert.Equal("glslc: not found. " + GlslToolchain.MissingGlslc, glslc);
        }
        string glslang = lines.Single(each => each.StartsWith("glslang: ", StringComparison.Ordinal));
        if (GlslToolchain.FindGlslang() is string reference) Assert.StartsWith("glslang: " + reference + " (", glslang);
        else Assert.StartsWith("glslang: not found. A shader for OpenGL (--compiler driver) is built unchecked without it", glslang);

        TestEnvironment.CommandLineResult help = TestEnvironment.CommandLine("--help");
        Assert.Contains("driver or glslc: GLSL source", help.Output);
        Assert.Contains("--compiler driver\n                             --arch glsl-3.30 --target opengl; --compiler glslc\n                             --arch glsl-4.50 --target vulkan)", help.Output);
        Assert.Contains("There is no glsl-3.00: that number is one\n                             of GLSL ES, glsl-es-3.00.", help.Output);
    }
}

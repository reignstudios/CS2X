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
/// names the API the compiler has in one of its versions ("--target opengl-3.3",
/// "--target gles-3.0", "--target vulkan-1.2"), which says what versions of GLSL it takes.
///
/// A build for OpenGL needs nothing on the machine, since the driver compiles when a program
/// runs; a build for Vulkan needs glslc and reports as skipped without it.
/// </summary>
public sealed class GlslCommandLineTests
{
    private const string VersionList = "glsl-4.60, glsl-4.50, glsl-4.40, glsl-4.30, glsl-4.20, glsl-4.10, glsl-4.00, glsl-3.30, glsl-1.50, glsl-1.40, glsl-1.30, glsl-1.20, glsl-1.10, glsl-es-3.20, glsl-es-3.10, glsl-es-3.00, glsl-es-1.00";
    private const string OwnArchitecture = "Its architecture is --arch glsl, which is also what it has without the option and is glsl-3.30 (glsl-4.50 with --compiler glslc), or one version of it: " + VersionList + ".";
    private const string ApiList = "The graphics APIs of the target glsl are: opengl-2.0, opengl-2.1, opengl-3.0, opengl-3.1, opengl-3.2, opengl-3.3, opengl-4.0, opengl-4.1, opengl-4.2, opengl-4.3, opengl-4.4, opengl-4.5, opengl-4.6 (OpenGL, with --compiler driver); " +
        "gles-2.0, gles-3.0, gles-3.1, gles-3.2 (OpenGL ES, with --compiler driver); vulkan-1.0, vulkan-1.1, vulkan-1.2, vulkan-1.3, vulkan-1.4 (Vulkan, with --compiler glslc); without the option it is the oldest one of the compiler that takes the version of the language.";
    private const string HlslApiList = "The graphics APIs of the target hlsl are: d3d-8, d3d-8.1, d3d-9, d3d-10, d3d-10.1, d3d-11, d3d-12 (Direct3D); vulkan-1.0, vulkan-1.1, vulkan-1.2, vulkan-1.3 (Vulkan); without the option it is the oldest one that takes the version of the language, and never d3d-8 or d3d-8.1.";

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
    public void Each_compiler_is_of_its_graphics_APIs()
    {
        Target glsl = GlslCompiler.Target;
        Assert.Equal(new[] { "opengl", "gles" }, glsl.CompilerGraphicsApis["driver"]);
        Assert.Equal(new[] { "vulkan" }, glsl.CompilerGraphicsApis["glslc"]);
        Assert.Equal("opengl-3.3", glsl.DefaultGraphicsApiOf("driver")!.Name);
        Assert.Equal("vulkan-1.0", glsl.DefaultGraphicsApiOf("glslc")!.Name);
        Assert.Equal(ShaderApi.OpenGL, GlslCompiler.ApiOf(null, "driver"));
        Assert.Equal(ShaderApi.Vulkan, GlslCompiler.ApiOf(null, "glslc"));
        Assert.Equal(ShaderApi.OpenGL, GlslCompiler.ApiOf(null));

        GraphicsApi? api = BuildSelection.ResolveGraphicsApi(glsl, CS2X.CLI.Program.Targets, null, "glslc", out string? error);
        Assert.Null(error);
        Assert.Equal("vulkan-1.0", api!.Name);
        api = BuildSelection.ResolveGraphicsApi(glsl, CS2X.CLI.Program.Targets, "OpenGL-4.1", "driver", out error);
        Assert.Null(error);
        Assert.Equal("opengl-4.1", api!.Name);
        Assert.Equal(ShaderApi.OpenGL, GlslCompiler.ApiOf(api, "driver"));
        Assert.Equal(ShaderApi.OpenGL, GlslCompiler.FileApiOf(api));

        // OpenGL ES is an API of its own on the command line and in the file of a shader; the GLSL is written as for OpenGL.
        api = BuildSelection.ResolveGraphicsApi(glsl, CS2X.CLI.Program.Targets, "gles-3.0", "driver", out error);
        Assert.Null(error);
        Assert.Equal(ShaderApi.OpenGL, GlslCompiler.ApiOf(api, "driver"));
        Assert.Equal(ShaderApi.OpenGLES, GlslCompiler.FileApiOf(api!));
        Assert.Equal(ShaderApi.Vulkan, GlslCompiler.FileApiOf(glsl.GraphicsApis.Single(each => each.Name == "vulkan-1.3")));

        Assert.Null(BuildSelection.ResolveGraphicsApi(glsl, CS2X.CLI.Program.Targets, "opengl-4.5", "glslc", out error));
        Assert.Equal("--compiler glslc compiles the target glsl for Vulkan (--target vulkan-...), not for OpenGL: for OpenGL it is --compiler driver --target opengl-4.5. " + ApiList, error);

        // The HLSL target has no compiler that is tied to an API here: its toolchain says which compiler compiles what.
        Assert.Empty(HlslCompiler.Target.CompilerGraphicsApis);
        Assert.Equal("d3d-12", HlslCompiler.Target.DefaultGraphicsApiOf("dxc")!.Name);
        Assert.Equal("d3d-11", HlslCompiler.Target.DefaultGraphicsApiOf("fxc")!.Name);
    }

    [Theory]
    // What each OpenGL and OpenGL ES takes, and the version of a command line that names the API alone.
    [InlineData("opengl-2.0", "glsl-1.10", "glsl-1.10")]
    [InlineData("opengl-2.1", "glsl-1.10 glsl-1.20", "glsl-1.20")]
    [InlineData("opengl-3.0", "glsl-1.10 glsl-1.20 glsl-1.30", "glsl-1.30")]
    [InlineData("opengl-3.1", "glsl-1.30 glsl-1.40", "glsl-1.40")]
    [InlineData("opengl-3.2", "glsl-1.40 glsl-1.50", "glsl-1.50")]
    [InlineData("opengl-3.3", "glsl-1.40 glsl-1.50 glsl-3.30", "glsl-3.30")]
    [InlineData("opengl-4.1", "glsl-1.40 glsl-1.50 glsl-3.30 glsl-4.00 glsl-4.10", "glsl-4.10")]
    [InlineData("opengl-4.6", "glsl-1.40 glsl-1.50 glsl-3.30 glsl-4.00 glsl-4.10 glsl-4.20 glsl-4.30 glsl-4.40 glsl-4.50 glsl-4.60", "glsl-4.60")]
    [InlineData("gles-2.0", "glsl-es-1.00", "glsl-es-1.00")]
    [InlineData("gles-3.0", "glsl-es-1.00 glsl-es-3.00", "glsl-es-3.00")]
    [InlineData("gles-3.1", "glsl-es-1.00 glsl-es-3.00 glsl-es-3.10", "glsl-es-3.10")]
    [InlineData("gles-3.2", "glsl-es-1.00 glsl-es-3.00 glsl-es-3.10 glsl-es-3.20", "glsl-es-3.20")]
    [InlineData("vulkan-1.0", "glsl-4.20 glsl-4.30 glsl-4.40 glsl-4.50 glsl-4.60 glsl-es-3.10 glsl-es-3.20", "glsl-4.50")]
    [InlineData("vulkan-1.4", "glsl-4.20 glsl-4.30 glsl-4.40 glsl-4.50 glsl-4.60 glsl-es-3.10 glsl-es-3.20", "glsl-4.50")]
    public void A_version_of_an_API_takes_its_versions_of_GLSL(string name, string standards, string own)
    {
        Target glsl = GlslCompiler.Target;
        GraphicsApi api = glsl.GraphicsApis.Single(each => each.Name == name);
        Assert.Equal(standards, string.Join(" ", api.Standards));
        Assert.Equal(own, glsl.StandardOf(api, null)!.Name);
        Assert.Equal(own, glsl.StandardOf(api, name.StartsWith("vulkan") ? "glslc" : "driver")!.Name);

        // The options of the emitter alone: the version of the API is the version of GLSL, and a pair that does not fit is refused.
        var options = new GlslEmitterOptions { ApiVersion = api };
        Assert.Equal(own, options.VersionOrDefault.Name);
        Assert.Same(api, GlslCompiler.GraphicsApiOf(options));
        Assert.Null(GlslCompiler.CannotBuild(options));
        foreach (LanguageStandard standard in glsl.Standards)
        {
            options = new GlslEmitterOptions { ApiVersion = api, Version = GlslVersion.Find(standard.Name) };
            Assert.Equal(api.Takes(standard), GlslCompiler.CannotBuild(options) == null);
        }
    }

    [Theory]
    [InlineData("glsl-1.10", "opengl-2.0", "110", "glsl", "1.10")]
    [InlineData("glsl-1.20", "opengl-3.0", "120", "glsl", "1.20")]
    [InlineData("glsl-3.30", "opengl-3.3", "330 core", "glsl", "3.30")]
    [InlineData("glsl-3.30", "opengl-4.6", "330 core", "glsl", "3.30")]
    [InlineData("glsl-4.10", "opengl-4.1", "410 core", "glsl", "4.10")]
    [InlineData("glsl-4.60", "opengl-4.6", "460 core", "glsl", "4.60")]
    [InlineData(null, "opengl-4.3", "430 core", "glsl", "4.30")]
    [InlineData("glsl-es-1.00", "gles-2.0", "100", "glsl-es", "1.00")]
    [InlineData("glsl-es-3.00", "gles-3.0", "300 es", "glsl-es", "3.00")]
    [InlineData("glsl-es-3.00", "gles-3.2", "300 es", "glsl-es", "3.00")]
    [InlineData("glsl-es-3.20", "gles-3.2", "320 es", "glsl-es", "3.20")]
    [InlineData(null, "gles-3.1", "310 es", "glsl-es", "3.10")]
    public void The_driver_is_the_compiler_of_a_shader_for_OpenGL(string? architecture, string api, string profile, string language, string languageVersion)
    {
        // The command line the owner asked for: a system as the platform, also for GLSL ES, which the drivers of desktop
        // systems compile too. The API is named with its version, and without "--arch" the version of GLSL is the one of the API.
        string output = Fresh("opengl-" + architecture + "-" + api);
        var arguments = new List<string> { Project("Textured"), "-o", output, "--platform", "win-11", "--compiler", "driver", "--target", api };
        if (architecture != null) arguments.AddRange(new[] { "--arch", architecture });
        TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.True(built.ExitCode == 0, built.Output + built.Error);
        Assert.Equal("", built.Error);
        string vertex = Path.Combine(output, "Textured.vert");
        string pixel = Path.Combine(output, "Textured.frag");
        string file = Path.Combine(output, "Textured.shader");
        Assert.Equal($"cs2x: wrote {vertex}\ncs2x: wrote {pixel}\ncs2x: built {file}\n", built.Output);

        Assert.StartsWith("#version " + profile + "\n", File.ReadAllText(vertex).Replace("\r\n", "\n"));
        Assert.StartsWith("#version " + profile + "\n", File.ReadAllText(pixel).Replace("\r\n", "\n"));

        // The file of the shader names OpenGL or OpenGL ES with its version, and the program of a stage is its GLSL: the driver compiles it when a program runs.
        ShaderBinary shader = ShaderBinaryReader.Read(file);
        Assert.Equal(api.StartsWith("gles") ? ShaderApi.OpenGLES : ShaderApi.OpenGL, shader.Metadata.Api);
        Assert.Equal(api.Substring(api.IndexOf('-') + 1), shader.Metadata.ApiMajor + "." + shader.Metadata.ApiMinor);
        Assert.Equal(language, shader.Metadata.Language);
        Assert.Equal(languageVersion, shader.Metadata.LanguageVersion);
        Assert.True(shader.TryGetProgram(ShaderStage.Vertex, out byte[] vertexCode));
        Assert.True(shader.TryGetProgram(ShaderStage.Pixel, out byte[] pixelCode));
        Assert.Equal(File.ReadAllText(vertex), new UTF8Encoding(false).GetString(vertexCode));
        Assert.Equal(File.ReadAllText(pixel), new UTF8Encoding(false).GetString(pixelCode));
        Assert.True(shader.Metadata.TryGetStage(ShaderStage.Vertex, out ShaderStageInfo stage));
        Assert.Equal(profile, stage.Profile);
        Assert.Equal(languageVersion, stage.LanguageVersion);
    }

    [Theory]
    // The version of Vulkan is the version of SPIR-V glslc writes: the word at offset 4 of a module.
    [InlineData("glsl-4.50", "450 core", "vulkan-1.0", 0x00010000u)]
    [InlineData("glsl-4.20", "420 core", "vulkan-1.1", 0x00010300u)]
    [InlineData("glsl-es-3.10", "310 es", "vulkan-1.2", 0x00010500u)]
    [InlineData("glsl-4.60", "460 core", "vulkan-1.3", 0x00010600u)]
    [InlineData("glsl-4.50", "450 core", "vulkan-1.4", 0x00010600u)]
    public void Glslc_is_the_compiler_of_a_shader_for_Vulkan(string architecture, string profile, string api, uint spirv)
    {
        GlslTestEnvironment.SkipWithoutGlslc();
        string output = Fresh("vulkan-" + architecture + "-" + api);
        TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(Project("Textured"), "-o", output, "--platform", "win-11", "--compiler", "glslc", "--arch", architecture, "--target", api);
        Assert.True(built.ExitCode == 0, built.Output + built.Error);
        Assert.Equal("", built.Error);
        string file = Path.Combine(output, "Textured.shader");
        Assert.EndsWith($"cs2x: built {file}\n", built.Output);
        Assert.StartsWith("#version " + profile + "\n", File.ReadAllText(Path.Combine(output, "Textured.vert")).Replace("\r\n", "\n"));

        ShaderBinary shader = ShaderBinaryReader.Read(file);
        Assert.Equal(ShaderApi.Vulkan, shader.Metadata.Api);
        Assert.Equal(api, "vulkan-" + shader.Metadata.ApiMajor + "." + shader.Metadata.ApiMinor);
        Assert.All(shader.Metadata.Textures, texture => Assert.Equal(0, texture.Set));
        foreach (ShaderStage stage in new[] { ShaderStage.Vertex, ShaderStage.Pixel })
        {
            Assert.True(shader.TryGetProgram(stage, out byte[] code));
            Assert.Equal(0x07230203u, BitConverter.ToUInt32(code, 0)); // a SPIR-V module
            Assert.Equal(spirv, BitConverter.ToUInt32(code, 4));
        }
    }

    [Fact]
    public void Without_the_options_a_shader_has_the_API_and_the_version_of_its_compiler()
    {
        // The driver: OpenGL 3.3, GLSL 3.30. "--arch glsl" says the same, and so does "--target opengl-3.3" alone.
        foreach (string[] more in new[] { Array.Empty<string>(), new[] { "--arch", "glsl" }, new[] { "--target", "opengl-3.3" }, new[] { "--platform", "linux-embedded-7" } })
        {
            string output = Fresh("driver-default-" + string.Join("", more).Replace("-", ""));
            TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(new[] { Project("Simple"), "-o", output, "--compiler", "driver", "-q" }.Concat(more).ToArray());
            Assert.True(built.ExitCode == 0, built.Output + built.Error);
            Assert.Equal("", built.Output);
            ShaderBinary shader = ShaderBinaryReader.Read(Path.Combine(output, "Simple.shader"));
            Assert.Equal(ShaderApi.OpenGL, shader.Metadata.Api);
            Assert.Equal((3, 3), (shader.Metadata.ApiMajor, shader.Metadata.ApiMinor));
            Assert.Equal("3.30", shader.Metadata.LanguageVersion);
        }

        // A version of GLSL alone: the OpenGL or the OpenGL ES it came with.
        foreach ((string architecture, ShaderApi api, int major, int minor) in new[] { ("glsl-1.20", ShaderApi.OpenGL, 2, 1), ("glsl-4.40", ShaderApi.OpenGL, 4, 4), ("glsl-es-1.00", ShaderApi.OpenGLES, 2, 0), ("glsl-es-3.10", ShaderApi.OpenGLES, 3, 1) })
        {
            string output = Fresh("driver-version-" + architecture);
            TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(Project("Simple"), "-o", output, "--compiler", "driver", "-q", "--arch", architecture);
            Assert.True(built.ExitCode == 0, built.Output + built.Error);
            ShaderMetadata metadata = ShaderBinaryReader.Read(Path.Combine(output, "Simple.shader")).Metadata;
            Assert.Equal((api, major, minor), (metadata.Api, metadata.ApiMajor, metadata.ApiMinor));
        }

        // glslc: Vulkan 1.0, GLSL 4.50. The GLSL is written without the compiler, so this half needs no glslc.
        foreach (string[] more in new[] { Array.Empty<string>(), new[] { "--arch", "glsl" }, new[] { "--target", "vulkan-1.0" }, new[] { "--target", "vulkan-1.3" } })
        {
            string output = Fresh("glslc-default-" + string.Join("", more).Replace("-", ""));
            TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(new[] { Project("Textured"), "-o", output, "--compiler", "glslc", "--output-type", "source" }.Concat(more).ToArray());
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
    [InlineData("driver", "GLSL-3.10", "opengl-3.3", "cs2x: unknown architecture 'GLSL-3.10' (--arch) of the target glsl. 3.10 is a version of GLSL ES and none of GLSL, whose versions are counted apart: GLSL ES 3.10, the language of OpenGL ES 3.1, is --arch glsl-es-3.10. " + OwnArchitecture)]
    [InlineData("glslc", "glsl-es-4.50", null, "cs2x: unknown architecture 'glsl-es-4.50' (--arch) of the target glsl. 4.50 is a version of GLSL and none of GLSL ES, whose versions are counted apart: GLSL 4.50, the language of OpenGL 4.5, is --arch glsl-4.50. " + OwnArchitecture)]
    [InlineData("driver", "glsl-2.00", null, "cs2x: unknown architecture 'glsl-2.00' (--arch) of the target glsl. " + OwnArchitecture)]
    [InlineData("driver", "glsl-es-2.00", null, "cs2x: unknown architecture 'glsl-es-2.00' (--arch) of the target glsl. " + OwnArchitecture)]
    [InlineData("driver", "glsl-330", null, "cs2x: unknown architecture 'glsl-330' (--arch) of the target glsl. " + OwnArchitecture)]
    // A version without the words a shader for Vulkan needs.
    [InlineData("glslc", "glsl-3.30", null, "cs2x: GLSL 3.30 is not compiled for Vulkan: a shader for Vulkan says in its source where everything is bound, which GLSL has from 4.20 on and GLSL ES from 3.10 on. The versions for Vulkan are: glsl-4.20, glsl-4.30, glsl-4.40, glsl-4.50, glsl-4.60, glsl-es-3.10, glsl-es-3.20.")]
    [InlineData("glslc", "glsl-es-3.00", "vulkan-1.0", "cs2x: option '--arch glsl-es-3.00' does not go with '--target vulkan-1.0': Vulkan 1.0 takes glsl-4.20, glsl-4.30, glsl-4.40, glsl-4.50, glsl-4.60, glsl-es-3.10 and glsl-es-3.20. glsl-es-3.00 is for gles-3.0, gles-3.1 and gles-3.2.")]
    // Each compiler is of its APIs.
    [InlineData("driver", "glsl-4.50", "vulkan-1.0", "cs2x: --compiler driver compiles the target glsl for OpenGL (--target opengl-...) and OpenGL ES (--target gles-...), not for Vulkan: for Vulkan it is --compiler glslc --target vulkan-1.0. " + ApiList)]
    [InlineData("glslc", "glsl-4.50", "opengl-4.5", "cs2x: --compiler glslc compiles the target glsl for Vulkan (--target vulkan-...), not for OpenGL: for OpenGL it is --compiler driver --target opengl-4.5. " + ApiList)]
    [InlineData("glslc", null, "GLES-3.1", "cs2x: --compiler glslc compiles the target glsl for Vulkan (--target vulkan-...), not for OpenGL ES: for OpenGL ES it is --compiler driver --target gles-3.1. " + ApiList)]
    // An API is named with its version.
    [InlineData("driver", null, "opengl", "cs2x: graphics API 'opengl' (--target) has no version: --target names OpenGL in one of its versions, which says what the shaders may be written in. The versions are: opengl-2.0, opengl-2.1, opengl-3.0, opengl-3.1, opengl-3.2, opengl-3.3, opengl-4.0, opengl-4.1, opengl-4.2, opengl-4.3, opengl-4.4, opengl-4.5, opengl-4.6.")]
    [InlineData("driver", "glsl-es-3.00", "GLES", "cs2x: graphics API 'gles' (--target) has no version: --target names OpenGL ES in one of its versions, which says what the shaders may be written in. The versions are: gles-2.0, gles-3.0, gles-3.1, gles-3.2.")]
    [InlineData("glslc", null, "vulkan", "cs2x: graphics API 'vulkan' (--target) has no version: --target names Vulkan in one of its versions, which says what the shaders may be written in. The versions are: vulkan-1.0, vulkan-1.1, vulkan-1.2, vulkan-1.3, vulkan-1.4.")]
    // The version of the API says which versions of GLSL it takes.
    [InlineData("driver", "glsl-3.30", "opengl-2.1", "cs2x: option '--arch glsl-3.30' does not go with '--target opengl-2.1': OpenGL 2.1 takes glsl-1.10 and glsl-1.20. glsl-3.30 is for opengl-3.3, opengl-4.0, opengl-4.1, opengl-4.2, opengl-4.3, opengl-4.4, opengl-4.5 and opengl-4.6.")]
    [InlineData("driver", "glsl-1.20", "opengl-3.3", "cs2x: option '--arch glsl-1.20' does not go with '--target opengl-3.3': OpenGL 3.3 takes glsl-1.40, glsl-1.50 and glsl-3.30. glsl-1.20 is for opengl-2.1 and opengl-3.0.")]
    [InlineData("driver", "glsl-es-3.00", "opengl-3.3", "cs2x: option '--arch glsl-es-3.00' does not go with '--target opengl-3.3': OpenGL 3.3 takes glsl-1.40, glsl-1.50 and glsl-3.30. glsl-es-3.00 is for gles-3.0, gles-3.1 and gles-3.2.")]
    [InlineData("driver", "glsl-es-3.00", "gles-2.0", "cs2x: option '--arch glsl-es-3.00' does not go with '--target gles-2.0': OpenGL ES 2.0 takes glsl-es-1.00. glsl-es-3.00 is for gles-3.0, gles-3.1 and gles-3.2.")]
    [InlineData("driver", "glsl-3.30", "gles-3.0", "cs2x: option '--arch glsl-3.30' does not go with '--target gles-3.0': OpenGL ES 3.0 takes glsl-es-1.00 and glsl-es-3.00. glsl-3.30 is for opengl-3.3, opengl-4.0, opengl-4.1, opengl-4.2, opengl-4.3, opengl-4.4, opengl-4.5 and opengl-4.6.")]
    // Direct3D is the API of the other shader target.
    [InlineData("driver", null, "d3d-11", "cs2x: graphics API 'd3d-11' (--target), which is Direct3D 11, is not one the target glsl is compiled for: the target hlsl is (--compiler fxc or dxc). " + ApiList)]
    [InlineData("driver", null, "d3d", "cs2x: graphics API 'd3d' (--target), which is Direct3D, is not one the target glsl is compiled for: the target hlsl is (--compiler fxc or dxc). " + ApiList)]
    [InlineData("glslc", "glsl-4.50", "metal", "cs2x: graphics API 'metal' (--target), which is Metal, is not one the target glsl is compiled for: the target metal is (--compiler metal). " + ApiList)]
    [InlineData("glslc", "glsl-4.50", "webgpu", "cs2x: unknown graphics API 'webgpu' (--target). " + ApiList)]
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
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Project("Simple"), "-o", output, "--compiler", compiler, "--arch", architecture, "--target", "opengl-3.3");
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal("cs2x: graphics API 'opengl-3.3' (--target), which is OpenGL 3.3, is not one the target hlsl is compiled for: the target glsl is (--compiler driver or glslc). " + HlslApiList + "\n", refused.Error);
        Assert.False(Directory.Exists(output));
        refused = TestEnvironment.CommandLine(Project("Simple"), "-o", output, "--compiler", compiler, "--arch", architecture, "--target", "gles");
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal("cs2x: graphics API 'gles' (--target), which is OpenGL ES, is not one the target hlsl is compiled for: the target glsl is (--compiler driver or glslc). " + HlslApiList + "\n", refused.Error);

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

    private const string NoSystem = "Without --platform a shader build is held to no system.\n";
    private const string OnMac = "opengl-2.0, opengl-2.1, opengl-3.2, opengl-3.3, opengl-4.0, opengl-4.1, gles-2.0, gles-3.0, gles-3.1, gles-3.2";

    [Theory]
    // macOS has OpenGL 2.1 and, in the core profile, 3.2 to 4.1.
    [InlineData(new[] { "--platform", "macos-15", "--compiler", "driver", "--target", "opengl-4.6" },
        "cs2x: option '--target opengl-4.6' is not for the platform 'macos-15' (macOS 15): OpenGL 4.6 is for Windows and Linux. For macos-15, --compiler driver builds: " + OnMac + ". " + NoSystem)]
    [InlineData(new[] { "--platform", "macos-15", "--compiler", "driver", "--arch", "glsl-1.30" },
        "cs2x: the graphics API 'opengl-3.0', which the build has without --target, is not for the platform 'macos-15' (macOS 15): OpenGL 3.0 is for Windows and Linux. For macos-15, --compiler driver builds: " + OnMac + ". " + NoSystem)]
    // Vulkan is of Windows 7 and later: no driver has it for an older Windows.
    [InlineData(new[] { "--platform", "win-vista", "--compiler", "glslc" },
        "cs2x: the graphics API 'vulkan-1.0', which the build has without --target, is not for the platform 'win-vista' (Windows Vista): Vulkan 1.0 is for Windows 7 and later, Linux and macOS (with MoltenVK, which a program brings). " +
        "No graphics API of --compiler glslc is for win-vista. " + NoSystem)]
    public void A_graphics_API_is_refused_for_a_platform_whose_system_does_not_have_it(string[] options, string message)
    {
        string output = Fresh("api-not-on-platform");
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(new[] { Project("Simple"), "--output-type", "source", "-o", output }.Concat(options).ToArray());
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal("", refused.Output);
        Assert.Equal(message, refused.Error);
        Assert.False(Directory.Exists(output));
    }

    [Theory]
    [InlineData("macos-15", "driver", "opengl-4.1")]
    [InlineData("macos-27", "driver", "opengl-2.1")]
    [InlineData("macos-15", "driver", "gles-3.0")]
    [InlineData("macos-26", "glslc", "vulkan-1.3")]
    [InlineData("linux-standard-7", "driver", "opengl-4.6")]
    [InlineData("linux-embedded-6", "driver", "gles-2.0")]
    [InlineData("linux-standard-6", "glslc", "vulkan-1.4")]
    [InlineData("win-xp", "driver", "opengl-2.0")]
    [InlineData("win-7", "glslc", "vulkan-1.0")]
    public void A_shader_is_written_for_a_platform_that_has_its_graphics_API(string platform, string compiler, string api)
    {
        string output = Fresh("on-" + platform + "-" + api);
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(Project("Simple"), "--output-type", "source", "-q", "-o", output, "--platform", platform, "--compiler", compiler, "--target", api);
        Assert.True(written.ExitCode == 0, written.Output + written.Error);
        Assert.Equal("", written.Error);
        Assert.True(File.Exists(Path.Combine(output, "Simple.frag")));
    }

    private const string OnlyEs100 = ": only the specification of GLSL ES 1.00 lets graphics hardware refuse that (its appendix A), and every other version of GLSL and of GLSL ES has it without an extension.\n";
    private const string GlslList = "gles-dynamic-loop, gles-while-loop, gles-dynamic-index, gles-derivatives, gles-texture-lod, gles-frag-depth, gles-draw-buffers, gles-texture-3d, gles-geometry, gles-tessellation, opengl-texture-lod, opengl-gpu-shader4, vulkan-double, vulkan-geometry, vulkan-tessellation, vulkan-mesh-shader, vulkan-ray-query, vulkan-ray-tracing, vulkan-vertex-stores, vulkan-fragment-stores, opengl-vertex-storage";
    private const string HlslList = "d3d-double, d3d-int64, vulkan-double, vulkan-int64, vulkan-geometry, vulkan-tessellation, d3d-mesh-shader, vulkan-mesh-shader, d3d-ray-tracing, vulkan-ray-query, vulkan-ray-tracing, d3d-work-graphs, vulkan-vertex-stores, vulkan-fragment-stores";
    private const string WithExtensions = "The targets with extensions are: hlsl (--compiler fxc or dxc) with " + HlslList + "; glsl (--compiler driver or glslc) with " + GlslList + ".\n";
    private const string ExtensionList = "The extensions of the target glsl are: " + GlslList + ".\n";

    [Theory]
    // An extension is for the version that leaves something off: every other version has it always.
    [InlineData(new[] { "--compiler", "driver", "--arch", "glsl-3.30", "--target-extension", "gles-while-loop" },
        "cs2x: extension 'gles-while-loop' (--target-extension) is for glsl-es-1.00 alone, and the build is for glsl-3.30. It allows 'while' and 'do' loops" + OnlyEs100)]
    [InlineData(new[] { "--compiler", "driver", "--target", "gles-3.0", "--target-extension", "gles-dynamic-loop,gles-dynamic-index" },
        "cs2x: extension 'gles-dynamic-loop' (--target-extension) is for glsl-es-1.00 alone, and the build is for glsl-es-3.00. It allows a 'for' loop that is not one counter, declared in its header with a constant, compared with a constant and stepped by a constant" + OnlyEs100)]
    [InlineData(new[] { "--compiler", "glslc", "--target-extension", "GLES-Dynamic-Index" },
        "cs2x: extension 'gles-dynamic-index' (--target-extension) is for glsl-es-1.00 alone, and the build is for glsl-4.50. It allows an index of an array, a vector or a matrix that is made of more than constants and counters of 'for' loops" + OnlyEs100)]
    // A name that is none, and one that is empty.
    [InlineData(new[] { "--compiler", "driver", "--arch", "glsl-es-1.00", "--target-extension", "gles-loop" },
        "cs2x: unknown extension 'gles-loop' (--target-extension). It is --target-extension <name>[,<name>...]. " + ExtensionList)]
    [InlineData(new[] { "--compiler", "driver", "--arch", "glsl-es-1.00", "--target-extension", "gles-while-loop,gles-dynamic-sampler" },
        "cs2x: unknown extension 'gles-dynamic-sampler' (--target-extension). It is --target-extension <name>[,<name>...]. " + ExtensionList)]
    [InlineData(new[] { "--compiler", "driver", "--arch", "glsl-es-1.00", "--target-extension", "gles-while-loop," },
        "cs2x: option '--target-extension' has a name that is empty. It is --target-extension <name>[,<name>...]. " + ExtensionList)]
    // A target without extensions, a shader target or not.
    // An extension of another target, and one of the target for another graphics API or another version than the build has.
    [InlineData(new[] { "--compiler", "fxc", "--target-extension", "gles-while-loop" }, "cs2x: extension 'gles-while-loop' (--target-extension) is one of the target glsl (--compiler driver or glslc), not of the target hlsl. The extensions of the target hlsl are: " + HlslList + ".\n")]
    [InlineData(new[] { "--compiler", "driver", "--target-extension", "d3d-double" }, "cs2x: extension 'd3d-double' (--target-extension) is one of the target hlsl (--compiler fxc or dxc), not of the target glsl. " + ExtensionList)]
    [InlineData(new[] { "--compiler", "fxc", "--target-extension", "vulkan-double" },
        "cs2x: extension 'vulkan-double' (--target-extension) is for Vulkan alone, and the build is for d3d-11 (Direct3D 11). It allows 'double', which a Vulkan device computes with only where it has the feature shaderFloat64: the name for Direct3D is d3d-double.\n")]
    [InlineData(new[] { "--compiler", "dxc", "--target", "vulkan-1.2", "--target-extension", "d3d-int64" },
        "cs2x: extension 'd3d-int64' (--target-extension) is for Direct3D alone, and the build is for vulkan-1.2 (Vulkan 1.2). It allows 'long' and 'ulong', which a Direct3D 12 device computes with only where it has the feature Int64ShaderOps: " +
        "HLSL has no integer of 64 bits before 6.0, and the name for Vulkan is vulkan-int64.\n")]
    [InlineData(new[] { "--compiler", "fxc", "--arch", "hlsl-4.0", "--target-extension", "d3d-double" },
        "cs2x: extension 'd3d-double' (--target-extension) is for hlsl-5.0 and later alone, and the build is for hlsl-4.0. It allows 'double', which a Direct3D device computes with only where it has the feature for doubles (D3D11_FEATURE_DOUBLES, DoublePrecisionFloatShaderOps): " +
        "HLSL has no double before 5.0, and the name for Vulkan is vulkan-double.\n")]
    [InlineData(new[] { "--compiler", "dxc", "--arch", "hlsl-5.1", "--target-extension", "d3d-int64" },
        "cs2x: extension 'd3d-int64' (--target-extension) is for hlsl-6.0 and later alone, and the build is for hlsl-5.1. It allows 'long' and 'ulong', which a Direct3D 12 device computes with only where it has the feature Int64ShaderOps: " +
        "HLSL has no integer of 64 bits before 6.0, and the name for Vulkan is vulkan-int64.\n")]
    [InlineData(new[] { "--compiler", "driver", "--target-extension", "vulkan-double" },
        "cs2x: extension 'vulkan-double' (--target-extension) is for Vulkan alone, and the build is for opengl-3.3 (OpenGL 3.3). It allows 'double', which a Vulkan device computes with only where it has the feature shaderFloat64: " +
        "OpenGL 4.0 and later compute with doubles always, and no version of OpenGL ES does.\n")]
    // A geometry function: the extension of GLSL ES 3.10 is for OpenGL ES with that version, and the feature of a device for Vulkan.
    [InlineData(new[] { "--compiler", "driver", "--arch", "glsl-es-3.20", "--target-extension", "gles-geometry" },
        "cs2x: extension 'gles-geometry' (--target-extension) is for glsl-es-3.10 alone, and the build is for glsl-es-3.20. It allows a geometry function ([Geometry]), by GL_EXT_geometry_shader: " +
        "GLSL ES has geometry shaders without an extension from 3.20 on, and GLSL from 1.50 on.\n")]
    [InlineData(new[] { "--compiler", "glslc", "--arch", "glsl-es-3.10", "--target-extension", "gles-geometry" },
        "cs2x: extension 'gles-geometry' (--target-extension) is for OpenGL ES alone, and the build is for vulkan-1.0 (Vulkan 1.0). It allows a geometry function ([Geometry]), by GL_EXT_geometry_shader: " +
        "GLSL ES has geometry shaders without an extension from 3.20 on, and GLSL from 1.50 on.\n")]
    [InlineData(new[] { "--compiler", "fxc", "--target-extension", "vulkan-geometry" },
        "cs2x: extension 'vulkan-geometry' (--target-extension) is for Vulkan alone, and the build is for d3d-11 (Direct3D 11). It allows a geometry function ([Geometry]), which a Vulkan device runs only where it has the feature geometryShader: " +
        "Direct3D 10 and later run a geometry function always.\n")]
    [InlineData(new[] { "--compiler", "driver", "--target-extension", "vulkan-geometry" },
        "cs2x: extension 'vulkan-geometry' (--target-extension) is for Vulkan alone, and the build is for opengl-3.3 (OpenGL 3.3). It allows a geometry function ([Geometry]), which a Vulkan device runs only where it has the feature geometryShader: " +
        "OpenGL 3.2 and later and OpenGL ES 3.2 run a geometry function always.\n")]
    [InlineData(new[] { "--compiler", "driver", "--arch", "glsl-1.30", "--target-extension", "opengl-gpu-shader4" },
        "cs2x: extension 'opengl-gpu-shader4' (--target-extension) is for glsl-1.10 and glsl-1.20 alone, and the build is for glsl-1.30. It allows the operators on the bits of an integer, SV_VertexID, SV_InstanceID and Load, by GL_EXT_gpu_shader4: " +
        "GLSL has it without an extension from 1.30 on (SV_InstanceID from 1.40 on), and GLSL ES from 3.00 on.\n")]
    [InlineData(new[] { "--compiler", "driver", "--arch", "glsl-1.20", "--target-extension", "gles-texture-lod" },
        "cs2x: extension 'gles-texture-lod' (--target-extension) is for glsl-es-1.00 alone, and the build is for glsl-1.20. It allows SampleLevel in a pixel function and SampleGrad, by GL_EXT_shader_texture_lod: " +
        "GLSL ES has it without an extension from 3.00 on, and the extension of GLSL 1.10 and 1.20 is opengl-texture-lod.\n")]
    [InlineData(new[] { "--target-extension", "gles-while-loop" }, "cs2x: option '--target-extension gles-while-loop' is not for the target 'c', which has no extensions. " + WithExtensions)]
    [InlineData(new[] { "--compiler", "javac", "--target-extension", "anything" }, "cs2x: option '--target-extension anything' is not for the target 'java', which has no extensions. " + WithExtensions)]
    public void An_extension_the_build_cannot_have_is_refused(string[] options, string message)
    {
        string output = Fresh("extension-refused");
        var arguments = new List<string> { Project("Simple"), "-o", output };
        arguments.AddRange(options);
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal("", refused.Output);
        Assert.Equal(message, refused.Error);
        Assert.False(Directory.Exists(output));
    }

    [Fact]
    public void An_extension_is_off_until_the_command_line_names_it()
    {
        // GLSL ES 1.00 leaves loops and indexes to the graphics hardware (appendix A of its specification). Without the
        // extensions a build has what every OpenGL ES 2.0 runs, and says every use of anything else, with its line.
        string output = Fresh("extension-off");
        string[] build = { Project("GlesLimits/Refused"), "-o", output, "--compiler", "driver", "--target", "gles-2.0" };
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(build);
        Assert.Equal(1, refused.ExitCode);
        Assert.Equal("", refused.Output);
        string source = Path.Combine(Project("GlesLimits/Refused"), "Shaders.cs");
        Assert.Contains($"{source}(82,13): error CS2X9001: Shader 'Limits.Refused': in 'Refused.Whiles': a 'while' loop is used. GLSL ES 1.00 lets graphics hardware refuse 'while' and 'do' (appendix A of its specification): " +
            "the one loop every OpenGL ES 2.0 runs is a 'for' that counts to a constant. Write the loop as such a 'for' with a 'break' in it, " +
            "or add '--target-extension gles-while-loop', which builds it as it is, for the hardware that takes it.\n", refused.Error);
        Assert.EndsWith("cs2x: 24 error(s). No GLSL was generated.\n", refused.Error);
        Assert.False(Directory.Exists(output) && Directory.EnumerateFiles(output).Any());

        // Two of the three: what the third allows is still refused, and nothing else.
        TestEnvironment.CommandLineResult two = TestEnvironment.CommandLine(build.Concat(new[] { "--target-extension", "gles-dynamic-loop,GLES-Dynamic-Index" }).ToArray());
        Assert.Equal(1, two.ExitCode);
        Assert.DoesNotContain("gles-dynamic-loop", two.Error);
        Assert.DoesNotContain("gles-dynamic-index", two.Error);
        Assert.EndsWith("cs2x: 2 error(s). No GLSL was generated.\n", two.Error);

        // All three, in one value or in several: the shader is written as it is. The version is the one of the API, glsl-es-1.00.
        TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(build.Concat(new[] { "--target-extension", "gles-dynamic-loop,GLES-Dynamic-Index", "--target-extension", "gles-while-loop" }).ToArray());
        Assert.True(built.ExitCode == 0, built.Output + built.Error);
        Assert.Equal("", built.Error);
        string pixel = File.ReadAllText(Path.Combine(output, "Refused.frag")).Replace("\r\n", "\n");
        Assert.StartsWith("#version 100\n", pixel);
        Assert.Contains("    while (left > 0)\n", pixel);
        Assert.Contains("    for (int i = 0; i < Count; i++)\n", pixel);
        Assert.Contains("weights[Pick]", pixel);
        Assert.True(File.Exists(Path.Combine(output, "Refused.shader")));

        // What every OpenGL ES 2.0 runs needs no extension.
        string counted = Fresh("extension-none");
        TestEnvironment.CommandLineResult plain = TestEnvironment.CommandLine(Project("GlesLimits/Counted"), "-o", counted, "--compiler", "driver", "--arch", "glsl-es-1.00");
        Assert.True(plain.ExitCode == 0, plain.Output + plain.Error);
        Assert.Equal("", plain.Error);
        Assert.True(File.Exists(Path.Combine(counted, "Counted.shader")));
    }

    [Fact]
    public void An_extension_of_GLSL_is_asked_for_by_the_shader_when_the_command_line_names_it()
    {
        // OpenGL 2.0 has GLSL 1.10, which reads a level of a texture in a pixel function, and has the operators of
        // bits, only by an extension of GLSL. Without the names every use is an error that names its extension.
        string output = Fresh("extension-of-glsl");
        string[] build = { Project("Extensions/Old"), "-o", output, "--compiler", "driver", "--target", "opengl-2.0" };
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(build);
        Assert.Equal(1, refused.ExitCode);
        string source = Path.Combine(Project("Extensions/Old"), "Shaders.cs");
        Assert.Contains($"{source}(59,20): error CS2X9001: Shader 'Extensions.Lod': in 'Lod.Pixel': 'Texture2D.SampleLevel' is used in what the pixel function runs, a read of a level the shader names. " +
            "GLSL 1.10 has that by the extension GL_ARB_shader_texture_lod only, which not all graphics hardware has. Do without it, or add '--target-extension opengl-texture-lod', " +
            "which writes it with '#extension GL_ARB_shader_texture_lod : require', for the hardware that has the extension.\n", refused.Error);
        Assert.Contains("CS2X: error CS2X9001: Shader 'Extensions.Bits': the semantic 'SV_VertexID' is used, the number of the vertex (gl_VertexID). GLSL 1.10 has that by the extension GL_EXT_gpu_shader4 only", refused.Error);
        Assert.EndsWith("cs2x: 14 error(s). No GLSL was generated.\n", refused.Error);
        Assert.False(Directory.Exists(output) && Directory.EnumerateFiles(output).Any());

        // With one of the two, what the other gives is still refused.
        TestEnvironment.CommandLineResult one = TestEnvironment.CommandLine(build.Concat(new[] { "--target-extension", "opengl-texture-lod" }).ToArray());
        Assert.Equal(1, one.ExitCode);
        Assert.DoesNotContain("opengl-texture-lod", one.Error);
        Assert.EndsWith("cs2x: 7 error(s). No GLSL was generated.\n", one.Error);

        // With both, each stage asks for what it uses. glslang reads the shader whose extension it knows, and the build
        // says which shader it could not read. A machine without glslang checks neither and says nothing.
        TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(build.Concat(new[] { "--target-extension", "opengl-texture-lod,OpenGL-GPU-Shader4", "-q" }).ToArray());
        Assert.True(built.ExitCode == 0, built.Output + built.Error);
        Assert.Equal(GlslToolchain.FindGlslang() is not string glslang ? "" : "CS2X: warning CS2X9003: shader 'Bits' is written unchecked: " + Path.GetFileName(glslang) + ", the reference compiler of GLSL, does not know the extension GL_EXT_gpu_shader4 " +
            "the shader asks for (--target-extension). The driver is the first to compile it.\n", built.Output + built.Error);
        Assert.StartsWith("#version 110\n", File.ReadAllText(Path.Combine(output, "Lod.frag")).Replace("\r\n", "\n"));
        Assert.Contains("\n#extension GL_ARB_shader_texture_lod : require\n", File.ReadAllText(Path.Combine(output, "Lod.frag")).Replace("\r\n", "\n"));
        Assert.Contains("\n#extension GL_EXT_gpu_shader4 : require\n", File.ReadAllText(Path.Combine(output, "Bits.vert")).Replace("\r\n", "\n"));
        Assert.True(File.Exists(Path.Combine(output, "Lod.shader")));
        Assert.True(File.Exists(Path.Combine(output, "Bits.shader")));
    }

    [Fact]
    public void A_type_a_device_may_lack_is_built_only_with_the_extension_of_the_graphics_API()
    {
        // Arrays has a double from HLSL 5.0 on. Nothing in a build tells whether a device computes with doubles, so the
        // command line has to ask for them, under the name of the graphics API.
        string output = Fresh("extension-of-a-device");
        string[] build = { Project("Arrays"), "-o", output, "--output-type", "source", "-q", "--compiler", "fxc" };
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(build);
        Assert.Equal(1, refused.ExitCode);
        Assert.Equal("CS2X: error CS2X8001: Shader 'Demo.Arrays': a double is used. Direct3D computes with it only on a device that has the feature for doubles " +
            "(D3D11_FEATURE_DOUBLES of Direct3D 11, DoublePrecisionFloatShaderOps of Direct3D 12), which not all graphics hardware has. Use float, or add '--target-extension d3d-double', " +
            "which builds it for the devices that have the feature: the program has to ask the device for it.\ncs2x: 1 error(s). No HLSL was generated.\n", refused.Error);

        TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(build.Concat(new[] { "--target-extension", "d3d-double" }).ToArray());
        Assert.True(built.ExitCode == 0, built.Output + built.Error);
        Assert.Contains("double", File.ReadAllText(Path.Combine(output, "Arrays.hlsl")));

        // The same shader as GLSL: OpenGL 4.0 and later compute with doubles always, and Vulkan has its own name.
        string open = Fresh("extension-of-a-device-opengl");
        TestEnvironment.CommandLineResult driver = TestEnvironment.CommandLine(Project("Arrays"), "-o", open, "--output-type", "source", "-q", "--compiler", "driver", "--arch", "glsl-4.00");
        Assert.True(driver.ExitCode == 0, driver.Output + driver.Error);
        string vulkan = Fresh("extension-of-a-device-vulkan");
        TestEnvironment.CommandLineResult glslc = TestEnvironment.CommandLine(Project("Arrays"), "-o", vulkan, "--output-type", "source", "-q", "--compiler", "glslc");
        Assert.Equal(1, glslc.ExitCode);
        Assert.Contains("add '--target-extension vulkan-double'", glslc.Error);
        glslc = TestEnvironment.CommandLine(Project("Arrays"), "-o", vulkan, "--output-type", "source", "-q", "--compiler", "glslc", "--target-extension", "vulkan-double");
        Assert.True(glslc.ExitCode == 0, glslc.Output + glslc.Error);
        Assert.Contains("double", File.ReadAllText(Path.Combine(vulkan, "Arrays.frag")));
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
        Assert.EndsWith("; architecture (--arch): glsl; named by: --compiler driver or glslc; graphics APIs (--target): " + string.Join(", ", GlslCompiler.GraphicsApis.Select(api => api.Name)) + "; versions (--arch): " + VersionList, line);
        Assert.Contains("\nFor the target glsl, --arch glsl, and no --arch, is glsl-3.30 (GLSL 3.30: OpenGL 3.3, and what a shader for OpenGL is written in that names no version).\n", targets.Output);
        Assert.Contains("\nFor the target glsl with --compiler glslc, --arch glsl, and no --arch, is glsl-4.50 (GLSL 4.50: OpenGL 4.5, and what a shader for Vulkan is written in that names no version).\n", targets.Output);
        // The table of what goes with what, and what a command line has without the option.
        Assert.Contains("\nFor the target glsl, --target names the graphics API the shaders are compiled for, always with its version, which says what --arch it takes:\n  --target opengl-2.0   OpenGL 2.0: glsl-1.10; without --arch: glsl-1.10\n  --target opengl-2.1   OpenGL 2.1: glsl-1.10, glsl-1.20; without --arch: glsl-1.20\n", targets.Output);
        Assert.Contains("\n  --target gles-3.0     OpenGL ES 3.0: glsl-es-1.00, glsl-es-3.00; without --arch: glsl-es-3.00\n", targets.Output);
        Assert.Contains("\n  --target vulkan-1.4   Vulkan 1.4: glsl-4.20, glsl-4.30, glsl-4.40, glsl-4.50, glsl-4.60, glsl-es-3.10, glsl-es-3.20; without --arch: glsl-4.50\n", targets.Output);
        Assert.Contains("\nFor the target glsl, each compiler compiles for its graphics APIs alone: --compiler driver for OpenGL and OpenGL ES, --compiler glslc for Vulkan.\n", targets.Output);
        Assert.Contains("\nFor the target glsl, no --target is the oldest graphics API of the compiler that takes the version of the language: --target opengl-3.3 (OpenGL 3.3) for glsl-3.30.\n", targets.Output);
        Assert.Contains("\n  --target d3d-9        Direct3D 9: hlsl-1.1, hlsl-1.2, hlsl-1.3, hlsl-1.4, hlsl-2.0, hlsl-2.b, hlsl-2.a, hlsl-3.0; without --arch: hlsl-3.0\n", targets.Output);
        Assert.Contains("\nFor the target hlsl, no --target is the oldest graphics API that takes the version of the language: --target d3d-11 (Direct3D 11) for hlsl-5.0.\n", targets.Output);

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
        Assert.Contains("Each compiles for its\n                             graphics APIs alone: driver for OpenGL and OpenGL ES,\n                             glslc for Vulkan (--target opengl-3.3, gles-3.0,\n                             vulkan-1.0).", help.Output);
        Assert.Contains("opengl-3.3 for glsl-3.30, gles-3.0 for\n                             glsl-es-3.00, vulkan-1.0 with glslc,", help.Output);
        Assert.Contains("There is no glsl-3.00: that number is one\n                             of GLSL ES, glsl-es-3.00.", help.Output);
    }
}

using CS2X.Core.Platforms;
using CS2X.Core.Targets;
using CS2X.Emitter.BrightScript;
using CS2X.Emitter.C;
using CS2X.Emitter.GLSL;
using CS2X.Emitter.HLSL;
using CS2X.Emitter.Java;
using CS2X.Emitter.Metal;
using CS2X.Emitter.JS;
using CS2X.Emitter.Python;
using System.Text.RegularExpressions;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of targets (AGENTS.md, "Targets and Platforms"): the target is the output a program is
/// transpiled to. No option names it: the compiler does ("cs2x --compiler javac" is Java, and a
/// command line without a compiler is C). "--target" named it once; it is the graphics API of
/// a shader build now ("--target d3d"), an error with every other target, and the name of a
/// target there is refused with the compiler that stands in its place. What a program runs on is the platform,
/// "cs2x --platform", and has its own tests (PlatformTests). The words are not interchangeable:
/// a target given as the platform is an error that says how the target is named.
/// </summary>
public sealed class TargetTests
{
    private static string Project => TestEnvironment.ProgramDirectory("Apps/HelloWorld");

    private static string FreshDirectory(string name)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "targets", TestEnvironment.PathName(name));
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        return directory;
    }

    // ---- The model --------------------------------------------------------------------------------

    [Fact]
    public void C_is_the_first_target_and_the_one_a_command_line_gets_without_a_compiler()
    {
        Target target = CS2X.CLI.Program.Targets[0];
        Assert.Same(CCompiler.Target, target);
        Assert.Equal(new[] { "c", "js", "java", "python", "brightscript", "hlsl", "glsl", "metal" }, CS2X.CLI.Program.Targets.Select(each => each.Name));
        Assert.Equal("c", target.Name);
        Assert.Equal("native platforms (an operating system on a CPU) and hosted platforms (WebAssembly, asm.js, Native Client)", target.SupportedPlatforms);

        Assert.Same(target, Target.Find(CS2X.CLI.Program.Targets, "c"));
        Assert.Same(target, Target.Find(CS2X.CLI.Program.Targets, "C"));
        Assert.Null(Target.Find(CS2X.CLI.Program.Targets, "win-11 x64"));
        Assert.Null(Target.Find(CS2X.CLI.Program.Targets, "hlsl-5.0"));
    }

    [Fact]
    public void No_target_has_the_name_of_a_platform()
    {
        // The command line tells the two apart by name, to say which option a word belongs to.
        foreach (Target target in CS2X.CLI.Program.Targets) Assert.Null(TestEnvironment.FindPlatform(target.Name));
        foreach (string platform in PlatformCatalog.Names) Assert.Null(Target.Find(CS2X.CLI.Program.Targets, platform));
    }

    [Fact]
    public void A_target_name_is_lower_case_and_may_carry_a_version()
    {
        Assert.Equal("basic-2.0", new Target("basic-2.0", "", "", _ => false).Name); // a name may carry a version; no target of today has one
        Assert.Throws<ArgumentException>(() => new Target("C", "", "", _ => true));
        Assert.Throws<ArgumentException>(() => new Target("", "", "", _ => true));
        Assert.Throws<ArgumentException>(() => new Target("c 89", "", "", _ => true));
    }

    // ---- The compiler names the target ----------------------------------------------------------------

    [Theory]
    [InlineData(null, "c")]
    [InlineData("auto", "c")]
    [InlineData("gcc", "c")]
    [InlineData("clang", "c")]
    [InlineData("MSVC", "c")]
    [InlineData("gcc-14", "c")] // a C compiler with its version is that C compiler
    [InlineData("clang-20.1", "c")]
    [InlineData("MSVC-14.29", "c")]
    [InlineData("tcc", "c")] // a C compiler CS2X does not know by name is still a C compiler
    [InlineData("python", "c")] // the name of a language is no compiler: the Python that runs a program is cpython
    [InlineData("javac", "java")]
    [InlineData("JAVAC", "java")]
    [InlineData("javac-25", "java")]
    [InlineData("javac-17", "java")] // of the target, which refuses the release
    [InlineData("js", "js")]
    [InlineData("JS", "js")]
    [InlineData("js-chrome-41", "js")]
    [InlineData("js-firefox-40", "js")]
    [InlineData("js-safari-9", "js")]
    [InlineData("js-node-4", "js")]
    [InlineData("js-ie-6", "js")]
    [InlineData("cpython", "python")]
    [InlineData("cpython-3.4", "python")]
    [InlineData("CPython-2.7", "python")]
    [InlineData("brightscript", "brightscript")]
    [InlineData("fxc", "hlsl")]
    [InlineData("DXC", "hlsl")]
    public void The_compiler_names_the_target(string? compiler, string target)
    {
        Assert.Equal(target, BuildSelection.TargetOf(CS2X.CLI.Program.Targets, compiler).Name);
    }

    [Fact]
    public void No_two_targets_share_a_compiler_and_each_name_is_in_one_place()
    {
        // What decides that the compiler can name the output: a name belongs to one target.
        var owners = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (Target target in CS2X.CLI.Program.Targets)
        {
            foreach (string compiler in target.Compilers)
            {
                Assert.True(owners.TryAdd(compiler, target.Name), $"'{compiler}' is a compiler of {target.Name} and of {owners.GetValueOrDefault(compiler)}.");
                Assert.Same(target, BuildSelection.TargetOf(CS2X.CLI.Program.Targets, compiler));
                Assert.Null(TestEnvironment.FindPlatform(compiler));
            }
        }
        Assert.Equal(new[] { "gcc", "clang", "msvc" }, CCompiler.Target.Compilers);
        // The compilers of the hosted platforms are C compilers too, each for its platform; no other target has such.
        Assert.Equal(new[] { "emcc", "emcc-fastcomp", "nacl-gcc", "pnacl-clang" }, CCompiler.Target.PlatformCompilers);
        Assert.All(CS2X.CLI.Program.Targets.Skip(1), target => Assert.Empty(target.PlatformCompilers));
        foreach (string hosted in CCompiler.Target.PlatformCompilers)
        {
            Assert.True(owners.TryAdd(hosted, "c"), $"'{hosted}' is a compiler of two targets.");
            Assert.Same(CCompiler.Target, BuildSelection.TargetOf(CS2X.CLI.Program.Targets, hosted));
        }
        Assert.Equal(new[] { "js", "js-chrome-41", "js-firefox-40", "js-safari-9", "js-node-4" }, JSCompiler.Target.Compilers);
        Assert.Equal(new[] { JavaToolchain.CompilerName }, JavaCompiler.Target.Compilers);
        Assert.Equal(new[] { PythonCompiler.CompilerName }, PythonCompiler.Target.Compilers);
        Assert.Equal(new[] { BrightScriptCompiler.CompilerName }, BrightScriptCompiler.Target.Compilers);
        Assert.Equal(new[] { "fxc", "dxc" }, HlslCompiler.Target.Compilers);
        Assert.Equal(new[] { "driver", "glslc" }, GlslCompiler.Target.Compilers);
        Assert.Equal(("javac", "cpython", "brightscript", "js"), (JavaToolchain.CompilerName, PythonCompiler.CompilerName, BrightScriptCompiler.CompilerName, JSCompiler.CompilerName));

        Assert.Equal(new[] { MetalCompiler.CompilerName }, MetalCompiler.Target.Compilers);

        // The version of a language is behind the name of the compiler (java, python) or of the architecture (hlsl, glsl, metal).
        Assert.Equal(
            new[] { StandardPlace.None, StandardPlace.None, StandardPlace.Compiler, StandardPlace.Compiler, StandardPlace.None, StandardPlace.Architecture, StandardPlace.Architecture, StandardPlace.Architecture },
            CS2X.CLI.Program.Targets.Select(target => target.StandardIn));
    }

    public static TheoryData<string, string, string> Outputs() => new()
    {
        // compiler, platform, a file of the output
        { "", "", "HelloWorld.c" },
        { "javac", "", "src/program/Program.java" },
        { "javac-25", "linux-standard-6 arm64", "src/program/Program.java" },
        { "js", "", "HelloWorld.js" },
        { "js", "es6", "HelloWorld.js" },
        { "js-chrome-41", "", "HelloWorld.js" },
        { "js-firefox-40", "", "HelloWorld.js" },
        { "js-safari-9", "", "HelloWorld.js" },
        { "js-node-4", "", "HelloWorld.js" },
        { "cpython", "", "HelloWorld.py" },
        { "cpython-3.4", "win-11", "HelloWorld.py" },
        { "cpython-2.7", "linux-standard-6", "HelloWorld.py" },
        { "brightscript", "", "source/HelloWorld.brs" },
        { "brightscript", "roku-9.4", "source/HelloWorld.brs" }
    };

    [Theory]
    [MemberData(nameof(Outputs))]
    public void Each_compiler_writes_the_output_of_its_language(string compiler, string platform, string file)
    {
        // With --output-type exe-source nothing is compiled, so every row runs on a machine without the compiler; the
        // files are the ones a build without the option writes before it compiles.
        string[] extensions = { ".c", ".java", ".js", ".py", ".brs" };
        string extension = Path.GetExtension(file);
        foreach (bool sourceOnly in new[] { true, false })
        {
            // Without it a C program and a Java program are built (no compiler is the C compiler "auto"); the others are source either way.
            if (!sourceOnly && (compiler.Length == 0 || compiler.StartsWith("javac", StringComparison.Ordinal))) continue;
            string directory = FreshDirectory("output-" + (compiler.Length == 0 ? "none" : compiler) + "-" + (platform.Length == 0 ? "auto" : platform) + (sourceOnly ? "-source" : ""));
            var arguments = new List<string> { Project, "-o", directory, "--quiet" };
            if (compiler.Length > 0) arguments.AddRange(new[] { "--compiler", compiler });
            if (platform.Length > 0) arguments.AddRange(new[] { "--platform", platform });
            if (sourceOnly) arguments.AddRange(new[] { "--output-type", "exe-source" });
            TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(arguments.ToArray());
            Assert.True(written.ExitCode == 0, written.Error);
            Assert.Equal("", written.Error);
            Assert.True(File.Exists(Path.Combine(directory, file.Replace('/', Path.DirectorySeparatorChar))), file);

            // The source of that language, and of no other.
            string[] sources = Directory.GetFiles(directory, "*", SearchOption.AllDirectories).Select(Path.GetExtension).Where(each => extensions.Contains(each)).Distinct().ToArray()!;
            Assert.Equal(new[] { extension }, sources);
            Assert.Empty(Directory.GetFiles(directory, "*.exe", SearchOption.AllDirectories));
            Assert.Empty(Directory.GetFiles(directory, "*.jar", SearchOption.AllDirectories));
        }
    }

    [Theory]
    [InlineData("fxc", "hlsl-5.0")]
    [InlineData("fxc", "hlsl-3.0")]
    [InlineData("dxc", "hlsl-6.0")]
    public void A_compiler_of_HLSL_writes_the_shaders_of_a_project(string compiler, string architecture)
    {
        string directory = FreshDirectory("output-" + compiler + "-" + architecture);
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(HlslTestEnvironment.ProjectDirectory("Simple"), "-o", directory, "--quiet", "--compiler", compiler, "--arch", architecture, "--output-type", "source");
        Assert.True(written.ExitCode == 0, written.Error);
        Assert.Equal(new[] { "Simple.hlsl" }, Directory.GetFiles(directory, "*", SearchOption.AllDirectories).Select(Path.GetFileName));
    }

    [Fact]
    public void The_C_compilers_and_no_compiler_generate_the_same_C()
    {
        string without = FreshDirectory("default");
        Assert.Equal(0, TestEnvironment.CommandLine(Project, "-o", without, "--quiet", "--output-type", "exe-source").ExitCode);
        string text = File.ReadAllText(Path.Combine(without, "HelloWorld.c"));
        Assert.Empty(Directory.GetFiles(without, "*", SearchOption.AllDirectories).Where(file => Path.GetExtension(file) is ".exe" or ".obj" or ".o" or ""));
        foreach (string compiler in new[] { "auto", "clang", "msvc", "gcc" })
        {
            string with = FreshDirectory("named-" + compiler);
            Assert.Equal(0, TestEnvironment.CommandLine(Project, "-o", with, "--quiet", "--compiler", compiler, "--output-type", "exe-source", "--platform", "linux-standard-6", "--arch", "x64").ExitCode);
            Assert.Empty(Directory.GetFiles(with, "*", SearchOption.AllDirectories).Where(file => Path.GetExtension(file) is ".exe" or ".obj" or ".o" or ""));
        }
        // The compiler of a build that writes the source alone only names the target: none is looked for, and the C is the same.
        string named = FreshDirectory("source-alone");
        Assert.Equal(0, TestEnvironment.CommandLine(Project, "-o", named, "--quiet", "--compiler", "auto", "--output-type", "EXE-SOURCE").ExitCode);
        Assert.Equal(text, File.ReadAllText(Path.Combine(named, "HelloWorld.c")));
    }

    [Fact]
    public void The_compiler_and_the_platform_are_given_side_by_side()
    {
        string directory = FreshDirectory("with-platform");
        Assert.Equal(0, TestEnvironment.CommandLine(Project, "-o", directory, "--quiet", "--platform", "win-10 x64", "--compiler", "msvc", "--output-type", "exe-source").ExitCode);
        string text = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "HelloWorld.c")));
        Assert.Contains(" * Platform: win-10 x64 (Windows 10, x64). ", text);
    }

    // ---- --output-type exe-source: the source alone ---------------------------------------------------

    [Theory]
    [InlineData(null)]
    [InlineData("auto")]
    [InlineData("javac")]
    [InlineData("js")]
    [InlineData("cpython")]
    [InlineData("brightscript")]
    public void The_source_alone_is_not_for_a_build_that_runs_the_program(string? name)
    {
        string[] compiler = name == null ? Array.Empty<string>() : new[] { "--compiler", name };
        foreach (bool first in new[] { true, false })
        {
            string directory = FreshDirectory("source-alone-run-" + string.Join("-", compiler).Replace("--", "") + (first ? "" : "-after"));
            var arguments = new List<string> { Project, "-o", directory };
            arguments.AddRange(compiler);
            arguments.AddRange(first ? new[] { "--output-type", "exe-source", "--run" } : new[] { "--run", "--output-type", "exe-source" });
            TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());
            Assert.Equal(2, refused.ExitCode);
            Assert.Equal("", refused.Output);
            Assert.Equal("cs2x: option '--run' is not for a build with --output-type exe-source: it writes the source and does not run the compiler, and --run needs the program built. Leave one of them out.\n", refused.Error);
            Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
        }
    }

    [Fact]
    public void The_source_alone_is_the_Java_files_and_no_jar_and_needs_no_JDK()
    {
        string directory = FreshDirectory("source-alone-java");
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(Project, "--compiler", "javac", "--output-type", "exe-source", "-o", directory);
        Assert.Equal(0, written.ExitCode);
        Assert.DoesNotContain("built ", written.Output);
        Assert.Empty(Directory.GetFiles(directory, "*.jar", SearchOption.AllDirectories));
        Assert.Empty(Directory.GetFiles(directory, "*.class", SearchOption.AllDirectories));
        Assert.NotEmpty(Directory.GetFiles(directory, "*.java", SearchOption.AllDirectories));
    }

    // ---- --target is the graphics API of a shader build, and nothing else -----------------------------

    /// <summary>The graphics APIs of the three shader targets as a message lists them.</summary>
    private const string ShaderApis = "--compiler fxc or dxc: d3d-8, d3d-8.1, d3d-9, d3d-10, d3d-10.1, d3d-11, d3d-12 (Direct3D); vulkan-1.0, vulkan-1.1, vulkan-1.2, vulkan-1.3 (Vulkan); without the option it is the oldest one that takes the version of the language, and never d3d-8 or d3d-8.1; " +
        "--compiler driver or glslc: opengl-2.0, opengl-2.1, opengl-3.0, opengl-3.1, opengl-3.2, opengl-3.3, opengl-4.0, opengl-4.1, opengl-4.2, opengl-4.3, opengl-4.4, opengl-4.5, opengl-4.6 (OpenGL, with --compiler driver); " +
        "gles-2.0, gles-3.0, gles-3.1, gles-3.2 (OpenGL ES, with --compiler driver); vulkan-1.0, vulkan-1.1, vulkan-1.2, vulkan-1.3, vulkan-1.4 (Vulkan, with --compiler glslc); without the option it is the oldest one of the compiler that takes the version of the language; " +
        "--compiler metal: metal-1.1, metal-1.2, metal-2.0, metal-2.1, metal-2.2, metal-2.3, metal-2.4, metal-3.0, metal-3.1, metal-3.2, metal-4.0, metal-4.1 (Metal); without the option it is the oldest one that takes the version of the language";

    /// <summary>What a message says "--target" is for, behind what it refuses.</summary>
    private const string ForShaders = "--target is for a shader build alone, where it names the graphics API the shaders are compiled for, with its version (" + ShaderApis + ").";

    private const string ForShadersOnly = "it is for a shader build alone, where it names the graphics API the shaders are compiled for, with its version (" + ShaderApis + "). The output is named by the compiler; run 'cs2x targets'.";

    [Fact]
    public void The_graphics_APIs_are_a_table_of_the_shader_targets_and_of_no_other()
    {
        foreach (Target target in CS2X.CLI.Program.Targets.Where(target => !ReferenceEquals(target, HlslCompiler.Target) && !ReferenceEquals(target, GlslCompiler.Target) && !ReferenceEquals(target, MetalCompiler.Target)))
        {
            Assert.Empty(target.GraphicsApis);
            Assert.Null(target.DefaultGraphicsApi);
            Assert.Null(BuildSelection.ResolveGraphicsApi(target, CS2X.CLI.Program.Targets, null, out string? none));
            Assert.Null(none);
        }

        // Every API is named in one of its versions.
        Assert.Equal(
            new[] { ("d3d-8", "Direct3D 8", true), ("d3d-8.1", "Direct3D 8.1", true), ("d3d-9", "Direct3D 9", true), ("d3d-10", "Direct3D 10", true), ("d3d-10.1", "Direct3D 10.1", true), ("d3d-11", "Direct3D 11", true), ("d3d-12", "Direct3D 12", true),
                ("vulkan-1.0", "Vulkan 1.0", true), ("vulkan-1.1", "Vulkan 1.1", true), ("vulkan-1.2", "Vulkan 1.2", true), ("vulkan-1.3", "Vulkan 1.3", true), ("vulkan-1.4", "Vulkan 1.4", false) },
            HlslCompiler.Target.GraphicsApis.Select(api => (api.Name, api.Description, api.Supported)));
        Assert.Equal(
            "opengl-2.0 opengl-2.1 opengl-3.0 opengl-3.1 opengl-3.2 opengl-3.3 opengl-4.0 opengl-4.1 opengl-4.2 opengl-4.3 opengl-4.4 opengl-4.5 opengl-4.6 gles-2.0 gles-3.0 gles-3.1 gles-3.2 vulkan-1.0 vulkan-1.1 vulkan-1.2 vulkan-1.3 vulkan-1.4",
            string.Join(" ", GlslCompiler.Target.GraphicsApis.Select(api => api.Name)));
        Assert.All(GlslCompiler.Target.GraphicsApis, api => Assert.True(api.Supported));
        Assert.Same(GlslCompiler.GraphicsApis, GlslCompiler.Target.GraphicsApis);
        Assert.Same(HlslCompiler.GraphicsApis, HlslCompiler.Target.GraphicsApis);
        Assert.Equal("--target", BuildSelection.GraphicsApiOption);

        foreach (GraphicsApi api in HlslCompiler.GraphicsApis.Concat(GlslCompiler.GraphicsApis))
        {
            // The name is the API and its version, and the API takes at least one version of the language of its target.
            Assert.StartsWith(api.Family + "-", api.Name);
            Assert.Equal(api.Name, api.Family + "-" + api.Major + (api.Family == "d3d" && api.Minor == 0 ? "" : "." + api.Minor));
            Assert.StartsWith(api.FamilyDescription + " ", api.Description);
            Assert.NotEmpty(api.Standards);
            Target target = HlslCompiler.GraphicsApis.Contains(api) ? HlslCompiler.Target : GlslCompiler.Target;
            Assert.All(api.Standards, name => Assert.Contains(target.Standards, standard => standard.Name == name));
            Assert.Contains(target.StandardOf(api, null)!.Name, api.Standards);

            // No graphics API has the name of a target, of a platform or of a compiler: a word is one thing. Nor has an API without its version.
            foreach (string word in new[] { api.Name, api.Family })
            {
                Assert.Null(Target.Find(CS2X.CLI.Program.Targets, word));
                Assert.Null(TestEnvironment.FindPlatform(word));
                Assert.Same(CCompiler.Target, BuildSelection.TargetOf(CS2X.CLI.Program.Targets, word));
                Assert.Equal(word, word.ToLowerInvariant());
            }
        }

        // Every version of the language of a shader target is taken by an API that is built.
        foreach (Target target in new[] { HlslCompiler.Target, GlslCompiler.Target })
        {
            Assert.All(target.Standards, standard => Assert.Contains(target.GraphicsApis, api => api.Supported && api.Takes(standard)));
        }
    }

    [Theory]
    // The versions of HLSL each Direct3D takes, and the one of a command line that names the API alone.
    [InlineData("d3d-9", "hlsl-1.1 hlsl-1.2 hlsl-1.3 hlsl-1.4 hlsl-2.0 hlsl-2.b hlsl-2.a hlsl-3.0", "hlsl-3.0")]
    [InlineData("d3d-10", "hlsl-4.0", "hlsl-4.0")]
    [InlineData("d3d-10.1", "hlsl-4.0 hlsl-4.1", "hlsl-4.1")]
    [InlineData("d3d-11", "hlsl-4.0 hlsl-4.1 hlsl-5.0", "hlsl-5.0")]
    [InlineData("d3d-12", "hlsl-5.0 hlsl-5.1 hlsl-6.0 hlsl-6.1 hlsl-6.2 hlsl-6.3 hlsl-6.4 hlsl-6.5 hlsl-6.6 hlsl-6.7 hlsl-6.8 hlsl-6.9", "hlsl-6.0")]
    [InlineData("vulkan-1.0", "hlsl-6.0 hlsl-6.1 hlsl-6.2 hlsl-6.3 hlsl-6.4 hlsl-6.5 hlsl-6.6 hlsl-6.7 hlsl-6.8 hlsl-6.9", "hlsl-6.0")]
    [InlineData("vulkan-1.3", "hlsl-6.0 hlsl-6.1 hlsl-6.2 hlsl-6.3 hlsl-6.4 hlsl-6.5 hlsl-6.6 hlsl-6.7 hlsl-6.8 hlsl-6.9", "hlsl-6.0")]
    public void A_version_of_Direct3D_or_Vulkan_takes_its_versions_of_HLSL(string name, string standards, string own)
    {
        Target target = HlslCompiler.Target;
        GraphicsApi api = target.GraphicsApis.Single(each => each.Name == name);
        Assert.Equal(standards, string.Join(" ", api.Standards));
        Assert.Equal(own, target.StandardOf(api, null)!.Name);

        foreach (LanguageStandard standard in target.Standards)
        {
            GraphicsApi? resolved = BuildSelection.ResolveGraphicsApi(target, CS2X.CLI.Program.Targets, name.ToUpperInvariant(), null, standard, out LanguageStandard? with, out string? error);
            if (api.Takes(standard))
            {
                Assert.Same(api, resolved);
                Assert.Same(standard, with);
                Assert.Null(error);
            }
            else
            {
                Assert.Null(resolved);
                Assert.StartsWith($"option '--arch {target.WordOf(standard)}' does not go with '--target {name}': {api.Description} takes ", error);
            }
        }

        // The API alone: its own version of HLSL.
        Assert.Same(api, BuildSelection.ResolveGraphicsApi(target, CS2X.CLI.Program.Targets, name, null, null, out LanguageStandard? alone, out string? none));
        Assert.Null(none);
        Assert.Equal(own, alone!.Name);
    }

    [Theory]
    // Without "--target": the oldest API that takes the version.
    [InlineData(null, "hlsl-1.1", "d3d-9")]
    [InlineData(null, "hlsl-2.a", "d3d-9")]
    [InlineData(null, "hlsl-3.0", "d3d-9")]
    [InlineData(null, "hlsl-4.0", "d3d-10")]
    [InlineData(null, "hlsl-4.1", "d3d-10.1")]
    [InlineData(null, "hlsl-5.0", "d3d-11")]
    [InlineData(null, null, "d3d-11")]
    [InlineData("fxc", null, "d3d-11")]
    [InlineData(null, "hlsl-5.1", "d3d-12")]
    [InlineData(null, "hlsl-6.0", "d3d-12")]
    [InlineData("dxc", null, "d3d-12")]
    [InlineData(null, "hlsl-6.9", "d3d-12")]
    [InlineData(null, "glsl-1.10", "opengl-2.0")]
    [InlineData(null, "glsl-1.20", "opengl-2.1")]
    [InlineData(null, "glsl-1.30", "opengl-3.0")]
    [InlineData(null, "glsl-1.40", "opengl-3.1")]
    [InlineData(null, "glsl-1.50", "opengl-3.2")]
    [InlineData(null, "glsl-3.30", "opengl-3.3")]
    [InlineData(null, null, "opengl-3.3")]
    [InlineData("driver", null, "opengl-3.3")]
    [InlineData("driver", "glsl-4.60", "opengl-4.6")]
    [InlineData("driver", "glsl-es-1.00", "gles-2.0")]
    [InlineData(null, "glsl-es-3.00", "gles-3.0")]
    [InlineData("driver", "glsl-es-3.20", "gles-3.2")]
    [InlineData("glslc", null, "vulkan-1.0")]
    [InlineData("glslc", "glsl-4.60", "vulkan-1.0")]
    [InlineData("glslc", "glsl-es-3.10", "vulkan-1.0")]
    public void Without_the_option_the_graphics_API_is_the_oldest_that_takes_the_version(string? compiler, string? standardName, string expected)
    {
        Target target = (standardName ?? compiler ?? expected).StartsWith("glsl") || compiler is "driver" or "glslc" || expected.StartsWith("opengl") ? GlslCompiler.Target : HlslCompiler.Target;
        LanguageStandard? standard = standardName == null ? null : target.Standards.Single(each => each.Name == standardName);
        GraphicsApi? api = BuildSelection.ResolveGraphicsApi(target, CS2X.CLI.Program.Targets, null, compiler, standard, out LanguageStandard? with, out string? error);
        Assert.Null(error);
        Assert.Equal(expected, api!.Name);
        Assert.Equal(standardName ?? target.DefaultStandardOf(compiler)!.Name, with!.Name);
        Assert.True(api.Takes(with));
    }

    [Fact]
    public void A_graphics_API_without_its_version_is_refused_with_its_versions()
    {
        (Target Target, string Word, string Error)[] refused =
        {
            (HlslCompiler.Target, "d3d", "graphics API 'd3d' (--target) has no version: --target names Direct3D in one of its versions, which says what the shaders may be written in. The versions are: d3d-8, d3d-8.1, d3d-9, d3d-10, d3d-10.1, d3d-11, d3d-12."),
            (HlslCompiler.Target, "D3D", "graphics API 'd3d' (--target) has no version: --target names Direct3D in one of its versions, which says what the shaders may be written in. The versions are: d3d-8, d3d-8.1, d3d-9, d3d-10, d3d-10.1, d3d-11, d3d-12."),
            (HlslCompiler.Target, "vulkan", "graphics API 'vulkan' (--target) has no version: --target names Vulkan in one of its versions, which says what the shaders may be written in. The versions are: vulkan-1.0, vulkan-1.1, vulkan-1.2, vulkan-1.3."),
            (GlslCompiler.Target, "opengl", "graphics API 'opengl' (--target) has no version: --target names OpenGL in one of its versions, which says what the shaders may be written in. The versions are: opengl-2.0, opengl-2.1, opengl-3.0, opengl-3.1, opengl-3.2, opengl-3.3, opengl-4.0, opengl-4.1, opengl-4.2, opengl-4.3, opengl-4.4, opengl-4.5, opengl-4.6."),
            (GlslCompiler.Target, "gles", "graphics API 'gles' (--target) has no version: --target names OpenGL ES in one of its versions, which says what the shaders may be written in. The versions are: gles-2.0, gles-3.0, gles-3.1, gles-3.2."),
            (GlslCompiler.Target, "vulkan", "graphics API 'vulkan' (--target) has no version: --target names Vulkan in one of its versions, which says what the shaders may be written in. The versions are: vulkan-1.0, vulkan-1.1, vulkan-1.2, vulkan-1.3, vulkan-1.4.")
        };
        foreach ((Target target, string word, string expected) in refused)
        {
            Assert.Null(BuildSelection.ResolveGraphicsApi(target, CS2X.CLI.Program.Targets, word, out string? error));
            Assert.Equal(expected, error);
        }

        // A version there is no row for is a word like any other.
        const string known = "The graphics APIs of the target hlsl are: d3d-8, d3d-8.1, d3d-9, d3d-10, d3d-10.1, d3d-11, d3d-12 (Direct3D); vulkan-1.0, vulkan-1.1, vulkan-1.2, vulkan-1.3 (Vulkan); without the option it is the oldest one that takes the version of the language, and never d3d-8 or d3d-8.1.";
        Assert.Null(BuildSelection.ResolveGraphicsApi(HlslCompiler.Target, CS2X.CLI.Program.Targets, "d3d-13", out string? unknown));
        Assert.Equal("unknown graphics API 'd3d-13' (--target). " + known, unknown);
        // Direct3D 8 and 8.1 are built when they are named, and no command line without the option is for them:
        // a shader of HLSL 1.1 is one for Direct3D 9 there.
        foreach (string old in new[] { "d3d-8", "D3D-8.1" })
        {
            GraphicsApi? named = BuildSelection.ResolveGraphicsApi(HlslCompiler.Target, CS2X.CLI.Program.Targets, old, out string? none);
            Assert.Null(none);
            Assert.True(named!.OnlyWhenNamed);
            Assert.Equal((8, old.EndsWith(".1", StringComparison.Ordinal) ? 1 : 0), (named.Major, named.Minor));
        }
        Assert.Equal(new[] { "d3d-8", "d3d-8.1" }, HlslCompiler.GraphicsApis.Where(api => api.OnlyWhenNamed).Select(api => api.Name));
        Assert.Equal(new[] { "hlsl-1.1" }, HlslCompiler.GraphicsApis[0].Standards);
        Assert.Equal(new[] { "hlsl-1.1", "hlsl-1.2", "hlsl-1.3", "hlsl-1.4" }, HlslCompiler.GraphicsApis[1].Standards);
        foreach (string version in new[] { "hlsl-1.1", "hlsl-1.4" })
        {
            Assert.Equal("d3d-9", HlslCompiler.Target.DefaultGraphicsApiOf("fxc", HlslCompiler.Target.Standards.First(standard => standard.Name == version))!.Name);
        }
    }

    [Theory]
    [InlineData("c", "no --compiler, or --compiler gcc, clang, msvc or auto")]
    [InlineData("C", "no --compiler, or --compiler gcc, clang, msvc or auto")]
    [InlineData("js", "--compiler js, or the compiler of one engine: js-chrome-41, js-firefox-40, js-safari-9, js-node-4")]
    [InlineData("java", "--compiler javac")]
    [InlineData("JAVA", "--compiler javac")]
    [InlineData("python", "--compiler cpython")]
    [InlineData("brightscript", "--compiler brightscript")]
    [InlineData("hlsl", "--compiler fxc or dxc")]
    [InlineData("glsl", "--compiler driver or glslc")]
    public void The_name_of_a_target_given_as_the_target_is_refused_with_the_compiler_that_names_it(string value, string namedBy)
    {
        // "--target" named the output once. With no compiler, with other options on either side, with the compiler that
        // names that output already, and with the compiler of a shader build: the same message.
        string name = value.ToLowerInvariant();
        var forms = new List<string[]>
        {
            new[] { "--target", value },
            new[] { "--platform", "win-11", "--target", value, "--quiet" },
            new[] { "--compiler", "javac", "--target", value },
            new[] { "--target", value, "--compiler", "fxc", "--arch", "hlsl-5.0" }
        };
        foreach (string[] form in forms)
        {
            string directory = FreshDirectory("target-" + value + "-" + forms.IndexOf(form));
            TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(new[] { Project, "-o", directory }.Concat(form).ToArray());
            Assert.Equal(2, refused.ExitCode);
            Assert.Equal("", refused.Output);
            Assert.Equal($"cs2x: option '--target {name}' does not name the output: the compiler does. In place of --target {name}: {namedBy}. {ForShaders}\n", refused.Error);
            Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
        }
    }

    [Theory]
    [InlineData(null, "c", "d3d-11")] // the graphics API that is built, but no shader build
    [InlineData(null, "c", "d3d")]
    [InlineData(null, "c", "vulkan-1.0")]
    [InlineData(null, "c", "cg")] // no graphics API of any target
    [InlineData(null, "c", "win-11")] // a platform
    [InlineData(null, "c", "javac")] // a compiler
    [InlineData("clang", "c", "d3d-9")]
    [InlineData("javac", "java", "d3d-12")]
    [InlineData("javac-25", "java", "opengl-3.3")]
    [InlineData("js", "js", "gles-2.0")]
    [InlineData("js-node-4", "js", "es6")]
    [InlineData("cpython", "python", "D3D")]
    [InlineData("cpython-2.7", "python", "metal")]
    [InlineData("brightscript", "brightscript", "d3d-11")]
    public void The_target_option_is_refused_for_a_build_that_is_no_shader_build(string? compiler, string target, string value)
    {
        string directory = FreshDirectory("target-not-shaders-" + (compiler ?? "none") + "-" + value);
        var arguments = new List<string> { Project, "-o", directory };
        if (compiler != null) arguments.AddRange(new[] { "--compiler", compiler });
        arguments.AddRange(new[] { "--target", value });
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());

        Assert.Equal(2, refused.ExitCode);
        Assert.Equal("", refused.Output);
        Assert.Equal($"cs2x: option '--target {value}' is not for the target '{target}': {ForShadersOnly}\n", refused.Error);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    [Theory]
    [InlineData(new string[0], "--target")]
    [InlineData(new[] { "--compiler", "fxc" }, "--target")]
    [InlineData(new[] { "--compiler", "javac" }, "--target")]
    public void The_target_option_needs_a_value(string[] before, string option)
    {
        string directory = FreshDirectory("target-no-value-" + before.Length);
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(new[] { Project, "-o", directory }.Concat(before).Append(option).ToArray());
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal("cs2x: option '--target' needs a value.\n", refused.Error);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    [Theory]
    [InlineData("c", "no --compiler, or --compiler gcc, clang, msvc or auto")]
    [InlineData("js", "--compiler js, or the compiler of one engine: js-chrome-41, js-firefox-40, js-safari-9, js-node-4")]
    [InlineData("JAVA", "--compiler javac")]
    [InlineData("python", "--compiler cpython")]
    [InlineData("brightscript", "--compiler brightscript")]
    [InlineData("hlsl", "--compiler fxc or dxc")]
    [InlineData("glsl", "--compiler driver or glslc")]
    public void A_target_given_as_the_platform_is_an_error_that_says_how_the_target_is_named(string target, string namedBy)
    {
        string directory = FreshDirectory("target-as-platform-" + target);
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Project, "-o", directory, "--platform", target);

        Assert.Equal(2, refused.ExitCode);
        Assert.Equal(
            $"cs2x: '{target}' is a target, not a platform. The compiler names the target: {namedBy}. --platform names what the program runs on; the platforms are: {string.Join(", ", PlatformCatalog.Names)}.\n",
            refused.Error);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
        Assert.Equal(namedBy, Target.Find(CS2X.CLI.Program.Targets, target)!.NamedBy);
    }

    // ---- One compiler for a run -------------------------------------------------------------------
    // A run builds with one compiler (AGENTS.md, "Targets and Platforms"): another compiler is another run.

    [Theory]
    [InlineData("--compiler", "clang,msvc")]
    [InlineData("-c", "gcc,clang")]
    [InlineData("--compiler", "clang,")]
    [InlineData("--compiler", "javac,gcc")]
    [InlineData("--compiler", "fxc,dxc")]
    [InlineData("-c", "js,js-node-4")]
    [InlineData("--compiler", "cpython-3.4,cpython-2.7")]
    public void A_list_of_compilers_is_refused(string option, string names)
    {
        string directory = FreshDirectory("compiler-list-" + names.Replace(',', '-'));
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Project, "-o", directory, option, names, "--run");

        Assert.Equal(2, refused.ExitCode);
        Assert.Equal($"cs2x: option '{option}' names one compiler, and '{names}' is a list. A run builds with one compiler; another compiler is another run of cs2x.\n", refused.Error);
        Assert.Equal("", refused.Output);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    [Theory]
    [InlineData("--compiler", "clang", "--compiler", "msvc")]
    [InlineData("--compiler", "clang", "-c", "clang")]
    [InlineData("-c", "auto", "--compiler", "clang")]
    [InlineData("--compiler", "javac", "--compiler", "cpython")]
    [InlineData("--compiler", "js", "-c", "js")]
    public void The_compiler_option_given_twice_is_refused(string first, string firstName, string second, string secondName)
    {
        string directory = FreshDirectory("compiler-twice-" + firstName + "-" + secondName + "-" + second.TrimStart('-'));
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Project, "-o", directory, first, firstName, second, secondName);

        Assert.Equal(2, refused.ExitCode);
        Assert.Equal($"cs2x: option '{second}' is given twice. A run builds with one compiler; another compiler is another run of cs2x.\n", refused.Error);
        Assert.Equal("", refused.Output);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    /// <summary>The compilers of every target, as the message for a word that is none lists them.</summary>
    private const string EveryCompiler = "gcc, clang, msvc, and for one platform each emcc, emcc-fastcomp, nacl-gcc, pnacl-clang (the target c); " +
        "js, js-chrome-41, js-firefox-40, js-safari-9, js-node-4 (the target js); javac (which is javac-25), javac-25 (the target java); " +
        "cpython (which is cpython-3.4), cpython-3.4, cpython-2.7 (the target python); brightscript (the target brightscript); " +
        "fxc, dxc (the target hlsl); driver, glslc (the target glsl); metal (the target metal); and auto, the compiler found for the platform";

    [Theory]
    [InlineData("all")] // "--compiler all" built with every compiler found, once: a name no compiler has
    [InlineData("bsc")]
    [InlineData("tcc")]
    [InlineData("MSVC-vs2022")] // the version of a C compiler is numbers alone
    [InlineData("emcc-3")] // the compiler of a hosted platform has no version
    [InlineData("auto-14")]
    [InlineData("hlsl-5.0")] // the version of a language, which is an architecture
    [InlineData("win-11")] // a platform
    [InlineData("vulkan")] // a graphics API
    public void A_word_that_is_no_compiler_is_refused_with_the_compilers_there_are(string word)
    {
        // Such a word was taken for the name of a C compiler and failed after the C was written, as a compiler this machine does not have.
        foreach (string[] more in new[] { Array.Empty<string>(), new[] { "--quiet" }, new[] { "--output-type", "exe-source" }, new[] { "--platform", "win-11", "--arch", "x64", "--run" } })
        {
            string directory = FreshDirectory("compiler-unknown-" + word);
            TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(new[] { Project, "-o", directory, "--compiler", word }.Concat(more).ToArray());

            Assert.Equal(2, refused.ExitCode);
            Assert.Equal($"cs2x: unknown compiler '{word}' (--compiler). {HintOf(word)}The compilers are: {EveryCompiler}. Run 'cs2x targets' for what each target is.\n", refused.Error);
            Assert.Equal("", refused.Output);
            Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
        }
        Assert.Equal(refusedBy(word), BuildSelection.UnknownCompiler(CS2X.CLI.Program.Targets, word.ToUpperInvariant()));

        static string refusedBy(string word) => $"unknown compiler '{word.ToUpperInvariant()}' (--compiler). {HintOf(word)}The compilers are: {EveryCompiler}. Run 'cs2x targets' for what each target is.";
    }

    /// <summary>What the C target says of a word that begins as msvc and is no compiler, with the space behind it; nothing for any other word of the theory above.</summary>
    private static string HintOf(string word) => word.StartsWith("msvc", StringComparison.OrdinalIgnoreCase) ? MsvcHint + " " : "";

    private const string GccHint = "A GCC of another name or at another place is named by the full path of its executable in the variable CS2X_GCC, with --compiler gcc. One of a version is named by its numbers alone, as gcc-14.";
    private const string ClangHint = "A Clang of another name or at another place is named by the full path of its executable in the variable CS2X_CLANG, with --compiler clang. One of a version is named by its numbers alone, as clang-20.";
    private const string EitherHint = "A GCC or Clang of another name or at another place is named by the full path of its executable in the variable CS2X_GCC or CS2X_CLANG, with --compiler gcc or clang. One of a version is named by its numbers alone, as gcc-14 or clang-20.";
    private const string MsvcHint = "A Visual C++ of a version is named by the numbers of its compiler toolset alone, as msvc-14 or msvc-14.44; another one is named by the full path of its vcvars64.bat in the variable CS2X_VCVARS, with --compiler msvc.";

    [Theory]
    [InlineData("gcc-14x", GccHint)] // a version is numbers alone
    [InlineData("GCC-", GccHint)]
    [InlineData("gcc-14.", GccHint)]
    [InlineData("gcc-.2", GccHint)]
    [InlineData("gcc-14-base", GccHint)]
    [InlineData("riscv64-linux-gnu-gcc", GccHint)]
    [InlineData("x86_64-linux-gnu-gcc-14", GccHint)]
    [InlineData("/usr/bin/gcc-14", GccHint)]
    [InlineData("clang-cl", ClangHint)]
    [InlineData("clang-18-rc1", ClangHint)]
    [InlineData("C:\\LLVM\\bin\\clang.exe", ClangHint)]
    [InlineData("/opt/tools/cc", EitherHint)]
    [InlineData("msvc-v143", MsvcHint)]
    [InlineData("msvc2022", MsvcHint)]
    public void A_C_compiler_of_another_name_or_place_is_refused_with_the_variable_that_names_it(string word, string hint)
    {
        // "--compiler" takes the names gcc, clang and msvc, each alone or with the version of the compiler in numbers
        // (gcc-14: CompilerVersionTests). Which GCC or Clang another name or a path is, a variable says.
        string directory = FreshDirectory("compiler-other-name");
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Project, "-o", directory, "--compiler", word);

        Assert.Equal(2, refused.ExitCode);
        Assert.Equal($"cs2x: unknown compiler '{word}' (--compiler). {hint} The compilers are: {EveryCompiler}. Run 'cs2x targets' for what each target is.\n", refused.Error);
        Assert.Equal("", refused.Output);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
        Assert.Equal(hint, CCompiler.NotAName(word));
        Assert.Equal(hint, CCompiler.Target.CompilerHint!(word));
        Assert.All(CS2X.CLI.Program.Targets.Skip(1), target => Assert.Null(target.CompilerHint));
        foreach (string none in new[] { "all", "bsc", "tcc", "python", "hlsl-5.0", "emcc-3", "auto-14" }) Assert.Null(CCompiler.NotAName(none));
    }

    [Theory]
    [InlineData("c", "no --compiler, or --compiler gcc, clang, msvc or auto")]
    [InlineData("java", "--compiler javac")]
    [InlineData("Python", "--compiler cpython")]
    [InlineData("hlsl", "--compiler fxc or dxc")]
    [InlineData("glsl", "--compiler driver or glslc")]
    public void The_name_of_a_target_given_as_the_compiler_is_refused_with_the_compiler_that_names_it(string word, string namedBy)
    {
        // "js" and "brightscript" are the two targets whose compiler has their name.
        string directory = FreshDirectory("compiler-target-" + word);
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Project, "-o", directory, "--compiler", word);

        Assert.Equal(2, refused.ExitCode);
        Assert.Equal($"cs2x: '{word}' is a target, not a compiler. The compiler names the target: {namedBy}.\n", refused.Error);
        Assert.Equal("", refused.Output);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
        Assert.Equal(namedBy, Target.Find(CS2X.CLI.Program.Targets, word)!.NamedBy);
    }

    [Fact]
    public void Every_compiler_of_a_target_is_known_as_one()
    {
        // No word, "auto", each compiler with and without its version, the compilers of the hosted platforms, in any case;
        // and a compiler with a version its target does not have, which the target itself refuses with its versions.
        Assert.Null(BuildSelection.UnknownCompiler(CS2X.CLI.Program.Targets, null));
        foreach (string word in new[] { "auto", "AUTO", "gcc", "Clang", "msvc", "emcc", "emcc-fastcomp", "nacl-gcc", "PNACL-CLANG", "js", "js-chrome-41", "javac", "javac-25", "cpython", "cpython-2.7", "CPython-3.4", "brightscript", "fxc", "DXC", "driver", "glslc", "javac-17", "cpython-3.13", "gcc-14", "GCC-14.2.0", "clang-20", "msvc-14", "MSVC-14.29.30133", "msvc-2022" })
        {
            Assert.Null(BuildSelection.UnknownCompiler(CS2X.CLI.Program.Targets, word));
        }
        foreach (Target target in CS2X.CLI.Program.Targets)
        {
            foreach (string compiler in target.Compilers) Assert.Null(BuildSelection.UnknownCompiler(CS2X.CLI.Program.Targets, compiler));
            foreach (LanguageStandard standard in target.Standards.Where(_ => target.StandardIn == StandardPlace.Compiler))
            {
                Assert.Null(BuildSelection.UnknownCompiler(CS2X.CLI.Program.Targets, target.WordOf(standard, target.Compilers[0])));
            }
        }
    }

    [Fact]
    public void The_command_line_lists_the_targets_and_the_platforms_apart()
    {
        TestEnvironment.CommandLineResult targets = TestEnvironment.CommandLine("targets");
        Assert.Equal(0, targets.ExitCode);
        Assert.StartsWith("c             C source (C89 as the baseline) and, with a C compiler, a program built from it; for native platforms (an operating system on a CPU) and hosted platforms (WebAssembly, asm.js, Native Client); named by: no --compiler, or --compiler gcc, clang, msvc or auto\n", targets.Output);
        Assert.Contains("\nThe compiler names the target. Without --compiler: c.\n", targets.Output);
        Assert.DoesNotContain("--std", targets.Output);
        // "--target" is there for the three targets that have graphics APIs, and for what it means there: in the line of
        // each, in the table of its APIs (a line for each with the versions it takes), and in what a command line without it means.
        string[] shaderTargets = { "hlsl", "glsl", "metal" };
        int apis = CS2X.CLI.Program.Targets.Where(target => shaderTargets.Contains(target.Name)).Sum(target => target.GraphicsApis.Count(api => api.Supported));
        Assert.Equal(45, apis);
        Assert.Equal(apis + 3 * 4, System.Text.RegularExpressions.Regex.Matches(targets.Output, "--target(?!-)").Count);
        // Which system has which API, for a platform that is named.
        Assert.Contains("\nFor the target hlsl, a platform that is named (--platform) has to have the graphics API: d3d-8, d3d-8.1, d3d-9 for Windows; d3d-10, d3d-10.1, d3d-11 for Windows Vista and later; d3d-12 for Windows 10 and later; " +
            "vulkan-1.0, vulkan-1.1, vulkan-1.2, vulkan-1.3 for Windows 7 and later, Linux and macOS (with MoltenVK, which a program brings).\n", targets.Output);
        Assert.Contains("\nFor the target glsl, a platform that is named (--platform) has to have the graphics API: opengl-2.0, opengl-2.1, opengl-3.2, opengl-3.3, opengl-4.0, opengl-4.1 for Windows, Linux and macOS; " +
            "opengl-3.0, opengl-3.1, opengl-4.2, opengl-4.3, opengl-4.4, opengl-4.5, opengl-4.6 for Windows and Linux; gles-2.0, gles-3.0, gles-3.1, gles-3.2 for Windows, Linux and macOS (with ANGLE, which a program brings); " +
            "vulkan-1.0, vulkan-1.1, vulkan-1.2, vulkan-1.3, vulkan-1.4 for Windows 7 and later, Linux and macOS (with MoltenVK, which a program brings).\n", targets.Output);
        // Metal is of the Mac alone, each version from the macOS it came with on.
        Assert.Contains("\nFor the target metal, a platform that is named (--platform) has to have the graphics API: metal-1.1 for OS X 10.11 and later; metal-1.2 for macOS 10.12 and later; " +
            "metal-2.0 for macOS 10.13 and later; metal-2.1 for macOS 10.14 and later; metal-2.2 for macOS 10.15 and later; metal-2.3 for macOS 11 and later; metal-2.4 for macOS 12 and later; " +
            "metal-3.0 for macOS 13 and later; metal-3.1 for macOS 14 and later; metal-3.2 for macOS 15 and later; metal-4.0 for macOS 26 and later; metal-4.1 for macOS 27 and later.\n", targets.Output);
        // "--target-extension" is there for the target that has extensions: each with what it allows and the version it is for.
        Assert.Equal(new[] { "hlsl", "glsl" }, CS2X.CLI.Program.Targets.Where(target => target.Extensions.Count > 0).Select(target => target.Name));
        Assert.Contains("\nFor the target hlsl, --target-extension <name>[,<name>...] turns on what a build leaves off until it is named, because not every implementation has it:\n" +
            "  --target-extension d3d-double          'double', which a Direct3D device computes with only where it has the feature for doubles (D3D11_FEATURE_DOUBLES, DoublePrecisionFloatShaderOps); for Direct3D with hlsl-5.0 and later alone\n" +
            "  --target-extension d3d-int64           'long' and 'ulong', which a Direct3D 12 device computes with only where it has the feature Int64ShaderOps; for Direct3D with hlsl-6.0 and later alone\n" +
            "  --target-extension vulkan-double       'double', which a Vulkan device computes with only where it has the feature shaderFloat64; for Vulkan alone\n" +
            "  --target-extension vulkan-int64        'long' and 'ulong', which a Vulkan device computes with only where it has the feature shaderInt64; for Vulkan alone\n" +
            "  --target-extension vulkan-geometry     a geometry function ([Geometry]), which a Vulkan device runs only where it has the feature geometryShader; for Vulkan alone\n" +
            "  --target-extension vulkan-tessellation a hull function and a domain function ([Hull], [Domain]), which a Vulkan device runs only where it has the feature tessellationShader; for Vulkan alone\n" +
            "  --target-extension d3d-mesh-shader     a mesh function and an amplification function ([Mesh], [Amplification]), which a Direct3D 12 device runs only where it has mesh shaders (MeshShaderTier); for Direct3D with hlsl-6.5 and later alone\n" +
            "  --target-extension vulkan-mesh-shader  a mesh function and an amplification function ([Mesh], [Amplification]), which a Vulkan device runs only where it has the extension VK_EXT_mesh_shader; for Vulkan with hlsl-6.5 and later alone\n" +
            "  --target-extension d3d-ray-tracing     the stages of ray tracing ([RayGeneration], [Miss], [ClosestHit], [AnyHit], [Intersection], [Callable]) and, from hlsl-6.5 on, a ray a function traces itself (RayQuery), which a Direct3D 12 device does only where it has DirectX Raytracing (RaytracingTier: 1.0 for the stages, 1.1 for a ray query); for Direct3D with hlsl-6.3 and later alone\n" +
            "  --target-extension vulkan-ray-query    a ray a function traces itself (RayQuery, from hlsl-6.5 on), and every scene of the stages of ray tracing, in whose SPIR-V dxc names ray queries; a Vulkan device takes either only where it has the extensions VK_KHR_ray_query and VK_KHR_acceleration_structure; for Vulkan with hlsl-6.3 and later alone\n" +
            "  --target-extension vulkan-ray-tracing  the stages of ray tracing ([RayGeneration], [Miss], [ClosestHit], [AnyHit], [Intersection], [Callable]), which a Vulkan device runs only where it has the extensions VK_KHR_ray_tracing_pipeline and VK_KHR_acceleration_structure; for Vulkan with hlsl-6.3 and later alone\n" +
            "  --target-extension d3d-work-graphs     the nodes of a work graph ([Node]), which a Direct3D 12 device runs only where it has work graphs (WorkGraphsTier); for Direct3D with hlsl-6.8 and later alone\n" +
            "  --target-extension vulkan-vertex-stores a vertex, a hull, a domain or a geometry function that uses a buffer or a texture the shader writes, which a Vulkan device takes only where it has the feature vertexPipelineStoresAndAtomics; for Vulkan alone\n" +
            "  --target-extension vulkan-fragment-stores a pixel function that uses a buffer or a texture the shader writes, which a Vulkan device takes only where it has the feature fragmentStoresAndAtomics; for Vulkan alone\n", targets.Output);
        Assert.Contains("\nFor the target glsl, --target-extension <name>[,<name>...] turns on what a build leaves off until it is named, because not every implementation has it:\n" +
            "  --target-extension gles-dynamic-loop   a 'for' loop that is not one counter, declared in its header with a constant, compared with a constant and stepped by a constant; for glsl-es-1.00 alone\n" +
            "  --target-extension gles-while-loop     'while' and 'do' loops; for glsl-es-1.00 alone\n" +
            "  --target-extension gles-dynamic-index  an index of an array, a vector or a matrix that is made of more than constants and counters of 'for' loops; for glsl-es-1.00 alone\n" +
            "  --target-extension gles-derivatives    Ddx, Ddy and Fwidth, by GL_OES_standard_derivatives; for glsl-es-1.00 alone\n" +
            "  --target-extension gles-texture-lod    SampleLevel in a pixel function and SampleGrad, by GL_EXT_shader_texture_lod; for glsl-es-1.00 alone\n" +
            "  --target-extension gles-frag-depth     a pixel function that writes the depth (SV_Depth), by GL_EXT_frag_depth; for glsl-es-1.00 alone\n" +
            "  --target-extension gles-draw-buffers   a pixel function that writes more than one color, by GL_EXT_draw_buffers; for glsl-es-1.00 alone\n" +
            "  --target-extension gles-texture-3d     Texture3D, by GL_OES_texture_3D; for glsl-es-1.00 alone\n" +
            "  --target-extension gles-geometry       a geometry function ([Geometry]), by GL_EXT_geometry_shader; for OpenGL ES with glsl-es-3.10 alone\n" +
            "  --target-extension gles-tessellation   a hull function and a domain function ([Hull], [Domain]), by GL_EXT_tessellation_shader; for OpenGL ES with glsl-es-3.10 alone\n" +
            "  --target-extension opengl-texture-lod  SampleLevel in a pixel function and SampleGrad, by GL_ARB_shader_texture_lod; for glsl-1.10, glsl-1.20 alone\n" +
            "  --target-extension opengl-gpu-shader4  the operators on the bits of an integer, SV_VertexID, SV_InstanceID and Load, by GL_EXT_gpu_shader4; for glsl-1.10, glsl-1.20 alone\n" +
            "  --target-extension vulkan-double       'double', which a Vulkan device computes with only where it has the feature shaderFloat64; for Vulkan alone\n" +
            "  --target-extension vulkan-geometry     a geometry function ([Geometry]), which a Vulkan device runs only where it has the feature geometryShader; for Vulkan alone\n" +
            "  --target-extension vulkan-tessellation a hull function and a domain function ([Hull], [Domain]), which a Vulkan device runs only where it has the feature tessellationShader; for Vulkan alone\n" +
            "  --target-extension vulkan-mesh-shader  a mesh function and an amplification function ([Mesh], [Amplification]), which a Vulkan device runs only where it has the extension VK_EXT_mesh_shader; for Vulkan with glsl-4.50 and glsl-4.60 alone\n" +
            "  --target-extension vulkan-ray-query    a ray a function traces itself (RayQuery, RaytracingAccelerationStructure), which a Vulkan device does only where it has the extensions VK_KHR_ray_query and VK_KHR_acceleration_structure; for Vulkan with glsl-4.60 alone\n" +
            "  --target-extension vulkan-ray-tracing  the stages of ray tracing ([RayGeneration], [Miss], [ClosestHit], [AnyHit], [Intersection], [Callable]), which a Vulkan device runs only where it has the extensions VK_KHR_ray_tracing_pipeline and VK_KHR_acceleration_structure; for Vulkan with glsl-4.60 alone\n" +
            "  --target-extension vulkan-vertex-stores a vertex, a hull, a domain or a geometry function that uses a buffer or a texture the shader writes, which a Vulkan device takes only where it has the feature vertexPipelineStoresAndAtomics; for Vulkan alone\n" +
            "  --target-extension vulkan-fragment-stores a pixel function that uses a buffer or a texture the shader writes, which a Vulkan device takes only where it has the feature fragmentStoresAndAtomics; for Vulkan alone\n" +
            "  --target-extension opengl-vertex-storage a vertex, a hull, a domain or a geometry function that uses a buffer of elements or a texture the shader writes, which an OpenGL device takes only where it has some for that function (GL_MAX_VERTEX_SHADER_STORAGE_BLOCKS, GL_MAX_VERTEX_IMAGE_UNIFORMS and those of the other stages may be 0); for OpenGL alone\n", targets.Output);
        Assert.Equal(2 + 14 + 21, targets.Output.Split("--target-extension").Length - 1);
        Assert.Contains("\nFor the target hlsl, --target names the graphics API the shaders are compiled for, always with its version, which says what --arch it takes:\n  --target d3d-8        Direct3D 8: hlsl-1.1; without --arch: hlsl-1.1; only when it is named\n  --target d3d-8.1      Direct3D 8.1: hlsl-1.1, hlsl-1.2, hlsl-1.3, hlsl-1.4; without --arch: hlsl-1.4; only when it is named\n  --target d3d-9        Direct3D 9: hlsl-1.1, hlsl-1.2, hlsl-1.3, hlsl-1.4, hlsl-2.0, hlsl-2.b, hlsl-2.a, hlsl-3.0; without --arch: hlsl-3.0\n  --target d3d-10       Direct3D 10: hlsl-4.0; without --arch: hlsl-4.0\n", targets.Output);
        Assert.Contains("\n  --target gles-3.0     OpenGL ES 3.0: glsl-es-1.00, glsl-es-3.00; without --arch: glsl-es-3.00\n", targets.Output);
        Assert.Contains("\n  --target vulkan-1.4   Vulkan 1.4: glsl-4.20, glsl-4.30, glsl-4.40, glsl-4.50, glsl-4.60, glsl-es-3.10, glsl-es-3.20; without --arch: glsl-4.50\n", targets.Output);
        Assert.Contains("\nFor the target hlsl, no --target is the oldest graphics API that takes the version of the language: --target d3d-11 (Direct3D 11) for hlsl-5.0.\n", targets.Output);
        Assert.Contains("\nFor the target glsl, each compiler compiles for its graphics APIs alone: --compiler driver for OpenGL and OpenGL ES, --compiler glslc for Vulkan.\nFor the target glsl, no --target is the oldest graphics API of the compiler that takes the version of the language: --target opengl-3.3 (OpenGL 3.3) for glsl-3.30.\n", targets.Output);
        // No system is listed with the targets: only the platforms a target has of its own are named with it (es6, the Roku ones).
        foreach (string platform in TestEnvironment.SystemNames) Assert.DoesNotContain(platform, targets.Output);
        // The versions of a language are listed with its target, as the words that name them, and so is what a program gets that names none.
        string[] targetLines = targets.Output.Split('\n');
        Assert.EndsWith("; for native platforms (an operating system on a CPU); named by: --compiler javac; versions (--compiler): javac-25", targetLines.Single(line => line.StartsWith("java ", StringComparison.Ordinal)));
        Assert.EndsWith("; architecture (--arch): none; named by: --compiler cpython; versions (--compiler): cpython-3.4, cpython-2.7", targetLines.Single(line => line.StartsWith("python ", StringComparison.Ordinal)));
        Assert.EndsWith("; architecture (--arch): hlsl; named by: --compiler fxc or dxc; graphics APIs (--target): d3d-8, d3d-8.1, d3d-9, d3d-10, d3d-10.1, d3d-11, d3d-12, vulkan-1.0, vulkan-1.1, vulkan-1.2, vulkan-1.3; versions (--arch): hlsl-6.9, hlsl-6.8, hlsl-6.7, hlsl-6.6, hlsl-6.5, hlsl-6.4, hlsl-6.3, hlsl-6.2, hlsl-6.1, hlsl-6.0, hlsl-5.1, hlsl-5.0, hlsl-4.1, hlsl-4.0, hlsl-3.0, hlsl-2.a, hlsl-2.b, hlsl-2.0, hlsl-1.4, hlsl-1.3, hlsl-1.2, hlsl-1.1", targetLines.Single(line => line.StartsWith("hlsl ", StringComparison.Ordinal)));
        Assert.Contains("\nFor the target java, --compiler javac is javac-25 (Java SE 25 and later).\n", targets.Output);
        Assert.Contains("\nFor the target python, --compiler cpython is cpython-3.4 (Python 3, version 3.4 and later).\n", targets.Output);
        Assert.Contains("\nFor the target hlsl, --arch hlsl, and no --arch, is hlsl-5.0 (HLSL 5.0: shader model 5.0, Direct3D 11).\n", targets.Output);

        TestEnvironment.CommandLineResult platforms = TestEnvironment.CommandLine("platforms");
        Assert.Equal(0, platforms.ExitCode);
        string[] lines = platforms.Output.Split('\n');
        // A line for each profile: the name, and the processor of a platform that has one.
        Assert.Equal(PlatformCatalog.All.Select(platform => platform.FullName), lines.Take(PlatformCatalog.All.Count).Select(line => line.Substring(0, CS2X.CLI.Program.PlatformColumnWidth).TrimEnd()));
        Assert.Contains("\nA platform is named with --platform, and its processor with --arch: --platform win-11 --arch arm64. A platform without a processor has --arch none, which is also what it has without the option.\n", platforms.Output);
        Assert.StartsWith("win-11 x64                Windows 11, x64; CPU: sse2, sse4.1, cmpxchg16b, lahf-sahf, prefetchw", lines.Single(line => line.StartsWith("win-11 x64 ", StringComparison.Ordinal)));

        // The first column holds the longest name and two spaces, so what follows a name starts in one place on every line.
        Assert.Equal(26, CS2X.CLI.Program.PlatformColumnWidth);
        Assert.Equal(PlatformCatalog.All.Max(platform => platform.FullName.Length) + 2, CS2X.CLI.Program.PlatformColumnWidth);
        Assert.Contains("linux-standard-6 riscv64  Linux with a standard kernel and C library, as on a PC, kernel 6 and later, riscv64; CPU: the base of the architecture", lines);
        Assert.Contains("linux-embedded-6 riscv64  Linux on an embedded device, kernel 6 and later, riscv64; CPU: the base of the architecture", lines);
        Assert.Contains("asmjs                     asm.js, in a browser that compiles asm.js (Firefox); built with emcc-fastcomp", lines);
        foreach (string line in lines.Take(PlatformCatalog.All.Count))
        {
            Assert.Equal(' ', line[CS2X.CLI.Program.PlatformColumnWidth - 1]);
            Assert.NotEqual(' ', line[CS2X.CLI.Program.PlatformColumnWidth]);
        }
        Assert.Equal("asmjs                     rest", TestEnvironment.PlatformLine("asmjs", "rest"));

        // "cs2x toolchains" has the same column, two spaces in, for the platforms a C compiler builds for.
        TestEnvironment.CommandLineResult toolchains = TestEnvironment.CommandLine("toolchains");
        string[] listed = TestEnvironment.NormalizeNewlines(toolchains.Output).Split('\n');
        int first = Array.IndexOf(listed, "Platforms, each with its processor (--platform <name> --arch <processor>), and the compilers that can build for them:");
        Assert.True(first >= 0, toolchains.Output);
        string[] buildable = PlatformCatalog.All.Where(platform => platform is NativePlatform or HostedPlatform).Select(platform => platform.FullName).ToArray();
        foreach (string name in buildable)
        {
            string line = Assert.Single(listed, line => line.StartsWith("  " + name + " ", StringComparison.Ordinal));
            Assert.Equal(' ', line[2 + CS2X.CLI.Program.PlatformColumnWidth - 1]);
            Assert.NotEqual(' ', line[2 + CS2X.CLI.Program.PlatformColumnWidth]);
        }
        Assert.Contains(listed, line => line.StartsWith("  linux-standard-6 riscv64  ", StringComparison.Ordinal) && line.Length > 28 && line[28] != ' ');
        Assert.Contains(listed, line => line.StartsWith("  win-11 x64                ", StringComparison.Ordinal) && line.Length > 28 && line[28] != ' ');
        Assert.Contains("\nWithout --platform, and with --platform auto: ", platforms.Output);
        Assert.DoesNotContain("--target", platforms.Output);
    }

    [Fact]
    public void The_help_has_the_three_options_and_both_lists_and_the_target_option_for_shaders_alone()
    {
        TestEnvironment.CommandLineResult help = TestEnvironment.CommandLine("--help");
        Assert.Equal(0, help.ExitCode);
        // "--target" is the graphics API of a shader build, and is said not to name the output.
        Assert.Contains("\n      --target <api>         the graphics API the shaders of a shader build are\n", help.Output);
        Assert.Contains("javac, not --target java).\n", help.Output);
        // Every API is there with its version and with what it takes, and so is what a command line without the option is for.
        Assert.Contains(" d3d-9 (hlsl-1.1 to hlsl-3.0, with hlsl-2.b and\n", help.Output);
        Assert.Contains(" A version of the language the API does not take is an\n                             error that names what it takes (--target d3d-9 --arch\n                             hlsl-4.0), and so is an API without its version\n", help.Output);
        foreach (GraphicsApi api in CS2X.CLI.Program.Targets.SelectMany(target => target.GraphicsApis)) Assert.Matches("[ (]" + Regex.Escape(api.Name) + "[ ,:)\n]", help.Output);
        // The stages of a shader of Direct3D 9 may have versions of their own.
        Assert.Contains("\n      --arch-vs <version>    for the target hlsl: the version of HLSL of the vertex\n      --arch-ps <version>    functions (--arch-vs) and of the pixel functions\n", help.Output);
        Assert.DoesNotContain("--std", help.Output);
        Assert.Contains("\n  -c, --compiler <name>      the tool that takes the output, which is also what says\n", help.Output);
        Assert.Contains("\n      --output-type <type>   what the run writes. For a program:\n", help.Output);
        Assert.DoesNotContain("--source-only", help.Output);
        Assert.Contains("\n      --platform <name>      what the program runs on: a system or a host, without\n", help.Output);
        Assert.Contains(" Windows: win-xp, win-vista, win-7, win-8, win-10,\n", help.Output);
        Assert.Contains("\n      --arch <architecture>  what the output is made for: the processor of the\n", help.Output);
        Assert.Contains(" Or auto, which is the default: the system of this\n", help.Output);
        Assert.Contains("\n  cs2x targets               list the targets (the outputs) and the compiler of each\n", help.Output);
        Assert.Contains("\n  cs2x platforms             list the platforms\n", help.Output);
    }
}

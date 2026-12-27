using System.Text.RegularExpressions;
using CS2X.Core.Platforms;
using CS2X.Core.Projects;
using CS2X.Core.Targets;
using CS2X.Emitter.C;
using CS2X.Emitter.Java;
using CS2X.Emitter.JS;
using CS2X.Emitter.Python;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of the Python target (AGENTS.md, "Python target") other than running the test
/// applications, which PythonAppTests does: the target and its two platforms, the command line
/// ("cs2x --compiler cpython"), what the target refuses, the one file of a program, the text that
/// Python 2.7 and Python 3 share, the methods of GC, the checks, what the target leaves to
/// Python (SPEC.md), and what a program with and without
/// threads has.
/// </summary>
public sealed class PythonTargetTests
{
    private const string Python3 = "python-3.4";
    private const string Python2 = "python-2.7";

    private static string Project => TestEnvironment.ProgramDirectory("Apps/HelloWorld");

    private static string FreshDirectory(string name)
    {
        string directory = Path.Combine(PythonTestEnvironment.ArtifactsDirectory, "cli", TestEnvironment.PathName(name));
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        return directory;
    }

    private static string ProgramText(string program, BuildOptions options, string platform = Python3)
    {
        return PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(program, options, platform));
    }

    // ---- The target and its platforms ---------------------------------------------------------------

    [Fact]
    public void The_Python_target_is_for_the_systems_and_its_versions_are_in_the_name_of_its_compiler()
    {
        Assert.Equal(new[] { "c", "js", "java", "python", "brightscript", "hlsl", "glsl", "metal" }, CS2X.CLI.Program.Targets.Select(target => target.Name));
        Assert.Same(PythonCompiler.Target, Target.Find(CS2X.CLI.Program.Targets, "python"));
        Assert.Same(PythonCompiler.Target, Target.Find(CS2X.CLI.Program.Targets, "PYTHON"));
        Assert.Equal(Target.Systems, PythonCompiler.Target.SupportedPlatforms);
        Assert.Equal("native platforms (an operating system on a CPU)", PythonCompiler.Target.SupportedPlatforms);

        // The versions of Python are the standards of the target, not platforms: each is part of the name of the compiler.
        PythonStandard python3 = Assert.IsType<PythonStandard>(LanguageStandards.Find(Python3));
        PythonStandard python2 = Assert.IsType<PythonStandard>(LanguageStandards.Find(Python2));
        Assert.Equal(new LanguageStandard[] { python3, python2 }, PythonCompiler.Target.Standards);
        Assert.Equal(PythonTestEnvironment.StandardNames, PythonCompiler.Target.Standards.Select(standard => standard.Name));
        Assert.Equal("version of Python", python3.KindName);
        Assert.Same(python2, LanguageStandards.Find("PYTHON-2.7"));
        Assert.Equal((3, 4, "Python 3.4"), (python3.Major, python3.Minor, python3.VersionName));
        Assert.Equal((2, 7, "Python 2.7"), (python2.Major, python2.Minor, python2.VersionName));
        Assert.Null(PlatformCatalog.Find(Python3));
        Assert.Null(PlatformCatalog.Find(Python2));
        Assert.False(PlatformCatalog.IsName(Python3));

        foreach (Platform each in PlatformCatalog.All)
        {
            Assert.Equal(each is NativePlatform, PythonCompiler.Target.Supports(each));
            Assert.Equal(each is NativePlatform, JavaCompiler.Target.Supports(each));
            Assert.Equal(each is JavaScriptPlatform, JSCompiler.Target.Supports(each));
            Assert.Equal(each is NativePlatform or HostedPlatform, CCompiler.Target.Supports(each));
        }

        // A program that names no platform is for this machine, as a C program is, and one that names no standard is for Python 3.
        Assert.Null(PythonCompiler.Target.DefaultPlatform);
        Assert.Same(python3, PythonCompiler.Target.DefaultStandard);
        Assert.Same(python3, PythonCompiler.DefaultStandard);

        // Python is not compiled: the compiler names the Python that runs the program, CPython, and the version
        // of the language behind it. The name alone is the version of the target, Python 3.
        Target python = PythonCompiler.Target;
        Assert.Equal(new[] { "cpython" }, python.Compilers);
        Assert.Equal("cpython", PythonCompiler.CompilerName);
        Assert.Equal("--compiler cpython", python.NamedBy);
        Assert.Equal(StandardPlace.Compiler, python.StandardIn);
        Assert.Equal("cpython-3.4", python.WordOf(python3));
        Assert.Equal("cpython-2.7", python.WordOf(python2));
        Assert.Equal("--compiler cpython-2.7", python.OptionOf(python2));
        (string Word, LanguageStandard? Standard)[] names = { ("cpython", null), ("CPython", null), ("cpython-3.4", python3), ("CPYTHON-2.7", python2) };
        foreach ((string word, LanguageStandard? standard) in names)
        {
            Assert.True(python.TakesCompiler(word, out string compiler, out LanguageStandard? named), word);
            Assert.Equal("cpython", compiler);
            Assert.Same(standard, named);
            Assert.Same(python, BuildSelection.TargetOf(CS2X.CLI.Program.Targets, word));
        }
        foreach (string word in new[] { "cpython-3.3", "cpython-3", "cpython-2.6", "cpython-3.14" })
        {
            Assert.False(python.TakesCompiler(word, out _, out _), word);
            Assert.Same(python, BuildSelection.TargetOf(CS2X.CLI.Program.Targets, word));
        }
        // The name of the language is no compiler, and neither is another Python: both are names the C target is asked about.
        foreach (string word in new[] { "python", "python-3.4", "pypy", "python3" })
        {
            Assert.False(python.TakesCompiler(word, out _, out _), word);
            Assert.Same(CCompiler.Target, BuildSelection.TargetOf(CS2X.CLI.Program.Targets, word));
        }
        Assert.Equal("--compiler cpython-3.4", python.FormerPlatform("python-3.4"));
        Assert.Equal("--compiler cpython-2.7", python.FormerPlatform("PYTHON-2.7"));
        Assert.Null(python.FormerPlatform("python-3.3"));

        // A Python program is for no processor: the architecture of the target is none, on every platform.
        Assert.Equal(BuildSelection.NoArchitectureName, python.Architecture);

        // Every thread of a program is a thread of Python.
        Assert.Equal(ThreadSupport.Preemptive, python3.Threads);
        Assert.Equal(ThreadSupport.Preemptive, python2.Threads);
    }

    [Fact]
    public void A_Python_runs_the_programs_of_its_own_major_version_only()
    {
        PythonStandard python3 = PythonTestEnvironment.Standard(Python3);
        PythonStandard python2 = PythonTestEnvironment.Standard(Python2);
        (int Major, int Minor, bool Runs3, bool Runs2)[] cases =
        {
            (3, 14, true, false), (3, 4, true, false), (3, 3, false, false), (2, 7, false, true), (2, 6, false, false), (4, 0, false, false)
        };
        foreach ((int major, int minor, bool runs3, bool runs2) in cases)
        {
            var python = new PythonInterpreter("python", major, minor, 0);
            Assert.Equal(runs3, python.Runs(python3));
            Assert.Equal(runs2, python.Runs(python2));
        }
    }

    [Fact]
    public void A_project_gets_the_core_library_of_the_Python_target()
    {
        // The test applications pick it by the property CS2XTarget (Tests/Apps/Directory.Build.props).
        ProjectInfo project = ProjectLoader.Load(ProjectLoader.ResolveProjectFile(Project), PythonCompiler.BuildProperties);
        Assert.Equal(new[] { "CS2X.CoreLib.Python" }, project.References.Select(reference => reference.Name));
        Assert.Equal("python", PythonCompiler.BuildProperties[ProjectLoader.TargetProperty]);

        // Every project of a Python build has the symbol of the target, and those of the options.
        Assert.True(PythonEmitter.BuildSymbols(null)[PythonCompiler.TargetSymbol]);
        Assert.Equal("CS2X_PYTHON", PythonCompiler.TargetSymbol);
        IReadOnlyDictionary<string, bool> symbols = PythonEmitter.BuildSymbols(PythonTestEnvironment.Options(BuildOptions.BoundsChecksOnly));
        Assert.True(symbols["CS2X_BOUNDS_CHECKS"]);
        Assert.False(symbols["CS2X_NULL_CHECKS"]);
    }

    // ---- The command line -----------------------------------------------------------------------------

    [Fact]
    public void The_command_line_writes_one_Python_file_and_runs_it()
    {
        string directory = FreshDirectory("hello");
        string file = Path.Combine(directory, "HelloWorld.py");
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(Project, "--compiler", "cpython", "-o", directory);
        Assert.Equal(0, written.ExitCode);
        Assert.Equal($"cs2x: wrote {file}\n", written.Output);
        Assert.Equal(new[] { file }, Directory.GetFiles(directory, "*", SearchOption.AllDirectories));

        // Without --platform the program is for the system of this machine, as a C program is, and "cpython" alone is
        // Python 3; the name of the platform, no processor and the compiler with its version give the same file.
        NativePlatform host = PlatformCatalog.Host();
        string text = TestEnvironment.NormalizeNewlines(File.ReadAllText(file));
        Assert.StartsWith(
            "# HelloWorld: generated by CS2X (Python emitter). Do not edit; change the C# source instead.\n" +
            $"# Platform: {host.Name} ({host.SystemDescription}).\n" +
            "# Compiler: cpython-3.4 (Python 3, version 3.4 and later).\n", text);
        string named = FreshDirectory("hello-python-3.4");
        Assert.Equal(0, TestEnvironment.CommandLine(new[] { Project, "--compiler", "CPYTHON-3.4", "-o", named, "--quiet", "--single-file", "--platform", host.Name, "--arch", "none" }).ExitCode);
        Assert.Equal(text, TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(named, "HelloWorld.py"))));

        foreach (string platform in PythonTestEnvironment.StandardNames)
        {
            if (PythonRunner.Find(PythonTestEnvironment.Standard(platform)) == null) continue;
            string output = FreshDirectory("hello-run-" + platform);
            TestEnvironment.CommandLineResult run = TestEnvironment.CommandLine(Project, "--compiler", PythonTestEnvironment.Compiler(platform), "--platform", "linux-standard-6", "--arch", "none", "-o", output, "--run", "--quiet");
            Assert.Equal(0, run.ExitCode);
            Assert.Equal(TestEnvironment.ExpectedOutput("Apps/HelloWorld", BuildOptions.Default), run.Output);
            Assert.Equal("", run.Error);
            Assert.Equal(new[] { Path.Combine(output, "HelloWorld.py") }, Directory.GetFiles(output, "*", SearchOption.AllDirectories));
        }
        PythonTestEnvironment.SkipWithoutPython(Python3);
        PythonTestEnvironment.SkipWithoutPython(Python2);
    }

    [Theory]
    [InlineData(Python3)]
    [InlineData(Python2)]
    public void The_command_line_passes_on_the_arguments_and_the_exit_code_of_the_program(string platform)
    {
        PythonTestEnvironment.SkipWithoutPython(platform);

        // Apps/Using ends with an exception nothing catches: exit code 1, and the message on standard error.
        TestEnvironment.CommandLineResult failed = TestEnvironment.CommandLine(
            TestEnvironment.ProgramDirectory("Apps/Using"), "--compiler", PythonTestEnvironment.Compiler(platform), "-o", FreshDirectory("using-" + platform), "--run", "--quiet");
        Assert.Equal(1, failed.ExitCode);
        Assert.Equal(TestEnvironment.ExpectedOutput("Apps/Using", BuildOptions.Default), failed.Output);
        Assert.Contains("Unhandled exception. System.InvalidOperationException: unhandled", failed.Error);

        // What follows "--" is for the program.
        TestEnvironment.CommandLineResult chosen = TestEnvironment.CommandLine(
            TestEnvironment.ProgramDirectory("Python/FloatErrors"), "--compiler", PythonTestEnvironment.Compiler(platform), "-o", FreshDirectory("arguments-" + platform), "--run", "--quiet", "--", "single");
        Assert.Equal(0, chosen.ExitCode);
        Assert.Equal("before\nsingle: 1\nfinally\n", chosen.Output);
    }

    [Theory]
    [InlineData("wasm-2.0", "cs2x: Target 'python' does not support platform 'wasm-2.0', which is a hosted platform. It supports native platforms (an operating system on a CPU) only.")]
    [InlineData("nacl-37", "cs2x: Target 'python' does not support platform 'nacl-37', which is a hosted platform.")]
    [InlineData("hosted", "cs2x: unknown platform 'hosted'. The platforms are: win-xp, win-vista, win-7, win-8, win-10, win-11, linux-standard-6, linux-standard-7, linux-embedded-6, linux-embedded-7, macos-11, macos-12, macos-13, macos-14, macos-15, macos-26, macos-27, wasm-2.0, asmjs, nacl-37, pnacl-37, es6, roku-11.5, roku-9.4, roku-7.1. Run 'cs2x platforms' for what each one is.\n")]
    [InlineData("Hosted", "cs2x: unknown platform 'Hosted'. The platforms are: ")]
    [InlineData("es6", "cs2x: Target 'python' does not support platform 'es6', which is a JavaScript platform.")]
    [InlineData("roku-11.5", "cs2x: Target 'python' does not support platform 'roku-11.5', which is a Roku platform.")]
    public void A_platform_the_target_has_nothing_for_is_refused(string platform, string message)
    {
        // The platform does not choose the target: the compiler does, and the two must fit.
        string directory = FreshDirectory("pair-" + platform);
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Project, "-o", directory, "--platform", platform, "--compiler", "cpython");
        Assert.Equal(2, refused.ExitCode);
        Assert.Contains(message, refused.Error);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    public static TheoryData<string> Systems()
    {
        var data = new TheoryData<string>();
        foreach (string name in TestEnvironment.SystemNames) data.Add(name);
        return data;
    }

    [Theory]
    [MemberData(nameof(Systems))]
    public void A_Python_program_is_for_a_system_and_for_no_processor(string name)
    {
        // --platform is what the program runs on, under the names of the C target. Python runs the source on any
        // processor, so "--arch none" and no "--arch" are the same on every platform.
        Platform platform = TestEnvironment.ProfileWithoutProcessor(name);
        Assert.Null(PythonCompiler.Target.CannotBuildFor(platform));
        foreach (string standard in PythonTestEnvironment.StandardNames)
        {
            PythonStandard python = PythonTestEnvironment.Standard(standard);
            string? first = null;
            foreach (string[] architecture in new[] { Array.Empty<string>(), new[] { "--arch", "none" }, new[] { "--arch", "NONE" } })
            {
                string directory = FreshDirectory("for-" + name + "-" + standard + "-" + architecture.Length + (architecture.Length > 0 ? architecture[1] : ""));
                var arguments = new List<string> { Project, "--compiler", PythonTestEnvironment.Compiler(standard), "-o", directory, "-q", "--platform", name };
                arguments.AddRange(architecture);
                TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(arguments.ToArray());
                Assert.True(written.ExitCode == 0, written.Error);
                string text = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "HelloWorld.py")));
                Assert.StartsWith(
                    "# HelloWorld: generated by CS2X (Python emitter). Do not edit; change the C# source instead.\n" +
                    $"# Platform: {name} ({platform.SystemDescription}).\n" +
                    $"# Compiler: cpython-{python.Version} ({python.Description}).\n",
                    text);
                Assert.Equal(first ??= text, text);
            }
        }
    }

    [Theory]
    [InlineData(new[] { "--compiler", "cpython", "--platform", "python-3.4" }, "cs2x: 'python-3.4' is not a platform: for the target python it is given as --compiler cpython-3.4. --platform names what the program runs on, a system or a host; the platforms are: ")]
    [InlineData(new[] { "--platform", "PYTHON-2.7" }, "cs2x: 'PYTHON-2.7' is not a platform: for the target python it is given as --compiler cpython-2.7. --platform names what the program runs on, a system or a host; the platforms are: ")]
    [InlineData(new[] { "--compiler", "cpython-3.3" }, "cs2x: compiler 'cpython-3.3' is not for target 'python': a Python program is not compiled: the compiler names the Python that runs it (also for --run), and the version of Python it is written in is part of the name. It is --compiler cpython (which is cpython-3.4), cpython-3.4, cpython-2.7.\n")]
    [InlineData(new[] { "--compiler", "CPython-3" }, "cs2x: compiler 'CPython-3' is not for target 'python': a Python program is not compiled: the compiler names the Python that runs it (also for --run), and the version of Python it is written in is part of the name. It is --compiler cpython (which is cpython-3.4), cpython-3.4, cpython-2.7.\n")]
    [InlineData(new[] { "--compiler", "cpython", "--std", "python-2.7" }, "cs2x: unknown option '--std'. Run 'cs2x --help' for the options.\n")]
    [InlineData(new[] { "--compiler", "cpython", "--platform", "win-11", "--arch", "x64" }, "cs2x: option '--arch x64' is not for the target 'python': a Python program is not made for a processor: Python runs the source, on any. Its architecture is --arch none, which is also what it has without the option.\n")]
    [InlineData(new[] { "--compiler", "cpython-2.7", "--platform", "linux-standard-7", "--arch", "riscv64" }, "cs2x: option '--arch riscv64' is not for the target 'python': a Python program is not made for a processor: Python runs the source, on any. Its architecture is --arch none, which is also what it has without the option.\n")]
    [InlineData(new[] { "--arch", "ARM64", "--compiler", "cpython" }, "cs2x: option '--arch ARM64' is not for the target 'python': a Python program is not made for a processor: Python runs the source, on any. Its architecture is --arch none, which is also what it has without the option.\n")]
    [InlineData(new[] { "--compiler", "cpython", "--arch", "hlsl" }, "cs2x: option '--arch hlsl' is for the target hlsl (--compiler fxc or dxc), not for the target 'python'. The processors are: x64, x86, arm64, riscv64. A platform without a processor has none, and so has every platform of the target python. The target hlsl has hlsl, or one version of it (hlsl-6.9, hlsl-6.8, hlsl-6.7, hlsl-6.6, hlsl-6.5, hlsl-6.4, hlsl-6.3, hlsl-6.2, hlsl-6.1, hlsl-6.0, hlsl-5.1, hlsl-5.0, hlsl-4.1, hlsl-4.0, hlsl-3.0, hlsl-2.a, hlsl-2.b, hlsl-2.0, hlsl-1.4, hlsl-1.3, hlsl-1.2, hlsl-1.1). The target glsl has glsl, or one version of it (glsl-4.60, glsl-4.50, glsl-4.40, glsl-4.30, glsl-4.20, glsl-4.10, glsl-4.00, glsl-3.30, glsl-1.50, glsl-1.40, glsl-1.30, glsl-1.20, glsl-1.10, glsl-es-3.20, glsl-es-3.10, glsl-es-3.00, glsl-es-1.00). The target metal has msl, or one version of it (msl-4.1, msl-4.0, msl-3.2, msl-3.1, msl-3.0, msl-2.4, msl-2.3, msl-2.2, msl-2.1, msl-2.0, msl-1.2, msl-1.1).\n")]
    public void What_does_not_fit_the_target_is_refused(string[] arguments, string message)
    {
        string directory = FreshDirectory("refused-" + string.Join("-", arguments).Replace("--", ""));
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(new[] { Project, "-o", directory }.Concat(arguments).ToArray());
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal("", refused.Output);
        Assert.StartsWith(message, refused.Error);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    [Theory]
    [InlineData("--multi-file", null, "a Python program is always one file")]
    [InlineData("--gc", "portable", "the garbage collector of a Python program is the one of the Python that runs it")]
    [InlineData("--gc", "boehm", "the garbage collector of a Python program is the one of the Python that runs it")]
    [InlineData("--bdwgc", "somewhere", "the garbage collector of a Python program is the one of the Python that runs it")]
    [InlineData("--gc-min-allocation", "4096", "the garbage collector of a Python program is the one of the Python that runs it")]
    [InlineData("--collections", "memory", "the collections of a Python program have one layout, the one of the target")]
    [InlineData("--collections", "speed", "the collections of a Python program have one layout, the one of the target")]
    [InlineData("--optimization-level", "3", "Python is not compiled")]
    [InlineData("--optimization-level", "2", "Python is not compiled")]
    [InlineData("--no-simd", null, "a Python program computes the vector types in Python: it has no SIMD to turn off")]
    [InlineData("--simd-level", "x86-64-v3", "a Python program is not built for a processor: the Python that runs it decides which instructions compute it")]
    [InlineData("--simd-level", "none", "a Python program is not built for a processor: the Python that runs it decides which instructions compute it")]
    [InlineData("--simd-vector", "vector=avx2", "a Python program is not built for a processor: the Python that runs it decides which instructions compute it")]
    [InlineData("--simd-vector", "vector256=software", "a Python program is not built for a processor: the Python that runs it decides which instructions compute it")]
    [InlineData("--simd-extension", "aes", "a Python program is not built for a processor: the Python that runs it decides which instructions compute it")]

    [InlineData("--thread-emulation", null, "a Python program has the threads of Python and does not emulate threads")]
    [InlineData("--thread-emulation=stackful", null, "a Python program has the threads of Python and does not emulate threads")]
    [InlineData("--thread-emulation=nested", null, "a Python program has the threads of Python and does not emulate threads")]
    public void An_option_of_another_target_is_refused_for_Python(string option, string? value, string reason)
    {
        foreach (bool targetFirst in new[] { true, false })
        {
            string directory = FreshDirectory("option-" + option.TrimStart('-').Replace('=', '-') + (value == null ? "" : "-" + value) + (targetFirst ? "" : "-after"));
            var arguments = new List<string> { Project, "-o", directory };
            if (targetFirst) arguments.AddRange(new[] { "--compiler", "cpython" });
            arguments.Add(option);
            if (value != null) arguments.Add(value);
            if (!targetFirst) arguments.AddRange(new[] { "--compiler", "cpython" });

            TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());
            Assert.Equal(2, refused.ExitCode);
            Assert.Equal($"cs2x: option '{option}' is not for target 'python': {reason}.\n", refused.Error);
            Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
        }
    }

    [Fact]
    public void The_options_every_target_has_are_taken_for_Python()
    {
        string arrays = TestEnvironment.ProgramDirectory("Apps/Arrays");
        string plain = FreshDirectory("no-options");
        Assert.Equal(0, TestEnvironment.CommandLine(arrays, "--compiler", "cpython", "-o", plain, "-q").ExitCode);
        string plainText = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(plain, "Arrays.py")));
        Assert.Contains("\ncs2x_debug = False\n", plainText);
        Assert.Contains("\n" + PythonEmitter.ProgramMarker + "\n", plainText);

        // --single-file is what a Python program always is, and a local of Python has no value before it is assigned: neither changes a line.
        string same = FreshDirectory("same-options");
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(arrays, "--compiler", "cpython", "--output", same, "--single-file", "--stack-nulling", "-q");
        Assert.Equal(0, written.ExitCode);
        Assert.Equal("", written.Output);
        Assert.Equal(plainText, TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(same, "Arrays.py"))));

        string all = FreshDirectory("common-options");
        Assert.Equal(0, TestEnvironment.CommandLine(arrays, "--compiler", "cpython", "--output", all, "--checks", "--stack-nulling", "--debug", "-q").ExitCode);
        string checkedText = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(all, "Arrays.py")));
        Assert.Contains("\ncs2x_debug = True\n", checkedText);
        Assert.Matches(@"(?<!def )cs2x_(?:element|element_nn|index_nn)\(", checkedText);
        Assert.DoesNotMatch(@"(?<!def )cs2x_(?:element|element_nn|index_nn)\(", plainText);
    }

    [Fact]
    public void The_command_line_lists_the_Python_target_its_platforms_and_the_Pythons()
    {
        TestEnvironment.CommandLineResult targets = TestEnvironment.CommandLine("targets");
        Assert.Equal(0, targets.ExitCode);
        Assert.Contains("\npython        Python source: one file that Python 3 or Python 2.7 runs; for native platforms (an operating system on a CPU); architecture (--arch): none; named by: --compiler cpython; versions (--compiler): cpython-3.4, cpython-2.7\n", targets.Output);
        Assert.Contains("\nThe compiler names the target. Without --compiler: c.\n", targets.Output);
        Assert.Contains("\nFor the target python, --compiler cpython is cpython-3.4 (Python 3, version 3.4 and later).\n", targets.Output);

        TestEnvironment.CommandLineResult platforms = TestEnvironment.CommandLine("platforms");
        Assert.Equal(0, platforms.ExitCode);
        Assert.DoesNotContain("\npython-", platforms.Output);
        Assert.DoesNotContain("for the target python:", platforms.Output);
        Assert.Contains("A program of the target python is for no processor on any of them (--arch none).", platforms.Output);
        Assert.DoesNotContain("\nhosted ", platforms.Output);

        TestEnvironment.CommandLineResult help = TestEnvironment.CommandLine("--help");
        Assert.Contains("cpython, cpython-3.4 or cpython-2.7: Python source, one", help.Output);
        Assert.Contains(PythonRunner.Python3Variable, help.Output);
        Assert.Contains(PythonRunner.Python2Variable, help.Output);

        TestEnvironment.CommandLineResult toolchains = TestEnvironment.CommandLine("toolchains");
        foreach (PythonStandard platform in LanguageStandards.All.OfType<PythonStandard>())
        {
            PythonInterpreter? python = PythonRunner.Find(platform);
            if (python != null) Assert.Contains($"\n{PythonCompiler.Target.WordOf(platform)}: {python.Path} (Python {python.Version}); runs the target python\n", toolchains.Output);
            else Assert.Contains($"\n{PythonCompiler.Target.WordOf(platform)}: not found. ", toolchains.Output);
        }
    }

    // ---- What the target refuses ----------------------------------------------------------------------

    private static void AssertRefused(string program, string id, string message)
    {
        PythonCompileResult compiled = PythonTestEnvironment.Transpile(program, BuildOptions.Default);
        Assert.False(compiled.Success);
        Assert.Null(compiled.Emit);
        Assert.Contains(compiled.Diagnostics, diagnostic => diagnostic.IsError);
        foreach (CS2X.Core.CompilerDiagnostic diagnostic in compiled.Diagnostics.Where(diagnostic => diagnostic.IsError))
        {
            Assert.Equal(id, diagnostic.Id);
            Assert.Contains(message, diagnostic.ToString());
        }

        // Through the command line: errors in the program, and nothing is written.
        string directory = FreshDirectory("refused-" + Path.GetFileName(program));
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory(program), "--compiler", "cpython", "-o", directory);
        Assert.Equal(1, refused.ExitCode);
        Assert.Contains("error " + id + ": ", refused.Error);
        Assert.EndsWith(" error(s). No Python was generated.\n", refused.Error);
        Assert.False(Directory.Exists(directory) && Directory.EnumerateFiles(directory, "*.py", SearchOption.AllDirectories).Any(), "A refused program must not be written.");
    }

    [Fact]
    public void Unsafe_code_is_refused_for_good()
    {
        // The C target says "not supported ... yet"; a Python program has no memory to point into.
        AssertRefused("Python/Unsafe", "CS2X1011", "Unsafe code (pointers, stackalloc, fixed, sizeof of a type that is not a primitive) is not supported by the CS2X Python target");
        PythonCompileResult compiled = PythonTestEnvironment.Transpile("Python/Unsafe", BuildOptions.Default);
        Assert.DoesNotContain(compiled.Diagnostics, diagnostic => diagnostic.ToString().Contains(" yet", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void An_extern_member_of_a_project_is_what_its_attribute_names(string platform)
    {
        // A function of Python is called with the arguments, and Python text is written as it is, with the arguments
        // in it: nothing checks that Python has what is named.
        string source = PythonTestEnvironment.Source(PythonTestEnvironment.Transpile("Python/NativeCode", BuildOptions.Default, platform));
        Assert.Contains("time.time() > 0.0", source);
        Assert.Contains("max(2.5, 7.5)", source);
        Assert.Contains("u\"abc\".upper()", source);
        Assert.Contains("int(u\"42\")", source);

        PythonTestEnvironment.SkipWithoutPython(platform);
        PythonTestEnvironment.AssertRuns("Python/NativeCode", BuildOptions.Default, platform);
    }

    [Fact]
    public void An_extern_member_without_the_attribute_is_refused()
    {
        AssertRefused("Python/NativeCodeUnnamed", "CS2X1040",
            "'Program.Now()' is extern and has no [CS2X.Native(\"...\")] attribute, so the CS2X Python target has nothing to write for it: name what it is in Python with the attribute, or give it a body");
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void An_extern_property_and_constructor_of_a_project_are_what_their_attributes_name(string platform)
    {
        // A property that is read is its text or a call of its function, one that is written the text of its set
        // accessor with the value in it, and "new" of a type that is one of Python is a call of what its extern
        // constructor names.
        string source = PythonTestEnvironment.Source(PythonTestEnvironment.Transpile("Python/NativeMembers", BuildOptions.Default, platform));
        Assert.Contains("WriteLine__Boolean(sys.maxsize > 0)", source);
        Assert.Contains("globals().__setitem__(\"cs2x_test_counter\", 5)", source);
        Assert.Contains("items = list()", source);
        Assert.Contains("len(items)", source);

        PythonTestEnvironment.SkipWithoutPython(platform);
        PythonTestEnvironment.AssertRuns("Python/NativeMembers", BuildOptions.Default, platform);
    }

    [Fact]
    public void An_extern_constructor_of_a_type_CS2X_writes_is_refused()
    {
        // What an extern constructor makes is a value of Python, and only [CS2X.Native] on the type says what that is.
        AssertRefused("Python/NativeConstructor", "CS2X1041",
            "'Table.Table()' is an extern constructor of 'Table', a type that CS2X writes itself, so there is nothing of Python it can make: give the type a [CS2X.Native(\"...\")] attribute that names what it is in Python, or give the constructor a body");
    }

    // ---- One file, and one text for Python 2.7 and Python 3 ---------------------------------------------

    public static IEnumerable<TheoryDataRow<string>> EveryProgram()
    {
        IEnumerable<string> programs = TestEnvironment.AllAppNames().Select(app => "Apps/" + app)
            .Concat(TestEnvironment.ThreadAppNames().Select(app => "Threads/" + app))

            .Concat(OptionAppTests.OptionPrograms())
            .Concat(new[] { "Python/ThreadPlaces", "Python/Locks", "Python/GarbageCollector", "Python/PythonErrors", "Python/FloatErrors", "Python/ArithmeticOrder" });
        foreach (string program in programs) yield return new TheoryDataRow<string>(program);
    }

    /// <summary>The text of a program without what is in its string literals and comments.</summary>
    private static string Code(string text)
    {
        return Regex.Replace(Regex.Replace(text, "\"(?:[^\"\\\\\\n]|\\\\.)*\"", "\"\""), "#[^\\n]*", "");
    }

    /// <summary>What Python 3 has and Python 2.7 does not, and the other way round: syntax that one of the two refuses.</summary>
    private static readonly (string Name, string Pattern)[] NotShared =
    {
        ("nonlocal", @"\bnonlocal\b"),
        ("async and await", @"\b(?:async|await)\b"),
        ("yield from", @"\byield\s+from\b"),
        ("an assignment expression", ":="),
        ("an annotation of a result", "->"),
        ("an annotation of a parameter or a variable", @"^\s*(?:def\b[^\n]*\b\w+: \w|\w+: \w+ =)"),
        ("a formatted or a bytes literal", "\\b(?:[fFbB][rR]?|[rR][fFbB]?|[uU][rR])\""),
        ("a string in single quotes", "'"),
        ("print", @"\bprint\b"),
        ("exec", @"\bexec\b"),
        ("raise ... from", @"\braise\b[^\n]*\bfrom\b"),
        ("except with a comma", @"\bexcept\b[^:\n]*,[^:\n]*:"),
        ("except*", @"\bexcept\*"),
        ("a number with an underscore", @"\b\d+_\d"),
        ("a long literal of Python 2", @"\b\d+[lL]\b"),
        // The exponent of a float is no such literal (5.96E-08), and both read it as a decimal number.
        ("an octal literal of Python 2", @"(?<![\w.])(?<!\d[eE][+-])0\d"),
        ("the operator <>", "<>"),
        ("a back quote", "`"),
        ("super() without arguments", @"\bsuper\(\)"),
        ("a parameter after *", @"\bdef\b[^\n]*\(\*,|\bdef\b[^\n]*, \*, "),
        ("a starred item", @"[\[{(=] ?\*\*?\w+[^\n]*\bfor\b|\[\*|\{\*"),
        ("match", @"^\s*match\b[^\n]*:\s*$"),
        ("the matrix operator", @"[\w)\]] @ ")
    };

    [Theory]
    [MemberData(nameof(EveryProgram))]
    public void The_program_part_is_the_same_text_for_both_platforms_and_has_nothing_newer_than_Python_2_7(string program)
    {
        BuildOptions[] builds = program.StartsWith("Apps/", StringComparison.Ordinal) || program.StartsWith("Options/", StringComparison.Ordinal)
            ? new[] { TestEnvironment.RequiredOptions(program), BuildOptions.Checks.With(TestEnvironment.RequiredOptions(program)) }
            : new[] { BuildOptions.Default, BuildOptions.Checks };
        foreach (BuildOptions options in builds.Distinct())
        {
            PythonCompileResult python3 = PythonTestEnvironment.Transpile(program, options, Python3);
            PythonCompileResult python2 = PythonTestEnvironment.Transpile(program, options, Python2);
            PythonTestEnvironment.AssertFiles(python3.Emit!);
            PythonTestEnvironment.AssertFiles(python2.Emit!);

            // One emitter writes for both: what is made from the C# does not depend on the platform. Only the runtime above it does.
            string text = PythonTestEnvironment.Program(python3);
            Assert.Equal(text, PythonTestEnvironment.Program(python2));
            Assert.NotEqual(PythonTestEnvironment.Runtime(python3), PythonTestEnvironment.Runtime(python2));

            // Python 2 reads a file without a declared encoding as ASCII, so every other character is written as an escape.
            foreach (PythonCompileResult compiled in new[] { python3, python2 })
            {
                string whole = PythonTestEnvironment.Source(compiled);
                int other = whole.ToList().FindIndex(character => character > 126 || (character < 32 && character != '\n'));
                Assert.True(other < 0, other < 0 ? "" : $"Character U+{(int)whole[other]:X4} in: {whole.Substring(Math.Max(0, other - 60), Math.Min(120, whole.Length - Math.Max(0, other - 60)))}");
            }

            // The program part is in the syntax both read. (That Python 2.7 runs it, PythonAppTests shows.)
            string code = Code(text);
            foreach ((string name, string pattern) in NotShared)
            {
                Match match = Regex.Match(code, pattern, RegexOptions.Multiline);
                Assert.False(match.Success, !match.Success ? "" : $"{program} ({options.Name}) has {name}: {code.Substring(Math.Max(0, match.Index - 80), Math.Min(160, code.Length - Math.Max(0, match.Index - 80)))}");
            }

            // Every class is a new-style class of Python 2: it names its base.
            Assert.DoesNotMatch(new Regex(@"^\s*class \w+:", RegexOptions.Multiline), code);
        }
    }

    [Fact]
    public void A_program_started_with_the_other_Python_says_so_and_ends_with_exit_code_70()
    {
        PythonInterpreter? python3 = PythonRunner.Find(PythonTestEnvironment.Standard(Python3));
        PythonInterpreter? python2 = PythonRunner.Find(PythonTestEnvironment.Standard(Python2));
        Assert.Equal(70, PythonEmitter.WrongPythonExitCode);

        // The check is the first thing a program does, in syntax both Pythons read, so the other one gets as far as the check.
        foreach (string platform in PythonTestEnvironment.StandardNames)
        {
            string text = PythonTestEnvironment.Source(PythonTestEnvironment.Transpile("Apps/HelloWorld", BuildOptions.Default, platform));
            string[] lines = text.Split('\n');
            Assert.StartsWith("# Platform: ", lines[1]);
            Assert.Equal($"# Compiler: {PythonTestEnvironment.Compiler(platform)} ({PythonTestEnvironment.Standard(platform).Description}).", lines[2]);
            Assert.Equal("import sys", lines[3]);
            Assert.Equal(platform == Python3 ? "if sys.version_info[0] != 3 or sys.version_info < (3, 4):" : "if sys.version_info[0] != 2 or sys.version_info < (2, 7):", lines[4]);
            Assert.Equal("    sys.exit(70)", lines[6]);
        }

        Assert.SkipWhen(python3 == null || python2 == null, "Both Python 3 and Python 2.7 are needed to start a program with the wrong one.");
        (string Platform, PythonInterpreter Other)[] cases = { (Python3, python2!), (Python2, python3!) };
        foreach ((string platform, PythonInterpreter other) in cases)
        {
            foreach (string program in new[] { "Apps/HelloWorld", "Threads/ThreadBasics" })
            {
                PythonCompileResult compiled = PythonTestEnvironment.Transpile(program, BuildOptions.Default, platform);
                ProcessResult run = PythonRunner.Run(other, compiled.Emit!, null, TimeSpan.FromMinutes(1));
                Assert.Equal(70, run.ExitCode);
                Assert.Equal("", run.StandardOutput);
                Assert.Equal($"This program was built for {PythonTestEnvironment.Compiler(platform)} and cannot run on Python {other.Major}.{other.Minor}.\n", TestEnvironment.NormalizeNewlines(run.StandardError));
            }
        }
    }

    // ---- The collector --------------------------------------------------------------------------------------

    [Theory]
    [InlineData(Python3)]
    [InlineData(Python2)]
    public void The_methods_of_GC_ask_Python_and_none_throws(string platform)
    {
        const string program = "Python/GarbageCollector";
        PythonTestEnvironment.SkipWithoutPython(platform);

        // Python 3 counts its collections. Python 2.7 does not, so CollectionCount is 0 there.
        string expected = TestEnvironment.ExpectedOutput(program, BuildOptions.Default);
        Assert.Contains("CollectionCount after a collection: more\n", expected);
        if (platform == Python2) expected = expected.Replace("CollectionCount after a collection: more\n", "CollectionCount after a collection: the same\n");

        ProcessResult run = PythonTestEnvironment.Run(PythonTestEnvironment.Transpile(program, BuildOptions.Default, platform));
        Assert.Equal(expected, TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.Equal(0, run.ExitCode);
        Assert.Equal("", run.StandardError);

        // A debug build prints the same, and says once for each method what Python cannot answer.
        ProcessResult debug = PythonTestEnvironment.Run(PythonTestEnvironment.Transpile(program, BuildOptions.Default, platform, debug: true));
        Assert.Equal(expected, TestEnvironment.NormalizeNewlines(debug.StandardOutput));
        Assert.Equal(0, debug.ExitCode);
        string memory = "CS2X: warning: GC.GetTotalMemory() returns 0 on the Python target: Python does not say how much memory is in use.\n";
        string count = "CS2X: warning: GC.CollectionCount() returns 0 on Python 2.7: it does not count its collections.\n";
        Assert.Equal(platform == Python2 ? memory + count : memory, TestEnvironment.NormalizeNewlines(debug.StandardError));
    }

    // ---- Checks ---------------------------------------------------------------------------------------------

    private static readonly string[] CheckCalls =
    {
        "cs2x_not_null(", "cs2x_element(", "cs2x_element_nn(", "cs2x_index_nn(", "cs2x_cast(", "cs2x_divide_check(", "cs2x_new_length(",
        "cs2x_throw_null_reference(", "cs2x_throw_index_out_of_range(", "cs2x_throw_invalid_cast(", "cs2x_throw_divide_by_zero("
    };

    [Fact]
    public void A_default_build_has_no_check_and_each_option_writes_its_own()
    {
        foreach (string program in new[] { "Apps/Exceptions", "Apps/Arrays", "Apps/Arithmetic", "Apps/Classes" })
        {
            string plain = ProgramText(program, BuildOptions.Default);
            foreach (string call in CheckCalls) Assert.DoesNotMatch("(?<!def )" + Regex.Escape(call), plain);
        }

        // Python checks nothing the way C# means it, so a check is written where the C# has the operation.
        string all = ProgramText("Apps/Exceptions", BuildOptions.Checks);
        Assert.Contains("cs2x_not_null(", all);
        Assert.Contains("cs2x_cast(", all);
        Assert.Contains("cs2x_divide_check(", ProgramText("Apps/Arithmetic", BuildOptions.Checks));
        Assert.Matches(@"cs2x_(?:element|element_nn|index_nn)\(", ProgramText("Apps/Arrays", BuildOptions.Checks));

        // Only what an option asks for.
        string bounds = ProgramText("Apps/Exceptions", BuildOptions.BoundsChecksOnly);
        Assert.DoesNotContain("cs2x_not_null(", bounds);
        Assert.DoesNotContain("cs2x_cast(", bounds);
        Assert.DoesNotContain("cs2x_divide_check(", bounds);
        Assert.DoesNotContain("cs2x_divide_check(", ProgramText("Apps/Arithmetic", BuildOptions.NullChecksOnly));
        Assert.Contains("cs2x_divide_check(", ProgramText("Apps/Arithmetic", BuildOptions.ArithmeticChecksOnly));
    }

    [Theory]
    [InlineData(Python3)]
    [InlineData(Python2)]
    public void Without_the_checks_an_error_of_Python_is_not_an_exception_of_the_program(string platform)
    {
        PythonTestEnvironment.SkipWithoutPython(platform);

        // No catch of the program sees it, the finally blocks run, and Python ends the program with its traceback.
        ProcessResult plain = PythonTestEnvironment.Run(PythonTestEnvironment.Transpile("Python/PythonErrors", BuildOptions.Default, platform));
        Assert.Equal("0\nfinally\n", TestEnvironment.NormalizeNewlines(plain.StandardOutput));
        Assert.Contains("Traceback (most recent call last):", plain.StandardError);
        Assert.Contains("AttributeError: 'NoneType' object has no attribute 'Value'", plain.StandardError);
        Assert.Equal(1, plain.ExitCode);

        // With the check it is the exception of C#, at the same point.
        ProcessResult check = PythonTestEnvironment.Run(PythonTestEnvironment.Transpile("Python/PythonErrors", BuildOptions.NullChecksOnly, platform));
        Assert.Equal("0\nfinally\ncaught a NullReferenceException\n", TestEnvironment.NormalizeNewlines(check.StandardOutput));
        Assert.Equal("", check.StandardError);
        Assert.Equal(4, check.ExitCode);
    }

    [Theory]
    [InlineData(Python3, "divide", "ZeroDivisionError")]
    [InlineData(Python2, "divide", "ZeroDivisionError")]
    [InlineData(Python3, "remainder", "ValueError")]
    [InlineData(Python2, "remainder", "ValueError")]
    [InlineData(Python3, "root", "ValueError")]
    [InlineData(Python2, "root", "ValueError")]
    [InlineData(Python3, "power", "OverflowError")]
    [InlineData(Python2, "power", "OverflowError")]
    [InlineData(Python3, "single", null)]
    [InlineData(Python2, "single", null)]
    [InlineData(Python3, "values", null)]
    [InlineData(Python2, "values", null)]
    public void A_floating_point_operation_that_NET_answers_with_infinity_or_NaN_is_an_error_of_Python(string platform, string operation, string? error)
    {
        // One of the differences from .NET that the target has for speed (SPEC.md, "Floating point (Python target)"):
        // nothing is tested before a division or a call of Math, with or without the check options.
        PythonTestEnvironment.SkipWithoutPython(platform);
        foreach (BuildOptions options in new[] { BuildOptions.Default, BuildOptions.Checks })
        {
            ProcessResult run = PythonTestEnvironment.Run(PythonTestEnvironment.Transpile("Python/FloatErrors", options, platform), operation);
            if (error == null)
            {
                // Infinity and NaN are values of Python as of .NET: only those operations do not make them.
                string values = operation == "values" ? "True\nFalse\nTrue\nTrue\n" : "";
                Assert.Equal($"before\n{values}{operation}: 1\nfinally\n", TestEnvironment.NormalizeNewlines(run.StandardOutput));
                Assert.Equal("", run.StandardError);
                Assert.Equal(0, run.ExitCode);
                continue;
            }
            Assert.Equal("before\nfinally\n", TestEnvironment.NormalizeNewlines(run.StandardOutput));
            Assert.Contains("\n" + error + ": ", TestEnvironment.NormalizeNewlines(run.StandardError));
            Assert.Equal(1, run.ExitCode);
        }
    }

    [Theory]
    [InlineData(Python3)]
    [InlineData(Python2)]
    public void What_follows_the_floating_point_part_of_the_arithmetic_application_runs_on_its_own(string platform)
    {
        // Apps/Arithmetic divides 0.0 by 0.0, which ends it on this target (expected.python.txt, exitcode.python.txt).
        // The part of it that comes after that, the order of evaluation, is the program Python/ArithmeticOrder.
        string[] whole = TestEnvironment.ExpectedOutput("Apps/Arithmetic", BuildOptions.Default).Split('\n');
        string[] here = PythonTestEnvironment.ExpectedOutput("Apps/Arithmetic", BuildOptions.Default).Split('\n');
        string[] rest = TestEnvironment.ExpectedOutput("Python/ArithmeticOrder", BuildOptions.Default).Split('\n');
        // Before the division the two differ only where a number leaves the range of its type (SPEC.md, "Numbers on each
        // target"): 8 lines of integers that wrap around in .NET and are the number as it is here. What the program
        // wraps by hand, on the unsigned type, is the same on both.
        Assert.Equal(8, Enumerable.Range(0, here.Length - 1).Count(line => whole[line] != here[line]));
        Assert.Equal(whole.Take(9), here.Take(9));
        Assert.Equal(whole.Skip(whole.Length - rest.Length), rest);
        Assert.Equal(new[] { "True", "False", "True" }, whole.Skip(here.Length - 1).Take(whole.Length - rest.Length - here.Length + 1));
        Assert.Equal(1, PythonTestEnvironment.ExpectedExitCode("Apps/Arithmetic", BuildOptions.Default));

        PythonTestEnvironment.AssertRuns("Python/ArithmeticOrder", BuildOptions.Default, platform);
        PythonTestEnvironment.AssertRuns("Python/ArithmeticOrder", BuildOptions.Checks, platform);

        // The application itself ends with the error of Python, after everything before the division.
        PythonTestEnvironment.SkipWithoutPython(platform);
        ProcessResult run = PythonTestEnvironment.Run(PythonTestEnvironment.Transpile("Apps/Arithmetic", BuildOptions.Default, platform));
        Assert.Contains("ZeroDivisionError", run.StandardError);
        Assert.Equal(1, run.ExitCode);
    }

    [Theory]
    [InlineData(Python3)]
    [InlineData(Python2)]
    public void A_debug_build_prints_the_same(string platform)
    {
        PythonCompileResult compiled = PythonTestEnvironment.Transpile("Apps/Exceptions", BuildOptions.Checks, platform, debug: true);
        Assert.Contains("\ncs2x_debug = True\n", PythonTestEnvironment.Runtime(compiled));
        Assert.Contains("\ncs2x_debug = False\n", PythonTestEnvironment.Runtime(PythonTestEnvironment.Transpile("Apps/Exceptions", BuildOptions.Checks, platform)));

        // Nothing but the flag differs: the program part is the same.
        Assert.Equal(ProgramText("Apps/Exceptions", BuildOptions.Checks, platform), PythonTestEnvironment.Program(compiled));

        PythonTestEnvironment.SkipWithoutPython(platform);
        ProcessResult run = PythonTestEnvironment.Run(compiled);
        Assert.Equal(TestEnvironment.ExpectedOutput("Apps/Exceptions", BuildOptions.Checks), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.Equal(TestEnvironment.ExpectedExitCode("Apps/Exceptions"), run.ExitCode);
    }

    // ---- The fast forms -------------------------------------------------------------------------------------

    [Fact]
    public void A_sum_is_the_sum_of_Python_and_only_a_cast_of_the_program_brings_it_into_range()
    {
        string text = ProgramText("Apps/IntSums", BuildOptions.Default, Python3);

        // Returned, stored into a field, and read from an element at an index that is a sum: no test and no mask.
        Assert.Contains("def Program_Add(a, b):\n    return a + b\n", text);
        Assert.Contains("def Program_AddUnsigned(a, b):\n    return a + b\n", text);
        Assert.Contains("def Program_Mixed(a, b):\n    return ((a * 31) + b) - (a >> 3)\n", text);
        Assert.Contains("def Program_Elements(values, at):\n    return values[at] + values[at + 1]\n", text);
        Assert.Contains("    counter.Value = counter.Value + by\n    counter.Value = counter.Value + 1\n    counter.Bits = counter.Bits - 5\n    counter.Bits = counter.Bits - 1\n", text);

        // What the program casts by hand: one mask for an unsigned type, the low bits moved to both sides of zero for a signed one.
        Assert.Contains("    Program_state = (Program_state ^ (Program_state << 13)) & 0xFFFFFFFF\n", text);
        Assert.Contains(" = ((((sum_2 * 31) + Program_Add(a, b)) + 0x80000000) & 0xFFFFFFFF) - 0x80000000\n", text);
        Assert.Contains(" = ((unsignedSum * 31) + Program_AddUnsigned(ua, ub)) & 0xFFFFFFFF\n", text);

        // Both platforms and every check option print the same: PythonAppTests and PythonOptionAppTests run the program.
        Assert.Equal(text, ProgramText("Apps/IntSums", BuildOptions.Default, Python2));
    }

    [Fact]
    public void A_struct_argument_that_the_function_only_reads_is_not_copied()
    {
        string text = ProgramText("Apps/StructArguments", BuildOptions.Default, Python3);

        // The function reads it: the object of the caller's variable is passed.
        Assert.Contains("Program_Sum__Pair(value)", text);
        Assert.Contains("Program_Weigh(value, 10)", text);

        // The function changes it, or the call goes through a delegate: a copy.
        Assert.Contains("Program_Grow(Pair_clone(value))", text);

        // A later argument changes the caller's value: a copy, made before it.
        Assert.Contains("Program_Take(Pair_clone(first), Program_Change(first))", text);
        Assert.Contains("    _t2 = Pair_clone(first)\n    Pair_copy(first, Pair__ctor__Int32_Int32(Pair(), 43, 44))\n", text);

        // What leaves the function is a new object, and never the caller's.
        Assert.Contains("def Program_Same(pair):\n    return Pair_clone(pair)\n", text);
        Assert.Contains("def Program_Keep(pair):\n    return [Pair_clone(pair), Pair_clone(pair)]\n", text);
    }

    [Fact]
    public void A_struct_argument_is_copied_wherever_the_function_could_change_what_it_was_taken_from()
    {
        // What the program prints is the test that nobody can tell (PythonAppTests, Apps/StructAliases); this is where the copies are.
        string text = ProgramText("Apps/StructAliases", BuildOptions.Default, Python3);

        // The function stores into an object, a static, an array or a ref that it also has.
        Assert.Contains("Program_ViaObject(box, Vec_clone(box.Value))", text);
        Assert.Contains("Program_ViaWhole(box, Seg_clone(box.Line))", text);
        Assert.Contains("Program_ViaStatic(Vec_clone(Program_shared))", text);
        Assert.Contains("Program_ViaArray(values, Vec_clone(values[1]))", text);
        Assert.Contains("Program_ViaRef(local, Vec_clone(local))", text);
        Assert.Contains("Program_ViaRefAfter(Vec_clone(local), local)", text);
        Assert.Contains("Box_Take(box, Vec_clone(box.Value))", text);

        // Something the function calls does: a method, a virtual method, a delegate, a Dispose.
        Assert.Contains("Program_ViaDeepCall(Vec_clone(Program_shared))", text);
        Assert.Contains("Program_ViaVirtual(box, Vec_clone(box.Value))", text);
        Assert.Contains("Program_ViaToString(Teller(), Vec_clone(Program_shared))", text);
        Assert.Contains("Program_ViaDelegate(Program_ChangeShared, Vec_clone(Program_shared))", text);
        Assert.Contains("Program_ViaMadeDelegate(Vec_clone(Program_shared))", text);
        Assert.Contains("Program_ViaUsing(Vec_clone(Program_shared))", text);


        // The struct is its own argument, and the method changes the struct.
        Assert.Contains("Vec_Absorb(local, Vec_clone(local))", text);
        Assert.Contains("Seg_Turn(line, Seg_clone(line))", text);

        // A constructor writes into a new object, so it can read the value that the new one is assigned over.
        Assert.Contains("Seg_copy(line, Seg__ctor__Vec_Vec(Seg(), line.B, line.A))", text);

        // A function that only reads gets the caller's object, and what it copies, keeps or gives back is a new one.
        Assert.Contains("Program_LocalCopy(local)", text);
        Assert.Contains("def Program_LocalCopy(value):\n    copy = Vec_new()\n    Vec_copy(copy, value)\n", text);
        Assert.Contains("def Program_Lined(value):\n    line = Seg_new()\n    Vec_copy(line.A, value)\n    Vec_copy(line.B, value)\n    return line\n", text);
        Assert.Contains("def Program_Paired(value):\n    temp0 = System_ValueTuple_Vec_System_Int32()\n    temp0.Item1 = Vec_clone(value)\n", text);
        Assert.Contains("def Program_FieldGiven(line, first):\n    return Vec_clone(line.A if first else line.B)\n", text);

        Assert.Equal(text, ProgramText("Apps/StructAliases", BuildOptions.Default, Python2));
    }

    // ---- Threads --------------------------------------------------------------------------------------------

    private static readonly string[] ThreadForms =
    {
        "cs2x_monitor_enter(", "cs2x_monitor_exit(", "cs2x_lock_enter(", "cs2x_atomic_", "_PerThread", "(threading.local)",
        "cs2x_threads_begin()", "cs2x_threads_wait()", "def cs2x_thread_main("
    };

    [Theory]
    [InlineData("Apps/HelloWorld", false)]
    [InlineData("Apps/Classes", false)]
    [InlineData("Python/Locks", false)]
    [InlineData("Threads/ThreadNone", true)]
    public void A_program_that_cannot_start_a_thread_pays_nothing_for_threads(string program, bool usesTheRuntime)
    {
        PythonCompileResult compiled = PythonTestEnvironment.Transpile(program, BuildOptions.Default);

        // "lock" is its body, a [ThreadStatic] field is a variable of the module,
        // and Interlocked and Volatile are their C# code. (Monitor and Lock of the core library call the runtime
        // in a program that uses them, as Threads/ThreadNone does, and such a program notes which thread is the main one.)
        string text = PythonTestEnvironment.Program(compiled);
        foreach (string form in ThreadForms)
        {
            if (usesTheRuntime && (form.StartsWith("cs2x_monitor_", StringComparison.Ordinal) || form.StartsWith("cs2x_lock_", StringComparison.Ordinal) || form.StartsWith("cs2x_threads_", StringComparison.Ordinal))) continue;
            Assert.DoesNotContain(form, text);
        }

        // The part of the runtime that System.Threading is made of is only in a program that uses something native of it.
        string runtime = PythonTestEnvironment.Runtime(compiled);
        Assert.Equal(usesTheRuntime, runtime.Contains("\ndef cs2x_monitor_enter(", StringComparison.Ordinal));
        Assert.Equal(usesTheRuntime, runtime.Contains("\ndef cs2x_thread_create(", StringComparison.Ordinal));
        Assert.Equal(usesTheRuntime, runtime.Contains("\nimport threading\n", StringComparison.Ordinal));
    }

    [Fact]
    public void A_program_with_threads_has_the_locks_the_thread_statics_and_the_atomic_operations()
    {
        PythonCompileResult compiled = PythonTestEnvironment.Transpile("Python/ThreadPlaces", BuildOptions.Default);
        string runtime = PythonTestEnvironment.Runtime(compiled);
        string text = PythonTestEnvironment.Program(compiled);
        Assert.Contains("\nimport threading\n", runtime);
        Assert.Contains("\ndef cs2x_monitor_enter(", runtime);

        // The program waits for the threads it started before it ends, and a thread that ends with an exception ends the program.
        Assert.Contains("\n    cs2x_threads_begin()\n", text);
        Assert.Contains("cs2x_threads_wait()\n", text);
        Assert.Contains("\ndef cs2x_thread_main(thread):\n", text);

        // "lock (x)" enters and leaves the monitor of the object, or the Lock itself, and leaves it whatever happens.
        Assert.Matches(@"\n( +)cs2x_monitor_enter\((\w+)\)\n\1try:\n(?:\1 [^\n]*\n)+\1finally:\n\1    cs2x_monitor_exit\(\2\)\n", text);
        Assert.Matches(@"\n( +)cs2x_lock_enter\((\w+)\)\n\1try:\n(?:\1 [^\n]*\n)+\1finally:\n\1    cs2x_lock_exit\(\2\)\n", text);

        // A [ThreadStatic] field is a field of an object each thread has its own of; its initial value is that of the main thread.
        Assert.Contains("\nclass Program_PerThread(threading.local):\n", text);
        Assert.Contains("\nProgram_thread = Program_PerThread()\n", text);
        Assert.Contains("        self.Program_t_count = 0\n", text);
        Assert.Matches(@"\n        if cs2x_thread_is_main\(\):\n            self\.Program_t_initial = 7\n", text);
        Assert.Contains("Program_thread.Program_t_count", text);
        Assert.DoesNotMatch(new Regex(@"^Program_t_count = ", RegexOptions.Multiline), text);

        // Interlocked works on the variable itself: a static field, a field, an element, a local in its holder.
        Assert.Contains("cs2x_atomic_add_item(globals(), \"Program_s_count\", 1, 0x80000000)", text);
        Assert.Contains("cs2x_atomic_add_item(globals(), \"Program_s_wide\", 3000000000, 0x8000000000000000)", text);
        Assert.Contains("cs2x_atomic_add_field(Program_s_box, \"Count\", 1, 0x80000000)", text);
        Assert.Contains("cs2x_atomic_add_field(Program_thread, \"Program_t_count\", 4, 0x80000000)", text);
        Assert.Matches(@"cs2x_atomic_exchange_item\(\w+_h, 0, 100\)", text);
        Assert.Contains("cs2x_atomic_compare_exchange_ref_item(globals(), \"Program_s_head\", node, head)", text);
        Assert.DoesNotMatch(@"(?<!def )System_Threading_(?:Interlocked|Volatile)_\w+\(", text);
    }

    [Theory]
    [InlineData("Apps/Classes", @"\n +Registry__cctor\(\)\n +Lazy__cctor\(\)\n")]
    [InlineData("Threads/ThreadStaticConstructor", @"\n +Busy__cctor\(\)\n +Second__cctor\(\)\n +First__cctor\(\)\n +Shared__cctor\(\)\n +Program__cctor\(\)\n")]
    public void Static_constructors_are_called_before_Main_and_nothing_asks_whether_one_has_run(string program, string calls)
    {
        string text = ProgramText(program, BuildOptions.Default);
        Assert.Matches(calls + @" +(code = )?Program_Main\(", text);
        foreach (string sign in new[] { "_cctor_done", "_cctor_once", "cs2x_cctor_run" })
        {
            Assert.False(text.Contains(sign, StringComparison.Ordinal), $"The program contains '{sign}'.");
        }
        Assert.DoesNotContain("cs2x_cctor", PythonTestEnvironment.Runtime(PythonTestEnvironment.Transpile(program, BuildOptions.Default)));
    }

    [Theory]
    [InlineData(Python3)]
    [InlineData(Python2)]
    public void Static_constructors_run_before_Main_in_the_order_every_target_has(string platform)
    {
        // The one order every target has (SPEC.md, "When a static constructor runs").
        PythonTestEnvironment.AssertRuns("Runtime/StaticConstructorOrder", BuildOptions.Default, platform);
    }
}

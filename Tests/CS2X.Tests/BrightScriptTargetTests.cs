using System.IO.Compression;
using System.Text.RegularExpressions;
using CS2X.Core.Platforms;
using CS2X.Core.Projects;
using CS2X.Core.Targets;
using CS2X.Emitter.BrightScript;
using CS2X.Emitter.C;
using CS2X.Emitter.Java;
using CS2X.Emitter.JS;
using CS2X.Emitter.Python;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of the BrightScript target (AGENTS.md, "BrightScript target") other than running the
/// test applications, which BrightScriptAppTests does: the target and its platform, the command
/// line ("cs2x --target brightscript"), what the target refuses, the channel a build writes,
/// the names of a program, the methods of GC, the checks, what the target leaves to
/// BrightScript (SPEC.md), and its unsigned integers.
/// </summary>
public sealed class BrightScriptTargetTests
{
    private const string Roku = "roku-11.5";

    private static string Project => TestEnvironment.ProgramDirectory("Apps/HelloWorld");

    private static string FreshDirectory(string name)
    {
        string directory = Path.Combine(BrightScriptTestEnvironment.ArtifactsDirectory, "cli", TestEnvironment.PathName(name));
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        return directory;
    }

    private static string ProgramText(string program, BuildOptions options)
    {
        return BrightScriptTestEnvironment.Program(BrightScriptTestEnvironment.Transpile(program, options));
    }

    private static string Text(string program, string file)
    {
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(TestEnvironment.ProgramDirectory(program), file)));
    }

    // ---- The target and its platform ------------------------------------------------------------------

    [Fact]
    public void The_BrightScript_target_is_for_the_Roku_platform_and_no_other_target_is()
    {
        Assert.Equal(new[] { "c", "js", "java", "python", "brightscript", "hlsl" }, CS2X.CLI.Program.Targets.Select(target => target.Name));
        Assert.Same(BrightScriptCompiler.Target, Target.Find(CS2X.CLI.Program.Targets, "brightscript"));
        Assert.Same(BrightScriptCompiler.Target, Target.Find(CS2X.CLI.Program.Targets, "BrightScript"));
        Assert.Equal("Roku platforms (Roku OS from a version on: roku-11.5, roku-9.4, roku-7.1)", BrightScriptCompiler.Target.SupportedPlatforms);

        RokuPlatform roku = Assert.IsType<RokuPlatform>(TestEnvironment.FindPlatform(Roku));
        Assert.Same(roku, PlatformCatalog.All.OfType<RokuPlatform>().First());
        Assert.Equal("Roku platform", roku.KindName);
        Assert.Same(roku, TestEnvironment.FindPlatform("ROKU-11.5"));
        Assert.Equal((11, 5), (roku.Major, roku.Minor));
        Assert.Equal(Roku, BrightScriptTestEnvironment.PlatformName);

        foreach (Platform each in PlatformCatalog.All)
        {
            Assert.Equal(each is RokuPlatform, BrightScriptCompiler.Target.Supports(each));
            Assert.Equal(each is PythonPlatform, PythonCompiler.Target.Supports(each));
            Assert.Equal(each is JavaPlatform, JavaCompiler.Target.Supports(each));
            Assert.Equal(each is JavaScriptPlatform, JSCompiler.Target.Supports(each));
            Assert.Equal(each is not (RokuPlatform or PythonPlatform or JavaPlatform or JavaScriptPlatform or HlslPlatform), CCompiler.Target.Supports(each));
        }

        // A BrightScript program runs on a Roku device, so a program that names no platform is not for this machine.
        Assert.Same(roku, BrightScriptCompiler.Target.DefaultPlatform);
        Assert.Same(roku, BrightScriptCompiler.DefaultPlatform);

        // BoehmGC is for C programs on a PC: the Roku platform is not on its list.
        Assert.False(PlatformCatalog.AllowsBoehm(roku));
    }

    [Fact]
    public void A_project_gets_the_core_library_of_the_BrightScript_target()
    {
        // The test applications pick it by the property CS2XTarget (Tests/Apps/Directory.Build.props).
        ProjectInfo project = ProjectLoader.Load(ProjectLoader.ResolveProjectFile(Project), BrightScriptCompiler.BuildProperties);
        Assert.Equal(new[] { "CS2X.CoreLib.BrightScript" }, project.References.Select(reference => reference.Name));
        Assert.Equal("brightscript", BrightScriptCompiler.BuildProperties[ProjectLoader.TargetProperty]);

        // Every project of a BrightScript build has the symbol of the target, and those of the options.
        Assert.True(BrightScriptEmitter.BuildSymbols(null)[BrightScriptCompiler.TargetSymbol]);
        Assert.Equal("CS2X_BRIGHTSCRIPT", BrightScriptCompiler.TargetSymbol);
        IReadOnlyDictionary<string, bool> symbols = BrightScriptEmitter.BuildSymbols(BrightScriptTestEnvironment.Options(BuildOptions.BoundsChecksOnly));
        Assert.True(symbols["CS2X_BOUNDS_CHECKS"]);
        Assert.False(symbols["CS2X_NULL_CHECKS"]);
    }

    // ---- The command line -----------------------------------------------------------------------------

    [Fact]
    public void The_command_line_writes_a_channel_and_runs_it()
    {
        string directory = FreshDirectory("hello");
        string file = Path.Combine(directory, "source", "HelloWorld.brs");
        string package = Path.Combine(directory, "HelloWorld.zip");
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(Project, "--target", "brightscript", "-o", directory);
        Assert.Equal(0, written.ExitCode);
        Assert.Equal($"cs2x: wrote {file}\ncs2x: wrote {package}\n", written.Output);
        Assert.Equal(
            new[] { package, Path.Combine(directory, "manifest"), file }.Order(StringComparer.Ordinal),
            Directory.GetFiles(directory, "*", SearchOption.AllDirectories).Order(StringComparer.Ordinal));

        // Without --platform the program is for Roku OS 11.5, not for this machine; the name of the platform gives the same file.
        string text = TestEnvironment.NormalizeNewlines(File.ReadAllText(file));
        Assert.StartsWith(
            "' HelloWorld: generated by CS2X (BrightScript emitter). Do not edit; change the C# source instead.\n" +
            "' Platform: roku-11.5 (Roku OS 11.5 and later, on a Roku streaming player or television).\n", text);
        string named = FreshDirectory("hello-roku-11.5");
        Assert.Equal(0, TestEnvironment.CommandLine(Project, "--target", "BRIGHTSCRIPT", "--platform", Roku, "-o", named, "--quiet", "--single-file").ExitCode);
        Assert.Equal(text, TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(named, "source", "HelloWorld.brs"))));

        // The manifest is what a Roku device asks of a channel, and the .zip file holds the manifest and the source file: what is sideloaded.
        Assert.Equal("title=HelloWorld\nmajor_version=1\nminor_version=0\nbuild_version=0\n", TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "manifest"))));
        using (ZipArchive archive = ZipFile.OpenRead(package))
        {
            Assert.Equal(new[] { "manifest", "source/HelloWorld.brs" }, archive.Entries.Select(entry => entry.FullName).Order(StringComparer.Ordinal));
            using var reader = new StreamReader(archive.GetEntry("source/HelloWorld.brs")!.Open());
            Assert.Equal(text, TestEnvironment.NormalizeNewlines(reader.ReadToEnd()));
        }

        // The file is ASCII, and the program starts where a channel starts.
        Assert.DoesNotContain(text, c => c > '~');
        Assert.Contains("\nsub Main(args as dynamic)\n    cs2x_begin(args, false)\n", text);
        Assert.Contains("\n' Program.Main()\nsub Program_Main()\n    cs2x_console_write_line(\"Hello, World!\")\n", text);

        BrightScriptTestEnvironment.SkipWithoutSimulator();
        string output = FreshDirectory("hello-run");
        TestEnvironment.CommandLineResult run = TestEnvironment.CommandLine(Project, "--target", "brightscript", "-o", output, "--run", "--quiet");
        Assert.Equal(0, run.ExitCode);
        Assert.Equal(TestEnvironment.ExpectedOutput("Apps/HelloWorld", BuildOptions.Default), run.Output);
        Assert.Equal("", run.Error);
    }

    [Fact]
    public void The_command_line_passes_on_the_arguments_and_the_exit_code_of_the_program()
    {
        BrightScriptTestEnvironment.SkipWithoutSimulator();

        // Apps/Using ends with an exception nothing catches: exit code 1, and the message on standard error.
        TestEnvironment.CommandLineResult failed = TestEnvironment.CommandLine(
            TestEnvironment.ProgramDirectory("Apps/Using"), "--target", "brightscript", "-o", FreshDirectory("using"), "--run", "--quiet");
        Assert.Equal(1, failed.ExitCode);
        Assert.Equal(TestEnvironment.ExpectedOutput("Apps/Using", BuildOptions.Default), failed.Output);
        Assert.Contains("Unhandled exception. System.InvalidOperationException: unhandled", failed.Error);

        // What follows "--" is for the program: any text, also what a deep link of Roku could not carry as it is.
        TestEnvironment.CommandLineResult chosen = TestEnvironment.CommandLine(
            TestEnvironment.ProgramDirectory("BrightScript/Arguments"), "--target", "brightscript", "-o", FreshDirectory("arguments"), "--run", "--quiet",
            "--", "one", "two words", "x=1,y&z", "", "\u00E4\u20AC");
        Assert.Equal(45, chosen.ExitCode);
        Assert.Equal("5\n[one]\n[two words]\n[x=1,y&z]\n[]\n[\u00E4\u20AC]\nno line end\n", chosen.Output);
        Assert.Equal("", chosen.Error);

        // Without arguments Main gets an empty array.
        ProcessResult none = BrightScriptTestEnvironment.Run(BrightScriptTestEnvironment.Transpile("BrightScript/Arguments", BuildOptions.Default));
        Assert.Equal(40, none.ExitCode);
        Assert.Equal("0\nno line end\n", TestEnvironment.NormalizeNewlines(none.StandardOutput));
    }

    [Theory]
    [InlineData("brightscript", "win-11 x64", "cs2x: Target 'brightscript' does not support platform 'win-11 x64', which is a native platform. It supports Roku platforms (Roku OS from a version on: roku-11.5, roku-9.4, roku-7.1) only.")]
    [InlineData("brightscript", "wasm-2.0", "cs2x: Target 'brightscript' does not support platform 'wasm-2.0', which is a hosted platform.")]
    [InlineData("brightscript", "es-2015", "cs2x: Target 'brightscript' does not support platform 'es-2015', which is a general JavaScript platform.")]
    [InlineData("brightscript", "java-25", "cs2x: Target 'brightscript' does not support platform 'java-25', which is a Java platform.")]
    [InlineData("brightscript", "python-3.4", "cs2x: Target 'brightscript' does not support platform 'python-3.4', which is a Python platform.")]
    [InlineData("js", "roku-11.5", "cs2x: Target 'js' does not support platform 'roku-11.5', which is a Roku platform.")]
    [InlineData("java", "roku-11.5", "cs2x: Target 'java' does not support platform 'roku-11.5', which is a Roku platform.")]
    [InlineData("python", "roku-11.5", "cs2x: Target 'python' does not support platform 'roku-11.5', which is a Roku platform.")]
    [InlineData("c", "roku-11.5", "cs2x: Target 'c' does not support platform 'roku-11.5', which is a Roku platform. It supports native platforms (an operating system on a CPU) and hosted platforms (WebAssembly, asm.js, Native Client) only.")]
    [InlineData(null, "roku-11.5", "cs2x: Target 'c' does not support platform 'roku-11.5', which is a Roku platform.")]
    public void A_platform_of_another_target_is_refused(string? target, string platform, string message)
    {
        // The platform does not choose the target: each is given on its own, and the two must fit.
        string directory = FreshDirectory("pair-" + (target ?? "none") + "-" + platform);
        var arguments = new List<string> { Project, "-o", directory, "--platform", platform };
        if (target != null) arguments.AddRange(new[] { "--target", target });

        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.Equal(2, refused.ExitCode);
        Assert.Contains(message, refused.Error);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    [Theory]
    [InlineData("--multi-file", null, "a BrightScript program is always one source file")]
    [InlineData("--compiler", "gcc", "BrightScript is not compiled. --run runs the program in brs-node")]
    [InlineData("--compiler", "auto", "BrightScript is not compiled. --run runs the program in brs-node")]
    [InlineData("-c", "all", "BrightScript is not compiled. --run runs the program in brs-node")]
    [InlineData("--gc", "portable", "the garbage collector of a BrightScript program is the one of the Roku device that runs it")]
    [InlineData("--gc", "boehm", "the garbage collector of a BrightScript program is the one of the Roku device that runs it")]
    [InlineData("--bdwgc", "somewhere", "the garbage collector of a BrightScript program is the one of the Roku device that runs it")]
    [InlineData("--gc-min-allocation", "4096", "the garbage collector of a BrightScript program is the one of the Roku device that runs it")]
    [InlineData("--collections", "memory", "the collections of a BrightScript program have one layout, the one of the target")]
    [InlineData("--collections", "speed", "the collections of a BrightScript program have one layout, the one of the target")]
    [InlineData("--optimization-level", "3", "BrightScript is not compiled")]
    [InlineData("--optimization-level", "2", "BrightScript is not compiled")]
    [InlineData("--no-simd", null, "a BrightScript program computes the vector types in BrightScript: it has no SIMD to turn off")]
    [InlineData("--simd-level", "x86-64-v3", "a BrightScript program is not built for a processor: the Roku device that runs it decides which instructions compute it")]
    [InlineData("--simd-level", "none", "a BrightScript program is not built for a processor: the Roku device that runs it decides which instructions compute it")]
    [InlineData("--simd-vector", "vector=avx2", "a BrightScript program is not built for a processor: the Roku device that runs it decides which instructions compute it")]
    [InlineData("--simd-vector", "vector256=software", "a BrightScript program is not built for a processor: the Roku device that runs it decides which instructions compute it")]
    [InlineData("--simd-extension", "aes", "a BrightScript program is not built for a processor: the Roku device that runs it decides which instructions compute it")]
    [InlineData("--thread-emulation=stackful", null, "BrightScript has no stack switch, so the threads of a BrightScript program are emulated without a stack per thread (--thread-emulation=nested, which the target uses by itself)")]
    public void An_option_of_another_target_is_refused_for_BrightScript(string option, string? value, string reason)
    {
        foreach (bool targetFirst in new[] { true, false })
        {
            string directory = FreshDirectory("option-" + option.TrimStart('-').Replace('=', '-') + (value == null ? "" : "-" + value) + (targetFirst ? "" : "-after"));
            var arguments = new List<string> { Project, "-o", directory };
            if (targetFirst) arguments.AddRange(new[] { "--target", "brightscript" });
            arguments.Add(option);
            if (value != null) arguments.Add(value);
            if (!targetFirst) arguments.AddRange(new[] { "--target", "brightscript" });

            TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());
            Assert.Equal(2, refused.ExitCode);
            Assert.Equal($"cs2x: option '{option}' is not for target 'brightscript': {reason}.\n", refused.Error);
            Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
        }
    }

    [Fact]
    public void The_options_every_target_has_are_taken_for_BrightScript()
    {
        string arrays = TestEnvironment.ProgramDirectory("Apps/Arrays");
        string plain = FreshDirectory("no-options");
        Assert.Equal(0, TestEnvironment.CommandLine(arrays, "--target", "brightscript", "-o", plain, "-q").ExitCode);
        string plainText = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(plain, "source", "Arrays.brs")));
        Assert.Contains("\n    cs2x_begin(args, false)\n", plainText);
        Assert.Contains("\n" + BrightScriptEmitter.ProgramMarker + "\n", plainText);

        // --single-file is what a BrightScript program always is, and a local of BrightScript has no value before it is assigned: neither changes a line.
        string same = FreshDirectory("same-options");
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(arrays, "--target", "brightscript", "--output", same, "--single-file", "--stack-nulling", "-q");
        Assert.Equal(0, written.ExitCode);
        Assert.Equal("", written.Output);
        Assert.Equal(plainText, TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(same, "source", "Arrays.brs"))));

        string all = FreshDirectory("common-options");
        Assert.Equal(0, TestEnvironment.CommandLine(arrays, "--target", "brightscript", "--output", all, "--checks", "--stack-nulling", "--debug", "-q").ExitCode);
        string checkedText = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(all, "source", "Arrays.brs")));
        Assert.Contains("\n    cs2x_begin(args, true)\n", checkedText);
        Assert.Matches(@"(?<!function )cs2x_(?:element|array_at)\(", checkedText);
        Assert.DoesNotMatch(@"(?<!function )cs2x_(?:element|array_at)\(", plainText);
    }

    [Fact]
    public void The_command_line_lists_the_BrightScript_target_its_platform_and_the_simulator()
    {
        TestEnvironment.CommandLineResult targets = TestEnvironment.CommandLine("targets");
        Assert.Equal(0, targets.ExitCode);
        Assert.Contains("\nbrightscript  BrightScript source: a Roku channel with one source file, which a Roku device runs; for Roku platforms (Roku OS from a version on: roku-11.5, roku-9.4, roku-7.1)\n", targets.Output);
        Assert.Contains("\nWithout --target: c.\n", targets.Output);

        TestEnvironment.CommandLineResult platforms = TestEnvironment.CommandLine("platforms");
        Assert.Equal(0, platforms.ExitCode);
        Assert.Contains("\n" + TestEnvironment.PlatformLine("roku-11.5", "Roku OS 11.5 and later, on a Roku streaming player or television; for the target brightscript") + "\n", platforms.Output);
        Assert.Contains("\nWithout --platform, for the target brightscript: roku-11.5.\n", platforms.Output);

        TestEnvironment.CommandLineResult help = TestEnvironment.CommandLine("--help");
        Assert.Contains("brightscript (BrightScript source: a Roku channel", help.Output);
        Assert.Contains("roku-11.5", help.Output);
        Assert.Contains(BrightScriptRunner.SimulatorVariable, help.Output);

        TestEnvironment.CommandLineResult toolchains = TestEnvironment.CommandLine("toolchains");
        if (BrightScriptRunner.CanRun) Assert.Contains($"\nbrs-node: {BrightScriptRunner.FindSimulator()} (on {BrightScriptRunner.FindNode()}); runs the target brightscript\n", toolchains.Output);
        else Assert.Contains("\nbrs-node: not found. ", toolchains.Output);
    }

    // ---- What the target refuses ----------------------------------------------------------------------

    private static void AssertRefused(string program, string id, string message)
    {
        BrightScriptCompileResult compiled = BrightScriptTestEnvironment.Transpile(program, BuildOptions.Default);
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
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory(program), "--target", "brightscript", "-o", directory);
        Assert.Equal(1, refused.ExitCode);
        Assert.Contains("error " + id + ": ", refused.Error);
        Assert.EndsWith(" error(s). No BrightScript was generated.\n", refused.Error);
        Assert.False(Directory.Exists(directory) && Directory.EnumerateFiles(directory, "*", SearchOption.AllDirectories).Any(), "A refused program must not be written.");
    }

    [Fact]
    public void Unsafe_code_is_refused_for_good()
    {
        // The C target says "not supported ... yet"; a BrightScript program has no memory to point into.
        AssertRefused("BrightScript/Unsafe", "CS2X1011", "Unsafe code (pointers, stackalloc, fixed, sizeof of a type that is not a primitive) is not supported by the CS2X BrightScript target");
        BrightScriptCompileResult compiled = BrightScriptTestEnvironment.Transpile("BrightScript/Unsafe", BuildOptions.Default);
        Assert.DoesNotContain(compiled.Diagnostics, diagnostic => diagnostic.ToString().Contains(" yet", StringComparison.Ordinal));
    }

    [Fact]
    public void An_extern_member_of_a_project_is_what_its_attribute_names()
    {
        // A function of BrightScript is called with the arguments, and BrightScript text is written as it is, with the
        // arguments in it: nothing checks that BrightScript has what is named.
        BrightScriptCompileResult compiled = BrightScriptTestEnvironment.Transpile("BrightScript/NativeCode", BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        string source = BrightScriptTestEnvironment.Source(compiled);
        Assert.Contains("UpTime(0) >= 0", source);
        Assert.Contains("Len(\"four\")", source);
        Assert.Contains("UCase(\"abc\")", source);
        Assert.Contains("Asc(Mid(\"abc\", 2, 1))", source);
    }

    [Fact]
    public void An_extern_member_of_a_project_runs_as_what_its_attribute_names()
    {
        // The four functions are ones the simulator has, as a Roku device does.
        BrightScriptTestEnvironment.AssertRuns("BrightScript/NativeCode", BuildOptions.Default);
    }

    [Fact]
    public void An_extern_member_without_the_attribute_is_refused()
    {
        AssertRefused("BrightScript/NativeCodeUnnamed", "CS2X1040",
            "'Program.Now()' is extern and has no [CS2X.Native(\"...\")] attribute, so the CS2X BrightScript target has nothing to write for it: name what it is in BrightScript with the attribute, or give it a body");
    }

    [Fact]
    public void An_extern_property_and_constructor_of_a_project_are_what_their_attributes_name()
    {
        // A property that is read is its text, one that is written the text of its set accessor with the value in
        // it, and "new" of a type that is an object of BrightScript is the text of its extern constructor.
        BrightScriptCompileResult compiled = BrightScriptTestEnvironment.Transpile("BrightScript/NativeMembers", BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        string source = BrightScriptTestEnvironment.Source(compiled);
        Assert.Contains("cs2x_console_write_line(Chr(65))", source);
        Assert.Contains("GetGlobalAA().AddReplace(\"cs2xTestCounter\", 5)", source);
        Assert.Contains("= CreateObject(\"roArray\", 4, true)", source);
        Assert.Contains(".Count()", source);
    }

    [Fact]
    public void An_extern_property_and_constructor_of_a_project_run_as_what_their_attributes_name()
    {
        BrightScriptTestEnvironment.AssertRuns("BrightScript/NativeMembers", BuildOptions.Default);
    }

    [Fact]
    public void An_extern_constructor_of_a_type_CS2X_writes_is_refused()
    {
        // What an extern constructor makes is a value of BrightScript, and only [CS2X.Native] on the type says what that is.
        AssertRefused("BrightScript/NativeConstructor", "CS2X1041",
            "'Table.Table()' is an extern constructor of 'Table', a type that CS2X writes itself, so there is nothing of BrightScript it can make: give the type a [CS2X.Native(\"...\")] attribute that names what it is in BrightScript, or give the constructor a body");
    }

    [Fact]
    public void A_program_that_cannot_start_a_thread_has_lock_as_its_body_and_Interlocked_as_its_code()
    {
        // A program that only names what threads have (lock, Interlocked, [ThreadStatic], Thread.Sleep) pays nothing
        // for threads. What a program that can start one is made of: BrightScriptThreadTests.
        const string program = "BrightScript/Locks";
        BrightScriptCompileResult compiled = BrightScriptTestEnvironment.Transpile(program, BuildOptions.Default);
        string text = BrightScriptTestEnvironment.Program(compiled);
        foreach (string form in new[] { "cs2x_monitor_", "cs2x_lock_", "cs2x_atomic_", "cs2x_thread_", "cs2x_threads_", "cs2x_yield", "cs2x_ts" }) Assert.DoesNotContain(form, text);

        // The thread runtime is not part of it either.
        Assert.DoesNotContain("cs2x_threads_begin", BrightScriptTestEnvironment.Runtime(compiled));
        Assert.DoesNotContain("cs2x_run_on_top", BrightScriptTestEnvironment.Runtime(compiled));

        // A [ThreadStatic] field is a static like every other: a key of the global associative array.
        Assert.Contains("m.Counter_perThread", text);
        BrightScriptTestEnvironment.AssertRuns(program, BuildOptions.Default);
    }

    // ---- The file ---------------------------------------------------------------------------------------

    public static IEnumerable<TheoryDataRow<string>> EveryProgram()
    {
        IEnumerable<string> programs = TestEnvironment.AllAppNames().Select(app => "Apps/" + app)
            .Concat(OptionAppTests.OptionPrograms())
            .Concat(new[] { "BrightScript/Names", "BrightScript/Locks", "BrightScript/GarbageCollector", "BrightScript/Errors", "BrightScript/Unsigned", "BrightScript/Arguments", "BrightScript/NoTryCatch", "BrightScript/Threads" })
            .Concat(TestEnvironment.ThreadAppNames().Select(app => "Threads/" + app))
            .Concat(TestEnvironment.ThreadReportNames().Select(app => "ThreadReports/" + app));
        foreach (string program in programs) yield return new TheoryDataRow<string>(program);
    }

    private static readonly Regex Declaration = new(@"^(?:function|sub) (\w+)\(([^)]*)\)", RegexOptions.Multiline | RegexOptions.CultureInvariant);

    [Theory]
    [MemberData(nameof(EveryProgram))]
    public void No_two_names_of_a_program_are_one_name_to_BrightScript(string program)
    {
        // BrightScript does not tell upper case from lower case: two functions whose names differ in case only are
        // one function there, and the second replaces the first without a word.
        string text = BrightScriptTestEnvironment.Source(BrightScriptTestEnvironment.Transpile(program, TestEnvironment.RequiredOptions(program)));
        Assert.DoesNotContain(text, c => c > '~' || (c < ' ' && c != '\n'));

        var functions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (Match match in Declaration.Matches(text))
        {
            Assert.True(functions.Add(match.Groups[1].Value), $"The function '{match.Groups[1].Value}' is declared twice.");

            // Nor two parameters of a function.
            var parameters = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string parameter in match.Groups[2].Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                string name = parameter.Split(' ')[0];
                Assert.True(parameters.Add(name), $"The function '{match.Groups[1].Value}' has the parameter '{name}' twice.");
                Assert.False(functions.Contains(name) && name != match.Groups[1].Value, $"The parameter '{name}' has the name of a function.");
            }
        }
        Assert.Contains("Main", functions);
        Assert.Contains("cs2x_begin", functions);

        // One channel: the manifest, the source file, and the two as a .zip file.
        BrightScriptTestEnvironment.AssertFiles(BrightScriptTestEnvironment.Transpile(program, TestEnvironment.RequiredOptions(program)).Emit!);
    }

    [Fact]
    public void Names_that_BrightScript_reads_as_its_own_are_other_names_in_the_program()
    {
        const string program = "BrightScript/Names";
        string text = ProgramText(program, BuildOptions.Default);

        // Two fields that differ in case only are two keys, and a field with the name of a function of an associative
        // array, or of a word of BrightScript, has another name.
        Assert.Contains("function Counter_new()\n    return {vt: m.Counter_vt, f_count: 0, f_Count_1: 0, f_items: 0, f_end: 0, f_m: 0, f_vt: 0, f: 0, f_Clear: 0}\n", text);
        Assert.Contains("function Wider_new()\n    return {vt: m.Wider_vt, f_count: 0, f_Count_1: 0, f_items: 0, f_end: 0, f_m: 0, f_vt: 0, f: 0, f_Clear: 0, f_COUNT_2: 0}\n", text);
        Assert.Contains("function pair_new()\n    return {f_next: 0, f_Next_0: 0}\n", text);

        // Two types, two methods and two static fields that differ in case only.
        Assert.Contains("    System_Console_WriteLine__Int32((m.program_2_value + program_2_main()) + program_2_MAIN_2(1))\n", text);
        Assert.Contains("    System_Console_WriteLine__Int32((m.Program_next + m.Program_Next_2) + m.Program_cs2x_seeds)\n", text);
        Assert.Contains("\nfunction Program_len(s) as integer\n", text);
        Assert.Contains("\nfunction Program_Len_2(s) as integer\n", text);

        // A parameter and a local with the name of a word or of a function of BrightScript, and locals that are one name there.
        Assert.Contains(
            "function Program_Step(then_2 as integer, step_2 as integer, to_2 as integer) as integer\n    function_3 = then_2 + step_2\n    sub_2 = function_3 * to_2\n" +
            "    mod_2 = sub_2 mod 7\n    and_2 = mod_2 + 1\n    not_2 = and_2 + 1\n    rem_2 = not_2 + 1\n    print_2 = rem_2 + 1\n", text);
        Assert.Contains("    System_Console_WriteLine__Int32(Len(text) + Len_2)\n", text);
        Assert.Contains("    Value = 1\n    value_2 = 2\n    VALUE_3 = 3\n    Program_Step_2 = 4\n", text);
        Assert.Contains("    m_2 = 30\n    self_2 = 31\n    main_2 = 32\n", text);
        Assert.DoesNotMatch(new Regex(@"^ *(?:rem|print|stop|dim|let|exit|invalid|box|each|endif|function|sub|mod|and|not|len|mid|chr|asc|str|instr|type|left|right|fix|m|self|main) = ", RegexOptions.Multiline | RegexOptions.IgnoreCase), text);

        BrightScriptTestEnvironment.AssertRuns(program, BuildOptions.Default);
        BrightScriptTestEnvironment.AssertRuns(program, BuildOptions.Checks);
    }

    // ---- The collector ----------------------------------------------------------------------------------

    [Fact]
    public void The_methods_of_GC_ask_BrightScript_and_none_throws()
    {
        const string program = "BrightScript/GarbageCollector";
        Assert.Contains("\nsub cs2x_gc_collect()\n    RunGarbageCollector()\nend sub\n", BrightScriptTestEnvironment.Runtime(BrightScriptTestEnvironment.Transpile(program, BuildOptions.Default)));

        ProcessResult run = BrightScriptTestEnvironment.AssertRuns(program, BuildOptions.Default);
        Assert.Equal("", run.StandardError);

        // A debug build prints the same, and says once for each method what BrightScript cannot answer.
        ProcessResult debug = BrightScriptTestEnvironment.AssertRuns(program, BuildOptions.Default, debug: true);
        Assert.Equal(
            "CS2X: warning: GC.GetTotalMemory() returns 0 on the BrightScript target: BrightScript does not say how much memory is in use.\n" +
            "CS2X: warning: GC.CollectionCount() returns 0 on the BrightScript target: BrightScript does not count its collections.\n",
            TestEnvironment.NormalizeNewlines(debug.StandardError));
    }

    // ---- Checks -----------------------------------------------------------------------------------------

    private static readonly string[] CheckCalls =
    {
        "cs2x_not_null(", "cs2x_element(", "cs2x_array_at(", "cs2x_cast(", "cs2x_divide_check(", "cs2x_new_length(",
        "cs2x_throw_null_reference()\n    return", "cs2x_string_at("
    };

    [Fact]
    public void A_default_build_has_no_check_and_each_option_writes_its_own()
    {
        foreach (string program in new[] { "Apps/Arrays", "Apps/Arithmetic", "Apps/Classes", "Apps/Strings" })
        {
            string plain = ProgramText(program, BuildOptions.Default);
            foreach (string call in CheckCalls) Assert.DoesNotContain(call, plain);
        }

        // BrightScript checks nothing the way C# means it, so a check is written where the C# has the operation.
        string all = ProgramText("BrightScript/Errors", BuildOptions.Checks);
        Assert.Contains("cs2x_not_null(", all);
        Assert.Matches(@"cs2x_(?:element|array_at)\(", all);
        Assert.Matches(@"cs2x_cast\w*\(", all);
        Assert.Matches(@"cs2x_div\w*\(", all);

        // Only what an option asks for.
        string bounds = ProgramText("BrightScript/Errors", BuildOptions.BoundsChecksOnly);
        Assert.DoesNotContain("cs2x_not_null(", bounds);
        Assert.DoesNotMatch(@"cs2x_cast\w*\(", bounds);
        Assert.DoesNotMatch(@"cs2x_div\w*\(", bounds);
        Assert.Matches(@"cs2x_(?:element|array_at)\(", bounds);
        string nulls = ProgramText("BrightScript/Errors", BuildOptions.NullChecksOnly);
        Assert.Contains("cs2x_not_null(", nulls);
        Assert.DoesNotMatch(@"cs2x_(?:element|array_at)\(", nulls);
        Assert.DoesNotMatch(@"cs2x_div\w*\(", nulls);
        Assert.Matches(@"cs2x_div\w*\(", ProgramText("BrightScript/Errors", BuildOptions.ArithmeticChecksOnly));
        Assert.Matches(@"cs2x_cast\w*\(", ProgramText("BrightScript/Errors", BuildOptions.CastChecksOnly));
    }

    [Theory]
    // Without the check: what BrightScript does. An error of BrightScript ends the program with exit code 1, after its finally blocks.
    [InlineData("null", "default", "before\n0\nfinally\n", 1, "'Dot' Operator attempted with invalid BrightScript Component or interface reference.")]
    [InlineData("index", "default", "before\n5\nfinally\n", 1, "Type Mismatch.")]
    [InlineData("store", "default", "before\n6\n9\nreached\nfinally\n", 0, null)]
    [InlineData("divide", "default", "before\nTrue\n3\nreached\nfinally\n", 0, null)]
    [InlineData("cast", "default", "before\nTrue\nfinally\n", 1, "Type Mismatch.")]
    // With it: the exception of C#, at the same point.
    [InlineData("null", "null-checks", "before\n0\nfinally\ncaught a NullReferenceException\n", 4, null)]
    [InlineData("index", "bounds-checks", "before\n5\nfinally\ncaught an IndexOutOfRangeException\n", 5, null)]
    [InlineData("store", "bounds-checks", "before\nfinally\ncaught an IndexOutOfRangeException\n", 5, null)]
    [InlineData("divide", "arithmetic-checks", "before\nfinally\ncaught a DivideByZeroException\n", 6, null)]
    [InlineData("cast", "cast-checks", "before\nfinally\ncaught an InvalidCastException\n", 7, null)]
    public void Without_a_check_the_program_gets_what_BrightScript_does_and_with_it_the_exception_of_CSharp(string what, string optionsName, string output, int exitCode, string? error)
    {
        BrightScriptTestEnvironment.SkipWithoutSimulator();
        ProcessResult run = BrightScriptTestEnvironment.Run(BrightScriptTestEnvironment.Transpile("BrightScript/Errors", BuildOptions.Parse(optionsName)), what);
        Assert.Equal(output, TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.Equal(exitCode, run.ExitCode);
        if (error == null) Assert.Equal("", run.StandardError);
        else Assert.Contains(error, run.StandardError);
    }

    [Fact]
    public void A_debug_build_prints_the_same()
    {
        const string program = "Apps/Exceptions";
        BrightScriptCompileResult compiled = BrightScriptTestEnvironment.Transpile(program, BuildOptions.Checks, debug: true);
        Assert.Contains("\n    cs2x_begin(args, true)\n", BrightScriptTestEnvironment.Program(compiled));

        // Nothing but the flag differs.
        Assert.Equal(ProgramText(program, BuildOptions.Checks), BrightScriptTestEnvironment.Program(compiled).Replace("cs2x_begin(args, true)", "cs2x_begin(args, false)"));
        Assert.Equal(BrightScriptTestEnvironment.Runtime(BrightScriptTestEnvironment.Transpile(program, BuildOptions.Checks)), BrightScriptTestEnvironment.Runtime(compiled));

        BrightScriptTestEnvironment.AssertRuns(program, BuildOptions.Checks, debug: true);
    }

    // ---- Numbers ----------------------------------------------------------------------------------------

    [Fact]
    public void A_number_is_the_number_of_BrightScript_and_only_a_cast_of_the_program_brings_it_into_range()
    {
        string text = ProgramText("Apps/IntSums", BuildOptions.Default);

        // An int is an Integer and a uint a LongInteger: a parameter and a result say which, and a sum is the sum of BrightScript.
        Assert.Contains("function Program_Add(a as integer, b as integer) as integer\n    return a + b\nend function\n", text);
        Assert.Contains("function Program_AddUnsigned(a as longinteger, b as longinteger) as longinteger\n    return a + b\nend function\n", text);
        Assert.Contains("function Program_Mixed(a as integer, b as integer) as integer\n    return ((a * 31) + b) - (a >> 3)\nend function\n", text);
        Assert.Contains("function Program_Elements(values, at as integer) as integer\n    return values[at] + values[at + 1]\nend function\n", text);

        // What the program casts by hand: one mask for a uint.
        Assert.Contains(" = ((unsignedSum * 31&) + Program_AddUnsigned(ua, ub)) and &hFFFFFFFF&\n", text);

        // BrightScript has no exclusive or: the bits that are in one operand and not in both.
        Assert.Matches(@"m\.Program_state = \(\((\w+) or (\w+)\) - \(\1 and \2\)\) and &hFFFFFFFF&\n", text);
    }

    [Fact]
    public void A_uint_is_a_LongInteger_and_a_ulong_from_2_to_the_63_up_is_a_negative_number()
    {
        const string program = "BrightScript/Unsigned";
        string[] here = Text(program, "expected.txt").Split('\n');
        string[] dotnet = Text(program, "dotnet.txt").Split('\n');
        Assert.Equal(dotnet.Length, here.Length);

        string[] Section(string[] lines, string name, string? next)
        {
            int from = Array.IndexOf(lines, name);
            int to = next == null ? lines.Length - 1 : Array.IndexOf(lines, next);
            Assert.True(from >= 0 && to > from);
            return lines[(from + 1)..to];
        }

        // A uint: its values, comparisons, division, remainder, right shift and text are those of .NET. It does not
        // wrap around by itself (a sum, a difference, a product, a left shift), and a cast brings it back. Converted
        // to a double it is the same number, which BrightScript prints with six digits.
        Assert.Equal(
            new[] { "4294967295", "True", "2147483647", "5", "268435455", "4294967295", "0", "0", "4294967295", "4294967295", "1", "1", "4294967280", "4294967280", "4294967295", "254" },
            Section(dotnet, "uint", "ulong below 2^63"));
        Assert.Equal(
            new[] { "4294967295", "True", "2147483647", "5", "268435455", "4.29497e+09", "4294967296", "0", "-1", "4294967295", "-8589934591", "1", "68719476720", "4294967280", "4294967295", "254" },
            Section(here, "uint", "ulong below 2^63"));

        // A ulong below 2^63 is the number of .NET.
        Assert.Equal(Section(dotnet, "ulong below 2^63", "ulong from 2^63 up"), Section(here, "ulong below 2^63", "ulong from 2^63 up"));

        // From 2^63 up it is a negative number to BrightScript: its text, a comparison with a smaller value, a
        // division, a remainder and a conversion to a double see that number. Its bits are those of .NET: ==, +, *,
        // &, |, >> and a cast give what they give there.
        Assert.Equal(
            new[] { "9223372036854775808", "18446744073709551615", "True", "True", "True", "4611686018427387904", "8", "9223372036854775807", "4611686018427387904", "15", "0", "1", "True", "65295", "True", "-1", "4294967295", "0" },
            Section(dotnet, "ulong from 2^63 up", null));
        Assert.Equal(
            new[] { "-9223372036854775808", "-1", "False", "True", "True", "-4611686018427387904", "-8", "0", "4611686018427387904", "15", "0", "1", "True", "65295", "False", "-1", "4294967295", "0" },
            Section(here, "ulong from 2^63 up", null));

        BrightScriptTestEnvironment.AssertRuns(program, BuildOptions.Default);
        BrightScriptTestEnvironment.AssertRuns(program, BuildOptions.Checks);
    }

    // ---- Static constructors ----------------------------------------------------------------------------

    [Theory]
    [InlineData("Apps/Classes", @"\n +cs2x_tables\(\)\n +cs2x_statics\(\)\n +Registry__cctor\(\)\n +Lazy__cctor\(\)\n")]
    public void Static_constructors_are_called_before_Main_and_nothing_asks_whether_one_has_run(string program, string calls)
    {
        string text = ProgramText(program, BuildOptions.Default);
        Assert.Matches(calls + @" +(code = )?Program_Main\(", text);
        foreach (string sign in new[] { "_cctor_done", "_cctor_once", "cs2x_cctor_run" })
        {
            Assert.False(text.Contains(sign, StringComparison.Ordinal), $"The program contains '{sign}'.");
        }
        Assert.DoesNotContain("cs2x_cctor", BrightScriptTestEnvironment.Runtime(BrightScriptTestEnvironment.Transpile(program, BuildOptions.Default)));
    }
}

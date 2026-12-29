using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Core.Tools;
using CS2X.Emitter.BrightScript;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// A program written as a library of the BrightScript target (AGENTS.md, "Libraries";
/// BrightScriptEmitter.Library.cs): "cs2x --compiler brightscript --output-type library-source"
/// writes the file of the program without the Main of a channel, with CS2X_Main, CS2X_Shutdown
/// and the methods the program exports as its functions.
///
/// The hosts are the Main of a channel (Tests/Libraries/Hosts/brightscript), which brs-node
/// runs together with the file of the library. A channel has one thread, so a host calls the
/// exported methods from a function of its own that the program calls while Main runs. Without
/// brs-node those tests report as skipped. A test run with BoehmGC has none of them
/// (BrightScriptTestEnvironment.InThisRun).
/// </summary>
public sealed class BrightScriptLibraryTests
{
    /// <summary>True when programs are run as BrightScript in this test run (TheoryWhen).</summary>
    public static bool InThisRun => BrightScriptTestEnvironment.InThisRun;

    private const string Library = "Libraries/Portable";

    private static string Fresh(string name)
    {
        string directory = Path.Combine(BrightScriptTestEnvironment.ArtifactsDirectory, "libraries", name);
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        return directory;
    }

    private static string HostFile(string name)
    {
        return Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Libraries", "Hosts", "brightscript", name + ".brs");
    }

    /// <summary>The file of a library, written by the command line.</summary>
    private static string Write(string program, string directory, params string[] more)
    {
        var arguments = new List<string> { TestEnvironment.ProgramDirectory(program), "--compiler", "brightscript", "--output-type", "library-source", "-o", directory };
        arguments.AddRange(more);
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.True(written.ExitCode == 0, written.Output + written.Error);
        Assert.Contains("cs2x: a library: its host has the file in the folder source of its channel and calls CS2X_Main", written.Output);

        // One file: a library is a file of the channel of its host, which has the manifest and is what is packaged.
        string name = Path.GetFileName(TestEnvironment.ProgramDirectory(program));
        string file = Path.Combine(directory, "source", name + ".brs");
        Assert.Equal(new[] { file }, Directory.GetFiles(directory, "*", SearchOption.AllDirectories));
        return file;
    }

    /// <summary>Runs the file of a library and the Main of a host as one channel in brs-node: what the channel printed, without what brs-node says when it has ended.</summary>
    private static string RunChannel(string library, string host, string? parameters = null)
    {
        var all = new List<string> { BrightScriptRunner.FindSimulator()!, library, HostFile(host) };
        if (parameters != null)
        {
            all.Add("-k");
            all.Add(parameters);
        }
        ProcessResult run = ProcessRunner.Run(BrightScriptRunner.FindNode()!, all, Path.GetDirectoryName(library), null, TimeSpan.FromMinutes(5));
        Assert.False(run.TimedOut, "The channel did not finish in time.\n" + run.Output);
        string text = TestEnvironment.NormalizeNewlines(run.StandardOutput);
        int finished = text.IndexOf("------ Finished '", StringComparison.Ordinal);
        return finished < 0 ? text : text.Substring(0, finished);
    }

    [Theory]
    [InlineData(BrightScriptTestEnvironment.PlatformName)]
    [InlineData(BrightScriptTestEnvironment.WithoutTryCatch)]
    public void A_library_is_one_file_without_the_Main_of_a_channel(string platform)
    {
        // Needs no simulator: a library of this target is its source.
        string library = TestEnvironment.NormalizeNewlines(File.ReadAllText(Write(Library, Fresh("portable-" + platform), "--platform", platform)));
        bool catches = platform != BrightScriptTestEnvironment.WithoutTryCatch;

        Assert.DoesNotContain("\nsub Main(", library, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("\nfunction CS2X_Main(args as dynamic) as integer\n    cs2x_library_begin(args, false)\n    code = 0\n", library);
        Assert.Contains("    code = Portable_Program_Main(cs2x_arguments())\n", library);
        Assert.Contains("\nsub CS2X_Shutdown()\n    GetGlobalAA().cs2x_shutdown = true\nend sub\n", library);

        // An exported method is a function of its name. A struct is an associative array the method gets a copy of.
        if (catches)
        {
            Assert.Contains(
                "\nfunction portable_add(left_ as integer, right_ as integer) as integer\n    try\n        cs2x_result = Portable_Exported_Add(left_, right_)\n" +
                "    catch cs2x_error\n        cs2x_library_failed(cs2x_error)\n    end try\n    return cs2x_result\nend function\n", library);
            Assert.Contains("        cs2x_result = Portable_Exported_Move(Portable_Point_clone(point), by)\n", library);
            Assert.Contains("\nsub portable_note(value as integer)\n    try\n        Portable_Exported_Note(value)\n", library);
            Assert.Contains("\nsub cs2x_library_failed(e as object)\n    if e.ex = invalid then throw e\n", library);
        }
        else
        {
            // A program for a Roku OS without try and catch has none: there a throw ends the channel where it is.
            Assert.Contains("\nfunction portable_add(left_ as integer, right_ as integer) as integer\n    return Portable_Exported_Add(left_, right_)\nend function\n", library);
            Assert.Contains("    return Portable_Exported_Move(Portable_Point_clone(point), by)\n", library);
            Assert.Contains("\nsub portable_note(value as integer)\n    Portable_Exported_Note(value)\nend sub\n", library);
            Assert.DoesNotContain("cs2x_library_failed", library);
            Assert.DoesNotContain("\n    try\n", library);
        }
        Assert.Contains("\nfunction portable_wide(value as longinteger, by as integer) as longinteger\n", library);

        // The channel of the same program has its Main, its manifest and its package, and none of it.
        string directory = Fresh("portable-exe-" + platform);
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(
            TestEnvironment.ProgramDirectory(Library), "--compiler", "brightscript", "--platform", platform, "--output-type", "exe-source", "-o", directory);
        Assert.True(written.ExitCode == 0, written.Output + written.Error);
        string channel = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "source", "Portable.brs")));
        Assert.Contains("\nsub Main(args as dynamic)\n", channel);
        Assert.DoesNotContain("CS2X_Main", channel);
        Assert.DoesNotContain("function portable_add", channel);
        Assert.True(File.Exists(Path.Combine(directory, "manifest")));
        Assert.True(File.Exists(Path.Combine(directory, "Portable.zip")));
    }

    [Theory]
    [InlineData("library-source", "--run")]
    [InlineData("library-source", "--output-library", "static")]
    [InlineData("library-source", "--output-library", "dynamic")]
    [InlineData("library")]
    public void What_a_BrightScript_library_does_not_take_is_refused(string type, params string[] more)
    {
        string directory = Fresh("refused-" + type + string.Join("-", more).Replace("--", "-"));
        var arguments = new List<string> { TestEnvironment.ProgramDirectory(Library), "--compiler", "brightscript", "--output-type", type, "-o", directory };
        arguments.AddRange(more);
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.Equal(2, refused.ExitCode);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
        if (type == "library") Assert.Contains("--output-type library-source writes the BrightScript of the library", refused.Error);
    }

    [TheoryWhen(nameof(InThisRun))]
    [InlineData("default")]
    [InlineData("--checks")]
    [InlineData("--no-try-catch")]
    [InlineData("--platform", BrightScriptTestEnvironment.WithoutTryCatch)]
    [InlineData("--platform", BrightScriptTestEnvironment.WithoutContinue)]
    public void A_host_in_BrightScript_runs_the_library_and_calls_it_from_inside_Main(params string[] more)
    {
        BrightScriptTestEnvironment.SkipWithoutSimulator();
        string[] options = more[0] == "default" ? Array.Empty<string>() : more;
        string file = Write(Library, Fresh("portable-host-" + string.Join("-", more).Replace("--", "")), options);
        string expected = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(TestEnvironment.ProgramDirectory(Library), "expected.single.txt")));

        Assert.Equal(expected, RunChannel(file, "host"));

        // CS2X_Shutdown before CS2X_Main, which is called without arguments: the program finds itself asked to end.
        Assert.Equal(
            "library: started with 0 arguments\nlibrary: asked to end\nlibrary: what it held while the host called was right\nlibrary: 0 counted, 0 wrong\nhost: CS2X_Main returned 7\nhost: its function was called\n",
            RunChannel(file, "host", "mode=early"));

        // An exception does not leave an exported method: the program reports it and ends the channel, and the host never gets the call back.
        Assert.Equal(
            "host: calls CS2X_Main\nlibrary: started with 2 arguments\nUnhandled exception. System.InvalidOperationException: the host asked for 5\n",
            RunChannel(file, "host", "mode=fail"));
    }

    [TheoryWhen(nameof(InThisRun))]
    [InlineData("Apps/HelloWorld")]
    [InlineData("Apps/Exceptions")]
    [InlineData("Apps/Unwinding")]
    [InlineData("Apps/Long")]
    [InlineData("Apps/StructResults")]
    [InlineData("Apps/Delegates")]
    [InlineData("Threads/ThreadBasics")]
    [InlineData("Threads/ThreadEvents")]
    [InlineData("Threads/ThreadExit")]
    [InlineData("Threads/ThreadLocks")]
    public void A_program_as_a_library_prints_what_it_prints_as_a_channel(string program)
    {
        BrightScriptTestEnvironment.SkipWithoutSimulator();
        bool threads = program.StartsWith("Threads/", StringComparison.Ordinal);
        string name = Path.GetFileName(TestEnvironment.ProgramDirectory(program));
        BuildOptions options = TestEnvironment.RequiredOptions(program);
        string file = Write(program, Fresh("run-" + name), options.Arguments().ToArray());

        string expected = threads ? BrightScriptTestEnvironment.ThreadFile(program, "expected")! : BrightScriptTestEnvironment.ExpectedOutput(program, options);
        int expectedExitCode = threads ? int.Parse((BrightScriptTestEnvironment.ThreadFile(program, "exitcode") ?? "0").Trim()) : BrightScriptTestEnvironment.ExpectedExitCode(program, options);

        // The host writes what CS2X_Main returned the way a channel of the tests writes its exit code.
        string text = RunChannel(file, "run");
        int mark = text.IndexOf(BrightScriptRunner.ExitMark);
        if (mark < 0)
        {
            // A program that ends itself (an exception nothing caught, what the thread emulation cannot run) ends the channel, the host with it:
            // the host does not get CS2X_Main back, and what such a program says of its end is on the console with what it printed.
            Assert.True(expectedExitCode != 0, "The host did not get CS2X_Main back:\n" + text);
            Assert.StartsWith(expected, text);
            Assert.True(text.Length > expected.Length, "The program did not say why it ended.");
            return;
        }
        string output = text.Substring(0, mark);
        string exit = text.Substring(mark + 1).Trim();
        Assert.Equal(expected, output);
        Assert.Equal("exit=" + expectedExitCode, exit);
    }

    private static string Emit(string folder, string text)
    {
        string directory = Path.Combine(BrightScriptTestEnvironment.ArtifactsDirectory, "libraries", folder);
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        Directory.CreateDirectory(directory);
        string file = Path.Combine(directory, "Program.cs");
        File.WriteAllText(file, text);
        ProjectInfo core = ProjectLoader.Load(Path.Combine(TestEnvironment.RepositoryRoot, "CS2X.CoreLib.BrightScript", "CS2X.CoreLib.BrightScript.csproj"));
        ProjectInfo project = ProjectLoader.FromSources("Program", directory, new[] { file }, new[] { core });
        var options = new BrightScriptEmitterOptions { Library = true };
        FrontEndResult front = FrontEnd.Load(project, BrightScriptCompiler.Analyzers?.Invoke(), BrightScriptEmitter.BuildSymbols(options), library: true);
        Assert.True(front.Success, string.Join("\n", front.Diagnostics));
        BrightScriptEmitResult emit = BrightScriptEmitter.Emit(front.Program!, front.Project!, Path.Combine(directory, "out"), options);
        Assert.Null(emit.ManifestFile);
        Assert.Null(emit.PackageFile);
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(emit.ScriptFile));
    }

    private const string Head = "using System;\nusing System.Runtime.InteropServices;\n\npublic static class Program\n{\n";

    [Theory]
    [InlineData("print")]
    [InlineData("Len")]
    [InlineData("Left")]
    [InlineData("RunUserInterface")]
    [InlineData("Main")]
    public void A_name_a_function_of_a_channel_cannot_have_is_refused_where_the_library_is_written(string name)
    {
        // The analyzers and the loader know no target (ExportTests): a word of BrightScript, in any case, is the emitter's to refuse.
        string text = Head + "    [UnmanagedCallersOnly(EntryPoint = \"" + name + "\")]\n    public static int Exported(int value) { return value + 1; }\n\n    public static void Run() { }\n}\n\npublic static class Start\n{\n    public static void Main() { Program.Run(); }\n}\n";
        BrightScriptEmitException refused = Assert.Throws<BrightScriptEmitException>(() => Emit("word-" + name, text));
        Assert.Contains($"'{name}' cannot be the name 'Program.Exported' is exported under (EntryPoint) in a library of the BrightScript target", refused.Message);
        Assert.Contains("Program.cs(6): ", refused.Message);
    }

    [Fact]
    public void Two_exported_names_that_differ_in_case_are_one_name_to_BrightScript()
    {
        string text = Head +
            "    [UnmanagedCallersOnly(EntryPoint = \"count\")]\n    public static int First() { return 1; }\n\n" +
            "    [UnmanagedCallersOnly(EntryPoint = \"Count\")]\n    public static int Second() { return 2; }\n\n    public static void Main() { }\n}\n";
        BrightScriptEmitException refused = Assert.Throws<BrightScriptEmitException>(() => Emit("case", text));
        Assert.Contains("'Count' cannot be the name 'Program.Second' is exported under", refused.Message);
        Assert.Contains("BrightScript does not tell upper case from lower case", refused.Message);
    }

    [Fact]
    public void A_name_made_from_the_program_goes_around_the_names_a_host_calls()
    {
        // "Program_Count" is what the method Program.Count would be called in the file, in any case: the exported name has it, and the method gets another.
        string text = Head +
            "    [UnmanagedCallersOnly(EntryPoint = \"program_count\")]\n    public static int Exported() { return Count(); }\n\n" +
            "    private static int s_total;\n\n    public static int Count() { s_total++; return s_total; }\n\n    public static void Main() { Console.WriteLine(Count()); }\n}\n";
        string library = Emit("names", text);
        Assert.Contains("\nfunction program_count() as integer\n    try\n        cs2x_result = Program_Exported()\n", library);
        Assert.Contains("\nfunction Program_Count_2() as integer\n", library);
    }
}

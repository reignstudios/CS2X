using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Core.Tools;
using CS2X.Emitter.Python;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// A program written as a library of the Python target (AGENTS.md, "Libraries";
/// PythonEmitter.Library.cs): "cs2x --compiler cpython --output-type library" and
/// "library-source" write the file of the program as a module that starts nothing when it is
/// loaded, with CS2X_Main, CS2X_Shutdown and the methods the program exports as its functions.
///
/// The hosts are programs in Python (Tests/Libraries/Hosts/python), the same file for both
/// versions, which import the module and are run by the Python of the version. Without that
/// Python those tests report as skipped. A test run with BoehmGC has none of them
/// (PythonTestEnvironment.InThisRun).
/// </summary>
public sealed class PythonLibraryTests
{
    /// <summary>True when programs are run as Python in this test run (TheoryWhen).</summary>
    public static bool InThisRun => PythonTestEnvironment.InThisRun;

    private const string Library = "Libraries/Portable";

    public static IEnumerable<TheoryDataRow<string>> Standards()
    {
        foreach (string standard in PythonTestEnvironment.StandardNames) yield return new TheoryDataRow<string>(standard);
    }

    private static string Fresh(string name)
    {
        string directory = Path.Combine(PythonTestEnvironment.ArtifactsDirectory, "libraries", name);
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        return directory;
    }

    private static string HostFile(string name)
    {
        return Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Libraries", "Hosts", "python", name + ".py");
    }

    /// <summary>The module of a library, written by the command line: the text of its file.</summary>
    private static string Write(string program, string type, string standard, string directory, params string[] more)
    {
        var arguments = new List<string> { TestEnvironment.ProgramDirectory(program), "--compiler", PythonTestEnvironment.Compiler(standard), "--output-type", type, "-o", directory };
        arguments.AddRange(more);
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.True(written.ExitCode == 0, written.Output + written.Error);
        string name = Path.GetFileName(TestEnvironment.ProgramDirectory(program));
        Assert.Contains($"cs2x: a library: its host imports the module {name} and calls CS2X_Main", written.Output);
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, name + ".py")));
    }

    private static ProcessResult RunHost(string standard, string host, params string[] arguments)
    {
        PythonInterpreter python = PythonRunner.Find(PythonTestEnvironment.Standard(standard))!;
        // -B: Python writes no cache files next to the module.
        var all = new List<string> { "-B", HostFile(host) };
        all.AddRange(arguments);
        ProcessResult run = ProcessRunner.Run(python.Path, all, null, null, TimeSpan.FromMinutes(5));
        Assert.False(run.TimedOut, "The host did not finish in time.\n" + run.Output);
        return run;
    }

    [Theory]
    [MemberData(nameof(Standards))]
    public void Both_library_types_write_a_module_that_starts_nothing(string standard)
    {
        // Needs no Python: a library of this target is its source, and "library" is the same as "library-source".
        string library = Write(Library, "library", standard, Fresh("portable-library-" + standard));
        string source = Write(Library, "library-source", standard, Fresh("portable-library-source-" + standard));
        Assert.Equal(library, source);

        Assert.DoesNotContain("cs2x_start(cs2x_main)", library);
        Assert.EndsWith("        cs2x_library_failed(error)\n", library);
        Assert.Contains("\ndef CS2X_Main(arguments=None):\n    return cs2x_library_main(cs2x_main, arguments, cs2x_library_failed)\n", library);
        Assert.Contains("\ndef CS2X_Shutdown():\n    cs2x_shutdown[0] = True\n", library);

        // A module that cannot run on the Python that loads it says so to its host, and does not end it.
        Assert.Contains("    raise ImportError(\"This library was built for ", library);
        Assert.DoesNotContain("sys.exit(70)", library);

        // An exported method is a function of that name: a struct is an object of its class, which the method gets a copy of.
        Assert.Contains("\ndef portable_add(left, right):\n    try:\n        return Portable_Exported_Add(left, right)\n    except BaseException as error:\n", library);
        Assert.Contains("\ndef portable_move(point, by):\n    try:\n        return Portable_Exported_Move(Portable_Point_clone(point), by)\n", library);
        Assert.Contains("\ndef portable_note(value):\n    try:\n        Portable_Exported_Note(value)\n", library);

        // The executable of the same program starts itself, and has none of it.
        string directory = Fresh("portable-exe-" + standard);
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(
            TestEnvironment.ProgramDirectory(Library), "--compiler", PythonTestEnvironment.Compiler(standard), "--output-type", "exe-source", "-o", directory);
        Assert.True(written.ExitCode == 0, written.Output + written.Error);
        string executable = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "Portable.py")));
        Assert.EndsWith("\ncs2x_start(cs2x_main)\n", executable);
        Assert.Contains("    sys.exit(70)\n", executable);
        Assert.DoesNotContain("CS2X_Main", executable);
        Assert.DoesNotContain("def portable_add", executable);
    }

    [Theory]
    [InlineData("--run")]
    [InlineData("--output-library", "static")]
    [InlineData("--output-library", "dynamic")]
    public void What_a_Python_library_does_not_take_is_refused(params string[] more)
    {
        string directory = Fresh("refused-" + string.Join("-", more).Replace("--", ""));
        var arguments = new List<string> { TestEnvironment.ProgramDirectory(Library), "--compiler", "cpython", "--output-type", "library", "-o", directory };
        arguments.AddRange(more);
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.Equal(2, refused.ExitCode);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    public static IEnumerable<TheoryDataRow<string, bool>> Hosts()
    {
        foreach (string standard in PythonTestEnvironment.StandardNames)
        {
            yield return new TheoryDataRow<string, bool>(standard, false);
            yield return new TheoryDataRow<string, bool>(standard, true);
        }
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Hosts))]
    public void A_host_in_Python_runs_the_library_and_calls_it_from_its_threads(string standard, bool checks)
    {
        PythonTestEnvironment.SkipWithoutPython(standard);
        string directory = Fresh("portable-host-" + standard + (checks ? "-checks" : ""));
        if (checks) Write(Library, "library", standard, directory, "--checks");
        else Write(Library, "library", standard, directory);

        // The host calls from four threads at once while a thread of the program works; several runs, since threads are about timing.
        string expected = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(TestEnvironment.ProgramDirectory(Library), "expected.threads.txt")));
        for (int run = 0; run < 5; run++)
        {
            ProcessResult ran = RunHost(standard, "host", directory);
            Assert.Equal(expected, TestEnvironment.NormalizeNewlines(ran.StandardOutput));
            Assert.Equal("", ran.StandardError);
            Assert.Equal(0, ran.ExitCode);
        }

        // CS2X_Shutdown before CS2X_Main, which is called on the first thread of the host and without arguments: the program starts and ends itself.
        ProcessResult early = RunHost(standard, "host", directory, "early");
        Assert.Equal(
            "library: started with 0 arguments\nlibrary: its own work was right\nlibrary: 0 counted, 0 wrong\nhost: CS2X_Main returned 7\n",
            TestEnvironment.NormalizeNewlines(early.StandardOutput));
        Assert.Equal("", early.StandardError);
        Assert.Equal(0, early.ExitCode);

        // An exception does not leave an exported method: the program reports it and ends, and the host never gets the call back.
        ProcessResult failed = RunHost(standard, "host", directory, "fail");
        Assert.Equal("host: starts a thread for CS2X_Main\nlibrary: started with 2 arguments\n", TestEnvironment.NormalizeNewlines(failed.StandardOutput));
        Assert.Contains("System.InvalidOperationException: the host asked for 5", failed.StandardError);
        Assert.Equal(1, failed.ExitCode);
    }

    public static IEnumerable<TheoryDataRow<string, string>> Programs()
    {
        // Programs of the tests as libraries: without threads, with threads the program waits for, with an exit code, and one that ends with an exception.
        foreach (string standard in PythonTestEnvironment.StandardNames)
        {
            foreach (string program in new[] { "Apps/HelloWorld", "Apps/Exceptions", "Apps/Unwinding", "Threads/ThreadBasics", "Threads/ThreadEvents", "Threads/ThreadExit", "Threads/ThreadUnhandled" })
            {
                yield return new TheoryDataRow<string, string>(program, standard);
            }
        }
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Programs))]
    public void A_program_as_a_library_prints_what_it_prints_as_an_executable(string program, string standard)
    {
        PythonTestEnvironment.SkipWithoutPython(standard);
        string name = Path.GetFileName(TestEnvironment.ProgramDirectory(program));
        string directory = Fresh("run-" + name + "-" + standard);
        BuildOptions options = TestEnvironment.RequiredOptions(program);
        string module = Write(program, "library-source", standard, directory, options.Arguments().ToArray());
        Assert.DoesNotContain("cs2x_start(cs2x_main)", module);

        ProcessResult ran = RunHost(standard, "run", directory, name);
        int expectedExitCode = PythonTestEnvironment.ExpectedExitCode(program, options);
        Assert.Equal(PythonTestEnvironment.ExpectedOutput(program, options), TestEnvironment.NormalizeNewlines(ran.StandardOutput));
        Assert.True(expectedExitCode == ran.ExitCode, $"Exit code {ran.ExitCode}, expected {expectedExitCode}.\nStandard error:\n{ran.StandardError}");
    }

    private static string Emit(string folder, string text)
    {
        string directory = Path.Combine(PythonTestEnvironment.ArtifactsDirectory, "libraries", folder);
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        Directory.CreateDirectory(directory);
        string file = Path.Combine(directory, "Program.cs");
        File.WriteAllText(file, text);
        ProjectInfo core = ProjectLoader.Load(Path.Combine(TestEnvironment.RepositoryRoot, "CS2X.CoreLib.Python", "CS2X.CoreLib.Python.csproj"));
        ProjectInfo project = ProjectLoader.FromSources("Program", directory, new[] { file }, new[] { core });
        var options = new PythonEmitterOptions { Library = true };
        FrontEndResult front = FrontEnd.Load(project, PythonCompiler.Analyzers?.Invoke(), PythonEmitter.BuildSymbols(options), library: true);
        Assert.True(front.Success, string.Join("\n", front.Diagnostics));
        PythonEmitResult emit = PythonEmitter.Emit(front.Program!, front.Project!, Path.Combine(directory, "out"), options);
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(emit.ScriptFile));
    }

    private const string Head = "using System;\nusing System.Runtime.InteropServices;\n\npublic static class Program\n{\n";

    [Theory]
    [InlineData("def")]
    [InlineData("lambda")]
    [InlineData("print")]
    [InlineData("len")]
    [InlineData("sys")]
    public void A_name_a_function_of_a_Python_module_cannot_have_is_refused_where_the_library_is_written(string name)
    {
        // The analyzers and the loader know no target (ExportTests): a word of Python is the emitter's to refuse.
        string text = Head + "    [UnmanagedCallersOnly(EntryPoint = \"" + name + "\")]\n    public static int Exported(int value) { return value + 1; }\n\n    public static void Main() { }\n}\n";
        PythonEmitException refused = Assert.Throws<PythonEmitException>(() => Emit("word-" + name, text));
        Assert.Contains($"'{name}' cannot be the name 'Program.Exported' is exported under (EntryPoint) in a library of the Python target", refused.Message);
        Assert.Contains("Program.cs(6): ", refused.Message);
    }

    [Fact]
    public void A_name_made_from_the_program_goes_around_the_names_a_host_calls()
    {
        // "Program_Count" is what the method Program.Count would be called in the file: the exported name has it, and the method gets another.
        string text = Head +
            "    [UnmanagedCallersOnly(EntryPoint = \"Program_Count\")]\n    public static int Exported() { return Count(); }\n\n" +
            "    private static int s_total;\n\n    public static int Count() { s_total++; return s_total; }\n\n    public static void Main() { Console.WriteLine(Count()); }\n}\n";
        string module = Emit("names", text);
        Assert.Contains("\ndef Program_Count():\n    try:\n        return Program_Exported()\n", module);
        Assert.Contains("\ndef Program_Count_2():\n", module);
    }

    [Fact]
    public void A_library_with_an_exported_method_is_a_program_the_threads_of_its_host_call()
    {
        // The program starts no thread. With an exported method its per-thread field is one for each thread and its lock is taken; without, it is the program an executable is.
        string body =
            "    [ThreadStatic]\n    private static int t_count;\n\n    private static readonly object s_gate = new object();\n    private static int s_total;\n\n" +
            "    public static int Count()\n    {\n        t_count++;\n        lock (s_gate) { s_total++; }\n        return t_count + s_total;\n    }\n\n" +
            "    public static void Main() { Console.WriteLine(Count()); }\n}\n";
        string called = Emit("threads-called", Head + "    [UnmanagedCallersOnly(EntryPoint = \"count\")]\n    public static int Exported() { return Count(); }\n\n" + body);
        string alone = Emit("threads-alone", Head + body);

        Assert.Contains("(threading.local)", called);
        Assert.Contains("cs2x_monitor_enter(", called);
        Assert.Contains("\ndef cs2x_monitor_enter(", called);
        Assert.Contains("    cs2x_threads_begin()\n", called);
        Assert.Contains("\ndef count():\n", called);

        Assert.DoesNotContain("(threading.local)", alone);
        Assert.DoesNotContain("cs2x_monitor_enter", alone);
        Assert.DoesNotContain("cs2x_threads_begin", alone);
        Assert.Contains("\ndef CS2X_Main(arguments=None):\n", alone);
    }
}

using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Core.Tools;
using CS2X.Emitter.JS;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// A program written as a library of the JavaScript target (AGENTS.md, "Libraries";
/// JSEmitter.Library.cs): "cs2x --compiler js --output-type library-source" writes the file of
/// the program so that it starts nothing when it is loaded and gives its host one object, with
/// CS2X_Main, CS2X_Shutdown and the methods the program exports.
///
/// The hosts are programs in JavaScript for node.js (Tests/Libraries/Hosts/js). JavaScript has
/// one thread, so a host calls the exported methods from a function of its own that the
/// program calls while Main runs. Without node.js those tests report as skipped. A test run
/// with BoehmGC has none of them (JSTestEnvironment.InThisRun).
/// </summary>
public sealed class JSLibraryTests
{
    /// <summary>True when programs are run as JavaScript in this test run (TheoryWhen).</summary>
    public static bool InThisRun => JSTestEnvironment.InThisRun;

    private const string Library = "Libraries/Portable";

    private static string Fresh(string name)
    {
        string directory = Path.Combine(JSTestEnvironment.ArtifactsDirectory, "libraries", name);
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        return directory;
    }

    private static string HostFile(string name)
    {
        return Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Libraries", "Hosts", "js", name + ".js");
    }

    /// <summary>The file of a library, written by the command line.</summary>
    private static string Write(string program, string compiler, string directory, params string[] more)
    {
        var arguments = new List<string> { TestEnvironment.ProgramDirectory(program), "--compiler", compiler, "--output-type", "library-source", "-o", directory };
        arguments.AddRange(more);
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.True(written.ExitCode == 0, written.Output + written.Error);
        string name = Path.GetFileName(TestEnvironment.ProgramDirectory(program));
        Assert.Contains($"cs2x: a library: its host loads the file and calls CS2X_Main of the object it gives (require in node.js, the global {name} elsewhere)", written.Output);

        // One file: a library has no page that loads it, whichever engines it is for.
        Assert.Equal(new[] { name + ".js" }, Directory.GetFiles(directory).Select(Path.GetFileName));
        return Path.Combine(directory, name + ".js");
    }

    private static ProcessResult RunHost(string host, params string[] arguments)
    {
        var all = new List<string> { HostFile(host) };
        all.AddRange(arguments);
        ProcessResult run = ProcessRunner.Run(JSRunner.FindNode()!, all, null, null, TimeSpan.FromMinutes(2));
        Assert.False(run.TimedOut, "The host did not finish in time.\n" + run.Output);
        return run;
    }

    [Theory]
    [InlineData("js")]
    [InlineData("js-chrome-41")]
    [InlineData("js-node-4")]
    public void A_library_is_one_file_that_starts_nothing(string compiler)
    {
        // Needs no node.js: a library of this target is its source.
        string library = TestEnvironment.NormalizeNewlines(File.ReadAllText(Write(Library, compiler, Fresh("portable-" + compiler))));

        // Nothing runs when the file is loaded: no static constructor and no Main outside CS2X_Main, and nothing ends the engine.
        Assert.DoesNotContain("cs2x_finish(", library.Substring(library.IndexOf("/* ==== The library: what a host calls", StringComparison.Ordinal)));
        Assert.Contains("\ncs2x_library.CS2X_Main = function (args) {\n    var cs2x_exit_code = 0;\n    try {\n        Portable_Exported__cctor();\n        cs2x_exit_code = Portable_Program_Main(cs2x_library_arguments(args));\n", library);
        Assert.Contains("\ncs2x_library.CS2X_Shutdown = function () {\n    cs2x_shutdown = true;\n};\n", library);
        Assert.EndsWith(
            "\nif (typeof module === \"object\" && module !== null && typeof module.exports === \"object\" && module.exports !== null) module.exports = cs2x_library;\n" +
            "else cs2x_global.Portable = cs2x_library;\n})();\n", library);

        // An engine that cannot run the library tells whoever loads the file, and is not ended.
        Assert.Contains("\nif (cs2x_refusal !== null) {\n    throw new Error(cs2x_refusal);\n}\n", library);
        Assert.DoesNotContain("process.exit(70)", library);

        // An exported method is a function of the object under its name. A struct is an object the method gets a copy of,
        // its result a new object, and a long two numbers: two arguments, and an array of two as a result.
        Assert.Contains("\ncs2x_library.portable_add = function (left, right) {\n    try {\n        return Portable_Exported_Add(left, right);\n    } catch (error) {\n        throw cs2x_library_failed(error);\n    }\n};\n", library);
        Assert.Contains("        return Portable_Exported_Move(new Portable_Point(), Portable_Point$clone(point), by);\n", library);
        Assert.Contains("\ncs2x_library.portable_wide = function (value, value$hi, by) {\n    try {\n        return [Portable_Exported_Wide(value, value$hi, by), cs2x_hi];\n", library);
        Assert.Contains("\ncs2x_library.portable_note = function (value) {\n    try {\n        Portable_Exported_Note(value);\n", library);

        // The executable of the same program starts itself, and has none of it.
        string directory = Fresh("portable-exe-" + compiler);
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(
            TestEnvironment.ProgramDirectory(Library), "--compiler", compiler, "--output-type", "exe-source", "-o", directory);
        Assert.True(written.ExitCode == 0, written.Output + written.Error);
        string executable = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "Portable.js")));
        Assert.EndsWith("cs2x_finish(cs2x_exit_code);\n\n})();\n", executable);
        Assert.DoesNotContain("cs2x_library.", executable);
        Assert.DoesNotContain("module.exports", executable);
        Assert.Equal(compiler != "js-node-4", File.Exists(Path.Combine(directory, "Portable.html")));
    }

    [Theory]
    [InlineData("library-source", "--run")]
    [InlineData("library-source", "--output-library", "static")]
    [InlineData("library-source", "--output-library", "dynamic")]
    [InlineData("library")]
    public void What_a_JavaScript_library_does_not_take_is_refused(string type, params string[] more)
    {
        string directory = Fresh("refused-" + type + string.Join("-", more).Replace("--", "-"));
        var arguments = new List<string> { TestEnvironment.ProgramDirectory(Library), "--compiler", "js", "--output-type", type, "-o", directory };
        arguments.AddRange(more);
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.Equal(2, refused.ExitCode);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
        if (type == "library") Assert.Contains("--output-type library-source writes the JavaScript of the library", refused.Error);
    }

    [TheoryWhen(nameof(InThisRun))]
    [InlineData("js", false)]
    [InlineData("js", true)]
    [InlineData("js-node-4", false)]
    public void A_host_in_JavaScript_runs_the_library_and_calls_it_from_inside_Main(string compiler, bool checks)
    {
        JSTestEnvironment.SkipWithoutNode();
        string directory = Fresh("portable-host-" + compiler + (checks ? "-checks" : ""));
        string file = checks ? Write(Library, compiler, directory, "--checks") : Write(Library, compiler, directory);
        string expected = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(TestEnvironment.ProgramDirectory(Library), "expected.single.txt")));

        // The library as a module of node.js: require gives the object.
        ProcessResult ran = RunHost("host", file);
        Assert.Equal(expected, TestEnvironment.NormalizeNewlines(ran.StandardOutput));
        Assert.Equal("", ran.StandardError);
        Assert.Equal(0, ran.ExitCode);

        // CS2X_Shutdown before CS2X_Main, which is called without arguments: the program finds itself asked to end.
        ProcessResult early = RunHost("host", file, "early");
        Assert.Equal(
            "library: started with 0 arguments\nlibrary: asked to end\nlibrary: what it held while the host called was right\nlibrary: 0 counted, 0 wrong\nhost: CS2X_Main returned 7\nhost: its function was called\n",
            TestEnvironment.NormalizeNewlines(early.StandardOutput));
        Assert.Equal("", early.StandardError);
        Assert.Equal(0, early.ExitCode);

        // An exception does not leave an exported method: the program reports it and ends node.js, and the host never gets the call back.
        ProcessResult failed = RunHost("host", file, "fail");
        Assert.Equal("host: calls CS2X_Main\nlibrary: started with 2 arguments\n", TestEnvironment.NormalizeNewlines(failed.StandardOutput));
        Assert.Contains("System.InvalidOperationException: the host asked for 5", failed.StandardError);
        Assert.Equal(1, failed.ExitCode);
    }

    [TheoryWhen(nameof(InThisRun))]
    [InlineData("js")]
    [InlineData("js-node-4")]
    public void A_library_that_is_loaded_as_a_page_loads_a_script_is_the_global_of_its_name(string compiler)
    {
        JSTestEnvironment.SkipWithoutNode();
        string file = Write(Library, compiler, Fresh("portable-page-" + compiler));

        // A program for node.js alone refuses any other engine: whoever loads the file gets the error, and nothing is ended.
        if (compiler == "js-node-4")
        {
            ProcessResult refused = RunHost("host", file, "page");
            Assert.Contains("Error: CS2X: this program was built for node.js 4 or later", refused.StandardError);
            Assert.Equal("", refused.StandardOutput);
            Assert.Equal(1, refused.ExitCode);
            return;
        }

        // No process, no require and no module: the object is the global Portable, and the output goes to the functions the page gave.
        string expected = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(TestEnvironment.ProgramDirectory(Library), "expected.single.txt")));
        ProcessResult ran = RunHost("host", file, "page");
        Assert.Equal(expected, TestEnvironment.NormalizeNewlines(ran.StandardOutput));
        Assert.Equal("", ran.StandardError);
        Assert.Equal(0, ran.ExitCode);

        // Nothing ends the engine of a page. After an exception that leaves an exported method the program is left
        // the way Environment.Exit leaves it there: the function of the host does not get its call back, and CS2X_Main returns 1.
        ProcessResult failed = RunHost("host", file, "page-fail");
        Assert.Equal("host: calls CS2X_Main\nlibrary: started with 2 arguments\nhost: CS2X_Main returned 1\n", TestEnvironment.NormalizeNewlines(failed.StandardOutput));
        Assert.Contains("System.InvalidOperationException: the host asked for 5", failed.StandardError);
        Assert.Equal(0, failed.ExitCode);
    }

    [TheoryWhen(nameof(InThisRun))]
    [InlineData("Apps/HelloWorld")]
    [InlineData("Apps/Exceptions")]
    [InlineData("Apps/Unwinding")]
    [InlineData("Apps/Long")]
    [InlineData("Apps/StructResults")]
    [InlineData("Apps/Delegates")]
    public void A_program_as_a_library_prints_what_it_prints_as_an_executable(string program)
    {
        JSTestEnvironment.SkipWithoutNode();
        string name = Path.GetFileName(TestEnvironment.ProgramDirectory(program));
        BuildOptions options = TestEnvironment.RequiredOptions(program);
        string file = Write(program, "js", Fresh("run-" + name), options.Arguments().ToArray());

        ProcessResult ran = RunHost("run", file);
        int expectedExitCode = TestEnvironment.ExpectedExitCode(program);
        Assert.Equal(JSTestEnvironment.ExpectedOutput(program, options), TestEnvironment.NormalizeNewlines(ran.StandardOutput));
        Assert.True(expectedExitCode == ran.ExitCode, $"Exit code {ran.ExitCode}, expected {expectedExitCode}.\nStandard error:\n{ran.StandardError}");
    }

    private static string Emit(string folder, string text)
    {
        string directory = Path.Combine(JSTestEnvironment.ArtifactsDirectory, "libraries", folder);
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        Directory.CreateDirectory(directory);
        string file = Path.Combine(directory, "Program.cs");
        File.WriteAllText(file, text);
        ProjectInfo core = ProjectLoader.Load(Path.Combine(TestEnvironment.RepositoryRoot, "CS2X.CoreLib.JS", "CS2X.CoreLib.JS.csproj"));
        ProjectInfo project = ProjectLoader.FromSources("Program", directory, new[] { file }, new[] { core });
        var options = new JSEmitterOptions { Library = true };
        FrontEndResult front = FrontEnd.Load(project, JSCompiler.Analyzers?.Invoke(), JSEmitter.BuildSymbols(options), library: true);
        Assert.True(front.Success, string.Join("\n", front.Diagnostics));
        JSEmitResult emit = JSEmitter.Emit(front.Program!, front.Project!, Path.Combine(directory, "out"), options);
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(emit.ScriptFile));
    }

    private const string Head = "using System;\nusing System.Runtime.InteropServices;\n\npublic struct Pair\n{\n    public int A;\n    public int B;\n}\n\npublic static class Program\n{\n";

    [Theory]
    [InlineData("toString")]
    [InlineData("constructor")]
    [InlineData("__proto__")]
    [InlineData("hasOwnProperty")]
    public void A_name_every_JavaScript_object_has_is_refused_where_the_library_is_written(string name)
    {
        // The analyzers and the loader know no target (ExportTests): a name the object of a library cannot give a method is the emitter's to refuse.
        string text = Head + "    [UnmanagedCallersOnly(EntryPoint = \"" + name + "\")]\n    public static int Exported(int value) { return value + 1; }\n\n    public static void Main() { }\n}\n";
        JSEmitException refused = Assert.Throws<JSEmitException>(() => Emit("word-" + name.Trim('_'), text));
        Assert.Contains($"'{name}' cannot be the name 'Program.Exported' is exported under (EntryPoint) in a library of the JS target", refused.Message);
        Assert.Contains("Program.cs(12): ", refused.Message);
    }

    [Fact]
    public void A_word_of_JavaScript_is_a_name_an_exported_method_can_have()
    {
        // The methods are members of an object, which any word can name, and no function of the program has their names.
        string text = Head +
            "    [UnmanagedCallersOnly(EntryPoint = \"delete\")]\n    public static int Exported(int function) { return function + 1; }\n\n" +
            "    [UnmanagedCallersOnly(EntryPoint = \"Program_Main\")]\n    public static int Other() { return 2; }\n\n    public static void Main() { }\n}\n";
        string library = Emit("words", text);
        Assert.Contains("\ncs2x_library.delete = function (function_) {\n    try {\n        return Program_Exported(function_);\n", library);
        Assert.Contains("\ncs2x_library.Program_Main = function () {\n    try {\n        return Program_Other();\n", library);
        Assert.Contains("        Program_Main();\n", library);
    }

    [Fact]
    public void A_function_that_calls_the_host_can_be_running_twice()
    {
        // JSEmitter.Results.cs keeps the object of a struct local once for the whole program where its function cannot
        // be running twice. A function that calls code of the host can: the host calls an exported method from there.
        string body =
            "    [CS2X.Native(\"host_called\")]\n    private static extern void Host();\n\n" +
            "    private static Pair Make(int value)\n    {\n        Pair pair = new Pair();\n        pair.A = value;\n        pair.B = value * 2;\n        return pair;\n    }\n\n" +
            "    public static int Sum(int value, bool call)\n    {\n        Pair first = Make(value);\n        if (call) Host();\n        Pair second = Make(value + 1);\n        return first.A + first.B + second.A + second.B;\n    }\n\n" +
            "    public static void Main() { Console.WriteLine(Sum(1, true)); }\n}\n";
        string called = Emit("twice-called", Head + "    [UnmanagedCallersOnly(EntryPoint = \"sum\")]\n    public static int Exported(int value) { return Sum(value, false); }\n\n" + body);
        string alone = Emit("twice-alone", Head + body);

        // What the function holds across the call of the host is an object of each run; what it makes afterwards stays one object.
        string twice = JSTestEnvironment.Function(called, "Program_Sum");
        Assert.Contains("var first = Program_Make(new Pair(), value);", twice);
        Assert.Contains("Program_Make(Program_Sum$$second, ", twice);

        // Without an exported method the host has nothing to call, and the function is what it is in an executable.
        string once = JSTestEnvironment.Function(alone, "Program_Sum");
        Assert.Contains("Program_Make(Program_Sum$$first, value);", once);
        Assert.DoesNotContain("new Pair()", once);
    }
}

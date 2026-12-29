using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Core.Tools;
using CS2X.Emitter.Java;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// A program written as a library of the Java target (AGENTS.md, "Libraries";
/// JavaEmitter.Library.cs): "cs2x --compiler javac --output-type library" and
/// "library-source" write the Java files of the program, whose class cs2x.Start has no
/// "main" and has CS2X_Main, CS2X_Shutdown and the methods the program exports. A host
/// compiles those files with its own.
///
/// The hosts are programs in Java (Tests/Libraries/Hosts/java), which a test compiles with
/// the files of the library, with the Java compiler of the JDK, and runs with its virtual
/// machine. Without a JDK those tests report as skipped. A test run with BoehmGC has none of
/// them (JavaTestEnvironment.InThisRun).
/// </summary>
public sealed class JavaLibraryTests
{
    /// <summary>True when programs are run as Java in this test run (TheoryWhen).</summary>
    public static bool InThisRun => JavaTestEnvironment.InThisRun;

    private const string Library = "Libraries/Portable";

    private static string Fresh(string name)
    {
        string directory = Path.Combine(JavaTestEnvironment.ArtifactsDirectory, "libraries", name);
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        return directory;
    }

    private static string HostFile(string package, string name)
    {
        return Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Libraries", "Hosts", "java", package, name + ".java");
    }

    /// <summary>The Java files of a library, written by the command line.</summary>
    private static string Write(string program, string type, string directory, params string[] more)
    {
        var arguments = new List<string> { TestEnvironment.ProgramDirectory(program), "--compiler", "javac", "--output-type", type, "-o", directory };
        arguments.AddRange(more);
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.True(written.ExitCode == 0, written.Output + written.Error);
        Assert.Contains("cs2x: a library: its host compiles these files with its own and calls cs2x.Start.CS2X_Main", written.Output);
        return written.Output;
    }

    /// <summary>Compiles the files of a library with one file of a host, as a host does: the classes go to "host-classes".</summary>
    private static string CompileWithHost(string directory, string listName, string hostFile)
    {
        JavaToolchain jdk = JavaToolchain.Find()!;
        string classes = Path.Combine(directory, "host-classes");
        Directory.CreateDirectory(classes);
        ProcessResult compiled = ProcessRunner.Run(
            jdk.Compiler,
            new[] { "--release", JavaBuilder.Release.ToString(), "-encoding", "UTF-8", "-proc:none", "-Xlint:none", "-nowarn", "-d", classes, "@" + listName, hostFile },
            directory, null, TimeSpan.FromMinutes(10));
        Assert.True(compiled.Success, "The Java compiler refused the library with its host:\n" + compiled.CommandLine + "\n" + compiled.Output);
        return classes;
    }

    private static ProcessResult RunHost(string classes, string mainClass, params string[] arguments)
    {
        JavaToolchain jdk = JavaToolchain.Find()!;
        var all = new List<string> { "-cp", classes, mainClass };
        all.AddRange(arguments);
        ProcessResult run = ProcessRunner.Run(jdk.Launcher, all, null, null, TimeSpan.FromMinutes(2));
        Assert.False(run.TimedOut, "The host did not finish in time.\n" + run.Output);
        return run;
    }

    private static string StartOf(string directory)
    {
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "src", "cs2x", "Start.java")));
    }

    [Fact]
    public void Both_library_types_write_the_Java_files_and_build_no_jar()
    {
        // Needs no JDK: a library of this target is its source, and "library" is the same as "library-source".
        string library = Fresh("portable-library");
        string source = Fresh("portable-library-source");
        Write(Library, "library", library);
        Write(Library, "library-source", source);

        foreach (string directory in new[] { library, source })
        {
            Assert.True(File.Exists(Path.Combine(directory, "Portable.sources.txt")));
            Assert.Empty(Directory.GetFiles(directory, "*.jar", SearchOption.AllDirectories));
            Assert.Empty(Directory.GetFiles(directory, "*.class", SearchOption.AllDirectories));
        }
        Assert.Equal(StartOf(library), StartOf(source));

        string start = StartOf(library);
        Assert.DoesNotContain(" main(", start);
        Assert.Contains("    public static int CS2X_Main(java.lang.String[] args) {\n", start);
        Assert.Contains("    public static void CS2X_Shutdown() {\n        cs2x.runtime.Library.shutdown = true;\n    }\n", start);

        // An exported method is a method of that name with the types of Java: a struct is an object of its class, which the method gets a copy of.
        Assert.Contains("    public static int portable_add(int left, int right) {\n", start);
        Assert.Contains("    public static double portable_half(double value, float more, short less, char letter, boolean yes) {\n", start);
        Assert.Contains("    public static int portable_small(byte first, byte second, char third) {\n", start);
        Assert.Contains("    public static portable.Point portable_move(portable.Point point, int by) {\n", start);
        Assert.Contains("            return portable.Exported.Move(point.$clone(), by);\n", start);
        Assert.Contains("    public static void portable_note(int value) {\n", start);

        // The executable of the same program has "main" and none of it.
        string executable = Fresh("portable-exe-source");
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory(Library), "--compiler", "javac", "--output-type", "exe-source", "-o", executable);
        Assert.True(written.ExitCode == 0, written.Output + written.Error);
        string main = StartOf(executable);
        Assert.Contains("    public static void main(java.lang.String[] args) {\n", main);
        Assert.DoesNotContain("CS2X_Main", main);
        Assert.DoesNotContain("portable_add", main);
    }

    [Theory]
    [InlineData("--run")]
    [InlineData("--output-library", "static")]
    [InlineData("--output-library", "dynamic")]
    public void What_a_Java_library_does_not_take_is_refused(params string[] more)
    {
        string directory = Fresh("refused-" + string.Join("-", more).Replace("--", ""));
        var arguments = new List<string> { TestEnvironment.ProgramDirectory(Library), "--compiler", "javac", "--output-type", "library", "-o", directory };
        arguments.AddRange(more);
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.Equal(2, refused.ExitCode);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    [TheoryWhen(nameof(InThisRun))]
    [InlineData(false)]
    [InlineData(true)]
    public void A_host_in_Java_runs_the_library_and_calls_it_from_its_threads(bool checks)
    {
        JavaTestEnvironment.SkipWithoutJdk();
        string directory = Fresh(checks ? "portable-host-checks" : "portable-host");
        if (checks) Write(Library, "library", directory, "--checks");
        else Write(Library, "library", directory);
        string classes = CompileWithHost(directory, "Portable.sources.txt", HostFile("host", "Host"));

        // The host calls from four threads at once while a thread of the program works; several runs, since threads are about timing.
        string expected = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(TestEnvironment.ProgramDirectory(Library), "expected.threads.txt")));
        for (int run = 0; run < 5; run++)
        {
            ProcessResult ran = RunHost(classes, "host.Host");
            Assert.Equal(expected, TestEnvironment.NormalizeNewlines(ran.StandardOutput));
            Assert.Equal("", ran.StandardError);
            Assert.Equal(0, ran.ExitCode);
        }

        // CS2X_Shutdown before CS2X_Main, which is called on the first thread of the host and without arguments: the program starts and ends itself.
        ProcessResult early = RunHost(classes, "host.Host", "early");
        Assert.Equal(
            "library: started with 0 arguments\nlibrary: its own work was right\nlibrary: 0 counted, 0 wrong\nhost: CS2X_Main returned 7\n",
            TestEnvironment.NormalizeNewlines(early.StandardOutput));
        Assert.Equal("", early.StandardError);
        Assert.Equal(0, early.ExitCode);

        // An exception does not leave an exported method: the program reports it and ends, and the host never gets the call back.
        ProcessResult failed = RunHost(classes, "host.Host", "fail");
        Assert.Equal("host: starts a thread for CS2X_Main\nlibrary: started with 2 arguments\n", TestEnvironment.NormalizeNewlines(failed.StandardOutput));
        Assert.Contains("System.InvalidOperationException: the host asked for 5", failed.StandardError);
        Assert.Equal(1, failed.ExitCode);
    }

    public static IEnumerable<TheoryDataRow<string>> Programs()
    {
        // Programs of the tests as libraries: without threads, with threads the program waits for, with an exit code, and one that ends with an exception.
        foreach (string program in new[] { "Apps/HelloWorld", "Apps/Exceptions", "Apps/Unwinding", "Threads/ThreadBasics", "Threads/ThreadEvents", "Threads/ThreadExit", "Threads/ThreadUnhandled" })
        {
            if (Directory.Exists(TestEnvironment.ProgramDirectory(program))) yield return new TheoryDataRow<string>(program);
        }
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Programs))]
    public void A_program_as_a_library_prints_what_it_prints_as_an_executable(string program)
    {
        JavaTestEnvironment.SkipWithoutJdk();
        string name = Path.GetFileName(TestEnvironment.ProgramDirectory(program));
        string directory = Fresh("run-" + name);
        BuildOptions options = TestEnvironment.RequiredOptions(program);
        Write(program, "library-source", directory, options.Arguments().ToArray());
        Assert.DoesNotContain(" main(", StartOf(directory));

        string classes = CompileWithHost(directory, name + ".sources.txt", HostFile("run", "Run"));
        ProcessResult ran = RunHost(classes, "run.Run");
        int expectedExitCode = TestEnvironment.ExpectedExitCode(program);
        Assert.Equal(TestEnvironment.ExpectedOutput(program, options), TestEnvironment.NormalizeNewlines(ran.StandardOutput));
        Assert.True(expectedExitCode == ran.ExitCode, $"Exit code {ran.ExitCode}, expected {expectedExitCode}.\nStandard error:\n{ran.StandardError}");
    }

    private static JavaEmitResult Emit(string folder, string text)
    {
        string directory = Path.Combine(JavaTestEnvironment.ArtifactsDirectory, "libraries", folder);
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        Directory.CreateDirectory(directory);
        string file = Path.Combine(directory, "Program.cs");
        File.WriteAllText(file, text);
        ProjectInfo core = ProjectLoader.Load(Path.Combine(TestEnvironment.RepositoryRoot, "CS2X.CoreLib.Java", "CS2X.CoreLib.Java.csproj"));
        ProjectInfo project = ProjectLoader.FromSources("Program", directory, new[] { file }, new[] { core });
        var options = new JavaEmitterOptions { Library = true };
        FrontEndResult front = FrontEnd.Load(project, JavaCompiler.Analyzers?.Invoke(), JavaEmitter.BuildSymbols(options), library: true);
        Assert.True(front.Success, string.Join("\n", front.Diagnostics));
        return JavaEmitter.Emit(front.Program!, front.Project!, Path.Combine(directory, "out"), options);
    }

    private const string Head = "using System;\nusing System.Runtime.InteropServices;\n\npublic static class Program\n{\n";

    [Theory]
    [InlineData("int")]
    [InlineData("synchronized")]
    [InlineData("wait")]
    [InlineData("hashCode")]
    [InlineData("getClass")]
    public void A_name_a_method_of_a_Java_class_cannot_have_is_refused_where_the_library_is_written(string name)
    {
        // The analyzers and the loader know no target (ExportTests): a word of Java is the emitter's to refuse.
        string text = Head + "    [UnmanagedCallersOnly(EntryPoint = \"" + name + "\")]\n    public static int Exported(int value) { return value + 1; }\n\n    public static void Main() { }\n}\n";
        JavaEmitException refused = Assert.Throws<JavaEmitException>(() => Emit("word-" + name, text));
        Assert.Contains($"'{name}' cannot be the name 'Program.Exported' is exported under (EntryPoint) in a library of the Java target", refused.Message);
        Assert.Contains("Program.cs(6): ", refused.Message);
    }

    [Fact]
    public void A_library_with_an_exported_method_is_a_program_the_threads_of_its_host_call()
    {
        // The program starts no thread. With an exported method its per-thread field is one for each thread and its lock is taken; without, it is the program an executable is.
        string body =
            "    [ThreadStatic]\n    private static int t_count;\n\n    private static readonly object s_gate = new object();\n    private static int s_total;\n\n" +
            "    public static int Count()\n    {\n        t_count++;\n        lock (s_gate) { s_total++; }\n        return t_count + s_total;\n    }\n\n" +
            "    public static void Main() { Console.WriteLine(Count()); }\n}\n";
        JavaEmitResult called = Emit("threads-called", Head + "    [UnmanagedCallersOnly(EntryPoint = \"count\")]\n    public static int Exported() { return Count(); }\n\n" + body);
        JavaEmitResult alone = Emit("threads-alone", Head + body);

        string calledProgram = File.ReadAllText(Path.Combine(called.SourceDirectory, "program", "Program.java"));
        string aloneProgram = File.ReadAllText(Path.Combine(alone.SourceDirectory, "program", "Program.java"));
        Assert.Contains("java.lang.ThreadLocal", calledProgram);
        Assert.Contains("synchronized", calledProgram);
        Assert.DoesNotContain("java.lang.ThreadLocal", aloneProgram);
        Assert.DoesNotContain("synchronized", aloneProgram);

        // Only the first has the thread runtime, and a method that is called from outside.
        Assert.True(File.Exists(Path.Combine(called.SourceDirectory, "cs2x", "runtime", "Threads.java")));
        Assert.False(File.Exists(Path.Combine(alone.SourceDirectory, "cs2x", "runtime", "Threads.java")));
        string calledStart = File.ReadAllText(Path.Combine(called.SourceDirectory, "cs2x", "Start.java"));
        string aloneStart = File.ReadAllText(Path.Combine(alone.SourceDirectory, "cs2x", "Start.java"));
        Assert.Contains("public static int count()", calledStart);
        Assert.Contains("cs2x.runtime.Threads.begin();", calledStart);
        Assert.Contains("public static int CS2X_Main(java.lang.String[] args)", aloneStart);
        Assert.DoesNotContain("cs2x.runtime.Threads", aloneStart);
    }
}

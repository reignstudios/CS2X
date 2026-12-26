using System.Collections.Concurrent;
using CS2X.Core.Platforms;
using CS2X.Emitter.Java;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// What the tests of the Java target share: transpiling a test program to Java once per
/// combination of options, building it into a .jar with the Java compiler of the JDK, and
/// running it with the Java virtual machine of the same JDK.
///
/// The JDK is found as "cs2x --target java --run" finds it (JavaToolchain.Find: the environment
/// variable CS2X_JDK, else JAVA_HOME, else javac on PATH). Without it, or with one that is older
/// than the release the sources are written for, the tests that build a program report as
/// skipped, with the reason, never as passed; the tests that only look at the generated Java
/// need none.
///
/// A Java program has the collector of its virtual machine, so a test run with BoehmGC
/// (CS2X_TEST_GC=boehm) has nothing to add: the tests that run the applications are not part
/// of it (InThisRun), as the ones of the JavaScript target are not.
/// </summary>
internal static class JavaTestEnvironment
{
    private static readonly ConcurrentDictionary<string, Lazy<JavaCompileResult>> Transpiled = new(StringComparer.OrdinalIgnoreCase);
    private static readonly ConcurrentDictionary<string, Lazy<JavaBuildResult>> Built = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>True when the applications are run as Java in this test run: in every run but the one with BoehmGC (TheoryWhen).</summary>
    public static bool InThisRun => TestEnvironment.HostedInThisRun;

    /// <summary>Where the Java of the test programs is written: artifacts/tests/java.</summary>
    public static string ArtifactsDirectory => Path.Combine(TestEnvironment.ArtifactsDirectory, "java");

    public static JavaPlatform Platform(string name) => Assert.IsAssignableFrom<JavaPlatform>(TestEnvironment.FindPlatform(name));

    public static JavaEmitterOptions Options(BuildOptions options, Platform? platform = null, bool debug = false)
    {
        return new JavaEmitterOptions
        {
            Platform = platform,
            Debug = debug,
            NullChecks = options.NullChecks,
            BoundsChecks = options.BoundsChecks,
            CastChecks = options.CastChecks,
            ArithmeticChecks = options.ArithmeticChecks,
            ArgumentChecks = options.ArgumentChecks,
            StackNulling = options.StackNulling
        };
    }

    private static string Folder(string program, BuildOptions options, bool debug)
    {
        return Path.GetFileName(TestEnvironment.ProgramDirectory(program))
            + (options.IsDefault ? "" : "-" + options.Name)
            + (debug ? "-debug" : "");
    }

    /// <summary>
    /// Transpiles a program ("Apps/Name", "Options/Name") to Java, once per combination of
    /// options and debug: artifacts/tests/java/Arrays-bounds-checks.
    /// </summary>
    public static JavaCompileResult Transpile(string program, BuildOptions options, bool debug = false)
    {
        string folder = Folder(program, options, debug);
        return Transpiled.GetOrAdd(folder, _ => new Lazy<JavaCompileResult>(() =>
        {
            string output = Path.Combine(ArtifactsDirectory, folder);
            if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
            return JavaCompiler.Compile(TestEnvironment.ProgramDirectory(program), output, Options(options, null, debug));
        })).Value;
    }

    /// <summary>
    /// The name of an environment variable of the tests: a file that gets one line for each
    /// program the tests build and for each one they run, with the compiler or the virtual
    /// machine that was used and, below the line of a build, what the Java compiler printed.
    /// It shows which JDK a test run used (CS2X_JDK) and whether its compiler warns.
    /// </summary>
    public const string LogVariable = "CS2X_TEST_JAVA_LOG";

    private static readonly object LogLock = new();

    private static void Log(string line, string output)
    {
        string? file = Environment.GetEnvironmentVariable(LogVariable);
        if (string.IsNullOrWhiteSpace(file)) return;
        var text = new System.Text.StringBuilder(line).Append('\n');
        foreach (string each in output.Replace("\r\n", "\n").Split('\n', StringSplitOptions.RemoveEmptyEntries)) text.Append("    | ").Append(each).Append('\n');
        lock (LogLock) File.AppendAllText(file, text.ToString());
    }

    public static void SkipWithoutJdk()
    {
        JavaToolchain? jdk = JavaToolchain.Find();
        Assert.SkipWhen(jdk == null, JavaToolchain.MissingMessage());
        Assert.SkipWhen(jdk!.Problem != null, jdk.Problem ?? "");
    }

    /// <summary>Builds a transpiled program into its .jar, once.</summary>
    public static JavaBuildResult Build(JavaCompileResult compiled)
    {
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        JavaBuildResult built = Built.GetOrAdd(compiled.Emit!.OutputDirectory, _ => new Lazy<JavaBuildResult>(() =>
        {
            JavaBuildResult result = JavaBuilder.Build(compiled.Emit!);
            Log($"build|{result.Toolchain?.Compiler}|Java {result.Toolchain?.Version}|{result.Toolchain?.Source}|{(result.Success ? "ok" : "failed")}|{compiled.Emit!.OutputDirectory}", result.Output);
            return result;
        })).Value;
        Assert.True(built.Success, "The Java compiler refused the program:\n" + built.CommandLine + "\n" + built.Output);
        return built;
    }

    /// <summary>Runs a built program with the Java virtual machine.</summary>
    public static ProcessResult Run(JavaBuildResult built, params string[] arguments)
    {
        ProcessResult run = JavaRunner.Run(built, arguments, TimeSpan.FromMinutes(2));
        Log($"run|{built.Toolchain?.Launcher}|Java {built.Toolchain?.Version}|{built.Toolchain?.Source}|exit {run.ExitCode}|{built.JarFile}", "");
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
        return run;
    }

    /// <summary>The text of one generated source file ("program/Program.java"), with "\n" line ends.</summary>
    public static string Source(JavaCompileResult compiled, string file)
    {
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        string path = Path.Combine(compiled.Emit!.SourceDirectory, file.Replace('/', Path.DirectorySeparatorChar));
        Assert.True(File.Exists(path), $"The program has no source file '{file}'.");
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(path));
    }

    /// <summary>
    /// What an emit writes: the folder "src" with one .java file for each type below it, and
    /// the list of those files. Nothing else is in the output directory before a build.
    /// </summary>
    public static void AssertFiles(JavaEmitResult emit)
    {
        Assert.Equal(Path.Combine(emit.OutputDirectory, "src"), emit.SourceDirectory);
        Assert.Equal(Path.Combine(emit.OutputDirectory, emit.ProgramName + ".sources.txt"), emit.SourceList);
        Assert.True(File.Exists(emit.SourceList), "The list of source files was not written.");

        // The list names every file, by its path from the output directory, and every file that is there is in the list.
        string[] listed = File.ReadAllLines(emit.SourceList).Select(line => line.Trim('"')).ToArray();
        string[] found = Directory.GetFiles(emit.SourceDirectory, "*", SearchOption.AllDirectories)
            .Select(file => Path.GetRelativePath(emit.OutputDirectory, file).Replace('\\', '/'))
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();
        Assert.Equal(found, listed.OrderBy(name => name, StringComparer.Ordinal));
        Assert.Equal(found, emit.SourceFiles.Select(file => Path.GetRelativePath(emit.OutputDirectory, file).Replace('\\', '/')).OrderBy(name => name, StringComparer.Ordinal));
        Assert.All(found, name => Assert.EndsWith(".java", name));
        Assert.Contains("src/cs2x/Start.java", found);
    }

    /// <summary>Runs a program and compares what it printed and its exit code with expected.txt and exitcode.txt.</summary>
    public static void AssertRuns(string program, BuildOptions options)
    {
        JavaCompileResult compiled = Transpile(program, options);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        AssertFiles(compiled.Emit!);

        JavaBuildResult built = Build(compiled);
        Assert.Equal(Path.Combine(compiled.Emit!.OutputDirectory, compiled.Emit.ProgramName + ".jar"), built.JarFile);

        ProcessResult run = Run(built);
        int expectedExitCode = TestEnvironment.ExpectedExitCode(program);
        Assert.Equal(TestEnvironment.ExpectedOutput(program, options), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.True(expectedExitCode == run.ExitCode, $"Exit code {run.ExitCode}, expected {expectedExitCode}.\nStandard error:\n{run.StandardError}");
    }
}

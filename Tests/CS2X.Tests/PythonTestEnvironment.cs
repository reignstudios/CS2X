using System.Collections.Concurrent;
using CS2X.Core.Platforms;
using CS2X.Core.Targets;
using CS2X.Emitter.Python;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// What the tests of the Python target share: transpiling a test program to Python once per
/// standard and combination of options, and running it with the Python of its standard.
///
/// A Python is found as "cs2x --compiler cpython --run" finds it (PythonRunner.Find: the
/// environment variable CS2X_PYTHON3 or CS2X_PYTHON2, else the registry on Windows, else PATH).
/// The two platforms need two Pythons. Without the one of a standard the tests that run a
/// program for it report as skipped, never as passed; the tests that only look at the
/// generated Python need none.
///
/// Expected output. A program prints the same on every target, so the file is expected.txt, or
/// expected.&lt;option&gt;.txt with an option that changes the output. Where the Python target
/// differs from .NET (SPEC.md, the sections of the Python target), the folder of the
/// program has expected.python.txt, which is used before expected.txt and after the file of an
/// option, and exitcode.python.txt next to it.
///
/// A Python program has the collector of its Python, so a test run with BoehmGC
/// (CS2X_TEST_GC=boehm) has nothing to add: the tests that run the applications are not part
/// of it (InThisRun), as the ones of the JavaScript and Java targets are not.
/// </summary>
internal static class PythonTestEnvironment
{
    private static readonly ConcurrentDictionary<string, Lazy<PythonCompileResult>> Transpiled = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>True when the applications are run as Python in this test run: in every run but the one with BoehmGC (TheoryWhen).</summary>
    public static bool InThisRun => TestEnvironment.HostedInThisRun;

    /// <summary>Where the Python of the test programs is written: artifacts/tests/python.</summary>
    public static string ArtifactsDirectory => Path.Combine(TestEnvironment.ArtifactsDirectory, "python");

    /// <summary>The standards of the target, by name: the default one first.</summary>
    public static IReadOnlyList<string> StandardNames { get; } = new[] { "python-3.4", "python-2.7" };

    public static PythonStandard Standard(string name) => Assert.IsType<PythonStandard>(LanguageStandards.Find(name));

    /// <summary>What the command line takes for a standard of the target: the compiler with the version in its name, "cpython-2.7" for "python-2.7".</summary>
    public static string Compiler(string standard) => PythonCompiler.Target.WordOf(Standard(standard));

    public static PythonEmitterOptions Options(BuildOptions options, PythonStandard? standard = null, bool debug = false)
    {
        return new PythonEmitterOptions
        {
            Standard = standard,
            Debug = debug,
            NullChecks = options.NullChecks,
            BoundsChecks = options.BoundsChecks,
            CastChecks = options.CastChecks,
            ArithmeticChecks = options.ArithmeticChecks,
            ArgumentChecks = options.ArgumentChecks,
            StackNulling = options.StackNulling
        };
    }

    private static string Folder(string program, BuildOptions options, string standard, bool debug)
    {
        return Path.GetFileName(TestEnvironment.ProgramDirectory(program))
            + (options.IsDefault ? "" : "-" + options.Name)
            + (debug ? "-debug" : "")
            + (standard == PythonCompiler.DefaultStandardName ? "" : "-" + standard);
    }

    /// <summary>
    /// Transpiles a program ("Apps/Name", "Options/Name") to Python, once per standard,
    /// combination of options and debug: artifacts/tests/python/Arrays-bounds-checks-python-2.7.
    /// </summary>
    public static PythonCompileResult Transpile(string program, BuildOptions options, string standard = PythonCompiler.DefaultStandardName, bool debug = false)
    {
        string folder = Folder(program, options, standard, debug);
        return Transpiled.GetOrAdd(folder, _ => new Lazy<PythonCompileResult>(() =>
        {
            string output = Path.Combine(ArtifactsDirectory, folder);
            if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
            return PythonCompiler.Compile(TestEnvironment.ProgramDirectory(program), output, Options(options, Standard(standard), debug));
        })).Value;
    }

    public static void SkipWithoutPython(string standard)
    {
        PythonStandard python = Standard(standard);
        Assert.SkipWhen(PythonRunner.Find(python) == null, PythonRunner.MissingMessage(python));
    }

    /// <summary>Runs a transpiled program with the Python of its standard.</summary>
    public static ProcessResult Run(PythonCompileResult compiled, params string[] arguments)
    {
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        ProcessResult run = PythonRunner.Run(compiled.Emit!, arguments, TimeSpan.FromMinutes(5));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
        return run;
    }

    /// <summary>The whole text of a transpiled program, with "\n" line ends.</summary>
    public static string Source(PythonCompileResult compiled)
    {
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(compiled.Emit!.ScriptFile));
    }

    /// <summary>
    /// The part of a program that is made from its C#: everything below the line
    /// PythonEmitter.ProgramMarker. Above it are the check of the Python version and the runtime,
    /// which is hand-written and has its parts for Python 2 and for Python 3.
    /// </summary>
    public static string Program(PythonCompileResult compiled)
    {
        string text = Source(compiled);
        int marker = text.IndexOf("\n" + PythonEmitter.ProgramMarker + "\n", StringComparison.Ordinal);
        Assert.True(marker >= 0, "The program has no line '" + PythonEmitter.ProgramMarker + "'.");
        Assert.Equal(marker, text.LastIndexOf("\n" + PythonEmitter.ProgramMarker + "\n", StringComparison.Ordinal));
        return text.Substring(marker + PythonEmitter.ProgramMarker.Length + 2);
    }

    /// <summary>The runtime part of a program: everything above the line PythonEmitter.ProgramMarker.</summary>
    public static string Runtime(PythonCompileResult compiled)
    {
        string text = Source(compiled);
        return text.Substring(0, text.Length - Program(compiled).Length);
    }

    /// <summary>What an emit writes: one file, "&lt;Project&gt;.py", and nothing else.</summary>
    public static void AssertFiles(PythonEmitResult emit)
    {
        Assert.Equal(Path.Combine(emit.OutputDirectory, emit.ProgramName + ".py"), emit.ScriptFile);
        Assert.Equal(new[] { emit.ScriptFile }, Directory.GetFiles(emit.OutputDirectory, "*", SearchOption.AllDirectories));
    }

    /// <summary>
    /// Applications of Tests/Apps that are not for this target. Apps/Long is about the 64 bits of
    /// long and ulong from its first line to its last: sums and products that wrap around,
    /// shifts whose count is taken modulo 64, hashes of thousands of values that rely on both. An
    /// integer of Python has no size (SPEC.md, "Numbers on each target"), so the program would
    /// compute with numbers of thousands of digits and end at the first negative shift count.
    /// What a long is on this target, and how a program wraps one by hand, is tested with
    /// Runtime/IntegerMath.
    /// </summary>
    private static readonly HashSet<string> NotForPython = new(StringComparer.Ordinal) { "Long" };

    /// <summary>The applications of Tests/Apps the Python target runs.</summary>
    public static IEnumerable<string> AppNames() => TestEnvironment.AllAppNames().Where(app => !NotForPython.Contains(app));

    /// <summary>The file with the Python target's own expected output of a program, or null: most programs have none.</summary>
    private static string? OwnExpected(string program)
    {
        string file = Path.Combine(TestEnvironment.ProgramDirectory(program), "expected.python.txt");
        return File.Exists(file) ? file : null;
    }

    /// <summary>True when the output of the program with these options is the one of an option (expected.&lt;option&gt;.txt).</summary>
    private static bool HasOptionOutput(string program, BuildOptions options)
    {
        string directory = TestEnvironment.ProgramDirectory(program);
        return options.CheckArguments().Any(argument => File.Exists(Path.Combine(directory, "expected." + argument.TrimStart('-') + ".txt")));
    }

    /// <summary>The expected standard output of a program on the Python target (see the summary of the class).</summary>
    public static string ExpectedOutput(string program, BuildOptions options)
    {
        if (!HasOptionOutput(program, options) && OwnExpected(program) is string own) return TestEnvironment.NormalizeNewlines(File.ReadAllText(own));
        return TestEnvironment.ExpectedOutput(program, options);
    }

    /// <summary>The expected exit code: exitcode.python.txt where expected.python.txt is the expected output, else exitcode.txt.</summary>
    public static int ExpectedExitCode(string program, BuildOptions options)
    {
        if (!HasOptionOutput(program, options) && OwnExpected(program) != null)
        {
            string file = Path.Combine(TestEnvironment.ProgramDirectory(program), "exitcode.python.txt");
            if (File.Exists(file)) return int.Parse(File.ReadAllText(file).Trim());
        }
        return TestEnvironment.ExpectedExitCode(program);
    }

    /// <summary>
    /// Runs a program on one standard and compares what it printed and its exit code with the
    /// expected ones. <paramref name="expectedName"/> names another file of the folder of the
    /// program ("expected.unchecked"), for a program whose output on Python is one the C target
    /// has a file for.
    /// </summary>
    public static void AssertRuns(string program, BuildOptions options, string standard, string? expectedName = null)
    {
        PythonCompileResult compiled = Transpile(program, options, standard);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        Assert.Equal(standard, compiled.Emit!.Standard.Name);
        AssertFiles(compiled.Emit);

        SkipWithoutPython(standard);
        ProcessResult run = Run(compiled);
        string expected = expectedName == null
            ? ExpectedOutput(program, options)
            : TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(TestEnvironment.ProgramDirectory(program), expectedName + ".txt")));
        int expectedExitCode = ExpectedExitCode(program, options);
        Assert.Equal(expected, TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.True(expectedExitCode == run.ExitCode, $"Exit code {run.ExitCode}, expected {expectedExitCode}.\nStandard error:\n{run.StandardError}");
    }
}

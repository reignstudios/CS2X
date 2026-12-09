using System.Collections.Concurrent;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>Locations and shared state of the test run.</summary>
internal static class TestEnvironment
{
    private static readonly Lazy<string> Root = new(FindRepositoryRoot);
    private static readonly ConcurrentDictionary<string, Lazy<CCompileResult>> Transpiled = new(StringComparer.OrdinalIgnoreCase);

    public static string RepositoryRoot => Root.Value;

    /// <summary>The test applications: one folder each under Tests/Apps.</summary>
    public static string AppsDirectory => Path.Combine(RepositoryRoot, "Tests", "Apps");

    /// <summary>Programs that CS2X must reject: one .cs file each under Tests/Diagnostics.</summary>
    public static string DiagnosticsDirectory => Path.Combine(RepositoryRoot, "Tests", "Diagnostics");

    public static string CoreLibProject => Path.Combine(RepositoryRoot, "CS2X.CoreLib.C", "CS2X.CoreLib.C.csproj");

    /// <summary>Where generated C and executables of test runs go, kept for inspection.</summary>
    public static string ArtifactsDirectory => Path.Combine(RepositoryRoot, "artifacts", "tests");

    private static string FindRepositoryRoot()
    {
        for (DirectoryInfo? directory = new DirectoryInfo(AppContext.BaseDirectory); directory != null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "CS2X.slnx"))) return directory.FullName;
        }
        throw new InvalidOperationException("The CS2X repository root (the folder with CS2X.slnx) was not found above " + AppContext.BaseDirectory);
    }

    public static IEnumerable<string> AppNames()
    {
        foreach (string directory in Directory.GetDirectories(AppsDirectory).OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
        {
            if (Directory.GetFiles(directory, "*.csproj").Length == 1) yield return Path.GetFileName(directory);
        }
    }

    public static string AppDirectory(string app) => Path.Combine(AppsDirectory, app);

    /// <summary>
    /// Transpiles a test application to C once per output mode, with the options it cannot do
    /// without (<see cref="RequiredOptions"/>) and nothing else; every compiler then builds the same C.
    /// </summary>
    public static CCompileResult Transpile(string app, COutputMode mode = COutputMode.SingleFile)
    {
        string program = "Apps/" + app;
        return Transpile(program, mode, RequiredOptions(program));
    }

    /// <summary>
    /// The file in a program's folder that lists the cs2x options the program needs in order to
    /// mean anything: one switch per line, "#" starts a comment. A program that expects the
    /// exception of a failed check (IndexOutOfRangeException, NullReferenceException, ...) needs the
    /// option that makes the check; without it the same code is undefined behaviour. The tests add
    /// these options to every build of the program, and CheckAuditTests verifies the list.
    /// The file is read by the tests only. cs2x itself takes options from its command line alone.
    /// </summary>
    public const string RequiredOptionsFile = "required-options.txt";

    private static readonly ConcurrentDictionary<string, BuildOptions> Required = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The options a program ("Apps/Name" or "Options/Name") declares in required-options.txt; none without the file.</summary>
    public static BuildOptions RequiredOptions(string program)
    {
        return Required.GetOrAdd(program, _ =>
        {
            string file = Path.Combine(ProgramDirectory(program), RequiredOptionsFile);
            if (!File.Exists(file)) return BuildOptions.Default;
            return BuildOptions.FromArguments(File.ReadAllLines(file)
                .Select(line => line.Split('#')[0].Trim())
                .Where(line => line.Length > 0));
        });
    }

    /// <summary>
    /// The distinct option combinations a program is built with: each combination of
    /// <see cref="BuildOptions.Matrix"/> plus the options the program requires. The first one is
    /// the program's own default: just what it requires.
    /// </summary>
    public static IReadOnlyList<BuildOptions> Combinations(string program)
    {
        BuildOptions required = RequiredOptions(program);
        return BuildOptions.Matrix.Select(options => options.With(required)).Distinct().ToList();
    }

    /// <summary>
    /// The expected standard output of a program built with the given options: expected.txt, or
    /// expected.&lt;option&gt;.txt when the program prints something else with that option on
    /// (Options/StringEnd with bounds checks).
    /// </summary>
    public static string ExpectedOutput(string program, BuildOptions options)
    {
        string directory = ProgramDirectory(program);
        foreach (string argument in options.CheckArguments())
        {
            string file = Path.Combine(directory, "expected." + argument.TrimStart('-') + ".txt");
            if (File.Exists(file)) return NormalizeNewlines(File.ReadAllText(file));
        }
        return NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "expected.txt")));
    }

    /// <summary>The options that change what a program prints: those with an expected.&lt;option&gt;.txt.</summary>
    public static BuildOptions OutputChangingOptions(string program)
    {
        string directory = ProgramDirectory(program);
        return BuildOptions.FromArguments(BuildOptions.Checks.CheckArguments()
            .Where(argument => File.Exists(Path.Combine(directory, "expected." + argument.TrimStart('-') + ".txt"))));
    }

    public static int ExpectedExitCode(string program)
    {
        string file = Path.Combine(ProgramDirectory(program), "exitcode.txt");
        return File.Exists(file) ? int.Parse(File.ReadAllText(file).Trim()) : 0;
    }

    /// <summary>
    /// The projects used only by the tests of the build-wide options: one folder each under
    /// Tests/Options. Class libraries (Shapes) are not programs and are not listed.
    /// </summary>
    public static string OptionsDirectory => Path.Combine(RepositoryRoot, "Tests", "Options");

    /// <summary>
    /// Resolves a program named as "Apps/Name" or "Options/Name" to its folder. Test names carry
    /// this form so that a failure shows which set the program belongs to.
    /// </summary>
    public static string ProgramDirectory(string program)
    {
        return Path.Combine(new[] { RepositoryRoot, "Tests" }.Concat(program.Split('/')).ToArray());
    }

    /// <summary>
    /// Transpiles a program with a combination of the build-wide options, once per output mode and
    /// combination. The output folder is the program name, "-multi" for multi-file output, and the
    /// name of the combination unless it is the default: artifacts/tests/Arrays-multi-bounds-checks.
    /// <paramref name="variant"/> names a further copy for a test that builds the C differently.
    /// <paramref name="target"/> is the platform to generate for (the machine of the test run when
    /// null); a copy for a target is named after it.
    /// <paramref name="threads"/> is how the threads of the program run (as the target decides when
    /// null); a copy for a way of running threads is named after it.
    /// </summary>
    public static CCompileResult Transpile(
        string program, COutputMode mode, BuildOptions options, string? variant = null, CS2X.Core.Targets.Target? target = null, ThreadSetup? threads = null)
    {
        string directory = ProgramDirectory(program);
        string folder = Path.GetFileName(directory)
            + (mode == COutputMode.MultipleFiles ? "-multi" : "")
            + (options.IsDefault ? "" : "-" + options.Name)
            + (threads == null ? "" : "-" + threads.Name)
            + (variant == null ? "" : "-" + variant)
            + (target == null ? "" : "-" + target.Name);
        return Transpiled.GetOrAdd(folder, _ => new Lazy<CCompileResult>(() =>
        {
            string output = Path.Combine(ArtifactsDirectory, folder);
            Directory.CreateDirectory(output);
            var emitterOptions = new CEmitterOptions { OutputMode = mode, Target = target };
            threads?.Apply(emitterOptions);
            return CCompiler.Compile(directory, output, options.Apply(emitterOptions));
        })).Value;
    }

    // ---- Threads ----------------------------------------------------------------------------------

    /// <summary>The test applications for threads: one folder each under Tests/Threads, built once per way of running threads.</summary>
    public static IEnumerable<string> ThreadAppNames() => ProgramNames("Threads");

    /// <summary>Programs whose threads can never end, and the report an emulated build makes of that: one folder each under Tests/ThreadReports.</summary>
    public static IEnumerable<string> ThreadReportNames() => ProgramNames("ThreadReports");

    /// <summary>Thread programs that show what a thread option of the build is for: one folder each under Tests/ThreadOptions.</summary>
    public static IEnumerable<string> ThreadOptionNames() => ProgramNames("ThreadOptions");

    private static IEnumerable<string> ProgramNames(string set)
    {
        foreach (string directory in Directory.GetDirectories(Path.Combine(RepositoryRoot, "Tests", set)).OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
        {
            if (Directory.GetFiles(directory, "*.csproj").Length == 1) yield return Path.GetFileName(directory);
        }
    }

    /// <summary>
    /// A file of a thread program that may differ by the way threads run: "expected.nested.txt"
    /// before "expected.txt". Null when the program has neither.
    /// </summary>
    public static string? ThreadFile(string program, string name, string extension, ThreadSetup threads)
    {
        string directory = ProgramDirectory(program);
        foreach (string file in new[] { $"{name}.{threads.ModelName}.{extension}", $"{name}.{extension}" })
        {
            string path = Path.Combine(directory, file);
            if (File.Exists(path)) return NormalizeNewlines(File.ReadAllText(path));
        }
        return null;
    }

    public static string NormalizeNewlines(string text) => text.Replace("\r\n", "\n").Replace('\r', '\n');

    /// <summary>
    /// Fails when the C compiler saw a local variable read before it was assigned. Locals of
    /// generated functions start uninitialized unless the build has --stack-nulling, so no program
    /// may depend on them being zero. Every build is made with the warnings that report this
    /// (-Wall of GCC and Clang, which includes -Wuninitialized, -Wmaybe-uninitialized and
    /// -Wsometimes-uninitialized; C4700 of MSVC) and with optimization, which the flow analysis
    /// of GCC needs.
    /// </summary>
    public static void AssertNoUninitializedRead(CBuildResult built)
    {
        foreach (string sign in new[] { "uninitialized", "C4700", "C4701", "C4703" })
        {
            Assert.False(built.Log.Contains(sign, StringComparison.OrdinalIgnoreCase), "The C compiler reports a variable that is read before it is assigned:\n" + built.Log);
        }
    }
}

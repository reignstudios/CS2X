using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using CS2X.Core.Platforms;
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

    /// <summary>
    /// Applications of Tests/Apps that are not for the C target. Apps/IntSums is about sums and
    /// differences of int that leave the range of an int, in every place a value is read from.
    /// In C that is undefined behaviour (SPEC.md, "Numbers on each target"), so the program has
    /// no expected output there; the other applications compute such a number by hand, on the
    /// unsigned type.
    /// </summary>
    private static readonly HashSet<string> NotForC = new(StringComparer.Ordinal) { "IntSums" };

    /// <summary>The applications of Tests/Apps that the C target runs.</summary>
    public static IEnumerable<string> AppNames() => AllAppNames().Where(app => !NotForC.Contains(app));

    /// <summary>Every application of Tests/Apps. A target that leaves some out has its own list.</summary>
    public static IEnumerable<string> AllAppNames()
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
    /// The programs of the tests of the vector types of System.Numerics and
    /// System.Runtime.Intrinsics (SimdTests for the C target, SoftwareVectorTests for the targets
    /// that compute them in their own language): one folder each under Tests/Simd.
    /// </summary>
    public static string SimdDirectory => Path.Combine(RepositoryRoot, "Tests", "Simd");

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
    /// <paramref name="platform"/> is the platform to generate for (the machine of the test run when
    /// null); a copy for a platform is named after it.
    /// <paramref name="threads"/> is how the threads of the program run (as the platform decides when
    /// null); a copy for a way of running threads is named after it.
    /// The variant <see cref="StressVariant"/>, and any variant with <paramref name="stress"/>, is
    /// built with PortableGC and the collector's stress mode, whatever collector the test run asks for.
    /// <paramref name="collections"/> is the layout of the generic collections ("cs2x --collections";
    /// as the platform decides when null); a copy for a layout is named after it.
    /// <paramref name="simd"/> false is "cs2x --no-simd"; that copy is named "no-simd".
    /// <paramref name="configure"/> gives the options of the emitter what a variant builds with
    /// that has no parameter of its own here (the SIMD level and the instruction sets of the vector
    /// types): the variant names the copy, so one name always goes with the same settings.
    /// <paramref name="prepare"/> changes what a variant is built from in a way no option of the
    /// emitter does (a macro for the C compiler that only a test defines). It is done once, when
    /// the copy is made and before any test has it: a copy is shared by the tests of every
    /// compiler, which run at the same time, so no test may change it afterwards.
    /// </summary>
    public static CCompileResult Transpile(
        string program, COutputMode mode, BuildOptions options, string? variant = null, CS2X.Core.Platforms.Platform? platform = null, ThreadSetup? threads = null,
        CCollectionLayout? collections = null, bool simd = true, Action<CEmitterOptions>? configure = null, bool stress = false, Action<CEmitResult>? prepare = null)
    {
        if (configure != null && variant == null) throw new ArgumentException("Settings of a variant need its name.", nameof(configure));
        if (prepare != null && variant == null) throw new ArgumentException("Changes to a variant need its name.", nameof(prepare));
        stress |= variant == StressVariant;
        // Emulated threads for this machine, which names no platform: where no platform is for that, the test is skipped.
        if (threads != null && !threads.IsNative && platform == null) ThreadSetup.SkipWhereNoPlatformIsForEmulation();
        string directory = ProgramDirectory(program);
        string folder = Path.GetFileName(directory)
            + (mode == COutputMode.MultipleFiles ? "-multi" : "")
            + (options.IsDefault ? "" : "-" + options.Name)
            + (collections == null ? "" : "-collections-" + collections.Value.ToString().ToLowerInvariant())
            + (threads == null ? "" : "-" + threads.Name)
            + (simd ? "" : "-no-simd")
            + (variant == null ? "" : "-" + variant)
            + (platform == null ? "" : "-" + PathName(platform))
            + (stress ? "" : CollectorSuffixFor(platform));
        return Transpiled.GetOrAdd(folder, _ => new Lazy<CCompileResult>(() =>
        {
            string output = Path.Combine(ArtifactsDirectory, folder);
            Directory.CreateDirectory(output);
            var emitterOptions = stress
                ? new CEmitterOptions { OutputMode = mode, Platform = platform, GarbageCollector = CEmitter.PortableCollector, CollectorStress = 1 }
                : WithCollector(new CEmitterOptions { OutputMode = mode, Platform = platform });
            threads?.Apply(emitterOptions);
            if (collections != null) emitterOptions.Collections = collections;
            emitterOptions.Simd = simd;
            configure?.Invoke(emitterOptions);
            CCompileResult compiled = CCompiler.Compile(directory, output, options.Apply(emitterOptions));
            if (compiled.Emit != null) prepare?.Invoke(compiled.Emit);
            return compiled;
        })).Value;
    }

    // ---- The garbage collector --------------------------------------------------------------------

    /// <summary>
    /// The environment variable that names the garbage collector the test programs are built
    /// with ("portable" or "boehm"). Without it they get the default of the emitter, PortableGC. Setting it
    /// to the other collector runs the programs of the suite with that one:
    ///
    ///     $env:CS2X_TEST_GC = "boehm"; dotnet test
    ///
    /// BoehmGC is for the platforms on one list (PlatformCatalog.AllowsBoehm): Windows, Linux
    /// and macOS. A run with it tests those: the tests that build and run programs for a
    /// hosted platform have no part in it (<see cref="HostedInThisRun"/>), and a test that
    /// only looks at the C of a platform off the list gets PortableGC, which is all there is
    /// for it (<see cref="WithCollector"/>).
    /// </summary>
    public const string CollectorVariable = "CS2X_TEST_GC";


    /// <summary>The collector the test run asks for, or null for the default of the emitter.</summary>
    public static string? Collector
    {
        get
        {
            string? name = Environment.GetEnvironmentVariable(CollectorVariable);
            return string.IsNullOrWhiteSpace(name) || string.Equals(name.Trim(), new CEmitterOptions().GarbageCollector, StringComparison.OrdinalIgnoreCase) ? null : name.Trim().ToLowerInvariant();
        }
    }


    /// <summary>
    /// The environment variable that, set to a number n, builds the test programs so that
    /// PortableGC collects at every n-th allocation and overwrites what it frees
    /// (CEmitterOptions.CollectorStress): a reference the collector is not shown fails the test.
    /// </summary>
    public const string CollectorStressVariable = "CS2X_TEST_GC_STRESS";

    /// <summary>The number the test run asks for, or 0.</summary>
    public static int CollectorStress => int.TryParse(Environment.GetEnvironmentVariable(CollectorStressVariable), out int count) && count > 0 ? count : 0;

    /// <summary>
    /// The variant of a program that ShadowStackTests builds in every test run, for the
    /// platforms that have a shadow stack: PortableGC, collecting at every allocation and
    /// overwriting what it frees.
    /// </summary>
    public const string StressVariant = "stress";

    /// <summary>The collector the test programs are built with.</summary>
    public static string CollectorName => Collector ?? new CEmitterOptions().GarbageCollector;

    /// <summary>True when the test programs are built with PortableGC.</summary>
    public static bool Portable => CollectorName == CEmitter.PortableCollector;

    /// <summary>The macro that names the collector the test programs are built with.</summary>
    public static string CollectorDefine => "CS2X_GC_" + CollectorName.ToUpperInvariant();

    /// <summary>The macros a program has for its collector when no other option is on: the collector, and what the test run asks of it.</summary>
    public static string[] CollectorDefines
    {
        get
        {
            var defines = new List<string> { CollectorDefine };

            if (Portable && CollectorStress > 0) defines.Add("CS2X_GC_STRESS=" + CollectorStress);
            return defines.ToArray();
        }
    }

    /// <summary>A native file of that collector: cs2x_gc_&lt;name&gt;&lt;part&gt;.c.</summary>
    public static string CollectorFile(string part = "") => "cs2x_gc_" + CollectorName + part + ".c";

    /// <summary>True when a program for this platform can be built with the collector this test run asks for.</summary>
    private static bool TestedInThisRun(CS2X.Core.Platforms.Platform platform) => Collector != CEmitter.BoehmCollector || PlatformCatalog.AllowsBoehm(platform);

    /// <summary>
    /// True when the programs of the hosted platforms are built and run in this test run:
    /// with PortableGC, the one collector they have. Their tests are not in a run with BoehmGC
    /// at all (TheoryWhen), so there is nothing of them in it to skip.
    /// </summary>
    public static bool HostedInThisRun => PlatformCatalog.All.OfType<HostedPlatform>().All(TestedInThisRun);

    /// <summary>The collector the test run asks for when a program for this platform can have it, or null for the default of the emitter.</summary>
    private static string? CollectorFor(CS2X.Core.Platforms.Platform? platform) => TestedInThisRun(platform ?? PlatformCatalog.Host()) ? Collector : null;

    /// <summary>What the folder of a build is named after when the test run asks for another collector or for its stress mode.</summary>
    private static string CollectorSuffixFor(CS2X.Core.Platforms.Platform? platform)
    {
        string? collector = CollectorFor(platform);
        return (collector == null ? "" : "-gc-" + collector) + (CollectorStress > 0 ? "-stress" + CollectorStress : "");
    }

    /// <summary>Gives the options the collector the test run asks for, where the platform of the options can have it.</summary>
    public static CEmitterOptions WithCollector(CEmitterOptions options)
    {
        string? collector = CollectorFor(options.Platform);
        if (collector != null) options.GarbageCollector = collector;

        if (CollectorStress > 0 && options.GarbageCollector == CEmitter.PortableCollector) options.CollectorStress = CollectorStress;
        return options;
    }

    // ---- GCC --------------------------------------------------------------------------------------

    /// <summary>
    /// True when the tests of GCC are part of this test run: everywhere but on Windows and on
    /// macOS, where GCC is not a compiler CS2X builds with (DOCS.md, "Compilers"). A run there
    /// has nothing of them: no test is listed, run or skipped (TheoryWhen, GccData). Where they
    /// are part of the run and the machine has no GCC, they are reported as skipped, like the
    /// tests of any compiler that is not installed.
    /// </summary>
    public static bool GccInThisRun => !OperatingSystem.IsWindows() && !OperatingSystem.IsMacOS();

    // ---- Visual C++ -------------------------------------------------------------------------------

    /// <summary>
    /// The environment variable that, set to 1, lets the tests that are about the compilers
    /// themselves use every Visual C++ of the machine: a test that sets up every installed one in
    /// turn, or one pinned by its vcvars. Without it such a test is paused: reported as skipped,
    /// with this variable in its reason. A test of a platform is not paused: it builds with the
    /// Visual C++ of the platform (<see cref="SkipMissingMsvc"/>). Clang is not affected.
    /// </summary>
    public const string OlderMsvcVariable = "CS2X_TEST_OLDER_MSVC";

    /// <summary>True when the test run asks for the tests of every Visual C++ (<see cref="OlderMsvcVariable"/>).</summary>
    public static bool OlderMsvcInThisRun
    {
        get
        {
            string value = (Environment.GetEnvironmentVariable(OlderMsvcVariable) ?? "").Trim();
            return value == "1" || string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);
        }
    }

    private static string OlderMsvcReason(string what)
    {
        return $"Paused: {what}, which is a test of the compilers and not of a platform. Set {OlderMsvcVariable}=1 to run this test.";
    }

    /// <summary>
    /// Skips the test when the machine does not have the Visual C++ a Windows platform is built
    /// with (MsvcSetup.ChoiceFor: Visual Studio 2017 for Windows XP and Vista, Visual Studio 2019
    /// for Windows 7 and 8), and says which one is missing. The platforms that take the newest
    /// Visual C++ (Windows 10 and 11), a compiler of another name, and a platform no Visual C++
    /// serves, pass. So the tests of every Windows platform run on a machine that has its
    /// Visual Studio, and a platform is never tested with the compiler of another one.
    /// </summary>
    public static void SkipMissingMsvc(string compiler, CS2X.Core.Platforms.Platform? platform)
    {
        if (platform is not NativePlatform native || !string.Equals(compiler, "msvc", StringComparison.OrdinalIgnoreCase)) return;
        if (MsvcSetup.ChoiceFor(native) is not { } choice) return;
        MsvcSetup? setup = CToolchainLocator.MsvcSetupFor(native);
        Assert.SkipWhen(setup == null || !choice.Is(setup, native), choice.Missing(native));
    }

    /// <summary>Skips a test that uses a Visual C++ other than the latest one whatever the machine has: <paramref name="what"/> says which.</summary>
    public static void SkipOlderMsvc(string what)
    {
        Assert.SkipWhen(!OlderMsvcInThisRun, OlderMsvcReason(what));
    }

    // ---- Threads ----------------------------------------------------------------------------------

    /// <summary>The test applications for threads: one folder each under Tests/Threads, built once per way of running threads.</summary>
    public static IEnumerable<string> ThreadAppNames() => ProgramNames("Threads");

    /// <summary>Programs whose threads can never end, and the report an emulated build makes of that: one folder each under Tests/ThreadReports.</summary>
    public static IEnumerable<string> ThreadReportNames() => ProgramNames("ThreadReports");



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
    /// A line of "cs2x platforms": the name in the first column, which is as wide as the longest
    /// platform name and two spaces (CS2X.CLI.Program.PlatformColumnWidth; TargetTests has the
    /// number), and what follows it. The tests of every target write their lines with this, so
    /// a longer name in the catalog changes one test and not one in every target.
    /// </summary>
    public static string PlatformLine(string name, string rest) => name.PadRight(CS2X.CLI.Program.PlatformColumnWidth) + rest;

    // ---- The command line -------------------------------------------------------------------------

    private static readonly object CommandLineGate = new();

    /// <summary>What a run of the cs2x command line returned and wrote.</summary>
    public sealed record CommandLineResult(int ExitCode, string Output, string Error);

    /// <summary>
    /// The profile a test names: a platform and its processor as <see cref="Platform.FullName"/>
    /// has them ("win-10 x64", "nacl-37 x86"), or the name alone of a platform without a
    /// processor ("wasm-2.0", "es6"). Null for no profile. The rows of the theories name
    /// profiles this way, in one word of data; the command line takes the two apart
    /// (<see cref="PlatformArguments"/>). A name with processors and without one is the profile
    /// for the processor of this machine, as on the command line.
    /// </summary>
    public static Platform? FindPlatform(string profile)
    {
        int space = profile.IndexOf(' ');
        if (space < 0) return PlatformCatalog.Find(profile);
        CpuArchitecture? architecture = PlatformCatalog.FindArchitecture(profile.Substring(space + 1));
        return architecture == null ? null : PlatformCatalog.Find(profile.Substring(0, space), architecture);
    }

    /// <summary>What a message says the words of "--arch" are, behind what it refuses (BuildSelection.ArchitectureWords).</summary>
    public const string ArchitectureWords =
        "The processors are: x64, x86, arm64, riscv64. A platform without a processor has none, and so has every platform of the target python. "
        + "The target hlsl has hlsl, or one version of it (hlsl-6.9, hlsl-6.8, hlsl-6.7, hlsl-6.6, hlsl-6.5, hlsl-6.4, hlsl-6.3, hlsl-6.2, hlsl-6.1, hlsl-6.0, hlsl-5.1, hlsl-5.0, hlsl-4.1, hlsl-4.0, hlsl-3.0, hlsl-2.a, hlsl-2.b, hlsl-2.0, hlsl-1.4, hlsl-1.3, hlsl-1.2, hlsl-1.1). The target glsl has glsl, or one version of it (glsl-4.60, glsl-4.50, glsl-4.40, glsl-4.30, glsl-4.20, glsl-4.10, glsl-4.00, glsl-3.30, glsl-1.50, glsl-1.40, glsl-1.30, glsl-1.20, glsl-1.10, glsl-es-3.20, glsl-es-3.10, glsl-es-3.00, glsl-es-1.00). The target metal has msl, or one version of it (msl-4.1, msl-4.0, msl-3.2, msl-3.1, msl-3.0, msl-2.4, msl-2.3, msl-2.2, msl-2.1, msl-2.0, msl-1.2, msl-1.1).";

    /// <summary>
    /// The profile of a platform a target without a processor (python, hlsl) builds for when the
    /// platform is named: the one for the processor of this machine where the platform has it, else its first.
    /// Nothing of such a program depends on the processor; what it says it is for is the name of the platform.
    /// </summary>
    public static Platform ProfileWithoutProcessor(string name)
    {
        IReadOnlyList<Platform> profiles = PlatformCatalog.Profiles(name);
        return profiles.FirstOrDefault(profile => PlatformCatalog.ArchitectureOf(profile) == PlatformCatalog.HostArchitecture) ?? profiles[0];
    }

    /// <summary>The names of the platforms that are an operating system on a processor, each once: "win-11", "linux-standard-6", "macos-26".</summary>
    public static IReadOnlyList<string> SystemNames => PlatformCatalog.All.OfType<NativePlatform>().Select(platform => platform.Name).Distinct().ToArray();

    /// <summary>
    /// What the command line takes for a target: the compiler that names it ("--compiler javac"
    /// for "java"), and nothing for the target c, which a command line without a compiler is for.
    /// </summary>
    public static string[] CompilerArguments(string? target) => target switch
    {
        null or "c" => Array.Empty<string>(),
        "js" => new[] { "--compiler", "js" },
        "java" => new[] { "--compiler", "javac" },
        "python" => new[] { "--compiler", "cpython" },
        "brightscript" => new[] { "--compiler", "brightscript" },
        "hlsl" => new[] { "--compiler", "fxc" },
        _ => throw new ArgumentException("No target '" + target + "'.", nameof(target))
    };

    /// <summary>What the command line takes for a profile named as <see cref="FindPlatform"/> names it: "--platform win-10 --arch x64", or "--platform wasm-2.0".</summary>
    public static string[] PlatformArguments(string profile)
    {
        int space = profile.IndexOf(' ');
        return space < 0
            ? new[] { "--platform", profile }
            : new[] { "--platform", profile.Substring(0, space), "--arch", profile.Substring(space + 1) };
    }

    /// <summary>A profile as part of the name of a folder: "win-10-x64".</summary>
    public static string PathName(Platform platform) => PathName(platform.FullName);

    /// <summary>A profile, named as <see cref="FindPlatform"/> names it, as part of the name of a folder: "win-10-x64".</summary>
    public static string PathName(string profile) => profile.Replace(' ', '-');

    /// <summary>
    /// Runs the cs2x command line in this process and returns its exit code and what it wrote to
    /// standard output and standard error. One run at a time: the console belongs to the whole
    /// process, and tests run side by side. Every test that runs the command line does it here,
    /// so that none reads what another one wrote.
    ///
    /// A value of "--platform" that names a profile with its processor ("win-10 x64", as
    /// <see cref="FindPlatform"/> takes it) is given to the command line as it takes it:
    /// "--platform win-10 --arch x64" (<see cref="PlatformArguments"/>).
    /// </summary>
    public static CommandLineResult CommandLine(params string[] arguments)
    {
        var given = new List<string>();
        for (int index = 0; index < arguments.Length; index++)
        {
            if (arguments[index] == "--platform" && index + 1 < arguments.Length && arguments[index + 1] != null && arguments[index + 1].Contains(' '))
            {
                given.AddRange(PlatformArguments(arguments[++index]));
            }
            else
            {
                given.Add(arguments[index]);
            }
        }
        arguments = given.ToArray();
        lock (CommandLineGate)
        {
            var output = new StringWriter();
            var error = new StringWriter();
            TextWriter standardOutput = Console.Out;
            TextWriter standardError = Console.Error;
            try
            {
                Console.SetOut(output);
                Console.SetError(error);
                int exitCode = CS2X.CLI.Program.Main(arguments);
                return new CommandLineResult(exitCode, NormalizeNewlines(output.ToString()), NormalizeNewlines(error.ToString()));
            }
            finally
            {
                Console.SetOut(standardOutput);
                Console.SetError(standardError);
            }
        }
    }

    // ---- The system a program runs on -------------------------------------------------------------

    /// <summary>The kind of processor of the machine of the test run, or null for one CS2X has no name for.</summary>
    public static CpuArchitecture? MachineProcessor => RuntimeInformation.OSArchitecture switch
    {
        Architecture.X86 => CpuArchitecture.X86,
        Architecture.X64 => CpuArchitecture.X64,
        Architecture.Arm64 => CpuArchitecture.Arm64,
        Architecture.RiscV64 => CpuArchitecture.RiscV64,
        _ => null
    };

    /// <summary>
    /// The highest level of x64 processors ("cs2x --simd-level": 1 to 4) the processor of the
    /// machine of the test run is, as .NET sees it; 0 on another kind of processor. A program
    /// with a vector type on the instruction set of a higher level is built and not run here:
    /// nothing checks the processor at its start, so it would crash, and its test reports as
    /// skipped once the build has succeeded (SimdTests, <see cref="MachineHas"/>).
    ///
    /// On a Mac .NET does not use AVX-512 and says the processor has none, also where it has:
    /// macOS gives a thread the registers of AVX-512 when it first uses them. There the system
    /// is asked (<see cref="MacHasAvx512"/>).
    /// </summary>
    public static int MachineSimdLevel
    {
        get
        {
            if (MachineProcessor != CpuArchitecture.X64 || RuntimeInformation.ProcessArchitecture != Architecture.X64) return 0;
            if (!System.Runtime.Intrinsics.X86.Sse42.IsSupported || !System.Runtime.Intrinsics.X86.Popcnt.IsSupported) return 1;
            bool v3 = System.Runtime.Intrinsics.X86.Avx2.IsSupported && System.Runtime.Intrinsics.X86.Fma.IsSupported
                && System.Runtime.Intrinsics.X86.Bmi1.IsSupported && System.Runtime.Intrinsics.X86.Bmi2.IsSupported && System.Runtime.Intrinsics.X86.Lzcnt.IsSupported;
            if (!v3) return 2;
            bool v4 = System.Runtime.Intrinsics.X86.Avx512F.IsSupported && System.Runtime.Intrinsics.X86.Avx512F.VL.IsSupported && System.Runtime.Intrinsics.X86.Avx512BW.IsSupported
                && System.Runtime.Intrinsics.X86.Avx512CD.IsSupported && System.Runtime.Intrinsics.X86.Avx512DQ.IsSupported;
            return v4 || MacHasAvx512.Value ? 4 : 3;
        }
    }

    /// <summary>What macOS says of the processor of a Mac ("sysctl hw.optional.avx512f" and the four next to it): true when it has what the level x86-64-v4 names.</summary>
    private static readonly Lazy<bool> MacHasAvx512 = new(() =>
    {
        if (!OperatingSystem.IsMacOS()) return false;
        try
        {
            string[] names = { "hw.optional.avx512f", "hw.optional.avx512vl", "hw.optional.avx512bw", "hw.optional.avx512cd", "hw.optional.avx512dq" };
            ProcessResult said = ProcessRunner.Run("/usr/sbin/sysctl", new[] { "-n" }.Concat(names).ToArray(), timeout: TimeSpan.FromSeconds(30));
            string[] lines = NormalizeNewlines(said.StandardOutput).Split('\n', StringSplitOptions.RemoveEmptyEntries);
            return said.ExitCode == 0 && lines.Length == names.Length && lines.All(line => line.Trim() == "1");
        }
        catch (Exception exception) when (exception is IOException or System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            return false;
        }
    });

    /// <summary>The environment variable that says how many bits the vector registers of a RISC-V machine have (<see cref="MachineVectorBits"/>).</summary>
    public const string RiscVVectorBitsVariable = "CS2X_TEST_RISCV_VLEN";

    /// <summary>
    /// How many bits the registers of the vector extension have on a RISC-V machine, as far as
    /// the test run knows it; 0 on a machine without the extension and on another kind of
    /// processor. Linux names the extension in /proc/cpuinfo ("isa: rv64imafdcv_..."), and the
    /// width only where its kernel lists the "zvl" names (zvl256b), which the kernels of today's
    /// machines do not: such a machine is taken to have the 128 bits every one with the
    /// extension has, unless CS2X_TEST_RISCV_VLEN says more ("256").
    /// </summary>
    public static int MachineVectorBits
    {
        get
        {
            if (MachineProcessor != CpuArchitecture.RiscV64) return 0;
            string isa = "";
            try
            {
                foreach (string line in File.ReadLines("/proc/cpuinfo"))
                {
                    if (!line.StartsWith("isa", StringComparison.Ordinal) || line.IndexOf(':') < 0) continue;
                    isa = line.Substring(line.IndexOf(':') + 1).Trim().ToLowerInvariant();
                    break;
                }
            }
            catch (IOException)
            {
            }
            string[] parts = isa.Split('_');
            if (!parts[0].StartsWith("rv64", StringComparison.Ordinal) || !parts[0].Substring(4).Contains('v')) return 0;
            int bits = 128;
            foreach (string part in parts.Skip(1))
            {
                if (part.StartsWith("zvl", StringComparison.Ordinal) && part.EndsWith('b') && int.TryParse(part.AsSpan(3, part.Length - 4), out int named)) bits = Math.Max(bits, named);
            }
            if (int.TryParse(Environment.GetEnvironmentVariable(RiscVVectorBitsVariable), out int told)) bits = Math.Max(bits, told);
            return bits;
        }
    }

    /// <summary>The line of /proc/cpuinfo of a Linux machine that starts with a name ("Features", "isa", "flags"), as its words in lower case; empty elsewhere.</summary>
    private static string[] ProcessorWords(string name, params char[] separators)
    {
        if (!OperatingSystem.IsLinux()) return Array.Empty<string>();
        try
        {
            foreach (string line in File.ReadLines("/proc/cpuinfo"))
            {
                if (!line.StartsWith(name, StringComparison.OrdinalIgnoreCase) || line.IndexOf(':') < 0) continue;
                return line.Substring(line.IndexOf(':') + 1).Trim().ToLowerInvariant().Split(separators, StringSplitOptions.RemoveEmptyEntries);
            }
        }
        catch (IOException)
        {
        }
        return Array.Empty<string>();
    }

    /// <summary>What macOS says of a list of names ("sysctl -n"): true when it answers 1 for each of them.</summary>
    private static bool MacSays(params string[] names)
    {
        if (!OperatingSystem.IsMacOS()) return false;
        try
        {
            ProcessResult said = ProcessRunner.Run("/usr/sbin/sysctl", new[] { "-n" }.Concat(names).ToArray(), timeout: TimeSpan.FromSeconds(30));
            string[] lines = NormalizeNewlines(said.StandardOutput).Split('\n', StringSplitOptions.RemoveEmptyEntries);
            return said.ExitCode == 0 && lines.Length == names.Length && lines.All(line => line.Trim() == "1");
        }
        catch (Exception exception) when (exception is IOException or System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            return false;
        }
    }

    /// <summary>PF_ARM_SVE_INSTRUCTIONS_AVAILABLE and PF_ARM_SVE2_INSTRUCTIONS_AVAILABLE of the Windows SDK.</summary>
    private const uint ArmSveInstructionsAvailable = 46;
    private const uint ArmSve2InstructionsAvailable = 47;
    private const uint ArmSveSha3InstructionsAvailable = 55;
    private const uint ArmSveSm4InstructionsAvailable = 56;
    private const uint ArmJscvtInstructionsAvailable = 44;
    private const uint ArmSveAesInstructionsAvailable = 49;
    private const uint ArmSvePmull128InstructionsAvailable = 50;
    private const uint ArmSveBitpermInstructionsAvailable = 51;
    private const uint ArmSveBf16InstructionsAvailable = 52;
    private const uint ArmSveI8mmInstructionsAvailable = 57;
    private const uint ArmSha3InstructionsAvailable = 64;
    private const uint ArmSha512InstructionsAvailable = 65;
    private const uint ArmI8mmInstructionsAvailable = 66;
    private const uint ArmFp16InstructionsAvailable = 67;
    private const uint ArmBf16InstructionsAvailable = 68;

    [DllImport("kernel32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool IsProcessorFeaturePresent(uint feature);

    /// <summary>
    /// True when the ARM64 processor of the machine is one of ARMv9, as far as the test run can
    /// tell: what a program built for the level armv9-a needs, which is what ARMv8.5-A requires
    /// of a processor (the program is built without SVE). Linux names the parts in
    /// /proc/cpuinfo; the rounding instructions and the flag instructions of ARMv8.5 stand for
    /// the rest. macOS answers for the same two. Windows has no question for them: a processor
    /// it has SVE2 on is one of ARMv9, and any other is taken not to be.
    /// </summary>
    public static readonly Lazy<bool> MachineIsArmV9 = new(() =>
    {
        if (MachineProcessor != CpuArchitecture.Arm64) return false;
        if (OperatingSystem.IsWindows()) return IsProcessorFeaturePresent(ArmSve2InstructionsAvailable);
        if (OperatingSystem.IsMacOS()) return MacSays("hw.optional.arm.FEAT_FRINTTS", "hw.optional.arm.FEAT_FlagM2");
        string[] features = ProcessorWords("Features", ' ');
        return features.Contains("frint") && features.Contains("flagm2");
    });

    /// <summary>What Linux (/proc/cpuinfo, "Features") and macOS (sysctl hw.optional.arm) call each extension of ARM64 a test build names.</summary>
    private static readonly Dictionary<string, (string[] Linux, string[] Mac)> ArmExtensionNames = new(StringComparer.Ordinal)
    {
        ["aes"] = (new[] { "aes", "pmull" }, new[] { "hw.optional.arm.FEAT_AES", "hw.optional.arm.FEAT_PMULL" }),
        ["crc32"] = (new[] { "crc32" }, new[] { "hw.optional.armv8_crc32" }),
        ["dp"] = (new[] { "asimddp" }, new[] { "hw.optional.arm.FEAT_DotProd" }),
        ["sha"] = (new[] { "sha1", "sha2" }, new[] { "hw.optional.arm.FEAT_SHA1", "hw.optional.arm.FEAT_SHA256" }),
        ["rdm"] = (new[] { "asimdrdm" }, new[] { "hw.optional.arm.FEAT_RDM" }),
        ["sha3"] = (new[] { "sha3", "sha512" }, new[] { "hw.optional.arm.FEAT_SHA3", "hw.optional.arm.FEAT_SHA512" }),
        ["sve"] = (new[] { "sve" }, Array.Empty<string>()),
        ["sve2"] = (new[] { "sve2" }, Array.Empty<string>()),
        ["svesha3"] = (new[] { "svesha3" }, Array.Empty<string>()),
        ["svesm4"] = (new[] { "svesm4" }, Array.Empty<string>()),
        ["i8mm"] = (new[] { "i8mm" }, new[] { "hw.optional.arm.FEAT_I8MM" }),
        ["bf16"] = (new[] { "bf16" }, new[] { "hw.optional.arm.FEAT_BF16" }),
        ["fcma"] = (new[] { "fcma" }, new[] { "hw.optional.arm.FEAT_FCMA" }),
        ["jscvt"] = (new[] { "jscvt" }, new[] { "hw.optional.arm.FEAT_JSCVT" }),
        ["frintts"] = (new[] { "frint" }, new[] { "hw.optional.arm.FEAT_FRINTTS" }),
        ["fp16"] = (new[] { "fphp", "asimdhp" }, new[] { "hw.optional.arm.FEAT_FP16" }),
        ["fp16fml"] = (new[] { "asimdfhm" }, new[] { "hw.optional.arm.FEAT_FHM" }),
        ["sm4"] = (new[] { "sm3", "sm4" }, Array.Empty<string>()),
        ["lut"] = (new[] { "lut" }, new[] { "hw.optional.arm.FEAT_LUT" }),
        ["faminmax"] = (new[] { "faminmax" }, new[] { "hw.optional.arm.FEAT_FAMINMAX" }),
        ["sveaes"] = (new[] { "sveaes" }, Array.Empty<string>()),
        ["svepmull128"] = (new[] { "svepmull" }, Array.Empty<string>()),
        ["svebitperm"] = (new[] { "svebitperm" }, Array.Empty<string>()),
        ["sme2"] = (new[] { "sme2" }, new[] { "hw.optional.arm.FEAT_SME2" }),
        ["smef64f64"] = (new[] { "smef64f64" }, new[] { "hw.optional.arm.FEAT_SME_F64F64" })
    };

    /// <summary>
    /// True when the processor of the machine has an extension ("cs2x --simd-extension"), as
    /// far as the test run can tell; false for one it has no question for, so that a program
    /// built with it is built and not run.
    ///   x64      the processor is asked (CPUID), for every extension.
    ///   ARM64    Linux names them in /proc/cpuinfo and macOS in sysctl; on Windows .NET says
    ///            it for the ones it has classes for, and the system (IsProcessorFeaturePresent)
    ///            for the ones it has a number for. It has none for the complex numbers, the
    ///            rounding of ARMv8.5 and the widening products of half precision: a processor
    ///            of ARMv9 has the first two (ARMv8.5-A requires them), and one from ARMv8.4
    ///            on has the third when it has half precision arithmetic.
    ///   RISC-V   Linux names them in /proc/cpuinfo ("isa"), and the registers of 256 bits
    ///            are <see cref="MachineVectorBits"/>.
    /// </summary>
    public static bool MachineHasExtension(string name)
    {
        switch (MachineProcessor)
        {
            case CpuArchitecture.X64:
                if (RuntimeInformation.ProcessArchitecture != Architecture.X64 || !System.Runtime.Intrinsics.X86.X86Base.IsSupported) return false;
                (int _, int _, int ecx1, int _) = System.Runtime.Intrinsics.X86.X86Base.CpuId(1, 0);
                (int _, int ebx7, int ecx7, int edx7) = System.Runtime.Intrinsics.X86.X86Base.CpuId(7, 0);
                (int eax71, int _, int _, int edx71) = System.Runtime.Intrinsics.X86.X86Base.CpuId(7, 1);
                static bool Bit(int register, int bit) => ((register >> bit) & 1) != 0;
                return name switch
                {
                    "pclmulqdq" => Bit(ecx1, 1),
                    "aes" => Bit(ecx1, 25),
                    "sha" => Bit(ebx7, 29),
                    "avx512ifma" => Bit(ebx7, 21),
                    "avx512vbmi" => Bit(ecx7, 1),
                    "avx512vbmi2" => Bit(ecx7, 6),
                    "gfni" => Bit(ecx7, 8),
                    "vaes" => Bit(ecx7, 9),
                    "vpclmulqdq" => Bit(ecx7, 10),
                    "avx512vnni" => Bit(ecx7, 11),
                    "avx512bitalg" => Bit(ecx7, 12),
                    "avx512vpopcntdq" => Bit(ecx7, 14),
                    "avx512vp2intersect" => Bit(edx7, 8),
                    "serialize" => Bit(edx7, 14),
                    "sha512" => Bit(eax71, 0),
                    "sm3" => Bit(eax71, 1),
                    "sm4" => Bit(eax71, 2),
                    "avxvnni" => Bit(eax71, 4),
                    "avx512bf16" => Bit(eax71, 5),
                    "avxifma" => Bit(eax71, 23),
                    "avxvnniint8" => Bit(edx71, 4),
                    "avxneconvert" => Bit(edx71, 5),
                    "avxvnniint16" => Bit(edx71, 10),
                    _ => false
                };
            case CpuArchitecture.Arm64:
                if (OperatingSystem.IsWindows())
                {
                    return name switch
                    {
                        "aes" => System.Runtime.Intrinsics.Arm.Aes.IsSupported,
                        "crc32" => System.Runtime.Intrinsics.Arm.Crc32.IsSupported,
                        "dp" => System.Runtime.Intrinsics.Arm.Dp.IsSupported,
                        "sha" => System.Runtime.Intrinsics.Arm.Sha1.IsSupported && System.Runtime.Intrinsics.Arm.Sha256.IsSupported,
                        "rdm" => System.Runtime.Intrinsics.Arm.Rdm.IsSupported,
                        "sve" => IsProcessorFeaturePresent(ArmSveInstructionsAvailable),
                        "sve2" => IsProcessorFeaturePresent(ArmSve2InstructionsAvailable),
                        "svesha3" => IsProcessorFeaturePresent(ArmSveSha3InstructionsAvailable),
                        "svesm4" => IsProcessorFeaturePresent(ArmSveSm4InstructionsAvailable),
                        // Windows has no number for SM4 on NEON registers; a processor with SM4 on SVE registers has it.
                        "sm4" => IsProcessorFeaturePresent(ArmSveSm4InstructionsAvailable),
                        "sveaes" => IsProcessorFeaturePresent(ArmSveAesInstructionsAvailable),
                        "svepmull128" => IsProcessorFeaturePresent(ArmSvePmull128InstructionsAvailable),
                        "svebitperm" => IsProcessorFeaturePresent(ArmSveBitpermInstructionsAvailable),
                        "sha3" => IsProcessorFeaturePresent(ArmSha3InstructionsAvailable) && IsProcessorFeaturePresent(ArmSha512InstructionsAvailable),
                        "i8mm" => IsProcessorFeaturePresent(ArmI8mmInstructionsAvailable),
                        "bf16" => IsProcessorFeaturePresent(ArmBf16InstructionsAvailable),
                        "fp16" => IsProcessorFeaturePresent(ArmFp16InstructionsAvailable),
                        "fp16fml" => IsProcessorFeaturePresent(ArmFp16InstructionsAvailable) && MachineIsArmV9.Value,
                        "jscvt" => IsProcessorFeaturePresent(ArmJscvtInstructionsAvailable),
                        "fcma" or "frintts" => MachineIsArmV9.Value,
                        _ => false
                    };
                }
                if (!ArmExtensionNames.TryGetValue(name, out (string[] Linux, string[] Mac) names)) return false;
                if (OperatingSystem.IsMacOS()) return names.Mac.Length > 0 && MacSays(names.Mac);
                string[] features = ProcessorWords("Features", ' ');
                return names.Linux.All(features.Contains);
            case CpuArchitecture.RiscV64:
                if (name == "zvl256b") return MachineVectorBits >= 256;
                return ProcessorWords("isa", '_').Contains(name);
            default:
                return false;
        }
    }

    /// <summary>
    /// True when the processor of the machine of the test run has the instructions of a level
    /// and of extensions ("cs2x --simd-level", "cs2x --simd-extension"), so that a program
    /// built for them can be run here: the levels of x64 up to <see cref="MachineSimdLevel"/>,
    /// armv8-a on every ARM64 processor and armv9-a on one of ARMv9
    /// (<see cref="MachineIsArmV9"/>), rv64gcv on a RISC-V processor with the vector extension
    /// (<see cref="MachineVectorBits"/>), and each extension (<see cref="MachineHasExtension"/>).
    /// A program for more than the machine has is built and not run (SimdTests).
    /// </summary>
    public static bool MachineHas(CSimdLevel level, IEnumerable<string> extensions)
    {
        bool has = level switch
        {
            CSimdLevel.None => true,
            CSimdLevel.ArmV8A => MachineProcessor == CpuArchitecture.Arm64,
            CSimdLevel.ArmV9A => MachineIsArmV9.Value,
            CSimdLevel.Rv64Gcv => MachineVectorBits >= 128,
            _ => (int)level <= MachineSimdLevel
        };
        return has && extensions.All(MachineHasExtension);
    }

    /// <summary>
    /// True when a program built for the platform runs on the machine of the test run (null: the
    /// machine itself). A CS2X program runs only on the kind of processor it was built for
    /// (AGENTS.md, "Targets and Platforms"), so the platforms of another processor are built and
    /// not run: a test that would run such a program verifies with
    /// <see cref="AssertRefusesToRun"/> that it refuses. Nothing overrides this.
    /// </summary>
    public static bool RunsHere(NativePlatform? platform)
    {
        return platform == null || (platform.Architecture == MachineProcessor && !IsNewerThanThisSystem(platform));
    }

    /// <summary>
    /// True for a platform of the system of this machine with a newer version than the machine
    /// has: linux-standard-7 on a machine with kernel 6, macos-27 on a Mac with macOS 26. Its
    /// programs are built here and say on this machine that the system is older
    /// (<see cref="AssertRefusesToRun"/>). The version of a Linux platform is the major version
    /// of the kernel, and that of a macOS platform the macOS.
    /// </summary>
    public static bool IsNewerThanThisSystem(NativePlatform platform)
    {
        bool same = platform.OperatingSystem switch
        {
            OperatingSystemFamily.Linux => OperatingSystem.IsLinux(),
            OperatingSystemFamily.MacOS => OperatingSystem.IsMacOS(),
            _ => false
        };
        return same && platform.OperatingSystemVersion.Major > Environment.OSVersion.Version.Major;
    }

    /// <summary>
    /// The compiler of a hosted platform on this machine. The test is reported as skipped, with
    /// what was looked for, when its SDK is not there. What the compiler builds on first use
    /// (the C library of an Emscripten) goes below artifacts/cache of the repository unless
    /// CS2X_CACHE names another place, so a test run writes nothing outside the repository.
    /// </summary>
    public static CToolchain HostedToolchain(HostedPlatform platform)
    {
        lock (HostedGate)
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("CS2X_CACHE")))
            {
                Environment.SetEnvironmentVariable("CS2X_CACHE", Path.Combine(RepositoryRoot, "artifacts", "cache"));
            }
        }
        CToolchain? toolchain = CToolchainLocator.FindHosted(platform);
        Assert.SkipWhen(toolchain == null, $"The compiler for platform '{platform.FullName}' ({CToolchainLocator.HostedName(platform)}) was not found on this machine. {CToolchainLocator.HostedNote(platform)}");
        return toolchain!;
    }

    private static readonly object HostedGate = new();

    /// <summary>
    /// What a CS2X program built for <paramref name="built"/> writes to standard error when it is
    /// started on a machine with the processor <paramref name="machine"/>, before it ends with
    /// exit code <see cref="CPlatformSettings.WrongSystemExitCode"/> (cs2x_require_own_processor
    /// in cs2x_runtime.c).
    /// </summary>
    public static string WrongProcessorMessage(CpuArchitecture built, CpuArchitecture machine)
    {
        static string Name(CpuArchitecture architecture) => architecture switch
        {
            CpuArchitecture.X86 => "x86",
            CpuArchitecture.X64 => "x64",
            CpuArchitecture.Arm64 => "ARM64",
            CpuArchitecture.RiscV64 => "64-bit RISC-V",
            _ => throw new ArgumentException($"No program checks for {architecture}.")
        };
        string article = machine == CpuArchitecture.RiscV64 ? "a" : "an";
        return $"CS2X: this program was built for {Name(built)} processors and this machine has {article} {Name(machine)} processor. " +
            "A CS2X program runs only on the kind of processor it was built for. " +
            $"Build it for this machine (cs2x --arch), or run it on a machine with {Name(built)} processors.\n";
    }

    /// <summary>
    /// What translates an x64 program on a Mac with Apple silicon (Rosetta), where macOS has it: it is installed
    /// on request and not part of every macOS (Apple, "If you need to install Rosetta on your Mac").
    /// </summary>
    public const string MacTranslation = "/Library/Apple/usr/libexec/oah/libRosettaRuntime";

    /// <summary>
    /// The program, started on this machine, says that this machine has another processor than
    /// the one it was built for, and ends; it prints nothing else. Nothing is verified where the
    /// system cannot start the program at all (an ARM64 program on x64, a 64-bit one on x86, an
    /// x64 program on a Mac with Apple silicon whose macOS does not have its translation):
    /// the refusal is then the system's.
    /// </summary>
    public static void AssertRefusesToRun(CBuildResult built, NativePlatform platform)
    {
        CpuArchitecture machine = Assert.NotNull(MachineProcessor);
        if (machine == platform.Architecture)
        {
            // The processor of this machine, and a system newer than it: the program says that the system is older.
            Assert.True(IsNewerThanThisSystem(platform), platform.FullName);
            ProcessResult started = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
            Assert.False(started.TimedOut, "The program did not finish in time.\n" + started.Output);
            Assert.Equal("", started.StandardOutput);
            string what = platform.OperatingSystem == OperatingSystemFamily.Linux ? "Linux with kernel" : "macOS";
            Assert.StartsWith($"CS2X: this program was built for {what} {platform.OperatingSystemVersion.Major} or later and this system has ", started.StandardError);
            Assert.EndsWith(
                platform.OperatingSystem == OperatingSystemFamily.Linux
                    ? ". A CS2X program runs on the kernel version it was built for and on later ones. Build it for this kernel (cs2x --platform), or run it on a newer one.\n"
                    : ". A CS2X program runs on the macOS version it was built for and on later ones. Build it for this macOS (cs2x --platform), or run it on a newer one.\n",
                NormalizeNewlines(started.StandardError));
            Assert.Equal(CPlatformSettings.WrongSystemExitCode, started.ExitCode);
            return;
        }
        bool starts = platform.Architecture == CpuArchitecture.X86 || machine == CpuArchitecture.Arm64;
        if (OperatingSystem.IsMacOS() && !File.Exists(MacTranslation)) starts = false;
        if (!starts) return;

        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
        Assert.Equal("", run.StandardOutput);
        Assert.Equal(WrongProcessorMessage(platform.Architecture, machine), NormalizeNewlines(run.StandardError));
        Assert.Equal(CPlatformSettings.WrongSystemExitCode, run.ExitCode);
    }
    /// <summary>
    /// Fails when the C compiler saw a local variable read before it was assigned. Locals of
    /// generated functions start uninitialized unless the build has --stack-nulling, so no program
    /// may depend on them being zero. Every build is made with the warnings that report this
    /// (-Wall, which for Clang includes -Wuninitialized and -Wsometimes-uninitialized, and for a
    /// GCC -Wmaybe-uninitialized as well; C4700 of MSVC) and with optimization, which the flow
    /// analysis of GCC needs. On Windows the tests build with Clang and MSVC: GCC is not a
    /// compiler for Windows, so what only its -Wmaybe-uninitialized reports is seen in a test
    /// run on Linux, where the tests build with GCC too.
    /// </summary>
    public static void AssertNoUninitializedRead(CBuildResult built)
    {
        foreach (string sign in new[] { "uninitialized", "C4700", "C4701", "C4703" })
        {
            Assert.False(built.Log.Contains(sign, StringComparison.OrdinalIgnoreCase), "The C compiler reports a variable that is read before it is assigned:\n" + built.Log);
        }
    }
}

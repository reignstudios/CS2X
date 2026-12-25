using System.Collections.Concurrent;
using System.Text;
using CS2X.Core.Platforms;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// On a Mac, the test programs built for the Mac with the other processor: macos-11 arm64 on a
/// Mac with an Intel processor, macos-11 x64 on one with Apple silicon. The one Clang of Apple's
/// build tools builds for both (DOCS.md, "Compilers"), so every Mac tests the build for the
/// other. The classes are <see cref="MacAppTests"/>, <see cref="MacOptionAppTests"/>,
/// <see cref="MacThreadAppTests"/> and <see cref="MacSimdTests"/>, which build what the Clang
/// classes of the same names build for the machine itself.
///
/// What a test here shows: the generated C, the runtime and the collector of the test run
/// compile and link for the other processor. The program is built and not run: a CS2X program
/// runs only on the kind of processor it was built for (TestEnvironment.RunsHere). A Mac with
/// an Intel processor cannot start an ARM64 program at all. A Mac with Apple silicon starts an
/// x64 program where macOS has its translation (Rosetta), and the test then verifies that the
/// program says so and ends (TestEnvironment.AssertRefusesToRun).
///
/// What the programs print is verified on a Mac with that processor. Where such a Mac has
/// Apple's build tools and .NET, that is its own test run (the Clang classes). Where it has
/// neither, the programs of this run are taken to it: with the environment variable
/// CS2X_TEST_MAC_PACKAGE set to a folder, every program built here is copied into that folder
/// with what it must print and the exit code it must end with, next to a script, run.sh:
///
///     CS2X_TEST_MAC_PACKAGE=/tmp/for-the-other-mac Tests/CS2X.Tests/bin/Debug/net10.0/CS2X.Tests -class "CS2X.Tests.Mac*"
///
/// The folder is then copied to the other Mac, where "sh run.sh" runs every program and
/// compares; it needs nothing but macOS, and ends with 0 when every program did what is
/// expected. The folder is emptied first. A program with real threads is run several times
/// there, as in a test run (ThreadSetup.NativeRuns). With CS2X_TEST_GC=boehm the programs
/// have BoehmGC, as in every test run.
///
/// A program for instructions that not every Mac of the other processor has (AVX2 and AVX-512;
/// TestEnvironment.MachineHas cannot ask another machine) is built and not put into the folder.
/// </summary>
internal static class MacOtherProcessor
{
    /// <summary>The environment variable that names the folder the built programs are copied into, for the other Mac.</summary>
    public const string PackageVariable = "CS2X_TEST_MAC_PACKAGE";

    /// <summary>The platform of the Mac with the other processor than this one's, or null where this is not a Mac.</summary>
    public static NativePlatform? Platform => !OperatingSystem.IsMacOS() ? null
        : TestEnvironment.FindPlatform(TestEnvironment.MachineProcessor == CpuArchitecture.Arm64 ? "macos-11 x64" : "macos-11 arm64") as NativePlatform;

    public static string? PackageDirectory
    {
        get
        {
            string? directory = Environment.GetEnvironmentVariable(PackageVariable);
            return string.IsNullOrWhiteSpace(directory) ? null : Path.GetFullPath(directory.Trim());
        }
    }

    /// <summary>The platform and its compiler; the test is reported as skipped where this is not a Mac or the Mac has no build tools.</summary>
    public static NativePlatform Start(out CToolchain toolchain)
    {
        Assert.SkipUnless(OperatingSystem.IsMacOS(), "Needs a Mac.");
        NativePlatform platform = Assert.IsType<NativePlatform>(Platform);
        CToolchain? found = CToolchainLocator.Find("clang", platform);
        Assert.SkipWhen(found == null, "C compiler 'clang' was not found on this machine.");
        Assert.SkipWhen(found!.CannotBuildFor(platform) != null, found.CannotBuildFor(platform) ?? "");
        toolchain = found;
        return platform;
    }

    /// <summary>
    /// What every test here does with a program it built: the build succeeded, the program is
    /// not for this machine and says so where the system starts it, and it goes into the
    /// folder for the other Mac when the test run has one and <paramref name="everyMacRunsIt"/>.
    /// </summary>
    public static void Built(
        CBuildResult built, NativePlatform platform, string expected, int exitCode = 0, string? expectedError = null, int runs = 1, bool everyMacRunsIt = true)
    {
        Assert.True(built.Success, $"Building for {platform} failed:\n{built.Log}");
        TestEnvironment.AssertNoUninitializedRead(built);
        Assert.False(TestEnvironment.RunsHere(platform));
        TestEnvironment.AssertRefusesToRun(built, platform);
        if (everyMacRunsIt && PackageDirectory is string directory) Add(directory, built.ExecutablePath!, expected, exitCode, expectedError, runs);
    }

    private static readonly object Gate = new();
    private static readonly HashSet<string> Added = new(StringComparer.Ordinal);

    private static void Add(string directory, string executable, string expected, int exitCode, string? expectedError, int runs)
    {
        // Each build has a folder of its own below the artifacts of the tests, named after everything it was built with.
        string id = Path.GetFileName(Path.GetDirectoryName(executable)!);
        lock (Gate)
        {
            if (Added.Count == 0)
            {
                foreach (string part in new[] { "bin", "expected", "actual" })
                {
                    if (Directory.Exists(Path.Combine(directory, part))) Directory.Delete(Path.Combine(directory, part), recursive: true);
                }
                Directory.CreateDirectory(Path.Combine(directory, "bin"));
                Directory.CreateDirectory(Path.Combine(directory, "expected"));
                File.WriteAllText(Path.Combine(directory, "programs.txt"), "");
                File.WriteAllText(Path.Combine(directory, "run.sh"), RunScript);
            }
            if (!Added.Add(id)) return;

            File.Copy(executable, Path.Combine(directory, "bin", id), overwrite: true);
            File.WriteAllText(Path.Combine(directory, "expected", id + ".out"), expected, new UTF8Encoding(false));
            if (expectedError != null) File.WriteAllText(Path.Combine(directory, "expected", id + ".err"), expectedError, new UTF8Encoding(false));
            File.AppendAllText(Path.Combine(directory, "programs.txt"), $"{id} {exitCode} {runs}\n");
        }
    }

    /// <summary>
    /// The script of the folder: plain sh and what every macOS has. A program that does not end
    /// within two minutes is ended, which is then a wrong exit code.
    /// </summary>
    private const string RunScript =
        "#!/bin/sh\n" +
        "# Runs the programs of this folder on the Mac they were built for, and compares what each prints\n" +
        "# and the exit code it ends with to what is expected (CS2X, Tests/CS2X.Tests/MacOtherProcessorTests.cs).\n" +
        "# Needs nothing but macOS. Ends with 0 when every program did what is expected.\n" +
        "cd \"$(dirname \"$0\")\" || exit 2\n" +
        "rm -rf actual\n" +
        "mkdir actual\n" +
        "passed=0\n" +
        "failed=0\n" +
        "while read -r id code runs\n" +
        "do\n" +
        "    result=ok\n" +
        "    run=0\n" +
        "    while [ \"$run\" -lt \"$runs\" ] && [ \"$result\" = ok ]\n" +
        "    do\n" +
        "        run=$((run + 1))\n" +
        "        ./bin/\"$id\" > actual/\"$id\".out 2> actual/\"$id\".err < /dev/null &\n" +
        "        program=$!\n" +
        "        ( sleep 120; kill -9 \"$program\" ) > /dev/null 2>&1 &\n" +
        "        watch=$!\n" +
        "        wait \"$program\"\n" +
        "        ended=$?\n" +
        "        pkill -P \"$watch\" > /dev/null 2>&1\n" +
        "        kill \"$watch\" > /dev/null 2>&1\n" +
        "        wait \"$watch\" 2> /dev/null\n" +
        "        if [ \"$ended\" -ne \"$code\" ]; then result=\"exit code $ended, expected $code (actual/$id.err)\"\n" +
        "        elif ! cmp -s actual/\"$id\".out expected/\"$id\".out; then result=\"printed something else (actual/$id.out, expected/$id.out)\"\n" +
        "        elif [ -f expected/\"$id\".err ] && ! cmp -s actual/\"$id\".err expected/\"$id\".err; then result=\"another standard error (actual/$id.err, expected/$id.err)\"\n" +
        "        fi\n" +
        "    done\n" +
        "    if [ \"$result\" = ok ]; then passed=$((passed + 1)); else failed=$((failed + 1)); echo \"FAILED $id: $result\"; fi\n" +
        "done < programs.txt\n" +
        "echo \"$passed passed, $failed failed\"\n" +
        "[ \"$failed\" -eq 0 ]\n";
}

/// <summary>
/// On a Mac: the compiler that is found, and the test applications built for the Mac with the
/// other processor (<see cref="MacOtherProcessor"/>), with what each requires, as one file and
/// as several. What ClangAppTests and ClangMultiFileAppTests build for the machine itself.
/// </summary>
public sealed class MacAppTests
{
    [Fact]
    public void On_a_Mac_the_one_compiler_is_the_Clang_of_Apples_build_tools()
    {
        Assert.SkipUnless(OperatingSystem.IsMacOS(), "Needs a Mac.");
        Assert.SkipUnless(string.IsNullOrEmpty(Environment.GetEnvironmentVariable("CS2X_CLANG")), "CS2X_CLANG names another Clang, which is the user's own choice.");

        IReadOnlyList<CToolchain> all = CToolchainLocator.FindAll().Where(toolchain => toolchain.Hosted == null).ToList();
        CToolchain? clang = CToolchainLocator.Find("clang");
        Assert.SkipWhen(clang == null, "Apple's build tools are not installed on this Mac: " + string.Join(" ", CToolchainLocator.SearchNotes));

        // No GCC, whatever is on PATH ("gcc" there is the same Clang), and nothing is said about one that is missing.
        Assert.Equal(new[] { "clang" }, all.Select(toolchain => toolchain.Name));
        Assert.Null(CToolchainLocator.Find("gcc"));
        Assert.DoesNotContain(CToolchainLocator.SearchNotes, note => note.StartsWith("gcc", StringComparison.Ordinal));

        Assert.StartsWith("Apple clang version ", clang!.Version);
        Assert.Equal(OperatingSystemFamily.MacOS, clang.OperatingSystem);
        Assert.Equal(TestEnvironment.MachineProcessor, clang.Architecture);
        Assert.Contains("-apple-", clang.Triple);
        Assert.Equal("", clang.Setup);

        // It is found through the tools the Mac has selected (xcode-select, xcrun), not on PATH, and runs with their macOS SDK.
        Assert.False(clang.CompilerPath.StartsWith("/usr/bin/", StringComparison.Ordinal), clang.CompilerPath);
        Assert.True(clang.Environment != null && Directory.Exists(clang.Environment["SDKROOT"]), "The compiler is told where the macOS SDK is.");

        // Both processors of a Mac, whatever oldest macOS the SDK of the tools names for itself: a newer Xcode names a
        // newer one than the platforms have, and they are built all the same (CToolchain.OlderPlatformNote).
        Assert.Null(clang.CannotBuildFor(TestEnvironment.FindPlatform("macos-11 x64")!));
        Assert.Null(clang.CannotBuildFor(TestEnvironment.FindPlatform("macos-11 arm64")!));
        Assert.Null(clang.CannotBuildFor(PlatformCatalog.Host()));
        Assert.NotNull(clang.CannotBuildFor(TestEnvironment.FindPlatform("linux-standard-6 x64")!));
        Assert.Equal(clang.MinimumOperatingSystemVersion != null && clang.MinimumOperatingSystemVersion > new Version(11, 0),
            clang.OlderPlatformNote(TestEnvironment.FindPlatform("macos-11 arm64")!) != null);
    }

    public static IEnumerable<TheoryDataRow<string, bool>> Builds()
    {
        foreach (string app in TestEnvironment.AppNames())
        {
            yield return new TheoryDataRow<string, bool>(app, false);
            yield return new TheoryDataRow<string, bool>(app, true);
        }
    }

    [Theory]
    [MemberData(nameof(Builds))]
    public void Builds_for_the_Mac_with_the_other_processor(string app, bool multiFile)
    {
        NativePlatform platform = MacOtherProcessor.Start(out CToolchain toolchain);
        string program = "Apps/" + app;
        BuildOptions options = TestEnvironment.RequiredOptions(program);
        CCompileResult compiled = TestEnvironment.Transpile(program, multiFile ? COutputMode.MultipleFiles : COutputMode.SingleFile, options, platform: platform);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        MacOtherProcessor.Built(
            CBuilder.Build(compiled.Emit!, toolchain), platform, TestEnvironment.ExpectedOutput(program, options), TestEnvironment.ExpectedExitCode(program));
    }
}

/// <summary>
/// The test applications with every other combination of the build-wide options, and the
/// programs of Tests/Options with every combination, built for the Mac with the other processor
/// (<see cref="MacOtherProcessor"/>). What ClangOptionAppTests builds for the machine itself;
/// the combination with everything on is built as several files too.
/// </summary>
public sealed class MacOptionAppTests
{
    public static IEnumerable<TheoryDataRow<string, string, bool>> Builds()
    {
        foreach (string app in TestEnvironment.AppNames())
        {
            string program = "Apps/" + app;
            foreach (BuildOptions options in TestEnvironment.Combinations(program).Skip(1))
            {
                yield return new TheoryDataRow<string, string, bool>(program, options.Name, false);
            }
            yield return new TheoryDataRow<string, string, bool>(program, BuildOptions.Everything.Name, true);
        }
        foreach (string program in OptionAppTests.OptionPrograms())
        {
            foreach (BuildOptions options in TestEnvironment.Combinations(program))
            {
                yield return new TheoryDataRow<string, string, bool>(program, options.Name, false);
            }
            yield return new TheoryDataRow<string, string, bool>(program, BuildOptions.Everything.Name, true);
        }
    }

    [Theory]
    [MemberData(nameof(Builds))]
    public void Builds_for_the_Mac_with_the_other_processor(string program, string optionsName, bool multiFile)
    {
        NativePlatform platform = MacOtherProcessor.Start(out CToolchain toolchain);
        BuildOptions options = BuildOptions.Parse(optionsName);
        CCompileResult compiled = TestEnvironment.Transpile(program, multiFile ? COutputMode.MultipleFiles : COutputMode.SingleFile, options, platform: platform);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        MacOtherProcessor.Built(
            CBuilder.Build(compiled.Emit!, toolchain), platform, TestEnvironment.ExpectedOutput(program, options), TestEnvironment.ExpectedExitCode(program));
    }
}

/// <summary>
/// The thread applications built for the Mac with the other processor
/// (<see cref="MacOtherProcessor"/>), with real threads, which is all a macOS program has:
/// as they are, with every check on, and as several files. What ClangThreadAppTests builds for
/// the machine itself. ARM64 is where real threads differ most in the C: reads and writes of
/// memory may be seen in another order by another processor.
/// </summary>
public sealed class MacThreadAppTests
{
    public static IEnumerable<TheoryDataRow<string, string, bool>> Builds()
    {
        foreach (string app in TestEnvironment.ThreadAppNames())
        {
            yield return new TheoryDataRow<string, string, bool>(app, BuildOptions.Default.Name, false);
            yield return new TheoryDataRow<string, string, bool>(app, BuildOptions.Checks.Name, false);
            yield return new TheoryDataRow<string, string, bool>(app, BuildOptions.Default.Name, true);
        }
    }

    [Theory]
    [MemberData(nameof(Builds))]
    public void Builds_for_the_Mac_with_the_other_processor(string app, string optionsName, bool multiFile)
    {
        NativePlatform platform = MacOtherProcessor.Start(out CToolchain toolchain);
        string program = "Threads/" + app;
        ThreadSetup threads = ThreadSetup.Native;
        CCompileResult compiled = TestEnvironment.Transpile(
            program, multiFile ? COutputMode.MultipleFiles : COutputMode.SingleFile, BuildOptions.Parse(optionsName), null, platform, threads);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        string? expected = TestEnvironment.ThreadFile(program, "expected", "txt", threads);
        Assert.True(expected != null, $"'{program}' has no expected.txt.");
        string? exitCode = TestEnvironment.ThreadFile(program, "exitcode", "txt", threads);
        MacOtherProcessor.Built(
            CBuilder.Build(compiled.Emit!, toolchain), platform, expected!, exitCode == null ? 0 : int.Parse(exitCode.Trim()),
            TestEnvironment.ThreadFile(program, "stderr", "txt", threads), threads.Runs);
    }
}

/// <summary>
/// The programs of Tests/Simd built for the Mac with the other processor
/// (<see cref="MacOtherProcessor"/>), in every way of SimdTests.AllBuilds that is for that
/// processor: NEON for ARM64, the levels and sets of x64 for x64, and plain C for both. What
/// ClangSimdTests and ClangMultiFileSimdTests build for the machine itself. A build for AVX2 or
/// AVX-512 is built and not taken to the other Mac, which may not have them.
/// </summary>
public sealed class MacSimdTests
{
    private static CpuArchitecture? OtherProcessor => TestEnvironment.MachineProcessor == CpuArchitecture.Arm64 ? CpuArchitecture.X64 : CpuArchitecture.Arm64;

    public static IEnumerable<TheoryDataRow<string, string, bool>> Builds()
    {
        string[] builds = SimdTests.AllBuilds.Where(build => SimdTests.IsFor(build, OtherProcessor)).Select(build => build.Name).ToArray();
        foreach (string program in SimdTests.SimdPrograms())
        {
            foreach (string build in builds)
            {
                yield return new TheoryDataRow<string, string, bool>(program, build, false);
                if (SimdTests.IsMultiFile(build)) yield return new TheoryDataRow<string, string, bool>(program, build, true);
            }
        }

        // The programs every target runs print whole vectors of every type, and have one expected output: for a Vector<T> of 128 bits.
        foreach (string program in SimdTests.ProgramsOfEveryTarget)
        {
            foreach (string build in builds.Where(name => name is "none" or "no-simd" or "simd" or "neon"))
            {
                yield return new TheoryDataRow<string, string, bool>(program, build, false);
            }
        }
    }

    [Theory]
    [MemberData(nameof(Builds))]
    public void Builds_for_the_Mac_with_the_other_processor(string program, string name, bool multiFile)
    {
        NativePlatform platform = MacOtherProcessor.Start(out CToolchain toolchain);
        SimdBuild build = SimdTests.Build(name);
        string? variant = name is "none" or "no-simd" ? null : name;
        BuildOptions options = TestEnvironment.RequiredOptions(program);
        CCompileResult compiled = TestEnvironment.Transpile(
            program, multiFile ? COutputMode.MultipleFiles : COutputMode.SingleFile, options, variant, platform,
            simd: build.Simd, configure: build.Everywhere ? null : build.Apply, stress: build.Stress, prepare: build.ChangesDefines ? build.Prepare : null);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        Assert.Equal(build.BuildLevel, compiled.Emit!.SimdLevel);

        CBuildResult built = CBuilder.Build(compiled.Emit, toolchain, build.C89 ? new CBuildOptions { Standard = CStandard.C89 } : null);
        if (built.Success && build.C89) Assert.Contains(" -std=c89 -pedantic-errors ", built.Log);

        // Every Mac with an Intel processor that macOS 11 runs on has what x86-64-v2 names; not every one has AVX2, and few
        // have AVX-512. No Mac with Apple silicon is one of ARMv9 for sure, and an extension is something a processor may lack.
        CSimdLevel level = compiled.Emit.SimdLevel;
        bool everyMacHasIt = compiled.Emit.SimdExtensions.Count == 0 && level != CSimdLevel.ArmV9A && (CEmitter.SimdLevelProcessor(level) != CpuArchitecture.X64 || level <= CSimdLevel.V2);
        MacOtherProcessor.Built(built, platform, SimdTests.Expected(program, build), everyMacRunsIt: everyMacHasIt);
    }
}

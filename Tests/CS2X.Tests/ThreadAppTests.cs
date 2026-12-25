using CS2X.Core.Platforms;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// End-to-end tests of threads: every application under Tests/Threads is transpiled, built with
/// one C compiler and the garbage collector of the test run, run, and its output compared with expected.txt, which is what the
/// same program prints on real .NET (Tests/reference.ps1).
///
/// Each application is built in every way threads can run (<see cref="ThreadSetup"/>): with real
/// threads (run several times), and emulated with a stack per thread and without, by the clock,
/// by count, and interleaved at every loop round; then with every check on, and as multi-file
/// output.
///
/// Thread emulation without a stack per thread (nested) cannot run every program. Where it cannot,
/// the program ends with a report on standard error and exit code 70; an application that such a
/// build cannot run has expected.nested.txt, exitcode.nested.txt and stderr.nested.txt, and the
/// test then verifies exactly that report.
///
/// The emulated builds are skipped on every machine, as every test that builds a program with
/// emulated threads for a PC is (ThreadSetup.EmulationBuildsAreSkippedForPC): only the builds
/// with real threads run.
/// </summary>
public abstract class ThreadAppTests
{
    protected abstract string Compiler { get; }

    /// <summary>True when the tests of the class are part of this test run (TheoryWhen): the tests of GCC are not on Windows.</summary>
    public static bool InThisRun => true;

    public static IEnumerable<TheoryDataRow<string, string, string, bool>> Builds()
    {
        foreach (string app in TestEnvironment.ThreadAppNames())
        {
            yield return new TheoryDataRow<string, string, string, bool>(app, ThreadSetup.Native.Name, BuildOptions.Default.Name, false);
            yield return new TheoryDataRow<string, string, string, bool>(app, ThreadSetup.Native.Name, BuildOptions.Checks.Name, false);
            yield return new TheoryDataRow<string, string, string, bool>(app, ThreadSetup.Native.Name, BuildOptions.Default.Name, true);
            foreach (ThreadSetup model in ThreadSetup.Models)
            {
                yield return new TheoryDataRow<string, string, string, bool>(app, model.Name, BuildOptions.Default.Name, false);
                yield return new TheoryDataRow<string, string, string, bool>(app, model.AsDeterministic().Name, BuildOptions.Default.Name, false);
                yield return new TheoryDataRow<string, string, string, bool>(app, model.AsInterleaved().Name, BuildOptions.Default.Name, false);
                yield return new TheoryDataRow<string, string, string, bool>(app, model.Name, BuildOptions.Checks.Name, false);
                yield return new TheoryDataRow<string, string, string, bool>(app, model.Name, BuildOptions.Default.Name, true);
            }
        }
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Builds))]
    public void Runs_and_prints_what_dotnet_prints(string app, string threads, string optionsName, bool multiFile)
    {
        CToolchain? toolchain = CToolchainLocator.Find(Compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{Compiler}' was not found on this machine.");
        ThreadSetup.SkipWhereThisMachineHasNone(ThreadSetup.Parse(threads));

        ThreadSetup.BuildRunAndCompare(
            "Threads/" + app, ThreadSetup.Parse(threads), BuildOptions.Parse(optionsName),
            multiFile ? COutputMode.MultipleFiles : COutputMode.SingleFile, toolchain!);
    }
}

public sealed class ClangThreadAppTests : ThreadAppTests
{
    protected override string Compiler => "clang";
}

public sealed class MsvcThreadAppTests : ThreadAppTests
{
    protected override string Compiler => "msvc";
}

public sealed class GccThreadAppTests : ThreadAppTests
{
    public static new bool InThisRun => TestEnvironment.GccInThisRun;
    protected override string Compiler => "gcc";
}

/// <summary>
/// Programs whose threads can never end (Tests/ThreadReports): on .NET they hang, and so does a
/// build with real threads, which is why there is none here. An emulated build sees that no
/// thread can go on, says which thread waits for what, and ends with exit code 70. The report is
/// compared word for word (stderr.stackful.txt, stderr.nested.txt).
/// </summary>
public abstract class ThreadReportTests
{
    protected abstract string Compiler { get; }

    /// <summary>True when the tests of the class are part of this test run (TheoryWhen): the tests of GCC are not on Windows.</summary>
    public static bool InThisRun => true;

    public static IEnumerable<TheoryDataRow<string, string>> Builds()
    {
        foreach (string app in TestEnvironment.ThreadReportNames())
        {
            foreach (ThreadSetup model in ThreadSetup.Models)
            {
                yield return new TheoryDataRow<string, string>(app, model.Name);
                yield return new TheoryDataRow<string, string>(app, model.AsInterleaved().Name);
            }
        }
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Builds))]
    public void Reports_that_no_thread_can_go_on_and_ends(string app, string threads)
    {
        CToolchain? toolchain = CToolchainLocator.Find(Compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{Compiler}' was not found on this machine.");
        ThreadSetup.SkipWhereThisMachineHasNone(ThreadSetup.Parse(threads));

        string program = "ThreadReports/" + app;
        ThreadSetup setup = ThreadSetup.Parse(threads);
        Assert.True(TestEnvironment.ThreadFile(program, "stderr", "txt", setup) != null, $"'{program}' has no stderr.{setup.ModelName}.txt.");
        ThreadSetup.BuildRunAndCompare(program, setup, BuildOptions.Default, COutputMode.SingleFile, toolchain!);
    }
}

public sealed class ClangThreadReportTests : ThreadReportTests
{
    protected override string Compiler => "clang";
}

public sealed class MsvcThreadReportTests : ThreadReportTests
{
    protected override string Compiler => "msvc";
}

public sealed class GccThreadReportTests : ThreadReportTests
{
    public static new bool InThisRun => TestEnvironment.GccInThisRun;
    protected override string Compiler => "gcc";
}

/// <summary>
/// The thread applications compiled as strict C89 (see StrictC89AppTests): -std=c89
/// -pedantic-errors with GCC and Clang, /Za with MSVC. The nested kind of emulation is C89 with
/// nothing but the standard library, which this is the proof of; the kind with a stack per thread
/// adds the declarations of the Windows fiber functions, which must compile that way too. Real
/// threads add thread-local variables and atomic operations, which no C89 has: they are written
/// with what each compiler provides for them and accepts in its strict mode.
/// </summary>
public abstract class ThreadStrictC89Tests
{
    protected abstract string Compiler { get; }

    /// <summary>True when the tests of the class are part of this test run (TheoryWhen): the tests of GCC are not on Windows.</summary>
    public static bool InThisRun => true;

    public static IEnumerable<TheoryDataRow<string, string, bool>> Builds()
    {
        foreach (string app in TestEnvironment.ThreadAppNames())
        {
            foreach (ThreadSetup model in ThreadSetup.Models.Prepend(ThreadSetup.Native))
            {
                yield return new TheoryDataRow<string, string, bool>(app, model.Name, false);
                yield return new TheoryDataRow<string, string, bool>(app, model.Name, true);
            }
        }
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Builds))]
    public void Builds_as_strict_C89_and_prints_what_dotnet_prints(string app, string threads, bool multiFile)
    {
        CToolchain? toolchain = CToolchainLocator.Find(Compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{Compiler}' was not found on this machine.");
        ThreadSetup.SkipWhereThisMachineHasNone(ThreadSetup.Parse(threads));

        ThreadSetup.BuildRunAndCompare(
            "Threads/" + app, ThreadSetup.Parse(threads), BuildOptions.Default,
            multiFile ? COutputMode.MultipleFiles : COutputMode.SingleFile, toolchain!,
            variant: "c89", buildOptions: new CBuildOptions { Standard = CStandard.C89 });
    }
}

public sealed class ClangThreadStrictC89Tests : ThreadStrictC89Tests
{
    protected override string Compiler => "clang";
}

public sealed class MsvcThreadStrictC89Tests : ThreadStrictC89Tests
{
    protected override string Compiler => "msvc";
}

public sealed class GccThreadStrictC89Tests : ThreadStrictC89Tests
{
    public static new bool InThisRun => TestEnvironment.GccInThisRun;
    protected override string Compiler => "gcc";
}

/// <summary>
/// The thread applications built for the other platforms (see PlatformAppTests): an older Windows
/// (win-xp x86, win-xp x64, win-7 x64) and 32-bit x86 (win-xp x86, win-7 x86, win-10 x86), with the Visual
/// C++ the platform selects. 32-bit x86 is where a stack switch differs most (another calling
/// convention, x87 arithmetic for win-xp x86 and win-7 x86), and Windows XP is the oldest system
/// with the fiber functions the runtime uses. With real threads, 32-bit x86 is where 64-bit
/// atomic operations are loops, and each platform has its own build of the collector for threads.
///
/// The 64-bit programs run on this machine; that they run on the old system itself is not shown
/// here. The 32-bit programs are built and not run on a 64-bit machine, where the test verifies
/// that the program says this is not its processor and ends (TestEnvironment.RunsHere): what the
/// 32-bit code does when it runs is verified on an x86 machine only.
/// </summary>
public sealed class ThreadPlatformTests
{
    private static readonly string[] Platforms = { "win-xp x86", "win-xp x64", "win-vista x64", "win-7 x64", "win-7 x86", "win-8 x64", "win-10 x86" };

    public static IEnumerable<TheoryDataRow<string, string, string, string>> Builds()
    {
        foreach (string platform in Platforms)
        {
            foreach (string app in TestEnvironment.ThreadAppNames())
            {
                yield return new TheoryDataRow<string, string, string, string>(platform, "Threads/" + app, ThreadSetup.Native.Name, BuildOptions.Default.Name);
                yield return new TheoryDataRow<string, string, string, string>(platform, "Threads/" + app, ThreadSetup.Native.Name, BuildOptions.Checks.Name);
                foreach (ThreadSetup model in ThreadSetup.Models)
                {
                    yield return new TheoryDataRow<string, string, string, string>(platform, "Threads/" + app, model.Name, BuildOptions.Default.Name);
                    yield return new TheoryDataRow<string, string, string, string>(platform, "Threads/" + app, model.AsInterleaved().Name, BuildOptions.Checks.Name);
                }
            }

        }
    }

    [Theory]
    [MemberData(nameof(Builds))]
    public void Builds_and_where_this_machine_runs_it_prints_what_dotnet_prints(string name, string app, string threads, string optionsName)
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Needs Windows.");
        NativePlatform platform = Assert.IsType<NativePlatform>(TestEnvironment.FindPlatform(name));
        TestEnvironment.SkipMissingMsvc("msvc", platform);
        CToolchain? toolchain = CToolchainLocator.Find("msvc", platform);
        Assert.SkipWhen(toolchain == null, "Visual C++ was not found on this machine.");
        Assert.SkipWhen(toolchain!.CannotBuildFor(platform) != null, toolchain.CannotBuildFor(platform) ?? "");

        ThreadSetup.BuildRunAndCompare(app, ThreadSetup.Parse(threads), BuildOptions.Parse(optionsName), COutputMode.SingleFile, toolchain, platform);
    }

    /// <summary>
    /// ARM64 is where real threads differ most in the C: reads and writes of memory may be seen in
    /// another order by another processor, so volatile fields are read and written with the
    /// ordering C# asks for (CBuilder.ThreadOptions), and the collector is built with
    /// libatomic_ops for that processor.
    /// The programs are built, not run: an x64 machine cannot run them.
    /// </summary>
    [Theory]
    [InlineData("Threads/ThreadLocks", "native")]
    [InlineData("Threads/ThreadSwitching", "native")]
    [InlineData("Threads/ThreadStaticConstructor", "native")]
    [InlineData("Threads/ThreadSignals", "native")]
    [InlineData("Threads/ThreadEvents", "native")]

    public void Builds_for_ARM64_with_real_threads(string program, string threads)
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Needs Windows.");
        NativePlatform platform = Assert.IsType<NativePlatform>(TestEnvironment.FindPlatform("win-11 arm64"));
        TestEnvironment.SkipMissingMsvc("msvc", platform);
        CToolchain? toolchain = CToolchainLocator.Find("msvc", platform);
        Assert.SkipWhen(toolchain == null, "Visual C++ was not found on this machine.");
        Assert.SkipWhen(toolchain!.CannotBuildFor(platform) != null, toolchain.CannotBuildFor(platform) ?? "");

        CCompileResult compiled = TestEnvironment.Transpile(program, COutputMode.SingleFile, BuildOptions.Default, null, platform, ThreadSetup.Parse(threads));
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        Assert.Equal(CThreadModel.Native, compiled.Emit!.ThreadModel);
        CBuildResult built = CBuilder.Build(compiled.Emit, toolchain);
        Assert.True(built.Success, $"Building with {toolchain.Name} failed:\n{built.Log}");
        TestEnvironment.AssertNoUninitializedRead(built);

        // The machine field of the PE header: 0xAA64 is ARM64.
        byte[] image = File.ReadAllBytes(built.ExecutablePath!);
        Assert.Equal(0xAA64, BitConverter.ToUInt16(image, BitConverter.ToInt32(image, 0x3C) + 4));
    }
}

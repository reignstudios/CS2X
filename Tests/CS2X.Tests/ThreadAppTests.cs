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
/// </summary>
public abstract class ThreadAppTests
{
    protected abstract string Compiler { get; }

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

    [Theory]
    [MemberData(nameof(Builds))]
    public void Runs_and_prints_what_dotnet_prints(string app, string threads, string optionsName, bool multiFile)
    {
        CToolchain? toolchain = CToolchainLocator.Find(Compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{Compiler}' was not found on this machine.");
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Real threads and thread emulation with a stack per thread need Windows, and the other kind is tested together with them.");

        ThreadSetup.BuildRunAndCompare(
            "Threads/" + app, ThreadSetup.Parse(threads), BuildOptions.Parse(optionsName),
            multiFile ? COutputMode.MultipleFiles : COutputMode.SingleFile, toolchain!);
    }
}

public sealed class GccThreadAppTests : ThreadAppTests
{
    protected override string Compiler => "gcc";
}

public sealed class ClangThreadAppTests : ThreadAppTests
{
    protected override string Compiler => "clang";
}

public sealed class MsvcThreadAppTests : ThreadAppTests
{
    protected override string Compiler => "msvc";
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

    [Theory]
    [MemberData(nameof(Builds))]
    public void Reports_that_no_thread_can_go_on_and_ends(string app, string threads)
    {
        CToolchain? toolchain = CToolchainLocator.Find(Compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{Compiler}' was not found on this machine.");
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Real threads and thread emulation with a stack per thread need Windows, and the other kind is tested together with them.");

        string program = "ThreadReports/" + app;
        ThreadSetup setup = ThreadSetup.Parse(threads);
        Assert.True(TestEnvironment.ThreadFile(program, "stderr", "txt", setup) != null, $"'{program}' has no stderr.{setup.ModelName}.txt.");
        ThreadSetup.BuildRunAndCompare(program, setup, BuildOptions.Default, COutputMode.SingleFile, toolchain!);
    }
}

public sealed class GccThreadReportTests : ThreadReportTests
{
    protected override string Compiler => "gcc";
}

public sealed class ClangThreadReportTests : ThreadReportTests
{
    protected override string Compiler => "clang";
}

public sealed class MsvcThreadReportTests : ThreadReportTests
{
    protected override string Compiler => "msvc";
}

/// <summary>
/// Thread programs that show what a thread option of the build is for (Tests/ThreadOptions).
/// They print what .NET prints (expected.txt) in every emulated build, and with real threads in a
/// build that has the option ("native-waiting": cs2x --static-constructor-checks).
///
/// A build with real threads and without the option is the fast one, and what it does instead is
/// part of what CS2X promises too: expected.unchecked.txt, written by hand, is what such a
/// program prints then.
/// </summary>
public abstract class ThreadOptionTests
{
    protected abstract string Compiler { get; }

    public static IEnumerable<TheoryDataRow<string, string, string, bool>> Builds()
    {
        foreach (string app in TestEnvironment.ThreadOptionNames())
        {
            yield return new TheoryDataRow<string, string, string, bool>(app, ThreadSetup.NativeWaiting.Name, BuildOptions.Default.Name, false);
            yield return new TheoryDataRow<string, string, string, bool>(app, ThreadSetup.NativeWaiting.Name, BuildOptions.Checks.Name, false);
            yield return new TheoryDataRow<string, string, string, bool>(app, ThreadSetup.NativeWaiting.Name, BuildOptions.Default.Name, true);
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

    private CToolchain Toolchain()
    {
        CToolchain? toolchain = CToolchainLocator.Find(Compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{Compiler}' was not found on this machine.");
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Real threads and thread emulation with a stack per thread need Windows, and the other kind is tested together with them.");
        return toolchain!;
    }

    [Theory]
    [MemberData(nameof(Builds))]
    public void Runs_and_prints_what_dotnet_prints(string app, string threads, string optionsName, bool multiFile)
    {
        ThreadSetup.BuildRunAndCompare(
            "ThreadOptions/" + app, ThreadSetup.Parse(threads), BuildOptions.Parse(optionsName),
            multiFile ? COutputMode.MultipleFiles : COutputMode.SingleFile, Toolchain());
    }

    public static IEnumerable<TheoryDataRow<string>> Programs() => TestEnvironment.ThreadOptionNames().Select(app => new TheoryDataRow<string>(app));

    [Theory]
    [MemberData(nameof(Programs))]
    public void With_real_threads_and_without_the_option_it_does_not_wait(string app)
    {
        ThreadSetup.BuildRunAndCompare(
            "ThreadOptions/" + app, ThreadSetup.Native, BuildOptions.Default, COutputMode.SingleFile, Toolchain(), expectedName: "expected.unchecked");
    }
}

public sealed class GccThreadOptionTests : ThreadOptionTests
{
    protected override string Compiler => "gcc";
}

public sealed class ClangThreadOptionTests : ThreadOptionTests
{
    protected override string Compiler => "clang";
}

public sealed class MsvcThreadOptionTests : ThreadOptionTests
{
    protected override string Compiler => "msvc";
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

    [Theory]
    [MemberData(nameof(Builds))]
    public void Builds_as_strict_C89_and_prints_what_dotnet_prints(string app, string threads, bool multiFile)
    {
        CToolchain? toolchain = CToolchainLocator.Find(Compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{Compiler}' was not found on this machine.");
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Real threads and thread emulation with a stack per thread need Windows, and the other kind is tested together with them.");

        ThreadSetup.BuildRunAndCompare(
            "Threads/" + app, ThreadSetup.Parse(threads), BuildOptions.Default,
            multiFile ? COutputMode.MultipleFiles : COutputMode.SingleFile, toolchain!,
            variant: "c89", buildOptions: new CBuildOptions { Standard = CStandard.C89 });
    }
}

public sealed class GccThreadStrictC89Tests : ThreadStrictC89Tests
{
    protected override string Compiler => "gcc";
}

public sealed class ClangThreadStrictC89Tests : ThreadStrictC89Tests
{
    protected override string Compiler => "clang";
}

public sealed class MsvcThreadStrictC89Tests : ThreadStrictC89Tests
{
    protected override string Compiler => "msvc";
}

/// <summary>
/// The thread applications built for the other platforms (see PlatformAppTests): an older Windows
/// (win-xp, win-xp-x64, win-7) and 32-bit x86 (win-xp, win-7-x86, win-10-x86), with the Visual
/// C++ the platform selects. 32-bit x86 is where a stack switch differs most (another calling
/// convention, x87 arithmetic for win-xp and win-7-x86), and Windows XP is the oldest system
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
    private static readonly string[] Platforms = { "win-xp", "win-xp-x64", "win-7", "win-7-x86", "win-10-x86" };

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
            foreach (string app in TestEnvironment.ThreadOptionNames())
            {
                yield return new TheoryDataRow<string, string, string, string>(platform, "ThreadOptions/" + app, ThreadSetup.NativeWaiting.Name, BuildOptions.Default.Name);
                foreach (ThreadSetup model in ThreadSetup.Models)
                {
                    yield return new TheoryDataRow<string, string, string, string>(platform, "ThreadOptions/" + app, model.Name, BuildOptions.Default.Name);
                }
            }
        }
    }

    [Theory]
    [MemberData(nameof(Builds))]
    public void Builds_and_where_this_machine_runs_it_prints_what_dotnet_prints(string name, string app, string threads, string optionsName)
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Needs Windows.");
        NativePlatform platform = Assert.IsType<NativePlatform>(PlatformCatalog.Find(name));
        CToolchain? toolchain = CToolchainLocator.Find("msvc", platform);
        Assert.SkipWhen(toolchain == null, "Visual C++ was not found on this machine.");
        Assert.SkipWhen(toolchain!.CannotBuildFor(platform) != null, toolchain.CannotBuildFor(platform) ?? "");

        ThreadSetup.BuildRunAndCompare(app, ThreadSetup.Parse(threads), BuildOptions.Parse(optionsName), COutputMode.SingleFile, toolchain, platform);
    }

    /// <summary>
    /// ARM64 is where real threads differ most in the C: reads and writes of memory may be seen in
    /// another order by another processor, so volatile fields and the state of a static
    /// constructor are read and written with the ordering C# asks for (CBuilder.ThreadOptions,
    /// CS2X_CCTOR_STATE), and the collector is built with libatomic_ops for that processor.
    /// The programs are built, not run: an x64 machine cannot run them.
    /// </summary>
    [Theory]
    [InlineData("Threads/ThreadLocks", "native")]
    [InlineData("Threads/ThreadSwitching", "native")]
    [InlineData("Threads/ThreadStaticConstructor", "native")]
    [InlineData("Threads/ThreadSignals", "native")]
    [InlineData("Threads/ThreadEvents", "native")]
    [InlineData("ThreadOptions/StaticConstructorWait", "native-waiting")]
    public void Builds_for_ARM64_with_real_threads(string program, string threads)
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Needs Windows.");
        NativePlatform platform = Assert.IsType<NativePlatform>(PlatformCatalog.Find("win-11-arm64"));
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

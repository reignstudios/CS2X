using CS2X.Core.Platforms;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The thread applications (Tests/Threads) built for a hosted platform and
/// run by what runs such a program on this machine (see HostedAppTests), with the threads the
/// platform has. The programs for asm.js are run in Firefox, as every asm.js program is
/// (BrowserProgram), and are skipped without CS2X_FIREFOX:
///
///   wasm-2.0                real threads (POSIX threads of Emscripten, each a worker of the
///                           host), a shadow stack
///   nacl-37 x64, pnacl-37       real threads (POSIX threads of Native Client), the stack and the
///                           registers of each thread read
///   nacl-37 x86             as nacl-37 x64; built and not run on a 64-bit machine
///   asmjs                   no threads: every thread of the program on one, without stack
///                           switching (nested). Programs that kind cannot run say so and end
///                           (expected.nested.txt). It is the one platform whose own threads
///                           are that emulation, so every build of it is run here for it
///
/// No hosted platform can suspend a thread, so with PortableGC the real threads of a program
/// stop for a collection when the collector asks them to (cs2x_gc_portable.h, "Real threads
/// that stop when they are asked"). That is tested hardest by the builds with a collection at
/// every allocation (TestEnvironment.StressVariant), which every platform has here in every
/// test run.
///
/// What a program with real threads does depends on how its threads are scheduled, so each is
/// run several times (ThreadSetup.NativeRuns). Where the platform has real threads the nested
/// kind of emulation is built for it as well, which is what "cs2x --thread-emulation" gives.
/// Where nested emulation is the platform's own, that further build is the one in which the
/// running thread changes at every loop round (ThreadSetup.AsInterleaved).
///
/// A hosted platform has PortableGC only, so a test run with BoehmGC (CS2X_TEST_GC=boehm) has
/// none of these (TestEnvironment.HostedInThisRun).
/// </summary>
public abstract class HostedThreadTests
{
    protected abstract string PlatformName { get; }

    /// <summary>True when the programs of the hosted platforms are built and run in this test run (TheoryWhen).</summary>
    public static bool InThisRun => TestEnvironment.HostedInThisRun;

    /// <summary>How the platform runs the threads of a program when the build says nothing.</summary>
    private static ThreadSetup Own(HostedPlatform platform) => platform.Threads == ThreadSupport.Preemptive ? ThreadSetup.Native : ThreadSetup.Nested;

    public static IEnumerable<TheoryDataRow<string, string, string>> Builds()
    {
        foreach (string app in TestEnvironment.ThreadAppNames())
        {
            yield return new TheoryDataRow<string, string, string>("Threads/" + app, "own", BuildOptions.Default.Name);
            yield return new TheoryDataRow<string, string, string>("Threads/" + app, "own", BuildOptions.Checks.Name);
            yield return new TheoryDataRow<string, string, string>("Threads/" + app, "own-stress", BuildOptions.Default.Name);
            yield return new TheoryDataRow<string, string, string>("Threads/" + app, "emulated", BuildOptions.Default.Name);
        }

    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Builds))]
    public void Builds_and_where_this_machine_runs_it_prints_what_dotnet_prints(string program, string threads, string optionsName)
    {
        HostedPlatform platform = Assert.IsType<HostedPlatform>(TestEnvironment.FindPlatform(PlatformName));
        CToolchain toolchain = TestEnvironment.HostedToolchain(platform);

        ThreadSetup own = Own(platform);
        bool stress = threads == "own-stress";
        ThreadSetup setup = threads switch
        {
            "emulated" => own.IsNative ? ThreadSetup.Nested : ThreadSetup.Nested.AsInterleaved(),

            _ => own
        };

        BuildOptions options = BuildOptions.Parse(optionsName);
        string? variant = stress ? TestEnvironment.StressVariant : null;
        if (platform.Code == HostedCode.AsmJs)
        {
            ShowsInFirefox(program, setup, options, variant, platform, toolchain);
            return;
        }

        ThreadSetup.BuildRunAndCompare(program, setup, options, COutputMode.SingleFile, toolchain, platform, variant: variant);
    }

    /// <summary>
    /// The same as ThreadSetup.BuildRunAndCompare for a program that only a browser runs: the
    /// page of the program is loaded in Firefox, and what it shows is compared with the same
    /// files. A page shows standard output and standard error as one text.
    /// </summary>
    private static void ShowsInFirefox(string program, ThreadSetup threads, BuildOptions options, string? variant, HostedPlatform platform, CToolchain toolchain)
    {
        string firefox = BrowserProgram.FirefoxForAsmJs();
        CCompileResult compiled = TestEnvironment.Transpile(program, COutputMode.SingleFile, options, variant, platform, threads);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        string? expected = TestEnvironment.ThreadFile(program, "expected", "txt", threads);
        Assert.True(expected != null, $"'{program}' has no expected.txt.");
        string? exitCode = TestEnvironment.ThreadFile(program, "exitcode", "txt", threads);
        int expectedExitCode = exitCode == null ? 0 : int.Parse(exitCode.Trim());
        string? expectedError = TestEnvironment.ThreadFile(program, "stderr", "txt", threads);

        for (int i = 0; i < threads.Runs; i++)
        {
            BrowserRun run = BrowserProgram.RunAsmJs(compiled.Emit!, toolchain, firefox);
            BrowserProgram.AssertShows(run, expected!, expectedExitCode, expectedError);
        }
    }
}

public sealed class WasmThreadTests : HostedThreadTests
{
    protected override string PlatformName => "wasm-2.0";
}

public sealed class AsmJsThreadTests : HostedThreadTests
{
    protected override string PlatformName => "asmjs";
}

public sealed class NaClThreadTests : HostedThreadTests
{
    protected override string PlatformName => "nacl-37 x64";
}

public sealed class NaClX86ThreadTests : HostedThreadTests
{
    protected override string PlatformName => "nacl-37 x86";
}

public sealed class PNaClThreadTests : HostedThreadTests
{
    protected override string PlatformName => "pnacl-37";
}

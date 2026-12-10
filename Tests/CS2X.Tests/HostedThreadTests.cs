using CS2X.Core.Platforms;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The thread applications (Tests/Threads, Tests/ThreadOptions) built for a hosted platform and
/// run by what runs such a program on this machine (see HostedAppTests), with the threads the
/// platform has:
///
///   wasm-2.0                real threads (POSIX threads of Emscripten, each a worker of the
///                           host), a shadow stack
///   nacl-37, pnacl-37       real threads (POSIX threads of Native Client), the stack and the
///                           registers of each thread read
///   nacl-37-x86             as nacl-37; built and not run on a 64-bit machine
///   asmjs                   no threads: every thread of the program on one, without stack
///                           switching (nested). Programs that kind cannot run say so and end
///                           (expected.nested.txt)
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
/// </summary>
public abstract class HostedThreadTests
{
    protected abstract string PlatformName { get; }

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
        foreach (string app in TestEnvironment.ThreadOptionNames())
        {
            yield return new TheoryDataRow<string, string, string>("ThreadOptions/" + app, "own-waiting", BuildOptions.Default.Name);
            yield return new TheoryDataRow<string, string, string>("ThreadOptions/" + app, "emulated", BuildOptions.Default.Name);
        }
    }

    [Theory]
    [MemberData(nameof(Builds))]
    public void Builds_and_where_this_machine_runs_it_prints_what_dotnet_prints(string program, string threads, string optionsName)
    {
        HostedPlatform platform = Assert.IsType<HostedPlatform>(PlatformCatalog.Find(PlatformName));
        bool stress = threads == "own-stress";

        // The build with a collection at every allocation is one with PortableGC whatever the test run asks for.
        CToolchain toolchain = TestEnvironment.HostedToolchain(platform, withCollector: !stress);

        ThreadSetup own = Own(platform);
        ThreadSetup setup = threads switch
        {
            "emulated" => own.IsNative ? ThreadSetup.Nested : ThreadSetup.Nested.AsInterleaved(),
            "own-waiting" => own.IsNative ? ThreadSetup.NativeWaiting : own,
            _ => own
        };

        // BoehmGC cannot stop the real threads of a program on a hosted platform; such a build is refused (HostedCollectorTests).
        Assert.SkipWhen(
            setup.IsNative && !stress && TestEnvironment.Collector == CEmitter.BoehmCollector && !CPlatformSettings.For(platform).BoehmHasThreads,
            $"A program with real threads for platform '{platform.Name}' is not built with BoehmGC, which cannot stop them there.");

        ThreadSetup.BuildRunAndCompare(
            program, setup, BuildOptions.Parse(optionsName), COutputMode.SingleFile, toolchain, platform,
            variant: stress ? TestEnvironment.StressVariant : null);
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
    protected override string PlatformName => "nacl-37";
}

public sealed class NaClX86ThreadTests : HostedThreadTests
{
    protected override string PlatformName => "nacl-37-x86";
}

public sealed class PNaClThreadTests : HostedThreadTests
{
    protected override string PlatformName => "pnacl-37";
}

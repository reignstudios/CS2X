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
///
/// A test run with BoehmGC (CS2X_TEST_GC=boehm) has the builds BoehmGC makes and no others:
/// nothing for a platform BoehmGC is not allowed on, and for Native Client the emulated builds,
/// because BoehmGC cannot stop real threads there (HostedCollectorTests has the refusal). The
/// builds with a collection at every allocation are PortableGC's, and so in its run only.
/// </summary>
public abstract class HostedThreadTests<TPlatform> where TPlatform : IHostedPlatformName
{
    private static HostedPlatform Platform => Assert.IsType<HostedPlatform>(PlatformCatalog.Find(TPlatform.Name));

    /// <summary>True when the programs of the platform are built and run in this test run (TheoryWhen).</summary>
    public static bool InThisRun => TestEnvironment.TestedInThisRun(Platform);

    /// <summary>How the platform runs the threads of a program when the build says nothing.</summary>
    private static ThreadSetup Own(HostedPlatform platform) => platform.Threads == ThreadSupport.Preemptive ? ThreadSetup.Native : ThreadSetup.Nested;

    private static ThreadSetup Setup(HostedPlatform platform, string threads)
    {
        ThreadSetup own = Own(platform);
        return threads switch
        {
            "emulated" => own.IsNative ? ThreadSetup.Nested : ThreadSetup.Nested.AsInterleaved(),
            "own-waiting" => own.IsNative ? ThreadSetup.NativeWaiting : own,
            _ => own
        };
    }

    public static IEnumerable<TheoryDataRow<string, string, string>> Builds()
    {
        HostedPlatform platform = Platform;
        var builds = new List<(string Program, string Threads, BuildOptions Options)>();
        foreach (string app in TestEnvironment.ThreadAppNames())
        {
            builds.Add(("Threads/" + app, "own", BuildOptions.Default));
            builds.Add(("Threads/" + app, "own", BuildOptions.Checks));
            builds.Add(("Threads/" + app, "own-stress", BuildOptions.Default));
            builds.Add(("Threads/" + app, "emulated", BuildOptions.Default));
        }
        foreach (string app in TestEnvironment.ThreadOptionNames())
        {
            builds.Add(("ThreadOptions/" + app, "own-waiting", BuildOptions.Default));
            builds.Add(("ThreadOptions/" + app, "emulated", BuildOptions.Default));
        }

        bool boehm = TestEnvironment.Collector == CEmitter.BoehmCollector;
        bool boehmThreads = CPlatformSettings.For(platform).BoehmHasThreads;
        foreach ((string program, string threads, BuildOptions options) in builds)
        {
            if (boehm && (threads == "own-stress" || (Setup(platform, threads).IsNative && !boehmThreads))) continue;
            yield return new TheoryDataRow<string, string, string>(program, threads, options.Name);
        }
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Builds))]
    public void Builds_and_where_this_machine_runs_it_prints_what_dotnet_prints(string program, string threads, string optionsName)
    {
        HostedPlatform platform = Platform;
        CToolchain toolchain = TestEnvironment.HostedToolchain(platform);

        // The build with a collection at every allocation is one with PortableGC.
        bool stress = threads == "own-stress";
        ThreadSetup.BuildRunAndCompare(
            program, Setup(platform, threads), BuildOptions.Parse(optionsName), COutputMode.SingleFile, toolchain, platform,
            variant: stress ? TestEnvironment.StressVariant : null);
    }
}

/// <summary>The hosted platform the tests of a class are for (HostedThreadTests, BrowserAppTests): the class has it before it has an instance, which is when its builds are listed.</summary>
public interface IHostedPlatformName
{
    static abstract string Name { get; }
}

public sealed class WasmPlatform : IHostedPlatformName
{
    public static string Name => "wasm-2.0";
}

public sealed class AsmJsPlatform : IHostedPlatformName
{
    public static string Name => "asmjs";
}

public sealed class NaClPlatform : IHostedPlatformName
{
    public static string Name => "nacl-37";
}

public sealed class NaClX86Platform : IHostedPlatformName
{
    public static string Name => "nacl-37-x86";
}

public sealed class PNaClPlatform : IHostedPlatformName
{
    public static string Name => "pnacl-37";
}

public sealed class WasmThreadTests : HostedThreadTests<WasmPlatform>;

public sealed class AsmJsThreadTests : HostedThreadTests<AsmJsPlatform>;

public sealed class NaClThreadTests : HostedThreadTests<NaClPlatform>;

public sealed class NaClX86ThreadTests : HostedThreadTests<NaClX86Platform>;

public sealed class PNaClThreadTests : HostedThreadTests<PNaClPlatform>;

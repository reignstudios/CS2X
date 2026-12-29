using CS2X.Core.Platforms;
using CS2X.Core.Targets;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The C of a library for a hosted platform ("cs2x --output-type library-source"; DOCS.md,
/// "A library of the C target"), compiled and linked with a host in C into the one program the
/// platform runs. A hosted platform has no library of its own, so that is what a library is
/// there, and CBuildOptions.HostSources builds it the way a program is built.
///
/// The libraries and the hosts are those of LibraryTests (Tests/Libraries), with the same
/// expected output:
///
///   host_main     the program on the first thread of the host; code inside the library calls
///                 the exported methods. Every platform.
///   host_thread   the program on a thread of the host, ended with CS2X_Shutdown from another
///                 one, while it works and before it has started
///   host_callers  the exported methods called from threads of the host while the program
///                 runs, and a method that throws
///
/// The last two need a second thread, which asm.js does not have: a library for it is called
/// on the thread that runs CS2X_Main alone, and its programs run in Firefox like every asm.js
/// program (skipped without CS2X_FIREFOX). The programs of the other platforms are run by what
/// the machine has for them, as in HostedAppTests, and are built and not run where it has
/// nothing (nacl-37 x86 on a 64-bit machine).
///
/// The threads of a hosted platform stop for a collection when they are asked, and a thread of
/// the host that is back in the host counts as stopped; WebAssembly has a shadow stack for
/// each thread. Each host is therefore also built with a collection at every allocation.
/// </summary>
public abstract class HostedLibraryTests
{
    protected abstract string PlatformName { get; }

    /// <summary>True when the programs of the hosted platforms are built and run in this test run (TheoryWhen).</summary>
    public static bool InThisRun => TestEnvironment.HostedInThisRun;

    private const string Embedded = "Libraries/Embedded";
    private const string Called = "Libraries/Called";

    public static IEnumerable<TheoryDataRow<string, bool>> Hosts()
    {
        foreach (bool stress in new[] { false, true })
        {
            yield return new TheoryDataRow<string, bool>("host_main", stress);
            yield return new TheoryDataRow<string, bool>("host_thread", stress);
            yield return new TheoryDataRow<string, bool>("host_callers", stress);
        }
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Hosts))]
    public void The_source_of_a_library_runs_with_a_host_in_C(string host, bool stress)
    {
        HostedPlatform platform = Assert.IsType<HostedPlatform>(TestEnvironment.FindPlatform(PlatformName));
        bool threads = platform.Threads == ThreadSupport.Preemptive;
        Assert.SkipWhen(host != "host_main" && !threads, $"A program for platform '{platform.FullName}' has one thread: its host has no second one to run the program on or to call from.");
        CToolchain toolchain = TestEnvironment.HostedToolchain(platform);

        string library = host == "host_callers" ? Called : Embedded;
        CCompileResult compiled = TestEnvironment.Transpile(
            library, COutputMode.SingleFile, BuildOptions.Default, "library", platform, configure: options => options.Library = LibraryKind.Static, stress: stress);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        CEmitResult emit = compiled.Emit!;
        Assert.Equal(threads, emit.Defines.Contains(CEmitter.HostThreadsDefine));
        if (threads) Assert.Equal(CThreadModel.Native, emit.ThreadModel);
        Assert.True(File.Exists(Path.Combine(emit.OutputDirectory, CEmitter.LibraryHeaderName)), "No header next to the C of the library.");

        string[] hostSources = { Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Libraries", "Hosts", host + ".c") };
        string expected = host switch
        {
            "host_main" => Expected(Embedded, "expected.main.txt"),
            "host_thread" => Expected(Embedded, "expected.thread.txt"),
            _ => Expected(Called, "expected.txt")
        };

        if (platform.Code == HostedCode.AsmJs)
        {
            BrowserRun shown = BrowserProgram.RunAsmJs(emit, toolchain, BrowserProgram.FirefoxForAsmJs(), hostSources: hostSources);
            BrowserProgram.AssertShows(shown, expected, 0);
            return;
        }

        // A folder for each host: two hosts of one library are two programs.
        var buildOptions = new CBuildOptions { HostSources = hostSources, ExecutablePath = Path.Combine(emit.OutputDirectory, host, host + "-" + toolchain.Name) };
        CBuildResult built = CBuilder.Build(emit, toolchain, buildOptions);
        Assert.True(built.Success, $"Building the host '{host}' with {toolchain.Name} failed:\n{built.Log}");
        TestEnvironment.AssertNoUninitializedRead(built);
        if (built.RunCommand.Count == 0)
        {
            Assert.False(string.IsNullOrEmpty(built.CannotRun), "A program that cannot be run here says why.");
            return;
        }

        int runs = host == "host_callers" ? ThreadSetup.Native.Runs : 1;
        for (int run = 0; run < runs; run++) RunAndCompare(built, expected, 0);

        if (host == "host_thread")
        {
            // CS2X_Shutdown before the program has started: it sees the request at once.
            RunAndCompare(built, Expected(Embedded, "expected.early.txt"), 0, "early");
        }
        else if (host == "host_callers")
        {
            // An exception that leaves an exported method is one nothing caught: the program ends, and the host with it.
            ProcessResult failed = built.Run(new[] { "fail" }, TimeSpan.FromMinutes(2));
            Assert.False(failed.TimedOut, "The host did not finish in time.\n" + failed.Output);
            Assert.Equal("host: starts a thread for CS2X_Main\nlibrary: started\n", TestEnvironment.NormalizeNewlines(failed.StandardOutput));
            Assert.Contains("the host asked for 5", failed.StandardError);
            Assert.Equal(1, failed.ExitCode);
        }
    }

    private static string Expected(string program, string name)
    {
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(TestEnvironment.ProgramDirectory(program), name)));
    }

    private static void RunAndCompare(CBuildResult built, string expected, int exitCode, params string[] arguments)
    {
        ProcessResult run = built.Run(arguments, TimeSpan.FromMinutes(2));
        Assert.False(run.TimedOut, "The host did not finish in time.\n" + run.Output);
        Assert.Equal(expected, TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.True(run.ExitCode == exitCode, $"Exit code {run.ExitCode}, expected {exitCode}.\nStandard error:\n{run.StandardError}");
    }
}

public sealed class WasmLibraryTests : HostedLibraryTests
{
    protected override string PlatformName => "wasm-2.0";
}

public sealed class AsmJsLibraryTests : HostedLibraryTests
{
    protected override string PlatformName => "asmjs";
}

public sealed class NaClLibraryTests : HostedLibraryTests
{
    protected override string PlatformName => "nacl-37 x64";
}

public sealed class NaClX86LibraryTests : HostedLibraryTests
{
    protected override string PlatformName => "nacl-37 x86";
}

public sealed class PNaClLibraryTests : HostedLibraryTests
{
    protected override string PlatformName => "pnacl-37";
}

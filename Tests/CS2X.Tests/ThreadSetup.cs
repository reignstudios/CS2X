using CS2X.Core.Platforms;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// A way of running the threads of a test program (cs2x_threads.h):
///
///   native                    real threads, which is what a build without any thread option
///                             gets on a platform that has them. What such a program does depends
///                             on how the system schedules its threads, so it is run several
///                             times (Runs), and every run must print the same.
///   stackful, nested          the two kinds of emulation, as "cs2x --thread-emulation=..." selects
///                             them, with threads taking turns by the clock
///   ...-deterministic         turns are counted, not timed: a thread runs until its next call of
///                             the thread runtime, every CS2X_YIELD_INTERVAL loop rounds, and time
///                             is a count. The program runs the same way on every machine.
///   ...-interleaved           the same with CS2X_YIELD_INTERVAL 1: the running thread changes at
///                             every loop round of the program. This finds what only works as long
///                             as it is not interrupted, in the program, the core library and the
///                             runtime.

///
/// The name is used in test names and output folders.
/// </summary>
internal sealed class ThreadSetup
{
    public static readonly ThreadSetup Native = new(CThreadEmulation.None, false, 0);

    public static readonly ThreadSetup Stackful = new(CThreadEmulation.Stackful, false, 0);
    public static readonly ThreadSetup Nested = new(CThreadEmulation.Nested, false, 0);

    /// <summary>The two kinds of emulation.</summary>
    public static readonly IReadOnlyList<ThreadSetup> Models = new[] { Stackful, Nested };

    /// <summary>How many times a program with real threads is run: one run shows little about code that depends on timing.</summary>
    public const int NativeRuns = 5;

    private ThreadSetup(CThreadEmulation emulation, bool deterministic, int yieldInterval)
    {
        Emulation = emulation;
        Deterministic = deterministic;
        YieldInterval = yieldInterval;
    }

    public CThreadEmulation Emulation { get; }
    public bool Deterministic { get; }
    public int YieldInterval { get; }


    public ThreadSetup AsDeterministic() => new(Emulation, true, 0);
    public ThreadSetup AsInterleaved() => new(Emulation, true, 1);

    public bool IsNative => Emulation == CThreadEmulation.None;

    /// <summary>"native", "stackful" or "nested": what files of a program that differ by model are named after.</summary>
    public string ModelName => Emulation switch
    {
        CThreadEmulation.None => "native",
        CThreadEmulation.Stackful => "stackful",
        _ => "nested"
    };

    public CThreadModel Model => Emulation switch
    {
        CThreadEmulation.None => CThreadModel.Native,
        CThreadEmulation.Stackful => CThreadModel.Stackful,
        _ => CThreadModel.Nested
    };

    /// <summary>How many times a program built this way is run.</summary>
    public int Runs => IsNative ? NativeRuns : 1;

    public string Name => ModelName + (!Deterministic ? "" : YieldInterval == 1 ? "-interleaved" : "-deterministic");

    public static ThreadSetup Parse(string name)
    {
        string[] parts = name.Split('-');
        ThreadSetup model = parts[0] switch
        {
            "native" => Native,
            "stackful" => Stackful,
            "nested" => Nested,
            _ => throw new ArgumentException($"'{name}' is not a way of running threads.")
        };
        if (parts.Length == 1) return model;
        return parts[1] switch
        {
            "deterministic" => model.AsDeterministic(),
            "interleaved" => model.AsInterleaved(),

            _ => throw new ArgumentException($"'{name}' is not a way of running threads.")
        };
    }

    public void Apply(CEmitterOptions options)
    {
        options.ThreadEmulation = Emulation;
        options.DeterministicThreads = Deterministic;
        options.YieldInterval = YieldInterval;

        // A program for this machine with emulated threads: on Linux that is a program for the
        // embedded platform, because the standard one, which the machine is, has real threads only.
        if (!IsNative && options.Platform == null) options.Platform = MachineForEmulation;
    }

    /// <summary>
    /// The platform a test builds a program with emulated threads for when it names none: null,
    /// which is the machine of the test run, where that platform allows thread emulation, and
    /// the embedded platform of the same system and processor where it does not (linux-embedded-x64
    /// on a Linux machine, which is linux-standard-x64).
    /// </summary>
    public static NativePlatform? MachineForEmulation
    {
        get
        {
            NativePlatform machine = PlatformCatalog.Host();
            return CPlatformSettings.For(machine).AllowsThreadEmulation ? null : PlatformCatalog.EmbeddedLike(machine);
        }
    }

    /// <summary>
    /// True for a machine no platform with thread emulation is like: its own platform refuses
    /// the option and there is no embedded platform of its system and processor. That is a
    /// Linux machine with another processor than x64 (ARM64, RISC-V), which describes itself
    /// as a standard Linux, while linux-embedded-x64 is for x64 only.
    /// </summary>
    public static bool HasNoPlatformForEmulation(NativePlatform machine)
    {
        return !CPlatformSettings.For(machine).AllowsThreadEmulation && PlatformCatalog.EmbeddedLike(machine) == null;
    }

    /// <summary>
    /// Skips a test that generates a program with emulated threads for the machine of the test
    /// run where no platform is for that (<see cref="HasNoPlatformForEmulation"/>): the emitter
    /// refuses the option for the machine, and <see cref="MachineForEmulation"/> has nothing to
    /// name instead. TestEnvironment.Transpile calls this for every such program, so the tests
    /// that only read generated C are skipped there too, and not failed by the refusal.
    /// </summary>
    public static void SkipWhereNoPlatformIsForEmulation()
    {
        NativePlatform machine = PlatformCatalog.Host();
        Assert.SkipWhen(HasNoPlatformForEmulation(machine), NoPlatformForEmulation(machine));
    }

    public static string NoPlatformForEmulation(NativePlatform machine) =>
        $"Thread emulation is not available for this machine ({machine.Name}), and CS2X has no embedded platform for its system and processor to generate the program for.";

    /// <summary>
    /// The tests that build and run a program with emulated threads are paused on Linux until
    /// the user says otherwise (AGENTS.md, "Threads"): real threads are what a Linux program
    /// has, and the time of a test run goes to them. This is the one switch: with false they
    /// run again, built for linux-embedded-x64. Nothing is paused on Windows, and the hosted
    /// platforms that need thread emulation run theirs (HostedThreadTests). The tests that only
    /// look at generated C still run on Linux; they build no program. They generate it for
    /// linux-embedded-x64, so on a Linux machine that has no such platform for its processor they
    /// are skipped (<see cref="SkipWhereNoPlatformIsForEmulation"/>).
    /// </summary>
    public static bool EmulationRunsArePausedOnLinux => true;

    public const string PausedOnLinux = "Thread emulation tests are paused on Linux until the user says otherwise (ThreadSetup.EmulationRunsArePausedOnLinux).";

    public override string ToString() => Name;

    /// <summary>
    /// Skips a test of a way of running threads that the machine of the test run does not have:
    /// real threads where the C runtime has none for its system, and emulation with a stack per
    /// thread where it has no stack switch (CPlatformSettings.HasNativeThreads, HasStackSwitch).
    /// The other kind of emulation runs everywhere. On Linux every test with emulated threads
    /// is skipped while they are paused (<see cref="EmulationRunsArePausedOnLinux"/>).
    /// </summary>
    public static void SkipWhereThisMachineHasNone(ThreadSetup threads)
    {
        Assert.SkipWhen(!threads.IsNative && OperatingSystem.IsLinux() && EmulationRunsArePausedOnLinux, PausedOnLinux);
        CPlatformSettings machine = CPlatformSettings.For(PlatformCatalog.Host());
        Assert.SkipWhen(threads.IsNative && !machine.HasNativeThreads,
            $"The C runtime has no real threads for this machine ({machine.Platform.Name}).");
        Assert.SkipWhen(threads.Emulation == CThreadEmulation.Stackful && !machine.HasStackSwitch,
            $"The C runtime has no stack switch for this machine ({machine.Platform.Name}), which thread emulation with a stack per thread needs.");
    }

    /// <summary>
    /// Transpiles a thread program, builds it, runs it and compares what it does with the files
    /// in its folder: expected.txt, exitcode.txt and stderr.txt, each of which may have a form
    /// for one model ("expected.nested.txt") where that model cannot run the program.
    /// Standard error is only compared when the program has a file for it.
    /// <paramref name="expectedName"/> names another file than expected.txt to compare the output with.
    /// A program for a hosted platform is run by what runs such a program on this machine.
    /// </summary>
    public static void BuildRunAndCompare(
        string program, ThreadSetup threads, BuildOptions options, COutputMode mode, CToolchain toolchain,
        Platform? platform = null, string? variant = null, CBuildOptions? buildOptions = null, string expectedName = "expected")
    {
        CCompileResult compiled = TestEnvironment.Transpile(program, mode, options, variant, platform, threads);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain, buildOptions);
        Assert.True(built.Success, $"Building with {toolchain.Name} failed:\n{built.Log}");
        TestEnvironment.AssertNoUninitializedRead(built);

        if (platform is HostedPlatform)
        {
            // A program nothing on this machine runs is built and not run (HostedAppTests).
            if (built.RunCommand.Count == 0)
            {
                Assert.False(string.IsNullOrEmpty(built.CannotRun), "A program that cannot be run here says why.");
                return;
            }
        }
        else if (!TestEnvironment.RunsHere(platform as NativePlatform))
        {
            // A program for another processor than this machine's is built and not run: it says so and ends (TestEnvironment.RunsHere).
            TestEnvironment.AssertRefusesToRun(built, (NativePlatform)platform!);
            return;
        }

        string? expected = TestEnvironment.ThreadFile(program, expectedName, "txt", threads);
        Assert.True(expected != null, $"'{program}' has no {expectedName}.txt.");
        string? exitCode = TestEnvironment.ThreadFile(program, "exitcode", "txt", threads);
        int expectedExitCode = exitCode == null ? 0 : int.Parse(exitCode.Trim());
        string? expectedError = TestEnvironment.ThreadFile(program, "stderr", "txt", threads);

        for (int i = 0; i < threads.Runs; i++)
        {
            ProcessResult run = built.Run(Array.Empty<string>(), TimeSpan.FromMinutes(2));
            Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
            Assert.Equal(expected, TestEnvironment.NormalizeNewlines(run.StandardOutput));
            Assert.True(expectedExitCode == run.ExitCode, $"Exit code {run.ExitCode}, expected {expectedExitCode}.\nStandard error:\n{run.StandardError}");
            if (expectedError != null) Assert.Equal(expectedError, TestEnvironment.NormalizeNewlines(run.StandardError));
        }
    }
}

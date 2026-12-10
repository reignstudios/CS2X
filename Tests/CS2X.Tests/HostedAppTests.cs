using CS2X.Core.Platforms;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The test applications built for the hosted platforms (WebAssembly, asm.js, Native Client and
/// Portable Native Client) and run by what runs such a program on this machine: node.js for the
/// first two, the loader of the Native Client SDK for the others.
///
/// Each platform has one compiler, from an SDK that CS2X finds and does not install
/// (CToolchainLocator.FindHosted). A platform whose SDK is not on the machine is reported as
/// skipped, with what was looked for. A program nothing here can run (nacl-37-x86 on a 64-bit
/// machine: the SDK's loader for it is a 32-bit Linux or Windows program of its own kind) is
/// built and not run.
///
/// The build is the default one plus the options the application requires, with PortableGC,
/// the one collector a hosted platform has; CS2X_TEST_GC_STRESS applies here as everywhere,
/// and a test run with BoehmGC (CS2X_TEST_GC=boehm) has none of these
/// (TestEnvironment.HostedInThisRun). How PortableGC finds what a program holds is the
/// platform's: a shadow stack for WebAssembly and asm.js, the stack and the registers for
/// Native Client and Portable Native Client.
/// </summary>
public sealed class HostedAppTests
{
    /// <summary>True when the programs of the hosted platforms are built and run in this test run (TheoryWhen).</summary>
    public static bool InThisRun => TestEnvironment.HostedInThisRun;

    public static IEnumerable<TheoryDataRow<string, string>> Builds()
    {
        foreach (HostedPlatform platform in PlatformCatalog.All.OfType<HostedPlatform>())
        {
            foreach (string app in TestEnvironment.AppNames()) yield return new TheoryDataRow<string, string>(platform.Name, app);
        }
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Builds))]
    public void Builds_and_where_this_machine_runs_it_prints_the_expected_output(string name, string app)
    {
        HostedPlatform platform = Assert.IsType<HostedPlatform>(PlatformCatalog.Find(name));
        CToolchain toolchain = TestEnvironment.HostedToolchain(platform);

        string program = "Apps/" + app;
        BuildOptions options = TestEnvironment.RequiredOptions(program);
        CCompileResult compiled = TestEnvironment.Transpile(program, COutputMode.SingleFile, options, platform: platform);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain);
        Assert.True(built.Success, $"Building for {platform.Name} failed:\n{built.Log}");
        TestEnvironment.AssertNoUninitializedRead(built);

        if (built.RunCommand.Count == 0)
        {
            Assert.False(string.IsNullOrEmpty(built.CannotRun), "A program that cannot be run here says why.");
            return;
        }

        ProcessResult run = built.Run(Array.Empty<string>(), TimeSpan.FromMinutes(10));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);

        Assert.Equal(TestEnvironment.ExpectedOutput(program, options), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        int expectedExitCode = TestEnvironment.ExpectedExitCode(program);
        Assert.True(expectedExitCode == run.ExitCode, $"Exit code {run.ExitCode}, expected {expectedExitCode}.\nStandard error:\n{run.StandardError}");
    }
}

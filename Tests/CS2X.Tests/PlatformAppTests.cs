using CS2X.Core.Platforms;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The test applications built for the platforms this machine's own Windows 11 x64 build does not
/// cover: an older Windows (win-xp x86, win-xp x64, win-7 x64) and 32-bit x86 (win-xp x86, win-7 x86,
/// win-10 x86). Visual C++ only: it is the one compiler with a setup for each of them, and the
/// platform picks which Visual C++ (CToolchainLocator.Find("msvc", platform)).
///
/// What this shows: the generated C, the runtime and the garbage collector compile with that compiler for that
/// platform (Visual Studio 2017 with Windows SDK 7.1A in C89 mode for Windows XP, x87 arithmetic
/// without SSE2 for win-xp x86 and win-7 x86, 32-bit pointers), and the program prints what .NET
/// prints. The 64-bit programs run on this machine, which runs programs made for any older
/// Windows; that they run on the old system itself is not shown here. The 32-bit programs are
/// built and not run on a 64-bit machine: a CS2X program runs only on the kind of processor
/// it was built for, and the test verifies that the program says so and ends
/// (TestEnvironment.RunsHere). What they print is verified on an x86 machine only.
///
/// Each application is built with what it requires and with every check on. win-xp x86 also gets
/// multi-file output, because it is the platform furthest from the machine of the test run.
/// A platform no Visual C++ on the machine can build for is reported as skipped.
/// </summary>
public sealed class PlatformAppTests
{
    private static readonly string[] Platforms = { "win-xp x86", "win-xp x64", "win-vista x64", "win-7 x64", "win-7 x86", "win-8 x64", "win-10 x86" };

    public static IEnumerable<TheoryDataRow<string, string, string, bool>> Builds()
    {
        foreach (string platform in Platforms)
        {
            foreach (string app in TestEnvironment.AppNames())
            {
                string program = "Apps/" + app;
                BuildOptions required = TestEnvironment.RequiredOptions(program);
                var combinations = new List<BuildOptions> { required };
                if (!BuildOptions.Checks.Equals(required)) combinations.Add(BuildOptions.Checks.With(required));
                foreach (BuildOptions options in combinations)
                {
                    yield return new TheoryDataRow<string, string, string, bool>(platform, app, options.Name, false);
                    if (platform == "win-xp x86") yield return new TheoryDataRow<string, string, string, bool>(platform, app, options.Name, true);
                }
            }
        }
    }

    [Theory]
    [MemberData(nameof(Builds))]
    public void Builds_and_where_this_machine_runs_it_prints_the_expected_output(string name, string app, string optionsName, bool multiFile)
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Needs Windows.");
        NativePlatform platform = Assert.IsType<NativePlatform>(TestEnvironment.FindPlatform(name));
        TestEnvironment.SkipMissingMsvc("msvc", platform);
        CToolchain? toolchain = CToolchainLocator.Find("msvc", platform);
        Assert.SkipWhen(toolchain == null, "Visual C++ was not found on this machine.");
        Assert.SkipWhen(toolchain!.CannotBuildFor(platform) != null, toolchain.CannotBuildFor(platform) ?? "");

        string program = "Apps/" + app;
        BuildOptions options = BuildOptions.Parse(optionsName);
        CCompileResult compiled = TestEnvironment.Transpile(
            program, multiFile ? COutputMode.MultipleFiles : COutputMode.SingleFile, options, platform: platform);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain);
        Assert.True(built.Success, $"Building for {platform} failed:\n{built.Log}");
        TestEnvironment.AssertNoUninitializedRead(built);

        if (!TestEnvironment.RunsHere(platform))
        {
            TestEnvironment.AssertRefusesToRun(built, platform!);
            return;
        }

        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);

        Assert.Equal(TestEnvironment.ExpectedOutput(program, options), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        int expectedExitCode = TestEnvironment.ExpectedExitCode(program);
        Assert.True(expectedExitCode == run.ExitCode, $"Exit code {run.ExitCode}, expected {expectedExitCode}.\nStandard error:\n{run.StandardError}");
    }
}

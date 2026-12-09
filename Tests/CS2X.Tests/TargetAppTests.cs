using CS2X.Core.Targets;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The test applications built for the targets this machine's own Windows 11 x64 build does not
/// cover: an older Windows (win-xp, win-xp-x64, win-7) and 32-bit x86 (win-xp, win-7-x86,
/// win-10-x86). Visual C++ only: it is the one compiler with a setup for each of them, and the
/// target picks which Visual C++ (CToolchainLocator.Find("msvc", target)).
///
/// What this shows: the generated C, the runtime and BoehmGC compile with that compiler for that
/// target (Visual Studio 2017 with Windows SDK 7.1A in C89 mode for Windows XP, x87 arithmetic
/// without SSE2 for win-xp and win-7-x86, 32-bit pointers), and the program prints what .NET
/// prints. The programs run on this machine, which runs 32-bit and 64-bit x86 programs made for
/// any older Windows; that they run on the old system itself is not shown here.
///
/// Each application is built with what it requires and with every check on. win-xp also gets
/// multi-file output, because it is the target furthest from the machine of the test run.
/// A target no Visual C++ on the machine can build for is reported as skipped.
/// </summary>
public sealed class TargetAppTests
{
    private static readonly string[] Targets = { "win-xp", "win-xp-x64", "win-7", "win-7-x86", "win-10-x86" };

    public static IEnumerable<TheoryDataRow<string, string, string, bool>> Builds()
    {
        foreach (string target in Targets)
        {
            foreach (string app in TestEnvironment.AppNames())
            {
                string program = "Apps/" + app;
                BuildOptions required = TestEnvironment.RequiredOptions(program);
                var combinations = new List<BuildOptions> { required };
                if (!BuildOptions.Checks.Equals(required)) combinations.Add(BuildOptions.Checks.With(required));
                foreach (BuildOptions options in combinations)
                {
                    yield return new TheoryDataRow<string, string, string, bool>(target, app, options.Name, false);
                    if (target == "win-xp") yield return new TheoryDataRow<string, string, string, bool>(target, app, options.Name, true);
                }
            }
        }
    }

    [Theory]
    [MemberData(nameof(Builds))]
    public void Runs_and_prints_the_expected_output(string target, string app, string optionsName, bool multiFile)
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Needs Windows.");
        NativePlatformTarget platform = Assert.IsType<NativePlatformTarget>(TargetCatalog.Find(target));
        CToolchain? toolchain = CToolchainLocator.Find("msvc", platform);
        Assert.SkipWhen(toolchain == null, "Visual C++ was not found on this machine.");
        Assert.SkipWhen(toolchain!.CannotBuildFor(platform) != null, toolchain.CannotBuildFor(platform) ?? "");

        string program = "Apps/" + app;
        BuildOptions options = BuildOptions.Parse(optionsName);
        CCompileResult compiled = TestEnvironment.Transpile(
            program, multiFile ? COutputMode.MultipleFiles : COutputMode.SingleFile, options, target: platform);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain);
        Assert.True(built.Success, $"Building for {target} failed:\n{built.Log}");
        TestEnvironment.AssertNoUninitializedRead(built);

        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);

        Assert.Equal(TestEnvironment.ExpectedOutput(program, options), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        int expectedExitCode = TestEnvironment.ExpectedExitCode(program);
        Assert.True(expectedExitCode == run.ExitCode, $"Exit code {run.ExitCode}, expected {expectedExitCode}.\nStandard error:\n{run.StandardError}");
    }
}

using CS2X.Core.Platforms;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The application Tests/Apps/TryStructs built without optimization (cs2x --debug), by every C
/// compiler of this machine and for every hosted platform.
///
/// What a struct local of a method with a try statement has after an exception is a matter of
/// how the C compiler keeps the local, and a compiler keeps it differently with and without
/// optimization. The optimized builds of the application are the tests of every application
/// (AppTests, HostedAppTests and the others); these are the builds without optimization.
///
/// The program for asm.js is run in Firefox, as every asm.js program is (BrowserProgram), and
/// is skipped without CS2X_FIREFOX. It is the one build without optimization that is tested
/// for that platform, and it is no asm.js: Firefox runs it as plain JavaScript
/// (BrowserProgram.RunAsmJs).
/// </summary>
public sealed class TryStructsDebugTests
{
    private const string Program = "Apps/TryStructs";
    private const string Variant = "debug";

    /// <summary>True when the programs of the hosted platforms are built and run in this test run (TheoryWhen).</summary>
    public static bool HostedInThisRun => TestEnvironment.HostedInThisRun;

    public static IEnumerable<TheoryDataRow<string>> HostedPlatforms()
    {
        foreach (HostedPlatform platform in PlatformCatalog.All.OfType<HostedPlatform>()) yield return new TheoryDataRow<string>(platform.FullName);
    }

    [Theory]
    [InlineData("clang")]
    [GccData]
    [InlineData("msvc")]
    public void Prints_the_expected_output_without_optimization(string compiler)
    {
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");

        BuildOptions options = TestEnvironment.RequiredOptions(Program);
        CCompileResult compiled = TestEnvironment.Transpile(Program, COutputMode.SingleFile, options, Variant);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain!, new CBuildOptions { Optimize = false });
        Assert.True(built.Success, $"Building with {compiler} failed:\n{built.Log}");

        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
        Assert.Equal(TestEnvironment.ExpectedOutput(Program, options), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.True(run.ExitCode == 0, $"Exit code {run.ExitCode}.\nStandard error:\n{run.StandardError}");
    }

    [TheoryWhen(nameof(HostedInThisRun))]
    [MemberData(nameof(HostedPlatforms))]
    public void Builds_for_a_hosted_platform_without_optimization_and_prints_the_expected_output(string name)
    {
        HostedPlatform platform = Assert.IsType<HostedPlatform>(TestEnvironment.FindPlatform(name));
        string? firefox = platform.Code == HostedCode.AsmJs ? BrowserProgram.FirefoxForAsmJs() : null;
        CToolchain toolchain = TestEnvironment.HostedToolchain(platform);

        BuildOptions options = TestEnvironment.RequiredOptions(Program);
        CCompileResult compiled = TestEnvironment.Transpile(Program, COutputMode.SingleFile, options, Variant, platform);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        if (firefox != null)
        {
            BrowserRun shown = BrowserProgram.RunAsmJs(compiled.Emit!, toolchain, firefox, optimize: false);
            BrowserProgram.AssertShows(shown, TestEnvironment.ExpectedOutput(Program, options), 0);
            return;
        }

        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain, new CBuildOptions { Optimize = false });
        Assert.True(built.Success, $"Building for {platform.FullName} failed:\n{built.Log}");

        if (built.RunCommand.Count == 0)
        {
            Assert.False(string.IsNullOrEmpty(built.CannotRun), "A program that cannot be run here says why.");
            return;
        }

        ProcessResult run = built.Run(Array.Empty<string>(), TimeSpan.FromMinutes(10));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
        Assert.Equal(TestEnvironment.ExpectedOutput(Program, options), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.True(run.ExitCode == 0, $"Exit code {run.ExitCode}.\nStandard error:\n{run.StandardError}");
    }
}

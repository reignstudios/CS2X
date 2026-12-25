using CS2X.Core.Platforms;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The test applications built for the hosted platforms that something on a machine runs
/// without a browser (WebAssembly, Native Client and Portable Native Client), and run by it:
/// node.js for the first, the loader of the Native Client SDK for the others.
///
/// asm.js is not among them. An asm.js program is for the asm.js compiler of a browser, so it
/// is run in Firefox and in nothing else (FirefoxAsmJsTests, which runs every application
/// here, and BrowserProgram); cs2x builds it with its page and does not run it, which is the
/// last test here.
///
/// Each platform has one compiler, from an SDK that CS2X finds and does not install
/// (CToolchainLocator.FindHosted). A platform whose SDK is not on the machine is reported as
/// skipped, with what was looked for. A program nothing here can run (nacl-37 x86 on a 64-bit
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
            // An asm.js program is run in a browser only (FirefoxAsmJsTests).
            if (platform.Code == HostedCode.AsmJs) continue;
            foreach (string app in TestEnvironment.AppNames()) yield return new TheoryDataRow<string, string>(platform.FullName, app);
        }
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Builds))]
    public void Builds_and_where_this_machine_runs_it_prints_the_expected_output(string name, string app)
    {
        HostedPlatform platform = Assert.IsType<HostedPlatform>(TestEnvironment.FindPlatform(name));
        CToolchain toolchain = TestEnvironment.HostedToolchain(platform);

        string program = "Apps/" + app;
        BuildOptions options = TestEnvironment.RequiredOptions(program);
        CCompileResult compiled = TestEnvironment.Transpile(program, COutputMode.SingleFile, options, platform: platform);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain);
        Assert.True(built.Success, $"Building for {platform.FullName} failed:\n{built.Log}");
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

    /// <summary>
    /// The compiler of asm.js has nothing that runs its programs, whatever the machine has
    /// (node.js is there: the compiler needs it to build). "cs2x --run" builds the program and
    /// its page, says that a browser runs it, and ends as it does for every program nothing
    /// here runs.
    /// </summary>
    [TheoryWhen(nameof(InThisRun))]
    [InlineData("asmjs")]
    public void An_asm_js_program_is_built_with_its_page_and_run_by_nothing_but_a_browser(string name)
    {
        HostedPlatform platform = Assert.IsType<HostedPlatform>(TestEnvironment.FindPlatform(name));
        CToolchain toolchain = TestEnvironment.HostedToolchain(platform);
        Assert.NotNull(toolchain.Tools);
        Assert.Empty(toolchain.Tools!.RunCommand);
        Assert.Equal(CToolchainLocator.AsmJsRunNote, toolchain.Tools.RunNote);

        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "cli", "asmjs-run");
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        TestEnvironment.CommandLineResult run = TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory("Apps/HelloWorld"), "-o", directory, "--platform", name, "--run");
        Assert.Equal(3, run.ExitCode);
        Assert.Equal("cs2x: the program was built and cannot be run here. " + CToolchainLocator.AsmJsRunNote + "\n", run.Error);
        Assert.Contains("HelloWorld-emcc-fastcomp.html loads the program in its host\n", run.Output);
        Assert.True(File.Exists(Path.Combine(directory, "HelloWorld-emcc-fastcomp.js")));
        Assert.True(File.Exists(Path.Combine(directory, "HelloWorld-emcc-fastcomp.html")));
        Assert.DoesNotContain("Hello, World!", run.Output);

        TestEnvironment.CommandLineResult toolchains = TestEnvironment.CommandLine("toolchains");
        Assert.Contains("\n" + "  " + TestEnvironment.PlatformLine(name, "emcc-fastcomp; built only, a browser runs it") + "\n", toolchains.Output);
    }
}

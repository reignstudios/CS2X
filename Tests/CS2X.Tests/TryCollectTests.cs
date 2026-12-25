using CS2X.Core.Platforms;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The application Tests/Apps/TryCollect, which holds references in the locals of methods with
/// a try statement (also inside structs, which such a method keeps in its struct "kept":
/// CEmitter.Kept.cs) and collects inside the try block, the catch block and the finally block,
/// in the collector's stress mode: a collection at every allocation, and what it frees is
/// overwritten. A reference the collector is not shown is then used after its object was
/// overwritten, and the program prints something else or ends with an error.
///
/// Where the application runs, and how the collector finds what a method holds there:
///
///   the stack and the registers are read
///     Windows, PortableGC         AppTests; here in stress mode, with every C compiler
///     Windows, BoehmGC            AppTests in a test run with CS2X_TEST_GC=boehm
///     nacl-37 x64, pnacl-37           HostedAppTests; here in stress mode
///   a shadow stack
///     wasm-2.0                    HostedAppTests; ShadowStackTests in stress mode
///     asmjs                       FirefoxAsmJsTests (an asm.js program runs in Firefox only)
///
/// The stress mode is PortableGC's, so these tests are the same in a test run with BoehmGC.
/// </summary>
public sealed class TryCollectTests
{
    private const string Program = "Apps/TryCollect";

    /// <summary>The hosted platforms whose stack and registers the collector reads, and that this machine runs.</summary>
    public static readonly string[] StackScanPlatforms = { "nacl-37 x64", "pnacl-37" };

    /// <summary>True when the programs of the hosted platforms are built and run in this test run (TheoryWhen).</summary>
    public static bool HostedInThisRun => TestEnvironment.HostedInThisRun;

    public static IEnumerable<TheoryDataRow<string>> Hosted()
    {
        foreach (string platform in StackScanPlatforms) yield return new TheoryDataRow<string>(platform);
    }

    [Theory]
    [InlineData("clang")]
    [GccData]
    [InlineData("msvc")]
    public void References_of_a_method_with_try_survive_a_collection_at_every_allocation(string compiler)
    {
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");

        BuildOptions options = TestEnvironment.RequiredOptions(Program);
        CCompileResult compiled = TestEnvironment.Transpile(Program, COutputMode.SingleFile, options, TestEnvironment.StressVariant);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        Assert.DoesNotContain(CEmitter.ShadowStackDefine, compiled.Emit!.Defines);

        CBuildResult built = CBuilder.Build(compiled.Emit, toolchain!);
        Assert.True(built.Success, $"Building with {compiler} failed:\n{built.Log}");

        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(5));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
        Assert.Equal(TestEnvironment.ExpectedOutput(Program, options), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.True(run.ExitCode == 0, $"Exit code {run.ExitCode}.\nStandard error:\n{run.StandardError}");
    }

    [TheoryWhen(nameof(HostedInThisRun))]
    [MemberData(nameof(Hosted))]
    public void On_a_hosted_platform_whose_stack_is_read_they_survive_a_collection_at_every_allocation(string name)
    {
        HostedPlatform platform = Assert.IsType<HostedPlatform>(TestEnvironment.FindPlatform(name));
        CToolchain toolchain = TestEnvironment.HostedToolchain(platform);

        BuildOptions options = TestEnvironment.RequiredOptions(Program);
        CCompileResult compiled = TestEnvironment.Transpile(Program, COutputMode.SingleFile, options, TestEnvironment.StressVariant, platform);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        Assert.DoesNotContain(CEmitter.ShadowStackDefine, compiled.Emit!.Defines);

        CBuildResult built = CBuilder.Build(compiled.Emit, toolchain);
        Assert.True(built.Success, $"Building for {platform.FullName} failed:\n{built.Log}");
        Assert.True(built.RunCommand.Count > 0, "Nothing on this machine runs the program: " + built.CannotRun);

        ProcessResult run = built.Run(Array.Empty<string>(), TimeSpan.FromMinutes(10));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
        Assert.Equal(TestEnvironment.ExpectedOutput(Program, options), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.True(run.ExitCode == 0, $"Exit code {run.ExitCode}.\nStandard error:\n{run.StandardError}");
    }
}

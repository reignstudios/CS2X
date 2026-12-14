using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Runs Tests/Apps/Unwinding many times with each C compiler. The program catches exceptions in a
/// function whose frame holds saved floating point registers. A longjmp that unwinds the stack
/// through such a frame can fail in some runs and not in others: it crashed in about one run in
/// ten with the MinGW-w64 runtime, which CS2X no longer builds with (its compilers for Windows
/// are Visual C++ and the Clang for the MSVC environment, with the longjmp of Microsoft). One run,
/// as in AppTests, would usually pass with such a fault present; sixty runs would miss it about
/// once in six hundred attempts. No run has failed with the compilers CS2X builds with.
/// </summary>
public sealed class UnwindingTests
{
    private const string App = "Unwinding";
    private const int Runs = 60;

    // Its own output folder: AppTests builds the same application at the same time.
    private static readonly Lazy<CCompileResult> Transpiled = new(() =>
    {
        string output = Path.Combine(TestEnvironment.ArtifactsDirectory, "repeat", App);
        Directory.CreateDirectory(output);
        return CCompiler.Compile(TestEnvironment.AppDirectory(App), output, TestEnvironment.RequiredOptions("Apps/" + App).Apply(TestEnvironment.WithCollector(new CEmitterOptions())));
    });

    [Theory]
    [InlineData("clang")]
    [InlineData("msvc")]
    public void Catching_exceptions_next_to_floating_point_code_works_on_every_run(string compiler)
    {
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");

        CCompileResult compiled = Transpiled.Value;
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain!);
        Assert.True(built.Success, $"Building with {compiler} failed:\n{built.Log}");

        string expected = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(TestEnvironment.AppDirectory(App), "expected.txt")));
        var failures = new List<string>();
        for (int i = 1; i <= Runs; i++)
        {
            ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
            if (run.TimedOut) failures.Add($"run {i}: did not finish in time");
            else if (run.ExitCode != 0) failures.Add($"run {i}: exit code {run.ExitCode} (0x{run.ExitCode:X8})");
            else if (TestEnvironment.NormalizeNewlines(run.StandardOutput) != expected) failures.Add($"run {i}: wrong output");
        }

        Assert.True(failures.Count == 0, $"{failures.Count} of {Runs} runs failed:\n" + string.Join("\n", failures));
    }
}

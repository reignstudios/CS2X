using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// End-to-end tests: every application under Tests/Apps is transpiled to C89, built with one C
/// compiler and the garbage collector of the test run (PortableGC, the default of CS2X, or BoehmGC
/// with CS2X_TEST_GC=boehm: TestEnvironment.CollectorVariable), run, and its output compared with
/// expected.txt.
///
/// A test application folder contains:
///   *.csproj, *.cs          the program
///   expected.txt            what it must print to standard output
///   exitcode.txt            optional: the exit code it must end with (default 0)
///   required-options.txt    optional: the cs2x options the program cannot do without
///
/// The build here is the default one, without any run-time check, plus only the options the
/// application requires (TestEnvironment.RequiredOptions). OptionAppTests runs the same
/// applications with the other option combinations.
///
/// A compiler that is not installed makes its tests report as skipped, never as passed.
///
/// Every application runs twice per compiler: as single-file output and as multi-file output.
/// </summary>
public abstract class AppTests
{
    protected abstract string Compiler { get; }

    /// <summary>True when the tests of the class are part of this test run (TheoryWhen): the tests of GCC are not on Windows.</summary>
    public static bool InThisRun => true;

    protected virtual COutputMode OutputMode => COutputMode.SingleFile;

    public static IEnumerable<TheoryDataRow<string>> Apps()
    {
        foreach (string app in TestEnvironment.AppNames()) yield return new TheoryDataRow<string>(app);
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Apps))]
    public void Runs_and_prints_the_expected_output(string app)
    {
        CToolchain? toolchain = CToolchainLocator.Find(Compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{Compiler}' was not found on this machine.");

        CCompileResult compiled = TestEnvironment.Transpile(app, OutputMode);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        if (OutputMode == COutputMode.MultipleFiles)
        {
            // The program header and the runtime header; at least one type file, main, the runtime and the GC adapter.
            Assert.True(compiled.Emit!.HeaderFiles.Count >= 2, "Multi-file output must write the program header and the runtime header.");
            Assert.True(compiled.Emit.SourceFiles.Count >= 4, "Multi-file output must write several .c files.");
        }
        else
        {
            Assert.Single(compiled.Emit!.SourceFiles);
            Assert.Empty(compiled.Emit.HeaderFiles);
        }

        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain!);
        Assert.True(built.Success, $"Building with {Compiler} failed:\n{built.Log}");
        TestEnvironment.AssertNoUninitializedRead(built);

        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);

        string program = "Apps/" + app;
        string expected = TestEnvironment.ExpectedOutput(program, TestEnvironment.RequiredOptions(program));
        int expectedExitCode = TestEnvironment.ExpectedExitCode(program);

        Assert.Equal(expected, TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.True(expectedExitCode == run.ExitCode, $"Exit code {run.ExitCode}, expected {expectedExitCode}.\nStandard error:\n{run.StandardError}");
    }
}

public sealed class ClangAppTests : AppTests
{
    protected override string Compiler => "clang";
}

public sealed class MsvcAppTests : AppTests
{
    protected override string Compiler => "msvc";
}

public sealed class GccAppTests : AppTests
{
    public static new bool InThisRun => TestEnvironment.GccInThisRun;
    protected override string Compiler => "gcc";
}

public sealed class ClangMultiFileAppTests : AppTests
{
    protected override string Compiler => "clang";
    protected override COutputMode OutputMode => COutputMode.MultipleFiles;
}

public sealed class MsvcMultiFileAppTests : AppTests
{
    protected override string Compiler => "msvc";
    protected override COutputMode OutputMode => COutputMode.MultipleFiles;
}

public sealed class GccMultiFileAppTests : AppTests
{
    public static new bool InThisRun => TestEnvironment.GccInThisRun;
    protected override string Compiler => "gcc";
    protected override COutputMode OutputMode => COutputMode.MultipleFiles;
}

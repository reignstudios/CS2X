using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The strict C89 configuration: every application under Tests/Apps, built the way a legacy
/// platform will be built, run, and its output compared with expected.txt.
///
/// AppTests and OptionAppTests build for the machine they run on, whose platform lets the C compiler
/// use C11 (CPlatformSettings), so there the runtime header takes its newer side: CS2X_NORETURN and
/// CS2X_INLINE. Here the same generated C is compiled as C89 (CBuildOptions.Standard), which is
/// what keeps the C89 side alive: its functions are ordinary external functions, and nothing is
/// declared as not returning.
///   GCC, Clang   -std=c89 -pedantic-errors: anything that is not C89 is a compile error. (The
///                64-bit integer type is the one exception, marked __extension__ in the header.)
///   MSVC         /Za. MSVC cannot check C89; this turns its own extensions off, and it leaves
///                __STDC_VERSION__ undefined, so the runtime header takes its C89 side as well.
///
/// Each application is built twice: with the options it requires and nothing else, and with every
/// check on, which is where the C89 side of the runtime differs most from the C11 side. Single-file
/// and multi-file output are both covered, as in AppTests.
/// </summary>
public abstract class StrictC89AppTests
{
    protected abstract string Compiler { get; }

    /// <summary>True when the tests of the class are part of this test run (TheoryWhen): the tests of GCC are not on Windows.</summary>
    public static bool InThisRun => true;

    protected virtual COutputMode OutputMode => COutputMode.SingleFile;

    public static IEnumerable<TheoryDataRow<string, string>> Apps()
    {
        foreach (string app in TestEnvironment.AppNames())
        {
            BuildOptions required = TestEnvironment.RequiredOptions("Apps/" + app);
            yield return new TheoryDataRow<string, string>(app, required.Name);
            if (!required.AllChecks) yield return new TheoryDataRow<string, string>(app, BuildOptions.Checks.With(required).Name);
        }
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Apps))]
    public void Builds_as_strict_C89_and_prints_the_expected_output(string app, string optionsName)
    {
        BuildOptions options = BuildOptions.Parse(optionsName);
        CToolchain? toolchain = CToolchainLocator.Find(Compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{Compiler}' was not found on this machine.");

        // A copy of its own ("c89"): the other tests build the same program in their folders at the same time.
        string program = "Apps/" + app;
        CCompileResult compiled = TestEnvironment.Transpile(program, OutputMode, options, "c89");
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain!, new CBuildOptions { Standard = CStandard.C89 });
        Assert.True(built.Success, $"Building with {Compiler} as C89 failed:\n{built.Log}");
        Assert.Contains(toolchain!.Kind == CCompilerKind.Msvc ? " /Za " : " -std=c89 -pedantic-errors ", built.Log);
        TestEnvironment.AssertNoUninitializedRead(built);

        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);

        int expectedExitCode = TestEnvironment.ExpectedExitCode(program);
        Assert.Equal(TestEnvironment.ExpectedOutput(program, options), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.True(expectedExitCode == run.ExitCode, $"Exit code {run.ExitCode}, expected {expectedExitCode}.\nStandard error:\n{run.StandardError}");
    }
}

public sealed class ClangStrictC89AppTests : StrictC89AppTests
{
    protected override string Compiler => "clang";
}

public sealed class MsvcStrictC89AppTests : StrictC89AppTests
{
    protected override string Compiler => "msvc";
}

public sealed class GccStrictC89AppTests : StrictC89AppTests
{
    public static new bool InThisRun => TestEnvironment.GccInThisRun;
    protected override string Compiler => "gcc";
}

public sealed class ClangMultiFileStrictC89AppTests : StrictC89AppTests
{
    protected override string Compiler => "clang";
    protected override COutputMode OutputMode => COutputMode.MultipleFiles;
}

public sealed class MsvcMultiFileStrictC89AppTests : StrictC89AppTests
{
    protected override string Compiler => "msvc";
    protected override COutputMode OutputMode => COutputMode.MultipleFiles;
}

public sealed class GccMultiFileStrictC89AppTests : StrictC89AppTests
{
    public static new bool InThisRun => TestEnvironment.GccInThisRun;
    protected override string Compiler => "gcc";
    protected override COutputMode OutputMode => COutputMode.MultipleFiles;
}

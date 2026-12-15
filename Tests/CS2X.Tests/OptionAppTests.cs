using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// End-to-end tests of the build-wide options (--null-checks, --bounds-checks, --cast-checks,
/// --arithmetic-checks, --argument-checks, --checks, --stack-nulling): programs are transpiled with
/// an option combination, built with one C compiler and the garbage collector of the test run, run, and their output compared
/// with the expected output.
///
/// The programs are:
///   Tests/Apps/*       every test application, with each combination of BuildOptions.Matrix other
///                      than its own default, which AppTests covers. An application that fails a
///                      check on purpose lists the option of that check in required-options.txt,
///                      and that option is then part of every combination it is built with: without
///                      it the program would be undefined behaviour (see CheckAuditTests).
///   Tests/Options/*    programs written for these options, with every combination, the default included.
///
/// Expected output is expected.txt. A program that prints something else with an option on has
/// expected.&lt;option&gt;.txt as well (Options/StringEnd with bounds checks). The other options never
/// change what a program prints.
/// </summary>
public abstract class OptionAppTests
{
    protected abstract string Compiler { get; }

    /// <summary>True when the tests of the class are part of this test run (TheoryWhen): the tests of GCC are not on Windows.</summary>
    public static bool InThisRun => true;

    protected virtual COutputMode OutputMode => COutputMode.SingleFile;

    internal static IEnumerable<string> OptionPrograms()
    {
        foreach (string directory in Directory.GetDirectories(TestEnvironment.OptionsDirectory).OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
        {
            if (File.Exists(Path.Combine(directory, "expected.txt"))) yield return "Options/" + Path.GetFileName(directory);
        }
    }

    public static IEnumerable<TheoryDataRow<string, string>> Programs()
    {
        foreach (string app in TestEnvironment.AppNames())
        {
            string program = "Apps/" + app;
            foreach (BuildOptions options in TestEnvironment.Combinations(program).Skip(1))
            {
                yield return new TheoryDataRow<string, string>(program, options.Name);
            }
        }

        foreach (string program in OptionPrograms())
        {
            foreach (BuildOptions options in TestEnvironment.Combinations(program))
            {
                yield return new TheoryDataRow<string, string>(program, options.Name);
            }
        }
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Programs))]
    public void Runs_and_prints_the_expected_output(string program, string optionsName)
    {
        BuildOptions options = BuildOptions.Parse(optionsName);
        CToolchain? toolchain = CToolchainLocator.Find(Compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{Compiler}' was not found on this machine.");

        CCompileResult compiled = TestEnvironment.Transpile(program, OutputMode, options);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        // The C compiler gets the enabled options as macros too: the native runtime reads them.
        Assert.Equal(options.NullChecks, compiled.Emit!.Defines.Contains(CEmitter.NullChecksDefine));
        Assert.Equal(options.BoundsChecks, compiled.Emit.Defines.Contains(CEmitter.BoundsChecksDefine));
        Assert.Equal(options.CastChecks, compiled.Emit.Defines.Contains(CEmitter.CastChecksDefine));
        Assert.Equal(options.ArithmeticChecks, compiled.Emit.Defines.Contains(CEmitter.ArithmeticChecksDefine));
        Assert.Equal(options.ArgumentChecks, compiled.Emit.Defines.Contains(CEmitter.ArgumentChecksDefine));
        Assert.Equal(options.StackNulling, compiled.Emit.Defines.Contains(CEmitter.StackNullingDefine));

        CBuildResult built = CBuilder.Build(compiled.Emit, toolchain!);
        Assert.True(built.Success, $"Building with {Compiler} failed:\n{built.Log}");
        TestEnvironment.AssertNoUninitializedRead(built);

        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);

        int expectedExitCode = TestEnvironment.ExpectedExitCode(program);
        Assert.Equal(TestEnvironment.ExpectedOutput(program, options), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.True(expectedExitCode == run.ExitCode, $"Exit code {run.ExitCode}, expected {expectedExitCode}.\nStandard error:\n{run.StandardError}");
    }
}

public sealed class ClangOptionAppTests : OptionAppTests
{
    protected override string Compiler => "clang";
}

public sealed class MsvcOptionAppTests : OptionAppTests
{
    protected override string Compiler => "msvc";
}

public sealed class GccOptionAppTests : OptionAppTests
{
    public static new bool InThisRun => TestEnvironment.GccInThisRun;
    protected override string Compiler => "gcc";
}

public sealed class ClangMultiFileOptionAppTests : OptionAppTests
{
    protected override string Compiler => "clang";
    protected override COutputMode OutputMode => COutputMode.MultipleFiles;
}

public sealed class MsvcMultiFileOptionAppTests : OptionAppTests
{
    protected override string Compiler => "msvc";
    protected override COutputMode OutputMode => COutputMode.MultipleFiles;
}

public sealed class GccMultiFileOptionAppTests : OptionAppTests
{
    public static new bool InThisRun => TestEnvironment.GccInThisRun;
    protected override string Compiler => "gcc";
    protected override COutputMode OutputMode => COutputMode.MultipleFiles;
}

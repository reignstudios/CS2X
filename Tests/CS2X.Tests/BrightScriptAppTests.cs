using Xunit;

namespace CS2X.Tests;

/// <summary>
/// End-to-end tests of the BrightScript target: every application under Tests/Apps, the same
/// ones the other targets are tested with (but the one that only makes a collector work,
/// BrightScriptTestEnvironment.AppNames), is transpiled to BrightScript
/// ("cs2x --target brightscript"), run in brs-node, and its output and exit code compared with
/// the expected ones. The expected output is the one of the C target, except where the
/// BrightScript target differs from .NET and says so (expected.brightscript.txt,
/// BrightScriptTestEnvironment).
///
/// The build is the default one, without any run-time check, plus only the options the
/// application requires (TestEnvironment.RequiredOptions). BrightScriptOptionAppTests runs the
/// same applications with the other option combinations.
///
/// Without brs-node the tests report as skipped, never as passed. A test run with BoehmGC has
/// none of them (BrightScriptTestEnvironment.InThisRun).
/// </summary>
public sealed class BrightScriptAppTests
{
    /// <summary>True when the applications are run as BrightScript in this test run (TheoryWhen).</summary>
    public static bool InThisRun => BrightScriptTestEnvironment.InThisRun;

    public static IEnumerable<TheoryDataRow<string>> Apps()
    {
        foreach (string app in BrightScriptTestEnvironment.AppNames()) yield return new TheoryDataRow<string>(app);
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Apps))]
    public void Runs_and_prints_the_expected_output(string app)
    {
        string program = "Apps/" + app;
        BrightScriptTestEnvironment.AssertRuns(program, TestEnvironment.RequiredOptions(program));
    }
}

/// <summary>
/// The applications and the programs of Tests/Options on the BrightScript target with the
/// build-wide options (--null-checks, --bounds-checks, --cast-checks, --arithmetic-checks,
/// --argument-checks, --checks, --stack-nulling), as OptionAppTests runs them on the C target:
/// each application with every combination of BuildOptions.Matrix other than its own default,
/// each program of Tests/Options with every combination.
///
/// A check on the BrightScript target raises the same exception at the same point as on the C
/// target, so the expected output is the same file. (Options/LockMisuse asks who holds a lock,
/// which the target refuses: BrightScriptTargetTests.)
/// </summary>
public sealed class BrightScriptOptionAppTests
{
    /// <summary>True when the applications are run as BrightScript in this test run (TheoryWhen).</summary>
    public static bool InThisRun => BrightScriptTestEnvironment.InThisRun;

    public static IEnumerable<TheoryDataRow<string, string>> Programs()
    {
        foreach (string app in BrightScriptTestEnvironment.AppNames())
        {
            string program = "Apps/" + app;
            foreach (BuildOptions options in TestEnvironment.Combinations(program).Skip(1))
            {
                yield return new TheoryDataRow<string, string>(program, options.Name);
            }
        }

        foreach (string program in OptionAppTests.OptionPrograms())
        {
            if (BrightScriptTestEnvironment.IsRefused(program)) continue;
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
        BrightScriptTestEnvironment.AssertRuns(program, BuildOptions.Parse(optionsName));
    }
}

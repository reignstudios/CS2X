using Xunit;

namespace CS2X.Tests;

/// <summary>
/// End-to-end tests of the JavaScript target: every application under Tests/Apps, the same ones
/// the C target is tested with, is transpiled to JavaScript ("cs2x --compiler js"), run with
/// node.js, and its output and exit code compared with expected.txt and exitcode.txt. The
/// expected output is the one of the C target: a program prints the same on both.
///
/// The build is the default one, without any run-time check, plus only the options the
/// application requires (TestEnvironment.RequiredOptions). JSOptionAppTests runs the same
/// applications with the other option combinations.
///
/// Without node.js the tests report as skipped, never as passed. A test run with BoehmGC has
/// none of them (JSTestEnvironment.InThisRun).
/// </summary>
public sealed class JSAppTests
{
    /// <summary>True when the applications are run as JavaScript in this test run (TheoryWhen).</summary>
    public static bool InThisRun => JSTestEnvironment.InThisRun;

    public static IEnumerable<TheoryDataRow<string>> Apps()
    {
        foreach (string app in TestEnvironment.AllAppNames()) yield return new TheoryDataRow<string>(app);
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Apps))]
    public void Runs_and_prints_the_expected_output(string app)
    {
        JSTestEnvironment.SkipWithoutNode();
        string program = "Apps/" + app;
        JSTestEnvironment.AssertRuns(program, TestEnvironment.RequiredOptions(program));
    }

    /// <summary>A program for one engine runs in that engine: the applications as programs for node.js 4 and later.</summary>
    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Apps))]
    public void Runs_as_a_program_for_node(string app)
    {
        JSTestEnvironment.SkipWithoutNode();
        string program = "Apps/" + app;
        JSTestEnvironment.AssertRuns(program, TestEnvironment.RequiredOptions(program), "node-4");
    }
}

/// <summary>
/// The applications and the programs of Tests/Options on the JavaScript target with the
/// build-wide options (--null-checks, --bounds-checks, --cast-checks, --arithmetic-checks,
/// --argument-checks, --checks, --stack-nulling), as OptionAppTests runs them on the C target:
/// each application with every combination of BuildOptions.Matrix other than its own default,
/// each program of Tests/Options with every combination.
///
/// A check on the JavaScript target raises the same exception at the same point as on the C
/// target, so the expected output is the same file.
/// </summary>
public sealed class JSOptionAppTests
{
    /// <summary>True when the applications are run as JavaScript in this test run (TheoryWhen).</summary>
    public static bool InThisRun => JSTestEnvironment.InThisRun;

    /// <summary>
    /// Programs the JavaScript target does not run yet, and why. They are reported as skipped.
    /// </summary>
    private static readonly Dictionary<string, string> NotYet = new(StringComparer.Ordinal)
    {
        ["Options/LockMisuse"] = "Monitor and the events of System.Threading are not in the JavaScript core library yet."
    };

    public static IEnumerable<TheoryDataRow<string, string>> Programs()
    {
        foreach (string app in TestEnvironment.AllAppNames())
        {
            string program = "Apps/" + app;
            foreach (BuildOptions options in TestEnvironment.Combinations(program).Skip(1))
            {
                yield return new TheoryDataRow<string, string>(program, options.Name);
            }
        }

        foreach (string program in OptionAppTests.OptionPrograms())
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
        Assert.SkipWhen(NotYet.ContainsKey(program), NotYet.GetValueOrDefault(program) ?? "");
        JSTestEnvironment.SkipWithoutNode();
        JSTestEnvironment.AssertRuns(program, BuildOptions.Parse(optionsName));
    }
}

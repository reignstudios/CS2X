using Xunit;

namespace CS2X.Tests;

/// <summary>
/// End-to-end tests of the Java target: every application under Tests/Apps, the same ones the
/// C and JavaScript targets are tested with, is transpiled to Java ("cs2x --target java"),
/// built into a .jar with the Java compiler of the JDK, run with its Java virtual machine, and
/// its output and exit code compared with expected.txt and exitcode.txt. The expected output is
/// the one of the C target: a program prints the same on every target.
///
/// The build is the default one, without any run-time check, plus only the options the
/// application requires (TestEnvironment.RequiredOptions). JavaOptionAppTests runs the same
/// applications with the other option combinations.
///
/// Without a JDK the tests report as skipped, never as passed. A test run with BoehmGC has
/// none of them (JavaTestEnvironment.InThisRun).
/// </summary>
public sealed class JavaAppTests
{
    /// <summary>True when the applications are run as Java in this test run (TheoryWhen).</summary>
    public static bool InThisRun => JavaTestEnvironment.InThisRun;

    public static IEnumerable<TheoryDataRow<string>> Apps()
    {
        foreach (string app in TestEnvironment.AppNames()) yield return new TheoryDataRow<string>(app);
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Apps))]
    public void Runs_and_prints_the_expected_output(string app)
    {
        JavaTestEnvironment.SkipWithoutJdk();
        string program = "Apps/" + app;
        JavaTestEnvironment.AssertRuns(program, TestEnvironment.RequiredOptions(program));
    }
}

/// <summary>
/// The applications and the programs of Tests/Options on the Java target with the build-wide
/// options (--null-checks, --bounds-checks, --cast-checks, --arithmetic-checks,
/// --argument-checks, --checks, --stack-nulling), as OptionAppTests runs them on the C target:
/// each application with every combination of BuildOptions.Matrix other than its own default,
/// each program of Tests/Options with every combination.
///
/// A check on the Java target raises the same exception at the same point as on the C target,
/// so the expected output is the same file.
/// </summary>
public sealed class JavaOptionAppTests
{
    /// <summary>True when the applications are run as Java in this test run (TheoryWhen).</summary>
    public static bool InThisRun => JavaTestEnvironment.InThisRun;

    /// <summary>Programs the Java target does not run yet, and why. They are reported as skipped.</summary>
    private static readonly Dictionary<string, string> NotYet = new(StringComparer.Ordinal)
    {
    };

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
        JavaTestEnvironment.SkipWithoutJdk();
        JavaTestEnvironment.AssertRuns(program, BuildOptions.Parse(optionsName));
    }
}

/// <summary>
/// The test applications for threads on the Java target (Tests/Threads and Tests/ThreadOptions,
/// the ones ThreadAppTests runs on the C target, and the programs of Tests/Java that are about
/// threads): every thread of a program is a thread of Java. Each is built without checks and
/// with all of them, and prints what .NET prints (expected.txt).
///
/// A Java program always waits for a static constructor that another thread is running, so
/// the programs of Tests/ThreadOptions print what .NET prints without any option.
/// </summary>
public sealed class JavaThreadAppTests
{
    /// <summary>True when the applications are run as Java in this test run (TheoryWhen).</summary>
    public static bool InThisRun => JavaTestEnvironment.InThisRun;

    public static IEnumerable<TheoryDataRow<string, string>> Programs()
    {
        IEnumerable<string> programs = TestEnvironment.ThreadAppNames().Select(app => "Threads/" + app)
            .Concat(TestEnvironment.ThreadOptionNames().Select(app => "ThreadOptions/" + app))
            .Concat(new[] { "Java/ThreadPlaces", "Java/Locks" });
        foreach (string program in programs)
        {
            yield return new TheoryDataRow<string, string>(program, BuildOptions.Default.Name);
            yield return new TheoryDataRow<string, string>(program, BuildOptions.Checks.Name);
        }
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Programs))]
    public void Runs_and_prints_what_dotnet_prints(string program, string optionsName)
    {
        JavaTestEnvironment.SkipWithoutJdk();
        JavaTestEnvironment.AssertRuns(program, BuildOptions.Parse(optionsName));
    }
}

using Xunit;

namespace CS2X.Tests;

/// <summary>
/// End-to-end tests of the Python target: every application under Tests/Apps, the same ones
/// the C, JavaScript and Java targets are tested with, is transpiled to Python
/// ("cs2x --target python") for each of the two platforms, run with the Python of that
/// platform (Python 3 for python-3.4, Python 2.7 for python-2.7), and its output and exit code
/// compared with the expected ones. The expected output is the one of the C target, except
/// where the Python target differs from .NET and says so (expected.python.txt,
/// PythonTestEnvironment).
///
/// The build is the default one, without any run-time check, plus only the options the
/// application requires (TestEnvironment.RequiredOptions). PythonOptionAppTests runs the same
/// applications with the other option combinations.
///
/// Without the Python of a platform its tests report as skipped, never as passed. A test run
/// with BoehmGC has none of them (PythonTestEnvironment.InThisRun).
/// </summary>
public sealed class PythonAppTests
{
    /// <summary>True when the applications are run as Python in this test run (TheoryWhen).</summary>
    public static bool InThisRun => PythonTestEnvironment.InThisRun;

    public static IEnumerable<TheoryDataRow<string, string>> Apps()
    {
        foreach (string app in TestEnvironment.AppNames())
        {
            foreach (string platform in PythonTestEnvironment.PlatformNames) yield return new TheoryDataRow<string, string>(app, platform);
        }
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Apps))]
    public void Runs_and_prints_the_expected_output(string app, string platform)
    {
        string program = "Apps/" + app;
        PythonTestEnvironment.AssertRuns(program, TestEnvironment.RequiredOptions(program), platform);
    }
}

/// <summary>
/// The applications and the programs of Tests/Options on the Python target with the build-wide
/// options (--null-checks, --bounds-checks, --cast-checks, --arithmetic-checks,
/// --argument-checks, --checks, --stack-nulling), as OptionAppTests runs them on the C target:
/// each application with every combination of BuildOptions.Matrix other than its own default,
/// each program of Tests/Options with every combination, on both platforms.
///
/// A check on the Python target raises the same exception at the same point as on the C
/// target, so the expected output is the same file. Without the check the program has an error
/// of Python where the C target has undefined behaviour; where a test program shows it, the
/// Python target has its own expected output (Options/StringEnd).
/// </summary>
public sealed class PythonOptionAppTests
{
    /// <summary>True when the applications are run as Python in this test run (TheoryWhen).</summary>
    public static bool InThisRun => PythonTestEnvironment.InThisRun;

    public static IEnumerable<TheoryDataRow<string, string, string>> Programs()
    {
        foreach (string platform in PythonTestEnvironment.PlatformNames)
        {
            foreach (string app in TestEnvironment.AppNames())
            {
                string program = "Apps/" + app;
                foreach (BuildOptions options in TestEnvironment.Combinations(program).Skip(1))
                {
                    yield return new TheoryDataRow<string, string, string>(program, options.Name, platform);
                }
            }

            foreach (string program in OptionAppTests.OptionPrograms())
            {
                foreach (BuildOptions options in TestEnvironment.Combinations(program))
                {
                    yield return new TheoryDataRow<string, string, string>(program, options.Name, platform);
                }
            }
        }
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Programs))]
    public void Runs_and_prints_the_expected_output(string program, string optionsName, string platform)
    {
        PythonTestEnvironment.AssertRuns(program, BuildOptions.Parse(optionsName), platform);
    }
}

/// <summary>
/// The test applications for threads on the Python target (Tests/Threads and
/// Tests/ThreadOptions, the ones ThreadAppTests runs on the C target, and the programs of
/// Tests/Python that are about threads): every thread of a program is a thread of Python.
/// Each is built without checks and with all of them, for both platforms, and prints what .NET
/// prints (expected.txt).
///
/// The programs of Tests/ThreadOptions are the exception. As in a C program with real threads
/// and without --static-constructor-checks, code of a type that another thread runs while the
/// static constructor of the type still runs does not wait for it; the Python target has no
/// option that makes it wait. So they print expected.unchecked.txt, the file the C target has
/// for that build.
/// </summary>
public sealed class PythonThreadAppTests
{
    /// <summary>True when the applications are run as Python in this test run (TheoryWhen).</summary>
    public static bool InThisRun => PythonTestEnvironment.InThisRun;

    public static IEnumerable<TheoryDataRow<string, string, string>> Programs()
    {
        IEnumerable<string> programs = TestEnvironment.ThreadAppNames().Select(app => "Threads/" + app)
            .Concat(TestEnvironment.ThreadOptionNames().Select(app => "ThreadOptions/" + app))
            .Concat(new[] { "Python/ThreadPlaces", "Python/Locks" });
        foreach (string program in programs)
        {
            foreach (string platform in PythonTestEnvironment.PlatformNames)
            {
                yield return new TheoryDataRow<string, string, string>(program, BuildOptions.Default.Name, platform);
                yield return new TheoryDataRow<string, string, string>(program, BuildOptions.Checks.Name, platform);
            }
        }
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Programs))]
    public void Runs_and_prints_what_dotnet_prints(string program, string optionsName, string platform)
    {
        string? expectedName = program.StartsWith("ThreadOptions/", StringComparison.Ordinal) ? "expected.unchecked" : null;
        PythonTestEnvironment.AssertRuns(program, BuildOptions.Parse(optionsName), platform, expectedName);
    }
}

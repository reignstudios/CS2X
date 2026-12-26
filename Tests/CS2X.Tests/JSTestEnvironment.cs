using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using CS2X.Core.Platforms;
using CS2X.Emitter.JS;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// What the tests of the JavaScript target share: transpiling a test program to JavaScript once
/// per combination of options and platform, and running it with node.js.
///
/// node.js is found as "cs2x --compiler js --run" finds it (JSRunner.FindNode: the environment
/// variable CS2X_NODE, else node on PATH). Without it the tests that run a program report as
/// skipped, never as passed; the tests that only look at the generated JavaScript need none.
///
/// A JavaScript program has the collector of its engine, so a test run with BoehmGC
/// (CS2X_TEST_GC=boehm) has nothing to add: the tests that run the applications are not part
/// of it (InThisRun), as the ones of the hosted platforms are not.
/// </summary>
internal static class JSTestEnvironment
{
    private static readonly ConcurrentDictionary<string, Lazy<JSCompileResult>> Transpiled = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>True when the applications are run as JavaScript in this test run: in every run but the one with BoehmGC (TheoryWhen).</summary>
    public static bool InThisRun => TestEnvironment.HostedInThisRun;

    /// <summary>Where the JavaScript of the test programs is written: artifacts/tests/js.</summary>
    public static string ArtifactsDirectory => Path.Combine(TestEnvironment.ArtifactsDirectory, "js");

    /// <summary>The programs only the JavaScript target has tests for: one folder each under Tests/JS.</summary>
    public static string ProgramsDirectory => Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "JS");

    /// <summary>The one engine a program is built for alone, by the name of the engine and its version: "node-4" is what "cs2x --compiler js-node-4" names.</summary>
    public static JSEngine Engine(string name) => Assert.Single(JSEngine.All, engine => engine.Name == name);

    public static JSEmitterOptions Options(BuildOptions options, JSEngine? engine = null, bool debug = false)
    {
        return new JSEmitterOptions
        {
            Engine = engine,
            Debug = debug,
            NullChecks = options.NullChecks,
            BoundsChecks = options.BoundsChecks,
            CastChecks = options.CastChecks,
            ArithmeticChecks = options.ArithmeticChecks,
            ArgumentChecks = options.ArgumentChecks,
            StackNulling = options.StackNulling
        };
    }

    /// <summary>
    /// Transpiles a program ("Apps/Name", "Options/Name", "JS/Name") to JavaScript, once per
    /// combination of options, engine and debug: artifacts/tests/js/Arrays-bounds-checks-node-4.
    /// <paramref name="platform"/> is the one engine the program is for ("node-4", <see cref="Engine"/>), or null for a program for every engine.
    /// </summary>
    public static JSCompileResult Transpile(string program, BuildOptions options, string? platform = null, bool debug = false)
    {
        string directory = TestEnvironment.ProgramDirectory(program);
        string folder = Path.GetFileName(directory)
            + (options.IsDefault ? "" : "-" + options.Name)
            + (debug ? "-debug" : "")
            + (platform == null ? "" : "-" + platform);
        return Transpiled.GetOrAdd(folder, _ => new Lazy<JSCompileResult>(() =>
        {
            string output = Path.Combine(ArtifactsDirectory, folder);
            if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
            return JSCompiler.Compile(directory, output, Options(options, platform == null ? null : Engine(platform), debug));
        })).Value;
    }

    /// <summary>The generated JavaScript of a program that was transpiled, with "\n" line ends.</summary>
    public static string Script(JSCompileResult compiled)
    {
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(compiled.Emit!.ScriptFile));
    }

    /// <summary>The text of one generated function, from "function name(" to the "}" that ends it.</summary>
    public static string Function(string script, string name)
    {
        int start = script.IndexOf("\nfunction " + name + "(", StringComparison.Ordinal);
        Assert.True(start >= 0, $"The generated JavaScript has no function '{name}'.");
        int end = script.IndexOf("\n}\n", start, StringComparison.Ordinal);
        Assert.True(end > start, $"The function '{name}' does not end.");
        return script.Substring(start + 1, end + 2 - start);
    }

    /// <summary>The generated JavaScript without its comments and without what is inside string and regular expression literals.</summary>
    public static string Code(string script)
    {
        string text = Regex.Replace(script, @"/\*.*?\*/", " ", RegexOptions.Singleline);
        text = Regex.Replace(text, "\"(?:[^\"\\\\\\n]|\\\\.)*\"", "\"\"");
        return Regex.Replace(text, @"/(?:[^/\\\n ]|\\.)(?:[^/\\\n]|\\.)*/(?=[.,;) ])", "//");
    }

    public static void SkipWithoutNode()
    {
        Assert.SkipWhen(JSRunner.FindNode() == null, JSRunner.MissingNodeMessage());
    }

    /// <summary>Runs a transpiled program with node.js.</summary>
    public static ProcessResult Run(JSCompileResult compiled, params string[] arguments)
    {
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        ProcessResult run = JSRunner.Run(compiled.Emit!, arguments, TimeSpan.FromMinutes(2));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
        return run;
    }

    /// <summary>
    /// The whole program is one file, whatever the options are. Next to it is the page that
    /// loads it in a browser, unless the program is for node.js alone.
    /// </summary>
    public static void AssertFiles(JSEmitResult emit)
    {
        bool page = emit.Engine is not { Engine: JavaScriptEngine.Node };
        string[] expected = page ? new[] { emit.ProgramName + ".html", emit.ProgramName + ".js" } : new[] { emit.ProgramName + ".js" };
        Assert.Equal(expected, Directory.GetFiles(emit.OutputDirectory).Select(Path.GetFileName).OrderBy(name => name, StringComparer.Ordinal));
        Assert.Empty(Directory.GetDirectories(emit.OutputDirectory));
        Assert.Equal(Path.Combine(emit.OutputDirectory, emit.ProgramName + ".js"), emit.ScriptFile);
        Assert.Equal(page ? Path.Combine(emit.OutputDirectory, emit.ProgramName + ".html") : null, emit.PageFile);
    }

    /// <summary>
    /// The expected standard output of a program on the JavaScript target. A program prints the
    /// same on every target, so the file is expected.txt, or expected.&lt;option&gt;.txt with an
    /// option that changes the output. Where the JavaScript target differs from .NET (SPEC.md,
    /// "Numbers on each target": a uint, a byte or a short that leaves the range of its type),
    /// the folder of the program has expected.js.txt, which is used before expected.txt and
    /// after the file of an option.
    /// </summary>
    public static string ExpectedOutput(string program, BuildOptions options)
    {
        string directory = TestEnvironment.ProgramDirectory(program);
        string own = Path.Combine(directory, "expected.js.txt");
        bool ofOption = options.CheckArguments().Any(argument => File.Exists(Path.Combine(directory, "expected." + argument.TrimStart('-') + ".txt")));
        if (!ofOption && File.Exists(own)) return TestEnvironment.NormalizeNewlines(File.ReadAllText(own));
        return TestEnvironment.ExpectedOutput(program, options);
    }

    /// <summary>Runs a program and compares what it printed and its exit code with the expected output and exitcode.txt.</summary>
    public static void AssertRuns(string program, BuildOptions options, string? platform = null)
    {
        JSCompileResult compiled = Transpile(program, options, platform);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        AssertFiles(compiled.Emit!);

        ProcessResult run = Run(compiled);
        int expectedExitCode = TestEnvironment.ExpectedExitCode(program);
        Assert.Equal(ExpectedOutput(program, options), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.True(expectedExitCode == run.ExitCode, $"Exit code {run.ExitCode}, expected {expectedExitCode}.\nStandard error:\n{run.StandardError}");
    }
}

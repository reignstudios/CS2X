using System.Collections.Concurrent;
using CS2X.Core.Platforms;
using CS2X.Emitter.BrightScript;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// What the tests of the BrightScript target share: transpiling a test program to BrightScript
/// once per combination of options, and running it.
///
/// A program runs in brs-node, the BrightScript Simulation Engine, which simulates Roku OS on
/// node.js; Roku has no emulator that runs on a PC, and the tests have no Roku device. It is
/// found as "cs2x --target brightscript --run" finds it (BrightScriptRunner: the environment
/// variable CS2X_BRS, else brs-cli on PATH; node.js through CS2X_NODE, else PATH). Without it
/// the tests that run a program report as skipped, never as passed; the tests that only look
/// at the generated BrightScript need nothing.
///
/// Expected output. A program prints the same on every target, so the file is expected.txt, or
/// expected.&lt;option&gt;.txt with an option that changes the output. Where the BrightScript
/// target differs from .NET (DOCS.md, "Runtime differences from .NET", BrightScript), the
/// folder of the program has expected.brightscript.txt, which is used before expected.txt and
/// after the file of an option, and exitcode.brightscript.txt next to it.
///
/// A BrightScript program has the collector of the Roku device, so a test run with BoehmGC
/// (CS2X_TEST_GC=boehm) has nothing to add: the tests that run the applications are not part
/// of it (InThisRun), as the ones of the JavaScript, Java and Python targets are not.
/// </summary>
internal static class BrightScriptTestEnvironment
{
    private static readonly ConcurrentDictionary<string, Lazy<BrightScriptCompileResult>> Transpiled = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>True when the applications are run as BrightScript in this test run: in every run but the one with BoehmGC (TheoryWhen).</summary>
    public static bool InThisRun => TestEnvironment.HostedInThisRun;

    /// <summary>Where the BrightScript of the test programs is written: artifacts/tests/brightscript.</summary>
    public static string ArtifactsDirectory => Path.Combine(TestEnvironment.ArtifactsDirectory, "brightscript");

    /// <summary>The platform of a program that names none, which the tests build for unless they name another.</summary>
    public const string PlatformName = BrightScriptCompiler.DefaultPlatformName;

    /// <summary>The newest platform whose BrightScript has no "continue for" and no "continue while".</summary>
    public const string WithoutContinue = "roku-9.4";

    /// <summary>The newest platform whose BrightScript has no "try", "catch" and "throw" either: a program for it is built without them.</summary>
    public const string WithoutTryCatch = "roku-7.0";

    public static RokuPlatform Platform => Find(PlatformName);

    public static RokuPlatform Find(string platform) => Assert.IsType<RokuPlatform>(PlatformCatalog.Find(platform));

    public static BrightScriptEmitterOptions Options(BuildOptions options, Platform? platform = null, bool debug = false, bool noTryCatch = false)
    {
        return new BrightScriptEmitterOptions
        {
            Platform = platform,
            Debug = debug,
            NoTryCatch = noTryCatch,
            NullChecks = options.NullChecks,
            BoundsChecks = options.BoundsChecks,
            CastChecks = options.CastChecks,
            ArithmeticChecks = options.ArithmeticChecks,
            ArgumentChecks = options.ArgumentChecks,
            StackNulling = options.StackNulling
        };
    }

    private static string Folder(string program, BuildOptions options, bool debug, string platform, bool noTryCatch)
    {
        return Path.GetFileName(TestEnvironment.ProgramDirectory(program))
            + (options.IsDefault ? "" : "-" + options.Name)
            + (debug ? "-debug" : "")
            + (platform == PlatformName ? "" : "-" + platform)
            + (noTryCatch ? "-no-try-catch" : "");
    }

    /// <summary>
    /// Transpiles a program ("Apps/Name", "Options/Name") to BrightScript, once per combination
    /// of options, debug, platform and --no-try-catch: artifacts/tests/brightscript/Arrays-bounds-checks,
    /// artifacts/tests/brightscript/Arrays-roku-7.0.
    /// </summary>
    public static BrightScriptCompileResult Transpile(string program, BuildOptions options, bool debug = false, string platform = PlatformName, bool noTryCatch = false)
    {
        string folder = Folder(program, options, debug, platform, noTryCatch);
        return Transpiled.GetOrAdd(folder, _ => new Lazy<BrightScriptCompileResult>(() =>
        {
            string output = Path.Combine(ArtifactsDirectory, folder);
            if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
            return BrightScriptCompiler.Compile(TestEnvironment.ProgramDirectory(program), output, Options(options, Find(platform), debug, noTryCatch));
        })).Value;
    }

    public static void SkipWithoutSimulator()
    {
        Assert.SkipWhen(!BrightScriptRunner.CanRun, BrightScriptRunner.MissingMessage() ?? "");
    }

    /// <summary>Runs a transpiled program in brs-node.</summary>
    public static ProcessResult Run(BrightScriptCompileResult compiled, params string[] arguments)
    {
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        ProcessResult run = BrightScriptRunner.Run(compiled.Emit!, arguments, TimeSpan.FromMinutes(5));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
        return run;
    }

    /// <summary>The whole text of a transpiled program, with "\n" line ends.</summary>
    public static string Source(BrightScriptCompileResult compiled)
    {
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(compiled.Emit!.ScriptFile));
    }

    /// <summary>
    /// The part of a program that is made from its C#: everything below the line
    /// BrightScriptEmitter.ProgramMarker. Above it is the runtime, which is hand-written.
    /// </summary>
    public static string Program(BrightScriptCompileResult compiled)
    {
        string text = Source(compiled);
        int marker = text.IndexOf("\n" + BrightScriptEmitter.ProgramMarker + "\n", StringComparison.Ordinal);
        Assert.True(marker >= 0, "The program has no line '" + BrightScriptEmitter.ProgramMarker + "'.");
        Assert.Equal(marker, text.LastIndexOf("\n" + BrightScriptEmitter.ProgramMarker + "\n", StringComparison.Ordinal));
        return text.Substring(marker + BrightScriptEmitter.ProgramMarker.Length + 2);
    }

    /// <summary>
    /// The statements of BrightScript text, one for each line that has one, in lower case (the
    /// language does not tell upper case from lower case), without what stands in a string and
    /// without the comment of the line: what is left are the words of the language and the
    /// names of the program. A string holds no quote but a doubled one, which ends one string
    /// and begins the next here; nothing of either is kept.
    /// </summary>
    public static List<string> Statements(string text)
    {
        var statements = new List<string>();
        foreach (string line in text.Split('\n'))
        {
            var statement = new System.Text.StringBuilder();
            bool inString = false;
            foreach (char c in line)
            {
                if (c == '"') { inString = !inString; continue; }
                if (inString) continue;
                if (c == '\'') break;
                statement.Append(char.ToLowerInvariant(c));
            }
            Assert.False(inString, "A string that does not end: " + line);
            string trimmed = statement.ToString().Trim();
            if (trimmed.Length > 0 && !trimmed.StartsWith("rem ", StringComparison.Ordinal) && trimmed != "rem") statements.Add(trimmed);
        }
        return statements;
    }

    private static readonly System.Text.RegularExpressions.Regex Word = new("[a-z_][a-z0-9_]*", System.Text.RegularExpressions.RegexOptions.Compiled);

    /// <summary>
    /// The statements of a whole program, runtime included, that have one of the words as a word
    /// of its own: "try", "catch", "throw" and "continue" are reserved words of BrightScript,
    /// and CS2X gives no name of a program such a word, so a statement that has one uses it.
    /// The simulator has the whole language whatever the platform is, so this, and not a run,
    /// shows that a program for an older Roku OS has nothing that OS lacks.
    /// </summary>
    public static List<string> StatementsWith(BrightScriptCompileResult compiled, params string[] words)
    {
        return Statements(Source(compiled))
            .Where(statement => Word.Matches(statement).Any(word => words.Contains(word.Value)))
            .ToList();
    }

    /// <summary>The runtime part of a program: everything above the line BrightScriptEmitter.ProgramMarker.</summary>
    public static string Runtime(BrightScriptCompileResult compiled)
    {
        string text = Source(compiled);
        return text.Substring(0, text.Length - Program(compiled).Length);
    }

    /// <summary>
    /// What an emit writes: a channel. The manifest, the one source file "source/&lt;Project&gt;.brs",
    /// and the two as "&lt;Project&gt;.zip", which is what a Roku device takes; nothing else.
    /// </summary>
    public static void AssertFiles(BrightScriptEmitResult emit)
    {
        Assert.Equal(Path.Combine(emit.OutputDirectory, "source", emit.ProgramName + ".brs"), emit.ScriptFile);
        Assert.Equal(Path.Combine(emit.OutputDirectory, "manifest"), emit.ManifestFile);
        Assert.Equal(Path.Combine(emit.OutputDirectory, emit.ProgramName + ".zip"), emit.PackageFile);
        Assert.Equal(
            new[] { emit.ManifestFile, emit.PackageFile, emit.ScriptFile }.Order(StringComparer.Ordinal),
            Directory.GetFiles(emit.OutputDirectory, "*", SearchOption.AllDirectories).Order(StringComparer.Ordinal));
    }

    /// <summary>
    /// Applications of Tests/Apps that are not run on this target. Apps/GarbageCollection makes
    /// eight million objects and 48,000 large arrays to make a collector of the C target work:
    /// a BrightScript program has the collector of its device, and brs-node, which interprets
    /// BrightScript in JavaScript, did not finish the program in ten minutes. What the methods
    /// of GC do on this target is tested with BrightScript/GarbageCollector.
    /// </summary>
    private static readonly HashSet<string> NotForBrightScript = new(StringComparer.Ordinal) { "GarbageCollection" };

    /// <summary>The applications of Tests/Apps the BrightScript target runs.</summary>
    public static IEnumerable<string> AppNames() => TestEnvironment.AllAppNames().Where(app => !NotForBrightScript.Contains(app));

    /// <summary>
    /// Programs of Tests/Options the target refuses, because they ask who holds a lock
    /// (BrightScriptTargetTests has the refusal).
    /// </summary>
    public static bool IsRefused(string program) => program == "Options/LockMisuse";

    /// <summary>
    /// What brs-node cannot run, and why; null for everything else. Such a test is reported as
    /// skipped. Apps/ArrayResize makes a chain of 100,000 objects, each of which refers to the
    /// one before it, and lets go of 95,000 of them. With the null check or the bounds check an
    /// element is read through a local the check needs, which still holds the last object of
    /// the chain, so the 95,000 are let go of at once when that local is next assigned.
    /// brs-node frees an object and what it refers to by a call inside a call, and node.js has
    /// no stack for so many ("Maximum call stack size exceeded"; a chain of 20,000 is freed).
    /// Without those checks the objects are let go of one by one, and the program runs. What
    /// a Roku device does with such a chain is not known.
    /// </summary>
    public static string? SimulatorLimit(string program, BuildOptions options)
    {
        if (program == "Apps/ArrayResize" && (options.NullChecks || options.BoundsChecks))
        {
            return "brs-node cannot free a chain of 95,000 objects at once: node.js has no stack for it. Apps/ArrayResize runs without the null check and the bounds check.";
        }
        return null;
    }

    /// <summary>The file with the BrightScript target's own expected output of a program, or null: most programs have none.</summary>
    private static string? OwnExpected(string program)
    {
        string file = Path.Combine(TestEnvironment.ProgramDirectory(program), "expected.brightscript.txt");
        return File.Exists(file) ? file : null;
    }

    /// <summary>True when the output of the program with these options is the one of an option (expected.&lt;option&gt;.txt).</summary>
    private static bool HasOptionOutput(string program, BuildOptions options)
    {
        string directory = TestEnvironment.ProgramDirectory(program);
        return options.CheckArguments().Any(argument => File.Exists(Path.Combine(directory, "expected." + argument.TrimStart('-') + ".txt")));
    }

    /// <summary>The expected standard output of a program on the BrightScript target (see the summary of the class).</summary>
    public static string ExpectedOutput(string program, BuildOptions options)
    {
        if (!HasOptionOutput(program, options) && OwnExpected(program) is string own) return TestEnvironment.NormalizeNewlines(File.ReadAllText(own));
        return TestEnvironment.ExpectedOutput(program, options);
    }

    /// <summary>The expected exit code: exitcode.brightscript.txt where expected.brightscript.txt is the expected output, else exitcode.txt.</summary>
    public static int ExpectedExitCode(string program, BuildOptions options)
    {
        if (!HasOptionOutput(program, options) && OwnExpected(program) != null)
        {
            string file = Path.Combine(TestEnvironment.ProgramDirectory(program), "exitcode.brightscript.txt");
            if (File.Exists(file)) return int.Parse(File.ReadAllText(file).Trim());
        }
        return TestEnvironment.ExpectedExitCode(program);
    }

    /// <summary>Runs a program and compares what it printed and its exit code with the expected ones.</summary>
    public static ProcessResult AssertRuns(string program, BuildOptions options, bool debug = false, string platform = PlatformName)
    {
        BrightScriptCompileResult compiled = Transpile(program, options, debug, platform);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        Assert.Equal(platform, compiled.Emit!.Platform.Name);
        AssertFiles(compiled.Emit);

        SkipWithoutSimulator();
        Assert.SkipWhen(SimulatorLimit(program, options) != null, SimulatorLimit(program, options) ?? "");
        ProcessResult run = Run(compiled);
        int expectedExitCode = ExpectedExitCode(program, options);
        Assert.Equal(ExpectedOutput(program, options), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.True(expectedExitCode == run.ExitCode, $"Exit code {run.ExitCode}, expected {expectedExitCode}.\nStandard error:\n{run.StandardError}");
        return run;
    }
}

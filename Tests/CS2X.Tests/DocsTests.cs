using System.Text.RegularExpressions;
using CS2X.Core.Platforms;
using CS2X.Emitter.BrightScript;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using CS2X.Emitter.HLSL;
using CS2X.Emitter.Java;
using CS2X.Emitter.Python;
using CS2X.Emitter.JS;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// DOCS.md lists every command and argument of cs2x (AGENTS.md, "Build &amp; Tooling"). These tests
/// keep it, the text of "cs2x --help" and the code together: what the command line accepts is
/// read from the source of CS2X.CLI (the labels of the switch over the arguments), so an
/// argument that is added without a line in DOCS.md and in the help fails here, and so does a
/// line in DOCS.md for an argument that no longer exists. What an argument means is not
/// something a test can read; that is kept right by whoever changes it.
/// </summary>
public sealed class DocsTests
{
    private static string Docs => TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(TestEnvironment.RepositoryRoot, "DOCS.md")));

    private static string CommandLineSource => File.ReadAllText(Path.Combine(TestEnvironment.RepositoryRoot, "CS2X.CLI", "Program.cs"));

    /// <summary>The options of a build: every label of the switch over the arguments that starts with a dash, but "--" itself.</summary>
    private static IReadOnlyList<string> Options()
    {
        return Regex.Matches(CommandLineSource, "case \"(-[^\"]+)\":")
            .Select(match => match.Groups[1].Value)
            .Where(option => option != "--")
            .Distinct()
            .ToArray();
    }

    /// <summary>What is only read as the first argument: the commands, and the words for the help and the version.</summary>
    private static IReadOnlyList<string> FirstArguments()
    {
        return Regex.Matches(CommandLineSource, "args\\[0\\] (?:is|==) ((?:\"[^\"]+\"(?: or )?)+)")
            .SelectMany(match => Regex.Matches(match.Groups[1].Value, "\"([^\"]+)\"").Select(word => word.Groups[1].Value))
            .Distinct()
            .ToArray();
    }

    /// <summary>The name is in DOCS.md as code: after a backtick, and followed by the end of the code, a value or a kind.</summary>
    private static bool Documented(string docs, string name)
    {
        return Regex.IsMatch(docs, "`" + Regex.Escape(name) + "(?:`| <|=|\\[)");
    }

    [Fact]
    public void The_source_of_the_command_line_is_read_as_expected()
    {
        // The other tests are only worth something when these two lists are what the command line accepts.
        IReadOnlyList<string> options = Options();
        Assert.Contains("--target", options);
        Assert.Contains("-o", options);
        Assert.Contains("--thread-emulation=nested", options);
        Assert.True(options.Count >= 24, "Options found: " + string.Join(" ", options));
        Assert.Equal(
            new[] { "--help", "--version", "-h", "/?", "help", "platforms", "targets", "toolchains" },
            FirstArguments().OrderBy(word => word, StringComparer.Ordinal));

        // An option the switch does not have is refused, so the switch is the whole list.
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory("Apps/HelloWorld"), "--not-an-option");
        Assert.Equal(2, refused.ExitCode);
        Assert.Contains("cs2x: unknown option '--not-an-option'.", refused.Error);
    }

    [Fact]
    public void Every_command_and_option_the_command_line_accepts_is_in_DOCS_md_and_in_the_help()
    {
        string docs = Docs;
        TestEnvironment.CommandLineResult help = TestEnvironment.CommandLine("--help");
        Assert.Equal(0, help.ExitCode);

        var missing = new List<string>();
        foreach (string option in Options())
        {
            if (!Documented(docs, option)) missing.Add("DOCS.md: " + option);

            // The help names a kind of thread emulation inside "--thread-emulation[=stackful|nested]".
            string[] parts = option.Split('=');
            bool inHelp = Regex.IsMatch(help.Output, "(?:^|[ ,])" + Regex.Escape(parts[0]) + "(?:[ ,\\[\\n]|$)", RegexOptions.Multiline)
                && (parts.Length == 1 || help.Output.Contains(parts[1], StringComparison.Ordinal));
            if (!inHelp) missing.Add("cs2x --help: " + option);
        }
        foreach (string word in FirstArguments())
        {
            if (!docs.Contains("`" + word + "`", StringComparison.Ordinal) && !docs.Contains("`cs2x " + word + "`", StringComparison.Ordinal)) missing.Add("DOCS.md: " + word);
            if (!Regex.IsMatch(help.Output, "(?:^|[ ,(])" + Regex.Escape(word) + "(?:[ ,)\\n]|$)", RegexOptions.Multiline)) missing.Add("cs2x --help: " + word);
        }
        Assert.True(docs.Contains("[-- program arguments]", StringComparison.Ordinal), "DOCS.md does not say how arguments are passed to the program.");
        Assert.True(missing.Count == 0, "Not described:\n" + string.Join("\n", missing));
    }

    [Fact]
    public void DOCS_md_names_no_option_the_command_line_does_not_accept()
    {
        var accepted = new HashSet<string>(Options().Concat(FirstArguments()), StringComparer.Ordinal);
        string[] unknown = Regex.Matches(Docs, "`(--[a-z][a-z-]*(?:=[a-z]+)?)")
            .Select(match => match.Groups[1].Value)
            .Distinct()
            .Where(option => !accepted.Contains(option))
            .ToArray();
        Assert.True(unknown.Length == 0, "DOCS.md describes what the command line does not accept: " + string.Join(" ", unknown));
    }

    [Fact]
    public void DOCS_md_lists_the_targets_the_platforms_the_compilers_and_the_collectors()
    {
        string docs = Docs;
        var missing = new List<string>();
        IEnumerable<string> names = CS2X.CLI.Program.Targets.Select(target => target.Name)
            .Concat(PlatformCatalog.Names)
            .Concat(CToolchainLocator.KnownNames)
            .Concat(CToolchainLocator.HostedNames)
            .Concat(new[] { "all", "auto", JavaToolchain.CompilerName, "fxc", "dxc", CEmitter.PortableCollector, CEmitter.BoehmCollector, "stackful", "nested", "speed", "memory" });
        foreach (string name in names)
        {
            if (!docs.Contains("`" + name + "`", StringComparison.Ordinal)) missing.Add(name);
        }

        // The platforms are seven tables (native, hosted, JavaScript, Java, Python, Roku and HLSL): one row for each, and no row for a platform that does not exist.
        int start = docs.IndexOf("\n## Platforms\n", StringComparison.Ordinal);
        int end = docs.IndexOf("\n## Compilers\n", StringComparison.Ordinal);
        Assert.True(start >= 0 && end > start, "DOCS.md has no section \"Platforms\" before \"Compilers\".");
        string[] rows = Regex.Matches(docs.Substring(start, end - start), "^\\| `([a-z0-9.-]+)` \\|", RegexOptions.Multiline).Select(match => match.Groups[1].Value).ToArray();
        Assert.Equal(PlatformCatalog.Names, rows);
        Assert.True(missing.Count == 0, "Not in DOCS.md: " + string.Join(" ", missing));
    }

    [Fact]
    public void DOCS_md_lists_the_symbols_of_the_options_the_environment_variables_and_the_exit_codes()
    {
        string docs = Docs;
        var missing = new List<string>();

        // What C# code can test with #if.
        foreach (string symbol in CEmitter.BuildSymbols(null).Keys.Concat(JSEmitter.BuildSymbols(null).Keys).Concat(JavaEmitter.BuildSymbols(null).Keys).Concat(PythonEmitter.BuildSymbols(null).Keys).Concat(BrightScriptEmitter.BuildSymbols(null).Keys).Concat(HlslEmitter.BuildSymbols(null).Keys).Distinct())
        {
            if (!docs.Contains("`" + symbol + "`", StringComparison.Ordinal)) missing.Add(symbol);
        }
        Assert.Contains(JSCompiler.TargetSymbol, JSEmitter.BuildSymbols(null).Keys);
        Assert.Contains(JavaCompiler.TargetSymbol, JavaEmitter.BuildSymbols(null).Keys);
        Assert.Contains(PythonCompiler.TargetSymbol, PythonEmitter.BuildSymbols(null).Keys);
        Assert.Contains(BrightScriptCompiler.TargetSymbol, BrightScriptEmitter.BuildSymbols(null).Keys);
        Assert.Contains(HlslCompiler.TargetSymbol, HlslEmitter.BuildSymbols(null).Keys);
        Assert.Contains("CS2X_HLSL_4_0_OR_GREATER", HlslEmitter.BuildSymbols(null).Keys);

        // The environment variables of CS2X that the compiler reads (those of the system, such as PATH, are not its own).
        var variables = new SortedSet<string>(StringComparer.Ordinal) { JSRunner.NodeVariable, JavaToolchain.JdkVariable, PythonRunner.Python3Variable, PythonRunner.Python2Variable, BrightScriptRunner.NodeVariable, BrightScriptRunner.SimulatorVariable, HlslToolchain.FxcVariable, HlslToolchain.DxcVariable, HlslToolchain.LegacySdkVariable };
        IEnumerable<string> sources = new[] { "CS2X.Emitter.C", "CS2X.Emitter.JS", "CS2X.Emitter.Java", "CS2X.Emitter.Python", "CS2X.Emitter.BrightScript", "CS2X.Emitter.HLSL" }
            .SelectMany(emitter => Directory.GetFiles(Path.Combine(TestEnvironment.RepositoryRoot, emitter), "*.cs", SearchOption.AllDirectories));
        foreach (string file in sources)
        {
            if (file.Contains(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar, StringComparison.Ordinal)) continue;
            foreach (Match match in Regex.Matches(File.ReadAllText(file), "(?:GetEnvironmentVariable|Setting)\\(\"(CS2X_[A-Z0-9_]+)\"\\)")) variables.Add(match.Groups[1].Value);
        }
        Assert.Contains("CS2X_BDWGC", variables);
        Assert.Contains("CS2X_NACL_SDK", variables);
        foreach (string variable in variables)
        {
            if (!docs.Contains("`" + variable + "`", StringComparison.Ordinal)) missing.Add(variable);
        }
        Assert.True(missing.Count == 0, "Not in DOCS.md: " + string.Join(" ", missing));

        // The exit codes of the command line, and the one of a program on the wrong kind of processor.
        foreach (int code in new[] { 0, 1, 2, 3 }) Assert.Contains("\n| " + code + " | ", docs);
        Assert.Contains("exit code " + CPlatformSettings.WrongSystemExitCode, docs);

        // A JavaScript program in an engine it was not built for ends with the same code, and so does a Python program in the other Python.
        Assert.Equal(CPlatformSettings.WrongSystemExitCode, JSEmitter.WrongEngineExitCode);
        Assert.Equal(CPlatformSettings.WrongSystemExitCode, PythonEmitter.WrongPythonExitCode);
    }

    /// <summary>
    /// The BoehmGC source is fetched by one of two scripts, the PowerShell one and the same for
    /// a system without PowerShell. Both must fetch the same release: the same repository, the
    /// same tag and the same commit of that tag.
    /// </summary>
    [Fact]
    public void Both_scripts_that_fetch_BoehmGC_pin_the_same_release()
    {
        string folder = Path.Combine(TestEnvironment.RepositoryRoot, "ThirdParty");
        string powerShell = File.ReadAllText(Path.Combine(folder, "fetch-bdwgc.ps1"));
        string shell = File.ReadAllText(Path.Combine(folder, "fetch-bdwgc.sh"));
        foreach ((string inPowerShell, string inShell) in new[] { ("Repository", "repository"), ("Tag", "tag"), ("Commit", "commit") })
        {
            Match first = Regex.Match(powerShell, @"\[string\]\$" + inPowerShell + @" = '([^']+)'");
            // (A checkout on Windows may have the script with the line ends of Windows.)
            Match second = Regex.Match(shell, "(?m)^" + inShell + "='([^']+)'\\r?$");
            Assert.True(first.Success, inPowerShell + " is not in fetch-bdwgc.ps1.");
            Assert.True(second.Success, inShell + " is not in fetch-bdwgc.sh.");
            Assert.Equal(first.Groups[1].Value, second.Groups[1].Value);
        }
    }
}

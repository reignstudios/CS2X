using System.Text.RegularExpressions;
using CS2X.Core;
using CS2X.Core.Platforms;
using CS2X.Core.Targets;
using CS2X.Emitter.BrightScript;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using CS2X.Emitter.GLSL;
using CS2X.Emitter.Metal;
using CS2X.Emitter.HLSL;
using CS2X.Emitter.Java;
using CS2X.Emitter.Python;
using CS2X.Emitter.JS;
using CS2X.IntermediateSyntax.Loading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// DOCS.md lists every command and argument of cs2x (AGENTS.md, "Build &amp; Tooling"). These tests
/// keep it, the text of "cs2x --help" and the code together: what the command line accepts is
/// read from the source of CS2X.CLI (the labels of the switch over the arguments), so an
/// argument that is added without a line in DOCS.md and in the help fails here, and so does a
/// line in DOCS.md for an argument that no longer exists. What an argument means is not
/// something a test can read; that is kept right by whoever changes it.
///
/// SPEC.md lists every place where the CS2X language differs from C#. The tests of the last
/// part keep it and the rules together: every error an analyzer of any target or the compiler
/// can report for a program is named in SPEC.md, SPEC.md names no error that does not exist,
/// and a document that points to a section of another one names a section that is there.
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
        Assert.Contains("--compiler", options);
        Assert.Contains("--output-type", options);
        Assert.Contains("--output-library", options);
        Assert.Contains("--configuration", options);
        Assert.DoesNotContain("--source-only", options);
        Assert.Contains("--target", options); // the graphics API of a shader build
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
            // Every word that names a target as its compiler, and every word that carries the version of a language:
            // in the name of the compiler (javac-25, cpython-2.7) or in the architecture (hlsl-3.0).
            .Concat(CS2X.CLI.Program.Targets.SelectMany(target => target.Compilers))
            .Concat(CS2X.CLI.Program.Targets.Where(target => target.StandardIn != StandardPlace.None).SelectMany(target => target.Standards.Select(standard => target.WordOf(standard))))
            .Concat(CS2X.CLI.Program.Targets.SelectMany(target => target.GraphicsApis.Select(api => api.Name)))
            .Concat(new[] { BuildSelection.NoArchitectureName, "hlsl" })
            .Concat(new[] { "auto", JavaToolchain.CompilerName, "fxc", "dxc", CEmitter.PortableCollector, CEmitter.BoehmCollector, "stackful", "nested", "speed", "memory" });
        foreach (string name in names)
        {
            if (!docs.Contains("`" + name + "`", StringComparison.Ordinal)) missing.Add(name);
        }

        // The platforms are four tables (native, hosted, JavaScript and Roku): a row for each, and no row for a platform that does not exist.
        // The version of a language is no platform, so the versions of Java, Python and HLSL have no row there.
        // A name whose processors differ in what the table says has a row for each of them, one after the other.
        int start = docs.IndexOf("\n## Platforms\n", StringComparison.Ordinal);
        int end = docs.IndexOf("\n## Compilers\n", StringComparison.Ordinal);
        Assert.True(start >= 0 && end > start, "DOCS.md has no section \"Platforms\" before \"Compilers\".");
        string[] rows = Regex.Matches(docs.Substring(start, end - start), "^\\| `([a-z0-9.-]+)`(?: with `--arch [a-z0-9]+`)? \\|", RegexOptions.Multiline).Select(match => match.Groups[1].Value).ToArray();
        Assert.Equal(PlatformCatalog.Names, rows.Where((row, index) => index == 0 || rows[index - 1] != row));
        Assert.True(missing.Count == 0, "Not in DOCS.md: " + string.Join(" ", missing));
    }

    [Fact]
    public void DOCS_md_lists_the_symbols_of_the_options_the_environment_variables_and_the_exit_codes()
    {
        string docs = Docs;
        var missing = new List<string>();

        // What C# code can test with #if.
        foreach (string symbol in CEmitter.BuildSymbols(null).Keys.Concat(JSEmitter.BuildSymbols(null).Keys).Concat(JavaEmitter.BuildSymbols(null).Keys).Concat(PythonEmitter.BuildSymbols(null).Keys).Concat(BrightScriptEmitter.BuildSymbols(null).Keys).Concat(HlslEmitter.BuildSymbols(null).Keys).Concat(GlslSymbols()).Concat(MetalSymbols()).Distinct())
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
        var variables = new SortedSet<string>(StringComparer.Ordinal) { JSRunner.NodeVariable, JavaToolchain.JdkVariable, PythonRunner.Python3Variable, PythonRunner.Python2Variable, BrightScriptRunner.NodeVariable, BrightScriptRunner.SimulatorVariable, HlslToolchain.FxcVariable, HlslToolchain.DxcVariable, HlslToolchain.LegacySdkVariable, GlslToolchain.GlslcVariable, GlslToolchain.GlslangVariable, MetalToolchain.MetalVariable };
        IEnumerable<string> sources = new[] { "CS2X.Emitter.C", "CS2X.Emitter.JS", "CS2X.Emitter.Java", "CS2X.Emitter.Python", "CS2X.Emitter.BrightScript", "CS2X.Emitter.HLSL", "CS2X.Emitter.GLSL", "CS2X.Emitter.Metal" }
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

    /// <summary>The symbols of a GLSL build: those of every version, of both languages.</summary>
    private static IEnumerable<string> GlslSymbols()
    {
        foreach (GlslVersion version in GlslVersion.All)
        {
            foreach (string symbol in GlslEmitter.BuildSymbols(new GlslEmitterOptions { Version = version }).Keys) yield return symbol;
        }
    }

    /// <summary>The symbols of a Metal build: those of every version of the language.</summary>
    private static IEnumerable<string> MetalSymbols()
    {
        foreach (MetalVersion version in MetalVersion.All)
        {
            foreach (string symbol in MetalEmitter.BuildSymbols(new MetalEmitterOptions { Version = version }).Keys) yield return symbol;
        }
    }

    // ---- SPEC.md ---------------------------------------------------------------------------------

    private static string Spec => TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(TestEnvironment.RepositoryRoot, "SPEC.md")));

    private static string Agents => TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(TestEnvironment.RepositoryRoot, "AGENTS.md")));

    /// <summary>
    /// The errors of the language: every rule of the analyzers of every target (CS2X1xxx), and
    /// what the compiler reports when it reads a program (CS2X2001, CS2X2002). The errors of an
    /// emitter are not among them: they are about a platform or a build, not about C#.
    /// </summary>
    private static SortedSet<string> LanguageErrors()
    {
        var errors = new SortedSet<string>(StringComparer.Ordinal) { RoslynLoader.UnsupportedId, RoslynLoader.TypeClassId, FrontEnd.NullableReferenceId };
        var targets = new[] { CCompiler.Analyzers, CCompiler.MicroAnalyzers, JSCompiler.Analyzers, JavaCompiler.Analyzers, PythonCompiler.Analyzers, BrightScriptCompiler.Analyzers, HlslCompiler.Analyzers, GlslCompiler.Analyzers, MetalCompiler.Analyzers };
        foreach (Func<IEnumerable<DiagnosticAnalyzer>>? analyzers in targets)
        {
            Assert.NotNull(analyzers);
            foreach (DiagnosticAnalyzer analyzer in analyzers())
            {
                foreach (DiagnosticDescriptor rule in analyzer.SupportedDiagnostics) errors.Add(rule.Id);
            }
        }
        return errors;
    }

    /// <summary>The headings of a document, without the "#" before them.</summary>
    private static HashSet<string> Sections(string document)
    {
        return Regex.Matches(document, "(?m)^#{1,6} (.+)$").Select(match => match.Groups[1].Value).ToHashSet(StringComparer.Ordinal);
    }

    /// <summary>The section names in what a pattern finds: each name between double quotes in group 1 of a match.</summary>
    private static IReadOnlyList<string> Named(string document, string pattern)
    {
        return Regex.Matches(document, pattern)
            .SelectMany(match => Regex.Matches(match.Groups[1].Value, "\"([^\"\n]+)\"").Select(name => name.Groups[1].Value))
            .Distinct()
            .ToArray();
    }

    [Fact]
    public void The_errors_of_the_language_are_read_as_expected()
    {
        // The two tests below are only worth something when this list is what a program can be refused with.
        SortedSet<string> errors = LanguageErrors();
        Assert.Contains("CS2X1001", errors); // every target
        Assert.Contains("CS2X1028", errors);
        Assert.Contains("CS2X1029", errors);
        Assert.Contains("CS2X1039", errors);
        Assert.Contains("CS2X1040", errors); // every target but C
        Assert.Contains("CS2X1041", errors); // every target but C
        Assert.Contains("CS2X1058", errors); // HLSL
        Assert.Contains("CS2X1059", errors); // the Micro runtime of the C target
        Assert.Contains("CS2X1066", errors);
        Assert.Contains("CS2X2001", errors); // the compiler
        Assert.Contains("CS2X2002", errors);
        Assert.DoesNotContain("CS2X1010", errors); // retired
        Assert.All(errors, error => Assert.Matches("^CS2X[12][0-9]{3}$", error));
        Assert.True(errors.Count >= 47, $"Only {errors.Count} errors were found.");
    }

    [Fact]
    public void SPEC_md_names_every_error_of_the_language()
    {
        string spec = Spec;
        var missing = LanguageErrors().Where(error => !spec.Contains("`" + error + "`", StringComparison.Ordinal)).ToList();
        Assert.True(missing.Count == 0, "Not in SPEC.md: " + string.Join(", ", missing) + ". A rule of the language is described in SPEC.md, with its error.");
    }

    [Fact]
    public void SPEC_md_names_no_error_the_language_does_not_have()
    {
        SortedSet<string> errors = LanguageErrors();
        var unknown = Regex.Matches(Spec, "CS2X[12][0-9]{3}").Select(match => match.Value).Distinct().Where(error => !errors.Contains(error)).ToList();
        Assert.True(unknown.Count == 0, "In SPEC.md, and no analyzer and no compiler reports it: " + string.Join(", ", unknown));
    }

    [Fact]
    public void The_language_sections_are_in_SPEC_md_and_not_in_DOCS_md()
    {
        HashSet<string> spec = Sections(Spec);
        HashSet<string> docs = Sections(Docs);
        foreach (string section in new[]
        {
            "C# features that are refused", "Interfaces", "A value type is not an object", "A nullable value type", "Properties and indexers",
            "When a static constructor runs", "Numbers on each target", "Without the checks", "What a target cannot tell apart", "HLSL shaders", "GLSL shaders", "Metal shaders"
        })
        {
            Assert.Contains(section, spec);
            Assert.DoesNotContain(section, docs);
        }

        // DOCS.md keeps the tool and the core library.
        foreach (string section in new[] { "Commands", "Options", "Targets", "Platforms", "Compilers", "Exit codes", "`Array.Resize`", "Dictionaries and sets", "Vectors (C target)" })
        {
            Assert.Contains(section, docs);
            Assert.DoesNotContain(section, spec);
        }
    }

    [Fact]
    public void A_document_that_points_to_a_section_of_another_one_names_a_section_that_is_there()
    {
        HashSet<string> spec = Sections(Spec);
        HashSet<string> docs = Sections(Docs);

        // DOCS.md: "Numbers on each target" in `SPEC.md`, and `SPEC.md`: "one", "another".
        IReadOnlyList<string> fromDocs = Named(Docs, "(\"[^\"\n]+\") in `SPEC\\.md`")
            .Concat(Named(Docs, "`SPEC\\.md`: ((?:\"[^\"\n]+\"(?:, )?)+)"))
            .Concat(Named(Docs, "`SPEC\\.md` lists each under (\"[^\"\n]+\")"))
            .Distinct().ToArray();
        Assert.True(fromDocs.Count >= 6, "The pointers of DOCS.md to SPEC.md were not found.");
        Assert.All(fromDocs, section => Assert.Contains(section, spec));

        // SPEC.md: `DOCS.md` ("Collections", "Dictionaries and sets"), and `DOCS.md` has it under "Threads (BrightScript target)".
        IReadOnlyList<string> fromSpec = Named(Spec, "`DOCS\\.md` \\(((?:\"[^\"\n]+\"(?:, )?)+)")
            .Concat(Named(Spec, "`DOCS\\.md` has it under (\"[^\"\n]+\")"))
            .Distinct().ToArray();
        Assert.True(fromSpec.Count >= 6, "The pointers of SPEC.md to DOCS.md were not found.");
        Assert.All(fromSpec, section => Assert.Contains(section, docs));

        // DOCS.md: under "Options", for a section of its own, which a section that moved or was renamed no longer is.
        IReadOnlyList<string> own = Named(Docs, "under (\"[^\"\n]+\")").ToArray();
        Assert.True(own.Count >= 4, "The pointers of DOCS.md to its own sections were not found.");
        Assert.All(own, section => Assert.True(docs.Contains(section) || spec.Contains(section), "DOCS.md names the section \"" + section + "\", which no document has."));

        // AGENTS.md: `SPEC.md` ("Tuples"), and `SPEC.md`, "C# features that are refused".
        IReadOnlyList<string> fromAgents = Named(Agents, "`SPEC\\.md` \\((\"[^\"\n]+\")\\)")
            .Concat(Named(Agents, "`SPEC\\.md`, (\"[^\"\n]+\")"))
            .Concat(Named(Agents, "`SPEC\\.md` lists the differences \\((\"[^\"\n]+\")\\)"))
            .Distinct().ToArray();
        Assert.True(fromAgents.Count >= 6, "The pointers of AGENTS.md to SPEC.md were not found.");
        Assert.All(fromAgents, section => Assert.Contains(section, spec));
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

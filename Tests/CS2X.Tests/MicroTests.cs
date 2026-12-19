using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using CS2X.IntermediateSyntax;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The Micro runtime of the C target (CS2X.CoreLib.C.Micro, CS2X.Analyzer.C.Micro): a program
/// without a garbage collector, which frees its objects itself with GC.Free.
///
/// A program has the runtime by referencing its core library, so nothing here passes an option
/// for it. Tests/Micro holds its programs, one folder each with expected.txt (and exitcode.txt),
/// as Tests/Apps does. The expected output is written by hand: a program of this runtime does
/// not compile under .NET, which has no GC.Free. Each program prints how many objects are left
/// when it ends (GC.GetLiveObjectCount), so its expected output is also the test that it frees
/// what it makes.
///
/// The collector of the test run (CS2X_TEST_GC) has no part here: this runtime has none.
/// </summary>
internal static class MicroEnvironment
{
    public static string Directory => Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Micro");

    public static string CoreLibProject => Path.Combine(TestEnvironment.RepositoryRoot, "CS2X.CoreLib.C.Micro", "CS2X.CoreLib.C.Micro.csproj");

    /// <summary>The programs of Tests/Micro: the folders with an expected.txt.</summary>
    public static IEnumerable<string> AppNames()
    {
        return System.IO.Directory.GetDirectories(Directory)
            .Where(directory => File.Exists(Path.Combine(directory, "expected.txt")))
            .Select(directory => Path.GetFileName(directory)!)
            .OrderBy(name => name, StringComparer.Ordinal);
    }

    private static readonly ConcurrentDictionary<string, Lazy<CCompileResult>> Transpiled = new();

    /// <summary>Transpiles a program of Tests/Micro, once for each output mode and combination of options: artifacts/tests/Micro-Basics-multi.</summary>
    public static CCompileResult Transpile(string app, COutputMode mode, BuildOptions options)
    {
        string folder = "Micro-" + app + (mode == COutputMode.MultipleFiles ? "-multi" : "") + (options.IsDefault ? "" : "-" + options.Name);
        return Transpiled.GetOrAdd(folder, _ => new Lazy<CCompileResult>(() =>
        {
            string output = Path.Combine(TestEnvironment.ArtifactsDirectory, folder);
            System.IO.Directory.CreateDirectory(output);
            return CCompiler.Compile(Path.Combine(Directory, app), output, options.Apply(new CEmitterOptions { OutputMode = mode }));
        })).Value;
    }
}

/// <summary>Every program of Tests/Micro, built with one C compiler and run.</summary>
public abstract class MicroAppTests
{
    protected abstract string Compiler { get; }

    public static bool InThisRun => true;

    public static IEnumerable<TheoryDataRow<string, string, string>> Builds()
    {
        foreach (string app in MicroEnvironment.AppNames())
        {
            yield return new TheoryDataRow<string, string, string>(app, "single", BuildOptions.Default.Name);
            yield return new TheoryDataRow<string, string, string>(app, "multi", BuildOptions.Default.Name);
            yield return new TheoryDataRow<string, string, string>(app, "c89", BuildOptions.Default.Name);
            yield return new TheoryDataRow<string, string, string>(app, "single", BuildOptions.Everything.Name);
        }
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Builds))]
    public void Runs_prints_the_expected_output_and_frees_what_it_makes(string app, string form, string optionsName)
    {
        CToolchain? toolchain = CToolchainLocator.Find(Compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{Compiler}' was not found on this machine.");

        BuildOptions options = BuildOptions.Parse(optionsName);
        CCompileResult compiled = MicroEnvironment.Transpile(app, form == "multi" ? COutputMode.MultipleFiles : COutputMode.SingleFile, options);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain!, new CBuildOptions
        {
            Standard = form == "c89" ? CStandard.C89 : null,
            ExecutablePath = Path.Combine(compiled.Emit!.OutputDirectory, compiled.Emit.ProgramName + "-" + Compiler + (form == "c89" ? "-c89" : "") + (OperatingSystem.IsWindows() ? ".exe" : ""))
        });
        Assert.True(built.Success, $"Building with {Compiler} failed:\n{built.Log}");

        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);

        string directory = Path.Combine(MicroEnvironment.Directory, app);
        string expected = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "expected.txt")));
        string exitCodeFile = Path.Combine(directory, "exitcode.txt");
        int expectedExitCode = File.Exists(exitCodeFile) ? int.Parse(File.ReadAllText(exitCodeFile).Trim()) : 0;

        Assert.Equal(expected, TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.True(expectedExitCode == run.ExitCode, $"Exit code {run.ExitCode}, expected {expectedExitCode}.\nStandard error:\n{run.StandardError}");
    }
}

public sealed class ClangMicroAppTests : MicroAppTests
{
    protected override string Compiler => "clang";
}

public sealed class MsvcMicroAppTests : MicroAppTests
{
    protected override string Compiler => "msvc";
}

public sealed class GccMicroAppTests : MicroAppTests
{
    public static new bool InThisRun => TestEnvironment.GccInThisRun;
    protected override string Compiler => "gcc";
}

/// <summary>What makes a program a Micro program, what its C is, and what its analyzer refuses.</summary>
public sealed class MicroTests
{
    private static readonly Regex Expectation = new(@"//\s*expect:\s*(?<ids>[A-Z0-9 ,]+)\s*$", RegexOptions.Compiled);

    private static string DiagnosticsSource => Path.Combine(MicroEnvironment.Directory, "Diagnostics", "Ownership.cs");

    private static FrontEndResult LoadDiagnostics(bool micro)
    {
        ProjectInfo coreLib = ProjectLoader.Load(micro ? MicroEnvironment.CoreLibProject : TestEnvironment.CoreLibProject);
        ProjectInfo project = ProjectLoader.FromSources("Ownership", Path.GetDirectoryName(DiagnosticsSource)!, new[] { DiagnosticsSource }, new[] { coreLib });
        Assert.Equal(micro, CCompiler.IsMicro(project));
        return FrontEnd.Load(project, (micro ? CCompiler.MicroAnalyzers : CCompiler.Analyzers)?.Invoke());
    }

    [Fact]
    public void The_analyzer_refuses_every_object_the_program_could_not_free()
    {
        var expected = new SortedSet<string>(StringComparer.Ordinal);
        string[] lines = File.ReadAllLines(DiagnosticsSource);
        for (int i = 0; i < lines.Length; i++)
        {
            Match match = Expectation.Match(lines[i]);
            if (!match.Success) continue;
            foreach (string id in match.Groups["ids"].Value.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries)) expected.Add($"line {i + 1}: {id}");
        }
        Assert.Equal(16, expected.Count);

        FrontEndResult result = LoadDiagnostics(micro: true);
        Assert.Null(result.Program);
        var actual = new SortedSet<string>(result.Errors.Select(error => $"line {error.Line}: {error.Id}"), StringComparer.Ordinal);
        string reported = string.Join("\n", result.Errors.OrderBy(error => error.Line).Select(error => $"line {error.Line}: {error.Id}: {error.Message}"));
        Assert.True(expected.SetEquals(actual), $"Missing: {string.Join(", ", expected.Except(actual))}\nUnexpected: {string.Join(", ", actual.Except(expected))}\n{reported}");

        // Every rule of the runtime is in the file.
        foreach (string id in new[] { "CS2X1059", "CS2X1060", "CS2X1061", "CS2X1064", "CS2X1065", "CS2X1066" })
        {
            Assert.Contains(actual, line => line.EndsWith(id, StringComparison.Ordinal));
        }
    }

    [Fact]
    public void A_program_is_a_Micro_program_by_the_core_library_it_references()
    {
        ProjectInfo micro = ProjectLoader.Load(Path.Combine(MicroEnvironment.Directory, "Basics"));
        Assert.True(CCompiler.IsMicro(micro));
        Assert.Equal(CCompiler.MicroRuntime, micro.RuntimeOfProgram());

        ProjectInfo ordinary = ProjectLoader.Load(TestEnvironment.AppDirectory("Arrays"));
        Assert.False(CCompiler.IsMicro(ordinary));
        Assert.Null(ordinary.RuntimeOfProgram());
    }

    [Theory]
    [InlineData(COutputMode.SingleFile)]
    [InlineData(COutputMode.MultipleFiles)]
    public void Its_C_has_the_adapter_without_a_collector_and_nothing_of_one(COutputMode mode)
    {
        CCompileResult compiled = MicroEnvironment.Transpile("Basics", mode, BuildOptions.Default);
        Assert.True(compiled.Success, string.Join("\n", compiled.Diagnostics));
        CEmitResult emit = compiled.Emit!;

        Assert.Equal(CEmitter.NoCollector, emit.GarbageCollector);
        Assert.Contains("CS2X_GC_NONE", emit.Defines);
        Assert.DoesNotContain(emit.Defines, define => define.StartsWith("CS2X_GC_PORTABLE", StringComparison.Ordinal) || define.StartsWith("CS2X_GC_BOEHM", StringComparison.Ordinal));

        string all = string.Join("\n", emit.SourceFiles.Concat(emit.HeaderFiles).Select(File.ReadAllText));
        Assert.Contains("cs2x_gc_free(", all);
        Assert.Contains("free(object);", all); // cs2x_gc_none.c
        // Nothing of a collector: no table of where the references are, no roots, no shadow stack, no poll.
        Assert.DoesNotContain("cs2x_gc_add_roots", all);
        Assert.DoesNotContain("cs2x_shadow", all);
        Assert.DoesNotContain("cs2x_gc_portable", all);
        Assert.DoesNotContain("GC_MALLOC", all);
        Assert.DoesNotContain("const cs2x_uint32* references;", all);
        // Nothing is caught in this runtime, so nothing is unwound: no exception frame and no setjmp.
        Assert.DoesNotContain("jmp_buf", all);
        Assert.DoesNotContain("cs2x_try_top", all);
        Assert.DoesNotContain("setjmp(", all);
    }

    [Theory]
    [InlineData(COutputMode.SingleFile)]
    [InlineData(COutputMode.MultipleFiles)]
    public void What_an_expression_makes_and_gives_to_no_one_is_freed_after_it(COutputMode mode)
    {
        CCompileResult compiled = MicroEnvironment.Transpile("Temporaries", mode, BuildOptions.Default);
        Assert.True(compiled.Success, string.Join("\n", compiled.Diagnostics));
        string all = string.Join("\n", compiled.Emit!.SourceFiles.Concat(compiled.Emit.HeaderFiles).Select(File.ReadAllText));

        // "a + b + a": the string in the middle is held in a local and freed once the join is done.
        Assert.Matches(@"cs2x_string_concat\(lent\d+ = cs2x_string_concat\(a, b\), a\);\s+\w*FreeTemporary\(\(cs2x_object\*\)lent\d+\);", all);
        // A string literal has a type record of its own, by which GC.Free leaves it alone.
        Assert.Contains("CS2X_TYPE_CLASS | CS2X_TYPE_LITERAL", all);
        Assert.Contains("cs2x_object_free(", all);
    }

    [Fact]
    public void A_program_with_a_collector_has_no_temporaries_to_free()
    {
        FrontEndResult micro = FrontEnd.Load(ProjectLoader.Load(Path.Combine(MicroEnvironment.Directory, "Temporaries")), CCompiler.MicroAnalyzers?.Invoke());
        Assert.NotNull(micro.Program);
        Assert.True(IRTemporaryObjects.AreFreedByHand(micro.Program!));
        Assert.True(IRTemporaryObjects.Free(micro.Program!) > 40);

        // The core library of a program with a collector has no hook that frees an object, so
        // the same call changes nothing there, and no literal has a record of its own.
        FrontEndResult ordinary = FrontEnd.Load(ProjectLoader.Load(TestEnvironment.AppDirectory("Strings")), CCompiler.Analyzers?.Invoke());
        Assert.NotNull(ordinary.Program);
        Assert.False(IRTemporaryObjects.AreFreedByHand(ordinary.Program!));
        Assert.Equal(0, IRTemporaryObjects.Free(ordinary.Program!));

        string output = Path.Combine(TestEnvironment.ArtifactsDirectory, "Micro-ordinary-strings");
        CCompileResult compiled = CCompiler.Compile(TestEnvironment.AppDirectory("Strings"), output, new CEmitterOptions());
        Assert.True(compiled.Success, string.Join("\n", compiled.Diagnostics));
        string all = string.Join("\n", compiled.Emit!.SourceFiles.Select(File.ReadAllText));
        Assert.DoesNotContain("FreeTemporary", all);
        Assert.DoesNotContain("__vt_literal", all);
    }

    [Fact]
    public void BoehmGC_is_refused_for_a_Micro_program()
    {
        string output = Path.Combine(TestEnvironment.ArtifactsDirectory, "Micro-Basics-boehm");
        CCompileResult compiled = CCompiler.Compile(Path.Combine(MicroEnvironment.Directory, "Basics"), output, new CEmitterOptions { GarbageCollector = CEmitter.BoehmCollector });
        Assert.False(compiled.Success);
        CompilerDiagnostic error = Assert.Single(compiled.Diagnostics, diagnostic => diagnostic.IsError);
        Assert.Contains("Micro runtime", error.Message);
        Assert.Contains("--gc boehm", error.Message);
    }

    [Fact]
    public void A_program_of_the_C_core_library_is_checked_by_the_C_analyzer_alone()
    {
        // The same file against CS2X.CoreLib.C: none of the Micro rules is reported. (It does not
        // compile there, since that core library has no GC.Free and no [CS2X.ReturnsNew], and
        // those are errors of C#.)
        FrontEndResult result = LoadDiagnostics(micro: false);
        Assert.DoesNotContain(result.Errors, error => string.CompareOrdinal(error.Id, "CS2X1059") >= 0 && string.CompareOrdinal(error.Id, "CS2X1066") <= 0);
    }

    [Fact]
    public void The_command_line_builds_a_Micro_program_without_an_option()
    {
        string output = Path.Combine(TestEnvironment.ArtifactsDirectory, "Micro-Basics-cli");
        TestEnvironment.CommandLineResult result = TestEnvironment.CommandLine(Path.Combine(MicroEnvironment.Directory, "Basics"), "-o", output);
        Assert.True(result.ExitCode == 0, result.Error);
        Assert.Contains("#define CS2X_GC_NONE", File.ReadAllText(Path.Combine(output, "Basics.c")));
    }
}

using System.Text.RegularExpressions;
using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.BrightScript;
using CS2X.Emitter.C;
using CS2X.Emitter.Java;
using CS2X.Emitter.JS;
using CS2X.Emitter.Python;
using CS2X.IntermediateSyntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The methods a program exports when it is built as a library (AGENTS.md, "Libraries";
/// SPEC.md, "A program built as a library"): static methods with
/// [UnmanagedCallersOnly(EntryPoint = "name")], on every target but the shader targets. The
/// tests are about the attribute, the rules of its name, and what the loader makes of it;
/// they build nothing.
/// </summary>
public sealed class ExportTests
{
    private static readonly Regex Expectation = new(@"//\s*expect:\s*(?<ids>[A-Z0-9 ,]+)\s*$", RegexOptions.Compiled);

    public static IEnumerable<TheoryDataRow<string>> Targets()
    {
        foreach (string target in new[] { "C", "C.Micro", "JS", "Java", "Python", "BrightScript" }) yield return new TheoryDataRow<string>(target);
    }

    private static IEnumerable<DiagnosticAnalyzer>? Analyzers(string target)
    {
        return target switch
        {
            "C" => CCompiler.Analyzers?.Invoke(),
            "C.Micro" => CCompiler.MicroAnalyzers?.Invoke(),
            "JS" => JSCompiler.Analyzers?.Invoke(),
            "Java" => JavaCompiler.Analyzers?.Invoke(),
            "Python" => PythonCompiler.Analyzers?.Invoke(),
            _ => BrightScriptCompiler.Analyzers?.Invoke()
        };
    }

    private static ProjectInfo CoreLibrary(string target)
    {
        return ProjectLoader.Load(Path.Combine(TestEnvironment.RepositoryRoot, "CS2X.CoreLib." + target, "CS2X.CoreLib." + target + ".csproj"));
    }

    /// <summary>A source file of a test, written into a folder of its own.</summary>
    private static string Source(string folder, string name, string text)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "exports", TestEnvironment.PathName(folder));
        Directory.CreateDirectory(directory);
        string file = Path.Combine(directory, name + ".cs");
        File.WriteAllText(file, text);
        return file;
    }

    private static FrontEndResult Load(string target, string folder, string text, bool library)
    {
        string file = Source(folder + "-" + target, "Program", text);
        ProjectInfo project = ProjectLoader.FromSources("Program", Path.GetDirectoryName(file)!, new[] { file }, new[] { CoreLibrary(target) });
        return FrontEnd.Load(project, Analyzers(target), library: library);
    }

    private static IEnumerable<string> MethodNames(IRProgram program) => program.Types.SelectMany(type => type.Methods).Select(method => method.Name);

    [Theory]
    [MemberData(nameof(Targets))]
    public void Every_target_refuses_the_same_names(string target)
    {
        // Tests/Diagnostics/Exports.cs marks each line that must be reported, as DiagnosticTests reads it for C.
        string file = Path.Combine(TestEnvironment.DiagnosticsDirectory, "Exports.cs");
        var expected = new SortedSet<string>(StringComparer.Ordinal);
        string[] lines = File.ReadAllLines(file);
        for (int i = 0; i < lines.Length; i++)
        {
            Match match = Expectation.Match(lines[i]);
            if (!match.Success) continue;
            foreach (string id in match.Groups["ids"].Value.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries)) expected.Add($"line {i + 1}: {id}");
        }
        Assert.Equal(14, expected.Count);

        ProjectInfo project = ProjectLoader.FromSources("Exports", TestEnvironment.DiagnosticsDirectory, new[] { file }, new[] { CoreLibrary(target) });
        FrontEndResult result = FrontEnd.Load(project, Analyzers(target));
        Assert.Null(result.Program);
        var actual = new SortedSet<string>(result.Errors.Select(error => $"line {error.Line}: {error.Id}"), StringComparer.Ordinal);
        Assert.True(expected.SetEquals(actual),
            $"Missing: {string.Join(", ", expected.Except(actual))}\nUnexpected: {string.Join(", ", actual.Except(expected))}\n{string.Join("\n", result.Diagnostics)}");

        // What each of them says.
        string all = string.Join("\n", result.Errors);
        Assert.Contains("'' cannot be the name 'Exported.Empty()' is exported under (EntryPoint): the name is empty", all);
        Assert.Contains("'2fast' cannot be the name 'Exported.Digit()' is exported under (EntryPoint): a host calls the method by this name, so it is letters of ASCII, digits and '_' and does not begin with a digit", all);
        Assert.Contains("'CS2X_Main' cannot be the name 'Exported.Start()' is exported under (EntryPoint): it is a function every library has itself", all);
        Assert.Contains("'main' cannot be the name 'Exported.Lower()' is exported under (EntryPoint): it is the name the program of the host starts at", all);
        Assert.Contains("'Cs2X' cannot be the name 'Exported.AnyCase()' is exported under (EntryPoint): a name that begins with 'cs2x', in any case, is one of the runtime of the library", all);
        Assert.Contains("'GC_malloc' cannot be the name 'Exported.Collector()' is exported under (EntryPoint): a name that begins with 'GC_' is one of the garbage collector BoehmGC", all);
        Assert.Contains("'twice' cannot be the name 'Exported.First()' is exported under (EntryPoint): 'Other.Second()' is exported under the same name, and a host calls one method by a name", all);
        Assert.Contains("'twice' cannot be the name 'Other.Second()' is exported under (EntryPoint): 'Exported.First()' is exported under the same name, and a host calls one method by a name", all);
        Assert.Contains("The local function 'Local' cannot be exported (EntryPoint): a method the program of a host calls is a static method of a class or a struct", all);
    }

    private const string Refused = @"using System.Runtime.InteropServices;

public struct Named { public string Name; }

public class Holder<T>
{
    [UnmanagedCallersOnly(EntryPoint = ""in_generic"")]
    public static int InGeneric(int a) { return a; }
}

public class Thing
{
    [UnmanagedCallersOnly(EntryPoint = ""instance"")]
    public int Instance(int a) { return a; }
}

public static class Program
{
    [UnmanagedCallersOnly(EntryPoint = ""add"")]
    public static int Add(int a, int b) { return a + b; }

    [UnmanagedCallersOnly(EntryPoint = ""text"")]
    public static int Text(string text) { return 1; }

    [UnmanagedCallersOnly(EntryPoint = ""array"")]
    public static int Array(int[] items) { return 1; }

    [UnmanagedCallersOnly(EntryPoint = ""result"")]
    public static object Result() { return null; }

    [UnmanagedCallersOnly(EntryPoint = ""by_reference"")]
    public static int ByReference(ref int value) { return 1; }

    [UnmanagedCallersOnly(EntryPoint = ""named"")]
    public static int WithReference(Named named) { return 1; }

    [UnmanagedCallersOnly(EntryPoint = ""generic"")]
    public static int Generic<T>(int a) { return a; }

    public static int Main() { return Add(1, 2); }
}
";

    [Theory]
    [MemberData(nameof(Targets))]
    public void The_Csharp_compiler_refuses_what_a_host_cannot_pass_and_a_call_from_Csharp(string target)
    {
        // The attribute of each core library is the one the C# compiler knows by its name, so these are its own errors.
        FrontEndResult result = Load(target, "refused", Refused, library: true);
        Assert.Null(result.Program);
        string[] lines = Refused.Replace("\r\n", "\n").Split('\n');
        int Line(string text) => Array.FindIndex(lines, line => line.Contains(text, StringComparison.Ordinal)) + 1;
        var expected = new SortedSet<string>(StringComparer.Ordinal)
        {
            $"line {Line("\"in_generic\"")}: CS8895", // of a generic type
            $"line {Line("\"instance\"")}: CS8896", // not static
            $"line {Line("Text(string text)")}: CS8894", // a string
            $"line {Line("Array(int[] items)")}: CS8894", // an array
            $"line {Line("object Result()")}: CS8894", // an object, as the result
            $"line {Line("ByReference(ref int value)")}: CS8977", // by reference
            $"line {Line("WithReference(Named named)")}: CS8894", // a struct with a reference in it
            $"line {Line("\"generic\"")}: CS8895", // generic
            $"line {Line("return Add(1, 2)")}: CS8901" // called from C#
        };
        Assert.Equal(expected, new SortedSet<string>(result.Errors.Select(error => $"line {error.Line}: {error.Id}"), StringComparer.Ordinal));
    }

    private const string Library = @"using System;
using System.Runtime.InteropServices;

public struct Point { public int X, Y; }

public enum Color { Red, Green }

public static class Exported
{
    private static int counter;

    private static int OnlyFromAnExport(int value) { counter += value; return counter; }

    [UnmanagedCallersOnly(EntryPoint = ""count_up"")]
    public static int CountUp(int by) { return OnlyFromAnExport(by); }

    [UnmanagedCallersOnly(EntryPoint = ""mirror"")]
    public static Point Mirror(Point point, Color color, bool flip, char mark, double scale, long more)
    {
        Point result = new Point();
        result.X = flip ? -point.X : point.X;
        result.Y = point.Y;
        return result;
    }

    [UnmanagedCallersOnly]
    public static void WithoutAName() { }
}

public static class Program
{
    [UnmanagedCallersOnly(EntryPoint = ""Stop"")]
    public static void AskedToStop() { }

    public static int Main()
    {
        // A program asks whether its host wants it to end; in an executable the answer is always no.
        while (!Environment.HasShutdownStarted) return 3;
        return 0;
    }
}
";

    [Theory]
    [MemberData(nameof(Targets))]
    public void A_library_has_its_exported_methods_and_an_executable_has_none(string target)
    {
        FrontEndResult library = Load(target, "library", Library, library: true);
        Assert.True(library.Program != null, string.Join("\n", library.Diagnostics));
        IRProgram program = library.Program!;

        // In the order of the source, under the names the program wrote, and only the methods with a name.
        Assert.Equal(new[] { "count_up", "mirror", "Stop" }, program.Exports.Select(export => export.Name));
        Assert.Equal(new[] { "CountUp", "Mirror", "AskedToStop" }, program.Exports.Select(export => export.Method.Name));
        Assert.All(program.Exports, export => Assert.True(export.Method.IsStatic));
        Assert.All(program.Exports, export => Assert.NotNull(export.Location));
        Assert.Equal(new[] { "Point", "Color", "Boolean", "Char", "Double", "Int64" }, program.Exports[1].Method.Parameters.Select(parameter => parameter.Type.Name));
        Assert.Equal("Point", program.Exports[1].Method.ReturnType.Name);

        // An exported method is a root: what only it reaches is part of the program. Main still is its start.
        Assert.NotNull(program.EntryPoint);
        Assert.Contains("OnlyFromAnExport", MethodNames(program));
        Assert.DoesNotContain("WithoutAName", MethodNames(program));

        // The same program as an executable: nothing calls those methods, so they are not there.
        FrontEndResult executable = Load(target, "executable", Library, library: false);
        Assert.True(executable.Program != null, string.Join("\n", executable.Diagnostics));
        Assert.Empty(executable.Program!.Exports);
        Assert.DoesNotContain("CountUp", MethodNames(executable.Program));
        Assert.DoesNotContain("OnlyFromAnExport", MethodNames(executable.Program));
    }

    [Fact]
    public void A_name_is_the_name_of_one_method_of_the_whole_program()
    {
        // Each project is right by itself, so no analyzer sees it: the loader does, which has the whole program.
        string shared = Source("two-projects", "Shared", @"using System.Runtime.InteropServices;

public static class Shared
{
    [UnmanagedCallersOnly(EntryPoint = ""version"")]
    public static int Version() { return 1; }

    [UnmanagedCallersOnly(EntryPoint = ""of_the_library"")]
    public static int OfTheLibrary() { return 2; }
}
");
        string main = Source("two-projects", "Program", @"using System.Runtime.InteropServices;

public static class Program
{
    [UnmanagedCallersOnly(EntryPoint = ""version"")]
    public static int Version() { return 2; }

    public static void Main() { }
}
");
        ProjectInfo coreLib = CoreLibrary("C");
        ProjectInfo library = ProjectLoader.FromSources("Shared", Path.GetDirectoryName(shared)!, new[] { shared }, new[] { coreLib }, isExecutable: false);
        ProjectInfo project = ProjectLoader.FromSources("Program", Path.GetDirectoryName(main)!, new[] { main }, new[] { coreLib, library });

        FrontEndResult result = FrontEnd.Load(project, CCompiler.Analyzers?.Invoke(), library: true);
        Assert.Null(result.Program);
        CompilerDiagnostic error = Assert.Single(result.Errors);
        Assert.Equal("CS2X2001", error.Id);
        Assert.Equal(5, error.Line);
        Assert.Contains("'Program.Version()' and 'Shared.Version()' are both exported under the name 'version' (EntryPoint): a host calls one method by a name.", error.Message);

        // As an executable nothing is exported, and the program is right.
        Assert.NotNull(FrontEnd.Load(project, CCompiler.Analyzers?.Invoke()).Program);

        // Without the second "version" the exports of a referenced project are part of the library, before those of the program.
        File.WriteAllText(main, File.ReadAllText(main).Replace("\"version\"", "\"version_of_the_program\""));
        FrontEndResult loaded = FrontEnd.Load(project, CCompiler.Analyzers?.Invoke(), library: true);
        Assert.True(loaded.Program != null, string.Join("\n", loaded.Diagnostics));
        Assert.Equal(new[] { "version", "of_the_library", "version_of_the_program" }, loaded.Program!.Exports.Select(export => export.Name));
    }
}

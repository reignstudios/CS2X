using System.Text.RegularExpressions;
using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.BrightScript;
using CS2X.Emitter.C;
using CS2X.Emitter.Java;
using CS2X.Emitter.JS;
using CS2X.Emitter.Python;
using Microsoft.CodeAnalysis.Diagnostics;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// <c>sizeof</c> of a primitive type is a constant of C#, the same number on every target, and
/// is part of the subset. Every other <c>sizeof</c> is refused (CS2X1011; SPEC.md, "C# features
/// that are refused"): of a struct or a pointer, which is unsafe code in C#, and of an enum.
///
/// Tests/Apps/SizeOf is the program every target runs against the output of .NET, and
/// Tests/Diagnostics/SizeOf.cs has what is refused next to what is allowed. The rule is one of
/// the subset, so every target refuses the same lines and accepts the same program.
/// </summary>
public sealed class SizeOfTests
{
    private static readonly Regex Expectation = new(@"//\s*expect:\s*(?<ids>[A-Z0-9 ,]+)\s*$", RegexOptions.Compiled);

    public static IEnumerable<TheoryDataRow<string>> Targets()
    {
        foreach (string target in new[] { "C", "JS", "Java", "Python", "BrightScript" }) yield return new TheoryDataRow<string>(target);
    }

    private static IEnumerable<DiagnosticAnalyzer>? Analyzers(string target)
    {
        return target switch
        {
            "C" => CCompiler.Analyzers?.Invoke(),
            "JS" => JSCompiler.Analyzers?.Invoke(),
            "Java" => JavaCompiler.Analyzers?.Invoke(),
            "Python" => PythonCompiler.Analyzers?.Invoke(),
            _ => BrightScriptCompiler.Analyzers?.Invoke()
        };
    }

    private static FrontEndResult Load(string target, string directory, string file)
    {
        ProjectInfo coreLib = ProjectLoader.Load(Path.Combine(TestEnvironment.RepositoryRoot, "CS2X.CoreLib." + target, "CS2X.CoreLib." + target + ".csproj"));
        ProjectInfo project = ProjectLoader.FromSources("SizeOf", directory, new[] { Path.Combine(directory, file) }, new[] { coreLib });
        project.AllowUnsafe = true;
        return FrontEnd.Load(project, Analyzers(target));
    }

    private static string Reported(FrontEndResult result)
    {
        return string.Join("\n", result.Errors.OrderBy(error => error.Line).Select(error => $"line {error.Line}: {error.Id}: {error.Message}"));
    }

    [Theory]
    [MemberData(nameof(Targets))]
    public void Every_target_accepts_the_size_of_a_primitive(string target)
    {
        FrontEndResult result = Load(target, TestEnvironment.AppDirectory("SizeOf"), "Program.cs");
        Assert.True(!result.Errors.Any(), Reported(result));
        Assert.NotNull(result.Program);
    }

    [Theory]
    [MemberData(nameof(Targets))]
    public void Every_target_refuses_every_other_size(string target)
    {
        string source = Path.Combine(TestEnvironment.DiagnosticsDirectory, "SizeOf.cs");
        var expected = new SortedSet<string>(StringComparer.Ordinal);
        string[] lines = File.ReadAllLines(source);
        for (int i = 0; i < lines.Length; i++)
        {
            Match match = Expectation.Match(lines[i]);
            if (!match.Success) continue;
            foreach (string id in match.Groups["ids"].Value.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries)) expected.Add($"line {i + 1}: {id}");
        }
        Assert.Equal(6, expected.Count);

        FrontEndResult result = Load(target, TestEnvironment.DiagnosticsDirectory, "SizeOf.cs");
        Assert.Null(result.Program);
        var actual = new SortedSet<string>(result.Errors.Select(error => $"line {error.Line}: {error.Id}"), StringComparer.Ordinal);
        Assert.True(expected.SetEquals(actual), $"Missing: {string.Join(", ", expected.Except(actual))}\nUnexpected: {string.Join(", ", actual.Except(expected))}\n{Reported(result)}");

        // The line that is refused says which sizeof it is about, and no line with only primitives is named.
        Assert.All(result.Errors, error => Assert.Contains("sizeof of a type that is not a primitive", error.Message));
    }
}

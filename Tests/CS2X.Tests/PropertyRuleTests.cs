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
/// A property is a field or it is methods (SPEC.md, "Properties and indexers"): its accessors
/// have no body, and a read or a write of it is one of the field, or they all have bodies and
/// are methods. Tests/Diagnostics/Properties.cs holds what is neither, next to every form that
/// is allowed:
///
/// - a property with a body and the hidden field of C# 14 (the <c>field</c> keyword, or one
///   accessor with a body and one without). CS2X took it for a field and never ran the bodies;
/// - a property without bodies that is <c>virtual</c> or an <c>override</c>: a field cannot be
///   overridden.
///
/// The rules are those of the subset, so every target refuses the same lines. HLSL has no
/// classes; its part is Tests/Shaders/Diagnostics/Classes.
/// </summary>
public sealed class PropertyRuleTests
{
    private static readonly Regex Expectation = new(@"//\s*expect:\s*(?<ids>[A-Z0-9 ,]+)\s*$", RegexOptions.Compiled);
    private static readonly string Source = Path.Combine(TestEnvironment.DiagnosticsDirectory, "Properties.cs");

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

    private static FrontEndResult Load(string target, bool withAnalyzers)
    {
        ProjectInfo coreLib = ProjectLoader.Load(Path.Combine(TestEnvironment.RepositoryRoot, "CS2X.CoreLib." + target, "CS2X.CoreLib." + target + ".csproj"));
        ProjectInfo project = ProjectLoader.FromSources("Properties", TestEnvironment.DiagnosticsDirectory, new[] { Source }, new[] { coreLib });
        return FrontEnd.Load(project, withAnalyzers ? Analyzers(target) : null);
    }

    private static string Reported(FrontEndResult result)
    {
        return string.Join("\n", result.Errors.OrderBy(error => error.Line).Select(error => $"line {error.Line}: {error.Id}: {error.Message}"));
    }

    [Theory]
    [MemberData(nameof(Targets))]
    public void Every_target_refuses_the_same_properties(string target)
    {
        var expected = new SortedSet<string>(StringComparer.Ordinal);
        string[] lines = File.ReadAllLines(Source);
        for (int i = 0; i < lines.Length; i++)
        {
            Match match = Expectation.Match(lines[i]);
            if (!match.Success) continue;
            foreach (string id in match.Groups["ids"].Value.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries)) expected.Add($"line {i + 1}: {id}");
        }
        Assert.Equal(12, expected.Count);

        FrontEndResult result = Load(target, withAnalyzers: true);
        Assert.Null(result.Program);
        var actual = new SortedSet<string>(result.Errors.Select(error => $"line {error.Line}: {error.Id}"), StringComparer.Ordinal);
        Assert.True(expected.SetEquals(actual), $"Missing: {string.Join(", ", expected.Except(actual))}\nUnexpected: {string.Join(", ", actual.Except(expected))}\n{Reported(result)}");
    }

    [Theory]
    [MemberData(nameof(Targets))]
    public void The_error_names_the_property_and_says_what_it_is(string target)
    {
        string reported = Reported(Load(target, withAnalyzers: true));

        Assert.Contains(
            "CS2X1028: Property 'Doubled' uses the 'field' keyword: C# gives such a property a hidden field, which CS2X does not have. " +
            "The accessors of a property all have bodies and are methods, or none has and the property is a field; keep the value in a field the type declares",
            reported);
        Assert.Contains("CS2X1028: Property 'Lazy' uses the 'field' keyword: ", reported);
        Assert.Contains("CS2X1028: Property 'Logged' has one accessor with a body and one without: ", reported);
        Assert.Contains("CS2X1028: Property 'Level' has one accessor with a body and one without: ", reported);

        Assert.Contains(
            "CS2X1029: Property 'Area' cannot be 'virtual': its accessors have no body, so it is a field in CS2X, and a field cannot be overridden; " +
            "give the accessors bodies, or write a virtual method",
            reported);
        Assert.Contains("CS2X1029: Property 'Width' cannot be 'override': ", reported);
        Assert.Contains("CS2X1029: Property 'Sides' cannot be 'override': ", reported);
        Assert.DoesNotContain("A method without a body", reported);
    }

    /// <summary>
    /// The analyzers are what a build runs first, and a caller can leave them out
    /// (<see cref="FrontEnd.Load(ProjectInfo, IEnumerable{DiagnosticAnalyzer}?, IReadOnlyDictionary{string, bool}?, CS2X.IntermediateSyntax.IRRoots?)"/>).
    /// The loader then refuses the same properties itself: none is read as a field with its bodies dropped.
    /// </summary>
    [Theory]
    [MemberData(nameof(Targets))]
    public void Without_the_analyzers_the_loader_refuses_them(string target)
    {
        FrontEndResult result = Load(target, withAnalyzers: false);
        Assert.Null(result.Program);
        Assert.All(result.Errors, error => Assert.Equal("CS2X2001", error.Id));
        string reported = Reported(result);

        foreach (string property in new[] { "Counter.Doubled", "Counter.Plus", "Counter.Kept", "Counter.Lazy", "Counter.Logged", "Counter.Level" })
        {
            Assert.Contains($"CS2X2001: Property '{property}' has an accessor with a body and the hidden field C# gives such a property", reported);
        }
        Assert.Contains("CS2X2001: Property 'Shape.Area' cannot be 'virtual': its accessors have no body, so it is a field in CS2X, and a field cannot be overridden. Give the accessors bodies, or write a virtual method.", reported);
        Assert.Contains("CS2X2001: Property 'Square.Area' cannot be 'override': ", reported);
        Assert.Contains("CS2X2001: Property 'Shape.Width' cannot be 'virtual': ", reported);
        Assert.DoesNotContain("A method without a body", reported);
    }
}

using System.Text.RegularExpressions;
using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.C;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Negative tests: every file under Tests/Diagnostics is a program that CS2X must reject. A line that
/// must be reported ends with a comment "// expect: ID [ID...]"; the test fails when an expected
/// error is missing and when an error is reported anywhere else.
/// </summary>
public sealed class DiagnosticTests
{
    private static readonly Regex Expectation = new(@"//\s*expect:\s*(?<ids>[A-Z0-9 ,]+)\s*$", RegexOptions.Compiled);

    public static IEnumerable<TheoryDataRow<string>> Cases()
    {
        foreach (string file in Directory.GetFiles(TestEnvironment.DiagnosticsDirectory, "*.cs").OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
        {
            yield return new TheoryDataRow<string>(Path.GetFileNameWithoutExtension(file));
        }
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Reports_exactly_the_expected_errors(string name)
    {
        string file = Path.Combine(TestEnvironment.DiagnosticsDirectory, name + ".cs");
        var expected = new SortedSet<string>(StringComparer.Ordinal);
        string[] lines = File.ReadAllLines(file);
        for (int i = 0; i < lines.Length; i++)
        {
            Match match = Expectation.Match(lines[i]);
            if (!match.Success) continue;
            foreach (string id in match.Groups["ids"].Value.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                expected.Add($"line {i + 1}: {id}");
            }
        }
        Assert.True(expected.Count > 0, $"{name}.cs has no '// expect:' comments.");

        ProjectInfo coreLib = ProjectLoader.Load(TestEnvironment.CoreLibProject);
        ProjectInfo project = ProjectLoader.FromSources(name, TestEnvironment.DiagnosticsDirectory, new[] { file }, new[] { coreLib });
        project.AllowUnsafe = true;
        FrontEndResult result = FrontEnd.Load(project, CCompiler.Analyzers?.Invoke());

        var actual = new SortedSet<string>(StringComparer.Ordinal);
        foreach (CompilerDiagnostic diagnostic in result.Errors)
        {
            bool inFile = diagnostic.File != null && string.Equals(Path.GetFullPath(diagnostic.File), file, StringComparison.OrdinalIgnoreCase);
            actual.Add(inFile ? $"line {diagnostic.Line}: {diagnostic.Id}" : $"{diagnostic.File}({diagnostic.Line}): {diagnostic.Id}");
        }

        string details = "All diagnostics:\n" + string.Join("\n", result.Diagnostics);
        Assert.True(expected.SetEquals(actual),
            $"Missing: {string.Join(", ", expected.Except(actual))}\nUnexpected: {string.Join(", ", actual.Except(expected))}\n{details}");
        Assert.Null(result.Program);
    }
}

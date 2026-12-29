using System.Collections.Immutable;
using CS2X.Core.Projects;
using CS2X.IntermediateSyntax;
using CS2X.IntermediateSyntax.Loading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

namespace CS2X.Core;

public sealed class FrontEndResult
{
    public FrontEndResult(ProjectInfo? project, IRProgram? program, IReadOnlyList<CompilerDiagnostic> diagnostics)
    {
        Project = project;
        Program = program;
        Diagnostics = diagnostics;
    }

    public ProjectInfo? Project { get; }

    /// <summary>The loaded program, or null when an earlier stage reported errors.</summary>
    public IRProgram? Program { get; }

    public IReadOnlyList<CompilerDiagnostic> Diagnostics { get; }
    public bool Success => Program != null && !Diagnostics.Any(d => d.IsError);
    public IEnumerable<CompilerDiagnostic> Errors => Diagnostics.Where(d => d.IsError);
}

/// <summary>
/// The target-independent half of the compiler:
/// project -> Roslyn compilations -> C# errors -> target analyzers -> IntermediateSyntax.
/// Each stage runs only when the previous one produced no errors.
/// </summary>
public static class FrontEnd
{
    public const string ProjectErrorId = "CS2X0001";

    /// <summary>
    /// Nullable reference types are not part of CS2X. The analyzers report this id for
    /// "string?", "#nullable enable" and "!" in source; a project file that turns them on is
    /// reported here, under the same id, before anything is compiled.
    /// </summary>
    public const string NullableReferenceId = "CS2X1009";

    /// <summary>C# warnings that are expected in CS2X projects and only add noise.</summary>
    private static readonly HashSet<string> IgnoredWarnings = new()
    {
        "CS0626", // extern method without DllImport: CS2X uses [Native]
        "CS0649", // field never assigned: native types assign them
        "CS0169", // field never used
        "CS0414", // field assigned but never used
        "CS8632", // "string?" without nullable reference types: the analyzers refuse it (CS2X1009)
        "CS1701", "CS1702"
    };

    /// <param name="buildSymbols">
    /// Conditional compilation symbols that belong to the build and not to a project: each name is
    /// defined (true) or not defined (false) in every project, CoreLib included, whatever the
    /// project files say. A target uses them to tell C# source which build-wide options are on,
    /// so code that only serves an option (<c>#if CS2X_NULL_CHECKS</c>) is not part of a program
    /// built without it.
    /// </param>
    /// <param name="properties">
    /// Properties of the build that every project file sees (ProjectLoader): a target names
    /// itself with <see cref="ProjectLoader.TargetProperty"/>, so that a project references the
    /// core library of the target it is built for.
    /// </param>
    /// <param name="roots">
    /// For a target whose programs have no Main (<see cref="IRRoots"/>): what such a program is
    /// loaded from. The project is then a library, whatever its OutputType says. Null for every
    /// target whose programs start at Main.
    /// </param>
    /// <param name="library">
    /// True for a program that is built as a library a host embeds ("--output-type library" or
    /// "library-source"): the methods it exports are part of it (<see cref="IRProgram.Exports"/>).
    /// It still has its Main, which the host runs.
    /// </param>
    public static FrontEndResult Load(
        string projectPath, IEnumerable<DiagnosticAnalyzer>? analyzers = null, IReadOnlyDictionary<string, bool>? buildSymbols = null,
        IReadOnlyDictionary<string, string>? properties = null, IRRoots? roots = null, bool library = false)
    {
        ProjectInfo project;
        try
        {
            project = ProjectLoader.Load(projectPath, properties);
        }
        catch (ProjectLoadException exception)
        {
            return new FrontEndResult(null, null, new[] { CompilerDiagnostic.Error(ProjectErrorId, exception.Message) });
        }
        return Load(project, analyzers, buildSymbols, roots, library);
    }

    public static FrontEndResult Load(
        ProjectInfo project, IEnumerable<DiagnosticAnalyzer>? analyzers = null, IReadOnlyDictionary<string, bool>? buildSymbols = null, IRRoots? roots = null,
        bool library = false)
    {
        var diagnostics = new List<CompilerDiagnostic>();
        foreach (ProjectInfo part in project.GetBuildOrder())
        {
            if (part.NullableSetting == null) continue;
            diagnostics.Add(CompilerDiagnostic.Error(NullableReferenceId,
                $"'<Nullable>{part.NullableSetting}</Nullable>' in project '{part.Name}' is not supported by CS2X: there are no nullable reference types, " +
                "every reference can be null and only a value type takes '?'. Remove the property, or set it to 'disable'."));
        }
        if (diagnostics.Count > 0) return new FrontEndResult(project, null, diagnostics);

        IReadOnlyList<CSharpCompilation> compilations;
        try
        {
            compilations = CreateCompilations(project, buildSymbols, isLibrary: roots != null);
        }
        catch (IOException exception)
        {
            diagnostics.Add(CompilerDiagnostic.Error(ProjectErrorId, exception.Message));
            return new FrontEndResult(project, null, diagnostics);
        }

        if (!project.IsExecutable && roots == null)
        {
            diagnostics.Add(CompilerDiagnostic.Error(ProjectErrorId, $"Project '{project.Name}' is not an executable (OutputType must be Exe)."));
            return new FrontEndResult(project, null, diagnostics);
        }

        foreach (CSharpCompilation compilation in compilations)
        {
            foreach (Diagnostic diagnostic in compilation.GetDiagnostics())
            {
                if (diagnostic.Severity == DiagnosticSeverity.Error
                    || (diagnostic.Severity == DiagnosticSeverity.Warning && !IgnoredWarnings.Contains(diagnostic.Id)))
                {
                    diagnostics.Add(CompilerDiagnostic.FromRoslyn(diagnostic));
                }
            }
        }
        if (diagnostics.Any(d => d.IsError)) return new FrontEndResult(project, null, diagnostics);

        ImmutableArray<DiagnosticAnalyzer> analyzerArray = analyzers?.ToImmutableArray() ?? ImmutableArray<DiagnosticAnalyzer>.Empty;
        if (!analyzerArray.IsEmpty)
        {
            foreach (CSharpCompilation compilation in compilations)
            {
                ImmutableArray<Diagnostic> results = compilation.WithAnalyzers(analyzerArray).GetAnalyzerDiagnosticsAsync().GetAwaiter().GetResult();
                foreach (Diagnostic diagnostic in results.OrderBy(d => d.Location.SourceTree?.FilePath).ThenBy(d => d.Location.SourceSpan.Start))
                {
                    if (diagnostic.Severity is DiagnosticSeverity.Error or DiagnosticSeverity.Warning)
                    {
                        diagnostics.Add(CompilerDiagnostic.FromRoslyn(diagnostic));
                    }
                }
            }
            if (diagnostics.Any(d => d.IsError)) return new FrontEndResult(project, null, diagnostics);
        }

        IRLoadResult loaded = RoslynLoader.Load(compilations, roots, library);
        diagnostics.AddRange(loaded.Diagnostics.Select(CompilerDiagnostic.FromIR));
        return new FrontEndResult(project, loaded.Success ? loaded.Program : null, diagnostics);
    }

    /// <summary>
    /// Creates one Roslyn compilation per project, dependencies first. No .NET reference assemblies are
    /// added: every type, System.Object included, comes from source (CoreLib). With
    /// <paramref name="isLibrary"/> the root project is compiled as a library, which needs no Main.
    /// </summary>
    public static IReadOnlyList<CSharpCompilation> CreateCompilations(ProjectInfo root, IReadOnlyDictionary<string, bool>? buildSymbols = null, bool isLibrary = false)
    {
        var compilations = new Dictionary<ProjectInfo, CSharpCompilation>();
        var result = new List<CSharpCompilation>();

        foreach (ProjectInfo project in root.GetBuildOrder())
        {
            LanguageVersion languageVersion = LanguageVersion.Latest;
            if (project.LanguageVersion != null && LanguageVersionFacts.TryParse(project.LanguageVersion, out LanguageVersion parsed))
            {
                languageVersion = parsed;
            }

            var defines = new List<string>(project.DefineConstants);
            if (!defines.Contains("CS2X")) defines.Add("CS2X");
            if (buildSymbols != null)
            {
                // The build decides these, for every project alike; a project cannot set or clear one.
                defines.RemoveAll(buildSymbols.ContainsKey);
                foreach (KeyValuePair<string, bool> symbol in buildSymbols)
                {
                    if (symbol.Value) defines.Add(symbol.Key);
                }
            }
            var parseOptions = new CSharpParseOptions(languageVersion, DocumentationMode.None, SourceCodeKind.Regular, defines);

            var trees = new List<SyntaxTree>();
            foreach (string file in project.SourceFiles)
            {
                SourceText text = SourceText.From(File.ReadAllText(file), System.Text.Encoding.UTF8);
                trees.Add(CSharpSyntaxTree.ParseText(text, parseOptions, file));
            }

            var references = new List<MetadataReference>();
            foreach (ProjectInfo dependency in project.GetBuildOrder())
            {
                if (!ReferenceEquals(dependency, project)) references.Add(compilations[dependency].ToMetadataReference());
            }

            var options = new CSharpCompilationOptions(
                project.IsExecutable && ReferenceEquals(project, root) && !isLibrary ? OutputKind.ConsoleApplication : OutputKind.DynamicallyLinkedLibrary,
                allowUnsafe: project.AllowUnsafe,
                nullableContextOptions: NullableContextOptions.Disable,
                concurrentBuild: true);

            CSharpCompilation compilation = CSharpCompilation.Create(project.Name, trees, references, options);
            compilations.Add(project, compilation);
            result.Add(compilation);
        }
        return result;
    }
}

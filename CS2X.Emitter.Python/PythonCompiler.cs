using CS2X.Analyzer.Python;
using CS2X.Core;
using CS2X.Core.Platforms;
using CS2X.Core.Projects;
using CS2X.Core.Targets;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CS2X.Emitter.Python;

public sealed class PythonCompileResult
{
    public PythonCompileResult(IReadOnlyList<CompilerDiagnostic> diagnostics, PythonEmitResult? emit)
    {
        Diagnostics = diagnostics;
        Emit = emit;
    }

    public IReadOnlyList<CompilerDiagnostic> Diagnostics { get; }

    /// <summary>The emitted file, or null when the program has errors.</summary>
    public PythonEmitResult? Emit { get; }

    public bool Success => Emit != null && !Diagnostics.Any(diagnostic => diagnostic.IsError);
}

/// <summary>The whole Python pipeline for one project: front end, then the Python emitter.</summary>
public static class PythonCompiler
{
    /// <summary>The name of the standard a program gets when it names none: Python 3, from 3.4 on.</summary>
    public const string DefaultStandardName = "python-3.4";

    /// <summary>The standard of "cs2x --compiler cpython", which is "cpython-3.4": Python 3, from version 3.4 on.</summary>
    public static PythonStandard DefaultStandard { get; } = (PythonStandard)LanguageStandards.Find(DefaultStandardName)!;

    /// <summary>
    /// What "cs2x --compiler" names for this target: CPython, the Python of python.org, which
    /// runs the program (also for "--run"); with a version behind it (cpython-3.4, cpython-2.7)
    /// the version of Python the program is written in. Another implementation of Python would
    /// be another name beside it; none exists yet. The one place the name is.
    /// </summary>
    public const string CompilerName = "cpython";

    /// <summary>
    /// The target of this pipeline: Python. Its platforms are the
    /// systems, as for C, and no other; without "--platform" a program is for the
    /// system of the machine that builds. The version of the language is part of the name of
    /// its compiler ("cs2x --compiler cpython-2.7"), never a platform. Its architecture is none
    /// on every platform: Python runs the source, and no processor does.
    /// </summary>
    public static Target Target { get; } = new(
        "python",
        "Python source: one file that Python 3 or Python 2.7 runs",
        Target.Systems,
        Target.IsSystem)
    {
        CoreLibrary = "CS2X.CoreLib.Python",
        LibraryKindWords = "a library of the target python is one Python file",
        Standards = LanguageStandards.All.OfType<PythonStandard>().ToArray(),
        DefaultStandard = DefaultStandard,
        StandardIn = StandardPlace.Compiler,
        Architecture = BuildSelection.NoArchitectureName,
        ArchitectureWords = "a Python program is not made for a processor: Python runs the source, on any",
        Compilers = new[] { CompilerName },
        CompilerWords = "a Python program is not compiled: the compiler names the Python that runs it (also for --run), and the version of Python it is written in is part of the name"
    };

    public const string EmitErrorId = "CS2X6001";

    /// <summary>The platform is not one the Python target supports.</summary>
    public const string PlatformErrorId = "CS2X6002";

    /// <summary>The conditional compilation symbol every project of a Python build has, the core library included.</summary>
    public const string TargetSymbol = "CS2X_PYTHON";

    /// <summary>
    /// The analyzers that restrict C# to what the Python target supports (CS2X.Analyzer.Python). They run
    /// on every project of the program, CoreLib included, before anything is lowered. A host may replace them.
    /// </summary>
    public static Func<IEnumerable<DiagnosticAnalyzer>>? Analyzers { get; set; } = () => PythonAnalyzers.Create();

    /// <summary>What every project file of a Python build sees: the name of the target, so that a project references CS2X.CoreLib.Python.</summary>
    public static IReadOnlyDictionary<string, string> BuildProperties { get; } = new Dictionary<string, string> { [ProjectLoader.TargetProperty] = Target.Name };

    public static PythonCompileResult Compile(string projectPath, string outputDirectory, PythonEmitterOptions? options = null, IReadOnlyDictionary<string, string>? solution = null)
    {
        if (UnsupportedPlatform(options) is PythonCompileResult unsupported) return unsupported;
        FrontEndResult front = FrontEnd.Load(projectPath, Analyzers?.Invoke(), PythonEmitter.BuildSymbols(options), ProjectLoader.WithProperties(BuildProperties, solution), library: options?.Library == true);
        return Emit(front, outputDirectory, options);
    }

    /// <summary>A platform of a kind the Python target has nothing for is refused before any work is done.</summary>
    private static PythonCompileResult? UnsupportedPlatform(PythonEmitterOptions? options)
    {
        Platform? platform = options?.Platform;
        string? refusal = platform == null ? null : Target.CannotBuildFor(platform);
        return refusal == null ? null : new PythonCompileResult(new[] { CompilerDiagnostic.Error(PlatformErrorId, refusal) }, null);
    }

    private static PythonCompileResult Emit(FrontEndResult front, string outputDirectory, PythonEmitterOptions? options)
    {
        var diagnostics = new List<CompilerDiagnostic>(front.Diagnostics);
        if (!front.Success || front.Program == null || front.Project == null) return new PythonCompileResult(diagnostics, null);

        try
        {
            PythonEmitResult emit = PythonEmitter.Emit(front.Program, front.Project, outputDirectory, options);
            return new PythonCompileResult(diagnostics, emit);
        }
        catch (PythonEmitException exception)
        {
            diagnostics.Add(CompilerDiagnostic.Error(EmitErrorId, exception.Message));
            return new PythonCompileResult(diagnostics, null);
        }
    }
}

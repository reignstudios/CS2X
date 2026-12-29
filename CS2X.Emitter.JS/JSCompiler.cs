using CS2X.Analyzer.JS;
using CS2X.Core;
using CS2X.Core.Platforms;
using CS2X.Core.Projects;
using CS2X.Core.Targets;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CS2X.Emitter.JS;

public sealed class JSCompileResult
{
    public JSCompileResult(IReadOnlyList<CompilerDiagnostic> diagnostics, JSEmitResult? emit)
    {
        Diagnostics = diagnostics;
        Emit = emit;
    }

    public IReadOnlyList<CompilerDiagnostic> Diagnostics { get; }

    /// <summary>The emitted files, or null when the program has errors.</summary>
    public JSEmitResult? Emit { get; }

    public bool Success => Emit != null && !Diagnostics.Any(diagnostic => diagnostic.IsError);
}

/// <summary>The whole JavaScript pipeline for one project: front end, then the JS emitter.</summary>
public static class JSCompiler
{
    /// <summary>The name of the JavaScript platform a program gets when it names none: the level of the language.</summary>
    public const string DefaultPlatformName = "es6";

    /// <summary>What "cs2x --compiler" names the target by: the language, since no tool compiles a JavaScript program. Beside it, one name for each engine a program can be built for alone (<see cref="JSEngine"/>): js-chrome-41.</summary>
    public const string CompilerName = "js";

    /// <summary>
    /// The platform of "cs2x --compiler js" without "--platform": JavaScript ES6, for any
    /// browser and node.js that has what the program needs. It is not the machine CS2X runs on,
    /// as it is for C: JavaScript does not run on a machine but in an engine.
    /// </summary>
    public static JavaScriptPlatform DefaultPlatform { get; } = (JavaScriptPlatform)PlatformCatalog.Find(DefaultPlatformName)!;

    /// <summary>
    /// The words that were platforms of this target and are something else now: the level of
    /// the language under its old name, and the engines, which are compilers (also by the name
    /// of the engine alone, which stood for its platform).
    /// </summary>
    private static IReadOnlyDictionary<string, string> FormerPlatforms()
    {
        var former = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { ["es-2015"] = "--platform " + DefaultPlatformName };
        foreach (JSEngine engine in JSEngine.All)
        {
            former[engine.Name] = "--compiler " + engine.CompilerName;
            former[engine.Family] = "--compiler " + engine.CompilerName;
        }
        return former;
    }

    /// <summary>
    /// The target of this pipeline: JavaScript, which "cs2x --compiler js" names, or the
    /// compiler of one engine (js-chrome-41). It is for JavaScript platforms (a level of the
    /// language: es6) and for nothing else, and its architecture is none.
    /// </summary>
    public static Target Target { get; } = new(
        "js",
        "JavaScript source: one file that a browser or node.js runs",
        "JavaScript platforms (a level of the language: es6)",
        platform => platform is JavaScriptPlatform,
        DefaultPlatform)
    {
        CoreLibrary = "CS2X.CoreLib.JS",
        CannotWrite = (type, _) => type == OutputType.Library
            ? $"output type 'library' ({OutputSelection.TypeOption}) is not for the target 'js': JavaScript is not compiled, so no library is built. {OutputSelection.TypeOption} {OutputSelection.NameOf(OutputType.LibrarySource)} writes the JavaScript of the library."
            : null,
        LibraryKindWords = "a library of the target js is one JavaScript file",
        Compilers = new[] { CompilerName }.Concat(JSEngine.All.Select(engine => engine.CompilerName)).ToArray(),
        CompilerWords = "a JavaScript program is not compiled: a JavaScript engine runs the source, and the compiler names the engines it is for",
        NamedBy = "--compiler js, or the compiler of one engine: " + string.Join(", ", JSEngine.All.Select(engine => engine.CompilerName)),
        FormerPlatforms = FormerPlatforms()
    };

    public const string EmitErrorId = "CS2X4001";

    /// <summary>The platform is not one the JS target supports.</summary>
    public const string PlatformErrorId = "CS2X4002";

    /// <summary>The conditional compilation symbol every project of a JavaScript build has, the core library included.</summary>
    public const string TargetSymbol = "CS2X_JS";

    /// <summary>
    /// The analyzers that restrict C# to what the JS target supports (CS2X.Analyzer.JS). They run on every
    /// project of the program, CoreLib included, before anything is lowered. A host may replace them.
    /// </summary>
    public static Func<IEnumerable<DiagnosticAnalyzer>>? Analyzers { get; set; } = () => JSAnalyzers.Create();

    /// <summary>What every project file of a JavaScript build sees: the name of the target, so that a project references CS2X.CoreLib.JS.</summary>
    public static IReadOnlyDictionary<string, string> BuildProperties { get; } = new Dictionary<string, string> { [ProjectLoader.TargetProperty] = Target.Name };

    public static JSCompileResult Compile(string projectPath, string outputDirectory, JSEmitterOptions? options = null, IReadOnlyDictionary<string, string>? solution = null)
    {
        if (UnsupportedPlatform(options) is JSCompileResult unsupported) return unsupported;
        FrontEndResult front = FrontEnd.Load(projectPath, Analyzers?.Invoke(), JSEmitter.BuildSymbols(options), ProjectLoader.WithProperties(BuildProperties, solution), library: options?.Library == true);
        return Emit(front, outputDirectory, options);
    }

    /// <summary>A platform of a kind the JS target has nothing for is refused before any work is done.</summary>
    private static JSCompileResult? UnsupportedPlatform(JSEmitterOptions? options)
    {
        Platform? platform = options?.Platform;
        string? refusal = platform == null ? null : Target.CannotBuildFor(platform);
        return refusal == null ? null : new JSCompileResult(new[] { CompilerDiagnostic.Error(PlatformErrorId, refusal) }, null);
    }

    private static JSCompileResult Emit(FrontEndResult front, string outputDirectory, JSEmitterOptions? options)
    {
        var diagnostics = new List<CompilerDiagnostic>(front.Diagnostics);
        if (!front.Success || front.Program == null || front.Project == null) return new JSCompileResult(diagnostics, null);

        try
        {
            JSEmitResult emit = JSEmitter.Emit(front.Program, front.Project, outputDirectory, options);
            return new JSCompileResult(diagnostics, emit);
        }
        catch (JSEmitException exception)
        {
            diagnostics.Add(CompilerDiagnostic.Error(EmitErrorId, exception.Message));
            return new JSCompileResult(diagnostics, null);
        }
    }
}
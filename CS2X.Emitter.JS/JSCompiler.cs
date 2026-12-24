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
    /// <summary>The name of the general JavaScript platform, which a program gets when it names none.</summary>
    public const string DefaultPlatformName = "es-2015";

    /// <summary>
    /// The platform of "cs2x --target js" without "--platform": JavaScript for any browser and
    /// node.js that has what the program needs. It is not the machine CS2X runs on, as it is for
    /// C: JavaScript does not run on a machine but in an engine.
    /// </summary>
    public static JavaScriptPlatform DefaultPlatform { get; } = (JavaScriptPlatform)PlatformCatalog.Find(DefaultPlatformName)!;

    /// <summary>
    /// The target of this pipeline, as "cs2x --target" names it: JavaScript. It is for JavaScript
    /// platforms (a language level, or one engine from a version on) and for nothing else.
    /// </summary>
    public static Target Target { get; } = new(
        "js",
        "JavaScript source: one file that a browser or node.js runs",
        "JavaScript platforms (a language level such as es-2015, or one engine such as chrome-41)",
        platform => platform is JavaScriptPlatform,
        DefaultPlatform) { CoreLibrary = "CS2X.CoreLib.JS" };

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
        FrontEndResult front = FrontEnd.Load(projectPath, Analyzers?.Invoke(), JSEmitter.BuildSymbols(options), ProjectLoader.WithProperties(BuildProperties, solution));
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
using CS2X.Analyzer.BrightScript;
using CS2X.Core;
using CS2X.Core.Platforms;
using CS2X.Core.Projects;
using CS2X.Core.Targets;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CS2X.Emitter.BrightScript;

public sealed class BrightScriptCompileResult
{
    public BrightScriptCompileResult(IReadOnlyList<CompilerDiagnostic> diagnostics, BrightScriptEmitResult? emit)
    {
        Diagnostics = diagnostics;
        Emit = emit;
    }

    public IReadOnlyList<CompilerDiagnostic> Diagnostics { get; }

    /// <summary>The emitted channel, or null when the program has errors.</summary>
    public BrightScriptEmitResult? Emit { get; }

    public bool Success => Emit != null && !Diagnostics.Any(diagnostic => diagnostic.IsError);
}

/// <summary>The whole BrightScript pipeline for one project: front end, then the BrightScript emitter.</summary>
public static class BrightScriptCompiler
{
    /// <summary>The name of the Roku platform a program gets when it names none.</summary>
    public const string DefaultPlatformName = "roku-11.5";

    /// <summary>
    /// The platform of "cs2x --compiler brightscript" without "--platform": Roku OS 11.5 and
    /// later. It is not the machine CS2X runs on, as it is for C: a BrightScript program runs
    /// on a Roku device.
    /// </summary>
    public static RokuPlatform DefaultPlatform { get; } = (RokuPlatform)PlatformCatalog.Find(DefaultPlatformName)!;

    /// <summary>
    /// The target of this pipeline: BrightScript. It is for Roku
    /// platforms (Roku OS from a version on) and for nothing else.
    /// </summary>
    public static Target Target { get; } = new(
        "brightscript",
        "BrightScript source: a Roku channel with one source file, which a Roku device runs",
        "Roku platforms (Roku OS from a version on: roku-11.5, roku-9.4, roku-7.1)",
        platform => platform is RokuPlatform,
        DefaultPlatform)
    {
        CoreLibrary = "CS2X.CoreLib.BrightScript",
        CannotWrite = (type, _) => type == OutputType.Library
            ? $"output type 'library' ({OutputSelection.TypeOption}) is not for the target 'brightscript': BrightScript is compiled by the Roku device that runs a channel, so no library is built. {OutputSelection.TypeOption} {OutputSelection.NameOf(OutputType.LibrarySource)} writes the BrightScript of the library."
            : null,
        LibraryKindWords = "a library of the target brightscript is one BrightScript file",
        Compilers = new[] { CompilerName },
        CompilerWords = "BrightScript is compiled by the Roku device that runs the channel, and brs-node, which is BrightScript on a PC, runs the program (--run)"
    };

    /// <summary>What "cs2x --compiler" names for this target: BrightScript, which a Roku device compiles and runs, and brs-node runs on a PC for "--run".</summary>
    public const string CompilerName = "brightscript";

    public const string EmitErrorId = "CS2X7001";

    /// <summary>The platform is not one the BrightScript target supports.</summary>
    public const string PlatformErrorId = "CS2X7002";

    /// <summary>The conditional compilation symbol every project of a BrightScript build has, the core library included.</summary>
    public const string TargetSymbol = "CS2X_BRIGHTSCRIPT";

    /// <summary>
    /// The analyzers that restrict C# to what the BrightScript target supports (CS2X.Analyzer.BrightScript). They run
    /// on every project of the program, CoreLib included, before anything is lowered. A host may replace them.
    /// </summary>
    public static Func<IEnumerable<DiagnosticAnalyzer>>? Analyzers { get; set; } = () => BrightScriptAnalyzers.Create();

    /// <summary>What every project file of a BrightScript build sees: the name of the target, so that a project references CS2X.CoreLib.BrightScript.</summary>
    public static IReadOnlyDictionary<string, string> BuildProperties { get; } = new Dictionary<string, string> { [ProjectLoader.TargetProperty] = Target.Name };

    public static BrightScriptCompileResult Compile(string projectPath, string outputDirectory, BrightScriptEmitterOptions? options = null, IReadOnlyDictionary<string, string>? solution = null)
    {
        if (UnsupportedPlatform(options) is BrightScriptCompileResult unsupported) return unsupported;
        FrontEndResult front = FrontEnd.Load(projectPath, Analyzers?.Invoke(), BrightScriptEmitter.BuildSymbols(options), ProjectLoader.WithProperties(BuildProperties, solution), library: options?.Library == true);
        return Emit(front, outputDirectory, options);
    }

    /// <summary>A platform of a kind the BrightScript target has nothing for is refused before any work is done.</summary>
    private static BrightScriptCompileResult? UnsupportedPlatform(BrightScriptEmitterOptions? options)
    {
        Platform? platform = options?.Platform;
        string? refusal = platform == null ? null : Target.CannotBuildFor(platform);
        return refusal == null ? null : new BrightScriptCompileResult(new[] { CompilerDiagnostic.Error(PlatformErrorId, refusal) }, null);
    }

    private static BrightScriptCompileResult Emit(FrontEndResult front, string outputDirectory, BrightScriptEmitterOptions? options)
    {
        var diagnostics = new List<CompilerDiagnostic>(front.Diagnostics);
        if (!front.Success || front.Program == null || front.Project == null) return new BrightScriptCompileResult(diagnostics, null);

        try
        {
            BrightScriptEmitResult emit = BrightScriptEmitter.Emit(front.Program, front.Project, outputDirectory, options);
            return new BrightScriptCompileResult(diagnostics, emit);
        }
        catch (BrightScriptEmitException exception)
        {
            diagnostics.Add(CompilerDiagnostic.Error(EmitErrorId, exception.Message));
            return new BrightScriptCompileResult(diagnostics, null);
        }
    }
}

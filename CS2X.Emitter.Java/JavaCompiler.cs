using CS2X.Analyzer.Java;
using CS2X.Core;
using CS2X.Core.Platforms;
using CS2X.Core.Projects;
using CS2X.Core.Targets;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CS2X.Emitter.Java;

public sealed class JavaCompileResult
{
    public JavaCompileResult(IReadOnlyList<CompilerDiagnostic> diagnostics, JavaEmitResult? emit)
    {
        Diagnostics = diagnostics;
        Emit = emit;
    }

    public IReadOnlyList<CompilerDiagnostic> Diagnostics { get; }

    /// <summary>The emitted files, or null when the program has errors.</summary>
    public JavaEmitResult? Emit { get; }

    public bool Success => Emit != null && !Diagnostics.Any(diagnostic => diagnostic.IsError);
}

/// <summary>The whole Java pipeline for one project: front end, then the Java emitter.</summary>
public static class JavaCompiler
{
    /// <summary>The name of the platform a Java program gets when it names none.</summary>
    public const string DefaultPlatformName = "java-25";

    /// <summary>
    /// The platform of "cs2x --target java" without "--platform": Java SE on a PC. It is not the
    /// machine CS2X runs on, as it is for C: a Java program runs in a Java virtual machine.
    /// </summary>
    public static JavaPlatform DefaultPlatform { get; } = (JavaPlatform)PlatformCatalog.Find(DefaultPlatformName)!;

    /// <summary>The target of this pipeline, as "cs2x --target" names it: Java. It is for Java platforms and for nothing else.</summary>
    public static Target Target { get; } = new(
        "java",
        "Java source: one .java file for each type, built into one .jar that a Java virtual machine runs",
        "Java platforms (a Java SE release such as java-25)",
        platform => platform is JavaPlatform,
        DefaultPlatform) { CoreLibrary = "CS2X.CoreLib.Java" };

    public const string EmitErrorId = "CS2X5001";

    /// <summary>The platform is not one the Java target supports.</summary>
    public const string PlatformErrorId = "CS2X5002";

    /// <summary>The Java compiler refused the generated source, or there is no JDK.</summary>
    public const string BuildErrorId = "CS2X5003";

    /// <summary>The conditional compilation symbol every project of a Java build has, the core library included.</summary>
    public const string TargetSymbol = "CS2X_JAVA";

    /// <summary>
    /// The analyzers that restrict C# to what the Java target supports (CS2X.Analyzer.Java). They run on
    /// every project of the program, CoreLib included, before anything is lowered. A host may replace them.
    /// </summary>
    public static Func<IEnumerable<DiagnosticAnalyzer>>? Analyzers { get; set; } = () => JavaAnalyzers.Create();

    /// <summary>What every project file of a Java build sees: the name of the target, so that a project references CS2X.CoreLib.Java.</summary>
    public static IReadOnlyDictionary<string, string> BuildProperties { get; } = new Dictionary<string, string> { [ProjectLoader.TargetProperty] = Target.Name };

    public static JavaCompileResult Compile(string projectPath, string outputDirectory, JavaEmitterOptions? options = null, IReadOnlyDictionary<string, string>? solution = null)
    {
        if (UnsupportedPlatform(options) is JavaCompileResult unsupported) return unsupported;
        FrontEndResult front = FrontEnd.Load(projectPath, Analyzers?.Invoke(), JavaEmitter.BuildSymbols(options), ProjectLoader.WithProperties(BuildProperties, solution));
        return Emit(front, outputDirectory, options);
    }

    /// <summary>A platform of a kind the Java target has nothing for is refused before any work is done.</summary>
    private static JavaCompileResult? UnsupportedPlatform(JavaEmitterOptions? options)
    {
        Platform? platform = options?.Platform;
        string? refusal = platform == null ? null : Target.CannotBuildFor(platform);
        return refusal == null ? null : new JavaCompileResult(new[] { CompilerDiagnostic.Error(PlatformErrorId, refusal) }, null);
    }

    private static JavaCompileResult Emit(FrontEndResult front, string outputDirectory, JavaEmitterOptions? options)
    {
        var diagnostics = new List<CompilerDiagnostic>(front.Diagnostics);
        if (!front.Success || front.Program == null || front.Project == null) return new JavaCompileResult(diagnostics, null);

        try
        {
            JavaEmitResult emit = JavaEmitter.Emit(front.Program, front.Project, outputDirectory, options);
            return new JavaCompileResult(diagnostics, emit);
        }
        catch (JavaEmitException exception)
        {
            diagnostics.Add(CompilerDiagnostic.Error(EmitErrorId, exception.Message));
            return new JavaCompileResult(diagnostics, null);
        }
    }
}

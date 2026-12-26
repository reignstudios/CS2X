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
    /// <summary>The name of the standard a program gets when it names none: Java SE 25.</summary>
    public const string DefaultStandardName = "java-25";

    /// <summary>
    /// The standard of "cs2x --compiler javac", which is "javac-25": Java SE 25, the language and the
    /// library a program may use and the version of its class files (69, which an older virtual
    /// machine refuses to load: The Java Virtual Machine Specification, Java SE 25 Edition).
    /// Older releases would be more standards, each without what it lacks; none exists yet.
    /// </summary>
    public static JavaStandard DefaultStandard { get; } = (JavaStandard)LanguageStandards.Find(DefaultStandardName)!;

    /// <summary>
    /// The target of this pipeline: Java. Its platforms are those of
    /// C that are a system (Windows, Linux, macOS; <see cref="NativePlatform"/>), named the
    /// same way ("--platform win-11"; without "--platform" the system of the machine CS2X runs
    /// on), and "hosted", the platform for any system (<see cref="AnySystemPlatform"/>). The
    /// release of Java is part of the name of its compiler ("cs2x --compiler javac-25"), never
    /// a platform. Its architecture is none on every platform: a Java virtual machine runs a
    /// .jar, and no processor does.
    /// </summary>
    public static Target Target { get; } = new(
        "java",
        "Java source: one .java file for each type, built into one .jar that a Java virtual machine runs",
        Target.SystemsAndHosted,
        Target.IsSystemOrHosted)
    {
        CoreLibrary = "CS2X.CoreLib.Java",
        Standards = LanguageStandards.All.OfType<JavaStandard>().ToArray(),
        DefaultStandard = DefaultStandard,
        StandardIn = StandardPlace.Compiler,
        // The one line that says a Java program is for no processor. Without it "--arch" is the processor of the platform, as for C.
        Architecture = BuildSelection.NoArchitectureName,
        ArchitectureWords = "a .jar is not made for a processor: a Java virtual machine runs it, on any",
        Compilers = new[] { JavaToolchain.CompilerName },
        CompilerWords = "a Java program is compiled by the Java compiler of a JDK, and the release of Java it is written for is part of the name"
    };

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

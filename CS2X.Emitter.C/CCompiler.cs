using CS2X.Analyzer.C;
using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Core.Platforms;
using CS2X.Core.Targets;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CS2X.Emitter.C;

public sealed class CCompileResult
{
    public CCompileResult(IReadOnlyList<CompilerDiagnostic> diagnostics, CEmitResult? emit)
    {
        Diagnostics = diagnostics;
        Emit = emit;
    }

    public IReadOnlyList<CompilerDiagnostic> Diagnostics { get; }

    /// <summary>The emitted files, or null when the program has errors.</summary>
    public CEmitResult? Emit { get; }

    public bool Success => Emit != null && !Diagnostics.Any(diagnostic => diagnostic.IsError);
}

/// <summary>The whole C89 pipeline for one project: front end, then the C emitter.</summary>
public static class CCompiler
{
    /// <summary>
    /// The target of this pipeline: C. It is for native platforms
    /// (an operating system on a CPU) and for hosted platforms (WebAssembly, asm.js, Native
    /// Client: whatever a C compiler exists for), and for nothing else.
    /// </summary>
    public static Target Target { get; } = new(
        "c",
        "C source (C89 as the baseline) and, with a C compiler, a program built from it",
        "native platforms (an operating system on a CPU) and hosted platforms (WebAssembly, asm.js, Native Client)",
        CPlatformSettings.Supports)
    {
        CoreLibrary = "CS2X.CoreLib.C",
        CannotWrite = CannotWrite,
        LibraryKindsOf = LibraryKindsOf,
        LibraryKindWords = "a hosted platform has no library a host loads when it runs, so the source of a library is written for one that is linked into the program of the host (--output-library static, which it is there without the option)",
        Compilers = new[] { "gcc", "clang", "msvc" },
        CompilersHaveVersions = true,
        PlatformCompilers = Toolchain.CToolchainLocator.HostedNames,
        CompilerHint = NotAName,
        NamedBy = "no --compiler, or --compiler gcc, clang, msvc or auto",
        CompilerWords = "a C program is built by a C compiler; a hosted platform has one of its own, which is auto"
    };

    /// <summary>
    /// Why the C target does not write an output type for a platform, or null when it does. A
    /// hosted platform (WebAssembly, asm.js, Native Client) has no library that is built: its
    /// programs are loaded by a host of their own, and a decision of the owner gives it the
    /// source of a library alone.
    /// </summary>
    public static string? CannotWrite(OutputType type, Platform? platform)
    {
        if (type == OutputType.Library && platform is HostedPlatform hosted)
        {
            return $"output type 'library' ({OutputSelection.TypeOption}) is not for platform '{hosted.FullName}': no library is built for a hosted platform. " +
                $"{OutputSelection.TypeOption} {OutputSelection.NameOf(OutputType.LibrarySource)} writes the C of the library, which is compiled and linked with the program of the host.";
        }
        return null;
    }

    /// <summary>
    /// The kinds of library a platform has: one a host loads and one that is linked into it on
    /// a system, and the second alone on a hosted platform, which has the source of a library
    /// and no way to load one.
    /// </summary>
    public static IReadOnlyList<LibraryKind> LibraryKindsOf(Platform? platform)
    {
        return platform is HostedPlatform ? new[] { LibraryKind.Static } : new[] { LibraryKind.Dynamic, LibraryKind.Static };
    }

    /// <summary>
    /// What to say about a word of "--compiler" that is a C compiler under another name or at
    /// another place (riscv64-linux-gnu-gcc, /usr/bin/gcc-14, clang-cl, gcc-14x, msvc-v143), or
    /// null for a word that is none. The option takes the names gcc, clang and msvc, each alone
    /// or with the version of the compiler behind it in numbers (gcc-14, clang-20, msvc-14.29:
    /// CompilerVersion), which is a compiler and never gets here. Any other GCC or Clang is
    /// said by a variable with its full path (CToolchainLocator), and any other Visual C++ by
    /// the one with its vcvars.
    /// </summary>
    public static string? NotAName(string word)
    {
        bool gcc = word.Contains("gcc", StringComparison.OrdinalIgnoreCase);
        bool clang = word.Contains("clang", StringComparison.OrdinalIgnoreCase);
        if (gcc && !clang) return "A GCC of another name or at another place is named by the full path of its executable in the variable CS2X_GCC, with --compiler gcc. One of a version is named by its numbers alone, as gcc-14.";
        if (clang && !gcc) return "A Clang of another name or at another place is named by the full path of its executable in the variable CS2X_CLANG, with --compiler clang. One of a version is named by its numbers alone, as clang-20.";
        if (gcc || word.Contains('/') || word.Contains('\\'))
        {
            return "A GCC or Clang of another name or at another place is named by the full path of its executable in the variable CS2X_GCC or CS2X_CLANG, with --compiler gcc or clang. One of a version is named by its numbers alone, as gcc-14 or clang-20.";
        }
        if (word.StartsWith("msvc", StringComparison.OrdinalIgnoreCase))
        {
            return "A Visual C++ of a version is named by the numbers of its compiler toolset alone, as msvc-14 or msvc-14.44; another one is named by the full path of its vcvars64.bat in the variable CS2X_VCVARS, with --compiler msvc.";
        }
        return null;
    }

    public const string EmitErrorId = "CS2X3001";

    /// <summary>The platform is not one the C target supports.</summary>
    public const string PlatformErrorId = "CS2X3002";

    /// <summary>
    /// The analyzers that restrict C# to what the C target supports (CS2X.Analyzer.C). They run on every
    /// project of the program, CoreLib included, before anything is lowered. A host may replace them.
    /// </summary>
    public static Func<IEnumerable<DiagnosticAnalyzer>>? Analyzers { get; set; } = () => CAnalyzers.Create();

    /// <summary>
    /// The name of the Micro runtime, as its core library gives it (CS2XRuntime in
    /// CS2X.CoreLib.C.Micro.csproj): a C program without a garbage collector, whose objects
    /// are freed by the program (GC.Free). A program has it by referencing that core library and
    /// in no other way. It decides two things here and nothing else: the analyzers of the
    /// program are those of CS2X.Analyzer.C.Micro, and its collector is
    /// <see cref="CEmitter.NoCollector"/>.
    /// </summary>
    public const string MicroRuntime = "micro";

    /// <summary>
    /// The analyzers of a program of the Micro runtime (CS2X.Analyzer.C.Micro): the rules of the
    /// C target and those that let a program free every object it makes. A host may replace them.
    /// </summary>
    public static Func<IEnumerable<DiagnosticAnalyzer>>? MicroAnalyzers { get; set; } = () => CS2X.Analyzer.C.Micro.CMicroAnalyzers.Create();

    /// <summary>True when the program references the core library of the Micro runtime.</summary>
    public static bool IsMicro(ProjectInfo project) => string.Equals(project.RuntimeOfProgram(), MicroRuntime, StringComparison.OrdinalIgnoreCase);

    public static CCompileResult Compile(string projectPath, string outputDirectory, CEmitterOptions? options = null, IReadOnlyDictionary<string, string>? solution = null)
    {
        if (UnsupportedPlatform(options) is CCompileResult unsupported) return unsupported;
        ProjectInfo project;
        try
        {
            project = ProjectLoader.Load(projectPath, solution);
        }
        catch (ProjectLoadException exception)
        {
            return new CCompileResult(new[] { CompilerDiagnostic.Error(FrontEnd.ProjectErrorId, exception.Message) }, null);
        }
        return Compile(project, outputDirectory, options);
    }

    public static CCompileResult Compile(ProjectInfo project, string outputDirectory, CEmitterOptions? options = null)
    {
        if (UnsupportedPlatform(options) is CCompileResult unsupported) return unsupported;
        bool micro = IsMicro(project);
        if (micro)
        {
            options ??= new CEmitterOptions();
            if (string.Equals(options.GarbageCollector, CEmitter.BoehmCollector, StringComparison.OrdinalIgnoreCase))
            {
                return new CCompileResult(new[]
                {
                    CompilerDiagnostic.Error(EmitErrorId,
                        "BoehmGC (--gc boehm) is not for a program of the Micro runtime (CS2X.CoreLib.C.Micro), which has no garbage collector: " +
                        "the program frees its objects itself (GC.Free). Leave the option out.")
                }, null);
            }
            if (options.CollectorMinimumAllocation != null)
            {
                return new CCompileResult(new[]
                {
                    CompilerDiagnostic.Error(EmitErrorId,
                        "The least allocation between two collections (--gc-min-allocation) is not for a program of the Micro runtime (CS2X.CoreLib.C.Micro), " +
                        "which has no garbage collector and never collects. Leave the option out.")
                }, null);
            }
            options.GarbageCollector = CEmitter.NoCollector;
            options.NoTryCatch = true;
        }
        // A library has the methods it exports: the loader takes them for roots, as it does Main.
        FrontEndResult front = FrontEnd.Load(project, (micro ? MicroAnalyzers : Analyzers)?.Invoke(), CEmitter.BuildSymbols(options), library: options?.Library != null);
        return Emit(front, outputDirectory, options);
    }

    /// <summary>A platform of a kind the C target has nothing for is refused before any work is done.</summary>
    private static CCompileResult? UnsupportedPlatform(CEmitterOptions? options)
    {
        Platform? platform = options?.Platform;
        string? refusal = platform == null ? null : Target.CannotBuildFor(platform);
        return refusal == null ? null : new CCompileResult(new[] { CompilerDiagnostic.Error(PlatformErrorId, refusal) }, null);
    }

    private static CCompileResult Emit(FrontEndResult front, string outputDirectory, CEmitterOptions? options)
    {
        var diagnostics = new List<CompilerDiagnostic>(front.Diagnostics);
        if (!front.Success || front.Program == null || front.Project == null) return new CCompileResult(diagnostics, null);

        try
        {
            CEmitResult emit = CEmitter.Emit(front.Program, front.Project, outputDirectory, options);
            return new CCompileResult(diagnostics, emit);
        }
        catch (CEmitException exception)
        {
            diagnostics.Add(CompilerDiagnostic.Error(EmitErrorId, exception.Message));
            return new CCompileResult(diagnostics, null);
        }
    }
}

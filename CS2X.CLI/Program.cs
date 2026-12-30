using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Core.Platforms;
using CS2X.Core.Targets;
using CS2X.Core.Tools;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using CS2X.Emitter.JS;
using CS2X.Emitter.Java;
using CS2X.Emitter.BrightScript;
using CS2X.Emitter.GLSL;
using CS2X.Emitter.Metal;
using CS2X.Emitter.HLSL;
using CS2X.Emitter.Python;

namespace CS2X.CLI;

/// <summary>
/// The cs2x command line: transpiles a C# project to a target (C, JavaScript, Java, Python or BrightScript)
/// for a platform and optionally builds and runs it. The target is the output, which the
/// compiler names ("--compiler javac" is Java, "--compiler js" JavaScript, "--compiler fxc" HLSL;
/// no compiler, or a C compiler, is C; "--target" names the graphics API of a shader build with its version, "--target d3d-11", and nothing else), the platform is what the program runs on
/// ("--platform win-11", "--platform es6", "--platform roku-9.4"), "--arch" names what the
/// output is made for (a processor, "--arch arm64";
/// "none" where no processor runs it; "hlsl" for shaders) and "--compiler" the tool that takes
/// the output. The version of a language has no option: it is part of the name of the
/// compiler ("--compiler javac-25") or of the architecture ("--arch hlsl-5.0"). Each of the
/// three means the same for every target (CS2X.Core.Targets.BuildSelection reads them).
/// Exit codes: 0 success, 1 errors in the C# program, 2 bad command line, 3 native build failed
/// or nothing was found that runs the program.
/// With --run the exit code of the program is returned.
/// </summary>
public static class Program
{
    /// <summary>
    /// The targets of this cs2x, one per emitter: what "--compiler" chooses among. The first is
    /// the one a command line without a compiler gets: C.
    /// </summary>
    public static IReadOnlyList<Target> Targets { get; } = new[] { CCompiler.Target, JSCompiler.Target, JavaCompiler.Target, PythonCompiler.Target, BrightScriptCompiler.Target, HlslCompiler.Target, GlslCompiler.Target, MetalCompiler.Target };

    private const int ExitSuccess = 0;
    private const int ExitCompileError = 1;
    private const int ExitUsage = 2;
    private const int ExitBuildError = 3;

    public static int Main(string[] args)
    {
        // Programs built by CS2X write UTF-8; pass their output on unchanged.
        try
        {
            Console.OutputEncoding = new System.Text.UTF8Encoding(false);
        }
        catch (IOException)
        {
        }

        if (args.Length == 0 || args[0] is "-h" or "--help" or "help" or "/?")
        {
            PrintUsage();
            return args.Length == 0 ? ExitUsage : ExitSuccess;
        }

        if (args[0] == "--version")
        {
            Console.WriteLine("cs2x " + (typeof(Program).Assembly.GetName().Version?.ToString(3) ?? "0.0.0"));
            return ExitSuccess;
        }

        if (args[0] == "toolchains") return ListToolchains();
        if (args[0] == "targets") return ListTargets();
        if (args[0] == "platforms") return ListPlatforms();

        string? project = null;
        // The project of a solution that is the program, where the solution has several.
        string? projectName = null;
        string? output = null;
        string? boehm = null;
        // One compiler for a run: another compiler is another run of cs2x.
        string? compiler = null;
        bool run = false;
        bool optimize = true;
        int optimizationLevel = 2;
        bool llvmJit = false;
        bool quiet = false;
        bool noTryCatch = false;
        // What "--output-type" and "--output-library" name, as they were written: what the run writes (a program, a
        // library, the source of either; the shaders or their sources), and the kind of a library. Null without the option.
        string? outputTypeWord = null, outputLibraryWord = null;

        // The configuration of C# the projects are read in ("--configuration"), as it was written. Null: Release.
        string? configuration = null;
        // The platform as it was named, or null for the one of this machine ("--platform auto", and no "--platform").
        string? platformName = null;
        // What "--arch" names, as it was written: a processor, none, or the architecture of a target (hlsl). Null without the option.
        string? architectureWord = null;
        string? graphicsApiWord = null;
        // What "--target-extension" names, as it was written, each value with its commas.
        var extensionWords = new List<string>();
        // What "--arch-vs" and "--arch-ps" name, as they were written: the version of HLSL of the vertex and of the pixel functions alone.
        string? vertexWord = null, pixelWord = null;
        var emitterOptions = new CEmitterOptions();
        var programArguments = new List<string>();

        // The options that only the C target has, as they were written, for a target that refuses them.
        var onlyC = new List<string>();

        // The options the Java target refuses, as they were written.
        var notForJava = new List<string>();

        // The options the Python target refuses, as they were written.
        var notForPython = new List<string>();

        // The options the BrightScript target refuses, as they were written.
        var notForBrightScript = new List<string>();

        // Every option, as it was written: the HLSL target refuses most of them.
        var options = new List<string>();

        for (int i = 0; i < args.Length; i++)
        {
            string argument = args[i];
            if (argument.StartsWith('-') && argument != "--") options.Add(argument);
            string? Next()
            {
                if (i + 1 < args.Length) return args[++i];
                Console.Error.WriteLine($"cs2x: option '{argument}' needs a value.");
                return null;
            }

            switch (argument)
            {
                case "--project":
                    if ((projectName = Next()) == null) return ExitUsage;
                    break;
                case "--configuration":
                    {
                        // Which configuration of the project it is, is said when the project is read (ProjectLoader.ResolveConfiguration).
                        string? value = Next();
                        if (value == null) return ExitUsage;
                        if (configuration != null)
                        {
                            Console.Error.WriteLine("cs2x: option '--configuration' is given twice. A run reads its projects in one configuration; another configuration is another run of cs2x.");
                            return ExitUsage;
                        }
                        if (value.Trim().Length == 0)
                        {
                            Console.Error.WriteLine("cs2x: option '--configuration' needs the name of a configuration: debug, release, or one the project defines.");
                            return ExitUsage;
                        }
                        configuration = value.Trim();
                        break;
                    }
                case "-o":
                case "--output":
                    if ((output = Next()) == null) return ExitUsage;
                    break;
                case "-c":
                case "--compiler":
                    {
                        string? value = Next();
                        if (value == null) return ExitUsage;
                        if (compiler != null)
                        {
                            Console.Error.WriteLine($"cs2x: option '{argument}' is given twice. A run builds with one compiler; another compiler is another run of cs2x.");
                            return ExitUsage;
                        }
                        if (value.Contains(','))
                        {
                            Console.Error.WriteLine($"cs2x: option '{argument}' names one compiler, and '{value}' is a list. A run builds with one compiler; another compiler is another run of cs2x.");
                            return ExitUsage;
                        }
                        // Every target has compilers: which names are its own is said when the target is known.
                        compiler = value.Trim();
                        break;
                    }
                case "--gc":
                    {
                        string? value = Next();
                        if (value == null) return ExitUsage;
                        emitterOptions.GarbageCollector = value;
                        onlyC.Add(argument);
                        notForJava.Add(argument);
                        notForPython.Add(argument);
                        notForBrightScript.Add(argument);
                        break;
                    }
                case "--bdwgc":
                    if ((boehm = Next()) == null) return ExitUsage;
                    onlyC.Add(argument);
                    notForJava.Add(argument);
                    notForPython.Add(argument);
                    notForBrightScript.Add(argument);
                    break;
                case "--gc-min-allocation":
                    {
                        string? value = Next();
                        if (value == null) return ExitUsage;
                        long least = CEmitter.MinimumAllocationLeast / 1024;
                        long most = CEmitter.MinimumAllocationMost / 1024;
                        if (!long.TryParse(value, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out long kilobytes)
                            || kilobytes < least || kilobytes > most)
                        {
                            Console.Error.WriteLine(
                                $"cs2x: '{value}' is not a least allocation between two collections. --gc-min-allocation takes a whole number of kilobytes " +
                                $"from {least} to {most}. Without it a program has 1024 (1 MB) on Windows, Linux and macOS platforms and 64 on hosted platforms.");
                            return ExitUsage;
                        }
                        emitterOptions.CollectorMinimumAllocation = kilobytes * 1024;
                        onlyC.Add(argument);
                        notForJava.Add(argument);
                        notForPython.Add(argument);
                        notForBrightScript.Add(argument);
                        break;
                    }
                case "--target":
                    {
                        // The graphics API of a shader build ("--target d3d"). It named the output once, which the
                        // compiler does now: what it is for is said when the target is known (BuildSelection.ResolveGraphicsApi).
                        string? value = Next();
                        if (value == null) return ExitUsage;
                        graphicsApiWord = value;
                        break;
                    }
                case "--target-extension":
                    {
                        // What the target writes only when it is named ("--target-extension gles-while-loop"), one name or several
                        // with commas. Which names the target has is said when the target is known (BuildSelection.ResolveExtensions).
                        string? value = Next();
                        if (value == null) return ExitUsage;
                        extensionWords.Add(value);
                        break;
                    }
                case "--arch-vs":
                case "--arch-ps":
                    {
                        // The version of HLSL of one stage alone ("--arch-vs hlsl-3.0 --arch-ps hlsl-2.0"), which Direct3D 9
                        // takes. What it is, is said when the target is known.
                        string? value = Next();
                        if (value == null) return ExitUsage;
                        if (argument == HlslCompiler.VertexOption) vertexWord = value;
                        else pixelWord = value;
                        break;
                    }
                case "--output-type": // OutputSelection.TypeOption
                case "--output-library": // OutputSelection.LibraryOption
                    {
                        // What the run writes, and the kind of a library. Which words the target takes is said when it is known (OutputSelection.Resolve).
                        string? value = Next();
                        if (value == null) return ExitUsage;
                        if ((argument == OutputSelection.TypeOption ? outputTypeWord : outputLibraryWord) != null)
                        {
                            Console.Error.WriteLine($"cs2x: option '{argument}' is given twice. A run writes one output; another output is another run of cs2x.");
                            return ExitUsage;
                        }
                        if (argument == OutputSelection.TypeOption) outputTypeWord = value.Trim();
                        else outputLibraryWord = value.Trim();
                        break;
                    }
                case "--platform":
                    {
                        string? value = Next();
                        if (value == null) return ExitUsage;
                        // "auto" is the platform of this machine, which is also what a command line without the option means.
                        if (string.Equals(value, PlatformCatalog.AutoName, StringComparison.OrdinalIgnoreCase))
                        {
                            platformName = null;
                            break;
                        }
                        if (!PlatformCatalog.IsName(value))
                        {
                            // A word is said to be what it is: a target, what was a platform once (java-25, chrome-41), or nothing known.
                            Console.Error.WriteLine("cs2x: " + BuildSelection.NotAPlatform(Targets, value));
                            return ExitUsage;
                        }
                        platformName = value;
                        break;
                    }
                case "--arch":
                    {
                        string? value = Next();
                        if (value == null) return ExitUsage;
                        // A processor, none where there is none, or the architecture of a target (hlsl, hlsl-5.0). Whether it fits the
                        // platform and the target is said when both are known.
                        if (!BuildSelection.IsArchitectureWord(Targets, value))
                        {
                            Console.Error.WriteLine($"cs2x: unknown processor '{value}' (--arch). {BuildSelection.ArchitectureWords(Targets)}");
                            return ExitUsage;
                        }
                        architectureWord = value;
                        break;
                    }
                case "--multi-file":
                    emitterOptions.OutputMode = COutputMode.MultipleFiles;
                    onlyC.Add(argument);
                    notForPython.Add(argument);
                    notForBrightScript.Add(argument);
                    break;
                case "--single-file":
                    emitterOptions.OutputMode = COutputMode.SingleFile;
                    notForJava.Add(argument);
                    break;
                case "--run":
                    run = true;
                    break;
                case "--debug":
                    optimize = false;
                    break;
                case "--optimization-level":
                    {
                        string? value = Next();
                        if (value == null) return ExitUsage;
                        if (value is "0" or "1" or "2" or "3") optimizationLevel = value[0] - '0';
                        else
                        {
                            Console.Error.WriteLine($"cs2x: unknown optimization level '{value}'. It is --optimization-level 0, 1, 2 or 3.");
                            return ExitUsage;
                        }
                        onlyC.Add(argument);
                        notForJava.Add(argument);
                        notForPython.Add(argument);
                        notForBrightScript.Add(argument);
                        break;
                    }
                case "--llvm-jit":
                    llvmJit = true;
                    onlyC.Add(argument);
                    notForJava.Add(argument);
                    notForPython.Add(argument);
                    notForBrightScript.Add(argument);
                    break;
                case "--null-checks":
                    emitterOptions.NullChecks = true;
                    break;
                case "--bounds-checks":
                    emitterOptions.BoundsChecks = true;
                    break;
                case "--cast-checks":
                    emitterOptions.CastChecks = true;
                    break;
                case "--arithmetic-checks":
                    emitterOptions.ArithmeticChecks = true;
                    break;
                case "--argument-checks":
                    emitterOptions.ArgumentChecks = true;
                    break;
                case "--checks":
                    emitterOptions.EnableAllChecks();
                    break;
                case "--stack-nulling":
                    emitterOptions.StackNulling = true;
                    break;
                case "--collections":
                    {
                        string? value = Next();
                        if (value == null) return ExitUsage;
                        if (value == "speed") emitterOptions.Collections = CCollectionLayout.Speed;
                        else if (value == "memory") emitterOptions.Collections = CCollectionLayout.Memory;
                        else
                        {
                            Console.Error.WriteLine($"cs2x: unknown layout of collections '{value}'. It is --collections speed or --collections memory.");
                            return ExitUsage;
                        }
                        onlyC.Add(argument);
                        notForJava.Add(argument);
                        notForPython.Add(argument);
                        notForBrightScript.Add(argument);
                        break;
                    }

                case "--no-simd":
                    emitterOptions.Simd = false;
                    onlyC.Add(argument);
                    notForJava.Add(argument);
                    notForPython.Add(argument);
                    notForBrightScript.Add(argument);
                    break;
                case "--simd-level":
                    {
                        string? value = Next();
                        if (value == null) return ExitUsage;
                        if (CEmitter.ParseSimdLevel(value) is not CSimdLevel level)
                        {
                            Console.Error.WriteLine($"cs2x: unknown SIMD level '{value}'. It is {CEmitter.SimdLevelOption} {string.Join(", ", CEmitter.SimdLevelNames)}.");
                            return ExitUsage;
                        }
                        emitterOptions.SimdLevel = level;
                        onlyC.Add(argument);
                        notForJava.Add(argument);
                        notForPython.Add(argument);
                        notForBrightScript.Add(argument);
                        break;
                    }

                case "--simd-vector":
                    {
                        // One or more "type=set". The option can be given again for other types; a type is put on a set once.
                        string? value = Next();
                        if (value == null) return ExitUsage;
                        if (CEmitter.ParseSimdVectorChoices(value, out string? choiceProblem) is not { } choices)
                        {
                            Console.Error.WriteLine("cs2x: " + char.ToLowerInvariant(choiceProblem![0]) + choiceProblem.Substring(1));
                            return ExitUsage;
                        }
                        foreach ((CEmitter.SimdVectorType type, CSimdSet set) in choices)
                        {
                            if (type.Given(emitterOptions) != null)
                            {
                                Console.Error.WriteLine($"cs2x: {type.Key} is put on an instruction set more than once ({argument}).");
                                return ExitUsage;
                            }
                            type.Give(emitterOptions, set);
                        }
                        onlyC.Add(argument);
                        notForJava.Add(argument);
                        notForPython.Add(argument);
                        notForBrightScript.Add(argument);
                        break;
                    }

                case "--simd-extension":
                    {
                        // One or more names. Whether the build can have them is said when the platform is known (CEmitter.SimdProblem).
                        string? value = Next();
                        if (value == null) return ExitUsage;
                        if (CEmitter.ParseSimdExtensions(value, out string? extensionProblem) is not { } extensions)
                        {
                            Console.Error.WriteLine("cs2x: " + char.ToLowerInvariant(extensionProblem![0]) + extensionProblem.Substring(1));
                            return ExitUsage;
                        }
                        emitterOptions.SimdExtensions.AddRange(extensions);
                        onlyC.Add(argument);
                        notForJava.Add(argument);
                        notForPython.Add(argument);
                        notForBrightScript.Add(argument);
                        break;
                    }

                case "--thread-emulation":
                    // The target brightscript takes it as well: it emulates the threads of every program that can start one.
                    emitterOptions.ThreadEmulation = CThreadEmulation.Best;
                    onlyC.Add(argument);
                    notForJava.Add(argument);
                    notForPython.Add(argument);
                    break;
                case "--thread-emulation=stackful":
                    emitterOptions.ThreadEmulation = CThreadEmulation.Stackful;
                    onlyC.Add(argument);
                    notForJava.Add(argument);
                    notForPython.Add(argument);
                    notForBrightScript.Add(argument);
                    break;
                case "--thread-emulation=nested":
                    emitterOptions.ThreadEmulation = CThreadEmulation.Nested;
                    onlyC.Add(argument);
                    notForJava.Add(argument);
                    notForPython.Add(argument);
                    break;
                case "--no-try-catch":
                    noTryCatch = true;
                    break;
                case "-q":
                case "--quiet":
                    quiet = true;
                    break;
                case "--":
                    programArguments.AddRange(args.Skip(i + 1));
                    i = args.Length;
                    break;
                default:
                    if (argument.StartsWith("--thread-emulation=", StringComparison.Ordinal))
                    {
                        Console.Error.WriteLine($"cs2x: unknown kind of thread emulation in '{argument}'. It is --thread-emulation, --thread-emulation=stackful or --thread-emulation=nested.");
                        return ExitUsage;
                    }
                    if (argument.StartsWith('-'))
                    {
                        Console.Error.WriteLine($"cs2x: unknown option '{argument}'. Run 'cs2x --help' for the options.");
                        return ExitUsage;
                    }
                    if (project != null)
                    {
                        Console.Error.WriteLine("cs2x: only one project can be given.");
                        return ExitUsage;
                    }
                    project = argument;
                    break;
            }
        }

        if (project == null)
        {
            Console.Error.WriteLine("cs2x: no project given. Run 'cs2x --help' for the options.");
            return ExitUsage;
        }

        // The compiler names the output: javac is a Java program, fxc a shader, and no compiler or a C compiler a C program.
        Target target = BuildSelection.TargetOf(Targets, compiler);

        // A word no target has as a compiler is no compiler: it is not looked for as a C compiler on this machine.
        if (BuildSelection.UnknownCompiler(Targets, compiler) is string unknownCompiler)
        {
            Console.Error.WriteLine("cs2x: " + unknownCompiler);
            return ExitUsage;
        }

        // A program without try and catch: the BrightScript target can build one, and no other target yet.
        // The shader targets say themselves why they have no such option: a shader has no exceptions at all.
        if (noTryCatch && !ReferenceEquals(target, BrightScriptCompiler.Target) && !ReferenceEquals(target, HlslCompiler.Target) && !ReferenceEquals(target, GlslCompiler.Target) && !ReferenceEquals(target, MetalCompiler.Target))
        {
            Console.Error.WriteLine($"cs2x: option '--no-try-catch' is not for target '{target.Name}': a program without try and catch can only be built for the target brightscript.");
            return ExitUsage;
        }

        // The compiler, the platform and its architecture are read in one place for every target (BuildSelection), so that
        // each option means the same whatever the target is. The platform is the one that is named, for the processor that
        // is named or for the one of this machine; without a name ("--platform auto" too) it is this machine, or the
        // platform of the target where its platforms are no systems (JavaScript: es6; BrightScript: a Roku device). The
        // target then says whether it has anything for the platform. The version of the language (the standard) is part
        // of the name of the compiler (javac-25, cpython-2.7) or of the architecture (hlsl-3.0), and the one of the target
        // where neither names one. A word that is no compiler of any target was refused above (BuildSelection.UnknownCompiler); which of
        // the C compilers builds for a platform, and whether this machine has it, is for the C toolchain to say.
        LanguageStandard? standard = null;
        string? selectionError = null;
        LanguageStandard? byArchitecture = null;
        // "--target" is the graphics API of a shader build in one of its versions (d3d-9, opengl-3.3), and an error with
        // any other target. What the word is, is said first; whether the API takes the version of the language is said
        // when that version is known, below. Without the option the API is the oldest one of the compiler that takes the
        // version; with the option and without a version, the version is the one of the API.
        GraphicsApi? graphicsApi = BuildSelection.ResolveGraphicsApi(target, Targets, graphicsApiWord, compiler, null, out _, out selectionError);
        // A C compiler may be named with its version (gcc-14, msvc-14.29), and so may a compiler of HLSL (fxc-10.0.22621,
        // dxc-1.9, fxc-9.29): the name is the compiler, as it is without one, and the version says which one of this
        // machine builds. The compiler of a hosted platform has no version, and no other target has compilers with one.
        CompilerVersion? compilerVersion = null;
        if (selectionError == null && !ReferenceEquals(target, CCompiler.Target)) compiler = BuildSelection.ResolveCompiler(target, compiler, namesAreOpen: false, out standard, out compilerVersion, out selectionError);
        if (selectionError == null && ReferenceEquals(target, CCompiler.Target)) compiler = BuildSelection.ResolveCompiler(target, compiler, namesAreOpen: true, out _, out compilerVersion, out selectionError);
        if (selectionError == null) emitterOptions.Platform = BuildSelection.ResolvePlatform(target, Targets, platformName, architectureWord, out byArchitecture, out selectionError);
        standard ??= byArchitecture;
        // The version of each stage, for HLSL alone: a stage that names none has the one of "--arch", and without that
        // the one the other stage names. The graphics API is then found for the lower of the two, which both have.
        HlslStandard? vertexStandard = null, pixelStandard = null;
        if (selectionError == null && (vertexWord != null || pixelWord != null))
        {
            selectionError = StageVersions(target, vertexWord, pixelWord, (standard ?? byArchitecture) as HlslStandard, out vertexStandard, out pixelStandard);
            if (selectionError == null) standard = vertexStandard!.IsAtLeast(pixelStandard!) ? pixelStandard : vertexStandard;
        }
        // Different versions for the two stages with a graphics API that is named: what that API makes of the pair is said first.
        if (selectionError == null && vertexStandard != null && graphicsApi != null && graphicsApiWord != null) selectionError = HlslCompiler.CannotMix(vertexStandard, pixelStandard!, graphicsApi);
        if (selectionError == null && target.GraphicsApis.Count > 0)
        {
            graphicsApi = BuildSelection.ResolveGraphicsApi(target, Targets, graphicsApiWord, compiler, standard, out LanguageStandard? withApi, out selectionError);
            standard = withApi;
            // Different versions for the two stages are for Direct3D 9 alone.
            if (selectionError == null && graphicsApi != null && vertexStandard != null) selectionError = HlslCompiler.CannotMix(vertexStandard, pixelStandard!, graphicsApi);
        }
        // A platform that is named has the graphics API of the build, or the two do not go together.
        if (selectionError == null && graphicsApi != null && emitterOptions.Platform != null && BuildSelection.NamesPlatform(platformName))
        {
            selectionError = BuildSelection.ApiNotOnPlatform(target, graphicsApi, graphicsApiWord != null, compiler, emitterOptions.Platform);
        }
        standard ??= target.DefaultStandardOf(compiler);
        // The extensions of the target that are on, each an error where the target or the version of the language has no such thing.
        IReadOnlyList<TargetExtension>? targetExtensions = null;
        if (selectionError == null) targetExtensions = BuildSelection.ResolveExtensions(target, Targets, extensionWords, standard, graphicsApi, out selectionError);
        // What the run writes: a program without the option, or the built shaders of a shader target.
        OutputSelection? selection = null;
        if (selectionError == null) selection = OutputSelection.Resolve(target, outputTypeWord, outputLibraryWord, emitterOptions.Platform, out selectionError);
        if (selectionError != null || selection == null)
        {
            Console.Error.WriteLine("cs2x: " + selectionError);
            return ExitUsage;
        }

        // Only a program is run: a library has a host that runs it, and the source alone is not built.
        if (run && selection.Type != OutputType.Executable && target.StartsAtMain)
        {
            Console.Error.WriteLine(selection.IsSource
                ? $"cs2x: option '--run' is not for a build with {selection.Option}: it writes the source and does not run the compiler, and --run needs the program built. Leave one of them out."
                : $"cs2x: option '--run' is not for a build with {selection.Option}: a library is run by the host that loads it. Leave one of them out.");
            return ExitUsage;
        }

        // A program as LLVM IR is a launcher that compiles the program when it starts: a library has no launcher.
        if (llvmJit && selection.IsLibrary)
        {
            Console.Error.WriteLine($"cs2x: option '--llvm-jit' is not for a build with {selection.Option}: a program as LLVM IR is started by a launcher that compiles it, and a library is loaded by its host. Leave one of them out.");
            return ExitUsage;
        }

        if (ReferenceEquals(target, JSCompiler.Target))
        {
            return BuildJavaScript(project, projectName, configuration, output, emitterOptions, onlyC, compiler, selection, run, debug: !optimize, quiet, programArguments);
        }

        if (ReferenceEquals(target, JavaCompiler.Target))
        {
            return BuildJava(project, projectName, configuration, output, emitterOptions, (JavaStandard?)standard, notForJava, compiler, selection, run, debug: !optimize, quiet, programArguments);
        }

        if (ReferenceEquals(target, PythonCompiler.Target))
        {
            return BuildPython(project, projectName, configuration, output, emitterOptions, (PythonStandard?)standard, notForPython, compiler, selection, run, debug: !optimize, quiet, programArguments);
        }

        if (ReferenceEquals(target, BrightScriptCompiler.Target))
        {
            return BuildBrightScript(project, projectName, configuration, output, emitterOptions, notForBrightScript, compiler, selection, noTryCatch, run, debug: !optimize, quiet, programArguments);
        }

        if (ReferenceEquals(target, HlslCompiler.Target))
        {
            return BuildHlsl(project, projectName, configuration, output, emitterOptions.Platform, (HlslStandard?)standard, vertexStandard, pixelStandard, graphicsApi, targetExtensions!, options, compiler, compilerVersion, selection, debug: !optimize, quiet);
        }

        if (ReferenceEquals(target, GlslCompiler.Target))
        {
            return BuildGlsl(project, projectName, configuration, output, emitterOptions.Platform, (GlslStandard?)standard, graphicsApi, targetExtensions!, options, compiler, selection, debug: !optimize, quiet);
        }

        if (ReferenceEquals(target, MetalCompiler.Target))
        {
            return BuildMetal(project, projectName, configuration, output, emitterOptions.Platform, (MslStandard?)standard, graphicsApi, options, compiler, selection, debug: !optimize, quiet);
        }

        if (!string.Equals(emitterOptions.GarbageCollector, CEmitter.PortableCollector, StringComparison.OrdinalIgnoreCase)
            && !string.Equals(emitterOptions.GarbageCollector, CEmitter.BoehmCollector, StringComparison.OrdinalIgnoreCase))
        {
            Console.Error.WriteLine($"cs2x: garbage collector '{emitterOptions.GarbageCollector}' is not supported. It is --gc {CEmitter.PortableCollector} or --gc {CEmitter.BoehmCollector}.");
            return ExitUsage;
        }

        // The least allocation between two collections is PortableGC's: BoehmGC has its own rule, and no option of CS2X changes it.
        if (emitterOptions.CollectorMinimumAllocation != null && !string.Equals(emitterOptions.GarbageCollector, CEmitter.PortableCollector, StringComparison.OrdinalIgnoreCase))
        {
            Console.Error.WriteLine(
                "cs2x: option '--gc-min-allocation' is not for BoehmGC (--gc boehm): it sets the least a program allocates between two collections of PortableGC. " +
                "BoehmGC decides by its own rule when to collect. Leave the option out, or build with PortableGC, which is the default.");
            return ExitUsage;
        }

        // A level that optimizes is for an optimized build. Level 0 is what a debug build has, and level 2 is what it is not
        // given either way, so neither is an error there.
        if (optimizationLevel is 1 or 3 && !optimize)
        {
            Console.Error.WriteLine($"cs2x: option '--optimization-level {optimizationLevel}' is not for a build with --debug, which is built without optimization. Leave one of them out.");
            return ExitUsage;
        }

        if (target.CannotBuildFor(emitterOptions.Platform!) is string unsupported)
        {
            Console.Error.WriteLine("cs2x: " + unsupported);
            return ExitUsage;
        }

        // The options for SIMD become what the build has here. "--no-simd" is the master switch: wherever it is
        // on the command line, the level, the instruction sets of the vector types and the extensions are taken
        // away, as if they had not been written. The level then gives every vector type that was not put on a
        // set the one it has for it.
        emitterOptions.ApplyNoSimd();
        emitterOptions.ApplySimdLevel();

        // A level, a set and an extension are each a matter of one kind of processor.
        if (CEmitter.SimdProblem(emitterOptions, emitterOptions.Platform!) is string simdProblem)
        {
            Console.Error.WriteLine("cs2x: " + char.ToLowerInvariant(simdProblem[0]) + simdProblem.Substring(1));
            return ExitUsage;
        }

        // No compiler names the C target, and a build that is not the source alone is built: with the first compiler that
        // builds for the platform, which is what "auto" names.
        if (!selection.IsSource) compiler ??= "auto";

        // A program as LLVM IR is built with Clang: the option names the compiler where the command line names none.
        if (llvmJit && compiler is null or "auto") compiler = "clang";

        ProgramSource? source = ResolveProgram(project, projectName, configuration, CCompiler.Target, null);
        if (source == null) return ExitCompileError;
        string projectFile = source.ProjectFile;

        output ??= Path.Combine(Path.GetDirectoryName(projectFile)!, "obj", "cs2x");

        // A library is the same program with CS2X_Main in place of main; its kind is one macro of the C.
        emitterOptions.Library = selection.IsLibrary ? selection.Kind : null;

        CCompileResult compiled = CCompiler.Compile(projectFile, output, emitterOptions, source.Properties);
        foreach (CompilerDiagnostic diagnostic in compiled.Diagnostics)
        {
            // Standard output is reserved for the program's own output when --run is used.
            Console.Error.WriteLine(diagnostic);
        }
        if (!compiled.Success || compiled.Emit == null)
        {
            Console.Error.WriteLine($"cs2x: {compiled.Diagnostics.Count(d => d.IsError)} error(s). No C code was generated.");
            return ExitCompileError;
        }

        if (!quiet)
        {
            if (compiled.Emit.SourceFiles.Count == 1)
            {
                Console.WriteLine("cs2x: wrote " + compiled.Emit.SourceFiles[0]);
            }
            else
            {
                Console.WriteLine($"cs2x: wrote {compiled.Emit.SourceFiles.Count} C files and {compiled.Emit.HeaderFiles.Count} headers to {compiled.Emit.OutputDirectory}");
                Console.WriteLine($"cs2x: they are listed in {Path.Combine(compiled.Emit.OutputDirectory, CEmitter.ManifestFileName)}");
            }
        }
        // The source alone: no compiler is looked for, and one that is named only names the target.
        if (selection.IsSource || compiler == null) return ExitSuccess;

        // The compiler of a hosted platform is given what its platform is built with.
        if (optimize && optimizationLevel != 2 && compiled.Emit.PlatformSettings.Platform is HostedPlatform)
        {
            Console.Error.WriteLine(
                $"cs2x: option '--optimization-level {optimizationLevel}' is not for platform '{compiled.Emit.PlatformSettings.Platform.FullName}': the compiler of a hosted platform is given -O2. " +
                "The option is for the C compilers of Windows, Linux and macOS platforms.");
            return ExitBuildError;
        }

        // The compiler is looked up for the platform: of several Visual C++ versions on a machine,
        // the one that produces programs for the platform's system and architecture is used.
        // A hosted platform has one compiler, its own; "auto" is that one.
        Platform platform = compiled.Emit.PlatformSettings.Platform;
        IEnumerable<string> SearchNotes() => platform is HostedPlatform hosted
            ? new[] { CToolchainLocator.HostedNote(hosted) }.Where(note => note.Length > 0)
            : CToolchainLocator.SearchNotes;
        CToolchain? toolchain;
        // What a version that names no compiler of this machine says: the versions the machine has.
        string? versionNotFound = null;
        if (compiler == "auto")
        {
            // The first compiler that can build for the platform, one whose libraries are made for its system before one
            // that builds it with a note (CToolchain.OlderPlatformNote); when none can, the first one says why.
            IReadOnlyList<CToolchain> candidates = CToolchainLocator.FindAllFor(platform);
            toolchain = candidates.FirstOrDefault(each => each.CannotBuildFor(platform) == null && !each.IsNewerThan(platform))
                ?? candidates.FirstOrDefault(each => each.CannotBuildFor(platform) == null) ?? candidates.FirstOrDefault();
        }
        else
        {
            // GCC is not a compiler for a Windows platform: refused by its name, whether this machine has one or not.
            if (CToolchainLocator.NotFor(compiler, platform) is string notFor)
            {
                Console.Error.WriteLine("cs2x: " + notFor);
                return ExitBuildError;
            }
            // With its version it is the newest compiler of that version, and never another one: the choice a platform makes
            // among the compilers of a name (the Visual C++ of its time, the first on PATH) is for a name without a version.
            toolchain = compilerVersion == null
                ? CToolchainLocator.Find(compiler, platform)
                : CToolchainLocator.Find(compiler, compilerVersion, platform, out versionNotFound);
        }
        if (toolchain == null)
        {
            Console.Error.WriteLine(compiler == "auto"
                ? (platform is HostedPlatform ? $"cs2x: the C compiler for platform '{platform.FullName}' was not found." : "cs2x: no C compiler was found.")
                : compilerVersion != null ? $"cs2x: C compiler '{compiler}-{compilerVersion}' was not found. {versionNotFound}"
                : $"cs2x: C compiler '{compiler}' was not found.");
            foreach (string note in SearchNotes()) Console.Error.WriteLine("  " + note);
            // The C is there: a build that wants nothing more says so.
            Console.Error.WriteLine($"  The C source was written. A build with {OutputSelection.TypeOption} {OutputSelection.NameOf(selection.IsLibrary ? OutputType.LibrarySource : OutputType.ExecutableSource)} writes it alone and looks for no compiler.");
            return ExitBuildError;
        }

        // A program as LLVM IR: Clang, and the platforms the launcher is written for.
        if (llvmJit && CBuilder.LlvmJitRefusal(compiled.Emit, toolchain) is string refusal)
        {
            Console.Error.WriteLine("cs2x: " + char.ToLowerInvariant(refusal[0]) + refusal.Substring(1));
            return ExitBuildError;
        }

        // Visual C++ has no level above /O2.
        if (optimizationLevel == 3 && toolchain.Kind == CCompilerKind.Msvc)
        {
            Console.Error.WriteLine(
                "cs2x: option '--optimization-level 3' is for GCC and Clang, which are given -O3. Visual C++ has no level above /O2: " +
                "build with --compiler clang, or leave the option out.");
            return ExitBuildError;
        }

        CBuildResult built = CBuilder.Build(compiled.Emit, toolchain, new CBuildOptions { Optimize = optimize, OptimizationLevel = optimizationLevel, LlvmJit = llvmJit, BoehmDirectory = boehm, HostFiles = platform is HostedPlatform });
        if (!built.Success || built.ExecutablePath == null)
        {
            Console.Error.WriteLine($"cs2x: building with {toolchain.Name} failed.");
            Console.Error.Write(built.Log);
            return ExitBuildError;
        }
        if (!quiet)
        {
            if (toolchain.ChoiceNote is string choice) Console.WriteLine("cs2x: note: " + char.ToLowerInvariant(choice[0]) + choice.Substring(1));
            if (toolchain.OlderPlatformNote(platform) is string olderPlatform) Console.WriteLine("cs2x: note: " + olderPlatform);
            // A compiler that was named with its version says the whole version that built.
            Console.WriteLine($"cs2x: built {built.ExecutablePath} with {(compilerVersion != null ? toolchain.NameAndVersion : toolchain.Name)}");
            if (built.HostPage != null) Console.WriteLine($"cs2x: {built.HostPage} loads the program in its host");
            if (built.IsLibrary)
            {
                // What a host needs of a library, and for a static one what it links besides.
                if (built.ImportLibrary != null) Console.WriteLine($"cs2x: its import library: {built.ImportLibrary}");
                if (built.LibraryHeader != null) Console.WriteLine($"cs2x: its header: {built.LibraryHeader}");
                if (selection.Kind == LibraryKind.Static)
                {
                    Console.WriteLine(built.HostLinks.Count > 0
                        ? $"cs2x: the program of a host links the library and, behind it: {string.Join(" ", built.HostLinks)}"
                        : "cs2x: the program of a host links the library and nothing more for it");
                }
                else
                {
                    Console.WriteLine(built.ImportLibrary != null
                        ? "cs2x: the program of a host links the import library and has the library next to itself when it runs"
                        : "cs2x: the program of a host links the library and finds it by its run path when it runs");
                }
            }
        }

        if (!run) return ExitSuccess;
        if (built.RunCommand.Count == 0)
        {
            Console.Error.WriteLine("cs2x: the program was built and cannot be run here. " + built.CannotRun);
            return ExitBuildError;
        }
        ProcessResult result = built.Run(programArguments, TimeSpan.FromMinutes(10));
        Console.Out.Write(result.StandardOutput);
        Console.Error.Write(result.StandardError);
        if (result.TimedOut)
        {
            Console.Error.WriteLine("cs2x: the program did not finish within the time limit.");
            return ExitBuildError;
        }
        return result.ExitCode;
    }

    /// <summary>Why an option of the C target is not one of the JS target.</summary>
    private static string NotForJavaScript(string option)
    {
        string reason = option switch
        {
            "--gc" or "--bdwgc" or "--gc-min-allocation" => "the garbage collector of a JavaScript program is the one of the JavaScript engine that runs it",
            "--multi-file" => "a JavaScript program is always one file",
            "--collections" => "the collections of a JavaScript program have one layout, the one of the target",
            "--optimization-level" => "JavaScript is not compiled: the JavaScript engine that runs the program optimizes it",
            "--llvm-jit" => "JavaScript is not compiled: the JavaScript engine that runs the program compiles it",
            "--no-simd" => "a JavaScript program computes the vector types in JavaScript: it has no SIMD to turn off",
            "--simd-level" or "--simd-vector" or "--simd-extension" =>
                "a JavaScript program is not built for a processor: the JavaScript engine that runs it decides which instructions compute it",
            _ => "a JavaScript program has one thread"
        };
        return $"cs2x: option '{option}' is not for target 'js': {reason}.";
    }

    /// <summary>"cs2x --compiler js": writes the program as one JavaScript file, and runs it with node.js for --run.</summary>
    private static int BuildJavaScript(string project, string? projectName, string? configuration, string? output, CEmitterOptions given, List<string> onlyC, string? compiler, OutputSelection selection, bool run, bool debug, bool quiet, List<string> programArguments)
    {
        if (onlyC.Count > 0)
        {
            Console.Error.WriteLine(NotForJavaScript(onlyC[0]));
            return ExitUsage;
        }

        // The platform is the level of the language (es6, also without --platform). The compiler is js for a program
        // for every engine of that level, or the compiler of one engine (js-chrome-41), which the program is then for alone.
        Target target = JSCompiler.Target;
        if (!AcceptsCompiler(target, ref compiler)) return ExitUsage;
        Platform platform = given.Platform!;
        if (target.CannotBuildFor(platform) is string unsupported)
        {
            Console.Error.WriteLine("cs2x: " + unsupported);
            return ExitUsage;
        }

        var options = new JSEmitterOptions
        {
            Platform = platform,
            Engine = JSEngine.Find(compiler),
            Library = selection.IsLibrary,
            Debug = debug,
            NullChecks = given.NullChecks,
            BoundsChecks = given.BoundsChecks,
            CastChecks = given.CastChecks,
            ArithmeticChecks = given.ArithmeticChecks,
            ArgumentChecks = given.ArgumentChecks,
            StackNulling = given.StackNulling
        };

        ProgramSource? source = ResolveProgram(project, projectName, configuration, JSCompiler.Target, JSCompiler.BuildProperties);
        if (source == null) return ExitCompileError;
        string projectFile = source.ProjectFile;

        output ??= Path.Combine(Path.GetDirectoryName(projectFile)!, "obj", "cs2x");

        JSCompileResult compiled = JSCompiler.Compile(projectFile, output, options, source.Properties);
        foreach (CompilerDiagnostic diagnostic in compiled.Diagnostics)
        {
            // Standard output is reserved for the program's own output when --run is used.
            Console.Error.WriteLine(diagnostic);
        }
        if (!compiled.Success || compiled.Emit == null)
        {
            Console.Error.WriteLine($"cs2x: {compiled.Diagnostics.Count(d => d.IsError)} error(s). No JavaScript was generated.");
            return ExitCompileError;
        }

        if (!quiet)
        {
            Console.WriteLine("cs2x: wrote " + compiled.Emit.ScriptFile);
            if (compiled.Emit.PageFile != null) Console.WriteLine($"cs2x: {compiled.Emit.PageFile} loads the program in a browser");
            if (selection.IsLibrary) Console.WriteLine($"cs2x: a library: its host loads the file and calls CS2X_Main of the object it gives (require in node.js, the global {compiled.Emit.ProgramName} elsewhere)");
        }
        if (!run) return ExitSuccess;

        if (JSRunner.FindNode() == null)
        {
            Console.Error.WriteLine("cs2x: the program was written and cannot be run here. " + JSRunner.MissingNodeMessage());
            return ExitBuildError;
        }
        ProcessResult result = JSRunner.Run(compiled.Emit, programArguments, TimeSpan.FromMinutes(10));
        Console.Out.Write(result.StandardOutput);
        Console.Error.Write(result.StandardError);
        if (result.TimedOut)
        {
            Console.Error.WriteLine("cs2x: the program did not finish within the time limit.");
            return ExitBuildError;
        }
        return result.ExitCode;
    }

    /// <summary>Why an option is not one of the Java target.</summary>
    private static string NotForJava(string option)
    {
        string reason = option switch
        {
            "--gc" or "--bdwgc" or "--gc-min-allocation" => "the garbage collector of a Java program is the one of the Java virtual machine that runs it",
            "--single-file" => "a Java program is one .java file for each type, which is what --multi-file means",
            "--collections" => "the collections of a Java program have one layout, the one of the target",
            "--optimization-level" => "the Java virtual machine that runs a Java program optimizes it",
            "--llvm-jit" => "the Java virtual machine that runs a Java program compiles it",
            "--no-simd" => "a Java program computes the vector types in Java: it has no SIMD to turn off",
            "--simd-level" or "--simd-vector" or "--simd-extension" =>
                "the Java virtual machine that runs a Java program decides which instructions compute it",

            _ => "a Java program does not emulate threads"
        };
        return $"cs2x: option '{option}' is not for target 'java': {reason}.";
    }

    /// <summary>
    /// "cs2x --compiler javac": writes the program as Java source, one file for each type, and the
    /// JDK compiles it into one .jar, unless the source alone is asked for (--output-type exe-source); --run runs the .jar.
    /// </summary>
    private static int BuildJava(string project, string? projectName, string? configuration, string? output, CEmitterOptions given, JavaStandard? standard, List<string> refused, string? compiler, OutputSelection selection, bool run, bool debug, bool quiet, List<string> programArguments)
    {
        if (refused.Count > 0)
        {
            Console.Error.WriteLine(NotForJava(refused[0]));
            return ExitUsage;
        }
        if (!AcceptsCompiler(JavaCompiler.Target, ref compiler)) return ExitUsage;

        // The platform was found as the one of a C program is: the system that is named and its processor, or this
        // machine without --platform. The release of Java is no platform: it is part of the name of the compiler
        // (javac-25).
        Target target = JavaCompiler.Target;
        Platform platform = given.Platform!;
        if (target.CannotBuildFor(platform) is string unsupported)
        {
            Console.Error.WriteLine("cs2x: " + unsupported);
            return ExitUsage;
        }

        var options = new JavaEmitterOptions
        {
            Platform = platform,
            Standard = standard,
            Library = selection.IsLibrary,
            Debug = debug,
            NullChecks = given.NullChecks,
            BoundsChecks = given.BoundsChecks,
            CastChecks = given.CastChecks,
            ArithmeticChecks = given.ArithmeticChecks,
            ArgumentChecks = given.ArgumentChecks,
            StackNulling = given.StackNulling
        };

        ProgramSource? source = ResolveProgram(project, projectName, configuration, JavaCompiler.Target, JavaCompiler.BuildProperties);
        if (source == null) return ExitCompileError;
        string projectFile = source.ProjectFile;

        output ??= Path.Combine(Path.GetDirectoryName(projectFile)!, "obj", "cs2x");

        JavaCompileResult compiled = JavaCompiler.Compile(projectFile, output, options, source.Properties);
        foreach (CompilerDiagnostic diagnostic in compiled.Diagnostics)
        {
            // Standard output is reserved for the program's own output when --run is used.
            Console.Error.WriteLine(diagnostic);
        }
        if (!compiled.Success || compiled.Emit == null)
        {
            Console.Error.WriteLine($"cs2x: {compiled.Diagnostics.Count(d => d.IsError)} error(s). No Java code was generated.");
            return ExitCompileError;
        }

        if (!quiet)
        {
            Console.WriteLine($"cs2x: wrote {compiled.Emit.SourceFiles.Count} Java files to {compiled.Emit.SourceDirectory}");
            Console.WriteLine($"cs2x: they are listed in {compiled.Emit.SourceList}");
            if (selection.IsLibrary)
            {
                Console.WriteLine($"cs2x: a library: its host compiles these files with its own and calls {JavaEmitter.MainClass}.{JavaEmitter.LibraryMainName}");
            }
        }

        // A library of this target is its source, with either output type: the host compiles it with its own files.
        if (selection.IsSource || selection.IsLibrary) return ExitSuccess;

        JavaBuildResult built = JavaBuilder.Build(compiled.Emit);
        if (!built.Success || built.JarFile == null)
        {
            // Without a JDK, or with one that is too old, nothing was compiled: the message says what was looked for or found.
            if (built.Toolchain == null || built.CommandLine == null) Console.Error.WriteLine("cs2x: the program was written and cannot be built here.");
            else Console.Error.WriteLine("cs2x: building with javac failed.");
            Console.Error.Write(built.Output);
            return ExitBuildError;
        }
        if (!quiet) Console.WriteLine($"cs2x: built {built.JarFile} with javac");
        if (!run) return ExitSuccess;

        ProcessResult result = JavaRunner.Run(built, programArguments, TimeSpan.FromMinutes(10));
        Console.Out.Write(result.StandardOutput);
        Console.Error.Write(result.StandardError);
        if (result.TimedOut)
        {
            Console.Error.WriteLine("cs2x: the program did not finish within the time limit.");
            return ExitBuildError;
        }
        return result.ExitCode;
    }

    /// <summary>Why an option is not one of the Python target.</summary>
    private static string NotForPython(string option)
    {
        string reason = option switch
        {
            "--gc" or "--bdwgc" or "--gc-min-allocation" => "the garbage collector of a Python program is the one of the Python that runs it",
            "--multi-file" => "a Python program is always one file",
            "--collections" => "the collections of a Python program have one layout, the one of the target",
            "--optimization-level" => "Python is not compiled",
            "--llvm-jit" => "Python is not compiled",
            "--no-simd" => "a Python program computes the vector types in Python: it has no SIMD to turn off",
            "--simd-level" or "--simd-vector" or "--simd-extension" =>
                "a Python program is not built for a processor: the Python that runs it decides which instructions compute it",

            _ => "a Python program has the threads of Python and does not emulate threads"
        };
        return $"cs2x: option '{option}' is not for target 'python': {reason}.";
    }

    /// <summary>"cs2x --compiler python": writes the program as one Python file, and runs it with Python for --run.</summary>
    private static int BuildPython(string project, string? projectName, string? configuration, string? output, CEmitterOptions given, PythonStandard? standard, List<string> refused, string? compiler, OutputSelection selection, bool run, bool debug, bool quiet, List<string> programArguments)
    {
        if (refused.Count > 0)
        {
            Console.Error.WriteLine(NotForPython(refused[0]));
            return ExitUsage;
        }

        // The platform was found as the one of a C program is: a system, or this machine without --platform.
        // The version of Python is part of the name of the compiler (cpython-2.7), which names the Python that runs the program.
        Target target = PythonCompiler.Target;
        if (!AcceptsCompiler(target, ref compiler)) return ExitUsage;
        Platform platform = given.Platform!;
        if (target.CannotBuildFor(platform) is string unsupported)
        {
            Console.Error.WriteLine("cs2x: " + unsupported);
            return ExitUsage;
        }

        var options = new PythonEmitterOptions
        {
            Platform = platform,
            Standard = standard,
            Library = selection.IsLibrary,
            Debug = debug,
            NullChecks = given.NullChecks,
            BoundsChecks = given.BoundsChecks,
            CastChecks = given.CastChecks,
            ArithmeticChecks = given.ArithmeticChecks,
            ArgumentChecks = given.ArgumentChecks,
            StackNulling = given.StackNulling
        };

        ProgramSource? source = ResolveProgram(project, projectName, configuration, PythonCompiler.Target, PythonCompiler.BuildProperties);
        if (source == null) return ExitCompileError;
        string projectFile = source.ProjectFile;

        output ??= Path.Combine(Path.GetDirectoryName(projectFile)!, "obj", "cs2x");

        PythonCompileResult compiled = PythonCompiler.Compile(projectFile, output, options, source.Properties);
        foreach (CompilerDiagnostic diagnostic in compiled.Diagnostics)
        {
            // Standard output is reserved for the program's own output when --run is used.
            Console.Error.WriteLine(diagnostic);
        }
        if (!compiled.Success || compiled.Emit == null)
        {
            Console.Error.WriteLine($"cs2x: {compiled.Diagnostics.Count(d => d.IsError)} error(s). No Python was generated.");
            return ExitCompileError;
        }

        if (!quiet)
        {
            Console.WriteLine("cs2x: wrote " + compiled.Emit.ScriptFile);
            if (selection.IsLibrary)
            {
                Console.WriteLine($"cs2x: a library: its host imports the module {compiled.Emit.ProgramName} and calls {PythonEmitter.LibraryMainName}");
            }
        }
        if (!run) return ExitSuccess;

        PythonInterpreter? python = PythonRunner.Find(compiled.Emit.Standard);
        if (python == null)
        {
            Console.Error.WriteLine("cs2x: the program was written and cannot be run here. " + PythonRunner.MissingMessage(compiled.Emit.Standard));
            return ExitBuildError;
        }
        ProcessResult result = PythonRunner.Run(python, compiled.Emit, programArguments, TimeSpan.FromMinutes(10));
        Console.Out.Write(result.StandardOutput);
        Console.Error.Write(result.StandardError);
        if (result.TimedOut)
        {
            Console.Error.WriteLine("cs2x: the program did not finish within the time limit.");
            return ExitBuildError;
        }
        return result.ExitCode;
    }

    /// <summary>Why an option is not one of the BrightScript target.</summary>
    private static string NotForBrightScript(string option)
    {
        string reason = option switch
        {
            "--gc" or "--bdwgc" or "--gc-min-allocation" => "the garbage collector of a BrightScript program is the one of the Roku device that runs it",
            "--multi-file" => "a BrightScript program is always one source file",
            "--collections" => "the collections of a BrightScript program have one layout, the one of the target",
            "--optimization-level" => "BrightScript is not compiled",
            "--llvm-jit" => "BrightScript is not compiled",
            "--no-simd" => "a BrightScript program computes the vector types in BrightScript: it has no SIMD to turn off",
            "--simd-level" or "--simd-vector" or "--simd-extension" =>
                "a BrightScript program is not built for a processor: the Roku device that runs it decides which instructions compute it",

            // --thread-emulation=stackful: the only thread option that reaches this.
            _ => "BrightScript has no stack switch, so the threads of a BrightScript program are emulated without a stack per thread (--thread-emulation=nested, which the target uses by itself)"
        };
        return $"cs2x: option '{option}' is not for target 'brightscript': {reason}.";
    }

    /// <summary>"cs2x --compiler brightscript": writes the program as a Roku channel, and runs it in brs-node for --run.</summary>
    private static int BuildBrightScript(string project, string? projectName, string? configuration, string? output, CEmitterOptions given, List<string> refused, string? compiler, OutputSelection selection, bool noTryCatch, bool run, bool debug, bool quiet, List<string> programArguments)
    {
        if (refused.Count > 0)
        {
            Console.Error.WriteLine(NotForBrightScript(refused[0]));
            return ExitUsage;
        }

        // Without --platform the program is for a Roku device (roku-11.5), not for this machine.
        // The compiler names BrightScript itself: a Roku device compiles the channel, and brs-node runs it here.
        Target target = BrightScriptCompiler.Target;
        if (!AcceptsCompiler(target, ref compiler)) return ExitUsage;
        Platform platform = given.Platform ?? target.DefaultPlatform!;
        if (target.CannotBuildFor(platform) is string unsupported)
        {
            Console.Error.WriteLine("cs2x: " + unsupported);
            return ExitUsage;
        }

        var options = new BrightScriptEmitterOptions
        {
            Platform = platform,
            Debug = debug,
            NullChecks = given.NullChecks,
            BoundsChecks = given.BoundsChecks,
            CastChecks = given.CastChecks,
            ArithmeticChecks = given.ArithmeticChecks,
            ArgumentChecks = given.ArgumentChecks,
            StackNulling = given.StackNulling,
            NoTryCatch = noTryCatch,
            Library = selection.IsLibrary
        };

        ProgramSource? source = ResolveProgram(project, projectName, configuration, BrightScriptCompiler.Target, BrightScriptCompiler.BuildProperties);
        if (source == null) return ExitCompileError;
        string projectFile = source.ProjectFile;

        output ??= Path.Combine(Path.GetDirectoryName(projectFile)!, "obj", "cs2x");

        BrightScriptCompileResult compiled = BrightScriptCompiler.Compile(projectFile, output, options, source.Properties);
        foreach (CompilerDiagnostic diagnostic in compiled.Diagnostics)
        {
            // Standard output is reserved for the program's own output when --run is used.
            Console.Error.WriteLine(diagnostic);
        }
        if (!compiled.Success || compiled.Emit == null)
        {
            Console.Error.WriteLine($"cs2x: {compiled.Diagnostics.Count(d => d.IsError)} error(s). No BrightScript was generated.");
            return ExitCompileError;
        }

        if (!quiet)
        {
            Console.WriteLine("cs2x: wrote " + compiled.Emit.ScriptFile);
            if (compiled.Emit.PackageFile != null) Console.WriteLine("cs2x: wrote " + compiled.Emit.PackageFile);
            if (selection.IsLibrary) Console.WriteLine("cs2x: a library: its host has the file in the folder source of its channel and calls CS2X_Main");
        }
        if (!run) return ExitSuccess;

        if (BrightScriptRunner.MissingMessage() is string missing)
        {
            Console.Error.WriteLine("cs2x: the program was written and cannot be run here. " + missing);
            return ExitBuildError;
        }
        ProcessResult result = BrightScriptRunner.Run(compiled.Emit, programArguments, TimeSpan.FromMinutes(10));
        Console.Out.Write(result.StandardOutput);
        Console.Error.Write(result.StandardError);
        if (result.TimedOut)
        {
            Console.Error.WriteLine("cs2x: the program did not finish within the time limit.");
            return ExitBuildError;
        }
        return result.ExitCode;
    }

    /// <summary>Why an option is not one of the HLSL target, or null for an option it takes.</summary>
    private static string? NotForHlsl(string option)
    {
        string? reason = option switch
        {
            "-o" or "--output" or "--project" or "--configuration" or OutputSelection.TypeOption or "--platform" or "--arch" or HlslCompiler.VertexOption or HlslCompiler.PixelOption or "--target" or "--target-extension" or "-c" or "--compiler" or "--debug" or "-q" or "--quiet" or "--single-file" => null,
            "--run" => "a shader is not a program that runs by itself: graphics hardware runs it when a program draws with it",
            "--gc" or "--bdwgc" or "--gc-min-allocation" => "a shader allocates nothing, so it has no garbage collector",
            "--multi-file" => "a shader is always one file of HLSL, with both of its stages",
            "--collections" => "a shader has no collections",
            "--optimization-level" => "the compiler of HLSL optimizes a shader as it always does",
            "--llvm-jit" => "a shader is compiled by the compiler of HLSL",
            "--no-simd" => "the vectors of a shader are the ones of HLSL, which the graphics hardware computes",
            "--simd-level" or "--simd-vector" or "--simd-extension" =>
                "a shader is not built for a processor: the graphics hardware computes it, and its vectors are the ones of HLSL",
            "--no-try-catch" => "a shader has no exceptions, so there is no try and catch to leave out",
            "--null-checks" or "--bounds-checks" or "--cast-checks" or "--arithmetic-checks" or "--argument-checks" or "--checks" or "--stack-nulling" =>
                "a shader has no exceptions and no references, so there is nothing such a check could report",
            _ => "a shader has no threads"
        };
        return reason == null ? null : $"cs2x: option '{option}' is not for target 'hlsl': {reason}.";
    }

    /// <summary>"cs2x --compiler fxc" or "dxc": writes the shaders of the project as HLSL, compiles their stages, and writes each shader as one file with its metadata and its compiled programs.</summary>
    /// <summary>
    /// The versions "--arch-vs" and "--arch-ps" name, or why they name none: the options are
    /// for the HLSL target alone, and each takes a version of it as "--arch" does (hlsl-3.0).
    /// A stage that is not named has the version of "--arch" (<paramref name="both"/>), and
    /// without that the one of the other stage.
    /// </summary>
    private static string? StageVersions(Target target, string? vertexWord, string? pixelWord, HlslStandard? both, out HlslStandard? vertex, out HlslStandard? pixel)
    {
        vertex = pixel = null;
        string option = vertexWord != null ? HlslCompiler.VertexOption : HlslCompiler.PixelOption;
        Target hlsl = HlslCompiler.Target;
        if (!ReferenceEquals(target, hlsl))
        {
            return $"option '{option}' is not for the target '{target.Name}': it names the version of HLSL of the vertex functions ({HlslCompiler.VertexOption}) or of the pixel functions ({HlslCompiler.PixelOption}) alone, " +
                $"for a shader of Direct3D 9 whose two stages are built for different versions ({hlsl.NamedBy}).";
        }
        HlslStandard? Find(string? word, string name, out string? error)
        {
            error = null;
            if (word == null) return null;
            HlslStandard? found = hlsl.Standards.OfType<HlslStandard>().FirstOrDefault(each => string.Equals(hlsl.WordOf(each), word, StringComparison.OrdinalIgnoreCase));
            if (found == null) error = $"'{word}' ({name}) is no version of HLSL. The versions are: {string.Join(", ", hlsl.Standards.Select(each => hlsl.WordOf(each)))}.";
            return found;
        }
        vertex = Find(vertexWord, HlslCompiler.VertexOption, out string? wrong);
        if (wrong != null) return wrong;
        pixel = Find(pixelWord, HlslCompiler.PixelOption, out wrong);
        if (wrong != null) return wrong;
        vertex ??= both ?? pixel;
        pixel ??= both ?? vertex;
        return null;
    }

    private static int BuildHlsl(string project, string? projectName, string? configuration, string? output, Platform? given, HlslStandard? standard, HlslStandard? vertexStandard, HlslStandard? pixelStandard, GraphicsApi? api, IReadOnlyList<TargetExtension> extensions, List<string> written, string? compiler, CompilerVersion? compilerVersion, OutputSelection selection, bool debug, bool quiet)
    {
        foreach (string option in written)
        {
            if (NotForHlsl(option) is string refusal)
            {
                Console.Error.WriteLine(refusal);
                return ExitUsage;
            }
        }

        // The platform was found as the one of a C program is: a system, or this machine without --platform; the
        // architecture is hlsl on each, or one version of it (hlsl-3.0): HLSL 5.0 without one.
        Target target = HlslCompiler.Target;
        if (!AcceptsCompiler(target, ref compiler)) return ExitUsage;
        Platform platform = given!;
        if (target.CannotBuildFor(platform) is string unsupported)
        {
            Console.Error.WriteLine("cs2x: " + unsupported);
            return ExitUsage;
        }

        var options = new HlslEmitterOptions
        {
            Platform = platform,
            Standard = standard,
            VertexStandard = vertexStandard,
            PixelStandard = pixelStandard,
            ApiVersion = api,
            Debug = debug,
            Compiler = compiler switch { "fxc" => HlslCompilerChoice.Fxc, "dxc" => HlslCompilerChoice.Dxc, _ => HlslCompilerChoice.Auto },
            CompilerVersion = compilerVersion
        };
        foreach (TargetExtension extension in extensions) options.Extensions.Add(extension.Name);
        // Which compiler compiles which version, and for which graphics API: fxc up to HLSL 5.1, dxc for HLSL 6.0, and dxc alone for Vulkan.
        if (HlslCompiler.CannotBuild(options) is string cannot)
        {
            Console.Error.WriteLine("cs2x: " + cannot);
            return ExitUsage;
        }

        ProgramSource? source = ResolveProgram(project, projectName, configuration, HlslCompiler.Target, HlslCompiler.BuildProperties);
        if (source == null) return ExitCompileError;
        string projectFile = source.ProjectFile;

        output ??= Path.Combine(Path.GetDirectoryName(projectFile)!, "obj", "cs2x");

        HlslCompileResult compiled = HlslCompiler.Compile(projectFile, output, options, source.Properties);
        foreach (CompilerDiagnostic diagnostic in compiled.Diagnostics) Console.Error.WriteLine(diagnostic);
        if (!compiled.Success || compiled.Emit == null)
        {
            Console.Error.WriteLine($"cs2x: {compiled.Diagnostics.Count(d => d.IsError)} error(s). No HLSL was generated.");
            return ExitCompileError;
        }

        if (!quiet)
        {
            foreach (HlslShaderOutput shader in compiled.Emit.Shaders)
            {
                Console.WriteLine("cs2x: wrote " + shader.SourceFile);
            }
        }

        // The HLSL alone: the stages are not compiled, and no shader file is written.
        if (selection.IsSource) return ExitSuccess;

        HlslBuildResult built = HlslBuilder.Build(compiled.Emit, options);
        foreach (CompilerDiagnostic diagnostic in built.Diagnostics) Console.Error.WriteLine(diagnostic);
        if (!quiet)
        {
            foreach (string file in built.Files) Console.WriteLine("cs2x: built " + file);
        }
        if (built.Success) return ExitSuccess;

        Console.Error.WriteLine(built.CompilerMissing
            ? "cs2x: the HLSL of the shaders was written and not all of their stages could be compiled here. A shader without all of its stages has no file."
            : $"cs2x: {built.Diagnostics.Count(d => d.IsError)} error(s). The HLSL of the shaders was written and not all of their stages were compiled. A shader without all of its stages has no file.");
        return ExitBuildError;
    }

    /// <summary>Why an option is not one of the GLSL target, or null for an option it takes.</summary>
    private static string? NotForGlsl(string option)
    {
        string? reason = option switch
        {
            "-o" or "--output" or "--project" or "--configuration" or OutputSelection.TypeOption or "--platform" or "--arch" or "--target" or "--target-extension" or "-c" or "--compiler" or "--debug" or "-q" or "--quiet" or "--single-file" => null,
            "--run" => "a shader is not a program that runs by itself: graphics hardware runs it when a program draws with it",
            "--gc" or "--bdwgc" or "--gc-min-allocation" => "a shader allocates nothing, so it has no garbage collector",
            "--multi-file" => "a shader is always one file of GLSL for each of its stages",
            "--collections" => "a shader has no collections",
            "--optimization-level" => "the compiler of GLSL optimizes a shader as it always does",
            "--llvm-jit" => "a shader is compiled by the OpenGL driver, or by glslc for Vulkan",
            "--no-simd" => "the vectors of a shader are the ones of GLSL, which the graphics hardware computes",
            "--simd-level" or "--simd-vector" or "--simd-extension" =>
                "a shader is not built for a processor: the graphics hardware computes it, and its vectors are the ones of GLSL",
            "--no-try-catch" => "a shader has no exceptions, so there is no try and catch to leave out",
            "--null-checks" or "--bounds-checks" or "--cast-checks" or "--arithmetic-checks" or "--argument-checks" or "--checks" or "--stack-nulling" =>
                "a shader has no exceptions and no references, so there is nothing such a check could report",
            _ => "a shader has no threads"
        };
        return reason == null ? null : $"cs2x: option '{option}' is not for target 'glsl': {reason}.";
    }

    /// <summary>
    /// "cs2x --compiler driver" or "glslc": writes the shaders of the project as GLSL, one file
    /// for each stage, and writes each shader as one file with its metadata and the program of
    /// each stage: its GLSL for OpenGL, which the driver compiles when a program loads it, or
    /// the SPIR-V glslc compiled it to for Vulkan.
    /// </summary>
    private static int BuildGlsl(string project, string? projectName, string? configuration, string? output, Platform? given, GlslStandard? standard, GraphicsApi? api, IReadOnlyList<TargetExtension> extensions, List<string> written, string? compiler, OutputSelection selection, bool debug, bool quiet)
    {
        foreach (string option in written)
        {
            if (NotForGlsl(option) is string refusal)
            {
                Console.Error.WriteLine(refusal);
                return ExitUsage;
            }
        }

        // The platform was found as the one of a C program is: a system, or this machine without --platform; the
        // architecture is glsl on each, or one version of GLSL (glsl-4.10) or of GLSL ES (glsl-es-3.00). Without one it
        // is the version of the compiler: GLSL 3.30 for the driver, GLSL 4.50 for glslc.
        Target target = GlslCompiler.Target;
        if (!AcceptsCompiler(target, ref compiler)) return ExitUsage;
        Platform platform = given!;
        if (target.CannotBuildFor(platform) is string unsupported)
        {
            Console.Error.WriteLine("cs2x: " + unsupported);
            return ExitUsage;
        }

        var options = new GlslEmitterOptions
        {
            Platform = platform,
            Version = GlslCompiler.VersionOf(standard),
            Api = GlslCompiler.ApiOf(api, compiler),
            ApiVersion = api,
            Debug = debug
        };
        foreach (TargetExtension extension in extensions) options.Extensions.Add(extension.Name);
        // Which version is written for which graphics API: every one for OpenGL, and for Vulkan those whose specification has bindings.
        if (GlslCompiler.CannotBuild(options) is string cannot)
        {
            Console.Error.WriteLine("cs2x: " + cannot);
            return ExitUsage;
        }

        ProgramSource? source = ResolveProgram(project, projectName, configuration, GlslCompiler.Target, GlslCompiler.BuildProperties);
        if (source == null) return ExitCompileError;
        string projectFile = source.ProjectFile;

        output ??= Path.Combine(Path.GetDirectoryName(projectFile)!, "obj", "cs2x");

        GlslCompileResult compiled = GlslCompiler.Compile(projectFile, output, options, source.Properties);
        foreach (CompilerDiagnostic diagnostic in compiled.Diagnostics) Console.Error.WriteLine(diagnostic);
        if (!compiled.Success || compiled.Emit == null)
        {
            Console.Error.WriteLine($"cs2x: {compiled.Diagnostics.Count(d => d.IsError)} error(s). No GLSL was generated.");
            return ExitCompileError;
        }

        if (!quiet)
        {
            foreach (GlslShaderOutput shader in compiled.Emit.Shaders)
            {
                foreach (GlslStageSource stage in shader.Sources) Console.WriteLine("cs2x: wrote " + stage.File);
            }
        }

        // The GLSL alone: nothing checks or compiles the stages, and no shader file is written.
        if (selection.IsSource) return ExitSuccess;

        GlslBuildResult built = GlslBuilder.Build(compiled.Emit, options);
        foreach (CompilerDiagnostic diagnostic in built.Diagnostics) Console.Error.WriteLine(diagnostic);
        if (!quiet)
        {
            foreach (string file in built.Files) Console.WriteLine("cs2x: built " + file);
        }
        if (built.Success) return ExitSuccess;

        Console.Error.WriteLine(built.CompilerMissing
            ? "cs2x: the GLSL of the shaders was written and their stages could not be compiled here. A shader without all of its stages has no file."
            : $"cs2x: {built.Diagnostics.Count(d => d.IsError)} error(s). The GLSL of the shaders was written and not every shader was built. A shader without all of its stages has no file.");
        return ExitBuildError;
    }

    /// <summary>Why an option is not one of the Metal target, or null for an option it takes.</summary>
    private static string? NotForMetal(string option)
    {
        string? reason = option switch
        {
            "-o" or "--output" or "--project" or "--configuration" or OutputSelection.TypeOption or "--platform" or "--arch" or "--target" or "--target-extension" or "-c" or "--compiler" or "--debug" or "-q" or "--quiet" or "--single-file" => null,
            "--run" => "a shader is not a program that runs by itself: graphics hardware runs it when a program draws with it",
            "--gc" or "--bdwgc" or "--gc-min-allocation" => "a shader allocates nothing, so it has no garbage collector",
            "--multi-file" => "a shader is always one file of the Metal Shading Language for each of its stages",
            "--collections" => "a shader has no collections",
            "--optimization-level" => "the compiler of the Metal Shading Language optimizes a shader as it always does",
            "--llvm-jit" => "a shader is compiled by Apple's compiler of the Metal Shading Language, into a library of Metal",
            "--no-simd" => "the vectors of a shader are the ones of the Metal Shading Language, which the graphics hardware computes",
            "--simd-level" or "--simd-vector" or "--simd-extension" =>
                "a shader is not built for a processor: the graphics hardware computes it, and its vectors are the ones of the Metal Shading Language",
            "--no-try-catch" => "a shader has no exceptions, so there is no try and catch to leave out",
            "--null-checks" or "--bounds-checks" or "--cast-checks" or "--arithmetic-checks" or "--argument-checks" or "--checks" or "--stack-nulling" =>
                "a shader has no exceptions and no references, so there is nothing such a check could report",
            _ => "a shader has no threads"
        };
        return reason == null ? null : $"cs2x: option '{option}' is not for target 'metal': {reason}.";
    }

    /// <summary>
    /// "cs2x --compiler metal": writes the shaders of the project in the Metal Shading Language,
    /// one file for each stage, and writes each shader as one file with its metadata and the
    /// program of each stage: the library of Metal that Apple's compiler made of it.
    /// </summary>
    private static int BuildMetal(string project, string? projectName, string? configuration, string? output, Platform? given, MslStandard? standard, GraphicsApi? api, List<string> written, string? compiler, OutputSelection selection, bool debug, bool quiet)
    {
        foreach (string option in written)
        {
            if (NotForMetal(option) is string refusal)
            {
                Console.Error.WriteLine(refusal);
                return ExitUsage;
            }
        }

        // The platform was found as the one of a C program is: a system, or this machine without --platform; the
        // architecture is msl on each, or one version of the Metal Shading Language (msl-2.4).
        Target target = MetalCompiler.Target;
        if (!AcceptsCompiler(target, ref compiler)) return ExitUsage;
        Platform platform = given!;
        if (target.CannotBuildFor(platform) is string unsupported)
        {
            Console.Error.WriteLine("cs2x: " + unsupported);
            return ExitUsage;
        }

        var options = new MetalEmitterOptions
        {
            Platform = platform,
            Version = MetalCompiler.VersionOf(standard),
            ApiVersion = api,
            Debug = debug
        };
        // Which version is written for which Metal: each takes the versions of the language up to its own.
        if (MetalCompiler.CannotBuild(options) is string cannot)
        {
            Console.Error.WriteLine("cs2x: " + cannot);
            return ExitUsage;
        }

        ProgramSource? source = ResolveProgram(project, projectName, configuration, MetalCompiler.Target, MetalCompiler.BuildProperties);
        if (source == null) return ExitCompileError;
        string projectFile = source.ProjectFile;

        output ??= Path.Combine(Path.GetDirectoryName(projectFile)!, "obj", "cs2x");

        MetalCompileResult compiled = MetalCompiler.Compile(projectFile, output, options, source.Properties);
        foreach (CompilerDiagnostic diagnostic in compiled.Diagnostics) Console.Error.WriteLine(diagnostic);
        if (!compiled.Success || compiled.Emit == null)
        {
            Console.Error.WriteLine($"cs2x: {compiled.Diagnostics.Count(d => d.IsError)} error(s). No source of the Metal Shading Language was generated.");
            return ExitCompileError;
        }

        if (!quiet)
        {
            foreach (MetalShaderOutput shader in compiled.Emit.Shaders)
            {
                foreach (MetalStageSource stage in shader.Sources) Console.WriteLine("cs2x: wrote " + stage.File);
            }
        }

        // The sources alone: nothing compiles the stages, and no shader file is written.
        if (selection.IsSource) return ExitSuccess;

        MetalBuildResult built = MetalBuilder.Build(compiled.Emit, options);
        foreach (CompilerDiagnostic diagnostic in built.Diagnostics) Console.Error.WriteLine(diagnostic);
        if (!quiet)
        {
            foreach (string file in built.Files) Console.WriteLine("cs2x: built " + file);
        }
        if (built.Success) return ExitSuccess;

        Console.Error.WriteLine(built.CompilerMissing
            ? "cs2x: the sources of the shaders were written and their stages could not be compiled here, so no shader has a file. With --output-type source a build writes the sources alone."
            : $"cs2x: {built.Diagnostics.Count(d => d.IsError)} error(s). The sources of the shaders were written and not every shader was built. A shader without all of its stages has no file.");
        return ExitBuildError;
    }

    /// <summary>
    /// Which Visual C++ each Windows platform is built with, for the list of "cs2x toolchains":
    /// "Visual Studio 2017 for win-xp and win-vista, Visual Studio 2019 for win-7 and win-8, the
    /// newest for win-10 and win-11". The platforms are those of the catalog and the Visual
    /// Studios are what <see cref="MsvcSetup.ChoiceFor"/> says, so a row that is added there is
    /// said here.
    /// </summary>
    private static string MsvcChoiceWords()
    {
        return string.Join(", ", PlatformCatalog.All.OfType<NativePlatform>()
            .Where(platform => platform.OperatingSystem == OperatingSystemFamily.Windows)
            .GroupBy(platform => platform.Name)
            .Select(profiles => profiles.First())
            .GroupBy(platform => MsvcSetup.ChoiceFor(platform)?.Product ?? "the newest", platform => platform.Name)
            .Select(group =>
            {
                string[] names = group.ToArray();
                string platforms = names.Length == 1 ? names[0] : string.Join(", ", names.Take(names.Length - 1)) + " and " + names[names.Length - 1];
                return $"{group.Key} for {platforms}";
            }));
    }

    private static int ListToolchains()
    {
        IReadOnlyList<CToolchain> toolchains = CToolchainLocator.FindAll();

        // Another gcc or clang on PATH that a build uses: for a platform the one of this machine cannot build for.
        // (One that builds for nothing more than that one, such as the same compiler behind a cache, is not listed.)
        var others = new List<CToolchain>();
        foreach (NativePlatform platform in PlatformCatalog.All.OfType<NativePlatform>())
        {
            foreach (CToolchain toolchain in toolchains.Where(each => each.Kind != CCompilerKind.Msvc))
            {
                CToolchain? used = CToolchainLocator.Find(toolchain.Name, platform);
                if (used != null && !toolchains.Contains(used) && !others.Contains(used) && used.CannotBuildFor(platform) == null) others.Add(used);
            }
        }

        foreach (CToolchain toolchain in toolchains.Concat(others))
        {
            Console.WriteLine(toolchain);
            if (others.Contains(toolchain)) Console.WriteLine($"  another {toolchain.Name} on PATH, used for the platforms the {toolchain.Name} above cannot build for");

            // The system and the processors decide which platforms it is refused for (CToolchain.CannotBuildFor). The oldest
            // system its libraries or its SDK are made for is no such limit: an older platform is built all the same, with a
            // note (CToolchain.OlderPlatformNote).
            string oldest = toolchain.MinimumOperatingSystemVersion != null ? $"; its libraries are made for {PlatformCatalog.SystemName(toolchain.OperatingSystem)} {toolchain.MinimumOperatingSystemVersion} and later" : "";
            string processors = string.Join(" and ", new[] { toolchain.Architecture }.Concat(toolchain.OtherArchitectures).Select(PlatformCatalog.ArchitectureName));
            Console.WriteLine($"  builds for {PlatformCatalog.SystemName(toolchain.OperatingSystem)}, {processors}{oldest}");

            // A compiler whose optimizer is known to compile correct C wrongly is used without that part of it.
            if (MsvcOptimizerFaults.Of(toolchain) is MsvcOptimizerFault fault)
            {
                string parts = fault.TurnedOff.Contains(" and ", StringComparison.Ordinal) ? "them" : "it";
                Console.WriteLine($"  optimized without {fault.TurnedOff}: with {parts} {fault.Versions} compiles correct C wrongly ({fault.Fault})");
            }
            if (toolchain.Architecture == CpuArchitecture.RiscV64 && CBuilder.ClangRiscVVectorFault(toolchain))
            {
                Console.WriteLine($"  with the SIMD level rv64gcv given {CBuilder.ClangRiscVVectorFaultOption}: without it Clang before {CBuilder.ClangRiscVVectorFaultEnd} compiles correct C wrongly for the vector extension");
            }
            if (toolchain.Architecture == CpuArchitecture.RiscV64 && CBuilder.GccRiscVVectorGroupsFault(toolchain))
            {
                Console.WriteLine($"  with the SIMD level rv64gcv not given -mrvv-max-lmul: with it GCC before {CBuilder.GccRiscVVectorGroupsStart} compiles correct C wrongly for the vector extension, so a vector type wider than a register is computed in halves");
            }
            if (toolchain.Architecture == CpuArchitecture.RiscV64 && CBuilder.GccRiscVVectorFuses(toolchain))
            {
                Console.WriteLine($"  with the SIMD level rv64gcv GCC {CBuilder.GccRiscVVectorStart} to {CBuilder.GccRiscVVectorFusesEnd - 1} multiplies and adds float vectors in one instruction that rounds once: the last digit of a float can differ from C#, and Clang keeps the two operations");
            }
        }

        // "msvc" is every Visual C++ on the machine; the platform picks the one of its time (MsvcSetup.ChoiceFor), and a version in the name names one.
        IReadOnlyList<MsvcSetup> setups = CToolchainLocator.MsvcSetups;
        if (setups.Count > 0)
        {
            Console.WriteLine();
            Console.WriteLine($"Visual C++ on this machine (msvc takes the Visual C++ of the time of the platform's Windows: {MsvcChoiceWords()}; without that one the newest whose libraries are made for that Windows, and the newest of all when none are; a version in the name, as msvc-14.29, names one):");
            foreach (IGrouping<string, MsvcSetup> group in setups.GroupBy(setup => setup.Name))
            {
                // The oldest Windows can differ by architecture: Windows XP is 5.1 on x86 and 5.2 on x64.
                string builds = string.Join("; ", group.GroupBy(setup => setup.MinimumWindows).Select(oldest =>
                    string.Join(", ", oldest.Select(setup => PlatformCatalog.ArchitectureName(setup.Architecture))) + $" with libraries for Windows {oldest.Key} and later"));

                // A fault of the optimizer can be in the compiler for one processor alone: that one is named then.
                string faults = string.Concat(group
                    .Select(setup => (Setup: setup, Fault: MsvcOptimizerFaults.Of(setup.CompilerVersion, setup.Architecture)))
                    .Where(found => found.Fault != null)
                    .GroupBy(found => found.Fault!)
                    .Select(found => "; " + (found.Key.Architecture is CpuArchitecture only ? PlatformCatalog.ArchitectureName(only) + " " : "") + $"optimized without {found.Key.TurnedOff}"));
                Console.WriteLine($"  {group.Key}: {builds}{faults}");
            }
        }

        // What a compiler that is named with its version is chosen from: every GCC and Clang of the machine (on Linux also
        // the files of PATH that are the name with a version, gcc-14), each with the version it says it has.
        var versions = new List<string>();
        foreach (string name in new[] { "gcc", "clang" })
        {
            foreach (CToolchain each in CToolchainLocator.FindEvery(name))
            {
                versions.Add($"  {name} {(each.ToolVersion.Count > 0 ? CompilerVersion.TextOf(each.ToolVersion) : "of an unknown version")}: {each.CompilerPath}; builds for {PlatformCatalog.SystemName(each.OperatingSystem)}, " +
                    string.Join(" and ", new[] { each.Architecture }.Concat(each.OtherArchitectures).Select(PlatformCatalog.ArchitectureName)));
            }
        }
        foreach (IGrouping<Version, MsvcSetup> toolset in setups.GroupBy(setup => setup.ToolsVersion)) versions.Add($"  msvc {toolset.Key}: {string.Join(", ", toolset.Select(setup => setup.Product).Distinct())}");

        // A Visual C++ that CS2X_VCVARS names is the only one, and the one a version has to name.
        if (setups.Count == 0 && toolchains.FirstOrDefault(each => each.Kind == CCompilerKind.Msvc) is { ToolVersion.Count: > 0 } pinned)
        {
            versions.Add($"  msvc {CompilerVersion.TextOf(pinned.ToolVersion)}: the one the variable CS2X_VCVARS names");
        }
        if (versions.Count > 0)
        {
            Console.WriteLine();
            Console.WriteLine("Compilers by version (a version behind the name names one: --compiler gcc-14, clang-20.1, msvc-14 or msvc-14.44; by as many numbers as are given, the newest that builds for the platform, and no other):");
            foreach (string line in versions) Console.WriteLine(line);
        }

        // The compilers of the hosted platforms: one each, found through its SDK.
        var hostedShown = new List<string>();
        var hostedLines = new List<string>();
        var hostedNotes = new List<string>();
        foreach (HostedPlatform hosted in PlatformCatalog.All.OfType<HostedPlatform>())
        {
            CToolchain? toolchain = CToolchainLocator.FindHosted(hosted);
            string note = CToolchainLocator.HostedNote(hosted);
            if (note.Length > 0 && !hostedNotes.Contains(note)) hostedNotes.Add(note);
            if (toolchain != null && toolchain.CannotBuildFor(hosted) is string refusal && !hostedNotes.Contains(refusal)) hostedNotes.Add(refusal);
            bool builds = toolchain != null && toolchain.CannotBuildFor(hosted) == null;
            hostedLines.Add("  " + PlatformColumn(hosted.FullName) + (builds
                ? toolchain!.Name + (toolchain.Tools is { RunCommand.Count: > 0 } tools ? "; run by " + Path.GetFileName(tools.RunCommand[0]) : hosted.Code == HostedCode.AsmJs ? "; built only, a browser runs it" : "; built only, nothing here runs it")
                : "none"));
            if (builds && !toolchains.Contains(toolchain!) && !hostedShown.Contains(toolchain!.Name))
            {
                hostedShown.Add(toolchain.Name);
                Console.WriteLine(toolchain);
                Console.WriteLine($"  builds for {hosted.Description}");
            }
        }

        Console.WriteLine();
        Console.WriteLine("Platforms, each with its processor (--platform <name> --arch <processor>), and the compilers that can build for them:");

        foreach (NativePlatform platform in PlatformCatalog.All.OfType<NativePlatform>())
        {
            var able = new List<string>();
            foreach (CToolchain toolchain in toolchains)
            {
                if (toolchain.Kind == CCompilerKind.Msvc && setups.Count > 0)
                {
                    // The Visual C++ of the time of that Windows (MsvcSetup.ChoiceFor); without it, the newest one whose libraries are
                    // made for that Windows, and said so; without one, the newest for the processor, which builds with a note.
                    MsvcSetup? setup = CToolchainLocator.MsvcSetupFor(platform);
                    string missing = setup != null && MsvcSetup.ChoiceFor(platform) is { } choice && !choice.Is(setup, platform) ? $", in place of {choice.Product}, which this machine does not have" : "";
                    MsvcSetup? newer = setup != null || platform.OperatingSystem != OperatingSystemFamily.Windows ? null
                        : setups.FirstOrDefault(each => each.Architecture == platform.Architecture && !each.WindowsXP);
                    if (setup != null) able.Add($"msvc ({setup.ToolsVersion}{(setup.WindowsXP ? ", Windows XP setup" : "")}{missing})");
                    else if (newer != null) able.Add($"msvc ({newer.ToolsVersion}, {NewerLibraries})");
                }
                else if (CToolchainLocator.Find(toolchain.Name, platform) is CToolchain used && used.CannotBuildFor(platform) == null)
                {
                    // Named with its file when it is not the one of this machine: another gcc or clang on PATH.
                    string name = ReferenceEquals(used, toolchain) ? toolchain.Name : $"{toolchain.Name} ({used.CompilerPath})";
                    able.Add(used.IsNewerThan(platform) ? $"{name} ({NewerLibraries})" : name);
                }
            }
            Console.WriteLine("  " + PlatformColumn(platform.FullName) + (able.Count > 0 ? string.Join(", ", able) : "none"));
        }

        // (A compiler listed with NewerLibraries builds the platform and says so in a note: CToolchain.OlderPlatformNote.)
        foreach (string line in hostedLines) Console.WriteLine(line);

        Console.WriteLine();
        foreach (string note in CToolchainLocator.SearchNotes.Concat(hostedNotes)) Console.WriteLine("note - " + note);
        string? boehm = CBuilder.FindBoehm();
        Console.WriteLine(boehm != null
            ? "bdwgc: " + boehm + (CBuilder.BoehmVersion(boehm) is { } version ? " (" + version + ")" : "")
            : "bdwgc: not found (run " + CBuilder.BoehmFetchScript + " or set CS2X_BDWGC)");

        // The JDK, which compiles and runs a program of the target java.
        JavaToolchain? jdk = JavaToolchain.Find();
        Console.WriteLine(jdk == null
            ? "javac: not found. " + JavaToolchain.MissingMessage()
            : jdk.Problem != null
                ? $"javac: {jdk.Compiler} (Java {jdk.Version}, found through {jdk.Source}); not used: the target {JavaCompiler.Target.Name} needs a JDK {JavaBuilder.Release} or later"
                : $"javac: {jdk.Compiler} (Java {jdk.Version ?? "of an unknown version"}, found through {jdk.Source}); builds and runs the target {JavaCompiler.Target.Name}");

        // The Pythons, which run a program of the target python: one for each version its compiler names.
        foreach (PythonStandard each in LanguageStandards.All.OfType<PythonStandard>())
        {
            PythonInterpreter? python = PythonRunner.Find(each);
            Console.WriteLine(python != null
                ? $"{PythonCompiler.Target.WordOf(each)}: {python.Path} (Python {python.Version}); runs the target {PythonCompiler.Target.Name}"
                : $"{PythonCompiler.Target.WordOf(each)}: not found. " + PythonRunner.MissingMessage(each));
        }

        // brs-node, which runs a program of the target brightscript on this machine.
        Console.WriteLine(BrightScriptRunner.MissingMessage() is string noSimulator
            ? "brs-node: not found. " + noSimulator
            : $"brs-node: {BrightScriptRunner.FindSimulator()} (on {BrightScriptRunner.FindNode()}); runs the target {BrightScriptCompiler.Target.Name}");

        // The compilers of HLSL, which compile the shaders of the target hlsl.
        Console.WriteLine(HlslToolchain.FindFxc() is string fxc
            ? $"fxc: {fxc} ({HlslToolchain.VersionOf(fxc) ?? "of an unknown version"}); compiles the target {HlslCompiler.Target.Name} for hlsl-2.0 to hlsl-5.1, and the vertex shaders of hlsl-1.1 to hlsl-1.4"
            : HlslToolchain.CompilerFor("ps_5_0", HlslCompilerChoice.Fxc) is string older
                ? $"fxc: {older} ({HlslToolchain.VersionOf(older) ?? "of an unknown version"}, DirectX SDK of June 2010, since this machine has no fxc of a Windows SDK); compiles the target {HlslCompiler.Target.Name} for hlsl-1.1 to hlsl-5.0"
                : "fxc: not found. " + HlslToolchain.MissingMessage("ps_5_0"));
        Console.WriteLine(HlslToolchain.FindDxc() is string dxc
            ? $"dxc: {dxc} ({HlslToolchain.VersionOf(dxc) ?? "of an unknown version"}); compiles the target {HlslCompiler.Target.Name} for hlsl-6.0"
            : "dxc: not found. " + HlslToolchain.MissingMessage("ps_6_0"));

        // For Vulkan the dxc has to write SPIR-V: the one of the Vulkan SDK, which is looked for in another place.
        Console.WriteLine(HlslToolchain.FindDxc(CS2X.Shaders.ShaderApi.Vulkan) is string spirv
            ? $"dxc (Vulkan): {spirv} ({HlslToolchain.VersionOf(spirv) ?? "of an unknown version"}); compiles the target {HlslCompiler.Target.Name} for hlsl-6.0 as SPIR-V"
            : "dxc (Vulkan): not found. " + HlslToolchain.MissingMessage("ps_6_0", api: CS2X.Shaders.ShaderApi.Vulkan));

        // Every fxc and dxc by its version: what a version behind the name names.
        var hlslVersions = new List<string>();
        foreach (HlslToolchain.Installed each in HlslToolchain.InstalledFxc()) hlslVersions.Add($"  fxc {each.VersionText}: {each.File}; {each.Origin}");
        foreach (HlslToolchain.Installed each in HlslToolchain.InstalledDxc()) hlslVersions.Add($"  dxc {each.VersionText}: {each.File}; {each.Origin}; compiles for Direct3D");
        foreach (HlslToolchain.Installed each in HlslToolchain.InstalledDxc(CS2X.Shaders.ShaderApi.Vulkan)) hlslVersions.Add($"  dxc {each.VersionText}: {each.File}; {each.Origin}; compiles for Vulkan");
        if (hlslVersions.Count > 0)
        {
            Console.WriteLine("Compilers of HLSL by version (a version behind the name names one: --compiler fxc-10.0.22621, dxc-1.9, and fxc-9.29 for the fxc of the DirectX SDK of June 2010; " +
                "by as many numbers as are given, the newest, and no other):");
            foreach (string line in hlslVersions) Console.WriteLine(line);
        }
        // The compilers of GLSL. The driver is no tool of a build: it compiles when a program loads a shader.
        Console.WriteLine($"driver: the OpenGL driver of the machine a program runs on; compiles the target {GlslCompiler.Target.Name} for OpenGL and OpenGL ES when the program loads a shader, so a build compiles nothing and needs no tool");
        Console.WriteLine(GlslToolchain.FindGlslang() is string glslang
            ? $"glslang: {glslang} ({GlslToolchain.VersionOf(glslang) ?? "of an unknown version"}); checks the shaders of the target {GlslCompiler.Target.Name} for OpenGL (--compiler driver) against the specification of their version"
            : $"glslang: not found. A shader for OpenGL (--compiler driver) is built unchecked without it: it is the reference compiler of GLSL and part of the Vulkan SDK. Install the Vulkan SDK, put glslang on PATH, or set {GlslToolchain.GlslangVariable} to glslang or its folder.");
        Console.WriteLine(GlslToolchain.FindGlslc() is string glslc
            ? $"glslc: {glslc} ({GlslToolchain.VersionOf(glslc) ?? "of an unknown version"}); compiles the target {GlslCompiler.Target.Name} for Vulkan as SPIR-V, for {string.Join(", ", GlslVersion.All.Where(version => version.IsForVulkan).Select(version => version.Name))}"
            : "glslc: not found. " + GlslToolchain.MissingGlslc);
        // Apple's compiler of the Metal Shading Language, which compiles the shaders of the target metal.
        MetalToolchain? metal = MetalToolchain.Find();
        Console.WriteLine(metal != null
            ? $"metal: {metal.Description} ({metal.Version() ?? "of an unknown version"}); compiles the target {MetalCompiler.Target.Name}, each stage into a library of Metal"
            : "metal: not found. " + MetalToolchain.Missing);
        Console.WriteLine(HlslToolchain.FindLegacyFxc() is string legacy
            ? $"fxc /LD: {legacy} ({HlslToolchain.VersionOf(legacy) ?? "of an unknown version"}, DirectX SDK of June 2010); compiles the pixel shaders of hlsl-1.1 to hlsl-1.4"
            : "fxc /LD: not found. " + HlslToolchain.MissingMessage("ps_1_1"));
        return toolchains.Count > 0 ? ExitSuccess : ExitBuildError;
    }

    private static string TargetNames => string.Join(", ", Targets.Select(each => each.Name));

    /// <summary>
    /// True when the compiler the command line names is one of the target ("--compiler"), which it then is under the
    /// name the target has for it; false after the error that says which the target has. No name is fine.
    /// </summary>
    private static bool AcceptsCompiler(Target target, ref string? compiler)
    {
        compiler = BuildSelection.ResolveCompiler(target, compiler, namesAreOpen: false, out _, out string? error);
        if (error == null) return true;
        Console.Error.WriteLine("cs2x: " + error);
        return false;
    }

    private static int ListTargets()
    {
        foreach (Target target in Targets)
        {
            Console.WriteLine(target.Name.PadRight(14) + target.Description + "; for " + target.SupportedPlatforms
                + (target.Architecture != null ? $"; architecture (--arch): {target.Architecture}" : "")
                + $"; named by: {target.NamedBy}"
                + (target.GraphicsApis.Count > 0 ? $"; graphics APIs ({BuildSelection.GraphicsApiOption}): {string.Join(", ", target.GraphicsApis.Where(api => api.Supported).Select(api => api.Name))}" : "")
                + (target.Standards.Count > 0 ? $"; versions ({(target.StandardIn == StandardPlace.Architecture ? "--arch" : "--compiler")}): {string.Join(", ", target.Standards.Select(standard => target.WordOf(standard)))}" : ""));
        }
        Console.WriteLine();
        Console.WriteLine($"The compiler names the target. Without --compiler: {Targets[0].Name}.");
        foreach (Target target in Targets)
        {
            if (target.DefaultStandard != null) Console.WriteLine($"For the target {target.Name}, {(target.StandardIn == StandardPlace.Architecture ? $"--arch {target.Architecture}, and no --arch," : $"--compiler {target.Compilers[0]}")} is {target.WordOf(target.DefaultStandard)} ({target.DefaultStandard.Description}).");
            // A compiler with a version of its own: glslc, which compiles for Vulkan.
            foreach (KeyValuePair<string, LanguageStandard> own in target.CompilerDefaultStandards)
            {
                Console.WriteLine($"For the target {target.Name} with --compiler {own.Key}, --arch {target.Architecture}, and no --arch, is {target.WordOf(own.Value)} ({own.Value.Description}).");
            }
            // A compiler that is a tool of several versions on one machine: its version behind its name names one (CompilerVersion).
            if (target.CompilersHaveVersions && target.CompilerVersionWords != null)
            {
                Console.WriteLine($"For the target {target.Name}, {target.CompilerVersionWords}");
            }
            else if (target.CompilersHaveVersions)
            {
                Console.WriteLine($"For the target {target.Name}, --compiler {string.Join(", ", target.Compilers)} may each have the version of the compiler behind the name, in numbers " +
                    $"({target.Compilers[0]}-14, {target.Compilers[^1]}-14.44): by as many numbers as are given, the newest compiler of that version on this machine that builds for the platform, and no other. " +
                    "Run 'cs2x toolchains' for the versions this machine has.");
            }
        }
        foreach (Target target in Targets)
        {
            if (target.GraphicsApis.Count == 0) continue;
            // What goes with what: each graphics API in each of its versions, and the versions of the language it takes.
            Console.WriteLine();
            Console.WriteLine($"For the target {target.Name}, {BuildSelection.GraphicsApiOption} names the graphics API the shaders are compiled for, always with its version, which says what {(target.StandardIn == StandardPlace.Architecture ? "--arch" : "--compiler")} it takes:");
            foreach (GraphicsApi api in target.GraphicsApis.Where(api => api.Supported))
            {
                LanguageStandard? own = target.StandardOf(api, null);
                Console.WriteLine($"  {(BuildSelection.GraphicsApiOption + " " + api.Name).PadRight(22)}{api.Description}: {string.Join(", ", api.Standards.Select(name => target.Standards.FirstOrDefault(standard => standard.Name == name) is LanguageStandard standard ? target.WordOf(standard) : name))}"
                    + (own != null ? $"; without --arch: {target.WordOf(own)}" : "")
                    + string.Join("", api.CompilerDefaultStandards.Select(each => $" ({each.Value} with --compiler {each.Key})"))
                    + (api.OnlyWhenNamed ? "; only when it is named" : ""));
            }
            if (target.CompilerGraphicsApis.Count > 0)
            {
                Console.WriteLine($"For the target {target.Name}, each compiler compiles for its graphics APIs alone: " +
                    string.Join(", ", target.Compilers.Where(target.CompilerGraphicsApis.ContainsKey).Select(each => $"--compiler {each} for {string.Join(" and ", target.CompilerGraphicsApis[each].Select(family => target.GraphicsApis.First(api => api.Family == family).FamilyDescription))}")) + ".");
            }
            Console.WriteLine($"For the target {target.Name}, no {BuildSelection.GraphicsApiOption} is the oldest graphics API{(target.CompilerGraphicsApis.Count > 0 ? " of the compiler" : "")} that takes the version of the language" +
                (target.DefaultGraphicsApi is GraphicsApi first ? $": {BuildSelection.GraphicsApiOption} {first.Name} ({first.Description}) for {target.WordOf(target.DefaultStandard!)}." : "."));
            // Which system has which API: a platform that is named has to have the API of the build.
            Console.WriteLine($"For the target {target.Name}, a platform that is named (--platform) has to have the graphics API: " +
                string.Join("; ", target.GraphicsApis.Where(api => api.Supported && api.Systems.Count > 0).GroupBy(api => api.SystemsDescription).Select(group => $"{string.Join(", ", group.Select(api => api.Name))} for {group.Key}")) + ".");
        }
        foreach (Target target in Targets)
        {
            if (target.Extensions.Count == 0) continue;
            // What a build leaves off until it is named, and for which versions of the language.
            Console.WriteLine();
            Console.WriteLine($"For the target {target.Name}, {BuildSelection.ExtensionOption} <name>[,<name>...] turns on what a build leaves off until it is named, because not every implementation has it:");
            foreach (TargetExtension extension in target.Extensions)
            {
                string[] versions = extension.Standards.Select(name => target.Standards.FirstOrDefault(standard => standard.Name == name) is LanguageStandard standard ? target.WordOf(standard) : name).ToArray();
                string forVersions = extension.StandardsText ?? string.Join(", ", versions);
                string[] apis = extension.Apis.Select(family => target.GraphicsApis.FirstOrDefault(api => api.Family == family) is { FamilyDescription.Length: > 0 } api ? api.FamilyDescription : family).ToArray();
                string[] its = (apis.Length > 0 ? new[] { string.Join(", ", apis) } : Array.Empty<string>()).Concat(versions.Length > 0 ? new[] { forVersions } : Array.Empty<string>()).ToArray();
                Console.WriteLine($"  {(BuildSelection.ExtensionOption + " " + extension.Name + " ").PadRight(39)}{extension.Description}{(its.Length > 0 ? $"; for {string.Join(" with ", its)} alone" : "")}");
            }
        }
        Console.WriteLine();
        Console.WriteLine("A target is the output. What the program runs on is the platform: run 'cs2x platforms'. The version of the language the output is written in is part of the name of the compiler (javac-25, cpython-3.4) or of the architecture (hlsl-5.0), never a platform; the level of JavaScript is the one that is (es6).");
        return ExitSuccess;
    }

    /// <summary>The names "--platform" takes, for a message.</summary>
    private static string PlatformNames => string.Join(", ", PlatformCatalog.Names);

    /// <summary>Processors as "--arch" names them, for a message: "x64, arm64".</summary>
    private static string ProcessorNames(IEnumerable<CpuArchitecture> processors) => string.Join(", ", processors.Select(PlatformCatalog.ArchitectureName));

    /// <summary>
    /// The width of the first column of a list of platforms: the longest name with its processor
    /// (linux-standard-6 riscv64 and its like, 24 characters) and two spaces, so
    /// that what follows starts in the same place on every line.
    /// </summary>
    public static int PlatformColumnWidth { get; } = PlatformCatalog.All.Max(platform => platform.FullName.Length) + 2;

    /// <summary>What "cs2x toolchains" says of a compiler that builds a platform with a note (CToolchain.OlderPlatformNote).</summary>
    private const string NewerLibraries = "with a note: its libraries are made for a newer system";

    /// <summary>A platform name as the first column of a list (<see cref="PlatformColumnWidth"/>).</summary>
    private static string PlatformColumn(string name) => name.PadRight(PlatformColumnWidth);

    private static int ListPlatforms()
    {
        NativePlatform host = PlatformCatalog.Host();
        foreach (Platform platform in PlatformCatalog.All)
        {
            string line = PlatformColumn(platform.FullName) + platform.Description;
            if (platform is NativePlatform native)
            {
                line += native.CpuFeatures.Count > 0 ? "; CPU: " + string.Join(", ", native.CpuFeatures) : "; CPU: the base of the architecture";
            }
            else if (platform is HostedPlatform hosted)
            {
                line += "; built with " + CToolchainLocator.HostedName(hosted);
            }
            else if (platform is JavaScriptPlatform)
            {
                line += "; for the target " + JSCompiler.Target.Name;
            }
            else if (platform is RokuPlatform)
            {
                line += "; for the target " + BrightScriptCompiler.Target.Name;
            }
            Console.WriteLine(line);
        }
        Console.WriteLine();
        Console.WriteLine($"A platform is named with --platform, and its processor with --arch: --platform win-11 --arch arm64. A platform without a processor has --arch {BuildSelection.NoArchitectureName}, which is also what it has without the option.");
        Console.WriteLine(PlatformCatalog.All.Contains(host)
            ? $"Without --platform, and with --platform {PlatformCatalog.AutoName}: {host.Name} (this machine). Without --arch: {PlatformCatalog.ArchitectureName(host.Architecture)} (this machine)."
            : $"Without --platform, and with --platform {PlatformCatalog.AutoName}: no platform is {PlatformCatalog.MachineWords(host)}, so the platform has to be named.");
        foreach (Target target in Targets)
        {
            // A target whose platforms are no systems a machine that builds could be has one of its own for a command line that names none.
            if (target.DefaultPlatform != null) Console.WriteLine($"Without --platform, for the target {target.Name}: {target.DefaultPlatform.Name}.");
        }
        string[] withoutProcessor = Targets.Where(each => each.Supports(host) && string.Equals(each.Architecture, BuildSelection.NoArchitectureName, StringComparison.Ordinal)).Select(each => each.Name).ToArray();
        Console.WriteLine(
            $"The targets {string.Join(", ", Targets.Where(each => each.Supports(host)).Select(each => each.Name))} are for the systems (Windows, Linux and macOS; this machine without --platform). " +
            $"A program of the target{(withoutProcessor.Length == 1 ? "" : "s")} {string.Join(", ", withoutProcessor)} is for no processor on any of them (--arch {BuildSelection.NoArchitectureName}). " +
            "The version of a language (java-25, python-3.4, hlsl-5.0) is no platform: it is part of the name of the compiler (--compiler javac-25, cpython-3.4) or of the architecture (--arch hlsl-5.0); run 'cs2x targets'.");
        return ExitSuccess;
    }

    /// <summary>
    /// The project of the program the command line names, and the solution it was found in
    /// (ProjectLoader.ResolveProgram). Null after an error, which is written here.
    /// </summary>
    private static ProgramSource? ResolveProgram(string project, string? projectName, string? configuration, Target target, IReadOnlyDictionary<string, string>? properties)
    {
        try
        {
            return ProjectLoader.ResolveProgram(project, projectName, properties, target.CoreLibrary, target.StartsAtMain, target.Name, configuration);
        }
        catch (ProjectLoadException exception)
        {
            Console.Error.WriteLine(CompilerDiagnostic.Error(FrontEnd.ProjectErrorId, exception.Message));
            return null;
        }
    }

    private static void PrintUsage()
    {
        Console.WriteLine(
            """
            cs2x - C# subset transpiler: an output (C, JavaScript, Java, Python, BrightScript,
            HLSL, GLSL or the Metal Shading Language), which the compiler names, for a platform

            Usage:
              cs2x <project.csproj | solution.sln | solution.slnx | directory> [options] [-- program arguments]
              cs2x toolchains            list the C compilers, the BoehmGC source, the JDK, the Pythons,
                                         brs-node and the HLSL, GLSL and Metal compilers that
                                         were found
              cs2x targets               list the targets (the outputs) and the compiler of each
              cs2x platforms             list the platforms
              cs2x --version             print the version
              cs2x --help                print this help (also -h, help and /?)

            Options:
              -c, --compiler <name>      the tool that takes the output, which is also what says
                                         what the output is: no option names the output apart
                                         from it. It means the same for every target.
                                         gcc, clang, msvc or auto: C source, and a native
                                         program built from it. Without the option: auto, the
                                         first C compiler that builds for the platform, so
                                         'cs2x App' builds a C program; a build that writes
                                         the source alone (--output-type exe-source) looks for
                                         no compiler. Each of the three is also named with the
                                         version of the compiler behind it, in numbers: gcc-14,
                                         clang-20, msvc-14, msvc-14.44. That is the newest
                                         compiler of the machine whose own version begins with
                                         those numbers (msvc-14 is any 14.x, msvc-14.44 any
                                         14.44.x; for msvc the number is the one of the
                                         compiler toolset, not of Visual Studio or of cl), and
                                         when the machine has none the build ends with the
                                         versions it has: no other compiler is used in its
                                         place. 'cs2x toolchains' lists the versions.
                                         fxc and dxc take a version the same way (the version
                                         of the file of the compiler: fxc-10.0.22621, dxc-1.9),
                                         and the fxc of the DirectX SDK of June 2010 is
                                         fxc-9.29.
                                         javac, or javac-25: Java source, one .java file for each
                                         C# type, and <project>.jar, which a Java virtual machine
                                         runs, built by the Java compiler of a JDK 25 or later
                                         (CS2X_JDK, else JAVA_HOME, else javac on PATH). The
                                         number is the release of Java the program is written
                                         for: its language and library, and the oldest Java
                                         virtual machine that runs it. 25 is the only one so far,
                                         and what javac alone means.
                                         js: JavaScript source, one file that a browser or
                                         node.js runs, and a page, <project>.html, that loads it
                                         in a browser. JavaScript is not compiled, so the
                                         compiler has the name of the language. The program is
                                         for every engine that has the level of its platform
                                         (--platform es6), and says so and ends with exit code
                                         70 where it is started in one that has not.
                                         js-chrome-41, js-firefox-40, js-safari-9 or js-node-4:
                                         the same program for one JavaScript engine alone, from
                                         that version on. It runs in newer versions of that
                                         engine and refuses to run in another one (exit code 70).
                                         A program for node.js alone has no page.
                                         cpython, cpython-3.4 or cpython-2.7: Python source, one
                                         file, <project>.py, that CPython runs, the Python of
                                         python.org. Not compiled either. The number is the
                                         version of Python the program is written in: Python 3
                                         from version 3.4 on (cpython-3.4, and what cpython alone
                                         means) or Python 2.7. Python 2 and Python 3 are two
                                         languages: a program for one says so when the other
                                         starts it, and ends with exit code 70.
                                         brightscript: BrightScript source, a Roku channel,
                                         which is a manifest, one file, source/<project>.brs,
                                         and the two as <project>.zip. The Roku device that runs
                                         the channel compiles it.
                                         fxc or dxc: HLSL source, the shaders of a project,
                                         which has no Main. Each class that derives from
                                         CS2X.Shader and is marked [ShaderEmit] is one file,
                                         <Class>.hlsl, with its vertex and its pixel function;
                                         the compiler compiles each stage, and the shader is one
                                         binary file, <Class>.shader: a header, the metadata,
                                         which says what the shader reads and writes, and the
                                         compiled program of each stage. fxc compiles up to
                                         hlsl-5.1 and dxc compiles hlsl-6.0 and later (--arch);
                                         the other pairing is an error, and without --arch and
                                         --target it is hlsl-5.0 with fxc and hlsl-6.0 with dxc
                                         (CS2X_FXC or CS2X_DXC, the executable or its folder;
                                         else PATH; else the newest Windows SDK), and the pixel
                                         shaders of hlsl-1.1 to hlsl-1.4 are compiled by the fxc
                                         of the DirectX SDK of June 2010 (CS2X_DXSDK, else
                                         DXSDK_DIR, else its folder under Program Files). For
                                         Vulkan (--target vulkan-1.0) dxc writes SPIR-V, which
                                         the dxc of the Vulkan SDK does (VULKAN_SDK).
                                         driver or glslc: GLSL source, the shaders of the same
                                         kind of project. Each shader is one file for each
                                         stage, <Class>.vert and <Class>.frag, and one binary
                                         file, <Class>.shader, with the metadata and the program
                                         of each stage. driver is the OpenGL driver, which
                                         compiles GLSL when a program loads the shader: the
                                         build compiles nothing, the program of a stage is its
                                         GLSL, and glslang checks it where it is found
                                         (CS2X_GLSLANG, else the Vulkan SDK, else PATH). glslc
                                         compiles each stage to SPIR-V for Vulkan (CS2X_GLSLC,
                                         else the Vulkan SDK, else PATH). Each compiles for its
                                         graphics APIs alone: driver for OpenGL and OpenGL ES,
                                         glslc for Vulkan (--target opengl-3.3, gles-3.0,
                                         vulkan-1.0). Only what the specification of the version
                                         has is written: the core profile, no extension of a
                                         vendor.
                                         metal: source of the Metal Shading Language, the
                                         shaders of the same kind of project. Each shader is one
                                         file for each stage, <Class>.vert.metal and
                                         <Class>.frag.metal, and one binary file,
                                         <Class>.shader, with the metadata and the library of
                                         Metal of each stage. metal is Apple's compiler of the
                                         language, the one compiler of the target: with
                                         metallib it compiles each stage into a library when
                                         the shader is built, as fxc compiles HLSL, and no
                                         driver compiles the source. It is part of Xcode on a
                                         Mac (xcrun), and is found on PATH or through
                                         CS2X_METAL elsewhere. Without it a build is an error
                                         that says so, and --output-type source writes the
                                         sources alone.
                                         A run builds with one compiler: a list of names, or the
                                         option given twice, is refused.
                                         Of the C compilers: for a Windows platform
                                         it is clang or msvc: gcc is not supported for Windows
                                         and is refused there, and clang is the one Microsoft
                                         provides with Visual Studio, the only Clang supported
                                         and tested on Windows (CS2X_CLANG may name another,
                                         unsupported and untested). For a macOS platform it is
                                         clang, the one of Apple's build tools (Xcode or the
                                         Command Line Tools), which builds for both processors
                                         of a Mac; gcc is not supported for macOS and is refused
                                         there. A hosted platform has
                                         one compiler of its own, from its SDK, and auto is that
                                         one: emcc (wasm-2.0), emcc-fastcomp (asmjs), nacl-gcc
                                         (nacl-37), pnacl-clang (pnacl-37). 'cs2x toolchains'
                                         says what was found and what was looked for.
                                         A name that is none of these compilers is refused with
                                         the list of them, and the name of a target with the
                                         compiler that names it (python: --compiler cpython).
                  --output-type <type>   what the run writes. For a program:
                                         exe: a program that starts at Main. The default.
                                         library: the program as a library a host application
                                         loads.
                                         exe-source: the source of the program, and the
                                         compiler is not run: the C source without the
                                         executable, the .java files without the .jar. The
                                         compiler still names the output (--compiler javac
                                         --output-type exe-source). For js, cpython and
                                         brightscript nothing is compiled, so it writes what
                                         exe writes.
                                         library-source: the source of the library, and the
                                         compiler is not run.
                                         The target c has library and library-source for
                                         Windows, Linux and macOS: a .dll, .so or .dylib, or
                                         a .lib or .a with --output-library static, in the
                                         directory of its compiler in the output directory,
                                         with cs2x_library.h. A host calls CS2X_Main, which
                                         runs the program, and CS2X_Shutdown to ask it to
                                         end, and while Main runs it calls the exported
                                         methods from any of its threads.
                                         For a hosted platform (wasm-2.0, asmjs, nacl-37,
                                         pnacl-37) a library is its source: library-source
                                         writes the C and cs2x_library.h, which the compiler
                                         of the platform compiles with the C of the host.
                                         For the target java both write the .java files
                                         without a main, which a host compiles with its
                                         own: cs2x.Start has CS2X_Main, CS2X_Shutdown and
                                         the exported methods, and no .jar is built.
                                         For the target python both write the .py file as a
                                         module that starts nothing when a host imports it,
                                         with CS2X_Main, CS2X_Shutdown and the exported
                                         methods as its functions.
                                         For the target js library-source writes the .js file
                                         so that it starts nothing when it is loaded and
                                         gives its host one object (require in node.js, a
                                         global with the name of the file elsewhere) with
                                         CS2X_Main, CS2X_Shutdown and the exported methods.
                                         For the target brightscript library-source writes
                                         the one .brs file without the Main of a channel,
                                         with CS2X_Main, CS2X_Shutdown and the exported
                                         methods as its functions: a file of the channel of
                                         a host. No manifest and no .zip are written.
                                         --run is for exe alone, and --llvm-jit is not for
                                         library and library-source.
                                         For the shader targets (hlsl, glsl, metal):
                                         binary: the shaders, compiled, each as one .shader
                                         file. The default.
                                         source: the sources of the shaders alone (the .hlsl
                                         files, the .vert and .frag files, the .vert.metal and
                                         .frag.metal files), and the compiler is not run.
                                         A type of a program is an error for a shader build,
                                         and one of a shader build for a program. One output
                                         per run: the option given twice is refused.
                  --output-library <kind>
                                         the kind of a library (--output-type library or
                                         library-source): dynamic, one a host loads when it
                                         runs (.dll, .so, .dylib), which is the default, or
                                         static, one that is linked into the host (.lib on
                                         Windows, .a elsewhere). For the C target. A hosted
                                         platform (wasm-2.0, asmjs, nacl-37, pnacl-37) has
                                         static alone, which it is there without the option.
                                         An error without a library, and for the targets js,
                                         java, python and brightscript, whose library has one
                                         form.
                  --target <api>         the graphics API the shaders of a shader build are
                                         compiled for, always with its version, which says what
                                         the shaders may be written in (--arch):
                                         d3d-8 (hlsl-1.1), d3d-8.1 (hlsl-1.1 to hlsl-1.4),
                                         d3d-9 (hlsl-1.1 to hlsl-3.0, with hlsl-2.b and
                                         hlsl-2.a), d3d-10 (hlsl-4.0), d3d-10.1 (hlsl-4.0,
                                         hlsl-4.1), d3d-11 (hlsl-4.0 to hlsl-5.0), d3d-12
                                         (hlsl-5.0 and later), with --compiler fxc or dxc;
                                         vulkan-1.0, vulkan-1.1, vulkan-1.2, vulkan-1.3 with
                                         --compiler dxc (hlsl-6.0 and later, written as SPIR-V;
                                         dxc has no vulkan-1.4, which is an error with it) and
                                         vulkan-1.0 to vulkan-1.4 with --compiler glslc
                                         (glsl-4.20 and later, glsl-es-3.10 and later);
                                         opengl-2.0 (glsl-1.10), opengl-2.1 (to glsl-1.20),
                                         opengl-3.0 (to glsl-1.30), opengl-3.1 (glsl-1.30,
                                         glsl-1.40), opengl-3.2 (glsl-1.40, glsl-1.50),
                                         opengl-3.3 (glsl-1.40 to glsl-3.30), opengl-4.0,
                                         opengl-4.1, opengl-4.2, opengl-4.3, opengl-4.4,
                                         opengl-4.5, opengl-4.6 (each glsl-1.40 to its own
                                         GLSL), and gles-2.0 (glsl-es-1.00), gles-3.0, gles-3.1,
                                         gles-3.2 (each glsl-es-1.00 to its own GLSL ES), with
                                         --compiler driver;
                                         metal-1.1, metal-1.2, metal-2.0, metal-2.1, metal-2.2,
                                         metal-2.3, metal-2.4, metal-3.0, metal-3.1, metal-3.2,
                                         metal-4.0, metal-4.1 (each msl-1.1 to the MSL of its
                                         own number: the Metal of macOS 10.11, 10.12, 10.13,
                                         10.14, 10.15, 11, 12, 13, 14, 15, 26 and 27), with
                                         --compiler metal. 'cs2x targets' prints the table.
                                         A version of the language the API does not take is an
                                         error that names what it takes (--target d3d-9 --arch
                                         hlsl-4.0), and so is an API without its version
                                         (--target d3d) and one the compiler does not compile
                                         for, which names the compiler that does. Without
                                         --arch the version is the one of the API (--target
                                         d3d-9: hlsl-3.0; --target opengl-2.1: glsl-1.20; for
                                         d3d-12 and Vulkan the one of the compiler). Without
                                         --target the API is the oldest one of the compiler
                                         that takes the version: d3d-11 for hlsl-5.0, d3d-9
                                         for hlsl-3.0, opengl-3.3 for glsl-3.30, gles-3.0 for
                                         glsl-es-3.00, vulkan-1.0 with glslc, metal-2.3 for
                                         msl-2.3. The version of
                                         Vulkan is what dxc and glslc write the SPIR-V for, and
                                         the version of Metal the oldest macOS a library of a
                                         stage is compiled for.
                                         d3d-8 and d3d-8.1 are built only when they are named:
                                         their vertex program is not the one of Direct3D 9
                                         (it has no dcl and no def instructions; the file of
                                         the shader has the input registers and the numbers).
                                         A platform that is named has to have the API:
                                         --platform linux-standard-6 --target d3d-11 is an
                                         error, as are d3d-12 before win-10, d3d-10 and d3d-11
                                         before win-vista, Vulkan before win-7, and on macOS
                                         every Direct3D and the OpenGL versions other than 2.0,
                                         2.1 and 3.2 to 4.1. Metal is of macOS alone, each
                                         version from the macOS it came with on: --platform
                                         macos-12 --target metal-3.0 is an error, and so is
                                         --compiler metal with a Windows or a Linux platform.
                                         Without --platform a shader build
                                         is held to no system ('cs2x targets' has the table).
                                         With any other compiler the option is an error: it
                                         does not name the output, which the compiler does
                                         (--compiler javac, not --target java).
                  --target-extension <name>[,<name>...]
                                         what the target writes only when it is named: a part
                                         of a language or of a graphics API that its
                                         specification lets an implementation leave out. Every
                                         extension is off without the option, so that a build
                                         runs wherever its target does, and what an extension
                                         allows is a compiler error without it, which names
                                         the extension. The code analyzers do not report it.
                                         The target glsl has three for --arch glsl-es-1.00
                                         that are the limits of that version (appendix A of
                                         its specification lets OpenGL ES 2.0 hardware refuse
                                         them): gles-dynamic-loop (a 'for' loop that is not one int
                                         or float counter declared in its header with a
                                         constant, compared with a constant, stepped by ++,
                                         --, += or -= a constant and unchanged in its body),
                                         gles-while-loop ('while' and 'do' loops) and
                                         gles-dynamic-index (an index of an array, a vector or
                                         a matrix made of more than constants and counters of
                                         such loops; an index of a uniform needs it in a pixel
                                         function only). It has nine that are extensions of
                                         GLSL, which the shader then asks for ('#extension
                                         ... : require'). For glsl-es-1.00: gles-derivatives
                                         (Ddx, Ddy, Fwidth), gles-texture-lod (SampleLevel in
                                         a pixel function, SampleGrad), gles-frag-depth
                                         (SV_Depth), gles-draw-buffers (more than one color)
                                         and gles-texture-3d (Texture3D). For glsl-1.10 and
                                         glsl-1.20: opengl-texture-lod (SampleLevel in a pixel
                                         function, SampleGrad) and opengl-gpu-shader4 (the
                                         operators on the bits of an int, SV_VertexID,
                                         SV_InstanceID, Load). For glsl-es-3.10 with OpenGL
                                         ES: gles-geometry (a geometry function, [Geometry])
                                         and gles-tessellation (a hull and a domain function,
                                         [Hull], [Domain]). A geometry function is built for
                                         Vulkan only with vulkan-geometry, and a hull and a
                                         domain function only with vulkan-tessellation, for
                                         hlsl with dxc and for glsl with glslc: a device runs
                                         them only where it has the feature. A mesh and an
                                         amplification function ([Mesh], [Amplification]) are
                                         built only with d3d-mesh-shader for hlsl-6.5 and
                                         later with Direct3D 12, and with vulkan-mesh-shader
                                         for Vulkan 1.2 and later, from hlsl-6.5 and later
                                         with dxc and from glsl-4.50 and glsl-4.60 with glslc.
                                         A ray a function traces itself (RayQuery,
                                         RaytracingAccelerationStructure) is built only with
                                         d3d-ray-tracing for hlsl-6.5 and later with Direct3D
                                         12, and with vulkan-ray-query for Vulkan 1.2 and
                                         later, from hlsl-6.5 and later with dxc and from
                                         glsl-4.60 with glslc.
                                         And a type a device computes
                                         with only where it has the feature is built only
                                         with its name: d3d-double (double) and d3d-int64
                                         (long, ulong) for the target hlsl with Direct3D,
                                         vulkan-double and vulkan-int64 for hlsl with Vulkan,
                                         vulkan-double for glsl with glslc. The target metal
                                         has no extensions. A name the target
                                         does not have, and one for another version of the
                                         language or another graphics API than the build has,
                                         is an error. 'cs2x targets' lists them.
                  --platform <name>      what the program runs on: a system or a host, without
                                         its processor (--arch). It means the same for every
                                         target, and is never a version of a language: that is
                                         part of the name of the compiler (--compiler javac-25,
                                         cpython-3.4) or of the architecture (--arch hlsl-5.0),
                                         and --platform java-25 is an error that says so.
                                         Windows: win-xp, win-vista, win-7, win-8, win-10,
                                         win-11. Linux, with the major version of the kernel:
                                         linux-standard-6, linux-standard-7 (Linux as a PC has
                                         it; what a Linux machine is), linux-embedded-6,
                                         linux-embedded-7 (Linux on a device; the same, and
                                         --thread-emulation is allowed). macOS: macos-11 to
                                         macos-15, macos-26, macos-27. A version is the oldest
                                         system the program starts on.
                                         Or a host that stands in for a system: wasm-2.0
                                         (WebAssembly), asmjs (asm.js), nacl-37 (Native Client)
                                         and pnacl-37 (Portable Native Client) for the target c,
                                         of which only Native Client is for a processor; es6
                                         (any JavaScript engine that has ECMAScript 6, which is
                                         ES2015) for the target js, the one target whose
                                         platform is the level of its language, since an engine
                                         of that level is what runs the program, on any system;
                                         roku-11.5, roku-9.4 and roku-7.1 (a Roku device with
                                         that Roku OS or a later one) for the target
                                         brightscript.
                                         Or auto, which is the default: the system of this
                                         machine, for the targets c, java, python, hlsl, glsl and
                                         metal alike, and an error on a machine that is none of the
                                         platforms. For the target js it is es6, and for the
                                         target brightscript roku-11.5: no machine that builds
                                         is a JavaScript engine or a Roku device.
                                         The platform decides what the target may use: for C, the
                                         C standard (C89 always compiles; newer C only where the
                                         platform has it), the CPU features and the oldest system
                                         the executable starts on. A C compiler that cannot build
                                         for the platform is refused. Of several Visual C++
                                         versions on a machine, msvc is the newest that can.
                                         A C program runs only on the kind of processor it was
                                         built for: started on a machine with another (an x86
                                         program on x64, an x64 program on ARM64), it says so
                                         and ends.
                                         A JavaScript program started in an engine without the
                                         level of its platform says so and ends with exit code
                                         70. A BrightScript program is written
                                         with what the BrightScript of its Roku OS has: roku-9.4
                                         has no continue (a loop is written without it), and
                                         roku-7.1, the oldest the target supports, no try, catch
                                         and throw either (the program is built as with
                                         --no-try-catch).
                  --arch <architecture>  what the output is made for: the processor of the
                                         platform, x64, x86, arm64 or riscv64 (also amd64,
                                         x86-64, x86_64; i386, i686, win32; aarch64; rv64);
                                         none, where no processor runs the output; or hlsl,
                                         glsl or msl, for the targets hlsl, glsl and metal,
                                         whose shaders graphics hardware runs.
                                         For the targets c and java, default: the processor of
                                         this machine, and none for a platform without one. A
                                         platform has the processors its system has (win-11: x64
                                         and arm64; win-10: also x86; an older Windows: x64 and
                                         x86; Linux: x64, arm64, riscv64; macOS: x64 and arm64,
                                         macos-27 arm64 only; nacl-37: x64 and x86), and any
                                         other is an error. The platforms without a processor
                                         are wasm-2.0, asmjs, pnacl-37, es6 and the roku ones: a
                                         processor is an error with them, and none is an error
                                         with a platform that has processors.
                                         For the target java it is the processor of the system,
                                         as for the target c, and none is an error.
                                         For the target python it is none on every platform,
                                         which is also the default: Python runs the source, on
                                         any processor. A processor is an error with it.
                                         For the target hlsl it is hlsl on every platform, which
                                         is also the default, or one version of HLSL, which is
                                         the shader model: hlsl-1.1, hlsl-1.2, hlsl-1.3,
                                         hlsl-1.4, hlsl-2.0, hlsl-2.b, hlsl-2.a, hlsl-3.0,
                                         hlsl-4.0, hlsl-4.1, hlsl-5.0 (what hlsl alone means
                                         with fxc), hlsl-5.1, hlsl-6.0 (what it means with dxc),
                                         hlsl-6.1, hlsl-6.2, hlsl-6.3, hlsl-6.4, hlsl-6.5,
                                         hlsl-6.6, hlsl-6.7, hlsl-6.8 and hlsl-6.9. The version
                                         is here and not in the name of the compiler because
                                         fxc and dxc each compile several.
                                         It decides what a shader may use and how it is written:
                                         constant buffers, a switch, bitwise operators, uint and
                                         Texture2DArray from hlsl-4.0 on, double from hlsl-5.0
                                         on, long and ulong from hlsl-6.0 on, SampleLevel from
                                         hlsl-3.0 on, the derivatives of a pixel function (Ddx,
                                         Ddy, Fwidth, SampleGrad) from hlsl-2.a on, and a
                                         handful of functions in a pixel function before
                                         hlsl-2.0. What a version lacks is an error that names
                                         the version. A processor and none are errors with the
                                         target hlsl, and hlsl is an error with every other
                                         target.
                  --arch-vs <version>    for the target hlsl: the version of HLSL of the vertex
                  --arch-ps <version>    functions (--arch-vs) and of the pixel functions
                                         (--arch-ps) alone, where the two differ: --arch-vs
                                         hlsl-3.0 --arch-ps hlsl-2.0. Direct3D 9 runs a vertex
                                         shader of one version with a pixel shader of another,
                                         and some of its hardware has only such a pair, so the
                                         build is for --target d3d-9, with that option or
                                         without it. With any other graphics API different
                                         versions are an error, and so is a pixel shader of
                                         hlsl-3.0 with a vertex shader of an older version,
                                         which Direct3D 9 does not run, and --arch-vs with a
                                         version that has no vertex shader of its own (hlsl-1.2
                                         to hlsl-1.4, hlsl-2.b). A stage that is not
                                         named has the version of --arch, and without --arch
                                         the one of the other stage. Each function may use what
                                         the version of its stage has. An error with every
                                         other target.
                                         For the target glsl it is glsl on every platform, which
                                         is also the default, or one version of GLSL or of GLSL
                                         ES, two languages that count their versions apart:
                                         glsl-1.10 (OpenGL 2.0), glsl-1.20, glsl-1.30, glsl-1.40,
                                         glsl-1.50, glsl-3.30 (OpenGL 3.3; what glsl alone means
                                         with --compiler driver), glsl-4.00, glsl-4.10, glsl-4.20,
                                         glsl-4.30, glsl-4.40, glsl-4.50 (what glsl alone means
                                         with --compiler glslc) and glsl-4.60, and glsl-es-1.00
                                         (OpenGL ES 2.0 and WebGL 1), glsl-es-3.00 (OpenGL ES
                                         3.0 and WebGL 2), glsl-es-3.10 and glsl-es-3.20. A
                                         version before glsl-3.30 or glsl-es-3.00 is written
                                         with the words it has, and what it has none for is an
                                         error that names the version: uint, the bitwise
                                         operators and Texture2DArray before glsl-1.30,
                                         constant buffers with a slot before glsl-1.40 (the
                                         constants are uniforms by name there).
                                         There is no glsl-3.00: that number is one
                                         of GLSL ES, glsl-es-3.00. A version of GLSL ES is for
                                         every platform (--platform win-11 --arch glsl-es-3.00):
                                         the drivers of desktop systems have OpenGL ES too. For
                                         Vulkan it is glsl-4.20 or later, or glsl-es-3.10 or
                                         later: the first versions that say in the source where
                                         everything is bound. An older one is an error with
                                         --compiler glslc. double, and the functions that count
                                         and reverse bits, are from glsl-4.00 on, and GLSL ES
                                         has no double. A processor and none are errors with the
                                         target glsl, and glsl is an error with every other
                                         target.
                                         For the target metal it is msl on every platform, which
                                         is also the default, or one version of the Metal
                                         Shading Language: msl-1.1 (the Metal of OS X 10.11),
                                         msl-1.2, msl-2.0, msl-2.1, msl-2.2, msl-2.3 (macOS 11;
                                         what msl alone means), msl-2.4, msl-3.0, msl-3.1,
                                         msl-3.2, msl-4.0 and msl-4.1 (macOS 27). The source of
                                         a shader is the same in every version; the version is
                                         what the compiler is told (-std), and it decides what
                                         a shader may use: long and ulong from msl-2.3 on,
                                         ReverseBits from msl-2.1 on, and no version has a
                                         double. What a version lacks is an error that names
                                         the version. There is no msl-1.0: it is the language
                                         of the first Metal of iOS, which no Mac has. A
                                         processor and none are errors with the target metal,
                                         and msl is an error with every other target.
                  --project <name>       for a solution with several programs: the project
                                         to build, by the name of its project file (with or
                                         without .csproj) or by its path. A solution with one
                                         program needs no name: a program is an executable
                                         project that references the core library of the
                                         target (for the targets hlsl, glsl and metal: any such
                                         project)
                  --configuration <name> the configuration of C# the projects are read in:
                                         the value of $(Configuration) in every project file
                                         of the program, so the conditions of that
                                         configuration hold and its symbols are defined.
                                         release (the default) and debug are configurations of
                                         every project; in debug every project defines DEBUG,
                                         as the .NET SDK does. Any other name has to be one the
                                         program defines: in the Configurations property of its
                                         project, in a condition of its project file that
                                         compares $(Configuration) with it, or in its solution;
                                         a name that is none of them is an error that lists
                                         them. It says nothing about how the output is built:
                                         that is the same in every configuration.
              -o, --output <dir>         where to write the C, JavaScript, Java, Python,
                                         BrightScript, HLSL, GLSL or Metal Shading Language code,
                                         and the executable, the .jar or the compiled shaders
                                         when they are built
                                         (default: <project>/obj/cs2x)
                  --single-file          write the whole program as one .c file (the default).
                                         Not for the target java: a Java program is one .java
                                         file for each type. The targets js, python and
                                         brightscript always write one file, with or without it,
                                         and the target hlsl one file for each shader, the
                                         target glsl one for each stage of a shader.
                  --multi-file           write one header and one .c file per C# type, plus the
                                         native runtime as separate files. Not for the targets
                                         js, python and brightscript: a JavaScript program, a
                                         Python program and a BrightScript program are always
                                         one file. The target java always
                                         writes one .java file for each type, with or without
                                         it. Not for the targets hlsl, glsl and metal: a shader is
                                         always one file, or one for each stage.
                  --run                  run the executable after building it (--output-type
                                         exe alone). An asmjs program is built and not run: it is for
                                         the asm.js compiler of a browser (Firefox), which loads
                                         the page written next to it.
                                         For the target js: run the program with node.js
                                         (CS2X_NODE, else node on PATH). For the target java: run
                                         the .jar with the Java virtual machine of the same JDK.
                                         For the target python: run the program with the Python
                                         of its version, Python 3 or Python 2.7 (CS2X_PYTHON3 or
                                         CS2X_PYTHON2, the executable or its folder; else the
                                         Pythons registered on Windows; else python3 or python2,
                                         then python, on PATH).
                                         For the target brightscript: run the program in
                                         brs-node, which simulates Roku OS on node.js (CS2X_BRS,
                                         its script brs.cli.js or the folder npm installed it
                                         into, else brs-cli on PATH; node.js as for js). Roku
                                         has no emulator that runs on a PC. A Roku device runs
                                         the .zip file, which is sideloaded onto it.
                                         Not for the targets hlsl, glsl and metal: a shader does
                                         not run by itself.
                  --optimization-level <0|1|2|3>
                                         the level the C compiler optimizes a program at: 0
                                         (-O0, /Od), 1 (-O1, /O1), 2 (-O2, /O2, the default) or
                                         3 (-O3). For Windows, Linux and macOS platforms. Level
                                         0 is no debug build: it has no debug information
                                         (--debug). 3 is refused with Visual C++, which has no
                                         level above /O2; 0, 1 and 3 for a hosted platform; 1
                                         and 3 with --debug; and the option for the targets js,
                                         java, python, brightscript, hlsl, glsl and metal.
                  --llvm-jit             build the program as LLVM IR (bitcode) with a launcher
                                         that compiles it with the LLVM JIT where it is started,
                                         for the processor of that machine, and caches the
                                         result there. Next to the launcher: the bitcode and the
                                         LLVM library of the Clang that wrote it (LLVM-C.dll).
                                         For Clang and Windows x64 platforms, with PortableGC
                                         or the Micro runtime; without --compiler it uses clang.
                                         Not for a library (--output-type library,
                                         library-source); with exe-source it changes nothing.
                                         CS2X_JIT_CACHE names the cache of a start (else
                                         %LOCALAPPDATA%\CS2X\JitCache), and CS2X_JIT_LOG makes
                                         the launcher say what it did.
                  --debug                build without optimization and with debug information.
                                         For the target js: the program says once for each
                                         method of GC it calls, on standard error, what that
                                         method does not do there. For the target java: the
                                         classes keep the names of locals and parameters, and
                                         an exception a check raises says where the error was.
                                         For the target python: the program says once for each
                                         method of GC it calls, on standard error, what Python
                                         cannot answer. For the target brightscript: the same,
                                         on the debug console, for what BrightScript cannot
                                         answer. For the target hlsl, and for the target glsl
                                         with --compiler glslc: the stages are compiled without
                                         optimization and with debug information; the HLSL or
                                         GLSL is the same.
                  --gc <name>            garbage collector: portable (the default, part of the
                                         generated program) or boehm (BoehmGC, built from its source).
                                         boehm is only for Windows, Linux and macOS; every other
                                         platform, the hosted ones among them, has portable only.
                                         How PortableGC finds the references running code holds
                                         is decided by the platform: it reads the stack and the
                                         registers, and only where a program cannot read its own
                                         stack (asmjs, wasm-2.0) the generated code keeps them
                                         in a list of its own (a shadow stack).
                                         Not for the target js: its collector is the one of the
                                         JavaScript engine. No method of GC throws: GC.Collect
                                         does nothing, and what returns a number of the heap
                                         returns 0.
                                         Not for the target java: its collector is the one of the
                                         Java virtual machine, and the methods of GC ask it.
                                         Not for the target python: its collector is the one of
                                         Python. No method of GC throws: GC.Collect asks Python
                                         for a collection, GC.CollectionCount is what Python 3
                                         has counted (0 on Python 2.7) and GC.GetTotalMemory
                                         returns 0.
                                         Not for the target brightscript: its collector is the
                                         one of the Roku device. No method of GC throws:
                                         GC.Collect asks BrightScript for a collection, and
                                         GC.CollectionCount and GC.GetTotalMemory return 0.
                                         Not for the targets hlsl, glsl and metal: a shader
                                         allocates nothing.
                  --bdwgc <dir>          BoehmGC source tree, for --gc boehm with a compiler
                                         (default: the one CS2X_BDWGC names, else ThirdParty/bdwgc)
                  --gc-min-allocation <KB>
                                         the least a program allocates between two collections
                                         of PortableGC, in kilobytes: 64 to 1048576 (default:
                                         1024, which is 1 MB, on Windows, Linux and macOS platforms;
                                         64 on hosted platforms). More is fewer collections
                                         and that much more garbage in memory; less is a
                                         smaller heap and more collections. It is a lower
                                         bound only: a program with more live data than this
                                         collects when it has allocated as much as was live
                                         after the last collection. Refused with --gc boehm,
                                         which has its own rule, and for every target but c.

            Performance and size options. A program is built for maximum performance by default:
            nothing is checked in order to raise an exception, and what a check would have caught
            is undefined behaviour, as in C. These options turn checks on. Each one applies to the
            whole build: every project, the core library included. They are not read from project
            files. throw, try, catch and finally work in every build but one without try and catch
            (--no-try-catch, below). (In a Python program what a
            check would have caught is an error of Python, or the answer of Python: no catch of
            the program sees the error, and it ends the program with exit code 1. In a BrightScript
            program it is mostly the answer of BrightScript and no error: an element outside an
            array reads as null, and storing one makes the array longer; a member of a null
            reference is an error of BrightScript, which no catch of the program sees.)
            None of these options is for the targets hlsl, glsl and metal: a shader has no
            exceptions and no references, so there is nothing a check could report.
                  --null-checks          using a null reference raises NullReferenceException
                  --bounds-checks        an array or string index out of range raises
                                         IndexOutOfRangeException, a negative length of a new
                                         array OverflowException
                  --cast-checks          a wrong cast raises InvalidCastException
                  --arithmetic-checks    integer division by zero raises DivideByZeroException,
                                         and the smallest integer divided by -1 OverflowException
                  --argument-checks      library routines validate their arguments (Substring,
                                         Array.Copy, new string(...), null passed to Format and
                                         Parse)
                  --checks               all of the checks above, for debugging
                  --stack-nulling        zero the locals of generated functions on entry
                                         ([SkipLocalsInit] in source has no effect either way).
                                         It changes nothing in a Python program or in a
                                         BrightScript program.
                  --collections <speed|memory>
                                         how the generic collections (List<T>, Dictionary<TKey,
                                         TValue>, HashSet<T>) keep their items.
                                         speed: in an array with spare capacity that doubles
                                         when it is full, with a count, so adding an item is
                                         fastest. memory: in an array exactly as long as the
                                         collection, resized by one item at a time, so nothing
                                         is kept spare. The platform decides the default, and
                                         the option overrides it: speed on every platform so
                                         far. Not for the targets js, java, python and
                                         brightscript: their collections have one layout, the
                                         one of the target. Not for the targets hlsl, glsl and
                                         metal, which have no collections.
                  --no-simd              compute the vector types of System.Numerics and
                                         System.Runtime.Intrinsics (Vector<T>, Vector64<T> to
                                         Vector512<T>, Vector4, Quaternion, Matrix4x4) with
                                         plain C that is the same for every processor. It is
                                         the master switch for SIMD: --simd-level,
                                         --simd-vector and --simd-extension are ignored next
                                         to it, wherever they are on the command line, and are
                                         no error. The program is the one a build without any
                                         of them is: no instructions for the C compiler, a
                                         Vector<T> of 128 bits. SIMD is off until a level or a
                                         set for a type asks for it, so the option changes
                                         something only next to one of them. Without it and
                                         with a level the types are computed with SIMD
                                         instructions where the platform and the C compiler
                                         have them: on x64 with GCC, Clang and Visual C++, on
                                         ARM64 with GCC and Clang, on 64-bit RISC-V with Clang
                                         and with GCC from version 14 on. Every other
                                         processor, the hosted platforms and a platform whose
                                         C is C89 (win-xp) get the plain C in
                                         every build. A program that does not depend on how
                                         wide a Vector<T> is prints the same either way. For
                                         the target c only: the targets js, java, python and
                                         brightscript compute these types in their own
                                         language and have no SIMD, and the targets hlsl and
                                         glsl do not have the types.
                  --simd-level <none|x86-64-v1|x86-64-v2|x86-64-v3|x86-64-v4|armv8-a|armv9-a|rv64gcv>
                                         the level of processors the whole program is built
                                         for (default: none): the C compiler may use its
                                         instructions everywhere, and the vector types are
                                         computed with them. A level has only what its
                                         specification requires of every processor of the
                                         level; anything a processor of the level may lack is
                                         an extension (--simd-extension). x86-64-v1 to
                                         x86-64-v4 are for x64 (SSE2; SSE4.2 and POPCNT; AVX2,
                                         FMA and BMI; AVX-512), armv8-a (NEON) and armv9-a
                                         (ARMv9.0-A, built without SVE and SVE2, which are
                                         extensions) for ARM64, and rv64gcv (the vector
                                         extension) for 64-bit RISC-V. What a level gives the
                                         vector types: Vector64<T> and Vector128<T> its
                                         instructions of 128 bits (sse2, from x86-64-v2 on
                                         sse4.2, neon, rvv), Vector256<T> avx2 from x86-64-v3
                                         on and rvv256 with the extension zvl256b, Vector512<T>
                                         avx512 at x86-64-v4, and a type without instructions
                                         of its own width what the next narrower type is on.
                                         Vector<T> is as Vector256<T> where the level has
                                         registers of 256 bits and as Vector128<T> elsewhere;
                                         at x86-64-v4 it stays at 256 bits
                                         (--simd-vector vector=avx512 makes it 512). none
                                         asks for nothing: SIMD is something a build asks for.
                                         Nothing checks that the processor has the
                                         instructions: a program runs on the processors it was
                                         built for, and on one without them it crashes. A
                                         level is refused for a platform with another kind of
                                         processor than its own. For the target c only.
                  --simd-vector <type>=<set>[,<type>=<set>...]
                                         puts one vector type on an instruction set, in place
                                         of the one the level gives it. The types are
                                         vector64, vector128 (Vector128<T>, and Vector4,
                                         Quaternion and Matrix4x4, which are computed with
                                         it), vector256, vector512 and vector (Vector<T>); the
                                         sets are software|sse2|sse4.2|avx2|avx512|neon|rvv|rvv256.
                                         The option can be given more than once; a type is
                                         named once. software makes a type plain C. sse2,
                                         sse4.2, avx2 and avx512 are for x64, neon is for
                                         ARM64, and rvv and rvv256 (the vector extension, and
                                         the same with registers of 256 bits or more, which
                                         needs --simd-extension zvl256b) are for 64-bit
                                         RISC-V. A set above the level raises the level the
                                         whole program is built for: --simd-vector
                                         vector256=avx2 without a level is a build for
                                         x86-64-v3 in which Vector256<T> is computed with
                                         AVX2, Vector512<T> with two halves of it and every
                                         other vector type with plain C. A set below
                                         the level takes instructions from that type alone. A
                                         set whose registers are wider than the type is an
                                         error (vector128=avx2); a type wider than the
                                         registers of its set is computed in halves, and in a
                                         group of registers on RISC-V. A Vector<T> is as wide
                                         as the registers of its set: 128 bits, 256 with avx2
                                         and rvv256, 512 with avx512 (a program that prints
                                         whole vectors of that type prints more then). A set
                                         is refused for a platform with another kind of
                                         processor than its own. For the target c only.
                  --simd-extension <name>[,<name>...]
                                         instructions a processor of the level may lack: the C
                                         compiler may use them in the whole program. An
                                         extension is on only when it is named, it needs its
                                         level in the level the program is built for (an
                                         error below it) and never raises it, and it is
                                         refused for a platform with another kind of processor
                                         than its own. The option can be given more than once;
                                         an extension is named once. For x64, at x86-64-v1:
                                         aes, pclmulqdq, serialize, sha; at v2: gfni; at v3:
                                         avxvnni, vpclmulqdq, avxvnniint8, avxvnniint16, vaes,
                                         avxifma, avxneconvert, sha512, sm3, sm4; at v4:
                                         avx512vbmi, avx512vbmi2, avx512vnni, avx512ifma,
                                         avx512bitalg, avx512vpopcntdq, avx512vp2intersect,
                                         avx512bf16. For ARM64, at armv8-a: aes, crc32, dp,
                                         sha, rdm, sha3, sm4, sve, sve2, svesha3, svesm4,
                                         i8mm, bf16, fcma, jscvt, frintts, lut, faminmax,
                                         sveaes, svepmull128, svebitperm, sme2, smef64f64,
                                         fp16, fp16fml. For 64-bit RISC-V, at rv64gcv: zba,
                                         zbb, zbc, zbs, zvl256b. Two change what the vector
                                         types do: zvl256b puts Vector256<T> and Vector<T> on
                                         registers of 256 bits, and an extension with SVE
                                         lets Clang divide integers in a register. A program
                                         with zvl256b or with SVE asks the processor for the
                                         width of its registers when it starts, and ends with
                                         a message where it is not the one the program was
                                         built for (SVE: 128 bits, which Linux sets). SVE is
                                         for Linux and Windows, sm4 of ARM64 is not for
                                         macOS, and sme2 and smef64f64 are not for Windows and
                                         not for a build with SVE. Visual C++ has no option
                                         for an extension and is given the one of the level,
                                         and it refuses a program with SVE, for which it has
                                         no vectors (Clang builds it). For the target c only.
            C# code can test an option with #if: CS2X_NULL_CHECKS, CS2X_BOUNDS_CHECKS,
            CS2X_CAST_CHECKS, CS2X_ARITHMETIC_CHECKS, CS2X_ARGUMENT_CHECKS and CS2X_STACK_NULLING
            are defined in every project exactly when the option is on,
            CS2X_COLLECTIONS_MEMORY when the collections have the memory layout, and
            CS2X_NO_TRY_CATCH in a build without try and catch. A shader can test its version:
            CS2X_HLSL_5_0 is defined when the shaders are built for hlsl-5.0, and
            CS2X_HLSL_4_0_OR_GREATER for hlsl-4.0 and every later version (so for each version).
            The same for GLSL: CS2X_GLSL_4_00 and CS2X_GLSL_4_00_OR_GREATER for glsl-4.00,
            CS2X_GLSL_ES_3_00 and CS2X_GLSL_ES_3_00_OR_GREATER for glsl-es-3.00, each counted
            within its own language, and CS2X_GLSL_ES in every build for GLSL ES. CS2X_HLSL and
            CS2X_GLSL say which of the two languages a shader is written as.

            Exceptions (throw, try, catch, finally, using).

                  --no-try-catch         build the program without try, catch and throw, for the
                                         target brightscript only. No catch clause is entered.
                                         The code of a finally block and the Dispose of a using
                                         statement still run on every way out of the body that
                                         is no error (its end, return, break, continue, goto).
                                         Something thrown is not recoverable: it is reported
                                         as an unhandled exception and ends the program with
                                         exit code 1, and no finally block runs for it. A
                                         platform whose BrightScript has no try and catch is
                                         always built this way (roku-7.1); the option does the
                                         same on a newer one. Not for the targets c, js, java,
                                         python, hlsl, glsl and metal.

            Threads (System.Threading: Thread, lock, Lock, Monitor, Interlocked, [ThreadStatic]).
            A program that starts threads gets threads of the system where the platform has them
            (every platform but asmjs), built for speed. A program that cannot start a thread
            pays nothing for them, with or without this option.

                  --thread-emulation[=stackful|nested]
                                         run every thread of the program on one thread of the
                                         system, taking turns. It is what a platform without threads
                                         gets; on other platforms it is for testing that path,
                                         and for a device (linux-embedded-6, linux-embedded-7).
                                         Refused for a standard Linux (linux-standard-6,
                                         linux-standard-7), which every Linux machine is,
                                         and for the macOS platforms: they always have real
                                         threads.
                                         Emulated threads behave like real ones before they are
                                         fast: every loop checks whether another thread is due.
                                         stackful: every thread has its own stack (Windows:
                                         fibers; Linux: the contexts of the C library).
                                         nested: plain C89 without stack switching; a
                                         started thread runs to its end on top of another one's
                                         stack, and a program that needs more than that can give
                                         stops with a message. Without a kind: stackful where
                                         the platform has it, nested otherwise.
            The target js has no threads: a program that can start one is refused, and so is
            this option.
            The target brightscript has no threads either and always emulates them, in the
            nested kind: a program that can start a thread is built with it, with or without
            the option, and --thread-emulation=stackful is refused. A thread runs on top of the
            stack of another one, so the threads of a program share the call depth of
            BrightScript.
            The target java has the threads of Java, and the target python has the threads of
            Python, which run one at a time. The option is refused for both: they do not
            emulate threads. The targets hlsl, glsl and metal have no threads, and the option
            is refused.

            Other:
              -q, --quiet                print only diagnostics and program output

            Exit codes: 0 success, 1 errors in the C# program or its project, 2 a command line
            that is refused, 3 the native build failed, no C compiler was found, for the
            target js no node.js to run the program with, for the target java no JDK or
            javac refused the program, for the target python, no Python of the platform to
            run the program with, for the target brightscript, no node.js or no brs-node to
            run the program in or, for the target hlsl, a stage that fxc or dxc did not compile
            or a compiler that was not found (the HLSL is written all the same, and a shader
            without all of its stages has no .shader file), and the same for the target glsl:
            a shader glslang refused, a stage glslc did not compile, or no glslc. With --run,
            the exit code of the program when that is not 0.
            """);
    }
}

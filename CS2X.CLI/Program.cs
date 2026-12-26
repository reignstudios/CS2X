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
using CS2X.Emitter.HLSL;
using CS2X.Emitter.Python;

namespace CS2X.CLI;

/// <summary>
/// The cs2x command line: transpiles a C# project to a target (C, JavaScript, Java, Python or BrightScript)
/// for a platform and optionally builds and runs it. The target is the output ("--target c",
/// "--target js", "--target java", "--target python"), the platform is what the program runs on
/// ("--platform win-11", "--platform chrome-41", "--platform java-25", "--platform python-2.7"),
/// and where a program is machine code "--arch" names its processor ("--arch arm64").
/// Exit codes: 0 success, 1 errors in the C# program, 2 bad command line, 3 native build failed
/// or nothing was found that runs the program.
/// With --run the exit code of the program is returned.
/// </summary>
public static class Program
{
    /// <summary>
    /// The targets of this cs2x, one per emitter: what "--target" chooses among. The first is
    /// the one a command line without "--target" gets: C.
    /// </summary>
    public static IReadOnlyList<Target> Targets { get; } = new[] { CCompiler.Target, JSCompiler.Target, JavaCompiler.Target, PythonCompiler.Target, BrightScriptCompiler.Target, HlslCompiler.Target };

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
        Target target = Targets[0];
        // The platform as it was named, or null for the one of this machine ("--platform auto", and no "--platform").
        string? platformName = null;
        // The processor "--arch" names, or null for the one of this machine.
        CpuArchitecture? architecture = null;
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
                        compiler = value.Trim();
                        onlyC.Add(argument);
                        notForPython.Add(argument);
                        notForBrightScript.Add(argument);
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
                        string? value = Next();
                        if (value == null) return ExitUsage;
                        Target? named = Target.Find(Targets, value);
                        if (named == null)
                        {
                            // The platform was given with this option once; say where it goes now.
                            Console.Error.WriteLine(PlatformCatalog.IsName(value)
                                ? $"cs2x: '{value}' is a platform, not a target. Give it with --platform: --platform {value}. --target names the output; the targets are: {TargetNames}."
                                : $"cs2x: unknown target '{value}'. The targets are: {TargetNames}. Run 'cs2x targets' for what each one is. A platform, such as win-11, is given with --platform.");
                            return ExitUsage;
                        }
                        target = named;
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
                            Console.Error.WriteLine(Target.Find(Targets, value) != null
                                ? $"cs2x: '{value}' is a target, not a platform. Give it with --target: --target {value}. --platform names what the program runs on; the platforms are: {PlatformNames}."
                                : $"cs2x: unknown platform '{value}'. The platforms are: {PlatformNames}. Run 'cs2x platforms' for what each one is.");
                            return ExitUsage;
                        }
                        platformName = value;
                        break;
                    }
                case "--arch":
                    {
                        string? value = Next();
                        if (value == null) return ExitUsage;
                        architecture = PlatformCatalog.FindArchitecture(value);
                        if (architecture == null)
                        {
                            Console.Error.WriteLine($"cs2x: unknown processor '{value}' (--arch). The processors are: {ProcessorNames(PlatformCatalog.Architectures)}.");
                            return ExitUsage;
                        }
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
                        if (value == "2") optimizationLevel = 2;
                        else if (value == "3") optimizationLevel = 3;
                        else
                        {
                            Console.Error.WriteLine($"cs2x: unknown optimization level '{value}'. It is --optimization-level 2 or --optimization-level 3.");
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

        // A program without try and catch: the BrightScript target can build one, and no other target yet.
        // The HLSL target says itself why it has no such option: a shader has no exceptions at all.
        if (noTryCatch && !ReferenceEquals(target, BrightScriptCompiler.Target) && !ReferenceEquals(target, HlslCompiler.Target))
        {
            Console.Error.WriteLine($"cs2x: option '--no-try-catch' is not for target '{target.Name}': a program without try and catch can only be built for the target brightscript.");
            return ExitUsage;
        }

        // The platform: the one that is named, for the processor that is named or for the one of this machine. Without a
        // name ("--platform auto" too) it is the platform of the target where the target has one, and this machine otherwise.
        // The target then says whether it has anything for the platform.
        if (platformName != null)
        {
            IReadOnlyList<CpuArchitecture> processors = PlatformCatalog.ArchitecturesOf(platformName);
            if (processors.Count == 0 && architecture != null)
            {
                Console.Error.WriteLine($"cs2x: option '--arch' is not for platform '{platformName}': its programs are for no processor, and are the same on every machine. Leave the option out.");
                return ExitUsage;
            }
            emitterOptions.Platform = PlatformCatalog.Find(platformName, architecture);
            if (emitterOptions.Platform == null)
            {
                Console.Error.WriteLine(architecture != null
                    ? $"cs2x: platform '{platformName}' is not for {PlatformCatalog.ArchitectureName(architecture.Value)} (--arch). It is for {ProcessorNames(processors)}."
                    : $"cs2x: platform '{platformName}' is not for {PlatformCatalog.ArchitectureName(PlatformCatalog.HostArchitecture)}, the processor of this machine. It is for {ProcessorNames(processors)}: name one with --arch.");
                return ExitUsage;
            }
        }
        else if (target.DefaultPlatform != null)
        {
            if (architecture != null)
            {
                Console.Error.WriteLine($"cs2x: option '--arch' is not for the target '{target.Name}': its programs are for no processor. Leave the option out.");
                return ExitUsage;
            }
            emitterOptions.Platform = target.DefaultPlatform;
        }
        else
        {
            emitterOptions.Platform = PlatformCatalog.Auto(architecture, out NativePlatform machine);
            if (emitterOptions.Platform == null)
            {
                Console.Error.WriteLine(
                    $"cs2x: the platform cannot be told from this machine (--platform {PlatformCatalog.AutoName}): no platform is {PlatformCatalog.MachineWords(machine)}. " +
                    $"Name the platform with --platform{(architecture == null ? " and its processor with --arch" : "")}. The platforms are: {PlatformNames}. Run 'cs2x platforms' for what each one is.");
                return ExitUsage;
            }
        }

        if (ReferenceEquals(target, JSCompiler.Target))
        {
            return BuildJavaScript(project, projectName, output, emitterOptions, onlyC, run, debug: !optimize, quiet, programArguments);
        }

        if (ReferenceEquals(target, JavaCompiler.Target))
        {
            return BuildJava(project, projectName, output, emitterOptions, notForJava, compiler, run, debug: !optimize, quiet, programArguments);
        }

        if (ReferenceEquals(target, PythonCompiler.Target))
        {
            return BuildPython(project, projectName, output, emitterOptions, notForPython, run, debug: !optimize, quiet, programArguments);
        }

        if (ReferenceEquals(target, BrightScriptCompiler.Target))
        {
            return BuildBrightScript(project, projectName, output, emitterOptions, notForBrightScript, noTryCatch, run, debug: !optimize, quiet, programArguments);
        }

        if (ReferenceEquals(target, HlslCompiler.Target))
        {
            return BuildHlsl(project, projectName, output, emitterOptions.Platform, options, compiler, debug: !optimize, quiet);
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

        // A level is for an optimized build.
        if (optimizationLevel == 3 && !optimize)
        {
            Console.Error.WriteLine("cs2x: option '--optimization-level 3' is not for a build with --debug, which is built without optimization. Leave one of them out.");
            return ExitUsage;
        }

        if (target.CannotBuildFor(emitterOptions.Platform) is string unsupported)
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
        if (CEmitter.SimdProblem(emitterOptions, emitterOptions.Platform) is string simdProblem)
        {
            Console.Error.WriteLine("cs2x: " + char.ToLowerInvariant(simdProblem[0]) + simdProblem.Substring(1));
            return ExitUsage;
        }

        if (run) compiler ??= "auto";

        // A program as LLVM IR is built with Clang: the option names the compiler where the command line names none.
        if (llvmJit && compiler is null or "auto") compiler = "clang";

        ProgramSource? source = ResolveProgram(project, projectName, CCompiler.Target, null);
        if (source == null) return ExitCompileError;
        string projectFile = source.ProjectFile;

        output ??= Path.Combine(Path.GetDirectoryName(projectFile)!, "obj", "cs2x");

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
        if (compiler == null) return ExitSuccess;

        // The compiler of a hosted platform is given what its platform is built with.
        if (optimizationLevel == 3 && compiled.Emit.PlatformSettings.Platform is HostedPlatform)
        {
            Console.Error.WriteLine(
                $"cs2x: option '--optimization-level 3' is not for platform '{compiled.Emit.PlatformSettings.Platform.FullName}': the compiler of a hosted platform is given -O2. " +
                "The option is for GCC and Clang on Windows, Linux and macOS platforms.");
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
            toolchain = CToolchainLocator.Find(compiler, platform);
        }
        if (toolchain == null)
        {
            Console.Error.WriteLine(compiler == "auto"
                ? (platform is HostedPlatform ? $"cs2x: the C compiler for platform '{platform.FullName}' was not found." : "cs2x: no C compiler was found.")
                : $"cs2x: C compiler '{compiler}' was not found.");
            foreach (string note in SearchNotes()) Console.Error.WriteLine("  " + note);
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
            Console.WriteLine($"cs2x: built {built.ExecutablePath} with {toolchain.Name}");
            if (built.HostPage != null) Console.WriteLine($"cs2x: {built.HostPage} loads the program in its host");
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
            "-c" or "--compiler" => "JavaScript is not compiled. --run runs the program with node.js",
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

    /// <summary>"cs2x --target js": writes the program as one JavaScript file, and runs it with node.js for --run.</summary>
    private static int BuildJavaScript(string project, string? projectName, string? output, CEmitterOptions given, List<string> onlyC, bool run, bool debug, bool quiet, List<string> programArguments)
    {
        if (onlyC.Count > 0)
        {
            Console.Error.WriteLine(NotForJavaScript(onlyC[0]));
            return ExitUsage;
        }

        // Without --platform the program is for any engine that has what it needs (es-2015), not for this machine.
        Target target = JSCompiler.Target;
        Platform platform = given.Platform ?? target.DefaultPlatform!;
        if (target.CannotBuildFor(platform) is string unsupported)
        {
            Console.Error.WriteLine("cs2x: " + unsupported);
            return ExitUsage;
        }

        var options = new JSEmitterOptions
        {
            Platform = platform,
            Debug = debug,
            NullChecks = given.NullChecks,
            BoundsChecks = given.BoundsChecks,
            CastChecks = given.CastChecks,
            ArithmeticChecks = given.ArithmeticChecks,
            ArgumentChecks = given.ArgumentChecks,
            StackNulling = given.StackNulling
        };

        ProgramSource? source = ResolveProgram(project, projectName, JSCompiler.Target, JSCompiler.BuildProperties);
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
                "a Java program is not built for a processor: the Java virtual machine that runs it decides which instructions compute it",

            _ => "a Java program does not emulate threads"
        };
        return $"cs2x: option '{option}' is not for target 'java': {reason}.";
    }

    /// <summary>
    /// "cs2x --target java": writes the program as Java source, one file for each type. With
    /// --compiler javac (or auto) the JDK compiles it into one .jar, and --run runs that.
    /// </summary>
    private static int BuildJava(string project, string? projectName, string? output, CEmitterOptions given, List<string> refused, string? compiler, bool run, bool debug, bool quiet, List<string> programArguments)
    {
        if (refused.Count > 0)
        {
            Console.Error.WriteLine(NotForJava(refused[0]));
            return ExitUsage;
        }
        if (compiler is not (null or JavaToolchain.CompilerName or "auto"))
        {
            Console.Error.WriteLine($"cs2x: compiler '{compiler}' is not for target 'java': a Java program is compiled by the Java compiler of a JDK. It is --compiler javac, or auto.");
            return ExitUsage;
        }

        // Without --platform the program is for Java SE (java-25), not for this machine.
        Target target = JavaCompiler.Target;
        Platform platform = given.Platform ?? target.DefaultPlatform!;
        if (target.CannotBuildFor(platform) is string unsupported)
        {
            Console.Error.WriteLine("cs2x: " + unsupported);
            return ExitUsage;
        }

        var options = new JavaEmitterOptions
        {
            Platform = platform,
            Debug = debug,
            NullChecks = given.NullChecks,
            BoundsChecks = given.BoundsChecks,
            CastChecks = given.CastChecks,
            ArithmeticChecks = given.ArithmeticChecks,
            ArgumentChecks = given.ArgumentChecks,
            StackNulling = given.StackNulling
        };

        ProgramSource? source = ResolveProgram(project, projectName, JavaCompiler.Target, JavaCompiler.BuildProperties);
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
        }
        if (!run && compiler == null) return ExitSuccess;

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
            "-c" or "--compiler" => "Python is not compiled. --run runs the program with Python",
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

    /// <summary>"cs2x --target python": writes the program as one Python file, and runs it with Python for --run.</summary>
    private static int BuildPython(string project, string? projectName, string? output, CEmitterOptions given, List<string> refused, bool run, bool debug, bool quiet, List<string> programArguments)
    {
        if (refused.Count > 0)
        {
            Console.Error.WriteLine(NotForPython(refused[0]));
            return ExitUsage;
        }

        // Without --platform the program is for Python 3 (python-3.4), not for this machine.
        Target target = PythonCompiler.Target;
        Platform platform = given.Platform ?? target.DefaultPlatform!;
        if (target.CannotBuildFor(platform) is string unsupported)
        {
            Console.Error.WriteLine("cs2x: " + unsupported);
            return ExitUsage;
        }

        var options = new PythonEmitterOptions
        {
            Platform = platform,
            Debug = debug,
            NullChecks = given.NullChecks,
            BoundsChecks = given.BoundsChecks,
            CastChecks = given.CastChecks,
            ArithmeticChecks = given.ArithmeticChecks,
            ArgumentChecks = given.ArgumentChecks,
            StackNulling = given.StackNulling
        };

        ProgramSource? source = ResolveProgram(project, projectName, PythonCompiler.Target, PythonCompiler.BuildProperties);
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

        if (!quiet) Console.WriteLine("cs2x: wrote " + compiled.Emit.ScriptFile);
        if (!run) return ExitSuccess;

        PythonInterpreter? python = PythonRunner.Find(compiled.Emit.Platform);
        if (python == null)
        {
            Console.Error.WriteLine("cs2x: the program was written and cannot be run here. " + PythonRunner.MissingMessage(compiled.Emit.Platform));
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
            "-c" or "--compiler" => "BrightScript is not compiled. --run runs the program in brs-node",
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

    /// <summary>"cs2x --target brightscript": writes the program as a Roku channel, and runs it in brs-node for --run.</summary>
    private static int BuildBrightScript(string project, string? projectName, string? output, CEmitterOptions given, List<string> refused, bool noTryCatch, bool run, bool debug, bool quiet, List<string> programArguments)
    {
        if (refused.Count > 0)
        {
            Console.Error.WriteLine(NotForBrightScript(refused[0]));
            return ExitUsage;
        }

        // Without --platform the program is for a Roku device (roku-11.5), not for this machine.
        Target target = BrightScriptCompiler.Target;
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
            NoTryCatch = noTryCatch
        };

        ProgramSource? source = ResolveProgram(project, projectName, BrightScriptCompiler.Target, BrightScriptCompiler.BuildProperties);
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
            Console.WriteLine("cs2x: wrote " + compiled.Emit.PackageFile);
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
            "-o" or "--output" or "--project" or "--target" or "--platform" or "--arch" or "-c" or "--compiler" or "--debug" or "-q" or "--quiet" or "--single-file" => null,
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

    /// <summary>"cs2x --target hlsl": writes the shaders of the project as HLSL, compiles their stages, and writes each shader as one file with its metadata and its compiled programs.</summary>
    private static int BuildHlsl(string project, string? projectName, string? output, Platform? given, List<string> written, string? compiler, bool debug, bool quiet)
    {
        foreach (string option in written)
        {
            if (NotForHlsl(option) is string refusal)
            {
                Console.Error.WriteLine(refusal);
                return ExitUsage;
            }
        }

        // Without --platform the shaders are written for HLSL 5.0, not for this machine.
        Target target = HlslCompiler.Target;
        Platform platform = given ?? target.DefaultPlatform!;
        if (target.CannotBuildFor(platform) is string unsupported)
        {
            Console.Error.WriteLine("cs2x: " + unsupported);
            return ExitUsage;
        }

        var options = new HlslEmitterOptions { Platform = platform, Debug = debug };
        if (compiler != null)
        {
            switch (compiler.ToLowerInvariant())
            {
                case "fxc":
                    options.Compiler = HlslCompilerChoice.Fxc;
                    break;
                case "dxc":
                    options.Compiler = HlslCompilerChoice.Dxc;
                    break;
                case "auto":
                    break;
                default:
                    Console.Error.WriteLine($"cs2x: '{compiler}' is not a compiler of the target hlsl. It is --compiler fxc or --compiler dxc; without the option it is the compiler of the version: fxc up to HLSL 5.1, dxc for HLSL 6.0.");
                    return ExitUsage;
            }
        }
        if (HlslToolchain.CannotCompile(new HlslVersion((HlslPlatform)platform), options.Compiler) is string cannot)
        {
            Console.Error.WriteLine("cs2x: " + cannot);
            return ExitUsage;
        }

        ProgramSource? source = ResolveProgram(project, projectName, HlslCompiler.Target, HlslCompiler.BuildProperties);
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

        // "msvc" is every Visual C++ on the machine; the platform picks one of them.
        IReadOnlyList<MsvcSetup> setups = CToolchainLocator.MsvcSetups;
        if (setups.Count > 0)
        {
            Console.WriteLine();
            Console.WriteLine("Visual C++ on this machine (msvc uses the newest one whose libraries are made for the platform's Windows, and the newest one when none are):");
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

        // The Pythons, which run a program of the target python: one for each of its platforms.
        foreach (PythonPlatform each in PlatformCatalog.All.OfType<PythonPlatform>())
        {
            PythonInterpreter? python = PythonRunner.Find(each);
            Console.WriteLine(python != null
                ? $"python ({each.Name}): {python.Path} (Python {python.Version}); runs the target {PythonCompiler.Target.Name}"
                : $"python ({each.Name}): not found. " + PythonRunner.MissingMessage(each));
        }

        // brs-node, which runs a program of the target brightscript on this machine.
        Console.WriteLine(BrightScriptRunner.MissingMessage() is string noSimulator
            ? "brs-node: not found. " + noSimulator
            : $"brs-node: {BrightScriptRunner.FindSimulator()} (on {BrightScriptRunner.FindNode()}); runs the target {BrightScriptCompiler.Target.Name}");

        // The compilers of HLSL, which compile the shaders of the target hlsl.
        Console.WriteLine(HlslToolchain.FindFxc() is string fxc
            ? $"fxc: {fxc} ({HlslToolchain.VersionOf(fxc) ?? "of an unknown version"}); compiles the target {HlslCompiler.Target.Name} for hlsl-2.0 to hlsl-5.1, and the vertex shaders of hlsl-1.1 to hlsl-1.4"
            : "fxc: not found. " + HlslToolchain.MissingMessage("ps_5_0"));
        Console.WriteLine(HlslToolchain.FindDxc() is string dxc
            ? $"dxc: {dxc} ({HlslToolchain.VersionOf(dxc) ?? "of an unknown version"}); compiles the target {HlslCompiler.Target.Name} for hlsl-6.0"
            : "dxc: not found. " + HlslToolchain.MissingMessage("ps_6_0"));
        Console.WriteLine(HlslToolchain.FindLegacyFxc() is string legacy
            ? $"fxc /LD: {legacy} ({HlslToolchain.VersionOf(legacy) ?? "of an unknown version"}, DirectX SDK of June 2010); compiles the pixel shaders of hlsl-1.1 to hlsl-1.4"
            : "fxc /LD: not found. " + HlslToolchain.MissingMessage("ps_1_1"));
        return toolchains.Count > 0 ? ExitSuccess : ExitBuildError;
    }

    private static string TargetNames => string.Join(", ", Targets.Select(each => each.Name));

    private static int ListTargets()
    {
        foreach (Target target in Targets)
        {
            Console.WriteLine(target.Name.PadRight(14) + target.Description + "; for " + target.SupportedPlatforms);
        }
        Console.WriteLine();
        Console.WriteLine($"Without --target: {Targets[0].Name}.");
        Console.WriteLine("A target is the output. What the program runs on is the platform: run 'cs2x platforms'.");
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
            else if (platform is JavaPlatform)
            {
                line += "; for the target " + JavaCompiler.Target.Name;
            }
            else if (platform is PythonPlatform)
            {
                line += "; for the target " + PythonCompiler.Target.Name;
            }
            else if (platform is RokuPlatform)
            {
                line += "; for the target " + BrightScriptCompiler.Target.Name;
            }
            else if (platform is HlslPlatform)
            {
                line += "; for the target " + HlslCompiler.Target.Name;
            }
            Console.WriteLine(line);
        }
        Console.WriteLine();
        Console.WriteLine("A platform is named with --platform, and its processor, where it has one, with --arch: --platform win-11 --arch arm64.");
        Console.WriteLine(PlatformCatalog.All.Contains(host)
            ? $"Without --platform, and with --platform {PlatformCatalog.AutoName}: {host.Name} (this machine). Without --arch: {PlatformCatalog.ArchitectureName(host.Architecture)} (this machine)."
            : $"Without --platform, and with --platform {PlatformCatalog.AutoName}: no platform is {PlatformCatalog.MachineWords(host)}, so the platform has to be named.");
        foreach (Target target in Targets)
        {
            // A target whose programs do not run on a machine has a platform of its own for a command line that names none.
            if (target.DefaultPlatform != null) Console.WriteLine($"Without --platform, for the target {target.Name}: {target.DefaultPlatform.Name}.");
        }
        return ExitSuccess;
    }

    /// <summary>
    /// The project of the program the command line names, and the solution it was found in
    /// (ProjectLoader.ResolveProgram). Null after an error, which is written here.
    /// </summary>
    private static ProgramSource? ResolveProgram(string project, string? projectName, Target target, IReadOnlyDictionary<string, string>? properties)
    {
        try
        {
            return ProjectLoader.ResolveProgram(project, projectName, properties, target.CoreLibrary, target.StartsAtMain, target.Name);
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
            cs2x - C# subset transpiler: a target (the output: C, JavaScript, Java, Python,
            BrightScript or HLSL) for a platform

            Usage:
              cs2x <project.csproj | solution.sln | solution.slnx | directory> [options] [-- program arguments]
              cs2x toolchains            list the C compilers, the BoehmGC source, the JDK, the Pythons,
                                         brs-node and the HLSL compilers that were found
              cs2x targets               list the targets (the outputs)
              cs2x platforms             list the platforms
              cs2x --version             print the version
              cs2x --help                print this help (also -h, help and /?)

            Options:
                  --target <name>        the output the program is transpiled to: c (C source,
                                         and with --compiler a native program), js (JavaScript
                                         source: one file that a browser or node.js runs, and a
                                         page, <project>.html, that loads it in a browser),
                                         java (Java source: one .java file for each C# type, and
                                         with --compiler one .jar that a Java virtual machine
                                         runs), python (Python source: one file,
                                         <project>.py, that Python 3 or Python 2.7 runs) or
                                         brightscript (BrightScript source: a Roku channel, which
                                         is a manifest, one file, source/<project>.brs, and the
                                         two as <project>.zip, which a Roku device runs) or
                                         hlsl (HLSL source: the shaders of a project, which has
                                         no Main. Each class that derives from CS2X.Shader and
                                         is marked [ShaderEmit] is one file, <Class>.hlsl, with
                                         its vertex and its pixel function; fxc or dxc compiles
                                         each stage, and the shader is one binary file,
                                         <Class>.shader: a header, the metadata, which says
                                         what the shader reads and writes, and the compiled
                                         program of each stage).
                                         Default: c.
                  --platform <name>      the platform the program is for: a system or a host,
                                         without its processor (--arch).
                                         Windows: win-xp, win-vista, win-7, win-8, win-10,
                                         win-11. Linux, with the major version of the kernel:
                                         linux-standard-6, linux-standard-7 (Linux as a PC has
                                         it; what a Linux machine is), linux-embedded-6,
                                         linux-embedded-7 (Linux on a device; the same, and
                                         --thread-emulation is allowed). macOS: macos-11 to
                                         macos-15, macos-26, macos-27. A version is the oldest
                                         system the program starts on.
                                         Or a hosted platform, whose programs run inside
                                         a host: wasm-2.0 (WebAssembly), asmjs (asm.js),
                                         nacl-37 (Native Client) and pnacl-37 (Portable Native
                                         Client), of which only Native Client is for a
                                         processor. Or auto, which is the default: the system
                                         of this machine, and an error on a machine that is
                                         none of the platforms.
                                         The platform decides what the target may use: for C, the
                                         C standard (C89 always compiles; newer C only where the
                                         platform has it), the CPU features and the oldest system
                                         the executable starts on. A C compiler that cannot build
                                         for the platform is refused. Of several Visual C++
                                         versions on a machine, msvc is the newest that can.
                                         A program runs only on the kind of processor it was
                                         built for: started on a machine with another (an x86
                                         program on x64, an x64 program on ARM64), it says so
                                         and ends.
                                         The target js has platforms of its own, and no other:
                                         es-2015 (any browser or node.js that has JavaScript
                                         ES2015; the default for js), or one engine from a version
                                         on: chrome-41, firefox-40, safari-9, node-4. A program
                                         for one engine runs in newer versions of it and refuses
                                         to run in another engine; a program started where it
                                         cannot run says so and ends with exit code 70.
                                         The target java has one platform: java-25 (a Java
                                         virtual machine of Java SE 25 or later, on a PC; the
                                         default for java).
                                         The target python has two: python-3.4 (Python 3, from
                                         version 3.4 on; the default for python) and python-2.7
                                         (Python 2.7). Python 2 and Python 3 are two languages:
                                         a program for one says so when the other starts it,
                                         and ends with exit code 70.
                                         The target brightscript has three, each a Roku device
                                         with a Roku OS or a later one: roku-11.5 (Roku OS 11.5;
                                         the default for brightscript), roku-9.4 (Roku OS 9.4,
                                         whose BrightScript has no continue: a loop is written
                                         without it) and roku-7.1 (Roku OS 7.1, whose
                                         BrightScript has no try, catch and throw either: the
                                         program is built as with --no-try-catch). Roku OS 7.1
                                         is the oldest the target supports.
                                         The target hlsl has the versions of HLSL, which are the
                                         shader models: hlsl-1.1, hlsl-1.2, hlsl-1.3, hlsl-1.4,
                                         hlsl-2.0, hlsl-3.0, hlsl-4.0, hlsl-4.1, hlsl-5.0 (the
                                         default for hlsl), hlsl-5.1 and hlsl-6.0. The version
                                         decides what a shader may use and how it is written:
                                         constant buffers, a switch, bitwise operators, uint and
                                         Texture2DArray from hlsl-4.0 on, double from hlsl-5.0
                                         on, long and ulong from hlsl-6.0 on, and a handful of
                                         functions in a pixel function before hlsl-2.0. What a
                                         version lacks is an error that names the version.
                  --arch <processor>     the processor the program is for, where its platform
                                         has one: x64, x86, arm64 or riscv64 (also amd64,
                                         x86-64, x86_64; i386, i686, win32; aarch64; rv64).
                                         Default: the processor of this machine. A platform has
                                         the processors its system has (win-11: x64 and arm64;
                                         win-10: also x86; an older Windows: x64 and x86; Linux:
                                         x64, arm64, riscv64; macOS: x64 and arm64, macos-27
                                         arm64 only; nacl-37: x64 and x86), and any other is an
                                         error. Not for a
                                         platform whose programs are for no processor (wasm-2.0,
                                         asmjs, pnacl-37, and the platforms of the other
                                         targets).
                  --project <name>       for a solution with several programs: the project
                                         to build, by the name of its project file (with or
                                         without .csproj) or by its path. A solution with one
                                         program needs no name: a program is an executable
                                         project that references the core library of the
                                         target (for the target hlsl: any such project)
              -o, --output <dir>         where to write the C, JavaScript, Java, Python,
                                         BrightScript or HLSL code, and the executable, the .jar
                                         or the compiled shaders when they are built
                                         (default: <project>/obj/cs2x)
                  --single-file          write the whole program as one .c file (the default).
                                         Not for the target java: a Java program is one .java
                                         file for each type. The targets js, python and
                                         brightscript always write one file, with or without it,
                                         and the target hlsl one file for each shader.
                  --multi-file           write one header and one .c file per C# type, plus the
                                         native runtime as separate files. Not for the targets
                                         js, python and brightscript: a JavaScript program, a
                                         Python program and a BrightScript program are always
                                         one file. The target java always
                                         writes one .java file for each type, with or without
                                         it. Not for the target hlsl: a shader is always one
                                         file.
              -c, --compiler <name>      also build an executable: gcc, clang, msvc or auto. A
                                         run builds with one compiler: a list of names, or the
                                         option given twice, is refused. For a Windows platform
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
                                         Not for the target js: JavaScript is not compiled.
                                         For the target java: javac (or auto), the Java compiler
                                         of a JDK 25 or later (CS2X_JDK, else JAVA_HOME, else
                                         javac on PATH), which builds <project>.jar.
                                         Not for the targets python and brightscript: Python
                                         and BrightScript are not compiled.
                                         For the target hlsl the stages are always compiled, with
                                         or without the option, by the compiler of the version:
                                         fxc up to hlsl-5.1, dxc for hlsl-6.0 (CS2X_FXC or
                                         CS2X_DXC, the executable or its folder; else PATH; else
                                         the newest Windows SDK), and for the pixel shaders of
                                         hlsl-1.1 to hlsl-1.4 the fxc of the DirectX SDK of June
                                         2010 (CS2X_DXSDK, else DXSDK_DIR, else its folder under
                                         Program Files). The option names one: fxc, dxc or auto.
                  --run                  run the executable after building it (implies --compiler
                                         auto). An asmjs program is built and not run: it is for
                                         the asm.js compiler of a browser (Firefox), which loads
                                         the page written next to it.
                                         For the target js: run the program with node.js
                                         (CS2X_NODE, else node on PATH). For the target java: run
                                         the .jar with the Java virtual machine of the same JDK.
                                         For the target python: run the program with the Python
                                         of its platform, Python 3 or Python 2.7 (CS2X_PYTHON3 or
                                         CS2X_PYTHON2, the executable or its folder; else the
                                         Pythons registered on Windows; else python3 or python2,
                                         then python, on PATH).
                                         For the target brightscript: run the program in
                                         brs-node, which simulates Roku OS on node.js (CS2X_BRS,
                                         its script brs.cli.js or the folder npm installed it
                                         into, else brs-cli on PATH; node.js as for js). Roku
                                         has no emulator that runs on a PC. A Roku device runs
                                         the .zip file, which is sideloaded onto it.
                                         Not for the target hlsl: a shader does not run by
                                         itself.
                  --optimization-level <2|3>
                                         the level GCC and Clang optimize a program at: 2 (-O2,
                                         the default) or 3 (-O3). For Windows, Linux and macOS
                                         platforms. Refused with Visual C++, which has no level
                                         above /O2, for a hosted platform, with --debug, and
                                         for the targets js, java, python, brightscript and
                                         hlsl.
                  --llvm-jit             build the program as LLVM IR (bitcode) with a launcher
                                         that compiles it with the LLVM JIT where it is started,
                                         for the processor of that machine, and caches the
                                         result there. Next to the launcher: the bitcode and the
                                         LLVM library of the Clang that wrote it (LLVM-C.dll).
                                         For Clang and Windows x64 platforms, with PortableGC
                                         or the Micro runtime; without --compiler it uses clang.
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
                                         answer. For the target hlsl: the stages are compiled
                                         without optimization and with debug information; the
                                         HLSL is the same.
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
                                         Not for the target hlsl: a shader allocates nothing.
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
            None of these options is for the target hlsl: a shader has no exceptions and no
            references, so there is nothing a check could report.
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
                                         one of the target. Not for the target hlsl, which has
                                         no collections.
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
                                         language and have no SIMD, and the target hlsl does
                                         not have the types.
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
                                         python and hlsl.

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
            emulate threads. The target hlsl has no threads, and the option is refused.

            Other:
              -q, --quiet                print only diagnostics and program output

            Exit codes: 0 success, 1 errors in the C# program or its project, 2 a command line
            that is refused, 3 the native build failed, no C compiler was found, for the
            target js no node.js to run the program with, for the target java no JDK or
            javac refused the program, for the target python, no Python of the platform to
            run the program with, for the target brightscript, no node.js or no brs-node to
            run the program in or, for the target hlsl, a stage that fxc or dxc did not compile
            or a compiler that was not found (the HLSL is written all the same, and a shader
            without all of its stages has no .shader file). With --run, the exit code of the
            program when that is not 0.
            """);
    }
}

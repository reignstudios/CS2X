using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Core.Targets;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;

namespace CS2X.CLI;

/// <summary>
/// The cs2x command line: transpiles a C# project to C for a target and optionally builds and runs it.
/// Exit codes: 0 success, 1 errors in the C# program, 2 bad command line, 3 native build failed.
/// With --run the exit code of the program is returned.
/// </summary>
public static class Program
{
    /// <summary>
    /// The emitters of this cs2x. The target chooses among them: the first that supports it is
    /// used. Phase 1 has the C emitter only.
    /// </summary>
    public static IReadOnlyList<EmitterInfo> Emitters { get; } = new[] { CTargetSettings.Emitter };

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

        string? project = null;
        string? output = null;
        string? boehm = null;
        var compilers = new List<string>();
        bool run = false;
        bool optimize = true;
        bool quiet = false;
        var emitterOptions = new CEmitterOptions();
        var programArguments = new List<string>();

        for (int i = 0; i < args.Length; i++)
        {
            string argument = args[i];
            string? Next()
            {
                if (i + 1 < args.Length) return args[++i];
                Console.Error.WriteLine($"cs2x: option '{argument}' needs a value.");
                return null;
            }

            switch (argument)
            {
                case "-o":
                case "--output":
                    if ((output = Next()) == null) return ExitUsage;
                    break;
                case "-c":
                case "--compiler":
                    {
                        string? value = Next();
                        if (value == null) return ExitUsage;
                        compilers.AddRange(value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
                        break;
                    }
                case "--gc":
                    {
                        string? value = Next();
                        if (value == null) return ExitUsage;
                        emitterOptions.GarbageCollector = value;
                        break;
                    }
                case "--bdwgc":
                    if ((boehm = Next()) == null) return ExitUsage;
                    break;
                case "--target":
                    {
                        string? value = Next();
                        if (value == null) return ExitUsage;
                        emitterOptions.Target = TargetCatalog.Find(value);
                        if (emitterOptions.Target == null)
                        {
                            Console.Error.WriteLine($"cs2x: unknown target '{value}'. The targets are: {string.Join(", ", TargetCatalog.Names)}. Run 'cs2x targets' for what each one is.");
                            return ExitUsage;
                        }
                        break;
                    }
                case "--multi-file":
                    emitterOptions.OutputMode = COutputMode.MultipleFiles;
                    break;
                case "--single-file":
                    emitterOptions.OutputMode = COutputMode.SingleFile;
                    break;
                case "--run":
                    run = true;
                    break;
                case "--debug":
                    optimize = false;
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
                case "--static-constructor-checks":
                    emitterOptions.StaticConstructorChecks = true;
                    break;
                case "--thread-emulation":
                    emitterOptions.ThreadEmulation = CThreadEmulation.Best;
                    break;
                case "--thread-emulation=stackful":
                    emitterOptions.ThreadEmulation = CThreadEmulation.Stackful;
                    break;
                case "--thread-emulation=nested":
                    emitterOptions.ThreadEmulation = CThreadEmulation.Nested;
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

        if (!string.Equals(emitterOptions.GarbageCollector, "boehm", StringComparison.OrdinalIgnoreCase))
        {
            Console.Error.WriteLine($"cs2x: garbage collector '{emitterOptions.GarbageCollector}' is not supported. Only 'boehm' is available.");
            return ExitUsage;
        }

        emitterOptions.Target ??= TargetCatalog.Host();
        if (EmitterInfo.Select(Emitters, emitterOptions.Target, out string? noEmitter) == null)
        {
            Console.Error.WriteLine("cs2x: " + noEmitter);
            return ExitUsage;
        }

        if (run && compilers.Count == 0) compilers.Add("auto");

        string projectFile;
        try
        {
            projectFile = ProjectLoader.ResolveProjectFile(project);
        }
        catch (ProjectLoadException exception)
        {
            Console.Error.WriteLine(CompilerDiagnostic.Error(FrontEnd.ProjectErrorId, exception.Message));
            return ExitCompileError;
        }

        output ??= Path.Combine(Path.GetDirectoryName(projectFile)!, "obj", "cs2x");

        CCompileResult compiled = CCompiler.Compile(projectFile, output, emitterOptions);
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
        if (compilers.Count == 0) return ExitSuccess;

        // Each compiler is looked up for the target: of several Visual C++ versions on a machine,
        // the one that produces programs for the target's system and architecture is used.
        NativePlatformTarget platform = compiled.Emit.Target.Platform;
        var toolchains = new List<CToolchain>();
        foreach (string name in compilers)
        {
            if (name is "all")
            {
                foreach (CToolchain each in CToolchainLocator.FindAll()) toolchains.Add(CToolchainLocator.Find(each.Name, platform) ?? each);
                continue;
            }

            CToolchain? toolchain;
            if (name == "auto")
            {
                // The first compiler that can build for the target; when none can, the first one says why.
                var candidates = CToolchainLocator.FindAll().Select(each => CToolchainLocator.Find(each.Name, platform) ?? each).ToList();
                toolchain = candidates.FirstOrDefault(each => each.CannotBuildFor(platform) == null) ?? candidates.FirstOrDefault();
            }
            else
            {
                toolchain = CToolchainLocator.Find(name, platform);
            }
            if (toolchain == null)
            {
                Console.Error.WriteLine(name == "auto" ? "cs2x: no C compiler was found." : $"cs2x: C compiler '{name}' was not found.");
                foreach (string note in CToolchainLocator.SearchNotes) Console.Error.WriteLine("  " + note);
                return ExitBuildError;
            }
            toolchains.Add(toolchain);
        }
        toolchains = toolchains.Distinct().ToList();
        if (toolchains.Count == 0)
        {
            Console.Error.WriteLine("cs2x: no C compiler was found.");
            foreach (string note in CToolchainLocator.SearchNotes) Console.Error.WriteLine("  " + note);
            return ExitBuildError;
        }

        int exitCode = ExitSuccess;
        foreach (CToolchain toolchain in toolchains)
        {
            CBuildResult built = CBuilder.Build(compiled.Emit, toolchain, new CBuildOptions { Optimize = optimize, BoehmDirectory = boehm });
            if (!built.Success || built.ExecutablePath == null)
            {
                Console.Error.WriteLine($"cs2x: building with {toolchain.Name} failed.");
                Console.Error.Write(built.Log);
                return ExitBuildError;
            }
            if (!quiet) Console.WriteLine($"cs2x: built {built.ExecutablePath} with {toolchain.Name}");

            if (!run) continue;
            ProcessResult result = ProcessRunner.Run(built.ExecutablePath, programArguments, timeout: TimeSpan.FromMinutes(10));
            Console.Out.Write(result.StandardOutput);
            Console.Error.Write(result.StandardError);
            if (result.TimedOut)
            {
                Console.Error.WriteLine("cs2x: the program did not finish within the time limit.");
                return ExitBuildError;
            }
            if (result.ExitCode != 0) exitCode = result.ExitCode;
        }
        return exitCode;
    }

    private static int ListToolchains()
    {
        IReadOnlyList<CToolchain> toolchains = CToolchainLocator.FindAll();
        foreach (CToolchain toolchain in toolchains)
        {
            Console.WriteLine(toolchain);

            // What it can build for decides which targets it is refused for (CToolchain.CannotBuildFor).
            string oldest = toolchain.MinimumOperatingSystemVersion != null ? $" {toolchain.MinimumOperatingSystemVersion} and later" : "";
            Console.WriteLine($"  builds for {toolchain.OperatingSystem}{oldest}, {TargetCatalog.ArchitectureName(toolchain.Architecture)}");
        }

        // "msvc" is every Visual C++ on the machine; the target picks one of them.
        IReadOnlyList<MsvcSetup> setups = CToolchainLocator.MsvcSetups;
        if (setups.Count > 0)
        {
            Console.WriteLine();
            Console.WriteLine("Visual C++ on this machine (msvc uses the newest one that builds for the target):");
            foreach (IGrouping<string, MsvcSetup> group in setups.GroupBy(setup => setup.Name))
            {
                // The oldest Windows can differ by architecture: Windows XP is 5.1 on x86 and 5.2 on x64.
                string builds = string.Join("; ", group.GroupBy(setup => setup.MinimumWindows).Select(oldest =>
                    string.Join(", ", oldest.Select(setup => TargetCatalog.ArchitectureName(setup.Architecture))) + $" for Windows {oldest.Key} and later"));
                Console.WriteLine($"  {group.Key}: {builds}");
            }
        }

        Console.WriteLine();
        Console.WriteLine("Targets and the compilers that can build for them:");
        foreach (NativePlatformTarget platform in TargetCatalog.All.OfType<NativePlatformTarget>())
        {
            var able = new List<string>();
            foreach (CToolchain toolchain in toolchains)
            {
                if (toolchain.Kind == CCompilerKind.Msvc && setups.Count > 0)
                {
                    MsvcSetup? setup = CToolchainLocator.MsvcSetupFor(platform);
                    if (setup != null) able.Add($"msvc ({setup.ToolsVersion}{(setup.WindowsXP ? ", Windows XP setup" : "")})");
                }
                else if (toolchain.CannotBuildFor(platform) == null)
                {
                    able.Add(toolchain.Name);
                }
            }
            Console.WriteLine("  " + platform.Name.PadRight(14) + (able.Count > 0 ? string.Join(", ", able) : "none"));
        }

        Console.WriteLine();
        foreach (string note in CToolchainLocator.SearchNotes) Console.WriteLine("note - " + note);
        string? boehm = CBuilder.FindBoehm();
        Console.WriteLine(boehm != null ? "bdwgc: " + boehm : "bdwgc: not found (run ThirdParty/fetch-bdwgc.ps1 or set CS2X_BDWGC)");
        return toolchains.Count > 0 ? ExitSuccess : ExitBuildError;
    }

    private static int ListTargets()
    {
        NativePlatformTarget host = TargetCatalog.Host();
        foreach (Target target in TargetCatalog.All)
        {
            string line = target.Name.PadRight(14) + target.Description;
            if (target is NativePlatformTarget platform)
            {
                line += platform.CpuFeatures.Count > 0 ? "; CPU: " + string.Join(", ", platform.CpuFeatures) : "; CPU: the base of the architecture";
            }
            Console.WriteLine(line);
        }
        Console.WriteLine();
        Console.WriteLine(TargetCatalog.Find(host.Name) != null
            ? $"Without --target: {host.Name} (this machine)."
            : $"Without --target: {host.Description}.");
        return ExitSuccess;
    }

    private static void PrintUsage()
    {
        Console.WriteLine(
            """
            cs2x - C# subset transpiler for a target platform (C emitter)

            Usage:
              cs2x <project.csproj | directory> [options] [-- program arguments]
              cs2x toolchains            list the C compilers and the BoehmGC source that were found
              cs2x targets               list the targets

            Options:
                  --target <name>        the platform the program is for: win-xp, win-7, win-10,
                                         win-11 (x64, and 32-bit x86 for win-xp; add -x86, -x64
                                         or -arm64 for another architecture where the system has
                                         one). Default: the system of this machine.
                                         The target decides what the emitter may use: for C, the
                                         C standard (C89 always compiles; newer C only where the
                                         target has it), the CPU features and the oldest system
                                         the executable starts on. A C compiler that cannot build
                                         for the target is refused. Of several Visual C++ versions
                                         on a machine, msvc is the newest that can.
              -o, --output <dir>         where to write the C code (default: <project>/obj/cs2x)
                  --single-file          write the whole program as one .c file (the default)
                  --multi-file           write one header and one .c file per C# type, plus the
                                         native runtime as separate files
              -c, --compiler <names>     also build an executable: gcc, clang, msvc, all or auto
                                         (comma separated for several)
                  --run                  run the executable after building it (implies --compiler auto)
                  --debug                build without optimization and with debug information
                                         (an optimized GCC build for Windows has no symbol table)
                  --gc <name>            garbage collector (only 'boehm' is supported)
                  --bdwgc <dir>          BoehmGC source tree (default: ThirdParty/bdwgc, or CS2X_BDWGC)

            Performance and size options. A program is built for maximum performance by default:
            nothing is checked in order to raise an exception, and what a check would have caught
            is undefined behaviour, as in C. These options turn checks on. Each one applies to the
            whole build: every project, the core library included. They are not read from project
            files. throw, try, catch and finally work in every build.
                  --null-checks          using a null reference raises NullReferenceException
                  --bounds-checks        an array or string index out of range raises
                                         IndexOutOfRangeException, a negative length of a new
                                         array OverflowException
                  --cast-checks          a wrong cast or unboxing raises InvalidCastException
                  --arithmetic-checks    integer division by zero raises DivideByZeroException,
                                         and the smallest integer divided by -1 OverflowException
                  --argument-checks      library routines validate their arguments (Substring,
                                         Array.Copy, new string(...), null passed to Format and
                                         Parse)
                  --checks               all of the checks above, for debugging
                  --stack-nulling        zero the locals of generated functions on entry
                                         ([SkipLocalsInit] in source has no effect either way)
            C# code can test an option with #if: CS2X_NULL_CHECKS, CS2X_BOUNDS_CHECKS,
            CS2X_CAST_CHECKS, CS2X_ARITHMETIC_CHECKS, CS2X_ARGUMENT_CHECKS and CS2X_STACK_NULLING
            are defined in every project exactly when the option is on.

            Threads (System.Threading: Thread, lock, Lock, Monitor, Interlocked, [ThreadStatic]).
            A program that starts threads gets threads of the system where the target has them
            (Windows), built for speed. A program that cannot start a thread pays nothing for
            them, with or without these options.
                  --static-constructor-checks
                                         with real threads: code of a type that runs on one thread
                                         while another still runs the type's static constructor
                                         waits for it when it uses a static member, as in .NET.
                                         Only a static constructor that hands its type to another
                                         thread before it has finished can tell the difference;
                                         without the option such code sees the statics as they
                                         are. Emulated threads always wait.
                  --thread-emulation[=stackful|nested]
                                         run every thread of the program on one thread of the
                                         system, taking turns. It is what a target without threads
                                         gets; on other targets it is for testing that path.
                                         Emulated threads behave like real ones before they are
                                         fast: every loop checks whether another thread is due.
                                         stackful: every thread has its own stack (Windows:
                                         fibers). nested: plain C89 without stack switching; a
                                         started thread runs to its end on top of another one's
                                         stack, and a program that needs more than that can give
                                         stops with a message. Without a kind: stackful where
                                         the target has it, nested otherwise.

            Other:
              -q, --quiet                print only diagnostics and program output
                  --version              print the version
              -h, --help                 print this help
            """);
    }
}

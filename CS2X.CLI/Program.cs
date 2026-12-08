using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;

namespace CS2X.CLI;

/// <summary>
/// The cs2x command line: transpiles a C# project to C89 and optionally builds and runs it.
/// Exit codes: 0 success, 1 errors in the C# program, 2 bad command line, 3 native build failed.
/// With --run the exit code of the program is returned.
/// </summary>
public static class Program
{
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
                case "--no-null-checks":
                    emitterOptions.NullChecks = false;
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

        var toolchains = new List<CToolchain>();
        foreach (string name in compilers)
        {
            if (name is "all")
            {
                toolchains.AddRange(CToolchainLocator.FindAll());
                continue;
            }

            CToolchain? toolchain = name == "auto" ? CToolchainLocator.FindAll().FirstOrDefault() : CToolchainLocator.Find(name);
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
        foreach (CToolchain toolchain in toolchains) Console.WriteLine(toolchain);
        foreach (string note in CToolchainLocator.SearchNotes) Console.WriteLine("not found - " + note);
        string? boehm = CBuilder.FindBoehm();
        Console.WriteLine(boehm != null ? "bdwgc: " + boehm : "bdwgc: not found (run ThirdParty/fetch-bdwgc.ps1 or set CS2X_BDWGC)");
        return toolchains.Count > 0 ? ExitSuccess : ExitBuildError;
    }

    private static void PrintUsage()
    {
        Console.WriteLine(
            """
            cs2x - C# subset to C89 transpiler

            Usage:
              cs2x <project.csproj | directory> [options] [-- program arguments]
              cs2x toolchains            list the C compilers and the BoehmGC source that were found

            Options:
              -o, --output <dir>         where to write the C code (default: <project>/obj/cs2x)
                  --single-file          write the whole program as one .c file (the default)
                  --multi-file           write one header and one .c file per C# type, plus the
                                         native runtime as separate files
              -c, --compiler <names>     also build an executable: gcc, clang, msvc, all or auto
                                         (comma separated for several)
                  --run                  run the executable after building it (implies --compiler auto)
                  --debug                build without optimization and with debug information
                  --gc <name>            garbage collector (only 'boehm' is supported)
                  --bdwgc <dir>          BoehmGC source tree (default: ThirdParty/bdwgc, or CS2X_BDWGC)
                  --no-null-checks       do not emit null reference checks
              -q, --quiet                print only diagnostics and program output
                  --version              print the version
              -h, --help                 print this help
            """);
    }
}

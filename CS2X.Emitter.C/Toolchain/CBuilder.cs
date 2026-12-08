using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace CS2X.Emitter.C.Toolchain;

public sealed class CBuildOptions
{
    /// <summary>Optimize the generated program (-O2 or /O2). Without it a debug build is made.</summary>
    public bool Optimize { get; set; } = true;

    /// <summary>Directory of the BoehmGC (bdwgc) source tree. Found automatically when null.</summary>
    public string? BoehmDirectory { get; set; }

    /// <summary>Full path of the executable to produce. Defaults to the program name in the emit directory.</summary>
    public string? ExecutablePath { get; set; }
}

public sealed class CBuildResult
{
    public CBuildResult(bool success, string? executablePath, string log)
    {
        Success = success;
        ExecutablePath = executablePath;
        Log = log;
    }

    public bool Success { get; }
    public string? ExecutablePath { get; }

    /// <summary>The command lines that were run and everything the tools printed.</summary>
    public string Log { get; }
}

/// <summary>
/// Compiles emitted C89 with one of the supported compilers and links it with BoehmGC.
///
/// BoehmGC is built from source (its single-file build, extra/gc.c) once per compiler and cached
/// next to the source tree, so nothing has to be installed. The collector is built single-threaded
/// and linked statically.
///
/// The generated code is compiled as strict C89 where the compiler can check that
/// (-std=c89 -pedantic-errors). GCC and Clang also get:
///   -fwrapv               C# integer arithmetic wraps; signed overflow is undefined in C
///   -fno-strict-aliasing  objects are accessed through pointers to their base structs
/// MSVC gets /bigobj, because a whole program in one translation unit can exceed the default
/// object file section limit. Optimized builds also get the options that let the linker leave
/// out what nothing references (SizeCompileOptions, SizeLinkOptions).
///
/// Every translation unit of an emit is compiled and linked by one compiler invocation, whether
/// the emit is a single file or many.
/// </summary>
public static class CBuilder
{
    private static readonly object Gate = new();

    private static bool IsWindows => RuntimeInformation.IsOSPlatform(OSPlatform.Windows);

    /// <summary>
    /// Finds the BoehmGC source tree: the CS2X_BDWGC environment variable, or ThirdParty/bdwgc in a
    /// parent directory of the compiler binaries or of the current directory.
    /// </summary>
    public static string? FindBoehm()
    {
        string? pinned = Environment.GetEnvironmentVariable("CS2X_BDWGC");
        if (!string.IsNullOrEmpty(pinned)) return IsBoehm(pinned) ? Path.GetFullPath(pinned) : null;

        foreach (string start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
        {
            for (DirectoryInfo? directory = new DirectoryInfo(start); directory != null; directory = directory.Parent)
            {
                string candidate = Path.Combine(directory.FullName, "ThirdParty", "bdwgc");
                if (IsBoehm(candidate)) return candidate;
            }
        }
        return null;
    }

    private static bool IsBoehm(string directory)
    {
        return File.Exists(Path.Combine(directory, "include", "gc.h")) && File.Exists(Path.Combine(directory, "extra", "gc.c"));
    }

    public static CBuildResult Build(CEmitResult emit, CToolchain toolchain, CBuildOptions? options = null)
    {
        options ??= new CBuildOptions();
        var log = new StringBuilder();

        if (!string.Equals(emit.GarbageCollector, "boehm", StringComparison.OrdinalIgnoreCase))
        {
            return new CBuildResult(false, null, $"Garbage collector '{emit.GarbageCollector}' cannot be built; only 'boehm' is supported.\n");
        }

        string? boehm = options.BoehmDirectory ?? FindBoehm();
        if (boehm == null || !IsBoehm(boehm))
        {
            return new CBuildResult(false, null,
                "The BoehmGC source was not found. Run ThirdParty/fetch-bdwgc.ps1 in the CS2X repository, " +
                "or set CS2X_BDWGC to a bdwgc source tree (it must contain include/gc.h and extra/gc.c).\n");
        }

        string? collector = BuildBoehm(boehm, toolchain, log);
        if (collector == null) return new CBuildResult(false, null, log.ToString());

        string executable = options.ExecutablePath
            ?? Path.Combine(emit.OutputDirectory, emit.ProgramName + "-" + toolchain.Name + (IsWindows ? ".exe" : ""));
        Directory.CreateDirectory(Path.GetDirectoryName(executable)!);
        string include = Path.Combine(boehm, "include");
        List<string> sourceArguments = SourceArguments(emit, toolchain);

        var arguments = new List<string>();
        if (toolchain.Kind == CCompilerKind.Msvc)
        {
            string objects = Path.Combine(emit.OutputDirectory, "obj-" + toolchain.Name);
            Directory.CreateDirectory(objects);
            arguments.Add("/nologo");
            arguments.Add(options.Optimize ? "/O2" : "/Od");
            if (!options.Optimize) arguments.Add("/Zi");
            arguments.Add("/W3");
            arguments.Add("/bigobj");
            if (options.Optimize) arguments.AddRange(SizeCompileOptions(toolchain));
            arguments.Add("/DGC_NOT_DLL");
            foreach (string define in emit.Defines) arguments.Add("/D" + define);
            arguments.Add("/I" + include);
            arguments.AddRange(sourceArguments);
            arguments.Add(collector);
            arguments.Add("/Fe" + executable);
            arguments.Add("/Fo" + objects + Path.DirectorySeparatorChar);
            if (!options.Optimize) arguments.Add("/Fd" + Path.Combine(objects, emit.ProgramName + ".pdb"));

        }
        else
        {
            arguments.Add("-std=c89");
            arguments.Add("-pedantic-errors");
            arguments.Add("-Wall");
            arguments.Add("-Wextra");

            // Generated code has parameters, locals and helper functions that a given program may not use.
            arguments.Add("-Wno-unused-parameter");
            arguments.Add("-Wno-unused-variable");
            arguments.Add("-Wno-unused-but-set-variable");
            arguments.Add("-Wno-unused-function");
            arguments.Add("-fwrapv");
            arguments.Add("-fno-strict-aliasing");
            arguments.Add(options.Optimize ? "-O2" : "-O0");
            if (!options.Optimize) arguments.Add("-g");
            arguments.Add("-DGC_NOT_DLL");
            if (options.Optimize)
            {
                arguments.AddRange(SizeCompileOptions(toolchain));
                arguments.AddRange(SizeLinkOptions(toolchain));
            }
            foreach (string define in emit.Defines) arguments.Add("-D" + define);

            // -isystem: gc.h is not C89 (it uses long long), and is not ours to fix.
            arguments.Add("-isystem");
            arguments.Add(include);
            arguments.AddRange(sourceArguments);
            arguments.Add(collector);
            arguments.Add("-o");
            arguments.Add(executable);
            if (!IsWindows) arguments.Add("-lm");
            else if (toolchain.Kind == CCompilerKind.Gcc) arguments.Add("-static-libgcc");
        }

        ProcessResult result = ProcessRunner.Run(toolchain.CompilerPath, arguments, emit.OutputDirectory, toolchain.Environment, TimeSpan.FromMinutes(10));
        Append(log, result);
        bool success = result.Success && File.Exists(executable);
        if (!success && result.Success) log.Append("The compiler reported success but produced no executable.\n");
        return new CBuildResult(success, success ? executable : null, log.ToString());
    }

    /// <summary>
    /// The translation units as compiler arguments. A single file is passed as it is. Several files
    /// (multi-file output) go through a response file, because a program with many types would
    /// exceed the length limit of a command line. The compiler runs in the emit directory, so the
    /// response file lists names relative to it, with forward slashes: GCC and Clang read a
    /// backslash in a response file as an escape character.
    /// </summary>
    private static List<string> SourceArguments(CEmitResult emit, CToolchain toolchain)
    {
        if (emit.SourceFiles.Count <= 1) return new List<string>(emit.SourceFiles);

        var lines = new List<string>();
        foreach (string file in emit.SourceFiles)
        {
            string relative = Path.GetRelativePath(emit.OutputDirectory, file).Replace('\\', '/');
            lines.Add("\"" + relative + "\"");
        }

        string responseFile = emit.ProgramName + "-" + toolchain.Name + ".rsp";
        File.WriteAllLines(Path.Combine(emit.OutputDirectory, responseFile), lines, new UTF8Encoding(false));
        return new List<string> { "@" + responseFile };
    }

    /// <summary>
    /// Compiler options that make an optimized executable smaller by letting the linker leave out
    /// functions and data that nothing references (unused parts of BoehmGC and of the native
    /// runtime, mostly). They are used for the program and for the BoehmGC object alike. Each was
    /// measured on Windows; a toolchain that was not measured gets none.
    ///   MSVC   /O2 already implies /Gy (one section per function) and the linker drops
    ///          unreferenced sections by default; /Gw does the same for data. About 1.5 % smaller.
    ///   Clang  targeting the MSVC environment links with the same linker but puts all code of a
    ///          translation unit into one section unless told otherwise. About 20 to 28 % smaller.
    ///   GCC    for Windows (MinGW-w64): not used. --gc-sections saves about 1 % there, and
    ///          -fdata-sections moves the zero-initialized data of BoehmGC into the file, which
    ///          more than doubles it.
    /// </summary>
    private static IReadOnlyList<string> SizeCompileOptions(CToolchain toolchain)
    {
        switch (toolchain.Kind)
        {
            case CCompilerKind.Msvc:
                return new[] { "/Gw" };
            case CCompilerKind.Clang when toolchain.Target.EndsWith("-msvc", StringComparison.OrdinalIgnoreCase):
                return new[] { "-ffunction-sections", "-fdata-sections" };
            default:
                return Array.Empty<string>();
        }
    }

    /// <summary>
    /// Linker options that make an optimized executable smaller. GCC for Windows writes the symbol
    /// table into the executable, about a third of its size; -s leaves it out. A build without
    /// optimization (cs2x --debug) keeps it, with the debug information.
    /// </summary>
    private static IReadOnlyList<string> SizeLinkOptions(CToolchain toolchain)
    {
        bool mingw = toolchain.Kind == CCompilerKind.Gcc && toolchain.Target.Contains("mingw", StringComparison.OrdinalIgnoreCase);
        return mingw ? new[] { "-s" } : Array.Empty<string>();
    }

    private static void Append(StringBuilder log, ProcessResult result)
    {
        log.Append("> ").Append(result.CommandLine).Append('\n');
        log.Append(result.Output);
        if (result.TimedOut) log.Append("The command timed out.\n");
        else if (result.ExitCode != 0) log.Append("Exit code ").Append(result.ExitCode).Append('\n');
    }

    /// <summary>Builds (or reuses) the BoehmGC object file for a compiler. Returns its path, or null on failure.</summary>
    private static string? BuildBoehm(string boehm, CToolchain toolchain, StringBuilder log)
    {
        // The cache key covers the compiler binary and version, so a compiler update rebuilds the collector.
        IReadOnlyList<string> sizeOptions = SizeCompileOptions(toolchain);
        string identity = toolchain.CompilerPath + "|" + toolchain.Version + (sizeOptions.Count > 0 ? "|" + string.Join(" ", sizeOptions) : "");
        string hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(identity))).Substring(0, 12).ToLowerInvariant();
        string cache = Path.Combine(Path.GetDirectoryName(boehm.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar))!, "bdwgc-build", toolchain.Name + "-" + hash);
        string extension = toolchain.Kind == CCompilerKind.Msvc ? ".obj" : ".o";
        string target = Path.Combine(cache, "gc" + extension);

        lock (Gate)
        {
            if (File.Exists(target)) return target;
            Directory.CreateDirectory(cache);

            // Compile to a unique name and move into place, so a concurrent build never sees a partial file.
            string temporary = Path.Combine(cache, "gc-" + Guid.NewGuid().ToString("N") + extension);
            string source = Path.Combine(boehm, "extra", "gc.c");
            string include = Path.Combine(boehm, "include");

            var arguments = new List<string>();
            if (toolchain.Kind == CCompilerKind.Msvc)
            {
                arguments.AddRange(new[] { "/nologo", "/O2", "/W0", "/DGC_NOT_DLL", "/DDONT_USE_USER32_DLL", "/I" + include, "/c", source, "/Fo" + temporary });
            }
            else
            {
                arguments.AddRange(new[] { "-O2", "-w", "-DGC_NOT_DLL", "-DDONT_USE_USER32_DLL", "-I", include, "-c", source, "-o", temporary });
            }
            arguments.AddRange(sizeOptions);

            ProcessResult result = ProcessRunner.Run(toolchain.CompilerPath, arguments, cache, toolchain.Environment, TimeSpan.FromMinutes(10));
            if (!result.Success || !File.Exists(temporary))
            {
                log.Append("Building BoehmGC failed.\n");
                Append(log, result);
                return null;
            }

            try
            {
                File.Move(temporary, target, overwrite: true);
            }
            catch (IOException)
            {
                // Another process put its copy in place first; use that one.
                if (!File.Exists(target)) throw;
                File.Delete(temporary);
            }
            File.WriteAllText(Path.Combine(cache, "README.txt"), $"BoehmGC object built by CS2X.\nCompiler: {toolchain.Version}\nPath: {toolchain.CompilerPath}\nCommand: {result.CommandLine}\n");
            return target;
        }
    }
}

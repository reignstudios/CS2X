using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using CS2X.Core.Targets;
using CS2X.Core.Platforms;

namespace CS2X.Emitter.C.Toolchain;

public sealed class CBuildOptions
{
    /// <summary>Optimize the generated program (-O2 or /O2; see <see cref="CBuilder.OptimizeOptions"/> for a Visual C++ that is given less). Without it a debug build is made.</summary>
    public bool Optimize { get; set; } = true;

    /// <summary>
    /// The optimization level a C compiler is given for a build of a program for a machine
    /// ("cs2x --optimization-level"): 0 (-O0, /Od), 1 (-O1, /O1), 2 (-O2, /O2, the default) or
    /// 3 (-O3). Visual C++ has no level above /O2 and the compiler of a hosted platform is given
    /// -O2, whatever this says, and BoehmGC is built as it always is. Level 0 is not a debug
    /// build: it has no debug information (<see cref="Optimize"/>).
    /// </summary>
    public int OptimizationLevel { get; set; } = 2;

    /// <summary>Directory of the BoehmGC (bdwgc) source tree. Found automatically when null.</summary>
    public string? BoehmDirectory { get; set; }

    /// <summary>Full path of the executable to produce. Defaults to the program name in the emit directory.</summary>
    public string? ExecutablePath { get; set; }

    /// <summary>
    /// For a program that was written as a library (CEmitResult.Library): the directory the library
    /// and its header are written to. Defaults to a directory of the compiler in the emit
    /// directory (CBuilder.LibraryDirectory), since a library has the name a host links it by,
    /// which is the same with every compiler.
    /// </summary>
    public string? LibraryDirectory { get; set; }

    /// <summary>
    /// For the C of a library on a hosted platform, which has no library of its own
    /// (--output-type library-source): the C files of a host that it is compiled and linked
    /// with, into the one program the platform runs. That is what whoever has the source of
    /// such a library does with it, and the build is the one of a program: with these files
    /// among its sources and the directory of cs2x_library.h among its include directories.
    /// cs2x never builds a library for a hosted platform; the tests build their hosts this way.
    /// </summary>
    public IReadOnlyList<string> HostSources { get; set; } = Array.Empty<string>();

    /// <summary>
    /// For a hosted platform: also write what its host needs to load the program, next to what
    /// the build makes anyway. For WebAssembly and asm.js that is a page (.html) that loads the
    /// program. For Native Client it is a second program, linked as a Pepper plugin (the form
    /// Chrome loads; the plain one is what the SDK's loader runs), its manifest (.nmf) and a
    /// page. cs2x writes them; the tests leave them out where they only run the program.
    /// </summary>
    public bool HostFiles { get; set; }

    /// <summary>
    /// The C standard to compile the program as. Null means the one of the platform
    /// (<see cref="CPlatformSettings.Standard"/>). Setting C89 compiles the same generated C the way
    /// a legacy platform will: as strict C89, where the compiler can check that.
    /// </summary>
    public CStandard? Standard { get; set; }

    /// <summary>
    /// "cs2x --llvm-jit": Clang writes the program as LLVM IR, and the program is a launcher that
    /// compiles it with the LLVM JIT on the machine it is started on, and caches the result there
    /// (CBuilder.LlvmJit.cs). For Clang and Windows x64 platforms; <see cref="CBuilder.LlvmJitRefusal"/> says so for anything else.
    /// </summary>
    public bool LlvmJit { get; set; }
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

    /// <summary>
    /// The program: an executable of the system, or for a hosted platform the file its host is
    /// given (the .js of a WebAssembly or asm.js program, the .nexe of a Native Client one).
    /// </summary>
    public string? ExecutablePath { get; }

    /// <summary>
    /// What starts the program, before the program's own arguments: the executable itself, or
    /// for a hosted platform what runs it with the program's file (node.js for WebAssembly, the
    /// Native Client loader). Empty when nothing on this machine can run it, and for every
    /// asm.js program, which only a browser runs; <see cref="CannotRun"/> says why.
    /// </summary>
    public IReadOnlyList<string> RunCommand { get; init; } = Array.Empty<string>();

    /// <summary>Why the program cannot be run on this machine, or null when it can.</summary>
    public string? CannotRun { get; init; }

    /// <summary>For a hosted platform with <see cref="CBuildOptions.HostFiles"/>: the page that loads the program in its host.</summary>
    public string? HostPage { get; init; }

    /// <summary>True when what was built is a library (<see cref="ExecutablePath"/> is then the library), which a host loads or is linked with.</summary>
    public bool IsLibrary { get; init; }

    /// <summary>For a library: the copy of its header next to it (cs2x_library.h).</summary>
    public string? LibraryHeader { get; init; }

    /// <summary>For a dynamic library of Windows: its import library, which a host is linked with.</summary>
    public string? ImportLibrary { get; init; }

    /// <summary>For a static library: what a host links behind it, in the order a linker wants it. Empty where the library needs nothing more.</summary>
    public IReadOnlyList<string> HostLinks { get; init; } = Array.Empty<string>();

    /// <summary>Runs the program and returns what it printed and its exit code.</summary>
    public ProcessResult Run(IEnumerable<string> arguments, TimeSpan timeout)
    {
        if (RunCommand.Count == 0) throw new InvalidOperationException(CannotRun ?? "The build produced no program.");
        return ProcessRunner.Run(RunCommand[0], RunCommand.Skip(1).Concat(arguments), timeout: timeout);
    }

    /// <summary>The command lines that were run and everything the tools printed.</summary>
    public string Log { get; }
}

/// <summary>
/// Compiles emitted C89 with one of the supported compilers and links it with BoehmGC.
///
/// BoehmGC is built from source (its single-file build, extra/gc.c) once per compiler and cached
/// next to the source tree, so nothing has to be installed. The collector is linked statically.
/// It is built single-threaded, except for a program with real threads, which gets a collector
/// built for threads (see BuildBoehm).
///
/// The platform of the emit (CPlatformSettings) decides the C standard, the CPU baseline, the Windows
/// version macros and the subsystem version, and for macOS the processor and the oldest macOS;
/// see StandardOptions, CpuOptions, SubsystemOptions and SystemOptions below. A compiler for another system or another processor is refused
/// with a message (CToolchain.CannotBuildFor) instead of being run. The version of a platform refuses no compiler: a newer
/// one builds an older platform (CToolchain.OlderPlatformNote).
///
/// The generated code is compiled strictly (-pedantic-errors) as the C standard of the platform, or
/// as C89 when asked. GCC and Clang also get:
///   -fno-strict-aliasing  objects are accessed through pointers to their base structs
///   -fno-math-errno       a math function need not set errno, which C# does not have (MathOptions)
/// No compiler is told that a signed integer wraps around (-fwrapv and the like): an overflow
/// of int or long is undefined behaviour in the generated C, which is accepted (AGENTS.md,
/// "Numbers"), and code that needs a number to wrap computes with the unsigned type.
/// MSVC gets /bigobj, because a whole program in one translation unit can exceed the default
/// object file section limit. An optimized build is -O2 or /O2, except with a Visual C++ whose
/// optimizer is known to compile correct C wrongly, which is given /O2 without that part
/// (OptimizeOptions, MsvcOptimizerFaults). Optimized builds also get the options that let the linker leave out what nothing references
/// (SizeCompileOptions).
///
/// Every translation unit of an emit is compiled and linked by one compiler invocation, whether
/// the emit is a single file or many.
/// </summary>
public static partial class CBuilder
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

    /// <summary>
    /// Where the headers of BoehmGC are that a program includes, &lt;gc.h&gt; and &lt;gc_mark.h&gt;
    /// (cs2x_gc_boehm.c, cs2x_gc_boehm_stacks.c). Up to 8.2 a source tree has them all in
    /// "include". From 8.3 on they are in "include/gc", and of the two only gc.h is in "include"
    /// as well, so that directory is searched too. One adapter serves both that way.
    /// </summary>
    private static IReadOnlyList<string> BoehmIncludeDirectories(string boehm)
    {
        string include = Path.Combine(boehm, "include");
        string inner = Path.Combine(include, "gc");
        bool moved = !File.Exists(Path.Combine(include, "gc_mark.h")) && File.Exists(Path.Combine(inner, "gc_mark.h"));
        return moved ? new[] { include, inner } : new[] { include };
    }

    /// <summary>
    /// The script of the CS2X repository that fetches the BoehmGC source, as a message names it
    /// on the machine it is shown on: the PowerShell one on Windows, and the same for the shell
    /// of a system without PowerShell. Both fetch the same release.
    /// </summary>
    public static string BoehmFetchScript => OperatingSystem.IsWindows() ? "ThirdParty/fetch-bdwgc.ps1" : "sh ThirdParty/fetch-bdwgc.sh";

    /// <summary>
    /// Which BoehmGC a source tree is: the first line of its CS2X_VERSION.txt, which
    /// ThirdParty/fetch-bdwgc.ps1 and fetch-bdwgc.sh write (the release tag they fetched and
    /// the commit of that tag). Null for a tree that does not say, as one given with CS2X_BDWGC may be.
    /// </summary>
    public static string? BoehmVersion(string boehm)
    {
        string file = Path.Combine(boehm, "CS2X_VERSION.txt");
        if (!File.Exists(file)) return null;
        string? line = File.ReadLines(file).FirstOrDefault();
        return string.IsNullOrWhiteSpace(line) ? null : line.Trim();
    }

    /// <summary>
    /// Finds the libatomic_ops source tree, which a BoehmGC for real threads needs with Visual C++
    /// (GCC and Clang have the atomic operations built in): the CS2X_LIBATOMIC_OPS environment
    /// variable, or the directory libatomic_ops next to the BoehmGC source tree.
    /// </summary>
    public static string? FindAtomicOps(string boehm)
    {
        string? pinned = Environment.GetEnvironmentVariable("CS2X_LIBATOMIC_OPS");
        if (!string.IsNullOrEmpty(pinned)) return IsAtomicOps(pinned) ? Path.GetFullPath(pinned) : null;

        string? parent = Path.GetDirectoryName(boehm.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
        string candidate = Path.Combine(parent ?? "", "libatomic_ops");
        return IsAtomicOps(candidate) ? candidate : null;
    }

    private static bool IsAtomicOps(string directory) => File.Exists(Path.Combine(directory, "src", "atomic_ops.h"));

    public static CBuildResult Build(CEmitResult emit, CToolchain toolchain, CBuildOptions? options = null)
    {
        options ??= new CBuildOptions();
        var log = new StringBuilder();

        // PortableGC is part of the program: cs2x_gc_portable.c is among its source files, and
        // there is nothing else to build or link. BoehmGC is a library of its own.
        bool portable = string.Equals(emit.GarbageCollector, CEmitter.PortableCollector, StringComparison.OrdinalIgnoreCase);
        // A program of the Micro runtime has no collector: its adapter is one more source file.
        bool none = string.Equals(emit.GarbageCollector, CEmitter.NoCollector, StringComparison.OrdinalIgnoreCase);
        if (!portable && !none && !string.Equals(emit.GarbageCollector, CEmitter.BoehmCollector, StringComparison.OrdinalIgnoreCase))
        {
            return new CBuildResult(false, null, $"Garbage collector '{emit.GarbageCollector}' cannot be built; '{CEmitter.PortableCollector}' and '{CEmitter.BoehmCollector}' are supported.\n");
        }

        string? boehm = portable || none ? null : options.BoehmDirectory ?? FindBoehm();
        if (!portable && !none && (boehm == null || !IsBoehm(boehm)))
        {
            return new CBuildResult(false, null,
                "The BoehmGC source was not found. Run " + BoehmFetchScript + " in the CS2X repository, " +
                "or set CS2X_BDWGC to a bdwgc source tree (it must contain include/gc.h and extra/gc.c).\n");
        }

        if (options.LlvmJit && LlvmJitRefusal(emit, toolchain) is string noJit) return new CBuildResult(false, null, noJit + "\n");
        if (emit.Library != null && LibraryRefusal(emit, toolchain, options) is string noLibrary) return new CBuildResult(false, null, noLibrary + "\n");
        CPlatformSettings settings = emit.PlatformSettings;
        string? refusal = toolchain.CannotBuildFor(settings.Platform) ?? SimdRefusal(toolchain, emit.SimdExtensions);
        if (refusal != null) return new CBuildResult(false, null, refusal + "\n");
        CStandard standard = options.Standard ?? settings.Standard;

        // A hosted platform has PortableGC only (PlatformCatalog.AllowsBoehm; the emitter refuses another collector).
        if (toolchain.Hosted != null) return BuildHosted(emit, toolchain, options, standard, log);

        string? collector = null;
        IReadOnlyList<string> includes = Array.Empty<string>();
        var collectorDefines = new List<string>();
        if (boehm != null)
        {
            collector = BuildBoehm(boehm, toolchain, settings, emit.CollectorDefines, LibraryCompileOptions(toolchain, emit), log);
            if (collector == null) return new CBuildResult(false, null, log.ToString());
            includes = BoehmIncludeDirectories(boehm);
            collectorDefines.Add("GC_NOT_DLL");
        }
        else if (portable && settings.PortableMinimumAllocation is { } minimumAllocation && !NamesMinimumAllocation(emit))
        {
            // The least a program allocates between two collections is the platform's. It is given
            // to the compiler and not written into the generated C, which stays the same for
            // every platform; cs2x_gc_portable.c has its own rule for a build without it.
            collectorDefines.Add(MinimumAllocationDefine + "=" + minimumAllocation.ToString(CultureInfo.InvariantCulture));
        }

        string executable = options.ExecutablePath
            ?? Path.Combine(emit.OutputDirectory, emit.ProgramName + "-" + toolchain.Name + (IsWindows ? ".exe" : ""));
        Directory.CreateDirectory(Path.GetDirectoryName(executable)!);
        List<string> sourceArguments = SourceArguments(emit, toolchain);

        var arguments = new List<string>();
        if (toolchain.Kind == CCompilerKind.Msvc)
        {
            string objects = Path.Combine(emit.OutputDirectory, "obj-" + toolchain.Name);
            Directory.CreateDirectory(objects);
            arguments.Add("/nologo");
            if (options.Optimize) arguments.AddRange(OptimizeOptions(toolchain, options.OptimizationLevel));
            else arguments.Add("/Od");
            if (!options.Optimize) arguments.Add("/Zi");
            arguments.Add("/W3");
            arguments.Add("/bigobj");
            if (options.Optimize) arguments.AddRange(SizeCompileOptions(toolchain));
            arguments.AddRange(StandardOptions(toolchain, standard));
            arguments.AddRange(CpuOptions(toolchain, settings.Platform));
            arguments.AddRange(SimdOptions(toolchain, settings.Platform, emit.SimdLevel, emit.SimdExtensions));
            arguments.AddRange(ThreadOptions(toolchain, settings.Platform, emit.ThreadModel));
            foreach (string define in collectorDefines.Concat(toolchain.Defines).Concat(settings.Defines).Concat(emit.Defines)) arguments.Add("/D" + define);
            foreach (string include in includes) arguments.Add("/I" + include);
            if (emit.Library != null) return BuildLibrary(emit, toolchain, options, arguments, collector, log);
            arguments.AddRange(sourceArguments);
            if (collector != null) arguments.Add(collector);
            arguments.Add("/Fe" + executable);
            arguments.Add("/Fo" + objects + Path.DirectorySeparatorChar);
            if (!options.Optimize) arguments.Add("/Fd" + Path.Combine(objects, emit.ProgramName + ".pdb"));

            // Everything after /link goes to the linker, so this comes last.
            IReadOnlyList<string> subsystem = SubsystemOptions(toolchain, settings);
            if (subsystem.Count > 0)
            {
                arguments.Add("/link");
                arguments.AddRange(subsystem);
            }
        }
        else
        {
            arguments.AddRange(StandardOptions(toolchain, standard));
            arguments.AddRange(SystemOptions(toolchain, settings.Platform));
            arguments.AddRange(CpuOptions(toolchain, settings.Platform));
            arguments.AddRange(SimdOptions(toolchain, settings.Platform, emit.SimdLevel, emit.SimdExtensions));
            // An option of the linker, so not for a build that links nothing.
            if (!options.LlvmJit && emit.Library != LibraryKind.Static) arguments.AddRange(SubsystemOptions(toolchain, settings));
            arguments.AddRange(LibraryCompileOptions(toolchain, emit));
            arguments.Add("-Wall");
            arguments.Add("-Wextra");

            // Generated code has parameters, locals and helper functions that a given program may not use.
            arguments.Add("-Wno-unused-parameter");
            arguments.Add("-Wno-unused-variable");
            arguments.Add("-Wno-unused-but-set-variable");
            arguments.Add("-Wno-unused-function");
            arguments.Add("-fno-strict-aliasing");
            arguments.AddRange(MathOptions(toolchain));
            if (options.Optimize) arguments.AddRange(OptimizeOptions(toolchain, settings.Platform, emit.SimdLevel, options.OptimizationLevel)); else arguments.Add("-O0");
            if (!options.Optimize) arguments.Add("-g");
            if (options.Optimize) arguments.AddRange(SizeCompileOptions(toolchain));
            arguments.AddRange(ThreadOptions(toolchain, settings.Platform, emit.ThreadModel));
            foreach (string define in collectorDefines.Concat(toolchain.Defines).Concat(settings.Defines).Concat(emit.Defines)) arguments.Add("-D" + define);

            foreach (string include in includes)
            {
                // -isystem: gc.h is not C89 (it uses long long), and is not ours to fix.
                arguments.Add("-isystem");
                arguments.Add(include);
            }
            if (options.LlvmJit) return BuildLlvmJit(emit, toolchain, options, settings, arguments, executable, log);
            if (emit.Library != null) return BuildLibrary(emit, toolchain, options, arguments, collector, log);
            arguments.AddRange(sourceArguments);
            if (collector != null) arguments.Add(collector);
            arguments.Add("-o");
            arguments.Add(executable);
            if (!IsWindows) arguments.Add("-lm");
        }

        ProcessResult result = toolchain.Run(arguments, emit.OutputDirectory, TimeSpan.FromMinutes(10));
        Append(log, result);
        bool success = result.Success && File.Exists(executable);
        if (!success && result.Success) log.Append("The compiler reported success but produced no executable.\n");
        return new CBuildResult(success, success ? executable : null, log.ToString()) { RunCommand = success ? new[] { executable } : Array.Empty<string>() };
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
    /// The options that select a C standard and make the compiler hold the program to it.
    ///   GCC, Clang   -std=c89 (c99, c11, c17) -pedantic-errors: anything outside the standard is an error.
    ///   MSVC         /std:c11 or /std:c17 for those. It has no C99 mode and cannot check C89: without
    ///                /std it compiles its own dialect (C89, Microsoft extensions, most of C99) and does
    ///                not define __STDC_VERSION__, so the runtime header takes its C89 side. For C89 it
    ///                gets /Za, which turns the Microsoft extensions off; for C99 nothing. That a
    ///                program really is C89 is what GCC and Clang check. /std:c11 and /std:c17 exist
    ///                from compiler version 19.28 (Visual Studio 2019 16.8); an older Visual C++ gets
    ///                nothing for them and compiles the same C in its own dialect.
    /// </summary>
    public static IReadOnlyList<string> StandardOptions(CToolchain toolchain, CStandard standard)
    {
        if (toolchain.Kind == CCompilerKind.Msvc)
        {
            if (standard >= CStandard.C11 && toolchain.MsvcVersion != 0 && toolchain.MsvcVersion < 1928) return Array.Empty<string>();
            return standard switch
            {
                CStandard.C89 => new[] { "/Za" },
                CStandard.C11 => new[] { "/std:c11" },
                CStandard.C17 => new[] { "/std:c17" },
                _ => Array.Empty<string>()
            };
        }
        // The GCC of the Native Client SDK (4.4.3) knows C11 by no name; it gets the newest it has.
        if (toolchain.Hosted == HostedCode.NativeClient && standard > CStandard.C99) standard = CStandard.C99;
        return new[] { "-std=c" + ((int)standard % 100).ToString("00", System.Globalization.CultureInfo.InvariantCulture), "-pedantic-errors" };
    }

    /// <summary>
    /// What tells a compiler that the math functions of the C library need not set errno:
    ///   GCC, Clang   -fno-math-errno. C# has no errno and nothing of the native runtime reads
    ///                it after a math function, so no result changes. Without the option a
    ///                square root is the instruction and, for a negative number, a call of the
    ///                library that sets errno, and the values around it are kept for that call.
    ///                Measured with Clang 22.1 for win-11 on x64, on a ray tracer (SimpleRayBench):
    ///                11 % less run time (2.23 s to 1.99 s) where the function with the square
    ///                root is called in the inner loop, and nothing that can be measured where
    ///                it is inlined there. It is for every program these compilers build, the
    ///                hosted platforms included.
    ///   MSVC         nothing. It has no such option: its /fp:fast does this and also changes
    ///                what a float is computed to. The square root as the instruction alone
    ///                (_mm_sqrt_ss in place of sqrtf) was measured on the same program and
    ///                gained nothing (2.09 s and 2.14 s), so the runtime calls sqrtf there too.
    /// </summary>
    public static IReadOnlyList<string> MathOptions(CToolchain toolchain)
    {
        return toolchain.Kind == CCompilerKind.Msvc ? Array.Empty<string>() : new[] { "-fno-math-errno" };
    }

    /// <summary>
    /// The options that let the compiler use the CPU features the platform guarantees, and none
    /// beyond them. Without a feature list a compiler uses the base of its architecture.
    ///   GCC, Clang   one option per feature: -msse4.1, -mcx16 (CMPXCHG16b), -msahf (LAHF/SAHF),
    ///                -mprfchw (PrefetchW), -msse2 on 32-bit x86, -march=armv8.1-a on ARM64.
    ///                Every processor that is not x86 or x64 (ARM64, RISC-V) also gets
    ///                -ffp-contract=off. Those can multiply and add floats in one instruction
    ///                that rounds once, as a part of what every such processor has, and Clang
    ///                uses it for "a * b + c" unless it is told not to. C# multiplies and then
    ///                adds, so a program would print other numbers there than on x64 and on
    ///                .NET. (x64 gets the option with the instruction sets that have such an
    ///                instruction: <see cref="SimdOptions"/>.)
    ///   MSVC         x64: nothing. Its /arch levels are SSE2 (the default), SSE4.2, AVX and up; SSE4.1 of
    ///                Windows 11 is below the first step, and the other features have no option.
    ///                x86: /arch:SSE2 is the default; a platform without SSE2 (Windows 7) gets /arch:IA32.
    /// </summary>
    public static IReadOnlyList<string> CpuOptions(CToolchain toolchain, Platform of)
    {
        var options = new List<string>();

        // A hosted platform has no CPU baseline to select: its host defines what a program may contain.
        if (of is not NativePlatform platform) return options;
        bool x86Family = platform.Architecture is CpuArchitecture.X86 or CpuArchitecture.X64;
        if (toolchain.Kind == CCompilerKind.Msvc)
        {
            if (platform.Architecture == CpuArchitecture.X86 && !platform.Has(CpuFeature.Sse2)) options.Add("/arch:IA32");
            return options;
        }

        if (x86Family)
        {
            if (platform.Has(CpuFeature.Sse41)) options.Add("-msse4.1");
            else if (platform.Architecture == CpuArchitecture.X86 && platform.Has(CpuFeature.Sse2)) options.Add("-msse2");
            if (platform.Has(CpuFeature.Cmpxchg16b)) options.Add("-mcx16");
            if (platform.Has(CpuFeature.LahfSahf)) options.Add("-msahf");
            if (platform.Has(CpuFeature.PrefetchW)) options.Add("-mprfchw");
        }
        else
        {
            if (platform.Architecture == CpuArchitecture.Arm64 && platform.Has(CpuFeature.ArmV81Atomics)) options.Add("-march=armv8.1-a");
            options.Add("-ffp-contract=off");
        }
        return options;
    }

    /// <summary>
    /// The options that let the compiler use the instructions of the level a program is built
    /// for ("cs2x --simd-level", raised by a set named for a vector type:
    /// CEmitterOptions.SimdBuildLevel) and of its extensions ("cs2x --simd-extension", with the
    /// ones they bring: CEmitter.SimdExtensionsOf). They hold for the whole program, whether it
    /// has vector types or not: the level says what processors the program is for, and GCC and
    /// Clang do not inline a function into one that is compiled for other instructions. They
    /// add to <see cref="CpuOptions"/>, the features the platform guarantees, and take nothing
    /// from them. Nothing for "none", for x86-64-v1, which every x64 processor is, and for
    /// armv8-a, which every ARM64 processor is, and nothing for a level of another processor
    /// than the platform's. They are for the program alone: BoehmGC is built for the platform.
    ///   GCC, Clang   x64: one option per feature, each level with those of the levels below it:
    ///                  x86-64-v2  -mcx16 -msahf -mpopcnt -msse3 -mssse3 -msse4.1 -msse4.2
    ///                  x86-64-v3  -mavx -mavx2 -mbmi -mbmi2 -mf16c -mfma -mlzcnt -mmovbe -mxsave
    ///                  x86-64-v4  -mavx512f -mavx512bw -mavx512cd -mavx512dq -mavx512vl
    ///                From x86-64-v3 on also -ffp-contract=off: those levels can multiply and
    ///                add floats in one instruction that rounds once (FMA), and a compiler that
    ///                used it where the C# multiplies and then adds would make the program
    ///                print other numbers than at a lower level. Clang does that by default.
    ///                An extension is the option of its name (<see cref="X64ExtensionOptions"/>).
    ///                64-bit RISC-V: the processor a program is for, as the compilers name it,
    ///                with the extensions behind it in the order the compilers ask for:
    ///                  rv64gcv    -march=rv64gcv, -march=rv64gcv_zba_zbb_zbc_zbs_zvl256b
    ///                (-ffp-contract=off is one of the options of the platform there.)
    ///                ARM64: nothing for armv8-a alone. An extension is a part of -march
    ///                (<see cref="ArmSimdOptions"/>), and armv9-a is -march=armv9-a without SVE
    ///                and SVE2, which are options of ARMv9.0-A and extensions here. The -march
    ///                comes after the one of the platform (<see cref="CpuOptions"/>), which it
    ///                replaces, and is never for less than that one.
    ///                GCC from version 14.3 on also gets -mrvv-max-lmul=m4 for rv64gcv and
    ///                -mrvv-max-lmul=m2 with the extension zvl256b. By itself GCC keeps a vector
    ///                in one register and computes a wider vector type in halves that it moves
    ///                through memory; the option lets a vector be a group of that many
    ///                registers, which is what a Vector512 takes. GCC 14.1 and 14.2 compile
    ///                correct C wrongly with it and are not given it
    ///                (<see cref="GccRiscVVectorGroups"/>); an older GCC does not know the
    ///                option, and makes no vector instruction anyway.
    ///                A Clang before version 23 is then optimized without its SLP vectorizer,
    ///                with which it compiles correct C wrongly for the vector extension
    ///                (<see cref="ClangRiscVVectorFault"/>; the option is one of
    ///                <see cref="OptimizeOptions(CToolchain, Platform, CSimdLevel, int)"/>).
    ///                A GCC from version 14 to 16 multiplies and adds float vectors in one
    ///                instruction there in spite of -ffp-contract=off, and is left to
    ///                (<see cref="GccRiscVVectorFuses"/>).
    ///   MSVC         /arch:AVX2 for x86-64-v3 and /arch:AVX512 for x86-64-v4. For x86-64-v2
    ///                /arch:SSE4.2, and for armv9-a /arch:armv9.0, which Visual C++ has from
    ///                version 19.40 (Visual Studio 2022 17.10); an older one is given nothing
    ///                for those two. It has no option for an extension: it compiles every
    ///                intrinsic whatever it is told, and makes no instruction of an extension
    ///                by itself. It does not contract floats unless it is asked to (/fp:contract).
    /// </summary>
    public static IReadOnlyList<string> SimdOptions(CToolchain toolchain, Platform of, CSimdLevel level, IReadOnlyList<string> extensions)
    {
        var options = new List<string>();
        if (of is not NativePlatform platform || CEmitter.SimdLevelProcessor(level) != platform.Architecture) return options;
        if (platform.Architecture == CpuArchitecture.RiscV64)
        {
            // Visual C++ does not build for RISC-V.
            if (toolchain.Kind == CCompilerKind.Msvc) return options;
            options.Add("-march=rv64gcv" + string.Concat(RiscVExtensionOrder.Where(extensions.Contains).Select(name => "_" + name)));
            if (GccRiscVVectorGroups(toolchain)) options.Add(extensions.Contains("zvl256b") ? "-mrvv-max-lmul=m2" : "-mrvv-max-lmul=m4");
            return options;
        }
        if (platform.Architecture == CpuArchitecture.Arm64)
        {
            if (toolchain.Kind == CCompilerKind.Msvc)
            {
                if (level == CSimdLevel.ArmV9A && toolchain.MsvcVersion >= 1940) options.Add("/arch:armv9.0");
                return options;
            }
            options.AddRange(ArmSimdOptions(toolchain, platform, level, extensions));
            return options;
        }
        if (platform.Architecture != CpuArchitecture.X64) return options;
        if (toolchain.Kind == CCompilerKind.Msvc)
        {
            if (level == CSimdLevel.V4) options.Add("/arch:AVX512");
            else if (level == CSimdLevel.V3) options.Add("/arch:AVX2");
            else if (level == CSimdLevel.V2 && toolchain.MsvcVersion >= 1940) options.Add("/arch:SSE4.2");
            return options;
        }

        IReadOnlyList<string> given = CpuOptions(toolchain, platform);
        void Add(params string[] features)
        {
            foreach (string feature in features)
            {
                if (!given.Contains(feature) && !options.Contains(feature)) options.Add(feature);
            }
        }
        if (level >= CSimdLevel.V2) Add("-mcx16", "-msahf", "-mpopcnt", "-msse3", "-mssse3", "-msse4.1", "-msse4.2");
        if (level >= CSimdLevel.V3) Add("-mavx", "-mavx2", "-mbmi", "-mbmi2", "-mf16c", "-mfma", "-mlzcnt", "-mmovbe", "-mxsave");
        if (level >= CSimdLevel.V4) Add("-mavx512f", "-mavx512bw", "-mavx512cd", "-mavx512dq", "-mavx512vl");
        foreach (string extension in extensions)
        {
            if (X64ExtensionOptions.TryGetValue(extension, out string? option)) Add(option);
        }
        if (level >= CSimdLevel.V3) Add("-ffp-contract=off");
        return options;
    }

    /// <summary>
    /// Why a compiler cannot build a program with the extensions of its build
    /// ("cs2x --simd-extension"), or null when it can. Visual C++ has no SVE vectors of a
    /// fixed width (and no option for SVE at all), so a program with an extension that has SVE
    /// is one for GCC or Clang: built by Visual C++ it would have nothing of what was asked for.
    /// The same holds for BFloat16 ("bf16"): its arm64_neon.h has no function for it.
    /// </summary>
    public static string? SimdRefusal(CToolchain toolchain, IReadOnlyList<string> extensions)
    {
        if (toolchain.Kind == CCompilerKind.Msvc && extensions.Contains("sve"))
        {
            return "Visual C++ cannot build a program with SVE (the SIMD extensions sve, sve2, svesha3, svesm4, sveaes, svepmull128 and svebitperm): it has no SVE vectors. Build the program with Clang (--compiler clang), or without the extension.";
        }
        if (toolchain.Kind == CCompilerKind.Msvc && extensions.Contains("bf16"))
        {
            return "Visual C++ cannot build a program with the SIMD extension bf16: it has no functions for BFloat16 numbers. Build the program with Clang (--compiler clang), or without the extension.";
        }
        return null;
    }

    /// <summary>
    /// The option of GCC and Clang for each extension of x64 ("cs2x --simd-extension"). An
    /// extension that brings another (vpclmulqdq: pclmulqdq) is in the list of the build with
    /// it, so each has its own option here and no more. Clang has -mavxvnniint8, -mavxifma
    /// and -mavxneconvert from version 16 on and -mavxvnniint16, -msha512, -msm3 and -msm4
    /// from 17 on, GCC from 13 and from 14 on; an older compiler refuses the option.
    /// </summary>
    public static IReadOnlyDictionary<string, string> X64ExtensionOptions { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["aes"] = "-maes",
        ["pclmulqdq"] = "-mpclmul",
        ["gfni"] = "-mgfni",
        ["avxvnni"] = "-mavxvnni",
        ["vpclmulqdq"] = "-mvpclmulqdq",
        ["avx512vbmi"] = "-mavx512vbmi",
        ["avx512vbmi2"] = "-mavx512vbmi2",
        ["avx512vnni"] = "-mavx512vnni",
        ["avxvnniint8"] = "-mavxvnniint8",
        ["avxvnniint16"] = "-mavxvnniint16",
        ["serialize"] = "-mserialize",
        ["sha"] = "-msha",
        ["vaes"] = "-mvaes",
        ["avx512ifma"] = "-mavx512ifma",
        ["avx512bitalg"] = "-mavx512bitalg",
        ["avx512vpopcntdq"] = "-mavx512vpopcntdq",
        ["avx512vp2intersect"] = "-mavx512vp2intersect",
        ["avx512bf16"] = "-mavx512bf16",
        ["avxifma"] = "-mavxifma",
        ["avxneconvert"] = "-mavxneconvert",
        ["sha512"] = "-msha512",
        ["sm3"] = "-msm3",
        ["sm4"] = "-msm4"
    };

    /// <summary>The extensions of RISC-V in the order -march of Clang and GCC asks for them (the 'z' names by their second letter, then by name).</summary>
    private static readonly string[] RiscVExtensionOrder = { "zba", "zbb", "zbc", "zbs", "zvl256b" };

    /// <summary>The width of the registers of SVE a program with an SVE extension is built for, as GCC and Clang are told it.</summary>
    public const string SveWidthOption = "-msve-vector-bits=128";

    /// <summary>
    /// What GCC and Clang are given for a level and the extensions of ARM64. The extensions are
    /// parts of -march, which names the version of the architecture and what the processor has
    /// on top of it; the parts and what each compiler takes are those IL2X found (Clang 15 and
    /// 22, GCC 12, Apple Clang 21):
    ///  - Clang has a name for each of +aes (with PMULL), +sha2 (SHA-1 and SHA-256), +crc and
    ///    +dotprod. GCC has the first two only as +crypto, which is both, and the dot product,
    ///    SHA-3, SM4, the sums of bytes with mixed signs, BFloat16 and half precision numbers
    ///    only for ARMv8.2, so such a GCC build is one for that architecture.
    ///  - "rdm": GCC has a name for it alone (+rdma); Clang has it only when it compiles for
    ///    ARMv8.1 (-march=armv8.1-a).
    ///  - "fcma" and "jscvt" have no name: they are there when the compiler compiles for
    ///    ARMv8.3, and "frintts" for ARMv8.5.
    ///  - An extension with SVE is +sve, +sve2 and the option of SVE2 it is, and the width of
    ///    the registers the program is built for (<see cref="SveWidthOption"/>): the program
    ///    asks the system for that width when it starts (cs2x_runtime.c).
    ///  - The level armv9-a is -march=armv9-a, with which both compilers switch SVE and SVE2
    ///    on although they are options of ARMv9.0-A: the option ends in "+nosve", or in
    ///    "+nosve2" in a build with SVE and without SVE2. What is taken away stands behind what
    ///    is added: the assembler of GCC refuses the other order. The dot product, which the
    ///    level has, is named with it (+dotprod): Clang 14 declares its functions only then
    ///    (seen with Debian's 14.0.6: -march=armv9-a alone leaves vdotq_s32 undeclared).
    ///  - The version of the architecture is never below the one of the platform
    ///    (<see cref="CpuOptions"/>: ARMv8.1 for a platform whose processors have its atomic
    ///    instructions), because this -march replaces that one.
    ///  - macOS: nothing is named for what the first processor of Apple has, which is what
    ///    Clang compiles for there: everything but the extensions i8mm, bf16, lut, faminmax,
    ///    sme2 and smef64f64, which are added to that processor by name (-mcpu=apple-m1+i8mm).
    ///    With armv9-a it is -march=armv9-a there too, with every extension by name.
    /// </summary>
    public static IReadOnlyList<string> ArmSimdOptions(CToolchain toolchain, NativePlatform platform, CSimdLevel level, IReadOnlyList<string> extensions)
    {
        bool Has(string name) => extensions.Contains(name);
        bool v9 = level == CSimdLevel.ArmV9A;

        // What came after the first processor of Apple, under the names both compilers have.
        var later = new List<string>();
        if (Has("i8mm")) later.Add("+i8mm");
        if (Has("bf16")) later.Add("+bf16");
        if (Has("lut")) later.Add("+lut");
        if (Has("faminmax")) later.Add("+faminmax");
        if (Has("sme2")) later.Add("+sme2");
        if (Has("smef64f64")) later.Add("+sme-f64f64");
        if (platform.OperatingSystem == OperatingSystemFamily.MacOS && !v9)
        {
            return later.Count == 0 ? Array.Empty<string>() : new[] { "-mcpu=apple-m1" + string.Concat(later) };
        }

        bool gcc = toolchain.Kind == CCompilerKind.Gcc;
        var parts = new List<string>();
        if (Has("aes")) parts.Add(gcc ? "+crypto" : "+aes");
        if (Has("sha")) parts.Add(gcc ? "+crypto" : "+sha2");
        if (Has("crc32")) parts.Add("+crc");
        if (Has("dp") || v9) parts.Add("+dotprod");
        if (Has("rdm") && gcc) parts.Add("+rdma");
        if (Has("sha3")) parts.Add("+sha3");
        if (Has("sm4")) parts.Add("+sm4");
        bool sve = Has("sve");
        if (sve) parts.Add("+sve");
        if (Has("sve2")) parts.Add("+sve2");
        if (Has("svesha3")) parts.Add("+sve2-sha3");
        if (Has("svesm4")) parts.Add("+sve2-sm4");
        if (Has("sveaes")) parts.Add("+sve2-aes");
        if (Has("svebitperm")) parts.Add("+sve2-bitperm");
        if (Has("fp16")) parts.Add("+fp16");
        if (Has("fp16fml")) parts.Add("+fp16fml");
        parts.AddRange(later);
        string named = string.Concat(parts.Distinct());

        var options = new List<string>();
        if (v9)
        {
            options.Add("-march=armv9-a" + named + (!sve ? "+nosve" : Has("sve2") ? "" : "+nosve2"));
        }
        else
        {
            // The architecture: the one the newest part of the build belongs to, and not less than the one of the platform.
            int platformVersion = platform.Has(CpuFeature.ArmV81Atomics) ? 1 : 0;
            int version = Has("frintts") ? 5
                : Has("fcma") || Has("jscvt") ? 3
                : gcc ? (Has("dp") || Has("sha3") || Has("sm4") || Has("svesha3") || Has("i8mm") || Has("bf16") || Has("fp16") ? 2 : 0)
                : Has("rdm") ? 1 : 0;
            if (parts.Count == 0 && version <= platformVersion) return options;
            version = Math.Max(version, platformVersion);
            options.Add("-march=armv8" + (version == 0 ? "" : "." + version.ToString(CultureInfo.InvariantCulture)) + "-a" + named);
        }
        if (sve) options.Add(SveWidthOption);
        return options;
    }

    /// <summary>
    /// The options a program with real threads needs beyond those of every program.
    ///   MSVC for ARM   /volatile:ms. A C# volatile field is read and written as a C volatile place
    ///                  there (CS2X_VOLATILE_READ and CS2X_VOLATILE_WRITE), and C# promises
    ///                  that a volatile read sees what was written before a volatile write. Visual C++
    ///                  gives volatile that meaning on x86 and x64 by default; for ARM its default is
    ///                  the ISO meaning, without it (Microsoft: "/volatile (volatile Keyword
    ///                  Interpretation)"). The thread runtime relies on the same for the few
    ///                  variables it reads without a lock.
    ///   GCC, Clang     nothing for a C# volatile field: the runtime uses their atomic built-in
    ///                  functions for it (CS2X_VOLATILE_READ and CS2X_VOLATILE_WRITE in cs2x_threads.h),
    ///                  because C's volatile does not have the C# meaning with them on any processor.
    ///                  Where the threads are POSIX threads (Linux, the hosted platforms): -pthread.
    ///                  macOS has POSIX threads in the library every program is linked with,
    ///                  and needs no option.
    /// </summary>
    public static IReadOnlyList<string> ThreadOptions(CToolchain toolchain, Platform platform, CThreadModel model)
    {
        if (model != CThreadModel.Native) return Array.Empty<string>();
        if (toolchain.Kind == CCompilerKind.Msvc && platform is NativePlatform { Architecture: CpuArchitecture.Arm64 }) return new[] { "/volatile:ms" };

        // POSIX threads: the compiler defines what the C library needs for them and links the thread library.
        // The program is compiled as standard C, where a C library declares nothing of POSIX unless it is
        // asked to, and the thread runtime sleeps with nanosleep.
        if (toolchain.Hosted != null) return new[] { "-pthread", "-D_POSIX_C_SOURCE=200809L" };

        // Linux: the same threads. What the C library declares is already asked for with the
        // macro every Linux program is compiled with (CPlatformSettings.LinuxFeatureDefine).
        if (platform is NativePlatform { OperatingSystem: OperatingSystemFamily.Linux }) return new[] { "-pthread" };
        return Array.Empty<string>();
    }

    /// <summary>
    /// The linker options that write the oldest Windows version the program runs on into the
    /// executable (its subsystem version; Windows refuses to start a program whose subsystem
    /// version is newer than itself). Nothing for other systems. Visual C++ and the Clang for the
    /// MSVC environment, the two compilers for Windows, take the option of the Microsoft linker.
    /// </summary>
    public static IReadOnlyList<string> SubsystemOptions(CToolchain toolchain, CPlatformSettings settings)
    {
        if (settings.SubsystemVersion == null) return Array.Empty<string>();
        Version version = settings.SubsystemVersion;

        string microsoft = "/SUBSYSTEM:CONSOLE," + version.Major + "." + version.Minor.ToString("00", System.Globalization.CultureInfo.InvariantCulture);
        return toolchain.Kind == CCompilerKind.Msvc ? new[] { microsoft } : new[] { "-Xlinker", microsoft };
    }

    /// <summary>
    /// The option that tells the Clang of Apple's build tools which Mac a program is for: its
    /// processor and the oldest macOS it starts on, as one target (--target=x86_64-apple-macos11.0,
    /// --target=arm64-apple-macos11.0). The compiler builds for either processor on either Mac,
    /// and writes the version into the executable, so an older macOS refuses to start the
    /// program instead of failing inside it; the headers and libraries of the SDK then offer
    /// only what that version has. It is the Windows subsystem version of macOS
    /// (<see cref="SubsystemOptions"/>), and BoehmGC is built with the same. Nothing for other systems.
    /// </summary>
    public static IReadOnlyList<string> SystemOptions(CToolchain toolchain, Platform of)
    {
        if (toolchain.Kind == CCompilerKind.Msvc || toolchain.Hosted != null) return Array.Empty<string>();
        return CToolchainLocator.AppleTarget(of) is string target ? new[] { "--target=" + target } : Array.Empty<string>();
    }

    /// <summary>The first Clang, by its major version, that is given its SLP vectorizer in a program for the vector extension of RISC-V.</summary>
    public const int ClangRiscVVectorFaultEnd = 23;

    /// <summary>What a Clang with the fault is given: its SLP vectorizer is turned off.</summary>
    public const string ClangRiscVVectorFaultOption = "-fno-slp-vectorize";

    /// <summary>
    /// True for a Clang that compiles correct C wrongly for the vector extension of RISC-V when
    /// its SLP vectorizer is on (the part of -O2 that makes vector instructions out of
    /// neighbouring scalar ones). It is the rule of <see cref="MsvcOptimizerFaults"/> for
    /// another compiler: such a compiler is not given that optimization, its programs run
    /// slower, and the generated C stays as it is. Only a program built for the level rv64gcv
    /// is built that way (<see cref="OptimizeOptions(CToolchain, Platform, CSimdLevel, int)"/>),
    /// because without the vector extension the vectorizer has nothing to make and the fault
    /// cannot show. The option comes after -O2 on the command line: Clang takes the last of
    /// the two, and -O2 after it would turn the vectorizer on again.
    ///
    /// The fault: a struct of four floats that is passed by value arrives in two registers,
    /// two floats in each. Where a function multiplies vectors by its second and fourth float,
    /// the vectorizer asks for vectors of the upper halves of those registers, and the code
    /// generator makes them by shifting vectors of 32-bit elements right by 32. That shifts by
    /// nothing, so the function computes with the first and third float in their place:
    ///
    ///     typedef struct { float e[4]; } vec;
    ///     typedef struct { float m[16]; } matrix;
    ///     vec transform(vec v, matrix m)   /* v.e[0] * row 1 + v.e[1] * row 2 + ... */
    ///
    /// gives (152, 160, 76, 80) for v = (-4, 0.5, 8, 0.25) and m = 1 to 16, where
    /// (73.75, 78.5, 83.25, 88) is right. It is Vector4.Transform of a Vector4 that is plain C
    /// in a program built for the vector extension (Tests/Simd/Geometry in the build
    /// "rvv256-forced-down" of SimdTests). The C is plain loops over arrays of four floats;
    /// nothing in it is undefined.
    ///
    /// Seen with Clang 18.1.8 (-O2 with -march=rv64gcv and with -march=rv64gcv_zvl256b; right
    /// with -fno-slp-vectorize, with -O1, and without the vector extension). Clang 23.1.6
    /// compiles the same function right. No version between them was there to test, so every
    /// Clang before 23 is taken to have the fault, and one whose version is not known too.
    /// </summary>
    public static bool ClangRiscVVectorFault(CToolchain toolchain)
    {
        return toolchain.Kind == CCompilerKind.Clang && ClangVersion(toolchain) < ClangRiscVVectorFaultEnd;
    }

    /// <summary>The major version of a Clang, from its banner ("clang version 18.1.8": 18), or 0 when the banner does not say it.</summary>
    public static int ClangVersion(CToolchain toolchain)
    {
        IReadOnlyList<int> numbers = ClangVersionNumbers(toolchain);
        return numbers.Count >= 2 ? numbers[0] : 0;
    }

    /// <summary>
    /// The version of a Clang as all the numbers its banner says, or none when the banner does not say it:
    /// "clang version 18.1.8" and "Bianbu clang version 18.1.8 (11bb1)" are 18, 1, 8, and
    /// "Apple clang version 17.0.0 (clang-1700.0.13.5)" is 17, 0, 0. What a Clang that is named with its
    /// version is compared with (<see cref="CToolchain.ToolVersion"/>).
    /// </summary>
    public static IReadOnlyList<int> ClangVersionNumbers(CToolchain toolchain)
    {
        System.Text.RegularExpressions.Match match = System.Text.RegularExpressions.Regex.Match(toolchain.Version, @"clang version (\d+(?:\.\d+)*)");
        return match.Success ? CS2X.Core.Targets.CompilerVersion.PartsOf(match.Groups[1].Value) ?? Array.Empty<int>() : Array.Empty<int>();
    }

    /// <summary>
    /// The first GCC, by its major version, that makes instructions of the vector extension of RISC-V for vector
    /// types and at -O2. An older one makes none: it does not know the option for a group of registers
    /// (<see cref="GccRiscVVectorGroups"/>), and it has no float vectors to fuse (<see cref="GccRiscVVectorFuses"/>).
    /// </summary>
    public const int GccRiscVVectorStart = 14;

    /// <summary>The first GCC that is told how many registers a vector may take (<see cref="GccRiscVVectorGroups"/>).</summary>
    public static readonly Version GccRiscVVectorGroupsStart = new(14, 3);

    /// <summary>
    /// True for a GCC that is given -mrvv-max-lmul in a program for the vector extension of
    /// RISC-V (<see cref="SimdOptions"/>): one from version 14.3 on. Without the option GCC
    /// keeps a vector in one register, and computes a vector type that is wider than a
    /// register in halves it moves through memory; with it such a type is a group of
    /// registers. A program with Vector256 and Vector512 took 22.8 s without the option and
    /// 4.5 with it for registers of 128 bits, 8.5 and 2.6 for registers of 256 (GCC 14.2.0,
    /// given the option by hand; GCC 15.2.0: 11.5 and 6.0, 7.9 and 4.5).
    ///
    /// GCC 14.1 and 14.2 are not given it, by the rule of <see cref="MsvcOptimizerFaults"/>:
    /// with it they compile correct C wrongly. Where the upper half of a vector in a group of
    /// registers is taken, they take the later registers of the group, which are that half
    /// only on a processor whose registers are exactly as wide as the build names at least
    /// (128 bits for -march=rv64gcv); on a processor with wider registers the half is in the
    /// first register, and the program reads other bits:
    ///
    ///     typedef unsigned long long wide __attribute__((vector_size(64)));
    ///     typedef unsigned long long half __attribute__((vector_size(32)));
    ///     half upper(wide bits) { return __builtin_shufflevector(bits, bits, 4, 5, 6, 7); }
    ///
    /// is "vle64.v v4; vse64.v v6" with -march=rv64gcv -mrvv-max-lmul=m4. Vector512.GetUpper
    /// gave zeros that way on a processor with registers of 256 bits (GCC 14.2.0, multi-file
    /// builds of Tests/Simd/Fixed and Tests/Simd/Portable). Their programs keep a vector in one
    /// register, and are right and slower in the wider types. The assembly of GCC 14.3, 14.4,
    /// 15.1 to 15.3, 16.1 and 16.2 moves the half down (vslidedown) for the same C, and GCC
    /// 15.2.0 ran every such build of the SIMD tests right with the option on that processor.
    /// A GCC whose version is not known is not given the option.
    /// </summary>
    public static bool GccRiscVVectorGroups(CToolchain toolchain)
    {
        return toolchain.Kind == CCompilerKind.Gcc && GccFullVersion(toolchain) is Version version && version >= GccRiscVVectorGroupsStart;
    }

    /// <summary>True for a GCC that knows -mrvv-max-lmul and is not given it because it compiles correct C wrongly with it (<see cref="GccRiscVVectorGroups"/>): GCC 14.1 and 14.2.</summary>
    public static bool GccRiscVVectorGroupsFault(CToolchain toolchain)
    {
        return toolchain.Kind == CCompilerKind.Gcc && GccFullVersion(toolchain) is Version version && version.Major >= GccRiscVVectorStart && version < GccRiscVVectorGroupsStart;
    }

    /// <summary>The first GCC, by its major version, that keeps a multiplication and an addition of float vectors apart in a program for the vector extension of RISC-V.</summary>
    public const int GccRiscVVectorFusesEnd = 17;

    /// <summary>
    /// True for a GCC that multiplies and adds float vectors in one instruction that rounds
    /// once (vfmadd.vv, vfmsub.vv and the like) in a program for the vector extension of
    /// RISC-V, although it is told not to (-ffp-contract=off, one of <see cref="CpuOptions"/>).
    /// cs2x leaves it to: the fused instruction is faster, the difference is the last digit of
    /// a float, and who needs the digits of C# there builds with Clang, which keeps the two
    /// operations. So this changes no command line. It says which compiler it is, for
    /// "cs2x toolchains" and for the tests that compare what such a program prints.
    ///
    /// What GCC does: GCC 14 to 16 describe the fused instruction to their optimizer as a
    /// product that is then added, which is two roundings, so the pass that combines
    /// instructions puts the fused instruction wherever a float vector is multiplied and the
    /// product only added to or subtracted from another:
    ///
    ///     typedef double pair __attribute__((vector_size(16)));
    ///     pair f(pair d) { return d * d - d; }
    ///
    /// is one vfmsub.vv, and gives -0.09000000000000001 for 0.1 where the two operations give
    /// -0.09, as every other compiler and .NET do. It is so for the vector types of the
    /// compiler, which are the vector types of a program, and for plain C that GCC turns into
    /// vector instructions by itself: a loop of a fixed count over floats, or the four floats
    /// of a struct. Without the vector extension GCC has no float vectors, and its scalar code
    /// keeps the two operations. Only turning that whole pass off (-fdisable-rtl-combine)
    /// prevents it, with which a loop that multiplies and adds took 14% and 18% longer.
    ///
    /// Seen with GCC 14.2.0 and 15.2.0 on a RISC-V machine (-O2 with -march=rv64gcv and with
    /// -march=rv64gcv_zvl256b). The assembly of GCC 14.1 to 14.4, 15.1 to 15.3, 16.1 and 16.2
    /// has the fused instruction for the same C; GCC 13 makes no vector instruction; the
    /// development version that becomes GCC 17 describes the instruction as a fused one and
    /// keeps the two operations.
    /// </summary>
    public static bool GccRiscVVectorFuses(CToolchain toolchain)
    {
        if (toolchain.Kind != CCompilerKind.Gcc) return false;
        int version = GccVersion(toolchain);
        return version >= GccRiscVVectorStart && version < GccRiscVVectorFusesEnd;
    }

    /// <summary>The major version of a GCC, from the line it prints, or 0 when the line does not say it (<see cref="GccFullVersion"/>).</summary>
    public static int GccVersion(CToolchain toolchain) => GccFullVersion(toolchain)?.Major ?? 0;

    /// <summary>
    /// The version of a GCC as its first two numbers, from the line it prints, or null when the line does not say
    /// it. The version is the first number with a point outside the brackets, where a distribution names its
    /// package: "gcc (Ubuntu 13.2.0-23ubuntu4) 13.2.0" is 13.2, "gcc (GCC) 16.2.1 20261105 (Red Hat 16.2.1-3)" is 16.2.
    /// </summary>
    public static Version? GccFullVersion(CToolchain toolchain)
    {
        IReadOnlyList<int> numbers = GccVersionNumbers(toolchain);
        return numbers.Count >= 2 ? new Version(numbers[0], numbers[1]) : null;
    }

    /// <summary>
    /// The version of a GCC as all the numbers the line it prints says, or none when the line does not say it, read
    /// where <see cref="GccFullVersion"/> reads its two: "gcc (Ubuntu 13.2.0-23ubuntu4) 13.2.0" is 13, 2, 0. What a
    /// GCC that is named with its version is compared with (<see cref="CToolchain.ToolVersion"/>).
    /// </summary>
    public static IReadOnlyList<int> GccVersionNumbers(CToolchain toolchain)
    {
        string line = System.Text.RegularExpressions.Regex.Replace(toolchain.Version, @"\([^)]*\)", " ");
        System.Text.RegularExpressions.Match match = System.Text.RegularExpressions.Regex.Match(line, @"(?<![\w.])(\d+\.\d+(?:\.\d+)*)");
        return match.Success ? CS2X.Core.Targets.CompilerVersion.PartsOf(match.Groups[1].Value) ?? Array.Empty<int>() : Array.Empty<int>();
    }

    /// <summary>
    /// What a compiler is given for an optimized build of a program for a platform that is built
    /// for the SIMD level "simd": <see cref="OptimizeOptions(CToolchain)"/>, and for a Clang
    /// with the fault of <see cref="ClangRiscVVectorFault"/> in a program for the vector
    /// extension of RISC-V, the option that turns its SLP vectorizer off, after -O2. With
    /// another "level" the compiler gets the options of that level
    /// (<see cref="OptimizeOptions(CToolchain, int)"/>).
    /// </summary>
    public static IReadOnlyList<string> OptimizeOptions(CToolchain toolchain, Platform of, CSimdLevel simd, int level = 2)
    {
        IReadOnlyList<string> options = OptimizeOptions(toolchain, level);
        bool vectorExtension = of is NativePlatform { Architecture: CpuArchitecture.RiscV64 } && simd == CSimdLevel.Rv64Gcv;
        if (!vectorExtension || !ClangRiscVVectorFault(toolchain)) return options;
        return options.Append(ClangRiscVVectorFaultOption).ToList();
    }

    /// <summary>
    /// What a compiler is given for an optimized build: -O2, or /O2 for Visual C++.
    ///
    /// A Visual C++ whose optimizer compiles correct C wrongly is given /O2 without the part
    /// that does, whatever platform it builds for: <see cref="MsvcOptimizerFaults"/> is the list
    /// of those versions and of what each is given. The generated C is the same either way, and
    /// BoehmGC is built with the same options as the program.
    /// </summary>
    public static IReadOnlyList<string> OptimizeOptions(CToolchain toolchain)
    {
        if (toolchain.Kind != CCompilerKind.Msvc) return new[] { "-O2" };
        return MsvcOptimizerFaults.Of(toolchain)?.OptimizeOptions ?? new[] { "/O2" };
    }

    /// <summary>
    /// What a compiler is given for a build at an optimization level
    /// (<see cref="CBuildOptions.OptimizationLevel"/>): -O0, -O1, -O2 or -O3 for GCC and Clang,
    /// and /Od, /O1 or /O2 for Visual C++, which has no level above /O2 and gets /O2 for 3.
    ///
    /// A Visual C++ that is not given all of /O2 (<see cref="MsvcOptimizerFaults"/>) is not
    /// given the same part of /O1 either. /O1 is /O2 with /Os in the place of /Ot and without
    /// /Oi, so the options of level 1 are those of level 2 changed that way: what was turned
    /// off for level 2 stays off.
    /// </summary>
    public static IReadOnlyList<string> OptimizeOptions(CToolchain toolchain, int level)
    {
        bool msvc = toolchain.Kind == CCompilerKind.Msvc;
        IReadOnlyList<string> usual = OptimizeOptions(toolchain);
        switch (level)
        {
            case 0:
                return new[] { msvc ? "/Od" : "-O0" };
            case 1:
                if (!msvc) return new[] { "-O1" };
                return usual.Where(option => option != "/Oi").Select(option => option == "/O2" ? "/O1" : option == "/Ot" ? "/Os" : option).ToArray();
            case 3:
                return msvc ? usual : new[] { "-O3" };
            default:
                return usual;
        }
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
    /// </summary>
    private static IReadOnlyList<string> SizeCompileOptions(CToolchain toolchain)
    {
        switch (toolchain.Kind)
        {
            case CCompilerKind.Msvc:
                return new[] { "/Gw" };
            case CCompilerKind.Clang when toolchain.Triple.EndsWith("-msvc", StringComparison.OrdinalIgnoreCase):
                return new[] { "-ffunction-sections", "-fdata-sections" };
            default:
                return Array.Empty<string>();
        }
    }

    private static void Append(StringBuilder log, ProcessResult result)
    {
        log.Append("> ").Append(result.CommandLine).Append('\n');
        log.Append(result.Output);
        if (result.TimedOut) log.Append("The command timed out.\n");
        else if (result.ExitCode != 0) log.Append("Exit code ").Append(result.ExitCode).Append('\n');
    }

    /// <summary>
    /// The macro that carries the least allocation between two collections of a platform to the
    /// compiler: <see cref="CPlatformSettings.PortableMinimumAllocation"/> into a program with
    /// PortableGC, and <see cref="CPlatformSettings.BoehmMinimumAllocation"/> into the build of BoehmGC.
    /// </summary>
    public const string MinimumAllocationDefine = CEmitter.MinimumAllocationDefine;

    /// <summary>
    /// True when the build named a least allocation itself ("cs2x --gc-min-allocation"): the
    /// program then has that number among its macros (CEmitResult.Defines), and the platform's is
    /// not given as well.
    /// </summary>
    private static bool NamesMinimumAllocation(CEmitResult emit)
    {
        return emit.Defines.Any(define => define.StartsWith(MinimumAllocationDefine + "=", StringComparison.Ordinal));
    }

    /// <summary>
    /// What is compiled instead of BoehmGC's extra/gc.c for a platform with a least allocation
    /// between two collections. Everything in BoehmGC that says GC_init, its declaration in gc.h
    /// included, gets the other name; a program is compiled without the macro and calls the
    /// GC_init at the end. The setting is one assignment and can be made at any time.
    /// </summary>
    private const string BoehmWithMinimumAllocation =
        "/*\n" +
        " * Written by CS2X (CBuilder.BuildBoehm): BoehmGC with a least allocation between two\n" +
        " * collections, " + MinimumAllocationDefine + " bytes. BoehmGC has no build setting for it, only\n" +
        " * GC_set_min_bytes_allocd, so its GC_init gets another name here, and the GC_init a program\n" +
        " * calls is the one below.\n" +
        " */\n" +
        "#define GC_init cs2x_boehm_GC_init\n" +
        "#include \"extra/gc.c\"\n" +
        "#undef GC_init\n" +
        "\n" +
        "GC_API void GC_CALL GC_init(void)\n" +
        "{\n" +
        "    cs2x_boehm_GC_init();\n" +
        "    GC_set_min_bytes_allocd(" + MinimumAllocationDefine + ");\n" +
        "}\n";

    /// <summary>Builds (or reuses) the BoehmGC object file for a compiler. Returns its path, or null on failure.</summary>
    private static string? BuildBoehm(string boehm, CToolchain toolchain, CPlatformSettings settings, IReadOnlyList<string> collectorDefines, IReadOnlyList<string> libraryOptions, StringBuilder log)
    {
        // The collector is built for the same platform as the program: the same CPU baseline and
        // the same Windows version macros (it includes the Windows headers; the program does not).
        // A program can also need the collector itself built another way (CEmitResult.CollectorDefines:
        // emulated threads with a stack each, real threads); those macros are part of the options,
        // so such a collector is a build of its own in the cache, next to the ordinary one.
        // A collector that becomes part of a dynamic library is compiled as the library is
        // (LibraryCompileOptions): those options are part of the cache key like every other.
        var platformOptions = new List<string>(SizeCompileOptions(toolchain));
        platformOptions.AddRange(libraryOptions);
        platformOptions.AddRange(SystemOptions(toolchain, settings.Platform));
        platformOptions.AddRange(CpuOptions(toolchain, settings.Platform));
        foreach (string define in toolchain.Defines.Concat(settings.Defines).Concat(settings.BoehmDefines).Concat(collectorDefines)) platformOptions.Add((toolchain.Kind == CCompilerKind.Msvc ? "/D" : "-D") + define);

        // A collector for real threads needs atomic operations. GCC and Clang have them built in
        // (GC_BUILTIN_ATOMIC); with Visual C++ BoehmGC takes them from the headers of libatomic_ops,
        // which are fetched next to it. Nothing of libatomic_ops is compiled or linked.
        string atomicOpsVersion = "";
        if (collectorDefines.Contains(CEmitter.CollectorThreadsDefine))
        {
            if (toolchain.Kind == CCompilerKind.Msvc)
            {
                string? atomicOps = FindAtomicOps(boehm);
                if (atomicOps == null)
                {
                    log.Append("The program has real threads, and a BoehmGC for threads needs the libatomic_ops source with Visual C++; it was not found. " +
                        "Run ThirdParty/fetch-libatomic_ops.ps1 in the CS2X repository, or set CS2X_LIBATOMIC_OPS to a libatomic_ops source tree " +
                        "(it must contain src/atomic_ops.h). GCC and Clang do not need it, and neither does a build with --thread-emulation.\n");
                    return null;
                }
                platformOptions.Add("/I" + Path.Combine(atomicOps, "src"));
                string versionFile = Path.Combine(atomicOps, "CS2X_VERSION.txt");
                if (File.Exists(versionFile)) atomicOpsVersion = "|libatomic_ops " + File.ReadAllText(versionFile).Trim();
            }
            else
            {
                platformOptions.Add("-DGC_BUILTIN_ATOMIC");
            }
        }

        // The least allocation between two collections of the platform (CPlatformSettings.
        // BoehmMinimumAllocation). BoehmGC has a function for it, GC_set_min_bytes_allocd, and
        // no build setting, and the program's C must not depend on it. So the collector is
        // compiled through a file of a few lines (BoehmWithMinimumAllocation) that gives BoehmGC's
        // GC_init another name and defines the GC_init a program calls: the one of BoehmGC, then
        // the setting.
        long? minimumAllocation = settings.BoehmMinimumAllocation;
        if (minimumAllocation != null)
        {
            platformOptions.Add((toolchain.Kind == CCompilerKind.Msvc ? "/D" : "-D") + MinimumAllocationDefine + "=" + minimumAllocation.Value.ToString(CultureInfo.InvariantCulture));
        }

        // The cache key covers the compiler binary and version, so a compiler update rebuilds the
        // collector, the options above, so platforms that differ in them each have their own, the
        // setup of the compiler (the same Visual C++ with other Windows libraries is another), and
        // which BoehmGC the source tree is, so another commit of it is never served from an object
        // of the one before.
        // A compiler that is not given its usual optimization (OptimizeOptions) has that in the
        // key as well: an object built before the rule was there is not one built by it.
        string? boehmVersion = BoehmVersion(boehm);
        IReadOnlyList<string> optimize = OptimizeOptions(toolchain);
        bool usual = optimize.Count == 1 && optimize[0] is "/O2" or "-O2";
        string identity = toolchain.CompilerPath + "|" + toolchain.Version + (platformOptions.Count > 0 ? "|" + string.Join(" ", platformOptions) : "")
            + (toolchain.Setup.Length > 0 ? "|" + toolchain.Setup : "") + atomicOpsVersion + (boehmVersion != null ? "|bdwgc " + boehmVersion : "")
            + (usual ? "" : "|" + string.Join(" ", optimize));
        string hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(identity))).Substring(0, 12).ToLowerInvariant();
        string cache = Path.Combine(Path.GetDirectoryName(boehm.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar))!, "bdwgc-build", toolchain.Name + "-" + hash);
        string extension = toolchain.Kind == CCompilerKind.Msvc ? ".obj" : ".o";
        string objectFile = Path.Combine(cache, "gc" + extension);

        lock (Gate)
        {
            if (File.Exists(objectFile)) return objectFile;
            Directory.CreateDirectory(cache);

            // Compile to a unique name and move into place, so a concurrent build never sees a partial file.
            string temporary = Path.Combine(cache, "gc-" + Guid.NewGuid().ToString("N") + extension);
            string source = Path.Combine(boehm, "extra", "gc.c");
            string include = Path.Combine(boehm, "include");

            var arguments = new List<string>();
            if (minimumAllocation != null)
            {
                // The file includes BoehmGC's as "extra/gc.c", so the source tree is on the include
                // path and its place is only ever written on the command line.
                source = Path.Combine(cache, "cs2x_boehm.c");
                File.WriteAllText(source, BoehmWithMinimumAllocation);
                arguments.Add((toolchain.Kind == CCompilerKind.Msvc ? "/I" : "-I") + boehm);
            }
            if (toolchain.Kind == CCompilerKind.Msvc)
            {
                arguments.Add("/nologo");
                arguments.AddRange(optimize);
                arguments.AddRange(new[] { "/W0", "/DGC_NOT_DLL", "/DDONT_USE_USER32_DLL", "/I" + include, "/c", source, "/Fo" + temporary });
            }
            else
            {
                arguments.AddRange(optimize); arguments.AddRange(new[] { "-w", "-DGC_NOT_DLL", "-DDONT_USE_USER32_DLL", "-I", include, "-c", source, "-o", temporary });
            }
            arguments.AddRange(platformOptions);

            ProcessResult result = toolchain.Run(arguments, cache, TimeSpan.FromMinutes(10));
            if (!result.Success || !File.Exists(temporary))
            {
                log.Append("Building BoehmGC failed.\n");
                Append(log, result);
                return null;
            }

            try
            {
                File.Move(temporary, objectFile, overwrite: true);
            }
            catch (IOException)
            {
                // Another process put its copy in place first; use that one.
                if (!File.Exists(objectFile)) throw;
                File.Delete(temporary);
            }
            File.WriteAllText(Path.Combine(cache, "README.txt"),
                $"BoehmGC object built by CS2X.\n" + (boehmVersion != null ? $"Source: bdwgc {boehmVersion}\n" : "") +
                $"Platform: {settings.Platform.FullName}\nCompiler: {toolchain.Version}\n" +
                (toolchain.Setup.Length > 0 ? $"Setup: {toolchain.Setup}\n" : "") +
                $"Path: {toolchain.CompilerPath}\nCommand: {result.CommandLine}\n");
            return objectFile;
        }
    }
}

using System.Text;
using CS2X.Core.Platforms;
using CS2X.Core.Targets;

namespace CS2X.Emitter.C.Toolchain;

// -------------------------------------------------------------------------------------------------
// A program built as a library ("cs2x --output-type library"; AGENTS.md, "Libraries")
//
// The C of a library is compiled with the options of an executable (CBuilder.Build), and then
// one of two things is made of it, into a directory of the compiler (LibraryDirectory), with
// the header of the library beside it:
//
//                 dynamic                                    static
//   Windows       App.dll, with its import library App.lib   App.lib
//   Linux         libApp.so                                  libApp.a
//   macOS         libApp.dylib                               libApp.a
//
// A dynamic library is linked like an executable, with everything it needs, BoehmGC included.
// A host sees the functions that are marked for it (CS2X_LIBRARY_EXPORT in cs2x_library.h) and
// no other name: on Windows that is what a DLL is, and GCC and Clang are told to hide every
// other name (-fvisibility=hidden), also in BoehmGC.
//
//   Visual C++    /LD, and the import library where /IMPLIB says
//   Clang         for Windows: -shared, which writes the import library next to the DLL
//   GCC, Clang    Linux: -fPIC -shared, and the name the library is looked for by when a
//                 program starts (its soname) is its file name
//                 macOS: -dynamiclib, and its name (its install name) is @rpath/<file name>, so
//                 the host says with a run path where it is; three names BoehmGC marks
//                 as visible itself are kept inside by the linker (BoehmMachHandlers)
//
// A static library is the objects of the program and of its runtime in one archive, with the
// object of BoehmGC among them. Nothing is linked, so it cannot carry what it needs of the
// system: CBuildResult.HostLinks says what the host links behind it.
//
//   Visual C++    lib.exe, which is next to cl.exe
//   Clang         for Windows: llvm-lib.exe, which is next to clang.exe
//   GCC, Clang    ar: the one the compiler names (-print-prog-name=ar), or llvm-ar next to a
//                 Clang, or the one on PATH
// -------------------------------------------------------------------------------------------------
public static partial class CBuilder
{
    /// <summary>The directory a library is written to unless the build names another: one of its compiler in the emit directory.</summary>
    public static string LibraryDirectory(CEmitResult emit, CToolchain toolchain) => Path.Combine(emit.OutputDirectory, toolchain.Name);

    /// <summary>The file name of a library of a program, by its kind and the system it is for.</summary>
    public static string LibraryFileName(string programName, LibraryKind kind, Platform platform)
    {
        OperatingSystemFamily? system = (platform as NativePlatform)?.OperatingSystem;
        if (system == OperatingSystemFamily.Windows) return programName + (kind == LibraryKind.Dynamic ? ".dll" : ".lib");
        if (kind == LibraryKind.Static) return "lib" + programName + ".a";
        return "lib" + programName + (system == OperatingSystemFamily.MacOS ? ".dylib" : ".so");
    }

    /// <summary>Why a library cannot be built this way, or null when it can.</summary>
    public static string? LibraryRefusal(CEmitResult emit, CToolchain toolchain, CBuildOptions options)
    {
        if (options.LlvmJit) return "A program as LLVM IR (--llvm-jit) is an executable that loads the program: it cannot be built as a library.";
        // The C of a library for a hosted platform is built with the program of a host, as a program (CBuildOptions.HostSources).
        if (toolchain.Hosted != null && emit.PlatformSettings.Platform is HostedPlatform && options.HostSources.Count > 0) return null;
        if (toolchain.Hosted != null || emit.PlatformSettings.Platform is not NativePlatform)
        {
            return $"No library is built for platform '{emit.PlatformSettings.Platform.FullName}': a hosted platform has the C of a library alone (--output-type library-source), " +
                "which is compiled and linked with the program of the host.";
        }
        return null;
    }

    /// <summary>
    /// What the C of a dynamic library is compiled with besides the options of an executable, and
    /// BoehmGC with it: on Linux and macOS code that runs at any address, and every name hidden
    /// that is not marked for the host. Nothing on Windows, where both are what a DLL is, and
    /// nothing for a static library and an executable.
    /// </summary>
    public static IReadOnlyList<string> LibraryCompileOptions(CToolchain toolchain, CEmitResult emit)
    {
        if (emit.Library != LibraryKind.Dynamic || toolchain.Kind == CCompilerKind.Msvc) return Array.Empty<string>();
        if (emit.PlatformSettings.Platform is not NativePlatform { OperatingSystem: OperatingSystemFamily.Linux or OperatingSystemFamily.MacOS }) return Array.Empty<string>();
        return new[] { "-fPIC", "-fvisibility=hidden" };
    }

    /// <summary>
    /// What the program of a host links behind a static library, in the order a linker wants it.
    /// Windows: nothing, since an object of Visual C++ and of Clang names the libraries of
    /// Windows it needs. Linux: the math library, and in front of it the threads of the system
    /// in a program that has them. macOS: nothing, since its system library has both.
    /// </summary>
    public static IReadOnlyList<string> HostLinksOf(CEmitResult emit)
    {
        if (emit.PlatformSettings.Platform is not NativePlatform { OperatingSystem: OperatingSystemFamily.Linux }) return Array.Empty<string>();
        return emit.ThreadModel == CThreadModel.Native ? new[] { "-pthread", "-lm" } : new[] { "-lm" };
    }

    /// <summary>
    /// Builds the library. <paramref name="arguments"/> are the options the C is compiled with,
    /// up to the files: what Build has put together for an executable of the same program.
    /// </summary>
    private static CBuildResult BuildLibrary(CEmitResult emit, CToolchain toolchain, CBuildOptions options, List<string> arguments, string? collector, StringBuilder log)
    {
        LibraryKind kind = emit.Library!.Value;
        CPlatformSettings settings = emit.PlatformSettings;
        var platform = (NativePlatform)settings.Platform;
        bool msvc = toolchain.Kind == CCompilerKind.Msvc;
        bool windows = platform.OperatingSystem == OperatingSystemFamily.Windows;

        string directory = options.LibraryDirectory ?? LibraryDirectory(emit, toolchain);
        string objects = Path.Combine(emit.OutputDirectory, "obj-" + toolchain.Name);
        Directory.CreateDirectory(directory);
        Directory.CreateDirectory(objects);
        string fileName = LibraryFileName(emit.ProgramName, kind, platform);
        string library = Path.Combine(directory, fileName);
        string? import = windows && kind == LibraryKind.Dynamic ? Path.Combine(directory, emit.ProgramName + ".lib") : null;

        // Nothing of an earlier build stands in for what this one does not write.
        if (File.Exists(library)) File.Delete(library);

        bool built = kind == LibraryKind.Dynamic
            ? LinkDynamicLibrary(emit, toolchain, options, arguments, collector, objects, library, import, log)
            : ArchiveStaticLibrary(emit, toolchain, options, arguments, collector, objects, library, log);
        if (!built) return new CBuildResult(false, null, log.ToString());
        if (!File.Exists(library))
        {
            log.Append("The compiler reported success but produced no library.\n");
            return new CBuildResult(false, null, log.ToString());
        }
        if (import != null && !File.Exists(import))
        {
            log.Append($"The library was built without its import library '{import}', which a host is linked with.\n");
            return new CBuildResult(false, null, log.ToString());
        }

        // What the linker writes beside an import library and no host needs.
        if (import != null && File.Exists(Path.ChangeExtension(import, ".exp"))) File.Delete(Path.ChangeExtension(import, ".exp"));

        string? header = null;
        if (emit.LibraryHeader != null)
        {
            header = Path.Combine(directory, Path.GetFileName(emit.LibraryHeader));
            File.Copy(emit.LibraryHeader, header, overwrite: true);
        }

        return new CBuildResult(true, library, log.ToString())
        {
            IsLibrary = true,
            LibraryHeader = header,
            ImportLibrary = import,
            HostLinks = kind == LibraryKind.Static ? HostLinksOf(emit) : Array.Empty<string>(),
            CannotRun = "A library is run by the program of a host, which calls CS2X_Main."
        };
    }

    private static bool LinkDynamicLibrary(
        CEmitResult emit, CToolchain toolchain, CBuildOptions options, List<string> arguments, string? collector, string objects, string library, string? import, StringBuilder log)
    {
        CPlatformSettings settings = emit.PlatformSettings;
        var platform = (NativePlatform)settings.Platform;
        string fileName = Path.GetFileName(library);
        if (toolchain.Kind == CCompilerKind.Msvc)
        {
            arguments.Add("/LD");
            arguments.AddRange(SourceArguments(emit, toolchain));
            if (collector != null) arguments.Add(collector);
            arguments.Add("/Fe" + library);
            arguments.Add("/Fo" + objects + Path.DirectorySeparatorChar);
            if (!options.Optimize) arguments.Add("/Fd" + Path.Combine(objects, emit.ProgramName + ".pdb"));

            // Everything after /link goes to the linker, so this comes last.
            arguments.Add("/link");
            arguments.Add("/IMPLIB:" + import);
            arguments.AddRange(SubsystemOptions(toolchain, settings));
        }
        else
        {
            arguments.Add(platform.OperatingSystem == OperatingSystemFamily.MacOS ? "-dynamiclib" : "-shared");
            arguments.AddRange(SourceArguments(emit, toolchain));
            if (collector != null) arguments.Add(collector);
            arguments.Add("-o");
            arguments.Add(library);
            switch (platform.OperatingSystem)
            {
                case OperatingSystemFamily.Linux:
                    arguments.Add("-Wl,-soname," + fileName);
                    arguments.Add("-lm");
                    break;
                case OperatingSystemFamily.MacOS:
                    arguments.Add("-install_name");
                    arguments.Add("@rpath/" + fileName);
                    // Hiding the names when the C is compiled is not enough for BoehmGC here: it marks three
                    // functions for the Mach exception server of macOS as visible whatever it is compiled
                    // with (os_dep.c), for a mode of the collector that CS2X never turns on. The linker is
                    // told to keep them inside. Every other name is seen or not as its C says, so a
                    // function that native code of the project marks with CS2X_LIBRARY_EXPORT is seen.
                    if (collector != null)
                    {
                        foreach (string name in BoehmMachHandlers) arguments.Add("-Wl,-unexported_symbol,_" + name);
                    }
                    break;
            }
        }

        ProcessResult result = toolchain.Run(arguments, emit.OutputDirectory, TimeSpan.FromMinutes(10));
        Append(log, result);
        return result.Success;
    }

    /// <summary>The functions BoehmGC has for the Mach exception server of macOS, which it marks as visible itself (os_dep.c).</summary>
    private static readonly string[] BoehmMachHandlers = { "catch_exception_raise", "catch_exception_raise_state", "catch_exception_raise_state_identity" };

    private static bool ArchiveStaticLibrary(
        CEmitResult emit, CToolchain toolchain, CBuildOptions options, List<string> arguments, string? collector, string objects, string library, StringBuilder log)
    {
        bool msvc = toolchain.Kind == CCompilerKind.Msvc;
        string? archiver = FindArchiver(toolchain, out bool microsoft, out string missing);
        if (archiver == null)
        {
            log.Append(missing).Append('\n');
            return false;
        }

        // Each file of C becomes an object of its name in the directory of objects.
        var files = new List<string>();
        foreach (string source in emit.SourceFiles) files.Add(Path.Combine(objects, Path.GetFileNameWithoutExtension(source) + (msvc ? ".obj" : ".o")));
        foreach (string file in files)
        {
            if (File.Exists(file)) File.Delete(file);
        }

        ProcessResult compiled;
        if (msvc)
        {
            // The debug information goes into the objects: a host has no other file of the library to find it in.
            int separate = arguments.IndexOf("/Zi");
            if (separate >= 0) arguments[separate] = "/Z7";
            arguments.Add("/c");
            arguments.AddRange(SourceArguments(emit, toolchain));
            arguments.Add("/Fo" + objects + Path.DirectorySeparatorChar);
            compiled = toolchain.Run(arguments, emit.OutputDirectory, TimeSpan.FromMinutes(10));
        }
        else
        {
            // GCC and Clang write the object of each file into the directory they run in, so they run in that of the objects.
            arguments.Add("-c");
            arguments.AddRange(ResponseFile(objects, "sources.rsp", emit.SourceFiles));
            compiled = toolchain.Run(arguments, objects, TimeSpan.FromMinutes(10));
        }
        Append(log, compiled);
        if (!compiled.Success) return false;
        if (files.FirstOrDefault(file => !File.Exists(file)) is string absent)
        {
            log.Append($"The compiler reported success but did not write '{absent}'.\n");
            return false;
        }

        if (collector != null) files.Add(collector);
        var archive = new List<string>();
        if (microsoft)
        {
            archive.Add("/NOLOGO");
            archive.Add("/OUT:" + library);
        }
        else
        {
            archive.Add("rcs");
            archive.Add(library);
        }
        archive.AddRange(microsoft || OperatingSystem.IsWindows() ? ResponseFile(objects, "objects.rsp", files) : files);

        ProcessResult archived = ProcessRunner.Run(archiver, archive, objects, toolchain.Environment, TimeSpan.FromMinutes(10));
        Append(log, archived);
        return archived.Success;
    }

    /// <summary>
    /// Files as the arguments of a tool: themselves, or for more than one a response file that
    /// lists them by their full paths, with forward slashes, since GCC and Clang read a
    /// backslash in a response file as an escape character.
    /// </summary>
    private static IReadOnlyList<string> ResponseFile(string directory, string name, IReadOnlyList<string> files)
    {
        if (files.Count <= 1) return files;
        File.WriteAllLines(Path.Combine(directory, name), files.Select(file => "\"" + Path.GetFullPath(file).Replace('\\', '/') + "\""), new UTF8Encoding(false));
        return new[] { "@" + name };
    }

    /// <summary>
    /// The program that makes a static library of objects of this compiler, or null with what is
    /// missing. <paramref name="microsoft"/> is true for one that takes the arguments of
    /// Microsoft's lib.exe, and false for one that takes those of ar.
    /// </summary>
    public static string? FindArchiver(CToolchain toolchain, out bool microsoft, out string missing)
    {
        missing = "";
        microsoft = false;
        string? directory = Path.GetDirectoryName(toolchain.CompilerPath);
        string executable = OperatingSystem.IsWindows() ? ".exe" : "";
        string? Beside(string name) => directory != null && File.Exists(Path.Combine(directory, name + executable)) ? Path.Combine(directory, name + executable) : null;

        if (toolchain.Kind == CCompilerKind.Msvc)
        {
            microsoft = true;
            if (Beside("lib") is string lib) return lib;
            missing = $"A static library of Visual C++ is made by lib.exe, which was not found next to '{toolchain.CompilerPath}'.";
            return null;
        }

        if (toolchain.Kind == CCompilerKind.Clang && toolchain.Triple.EndsWith("-msvc", StringComparison.OrdinalIgnoreCase))
        {
            microsoft = true;
            if (Beside("llvm-lib") is string lib) return lib;
            missing = $"A static library of Clang for Windows is made by llvm-lib.exe, which was not found next to '{toolchain.CompilerPath}'.";
            return null;
        }

        // GCC names the ar of its own tools, which for a compiler that builds for another processor is not the one on PATH.
        if (toolchain.Kind == CCompilerKind.Gcc)
        {
            ProcessResult asked = toolchain.Run(new[] { "-print-prog-name=ar" }, null, TimeSpan.FromSeconds(60));
            string named = asked.Success ? asked.StandardOutput.Trim() : "";
            if (named.Length > 0 && Path.IsPathRooted(named) && File.Exists(named)) return named;
        }
        else
        {
            // A Clang with LLVM's own tools beside it: also beside the file a link of that name leads to.
            if (Beside("llvm-ar") is string own) return own;
            string? target = File.Exists(toolchain.CompilerPath) ? new FileInfo(toolchain.CompilerPath).ResolveLinkTarget(returnFinalTarget: true)?.FullName : null;
            if (target != null && Path.GetDirectoryName(target) is string real && File.Exists(Path.Combine(real, "llvm-ar" + executable))) return Path.Combine(real, "llvm-ar" + executable);
        }

        foreach (string folder in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            string candidate = Path.Combine(folder, "ar" + executable);
            if (File.Exists(candidate)) return candidate;
        }
        missing = $"A static library is made by ar, which '{toolchain.CompilerPath}' did not name and which is not on PATH.";
        return null;
    }
}

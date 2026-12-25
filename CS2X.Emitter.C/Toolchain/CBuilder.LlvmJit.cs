using System.Globalization;
using System.Text;
using CS2X.Core.Platforms;
using CS2X.Core.Tools;

namespace CS2X.Emitter.C.Toolchain;

/// <summary>
/// A build with "cs2x --llvm-jit" (<see cref="CBuildOptions.LlvmJit"/>): the program is not
/// compiled to machine code where it is built. Clang writes the generated C, unchanged, as LLVM
/// IR, and the program compiles itself for the processor it is started on, once, and keeps the
/// result in a cache of that machine. What is built:
///
///   &lt;program&gt;.bc    the whole program as LLVM IR in its binary form (bitcode), optimized at
///                   the level of the build but for vector instructions, which are made where
///                   the program runs, for the processor it runs on
///   &lt;program&gt;.exe   the launcher (Native/cs2x_llvm_jit.c, which explains what it does)
///   LLVM-C.dll      the LLVM library of the Clang that wrote the bitcode, copied as it is
///
/// The three belong together. The option is for Clang only: the bitcode and the library are
/// of one LLVM. It is for Windows x64 so far, where Microsoft's Clang comes with the library.
/// The launcher knows nothing of CS2X, so a program of the Micro runtime is built the same way.
/// </summary>
public static partial class CBuilder
{
    /// <summary>The name of the option, for messages.</summary>
    public const string LlvmJitOption = "--llvm-jit";

    /// <summary>The LLVM library a launcher loads, by its file name.</summary>
    public const string LlvmLibraryName = "LLVM-C.dll";

    /// <summary>The vector steps of the optimizer, left out where the bitcode is written: the launcher runs them for the processor of the machine.</summary>
    public static readonly IReadOnlyList<string> LlvmJitCompileOptions = new[] { "-fno-vectorize", "-fno-slp-vectorize" };

    private const string LlvmJitSource = "cs2x_llvm_jit.c";

    /// <summary>Why a build with <see cref="CBuildOptions.LlvmJit"/> cannot be made with a compiler for a program; null when it can.</summary>
    public static string? LlvmJitRefusal(CEmitResult emit, CToolchain toolchain)
    {
        Platform platform = emit.PlatformSettings.Platform;
        if (toolchain.Kind != CCompilerKind.Clang || toolchain.Hosted != null)
        {
            return $"Option '{LlvmJitOption}' is for Clang, which writes a program as LLVM IR: build with --compiler clang, or leave the option out.";
        }
        if (platform is not NativePlatform { OperatingSystem: OperatingSystemFamily.Windows, Architecture: CpuArchitecture.X64 } || !IsWindows)
        {
            return $"Option '{LlvmJitOption}' is not for platform '{platform.FullName}': it is for Windows x64 platforms so far, built on Windows.";
        }
        if (string.Equals(emit.GarbageCollector, CEmitter.BoehmCollector, StringComparison.OrdinalIgnoreCase))
        {
            return $"Option '{LlvmJitOption}' is not for BoehmGC (--gc boehm), which is a library of machine code: build with PortableGC, which is the default.";
        }
        if (LlvmLibrary(toolchain) == null)
        {
            return $"Option '{LlvmJitOption}' needs the LLVM library of the Clang it builds with ({LlvmLibraryName} and its import library), which was not found next to {toolchain.CompilerPath}.";
        }
        return null;
    }

    /// <summary>The LLVM library next to a Clang, and the library a program is linked with to load it; null when one is missing.</summary>
    private static (string Library, string Import)? LlvmLibrary(CToolchain toolchain)
    {
        string? bin = Path.GetDirectoryName(toolchain.CompilerPath);
        if (bin == null) return null;
        string library = Path.Combine(bin, LlvmLibraryName);
        string import = Path.GetFullPath(Path.Combine(bin, "..", "lib", "LLVM-C.lib"));
        return File.Exists(library) && File.Exists(import) ? (library, import) : null;
    }

    private static readonly object LlvmLibraryCopy = new();

    /// <summary>
    /// The library next to the program, copied when it is not there as it is. Several builds
    /// into one folder share the copy: it is written under another name and then renamed.
    /// </summary>
    private static void ShipLlvmLibrary(string library, string shipped)
    {
        lock (LlvmLibraryCopy)
        {
            var original = new FileInfo(library);
            var copy = new FileInfo(shipped);
            if (copy.Exists && copy.Length == original.Length && copy.LastWriteTimeUtc == original.LastWriteTimeUtc) return;
            string temporary = shipped + "." + Environment.ProcessId.ToString(CultureInfo.InvariantCulture) + ".tmp";
            File.Copy(library, temporary, overwrite: true);
            try
            {
                File.Move(temporary, shipped, overwrite: true);
            }
            catch (IOException) when (File.Exists(shipped))
            {
                // Another build put it there, and a program is running with it.
                File.Delete(temporary);
            }
        }
    }

    /// <summary>
    /// Builds the three files. "compile" holds the options the C of the program is compiled
    /// with, as for a build without the option; what a linker is given is not among them.
    /// </summary>
    private static CBuildResult BuildLlvmJit(CEmitResult emit, CToolchain toolchain, CBuildOptions options, CPlatformSettings settings, List<string> compile, string executable, StringBuilder log)
    {
        (string library, string import) = LlvmLibrary(toolchain)!.Value;
        string directory = Path.GetDirectoryName(executable)!;
        string bitcode = Path.ChangeExtension(executable, ".bc");
        string objects = Path.Combine(emit.OutputDirectory, "obj-" + toolchain.Name + "-jit");
        Directory.CreateDirectory(objects);
        if (options.Optimize) compile.AddRange(LlvmJitCompileOptions);
        compile.Add("-c");
        compile.Add("-emit-llvm");

        string source = Path.Combine(objects, LlvmJitSource);
        using (Stream resource = typeof(CBuilder).Assembly.GetManifestResourceStream(LlvmJitSource)!)
        using (FileStream file = File.Create(source))
        {
            resource.CopyTo(file);
        }

        // The library first: the tool that joins bitcode files runs next to it.
        ShipLlvmLibrary(library, Path.Combine(directory, LlvmLibraryName));

        if (emit.SourceFiles.Count == 1)
        {
            ProcessResult compiled = toolchain.Run(compile.Concat(new[] { emit.SourceFiles[0], "-o", bitcode }), emit.OutputDirectory, TimeSpan.FromMinutes(10));
            Append(log, compiled);
            if (!compiled.Success || !File.Exists(bitcode)) return new CBuildResult(false, null, log.ToString());
        }
        else
        {
            // Each C file to bitcode of its own, then all of them into one.
            var parts = new string[emit.SourceFiles.Count];
            var results = new ProcessResult[emit.SourceFiles.Count];
            Parallel.For(0, parts.Length, index =>
            {
                parts[index] = Path.Combine(objects, index.ToString(CultureInfo.InvariantCulture) + "-" + Path.GetFileNameWithoutExtension(emit.SourceFiles[index]) + ".bc");
                results[index] = toolchain.Run(compile.Concat(new[] { emit.SourceFiles[index], "-o", parts[index] }), emit.OutputDirectory, TimeSpan.FromMinutes(10));
            });
            foreach (ProcessResult each in results.Where(each => !each.Success)) Append(log, each);
            if (results.Any(each => !each.Success)) return new CBuildResult(false, null, log.ToString());

            string tool = Path.Combine(directory, Path.GetFileNameWithoutExtension(executable) + "-join.exe");
            ProcessResult built = toolchain.Run(new[] { "-O2", "-D_CRT_SECURE_NO_WARNINGS", "-DCS2X_JIT_LINK", source, "-o", tool, import }, objects, TimeSpan.FromMinutes(10));
            Append(log, built);
            if (!built.Success) return new CBuildResult(false, null, log.ToString());
            string list = Path.Combine(objects, "bitcode.txt");
            File.WriteAllLines(list, parts);
            ProcessResult joined = ProcessRunner.Run(tool, new[] { bitcode, list }, objects, null, TimeSpan.FromMinutes(10));
            Append(log, joined);
            File.Delete(tool);
            if (!joined.Success || !File.Exists(bitcode)) return new CBuildResult(false, null, log.ToString());
        }

        var launcher = new List<string> { "-O2", "-D_CRT_SECURE_NO_WARNINGS", "-DCS2X_JIT_LEVEL=" + (options.Optimize ? options.OptimizationLevel : 0).ToString(CultureInfo.InvariantCulture) };
        launcher.AddRange(SubsystemOptions(toolchain, settings));
        launcher.AddRange(new[] { source, "-o", executable, import });
        ProcessResult linked = toolchain.Run(launcher, objects, TimeSpan.FromMinutes(10));
        Append(log, linked);
        bool success = linked.Success && File.Exists(executable);
        return new CBuildResult(success, success ? executable : null, log.ToString()) { RunCommand = success ? new[] { executable } : Array.Empty<string>() };
    }
}

using System.Globalization;
using CS2X.Core.Targets;

namespace CS2X.Emitter.Metal;

/// <summary>
/// Apple's compiler of the Metal Shading Language on this machine, and how it is found.
/// Nothing is installed, copied or changed: the compiler is run where it is.
///
/// It is two programs. "metal" compiles a source to Apple's intermediate form (a file ".air"),
/// and "metallib" makes a library of that, which is what a program gives Metal
/// (MTLDevice.makeLibrary(data:)) and what the file of a shader holds for each stage.
///
///   CS2X_METAL  The "metal" program or its folder, which has "metallib" too. What is named is
///               used or nothing is.
///   xcrun       On a Mac, the tools the Mac has selected (xcode-select): "xcrun -sdk macosx
///               metal". They are part of Xcode; since Xcode 26 the Metal Toolchain is a
///               component of its own that Xcode downloads
///               ("xcodebuild -downloadComponent MetalToolchain").
///   PATH        Anywhere else: a "metal" and a "metallib" on PATH, which Apple's Metal
///               Developer Tools for Windows are.
/// </summary>
public sealed class MetalToolchain
{
    public const string MetalVariable = "CS2X_METAL";

    private MetalToolchain(string program, string libraryProgram, IReadOnlyList<string> metal, IReadOnlyList<string> metallib, string description)
    {
        Program = program;
        LibraryProgram = libraryProgram;
        MetalPrefix = metal;
        MetallibPrefix = metallib;
        Description = description;
    }

    /// <summary>The program that is started for "metal": the compiler itself, or xcrun.</summary>
    public string Program { get; }

    /// <summary>The program that is started for "metallib".</summary>
    public string LibraryProgram { get; }

    /// <summary>What stands in front of the arguments of the compiler: nothing, or what xcrun is told.</summary>
    public IReadOnlyList<string> MetalPrefix { get; }

    public IReadOnlyList<string> MetallibPrefix { get; }

    /// <summary>How the compiler was found, for "cs2x toolchains".</summary>
    public string Description { get; }

    private static string? Setting(string name)
    {
        string? value = Environment.GetEnvironmentVariable(name);
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim().Trim('"');
    }

    /// <summary>The compiler of this machine, or null.</summary>
    public static MetalToolchain? Find()
    {
        string ending = OperatingSystem.IsWindows() ? ".exe" : "";
        if (Setting(MetalVariable) is string named)
        {
            // What is named is used or nothing is: a wrong name does not fall back to another compiler.
            string? metal = File.Exists(named) ? Path.GetFullPath(named) : File.Exists(Path.Combine(named, "metal" + ending)) ? Path.GetFullPath(Path.Combine(named, "metal" + ending)) : null;
            return metal == null ? null : Beside(metal, ending, MetalVariable);
        }

        if (OperatingSystem.IsMacOS())
        {
            const string xcrun = "/usr/bin/xcrun";
            if (!File.Exists(xcrun)) return null;

            // xcrun finds a tool of the selected Xcode, or says that there is none: an Xcode without the Metal Toolchain has no "metal".
            try
            {
                ProcessResult found = ProcessRunner.Run(xcrun, new[] { "-sdk", "macosx", "-f", "metal" }, null, null, TimeSpan.FromSeconds(60));
                if (!found.Success || found.StandardOutput.Trim().Length == 0) return null;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or System.ComponentModel.Win32Exception)
            {
                return null;
            }
            return new MetalToolchain(xcrun, xcrun, new[] { "-sdk", "macosx", "metal" }, new[] { "-sdk", "macosx", "metallib" }, "xcrun -sdk macosx metal");
        }

        foreach (string folder in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            try
            {
                string file = Path.Combine(folder.Trim().Trim('"'), "metal" + ending);
                if (File.Exists(file) && Beside(file, ending, "PATH") is MetalToolchain toolchain) return toolchain;
            }
            catch (ArgumentException)
            {
            }
        }
        return null;
    }

    /// <summary>A compiler that is a file, with the "metallib" in its folder; null without that one.</summary>
    private static MetalToolchain? Beside(string metal, string ending, string source)
    {
        string library = Path.Combine(Path.GetDirectoryName(metal)!, "metallib" + ending);
        if (!File.Exists(library)) return null;
        return new MetalToolchain(metal, library, Array.Empty<string>(), Array.Empty<string>(), $"{metal} ({source})");
    }

    /// <summary>What to do about a compiler that was not found.</summary>
    public static string Missing
    {
        get
        {
            string how = OperatingSystem.IsMacOS()
                ? "It is part of Xcode, and since Xcode 26 a component Xcode downloads: run 'xcodebuild -downloadComponent MetalToolchain', or select an Xcode that has it (xcode-select)."
                : "It is part of Xcode on a Mac; on Windows, Apple's Metal Developer Tools for Windows have it. Put their 'metal' and 'metallib' on PATH.";
            return $"The compiler of the Metal Shading Language ('metal', with 'metallib') was not found. {how} Or set {MetalVariable} to the 'metal' program or its folder. " +
                "With --output-type source the sources are written and no compiler is run.";
        }
    }

    /// <summary>
    /// The command line with which "metal" compiles the source of a stage: by the version of
    /// the language ("-std=macos-metal2.3"), for the macOS that has the Metal the shader is
    /// for ("-mmacosx-version-min=11.0"), to Apple's intermediate form ("-c").
    /// </summary>
    public IReadOnlyList<string> CompileArguments(MetalVersion version, string macOS, string sourceFile, string outputFile, bool debug)
    {
        var arguments = new List<string>(MetalPrefix) { "-std=" + version.CompilerStandard, "-mmacosx-version-min=" + macOS };

        // With the source and the names of everything in the library, for the debugger of Xcode.
        if (debug) arguments.AddRange(new[] { "-gline-tables-only", "-frecord-sources" });
        arguments.AddRange(new[] { "-c", Path.GetFullPath(sourceFile), "-o", Path.GetFullPath(outputFile) });
        return arguments;
    }

    /// <summary>The command line with which "metallib" makes the library of a compiled stage.</summary>
    public IReadOnlyList<string> LibraryArguments(string compiledFile, string outputFile)
    {
        return new List<string>(MetallibPrefix) { Path.GetFullPath(compiledFile), "-o", Path.GetFullPath(outputFile) };
    }

    public ProcessResult Compile(MetalVersion version, string macOS, string sourceFile, string outputFile, bool debug)
    {
        return ProcessRunner.Run(Program, CompileArguments(version, macOS, sourceFile, outputFile, debug), Path.GetDirectoryName(Path.GetFullPath(sourceFile)), null, TimeSpan.FromMinutes(5));
    }

    public ProcessResult Link(string compiledFile, string outputFile)
    {
        return ProcessRunner.Run(LibraryProgram, LibraryArguments(compiledFile, outputFile), Path.GetDirectoryName(Path.GetFullPath(compiledFile)), null, TimeSpan.FromMinutes(5));
    }

    /// <summary>The oldest macOS that has the Metal of a row of the table: what a shader for it is compiled for.</summary>
    public static string MacOSOf(GraphicsApi api)
    {
        foreach (MetalVersion version in MetalVersion.All)
        {
            if (version.Major == api.Major && version.Minor == api.Minor) return version.FirstMacOS.ToString();
        }
        return MetalVersion.Default.FirstMacOS.ToString();
    }

    /// <summary>The version the compiler names itself with, or null.</summary>
    public string? Version()
    {
        try
        {
            var arguments = new List<string>(MetalPrefix) { "--version" };
            ProcessResult result = ProcessRunner.Run(Program, arguments, null, null, TimeSpan.FromSeconds(60));
            if (!result.Success) return null;
            foreach (string line in result.Output.Split('\n'))
            {
                string text = line.Trim();
                if (text.Length > 0) return text;
            }
            return null;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or System.ComponentModel.Win32Exception)
        {
            return null;
        }
    }
}

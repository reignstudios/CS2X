using System.Globalization;
using CS2X.Shaders;

namespace CS2X.Emitter.GLSL;

/// <summary>
/// The compilers of GLSL on this machine, and how each is found. Nothing is installed, copied
/// or changed: a compiler is run where it is.
///
///   glslc    Compiles GLSL to SPIR-V, for Vulkan. The Vulkan SDK has it: CS2X_GLSLC (the file
///            or its folder), else the Vulkan SDK (VULKAN_SDK, which its installer sets), else PATH.
///   glslang  The reference compiler of GLSL, which reads a source by the specification of its
///            version and nothing more. A shader for OpenGL is compiled by the driver of the
///            graphics hardware when a program runs, so nothing compiles it in a build; where
///            glslang is found, a build has it read every stage, and the two stages of a
///            shader together, so that what a driver would refuse is refused in the build. The
///            Vulkan SDK has it ("glslang", in older ones "glslangValidator"): CS2X_GLSLANG,
///            else the Vulkan SDK, else PATH.
/// </summary>
public static class GlslToolchain
{
    public const string GlslcVariable = "CS2X_GLSLC";
    public const string GlslangVariable = "CS2X_GLSLANG";

    /// <summary>The variable the installer of the Vulkan SDK sets to the folder of that SDK.</summary>
    public const string VulkanSdkVariable = "VULKAN_SDK";

    /// <summary>glslc, or null.</summary>
    public static string? FindGlslc() => Find(GlslcVariable, "glslc");

    /// <summary>The reference compiler of GLSL, or null.</summary>
    public static string? FindGlslang() => Find(GlslangVariable, "glslang", "glslangValidator");

    private static string? Find(string variable, params string[] names)
    {
        string ending = OperatingSystem.IsWindows() ? ".exe" : "";
        if (Setting(variable) is string named)
        {
            // What is named is used or nothing is: a wrong name does not fall back to another compiler.
            if (File.Exists(named)) return Path.GetFullPath(named);
            foreach (string name in names)
            {
                string inFolder = Path.Combine(named, name + ending);
                if (File.Exists(inFolder)) return Path.GetFullPath(inFolder);
            }
            return null;
        }

        foreach (string sdk in VulkanSdkFolders())
        {
            // The SDK has its programs in "Bin" on Windows and in "bin" everywhere else.
            foreach (string bin in new[] { "Bin", "bin" })
            {
                foreach (string name in names)
                {
                    string file = Path.Combine(sdk, bin, name + ending);
                    if (File.Exists(file)) return file;
                }
            }
        }

        foreach (string folder in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            foreach (string name in names)
            {
                try
                {
                    string file = Path.Combine(folder.Trim().Trim('"'), name + ending);
                    if (File.Exists(file)) return file;
                }
                catch (ArgumentException)
                {
                }
            }
        }
        return null;
    }

    private static IEnumerable<string> VulkanSdkFolders()
    {
        if (Setting(VulkanSdkVariable) is string installed) yield return installed;

        // The installer sets VULKAN_SDK for the machine; a process started before it ran does not have it yet.
        string? machine = null;
        try
        {
            if (OperatingSystem.IsWindows()) machine = Environment.GetEnvironmentVariable(VulkanSdkVariable, EnvironmentVariableTarget.Machine);
        }
        catch (System.Security.SecurityException)
        {
        }
        if (!string.IsNullOrWhiteSpace(machine)) yield return machine!;
    }

    private static string? Setting(string name)
    {
        string? value = Environment.GetEnvironmentVariable(name);
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim().Trim('"');
    }

    /// <summary>What to do about a glslc that was not found.</summary>
    public static string MissingGlslc =>
        $"glslc was not found: it compiles GLSL to SPIR-V for Vulkan and is part of the Vulkan SDK. Install the Vulkan SDK (its installer sets {VulkanSdkVariable}), put glslc on PATH, or set {GlslcVariable} to glslc or its folder.";

    private static string StageName(ShaderStage stage) => stage switch
    {
        ShaderStage.Vertex => "vertex",
        ShaderStage.Pixel => "fragment",
        ShaderStage.Geometry => "geometry",
        ShaderStage.Hull => "tesscontrol",
        ShaderStage.Domain => "tesseval",
        ShaderStage.Mesh => "mesh",
        ShaderStage.Amplification => "task",
        ShaderStage.RayGeneration => "rgen",
        ShaderStage.Intersection => "rint",
        ShaderStage.AnyHit => "rahit",
        ShaderStage.ClosestHit => "rchit",
        ShaderStage.Miss => "rmiss",
        ShaderStage.Callable => "rcall",
        _ => "compute"
    };

    /// <summary>
    /// The command line with which glslc compiles the source of a stage to SPIR-V for Vulkan
    /// 1.<paramref name="vulkanMinor"/> ("cs2x --target vulkan-1.2"). The version of Vulkan
    /// decides the version of SPIR-V: 1.0 for Vulkan 1.0, 1.3 for 1.1, 1.5 for 1.2, 1.6 for 1.3 and later.
    /// </summary>
    public static IReadOnlyList<string> GlslcArguments(ShaderStage stage, string sourceFile, string outputFile, bool debug, int vulkanMinor = 0)
    {
        var arguments = new List<string> { "-fshader-stage=" + StageName(stage), "--target-env=vulkan1." + vulkanMinor.ToString(System.Globalization.CultureInfo.InvariantCulture) };

        // Without optimization and with debug information, or optimized for speed.
        if (debug) arguments.AddRange(new[] { "-O0", "-g" });
        else arguments.Add("-O");
        arguments.AddRange(new[] { "-o", Path.GetFullPath(outputFile), Path.GetFullPath(sourceFile) });
        return arguments;
    }

    /// <summary>Compiles one stage to SPIR-V. The compiler is run in the folder of the source.</summary>
    public static ProcessResult Compile(string glslc, ShaderStage stage, string sourceFile, string outputFile, bool debug, int vulkanMinor = 0)
    {
        return ProcessRunner.Run(glslc, GlslcArguments(stage, sourceFile, outputFile, debug, vulkanMinor), Path.GetDirectoryName(Path.GetFullPath(sourceFile)), null, TimeSpan.FromMinutes(5));
    }

    /// <summary>
    /// The command line with which glslang reads the sources of a shader for OpenGL: each by
    /// the specification of the version it names, and all of them together as the program they
    /// are linked to ("-l"). Nothing is written.
    /// </summary>
    public static IReadOnlyList<string> GlslangArguments(IEnumerable<string> sourceFiles)
    {
        var arguments = new List<string> { "-l" };
        foreach (string file in sourceFiles) arguments.Add(Path.GetFullPath(file));
        return arguments;
    }

    /// <summary>Has the reference compiler read the sources of one shader for OpenGL.</summary>
    public static ProcessResult Check(string glslang, IReadOnlyList<string> sourceFiles)
    {
        return ProcessRunner.Run(glslang, GlslangArguments(sourceFiles), Path.GetDirectoryName(Path.GetFullPath(sourceFiles[0])), null, TimeSpan.FromMinutes(5));
    }

    /// <summary>The version a compiler names itself with, or null.</summary>
    public static string? VersionOf(string compiler)
    {
        try
        {
            ProcessResult result = ProcessRunner.Run(compiler, new[] { "--version" }, null, null, TimeSpan.FromSeconds(30));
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

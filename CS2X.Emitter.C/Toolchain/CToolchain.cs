using System.Runtime.InteropServices;

namespace CS2X.Emitter.C.Toolchain;

public enum CCompilerKind
{
    Gcc,
    Clang,
    Msvc
}

/// <summary>A C compiler found on this machine.</summary>
public sealed class CToolchain
{
    public CToolchain(CCompilerKind kind, string compilerPath, string version, IReadOnlyDictionary<string, string>? environment)
    {
        Kind = kind;
        CompilerPath = compilerPath;
        Version = version;
        Environment = environment;
    }

    public CCompilerKind Kind { get; }

    /// <summary>"gcc", "clang" or "msvc".</summary>
    public string Name => Kind switch
    {
        CCompilerKind.Gcc => "gcc",
        CCompilerKind.Clang => "clang",
        _ => "msvc"
    };

    public string CompilerPath { get; }

    /// <summary>The first line of the compiler's version banner.</summary>
    public string Version { get; }

    /// <summary>
    /// The target the compiler builds for, as GCC and Clang name it (-dumpmachine), such as
    /// "x86_64-w64-mingw32" or "x86_64-pc-windows-msvc". Empty for MSVC or when unknown.
    /// </summary>
    public string Target { get; init; } = "";

    /// <summary>Environment variables the compiler needs (PATH additions, or the whole MSVC environment).</summary>
    public IReadOnlyDictionary<string, string>? Environment { get; }

    public override string ToString() => $"{Name}: {Version} ({CompilerPath})";
}

/// <summary>
/// Finds C compilers. Nothing is installed or changed; each compiler is looked up in the places it
/// normally lives and can be pinned with an environment variable:
///   CS2X_GCC, CS2X_CLANG  full path of the compiler executable
///   CS2X_VCVARS           full path of vcvars64.bat (MSVC)
/// </summary>
public static class CToolchainLocator
{
    private static readonly object Gate = new();
    private static IReadOnlyList<CToolchain>? _all;
    private static readonly List<string> Notes = new();

    public static readonly IReadOnlyList<string> KnownNames = new[] { "gcc", "clang", "msvc" };

    /// <summary>Every compiler found, in the order gcc, clang, msvc.</summary>
    public static IReadOnlyList<CToolchain> FindAll()
    {
        lock (Gate)
        {
            if (_all != null) return _all;
            var found = new List<CToolchain>();
            foreach (Func<CToolchain?> locate in new Func<CToolchain?>[] { FindGcc, FindClang, FindMsvc })
            {
                CToolchain? toolchain = locate();
                if (toolchain != null) found.Add(toolchain);
            }
            _all = found;
            return _all;
        }
    }

    public static CToolchain? Find(string name)
    {
        return FindAll().FirstOrDefault(toolchain => string.Equals(toolchain.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Why compilers were not found, for diagnostics.</summary>
    public static IReadOnlyList<string> SearchNotes
    {
        get
        {
            FindAll();
            lock (Gate) return Notes.ToArray();
        }
    }

    private static bool IsWindows => RuntimeInformation.IsOSPlatform(OSPlatform.Windows);

    private static string Executable(string name) => IsWindows ? name + ".exe" : name;

    private static IEnumerable<string> PathDirectories()
    {
        string path = Environment.GetEnvironmentVariable("PATH") ?? "";
        foreach (string directory in path.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            yield return directory.Trim('"');
        }
    }

    private static string? FirstExisting(IEnumerable<string> candidates)
    {
        foreach (string candidate in candidates)
        {
            try
            {
                if (File.Exists(candidate)) return Path.GetFullPath(candidate);
            }
            catch (ArgumentException)
            {
                // a malformed PATH entry
            }
        }
        return null;
    }

    private static IEnumerable<string> Msys2Roots()
    {
        if (!IsWindows) yield break;
        string? root = Environment.GetEnvironmentVariable("MSYS2_ROOT");
        if (!string.IsNullOrEmpty(root)) yield return root;
        yield return @"C:\msys64";
        yield return @"D:\msys64";
    }

    /// <summary>A compiler from a directory that is not on PATH needs that directory there to find its own tools and DLLs.</summary>
    private static Dictionary<string, string> WithPathPrefix(string compilerPath)
    {
        string directory = Path.GetDirectoryName(compilerPath)!;
        string path = Environment.GetEnvironmentVariable("PATH") ?? "";
        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["PATH"] = directory + Path.PathSeparator + path
        };
    }

    private static string? VersionLine(string compilerPath, IReadOnlyDictionary<string, string>? environment, params string[] arguments)
    {
        ProcessResult result = ProcessRunner.Run(compilerPath, arguments, null, environment, TimeSpan.FromSeconds(30));
        if (result.ExitCode != 0 && result.Output.Length == 0) return null;
        foreach (string line in result.Output.Split('\n'))
        {
            if (line.Trim().Length > 0) return line.Trim();
        }
        return null;
    }

    private static CToolchain? FindGcc()
    {
        var candidates = new List<string>();
        string? pinned = Environment.GetEnvironmentVariable("CS2X_GCC");
        if (!string.IsNullOrEmpty(pinned)) candidates.Add(pinned);
        foreach (string directory in PathDirectories()) candidates.Add(Path.Combine(directory, Executable("gcc")));
        foreach (string root in Msys2Roots())
        {
            foreach (string environment in new[] { "ucrt64", "mingw64", "clang64", "mingw32" })
            {
                candidates.Add(Path.Combine(root, environment, "bin", "gcc.exe"));
            }
        }

        string? path = FirstExisting(candidates);
        if (path == null)
        {
            Notes.Add("gcc: not found on PATH or in an MSYS2 installation (set CS2X_GCC to its full path).");
            return null;
        }

        Dictionary<string, string> variables = WithPathPrefix(path);
        string? version = VersionLine(path, variables, "--version");
        if (version == null)
        {
            Notes.Add($"gcc: '{path}' exists but did not run.");
            return null;
        }

        // Apple's "gcc" is Clang; report it as what it is.
        if (version.Contains("clang", StringComparison.OrdinalIgnoreCase))
        {
            Notes.Add($"gcc: '{path}' is Clang ({version}), not GCC.");
            return null;
        }
        return new CToolchain(CCompilerKind.Gcc, path, version, variables) { Target = VersionLine(path, variables, "-dumpmachine") ?? "" };
    }

    private static CToolchain? FindClang()
    {
        var candidates = new List<string>();
        string? pinned = Environment.GetEnvironmentVariable("CS2X_CLANG");
        if (!string.IsNullOrEmpty(pinned)) candidates.Add(pinned);
        foreach (string directory in PathDirectories()) candidates.Add(Path.Combine(directory, Executable("clang")));
        foreach (string root in Msys2Roots())
        {
            foreach (string environment in new[] { "clang64", "ucrt64", "mingw64" })
            {
                candidates.Add(Path.Combine(root, environment, "bin", "clang.exe"));
            }
        }
        if (IsWindows)
        {
            candidates.Add(@"C:\Program Files\LLVM\bin\clang.exe");
            string? visualStudio = FindVisualStudio();
            if (visualStudio != null)
            {
                candidates.Add(Path.Combine(visualStudio, "VC", "Tools", "Llvm", "x64", "bin", "clang.exe"));
                candidates.Add(Path.Combine(visualStudio, "VC", "Tools", "Llvm", "bin", "clang.exe"));
            }
        }

        string? path = FirstExisting(candidates);
        if (path == null)
        {
            Notes.Add("clang: not found on PATH, in MSYS2, in C:\\Program Files\\LLVM or in Visual Studio (set CS2X_CLANG to its full path).");
            return null;
        }

        Dictionary<string, string> variables = WithPathPrefix(path);
        string? version = VersionLine(path, variables, "--version");
        if (version == null)
        {
            Notes.Add($"clang: '{path}' exists but did not run.");
            return null;
        }
        return new CToolchain(CCompilerKind.Clang, path, version, variables) { Target = VersionLine(path, variables, "-dumpmachine") ?? "" };
    }

    private static string? _visualStudio;
    private static bool _visualStudioSearched;

    /// <summary>The newest Visual Studio installation that has the C++ tools, located with vswhere.</summary>
    private static string? FindVisualStudio()
    {
        if (_visualStudioSearched) return _visualStudio;
        _visualStudioSearched = true;
        if (!IsWindows) return null;

        string programFiles = Environment.GetEnvironmentVariable("ProgramFiles(x86)") ?? @"C:\Program Files (x86)";
        string vswhere = Path.Combine(programFiles, "Microsoft Visual Studio", "Installer", "vswhere.exe");
        if (!File.Exists(vswhere)) return null;

        ProcessResult result = ProcessRunner.Run(
            vswhere,
            new[] { "-latest", "-prerelease", "-products", "*", "-requires", "Microsoft.VisualStudio.Component.VC.Tools.x86.x64", "-property", "installationPath" },
            timeout: TimeSpan.FromSeconds(30));
        string path = result.StandardOutput.Split('\n').Select(line => line.Trim()).FirstOrDefault(line => line.Length > 0) ?? "";
        if (result.Success && Directory.Exists(path)) _visualStudio = path;
        return _visualStudio;
    }

    private static CToolchain? FindMsvc()
    {
        if (!IsWindows) return null;

        string? vcvars = Environment.GetEnvironmentVariable("CS2X_VCVARS");
        if (string.IsNullOrEmpty(vcvars))
        {
            string? visualStudio = FindVisualStudio();
            if (visualStudio == null)
            {
                Notes.Add("msvc: no Visual Studio installation with the C++ tools was found by vswhere (set CS2X_VCVARS to vcvars64.bat).");
                return null;
            }
            vcvars = Path.Combine(visualStudio, "VC", "Auxiliary", "Build", "vcvars64.bat");
        }

        if (!File.Exists(vcvars))
        {
            Notes.Add($"msvc: '{vcvars}' does not exist.");
            return null;
        }

        // The MSVC command line tools only work inside the environment vcvars sets up. It is captured
        // once here and passed to every later compiler invocation.
        string comspec = Environment.GetEnvironmentVariable("ComSpec") ?? "cmd.exe";
        string marker = "----CS2X-ENVIRONMENT----";
        ProcessResult captured = ProcessRunner.Run(
            comspec,
            new[] { "/d", "/c", "call", vcvars, ">nul", "2>&1", "&&", "echo", marker, "&&", "set" },
            timeout: TimeSpan.FromMinutes(2));

        int start = captured.StandardOutput.IndexOf(marker, StringComparison.Ordinal);
        if (start < 0)
        {
            Notes.Add($"msvc: running '{vcvars}' failed.");
            return null;
        }

        var variables = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (string line in captured.StandardOutput.Substring(start + marker.Length).Split('\n'))
        {
            int equals = line.IndexOf('=');
            if (equals <= 0) continue;
            variables[line.Substring(0, equals)] = line.Substring(equals + 1).TrimEnd('\r');
        }

        string? compiler = null;
        if (variables.TryGetValue("PATH", out string? path))
        {
            compiler = FirstExisting(path.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries).Select(directory => Path.Combine(directory.Trim('"'), "cl.exe")));
        }
        if (compiler == null)
        {
            Notes.Add("msvc: cl.exe is not on the PATH that vcvars64.bat set up.");
            return null;
        }

        // cl prints its banner on standard error when run without arguments.
        ProcessResult banner = ProcessRunner.Run(compiler, Array.Empty<string>(), null, variables, TimeSpan.FromSeconds(30));
        string version = banner.StandardError.Split('\n').Select(line => line.Trim()).FirstOrDefault(line => line.Length > 0) ?? "Microsoft C/C++ compiler";
        return new CToolchain(CCompilerKind.Msvc, compiler, version, variables);
    }
}

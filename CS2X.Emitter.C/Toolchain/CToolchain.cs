using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using CS2X.Core.Targets;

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

    /// <summary>The operating system the compiler produces programs for.</summary>
    public OperatingSystemFamily OperatingSystem { get; init; } = OperatingSystemFamily.Other;

    /// <summary>The CPU architecture the compiler produces programs for, as it was found (cs2x does not switch it).</summary>
    public CpuArchitecture Architecture { get; init; } = CpuArchitecture.Other;

    /// <summary>
    /// The oldest version of <see cref="OperatingSystem"/> the compiler and its libraries can
    /// produce programs for, or null when that is not known to be limited. For Windows:
    ///   MSVC, and Clang using its libraries   Build Tools 14.50 (compiler 19.50, Visual Studio 2026) and later:
    ///                                         Windows 10. Before that: Windows 7.
    ///   MinGW-w64 with the Universal CRT      Windows 10: the Universal CRT is part of Windows since 10, and
    ///                                         MSYS2 states that its UCRT toolchains target Windows 10 and later.
    ///   MinGW-w64 with msvcrt.dll             Windows 7.
    /// </summary>
    public Version? MinimumOperatingSystemVersion { get; init; }

    /// <summary>Why <see cref="MinimumOperatingSystemVersion"/> is what it is, for messages.</summary>
    public string MinimumOperatingSystemReason { get; init; } = "";

    public override string ToString() => $"{Name}: {Version} ({CompilerPath})";

    /// <summary>
    /// Why this compiler cannot produce a program for a platform, or null when it can. A target is
    /// refused here, before anything is compiled, rather than turned into a program that would not
    /// start on the system it was made for.
    /// </summary>
    public string? CannotBuildFor(NativePlatformTarget platform)
    {
        if (OperatingSystem != platform.OperatingSystem)
        {
            return $"{Name} cannot build for target '{platform.Name}': this compiler produces programs for {OperatingSystem}, the target is {platform.Description}.";
        }
        if (Architecture != platform.Architecture)
        {
            return $"{Name} cannot build for target '{platform.Name}': this compiler is set up for {TargetCatalog.ArchitectureName(Architecture)}, " +
                $"the target is {TargetCatalog.ArchitectureName(platform.Architecture)}. cs2x cannot select another architecture of a compiler yet.";
        }
        if (MinimumOperatingSystemVersion != null && platform.OperatingSystemVersion < MinimumOperatingSystemVersion)
        {
            return $"{Name} cannot build for target '{platform.Name}': {MinimumOperatingSystemReason}";
        }
        return null;
    }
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
        return Describe(CCompilerKind.Gcc, path, version, variables);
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
        return Describe(CCompilerKind.Clang, path, version, variables);
    }

    private static readonly Version Windows7 = new(6, 1);
    private static readonly Version Windows10 = new(10, 0);

    /// <summary>A GCC or Clang with what it builds for: read from its target triple and, on Windows, from its predefined macros.</summary>
    private static CToolchain Describe(CCompilerKind kind, string path, string version, Dictionary<string, string> variables)
    {
        string triple = VersionLine(path, variables, "-dumpmachine") ?? "";
        string lower = triple.ToLowerInvariant();

        CpuArchitecture architecture =
            lower.StartsWith("x86_64", StringComparison.Ordinal) || lower.StartsWith("amd64", StringComparison.Ordinal) ? CpuArchitecture.X64 :
            Regex.IsMatch(lower, "^i[3-6]86") ? CpuArchitecture.X86 :
            lower.StartsWith("aarch64", StringComparison.Ordinal) || lower.StartsWith("arm64", StringComparison.Ordinal) ? CpuArchitecture.Arm64 :
            lower.StartsWith("powerpc", StringComparison.Ordinal) ? CpuArchitecture.PowerPC :
            CpuArchitecture.Other;

        OperatingSystemFamily system =
            lower.Contains("mingw") || lower.Contains("windows") ? OperatingSystemFamily.Windows :
            lower.Contains("linux") ? OperatingSystemFamily.Linux :
            lower.Contains("darwin") || lower.Contains("apple") ? OperatingSystemFamily.MacOS :
            OperatingSystemFamily.Other;

        Version? minimum = null;
        string reason = "";
        if (system == OperatingSystemFamily.Windows)
        {
            bool mingw = lower.Contains("mingw");
            string nul = IsWindows ? "NUL" : "/dev/null";
            string[] arguments = mingw ? new[] { "-dM", "-E", "-x", "c", "-include", "_mingw.h", nul } : new[] { "-dM", "-E", "-x", "c", nul };
            string macros = ProcessRunner.Run(path, arguments, null, variables, TimeSpan.FromSeconds(30)).StandardOutput;

            if (mingw)
            {
                bool universal = Regex.IsMatch(macros, @"^#define _UCRT\b", RegexOptions.Multiline);
                minimum = universal ? Windows10 : Windows7;
                reason = universal
                    ? "this MinGW-w64 uses the Universal C runtime, which is part of Windows only since Windows 10 (a MinGW-w64 that uses msvcrt.dll can build for Windows 7)."
                    : "this MinGW-w64 produces programs for Windows 7 and later.";
            }
            else
            {
                // Clang for the MSVC environment uses the libraries of the Visual C++ it found and reports that compiler's version.
                Match match = Regex.Match(macros, @"^#define _MSC_VER (\d+)", RegexOptions.Multiline);
                (minimum, reason) = MsvcMinimum(match.Success ? int.Parse(match.Groups[1].Value) : 0, "the Microsoft C libraries this Clang uses");
            }
        }

        return new CToolchain(kind, path, version, variables)
        {
            Target = triple,
            OperatingSystem = system,
            Architecture = architecture,
            MinimumOperatingSystemVersion = minimum,
            MinimumOperatingSystemReason = reason
        };
    }

    /// <summary>The oldest Windows a Microsoft C compiler version (_MSC_VER: 1952 for 19.52) and its libraries produce programs for.</summary>
    private static (Version Minimum, string Reason) MsvcMinimum(int version, string what)
    {
        return version >= 1950
            ? (Windows10, $"{what} (MSVC Build Tools 14.50 or later, compiler version 19.50 or later) produce programs for Windows 10 and later only. An older Visual C++ or a MinGW-w64 that uses msvcrt.dll can build for Windows 7.")
            : (Windows7, $"{what} produce programs for Windows 7 and later.");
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
        Match number = Regex.Match(version, @"\b(\d+)\.(\d+)\.\d+");
        int compilerVersion = number.Success ? int.Parse(number.Groups[1].Value) * 100 + int.Parse(number.Groups[2].Value) : 0;
        (Version minimum, string reason) = MsvcMinimum(compilerVersion, "this Visual C++ and its libraries");

        variables.TryGetValue("VSCMD_ARG_TGT_ARCH", out string? targetArchitecture);
        return new CToolchain(CCompilerKind.Msvc, compiler, version, variables)
        {
            OperatingSystem = OperatingSystemFamily.Windows,
            Architecture = (targetArchitecture ?? "x64").ToLowerInvariant() switch
            {
                "x86" => CpuArchitecture.X86,
                "arm64" => CpuArchitecture.Arm64,
                _ => CpuArchitecture.X64
            },
            MinimumOperatingSystemVersion = minimum,
            MinimumOperatingSystemReason = reason
        };
    }
}

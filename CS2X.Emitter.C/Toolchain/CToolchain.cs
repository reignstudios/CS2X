using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using CS2X.Core.Platforms;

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

    /// <summary>
    /// "gcc", "clang" or "msvc"; for the compiler of a hosted platform the name of that compiler
    /// ("emcc", "emcc-fastcomp", "nacl-gcc", "pnacl-clang": <see cref="CToolchainLocator.HostedName"/>).
    /// </summary>
    public string Name => HostedName ?? Kind switch
    {
        CCompilerKind.Gcc => "gcc",
        CCompilerKind.Clang => "clang",
        _ => "msvc"
    };

    /// <summary>The name of a compiler for a hosted platform, or null. <see cref="Kind"/> then says whose command line it has.</summary>
    public string? HostedName { get; init; }

    /// <summary>What the compiler produces when it is one for a hosted platform (WebAssembly, asm.js, Native Client), or null.</summary>
    public HostedCode? Hosted { get; init; }

    /// <summary>What a compiler for a hosted platform needs besides itself: its SDK, and what runs a program.</summary>
    public HostedTools? Tools { get; init; }

    /// <summary>
    /// Arguments that come before all others on every command line. A compiler that is a script
    /// is run through its interpreter: <see cref="CompilerPath"/> is then the interpreter, and
    /// these name the script (the PNaCl drivers and Emscripten 1.39 are Python).
    /// </summary>
    public IReadOnlyList<string> CompilerArguments { get; init; } = Array.Empty<string>();

    /// <summary>
    /// True for a compiler that reads a backslash in a path as it likes (the Native Client GCC is
    /// a Cygwin program): every path is given to it with forward slashes.
    /// </summary>
    public bool ForwardSlashes { get; init; }

    /// <summary>A path as this compiler takes it on its command line.</summary>
    public string PathArgument(string path) => ForwardSlashes ? path.Replace('\\', '/') : path;

    /// <summary>Runs the compiler.</summary>
    public ProcessResult Run(IEnumerable<string> arguments, string? workingDirectory, TimeSpan timeout)
    {
        return ProcessRunner.Run(CompilerPath, CompilerArguments.Concat(arguments).ToList(), workingDirectory, Environment, timeout);
    }

    public string CompilerPath { get; }

    /// <summary>The first line of the compiler's version banner.</summary>
    public string Version { get; }

    /// <summary>
    /// What the compiler builds for, as GCC and Clang name it (their target triple, -dumpmachine), such as
    /// "x86_64-linux-gnu" or "x86_64-pc-windows-msvc". Empty for MSVC or when unknown.
    /// </summary>
    public string Triple { get; init; } = "";

    /// <summary>Environment variables the compiler needs (PATH additions, or the whole MSVC environment).</summary>
    public IReadOnlyDictionary<string, string>? Environment { get; }

    /// <summary>The operating system the compiler produces programs for.</summary>
    public OperatingSystemFamily OperatingSystem { get; init; } = OperatingSystemFamily.Other;

    /// <summary>The CPU architecture the compiler produces programs for, as it was found (cs2x does not switch it).</summary>
    public CpuArchitecture Architecture { get; init; } = CpuArchitecture.Other;

    /// <summary>
    /// What tells this compiler apart from another one of the same name on this machine: for
    /// Visual C++ its version, installation and Windows libraries (<see cref="MsvcSetup.Name"/>).
    /// Empty when there is only one.
    /// </summary>
    public string Setup { get; init; } = "";

    /// <summary>Macros this compiler needs on every command line, as NAME or NAME=value (_USING_V110_SDK71_ for the Windows XP setup).</summary>
    public IReadOnlyList<string> Defines { get; init; } = Array.Empty<string>();

    /// <summary>
    /// The Microsoft compiler's version number (_MSC_VER: 1944 for 19.44), or 0 for other compilers.
    /// It decides what an optimized build is given (<see cref="MsvcOptimizerFaults"/>).
    /// </summary>
    public int MsvcVersion { get; init; }


    /// <summary>
    /// What the search for another setup of this compiler found, when none can build for the
    /// platform it was looked up for (<see cref="CToolchainLocator.Find(string, Platform)"/>).
    /// </summary>
    public string? SearchNote { get; init; }

    /// <summary>
    /// The oldest version of <see cref="OperatingSystem"/> the compiler and its libraries can
    /// produce programs for, or null when that is not known to be limited. For Windows:
    ///   MSVC, and Clang using its libraries   see <see cref="MsvcSetup"/>: Windows 10 from Build Tools 14.50
    ///                                         (Visual Studio 2026), Windows 7 for Visual Studio 2022, Windows
    ///                                         Vista before, Windows XP for the Windows XP setup of 2017.
    /// GCC is not a compiler for Windows (<see cref="CToolchainLocator.GccNotForWindows"/>), and neither
    /// is a Clang that uses another C library than Microsoft's (<see cref="CToolchainLocator.ClangForWindows"/>).
    /// </summary>
    public Version? MinimumOperatingSystemVersion { get; init; }

    /// <summary>Why <see cref="MinimumOperatingSystemVersion"/> is what it is, for messages.</summary>
    public string MinimumOperatingSystemReason { get; init; } = "";

    public override string ToString() => $"{Name}: {Version} ({CompilerPath})";

    internal CToolchain WithSearchNote(string note)
    {
        return new CToolchain(Kind, CompilerPath, Version, Environment)
        {
            Triple = Triple,
            HostedName = HostedName,
            Hosted = Hosted,
            Tools = Tools,
            CompilerArguments = CompilerArguments,
            ForwardSlashes = ForwardSlashes,
            OperatingSystem = OperatingSystem,
            Architecture = Architecture,
            Setup = Setup,
            Defines = Defines,
            MsvcVersion = MsvcVersion,
            MinimumOperatingSystemVersion = MinimumOperatingSystemVersion,
            MinimumOperatingSystemReason = MinimumOperatingSystemReason,
            SearchNote = note
        };
    }

    /// <summary>
    /// Why this compiler cannot produce a program for a platform, or null when it can. A platform is
    /// refused here, before anything is compiled, rather than turned into a program that would not
    /// start on the system it was made for.
    /// </summary>
    public string? CannotBuildFor(Platform of)
    {
        if (of is HostedPlatform hosted)
        {
            string compiler = CToolchainLocator.HostedName(hosted);
            if (Hosted == null)
            {
                return $"{Name} cannot build for platform '{hosted.Name}': a program for {hosted.Description} is built with {compiler} ({CToolchainLocator.HostedDescription(hosted)}).";
            }
            if (Hosted != hosted.Code || (hosted.Architecture != null && hosted.Architecture != Architecture))
            {
                return $"{Name} cannot build for platform '{hosted.Name}': this compiler produces {Triple}, the platform is {hosted.Description}. Its compiler is {compiler}.";
            }
            if (Tools is { Version: > 0 } tools && int.TryParse(hosted.Version, out int wanted) && tools.Version < wanted)
            {
                return $"{Name} cannot build for platform '{hosted.Name}': the SDK in '{tools.Root}' is Pepper {tools.Version}, older than the platform.";
            }
            return null;
        }
        if (of is not NativePlatform platform) return $"{Name} cannot build for platform '{of.Name}'.";
        if (Hosted != null)
        {
            return $"{Name} cannot build for platform '{platform.Name}': this compiler produces programs for a hosted platform ({Triple}), the platform is {platform.Description}.";
        }

        // Whatever the GCC is: one for Windows is not looked for, and one for another system is not one for Windows either.
        if (Kind == CCompilerKind.Gcc && CToolchainLocator.NotFor(Name, platform) is string notForWindows) return notForWindows;

        // A Clang for Windows is one for the MSVC environment. One that uses MinGW-w64, Cygwin or MSYS is not looked for; a made-up one is refused here.
        if (Kind == CCompilerKind.Clang && platform.OperatingSystem == OperatingSystemFamily.Windows && CToolchainLocator.ClangNotForWindows(Triple) is string otherLibrary)
        {
            return $"{Name} cannot build for platform '{platform.Name}': {otherLibrary}";
        }
        if (OperatingSystem != platform.OperatingSystem)
        {
            return $"{Name} cannot build for platform '{platform.Name}': this compiler produces programs for {OperatingSystem}, the platform is {platform.Description}.";
        }
        if (Architecture != platform.Architecture)
        {
            // Visual C++ is looked up per platform (CToolchainLocator.Find(name, platform)); GCC and Clang are used as they were found.
            // (A GCC gets here for a platform that is not Windows.)
            string other = SearchNote ?? (Kind == CCompilerKind.Msvc
                ? "CToolchainLocator.Find(\"msvc\", platform) finds the Visual C++ for a platform."
                : "cs2x cannot select another architecture of a compiler yet.");
            return $"{Name} cannot build for platform '{platform.Name}': this compiler is set up for {PlatformCatalog.ArchitectureName(Architecture)}, " +
                $"the platform is {PlatformCatalog.ArchitectureName(platform.Architecture)}. {other}";
        }
        if (MinimumOperatingSystemVersion != null && platform.OperatingSystemVersion < MinimumOperatingSystemVersion)
        {
            string windowsXP = platform.OperatingSystem == OperatingSystemFamily.Windows && platform.OperatingSystemVersion < new Version(6, 0)
                ? " Windows XP needs the Windows XP setup of Visual Studio 2017 (its 14.1x compiler with 'C++ Windows XP Support for VS 2017 (v141) tools', which brings Windows SDK 7.1A)."
                : "";
            return $"{Name} cannot build for platform '{platform.Name}': {MinimumOperatingSystemReason}{windowsXP}{(SearchNote != null ? " " + SearchNote : "")}";
        }
        return null;
    }
}

/// <summary>
/// Finds C compilers. Nothing is installed or changed; each compiler is looked up in the places it
/// normally lives and can be pinned with an environment variable:
///   CS2X_GCC, CS2X_CLANG  full path of the compiler executable
///   CS2X_VCVARS           full path of vcvars64.bat (MSVC); with it, that one setup is the only Visual C++
///
/// GCC is a compiler for Linux and for the platforms whose own toolchain it is (the Native
/// Client SDK: HostedToolchains). It is not one for Windows: a GCC that produces Windows programs
/// (MinGW-w64, as MSYS2 installs it) is not looked for, one that is found on PATH or pinned is
/// not used, and "gcc" is refused for every Windows platform (<see cref="NotFor"/>). The
/// compilers for Windows are Clang and Visual C++.
///
/// On Windows, Clang is the one Microsoft provides: the LLVM that Visual Studio installs with its
/// C++ tools, which produces programs for the MSVC environment (a target that ends in
/// "windows-msvc") with the Microsoft C libraries. It is looked for there and nowhere else: not
/// on PATH, not in C:\Program Files\LLVM, not in an MSYS2 installation. CS2X_CLANG still names
/// one by hand, and a Clang that produces Windows programs with another C library (MinGW-w64,
/// Cygwin, MSYS) is not used wherever it comes from (<see cref="ClangNotForWindows"/>). On
/// other systems Clang is found through CS2X_CLANG and PATH.
///
/// GCC and Clang are used as they are found: one of each, for the system and architecture it was
/// built for. Visual C++ is different. A machine can have several versions side by side, each
/// for several architectures, and an old one is the only way to reach an old Windows
/// (<see cref="MsvcSetup"/>). So "msvc" is every Visual C++ on the machine, and the platform picks:
/// <see cref="Find(string, Platform)"/> returns the newest one that produces
/// programs for the platform. Without a platform (<see cref="Find(string)"/>, <see cref="FindAll"/>)
/// it is the newest one for the architecture of this machine.
/// </summary>
public static partial class CToolchainLocator
{
    private static readonly object Gate = new();
    private static IReadOnlyList<CToolchain>? _all;
    private static readonly List<string> Notes = new();

    public static readonly IReadOnlyList<string> KnownNames = new[] { "gcc", "clang", "msvc" };

    /// <summary>Why GCC is refused for a Windows platform, for messages.</summary>
    public const string GccNotForWindows = "GCC is not supported for Windows platforms. The C compilers for a Windows platform are clang and msvc.";

    /// <summary>
    /// Why the compiler of this name is not one for a platform, whatever this machine has, or
    /// null: "gcc" for a Windows platform. It is asked before a compiler is looked up, so the
    /// answer is the same on a machine with a GCC and on one without.
    /// </summary>
    public static string? NotFor(string name, Platform platform)
    {
        if (!string.Equals(name, "gcc", StringComparison.OrdinalIgnoreCase)) return null;
        if (platform is not NativePlatform { OperatingSystem: OperatingSystemFamily.Windows }) return null;
        return $"gcc cannot build for platform '{platform.Name}': {GccNotForWindows}";
    }

    /// <summary>Which Clang builds for a Windows platform, for messages.</summary>
    public const string ClangForWindows = "For a Windows platform Clang is the one Microsoft provides with Visual Studio, which produces programs for the MSVC environment (a target that ends in windows-msvc). A Clang that uses MinGW-w64, Cygwin or MSYS is not supported.";

    /// <summary>
    /// Why a Clang with this target triple (-dumpmachine) is not one for Windows, or null: its
    /// programs are Windows programs, and they do not use the Microsoft C libraries. A triple
    /// for another system is not judged here; such a Clang simply does not build for Windows.
    /// </summary>
    public static string? ClangNotForWindows(string triple)
    {
        if (!ProducesWindowsPrograms(triple) || triple.Contains("windows-msvc", StringComparison.OrdinalIgnoreCase)) return null;
        return $"this Clang produces programs for {triple}. {ClangForWindows}";
    }

    /// <summary>Every compiler found, in the order gcc, clang, msvc. On Windows there is no gcc among them.</summary>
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

    /// <summary>
    /// The compiler of this name for a platform. For "msvc" that is the newest Visual C++ on this
    /// machine that produces programs for the platform's Windows version and architecture. When
    /// there is none, and for GCC and Clang always, it is the compiler as <see cref="Find(string)"/>
    /// returns it; <see cref="CToolchain.CannotBuildFor"/> then says why it cannot build.
    /// </summary>
    public static CToolchain? Find(string name, Platform of)
    {
        if (of is HostedPlatform hosted && string.Equals(name, HostedName(hosted), StringComparison.OrdinalIgnoreCase)) return FindHosted(hosted);
        if (of is not NativePlatform platform) return Find(name);
        CToolchain? found = Find(name);
        if (found == null || found.Kind != CCompilerKind.Msvc || found.CannotBuildFor(platform) == null) return found;

        lock (Gate)
        {
            if (_setups == null || platform.OperatingSystem != OperatingSystemFamily.Windows) return found;

            foreach (MsvcSetup setup in _setups)
            {
                if (setup.Architecture != platform.Architecture || setup.MinimumWindows > platform.OperatingSystemVersion) continue;
                CToolchain? toolchain = ToolchainOf(setup);
                if (toolchain != null) return toolchain;
            }

            // Nothing serves the platform: say what was looked at.
            string architecture = PlatformCatalog.ArchitectureName(platform.Architecture);
            string note;
            if (!_setups.Any(setup => setup.Architecture == platform.Architecture))
            {
                string have = string.Join("; ", _setups
                    .Where(setup => !setup.WindowsXP)
                    .GroupBy(setup => setup.Name)
                    .Select(group => group.Key + " for " + string.Join(" and ", group.Select(setup => PlatformCatalog.ArchitectureName(setup.Architecture)))));
                note = $"No Visual C++ on this machine has the compiler and the C library for {architecture} (found: {have}). They are installed with the Visual Studio Installer.";
            }
            else
            {
                note = $"No other Visual C++ on this machine produces {architecture} programs for a Windows that old.";
                string? unusable = Notes.FirstOrDefault(text => text.Contains("Windows XP", StringComparison.Ordinal));
                if (unusable != null && platform.OperatingSystemVersion < new Version(6, 0)) note += " " + unusable.Substring("msvc: ".Length);
            }
            return found.WithSearchNote(note);
        }
    }

    /// <summary>Every way a Visual C++ on this machine can be used, newest compiler first. Empty when CS2X_VCVARS pins one.</summary>
    public static IReadOnlyList<MsvcSetup> MsvcSetups
    {
        get
        {
            FindAll();
            lock (Gate) return _setups ?? (IReadOnlyList<MsvcSetup>)Array.Empty<MsvcSetup>();
        }
    }

    /// <summary>
    /// The newest Visual C++ setup that produces programs for a platform, or null. Unlike
    /// <see cref="Find(string, Platform)"/> this does not set a compiler up.
    /// </summary>
    public static MsvcSetup? MsvcSetupFor(Platform of)
    {
        if (of is not NativePlatform platform || platform.OperatingSystem != OperatingSystemFamily.Windows) return null;
        return MsvcSetups.FirstOrDefault(setup => setup.Architecture == platform.Architecture && setup.MinimumWindows <= platform.OperatingSystemVersion);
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

        string? path = FirstExisting(candidates);
        if (path == null)
        {
            // On Windows nothing is missing: GCC is not a compiler for the platforms a Windows machine builds for.
            if (!IsWindows) Notes.Add("gcc: not found on PATH (set CS2X_GCC to its full path).");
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

        // A GCC for Windows (MinGW-w64, Cygwin) is not a compiler of CS2X, wherever it was found.
        string triple = VersionLine(path, variables, "-dumpmachine") ?? "";
        if (ProducesWindowsPrograms(triple))
        {
            Notes.Add($"gcc: '{path}' produces programs for Windows ({triple}) and is not used. {GccNotForWindows}");
            return null;
        }
        return Describe(CCompilerKind.Gcc, path, version, variables, triple);
    }

    /// <summary>
    /// True for the target triple (-dumpmachine) of a compiler whose programs are Windows programs,
    /// such as "x86_64-w64-mingw32" or "x86_64-pc-windows-msvc". A GCC with such a triple is not
    /// used, and a Clang only when it is one for the MSVC environment (<see cref="ClangNotForWindows"/>).
    /// </summary>
    public static bool ProducesWindowsPrograms(string triple)
    {
        string lower = triple.ToLowerInvariant();
        return lower.Contains("mingw") || lower.Contains("windows") || lower.Contains("cygwin") || lower.Contains("msys");
    }

    private static CToolchain? FindClang()
    {
        var candidates = new List<string>();
        string? pinned = Environment.GetEnvironmentVariable("CS2X_CLANG");
        if (!string.IsNullOrEmpty(pinned)) candidates.Add(pinned);
        if (IsWindows)
        {
            // The Clang of Microsoft, and no other: PATH, C:\Program Files\LLVM and MSYS2 are not looked at.
            string? visualStudio = FindVisualStudio();
            if (visualStudio != null)
            {
                candidates.Add(Path.Combine(visualStudio, "VC", "Tools", "Llvm", "x64", "bin", "clang.exe"));
                candidates.Add(Path.Combine(visualStudio, "VC", "Tools", "Llvm", "bin", "clang.exe"));
            }
        }
        else
        {
            foreach (string directory in PathDirectories()) candidates.Add(Path.Combine(directory, Executable("clang")));
        }

        string? path = FirstExisting(candidates);
        if (path == null)
        {
            Notes.Add(IsWindows
                ? "clang: not found in Visual Studio (its component 'C++ Clang tools for Windows' installs it; CS2X_CLANG names another Clang for the MSVC environment by its full path)."
                : "clang: not found on PATH (set CS2X_CLANG to its full path).");
            return null;
        }

        Dictionary<string, string> variables = WithPathPrefix(path);
        string? version = VersionLine(path, variables, "--version");
        if (version == null)
        {
            Notes.Add($"clang: '{path}' exists but did not run.");
            return null;
        }

        // A Clang for Windows that uses another C library than Microsoft's is not a compiler of CS2X, wherever it was found.
        string triple = VersionLine(path, variables, "-dumpmachine") ?? "";
        if (ClangNotForWindows(triple) is string refusal)
        {
            Notes.Add($"clang: '{path}' is not used: {refusal}");
            return null;
        }
        return Describe(CCompilerKind.Clang, path, version, variables, triple);
    }

    private static IReadOnlyList<MsvcSetup>? _setups;
    private static readonly Dictionary<MsvcSetup, CToolchain?> SetupToolchains = new();

    /// <summary>
    /// A GCC or Clang with what it builds for: read from its target triple and, for Windows, from
    /// its predefined macros. A compiler for Windows is a Clang for the MSVC environment here
    /// (<see cref="FindGcc"/>, <see cref="FindClang"/>), which uses the Microsoft C libraries.
    /// </summary>
    private static CToolchain Describe(CCompilerKind kind, string path, string version, Dictionary<string, string> variables, string? knownTriple = null)
    {
        string triple = knownTriple ?? VersionLine(path, variables, "-dumpmachine") ?? "";
        string lower = triple.ToLowerInvariant();

        CpuArchitecture architecture =
            lower.StartsWith("x86_64", StringComparison.Ordinal) || lower.StartsWith("amd64", StringComparison.Ordinal) ? CpuArchitecture.X64 :
            Regex.IsMatch(lower, "^i[3-6]86") ? CpuArchitecture.X86 :
            lower.StartsWith("aarch64", StringComparison.Ordinal) || lower.StartsWith("arm64", StringComparison.Ordinal) ? CpuArchitecture.Arm64 :
            lower.StartsWith("powerpc", StringComparison.Ordinal) ? CpuArchitecture.PowerPC :
            CpuArchitecture.Other;

        OperatingSystemFamily system =
            lower.Contains("windows") ? OperatingSystemFamily.Windows :
            lower.Contains("linux") ? OperatingSystemFamily.Linux :
            lower.Contains("darwin") || lower.Contains("apple") ? OperatingSystemFamily.MacOS :
            OperatingSystemFamily.Other;

        Version? minimum = null;
        string reason = "";
        if (system == OperatingSystemFamily.Windows)
        {
            // Clang for the MSVC environment uses the libraries of the Visual C++ it found and reports that compiler's version.
            string nul = IsWindows ? "NUL" : "/dev/null";
            string macros = ProcessRunner.Run(path, new[] { "-dM", "-E", "-x", "c", nul }, null, variables, TimeSpan.FromSeconds(30)).StandardOutput;
            Match match = Regex.Match(macros, @"^#define _MSC_VER (\d+)", RegexOptions.Multiline);
            (minimum, reason) = MsvcSetup.MinimumOf(match.Success ? int.Parse(match.Groups[1].Value) : 0, "the Microsoft C libraries this Clang uses");
        }

        return new CToolchain(kind, path, version, variables)
        {
            Triple = triple,
            OperatingSystem = system,
            Architecture = architecture,
            MinimumOperatingSystemVersion = minimum,
            MinimumOperatingSystemReason = reason
        };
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

        // A pinned vcvars is the one Visual C++ there is: nothing else is looked for.
        string? vcvars = Environment.GetEnvironmentVariable("CS2X_VCVARS");
        if (!string.IsNullOrEmpty(vcvars)) return PinnedMsvc(vcvars);

        _setups = MsvcSetup.FindAll(Notes);
        if (_setups.Count == 0)
        {
            Notes.Add("msvc: no Visual Studio installation with the C++ tools was found by vswhere (set CS2X_VCVARS to vcvars64.bat).");
            return null;
        }

        // Without a platform: the newest compiler for the architecture of this machine (x64 where it has none of its own).
        CpuArchitecture host = RuntimeInformation.OSArchitecture switch
        {
            Architecture.X86 => CpuArchitecture.X86,
            Architecture.Arm64 => CpuArchitecture.Arm64,
            _ => CpuArchitecture.X64
        };
        foreach (CpuArchitecture architecture in new[] { host, CpuArchitecture.X64, CpuArchitecture.X86 }.Distinct())
        {
            foreach (MsvcSetup setup in _setups.Where(setup => setup.Architecture == architecture && !setup.WindowsXP))
            {
                CToolchain? toolchain = ToolchainOf(setup);
                if (toolchain != null) return toolchain;
            }
        }
        return null;
    }

    /// <summary>
    /// The Visual C++ a vcvars batch file sets up, as CS2X_VCVARS pins it: whatever version that
    /// is, for the Windows its libraries reach. Null when the file is not there or does not run.
    /// What <see cref="FindAll"/> found is not changed by it.
    /// </summary>
    public static CToolchain? MsvcAt(string vcvars)
    {
        if (!IsWindows) return null;
        lock (Gate) return PinnedMsvc(vcvars);
    }

    private static CToolchain? PinnedMsvc(string vcvars)
    {
        if (!File.Exists(vcvars))
        {
            Notes.Add($"msvc: '{vcvars}' does not exist.");
            return null;
        }
        Dictionary<string, string>? pinned = MsvcSetup.CaptureEnvironment(vcvars, Array.Empty<string>());
        if (pinned == null)
        {
            Notes.Add($"msvc: running '{vcvars}' failed.");
            return null;
        }
        return MsvcToolchain(pinned, null);
    }

    /// <summary>The toolchain of a setup; its environment is captured the first time it is asked for.</summary>
    private static CToolchain? ToolchainOf(MsvcSetup setup)
    {
        if (SetupToolchains.TryGetValue(setup, out CToolchain? known)) return known;
        Dictionary<string, string>? variables = setup.CaptureEnvironment(Notes);
        CToolchain? toolchain = variables == null ? null : MsvcToolchain(variables, setup);
        SetupToolchains[setup] = toolchain;
        return toolchain;
    }

    /// <summary>A Visual C++ inside the environment that was set up for it.</summary>
    private static CToolchain? MsvcToolchain(Dictionary<string, string> variables, MsvcSetup? setup)
    {
        string? compiler = null;
        if (variables.TryGetValue("PATH", out string? path))
        {
            compiler = FirstExisting(path.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries).Select(directory => Path.Combine(directory.Trim('"'), "cl.exe")));
        }
        if (compiler == null)
        {
            Notes.Add("msvc: cl.exe is not on the PATH that vcvars set up" + (setup != null ? $" for {setup}." : "."));
            return null;
        }

        // cl prints its banner on standard error when run without arguments.
        ProcessResult banner = ProcessRunner.Run(compiler, Array.Empty<string>(), null, variables, TimeSpan.FromSeconds(30));
        string version = banner.StandardError.Split('\n').Select(line => line.Trim()).FirstOrDefault(line => line.Length > 0) ?? "Microsoft C/C++ compiler";
        Match number = Regex.Match(version, @"\b(\d+)\.(\d+)\.\d+");
        int compilerVersion = number.Success ? int.Parse(number.Groups[1].Value) * 100 + int.Parse(number.Groups[2].Value) : 0;
        (Version minimum, string reason) = setup != null
            ? (setup.MinimumWindows, setup.MinimumReason)
            : MsvcSetup.MinimumOf(compilerVersion, "this Visual C++ and its libraries");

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
            Setup = setup?.Name ?? "",
            Defines = setup is { WindowsXP: true } ? new[] { "_USING_V110_SDK71_" } : Array.Empty<string>(),
            MsvcVersion = compilerVersion,
            MinimumOperatingSystemVersion = minimum,
            MinimumOperatingSystemReason = reason
        };
    }
}
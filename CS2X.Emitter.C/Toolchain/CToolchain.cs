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
    /// The other CPU architectures this one compiler produces programs for when it is told to on
    /// its command line. Empty for every compiler but the Clang of Apple's build tools, which
    /// builds for both processors of a Mac (CToolchain.Apple.cs).
    /// </summary>
    public IReadOnlyList<CpuArchitecture> OtherArchitectures { get; init; } = Array.Empty<CpuArchitecture>();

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
    /// The version of a Visual C++ as "--compiler" names it (msvc-14.44): the one of its
    /// toolset, as the folder of the toolset is named (14.44.35207), which is neither the
    /// version of Visual Studio (2022, 17.14) nor the one its cl prints (19.44.35207). Empty for
    /// other compilers, and for a Visual C++ that does not say it.
    /// </summary>
    public IReadOnlyList<int> ToolsetVersion { get; init; } = Array.Empty<int>();

    /// <summary>
    /// The version of this compiler, as a version behind the name of a compiler is compared
    /// with it ("--compiler gcc-14", <see cref="CS2X.Core.Targets.CompilerVersion.Matches"/>):
    /// all the numbers the compiler itself says. For GCC and Clang they are read from the line
    /// it prints (<see cref="CBuilder.GccVersionNumbers"/>, <see cref="CBuilder.ClangVersionNumbers"/>:
    /// "Apple clang version 17.0.0" is 17.0.0), for Visual C++ they are those of its toolset
    /// (<see cref="ToolsetVersion"/>). Empty when the compiler does not say its version.
    /// </summary>
    public IReadOnlyList<int> ToolVersion => Kind switch
    {
        CCompilerKind.Msvc => ToolsetVersion,
        CCompilerKind.Gcc => CBuilder.GccVersionNumbers(this),
        _ => CBuilder.ClangVersionNumbers(this)
    };

    /// <summary>The name with the version: "gcc 14.2.0", "msvc 14.44.35207"; the name alone for a compiler that does not say its version.</summary>
    public string NameAndVersion => ToolVersion.Count == 0 ? Name : Name + " " + CS2X.Core.Targets.CompilerVersion.TextOf(ToolVersion);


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
    /// GCC is not a compiler for Windows (<see cref="CToolchainLocator.GccNotForWindows"/>). A Clang
    /// that CS2X_CLANG names and that does not use the Microsoft C libraries has no known limit.
    /// For macOS it is the oldest macOS the SDK of Apple's build tools names for itself.
    ///
    /// It is never a reason to refuse a platform: a platform below it is built by this compiler
    /// all the same, with a note (<see cref="OlderPlatformNote"/>). It only decides which Visual
    /// C++ of several a platform gets (<see cref="CToolchainLocator.Find(string, Platform)"/>).
    /// </summary>
    public Version? MinimumOperatingSystemVersion { get; init; }

    /// <summary>Why <see cref="MinimumOperatingSystemVersion"/> is what it is, for messages.</summary>
    public string MinimumOperatingSystemReason { get; init; } = "";

    public override string ToString() => $"{Name}: {Version} ({CompilerPath})";

    /// <summary>
    /// What is said when the Visual C++ that CS2X builds the platform with is not on this machine
    /// and another one builds it (<see cref="CToolchainLocator.Find(string, Platform)"/>,
    /// <see cref="MsvcSetup.ChoiceFor"/>): which one is missing, and which one is used.
    /// </summary>
    public string? ChoiceNote { get; init; }

    internal CToolchain WithNotes(string? note, string? choice)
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
            OtherArchitectures = OtherArchitectures,
            Setup = Setup,
            Defines = Defines,
            MsvcVersion = MsvcVersion,
            ToolsetVersion = ToolsetVersion,
            MinimumOperatingSystemVersion = MinimumOperatingSystemVersion,
            MinimumOperatingSystemReason = MinimumOperatingSystemReason,
            SearchNote = note,
            ChoiceNote = choice
        };
    }

    /// <summary>
    /// Why this compiler cannot produce a program for a platform, or null when it can. A platform is
    /// refused here, before anything is compiled, rather than turned into a program that would not
    /// start on the system it was made for.
    ///
    /// The version of a platform is the oldest system the program is for, and never a reason to
    /// refuse a newer compiler: the newest compiler of a machine is always allowed. A Mac's build
    /// tools name an oldest macOS for their SDK that rises with every Xcode, and the libraries of
    /// a new Visual C++ are made for Windows 10 and later; a platform older than that is built
    /// all the same, with a note (<see cref="OlderPlatformNote"/>). What refuses is another
    /// system, another processor, or a compiler that is not one for the platform at all.
    /// </summary>
    public string? CannotBuildFor(Platform of)
    {
        if (of is HostedPlatform hosted)
        {
            string compiler = CToolchainLocator.HostedName(hosted);
            if (Hosted == null)
            {
                return $"{Name} cannot build for platform '{hosted.FullName}': a program for {hosted.Description} is built with {compiler} ({CToolchainLocator.HostedDescription(hosted)}).";
            }
            if (Hosted != hosted.Code || (hosted.Architecture != null && hosted.Architecture != Architecture))
            {
                return $"{Name} cannot build for platform '{hosted.FullName}': this compiler produces {Triple}, the platform is {hosted.Description}. Its compiler is {compiler}.";
            }
            if (Tools is { Version: > 0 } tools && int.TryParse(hosted.Version, out int wanted) && tools.Version < wanted)
            {
                return $"{Name} cannot build for platform '{hosted.FullName}': the SDK in '{tools.Root}' is Pepper {tools.Version}, older than the platform.";
            }
            return null;
        }
        if (of is not NativePlatform platform) return $"{Name} cannot build for platform '{of.FullName}'.";
        if (Hosted != null)
        {
            return $"{Name} cannot build for platform '{platform.FullName}': this compiler produces programs for a hosted platform ({Triple}), the platform is {platform.Description}.";
        }

        // Whatever the GCC is: one for Windows or macOS is not looked for, and one for another system is not one for them either.
        if (Kind == CCompilerKind.Gcc && CToolchainLocator.NotFor(Name, platform) is string notForWindows) return notForWindows;
        if (OperatingSystem != platform.OperatingSystem)
        {
            return $"{Name} cannot build for platform '{platform.FullName}': this compiler produces programs for {PlatformCatalog.SystemName(OperatingSystem)}, the platform is {platform.Description}.";
        }
        if (Architecture != platform.Architecture && !OtherArchitectures.Contains(platform.Architecture))
        {
            // Visual C++ is looked up per platform (CToolchainLocator.Find(name, platform)); GCC and Clang are used as they were found.
            // (A GCC gets here for a platform that is not Windows.)
            string other = SearchNote ?? (Kind == CCompilerKind.Msvc
                ? "CToolchainLocator.Find(\"msvc\", platform) finds the Visual C++ for a platform."
                : "cs2x cannot select another architecture of a compiler yet.");
            return $"{Name} cannot build for platform '{platform.FullName}': this compiler is set up for {PlatformCatalog.ArchitectureName(Architecture)}, " +
                $"the platform is {PlatformCatalog.ArchitectureName(platform.Architecture)}. {other}";
        }
        return null;
    }

    /// <summary>True when the platform is older than <see cref="MinimumOperatingSystemVersion"/>: it is built with a note.</summary>
    public bool IsNewerThan(Platform of)
    {
        return of is NativePlatform platform && platform.OperatingSystem == OperatingSystem
            && MinimumOperatingSystemVersion != null && platform.OperatingSystemVersion < MinimumOperatingSystemVersion;
    }

    /// <summary>
    /// What is said, and not refused, about a platform that is older than the system this
    /// compiler's libraries or SDK are made for (<see cref="MinimumOperatingSystemVersion"/>), or
    /// null when there is nothing to say. The program is built for the platform all the same.
    /// On macOS Apple's Clang takes the target, and the program says of itself that it starts on
    /// that macOS. On Windows the program is given the version of the platform as every program
    /// for it is; whether it starts on a Windows that old is up to the libraries of the compiler.
    /// </summary>
    public string? OlderPlatformNote(Platform of)
    {
        if (!IsNewerThan(of) || of is not NativePlatform platform) return null;
        if (platform.OperatingSystem == OperatingSystemFamily.MacOS)
        {
            Version version = platform.OperatingSystemVersion;
            return $"platform '{platform.FullName}' is older than what {MinimumOperatingSystemReason.TrimEnd('.')}. The program is built for macOS {version.Major}.{Math.Max(0, version.Minor)} and later " +
                "all the same, as the platform says: Apple's Clang takes that target, and Apple no longer tests this SDK on a macOS that old.";
        }
        string windowsXP = platform.OperatingSystem == OperatingSystemFamily.Windows && platform.OperatingSystemVersion < new Version(6, 0)
            ? " The compiler for Windows XP is the Windows XP setup of Visual Studio 2017 (its 14.1x compiler with 'C++ Windows XP Support for VS 2017 (v141) tools', which brings Windows SDK 7.1A)."
            : "";
        return $"platform '{platform.FullName}' is older than the system the libraries of {Name} are made for: {MinimumOperatingSystemReason} " +
            $"The program is built with it all the same, and may not start on a system that old.{windowsXP}{(SearchNote != null ? " " + SearchNote : "")}";
    }
}

/// <summary>
/// Finds C compilers. Nothing is installed or changed; each compiler is looked up in the places it
/// normally lives and can be pinned with an environment variable:
///   CS2X_GCC, CS2X_CLANG  full path of the compiler executable
///   CS2X_VCVARS           full path of vcvars64.bat (MSVC); with it, that one setup is the only Visual C++
///
/// A compiler is also named with its version ("--compiler gcc-14", "clang-20", "msvc-14.29"),
/// and then it is the newest one of that version on the machine and no other
/// (<see cref="Find(string, CS2X.Core.Targets.CompilerVersion, Platform, out string?)"/>, CToolchain.Versions.cs).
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
/// on PATH, not in C:\Program Files\LLVM, not in an MSYS2 installation. It is the only Clang
/// that is supported and tested on Windows. CS2X_CLANG names any other Clang by hand, and it is
/// used as it is, whatever it produces programs for and whichever C library it uses: that is
/// the user's own choice, unsupported and untested, and nothing here is written for it. On
/// Linux Clang is found through CS2X_CLANG and PATH.
///
/// On macOS, Clang is the one Apple provides, with its build tools, and it is the only C
/// compiler there: no GCC and no other Clang is looked for or tested (CToolchain.Apple.cs).
///
/// GCC and Clang are used as they are found, each for the system and architecture it was built
/// for (the Clang of Apple's build tools for both processors of a Mac): CS2X never tells one to
/// build for another processor. Where they are looked up on PATH, the one of a name is the
/// first that builds for this machine, and a build for a platform it cannot build for looks
/// further on PATH for one that can (<see cref="CompilerSearch"/>). Visual C++ is different. A machine can have several versions side by side, each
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
    /// null: "gcc" for a Windows platform and for a macOS platform. It is asked before a
    /// compiler is looked up, so the answer is the same on a machine with a GCC and on one without.
    /// </summary>
    public static string? NotFor(string name, Platform platform)
    {
        if (!string.Equals(name, "gcc", StringComparison.OrdinalIgnoreCase)) return null;
        if (platform is NativePlatform { OperatingSystem: OperatingSystemFamily.MacOS }) return $"gcc cannot build for platform '{platform.FullName}': {GccNotForMacOS}";
        if (platform is not NativePlatform { OperatingSystem: OperatingSystemFamily.Windows }) return null;
        return $"gcc cannot build for platform '{platform.FullName}': {GccNotForWindows}";
    }

    /// <summary>
    /// The compilers of this machine, one of each name, in the order gcc, clang, msvc: of the
    /// GCCs and Clangs on PATH the first that builds for this machine. On Windows and on macOS
    /// there is no gcc among them. <see cref="FindOthers"/> has the rest.
    /// </summary>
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
    /// The compiler of this name for a platform. For "msvc" that is the Visual C++ the Windows
    /// of the platform is built with (<see cref="MsvcSetup.ChoiceFor"/>: Visual Studio 2017 for
    /// Windows XP and Vista, Visual Studio 2019 for Windows 7 and 8, the newest for Windows 10
    /// and 11). Where the machine does not have that one, it is the newest Visual C++ whose
    /// libraries are made for the platform's Windows version, for its architecture, with a note
    /// that says which one is missing (<see cref="CToolchain.ChoiceNote"/>); when the machine
    /// has none of those either, it is the newest Visual C++ for the architecture, which builds
    /// the platform with a note (<see cref="CToolchain.OlderPlatformNote"/>). For
    /// GCC and Clang it is the one <see cref="Find(string)"/> returns when that one builds for
    /// the platform, and otherwise the first one further on in the lookup that does
    /// (<see cref="CompilerSearch"/>). When there is none it is the compiler as
    /// <see cref="Find(string)"/> returns it; <see cref="CToolchain.CannotBuildFor"/> then says
    /// why it cannot build.
    /// </summary>
    public static CToolchain? Find(string name, Platform of)
    {
        if (of is HostedPlatform hosted && string.Equals(name, HostedName(hosted), StringComparison.OrdinalIgnoreCase)) return FindHosted(hosted);
        if (of is not NativePlatform platform) return Find(name);
        CToolchain? found = Find(name);
        if (found == null) return null;
        MsvcSetup.Choice? wanted = found.Kind == CCompilerKind.Msvc ? MsvcSetup.ChoiceFor(platform) : null;
        if (wanted == null && found.CannotBuildFor(platform) == null && !(found.Kind == CCompilerKind.Msvc && found.IsNewerThan(platform))) return found;

        lock (Gate)
        {
            // GCC and Clang: another one of the name, further on in the lookup, that builds for the platform.
            if (found.Kind != CCompilerKind.Msvc) return SearchOf(found.Kind)?.For(platform) ?? found;
            if (_setups == null || platform.OperatingSystem != OperatingSystemFamily.Windows) return found;
            string architecture = PlatformCatalog.ArchitectureName(platform.Architecture);

            // The Visual C++ this Windows is built with, where the machine has it.
            string? missing = null;
            if (wanted != null && _setups.Count > 0)
            {
                foreach (MsvcSetup setup in _setups)
                {
                    if (!wanted.Is(setup, platform)) continue;
                    CToolchain? toolchain = ToolchainOf(setup);
                    if (toolchain != null) return toolchain;
                }
                missing = wanted.Missing(platform);
            }

            // Otherwise the newest Visual C++ whose libraries are made for that Windows; without one, the newest for the architecture.
            foreach (MsvcSetup setup in _setups)
            {
                if (setup.Architecture != platform.Architecture || setup.MinimumWindows > platform.OperatingSystemVersion) continue;
                CToolchain? toolchain = ToolchainOf(setup);
                if (toolchain != null) return missing == null ? toolchain : toolchain.WithNotes(toolchain.SearchNote, $"{missing} The program is built with {setup.Name} instead.");
            }

            // Nothing serves the platform: say what was looked at.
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
                note = $"No other Visual C++ on this machine has libraries for {architecture} programs on a Windows that old.";
                string? unusable = Notes.FirstOrDefault(text => text.Contains("Windows XP", StringComparison.Ordinal));
                if (unusable != null && platform.OperatingSystemVersion < new Version(6, 0)) note += " " + unusable.Substring("msvc: ".Length);
                foreach (MsvcSetup setup in _setups)
                {
                    if (setup.Architecture != platform.Architecture || setup.WindowsXP) continue;
                    CToolchain? newest = ToolchainOf(setup);
                    if (newest != null) return newest.WithNotes(note, missing == null ? null : $"{missing} The program is built with {setup.Name} instead.");
                }
            }
            return found.WithNotes(note, missing);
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
    /// The Visual C++ setup a platform is built with (<see cref="MsvcSetup.ChoiceFor"/>), or, where
    /// the machine does not have that one, the newest whose libraries are made for it; null without either. Unlike
    /// <see cref="Find(string, Platform)"/> this does not set a compiler up, and it names none
    /// for a platform that is then built by a newer one with a note.
    /// </summary>
    public static MsvcSetup? MsvcSetupFor(Platform of)
    {
        if (of is not NativePlatform platform || platform.OperatingSystem != OperatingSystemFamily.Windows) return null;
        MsvcSetup.Choice? wanted = MsvcSetup.ChoiceFor(platform);
        return (wanted == null ? null : MsvcSetups.FirstOrDefault(setup => wanted.Is(setup, platform)))
            ?? MsvcSetups.FirstOrDefault(setup => setup.Architecture == platform.Architecture && setup.MinimumWindows <= platform.OperatingSystemVersion);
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
        // On macOS nothing is looked for and nothing is missing: GCC is not a compiler for the platforms a Mac builds for.
        if (IsMacOS) return null;

        // On Windows nothing is missing either, and only the first gcc of its PATH is looked at, to say why it is not used:
        // GCC is not a compiler for the platforms a Windows machine builds for.
        _gccSearch = new CompilerSearch(CCompilerKind.Gcc, Environment.GetEnvironmentVariable("CS2X_GCC"), OnPathAs("gcc"), !IsWindows, PlatformCatalog.Host(), Notes,
            IsWindows ? "" : "gcc: not found on PATH (set CS2X_GCC to its full path).", IsWindows ? null : OnPathWithVersion("gcc"));
        return _gccSearch.ForMachine();
    }

    /// <summary>
    /// True for the target triple (-dumpmachine) of a compiler whose programs are Windows programs,
    /// such as "x86_64-w64-mingw32" or "x86_64-pc-windows-msvc". A GCC with such a triple is not
    /// used. A Clang with one is a compiler for Windows.
    /// </summary>
    public static bool ProducesWindowsPrograms(string triple)
    {
        string lower = triple.ToLowerInvariant();
        return lower.Contains("mingw") || lower.Contains("windows") || lower.Contains("cygwin") || lower.Contains("msys");
    }

    private static CToolchain? FindClang()
    {
        string? pinned = Environment.GetEnvironmentVariable("CS2X_CLANG");

        // The Clang of Apple, and no other: PATH is not looked at. Only CS2X_CLANG names another one.
        if (IsMacOS && string.IsNullOrEmpty(pinned)) return FindAppleClang();

        var candidates = new List<string>();
        if (IsWindows)
        {
            // The Clang of Microsoft, and no other: PATH, C:\Program Files\LLVM and MSYS2 are not looked at.
            string? visualStudio = FindVisualStudio();
            if (visualStudio != null)
            {
                // Visual Studio has one Clang for each processor it runs on, and each builds for its own: on an
                // ARM64 machine the one for ARM64 is the compiler of the machine, and the one for x64 is not looked at.
                candidates.AddRange(ClangFilesOf(visualStudio));
            }
        }

        // Whatever it is: the one of Visual Studio, or the one CS2X_CLANG names, which is used as it is. Elsewhere every
        // clang of PATH, in its order: the first one that builds for the machine, and for a platform the first one that builds for it.
        bool onPath = !IsWindows && !IsMacOS;
        _clangSearch = new CompilerSearch(CCompilerKind.Clang, pinned, onPath ? OnPathAs("clang") : candidates, onPath, PlatformCatalog.Host(), Notes,
            IsWindows
                ? "clang: not found in Visual Studio (its component 'C++ Clang tools for Windows' installs it). CS2X_CLANG names any other Clang by its full path; such a Clang is not supported and not tested."
                : IsMacOS ? $"clang: '{pinned}', which CS2X_CLANG names, does not exist."
                : "clang: not found on PATH (set CS2X_CLANG to its full path).",
            onPath ? OnPathWithVersion("clang") : IsWindows ? ClangOfEveryVisualStudio() : null);
        return _clangSearch.ForMachine();
    }

    /// <summary>The files the Clang of a Visual Studio installation may be, in the order they are looked at: the first that exists is its Clang.</summary>
    private static IEnumerable<string> ClangFilesOf(string visualStudio)
    {
        if (RuntimeInformation.OSArchitecture == Architecture.Arm64) yield return Path.Combine(visualStudio, "VC", "Tools", "Llvm", "ARM64", "bin", "clang.exe");
        yield return Path.Combine(visualStudio, "VC", "Tools", "Llvm", "x64", "bin", "clang.exe");
        yield return Path.Combine(visualStudio, "VC", "Tools", "Llvm", "bin", "clang.exe");
    }

    /// <summary>
    /// The Clang of every Visual Studio installation of the machine, one file for each that has
    /// one: what a Clang that is named with its version is looked for in (clang-19), where the
    /// name alone is the one of the newest installation. Still the Clang of Microsoft and no
    /// other. Asking this runs vswhere, so it is asked only for such a lookup.
    /// </summary>
    private static IEnumerable<string> ClangOfEveryVisualStudio()
    {
        foreach ((string path, string _) in MsvcSetup.FindInstallations())
        {
            if (ClangFilesOf(path).FirstOrDefault(File.Exists) is string file) yield return file;
        }
    }

    private static IReadOnlyList<MsvcSetup>? _setups;
    private static readonly Dictionary<MsvcSetup, CToolchain?> SetupToolchains = new();

    /// <summary>
    /// A GCC or Clang with what it builds for: read from its target triple and, for Windows, from
    /// its predefined macros. A compiler for Windows is a Clang here (<see cref="FindGcc"/>): the
    /// one for the MSVC environment, which uses the Microsoft C libraries, or whatever Clang
    /// CS2X_CLANG names, about which nothing more is asked.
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
            lower.StartsWith("riscv64", StringComparison.Ordinal) ? CpuArchitecture.RiscV64 :
            CpuArchitecture.Other;

        OperatingSystemFamily system =
            ProducesWindowsPrograms(triple) ? OperatingSystemFamily.Windows :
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

            // A Clang with another C library (one CS2X_CLANG names) says nothing of the kind, and no limit is assumed for it.
            if (match.Success || lower.Contains("msvc"))
            {
                (minimum, reason) = MsvcSetup.MinimumOf(match.Success ? int.Parse(match.Groups[1].Value) : 0, "the Microsoft C libraries this Clang uses");
            }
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

        // The version of the toolset: the one of its folder; for a pinned one what vcvars says, and where it says
        // nothing what cl prints, which is the toolset's with 19 for its 14.
        IReadOnlyList<int>? toolset = setup != null ? CS2X.Core.Targets.CompilerVersion.PartsOf(setup.ToolsVersion.ToString())
            : variables.TryGetValue("VCToolsVersion", out string? said) ? CS2X.Core.Targets.CompilerVersion.PartsOf(said.Trim()) : null;
        if (toolset == null && Regex.Match(version, @"\b(\d+)\.(\d+)\.(\d+)") is { Success: true } printed)
        {
            toolset = new[] { int.Parse(printed.Groups[1].Value) - 5, int.Parse(printed.Groups[2].Value), int.Parse(printed.Groups[3].Value) };
        }

        variables.TryGetValue("VSCMD_ARG_TGT_ARCH", out string? targetArchitecture);
        return new CToolchain(CCompilerKind.Msvc, compiler, version, variables)
        {
            ToolsetVersion = toolset ?? Array.Empty<int>(),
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
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text.Json;
using System.Text.RegularExpressions;
using CS2X.Core.Platforms;

namespace CS2X.Emitter.C.Toolchain;

/// <summary>
/// One way a Visual C++ on this machine can be used: one compiler version of one Visual Studio
/// installation, for one CPU architecture, with the Windows libraries that go with it.
///
/// A machine can have several. Visual Studio installations exist side by side, each has one or
/// more compiler versions ("toolsets", VC\Tools\MSVC\14.xx), and each toolset has a compiler and
/// libraries per architecture, as far as they were installed. Which Windows a setup can produce
/// programs for is a property of its libraries, from Supported Platforms (Microsoft C++):
///
///   toolset           Visual Studio   oldest Windows
///   14.50 and later   2026            Windows 10      "Visual Studio 2026 18.0 and later no longer support
///                                                     targeting Windows 7/8/8.1"
///   14.30 to 14.4x    2022            Windows 7       "Visual Studio 2022 17.0 and later no longer support
///                                                     targeting Windows Vista"
///   14.10 to 14.2x    2017, 2019      Windows Vista
///   14.1x, XP setup   2017            Windows XP      x86: 5.1 with Service Pack 3; x64: 5.2 with Service Pack 2
///
/// The Windows XP setup is what Visual Studio calls the v141_xp platform toolset (Configuring
/// Programs for Windows XP): the Visual Studio 2017 compiler and its libraries, the headers and
/// libraries of Windows SDK 7.1A instead of those of the Windows 10 SDK, the macro
/// _USING_V110_SDK71_, and a subsystem version of 5.01 (x86) or 5.02 (x64). Visual Studio builds
/// it with Universal CRT 10.0.10240.0. CS2X uses that version when it is installed and otherwise
/// the newest one up to 10.0.19041.0, which was checked here: a program linked with it imports
/// nothing Windows XP lacks. A newer Universal CRT is refused, because it does: a program linked
/// with 10.0.26100.0 imports FlsAlloc and InitializeCriticalSectionEx, which Windows XP does not
/// have, and would not start there.
/// </summary>
public sealed class MsvcSetup
{
    /// <summary>
    /// A setup by what it is. The setups of this machine are found (<see cref="FindAll"/>); one
    /// that is made by hand is for asking what would be chosen from a list of setups that is
    /// not the one of this machine (<see cref="Named"/>, <see cref="InOrderFor"/>), and it sets
    /// up no compiler.
    /// </summary>
    public MsvcSetup(string installationPath, string product, Version toolsVersion, CpuArchitecture architecture, bool windowsXP)
    {
        InstallationPath = installationPath;
        Product = product;
        ToolsVersion = toolsVersion;
        Architecture = architecture;
        WindowsXP = windowsXP;
        (MinimumWindows, MinimumReason) = Minimum(toolsVersion, architecture, windowsXP);
    }

    /// <summary>The Visual Studio installation directory.</summary>
    public string InstallationPath { get; }

    /// <summary>"Visual Studio 2022".</summary>
    public string Product { get; }

    /// <summary>The version of the compiler and its libraries, as its directory is named: 14.44.35207.</summary>
    public Version ToolsVersion { get; }

    /// <summary>The architecture it produces programs for.</summary>
    public CpuArchitecture Architecture { get; }

    /// <summary>The Windows XP setup: Windows SDK 7.1A and an old Universal CRT instead of the Windows 10 SDK.</summary>
    public bool WindowsXP { get; }

    /// <summary>The Universal CRT version of the Windows XP setup; null otherwise (the Visual Studio default is used).</summary>
    public string? UniversalCrt { get; internal set; }

    /// <summary>The oldest Windows this setup produces programs for.</summary>
    public Version MinimumWindows { get; }

    /// <summary>Why, for messages.</summary>
    public string MinimumReason { get; }

    internal string VcvarsAll => Path.Combine(InstallationPath, "VC", "Auxiliary", "Build", "vcvarsall.bat");
    internal bool IsDefaultToolset { get; init; }
    internal string? WindowsSdk71A { get; init; }

    /// <summary>The compiler's own version number, _MSC_VER: 1944 for toolset 14.44.</summary>
    public int CompilerVersion => 1900 + ToolsVersion.Minor;

    /// <summary>One line for people.</summary>
    public string Name =>
        $"Visual C++ {ToolsVersion} ({Product})" +
        (WindowsXP ? $", Windows XP setup (Windows SDK 7.1A, Universal CRT {UniversalCrt ?? "not found"})" : "");

    public override string ToString() => $"{Name}, {PlatformCatalog.ArchitectureName(Architecture)}";

    private static readonly Version WindowsXP32 = new(5, 1);
    private static readonly Version WindowsXP64 = new(5, 2);
    private static readonly Version WindowsVista = new(6, 0);
    private static readonly Version Windows7 = new(6, 1);
    private static readonly Version Windows10 = new(10, 0);

    private static (Version, string) Minimum(Version tools, CpuArchitecture architecture, bool windowsXP)
    {
        if (windowsXP)
        {
            return architecture == CpuArchitecture.X86
                ? (WindowsXP32, "the Windows XP setup of Visual Studio 2017 produces programs for Windows XP (Service Pack 3) and later.")
                : (WindowsXP64, "the Windows XP setup of Visual Studio 2017 produces 64-bit programs for Windows XP Professional x64 Edition (Service Pack 2) and later.");
        }
        return MinimumOf(1900 + tools.Minor, "this Visual C++ and its libraries");
    }

    /// <summary>The oldest Windows a Microsoft C compiler version (_MSC_VER: 1952 for 19.52) and its libraries produce programs for.</summary>
    internal static (Version Minimum, string Reason) MinimumOf(int compilerVersion, string what)
    {
        if (compilerVersion >= 1950)
        {
            return (Windows10, $"{what} (MSVC Build Tools 14.50 or later, compiler version 19.50 or later) produce programs for Windows 10 and later only. An older Visual C++ can build for Windows 7.");
        }
        if (compilerVersion >= 1930)
        {
            return (Windows7, $"{what} (Visual Studio 2022, compiler version 19.30 to 19.4x) produce programs for Windows 7 and later.");
        }
        return (WindowsVista, $"{what} (Visual Studio 2019 or older, compiler version before 19.30) produce programs for Windows Vista and later.");
    }

    // ---- The Visual C++ of a platform ------------------------------------------------------

    /// <summary>
    /// The Visual C++ a Windows platform is built with (a decision of the owner):
    ///
    ///   platform             Visual Studio   toolset
    ///   win-xp, win-vista    2017            14.1x; for win-xp its Windows XP setup
    ///   win-7, win-8         2019            14.2x
    ///   win-10, win-11       the newest on the machine: no choice is made, and this is null
    ///
    /// Each is a Visual Studio of the time of its Windows, whose libraries are made for it, so
    /// a program for an older Windows is built and tested with what was used for that Windows.
    /// It is the first choice and no more: where the machine does not have it, another Visual
    /// C++ builds the platform and the build says which one is missing
    /// (CToolchainLocator.Find(string, Platform)). An older Windows than XP gets its entry here
    /// when it becomes a platform.
    /// </summary>
    public static Choice? ChoiceFor(Platform of)
    {
        if (of is not NativePlatform platform || platform.OperatingSystem != OperatingSystemFamily.Windows) return null;
        if (platform.OperatingSystemVersion < Windows7) return new Choice("Visual Studio 2017", 10, 19);
        if (platform.OperatingSystemVersion < Windows10) return new Choice("Visual Studio 2019", 20, 29);
        return null;
    }

    /// <summary>One row of <see cref="ChoiceFor"/>: a Visual Studio by its name and the toolsets it has (14.10 to 14.19).</summary>
    public sealed class Choice
    {
        internal Choice(string product, int firstMinor, int lastMinor)
        {
            Product = product;
            FirstMinor = firstMinor;
            LastMinor = lastMinor;
        }

        /// <summary>"Visual Studio 2019".</summary>
        public string Product { get; }

        public int FirstMinor { get; }

        public int LastMinor { get; }

        /// <summary>"Visual C++ 14.2x".</summary>
        public string Toolsets => "Visual C++ 14." + (FirstMinor / 10).ToString(System.Globalization.CultureInfo.InvariantCulture) + "x";

        /// <summary>True for a setup of this Visual Studio that produces programs for the platform: its processor, and a Windows that old.</summary>
        public bool Is(MsvcSetup setup, NativePlatform platform)
        {
            return setup.ToolsVersion.Major == 14 && setup.ToolsVersion.Minor >= FirstMinor && setup.ToolsVersion.Minor <= LastMinor
                && setup.Architecture == platform.Architecture && setup.MinimumWindows <= platform.OperatingSystemVersion;
        }

        /// <summary>What is said on a machine that does not have it for the platform.</summary>
        public string Missing(NativePlatform platform)
        {
            string xp = platform.OperatingSystemVersion < WindowsVista ? " with its Windows XP setup ('C++ Windows XP Support for VS 2017 (v141) tools')" : "";
            return $"Platform '{platform.Name}' is built with {Product} ({Toolsets}){xp}, and this machine does not have it for {PlatformCatalog.ArchitectureName(platform.Architecture)}: it is installed with the Visual Studio Installer.";
        }
    }

    // ---- The Visual C++ a version names ----------------------------------------------------

    /// <summary>The numbers of <see cref="ToolsVersion"/>, as a version behind "msvc" is compared with them: 14, 44, 35207.</summary>
    public IReadOnlyList<int> ToolsVersionNumbers => CS2X.Core.Targets.CompilerVersion.PartsOf(ToolsVersion.ToString()) ?? Array.Empty<int>();

    /// <summary>
    /// What "--compiler msvc" says its number is when it names none of this machine, for the
    /// message: the number is the one of the toolset, which is the one thing of the three that
    /// names a compiler and its libraries.
    /// </summary>
    public const string VersionWords = "The number is the version of the compiler toolset (14.44), not the one of Visual Studio (2022, 17) or of cl (19.44).";

    /// <summary>The setups a version names (msvc-14.29: every setup of a toolset 14.29.x), in the order they are given: newest compiler first.</summary>
    public static IReadOnlyList<MsvcSetup> Named(IEnumerable<MsvcSetup> setups, CS2X.Core.Targets.CompilerVersion version)
    {
        return setups.Where(setup => version.Matches(setup.ToolsVersionNumbers)).ToList();
    }

    /// <summary>
    /// The setups among those a version names that produce programs for the processor of a
    /// Windows platform, in the order they are tried: first those whose libraries are made for
    /// the Windows of the platform, newest compiler first and of one compiler the ordinary
    /// setup before the Windows XP one (so msvc-14.16 is the Windows XP setup for win-xp and
    /// the ordinary one for win-10); then the others, which build the platform with a note
    /// (CToolchain.OlderPlatformNote), the ordinary ones first. Empty when none is for the
    /// processor. The choice a platform makes without a version (<see cref="ChoiceFor"/>) has
    /// no part in this: the version was named.
    /// </summary>
    public static IReadOnlyList<MsvcSetup> InOrderFor(IEnumerable<MsvcSetup> named, NativePlatform platform)
    {
        MsvcSetup[] forProcessor = named.Where(setup => setup.Architecture == platform.Architecture).ToArray();
        return forProcessor.Where(setup => setup.MinimumWindows <= platform.OperatingSystemVersion)
            .Concat(forProcessor.Where(setup => setup.MinimumWindows > platform.OperatingSystemVersion).OrderBy(setup => setup.WindowsXP))
            .ToList();
    }

    /// <summary>
    /// The Visual C++ versions among setups, for a message, newest first: "14.52.37025 (Visual
    /// Studio 2026); 14.44.35207 (Visual Studio 2022)". A version that two installations have
    /// is said for each.
    /// </summary>
    public static string VersionsOf(IEnumerable<MsvcSetup> setups)
    {
        return string.Join("; ", setups.Select(setup => $"{setup.ToolsVersion} ({setup.Product})").Distinct());
    }

    /// <summary>The processors each Visual C++ among setups has, for a message: "Visual C++ 14.16.27023 (Visual Studio 2017) for x64 and x86".</summary>
    public static string ProcessorsOf(IEnumerable<MsvcSetup> setups)
    {
        return string.Join("; ", setups
            .Where(setup => !setup.WindowsXP)
            .GroupBy(setup => setup.Name)
            .Select(group => group.Key + " for " + string.Join(" and ", group.Select(setup => PlatformCatalog.ArchitectureName(setup.Architecture)))));
    }

    // ---- Discovery ----------------------------------------------------------------------

    private static readonly CpuArchitecture[] Architectures = { CpuArchitecture.X64, CpuArchitecture.X86, CpuArchitecture.Arm64 };

    /// <summary>The Universal CRT versions the Windows XP setup may use: Microsoft's own choice, and the newest one checked.</summary>
    internal static readonly Version XPUniversalCrtFirst = new(10, 0, 10240, 0);
    internal static readonly Version XPUniversalCrtLast = new(10, 0, 19041, 0);

    /// <summary>
    /// Every setup found, newest compiler first. Looking is cheap (files only); the environment of
    /// a setup is captured when a toolchain is made of it. <paramref name="notes"/> receives what
    /// was found but cannot be used, and why.
    /// </summary>
    internal static IReadOnlyList<MsvcSetup> FindAll(List<string> notes)
    {
        var setups = new List<MsvcSetup>();
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) return setups;

        string? sdk71A = FindWindowsSdk71A();
        string kits = FindWindowsKits10();
        foreach ((string path, string product) in FindInstallations())
        {
            string tools = Path.Combine(path, "VC", "Tools", "MSVC");
            if (!Directory.Exists(tools) || !File.Exists(Path.Combine(path, "VC", "Auxiliary", "Build", "vcvarsall.bat"))) continue;

            string defaultFile = Path.Combine(path, "VC", "Auxiliary", "Build", "Microsoft.VCToolsVersion.default.txt");
            string defaultVersion = File.Exists(defaultFile) ? File.ReadAllText(defaultFile).Trim() : "";

            foreach (string directory in Directory.GetDirectories(tools))
            {
                if (!Version.TryParse(Path.GetFileName(directory), out Version? version)) continue;
                foreach (CpuArchitecture architecture in Architectures)
                {
                    if (!HasCompiler(directory, architecture)) continue;
                    bool isDefault = string.Equals(Path.GetFileName(directory), defaultVersion, StringComparison.OrdinalIgnoreCase);
                    setups.Add(new MsvcSetup(path, product, version, architecture, windowsXP: false) { IsDefaultToolset = isDefault });

                    // The Windows XP setup exists for the Visual Studio 2017 compiler (14.1x) only.
                    if (version.Major != 14 || version.Minor < 10 || version.Minor >= 20 || architecture == CpuArchitecture.Arm64) continue;
                    if (sdk71A == null)
                    {
                        Note(notes, $"msvc: {product} has the compiler for Windows XP ({version}), but Windows SDK 7.1A was not found; it comes with 'C++ Windows XP Support for VS 2017 (v141) tools' in the Visual Studio Installer.");
                        continue;
                    }

                    string name = PlatformCatalog.ArchitectureName(architecture);
                    string? universal = ChooseXPUniversalCrt(kits, name, out string found);
                    if (universal == null)
                    {
                        Note(notes,
                            $"msvc: the Windows XP setup of {product} ({version}, {name}) cannot be used: it needs a Universal CRT from " +
                            $"{XPUniversalCrtFirst} to {XPUniversalCrtLast}, and the ones installed are: {(found.Length > 0 ? found : "none")}. " +
                            "A program linked with a newer one imports functions Windows XP does not have. " +
                            "Windows 10 SDK 10.0.19041 can be installed with the Visual Studio Installer.");
                        continue;
                    }
                    setups.Add(new MsvcSetup(path, product, version, architecture, windowsXP: true)
                    {
                        IsDefaultToolset = isDefault,
                        WindowsSdk71A = sdk71A,
                        UniversalCrt = universal,
                        KitsRoot = kits
                    });
                }
            }
        }

        // Newest compiler first; of one compiler, the ordinary setup before the Windows XP one.
        return setups
            .OrderByDescending(setup => setup.ToolsVersion)
            .ThenBy(setup => setup.WindowsXP)
            .ToList();
    }

    internal string? KitsRoot { get; init; }

    private static void Note(List<string> notes, string note)
    {
        if (!notes.Contains(note)) notes.Add(note);
    }

    /// <summary>A toolset has an architecture when it has both the compiler and the C library for it.</summary>
    private static bool HasCompiler(string toolsDirectory, CpuArchitecture architecture)
    {
        string name = PlatformCatalog.ArchitectureName(architecture);
        if (!File.Exists(Path.Combine(toolsDirectory, "lib", name, "libcmt.lib"))) return false;
        string bin = Path.Combine(toolsDirectory, "bin");
        if (!Directory.Exists(bin)) return false;
        return Directory.GetDirectories(bin, "Host*").Any(host => File.Exists(Path.Combine(host, name, "cl.exe")));
    }

    /// <summary>The Visual Studio installations, as vswhere lists them: (directory, "Visual Studio 2022").</summary>
    internal static List<(string Path, string Product)> FindInstallations()
    {
        var installations = new List<(string, string)>();
        string programFiles = Environment.GetEnvironmentVariable("ProgramFiles(x86)") ?? @"C:\Program Files (x86)";
        string vswhere = Path.Combine(programFiles, "Microsoft Visual Studio", "Installer", "vswhere.exe");
        if (!File.Exists(vswhere)) return installations;

        ProcessResult result = ProcessRunner.Run(
            vswhere, new[] { "-all", "-prerelease", "-products", "*", "-format", "json", "-utf8" }, timeout: TimeSpan.FromSeconds(30));
        if (!result.Success) return installations;
        try
        {
            using JsonDocument document = JsonDocument.Parse(result.StandardOutput);
            foreach (JsonElement instance in document.RootElement.EnumerateArray())
            {
                if (!instance.TryGetProperty("installationPath", out JsonElement path) || path.GetString() is not { Length: > 0 } directory) continue;
                if (!Directory.Exists(directory)) continue;
                string product = instance.TryGetProperty("displayName", out JsonElement display) && display.GetString() is { Length: > 0 } text
                    ? Regex.Replace(text, @"\s+(Community|Professional|Enterprise|Build Tools|Preview)\b", "")
                    : "Visual Studio";
                installations.Add((directory, product));
            }
        }
        catch (JsonException)
        {
            // An unreadable answer is the same as no installation.
        }
        return installations;
    }

    /// <summary>Windows SDK 7.1A, which the Windows XP setup uses, or null. Its location is in the registry.</summary>
    private static string? FindWindowsSdk71A()
    {
        var candidates = new List<string>();
        if (OperatingSystem.IsWindows()) candidates.AddRange(RegistryValues(@"Microsoft\Microsoft SDKs\Windows\v7.1A", "InstallationFolder"));
        candidates.Add(Path.Combine(Environment.GetEnvironmentVariable("ProgramFiles(x86)") ?? @"C:\Program Files (x86)", "Microsoft SDKs", "Windows", "v7.1A"));
        foreach (string candidate in candidates)
        {
            if (File.Exists(Path.Combine(candidate, "Include", "Windows.h")) && File.Exists(Path.Combine(candidate, "Lib", "Kernel32.Lib")))
            {
                return candidate.TrimEnd('\\');
            }
        }
        return null;
    }

    /// <summary>The root of the Windows 10 and 11 SDKs, where the Universal CRT is.</summary>
    private static string FindWindowsKits10()
    {
        if (OperatingSystem.IsWindows())
        {
            foreach (string root in RegistryValues(@"Microsoft\Windows Kits\Installed Roots", "KitsRoot10"))
            {
                if (Directory.Exists(root)) return root.TrimEnd('\\');
            }
        }
        return Path.Combine(Environment.GetEnvironmentVariable("ProgramFiles(x86)") ?? @"C:\Program Files (x86)", "Windows Kits", "10");
    }

    [SupportedOSPlatform("windows")]
    private static IEnumerable<string> RegistryValues(string key, string value)
    {
        foreach (string software in new[] { @"SOFTWARE\Wow6432Node\", @"SOFTWARE\" })
        {
            string? text = null;
            try
            {
                using Microsoft.Win32.RegistryKey? opened = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(software + key);
                text = opened?.GetValue(value) as string;
            }
            catch (Exception exception) when (exception is System.Security.SecurityException or UnauthorizedAccessException or IOException)
            {
            }
            if (!string.IsNullOrEmpty(text)) yield return text;
        }
    }

    /// <summary>
    /// The Universal CRT version for the Windows XP setup: 10.0.10240.0 when it is installed, else
    /// the newest installed one that is not newer than 10.0.19041.0. <paramref name="found"/> lists
    /// every version that has headers and libraries for the architecture.
    /// </summary>
    private static string? ChooseXPUniversalCrt(string kits, string architecture, out string found)
    {
        var versions = new List<Version>();
        string lib = Path.Combine(kits, "Lib");
        if (Directory.Exists(lib))
        {
            foreach (string directory in Directory.GetDirectories(lib))
            {
                string name = Path.GetFileName(directory);
                if (!Version.TryParse(name, out Version? version)) continue;
                if (!File.Exists(Path.Combine(directory, "ucrt", architecture, "libucrt.lib"))) continue;
                if (!File.Exists(Path.Combine(kits, "Include", name, "ucrt", "stdio.h"))) continue;
                versions.Add(version);
            }
        }
        versions.Sort();
        found = string.Join(", ", versions);

        Version? chosen = versions.Contains(XPUniversalCrtFirst)
            ? XPUniversalCrtFirst
            : versions.LastOrDefault(version => version >= XPUniversalCrtFirst && version <= XPUniversalCrtLast);
        return chosen?.ToString();
    }

    // ---- Environment --------------------------------------------------------------------

    /// <summary>
    /// The environment the compiler of this setup runs in: what vcvarsall.bat sets up for the
    /// toolset and architecture, and for the Windows XP setup the include and library
    /// directories as the v141_xp platform toolset defines them (the compiler's own, the
    /// Universal CRT, Windows SDK 7.1A). Null with a note when it cannot be set up.
    /// </summary>
    internal Dictionary<string, string>? CaptureEnvironment(List<string> notes)
    {
        string built = PlatformCatalog.ArchitectureName(Architecture);
        string host = RuntimeInformation.OSArchitecture switch
        {
            System.Runtime.InteropServices.Architecture.X86 => "x86",
            System.Runtime.InteropServices.Architecture.Arm64 => "arm64",
            _ => "x64"
        };
        static string Spelling(string architecture) => architecture == "x64" ? "amd64" : architecture;
        string argument = host == built ? Spelling(host) : Spelling(host) + "_" + Spelling(built);

        var arguments = new List<string> { argument };
        if (!IsDefaultToolset) arguments.Add("-vcvars_ver=" + ToolsVersion.ToString(2));

        Dictionary<string, string>? variables = CaptureEnvironment(VcvarsAll, arguments);
        if (variables == null)
        {
            Note(notes, $"msvc: setting up {this} failed ('{VcvarsAll}' {string.Join(" ", arguments)}).");
            return null;
        }

        variables.TryGetValue("VCToolsInstallDir", out string? toolsDirectory);
        variables.TryGetValue("VSCMD_ARG_TGT_ARCH", out string? targetArchitecture);
        if (toolsDirectory == null
            || !string.Equals(Path.GetFileName(toolsDirectory.TrimEnd('\\')), ToolsVersion.ToString(), StringComparison.OrdinalIgnoreCase)
            || !string.Equals(targetArchitecture, built, StringComparison.OrdinalIgnoreCase))
        {
            Note(notes, $"msvc: '{VcvarsAll}' {string.Join(" ", arguments)} did not set up {this} (it chose {toolsDirectory ?? "nothing"}, {targetArchitecture ?? "no architecture"}).");
            return null;
        }

        if (WindowsXP)
        {
            string tools = toolsDirectory.TrimEnd('\\');
            string sdk = WindowsSdk71A!;
            string kits = KitsRoot!;
            variables["INCLUDE"] = string.Join(";",
                Path.Combine(tools, "include"),
                Path.Combine(kits, "Include", UniversalCrt!, "ucrt"),
                Path.Combine(sdk, "Include"));
            variables["LIB"] = string.Join(";",
                Path.Combine(tools, "lib", built),
                Path.Combine(kits, "Lib", UniversalCrt!, "ucrt", built),
                Architecture == CpuArchitecture.X86 ? Path.Combine(sdk, "Lib") : Path.Combine(sdk, "Lib", "x64"));
        }
        return variables;
    }

    /// <summary>Runs a batch file that sets up an environment and returns the variables it leaves, or null when it fails.</summary>
    internal static Dictionary<string, string>? CaptureEnvironment(string script, IEnumerable<string> scriptArguments)
    {
        // The MSVC command line tools only work inside the environment vcvars sets up. It is captured
        // once here and passed to every later compiler invocation.
        string comspec = Environment.GetEnvironmentVariable("ComSpec") ?? "cmd.exe";
        const string marker = "----CS2X-ENVIRONMENT----";
        var arguments = new List<string> { "/d", "/c", "call", script };
        arguments.AddRange(scriptArguments);
        arguments.AddRange(new[] { ">nul", "2>&1", "&&", "echo", marker, "&&", "set" });
        ProcessResult captured = ProcessRunner.Run(comspec, arguments, timeout: TimeSpan.FromMinutes(2));

        int start = captured.StandardOutput.IndexOf(marker, StringComparison.Ordinal);
        if (start < 0) return null;

        var variables = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (string line in captured.StandardOutput.Substring(start + marker.Length).Split('\n'))
        {
            int equals = line.IndexOf('=');
            if (equals <= 0) continue;
            variables[line.Substring(0, equals)] = line.Substring(equals + 1).TrimEnd('\r');
        }
        return variables;
    }
}

using System.Runtime.InteropServices;

namespace CS2X.Core.Targets;

/// <summary>
/// The targets CS2X knows by name. Adding a target is adding an entry here (and, where an emitter
/// needs to treat it specially, an entry in that emitter's own mapping); nothing else changes.
///
/// Windows profiles. Each fact is from Microsoft's documentation, named in the entry:
///
///   name      version      architectures (first is the default)   CPU baseline beyond the architecture
///   win-xp    5.1.2600     x86; x64 is version 5.2.3790           none
///   win-7     6.1          x64, x86                                none
///   win-10    10.0.10240   x64, x86, arm64                         x86: SSE2. x64: CMPXCHG16b, LAHF/SAHF, PrefetchW
///   win-11    10.0.22000   x64, arm64                              x64: SSE4.1, CMPXCHG16b, LAHF/SAHF, PrefetchW.
///                                                                  arm64: ARMv8.1 atomics
///
/// "win-10" means "win-10-x64": the name without an architecture is the architecture most machines
/// of that system have, on any host, so a command line means the same everywhere. That is x64 from
/// Windows 7 on and 32-bit x86 for Windows XP: "win-xp" means "win-xp-x86". Windows XP for x64
/// (Windows XP Professional x64 Edition) is a different system version, 5.2, the one of Windows
/// Server 2003, and so a profile of its own, "win-xp-x64". Windows 11 has no 32-bit x86 edition.
/// Windows 10 was also made for 32-bit ARM devices; that edition is not a profile.
///
/// Windows XP names no instruction set: its requirement is a Pentium at 233 MHz, so a program for
/// win-xp may not even use SSE. Microsoft's own C libraries for Windows XP (Visual Studio 2017)
/// need Service Pack 3 on x86 and Service Pack 2 on x64; that is a fact about that compiler, kept
/// with the compiler (MsvcSetup in CS2X.Emitter.C), not about the system.
///
/// What is deliberately not claimed: Windows 11 version 24H2 does not start on a CPU without
/// SSE4.2 and POPCNT, but Microsoft's published minimum for Windows 11 is SSE4.1, and "win-11"
/// covers every Windows 11 version, so the baseline stays at SSE4.1.
/// </summary>
public static class TargetCatalog
{
    private const string WindowsXPRequirements = "System requirements for Windows XP operating systems (Microsoft, KB314865): Pentium 233 MHz processor or faster; no instruction set is named. Operating System Version (Microsoft): Windows XP is 5.1";
    private const string WindowsXP64Requirements = "Operating System Version (Microsoft): Windows XP 64-Bit Edition is 5.2. Supported Platforms (Microsoft C++): Windows XP is a target for x86 and x64. No instruction set beyond x64 is named";
    private const string Windows7Requirements = "Windows 7 system requirements (Microsoft): 1 GHz or faster 32-bit (x86) or 64-bit (x64) processor; no instruction set is named";
    private const string Windows10Requirements = "Minimum Hardware Requirements for Windows 10 (Microsoft), section 3.1: x86 or x64, PAE, NX and SSE2; CMPXCHG16b, LAHF/SAHF and PrefetchW for 64-bit";
    private const string Windows11Requirements = "Minimum Hardware Requirements for Windows 11 (Microsoft, June 2021), section 3.5: x64 or ARM64, SSE4.1, CMPXCHG16b, LAHF/SAHF, PrefetchW; ARMv8.1 atomic instructions on ARM64";

    private const string WindowsOnArm = "Windows on Arm documentation (Microsoft): Windows 10 and Windows 11 run on Arm64 devices";

    private static readonly string[] None = Array.Empty<string>();

    /// <summary>Every target that has a name, defaults first within a platform.</summary>
    public static IReadOnlyList<Target> All { get; } = new Target[]
    {
        Windows("xp", "Windows XP", new Version(5, 1, 2600), CpuArchitecture.X86, None, WindowsXPRequirements, CpuArchitecture.X86),
        Windows("xp", "Windows XP Professional x64 Edition", new Version(5, 2, 3790), CpuArchitecture.X64, None, WindowsXP64Requirements, CpuArchitecture.X86),

        Windows("7", "Windows 7", new Version(6, 1), CpuArchitecture.X64, None, Windows7Requirements),
        Windows("7", "Windows 7", new Version(6, 1), CpuArchitecture.X86, None, Windows7Requirements),

        Windows("10", "Windows 10", new Version(10, 0, 10240), CpuArchitecture.X64,
            new[] { CpuFeature.Sse2, CpuFeature.Cmpxchg16b, CpuFeature.LahfSahf, CpuFeature.PrefetchW }, Windows10Requirements),
        Windows("10", "Windows 10", new Version(10, 0, 10240), CpuArchitecture.X86, new[] { CpuFeature.Sse2 }, Windows10Requirements),
        Windows("10", "Windows 10", new Version(10, 0, 10240), CpuArchitecture.Arm64, None, WindowsOnArm),

        Windows("11", "Windows 11", new Version(10, 0, 22000), CpuArchitecture.X64,
            new[] { CpuFeature.Sse2, CpuFeature.Sse41, CpuFeature.Cmpxchg16b, CpuFeature.LahfSahf, CpuFeature.PrefetchW }, Windows11Requirements),
        Windows("11", "Windows 11", new Version(10, 0, 22000), CpuArchitecture.Arm64, new[] { CpuFeature.ArmV81Atomics }, Windows11Requirements)
    };

    /// <summary>The names "cs2x --target" accepts, in catalog order.</summary>
    public static IReadOnlyList<string> Names { get; } = All.Select(target => target.Name).ToArray();

    /// <summary>
    /// The target with this name, or null. Case does not matter, and the default architecture may be
    /// spelled out: "win-11-x64" is "win-11", "win-xp-x86" is "win-xp".
    /// </summary>
    public static Target? Find(string name)
    {
        foreach (Target target in All)
        {
            if (string.Equals(target.Name, name, StringComparison.OrdinalIgnoreCase)) return target;
            if (target is NativePlatformTarget { Variant: null } platform
                && string.Equals(platform.Name + "-" + ArchitectureName(platform.Architecture), name, StringComparison.OrdinalIgnoreCase))
            {
                return target;
            }
        }
        return null;
    }

    /// <summary>
    /// The target used when none is named: the machine CS2X runs on.
    ///
    /// The host maps to the newest profile that is not newer than its operating system, for its own
    /// CPU architecture: Windows 11 (build 22000 or later) is win-11, any other Windows 10 is win-10,
    /// Windows 7, 8 and 8.1 are win-7, Windows XP and Vista are win-xp (32-bit) or win-xp-x64. Only
    /// the operating system version is looked at, never the CPU model: the program runs on every
    /// machine that can run that system, not just this one.
    /// A host without a profile (Linux, macOS) gets a description of itself with no CPU features.
    /// </summary>
    public static NativePlatformTarget Host()
    {
        OperatingSystemFamily family =
            RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? OperatingSystemFamily.Windows :
            RuntimeInformation.IsOSPlatform(OSPlatform.Linux) ? OperatingSystemFamily.Linux :
            RuntimeInformation.IsOSPlatform(OSPlatform.OSX) ? OperatingSystemFamily.MacOS :
            OperatingSystemFamily.Other;

        CpuArchitecture architecture = RuntimeInformation.OSArchitecture switch
        {
            Architecture.X64 => CpuArchitecture.X64,
            Architecture.X86 => CpuArchitecture.X86,
            Architecture.Arm64 => CpuArchitecture.Arm64,
            _ => CpuArchitecture.Other
        };

        return ForHost(family, Environment.OSVersion.Version, architecture, IntPtr.Size * 8, BitConverter.IsLittleEndian ? Endianness.Little : Endianness.Big);
    }

    /// <summary>The mapping of <see cref="Host"/>, for a host described by the caller.</summary>
    public static NativePlatformTarget ForHost(OperatingSystemFamily family, Version version, CpuArchitecture architecture, int pointerBits, Endianness endianness)
    {
        NativePlatformTarget? best = null;
        foreach (NativePlatformTarget profile in All.OfType<NativePlatformTarget>())
        {
            if (profile.OperatingSystem != family || profile.Architecture != architecture) continue;
            if (profile.OperatingSystemVersion > Normalize(version)) continue;
            if (best == null || profile.OperatingSystemVersion > best.OperatingSystemVersion) best = profile;
        }
        if (best != null) return best;

        string name = family switch
        {
            OperatingSystemFamily.Windows => "win",
            OperatingSystemFamily.Linux => "linux",
            OperatingSystemFamily.MacOS => "macos",
            OperatingSystemFamily.ClassicMacOS => "classic_mac",
            _ => "host"
        };
        ExecutableFormat format = family switch
        {
            OperatingSystemFamily.Windows => ExecutableFormat.PE,
            OperatingSystemFamily.Linux => ExecutableFormat.Elf,
            OperatingSystemFamily.MacOS => ExecutableFormat.MachO,
            _ => ExecutableFormat.Other
        };
        string versionText = version.Major + "." + Math.Max(0, version.Minor);
        return new NativePlatformTarget(
            name, versionText, architecture == CpuArchitecture.X64 ? null : ArchitectureName(architecture),
            $"this machine ({family} {versionText}, {ArchitectureName(architecture)}); CS2X has no profile for it",
            family, version, architecture, pointerBits, endianness, None, format);
    }

    public static string ArchitectureName(CpuArchitecture architecture) => architecture switch
    {
        CpuArchitecture.X86 => "x86",
        CpuArchitecture.X64 => "x64",
        CpuArchitecture.Arm64 => "arm64",
        CpuArchitecture.PowerPC => "ppc",
        _ => "other"
    };

    /// <summary>System.Version compares a missing build number as less than zero; make it zero.</summary>
    private static Version Normalize(Version version)
    {
        return new Version(version.Major, Math.Max(0, version.Minor), Math.Max(0, version.Build));
    }

    private static NativePlatformTarget Windows(
        string version, string product, Version systemVersion, CpuArchitecture architecture, string[] cpuFeatures, string source,
        CpuArchitecture defaultArchitecture = CpuArchitecture.X64)
    {
        // The default architecture of a Windows version is not part of the name.
        string? variant = architecture == defaultArchitecture ? null : ArchitectureName(architecture);
        return new NativePlatformTarget(
            "win", version, variant, product + ", " + ArchitectureName(architecture),
            OperatingSystemFamily.Windows, Normalize(systemVersion),
            architecture, architecture == CpuArchitecture.X86 ? 32 : 64, Endianness.Little,
            cpuFeatures, ExecutableFormat.PE, new[] { source });
    }
}

/// <summary>What an emitter tells CS2X about itself, so that a target can be matched to an emitter.</summary>
public sealed class EmitterInfo
{
    private readonly Func<Target, bool> _supports;

    public EmitterInfo(string name, string supportedTargets, Func<Target, bool> supports)
    {
        Name = name;
        SupportedTargets = supportedTargets;
        _supports = supports;
    }

    /// <summary>The emitter's name: "C".</summary>
    public string Name { get; }

    /// <summary>The targets it supports, in words: "native platforms".</summary>
    public string SupportedTargets { get; }

    public bool Supports(Target target) => _supports(target);

    /// <summary>
    /// The first emitter that supports the target. When there is none, null, and
    /// <paramref name="error"/> says so in a form fit for the user.
    /// </summary>
    public static EmitterInfo? Select(IEnumerable<EmitterInfo> emitters, Target target, out string? error)
    {
        var all = emitters.ToList();
        foreach (EmitterInfo emitter in all)
        {
            if (emitter.Supports(target))
            {
                error = null;
                return emitter;
            }
        }

        string available = all.Count == 0
            ? "This cs2x has no emitters."
            : "Available: " + string.Join("; ", all.Select(emitter => $"the {emitter.Name} emitter, for {emitter.SupportedTargets}")) + ".";
        error = $"No emitter supports target '{target.Name}' ({target.KindName}). {available}";
        return null;
    }
}

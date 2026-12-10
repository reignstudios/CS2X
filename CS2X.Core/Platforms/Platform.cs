namespace CS2X.Core.Platforms;

/// <summary>
/// What a program runs on: what "cs2x --platform" names. The user names the platform, and the
/// target (the output, "cs2x --target": CS2X.Core.Targets.Target) decides for itself what is best
/// for it (language level, flags, API use, ...).
///
/// A platform is a name, a version and a kind, and nothing here belongs to one target. A kind is
/// a subclass with the facts of that kind: an operating system and a CPU exist for native
/// platforms only (<see cref="NativePlatform"/>, the one kind there is). Another kind of
/// platform is another subclass, and a target says which platforms it supports.
///
/// Names have the form family-version, or family-version-variant:
///   win-11, win-10-x86     Windows 11; Windows 10 on 32-bit x86
///   classic_mac-os9        (future example) Mac OS 9
/// The family may contain "_" but no "-". For a native platform the variant is the CPU
/// architecture, left out for the one most machines of that platform have.
///
/// A language is not a platform: C, and later a shader language such as HLSL 5.0, are targets.
/// </summary>
public abstract class Platform
{
    protected Platform(string family, string version, string description, string? variant = null)
    {
        if (family.Length == 0 || family.Contains('-')) throw new ArgumentException("A platform family is not empty and has no '-'.", nameof(family));
        if (version.Length == 0 || version.Contains('-')) throw new ArgumentException("A platform version is not empty and has no '-'.", nameof(version));
        if (variant != null && (variant.Length == 0 || variant.Contains('-'))) throw new ArgumentException("A platform variant is not empty and has no '-'.", nameof(variant));

        Family = family;
        Version = version;
        Variant = variant;
        Description = description;
    }

    /// <summary>The platform without its version: "win", "classic_mac".</summary>
    public string Family { get; }

    /// <summary>The version as it is written in the name: "11", "os9".</summary>
    public string Version { get; }

    /// <summary>The part after the version, or null: "x86" in "win-10-x86".</summary>
    public string? Variant { get; }

    /// <summary>One line for people: "Windows 11, x64".</summary>
    public string Description { get; }

    /// <summary>The name the user gives to "cs2x --platform".</summary>
    public string Name => Family + "-" + Version + (Variant == null ? "" : "-" + Variant);

    /// <summary>The kind in words, for messages: "native platform".</summary>
    public abstract string KindName { get; }

    public override string ToString() => Name;
}

public enum OperatingSystemFamily
{
    Windows,
    Linux,
    MacOS,

    /// <summary>Mac OS 9 and earlier. No profile yet; a legacy platform the model must be able to describe.</summary>
    ClassicMacOS,
    Other
}

public enum CpuArchitecture
{
    X86,
    X64,
    Arm64,
    PowerPC,
    Other
}

public enum Endianness
{
    Little,
    Big
}

public enum ExecutableFormat
{
    /// <summary>Portable Executable: Windows.</summary>
    PE,
    Elf,
    MachO,

    /// <summary>Preferred Executable Format: classic Mac OS on PowerPC.</summary>
    Pef,
    Other
}

/// <summary>
/// Instruction-set features a platform guarantees beyond the base of its CPU architecture, named as
/// the platform's own documentation names them. An emitter may use a feature only when the platform
/// lists it: the baseline is never raised above what the platform guarantees.
/// </summary>
public static class CpuFeature
{
    public const string Sse2 = "sse2";
    public const string Sse41 = "sse4.1";
    public const string Cmpxchg16b = "cmpxchg16b";
    public const string LahfSahf = "lahf-sahf";
    public const string PrefetchW = "prefetchw";

    /// <summary>The atomic instructions of ARMv8.1 (Large System Extensions).</summary>
    public const string ArmV81Atomics = "armv8.1-atomics";
}

/// <summary>What a platform offers for running several threads of one program.</summary>
public enum ThreadSupport
{
    /// <summary>No threads of any kind: a program has one flow of control.</summary>
    None,

    /// <summary>
    /// Threads that only hand over where the program lets them (cooperative), such as the Thread
    /// Manager of classic Mac OS: nothing runs at the same time and nothing is interrupted.
    /// </summary>
    Cooperative,

    /// <summary>Threads the system schedules and may run at the same time on several processors.</summary>
    Preemptive
}

/// <summary>
/// An operating system at a version on a CPU architecture: the facts about the platform itself.
/// Nothing here says how any emitter uses them.
/// </summary>
public sealed class NativePlatform : Platform
{
    public NativePlatform(
        string family, string version, string? variant, string description,
        OperatingSystemFamily operatingSystem, Version operatingSystemVersion,
        CpuArchitecture architecture, int pointerBits, Endianness endianness,
        IReadOnlyList<string> cpuFeatures, ExecutableFormat executableFormat,
        IReadOnlyList<string>? sources = null)
        : base(family, version, description, variant)
    {
        OperatingSystem = operatingSystem;
        OperatingSystemVersion = operatingSystemVersion;
        Architecture = architecture;
        PointerBits = pointerBits;
        Endianness = endianness;
        CpuFeatures = cpuFeatures;
        ExecutableFormat = executableFormat;
        Sources = sources ?? Array.Empty<string>();
        Threads = operatingSystem switch
        {
            OperatingSystemFamily.Windows or OperatingSystemFamily.Linux or OperatingSystemFamily.MacOS => ThreadSupport.Preemptive,
            OperatingSystemFamily.ClassicMacOS => ThreadSupport.Cooperative,
            _ => ThreadSupport.None
        };
    }

    public override string KindName => "native platform";

    /// <summary>
    /// What the platform has for threads. It follows from the operating system unless a profile
    /// says otherwise: Windows (every version CS2X has a profile for), Linux and macOS schedule
    /// threads themselves. An emitter decides what a program's threads become on the platform;
    /// where the platform has none that run at the same time, they have to be emulated.
    /// </summary>
    public ThreadSupport Threads { get; init; }

    public OperatingSystemFamily OperatingSystem { get; }

    /// <summary>
    /// The oldest version of the operating system the program must run on, as the system numbers
    /// itself: 6.1 for Windows 7, 10.0.22000 for Windows 11.
    /// </summary>
    public Version OperatingSystemVersion { get; }

    public CpuArchitecture Architecture { get; }

    /// <summary>The size of a pointer, in bits: 32 or 64.</summary>
    public int PointerBits { get; }

    public Endianness Endianness { get; }

    /// <summary>
    /// The CPU baseline: what every machine that runs this operating system version has beyond the
    /// base of the architecture (<see cref="CpuFeature"/>). Empty means the base only.
    /// </summary>
    public IReadOnlyList<string> CpuFeatures { get; }

    public ExecutableFormat ExecutableFormat { get; }

    /// <summary>Where the facts of this profile come from.</summary>
    public IReadOnlyList<string> Sources { get; }

    public bool Has(string cpuFeature) => CpuFeatures.Contains(cpuFeature);
}

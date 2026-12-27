using System.Globalization;

namespace CS2X.Emitter.Metal;

/// <summary>
/// A version of the Metal Shading Language (MSL) a shader is written for, and what follows from
/// it. A version is named "msl-2.3", and it is the language of the Metal of the same number:
/// MSL 2.3 came with Metal 2.3, which is macOS 11.
///
/// Every version a Mac has is there, from MSL 1.1 (OS X 10.11, the first macOS with Metal) on.
/// MSL 1.0 is of iOS alone and is no version here. The table was taken from the header of
/// Metal (MTLLanguageVersion) and from what Apple's compiler takes as "-std=", and was held to
/// the specification of MSL 4.1.
///
/// The language is C++ with the types of shaders, and it changed little between its versions:
/// what a shader of CS2X is written with is in all of them but the integers of 64 bits, whose
/// functions the compiler has from MSL 2.3 on, and one function of bits (reverse_bits, MSL
/// 2.1). What a version has nothing for is refused by the analyzer.
/// </summary>
public sealed class MetalVersion
{
    private MetalVersion(int major, int minor, string firstMacOS)
    {
        Major = major;
        Minor = minor;
        FirstMacOS = Version.Parse(firstMacOS);
    }

    /// <summary>Every version there is, in rising order.</summary>
    public static IReadOnlyList<MetalVersion> All { get; } = new[]
    {
        new MetalVersion(1, 1, "10.11"),
        new MetalVersion(1, 2, "10.12"),
        new MetalVersion(2, 0, "10.13"),
        new MetalVersion(2, 1, "10.14"),
        new MetalVersion(2, 2, "10.15"),
        new MetalVersion(2, 3, "11.0"),
        new MetalVersion(2, 4, "12.0"),
        new MetalVersion(3, 0, "13.0"),
        new MetalVersion(3, 1, "14.0"),
        new MetalVersion(3, 2, "15.0"),
        new MetalVersion(4, 0, "26.0"),
        new MetalVersion(4, 1, "27.0")
    };

    /// <summary>
    /// The version of a build that names none: MSL 2.3, the language of macOS 11, which is the
    /// oldest macOS CS2X has a platform for and the first for both processors of a Mac.
    /// </summary>
    public static MetalVersion Default => All.First(version => version.Major == 2 && version.Minor == 3);

    public int Major { get; }

    public int Minor { get; }

    /// <summary>The first macOS whose Metal compiles the version: 11.0 for MSL 2.3.</summary>
    public Version FirstMacOS { get; }

    /// <summary>What orders the versions: 23 for 2.3.</summary>
    public int Number => (Major * 10) + Minor;

    /// <summary>"2.3".</summary>
    public string Text => Major.ToString(CultureInfo.InvariantCulture) + "." + Minor.ToString(CultureInfo.InvariantCulture);

    /// <summary>The language as the metadata of a shader names it.</summary>
    public string Language => "msl";

    /// <summary>"msl-2.3": what a command line names the version by.</summary>
    public string Name => "msl-" + Text;

    /// <summary>"MSL 2.3".</summary>
    public string DisplayName => "MSL " + Text;

    /// <summary>"macOS 11", "macOS 10.15", "OS X 10.11": the first macOS that runs a shader of the version, in words.</summary>
    public string FirstSystem => FirstMacOS.Major >= 11
        ? "macOS " + FirstMacOS.Major.ToString(CultureInfo.InvariantCulture)
        : (FirstMacOS.Minor < 12 ? "OS X " : "macOS ") + FirstMacOS.ToString(2);

    /// <summary>
    /// What Apple's compiler is told the language is ("-std="): "macos-metal2.3" up to MSL 2.4,
    /// and from MSL 3.0 on, where the language is one for every system of Apple, "metal3.0".
    /// </summary>
    public string CompilerStandard => (Major >= 3 ? "metal" : "macos-metal") + Text;

    /// <summary>The conditional compilation symbol of the version: CS2X_METAL_2_3.</summary>
    public string Symbol => MetalCompiler.TargetSymbol + "_" + Major.ToString(CultureInfo.InvariantCulture) + "_" + Minor.ToString(CultureInfo.InvariantCulture);

    public bool IsAtLeast(int major, int minor) => Major > major || (Major == major && Minor >= minor);

    /// <summary>
    /// True from MSL 2.3 on, which has the integers of 64 bits as a shader uses them. The types
    /// long and ulong are older (MSL 2.2 in the specification), but Apple's compiler does not
    /// tell their functions apart before 2.3 ("max" of two of them is ambiguous there), and a
    /// buffer has them from 2.3 on.
    /// </summary>
    public bool HasLong => IsAtLeast(LongMajor, LongMinor);

    public const int LongMajor = 2;
    public const int LongMinor = 3;

    /// <summary>The version of a name ("msl-2.3"), or null.</summary>
    public static MetalVersion? Find(string? name)
    {
        return All.FirstOrDefault(version => string.Equals(version.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>The versions as a message lists them.</summary>
    public static string Names => string.Join(", ", All.Select(version => version.Name));

    public override string ToString() => Name;
}

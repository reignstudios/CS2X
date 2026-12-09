using System.Globalization;
using CS2X.Core.Targets;

namespace CS2X.Emitter.C;

/// <summary>A C standard, by the year in its name.</summary>
public enum CStandard
{
    C89 = 1989,
    C99 = 1999,
    C11 = 2011,
    C17 = 2017
}

/// <summary>
/// What the C emitter decides for a target. The target (CS2X.Core.Targets) only describes the
/// platform; everything about C is decided here, in one place, from those facts.
///
/// C standard. C89 is the baseline: the generated C and the native runtime compile as strict C89
/// for every target, always. A newer standard is something the runtime header may additionally
/// use, through macros that fall back to C89 (see "C standard" in cs2x_runtime.h, which also has
/// what each use was measured to gain). The C compiler is then asked for that standard. The rule:
///
///   platform                                     C standard   why
///   Windows 7 and later                          C11          the compilers CS2X builds with for these systems
///                                                             have it (MSVC from Visual Studio 2019 16.8, GCC
///                                                             from 4.9, Clang from 3.1)
///   Linux, macOS (the host, without a profile)   C11          the same compilers
///   anything else: Windows XP and Vista,         C89          legacy and unknown platforms get only what every C
///   classic Mac OS, ...                                       compiler has. The Visual C++ that builds for Windows
///                                                             XP (Visual Studio 2017, 19.16) has no C11 mode:
///                                                             /std:c11 came with 19.28
///
/// C11 and not C99 or C17: the runtime uses one feature of C99 (inline) and one of C11
/// (_Noreturn), and C17 added nothing to the language. Nothing is lost when a compiler for one of
/// these systems is older: the same C still compiles as C89 (CBuildOptions.Standard).
///
/// So a legacy platform needs no entry here to be pinned to C89: C89 is what a platform gets
/// unless this table says it has more.
///
/// Windows. The oldest system the program must run on is given to the Windows headers
/// (_WIN32_WINNT, WINVER, NTDDI_VERSION) and written into the executable as its subsystem
/// version, so an older system refuses to start the program instead of failing inside it. The
/// native runtime itself only uses the C library; these matter to BoehmGC and to native code a
/// program adds.
///
///   target       _WIN32_WINNT   NTDDI_VERSION   subsystem version
///   win-xp       0x0501         0x05010000      5.01
///   win-xp-x64   0x0502         0x05020000      5.02    (Windows XP Professional x64 Edition is version 5.2)
///   win-7        0x0601         0x06010000      6.01
///   win-10       0x0A00         0x0A000000      10.00
///   win-11       0x0A00         0x0A00000B      10.00   (Windows 11 is version 10.0 to both; only NTDDI_VERSION tells it apart)
///
/// The linker's own minimum for these two fields is 5.01 on x86 and 5.02 on x64 (/SUBSYSTEM in
/// Microsoft's linker reference), which is exactly what the two Windows XP targets ask for.
///
/// Identifiers. C89 only guarantees 31 significant characters in an internal name and 6 in an
/// external one; C99 guarantees 63 and 31. Generated names are longer than that and are not
/// shortened yet. The limit is recorded here so that the first legacy target finds it.
/// </summary>
public sealed class CTargetSettings
{
    private CTargetSettings(NativePlatformTarget platform, CStandard standard, IReadOnlyList<string> defines, Version? subsystemVersion, int significantIdentifierLength)
    {
        Platform = platform;
        Standard = standard;
        Defines = defines;
        SubsystemVersion = subsystemVersion;
        SignificantIdentifierLength = significantIdentifierLength;
    }

    /// <summary>What the C emitter tells CS2X about itself.</summary>
    public static EmitterInfo Emitter { get; } = new("C", "native platforms (an operating system on a CPU)", Supports);

    /// <summary>The C emitter produces programs for native platforms, and for nothing else.</summary>
    public static bool Supports(Target target) => target is NativePlatformTarget;

    public NativePlatformTarget Platform { get; }

    /// <summary>The newest C standard the native runtime may use for this target, and the one the C compiler is asked for.</summary>
    public CStandard Standard { get; }

    /// <summary>Macros every translation unit is compiled with for this target, as NAME=value.</summary>
    public IReadOnlyList<string> Defines { get; }

    /// <summary>The subsystem version written into a Windows executable, or null on other systems.</summary>
    public Version? SubsystemVersion { get; }

    /// <summary>
    /// How many characters of an internal identifier the C standard of this target guarantees to
    /// be significant (an external one: 6 in C89, 31 since C99). Not enforced yet.
    /// </summary>
    public int SignificantIdentifierLength { get; }

    /// <summary>The settings for a target, or a <see cref="CEmitException"/> when the C emitter does not support it.</summary>
    public static CTargetSettings For(Target target)
    {
        if (target is not NativePlatformTarget platform)
        {
            throw new CEmitException(
                $"Target '{target.Name}' is a {target.KindName}. The C emitter supports {Emitter.SupportedTargets} only.");
        }

        CStandard standard = platform.OperatingSystem switch
        {
            OperatingSystemFamily.Windows when platform.OperatingSystemVersion >= new Version(6, 1) => CStandard.C11,
            OperatingSystemFamily.Linux or OperatingSystemFamily.MacOS => CStandard.C11,
            _ => CStandard.C89
        };

        var defines = new List<string>();
        Version? subsystem = null;
        if (platform.OperatingSystem == OperatingSystemFamily.Windows)
        {
            Version version = platform.OperatingSystemVersion;
            string windows = "0x" + ((version.Major << 8) | version.Minor).ToString("X4", CultureInfo.InvariantCulture);
            defines.Add("_WIN32_WINNT=" + windows);
            defines.Add("WINVER=" + windows);
            defines.Add("NTDDI_VERSION=" + NtddiVersion(version));
            subsystem = new Version(version.Major, version.Minor);
        }

        return new CTargetSettings(platform, standard, defines, subsystem, standard >= CStandard.C99 ? 63 : 31);
    }

    /// <summary>
    /// NTDDI_VERSION for a Windows version: 0xMMmmSSss, major, minor, service pack, and for
    /// Windows 10 and later the number of the release. Windows 11 (build 22000) is NTDDI_WIN10_CO,
    /// 0x0A00000B, in the Windows SDK's sdkddkver.h; the first Windows 10 is NTDDI_WIN10, 0x0A000000.
    /// </summary>
    private static string NtddiVersion(Version version)
    {
        int release = version.Major == 10 && version.Build >= 22000 ? 0x0B : 0;
        return "0x" + ((version.Major << 24) | (version.Minor << 16) | release).ToString("X8", CultureInfo.InvariantCulture);
    }
}

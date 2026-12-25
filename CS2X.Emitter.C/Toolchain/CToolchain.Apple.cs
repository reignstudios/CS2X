using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.Json;
using CS2X.Core.Platforms;

namespace CS2X.Emitter.C.Toolchain;

/// <summary>
/// The C compiler of a Mac: the Clang of Apple's build tools, and no other.
///
/// Apple's build tools are Xcode, or the Command Line Tools for Xcode, which are the same
/// compiler without the rest. A Mac says which of them it uses (Apple: "xcode-select(1)"), and
/// its tool "xcrun" finds a program of them and the macOS SDK they build with (Apple:
/// "xcrun(1)"). That is how the compiler is found, and nowhere else is looked: not on PATH,
/// where /usr/bin/clang is a stand-in that asks to install the tools on a Mac without them,
/// and not in a Homebrew or MacPorts installation. No GCC is looked for: "gcc" on a Mac is the
/// same Clang under another name, and a real GCC is not a compiler of CS2X on macOS, so "gcc"
/// is refused for every macOS platform (<see cref="NotFor"/>). CS2X_CLANG names any other
/// Clang by hand, as on Windows: the user's own choice, unsupported and untested.
///
/// One Apple Clang builds for both processors a Mac can have, x64 and ARM64, on either: the
/// processor and the oldest macOS are given on its command line (CBuilder.SystemOptions). So
/// unlike a GCC or Clang elsewhere it is not held to the processor it runs on
/// (<see cref="CToolchain.OtherArchitectures"/>), and a program for a Mac with Apple silicon
/// is built on an Intel Mac and the other way round. Which processors and which versions of
/// macOS it reaches is what its SDK says (SDKSettings.json in the SDK: "SupportedTargets").
/// </summary>
public static partial class CToolchainLocator
{
    /// <summary>Why GCC is refused for a macOS platform, for messages.</summary>
    public const string GccNotForMacOS = "GCC is not supported for macOS platforms. The C compiler for a macOS platform is clang, the one of Apple's build tools.";

    private static bool IsMacOS => RuntimeInformation.IsOSPlatform(OSPlatform.OSX);

    private const string XcodeSelect = "/usr/bin/xcode-select";
    private const string Xcrun = "/usr/bin/xcrun";

    private const string AppleToolsMissing =
        "clang: Apple's build tools were not found (Xcode, or the Command Line Tools for Xcode, which 'xcode-select --install' installs). " +
        "Their Clang is the only C compiler CS2X builds with on macOS. CS2X_CLANG names any other Clang by its full path; such a Clang is not supported and not tested.";

    private static string? FirstLine(string program, params string[] arguments)
    {
        if (!File.Exists(program)) return null;
        ProcessResult result = ProcessRunner.Run(program, arguments, timeout: TimeSpan.FromSeconds(60));
        if (!result.Success) return null;
        return result.StandardOutput.Split('\n').Select(line => line.Trim()).FirstOrDefault(line => line.Length > 0);
    }

    private static CToolchain? FindAppleClang()
    {
        // Asked first, because it only answers: on a Mac without the tools, running the compiler's stand-in opens a window that offers to install them.
        string? developer = FirstLine(XcodeSelect, "-p");
        if (developer == null || !Directory.Exists(developer))
        {
            Notes.Add(AppleToolsMissing);
            return null;
        }

        string? path = FirstLine(Xcrun, "--find", "clang");
        string? sdk = FirstLine(Xcrun, "--sdk", "macosx", "--show-sdk-path");
        if (path == null || !File.Exists(path) || sdk == null || !Directory.Exists(sdk))
        {
            Notes.Add($"clang: Apple's build tools in '{developer}' did not name their Clang and their macOS SDK (xcrun --find clang, xcrun --sdk macosx --show-sdk-path). " +
                "With Xcode, its license may not be accepted yet (sudo xcodebuild -license).");
            return null;
        }

        // The compiler is run directly, so it is told where the SDK is the way xcrun would tell it.
        var variables = new Dictionary<string, string>(StringComparer.Ordinal) { ["SDKROOT"] = sdk };
        string? version = VersionLine(path, variables, "--version");
        if (version == null)
        {
            Notes.Add($"clang: '{path}' exists but did not run.");
            return null;
        }

        CToolchain found = Describe(CCompilerKind.Clang, path, version, variables);
        (Version? minimum, string sdkVersion, IReadOnlyList<CpuArchitecture> architectures) = ReadMacSdk(sdk);
        return new CToolchain(CCompilerKind.Clang, path, version, variables)
        {
            Triple = found.Triple,
            OperatingSystem = OperatingSystemFamily.MacOS,
            Architecture = found.Architecture,
            OtherArchitectures = architectures.Where(each => each != found.Architecture).ToArray(),
            MinimumOperatingSystemVersion = minimum,
            MinimumOperatingSystemReason = minimum == null ? "" :
                $"the macOS SDK{(sdkVersion.Length > 0 ? " " + sdkVersion : "")} of Apple's build tools on this machine names as the oldest macOS it is for (macOS {minimum.Major}.{minimum.Minor})."
        };
    }

    /// <summary>
    /// What a macOS SDK says it builds for (SDKSettings.json, "SupportedTargets", "macosx"): the
    /// oldest macOS, its own version, and the processors. An SDK that does not say is taken to
    /// build for both processors and to have no oldest macOS.
    /// </summary>
    private static (Version? Minimum, string SdkVersion, IReadOnlyList<CpuArchitecture> Architectures) ReadMacSdk(string sdk)
    {
        var both = new[] { CpuArchitecture.X64, CpuArchitecture.Arm64 };
        try
        {
            string file = Path.Combine(sdk, "SDKSettings.json");
            if (!File.Exists(file)) return (null, "", both);
            using JsonDocument document = JsonDocument.Parse(File.ReadAllText(file));
            JsonElement root = document.RootElement;
            string sdkVersion = root.TryGetProperty("Version", out JsonElement versionElement) && versionElement.ValueKind == JsonValueKind.String ? versionElement.GetString() ?? "" : "";
            if (!root.TryGetProperty("SupportedTargets", out JsonElement targets) || !targets.TryGetProperty("macosx", out JsonElement mac)) return (null, sdkVersion, both);

            Version? minimum = null;
            if (mac.TryGetProperty("MinimumDeploymentTarget", out JsonElement oldest) && oldest.ValueKind == JsonValueKind.String
                && Version.TryParse(oldest.GetString(), out Version? parsed))
            {
                minimum = new Version(parsed.Major, Math.Max(0, parsed.Minor));
            }

            var architectures = new List<CpuArchitecture>();
            if (mac.TryGetProperty("Archs", out JsonElement names) && names.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement name in names.EnumerateArray())
                {
                    string text = name.GetString() ?? "";
                    if (text == "x86_64" && !architectures.Contains(CpuArchitecture.X64)) architectures.Add(CpuArchitecture.X64);
                    if (text == "arm64" && !architectures.Contains(CpuArchitecture.Arm64)) architectures.Add(CpuArchitecture.Arm64);
                }
            }
            return (minimum, sdkVersion, architectures.Count > 0 ? architectures : both);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            return (null, "", both);
        }
    }

    /// <summary>
    /// How a platform for macOS is named to the Clang of Apple's build tools: the processor and
    /// the oldest macOS the program starts on, as one target ("x86_64-apple-macos11.0",
    /// "arm64-apple-macos11.0"). Null for a platform that is not macOS on one of the two processors.
    /// </summary>
    public static string? AppleTarget(Platform of)
    {
        if (of is not NativePlatform { OperatingSystem: OperatingSystemFamily.MacOS } platform) return null;
        string? processor = platform.Architecture switch
        {
            CpuArchitecture.X64 => "x86_64",
            CpuArchitecture.Arm64 => "arm64",
            _ => null
        };
        if (processor == null) return null;
        Version version = platform.OperatingSystemVersion;
        return processor + "-apple-macos" + version.Major.ToString(CultureInfo.InvariantCulture) + "." + Math.Max(0, version.Minor).ToString(CultureInfo.InvariantCulture);
    }
}

using System.Runtime.InteropServices;
using CS2X.Core.Platforms;
using CS2X.Core.Targets;

namespace CS2X.Emitter.C.Toolchain;

// A compiler that is named with its version: "--compiler gcc-14", "clang-20", "msvc-14.29"
// (CompilerVersion). The name alone chooses as it always did (CToolchainLocator.Find(name,
// platform): for msvc the Visual C++ of the time of the platform's Windows, for gcc and clang
// the first on PATH that builds). A version takes that choice away and names the compiler:
//
//   - It is compared with the version the compiler itself says it has, by as many numbers as
//     were given (msvc-14 is any 14.x, msvc-14.29 any 14.29.x). Of the compilers it names, the
//     newest one that can build for the platform is used.
//   - When it names none, there is no compiler: the build ends with the versions of that name
//     this machine has, and never goes on with another one.
//   - A variable that names the compiler (CS2X_GCC, CS2X_CLANG, CS2X_VCVARS) still makes that
//     one the only compiler of its name. A version that is not its version names none.
//
// Where the compilers of a name are looked for is where they always were, and only wider by
// what a version needs: for gcc and clang on Linux also the files of PATH that are the name
// with a version (gcc-14; CompilerSearch.EveryVersion), for clang on Windows the Clang of
// every Visual Studio installation and still no other Clang, on macOS the one Clang of
// Apple's build tools, for msvc every toolset of every installation (MsvcSetup).
public static partial class CToolchainLocator
{
    /// <summary>
    /// The compiler of a name and a version for a platform, or null when the version names no
    /// compiler of that name on this machine; <paramref name="notFound"/> then says which
    /// versions the machine has, for the message. A compiler comes back also when it cannot
    /// build for the platform (another system, another processor):
    /// <see cref="CToolchain.CannotBuildFor"/> then says why, as for a compiler without a version.
    /// </summary>
    public static CToolchain? Find(string name, CompilerVersion version, Platform of, out string? notFound)
    {
        FindAll();
        lock (Gate)
        {
            if (string.Equals(name, "msvc", StringComparison.OrdinalIgnoreCase)) return FindMsvc(version, of, out notFound);

            bool gcc = string.Equals(name, "gcc", StringComparison.OrdinalIgnoreCase);
            CompilerSearch? search = SearchOf(gcc ? CCompilerKind.Gcc : CCompilerKind.Clang);
            IReadOnlyList<CToolchain> every = EveryOf(gcc ? "gcc" : "clang");
            CToolchain? found = search != null
                ? search.ForVersion(version, of)
                : Newest(every.Where(each => version.Matches(each.ToolVersion)).ToList(), of as NativePlatform ?? PlatformCatalog.Host());
            notFound = found != null ? null : VersionsFound(gcc ? "gcc" : "clang", every, search?.Pinned == true);
            return found;
        }
    }

    /// <summary>
    /// Every compiler of a name on this machine that a version can name, in the order of the
    /// lookup: for "gcc" and "clang" what <see cref="CompilerSearch.EveryVersion"/> finds (on a
    /// Mac the one Clang of Apple's build tools), for "msvc" nothing, since a Visual C++ is set
    /// up only when it is used (<see cref="MsvcSetups"/> lists them). This runs each of them.
    /// </summary>
    public static IReadOnlyList<CToolchain> FindEvery(string name)
    {
        FindAll();
        lock (Gate) return EveryOf(name);
    }

    private static IReadOnlyList<CToolchain> EveryOf(string name)
    {
        CCompilerKind? kind = string.Equals(name, "gcc", StringComparison.OrdinalIgnoreCase) ? CCompilerKind.Gcc
            : string.Equals(name, "clang", StringComparison.OrdinalIgnoreCase) ? CCompilerKind.Clang : null;
        if (kind == null) return Array.Empty<CToolchain>();
        if (SearchOf(kind.Value) is CompilerSearch search) return search.EveryVersion();

        // No lookup by name: the Clang of Apple's build tools, which is the one of FindAll.
        return (_all ?? Array.Empty<CToolchain>()).Where(each => each.Kind == kind && each.HostedName == null).ToList();
    }

    /// <summary>
    /// What is said when a version names no GCC or Clang of this machine: the versions there
    /// are, each with its file, or that a variable names the one there is.
    /// </summary>
    public static string VersionsFound(string name, IReadOnlyList<CToolchain> every, bool pinned)
    {
        string compiler = string.Equals(name, "gcc", StringComparison.OrdinalIgnoreCase) ? "GCC" : "Clang";
        if (every.Count == 0) return $"No {compiler} was found on this machine.";
        string versions = string.Join("; ", every.Select(each => $"{(each.ToolVersion.Count > 0 ? CompilerVersion.TextOf(each.ToolVersion) : "of an unknown version")} ({each.CompilerPath})"));
        return pinned
            ? $"The variable CS2X_{compiler.ToUpperInvariant()} names the one {compiler} there is, and it is {versions}."
            : $"The versions of {compiler} on this machine are: {versions}.";
    }

    /// <summary>The Visual C++ a version names, for a platform (<see cref="MsvcSetup.Named"/>, <see cref="MsvcSetup.InOrderFor"/>).</summary>
    private static CToolchain? FindMsvc(CompilerVersion version, Platform of, out string? notFound)
    {
        notFound = null;

        // A pinned vcvars is the one Visual C++ there is, with a version too.
        string? vcvars = Environment.GetEnvironmentVariable("CS2X_VCVARS");
        if (IsWindows && !string.IsNullOrEmpty(vcvars))
        {
            CToolchain? pinned = (_all ?? Array.Empty<CToolchain>()).FirstOrDefault(each => each.Kind == CCompilerKind.Msvc);
            if (pinned != null && version.Matches(pinned.ToolVersion)) return pinned;
            notFound = pinned == null
                ? $"No Visual C++ was found on this machine: the variable CS2X_VCVARS names '{vcvars}'. {MsvcSetup.VersionWords}"
                : $"The variable CS2X_VCVARS names the one Visual C++ there is, and it is {(pinned.ToolVersion.Count > 0 ? CompilerVersion.TextOf(pinned.ToolVersion) : "of an unknown version")} ({vcvars}). {MsvcSetup.VersionWords}";
            return null;
        }

        IReadOnlyList<MsvcSetup> setups = _setups ?? Array.Empty<MsvcSetup>();
        IReadOnlyList<MsvcSetup> named = MsvcSetup.Named(setups, version);
        if (named.Count == 0)
        {
            notFound = (setups.Count == 0 ? "No Visual C++ was found on this machine." : $"The versions of Visual C++ on this machine are: {MsvcSetup.VersionsOf(setups)}.") + " " + MsvcSetup.VersionWords;
            return null;
        }

        string? note = null;
        IEnumerable<MsvcSetup> order;
        if (of is NativePlatform { OperatingSystem: OperatingSystemFamily.Windows } platform)
        {
            order = MsvcSetup.InOrderFor(named, platform);
            if (!order.Any())
            {
                // The version has no compiler for the processor: the newest one it has comes back, and says so when it is asked to build.
                note = $"No Visual C++ that msvc-{version} names on this machine has the compiler and the C library for {PlatformCatalog.ArchitectureName(platform.Architecture)} " +
                    $"(found: {MsvcSetup.ProcessorsOf(named)}). They are installed with the Visual Studio Installer.";
                order = named.OrderBy(setup => setup.WindowsXP);
            }
        }
        else
        {
            // A platform of another system: the compiler for this machine, which says what it builds for.
            CpuArchitecture host = RuntimeInformation.OSArchitecture switch
            {
                Architecture.X86 => CpuArchitecture.X86,
                Architecture.Arm64 => CpuArchitecture.Arm64,
                _ => CpuArchitecture.X64
            };
            order = named.OrderBy(setup => setup.WindowsXP).ThenBy(setup => setup.Architecture == host ? 0 : 1);
        }

        foreach (MsvcSetup setup in order)
        {
            CToolchain? toolchain = ToolchainOf(setup);
            if (toolchain != null) return note == null ? toolchain : toolchain.WithNotes(note, null);
        }
        notFound = $"{MsvcSetup.VersionsOf(named)} is on this machine and could not be set up.";
        return null;
    }
}

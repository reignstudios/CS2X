using CS2X.Core.Platforms;

namespace CS2X.Emitter.C.Toolchain;

// The compilers that are looked up by their name on PATH: gcc and clang, on Linux.
//
// A machine can have more than one compiler of a name, and the first one on PATH need not build
// for the machine: a board maker's image can put a Clang for another processor in front of the
// one of the system. So a name is a list here, in the order of the lookup:
//
//   without a platform   the first one that builds for this machine; when none does, the first one
//   for a platform       that one when it builds for the platform; otherwise the first one in
//                        the list that does; when none does, the one for this machine, which
//                        then says why it cannot (CToolchain.CannotBuildFor)
//
// The lookup stays as cheap as it was. A compiler is run (for its version and its target) only
// when the lookup reaches it, and each one once: a machine whose first compiler builds for it,
// which is nearly every machine, runs that one and no other until a build asks for a platform
// that compiler cannot build for.
//
// A compiler that a variable names (CS2X_GCC, CS2X_CLANG) is the only one of its name: it is
// taken as given, whatever it builds for, and nothing else is looked at.
//
// A compiler that is named with its version (gcc-14, clang-20.1) is another lookup, and the only
// one that looks further than the name: every compiler of the name, and every file of the PATH
// directories that is the name with a version behind it (gcc-14, clang-19), as distributions
// install several side by side. Each is run once, and what it says its version is decides,
// never the name of its file:
//
//   with a version       of those the version names (CompilerVersion.Matches), the newest one
//                        that builds for the platform, and for no platform for this machine;
//                        of two of one version the first in the order of the lookup; when none
//                        builds for the platform, the newest one, which then says why it
//                        cannot. When the version names none there is no compiler, and no
//                        other is used in its place.
//
// The lookup without a version never looks at those files and runs nothing more than it did.
public static partial class CToolchainLocator
{
    /// <summary>The compilers of one name on this machine, in the order they are looked up, each described when the lookup reaches it.</summary>
    public sealed class CompilerSearch
    {
        private readonly CCompilerKind _kind;
        private readonly NativePlatform _machine;
        private readonly List<string> _notes;
        private readonly string _notFound;
        private readonly IEnumerator<string> _files;
        private readonly IEnumerable<string> _withVersion;
        private readonly HashSet<string> _seen = new(StringComparer.Ordinal);
        private readonly List<CToolchain> _found = new();
        private IReadOnlyList<CToolchain>? _every;
        private bool _anyFile;
        private bool _lookedForMachine;
        private CToolchain? _forMachine;

        /// <param name="kind">GCC or Clang.</param>
        /// <param name="pinned">The file a variable names, or null. When it exists it is the only compiler.</param>
        /// <param name="candidates">The files the compiler may be, in the order of the lookup; the ones that do not exist are passed over.</param>
        /// <param name="everyOne">False where only the first file that exists is the compiler (Windows): nothing after it is looked at.</param>
        /// <param name="machine">The platform a build without a platform is for.</param>
        /// <param name="notes">Gets what the lookup has to say: a file that did not run, one that is not the compiler.</param>
        /// <param name="notFound">The note for a lookup that finds no file at all; empty for none.</param>
        /// <param name="withVersion">
        /// The files that may be more compilers of the name, for the lookup of a compiler that is named with its version
        /// alone (<see cref="ForVersion"/>): gcc-14 beside gcc. They are listed only when such a lookup asks. Null for none.
        /// </param>
        public CompilerSearch(CCompilerKind kind, string? pinned, IEnumerable<string> candidates, bool everyOne, NativePlatform machine, List<string> notes, string notFound,
            IEnumerable<string>? withVersion = null)
        {
            _kind = kind;
            _machine = machine;
            _notes = notes;
            _notFound = notFound;
            _withVersion = withVersion ?? Array.Empty<string>();
            _files = Files(pinned, candidates, everyOne).GetEnumerator();
        }

        /// <summary>True when a variable names the compiler: it is the only one, taken as given.</summary>
        public bool Pinned { get; private set; }

        /// <summary>How many compilers the lookup has run so far.</summary>
        public int Described { get; private set; }

        private string Name => _kind == CCompilerKind.Gcc ? "gcc" : "clang";

        private IEnumerable<string> Files(string? pinned, IEnumerable<string> candidates, bool everyOne)
        {
            if (!string.IsNullOrEmpty(pinned) && FirstExisting(new[] { pinned }) is string named)
            {
                Pinned = true;
                yield return named;
                yield break;
            }

            foreach (string candidate in candidates)
            {
                if (FirstExisting(new[] { candidate }) is not string file) continue;

                // The same file again, through another name of its folder (/bin and /usr/bin) or a second PATH entry.
                if (!_seen.Add(Identity(file))) continue;
                yield return file;
                if (!everyOne) yield break;
            }
        }

        /// <summary>The file a path leads to, links followed, to tell one compiler under two paths from two compilers.</summary>
        private static string Identity(string file)
        {
            try
            {
                string directory = Path.GetDirectoryName(file) ?? "";
                if (directory.Length > 0 && new DirectoryInfo(directory).ResolveLinkTarget(returnFinalTarget: true) is { } folder)
                {
                    file = Path.Combine(folder.FullName, Path.GetFileName(file));
                }
                return new FileInfo(file).ResolveLinkTarget(returnFinalTarget: true)?.FullName ?? file;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                return file;
            }
        }

        /// <summary>Runs the next file of the lookup that is the compiler and adds it; false at the end of the lookup.</summary>
        private bool Next()
        {
            while (_files.MoveNext())
            {
                _anyFile = true;
                Described++;
                CToolchain? toolchain = Describe(_files.Current);
                if (toolchain == null) continue;
                _found.Add(toolchain);
                return true;
            }
            return false;
        }

        private CToolchain? Describe(string path)
        {
            Dictionary<string, string> variables = WithPathPrefix(path);
            string? version = VersionLine(path, variables, "--version");
            if (version == null)
            {
                _notes.Add($"{Name}: '{path}' exists but did not run.");
                return null;
            }
            if (_kind == CCompilerKind.Clang) return CToolchainLocator.Describe(CCompilerKind.Clang, path, version, variables);

            // Apple's "gcc" is Clang; report it as what it is.
            if (version.Contains("clang", StringComparison.OrdinalIgnoreCase))
            {
                _notes.Add($"gcc: '{path}' is Clang ({version}), not GCC.");
                return null;
            }

            // A GCC for Windows (MinGW-w64, Cygwin) is not a compiler of CS2X, wherever it was found.
            string triple = VersionLine(path, variables, "-dumpmachine") ?? "";
            if (ProducesWindowsPrograms(triple))
            {
                _notes.Add($"gcc: '{path}' produces programs for Windows ({triple}) and is not used. {GccNotForWindows}");
                return null;
            }
            return CToolchainLocator.Describe(CCompilerKind.Gcc, path, version, variables, triple);
        }

        /// <summary>The compilers in the order of the lookup; one is run only when the caller reaches it.</summary>
        private IEnumerable<CToolchain> Each()
        {
            for (int index = 0; index < _found.Count || Next(); index++) yield return _found[index];
        }

        /// <summary>
        /// The compiler of a build without a platform: the first one that builds for this
        /// machine, and when none does the first one. Null when the lookup finds none.
        /// </summary>
        public CToolchain? ForMachine()
        {
            if (_lookedForMachine) return _forMachine;
            _lookedForMachine = true;
            CToolchain? first = Each().FirstOrDefault();
            if (first == null)
            {
                if (!_anyFile && _notFound.Length > 0) _notes.Add(_notFound);
                return null;
            }
            _forMachine = Pinned ? first : Each().FirstOrDefault(each => each.CannotBuildFor(_machine) == null) ?? first;
            return _forMachine;
        }

        /// <summary>
        /// The compiler for a platform: the one of this machine when it builds for the platform,
        /// otherwise the first one of the lookup that does. When none does it is the one of this
        /// machine, and <see cref="CToolchain.CannotBuildFor"/> says why it cannot.
        /// </summary>
        public CToolchain? For(Platform platform)
        {
            CToolchain? machine = ForMachine();
            if (machine == null || Pinned || platform is not NativePlatform || machine.CannotBuildFor(platform) == null) return machine;
            return Each().FirstOrDefault(each => each.CannotBuildFor(platform) == null) ?? machine;
        }

        /// <summary>Every compiler of the lookup, the one of this machine first. This runs each of them.</summary>
        public IReadOnlyList<CToolchain> All()
        {
            CToolchain? machine = ForMachine();
            if (machine == null) return Array.Empty<CToolchain>();
            return new[] { machine }.Concat(Each().Where(each => !ReferenceEquals(each, machine)).ToList()).ToList();
        }

        /// <summary>
        /// Every compiler a version can name: those of the lookup, in its order, and then the
        /// files that are the name with a version (gcc-14), which are the same compiler under a
        /// second name as often as not (gcc is a link to gcc-14) and are then not run again.
        /// This runs each of them, once. A compiler a variable names is the only one here too.
        /// </summary>
        public IReadOnlyList<CToolchain> EveryVersion()
        {
            if (_every != null) return _every;
            List<CToolchain> every = Each().ToList();
            if (!Pinned)
            {
                foreach (string candidate in _withVersion)
                {
                    if (FirstExisting(new[] { candidate }) is not string file || !_seen.Add(Identity(file))) continue;
                    Described++;
                    if (Describe(file) is CToolchain toolchain) every.Add(toolchain);
                }
            }
            _every = every;
            return every;
        }

        /// <summary>
        /// The compiler a version names (gcc-14), for a platform or, without one, for this
        /// machine: of the compilers that say they are of that version the newest one that
        /// builds for the platform (<see cref="Newest"/>). Null when none is of that version:
        /// no other compiler stands in for it.
        /// </summary>
        public CToolchain? ForVersion(CS2X.Core.Targets.CompilerVersion version, Platform? platform)
        {
            return Newest(EveryVersion().Where(each => version.Matches(each.ToolVersion)).ToList(), platform as NativePlatform ?? _machine);
        }
    }

    private static CompilerSearch? _gccSearch;
    private static CompilerSearch? _clangSearch;

    private static CompilerSearch? SearchOf(CCompilerKind kind) => kind switch
    {
        CCompilerKind.Gcc => _gccSearch,
        CCompilerKind.Clang => _clangSearch,
        _ => null
    };

    /// <summary>The files a compiler of this name may be on PATH, in its order.</summary>
    private static IEnumerable<string> OnPathAs(string name) => PathDirectories().Select(directory => Path.Combine(directory, Executable(name)));

    /// <summary>The files of the PATH directories that are this name with a version behind it (<see cref="FilesWithVersion"/>).</summary>
    private static IEnumerable<string> OnPathWithVersion(string name) => FilesWithVersion(PathDirectories(), name);

    /// <summary>
    /// The files of directories that are a name with a version behind it, in the order of the
    /// directories and by name within one: "gcc-14", "gcc-13.2", and not "gcc-ar",
    /// "gcc-14-base" or "x86_64-linux-gnu-gcc-14". The name of a file only makes it a candidate:
    /// what version it is, the compiler says when it is run. Nothing is listed before the
    /// result is read.
    /// </summary>
    public static IEnumerable<string> FilesWithVersion(IEnumerable<string> directories, string name)
    {
        foreach (string directory in directories)
        {
            string[] files;
            try
            {
                if (!Directory.Exists(directory)) continue;
                files = Directory.GetFiles(directory, name + "-*");
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException)
            {
                continue;
            }
            foreach (string file in files.OrderBy(file => file, StringComparer.Ordinal))
            {
                if (IsNameWithVersion(Path.GetFileName(file), name)) yield return file;
            }
        }
    }

    /// <summary>True for the name of a file that is the name of a compiler, "-" and a version: "gcc-14" for "gcc".</summary>
    public static bool IsNameWithVersion(string file, string name)
    {
        return file.Length > name.Length + 1 && file.StartsWith(name + "-", StringComparison.Ordinal)
            && CS2X.Core.Targets.CompilerVersion.Parse(file.Substring(name.Length + 1)) != null;
    }

    /// <summary>
    /// Of compilers that a version names, the one that is used: the newest one that builds for
    /// the platform; of two of one version the first; and when none builds for the platform
    /// the newest one, which then says why it cannot (<see cref="CToolchain.CannotBuildFor"/>).
    /// Null for none.
    /// </summary>
    public static CToolchain? Newest(IReadOnlyList<CToolchain> named, Platform platform)
    {
        CToolchain? best = null;
        bool bestBuilds = false;
        foreach (CToolchain each in named)
        {
            bool builds = each.CannotBuildFor(platform) == null;
            if (best == null || (builds && !bestBuilds) || (builds == bestBuilds && CS2X.Core.Targets.CompilerVersion.Compare(each.ToolVersion, best.ToolVersion) > 0))
            {
                best = each;
                bestBuilds = builds;
            }
        }
        return best;
    }

    /// <summary>
    /// The other compilers of the names gcc and clang on this machine, after the ones
    /// <see cref="FindAll"/> returns: a second Clang on PATH, a GCC for another processor. A
    /// build for a platform uses one of them when the first one cannot build for that platform
    /// (<see cref="Find(string, Platform)"/>). This runs every one of them.
    /// </summary>
    public static IReadOnlyList<CToolchain> FindOthers()
    {
        FindAll();
        lock (Gate)
        {
            return new[] { _gccSearch, _clangSearch }.Where(search => search != null).SelectMany(search => search!.All().Skip(1)).ToList();
        }
    }
}

using System.Runtime.InteropServices;
using CS2X.Core.Platforms;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of the lookup of GCC and Clang by name (CToolchainLocator.CompilerSearch): which of
/// several compilers of one name is used for this machine and for a platform, and that the
/// lookup runs no compiler it does not need.
///
/// The compilers here are small shell scripts that answer what the lookup asks a compiler
/// ("--version", "-dumpmachine") and write each run to a file, so a test can count the runs. They
/// are in folders of their own, in the order a PATH would have them, so the tests need no real
/// compiler and change no PATH. They run on Linux, where compilers are looked up on PATH.
///
/// The second part is the lookup of a compiler that is named with its version (gcc-14,
/// CompilerSearch.ForVersion): the files it looks at beside the ones of the name alone, that what
/// a compiler says its version is decides, and that the lookup of a name alone runs nothing more
/// for it. What is tested of a version without a compiler is in CompilerVersionTests.
/// </summary>
public sealed class CompilerSearchTests : IDisposable
{
    private const string X64 = "x86_64-unknown-linux-gnu";
    private const string Arm64 = "aarch64-unknown-linux-gnu";
    private const string RiscV64 = "riscv64-unknown-linux-gnu";

    private readonly string _root = Directory.CreateTempSubdirectory("cs2x-search-").FullName;
    private readonly List<string> _notes = new();
    private int _folders;

    public void Dispose()
    {
        try { Directory.Delete(_root, recursive: true); }
        catch (IOException) { }
    }

    private static void OnLinuxOnly() => Assert.SkipUnless(RuntimeInformation.IsOSPlatform(OSPlatform.Linux), "The compilers of this test are shell scripts, and compilers are looked up on PATH on Linux only.");

    private static NativePlatform Platform(string name) => Assert.IsType<NativePlatform>(TestEnvironment.FindPlatform(name));

    private string Log => Path.Combine(_root, "runs.txt");

    /// <summary>The runs of the compilers so far, one line each: the file and its argument.</summary>
    private string[] Runs() => File.Exists(Log) ? File.ReadAllLines(Log) : Array.Empty<string>();

    /// <summary>A compiler in the next folder of the lookup that answers with this version line and this target.</summary>
    private string Compiler(string name, string version, string triple) => CompilerIn(Folder(), name, version, triple);

    /// <summary>The next folder of the lookup, empty.</summary>
    private string Folder() => Directory.CreateDirectory(Path.Combine(_root, (++_folders).ToString())).FullName;

    /// <summary>A compiler in a folder, beside the ones that are there, as a distribution installs gcc-13 and gcc-14 in one.</summary>
    private string CompilerIn(string folder, string name, string version, string triple)
    {
        string path = Path.Combine(folder, name);
        File.WriteAllText(path,
            "#!/bin/sh\n" +
            $"echo \"$0 $1\" >> '{Log}'\n" +
            "case \"$1\" in\n" +
            $"  --version) echo '{version}' ;;\n" +
            $"  -dumpmachine) echo '{triple}' ;;\n" +
            "  *) exit 1 ;;\n" +
            "esac\n");
        File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        return path;
    }

    private string Clang(string triple) => Compiler("clang", "clang version 15.0.0", triple);

    private string Gcc(string triple) => Compiler("gcc", "gcc (GCC) 13.2.0", triple);

    private CToolchainLocator.CompilerSearch Search(CCompilerKind kind, string machine, string? pinned, params string[] candidates) =>
        new(kind, pinned, candidates, everyOne: true, Platform(machine), _notes, kind == CCompilerKind.Gcc ? "gcc: not found" : "clang: not found");

    [Fact]
    public void The_first_compiler_is_used_when_it_builds_for_this_machine_and_no_other_is_run()
    {
        OnLinuxOnly();
        string first = Clang(X64);
        string second = Clang(Arm64);
        CToolchainLocator.CompilerSearch search = Search(CCompilerKind.Clang, "linux-standard-6 x64", null, first, second);

        CToolchain? found = search.ForMachine();
        Assert.Equal(first, found?.CompilerPath);
        Assert.Equal(CpuArchitecture.X64, found!.Architecture);

        // A build for a platform it builds for is the same compiler, and asks nothing again.
        Assert.Same(found, search.For(Platform("linux-standard-6 x64")));
        Assert.Same(found, search.ForMachine());

        // The cost of the lookup is the cost of one compiler: its version and its target, once.
        Assert.Equal(1, search.Described);
        Assert.Equal(new[] { first + " --version", first + " -dumpmachine" }, Runs());
        Assert.False(search.Pinned);
        Assert.Empty(_notes);
    }

    [Fact]
    public void A_first_compiler_for_another_processor_is_passed_over_for_this_machine()
    {
        OnLinuxOnly();

        // An ARM64 machine whose first clang on PATH is set up for x64, in front of the one of the system.
        string first = Clang(X64);
        string second = Clang(Arm64);
        CToolchainLocator.CompilerSearch search = Search(CCompilerKind.Clang, "linux-standard-6 arm64", null, first, second);

        CToolchain? found = search.ForMachine();
        Assert.Equal(second, found?.CompilerPath);
        Assert.Null(found!.CannotBuildFor(Platform("linux-standard-6 arm64")));
        Assert.Equal(2, search.Described);

        // The first one is still a compiler of the machine: a build for the processor it is set up for uses it.
        CToolchain? forX64 = search.For(Platform("linux-standard-6 x64"));
        Assert.Equal(first, forX64?.CompilerPath);
        Assert.Equal(2, search.Described);
        Assert.Equal(new[] { found, forX64 }, search.All());
    }

    [Fact]
    public void A_platform_the_first_compiler_cannot_build_for_gets_the_first_one_further_on_that_can()
    {
        OnLinuxOnly();
        string first = Gcc(X64);
        string second = Gcc(Arm64);
        string third = Gcc(RiscV64);
        string fourth = Gcc(RiscV64);
        CToolchainLocator.CompilerSearch search = Search(CCompilerKind.Gcc, "linux-standard-6 x64", null, first, second, third, fourth);

        Assert.Equal(first, search.ForMachine()?.CompilerPath);
        Assert.Equal(1, search.Described);

        // The lookup goes on only as far as it has to: the fourth one is never run.
        CToolchain? riscV = search.For(Platform("linux-standard-6 riscv64"));
        Assert.Equal(third, riscV?.CompilerPath);
        Assert.Null(riscV!.CannotBuildFor(Platform("linux-standard-6 riscv64")));
        Assert.Equal(3, search.Described);

        // What it found it keeps: the same question again runs nothing.
        int runs = Runs().Length;
        Assert.Same(riscV, search.For(Platform("linux-standard-6 riscv64")));
        Assert.Equal(second, search.For(Platform("linux-standard-6 arm64"))?.CompilerPath);
        Assert.Equal(runs, Runs().Length);
        Assert.DoesNotContain(Runs(), run => run.StartsWith(fourth, StringComparison.Ordinal));
    }

    [Fact]
    public void When_no_compiler_builds_for_the_platform_it_is_the_one_of_this_machine_with_its_error()
    {
        OnLinuxOnly();
        string first = Clang(X64);
        string second = Clang(X64);
        CToolchainLocator.CompilerSearch search = Search(CCompilerKind.Clang, "linux-standard-6 x64", null, first, second);

        NativePlatform arm64 = Platform("linux-standard-6 arm64");
        CToolchain? found = search.For(arm64);
        Assert.Same(search.ForMachine(), found);
        Assert.Equal(first, found?.CompilerPath);
        Assert.Equal(
            "clang cannot build for platform 'linux-standard-6 arm64': this compiler is set up for x64, the platform is arm64. cs2x cannot select another architecture of a compiler yet.",
            found!.CannotBuildFor(arm64));

        // Every one was asked, each once.
        Assert.Equal(2, search.Described);
        Assert.Same(found, search.For(arm64));
        Assert.Equal(4, Runs().Length);
    }

    [Fact]
    public void When_no_compiler_builds_for_this_machine_it_is_the_first_one()
    {
        OnLinuxOnly();
        string first = Clang(X64);
        string second = Clang(Arm64);
        CToolchainLocator.CompilerSearch search = Search(CCompilerKind.Clang, "linux-standard-6 riscv64", null, first, second);

        Assert.Equal(first, search.ForMachine()?.CompilerPath);
        Assert.Equal(second, search.For(Platform("linux-standard-6 arm64"))?.CompilerPath);
    }

    [Fact]
    public void A_compiler_named_by_a_variable_is_taken_as_given()
    {
        OnLinuxOnly();
        string pinned = Clang(X64);
        string onPath = Clang(Arm64);
        CToolchainLocator.CompilerSearch search = Search(CCompilerKind.Clang, "linux-standard-6 arm64", pinned, onPath);

        // It does not build for this machine, and it is the compiler all the same: for the machine and for every platform.
        NativePlatform arm64 = Platform("linux-standard-6 arm64");
        CToolchain? found = search.ForMachine();
        Assert.Equal(pinned, found?.CompilerPath);
        Assert.Same(found, search.For(arm64));
        Assert.StartsWith("clang cannot build for platform 'linux-standard-6 arm64': this compiler is set up for x64", found!.CannotBuildFor(arm64));
        Assert.Equal(new[] { found }, search.All());

        // Nothing else is looked at.
        Assert.True(search.Pinned);
        Assert.Equal(1, search.Described);
        Assert.DoesNotContain(Runs(), run => run.StartsWith(onPath, StringComparison.Ordinal));
    }

    [Fact]
    public void A_variable_that_names_no_file_leaves_the_lookup_as_it_is()
    {
        OnLinuxOnly();
        string onPath = Clang(X64);
        CToolchainLocator.CompilerSearch search = Search(CCompilerKind.Clang, "linux-standard-6 x64", Path.Combine(_root, "nothing", "clang"), onPath);

        Assert.Equal(onPath, search.ForMachine()?.CompilerPath);
        Assert.False(search.Pinned);
    }

    [Fact]
    public void One_compiler_under_two_paths_is_run_once()
    {
        OnLinuxOnly();
        string first = Clang(X64);

        // The same folder under a second name, as /bin is /usr/bin on many systems, and the same folder twice on PATH.
        string link = Path.Combine(_root, "link");
        Directory.CreateSymbolicLink(link, Path.GetDirectoryName(first)!);

        // And a link to the file itself, as /usr/bin/clang is a link into the folder of its version.
        string named = Path.Combine(Directory.CreateDirectory(Path.Combine(_root, "named")).FullName, "clang");
        File.CreateSymbolicLink(named, first);

        CToolchainLocator.CompilerSearch search = Search(CCompilerKind.Clang, "linux-standard-6 x64", null, first, Path.Combine(link, "clang"), first, named);

        // A platform none of them builds for makes the lookup go to its end.
        Assert.Equal(first, search.For(Platform("linux-standard-6 arm64"))?.CompilerPath);
        Assert.Single(search.All());
        Assert.Equal(1, search.Described);
        Assert.Equal(2, Runs().Length);
    }

    [Fact]
    public void A_file_that_is_not_the_compiler_is_passed_over_with_a_note()
    {
        OnLinuxOnly();

        // A file that does not run, a "gcc" that is Clang, and a GCC that produces Windows programs, in front of a GCC.
        string broken = Path.Combine(Directory.CreateDirectory(Path.Combine(_root, "broken")).FullName, "gcc");
        File.WriteAllText(broken, "#!/bin/sh\nexit 1\n");
        File.SetUnixFileMode(broken, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        string clang = Compiler("gcc", "clang version 15.0.0", X64);
        string mingw = Compiler("gcc", "gcc (GCC) 13.2.0", "x86_64-w64-mingw32");
        string gcc = Gcc(X64);
        CToolchainLocator.CompilerSearch search = Search(CCompilerKind.Gcc, "linux-standard-6 x64", null, broken, clang, mingw, gcc);

        Assert.Equal(gcc, search.ForMachine()?.CompilerPath);
        Assert.Single(search.All());
        Assert.Equal(3, _notes.Count);
        Assert.Equal($"gcc: '{broken}' exists but did not run.", _notes[0]);
        Assert.Equal($"gcc: '{clang}' is Clang (clang version 15.0.0), not GCC.", _notes[1]);
        Assert.StartsWith($"gcc: '{mingw}' produces programs for Windows (x86_64-w64-mingw32) and is not used.", _notes[2]);
    }

    [Fact]
    public void A_lookup_that_finds_no_file_says_so_once()
    {
        OnLinuxOnly();
        CToolchainLocator.CompilerSearch search = Search(CCompilerKind.Clang, "linux-standard-6 x64", null, Path.Combine(_root, "a", "clang"), Path.Combine(_root, "b", "clang"));

        Assert.Null(search.ForMachine());
        Assert.Null(search.For(Platform("linux-standard-6 arm64")));
        Assert.Empty(search.All());
        Assert.Equal(new[] { "clang: not found" }, _notes);
        Assert.Equal(0, search.Described);
    }

    [Fact]
    public void Where_only_the_first_file_is_the_compiler_nothing_after_it_is_looked_at()
    {
        OnLinuxOnly();

        // Windows: the Clang of Visual Studio for the processor of the machine, and no other.
        string first = Clang(Arm64);
        string second = Clang(X64);
        var search = new CToolchainLocator.CompilerSearch(CCompilerKind.Clang, null, new[] { first, second }, everyOne: false, Platform("linux-standard-6 arm64"), _notes, "");

        NativePlatform x64 = Platform("linux-standard-6 x64");
        Assert.Equal(first, search.For(x64)?.CompilerPath);
        Assert.NotNull(search.For(x64)!.CannotBuildFor(x64));
        Assert.Equal(1, search.Described);
    }

    // ---- A compiler that is named with its version (gcc-14) ---------------------------------------

    /// <summary>A lookup with the files that may be more compilers of the name: the name with a version behind it.</summary>
    private CToolchainLocator.CompilerSearch Search(CCompilerKind kind, string machine, string? pinned, string[] candidates, IEnumerable<string> withVersion) =>
        new(kind, pinned, candidates, everyOne: true, Platform(machine), _notes, "", withVersion);

    private static CS2X.Core.Targets.CompilerVersion Version(string text) => Assert.IsType<CS2X.Core.Targets.CompilerVersion>(CS2X.Core.Targets.CompilerVersion.Parse(text));

    [Fact]
    public void A_version_names_the_newest_compiler_that_says_it_is_of_that_version()
    {
        OnLinuxOnly();

        // A machine with four GCCs in one folder of PATH, as a distribution installs them, and one more in another.
        string system = Folder();
        string gcc = CompilerIn(system, "gcc", "gcc (Ubuntu 13.2.0-23ubuntu4) 13.2.0", X64);
        string gcc12 = CompilerIn(system, "gcc-12", "gcc-12 (Ubuntu 12.3.0-17ubuntu1) 12.3.0", X64);
        string gcc14 = CompilerIn(system, "gcc-14", "gcc-14 (Ubuntu 14.2.0-4ubuntu2) 14.2.0", X64);
        CompilerIn(system, "gcc-ar", "GNU ar (GNU Binutils for Ubuntu) 2.42", X64);
        CompilerIn(system, "x86_64-linux-gnu-gcc-14", "x86_64-linux-gnu-gcc-14 (Ubuntu 14.2.0-4ubuntu2) 14.2.0", X64);

        // What a compiler says decides, never the name of its file: this "gcc-15" is a GCC 14, and the newest one.
        string other = Folder();
        string named15 = CompilerIn(other, "gcc-15", "gcc (GCC) 14.3.0", X64);
        string[] path = { system, other };
        CToolchainLocator.CompilerSearch search = Search(CCompilerKind.Gcc, "linux-standard-6 x64", null,
            path.Select(folder => Path.Combine(folder, "gcc")).ToArray(), CToolchainLocator.FilesWithVersion(path, "gcc"));

        Assert.Equal(named15, search.ForVersion(Version("14"), null)?.CompilerPath);
        Assert.Equal(gcc14, search.ForVersion(Version("14.2"), null)?.CompilerPath);
        Assert.Equal(gcc14, search.ForVersion(Version("14.2.0"), null)?.CompilerPath);
        Assert.Equal(named15, search.ForVersion(Version("14.3"), null)?.CompilerPath);
        Assert.Equal(gcc, search.ForVersion(Version("13"), null)?.CompilerPath);
        Assert.Equal(gcc12, search.ForVersion(Version("12.3.0"), Platform("linux-standard-6 x64"))?.CompilerPath);

        // A version none of them has is no compiler: not the nearest one, and not the one of the name alone.
        Assert.Null(search.ForVersion(Version("15"), null));
        Assert.Null(search.ForVersion(Version("14.1"), null));
        Assert.Null(search.ForVersion(Version("14.2.1"), null));
        Assert.Null(search.ForVersion(Version("1"), null));
        Assert.Null(search.ForVersion(Version("13.2.0.1"), null));

        // The compilers a version can name, in the order of the lookup, and what an error says of them.
        IReadOnlyList<CToolchain> every = search.EveryVersion();
        Assert.Equal(new[] { gcc, gcc12, gcc14, named15 }, every.Select(each => each.CompilerPath));
        Assert.Equal(
            $"The versions of GCC on this machine are: 13.2.0 ({gcc}); 12.3.0 ({gcc12}); 14.2.0 ({gcc14}); 14.3.0 ({named15}).",
            CToolchainLocator.VersionsFound("gcc", every, search.Pinned));

        // Every one was run once, for its version and its target, and no file that is not the name with a version was run at all.
        Assert.Equal(4, search.Described);
        Assert.Equal(8, Runs().Length);
        Assert.All(new[] { gcc, gcc12, gcc14, named15 }, file => Assert.Equal(new[] { file + " --version", file + " -dumpmachine" }, Runs().Where(run => run.StartsWith(file + " ", StringComparison.Ordinal))));
        Assert.Empty(_notes);

        // The name alone is what it was: the first one on PATH.
        Assert.Same(every[0], search.ForMachine());
        Assert.Same(every[0], search.For(Platform("linux-standard-6 x64")));
        Assert.Equal(new[] { every[0] }, search.All());
        Assert.Equal(8, Runs().Length);
    }

    [Fact]
    public void Of_two_compilers_of_one_version_the_first_in_the_order_of_the_lookup_is_used()
    {
        OnLinuxOnly();
        string first = Compiler("gcc-14", "gcc (GCC) 14.2.0", X64);
        string second = Compiler("gcc-14", "gcc (Other) 14.2.0", X64);
        string third = Compiler("gcc", "gcc (Third) 14.2.0", X64);

        // The compilers of the name alone come first, then the files with a version, each in the order of PATH.
        Assert.Equal(third, Search(CCompilerKind.Gcc, "linux-standard-6 x64", null, new[] { third }, new[] { first, second }).ForVersion(Version("14"), null)?.CompilerPath);
        Assert.Equal(first, Search(CCompilerKind.Gcc, "linux-standard-6 x64", null, Array.Empty<string>(), new[] { first, second }).ForVersion(Version("14.2"), null)?.CompilerPath);
        Assert.Equal(second, Search(CCompilerKind.Gcc, "linux-standard-6 x64", null, Array.Empty<string>(), new[] { second, first }).ForVersion(Version("14.2.0"), null)?.CompilerPath);
    }

    [Fact]
    public void A_version_for_a_platform_is_the_newest_compiler_of_it_that_builds_for_the_platform()
    {
        OnLinuxOnly();
        string forX64 = Compiler("gcc", "gcc (GCC) 14.1.0", X64);
        string forArm64 = Compiler("gcc-14", "gcc (GCC) 14.3.0", Arm64);
        string newerForX64 = Compiler("gcc-14", "gcc (GCC) 14.2.0", X64);
        string olderForArm64 = Compiler("gcc-14", "gcc (GCC) 14.2.0", Arm64);
        CToolchainLocator.CompilerSearch search = Search(CCompilerKind.Gcc, "linux-standard-6 x64", null, new[] { forX64 }, new[] { forArm64, newerForX64, olderForArm64 });

        // Without a platform it is for this machine: the newest of all builds for another processor and is passed over.
        Assert.Equal(newerForX64, search.ForVersion(Version("14"), null)?.CompilerPath);
        Assert.Equal(newerForX64, search.ForVersion(Version("14"), Platform("linux-standard-7 x64"))?.CompilerPath);
        Assert.Equal(forX64, search.ForVersion(Version("14.1"), null)?.CompilerPath);

        // For the platform of the other processor it is the newest one that builds for that.
        NativePlatform arm64 = Platform("linux-embedded-6 arm64");
        Assert.Equal(forArm64, search.ForVersion(Version("14"), arm64)?.CompilerPath);
        Assert.Equal(olderForArm64, search.ForVersion(Version("14.2"), arm64)?.CompilerPath);
        Assert.Null(search.ForVersion(Version("14"), arm64)!.CannotBuildFor(arm64));

        // A version whose compilers all build for another processor is the newest of them, which says why it cannot;
        // a compiler of another version that could is not used in its place.
        NativePlatform riscV = Platform("linux-standard-6 riscv64");
        CToolchain? none = search.ForVersion(Version("14"), riscV);
        Assert.Equal(forArm64, none?.CompilerPath);
        Assert.StartsWith("gcc cannot build for platform 'linux-standard-6 riscv64': this compiler is set up for arm64, the platform is riscv64.", none!.CannotBuildFor(riscV));
        CToolchain? onlyX64 = search.ForVersion(Version("14.1"), arm64);
        Assert.Equal(forX64, onlyX64?.CompilerPath);
        Assert.StartsWith("gcc cannot build for platform 'linux-embedded-6 arm64': this compiler is set up for x64, the platform is arm64.", onlyX64!.CannotBuildFor(arm64));

        // All of that asked each compiler once.
        Assert.Equal(4, search.Described);
        Assert.Equal(8, Runs().Length);
    }

    [Fact]
    public void A_compiler_that_is_there_under_its_name_and_under_the_name_with_its_version_is_run_once()
    {
        OnLinuxOnly();

        // "gcc" is a link to "gcc-14" on most systems, and /bin is /usr/bin.
        string system = Folder();
        string gcc14 = CompilerIn(system, "gcc-14", "gcc-14 (Debian 14.2.0-19) 14.2.0", X64);
        string gcc = Path.Combine(system, "gcc");
        File.CreateSymbolicLink(gcc, gcc14);
        string link = Path.Combine(_root, "link");
        Directory.CreateSymbolicLink(link, system);
        string[] path = { system, link };
        CToolchainLocator.CompilerSearch search = Search(CCompilerKind.Gcc, "linux-standard-6 x64", null,
            path.Select(folder => Path.Combine(folder, "gcc")).ToArray(), CToolchainLocator.FilesWithVersion(path, "gcc"));

        // One compiler, under the name the lookup of the name alone found it by.
        CToolchain? found = search.ForVersion(Version("14"), null);
        Assert.Equal(gcc, found?.CompilerPath);
        Assert.Same(found, search.ForMachine());
        Assert.Equal(new[] { found! }, search.EveryVersion());
        Assert.Equal(1, search.Described);
        Assert.Equal(new[] { gcc + " --version", gcc + " -dumpmachine" }, Runs());
    }

    [Fact]
    public void A_compiler_named_by_a_variable_is_the_only_one_for_a_version_too()
    {
        OnLinuxOnly();
        string pinned = Compiler("my-gcc", "gcc (GCC) 13.2.0", X64);
        string onPath = Compiler("gcc", "gcc (GCC) 14.1.0", X64);
        string withVersion = Compiler("gcc-14", "gcc (GCC) 14.2.0", X64);
        CToolchainLocator.CompilerSearch search = Search(CCompilerKind.Gcc, "linux-standard-6 x64", pinned, new[] { onPath }, new[] { withVersion });

        // The version it has names it, by any number of its numbers.
        CToolchain? found = search.ForVersion(Version("13"), null);
        Assert.Equal(pinned, found?.CompilerPath);
        Assert.Same(found, search.ForVersion(Version("13.2.0"), Platform("linux-standard-6 x64")));
        Assert.Same(found, search.ForMachine());

        // Another version names nothing, although the machine has such a GCC: the variable says which GCC there is.
        Assert.Null(search.ForVersion(Version("14"), null));
        Assert.Null(search.ForVersion(Version("14.2"), null));
        Assert.True(search.Pinned);
        Assert.Equal(new[] { found! }, search.EveryVersion());
        Assert.Equal($"The variable CS2X_GCC names the one GCC there is, and it is 13.2.0 ({pinned}).", CToolchainLocator.VersionsFound("gcc", search.EveryVersion(), search.Pinned));

        // Nothing else was run.
        Assert.Equal(1, search.Described);
        Assert.Equal(new[] { pinned + " --version", pinned + " -dumpmachine" }, Runs());
    }

    [Fact]
    public void The_lookup_of_a_name_alone_never_looks_at_the_files_with_a_version()
    {
        OnLinuxOnly();
        string first = Gcc(X64);
        string second = Gcc(X64);
        string withVersion = Compiler("gcc-14", "gcc (GCC) 14.2.0", Arm64);
        int listed = 0;
        IEnumerable<string> Listed()
        {
            listed++;
            yield return withVersion;
        }
        CToolchainLocator.CompilerSearch search = Search(CCompilerKind.Gcc, "linux-standard-6 x64", null, new[] { first, second }, Listed());

        // For this machine, for a platform it builds for, for one no compiler of the name builds for (the lookup goes to
        // its end, and there it ends), and every compiler of the name: as cheap as it was.
        NativePlatform arm64 = Platform("linux-standard-6 arm64");
        Assert.Equal(first, search.ForMachine()?.CompilerPath);
        Assert.Equal(1, search.Described);
        Assert.Equal(first, search.For(Platform("linux-standard-6 x64"))?.CompilerPath);
        Assert.Equal(1, search.Described);
        Assert.Equal(first, search.For(arm64)?.CompilerPath);
        Assert.NotNull(search.For(arm64)!.CannotBuildFor(arm64));
        Assert.Equal(2, search.All().Count);
        Assert.Equal(2, search.Described);
        Assert.Equal(0, listed);
        Assert.DoesNotContain(Runs(), run => run.StartsWith(withVersion, StringComparison.Ordinal));

        // Only a version makes the lookup go further, once.
        Assert.Equal(withVersion, search.ForVersion(Version("14"), arm64)?.CompilerPath);
        Assert.Equal(withVersion, search.ForVersion(Version("14.2"), arm64)?.CompilerPath);
        Assert.Equal(1, listed);
        Assert.Equal(3, search.Described);

        // And the name alone stays what it was after it: the file with a version is no compiler of the name alone.
        Assert.Equal(first, search.For(arm64)?.CompilerPath);
        Assert.Equal(2, search.All().Count);
    }

    [Fact]
    public void A_file_with_a_version_in_its_name_that_is_not_the_compiler_is_passed_over_with_a_note()
    {
        OnLinuxOnly();
        string broken = Path.Combine(Folder(), "clang-19");
        File.WriteAllText(broken, "#!/bin/sh\nexit 1\n");
        File.SetUnixFileMode(broken, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        string clang = Compiler("clang", "Ubuntu clang version 18.1.3 (1ubuntu1)", X64);
        string clang19 = Compiler("clang-19", "Ubuntu clang version 19.1.1 (1ubuntu1~24.04.2)", X64);
        string clang20 = Compiler("clang-20", "Ubuntu clang version 20.1.2 (0ubuntu1)", X64);
        CToolchainLocator.CompilerSearch search = Search(CCompilerKind.Clang, "linux-standard-6 x64", null, new[] { clang }, new[] { broken, clang19, clang20, Path.Combine(_root, "nothing", "clang-21") });

        Assert.Equal(clang19, search.ForVersion(Version("19"), null)?.CompilerPath);
        Assert.Equal(clang20, search.ForVersion(Version("20.1"), null)?.CompilerPath);
        Assert.Equal(clang, search.ForVersion(Version("18.1.3"), null)?.CompilerPath);
        Assert.Null(search.ForVersion(Version("21"), null));
        Assert.Equal(new[] { $"clang: '{broken}' exists but did not run." }, _notes);
        Assert.Equal(
            $"The versions of Clang on this machine are: 18.1.3 ({clang}); 19.1.1 ({clang19}); 20.1.2 ({clang20}).",
            CToolchainLocator.VersionsFound("clang", search.EveryVersion(), search.Pinned));

        // A "gcc-14" that is Clang is no GCC 14.
        _notes.Clear();
        string notGcc = Compiler("gcc-14", "clang version 14.0.0", X64);
        CToolchainLocator.CompilerSearch gcc = Search(CCompilerKind.Gcc, "linux-standard-6 x64", null, Array.Empty<string>(), new[] { notGcc });
        Assert.Null(gcc.ForVersion(Version("14"), null));
        Assert.Equal(new[] { $"gcc: '{notGcc}' is Clang (clang version 14.0.0), not GCC." }, _notes);
        Assert.Equal("No GCC was found on this machine.", CToolchainLocator.VersionsFound("gcc", gcc.EveryVersion(), gcc.Pinned));
    }

    // ---- The compilers of this machine ------------------------------------------------------------

    [Theory]
    [InlineData("gcc")]
    [InlineData("clang")]
    public void The_compiler_of_a_name_on_this_machine_is_the_one_for_this_machine(string name)
    {
        CToolchain? found = CToolchainLocator.Find(name);
        Assert.SkipWhen(found == null, $"C compiler '{name}' was not found on this machine.");

        // A build without --platform and a build for the platform of the machine use the same compiler.
        Assert.Same(found, CToolchainLocator.Find(name, PlatformCatalog.Host()));

        // The others of the name are other files, each found once.
        IReadOnlyList<CToolchain> others = CToolchainLocator.FindOthers();
        Assert.DoesNotContain(found, others);
        Assert.Equal(others.Count, others.Select(each => each.CompilerPath).Distinct().Count());

        // When any compiler of the name builds for this machine, the one found does.
        NativePlatform machine = PlatformCatalog.Host();
        if (others.Any(each => each.Name == name && each.CannotBuildFor(machine) == null)) Assert.Null(found!.CannotBuildFor(machine));
    }
}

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
    private string Compiler(string name, string version, string triple)
    {
        string folder = Directory.CreateDirectory(Path.Combine(_root, (++_folders).ToString())).FullName;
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

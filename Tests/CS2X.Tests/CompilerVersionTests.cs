using System.Runtime.InteropServices;
using CS2X.Core.Platforms;
using CS2X.Core.Targets;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using CS2X.Emitter.Java;
using CS2X.Emitter.JS;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of a C compiler that is named with its version: "cs2x --compiler gcc-14", "clang-20",
/// "msvc-14.29" (CompilerVersion, CToolchainLocator.Find(name, version, platform)).
///
///   the word        the name of the compiler, "-" and numbers with points between them; what
///                   it is taken apart into, and what is no such word
///   the version     named by as many numbers as are given, and compared with what the compiler
///                   says it is; of several the newest that builds for the platform
///   Visual C++      the toolsets a version names, and which of them a platform gets, over a
///                   list of setups that is not the one of this machine
///   no such one     the error with the versions the machine has, and never another compiler
///
/// These need no compiler. The lookup of GCC and Clang on PATH with compilers that are scripts
/// is in CompilerSearchTests, which runs on Linux. The last part builds with the compilers of
/// the machine of the test run through the command line; the ones that set up every Visual C++
/// of the machine are tests of the compilers and are paused like the others of their kind
/// (TestEnvironment.SkipOlderMsvc).
/// </summary>
public sealed class CompilerVersionTests
{
    private static string Project => TestEnvironment.ProgramDirectory("Apps/HelloWorld");

    private static string FreshDirectory(string name)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "compiler-versions", TestEnvironment.PathName(name));
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        return directory;
    }

    private static NativePlatform Platform(string name) => Assert.IsType<NativePlatform>(TestEnvironment.FindPlatform(name));

    private static CompilerVersion Version(string text) => Assert.IsType<CompilerVersion>(CompilerVersion.Parse(text));

    // ---- The word -----------------------------------------------------------------------------------

    [Theory]
    [InlineData("14", new[] { 14 })]
    [InlineData("14.29", new[] { 14, 29 })]
    [InlineData("14.29.30133", new[] { 14, 29, 30133 })]
    [InlineData("0.9", new[] { 0, 9 })]
    [InlineData("2022", new[] { 2022 })]
    public void A_version_is_numbers_with_points_between_them(string text, int[] parts)
    {
        CompilerVersion version = Version(text);
        Assert.Equal(parts, version.Parts);
        Assert.Equal(text, version.Text);
        Assert.Equal(text, version.ToString());
        Assert.Equal(text, CompilerVersion.TextOf(version.Parts));
    }

    [Theory]
    [InlineData("")]
    [InlineData("14.")]
    [InlineData(".14")]
    [InlineData("14..2")]
    [InlineData("14x")]
    [InlineData("v14")]
    [InlineData("14-2")]
    [InlineData("14.2-rc1")]
    [InlineData("14 ")]
    [InlineData("+14")]
    [InlineData("1234567890")] // no compiler has such a number, and it is not read as one
    [InlineData("١٤")] // digits of another script are not the digits of a version
    public void Anything_else_is_no_version(string text)
    {
        Assert.Null(CompilerVersion.Parse(text));
        Assert.Null(CompilerVersion.PartsOf(text));
    }

    [Theory]
    [InlineData("gcc-14", "gcc", "14")]
    [InlineData("GCC-14.2.0", "gcc", "14.2.0")]
    [InlineData("clang-20", "clang", "20")]
    [InlineData("Clang-20.1", "clang", "20.1")]
    [InlineData("msvc-14", "msvc", "14")]
    [InlineData("MSVC-14.29", "msvc", "14.29")]
    [InlineData("msvc-14.29.30133", "msvc", "14.29.30133")]
    [InlineData("msvc-2022", "msvc", "2022")] // a word, and no Visual C++: the number is the one of the toolset
    [InlineData("gcc", "gcc", null)]
    [InlineData("Clang", "clang", null)]
    [InlineData("msvc", "msvc", null)]
    public void The_C_target_takes_a_compiler_with_its_version_apart_in_one_place(string word, string name, string? version)
    {
        Target c = CCompiler.Target;
        Assert.True(c.CompilersHaveVersions);
        Assert.True(c.TakesCompiler(word, out string compiler, out LanguageStandard? standard, out CompilerVersion? named));
        Assert.Equal(name, compiler);
        Assert.Null(standard);
        Assert.Equal(version, named?.Text);

        // The three places that read a word of --compiler agree: it is a compiler, of the target c, and the name comes back alone.
        Assert.True(c.TakesCompiler(word, out string again, out _));
        Assert.Equal(name, again);
        Assert.Same(c, BuildSelection.TargetOf(CS2X.CLI.Program.Targets, word));
        Assert.Null(BuildSelection.UnknownCompiler(CS2X.CLI.Program.Targets, word));
        Assert.Equal(name, BuildSelection.ResolveCompiler(c, word, namesAreOpen: true, out LanguageStandard? none, out CompilerVersion? resolved, out string? error));
        Assert.Null(error);
        Assert.Null(none);
        Assert.Equal(version, resolved?.Text);
        Assert.Equal(name, BuildSelection.ResolveCompiler(c, word, namesAreOpen: false, out _, out error));
        Assert.Null(error);

        BuildSelection? selection = BuildSelection.Resolve(c, CS2X.CLI.Program.Targets, "win-11", "x64", word, compilerNamesAreOpen: true, out error);
        Assert.Null(error);
        Assert.Equal(name, selection!.Compiler);
        Assert.Equal(version, selection.CompilerVersion?.Text);
    }

    [Theory]
    [InlineData("gcc-")]
    [InlineData("gcc-14x")]
    [InlineData("gcc-14.")]
    [InlineData("gcc-14-base")]
    [InlineData("gcc14")]
    [InlineData("clang-cl")]
    [InlineData("msvc-v143")]
    [InlineData("riscv64-linux-gnu-gcc")]
    [InlineData("x86_64-linux-gnu-gcc-14")]
    [InlineData("/usr/bin/gcc-14")]
    [InlineData("emcc-3")] // the compilers of the hosted platforms have no version
    [InlineData("emcc-fastcomp-1")]
    [InlineData("nacl-gcc-4")]
    [InlineData("pnacl-clang-3")]
    [InlineData("auto-14")]
    public void A_word_that_is_no_name_with_a_version_is_no_compiler(string word)
    {
        Assert.False(CCompiler.Target.TakesCompiler(word, out string compiler, out _, out CompilerVersion? version));
        Assert.Equal("", compiler);
        Assert.Null(version);
        Assert.StartsWith($"unknown compiler '{word}' (--compiler). ", BuildSelection.UnknownCompiler(CS2X.CLI.Program.Targets, word));
    }

    [Fact]
    public void The_other_names_of_the_command_line_have_no_version_of_a_tool()
    {
        // "auto" and the compilers of the hosted platforms come back as they are, without a version.
        Target c = CCompiler.Target;
        Assert.Equal("auto", BuildSelection.ResolveCompiler(c, "AUTO", namesAreOpen: true, out _, out CompilerVersion? version, out string? error));
        Assert.Null(version);
        Assert.Null(error);
        Assert.Null(BuildSelection.ResolveCompiler(c, null, namesAreOpen: true, out _, out version, out error));
        Assert.Null(version);
        foreach (string hosted in c.PlatformCompilers)
        {
            Assert.False(c.TakesCompiler(hosted, out _, out _, out version));
            Assert.Equal(hosted, BuildSelection.ResolveCompiler(c, hosted, namesAreOpen: true, out _, out version, out error));
            Assert.Null(version);
            Assert.Null(error);
            Assert.Null(BuildSelection.UnknownCompiler(CS2X.CLI.Program.Targets, hosted));
        }

        // The number in the name of a compiler of another target is the version of its language, as it was, and no target but C and HLSL
        // (fxc and dxc: HlslCompilerVersionTests) has versions of a tool.
        Assert.All(CS2X.CLI.Program.Targets.Skip(1), target => Assert.Equal(target.Name == "hlsl", target.CompilersHaveVersions));
        Assert.True(JavaCompiler.Target.TakesCompiler("javac-25", out string javac, out LanguageStandard? java, out version));
        Assert.Equal("javac", javac);
        Assert.NotNull(java);
        Assert.Null(version);
        Assert.False(JavaCompiler.Target.TakesCompiler("javac-17", out _, out _, out version));
        Assert.Null(version);
        Assert.True(JSCompiler.Target.TakesCompiler("js-chrome-41", out string js, out _, out version));
        Assert.Equal("js-chrome-41", js);
        Assert.Null(version);
    }

    // ---- The version a compiler says it has ---------------------------------------------------------

    [Theory]
    [InlineData("14", "14.44.35207", true)] // msvc-14 is any 14.x
    [InlineData("14", "14.16.27023", true)]
    [InlineData("14.29", "14.29.30133", true)] // msvc-14.29 is any 14.29: the last number changes with every update
    [InlineData("14.29", "14.29.30159", true)]
    [InlineData("14.29.30133", "14.29.30133", true)]
    [InlineData("14.29.30133", "14.29.30159", false)]
    [InlineData("14.2", "14.29.30133", false)] // a number is a number: 2 is not 20 to 29
    [InlineData("14.2", "14.20.27508", false)]
    [InlineData("14.2", "14.2.0", true)]
    [InlineData("14.4", "14.44.35207", false)]
    [InlineData("1", "14.44.35207", false)]
    [InlineData("15", "14.44.35207", false)]
    [InlineData("19.44", "14.44.35207", false)] // the version of cl is not the one of the toolset
    [InlineData("14.44.35207.1", "14.44.35207", false)] // more numbers than the compiler says
    [InlineData("13", "13.2.0", true)]
    [InlineData("13.2.0", "13.2", false)]
    public void A_version_names_a_compiler_by_as_many_numbers_as_it_has(string named, string reported, bool matches)
    {
        Assert.Equal(matches, Version(named).Matches(CompilerVersion.PartsOf(reported)!));
    }

    [Fact]
    public void A_compiler_that_does_not_say_its_version_is_named_by_none()
    {
        Assert.False(Version("14").Matches(Array.Empty<int>()));
        Assert.Equal("", CompilerVersion.TextOf(Array.Empty<int>()));
    }

    [Theory]
    [InlineData("14.2.0", "14.1.9", 1)]
    [InlineData("14.44.35207", "14.52.37025", -1)]
    [InlineData("14.44.35207", "14.44.35207", 0)]
    [InlineData("14.44", "14.44.0", 0)]
    [InlineData("14.44.1", "14.44", 1)]
    [InlineData("9.5.0", "10.1.0", -1)] // by its numbers, not by its text
    public void The_newer_of_two_versions_is_told_number_by_number(string first, string second, int sign)
    {
        Assert.Equal(sign, Math.Sign(CompilerVersion.Compare(CompilerVersion.PartsOf(first)!, CompilerVersion.PartsOf(second)!)));
        Assert.Equal(-sign, Math.Sign(CompilerVersion.Compare(CompilerVersion.PartsOf(second)!, CompilerVersion.PartsOf(first)!)));
    }

    /// <summary>A compiler that was not found anywhere: what it is, the line it prints, and what it builds for.</summary>
    private static CToolchain Compiler(CCompilerKind kind, string line, string path = "compiler", CpuArchitecture architecture = CpuArchitecture.X64, OperatingSystemFamily system = OperatingSystemFamily.Linux)
    {
        return new CToolchain(kind, path, line, null) { OperatingSystem = system, Architecture = architecture };
    }

    [Theory]
    [InlineData(CCompilerKind.Gcc, "gcc (Ubuntu 13.2.0-23ubuntu4) 13.2.0", "13.2.0")]
    [InlineData(CCompilerKind.Gcc, "gcc (GCC) 16.2.1 20261105 (Red Hat 16.2.1-3)", "16.2.1")]
    [InlineData(CCompilerKind.Gcc, "riscv64-linux-gnu-gcc-14 (Bianbu 14.2.0-4ubuntu2~24.04bb1) 14.2.0", "14.2.0")]
    [InlineData(CCompilerKind.Gcc, "gcc-12 (Debian 12.2.0-14) 12.2.0", "12.2.0")]
    [InlineData(CCompilerKind.Gcc, "test", "")]
    [InlineData(CCompilerKind.Clang, "clang version 22.1.3 (https://github.com/llvm/llvm-project e9846648fd6183ee6d8cbdb4502213fcf902a211)", "22.1.3")]
    [InlineData(CCompilerKind.Clang, "Ubuntu clang version 18.1.3 (1ubuntu1)", "18.1.3")]
    [InlineData(CCompilerKind.Clang, "Bianbu clang version 18.1.8 (11bb1)", "18.1.8")]
    [InlineData(CCompilerKind.Clang, "Apple clang version 17.0.0 (clang-1700.0.13.5)", "17.0.0")] // the Clang of Apple's build tools is clang-17
    [InlineData(CCompilerKind.Clang, "test", "")]
    public void The_version_of_a_GCC_and_of_a_Clang_is_the_one_it_prints(CCompilerKind kind, string line, string version)
    {
        CToolchain compiler = Compiler(kind, line);
        Assert.Equal(version, CompilerVersion.TextOf(compiler.ToolVersion));
        Assert.Equal(version.Length == 0 ? compiler.Name : compiler.Name + " " + version, compiler.NameAndVersion);

        // The same numbers the rules that go by a version of a compiler read (CBuilder.GccFullVersion, ClangVersion).
        if (version.Length == 0) return;
        int[] numbers = CompilerVersion.PartsOf(version)!.ToArray();
        if (kind == CCompilerKind.Gcc) Assert.Equal(new Version(numbers[0], numbers[1]), CBuilder.GccFullVersion(compiler));
        else Assert.Equal(numbers[0], CBuilder.ClangVersion(compiler));
    }

    [Fact]
    public void The_version_of_a_Visual_C_plus_plus_is_the_one_of_its_toolset()
    {
        // Not the one its cl prints: a toolset 14.52.37025 has a cl that says 19.52.37032.
        var msvc = new CToolchain(CCompilerKind.Msvc, "cl.exe", "Microsoft (R) C/C++ Optimizing Compiler Version 19.52.37032 for x64", null) { ToolsetVersion = new[] { 14, 52, 37025 }, MsvcVersion = 1952 };
        Assert.Equal(new[] { 14, 52, 37025 }, msvc.ToolVersion);
        Assert.Equal("msvc 14.52.37025", msvc.NameAndVersion);
        Assert.True(Version("14.52").Matches(msvc.ToolVersion));
        Assert.False(Version("19.52").Matches(msvc.ToolVersion));
        Assert.Empty(new CToolchain(CCompilerKind.Msvc, "cl.exe", "Microsoft C/C++ compiler", null).ToolVersion);
    }

    [Fact]
    public void Of_the_compilers_a_version_names_the_newest_that_builds_for_the_platform_is_used()
    {
        NativePlatform x64 = Platform("linux-standard-6 x64");
        NativePlatform arm64 = Platform("linux-standard-6 arm64");
        NativePlatform riscV = Platform("linux-standard-6 riscv64");
        CToolchain old = Compiler(CCompilerKind.Gcc, "gcc (GCC) 14.1.0", "/usr/bin/gcc-14");
        CToolchain newer = Compiler(CCompilerKind.Gcc, "gcc (GCC) 14.3.0", "/opt/gcc/bin/gcc");
        CToolchain same = Compiler(CCompilerKind.Gcc, "gcc (Other) 14.3.0", "/opt/other/bin/gcc");
        CToolchain forArm = Compiler(CCompilerKind.Gcc, "gcc (GCC) 14.4.0", "/opt/arm/bin/gcc", CpuArchitecture.Arm64);

        // The newest one, wherever it is in the order of the lookup; of two of one version the first.
        Assert.Same(newer, CToolchainLocator.Newest(new[] { old, newer, same }, x64));
        Assert.Same(same, CToolchainLocator.Newest(new[] { same, old, newer }, x64));

        // One that does not build for the platform is passed over for one that does, also when it is newer.
        Assert.Same(newer, CToolchainLocator.Newest(new[] { forArm, old, newer }, x64));
        Assert.Same(forArm, CToolchainLocator.Newest(new[] { old, newer, forArm }, arm64));

        // When none builds for the platform it is the newest one, which says why it cannot.
        CToolchain? none = CToolchainLocator.Newest(new[] { old, forArm, newer }, riscV);
        Assert.Same(forArm, none);
        Assert.StartsWith("gcc cannot build for platform 'linux-standard-6 riscv64': this compiler is set up for arm64", none!.CannotBuildFor(riscV));
        Assert.Null(CToolchainLocator.Newest(Array.Empty<CToolchain>(), x64));
    }

    [Fact]
    public void A_version_that_names_no_GCC_or_Clang_is_answered_with_the_versions_there_are()
    {
        CToolchain first = Compiler(CCompilerKind.Gcc, "gcc (Ubuntu 14.2.0-4ubuntu2) 14.2.0", "/usr/bin/gcc");
        CToolchain second = Compiler(CCompilerKind.Gcc, "gcc-13 (Ubuntu 13.3.0-6ubuntu2) 13.3.0", "/usr/bin/gcc-13");
        CToolchain silent = Compiler(CCompilerKind.Gcc, "test", "/opt/test/gcc");
        Assert.Equal("The versions of GCC on this machine are: 14.2.0 (/usr/bin/gcc); 13.3.0 (/usr/bin/gcc-13); of an unknown version (/opt/test/gcc).", CToolchainLocator.VersionsFound("gcc", new[] { first, second, silent }, pinned: false));
        Assert.Equal("No GCC was found on this machine.", CToolchainLocator.VersionsFound("gcc", Array.Empty<CToolchain>(), pinned: false));
        Assert.Equal("No Clang was found on this machine.", CToolchainLocator.VersionsFound("clang", Array.Empty<CToolchain>(), pinned: true));

        // A compiler a variable names is the only one of its name, with a version too.
        Assert.Equal("The variable CS2X_GCC names the one GCC there is, and it is 14.2.0 (/usr/bin/gcc).", CToolchainLocator.VersionsFound("gcc", new[] { first }, pinned: true));
        CToolchain clang = Compiler(CCompilerKind.Clang, "clang version 22.1.3", "/opt/llvm/bin/clang");
        Assert.Equal("The variable CS2X_CLANG names the one Clang there is, and it is 22.1.3 (/opt/llvm/bin/clang).", CToolchainLocator.VersionsFound("CLANG", new[] { clang }, pinned: true));
        Assert.Equal("The versions of Clang on this machine are: 22.1.3 (/opt/llvm/bin/clang).", CToolchainLocator.VersionsFound("clang", new[] { clang }, pinned: false));
    }

    [Fact]
    public void The_files_that_may_be_more_compilers_of_a_name_are_the_name_with_a_version()
    {
        string root = Directory.CreateTempSubdirectory("cs2x-versions-").FullName;
        try
        {
            string first = Directory.CreateDirectory(Path.Combine(root, "first")).FullName;
            string second = Directory.CreateDirectory(Path.Combine(root, "second")).FullName;
            foreach (string name in new[] { "gcc", "gcc-14", "gcc-9", "gcc-13.2", "gcc-ar", "gcc-14-base", "gcc-14x", "gcc-", "x86_64-linux-gnu-gcc-14", "clang-19", "gcc-nm-14" }) File.WriteAllText(Path.Combine(first, name), "");
            foreach (string name in new[] { "gcc-12", "clang", "clang-18", "clang-cl", "clang-format-18", "clang++-18" }) File.WriteAllText(Path.Combine(second, name), "");

            // In the order of the directories and by name within one; a directory that is not there is passed over.
            string[] directories = { Path.Combine(root, "none"), first, second, first };
            Assert.Equal(
                new[] { Path.Combine(first, "gcc-13.2"), Path.Combine(first, "gcc-14"), Path.Combine(first, "gcc-9"), Path.Combine(second, "gcc-12"), Path.Combine(first, "gcc-13.2"), Path.Combine(first, "gcc-14"), Path.Combine(first, "gcc-9") },
                CToolchainLocator.FilesWithVersion(directories, "gcc"));
            Assert.Equal(new[] { Path.Combine(first, "clang-19"), Path.Combine(second, "clang-18") }, CToolchainLocator.FilesWithVersion(new[] { first, second }, "clang"));
            Assert.Empty(CToolchainLocator.FilesWithVersion(new[] { first, second }, "msvc"));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }

        Assert.True(CToolchainLocator.IsNameWithVersion("gcc-14", "gcc"));
        Assert.True(CToolchainLocator.IsNameWithVersion("clang-19.1", "clang"));
        Assert.False(CToolchainLocator.IsNameWithVersion("gcc", "gcc"));
        Assert.False(CToolchainLocator.IsNameWithVersion("gcc-14", "clang"));
        Assert.False(CToolchainLocator.IsNameWithVersion("clang-cl", "clang"));
    }

    // ---- Visual C++: the toolsets a version names, and which of them a platform gets ----------------

    private static MsvcSetup Setup(string product, string version, CpuArchitecture architecture, bool windowsXP = false)
    {
        return new MsvcSetup(@"C:\VS\" + product.Replace("Visual Studio ", ""), product, System.Version.Parse(version), architecture, windowsXP);
    }

    /// <summary>
    /// The setups of a machine with four Visual Studio installations, in the order the setups of
    /// a machine are in (MsvcSetup.FindAll): newest compiler first, and of one compiler the
    /// ordinary setup before the Windows XP one. Only the newest has a compiler for ARM64, and
    /// Visual Studio 2022 is there twice with one toolset, as the Build Tools beside it are.
    /// </summary>
    private static readonly MsvcSetup[] Setups =
    {
        Setup("Visual Studio 2026", "14.52.37025", CpuArchitecture.X64),
        Setup("Visual Studio 2026", "14.52.37025", CpuArchitecture.X86),
        Setup("Visual Studio 2026", "14.52.37025", CpuArchitecture.Arm64),
        Setup("Visual Studio 2022", "14.44.35207", CpuArchitecture.X64),
        Setup("Visual Studio 2022", "14.44.35207", CpuArchitecture.X86),
        Setup("Visual Studio Build Tools 2022", "14.44.35207", CpuArchitecture.X64),
        Setup("Visual Studio 2019", "14.29.30159", CpuArchitecture.X64),
        Setup("Visual Studio 2019", "14.29.30133", CpuArchitecture.X64),
        Setup("Visual Studio 2019", "14.29.30133", CpuArchitecture.X86),
        Setup("Visual Studio 2019", "14.20.27508", CpuArchitecture.X64),
        Setup("Visual Studio 2017", "14.16.27023", CpuArchitecture.X64),
        Setup("Visual Studio 2017", "14.16.27023", CpuArchitecture.X86),
        Setup("Visual Studio 2017", "14.16.27023", CpuArchitecture.X64, windowsXP: true),
        Setup("Visual Studio 2017", "14.16.27023", CpuArchitecture.X86, windowsXP: true),
    };

    /// <summary>The setup a version and a platform get from <see cref="Setups"/>, as one line: its toolset, its product and whether it is the Windows XP setup; "none" where the version has no compiler for the processor.</summary>
    private static string Chosen(string version, string platform)
    {
        MsvcSetup? first = MsvcSetup.InOrderFor(MsvcSetup.Named(Setups, Version(version)), Platform(platform)).FirstOrDefault();
        return first == null ? "none" : $"{first.ToolsVersion} {first.Product.Replace("Visual Studio ", "")}{(first.WindowsXP ? " XP" : "")}";
    }

    [Theory]
    [InlineData("14", 14)]
    [InlineData("14.52", 3)]
    [InlineData("14.44", 3)] // of both installations
    [InlineData("14.29", 3)] // 14.29.30159 and 14.29.30133
    [InlineData("14.29.30133", 2)]
    [InlineData("14.2", 0)] // not 14.20 and not 14.29
    [InlineData("14.20", 1)]
    [InlineData("14.16", 4)] // the ordinary setups and the Windows XP ones
    [InlineData("14.30", 0)]
    [InlineData("15", 0)]
    [InlineData("19.44", 0)] // the version of cl
    [InlineData("2022", 0)] // the year of Visual Studio
    [InlineData("17", 0)] // the version of Visual Studio
    public void A_version_names_the_Visual_C_plus_plus_toolsets_whose_version_begins_with_its_numbers(string version, int count)
    {
        IReadOnlyList<MsvcSetup> named = MsvcSetup.Named(Setups, Version(version));
        Assert.Equal(count, named.Count);
        Assert.All(named, setup => Assert.StartsWith(version + ".", setup.ToolsVersion + "."));

        // In the order they were in: newest compiler first.
        Assert.Equal(Setups.Where(named.Contains), named);
    }

    [Theory]
    // The version alone, on a Windows its libraries are made for: that compiler, for the processor of the platform.
    [InlineData("14.52", "win-11 x64", "14.52.37025 2026")]
    [InlineData("14.52", "win-11 arm64", "14.52.37025 2026")]
    [InlineData("14.52", "win-10 x86", "14.52.37025 2026")]
    [InlineData("14.44", "win-7 x64", "14.44.35207 2022")]
    [InlineData("14.29.30133", "win-10 x64", "14.29.30133 2019")]
    // Of several builds of one version the newest; of one toolset in two installations the first.
    [InlineData("14.29", "win-10 x64", "14.29.30159 2019")]
    [InlineData("14.29", "win-10 x86", "14.29.30133 2019")]
    [InlineData("14.44", "win-10 x64", "14.44.35207 2022")]
    // The Windows XP setup is the one of that compiler whose libraries are made for Windows XP, and the ordinary one is for the rest.
    [InlineData("14.16", "win-xp x86", "14.16.27023 2017 XP")]
    [InlineData("14.16", "win-xp x64", "14.16.27023 2017 XP")]
    [InlineData("14.16", "win-vista x64", "14.16.27023 2017")]
    [InlineData("14.16", "win-10 x64", "14.16.27023 2017")]
    [InlineData("14.16", "win-10 x86", "14.16.27023 2017")]
    // The major number alone: the newest whose libraries are made for the Windows of the platform.
    [InlineData("14", "win-11 x64", "14.52.37025 2026")]
    [InlineData("14", "win-10 arm64", "14.52.37025 2026")]
    [InlineData("14", "win-8 x64", "14.44.35207 2022")]
    [InlineData("14", "win-7 x86", "14.44.35207 2022")]
    [InlineData("14", "win-vista x64", "14.29.30159 2019")]
    [InlineData("14", "win-xp x86", "14.16.27023 2017 XP")]
    // A version whose libraries are made for a newer Windows builds the platform all the same (with a note): it was named.
    [InlineData("14.52", "win-7 x64", "14.52.37025 2026")]
    [InlineData("14.52", "win-xp x86", "14.52.37025 2026")]
    [InlineData("14.44", "win-vista x64", "14.44.35207 2022")]
    [InlineData("14.29", "win-xp x64", "14.29.30159 2019")]
    // No compiler of that version for the processor.
    [InlineData("14.44", "win-11 arm64", "none")]
    [InlineData("14.16", "win-10 arm64", "none")]
    [InlineData("14.20", "win-10 x86", "none")]
    public void Among_the_toolsets_a_version_names_the_platform_gets_the_newest_one_made_for_it(string version, string platform, string chosen)
    {
        Assert.Equal(chosen, Chosen(version, platform));
    }

    [Fact]
    public void The_choice_a_platform_makes_without_a_version_has_no_part_in_a_version()
    {
        // win-7 is built with Visual Studio 2019 when "msvc" is named alone (MsvcSetup.ChoiceFor), which the tests of the
        // platforms hold it to. With a version it is that version, also where another one is the one of the platform.
        NativePlatform seven = Platform("win-7 x64");
        MsvcSetup.Choice choice = Assert.IsType<MsvcSetup.Choice>(MsvcSetup.ChoiceFor(seven));
        Assert.Equal("Visual Studio 2019", choice.Product);
        Assert.Equal("14.44.35207 2022", Chosen("14", "win-7 x64"));
        Assert.Equal("14.44.35207 2022", Chosen("14.44", "win-7 x64"));
        Assert.Equal("14.16.27023 2017", Chosen("14.16", "win-7 x64"));
        Assert.False(choice.Is(MsvcSetup.InOrderFor(MsvcSetup.Named(Setups, Version("14")), seven)[0], seven));
    }

    [Fact]
    public void Every_toolset_of_a_version_for_the_processor_is_tried_those_made_for_the_platform_first()
    {
        // One that cannot be set up is passed over for the next: the whole order, not the first alone.
        string[] Order(string version, string platform) => MsvcSetup.InOrderFor(MsvcSetup.Named(Setups, Version(version)), Platform(platform))
            .Select(setup => $"{setup.ToolsVersion} {setup.Product.Replace("Visual Studio ", "")}{(setup.WindowsXP ? " XP" : "")}").ToArray();

        Assert.Equal(new[] { "14.44.35207 2022", "14.44.35207 Build Tools 2022" }, Order("14.44", "win-11 x64"));
        Assert.Equal(new[] { "14.16.27023 2017 XP", "14.16.27023 2017" }, Order("14.16", "win-xp x86"));
        Assert.Equal(new[] { "14.16.27023 2017", "14.16.27023 2017 XP" }, Order("14.16", "win-10 x86"));
        Assert.Equal(
            new[] { "14.29.30159 2019", "14.29.30133 2019", "14.20.27508 2019", "14.16.27023 2017", "14.16.27023 2017 XP", "14.52.37025 2026", "14.44.35207 2022", "14.44.35207 Build Tools 2022" },
            Order("14", "win-vista x64"));
        Assert.Empty(Order("14.44", "win-11 arm64"));
    }

    [Fact]
    public void The_messages_about_Visual_C_plus_plus_name_its_versions_with_their_products_and_processors()
    {
        Assert.Equal(
            "14.52.37025 (Visual Studio 2026); 14.44.35207 (Visual Studio 2022); 14.44.35207 (Visual Studio Build Tools 2022); 14.29.30159 (Visual Studio 2019); 14.29.30133 (Visual Studio 2019); 14.20.27508 (Visual Studio 2019); 14.16.27023 (Visual Studio 2017)",
            MsvcSetup.VersionsOf(Setups));
        Assert.Equal("", MsvcSetup.VersionsOf(Array.Empty<MsvcSetup>()));

        // What a version has compilers for, for the refusal of a processor it has none for.
        Assert.Equal("Visual C++ 14.16.27023 (Visual Studio 2017) for x64 and x86", MsvcSetup.ProcessorsOf(MsvcSetup.Named(Setups, Version("14.16"))));
        Assert.Equal(
            "Visual C++ 14.44.35207 (Visual Studio 2022) for x64 and x86; Visual C++ 14.44.35207 (Visual Studio Build Tools 2022) for x64",
            MsvcSetup.ProcessorsOf(MsvcSetup.Named(Setups, Version("14.44"))));
        Assert.Equal("The number is the version of the compiler toolset (14.44), not the one of Visual Studio (2022, 17) or of cl (19.44).", MsvcSetup.VersionWords);
        Assert.Equal(new[] { 14, 52, 37025 }, Setups[0].ToolsVersionNumbers);
    }

    // ---- The command line, with the compilers of this machine ---------------------------------------

    [Fact]
    public void The_lists_and_the_help_of_the_command_line_say_how_a_version_is_named()
    {
        TestEnvironment.CommandLineResult targets = TestEnvironment.CommandLine("targets");
        Assert.Equal(0, targets.ExitCode);
        Assert.Contains(
            "\nFor the target c, --compiler gcc, clang, msvc may each have the version of the compiler behind the name, in numbers (gcc-14, msvc-14.44): by as many numbers as are given, " +
            "the newest compiler of that version on this machine that builds for the platform, and no other. Run 'cs2x toolchains' for the versions this machine has.\n",
            targets.Output);
        // One such line for the C compilers and one for the compilers of HLSL (HlslCompilerVersionTests).
        Assert.Equal(new[] { "For the target c,", "For the target hlsl," },
            targets.Output.Split('\n').Where(line => line.Contains("the version of the compiler behind the name")).Select(line => line.Substring(0, line.IndexOf(',') + 1)));

        string help = string.Join(" ", TestEnvironment.CommandLine("--help").Output.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        Assert.Contains(
            "Each of the three is also named with the version of the compiler behind it, in numbers: gcc-14, clang-20, msvc-14, msvc-14.44. That is the newest compiler of the machine " +
            "whose own version begins with those numbers (msvc-14 is any 14.x, msvc-14.44 any 14.44.x; for msvc the number is the one of the compiler toolset, not of Visual Studio or of cl), " +
            "and when the machine has none the build ends with the versions it has: no other compiler is used in its place. 'cs2x toolchains' lists the versions.",
            help);

        // "cs2x toolchains" has every compiler a version can name, with the version it is named by.
        string[] toolchains = TestEnvironment.CommandLine("toolchains").Output.Split('\n');
        int start = Array.IndexOf(toolchains,
            "Compilers by version (a version behind the name names one: --compiler gcc-14, clang-20.1, msvc-14 or msvc-14.44; by as many numbers as are given, the newest that builds for the platform, and no other):");
        string[] toolsets = CToolchainLocator.MsvcSetups.Select(setup => setup.ToolsVersion.ToString()).Distinct().ToArray();

        // A Visual C++ that CS2X_VCVARS names is the only one, and is listed as that.
        if (toolsets.Length == 0 && CToolchainLocator.Find("msvc") is { ToolVersion.Count: > 0 } pinned) toolsets = new[] { CompilerVersion.TextOf(pinned.ToolVersion) };
        if (toolsets.Length + CToolchainLocator.FindEvery("gcc").Count + CToolchainLocator.FindEvery("clang").Count == 0)
        {
            // A machine without a C compiler has no such list.
            Assert.True(start < 0, "cs2x toolchains lists compilers by version on a machine that has none.");
            return;
        }
        Assert.True(start >= 0, "cs2x toolchains has no list of the compilers by version.");
        string[] listed = toolchains.Skip(start + 1).TakeWhile(line => line.StartsWith("  ", StringComparison.Ordinal)).ToArray();
        foreach (string name in new[] { "gcc", "clang" })
        {
            IReadOnlyList<CToolchain> every = CToolchainLocator.FindEvery(name);
            Assert.Equal(every.Count, listed.Count(line => line.StartsWith($"  {name} ", StringComparison.Ordinal)));
            Assert.All(every.Where(each => each.ToolVersion.Count > 0), each => Assert.Contains(listed, line => line.StartsWith($"  {name} {CompilerVersion.TextOf(each.ToolVersion)}: {each.CompilerPath}; builds for ", StringComparison.Ordinal)));
        }
        Assert.Equal(toolsets, listed.Where(line => line.StartsWith("  msvc ", StringComparison.Ordinal)).Select(line => line.Substring(7, line.IndexOf(':') - 7)));
        Assert.Equal(listed.Length, toolsets.Length + CToolchainLocator.FindEvery("gcc").Count + CToolchainLocator.FindEvery("clang").Count);
    }

    [Theory]
    [InlineData("gcc-14", "win-11 x64", CToolchainLocator.GccNotForWindows)]
    [InlineData("GCC-14.2.0", "win-7 x86", CToolchainLocator.GccNotForWindows)]
    [InlineData("gcc-14", "macos-15 arm64", CToolchainLocator.GccNotForMacOS)]
    public void A_GCC_with_a_version_is_refused_where_GCC_is_before_anything_is_looked_up(string word, string platform, string reason)
    {
        // By its name, as "gcc" is: the answer is the same on a machine with such a GCC and on one without.
        string directory = FreshDirectory("refused-" + word + "-" + platform);
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Project, "-o", directory, "--platform", platform, "--compiler", word, "--quiet");
        Assert.Equal(3, refused.ExitCode);
        Assert.Equal($"cs2x: gcc cannot build for platform '{platform}': {reason}\n", refused.Error);
        Assert.Equal("", refused.Output);
        Assert.Equal(TestEnvironment.CommandLine(Project, "-o", directory, "--platform", platform, "--compiler", "gcc", "--quiet").Error, refused.Error);
    }

    [Fact]
    public void A_version_no_Visual_C_plus_plus_of_this_machine_has_ends_the_build_with_the_versions_it_has()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Needs Windows.");
        Assert.SkipWhen(CToolchainLocator.MsvcSetups.Count == 0, "No Visual C++ was found on this machine, or CS2X_VCVARS pins one.");
        string versions = MsvcSetup.VersionsOf(CToolchainLocator.MsvcSetups);

        // A toolset no machine has, the year of a Visual Studio, and the version of a cl: each is a word, and none is a Visual C++.
        foreach (string word in new[] { "msvc-14.99", "msvc-2022", "MSVC-19.44", "msvc-14.0.1" })
        {
            string directory = FreshDirectory("not-found-" + word);
            TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Project, "-o", directory, "--platform", "win-11 x64", "--compiler", word, "--quiet", "--run");
            Assert.Equal(3, refused.ExitCode);
            Assert.StartsWith(
                $"cs2x: C compiler '{word.ToLowerInvariant()}' was not found. The versions of Visual C++ on this machine are: {versions}. " +
                "The number is the version of the compiler toolset (14.44), not the one of Visual Studio (2022, 17) or of cl (19.44).\n",
                refused.Error);
            Assert.Equal("", refused.Output);

            // No other compiler stood in for it: nothing was built.
            Assert.Empty(Directory.GetFiles(directory, "*.exe"));
            Assert.Null(CToolchainLocator.Find("msvc", Version(word.Substring(5)), Platform("win-11 x64"), out string? notFound));
            Assert.Contains(versions, notFound);
        }
    }

    [Theory]
    [InlineData("clang")]
    [GccData]
    public void A_GCC_or_Clang_named_with_the_version_it_has_builds_and_one_with_another_version_does_not(string name)
    {
        CToolchain? found = CToolchainLocator.Find(name);
        Assert.SkipWhen(found == null, $"C compiler '{name}' was not found on this machine.");
        Assert.SkipWhen(found!.ToolVersion.Count < 2, $"'{found.Version}' does not say the version of the compiler.");
        NativePlatform machine = PlatformCatalog.Host();
        Assert.SkipWhen(found.CannotBuildFor(machine) != null, found.CannotBuildFor(machine) ?? "");
        Assert.SkipUnless(PlatformCatalog.All.Contains(machine), "This machine is none of the platforms.");
        string full = CompilerVersion.TextOf(found.ToolVersion);

        // Every compiler of the name that a version can name says its version, and the one of the name alone is among them.
        IReadOnlyList<CToolchain> every = CToolchainLocator.FindEvery(name);
        Assert.Contains(found, every);
        Assert.Equal(every.Count, every.Select(each => each.CompilerPath).Distinct().Count());

        // By one number, by two, and by all: the newest compiler of the machine that has them.
        foreach (int numbers in new[] { 1, 2, found.ToolVersion.Count })
        {
            string version = CompilerVersion.TextOf(found.ToolVersion.Take(numbers).ToArray());
            CToolchain? named = CToolchainLocator.Find(name, Version(version), machine, out string? notFound);
            Assert.NotNull(named);
            Assert.Null(notFound);
            Assert.StartsWith(version + ".", CompilerVersion.TextOf(named.ToolVersion) + ".");
            Assert.Null(named.CannotBuildFor(machine));
            Assert.DoesNotContain(every, each => Version(version).Matches(each.ToolVersion) && each.CannotBuildFor(machine) == null && CompilerVersion.Compare(each.ToolVersion, named.ToolVersion) > 0);

            string directory = FreshDirectory(name + "-" + version);
            TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(Project, "-o", directory, "--compiler", name.ToUpperInvariant() + "-" + version, "--run");
            Assert.True(built.ExitCode == 0, built.Error);

            // The executable keeps the name of the compiler without the version, and the line says the whole version that built.
            string executable = Path.Combine(directory, "HelloWorld-" + name + (OperatingSystem.IsWindows() ? ".exe" : ""));
            Assert.True(File.Exists(executable), executable);
            Assert.Contains($"cs2x: built {executable} with {name} {CompilerVersion.TextOf(named.ToolVersion)}\n", built.Output);
            Assert.EndsWith("Hello, World!\nCS2X says 42\n", built.Output);
        }

        // A version the machine does not have: no compiler, the versions there are, and nothing built.
        string other = (found.ToolVersion[0] + 70).ToString(System.Globalization.CultureInfo.InvariantCulture);
        string empty = FreshDirectory(name + "-" + other);
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Project, "-o", empty, "--compiler", name + "-" + other, "--quiet", "--run");
        Assert.Equal(3, refused.ExitCode);
        Assert.StartsWith($"cs2x: C compiler '{name}-{other}' was not found. ", refused.Error);
        Assert.Contains($"{full} ({found.CompilerPath})", refused.Error.Split('\n')[0]);
        Assert.Equal("", refused.Output);
        Assert.DoesNotContain(Directory.GetFiles(empty), file => Path.GetFileNameWithoutExtension(file) == "HelloWorld-" + name);
        Assert.Null(CToolchainLocator.Find(name, Version(other), machine, out string? said));
        Assert.Equal(CToolchainLocator.VersionsFound(name, every, pinned: !string.IsNullOrEmpty(Environment.GetEnvironmentVariable(name == "gcc" ? "CS2X_GCC" : "CS2X_CLANG")) && every.Count == 1 && !OperatingSystem.IsMacOS()), said);

        // The name alone is what it was: the same compiler as before, and a line without a version.
        string plain = FreshDirectory(name + "-alone");
        TestEnvironment.CommandLineResult alone = TestEnvironment.CommandLine(Project, "-o", plain, "--compiler", name);
        Assert.True(alone.ExitCode == 0, alone.Error);
        Assert.EndsWith($" with {name}\n", alone.Output);
        Assert.Same(found, CToolchainLocator.Find(name, machine));
    }

    /// <summary>The version of the linker in the header of a Windows executable, which is the one of the Visual C++ toolset that linked it: 14.29.</summary>
    private static Version LinkerOf(string executable)
    {
        byte[] data = File.ReadAllBytes(executable);
        int optional = BitConverter.ToInt32(data, 0x3C) + 24;
        return new Version(data[optional + 2], data[optional + 3]);
    }

    [Fact]
    public void Every_Visual_C_plus_plus_of_this_machine_builds_when_its_version_is_named()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows() && RuntimeInformation.OSArchitecture == Architecture.X64, "Needs Windows on x64.");
        TestEnvironment.SkipOlderMsvc("this test builds with every Visual C++ of the machine");
        Assert.SkipWhen(CToolchainLocator.MsvcSetups.Count == 0, "No Visual C++ was found on this machine, or CS2X_VCVARS pins one.");
        NativePlatform platform = Platform("win-11 x64");
        MsvcSetup[] ordinary = CToolchainLocator.MsvcSetups.Where(setup => setup.Architecture == CpuArchitecture.X64 && !setup.WindowsXP).ToArray();
        Assert.SkipWhen(ordinary.Length == 0, "No Visual C++ of this machine builds for x64.");

        foreach (IGrouping<string, MsvcSetup> toolsets in ordinary.GroupBy(setup => setup.ToolsVersion.ToString(2)))
        {
            // The newest toolset of that minor version is the one that builds.
            MsvcSetup newest = toolsets.First();
            Assert.Equal(toolsets.Max(setup => setup.ToolsVersion), newest.ToolsVersion);
            CToolchain? toolchain = CToolchainLocator.Find("msvc", Version(toolsets.Key), platform, out string? notFound);
            Assert.NotNull(toolchain);
            Assert.Null(notFound);
            Assert.Equal(newest.Name, toolchain.Setup);
            Assert.Contains($@"\MSVC\{newest.ToolsVersion}\", toolchain.CompilerPath);
            Assert.Equal(newest.ToolsVersionNumbers, toolchain.ToolVersion);
            Assert.Null(toolchain.ChoiceNote);

            // The cl that runs says the version of that toolset, with 19 for its 14.
            Assert.Contains($" 19.{newest.ToolsVersion.Minor}.", toolchain.Version);
            Assert.Equal(1900 + newest.ToolsVersion.Minor, toolchain.MsvcVersion);

            string directory = FreshDirectory("msvc-" + toolsets.Key);
            TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(Project, "-o", directory, "--platform", "win-11 x64", "--compiler", "msvc-" + toolsets.Key, "--run");
            Assert.True(built.ExitCode == 0, built.Error);
            string executable = Path.Combine(directory, "HelloWorld-msvc.exe");
            Assert.Contains($"cs2x: built {executable} with msvc {newest.ToolsVersion}\n", built.Output);
            Assert.EndsWith("Hello, World!\nCS2X says 42\n", built.Output);

            // What linked the program is that toolset, and no other one of the machine.
            Assert.Equal(new Version(14, newest.ToolsVersion.Minor), LinkerOf(executable));

            // All its numbers name the same one.
            Assert.Same(toolchain, CToolchainLocator.Find("msvc", Version(newest.ToolsVersion.ToString()), platform, out _));
        }

        // The major number alone is the newest of them all, which is also what the name alone is for this platform.
        string major = FreshDirectory("msvc-14");
        TestEnvironment.CommandLineResult latest = TestEnvironment.CommandLine(Project, "-o", major, "--platform", "win-11 x64", "--compiler", "msvc-" + ordinary[0].ToolsVersion.Major, "--run");
        Assert.True(latest.ExitCode == 0, latest.Error);
        Assert.Contains($" with msvc {ordinary[0].ToolsVersion}\n", latest.Output);
        Assert.Equal(new Version(14, ordinary[0].ToolsVersion.Minor), LinkerOf(Path.Combine(major, "HelloWorld-msvc.exe")));
        Assert.Same(CToolchainLocator.Find("msvc", platform), CToolchainLocator.Find("msvc", Version(ordinary[0].ToolsVersion.Major.ToString()), platform, out _));
    }

    [Fact]
    public void A_Visual_C_plus_plus_named_with_its_version_is_set_up_for_the_platform_among_its_own_setups()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Needs Windows.");
        TestEnvironment.SkipOlderMsvc("this test sets up every Visual C++ of the machine");
        IReadOnlyList<MsvcSetup> setups = CToolchainLocator.MsvcSetups;
        Assert.SkipWhen(setups.Count == 0, "No Visual C++ was found on this machine, or CS2X_VCVARS pins one.");

        foreach (NativePlatform platform in PlatformCatalog.All.OfType<NativePlatform>().Where(platform => platform.OperatingSystem == OperatingSystemFamily.Windows))
        {
            foreach (string version in setups.Select(setup => setup.ToolsVersion.ToString(2)).Distinct())
            {
                IReadOnlyList<MsvcSetup> named = MsvcSetup.Named(setups, Version(version));
                MsvcSetup? first = MsvcSetup.InOrderFor(named, platform).FirstOrDefault();
                CToolchain? toolchain = CToolchainLocator.Find("msvc", Version(version), platform, out string? notFound);
                Assert.NotNull(toolchain);
                Assert.Null(notFound);
                Assert.Null(toolchain.ChoiceNote);
                Assert.Equal(1900 + System.Version.Parse(version).Minor, toolchain.MsvcVersion);
                if (first == null)
                {
                    // The version has no compiler for the processor: the refusal every compiler for another processor gets, with what the version has.
                    Assert.Equal(
                        $"msvc cannot build for platform '{platform.FullName}': this compiler is set up for {PlatformCatalog.ArchitectureName(toolchain.Architecture)}, the platform is {PlatformCatalog.ArchitectureName(platform.Architecture)}. " +
                        $"No Visual C++ that msvc-{version} names on this machine has the compiler and the C library for {PlatformCatalog.ArchitectureName(platform.Architecture)} (found: {MsvcSetup.ProcessorsOf(named)}). They are installed with the Visual Studio Installer.",
                        toolchain.CannotBuildFor(platform));
                    continue;
                }

                // The setup of that version for the platform: the Windows XP one for Windows XP, the ordinary one elsewhere.
                Assert.Equal(first.Name, toolchain.Setup);
                Assert.Equal(platform.Architecture, toolchain.Architecture);
                Assert.Null(toolchain.CannotBuildFor(platform));
                Assert.Equal(first.WindowsXP, toolchain.Defines.Contains("_USING_V110_SDK71_"));
                if (first.WindowsXP) Assert.True(platform.OperatingSystemVersion < new Version(6, 0));

                // Libraries for a newer Windows are a note and no refusal: the version was named.
                Assert.Equal(first.MinimumWindows > platform.OperatingSystemVersion, toolchain.OlderPlatformNote(platform) != null);
            }
        }
    }
}

using CS2X.Core.Platforms;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of platforms (AGENTS.md, "Targets and Platforms") that need no C compiler: the platform
/// model and catalog of CS2X.Core, what the C target decides for a platform (CPlatformSettings), the
/// compiler options CBuilder derives from that, and the generated C. PlatformBuildTests builds and
/// runs programs for the platforms. TargetTests has the tests of the target, the output.
///
/// The profile tests state each fact of the catalog a second time on purpose: a profile is a
/// claim about what a platform guarantees, taken from its documentation, and a change to one
/// should have to be made twice.
/// </summary>
public sealed class PlatformTests
{
    private static readonly string[] Windows10X64 = { "sse2", "cmpxchg16b", "lahf-sahf", "prefetchw" };
    private static readonly string[] Windows11X64 = { "sse2", "sse4.1", "cmpxchg16b", "lahf-sahf", "prefetchw" };

    /// <summary>
    /// A platform of another kind than a native one, which no target supports. CS2X has no such
    /// kind; this one is made up for the tests, to show what a target does with a platform that is
    /// not its own. It is not in the catalog.
    /// </summary>
    internal sealed class VirtualMachine : Platform
    {
        public VirtualMachine(string family, string version, string description) : base(family, version, description) { }

        public override string KindName => "virtual machine";
    }

    internal static Platform OtherKind() => new VirtualMachine("vm", "1.0", "a virtual machine, for the tests");

    /// <summary>A legacy platform as a later profile would describe it: the other future example of AGENTS.md.</summary>
    internal static NativePlatform ClassicMacOS9() => new(
        "classic_mac", "os9", null, "Mac OS 9, PowerPC",
        OperatingSystemFamily.ClassicMacOS, new Version(9, 0), CpuArchitecture.PowerPC, 32, Endianness.Big,
        Array.Empty<string>(), ExecutableFormat.Pef);

    private static NativePlatform Platform(string name)
    {
        return Assert.IsType<NativePlatform>(TestEnvironment.FindPlatform(name));
    }

    private static CToolchain Toolchain(CCompilerKind kind, string triple, Version? minimum = null)
    {
        return new CToolchain(kind, kind.ToString().ToLowerInvariant(), "test", null)
        {
            Triple = triple,
            OperatingSystem = OperatingSystemFamily.Windows,
            Architecture = CpuArchitecture.X64,
            MinimumOperatingSystemVersion = minimum,
            MinimumOperatingSystemReason = "it is too new."
        };
    }

    private static CToolchain LinuxGcc => new(CCompilerKind.Gcc, "gcc", "test", null)
    {
        Triple = "x86_64-linux-gnu",
        OperatingSystem = OperatingSystemFamily.Linux,
        Architecture = CpuArchitecture.X64
    };

    private static CToolchain LinuxClang => new(CCompilerKind.Clang, "clang", "test", null)
    {
        Triple = "x86_64-pc-linux-gnu",
        OperatingSystem = OperatingSystemFamily.Linux,
        Architecture = CpuArchitecture.X64
    };

    private static CToolchain ClangForMsvc => Toolchain(CCompilerKind.Clang, "x86_64-pc-windows-msvc");
    private static CToolchain Clang(string banner) => new(CCompilerKind.Clang, "clang", banner, null) { OperatingSystem = OperatingSystemFamily.Linux };
    private static CToolchain Msvc => Toolchain(CCompilerKind.Msvc, "");

    // ---- The model and the catalog (CS2X.Core) ---------------------------------------------------

    [Fact]
    public void The_catalog_has_the_Windows_profiles_the_hosted_platforms_the_platform_for_any_system_and_the_JavaScript_platforms_and_nothing_else()
    {
        Assert.Equal(
            new[] { "win-xp", "win-vista", "win-7", "win-8", "win-10", "win-11", "linux-standard-6", "linux-standard-7", "linux-embedded-6", "linux-embedded-7", "macos-11", "macos-12", "macos-13", "macos-14", "macos-15", "macos-26", "macos-27", "wasm-2.0", "asmjs", "nacl-37", "pnacl-37", "es6", "roku-11.5", "roku-9.4", "roku-7.1" },
            PlatformCatalog.Names);

        // A name is a system, and has a profile for each processor it is for. The two together are the full name of a profile.
        Assert.Equal(
            new[]
            {
                "win-xp x86", "win-xp x64", "win-vista x64", "win-vista x86", "win-7 x64", "win-7 x86", "win-8 x64", "win-8 x86", "win-10 x64", "win-10 x86", "win-10 arm64", "win-11 x64", "win-11 arm64",
                "linux-standard-6 x64", "linux-standard-6 arm64", "linux-standard-6 riscv64", "linux-standard-7 x64", "linux-standard-7 arm64", "linux-standard-7 riscv64",
                "linux-embedded-6 x64", "linux-embedded-6 arm64", "linux-embedded-6 riscv64", "linux-embedded-7 x64", "linux-embedded-7 arm64", "linux-embedded-7 riscv64",
                "macos-11 x64", "macos-11 arm64", "macos-12 x64", "macos-12 arm64", "macos-13 x64", "macos-13 arm64", "macos-14 x64", "macos-14 arm64", "macos-15 x64", "macos-15 arm64", "macos-26 x64", "macos-26 arm64", "macos-27 arm64",
                "wasm-2.0", "asmjs", "nacl-37 x64", "nacl-37 x86", "pnacl-37"
            },
            PlatformCatalog.All.Where(platform => platform is NativePlatform or HostedPlatform).Select(platform => platform.FullName));

        // A hosted platform runs inside a host: it has no operating system and no executable format of its own, and pointers of 32 bits.
        foreach (HostedPlatform hosted in PlatformCatalog.All.OfType<HostedPlatform>())
        {
            Assert.Equal("hosted platform", hosted.KindName);
            Assert.Equal(32, hosted.PointerBits);
            Assert.NotEmpty(hosted.Sources);
            Assert.Same(hosted, TestEnvironment.FindPlatform(hosted.FullName));
            Assert.Equal(hosted.FullName != "asmjs", hosted.Threads == ThreadSupport.Preemptive);
        }
        Assert.Equal(5, PlatformCatalog.All.OfType<HostedPlatform>().Count());
        // One that is machine code has a profile for each of its processors, as a native platform has; the others are for no processor.
        foreach (HostedPlatform hosted in PlatformCatalog.All.OfType<HostedPlatform>())
        {
            Assert.Equal(hosted.Architecture is CpuArchitecture architecture ? PlatformCatalog.ArchitectureName(architecture) : null, hosted.Variant);
        }
        Assert.Equal(new[] { "nacl-37 x64", "nacl-37 x86" }, PlatformCatalog.All.OfType<HostedPlatform>().Where(hosted => hosted.Architecture != null).Select(hosted => hosted.FullName));

        // The platform of the JavaScript target is a kind of its own: the level of the language (JSTargetTests).
        Assert.Single(PlatformCatalog.All.OfType<JavaScriptPlatform>());

        // No version of a language is a platform but that one: a release of Java, a version of Python or of HLSL
        // is part of the name of a compiler or of an architecture.
        Assert.DoesNotContain(PlatformCatalog.All, platform => platform.Family is "java" or "python" or "hlsl" or "chrome" or "firefox" or "safari" or "node");

        // No platform is for any system: "hosted" is no name of one (JavaTargetTests).
        Assert.False(PlatformCatalog.IsName("hosted"));

        foreach (Platform each in PlatformCatalog.All.Where(platform => platform is not HostedPlatform and not JavaScriptPlatform and not RokuPlatform))
        {
            NativePlatform platform = Assert.IsType<NativePlatform>(each);
            Assert.Equal("native platform", platform.KindName);
            bool linux = platform.Family == "linux";
            bool mac = platform.Family == "macos";
            Assert.Equal(linux ? "linux" : mac ? "macos" : "win", platform.Family);
            Assert.Equal(linux ? OperatingSystemFamily.Linux : mac ? OperatingSystemFamily.MacOS : OperatingSystemFamily.Windows, platform.OperatingSystem);
            Assert.Equal(Endianness.Little, platform.Endianness);
            Assert.Equal(linux ? ExecutableFormat.Elf : mac ? ExecutableFormat.MachO : ExecutableFormat.PE, platform.ExecutableFormat);
            Assert.Equal(ThreadSupport.Preemptive, platform.Threads);

            // Only Linux comes in kinds. The kind stands between the family and the version in the name, and the version is the major version of the kernel.
            Assert.Equal(platform.Name.StartsWith("linux-embedded-", StringComparison.Ordinal) ? SystemKind.Embedded : SystemKind.Standard, platform.SystemKind);
            Assert.Equal(linux ? (platform.SystemKind == SystemKind.Embedded ? "embedded" : "standard") : null, platform.Edition);
            if (linux)
            {
                Assert.Contains(platform.Version, new[] { "6", "7" });
                Assert.Equal(new Version(int.Parse(platform.Version), 0, 0), platform.OperatingSystemVersion);
                string kernel = ", kernel " + platform.Version + " and later, ";
                // A kind says nothing of the processor: each kind is a profile for every processor a Linux program is built for.
                Assert.Contains(platform.Architecture, new[] { CpuArchitecture.X64, CpuArchitecture.Arm64, CpuArchitecture.RiscV64 });
                Assert.Equal((platform.SystemKind == SystemKind.Embedded ? "Linux on an embedded device" : "Linux with a standard kernel and C library, as on a PC") + kernel + platform.Variant, platform.Description);
                Assert.Empty(platform.CpuFeatures);
            }

            // The name is the system and never has the processor, which is named beside it ("--arch").
            Assert.Equal(PlatformCatalog.ArchitectureName(platform.Architecture), platform.Variant);
            Assert.Equal(platform.Family + (platform.Edition == null ? "" : "-" + platform.Edition) + "-" + platform.Version, platform.Name);
            Assert.Equal(platform.Name + " " + PlatformCatalog.ArchitectureName(platform.Architecture), platform.FullName);
            Assert.Same(platform, PlatformCatalog.Find(platform.Name, platform.Architecture));
            Assert.Contains(platform.Architecture, PlatformCatalog.ArchitecturesOf(platform.Name));
            Assert.Equal(platform.Architecture == CpuArchitecture.X86 ? 32 : 64, platform.PointerBits);
            Assert.NotEmpty(platform.Sources);
            Assert.Same(platform, TestEnvironment.FindPlatform(platform.FullName));
        }
    }

    [Theory]
    [InlineData("win-11", "x64", "win-11 x64")]
    [InlineData("WIN-11", "X64", "win-11 x64")]
    [InlineData("win-11", "amd64", "win-11 x64")]
    [InlineData("win-11", "x86-64", "win-11 x64")]
    [InlineData("win-11", "x86_64", "win-11 x64")]
    [InlineData("win-11", "aarch64", "win-11 arm64")]
    [InlineData("win-10", "x64", "win-10 x64")]
    [InlineData("win-10", "x86", "win-10 x86")]
    [InlineData("win-10", "i386", "win-10 x86")]
    [InlineData("win-10", "i686", "win-10 x86")]
    [InlineData("win-10", "Win32", "win-10 x86")]
    [InlineData("win-7", "X86", "win-7 x86")]
    [InlineData("win-xp", "x86", "win-xp x86")]
    [InlineData("Win-XP", "x64", "win-xp x64")]
    [InlineData("linux-standard-6", "x64", "linux-standard-6 x64")]
    [InlineData("Linux-Standard-6", "ARM64", "linux-standard-6 arm64")]
    [InlineData("linux-standard-7", "x64", "linux-standard-7 x64")]
    [InlineData("LINUX-EMBEDDED-7", "aarch64", "linux-embedded-7 arm64")]
    [InlineData("linux-standard-6", "riscv64", "linux-standard-6 riscv64")]
    [InlineData("linux-standard-6", "rv64", "linux-standard-6 riscv64")]
    [InlineData("Linux-Embedded-6", "x64", "linux-embedded-6 x64")]
    [InlineData("linux-embedded-6", "arm64", "linux-embedded-6 arm64")]
    [InlineData("Linux-Embedded-6", "RISCV64", "linux-embedded-6 riscv64")]
    [InlineData("MacOS-11", "X64", "macos-11 x64")]
    [InlineData("macos-15", "arm64", "macos-15 arm64")]
    [InlineData("macos-26", "x64", "macos-26 x64")]
    [InlineData("macos-27", "arm64", "macos-27 arm64")]
    [InlineData("win-vista", "x86", "win-vista x86")]
    [InlineData("Win-8", "x64", "win-8 x64")]
    [InlineData("NaCl-37", "x64", "nacl-37 x64")]
    [InlineData("nacl-37", "x86", "nacl-37 x86")]
    public void A_platform_is_found_by_its_name_and_its_processor(string name, string processor, string profile)
    {
        CpuArchitecture architecture = Assert.IsType<CpuArchitecture>(PlatformCatalog.FindArchitecture(processor));
        Assert.Equal(profile, PlatformCatalog.Find(name, architecture)?.FullName);
        Assert.True(PlatformCatalog.IsName(name));
        Assert.Contains(architecture, PlatformCatalog.ArchitecturesOf(name));
    }

    // The processors "--arch" names are those IL2X names, with its other spellings. IL2X also has
    // "arm" for 32-bit ARM, which no platform of CS2X has: it is no processor here.
    [Fact]
    public void The_processors_are_x64_x86_arm64_and_riscv64()
    {
        Assert.Equal(new[] { CpuArchitecture.X64, CpuArchitecture.X86, CpuArchitecture.Arm64, CpuArchitecture.RiscV64 }, PlatformCatalog.Architectures);
        Assert.Equal(new[] { "x64", "x86", "arm64", "riscv64" }, PlatformCatalog.Architectures.Select(PlatformCatalog.ArchitectureName));
        foreach (CpuArchitecture architecture in PlatformCatalog.Architectures) Assert.Equal(architecture, PlatformCatalog.FindArchitecture(PlatformCatalog.ArchitectureName(architecture)));
        foreach (string none in new[] { "arm", "arm32", "x32", "ia64", "riscv", "riscv32", "wasm", "", "64" }) Assert.Null(PlatformCatalog.FindArchitecture(none));
    }

    // A name without a processor is the profile for the processor of this machine, as a command
    // line without "--arch" is, and no profile where the name has none for it.
    [Theory]
    [InlineData("win-xp", "x86, x64")]
    [InlineData("win-7", "x64, x86")]
    [InlineData("win-10", "x64, x86, arm64")]
    [InlineData("win-11", "x64, arm64")]
    [InlineData("WIN-11", "x64, arm64")]
    [InlineData("linux-standard-6", "x64, arm64, riscv64")]
    [InlineData("linux-embedded-6", "x64, arm64, riscv64")]
    [InlineData("macos-11", "x64, arm64")]
    [InlineData("nacl-37", "x64, x86")]
    public void A_name_is_for_the_processors_its_system_has_and_without_one_for_the_processor_of_this_machine(string name, string processors)
    {
        Assert.Contains(name.ToLowerInvariant(), PlatformCatalog.Names);
        Assert.Equal(processors, string.Join(", ", PlatformCatalog.ArchitecturesOf(name).Select(PlatformCatalog.ArchitectureName)));
        Assert.Equal(processors.Split(", ").Length, PlatformCatalog.Profiles(name).Count);

        CpuArchitecture machine = PlatformCatalog.HostArchitecture;
        Platform? found = PlatformCatalog.Find(name);
        if (PlatformCatalog.ArchitecturesOf(name).Contains(machine)) Assert.Same(PlatformCatalog.Find(name, machine), found);
        else Assert.Null(found);

        // The command line: the name alone is this machine's processor, and each processor is named with --arch.
        foreach (CpuArchitecture architecture in PlatformCatalog.Architectures)
        {
            string processor = PlatformCatalog.ArchitectureName(architecture);
            string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "platforms", "arch-" + name.ToLowerInvariant() + "-" + processor);
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
            TestEnvironment.CommandLineResult result = TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory("Apps/HelloWorld"), "-o", directory, "--output-type", "exe-source", "--quiet", "--platform", name, "--arch", processor);
            if (PlatformCatalog.ArchitecturesOf(name).Contains(architecture))
            {
                Assert.Equal(0, result.ExitCode);
                Assert.Contains($" * Platform: {name.ToLowerInvariant()} {processor} (", File.ReadAllText(Path.Combine(directory, "HelloWorld.c")));
            }
            else
            {
                Assert.Equal(2, result.ExitCode);
                Assert.Equal("", result.Output);
                Assert.Equal($"cs2x: platform '{name}' is not for {processor} (--arch). It is for {processors}.\n", result.Error.Replace("\r\n", "\n"));
                Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
            }
        }
    }

    // The names platforms had while every name ended with its processor. A name that is renamed
    // is gone: each is an unknown name like any other, with nothing that points to the new form.
    [Theory]
    [InlineData("win-xp-x86")]
    [InlineData("win-7-x64")]
    [InlineData("win-10-arm64")]
    [InlineData("win-11-x64")]
    [InlineData("linux-standard-6-riscv64")]
    [InlineData("linux-embedded-6-x64")]
    [InlineData("macos-11-arm64")]
    [InlineData("nacl-37-x86")]
    public void A_name_with_a_processor_in_it_is_no_platform(string name)
    {
        Assert.Null(PlatformCatalog.Find(name));
        Assert.False(PlatformCatalog.IsName(name));
        Assert.Empty(PlatformCatalog.Profiles(name));

        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "platforms", "no-processor-" + name.ToLowerInvariant());
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory("Apps/HelloWorld"), "-o", directory, "--platform", name);
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal("", refused.Output);
        Assert.Equal(
            $"cs2x: unknown platform '{name}'. The platforms are: {string.Join(", ", PlatformCatalog.Names)}. Run 'cs2x platforms' for what each one is.\n",
            refused.Error.Replace("\r\n", "\n"));
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    // "--arch" is the processor of a platform whose programs are machine code, and of every system for the target
    // java, as for c. Any other platform, and the target python, has "none", which is also what it has without the option.
    [Theory]
    [InlineData(new[] { "--arch", "arm" }, "cs2x: unknown processor 'arm' (--arch). " + TestEnvironment.ArchitectureWords)]
    [InlineData(new[] { "--arch", "x64-v3" }, "cs2x: unknown processor 'x64-v3' (--arch). " + TestEnvironment.ArchitectureWords)]
    [InlineData(new[] { "--platform", "wasm-2.0", "--arch", "x64" }, "cs2x: option '--arch x64' is not for platform 'wasm-2.0': its programs are for no processor, and are the same on every machine. Leave the option out, or give --arch none.")]
    [InlineData(new[] { "--arch", "x86", "--platform", "asmjs" }, "cs2x: option '--arch x86' is not for platform 'asmjs': its programs are for no processor, and are the same on every machine. Leave the option out, or give --arch none.")]
    [InlineData(new[] { "--platform", "pnacl-37", "--arch", "x64" }, "cs2x: option '--arch x64' is not for platform 'pnacl-37': its programs are for no processor, and are the same on every machine. Leave the option out, or give --arch none.")]
    [InlineData(new[] { "--compiler", "js", "--platform", "es6", "--arch", "x64" }, "cs2x: option '--arch x64' is not for platform 'es6': its programs are for no processor, and are the same on every machine. Leave the option out, or give --arch none.")]
    [InlineData(new[] { "--compiler", "js", "--arch", "x64" }, "cs2x: option '--arch x64' is not for platform 'es6', which a program of the target js is for without --platform: its programs are for no processor, and are the same on every machine. Leave the option out, or give --arch none.")]
    [InlineData(new[] { "--compiler", "brightscript", "--arch", "arm64" }, "cs2x: option '--arch arm64' is not for platform 'roku-11.5', which a program of the target brightscript is for without --platform: its programs are for no processor, and are the same on every machine. Leave the option out, or give --arch none.")]
    [InlineData(new[] { "--compiler", "brightscript", "--platform", "roku-7.1", "--arch", "arm64" }, "cs2x: option '--arch arm64' is not for platform 'roku-7.1': its programs are for no processor, and are the same on every machine. Leave the option out, or give --arch none.")]
    [InlineData(new[] { "--compiler", "javac", "--platform", "win-11", "--arch", "none" }, "cs2x: option '--arch none' is not for platform 'win-11': its programs are for a processor. It is for x64, arm64; without the option it is the processor of this machine.")]
    [InlineData(new[] { "--compiler", "javac", "--arch", "x86", "--platform", "win-11" }, "cs2x: platform 'win-11' is not for x86 (--arch). It is for x64, arm64.")]
    [InlineData(new[] { "--compiler", "javac", "--arch", "none" }, "cs2x: option '--arch none' is not for the platform of this machine (--platform auto), whose programs are for a processor. Leave the option out.")]
    [InlineData(new[] { "--compiler", "cpython", "--arch", "arm64", "--platform", "win-11" }, "cs2x: option '--arch arm64' is not for the target 'python': a Python program is not made for a processor: Python runs the source, on any. Its architecture is --arch none, which is also what it has without the option.")]
    [InlineData(new[] { "--compiler", "javac", "--arch", "arm" }, "cs2x: unknown processor 'arm' (--arch). " + TestEnvironment.ArchitectureWords)]
    [InlineData(new[] { "--platform", "win-11", "--arch", "x86" }, "cs2x: platform 'win-11' is not for x86 (--arch). It is for x64, arm64.")]
    [InlineData(new[] { "--arch", "riscv64", "--platform", "macos-11" }, "cs2x: platform 'macos-11' is not for riscv64 (--arch). It is for x64, arm64.")]
    [InlineData(new[] { "--platform", "win-11", "--arch", "none" }, "cs2x: option '--arch none' is not for platform 'win-11': its programs are for a processor. It is for x64, arm64; without the option it is the processor of this machine.")]
    [InlineData(new[] { "--arch", "NONE", "--platform", "nacl-37" }, "cs2x: option '--arch none' is not for platform 'nacl-37': its programs are for a processor. It is for x64, x86; without the option it is the processor of this machine.")]
    [InlineData(new[] { "--arch", "none" }, "cs2x: option '--arch none' is not for the platform of this machine (--platform auto), whose programs are for a processor. Name a platform without one with --platform, or leave the option out.")]
    [InlineData(new[] { "--arch", "hlsl" }, "cs2x: option '--arch hlsl' is for the target hlsl (--compiler fxc or dxc), not for the target 'c'. " + TestEnvironment.ArchitectureWords)]
    [InlineData(new[] { "--arch" }, "cs2x: option '--arch' needs a value.")]
    public void A_processor_that_does_not_fit_is_refused(string[] arguments, string message)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "platforms", "arch-refused-" + string.Join("-", arguments).Replace("--", ""));
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(new[] { TestEnvironment.ProgramDirectory("Apps/HelloWorld"), "-o", directory }.Concat(arguments).ToArray());
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal("", refused.Output);
        Assert.Equal(message + "\n", refused.Error.Replace("\r\n", "\n"));
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    [Theory]
    [InlineData("wasm-2.0", null)]
    [InlineData("asmjs", null)]
    [InlineData("pnacl-37", null)]
    [InlineData("es6", "js")]
    [InlineData("roku-11.5", "brightscript")]
    [InlineData("roku-9.4", "brightscript")]
    [InlineData("roku-7.1", "brightscript")]
    [InlineData("win-11", "cpython")]
    [InlineData("linux-standard-6", "cpython-2.7")]
    [InlineData("macos-27", "cpython-3.4")]
    public void A_platform_without_a_processor_takes_none_and_writes_what_it_writes_without_the_option(string platform, string? compiler)
    {
        // "--arch none" is the architecture of a platform no processor runs the programs of, for every target: the hosts of
        // C that are not machine code, the level of JavaScript, a Roku OS, and every platform of python.
        string[] Files(string name, params string[] architecture)
        {
            string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "platforms", "none-" + platform + "-" + (compiler ?? "c") + "-" + name);
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
            var arguments = new List<string> { TestEnvironment.ProgramDirectory("Apps/HelloWorld"), "-o", directory, "--quiet", "--output-type", "exe-source", "--platform", platform };
            if (compiler != null) arguments.AddRange(new[] { "--compiler", compiler });
            arguments.AddRange(architecture);
            TestEnvironment.CommandLineResult result = TestEnvironment.CommandLine(arguments.ToArray());
            Assert.True(result.ExitCode == 0, result.Error);
            Assert.Equal("", result.Error);
            return Directory.GetFiles(directory, "*", SearchOption.AllDirectories).OrderBy(file => file, StringComparer.Ordinal)
                .Select(file => Path.GetRelativePath(directory, file) + "\n" + File.ReadAllText(file)).ToArray();
        }

        string[] without = Files("without");
        Assert.NotEmpty(without);
        Assert.Equal(without, Files("none", "--arch", "none"));
        Assert.Equal(without, Files("upper", "--arch", "None"));
    }

    // "--platform auto" is the platform of the machine that builds, and what a command line
    // without "--platform" means: for the C target and the Java target the profile of this
    // machine, for a target with platforms of its own the one it has for a program that names none.
    [Fact]
    public void Auto_is_the_platform_of_this_machine_and_what_no_platform_means()
    {
        Assert.Equal("auto", PlatformCatalog.AutoName);
        Assert.DoesNotContain(PlatformCatalog.AutoName, PlatformCatalog.Names);
        Assert.False(PlatformCatalog.IsName(PlatformCatalog.AutoName));

        NativePlatform host = PlatformCatalog.Host();
        NativePlatform? auto = PlatformCatalog.Auto(null, out NativePlatform machine);
        Assert.Same(host, machine);
        if (PlatformCatalog.All.Contains(host)) Assert.Same(host, auto);
        else Assert.Null(auto);
        Assert.Equal(host.Architecture, PlatformCatalog.HostArchitecture);

        string Written(string name, params string[] arguments)
        {
            string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "platforms", "auto-" + name);
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
            TestEnvironment.CommandLineResult result = TestEnvironment.CommandLine(new[] { TestEnvironment.ProgramDirectory("Apps/HelloWorld"), "-o", directory, "--output-type", "exe-source", "--quiet" }.Concat(arguments).ToArray());
            Assert.True(result.ExitCode == 0, result.Error);
            return File.ReadAllLines(Path.Combine(directory, "HelloWorld.c")).First(line => line.StartsWith(" * Platform: ", StringComparison.Ordinal));
        }

        if (auto != null)
        {
            string none = Written("none");
            Assert.StartsWith($" * Platform: {auto.FullName} (", none);
            Assert.Equal(none, Written("named", "--platform", "auto"));
            Assert.Equal(none, Written("upper", "--platform", "AUTO"));
            Assert.Equal(none, Written("own-arch", "--platform", "auto", "--arch", PlatformCatalog.ArchitectureName(host.Architecture)));
            // The last "--platform" counts, as for every option that is given twice.
            Assert.Equal(none, Written("last", "--platform", "wasm-2.0", "--platform", "auto"));

            // With "--arch" it is the platform of this machine for that processor, where its system has one.
            foreach (CpuArchitecture architecture in PlatformCatalog.ArchitecturesOf(auto.Name))
            {
                string processor = PlatformCatalog.ArchitectureName(architecture);
                Assert.StartsWith($" * Platform: {auto.Name} {processor} (", Written("arch-" + processor, "--arch", processor));
            }
        }

        // A processor the system of this machine has no platform for: the platform cannot be told, and has to be named.
        CpuArchitecture other = PlatformCatalog.Architectures.First(architecture => PlatformCatalog.Auto(architecture, out _) == null);
        Assert.Null(PlatformCatalog.Auto(other, out NativePlatform described));
        Assert.Equal(other, described.Architecture);
        string refusedDirectory = Path.Combine(TestEnvironment.ArtifactsDirectory, "platforms", "auto-refused");
        if (Directory.Exists(refusedDirectory)) Directory.Delete(refusedDirectory, recursive: true);
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(
            TestEnvironment.ProgramDirectory("Apps/HelloWorld"), "-o", refusedDirectory, "--platform", "auto", "--arch", PlatformCatalog.ArchitectureName(other));
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal("", refused.Output);
        Assert.Equal(
            $"cs2x: the platform cannot be told from this machine (--platform auto): no platform is {PlatformCatalog.MachineWords(described)}. " +
            $"Name the platform with --platform. The platforms are: {string.Join(", ", PlatformCatalog.Names)}. Run 'cs2x platforms' for what each one is.\n",
            refused.Error.Replace("\r\n", "\n"));
        Assert.False(Directory.Exists(refusedDirectory), "A rejected command line must not write anything.");

        // The Java target has it the same way: "auto" is the system of this machine and its processor, and "--arch"
        // names another processor of the system, as for C (JavaTargetTests).
        string JavaWritten(string name, params string[] arguments)
        {
            string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "platforms", "auto-java-" + name);
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
            TestEnvironment.CommandLineResult result = TestEnvironment.CommandLine(new[] { TestEnvironment.ProgramDirectory("Apps/HelloWorld"), "-o", directory, "--quiet", "--output-type", "exe-source", "--compiler", "javac" }.Concat(arguments).ToArray());
            Assert.True(result.ExitCode == 0, result.Error);
            return File.ReadAllLines(Path.Combine(directory, "src", "cs2x", "Start.java")).First(line => line.StartsWith(" * Platform: ", StringComparison.Ordinal));
        }

        if (auto != null)
        {
            string none = JavaWritten("none");
            string processor = PlatformCatalog.ArchitectureName(host.Architecture);
            Assert.Equal($" * Platform: {auto.Name} {processor} ({auto.Description}).", none);
            // The C program of this machine is for the same system and processor: one platform, found one way.
            Assert.StartsWith($" * Platform: {auto.Name} {processor} ({auto.SystemDescription}, ", Written("c-again"));
            Assert.Equal(none, JavaWritten("named", "--platform", "auto"));
            Assert.Equal(none, JavaWritten("upper", "--platform", "AUTO"));
            Assert.Equal(none, JavaWritten("with-arch", "--platform", "auto", "--arch", processor));
            Assert.Equal(none, JavaWritten("last", "--platform", "win-xp", "--platform", "auto"));
        }
    }

    [Theory]
    [InlineData("win-11 x86")] // Windows 11 has no 32-bit edition
    [InlineData("win-11-x64")] // the processor is no part of a name
    [InlineData("auto")] // the platform of this machine on the command line, and no name of the catalog
    [InlineData("win-7 arm64")]
    [InlineData("win-xp arm64")]
    [InlineData("win-vista arm64")]
    [InlineData("win-8 arm64")]
    [InlineData("win-8.1")]
    [InlineData("win-2000")]
    [InlineData("linux-standard")] // a Linux platform names its kernel
    [InlineData("linux-embedded")]
    [InlineData("linux-standard-5")]
    [InlineData("linux-6")]
    [InlineData("macos-27 x64")] // macOS 26 is the last one for a Mac with an Intel processor
    [InlineData("macos-10")]
    [InlineData("macos-16")] // Apple went from 15 to 26
    [InlineData("macos")]
    [InlineData("win")]
    [InlineData("11")]
    [InlineData("")]
    [InlineData("classic_mac-os9")] // a future example, not a profile yet
    [InlineData("hlsl-7.0")] // a version HLSL does not have
    [InlineData("hlsl")] // the target and its architecture, not a platform
    [InlineData("hlsl-5.0")] // a version of a language is no platform: it is part of the architecture (--arch hlsl-5.0)
    [InlineData("java-25")] // or of the name of the compiler (--compiler javac-25)
    [InlineData("python-3.4")]
    [InlineData("es-2015")] // the level of JavaScript is es6
    [InlineData("chrome-41")] // an engine is a compiler (--compiler js-chrome-41)
    [InlineData("node")]
    [InlineData("none")] // no processor, on the command line (--arch none)
    public void A_name_that_is_not_a_profile_is_not_found(string name)
    {
        Assert.Null(TestEnvironment.FindPlatform(name));
    }

    [Theory]
    [InlineData("win-xp x86", "5.1.2600", CpuArchitecture.X86, new string[0])] // a Pentium at 233 MHz: not even SSE
    [InlineData("win-xp x64", "5.2.3790", CpuArchitecture.X64, new string[0])]
    [InlineData("win-vista x64", "6.0.0", CpuArchitecture.X64, new string[0])]
    [InlineData("win-vista x86", "6.0.0", CpuArchitecture.X86, new string[0])]
    [InlineData("win-7 x64", "6.1.0", CpuArchitecture.X64, new string[0])]
    [InlineData("win-7 x86", "6.1.0", CpuArchitecture.X86, new string[0])]
    [InlineData("win-8 x64", "6.2.0", CpuArchitecture.X64, new[] { "sse2" })] // Windows 8 needs PAE, NX and SSE2
    [InlineData("win-8 x86", "6.2.0", CpuArchitecture.X86, new[] { "sse2" })]
    [InlineData("win-10 x64", "10.0.10240", CpuArchitecture.X64, new[] { "sse2", "cmpxchg16b", "lahf-sahf", "prefetchw" })]
    [InlineData("win-10 x86", "10.0.10240", CpuArchitecture.X86, new[] { "sse2" })]
    [InlineData("win-10 arm64", "10.0.10240", CpuArchitecture.Arm64, new string[0])]
    [InlineData("win-11 x64", "10.0.22000", CpuArchitecture.X64, new[] { "sse2", "sse4.1", "cmpxchg16b", "lahf-sahf", "prefetchw" })]
    [InlineData("win-11 arm64", "10.0.22000", CpuArchitecture.Arm64, new[] { "armv8.1-atomics" })]
    public void A_profile_states_what_its_documentation_states(string name, string version, CpuArchitecture architecture, string[] cpuFeatures)
    {
        NativePlatform platform = Platform(name);
        Assert.Equal(Version.Parse(version), platform.OperatingSystemVersion);
        Assert.Equal(architecture, platform.Architecture);

        // Exactly these: a feature more would raise the baseline above what the platform guarantees.
        Assert.Equal(cpuFeatures, platform.CpuFeatures);
    }

    [Fact]
    public void Windows_10_and_Windows_11_differ_in_SSE4_1_the_build_number_and_the_architectures()
    {
        NativePlatform ten = Platform("win-10 x64");
        NativePlatform eleven = Platform("win-11 x64");

        Assert.Equal(new[] { "sse4.1" }, eleven.CpuFeatures.Except(ten.CpuFeatures));
        Assert.Empty(ten.CpuFeatures.Except(eleven.CpuFeatures));
        Assert.Equal(ten.OperatingSystemVersion.Major, eleven.OperatingSystemVersion.Major);
        Assert.Equal(ten.OperatingSystemVersion.Minor, eleven.OperatingSystemVersion.Minor);
        Assert.Equal(ten.PointerBits, eleven.PointerBits);

        // The 32-bit x86 edition ended with Windows 10.
        Assert.NotNull(TestEnvironment.FindPlatform("win-10 x86"));
        Assert.Null(TestEnvironment.FindPlatform("win-11 x86"));
    }

    [Theory]
    [InlineData("10.0.26300", CpuArchitecture.X64, "win-11 x64")]
    [InlineData("10.0.22000", CpuArchitecture.X64, "win-11 x64")]
    [InlineData("10.0.21999", CpuArchitecture.X64, "win-10 x64")]
    [InlineData("10.0.19045", CpuArchitecture.X64, "win-10 x64")]
    [InlineData("10.0.10240", CpuArchitecture.X64, "win-10 x64")]
    [InlineData("6.3.9600", CpuArchitecture.X64, "win-8 x64")] // Windows 8.1 has no profile of its own
    [InlineData("6.2.9200", CpuArchitecture.X64, "win-8 x64")]
    [InlineData("6.2.9200", CpuArchitecture.X86, "win-8 x86")]
    [InlineData("6.1.7601", CpuArchitecture.X64, "win-7 x64")]
    [InlineData("10.0.19045", CpuArchitecture.X86, "win-10 x86")]
    [InlineData("10.0.26100", CpuArchitecture.X86, "win-10 x86")] // an x86 system reporting a Windows 11 build: there is no such profile
    [InlineData("6.1.7601", CpuArchitecture.X86, "win-7 x86")]
    [InlineData("6.0.6002", CpuArchitecture.X86, "win-vista x86")]
    [InlineData("6.0.6002", CpuArchitecture.X64, "win-vista x64")]
    [InlineData("5.2.3790", CpuArchitecture.X64, "win-xp x64")]
    [InlineData("5.2.3790", CpuArchitecture.X86, "win-xp x86")] // Windows Server 2003, 32-bit
    [InlineData("5.1.2600", CpuArchitecture.X86, "win-xp x86")]
    [InlineData("10.0.22631", CpuArchitecture.Arm64, "win-11 arm64")]
    [InlineData("10.0.19045", CpuArchitecture.Arm64, "win-10 arm64")]
    public void A_Windows_host_maps_to_the_newest_profile_that_is_not_newer_than_it(string version, CpuArchitecture architecture, string name)
    {
        NativePlatform host = PlatformCatalog.ForHost(
            OperatingSystemFamily.Windows, Version.Parse(version), architecture, architecture == CpuArchitecture.X86 ? 32 : 64, Endianness.Little);
        Assert.Same(TestEnvironment.FindPlatform(name), host);
    }

    /// <summary>
    /// A Linux machine is the standard Linux of its processor and of its kernel (linux-standard-6
    /// with kernel 6.6, linux-standard-7 with kernel 7.3, and the newest one with a kernel newer
    /// than every platform): nothing tells a device from a PC, so no machine is taken for an
    /// embedded platform. That platform is only ever named. The two kinds have nothing to do
    /// with processors: every processor has both, and each relates to its machine as on x64.
    /// </summary>
    [Theory]
    [InlineData("6.0", "6")]
    [InlineData("6.6.36", "6")]
    [InlineData("6.19", "6")]
    [InlineData("7.0", "7")]
    [InlineData("7.3.8", "7")]
    [InlineData("8.1", "7")]
    public void A_Linux_host_is_the_standard_platform_of_its_processor_and_its_kernel_and_never_the_embedded_one(string kernel, string major)
    {
        CPlatformSettings? first = null;
        foreach (CpuArchitecture processor in new[] { CpuArchitecture.X64, CpuArchitecture.Arm64, CpuArchitecture.RiscV64 })
        {
            string architecture = PlatformCatalog.ArchitectureName(processor);
            NativePlatform host = PlatformCatalog.ForHost(OperatingSystemFamily.Linux, Version.Parse(kernel), processor, 64, Endianness.Little);
            Assert.Same(TestEnvironment.FindPlatform("linux-standard-" + major + " " + architecture), host);
            Assert.Equal("linux-standard-" + major + " " + architecture, host.FullName);
            Assert.Equal(new Version(int.Parse(major), 0, 0), host.OperatingSystemVersion);
            Assert.Equal(SystemKind.Standard, host.SystemKind);
            Assert.Equal(processor, host.Architecture);
            Assert.Equal("Linux with a standard kernel and C library, as on a PC, kernel " + major + " and later, " + architecture, host.Description);
            Assert.Equal(64, host.PointerBits);
            Assert.Empty(host.CpuFeatures);

            NativePlatform embedded = Assert.IsType<NativePlatform>(TestEnvironment.FindPlatform("linux-embedded-" + major + " " + architecture));
            Assert.Equal(SystemKind.Embedded, embedded.SystemKind);
            Assert.Equal(processor, embedded.Architecture);
            Assert.Equal("Linux on an embedded device, kernel " + major + " and later, " + architecture, embedded.Description);
            Assert.Equal(64, embedded.PointerBits);
            Assert.NotSame(embedded, host);
            Assert.Same(embedded, PlatformCatalog.EmbeddedLike(host));
            Assert.Same(embedded, PlatformCatalog.EmbeddedLike(embedded));

            // The two differ in one thing: whether a program may be built with thread emulation. Without the option both have real threads.
            CPlatformSettings standard = CPlatformSettings.For(host);
            CPlatformSettings device = CPlatformSettings.For(embedded);
            Assert.False(standard.AllowsThreadEmulation);
            Assert.True(device.AllowsThreadEmulation);
            Assert.True(standard.HasNativeThreads && device.HasNativeThreads);
            Assert.Equal(standard.HasStackSwitch, device.HasStackSwitch);
            Assert.Equal(standard.HasStackScan, device.HasStackScan);
            Assert.Equal(standard.HasThreadSuspend, device.HasThreadSuspend);
            Assert.Equal(standard.ChecksProcessorAtStart, device.ChecksProcessorAtStart);
            Assert.Equal(standard.Collections, device.Collections);
            Assert.Equal(standard.PortableMinimumAllocation, device.PortableMinimumAllocation);
            Assert.Equal(standard.Standard, device.Standard);
            Assert.True(PlatformCatalog.AllowsBoehm(host) && PlatformCatalog.AllowsBoehm(embedded));

            // The standard Linux of every processor is what linux-standard-6 x64 is, for its processor.
            first ??= standard;
            Assert.Equal(first.HasNativeThreads, standard.HasNativeThreads);
            Assert.Equal(first.HasStackSwitch, standard.HasStackSwitch);
            Assert.Equal(first.HasStackScan, standard.HasStackScan);
            Assert.Equal(first.HasThreadSuspend, standard.HasThreadSuspend);
            Assert.Equal(first.ChecksProcessorAtStart, standard.ChecksProcessorAtStart);
            Assert.Equal(first.Collections, standard.Collections);
            Assert.Equal(first.PortableMinimumAllocation, standard.PortableMinimumAllocation);
            Assert.Equal(first.BoehmMinimumAllocation, standard.BoehmMinimumAllocation);
            Assert.Equal(first.Standard, standard.Standard);
        }
        Assert.Null(PlatformCatalog.EmbeddedLike(Assert.IsType<NativePlatform>(TestEnvironment.FindPlatform("win-11 x64"))));

        // Every other platform the C target builds for allows the option, as before.
        foreach (Platform platform in PlatformCatalog.All.Where(CPlatformSettings.Supports))
        {
            Assert.Equal(!platform.Name.StartsWith("linux-standard-", StringComparison.Ordinal) && platform.Family != "macos", CPlatformSettings.For(platform).AllowsThreadEmulation);
        }
    }

    [Fact]
    public void A_host_without_a_profile_describes_itself_and_claims_no_CPU_features()
    {
        NativePlatform windows2000 = PlatformCatalog.ForHost(OperatingSystemFamily.Windows, new Version(5, 0, 2195), CpuArchitecture.X86, 32, Endianness.Little);
        Assert.Equal("win-5.0 x86", windows2000.FullName);
        Assert.Empty(windows2000.CpuFeatures);
        Assert.Null(TestEnvironment.FindPlatform(windows2000.FullName));

        // A Linux machine with a processor that has no profile describes itself, and is a standard system:
        // real threads only, and no embedded platform to name for thread emulation.
        NativePlatform linux = PlatformCatalog.ForHost(OperatingSystemFamily.Linux, new Version(6, 8), CpuArchitecture.X86, 32, Endianness.Little);
        Assert.Equal("linux-6.8 x86", linux.FullName);
        Assert.Equal("this machine (Linux 6.8, x86); CS2X has no profile for it", linux.Description);
        Assert.Null(TestEnvironment.FindPlatform(linux.FullName));
        Assert.Equal(OperatingSystemFamily.Linux, linux.OperatingSystem);
        Assert.Equal(ExecutableFormat.Elf, linux.ExecutableFormat);
        Assert.Empty(linux.CpuFeatures);
        Assert.Equal(SystemKind.Standard, linux.SystemKind);

        // So does one with a kernel older than every Linux platform: the platforms are the kernels of the test machines, 6 and 7.
        NativePlatform older = PlatformCatalog.ForHost(OperatingSystemFamily.Linux, new Version(5, 15, 0), CpuArchitecture.X64, 64, Endianness.Little);
        Assert.Equal("linux-5.15 x64", older.FullName);
        Assert.Null(TestEnvironment.FindPlatform(older.FullName));
        Assert.Equal(SystemKind.Standard, older.SystemKind);
        Assert.False(CPlatformSettings.For(linux).AllowsThreadEmulation);
        Assert.Null(PlatformCatalog.EmbeddedLike(linux));
        Assert.True(PlatformCatalog.AllowsBoehm(linux));
        Assert.Equal(1024 * 1024, CPlatformSettings.For(linux).PortableMinimumAllocation);
    }

    /// <summary>
    /// A Linux machine with an ARM64 or a 64-bit RISC-V processor is the standard Linux of its
    /// processor and is built as linux-standard-6 x64 is: real threads, the collector reading its
    /// stacks, the megabyte of a PC, and nothing of the processor beyond its base.
    /// </summary>
    [Fact]
    public void A_Linux_machine_with_ARM64_or_RISC_V_is_built_as_one_with_x64_is()
    {
        NativePlatform riscv = PlatformCatalog.ForHost(OperatingSystemFamily.Linux, new Version(6, 6, 36), CpuArchitecture.RiscV64, 64, Endianness.Little);
        Assert.Equal("linux-standard-6 riscv64", riscv.FullName);
        Assert.Same(TestEnvironment.FindPlatform("linux-standard-6 riscv64"), riscv);
        Assert.Empty(riscv.CpuFeatures);
        Assert.Equal(SystemKind.Standard, riscv.SystemKind);
        Assert.Same(TestEnvironment.FindPlatform("linux-embedded-6 riscv64"), PlatformCatalog.EmbeddedLike(riscv));
        CPlatformSettings settings = CPlatformSettings.For(riscv);
        Assert.False(settings.AllowsThreadEmulation);
        Assert.True(settings.HasStackScan);
        Assert.True(PlatformCatalog.AllowsBoehm(riscv));
        Assert.Equal(1024 * 1024, settings.PortableMinimumAllocation);
        // Nothing of the processor beyond its base, and no multiplication and addition in one instruction, which that base has.
        Assert.Equal(new[] { "-ffp-contract=off" }, CBuilder.CpuOptions(new CToolchain(CCompilerKind.Gcc, "gcc", "", new Dictionary<string, string>()) { Architecture = CpuArchitecture.RiscV64 }, riscv));

        // ARM64 likewise.
        NativePlatform arm64 = PlatformCatalog.ForHost(OperatingSystemFamily.Linux, new Version(6, 6, 10), CpuArchitecture.Arm64, 64, Endianness.Little);
        Assert.Equal("linux-standard-6 arm64", arm64.FullName);
        Assert.Same(TestEnvironment.FindPlatform("linux-standard-6 arm64"), arm64);
        Assert.Empty(arm64.CpuFeatures);
        Assert.Equal(SystemKind.Standard, arm64.SystemKind);
        Assert.Same(TestEnvironment.FindPlatform("linux-embedded-6 arm64"), PlatformCatalog.EmbeddedLike(arm64));
        settings = CPlatformSettings.For(arm64);
        Assert.False(settings.AllowsThreadEmulation);
        Assert.True(settings.HasStackScan);
        Assert.True(PlatformCatalog.AllowsBoehm(arm64));
        Assert.Equal(1024 * 1024, settings.PortableMinimumAllocation);
        foreach (CCompilerKind kind in new[] { CCompilerKind.Gcc, CCompilerKind.Clang })
        {
            Assert.Equal(new[] { "-ffp-contract=off" }, CBuilder.CpuOptions(new CToolchain(kind, kind == CCompilerKind.Gcc ? "gcc" : "clang", "", new Dictionary<string, string>()) { Architecture = CpuArchitecture.Arm64 }, arm64));
        }

        // The compiler gets the same for the standard and the embedded platform of a processor, and what it gets for x64 but for the processor.
        foreach (CpuArchitecture processor in new[] { CpuArchitecture.X64, CpuArchitecture.Arm64, CpuArchitecture.RiscV64 })
        {
            string architecture = PlatformCatalog.ArchitectureName(processor);
            var gcc = new CToolchain(CCompilerKind.Gcc, "gcc", "", new Dictionary<string, string>()) { Architecture = processor };
            Assert.Equal(
                CBuilder.CpuOptions(gcc, Platform("linux-embedded-6 " + architecture)),
                CBuilder.CpuOptions(gcc, Platform("linux-standard-6 " + architecture)));
        }
    }

    [Fact]
    public void Without_a_platform_the_host_is_the_platform()
    {
        NativePlatform host = PlatformCatalog.Host();
        Assert.Equal(IntPtr.Size * 8, host.PointerBits);
        Assert.Equal(BitConverter.IsLittleEndian ? Endianness.Little : Endianness.Big, host.Endianness);
        if (OperatingSystem.IsWindows()) Assert.Same(TestEnvironment.FindPlatform(host.FullName), host);
        if (OperatingSystem.IsLinux() && host.Architecture is CpuArchitecture.X64 or CpuArchitecture.Arm64 or CpuArchitecture.RiscV64)
        {
            // the platform of the kernel this machine runs: the newest one the catalog has that is not above it
            string kernel = Environment.OSVersion.Version.Major >= 7 ? "7" : "6";
            Assert.Same(TestEnvironment.FindPlatform("linux-standard-" + kernel + " " + PlatformCatalog.ArchitectureName(host.Architecture)), host);
        }

        Assert.Null(new CEmitterOptions().Platform);
        CCompileResult compiled = TestEnvironment.Transpile("Apps/HelloWorld", COutputMode.SingleFile, BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        Assert.Equal(host.FullName, compiled.Emit!.PlatformSettings.Platform.FullName);
    }

    [Fact]
    public void A_platform_name_is_family_and_version_and_the_variant_is_its_processor()
    {
        Assert.Equal("vm-1.0", OtherKind().Name);
        Assert.Equal("virtual machine", OtherKind().KindName);
        Assert.Equal("classic_mac-os9", ClassicMacOS9().Name);
        Assert.Equal("native platform", ClassicMacOS9().KindName);
        Assert.Equal("win-10", Platform("win-10 x86").Name);
        Assert.Equal("win-10 x86", Platform("win-10 x86").FullName);
        Assert.Equal("win-10 x86", Platform("win-10 x86").ToString());
        Assert.Equal("x86", Platform("win-10 x86").Variant);
        Assert.Equal("pnacl-37", TestEnvironment.FindPlatform("pnacl-37")!.FullName);
        Assert.Equal("x64", Platform("win-10 x64").Variant);
        Assert.Equal("x64", TestEnvironment.FindPlatform("nacl-37 x64")!.Variant);
        Assert.Null(TestEnvironment.FindPlatform("pnacl-37")!.Variant);

        // "-" separates the parts, so no part may contain it.
        Assert.Throws<ArgumentException>(() => new VirtualMachine("classic-mac", "os9", ""));
        Assert.Throws<ArgumentException>(() => new VirtualMachine("win", "10-x86", ""));
        Assert.Throws<ArgumentException>(() => new VirtualMachine("", "10", ""));

        // A platform that never came in versions is its family alone.
        Assert.Equal("asmjs", TestEnvironment.FindPlatform("asmjs")!.Name);
        Assert.Equal("", TestEnvironment.FindPlatform("asmjs")!.Version);
    }

    // ---- The C target and platforms ----------------------------------------------------------------

    [Fact]
    public void The_C_target_supports_native_platforms_and_nothing_else()
    {
        foreach (Platform platform in PlatformCatalog.All) Assert.Equal(platform is not (JavaScriptPlatform or RokuPlatform), CCompiler.Target.Supports(platform));
        Assert.True(CCompiler.Target.Supports(ClassicMacOS9()));
        Assert.False(CCompiler.Target.Supports(OtherKind()));
    }

    [Fact]
    public void A_platform_the_target_does_not_support_is_rejected_with_a_message_that_names_both()
    {
        Assert.Null(CCompiler.Target.CannotBuildFor(Platform("win-11 x64")));
        Assert.Null(CCompiler.Target.CannotBuildFor(ClassicMacOS9()));
        Assert.Equal(
            "Target 'c' does not support platform 'vm-1.0', which is a virtual machine. It supports native platforms (an operating system on a CPU) and hosted platforms (WebAssembly, asm.js, Native Client) only.",
            CCompiler.Target.CannotBuildFor(OtherKind()));
    }

    [Fact]
    public void The_C_target_rejects_a_platform_of_another_kind_before_it_writes_anything()
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "platforms", "unsupported-kind");
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);

        CCompileResult compiled = CCompiler.Compile(
            TestEnvironment.ProgramDirectory("Apps/HelloWorld"), directory, new CEmitterOptions { Platform = OtherKind() });

        Assert.False(compiled.Success);
        Assert.Null(compiled.Emit);
        CS2X.Core.CompilerDiagnostic diagnostic = Assert.Single(compiled.Diagnostics);
        Assert.True(diagnostic.IsError);
        Assert.Contains(CCompiler.PlatformErrorId, diagnostic.ToString());
        Assert.Contains("Target 'c' does not support platform 'vm-1.0', which is a virtual machine. It supports native platforms", diagnostic.ToString());
        Assert.False(Directory.Exists(directory), "A rejected platform must not write anything.");

        Assert.Throws<CEmitException>(() => CPlatformSettings.For(OtherKind()));
    }

    // ---- What the C emitter decides for a platform -------------------------------------------------

    [Theory]
    [InlineData("win-7 x64", "_WIN32_WINNT=0x0601", "WINVER=0x0601", "NTDDI_VERSION=0x06010000", "6.1")]
    [InlineData("win-7 x86", "_WIN32_WINNT=0x0601", "WINVER=0x0601", "NTDDI_VERSION=0x06010000", "6.1")]
    [InlineData("win-10 x64", "_WIN32_WINNT=0x0A00", "WINVER=0x0A00", "NTDDI_VERSION=0x0A000000", "10.0")]
    [InlineData("win-10 x86", "_WIN32_WINNT=0x0A00", "WINVER=0x0A00", "NTDDI_VERSION=0x0A000000", "10.0")]
    [InlineData("win-10 arm64", "_WIN32_WINNT=0x0A00", "WINVER=0x0A00", "NTDDI_VERSION=0x0A000000", "10.0")]
    [InlineData("win-11 x64", "_WIN32_WINNT=0x0A00", "WINVER=0x0A00", "NTDDI_VERSION=0x0A00000B", "10.0")]
    [InlineData("win-11 arm64", "_WIN32_WINNT=0x0A00", "WINVER=0x0A00", "NTDDI_VERSION=0x0A00000B", "10.0")]
    public void A_Windows_platform_selects_C11_and_names_the_oldest_Windows(string name, string windows, string winver, string ntddi, string subsystem)
    {
        CPlatformSettings settings = CPlatformSettings.For(Platform(name));
        Assert.Equal(CStandard.C11, settings.Standard);
        Assert.Equal(new[] { windows, winver, ntddi }, settings.Defines);
        Assert.Equal(Version.Parse(subsystem), settings.SubsystemVersion);
        Assert.Equal(63, settings.SignificantIdentifierLength);
    }

    [Theory]
    [InlineData("win-xp x86", "_WIN32_WINNT=0x0501", "WINVER=0x0501", "NTDDI_VERSION=0x05010000", "5.1")]
    [InlineData("win-xp x64", "_WIN32_WINNT=0x0502", "WINVER=0x0502", "NTDDI_VERSION=0x05020000", "5.2")]
    public void Windows_XP_is_a_legacy_platform_pinned_to_C89_that_names_the_oldest_Windows(string name, string windows, string winver, string ntddi, string subsystem)
    {
        // Its compiler (Visual Studio 2017) has no C11 mode; C89 is what every compiler for it has.
        CPlatformSettings settings = CPlatformSettings.For(Platform(name));
        Assert.Equal(CStandard.C89, settings.Standard);
        Assert.Equal(new[] { windows, winver, ntddi }, settings.Defines);
        Assert.Equal(Version.Parse(subsystem), settings.SubsystemVersion);
        Assert.Equal(31, settings.SignificantIdentifierLength);
    }

    [Fact]
    public void A_legacy_platform_is_pinned_to_C89_without_a_rule_of_its_own()
    {
        CPlatformSettings settings = CPlatformSettings.For(ClassicMacOS9());
        Assert.Equal(CStandard.C89, settings.Standard);
        Assert.Empty(settings.Defines);
        Assert.Null(settings.SubsystemVersion);
        Assert.Equal(31, settings.SignificantIdentifierLength);

        // The same holds for any platform the C emitter has no entry for.
        var unknown = new NativePlatform(
            "some_os", "1", null, "An unknown system", OperatingSystemFamily.Other, new Version(1, 0),
            CpuArchitecture.Other, 32, Endianness.Big, Array.Empty<string>(), ExecutableFormat.Other);
        Assert.Equal(CStandard.C89, CPlatformSettings.For(unknown).Standard);

        // And for a Windows older than every profile.
        NativePlatform windows2000 = PlatformCatalog.ForHost(OperatingSystemFamily.Windows, new Version(5, 0, 2195), CpuArchitecture.X86, 32, Endianness.Little);
        Assert.Equal(CStandard.C89, CPlatformSettings.For(windows2000).Standard);
    }

    [Fact]
    public void The_platform_sets_the_least_allocation_between_collections_a_megabyte_on_Windows_and_Linux_and_the_collectors_own_elsewhere()
    {
        // What a build may name instead (LeastAllocationTests).
        Assert.Equal(64 * 1024, CEmitter.MinimumAllocationLeast);
        Assert.Equal(1024 * 1024 * 1024, CEmitter.MinimumAllocationMost);

        // Every platform of the catalog. PortableGC: 1 MB on Windows and on Linux, and its own
        // number (64 KB, cs2x_gc_portable.c) on a hosted platform. BoehmGC: 1 MB on Windows,
        // and its own rule anywhere else.
        int windows = 0, linux = 0, mac = 0, hosted = 0;
        foreach (Platform platform in PlatformCatalog.All.Where(CPlatformSettings.Supports))
        {
            CPlatformSettings settings = CPlatformSettings.For(platform);
            switch (platform)
            {
                case NativePlatform { OperatingSystem: OperatingSystemFamily.Windows }:
                    Assert.Equal(1024 * 1024, settings.PortableMinimumAllocation);
                    Assert.Equal(1024 * 1024, settings.BoehmMinimumAllocation);
                    windows++;
                    break;
                case NativePlatform { OperatingSystem: OperatingSystemFamily.Linux }:
                    Assert.Equal(1024 * 1024, settings.PortableMinimumAllocation);
                    Assert.Null(settings.BoehmMinimumAllocation);
                    linux++;
                    break;
                case NativePlatform { OperatingSystem: OperatingSystemFamily.MacOS }:
                    Assert.Equal(1024 * 1024, settings.PortableMinimumAllocation);
                    Assert.Null(settings.BoehmMinimumAllocation);
                    mac++;
                    break;
                default:
                    Assert.IsType<HostedPlatform>(platform);
                    Assert.Null(settings.PortableMinimumAllocation);
                    Assert.Null(settings.BoehmMinimumAllocation);
                    hosted++;
                    break;
            }
        }
        Assert.True(windows >= 4, "Windows platforms: " + windows);
        Assert.Equal(12, linux);
        Assert.Equal(13, mac);
        Assert.Equal(5, hosted);
        Assert.Equal(1024 * 1024, CPlatformSettings.For(Platform("win-xp x86")).PortableMinimumAllocation);
        Assert.Equal(1024 * 1024, CPlatformSettings.For(Platform("win-11 x64")).PortableMinimumAllocation);
        Assert.Equal(1024 * 1024, CPlatformSettings.For(Platform("linux-standard-6 x64")).PortableMinimumAllocation);
        Assert.Equal(1024 * 1024, CPlatformSettings.For(Platform("linux-standard-6 arm64")).PortableMinimumAllocation);
        Assert.Equal(1024 * 1024, CPlatformSettings.For(Platform("linux-standard-6 riscv64")).PortableMinimumAllocation);
        Assert.Equal(1024 * 1024, CPlatformSettings.For(Platform("linux-embedded-6 x64")).PortableMinimumAllocation);
        Assert.Equal(1024 * 1024, CPlatformSettings.For(Platform("linux-embedded-6 arm64")).PortableMinimumAllocation);
        Assert.Equal(1024 * 1024, CPlatformSettings.For(Platform("linux-embedded-6 riscv64")).PortableMinimumAllocation);
        foreach (string name in new[] { "wasm-2.0", "asmjs", "nacl-37 x64", "nacl-37 x86", "pnacl-37" })
        {
            Assert.Null(CPlatformSettings.For(TestEnvironment.FindPlatform(name)!).PortableMinimumAllocation);
        }

        // A Linux machine no profile describes (a processor without one) is a Linux, with its megabyte.
        NativePlatform linuxMachine = PlatformCatalog.ForHost(OperatingSystemFamily.Linux, new Version(6, 0), CpuArchitecture.PowerPC, 64, Endianness.Big);
        Assert.Null(TestEnvironment.FindPlatform(linuxMachine.FullName));
        Assert.Equal(1024 * 1024, CPlatformSettings.For(linuxMachine).PortableMinimumAllocation);
        Assert.Null(CPlatformSettings.For(linuxMachine).BoehmMinimumAllocation);

        // A small or unknown platform must not pay a megabyte it may not have.
        Assert.Null(CPlatformSettings.For(ClassicMacOS9()).PortableMinimumAllocation);
        Assert.Null(CPlatformSettings.For(ClassicMacOS9()).BoehmMinimumAllocation);
    }

    // ---- The compiler options of a platform --------------------------------------------------------

    [Fact]
    public void The_C_standard_becomes_the_option_of_each_compiler()
    {
        Assert.Equal(new[] { "-std=c89", "-pedantic-errors" }, CBuilder.StandardOptions(LinuxClang, CStandard.C89));
        Assert.Equal(new[] { "-std=c99", "-pedantic-errors" }, CBuilder.StandardOptions(LinuxClang, CStandard.C99));
        Assert.Equal(new[] { "-std=c89", "-pedantic-errors" }, CBuilder.StandardOptions(LinuxGcc, CStandard.C89));
        Assert.Equal(new[] { "-std=c11", "-pedantic-errors" }, CBuilder.StandardOptions(LinuxGcc, CStandard.C11));
        Assert.Equal(new[] { "-std=c11", "-pedantic-errors" }, CBuilder.StandardOptions(ClangForMsvc, CStandard.C11));
        Assert.Equal(new[] { "-std=c17", "-pedantic-errors" }, CBuilder.StandardOptions(ClangForMsvc, CStandard.C17));

        // MSVC has no C89 or C99 mode: /Za turns its extensions off, and that is all it can do.
        Assert.Equal(new[] { "/Za" }, CBuilder.StandardOptions(Msvc, CStandard.C89));
        Assert.Empty(CBuilder.StandardOptions(Msvc, CStandard.C99));
        Assert.Equal(new[] { "/std:c11" }, CBuilder.StandardOptions(Msvc, CStandard.C11));
        Assert.Equal(new[] { "/std:c17" }, CBuilder.StandardOptions(Msvc, CStandard.C17));

        // A Visual C++ from before /std existed (19.28) is not given it: Visual Studio 2017 is 19.16.
        CToolchain visualStudio2017 = new(CCompilerKind.Msvc, "msvc", "test", null) { MsvcVersion = 1916 };
        Assert.Empty(CBuilder.StandardOptions(visualStudio2017, CStandard.C11));
        Assert.Empty(CBuilder.StandardOptions(visualStudio2017, CStandard.C17));
        Assert.Equal(new[] { "/Za" }, CBuilder.StandardOptions(visualStudio2017, CStandard.C89));
        Assert.Equal(new[] { "/std:c11" }, CBuilder.StandardOptions(new CToolchain(CCompilerKind.Msvc, "msvc", "test", null) { MsvcVersion = 1928 }, CStandard.C11));
    }

    [Theory]
    [InlineData("win-xp x86", "")]
    [InlineData("win-xp x64", "")]
    [InlineData("win-7 x64", "")]
    [InlineData("win-7 x86", "")]
    [InlineData("win-10 x64", "-mcx16 -msahf -mprfchw")]
    [InlineData("win-10 x86", "-msse2")]
    [InlineData("win-10 arm64", "-ffp-contract=off")]
    [InlineData("win-11 x64", "-msse4.1 -mcx16 -msahf -mprfchw")]
    [InlineData("win-11 arm64", "-march=armv8.1-a -ffp-contract=off")]
    public void GCC_and_Clang_get_the_CPU_features_of_the_platform_and_no_others(string name, string options)
    {
        // The options are those of the platform's processor, and GCC and Clang take the same ones.
        // ARM64 can multiply and add floats in one instruction that rounds once, which C# does not do: -ffp-contract=off.
        NativePlatform platform = Platform(name);
        Assert.Equal(options, string.Join(" ", CBuilder.CpuOptions(LinuxGcc, platform)));
        Assert.Equal(options, string.Join(" ", CBuilder.CpuOptions(LinuxClang, platform)));
        Assert.Equal(options, string.Join(" ", CBuilder.CpuOptions(ClangForMsvc, platform)));
    }

    [Theory]
    [InlineData("win-xp x86", "/arch:IA32")] // Windows XP runs on a Pentium; MSVC assumes SSE2 on x86 by default
    [InlineData("win-xp x64", "")]
    [InlineData("win-7 x64", "")]
    [InlineData("win-7 x86", "/arch:IA32")] // Windows 7 does not require SSE2, and MSVC assumes it on x86 by default
    [InlineData("win-10 x64", "")]
    [InlineData("win-10 x86", "")]
    [InlineData("win-10 arm64", "")]
    [InlineData("win-11 x64", "")] // SSE4.1 is below the first /arch level of x64 above the default, which is SSE4.2
    [InlineData("win-11 arm64", "")]
    public void MSVC_has_no_option_for_most_of_them(string name, string options)
    {
        Assert.Equal(options, string.Join(" ", CBuilder.CpuOptions(Msvc, Platform(name))));
    }

    private const string LevelV2 = "-mpopcnt -msse3 -mssse3 -msse4.1 -msse4.2";
    private const string LevelV3 = LevelV2 + " -mavx -mavx2 -mbmi -mbmi2 -mf16c -mfma -mlzcnt -mmovbe -mxsave";
    private const string LevelV4 = LevelV3 + " -mavx512f -mavx512bw -mavx512cd -mavx512dq -mavx512vl";

    private static readonly string[] NoExtensions = Array.Empty<string>();

    // A level has the options of the levels below it. win-10 x64 already has -mcx16 and -msahf (above), which are of
    // x86-64-v2, so the level adds the rest: an option is given once.
    [Theory]
    [InlineData(CSimdLevel.None, "")]
    [InlineData(CSimdLevel.V1, "")]
    [InlineData(CSimdLevel.V2, LevelV2)]
    [InlineData(CSimdLevel.V3, LevelV3 + " -ffp-contract=off")]
    [InlineData(CSimdLevel.V4, LevelV4 + " -ffp-contract=off")]
    public void GCC_and_Clang_get_the_features_of_the_level_the_program_is_built_for(CSimdLevel level, string options)
    {
        NativePlatform platform = Platform("win-10 x64");
        Assert.Equal(options, string.Join(" ", CBuilder.SimdOptions(LinuxGcc, platform, level, NoExtensions)));
        Assert.Equal(options, string.Join(" ", CBuilder.SimdOptions(LinuxClang, platform, level, NoExtensions)));
        Assert.Equal(options, string.Join(" ", CBuilder.SimdOptions(ClangForMsvc, platform, level, NoExtensions)));

        // A platform that guarantees less gets what it lacks as well (win-7 x64: no CMPXCHG16B and no LAHF-SAHF).
        string seven = string.Join(" ", CBuilder.SimdOptions(LinuxGcc, Platform("win-7 x64"), level, NoExtensions));
        Assert.Equal(level >= CSimdLevel.V2 ? "-mcx16 -msahf " + options : options, seven);
    }

    // An extension is one option of GCC and Clang, after those of the level; the option that forbids fusing stays the last.
    [Theory]
    [InlineData(CSimdLevel.V1, "aes,pclmulqdq,sha,serialize", "-maes -mpclmul -msha -mserialize")]
    [InlineData(CSimdLevel.V2, "gfni", LevelV2 + " -mgfni")]
    [InlineData(CSimdLevel.V3, "aes,pclmulqdq,vpclmulqdq,vaes,avxvnni,avxvnniint8,avxvnniint16,avxifma,avxneconvert,sha512,sm3,sm4",
        LevelV3 + " -maes -mpclmul -mvpclmulqdq -mvaes -mavxvnni -mavxvnniint8 -mavxvnniint16 -mavxifma -mavxneconvert -msha512 -msm3 -msm4 -ffp-contract=off")]
    [InlineData(CSimdLevel.V4, "avx512vbmi,avx512vbmi2,avx512vnni,avx512ifma,avx512bitalg,avx512vpopcntdq,avx512vp2intersect,avx512bf16",
        LevelV4 + " -mavx512vbmi -mavx512vbmi2 -mavx512vnni -mavx512ifma -mavx512bitalg -mavx512vpopcntdq -mavx512vp2intersect -mavx512bf16 -ffp-contract=off")]
    public void GCC_and_Clang_get_one_option_for_each_extension_of_x64(CSimdLevel level, string extensions, string options)
    {
        NativePlatform platform = Platform("win-10 x64");
        string[] names = extensions.Split(',');
        Assert.Equal(options, string.Join(" ", CBuilder.SimdOptions(LinuxGcc, platform, level, names)));
        Assert.Equal(options, string.Join(" ", CBuilder.SimdOptions(LinuxClang, platform, level, names)));
        Assert.Equal(options, string.Join(" ", CBuilder.SimdOptions(ClangForMsvc, platform, level, names)));

        // Visual C++ has no option for an extension: it is given the one of the level.
        Assert.Equal(CBuilder.SimdOptions(Msvc, platform, level, NoExtensions), CBuilder.SimdOptions(Msvc, platform, level, names));

        // Every extension of x64 has its option.
        Assert.All(CEmitter.SimdExtensions.Where(extension => extension.Processor == CpuArchitecture.X64), extension => Assert.True(CBuilder.X64ExtensionOptions.ContainsKey(extension.Name), extension.Name));
    }

    [Theory]
    [InlineData(CSimdLevel.None, 1944, "")]
    [InlineData(CSimdLevel.V1, 1944, "")]
    [InlineData(CSimdLevel.V2, 1944, "/arch:SSE4.2")]
    [InlineData(CSimdLevel.V2, 1939, "")] // before Visual Studio 2022 17.10 there is no /arch:SSE4.2
    [InlineData(CSimdLevel.V3, 1928, "/arch:AVX2")]
    [InlineData(CSimdLevel.V4, 1928, "/arch:AVX512")]
    public void MSVC_gets_the_arch_option_of_the_level_the_program_is_built_for(CSimdLevel level, int version, string options)
    {
        var toolchain = new CToolchain(CCompilerKind.Msvc, "msvc", "test", null) { MsvcVersion = version };
        Assert.Equal(options, string.Join(" ", CBuilder.SimdOptions(toolchain, Platform("win-10 x64"), level, NoExtensions)));
    }

    // ARM64: NEON is part of every such processor, so the level armv8-a needs no option. The level armv9-a is the
    // architecture, built without SVE and SVE2, which the compilers switch on with its name although they are options
    // of a processor. An extension is a part of the architecture option, and some make it a later architecture.
    [Theory]
    [InlineData(CSimdLevel.ArmV8A, "", "", "")]
    [InlineData(CSimdLevel.ArmV9A, "", "-march=armv9-a+dotprod+nosve", "-march=armv9-a+dotprod+nosve")]
    [InlineData(CSimdLevel.ArmV9A, "sve", "-march=armv9-a+dotprod+sve+nosve2 -msve-vector-bits=128", "-march=armv9-a+dotprod+sve+nosve2 -msve-vector-bits=128")]
    [InlineData(CSimdLevel.ArmV9A, "sve,sve2", "-march=armv9-a+dotprod+sve+sve2 -msve-vector-bits=128", "-march=armv9-a+dotprod+sve+sve2 -msve-vector-bits=128")]
    [InlineData(CSimdLevel.ArmV9A, "aes,sve,sve2,svebitperm", "-march=armv9-a+crypto+dotprod+sve+sve2+sve2-bitperm -msve-vector-bits=128", "-march=armv9-a+aes+dotprod+sve+sve2+sve2-bitperm -msve-vector-bits=128")]
    [InlineData(CSimdLevel.ArmV8A, "aes,sha", "-march=armv8-a+crypto", "-march=armv8-a+aes+sha2")]
    [InlineData(CSimdLevel.ArmV8A, "crc32", "-march=armv8-a+crc", "-march=armv8-a+crc")]
    [InlineData(CSimdLevel.ArmV8A, "dp", "-march=armv8.2-a+dotprod", "-march=armv8-a+dotprod")]
    [InlineData(CSimdLevel.ArmV8A, "rdm", "-march=armv8-a+rdma", "-march=armv8.1-a")]
    [InlineData(CSimdLevel.ArmV8A, "sha3,sm4", "-march=armv8.2-a+sha3+sm4", "-march=armv8-a+sha3+sm4")]
    [InlineData(CSimdLevel.ArmV8A, "sve", "-march=armv8-a+sve -msve-vector-bits=128", "-march=armv8-a+sve -msve-vector-bits=128")]
    [InlineData(CSimdLevel.ArmV8A, "sve,sve2,sveaes,svepmull128", "-march=armv8-a+sve+sve2+sve2-aes -msve-vector-bits=128", "-march=armv8-a+sve+sve2+sve2-aes -msve-vector-bits=128")]
    [InlineData(CSimdLevel.ArmV8A, "sve,sve2,svesha3,svesm4", "-march=armv8.2-a+sve+sve2+sve2-sha3+sve2-sm4 -msve-vector-bits=128", "-march=armv8-a+sve+sve2+sve2-sha3+sve2-sm4 -msve-vector-bits=128")]
    [InlineData(CSimdLevel.ArmV8A, "fcma,jscvt", "-march=armv8.3-a", "-march=armv8.3-a")]
    [InlineData(CSimdLevel.ArmV8A, "frintts,fcma", "-march=armv8.5-a", "-march=armv8.5-a")]
    [InlineData(CSimdLevel.ArmV8A, "i8mm,bf16", "-march=armv8.2-a+i8mm+bf16", "-march=armv8-a+i8mm+bf16")]
    [InlineData(CSimdLevel.ArmV8A, "fp16,fp16fml", "-march=armv8.2-a+fp16+fp16fml", "-march=armv8-a+fp16+fp16fml")]
    [InlineData(CSimdLevel.ArmV8A, "lut,faminmax", "-march=armv8-a+lut+faminmax", "-march=armv8-a+lut+faminmax")]
    [InlineData(CSimdLevel.ArmV8A, "sme2,smef64f64", "-march=armv8-a+sme2+sme-f64f64", "-march=armv8-a+sme2+sme-f64f64")]
    public void The_levels_and_the_extensions_of_ARM64_are_the_architecture_GCC_and_Clang_are_told(CSimdLevel level, string extensions, string gcc, string clang)
    {
        NativePlatform platform = PlatformCatalog.ForHost(OperatingSystemFamily.Linux, new Version(6, 6), CpuArchitecture.Arm64, 64, Endianness.Little);
        string[] names = extensions.Length == 0 ? NoExtensions : extensions.Split(',');
        Assert.Equal(gcc, string.Join(" ", CBuilder.SimdOptions(LinuxGcc, platform, level, names)));
        Assert.Equal(clang, string.Join(" ", CBuilder.SimdOptions(LinuxClang, platform, level, names)));

        // A platform whose processors are of ARMv8.1 is not told less than that, and is not told that architecture a
        // second time: it has the option already (CBuilder.CpuOptions).
        NativePlatform eleven = Platform("win-11 arm64");
        Assert.True(eleven.Has(CpuFeature.ArmV81Atomics));
        Assert.Contains("-march=armv8.1-a", CBuilder.CpuOptions(ClangForMsvc, eleven));
        string windows = string.Join(" ", CBuilder.SimdOptions(ClangForMsvc, eleven, level, names));
        Assert.Equal(clang == "-march=armv8.1-a" ? "" : clang.Replace("-march=armv8-a", "-march=armv8.1-a"), windows);

        // Visual C++ has the level armv9-a from Visual Studio 2022 17.10 on, and no option for an extension.
        var old = new CToolchain(CCompilerKind.Msvc, "msvc", "test", null) { MsvcVersion = 1939 };
        var current = new CToolchain(CCompilerKind.Msvc, "msvc", "test", null) { MsvcVersion = 1944 };
        Assert.Empty(CBuilder.SimdOptions(old, eleven, level, names));
        Assert.Equal(level == CSimdLevel.ArmV9A ? "/arch:armv9.0" : "", string.Join(" ", CBuilder.SimdOptions(current, eleven, level, names)));

        // A Mac: the processor Clang builds for there has what the first processor of Apple has, so nothing of it is
        // named; what came later is added to that processor. A build for armv9-a names the architecture there too.
        NativePlatform mac = PlatformCatalog.ForHost(OperatingSystemFamily.MacOS, new Version(15, 0), CpuArchitecture.Arm64, 64, Endianness.Little);
        string apple = string.Join(" ", CBuilder.SimdOptions(LinuxClang, mac, level, names));
        if (level == CSimdLevel.ArmV9A) Assert.Equal(clang, apple);
        else
        {
            string later = string.Concat(new[] { "i8mm", "bf16", "lut", "faminmax", "sme2" }.Where(names.Contains).Select(name => "+" + name)) + (names.Contains("smef64f64") ? "+sme-f64f64" : "");
            Assert.Equal(later.Length == 0 ? "" : "-mcpu=apple-m1" + later, apple);
        }
    }

    [Fact]
    public void Visual_Cpp_refuses_a_program_with_SVE()
    {
        const string refusal = "Visual C++ cannot build a program with SVE (the SIMD extensions sve, sve2, svesha3, svesm4, sveaes, svepmull128 and svebitperm): it has no SVE vectors. Build the program with Clang (--compiler clang), or without the extension.";
        Assert.Equal(refusal, CBuilder.SimdRefusal(Msvc, new[] { "sve" }));
        Assert.Equal(refusal, CBuilder.SimdRefusal(Msvc, CEmitter.SimdExtensionsOf(new[] { "svebitperm" }, CpuArchitecture.Arm64)));
        Assert.Null(CBuilder.SimdRefusal(Msvc, new[] { "aes", "crc32", "dp" }));
        Assert.Equal("Visual C++ cannot build a program with the SIMD extension bf16: it has no functions for BFloat16 numbers. Build the program with Clang (--compiler clang), or without the extension.",
            CBuilder.SimdRefusal(Msvc, new[] { "i8mm", "bf16" }));
        Assert.Null(CBuilder.SimdRefusal(Msvc, new[] { "i8mm", "fcma", "jscvt", "frintts", "fp16", "fp16fml" }));
        Assert.Null(CBuilder.SimdRefusal(Msvc, NoExtensions));
        foreach (CToolchain toolchain in new[] { LinuxGcc, LinuxClang, ClangForMsvc }) Assert.Null(CBuilder.SimdRefusal(toolchain, new[] { "sve", "sve2", "bf16" }));
    }

    // The vector extension of RISC-V is not part of every such processor: the level is the architecture GCC and Clang are
    // told to build for, and an extension is a part of its name, in the order the compilers take them.
    [Theory]
    [InlineData(CSimdLevel.None, "", "")]
    [InlineData(CSimdLevel.Rv64Gcv, "", "-march=rv64gcv")]
    [InlineData(CSimdLevel.Rv64Gcv, "zvl256b", "-march=rv64gcv_zvl256b")]
    [InlineData(CSimdLevel.Rv64Gcv, "zbs,zba", "-march=rv64gcv_zba_zbs")]
    [InlineData(CSimdLevel.Rv64Gcv, "zvl256b,zbc,zbb,zba,zbs", "-march=rv64gcv_zba_zbb_zbc_zbs_zvl256b")]
    public void The_level_and_the_extensions_of_RISC_V_are_an_architecture(CSimdLevel level, string extensions, string options)
    {
        NativePlatform platform = PlatformCatalog.ForHost(OperatingSystemFamily.Linux, new Version(6, 6), CpuArchitecture.RiscV64, 64, Endianness.Little);
        string[] names = extensions.Length == 0 ? NoExtensions : extensions.Split(',');
        Assert.Equal(options, string.Join(" ", CBuilder.SimdOptions(LinuxGcc, platform, level, names)));
        Assert.Equal(options, string.Join(" ", CBuilder.SimdOptions(Clang("clang version 23.1.6 (Fedora 23.1.6-1.fc45)"), platform, level, names)));
        Assert.Empty(CBuilder.SimdOptions(Msvc, platform, level, names));

        // A Clang before version 23 compiles correct C wrongly for the vector extension with its SLP vectorizer
        // (CBuilder.ClangRiscVVectorFault), so it is used without it there, and only there. A Clang whose version
        // is not known is taken to be one of them.
        // The option is one of the optimized build and comes after -O2: Clang takes the last of the two.
        string faulty = level == CSimdLevel.Rv64Gcv ? "-O2 -fno-slp-vectorize" : "-O2";
        foreach (string banner in new[] { "Bianbu clang version 18.1.8 (11bb1)", "Debian clang version 14.0.6", "clang version 22.1.0", "test" })
        {
            Assert.True(CBuilder.ClangRiscVVectorFault(Clang(banner)), banner);
            Assert.Equal(options, string.Join(" ", CBuilder.SimdOptions(Clang(banner), platform, level, names)));
            Assert.Equal(faulty, string.Join(" ", CBuilder.OptimizeOptions(Clang(banner), platform, level)));
        }
        Assert.Equal("-O2", string.Join(" ", CBuilder.OptimizeOptions(Clang("clang version 23.1.6 (Fedora 23.1.6-1.fc45)"), platform, level)));
        Assert.Equal("-O2", string.Join(" ", CBuilder.OptimizeOptions(Clang("Bianbu clang version 18.1.8 (11bb1)"), Platform("linux-standard-6 x64"), CSimdLevel.V3)));
        Assert.Equal(18, CBuilder.ClangVersion(Clang("Bianbu clang version 18.1.8 (11bb1)")));
        Assert.False(CBuilder.ClangRiscVVectorFault(Clang("clang version 23.1.6 (Fedora 23.1.6-1.fc45)")));
        Assert.False(CBuilder.ClangRiscVVectorFault(Clang("clang version 24.0.0")));
        Assert.False(CBuilder.ClangRiscVVectorFault(new CToolchain(CCompilerKind.Gcc, "gcc", "gcc (Bianbu 13.2.0-23ubuntu4bb3) 13.2.0", null)));

        // From version 14.3 on GCC is told how many registers a vector may take, which is what a Vector512 takes:
        // without that it keeps a vector in one register. GCC 14.1 and 14.2 compile correct C wrongly with the
        // option (CBuilder.GccRiscVVectorGroups), an older GCC does not know it, and one whose version is not
        // known is not given it. GCC 14 to 16 multiply and add float vectors in one instruction for the vector
        // extension, whatever they are told (CBuilder.GccRiscVVectorFuses): no option is for that.
        CToolchain Gcc(string banner) => new(CCompilerKind.Gcc, "gcc", banner, null);
        string grouped = level != CSimdLevel.Rv64Gcv ? options : options + (names.Contains("zvl256b") ? " -mrvv-max-lmul=m2" : " -mrvv-max-lmul=m4");
        var compilers = new (string Banner, bool Groups, bool Fuses)[]
        {
            ("gcc (Debian 12.2.0-14+deb12u1) 12.2.0", false, false),
            ("gcc (Ubuntu 13.2.0-23ubuntu4bb2) 13.2.0", false, false),
            ("gcc (GCC) 14.1.0", false, true),
            ("riscv64-linux-gnu-gcc-14 (Bianbu 14.2.0-4ubuntu2~24.04bb1) 14.2.0", false, true),
            ("gcc (GCC) 14.3.0", true, true),
            ("riscv64-linux-gnu-gcc-15 (Ubuntu 15.2.0-14ubuntu1~24~ppa1) 15.2.0", true, true),
            ("gcc (GCC) 15.3.0", true, true),
            ("gcc (GCC) 16.2.1 20261105 (Red Hat 16.2.1-3)", true, true),
            ("gcc (GCC) 17.1.0", true, false),
            ("gcc (GCC) 18.0.1 20280101 (experimental)", true, false),
            ("test", false, false),
        };
        foreach ((string banner, bool groups, bool fuses) in compilers)
        {
            Assert.Equal(groups, CBuilder.GccRiscVVectorGroups(Gcc(banner)));
            Assert.Equal(banner.Contains(" 14.1.") || banner.Contains(" 14.2."), CBuilder.GccRiscVVectorGroupsFault(Gcc(banner)));
            Assert.Equal(fuses, CBuilder.GccRiscVVectorFuses(Gcc(banner)));
            Assert.Equal(groups ? grouped : options, string.Join(" ", CBuilder.SimdOptions(Gcc(banner), platform, level, names)));
            Assert.Equal("-O2", string.Join(" ", CBuilder.OptimizeOptions(Gcc(banner), platform, level)));
        }
        Assert.Equal("-O2", string.Join(" ", CBuilder.OptimizeOptions(LinuxGcc, platform, level)));
        Assert.Equal(new Version(14, 2), CBuilder.GccFullVersion(Gcc("riscv64-linux-gnu-gcc-14 (Bianbu 14.2.0-4ubuntu2~24.04bb1) 14.2.0")));
        Assert.Equal(new Version(16, 2), CBuilder.GccFullVersion(Gcc("gcc (GCC) 16.2.1 20261105 (Red Hat 16.2.1-3)")));
        Assert.Equal(new Version(15, 2), CBuilder.GccFullVersion(Gcc("riscv64-linux-gnu-gcc-15 (Ubuntu 15.2.0-14ubuntu1~24~ppa1) 15.2.0")));
        Assert.Equal(14, CBuilder.GccVersion(Gcc("riscv64-linux-gnu-gcc-14 (Bianbu 14.2.0-4ubuntu2~24.04bb1) 14.2.0")));
        Assert.Null(CBuilder.GccFullVersion(Gcc("test")));
        Assert.Equal(0, CBuilder.GccVersion(Gcc("test")));
        Assert.False(CBuilder.GccRiscVVectorFuses(Clang("Bianbu clang version 18.1.8 (11bb1)")));
        Assert.False(CBuilder.GccRiscVVectorGroups(Clang("Bianbu clang version 18.1.8 (11bb1)")));
        Assert.False(CBuilder.GccRiscVVectorGroupsFault(Clang("Bianbu clang version 18.1.8 (11bb1)")));
    }

    [Fact]
    public void A_SIMD_level_and_a_set_are_for_the_platforms_of_their_processor_and_nothing_else()
    {
        NativePlatform linuxArm64 = PlatformCatalog.ForHost(OperatingSystemFamily.Linux, new Version(6, 6), CpuArchitecture.Arm64, 64, Endianness.Little);
        NativePlatform linuxRiscV = PlatformCatalog.ForHost(OperatingSystemFamily.Linux, new Version(6, 6), CpuArchitecture.RiscV64, 64, Endianness.Little);
        static string Kind(CpuArchitecture? processor) => processor switch
        {
            CpuArchitecture.Arm64 => "ARM64",
            CpuArchitecture.RiscV64 => "64-bit RISC-V",
            _ => "x64"
        };

        foreach (CS2X.Core.Platforms.Platform platform in PlatformCatalog.All.Append(linuxArm64).Append(linuxRiscV))
        {
            // The levels and the sets of the processor of a platform that is a machine, and of no other: a hosted platform has none.
            bool Has(CpuArchitecture? processor) => platform is NativePlatform native && native.Architecture == processor;
            bool x64 = platform is NativePlatform { Architecture: CpuArchitecture.X64 };

            // A build with AVX is not for a Windows before Windows 7, which keeps no AVX registers for a thread.
            bool beforeAvx = platform is NativePlatform { OperatingSystem: OperatingSystemFamily.Windows } old && old.OperatingSystemVersion < new Version(6, 1);
            string NoAvx(CSimdLevel level) =>
                $"A program built for the SIMD level {CEmitter.SimdLevelName(level)} has AVX instructions, and platform '{platform.FullName}' is a Windows that does not keep the AVX registers of a thread: " +
                "Windows 7 with Service Pack 1 is the first that does. Build for the level x86-64-v2, or for a later Windows (--platform win-7).";
            foreach (CToolchain toolchain in new[] { LinuxGcc, LinuxClang, ClangForMsvc, Msvc })
            {
                // The builder gives nothing for another processor, whatever it is asked.
                foreach (CSimdLevel level in Enum.GetValues<CSimdLevel>())
                {
                    if (!Has(CEmitter.SimdLevelProcessor(level))) Assert.Empty(CBuilder.SimdOptions(toolchain, platform, level, NoExtensions));
                }
            }

            // And the emitter refuses to be asked: the level, and a set for a vector type.
            Assert.Null(CEmitter.SimdProblem(new CEmitterOptions(), platform));
            Assert.Null(CEmitter.SimdProblem(new CEmitterOptions { Simd = false }, platform));
            // The level "none" is what a build has without the option: it asks for nothing, on any processor.
            Assert.Null(CEmitter.SimdProblem(new CEmitterOptions { SimdLevel = CSimdLevel.None }, platform));
            foreach (CSimdLevel level in Enum.GetValues<CSimdLevel>())
            {
                if (level == CSimdLevel.None) continue;
                CpuArchitecture? of = CEmitter.SimdLevelProcessor(level);
                string? problem = CEmitter.SimdProblem(new CEmitterOptions { SimdLevel = level }, platform);
                bool avx = Has(of) && beforeAvx && level is CSimdLevel.V3 or CSimdLevel.V4;
                Assert.Equal(Has(of) && !avx, problem == null);
                if (avx) Assert.Equal(NoAvx(level), problem);
                if (!Has(of)) Assert.StartsWith($"Option '--simd-level' sets the level of {Kind(of)} processors a program is built for, and platform '{platform.FullName}' ", problem);

                // The level is refused as the level after it has given the vector types their sets as well.
                var applied = new CEmitterOptions { SimdLevel = level };
                applied.ApplySimdLevel();
                Assert.Equal(problem, CEmitter.SimdProblem(applied, platform));

                // "--no-simd" takes the level away before anything looks at it, so there is none to refuse, on any platform.
                var off = new CEmitterOptions { SimdLevel = level, Simd = false };
                off.ApplyNoSimd();
                Assert.Null(CEmitter.SimdProblem(off, platform));
            }
            foreach (CEmitter.SimdVectorType type in CEmitter.SimdVectorTypes)
            {
                // The set "software" asks for nothing, as the level "none" does, also once the level has given every type that set.
                var plain = new CEmitterOptions();
                type.Give(plain, CSimdSet.Software);
                Assert.Null(CEmitter.SimdProblem(plain, platform));
                plain.ApplySimdLevel();
                Assert.Null(CEmitter.SimdProblem(plain, platform));

                foreach (CSimdSet set in CEmitter.SimdSetsOf(type))
                {
                    if (set == CSimdSet.Software) continue;
                    var options = new CEmitterOptions();
                    type.Give(options, set);
                    if (set == CSimdSet.Rvv256) options.SimdExtensions.Add("zvl256b");
                    CpuArchitecture? of = CEmitter.SimdSetProcessor(set);
                    string? problem = CEmitter.SimdProblem(options, platform);
                    bool avx = Has(of) && beforeAvx && options.SimdBuildLevel is CSimdLevel.V3 or CSimdLevel.V4;
                    Assert.Equal(Has(of) && !avx, problem == null);
                    if (avx) Assert.Equal(NoAvx(options.SimdBuildLevel), problem);
                    if (!Has(of)) Assert.StartsWith($"Option '--simd-vector' gives a vector type the SIMD instructions of {Kind(of)} processors, and platform '{platform.FullName}' ", problem);

                    // And the sets of the types, in the same way.
                    options.Simd = false;
                    options.ApplyNoSimd();
                    Assert.Null(CEmitter.SimdProblem(options, platform));
                }

                // A set whose registers are wider than the type is no set for it, on any platform of its processor.
                foreach (CSimdSet set in Enum.GetValues<CSimdSet>().Except(CEmitter.SimdSetsOf(type)))
                {
                    var options = new CEmitterOptions();
                    type.Give(options, set);
                    if (Has(CEmitter.SimdSetProcessor(set))) Assert.StartsWith($"'{type.Key}={CEmitter.SimdSetName(set)}': the registers of ", CEmitter.SimdProblem(options, platform));
                }

                // A level of one processor with a set of another is refused for the one the platform is not for.
                if (x64)
                {
                    var two = new CEmitterOptions { SimdLevel = CSimdLevel.V3 };
                    type.Give(two, CSimdSet.Neon);
                    Assert.StartsWith($"Option '--simd-vector' gives a vector type the SIMD instructions of ARM64 processors, and platform '{platform.FullName}' ", CEmitter.SimdProblem(two, platform));
                }
            }
        }
        Assert.Equal("Option '--simd-level' sets the level of x64 processors a program is built for, and platform 'win-10 arm64' is for another kind of processor. Leave the option out, or build for a platform on x64 (--arch x64).",
            CEmitter.SimdProblem(new CEmitterOptions { SimdLevel = CSimdLevel.V3 }, Platform("win-10 arm64")));
        Assert.Equal("Option '--simd-vector' gives a vector type the SIMD instructions of x64 processors, and platform 'wasm-2.0' is a hosted platform, whose host decides what a program may contain. Leave the option out, or build for a platform on x64 (--arch x64).",
            CEmitter.SimdProblem(new CEmitterOptions { SimdVector256 = CSimdSet.Avx2 }, TestEnvironment.FindPlatform("wasm-2.0")!));
        Assert.Equal("Option '--simd-level' sets the level of ARM64 processors a program is built for, and platform 'win-11 x64' is for another kind of processor. Leave the option out, or build for a platform on ARM64 (--arch arm64).",
            CEmitter.SimdProblem(new CEmitterOptions { SimdLevel = CSimdLevel.ArmV8A }, Platform("win-11 x64")));
        Assert.Equal("Option '--simd-vector' gives a vector type the SIMD instructions of 64-bit RISC-V processors, and platform 'win-11 arm64' is for another kind of processor. Leave the option out, or build for a platform on 64-bit RISC-V (--arch riscv64), which so far is Linux.",
            CEmitter.SimdProblem(new CEmitterOptions { SimdVector = CSimdSet.Rvv256 }, Platform("win-11 arm64")));
        Assert.Equal("Option '--simd-vector' gives a vector type the SIMD instructions of ARM64 processors, and platform 'asmjs' is a hosted platform, whose host decides what a program may contain. Leave the option out, or build for a platform on ARM64 (--arch arm64).",
            CEmitter.SimdProblem(new CEmitterOptions { SimdVector128 = CSimdSet.Neon }, TestEnvironment.FindPlatform("asmjs")!));
        Assert.Null(CEmitter.SimdProblem(new CEmitterOptions { SimdLevel = CSimdLevel.ArmV8A, SimdVector512 = CSimdSet.Software }, Platform("win-11 arm64")));
        Assert.Null(CEmitter.SimdProblem(new CEmitterOptions { SimdLevel = CSimdLevel.Rv64Gcv, SimdVector = CSimdSet.Rvv }, linuxRiscV));
        Assert.Null(CEmitter.SimdProblem(new CEmitterOptions { SimdVector64 = CSimdSet.Neon }, linuxArm64));
    }

    [Fact]
    public void No_compiler_option_names_an_instruction_set_above_the_platform()
    {
        // The options a platform can produce, each with the feature that allows it.
        var allowed = new Dictionary<string, string?>
        {
            ["-msse2"] = CpuFeature.Sse2,
            ["-msse4.1"] = CpuFeature.Sse41,
            ["-mcx16"] = CpuFeature.Cmpxchg16b,
            ["-msahf"] = CpuFeature.LahfSahf,
            ["-mprfchw"] = CpuFeature.PrefetchW,
            ["-march=armv8.1-a"] = CpuFeature.ArmV81Atomics,
            ["-ffp-contract=off"] = null, // names no instruction: it forbids one the processor has
            ["/arch:IA32"] = null // lowers the baseline
        };

        foreach (NativePlatform platform in PlatformCatalog.All.OfType<NativePlatform>().Append(ClassicMacOS9()))
        {
            foreach (CToolchain toolchain in new[] { LinuxGcc, LinuxClang, ClangForMsvc, Msvc })
            {
                foreach (string option in CBuilder.CpuOptions(toolchain, platform))
                {
                    Assert.True(allowed.TryGetValue(option, out string? feature), $"{platform.FullName}, {toolchain.Name}: unexpected option {option}.");
                    if (feature != null) Assert.True(platform.Has(feature), $"{platform.FullName}, {toolchain.Name}: {option} needs '{feature}', which the platform does not guarantee.");
                }
            }
        }
    }

    [Theory]
    [InlineData("win-xp x86", "/SUBSYSTEM:CONSOLE,5.01")]
    [InlineData("win-xp x64", "/SUBSYSTEM:CONSOLE,5.02")]
    [InlineData("win-7 x64", "/SUBSYSTEM:CONSOLE,6.01")]
    [InlineData("win-10 x64", "/SUBSYSTEM:CONSOLE,10.00")]
    [InlineData("win-11 x64", "/SUBSYSTEM:CONSOLE,10.00")]
    public void The_oldest_Windows_becomes_the_subsystem_version(string name, string microsoft)
    {
        CPlatformSettings settings = CPlatformSettings.For(Platform(name));
        Assert.Equal(new[] { microsoft }, CBuilder.SubsystemOptions(Msvc, settings));
        Assert.Equal(new[] { "-Xlinker", microsoft }, CBuilder.SubsystemOptions(ClangForMsvc, settings));

        // Another system has no such version.
        NativePlatform linux = PlatformCatalog.ForHost(OperatingSystemFamily.Linux, new Version(6, 0), CpuArchitecture.X64, 64, Endianness.Little);
        Assert.Empty(CBuilder.SubsystemOptions(ClangForMsvc, CPlatformSettings.For(ClassicMacOS9())));
        Assert.Empty(CBuilder.SubsystemOptions(LinuxGcc, CPlatformSettings.For(linux)));
        Assert.Empty(CBuilder.SubsystemOptions(LinuxClang, CPlatformSettings.For(linux)));
    }

    [Fact]
    public void A_compiler_that_cannot_produce_programs_for_a_platform_says_why()
    {
        CToolchain modern = Toolchain(CCompilerKind.Msvc, "", new Version(10, 0));
        Assert.Null(modern.CannotBuildFor(Platform("win-10 x64")));
        Assert.Null(modern.CannotBuildFor(Platform("win-11 x64")));
        Assert.Null(modern.OlderPlatformNote(Platform("win-10 x64")));
        Assert.Null(modern.OlderPlatformNote(Platform("win-11 x64")));

        // The version of a platform never refuses a newer compiler: the platform is built, and a note says what the libraries
        // are for.
        Platform seven = Platform("win-7 x64");
        Platform xp = Platform("win-xp x64");
        Assert.Null(modern.CannotBuildFor(seven));
        Assert.True(modern.IsNewerThan(seven));
        Assert.Equal(
            "platform 'win-7 x64' is older than the system the libraries of msvc are made for: it is too new. The program is built with it all the same, and may not start on a system that old.",
            modern.OlderPlatformNote(seven));

        CToolchain old = Toolchain(CCompilerKind.Clang, "x86_64-pc-windows-msvc", new Version(6, 1));
        Assert.Null(old.CannotBuildFor(seven));
        Assert.Null(old.CannotBuildFor(Platform("win-11 x64")));
        Assert.Null(old.OlderPlatformNote(seven));
        Assert.False(old.IsNewerThan(seven));
        Assert.Null(old.OlderPlatformNote(ClassicMacOS9()));

        // Another architecture, another operating system: never an attempt.
        Assert.Contains("is set up for x64, the platform is x86", modern.CannotBuildFor(Platform("win-10 x86")));
        Assert.Contains("is set up for x64, the platform is arm64", modern.CannotBuildFor(Platform("win-11 arm64")));
        Assert.Contains("produces programs for Windows, the platform is Mac OS 9, PowerPC", modern.CannotBuildFor(ClassicMacOS9()));

        // Clang is used as it was found.
        Assert.EndsWith("the platform is x86. cs2x cannot select another architecture of a compiler yet.", old.CannotBuildFor(Platform("win-10 x86")));

        // Windows XP: built too, and the note says which compiler is the one for it.
        Assert.Null(modern.CannotBuildFor(xp));
        Assert.StartsWith("platform 'win-xp x64' is older than the system the libraries of msvc are made for: it is too new. ", modern.OlderPlatformNote(xp));
        Assert.Contains(" The compiler for Windows XP is the Windows XP setup of Visual Studio 2017 ", modern.OlderPlatformNote(xp));
    }

    // ---- GCC is not a compiler for Windows ---------------------------------------------------------

    private const string GccRefusal = "GCC is not supported for Windows platforms. The C compilers for a Windows platform are clang and msvc.";

    [Fact]
    public void GCC_is_refused_for_every_Windows_platform_and_for_no_other()
    {
        NativePlatform linux = PlatformCatalog.ForHost(OperatingSystemFamily.Linux, new Version(6, 0), CpuArchitecture.X64, 64, Endianness.Little);
        var windows = PlatformCatalog.All.OfType<NativePlatform>().Where(platform => platform.OperatingSystem == OperatingSystemFamily.Windows).ToList();
        Assert.Equal(13, windows.Count);

        // By its name, before anything is looked up, and whatever the GCC is: one for Windows, one for Linux.
        CToolchain forWindows = Toolchain(CCompilerKind.Gcc, "x86_64-w64-mingw32");
        foreach (NativePlatform platform in windows)
        {
            string message = $"gcc cannot build for platform '{platform.FullName}': {GccRefusal}";
            Assert.Equal(message, CToolchainLocator.NotFor("gcc", platform));
            Assert.Equal(message, CToolchainLocator.NotFor("GCC", platform));
            Assert.Equal(message, forWindows.CannotBuildFor(platform));
            Assert.Equal(message, LinuxGcc.CannotBuildFor(platform));

            Assert.Null(CToolchainLocator.NotFor("clang", platform));
            Assert.Null(CToolchainLocator.NotFor("msvc", platform));
            Assert.Equal(new[] { "clang", "msvc" }, CToolchainLocator.NamesFor(platform));
        }

        // Clang stays as it is.
        Assert.Null(ClangForMsvc.CannotBuildFor(Platform("win-11 x64")));

        // GCC stays the compiler for Linux, and the compiler of Native Client keeps its own name.
        Assert.Null(CToolchainLocator.NotFor("gcc", linux));
        Assert.Null(LinuxGcc.CannotBuildFor(linux));
        Assert.Equal(new[] { "gcc", "clang", "msvc" }, CToolchainLocator.NamesFor(linux));
        foreach (HostedPlatform hosted in PlatformCatalog.All.OfType<HostedPlatform>())
        {
            Assert.Null(CToolchainLocator.NotFor("gcc", hosted));
            Assert.Null(CToolchainLocator.NotFor(CToolchainLocator.HostedName(hosted), hosted));
        }
        Assert.Equal("nacl-gcc", CToolchainLocator.HostedName(Assert.IsType<HostedPlatform>(TestEnvironment.FindPlatform("nacl-37 x64"))));
    }

    [Theory]
    [InlineData("x86_64-w64-mingw32", true)]
    [InlineData("i686-w64-mingw32", true)]
    [InlineData("x86_64-w64-windows-gnu", true)]
    [InlineData("x86_64-pc-cygwin", true)]
    [InlineData("x86_64-pc-msys", true)]
    [InlineData("x86_64-linux-gnu", false)]
    [InlineData("aarch64-linux-gnu", false)]
    [InlineData("x86_64-apple-darwin23", false)]
    [InlineData("x86_64-nacl", false)]
    [InlineData("", false)]
    public void A_GCC_that_produces_Windows_programs_is_known_by_its_target(string triple, bool windows)
    {
        Assert.Equal(windows, CToolchainLocator.ProducesWindowsPrograms(triple));
    }

    [Fact]
    public void No_GCC_is_found_on_a_Windows_machine()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "This machine is not a Windows machine.");

        // Not on PATH, not in an MSYS2 installation, not the one CS2X_GCC names: a GCC here produces Windows programs.
        Assert.DoesNotContain(CToolchainLocator.FindAll(), toolchain => toolchain.Kind == CCompilerKind.Gcc);
        Assert.Null(CToolchainLocator.Find("gcc"));
        Assert.Null(CToolchainLocator.Find("gcc", Platform("win-11 x64")));
        Assert.DoesNotContain(CToolchainLocator.SearchNotes, note => note.Contains("gcc: not found", StringComparison.Ordinal));

        TestEnvironment.CommandLineResult toolchains = TestEnvironment.CommandLine("toolchains");
        Assert.Equal(0, toolchains.ExitCode);
        string output = TestEnvironment.NormalizeNewlines(toolchains.Output);
        Assert.DoesNotContain("\ngcc ", "\n" + output);
        foreach (string line in output.Split('\n').Where(line => line.StartsWith("  win-", StringComparison.Ordinal)))
        {
            Assert.DoesNotContain("gcc", line);
        }
    }

    [Theory]
    [InlineData("win-11 x64", "gcc")]
    [InlineData("win-10 x64", "GCC")]
    [InlineData("win-7 x64", "gcc")]
    [InlineData("win-xp x86", "gcc")]
    [InlineData("win-10 x86", "gcc")]
    [InlineData("win-11 arm64", "gcc")]
    [InlineData(null, "gcc")]
    public void The_command_line_refuses_GCC_for_a_Windows_platform(string? name, string compiler)
    {
        Assert.SkipUnless(name != null || OperatingSystem.IsWindows(), "Without --platform the platform is this machine, which is not a Windows machine.");
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "platforms", "gcc-refused-" + TestEnvironment.PathName(name ?? "host"));
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);

        var arguments = new List<string> { TestEnvironment.ProgramDirectory("Apps/HelloWorld"), "-o", directory, "--quiet", "-c", compiler };
        if (name != null) arguments.AddRange(new[] { "--platform", name });

        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.Equal(3, refused.ExitCode);
        string platform = name ?? PlatformCatalog.Host().FullName;
        Assert.Contains($"cs2x: gcc cannot build for platform '{platform}': {GccRefusal}", refused.Error);
        Assert.DoesNotContain("was not found", refused.Error);

        // The C was written before, as for every compiler that cannot build; nothing was built.
        Assert.True(File.Exists(Path.Combine(directory, "HelloWorld.c")));
        Assert.Empty(Directory.GetFiles(directory, "*.exe", SearchOption.AllDirectories));
    }

    [Fact]
    public void Auto_builds_for_Windows_without_GCC()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "This machine is not a Windows machine.");
        IReadOnlyList<CToolchain> all = CToolchainLocator.FindAllFor(PlatformCatalog.Host());
        Assert.SkipWhen(all.Count == 0, "No C compiler was found on this machine.");

        Assert.DoesNotContain(all, toolchain => toolchain.Kind == CCompilerKind.Gcc);
        Assert.Equal(all.Select(toolchain => toolchain.Name), all.Select(toolchain => toolchain.Name).Where(name => name is "clang" or "msvc"));
    }

    // ---- Clang for Windows is the one of Microsoft ---------------------------------------------------

    [Fact]
    public void Without_CS2X_CLANG_the_Clang_found_on_Windows_is_the_one_of_Visual_Studio()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "This machine is not a Windows machine.");
        Assert.SkipUnless(string.IsNullOrEmpty(Environment.GetEnvironmentVariable("CS2X_CLANG")), "CS2X_CLANG names a Clang, which is used as it is.");
        CToolchain? clang = CToolchainLocator.Find("clang");
        Assert.SkipWhen(clang == null, "C compiler 'clang' was not found on this machine.");

        // The only Clang that is supported and tested: PATH, C:\Program Files\LLVM and MSYS2 are not looked at.
        Assert.Contains(Path.Combine("VC", "Tools", "Llvm"), clang!.CompilerPath, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("windows-msvc", clang.Triple);
        Assert.Equal(OperatingSystemFamily.Windows, clang.OperatingSystem);
    }

    [Fact]
    public void A_Clang_that_CS2X_CLANG_names_is_not_refused_for_its_C_library()
    {
        // Another Clang is the user's own choice, unsupported and untested: nothing is asked about what it uses.
        foreach (string triple in new[] { "x86_64-w64-mingw32", "x86_64-w64-windows-gnu", "x86_64-pc-cygwin", "x86_64-pc-windows-msvc" })
        {
            Assert.Null(Toolchain(CCompilerKind.Clang, triple).CannotBuildFor(Platform("win-11 x64")));
        }
        Assert.Null(CToolchainLocator.NotFor("clang", Platform("win-11 x64")));
    }

    // ---- The generated C -------------------------------------------------------------------------

    private static string Generate(string name, COutputMode mode, out CEmitResult emit)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "platforms", TestEnvironment.PathName(name) + (mode == COutputMode.MultipleFiles ? "-multi" : ""));
        CCompileResult compiled = CCompiler.Compile(
            TestEnvironment.ProgramDirectory("Apps/HelloWorld"), directory, TestEnvironment.WithCollector(new CEmitterOptions { OutputMode = mode, Platform = Platform(name) }));
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        emit = compiled.Emit!;
        string file = mode == COutputMode.MultipleFiles
            ? Assert.Single(emit.HeaderFiles, path => !Path.GetFileName(path).StartsWith("cs2x_", StringComparison.Ordinal))
            : Assert.Single(emit.SourceFiles);
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(file));
    }

    [Theory]
    [InlineData("win-7 x64", "Windows 7, x64", "0x0601", "0x06010000")]
    [InlineData("win-10 x64", "Windows 10, x64", "0x0A00", "0x0A000000")]
    [InlineData("win-11 x64", "Windows 11, x64", "0x0A00", "0x0A00000B")]
    [InlineData("win-10 x86", "Windows 10, x86", "0x0A00", "0x0A000000")]
    public void The_generated_C_names_its_platform_and_the_oldest_Windows(string name, string description, string windows, string ntddi)
    {
        foreach (COutputMode mode in new[] { COutputMode.SingleFile, COutputMode.MultipleFiles })
        {
            string text = Generate(name, mode, out CEmitResult emit);
            Assert.Equal(name, emit.PlatformSettings.Platform.FullName);
            Assert.Contains($" * Platform: {name} ({description}). This is C89; a compiler in C11 mode or later also gets what cs2x_runtime.h has for it.\n", text);
            Assert.Contains($"#ifndef _WIN32_WINNT\n#define _WIN32_WINNT {windows}\n#endif\n", text);
            Assert.Contains($"#ifndef WINVER\n#define WINVER {windows}\n#endif\n", text);
            Assert.Contains($"#ifndef NTDDI_VERSION\n#define NTDDI_VERSION {ntddi}\n#endif\n", text);

            // They come before the first #include: the Windows headers read them.
            Assert.True(text.IndexOf("#define NTDDI_VERSION", StringComparison.Ordinal) < text.IndexOf("#include", StringComparison.Ordinal));

            // The platform adds nothing to the symbols of the build-wide options.
            Assert.Equal(TestEnvironment.CollectorDefines, emit.Defines);
        }
    }

    [Theory]
    [InlineData("win-xp x86", "Windows XP, x86", "0x0501", "0x05010000")]
    [InlineData("win-xp x64", "Windows XP Professional x64 Edition, x64", "0x0502", "0x05020000")]
    public void The_generated_C_for_Windows_XP_says_it_is_C89(string name, string description, string windows, string ntddi)
    {
        string text = Generate(name, COutputMode.SingleFile, out CEmitResult emit);
        Assert.Equal(CStandard.C89, emit.PlatformSettings.Standard);
        Assert.Contains($" * Platform: {name} ({description}). This is C89.\n", text);
        Assert.Contains($"#ifndef _WIN32_WINNT\n#define _WIN32_WINNT {windows}\n#endif\n", text);
        Assert.Contains($"#ifndef NTDDI_VERSION\n#define NTDDI_VERSION {ntddi}\n#endif\n", text);
    }

    [Fact]
    public void Every_program_checks_the_processor_it_starts_on_first_thing()
    {
        // A CS2X program runs only on the kind of processor it was built for: it asks the system, before anything else.
        foreach (NativePlatform platform in PlatformCatalog.All.OfType<NativePlatform>())
        {
            // A platform with a system or a processor the runtime cannot ask about yet needs its part of cs2x_runtime.c.
            Assert.True(CPlatformSettings.For(platform).ChecksProcessorAtStart, platform.FullName);
            string text = Generate(platform.FullName, COutputMode.SingleFile, out _);
            Assert.Contains("    volatile double zero = 0.0;\n#if defined(CS2X_PROCESSOR)\n    cs2x_require_own_processor();\n#endif\n#if defined(CS2X_REQUIRE_SVE_WIDTH)\n    cs2x_require_sve_width();\n#endif\n#if defined(CS2X_REQUIRE_RVV_WIDTH)\n    cs2x_require_rvv_width();\n#endif\n    cs2x_gc_init();\n", text);
            // A program calls what the Windows of its platform has: IsWow64Process2 by its name where the platform is Windows 11, and
            // GetNativeSystemInfo, which every Windows from XP on has, by its name everywhere. The one function a program still
            // looks up when it runs is IsWow64Process2 in a program for an older Windows, which has to see an ARM64 machine.
            Assert.Contains("#if CS2X_WINDOWS_11\n    if (IsWow64Process2(GetCurrentProcess(), &process_machine, &native_machine)) return native_machine;\n#else\n", text);
            Assert.Contains("GetProcAddress(kernel, \"IsWow64Process2\")", text);
            Assert.DoesNotContain("GetProcAddress(kernel, \"GetNativeSystemInfo\")", text);
            Assert.Contains("    GetNativeSystemInfo(&info);\n", text);
            Assert.Equal(2, text.Split("GetProcAddress(kernel").Length);
            Assert.Contains("    exit(" + CPlatformSettings.WrongSystemExitCode + ");\n", text);
        }

        // What it says, for a program of each processor on a machine of each other.
        string runtime = Generate("win-11 x64", COutputMode.SingleFile, out _);
        Assert.Contains("#define CS2X_PROCESSOR 0x014c\n#define CS2X_PROCESSOR_NAME \"x86\"\n", runtime);
        Assert.Contains("#define CS2X_PROCESSOR 0x8664\n#define CS2X_PROCESSOR_NAME \"x64\"\n", runtime);
        Assert.Contains("#define CS2X_PROCESSOR 0xaa64\n#define CS2X_PROCESSOR_NAME \"ARM64\"\n", runtime);
        string said = TestEnvironment.WrongProcessorMessage(CpuArchitecture.X64, CpuArchitecture.Arm64);
        Assert.Equal(
            "CS2X: this program was built for x64 processors and this machine has an ARM64 processor. A CS2X program runs only on the kind of processor it was built for. " +
            "Build it for this machine (cs2x --arch), or run it on a machine with x64 processors.\n", said);
        Assert.Contains("\"CS2X: this program was built for \" CS2X_PROCESSOR_NAME \" processors and this machine has \"", runtime);
        Assert.Contains("\"an x86\" : machine == 0x8664 ? \"an x64\" : machine == 0xaa64 ? \"an ARM64\" : machine == 0x5064 ? \"a 64-bit RISC-V\" : \"another kind of\"", runtime);
        Assert.Contains("\" processor. A CS2X program runs only on the kind of processor it was built for. Build it for this machine (cs2x --arch), or run it on a machine with \" CS2X_PROCESSOR_NAME \" processors.\\n\"", runtime);

        // A Linux program asks with uname, and also ends on a system that says it is not Linux (LinuxStartTests runs one).
        NativePlatform linux = PlatformCatalog.ForHost(OperatingSystemFamily.Linux, new Version(6, 1), CpuArchitecture.X64, 64, Endianness.Little);
        Assert.True(CPlatformSettings.For(linux).ChecksProcessorAtStart);
        Assert.Contains("#elif defined(CS2X_LINUX)\n", runtime);
        Assert.Contains("    if (uname(&said) != 0) return CS2X_PROCESSOR;\n", runtime);

        // Linux on 64-bit RISC-V: such a machine is linux-standard-6 riscv64, and its programs have the check too.
        NativePlatform riscv = PlatformCatalog.ForHost(OperatingSystemFamily.Linux, new Version(6, 6), CpuArchitecture.RiscV64, 64, Endianness.Little);
        Assert.Same(TestEnvironment.FindPlatform("linux-standard-6 riscv64"), riscv);
        Assert.True(CPlatformSettings.For(riscv).ChecksProcessorAtStart);
        Assert.Contains("#elif defined(__riscv) && defined(__riscv_xlen) && __riscv_xlen == 64\n#define CS2X_PROCESSOR 0x5064\n#define CS2X_PROCESSOR_NAME \"64-bit RISC-V\"\n", runtime);
        Assert.Contains("    if (strcmp(machine, \"riscv64\") == 0) return 0x5064;\n", runtime);
        Assert.Equal(
            "CS2X: this program was built for x64 processors and this machine has a 64-bit RISC-V processor. A CS2X program runs only on the kind of processor it was built for. " +
            "Build it for this machine (cs2x --arch), or run it on a machine with x64 processors.\n", TestEnvironment.WrongProcessorMessage(CpuArchitecture.X64, CpuArchitecture.RiscV64));
        Assert.False(CPlatformSettings.For(PlatformCatalog.ForHost(OperatingSystemFamily.Linux, new Version(6, 6), CpuArchitecture.Other, 64, Endianness.Little)).ChecksProcessorAtStart);
        Assert.Contains("#define CS2X_SYSTEM \"Linux\"\n#define CS2X_SYSTEM_SAYS \"Linux\"\n", runtime);
        Assert.Contains("    if (strcmp(said.sysname, CS2X_SYSTEM_SAYS) != 0)\n", runtime);
        Assert.Contains("\"CS2X: this program was built for \" CS2X_SYSTEM \" and this system is \"", runtime);
        Assert.Contains("\". A CS2X program runs only on the system it was built for. Build it for this system (cs2x --platform), or run it on \" CS2X_SYSTEM \".\\n\"", runtime);

        // A macOS program asks the same way, and ends on a system that says it is not macOS ("Darwin"). On a Mac with an ARM64
        // processor macOS can translate an x64 program (Rosetta); the program asks whether it is being translated (MacStartTests runs both).
        foreach (string name in new[] { "macos-11 x64", "macos-11 arm64" })
        {
            Assert.True(CPlatformSettings.For(Platform(name)).ChecksProcessorAtStart, name);
        }
        Assert.Contains("#elif defined(CS2X_MACOS)\n", runtime);
        Assert.Contains("#define CS2X_SYSTEM \"macOS\"\n#define CS2X_SYSTEM_SAYS \"Darwin\"\n", runtime);
        Assert.Contains("        if (sysctlbyname(\"sysctl.proc_translated\", &translated, &size, NULL, 0) == 0 && translated == 1) return 0xaa64;\n", runtime);
        Assert.Contains("    if (strncmp(machine, \"arm64\", 5) == 0) return 0xaa64;\n", runtime);
    }    [Fact]
    public void Windows_10_and_Windows_11_generate_the_same_C_except_for_two_lines()
    {
        string[] ten = Generate("win-10 x64", COutputMode.SingleFile, out _).Split('\n');
        string[] eleven = Generate("win-11 x64", COutputMode.SingleFile, out _).Split('\n');
        Assert.Equal(ten.Length, eleven.Length);

        var different = new List<string>();
        for (int i = 0; i < ten.Length; i++)
        {
            if (ten[i] != eleven[i]) different.Add(ten[i] + " | " + eleven[i]);
        }

        Assert.Equal(
            new[]
            {
                " * Platform: win-10 x64 (Windows 10, x64). This is C89; a compiler in C11 mode or later also gets what cs2x_runtime.h has for it."
                    + " | " + " * Platform: win-11 x64 (Windows 11, x64). This is C89; a compiler in C11 mode or later also gets what cs2x_runtime.h has for it.",
                "#define NTDDI_VERSION 0x0A000000 | #define NTDDI_VERSION 0x0A00000B"
            },
            different);
    }

    [Fact]
    public void A_legacy_platform_generates_C_that_says_it_is_C89_and_has_no_Windows_macros()
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "platforms", "classic_mac-os9");
        CCompileResult compiled = CCompiler.Compile(
            TestEnvironment.ProgramDirectory("Apps/HelloWorld"), directory, TestEnvironment.WithCollector(new CEmitterOptions { Platform = ClassicMacOS9() }));
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        Assert.Equal(CStandard.C89, compiled.Emit!.PlatformSettings.Standard);

        string text = TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(compiled.Emit.SourceFiles)));
        Assert.Contains(" * Platform: classic_mac-os9 (Mac OS 9, PowerPC). This is C89.\n", text);
        Assert.DoesNotContain("#define _WIN32_WINNT", text);
        Assert.DoesNotContain("#define NTDDI_VERSION", text);

        // No compiler on this machine produces programs for it, and none is tried.
        foreach (CToolchain toolchain in CToolchainLocator.FindAll())
        {
            CBuildResult built = CBuilder.Build(compiled.Emit, toolchain);
            Assert.False(built.Success);
            Assert.StartsWith($"{toolchain.Name} cannot build for platform 'classic_mac-os9': ", built.Log);
        }
    }

    // ---- The command line -------------------------------------------------------------------------

    [Theory]
    [InlineData("--platform", "win-9", "cs2x: unknown platform 'win-9'. The platforms are: win-xp, win-vista, win-7, win-8, win-10, win-11, linux-standard-6, linux-standard-7, linux-embedded-6, linux-embedded-7, macos-11, macos-12, macos-13, macos-14, macos-15, macos-26, macos-27, wasm-2.0, asmjs, nacl-37, pnacl-37, es6, roku-11.5, roku-9.4, roku-7.1. Run 'cs2x platforms' for what each one is.")]
    [InlineData("--platform", "classic_mac-os9", "cs2x: unknown platform 'classic_mac-os9'.")]
    [InlineData("--platform", "win-11-x64", "cs2x: unknown platform 'win-11-x64'.")]
    [InlineData("--platform", "win-8.1", "cs2x: unknown platform 'win-8.1'.")]
    [InlineData("--platform", "linux-standard", "cs2x: unknown platform 'linux-standard'.")]
    [InlineData("--platform", "linux-standard-5", "cs2x: unknown platform 'linux-standard-5'.")]
    [InlineData("--platform", "macos-16", "cs2x: unknown platform 'macos-16'.")]
    [InlineData("--platform", "roku-7.0", "cs2x: unknown platform 'roku-7.0'.")]
    [InlineData("--platform", null, "cs2x: option '--platform' needs a value.")]
    [InlineData("--platform-win-11", null, "cs2x: unknown option '--platform-win-11'.")]
    [InlineData("--win-11", null, "cs2x: unknown option '--win-11'.")]
    public void The_command_line_rejects_a_platform_it_does_not_know(string option, string? value, string message)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "platforms", "rejected-" + (value ?? option.TrimStart('-')));
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);

        var arguments = new List<string> { TestEnvironment.ProgramDirectory("Apps/HelloWorld"), "-o", directory, option };
        if (value != null) arguments.Add(value);

        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.Equal(2, refused.ExitCode);
        Assert.Contains(message, refused.Error);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    [Theory]
    [InlineData("win-xp x86")]
    [InlineData("win-xp x64")]
    [InlineData("win-7 x64")]
    [InlineData("win-10 x64")]
    [InlineData("win-11 x64")]
    [InlineData("win-10 arm64")]
    public void The_command_line_generates_C_for_the_platform_it_is_given(string name)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "platforms", "cli-" + TestEnvironment.PathName(name));
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);

        Assert.Equal(0, TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory("Apps/HelloWorld"), "-o", directory, "--output-type", "exe-source", "--platform", name, "--quiet").ExitCode);

        string text = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "HelloWorld.c")));
        Assert.Contains($" * Platform: {TestEnvironment.FindPlatform(name)!.FullName} (", text);
    }
}

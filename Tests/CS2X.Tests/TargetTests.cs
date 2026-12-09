using CS2X.Core.Targets;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of platform targets (AGENTS.md, "Platform Targets") that need no C compiler: the target
/// model and catalog of CS2X.Core, what the C emitter decides for a target (CTargetSettings), the
/// compiler options CBuilder derives from that, and the generated C. TargetBuildTests builds and
/// runs programs for the targets.
///
/// The profile tests state each fact of the catalog a second time on purpose: a profile is a
/// claim about what a platform guarantees, taken from its documentation, and a change to one
/// should have to be made twice.
/// </summary>
public sealed class TargetTests
{
    private static readonly string[] Windows10X64 = { "sse2", "cmpxchg16b", "lahf-sahf", "prefetchw" };
    private static readonly string[] Windows11X64 = { "sse2", "sse4.1", "cmpxchg16b", "lahf-sahf", "prefetchw" };

    /// <summary>A target of a kind that has no emitter: the future example of AGENTS.md. It is not in the catalog.</summary>
    internal static Target Hlsl50() => new("hlsl", "5.0", TargetKind.ShaderLanguage, "HLSL 5.0");

    /// <summary>A legacy platform as a later profile would describe it: the other future example of AGENTS.md.</summary>
    internal static NativePlatformTarget ClassicMacOS9() => new(
        "classic_mac", "os9", null, "Mac OS 9, PowerPC",
        OperatingSystemFamily.ClassicMacOS, new Version(9, 0), CpuArchitecture.PowerPC, 32, Endianness.Big,
        Array.Empty<string>(), ExecutableFormat.Pef);

    private static NativePlatformTarget Platform(string name)
    {
        return Assert.IsType<NativePlatformTarget>(TargetCatalog.Find(name));
    }

    private static CToolchain Toolchain(CCompilerKind kind, string triple, Version? minimum = null)
    {
        return new CToolchain(kind, kind.ToString().ToLowerInvariant(), "test", null)
        {
            Target = triple,
            OperatingSystem = OperatingSystemFamily.Windows,
            Architecture = CpuArchitecture.X64,
            MinimumOperatingSystemVersion = minimum,
            MinimumOperatingSystemReason = "it is too new."
        };
    }

    private static CToolchain MinGW => Toolchain(CCompilerKind.Gcc, "x86_64-w64-mingw32");
    private static CToolchain ClangForMsvc => Toolchain(CCompilerKind.Clang, "x86_64-pc-windows-msvc");
    private static CToolchain Msvc => Toolchain(CCompilerKind.Msvc, "");

    // ---- The model and the catalog (CS2X.Core) ---------------------------------------------------

    [Fact]
    public void The_catalog_has_the_Windows_profiles_and_nothing_else()
    {
        Assert.Equal(
            new[] { "win-xp", "win-xp-x64", "win-7", "win-7-x86", "win-10", "win-10-x86", "win-10-arm64", "win-11", "win-11-arm64" },
            TargetCatalog.Names);

        foreach (Target target in TargetCatalog.All)
        {
            NativePlatformTarget platform = Assert.IsType<NativePlatformTarget>(target);
            Assert.Equal(TargetKind.NativePlatform, platform.Kind);
            Assert.Equal("win", platform.Family);
            Assert.Equal(OperatingSystemFamily.Windows, platform.OperatingSystem);
            Assert.Equal(Endianness.Little, platform.Endianness);
            Assert.Equal(ExecutableFormat.PE, platform.ExecutableFormat);
            Assert.Equal(platform.Architecture == CpuArchitecture.X86 ? 32 : 64, platform.PointerBits);
            Assert.NotEmpty(platform.Sources);
            Assert.Same(target, TargetCatalog.Find(target.Name));
        }
    }

    [Theory]
    [InlineData("win-11", "win-11")]
    [InlineData("WIN-11", "win-11")]
    [InlineData("win-11-x64", "win-11")]
    [InlineData("win-10-x64", "win-10")]
    [InlineData("win-10-x86", "win-10-x86")]
    [InlineData("win-7-X86", "win-7-x86")]
    [InlineData("win-xp", "win-xp")]
    [InlineData("win-xp-x86", "win-xp")] // Windows XP is 32-bit unless said otherwise
    [InlineData("Win-XP-x64", "win-xp-x64")]
    public void A_target_is_found_by_name(string given, string name)
    {
        Assert.Equal(name, TargetCatalog.Find(given)?.Name);
    }

    [Theory]
    [InlineData("win-11-x86")] // Windows 11 has no 32-bit edition
    [InlineData("win-7-arm64")]
    [InlineData("win-xp-arm64")]
    [InlineData("win-vista")]
    [InlineData("win-8")]
    [InlineData("win")]
    [InlineData("11")]
    [InlineData("")]
    [InlineData("classic_mac-os9")] // a future example, not a profile yet
    [InlineData("hlsl-5.0")] // a future example, not a profile yet
    public void A_name_that_is_not_a_profile_is_not_found(string name)
    {
        Assert.Null(TargetCatalog.Find(name));
    }

    [Theory]
    [InlineData("win-xp", "5.1.2600", CpuArchitecture.X86, new string[0])] // a Pentium at 233 MHz: not even SSE
    [InlineData("win-xp-x64", "5.2.3790", CpuArchitecture.X64, new string[0])]
    [InlineData("win-7", "6.1.0", CpuArchitecture.X64, new string[0])]
    [InlineData("win-7-x86", "6.1.0", CpuArchitecture.X86, new string[0])]
    [InlineData("win-10", "10.0.10240", CpuArchitecture.X64, new[] { "sse2", "cmpxchg16b", "lahf-sahf", "prefetchw" })]
    [InlineData("win-10-x86", "10.0.10240", CpuArchitecture.X86, new[] { "sse2" })]
    [InlineData("win-10-arm64", "10.0.10240", CpuArchitecture.Arm64, new string[0])]
    [InlineData("win-11", "10.0.22000", CpuArchitecture.X64, new[] { "sse2", "sse4.1", "cmpxchg16b", "lahf-sahf", "prefetchw" })]
    [InlineData("win-11-arm64", "10.0.22000", CpuArchitecture.Arm64, new[] { "armv8.1-atomics" })]
    public void A_profile_states_what_its_documentation_states(string name, string version, CpuArchitecture architecture, string[] cpuFeatures)
    {
        NativePlatformTarget platform = Platform(name);
        Assert.Equal(Version.Parse(version), platform.OperatingSystemVersion);
        Assert.Equal(architecture, platform.Architecture);

        // Exactly these: a feature more would raise the baseline above what the platform guarantees.
        Assert.Equal(cpuFeatures, platform.CpuFeatures);
    }

    [Fact]
    public void Windows_10_and_Windows_11_differ_in_SSE4_1_the_build_number_and_the_architectures()
    {
        NativePlatformTarget ten = Platform("win-10");
        NativePlatformTarget eleven = Platform("win-11");

        Assert.Equal(new[] { "sse4.1" }, eleven.CpuFeatures.Except(ten.CpuFeatures));
        Assert.Empty(ten.CpuFeatures.Except(eleven.CpuFeatures));
        Assert.Equal(ten.OperatingSystemVersion.Major, eleven.OperatingSystemVersion.Major);
        Assert.Equal(ten.OperatingSystemVersion.Minor, eleven.OperatingSystemVersion.Minor);
        Assert.Equal(ten.PointerBits, eleven.PointerBits);

        // The 32-bit x86 edition ended with Windows 10.
        Assert.NotNull(TargetCatalog.Find("win-10-x86"));
        Assert.Null(TargetCatalog.Find("win-11-x86"));
    }

    [Theory]
    [InlineData("10.0.26300", CpuArchitecture.X64, "win-11")]
    [InlineData("10.0.22000", CpuArchitecture.X64, "win-11")]
    [InlineData("10.0.21999", CpuArchitecture.X64, "win-10")]
    [InlineData("10.0.19045", CpuArchitecture.X64, "win-10")]
    [InlineData("10.0.10240", CpuArchitecture.X64, "win-10")]
    [InlineData("6.3.9600", CpuArchitecture.X64, "win-7")]
    [InlineData("6.2.9200", CpuArchitecture.X64, "win-7")]
    [InlineData("6.1.7601", CpuArchitecture.X64, "win-7")]
    [InlineData("10.0.19045", CpuArchitecture.X86, "win-10-x86")]
    [InlineData("10.0.26100", CpuArchitecture.X86, "win-10-x86")] // an x86 system reporting a Windows 11 build: there is no such profile
    [InlineData("6.1.7601", CpuArchitecture.X86, "win-7-x86")]
    [InlineData("6.0.6002", CpuArchitecture.X86, "win-xp")] // Windows Vista has no profile of its own
    [InlineData("6.0.6002", CpuArchitecture.X64, "win-xp-x64")]
    [InlineData("5.2.3790", CpuArchitecture.X64, "win-xp-x64")]
    [InlineData("5.2.3790", CpuArchitecture.X86, "win-xp")] // Windows Server 2003, 32-bit
    [InlineData("5.1.2600", CpuArchitecture.X86, "win-xp")]
    [InlineData("10.0.22631", CpuArchitecture.Arm64, "win-11-arm64")]
    [InlineData("10.0.19045", CpuArchitecture.Arm64, "win-10-arm64")]
    public void A_Windows_host_maps_to_the_newest_profile_that_is_not_newer_than_it(string version, CpuArchitecture architecture, string name)
    {
        NativePlatformTarget host = TargetCatalog.ForHost(
            OperatingSystemFamily.Windows, Version.Parse(version), architecture, architecture == CpuArchitecture.X86 ? 32 : 64, Endianness.Little);
        Assert.Same(TargetCatalog.Find(name), host);
    }

    [Fact]
    public void A_host_without_a_profile_describes_itself_and_claims_no_CPU_features()
    {
        NativePlatformTarget windows2000 = TargetCatalog.ForHost(OperatingSystemFamily.Windows, new Version(5, 0, 2195), CpuArchitecture.X86, 32, Endianness.Little);
        Assert.Equal("win-5.0-x86", windows2000.Name);
        Assert.Empty(windows2000.CpuFeatures);
        Assert.Null(TargetCatalog.Find(windows2000.Name));

        NativePlatformTarget linux = TargetCatalog.ForHost(OperatingSystemFamily.Linux, new Version(6, 8), CpuArchitecture.Arm64, 64, Endianness.Little);
        Assert.Equal("linux-6.8-arm64", linux.Name);
        Assert.Equal(OperatingSystemFamily.Linux, linux.OperatingSystem);
        Assert.Equal(ExecutableFormat.Elf, linux.ExecutableFormat);
        Assert.Empty(linux.CpuFeatures);
    }

    [Fact]
    public void Without_a_target_the_host_is_the_target()
    {
        NativePlatformTarget host = TargetCatalog.Host();
        Assert.Equal(IntPtr.Size * 8, host.PointerBits);
        Assert.Equal(BitConverter.IsLittleEndian ? Endianness.Little : Endianness.Big, host.Endianness);
        if (OperatingSystem.IsWindows()) Assert.Same(TargetCatalog.Find(host.Name), host);

        Assert.Null(new CEmitterOptions().Target);
        CCompileResult compiled = TestEnvironment.Transpile("Apps/HelloWorld", COutputMode.SingleFile, BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        Assert.Equal(host.Name, compiled.Emit!.Target.Platform.Name);
    }

    [Fact]
    public void A_target_name_is_family_version_and_maybe_a_variant()
    {
        Assert.Equal("hlsl-5.0", Hlsl50().Name);
        Assert.Equal("shader language", Hlsl50().KindName);
        Assert.Equal("classic_mac-os9", ClassicMacOS9().Name);
        Assert.Equal("native platform", ClassicMacOS9().KindName);
        Assert.Equal("win-10-x86", Platform("win-10-x86").Name);
        Assert.Equal("x86", Platform("win-10-x86").Variant);
        Assert.Null(Platform("win-10").Variant);

        // "-" separates the parts, so no part may contain it.
        Assert.Throws<ArgumentException>(() => new Target("classic-mac", "os9", TargetKind.NativePlatform, ""));
        Assert.Throws<ArgumentException>(() => new Target("win", "10-x86", TargetKind.NativePlatform, ""));
        Assert.Throws<ArgumentException>(() => new Target("win", "", TargetKind.NativePlatform, ""));
    }

    // ---- Emitters and targets --------------------------------------------------------------------

    [Fact]
    public void The_C_emitter_supports_native_platforms_and_nothing_else()
    {
        foreach (Target target in TargetCatalog.All) Assert.True(CTargetSettings.Emitter.Supports(target));
        Assert.True(CTargetSettings.Emitter.Supports(ClassicMacOS9()));
        Assert.False(CTargetSettings.Emitter.Supports(Hlsl50()));
    }

    [Fact]
    public void A_target_no_emitter_supports_is_rejected_with_a_message_that_names_it()
    {
        // The emitters of the cs2x command line itself.
        Assert.Same(CTargetSettings.Emitter, EmitterInfo.Select(CS2X.CLI.Program.Emitters, Platform("win-11"), out string? none));
        Assert.Null(none);

        Assert.Null(EmitterInfo.Select(CS2X.CLI.Program.Emitters, Hlsl50(), out string? error));
        Assert.Equal(
            "No emitter supports target 'hlsl-5.0' (shader language). Available: the C emitter, for native platforms (an operating system on a CPU).",
            error);
    }

    [Fact]
    public void The_C_emitter_rejects_a_target_of_another_kind_before_it_writes_anything()
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "targets", "unsupported-kind");
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);

        CCompileResult compiled = CCompiler.Compile(
            TestEnvironment.ProgramDirectory("Apps/HelloWorld"), directory, new CEmitterOptions { Target = Hlsl50() });

        Assert.False(compiled.Success);
        Assert.Null(compiled.Emit);
        CS2X.Core.CompilerDiagnostic diagnostic = Assert.Single(compiled.Diagnostics);
        Assert.True(diagnostic.IsError);
        Assert.Contains(CCompiler.TargetErrorId, diagnostic.ToString());
        Assert.Contains("Target 'hlsl-5.0' is a shader language. The C emitter supports native platforms", diagnostic.ToString());
        Assert.False(Directory.Exists(directory), "A rejected target must not write anything.");

        Assert.Throws<CEmitException>(() => CTargetSettings.For(Hlsl50()));
    }

    // ---- What the C emitter decides for a target -------------------------------------------------

    [Theory]
    [InlineData("win-7", "_WIN32_WINNT=0x0601", "WINVER=0x0601", "NTDDI_VERSION=0x06010000", "6.1")]
    [InlineData("win-7-x86", "_WIN32_WINNT=0x0601", "WINVER=0x0601", "NTDDI_VERSION=0x06010000", "6.1")]
    [InlineData("win-10", "_WIN32_WINNT=0x0A00", "WINVER=0x0A00", "NTDDI_VERSION=0x0A000000", "10.0")]
    [InlineData("win-10-x86", "_WIN32_WINNT=0x0A00", "WINVER=0x0A00", "NTDDI_VERSION=0x0A000000", "10.0")]
    [InlineData("win-10-arm64", "_WIN32_WINNT=0x0A00", "WINVER=0x0A00", "NTDDI_VERSION=0x0A000000", "10.0")]
    [InlineData("win-11", "_WIN32_WINNT=0x0A00", "WINVER=0x0A00", "NTDDI_VERSION=0x0A00000B", "10.0")]
    [InlineData("win-11-arm64", "_WIN32_WINNT=0x0A00", "WINVER=0x0A00", "NTDDI_VERSION=0x0A00000B", "10.0")]
    public void A_Windows_target_selects_C11_and_names_the_oldest_Windows(string name, string windows, string winver, string ntddi, string subsystem)
    {
        CTargetSettings settings = CTargetSettings.For(Platform(name));
        Assert.Equal(CStandard.C11, settings.Standard);
        Assert.Equal(new[] { windows, winver, ntddi }, settings.Defines);
        Assert.Equal(Version.Parse(subsystem), settings.SubsystemVersion);
        Assert.Equal(63, settings.SignificantIdentifierLength);
    }

    [Theory]
    [InlineData("win-xp", "_WIN32_WINNT=0x0501", "WINVER=0x0501", "NTDDI_VERSION=0x05010000", "5.1")]
    [InlineData("win-xp-x64", "_WIN32_WINNT=0x0502", "WINVER=0x0502", "NTDDI_VERSION=0x05020000", "5.2")]
    public void Windows_XP_is_a_legacy_target_pinned_to_C89_that_names_the_oldest_Windows(string name, string windows, string winver, string ntddi, string subsystem)
    {
        // Its compiler (Visual Studio 2017) has no C11 mode; C89 is what every compiler for it has.
        CTargetSettings settings = CTargetSettings.For(Platform(name));
        Assert.Equal(CStandard.C89, settings.Standard);
        Assert.Equal(new[] { windows, winver, ntddi }, settings.Defines);
        Assert.Equal(Version.Parse(subsystem), settings.SubsystemVersion);
        Assert.Equal(31, settings.SignificantIdentifierLength);
    }

    [Fact]
    public void A_legacy_platform_is_pinned_to_C89_without_a_rule_of_its_own()
    {
        CTargetSettings settings = CTargetSettings.For(ClassicMacOS9());
        Assert.Equal(CStandard.C89, settings.Standard);
        Assert.Empty(settings.Defines);
        Assert.Null(settings.SubsystemVersion);
        Assert.Equal(31, settings.SignificantIdentifierLength);

        // The same holds for any platform the C emitter has no entry for.
        var unknown = new NativePlatformTarget(
            "some_os", "1", null, "An unknown system", OperatingSystemFamily.Other, new Version(1, 0),
            CpuArchitecture.Other, 32, Endianness.Big, Array.Empty<string>(), ExecutableFormat.Other);
        Assert.Equal(CStandard.C89, CTargetSettings.For(unknown).Standard);

        // And for a Windows older than every profile.
        NativePlatformTarget windows2000 = TargetCatalog.ForHost(OperatingSystemFamily.Windows, new Version(5, 0, 2195), CpuArchitecture.X86, 32, Endianness.Little);
        Assert.Equal(CStandard.C89, CTargetSettings.For(windows2000).Standard);
    }

    [Fact]
    public void Windows_targets_set_the_least_allocation_between_collections_and_other_platforms_keep_the_collectors_rule()
    {
        foreach (Target target in TargetCatalog.All.Where(target => target is NativePlatformTarget { OperatingSystem: OperatingSystemFamily.Windows }))
        {
            Assert.Equal(1024 * 1024, CTargetSettings.For(target).CollectorMinimumAllocation);
        }
        Assert.Equal(1024 * 1024, CTargetSettings.For(Platform("win-xp")).CollectorMinimumAllocation);
        Assert.Equal(1024 * 1024, CTargetSettings.For(Platform("win-11")).CollectorMinimumAllocation);

        // A small or unknown platform must not pay a megabyte it may not have.
        Assert.Null(CTargetSettings.For(ClassicMacOS9()).CollectorMinimumAllocation);
        NativePlatformTarget linux = TargetCatalog.ForHost(OperatingSystemFamily.Linux, new Version(6, 0), CpuArchitecture.X64, 64, Endianness.Little);
        Assert.Null(CTargetSettings.For(linux).CollectorMinimumAllocation);
    }

    // ---- The compiler options of a target --------------------------------------------------------

    [Fact]
    public void The_C_standard_becomes_the_option_of_each_compiler()
    {
        Assert.Equal(new[] { "-std=c89", "-pedantic-errors" }, CBuilder.StandardOptions(MinGW, CStandard.C89));
        Assert.Equal(new[] { "-std=c99", "-pedantic-errors" }, CBuilder.StandardOptions(MinGW, CStandard.C99));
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
    [InlineData("win-xp", "")]
    [InlineData("win-xp-x64", "")]
    [InlineData("win-7", "")]
    [InlineData("win-7-x86", "")]
    [InlineData("win-10", "-mcx16 -msahf -mprfchw")]
    [InlineData("win-10-x86", "-msse2")]
    [InlineData("win-10-arm64", "")]
    [InlineData("win-11", "-msse4.1 -mcx16 -msahf -mprfchw")]
    [InlineData("win-11-arm64", "-march=armv8.1-a")]
    public void GCC_and_Clang_get_the_CPU_features_of_the_target_and_no_others(string name, string options)
    {
        NativePlatformTarget platform = Platform(name);
        Assert.Equal(options, string.Join(" ", CBuilder.CpuOptions(MinGW, platform)));
        Assert.Equal(options, string.Join(" ", CBuilder.CpuOptions(ClangForMsvc, platform)));
    }

    [Theory]
    [InlineData("win-xp", "/arch:IA32")] // Windows XP runs on a Pentium; MSVC assumes SSE2 on x86 by default
    [InlineData("win-xp-x64", "")]
    [InlineData("win-7", "")]
    [InlineData("win-7-x86", "/arch:IA32")] // Windows 7 does not require SSE2, and MSVC assumes it on x86 by default
    [InlineData("win-10", "")]
    [InlineData("win-10-x86", "")]
    [InlineData("win-10-arm64", "")]
    [InlineData("win-11", "")] // SSE4.1 is below the first /arch level of x64 above the default, which is SSE4.2
    [InlineData("win-11-arm64", "")]
    public void MSVC_has_no_option_for_most_of_them(string name, string options)
    {
        Assert.Equal(options, string.Join(" ", CBuilder.CpuOptions(Msvc, Platform(name))));
    }

    [Fact]
    public void No_compiler_option_names_an_instruction_set_above_the_target()
    {
        // The options a target can produce, each with the feature that allows it.
        var allowed = new Dictionary<string, string?>
        {
            ["-msse2"] = CpuFeature.Sse2,
            ["-msse4.1"] = CpuFeature.Sse41,
            ["-mcx16"] = CpuFeature.Cmpxchg16b,
            ["-msahf"] = CpuFeature.LahfSahf,
            ["-mprfchw"] = CpuFeature.PrefetchW,
            ["-march=armv8.1-a"] = CpuFeature.ArmV81Atomics,
            ["/arch:IA32"] = null // lowers the baseline
        };

        foreach (NativePlatformTarget platform in TargetCatalog.All.OfType<NativePlatformTarget>().Append(ClassicMacOS9()))
        {
            foreach (CToolchain toolchain in new[] { MinGW, ClangForMsvc, Msvc })
            {
                foreach (string option in CBuilder.CpuOptions(toolchain, platform))
                {
                    Assert.True(allowed.TryGetValue(option, out string? feature), $"{platform.Name}, {toolchain.Name}: unexpected option {option}.");
                    if (feature != null) Assert.True(platform.Has(feature), $"{platform.Name}, {toolchain.Name}: {option} needs '{feature}', which the target does not guarantee.");
                }
            }
        }
    }

    [Theory]
    [InlineData("win-xp", "/SUBSYSTEM:CONSOLE,5.01", "-Wl,--major-subsystem-version,5,--minor-subsystem-version,1,--major-os-version,5,--minor-os-version,1")]
    [InlineData("win-xp-x64", "/SUBSYSTEM:CONSOLE,5.02", "-Wl,--major-subsystem-version,5,--minor-subsystem-version,2,--major-os-version,5,--minor-os-version,2")]
    [InlineData("win-7", "/SUBSYSTEM:CONSOLE,6.01", "-Wl,--major-subsystem-version,6,--minor-subsystem-version,1,--major-os-version,6,--minor-os-version,1")]
    [InlineData("win-10", "/SUBSYSTEM:CONSOLE,10.00", "-Wl,--major-subsystem-version,6,--minor-subsystem-version,2,--major-os-version,10,--minor-os-version,0")]
    [InlineData("win-11", "/SUBSYSTEM:CONSOLE,10.00", "-Wl,--major-subsystem-version,6,--minor-subsystem-version,2,--major-os-version,10,--minor-os-version,0")]
    public void The_oldest_Windows_becomes_the_subsystem_version(string name, string microsoft, string mingw)
    {
        CTargetSettings settings = CTargetSettings.For(Platform(name));
        Assert.Equal(new[] { microsoft }, CBuilder.SubsystemOptions(Msvc, settings));
        Assert.Equal(new[] { "-Xlinker", microsoft }, CBuilder.SubsystemOptions(ClangForMsvc, settings));

        // MinGW-w64 cannot go above 6.02 (see CBuilder.SubsystemOptions); the operating system version field still names the target.
        Assert.Equal(new[] { mingw }, CBuilder.SubsystemOptions(MinGW, settings));
        Assert.Empty(CBuilder.SubsystemOptions(MinGW, CTargetSettings.For(ClassicMacOS9())));
    }

    [Fact]
    public void A_compiler_that_cannot_produce_programs_for_a_target_says_why()
    {
        CToolchain modern = Toolchain(CCompilerKind.Msvc, "", new Version(10, 0));
        Assert.Null(modern.CannotBuildFor(Platform("win-10")));
        Assert.Null(modern.CannotBuildFor(Platform("win-11")));
        Assert.Equal("msvc cannot build for target 'win-7': it is too new.", modern.CannotBuildFor(Platform("win-7")));

        CToolchain old = Toolchain(CCompilerKind.Gcc, "x86_64-w64-mingw32", new Version(6, 1));
        Assert.Null(old.CannotBuildFor(Platform("win-7")));
        Assert.Null(old.CannotBuildFor(Platform("win-11")));

        // Another architecture, another operating system: never an attempt.
        Assert.Contains("is set up for x64, the target is x86", modern.CannotBuildFor(Platform("win-10-x86")));
        Assert.Contains("is set up for x64, the target is arm64", modern.CannotBuildFor(Platform("win-11-arm64")));
        Assert.Contains("produces programs for Windows, the target is Mac OS 9, PowerPC", modern.CannotBuildFor(ClassicMacOS9()));

        // GCC and Clang are used as they were found.
        Assert.EndsWith("the target is x86. cs2x cannot select another architecture of a compiler yet.", old.CannotBuildFor(Platform("win-10-x86")));

        // Windows XP: the message says what it takes.
        string? refused = modern.CannotBuildFor(Platform("win-xp-x64"));
        Assert.StartsWith("msvc cannot build for target 'win-xp-x64': it is too new. Windows XP needs the Windows XP setup of Visual Studio 2017", refused);
    }

    // ---- The generated C -------------------------------------------------------------------------

    private static string Generate(string name, COutputMode mode, out CEmitResult emit)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "targets", name + (mode == COutputMode.MultipleFiles ? "-multi" : ""));
        CCompileResult compiled = CCompiler.Compile(
            TestEnvironment.ProgramDirectory("Apps/HelloWorld"), directory, new CEmitterOptions { OutputMode = mode, Target = Platform(name) });
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        emit = compiled.Emit!;
        string file = mode == COutputMode.MultipleFiles
            ? Assert.Single(emit.HeaderFiles, path => !Path.GetFileName(path).StartsWith("cs2x_", StringComparison.Ordinal))
            : Assert.Single(emit.SourceFiles);
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(file));
    }

    [Theory]
    [InlineData("win-7", "Windows 7, x64", "0x0601", "0x06010000")]
    [InlineData("win-10", "Windows 10, x64", "0x0A00", "0x0A000000")]
    [InlineData("win-11", "Windows 11, x64", "0x0A00", "0x0A00000B")]
    [InlineData("win-10-x86", "Windows 10, x86", "0x0A00", "0x0A000000")]
    public void The_generated_C_names_its_target_and_the_oldest_Windows(string name, string description, string windows, string ntddi)
    {
        foreach (COutputMode mode in new[] { COutputMode.SingleFile, COutputMode.MultipleFiles })
        {
            string text = Generate(name, mode, out CEmitResult emit);
            Assert.Equal(name, emit.Target.Platform.Name);
            Assert.Contains($" * Target: {name} ({description}). This is C89; a compiler in C11 mode or later also gets what cs2x_runtime.h has for it.\n", text);
            Assert.Contains($"#ifndef _WIN32_WINNT\n#define _WIN32_WINNT {windows}\n#endif\n", text);
            Assert.Contains($"#ifndef WINVER\n#define WINVER {windows}\n#endif\n", text);
            Assert.Contains($"#ifndef NTDDI_VERSION\n#define NTDDI_VERSION {ntddi}\n#endif\n", text);

            // They come before the first #include: the Windows headers read them.
            Assert.True(text.IndexOf("#define NTDDI_VERSION", StringComparison.Ordinal) < text.IndexOf("#include", StringComparison.Ordinal));

            // The target adds nothing to the symbols of the build-wide options.
            Assert.Equal(new[] { "CS2X_GC_BOEHM" }, emit.Defines);
        }
    }

    [Theory]
    [InlineData("win-xp", "Windows XP, x86", "0x0501", "0x05010000")]
    [InlineData("win-xp-x64", "Windows XP Professional x64 Edition, x64", "0x0502", "0x05020000")]
    public void The_generated_C_for_Windows_XP_says_it_is_C89(string name, string description, string windows, string ntddi)
    {
        string text = Generate(name, COutputMode.SingleFile, out CEmitResult emit);
        Assert.Equal(CStandard.C89, emit.Target.Standard);
        Assert.Contains($" * Target: {name} ({description}). This is C89.\n", text);
        Assert.Contains($"#ifndef _WIN32_WINNT\n#define _WIN32_WINNT {windows}\n#endif\n", text);
        Assert.Contains($"#ifndef NTDDI_VERSION\n#define NTDDI_VERSION {ntddi}\n#endif\n", text);
    }

    [Fact]
    public void Windows_10_and_Windows_11_generate_the_same_C_except_for_two_lines()
    {
        string[] ten = Generate("win-10", COutputMode.SingleFile, out _).Split('\n');
        string[] eleven = Generate("win-11", COutputMode.SingleFile, out _).Split('\n');
        Assert.Equal(ten.Length, eleven.Length);

        var different = new List<string>();
        for (int i = 0; i < ten.Length; i++)
        {
            if (ten[i] != eleven[i]) different.Add(ten[i] + " | " + eleven[i]);
        }

        Assert.Equal(
            new[]
            {
                " * Target: win-10 (Windows 10, x64). This is C89; a compiler in C11 mode or later also gets what cs2x_runtime.h has for it."
                    + " | " + " * Target: win-11 (Windows 11, x64). This is C89; a compiler in C11 mode or later also gets what cs2x_runtime.h has for it.",
                "#define NTDDI_VERSION 0x0A000000 | #define NTDDI_VERSION 0x0A00000B"
            },
            different);
    }

    [Fact]
    public void A_legacy_target_generates_C_that_says_it_is_C89_and_has_no_Windows_macros()
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "targets", "classic_mac-os9");
        CCompileResult compiled = CCompiler.Compile(
            TestEnvironment.ProgramDirectory("Apps/HelloWorld"), directory, new CEmitterOptions { Target = ClassicMacOS9() });
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        Assert.Equal(CStandard.C89, compiled.Emit!.Target.Standard);

        string text = TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(compiled.Emit.SourceFiles)));
        Assert.Contains(" * Target: classic_mac-os9 (Mac OS 9, PowerPC). This is C89.\n", text);
        Assert.DoesNotContain("_WIN32_WINNT", text);
        Assert.DoesNotContain("NTDDI_VERSION", text);

        // No compiler on this machine produces programs for it, and none is tried.
        foreach (CToolchain toolchain in CToolchainLocator.FindAll())
        {
            CBuildResult built = CBuilder.Build(compiled.Emit, toolchain);
            Assert.False(built.Success);
            Assert.StartsWith($"{toolchain.Name} cannot build for target 'classic_mac-os9': ", built.Log);
        }
    }

    // ---- The command line -------------------------------------------------------------------------

    [Theory]
    [InlineData("--target", "win-9")]
    [InlineData("--target", "hlsl-5.0")]
    [InlineData("--target", "classic_mac-os9")]
    [InlineData("--target", "win-11-x86")]
    [InlineData("--target", null)]
    [InlineData("--target-win-11", null)]
    public void The_command_line_rejects_a_target_it_does_not_know(string option, string? value)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "targets", "rejected-" + (value ?? option.TrimStart('-')));
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);

        var arguments = new List<string> { TestEnvironment.ProgramDirectory("Apps/HelloWorld"), "-o", directory, option };
        if (value != null) arguments.Add(value);

        TextWriter error = Console.Error;
        try
        {
            Console.SetError(TextWriter.Null);
            Assert.Equal(2, CS2X.CLI.Program.Main(arguments.ToArray()));
        }
        finally
        {
            Console.SetError(error);
        }
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    [Theory]
    [InlineData("win-xp")]
    [InlineData("win-xp-x86")]
    [InlineData("win-7")]
    [InlineData("win-10")]
    [InlineData("win-11-x64")]
    [InlineData("win-10-arm64")]
    public void The_command_line_generates_C_for_the_target_it_is_given(string name)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "targets", "cli-" + name);
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);

        Assert.Equal(0, CS2X.CLI.Program.Main(new[] { TestEnvironment.ProgramDirectory("Apps/HelloWorld"), "-o", directory, "--target", name, "--quiet" }));

        string text = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "HelloWorld.c")));
        Assert.Contains($" * Target: {TargetCatalog.Find(name)!.Name} (", text);
    }
}

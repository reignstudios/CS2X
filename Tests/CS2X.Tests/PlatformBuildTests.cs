using CS2X.Core.Platforms;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Builds a program for the Windows platforms with each C compiler and looks at what came out: the
/// compiler command line, the header of the executable, and whether it runs.
///
/// What this machine can show and what it cannot: it runs one Windows version on one CPU, so a
/// program built for an older Windows is shown to carry that system in its header and to start
/// and work here, not on the oldest machine its platform allows. That a compiler is refused for a
/// platform it cannot serve (win-7 x64 with the compilers of 2026, a 32-bit platform with a Clang
/// for x64, ARM64 without its compiler, any Windows platform with GCC) is shown in full.
///
/// Compilers are looked up for the platform (CToolchainLocator.Find(name, platform)): "msvc" is every
/// Visual C++ on the machine, and the platform picks the newest one that serves it.
/// </summary>
public sealed class PlatformBuildTests
{
    private static readonly object Gate = new();
    private static readonly Dictionary<string, CCompileResult> Transpiled = new();

    private static CEmitResult Emit(string platform)
    {
        lock (Gate)
        {
            if (!Transpiled.TryGetValue(platform, out CCompileResult? compiled))
            {
                string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "platforms", "build-" + TestEnvironment.PathName(platform));
                compiled = CCompiler.Compile(
                    TestEnvironment.ProgramDirectory("Apps/HelloWorld"), directory, TestEnvironment.WithCollector(new CEmitterOptions { Platform = TestEnvironment.FindPlatform(platform) }));
                Transpiled.Add(platform, compiled);
            }
            Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
            return compiled.Emit!;
        }
    }

    /// <summary>The operating system version and the subsystem version in the header of a Windows executable.</summary>
    private static (Version OperatingSystem, Version Subsystem) ReadVersions(string executable)
    {
        PortableExecutable file = PortableExecutable.Read(executable);
        return (file.OperatingSystemVersion, file.SubsystemVersion);
    }

    public static IEnumerable<TheoryDataRow<string, string>> ModernPlatforms()
    {
        foreach (string compiler in new[] { "clang", "msvc" })
        {
            foreach (string platform in new[] { "win-10 x64", "win-11 x64", "win-10 arm64", "win-11 arm64" }) yield return new TheoryDataRow<string, string>(compiler, platform);
        }
    }

    [Theory]
    [MemberData(nameof(ModernPlatforms))]
    public void A_program_built_for_Windows_10_or_11_carries_its_platform_and_runs(string compiler, string platform)
    {
        Assert.SkipUnless(OperatingSystem.IsWindows() && Environment.OSVersion.Version >= new Version(10, 0, 22000), "Needs Windows 11 to run a program built for Windows 11.");
        CEmitResult emit = Emit(platform);
        NativePlatform native = Assert.IsType<NativePlatform>(emit.PlatformSettings.Platform);
        bool arm64 = native.Architecture == CpuArchitecture.Arm64;
        CToolchain? toolchain = CToolchainLocator.Find(compiler, native);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");
        Assert.SkipWhen(toolchain!.Architecture != native.Architecture, $"'{compiler}' does not build for {(arm64 ? "ARM64" : "x64")}.");

        CBuildResult built = CBuilder.Build(emit, toolchain);
        Assert.True(built.Success, $"Building with {compiler} failed:\n{built.Log}");

        // The command line: the C standard, the Windows version macros, the CPU baseline.
        bool eleven = platform.StartsWith("win-11 ", StringComparison.Ordinal);
        string ntddi = eleven ? "0x0A00000B" : "0x0A000000";
        if (toolchain.Kind == CCompilerKind.Msvc)
        {
            Assert.Contains(" /std:c11 ", built.Log);
            Assert.Contains(" /D_WIN32_WINNT=0x0A00 /DWINVER=0x0A00 /DNTDDI_VERSION=" + ntddi + " ", built.Log);
            Assert.Contains(" /link /SUBSYSTEM:CONSOLE,10.00", built.Log);
            Assert.DoesNotContain("/arch:", built.Log);

            // /O2, and for ARM64 a Visual C++ 14.52 without three parts of its optimizer (MsvcOptimizerFaults).
            Assert.Contains(" /O2 ", built.Log);
            Assert.Equal(arm64 && toolchain.MsvcVersion == 1952, built.Log.Contains(" " + WithoutArm64Faults + " ", StringComparison.Ordinal));
            if (!arm64) Assert.DoesNotContain("/d2", built.Log);
        }
        else
        {
            Assert.Contains(" -std=c11 -pedantic-errors ", built.Log);
            Assert.Contains(" -D_WIN32_WINNT=0x0A00 -DWINVER=0x0A00 -DNTDDI_VERSION=" + ntddi + " ", built.Log);
            if (arm64)
            {
                // Windows 11 asks for the atomics of ARMv8.1; floats are computed as C# computes them on every ARM64.
                Assert.Equal(eleven, built.Log.Contains(" -march=armv8.1-a ", StringComparison.Ordinal));
                if (!eleven) Assert.DoesNotContain("-march", built.Log);
                Assert.Contains(" -ffp-contract=off ", built.Log);
                Assert.DoesNotContain(" -msse", built.Log);
                Assert.DoesNotContain(" -mcx16", built.Log);
            }
            else
            {
                Assert.Contains(" -mcx16 -msahf -mprfchw ", built.Log);
                Assert.Equal(eleven, built.Log.Contains(" -msse4.1 ", StringComparison.Ordinal));
                Assert.DoesNotContain("-march", built.Log);
                Assert.DoesNotContain("-mavx", built.Log);
            }
        }

        // The executable: the oldest Windows it starts on.
        (Version operatingSystem, Version subsystem) = ReadVersions(built.ExecutablePath!);
        Assert.Equal(new Version(10, 0), operatingSystem);
        Assert.Equal(new Version(10, 0), subsystem);

        // The processor in its header (the machine field: 0xAA64 is ARM64, 0x8664 is x64).
        Assert.Equal(arm64 ? 0xAA64 : 0x8664, PortableExecutable.Read(built.ExecutablePath!).Machine);

        // It runs on a machine with the processor it was built for; on another one it says so and ends.
        if (TestEnvironment.RunsHere(native))
        {
            ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
            Assert.Equal(TestEnvironment.ExpectedOutput("Apps/HelloWorld", BuildOptions.Default), TestEnvironment.NormalizeNewlines(run.StandardOutput));
            Assert.Equal(0, run.ExitCode);
        }
        else
        {
            TestEnvironment.AssertRefusesToRun(built, native);
        }

        // BoehmGC was built for the same platform: its cache holds an object made with these macros.
        // (PortableGC is part of the program, which was built for the platform above.)
        if (TestEnvironment.Portable) return;
        string cache = Path.Combine(Path.GetDirectoryName(CBuilder.FindBoehm()!)!, "bdwgc-build");
        Assert.Contains(
            Directory.GetDirectories(cache, toolchain.Name + "-*"),
            directory => File.Exists(Path.Combine(directory, "README.txt"))
                && File.ReadAllText(Path.Combine(directory, "README.txt")).Contains("DNTDDI_VERSION=" + ntddi, StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("clang")]
    [InlineData("msvc")]
    public void The_same_generated_C_builds_as_C89_when_asked(string compiler)
    {
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");
        Assert.SkipWhen(toolchain!.CannotBuildFor(PlatformCatalog.Host()) != null, $"'{compiler}' does not build for this machine.");

        CCompileResult compiled = TestEnvironment.Transpile("Apps/HelloWorld", COutputMode.SingleFile, BuildOptions.Default, "standard");
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain, new CBuildOptions { Standard = CStandard.C89 });
        Assert.True(built.Success, $"Building with {compiler} failed:\n{built.Log}");
        if (toolchain.Kind == CCompilerKind.Msvc)
        {
            Assert.Contains(" /Za ", built.Log);
            Assert.DoesNotContain("/std:", built.Log);
        }
        else
        {
            Assert.Contains(" -std=c89 -pedantic-errors ", built.Log);
            Assert.DoesNotContain("-std=c11", built.Log);
        }
    }

    [Theory]
    [InlineData("clang")]
    [InlineData("msvc")]
    public void A_compiler_whose_libraries_are_for_a_newer_Windows_builds_for_win_7_all_the_same(string compiler)
    {
        // The C is generated for any platform; only the build depends on the compiler.
        CEmitResult emit = Emit("win-7 x64");
        TestEnvironment.SkipMissingMsvc(compiler, emit.PlatformSettings.Platform);
        CToolchain? toolchain = CToolchainLocator.Find(compiler, emit.PlatformSettings.Platform);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");
        Assert.SkipWhen(toolchain!.OperatingSystem != OperatingSystemFamily.Windows || toolchain.Architecture != CpuArchitecture.X64, $"'{compiler}' does not build for Windows on x64.");

        string executable = Path.Combine(emit.OutputDirectory, "HelloWorld-" + toolchain.Name + ".exe");
        if (File.Exists(executable)) File.Delete(executable);

        // The newest compiler of a machine is never refused for an older platform. One whose libraries are made for
        // Windows 10 and later (Visual C++ 14.50 and later, and the Clang that uses its libraries) has a note that says
        // so; one that still serves Windows 7 has none. Either way the program is built, as one for Windows 7.
        Assert.Null(toolchain.CannotBuildFor(emit.PlatformSettings.Platform));
        bool newer = toolchain.MinimumOperatingSystemVersion != null && toolchain.MinimumOperatingSystemVersion > new Version(6, 1);
        Assert.Equal(newer, toolchain.OlderPlatformNote(emit.PlatformSettings.Platform) != null);
        if (newer) Assert.Contains("Windows 10", toolchain.OlderPlatformNote(emit.PlatformSettings.Platform));

        CBuildResult built = CBuilder.Build(emit, toolchain);
        Assert.True(built.Success, $"Building with {compiler} failed:\n{built.Log}");
        Assert.Equal(new Version(6, 1), ReadVersions(built.ExecutablePath!).Subsystem);
        Assert.Equal("Hello, World!\nCS2X says 42\n", TestEnvironment.NormalizeNewlines(ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), emit.OutputDirectory, null, TimeSpan.FromSeconds(60)).StandardOutput));
    }

    [Theory]
    [InlineData("clang", "win-10 x86")] // Visual C++ is chosen by the platform and builds it: see the tests of Visual C++ below
    [InlineData("clang", "win-11 arm64")]
    [InlineData("msvc", "win-11 arm64")]
    public void A_compiler_for_another_architecture_is_refused(string compiler, string name)
    {
        NativePlatform platform = Assert.IsType<NativePlatform>(TestEnvironment.FindPlatform(name));
        TestEnvironment.SkipMissingMsvc(compiler, platform);
        CToolchain? toolchain = CToolchainLocator.Find(compiler, platform);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");
        Assert.SkipWhen(toolchain!.Architecture == platform.Architecture, $"'{compiler}' builds for {platform}.");

        // A compiler for another system is refused for that, before its processor is looked at (PlatformTests).
        Assert.SkipWhen(toolchain.OperatingSystem != platform.OperatingSystem, $"'{compiler}' on this machine builds programs for {PlatformCatalog.SystemName(toolchain.OperatingSystem)}, and '{name}' is a platform of another system.");

        CBuildResult built = CBuilder.Build(Emit(name), toolchain);
        Assert.False(built.Success);
        Assert.Null(built.ExecutablePath);
        Assert.StartsWith($"{toolchain.Name} cannot build for platform '{name}': this compiler is set up for ", built.Log);
        Assert.DoesNotContain("> ", built.Log);
    }

    // ---- Visual C++: several on one machine, chosen by the platform ------------------------------

    [Fact]
    public void Visual_C_plus_plus_is_chosen_by_the_platform()
    {
        TestEnvironment.SkipOlderMsvc("this test sets up every Visual C++ of the machine");
        Assert.SkipWhen(CToolchainLocator.Find("msvc") == null, "Visual C++ was not found on this machine.");
        Assert.SkipWhen(CToolchainLocator.MsvcSetups.Count == 0, "CS2X_VCVARS pins one Visual C++.");

        foreach (NativePlatform platform in PlatformCatalog.All.OfType<NativePlatform>().Where(platform => platform.OperatingSystem == OperatingSystemFamily.Windows))
        {
            MsvcSetup? setup = CToolchainLocator.MsvcSetupFor(platform);
            CToolchain toolchain = CToolchainLocator.Find("msvc", platform)!;

            // The Visual Studio of the time of that Windows (2017 for Windows XP and Vista, 2019 for Windows 7 and 8),
            // where the platform has one and the machine has it for the platform; none for Windows 10 and 11.
            MsvcSetup.Choice? choice = MsvcSetup.ChoiceFor(platform);
            bool ofItsTime = choice != null && CToolchainLocator.MsvcSetups.Any(each => choice.Is(each, platform));
            if (setup == null)
            {
                // No Visual C++ of the machine has libraries for that Windows. With one for the processor, the newest of
                // them builds the platform and a note says so; without one, the compiler that comes back is refused for
                // the processor. Both name what was looked at.
                if (CToolchainLocator.MsvcSetups.Any(each => each.Architecture == platform.Architecture && !each.WindowsXP))
                {
                    Assert.Null(toolchain.CannotBuildFor(platform));
                    Assert.Equal(platform.Architecture, toolchain.Architecture);
                    Assert.Equal(CToolchainLocator.MsvcSetups.Where(each => each.Architecture == platform.Architecture && !each.WindowsXP).Max(each => each.CompilerVersion), toolchain.MsvcVersion);
                    Assert.StartsWith($"platform '{platform.FullName}' is older than the system the libraries of msvc are made for: ", toolchain.OlderPlatformNote(platform));
                    Assert.Contains("Visual C++ on this machine", toolchain.OlderPlatformNote(platform));

                    // And where the platform has a Visual Studio of its time, a second note names it as missing.
                    Assert.Equal(choice == null ? null : $"{choice.Missing(platform)} The program is built with {toolchain.Setup} instead.", toolchain.ChoiceNote);
                    continue;
                }
                string? refusal = toolchain.CannotBuildFor(platform);
                Assert.NotNull(refusal);
                Assert.StartsWith($"msvc cannot build for platform '{platform.FullName}': ", refusal);
                Assert.Contains("Visual C++ on this machine", refusal);
                continue;
            }

            // A setup that serves the platform, and the compiler is that one.
            Assert.Null(toolchain.CannotBuildFor(platform));
            Assert.Null(toolchain.OlderPlatformNote(platform));
            Assert.Equal(setup.Name, toolchain.Setup);
            Assert.Equal(setup.CompilerVersion, toolchain.MsvcVersion);
            Assert.Equal(platform.Architecture, toolchain.Architecture);
            Assert.True(setup.MinimumWindows <= platform.OperatingSystemVersion);
            if (ofItsTime)
            {
                // The Visual C++ of the time of the platform, the newest of that Visual Studio, though a newer Visual
                // C++ of the machine may serve the platform too. Nothing is said, since nothing is missing.
                Assert.True(choice!.Is(setup, platform), $"{platform.FullName} is built with {setup.Name}, which is not {choice.Product} ({choice.Toolsets}).");
                Assert.DoesNotContain(CToolchainLocator.MsvcSetups, other => other.ToolsVersion > setup.ToolsVersion && choice.Is(other, platform));
                Assert.Null(toolchain.ChoiceNote);
            }
            else
            {
                // Windows 10 and 11, and a machine without the Visual Studio of the platform: the newest setup that
                // serves the platform, and no newer one that does not. Where one is missing, a note names it and the
                // one that builds in its place.
                Assert.DoesNotContain(
                    CToolchainLocator.MsvcSetups,
                    other => other.ToolsVersion > setup.ToolsVersion && other.Architecture == platform.Architecture && other.MinimumWindows <= platform.OperatingSystemVersion);
                Assert.Equal(choice == null ? null : $"{choice.Missing(platform)} The program is built with {setup.Name} instead.", toolchain.ChoiceNote);
            }

            // What the libraries of each Visual C++ can do (Supported Platforms, Microsoft C++).
            if (setup.WindowsXP)
            {
                Assert.InRange(setup.ToolsVersion.Minor, 10, 19);
                Assert.Equal(new[] { "_USING_V110_SDK71_" }, toolchain.Defines);
                Version universal = Version.Parse(setup.UniversalCrt!);
                Assert.InRange(universal, new Version(10, 0, 10240, 0), new Version(10, 0, 19041, 0));
            }
            else
            {
                Assert.Empty(toolchain.Defines);
                Assert.Equal(
                    setup.ToolsVersion.Minor >= 50 ? new Version(10, 0) : setup.ToolsVersion.Minor >= 30 ? new Version(6, 1) : new Version(6, 0),
                    setup.MinimumWindows);
            }
        }

        // Without a platform it is the newest one for this machine, as before.
        CToolchain newest = CToolchainLocator.Find("msvc")!;
        Assert.Equal(CToolchainLocator.MsvcSetups.Where(setup => !setup.WindowsXP && setup.Architecture == newest.Architecture).Max(setup => setup.CompilerVersion), newest.MsvcVersion);
    }

    public static IEnumerable<TheoryDataRow<string>> OlderAndOtherPlatforms()
    {
        foreach (string platform in new[] { "win-xp x86", "win-xp x64", "win-vista x64", "win-vista x86", "win-7 x64", "win-7 x86", "win-8 x64", "win-8 x86", "win-10 x86" }) yield return new TheoryDataRow<string>(platform);
    }

    [Theory]
    [MemberData(nameof(OlderAndOtherPlatforms))]
    public void Visual_C_plus_plus_builds_for_an_older_Windows_and_for_32_bit_where_one_is_installed_for_it(string name)
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Needs Windows.");
        CEmitResult emit = Emit(name);
        NativePlatform platform = emit.PlatformSettings.Native!;
        TestEnvironment.SkipMissingMsvc("msvc", platform);
        CToolchain? toolchain = CToolchainLocator.Find("msvc", platform);
        Assert.SkipWhen(toolchain == null, "Visual C++ was not found on this machine.");
        Assert.SkipWhen(toolchain!.CannotBuildFor(platform) != null, toolchain.CannotBuildFor(platform) ?? "");

        CBuildResult built = CBuilder.Build(emit, toolchain);
        Assert.True(built.Success, $"Building for {platform} failed:\n{built.Log}");

        // The command line: what the platform asks of this compiler.
        bool xp = name.StartsWith("win-xp ", StringComparison.Ordinal);
        bool x86 = platform.Architecture == CpuArchitecture.X86;
        Assert.Equal(x86 && !platform.Has(CpuFeature.Sse2), built.Log.Contains(" /arch:IA32 ", StringComparison.Ordinal));
        Assert.Equal(xp, built.Log.Contains(" /D_USING_V110_SDK71_ ", StringComparison.Ordinal));
        bool c89 = emit.PlatformSettings.Standard == CStandard.C89;
        Assert.Equal(xp || name.StartsWith("win-vista ", StringComparison.Ordinal), c89); // Windows XP and Vista are pinned to C89
        Assert.Equal(c89, built.Log.Contains(" /Za ", StringComparison.Ordinal));
        Assert.Equal(!c89, built.Log.Contains(" /std:c11 ", StringComparison.Ordinal));

        // It was built with the Visual C++ of its time (MsvcSetup.ChoiceFor), which the test has made sure the machine has.
        if (MsvcSetup.ChoiceFor(platform) is { } choice)
        {
            Assert.InRange(toolchain.MsvcVersion, 1900 + choice.FirstMinor, 1900 + choice.LastMinor);
            Assert.Null(toolchain.ChoiceNote);
        }
        Assert.Contains(" /D" + emit.PlatformSettings.Defines[0] + " ", built.Log);

        // A Visual C++ whose optimizer is on the list (MsvcOptimizerFaults) is not given its global
        // optimizations: the rest of /O2 by name, and never /Og or the level that contains it. Every
        // other one gets /O2. The compiler for Windows XP is always one of the list.
        bool withoutGlobal = MsvcOptimizerFaults.Of(toolchain)?.TurnedOff == "/Og";
        if (xp) Assert.True(withoutGlobal);
        Assert.Equal(withoutGlobal, built.Log.Contains(" " + WithoutGlobalOptimizations + " ", StringComparison.Ordinal));
        Assert.Equal(!withoutGlobal, built.Log.Contains(" /O2 ", StringComparison.Ordinal));
        Assert.DoesNotContain(" /Og", built.Log);
        Assert.DoesNotContain(" /O1 ", built.Log);
        Assert.DoesNotContain(" /Ox ", built.Log);

        // The executable: its CPU, and the oldest Windows it starts on.
        PortableExecutable executable = PortableExecutable.Read(built.ExecutablePath!);
        Assert.Equal(x86 ? 0x014C : 0x8664, executable.Machine);
        Assert.Equal(emit.PlatformSettings.SubsystemVersion, executable.SubsystemVersion);
        Assert.Equal(emit.PlatformSettings.SubsystemVersion, executable.OperatingSystemVersion);

        // It needs nothing but the system: the C library is linked in.
        Assert.Equal(new[] { "KERNEL32.dll" }, executable.Imports.Select(import => import.Library).Distinct(StringComparer.OrdinalIgnoreCase));
        if (xp)
        {
            // Functions that came with Windows Vista or later. A program that imports one does not
            // start on Windows XP; a Universal CRT newer than 10.0.19041 brings the first five in.
            string[] newer =
            {
                "FlsAlloc", "FlsFree", "FlsGetValue", "FlsSetValue", "InitializeCriticalSectionEx", "GetTickCount64",
                "InitializeSRWLock", "AcquireSRWLockExclusive", "InitOnceExecuteOnce", "InitializeConditionVariable",
                "LCMapStringEx", "CompareStringEx", "GetLocaleInfoEx", "GetUserDefaultLocaleName", "IsValidLocaleName",
                "GetSystemTimePreciseAsFileTime", "GetFileInformationByHandleEx", "SetFileInformationByHandle",
                "CreateEventExW", "CreateSemaphoreExW", "GetCurrentProcessorNumberEx", "CreateSymbolicLinkW"
            };
            Assert.Empty(executable.Imports.Select(import => import.Function).Intersect(newer));
        }

        // This machine runs the programs made for its processor, whatever Windows they were made for. A program for another says so, and ends.
        if (TestEnvironment.RunsHere(platform))
        {
            ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
            Assert.Equal(TestEnvironment.ExpectedOutput("Apps/HelloWorld", BuildOptions.Default), TestEnvironment.NormalizeNewlines(run.StandardOutput));
            Assert.Equal(0, run.ExitCode);
        }
        else
        {
            TestEnvironment.AssertRefusesToRun(built, platform!);
        }

        // BoehmGC was built by the same compiler for the same platform.
        // (PortableGC is part of the program, which was built by that compiler above.)
        if (TestEnvironment.Portable) return;
        // It was optimized the way the program was: without the global optimizations where the compiler is on the list.
        string cache = Path.Combine(Path.GetDirectoryName(CBuilder.FindBoehm()!)!, "bdwgc-build");
        string optimized = withoutGlobal ? " " + WithoutGlobalOptimizations + " " : " /O2 ";
        Assert.Contains(
            Directory.GetDirectories(cache, "msvc-*"),
            directory => File.Exists(Path.Combine(directory, "README.txt"))
                && File.ReadAllText(Path.Combine(directory, "README.txt")).Contains($"Platform: {platform}\n", StringComparison.Ordinal)
                && File.ReadAllText(Path.Combine(directory, "README.txt")).Contains("Setup: " + toolchain.Setup, StringComparison.Ordinal)
                && File.ReadAllText(Path.Combine(directory, "README.txt")).Contains(optimized, StringComparison.Ordinal));
    }

    private const string WithoutGlobalOptimizations = "/Oi /Ot /Oy /Ob2 /GF /Gy";

    /// <summary>What Visual C++ 14.52 for ARM64 is given after /O2: the switch that turns off the sums of its SLP vectorizer.</summary>
    private const string WithoutArm64Faults = "/O2 /d2slp-reductions- /d2loop-reroller- /d2ssa-bit-track-opt-";
    private const string Arm64FaultsTurnedOff = "/d2slp-reductions, /d2loop-reroller and /d2ssa-bit-track-opt";

    private static CToolchain VisualCPlusPlus(int version) => new(CCompilerKind.Msvc, "cl.exe", "test", null) { MsvcVersion = version };

    [Fact]
    public void A_Visual_C_plus_plus_with_a_faulty_optimizer_is_optimized_without_that_part_whatever_it_builds_for()
    {
        string[] withoutGlobal = WithoutGlobalOptimizations.Split(' ');

        // The rule is the version of the compiler: the whole 14.1x family (cl 19.10 to 19.19), and nothing else of the toolchain.
        foreach (int version in new[] { 1910, 1911, 1914, 1916, 1919 })
        {
            Assert.Equal(withoutGlobal, CBuilder.OptimizeOptions(VisualCPlusPlus(version)));
            foreach (CpuArchitecture architecture in new[] { CpuArchitecture.X86, CpuArchitecture.X64, CpuArchitecture.Arm64 })
            {
                Assert.Equal("/Og", MsvcOptimizerFaults.Of(version, architecture)!.TurnedOff);
            }

            // The Windows XP setup and a setup for a newer Windows are the same compiler, and get the same.
            foreach (Version oldest in new[] { new Version(5, 1), new Version(5, 2), new Version(6, 0), new Version(10, 0) })
            {
                foreach (CpuArchitecture architecture in new[] { CpuArchitecture.X86, CpuArchitecture.X64 })
                {
                    var toolchain = new CToolchain(CCompilerKind.Msvc, "cl.exe", "test", null)
                    {
                        MsvcVersion = version,
                        OperatingSystem = OperatingSystemFamily.Windows,
                        Architecture = architecture,
                        MinimumOperatingSystemVersion = oldest,
                        Setup = oldest.Major == 5 ? "Windows XP setup" : "",
                        Defines = oldest.Major == 5 ? new[] { "_USING_V110_SDK71_" } : Array.Empty<string>()
                    };
                    Assert.Equal(withoutGlobal, CBuilder.OptimizeOptions(toolchain));
                }
            }
        }

        // The versions that were tested and are right, the ones next to the family, and an unknown one keep /O2.
        foreach (int version in new[] { 0, 1900, 1909, 1920, 1929, 1930, 1944, 1950, 1952 })
        {
            Assert.Null(MsvcOptimizerFaults.Of(version, CpuArchitecture.X86));
            Assert.Null(MsvcOptimizerFaults.Of(version, CpuArchitecture.X64));
            Assert.Equal(new[] { "/O2" }, CBuilder.OptimizeOptions(VisualCPlusPlus(version)));
        }

        // No other compiler has the rule: not GCC, and not a Clang that reports a Visual C++ version.
        Assert.Equal(new[] { "-O2" }, CBuilder.OptimizeOptions(new CToolchain(CCompilerKind.Gcc, "gcc", "test", null)));
        Assert.Equal(new[] { "-O2" }, CBuilder.OptimizeOptions(new CToolchain(CCompilerKind.Clang, "clang", "test", null)));
        Assert.Equal(new[] { "-O2" }, CBuilder.OptimizeOptions(new CToolchain(CCompilerKind.Clang, "clang", "test", null) { MsvcVersion = 1916 }));
        Assert.Null(MsvcOptimizerFaults.Of(new CToolchain(CCompilerKind.Clang, "clang", "test", null) { MsvcVersion = 1916 }));
    }

    private static CToolchain VisualCPlusPlus(int version, CpuArchitecture architecture) => new(CCompilerKind.Msvc, "cl.exe", "test", null)
    {
        MsvcVersion = version,
        OperatingSystem = OperatingSystemFamily.Windows,
        Architecture = architecture,
        MinimumOperatingSystemVersion = new Version(10, 0)
    };

    [Fact]
    public void A_Visual_C_plus_plus_with_a_fault_in_the_code_of_one_processor_is_optimized_without_that_part_for_that_processor_alone()
    {
        // Visual C++ 14.52 for ARM64 takes a negative sum of eight shorts for a positive one, among other faults: it gets /O2 without three parts of its optimizer.
        string[] withoutThreeParts = WithoutArm64Faults.Split(' ');
        CToolchain arm64 = VisualCPlusPlus(1952, CpuArchitecture.Arm64);
        Assert.Equal(withoutThreeParts, CBuilder.OptimizeOptions(arm64));
        MsvcOptimizerFault fault = MsvcOptimizerFaults.Of(arm64)!;
        Assert.Equal(CpuArchitecture.Arm64, fault.Architecture);
        Assert.Equal(Arm64FaultsTurnedOff, fault.TurnedOff);
        Assert.Same(fault, MsvcOptimizerFaults.Of(1952, CpuArchitecture.Arm64));

        // For every platform that compiler builds for.
        foreach (string name in new[] { "win-10 arm64", "win-11 arm64" })
        {
            NativePlatform platform = Assert.IsType<NativePlatform>(TestEnvironment.FindPlatform(name));
            Assert.Equal(CpuArchitecture.Arm64, platform.Architecture);
            Assert.Null(arm64.CannotBuildFor(platform));
        }

        // The compilers of that version for x64 and x86 are other compilers, which keep the sign: /O2.
        foreach (CpuArchitecture architecture in new[] { CpuArchitecture.X64, CpuArchitecture.X86 })
        {
            Assert.Null(MsvcOptimizerFaults.Of(1952, architecture));
            Assert.Equal(new[] { "/O2" }, CBuilder.OptimizeOptions(VisualCPlusPlus(1952, architecture)));
        }

        // The entry is the one version that was seen with the fault: a code generator that does not know the switch stops with an error.
        foreach (int version in new[] { 1929, 1944, 1950, 1951, 1953, 1960 })
        {
            Assert.Null(MsvcOptimizerFaults.Of(version, CpuArchitecture.Arm64));
            Assert.Equal(new[] { "/O2" }, CBuilder.OptimizeOptions(VisualCPlusPlus(version, CpuArchitecture.Arm64)));
        }

        // Clang for ARM64 with the Microsoft libraries has its own optimizer.
        Assert.Equal(new[] { "-O2" }, CBuilder.OptimizeOptions(new CToolchain(CCompilerKind.Clang, "clang", "test", null) { MsvcVersion = 1952, Architecture = CpuArchitecture.Arm64 }));
    }

    [Fact]
    public void The_list_of_faulty_optimizers_says_for_each_entry_what_is_turned_off_and_what_is_given()
    {
        Assert.NotEmpty(MsvcOptimizerFaults.All);
        foreach (MsvcOptimizerFault fault in MsvcOptimizerFaults.All)
        {
            Assert.True(fault.FirstCompilerVersion <= fault.LastCompilerVersion);
            Assert.NotEqual("", fault.Versions);
            Assert.NotEqual("", fault.Tested);
            Assert.NotEqual("", fault.Fault);
            Assert.StartsWith("/", fault.TurnedOff);

            // What is given is an optimized build without what is turned off: the parts of /O2 by name without
            // that one, or /O2 and the switches that turn the parts off. Never another level, and never no optimization.
            Assert.NotEmpty(fault.OptimizeOptions);
            Assert.DoesNotContain(fault.TurnedOff, fault.OptimizeOptions);
            Assert.DoesNotContain(fault.OptimizeOptions, option => option is "/O1" or "/Ox" or "/Od");
            if (fault.OptimizeOptions.Contains("/O2"))
            {
                // /O2 first, then the switch of each part that is turned off, which are the parts the entry names.
                Assert.Equal("/O2", fault.OptimizeOptions[0]);
                string[] switches = fault.OptimizeOptions.Skip(1).ToArray();
                Assert.NotEmpty(switches);
                Assert.All(switches, option => Assert.Matches("^/d2[A-Za-z-]+-$", option));
                Assert.Equal(switches.Select(option => option[..^1]), fault.TurnedOff.Replace(" and ", ", ").Split(", "));
            }

            // One entry for a version and a processor: the first and the last find it, and no other entry covers them.
            CpuArchitecture architecture = fault.Architecture ?? CpuArchitecture.X64;
            Assert.Same(fault, MsvcOptimizerFaults.Of(fault.FirstCompilerVersion, architecture));
            Assert.Same(fault, MsvcOptimizerFaults.Of(fault.LastCompilerVersion, architecture));
            Assert.DoesNotContain(MsvcOptimizerFaults.All, other => other != fault && (other.Covers(fault.FirstCompilerVersion, architecture) || other.Covers(fault.LastCompilerVersion, architecture)));
        }

        // The two entries there are. The first is for every processor: /O2 is /Og and exactly these, nothing else of it is left out, and /Og is.
        Assert.Equal(2, MsvcOptimizerFaults.All.Count);
        MsvcOptimizerFault visualStudio2017 = MsvcOptimizerFaults.All[0];
        Assert.Equal((1910, 1919), (visualStudio2017.FirstCompilerVersion, visualStudio2017.LastCompilerVersion));
        Assert.Null(visualStudio2017.Architecture);
        Assert.Equal("/Og", visualStudio2017.TurnedOff);
        Assert.Equal(new[] { "/GF", "/Gy", "/Ob2", "/Oi", "/Ot", "/Oy" }, visualStudio2017.OptimizeOptions.OrderBy(option => option, StringComparer.Ordinal));
        Assert.Equal(WithoutGlobalOptimizations.Split(' '), visualStudio2017.OptimizeOptions);

        // The second is one version for one processor: all of /O2 but three parts of its optimizer.
        MsvcOptimizerFault arm64 = MsvcOptimizerFaults.All[1];
        Assert.Equal((1952, 1952), (arm64.FirstCompilerVersion, arm64.LastCompilerVersion));
        Assert.Equal(CpuArchitecture.Arm64, arm64.Architecture);
        Assert.Equal(Arm64FaultsTurnedOff, arm64.TurnedOff);
        Assert.Equal(WithoutArm64Faults.Split(' '), arm64.OptimizeOptions);
    }

    [Fact]
    public void Every_Visual_C_plus_plus_of_this_machine_is_optimized_as_its_version_says()
    {
        TestEnvironment.SkipOlderMsvc("this test sets up every Visual C++ of the machine");
        Assert.SkipWhen(CToolchainLocator.Find("msvc") == null, "Visual C++ was not found on this machine.");
        Assert.SkipWhen(CToolchainLocator.MsvcSetups.Count == 0, "CS2X_VCVARS pins one Visual C++.");

        int served = 0;
        foreach (NativePlatform platform in PlatformCatalog.All.OfType<NativePlatform>().Where(platform => platform.OperatingSystem == OperatingSystemFamily.Windows))
        {
            MsvcSetup? setup = CToolchainLocator.MsvcSetupFor(platform);
            if (setup == null) continue;
            CToolchain toolchain = CToolchainLocator.Find("msvc", platform)!;
            served++;

            // The version decides, for every platform that compiler serves; 14.52 has a fault in its compiler for ARM64 alone.
            bool family = setup.ToolsVersion.Major == 14 && setup.ToolsVersion.Minor is >= 10 and <= 19;
            bool arm64 = setup.ToolsVersion.Major == 14 && setup.ToolsVersion.Minor == 52 && platform.Architecture == CpuArchitecture.Arm64;
            Assert.Equal(family || arm64, MsvcOptimizerFaults.Of(toolchain) != null);
            Assert.Equal(family ? WithoutGlobalOptimizations.Split(' ') : arm64 ? WithoutArm64Faults.Split(' ') : new[] { "/O2" }, CBuilder.OptimizeOptions(toolchain));

            // The Windows XP setup exists for that family only, so Windows XP is always built without /Og.
            if (setup.WindowsXP) Assert.True(family);
        }
        Assert.True(served > 0);
    }

    /// <summary>
    /// The vcvars64.bat of a Visual Studio on this machine whose compiler is on the list of
    /// faulty optimizers, or null: what CS2X_VCVARS would name to pin that compiler.
    /// </summary>
    private static string? VcvarsOfAFaultyOptimizer()
    {
        foreach (MsvcSetup setup in CToolchainLocator.MsvcSetups)
        {
            if (setup.WindowsXP || setup.Architecture != CpuArchitecture.X64 || MsvcOptimizerFaults.Of(setup.CompilerVersion, setup.Architecture) == null) continue;
            string vcvars = Path.Combine(setup.InstallationPath, "VC", "Auxiliary", "Build", "vcvars64.bat");
            if (File.Exists(vcvars)) return vcvars;
        }
        return null;
    }

    /// <summary>
    /// The compiler that has the fault builds for a newer Windows too: when the only Visual Studio
    /// of a machine is 2017, or when CS2X_VCVARS pins it. This is that compiler, set up the way
    /// CS2X_VCVARS sets it up, building the application of the pattern for Windows 7 and 11.
    /// </summary>
    [Theory]
    [InlineData("win-7 x64")]
    [InlineData("win-10 x64")]
    [InlineData("win-11 x64")]
    public void A_pinned_Visual_C_plus_plus_with_a_faulty_optimizer_builds_a_newer_Windows_without_that_part(string name)
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Needs Windows.");
        TestEnvironment.SkipOlderMsvc("this test builds with the Visual C++ of Visual Studio 2017 (14.1x)");
        string? vcvars = VcvarsOfAFaultyOptimizer();
        Assert.SkipWhen(vcvars == null, "No Visual C++ on this machine is on the list of faulty optimizers (Visual Studio 2017, 14.1x).");
        CToolchain? toolchain = CToolchainLocator.MsvcAt(vcvars!);
        Assert.NotNull(toolchain);
        Assert.SkipWhen(MsvcOptimizerFaults.Of(toolchain) == null, $"'{vcvars}' sets up another compiler: {toolchain.Version}.");

        // Not the Windows XP setup: the ordinary one of that compiler, for Windows Vista and later.
        NativePlatform platform = Assert.IsType<NativePlatform>(TestEnvironment.FindPlatform(name));
        Assert.Equal("", toolchain.Setup);
        Assert.Empty(toolchain.Defines);
        Assert.Equal(new Version(6, 0), toolchain.MinimumOperatingSystemVersion);
        Assert.Null(toolchain.CannotBuildFor(platform));

        // With null checks the pattern is one the optimizer got wrong (29 lines of this program with /O2).
        const string program = "Apps/RepeatedIncrements";
        BuildOptions options = BuildOptions.NullChecksOnly;
        CCompileResult compiled = TestEnvironment.Transpile(program, COutputMode.SingleFile, options, variant: "pinned-vc", platform: platform);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain);
        Assert.True(built.Success, $"Building for {platform} failed:\n{built.Log}");
        Assert.Contains(" " + WithoutGlobalOptimizations + " ", built.Log);
        Assert.DoesNotContain(" /O2 ", built.Log);
        Assert.DoesNotContain(" /Og", built.Log);
        Assert.DoesNotContain(" /D_USING_V110_SDK71_ ", built.Log);

        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.Equal(TestEnvironment.ExpectedOutput(program, options), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.Equal(0, run.ExitCode);
    }

    /// <summary>
    /// The same through the command line and the environment variable itself. CS2X_VCVARS is set
    /// for the cs2x process this test starts and for nothing else: the compilers a process found
    /// are kept for as long as it runs, so the test process, which other tests share, cannot
    /// change its own.
    /// </summary>
    [Theory]
    [InlineData("win-7 x64", false)]
    [InlineData("win-11 x64", false)]
    [InlineData("win-11 x64", true)]
    public void With_CS2X_VCVARS_naming_such_a_compiler_cs2x_builds_a_newer_Windows_right(string name, bool boehm)
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Needs Windows.");
        TestEnvironment.SkipOlderMsvc("this test builds with the Visual C++ of Visual Studio 2017 (14.1x)");
        string? vcvars = VcvarsOfAFaultyOptimizer();
        Assert.SkipWhen(vcvars == null, "No Visual C++ on this machine is on the list of faulty optimizers (Visual Studio 2017, 14.1x).");
        Assert.SkipWhen(boehm && CBuilder.FindBoehm() == null, "The BoehmGC source was not found.");

        string commandLine = Path.Combine(AppContext.BaseDirectory, "cs2x.exe");
        Assert.True(File.Exists(commandLine), $"'{commandLine}' was not found.");

        const string program = "Apps/RepeatedIncrements";
        string output = Path.Combine(TestEnvironment.ArtifactsDirectory, "platforms", "vcvars-" + TestEnvironment.PathName(name) + (boehm ? "-boehm" : ""));
        var arguments = new List<string> { TestEnvironment.ProgramDirectory(program) };
        arguments.AddRange(TestEnvironment.PlatformArguments(name));
        arguments.AddRange(new[] { "--compiler", "msvc", "--null-checks", "--run", "-o", output });
        if (boehm) arguments.AddRange(new[] { "--gc", "boehm" });
        var environment = new Dictionary<string, string> { ["CS2X_VCVARS"] = vcvars! };

        // In that process "msvc" is that compiler and no other, and cs2x says what it does not give it.
        ProcessResult toolchains = ProcessRunner.Run(commandLine, new[] { "toolchains" }, environment: environment, timeout: TimeSpan.FromMinutes(2));
        Assert.Matches(@"(?m)^msvc: .* Version 19\.1\d\.", toolchains.StandardOutput);
        Assert.Contains("\n  optimized without /Og: with it Visual C++ 14.10 to 14.16 (Visual Studio 2017) compiles correct C wrongly (", TestEnvironment.NormalizeNewlines(toolchains.StandardOutput));
        Assert.DoesNotContain("Visual C++ on this machine", toolchains.StandardOutput);

        // The program prints what .NET prints.
        ProcessResult run = ProcessRunner.Run(commandLine, arguments, environment: environment, timeout: TimeSpan.FromMinutes(5));
        Assert.True(run.ExitCode == 0, $"cs2x ended with {run.ExitCode}:\n{run.Output}");
        Assert.Contains(TestEnvironment.ExpectedOutput(program, BuildOptions.NullChecksOnly), TestEnvironment.NormalizeNewlines(run.StandardOutput));
    }

    [Theory]
    [InlineData("win-10 arm64")]
    [InlineData("win-11 arm64")]
    public void Without_its_compiler_Visual_C_plus_plus_is_refused_for_ARM64_and_says_what_it_found(string name)
    {
        NativePlatform platform = Assert.IsType<NativePlatform>(TestEnvironment.FindPlatform(name));
        TestEnvironment.SkipMissingMsvc("msvc", platform);
        CToolchain? toolchain = CToolchainLocator.Find("msvc", platform);
        Assert.SkipWhen(toolchain == null, "Visual C++ was not found on this machine.");
        Assert.SkipWhen(CToolchainLocator.MsvcSetupFor(platform) != null, "This machine has Visual C++ for ARM64.");

        CBuildResult built = CBuilder.Build(Emit(name), toolchain!);
        Assert.False(built.Success);
        Assert.StartsWith($"msvc cannot build for platform '{name}': this compiler is set up for ", built.Log);
        Assert.Contains("No Visual C++ on this machine has the compiler and the C library for arm64 (found: Visual C++ ", built.Log);
        Assert.DoesNotContain("> ", built.Log);
    }

    [Fact]
    public void The_compilers_of_this_machine_say_what_they_build_for()
    {
        foreach (CToolchain toolchain in CToolchainLocator.FindAll())
        {
            Assert.NotEqual(OperatingSystemFamily.Other, toolchain.OperatingSystem);
            Assert.NotEqual(CpuArchitecture.Other, toolchain.Architecture);
            if (toolchain.OperatingSystem != OperatingSystemFamily.Windows) continue;

            // Every Windows compiler has a known oldest Windows, and a sentence that explains it.
            Assert.NotNull(toolchain.MinimumOperatingSystemVersion);
            Assert.NotEqual("", toolchain.MinimumOperatingSystemReason);
            Assert.Null(toolchain.CannotBuildFor(PlatformCatalog.ForHost(
                OperatingSystemFamily.Windows, new Version(10, 0, 22000), toolchain.Architecture, 64, Endianness.Little)));
        }
    }

    // ---- The collector of a platform: the least allocation between two collections -----------------

    /// <summary>The folder in the collector's cache of the BoehmGC object a build linked, read from the compiler command line.</summary>
    private static string CollectorDirectory(CBuildResult built)
    {
        var matches = System.Text.RegularExpressions.Regex.Matches(built.Log, @"bdwgc-build[\\/]([A-Za-z0-9_.-]+)[\\/]gc\.(o|obj)\b");
        Assert.True(matches.Count > 0, "The build log does not name a BoehmGC object:\n" + built.Log);
        return Path.Combine(Path.GetDirectoryName(CBuilder.FindBoehm()!)!, "bdwgc-build", matches[matches.Count - 1].Groups[1].Value);
    }

    private static void AssertCollectorHasTheLeastAllocation(CBuildResult built, CPlatformSettings platform)
    {
        if (TestEnvironment.Portable)
        {
            // PortableGC is compiled with the program: the command that compiles the program gives it the number.
            string command = built.Log.Substring(built.Log.LastIndexOf("> ", StringComparison.Ordinal));
            Assert.Contains("D" + CBuilder.MinimumAllocationDefine + "=" + platform.PortableMinimumAllocation + " ", command);
            Assert.DoesNotContain("bdwgc", built.Log);
            return;
        }
        string directory = CollectorDirectory(built);
        string readme = File.ReadAllText(Path.Combine(directory, "README.txt"));
        Assert.Contains("D" + CBuilder.MinimumAllocationDefine + "=" + platform.BoehmMinimumAllocation, readme);

        // The object is of the BoehmGC that is fetched now: the cache keeps one per version of the source.
        string? version = CBuilder.BoehmVersion(CBuilder.FindBoehm()!);
        if (version != null) Assert.Contains("Source: bdwgc " + version + "\n", readme);
        Assert.Contains("cs2x_boehm.c", readme);
        string source = File.ReadAllText(Path.Combine(directory, "cs2x_boehm.c"));
        Assert.Contains("#include \"extra/gc.c\"", source);
        Assert.Contains("GC_set_min_bytes_allocd(" + CBuilder.MinimumAllocationDefine + ");", source);
    }

    // ---- The system calls of a platform ---------------------------------------------------------

    /// <summary>
    /// A platform is the system calls of its own version: the runtime chooses what it calls of
    /// Windows when the program is compiled, and never looks a function of a newer Windows up
    /// when it runs to use it where it is there. What an executable imports shows it. The
    /// processors are counted with GetActiveProcessorCount from Windows 7 on and with
    /// GetSystemInfo before it; the AVX registers of a stopped thread are read with the XState
    /// functions from Windows 7 on and not at all before it; and IsWow64Process2 is imported by
    /// a program for Windows 11 and looked up by name by one for an older Windows (the one
    /// lookup that is left, so that a program for Windows 10 sees an ARM64 machine).
    /// </summary>
    [Theory]
    [InlineData("win-xp x64")]
    [InlineData("win-vista x64")]
    [InlineData("win-7 x64")]
    [InlineData("win-8 x64")]
    [InlineData("win-10 x64")]
    [InlineData("win-11 x64")]
    public void A_program_calls_the_functions_of_the_Windows_of_its_platform_and_looks_none_of_a_newer_one_up(string name)
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Needs Windows.");
        NativePlatform platform = Assert.IsType<NativePlatform>(TestEnvironment.FindPlatform(name));
        TestEnvironment.SkipMissingMsvc("msvc", platform);
        CToolchain? toolchain = CToolchainLocator.Find("msvc", platform);
        Assert.SkipWhen(toolchain == null, "Visual C++ was not found on this machine.");
        Assert.SkipWhen(toolchain!.CannotBuildFor(platform) != null, toolchain.CannotBuildFor(platform) ?? "");
        bool seven = platform.OperatingSystemVersion >= new Version(6, 1);
        bool eleven = platform.OperatingSystemVersion >= new Version(10, 0, 22000);

        // A program that counts the processors.
        CCompileResult counts = TestEnvironment.Transpile("C/Processors", COutputMode.SingleFile, BuildOptions.Default, platform: platform);
        Assert.True(counts.Success, "Transpiling failed:\n" + string.Join("\n", counts.Diagnostics));
        string text = File.ReadAllText(Assert.Single(counts.Emit!.SourceFiles));
        Assert.DoesNotContain("\"GetActiveProcessorCount\"", text);
        Assert.DoesNotContain("\"GetNativeSystemInfo\"", text);
        Assert.DoesNotContain("\"GetEnabledXStateFeatures\"", text);
        CBuildResult built = CBuilder.Build(counts.Emit!, toolchain);
        Assert.True(built.Success, $"Building for {platform} failed:\n{built.Log}");
        string[] imports = PortableExecutable.Read(built.ExecutablePath!).Imports.Select(import => import.Function).ToArray();
        Assert.Equal(seven, imports.Contains("GetActiveProcessorCount"));
        Assert.Equal(!seven, imports.Contains("GetSystemInfo"));
        Assert.Contains("GetNativeSystemInfo", imports);
        Assert.Equal(eleven, imports.Contains("IsWow64Process2"));

        // A program for another processor than this machine's is built and not run (TestEnvironment.RunsHere): it ends itself there.
        if (TestEnvironment.RunsHere(platform))
        {
            ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
            Assert.Equal(0, run.ExitCode);
            int counted = int.Parse(run.StandardOutput.Trim(), System.Globalization.CultureInfo.InvariantCulture);
            // GetSystemInfo counts the processors of one group, 64 at most; this machine has one group unless it has more than 64.
            Assert.Equal(seven ? Environment.ProcessorCount : Math.Min(64, Environment.ProcessorCount), counted);
        }

        // A program with threads, whose collector reads the registers of a thread it has stopped.
        if (!TestEnvironment.Portable) return;
        CCompileResult threads = TestEnvironment.Transpile("Threads/ThreadGarbage", COutputMode.SingleFile, BuildOptions.Default, platform: platform, threads: ThreadSetup.Native);
        Assert.True(threads.Success, "Transpiling failed:\n" + string.Join("\n", threads.Diagnostics));
        CBuildResult collected = CBuilder.Build(threads.Emit!, toolchain);
        Assert.True(collected.Success, $"Building for {platform} failed:\n{collected.Log}");
        imports = PortableExecutable.Read(collected.ExecutablePath!).Imports.Select(import => import.Function).ToArray();
        foreach (string function in new[] { "GetEnabledXStateFeatures", "InitializeContext", "SetXStateFeaturesMask", "GetXStateFeaturesMask", "LocateXStateFeature" })
        {
            Assert.Equal(seven, imports.Contains(function));
        }
        Assert.Contains("GetThreadContext", imports);
    }

    /// <summary>
    /// A 64-bit integer as a float is the float nearest to it, rounded once. Visual C++ before
    /// Visual Studio 2022 rounds some numbers twice (cs2x_runtime.h, "A 64-bit integer as a
    /// float"): 14.29 for x64 where its optimizer computes the conversion, 14.16 for x64 at run
    /// time for an unsigned number from 2^63 up. So generated code writes a function of the
    /// runtime for the conversion, and each Windows platform, built with the Visual C++ of its
    /// time, prints what every other compiler prints.
    /// </summary>
    [Theory]
    [InlineData("win-xp x64")]
    [InlineData("win-vista x64")]
    [InlineData("win-7 x64")]
    [InlineData("win-8 x64")]
    [InlineData("win-10 x64")]
    [InlineData("win-11 x64")]
    public void A_64_bit_integer_as_a_float_is_rounded_once_with_the_Visual_Cpp_of_every_platform(string name)
    {
        NativePlatform platform = Assert.IsType<NativePlatform>(TestEnvironment.FindPlatform(name));
        CCompileResult compiled = TestEnvironment.Transpile("C/LongToFloat", COutputMode.SingleFile, BuildOptions.Default, platform: platform);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        string text = TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(compiled.Emit!.SourceFiles)));

        // The conversion C# makes without a cast, in a return and in an operand, and the one the program wrote.
        Assert.Contains("static cs2x_single Program_OfLong(cs2x_int64 value)\n{\n    return cs2x_single_of_int64(value);\n}\n", text);
        Assert.Contains("static cs2x_single Program_OfULong(cs2x_uint64 value)\n{\n    return cs2x_single_of_uint64(value);\n}\n", text);
        Assert.Contains("(1.0f * cs2x_single_of_int64(half)) + 0.0f", text);

        // The conversion of C but for the Visual C++ that rounds twice, which gets the function.
        Assert.Contains("#if defined(_MSC_VER) && !defined(__clang__) && _MSC_VER < 1930\n#define CS2X_SINGLE_OF_INT64_BY_HAND 1\n#else\n" +
            "#define cs2x_single_of_int64(value) ((cs2x_single)(value))\n#define cs2x_single_of_uint64(value) ((cs2x_single)(value))\n#endif\n", text);

        Assert.SkipUnless(OperatingSystem.IsWindows(), "Needs Windows to build with Visual C++.");
        TestEnvironment.SkipMissingMsvc("msvc", platform);
        CToolchain? toolchain = CToolchainLocator.Find("msvc", platform);
        Assert.SkipWhen(toolchain == null, "Visual C++ was not found on this machine.");
        Assert.SkipWhen(toolchain!.CannotBuildFor(platform) != null, toolchain.CannotBuildFor(platform) ?? "");
        Assert.SkipUnless(TestEnvironment.RunsHere(platform), $"This machine does not run a program for {platform}.");
        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain);
        Assert.True(built.Success, $"Building for {platform} failed:\n{built.Log}");
        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.Equal(TestEnvironment.ExpectedOutput("C/LongToFloat", BuildOptions.Default), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.Equal(0, run.ExitCode);
    }

    /// <summary>
    /// A build with AVX is refused for a Windows before Windows 7, which keeps no AVX registers
    /// for a thread, and the collector of a program for such a Windows reads none.
    /// </summary>
    [Theory]
    [InlineData("win-xp", "x64", "x86-64-v3", false)]
    [InlineData("win-vista", "x64", "x86-64-v4", false)]
    [InlineData("win-vista", "x64", "x86-64-v2", true)]
    [InlineData("win-xp", "x64", "x86-64-v1", true)]
    [InlineData("win-7", "x64", "x86-64-v3", true)]
    [InlineData("win-8", "x64", "x86-64-v4", true)]
    public void A_build_with_AVX_is_for_Windows_7_and_later(string name, string processor, string level, bool allowed)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "platforms", $"avx-{name}-{level}");
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        TestEnvironment.CommandLineResult result = TestEnvironment.CommandLine(
            TestEnvironment.ProgramDirectory("Apps/HelloWorld"), "-o", directory, "--output-type", "exe-source", "--platform", name, "--arch", processor, "--simd-level", level);
        if (allowed)
        {
            Assert.Equal(0, result.ExitCode);
            return;
        }
        Assert.NotEqual(0, result.ExitCode);
        Assert.Contains(
            $"cs2x: a program built for the SIMD level {level} has AVX instructions, and platform '{name} {processor}' is a Windows that does not keep the AVX registers of a thread: " +
            "Windows 7 with Service Pack 1 is the first that does. Build for the level x86-64-v2, or for a later Windows (--platform win-7).", result.Error);
    }

    // ---- The Visual C++ of a platform ------------------------------------------------------------

    /// <summary>
    /// Each Windows platform is built with the Visual C++ of its time: Visual Studio 2017 for
    /// Windows XP (its Windows XP setup) and Vista, Visual Studio 2019 for Windows 7 and 8, and
    /// the newest Visual C++ of the machine for Windows 10 and 11. A machine without it builds
    /// the platform with another one and says which Visual Studio is missing.
    /// </summary>
    [Theory]
    [InlineData("win-xp x86", "Visual Studio 2017", 10, 19)]
    [InlineData("win-xp x64", "Visual Studio 2017", 10, 19)]
    [InlineData("win-vista x64", "Visual Studio 2017", 10, 19)]
    [InlineData("win-vista x86", "Visual Studio 2017", 10, 19)]
    [InlineData("win-7 x64", "Visual Studio 2019", 20, 29)]
    [InlineData("win-7 x86", "Visual Studio 2019", 20, 29)]
    [InlineData("win-8 x64", "Visual Studio 2019", 20, 29)]
    [InlineData("win-8 x86", "Visual Studio 2019", 20, 29)]
    [InlineData("win-10 x64", null, 0, 0)]
    [InlineData("win-10 x86", null, 0, 0)]
    [InlineData("win-10 arm64", null, 0, 0)]
    [InlineData("win-11 x64", null, 0, 0)]
    [InlineData("win-11 arm64", null, 0, 0)]
    [InlineData("linux-standard-6 x64", null, 0, 0)]
    [InlineData("macos-11 arm64", null, 0, 0)]
    [InlineData("wasm-2.0", null, 0, 0)]
    public void Each_Windows_platform_has_the_Visual_Studio_of_its_time(string name, string? product, int first, int last)
    {
        Platform platform = TestEnvironment.FindPlatform(name)!;
        MsvcSetup.Choice? choice = MsvcSetup.ChoiceFor(platform);
        if (product == null)
        {
            // The newest Visual C++ of the machine, which is no choice of one.
            Assert.Null(choice);
            if (OperatingSystem.IsWindows() && platform is NativePlatform { OperatingSystem: OperatingSystemFamily.Windows } newest && CToolchainLocator.Find("msvc", newest) is { } found && found.CannotBuildFor(newest) == null)
            {
                Assert.Null(found.ChoiceNote);
                Assert.Equal(CToolchainLocator.MsvcSetups.Where(setup => !setup.WindowsXP && setup.Architecture == newest.Architecture).Max(setup => setup.CompilerVersion), found.MsvcVersion);
            }
            return;
        }

        NativePlatform native = Assert.IsType<NativePlatform>(platform);
        Assert.NotNull(choice);
        Assert.Equal(product, choice!.Product);
        Assert.Equal(first, choice.FirstMinor);
        Assert.Equal(last, choice.LastMinor);
        Assert.Equal("Visual C++ 14." + (first / 10) + "x", choice.Toolsets);
        bool xp = name.StartsWith("win-xp ", StringComparison.Ordinal);
        string missing =
            $"Platform '{native.Name}' is built with {product} ({choice.Toolsets})" + (xp ? " with its Windows XP setup ('C++ Windows XP Support for VS 2017 (v141) tools')" : "") +
            $", and this machine does not have it for {native.Variant}: it is installed with the Visual Studio Installer.";
        Assert.Equal(missing, choice.Missing(native));

        // On this machine: the compiler of the platform is that Visual Studio where the machine has it, and another one with a note where it does not.
        if (!OperatingSystem.IsWindows() || CToolchainLocator.Find("msvc", native) is not { } toolchain || toolchain.CannotBuildFor(native) != null) return;
        bool has = CToolchainLocator.MsvcSetups.Any(setup => choice.Is(setup, native));
        if (has)
        {
            Assert.InRange(toolchain.MsvcVersion, 1900 + first, 1900 + last);
            Assert.Equal(xp, toolchain.Setup.Contains("Windows XP", StringComparison.Ordinal));
            Assert.Null(toolchain.ChoiceNote);
        }
        else
        {
            Assert.NotInRange(toolchain.MsvcVersion, 1900 + first, 1900 + last);
            Assert.StartsWith(missing + " The program is built with Visual C++ ", toolchain.ChoiceNote);
            Assert.EndsWith(" instead.", toolchain.ChoiceNote);
        }
    }

    [Theory]
    [InlineData("clang", null)]
    [InlineData("msvc", null)]
    [InlineData("msvc", "win-10 x86")]
    [InlineData("msvc", "win-xp x86")]
    [InlineData("msvc", "win-xp x64")]
    [InlineData("msvc", "win-vista x64")]
    [InlineData("msvc", "win-7 x64")]
    [InlineData("msvc", "win-8 x64")]
    public void A_program_for_Windows_collects_about_once_per_megabyte_it_allocates(string compiler, string? name)
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Needs Windows to run a program built for it.");
        NativePlatform? platform = name == null ? null : Assert.IsType<NativePlatform>(TestEnvironment.FindPlatform(name));
        CCompileResult compiled = TestEnvironment.Transpile("Platforms/Collections", COutputMode.SingleFile, BuildOptions.Default, platform: platform);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        CEmitResult emit = compiled.Emit!;
        TestEnvironment.SkipMissingMsvc(compiler, platform);
        CToolchain? toolchain = CToolchainLocator.Find(compiler, emit.PlatformSettings.Platform);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");
        Assert.SkipWhen(toolchain!.CannotBuildFor(emit.PlatformSettings.Platform) != null, $"'{compiler}' does not build for {emit.PlatformSettings.Platform.FullName}.");

        Assert.Equal(1024 * 1024, emit.PlatformSettings.PortableMinimumAllocation);
        Assert.Equal(1024 * 1024, emit.PlatformSettings.BoehmMinimumAllocation);
        CBuildResult built = CBuilder.Build(emit, toolchain);
        Assert.True(built.Success, $"Building with {compiler} failed:\n{built.Log}");
        AssertCollectorHasTheLeastAllocation(built, emit.PlatformSettings);

        // The setting is the collector's: the program's C says nothing about it.
        string text = string.Concat(emit.SourceFiles.Select(File.ReadAllText));
        Assert.DoesNotContain("min_bytes_allocd", text);
        if (TestEnvironment.Portable)
        {
            // PortableGC is part of that C, with its own rule in it for a build that names no number: the platform's is not in the program.
            Assert.Contains("#if !defined(" + CBuilder.MinimumAllocationDefine + ")", text);
            Assert.DoesNotContain(emit.PlatformSettings.PortableMinimumAllocation!.Value.ToString(System.Globalization.CultureInfo.InvariantCulture), text);
        }
        else
        {
            Assert.DoesNotContain(CBuilder.MinimumAllocationDefine, text);
            Assert.DoesNotContain(CBuilder.MinimumAllocationDefine, built.Log.Substring(built.Log.LastIndexOf("> ", StringComparison.Ordinal)));
        }

        // A program for another processor than this machine's is built with the number and not run (TestEnvironment.RunsHere).
        if (!TestEnvironment.RunsHere(platform))
        {
            TestEnvironment.AssertRefusesToRun(built, platform!);
            return;
        }

        // 128 MB of arrays of 1 KB that die at once: 117 collections, measured, where the
        // collector's own rule takes 1,033.
        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.Equal(0, run.ExitCode);
        string[] lines = TestEnvironment.NormalizeNewlines(run.StandardOutput).Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(2, lines.Length);
        Assert.Equal("131072", lines[0]);
        // (A test run that asks PortableGC to collect at every n-th allocation gets far more collections than any rule gives.)
        if (TestEnvironment.Portable && TestEnvironment.CollectorStress > 0) Assert.True(int.Parse(lines[1]) > 250, "Stress mode: " + lines[1] + " collections.");
        else Assert.InRange(int.Parse(lines[1]), 60, 250);
    }

    [Theory]
    [InlineData("clang", "native")]
    [InlineData("msvc", "native")]
    [InlineData("clang", "stackful")]
    [InlineData("msvc", "stackful")]
    public void The_collectors_for_threads_have_the_least_allocation_of_the_platform_too(string compiler, string threads)
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Needs a Windows platform.");
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");
        Assert.SkipWhen(toolchain!.CannotBuildFor(PlatformCatalog.Host()) != null, $"'{compiler}' does not build for this machine.");
        ThreadSetup.SkipEmulationForPC(ThreadSetup.Parse(threads));

        // A copy of its own: the thread tests build the same program with the same compiler, in their own folder, while this runs.
        CCompileResult compiled = TestEnvironment.Transpile("Threads/ThreadGarbage", COutputMode.SingleFile, BuildOptions.Default, "least", threads: ThreadSetup.Parse(threads));
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain);
        Assert.True(built.Success, $"Building with {compiler} failed:\n{built.Log}");
        AssertCollectorHasTheLeastAllocation(built, compiled.Emit!.PlatformSettings);
        if (TestEnvironment.Portable) return;
        Assert.Contains(threads == "native" ? CEmitter.CollectorThreadsDefine : CEmitter.CollectorSmallClearStackDefine, File.ReadAllText(Path.Combine(CollectorDirectory(built), "README.txt")));
    }
}

/// <summary>What the tests read from a Windows executable: its CPU, the Windows versions in its header, and what it imports.</summary>
internal sealed class PortableExecutable
{
    private PortableExecutable(int machine, Version operatingSystemVersion, Version subsystemVersion, IReadOnlyList<(string Library, string Function)> imports)
    {
        Machine = machine;
        OperatingSystemVersion = operatingSystemVersion;
        SubsystemVersion = subsystemVersion;
        Imports = imports;
    }

    /// <summary>0x014C for x86, 0x8664 for x64.</summary>
    public int Machine { get; }

    public Version OperatingSystemVersion { get; }

    /// <summary>Windows does not start a program whose subsystem version is newer than itself.</summary>
    public Version SubsystemVersion { get; }

    /// <summary>Every function the program needs the system to have before it starts.</summary>
    public IReadOnlyList<(string Library, string Function)> Imports { get; }

    public static PortableExecutable Read(string path)
    {
        byte[] data = File.ReadAllBytes(path);
        int signature = BitConverter.ToInt32(data, 0x3C);
        Assert.Equal(0x00004550u, BitConverter.ToUInt32(data, signature)); // "PE\0\0"

        // The file header (20 bytes) follows the signature (4 bytes), then the optional header.
        int machine = BitConverter.ToUInt16(data, signature + 4);
        int sectionCount = BitConverter.ToUInt16(data, signature + 6);
        int optionalSize = BitConverter.ToUInt16(data, signature + 20);
        int optional = signature + 24;
        bool wide = BitConverter.ToUInt16(data, optional) == 0x20B; // PE32+: 64-bit

        // The version fields are at the same offsets in 32-bit and 64-bit executables.
        var operatingSystem = new Version(BitConverter.ToUInt16(data, optional + 40), BitConverter.ToUInt16(data, optional + 42));
        var subsystem = new Version(BitConverter.ToUInt16(data, optional + 48), BitConverter.ToUInt16(data, optional + 50));

        int sections = optional + optionalSize;
        int Offset(uint address)
        {
            for (int i = 0; i < sectionCount; i++)
            {
                int section = sections + i * 40;
                uint size = Math.Max(BitConverter.ToUInt32(data, section + 8), BitConverter.ToUInt32(data, section + 16));
                uint start = BitConverter.ToUInt32(data, section + 12);
                if (address >= start && address < start + size) return (int)(address - start + BitConverter.ToUInt32(data, section + 20));
            }
            throw new InvalidDataException("An address of the executable is outside its sections.");
        }
        string Text(int offset)
        {
            int end = offset;
            while (data[end] != 0) end++;
            return System.Text.Encoding.ASCII.GetString(data, offset, end - offset);
        }

        // The import directory is the second data directory.
        var imports = new List<(string, string)>();
        uint directory = BitConverter.ToUInt32(data, optional + (wide ? 112 : 96) + 8);
        if (directory != 0)
        {
            for (int entry = Offset(directory); BitConverter.ToUInt32(data, entry + 12) != 0; entry += 20)
            {
                string library = Text(Offset(BitConverter.ToUInt32(data, entry + 12)));
                uint lookup = BitConverter.ToUInt32(data, entry);
                if (lookup == 0) lookup = BitConverter.ToUInt32(data, entry + 16);
                for (int thunk = Offset(lookup); ; thunk += wide ? 8 : 4)
                {
                    ulong value = wide ? BitConverter.ToUInt64(data, thunk) : BitConverter.ToUInt32(data, thunk);
                    if (value == 0) break;
                    bool ordinal = (value & (wide ? 0x8000000000000000UL : 0x80000000UL)) != 0;
                    imports.Add((library, ordinal ? "#" + (value & 0xFFFF) : Text(Offset((uint)value) + 2)));
                }
            }
        }
        return new PortableExecutable(machine, operatingSystem, subsystem, imports);
    }
}
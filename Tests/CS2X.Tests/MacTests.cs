using CS2X.Core.Platforms;
using CS2X.Core.Tools;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// macOS as a platform of the C target (AGENTS.md, "Targets and Platforms"; DOCS.md,
/// "Platforms" and "Compilers"): the two profiles, what the C target decides for them, and the
/// one compiler, the Clang of Apple's build tools, which builds for both processors of a Mac.
/// These tests need no Mac: they ask the catalog, the settings and the rules of the compilers.
/// What runs on a Mac is in <see cref="MacStartTests"/> and <see cref="MacAppTests"/>, and in
/// the tests of every platform, which on a Mac build and run for it (the Clang classes).
/// </summary>
public sealed class MacPlatformTests
{
    private static NativePlatform Intel => Assert.IsType<NativePlatform>(TestEnvironment.FindPlatform("macos-11 x64"));
    private static NativePlatform Silicon => Assert.IsType<NativePlatform>(TestEnvironment.FindPlatform("macos-11 arm64"));

    /// <summary>The Clang of Apple's build tools as it is found on a Mac with an Intel processor, without the machine.</summary>
    private static CToolchain AppleClang => new(CCompilerKind.Clang, "/usr/bin/clang", "Apple clang version 17.0.0 (clang-1700.4.4.1)", null)
    {
        Triple = "x86_64-apple-darwin25.6.0",
        OperatingSystem = OperatingSystemFamily.MacOS,
        Architecture = CpuArchitecture.X64,
        OtherArchitectures = new[] { CpuArchitecture.Arm64 },
        MinimumOperatingSystemVersion = new Version(10, 13),
        MinimumOperatingSystemReason = "the macOS SDK 26.1 of Apple's build tools on this machine names as the oldest macOS it is for (macOS 10.13)."
    };

    [Fact]
    public void The_profiles_are_macOS_11_for_the_two_processors_of_a_Mac()
    {
        Assert.Equal("macos-11", Intel.Name);
        Assert.Equal("macos-11", Silicon.Name);
        Assert.Equal("macos-11 x64", Intel.FullName);
        Assert.Equal("macos-11 arm64", Silicon.FullName);
        Assert.Same(Intel, PlatformCatalog.Find("MacOS-11", CpuArchitecture.X64));
        Assert.Same(Silicon, PlatformCatalog.Find("MACOS-11", CpuArchitecture.Arm64));
        Assert.Equal(new[] { CpuArchitecture.X64, CpuArchitecture.Arm64 }, PlatformCatalog.ArchitecturesOf("macos-11"));
        foreach (string name in new[] { "macos", "macos-11-x64", "macos-10.15", "macos-10.15 x64", "macos-16", "macos-25", "macos-28", "macos-27 x64", "macos-11 x86", "macos-11 riscv64", "macos-standard", "mac-11", "osx-11", "darwin-20" })
        {
            Assert.Null(TestEnvironment.FindPlatform(name));
        }

        foreach (NativePlatform platform in new[] { Intel, Silicon })
        {
            Assert.Equal("macos", platform.Family);
            Assert.Equal("11", platform.Version);
            Assert.Equal(new Version(11, 0, 0), platform.OperatingSystemVersion);
            Assert.Equal(OperatingSystemFamily.MacOS, platform.OperatingSystem);
            Assert.Equal(ExecutableFormat.MachO, platform.ExecutableFormat);
            Assert.Equal(64, platform.PointerBits);
            Assert.Equal(Endianness.Little, platform.Endianness);
            Assert.Equal(SystemKind.Standard, platform.SystemKind);
            Assert.Equal(ThreadSupport.Preemptive, platform.Threads);

            // Apple names no instruction set for a Mac: none is claimed.
            Assert.Empty(platform.CpuFeatures);
            Assert.Contains("Apple", Assert.Single(platform.Sources));
            Assert.Null(PlatformCatalog.EmbeddedLike(platform));
        }
        Assert.Equal(CpuArchitecture.X64, Intel.Architecture);
        Assert.Equal("x64", Intel.Variant);
        Assert.Equal("macOS 11, x64", Intel.Description);
        Assert.Equal(CpuArchitecture.Arm64, Silicon.Architecture);
        Assert.Equal("arm64", Silicon.Variant);
        Assert.Equal("macOS 11, arm64", Silicon.Description);
    }

    /// <summary>
    /// Every macOS from 11 on is a platform, named by its version, which is the oldest macOS a
    /// program for it starts on. Apple went from version 15 to version 26, and macOS 26 is the
    /// last one for a Mac with an Intel processor, so macos-27 is for ARM64 alone. The profiles
    /// differ in nothing but the version: the oldest macOS Clang is told, and the macOS the
    /// program compares with the one it is started on.
    /// </summary>
    [Fact]
    public void Every_macOS_from_11_to_27_is_a_platform_and_macOS_27_is_for_ARM64_only()
    {
        Assert.Equal(
            new[] { "macos-11", "macos-12", "macos-13", "macos-14", "macos-15", "macos-26", "macos-27" },
            PlatformCatalog.Names.Where(name => name.StartsWith("macos-", StringComparison.Ordinal)));

        CPlatformSettings first = CPlatformSettings.For(Intel);
        foreach (int version in new[] { 11, 12, 13, 14, 15, 26, 27 })
        {
            string name = "macos-" + version;
            Assert.Equal(version == 27 ? new[] { CpuArchitecture.Arm64 } : new[] { CpuArchitecture.X64, CpuArchitecture.Arm64 }, PlatformCatalog.ArchitecturesOf(name));
            foreach (CpuArchitecture processor in PlatformCatalog.ArchitecturesOf(name))
            {
                NativePlatform platform = Assert.IsType<NativePlatform>(PlatformCatalog.Find(name, processor));
                string architecture = PlatformCatalog.ArchitectureName(processor);
                Assert.Equal(name + " " + architecture, platform.FullName);
                Assert.Equal($"macOS {version}, {architecture}", platform.Description);
                Assert.Equal(new Version(version, 0, 0), platform.OperatingSystemVersion);
                Assert.Equal(OperatingSystemFamily.MacOS, platform.OperatingSystem);
                Assert.Empty(platform.CpuFeatures);
                Assert.Null(platform.Edition);

                // Clang is told that macOS, and the program is told it too, for the check when it starts.
                string triple = processor == CpuArchitecture.X64 ? "x86_64" : "arm64";
                Assert.Equal(new[] { $"--target={triple}-apple-macos{version}.0" }, CBuilder.SystemOptions(AppleClang, platform));
                CPlatformSettings settings = CPlatformSettings.For(platform);
                Assert.Contains("CS2X_MACOS_VERSION=" + version, settings.Defines);
                Assert.Equal(first.Standard, settings.Standard);
                Assert.Equal(first.HasNativeThreads, settings.HasNativeThreads);
                Assert.Equal(first.HasStackScan, settings.HasStackScan);
                Assert.Equal(first.AllowsThreadEmulation, settings.AllowsThreadEmulation);
                Assert.Equal(first.PortableMinimumAllocation, settings.PortableMinimumAllocation);
                Assert.True(PlatformCatalog.AllowsBoehm(platform));
            }
        }
        Assert.Null(PlatformCatalog.Find("macos-27", CpuArchitecture.X64));
    }

    [Theory]
    [InlineData("11.0", CpuArchitecture.X64, "macos-11 x64")]
    [InlineData("11.7.10", CpuArchitecture.X64, "macos-11 x64")]
    [InlineData("12.7.6", CpuArchitecture.X64, "macos-12 x64")]
    [InlineData("13.0", CpuArchitecture.X64, "macos-13 x64")]
    [InlineData("15.6", CpuArchitecture.X64, "macos-15 x64")]
    [InlineData("26.7.3", CpuArchitecture.X64, "macos-26 x64")]
    [InlineData("11.0", CpuArchitecture.Arm64, "macos-11 arm64")]
    [InlineData("14.0", CpuArchitecture.Arm64, "macos-14 arm64")]
    [InlineData("26.0", CpuArchitecture.Arm64, "macos-26 arm64")]
    [InlineData("27.2.1", CpuArchitecture.Arm64, "macos-27 arm64")]
    [InlineData("28.0", CpuArchitecture.Arm64, "macos-27 arm64")] // a macOS newer than every platform is the newest one
    public void A_Mac_is_the_profile_of_its_macOS_and_its_processor_from_macOS_11_on(string version, CpuArchitecture architecture, string name)
    {
        Assert.Same(TestEnvironment.FindPlatform(name), PlatformCatalog.ForHost(OperatingSystemFamily.MacOS, Version.Parse(version), architecture, 64, Endianness.Little));
    }

    [Fact]
    public void A_Mac_with_an_older_macOS_describes_itself_and_is_a_macOS_all_the_same()
    {
        NativePlatform older = PlatformCatalog.ForHost(OperatingSystemFamily.MacOS, new Version(10, 15, 7), CpuArchitecture.X64, 64, Endianness.Little);
        Assert.Equal("macos-10.15 x64", older.FullName);
        Assert.Equal("this machine (macOS 10.15, x64); CS2X has no profile for it", older.Description);
        Assert.Null(TestEnvironment.FindPlatform(older.FullName));
        Assert.Empty(older.CpuFeatures);
        Assert.Equal(ExecutableFormat.MachO, older.ExecutableFormat);

        CPlatformSettings settings = CPlatformSettings.For(older);
        Assert.True(settings.HasStackScan && settings.HasNativeThreads && settings.HasThreadSuspend && settings.ChecksProcessorAtStart);
        Assert.False(settings.AllowsThreadEmulation);
        Assert.Equal(new[] { "--target=x86_64-apple-macos10.15" }, CBuilder.SystemOptions(AppleClang, older));
        Assert.Null(AppleClang.CannotBuildFor(older));
        Assert.Null(AppleClang.OlderPlatformNote(older));

        // A platform below the oldest macOS the SDK of the tools names is built all the same, for the macOS of the platform,
        // and cs2x says so: the version of a platform is the oldest system the program is for, never a reason to refuse
        // newer tools. (The Xcode of a new macOS names a newer oldest macOS; its Clang still takes the older target.)
        NativePlatform tooOld = PlatformCatalog.ForHost(OperatingSystemFamily.MacOS, new Version(10, 12), CpuArchitecture.X64, 64, Endianness.Little);
        Assert.Null(AppleClang.CannotBuildFor(tooOld));
        Assert.Equal(new[] { "--target=x86_64-apple-macos10.12" }, CBuilder.SystemOptions(AppleClang, tooOld));
        Assert.Equal(
            "platform 'macos-10.12 x64' is older than what the macOS SDK 26.1 of Apple's build tools on this machine names as the oldest macOS it is for (macOS 10.13). " +
            "The program is built for macOS 10.12 and later all the same, as the platform says: Apple's Clang takes that target, and Apple no longer tests this SDK on a macOS that old.",
            AppleClang.OlderPlatformNote(tooOld));
    }

    [Fact]
    public void The_platforms_of_macOS_are_built_with_tools_whose_SDK_names_a_newer_macOS()
    {
        // Xcode 27 on an ARM64 Mac: its SDK names macOS 12.0, and the platforms are macOS 11.
        var newer = new CToolchain(CCompilerKind.Clang, "/usr/bin/clang", "Apple clang version 21.0.0", null)
        {
            Triple = "arm64-apple-darwin27.3.0",
            OperatingSystem = OperatingSystemFamily.MacOS,
            Architecture = CpuArchitecture.Arm64,
            OtherArchitectures = new[] { CpuArchitecture.X64 },
            MinimumOperatingSystemVersion = new Version(12, 0),
            MinimumOperatingSystemReason = "the macOS SDK 27.3 of Apple's build tools on this machine names as the oldest macOS it is for (macOS 12.0)."
        };
        foreach (NativePlatform platform in new[] { Intel, Silicon })
        {
            Assert.Null(newer.CannotBuildFor(platform));
            Assert.StartsWith($"platform '{platform.FullName}' is older than what the macOS SDK 27.3 ", newer.OlderPlatformNote(platform));
            Assert.Contains("The program is built for macOS 11.0 and later all the same", newer.OlderPlatformNote(platform));
        }
        Assert.Equal(new[] { "--target=arm64-apple-macos11.0" }, CBuilder.SystemOptions(newer, Silicon));
        Assert.Null(newer.OlderPlatformNote(TestEnvironment.FindPlatform("linux-standard-6 x64")!));
        Assert.Null(AppleClang.OlderPlatformNote(Intel));
    }

    [Fact]
    public void The_C_target_decides_the_same_for_both_processors()
    {
        foreach (NativePlatform platform in new[] { Intel, Silicon })
        {
            CPlatformSettings settings = CPlatformSettings.For(platform);
            Assert.Equal(CStandard.C11, settings.Standard);

            // Nothing is asked of the headers of macOS, which declare what the system has unless they are told not to, and there is no subsystem version.
            // The one macro is the macOS of the platform, which the program compares with the macOS it is started on.
            Assert.Equal(new[] { "CS2X_MACOS_VERSION=11" }, settings.Defines);
            Assert.Null(settings.SubsystemVersion);

            // The collector reads the stacks and the registers, and stops a thread by suspending it, as on Windows.
            Assert.True(settings.HasStackScan);
            Assert.True(settings.MarksStackInMain);
            Assert.True(settings.HasThreadSuspend);

            // Real threads, and nothing else: no emulation of any kind, so no stack switch is written for it.
            Assert.Equal(ThreadSupport.Preemptive, settings.Threads);
            Assert.True(settings.HasNativeThreads);
            Assert.False(settings.AllowsThreadEmulation);
            Assert.False(settings.HasStackSwitch);

            Assert.True(settings.ChecksProcessorAtStart);
            Assert.Equal(1024 * 1024, settings.PortableMinimumAllocation);
            Assert.Null(settings.BoehmMinimumAllocation);
            Assert.Equal(CCollectionLayout.Speed, settings.Collections);

            // BoehmGC is allowed, and is built without memory that can be executed, which macOS on Apple silicon does not give a program.
            Assert.True(PlatformCatalog.AllowsBoehm(platform));
            Assert.Equal(new[] { "NO_EXECUTE_PERMISSION" }, settings.BoehmDefines);
        }
        foreach (Platform other in PlatformCatalog.All.Where(platform => CPlatformSettings.Supports(platform) && platform.Family != "macos"))
        {
            Assert.Empty(CPlatformSettings.For(other).BoehmDefines);
        }
    }

    [Fact]
    public void The_one_Clang_of_Apple_builds_for_both_processors_and_is_told_which_Mac_the_program_is_for()
    {
        CToolchain clang = AppleClang;
        Assert.Null(clang.CannotBuildFor(Intel));
        Assert.Null(clang.CannotBuildFor(Silicon));

        // The processor and the oldest macOS, as one target; BoehmGC is built with the same.
        Assert.Equal(new[] { "--target=x86_64-apple-macos11.0" }, CBuilder.SystemOptions(clang, Intel));
        Assert.Equal(new[] { "--target=arm64-apple-macos11.0" }, CBuilder.SystemOptions(clang, Silicon));
        Assert.Equal("x86_64-apple-macos11.0", CToolchainLocator.AppleTarget(Intel));
        Assert.Equal("arm64-apple-macos11.0", CToolchainLocator.AppleTarget(Silicon));
        Assert.Null(CToolchainLocator.AppleTarget(TestEnvironment.FindPlatform("linux-standard-6 x64")!));
        Assert.Null(CToolchainLocator.AppleTarget(TestEnvironment.FindPlatform("win-11 arm64")!));
        Assert.Null(CToolchainLocator.AppleTarget(TestEnvironment.FindPlatform("wasm-2.0")!));

        // No feature of a processor is named: the compiler builds for what every Mac of that processor has. ARM64 keeps a
        // multiplication and an addition apart, as every processor but x64 does.
        Assert.Empty(CBuilder.CpuOptions(clang, Intel));
        Assert.Equal(new[] { "-ffp-contract=off" }, CBuilder.CpuOptions(clang, Silicon));
        Assert.Empty(CBuilder.SubsystemOptions(clang, CPlatformSettings.For(Intel)));

        // POSIX threads are in the library every macOS program is linked with.
        Assert.Empty(CBuilder.ThreadOptions(clang, Silicon, CThreadModel.Native));
        Assert.Equal(new[] { "-std=c11", "-pedantic-errors" }, CBuilder.StandardOptions(clang, CPlatformSettings.For(Intel).Standard));

        // It is a compiler for macOS and for nothing else.
        Assert.Equal(
            "clang cannot build for platform 'linux-standard-6 x64': this compiler produces programs for macOS, the platform is Linux with a standard kernel and C library, as on a PC, kernel 6 and later, x64.",
            clang.CannotBuildFor(TestEnvironment.FindPlatform("linux-standard-6 x64")!));
        Assert.StartsWith("clang cannot build for platform 'win-11 arm64': this compiler produces programs for macOS, ", clang.CannotBuildFor(TestEnvironment.FindPlatform("win-11 arm64")!));

        // Every other compiler builds for the processor it was found for, as before.
        var linuxClang = new CToolchain(CCompilerKind.Clang, "clang", "clang version 21.1.8", null) { Triple = "x86_64-redhat-linux-gnu", OperatingSystem = OperatingSystemFamily.Linux, Architecture = CpuArchitecture.X64 };
        Assert.Empty(linuxClang.OtherArchitectures);
        Assert.Empty(CBuilder.SystemOptions(linuxClang, TestEnvironment.FindPlatform("linux-standard-6 x64")!));
        Assert.Equal(
            "clang cannot build for platform 'macos-11 x64': this compiler produces programs for Linux, the platform is macOS 11, x64.",
            linuxClang.CannotBuildFor(Intel));
    }

    [Theory]
    [InlineData("macos-11 x64", "x86_64-apple-macos11.0")]
    [InlineData("macos-11 arm64", "arm64-apple-macos11.0")]
    public void The_command_that_compiles_a_program_names_the_Mac_it_is_for(string name, string target)
    {
        // A compiler that is not there: the build fails, and its log begins with the command it would have run.
        NativePlatform platform = Assert.IsType<NativePlatform>(TestEnvironment.FindPlatform(name));
        var absent = new CToolchain(CCompilerKind.Clang, Path.Combine(TestEnvironment.ArtifactsDirectory, "no-such-compiler", "clang"), "none", null)
        {
            OperatingSystem = OperatingSystemFamily.MacOS,
            Architecture = CpuArchitecture.X64,
            OtherArchitectures = new[] { CpuArchitecture.Arm64 }
        };
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "platforms", "mac-command-" + TestEnvironment.PathName(name));
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        // With PortableGC in every test run: BoehmGC would be built first, and the log would begin with that.
        CCompileResult compiled = CCompiler.Compile(
            TestEnvironment.ProgramDirectory("Threads/ThreadBasics"), directory, new CEmitterOptions { Platform = platform });
        Assert.True(compiled.Success, string.Join("\n", compiled.Diagnostics));

        CBuildResult built = CBuilder.Build(compiled.Emit!, absent);
        Assert.False(built.Success);
        string log = TestEnvironment.NormalizeNewlines(built.Log);
        Assert.StartsWith("> ", log);
        string command = log.Substring(0, log.IndexOf('\n'));
        Assert.Contains(" -std=c11 -pedantic-errors --target=" + target + " ", command);
        Assert.Contains(" -O2 ", command);

        // Nothing for threads, nothing for a subsystem, no feature of a processor, and no feature macro for the headers.
        Assert.DoesNotContain("-pthread", command);
        Assert.DoesNotContain("-march", command);
        Assert.DoesNotContain("-m64", command);
        Assert.DoesNotContain("_POSIX_C_SOURCE", command);
        Assert.DoesNotContain("_GNU_SOURCE", command);
        Assert.DoesNotContain("_DARWIN_C_SOURCE", command);
        Assert.Equal(name == "macos-11 arm64", command.Contains(" -ffp-contract=off ", StringComparison.Ordinal));
    }

    [Fact]
    public void GCC_is_refused_for_macOS_whatever_the_machine_has()
    {
        const string refusal = "GCC is not supported for macOS platforms. The C compiler for a macOS platform is clang, the one of Apple's build tools.";
        Assert.Equal(refusal, CToolchainLocator.GccNotForMacOS);
        Assert.Equal("gcc cannot build for platform 'macos-11 x64': " + refusal, CToolchainLocator.NotFor("gcc", Intel));
        Assert.Equal("gcc cannot build for platform 'macos-11 arm64': " + refusal, CToolchainLocator.NotFor("GCC", Silicon));
        Assert.Null(CToolchainLocator.NotFor("clang", Intel));
        Assert.Null(CToolchainLocator.NotFor("gcc", TestEnvironment.FindPlatform("linux-standard-6 x64")!));

        // A GCC that says it builds for macOS is refused all the same, and so is one for another system.
        foreach (string triple in new[] { "x86_64-apple-darwin23", "aarch64-apple-darwin24", "x86_64-linux-gnu" })
        {
            var gcc = new CToolchain(CCompilerKind.Gcc, "gcc", "gcc (GCC) 15.2.0", null)
            {
                Triple = triple,
                OperatingSystem = triple.Contains("apple", StringComparison.Ordinal) ? OperatingSystemFamily.MacOS : OperatingSystemFamily.Linux,
                Architecture = triple.StartsWith("x86_64", StringComparison.Ordinal) ? CpuArchitecture.X64 : CpuArchitecture.Arm64
            };
            Assert.Equal("gcc cannot build for platform 'macos-11 x64': " + refusal, gcc.CannotBuildFor(Intel));
        }

        // The command line says it without looking for a compiler, on a machine with a GCC and on one without. The C was written before.
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "platforms", "mac-gcc");
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(
            TestEnvironment.ProgramDirectory("Apps/HelloWorld"), "-o", directory, "--platform", "macos-11 x64", "--compiler", "gcc");
        Assert.Equal(3, refused.ExitCode);
        Assert.Contains("gcc cannot build for platform 'macos-11 x64': " + refusal, refused.Error);
        Assert.True(File.Exists(Path.Combine(directory, "HelloWorld.c")), "The C is written before a compiler is asked for.");
    }

    [Fact]
    public void A_program_for_macOS_has_real_threads_and_no_emulation()
    {
        foreach (NativePlatform platform in new[] { Intel, Silicon })
        {
            string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "platforms", "mac-threads-" + TestEnvironment.PathName(platform));
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
            CCompileResult real = CCompiler.Compile(
                TestEnvironment.ProgramDirectory("Threads/ThreadBasics"), directory, TestEnvironment.WithCollector(new CEmitterOptions { Platform = platform }));
            Assert.True(real.Success, string.Join("\n", real.Diagnostics));
            Assert.Equal(CThreadModel.Native, real.Emit!.ThreadModel);

            foreach (CThreadEmulation emulation in new[] { CThreadEmulation.Best, CThreadEmulation.Stackful, CThreadEmulation.Nested })
            {
                CCompileResult refused = CCompiler.Compile(
                    TestEnvironment.ProgramDirectory("Threads/ThreadBasics"), directory + "-" + emulation,
                    TestEnvironment.WithCollector(new CEmitterOptions { Platform = platform, ThreadEmulation = emulation }));
                Assert.False(refused.Success);
                string message = Assert.Single(refused.Diagnostics, diagnostic => diagnostic.IsError).ToString();
                Assert.Contains(
                    $"Thread emulation (--thread-emulation) is not available for platform '{platform.FullName}': macOS has threads of its own, and a program for it always uses them. " +
                    "Build the program without the option.", message);
            }
        }
    }

    [Fact]
    public void The_runtime_has_its_part_for_macOS_next_to_the_one_for_Linux()
    {
        string native = Path.Combine(TestEnvironment.RepositoryRoot, "CS2X.CoreLib.C", "Native");
        string Read(string file) => TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(native, file)));

        Assert.Contains("#if defined(__APPLE__) && defined(__MACH__) && !defined(__EMSCRIPTEN__)\n#define CS2X_MACOS 1\n#endif\n", Read("cs2x_runtime.h"));

        // The registers a function must preserve are saved by the compiler, as on Linux: the setjmp of macOS scrambles what it stores.
        Assert.Contains("#if (defined(CS2X_LINUX) || defined(CS2X_MACOS)) && (defined(__GNUC__) || defined(__clang__))\ntypedef void* cs2x_registers[1];\n", Read("cs2x_runtime.h"));

        // The heap is mapped, as on Linux.
        Assert.Contains("#elif defined(CS2X_LINUX) || defined(CS2X_MACOS)\n", Read("cs2x_gc_portable.c"));

        // A thread is stopped by suspending it and its registers are read, as on Windows, and not with a
        // signal, as on Linux: the part of macOS has no signal, no signal mask and no semaphore in it.
        string threads = Read("cs2x_gc_portable_threads.c");
        int mac = threads.IndexOf("#elif defined(CS2X_MACOS)\n", StringComparison.Ordinal);
        int linux = threads.IndexOf("#elif defined(CS2X_LINUX)\n", StringComparison.Ordinal);
        Assert.True(mac > 0 && linux > mac);
        string macPart = threads.Substring(mac, linux - mac);
        string linuxPart = threads.Substring(linux);
        Assert.Contains("#include <mach/mach.h>\n", macPart);
        Assert.Contains("        do suspended = cs2x_gc_thread_suspend(system->port);\n        while (suspended == KERN_ABORTED);\n", macPart);
        Assert.Contains("        if (!cs2x_gc_registers_read(system))\n", macPart);
        Assert.Contains("            (void)cs2x_gc_thread_resume(((cs2x_gc_stopped_thread*)thread->handle)->port);\n", macPart);
        Assert.Contains("size_t hot = (CS2X_GC_REGISTERS_SP(system->registers) - CS2X_GC_RED_ZONE) & ~(sizeof(void*) - 1);\n", macPart);
        foreach (string word in new[] { "pthread_kill", "sigaction", "sigsuspend", "pthread_sigmask", "sem_", "SIGUSR" })
        {
            Assert.DoesNotContain(word, macPart.Substring(macPart.IndexOf("#include <mach/mach.h>\n", StringComparison.Ordinal)));
        }
        Assert.Contains("#define CS2X_GC_SIGNAL_STOP (SIGRTMIN + 5)\n#define CS2X_GC_SIGNAL_START (SIGRTMIN + 6)\n", linuxPart);
        Assert.Contains("    if (sem_init(&cs2x_gc_stopped, 0, 0) != 0 || sigaction(CS2X_GC_SIGNAL_STOP, &action, NULL) != 0)\n", linuxPart);
        Assert.DoesNotContain("CS2X_MACOS", linuxPart.Substring(0, linuxPart.IndexOf("#error", StringComparison.Ordinal)));

        // A thread has the stack of the main thread, with either collector.
        Assert.Contains("#define CS2X_GC_THREAD_STACK ((size_t)8 * 1024 * 1024)\n", threads);
        Assert.Contains("#define CS2X_GC_THREAD_STACK ((size_t)8 * 1024 * 1024)\n", Read("cs2x_gc_boehm_threads.c"));
        Assert.Contains("#elif defined(CS2X_LINUX) || defined(CS2X_MACOS)\n", Read("cs2x_gc_boehm_threads.c"));
    }
}

/// <summary>
/// A program for macOS asks the system what it runs on before it does anything else, and ends
/// where that is not what it was built for (cs2x_require_own_processor in cs2x_runtime.c): on
/// another kind of processor, and on a system that says it is not macOS. It is the test of
/// <see cref="LinuxStartTests"/> for a Mac, with what a Mac has.
///
/// A Mac has one system and one processor, and nothing here runs a program under the
/// translation of another (AGENTS.md, "Targets and Platforms"). So the program is told the
/// answer: a library that is loaded with the started program only (DYLD_INSERT_LIBRARIES)
/// stands in for two functions of the system (the section "__DATA,__interpose" of the library
/// names them): uname, which says what two environment variables of the test name, and
/// sysctlbyname for the one name that says whether macOS translates the program (Rosetta),
/// which says what a third one names. The program, its check and its exit are the real ones.
/// </summary>
public sealed class MacStartTests
{
    private const string Told =
        "#include <errno.h>\n" +
        "#include <stdlib.h>\n" +
        "#include <string.h>\n" +
        "#include <sys/types.h>\n" +
        "#include <sys/sysctl.h>\n" +
        "#include <sys/utsname.h>\n" +
        "\n" +
        "static int told_uname(struct utsname* said)\n" +
        "{\n" +
        "    const char* system = getenv(\"CS2X_TEST_UNAME_SYSTEM\");\n" +
        "    const char* machine = getenv(\"CS2X_TEST_UNAME_MACHINE\");\n" +
        "    memset(said, 0, sizeof(*said));\n" +
        "    strcpy(said->sysname, system != NULL ? system : \"\");\n" +
        "    strcpy(said->machine, machine != NULL ? machine : \"\");\n" +
        "    return 0;\n" +
        "}\n" +
        "\n" +
        "static int told_sysctlbyname(const char* name, void* value, size_t* size, void* new_value, size_t new_size)\n" +
        "{\n" +
        "    const char* translated = getenv(\"CS2X_TEST_TRANSLATED\");\n" +
        "    const char* version = getenv(\"CS2X_TEST_MACOS\");\n" +
        "    if (strcmp(name, \"kern.osproductversion\") == 0 && version != NULL && version[0] != 0)\n" +
        "    {\n" +
        "        if (*size <= strlen(version)) { errno = ENOMEM; return -1; }\n" +
        "        strcpy((char*)value, version);\n" +
        "        *size = strlen(version) + 1;\n" +
        "        return 0;\n" +
        "    }\n" +
        "    if (strcmp(name, \"sysctl.proc_translated\") != 0 || translated == NULL) return sysctlbyname(name, value, size, new_value, new_size);\n" +
        "    if (translated[0] == 'n')\n" +
        "    {\n" +
        "        errno = ENOENT;\n" +
        "        return -1;\n" +
        "    }\n" +
        "    *(int*)value = atoi(translated);\n" +
        "    *size = sizeof(int);\n" +
        "    return 0;\n" +
        "}\n" +
        "\n" +
        "typedef struct { const void* stand_in; const void* function; } told_pair;\n" +
        "__attribute__((used)) static const told_pair told_pairs[] __attribute__((section(\"__DATA,__interpose\"))) =\n" +
        "{\n" +
        "    { (const void*)(unsigned long)&told_uname, (const void*)(unsigned long)&uname },\n" +
        "    { (const void*)(unsigned long)&told_sysctlbyname, (const void*)(unsigned long)&sysctlbyname }\n" +
        "};\n";

    [Fact]
    public void A_program_for_macOS_ends_at_once_where_it_was_not_built_for()
    {
        Assert.SkipUnless(OperatingSystem.IsMacOS(), "Needs macOS to run a program built for it.");
        CpuArchitecture? processor = TestEnvironment.MachineProcessor;
        Assert.SkipUnless(processor is CpuArchitecture.X64 or CpuArchitecture.Arm64, "A Mac has an x64 or an ARM64 processor.");
        CToolchain? toolchain = CToolchainLocator.Find("clang");
        Assert.SkipWhen(toolchain == null, "C compiler 'clang' was not found on this machine.");

        CCompileResult compiled = TestEnvironment.Transpile("Apps/HelloWorld", COutputMode.SingleFile, BuildOptions.Default, "start-clang");
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        Assert.True(compiled.Emit!.PlatformSettings.ChecksProcessorAtStart);
        CBuildResult built = CBuilder.Build(compiled.Emit, toolchain!);
        Assert.True(built.Success, $"Building with clang failed:\n{built.Log}");

        string folder = Path.GetDirectoryName(built.ExecutablePath!)!;
        string source = Path.Combine(folder, "told.c");
        string library = Path.Combine(folder, "told.dylib");
        File.WriteAllText(source, Told);
        var arguments = new List<string>(CBuilder.SystemOptions(toolchain!, compiled.Emit.PlatformSettings.Platform)) { "-dynamiclib", source, "-o", library };
        ProcessResult made = ProcessRunner.Run(toolchain!.CompilerPath, arguments, environment: toolchain.Environment, timeout: TimeSpan.FromMinutes(2));
        Assert.True(made.ExitCode == 0, "Building the library failed:\n" + made.Output);

        bool x64 = processor == CpuArchitecture.X64;
        string own = x64 ? "x86_64" : "arm64";
        string other = x64 ? "arm64" : "x86_64";
        CpuArchitecture otherProcessor = x64 ? CpuArchitecture.Arm64 : CpuArchitecture.X64;
        string built64 = x64 ? "x64" : "ARM64";
        string expected = TestEnvironment.ExpectedOutput("Apps/HelloWorld", BuildOptions.Default);

        ProcessResult Start(string system, string machine, string translated, string version = "")
        {
            var environment = new Dictionary<string, string>
            {
                ["DYLD_INSERT_LIBRARIES"] = library,
                ["CS2X_TEST_MACOS"] = version,
                ["CS2X_TEST_UNAME_SYSTEM"] = system,
                ["CS2X_TEST_UNAME_MACHINE"] = machine,
                ["CS2X_TEST_TRANSLATED"] = translated
            };
            ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), environment: environment, timeout: TimeSpan.FromMinutes(2));
            Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
            return run;
        }

        void Runs(string system, string machine, string translated)
        {
            ProcessResult run = Start(system, machine, translated);
            Assert.Equal("", run.StandardError);
            Assert.Equal(expected, TestEnvironment.NormalizeNewlines(run.StandardOutput));
            Assert.Equal(0, run.ExitCode);
        }

        void Ends(string system, string machine, string translated, string said)
        {
            ProcessResult run = Start(system, machine, translated);
            Assert.Equal("", run.StandardOutput);
            Assert.Equal(said, TestEnvironment.NormalizeNewlines(run.StandardError));
            Assert.Equal(CPlatformSettings.WrongSystemExitCode, run.ExitCode);
        }

        // Its own system and processor: on a Mac that can translate and does not ("0"), and on one that has no translation at all ("none").
        Runs("Darwin", own, "0");
        Runs("Darwin", own, "none");

        // An x64 program that macOS translates on a Mac with an ARM64 processor (Rosetta) is told that the machine is "x86_64". It asks, and ends.
        if (x64) Ends("Darwin", "x86_64", "1", TestEnvironment.WrongProcessorMessage(CpuArchitecture.X64, CpuArchitecture.Arm64));

        // Another kind of processor, with a name and without one.
        Ends("Darwin", other, "0", TestEnvironment.WrongProcessorMessage(processor!.Value, otherProcessor));
        Ends("Darwin", "riscv64", "none", TestEnvironment.WrongProcessorMessage(processor.Value, CpuArchitecture.RiscV64));
        Ends("Darwin", "Power Macintosh", "none",
            $"CS2X: this program was built for {built64} processors and this machine has another kind of processor. " +
            "A CS2X program runs only on the kind of processor it was built for. " +
            $"Build it for this machine (cs2x --arch), or run it on a machine with {built64} processors.\n");

        // Another system, whatever its processor.
        Ends("Linux", own, "0",
            "CS2X: this program was built for macOS and this system is Linux. A CS2X program runs only on the system it was built for. " +
            "Build it for this system (cs2x --platform), or run it on macOS.\n");

        // The macOS. The program was built for the platform of this Mac, which names its macOS (macos-26, macos-27): it runs on
        // that macOS and on every later one, and on an older one it says so and ends. "10.16" is what a macOS from 11 on says
        // to a program made with tools from before it, and is not judged.
        NativePlatform platform = Assert.IsType<NativePlatform>(compiled.Emit.PlatformSettings.Platform);
        int macOS = platform.OperatingSystemVersion.Major;
        Assert.Contains(CPlatformSettings.MacOSVersionDefine + "=" + macOS, compiled.Emit.PlatformSettings.Defines);
        foreach (string version in new[] { macOS + ".0", macOS + ".7.3", (macOS + 1) + ".2", (macOS + 10) + ".0", "10.16", "beta" })
        {
            ProcessResult run = Start("Darwin", own, "0", version);
            Assert.Equal("", run.StandardError);
            Assert.Equal(expected, TestEnvironment.NormalizeNewlines(run.StandardOutput));
            Assert.Equal(0, run.ExitCode);
        }
        foreach (string version in new[] { (macOS - 1) + ".7.6", "10.15.7", "10.9" })
        {
            ProcessResult run = Start("Darwin", own, "0", version);
            Assert.Equal("", run.StandardOutput);
            Assert.Equal(
                $"CS2X: this program was built for macOS {macOS} or later and this system has macOS {version}. " +
                "A CS2X program runs on the macOS version it was built for and on later ones. Build it for this macOS (cs2x --platform), or run it on a newer one.\n",
                TestEnvironment.NormalizeNewlines(run.StandardError));
            Assert.Equal(CPlatformSettings.WrongSystemExitCode, run.ExitCode);
        }

        // And without the library, on the machine as it is.
        ProcessResult plain = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.Equal(expected, TestEnvironment.NormalizeNewlines(plain.StandardOutput));
        Assert.Equal("", plain.StandardError);
        Assert.Equal(0, plain.ExitCode);
    }

    public static IEnumerable<TheoryDataRow<string>> Versions() =>
        PlatformCatalog.Names.Where(name => name.StartsWith("macos-", StringComparison.Ordinal)).Select(name => new TheoryDataRow<string>(name));

    /// <summary>
    /// Every macOS platform is built on a Mac, for the processor of the Mac: the version of a
    /// platform never refuses the tools. A program for the macOS of the Mac or an older one
    /// runs there, and one for a newer macOS says that the system is older and ends.
    /// </summary>
    [Theory]
    [MemberData(nameof(Versions))]
    public void A_program_for_each_macOS_is_built_here_and_runs_on_that_macOS_and_later(string name)
    {
        Assert.SkipUnless(OperatingSystem.IsMacOS(), "Needs macOS to run a program built for it.");
        CpuArchitecture processor = Assert.NotNull(TestEnvironment.MachineProcessor);
        NativePlatform? platform = PlatformCatalog.Find(name, processor) as NativePlatform;
        Assert.SkipWhen(platform == null, $"Platform '{name}' is not for the processor of this Mac.");
        CToolchain? toolchain = CToolchainLocator.Find("clang", platform!);
        Assert.SkipWhen(toolchain == null, "C compiler 'clang' was not found on this machine.");
        Assert.Null(toolchain!.CannotBuildFor(platform!));

        CCompileResult compiled = TestEnvironment.Transpile("Apps/HelloWorld", COutputMode.SingleFile, BuildOptions.Default, platform: platform);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain);
        Assert.True(built.Success, $"Building for {platform} failed:\n{built.Log}");

        if (!TestEnvironment.RunsHere(platform))
        {
            TestEnvironment.AssertRefusesToRun(built, platform!);
            return;
        }
        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.Equal(TestEnvironment.ExpectedOutput("Apps/HelloWorld", BuildOptions.Default), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.Equal("", run.StandardError);
        Assert.Equal(0, run.ExitCode);
    }
}

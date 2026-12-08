using CS2X.Core.Targets;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Builds a program for the Windows targets with each C compiler and looks at what came out: the
/// compiler command line, the header of the executable, and whether it runs.
///
/// What this machine can show and what it cannot: it runs one Windows version on one CPU, so a
/// program built for win-10 or win-11 is shown to start and work here, not on the oldest machine
/// its target allows. That a compiler is refused for a target it cannot serve (win-7 with the
/// compilers of 2026, any 32-bit or ARM64 target with an x64 compiler) is shown in full.
/// </summary>
public sealed class TargetBuildTests
{
    private static readonly object Gate = new();
    private static readonly Dictionary<string, CCompileResult> Transpiled = new();

    private static CEmitResult Emit(string target)
    {
        lock (Gate)
        {
            if (!Transpiled.TryGetValue(target, out CCompileResult? compiled))
            {
                string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "targets", "build-" + target);
                compiled = CCompiler.Compile(
                    TestEnvironment.ProgramDirectory("Apps/HelloWorld"), directory, new CEmitterOptions { Target = TargetCatalog.Find(target) });
                Transpiled.Add(target, compiled);
            }
            Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
            return compiled.Emit!;
        }
    }

    /// <summary>The operating system version and the subsystem version in the header of a Windows executable.</summary>
    private static (Version OperatingSystem, Version Subsystem) ReadVersions(string executable)
    {
        byte[] data = File.ReadAllBytes(executable);
        int signature = BitConverter.ToInt32(data, 0x3C);
        Assert.Equal(0x00004550u, BitConverter.ToUInt32(data, signature)); // "PE\0\0"

        // The optional header follows the signature (4 bytes) and the file header (20 bytes).
        // These fields are at the same offsets in 32-bit and 64-bit executables.
        int optional = signature + 24;
        return (
            new Version(BitConverter.ToUInt16(data, optional + 40), BitConverter.ToUInt16(data, optional + 42)),
            new Version(BitConverter.ToUInt16(data, optional + 48), BitConverter.ToUInt16(data, optional + 50)));
    }

    public static IEnumerable<TheoryDataRow<string, string>> ModernTargets()
    {
        foreach (string compiler in new[] { "gcc", "clang", "msvc" })
        {
            foreach (string target in new[] { "win-10", "win-11" }) yield return new TheoryDataRow<string, string>(compiler, target);
        }
    }

    [Theory]
    [MemberData(nameof(ModernTargets))]
    public void A_program_built_for_Windows_10_or_11_carries_its_target_and_runs(string compiler, string target)
    {
        Assert.SkipUnless(OperatingSystem.IsWindows() && Environment.OSVersion.Version >= new Version(10, 0, 22000), "Needs Windows 11 to run a program built for win-11.");
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");
        Assert.SkipWhen(toolchain!.Architecture != CpuArchitecture.X64, $"'{compiler}' does not build for x64.");

        CEmitResult emit = Emit(target);
        CBuildResult built = CBuilder.Build(emit, toolchain);
        Assert.True(built.Success, $"Building with {compiler} failed:\n{built.Log}");

        // The command line: the C standard, the Windows version macros, the CPU baseline.
        bool eleven = target == "win-11";
        string ntddi = eleven ? "0x0A00000B" : "0x0A000000";
        if (toolchain.Kind == CCompilerKind.Msvc)
        {
            Assert.Contains(" /std:c11 ", built.Log);
            Assert.Contains(" /D_WIN32_WINNT=0x0A00 /DWINVER=0x0A00 /DNTDDI_VERSION=" + ntddi + " ", built.Log);
            Assert.Contains(" /link /SUBSYSTEM:CONSOLE,10.00", built.Log);
            Assert.DoesNotContain("/arch:", built.Log);
        }
        else
        {
            Assert.Contains(" -std=c11 -pedantic-errors ", built.Log);
            Assert.Contains(" -D_WIN32_WINNT=0x0A00 -DWINVER=0x0A00 -DNTDDI_VERSION=" + ntddi + " ", built.Log);
            Assert.Contains(" -mcx16 -msahf -mprfchw ", built.Log);
            Assert.Equal(eleven, built.Log.Contains(" -msse4.1 ", StringComparison.Ordinal));
            Assert.DoesNotContain("-march", built.Log);
            Assert.DoesNotContain("-mavx", built.Log);
        }

        // The executable: the oldest Windows it starts on.
        (Version operatingSystem, Version subsystem) = ReadVersions(built.ExecutablePath!);
        bool mingw = toolchain.Target.Contains("mingw", StringComparison.OrdinalIgnoreCase);
        Assert.Equal(new Version(10, 0), operatingSystem);
        Assert.Equal(mingw ? CBuilder.MinGWSubsystemLimit : new Version(10, 0), subsystem);

        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.Equal(TestEnvironment.ExpectedOutput("Apps/HelloWorld", BuildOptions.Default), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.Equal(0, run.ExitCode);

        // BoehmGC was built for the same target: its cache holds an object made with these macros.
        string cache = Path.Combine(Path.GetDirectoryName(CBuilder.FindBoehm()!)!, "bdwgc-build");
        Assert.Contains(
            Directory.GetDirectories(cache, toolchain.Name + "-*"),
            directory => File.Exists(Path.Combine(directory, "README.txt"))
                && File.ReadAllText(Path.Combine(directory, "README.txt")).Contains("DNTDDI_VERSION=" + ntddi, StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("gcc")]
    [InlineData("clang")]
    [InlineData("msvc")]
    public void The_same_generated_C_builds_as_C89_when_asked(string compiler)
    {
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");
        Assert.SkipWhen(toolchain!.CannotBuildFor(TargetCatalog.Host()) != null, $"'{compiler}' does not build for this machine.");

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
    [InlineData("gcc")]
    [InlineData("clang")]
    [InlineData("msvc")]
    public void A_compiler_that_cannot_produce_Windows_7_programs_is_refused_for_win_7(string compiler)
    {
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");
        Assert.SkipWhen(toolchain!.OperatingSystem != OperatingSystemFamily.Windows || toolchain.Architecture != CpuArchitecture.X64, $"'{compiler}' does not build for Windows on x64.");

        // The C is generated for any target; only the build depends on the compiler.
        CEmitResult emit = Emit("win-7");
        string executable = Path.Combine(emit.OutputDirectory, "HelloWorld-" + toolchain.Name + ".exe");
        if (File.Exists(executable)) File.Delete(executable);

        CBuildResult built = CBuilder.Build(emit, toolchain);
        if (toolchain.MinimumOperatingSystemVersion != null && toolchain.MinimumOperatingSystemVersion > new Version(6, 1))
        {
            Assert.False(built.Success);
            Assert.Null(built.ExecutablePath);
            Assert.StartsWith($"{toolchain.Name} cannot build for target 'win-7': ", built.Log);
            Assert.Contains("Windows 10", built.Log);
            Assert.DoesNotContain("> ", built.Log); // no compiler was run
            Assert.False(File.Exists(executable), "A refused build must not leave an executable.");
        }
        else
        {
            // A compiler that still serves Windows 7 (an older Visual C++, a MinGW-w64 with msvcrt.dll).
            Assert.True(built.Success, $"Building with {compiler} failed:\n{built.Log}");
            Assert.Equal(new Version(6, 1), ReadVersions(built.ExecutablePath!).Subsystem);
        }
    }

    [Theory]
    [InlineData("gcc", "win-10-x86")]
    [InlineData("clang", "win-10-x86")]
    [InlineData("msvc", "win-10-x86")]
    [InlineData("gcc", "win-11-arm64")]
    [InlineData("clang", "win-11-arm64")]
    [InlineData("msvc", "win-11-arm64")]
    public void A_compiler_for_another_architecture_is_refused(string compiler, string target)
    {
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");
        NativePlatformTarget platform = Assert.IsType<NativePlatformTarget>(TargetCatalog.Find(target));
        Assert.SkipWhen(toolchain!.Architecture == platform.Architecture, $"'{compiler}' builds for {target}.");

        CBuildResult built = CBuilder.Build(Emit(target), toolchain);
        Assert.False(built.Success);
        Assert.Null(built.ExecutablePath);
        Assert.StartsWith($"{toolchain.Name} cannot build for target '{target}': this compiler is set up for ", built.Log);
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
            Assert.Null(toolchain.CannotBuildFor(TargetCatalog.ForHost(
                OperatingSystemFamily.Windows, new Version(10, 0, 22000), toolchain.Architecture, 64, Endianness.Little)));
        }
    }
}

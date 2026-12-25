using CS2X.Core;
using CS2X.Core.Platforms;
using CS2X.Emitter.C;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Which collector a program can be built with. PortableGC: every platform. BoehmGC: the
/// platforms on one list (PlatformCatalog.AllowsBoehm), which is the PC, and a platform that is
/// added is not on it until a rule puts it there:
///
///   platform                                         BoehmGC
///   Windows, Linux, macOS                            yes
///   wasm-2.0, asmjs, nacl-37 x64, nacl-37 x86, pnacl-37  refused: a hosted platform has PortableGC only
///
/// Nothing is built here, so these run without the SDKs and whatever collector the test run
/// asks for. That the programs of the listed platforms run with BoehmGC is what the test run
/// with CS2X_TEST_GC=boehm checks; the programs of the hosted platforms are not part of it
/// (TestEnvironment.HostedInThisRun).
/// </summary>
public sealed class HostedCollectorTests
{
    private static CCompileResult Compile(string program, CS2X.Core.Platforms.Platform platform, string collector, CThreadEmulation emulation = CThreadEmulation.None)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "hosted-collector", program.Replace('/', '-') + "-" + TestEnvironment.PathName(platform) + "-" + collector + "-" + emulation);
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        var options = new CEmitterOptions { Platform = platform, GarbageCollector = collector, ThreadEmulation = emulation };
        return CCompiler.Compile(TestEnvironment.ProgramDirectory(program), directory, options);
    }

    private static string Errors(CCompileResult compiled) => string.Join("\n", compiled.Diagnostics.Where(diagnostic => diagnostic.IsError).Select(diagnostic => diagnostic.Message));

    public static IEnumerable<TheoryDataRow<string>> HostedPlatforms() =>
        PlatformCatalog.All.OfType<HostedPlatform>().Select(platform => new TheoryDataRow<string>(platform.FullName));

    [Fact]
    public void The_platforms_BoehmGC_is_allowed_on_are_Windows_Linux_and_macOS()
    {
        string[] allowed = PlatformCatalog.All.Where(PlatformCatalog.AllowsBoehm).Select(platform => platform.FullName).ToArray();
        Assert.Equal(PlatformCatalog.All.OfType<NativePlatform>().Select(platform => platform.FullName), allowed);
        Assert.Contains("win-xp x86", allowed);
        Assert.Contains("win-vista x64", allowed);
        Assert.Contains("win-8 x86", allowed);
        Assert.Contains("linux-standard-7 riscv64", allowed);
        Assert.Contains("linux-embedded-6 arm64", allowed);
        Assert.Contains("macos-26 x64", allowed);
        Assert.Contains("macos-27 arm64", allowed);

        // A Linux machine is the standard Linux of its processor, and a Mac is the profile of its processor. A Linux machine with a processor
        // that has no profile is a Linux too, and a Mac with a macOS older than the profiles is a macOS too.
        Assert.True(PlatformCatalog.AllowsBoehm(PlatformCatalog.ForHost(OperatingSystemFamily.Linux, new Version(6, 1), CpuArchitecture.X64, 64, Endianness.Little)));
        Assert.True(PlatformCatalog.AllowsBoehm(PlatformCatalog.ForHost(OperatingSystemFamily.Linux, new Version(6, 1), CpuArchitecture.X86, 32, Endianness.Little)));
        Assert.True(PlatformCatalog.AllowsBoehm(PlatformCatalog.ForHost(OperatingSystemFamily.MacOS, new Version(14, 0), CpuArchitecture.Arm64, 64, Endianness.Little)));
        Assert.True(PlatformCatalog.AllowsBoehm(PlatformCatalog.ForHost(OperatingSystemFamily.MacOS, new Version(10, 15), CpuArchitecture.X64, 64, Endianness.Little)));

        // Anything else is not on the list, whatever it is.
        Assert.False(PlatformCatalog.AllowsBoehm(PlatformCatalog.ForHost(OperatingSystemFamily.Other, new Version(1, 0), CpuArchitecture.Other, 32, Endianness.Big)));
        Assert.False(PlatformCatalog.AllowsBoehm(PlatformCatalog.ForHost(OperatingSystemFamily.ClassicMacOS, new Version(9, 2), CpuArchitecture.PowerPC, 32, Endianness.Big)));
        Assert.DoesNotContain(PlatformCatalog.All.OfType<HostedPlatform>(), PlatformCatalog.AllowsBoehm);
        Assert.Equal(new[] { "wasm-2.0", "asmjs", "nacl-37 x64", "nacl-37 x86", "pnacl-37" }, PlatformCatalog.All.OfType<HostedPlatform>().Select(platform => platform.FullName));
    }

    [Theory]
    [MemberData(nameof(HostedPlatforms))]
    public void BoehmGC_is_refused_for_a_hosted_platform_before_any_C_is_written_and_the_message_names_PortableGC(string name)
    {
        CS2X.Core.Platforms.Platform platform = TestEnvironment.FindPlatform(name)!;

        // With threads or without, emulated or not: the platform is asked first.
        foreach ((string program, CThreadEmulation emulation) in new[] { ("Apps/HelloWorld", CThreadEmulation.None), ("Threads/ThreadBasics", CThreadEmulation.None), ("Threads/ThreadBasics", CThreadEmulation.Best) })
        {
            CCompileResult compiled = Compile(program, platform, CEmitter.BoehmCollector, emulation);
            Assert.False(compiled.Success);
            Assert.Null(compiled.Emit);
            Assert.Equal(
                $"BoehmGC (--gc boehm) is not allowed for platform '{name}': BoehmGC is only for Windows, Linux and macOS. Build the program with PortableGC, which is the default.",
                Errors(compiled));
        }

        Assert.True(Compile("Apps/HelloWorld", platform, CEmitter.PortableCollector).Success);
    }

    [Fact]
    public void BoehmGC_builds_a_Windows_program_with_real_threads()
    {
        CCompileResult compiled = Compile("Threads/ThreadBasics", TestEnvironment.FindPlatform("win-10 x64")!, CEmitter.BoehmCollector);
        Assert.True(compiled.Success, Errors(compiled));
        Assert.Equal(CEmitter.BoehmCollector, compiled.Emit!.GarbageCollector);
        Assert.Equal(CThreadModel.Native, compiled.Emit.ThreadModel);
        Assert.Contains(CEmitter.CollectorThreadsDefine, compiled.Emit.CollectorDefines);
    }
}

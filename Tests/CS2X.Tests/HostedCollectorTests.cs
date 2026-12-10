using CS2X.Core;
using CS2X.Core.Platforms;
using CS2X.Emitter.C;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Which collector a program can be built with. PortableGC: every platform. BoehmGC: the
/// platforms on one list (PlatformCatalog.AllowsBoehm), and a platform that is added is not on
/// it until a rule puts it there:
///
///   platform                    BoehmGC    real threads with BoehmGC
///   Windows, Linux, macOS       yes        yes
///   nacl-37, nacl-37-x86        yes        refused: PortableGC, or --thread-emulation
///   wasm-2.0, asmjs, pnacl-37   refused
///
/// Nothing is built here, so these run without the SDKs and whatever collector the test run
/// asks for. That the programs of the listed platforms run with BoehmGC is what the test run
/// with CS2X_TEST_GC=boehm checks; the programs of the other platforms are not part of it
/// (TestEnvironment.TestedInThisRun).
/// </summary>
public sealed class HostedCollectorTests
{
    private static CCompileResult Compile(string program, CS2X.Core.Platforms.Platform platform, string collector, CThreadEmulation emulation = CThreadEmulation.None)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "hosted-collector", program.Replace('/', '-') + "-" + platform.Name + "-" + collector + "-" + emulation);
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        var options = new CEmitterOptions { Platform = platform, GarbageCollector = collector, ThreadEmulation = emulation };
        return CCompiler.Compile(TestEnvironment.ProgramDirectory(program), directory, options);
    }

    private static CS2X.Core.Platforms.Platform Named(string name) => PlatformCatalog.Find(name)!;

    private static string Errors(CCompileResult compiled) => string.Join("\n", compiled.Diagnostics.Where(diagnostic => diagnostic.IsError).Select(diagnostic => diagnostic.Message));

    [Fact]
    public void The_platforms_BoehmGC_is_allowed_on_are_Windows_Linux_macOS_and_Native_Client()
    {
        string[] allowed = PlatformCatalog.All.Where(PlatformCatalog.AllowsBoehm).Select(platform => platform.Name).ToArray();
        Assert.Equal(
            new[] { "win-xp", "win-xp-x64", "win-7", "win-7-x86", "win-10", "win-10-x86", "win-10-arm64", "win-11", "win-11-arm64", "nacl-37", "nacl-37-x86" },
            allowed);

        // Linux and macOS have no profile yet; this is what such a machine is described as.
        Assert.True(PlatformCatalog.AllowsBoehm(PlatformCatalog.ForHost(OperatingSystemFamily.Linux, new Version(6, 1), CpuArchitecture.X64, 64, Endianness.Little)));
        Assert.True(PlatformCatalog.AllowsBoehm(PlatformCatalog.ForHost(OperatingSystemFamily.MacOS, new Version(14, 0), CpuArchitecture.Arm64, 64, Endianness.Little)));

        // Anything else is not on the list, whatever it is.
        Assert.False(PlatformCatalog.AllowsBoehm(PlatformCatalog.ForHost(OperatingSystemFamily.Other, new Version(1, 0), CpuArchitecture.Other, 32, Endianness.Big)));
        Assert.False(PlatformCatalog.AllowsBoehm(PlatformCatalog.ForHost(OperatingSystemFamily.ClassicMacOS, new Version(9, 2), CpuArchitecture.PowerPC, 32, Endianness.Big)));
    }

    [Theory]
    [InlineData("wasm-2.0")]
    [InlineData("asmjs")]
    [InlineData("pnacl-37")]
    public void BoehmGC_is_refused_for_a_platform_that_is_not_on_its_list_and_the_message_names_PortableGC(string name)
    {
        Assert.False(PlatformCatalog.AllowsBoehm(Named(name)));

        // With threads or without, emulated or not: the platform is asked first.
        foreach ((string program, CThreadEmulation emulation) in new[] { ("Apps/HelloWorld", CThreadEmulation.None), ("Threads/ThreadBasics", CThreadEmulation.Best) })
        {
            CCompileResult compiled = Compile(program, Named(name), CEmitter.BoehmCollector, emulation);
            Assert.False(compiled.Success);
            Assert.Null(compiled.Emit);
            string errors = Errors(compiled);
            Assert.Contains("BoehmGC (--gc boehm) is not allowed for platform '" + name + "'", errors);
            Assert.Contains(PlatformCatalog.BoehmPlatforms, errors);
            Assert.Contains("PortableGC", errors);
        }

        Assert.True(Compile("Apps/HelloWorld", Named(name), CEmitter.PortableCollector).Success);
    }

    [Theory]
    [InlineData("nacl-37")]
    [InlineData("nacl-37-x86")]
    public void BoehmGC_builds_a_Native_Client_program_without_threads_and_reads_its_stack(string name)
    {
        CCompileResult compiled = Compile("Apps/GarbageCollection", Named(name), CEmitter.BoehmCollector);
        Assert.True(compiled.Success, Errors(compiled));
        Assert.Equal(CEmitter.BoehmCollector, compiled.Emit!.GarbageCollector);
        Assert.DoesNotContain(CEmitter.ShadowStackDefine, compiled.Emit.Defines);
        Assert.DoesNotContain(CEmitter.CooperativeThreadsDefine, compiled.Emit.Defines);
    }

    [Theory]
    [InlineData("nacl-37")]
    [InlineData("nacl-37-x86")]
    public void BoehmGC_refuses_real_threads_on_Native_Client_and_takes_emulated_ones(string name)
    {
        Assert.False(CPlatformSettings.For(Named(name)).BoehmHasThreads);

        CCompileResult refused = Compile("Threads/ThreadBasics", Named(name), CEmitter.BoehmCollector);
        Assert.False(refused.Success);
        string errors = Errors(refused);
        Assert.Contains("BoehmGC (--gc boehm) cannot stop the threads of a program for platform '" + name + "'", errors);
        Assert.Contains("PortableGC", errors);
        Assert.Contains("--thread-emulation", errors);

        // What the message says to do works: the threads take turns on one thread, and nothing has to be stopped.
        CCompileResult emulated = Compile("Threads/ThreadBasics", Named(name), CEmitter.BoehmCollector, CThreadEmulation.Best);
        Assert.True(emulated.Success, Errors(emulated));
        Assert.Equal(CThreadModel.Nested, emulated.Emit!.ThreadModel);
        Assert.DoesNotContain(CEmitter.CollectorThreadsDefine, emulated.Emit.CollectorDefines);

        // And PortableGC has real threads there.
        CCompileResult portable = Compile("Threads/ThreadBasics", Named(name), CEmitter.PortableCollector);
        Assert.True(portable.Success, Errors(portable));
        Assert.Equal(CThreadModel.Native, portable.Emit!.ThreadModel);
    }

    [Fact]
    public void BoehmGC_has_real_threads_on_Windows_as_before()
    {
        Assert.True(CPlatformSettings.For(Named("win-10")).BoehmHasThreads);
        CCompileResult compiled = Compile("Threads/ThreadBasics", Named("win-10"), CEmitter.BoehmCollector);
        Assert.True(compiled.Success, Errors(compiled));
        Assert.Equal(CThreadModel.Native, compiled.Emit!.ThreadModel);
        Assert.Contains(CEmitter.CollectorThreadsDefine, compiled.Emit.CollectorDefines);
    }
}

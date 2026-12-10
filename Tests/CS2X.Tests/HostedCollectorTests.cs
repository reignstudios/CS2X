using CS2X.Core;
using CS2X.Core.Platforms;
using CS2X.Emitter.C;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Which collector a program for a hosted platform can be built with. PortableGC: every one.
/// BoehmGC is used as it is, so it is there where it has a port that works without a change:
///
///   platform                 BoehmGC                real threads with BoehmGC
///   wasm-2.0                 yes, shadow stack      refused: PortableGC, or --thread-emulation
///   nacl-37, nacl-37-x86     yes, reads the stack   refused: PortableGC, or --thread-emulation
///   asmjs                    refused
///   pnacl-37                 refused
///
/// Nothing is built here, so these run without the SDKs and whatever collector the test run
/// asks for. That the programs run is what HostedAppTests and HostedThreadTests check under
/// CS2X_TEST_GC=boehm.
/// </summary>
public sealed class HostedCollectorTests
{
    private static CCompileResult Compile(string program, string name, string collector, CThreadEmulation emulation = CThreadEmulation.None)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "hosted-collector", program.Replace('/', '-') + "-" + name + "-" + collector + "-" + emulation);
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        var options = new CEmitterOptions { Platform = PlatformCatalog.Find(name), GarbageCollector = collector, ThreadEmulation = emulation };
        return CCompiler.Compile(TestEnvironment.ProgramDirectory(program), directory, options);
    }

    private static string Errors(CCompileResult compiled) => string.Join("\n", compiled.Diagnostics.Where(diagnostic => diagnostic.IsError).Select(diagnostic => diagnostic.Message));

    [Theory]
    [InlineData("asmjs")]
    [InlineData("pnacl-37")]
    public void BoehmGC_is_refused_where_it_has_no_port_and_the_message_names_PortableGC(string name)
    {
        Assert.NotNull(CPlatformSettings.For(PlatformCatalog.Find(name)!).BoehmUnavailable);

        CCompileResult compiled = Compile("Apps/HelloWorld", name, CEmitter.BoehmCollector);
        Assert.False(compiled.Success);
        string errors = Errors(compiled);
        Assert.Contains("BoehmGC (--gc boehm) is not available for platform '" + name + "'", errors);
        Assert.Contains("PortableGC", errors);

        Assert.True(Compile("Apps/HelloWorld", name, CEmitter.PortableCollector).Success);
    }

    [Theory]
    [InlineData("wasm-2.0", true)]
    [InlineData("nacl-37", false)]
    [InlineData("nacl-37-x86", false)]
    public void BoehmGC_builds_a_program_without_threads_the_way_the_platform_says(string name, bool shadow)
    {
        Assert.Null(CPlatformSettings.For(PlatformCatalog.Find(name)!).BoehmUnavailable);

        CCompileResult compiled = Compile("Apps/GarbageCollection", name, CEmitter.BoehmCollector);
        Assert.True(compiled.Success, Errors(compiled));
        Assert.Equal(CEmitter.BoehmCollector, compiled.Emit!.GarbageCollector);
        Assert.Equal(shadow, compiled.Emit.Defines.Contains(CEmitter.ShadowStackDefine));
        Assert.DoesNotContain(CEmitter.CooperativeThreadsDefine, compiled.Emit.Defines);
    }

    [Theory]
    [InlineData("wasm-2.0")]
    [InlineData("nacl-37")]
    [InlineData("nacl-37-x86")]
    public void BoehmGC_refuses_real_threads_on_a_hosted_platform_and_takes_emulated_ones(string name)
    {
        Assert.False(CPlatformSettings.For(PlatformCatalog.Find(name)!).BoehmHasThreads);

        CCompileResult refused = Compile("Threads/ThreadBasics", name, CEmitter.BoehmCollector);
        Assert.False(refused.Success);
        string errors = Errors(refused);
        Assert.Contains("BoehmGC (--gc boehm) cannot stop the threads of a program for platform '" + name + "'", errors);
        Assert.Contains("PortableGC", errors);
        Assert.Contains("--thread-emulation", errors);

        // What the message says to do works: the threads take turns on one thread, and nothing has to be stopped.
        CCompileResult emulated = Compile("Threads/ThreadBasics", name, CEmitter.BoehmCollector, CThreadEmulation.Best);
        Assert.True(emulated.Success, Errors(emulated));
        Assert.Equal(CThreadModel.Nested, emulated.Emit!.ThreadModel);
        Assert.DoesNotContain(CEmitter.CollectorThreadsDefine, emulated.Emit.CollectorDefines);

        // And PortableGC has real threads there.
        CCompileResult portable = Compile("Threads/ThreadBasics", name, CEmitter.PortableCollector);
        Assert.True(portable.Success, Errors(portable));
        Assert.Equal(CThreadModel.Native, portable.Emit!.ThreadModel);
    }

    [Fact]
    public void BoehmGC_has_real_threads_on_Windows_as_before()
    {
        Assert.True(CPlatformSettings.For(PlatformCatalog.Find("win-10")!).BoehmHasThreads);
        CCompileResult compiled = Compile("Threads/ThreadBasics", "win-10", CEmitter.BoehmCollector);
        Assert.True(compiled.Success, Errors(compiled));
        Assert.Equal(CThreadModel.Native, compiled.Emit!.ThreadModel);
        Assert.Contains(CEmitter.CollectorThreadsDefine, compiled.Emit.CollectorDefines);
    }
}

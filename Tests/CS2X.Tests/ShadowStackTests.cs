using CS2X.Core.Platforms;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The shadow stack ("cs2x --shadow-stack"): PortableGC is shown the references a function holds
/// by the generated code, and reads no stack and no register.
///
/// Every test application and every thread application is built that way in every test run,
/// whatever collector the run asks for, and run in the collector's stress mode
/// (CEmitterOptions.CollectorStress): a collection at every allocation, and what it frees is
/// overwritten. A reference the generated code does not show the collector is then used after
/// its object was overwritten, and the program prints something else or ends with an error.
///
/// The thread applications run in the three ways threads can run: real threads, which a
/// collection stops by asking them (the collector cannot read a shadow stack from outside while
/// its thread runs), and both kinds of emulation.
///
/// The whole suite runs with a shadow stack when CS2X_TEST_GC=portable and
/// CS2X_TEST_SHADOW_STACK=1 are set (TestEnvironment.ShadowStackVariable).
/// </summary>
public sealed class ShadowStackTests
{
    private static CToolchain Toolchain(NativePlatform? platform = null)
    {
        CToolchain? toolchain = platform == null
            ? CToolchainLocator.Find("gcc") ?? CToolchainLocator.Find("clang") ?? CToolchainLocator.Find("msvc")
            : CToolchainLocator.Find("msvc", platform);
        Assert.SkipWhen(toolchain == null, "No C compiler for it was found on this machine.");
        if (platform != null) Assert.SkipWhen(toolchain!.CannotBuildFor(platform) != null, toolchain.CannotBuildFor(platform) ?? "");
        return toolchain!;
    }

    public static IEnumerable<TheoryDataRow<string, bool>> Apps()
    {
        foreach (string app in TestEnvironment.AppNames())
        {
            yield return new TheoryDataRow<string, bool>(app, false);
            yield return new TheoryDataRow<string, bool>(app, true);
        }
    }

    [Theory]
    [MemberData(nameof(Apps))]
    public void An_application_prints_the_same_with_a_shadow_stack(string app, bool checks)
    {
        CToolchain toolchain = Toolchain();
        string program = "Apps/" + app;
        BuildOptions options = checks ? BuildOptions.Checks : TestEnvironment.RequiredOptions(program);

        CCompileResult compiled = TestEnvironment.Transpile(program, COutputMode.SingleFile, options, TestEnvironment.ShadowVariant);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        Assert.Contains(CEmitter.ShadowStackDefine, compiled.Emit!.Defines);

        CBuildResult built = CBuilder.Build(compiled.Emit, toolchain);
        Assert.True(built.Success, $"Building with {toolchain.Name} failed:\n{built.Log}");
        TestEnvironment.AssertNoUninitializedRead(built);

        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
        Assert.Equal(TestEnvironment.ExpectedOutput(program, options), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        int expectedExitCode = TestEnvironment.ExpectedExitCode(program);
        Assert.True(expectedExitCode == run.ExitCode, $"Exit code {run.ExitCode}, expected {expectedExitCode}.\nStandard error:\n{run.StandardError}");
    }

    public static IEnumerable<TheoryDataRow<string, string, bool>> ThreadApps()
    {
        foreach (string app in TestEnvironment.ThreadAppNames())
        {
            foreach (ThreadSetup model in ThreadSetup.Models.Prepend(ThreadSetup.Native))
            {
                yield return new TheoryDataRow<string, string, bool>(app, model.Name, false);
                yield return new TheoryDataRow<string, string, bool>(app, model.Name, true);
            }
        }
    }

    [Theory]
    [MemberData(nameof(ThreadApps))]
    public void A_thread_application_prints_the_same_with_a_shadow_stack(string app, string threads, bool checks)
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Real threads and thread emulation with a stack per thread need Windows, and the other kind is tested together with them.");
        ThreadSetup.BuildRunAndCompare(
            "Threads/" + app, ThreadSetup.Parse(threads), checks ? BuildOptions.Checks : BuildOptions.Default,
            COutputMode.SingleFile, Toolchain(), variant: TestEnvironment.ShadowVariant);
    }

    public static IEnumerable<TheoryDataRow<string, string, string>> LegacyThreadApps()
    {
        // The oldest Windows and its compiler (C89), which runs on this machine as a 64-bit program, and 32-bit x86, where
        // thread-local variables and atomic operations differ most. A 32-bit program is built and not run on a 64-bit machine.
        foreach (string platform in new[] { "win-xp-x64", "win-xp", "win-10-x86" })
        {
            foreach (string app in TestEnvironment.ThreadAppNames())
            {
                foreach (ThreadSetup model in ThreadSetup.Models.Prepend(ThreadSetup.Native))
                {
                    yield return new TheoryDataRow<string, string, string>(platform, app, model.Name);
                }
            }
        }
    }

    [Theory]
    [MemberData(nameof(LegacyThreadApps))]
    public void A_thread_application_builds_with_a_shadow_stack_for_an_older_Windows_and_for_32_bit(string name, string app, string threads)
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Needs Windows.");
        NativePlatform platform = Assert.IsType<NativePlatform>(PlatformCatalog.Find(name));
        ThreadSetup.BuildRunAndCompare(
            "Threads/" + app, ThreadSetup.Parse(threads), BuildOptions.Default,
            COutputMode.SingleFile, Toolchain(platform), platform, variant: TestEnvironment.ShadowVariant);
    }

    // ---- The generated C ------------------------------------------------------------------------------

    private static (CEmitResult Emit, string Text) Generate(string program, string folder, Action<CEmitterOptions> configure)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "shadow-stack", folder);
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        var options = new CEmitterOptions { GarbageCollector = CEmitter.PortableCollector };
        configure(options);
        CCompileResult compiled = CCompiler.Compile(TestEnvironment.ProgramDirectory(program), directory, options);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        string text = string.Join("\n", compiled.Emit!.SourceFiles.Concat(compiled.Emit.HeaderFiles).Select(path => TestEnvironment.NormalizeNewlines(File.ReadAllText(path))));
        return (compiled.Emit, text);
    }

    // (The collector's own files name the macro CS2X_SHADOW_STACK, in what they say about themselves and where they read the stack.)
    private static readonly string[] Signs = { "CS2X_SHADOW_PUSH", "cs2x_shadow_top", "cs2x_shadow_frame", "} roots;", "cs2x_gc_safepoint", "CS2X_GC_POLL", "cs2x_gc_stop_wanted" };

    [Fact]
    public void A_program_built_without_the_option_has_nothing_of_the_shadow_stack()
    {
        // Without threads, with real threads and with both kinds of emulation: no frame, no chain, no poll.
        foreach ((string program, string folder, CThreadEmulation emulation) in new[]
        {
            ("Apps/Classes", "plain", CThreadEmulation.None),
            ("Threads/ThreadGarbage", "plain-native", CThreadEmulation.None),
            ("Threads/ThreadGarbage", "plain-stackful", CThreadEmulation.Stackful),
            ("Threads/ThreadGarbage", "plain-nested", CThreadEmulation.Nested)
        })
        {
            (CEmitResult emit, string text) = Generate(program, folder, options => options.ThreadEmulation = emulation);
            Assert.DoesNotContain(CEmitter.ShadowStackDefine, emit.Defines);
            foreach (string sign in Signs)
            {
                Assert.False(text.Contains(sign, StringComparison.Ordinal), $"'{program}' built without a shadow stack ({folder}) contains '{sign}'.");
            }
        }
    }

    [Fact]
    public void With_the_option_a_function_keeps_its_references_in_a_frame_on_the_chain()
    {
        (CEmitResult emit, string text) = Generate("Threads/ThreadGarbage", "frames", options => { options.ShadowStack = true; options.ThreadEmulation = CThreadEmulation.Stackful; });
        Assert.Contains(CEmitter.ShadowStackDefine, emit.Defines);
        Assert.Contains("Built with: a shadow stack", text);

        // A function that calls and allocates: its references are members of "roots", which is on the chain from entry to every way out.
        string run = Function(text, "static void Worker_Run(Worker* self)");
        Assert.Contains("    struct\n    {\n        cs2x_shadow_frame link;\n        Node* tree;\n", run);
        Assert.Contains("    CS2X_SHADOW_PUSH(roots);\n", run);
        Assert.Contains("    CS2X_SHADOW_POP(roots);\n", run);
        Assert.Contains("roots.tree = ", run);

        // A local named as the link of the frame gets another name, in the frame or out of it.
        // This one is out of it: between where it is assigned and where it is last read nothing
        // can collect, so it is a plain variable, and the member it is stored in holds the object
        // from then on (CEmitter.Frames.cs).
        Assert.Contains("    Node* link_2;\n", run);
        Assert.DoesNotContain("roots.link_2", run);
        Assert.Contains("roots.chain = link_2;", run);

        // A function that changes its parameter holds it itself; the caller holds what it passes.
        string depthOf = Function(text, "static cs2x_int32 Worker_DepthOf(Node* node_in)");
        Assert.Contains("roots.node = node_in;", depthOf);

        // It calls nothing and allocates nothing, but it has a loop, where a thread can be switched: it is on the chain.
        Assert.Contains("cs2x_shadow_frame link;", depthOf);
    }

    [Fact]
    public void A_function_that_cannot_be_running_when_a_collection_starts_has_no_frame_on_the_chain()
    {
        // Without threads a collection starts in an allocation only: a function that calls nothing and allocates nothing is never on the chain.
        (_, string text) = Generate("Threads/ThreadGarbage", "leaf", options => { options.ShadowStack = true; options.ThreadEmulation = CThreadEmulation.Nested; });
        string nested = Function(text, "static cs2x_int32 Worker_DepthOf(Node* node_in)");
        Assert.Contains("cs2x_shadow_frame link;", nested);

        (_, string plain) = Generate("Apps/Classes", "leaf-plain", options => options.ShadowStack = true);
        Assert.Contains("CS2X_SHADOW_PUSH(roots);", plain);
        int withoutLink = 0;
        foreach (string part in plain.Split("\n}\n"))
        {
            if (part.Contains("    } roots;\n", StringComparison.Ordinal) && !part.Contains("cs2x_shadow_frame link;", StringComparison.Ordinal))
            {
                withoutLink++;
                Assert.DoesNotContain("CS2X_SHADOW_PUSH(roots);", part);
                Assert.DoesNotContain("CS2X_SHADOW_POP(roots);", part);
            }
        }
        Assert.True(withoutLink > 0, "No function of the program keeps its references off the chain.");
    }

    [Fact]
    public void With_real_threads_a_collection_stops_the_others_by_asking_them()
    {
        NativePlatform windows = Assert.IsType<NativePlatform>(PlatformCatalog.Find("win-10"));
        (CEmitResult emit, string text) = Generate("Threads/ThreadGarbage", "native", options => { options.ShadowStack = true; options.Platform = windows; });
        Assert.Equal(CThreadModel.Native, emit.ThreadModel);

        // The points where a thread can be stopped are where an emulated thread can be switched: counted in loops.
        Assert.Contains("#define CS2X_GC_POLL() ", text);
        Assert.Contains("yield_count", Function(text, "static void Worker_Run(Worker* self)"));

        // A thread that waits says so before, and the collection does not wait for it.
        Assert.Contains("CS2X_GC_SAFE(WaitForSingleObject(", text);

        // Without the option the same program is stopped from outside, and has no polls.
        (_, string scanned) = Generate("Threads/ThreadGarbage", "native-scanned", options => options.Platform = windows);
        Assert.Contains("SuspendThread(thread->handle)", scanned);
        Assert.DoesNotContain("yield_count", Function(scanned, "static void Worker_Run(Worker* self)"));
        Assert.DoesNotContain("CS2X_GC_SAFE(", scanned);
    }

    [Fact]
    public void A_platform_whose_stack_the_collector_cannot_read_gets_a_shadow_stack_by_itself()
    {
        NativePlatform bare = PlatformCatalog.ForHost(OperatingSystemFamily.Other, new Version(1, 0), CpuArchitecture.Other, 32, Endianness.Big);
        Assert.False(CPlatformSettings.For(bare).HasStackScan);
        (CEmitResult emit, string text) = Generate("Apps/Classes", "bare", options => options.Platform = bare);
        Assert.Contains(CEmitter.ShadowStackDefine, emit.Defines);
        Assert.Contains("CS2X_SHADOW_PUSH(roots);", text);

        foreach (string name in new[] { "win-xp", "win-7", "win-7-x86", "win-10", "win-10-x86", "win-11" })
        {
            Assert.True(CPlatformSettings.For(Assert.IsType<NativePlatform>(PlatformCatalog.Find(name))).HasStackScan, name);
        }
    }

    // ---- The option -----------------------------------------------------------------------------------

    [Fact]
    public void BoehmGC_has_no_use_for_a_shadow_stack_and_the_option_is_refused_with_it()
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "shadow-stack", "boehm");
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        CCompileResult compiled = CCompiler.Compile(
            TestEnvironment.ProgramDirectory("Apps/HelloWorld"), directory, new CEmitterOptions { GarbageCollector = CEmitter.BoehmCollector, ShadowStack = true });
        Assert.False(compiled.Success);
        Assert.Null(compiled.Emit);
        string message = Assert.Single(compiled.Diagnostics, diagnostic => diagnostic.IsError).ToString();
        Assert.Contains(CCompiler.EmitErrorId, message);
        Assert.Contains("A shadow stack (--shadow-stack) is a way PortableGC finds references; garbage collector 'boehm' has no use for it.", message);

        string rejected = Path.Combine(TestEnvironment.ArtifactsDirectory, "cli", "shadow-stack-boehm");
        if (Directory.Exists(rejected)) Directory.Delete(rejected, recursive: true);
        // The command line refuses it as it refuses a wrong option: exit code 2 and nothing written.
        // (Other tests replace Console.Error at the same time, so what it says is not read here.)
        Assert.Contains(
            "cs2x: --shadow-stack is a way PortableGC finds references; garbage collector 'boehm' has no use for it. Build with --gc portable.",
            CommandLine(2, TestEnvironment.ProgramDirectory("Apps/HelloWorld"), "-o", rejected, "--gc", "boehm", "--shadow-stack").Error);
        Assert.False(Directory.Exists(rejected), "A rejected command line must not write anything.");
    }

    [Fact]
    public void The_command_line_has_the_option_and_lists_it_in_its_help()
    {
        string help = CommandLine(0, "--help").Output;
        Assert.Contains("  --gc <name> ", help);
        Assert.Contains("  --shadow-stack ", help);

        string project = TestEnvironment.ProgramDirectory("Apps/HelloWorld");
        foreach (bool shadow in new[] { false, true })
        {
            string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "cli", shadow ? "shadow-stack" : "shadow-stack-without");
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
            string[] arguments = { project, "-o", directory, "--quiet", "--gc", "portable" };
            CommandLine(0, shadow ? arguments.Append("--shadow-stack").ToArray() : arguments);
            string text = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "HelloWorld.c")));
            Assert.Equal(shadow, text.Contains("#define CS2X_SHADOW_STACK 1\n", StringComparison.Ordinal));
            Assert.Equal(shadow, text.Contains("CS2X_SHADOW_PUSH(roots);", StringComparison.Ordinal));
        }

        string unknown = Path.Combine(TestEnvironment.ArtifactsDirectory, "cli", "gc-unknown");
        Assert.Contains("cs2x: garbage collector 'other' is not supported. It is --gc portable or --gc boehm.", CommandLine(2, project, "-o", unknown, "--gc", "other").Error);
        Assert.False(Directory.Exists(unknown), "A rejected command line must not write anything.");
    }

    /// <summary>Runs the command line, which must end with this exit code, and returns what it wrote.</summary>
    private static TestEnvironment.CommandLineResult CommandLine(int exitCode, params string[] arguments)
    {
        TestEnvironment.CommandLineResult result = TestEnvironment.CommandLine(arguments);
        Assert.True(exitCode == result.ExitCode, $"Exit code {result.ExitCode}, expected {exitCode}.\n{result.Error}");
        return result;
    }

    /// <summary>The definition of a generated function, from its signature to its closing brace.</summary>
    private static string Function(string text, string signature)
    {
        int start = text.IndexOf("\n" + signature + "\n{\n", StringComparison.Ordinal);
        Assert.True(start >= 0, $"The generated C has no function '{signature}'.");
        int end = text.IndexOf("\n}\n", start, StringComparison.Ordinal);
        Assert.True(end >= 0);
        return text.Substring(start + 1, end - start + 2);
    }
}

using CS2X.Core.Platforms;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The shadow stack: PortableGC is shown the references a function holds by the generated code,
/// and reads no stack and no register. It is what a platform has whose programs cannot read
/// their own stack, WebAssembly (wasm-2.0) and asm.js (asmjs), and nothing else: every other
/// platform has its stack and registers read, and no option of a build changes either
/// (CPlatformSettings.HasStackScan). So it is tested for those two platforms only.
///
/// Every test application is built for WebAssembly and run in the collector's stress mode
/// (CEmitterOptions.CollectorStress): a collection at every allocation, and what it frees is
/// overwritten. These are builds with PortableGC for platforms that have no other collector,
/// so a test run with BoehmGC has none of them (TestEnvironment.HostedInThisRun). A reference the generated code does
/// not show the collector is then used after its object was overwritten, and the program prints
/// something else or ends with an error. Without the SDK of a platform its tests are reported
/// as skipped (TestEnvironment.HostedToolchain).
///
/// The applications are not run that way for asm.js. The generated C of an application is the
/// same for both platforms, line for line but the one that names the platform, and the shadow
/// stack is plain C of the generated code and the collector, which a compiler adds nothing
/// to, so the builds for WebAssembly are the test of it. An asm.js program runs in a browser
/// only (BrowserProgram), and every such run is a start of Firefox. What asm.js has of its
/// own under the shadow stack is the threads of a program taking turns on one thread, and
/// those are run for it in the stress mode: AsmJsThreadTests. The tests below that read
/// generated C read that of asm.js too.
/// </summary>
public sealed class ShadowStackTests
{
    /// <summary>The platforms with a shadow stack.</summary>
    public static readonly string[] Platforms = { "wasm-2.0", "asmjs" };

    private static HostedPlatform Hosted(string name) => Assert.IsType<HostedPlatform>(TestEnvironment.FindPlatform(name));

    /// <summary>True when the programs of the platforms with a shadow stack are built and run in this test run.</summary>
    public static bool InThisRun => TestEnvironment.HostedInThisRun;

    /// <summary>The ones whose applications are run in the stress mode: see above.</summary>
    public static readonly string[] StressPlatforms = { "wasm-2.0" };

    public static IEnumerable<TheoryDataRow<string, string, bool>> Apps()
    {
        foreach (string platform in StressPlatforms)
        {
            foreach (string app in TestEnvironment.AppNames())
            {
                yield return new TheoryDataRow<string, string, bool>(platform, app, false);
                yield return new TheoryDataRow<string, string, bool>(platform, app, true);
            }
        }
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Apps))]
    public void An_application_prints_the_same_with_a_shadow_stack(string name, string app, bool checks)
    {
        HostedPlatform platform = Hosted(name);
        CToolchain toolchain = TestEnvironment.HostedToolchain(platform);
        string program = "Apps/" + app;
        BuildOptions options = checks ? BuildOptions.Checks : TestEnvironment.RequiredOptions(program);

        CCompileResult compiled = TestEnvironment.Transpile(program, COutputMode.SingleFile, options, TestEnvironment.StressVariant, platform);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        Assert.Contains(CEmitter.ShadowStackDefine, compiled.Emit!.Defines);

        CBuildResult built = CBuilder.Build(compiled.Emit, toolchain);
        Assert.True(built.Success, $"Building for {platform.FullName} failed:\n{built.Log}");
        TestEnvironment.AssertNoUninitializedRead(built);
        Assert.True(built.RunCommand.Count > 0, "Nothing on this machine runs the program: " + built.CannotRun);

        ProcessResult run = built.Run(Array.Empty<string>(), TimeSpan.FromMinutes(10));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
        Assert.Equal(TestEnvironment.ExpectedOutput(program, options), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        int expectedExitCode = TestEnvironment.ExpectedExitCode(program);
        Assert.True(expectedExitCode == run.ExitCode, $"Exit code {run.ExitCode}, expected {expectedExitCode}.\nStandard error:\n{run.StandardError}");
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
    public void A_program_for_a_platform_whose_stack_is_read_has_nothing_of_the_shadow_stack()
    {
        // Without threads, with real threads and with both kinds of emulation: no frame, no chain, no poll.
        NativePlatform windows = Assert.IsType<NativePlatform>(TestEnvironment.FindPlatform("win-10 x64"));
        foreach ((string program, string folder, CThreadEmulation emulation) in new[]
        {
            ("Apps/Classes", "plain", CThreadEmulation.None),
            ("Threads/ThreadGarbage", "plain-native", CThreadEmulation.None),
            ("Threads/ThreadGarbage", "plain-stackful", CThreadEmulation.Stackful),
            ("Threads/ThreadGarbage", "plain-nested", CThreadEmulation.Nested)
        })
        {
            (CEmitResult emit, string text) = Generate(program, folder, options => { options.Platform = windows; options.ThreadEmulation = emulation; });
            Assert.DoesNotContain(CEmitter.ShadowStackDefine, emit.Defines);
            Assert.DoesNotContain("Built with: a shadow stack", text);
            foreach (string sign in Signs)
            {
                Assert.False(text.Contains(sign, StringComparison.Ordinal), $"'{program}' built without a shadow stack ({folder}) contains '{sign}'.");
            }
        }
    }

    [Fact]
    public void With_a_shadow_stack_a_function_keeps_its_references_in_a_frame_on_the_chain()
    {
        // asm.js has no threads: the threads of the program take turns on one (thread emulation, the nested kind).
        (CEmitResult emit, string text) = Generate("Threads/ThreadGarbage", "frames", options => options.Platform = Hosted("asmjs"));
        Assert.Equal(CThreadModel.Nested, emit.ThreadModel);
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
        (_, string text) = Generate("Threads/ThreadGarbage", "leaf", options => options.Platform = Hosted("asmjs"));
        string nested = Function(text, "static cs2x_int32 Worker_DepthOf(Node* node_in)");
        Assert.Contains("cs2x_shadow_frame link;", nested);

        (_, string plain) = Generate("Apps/Classes", "leaf-plain", options => options.Platform = Hosted("asmjs"));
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
    public void A_platform_the_collector_has_no_part_for_yet_gets_a_shadow_stack_until_it_has()
    {
        NativePlatform bare = PlatformCatalog.ForHost(OperatingSystemFamily.Other, new Version(1, 0), CpuArchitecture.Other, 32, Endianness.Big);
        Assert.False(CPlatformSettings.For(bare).HasStackScan);
        (CEmitResult emit, string text) = Generate("Apps/Classes", "bare", options => options.Platform = bare);
        Assert.Contains(CEmitter.ShadowStackDefine, emit.Defines);
        Assert.Contains("CS2X_SHADOW_PUSH(roots);", text);

        foreach (string name in new[] { "win-xp x86", "win-7 x64", "win-7 x86", "win-10 x64", "win-10 x86", "win-11 x64" })
        {
            Assert.True(CPlatformSettings.For(Assert.IsType<NativePlatform>(TestEnvironment.FindPlatform(name))).HasStackScan, name);
        }
    }

    /// <summary>
    /// A Native Client program is machine code with a stack and registers, which the collector
    /// reads. A WebAssembly or asm.js function keeps its locals where nothing can read them,
    /// and what Binaryen offers for that ("spill-pointers") misses two references that are
    /// copied as one 64-bit value: those platforms have a shadow stack, and nothing turns it off.
    /// </summary>
    [Fact]
    public void Of_the_hosted_platforms_only_Native_Client_has_a_stack_the_collector_reads()
    {
        foreach (string name in new[] { "nacl-37 x64", "nacl-37 x86", "pnacl-37" })
        {
            CS2X.Core.Platforms.Platform platform = Assert.IsType<HostedPlatform>(TestEnvironment.FindPlatform(name));
            Assert.True(CPlatformSettings.For(platform).HasStackScan, name);
            (CEmitResult emit, string text) = Generate("Apps/Classes", "scan-" + name, options => options.Platform = platform);
            Assert.DoesNotContain(CEmitter.ShadowStackDefine, emit.Defines);

            // Nothing tells where the stack ends there, so main says it and then calls the program.
            Assert.Contains("cs2x_gc_stack_cold = (char*)(&cold + 1);", text);
            Assert.Contains("return cs2x_program_call(argc, argv);", text);
            foreach (string sign in new[] { "CS2X_SHADOW_PUSH", "cs2x_shadow_top", "cs2x_shadow_frame", "} roots;" })
            {
                Assert.False(text.Contains(sign, StringComparison.Ordinal), $"A program for {name} contains '{sign}'.");
            }
        }

        foreach (string name in Platforms)
        {
            CS2X.Core.Platforms.Platform platform = Assert.IsType<HostedPlatform>(TestEnvironment.FindPlatform(name));
            Assert.False(CPlatformSettings.For(platform).HasStackScan, name);
            (CEmitResult emit, string text) = Generate("Apps/Classes", "shadow-" + name, options => options.Platform = platform);
            Assert.Contains(CEmitter.ShadowStackDefine, emit.Defines);
            Assert.Contains("CS2X_SHADOW_PUSH(roots);", text);
            Assert.Contains("Built with: a shadow stack", text);
            Assert.DoesNotContain("cs2x_program_call", text);
        }
    }

    // ---- The option -----------------------------------------------------------------------------------

    [Fact]
    public void The_platform_decides_and_the_command_line_has_no_option_for_it()
    {
        string help = CommandLine(0, "--help").Output;
        Assert.Contains("  --gc <name> ", help);
        Assert.DoesNotContain("--shadow-stack", help);

        // What was an option once is refused like any word the command line does not know: exit code 2 and nothing written.
        string project = TestEnvironment.ProgramDirectory("Apps/HelloWorld");
        string rejected = Path.Combine(TestEnvironment.ArtifactsDirectory, "cli", "shadow-stack-option");
        if (Directory.Exists(rejected)) Directory.Delete(rejected, recursive: true);
        Assert.Contains("cs2x: unknown option '--shadow-stack'.", CommandLine(2, project, "-o", rejected, "--shadow-stack").Error);
        Assert.False(Directory.Exists(rejected), "A rejected command line must not write anything.");

        // The same command line writes a program with a shadow stack for a platform that has one, and without for one that has none.
        foreach ((string platform, bool shadow) in new[] { ("win-10 x64", false), ("nacl-37 x64", false), ("pnacl-37", false), ("wasm-2.0", true), ("asmjs", true) })
        {
            string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "cli", "shadow-stack-" + TestEnvironment.PathName(platform));
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
            CommandLine(0, project, "-o", directory, "--output-type", "exe-source", "--quiet", "--gc", "portable", "--platform", platform);
            string text = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "HelloWorld.c")));
            Assert.True(shadow == text.Contains("#define CS2X_SHADOW_STACK 1\n", StringComparison.Ordinal), platform);
            Assert.True(shadow == text.Contains("CS2X_SHADOW_PUSH(roots);", StringComparison.Ordinal), platform);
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

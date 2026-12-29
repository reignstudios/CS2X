using System.Collections.Concurrent;
using CS2X.Core.Platforms;
using CS2X.Core.Targets;
using CS2X.Core.Tools;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// A program of the Micro runtime built as a library (AGENTS.md, "Libraries" and "Micro
/// runtime"): the C emitter writes it as it writes every library, and the runtime has its own
/// copies of cs2x_library.h, the shutdown flag and the code for a thread of a host, which
/// there has no collector to tell and no try frames to keep.
///
/// The library of these tests is Tests/Libraries/MicroCalled, which is Tests/Libraries/Called
/// for a program without a collector: the same exported methods, so the host in C that calls
/// from its threads is the same one (Tests/Libraries/Hosts/host_callers.c). It prints how many
/// objects are left when it ends. Programs of Tests/Micro run as libraries too, on a thread of
/// a host (host_run.c). The collector of the test run has no part here: this runtime has none.
/// </summary>
public sealed class MicroLibraryTests
{
    private const string Called = "MicroCalled";

    private static string LibraryDirectory => Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Libraries", Called);

    private static readonly ConcurrentDictionary<string, Lazy<CCompileResult>> Transpiled = new();

    /// <summary>Transpiles a project as a library of the Micro runtime, once for each kind, output mode and platform: artifacts/tests/MicroLibrary-MicroCalled-dynamic.</summary>
    private static CCompileResult Transpile(string project, LibraryKind kind, COutputMode mode = COutputMode.SingleFile, Platform? platform = null)
    {
        string folder = "MicroLibrary-" + Path.GetFileName(project) + "-" + kind.ToString().ToLowerInvariant()
            + (mode == COutputMode.MultipleFiles ? "-multi" : "") + (platform == null ? "" : "-" + TestEnvironment.PathName(platform));
        CCompileResult compiled = Transpiled.GetOrAdd(folder, _ => new Lazy<CCompileResult>(() =>
        {
            string output = Path.Combine(TestEnvironment.ArtifactsDirectory, folder);
            Directory.CreateDirectory(output);
            return CCompiler.Compile(project, output, new CEmitterOptions { OutputMode = mode, Platform = platform, Library = kind });
        })).Value;
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        return compiled;
    }

    private static string Expected => TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(LibraryDirectory, "expected.txt")));

    private static string All(CEmitResult emit) => string.Join("\n", emit.SourceFiles.Concat(emit.HeaderFiles).Select(File.ReadAllText)).Replace("\r\n", "\n");

    public static IEnumerable<TheoryDataRow<string, LibraryKind, bool>> Libraries()
    {
        foreach (string compiler in new[] { "clang", "gcc", "msvc" })
        {
            foreach (LibraryKind kind in new[] { LibraryKind.Dynamic, LibraryKind.Static })
            {
                foreach (bool multiFile in new[] { false, true })
                {
                    var row = new TheoryDataRow<string, LibraryKind, bool>(compiler, kind, multiFile);
                    if (compiler == "gcc" && !TestEnvironment.GccInThisRun) row.Skip = GccDataAttribute.OnlyOnLinux;
                    yield return row;
                }
            }
        }
    }

    /// <summary>
    /// The host calls from four threads at once, from twenty short ones and from its first
    /// thread while a thread of the program works: every call returns what the host computes
    /// itself, every thread has its own [ThreadStatic] fields and its own Thread, some give
    /// back what the program keeps for them (cs2x_thread_detach), and the program has freed
    /// every object it made when it ends. It runs several times, as every program with threads
    /// of the system does.
    /// </summary>
    [Theory]
    [MemberData(nameof(Libraries))]
    public void A_host_calls_exported_methods_from_its_threads_while_the_program_runs(string compiler, LibraryKind kind, bool multiFile)
    {
        CToolchain toolchain = LibraryTests.Compiler(compiler);
        CCompileResult compiled = Transpile(LibraryDirectory, kind, multiFile ? COutputMode.MultipleFiles : COutputMode.SingleFile);
        Assert.Equal(CEmitter.NoCollector, compiled.Emit!.GarbageCollector);
        Assert.Contains(CEmitter.HostThreadsDefine, compiled.Emit.Defines);
        Assert.Equal(CThreadModel.Native, compiled.Emit.ThreadModel);
        CBuildResult library = LibraryTests.Build(compiled, toolchain);
        string host = LibraryTests.BuildHost("host_callers", compiled.Emit, library, toolchain);
        for (int run = 0; run < ThreadSetup.Native.Runs; run++) LibraryTests.RunAndCompare(host, Expected, 0);

        // Something that is thrown in an exported method ends the program, as everywhere in this runtime: the host does not get the call back.
        ProcessResult failed = ProcessRunner.Run(host, new[] { "fail" }, timeout: TimeSpan.FromMinutes(2));
        Assert.False(failed.TimedOut, "The host did not finish in time.\n" + failed.Output);
        Assert.Equal("host: starts a thread for CS2X_Main\nlibrary: started\n", TestEnvironment.NormalizeNewlines(failed.StandardOutput));
        Assert.Contains("InvalidOperationException", failed.StandardError);
        Assert.Contains("the host asked for 5", failed.StandardError);
        Assert.Equal(1, failed.ExitCode);
    }

    [Theory]
    [InlineData("clang")]
    [GccData]
    public void A_library_compiles_as_strict_C89(string compiler)
    {
        CToolchain toolchain = LibraryTests.Compiler(compiler);
        CCompileResult compiled = Transpile(LibraryDirectory, LibraryKind.Static);
        CBuildResult library = LibraryTests.Build(compiled, toolchain, new CBuildOptions
        {
            Standard = CStandard.C89,
            ExecutablePath = Path.Combine(compiled.Emit!.OutputDirectory, toolchain.Name + "-c89", CBuilder.LibraryFileName(Called, LibraryKind.Static, (NativePlatform)compiled.Emit.PlatformSettings.Platform))
        });
        string host = LibraryTests.BuildHost("host_callers", compiled.Emit, library, toolchain);
        LibraryTests.RunAndCompare(host, Expected, 0);
    }

    [Theory]
    [InlineData("clang")]
    [GccData]
    [InlineData("msvc")]
    public void A_dynamic_library_shows_its_host_the_names_of_the_header_and_the_exported_methods_and_no_other(string compiler)
    {
        CToolchain toolchain = LibraryTests.Compiler(compiler);
        CCompileResult compiled = Transpile(LibraryDirectory, LibraryKind.Dynamic);
        CBuildResult library = LibraryTests.Build(compiled, toolchain);
        IReadOnlyList<string>? names = LibraryTests.VisibleNames(library.ExecutablePath!, out string why);
        Assert.SkipWhen(names == null, why);
        Assert.Equal(
            new[] { "CS2X_Main", "CS2X_Shutdown", "called_background", "called_calls", "called_fail", "called_running", "called_thread", "called_ticks", "called_wait", "called_work", "cs2x_thread_detach" },
            names!.OrderBy(name => name, StringComparer.Ordinal));
    }

    public static IEnumerable<TheoryDataRow<string, string, LibraryKind>> Programs()
    {
        (string Program, LibraryKind Kind)[] programs =
        {
            ("Basics", LibraryKind.Static),
            ("Dictionaries", LibraryKind.Dynamic),
            ("Temporaries", LibraryKind.Static),
            ("Threads", LibraryKind.Dynamic),
            ("Threads", LibraryKind.Static),
            ("Unhandled", LibraryKind.Dynamic)
        };
        foreach (string compiler in new[] { "clang", "gcc", "msvc" })
        {
            foreach ((string program, LibraryKind kind) in programs)
            {
                var row = new TheoryDataRow<string, string, LibraryKind>(compiler, program, kind);
                if (compiler == "gcc" && !TestEnvironment.GccInThisRun) row.Skip = GccDataAttribute.OnlyOnLinux;
                yield return row;
            }
        }
    }

    [Theory]
    [MemberData(nameof(Programs))]
    public void A_program_prints_as_a_library_on_a_thread_of_its_host_what_it_prints_as_an_executable(string compiler, string program, LibraryKind kind)
    {
        CToolchain toolchain = LibraryTests.Compiler(compiler);
        CCompileResult compiled = Transpile(Path.Combine(MicroEnvironment.Directory, program), kind);
        CBuildResult library = LibraryTests.Build(compiled, toolchain);
        string host = LibraryTests.BuildHost("host_run", compiled.Emit!, library, toolchain);
        LibraryTests.RunAndCompare(host, MicroEnvironment.Expected(program), MicroEnvironment.ExpectedExitCode(program));
    }

    [Fact]
    public void Its_C_is_the_library_of_every_C_program_with_the_runtime_of_its_own()
    {
        CEmitResult emit = Transpile(LibraryDirectory, LibraryKind.Dynamic).Emit!;
        Assert.Contains(CEmitter.LibraryDefine, emit.Defines);
        Assert.Contains(CEmitter.LibraryDynamicDefine, emit.Defines);
        Assert.Contains("CS2X_GC_NONE", emit.Defines);
        string all = All(emit);

        // What the emitter writes for every library.
        Assert.Contains("\nCS2X_LIBRARY_EXPORT int CS2X_LIBRARY_CALL CS2X_Main(int argc, char** argv)\n{", all);
        Assert.Contains("\nCS2X_LIBRARY_EXPORT void CS2X_LIBRARY_CALL CS2X_Shutdown(void)\n{\n    cs2x_shutdown_flag = 1;\n}", all);
        Assert.Contains("\nCS2X_LIBRARY_EXPORT void CS2X_LIBRARY_CALL cs2x_thread_detach(void)\n{\n    cs2x_host_detach();\n}", all);
        Assert.Contains("    cs2x_host_enter(&call);\n", all);
        Assert.DoesNotContain("\nint main(", all);

        // The header and the code for a thread of a host are those of this runtime: nothing for a collector, nothing of try frames.
        Assert.Contains("a CS2X program of the Micro runtime", all);
        Assert.Contains("\nvoid cs2x_host_enter(cs2x_host_call* call)\n{\n    call->unused = 0;\n", all);
        Assert.DoesNotContain("cs2x_gc_host_enter", all);
        Assert.DoesNotContain("cs2x_try_top", all);
        Assert.DoesNotContain("setjmp(", all);
        Assert.DoesNotContain("cs2x_gc_add_roots", all);

        // A library without an exported method is the program it is as an executable: Basics starts no thread and has nothing of threads.
        CEmitResult plain = Transpile(Path.Combine(MicroEnvironment.Directory, "Basics"), LibraryKind.Static).Emit!;
        Assert.Equal(CThreadModel.None, plain.ThreadModel);
        Assert.DoesNotContain(CEmitter.HostThreadsDefine, plain.Defines);
        string plainC = All(plain);
        Assert.Contains("\nCS2X_LIBRARY_EXPORT void CS2X_LIBRARY_CALL cs2x_thread_detach(void)\n{\n}", plainC);
        Assert.DoesNotContain("cs2x_host_enter", plainC);

        // An executable of the same project has nothing of a library but the flag nothing sets.
        CCompileResult executable = MicroEnvironment.Transpile("Basics", COutputMode.SingleFile, BuildOptions.Default);
        string program = All(executable.Emit!);
        Assert.Contains("\nint main(int argc, char** argv)\n{", program);
        Assert.DoesNotContain("CS2X_LIBRARY_EXPORT", program);
        Assert.DoesNotContain("cs2x_library_returns();", program);
    }

    [Theory]
    [InlineData("wasm-2.0", true)]
    [InlineData("asmjs", false)]
    [InlineData("nacl-37 x64", true)]
    [InlineData("pnacl-37", true)]
    public void For_a_hosted_platform_the_threads_of_a_host_call_where_the_platform_has_threads(string name, bool threads)
    {
        // The C alone: no compiler is needed. asm.js has one thread, so there the threads of the program are emulated and the host calls on the thread that runs CS2X_Main.
        CEmitResult emit = Transpile(LibraryDirectory, LibraryKind.Static, platform: TestEnvironment.FindPlatform(name)).Emit!;
        Assert.Equal(threads, emit.Defines.Contains(CEmitter.HostThreadsDefine));
        Assert.Equal(threads ? CThreadModel.Native : CThreadModel.Nested, emit.ThreadModel);
        string all = All(emit);
        Assert.Equal(threads, all.Contains("    cs2x_host_enter(&call);\n"));
        Assert.DoesNotContain("cs2x_shadow", all);
        Assert.True(File.Exists(Path.Combine(emit.OutputDirectory, CEmitter.LibraryHeaderName)), "No header next to the C of the library.");
    }

    /// <summary>True when the programs of the hosted platforms are built and run in this test run (TheoryWhen).</summary>
    public static bool HostedInThisRun => TestEnvironment.HostedInThisRun;

    /// <summary>
    /// A hosted platform has no library file: the C of the library is compiled with the C of
    /// the host into one program (HostedLibraryTests), here for the platforms whose threads are
    /// real ones, with the host that calls from its threads. It is run by what the machine has
    /// for the platform.
    /// </summary>
    [TheoryWhen(nameof(HostedInThisRun))]
    [InlineData("wasm-2.0")]
    [InlineData("nacl-37 x64")]
    [InlineData("nacl-37 x86")]
    [InlineData("pnacl-37")]
    public void The_source_of_a_library_runs_with_a_host_in_C_on_a_hosted_platform(string name)
    {
        HostedPlatform platform = Assert.IsType<HostedPlatform>(TestEnvironment.FindPlatform(name));
        CToolchain toolchain = TestEnvironment.HostedToolchain(platform);
        CEmitResult emit = Transpile(LibraryDirectory, LibraryKind.Static, platform: platform).Emit!;
        Assert.Contains(CEmitter.HostThreadsDefine, emit.Defines);

        string[] hostSources = { Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Libraries", "Hosts", "host_callers.c") };
        var buildOptions = new CBuildOptions { HostSources = hostSources, ExecutablePath = Path.Combine(emit.OutputDirectory, "host_callers", "host_callers-" + toolchain.Name) };
        CBuildResult built = CBuilder.Build(emit, toolchain, buildOptions);
        Assert.True(built.Success, $"Building the host with {toolchain.Name} failed:\n{built.Log}");
        if (built.RunCommand.Count == 0)
        {
            Assert.False(string.IsNullOrEmpty(built.CannotRun), "A program that cannot be run here says why.");
            return;
        }

        for (int run = 0; run < ThreadSetup.Native.Runs; run++)
        {
            ProcessResult ran = built.Run(Array.Empty<string>(), TimeSpan.FromMinutes(2));
            Assert.False(ran.TimedOut, "The host did not finish in time.\n" + ran.Output);
            Assert.Equal(Expected, TestEnvironment.NormalizeNewlines(ran.StandardOutput));
            Assert.True(ran.ExitCode == 0, $"Exit code {ran.ExitCode}.\nStandard error:\n{ran.StandardError}");
        }

        ProcessResult failed = built.Run(new[] { "fail" }, TimeSpan.FromMinutes(2));
        Assert.False(failed.TimedOut, "The host did not finish in time.\n" + failed.Output);
        Assert.Equal("host: starts a thread for CS2X_Main\nlibrary: started\n", TestEnvironment.NormalizeNewlines(failed.StandardOutput));
        Assert.Contains("the host asked for 5", failed.StandardError);
        Assert.Equal(1, failed.ExitCode);
    }

    [Theory]
    [InlineData("library", "dynamic")]
    [InlineData("library", "static")]
    [InlineData("library-source", "dynamic")]
    public void The_command_line_builds_a_library_of_a_Micro_program_without_an_option(string type, string kind)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "MicroLibrary-command-" + type + "-" + kind);
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        bool source = type == "library-source";
        if (!source) Assert.SkipWhen(CToolchainLocator.Find("clang") == null, "C compiler 'clang' was not found on this machine.");
        var arguments = new List<string> { LibraryDirectory, "-o", directory, "--output-type", type, "--output-library", kind };
        if (!source) arguments.AddRange(new[] { "--compiler", "clang" });
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.True(written.ExitCode == 0, written.Output + written.Error);
        Assert.True(File.Exists(Path.Combine(directory, Called + ".c")));
        Assert.True(File.Exists(Path.Combine(directory, source ? "" : "clang", CEmitter.LibraryHeaderName)), "No header for the host.");
        if (source) Assert.DoesNotContain("cs2x: built ", written.Output);
        else Assert.Contains("cs2x: built ", written.Output);

        // What a program of this runtime never takes, it does not take as a library either.
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(LibraryDirectory, "-o", directory + "-boehm", "--output-type", "library-source", "--gc", "boehm");
        Assert.NotEqual(0, refused.ExitCode);
        Assert.Contains("Micro runtime", refused.Output + refused.Error);
    }
}

using System.Text;
using CS2X.Core;
using CS2X.Core.Platforms;
using CS2X.Core.Targets;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// A C program built as a library that the program of a host embeds ("cs2x --output-type
/// library"; AGENTS.md, "Libraries"; DOCS.md, "A library of the C target").
///
/// The libraries of these tests are Tests/Libraries/Embedded and Tests/Libraries/Called, and
/// the hosts are programs in C (Tests/Libraries/Hosts) that a test compiles with the compiler
/// that built the library:
///
///   host_main     runs the program on its first thread; the program ends itself, after native
///                 code of the library has called the exported methods from inside Main
///   host_thread   runs the program on a thread of its own and ends it with CS2X_Shutdown from
///                 its first thread, while the program works or before it has started
///   host_run      runs any program on a thread of its own, so that programs of the other tests
///                 print as libraries what they print as executables
///   host_callers  calls the exported methods of Called from threads of its own while the
///                 program runs: several at once, short ones, with and without cs2x_thread_detach
///
/// Each is built as a dynamic and as a static library, with every C compiler of the machine and
/// the collector of the test run (CS2X_TEST_GC, CS2X_TEST_GC_STRESS).
/// </summary>
public sealed class LibraryTests
{
    private const string Embedded = "Libraries/Embedded";
    private const string Called = "Libraries/Called";

    private static readonly string[] LibraryFunctions = { "CS2X_Main", "CS2X_Shutdown", "cs2x_thread_detach" };

    private static readonly string[] EmbeddedExports =
    {
        "CS2X_Main", "CS2X_Shutdown", "cs2x_thread_detach",
        "embedded_add", "embedded_calls", "embedded_half", "embedded_next", "embedded_note", "embedded_scale"
    };

    private static string HostSource(string host) => Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Libraries", "Hosts", host + ".c");

    private static string VariantOf(LibraryKind kind) => "library-" + kind.ToString().ToLowerInvariant();

    private static CCompileResult Transpile(
        string program, LibraryKind kind, COutputMode mode = COutputMode.SingleFile, string? variant = null, Action<CEmitterOptions>? configure = null, ThreadSetup? threads = null)
    {
        CCompileResult compiled = TestEnvironment.Transpile(program, mode, TestEnvironment.RequiredOptions(program), variant ?? VariantOf(kind), threads: threads, configure: options =>
        {
            options.Library = kind;
            configure?.Invoke(options);
        });
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        return compiled;
    }

    internal static CToolchain Compiler(string compiler)
    {
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");
        return toolchain!;
    }

    internal static CBuildResult Build(CCompileResult compiled, CToolchain toolchain, CBuildOptions? options = null)
    {
        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain, options);
        Assert.True(built.Success, $"Building the library with {toolchain.Name} failed:\n{built.Log}");
        Assert.True(built.IsLibrary);
        Assert.True(File.Exists(built.ExecutablePath), "No library at " + built.ExecutablePath);
        Assert.True(built.LibraryHeader != null && File.Exists(built.LibraryHeader), "No header next to the library.");
        Assert.Equal(Path.GetDirectoryName(built.ExecutablePath), Path.GetDirectoryName(built.LibraryHeader));
        return built;
    }

    /// <summary>
    /// Compiles a host with the compiler of the library, as the documentation tells a user to
    /// (DOCS.md, "A library of the C target"): the header by its directory, a dynamic library
    /// by its import library on Windows and by its name and a run path elsewhere, a static
    /// library by its file with what cs2x says a host links behind it.
    /// </summary>
    internal static string BuildHost(string host, CEmitResult emit, CBuildResult library, CToolchain toolchain)
    {
        string directory = Path.GetDirectoryName(library.ExecutablePath)!;
        string executable = Path.Combine(directory, host + (OperatingSystem.IsWindows() ? ".exe" : ""));
        var platform = (NativePlatform)emit.PlatformSettings.Platform;
        bool windows = platform.OperatingSystem == OperatingSystemFamily.Windows;
        bool dynamic = emit.Library == LibraryKind.Dynamic;
        var arguments = new List<string>();
        if (toolchain.Kind == CCompilerKind.Msvc)
        {
            arguments.AddRange(new[] { "/nologo", "/W3", "/WX", HostSource(host), "/I" + directory, library.ImportLibrary ?? library.ExecutablePath!, "/Fe" + executable, "/Fo" + directory + Path.DirectorySeparatorChar });
        }
        else
        {
            arguments.AddRange(CBuilder.SystemOptions(toolchain, platform));
            arguments.AddRange(new[] { "-Wall", "-Werror", "-O1", HostSource(host), "-I", directory });
            if (windows)
            {
                arguments.Add(library.ImportLibrary ?? library.ExecutablePath!);
            }
            else if (dynamic)
            {
                arguments.AddRange(new[] { "-L", directory, "-l" + emit.ProgramName, "-Wl,-rpath," + directory });
            }
            else
            {
                arguments.Add(library.ExecutablePath!);
                arguments.AddRange(library.HostLinks);
            }
            // The hosts start a thread of their own.
            if (platform.OperatingSystem == OperatingSystemFamily.Linux) arguments.Add("-pthread");
            arguments.Add("-o");
            arguments.Add(executable);
        }

        ProcessResult compiled = toolchain.Run(arguments, directory, TimeSpan.FromMinutes(5));
        Assert.True(compiled.Success && File.Exists(executable), $"Compiling the host '{host}' with {toolchain.Name} failed:\n{compiled.Output}");
        return executable;
    }

    private static string Expected(string program, string name)
    {
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(TestEnvironment.ProgramDirectory(program), name)));
    }

    internal static void RunAndCompare(string host, string expected, int exitCode, params string[] arguments)
    {
        ProcessResult run = ProcessRunner.Run(host, arguments, timeout: TimeSpan.FromMinutes(2));
        Assert.False(run.TimedOut, "The host did not finish in time.\n" + run.Output);
        Assert.Equal(expected, TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.True(run.ExitCode == exitCode, $"Exit code {run.ExitCode}, expected {exitCode}.\nStandard error:\n{run.StandardError}");
    }

    // ---- A host and its library -------------------------------------------------------------------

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

    [Theory]
    [MemberData(nameof(Libraries))]
    public void A_host_runs_the_program_of_a_library_and_ends_it(string compiler, LibraryKind kind, bool multiFile)
    {
        CToolchain toolchain = Compiler(compiler);
        CCompileResult compiled = Transpile(Embedded, kind, multiFile ? COutputMode.MultipleFiles : COutputMode.SingleFile);
        CBuildResult library = Build(compiled, toolchain);

        // The file a host links has the name of the program, whatever compiler built it, in a directory of that compiler.
        var platform = (NativePlatform)compiled.Emit!.PlatformSettings.Platform;
        Assert.Equal(CBuilder.LibraryFileName("Embedded", kind, platform), Path.GetFileName(library.ExecutablePath));
        Assert.Equal(toolchain.Name, Path.GetFileName(Path.GetDirectoryName(library.ExecutablePath)));
        bool windows = platform.OperatingSystem == OperatingSystemFamily.Windows;
        Assert.Equal(windows && kind == LibraryKind.Dynamic, library.ImportLibrary != null);
        if (library.ImportLibrary != null) Assert.True(File.Exists(library.ImportLibrary), "No import library at " + library.ImportLibrary);
        if (kind == LibraryKind.Dynamic) Assert.Empty(library.HostLinks);

        // On its first thread: the program ends itself, after code inside it has called the exported methods.
        string onFirstThread = BuildHost("host_main", compiled.Emit, library, toolchain);
        RunAndCompare(onFirstThread, Expected(Embedded, "expected.main.txt"), 0);

        // On a thread of its own: ended by CS2X_Shutdown from the first thread, while it works and before it has started.
        string onItsOwnThread = BuildHost("host_thread", compiled.Emit, library, toolchain);
        RunAndCompare(onItsOwnThread, Expected(Embedded, "expected.thread.txt"), 0);
        RunAndCompare(onItsOwnThread, Expected(Embedded, "expected.early.txt"), 0, "early");
    }

    [Theory]
    [InlineData("clang")]
    [GccData]
    [InlineData("msvc")]
    public void A_dynamic_library_shows_its_host_the_names_of_the_header_and_the_exported_methods_and_no_other(string compiler)
    {
        CToolchain toolchain = Compiler(compiler);
        CCompileResult compiled = Transpile(Embedded, LibraryKind.Dynamic);
        CBuildResult library = Build(compiled, toolchain);
        Assert.Equal(EmbeddedExports, compiled.Emit!.ExportedNames.Concat(LibraryFunctions).OrderBy(name => name, StringComparer.Ordinal));

        IReadOnlyList<string>? names = VisibleNames(library.ExecutablePath!, out string why);
        Assert.SkipWhen(names == null, why);
        Assert.Equal(EmbeddedExports, names!.OrderBy(name => name, StringComparer.Ordinal));

        // A function that C of the project writes with the macros of the header is one more name, and the only one.
        CCompileResult called = Transpile(Called, LibraryKind.Dynamic);
        CBuildResult calledLibrary = Build(called, toolchain);
        Assert.Equal(
            called.Emit!.ExportedNames.Concat(LibraryFunctions).Append("called_running").OrderBy(name => name, StringComparer.Ordinal),
            VisibleNames(calledLibrary.ExecutablePath!, out _)!.OrderBy(name => name, StringComparer.Ordinal));
    }

    [Theory]
    [InlineData("clang")]
    [GccData]
    public void A_library_compiles_as_strict_C89(string compiler)
    {
        // The same generated C as every build, compiled the way a legacy platform will compile it.
        CToolchain toolchain = Compiler(compiler);
        CCompileResult compiled = Transpile(Embedded, LibraryKind.Static, variant: "library-static-c89");
        CBuildResult library = Build(compiled, toolchain, new CBuildOptions { Standard = CStandard.C89 });
        string host = BuildHost("host_main", compiled.Emit!, library, toolchain);
        RunAndCompare(host, Expected(Embedded, "expected.main.txt"), 0);
    }

    // ---- Calls from the threads of a host ---------------------------------------------------------

    public static IEnumerable<TheoryDataRow<string, LibraryKind>> Kinds()
    {
        foreach (string compiler in new[] { "clang", "gcc", "msvc" })
        {
            foreach (LibraryKind kind in new[] { LibraryKind.Dynamic, LibraryKind.Static })
            {
                var row = new TheoryDataRow<string, LibraryKind>(compiler, kind);
                if (compiler == "gcc" && !TestEnvironment.GccInThisRun) row.Skip = GccDataAttribute.OnlyOnLinux;
                yield return row;
            }
        }
    }

    /// <summary>
    /// The host calls from four threads at once, from twenty short ones and from its first
    /// thread, while a thread of the program makes garbage: every call returns what the host
    /// computes itself, every thread finds its own [ThreadStatic] fields and the objects it kept
    /// in them, and the program counts every call. A program with threads of the system does not
    /// run the same way twice, so it runs several times.
    /// </summary>
    [Theory]
    [MemberData(nameof(Kinds))]
    public void A_host_calls_exported_methods_from_its_threads_while_the_program_runs(string compiler, LibraryKind kind)
    {
        CToolchain toolchain = Compiler(compiler);
        CCompileResult compiled = Transpile(Called, kind);
        Assert.Contains(CEmitter.HostThreadsDefine, compiled.Emit!.Defines);
        Assert.Equal(CThreadModel.Native, compiled.Emit.ThreadModel);
        CBuildResult library = Build(compiled, toolchain);
        string host = BuildHost("host_callers", compiled.Emit, library, toolchain);
        for (int run = 0; run < ThreadSetup.Native.Runs; run++) RunAndCompare(host, Expected(Called, "expected.txt"), 0);
    }

    /// <summary>
    /// An exception that nothing in an exported method catches does not reach the host: it is
    /// an exception nothing caught, which ends the program, as in .NET.
    /// </summary>
    [Theory]
    [MemberData(nameof(Kinds))]
    public void An_exception_that_leaves_an_exported_method_ends_the_program(string compiler, LibraryKind kind)
    {
        CToolchain toolchain = Compiler(compiler);
        CCompileResult compiled = Transpile(Called, kind);
        CBuildResult library = Build(compiled, toolchain);
        string host = BuildHost("host_callers", compiled.Emit!, library, toolchain);
        ProcessResult run = ProcessRunner.Run(host, new[] { "fail" }, timeout: TimeSpan.FromMinutes(2));
        Assert.False(run.TimedOut, "The host did not finish in time.\n" + run.Output);
        Assert.Equal("host: starts a thread for CS2X_Main\nlibrary: started\n", TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.Contains("InvalidOperationException", run.StandardError);
        Assert.Contains("the host asked for 5", run.StandardError);
        Assert.Equal(1, run.ExitCode);
    }

    // ---- Programs of the other tests, as libraries ------------------------------------------------

    public static IEnumerable<TheoryDataRow<string, string, LibraryKind>> Programs()
    {
        // Programs that lean on what a host thread changes: the collector and where it reads the stack, exceptions, and threads of the program's own.
        (string Program, LibraryKind Kind)[] programs =
        {
            ("Apps/HelloWorld", LibraryKind.Static),
            ("Apps/GarbageCollection", LibraryKind.Dynamic),
            ("Apps/GarbageCollection", LibraryKind.Static),
            ("Apps/Exceptions", LibraryKind.Dynamic),
            ("Apps/Unwinding", LibraryKind.Static),
            ("Apps/Dictionaries", LibraryKind.Dynamic),
            ("Threads/ThreadBasics", LibraryKind.Dynamic),
            ("Threads/ThreadGarbage", LibraryKind.Dynamic),
            ("Threads/ThreadGarbage", LibraryKind.Static),
            ("Threads/ThreadLocks", LibraryKind.Static),
            ("Threads/ThreadEvents", LibraryKind.Dynamic)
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
        CToolchain toolchain = Compiler(compiler);
        CCompileResult compiled = Transpile(program, kind);
        CBuildResult library = Build(compiled, toolchain);
        string host = BuildHost("host_run", compiled.Emit!, library, toolchain);

        string expected = program.StartsWith("Threads/", StringComparison.Ordinal)
            ? TestEnvironment.ThreadFile(program, "expected", "txt", ThreadSetup.Native)!
            : TestEnvironment.ExpectedOutput(program, TestEnvironment.RequiredOptions(program));
        int exitCode = program.StartsWith("Threads/", StringComparison.Ordinal)
            ? (TestEnvironment.ThreadFile(program, "exitcode", "txt", ThreadSetup.Native) is string code ? int.Parse(code.Trim()) : 0)
            : TestEnvironment.ExpectedExitCode(program);
        RunAndCompare(host, expected, exitCode);
    }

    // ---- What is written --------------------------------------------------------------------------

    [Fact]
    public void A_library_has_CS2X_Main_in_place_of_main_and_an_executable_has_nothing_of_a_library()
    {
        CCompileResult library = Transpile(Embedded, LibraryKind.Dynamic);
        string source = TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(library.Emit!.SourceFiles, file => Path.GetFileName(file) == "Embedded.c")));
        Assert.Contains("\nCS2X_LIBRARY_EXPORT int CS2X_LIBRARY_CALL CS2X_Main(int argc, char** argv)\n{", source);
        Assert.Contains("\nCS2X_LIBRARY_EXPORT void CS2X_LIBRARY_CALL CS2X_Shutdown(void)\n{\n    cs2x_shutdown_flag = 1;\n}", source);
        Assert.Contains("\nCS2X_LIBRARY_EXPORT void CS2X_LIBRARY_CALL cs2x_thread_detach(void)\n{", source);
        Assert.DoesNotContain("int main(", source);

        // An exported method is a function of the name the attribute gives it, which calls the method. Where the threads
        // are real ones any thread of the host calls it: the thread enters the program, and the method is called through a pointer.
        Assert.Contains(
            "\nstatic cs2x_int32 (* volatile cs2x_exported_0)(cs2x_int32, cs2x_int32) = Exported_Add;\n\n" +
            "CS2X_LIBRARY_EXPORT cs2x_int32 CS2X_LIBRARY_CALL embedded_add(cs2x_int32 left, cs2x_int32 right)\n{\n" +
            "    cs2x_host_call call;\n    cs2x_int32 result;\n    cs2x_host_enter(&call);\n    result = cs2x_exported_0(left, right);\n    cs2x_host_leave(&call);\n    return result;\n}", source);
        Assert.Contains(
            "\nCS2X_LIBRARY_EXPORT void CS2X_LIBRARY_CALL embedded_note(cs2x_int32 value)\n{\n" +
            "    cs2x_host_call call;\n    cs2x_host_enter(&call);\n    cs2x_exported_3(value);\n    cs2x_host_leave(&call);\n}", source);
        Assert.Contains("\nCS2X_LIBRARY_EXPORT void CS2X_LIBRARY_CALL cs2x_thread_detach(void)\n{\n    cs2x_host_detach();\n}", source);
        Assert.Contains(CEmitter.HostThreadsDefine, library.Emit.Defines);
        Assert.Equal(CThreadModel.Native, library.Emit.ThreadModel);
        Assert.Contains("\nCS2X_LIBRARY_EXPORT Point CS2X_LIBRARY_CALL embedded_scale(Point point, cs2x_int64 by)\n{", source);
        Assert.Contains("\nCS2X_LIBRARY_EXPORT Mode CS2X_LIBRARY_CALL embedded_next(Mode mode)\n{", source);
        Assert.Contains("cs2x_double value, cs2x_single more, cs2x_int16 less, cs2x_char letter, cs2x_bool yes)", source);

        // The kind of a library is one macro of the build, and nothing of the generated C.
        Assert.Contains("CS2X_LIBRARY", library.Emit.Defines);
        Assert.Contains("CS2X_LIBRARY_DYNAMIC", library.Emit.Defines);
        Assert.Equal(LibraryKind.Dynamic, library.Emit.Library);
        Assert.Equal("cs2x_library.h", Path.GetFileName(library.Emit.LibraryHeader));
        Assert.True(File.Exists(library.Emit.LibraryHeader));
        CCompileResult asStatic = Transpile(Embedded, LibraryKind.Static);
        Assert.Contains("CS2X_LIBRARY", asStatic.Emit!.Defines);
        Assert.DoesNotContain("CS2X_LIBRARY_DYNAMIC", asStatic.Emit.Defines);
        string staticSource = TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(asStatic.Emit.SourceFiles, file => Path.GetFileName(file) == "Embedded.c")));
        const string kindMacro = "#ifndef CS2X_LIBRARY_DYNAMIC\n#define CS2X_LIBRARY_DYNAMIC 1\n#endif\n";
        Assert.Contains(kindMacro, source);
        Assert.Equal(WithoutFirstComment(source).Replace(kindMacro, ""), WithoutFirstComment(staticSource));

        // An executable: main, no function of a library, no header of one, and no method that is only exported.
        CCompileResult executable = TestEnvironment.Transpile("Apps/HelloWorld", COutputMode.SingleFile, BuildOptions.Default);
        Assert.True(executable.Success, string.Join("\n", executable.Diagnostics));
        string program = File.ReadAllText(Assert.Single(executable.Emit!.SourceFiles, file => Path.GetFileName(file) == "HelloWorld.c"));
        Assert.Contains("int main(int argc, char** argv)", program);
        Assert.DoesNotContain("CS2X_Main(", program);
        Assert.DoesNotContain("CS2X_LIBRARY_EXPORT", program);
        Assert.DoesNotContain("#define CS2X_LIBRARY", program);
        Assert.DoesNotContain("cs2x_library_returns();", program);
        Assert.Null(executable.Emit.Library);
        Assert.Null(executable.Emit.LibraryHeader);
        Assert.Empty(executable.Emit.ExportedNames);
        Assert.DoesNotContain("CS2X_LIBRARY", executable.Emit.Defines);
    }

    private static string WithoutFirstComment(string source) => source.Substring(source.IndexOf("*/", StringComparison.Ordinal));

    /// <summary>
    /// A library is built for the threads of its host only where it has an exported method and
    /// its threads are real ones. Without an exported method nothing calls it from outside but
    /// CS2X_Main, and it is the program it is as an executable; with emulated threads the host
    /// calls on the thread that runs CS2X_Main, and an exported method is a plain call.
    /// </summary>
    [Fact]
    public void Only_a_library_with_exported_methods_and_real_threads_is_built_for_the_threads_of_its_host()
    {
        // No exported method: a program without threads stays one.
        CCompileResult plain = Transpile("Apps/HelloWorld", LibraryKind.Static);
        Assert.Equal(CThreadModel.None, plain.Emit!.ThreadModel);
        Assert.DoesNotContain(CEmitter.HostThreadsDefine, plain.Emit.Defines);
        string source = TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(plain.Emit.SourceFiles, file => Path.GetFileName(file) == "HelloWorld.c")));
        Assert.Contains("\nCS2X_LIBRARY_EXPORT void CS2X_LIBRARY_CALL cs2x_thread_detach(void)\n{\n}", source);
        Assert.DoesNotContain("cs2x_host_", source);

        // A program that starts threads and exports nothing has its threads, and none of the host's.
        CCompileResult threaded = Transpile("Threads/ThreadBasics", LibraryKind.Static);
        Assert.Equal(CThreadModel.Native, threaded.Emit!.ThreadModel);
        Assert.DoesNotContain(CEmitter.HostThreadsDefine, threaded.Emit.Defines);
        Assert.DoesNotContain("cs2x_host_", File.ReadAllText(Assert.Single(threaded.Emit.SourceFiles, file => Path.GetFileName(file) == "ThreadBasics.c")));

        // Emulated threads (where a platform takes the option; the test is skipped where none does).
        CCompileResult emulated = Transpile(Called, LibraryKind.Static, threads: ThreadSetup.Nested);
        Assert.Equal(CThreadModel.Nested, emulated.Emit!.ThreadModel);
        Assert.DoesNotContain(CEmitter.HostThreadsDefine, emulated.Emit.Defines);
        source = TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(emulated.Emit.SourceFiles, file => Path.GetFileName(file) == "Called.c")));
        Assert.Contains("\nCS2X_LIBRARY_EXPORT cs2x_int32 CS2X_LIBRARY_CALL called_work(cs2x_int32 seed, cs2x_int32 length)\n{\n    return Called_Work(seed, length);\n}", source);
        Assert.Contains("\nCS2X_LIBRARY_EXPORT void CS2X_LIBRARY_CALL cs2x_thread_detach(void)\n{\n}", source);
        Assert.DoesNotContain("cs2x_host_", source);
    }

    [Fact]
    public void The_header_declares_the_three_functions_and_nothing_else()
    {
        string header = File.ReadAllText(Path.Combine(TestEnvironment.RepositoryRoot, "CS2X.CoreLib.C", "Native", "cs2x_library.h"));
        string[] declared = header.Split('\n').Select(line => line.Trim()).Where(line => line.StartsWith("CS2X_LIBRARY_EXPORT ", StringComparison.Ordinal)).ToArray();
        Assert.Equal(new[]
        {
            "CS2X_LIBRARY_EXPORT int CS2X_LIBRARY_CALL CS2X_Main(int argc, char** argv);",
            "CS2X_LIBRARY_EXPORT void CS2X_LIBRARY_CALL CS2X_Shutdown(void);",
            "CS2X_LIBRARY_EXPORT void CS2X_LIBRARY_CALL cs2x_thread_detach(void);"
        }, declared);
        Assert.DoesNotContain("#include", header);
    }

    [Theory]
    [InlineData("int")]
    [InlineData("class")]
    [InlineData("stdout")]
    [InlineData("self")]
    public void A_name_of_C_is_refused_as_the_name_of_an_exported_method_where_the_library_is_written(string name)
    {
        const string reason = "it is a word of C or C++, a name of the C library or of a header of a system, or a name the generated C uses itself";
        // The loader and the shared analyzer know no target (CS2X1067 is for what no target takes): C refuses its own words.
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "library-names", name);
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        Directory.CreateDirectory(directory);
        File.WriteAllText(Path.Combine(directory, "Named.csproj"), "<Project Sdk=\"Microsoft.NET.Sdk\">\n  <Import Project=\"" + Path.Combine(TestEnvironment.AppsDirectory, "Directory.Build.props") + "\" />\n</Project>\n");
        File.WriteAllText(Path.Combine(directory, "Program.cs"),
            "using System.Runtime.InteropServices;\n" +
            "public static class Program\n{\n" +
            "    [UnmanagedCallersOnly(EntryPoint = \"" + name + "\")]\n    public static int Exported(int value) { return value; }\n\n" +
            "    public static void Main() { }\n}\n");

        CCompileResult asLibrary = CCompiler.Compile(directory, Path.Combine(directory, "out-library"), new CEmitterOptions { Library = LibraryKind.Dynamic });
        Assert.False(asLibrary.Success);
        CompilerDiagnostic error = Assert.Single(asLibrary.Diagnostics, diagnostic => diagnostic.IsError);
        Assert.Contains("'" + name + "'", error.Message);
        Assert.Contains(reason, error.Message);

        // An executable exports nothing, so the name is nothing to it.
        CCompileResult asExecutable = CCompiler.Compile(directory, Path.Combine(directory, "out-executable"), new CEmitterOptions());
        Assert.True(asExecutable.Success, string.Join("\n", asExecutable.Diagnostics));
    }

    [Fact]
    public void The_file_of_a_library_is_named_for_its_system_and_its_kind()
    {
        Platform Of(string profile) => TestEnvironment.FindPlatform(profile)!;
        Assert.Equal("App.dll", CBuilder.LibraryFileName("App", LibraryKind.Dynamic, Of("win-11 x64")));
        Assert.Equal("App.lib", CBuilder.LibraryFileName("App", LibraryKind.Static, Of("win-xp x86")));
        Assert.Equal("libApp.so", CBuilder.LibraryFileName("App", LibraryKind.Dynamic, Of("linux-standard-6 arm64")));
        Assert.Equal("libApp.a", CBuilder.LibraryFileName("App", LibraryKind.Static, Of("linux-embedded-7 riscv64")));
        Assert.Equal("libApp.dylib", CBuilder.LibraryFileName("App", LibraryKind.Dynamic, Of("macos-15 arm64")));
        Assert.Equal("libApp.a", CBuilder.LibraryFileName("App", LibraryKind.Static, Of("macos-11 x64")));
    }

    // ---- The command line -------------------------------------------------------------------------

    private static string Fresh(string folder)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "library-cli", folder);
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        return directory;
    }

    [Fact]
    public void The_source_of_a_library_is_written_without_a_compiler()
    {
        string directory = Fresh("source");
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory(Embedded), "-o", directory, "--output-type", "library-source");
        Assert.True(written.ExitCode == 0, written.Output + written.Error);
        Assert.True(File.Exists(Path.Combine(directory, "Embedded.c")));
        Assert.True(File.Exists(Path.Combine(directory, "cs2x_library.h")), "The header of the library is written beside its C.");
        Assert.Contains("CS2X_Main(int argc, char** argv)", File.ReadAllText(Path.Combine(directory, "Embedded.c")));
        Assert.DoesNotContain("cs2x: built ", written.Output);
        Assert.Empty(Directory.GetFiles(directory, "*.dll").Concat(Directory.GetFiles(directory, "*.so")).Concat(Directory.GetFiles(directory, "*.dylib")));
    }

    [Theory]
    [InlineData("dynamic")]
    [InlineData("static")]
    public void The_command_line_builds_a_library_and_says_what_a_host_needs(string kind)
    {
        Assert.SkipWhen(new[] { "clang", "gcc", "msvc" }.All(compiler => CToolchainLocator.Find(compiler) == null), "No C compiler was found on this machine.");
        string directory = Fresh("built-" + kind);
        TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory(Embedded), "-o", directory, "--output-type", "library", "--output-library", kind);
        Assert.True(built.ExitCode == 0, built.Output + built.Error);
        string[] lines = TestEnvironment.NormalizeNewlines(built.Output).Split('\n');
        string builtLine = Assert.Single(lines, line => line.StartsWith("cs2x: built ", StringComparison.Ordinal));
        string library = builtLine.Substring("cs2x: built ".Length, builtLine.LastIndexOf(" with ", StringComparison.Ordinal) - "cs2x: built ".Length);
        Assert.True(File.Exists(library), "No library at " + library);
        string header = Assert.Single(lines, line => line.StartsWith("cs2x: its header: ", StringComparison.Ordinal)).Substring("cs2x: its header: ".Length);
        Assert.True(File.Exists(header));
        Assert.Equal(Path.GetDirectoryName(library), Path.GetDirectoryName(header));
        Assert.Single(lines, line => line.StartsWith("cs2x: the program of a host links ", StringComparison.Ordinal));
        // The library has exported methods, so it is a program with threads: the thread library comes first.
        if (kind == "static" && OperatingSystem.IsLinux()) Assert.Contains("cs2x: the program of a host links the library and, behind it: -pthread -lm", built.Output);
        if (kind == "dynamic" && OperatingSystem.IsWindows()) Assert.Contains("cs2x: its import library: ", built.Output);
    }

    /// <summary>
    /// A hosted platform has the C of a library and no library: it is compiled and linked with
    /// the program of the host (HostedLibraryTests builds and runs that). The threads of the
    /// host call where the platform has threads, which stop for a collection when they are
    /// asked; asm.js has one thread, and a library for it is the program it is as an executable.
    /// </summary>
    [Theory]
    [InlineData("wasm-2.0", true, true)]
    [InlineData("asmjs", false, true)]
    [InlineData("nacl-37 x64", true, false)]
    [InlineData("nacl-37 x86", true, false)]
    [InlineData("pnacl-37", true, false)]
    public void The_command_line_writes_the_source_of_a_library_for_a_hosted_platform(string platform, bool threads, bool shadowStack)
    {
        string directory = Fresh("hosted-" + TestEnvironment.PathName(platform));
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(
            new[] { TestEnvironment.ProgramDirectory(Called), "-o", directory, "--output-type", "library-source" }.Concat(TestEnvironment.PlatformArguments(platform)).ToArray());
        Assert.True(written.ExitCode == 0, written.Output + written.Error);
        Assert.True(File.Exists(Path.Combine(directory, "cs2x_library.h")), "No header next to the C of the library.");
        string source = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "Called.c")));
        Assert.Contains("\nCS2X_LIBRARY_EXPORT int CS2X_LIBRARY_CALL CS2X_Main(int argc, char** argv)\n{", source);
        Assert.DoesNotContain("int main(", source);
        Assert.DoesNotContain("#define CS2X_LIBRARY_DYNAMIC", source);
        Assert.Equal(shadowStack, source.Contains("\n#define CS2X_SHADOW_STACK 1\n", StringComparison.Ordinal));
        Assert.Equal(threads, source.Contains("\n#define " + CEmitter.HostThreadsDefine + " 1\n", StringComparison.Ordinal));
        Assert.Equal(threads, source.Contains("\n#define " + CEmitter.CooperativeThreadsDefine + " 1\n", StringComparison.Ordinal));
        if (threads)
        {
            Assert.Contains("    cs2x_host_enter(&call);\n    result = cs2x_exported_0(seed, length);\n    cs2x_host_leave(&call);\n", source);
            Assert.Contains("\nCS2X_LIBRARY_EXPORT void CS2X_LIBRARY_CALL cs2x_thread_detach(void)\n{\n    cs2x_host_detach();\n}", source);
        }
        else
        {
            Assert.Contains("\nCS2X_LIBRARY_EXPORT cs2x_int32 CS2X_LIBRARY_CALL called_work(cs2x_int32 seed, cs2x_int32 length)\n{\n    return Called_Work(seed, length);\n}", source);
            Assert.Contains("\nCS2X_LIBRARY_EXPORT void CS2X_LIBRARY_CALL cs2x_thread_detach(void)\n{\n}", source);
            Assert.DoesNotContain("cs2x_host_enter", source);
        }

        // A library that is built, and one a host loads when it runs, are not for a hosted platform.
        string[] platformArguments = TestEnvironment.PlatformArguments(platform);
        TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(
            new[] { TestEnvironment.ProgramDirectory(Called), "-o", directory + "-built", "--output-type", "library" }.Concat(platformArguments).ToArray());
        Assert.Equal(2, built.ExitCode);
        Assert.Contains("no library is built for a hosted platform. --output-type library-source writes the C of the library", built.Error);
        TestEnvironment.CommandLineResult dynamic = TestEnvironment.CommandLine(
            new[] { TestEnvironment.ProgramDirectory(Called), "-o", directory + "-dynamic", "--output-type", "library-source", "--output-library", "dynamic" }.Concat(platformArguments).ToArray());
        Assert.Equal(2, dynamic.ExitCode);
        Assert.Contains("a library of the kind 'dynamic' (--output-library) is not for platform", dynamic.Error);
    }

    // ---- The names a dynamic library shows --------------------------------------------------------

    /// <summary>
    /// The names a dynamic library shows a program that loads it: the export table of a DLL,
    /// read here, and elsewhere what nm of the system lists as defined and external. Null with
    /// the reason where the machine has no nm.
    /// </summary>
    internal static IReadOnlyList<string>? VisibleNames(string library, out string why)
    {
        why = "";
        if (library.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)) return ExportsOfDll(File.ReadAllBytes(library));

        bool mac = OperatingSystem.IsMacOS();
        ProcessResult listed;
        try
        {
            listed = ProcessRunner.Run("nm", mac ? new[] { "-gU", library } : new[] { "-D", "--defined-only", library }, timeout: TimeSpan.FromMinutes(1));
        }
        catch (Exception missing)
        {
            why = "nm was not found on this machine: " + missing.Message;
            return null;
        }
        Assert.True(listed.Success, "nm failed:\n" + listed.Output);

        // What a linker defines in every library by itself.
        var ofTheLinker = new HashSet<string>(StringComparer.Ordinal) { "_init", "_fini", "__bss_start", "_edata", "_end", "__bss_start__", "__bss_end__", "_bss_end__", "__end__", "__data_start", "__global_pointer$", "__DATA_BEGIN__", "__SDATA_BEGIN__", "__BSS_END__" };
        var names = new List<string>();
        foreach (string line in TestEnvironment.NormalizeNewlines(listed.StandardOutput).Split('\n'))
        {
            string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 3) continue;
            string name = parts[2];
            if (ofTheLinker.Contains(name)) continue;
            // A name of C has an underscore in front of it on macOS.
            names.Add(mac && name.StartsWith('_') ? name.Substring(1) : name);
        }
        return names;
    }

    private static IReadOnlyList<string> ExportsOfDll(byte[] image)
    {
        int pe = BitConverter.ToInt32(image, 0x3C);
        int sectionCount = BitConverter.ToUInt16(image, pe + 6);
        int optionalSize = BitConverter.ToUInt16(image, pe + 20);
        int optional = pe + 24;
        bool is64 = BitConverter.ToUInt16(image, optional) == 0x20B;
        uint exports = BitConverter.ToUInt32(image, optional + (is64 ? 112 : 96));
        int sections = optional + optionalSize;

        int Offset(uint address)
        {
            for (int index = 0; index < sectionCount; index++)
            {
                int section = sections + index * 40;
                uint virtualSize = BitConverter.ToUInt32(image, section + 8);
                uint virtualAddress = BitConverter.ToUInt32(image, section + 12);
                uint rawSize = BitConverter.ToUInt32(image, section + 16);
                uint rawAddress = BitConverter.ToUInt32(image, section + 20);
                if (address >= virtualAddress && address < virtualAddress + Math.Max(virtualSize, rawSize)) return (int)(address - virtualAddress + rawAddress);
            }
            throw new InvalidDataException("An address of the image is in none of its sections.");
        }

        var names = new List<string>();
        if (exports == 0) return names;
        int table = Offset(exports);
        int count = BitConverter.ToInt32(image, table + 24);
        int nameTable = Offset(BitConverter.ToUInt32(image, table + 32));
        for (int index = 0; index < count; index++)
        {
            int start = Offset(BitConverter.ToUInt32(image, nameTable + index * 4));
            int end = Array.IndexOf(image, (byte)0, start);
            names.Add(Encoding.ASCII.GetString(image, start, end - start));
        }
        return names;
    }
}

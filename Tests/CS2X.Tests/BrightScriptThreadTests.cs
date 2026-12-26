using CS2X.Emitter.BrightScript;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Threads on the BrightScript target (AGENTS.md, "BrightScript target"; DOCS.md, "Threads
/// (BrightScript target)").
///
/// The code of a Roku channel runs on one thread, so the threads of a program are emulated on
/// it, in the kind the C target calls nested: a thread has no stack of its own and runs on top
/// of the stack of the thread that was running, to its end. A thread that has to wait gives
/// way to a thread that has not begun yet, and what cannot be run that way ends the program
/// with a report and exit code 70. The runtime is BrightScript's own
/// (CS2X.CoreLib.BrightScript/Native/cs2x_threads.brs), and only a program that names
/// something of it has it: a program that cannot start a thread is what it was.
///
/// These tests read the BrightScript of a small program (Tests/BrightScript/Threads) and run
/// it. BrightScriptThreadAppTests runs the thread applications of the C target.
/// </summary>
public sealed class BrightScriptThreadTests
{
    private const string Program = "BrightScript/Threads";
    private const string Newest = BrightScriptTestEnvironment.PlatformName;
    private const string WithoutTryCatch = BrightScriptTestEnvironment.WithoutTryCatch;

    private static string FreshDirectory(string name)
    {
        string directory = Path.Combine(BrightScriptTestEnvironment.ArtifactsDirectory, "cli", TestEnvironment.PathName(name));
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        return directory;
    }

    private static BrightScriptCompileResult Build(string platform = Newest, string threads = BrightScriptTestEnvironment.ByTheClock, BuildOptions? options = null)
    {
        BrightScriptCompileResult compiled = BrightScriptTestEnvironment.Transpile(Program, options ?? BuildOptions.Default, platform: platform, threads: threads);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        return compiled;
    }

    private static string[] Function(BrightScriptCompileResult compiled, string name) => BrightScriptTestEnvironment.Function(compiled, name);

    // ---- What a program that starts a thread is made of -----------------------------------------------

    [Fact]
    public void Thread_Start_and_Join_are_calls_of_the_thread_runtime()
    {
        BrightScriptCompileResult compiled = Build();

        // "new Thread(counter.Work)", Start and Join in Main: calls of the methods of Thread, as everywhere.
        Assert.Equal(
            new[]
            {
                "sub Program_Main()",
                "    counter_2 = Counter__ctor(Counter_new())",
                "    first = System_Threading_Thread__ctor__ThreadStart(System_Threading_Thread_new(), {f: Counter_Work, t: counter_2})",
                "    second = System_Threading_Thread__ctor__ThreadStart(System_Threading_Thread_new(), {f: Counter_Work, t: counter_2})",
                "    System_Threading_Thread_Start(first)",
                "    System_Threading_Thread_Start(second)",
                "    Counter_Work(counter_2)",
                "    System_Threading_Thread_Join(first)",
                "    System_Threading_Thread_Join(second)",
                "    cs2x_console_write_line((((cs2x_str(System_Int32_ToString(counter_2.Total)) + \" \") + cs2x_str(System_Int32_ToString(counter_2.Rounds))) + \" \") + cs2x_str(System_Int32_ToString(Counter_Depth(10))))",
                "end sub"
            },
            Function(compiled, "Program_Main"));

        // Thread is C# of the core library, and what it asks of the runtime are these calls.
        Assert.Equal(
            new[]
            {
                "sub System_Threading_Thread_Start(self)",
                "    native = cs2x_thread_create(self, self.ManagedThreadId, self.Name, self.IsBackground)",
                "    self.native = native",
                "    cs2x_thread_start(native)",
                "end sub"
            },
            Function(compiled, "System_Threading_Thread_Start"));
        Assert.Equal(
            new[]
            {
                "sub System_Threading_Thread_Join(self)",
                "    cs2x_thread_join(self.native)",
                "end sub"
            },
            Function(compiled, "System_Threading_Thread_Join"));

        // Where the runtime begins a thread, and what it does with an exception nothing in the thread catches.
        Assert.Equal(
            new[]
            {
                "sub cs2x_thread_main(thread as object)",
                "    try",
                "        System_Threading_Thread_Run(thread)",
                "    catch e",
                "        if e.ex = invalid then throw e",
                "        m_CS2X_RuntimeHooks_UnhandledException(e.ex)",
                "        cs2x_environment_exit(1)",
                "    end try",
                "end sub"
            },
            Function(compiled, "cs2x_thread_main"));

        // The main thread exists before anything of the program runs, and Main returns into the wait for the foreground threads.
        Assert.Equal(
            new[]
            {
                "sub Main(args as dynamic)",
                "    cs2x_begin(args, false)",
                "    code = 0",
                "    try",
                "        cs2x_tables()",
                "        cs2x_statics()",
                "        cs2x_threads_begin(1024, false, false)",
                "        Program_Main()",
                "        cs2x_threads_exit()",
                "    catch e",
                "        if e.ex = invalid then throw e",
                "        m_CS2X_RuntimeHooks_UnhandledException(e.ex)",
                "        code = 1",
                "    end try",
                "    cs2x_end(code)",
                "end sub"
            },
            Function(compiled, "Main"));
    }

    [Fact]
    public void A_lock_statement_enters_the_lock_and_leaves_it_on_every_way_out()
    {
        BrightScriptCompileResult compiled = Build();

        // lock (_gate) { Total += amount; }: the monitor of the object, left also when the body throws.
        Assert.Equal(
            new[]
            {
                "sub Counter_Add(self, amount as integer)",
                "    temp0 = self.gate",
                "    cs2x_monitor_enter(temp0)",
                "    f1 = 0",
                "    try",
                "        self.Total += amount",
                "    catch e2",
                "        f1 = 1",
                "    end try",
                "    cs2x_monitor_exit(temp0)",
                "    if f1 = 1 then",
                "        throw e2",
                "    end if",
                "end sub"
            },
            Function(compiled, "Counter_Add"));

        // lock (_lock) return ++Rounds;: a System.Threading.Lock is its own lock, and the return is carried out after the exit.
        Assert.Equal(
            new[]
            {
                "function Counter_Count(self) as integer",
                "    temp0 = self.lock",
                "    cs2x_lock_enter(temp0)",
                "    f1 = 0",
                "    try",
                "        written0 = self.Rounds + 1",
                "        self.Rounds = written0",
                "        t3 = written0",
                "        f1 = 2",
                "    catch e2",
                "        f1 = 1",
                "    end try",
                "    cs2x_lock_exit(temp0)",
                "    if f1 = 1 then",
                "        throw e2",
                "    else if f1 = 2 then",
                "        return t3",
                "    end if",
                "end function"
            },
            Function(compiled, "Counter_Count"));

        // Without try and catch nothing is thrown past the body, and no jump leaves it (IRWithoutCatch): enter, body, exit.
        BrightScriptCompileResult older = Build(WithoutTryCatch);
        Assert.Equal(
            new[]
            {
                "sub Counter_Add(self, amount as integer)",
                "    temp0 = self.gate",
                "    cs2x_monitor_enter(temp0)",
                "    self.Total += amount",
                "    cs2x_monitor_exit(temp0)",
                "end sub"
            },
            Function(older, "Counter_Add"));
        Assert.Equal(
            new[]
            {
                "function Counter_Count(self) as integer",
                "    temp0 = self.lock",
                "    cs2x_lock_enter(temp0)",
                "    written0 = self.Rounds + 1",
                "    self.Rounds = written0",
                "    result0 = written0",
                "    cs2x_lock_exit(temp0)",
                "    return result0",
                "end function"
            },
            Function(older, "Counter_Count"));
        Assert.Equal(new[] { "sub cs2x_thread_main(thread as object)", "    System_Threading_Thread_Run(thread)", "end sub" }, Function(older, "cs2x_thread_main"));

        // The whole file, thread runtime included, has nothing roku-7.1 lacks.
        Assert.Empty(BrightScriptTestEnvironment.StatementsWith(older, "try", "catch", "throw", "endtry", "continue"));
    }

    [Fact]
    public void A_loop_counts_its_rounds_and_a_function_that_calls_itself_asks_at_its_start()
    {
        BrightScriptCompileResult compiled = Build();

        // A loop gives way every 1,024 rounds, and the function says how many rounds it ran when it returns. The
        // [ThreadStatic] field is a key of the associative array of the running thread.
        Assert.Equal(
            new[]
            {
                "sub Counter_Work(self)",
                "    g = GetGlobalAA()",
                "    y1 = 1024",
                "    i = 0",
                "    while i < 3000",
                "        y1 = y1 - 1",
                "        if y1 <= 0 then y1 = cs2x_yield()",
                "        Counter_Add(self, 1)",
                "        g.cs2x_ts.Counter_t_mine = g.cs2x_ts.Counter_t_mine + 1",
                "        i++",
                "    end while",
                "    Counter_Count(self)",
                "    cs2x_console_write_line(\"worked \" + cs2x_str(System_Int32_ToString(g.cs2x_ts.Counter_t_mine)))",
                "    if y1 < 1024 then cs2x_yield_flush(y1)",
                "end sub"
            },
            Function(compiled, "Counter_Work"));

        // A function that can call itself has no loop to count in.
        Assert.Equal(
            new[]
            {
                "function Counter_Depth(n as integer) as integer",
                "    cs2x_yield_entry()",
                "    if n = 0 then",
                "        t1 = 0",
                "    else",
                "        t1 = 1 + Counter_Depth(n - 1)",
                "    end if",
                "    return t1",
                "end function"
            },
            Function(compiled, "Counter_Depth"));

        // Every thread has its own [ThreadStatic] fields: the runtime asks the program for them when a thread is made.
        Assert.Equal(
            new[]
            {
                "function cs2x_thread_statics(main as boolean) as object",
                "    s = {}",
                "    s.Counter_t_mine = 0",
                "    return s",
                "end function"
            },
            Function(compiled, "cs2x_thread_statics"));
        Assert.DoesNotContain("Counter_t_mine", string.Join("\n", Function(compiled, "cs2x_statics")));

        // A function without a loop that cannot call itself has no check.
        Assert.DoesNotContain("cs2x_yield", string.Join("\n", Function(compiled, "Program_Main")));
        Assert.DoesNotContain("cs2x_yield", string.Join("\n", Function(compiled, "Counter_Add")));
    }

    [Fact]
    public void The_thread_runtime_is_part_of_a_program_that_names_it_and_replaces_what_it_has_its_own_form_of()
    {
        // BrightScript refuses a file that declares a function twice.
        string runtime = BrightScriptTestEnvironment.Runtime(Build());
        foreach (string name in new[] { "cs2x_thread_sleep", "cs2x_thread_yield", "cs2x_threads_begin", "cs2x_run_on_top", "cs2x_wait", "cs2x_monitor_enter", "cs2x_lock_enter", "cs2x_event_wait" })
        {
            Assert.Single(System.Text.RegularExpressions.Regex.Matches(runtime, @"^(?:function|sub) " + name + @"\(", System.Text.RegularExpressions.RegexOptions.Multiline));
        }

        // A program that cannot start a thread and names nothing of the thread runtime is the program it was.
        BrightScriptCompileResult plain = BrightScriptTestEnvironment.Transpile("Apps/Arrays", BuildOptions.Default);
        string without = BrightScriptTestEnvironment.Runtime(plain);
        Assert.Single(System.Text.RegularExpressions.Regex.Matches(without, @"^(?:function|sub) cs2x_thread_sleep\(", System.Text.RegularExpressions.RegexOptions.Multiline));
        foreach (string name in new[] { "cs2x_threads_begin", "cs2x_run_on_top", "cs2x_wait", "cs2x_monitor_enter", "cs2x_lock_enter", "cs2x_event_wait", "cs2x_yield" })
        {
            Assert.DoesNotContain(name + "(", BrightScriptTestEnvironment.Source(plain));
        }

        // What stands before the first function the thread runtime replaces is the same in both (below the two lines that name the program).
        int first = without.IndexOf("\nsub cs2x_thread_sleep(", StringComparison.Ordinal);
        int body = System.Text.RegularExpressions.Regex.Match(without, @"^(?:function|sub) ", System.Text.RegularExpressions.RegexOptions.Multiline).Index;
        Assert.True(body > 0 && first > body);
        Assert.Contains(without.Substring(body, first - body), runtime);
    }

    [Fact]
    public void The_options_of_the_tests_and_the_argument_checks_reach_the_runtime_as_arguments()
    {
        static IEnumerable<string> Start(BrightScriptCompileResult compiled) => Function(compiled, "Main").Select(line => line.Trim());
        Assert.Contains("cs2x_threads_begin(1024, false, false)", Start(Build()));
        Assert.Contains("cs2x_threads_begin(1024, true, false)", Start(Build(threads: BrightScriptTestEnvironment.Deterministic)));
        Assert.Contains("cs2x_threads_begin(1, true, false)", Start(Build(threads: BrightScriptTestEnvironment.Interleaved)));
        Assert.Contains("cs2x_threads_begin(1024, false, true)", Start(Build(options: BuildOptions.Checks)));

        // With a yield interval of 1 a function has nothing to count: the count it starts with is the one it has.
        Assert.Contains("    y1 = 1", Function(Build(threads: BrightScriptTestEnvironment.Interleaved), "Counter_Work"));
        Assert.Equal(1024, BrightScriptEmitter.DefaultYieldInterval);
    }

    // ---- Running ----------------------------------------------------------------------------------------

    [Theory]
    [InlineData(Newest, BrightScriptTestEnvironment.ByTheClock, "default")]
    [InlineData(Newest, BrightScriptTestEnvironment.Deterministic, "default")]
    [InlineData(Newest, BrightScriptTestEnvironment.Interleaved, "default")]
    [InlineData(Newest, BrightScriptTestEnvironment.ByTheClock, "checks")]
    [InlineData(Newest, BrightScriptTestEnvironment.Interleaved, "checks")]
    [InlineData(BrightScriptTestEnvironment.WithoutContinue, BrightScriptTestEnvironment.ByTheClock, "default")]
    [InlineData(WithoutTryCatch, BrightScriptTestEnvironment.ByTheClock, "default")]
    [InlineData(WithoutTryCatch, BrightScriptTestEnvironment.Interleaved, "default")]
    public void The_program_prints_what_dotnet_prints_however_its_threads_take_turns(string platform, string threads, string optionsName)
    {
        BuildOptions options = BuildOptions.Parse(optionsName);
        BrightScriptCompileResult compiled = Build(platform, threads, options);
        BrightScriptTestEnvironment.AssertFiles(compiled.Emit!);

        BrightScriptTestEnvironment.SkipWithoutSimulator();
        ProcessResult run = BrightScriptTestEnvironment.Run(compiled);
        Assert.Equal(BrightScriptTestEnvironment.ExpectedOutput(Program, options), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.Equal("", run.StandardError);
        Assert.Equal(0, run.ExitCode);
    }

    // ---- The command line -------------------------------------------------------------------------------

    [Fact]
    public void The_target_emulates_threads_by_itself_and_the_option_that_asks_for_it_changes_nothing()
    {
        string project = TestEnvironment.ProgramDirectory(Program);
        string expected = BrightScriptTestEnvironment.Source(Build());

        foreach (string option in new[] { "", "--thread-emulation", "--thread-emulation=nested" })
        {
            string directory = FreshDirectory("threads" + option.TrimStart('-').Replace('=', '-'));
            var arguments = new List<string> { project, "--compiler", "brightscript", "-o", directory, "-q" };
            if (option.Length > 0) arguments.Add(option);
            TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(arguments.ToArray());
            Assert.True(written.ExitCode == 0, written.Error);
            Assert.Equal(expected, TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "source", "Threads.brs"))));
        }

        // Nor does it give a program that cannot start a thread anything of threads.
        string arrays = TestEnvironment.ProgramDirectory("Apps/Arrays");
        string plain = FreshDirectory("threads-none");
        Assert.Equal(0, TestEnvironment.CommandLine(arrays, "--compiler", "brightscript", "--thread-emulation", "-o", plain, "-q").ExitCode);
        Assert.Equal(
            BrightScriptTestEnvironment.Source(BrightScriptTestEnvironment.Transpile("Apps/Arrays", BuildOptions.Default)),
            TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(plain, "source", "Arrays.brs"))));

        // The kind with a stack per thread does not exist for BrightScript: BrightScriptTargetTests has the refusal.
        // --run gives what the program prints and its exit code.
        BrightScriptTestEnvironment.SkipWithoutSimulator();
        string run = FreshDirectory("threads-run");
        TestEnvironment.CommandLineResult ran = TestEnvironment.CommandLine(project, "--compiler", "brightscript", "-o", run, "--run", "--quiet");
        Assert.Equal(0, ran.ExitCode);
        Assert.Equal(BrightScriptTestEnvironment.ExpectedOutput(Program, BuildOptions.Default), ran.Output);
    }

    [Fact]
    public void A_program_the_nested_kind_cannot_run_is_built_and_ends_with_a_report_and_exit_code_70()
    {
        // Two threads that wait for each other's lock: the program is not refused at build, and says at run time what it cannot do.
        const string program = "ThreadReports/Deadlock";
        string directory = FreshDirectory("threads-report");
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory(program), "--compiler", "brightscript", "-o", directory, "-q");
        Assert.True(written.ExitCode == 0, written.Error);
        Assert.True(File.Exists(Path.Combine(directory, "source", "Deadlock.brs")));

        BrightScriptTestEnvironment.SkipWithoutSimulator();
        TestEnvironment.CommandLineResult ran = TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory(program), "--compiler", "brightscript", "-o", directory, "--run", "--quiet");
        Assert.Equal(70, ran.ExitCode);
        Assert.Contains(
            "CS2X: the program cannot go on with thread emulation that has no stack per thread (nested):\n" +
            "  thread 2 'worker' waits for a lock held by the main thread\n" +
            "  Every other thread that has begun is suspended beneath this one and can only go on after it has ended.\n" +
            BrightScriptTestEnvironment.NoStackfulKind + "\n",
            TestEnvironment.NormalizeNewlines(ran.Error));
    }
}

/// <summary>
/// The thread applications of the C target (Tests/Threads) on the BrightScript target: each is
/// transpiled, run in brs-node, and its output, exit code and report compared with the files of
/// the application, as ThreadAppTests does for the nested kind of emulation of the C target
/// (BrightScriptTestEnvironment.ThreadFile). An application that kind cannot run to its end
/// has expected.nested.txt, exitcode.nested.txt and stderr.nested.txt: it prints the same on
/// this target and ends with the same report, whose last line alone differs (this target has
/// no other kind to name).
///
/// Each application is built with its threads taking turns by the clock, by count, and at
/// every loop round, then with every check on, for the platform without "continue", and for
/// the one without try and catch. On that platform an application that throws ends at its
/// first throw (<see cref="EndsAtItsFirstThrow"/>). Three applications are built in fewer
/// ways (<see cref="SlowInTheSimulator"/>).
///
/// Without brs-node the tests report as skipped, never as passed. A test run with BoehmGC has
/// none of them (BrightScriptTestEnvironment.InThisRun).
/// </summary>
public sealed class BrightScriptThreadAppTests
{
    /// <summary>True when the applications are run as BrightScript in this test run (TheoryWhen).</summary>
    public static bool InThisRun => BrightScriptTestEnvironment.InThisRun;

    /// <summary>
    /// The thread applications that throw, each with the first exception it throws: built
    /// without try and catch such an application ends there. Every other one does what it does
    /// with try and catch. (Threads/ThreadUnhandled throws what nothing catches, which is the
    /// same in both builds.)
    /// </summary>
    public static readonly IReadOnlyDictionary<string, string> EndsAtItsFirstThrow = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["ThreadBasics"] = "System.InvalidOperationException: from thread 0",
        ["ThreadLocks"] = "System.InvalidOperationException: thrown inside two locks",
        ["ThreadNone"] = "System.InvalidOperationException: inside two locks",
        ["ThreadNoneWaits"] = "System.InvalidOperationException: thrown inside the lock",
        ["ThreadParallel"] = "System.InvalidOperationException: round 37",
        ["ThreadThrowExpressions"] = "Missing: text"
    };

    /// <summary>
    /// The applications that take the simulator half a minute and more for one run (it
    /// interprets BrightScript in JavaScript): they are built with their threads taking turns
    /// by the clock and at every loop round, and for the platform without try and catch, and
    /// not in the other ways, which the other applications cover.
    /// </summary>
    public static readonly IReadOnlySet<string> SlowInTheSimulator = new HashSet<string>(StringComparer.Ordinal)
    {
        "ThreadGarbage", "ThreadLocks", "ThreadSystemCalls"
    };

    public static IEnumerable<TheoryDataRow<string, string, string, string>> Builds()
    {
        foreach (string app in TestEnvironment.ThreadAppNames())
        {
            yield return new TheoryDataRow<string, string, string, string>(app, BrightScriptTestEnvironment.ByTheClock, BuildOptions.Default.Name, BrightScriptTestEnvironment.PlatformName);
            yield return new TheoryDataRow<string, string, string, string>(app, BrightScriptTestEnvironment.Interleaved, BuildOptions.Default.Name, BrightScriptTestEnvironment.PlatformName);
            if (SlowInTheSimulator.Contains(app)) continue;
            yield return new TheoryDataRow<string, string, string, string>(app, BrightScriptTestEnvironment.Deterministic, BuildOptions.Default.Name, BrightScriptTestEnvironment.PlatformName);
            yield return new TheoryDataRow<string, string, string, string>(app, BrightScriptTestEnvironment.ByTheClock, BuildOptions.Checks.Name, BrightScriptTestEnvironment.PlatformName);
            yield return new TheoryDataRow<string, string, string, string>(app, BrightScriptTestEnvironment.Interleaved, BuildOptions.Checks.Name, BrightScriptTestEnvironment.PlatformName);
            yield return new TheoryDataRow<string, string, string, string>(app, BrightScriptTestEnvironment.ByTheClock, BuildOptions.Default.Name, BrightScriptTestEnvironment.WithoutContinue);
        }
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Builds))]
    public void Runs_and_prints_what_the_nested_kind_of_emulation_prints(string app, string threads, string optionsName, string platform)
    {
        BrightScriptTestEnvironment.AssertThreadsRun("Threads/" + app, BuildOptions.Parse(optionsName), threads, platform);
    }

    public static IEnumerable<TheoryDataRow<string, string>> WithoutTryCatch()
    {
        foreach (string app in TestEnvironment.ThreadAppNames())
        {
            yield return new TheoryDataRow<string, string>(app, BrightScriptTestEnvironment.ByTheClock);
            if (SlowInTheSimulator.Contains(app)) continue;
            yield return new TheoryDataRow<string, string>(app, BrightScriptTestEnvironment.Interleaved);
        }
    }

    [Fact]
    public void The_applications_that_end_at_their_first_throw_are_thread_applications()
    {
        Assert.Empty(EndsAtItsFirstThrow.Keys.Except(TestEnvironment.ThreadAppNames()));
        Assert.Empty(SlowInTheSimulator.Except(TestEnvironment.ThreadAppNames()));
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(WithoutTryCatch))]
    public void Runs_on_a_platform_without_try_and_catch_to_its_end_or_to_its_first_throw(string app, string threads)
    {
        string program = "Threads/" + app;
        const string platform = BrightScriptTestEnvironment.WithoutTryCatch;
        BrightScriptCompileResult compiled = BrightScriptTestEnvironment.Transpile(program, BuildOptions.Default, platform: platform, threads: threads);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        Assert.Empty(BrightScriptTestEnvironment.StatementsWith(compiled, "try", "catch", "throw", "endtry", "continue"));

        if (!EndsAtItsFirstThrow.TryGetValue(app, out string? exception))
        {
            BrightScriptTestEnvironment.AssertThreadsRun(program, BuildOptions.Default, threads, platform);
            return;
        }

        BrightScriptTestEnvironment.SkipWithoutSimulator();
        ProcessResult run = BrightScriptTestEnvironment.Run(compiled);
        string expected = BrightScriptTestEnvironment.ThreadFile(program, "expected")!;
        string printed = TestEnvironment.NormalizeNewlines(run.StandardOutput);
        Assert.True(printed.Length < expected.Length, "The application printed everything: it does not end at a throw.");
        Assert.StartsWith(printed, expected);
        Assert.Equal("Unhandled exception. " + exception + "\n", TestEnvironment.NormalizeNewlines(run.StandardError));
        Assert.Equal(1, run.ExitCode);
    }
}

/// <summary>
/// Programs whose threads can never end (Tests/ThreadReports) on the BrightScript target: on
/// .NET they hang. The emulation sees that no thread can go on, says which thread waits for
/// what, and ends the program with exit code 70. The report is the one of the nested kind of
/// the C target, word for word but for its last line (stderr.nested.txt,
/// BrightScriptTestEnvironment.NoStackfulKind).
/// </summary>
public sealed class BrightScriptThreadReportTests
{
    /// <summary>True when the applications are run as BrightScript in this test run (TheoryWhen).</summary>
    public static bool InThisRun => BrightScriptTestEnvironment.InThisRun;

    public static IEnumerable<TheoryDataRow<string, string, string>> Builds()
    {
        foreach (string app in TestEnvironment.ThreadReportNames())
        {
            yield return new TheoryDataRow<string, string, string>(app, BrightScriptTestEnvironment.ByTheClock, BrightScriptTestEnvironment.PlatformName);
            yield return new TheoryDataRow<string, string, string>(app, BrightScriptTestEnvironment.Interleaved, BrightScriptTestEnvironment.PlatformName);
            yield return new TheoryDataRow<string, string, string>(app, BrightScriptTestEnvironment.ByTheClock, BrightScriptTestEnvironment.WithoutTryCatch);
        }
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Builds))]
    public void Reports_that_no_thread_can_go_on_and_ends(string app, string threads, string platform)
    {
        string program = "ThreadReports/" + app;
        Assert.True(BrightScriptTestEnvironment.ThreadFile(program, "stderr") != null, $"'{program}' has no stderr.nested.txt.");
        ProcessResult run = BrightScriptTestEnvironment.AssertThreadsRun(program, BuildOptions.Default, threads, platform);
        Assert.Equal(70, run.ExitCode);
        Assert.StartsWith("CS2X: the program cannot go on with thread emulation that has no stack per thread (nested):\n", TestEnvironment.NormalizeNewlines(run.StandardError));
    }
}

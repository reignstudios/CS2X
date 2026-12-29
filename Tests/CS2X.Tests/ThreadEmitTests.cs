using System.Collections.Immutable;
using CS2X.Analyzer.C;
using CS2X.Core.Platforms;
using CS2X.Emitter.C;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// What the C emitter writes for threads. That the thread applications print what .NET prints is
/// shown by ThreadAppTests; these tests look at the generated C and at the choices made before it:
///
///   - a program without threads is generated exactly as before, whatever the thread options say;
///   - a program that uses System.Threading and cannot start a thread has none of what threads cost;
///   - which way of running threads a platform and the options select, and what is refused;
///   - the lowering of "lock", of [ThreadStatic] fields and the yield checks, and that static
///     constructors run before Main with nothing that waits for them;
///   - what real threads change in it: no yield checks, atomic operations, volatile fields.
/// </summary>
public sealed class ThreadEmitTests
{
    private static CCompileResult Compiled(string program, COutputMode mode, ThreadSetup? threads, BuildOptions? options = null, CS2X.Core.Platforms.Platform? platform = null)
    {
        CCompileResult compiled = TestEnvironment.Transpile(program, mode, options ?? TestEnvironment.RequiredOptions(program), platform: platform, threads: threads);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        return compiled;
    }

    /// <summary>The generated files by name, with their text; the runtime files (cs2x_*) only when asked for.</summary>
    private static SortedDictionary<string, string> Files(CCompileResult compiled, bool runtime)
    {
        var files = new SortedDictionary<string, string>(StringComparer.Ordinal);
        foreach (string path in compiled.Emit!.SourceFiles.Concat(compiled.Emit.HeaderFiles))
        {
            string name = Path.GetFileName(path);
            if (!runtime && name.StartsWith("cs2x_", StringComparison.Ordinal)) continue;
            files[name] = TestEnvironment.NormalizeNewlines(File.ReadAllText(path));
        }
        return files;
    }

    /// <summary>The code generated from the program and the core library, without the native runtime: multi-file output keeps them apart.</summary>
    private static string Generated(string program, ThreadSetup threads, BuildOptions? options = null)
    {
        return string.Join("\n", Files(Compiled(program, COutputMode.MultipleFiles, threads, options ?? BuildOptions.Default), runtime: false).Values);
    }

    /// <summary>The definition of a generated function, from its signature to its closing brace.</summary>
    private static string Function(string text, string signature)
    {
        int start = text.IndexOf("\n" + signature + "\n{\n", StringComparison.Ordinal);
        Assert.True(start >= 0, $"The generated C has no function '{signature}'.");
        int end = text.IndexOf("\n}\n", start, StringComparison.Ordinal);
        return text.Substring(start + 1, end + 2 - start);
    }

    private static int Count(string text, string part)
    {
        int count = 0;
        for (int at = text.IndexOf(part, StringComparison.Ordinal); at >= 0; at = text.IndexOf(part, at + part.Length, StringComparison.Ordinal)) count++;
        return count;
    }

    // ---- Programs without threads ------------------------------------------------------------------

    public static IEnumerable<TheoryDataRow<string, COutputMode, string>> ProgramsWithoutThreads()
    {
        foreach (string app in TestEnvironment.AppNames())
        {
            yield return new TheoryDataRow<string, COutputMode, string>(app, COutputMode.SingleFile, ThreadSetup.Stackful.Name);
            yield return new TheoryDataRow<string, COutputMode, string>(app, COutputMode.MultipleFiles, ThreadSetup.Nested.AsInterleaved().Name);
        }
    }

    /// <summary>
    /// The rule threads were built under: a program that never starts a thread produces the same
    /// C as before. Every application under Tests/Apps is generated with and without thread
    /// emulation asked for, and every file must be the same, byte for byte; none may name anything
    /// of the thread runtime.
    /// </summary>
    [Theory]
    [MemberData(nameof(ProgramsWithoutThreads))]
    public void A_program_without_threads_is_generated_the_same_with_and_without_thread_emulation(string app, COutputMode mode, string threads)
    {
        ThreadSetup.SkipWhereNoPlatformIsForEmulation();
        string program = "Apps/" + app;
        // Both for the platform the emulated one is for: a platform's name is in a comment of the generated C.
        CCompileResult plain = Compiled(program, mode, null, platform: ThreadSetup.MachineForEmulation);
        CCompileResult emulated = Compiled(program, mode, ThreadSetup.Parse(threads));

        Assert.Equal(CThreadModel.None, plain.Emit!.ThreadModel);
        Assert.Equal(CThreadModel.None, emulated.Emit!.ThreadModel);
        Assert.Equal(plain.Emit.Defines, emulated.Emit.Defines);
        Assert.Empty(emulated.Emit.CollectorDefines);

        bool compiledWithPortable = plain.Emit.Defines.Contains("CS2X_GC_PORTABLE");
        SortedDictionary<string, string> before = Files(plain, runtime: true);
        SortedDictionary<string, string> after = Files(emulated, runtime: true);
        Assert.Equal(before.Keys, after.Keys);
        foreach (KeyValuePair<string, string> file in before)
        {
            Assert.True(file.Value == after[file.Key], $"{file.Key} of '{app}' differs when thread emulation is asked for.");
            // The parts of the runtime for a feature are marked "cs2x-feature". A program built with PortableGC has the collector's, and no other.
            string featureMark = compiledWithPortable ? "cs2x-feature: thread" : "cs2x-feature";
            foreach (string sign in new[] { "cs2x_thread", "CS2X_THREADS", "CS2X_THREAD_LOCAL", featureMark, "cs2x_yield", "CS2X_YIELD", "yield_count", "cs2x_lock", "cs2x_monitor", "cs2x_event", "cs2x_console_enter", "CS2X_CCTOR_THREADED" })
            {
                Assert.False(file.Value.Contains(sign, StringComparison.Ordinal), $"{file.Key} of '{app}', a program without threads, contains '{sign}'.");
            }
        }
    }

    [Theory]
    [InlineData("stackful")]
    [InlineData("nested")]
    public void A_program_that_cannot_start_a_thread_has_none_of_what_threads_cost(string threads)
    {
        // ThreadNone uses Thread.CurrentThread, lock, Monitor, Lock, Interlocked and [ThreadStatic], and never calls Thread.Start.
        CCompileResult compiled = Compiled("Threads/ThreadNone", COutputMode.MultipleFiles, ThreadSetup.Parse(threads).AsInterleaved(), BuildOptions.Default);

        // The thread runtime is there for the natives the program calls, in its smallest form, whatever was asked for.
        Assert.Equal(CThreadModel.Nested, compiled.Emit!.ThreadModel);
        Assert.Contains(CEmitter.ThreadsNestedDefine, compiled.Emit.Defines);
        Assert.DoesNotContain(CEmitter.ThreadsStackfulDefine, compiled.Emit.Defines);
        Assert.DoesNotContain(CEmitter.ThreadsDeterministicDefine, compiled.Emit.Defines);
        Assert.DoesNotContain(compiled.Emit.Defines, define => define.StartsWith("CS2X_YIELD_INTERVAL", StringComparison.Ordinal));
        Assert.Empty(compiled.Emit.CollectorDefines);
        Assert.Contains(compiled.Emit.SourceFiles, path => Path.GetFileName(path) == "cs2x_threads.c");
        Assert.DoesNotContain(compiled.Emit.SourceFiles, path => Path.GetFileName(path) == TestEnvironment.CollectorFile("_stacks"));

        string text = string.Join("\n", Files(compiled, runtime: false).Values);
        Assert.Contains("Threads: the program cannot start one, so it has none of what threads cost.", text);

        // No yield checks, no copy of the statics per thread.
        foreach (string sign in new[] { "yield_count", "cs2x_yield_check", "CS2X_YIELD_ENTRY", "CS2X_YIELD_FLUSH", "cs2x_thread_static_fields", "cs2x_thread_statics" })
        {
            Assert.False(text.Contains(sign, StringComparison.Ordinal), $"A program that cannot start a thread contains '{sign}'.");
        }
        Assert.Contains("cs2x_int32 Program_t_number", text);

        // "lock" is its body alone: nothing is entered, no frame, and leaving the statement is a plain jump.
        string next = Function(text, "cs2x_int32 Counter_Next(Counter* self)");
        Assert.DoesNotContain("cs2x_monitor_enter", next);
        Assert.DoesNotContain("cs2x_lock_enter", next);
        Assert.DoesNotContain("cs2x_using_frame", next);
        string throws = Function(text, "cs2x_int32 Program_Throws(void)");
        Assert.DoesNotContain("cs2x_monitor_enter", throws);

        // What the program calls itself is still called: Monitor.Enter is a native of the runtime.
        Assert.Contains("cs2x_monitor_try_enter(", text);
        Assert.Contains("cs2x_threads_init(", text);
        Assert.DoesNotContain("cs2x_threads_exit(", text);
    }

    /// <summary>
    /// The one thing that makes "lock" more than its body in a program that cannot start a thread:
    /// the program looks at who holds a lock (Monitor.Wait, Pulse, PulseAll, IsEntered,
    /// Lock.IsHeldByCurrentThread; IRProgram.ObservesLocks). Everything else threads cost stays out.
    /// </summary>
    [Theory]
    [InlineData("stackful")]
    [InlineData("nested")]
    public void A_program_that_looks_at_its_locks_takes_them_even_when_it_cannot_start_a_thread(string threads)
    {
        // ThreadNoneWaits uses Monitor.Wait with a time limit, PulseAll, IsEntered, Lock.IsHeldByCurrentThread and events.
        CCompileResult compiled = Compiled("Threads/ThreadNoneWaits", COutputMode.MultipleFiles, ThreadSetup.Parse(threads), BuildOptions.Default);
        Assert.Equal(CThreadModel.Nested, compiled.Emit!.ThreadModel);
        Assert.Empty(compiled.Emit.CollectorDefines);

        string text = string.Join("\n", Files(compiled, runtime: false).Values);
        Assert.Contains("Threads: the program cannot start one, so it has none of what threads cost.", text);
        foreach (string sign in new[] { "yield_count", "cs2x_yield_check", "CS2X_YIELD_ENTRY", "cs2x_thread_statics" })
        {
            Assert.False(text.Contains(sign, StringComparison.Ordinal), $"A program that cannot start a thread contains '{sign}'.");
        }

        // Both kinds of lock are entered, with the frame that leaves them when an exception passes.
        string inside = Function(text, "cs2x_string* Meter_HeldInside(Meter* self)");
        Assert.Contains("cs2x_monitor_enter(temp0);", inside);
        Assert.Contains("frame.link.cleanup = cs2x_monitor_exit_cleanup;", inside);
        Assert.Contains("cs2x_lock_enter(temp1);", inside);
        Assert.Contains("frame_2.link.cleanup = cs2x_lock_exit_cleanup;", inside);
        Assert.Contains("cs2x_monitor_exit(temp0);", inside);
        Assert.Contains("cs2x_lock_exit(temp1);", inside);

        // Wait and Pulse are natives of the runtime, called where the program calls them.
        string waitFor = Function(text, "cs2x_bool Meter_WaitFor(Meter* self, cs2x_int32 least, cs2x_int32 milliseconds)");
        Assert.Contains("cs2x_monitor_wait(self->gate, milliseconds)", waitFor);
        Assert.Contains("cs2x_monitor_pulse_all(self->gate);", Function(text, "void Meter_Add(Meter* self, cs2x_int32 amount)"));

        // An event is one int of its object, and the natives get its address.
        Assert.Contains("cs2x_event_set(&self->state, self->manualReset);", text);
        Assert.Contains("cs2x_event_wait(&self->state, 1, millisecondsTimeout)", text);
    }

    /// <summary>
    /// What .NET answers with an exception when a thread waits for or pulses an object whose lock it
    /// does not hold is a check like the others: a default build has neither the test nor the
    /// exception class, a build with argument checks has both.
    /// </summary>
    [Fact]
    public void Wait_and_Pulse_without_the_lock_are_only_checked_with_argument_checks()
    {
        string plain = Generated("Threads/ThreadSignals", ThreadSetup.Native);
        Assert.Contains("cs2x_monitor_wait(", plain);
        Assert.Contains("cs2x_monitor_pulse(", plain);
        Assert.DoesNotContain("SynchronizationLockException", plain);
        Assert.DoesNotContain("MustBeEntered", plain);
        Assert.DoesNotContain("ArgumentOutOfRangeException", plain);

        string withChecks = Generated("Threads/ThreadSignals", ThreadSetup.Native, BuildOptions.ArgumentChecksOnly);
        Assert.Contains("System_Threading_SynchronizationLockException", withChecks);
        Assert.Contains("System_Threading_Monitor_MustBeEntered(", withChecks);
    }

    // ---- Which way of running threads ----------------------------------------------------------------

    [Fact]
    public void The_options_select_the_kind_of_emulation_and_the_collector_build()
    {
        CEmitResult stackful = Compiled("Threads/ThreadBasics", COutputMode.MultipleFiles, ThreadSetup.Stackful, BuildOptions.Default).Emit!;
        Assert.Equal(CThreadModel.Stackful, stackful.ThreadModel);
        Assert.Contains(CEmitter.ThreadsStackfulDefine, stackful.Defines);
        Assert.DoesNotContain(CEmitter.ThreadsNestedDefine, stackful.Defines);
        Assert.DoesNotContain(CEmitter.ThreadsDeterministicDefine, stackful.Defines);
        // The collector must be built so that it never clears stack memory beyond the stack that runs.
        // PortableGC is part of the program: there is no collector to build, and it clears no stack memory.
        Assert.Equal(TestEnvironment.Portable ? Array.Empty<string>() : new[] { CEmitter.CollectorSmallClearStackDefine }, stackful.CollectorDefines);
        Assert.Contains(stackful.SourceFiles, path => Path.GetFileName(path) == "cs2x_threads.c");
        Assert.Contains(stackful.SourceFiles, path => Path.GetFileName(path) == TestEnvironment.CollectorFile("_stacks"));
        Assert.Contains(stackful.HeaderFiles, path => Path.GetFileName(path) == "cs2x_threads.h");

        CEmitResult nested = Compiled("Threads/ThreadBasics", COutputMode.MultipleFiles, ThreadSetup.Nested, BuildOptions.Default).Emit!;
        Assert.Equal(CThreadModel.Nested, nested.ThreadModel);
        Assert.Contains(CEmitter.ThreadsNestedDefine, nested.Defines);
        Assert.DoesNotContain(CEmitter.ThreadsStackfulDefine, nested.Defines);
        // The nested kind runs on one stack: the collector is the one every other program uses.
        Assert.Empty(nested.CollectorDefines);
        Assert.Contains(nested.SourceFiles, path => Path.GetFileName(path) == "cs2x_threads.c");
        Assert.DoesNotContain(nested.SourceFiles, path => Path.GetFileName(path) == TestEnvironment.CollectorFile("_stacks"));

        CEmitResult interleaved = Compiled("Threads/ThreadBasics", COutputMode.MultipleFiles, ThreadSetup.Nested.AsInterleaved(), BuildOptions.Default).Emit!;
        Assert.Contains(CEmitter.ThreadsDeterministicDefine, interleaved.Defines);
        Assert.Contains("CS2X_YIELD_INTERVAL=1", interleaved.Defines);
        string header = TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(interleaved.HeaderFiles, path => Path.GetFileName(path) == "ThreadBasics.h")));
        Assert.Contains("#ifndef CS2X_YIELD_INTERVAL\n#define CS2X_YIELD_INTERVAL 1\n#endif\n", header);
        Assert.Contains("#ifndef CS2X_THREADS_NESTED\n#define CS2X_THREADS_NESTED 1\n#endif\n", header);
    }

    [Fact]
    public void A_platform_with_threads_gets_real_threads_and_a_collector_built_for_them()
    {
        NativePlatform windows = Assert.IsType<NativePlatform>(TestEnvironment.FindPlatform("win-10 x64"));
        Assert.True(CPlatformSettings.For(windows).HasNativeThreads);

        CCompileResult compiled = Compiled("Threads/ThreadBasics", COutputMode.MultipleFiles, ThreadSetup.Native, BuildOptions.Default, windows);
        CEmitResult native = compiled.Emit!;
        Assert.Equal(CThreadModel.Native, native.ThreadModel);
        Assert.Contains(CEmitter.ThreadsNativeDefine, native.Defines);
        Assert.DoesNotContain(CEmitter.ThreadsStackfulDefine, native.Defines);
        Assert.DoesNotContain(CEmitter.ThreadsNestedDefine, native.Defines);
        Assert.DoesNotContain(native.Defines, define => define.StartsWith("CS2X_YIELD_INTERVAL", StringComparison.Ordinal));

        // The collector registers every thread and gives each its own lists to allocate from. No parallel marking.
        // That is how BoehmGC is built; PortableGC is part of the program and does the same when the program has real threads.
        Assert.Equal(TestEnvironment.Portable ? Array.Empty<string>() : new[] { CEmitter.CollectorThreadsDefine, CEmitter.CollectorThreadLocalAllocDefine }, native.CollectorDefines);
        Assert.Contains(native.SourceFiles, path => Path.GetFileName(path) == "cs2x_threads_native.c");
        Assert.Contains(native.SourceFiles, path => Path.GetFileName(path) == TestEnvironment.CollectorFile("_threads"));
        Assert.DoesNotContain(native.SourceFiles, path => Path.GetFileName(path) == "cs2x_threads.c");
        Assert.DoesNotContain(native.SourceFiles, path => Path.GetFileName(path) == TestEnvironment.CollectorFile("_stacks"));
        Assert.Contains(native.HeaderFiles, path => Path.GetFileName(path) == "cs2x_threads.h");

        string text = string.Join("\n", Files(compiled, runtime: false).Values);
        Assert.Contains("Threads: threads of the system, which run at the same time.", text);

        Assert.Contains("#ifndef CS2X_THREADS_NATIVE\n#define CS2X_THREADS_NATIVE 1\n#endif\n", text);

        // The runtime every program has is written with its part for real threads: the frame chain of a thread is its own.
        // (A program without real threads gets these files without that part; the test above proves it.)
        SortedDictionary<string, string> runtime = Files(compiled, runtime: true);
        Assert.Contains("#if defined(CS2X_THREADS_NATIVE) /* cs2x-feature: threads-native */\n", runtime["cs2x_runtime.h"]);
        Assert.Contains("extern CS2X_THREAD_LOCAL cs2x_frame* cs2x_try_top;\n", runtime["cs2x_runtime.h"]);
        Assert.Contains("#else /* cs2x-feature */\ncs2x_frame* cs2x_try_top = NULL;\n", runtime["cs2x_runtime.c"]);
        string emulatedHeader = Files(Compiled("Threads/ThreadBasics", COutputMode.MultipleFiles, ThreadSetup.Stackful, BuildOptions.Default), runtime: true)["cs2x_runtime.h"];
        // (A program built with PortableGC has the collector's parts, which are marked the same way.)
        Assert.DoesNotContain(TestEnvironment.Portable ? "cs2x-feature: thread" : "cs2x-feature", emulatedHeader);
        Assert.DoesNotContain("CS2X_THREAD_LOCAL", emulatedHeader);
        Assert.Contains("\nextern cs2x_frame* cs2x_try_top;\nextern cs2x_object* cs2x_exception;\n", emulatedHeader);

        // Nothing has to hand over, and a collection stops a thread from outside: no yield checks anywhere, in the program or the core library.
        foreach (string sign in new[] { "yield_count", "cs2x_yield_check", "CS2X_YIELD_ENTRY", "CS2X_YIELD_FLUSH", "CS2X_YIELD_INTERVAL" })
        {
            Assert.False(text.Contains(sign, StringComparison.Ordinal), $"A program with real threads contains '{sign}'.");
        }

        // What threads share is as in an emulated build: thread statics are per thread, main waits for foreground threads.
        Assert.Contains("((struct cs2x_thread_static_fields*)cs2x_thread_statics)->Program_t_counter", text);
        Assert.Contains("    cs2x_threads_exit();\n", text);

        // "lock" is the same statement; the lock behind it is a real one, in the runtime.
        string locks = Generated("Threads/ThreadLocks", ThreadSetup.Native);
        Assert.Contains("        cs2x_monitor_enter(temp0);\n", Function(locks, "void Account_Deposit(Account* self, cs2x_int32 amount)"));
        Assert.Contains("        cs2x_lock_enter(temp0);\n", Function(locks, "void Stack_Push(Stack* self, cs2x_int32 value)"));
    }

    [Fact]
    public void With_real_threads_Interlocked_is_an_operation_of_the_processor_and_a_volatile_field_is_read_and_written_as_one()
    {
        // ThreadSwitching has a volatile field (Spinner.Stop) and counts with Interlocked.
        string native = Generated("Threads/ThreadSwitching", ThreadSetup.Native);
        string emulated = Generated("Threads/ThreadSwitching", ThreadSetup.Stackful);

        // A call of an Interlocked method is the macro of cs2x_threads.h, which is one instruction or a short loop.
        Assert.Contains("cs2x_interlocked_increment_32(&", native);
        Assert.DoesNotContain("System_Threading_Interlocked_Increment__Int32(&", native);
        Assert.Contains("System_Threading_Interlocked_Increment__Int32(&", emulated);
        Assert.DoesNotContain("cs2x_interlocked_", emulated);
        Assert.DoesNotContain("cs2x_volatile_", emulated);

        // The method itself is still there for a delegate made from it, and is the same operation.
        string locks = Generated("Threads/ThreadLocks", ThreadSetup.Native);
        if (locks.Contains("\ncs2x_int32 System_Threading_Interlocked_Increment__Int32(cs2x_int32* location)\n", StringComparison.Ordinal))
        {
            Assert.Contains("    return cs2x_interlocked_increment_32(location);\n", Function(locks, "cs2x_int32 System_Threading_Interlocked_Increment__Int32(cs2x_int32* location)"));
        }

        // A volatile field is declared as an ordinary member in both. Where threads run at the
        // same time, what makes it volatile is how it is read and written (below); a member
        // that is declared volatile would need a cast that takes the qualifier away for "ref"
        // of the field, and using a volatile object through a plain pointer is undefined in C.
        Assert.Contains("    cs2x_bool Stop;\n", native);
        Assert.DoesNotContain(" volatile Stop;", native);
        Assert.Contains("    cs2x_bool Stop;\n", emulated);
        Assert.DoesNotContain(" volatile Stop;", emulated);

        // With real threads it is read and written through the two macros of cs2x_threads.h
        // that give it the C# meaning: a thread that has read the field sees what the other
        // stored before it wrote the field. C's volatile does not promise that (with it alone
        // GCC keeps Program.s_chain in a register while Player waits for its turn).
        Assert.Contains("        while (CS2X_VOLATILE_READ(cs2x_int32, Program_s_turn) != me)\n", native);
        Assert.Contains("        CS2X_VOLATILE_WRITE(cs2x_int32, Program_s_turn, 1 - me);\n", native);
        Assert.Contains("        while (Program_s_turn != me)\n", emulated);
        Assert.Contains("        Program_s_turn = 1 - me;\n", emulated);
        Assert.DoesNotContain("CS2X_VOLATILE_", emulated);

        // "++" and "+=" are a read and a write, each through its macro.
        string counted = Function(locks, "void Program_Main(void)");
        Assert.Contains(" = CS2X_VOLATILE_READ(cs2x_int32, *", counted);
        Assert.Contains("    CS2X_VOLATILE_WRITE(cs2x_int32, *", counted);

        // Where the value is used ("before = s_volatile--", "after = ++s_volatile") it comes
        // from a local, and the field is not read again for it (CompoundValueTests).
        Assert.Contains("    read0 = CS2X_VOLATILE_READ(cs2x_int32, Program_s_volatile);\n    CS2X_VOLATILE_WRITE(cs2x_int32, Program_s_volatile, read0 - 1);\n    before = read0;\n", counted);
        Assert.Contains("    CS2X_VOLATILE_WRITE(cs2x_int32, Program_s_volatile, written0 = CS2X_VOLATILE_READ(cs2x_int32, Program_s_volatile) + 1);\n    after = written0;\n", counted);
        Assert.DoesNotContain(" = CS2X_VOLATILE_WRITE(", counted);
        Assert.DoesNotContain("Program_s_volatile++", counted);
        Assert.DoesNotContain("Program_s_volatile +=", counted);
        Assert.DoesNotContain("Program_s_volatile = ", counted);

        // Its address is taken as it is, with no cast.
        Assert.Contains(" = &Program_s_volatile;\n", counted);
        Assert.DoesNotContain("*)&Program_s_volatile", locks);
        Assert.DoesNotContain(" volatile Program_s_volatile", locks);
    }

    private static CCompileResult CompileFor(NativePlatform platform, CThreadEmulation emulation, string folder)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "threads-emit", TestEnvironment.PathName(folder));
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        return CCompiler.Compile(
            TestEnvironment.ProgramDirectory("Threads/ThreadBasics"), directory,
            TestEnvironment.WithCollector(new CEmitterOptions { OutputMode = COutputMode.MultipleFiles, Platform = platform, ThreadEmulation = emulation }));
    }

    [Fact]
    public void A_platform_without_a_stack_switch_gets_the_nested_kind_and_refuses_the_other()
    {
        // A system CS2X does not know that has threads of its own. The C runtime has a stack switch for Windows and Linux only.
        NativePlatform other = new(
            "othersystem", "1", null, "another system, x64",
            OperatingSystemFamily.Other, new Version(1, 0), CpuArchitecture.X64, 64, Endianness.Little,
            Array.Empty<string>(), ExecutableFormat.Other) { Threads = ThreadSupport.Preemptive };
        Assert.Equal(ThreadSupport.Preemptive, other.Threads);
        Assert.False(CPlatformSettings.For(other).HasStackSwitch);
        Assert.True(CPlatformSettings.For(Assert.IsType<NativePlatform>(TestEnvironment.FindPlatform("win-xp x86"))).HasStackSwitch);

        CCompileResult best = CompileFor(other, CThreadEmulation.Best, "other-best");
        Assert.True(best.Success, string.Join("\n", best.Diagnostics));
        Assert.Equal(CThreadModel.Nested, best.Emit!.ThreadModel);

        CCompileResult refused = CompileFor(other, CThreadEmulation.Stackful, "other-stackful");
        Assert.False(refused.Success);
        Assert.Null(refused.Emit);
        string message = Assert.Single(refused.Diagnostics, diagnostic => diagnostic.IsError).ToString();
        Assert.Contains(CCompiler.EmitErrorId, message);
        Assert.Contains("Thread emulation with a stack per thread (--thread-emulation=stackful) is not available for platform", message);
        Assert.Contains("Use --thread-emulation=nested, or --thread-emulation to get the best there is.", message);

        // Real threads are written for Windows, Linux, macOS and the hosted platforms so far. Another system that has threads says so, and what to do.
        CCompileResult real = CompileFor(other, CThreadEmulation.None, "other-real");
        Assert.False(real.Success);
        string notYet = Assert.Single(real.Diagnostics, diagnostic => diagnostic.IsError).ToString();
        Assert.Contains("real threads are not implemented yet for platform", notYet);
        Assert.Contains("Build it with --thread-emulation", notYet);

        // A platform whose system has no threads at all needs no option: emulation is what it gets.
        NativePlatform bare = PlatformCatalog.ForHost(OperatingSystemFamily.Other, new Version(1, 0), CpuArchitecture.Other, 32, Endianness.Big);
        Assert.Equal(ThreadSupport.None, bare.Threads);
        CCompileResult byItself = CompileFor(bare, CThreadEmulation.None, "bare");
        Assert.True(byItself.Success, string.Join("\n", byItself.Diagnostics));
        Assert.Equal(CThreadModel.Nested, byItself.Emit!.ThreadModel);

        NativePlatform classicMac = PlatformCatalog.ForHost(OperatingSystemFamily.ClassicMacOS, new Version(9, 2), CpuArchitecture.PowerPC, 32, Endianness.Big);
        Assert.Equal(ThreadSupport.Cooperative, classicMac.Threads);
    }

    /// <summary>
    /// The Linux platforms. Their threads are real ones (POSIX threads), which PortableGC
    /// stops for a collection with a signal, so generated code is what it is without threads:
    /// no polls, no shadow stack. That is all the standard platform of every processor has
    /// (linux-standard-6 x64, linux-standard-6 arm64, linux-standard-6 riscv64): thread emulation, of
    /// either kind, is refused for it. The embedded platform of every processor
    /// (linux-embedded-6 x64, linux-embedded-6 arm64, linux-embedded-6 riscv64) takes the option, and
    /// gives every thread a stack (the contexts of the C library) or runs them nested; without
    /// the option its threads are real ones as well.
    /// </summary>
    [Theory]
    [InlineData("linux-standard-6 x64", false)]
    [InlineData("linux-standard-6 arm64", false)]
    [InlineData("linux-standard-6 riscv64", false)]
    [InlineData("linux-embedded-6 x64", true)]
    [InlineData("linux-embedded-6 arm64", true)]
    [InlineData("linux-embedded-6 riscv64", true)]
    public void Linux_gets_real_threads_that_are_suspended_and_emulation_only_on_the_embedded_platform(string name, bool emulation)
    {
        NativePlatform linux = Assert.IsType<NativePlatform>(TestEnvironment.FindPlatform(name));
        Assert.Equal(ThreadSupport.Preemptive, linux.Threads);
        CPlatformSettings settings = CPlatformSettings.For(linux);
        Assert.True(settings.HasNativeThreads);
        Assert.True(settings.HasThreadSuspend);
        Assert.True(settings.HasStackSwitch);
        Assert.True(settings.HasStackScan);
        Assert.Equal(emulation, settings.AllowsThreadEmulation);

        if (emulation)
        {
            CCompileResult best = CompileFor(linux, CThreadEmulation.Best, name + "-best");
            Assert.True(best.Success, string.Join("\n", best.Diagnostics));
            Assert.Equal(CThreadModel.Stackful, best.Emit!.ThreadModel);
            Assert.Equal(CThreadModel.Stackful, CompileFor(linux, CThreadEmulation.Stackful, name + "-stackful").Emit!.ThreadModel);
            Assert.Equal(CThreadModel.Nested, CompileFor(linux, CThreadEmulation.Nested, name + "-nested").Emit!.ThreadModel);
        }
        else
        {
            foreach (CThreadEmulation kind in new[] { CThreadEmulation.Best, CThreadEmulation.Stackful, CThreadEmulation.Nested })
            {
                CCompileResult refused = CompileFor(linux, kind, name + "-" + kind.ToString().ToLowerInvariant());
                Assert.False(refused.Success);
                Assert.Null(refused.Emit);
                string message = Assert.Single(refused.Diagnostics, diagnostic => diagnostic.IsError).ToString();
                Assert.Contains(CCompiler.EmitErrorId, message);
                Assert.Contains(LinuxStandardRefusal(linux.Variant!), message);
            }
        }

        // Without the option the threads are real ones on both.
        Assert.Equal(CThreadModel.Native, CompileFor(linux, CThreadEmulation.None, name + "-real").Emit!.ThreadModel);

        // PortableGC, whatever collector the test run asks for: this is how it stops threads.
        var options = new CEmitterOptions { OutputMode = COutputMode.MultipleFiles, Platform = linux, GarbageCollector = CEmitter.PortableCollector };
        ThreadSetup.Native.Apply(options);
        CCompileResult real = CCompiler.Compile(
            TestEnvironment.ProgramDirectory("Threads/ThreadGarbage"), Path.Combine(TestEnvironment.ArtifactsDirectory, "ThreadGarbage-stopping-" + TestEnvironment.PathName(name)), options);
        Assert.True(real.Success, "Transpiling failed:\n" + string.Join("\n", real.Diagnostics));
        Assert.Equal(CThreadModel.Native, real.Emit!.ThreadModel);
        Assert.DoesNotContain(CEmitter.CooperativeThreadsDefine, real.Emit.Defines);
        Assert.DoesNotContain(CEmitter.ShadowStackDefine, real.Emit.Defines);

        string generated = string.Join("\n", Files(real, runtime: false).Values);
        Assert.DoesNotContain("yield_count", generated);
        Assert.DoesNotContain("CS2X_SHADOW_PUSH", generated);

        string runtime = string.Join("\n", Files(real, runtime: true).Where(file => file.Key.StartsWith("cs2x_", StringComparison.Ordinal)).Select(file => file.Value));
        Assert.DoesNotContain("cs2x_gc_stop_wanted", runtime);
        Assert.Contains("pthread_kill(*(pthread_t*)thread->handle, CS2X_GC_SIGNAL_STOP)", runtime);
    }

    /// <summary>
    /// The tests that read the C of a program with emulated threads generate it for the machine
    /// of the test run, and on a Linux machine for the embedded platform of its processor, which
    /// every processor a Linux program is built for has. Only a Mac has no platform for it:
    /// those tests are skipped there (ThreadSetup.SkipWhereNoPlatformIsForEmulation), where the
    /// emitter would refuse the option.
    /// </summary>
    [Theory]
    [InlineData(OperatingSystemFamily.Linux, CpuArchitecture.X64, "linux-embedded-6 x64")]
    [InlineData(OperatingSystemFamily.Linux, CpuArchitecture.Arm64, "linux-embedded-6 arm64")]
    [InlineData(OperatingSystemFamily.Linux, CpuArchitecture.RiscV64, "linux-embedded-6 riscv64")]
    [InlineData(OperatingSystemFamily.Windows, CpuArchitecture.X64, "")]
    [InlineData(OperatingSystemFamily.Windows, CpuArchitecture.Arm64, "")]
    [InlineData(OperatingSystemFamily.MacOS, CpuArchitecture.X64, null)]
    [InlineData(OperatingSystemFamily.MacOS, CpuArchitecture.Arm64, null)]
    public void Every_machine_but_a_Mac_has_a_platform_for_emulated_threads(OperatingSystemFamily system, CpuArchitecture processor, string? platform)
    {
        Version version = system == OperatingSystemFamily.Windows ? new Version(10, 0, 22631) : system == OperatingSystemFamily.MacOS ? new Version(14, 0) : new Version(6, 6, 10);
        NativePlatform machine = PlatformCatalog.ForHost(system, version, processor, 64, Endianness.Little);
        Assert.Equal(platform == null, ThreadSetup.HasNoPlatformForEmulation(machine));
        if (platform == null)
        {
            Assert.Equal(
                $"Thread emulation is not available for this machine ({machine.FullName}), and CS2X has no embedded platform for its system and processor to generate the program for.",
                ThreadSetup.NoPlatformForEmulation(machine));
        }
        else
        {
            // The machine itself where it allows the option (""), and the embedded platform of its system and processor where it does not.
            Assert.Equal(platform.Length == 0, CPlatformSettings.For(machine).AllowsThreadEmulation);
            NativePlatform generatedFor = platform.Length == 0 ? machine : Assert.IsType<NativePlatform>(PlatformCatalog.EmbeddedLike(machine));
            if (platform.Length > 0) Assert.Equal(platform, generatedFor.FullName);
            Assert.True(CPlatformSettings.For(generatedFor).AllowsThreadEmulation);
        }

        // What the tests of this run get: a platform to generate for, or the skip.
        NativePlatform here = PlatformCatalog.Host();
        if (!ThreadSetup.HasNoPlatformForEmulation(here))
        {
            Assert.True(CPlatformSettings.For(ThreadSetup.MachineForEmulation ?? here).AllowsThreadEmulation);
        }
    }

    /// <summary>
    /// The tests that build a program with emulated threads are skipped for every PC target and
    /// for nothing else (ThreadSetup.EmulationBuildsAreSkippedForPC): a PC is Windows, macOS and
    /// Linux, every version, kind and processor, and the machine of the test run. A hosted
    /// platform is none, so the tests of the hosted platforms that need thread emulation run.
    /// </summary>
    [Fact]
    public void A_PC_is_every_Windows_macOS_and_Linux_platform_and_no_hosted_one()
    {
        foreach (CS2X.Core.Platforms.Platform platform in PlatformCatalog.All.Where(CPlatformSettings.Supports))
        {
            Assert.Equal(platform is NativePlatform, ThreadSetup.IsPC(platform));
            Assert.Equal(PlatformCatalog.AllowsBoehm(platform), ThreadSetup.IsPC(platform));
        }
        foreach (string name in new[] { "win-xp x86", "win-11 arm64", "linux-standard-6 x64", "linux-standard-6 arm64", "linux-standard-6 riscv64", "linux-embedded-6 x64", "linux-embedded-6 arm64", "linux-embedded-6 riscv64", "macos-11 x64", "macos-11 arm64" })
        {
            Assert.True(ThreadSetup.IsPC(TestEnvironment.FindPlatform(name)), name);
        }
        foreach (string name in new[] { "wasm-2.0", "asmjs", "nacl-37 x64", "nacl-37 x86", "pnacl-37" })
        {
            Assert.False(ThreadSetup.IsPC(TestEnvironment.FindPlatform(name)), name);
        }

        // A machine without a profile is a PC too, and so is the machine of the test run, which a test names with null.
        Assert.True(ThreadSetup.IsPC(PlatformCatalog.ForHost(OperatingSystemFamily.Linux, new Version(6, 6, 36), CpuArchitecture.X86, 32, Endianness.Little)));
        Assert.True(ThreadSetup.IsPC(PlatformCatalog.ForHost(OperatingSystemFamily.MacOS, new Version(10, 15), CpuArchitecture.X64, 64, Endianness.Little)));
        Assert.True(ThreadSetup.IsPC(null));
        Assert.False(ThreadSetup.IsPC(PlatformCatalog.ForHost(OperatingSystemFamily.Other, new Version(1, 0), CpuArchitecture.Other, 32, Endianness.Big)));
    }

    /// <summary>
    /// A Linux machine is the standard Linux of its processor, whatever the processor is:
    /// thread emulation is refused for it, and the message names the embedded platform of that
    /// processor. A program without the option has real threads.
    /// </summary>
    [Theory]
    [InlineData(CpuArchitecture.X64, "linux-standard-6 x64", "linux-embedded-6 x64")]
    [InlineData(CpuArchitecture.Arm64, "linux-standard-6 arm64", "linux-embedded-6 arm64")]
    [InlineData(CpuArchitecture.RiscV64, "linux-standard-6 riscv64", "linux-embedded-6 riscv64")]
    public void A_Linux_machine_of_every_processor_refuses_thread_emulation_and_names_the_embedded_platform_of_its_processor(CpuArchitecture processor, string name, string embedded)
    {
        NativePlatform machine = PlatformCatalog.ForHost(OperatingSystemFamily.Linux, new Version(6, 6, 10), processor, 64, Endianness.Little);
        Assert.Equal(name, machine.FullName);
        Assert.Same(TestEnvironment.FindPlatform(name), machine);
        Assert.Same(TestEnvironment.FindPlatform(embedded), PlatformCatalog.EmbeddedLike(machine));
        Assert.Equal(LinuxStandardRefusal(PlatformCatalog.ArchitectureName(processor)),
            $"Thread emulation (--thread-emulation) is not available for platform '{name}': a standard Linux has threads of its own, and a program for it always uses them. " +
            $"Build the program without the option, or for an embedded Linux (--platform {TestEnvironment.FindPlatform(embedded)!.Name}), where the option is allowed.");

        foreach (CThreadEmulation kind in new[] { CThreadEmulation.Best, CThreadEmulation.Stackful, CThreadEmulation.Nested })
        {
            CCompileResult refused = CompileFor(machine, kind, TestEnvironment.PathName(name) + "-" + kind.ToString().ToLowerInvariant());
            Assert.False(refused.Success);
            Assert.Null(refused.Emit);
            Assert.Contains(LinuxStandardRefusal(PlatformCatalog.ArchitectureName(processor)), Assert.Single(refused.Diagnostics, diagnostic => diagnostic.IsError).ToString());
        }
        Assert.Equal(CThreadModel.Native, CompileFor(machine, CThreadEmulation.None, TestEnvironment.PathName(name) + "-real").Emit!.ThreadModel);
    }

    /// <summary>What a standard Linux says to the option: the same for every processor, with the names of that processor.</summary>
    private static string LinuxStandardRefusal(string processor) =>
        $"Thread emulation (--thread-emulation) is not available for platform 'linux-standard-6 {processor}': a standard Linux has threads of its own, and a program for it always uses them. " +
        $"Build the program without the option, or for an embedded Linux (--platform linux-embedded-6), where the option is allowed.";

    /// <summary>
    /// The option at the command line, for the Linux platforms. Nothing is built or run:
    /// a refused command line writes no C, and a taken one is asked for the C only. This runs
    /// on every machine, while the tests that build a program with emulated threads are skipped
    /// (ThreadSetup.EmulationBuildsAreSkippedForPC).
    /// </summary>
    [Theory]
    [InlineData("--thread-emulation")]
    [InlineData("--thread-emulation=stackful")]
    [InlineData("--thread-emulation=nested")]
    public void The_command_line_refuses_thread_emulation_for_linux_standard_and_takes_it_for_linux_embedded(string argument)
    {
        string project = TestEnvironment.ProgramDirectory("Threads/ThreadBasics");
        string kind = argument.Replace("--thread-emulation", "").Replace('=', '-');

        // The standard platform of every processor refuses it.
        foreach (string processor in new[] { "x64", "arm64", "riscv64" })
        {
            string name = "linux-standard-6 " + processor;
            string standard = Path.Combine(TestEnvironment.ArtifactsDirectory, "cli", "threads-" + TestEnvironment.PathName(name) + kind);
            if (Directory.Exists(standard)) Directory.Delete(standard, recursive: true);
            TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(project, "-o", standard, "--multi-file", "--platform", name, argument);
            Assert.Equal(1, refused.ExitCode);
            Assert.Contains("error " + CCompiler.EmitErrorId + ": " + LinuxStandardRefusal(processor), refused.Output + refused.Error);
            Assert.False(File.Exists(Path.Combine(standard, "ThreadBasics.h")), "A refused option must not write any C.");

            // A Linux machine is the standard Linux of its processor: without --platform the answer is the same.
            if (OperatingSystem.IsLinux() && PlatformCatalog.Host().Name == name)
            {
                TestEnvironment.CommandLineResult here = TestEnvironment.CommandLine(project, "-o", standard, "--multi-file", argument);
                Assert.Equal(1, here.ExitCode);
                Assert.Contains(LinuxStandardRefusal(processor), here.Output + here.Error);
            }
        }

        // The embedded platform of every processor takes it.
        foreach (string processor in new[] { "x64", "arm64", "riscv64" })
        {
            string name = "linux-embedded-6 " + processor;
            string embedded = Path.Combine(TestEnvironment.ArtifactsDirectory, "cli", "threads-" + TestEnvironment.PathName(name) + kind);
            if (Directory.Exists(embedded)) Directory.Delete(embedded, recursive: true);
            Assert.Equal(0, TestEnvironment.CommandLine(project, "-o", embedded, "--output-type", "exe-source", "--multi-file", "--quiet", "--platform", name, argument).ExitCode);
            string header = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(embedded, "ThreadBasics.h")));
            Assert.Contains("#define " + (argument.EndsWith("nested", StringComparison.Ordinal) ? CEmitter.ThreadsNestedDefine : CEmitter.ThreadsStackfulDefine) + " 1\n", header);

            // The option is not the default there: without it the threads are those of the system.
            // (A folder for each kind: the three rows of this test run at the same time.)
            string real = Path.Combine(TestEnvironment.ArtifactsDirectory, "cli", "threads-" + TestEnvironment.PathName(name) + "-real" + kind);
            if (Directory.Exists(real)) Directory.Delete(real, recursive: true);
            Assert.Equal(0, TestEnvironment.CommandLine(project, "-o", real, "--output-type", "exe-source", "--multi-file", "--quiet", "--platform", name).ExitCode);
            string realHeader = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(real, "ThreadBasics.h")));
            Assert.DoesNotContain(CEmitter.ThreadsStackfulDefine, realHeader);
            Assert.DoesNotContain(CEmitter.ThreadsNestedDefine, realHeader);
        }
    }

    [Fact]
    public void The_command_line_selects_thread_emulation()
    {
        string project = TestEnvironment.ProgramDirectory("Threads/ThreadBasics");
        foreach ((string argument, string define) in new[]
        {
            ("--thread-emulation", CEmitter.ThreadsStackfulDefine),
            ("--thread-emulation=stackful", CEmitter.ThreadsStackfulDefine),
            ("--thread-emulation=nested", CEmitter.ThreadsNestedDefine)
        })
        {
            string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "cli", "threads" + argument.Replace("--thread-emulation", "").Replace('=', '-'));
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
            Assert.Equal(0, TestEnvironment.CommandLine(project, "-o", directory, "--output-type", "exe-source", "--multi-file", "--quiet", "--platform", "win-10 x64", argument).ExitCode);
            string header = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "ThreadBasics.h")));
            Assert.Contains("#define " + define + " 1\n", header);
        }

        string rejected = Path.Combine(TestEnvironment.ArtifactsDirectory, "cli", "threads-rejected");
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(project, "-o", rejected, "--thread-emulation=fibers");
        Assert.Equal(2, refused.ExitCode);
        Assert.Contains("unknown kind of thread emulation in '--thread-emulation=fibers'", refused.Error);
        Assert.False(Directory.Exists(rejected), "A rejected command line must not write anything.");
    }

    // ---- The generated C ------------------------------------------------------------------------------

    [Fact]
    public void A_lock_statement_is_an_enter_a_frame_without_a_try_statement_and_an_exit_on_every_way_out()
    {
        string text = Generated("Threads/ThreadLocks", ThreadSetup.Stackful);

        // An object that is not a Lock: the lock is in the table of the runtime, by the object's address.
        string deposit = Function(text, "void Account_Deposit(Account* self, cs2x_int32 amount)");
        Assert.Contains("        cs2x_using_frame frame;\n", deposit);
        Assert.Contains("        cs2x_monitor_enter(temp0);\n", deposit);
        Assert.Contains("        frame.link.previous = cs2x_try_top;\n", deposit);
        Assert.Contains("        frame.link.cleanup = cs2x_monitor_exit_cleanup;\n", deposit);
        Assert.Contains("        frame.resource = (void*)temp0;\n", deposit);
        Assert.Contains("        cs2x_try_top = &frame.link;\n", deposit);
        Assert.Contains("        cs2x_try_top = frame.link.previous;\n        cs2x_monitor_exit(temp0);\n", deposit);
        Assert.DoesNotContain("setjmp", deposit);
        Assert.DoesNotContain("volatile", deposit);
        Assert.DoesNotContain("cs2x_try_frame", deposit);

        // "lock (this)": any object will do.
        Assert.Contains("        cs2x_monitor_enter(((cs2x_object*)temp0));\n", Function(text, "void Account_AddBonus(Account* self, cs2x_int32 amount)"));

        // A System.Threading.Lock: the lock is the object itself.
        string push = Function(text, "void Stack_Push(Stack* self, cs2x_int32 value)");
        Assert.Contains("        cs2x_lock_enter(temp0);\n", push);
        Assert.Contains("        frame.link.cleanup = cs2x_lock_exit_cleanup;\n", push);
        Assert.Contains("        cs2x_try_top = frame.link.previous;\n        cs2x_lock_exit(temp0);\n", push);
        Assert.DoesNotContain("setjmp", push);

        // Leaving by return: the frame is taken off and the lock left before the function returns, once per way out.
        string leave = Function(text, "cs2x_int32 Program_LeaveByReturn(cs2x_object* gate, cs2x_int32 value)");
        Assert.Equal(1, Count(leave, "cs2x_monitor_enter("));
        Assert.Equal(2, Count(leave, "cs2x_monitor_exit("));
        Assert.Equal(2, Count(leave, "cs2x_try_top = frame.link.previous;\n"));

        // break, continue and goto each leave the lock as well.
        string loop = Function(text, "cs2x_int32 Program_LeaveByBreakAndContinue(cs2x_lock* gate)");
        Assert.Equal(1, Count(loop, "cs2x_lock_enter("));
        Assert.Equal(3, Count(loop, "cs2x_lock_exit("));
        string jump = Function(text, "cs2x_int32 Program_LeaveByGoto(cs2x_object* gate)");
        Assert.Equal(1, Count(jump, "cs2x_monitor_enter("));
        Assert.Equal(3, Count(jump, "cs2x_monitor_exit("));

        // With null checks, "lock" on a Lock that is null is the NullReferenceException of .NET.
        string withChecks = Generated("Threads/ThreadLocks", ThreadSetup.Stackful, BuildOptions.NullChecksOnly);
        Assert.Contains("cs2x_lock_enter(CS2X_NOT_NULL(temp0));\n", Function(withChecks, "void Stack_Push(Stack* self, cs2x_int32 value)"));
    }

    [Fact]
    public void Loops_and_recursive_methods_have_yield_checks()
    {
        string text = Generated("Threads/ThreadSwitching", ThreadSetup.Stackful);
        const string check = "if (--yield_count <= 0) { yield_count = CS2X_YIELD_INTERVAL; cs2x_yield_check(); }\n";

        string run = Function(text, "void Spinner_Run(Spinner* self)");
        Assert.Contains("    int yield_count = CS2X_YIELD_INTERVAL;\n", run);

        // while, do-while and for: the check is the first statement of a round, where "continue" cannot skip it.
        Assert.Contains("            while (!self->Stop)\n            {\n                " + check, run);
        Assert.Contains("            do\n            {\n                " + check, run);
        Assert.Contains("            for (; ;)\n            {\n                " + check, run);

        // A counted loop is split into runs; its body has no check, and its "break" leaves both loops.
        Assert.Contains(
            "            for (; i < limit;)\n" +
            "            {\n" +
            "                cs2x_int32 run_end = ((cs2x_uint32)limit - (cs2x_uint32)i > CS2X_YIELD_INTERVAL) ? i + CS2X_YIELD_INTERVAL : limit;\n" +
            "                yield_count -= (int)(run_end - i);\n" +
            "                for (; i < run_end; i++)\n" +
            "                {\n" +
            "                    rounds++;\n" +
            "                    self->Spinning = 1;\n" +
            "                    if (self->Stop)\n" +
            "                    {\n" +
            "                        goto after_runs;\n" +
            "                    }\n" +
            "                }\n" +
            "                if (yield_count <= 0) { yield_count = CS2X_YIELD_INTERVAL; cs2x_yield_check(); }\n" +
            "            }\n" +
            "after_runs: ;\n", run);

        // A short loop between constants is left as it is, and its rounds are counted once in front of it.
        string contend = Function(text, "void Program_Contend(cs2x_object* argument)");
        Assert.Contains(
            "                if ((yield_count -= 50) <= 0) { yield_count = CS2X_YIELD_INTERVAL; cs2x_yield_check(); }\n" +
            "                for (; j < 50; j++)\n" +
            "                {\n" +
            "                    work += j;\n" +
            "                }\n", contend);

        // A backward goto is a loop.
        Assert.Contains("                " + check + "                goto L_again_0;\n", run);

        // What the loops counted leaves the function with it.
        Assert.EndsWith("    CS2X_YIELD_FLUSH(yield_count);\n}\n", run);
        Assert.Equal(4, Count(run, check));

        // Recursion is a loop without a loop statement: the method counts its calls.
        string deeper = Function(text, "cs2x_int64 Spinner_Deeper(Spinner* self, cs2x_int32 depth)");
        Assert.Contains("    CS2X_YIELD_ENTRY();\n", deeper);
        Assert.DoesNotContain("yield_count", deeper);

        // A method without a loop that cannot call itself has nothing.
        string blocked = Function(text, "void Blocked_Run(Blocked* self)");
        Assert.DoesNotContain("yield", blocked);
        Assert.DoesNotContain("YIELD", blocked);

        // A function with a try statement keeps its countdown in memory across setjmp, like its other locals.
        string basics = Generated("Threads/ThreadBasics", ThreadSetup.Stackful);
        Assert.Contains("    int volatile yield_count = CS2X_YIELD_INTERVAL;\n", basics);
    }

    [Fact]
    public void Static_constructors_run_before_Main_and_thread_statics_are_per_thread()
    {
        foreach (ThreadSetup threads in new[] { ThreadSetup.Nested, ThreadSetup.Stackful, ThreadSetup.Native })
        {
            // Every static constructor runs on the first thread, before Main and before any other thread exists: nothing asks whether one has run, and no thread waits for one.
            string every = Generated("Threads/ThreadBasics", threads);
            Assert.Matches(@"\n    Slow__cctor\(\);\n(    \w+__cctor\(\);\n)*    (\w+ = )?Program_Main\(", every);
            foreach (string sign in new[] { "CS2X_CCTOR", "cs2x_cctor", "__cctor_state", "__cctor_run" })
            {
                Assert.False(every.Contains(sign, StringComparison.Ordinal), $"A program with threads ({threads}) contains '{sign}'.");
            }
        }

        string text = Generated("Threads/ThreadBasics", ThreadSetup.Nested);

        // [ThreadStatic] fields are members of one struct, reached through the running thread's copy.
        Assert.Contains("struct cs2x_thread_static_fields\n{\n", text);
        Assert.Contains("((struct cs2x_thread_static_fields*)cs2x_thread_statics)->Program_t_counter", text);
        Assert.DoesNotMatch(@"\ncs2x_int32 Program_t_counter", text);
        Assert.Contains("cs2x_threads_init(((const cs2x_type*)&System_Threading_Thread__vt), sizeof(struct cs2x_thread_static_fields));\n", text);

        // main waits for the foreground threads after Main has returned.
        Assert.Contains("    cs2x_threads_exit();\n", text);
    }

    // ---- The analyzer ----------------------------------------------------------------------------------

    private static ImmutableArray<Diagnostic> Analyze(string source)
    {
        string[] platform = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator);
        CSharpCompilation compilation = CSharpCompilation.Create(
            "Analyzed",
            new[] { CSharpSyntaxTree.ParseText(source) },
            platform.Select(path => (MetadataReference)MetadataReference.CreateFromFile(path)),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        Assert.Empty(compilation.GetDiagnostics().Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error));
        return compilation.WithAnalyzers(CAnalyzers.Create().ToImmutableArray()).GetAnalyzerDiagnosticsAsync().GetAwaiter().GetResult();
    }

    [Fact]
    public void Lock_is_accepted_and_a_ref_struct_is_still_rejected()
    {
        const string source = """
            public static class Program
            {
                private static readonly object s_gate = new object();
                private static readonly System.Threading.Lock s_lock = new System.Threading.Lock();
                private static int s_count;

                public static void Run()
                {
                    lock (s_gate)
                    {
                        s_count++;
                    }
                    lock (s_lock) s_count++;
                    using (s_lock.EnterScope())
                    {
                        s_count++;
                    }
                }
            }

            namespace Mine
            {
                public sealed class Lock
                {
                    public ref struct Scope
                    {
                        public int Value;
                    }
                }
            }
            """;

        ImmutableArray<Diagnostic> diagnostics = Analyze(source);

        // CS2X1013, which once rejected "lock", is retired.
        Assert.DoesNotContain(diagnostics, candidate => candidate.Id == "CS2X1013");
        int run = source.IndexOf("public static void Run()", StringComparison.Ordinal);
        int mine = source.IndexOf("namespace Mine", StringComparison.Ordinal);
        Assert.DoesNotContain(diagnostics, candidate => candidate.Location.SourceSpan.Start >= run && candidate.Location.SourceSpan.Start < mine);

        // System.Threading.Lock.Scope of the core library is the one ref struct there is; a type of the same name elsewhere is not it.
        Diagnostic refStruct = Assert.Single(diagnostics, candidate => candidate.Location.SourceSpan.Start >= mine);
        Assert.Equal("CS2X1017", refStruct.Id);
        Assert.Equal(DiagnosticSeverity.Error, refStruct.Severity);
    }
    // ---- Stopping real threads for a collection ----------------------------------------------------

    /// <summary>
    /// How PortableGC stops the real threads of a program for a collection is the platform's.
    /// Windows suspends them, and generated code is what it is without threads. No hosted
    /// platform can suspend a thread: there the threads are asked to stop, generated code polls
    /// in its loops, and what a stopped thread holds is found the platform's way (a shadow stack
    /// for WebAssembly, the stack with the registers stored on it for Native Client).
    /// </summary>
    [Theory]
    [InlineData("win-10 x64", false, false)]
    [InlineData("wasm-2.0", true, true)]
    [InlineData("nacl-37 x64", true, false)]
    [InlineData("nacl-37 x86", true, false)]
    [InlineData("pnacl-37", true, false)]
    public void Real_threads_stop_for_a_collection_by_being_asked_where_the_system_cannot_suspend_them(string name, bool asked, bool shadow)
    {
        // PortableGC, whatever collector the test run asks for: this is how it stops threads.
        var options = new CEmitterOptions { OutputMode = COutputMode.MultipleFiles, Platform = TestEnvironment.FindPlatform(name)!, GarbageCollector = CEmitter.PortableCollector };
        ThreadSetup.Native.Apply(options);
        CCompileResult compiled = CCompiler.Compile(
            TestEnvironment.ProgramDirectory("Threads/ThreadGarbage"), Path.Combine(TestEnvironment.ArtifactsDirectory, "ThreadGarbage-stopping-" + TestEnvironment.PathName(name)), options);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        Assert.Equal(CThreadModel.Native, compiled.Emit!.ThreadModel);
        Assert.Equal(asked, compiled.Emit.Defines.Contains(CEmitter.CooperativeThreadsDefine));
        Assert.Equal(shadow, compiled.Emit.Defines.Contains(CEmitter.ShadowStackDefine));

        string generated = string.Join("\n", Files(compiled, runtime: false).Values);
        Assert.Equal(asked, generated.Contains("yield_count", StringComparison.Ordinal));
        Assert.Equal(shadow, generated.Contains("CS2X_SHADOW_PUSH", StringComparison.Ordinal));

        // A program whose threads are suspended has nothing of the other way in its runtime (CEmitter.WithoutFeatureParts).
        string runtime = string.Join("\n", Files(compiled, runtime: true).Where(file => file.Key.StartsWith("cs2x_", StringComparison.Ordinal)).Select(file => file.Value));
        Assert.Equal(asked, runtime.Contains("cs2x_gc_stop_wanted", StringComparison.Ordinal));
        Assert.Equal(asked, runtime.Contains("cs2x_gc_wait(cs2x_os_event_wait", StringComparison.Ordinal));
        Assert.Contains(asked ? "pthread_mutex_lock(&cs2x_gc_mutex)" : "__stdcall SuspendThread(", runtime);
    }
}
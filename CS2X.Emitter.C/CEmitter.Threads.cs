using CS2X.Core.Projects;
using CS2X.Core.Platforms;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.C;

// -------------------------------------------------------------------------------------------------
// Threads
//
// What a program gets depends on the program first (IRProgram.CanStartThreads and
// UsesThreadingRuntime, both found by the loader) and on the platform and the options second:
//
//   the program                                    what is emitted
//   uses nothing native of System.Threading        exactly what was emitted before threads existed:
//                                                  no thread runtime, no macro, not one changed line
//   uses it, cannot start a thread                 the thread runtime in its smallest form
//   (Thread.CurrentThread, Lock.Enter, ...)        (CThreadModel.Nested, which then never has a second
//                                                  thread); "lock" is its body alone, statics and
//                                                  static constructors are the ordinary ones, and
//                                                  there are no yield checks
//   can start a thread                             the thread runtime of the model the platform and
//                                                  options select (SelectThreadModel), and everything
//                                                  below
//
// The models (cs2x_threads.h describes each): real threads where the platform has them
// (CThreadModel.Native), and otherwise, or when the build asks for it, emulation on one thread of
// the system (Stackful, Nested).
//
// In a program that can start a thread:
//
//   lock (x) { A }          enter; a cs2x_using_frame whose cleanup is the exit; A; exit. As with
//                           "using", no try statement is entered: cs2x_throw exits the lock when an
//                           exception passes, and code that leaves A another way exits it there.
//   static constructors     CS2X_CCTOR_THREADED and cs2x_cctor_begin/end: a thread that needs a type
//                           another thread is initializing waits for it (cs2x_threads.h).
//   [ThreadStatic] fields   members of one struct, cs2x_thread_static_fields, of which every thread
//                           has its own zeroed copy; cs2x_thread_statics points at the running
//                           thread's. A constant initializer applies to the main thread's copy.
//   yield checks            emulated threads, and real threads that stop for a collection when
//                           they are asked (CooperativeThreads); see "Yield checks" below.
//
// And with real threads only:
//
//   Interlocked, Volatile   a call is the atomic operation the method names ([CS2X.NativeAtomic],
//                           IRMethod.AtomicName), a macro of cs2x_threads.h for an instruction of
//                           the processor, in place of the method's C# body.
//   volatile fields         read and written through macros; see "volatile fields" below.
//   the collector           threads start through it (cs2x_gc_<name>_threads.c), and BoehmGC is
//                           built for threads (CEmitResult.CollectorDefines; PortableGC is part
//                           of the program and needs no build of its own).
//
// Emulated builds are the one place where behaving like the real thing comes before speed. A
// build with real threads puts speed first again: no yield checks (where the system can stop a
// thread for a collection; elsewhere they are the polls of CooperativeThreads), and the static constructor
// checks (see "Static constructors") only when asked for.
// -------------------------------------------------------------------------------------------------
public sealed partial class CEmitter
{
    private const string ThreadsFeature = "threads";
    private const string ThreadEmulationFeature = "thread-emulation";
    private const string ThreadStacksFeature = "thread-stacks";
    private const string ThreadsNativeFeature = "threads-native";

    public const string ThreadsStackfulDefine = "CS2X_THREADS_FIBERS";
    public const string ThreadsNestedDefine = "CS2X_THREADS_NESTED";
    public const string ThreadsNativeDefine = "CS2X_THREADS_NATIVE";
    public const string ThreadsDeterministicDefine = "CS2X_THREADS_DETERMINISTIC";

    /// <summary>The collector must not clear stack memory beyond the stack that runs; see cs2x_gc_boehm_stacks.c.</summary>
    public const string CollectorSmallClearStackDefine = "ALWAYS_SMALL_CLEAR_STACK";

    /// <summary>The collector is built for programs with several threads; see cs2x_gc_boehm_threads.c.</summary>
    public const string CollectorThreadsDefine = "GC_THREADS";

    /// <summary>Every thread allocates small objects from lists of its own, without the collector's lock.</summary>
    public const string CollectorThreadLocalAllocDefine = "THREAD_LOCAL_ALLOC";

    private const string ThreadStaticsStruct = "cs2x_thread_static_fields";

    private readonly CThreadModel _threadModel;

    /// <summary>True when the program can start a thread: only then does anything in generated code differ.</summary>
    private readonly bool _threaded;

    /// <summary>True when the threads of the program are real ones: they run at the same time, and nothing has to hand over.</summary>
    private bool NativeThreads => _threadModel == CThreadModel.Native;

    /// <summary>
    /// True when the real threads of the program stop for a collection because the collector
    /// asks them to, and not because the system suspends them: PortableGC on a platform whose
    /// system cannot suspend a thread (every hosted platform), or with a shadow stack, where a
    /// thread can only be stopped at a point where everything it holds is in its frames
    /// (cs2x_gc_portable.h, "Real threads that stop when they are asked").
    /// </summary>
    private bool CooperativeThreads => Portable && NativeThreads && (_shadow || !_settings.HasThreadSuspend);

    /// <summary>
    /// True when generated code has yield checks: the program can start a thread and its threads
    /// are emulated. A program whose real threads stop when the collector asks them to has them
    /// too: there a check is the poll where a thread stops for a collection that another thread
    /// wants.
    /// </summary>
    private bool Yields => _threaded && (!NativeThreads || CooperativeThreads);

    /// <summary>
    /// True when code of a type that can run while another thread runs the type's static
    /// constructor waits for it (see "Static constructors"): always with emulated threads, with
    /// real threads only when the build asks for it (CEmitterOptions.StaticConstructorChecks).
    /// </summary>
    private bool StaticConstructorChecks => _threaded && (!NativeThreads || _options.StaticConstructorChecks);

    /// <summary>The [ThreadStatic] fields of a program that can start a thread; empty otherwise (they are ordinary statics then).</summary>
    private readonly List<IRField> _threadStatics;

    private HashSet<IRMethod>? _recursiveMethods;
    private HashSet<IRMethod>? _unguardedDelegateTargets;

    private CThreadModel SelectThreadModel()
    {
        if (!_program.UsesThreadingRuntime && !_program.CanStartThreads) return CThreadModel.None;

        // No second thread can exist: the runtime only has to answer for the main thread.
        if (!_program.CanStartThreads) return CThreadModel.Nested;

        Platform platform = _settings.Platform;
        switch (_options.ThreadEmulation)
        {
            case CThreadEmulation.Stackful:
                if (!_settings.HasStackSwitch)
                {
                    throw new CEmitException(
                        $"Thread emulation with a stack per thread (--thread-emulation=stackful) is not available for platform '{platform.Name}': " +
                        "the C runtime has no stack switch for it. Use --thread-emulation=nested, or --thread-emulation to get the best there is.");
                }
                return CThreadModel.Stackful;

            case CThreadEmulation.Nested:
                return CThreadModel.Nested;

            case CThreadEmulation.Best:
                return _settings.HasStackSwitch ? CThreadModel.Stackful : CThreadModel.Nested;

            default:
                if (_settings.Threads == ThreadSupport.Preemptive)
                {
                    if (_settings.HasNativeThreads) return CThreadModel.Native;

                    // Deferred: the native thread runtime is written for Windows and for the hosted
                    // platforms (cs2x_threads_native.c); its POSIX part is not tested on another
                    // system yet. Until then such a program says so.
                    throw new CEmitException(
                        $"The program starts threads (System.Threading.Thread.Start), and real threads are not implemented yet for platform '{platform.Name}'. " +
                        "Build it with --thread-emulation, which runs every thread of the program on one thread of the system.");
                }
                return _settings.HasStackSwitch ? CThreadModel.Stackful : CThreadModel.Nested;
        }
    }

    /// <summary>Adds the native files of a feature of the core libraries to those of the program.</summary>
    private void AddNativeFeature(ProjectInfo project, string name, List<string> headers, List<string> sources, List<string> collectorSources)
    {
        bool found = false;
        foreach (ProjectInfo dependency in project.GetBuildOrder())
        {
            if (!dependency.NativeFeatures.TryGetValue(name, out NativeFeature? feature)) continue;
            found = true;
            _nativeFeatures.Add(name);
            headers.AddRange(feature.Headers);
            sources.AddRange(feature.Sources);
            if (feature.GCSources.TryGetValue(_options.GarbageCollector, out List<string>? files)) collectorSources.AddRange(files);
            else if (feature.GCSources.Count > 0)
            {
                throw new CEmitException($"The native runtime feature '{name}' has no part for garbage collector '{_options.GarbageCollector}'.");
            }
        }
        if (!found)
        {
            throw new CEmitException($"The program needs the native runtime feature '{name}', and no referenced core library provides it (CS2XNative items with Feature=\"{name}\").");
        }
    }

    private void AddThreadSettings(CEmitResult result)
    {
        result.ThreadModel = _threadModel;
        switch (_threadModel)
        {
            case CThreadModel.Stackful:
                result.Defines.Add(ThreadsStackfulDefine);
                if (!Portable) result.CollectorDefines.Add(CollectorSmallClearStackDefine);
                break;
            case CThreadModel.Nested:
                result.Defines.Add(ThreadsNestedDefine);
                break;
            case CThreadModel.Native:
                result.Defines.Add(ThreadsNativeDefine);
                if (!Portable)
                {
                    result.CollectorDefines.Add(CollectorThreadsDefine);
                    result.CollectorDefines.Add(CollectorThreadLocalAllocDefine);
                }
                return;
            default:
                return;
        }
        if (!_threaded) return;
        if (_options.DeterministicThreads) result.Defines.Add(ThreadsDeterministicDefine);
        if (_options.YieldInterval > 0) result.Defines.Add("CS2X_YIELD_INTERVAL=" + _options.YieldInterval.ToString(System.Globalization.CultureInfo.InvariantCulture));
    }

    /// <summary>The line of the file comment that says how threads run, or null for a program without the thread runtime.</summary>
    private string? ThreadComment()
    {
        if (_threadModel == CThreadModel.None) return null;
        if (!_threaded) return "Threads: the program cannot start one, so it has none of what threads cost.";
        if (NativeThreads)
        {
            return "Threads: threads of the system, which run at the same time."
                + (_options.StaticConstructorChecks ? " Built with: static constructor checks." : "");
        }
        string text = _threadModel == CThreadModel.Stackful
            ? "Threads: emulated on one thread of the system, each with a stack of its own (fibers)."
            : "Threads: emulated on one thread of the system without stack switching (nested).";
        return _options.DeterministicThreads ? text + " They take turns by count, not by the clock." : text;
    }

    // ---------------------------------------------------------------------------------------------
    // [ThreadStatic] fields
    // ---------------------------------------------------------------------------------------------

    private bool IsThreadStaticField(IRField field) => _threaded && field.IsThreadStatic;

    // ---------------------------------------------------------------------------------------------
    // volatile fields
    //
    // Where threads are real a C# volatile field is read and written through CS2X_VOLATILE_READ
    // and CS2X_VOLATILE_WRITE (cs2x_threads.h; Load and Store in CEmitter.Expressions.cs), which
    // make every access a volatile or an atomic one, in the order C# promises between the field
    // and the ordinary fields around it; C's volatile alone does not keep that order. (For
    // Visual C++ on ARM see CBuilder.ThreadOptions.)
    //
    // The member or variable itself is declared without "volatile". The macros do not need it:
    // each casts the place to what it reads or writes. And C# takes "ref" of such a field
    // (Interlocked, Volatile, any method), for which the callee has a plain pointer: with a
    // volatile member that needs a cast that drops the qualifier, and using an object that is
    // defined volatile through a plain pointer is undefined in C. As it is, the address is
    // taken as it is, and the casts in the macros only add the qualifier, which C allows.
    //
    // Everywhere else it is an ordinary field: with one thread running at a time every read
    // sees the last write anyway, and the compiler is free to keep the field in a register.
    // ---------------------------------------------------------------------------------------------

    private bool IsVolatileField(IRField field) => NativeThreads && field.IsVolatile;

    /// <summary>The C type a field is declared with: never volatile, also for a C# volatile field (above).</summary>
    private string FieldCType(IRField field) => CType(field.Type);

    /// <summary>The C lvalue of a [ThreadStatic] field: the member of the running thread's copy.</summary>
    private string ThreadStaticPlace(IRField field)
    {
        return $"((struct {ThreadStaticsStruct}*)cs2x_thread_statics)->{_names.StaticField(field)}";
    }

    private void WriteThreadStaticsStruct(CWriter w)
    {
        if (_threadStatics.Count == 0) return;
        w.Comment("[ThreadStatic] fields: every thread has its own copy of this struct (cs2x_thread_statics)");
        w.Line($"struct {ThreadStaticsStruct}");
        w.Open();
        if (Portable) w.Line("cs2x_object cs2x_header; /* its type record says where the references are */");
        foreach (IRField field in _threadStatics) w.Line($"{FieldCType(field)} {_names.StaticField(field)};");
        w.Close(";");
        w.Line();
    }

    /// <summary>
    /// A constant initializer of a [ThreadStatic] field. C# runs it once, on the thread that
    /// initializes the type; here that is the main thread, at startup.
    /// </summary>
    private void DeferThreadStaticInitializers()
    {
        foreach (IRField field in _threadStatics)
        {
            if (field.ConstantInitializer != null) _deferredStaticInitializers.Add($"{ThreadStaticPlace(field)} = {Literal(field.ConstantInitializer)};");
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Startup
    // ---------------------------------------------------------------------------------------------

    /// <summary>The call that sets up the thread runtime, for main; after cs2x_runtime_init and before anything else.</summary>
    private void WriteThreadsInit(CWriter w)
    {
        if (_threadModel == CThreadModel.None) return;
        IRType? thread = _types.FirstOrDefault(type => type.NativeName == "cs2x_thread" && HasTypeInfo(type));
        string size = _threadStatics.Count > 0 ? $"sizeof(struct {ThreadStaticsStruct})" : "0";
        if (Portable && _threadStatics.Count > 0) w.Line($"cs2x_thread_statics_type = &{ThreadStaticsType};");
        w.Line($"cs2x_threads_init({(thread != null ? TypeInfo(thread) : "NULL")}, {size});");
    }

    /// <summary>cs2x_thread_run: what the thread runtime calls on a new thread.</summary>
    private void WriteThreadHook(CWriter w)
    {
        if (_threadModel == CThreadModel.None) return;
        IRMethod? entry = _program.ThreadEntry;
        w.Line("void cs2x_thread_run(cs2x_thread* thread)");
        w.Open();
        if (entry != null && HasBody(entry) && entry.Parameters.Count == 1)
        {
            if (HasStaticConstructor(entry.DeclaringType)) w.Line(StaticConstructorTrigger(entry.DeclaringType) + ";");
            w.Line($"{_names.Method(entry)}(({CType(entry.Parameters[0].Type)})thread);");
        }
        else
        {
            w.Line("(void)thread;");
            w.Line($"cs2x_fatal({CString("a thread was started in a program that cannot start one")});");
        }
        w.Close();
        w.Line();
    }

    // ---------------------------------------------------------------------------------------------
    // lock
    //
    //   lock (x) { A }
    //
    // becomes, in a program that can start a thread (t is the temporary the loader put x in),
    //
    //   {
    //       cs2x_using_frame f;
    //       cs2x_lock_enter(t);                      (cs2x_monitor_enter((cs2x_object*)t) for an object that is not a Lock)
    //       f.link.previous = cs2x_try_top;
    //       f.link.cleanup = cs2x_lock_exit_cleanup; (cs2x_monitor_exit_cleanup)
    //       f.resource = (void*)t;
    //       cs2x_try_top = &f.link;
    //       A
    //       cs2x_try_top = f.link.previous;
    //       cs2x_lock_exit(t);
    //   }
    //
    // and A alone in a program that cannot, where nothing can contend for the lock. The one
    // exception is a program that looks at who holds a lock (Monitor.Wait, Pulse, PulseAll and
    // IsEntered, Lock.IsHeldByCurrentThread; IRProgram.ObservesLocks): its locks are taken.
    // ---------------------------------------------------------------------------------------------

    private void Lock(IRLock statement)
    {
        if (!_threaded && !_program.ObservesLocks)
        {
            Statements(statement.Body.Statements);
            return;
        }

        var effects = new List<string>();
        string resource = ValueCore(statement.Resource, effects);
        Flush(effects);
        Safepoint();

        string enter, exit, cleanup;
        if (statement.IsLockObject)
        {
            // "lock" on a null Lock is a NullReferenceException in .NET (it calls EnterScope on it).
            string entered = _options.NullChecks ? $"CS2X_NOT_NULL({resource})" : resource;
            enter = $"cs2x_lock_enter({entered});";
            exit = $"cs2x_lock_exit({resource});";
            cleanup = "cs2x_lock_exit_cleanup";
        }
        else
        {
            string argument = AsObject(statement.Resource.Type, resource);
            enter = $"cs2x_monitor_enter({argument});";
            exit = $"cs2x_monitor_exit({argument});";
            cleanup = "cs2x_monitor_exit_cleanup";
        }

        string frame = UniqueLocal(_fn.Scope, "frame");
        _fn.Body.Open();
        Line($"cs2x_using_frame {frame};");
        Line(enter);
        Line($"{frame}.link.previous = cs2x_try_top;");
        Line($"{frame}.link.cleanup = {cleanup};");
        Line($"{frame}.resource = (void*){resource};");
        Line($"cs2x_try_top = &{frame}.link;");

        var entry = new TryEntry { Frame = frame, FrameActive = true, Exit = exit };
        _fn.TryStack.Add(entry);
        Statements(statement.Body.Statements);
        _fn.TryStack.Remove(entry);

        Line($"cs2x_try_top = {frame}.link.previous;");
        Line(exit);
        _fn.Body.Close();
    }

    // ---------------------------------------------------------------------------------------------
    // Static constructors
    // ---------------------------------------------------------------------------------------------

    private void WriteThreadedStaticConstructorRun(CWriter w, IRType type)
    {
        w.Comment($"Runs the static constructor of {type.FullName} once. A thread that comes here while another thread runs it waits (cs2x_cctor_begin); a cycle sees partly initialized statics, as in .NET.");
        w.Line($"{_linkage}int {_names.StaticConstructorRun(type)}(void)");
        w.Open();
        w.Line("cs2x_cctor_frame frame;");
        w.Line($"if (cs2x_cctor_begin(&{_names.StaticConstructorState(type)}, &frame))");
        w.Open();
        w.Line($"{_names.Method(type.StaticConstructor!)}();");
        w.Line("cs2x_cctor_end(&frame);");
        w.Close();
        w.Line("return 1;");
        w.Close();
        w.Line();
    }

    /// <summary>
    /// Code of a type runs without asking whether the type's static constructor has run: whoever
    /// called it from outside has asked. With threads there are two ways in that nobody guards,
    /// and both are opened by the static constructor itself (or by what it calls) while it still
    /// runs:
    ///
    ///   - a delegate is made from a static method of the type, and another thread invokes it;
    ///   - an object of the type is handed to another thread, which calls an instance method.
    ///
    /// What .NET does with that other thread was measured on .NET 10 (the program is
    /// Tests/ThreadOptions/StaticConstructorWait), and it depends on how the type is written:
    ///
    ///   - With a declared static constructor the thread waits where it calls a static method or
    ///     a constructor of the type. It does not wait where it reads or writes a static field:
    ///     it sees the field as the static constructor has left it so far.
    ///   - With initializers only the thread waits where it reads or writes a static field.
    ///
    /// With the static constructor checks (StaticConstructorChecks) CS2X does the same:
    ///
    ///   - a static method that a delegate is made from asks on entry (these are those methods);
    ///   - an instance method asks at those places, as code outside the type does
    ///     (NeedsStaticConstructor). It does not ask on entry: that would make a thread wait
    ///     that .NET lets run, and a static constructor that waits for that thread would then
    ///     never end.
    ///
    /// Two differences from .NET remain, both on the side of waiting. In a type with initializers
    /// only, .NET lets the other thread call a static method or a constructor and makes it wait
    /// at the first static field in there; CS2X makes it wait at the call, because the code
    /// called does not ask. And .NET only makes a call wait when the method called has never run
    /// before; CS2X does not keep track of that.
    ///
    /// An emulated build always has these checks, because behaving like real threads comes first
    /// there. A build with real threads has them only when it asks for them
    /// ("cs2x --static-constructor-checks"): speed comes first, the checks cost a test at those
    /// places in instance methods of types with a static constructor, and only a static
    /// constructor that lets its type out before it has finished can tell the difference.
    /// Without them such code goes on with the statics as they are at that moment.
    /// </summary>
    private HashSet<IRMethod> UnguardedDelegateTargets()
    {
        if (_unguardedDelegateTargets != null) return _unguardedDelegateTargets;
        var result = new HashSet<IRMethod>();
        foreach (IRMethod method in _types.SelectMany(type => type.Methods))
        {
            if (!HasBody(method)) continue;
            foreach (IRExpression expression in IRWalk.AllExpressions(method.Body))
            {
                // A delegate made outside the type asks there; that does not help when the thread
                // that makes it is the one that runs the static constructor.
                if (expression is IRDelegateCreation { Target: null, Method: { IsStatic: true } target } && HasStaticConstructor(target.DeclaringType)) result.Add(target);
            }
        }
        _unguardedDelegateTargets = result;
        return result;
    }

    /// <summary>
    /// The line a function starts with when it must make sure its own type is initialized, or null:
    /// an instance method of a value type with a declared static constructor, in every program
    /// (C# runs the static constructor at the first call of such a method, and a value needs no
    /// constructor); and, with the static constructor checks, a static method that a delegate is
    /// made from.
    /// </summary>
    private string? OwnStaticConstructorTrigger(IRMethod method)
    {
        IRType type = method.DeclaringType;
        if (!HasStaticConstructor(type) || ReferenceEquals(method, type.StaticConstructor)) return null;
        string trigger = StaticConstructorTrigger(type) + ";";
        if (!method.IsStatic)
        {
            return method.HasThis && method.Kind != IRMethodKind.Constructor && type.IsValueType && type.HasExplicitStaticConstructor ? trigger : null;
        }
        return StaticConstructorChecks && UnguardedDelegateTargets().Contains(method) ? trigger : null;
    }

    // ---------------------------------------------------------------------------------------------
    // Yield checks
    //
    // An emulated thread only stops running where it calls into the thread runtime, so generated
    // code calls it regularly; cs2x_threads.h describes what the runtime then does. Only a program
    // that can start a thread has yield checks. Three forms, each the cheapest that was measured
    // for its place (see the threads proposal, "Yield checks"):
    //
    //  1. A loop counts its rounds down in a local of the function, at the start of every round
    //     (a "continue" must not skip it):
    //
    //         if (--yield_count <= 0) { yield_count = CS2X_YIELD_INTERVAL; cs2x_yield_check(); }
    //
    //     The local lives in a register, so this is a decrement and a branch that is never taken
    //     1023 times out of 1024. A backward goto is a loop and gets the same line.
    //
    //  2. A counted loop,
    //
    //         for (...; i < n; i++) { A }
    //
    //     where i is an int local, n is a constant, an int local or parameter, or the Length of
    //     an array or string held in a local or parameter, and A assigns neither, is split into
    //     runs so that A's loop has no check in it at all and stays as it was (it can still be
    //     unrolled or vectorized):
    //
    //         for (; i < n;)
    //         {
    //             cs2x_int32 run_end = ((cs2x_uint32)n - (cs2x_uint32)i > CS2X_YIELD_INTERVAL) ? i + CS2X_YIELD_INTERVAL : n;
    //             yield_count -= (int)(run_end - i);
    //             for (; i < run_end; i++) { A }
    //             if (yield_count <= 0) { yield_count = CS2X_YIELD_INTERVAL; cs2x_yield_check(); }
    //         }
    //
    //     A "break" in A becomes a goto behind the outer loop.
    //
    //     Where the loop starts at a constant and ends at a constant no more than 1024 rounds
    //     later, the loop itself is not touched at all and its rounds are counted in front of it:
    //
    //         if ((yield_count -= 16) <= 0) { yield_count = CS2X_YIELD_INTERVAL; cs2x_yield_check(); }
    //         for (; i < 16; i++) { A }
    //
    //     That is one test for the whole loop, and the C compiler still sees a loop whose number
    //     of rounds it knows. (Measured: Clang vectorizes the runs of a split loop as it does
    //     the plain loop. GCC at -O2 does not vectorize a single loop whose number of rounds it
    //     does not know, split or not, so splitting takes nothing from a loop over an array of
    //     any length there; it does take away GCC's vectorizing of a loop that ends at a
    //     constant, and of a loop around the split one.)
    //
    //  3. The local starts full in every call, so by itself it would never run out in a function
    //     whose loops are short, however often the function is called. Two things close that:
    //     a function with a loop gives the rounds it has counted to a global count when it
    //     returns (CS2X_YIELD_FLUSH: a subtraction in memory, once per call and not per round),
    //     and a function that can call itself, directly or through others, counts its calls in
    //     that global (CS2X_YIELD_ENTRY), because recursion is a loop without a loop statement.
    //
    // With these, the number of loop rounds and recursive calls between two checks is bounded by
    // CS2X_YIELD_INTERVAL times one more than the number of functions with loops that are on the
    // stack. An exception that leaves a function takes its count with it; that only delays a check.
    // ---------------------------------------------------------------------------------------------

    /// <summary>The countdown local of the function being emitted, declared when first used.</summary>
    private string YieldCounter()
    {
        Safepoint();
        return _fn.YieldCounter ??= UniqueLocal(_fn.Scope, "yield_count");
    }

    /// <summary>Form 1: the check at the start of a loop round.</summary>
    private void YieldCheck()
    {
        string counter = YieldCounter();
        Line($"if (--{counter} <= 0) {{ {counter} = CS2X_YIELD_INTERVAL; cs2x_yield_check(); }}");
    }

    /// <summary>Form 3: before the function returns, the rounds its loops counted go to the global count.</summary>
    private void YieldFlush()
    {
        if (Yields && _fn.YieldCounter != null) Line($"CS2X_YIELD_FLUSH({_fn.YieldCounter});");
    }

    /// <summary>The parts of a counted loop (form 2), or null when the loop is not one.</summary>
    private (IRLocal Index, IRExpression Bound)? CountedLoop(IRFor loop)
    {
        if (loop.Condition is not IRBinary { Operator: IRBinaryOperator.LessThan, Left: IRLocalReference index, Right: { } bound }) return null;
        if (!IsInt32(index.Type) || !IsInt32(bound.Type)) return null;
        if (loop.Increments.Count != 1) return null;
        if (loop.Increments[0] is not IRIncrement { IsDecrement: false, Target: IRLocalReference incremented } || !ReferenceEquals(incremented.Local, index.Local)) return null;

        // The bound must be something the body cannot change.
        object? boundVariable;
        switch (bound)
        {
            case IRLiteral:
                boundVariable = null;
                break;
            case IRLocalReference local:
                boundVariable = local.Local;
                break;
            case IRParameterReference { Parameter.IsByReference: false } parameter:
                boundVariable = parameter.Parameter;
                break;
            case IRFieldAccess { Field: { NativeName: "length", DeclaringType.NativeName: "cs2x_array" or "cs2x_string" }, Instance: { } holder }:
                // The length of an array or a string never changes; the variable that holds it must not either.
                if (holder is IRLocalReference holderLocal) boundVariable = holderLocal.Local;
                else if (holder is IRParameterReference { Parameter.IsByReference: false } holderParameter) boundVariable = holderParameter.Parameter;
                else return null;
                break;
            default:
                return null;
        }

        foreach (IRStatement statement in IRWalk.StatementsAndSelf(loop.Body))
        {
            switch (statement)
            {
                case IRLocalDeclaration declaration when ReferenceEquals(declaration.Local, index.Local) || ReferenceEquals(declaration.Local, boundVariable):
                    return null;
                case IRTry tryStatement:
                    foreach (IRCatch handler in tryStatement.Catches)
                    {
                        if (ReferenceEquals(handler.Local, index.Local) || ReferenceEquals(handler.Local, boundVariable)) return null;
                    }
                    break;
            }
        }
        foreach (IRExpression expression in IRWalk.TopLevelExpressions(loop.Body))
        {
            if (IRWalk.Writes(expression, index.Local)) return null;
            if (boundVariable != null && IRWalk.Writes(expression, boundVariable)) return null;
        }
        return (index.Local, bound);
    }

    private static bool IsInt32(IRType type) => type.Kind == IRTypeKind.Primitive && type.Primitive == IRPrimitive.Int32;

    /// <summary>True when the statement contains a "break" that leaves the loop the statement is the body of.</summary>
    private static bool HasOwnBreak(IRStatement? statement)
    {
        switch (statement)
        {
            case IRBreak:
                return true;
            case IRBlock block:
                return block.Statements.Any(HasOwnBreak);
            case IRIf conditional:
                return HasOwnBreak(conditional.WhenTrue) || HasOwnBreak(conditional.WhenFalse);
            case IRTry tryStatement:
                return HasOwnBreak(tryStatement.Body) || tryStatement.Catches.Any(handler => HasOwnBreak(handler.Body)) || HasOwnBreak(tryStatement.Finally);
            case IRUsing usingStatement:
                return HasOwnBreak(usingStatement.Body);
            case IRLock lockStatement:
                return HasOwnBreak(lockStatement.Body);
            default:
                // Loops and switch statements have their own "break".
                return false;
        }
    }

    /// <summary>
    /// The most rounds a counted loop can have and still be counted in one go, in front of the
    /// loop. It is the default of CS2X_YIELD_INTERVAL, so such a loop at most doubles the rounds
    /// between two checks.
    /// </summary>
    private const int ShortLoopLimit = 1024;

    /// <summary>
    /// The number of rounds of a counted loop that starts at a constant and ends at a constant,
    /// when there are few enough to count them at once (0 when the loop never runs); null for
    /// any other loop.
    /// </summary>
    private static int? ShortLoopRounds(IRFor loop, IRLocal index, IRExpression bound)
    {
        if (bound is not IRLiteral { Value: int end }) return null;
        if (loop.Initializers.Count != 1) return null;
        int start;
        switch (loop.Initializers[0])
        {
            case IRLocalDeclaration { Initializer: IRLiteral { Value: int value } } declaration when ReferenceEquals(declaration.Local, index):
                start = value;
                break;
            case IRExpressionStatement { Expression: IRAssignment { Target: IRLocalReference target, Value: IRLiteral { Value: int value } } } when ReferenceEquals(target.Local, index):
                start = value;
                break;
            default:
                return null;
        }
        long rounds = (long)end - start;
        if (rounds > ShortLoopLimit) return null;
        return rounds < 0 ? 0 : (int)rounds;
    }

    /// <summary>Form 2 for a short loop: all its rounds are counted before it starts.</summary>
    private void ShortLoopCheck(int rounds)
    {
        if (rounds == 0) return;
        string counter = YieldCounter();
        Line($"if (({counter} -= {rounds}) <= 0) {{ {counter} = CS2X_YIELD_INTERVAL; cs2x_yield_check(); }}");
    }

    /// <summary>Form 2. The initializers of the loop have been emitted.</summary>
    private void SplitLoop(IRFor loop, IRLocal indexLocal, IRExpression boundExpression)
    {
        string index = LocalName(indexLocal);
        string bound = Value(boundExpression);
        string counter = YieldCounter();
        string end = UniqueLocal(_fn.Scope, "run_end");
        string? after = HasOwnBreak(loop.Body) ? UniqueLocal(_fn.Scope, "after_runs") : null;

        Line($"for (; {index} < {bound};)");
        _fn.Body.Open();
        Line($"cs2x_int32 {end} = ((cs2x_uint32){bound} - (cs2x_uint32){index} > CS2X_YIELD_INTERVAL) ? {index} + CS2X_YIELD_INTERVAL : {bound};");
        Line($"{counter} -= (int)({end} - {index});");
        Line($"for (; {index} < {end}; {index}++)");
        Loop(loop.Body, yieldCheck: false, breakLabel: after);
        Line($"if ({counter} <= 0) {{ {counter} = CS2X_YIELD_INTERVAL; cs2x_yield_check(); }}");
        _fn.Body.Close();
        if (after != null) _fn.Body.Flush(after + ": ;");
    }

    /// <summary>
    /// The methods that can call themselves, directly or through others: the members of every
    /// cycle of the call graph. The graph errs on the side of more edges: a virtual call may
    /// reach every implementation of its slot, and a delegate invocation every method a delegate
    /// is created from anywhere in the program.
    /// </summary>
    private HashSet<IRMethod> RecursiveMethods()
    {
        if (_recursiveMethods != null) return _recursiveMethods;

        var methods = new List<IRMethod>();
        var implementations = new Dictionary<IRMethod, HashSet<IRMethod>>();
        foreach (IRType type in _types)
        {
            foreach (IRMethod method in type.Methods)
            {
                if (HasBody(method)) methods.Add(method);
            }
            foreach (IRMethod method in type.VirtualTable)
            {
                if (!HasBody(method)) continue;
                IRMethod slot = method.SlotMethod ?? method;
                if (!implementations.TryGetValue(slot, out HashSet<IRMethod>? set)) implementations[slot] = set = new HashSet<IRMethod>();
                set.Add(method);
            }
        }

        IEnumerable<IRMethod> Targets(IRMethod method, bool isVirtual)
        {
            if (isVirtual && method.VirtualSlot >= 0 && implementations.TryGetValue(method.SlotMethod ?? method, out HashSet<IRMethod>? set)) return set;
            return HasBody(method) ? new[] { method } : Array.Empty<IRMethod>();
        }

        var delegateTargets = new HashSet<IRMethod>();
        foreach (IRMethod method in methods)
        {
            foreach (IRExpression expression in IRWalk.AllExpressions(method.Body))
            {
                if (expression is IRDelegateCreation creation) delegateTargets.UnionWith(Targets(creation.Method, creation.IsVirtual));
            }
        }

        var edges = new Dictionary<IRMethod, HashSet<IRMethod>>();
        foreach (IRMethod method in methods)
        {
            var callees = new HashSet<IRMethod>();
            foreach (IRExpression expression in IRWalk.AllExpressions(method.Body))
            {
                switch (expression)
                {
                    case IRCall call when call.Method.Kind == IRMethodKind.DelegateInvoke:
                        callees.UnionWith(delegateTargets);
                        break;
                    case IRCall call:
                        callees.UnionWith(Targets(call.Method, call.IsVirtual));
                        break;
                    case IRNewObject { Constructor: { } constructor }:
                        callees.UnionWith(Targets(constructor, false));
                        break;
                }
            }
            edges[method] = callees;
        }

        // Tarjan's strongly connected components, without recursion: call chains can be long.
        var result = new HashSet<IRMethod>();
        var indexOf = new Dictionary<IRMethod, int>();
        var low = new Dictionary<IRMethod, int>();
        var onStack = new HashSet<IRMethod>();
        var stack = new Stack<IRMethod>();
        var work = new Stack<(IRMethod Method, IEnumerator<IRMethod> Callees)>();
        int next = 0;

        foreach (IRMethod root in methods)
        {
            if (indexOf.ContainsKey(root)) continue;
            indexOf[root] = low[root] = next++;
            stack.Push(root);
            onStack.Add(root);
            work.Push((root, edges[root].GetEnumerator()));

            while (work.Count > 0)
            {
                (IRMethod method, IEnumerator<IRMethod> callees) = work.Peek();
                if (callees.MoveNext())
                {
                    IRMethod callee = callees.Current;
                    if (!edges.ContainsKey(callee)) continue;
                    if (!indexOf.ContainsKey(callee))
                    {
                        indexOf[callee] = low[callee] = next++;
                        stack.Push(callee);
                        onStack.Add(callee);
                        work.Push((callee, edges[callee].GetEnumerator()));
                    }
                    else if (onStack.Contains(callee))
                    {
                        low[method] = Math.Min(low[method], indexOf[callee]);
                    }
                    continue;
                }

                work.Pop();
                if (work.Count > 0)
                {
                    IRMethod caller = work.Peek().Method;
                    low[caller] = Math.Min(low[caller], low[method]);
                }
                if (low[method] != indexOf[method]) continue;

                var component = new List<IRMethod>();
                IRMethod member;
                do
                {
                    member = stack.Pop();
                    onStack.Remove(member);
                    component.Add(member);
                }
                while (!ReferenceEquals(member, method));
                if (component.Count > 1 || edges[method].Contains(method)) result.UnionWith(component);
            }
        }

        _recursiveMethods = result;
        return result;
    }
}

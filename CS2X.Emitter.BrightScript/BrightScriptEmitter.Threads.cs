using System.Globalization;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.BrightScript;

// -------------------------------------------------------------------------------------------------
// Threads
//
// A BrightScript program is one thread: what Roku has for more (the Task node of SceneGraph)
// is another program with its own variables, which shares no object with the first. And
// BrightScript has no way to switch from one stack to another. So the threads of a program are
// emulated on that one thread, in the kind of emulation that needs no stack per thread
// ("nested"): Start only queues a thread, and it runs later, to its end, on top of the stack of
// whichever thread then waits or reaches a yield check. Native/cs2x_threads.brs of the core
// library is that runtime, and it says what this kind cannot run: such a program ends with a
// report at run time, where it gets there. (The C target has the same kind for a platform
// without a stack switch, in its own source. A kind with a stack per thread needs every
// function that can wait written as a state machine; it is deferred.)
//
// What a program gets depends on the program, which the loader has looked at
// (IRProgram.CanStartThreads, ObservesLocks):
//
//   the program                     what is emitted
//   cannot start a thread and       exactly what was emitted before the emulation existed: no
//   names nothing of the thread     thread runtime, "lock" as its body alone, [ThreadStatic]
//   runtime                         fields as ordinary statics, not one changed line
//   cannot start a thread, names    the thread runtime, which then never has a second thread.
//   something of the runtime        "lock" takes its lock only when the program asks who holds
//   (Monitor.Wait, an event,        a lock (ObservesLocks). No yield checks, and statics are
//   Lock.Enter, ...)                the ordinary ones.
//   can start a thread              the thread runtime, and everything below
//
//   lock (x) { A }                  cs2x_monitor_enter(x), A, cs2x_monitor_exit(x), with the exit
//                                   as a finally block (WriteFinally). In a build without try
//                                   and catch no jump leaves A any more (IRWithoutCatch), and
//                                   the exit is one line after A.
//   lock (x), x a Lock              the same with cs2x_lock_enter(x) and cs2x_lock_exit(x).
//   static constructors             nothing: they all run on the first thread before Main, so
//                                   no thread finds a type another thread is initializing.
//   [ThreadStatic] fields           keys of one associative array for each thread, and the
//                                   global key "cs2x_ts" has the one of the running thread. A
//                                   constant initializer applies on the main thread, as on
//                                   the C target.
//   volatile fields                 ordinary fields: one thread runs at a time.
//   Interlocked, Volatile           their C# code in CS2X.CoreLib.BrightScript, which is atomic:
//                                   nothing in it calls the thread runtime.
//   yield checks                    see "Yield checks" below.
//   the end of the program          Main waits for the foreground threads (cs2x_threads_exit).
//                                   An exception nothing in a thread catches ends the program
//                                   there (cs2x_thread_main): it never reaches the code of the
//                                   thread beneath.
//
// Emulated threads are the one place where behaving like the real thing comes before speed.
// -------------------------------------------------------------------------------------------------
public sealed partial class BrightScriptEmitter
{
    private const string ThreadsFeature = "threads";

    /// <summary>How many loop rounds a function counts between two yield checks, unless the build says otherwise.</summary>
    public const int DefaultYieldInterval = 1024;

    /// <summary>True when the program can start a thread: only then does anything in the code of a method differ.</summary>
    private bool Threaded => _program.CanStartThreads;

    /// <summary>True when "lock" takes its lock: the program can start a thread, or it asks who holds a lock.</summary>
    private bool RealLocks => TakesLocks(_program);

    private static bool TakesLocks(IRProgram program) => program.CanStartThreads || program.ObservesLocks;

    /// <summary>True when the program has the thread runtime of the core library (Write decides it).</summary>
    private bool _threadsRuntime;

    private int YieldInterval => _options.YieldInterval > 0 ? _options.YieldInterval : DefaultYieldInterval;

    private HashSet<IRMethod>? _recursiveMethods;

    // ---------------------------------------------------------------------------------------------
    // [ThreadStatic] fields
    // ---------------------------------------------------------------------------------------------

    /// <summary>The key of the global associative array that has the [ThreadStatic] fields of the running thread.</summary>
    private const string ThreadStatics = "cs2x_ts";

    /// <summary>True for a static that every thread has its own copy of.</summary>
    private bool IsPerThread(IRField field) => Threaded && field.IsThreadStatic;

    /// <summary>
    /// cs2x_thread_statics: the [ThreadStatic] fields of a new thread, each at its default. A
    /// constant initializer is the value of the main thread; every other thread starts with the
    /// default, as in .NET. cs2x_thread_main: where a thread begins.
    /// </summary>
    private void WriteThreadFunctions(BrightScriptWriter w)
    {
        if (!_threadsRuntime) return;

        w.Comment("The [ThreadStatic] fields of a thread: every thread has its own.");
        w.Open("function cs2x_thread_statics(main as boolean) as object");
        w.Line("s = {}");
        var initial = new List<IRField>();
        foreach (IRType type in _types)
        {
            foreach (IRField field in type.StaticFields)
            {
                if (!IsPerThread(field)) continue;
                if (field.ConstantInitializer != null) initial.Add(field);
                if (field.Type.Kind == IRTypeKind.Struct || StoredAs(field.Type) != Stored.None) w.Line($"s.{_names.StaticField(field)} = {ZeroText(field.Type)}");
            }
        }
        if (initial.Count > 0)
        {
            w.Open("if main then");
            foreach (IRField field in initial) w.Line($"s.{_names.StaticField(field)} = {Literal(field.Type, field.ConstantInitializer!.Value).Text}");
            w.Close("end if");
        }
        w.Line("return s");
        w.Close("end function");

        // System.Threading.Thread.Run, and what the program says about an exception nothing in the thread caught.
        w.Comment("Where a thread begins. An exception nothing in it catches ends the program.");
        w.Open("sub cs2x_thread_main(thread as object)");
        if (_program.ThreadEntry is IRMethod entry && HasBody(entry))
        {
            bool catches = _tryCatch && _program.ExceptionType != null && IsEmittedClass(_program.ExceptionType);
            if (catches) w.Open("try");
            w.Line($"{_names.Method(entry)}(thread)");
            if (catches)
            {
                w.Next("catch e");
                // An error of BrightScript itself is thrown on: the device reports it.
                w.Line("if e.ex = invalid then throw e");
                if (Hook("UnhandledException", 1) is IRMethod hook) w.Line($"{_names.Method(hook)}(e.ex)");
                else w.Line("cs2x_console_error_write_line(\"Unhandled exception.\")");
                w.Line("cs2x_environment_exit(1)");
                w.Close("end try");
            }
        }
        w.Close("end sub");
    }

    // ---------------------------------------------------------------------------------------------
    // lock
    // ---------------------------------------------------------------------------------------------

    private void WriteLock(IRLock statement, PBlock block)
    {
        if (!RealLocks)
        {
            // One thread, and nobody asks who holds a lock: only the body is left. The object is
            // still evaluated: it can be an expression that does something.
            Effect(statement.Resource, block);
            StatementList(statement.Body.Statements, block);
            return;
        }

        // The lock that is entered is the one that is left, whatever the body stores where the object came from:
        // the object is in a temporary of the program (IRLock.Resource), which nothing else writes.
        string resource;
        if (statement.Resource is IRThis)
        {
            resource = "self";
        }
        else
        {
            Brs value = statement.IsLockObject ? NotNull(statement.Resource, block) : Expr(statement.Resource, block);
            if (statement.Resource is IRLocalReference { Local.IsTemporary: true } held && value.Text == LocalName(held.Local))
            {
                resource = value.Text;
            }
            else
            {
                resource = NewTemporary();
                block.Add($"{resource} = {value.Text}");
            }
        }
        string kind = statement.IsLockObject ? "cs2x_lock" : "cs2x_monitor";
        string enter = RuntimeFunction("lock", kind + "_enter");
        string exit = RuntimeFunction("lock", kind + "_exit");

        // Entered before the body: a lock that could not be entered is not left.
        block.Add($"{enter}({resource})");
        if (!_tryCatch)
        {
            // Nothing is caught in this build, and no jump leaves the body (IRWithoutCatch): the exit is one place.
            StatementList(statement.Body.Statements, block);
            block.Add($"{exit}({resource})");
            return;
        }
        WriteFinally(inner => StatementList(statement.Body.Statements, inner), after => after.Add($"{exit}({resource})"), block);
    }

    // ---------------------------------------------------------------------------------------------
    // Yield checks
    //
    // An emulated thread only stops running where it calls into the thread runtime, so the code
    // of a program that can start a thread calls it regularly; Native/cs2x_threads.brs says what
    // the runtime then does. Only such a program has yield checks. Three forms:
    //
    //  1. A loop counts its rounds down in a variable of the function, at the start of every
    //     round (a "continue" must not skip it), and calls the runtime when the count has run
    //     out, which gives the count it goes on with:
    //
    //         y1 = y1 - 1
    //         if y1 <= 0 then y1 = cs2x_yield()
    //
    //     The variable is set when the function begins ("y1 = 1024"). A backward goto is a loop
    //     and gets the same lines.
    //
    //  2. The variable starts full in every call, so by itself it would never run out in a
    //     function whose loops are short, however often the function is called. So a function
    //     with a loop gives the rounds it has counted to one count of the program where it
    //     returns, if it counted any:
    //
    //         if y1 < 1024 then cs2x_yield_flush(y1)
    //
    //     That stands where the "return" is written: after the exit of a lock the "return" was
    //     in, where the runtime can begin another thread.
    //
    //  3. A function that can call itself, directly or through others, counts its calls in that
    //     count of the program, because recursion is a loop without a loop statement:
    //
    //         cs2x_yield_entry()
    //
    // With these, the number of loop rounds and recursive calls between two checks is bounded by
    // the interval times one more than the number of functions with loops that are on the
    // stack. An exception that leaves a function takes its count with it; that only delays a check.
    // ---------------------------------------------------------------------------------------------

    /// <summary>Form 1: the check at the start of a loop round.</summary>
    private void YieldCheck(PBlock block)
    {
        if (!Threaded) return;
        string counter = _fn.YieldCounter ??= NewName("y");
        block.Add($"{counter} = {counter} - 1");
        block.Add($"if {counter} <= 0 then {counter} = {RuntimeFunction("a loop", "cs2x_yield")}()");
    }

    /// <summary>Form 2: before the function returns, the rounds its loops counted go to the count of the program.</summary>
    private void YieldFlush(PBlock block)
    {
        if (_fn.YieldCounter == null) return;
        string interval = YieldInterval.ToString(CultureInfo.InvariantCulture);
        block.Add($"if {_fn.YieldCounter} < {interval} then {RuntimeFunction("a return", "cs2x_yield_flush")}({_fn.YieldCounter})");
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

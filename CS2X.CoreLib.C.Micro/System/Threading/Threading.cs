namespace System.Threading
{
    // Threads for the Micro runtime: a C program without a garbage collector. The native side is
    // Native/cs2x_threads.h with cs2x_threads_native.c (real threads) or cs2x_threads.c (threads
    // emulated on one thread, for a platform that has none), which CS2X adds to a program only
    // when it uses something of this file that is native. It is this runtime's own copy.
    //
    // A program can only get a second thread through Thread.Start. CS2X sees whether that call is
    // reachable, and a program in which it is not is built without anything threads cost: no
    // yield checks, [ThreadStatic] fields that are ordinary statics, and "lock" statements that
    // are only their body.
    //
    // Who frees what, as everywhere in this runtime:
    //   - a Thread is the program's, and it keeps the delegate it was made with: Dispose() frees
    //     the delegate and the thread, once the thread has ended (after Join). A thread that is
    //     freed while it runs is a mistake nothing finds;
    //   - a Lock and an event are freed with Dispose();
    //   - what a thread allocates is the program's, whichever thread frees it. GC.Free and
    //     GC.GetLiveObjectCount may be called from every thread;
    //   - what the thread runtime allocates for itself is not counted and not the program's:
    //     the main thread (Thread.CurrentThread on it must not be freed), the [ThreadStatic]
    //     fields of a thread, which are freed when the thread ends (an object such a field
    //     refers to is the program's), and the locks of objects ("lock (x)", Monitor).
    //
    // Nothing is caught in this runtime: something a thread throws ends the program, as on the
    // first thread, and a lock that was held then is of no concern.
    //
    // Waiting for another thread: Monitor.Wait, Pulse and PulseAll on the lock of an object, and
    // the events (ManualResetEvent, AutoResetEvent, EventWaitHandle, ManualResetEventSlim).
    //
    // Not here: System.Threading.Tasks.Parallel, semaphores, Mutex, WaitHandle.WaitAll and
    // WaitAny, the thread pool, timers.
    //
    // What .NET answers with an exception when a thread uses a lock it does not hold
    // (SynchronizationLockException) is left out of a default build: such a call does nothing
    // there, and Wait returns false at once. A build with argument checks raises the exception
    // from Monitor.Wait, Pulse and PulseAll, which ends the program.

    public delegate void ThreadStart();

    public delegate void ParameterizedThreadStart(object obj);

    public static class Timeout
    {
        public const int Infinite = -1;
    }

    public class ThreadStateException : SystemException
    {
        public ThreadStateException() : base("Thread was in an invalid state for the operation being executed.") { }
        public ThreadStateException([CS2X.Keeps] string message) : base(message) { }
    }

    public class SynchronizationLockException : SystemException
    {
        public SynchronizationLockException() : base("Object synchronization method was called from an unsynchronized block of code.") { }
        public SynchronizationLockException([CS2X.Keeps] string message) : base(message) { }
    }

    /// <summary>
    /// A thread. The layout is owned by the native runtime (cs2x_thread), which keeps what the
    /// scheduler needs behind the members declared here.
    ///
    /// The thread keeps the delegate it is made with, and Dispose frees both. A name that is
    /// given to it and an argument that is passed to Start stay the program's.
    /// </summary>
    [CS2X.Native("cs2x_thread")]
    public sealed class Thread : IDisposable
    {
        // ThreadStart or ParameterizedThreadStart.
        [CS2X.Native("start")]
        private Delegate _start;

        [CS2X.Native("argument")]
        private object _argument;

        // 0 before Start, 1 until the thread's method has returned, 2 afterwards.
        [CS2X.Native("state")]
        private int _state;

        [CS2X.Native("parameterized")]
        private bool _parameterized;

        // The main thread is 1.
        private static int s_lastId = 1;

        [CS2X.Native("name")]
        public string Name { get; set; }

        [CS2X.Native("id")]
        public int ManagedThreadId { get; private set; }

        /// <summary>A program ends when its foreground threads have ended; background threads are not waited for.</summary>
        [CS2X.Native("background")]
        public bool IsBackground { get; set; }

        public Thread([CS2X.Keeps] ThreadStart start)
        {
#if CS2X_ARGUMENT_CHECKS
            if (start == null) CS2X.ArgumentChecks.ThrowNull("start");
#endif
            _start = start;
            ManagedThreadId = Interlocked.Increment(ref s_lastId);
        }

        public Thread([CS2X.Keeps] ParameterizedThreadStart start)
        {
#if CS2X_ARGUMENT_CHECKS
            if (start == null) CS2X.ArgumentChecks.ThrowNull("start");
#endif
            _start = start;
            _parameterized = true;
            ManagedThreadId = Interlocked.Increment(ref s_lastId);
        }

        public bool IsAlive
        {
            get { return _state == 1; }
        }

        /// <summary>
        /// Frees the delegate the thread was made with and the thread. Only for a thread that
        /// was never started or that has ended (Join has returned); it must not be used afterwards.
        /// </summary>
        public void Dispose()
        {
            GC.Free(_start);
            GC.Free(this);
        }

        [CS2X.Native("cs2x_thread_current")]
        public static extern Thread CurrentThread { get; }

        public void Start()
        {
#if CS2X_ARGUMENT_CHECKS
            if (_state != 0)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ThreadStateException("Thread is running or terminated; it cannot restart.");
            }
#endif
            StartNative();
        }

        public void Start([CS2X.Keeps] object parameter)
        {
#if CS2X_ARGUMENT_CHECKS
            if (!_parameterized)
            {
                CS2X.ArgumentChecks.Failed();
                throw new InvalidOperationException("The thread was created with a ThreadStart delegate that does not accept a parameter.");
            }
#endif
            _argument = parameter;
            Start();
        }

        /// <summary>Waits until the thread has ended.</summary>
        public void Join()
        {
#if CS2X_ARGUMENT_CHECKS
            if (_state == 0)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ThreadStateException("Thread has not been started.");
            }
#endif
            JoinNative();
        }

        /// <summary>Waits until the thread has ended or the time has passed; true when it has ended.</summary>
        public bool Join(int millisecondsTimeout)
        {
#if CS2X_ARGUMENT_CHECKS
            if (_state == 0)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ThreadStateException("Thread has not been started.");
            }
#endif
            return JoinNative(millisecondsTimeout);
        }

        [CS2X.Native("cs2x_thread_sleep")]
        public static extern void Sleep(int millisecondsTimeout);

        /// <summary>Lets another thread that is ready run; false when there is none.</summary>
        [CS2X.Native("cs2x_thread_yield")]
        public static extern bool Yield();

        public static void SpinWait(int iterations)
        {
            for (int i = 0; i < iterations; i++)
            {
            }
        }

        [CS2X.Native("cs2x_thread_start")]
        private extern void StartNative();

        [CS2X.Native("cs2x_thread_join")]
        private extern void JoinNative();

        [CS2X.Native("cs2x_thread_join_timeout")]
        private extern bool JoinNative(int millisecondsTimeout);

        /// <summary>
        /// Where a new thread begins: the native runtime calls this on the thread. CS2X includes
        /// it in a program exactly when the program can reach Start.
        /// </summary>
        private static void Run(Thread thread)
        {
            if (thread._parameterized) ((ParameterizedThreadStart)thread._start)(thread._argument);
            else ((ThreadStart)thread._start)();
        }
    }

    /// <summary>
    /// A lock that is an object of its own. "lock (x)" on a variable of this type enters the lock
    /// itself, which is cheaper than the lock of an arbitrary object: that one is kept in a table
    /// by the object's address (Monitor). The layout is owned by the native runtime (cs2x_lock).
    /// Dispose frees it, when no thread holds it or waits for it. (GC.Free does the same; the
    /// C# compiler warns where a Lock is passed as an object, CS9216.)
    /// </summary>
    [CS2X.Native("cs2x_lock")]
    public sealed class Lock : IDisposable
    {
        public Lock()
        {
        }

        /// <summary>Frees the lock. It must not be used afterwards.</summary>
        public void Dispose()
        {
#pragma warning disable CS9216 // the lock is freed as the object it is; nothing is locked here
            GC.Free(this);
#pragma warning restore CS9216
        }

        [CS2X.Native("cs2x_lock_enter")]
        public extern void Enter();

        [CS2X.Native("cs2x_lock_exit")]
        public extern void Exit();

        /// <summary>True when the running thread holds the lock.</summary>
        [CS2X.Native("cs2x_lock_is_held")]
        public extern bool IsHeldByCurrentThread { get; }

        public bool TryEnter()
        {
            return TryEnter(0);
        }

        [CS2X.Native("cs2x_lock_try_enter")]
        public extern bool TryEnter(int millisecondsTimeout);

        public Scope EnterScope()
        {
            Enter();
            return new Scope(this);
        }

        /// <summary>
        /// What EnterScope returns: disposing it exits the lock. The C# compiler only accepts
        /// "lock" on a Lock when this type exists and is a ref struct, which is why it is the one
        /// ref struct of CS2X. It is an ordinary struct to the C target.
        /// </summary>
        public ref struct Scope : IDisposable
        {
            private Lock _lock;

            internal Scope(Lock owner)
            {
                _lock = owner;
            }

            public void Dispose()
            {
                Lock owner = _lock;
                if (owner != null)
                {
                    _lock = null;
                    owner.Exit();
                }
            }
        }
    }

    /// <summary>The lock of any object: what "lock (x)" uses when x is not a <see cref="Lock"/>.</summary>
    public static class Monitor
    {
        [CS2X.Native("cs2x_monitor_enter")]
        public static extern void Enter(object obj);

        public static void Enter(object obj, ref bool lockTaken)
        {
            Enter(obj);
            lockTaken = true;
        }

        [CS2X.Native("cs2x_monitor_exit")]
        public static extern void Exit(object obj);

#if CS2X_ARGUMENT_CHECKS
        public static void Pulse(object obj)
        {
            if (obj == null) CS2X.ArgumentChecks.ThrowNull("obj");
            MustBeEntered(obj);
            PulseNative(obj);
        }

        public static void PulseAll(object obj)
        {
            if (obj == null) CS2X.ArgumentChecks.ThrowNull("obj");
            MustBeEntered(obj);
            PulseAllNative(obj);
        }

        public static bool Wait(object obj, int millisecondsTimeout)
        {
            if (obj == null) CS2X.ArgumentChecks.ThrowNull("obj");
            if (millisecondsTimeout < -1)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ArgumentOutOfRangeException("millisecondsTimeout");
            }
            MustBeEntered(obj);
            return WaitNative(obj, millisecondsTimeout);
        }

        private static void MustBeEntered(object obj)
        {
            if (!IsEntered(obj))
            {
                CS2X.ArgumentChecks.Failed();
                throw new SynchronizationLockException();
            }
        }


        [CS2X.Native("cs2x_monitor_pulse")]
        private static extern void PulseNative(object obj);

        [CS2X.Native("cs2x_monitor_pulse_all")]
        private static extern void PulseAllNative(object obj);

        [CS2X.Native("cs2x_monitor_wait")]
        private static extern bool WaitNative(object obj, int millisecondsTimeout);
#else
        /// <summary>
        /// Lets the thread that has waited longest in <see cref="Wait(object)"/> for this object
        /// go on, once the caller has left the lock. Nothing is kept for a thread that waits later.
        /// </summary>
        [CS2X.Native("cs2x_monitor_pulse")]
        public static extern void Pulse(object obj);

        /// <summary>Lets every thread that waits in <see cref="Wait(object)"/> for this object go on.</summary>
        [CS2X.Native("cs2x_monitor_pulse_all")]
        public static extern void PulseAll(object obj);

        /// <summary>
        /// Leaves the lock of the object, however many times the thread has entered it, waits
        /// until another thread pulses the object or the time has passed (never when negative),
        /// and enters the lock again as often as before. False when the time passed first.
        /// </summary>
        [CS2X.Native("cs2x_monitor_wait")]
        public static extern bool Wait(object obj, int millisecondsTimeout);
#endif

        public static bool Wait(object obj)
        {
            return Wait(obj, -1);
        }

        /// <summary>True when the running thread holds the lock of the object.</summary>
        [CS2X.Native("cs2x_monitor_is_entered")]
        public static extern bool IsEntered(object obj);

        public static bool TryEnter(object obj)
        {
            return TryEnter(obj, 0);
        }

        public static void TryEnter(object obj, ref bool lockTaken)
        {
            lockTaken = TryEnter(obj, 0);
        }

        [CS2X.Native("cs2x_monitor_try_enter")]
        public static extern bool TryEnter(object obj, int millisecondsTimeout);

        public static void TryEnter(object obj, int millisecondsTimeout, ref bool lockTaken)
        {
            lockTaken = TryEnter(obj, millisecondsTimeout);
        }
    }

    /// <summary>
    /// Something a thread can wait for. Of the classes .NET derives from it, CS2X has the events.
    /// They are not objects of the operating system here: an event is its object and nothing
    /// else, and Dispose frees it (so does GC.Free). It must not be used afterwards, and no
    /// thread may wait for it then.
    /// </summary>
    public abstract class WaitHandle : IDisposable
    {
        public const int WaitTimeout = 258;

        /// <summary>Waits until the handle is signaled.</summary>
        public virtual bool WaitOne()
        {
            return WaitOne(-1);
        }

        /// <summary>Waits until the handle is signaled or the time has passed (never when negative); false when the time passed first.</summary>
        public abstract bool WaitOne(int millisecondsTimeout);

        public void Dispose()
        {
            GC.Free(this);
        }
    }

    public enum EventResetMode
    {
        AutoReset = 0,
        ManualReset = 1
    }

    /// <summary>
    /// The state of an event and the three things done with it. The state is one int of the
    /// object that owns it (0 not set, 1 set); the threads that wait for it are found by its
    /// address, so an event costs no more memory than that, and nothing of the operating system.
    ///
    /// An event that resets itself gives each Set to one thread: to the one that has waited
    /// longest, or, when none waits, to the first that comes; a second Set before that is lost,
    /// as in .NET. A manual one lets every thread through that waits when it is set and every
    /// one that comes while it stays set.
    /// </summary>
    internal static class EventState
    {
        [CS2X.Native("cs2x_event_set")]
        public static extern void Set(ref int state, bool manualReset);

        [CS2X.Native("cs2x_event_reset")]
        public static extern void Reset(ref int state);

        [CS2X.Native("cs2x_event_wait")]
        public static extern bool Wait(ref int state, bool manualReset, int millisecondsTimeout);

#if CS2X_ARGUMENT_CHECKS
        public static void CheckTimeout(int millisecondsTimeout)
        {
            if (millisecondsTimeout < -1)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ArgumentOutOfRangeException("millisecondsTimeout");
            }
        }
#endif
    }

    public class EventWaitHandle : WaitHandle
    {
        private int _state;
        private readonly bool _manualReset;

        public EventWaitHandle(bool initialState, EventResetMode mode)
        {
            _state = initialState ? 1 : 0;
            _manualReset = mode == EventResetMode.ManualReset;
        }

        /// <summary>Sets the event: threads that wait for it go on. Always true.</summary>
        public bool Set()
        {
            EventState.Set(ref _state, _manualReset);
            return true;
        }

        /// <summary>Makes the event not set: threads that wait for it from now on wait. Always true.</summary>
        public bool Reset()
        {
            EventState.Reset(ref _state);
            return true;
        }

        public override bool WaitOne(int millisecondsTimeout)
        {
#if CS2X_ARGUMENT_CHECKS
            EventState.CheckTimeout(millisecondsTimeout);
#endif
            return EventState.Wait(ref _state, _manualReset, millisecondsTimeout);
        }
    }

    /// <summary>An event that stays set until it is reset: every thread that waits for it goes on.</summary>
    public sealed class ManualResetEvent : EventWaitHandle
    {
        public ManualResetEvent(bool initialState) : base(initialState, EventResetMode.ManualReset)
        {
        }
    }

    /// <summary>An event that resets itself when it has let one thread through.</summary>
    public sealed class AutoResetEvent : EventWaitHandle
    {
        public AutoResetEvent(bool initialState) : base(initialState, EventResetMode.AutoReset)
        {
        }
    }

    /// <summary>
    /// A manual event that is not a WaitHandle. In .NET it is the lighter of the two; here both
    /// are the same thing underneath, and this one saves a virtual call.
    /// </summary>
    public sealed class ManualResetEventSlim : IDisposable
    {
        private int _state;

        public ManualResetEventSlim()
        {
        }

        public ManualResetEventSlim(bool initialState)
        {
            _state = initialState ? 1 : 0;
        }

        public bool IsSet
        {
            get { return Volatile.Read(ref _state) != 0; }
        }

        public void Set()
        {
            EventState.Set(ref _state, true);
        }

        public void Reset()
        {
            EventState.Reset(ref _state);
        }

        public void Wait()
        {
            EventState.Wait(ref _state, true, -1);
        }

        public bool Wait(int millisecondsTimeout)
        {
#if CS2X_ARGUMENT_CHECKS
            EventState.CheckTimeout(millisecondsTimeout);
#endif
            return EventState.Wait(ref _state, true, millisecondsTimeout);
        }

        /// <summary>Frees the event. It must not be used afterwards.</summary>
        public void Dispose()
        {
            GC.Free(this);
        }
    }

    /// <summary>
    /// Operations that are atomic: no other thread sees or changes the variable halfway.
    ///
    /// Emulated threads run one at a time and only hand over inside a call to the native runtime
    /// or at a yield check, and these methods contain neither. So each is atomic as plain C#, and
    /// that is what a program with emulated threads, or one that cannot start a thread, gets.
    /// Where threads are real, each call is the atomic operation named by [CS2X.NativeAtomic]
    /// (an instruction of the processor; see "Atomic operations" in cs2x_threads.h).
    /// </summary>
    public static class Interlocked
    {
        [CS2X.NativeAtomic("cs2x_interlocked_increment_32")]
        public static int Increment(ref int location) { return location = (int)((uint)location + 1); }

        [CS2X.NativeAtomic("cs2x_interlocked_increment_64")]
        public static long Increment(ref long location) { return location = (long)((ulong)location + 1); }

        [CS2X.NativeAtomic("cs2x_interlocked_decrement_32")]
        public static int Decrement(ref int location) { return location = (int)((uint)location - 1); }

        [CS2X.NativeAtomic("cs2x_interlocked_decrement_64")]
        public static long Decrement(ref long location) { return location = (long)((ulong)location - 1); }

        [CS2X.NativeAtomic("cs2x_interlocked_add_32")]
        public static int Add(ref int location1, int value)
        {
            int result = (int)((uint)location1 + (uint)value);
            location1 = result;
            return result;
        }

        [CS2X.NativeAtomic("cs2x_interlocked_add_64")]
        public static long Add(ref long location1, long value)
        {
            long result = (long)((ulong)location1 + (ulong)value);
            location1 = result;
            return result;
        }

        [CS2X.NativeAtomic("cs2x_interlocked_exchange_32")]
        public static int Exchange(ref int location1, int value)
        {
            int old = location1;
            location1 = value;
            return old;
        }

        [CS2X.NativeAtomic("cs2x_interlocked_exchange_64")]
        public static long Exchange(ref long location1, long value)
        {
            long old = location1;
            location1 = value;
            return old;
        }

        [CS2X.NativeAtomic("cs2x_interlocked_exchange_ref")]
        public static T Exchange<T>(ref T location1, T value) where T : class
        {
            T old = location1;
            location1 = value;
            return old;
        }

        [CS2X.NativeAtomic("cs2x_interlocked_compare_exchange_32")]
        public static int CompareExchange(ref int location1, int value, int comparand)
        {
            int old = location1;
            if (old == comparand) location1 = value;
            return old;
        }

        [CS2X.NativeAtomic("cs2x_interlocked_compare_exchange_64")]
        public static long CompareExchange(ref long location1, long value, long comparand)
        {
            long old = location1;
            if (old == comparand) location1 = value;
            return old;
        }

        [CS2X.NativeAtomic("cs2x_interlocked_compare_exchange_ref")]
        public static T CompareExchange<T>(ref T location1, T value, T comparand) where T : class
        {
            T old = location1;
            if ((object)old == (object)comparand) location1 = value;
            return old;
        }

        [CS2X.NativeAtomic("cs2x_interlocked_read_64")]
        public static long Read(ref long location) { return location; }

        [CS2X.NativeAtomic("cs2x_memory_barrier")]
        public static void MemoryBarrier()
        {
        }
    }

    /// <summary>
    /// Reads and writes that other threads see at once. With emulated threads every read and write
    /// is; where threads are real, each is the operation named by [CS2X.NativeAtomic].
    /// </summary>
    public static class Volatile
    {
        [CS2X.NativeAtomic("cs2x_volatile_read_bool")]
        public static bool Read(ref bool location) { return location; }

        [CS2X.NativeAtomic("cs2x_volatile_read_32")]
        public static int Read(ref int location) { return location; }

        [CS2X.NativeAtomic("cs2x_volatile_read_64")]
        public static long Read(ref long location) { return location; }

        [CS2X.NativeAtomic("cs2x_volatile_read_ref")]
        public static T Read<T>(ref T location) where T : class { return location; }

        [CS2X.NativeAtomic("cs2x_volatile_write_bool")]
        public static void Write(ref bool location, bool value) { location = value; }

        [CS2X.NativeAtomic("cs2x_volatile_write_32")]
        public static void Write(ref int location, int value) { location = value; }

        [CS2X.NativeAtomic("cs2x_volatile_write_64")]
        public static void Write(ref long location, long value) { location = value; }

        [CS2X.NativeAtomic("cs2x_volatile_write_ref")]
        public static void Write<T>(ref T location, T value) where T : class { location = value; }
    }
}

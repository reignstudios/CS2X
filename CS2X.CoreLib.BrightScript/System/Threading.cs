namespace System.Threading
{
    // System.Threading for the BrightScript target. The code of a Roku channel runs on one thread,
    // and what Roku has for more (the Task node of SceneGraph) is another program that shares no
    // object with the first. So the threads of a program are emulated on that one thread, without
    // a stack of their own (Native/cs2x_threads.brs says how, and what that cannot run).
    //
    // A program can only get a second thread through Thread.Start, and CS2X sees whether that
    // call is reachable. A program in which it is not is built without anything threads cost:
    // [ThreadStatic] fields that are ordinary statics, "lock" statements that are only their
    // body (unless the program asks who holds a lock), no yield checks, and Interlocked and
    // Volatile as the C# code below. Such a program has the thread runtime only when it names
    // something of it (a lock entered by name, an event, Monitor.Wait); Thread.Sleep and
    // Thread.Yield alone are in the runtime every program has (Native/cs2x_runtime.brs).
    //
    // Emulated threads run one at a time and change only inside the thread runtime, so
    // Interlocked and Volatile are the C# code below in every program: nothing in them calls
    // the runtime.
    public delegate void ThreadStart();

    public delegate void ParameterizedThreadStart(object obj);

    public static class Timeout
    {
        public const int Infinite = -1;
    }

    public class ThreadStateException : SystemException
    {
        public ThreadStateException() : base("Thread was in an invalid state for the operation being executed.") { }
        public ThreadStateException(string message) : base(message) { }
        public ThreadStateException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class SynchronizationLockException : SystemException
    {
        public SynchronizationLockException() : base("Object synchronization method was called from an unsynchronized block of code.") { }
        public SynchronizationLockException(string message) : base(message) { }
        public SynchronizationLockException(string message, Exception innerException) : base(message, innerException) { }
    }

    /// <summary>A thread of the program. Every thread runs on the one thread a BrightScript program has (Native/cs2x_threads.brs).</summary>
    public sealed class Thread
    {
        // ThreadStart or ParameterizedThreadStart.
        private Delegate _start;

        private object _argument;

        private bool _parameterized;

        // What the runtime has for a started thread. The main thread has none: null is the main thread to the runtime.
        private object _native;

        private bool _main;

        // The main thread is 1.
        private static int s_lastId = 1;

        [ThreadStatic]
        private static Thread t_current;

        public string Name { get; set; }

        public int ManagedThreadId { get; private set; }

        /// <summary>
        /// A program ends when its foreground threads have ended; background threads are not waited for.
        /// What counts is the value when the thread is started.
        /// </summary>
        public bool IsBackground { get; set; }

        public Thread(ThreadStart start)
        {
#if CS2X_ARGUMENT_CHECKS
            if (start == null) CS2X.ArgumentChecks.ThrowNull("start");
#endif
            _start = start;
            ManagedThreadId = Interlocked.Increment(ref s_lastId);
        }

        public Thread(ParameterizedThreadStart start)
        {
#if CS2X_ARGUMENT_CHECKS
            if (start == null) CS2X.ArgumentChecks.ThrowNull("start");
#endif
            _start = start;
            _parameterized = true;
            ManagedThreadId = Interlocked.Increment(ref s_lastId);
        }

        // The main thread, which nothing started.
        private Thread()
        {
            _main = true;
            ManagedThreadId = 1;
        }

        public bool IsAlive
        {
            get { return _native != null || _main ? IsAliveNative(_native) : false; }
        }

        public static Thread CurrentThread
        {
            get
            {
                // Every thread that Start made has set this (Run); the one that has not is the main thread.
                Thread current = t_current;
                if (current == null)
                {
                    current = new Thread();
                    t_current = current;
                }
                return current;
            }
        }

        public void Start()
        {
#if CS2X_ARGUMENT_CHECKS
            if (_native != null || _main)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ThreadStateException("Thread is running or terminated; it cannot restart.");
            }
#endif
            // The field is set before the thread runs, so that the thread sees it.
            object native = CreateNative(this, ManagedThreadId, Name, IsBackground);
            _native = native;
            StartNative(native);
        }

        public void Start(object parameter)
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
            if (_native == null && !_main)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ThreadStateException("Thread has not been started.");
            }
#endif
            JoinNative(_native);
        }

        /// <summary>Waits until the thread has ended or the time has passed; true when it has ended.</summary>
        public bool Join(int millisecondsTimeout)
        {
#if CS2X_ARGUMENT_CHECKS
            if (_native == null && !_main)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ThreadStateException("Thread has not been started.");
            }
#endif
            return JoinNative(_native, millisecondsTimeout);
        }

        [CS2X.Native("cs2x_thread_sleep")]
        public static extern void Sleep(int millisecondsTimeout);

        /// <summary>Lets a thread run that was started and has not begun; false when there is none.</summary>
        [CS2X.Native("cs2x_thread_yield")]
        public static extern bool Yield();

        public static void SpinWait(int iterations)
        {
            for (int i = 0; i < iterations; i++)
            {
            }
        }

        [CS2X.Native("cs2x_thread_create")]
        private static extern object CreateNative(Thread thread, int id, string name, bool background);

        [CS2X.Native("cs2x_thread_start")]
        private static extern void StartNative(object native);

        [CS2X.Native("cs2x_thread_is_alive")]
        private static extern bool IsAliveNative(object native);

        [CS2X.Native("cs2x_thread_join")]
        private static extern void JoinNative(object native);

        [CS2X.Native("cs2x_thread_join")]
        private static extern bool JoinNative(object native, int millisecondsTimeout);

        /// <summary>
        /// Where a new thread begins: the native runtime calls this on the thread. CS2X includes
        /// it in a program exactly when the program can reach Start.
        /// </summary>
        private static void Run(Thread thread)
        {
            t_current = thread;
            if (thread._parameterized) ((ParameterizedThreadStart)thread._start)(thread._argument);
            else ((ThreadStart)thread._start)();
        }
    }

    /// <summary>
    /// A lock that is an object of its own. "lock (x)" on a variable of this type is its body
    /// alone in a program that cannot start a thread. The object is an ordinary one: the runtime
    /// keeps what it knows about the lock in the object (Native/cs2x_threads.brs).
    /// </summary>
    public sealed class Lock
    {
        public Lock()
        {
        }

        [CS2X.Native("cs2x_lock_enter")]
        public extern void Enter();

        /// <summary>Leaves the lock. Nothing happens when the running thread does not hold it.</summary>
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
        /// ref struct of CS2X. It is an ordinary struct to the BrightScript target.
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

    /// <summary>
    /// The lock of any object: what "lock (x)" uses when x is not a <see cref="Lock"/>. "lock (x)"
    /// is its body alone in a program that cannot start a thread and does not ask who holds a lock.
    /// </summary>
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
    /// They are not objects of the operating system here, so there is nothing to close: Dispose
    /// and Close do nothing, and an event still works afterwards.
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

        public virtual void Close()
        {
            Dispose();
        }

        public void Dispose()
        {
            Dispose(true);
        }

        protected virtual void Dispose(bool explicitDisposing)
        {
        }
    }

    public enum EventResetMode
    {
        AutoReset = 0,
        ManualReset = 1
    }

    /// <summary>
    /// The state of an event and what is done with it. The state is an object of the runtime
    /// (Native/cs2x_threads.brs) that says whether the event is set; the threads that wait for
    /// it are found by it.
    ///
    /// An event that resets itself gives each Set to one thread: to the one that has waited
    /// longest, or, when none waits, to the first that comes; a second Set before that is lost,
    /// as in .NET. A manual one lets every thread through that waits when it is set and every
    /// one that comes while it stays set.
    /// </summary>
    internal static class EventState
    {
        [CS2X.Native("cs2x_event_create")]
        public static extern object Create(bool initialState);

        [CS2X.Native("cs2x_event_set")]
        public static extern void Set(object state, bool manualReset);

        [CS2X.Native("cs2x_event_reset")]
        public static extern void Reset(object state);

        [CS2X.Native("cs2x_event_is_set")]
        public static extern bool IsSet(object state);

        [CS2X.Native("cs2x_event_wait")]
        public static extern bool Wait(object state, bool manualReset, int millisecondsTimeout);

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
        private readonly object _state;
        private readonly bool _manualReset;

        public EventWaitHandle(bool initialState, EventResetMode mode)
        {
            _state = EventState.Create(initialState);
            _manualReset = mode == EventResetMode.ManualReset;
        }

        /// <summary>Sets the event: threads that wait for it go on. Always true.</summary>
        public bool Set()
        {
            EventState.Set(_state, _manualReset);
            return true;
        }

        /// <summary>Makes the event not set: threads that wait for it from now on wait. Always true.</summary>
        public bool Reset()
        {
            EventState.Reset(_state);
            return true;
        }

        public override bool WaitOne(int millisecondsTimeout)
        {
#if CS2X_ARGUMENT_CHECKS
            EventState.CheckTimeout(millisecondsTimeout);
#endif
            return EventState.Wait(_state, _manualReset, millisecondsTimeout);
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
    public class ManualResetEventSlim : IDisposable
    {
        private readonly object _state;

        public ManualResetEventSlim()
        {
            _state = EventState.Create(false);
        }

        public ManualResetEventSlim(bool initialState)
        {
            _state = EventState.Create(initialState);
        }

        public bool IsSet
        {
            get { return EventState.IsSet(_state); }
        }

        public void Set()
        {
            EventState.Set(_state, true);
        }

        public void Reset()
        {
            EventState.Reset(_state);
        }

        public void Wait()
        {
            EventState.Wait(_state, true, -1);
        }

        public bool Wait(int millisecondsTimeout)
        {
#if CS2X_ARGUMENT_CHECKS
            EventState.CheckTimeout(millisecondsTimeout);
#endif
            return EventState.Wait(_state, true, millisecondsTimeout);
        }

        public void Dispose()
        {
            Dispose(true);
        }

        protected virtual void Dispose(bool disposing)
        {
        }
    }

    /// <summary>
    /// Operations that are atomic: no other thread sees or changes the variable halfway.
    ///
    /// The threads of a BrightScript program run one at a time and only hand over inside a call
    /// to the thread runtime or at a yield check, and these methods contain neither. So each is
    /// atomic as the C# code below, in every program. [CS2X.NativeAtomic] names the atomic
    /// operation a target with real threads uses instead; the names are those of the C target.
    /// </summary>
    public static class Interlocked
    {
        [CS2X.NativeAtomic("cs2x_interlocked_increment_32")]
        public static int Increment(ref int location) { return ++location; }

        [CS2X.NativeAtomic("cs2x_interlocked_increment_64")]
        public static long Increment(ref long location) { return ++location; }

        [CS2X.NativeAtomic("cs2x_interlocked_decrement_32")]
        public static int Decrement(ref int location) { return --location; }

        [CS2X.NativeAtomic("cs2x_interlocked_decrement_64")]
        public static long Decrement(ref long location) { return --location; }

        [CS2X.NativeAtomic("cs2x_interlocked_add_32")]
        public static int Add(ref int location1, int value)
        {
            int result = location1 + value;
            location1 = result;
            return result;
        }

        [CS2X.NativeAtomic("cs2x_interlocked_add_64")]
        public static long Add(ref long location1, long value)
        {
            long result = location1 + value;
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
    /// Reads and writes that other threads see at once. The threads of a BrightScript program
    /// run one at a time: each is the C# code below, a plain read or store.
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

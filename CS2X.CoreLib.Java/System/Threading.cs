namespace System.Threading
{
    // Threads for the Java target: a thread is a thread of Java. The native side is the classes
    // Threads, Monitors, Locks and Atomic of cs2x.runtime, which CS2X adds to a program only
    // when it uses something of this file that is native.
    //
    // A program can only get a second thread through Thread.Start. CS2X sees whether that call is
    // reachable, and a program in which it is not is built without anything threads cost:
    // [ThreadStatic] fields that are ordinary statics, "lock" statements that are only their
    // body, and Interlocked and Volatile as the C# code below.
    //
    // Waiting for another thread: Monitor.Wait, Pulse and PulseAll on the lock of an object, and
    // the events (ManualResetEvent, AutoResetEvent, EventWaitHandle, ManualResetEventSlim), which
    // are written in C# on top of those.
    //
    // Not here (later steps): semaphores, Mutex, CountdownEvent and Barrier, WaitHandle.WaitAll
    // and WaitAny, named events, the thread pool, timers.
    //
    // What .NET answers with an exception when a thread uses a lock it does not hold
    // (SynchronizationLockException) is left out of a default build: such a call does nothing
    // there, and Wait returns false at once. A build with argument checks raises the exception
    // from Monitor.Wait, Pulse and PulseAll. Monitor.Exit and Lock.Exit do nothing in either.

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

    /// <summary>A thread: a thread of Java (a platform thread), which is made when it is started.</summary>
    public sealed class Thread
    {
        // ThreadStart or ParameterizedThreadStart.
        private Delegate _start;

        private object _argument;

        private bool _parameterized;

        // The java.lang.Thread, from Start on. The main thread has none here.
        private object _native;

        private bool _main;

        // The main thread is 1.
        private static int s_lastId = 1;

        // The threads of the host of a library, which call the methods the program exports, count from 1073741824.
        private static int s_lastHostId = 0x40000000 - 1;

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

        // A thread of the host of a library: the program did not start it, and does not wait for it.
        private Thread(object native)
        {
            _native = native;
            IsBackground = true;
            ManagedThreadId = Interlocked.Increment(ref s_lastHostId);
        }

        public bool IsAlive
        {
            get { return _native != null ? IsAliveNative(_native) : _main; }
        }

        public static Thread CurrentThread
        {
            get
            {
                // Every thread that Start made has set this (Run). One that has not is the main thread, or in a
                // library a thread of the host that calls a method the program exports.
                Thread current = t_current;
                if (current == null)
                {
                    current = IsMainNative() ? new Thread() : new Thread(CurrentNative());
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
            object native = CreateNative(this, Name, IsBackground);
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

        [CS2X.Native("cs2x.runtime.Threads.sleep")]
        public static extern void Sleep(int millisecondsTimeout);

        /// <summary>Lets another thread that is ready run. Java does not say whether one did: always true.</summary>
        [CS2X.Native("cs2x.runtime.Threads.yieldNow")]
        public static extern bool Yield();

        public static void SpinWait(int iterations)
        {
            for (int i = 0; i < iterations; i++)
            {
            }
        }

        [CS2X.Native("cs2x.runtime.Threads.create")]
        private static extern object CreateNative(Thread thread, string name, bool background);

        [CS2X.Native("cs2x.runtime.Threads.isMain")]
        private static extern bool IsMainNative();

        [CS2X.Native("cs2x.runtime.Threads.current")]
        private static extern object CurrentNative();

        [CS2X.Native("cs2x.runtime.Threads.start")]
        private static extern void StartNative(object native);

        [CS2X.Native("cs2x.runtime.Threads.isAlive")]
        private static extern bool IsAliveNative(object native);

        [CS2X.Native("cs2x.runtime.Threads.join")]
        private static extern void JoinNative(object native);

        [CS2X.Native("cs2x.runtime.Threads.join")]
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
    /// A lock that is an object of its own: a ReentrantLock of Java. "lock (x)" on a variable of
    /// this type enters the lock itself.
    /// </summary>
    [CS2X.Native("java.util.concurrent.locks.ReentrantLock")]
    public sealed class Lock
    {
        [CS2X.Native("!cs2x.runtime.Locks.create")]
        public extern Lock();

        [CS2X.Native("$0.lock()")]
        public extern void Enter();

        /// <summary>Leaves the lock. Nothing happens when the running thread does not hold it.</summary>
        [CS2X.Native("cs2x.runtime.Locks.exit")]
        public extern void Exit();

        /// <summary>True when the running thread holds the lock.</summary>
        [CS2X.Native("$0.isHeldByCurrentThread()")]
        public extern bool IsHeldByCurrentThread { get; }

        public bool TryEnter()
        {
            return TryEnter(0);
        }

        [CS2X.Native("cs2x.runtime.Locks.tryEnter")]
        public extern bool TryEnter(int millisecondsTimeout);

        public Scope EnterScope()
        {
            Enter();
            return new Scope(this);
        }

        /// <summary>
        /// What EnterScope returns: disposing it exits the lock. The C# compiler only accepts
        /// "lock" on a Lock when this type exists and is a ref struct, which is why it is the one
        /// ref struct of CS2X. It is an ordinary struct to the Java target.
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
    /// The lock of any object: what "lock (x)" uses when x is not a <see cref="Lock"/>. It is the
    /// monitor of the Java object, or, in a program that calls Enter, Exit or TryEnter itself, a
    /// lock the runtime keeps for the object in a table (cs2x.runtime.Monitors).
    /// </summary>
    public static class Monitor
    {
        [CS2X.Native("cs2x.runtime.Monitors.enter")]
        public static extern void Enter(object obj);

        public static void Enter(object obj, ref bool lockTaken)
        {
            Enter(obj);
            lockTaken = true;
        }

        [CS2X.Native("cs2x.runtime.Monitors.exit")]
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


        [CS2X.Native("cs2x.runtime.Monitors.pulse")]
        private static extern void PulseNative(object obj);

        [CS2X.Native("cs2x.runtime.Monitors.pulseAll")]
        private static extern void PulseAllNative(object obj);

        [CS2X.Native("cs2x.runtime.Monitors.waitFor")]
        private static extern bool WaitNative(object obj, int millisecondsTimeout);
#else
        /// <summary>
        /// Lets the thread that has waited longest in <see cref="Wait(object)"/> for this object
        /// go on, once the caller has left the lock. Nothing is kept for a thread that waits later.
        /// </summary>
        [CS2X.Native("cs2x.runtime.Monitors.pulse")]
        public static extern void Pulse(object obj);

        /// <summary>Lets every thread that waits in <see cref="Wait(object)"/> for this object go on.</summary>
        [CS2X.Native("cs2x.runtime.Monitors.pulseAll")]
        public static extern void PulseAll(object obj);

        /// <summary>
        /// Leaves the lock of the object, however many times the thread has entered it, waits
        /// until another thread pulses the object or the time has passed (never when negative),
        /// and enters the lock again as often as before. False when the time passed first.
        /// </summary>
        [CS2X.Native("cs2x.runtime.Monitors.waitFor")]
        public static extern bool Wait(object obj, int millisecondsTimeout);
#endif

        public static bool Wait(object obj)
        {
            return Wait(obj, -1);
        }

        /// <summary>True when the running thread holds the lock of the object.</summary>
        [CS2X.Native("cs2x.runtime.Monitors.isEntered")]
        public static extern bool IsEntered(object obj);

        public static bool TryEnter(object obj)
        {
            return TryEnter(obj, 0);
        }

        public static void TryEnter(object obj, ref bool lockTaken)
        {
            lockTaken = TryEnter(obj, 0);
        }

        [CS2X.Native("cs2x.runtime.Monitors.tryEnter")]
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
    /// An event, written on the lock of an object of its own (Monitor.Wait, Pulse and PulseAll).
    ///
    /// An event that resets itself gives each Set to one thread: to the one that has waited
    /// longest, or, when none waits, to the first that comes; a second Set before that is lost,
    /// as in .NET. A manual one lets every thread through that waits when it is set and every
    /// one that comes while it stays set.
    /// </summary>
    public class EventWaitHandle : WaitHandle
    {
        private readonly object _gate = new object();
        private bool _set;
        private readonly bool _manualReset;

        // An event that resets itself: the threads that wait, and how many of them a Set has let go that have not gone on yet.
        private int _waiting;
        private int _granted;

        public EventWaitHandle(bool initialState, EventResetMode mode)
        {
            _set = initialState;
            _manualReset = mode == EventResetMode.ManualReset;
        }

        /// <summary>Sets the event: threads that wait for it go on. Always true.</summary>
        public bool Set()
        {
            lock (_gate)
            {
                if (_manualReset)
                {
                    _set = true;
                    Monitor.PulseAll(_gate);
                }
                else if (_waiting > _granted)
                {
                    // Given to the thread that has waited longest; the event stays not set.
                    _granted++;
                    Monitor.Pulse(_gate);
                }
                else
                {
                    _set = true;
                }
            }
            return true;
        }

        /// <summary>Makes the event not set: threads that wait for it from now on wait. Always true.</summary>
        public bool Reset()
        {
            lock (_gate)
            {
                _set = false;
            }
            return true;
        }

        public override bool WaitOne(int millisecondsTimeout)
        {
#if CS2X_ARGUMENT_CHECKS
            if (millisecondsTimeout < -1)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ArgumentOutOfRangeException("millisecondsTimeout");
            }
#endif
            lock (_gate)
            {
                if (_set)
                {
                    if (!_manualReset) _set = false;
                    return true;
                }
                if (millisecondsTimeout == 0) return false;
                if (_manualReset) return Monitor.Wait(_gate, millisecondsTimeout);

                _waiting++;
                bool signaled = Monitor.Wait(_gate, millisecondsTimeout);
                _waiting--;
                if (signaled) _granted--;
                return signaled;
            }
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

    /// <summary>A manual event that is not a WaitHandle: it saves a virtual call.</summary>
    public class ManualResetEventSlim : IDisposable
    {
        private readonly object _gate = new object();
        private bool _set;

        public ManualResetEventSlim()
        {
        }

        public ManualResetEventSlim(bool initialState)
        {
            _set = initialState;
        }

        public bool IsSet
        {
            get { return Volatile.Read(ref _set); }
        }

        public void Set()
        {
            lock (_gate)
            {
                _set = true;
                Monitor.PulseAll(_gate);
            }
        }

        public void Reset()
        {
            lock (_gate)
            {
                _set = false;
            }
        }

        public void Wait()
        {
            Wait(-1);
        }

        public bool Wait(int millisecondsTimeout)
        {
#if CS2X_ARGUMENT_CHECKS
            if (millisecondsTimeout < -1)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ArgumentOutOfRangeException("millisecondsTimeout");
            }
#endif
            lock (_gate)
            {
                if (_set) return true;
                if (millisecondsTimeout == 0) return false;
                return Monitor.Wait(_gate, millisecondsTimeout);
            }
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
    /// A program that cannot start a thread gets the C# code below. In one that can, each call
    /// is the atomic operation named by [CS2X.NativeAtomic], which the Java emitter writes as a
    /// call of a VarHandle of Java on the variable itself (a field, an array element, a local
    /// that is passed by reference). The names are those of the C target.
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
    /// Reads and writes that other threads see at once: in a program that can start a thread each
    /// is the operation named by [CS2X.NativeAtomic], a volatile read or write of Java.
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

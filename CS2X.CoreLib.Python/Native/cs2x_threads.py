# What System.Threading of CS2X.CoreLib.Python is made of. Only a program that uses something
# native of System.Threading has this file; the emitter writes it after cs2x_runtime.py, with
# the same marks for the lines of one platform.
#
# A thread of the program is a thread of Python. A program ends as a .NET program does: when
# Main has returned and every foreground thread has ended, with the value Main returned;
# background threads are not waited for. An exception nothing catches ends the whole program
# at once, in whatever thread it happens.

# [both]
import threading

# [python2]
from thread import get_ident as cs2x_thread_id

def cs2x_acquire(lock, milliseconds):
    # Takes a lock of Python, waiting no longer than the time (forever when negative). Python 2
    # has no wait with a time limit: the lock is asked for again and again, as its own
    # threading.Condition does.
    if milliseconds < 0:
        lock.acquire()
        return True
    if lock.acquire(False):
        return True
    if milliseconds == 0:
        return False
    end = time.time() + milliseconds / 1000.0
    delay = 0.0005
    while True:
        if lock.acquire(False):
            return True
        remaining = end - time.time()
        if remaining <= 0:
            return False
        delay = min(delay * 2, remaining, 0.05)
        time.sleep(delay)

# [python3]
cs2x_thread_id = threading.get_ident

def cs2x_acquire(lock, milliseconds):
    # Takes a lock of Python, waiting no longer than the time (forever when negative).
    if milliseconds < 0:
        lock.acquire()
        return True
    if milliseconds == 0:
        return lock.acquire(False)
    return lock.acquire(True, milliseconds / 1000.0)

# [both]
# ---- Threads ---------------------------------------------------------------------------------

cs2x_threads_gate = threading.Condition(threading.Lock())

# The foreground threads that were started and have not ended; the main thread is not counted.
cs2x_foreground = [0]

cs2x_main_thread = [0]
cs2x_main_ended = threading.Event()

def cs2x_threads_begin():
    # Called before Main, on the thread Main runs on: that is the main thread of the program.
    cs2x_main_thread[0] = cs2x_thread_id()

def cs2x_thread_is_main():
    # True on the main thread: a [ThreadStatic] field has its initial value there and nowhere else.
    return cs2x_thread_id() == cs2x_main_thread[0]

def cs2x_thread_create(thread, name, background):
    # The thread of Python for a thread of C#, not started yet. It runs
    # System.Threading.Thread.Run(thread), which the emitter wrote as cs2x_thread_main. The
    # program ends itself (cs2x_start), so no thread of it keeps Python alive.
    native = threading.Thread(target=cs2x_thread_run, args=(thread, background))
    native.daemon = True
    native.cs2x_background = background
    return native

def cs2x_thread_start(native):
    if not native.cs2x_background:
        with cs2x_threads_gate:
            cs2x_foreground[0] += 1
    try:
        native.start()
    except BaseException:
        if not native.cs2x_background:
            with cs2x_threads_gate:
                cs2x_foreground[0] -= 1
        raise

def cs2x_thread_run(thread, background):
    try:
        cs2x_thread_main(thread)
    except BaseException:
        # An error of Python itself: no catch clause of the program sees it. It ends the
        # program, as an exception of C# that nothing catches does.
        import traceback
        cs2x_console_flush()
        traceback.print_exc()
        cs2x_environment_exit(1)
    if not background:
        with cs2x_threads_gate:
            cs2x_foreground[0] -= 1
            if cs2x_foreground[0] == 0:
                cs2x_threads_gate.notify_all()

def cs2x_threads_wait():
    # The end of Main: waits for the foreground threads.
    cs2x_main_ended.set()
    with cs2x_threads_gate:
        while cs2x_foreground[0] > 0:
            cs2x_threads_gate.wait()

def cs2x_thread_is_alive(native):
    return native.is_alive()

def cs2x_thread_join(native, milliseconds=-1):
    # Thread.Join, with a time limit or without (never when negative): true when the thread has
    # ended. A thread that was never started has nothing to wait for, and the main thread, which
    # has no thread object here, has ended when Main has returned.
    if native is None:
        if cs2x_thread_is_main():
            return True
        if milliseconds < 0:
            while not cs2x_main_ended.is_set():
                cs2x_main_ended.wait(3600.0)
            return True
        cs2x_main_ended.wait(milliseconds / 1000.0)
        return cs2x_main_ended.is_set()
    if native.ident is None:
        return True
    if milliseconds < 0:
        native.join()
        return True
    native.join(milliseconds / 1000.0)
    return not native.is_alive()

def cs2x_thread_sleep(milliseconds):
    # Thread.Sleep: for that many milliseconds, forever when negative; 0 lets another thread run.
    while milliseconds < 0:
        time.sleep(3600.0)
    time.sleep(milliseconds / 1000.0)

def cs2x_thread_yield():
    # Thread.Yield. Python does not say whether another thread ran, so the answer is always true.
    time.sleep(0)
    return True

# What a program with threads prints is handed over by one thread at a time.
cs2x_console_gate = threading.Lock()
cs2x_console_flush_unlocked = cs2x_console_flush

def cs2x_console_flush():
    with cs2x_console_gate:
        cs2x_console_flush_unlocked()

# ---- Static constructors ---------------------------------------------------------------------

#
# In a program that can start a thread a static constructor runs once, and a thread that needs
# the type while another thread runs it waits until it has run. What code tests where it uses
# the type is a flag of the file, which is set when the static constructor has run: until then
# every use comes here.

cs2x_cctor_gate = threading.Lock()

# What each thread that waits for a static constructor waits for.
cs2x_cctor_waits = {}

def cs2x_cctor_run(once):
    # "once" is what the emitter wrote for the type: the thread that runs the static
    # constructor, the lock the others wait for, the names of the file, the name of the flag,
    # and the static constructor.
    me = cs2x_thread_id()
    with cs2x_cctor_gate:
        if once[2][once[3]]:
            return
        other = once[0]
        if other is None:
            once[0] = me
            lock = once[1] = threading.Lock()
            lock.acquire()
        else:
            # It is running. On this thread: a cycle, which goes on with what is there, as in
            # .NET. So does a thread that the one that runs it waits for, directly or not:
            # waiting would never end.
            while other != me:
                waits = cs2x_cctor_waits.get(other)
                if waits is None or waits[2][waits[3]]:
                    break
                other = waits[0]
            if other == me:
                return
            cs2x_cctor_waits[me] = once
            lock = None
    if lock is not None:
        try:
            once[4]()
        finally:
            with cs2x_cctor_gate:
                once[2][once[3]] = True
            lock.release()
        return
    lock = once[1]
    lock.acquire()
    lock.release()
    with cs2x_cctor_gate:
        del cs2x_cctor_waits[me]

# ---- System.Threading.Monitor ----------------------------------------------------------------
#
# The lock of any object. An object of Python has no room for one, so the lock is kept in a
# table by the identity of the object, for as long as a thread holds it or waits for it.
#
# Wait and Pulse are those of .NET: Pulse lets the thread go on that has waited longest, and
# nothing is kept for a thread that waits later. Called by a thread that does not hold the
# lock they do nothing, and Wait returns false at once (a build with --argument-checks raises
# SynchronizationLockException before it gets here).

class cs2x_Monitor(object):
    __slots__ = ("target", "lock", "owner", "count", "users", "waiters")

    def __init__(self, target):
        # The object is kept, and with it its identity, while the lock is in the table.
        self.target = target
        self.lock = threading.Lock()
        # The thread that holds the lock, and how often it has entered it.
        self.owner = None
        self.count = 0
        # The threads that hold the lock or wait to enter it.
        self.users = 0
        # A lock of Python for every thread in Wait, in the order they came.
        self.waiters = []

cs2x_monitors = {}
cs2x_monitors_gate = threading.Lock()

def cs2x_monitor_enter(target):
    # Monitor.Enter, and the start of "lock (x)".
    me = cs2x_thread_id()
    with cs2x_monitors_gate:
        monitor = cs2x_monitors.get(id(target))
        if monitor is None:
            monitor = cs2x_monitors[id(target)] = cs2x_Monitor(target)
        elif monitor.owner == me:
            monitor.count += 1
            return
        monitor.users += 1
    monitor.lock.acquire()
    monitor.owner = me
    monitor.count = 1

def cs2x_monitor_exit(target):
    # Monitor.Exit, and the end of "lock (x)". A thread that does not hold the lock leaves nothing.
    me = cs2x_thread_id()
    with cs2x_monitors_gate:
        monitor = cs2x_monitors.get(id(target))
        if monitor is None or monitor.owner != me:
            return
        monitor.count -= 1
        if monitor.count:
            return
        monitor.owner = None
        monitor.users -= 1
        if monitor.users == 0:
            del cs2x_monitors[id(target)]
        monitor.lock.release()

def cs2x_monitor_try_enter(target, milliseconds):
    # Monitor.TryEnter: waits for the lock no longer than the time (forever when negative).
    me = cs2x_thread_id()
    with cs2x_monitors_gate:
        monitor = cs2x_monitors.get(id(target))
        if monitor is None:
            monitor = cs2x_monitors[id(target)] = cs2x_Monitor(target)
        elif monitor.owner == me:
            monitor.count += 1
            return True
        monitor.users += 1
    if cs2x_acquire(monitor.lock, milliseconds):
        monitor.owner = me
        monitor.count = 1
        return True
    with cs2x_monitors_gate:
        monitor.users -= 1
        if monitor.users == 0:
            del cs2x_monitors[id(target)]
    return False

def cs2x_monitor_held(target):
    # The lock of the object when the running thread holds it.
    monitor = cs2x_monitors.get(id(target))
    if monitor is not None and monitor.owner == cs2x_thread_id():
        return monitor
    return None

def cs2x_monitor_is_entered(target):
    return cs2x_monitor_held(target) is not None

def cs2x_monitor_wait(target, milliseconds):
    # Monitor.Wait: true when the thread was pulsed, false when the time passed first (never
    # when negative). The list of waiting threads is only touched by a thread that holds the lock.
    monitor = cs2x_monitor_held(target)
    if monitor is None:
        return False
    waiter = threading.Lock()
    waiter.acquire()
    monitor.waiters.append(waiter)
    count = monitor.count
    monitor.owner = None
    monitor.count = 0
    monitor.lock.release()
    pulsed = cs2x_acquire(waiter, milliseconds)
    monitor.lock.acquire()
    monitor.owner = cs2x_thread_id()
    monitor.count = count
    if not pulsed:
        try:
            monitor.waiters.remove(waiter)
        except ValueError:
            # Pulsed after the time had passed, before the lock was entered again.
            pulsed = True
    return pulsed

def cs2x_monitor_pulse(target):
    monitor = cs2x_monitor_held(target)
    if monitor is not None and monitor.waiters:
        monitor.waiters.pop(0).release()

def cs2x_monitor_pulse_all(target):
    monitor = cs2x_monitor_held(target)
    if monitor is not None:
        waiters = monitor.waiters
        monitor.waiters = []
        for waiter in waiters:
            waiter.release()

# ---- System.Threading.Lock -------------------------------------------------------------------
#
# A lock that is an object of its own: a lock of Python, with the thread that holds it and how
# often that thread has entered it.

class cs2x_Lock(object):
    __slots__ = ("lock", "owner", "count")
    cs2x_name = u"System.Threading.Lock"

    def __init__(self):
        self.lock = threading.Lock()
        self.owner = None
        self.count = 0

def cs2x_lock_create():
    return cs2x_Lock()

def cs2x_lock_enter(lock):
    me = cs2x_thread_id()
    if lock.owner == me:
        lock.count += 1
        return
    lock.lock.acquire()
    lock.owner = me
    lock.count = 1

def cs2x_lock_exit(lock):
    # Lock.Exit, and the end of "lock (x)". A thread that does not hold the lock leaves nothing.
    if lock.owner != cs2x_thread_id():
        return
    lock.count -= 1
    if lock.count == 0:
        lock.owner = None
        lock.lock.release()

def cs2x_lock_try_enter(lock, milliseconds):
    me = cs2x_thread_id()
    if lock.owner == me:
        lock.count += 1
        return True
    if cs2x_acquire(lock.lock, milliseconds):
        lock.owner = me
        lock.count = 1
        return True
    return False

def cs2x_lock_is_held(lock):
    return lock.owner == cs2x_thread_id()

# ---- Interlocked -----------------------------------------------------------------------------
#
# An atomic operation works on the variable itself, which the emitter names as what holds it
# and where: a list or a dictionary and a key (an array element, a variable in its list, a
# static in the names of the file), or an object and the name of a field. One lock makes each
# operation whole. Reading or storing one value needs none: Python does that in one step.

cs2x_atomic = threading.Lock()

def cs2x_atomic_add_item(container, key, value, half):
    # Interlocked.Increment, Decrement and Add: the new value, in the range of its type.
    with cs2x_atomic:
        result = container[key] + value
        if result >= half or result < -half:
            result = ((result + half) & (half + half - 1)) - half
        container[key] = result
    return result

def cs2x_atomic_add_field(target, name, value, half):
    with cs2x_atomic:
        result = getattr(target, name) + value
        if result >= half or result < -half:
            result = ((result + half) & (half + half - 1)) - half
        setattr(target, name, result)
    return result

def cs2x_atomic_exchange_item(container, key, value):
    with cs2x_atomic:
        old = container[key]
        container[key] = value
    return old

def cs2x_atomic_exchange_field(target, name, value):
    with cs2x_atomic:
        old = getattr(target, name)
        setattr(target, name, value)
    return old

def cs2x_atomic_compare_exchange_item(container, key, value, comparand):
    with cs2x_atomic:
        old = container[key]
        if old == comparand:
            container[key] = value
    return old

def cs2x_atomic_compare_exchange_field(target, name, value, comparand):
    with cs2x_atomic:
        old = getattr(target, name)
        if old == comparand:
            setattr(target, name, value)
    return old

def cs2x_atomic_compare_exchange_ref_item(container, key, value, comparand):
    # A reference is compared as the object it is, not by what Equals says.
    with cs2x_atomic:
        old = container[key]
        if old is comparand:
            container[key] = value
    return old

def cs2x_atomic_compare_exchange_ref_field(target, name, value, comparand):
    with cs2x_atomic:
        old = getattr(target, name)
        if old is comparand:
            setattr(target, name, value)
    return old

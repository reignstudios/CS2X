package cs2x.runtime;

/**
 * System.Threading.Monitor: the lock of any object.
 *
 * There are two forms, and the emitter chooses one for the whole program
 * (Hooks.MONITOR_TABLE):
 *
 *   The monitor of Java. "lock (x)" is "synchronized (x)", the fastest lock Java has, and
 *   Wait, Pulse and PulseAll are built on wait and notifyAll of the object. This is the form
 *   of a program that never calls Monitor.Enter, Exit or TryEnter itself.
 *
 *   A table of locks. Java cannot enter the monitor of an object in one call and leave it in
 *   another, which is what Monitor.Enter and Exit do. A program that calls them gets a lock
 *   of this class for every object that is locked, found through a table by the object, and
 *   "lock (x)" uses that lock too, so that both exclude each other. It is slower.
 *
 * Wait and Pulse are those of .NET in both forms: Pulse lets the thread go on that has waited
 * longest, and nothing is kept for a thread that waits later. Called by a thread that does not
 * hold the lock they do nothing, and Wait returns false at once (a build with
 * --argument-checks raises SynchronizationLockException before it gets here).
 */
public final class Monitors
{
    /** A thread in Wait. */
    private static final class Waiter
    {
        boolean pulsed;
        Waiter next;
    }

    /** What is kept for an object: the threads that wait for a pulse and, with the table of locks, its lock. */
    private static final class Entry
    {
        java.util.concurrent.locks.ReentrantLock lock;
        java.util.concurrent.locks.Condition pulse;

        /** With the table of locks: how often the lock is entered or being entered, by all threads together. */
        int users;

        Waiter first;
        Waiter last;

        void add(Waiter waiter)
        {
            if (last == null) first = waiter;
            else last.next = waiter;
            last = waiter;
        }

        Waiter take()
        {
            Waiter waiter = first;
            if (waiter != null)
            {
                first = waiter.next;
                if (first == null) last = null;
                waiter.next = null;
            }
            return waiter;
        }

        void remove(Waiter waiter)
        {
            Waiter before = null;
            for (Waiter each = first; each != null; before = each, each = each.next)
            {
                if (each != waiter) continue;
                if (before == null) first = each.next;
                else before.next = each.next;
                if (last == each) last = before;
                return;
            }
        }
    }

    /** By the object itself, not by what its Equals says. An entry is there only while it is needed. */
    private static final java.util.IdentityHashMap<java.lang.Object, Entry> table = new java.util.IdentityHashMap<>();

    private Monitors()
    {
    }

    private static long remaining(int milliseconds, long end, boolean waited)
    {
        /* No time at all still leaves the lock and enters it again, as in .NET: the shortest wait Java has. */
        if (milliseconds == 0) return waited ? 0 : 1;
        return (end - java.lang.System.nanoTime() + 999999L) / 1000000L;
    }

    /* ---- The monitor of Java ------------------------------------------------------------------ */

    private static Entry waiters(java.lang.Object object, boolean create)
    {
        synchronized (table)
        {
            Entry entry = table.get(object);
            if (entry == null && create)
            {
                entry = new Entry();
                table.put(object, entry);
            }
            return entry;
        }
    }

    private static boolean waitOnObject(java.lang.Object object, int milliseconds)
    {
        if (!java.lang.Thread.holdsLock(object)) return false;

        /* The list of an object is only touched by a thread that holds the monitor of the object. */
        Entry entry = waiters(object, true);
        Waiter waiter = new Waiter();
        entry.add(waiter);

        long end = milliseconds > 0 ? java.lang.System.nanoTime() + milliseconds * 1000000L : 0;
        boolean waited = false;
        while (!waiter.pulsed)
        {
            try
            {
                if (milliseconds < 0)
                {
                    object.wait();
                }
                else
                {
                    long left = remaining(milliseconds, end, waited);
                    if (left <= 0) break;
                    waited = true;
                    object.wait(left);
                }
            }
            catch (java.lang.InterruptedException ignored)
            {
            }
        }

        if (!waiter.pulsed) entry.remove(waiter);
        if (entry.first == null)
        {
            synchronized (table)
            {
                if (table.get(object) == entry) table.remove(object);
            }
        }
        return waiter.pulsed;
    }

    private static void pulseObject(java.lang.Object object, boolean all)
    {
        if (!java.lang.Thread.holdsLock(object)) return;
        Entry entry = waiters(object, false);
        if (entry == null) return;

        boolean any = false;
        for (Waiter waiter = entry.take(); waiter != null; waiter = all ? entry.take() : null)
        {
            waiter.pulsed = true;
            any = true;
        }

        /* Every thread in wait() wakes; those that were not pulsed wait again. */
        if (any) object.notifyAll();
    }

    /* ---- The table of locks --------------------------------------------------------------------- */

    private static Entry acquire(java.lang.Object object)
    {
        if (object == null) throw new java.lang.NullPointerException();
        synchronized (table)
        {
            Entry entry = table.get(object);
            if (entry == null)
            {
                entry = new Entry();
                entry.lock = new java.util.concurrent.locks.ReentrantLock();
                entry.pulse = entry.lock.newCondition();
                table.put(object, entry);
            }
            entry.users++;
            return entry;
        }
    }

    private static void release(java.lang.Object object, Entry entry)
    {
        synchronized (table)
        {
            if (--entry.users == 0) table.remove(object);
        }
    }

    /** The lock of the object when the running thread holds it. */
    private static Entry held(java.lang.Object object)
    {
        Entry entry;
        synchronized (table)
        {
            entry = table.get(object);
        }
        return entry != null && entry.lock != null && entry.lock.isHeldByCurrentThread() ? entry : null;
    }

    private static boolean waitOnLock(java.lang.Object object, int milliseconds)
    {
        Entry entry = held(object);
        if (entry == null) return false;

        /* The list is only touched by a thread that holds the lock. */
        Waiter waiter = new Waiter();
        entry.add(waiter);

        long end = milliseconds > 0 ? java.lang.System.nanoTime() + milliseconds * 1000000L : 0;
        boolean waited = false;
        while (!waiter.pulsed)
        {
            try
            {
                if (milliseconds < 0)
                {
                    entry.pulse.await();
                }
                else
                {
                    long left = remaining(milliseconds, end, waited);
                    if (left <= 0) break;
                    waited = true;
                    entry.pulse.await(left, java.util.concurrent.TimeUnit.MILLISECONDS);
                }
            }
            catch (java.lang.InterruptedException ignored)
            {
            }
        }

        if (!waiter.pulsed) entry.remove(waiter);
        return waiter.pulsed;
    }

    private static void pulseLock(java.lang.Object object, boolean all)
    {
        Entry entry = held(object);
        if (entry == null) return;

        boolean any = false;
        for (Waiter waiter = entry.take(); waiter != null; waiter = all ? entry.take() : null)
        {
            waiter.pulsed = true;
            any = true;
        }
        if (any) entry.pulse.signalAll();
    }

    /* ---- System.Threading.Monitor ----------------------------------------------------------------- */

    /** Monitor.Enter, and the start of "lock (x)" in a program with the table of locks. */
    public static void enter(java.lang.Object object)
    {
        acquire(object).lock.lock();
    }

    /** Monitor.Exit, and the end of "lock (x)". A thread that does not hold the lock leaves nothing. */
    public static void exit(java.lang.Object object)
    {
        Entry entry = object == null ? null : held(object);
        if (entry == null) return;
        release(object, entry);
        entry.lock.unlock();
    }

    /** Monitor.TryEnter: waits for the lock no longer than the time (forever when negative). */
    public static boolean tryEnter(java.lang.Object object, int milliseconds)
    {
        Entry entry = acquire(object);
        boolean entered = false;
        if (milliseconds < 0)
        {
            entry.lock.lock();
            entered = true;
        }
        else if (milliseconds == 0)
        {
            entered = entry.lock.tryLock();
        }
        else
        {
            long end = java.lang.System.nanoTime() + milliseconds * 1000000L;
            while (!entered)
            {
                long left = end - java.lang.System.nanoTime();
                if (left <= 0) break;
                try
                {
                    entered = entry.lock.tryLock(left, java.util.concurrent.TimeUnit.NANOSECONDS);
                    break;
                }
                catch (java.lang.InterruptedException ignored)
                {
                }
            }
        }
        if (!entered) release(object, entry);
        return entered;
    }

    public static boolean isEntered(java.lang.Object object)
    {
        if (object == null) return false;
        return Hooks.MONITOR_TABLE ? held(object) != null : java.lang.Thread.holdsLock(object);
    }

    /**
     * Monitor.Wait: true when the thread was pulsed, false when the time passed first (never when negative).
     * No object has no lock that is held: false at once, and Pulse and PulseAll do nothing.
     */
    public static boolean waitFor(java.lang.Object object, int milliseconds)
    {
        if (object == null) return false;
        return Hooks.MONITOR_TABLE ? waitOnLock(object, milliseconds) : waitOnObject(object, milliseconds);
    }

    public static void pulse(java.lang.Object object)
    {
        if (object == null) return;
        if (Hooks.MONITOR_TABLE) pulseLock(object, false);
        else pulseObject(object, false);
    }

    public static void pulseAll(java.lang.Object object)
    {
        if (object == null) return;
        if (Hooks.MONITOR_TABLE) pulseLock(object, true);
        else pulseObject(object, true);
    }
}

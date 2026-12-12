package cs2x.runtime;

/** System.Threading.Lock, which is a java.util.concurrent.locks.ReentrantLock: what Enter and IsHeldByCurrentThread are not by themselves. */
public final class Locks
{
    private Locks()
    {
    }

    /** new Lock(). */
    public static java.util.concurrent.locks.ReentrantLock create()
    {
        return new java.util.concurrent.locks.ReentrantLock();
    }

    /** Lock.Exit, and the end of "lock (x)". A thread that does not hold the lock leaves nothing. */
    public static void exit(java.util.concurrent.locks.ReentrantLock lock)
    {
        if (lock.isHeldByCurrentThread()) lock.unlock();
    }

    /** Lock.TryEnter: waits for the lock no longer than the time (forever when negative). */
    public static boolean tryEnter(java.util.concurrent.locks.ReentrantLock lock, int milliseconds)
    {
        if (milliseconds < 0)
        {
            lock.lock();
            return true;
        }
        if (milliseconds == 0) return lock.tryLock();

        long end = java.lang.System.nanoTime() + milliseconds * 1000000L;
        for (;;)
        {
            long left = end - java.lang.System.nanoTime();
            if (left <= 0) return false;
            try
            {
                return lock.tryLock(left, java.util.concurrent.TimeUnit.NANOSECONDS);
            }
            catch (java.lang.InterruptedException ignored)
            {
            }
        }
    }
}

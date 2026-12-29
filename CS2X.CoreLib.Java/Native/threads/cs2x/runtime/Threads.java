package cs2x.runtime;

/**
 * System.Threading.Thread: a thread of the program is a thread of Java (a platform thread).
 *
 * A program ends as a .NET program does: when Main has returned and every foreground thread
 * has ended, with the value Main returned; background threads are not waited for. An
 * exception nothing catches ends the whole program at once, in whatever thread it happens.
 *
 * Only a program that can start a thread has this class.
 */
public final class Threads
{
    private static final java.lang.Object gate = new java.lang.Object();

    /** The foreground threads that were started and have not ended; the main thread is not counted. */
    private static int foreground;

    private static java.lang.Thread main;

    private Threads()
    {
    }

    /** Called by "main", or by CS2X_Main of a library, before anything else: the thread it runs on is the main thread. */
    public static void begin()
    {
        main = java.lang.Thread.currentThread();
    }

    /**
     * True on the main thread: a [ThreadStatic] field has its initial value there and nowhere
     * else. A thread that is neither the main thread nor one the program started is a thread
     * of the host of a library, which calls a method the program exports.
     */
    public static boolean isMain()
    {
        /* A program that cannot have a second thread never says which thread is its main thread: it has one. */
        return main == null || java.lang.Thread.currentThread() == main;
    }

    /** The thread of Java that is running: what a thread of the host of a library is to the program. */
    public static java.lang.Object current()
    {
        return java.lang.Thread.currentThread();
    }

    /**
     * The thread of Java for a thread of C#, not started yet. It runs
     * System.Threading.Thread.Run(thread). A background thread is a daemon thread.
     */
    public static java.lang.Object create(final java.lang.Object thread, java.lang.String name, boolean background)
    {
        java.lang.Thread created = new java.lang.Thread(() -> run(thread));
        if (name != null) created.setName(name);
        created.setDaemon(background);
        return created;
    }

    /** Thread.Start. */
    public static void start(java.lang.Object created)
    {
        java.lang.Thread thread = (java.lang.Thread) created;
        if (!thread.isDaemon())
        {
            synchronized (gate)
            {
                foreground++;
            }
        }
        thread.start();
    }

    private static void run(java.lang.Object thread)
    {
        try
        {
            Hooks.runThread(thread);
        }
        catch (java.lang.Throwable error)
        {
            unhandled(error);
        }

        if (!java.lang.Thread.currentThread().isDaemon())
        {
            synchronized (gate)
            {
                if (--foreground == 0) gate.notifyAll();
            }
        }
    }
    /**
     * An exception nothing caught, in any thread: the program says so on standard error and
     * ends with exit code 1. It does not return.
     */
    public static void unhandled(java.lang.Throwable error)
    {
        try
        {
            if (error instanceof java.lang.RuntimeException) error = Hooks.translate((java.lang.RuntimeException) error);
            if (error instanceof Thrown)
            {
                Hooks.unhandled(error);
            }
            else
            {
                /* An error of Java itself: what the Java virtual machine would have printed. */
                Console.flush();
                error.printStackTrace();
            }
        }
        finally
        {
            Console.exit(1);
        }
    }

    /** The end of Main: waits for the foreground threads, and ends the program with the value Main returned. */
    public static void exit(int code)
    {
        waitForForeground();
        Console.exit(code);
    }

    /** The end of Main in a library, whose CS2X_Main returns to its host: waits for the foreground threads the program started. */
    public static void waitForForeground()
    {
        synchronized (gate)
        {
            while (foreground > 0)
            {
                try
                {
                    gate.wait();
                }
                catch (java.lang.InterruptedException ignored)
                {
                }
            }
        }
    }

    /** Thread.IsAlive of a thread that was started. */
    public static boolean isAlive(java.lang.Object thread)
    {
        return ((java.lang.Thread) thread).isAlive();
    }

    /** Thread.Join. A thread that was never started has nothing to wait for. */
    public static void join(java.lang.Object thread)
    {
        if (thread == null) return;
        java.lang.Thread other = (java.lang.Thread) thread;
        while (other.isAlive())
        {
            try
            {
                other.join();
            }
            catch (java.lang.InterruptedException ignored)
            {
            }
        }
    }

    /** Thread.Join with a time limit (never when negative): true when the thread has ended. */
    public static boolean join(java.lang.Object thread, int milliseconds)
    {
        if (thread == null) return true;
        if (milliseconds < 0)
        {
            join(thread);
            return true;
        }

        java.lang.Thread other = (java.lang.Thread) thread;
        long end = java.lang.System.nanoTime() + milliseconds * 1000000L;
        while (other.isAlive())
        {
            long left = (end - java.lang.System.nanoTime() + 999999L) / 1000000L;
            if (left <= 0) break;
            try
            {
                other.join(left);
            }
            catch (java.lang.InterruptedException ignored)
            {
            }
        }
        return !other.isAlive();
    }

    /** Thread.Sleep: for that many milliseconds, forever when negative; 0 lets another thread run. */
    public static void sleep(int milliseconds)
    {
        if (milliseconds == 0)
        {
            java.lang.Thread.yield();
            return;
        }

        long end = java.lang.System.nanoTime() + milliseconds * 1000000L;
        for (;;)
        {
            long left = milliseconds < 0 ? java.lang.Long.MAX_VALUE : (end - java.lang.System.nanoTime() + 999999L) / 1000000L;
            if (left <= 0) return;
            try
            {
                java.lang.Thread.sleep(left);
            }
            catch (java.lang.InterruptedException ignored)
            {
            }
        }
    }

    /** Thread.Yield. Java does not say whether another thread ran, so the answer is always true. */
    public static boolean yieldNow()
    {
        java.lang.Thread.yield();
        return true;
    }
}

package host;

/**
 * A host in Java of the library Tests/Libraries/Portable, which is compiled with it: it runs
 * the program on a thread of its own (cs2x.Start.CS2X_Main), calls the methods the program
 * exports from that many threads while the program works, and ends it with CS2X_Shutdown.
 *
 * It prints only when CS2X_Main has returned, so that what the two print is in one order.
 *
 * With the argument "fail" it calls a method that throws, from a thread of its own, and does
 * not get the call back: the program ends the Java virtual machine.
 *
 * With the argument "early" it calls CS2X_Shutdown before CS2X_Main, which it calls on its
 * first thread and without arguments: the program starts, sees that it was asked to end,
 * and returns.
 */
public final class Host
{
    private static final int CALLERS = 4;
    private static final int CALLS = 100;
    private static final int LENGTH = 16;
    private static final int FIRST_NUMBER = 0x40000000;

    private static volatile boolean running;
    private static volatile int result = -1;

    private Host()
    {
    }

    /** Main of the program calls it ([CS2X.Native("host.Host.started")]): from here on the exported methods may be called. */
    public static void started()
    {
        running = true;
    }

    /** What portable_work returns: the values seed to seed + length - 1. */
    private static int expected(int seed, int length)
    {
        int sum = 0;
        for (int i = 0; i < length; i++) sum += seed + i;
        return sum;
    }

    private static final class Caller extends java.lang.Thread
    {
        final int index;
        int number;
        int wrong;

        Caller(int index)
        {
            this.index = index;
        }

        @Override
        public void run()
        {
            int seed = (index + 1) * 1000;
            number = cs2x.Start.portable_thread();
            if (number < FIRST_NUMBER) wrong++;
            if (!cs2x.Start.portable_background()) wrong++;
            if (cs2x.Start.portable_calls() != 0) wrong++;
            for (int i = 0; i < CALLS; i++)
            {
                if (cs2x.Start.portable_work(seed + i, LENGTH) != expected(seed + i, LENGTH)) wrong++;
                if (cs2x.Start.portable_calls() != i + 1) wrong++;
                if (cs2x.Start.portable_thread() != number) wrong++;
            }
        }
    }

    public static void main(java.lang.String[] args) throws java.lang.InterruptedException
    {
        if (args.length > 0 && args[0].equals("early"))
        {
            cs2x.Start.CS2X_Shutdown();
            int code = cs2x.Start.CS2X_Main(null);
            java.lang.System.out.println("host: CS2X_Main returned " + code);
            java.lang.System.exit(0);
        }

        java.lang.System.out.println("host: starts a thread for CS2X_Main");
        java.lang.System.out.flush();
        java.lang.Thread program = new java.lang.Thread(() -> result = cs2x.Start.CS2X_Main(new java.lang.String[] { "one", "two" }));
        program.start();
        while (!running) java.lang.Thread.sleep(1);

        if (args.length > 0 && args[0].equals("fail"))
        {
            java.lang.Thread thread = new java.lang.Thread(() -> cs2x.Start.portable_fail(5));
            thread.start();
            thread.join();
            java.lang.System.out.println("host: STILL RUNS");
            java.lang.System.exit(3);
        }

        /* The numbers of Java for the numbers of C#: a byte and a ushort are their bits (a byte of 200 is -56, a ushort a char). */
        int numbers = 0;
        if (cs2x.Start.portable_add(40, 2) != 42) numbers++;
        if (cs2x.Start.portable_next(2) != 0 || cs2x.Start.portable_next(0) != 1) numbers++;
        if (cs2x.Start.portable_half(1.5, 2.5f, (short) -3, 'C', true) != 1.5 || cs2x.Start.portable_half(1.5, 2.5f, (short) -3, 'C', false) != 0) numbers++;
        if (cs2x.Start.portable_small((byte) 200, (byte) -5, (char) 60000) != 60195) numbers++;
        if (cs2x.Start.portable_wide(0x100000005L, 3) != 0x300000010L || cs2x.Start.portable_wide(-2L, 1) != -1L) numbers++;

        /* A struct is an object of its class. The method changes its own copy. */
        portable.Point point = new portable.Point();
        point.X = 3;
        point.Y = 4;
        portable.Point moved = cs2x.Start.portable_move(point, 10);
        boolean struct = moved != point && moved.X == 13 && moved.Y == -6 && point.X == 3 && point.Y == 4;

        Caller[] callers = new Caller[CALLERS];
        for (int i = 0; i < CALLERS; i++)
        {
            callers[i] = new Caller(i);
            callers[i].start();
        }
        int wrong = 0;
        int same = 0;
        for (int i = 0; i < CALLERS; i++)
        {
            callers[i].join();
            wrong += callers[i].wrong;
            for (int j = 0; j < i; j++) same += callers[i].number == callers[j].number ? 1 : 0;
        }

        int first = 0;
        if (cs2x.Start.portable_work(7, LENGTH) != expected(7, LENGTH)) first++;
        if (cs2x.Start.portable_calls() != 1) first++;
        cs2x.Start.portable_note(1000);

        cs2x.Start.CS2X_Shutdown();
        program.join();
        java.lang.System.out.println("host: CS2X_Main returned " + result);
        java.lang.System.out.println("host: the numbers were " + (numbers == 0 ? "right" : "WRONG"));
        java.lang.System.out.println("host: its own struct was " + (struct ? "left as it was" : "CHANGED"));
        java.lang.System.out.println("host: " + CALLERS + " threads called at once, " + wrong + " wrong");
        java.lang.System.out.println("host: every thread had a number " + (same == 0 ? "of its own" : "ANOTHER THREAD HAD"));
        java.lang.System.out.println("host: the first thread called, " + first + " wrong");
        java.lang.System.exit(numbers + (struct ? 0 : 1) + wrong + same + first);
    }
}

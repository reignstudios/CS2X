using System;
using System.Threading;

// Static constructors and threads: a thread that needs a type another thread is constructing
// waits until that is done; a type whose construction needs the type itself goes on with what
// is there, as it does without threads.
//
// The last part cannot be served by thread emulation without a stack per thread (nested): the
// constructing thread sleeps, the thread that begins on top of it needs the type. CS2X reports
// that and ends the program, which is what expected.nested.txt and stderr.nested.txt hold.

public static class Counter
{
    public static int Constructed;
}

public static class Busy
{
    public static readonly int Value = Compute();

    // Long enough that the other threads get to run while this is under way.
    private static int Compute()
    {
        Counter.Constructed++;
        int value = 7;
        for (int i = 0; i < 3000000; i++) value = (value * 33 + i) % 1000003;
        return value;
    }
}

public static class First
{
    public static readonly int Value = Second.Value + 1;
}

public static class Second
{
    // First is being constructed when this runs: its Value is still 0.
    public static readonly int Value = First.Value + 10;
}

public static class Sleepy
{
    public static readonly string Value = Wake();

    // The threads that need this type start while it is being constructed, and the constructor
    // then sleeps: they all get to the point where they have to wait for it.
    private static string Wake()
    {
        Counter.Constructed++;
        Thread[] readers = new Thread[3];
        for (int i = 0; i < readers.Length; i++)
        {
            readers[i] = new Thread(Program.ReadSleepy);
            readers[i].Start(i);
        }
        Program.Readers = readers;
        Thread.Sleep(50);
        return "awake";
    }
}

public static class Program
{
    private static int[] s_seen = new int[6];
    private static string[] s_text = new string[3];

    private static void ReadBusy(object argument)
    {
        s_seen[(int)argument] = Busy.Value;
    }

    public static Thread[] Readers;

    public static void ReadSleepy(object argument)
    {
        s_text[(int)argument] = Sleepy.Value;
    }

    public static void Main()
    {
        Thread[] threads = new Thread[6];
        for (int i = 0; i < threads.Length; i++)
        {
            threads[i] = new Thread(ReadBusy);
            threads[i].Start(i);
        }
        int mine = Busy.Value;
        for (int i = 0; i < threads.Length; i++) threads[i].Join();
        bool same = true;
        for (int i = 0; i < threads.Length; i++)
        {
            if (s_seen[i] != mine) same = false;
        }
        Console.WriteLine("constructed " + Counter.Constructed + " time(s), value " + mine + ", the same in every thread: " + same);

        Console.WriteLine("a type that needs itself: " + First.Value + " " + Second.Value);

        Counter.Constructed = 0;
        Console.WriteLine("a static constructor that sleeps while other threads need the type");
        string text = Sleepy.Value;
        for (int i = 0; i < Readers.Length; i++) Readers[i].Join();
        Console.WriteLine("constructed " + Counter.Constructed + " time(s): " + text + " " + s_text[0] + " " + s_text[1] + " " + s_text[2]);
        Console.WriteLine("done");
    }
}

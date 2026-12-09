using System;
using System.Threading;

// The main thread waits for an event that the only other thread does not set.

public static class Program
{
    private static readonly AutoResetEvent s_event = new AutoResetEvent(false);
    private static int s_work;

    private static void Worker()
    {
        for (int i = 0; i < 1000; i++) s_work += i;
    }

    public static void Main()
    {
        Thread worker = new Thread(Worker);
        Console.WriteLine("the main thread waits for an event nobody sets");
        worker.Start();
        s_event.WaitOne();
        Console.WriteLine("not reached");
    }
}
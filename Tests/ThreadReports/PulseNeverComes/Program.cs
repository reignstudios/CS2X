using System;
using System.Threading;

// A thread waits for a pulse and the only other thread waits for an event: nobody is left to
// give either.

public static class Program
{
    private static readonly object s_gate = new object();
    private static readonly ManualResetEvent s_event = new ManualResetEvent(false);
    private static volatile bool s_workerWaits;

    private static void Worker()
    {
        lock (s_gate)
        {
            s_workerWaits = true;
            Monitor.Wait(s_gate);
            Console.WriteLine("not reached");
        }
    }

    public static void Main()
    {
        Thread worker = new Thread(Worker);
        worker.Name = "worker";
        Console.WriteLine("a thread waits for a pulse, the other for an event");
        worker.Start();
        while (!s_workerWaits) Thread.Sleep(1);
        s_event.WaitOne();
        Console.WriteLine("not reached");
    }
}
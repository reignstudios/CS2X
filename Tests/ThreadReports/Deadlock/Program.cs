using System;
using System.Threading;

// Two threads, two locks, taken in opposite order: each thread holds what the other waits for.

public static class Program
{
    private static readonly object s_first = new object();
    private static readonly Lock s_second = new Lock();
    private static volatile bool s_workerHasSecond;

    private static void Worker()
    {
        lock (s_second)
        {
            s_workerHasSecond = true;
            lock (s_first)
            {
                Console.WriteLine("not reached");
            }
        }
    }

    public static void Main()
    {
        Thread worker = new Thread(Worker);
        worker.Name = "worker";
        Console.WriteLine("two threads take two locks in opposite order");
        lock (s_first)
        {
            worker.Start();
            while (!s_workerHasSecond) Thread.Sleep(1);
            lock (s_second)
            {
                Console.WriteLine("not reached");
            }
        }
    }
}

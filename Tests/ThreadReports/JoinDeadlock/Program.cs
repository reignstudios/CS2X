using System;
using System.Threading;

// A thread waits for the end of the main thread, which waits for the end of that thread.

public static class Program
{
    private static Thread s_main;

    private static void Worker()
    {
        s_main.Join();
        Console.WriteLine("not reached");
    }

    public static void Main()
    {
        s_main = Thread.CurrentThread;
        Thread worker = new Thread(Worker);
        Console.WriteLine("two threads wait for each other's end");
        worker.Start();
        worker.Join();
        Console.WriteLine("not reached");
    }
}

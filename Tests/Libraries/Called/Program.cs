using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;

// A library whose host calls its exported methods from threads of its own while Main runs
// (Tests/Libraries/Hosts/host_callers.c). Each method does what shows a thread that is not
// known to the program or to its collector: it makes objects and garbage, keeps objects in
// [ThreadStatic] fields from one call to the next, takes a lock the threads of the program
// take too, and waits for a thread of the program.
public sealed class Link
{
    public int Value;
    public Link Next;
}

public static class Called
{
    // Of the calling thread: every thread of the host has its own, as a thread of the program has.
    [ThreadStatic]
    private static int t_calls;

    [ThreadStatic]
    private static Link t_kept;

    [ThreadStatic]
    private static int t_keptSum;

    private static readonly object s_gate = new object();
    private static readonly object s_tick = new object();

    public static int Total;
    public static int Wrong;
    public static int Ticks;
    public static int Rounds;

    private static int Sum(Link first)
    {
        int sum = 0;
        for (Link link = first; link != null; link = link.Next) sum += link.Value;
        return sum;
    }

    // Makes a chain of objects and returns the sum of its values, which the host computes too.
    // The thread keeps the chain until its next call, which checks that it is still what it was:
    // meanwhile the thread was in the host, and other threads have collected.
    [UnmanagedCallersOnly(EntryPoint = "called_work")]
    public static int Work(int seed, int length)
    {
        if (t_kept != null && Sum(t_kept) != t_keptSum) Interlocked.Increment(ref Wrong);

        Link first = null;
        int sum = 0;
        for (int i = 0; i < length; i++)
        {
            Link link = new Link();
            link.Value = seed + i;
            link.Next = first;
            first = link;
            sum += seed + i;
            string text = "link " + i;
            if (text.Length < 6) Interlocked.Increment(ref Wrong);
        }
        t_kept = first;
        t_keptSum = sum;
        t_calls++;
        lock (s_gate)
        {
            Total++;
        }
        return Sum(first);
    }

    [UnmanagedCallersOnly(EntryPoint = "called_calls")]
    public static int Calls()
    {
        return t_calls;
    }

    [UnmanagedCallersOnly(EntryPoint = "called_thread")]
    public static int ThreadNumber()
    {
        return Thread.CurrentThread.ManagedThreadId;
    }

    [UnmanagedCallersOnly(EntryPoint = "called_background")]
    public static bool IsBackground()
    {
        return Thread.CurrentThread.IsBackground && Thread.CurrentThread.IsAlive;
    }

    [UnmanagedCallersOnly(EntryPoint = "called_ticks")]
    public static int TickCount()
    {
        lock (s_tick)
        {
            return Ticks;
        }
    }

    // Waits inside the program until its own thread has counted on.
    [UnmanagedCallersOnly(EntryPoint = "called_wait")]
    public static int WaitForTick(int after)
    {
        lock (s_tick)
        {
            while (Ticks <= after) Monitor.Wait(s_tick);
            return Ticks;
        }
    }

    // An exception nothing in the method catches: it does not come back to the host.
    [UnmanagedCallersOnly(EntryPoint = "called_fail")]
    public static int Fail(int value)
    {
        if (value != 0) throw new InvalidOperationException("the host asked for " + value);
        return 0;
    }

    public static void Tick()
    {
        lock (s_tick)
        {
            Ticks++;
            Monitor.PulseAll(s_tick);
        }
        lock (s_gate)
        {
            Rounds++;
        }
    }
}

public static class Program
{
    [CS2X.Native("called_started")]
    private static extern void Started();

    private static volatile bool s_stop;
    private static bool s_right = true;

    // The thread of the program: makes garbage and checks what it made, so that collections
    // happen while the threads of the host call, and counts on for the ones that wait for it.
    private static void Churn()
    {
        int round = 0;
        while (!s_stop)
        {
            List<string> words = new List<string>();
            int length = 0;
            for (int i = 0; i < 20; i++)
            {
                string word = "round " + round + " word " + i;
                words.Add(word);
                length += word.Length;
            }
            int counted = 0;
            foreach (string word in words) counted += word.Length;
            if (counted != length || words[19] != "round " + round + " word 19") s_right = false;
            round++;
            Called.Tick();
            Thread.Sleep(1);
        }
    }

    public static int Main(string[] args)
    {
        Console.WriteLine("library: started");
        Thread worker = new Thread(Churn);
        worker.Start();
        Started();
        while (!Environment.HasShutdownStarted) Thread.Sleep(1);
        s_stop = true;
        worker.Join();
        Console.WriteLine("library: " + Called.Total + " calls of the work, " + Called.Wrong + " wrong");
        Console.WriteLine("library: its own work was " + (s_right ? "right" : "WRONG"));
        return 11;
    }
}

using System;
using System.Collections.Generic;
using System.Threading;

// Threads of the Micro runtime. A Thread keeps the delegate it is made with, and Dispose frees
// both once the thread has ended. What a thread allocates is the program's, whichever thread
// frees it. The program prints nothing that depends on which thread runs first.

class Counter
{
    public int Value;
    public readonly Lock Gate = new Lock();
}

class Work
{
    public int From;
    public int To;
    public long Sum;
    public string Text;
}

static class Program
{
    static int s_shared;
    static int s_atomic;
    static volatile bool s_ready;
    [ThreadStatic] static int t_own;
    static readonly object s_monitor = new object();
    static Counter s_counter;
    static List<int> s_queue;
    static int s_taken;

    static void Add()
    {
        for (int i = 0; i < 20000; i++)
        {
            lock (s_monitor) { s_shared++; }
            Interlocked.Increment(ref s_atomic);
            lock (s_counter.Gate) { s_counter.Value += 2; }
        }
        t_own += 5;
    }

    static void Sum(object argument)
    {
        Work work = (Work)argument;
        long sum = 0;
        for (int i = work.From; i < work.To; i++) sum += i;
        work.Sum = sum;

        // An object a thread makes and the first thread frees.
        work.Text = "sum of " + work.From + ".." + work.To;
        t_own = work.From;
    }

    // Leaves a lock by a return in the middle: the lock is exited first.
    static int Locked(int value)
    {
        lock (s_monitor)
        {
            if (value < 0) return -1;
            s_shared += value;
        }
        return s_shared;
    }

    static void Produce()
    {
        for (int i = 1; i <= 50; i++)
        {
            lock (s_monitor)
            {
                s_queue.Add(i);
                Monitor.Pulse(s_monitor);
            }
        }
    }

    static void Consume()
    {
        int taken = 0;
        while (taken < 50)
        {
            lock (s_monitor)
            {
                while (s_queue.Count == 0) Monitor.Wait(s_monitor);
                s_taken += s_queue[s_queue.Count - 1];
                s_queue.RemoveAt(s_queue.Count - 1);
                taken++;
            }
        }
    }

    static ManualResetEvent s_go;
    static AutoResetEvent s_done;

    static void Waits()
    {
        s_go.WaitOne();
        Interlocked.Add(ref s_atomic, 1000);
        s_ready = true;
        s_done.Set();
    }

    static void Main()
    {
        // One object lives from the start: the object of the static field, whose lock the threads use.
        Console.WriteLine("live at start: " + GC.GetLiveObjectCount());
        s_counter = new Counter();

        // Locks and Interlocked
        Thread[] threads = new Thread[4];
        for (int i = 0; i < threads.Length; i++)
        {
            threads[i] = new Thread(Add);
            threads[i].Start();
        }
        for (int i = 0; i < threads.Length; i++)
        {
            threads[i].Join();
            Console.WriteLine(threads[i].IsAlive + " " + (threads[i].ManagedThreadId > 1));
            threads[i].Dispose();
        }
        GC.Free(threads);
        Console.WriteLine(s_shared + " " + s_atomic + " " + s_counter.Value + " " + t_own);
        Console.WriteLine(Locked(-5) + " " + Locked(5));

        // An argument, and an object that crosses threads
        Work[] works = new Work[3];
        Thread[] sums = new Thread[3];
        for (int i = 0; i < works.Length; i++)
        {
            works[i] = new Work();
            works[i].From = i * 1000;
            works[i].To = (i + 1) * 1000;
            sums[i] = new Thread(Sum);
            sums[i].Start(works[i]);
        }
        for (int i = 0; i < works.Length; i++)
        {
            sums[i].Join();
            sums[i].Dispose();
            Console.WriteLine(works[i].Text + " = " + works[i].Sum);
            GC.Free(works[i].Text);
            GC.Free(works[i]);
        }
        GC.Free(works);
        GC.Free(sums);
        Console.WriteLine("own: " + t_own);

        // Monitor.Wait and Pulse
        s_queue = new List<int>();
        using (Thread consumer = new Thread(Consume))
        using (Thread producer = new Thread(Produce))
        {
            consumer.Start();
            producer.Start();
            producer.Join();
            consumer.Join();
        }
        Console.WriteLine(s_taken + " " + s_queue.Count);
        s_queue.Dispose();

        // Events
        s_go = new ManualResetEvent(false);
        s_done = new AutoResetEvent(false);
        Thread waiter = new Thread(Waits);
        waiter.IsBackground = true;
        waiter.Start();
        Console.WriteLine("ready: " + s_ready);
        s_go.Set();
        Console.WriteLine(s_done.WaitOne() + " " + s_done.WaitOne(0));
        waiter.Join();
        waiter.Dispose();
        Console.WriteLine("ready: " + s_ready + " " + s_atomic);
        s_go.Dispose();
        s_done.Dispose();

        using (ManualResetEventSlim slim = new ManualResetEventSlim(true))
        {
            Console.WriteLine(slim.IsSet + " " + slim.Wait(0));
        }

        Console.WriteLine(Thread.CurrentThread.ManagedThreadId + " " + (Thread.CurrentThread.Name == null));
        s_counter.Gate.Dispose();
        GC.Free(s_counter);
        GC.Free(s_monitor);
        Console.WriteLine("live at end: " + GC.GetLiveObjectCount());
    }
}

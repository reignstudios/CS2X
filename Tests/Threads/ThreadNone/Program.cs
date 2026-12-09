using System;
using System.Threading;

// A program that uses System.Threading and can never start a thread: Thread.Start is not called
// anywhere. CS2X gives it none of what threads cost: no yield checks, "lock" is its body alone,
// [ThreadStatic] fields are ordinary statics. It must print what .NET prints all the same.

public class Counter
{
    private readonly object _gate = new object();
    private readonly Lock _lock = new Lock();
    private int _value;

    public int Next()
    {
        lock (_gate)
        {
            lock (_lock)
            {
                return ++_value;
            }
        }
    }

    public int Total(int[] values)
    {
        int sum = 0;
        for (int i = 0; i < values.Length; i++)
        {
            lock (_gate)
            {
                if (values[i] < 0) continue;
                if (values[i] > 1000) break;
                sum += values[i];
            }
        }
        return sum;
    }
}

public static class Program
{
    [ThreadStatic] private static int t_number;
    [ThreadStatic] private static string t_text;
    private static volatile int s_volatile;
    private static readonly object s_gate = new object();
    private static readonly Lock s_lock = new Lock();

    private static void NeverRuns()
    {
        Console.WriteLine("not reached");
    }

    private static int Throws()
    {
        lock (s_gate)
        {
            using (s_lock.EnterScope())
            {
                throw new InvalidOperationException("inside two locks");
            }
        }
    }

    public static void Main()
    {
        Thread main = Thread.CurrentThread;
        Console.WriteLine("main thread: alive " + main.IsAlive + ", background " + main.IsBackground + ", the same object again: " + (main == Thread.CurrentThread));
        main.Name = "main";
        Console.WriteLine("name: " + Thread.CurrentThread.Name);

        Thread other = new Thread(NeverRuns);
        other.IsBackground = true;
        other.Name = "never started";
        Console.WriteLine("a thread that is not started: alive " + other.IsAlive + ", background " + other.IsBackground + ", " + other.Name
            + ", another id: " + (other.ManagedThreadId != main.ManagedThreadId));

        Counter counter = new Counter();
        int last = 0;
        for (int i = 0; i < 1000; i++) last = counter.Next();
        Console.WriteLine("counted to " + last + ", total " + counter.Total(new int[] { 1, 2, -5, 3, 2000, 4 }));

        bool taken = false;
        Monitor.Enter(s_gate, ref taken);
        Console.WriteLine("Monitor.Enter: " + taken + ", again " + Monitor.TryEnter(s_gate) + ", with a time limit " + Monitor.TryEnter(s_gate, 10));
        Monitor.Exit(s_gate);
        Monitor.Exit(s_gate);
        Monitor.Exit(s_gate);

        s_lock.Enter();
        Console.WriteLine("Lock.Enter, again " + s_lock.TryEnter() + ", with a time limit " + s_lock.TryEnter(10));
        s_lock.Exit();
        s_lock.Exit();
        s_lock.Exit();

        try
        {
            Throws();
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine("caught: " + exception.Message + ", the locks can be taken: " + Monitor.TryEnter(s_gate) + " " + s_lock.TryEnter());
            Monitor.Exit(s_gate);
            s_lock.Exit();
        }

        int number = 1;
        long big = 1;
        string text = "a";
        Interlocked.Increment(ref number);
        Interlocked.Add(ref big, 41);
        Console.WriteLine("Interlocked: " + number + " " + big + " " + Interlocked.CompareExchange(ref number, 7, 2) + " " + number
            + " " + Interlocked.Exchange(ref text, "b") + text);

        s_volatile = 5;
        Volatile.Write(ref number, s_volatile + 1);
        Console.WriteLine("volatile: " + s_volatile + " " + Volatile.Read(ref number));

        t_number = 12;
        t_text = "thread static";
        Console.WriteLine("thread statics: " + t_number + " " + t_text);

        Thread.Sleep(0);
        Thread.Sleep(5);
        Thread.SpinWait(100);
        // What Yield returns depends on what else the machine is doing.
        Thread.Yield();
        Console.WriteLine("done");
    }
}

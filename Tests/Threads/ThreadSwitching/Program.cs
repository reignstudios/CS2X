using System;
using System.Threading;

// Threads that have to take turns: one waits for a lock another holds, two hand a value back and
// forth, a thread computes in a loop until another thread tells it to stop. A thread that only
// computes never calls into the runtime, so every part here also shows that loops of every
// form, and recursion, let other threads run.
//
// With thread emulation that has no stack per thread (nested) the first part cannot be served:
// a thread waits for a lock held by the thread it runs on top of. CS2X reports that and ends
// the program, which is what expected.nested.txt holds.

public class Blocked
{
    private readonly object _gate;
    public int Value;
    public volatile bool Trying;

    public Blocked(object gate)
    {
        _gate = gate;
    }

    public void Run()
    {
        Trying = true;
        lock (_gate)
        {
            Value = 42;
        }
    }
}

public class Spinner
{
    public const int While = 0;
    public const int DoWhile = 1;
    public const int For = 2;
    public const int Counted = 3;
    public const int Goto = 4;
    public const int Recursion = 5;
    public const int Forms = 6;

    private readonly int _form;
    public volatile bool Spinning;
    public volatile bool Stop;
    public long Rounds;

    public Spinner(int form)
    {
        _form = form;
    }

    // A tree of calls far too large to ever finish; it ends because every call looks at Stop.
    private long Deeper(int depth)
    {
        Spinning = true;
        if (Stop) return 0;
        if (depth == 0) return 1;
        return Deeper(depth - 1) + Deeper(depth - 1);
    }

    // Every form runs until Stop is set, and has made at least one round by then: the thread
    // that sets Stop waits for Spinning, which is only set inside the loop.
    public void Run()
    {
        long rounds = 0;
        switch (_form)
        {
            case While:
                while (!Stop)
                {
                    rounds++;
                    Spinning = true;
                }
                break;

            case DoWhile:
                do
                {
                    rounds++;
                    Spinning = true;
                }
                while (!Stop);
                break;

            case For:
                for (;;)
                {
                    rounds++;
                    Spinning = true;
                    if (Stop) break;
                }
                break;

            case Counted:
                {
                    // The loop CS2X splits into runs: a local counted up to a bound that does not change.
                    int limit = int.MaxValue;
                    for (int i = 0; i < limit; i++)
                    {
                        rounds++;
                        Spinning = true;
                        if (Stop) break;
                    }
                    break;
                }

            case Goto:
            again:
                rounds++;
                Spinning = true;
                if (!Stop) goto again;
                break;

            case Recursion:
                rounds = 1 + Deeper(60);
                break;
        }
        Rounds = rounds;
    }
}

public class Queue
{
    private readonly Lock _gate = new Lock();
    private readonly int[] _items;
    private int _head;
    private int _count;

    public Queue(int capacity)
    {
        _items = new int[capacity];
    }

    public bool TryAdd(int value)
    {
        lock (_gate)
        {
            if (_count == _items.Length) return false;
            _items[(_head + _count) % _items.Length] = value;
            _count++;
            return true;
        }
    }

    public bool TryTake(out int value)
    {
        lock (_gate)
        {
            if (_count == 0)
            {
                value = 0;
                return false;
            }
            value = _items[_head];
            _head = (_head + 1) % _items.Length;
            _count--;
            return true;
        }
    }
}

public static class Program
{
    private static readonly object s_gate = new object();
    private static readonly Lock s_lock = new Lock();

    // Ping-pong: each thread waits for its turn, without any call into the runtime.
    private static volatile int s_turn;
    private static int s_passes;
    private static string s_order = "";

    // Ordinary fields that the two threads hand to each other with the volatile one: each must
    // see what the other stored before it gave the turn away, and store before it gives it back.
    private static long s_chain;

    private static void Player(object argument)
    {
        int me = ((Argument)argument).Number;
        for (int i = 0; i < 250; i++)
        {
            while (s_turn != me)
            {
            }
            s_passes++;
            s_chain = (long)((ulong)s_chain * 31 + (ulong)me + 1);   // by hand, on the unsigned type: the chain relies on a number that wraps around
            if (i < 4) s_order += me;
            s_turn = 1 - me;
        }
    }

    // Producers and consumers around a small queue; a thread that cannot go on lets others run.
    private static Queue s_queue = new Queue(4);
    private static int s_producersLeft;
    private static long s_consumed;
    private static int s_consumedCount;

    private static void Produce(object argument)
    {
        int first = ((Argument)argument).Number;
        for (int i = 0; i < 5000; i++)
        {
            while (!s_queue.TryAdd(first + i)) Thread.Yield();
        }
        Interlocked.Decrement(ref s_producersLeft);
    }

    private static void Consume()
    {
        long sum = 0;
        int count = 0;
        for (;;)
        {
            int value;
            if (s_queue.TryTake(out value))
            {
                sum += value;
                count++;
            }
            else if (s_producersLeft == 0)
            {
                // Empty and nobody left to fill it; look once more, a producer may have added its last item in between.
                if (!s_queue.TryTake(out value)) break;
                sum += value;
                count++;
            }
            else
            {
                Thread.Sleep(0);
            }
        }
        lock (s_gate)
        {
            s_consumed += sum;
            s_consumedCount += count;
        }
    }

    // Sleeping threads wake in the order of their times.
    private static string s_woken = "";

    private static void SleepFor(object argument)
    {
        int milliseconds = ((Argument)argument).Number;
        Thread.Sleep(milliseconds);
        lock (s_gate)
        {
            s_woken += " " + milliseconds;
        }
    }

    // Two threads that both want the same lock again and again: each must get it.
    private static int[] s_entered = new int[2];
    private static volatile bool s_bothRunning;

    private static void Contend(object argument)
    {
        int me = ((Argument)argument).Number;
        for (int i = 0; i < 20000; i++)
        {
            lock (s_lock)
            {
                s_entered[me]++;
                // Work inside the lock, so that a thread is usually interrupted while it holds it.
                int work = 0;
                for (int j = 0; j < 50; j++) work += j;
                if (work < 0) s_entered[me]--;
            }
        }
    }

    private static volatile bool s_background;
    private static volatile bool s_backgroundSeen;

    private static void Background()
    {
        s_backgroundSeen = Thread.CurrentThread.IsBackground;
        s_background = true;
        for (;;)
        {
            Thread.Sleep(1);
        }
    }

    public static void Main()
    {
        // A thread waits for a lock while this thread holds it.
        Console.WriteLine("a thread waits for a lock the main thread holds");
        Blocked blocked = new Blocked(s_gate);
        Thread waiter = new Thread(blocked.Run);
        lock (s_gate)
        {
            waiter.Start();

            // The time given to the thread begins when it has tried: on a busy machine a new thread
            // can wait longer than that for a processor. Sleep, and not an empty loop: thread
            // emulation that has no stack per thread begins no thread while a lock is held
            // unless the thread that holds it waits.
            while (!blocked.Trying) Thread.Sleep(1);
            bool ended = waiter.Join(100);
            Console.WriteLine("the thread ended while the lock was held: " + ended + ", it tried: " + blocked.Trying + ", value " + blocked.Value);
        }
        waiter.Join();
        Console.WriteLine("after the lock was left: value " + blocked.Value);

        // A thread that only computes, in every form of loop, is interrupted so that this one can stop it.
        string[] names = { "while", "do while", "for", "counted for", "goto", "recursion" };
        for (int form = 0; form < Spinner.Forms; form++)
        {
            Spinner spinner = new Spinner(form);
            Thread thread = new Thread(spinner.Run);
            thread.Start();
            while (!spinner.Spinning)
            {
            }
            spinner.Stop = true;
            thread.Join();
            Console.WriteLine(names[form] + ": stopped after some rounds: " + (spinner.Rounds > 0));
        }

        // Two threads take strict turns.
        Thread first = new Thread(Player);
        Thread second = new Thread(Player);
        first.Start(new Argument(0));
        second.Start(new Argument(1));
        first.Join();
        second.Join();
        Console.WriteLine("passes: " + s_passes + ", order " + s_order + ", chain " + s_chain);

        // Producers and consumers.
        s_producersLeft = 3;
        Thread[] workers = new Thread[5];
        for (int i = 0; i < 3; i++)
        {
            workers[i] = new Thread(Produce);
            workers[i].Start(new Argument(i * 100000));
        }
        for (int i = 3; i < 5; i++)
        {
            workers[i] = new Thread(Consume);
            workers[i].Start();
        }
        for (int i = 0; i < 5; i++) workers[i].Join();
        Console.WriteLine("consumed " + s_consumedCount + " items, sum " + s_consumed);

        // Sleep: the shortest sleeper is done first, and Join with a time limit gives up.
        Thread[] sleepers = new Thread[3];
        int[] times = { 450, 150, 300 };
        for (int i = 0; i < 3; i++)
        {
            sleepers[i] = new Thread(SleepFor);
            sleepers[i].Start(new Argument(times[i]));
        }
        bool early = sleepers[0].Join(20);
        for (int i = 0; i < 3; i++) sleepers[i].Join();
        Console.WriteLine("woken in order:" + s_woken + ", the longest had ended after 20 ms: " + early + ", alive now: " + sleepers[0].IsAlive);

        // Two threads and one lock.
        Thread left = new Thread(Contend);
        Thread right = new Thread(Contend);
        left.Start(new Argument(0));
        right.Start(new Argument(1));
        left.Join();
        right.Join();
        Console.WriteLine("entered: " + s_entered[0] + " " + s_entered[1]);

        // A background thread runs, and does not keep the program from ending.
        Thread background = new Thread(Background);
        background.IsBackground = true;
        background.Start();
        while (!s_background) Thread.Sleep(1);
        Console.WriteLine("background thread ran: " + s_background + " " + s_backgroundSeen + ", alive " + background.IsAlive);
        Console.WriteLine("done");
    }
}

// What a thread is started with: a value type is not an object in CS2X, so a number is given in an instance of a class.
public sealed class Argument
{
    public readonly int Number;

    public Argument(int number)
    {
        Number = number;
    }
}

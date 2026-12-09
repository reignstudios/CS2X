using System;
using System.Threading;

// Events: ManualResetEvent, AutoResetEvent, EventWaitHandle and ManualResetEventSlim.
//
// The first parts need no second thread, or wait for something a thread that has not begun
// yet does; those also run where a thread runs to its end once it has begun (nested
// emulation). From "threads wait for each other" on, threads that have begun wait for each
// other, which needs a stack per thread; the nested kind reports that and ends.

// ---- A thread tells another that its result is there --------------------------------------

public class Job
{
    private readonly EventWaitHandle _done;
    private readonly int _count;
    public long Result;

    public Job(EventWaitHandle done, int count)
    {
        _done = done;
        _count = count;
    }

    public void Run()
    {
        long sum = 0;
        for (int i = 1; i <= _count; i++) sum += i;
        Result = sum;
        _done.Set();
    }
}

public class SlimJob
{
    public readonly ManualResetEventSlim Done = new ManualResetEventSlim();
    public int Result;

    public void Run()
    {
        Result = 42;
        Done.Set();
    }
}

// Each thread of a chain waits for the one behind it, which has not begun when it does.
public class Link
{
    private readonly AutoResetEvent _mine;
    private readonly Thread _next;
    private readonly AutoResetEvent _nextEvent;
    private readonly int _number;
    public static string Trace = "";

    public Link(int number, AutoResetEvent mine, Thread next, AutoResetEvent nextEvent)
    {
        _number = number;
        _mine = mine;
        _next = next;
        _nextEvent = nextEvent;
    }

    public void Run()
    {
        if (_next != null)
        {
            _next.Start();
            _nextEvent.WaitOne();
            _next.Join();
        }
        Trace += " " + _number;
        _mine.Set();
    }
}

// ---- Threads wait for each other ----------------------------------------------------------

public class Crowd
{
    private readonly EventWaitHandle _start;
    public int Ready;
    public int Through;

    public Crowd(EventWaitHandle start)
    {
        _start = start;
    }

    public void Run()
    {
        Interlocked.Increment(ref Ready);
        _start.WaitOne();
        Interlocked.Increment(ref Through);
    }
}

public class Rally
{
    private readonly AutoResetEvent _mine;
    private readonly AutoResetEvent _other;
    private readonly int _rounds;
    private readonly int _player;
    public static int Strokes;
    public static int OutOfTurn;

    public Rally(int player, AutoResetEvent mine, AutoResetEvent other, int rounds)
    {
        _player = player;
        _mine = mine;
        _other = other;
        _rounds = rounds;
    }

    public void Run()
    {
        for (int i = 0; i < _rounds; i++)
        {
            _mine.WaitOne();
            // Only one of the two runs between the events, so this needs no lock.
            if (Strokes % 2 != _player) OutOfTurn++;
            Strokes++;
            _other.Set();
        }
    }
}

// A queue of work: the event tells the worker that there is something in it.
public class Inbox
{
    private readonly object _gate = new object();
    private readonly int[] _items = new int[64];
    private int _first;
    private int _count;
    private bool _closed;
    private readonly AutoResetEvent _changed = new AutoResetEvent(false);
    private readonly ManualResetEvent _empty = new ManualResetEvent(true);
    public long Sum;
    public int Taken;

    public bool Add(int value)
    {
        lock (_gate)
        {
            if (_count == _items.Length) return false;
            _items[(_first + _count) % _items.Length] = value;
            _count++;
            _empty.Reset();
        }
        _changed.Set();
        return true;
    }

    public void WaitUntilEmpty()
    {
        _empty.WaitOne();
    }

    public void Close()
    {
        lock (_gate) _closed = true;
        _changed.Set();
    }

    public void Work()
    {
        for (;;)
        {
            _changed.WaitOne();
            // One Set can stand for several numbers: everything that is there is taken.
            for (;;)
            {
                int value;
                lock (_gate)
                {
                    if (_count == 0)
                    {
                        _empty.Set();
                        if (_closed) return;
                        break;
                    }
                    value = _items[_first];
                    _first = (_first + 1) % _items.Length;
                    _count--;
                }
                Sum += value;
                Taken++;
            }
        }
    }
}

public class Late
{
    private readonly EventWaitHandle _event;
    private readonly int _milliseconds;

    public Late(EventWaitHandle handle, int milliseconds)
    {
        _event = handle;
        _milliseconds = milliseconds;
    }

    public void Run()
    {
        Thread.Sleep(_milliseconds);
        _event.Set();
    }
}

public static class Program
{
    private static void OneThread()
    {
        ManualResetEvent manual = new ManualResetEvent(false);
        Console.WriteLine("manual, not set: " + manual.WaitOne(0));
        Console.WriteLine("manual, not set, 10 ms: " + manual.WaitOne(10));
        Console.WriteLine("manual, Set: " + manual.Set());
        Console.WriteLine("manual, set: " + manual.WaitOne(0) + " " + manual.WaitOne(10) + " " + manual.WaitOne());
        Console.WriteLine("manual, Reset: " + manual.Reset());
        Console.WriteLine("manual, reset: " + manual.WaitOne(0));
        Console.WriteLine("manual, set from the start: " + new ManualResetEvent(true).WaitOne());

        AutoResetEvent auto = new AutoResetEvent(true);
        Console.WriteLine("auto, set from the start: " + auto.WaitOne(0) + " then " + auto.WaitOne(0));
        auto.Set();
        auto.Set();
        Console.WriteLine("auto, set twice: " + auto.WaitOne() + " then " + auto.WaitOne(10));
        auto.Set();
        auto.Reset();
        Console.WriteLine("auto, set and reset: " + auto.WaitOne(0));

        EventWaitHandle handle = new EventWaitHandle(true, EventResetMode.AutoReset);
        Console.WriteLine("EventWaitHandle, auto: " + handle.WaitOne(0) + " then " + handle.WaitOne(0));
        handle = new EventWaitHandle(false, EventResetMode.ManualReset);
        handle.Set();
        Console.WriteLine("EventWaitHandle, manual: " + handle.WaitOne(0) + " then " + handle.WaitOne(0));

        // Through the base class.
        WaitHandle wait = auto;
        auto.Set();
        Console.WriteLine("WaitHandle: " + wait.WaitOne() + " then " + wait.WaitOne(0));

        using (ManualResetEvent scoped = new ManualResetEvent(false))
        {
            scoped.Set();
            Console.WriteLine("in a using statement: " + scoped.WaitOne(0));
        }
        wait.Close();
        wait.Dispose();

        ManualResetEventSlim slim = new ManualResetEventSlim();
        Console.WriteLine("slim: " + slim.IsSet + " " + slim.Wait(0) + " " + slim.Wait(10));
        slim.Set();
        slim.Wait();
        Console.WriteLine("slim, set: " + slim.IsSet + " " + slim.Wait(0));
        slim.Reset();
        Console.WriteLine("slim, reset: " + slim.IsSet + " " + slim.Wait(0));
        Console.WriteLine("slim, set from the start: " + new ManualResetEventSlim(true).IsSet);
        slim.Dispose();
    }

    private static void WaitForAnotherThread()
    {
        ManualResetEvent done = new ManualResetEvent(false);
        Job job = new Job(done, 100000);
        Thread thread = new Thread(job.Run);
        thread.Start();
        done.WaitOne();
        Console.WriteLine("result behind a manual event: " + job.Result);
        thread.Join();

        AutoResetEvent ready = new AutoResetEvent(false);
        job = new Job(ready, 2000);
        thread = new Thread(job.Run);
        thread.Start();
        Console.WriteLine("result behind an auto event: " + ready.WaitOne(60000) + " " + job.Result + ", event afterwards: " + ready.WaitOne(0));
        thread.Join();

        SlimJob slim = new SlimJob();
        thread = new Thread(slim.Run);
        thread.Start();
        slim.Done.Wait();
        Console.WriteLine("result behind a slim event: " + slim.Result);
        thread.Join();

        // Set before anybody waits.
        job = new Job(ready, 10);
        thread = new Thread(job.Run);
        thread.Start();
        thread.Join();
        Console.WriteLine("result that was ready: " + ready.WaitOne() + " " + job.Result);

        AutoResetEvent[] events = new AutoResetEvent[4];
        Thread[] threads = new Thread[4];
        for (int i = events.Length - 1; i >= 0; i--)
        {
            events[i] = new AutoResetEvent(false);
            bool last = i == events.Length - 1;
            threads[i] = new Thread(new Link(i, events[i], last ? null : threads[i + 1], last ? null : events[i + 1]).Run);
        }
        threads[0].Start();
        events[0].WaitOne();
        threads[0].Join();
        Console.WriteLine("a chain of threads, each waiting for the next:" + Link.Trace);
    }

    private static void WaitForTheStarter()
    {
        // The thread that is started waits for the thread that started it.
        AutoResetEvent go = new AutoResetEvent(false);
        Crowd crowd = new Crowd(go);
        Thread thread = new Thread(crowd.Run);
        thread.Start();
        while (Volatile.Read(ref crowd.Ready) != 1) Thread.Sleep(1);
        go.Set();
        thread.Join();
        Console.WriteLine("a thread that waited for the one that started it: " + crowd.Through);
    }

    private static void EveryThreadOrOne()
    {
        ManualResetEvent start = new ManualResetEvent(false);
        Crowd crowd = new Crowd(start);
        Thread[] threads = new Thread[5];
        for (int i = 0; i < threads.Length; i++)
        {
            threads[i] = new Thread(crowd.Run);
            threads[i].Start();
        }
        while (Volatile.Read(ref crowd.Ready) != threads.Length) Thread.Sleep(1);
        Thread.Sleep(5);
        Console.WriteLine("through before the manual event is set: " + Volatile.Read(ref crowd.Through));
        start.Set();
        for (int i = 0; i < threads.Length; i++) threads[i].Join();
        Console.WriteLine("through after it: " + crowd.Through);

        // An event that resets itself lets one thread through for each Set.
        AutoResetEvent one = new AutoResetEvent(false);
        crowd = new Crowd(one);
        for (int i = 0; i < threads.Length; i++)
        {
            threads[i] = new Thread(crowd.Run);
            threads[i].Start();
        }
        while (Volatile.Read(ref crowd.Ready) != threads.Length) Thread.Sleep(1);
        bool oneEach = true;
        for (int i = 0; i < threads.Length; i++)
        {
            one.Set();
            while (Volatile.Read(ref crowd.Through) != i + 1) Thread.Sleep(1);
            Thread.Sleep(3);
            if (Volatile.Read(ref crowd.Through) != i + 1) oneEach = false;
        }
        for (int i = 0; i < threads.Length; i++) threads[i].Join();
        Console.WriteLine("through the auto event: " + crowd.Through + ", one for each Set: " + oneEach + ", event afterwards: " + one.WaitOne(0));
    }

    private static void TakeTurns()
    {
        AutoResetEvent first = new AutoResetEvent(false);
        AutoResetEvent second = new AutoResetEvent(false);
        Thread one = new Thread(new Rally(0, first, second, 2000).Run);
        Thread two = new Thread(new Rally(1, second, first, 2000).Run);
        two.Start();
        one.Start();
        first.Set();
        one.Join();
        two.Join();
        Console.WriteLine("strokes: " + Rally.Strokes + ", out of turn: " + Rally.OutOfTurn + ", left over: " + first.WaitOne(0) + " " + second.WaitOne(0));
    }

    private static void WorkQueue()
    {
        Inbox inbox = new Inbox();
        Thread worker = new Thread(inbox.Work);
        worker.Start();
        long sum = 0;
        for (int i = 1; i <= 20000; i++)
        {
            // Full: the worker empties it.
            while (!inbox.Add(i)) inbox.WaitUntilEmpty();
            sum += i;
        }
        inbox.WaitUntilEmpty();
        inbox.Close();
        worker.Join();
        Console.WriteLine("worked off: " + inbox.Taken + " numbers, sum as sent: " + (inbox.Sum == sum));
    }

    private static void TimeLimits()
    {
        AutoResetEvent late = new AutoResetEvent(false);
        Thread thread = new Thread(new Late(late, 100).Run);
        thread.Start();
        Console.WriteLine("set after the time limit: " + late.WaitOne(1));
        Console.WriteLine("set within the time limit: " + late.WaitOne(60000));
        thread.Join();

        ManualResetEvent never = new ManualResetEvent(false);
        Crowd crowd = new Crowd(late);
        thread = new Thread(crowd.Run);
        thread.Start();
        Console.WriteLine("nobody sets it: " + never.WaitOne(20));
        late.Set();
        thread.Join();
        Console.WriteLine("through: " + crowd.Through);
    }

    public static void Main()
    {
        OneThread();
        WaitForAnotherThread();
        Console.WriteLine("threads wait for each other");
        WaitForTheStarter();
        EveryThreadOrOne();
        TakeTurns();
        WorkQueue();
        TimeLimits();
        Console.WriteLine("done");
    }
}

using System;
using System.Threading;

// A program that can never start a thread and still looks at its locks and waits: Monitor.Wait
// with a time limit, Pulse, IsEntered, Lock.IsHeldByCurrentThread and events. In a program
// without threads CS2X normally makes "lock" its body alone; here the locks have to be taken,
// because what the program asks about them depends on it.

public class Meter
{
    private readonly object _gate = new object();
    private readonly Lock _lock = new Lock();
    private readonly AutoResetEvent _changed = new AutoResetEvent(false);
    private int _value;

    public void Add(int amount)
    {
        lock (_gate)
        {
            _value += amount;
            Monitor.PulseAll(_gate);
        }
        _changed.Set();
    }

    // Waits until the value is at least "least", for at most that many milliseconds.
    public bool WaitFor(int least, int milliseconds)
    {
        lock (_gate)
        {
            while (_value < least)
            {
                if (!Monitor.Wait(_gate, milliseconds)) return false;
            }
            return true;
        }
    }

    public bool Changed()
    {
        return _changed.WaitOne(0);
    }

    public string Held()
    {
        return Monitor.IsEntered(_gate) + " " + _lock.IsHeldByCurrentThread;
    }

    public string HeldInside()
    {
        lock (_gate)
        {
            lock (_lock)
            {
                return Held();
            }
        }
    }

    public string HeldAfterLeavingEarly(int[] values)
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
        try
        {
            lock (_lock)
            {
                throw new InvalidOperationException("thrown inside the lock");
            }
        }
        catch (InvalidOperationException exception)
        {
            return sum + ", " + exception.Message + ", " + Held();
        }
    }
}

public static class Program
{
    public static void Main()
    {
        Meter meter = new Meter();
        Console.WriteLine("held outside: " + meter.Held());
        Console.WriteLine("held inside: " + meter.HeldInside());
        Console.WriteLine("held after leaving locks early: " + meter.HeldAfterLeavingEarly(new int[] { 1, -5, 2, 5000, 4 }));

        Console.WriteLine("changed before: " + meter.Changed());
        meter.Add(5);
        Console.WriteLine("changed after: " + meter.Changed() + " then " + meter.Changed());
        Console.WriteLine("reached already: " + meter.WaitFor(5, 10));
        Console.WriteLine("never reached: " + meter.WaitFor(6, 10) + ", held afterwards: " + meter.Held());

        ManualResetEventSlim slim = new ManualResetEventSlim(false);
        Console.WriteLine("slim: " + slim.Wait(5));
        slim.Set();
        Console.WriteLine("slim, set: " + slim.Wait(5) + " " + slim.IsSet);
        Console.WriteLine("done");
    }
}
using System;
using System.Threading;

// Shows at run time what --argument-checks adds to Monitor.Wait, Pulse and PulseAll and to the
// events, without undefined behaviour in either build. A thread that pulses or waits for an
// object whose lock it does not hold gets SynchronizationLockException in .NET; in a default
// build of CS2X the call does nothing and Wait returns false at once (expected.txt). The same
// goes for "no object" and for a time limit below -1, which is no time limit in a default
// build. With argument checks all of them throw what .NET throws (expected.argument-checks.txt).
public static class Program
{
    private static string Pulse(object gate)
    {
        try
        {
            Monitor.Pulse(gate);
            return "nothing";
        }
        catch (SynchronizationLockException)
        {
            return "SynchronizationLockException";
        }
        catch (ArgumentNullException)
        {
            return "ArgumentNullException";
        }
    }

    private static string PulseAll(object gate)
    {
        try
        {
            Monitor.PulseAll(gate);
            return "nothing";
        }
        catch (SynchronizationLockException)
        {
            return "SynchronizationLockException";
        }
        catch (ArgumentNullException)
        {
            return "ArgumentNullException";
        }
    }

    private static string Wait(object gate, int milliseconds)
    {
        try
        {
            return Monitor.Wait(gate, milliseconds).ToString();
        }
        catch (SynchronizationLockException)
        {
            return "SynchronizationLockException";
        }
        catch (ArgumentNullException)
        {
            return "ArgumentNullException";
        }
        catch (ArgumentOutOfRangeException)
        {
            return "ArgumentOutOfRangeException";
        }
    }

    private static string WaitOne(WaitHandle handle, int milliseconds)
    {
        try
        {
            return handle.WaitOne(milliseconds).ToString();
        }
        catch (ArgumentOutOfRangeException)
        {
            return "ArgumentOutOfRangeException";
        }
    }

    private static string WaitSlim(ManualResetEventSlim slim, int milliseconds)
    {
        try
        {
            return slim.Wait(milliseconds).ToString();
        }
        catch (ArgumentOutOfRangeException)
        {
            return "ArgumentOutOfRangeException";
        }
    }

    public static void Main()
    {
        object gate = new object();
        Console.WriteLine("Pulse without the lock: " + Pulse(gate));
        Console.WriteLine("PulseAll without the lock: " + PulseAll(gate));
        Console.WriteLine("Wait without the lock: " + Wait(gate, 10));
        Console.WriteLine("Wait without the lock or a time limit: " + Wait(gate, -1));
        Console.WriteLine("Pulse of no object: " + Pulse(null));
        Console.WriteLine("PulseAll of no object: " + PulseAll(null));
        Console.WriteLine("Wait for no object: " + Wait(null, 10));

        lock (gate)
        {
            Console.WriteLine("Pulse with the lock: " + Pulse(gate));
            Console.WriteLine("PulseAll with the lock: " + PulseAll(gate));
            Console.WriteLine("Wait with the lock: " + Wait(gate, 10));
            Console.WriteLine("lock held: " + Monitor.IsEntered(gate));
        }
        Console.WriteLine("lock held afterwards: " + Monitor.IsEntered(gate));

        // Set, so that the default build, which takes -2 for no time limit, does not wait.
        ManualResetEvent manual = new ManualResetEvent(true);
        AutoResetEvent auto = new AutoResetEvent(true);
        ManualResetEventSlim slim = new ManualResetEventSlim(true);
        Console.WriteLine("WaitOne(-2) of a manual event: " + WaitOne(manual, -2));
        Console.WriteLine("WaitOne(-2) of an auto event: " + WaitOne(auto, -2));
        Console.WriteLine("Wait(-2) of a slim event: " + WaitSlim(slim, -2));
        Console.WriteLine("WaitOne(-1): " + WaitOne(manual, -1) + " " + WaitSlim(slim, -1));
    }
}
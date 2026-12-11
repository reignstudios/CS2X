using System;
using System.Threading;

public class Counter
{
    private readonly object _gate = new object();
    private volatile int _seen;
    private int _total;
    private long _wide;

    [ThreadStatic]
    private static int _perThread;

    public int Add(int value)
    {
        lock (_gate)
        {
            _total += value;
            _seen = value;
            lock (_gate)
            {
                _perThread++;
            }
            if (value == 3) return -1;
        }
        return _total;
    }

    public void Throwing()
    {
        try
        {
            lock (_gate)
            {
                _total = 100;
                throw new InvalidOperationException("inside");
            }
        }
        catch (InvalidOperationException e)
        {
            Console.WriteLine("caught " + e.Message + " " + _total);
        }
    }

    public static void Main()
    {
        Counter c = new Counter();
        Console.WriteLine(c.Add(1));
        Console.WriteLine(c.Add(2));
        Console.WriteLine(c.Add(3));
        Console.WriteLine(c._seen);
        Console.WriteLine(_perThread);
        c.Throwing();
        Console.WriteLine(Interlocked.Increment(ref c._total));
        Console.WriteLine(Interlocked.Add(ref c._total, 10));
        Console.WriteLine(Interlocked.Exchange(ref c._total, 5));
        Console.WriteLine(Interlocked.CompareExchange(ref c._total, 7, 5));
        Console.WriteLine(Interlocked.CompareExchange(ref c._total, 9, 5));
        Console.WriteLine(c._total);
        Console.WriteLine(Interlocked.Increment(ref c._wide));
        Console.WriteLine(Interlocked.Add(ref c._wide, 4000000000L));
        Console.WriteLine(Interlocked.Decrement(ref c._wide));
        string s = "a";
        Console.WriteLine(Interlocked.Exchange(ref s, "b") + s);
    }
}
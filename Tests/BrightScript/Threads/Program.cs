using System;
using System.Threading;

// What a program that starts threads is made of on the BrightScript target, in a few lines:
// Thread.Start and Join, "lock" on an object and on a System.Threading.Lock, a [ThreadStatic]
// field, a loop, and a method that calls itself. BrightScriptThreadTests reads the BrightScript
// of it. Every thread adds 3000 to the same total, so it prints the same however they take turns.
public class Counter
{
    private readonly object _gate = new object();
    private readonly Lock _lock = new Lock();
    public int Total;
    public int Rounds;

    [ThreadStatic] private static int t_mine;

    public void Add(int amount)
    {
        lock (_gate)
        {
            Total += amount;
        }
    }

    public int Count()
    {
        lock (_lock) return ++Rounds;
    }

    public void Work()
    {
        for (int i = 0; i < 3000; i++)
        {
            Add(1);
            t_mine++;
        }
        Count();
        Console.WriteLine("worked " + t_mine);
    }

    public static int Depth(int n)
    {
        return n == 0 ? 0 : 1 + Depth(n - 1);
    }
}

public static class Program
{
    public static void Main()
    {
        Counter counter = new Counter();
        Thread first = new Thread(counter.Work);
        Thread second = new Thread(counter.Work);
        first.Start();
        second.Start();
        counter.Work();
        first.Join();
        second.Join();
        Console.WriteLine(counter.Total + " " + counter.Rounds + " " + Counter.Depth(10));
    }
}

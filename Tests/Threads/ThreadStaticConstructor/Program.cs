using System;
using System.Threading;

// Static constructors and threads. A type is constructed once, and every thread that uses it
// finds what its static constructor made, whichever thread comes first; a type whose
// construction needs a type that needs it goes on with what is there.
//
// CS2X runs every static constructor on the first thread before Main (DOCS.md, "When a static
// constructor runs"), so no thread ever finds a type that another thread is constructing.
// What a .NET program does differently when a static constructor starts a thread itself is in
// Tests/Runtime/StaticConstructorThread.

public static class Counter
{
    public static int Busy;
    public static int Shared;
}

public static class Busy
{
    public static readonly int Value = Compute();

    private static int Compute()
    {
        Counter.Busy++;
        int value = 7;
        for (int i = 0; i < 3000000; i++) value = (value * 33 + i) % 1000003;
        return value;
    }
}

public static class First
{
    public static readonly int Value = Second.Value + 1;
}

public static class Second
{
    // First is being constructed when this runs: its Value is still 0.
    public static readonly int Value = First.Value + 10;
}

public static class Shared
{
    public static readonly object Gate = new object();
    public static readonly int[] Table = Fill();
    public static int Total;

    private static int[] Fill()
    {
        Counter.Shared++;
        int[] table = new int[8];
        for (int i = 0; i < table.Length; i++) table[i] = i * i;
        return table;
    }
}

public static class Program
{
    private static int[] s_seen = new int[6];

    private static void ReadBusy(object argument)
    {
        s_seen[((Argument)argument).Number] = Busy.Value;
    }

    private static void AddTable(object argument)
    {
        int index = ((Argument)argument).Number;
        for (int round = 0; round < 1000; round++)
        {
            lock (Shared.Gate)
            {
                Shared.Total += Shared.Table[index];
            }
        }
    }

    public static void Main()
    {
        Thread[] threads = new Thread[6];
        for (int i = 0; i < threads.Length; i++)
        {
            threads[i] = new Thread(ReadBusy);
            threads[i].Start(new Argument(i));
        }
        int mine = Busy.Value;
        for (int i = 0; i < threads.Length; i++) threads[i].Join();
        bool same = true;
        for (int i = 0; i < threads.Length; i++)
        {
            if (s_seen[i] != mine) same = false;
        }
        Console.WriteLine("constructed " + Counter.Busy + " time(s), value " + mine + ", the same in every thread: " + same);

        Console.WriteLine("a type that needs itself: " + First.Value + " " + Second.Value);

        Thread[] adders = new Thread[8];
        for (int i = 0; i < adders.Length; i++)
        {
            adders[i] = new Thread(AddTable);
            adders[i].Start(new Argument(i));
        }
        for (int i = 0; i < adders.Length; i++) adders[i].Join();
        Console.WriteLine("constructed " + Counter.Shared + " time(s), a lock and a table made by a static constructor: " + Shared.Total);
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

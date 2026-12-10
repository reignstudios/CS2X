using System;
using System.Threading;

// Threads that are inside calls of the system when the collector looks at them. Every worker
// makes an object that only one local of its loop refers to, gives up the processor (a call of
// the system with real threads, a switch to another thread when they are emulated), and then
// reads the object back. Meanwhile the main thread collects again and again and fills what a
// collection frees with objects of the same size and other contents.
//
// A collector that reads the registers of the other threads must get those the thread has
// now, also while the thread enters or leaves a call of the system. An object it misses is
// freed, and comes back with the contents the main thread writes.

public class Cell
{
    public int Value;
    public int Check;
    public Cell Other;
}

public class Worker
{
    private readonly int _seed;
    public int Rounds;
    public int Wrong;
    public long Filled;
    public int Depth;

    public Worker(int seed)
    {
        _seed = seed;
    }

    // The objects of the last rounds. An object comes here after the call it was held across.
    private readonly Cell[] _kept = new Cell[64];

    private void Verify(Cell cell, int round)
    {
        if (cell.Value != _seed * 1000000 + round || cell.Check != ~cell.Value || cell.Other == null || cell.Other.Value != round) Wrong++;
    }

    // Some frames further down the stack than Run: the object of the round is held here only,
    // by a local, across the call.
    private int Hold(int depth, int round)
    {
        if (depth > 0) return Hold(depth - 1, round) + 1;

        Cell cell = new Cell();
        cell.Value = _seed * 1000000 + round;
        cell.Check = ~cell.Value;
        cell.Other = new Cell();
        cell.Other.Value = round;
        Thread.Yield();

        // An object that a collection freed during that call is handed out again some time
        // later, to this thread or another, so it is looked at 64 rounds from now.
        for (int k = 0; k < 16; k++)
        {
            Cell filler = new Cell();
            filler.Value = 7;
            filler.Check = 7;
            Filled += filler.Value;
        }
        Cell old = _kept[round & 63];
        _kept[round & 63] = cell;
        if (old != null) Verify(old, round - 64);
        return 0;
    }

    public void Run()
    {
        const int Count = 20000;
        for (int round = 0; round < Count; round++)
        {
            // The call before the one in Hold is made from here, with less of the stack in use.
            Thread.Yield();
            Depth += Hold(5, round);
            Rounds++;
        }
        for (int round = Count - 64; round < Count; round++) Verify(_kept[round & 63], round);
    }
}
public static class Program
{
    public static void Main()
    {
        const int Threads = 4;
        Worker[] workers = new Worker[Threads];
        Thread[] threads = new Thread[Threads];
        for (int i = 0; i < Threads; i++)
        {
            workers[i] = new Worker(i + 1);
            threads[i] = new Thread(workers[i].Run);
            threads[i].Start();
        }

        int collections = 0;
        long filled = 0;
        for (int i = 0; i < 1500; i++)
        {
            GC.Collect();
            collections++;
            for (int k = 0; k < 400; k++)
            {
                Cell filler = new Cell();
                filler.Value = 7;
                filler.Check = 7;
                filled += filler.Value;
            }
            Thread.Yield();
        }
        for (int i = 0; i < Threads; i++) threads[i].Join();

        for (int i = 0; i < Threads; i++)
        {
            Console.WriteLine("thread " + (i + 1) + ": " + workers[i].Rounds + " rounds, depth " + workers[i].Depth + ", " + workers[i].Wrong + " objects lost");
        }
        Console.WriteLine("collections asked for: " + collections + ", filled " + filled);
        Console.WriteLine("done");
    }
}

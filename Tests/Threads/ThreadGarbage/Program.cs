using System;
using System.Threading;

// Threads and the garbage collector. Every thread keeps data that only its own locals refer to,
// while it and the other threads allocate enough garbage for many collections; the threads are
// interrupted at any point of that. At the end every thread's data must be what it built: the
// collector has to find what a thread holds on its stack while that thread does not run.

public class Node
{
    public Node Left;
    public Node Right;
    public int Value;
    public string Text;
}

public class Worker
{
    private readonly int _seed;
    public long Sum;
    public int Count;
    public int Depth;
    public bool TextsRight;
    public int Rounds;

    public Worker(int seed)
    {
        _seed = seed;
    }

    private static Node Build(int depth, ref int next)
    {
        Node node = new Node();
        node.Value = next++;
        node.Text = "n" + node.Value;
        if (depth > 0)
        {
            node.Left = Build(depth - 1, ref next);
            node.Right = Build(depth - 1, ref next);
        }
        return node;
    }

    private static long Walk(Node node, ref int count, ref bool textsRight)
    {
        if (node == null) return 0;
        count++;
        if (node.Text != "n" + node.Value) textsRight = false;
        return node.Value + Walk(node.Left, ref count, ref textsRight) + Walk(node.Right, ref count, ref textsRight);
    }

    private static int DepthOf(Node node)
    {
        int depth = 0;
        while (node != null)
        {
            depth++;
            node = node.Left;
        }
        return depth;
    }

    public void Run()
    {
        // Held by locals of this method only, across everything below.
        int next = _seed * 100000;
        Node tree = Build(9, ref next);
        int[] numbers = new int[2000];
        for (int i = 0; i < numbers.Length; i++) numbers[i] = _seed + i;
        string[] words = new string[200];
        for (int i = 0; i < words.Length; i++) words[i] = "w" + (_seed * 1000 + i);

        // Garbage, some of it in structures that live for a while.
        Node chain = null;
        long garbage = 0;
        for (int round = 0; round < 300; round++)
        {
            for (int i = 0; i < 200; i++)
            {
                int[] block = new int[32 + (i & 31)];
                block[0] = i;
                garbage += block[0];
                Node link = new Node();
                link.Left = chain;
                link.Value = i;
                chain = link;
            }
            if (round % 8 == 0) chain = null;
            string text = "round " + round + " of thread " + _seed;
            garbage += text.Length;
            if (round % 50 == 49) Thread.Sleep(1);
            Rounds++;
        }

        bool textsRight = true;
        int count = 0;
        long sum = Walk(tree, ref count, ref textsRight);
        for (int i = 0; i < numbers.Length; i++) sum += numbers[i];
        for (int i = 0; i < words.Length; i++)
        {
            if (words[i] != "w" + (_seed * 1000 + i)) textsRight = false;
        }
        Sum = sum;
        Count = count;
        Depth = DepthOf(tree);
        TextsRight = textsRight && garbage > 0;
    }
}

public static class Program
{
    public static void Main()
    {
        const int Threads = 6;
        Worker[] workers = new Worker[Threads];
        Thread[] threads = new Thread[Threads];
        for (int i = 0; i < Threads; i++)
        {
            workers[i] = new Worker(i + 1);
            threads[i] = new Thread(workers[i].Run);
            threads[i].Start();
        }

        // The main thread collects while the others work.
        int collections = 0;
        for (int i = 0; i < 20; i++)
        {
            GC.Collect();
            collections++;
            Thread.Sleep(1);
        }
        for (int i = 0; i < Threads; i++) threads[i].Join();
        GC.Collect();

        for (int i = 0; i < Threads; i++)
        {
            Worker worker = workers[i];
            Console.WriteLine("thread " + (i + 1) + ": " + worker.Count + " nodes, depth " + worker.Depth + ", sum " + worker.Sum
                + ", texts right " + worker.TextsRight + ", rounds " + worker.Rounds);
        }
        Console.WriteLine("collections asked for: " + collections);

        // Threads that have ended leave nothing behind that keeps the program from going on: many, one after the other.
        long total = 0;
        for (int i = 0; i < 300; i++)
        {
            Worker worker = new Worker(1);
            Thread thread = new Thread(worker.Run);
            if (i % 30 == 0)
            {
                thread.Start();
                thread.Join();
                total += worker.Sum;
            }
        }
        Console.WriteLine("ten more threads, one after the other: " + total);
        Console.WriteLine("done");
    }
}

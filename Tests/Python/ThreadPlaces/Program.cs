using System;
using System.Threading;

// What the Python target does for a program with threads, on every kind of variable:
// Interlocked and Volatile on a static field, a field of an object, a field of a struct in an
// object, an element of an array, a local that is passed by reference and a [ThreadStatic]
// field; [ThreadStatic] fields with and without an initial value, and one passed by reference;
// Monitor.Wait and Pulse in a program that also calls Monitor.Enter and Exit itself; a lock
// that another thread holds (TryEnter and Join with a time limit); and "lock" on a Lock.
// It prints the same on every run, and what .NET prints.
public struct Pair
{
    public int Count;
    public long Wide;
}

public class Node
{
    public int Value;
    public Node Next;

    public Node(int value)
    {
        Value = value;
    }
}

public class Box
{
    public int Count;
    public long Wide;
    public Node Head;
    public Pair Pair;
    public bool Done;
}

public class Queue
{
    private readonly object _gate = new object();
    private readonly int[] _items = new int[8];
    private int _count;
    private int _head;

    public void Put(int item)
    {
        Monitor.Enter(_gate);
        try
        {
            while (_count == _items.Length) Monitor.Wait(_gate);
            _items[(_head + _count) % _items.Length] = item;
            _count++;
            Monitor.PulseAll(_gate);
        }
        finally
        {
            Monitor.Exit(_gate);
        }
    }

    public int Take()
    {
        lock (_gate)
        {
            while (_count == 0) Monitor.Wait(_gate);
            int item = _items[_head];
            _head = (_head + 1) % _items.Length;
            _count--;
            Monitor.PulseAll(_gate);
            return item;
        }
    }
}

public static class Program
{
    private const int Workers = 4;
    private const int Rounds = 2000;

    private static int s_count;
    private static long s_wide;
    private static Node s_head;
    private static bool s_flag;
    private static readonly Box s_box = new Box();
    private static readonly int[] s_ints = new int[4];
    private static readonly long[] s_longs = new long[2];
    private static readonly Node[] s_nodes = new Node[1];
    private static readonly int[] s_seen = new int[Workers];
    private static readonly int[] s_initial = new int[Workers];
    private static readonly string[] s_names = new string[Workers];
    private static readonly Queue s_queue = new Queue();
    private static long s_taken;
    private static readonly Lock s_lock = new Lock();
    private static int s_locked;
    private static readonly object s_gate = new object();
    private static readonly ManualResetEvent s_held = new ManualResetEvent(false);
    private static readonly ManualResetEvent s_release = new ManualResetEvent(false);

    [ThreadStatic]
    private static int t_count;

    [ThreadStatic]
    private static string t_name;

    [ThreadStatic]
    private static int t_initial = 7;

    private static void Bump(ref int value)
    {
        Interlocked.Increment(ref value);
        Interlocked.Add(ref value, 10);
    }

    private static void Work(object argument)
    {
        int worker = ((Argument)argument).Number;
        s_initial[worker] = t_initial;
        t_name = "worker " + worker.ToString();
        for (int i = 0; i < Rounds; i++)
        {
            Interlocked.Increment(ref s_count);
            Interlocked.Add(ref s_wide, 3000000000L);
            Interlocked.Increment(ref s_box.Count);
            Interlocked.Decrement(ref s_box.Wide);
            Interlocked.Increment(ref s_box.Pair.Count);
            Interlocked.Add(ref s_box.Pair.Wide, 2);
            Interlocked.Increment(ref s_ints[i & 3]);
            Interlocked.Add(ref s_longs[i & 1], i);
            t_count++;
            lock (s_lock)
            {
                s_locked++;
            }
        }

        // A stack without a lock, in a static field, in a field and in an element.
        for (int i = 0; i < 500; i++)
        {
            Node node = new Node(1);
            Node head;
            do
            {
                head = Volatile.Read(ref s_head);
                node.Next = head;
            }
            while (Interlocked.CompareExchange(ref s_head, node, head) != head);

            node = new Node(2);
            do
            {
                head = s_box.Head;
                node.Next = head;
            }
            while (Interlocked.CompareExchange(ref s_box.Head, node, head) != head);

            node = new Node(3);
            do
            {
                head = s_nodes[0];
                node.Next = head;
            }
            while (Interlocked.CompareExchange(ref s_nodes[0], node, head) != head);
        }

        for (int i = 1; i <= 100; i++) s_queue.Put(i);
        s_seen[worker] = t_count;
        s_names[worker] = t_name;
    }

    private static void Take()
    {
        long sum = 0;
        for (int i = 0; i < Workers * 100; i++) sum += s_queue.Take();
        Interlocked.Exchange(ref s_taken, sum);
        Volatile.Write(ref s_flag, true);
    }

    private static void Hold()
    {
        lock (s_gate)
        {
            s_held.Set();
            s_release.WaitOne();
        }
    }

    private static int Sum(Node node)
    {
        int sum = 0;
        while (node != null)
        {
            sum += node.Value;
            node = node.Next;
        }
        return sum;
    }

    public static void Main()
    {
        t_count = 5;
        t_name = "main";

        Thread taker = new Thread(Take);
        taker.Start();
        Thread[] threads = new Thread[Workers];
        for (int i = 0; i < Workers; i++)
        {
            threads[i] = new Thread(Work);
            threads[i].Start(new Argument(i));
        }
        for (int i = 0; i < Workers; i++) threads[i].Join();
        taker.Join();

        Console.WriteLine("static: " + s_count.ToString() + " " + s_wide.ToString());
        Console.WriteLine("field: " + s_box.Count.ToString() + " " + s_box.Wide.ToString());
        Console.WriteLine("field of a struct: " + s_box.Pair.Count.ToString() + " " + s_box.Pair.Wide.ToString());
        Console.WriteLine("elements: " + s_ints[0].ToString() + " " + s_ints[1].ToString() + " " + s_ints[2].ToString() + " " + s_ints[3].ToString()
            + ", " + s_longs[0].ToString() + " " + s_longs[1].ToString());
        Console.WriteLine("stacks: " + Sum(s_head).ToString() + " " + Sum(s_box.Head).ToString() + " " + Sum(s_nodes[0]).ToString());
        Console.WriteLine("queue: " + Interlocked.Read(ref s_taken).ToString() + " " + Volatile.Read(ref s_flag).ToString());

        for (int i = 0; i < Workers; i++)
        {
            Console.WriteLine("thread statics of " + s_names[i] + ": " + s_seen[i].ToString() + ", initial " + s_initial[i].ToString());
        }
        Console.WriteLine("thread statics of " + t_name + ": " + t_count.ToString() + ", initial " + t_initial.ToString());

        // A [ThreadStatic] field that is passed by reference, and one an atomic operation is given directly.
        Bump(ref t_count);
        int bumped = t_count;
        Console.WriteLine("thread static by reference: " + bumped.ToString() + " " + Interlocked.Add(ref t_count, 4).ToString() + " " + Interlocked.Exchange(ref t_name, "changed") + " " + t_name);

        // A Lock, and a lock another thread holds.
        Console.WriteLine("Lock: " + s_locked.ToString() + " " + s_lock.IsHeldByCurrentThread.ToString());
        Thread holder = new Thread(Hold);
        holder.Start();
        s_held.WaitOne();
        bool entered = Monitor.TryEnter(s_gate, 20);
        bool ended = holder.Join(20);
        s_release.Set();
        holder.Join();
        bool later = Monitor.TryEnter(s_gate, 1000);
        Console.WriteLine("a lock that is held: " + entered.ToString() + " " + ended.ToString() + ", afterwards: " + later.ToString() + " " + Monitor.IsEntered(s_gate).ToString() + " " + holder.Join(0).ToString());
        if (later) Monitor.Exit(s_gate);

        // A local that is passed by reference, and one that an atomic operation is given directly.
        int local = 1;
        Bump(ref local);
        int old = Interlocked.Exchange(ref local, 100);
        int seen = Interlocked.CompareExchange(ref local, local + 1, 100);
        long wide = 5000000000L;
        long sum = Interlocked.Add(ref wide, wide);
        Console.WriteLine("locals: " + old.ToString() + " " + seen.ToString() + " " + local.ToString() + " " + sum.ToString() + " " + Interlocked.Decrement(ref wide).ToString());

        Node first = new Node(1);
        Node second = new Node(2);
        Node place = first;
        Node was = Interlocked.Exchange(ref place, second);
        Node kept = Interlocked.CompareExchange(ref place, null, first);
        Node gone = Interlocked.CompareExchange(ref place, null, second);
        Console.WriteLine("references: " + was.Value.ToString() + " " + kept.Value.ToString() + " " + gone.Value.ToString() + " " + (place == null).ToString());

        Volatile.Write(ref s_box.Done, true);
        Volatile.Write(ref s_ints[0], -1);
        Volatile.Write(ref s_box.Wide, 9000000000L);
        Interlocked.MemoryBarrier();
        Console.WriteLine("volatile: " + Volatile.Read(ref s_box.Done).ToString() + " " + Volatile.Read(ref s_ints[0]).ToString() + " " + Volatile.Read(ref s_box.Wide).ToString());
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

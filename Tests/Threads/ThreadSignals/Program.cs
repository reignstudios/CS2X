using System;
using System.Threading;

// Monitor.Wait, Pulse and PulseAll: a thread that holds the lock of an object leaves it and
// waits until another thread, holding the same lock, pulses the object.
//
// The first parts are waits that a thread which has not begun yet can end, or that end by
// themselves; those also run where a thread runs to its end once it has begun (nested
// emulation). From "two threads take turns" on, threads that have begun wait for each other,
// which needs a stack per thread; the nested kind reports that and ends.

// ---- A thread waits for a condition that a second thread makes true -----------------------

public class Order
{
    private readonly object _gate = new object();
    private bool _ready;
    private int _value;

    public void Deliver()
    {
        int sum = 0;
        for (int i = 1; i <= 1000; i++) sum += i;
        lock (_gate)
        {
            _value = sum;
            _ready = true;
            Monitor.Pulse(_gate);
        }
    }

    public int Take()
    {
        lock (_gate)
        {
            while (!_ready) Monitor.Wait(_gate);
            return _value;
        }
    }
}

// ---- Wait leaves a lock that was entered more than once, and enters it as often again -----

public class Twice
{
    public readonly object Gate = new object();
    public bool Done;
    public bool HelperHadTheLock;

    public void Help()
    {
        // Only possible while the waiting thread is out of the lock altogether.
        lock (Gate)
        {
            HelperHadTheLock = true;
            Done = true;
            Monitor.PulseAll(Gate);
        }
    }
}

// ---- Two threads take turns ---------------------------------------------------------------

public class Table
{
    private readonly object _gate = new object();
    private readonly int _rounds;
    private int _turn;
    public int Strokes;
    public int OutOfTurn;

    public Table(int rounds)
    {
        _rounds = rounds;
    }

    public void Play(int player)
    {
        for (int i = 0; i < _rounds; i++)
        {
            lock (_gate)
            {
                while (_turn != player) Monitor.Wait(_gate);
                if (Strokes % 2 != player) OutOfTurn++;
                Strokes++;
                _turn = 1 - player;
                Monitor.Pulse(_gate);
            }
        }
    }
}

public class Player
{
    private readonly Table _table;
    private readonly int _number;

    public Player(Table table, int number)
    {
        _table = table;
        _number = number;
    }

    public void Run()
    {
        _table.Play(_number);
    }
}

// ---- PulseAll lets every waiting thread go on; Pulse one, the one that has waited longest --

public class Door
{
    public readonly object Gate = new object();
    public bool Open;
    public int Waiting;
    public int Through;

    public void Pass()
    {
        lock (Gate)
        {
            Waiting++;
            while (!Open) Monitor.Wait(Gate);
            Through++;
        }
    }
}

public class Line
{
    public readonly object Gate = new object();
    public int Waiting;
    public int Served;
    public readonly int[] Sequence = new int[8];

    public void Stand(int customer)
    {
        lock (Gate)
        {
            Waiting++;
            // No loop: a thread only comes back from Wait when it has been pulsed.
            Monitor.Wait(Gate);
            Sequence[Served] = customer;
            Served++;
        }
    }

    public int WaitingNow()
    {
        lock (Gate) return Waiting;
    }

    public int ServedNow()
    {
        lock (Gate) return Served;
    }
}

public class Customer
{
    private readonly Line _line;
    private readonly int _number;

    public Customer(Line line, int number)
    {
        _line = line;
        _number = number;
    }

    public void Run()
    {
        _line.Stand(_number);
    }
}

// ---- A shelf of a few places between threads that fill it and threads that empty it ------

public class Shelf
{
    private readonly object _gate = new object();
    private readonly int[] _items;
    private int _first;
    private int _count;
    private bool _closed;
    public int Most;

    public Shelf(int capacity)
    {
        _items = new int[capacity];
    }

    public void Put(int value)
    {
        lock (_gate)
        {
            while (_count == _items.Length) Monitor.Wait(_gate);
            _items[(_first + _count) % _items.Length] = value;
            _count++;
            if (_count > Most) Most = _count;
            Monitor.PulseAll(_gate);
        }
    }

    // False when the shelf is closed and empty.
    public bool Take(out int value)
    {
        lock (_gate)
        {
            while (_count == 0)
            {
                if (_closed)
                {
                    value = 0;
                    return false;
                }
                Monitor.Wait(_gate);
            }
            value = _items[_first];
            _first = (_first + 1) % _items.Length;
            _count--;
            Monitor.PulseAll(_gate);
            return true;
        }
    }

    public void Close()
    {
        lock (_gate)
        {
            _closed = true;
            Monitor.PulseAll(_gate);
        }
    }
}

public class Producer
{
    private readonly Shelf _shelf;
    private readonly int _from;
    private readonly int _count;

    public Producer(Shelf shelf, int from, int count)
    {
        _shelf = shelf;
        _from = from;
        _count = count;
    }

    public void Run()
    {
        for (int i = 0; i < _count; i++) _shelf.Put(_from + i);
    }
}

public class Consumer
{
    private readonly Shelf _shelf;
    public long Sum;
    public int Count;

    public Consumer(Shelf shelf)
    {
        _shelf = shelf;
    }

    public void Run()
    {
        int value;
        while (_shelf.Take(out value))
        {
            Sum += value;
            Count++;
        }
    }
}

public static class Program
{
    private static void WaitsThatEndByThemselves()
    {
        object gate = new object();
        Console.WriteLine("held before the lock: " + Monitor.IsEntered(gate));
        lock (gate)
        {
            Console.WriteLine("held inside the lock: " + Monitor.IsEntered(gate));
            bool pulsed = Monitor.Wait(gate, 20);
            Console.WriteLine("wait with a time limit and nobody to pulse: " + pulsed + ", lock held after it: " + Monitor.IsEntered(gate));
            pulsed = Monitor.Wait(gate, 0);
            Console.WriteLine("wait with no time at all: " + pulsed + ", lock held after it: " + Monitor.IsEntered(gate));

            // A pulse is not kept for a thread that waits later.
            Monitor.Pulse(gate);
            Monitor.PulseAll(gate);
            pulsed = Monitor.Wait(gate, 10);
            Console.WriteLine("wait after a pulse nobody waited for: " + pulsed);
        }
        Console.WriteLine("held after the lock: " + Monitor.IsEntered(gate));

        Monitor.Enter(gate);
        Monitor.Enter(gate);
        Monitor.Exit(gate);
        Console.WriteLine("entered twice and left once: " + Monitor.IsEntered(gate));
        Monitor.Exit(gate);
        Console.WriteLine("left twice: " + Monitor.IsEntered(gate));

        Lock other = new Lock();
        Console.WriteLine("Lock held before: " + other.IsHeldByCurrentThread);
        lock (other)
        {
            Console.WriteLine("Lock held inside: " + other.IsHeldByCurrentThread);
        }
        other.Enter();
        Console.WriteLine("Lock held after Enter: " + other.IsHeldByCurrentThread);
        other.Exit();
        Console.WriteLine("Lock held after Exit: " + other.IsHeldByCurrentThread);
    }

    private static void WaitForAnotherThread()
    {
        Order order = new Order();
        Thread thread = new Thread(order.Deliver);
        thread.Start();
        Console.WriteLine("waited for the other thread's result: " + order.Take());
        thread.Join();

        // The result is there before anybody waits for it: no wait at all.
        order = new Order();
        thread = new Thread(order.Deliver);
        thread.Start();
        thread.Join();
        Console.WriteLine("result that was ready: " + order.Take());
    }

    private static void WaitInsideTwoLocks()
    {
        Twice twice = new Twice();
        Thread helper = new Thread(twice.Help);
        lock (twice.Gate)
        {
            lock (twice.Gate)
            {
                helper.Start();
                while (!twice.Done) Monitor.Wait(twice.Gate);
                Console.WriteLine("the other thread had the lock meanwhile: " + twice.HelperHadTheLock);
                Console.WriteLine("held after the wait: " + Monitor.IsEntered(twice.Gate));
            }
            Console.WriteLine("held after leaving once: " + Monitor.IsEntered(twice.Gate));
        }
        Console.WriteLine("held after leaving twice: " + Monitor.IsEntered(twice.Gate));
        helper.Join();
    }

    private static void TakeTurns()
    {
        Table table = new Table(2000);
        Thread first = new Thread(new Player(table, 0).Run);
        Thread second = new Thread(new Player(table, 1).Run);
        second.Start();
        first.Start();
        first.Join();
        second.Join();
        Console.WriteLine("strokes: " + table.Strokes + ", out of turn: " + table.OutOfTurn);
    }

    private static void EveryThreadOrOne()
    {
        Door door = new Door();
        Thread[] threads = new Thread[5];
        for (int i = 0; i < threads.Length; i++)
        {
            threads[i] = new Thread(door.Pass);
            threads[i].Start();
        }
        for (;;)
        {
            lock (door.Gate)
            {
                if (door.Waiting == threads.Length) break;
            }
            Thread.Sleep(1);
        }
        Console.WriteLine("through the closed door: " + door.Through);
        lock (door.Gate)
        {
            door.Open = true;
            Monitor.PulseAll(door.Gate);
        }
        for (int i = 0; i < threads.Length; i++) threads[i].Join();
        Console.WriteLine("through the open door: " + door.Through);

        // One pulse, one thread: the one that has waited longest.
        Line line = new Line();
        Thread[] customers = new Thread[4];
        for (int i = 0; i < customers.Length; i++)
        {
            customers[i] = new Thread(new Customer(line, i).Run);
            customers[i].Start();
            // In the line before the next one comes.
            while (line.WaitingNow() != i + 1) Thread.Sleep(1);
        }
        bool oneEach = true;
        for (int i = 0; i < customers.Length; i++)
        {
            lock (line.Gate)
            {
                Monitor.Pulse(line.Gate);
            }
            while (line.ServedNow() != i + 1) Thread.Sleep(1);
            Thread.Sleep(3);
            if (line.ServedNow() != i + 1) oneEach = false;
        }
        for (int i = 0; i < customers.Length; i++) customers[i].Join();
        string order = "";
        for (int i = 0; i < line.Served; i++) order += " " + line.Sequence[i];
        Console.WriteLine("served in the order they came:" + order + ", one for each pulse: " + oneEach);
    }

    private static void FillAndEmpty()
    {
        Shelf shelf = new Shelf(4);
        Producer[] producers = new Producer[3];
        Consumer[] consumers = new Consumer[2];
        Thread[] threads = new Thread[producers.Length + consumers.Length];
        for (int i = 0; i < consumers.Length; i++)
        {
            consumers[i] = new Consumer(shelf);
            threads[producers.Length + i] = new Thread(consumers[i].Run);
        }
        for (int i = 0; i < producers.Length; i++)
        {
            producers[i] = new Producer(shelf, i * 100000, 3000);
            threads[i] = new Thread(producers[i].Run);
        }
        for (int i = 0; i < threads.Length; i++) threads[i].Start();
        for (int i = 0; i < producers.Length; i++) threads[i].Join();
        shelf.Close();
        for (int i = 0; i < consumers.Length; i++) threads[producers.Length + i].Join();

        long sum = 0;
        int count = 0;
        for (int i = 0; i < consumers.Length; i++)
        {
            sum += consumers[i].Sum;
            count += consumers[i].Count;
        }
        Console.WriteLine("taken off the shelf: " + count + " numbers, sum " + sum + ", never more than 4 on it: " + (shelf.Most <= 4));
    }

    public static void Main()
    {
        WaitsThatEndByThemselves();
        WaitForAnotherThread();
        WaitInsideTwoLocks();
        Console.WriteLine("two threads take turns");
        TakeTurns();
        EveryThreadOrOne();
        FillAndEmpty();
        Console.WriteLine("done");
    }
}

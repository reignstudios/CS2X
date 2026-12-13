using System;
using System.Threading;

// Starting threads and waiting for them: Start, Join, the two kinds of thread methods, the
// properties of a thread, thread statics, exceptions inside a thread, static constructors
// that several threads need. Nothing here needs two threads to take turns, so it also runs
// where a thread runs to its end once it has begun (nested emulation).

public class Summer
{
    private readonly int _first;
    private readonly int _last;
    public long Sum;
    public Thread Seen;
    public string SeenName;

    public Summer(int first, int last)
    {
        _first = first;
        _last = last;
    }

    public void Run()
    {
        Seen = Thread.CurrentThread;
        SeenName = Seen.Name;
        long sum = 0;
        for (int i = _first; i <= _last; i++) sum += i;
        Sum = sum;
    }
}

public class Request
{
    public string Text;
    public int Times;
    public string Result;
}

public class Node
{
    public int Value;
    public Node Next;
}

public static class Slow
{
    public static int Runs;
    public static readonly int Value = Compute();

    private static int Compute()
    {
        Runs++;
        int value = 0;
        for (int i = 0; i < 200000; i++) value = (value * 31 + i) % 1000003;
        return value;
    }
}

public static class Program
{
    [ThreadStatic] private static int t_counter;
    [ThreadStatic] private static string t_label;
    [ThreadStatic] private static Node t_list;
    private static int s_shared;

    private static int[] s_seenCounter = new int[4];
    private static string[] s_seenLabel = new string[4];
    private static int[] s_listLength = new int[4];
    private static int[] s_slowValue = new int[4];
    private static bool[] s_caught = new bool[4];

    private static void Repeat(object argument)
    {
        Request request = (Request)argument;
        string result = "";
        for (int i = 0; i < request.Times; i++) result += request.Text;
        request.Result = result;
    }

    private static void TakesNothing(object argument)
    {
        s_shared = argument == null ? 100 : -1;
    }

    private static void UseStatics(object argument)
    {
        int index = ((Argument)argument).Number;

        // A new thread starts with its own zeroed copies.
        s_seenCounter[index] = t_counter;
        s_seenLabel[index] = t_label == null ? "(null)" : t_label;

        for (int i = 0; i < 1000 * (index + 1); i++) t_counter++;
        t_label = "thread " + index;
        for (int i = 0; i <= index; i++)
        {
            Node node = new Node();
            node.Value = i;
            node.Next = t_list;
            t_list = node;
        }

        // Garbage for the collector: the lists are only reachable from the thread statics.
        for (int i = 0; i < 2000; i++)
        {
            int[] garbage = new int[64];
            garbage[0] = i;
        }
        GC.Collect();

        int length = 0;
        for (Node node = t_list; node != null; node = node.Next) length++;
        s_listLength[index] = length;
        s_seenCounter[index] += t_counter;
        s_seenLabel[index] += "/" + t_label;
    }

    private static void ReadSlow(object argument)
    {
        s_slowValue[((Argument)argument).Number] = Slow.Value;
    }

    private static void Throws(object argument)
    {
        int index = ((Argument)argument).Number;
        try
        {
            try
            {
                if (index >= 0) throw new InvalidOperationException("from thread " + index);
            }
            finally
            {
                s_seenCounter[index] = 7;
            }
        }
        catch (InvalidOperationException exception)
        {
            s_caught[index] = exception.Message == "from thread " + index;
        }
    }

    private static void Nothing()
    {
    }

    public static void Main()
    {
        Thread main = Thread.CurrentThread;
        Console.WriteLine("main is current: " + (main == Thread.CurrentThread));
        Console.WriteLine("main is alive: " + main.IsAlive);
        Console.WriteLine("main is background: " + main.IsBackground);

        // One thread, an instance method.
        Summer summer = new Summer(1, 100000);
        Thread thread = new Thread(summer.Run);
        thread.Name = "summer";
        Console.WriteLine("before start: alive " + thread.IsAlive + ", name " + thread.Name + ", background " + thread.IsBackground);
        thread.Start();
        thread.Join();
        Console.WriteLine("after join: alive " + thread.IsAlive + ", sum " + summer.Sum);
        Console.WriteLine("it saw itself: " + (summer.Seen == thread) + ", not main: " + (summer.Seen != main) + ", name " + summer.SeenName);
        Console.WriteLine("ids differ: " + (thread.ManagedThreadId != main.ManagedThreadId));
        thread.Join();
        Console.WriteLine("joined again: " + thread.Join(0));

        // A method that takes an argument.
        Request request = new Request();
        request.Text = "ab";
        request.Times = 5;
        Thread repeater = new Thread(Repeat);
        repeater.Start(request);
        repeater.Join();
        Console.WriteLine("repeated: " + request.Result);

        Thread plain = new Thread(TakesNothing);
        plain.Start();
        plain.Join();
        Console.WriteLine("no argument is null: " + s_shared);

        // Several threads at once.
        const int Count = 8;
        Summer[] summers = new Summer[Count];
        Thread[] threads = new Thread[Count];
        for (int i = 0; i < Count; i++)
        {
            summers[i] = new Summer(i * 1000, i * 1000 + 50000 * (i + 1));
            threads[i] = new Thread(summers[i].Run);
            threads[i].Name = "summer " + i;
        }
        for (int i = 0; i < Count; i++) threads[i].Start();
        for (int i = Count - 1; i >= 0; i--) threads[i].Join();
        bool distinct = true;
        for (int i = 0; i < Count; i++)
        {
            Console.WriteLine(summers[i].SeenName + ": " + summers[i].Sum + (summers[i].Seen == threads[i] ? "" : " (wrong thread)"));
            for (int j = 0; j < i; j++)
            {
                if (threads[i].ManagedThreadId == threads[j].ManagedThreadId) distinct = false;
            }
            if (threads[i].ManagedThreadId == main.ManagedThreadId) distinct = false;
        }
        Console.WriteLine("ids are distinct: " + distinct);

        // Thread statics.
        t_counter = 5;
        t_label = "main";
        Thread[] users = new Thread[4];
        for (int i = 0; i < users.Length; i++)
        {
            users[i] = new Thread(UseStatics);
            users[i].Start(new Argument(i));
        }
        for (int i = 0; i < users.Length; i++) users[i].Join();
        for (int i = 0; i < users.Length; i++)
        {
            Console.WriteLine("statics of thread " + i + ": " + s_seenCounter[i] + " " + s_seenLabel[i] + " list " + s_listLength[i]);
        }
        Console.WriteLine("statics of main: " + t_counter + " " + t_label + " " + (t_list == null));

        // A static constructor that several threads need runs once, and each gets its result.
        Thread[] readers = new Thread[4];
        for (int i = 0; i < readers.Length; i++)
        {
            readers[i] = new Thread(ReadSlow);
            readers[i].Start(new Argument(i));
        }
        int mine = Slow.Value;
        for (int i = 0; i < readers.Length; i++) readers[i].Join();
        bool same = true;
        for (int i = 0; i < readers.Length; i++)
        {
            if (s_slowValue[i] != mine) same = false;
        }
        Console.WriteLine("static constructor: runs " + Slow.Runs + ", every thread saw " + mine + ": " + same);

        // Exceptions stay inside the thread that throws them.
        try
        {
            Thread[] throwers = new Thread[4];
            for (int i = 0; i < throwers.Length; i++)
            {
                throwers[i] = new Thread(Throws);
                throwers[i].Start(new Argument(i));
            }
            for (int i = 0; i < throwers.Length; i++) throwers[i].Join();
            Console.WriteLine("caught in threads: " + s_caught[0] + " " + s_caught[1] + " " + s_caught[2] + " " + s_caught[3]
                + ", finally ran: " + (s_seenCounter[0] + s_seenCounter[1] + s_seenCounter[2] + s_seenCounter[3]));
            throw new InvalidOperationException("main");
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine("caught in main: " + exception.Message);
        }

        // Many short threads, one after the other and all at once.
        int started = 0;
        for (int i = 0; i < 200; i++)
        {
            Thread shortLived = new Thread(Nothing);
            shortLived.Start();
            shortLived.Join();
            if (!shortLived.IsAlive) started++;
        }
        Thread[] crowd = new Thread[100];
        for (int i = 0; i < crowd.Length; i++)
        {
            crowd[i] = new Thread(Nothing);
            crowd[i].Start();
        }
        for (int i = 0; i < crowd.Length; i++)
        {
            crowd[i].Join();
            if (!crowd[i].IsAlive) started++;
        }
        Console.WriteLine("short threads ended: " + started);

        // Sleep and Yield with nothing else to run.
        Thread.Sleep(0);
        Thread.Sleep(1);
        Thread.Yield();
        Thread.SpinWait(100);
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

using System;
using System.Threading;

// The value of an assignment where another thread writes the same place: "x = holder.Box = box"
// gives box, whatever the other thread has put into holder.Box by then, because the place is not
// read again for the value. A program that reads it again gets null here sooner or later. Nothing
// here needs two threads to take turns, so it also runs where a thread runs to its end once it
// has begun (nested emulation). The groups of Values.Run are those of Tests/Apps/AssignedValues,
// here in a program that can start a thread.

public class Box
{
    public int Count;
    public Box Next;
}

public struct Pair
{
    public int A;
    public int B;
    public Pair(int a, int b) { A = a; B = b; }
}

public class Holder
{
    public Box Box;
    public Box Lazy;
    public string Text;
    public int Number;
    public long Wide;
    public double Real;
    public object Any;
    public Pair Pair;
    public Box[] Boxes = new Box[2];
    public int[] Items = new int[4];
    public static Box Shared;
    public static int Total;

    public Box Put(Box box) { return Box = box; }
    public int PutCount(Box box) { return Number = box.Count; }
}

public static class Values
{
    private static Holder Pick(Holder holder, string what) { Console.WriteLine("  pick " + what); return holder; }
    private static int Say(string what, int value) { Console.WriteLine("  " + what); return value; }
    private static int Store(ref int place, int value) { return place = value; }

    public static void Run()
    {
        Holder holder = new Holder();
        Box box = new Box();
        box.Count = 7;

        Console.WriteLine("A1 the value of an assignment to a field");
        Box got = holder.Box = box;
        int number = holder.Number = box.Count;
        string text = holder.Text = "text";
        Console.WriteLine("  " + (got == box ? "same" : "other") + " " + number + " " + text + " " + (holder.Put(box) == box ? "same" : "other") + " " + holder.PutCount(box));

        Console.WriteLine("A2 chains");
        Holder second = new Holder();
        Holder third = new Holder();
        holder.Number = second.Number = third.Number = 5;
        holder.Text = second.Text = third.Text = "all";
        holder.Box = second.Box = Holder.Shared = box;
        Console.WriteLine("  " + holder.Number + second.Number + third.Number + " " + holder.Text + second.Text + third.Text + " " + (holder.Box == Holder.Shared ? "same" : "other"));

        Console.WriteLine("A3 the target is found before the value");
        int value = Pick(holder, "target").Number = Say("value", 9);
        int[] items = holder.Items;
        int at = 1;
        int stored = items[at++] = at;
        int element = holder.Items[Say("index", 3)] = Say("element", 4);
        Console.WriteLine("  " + value + " " + stored + " " + items[1] + " " + at + " " + element + " " + items[3]);

        Console.WriteLine("A4 conversions and wide values");
        int small = 6;
        long wide = holder.Wide = small;
        double real = holder.Real = small;
        long big = holder.Wide = 5000000000L + small;
        string six = "six";
        object any = holder.Any = six;
        Console.WriteLine("  " + wide + " " + real + " " + big + " " + holder.Wide + " " + (any == holder.Any ? "one object" : "two objects") + " " + (string)any);

        Console.WriteLine("A5 structs, statics, elements and by-reference parameters");
        Pair pair = holder.Pair = new Pair(3, 4);
        pair.A = 30;
        int total = Holder.Total = Say("total", 11);
        Box first = holder.Boxes[1] = box;
        int placed = Store(ref holder.Number, 12);
        int local = 0;
        int kept = Store(ref local, 13);
        Console.WriteLine("  " + pair.A + " " + holder.Pair.A + " " + holder.Pair.B + " " + total + " " + Holder.Total + " " + (first == holder.Boxes[1] ? "same" : "other") + " " + placed + " " + holder.Number + " " + kept + " " + local);

        Console.WriteLine("A6 string += and ??=");
        string joined = holder.Text += "!";
        Box lazy = second.Lazy ??= box;
        Box again = second.Lazy ??= new Box();
        Box inArray = second.Boxes[0] ??= box;
        Console.WriteLine("  " + joined + " " + holder.Text + " " + (lazy == box ? "set" : "other") + " " + (again == box ? "kept" : "replaced") + " " + (inArray == second.Boxes[0] ? "same" : "other"));

        Console.WriteLine("A7 in conditions and loops");
        Box chain = new Box();
        chain.Next = new Box();
        chain.Next.Next = new Box();
        holder.Box = chain;
        int steps = 0;
        while ((holder.Box = holder.Box.Next) != null) steps++;
        if ((holder.Number = steps) == 2) Console.WriteLine("  two steps");
        for (int i = 0; (holder.Number = i) < 3; i++) steps += holder.Number;
        Console.WriteLine("  " + steps + " " + holder.Number + " " + (holder.Box == null ? "end" : "more"));
    }
}

public class Writer
{
    private readonly Holder _holder;
    private readonly int _rounds;

    public Writer(Holder holder, int rounds)
    {
        _holder = holder;
        _rounds = rounds;
    }

    public void Run()
    {
        for (int i = 0; i < _rounds; i++)
        {
            _holder.Box = null;
            _holder.Lazy = null;
            _holder.Text = null;
            _holder.Number = 0;
            _holder.Wide = 0;
            _holder.Pair = new Pair(0, 0);
            _holder.Boxes[1] = null;
            Holder.Shared = null;
        }
    }
}

public class Reader
{
    private readonly Holder _holder;
    private readonly Box _box;
    private readonly int _rounds;
    public int Wrong;
    public int Rounds;

    public Reader(Holder holder, Box box, int rounds)
    {
        _holder = holder;
        _box = box;
        _rounds = rounds;
    }

    public void Run()
    {
        Holder holder = _holder;
        Pair both = new Pair(3, 4);
        for (int i = 0; i < _rounds; i++)
        {
            // References, from a field and from a constant.
            Box box = holder.Box = _box;
            if (box == null) Wrong++;
            string text = holder.Text = "text";
            if (text == null) Wrong++;
            if ((Holder.Shared = _box) == null) Wrong++;
            if ((holder.Boxes[1] = _box) == null) Wrong++;
            if (holder.Put(_box) == null) Wrong++;

            // Numbers and a struct.
            int number = holder.Number = _box.Count;
            if (number != 7) Wrong++;
            long wide = holder.Wide = 5000000000L + _box.Count;
            if (wide != 5000000007L) Wrong++;
            Pair pair = holder.Pair = both;
            if (pair.A != 3 || pair.B != 4) Wrong++;
            if (holder.PutCount(_box) != 7) Wrong++;

            // "??=": the value that was there, or the one that was written.
            Box lazy = holder.Lazy ??= _box;
            if (lazy == null) Wrong++;

            // String "+=", now and then: it allocates.
            if ((i & 63) == 0)
            {
                string joined = holder.Text += "!";
                if (joined == null || joined[joined.Length - 1] != '!') Wrong++;
            }
            Rounds++;
        }
    }
}

public static class Program
{
    public static void Main()
    {
        const int rounds = 30000;

        Box box = new Box();
        box.Count = 7;

        Holder holder = new Holder();
        Writer writer = new Writer(holder, rounds);
        Reader first = new Reader(holder, box, rounds);
        Reader second = new Reader(holder, box, rounds);

        Thread writing = new Thread(writer.Run);
        Thread reading = new Thread(first.Run);
        writing.Start();
        reading.Start();
        second.Run();
        writing.Join();
        reading.Join();

        Console.WriteLine("rounds " + first.Rounds + " " + second.Rounds);
        Console.WriteLine("wrong " + first.Wrong + " " + second.Wrong);

        // With no other thread running.
        Values.Run();
    }
}

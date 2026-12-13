using System;

// The value of an assignment is the value that was written: "x = holder.Box = box" gives box, and
// the place is not read again for it. What the target is found with is evaluated before the
// value. Tests/Threads/ThreadAssignedValues has the same groups in a program with threads.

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

public static class Program
{
    public static void Main()
    {
        Values.Run();
    }
}

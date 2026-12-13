using System;
using System.Threading;

// The null operators on what another thread writes: "??", "?.", "?[]" and "??=" test a value for
// null and then use it, and they read the value once. A second read could find null after the
// test found an object, so a program that reads twice uses null here sooner or later. Nothing
// here needs two threads to take turns, so it also runs where a thread runs to its end once it
// has begun (nested emulation).

public class Box
{
    public int Count;
    public string Text;
    public int[] Items;
    public Box Inner;

    public int Total() { return Count + Items[0]; }
}

public class Holder
{
    public Box Box;
    public string Text;
    public Box Lazy;
    public Box[] Boxes = new Box[2];
    public static Box Shared;

    public string TextOr(string other) { return Text ?? other; }
    public string BoxTextOr(string other) { return Box?.Text ?? other; }
}

public class Writer
{
    private readonly Holder _holder;
    private readonly Box _box;
    private readonly int _rounds;

    public Writer(Holder holder, Box box, int rounds)
    {
        _holder = holder;
        _box = box;
        _rounds = rounds;
    }

    public void Run()
    {
        for (int i = 0; i < _rounds; i++)
        {
            _holder.Box = null;
            _holder.Text = null;
            _holder.Lazy = null;
            _holder.Boxes[1] = null;
            Holder.Shared = null;
            _holder.Box = _box;
            _holder.Text = "text";
            _holder.Boxes[1] = _box;
            Holder.Shared = _box;
        }
    }
}

public class Reader
{
    private readonly Holder _holder;
    private readonly Box _other;
    private readonly int _rounds;
    public int Wrong;
    public int Rounds;

    public Reader(Holder holder, Box other, int rounds)
    {
        _holder = holder;
        _other = other;
        _rounds = rounds;
    }

    public void Run()
    {
        Holder holder = _holder;
        for (int i = 0; i < _rounds; i++)
        {
            // "??": the object that was tested, or the other one.
            Box box = holder.Box ?? _other;
            if (box == null) Wrong++;
            string text = holder.Text ?? "none";
            if (text == null) Wrong++;
            if ((Holder.Shared ?? _other) == null) Wrong++;
            if (holder.TextOr("other") == null || holder.BoxTextOr("other") == null) Wrong++;
            if ((holder.Boxes[1] ?? _other) == null) Wrong++;

            // "?.": a member of the object that was tested.
            int count = holder.Box?.Count ?? -1;
            if (count != 7 && count != -1) Wrong++;
            int total = holder.Box?.Total() ?? -1;
            if (total != 10 && total != -1) Wrong++;
            string inner = holder.Box?.Inner?.Text;
            if (inner != null && inner != "inner") Wrong++;
            int shared = Holder.Shared?.Count ?? -1;
            if (shared != 7 && shared != -1) Wrong++;

            // "?[]": an element of the array that was tested.
            int item = holder.Box?.Items?[1] ?? -1;
            if (item != 4 && item != -1) Wrong++;
            int element = holder.Boxes[1]?.Count ?? -1;
            if (element != 7 && element != -1) Wrong++;

            // "??=": the value that was tested, or the one that was written.
            Box lazy = holder.Lazy ??= _other;
            if (lazy == null) Wrong++;

            // As statements.
            holder.Box?.Total();
            holder.Lazy ??= _other;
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
        box.Text = "box";
        box.Items = new int[] { 3, 4 };
        box.Inner = new Box();
        box.Inner.Text = "inner";

        Box other = new Box();
        other.Count = 7;
        other.Items = new int[] { 3, 4 };

        Holder holder = new Holder();
        Writer writer = new Writer(holder, box, rounds);
        Reader first = new Reader(holder, other, rounds);
        Reader second = new Reader(holder, other, rounds);

        Thread writing = new Thread(writer.Run);
        Thread reading = new Thread(first.Run);
        writing.Start();
        reading.Start();
        second.Run();
        writing.Join();
        reading.Join();

        Console.WriteLine("rounds " + first.Rounds + " " + second.Rounds);
        Console.WriteLine("wrong " + first.Wrong + " " + second.Wrong);

        // With no other thread running, the values are the ones the writer left.
        Console.WriteLine((holder.Box?.Count ?? -1) + " " + (holder.Text ?? "none") + " " + (Holder.Shared?.Inner?.Text ?? "none"));
        holder.Lazy ??= box;
        Console.WriteLine(holder.Lazy.Count + " " + (holder.Boxes[0]?.Count ?? -1) + " " + (holder.Boxes[1]?.Items?[0] ?? -1));
    }
}

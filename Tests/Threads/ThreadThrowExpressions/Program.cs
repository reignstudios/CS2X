using System;
using System.Threading;

// "throw" where a value stands, where another thread writes what is tested: "x = holder.Text ??
// throw e" gives the text that was tested, never null, because the place is read once, whether the
// test is a statement before the declaration or the throw is in the middle of an expression. Each
// thread catches its own exceptions. Nothing here needs two threads to take turns, so it also
// runs where a thread runs to its end once it has begun (nested emulation).

public class Missing : Exception
{
    public int Code;
    public Missing(string message, int code) : base(message) { Code = code; }
}

public class Box
{
    public int Count;
}

public class Holder
{
    public string Text;
    public Box Box;
    public int Number;
    public static string Shared;

    public string TextOrThrow() => Text ?? throw new Missing("no text", 1);
    public int CountOrThrow() { return (Box ?? throw new Missing("no box", 2)).Count; }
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
            _holder.Text = (i & 1) == 0 ? null : "text";
            _holder.Box = (i & 2) == 0 ? null : _box;
            Holder.Shared = (i & 4) == 0 ? null : "shared";
            _holder.Number = i & 7;
        }
    }
}

public class Reader
{
    private readonly Holder _holder;
    private readonly int _rounds;
    public int Wrong;
    public int Rounds;
    public int Thrown;
    public int Kept;

    public Reader(Holder holder, int rounds)
    {
        _holder = holder;
        _rounds = rounds;
    }

    private static int Length(string text) { return text.Length; }

    public void Run()
    {
        Holder holder = _holder;
        for (int i = 0; i < _rounds; i++)
        {
            // The test is a statement before the declaration, the assignment or the return.
            try
            {
                string text = holder.Text ?? throw new Missing("text", 3);
                if (text == null) Wrong++;
                Box box;
                box = holder.Box ?? throw new Missing("box", 4);
                if (box == null || box.Count != 7) Wrong++;
                if (holder.TextOrThrow() == null) Wrong++;
                Kept++;
            }
            catch (Missing missing)
            {
                if (missing.Code != 3 && missing.Code != 4 && missing.Code != 1) Wrong++;
                Thrown++;
            }

            // The throw is in the middle of an expression.
            try
            {
                int length = Length(holder.Text ?? throw new Missing("argument", 5)) + (Holder.Shared ?? throw new Missing("shared", 6)).Length;
                if (length != 10) Wrong++;
                if (holder.CountOrThrow() != 7) Wrong++;
                int number = holder.Number;
                int small = (number < 6 ? number : throw new Missing("number", 7)) + 1;
                if (small > 6) Wrong++;
                Kept++;
            }
            catch (Missing missing)
            {
                if (missing.Code != 5 && missing.Code != 6 && missing.Code != 2 && missing.Code != 7) Wrong++;
                Thrown++;
            }
            Rounds++;
        }
    }
}

public static class Program
{
    private static string Caught(Missing missing) { return "Missing " + missing.Code + " " + missing.Message; }

    public static void Main()
    {
        const int rounds = 20000;

        Box box = new Box();
        box.Count = 7;
        Holder holder = new Holder();
        Writer writer = new Writer(holder, box, rounds);
        Reader first = new Reader(holder, rounds);
        Reader second = new Reader(holder, rounds);

        Thread writing = new Thread(writer.Run);
        Thread reading = new Thread(first.Run);
        writing.Start();
        reading.Start();
        second.Run();
        writing.Join();
        reading.Join();

        Console.WriteLine("rounds " + first.Rounds + " " + second.Rounds);
        Console.WriteLine("wrong " + first.Wrong + " " + second.Wrong);
        Console.WriteLine("counted " + (first.Thrown + first.Kept == 2 * rounds ? "all" : "not all") + " " + (second.Thrown + second.Kept == 2 * rounds ? "all" : "not all"));

        // With no other thread running.
        Console.WriteLine("T1 with no other thread running");
        holder.Text = "text";
        holder.Box = box;
        Holder.Shared = "shared";
        holder.Number = 3;
        string text = holder.Text ?? throw new Missing("text", 8);
        int count = (holder.Box ?? throw new Missing("box", 9)).Count + (holder.Number < 6 ? holder.Number : throw new Missing("number", 10));
        Console.WriteLine("  " + text + " " + count + " " + holder.TextOrThrow() + " " + holder.CountOrThrow());
        holder.Text = null;
        holder.Box = null;
        holder.Number = 6;
        try { string none = holder.Text ?? throw new Missing("text", 11); Console.WriteLine("  not reached " + none); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing)); }
        try { Console.WriteLine("  not reached " + (holder.Box ?? throw new Missing("box", 12)).Count); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing)); }
        try { Console.WriteLine("  not reached " + (holder.Number < 6 ? holder.Number : throw new Missing("number", 13))); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing)); }
        try { Console.WriteLine("  not reached " + holder.TextOrThrow()); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing)); }
        try { Console.WriteLine("  not reached " + holder.CountOrThrow()); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing)); }
    }
}
using System;

// One field changed more than once in one statement, when the program has just given the field
// a value the compiler can see.
//
// The C that CS2X writes for these is correct, and one compiler got it wrong: Visual C++ 14.1x
// (Visual Studio 2017, which is also the compiler of the Windows XP platforms; seen with 14.16)
// passed the value after the increment for the second "Number++" of two when its global
// optimizations were on. CS2X builds without them with that compiler, whatever it builds for
// (MsvcOptimizerFaults), and this program is what holds every compiler of every platform to
// the right answer: a compiler that keeps the value of the field in mind across two changes
// of it prints another line here.

public sealed class Holder
{
    public int Number;
    public short Small;
    public long Wide;
    public uint Count;
    public int[] Items = new int[4];

    // Changes the field the callers have just changed twice, and says what it was given.
    public int Rotate(int from, int to)
    {
        int at = Number;
        Console.WriteLine("  Rotate " + from + " " + to + " at " + at);
        Number = Number * 10 + from - to;
        return at * 10000 + from * 100 + to;
    }

    public int Read(int from, int to)
    {
        Console.WriteLine("  Read " + from + " " + to + " at " + Number);
        return Number * 10000 + from * 100 + to;
    }

    public long ReadWide(long from, long to)
    {
        Console.WriteLine("  ReadWide " + from + " " + to + " at " + Wide);
        return Wide * 10000 + from * 100 + to;
    }

    public int Spin()
    {
        return Rotate(Number++, Number++);
    }

    public int SpinNamed()
    {
        return Rotate(to: Number++, from: Number++);
    }

    public int SpinDown()
    {
        return Rotate(to: Number--, from: Number--);
    }

    public int SpinThree()
    {
        return Rotate(Number++ * 10 + Number++, Number++);
    }

    public int SpinLocals()
    {
        int to = Number++;
        int from = Number++;
        return Rotate(from, to);
    }

    public int SpinMixed()
    {
        return Rotate(to: ++Number, from: Number++);
    }

    public int SpinSmall()
    {
        return Read(to: Small++, from: Small++);
    }

    public long SpinWide()
    {
        return ReadWide(to: Wide++, from: Wide++);
    }

    public int SpinCount()
    {
        return Read(to: (int)Count++, from: (int)Count++);
    }

    public int SpinItems()
    {
        return Read(to: Items[2]++, from: Items[2]++);
    }
}

public struct Counter
{
    public int Number;

    public int Next()
    {
        return Number++ * 100 + Number++;
    }
}

public static class Program
{
    private static Holder shared;
    private static int total;

    private static int Pair(int first, int second)
    {
        Console.WriteLine("  Pair " + first + " " + second);
        return first * 100 + second;
    }

    private static void Show(string name, long result, long after)
    {
        Console.WriteLine(name + ": " + result + " " + after);
    }

    private static void InMethods()
    {
        Holder holder = new Holder();

        holder.Number = 1;
        int result = holder.Spin();
        Show("two increments", result, holder.Number);

        holder.Number = 1;
        result = holder.SpinNamed();
        Show("two increments, named", result, holder.Number);

        holder.Number = 5;
        result = holder.SpinDown();
        Show("two decrements", result, holder.Number);

        holder.Number = 1;
        result = holder.SpinThree();
        Show("three increments", result, holder.Number);

        holder.Number = 1;
        result = holder.SpinLocals();
        Show("into locals first", result, holder.Number);

        holder.Number = 1;
        result = holder.SpinMixed();
        Show("before and after", result, holder.Number);

        holder.Small = 1;
        result = holder.SpinSmall();
        Show("a short", result, holder.Small);

        holder.Wide = 1;
        long wide = holder.SpinWide();
        Show("a long", wide, holder.Wide);

        holder.Count = 1;
        result = holder.SpinCount();
        Show("a uint", result, holder.Count);

        holder.Items[2] = 1;
        result = holder.SpinItems();
        Show("an array element", result, holder.Items[2]);
    }

    // The same without a method of the object in between: everything is in one function.
    private static void InPlace()
    {
        Holder holder = new Holder();

        holder.Number = 1;
        int result = holder.Rotate(holder.Number++, holder.Number++);
        Show("in place", result, holder.Number);

        holder.Number = 1;
        result = holder.Rotate(to: holder.Number++, from: holder.Number++);
        Show("in place, named", result, holder.Number);

        holder.Number = 5;
        result = holder.Rotate(to: holder.Number--, from: holder.Number--);
        Show("in place, down", result, holder.Number);

        holder.Number = 1;
        result = Pair(holder.Number++, holder.Number++);
        Show("in place, no object", result, holder.Number);

        holder.Number = 1;
        result = holder.Number++ + holder.Number++ * 10 + holder.Number++ * 100;
        Show("in one expression", result, holder.Number);

        holder.Number = 1;
        holder.Number += holder.Number++;
        Show("added to itself", holder.Number, 0);

        holder.Number = 1;
        holder.Items[holder.Number++] = holder.Number++;
        Show("as index and value", holder.Items[1], holder.Number);
    }

    private static void Statics()
    {
        shared = new Holder();
        shared.Number = 1;
        int result = shared.SpinNamed();
        Show("a static object", result, shared.Number);

        shared.Number = 1;
        result = shared.Rotate(to: shared.Number++, from: shared.Number++);
        Show("a static object, in place", result, shared.Number);

        total = 1;
        result = Pair(total++, total++);
        Show("a static field", result, total);

        Counter counter = new Counter();
        counter.Number = 1;
        result = counter.Next();
        Show("a struct", result, counter.Number);

        Counter[] counters = new Counter[2];
        counters[1].Number = 1;
        result = Pair(counters[1].Number++, counters[1].Number++);
        Show("a struct in an array", result, counters[1].Number);

        int local = 1;
        result = Pair(local++, local++);
        Show("a local", result, local);
    }

    private static void Loops()
    {
        Holder holder = new Holder();
        long sum = 0;
        for (int i = 0; i < 4; i++)
        {
            holder.Number = i;
            sum = sum * 7 + holder.SpinNamed() + holder.Number;
        }
        Show("in a loop", sum, holder.Number);
    }

    // The results go straight into another call, and the field is read again after it.
    private static void Passed()
    {
        Holder holder = new Holder();

        holder.Number = 1;
        Console.WriteLine(holder.Spin());
        Console.WriteLine(holder.Number);

        holder.Number = 1;
        Console.WriteLine(holder.SpinNamed());
        Console.WriteLine(holder.Number);

        holder.Number = 5;
        Console.WriteLine(holder.SpinDown());
        Console.WriteLine(holder.Number);

        holder.Number = 1;
        Console.WriteLine(holder.SpinThree());
        Console.WriteLine(holder.Number);

        holder.Number = 1;
        Console.WriteLine(holder.SpinLocals());
        Console.WriteLine(holder.Number);

        holder.Number = 1;
        Console.WriteLine(holder.SpinMixed());
        Console.WriteLine(holder.Number);

        holder.Number = 1;
        Console.WriteLine(holder.Rotate(to: holder.Number++, from: holder.Number++));
        Console.WriteLine(holder.Number);

        holder.Number = 5;
        Console.WriteLine(holder.Rotate(holder.Number--, holder.Number--));
        Console.WriteLine(holder.Number);
    }

    // The same with the object in a static field.
    private static void PassedStatic()
    {
        shared = new Holder();

        shared.Number = 1;
        Console.WriteLine(shared.Spin());
        Console.WriteLine(shared.Number);

        shared.Number = 1;
        Console.WriteLine(shared.SpinNamed());
        Console.WriteLine(shared.Number);

        shared.Number = 5;
        Console.WriteLine(shared.SpinDown());
        Console.WriteLine(shared.Number);

        shared.Number = 1;
        Console.WriteLine(shared.SpinThree());
        Console.WriteLine(shared.Number);

        shared.Number = 1;
        Console.WriteLine(shared.SpinLocals());
        Console.WriteLine(shared.Number);

        shared.Number = 1;
        Console.WriteLine(shared.SpinMixed());
        Console.WriteLine(shared.Number);

        shared.Number = 1;
        Console.WriteLine(shared.Rotate(to: shared.Number++, from: shared.Number++));
        Console.WriteLine(shared.Number);

        shared.Number = 5;
        Console.WriteLine(shared.Rotate(shared.Number--, shared.Number--));
        Console.WriteLine(shared.Number);
    }

    public static void Main()
    {
        Passed();
        PassedStatic();
        InMethods();
        InPlace();
        Statics();
        Loops();
    }
}

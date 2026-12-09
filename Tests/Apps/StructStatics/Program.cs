using System;

// The static constructor of a value type. A value needs no constructor (default(T), an array
// element, a field of another type), so an instance method can be the first code of the type
// that runs, and it must find the statics of the type set up.
//
// A type that declares a static constructor has it run at the first call of any of its methods,
// also of one that uses no static member; the order of the lines printed shows that. A type with
// initializers only has them run some time before a static field is first used, so those types
// print nothing from there: only the values count.

public struct Stamp
{
    public static int Base;
    public int Offset;

    static Stamp()
    {
        Console.WriteLine("Stamp: static constructor");
        Base = 1000;
    }

    public int Value()
    {
        return Base + Offset;
    }
}

public struct Tick
{
    public static int Count;
    public int Number;

    static Tick()
    {
        Console.WriteLine("Tick: static constructor");
        Count = 3;
    }

    public int Own()
    {
        return Number;
    }

    public int Next()
    {
        return Own() + Count;
    }
}

public struct Slot<T>
{
    public static int Size;
    public T Item;

    static Slot()
    {
        Console.WriteLine("Slot: static constructor");
        Size = 8;
    }

    public int Width()
    {
        return Size * 2;
    }
}

public struct Label
{
    public static string Prefix;
    public int Number;

    static Label()
    {
        Console.WriteLine("Label: static constructor");
        Prefix = "no. ";
    }

    public override string ToString()
    {
        return Prefix + Number;
    }
}

public struct Rate
{
    public static int Percent = Program.Twice(8);
    public static int[] Steps = new int[] { 1, 2, 4 };
    public int Amount;

    public int Share()
    {
        return Amount * Percent / 100;
    }

    public int Step(int index)
    {
        return Steps[index] * Amount;
    }
}

public struct Price
{
    private static int s_cents = Program.Twice(50);
    public int Whole;

    public int InCents()
    {
        return Scaled(Whole);
    }

    private static int Scaled(int whole)
    {
        return whole * s_cents;
    }
}

public sealed class Holder
{
    public Stamp Stamp;
    public Rate Rate;
}

public static class Program
{
    public static int Twice(int value)
    {
        return value * 2;
    }

    public static void Main()
    {
        Console.WriteLine("a field of an object");
        Holder holder = new Holder();
        holder.Stamp.Offset = 5;
        Console.WriteLine("before the first call");
        Console.WriteLine(holder.Stamp.Value());
        Console.WriteLine(holder.Stamp.Value());

        Console.WriteLine("an array element");
        Tick[] ticks = new Tick[2];
        ticks[1].Number = 40;
        Console.WriteLine("before the first call");
        Console.WriteLine(ticks[1].Own());
        Console.WriteLine(ticks[1].Next());

        Console.WriteLine("a default value of a generic type");
        Slot<int> slot = default(Slot<int>);
        Console.WriteLine("before the first call");
        Console.WriteLine(slot.Width());

        Console.WriteLine("a virtual method");
        Label label = default(Label);
        label.Number = 7;
        object boxed = label;
        Console.WriteLine("before the first call");
        Console.WriteLine(boxed.ToString());

        Console.WriteLine("initializers only");
        holder.Rate.Amount = 200;
        Console.WriteLine(holder.Rate.Share());
        Console.WriteLine(holder.Rate.Step(2));
        Price price = default(Price);
        price.Whole = 3;
        Console.WriteLine(price.InCents());
    }
}

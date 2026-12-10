using System;

// Uses of tuples that pass the analyzer but that the IntermediateSyntax loader rejects (CS2X2xxx).
public class Holder
{
    private int _value;

    public int Value
    {
        get { return _value; }
        set { _value = value; }
    }

    public int this[int index]
    {
        get { return _value + index; }
        set { _value = value - index; }
    }
}

public static class Program
{
    public static void Main()
    {
        int a, b;
        var both = ((a, b) = (1, 2)); // expect: CS2X2001
        Console.WriteLine(both.Item1);

        Holder holder = new Holder();
        (holder.Value, a) = (3, 4); // expect: CS2X2001
        (holder[1], b) = (5, 6); // expect: CS2X2001
    }
}

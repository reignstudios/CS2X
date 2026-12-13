using System;

// Uses of tuples that pass the analyzer but that the IntermediateSyntax loader rejects (CS2X2xxx).

public struct Meters
{
    public int Value;
    public static implicit operator Meters(int value) { Meters meters = new Meters(); meters.Value = value; return meters; }
}

public static class Program
{
    public static void Main()
    {
        // The value of a deconstruction is part of the subset.
        int a, b;
        var both = ((a, b) = (1, 2));
        Console.WriteLine(both.Item1);

        // A tuple is converted element by element with the conversions of the language, not with
        // one a type declares. A tuple written in source is: each element is converted where it is.
        (int, int) pair = (1, 2);
        (Meters, int) converted = pair; // expect: CS2X2001
        (Meters, int) written = (1, 2);
        Console.WriteLine(converted.Item1.Value + written.Item1.Value);
    }
}
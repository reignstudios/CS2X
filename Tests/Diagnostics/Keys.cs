using System;
using System.Collections.Generic;

// A struct that is the key of a dictionary or the item of a set declares its own equality:
// "bool Equals(T other)" and "int GetHashCode()". A value type has no Equals(object) in CS2X and
// inherits nothing from object, so a struct without them has nothing to be compared by.
public struct Bare
{
    public int X;
}

public struct OnlyEquals
{
    public int X;

    public bool Equals(OnlyEquals other) { return X == other.X; }
}

public struct OnlyHash
{
    public int X;

    public override int GetHashCode() { return X; }
}

// Equals(object) is not the method: it is not part of a program CS2X builds.
public struct ObjectEquals
{
    public int X;

    public override bool Equals(object other) { return false; }

    public override int GetHashCode() { return X; }
}

public struct Whole
{
    public int X;

    public bool Equals(Whole other) { return X == other.X; }

    public override int GetHashCode() { return X; }
}

public enum Color
{
    Red,
    Green
}

public sealed class Holder
{
    public Dictionary<Bare, string> Names; // expect: CS2X1039
    public HashSet<OnlyHash> Seen; // expect: CS2X1039
}

public static class Program
{
    private static int Count(Dictionary<OnlyEquals, int> counts) // expect: CS2X1039
    {
        return counts.Count;
    }

    public static void Main()
    {
        Dictionary<Bare, int> bare = new Dictionary<Bare, int>(); // expect: CS2X1039
        var set = new HashSet<ObjectEquals>(); // expect: CS2X1039
        HashSet<Bare?> maybe = null; // expect: CS2X1039

        // What needs nothing: numbers, bool, char, enums, strings, tuples, classes, nullable
        // values of those, a struct that declares both methods, and a struct that is a value.
        Dictionary<int, Bare> values = new Dictionary<int, Bare>();
        Dictionary<Whole, Bare> whole = new Dictionary<Whole, Bare>();
        Dictionary<Color, int> colors = new Dictionary<Color, int>();
        Dictionary<(int, string), int> pairs = new Dictionary<(int, string), int>();
        Dictionary<int?, int> numbers = new Dictionary<int?, int>();
        HashSet<Whole> wholes = new HashSet<Whole>();
        HashSet<string> texts = new HashSet<string>();
        HashSet<Holder> holders = new HashSet<Holder>();
        List<Bare> list = new List<Bare>();
        Console.WriteLine(values.Count + whole.Count + colors.Count + pairs.Count + numbers.Count + wholes.Count + texts.Count + holders.Count + list.Count + bare.Count + set.Count);
    }
}

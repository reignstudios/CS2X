using System;

// A nullable value type that is used wrongly, with the checks on. A nullable value type is a
// value and a flag in CS2X, as in .NET: reading the value of one that has none is found by
// --null-checks, and throws the InvalidOperationException .NET throws.
public struct Point
{
    public int X;
    public int Y;
}

public static class Program
{
    private static int? Nothing() { return null; }
    private static Point? NoPoint() { return null; }
    private static int? Five() { return 5; }

    private static string Value(int? value)
    {
        try
        {
            return "value " + value.Value;
        }
        catch (InvalidOperationException)
        {
            return "no value";
        }
    }

    private static string Cast(int? value)
    {
        try
        {
            int plain = (int)value;
            long wide = (long)value;
            return "cast " + plain + " " + wide;
        }
        catch (InvalidOperationException)
        {
            return "no value";
        }
    }

    private static string Member(Point? point)
    {
        try
        {
            return "member " + point.Value.X + " " + point.Value.Y;
        }
        catch (InvalidOperationException)
        {
            return "no value";
        }
    }


    public static void Main()
    {
        Console.WriteLine(Value(Five()));
        Console.WriteLine(Value(Nothing()));
        Console.WriteLine(Cast(Five()));
        Console.WriteLine(Cast(Nothing()));
        Point point;
        point.X = 1;
        point.Y = 2;
        Console.WriteLine(Member(point));
        Console.WriteLine(Member(NoPoint()));


        // What needs no check: the members that are made for a value that may be missing.
        int? none = Nothing();
        Console.WriteLine(none.HasValue + " " + none.GetValueOrDefault() + " " + none.GetValueOrDefault(3) + " " + (none ?? 4) + " [" + none + "]");
    }
}

using System;

// A nullable value type that is used wrongly, with the checks on. A nullable value type is a
// boxing type in CS2X: no value is null, so reading the value of one that has none is a null
// check (NullReferenceException, where .NET says InvalidOperationException), and an object of
// another type that is cast to one is found when its value is read (.NET finds it at the cast).
// The program catches what both throw, and prints what .NET prints.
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
    private static object Text() { return "text"; }
    private static object Wide() { return 5L; }

    private static string Value(int? value)
    {
        try
        {
            return "value " + value.Value;
        }
        catch (Exception)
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
        catch (Exception)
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
        catch (Exception)
        {
            return "no value";
        }
    }

    private static string Unbox(object boxed)
    {
        try
        {
            int? value = (int?)boxed;
            if (value == null) return "nothing";
            int plain = value.Value;
            return "unboxed " + plain;
        }
        catch (InvalidCastException)
        {
            return "InvalidCastException";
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
        Console.WriteLine(Unbox(5));
        Console.WriteLine(Unbox(null));
        Console.WriteLine(Unbox(Text()));
        Console.WriteLine(Unbox(Wide()));

        // What needs no check: the members that are made for a value that may be missing.
        int? none = Nothing();
        Console.WriteLine(none.HasValue + " " + none.GetValueOrDefault() + " " + none.GetValueOrDefault(3) + " " + (none ?? 4) + " [" + none + "]");
    }
}

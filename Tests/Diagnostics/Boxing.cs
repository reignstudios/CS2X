using System;

public enum Day { Monday, Tuesday }

public struct Point
{
    public int X;
    public int Y;

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    public bool Equals(Point other) { return X == other.X && Y == other.Y; }

    // C# asks for these next to each other; a value type is not an object in CS2X, so this method is never compiled.
    public override bool Equals(object obj) { return false; }

    public override int GetHashCode() { return X ^ Y; }

    public override string ToString() { return "point"; }
}

public struct Plain
{
    public int Value;
}

public interface IShape
{
    int Area();
}

public struct Square : IShape
{
    public int Side;

    public int Area() { return Side * Side; }
}

public static class Program
{
    private static void Take(object value) { }

    private static void TakeAll(params object[] values) { }

    private static int AreaOf<T>(T shape) where T : IShape { return shape.Area(); }

    public static void Main()
    {
        int number = 5;
        Point point = new Point(1, 2);
        Plain plain = new Plain();
        Day day = Day.Tuesday;
        int? maybe = number;

        // A value type is not an object: nothing converts one to object, ValueType or Enum, and nothing is cast to an interface.
        object held = number; // expect: CS2X1033
        held = point; // expect: CS2X1033
        held = day; // expect: CS2X1033
        held = maybe; // expect: CS2X1033
        ValueType value = point; // expect: CS2X1033
        Enum any = day; // expect: CS2X1033
        IShape shape = new Square(); // expect: CS2X1030
        Take(number); // expect: CS2X1033
        TakeAll("text", number); // expect: CS2X1033
        Console.WriteLine(point); // expect: CS2X1033
        Console.WriteLine(string.Format("{0}", number)); // expect: CS2X1033
        object[] mixed = { "text", number }; // expect: CS2X1033
        string text;
        (held, text) = (number, "text"); // expect: CS2X1033
        (int, string) pair = (number, "text");
        (held, text) = pair; // expect: CS2X1033
        int[] numbers = { 1, 2 };
        foreach (object each in numbers) Take(each); // expect: CS2X1033

        // An object never holds a value type: nothing converts one back or tests for one.
        held = "text";
        number = (int)held; // expect: CS2X1034
        point = (Point)held; // expect: CS2X1034
        maybe = (int?)held; // expect: CS2X1034
        maybe = held as int?; // expect: CS2X1034
        bool isNumber = held is int; // expect: CS2X1034
        object[] objects = { "text" };
        foreach (int each in objects) number += each; // expect: CS2X1034

        // Equals(object) does not exist for a value type.
        bool same = point.Equals(held); // expect: CS2X1035
        same = number.Equals(held); // expect: CS2X1035
        same = day.Equals(held); // expect: CS2X1035
        same = object.Equals(held, held);
        same = held.Equals(held);

        // A value type has the methods it declares.
        text = day.ToString(); // expect: CS2X1036
        number = plain.GetHashCode(); // expect: CS2X1036
        text = "day " + day; // expect: CS2X1036

        // What stays: typed equality, the declared methods, a type argument that is a struct, and nullable values.
        same = point.Equals(new Point(1, 2));
        same = number.Equals(5);
        text = point.ToString() + number.ToString() + plain.ToString() + maybe.ToString();
        number = point.GetHashCode() + number.GetHashCode() + day.GetHashCode() + maybe.GetHashCode();
        number = AreaOf(new Square());
        same = maybe == null || maybe.HasValue;
        same = held is string;
        text = "number " + number + " point " + point;
        Console.WriteLine(text + same + isNumber + value + any + shape + mixed.Length);
    }
}

using System;

// The value of a deconstruction: "x = (a, b) = t" gives x a tuple of the values that were
// written, with the types of the targets. No target is read again for it: a set accessor that
// stores something else, or a target that is written twice, does not change it. The value of a
// discard is part of it.

public class Node
{
    public int Value;
    public string Name;
    public long Wide;
    public object Any;
    public int[] Items = new int[4];

    private int _total;
    public int Total
    {
        get { Console.WriteLine("  get Total"); return _total; }
        set { Console.WriteLine("  set Total " + value); _total = value / 2; }
    }
}

public class Grid
{
    private int[] _cells = new int[8];

    public int this[int index]
    {
        get { Console.WriteLine("  get [" + index + "]"); return _cells[index]; }
        set { Console.WriteLine("  set [" + index + "] " + value); _cells[index] = value + 1; }
    }

    public int Peek(int index) { return _cells[index]; }
}

public struct Point
{
    public int X;
    public int Y;
}

public static class Program
{
    private static int counter;

    private static int Next(string what) { Console.WriteLine("  " + what); return ++counter; }
    private static (int, int) Both(string what, int first, int second) { Console.WriteLine("  " + what); return (first, second); }
    private static (int, (int, string)) Nested(int first, int second, string third) { return (first, (second, third)); }
    private static int Sum((int, int) pair) { return pair.Item1 + pair.Item2; }
    private static (int, int) Assign(Node node, int first, int second) { return (node.Value, node.Items[0]) = (first, second); }
    private static (long, long) Widen(Node node, int first, int second) => (node.Wide, node.Wide) = (first, second);

    public static void Main()
    {
        Console.WriteLine("V1 into variables");
        int a, b;
        var both = ((a, b) = (1, 2));
        Console.WriteLine("  " + both.Item1 + both.Item2 + " " + a + b);
        (int x, int y) swapped = (a, b) = (b, a);
        Console.WriteLine("  " + swapped.x + swapped.y + " " + a + b);
        var fromCall = (a, b) = Both("both", 5, 6);
        var fromTuple = (b, a) = fromCall;
        Console.WriteLine("  " + fromCall.Item1 + fromCall.Item2 + " " + fromTuple.Item1 + fromTuple.Item2 + " " + a + b);
        var computed = (a, b) = (a + b, a - b);
        Console.WriteLine("  " + computed.Item1 + " " + computed.Item2 + " " + a + " " + b);

        Console.WriteLine("V2 as an argument, a condition, an operand and a return value");
        Node node = new Node();
        Console.WriteLine("  " + Sum((a, b) = (7, 8)) + " " + a + b);
        if (((a, b) = (b, a)) == (8, 7)) Console.WriteLine("  swapped " + a + b);
        Console.WriteLine("  " + ((a, b) = (3, 4)).Item2 + " " + a + b);
        (int, int) assigned = Assign(node, 9, 10);
        (long, long) widened = Widen(node, 11, 12);
        Console.WriteLine("  " + assigned.Item1 + " " + assigned.Item2 + " " + node.Value + " " + node.Items[0] + " " + widened.Item1 + " " + widened.Item2 + " " + node.Wide);
        int rounds = 0;
        for (var range = (a, b) = (0, 3); a < range.Item2; a++) rounds += b;
        Console.WriteLine("  " + rounds + " " + a);

        Console.WriteLine("V3 the value has the types of the targets");
        long wide;
        object any;
        double real;
        var converted = (wide, any, real) = (1, "text", 2);
        Console.WriteLine("  " + (converted.Item1 + 5000000000L) + " " + converted.Item2 + " " + (converted.Item3 / 4) + " " + wide + any + real);
        string five = "five";
        var held = (any, wide) = (five, 6);
        Console.WriteLine("  " + (string)held.Item1 + " " + held.Item2 + " " + (ReferenceEquals(held.Item1, any) ? "one object" : "two objects"));
        (int, int) small = (3, 4);
        var fromSmall = (wide, real) = small;
        (string, string) texts = ("three", "four");
        var heldFromTexts = (any, node.Any) = texts;
        Console.WriteLine("  " + fromSmall.Item1 + " " + (fromSmall.Item2 / 8) + " " + (ReferenceEquals(heldFromTexts.Item1, any) ? "one object" : "two objects")
            + " " + (ReferenceEquals(heldFromTexts.Item2, node.Any) ? "one object" : "two objects") + " " + (string)any + (string)node.Any);
        (long, (int, int)) tuples = (wide, small) = (9, (5, 6));
        Console.WriteLine("  " + tuples.Item1 + " " + tuples.Item2.Item1 + tuples.Item2.Item2 + " " + small.Item1 + small.Item2);

        Console.WriteLine("V4 fields, elements, properties and indexers: no target is read again");
        Grid grid = new Grid();
        counter = 0;
        var written = (node.Value, node.Items[Next("index")], node.Total, grid[Next("grid")]) = (Next("first"), Next("second"), 30, 40);
        Console.WriteLine("  " + written.Item1 + " " + written.Item2 + " " + written.Item3 + " " + written.Item4);
        Console.WriteLine("  " + node.Value + " " + node.Items[1] + " " + node.Total + " " + grid.Peek(2));
        var twice = (node.Value, node.Value) = (1, 2);
        Console.WriteLine("  " + twice.Item1 + twice.Item2 + " " + node.Value);

        Console.WriteLine("V5 discards and nested targets");
        counter = 0;
        var dropped = (_, b) = (Next("dropped"), 2);
        var allDropped = (_, _) = (Next("one"), Next("two"));
        Console.WriteLine("  " + dropped.Item1 + dropped.Item2 + " " + allDropped.Item1 + allDropped.Item2 + " " + b);
        var nested = (a, (b, node.Name)) = (1, (2, "two"));
        Console.WriteLine("  " + nested.Item1 + nested.Item2.Item1 + nested.Item2.Item2 + " " + a + b + node.Name);
        var nestedFromCall = (a, (b, node.Name)) = Nested(3, 4, "four");
        Console.WriteLine("  " + nestedFromCall.Item1 + nestedFromCall.Item2.Item1 + nestedFromCall.Item2.Item2 + " " + a + b + node.Name);
        var droppedTuple = (_, b) = ((5, 6), 7);
        var droppedFromCall = (a, _) = Nested(8, 9, "nine");
        Console.WriteLine("  " + droppedTuple.Item1.Item1 + droppedTuple.Item1.Item2 + droppedTuple.Item2 + " " + droppedFromCall.Item1 + droppedFromCall.Item2.Item1 + droppedFromCall.Item2.Item2 + " " + a + b);

        Console.WriteLine("V6 chains");
        int c, d;
        var chain = (a, b) = (c, d) = (5, 6);
        Console.WriteLine("  " + chain.Item1 + chain.Item2 + " " + a + b + c + d);
        (a, b) = (c, d) = (d, c);
        Console.WriteLine("  " + a + b + c + d);
        (long, long) wider = (wide, wide) = (c, d) = (7, 8);
        Console.WriteLine("  " + wider.Item1 + wider.Item2 + " " + wide + c + d);

        Console.WriteLine("V7 a struct, and a target that the deconstruction moves");
        Point point = new Point();
        (point.X, point.Y) = (1, 2);
        var turned = (point.X, point.Y) = (point.Y, point.X);
        Console.WriteLine("  " + turned.Item1 + turned.Item2 + " " + point.X + point.Y);
        int[] items = new int[4];
        int at = 0;
        var moved = (at, items[at]) = (2, 7);
        Console.WriteLine("  " + moved.Item1 + moved.Item2 + " " + at + " " + items[0] + items[2]);
        var movedIndexer = (at, grid[at]) = (3, 9);
        Console.WriteLine("  " + movedIndexer.Item1 + movedIndexer.Item2 + " " + at + " " + grid.Peek(2) + grid.Peek(3));
    }
}
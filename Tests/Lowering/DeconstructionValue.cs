using System;

// The program of DeconstructionValueTests: deconstructions whose value is used. It is loaded,
// not run; Tests/Apps/DeconstructionValues is the program that runs.

public class Node
{
    public int Value;
    public long Wide;
    public object Any;
    public int[] Items = new int[4];

    private int total;
    public int Total
    {
        get { return total; }
        set { total = value / 2; }
    }
}

public static class Program
{
    private static int Next() { return 1; }
    private static (int, int) Both() { return (1, 2); }
    private static (int, (int, int)) Nested() { return (1, (2, 3)); }

    // ---- Into variables: one form ----

    private static (int, int) Constants(int a, int b) { return (a, b) = (1, 2); }
    private static (int, int) Swap(int a, int b) { return (a, b) = (b, a); }
    private static (int, int) FromCall(int a, int b) { return (a, b) = Both(); }
    private static (int, int) FromTuple(int a, int b, (int, int) pair) { return (a, b) = pair; }
    private static (long, long) Widened(long a, long b, int c) { return (a, b) = (c, 2); }
    private static (object, int) Boxed(object a, int b, (int, int) pair) { return (a, b) = pair; }
    private static (int, int) Discard(int b) { return (_, b) = (Next(), 2); }
    private static (int, int) Discards() { return (_, _) = Both(); }
    private static (int, (int, int)) InNested(int a, int b, int c) { return (a, (b, c)) = Nested(); }
    private static (int, int) Chain(int a, int b, int c, int d) { return (a, b) = (c, d) = (5, 6); }

    private static void Statement(int a, int b) { (a, b) = (b, a); }

    // ---- Into targets that are found with something: two forms ----

    private static (int, int) Field(Node node, int a) { return (node.Value, a) = (1, 2); }
    private static (int, int) Element(int[] items, int at) { return (at, items[at]) = (2, 7); }
    private static (int, int) Property(Node node, int a) { return (node.Total, a) = (Next(), 2); }

    public static void Main()
    {
        Node node = new Node();
        int[] items = new int[4];
        Statement(1, 2);
        Console.WriteLine(Constants(1, 2).Item1 + Swap(1, 2).Item1 + FromCall(1, 2).Item1 + FromTuple(1, 2, (3, 4)).Item1 + Widened(1, 2, 3).Item1
            + (int)Boxed(null, 1, (3, 4)).Item1 + Discard(1).Item1 + Discards().Item1 + InNested(1, 2, 3).Item1 + Chain(1, 2, 3, 4).Item1
            + Field(node, 1).Item1 + Element(items, 0).Item1 + Property(node, 1).Item1);
    }
}
using System;

// The program of DeconstructionTests: one method for each deconstruction the tests look at in the
// IntermediateSyntax. It is loaded, not run; Tests/Apps/DeconstructionTargets is the program that runs.

public class Node
{
    public int Value;
    public Node Other;
    private int total;

    public int Total
    {
        get { return total; }
        set { total = value; }
    }

    public int this[int row, int column]
    {
        get { return Value * row + column; }
        set { Value = row + column + value; }
    }
}

public static class Program
{
    private static int field;
    private static Node shared;

    public static int Next()
    {
        field = field + 1;
        return field;
    }

    private static (int, int) Pair()
    {
        return (Next(), Next());
    }

    // ---- What has one form ----------------------------------------------------------------------

    private static int Variables(int a, int b)
    {
        (a, b) = (b, a);
        return a - b;
    }

    private static int Declared()
    {
        var (a, b) = Pair();
        return a - b;
    }

    // ---- What has two forms ---------------------------------------------------------------------

    private static void Elements(int[] items, int at)
    {
        (items[at], items[0]) = (1, 2);
    }

    private static int IndexWritten(int[] items, int at)
    {
        (at, items[at]) = (5, 7);
        return at;
    }

    private static int ValueChangesIndex(int[] items, int at)
    {
        (items[at], items[0]) = (at++, 2);
        return at;
    }

    private static void Computed(int[] items)
    {
        (items[Next()], items[Next()]) = (Next(), Next());
    }

    private static void Fields(Node node)
    {
        (node.Value, node.Other) = (1, node);
    }

    private static Node ObjectWritten(Node node, Node other)
    {
        (node, node.Value) = (other, 6);
        return node;
    }

    private static void SharedField()
    {
        (shared.Value, shared) = (Next(), new Node());
    }

    private static void Property(Node node)
    {
        (node.Total, node.Value) = (1, 2);
    }

    private static int Indexer(Node node, int at)
    {
        (at, node[column: at, row: Next()]) = (4, 40);
        return at;
    }

    private static int FromCall(int[] items, int at)
    {
        (at, items[at]) = Pair();
        return at;
    }

    private static void Discard(int[] items, int at)
    {
        (_, items[at]) = (Next(), at = 2);
    }

    private static int Nested(int[] items, int at, Node node)
    {
        (at, (node.Value, items[at])) = (3, (4, 5));
        return at;
    }

    public static void Main()
    {
        int[] items = new int[8];
        Node node = new Node();
        shared = node;
        Elements(items, 1);
        Computed(items);
        Fields(node);
        SharedField();
        Property(node);
        Discard(items, 1);
        int total = Variables(1, 2) + Declared() + IndexWritten(items, 1) + ValueChangesIndex(items, 1) + ObjectWritten(node, node).Value;
        total = total + Indexer(node, 1) + FromCall(items, 1) + Nested(items, 1, node);
        Console.WriteLine(total);
    }
}

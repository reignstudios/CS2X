using System;

// Read as IntermediateSyntax by AssignedValueTests, and not run: Tests/Threads/ThreadAssignedValues
// is the program that runs. Each method of Program is one case: an assignment whose value is used.

public class Node
{
    public int Count;
    public long Wide;
    public string Name;
    public Node Next;
    public int[] Items = new int[4];
    public static Node Root;
    public static int Total;
}

public struct Pair
{
    public int A;
    public int B;
}

public static class Program
{
    private static int Next() { return 1; }
    private static Node Find() { return new Node(); }

    // ---- One form: nothing uses the value, or no other thread can reach the place ----------------

    public static void Statement(Node node, int value) { node.Count = value; }
    public static int Local(int value) { int local; return local = value; }
    public static int Parameter(int place, int value) { return place = value; }
    public static int StructLocal() { Pair pair = new Pair(); return pair.A = 3; }
    public static Node Initializer(int value) { return new Node { Count = value, Name = "a" }; }

    // ---- Two forms, the value read again where it is ---------------------------------------------

    public static int Field(Node node, int value) { return node.Count = value; }
    public static int Constant(Node node) { return node.Count = 5; }
    public static int Static(int value) { return Node.Total = value; }
    public static int Element(int[] items, int index, int value) { return items[index] = value; }
    public static int ByReference(ref int place, int value) { return place = value; }
    public static Node This(Node node) { return node.Next = node; }

    // ---- Two forms, the value held in a local ----------------------------------------------------

    public static int Computed(Node node) { return node.Count = Next(); }
    public static int FromField(Node node, Node other) { return node.Count = other.Count; }
    public static long Widened(Node node, int value) { return node.Wide = value; }
    public static int FromReference(Node node, ref int value) { return node.Count = value; }
    public static Pair Struct(Pair[] pairs, Node node) { return pairs[0] = new Pair(); }
    public static string Concat(Node node) { return node.Name += "x"; }
    public static int Ordered(int[] items, int at) { return items[at++] = at; }

    // ---- More than one --------------------------------------------------------------------------

    public static void Chain(Node a, Node b, Node c) { a.Count = b.Count = c.Count = 0; }
    public static Node CoalesceAssign(Node node, Node other) { return node.Next ??= other; }

    public static void Main()
    {
        Node node = new Node();
        Node other = new Node();
        int[] items = new int[4];
        Pair[] pairs = new Pair[2];
        int place = 0;
        Statement(node, 1);
        Chain(node, other, Find());
        int sum = Local(1) + Parameter(1, 2) + StructLocal() + Initializer(3).Count;
        sum += Field(node, 1) + Constant(node) + Static(2) + Element(items, 1, 3) + ByReference(ref place, 4) + This(node).Count;
        sum += Computed(node) + FromField(node, other) + (int)Widened(node, 5) + FromReference(node, ref place) + Struct(pairs, node).A + Ordered(items, 1);
        Console.WriteLine(sum + Concat(node) + CoalesceAssign(node, other).Name);
    }
}


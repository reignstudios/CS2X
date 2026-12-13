using System;

// Read as IntermediateSyntax by CompoundWriteTests, and not run: Tests/Apps/CompoundWrites is the
// program that runs. Each method of Program is one case: a compound assignment or a "++"/"--"
// with a built-in operator that is a statement, or whose place is a variable of the method.

public struct Pair
{
    public int A;
    public long B;
}

public struct Money
{
    public int Cents;
    public static Money operator +(Money left, Money right) { Money sum = new Money(); sum.Cents = left.Cents + right.Cents; return sum; }
}

public class Node
{
    public int Count;
    public long Wide;
    public byte Tiny;
    public uint Unsigned;
    public Pair Pair;
    public Money Money;
    public string Name;
    public Node Next;
    public int[] Items = new int[4];
    public Pair[] Pairs = new Pair[2];
    public static int Total;
}

public static class Program
{
    private static int Next() { return 1; }
    private static Node Find() { return new Node(); }

    // ---- The place needs nothing held: the lowered form is one assignment -----------------------

    public static void Local(int value) { int local = 1; local += value; }
    public static void Counter() { int i = 0; i++; }
    public static void Down(int place) { --place; }
    public static void Field(Node node, int value) { node.Count += value; }
    public static void FieldUp(Node node) { node.Count++; }
    public static void Static(int value) { Node.Total *= value; }
    public static void Element(int[] items, int index, int value) { items[index] -= value; }
    public static void ByReference(ref int place, int value) { place ^= value; }
    public static void Narrow(Node node) { node.Tiny += 10; }
    public static void Shift(Node node) { node.Tiny >>= 2; }
    public static void Unsigned(Node node, uint by) { node.Unsigned /= by; }
    public static void Widened(Node node, int value) { node.Wide += value; }
    public static void StructLocal() { Pair pair = new Pair(); pair.A += 3; }

    // ---- What the place is found with is held once -----------------------------------------------

    public static void Through(Node node) { node.Next.Count += 2; }
    public static void Found(int value) { Find().Count += value; }
    public static void ElementOfField(Node node) { node.Items[Next()]++; }
    public static void Moved(int[] items, int at) { items[at] += at++; }
    public static void Changed(Node node, Node other) { node.Count += (node = other).Count; }
    public static void StructElement(Node node, int index) { node.Pairs[index].B--; }
    public static void StructField(Node node) { node.Pair.A += 3; }

    // ---- The value is used, of a variable of the method ------------------------------------------

    public static int LocalValue(int value) { int local = 1; return local += value; }
    public static int LocalUp() { int local = 1; return ++local; }
    public static int LocalLater() { int local = 1; return local++; }
    public static int ParameterLater(int place) { return place--; }
    public static long StructLater() { Pair pair = new Pair(); return pair.B++; }

    // ---- Not one of these -----------------------------------------------------------------------

    public static int Shared(Node node) { return node.Count += 1; }
    public static void Operator(Node node, Money money) { node.Money += money; }
    public static void Text(Node node) { node.Name += "x"; }

    // ---- More than one --------------------------------------------------------------------------

    public static void Loop(Node node) { for (int i = 0; i < 3; i++) node.Wide--; }
    public static void Inside(int[] items, int at) { items[at++] += at++; }

    public static void Main()
    {
        Node node = new Node();
        Node other = new Node();
        node.Next = other;
        int[] items = new int[4];
        int place = 0;
        Local(1);
        Counter();
        Down(1);
        Field(node, 1);
        FieldUp(node);
        Static(2);
        Element(items, 1, 2);
        ByReference(ref place, 3);
        Narrow(node);
        Shift(node);
        Unsigned(node, 2);
        Widened(node, 1);
        StructLocal();
        Through(node);
        Found(1);
        ElementOfField(node);
        Moved(items, 1);
        Changed(node, other);
        StructElement(node, 1);
        StructField(node);
        Operator(node, new Money());
        Text(node);
        Loop(node);
        Inside(items, 0);
        Console.WriteLine(LocalValue(1) + LocalUp() + LocalLater() + ParameterLater(1) + (int)StructLater() + Shared(node));
    }
}

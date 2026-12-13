using System;

// Read as IntermediateSyntax by CompoundValueTests, and not run: Tests/Apps/CompoundValues and
// Tests/Threads/ThreadCompoundValues are the programs that run. Each method of Program is one
// case: a compound assignment or a "++"/"--" with a built-in operator whose value is used.

public enum Mode
{
    None = 0,
    A = 1,
    B = 2
}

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
    public char Letter;
    public float Single;
    public bool Flag;
    public Mode Mode;
    public Pair Pair;
    public Money Money;
    public Node Next;
    public int[] Items = new int[4];
    public static int Total;
}

public static class Program
{
    private static int Next() { return 1; }
    private static Node Find() { return new Node(); }

    // ---- One form: nothing uses the value, or no other thread can reach the place ----------------

    public static void Statement(Node node, int value) { node.Count += value; }
    public static void StatementUp(Node node) { node.Count++; }
    public static int Local(int value) { int local = 1; return local += value; }
    public static int Parameter(int place) { return ++place; }
    public static int StructLocal() { Pair pair = new Pair(); return pair.A += 3; }
    public static void Loop(Node node) { for (int i = 0; i < 3; i++, node.Count++) node.Wide--; }

    // ---- Two forms: the value that was written ---------------------------------------------------

    public static int Field(Node node, int value) { return node.Count += value; }
    public static int Constant(Node node) { return node.Count -= 5; }
    public static int Static(int value) { return Node.Total *= value; }
    public static int Element(int[] items, int index, int value) { return items[index] |= value; }
    public static int ByReference(ref int place, int value) { return place ^= value; }
    public static byte Narrow(Node node) { return node.Tiny += 10; }
    public static long Widened(Node node, int value) { return node.Wide += value; }
    public static byte Shift(Node node) { return node.Tiny <<= 3; }
    public static float Divided(Node node) { return node.Single /= 4; }
    public static bool Either(Node node, bool flag) { return node.Flag |= flag; }
    public static Mode Enum(Node node) { return node.Mode |= Mode.B; }
    public static int Prefix(Node node) { return ++node.Count; }
    public static long PrefixDown(Node node) { return --node.Wide; }
    public static char PrefixLetter(Node node) { return ++node.Letter; }
    public static Mode PrefixEnum(Node node) { return ++node.Mode; }

    // ---- Two forms: the value that was there -----------------------------------------------------

    public static int Postfix(Node node) { return node.Count++; }
    public static int PostfixElement(int[] items, int index) { return items[index]--; }
    public static byte PostfixNarrow(Node node) { return node.Tiny++; }
    public static float PostfixSingle(Node node) { return node.Single--; }

    // ---- What the place is found with, evaluated once --------------------------------------------

    public static int Found(int value) { return Find().Count += value; }
    public static int Through(Node node, int value) { return node.Next.Count += value; }
    public static int Ordered(int[] items, int at) { return items[at++] += at; }
    public static int Changed(Node node, Node other) { return node.Count += (node = other).Count; }
    public static int ElementOfField(Node node) { return node.Items[Next()]++; }
    public static long StructElement(Pair[] pairs, int index) { return ++pairs[index].B; }
    public static int StructField(Node node) { return node.Pair.A += 3; }

    // ---- An operator a type declares, and a string: an assignment --------------------------------

    public static Money Operator(Node node, Money money) { return node.Money += money; }

    // ---- More than one --------------------------------------------------------------------------

    public static void Both(Node a, Node b) { a.Count += b.Count += 2; }
    public static int Mixed(Node a, Node b) { return a.Count = b.Count++; }

    public static void Main()
    {
        Node node = new Node();
        Node other = new Node();
        node.Next = other;
        int[] items = new int[4];
        Pair[] pairs = new Pair[2];
        int place = 0;
        Statement(node, 1);
        StatementUp(node);
        Loop(node);
        Both(node, other);
        int sum = Local(1) + Parameter(1) + StructLocal();
        sum += Field(node, 1) + Constant(node) + Static(2) + Element(items, 1, 3) + ByReference(ref place, 4) + Narrow(node) + (int)Widened(node, 5) + Shift(node) + (int)Divided(node);
        sum += (Either(node, true) ? 1 : 0) + (int)Enum(node) + Prefix(node) + (int)PrefixDown(node) + PrefixLetter(node) + (int)PrefixEnum(node);
        sum += Postfix(node) + PostfixElement(items, 1) + PostfixNarrow(node) + (int)PostfixSingle(node);
        sum += Found(1) + Through(node, 2) + Ordered(items, 1) + Changed(node, other) + ElementOfField(node) + (int)StructElement(pairs, 1) + StructField(node);
        sum += Operator(node, new Money()).Cents + Mixed(node, other);
        Console.WriteLine(sum);
    }
}

using System;

// Deconstruction into targets that are found with something: a field of an object, an array
// element, an indexer, a property with accessors. C# evaluates what every target is found with,
// in the order the targets are written, then the value, and then it writes the targets in order.

public class Node
{
    public int Value;
    public string Name;
    public Node Next;
    public int[] Items = new int[4];
    public static int Shared;

    private int _total;
    public int Total
    {
        get { Console.WriteLine("  get Total"); return _total; }
        set { Console.WriteLine("  set Total " + value); _total = value; }
    }

    public int Plain { get; set; }
    public long Wide { get; set; }
}

public class Grid
{
    private int[] _cells = new int[8];
    public string Name;

    public Grid(string name) { Name = name; }

    public int this[int index]
    {
        get { Console.WriteLine("  get " + Name + "[" + index + "]"); return _cells[index]; }
        set { Console.WriteLine("  set " + Name + "[" + index + "] " + value); _cells[index] = value; }
    }

    public int this[int row, int column]
    {
        get { return _cells[row * 2 + column]; }
        set { Console.WriteLine("  set " + Name + "[" + row + ", " + column + "] " + value); _cells[row * 2 + column] = value; }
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
    private static Node current;

    private static int Next(string what) { Console.WriteLine("  " + what); return ++counter; }
    private static Node Make(string what) { Console.WriteLine("  " + what); return new Node(); }
    private static Grid Pick(string what, Grid grid) { Console.WriteLine("  " + what); return grid; }
    private static (int, int) Both(string what, int first, int second) { Console.WriteLine("  " + what); return (first, second); }
    private static (int, (string, int)) Nested(int first, string second, int third) { return (first, (second, third)); }

    // Nothing here changes what a target is found with.
    private static void Still(int[] items, int at, Node node)
    {
        (items[at], items[at + 1]) = (1, 2);
        (node.Value, node.Name) = (items[at], "still");
    }

    // The value of the first target is what the second one is found with.
    private static int Moved(int[] items, int at)
    {
        (at, items[at]) = (at + 2, 7);
        return at;
    }

    public static void Main()
    {
        Console.WriteLine("A1 an earlier target changes what a later one is found with");
        int[] a = new int[8];
        int i = 1;
        (i, a[i]) = (5, 7);
        Console.WriteLine("  i=" + i + " a[1]=" + a[1] + " a[5]=" + a[5]);

        Console.WriteLine("A2 the value changes what a target is found with");
        int[] b = new int[8];
        int j = 1;
        (b[j], j) = (j = 3, 9);
        Console.WriteLine("  j=" + j + " b[1]=" + b[1] + " b[3]=" + b[3]);

        Console.WriteLine("A3 a field of an object that a later target replaces");
        Node n = new Node();
        Node first = n;
        (n.Value, n) = (4, new Node());
        Console.WriteLine("  first=" + first.Value + " n=" + n.Value);

        Console.WriteLine("A4 targets with effects, then values");
        Node[] nodes = new Node[] { new Node(), new Node(), new Node() };
        counter = 0;
        (nodes[Next("index a")].Value, nodes[Next("index b")].Value) = (Next("value a") * 10, Next("value b") * 10);
        Console.WriteLine("  " + nodes[1].Value + " " + nodes[2].Value);

        Console.WriteLine("A5 a later target is a field of an earlier target");
        Node p = new Node();
        Node q = new Node();
        Node r = p;
        (r, r.Value) = (q, 6);
        Console.WriteLine("  p=" + p.Value + " q=" + q.Value);

        Console.WriteLine("A6 a call as the value changes what the targets are found with");
        int[] c = new int[8];
        int k = 0;
        int Step() { k += 2; return k; }
        (c[k], c[k + 1]) = (Step(), Step());
        Console.WriteLine("  k=" + k + " c[0]=" + c[0] + " c[1]=" + c[1] + " c[4]=" + c[4] + " c[5]=" + c[5]);

        Console.WriteLine("A7 a static field and a field of an object in a static field");
        current = new Node();
        Node before = current;
        (current.Value, current, Node.Shared) = (1, new Node(), 2);
        Console.WriteLine("  before=" + before.Value + " current=" + current.Value + " shared=" + Node.Shared);

        Console.WriteLine("A8 a swap of array elements and of fields");
        int[] d = new int[] { 1, 2, 3 };
        (d[0], d[2]) = (d[2], d[0]);
        Node left = new Node();
        Node right = new Node();
        left.Value = 10;
        right.Value = 20;
        (left.Value, right.Value) = (right.Value, left.Value);
        Console.WriteLine("  " + d[0] + " " + d[1] + " " + d[2] + " " + left.Value + " " + right.Value);

        Console.WriteLine("A9 fields of a struct in a local and in an array");
        Point point = new Point();
        Point[] points = new Point[3];
        int at = 0;
        (point.X, point.Y) = (3, 4);
        (at, points[at].X, points[at].Y) = (2, 5, 6);
        Console.WriteLine("  " + point.X + " " + point.Y + " at=" + at + " " + points[0].X + " " + points[0].Y + " " + points[2].X + " " + points[2].Y);

        Console.WriteLine("B1 into an indexer");
        Grid g = new Grid("g");
        Grid h = new Grid("h");
        (g[1], g[2]) = (11, 12);
        Console.WriteLine("  " + g.Peek(1) + " " + g.Peek(2));

        Console.WriteLine("B2 into an indexer: the index is evaluated before the value and before earlier writes");
        int m = 1;
        (m, g[m]) = (4, 40);
        Console.WriteLine("  m=" + m + " " + g.Peek(1) + " " + g.Peek(4));
        (g[m], m) = (m = 5, 50);
        Console.WriteLine("  m=" + m + " " + g.Peek(4) + " " + g.Peek(5));

        Console.WriteLine("B3 into an indexer: receivers, indexes, values, then the set calls");
        counter = 0;
        (Pick("pick g", g)[Next("index a")], Pick("pick h", h)[Next("index b")]) = (Next("value a") * 100, Next("value b") * 100);
        Console.WriteLine("  " + g.Peek(1) + " " + h.Peek(2));

        Console.WriteLine("B4 into an indexer: the receiver is replaced by an earlier target");
        Grid w = g;
        (w, w[3]) = (h, 33);
        Console.WriteLine("  " + w.Name + " " + g.Peek(3) + " " + h.Peek(3));

        Console.WriteLine("B5 into an indexer with two indexes and a swap through indexers");
        counter = 1;
        (g[1, 1], g[Next("row"), 0]) = (61, 62);
        (g[1], g[2]) = (g[2], g[1]);
        Console.WriteLine("  " + g.Peek(1) + " " + g.Peek(2));

        Console.WriteLine("C1 into properties");
        Node s = new Node();
        (s.Total, s.Plain, s.Wide) = (7, 8, 9);
        Console.WriteLine("  " + s.Plain + " " + s.Wide);
        (s.Plain, s.Total) = (s.Total + 1, s.Plain + 1);
        Console.WriteLine("  " + s.Plain);

        Console.WriteLine("C2 into properties: the receiver is evaluated before the value");
        Node t = new Node();
        Node kept = t;
        (t.Total, t) = (70, new Node());
        Console.WriteLine("  kept=" + kept.Plain + " same=" + (kept == t));
        (Make("make a").Total, Make("make b").Plain) = (Next("value a"), Next("value b"));

        Console.WriteLine("D1 from a tuple that is not a literal");
        int[] e = new int[4];
        int z = 0;
        (z, e[z]) = Both("both", 2, 22);
        Console.WriteLine("  z=" + z + " e[0]=" + e[0] + " e[2]=" + e[2]);
        (int, int) held = (3, 33);
        (z, e[z]) = held;
        Console.WriteLine("  z=" + z + " e[2]=" + e[2] + " e[3]=" + e[3]);
        (g[Next("index")], s.Total) = Both("both", 81, 82);

        Console.WriteLine("D2 nested targets, discards and conversions");
        Node u = new Node();
        int y = 1;
        (y, (u.Name, u.Items[y])) = Nested(3, "nested", 30);
        Console.WriteLine("  y=" + y + " " + u.Name + " " + u.Items[1] + " " + u.Items[3]);
        (_, u.Items[0]) = (Next("discarded"), 5);
        long big;
        double real;
        (big, real, u.Wide) = (y, u.Items[0], y + 1);
        Console.WriteLine("  " + u.Items[0] + " " + big + " " + real + " " + u.Wide);

        Console.WriteLine("D3 a declaration next to a target");
        int[] f = new int[4];
        (int fresh, f[fresh = 1]) = (2, 3);
        Console.WriteLine("  fresh=" + fresh + " f[1]=" + f[1] + " f[2]=" + f[2]);

        Console.WriteLine("D4 in a loop");
        int[] fib = new int[] { 0, 1 };
        for (int round = 0; round < 6; round++) (fib[0], fib[1]) = (fib[1], fib[0] + fib[1]);
        Console.WriteLine("  " + fib[0] + " " + fib[1]);
        int x = 0;
        int[] slots = new int[6];
        while (x < 5) (x, slots[x]) = (x + 1, x * x);
        Console.WriteLine("  " + slots[0] + " " + slots[1] + " " + slots[2] + " " + slots[3] + " " + slots[4]);

        Console.WriteLine("E1 in methods");
        int[] last = new int[6];
        Node still = new Node();
        Still(last, 2, still);
        Console.WriteLine("  " + last[2] + " " + last[3] + " " + still.Value + " " + still.Name);
        Console.WriteLine("  " + Moved(last, 0) + " " + last[0] + " " + last[2]);

        Console.WriteLine("done " + counter);
    }
}

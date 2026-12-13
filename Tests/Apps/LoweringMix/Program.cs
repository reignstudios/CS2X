using System;

// The null operators, deconstruction into targets and nested initializers where the types make a
// difference: type classes, generics, structs, by-reference parameters, closures, 64-bit values
// and conversions.

public interface IShape { int Area(); }
public class Square : IShape { public int Side; public int Area() { return Side * Side; } public override string ToString() { return "square " + Side; } }
public struct Dot : IShape { public int Size; public int Area() { return Size; } }

public class Base { public string Tag = "base"; public virtual string Who() { return "base"; } }
public class Derived : Base { public override string Who() { return "derived"; } }

public struct Point { public int X; public int Y; public Point(int x, int y) { X = x; Y = y; } }

public class Leaf
{
    public int Count;
    public string Name;
    public Leaf Next;
    public Point Where;
    public long Big;
    public long[] Longs = new long[4];
    public Point[] Points = new Point[4];
    private string _label;
    public string Label { get { Console.WriteLine("  get Label"); return _label; } set { Console.WriteLine("  set Label " + value); _label = value; } }
    public static Leaf Current { get { Console.WriteLine("  get Current"); return s_current; } set { s_current = value; } }
    private static Leaf s_current;
    public Point At() { return Where; }
    public long Wide { get; set; }
}

public struct Wrap
{
    public Leaf Inner;
    public string Text;
    public string Describe() { return Inner?.Name ?? Text ?? "empty"; }
    public void Fill(string text) { Text ??= text; (Text, Inner) = (Text + "!", Inner ?? new Leaf()); }
}

public class Box<T> where T : class
{
    public T Value;
    public T Or(T other) { return Value ?? other; }
    public void Fill(T other) { Value ??= other; }
    public string Text() { return Value?.ToString() ?? "nothing"; }
}

public class Grid
{
    private int[] _cells = new int[8];
    public int this[int index] { get { return _cells[index]; } set { Console.WriteLine("  set [" + index + "] " + value); _cells[index] = value; } }
    public Leaf Leaf = new Leaf();
}

public static class Program
{
    private static int AreaOf(IShape shape) { return shape?.Area() ?? -1; }
    private static string TextOf<T>(T value) { return value?.ToString() ?? "null"; }
    private static void Set(ref string text, out string other) { text ??= "ref"; other = text ?? "none"; }
    private static void Both(ref int a, out int b, int[] items) { b = 0; (a, items[a], b) = (2, 20, 3); }
    private static string Who(Base value) { return (value ?? new Derived()).Who(); }

    public static void Main()
    {
        Console.WriteLine("A1 type classes and generics");
        Square square = new Square();
        square.Side = 3;
        Square nothing = null;
        Console.WriteLine("  " + AreaOf(square) + " " + AreaOf(nothing));
        Box<string> box = new Box<string>();
        Console.WriteLine("  " + box.Or("other") + " " + box.Text());
        box.Fill("filled");
        box.Fill("again");
        Console.WriteLine("  " + box.Or("other") + " " + box.Text());
        Box<Square> squares = new Box<Square>();
        Console.WriteLine("  " + squares.Text());
        squares.Fill(square);
        Console.WriteLine("  " + squares.Text() + " " + (squares.Value?.Area() ?? -1));

        Dot dot = new Dot();
        dot.Size = 6;
        Console.WriteLine("  " + AreaOf(dot) + " " + TextOf(5) + " " + TextOf("five") + " " + TextOf<string>(null) + " " + TextOf(square));

        Console.WriteLine("A2 conversions");
        Base none = null;
        Derived derived = new Derived();
        Base chosen = derived ?? none;
        object thing = null;
        thing ??= "text";
        Base based = null;
        based ??= derived;
        Console.WriteLine("  " + Who(null) + " " + Who(new Base()) + " " + chosen.Who() + " " + thing + " " + based.Who());
        Console.WriteLine("  " + (none?.Who() ?? "none") + " " + (based?.Tag ?? "none") + " " + (thing?.ToString() ?? "null"));

        Console.WriteLine("A3 ref and out parameters, structs");
        string text = null;
        string other;
        Set(ref text, out other);
        Console.WriteLine("  " + text + " " + other);
        Wrap wrap = new Wrap();
        Console.WriteLine("  " + wrap.Describe());
        wrap.Fill("filled");
        wrap.Fill("again");
        Console.WriteLine("  " + wrap.Describe() + " " + wrap.Text);
        int first = 1;
        int second;
        int[] items = new int[4];
        Both(ref first, out second, items);
        Console.WriteLine("  " + first + " " + second + " " + items[1] + " " + items[2]);

        Console.WriteLine("A4 members of value types and accessors after ?.");
        Leaf leaf = new Leaf();
        Leaf missing = null;
        leaf.Where = new Point(3, 4);
        leaf.Name = "leaf";
        Console.WriteLine("  " + (leaf?.Where.X ?? -1) + " " + (missing?.Where.Y ?? -1) + " " + (leaf?.At().Y ?? -1));
        Console.WriteLine("  " + (leaf?.Label ?? "no label") + " " + (leaf?.Label?.Length ?? -1) + " " + (missing?.Label ?? "missing"));
        leaf.Label = "label";
        Console.WriteLine("  " + (leaf?.Label ?? "no label") + " " + (leaf?.Label?.Length ?? -1));
        Console.WriteLine("  " + (Leaf.Current?.Name ?? "no current"));
        Leaf.Current = leaf;
        Console.WriteLine("  " + (Leaf.Current?.Name ?? "no current") + " " + (Leaf.Current?.Next?.Name ?? "no next"));
        Leaf.Current?.At();
        Console.WriteLine("  " + (leaf?.Name.Length ?? 0) + " " + (leaf?.Big ?? -1) + " " + (missing?.Big ?? -1) + " " + (leaf?.Longs[1] ?? -1));

        Console.WriteLine("A5 closures");
        Leaf held = leaf;
        string label = null;
        int Count() { return held?.Count ?? -1; }
        void Clear() { held = null; label ??= "set in closure"; }
        Console.WriteLine("  " + Count());
        Clear();
        Console.WriteLine("  " + Count() + " " + label);

        Console.WriteLine("B1 deconstruction into long and struct targets");
        int i = 1;
        (leaf.Longs[i], i, leaf.Big, leaf.Wide) = (1L << 40, 2, 5000000000L, i);
        Console.WriteLine("  " + leaf.Longs[1] + " " + leaf.Longs[2] + " " + i + " " + leaf.Big + " " + leaf.Wide);
        (i, leaf.Points[i], leaf.Where) = (3, new Point(7, 8), leaf.Points[i]);
        Console.WriteLine("  " + leaf.Points[2].X + " " + leaf.Points[3].X + " " + leaf.Where.X + " " + i);
        Point p = new Point(1, 2);
        Point[] points = new Point[] { new Point(1, 1), new Point(2, 2) };
        (points[0], points[1]) = (points[1], points[0]);
        (p.X, p.Y) = (p.Y, p.X);
        Console.WriteLine("  " + points[0].X + " " + points[1].X + " " + p.X + " " + p.Y);

        Console.WriteLine("B2 nested tuple values");
        int[] a = new int[4];
        int k = 0;
        string name;
        ((k, a[k]), name) = ((2, 9), "nested");
        Console.WriteLine("  " + k + " " + a[0] + " " + a[2] + " " + name);
        var pair = (1, (a, "x"));
        (k, (a, name)) = pair;
        Console.WriteLine("  " + k + " " + name);

        Console.WriteLine("C1 initializers with indexers");
        Grid grid = new Grid { [1] = 5, [2] = 6, Leaf = { Name = "in grid", Where = { X = 9 }, Next = new Leaf { Name = "next" } } };
        Console.WriteLine("  " + grid[1] + " " + grid[2] + " " + grid.Leaf.Name + " " + grid.Leaf.Where.X + " " + grid.Leaf.Next.Name);
    }
}

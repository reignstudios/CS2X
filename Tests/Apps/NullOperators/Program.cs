using System;

// The null operators: "??", "?.", "?[]" and "??=". Every one tests a value for null and then uses
// it, and the value is evaluated once, whatever it is.

public delegate void Report(int value);

public class Leaf
{
    public int Count;
    public string Name;
    public Leaf Next;
    public int[] Items;
    public Leaf[] Leaves;
    public Report Changed;
    public static Leaf Root;
    public static string Title;

    private string _label;
    public string Label
    {
        get { Console.WriteLine("  get Label"); return _label; }
        set { Console.WriteLine("  set Label " + value); _label = value; }
    }

    public Leaf(string name) { Name = name; }

    public int Bump() { Console.WriteLine("  Bump " + Name); return ++Count; }
    public Leaf Self(string what) { Console.WriteLine("  " + what); return this; }
    public string Describe() { return Name ?? "(no name)"; }
    public string NameOr(string other) { return Name ?? other; }
    public string NextNameOr(string other) { return Next?.Name ?? other; }
    public string NextName() { return Next?.Name ?? "(no next)"; }
    public void Raise(int value) { Changed?.Invoke(value); }
    public string Named(string name) { return Name ??= name; }
}

public class Shelf
{
    private string[] _slots = new string[4];
    public string this[int index]
    {
        get { Console.WriteLine("  get [" + index + "]"); return _slots[index]; }
        set { Console.WriteLine("  set [" + index + "] " + value); _slots[index] = value; }
    }
}

public struct Pair
{
    public string First;
    public Leaf Second;
}

public static class Program
{
    private static int counter;

    private static string Text(string what, string result) { Console.WriteLine("  " + what); return result; }
    private static Leaf Find(string what, Leaf result) { Console.WriteLine("  " + what); return result; }
    private static int Index(string what, int result) { Console.WriteLine("  " + what); return result; }
    private static void Shown(int value) { Console.WriteLine("  shown " + value); }
    private static string Show(string text) { return text == null ? "null" : "'" + text + "'"; }

    private static string OrDefault(string text) { return text ?? "default"; }
    private static int CountOf(Leaf leaf) { return leaf?.Count ?? -1; }
    private static int Length(string text) { return text?.Length ?? 0; }

    public static void Main()
    {
        Leaf none = null;
        Leaf leaf = new Leaf("leaf");
        leaf.Count = 3;
        leaf.Next = new Leaf("second");
        leaf.Next.Count = 8;
        leaf.Items = new int[] { 10, 20, 30 };
        leaf.Leaves = new Leaf[] { leaf.Next, null };

        Console.WriteLine("A1 ?? on a local, a parameter, a field, an array element and a static field");
        string missing = null;
        string present = "present";
        string[] texts = new string[] { null, "one" };
        Leaf unnamed = new Leaf(null);
        Console.WriteLine("  " + (missing ?? "none") + " " + (present ?? "none"));
        Console.WriteLine("  " + OrDefault(null) + " " + OrDefault("given"));
        Console.WriteLine("  " + (unnamed.Name ?? "none") + " " + (leaf.Name ?? "none"));
        Console.WriteLine("  " + (texts[0] ?? "none") + " " + (texts[1] ?? "none"));
        Console.WriteLine("  " + (Leaf.Title ?? "none"));
        Leaf.Title = "title";
        Console.WriteLine("  " + (Leaf.Title ?? "none"));
        Console.WriteLine("  " + unnamed.Describe() + " " + leaf.Describe());
        Console.WriteLine("  " + unnamed.NameOr("other") + " " + leaf.NameOr("other") + " " + unnamed.NextNameOr("other") + " " + leaf.NextNameOr("other"));

        Console.WriteLine("A2 ?? evaluates its left side once and its right side only when needed");
        Console.WriteLine("  " + (Text("left", null) ?? Text("right", "r")));
        Console.WriteLine("  " + (Text("left", "l") ?? Text("right", "r")));
        Console.WriteLine("  " + (Text("first", null) ?? Text("second", null) ?? Text("third", "t")));
        Console.WriteLine("  " + (Text("first", null) ?? Text("second", "s") ?? Text("third", "t")));
        Console.WriteLine("  " + (texts[Index("index", 0)] ?? "none") + " " + (texts[Index("index", 1)] ?? "none"));
        Console.WriteLine("  " + (Find("find", unnamed).Name ?? "none"));

        Console.WriteLine("A3 ?? on a field of a struct and on objects");
        Pair pair = new Pair();
        Console.WriteLine("  " + (pair.First ?? "none") + " " + (pair.Second ?? leaf).Name);
        pair.First = "first";
        pair.Second = leaf.Next;
        Console.WriteLine("  " + (pair.First ?? "none") + " " + (pair.Second ?? leaf).Name);

        Console.WriteLine("B1 ?. as a statement");
        none?.Bump();
        leaf?.Bump();
        leaf.Next?.Bump();
        leaf.Next.Next?.Bump();
        Find("find none", null)?.Bump();
        Find("find leaf", leaf)?.Bump();
        Console.WriteLine("  " + leaf.Count + " " + leaf.Next.Count);

        Console.WriteLine("B2 ?. with a value that is an object");
        Console.WriteLine("  " + Show(none?.Name) + " " + Show(leaf?.Name));
        Console.WriteLine("  " + Show(leaf.Next?.Name) + " " + Show(leaf.Next.Next?.Name));
        Console.WriteLine("  " + Show(Find("find none", null)?.Name) + " " + Show(Find("find leaf", leaf)?.Name));
        Leaf found = leaf?.Next;
        Console.WriteLine("  " + Show(found.Name) + " " + (none?.Next == null));

        Console.WriteLine("B3 ?. in a chain");
        Console.WriteLine("  " + Show(leaf?.Next?.Name) + " " + Show(leaf?.Next?.Next?.Name) + " " + Show(none?.Next?.Name));
        Console.WriteLine("  " + Show(none?.Next.Next.Name) + " " + Show(leaf?.Next.Name));
        Console.WriteLine("  " + Show(none?.Self("not called").Name) + " " + Show(leaf?.Self("called").Self("called again")?.Name));
        Console.WriteLine("  " + Show(leaf.Next?.Self("second")?.Next?.Self("not called").Name));
        Console.WriteLine("  " + leaf.NextName() + " " + leaf.Next.NextName());

        Console.WriteLine("B4 ?. on a member of a value type, under ??");
        Console.WriteLine("  " + (none?.Count ?? -1) + " " + (leaf?.Count ?? -1) + " " + (leaf?.Next?.Count ?? -1) + " " + (leaf?.Next?.Next?.Count ?? -1));
        Console.WriteLine("  " + CountOf(null) + " " + CountOf(leaf) + " " + Length(null) + " " + Length("four"));
        Console.WriteLine("  " + (none?.Bump() ?? Index("no bump", -1)) + " " + (leaf?.Bump() ?? Index("not evaluated", -1)));
        int total = (leaf?.Count ?? 0) + (none?.Count ?? 100);
        Console.WriteLine("  " + total);

        Console.WriteLine("B5 ?[]");
        int[] noItems = null;
        Console.WriteLine("  " + (noItems?[1] ?? -1) + " " + (leaf.Items?[1] ?? -1) + " " + (none?.Items?[2] ?? -1) + " " + (leaf?.Items?[2] ?? -1));
        Console.WriteLine("  " + Show(leaf.Leaves?[0]?.Name) + " " + Show(leaf.Leaves?[1]?.Name) + " " + Show(none?.Leaves?[0]?.Name));
        Console.WriteLine("  " + (leaf.Items?[Index("index", 0)] ?? -1) + " " + (noItems?[Index("not evaluated", 0)] ?? -1));
        Console.WriteLine("  " + Show(leaf.Leaves?[Index("index", 0)].Name) + " " + (leaf?.Leaves[0].Count ?? -1));

        Console.WriteLine("B6 ?. in a condition and in a loop");
        if (leaf?.Next != null) Console.WriteLine("  has next");
        if (none?.Next == null) Console.WriteLine("  has none");
        if (leaf?.Name == "leaf" && none?.Name != "leaf") Console.WriteLine("  names");
        int steps = 0;
        for (Leaf at = leaf; at?.Name != null; at = at.Next) steps++;
        Console.WriteLine("  " + steps);
        for (int i = 0; i < 2; i++, leaf.Next?.Bump(), none?.Bump()) Console.WriteLine("  round " + i);

        Console.WriteLine("B7 ?. on a delegate");
        leaf.Raise(1);
        leaf.Changed = Shown;
        leaf.Raise(2);
        Report report = null;
        report?.Invoke(3);
        report = Shown;
        report?.Invoke(4);

        Console.WriteLine("C1 ??= as a statement");
        string local = null;
        local ??= Text("value", "set");
        local ??= Text("not evaluated", "again");
        unnamed.Name ??= Text("value", "named");
        unnamed.Name ??= Text("not evaluated", "again");
        texts[0] ??= Text("value", "zero");
        texts[1] ??= Text("not evaluated", "again");
        Leaf.Root ??= Find("value", leaf);
        Leaf.Root ??= Find("not evaluated", none);
        Console.WriteLine("  " + local + " " + unnamed.Name + " " + texts[0] + " " + texts[1] + " " + Leaf.Root.Name);

        Console.WriteLine("C2 ??= as a value");
        string other = null;
        Leaf fresh = new Leaf(null);
        string[] more = new string[2];
        Console.WriteLine("  " + (other ??= "a") + " " + (other ??= "b"));
        Console.WriteLine("  " + (fresh.Name ??= "c") + " " + (fresh.Name ??= "d") + " " + fresh.Named("e"));
        Console.WriteLine("  " + (more[Index("index", 1)] ??= Text("value", "f")) + " " + (more[Index("index", 1)] ??= Text("not evaluated", "g")));
        Console.WriteLine("  " + (Find("find", new Leaf(null)).Name ??= "h") + " " + Show(more[0]));

        Console.WriteLine("C3 ??= on a property with accessors and on an indexer");
        Shelf shelf = new Shelf();
        fresh.Label ??= Text("value", "label");
        fresh.Label ??= Text("not evaluated", "again");
        shelf[Index("index", 2)] ??= Text("value", "slot");
        shelf[Index("index", 2)] ??= Text("not evaluated", "again");
        Console.WriteLine("  " + (shelf[1] ??= "one") + " " + (shelf[1] ??= "two"));
        Console.WriteLine("  " + (Find("find", fresh).Label ??= "not written"));

        Console.WriteLine("C4 ??= after ?.");
        none?.Name ??= Text("not evaluated", "x");
        fresh.Next?.Name ??= Text("not evaluated", "x");
        leaf?.Next.Next ??= Find("value", new Leaf("third"));
        Console.WriteLine("  " + leaf.Next.Next.Name);

        Console.WriteLine("D1 an assignment after ?.");
        none?.Count = Index("not evaluated", 1);
        leaf?.Count = Index("value", 40);
        leaf?.Next.Count += 2;
        leaf?.Label = "written";
        none?.Label = "not written";
        Console.WriteLine("  " + leaf.Count + " " + leaf.Next.Count);

        counter++;
        Console.WriteLine("done " + counter);
    }
}

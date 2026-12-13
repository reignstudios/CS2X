using System;

// "throw" where a value stands: the right side of "??", a side of "?:", and the whole body of an
// expression-bodied member. The side that does not throw is evaluated as if the throw were not
// there, and what the throw is given is evaluated only when the throw is reached.
// Where the "??" or "?:" is the whole value of a declaration, a return or an assignment to a
// variable or a member of "this", CS2X writes the test as a statement before it (T10 has every
// such statement, and those next to them that cannot be written that way); anywhere else the
// throw is the call of a method that throws (T11 has one for every kind of value).
// Tests/Threads/ThreadThrowExpressions has throws of this kind in a program with threads.

public class Missing : Exception
{
    public int Code;
    public Missing(string message, int code) : base(message) { Code = code; }
}

public enum Shade
{
    None,
    Light,
    Dark
}

public struct Pair
{
    public int A;
    public long B;
    public Pair(int a, long b) { A = a; B = b; }
}

public interface IMeasured
{
    int Size { get; }
}

public struct Small : IMeasured
{
    public int Size { get { return 2; } }
}

public class Large : IMeasured
{
    public int Extent;
    public int Size { get { return Extent; } }
}

public class Node
{
    public string Name;
    public Node Next;
    public int Count;
    public long Wide;
    public Pair Pair;
    public int[] Items;
    private string _label;

    public Node() { }

    // What the constructor is given is checked where it is stored.
    public Node(string name, int[] items)
    {
        Name = name ?? throw new ArgumentNullException("name");
        Items = items ?? throw new ArgumentNullException("items");
    }

    public string NameOrThrow() => Name ?? throw new Missing("no name", 1);
    public int Fail() => throw new InvalidOperationException("fail");
    public void FailVoid() => throw new InvalidOperationException("fail void");
    public int this[int index] => index >= 0 && index < Items.Length ? Items[index] : throw new IndexOutOfRangeException("index " + index);

    public string Label
    {
        get => _label ?? throw new Missing("no label", 2);
        set => _label = value ?? throw new ArgumentNullException("value");
    }
}

public class Guarded : IDisposable
{
    public void Dispose() { Console.WriteLine("  disposed"); }
}

public class Holder
{
    public static string Shared;
    public string Text;
    public long Wide;
    public object Any;
    private string _told;

    public string Auto { get; set; }
    public string Told
    {
        get { return _told; }
        set { Console.WriteLine("  told " + value); _told = value; }
    }

    // Members of "this": nothing comes before the value, and nothing is written when it throws.
    public void Fill(string text, int number)
    {
        Text = text ?? throw new Missing("no text", 50);
        this.Auto = text ?? throw new Missing("no auto", 51);
        Any = text ?? throw new Missing("no object", 52);
        Wide = number > 0 ? number : throw new Missing("no number", 53);
        Told = number > 1 ? text : throw new Missing("nothing to tell", 54);
    }

    public string State() { return Text + " " + Auto + " " + Any + " " + Wide + " " + Told; }
}

public static class Throws
{
    private static readonly string Fixed = Pick("fixed") ?? throw new Missing("no fixed", 3);
    private static int made;

    private static string Pick(string text) { return text; }
    private static int Say(string what, int value) { Console.WriteLine("  " + what); return value; }
    private static string Tell(string what, string value) { Console.WriteLine("  " + what); return value; }
    private static Holder Find(string what, Holder holder) { Console.WriteLine("  " + what); return holder; }
    private static string ReadOnce(Node node) { return Tell("read", node.Name) ?? throw new Missing("read nothing", 55); }
    private static long Widened(int value) { return value > 0 ? value : throw new Missing("not widened", 56); }
    private static object AsObject(string text) { return (text ?? throw new Missing("no text for object", 57)); }
    private static int Narrowed(long value) { return (int)(value > 0 ? value : throw new Missing("not narrowed", 58)); }
    private static string Changed(string text, string other)
    {
        // A parameter is the target.
        text = other ?? throw new Missing("parameter", 59);
        return text;
    }
    private static void Swap(ref string text, string other)
    {
        // What the caller gave is written only when nothing is thrown.
        text = other ?? throw new Missing("by reference", 60);
    }
    private static Missing Make(string message, int code) { made++; return new Missing(message, code); }

    private static T Need<T>(T value) where T : class => value ?? throw new Missing("needed", 4);
    private static int SizeOf(IMeasured measured) => measured.Size > 0 ? measured.Size : throw new Missing("no size", 5);

    private static int Positive(int value) { return value > 0 ? value : throw new Missing("not positive " + value, 6); }
    private static long PositiveWide(long value) { return value > 0 ? value : throw new Missing("not positive " + value, 7); }
    private static double PositiveReal(double value) { return value > 0 ? value : throw new Missing("not positive", 8); }
    private static bool True(bool value) { return value ? value : throw new Missing("false", 9); }
    private static char Letter(char value) { return value >= 'a' ? value : throw new Missing("no letter", 10); }
    private static Shade Shaded(Shade value) { return value != Shade.None ? value : throw new Missing("no shade", 11); }
    private static Pair Filled(Pair value) { return value.A != 0 ? value : throw new Missing("empty pair", 12); }
    private static (int, string) Both(int number, string text) { return text != null ? (number, text) : throw new Missing("no text", 13); }
    private static int[] Some(int[] items) { return items.Length > 0 ? items : throw new Missing("no items", 14); }
    private static object Held(object value) { return value ?? throw new Missing("no object", 15); }
    private static Func<int, int> Callable(Func<int, int> function) { return function ?? throw new Missing("no function", 16); }
    private static int Twice(int value) { return value * 2; }

    private static string Caught(Exception exception)
    {
        Missing missing = exception as Missing;
        return missing != null ? "Missing " + missing.Code + " " + missing.Message : "other " + exception.Message;
    }

    // One method for each group. In a C function with "try" a compiler for asm.js writes, after
    // every call, a test for every "try" of the function, so one method with all the groups
    // makes a function too large for a browser to compile in the time a test has.
    public static void Run()
    {
        Node node = new Node();
        node.Name = "node";
        node.Items = new int[] { 4, 5, 6 };
        Node empty = new Node();

        RightSide(node, empty);
        Sides();
        Kinds(node);
        Order(node);
        Members(node);
        Nested(node, empty);
        Generic(node);
        Blocks(empty);
        Places(node);
        Statements(node, empty);
        Values(node, empty);
    }

    private static void RightSide(Node node, Node empty)
    {
        Console.WriteLine("T1 the right side of ??");
        string name = node.Name ?? throw new Missing("no name", 20);
        Console.WriteLine("  " + name + " " + node.NameOrThrow() + " " + Fixed);
        try
        {
            string none = empty.Name ?? throw new Missing("empty name", 21);
            Console.WriteLine("  not reached " + none);
        }
        catch (Missing missing)
        {
            Console.WriteLine("  " + Caught(missing));
        }
        try
        {
            Console.WriteLine("  not reached " + empty.NameOrThrow());
        }
        catch (Exception exception)
        {
            Console.WriteLine("  " + Caught(exception));
        }
    }

    private static void Sides()
    {
        Console.WriteLine("T2 a side of ?:");
        int count = 3;
        int positive = count > 0 ? count : throw new Missing("count", 22);
        int first = count < 0 ? throw new Missing("negative", 23) : count + 1;
        Console.WriteLine("  " + positive + " " + first + " " + Positive(5));
        try
        {
            Console.WriteLine("  not reached " + Positive(-5));
        }
        catch (Missing missing)
        {
            Console.WriteLine("  " + Caught(missing));
        }
        try
        {
            int reversed = count > 0 ? throw new Missing("first side", 24) : count;
            Console.WriteLine("  not reached " + reversed);
        }
        catch (Missing missing)
        {
            Console.WriteLine("  " + Caught(missing));
        }
    }

    private static void Kinds(Node node)
    {
        Console.WriteLine("T3 every kind of value");
        Pair pair = Filled(new Pair(1, 2));
        (int number, string text) = Both(7, "seven");
        Console.WriteLine("  " + PositiveWide(5000000000L) + " " + PositiveReal(1.5) + " " + True(true) + " " + Letter('q') + " " + (int)Shaded(Shade.Dark)
            + " " + pair.A + pair.B + " " + number + text + " " + Some(node.Items).Length + " " + (string)Held("8") + " " + Callable(Twice)(9));
        int failed = 0;
        try { PositiveWide(-5000000000L); } catch (Missing missing) { failed += missing.Code; Console.WriteLine("  " + Caught(missing)); }
        try { PositiveReal(-1.5); } catch (Missing missing) { failed += missing.Code; }
        try { True(false); } catch (Missing missing) { failed += missing.Code; }
        try { Letter('A'); } catch (Missing missing) { failed += missing.Code; }
        try { Shaded(Shade.None); } catch (Missing missing) { failed += missing.Code; }
        try { Filled(new Pair()); } catch (Missing missing) { failed += missing.Code; }
        try { Both(1, null); } catch (Missing missing) { failed += missing.Code; }
        try { Some(new int[0]); } catch (Missing missing) { failed += missing.Code; }
        try { Held(null); } catch (Missing missing) { failed += missing.Code; }
        try { Callable(null); } catch (Missing missing) { failed += missing.Code; }
        Console.WriteLine("  " + failed);
    }

    private static void Order(Node node)
    {
        Console.WriteLine("T4 what is evaluated, and in which order");
        int count = 3;
        made = 0;
        int sum = Say("left", 1) + (count > 0 ? Say("kept", 2) : throw Make("unused", 25)) + Say("right", 3);
        string kept = node.Name ?? throw Make("unused", 26);
        Console.WriteLine("  " + sum + " " + kept + " " + made);
        try
        {
            int lost = Say("left", 1) + (count < 0 ? Say("unused", 2) : throw Make("thrown " + Say("message", 4), 27)) + Say("unused", 3);
            Console.WriteLine("  not reached " + lost);
        }
        catch (Missing missing)
        {
            Console.WriteLine("  " + Caught(missing) + " " + made);
        }
    }

    private static void Members(Node node)
    {
        Console.WriteLine("T5 expression-bodied members");
        Console.WriteLine("  " + node[1] + " " + new Node("made", node.Items).Name);
        try { Console.WriteLine("  not reached " + node[3]); } catch (IndexOutOfRangeException exception) { Console.WriteLine("  " + exception.Message); }
        try { Console.WriteLine("  not reached " + node.Fail()); } catch (InvalidOperationException exception) { Console.WriteLine("  " + exception.Message); }
        try { node.FailVoid(); } catch (InvalidOperationException exception) { Console.WriteLine("  " + exception.Message); }
        try { new Node(null, node.Items); } catch (ArgumentNullException) { Console.WriteLine("  no name given"); }
        try { new Node("x", null); } catch (ArgumentNullException) { Console.WriteLine("  no items given"); }
        try { Console.WriteLine("  not reached " + node.Label); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing)); }
        node.Label = "label";
        try { node.Label = null; } catch (ArgumentNullException) { Console.WriteLine("  no label given"); }
        Console.WriteLine("  " + node.Label);
    }

    private static void Nested(Node node, Node empty)
    {
        Console.WriteLine("T6 nested, and with ?. and ??=");
        int count = 3;
        Node last = new Node();
        last.Name = "last";
        last.Count = 4;
        node.Next = last;
        string found = empty.Name ?? node.Next.Name ?? throw new Missing("neither", 28);
        int rank = count > 5 ? 1 : count > 1 ? 2 : throw new Missing("too low", 29);
        string through = node.Next?.Name ?? throw new Missing("no next", 30);
        int counted = node.Next?.Count ?? throw new Missing("no next count", 31);
        string assigned = empty.Name ??= node.Name ?? throw new Missing("nothing to assign", 32);
        Console.WriteLine("  " + found + " " + rank + " " + through + " " + counted + " " + assigned + " " + empty.Name);
        empty.Name = null;
        try { Console.WriteLine("  not reached " + (empty.Name ?? empty.Next?.Name ?? throw new Missing("neither", 33))); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing)); }
        try { Console.WriteLine("  not reached " + (count > 5 ? 1 : count > 4 ? 2 : throw new Missing("too low", 34))); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing)); }
        try { Console.WriteLine("  not reached " + (empty.Next?.Count ?? throw new Missing("no next count", 35))); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing)); }
    }

    private static void Generic(Node node)
    {
        Console.WriteLine("T7 generic methods, type classes and local functions");
        Small small = new Small();
        Large large = new Large();
        large.Extent = 12;
        int limit = 10;
        int Limited(int value) => value <= limit ? value : throw new Missing("over " + limit, 36);
        Console.WriteLine("  " + Need("text") + " " + Need(node).Name + " " + SizeOf(small) + " " + SizeOf(large) + " " + Limited(10));
        try { Need<string>(null); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing)); }
        large.Extent = 0;
        try { SizeOf(large); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing)); }
        limit = 5;
        try { Limited(6); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing)); }
    }

    private static void Blocks(Node empty)
    {
        Console.WriteLine("T8 inside try, finally, using and loops");
        int count = 3;
        int total = 0;
        int caught = 0;
        for (int i = 0; i < 6; i++)
        {
            try
            {
                total += i % 3 != 2 ? i : throw new Missing("loop", i);
            }
            catch (Missing missing)
            {
                caught += missing.Code;
                if (missing.Code == 5) break;
                continue;
            }
            finally
            {
                total += 100;
            }
            total += 1000;
        }
        Console.WriteLine("  " + total + " " + caught);
        try
        {
            using (Guarded guarded = new Guarded())
            {
                string inside = empty.Name ?? throw new Missing("in using", 37);
                Console.WriteLine("  not reached " + inside);
            }
        }
        catch (Missing missing)
        {
            Console.WriteLine("  " + Caught(missing));
        }
        try
        {
            try
            {
                total = count > 0 ? throw new Missing("inner", 38) : 0;
            }
            catch (Missing missing)
            {
                // The exception that was caught, thrown again where a value stands.
                total = missing.Code > 100 ? missing.Code : throw missing;
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine("  " + Caught(exception) + " " + total);
        }
    }

    private static void Places(Node node)
    {
        Console.WriteLine("T9 as an argument, an index and a condition");
        int count = 3;
        int[] items = node.Items;
        Console.WriteLine("  " + Twice(count > 0 ? count : throw new Missing("argument", 39)) + " " + items[count > 2 ? 2 : throw new Missing("index", 40)]
            + " " + ((count > 0 ? true : throw new Missing("condition", 41)) ? "yes" : "no"));
        try
        {
            Console.WriteLine("  not reached " + Twice(Say("argument", count) > 5 ? count : throw new Missing("argument", 42)));
        }
        catch (Missing missing)
        {
            Console.WriteLine("  " + Caught(missing));
        }
        try
        {
            items[count > 5 ? 1 : throw new Missing("index", 43)] = Say("unused", 1);
        }
        catch (Missing missing)
        {
            Console.WriteLine("  " + Caught(missing) + " " + items[1]);
        }
        while (count > 0 ? count-- > 1 : throw new Missing("loop condition", 44)) { }
        Console.WriteLine("  " + count);
    }

    private static Pair SamePair(Pair pair) { return pair; }
    private static int FirstOf((int, string) both) { return both.Item1; }
    private static char Upper(char letter) { return (char)(letter - 32); }

    private static void Values(Node node, Node empty)
    {
        Console.WriteLine("T11 every kind of value, in the middle of an expression");
        long wide = 5000000000L;
        double real = 1.5;
        bool flag = true;
        char letter = 'q';
        Shade shade = Shade.Dark;
        Pair pair = new Pair(1, 2);
        string text = "seven";
        Func<int, int> function = Twice;
        object held = "12345678";

        long wideSum = 1L + (wide > 0 ? wide : throw new Missing("wide", 90));
        double realSum = 0.5 + (real > 0 ? real : throw new Missing("real", 91));
        bool not = !(flag ? flag : throw new Missing("flag", 92));
        char upper = Upper(letter >= 'a' ? letter : throw new Missing("letter", 93));
        int dark = 1 + (int)(shade != Shade.None ? shade : throw new Missing("shade", 94));
        long pairSum = SamePair(pair.A != 0 ? pair : throw new Missing("pair", 95)).B + 10;
        int first = FirstOf(text != null ? (7, text) : throw new Missing("tuple", 96));
        int length = (node.Items ?? throw new Missing("items", 97)).Length;
        int called = (function ?? throw new Missing("function", 98))(9);
        int counted = 1 + ((string)(held ?? throw new Missing("held", 99))).Length;
        Console.WriteLine("  " + wideSum + " " + realSum + " " + not + " " + upper + " " + dark + " " + pairSum + " " + first + " " + length + " " + called + " " + counted);

        wide = -wide;
        real = -real;
        flag = false;
        letter = 'A';
        shade = Shade.None;
        pair = new Pair();
        text = null;
        function = null;
        held = null;
        int failed = 0;
        try { wideSum = 1L + (wide > 0 ? wide : throw new Missing("wide", 90)); } catch (Missing missing) { failed += missing.Code; Console.WriteLine("  " + Caught(missing) + " " + wideSum); }
        try { realSum = 0.5 + (real > 0 ? real : throw new Missing("real", 91)); } catch (Missing missing) { failed += missing.Code; }
        try { not = !(flag ? flag : throw new Missing("flag", 92)); } catch (Missing missing) { failed += missing.Code; }
        try { upper = Upper(letter >= 'a' ? letter : throw new Missing("letter", 93)); } catch (Missing missing) { failed += missing.Code; }
        try { dark = 1 + (int)(shade != Shade.None ? shade : throw new Missing("shade", 94)); } catch (Missing missing) { failed += missing.Code; }
        try { pairSum = SamePair(pair.A != 0 ? pair : throw new Missing("pair", 95)).B + 10; } catch (Missing missing) { failed += missing.Code; Console.WriteLine("  " + Caught(missing) + " " + pairSum); }
        try { first = FirstOf(text != null ? (7, text) : throw new Missing("tuple", 96)); } catch (Missing missing) { failed += missing.Code; Console.WriteLine("  " + Caught(missing) + " " + first); }
        try { length = (empty.Items ?? throw new Missing("items", 97)).Length; } catch (Missing missing) { failed += missing.Code; }
        try { called = (function ?? throw new Missing("function", 98))(9); } catch (Missing missing) { failed += missing.Code; }
        try { counted = 1 + ((string)(held ?? throw new Missing("held", 99))).Length; } catch (Missing missing) { failed += missing.Code; }
        Console.WriteLine("  " + failed + " " + realSum + " " + not + " " + upper + " " + dark + " " + length + " " + called + " " + counted);
    }

    private static void Statements(Node node, Node empty)
    {
        Console.WriteLine("T10 statements that test first, and those that cannot");
        int[] items = new int[] { 1, 2, 3 };
        int three = 3;
        Holder holder = new Holder();
        holder.Fill("filled", 3);
        Console.WriteLine("  " + holder.State());
        try { holder.Fill(null, 3); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing) + " | " + holder.State()); }
        try { holder.Fill("again", 0); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing) + " | " + holder.State()); }
        try { holder.Fill("once more", 1); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing) + " | " + holder.State()); }

        // A local keeps what it had when the value throws.
        string local = "before";
        try { local = empty.Name ?? throw new Missing("local", 61); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing) + " " + local); }
        local = node.Name ?? throw new Missing("local", 62);
        string given = "given";
        try { Swap(ref given, null); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing) + " " + given); }
        Swap(ref given, "swapped");
        Console.WriteLine("  " + local + " " + Changed("first", "second") + " " + given);
        try { Changed("first", null); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing)); }

        // Declarations and returns whose value is converted.
        long wide = three > 0 ? three : throw new Missing("wide", 63);
        double real = three > 0 ? three : throw new Missing("real", 64);
        object any = node.Name ?? throw new Missing("any", 65);
        string parenthesized = (node.Name ?? throw new Missing("parenthesized", 66));
        Console.WriteLine("  " + wide + " " + real + " " + any + " " + parenthesized + " " + Widened(7) + " " + AsObject("object") + " " + Narrowed(9L));
        try { Widened(0); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing)); }
        try { AsObject(null); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing)); }
        try { Narrowed(-9L); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing)); }

        // The value is read once.
        Console.WriteLine("  " + ReadOnce(node));
        try { ReadOnce(empty); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing)); }

        // A discard.
        _ = node.Name ?? throw new Missing("discard", 67);
        try { _ = empty.Name ?? throw new Missing("discard", 68); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing)); }

        // A target that takes something to find is found before the value: these are not tested first.
        try { items[Say("index", 1)] = three < 0 ? 5 : throw new Missing("element", 69); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing) + " " + items[1]); }
        try { Find("holder", holder).Text = empty.Name ?? throw new Missing("member", 70); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing) + " " + holder.Text); }
        items[Say("index", 2)] = three > 0 ? 30 : throw new Missing("element", 71);
        Find("holder", holder).Text = node.Name ?? throw new Missing("member", 72);
        Holder.Shared = node.Name ?? throw new Missing("shared", 73);
        Console.WriteLine("  " + items[2] + " " + holder.Text + " " + Holder.Shared);
        try { Holder.Shared = empty.Name ?? throw new Missing("shared", 74); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing) + " " + Holder.Shared); }

        // A local that a local function reads.
        string captured = node.Name ?? throw new Missing("captured", 75);
        int Length() => captured.Length;
        captured = three > 0 ? captured + "!" : throw new Missing("captured", 76);
        Console.WriteLine("  " + captured + " " + Length());
        try { captured = empty.Name ?? throw new Missing("captured", 77); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing) + " " + captured + " " + Length()); }

        // Where no statement can come first: the first part of "for", "using", and two throws in one value.
        for (string text = node.Name ?? throw new Missing("for", 78); text.Length < 6; text += "+") Console.WriteLine("  " + text);
        try { for (string text = empty.Name ?? throw new Missing("for", 79); text.Length < 6; text += "+") Console.WriteLine("  not reached"); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing)); }
        Guarded source = new Guarded();
        Guarded none = null;
        using (Guarded guarded = source ?? throw new Missing("using", 80)) Console.WriteLine("  using");
        try { using (Guarded guarded = none ?? throw new Missing("using", 81)) Console.WriteLine("  not reached"); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing)); }
        try
        {
            using Guarded declared = none ?? throw new Missing("using declaration", 82);
            Console.WriteLine("  not reached");
        }
        catch (Missing missing)
        {
            Console.WriteLine("  " + Caught(missing));
        }
        string both = (node.Name ?? throw new Missing("left", 83)) + (node.Next.Name ?? throw new Missing("right", 84));
        Console.WriteLine("  " + both);
        try { both = (node.Name ?? throw new Missing("left", 85)) + (empty.Name ?? throw new Missing("right", 86)); } catch (Missing missing) { Console.WriteLine("  " + Caught(missing) + " " + both); }
    }
}

public static class Program
{
    public static void Main()
    {
        Throws.Run();
    }
}

using System;

// The program of ThrowExpressionTests: "throw" where a value stands. It is loaded, not run;
// Tests/Apps/ThrowExpressions is the program that runs.

public class Missing : Exception
{
    public Missing(string message) : base(message) { }
}

public struct Pair
{
    public int A;
}

public class Node
{
    public static string Shared;
    public string Name;
    public Node Next;
    public string Auto { get; set; }

    public void SetName(string name) { Name = name ?? throw new Missing("name"); }
    public void SetAuto(string name) { this.Auto = name ?? throw new Missing("auto"); }
    public string NameOrThrow() => Name ?? throw new Missing("no name");
}

public static class Program
{
    private static int Next() { return 1; }
    private static string Text() { return "text"; }
    private static int Twice(int value) { return value * 2; }
    private static Pair Same(Pair pair) { return pair; }

    // ---- A statement that tests first ----

    private static string Declared(string text)
    {
        string kept = text ?? throw new Missing("m");
        return kept;
    }

    private static string DeclaredFromField(Node node)
    {
        string kept = node.Name ?? throw new Missing("m");
        return kept;
    }

    private static object DeclaredConverted(string text)
    {
        object kept = text ?? throw new Missing("m");
        return kept;
    }

    private static int DeclaredWhenFalse(int value)
    {
        int kept = value > 0 ? value : throw new Missing("m");
        return kept;
    }

    private static string Returned(string text) { return text ?? throw new Missing("m"); }
    private static string ReturnedFromField(Node node) { return node.Name ?? throw new Missing("m"); }
    private static string ReturnedFromCall() { return Text() ?? throw new Missing("m"); }
    private static int WhenFalse(int value) { return value > 0 ? value : throw new Missing("m"); }
    private static int WhenTrue(int value) { return value < 0 ? throw new Missing("m") : value + 1; }
    private static long Converted(int value) { return value > 0 ? value : throw new Missing("m"); }
    private static int Cast(long value) { return (int)(value > 0 ? value : throw new Missing("m")); }

    private static string Assigned(string text)
    {
        string kept = "a";
        kept = text ?? throw new Missing("m");
        return kept;
    }

    private static void ByReference(ref string place, string text) { place = text ?? throw new Missing("m"); }
    private static void Discarded(string text) { _ = text ?? throw new Missing("m"); }
    private static int Whole() => throw new Missing("m");
    private static void WholeVoid() => throw new Missing("m");

    // ---- A call of a method that throws ----

    private static int Argument(int value) { return Twice(value > 0 ? value : throw new Missing("m")); }
    private static void Element(int[] items, int value) { items[Next()] = value > 0 ? value : throw new Missing("m"); }
    private static void Member(Node node, string text) { node.Name = text ?? throw new Missing("m"); }
    private static void Static(string text) { Node.Shared = text ?? throw new Missing("m"); }
    private static string Nested(string first, string second) { return first ?? second ?? throw new Missing("m"); }
    private static Pair Struct(Pair pair) { return Same(pair.A != 0 ? pair : throw new Missing("m")); }
    private static long Wide(long value) { return 1 + (value > 0 ? value : throw new Missing("m")); }
    private static int Sum(int value) { return Next() + (value > 0 ? value : throw new Missing("m")); }

    private static void InFor(string text)
    {
        for (string each = text ?? throw new Missing("m"); each.Length < 3; each += "+") { }
    }

    public static void Main()
    {
        Node node = new Node();
        node.SetName("n");
        node.SetAuto("a");
        int[] items = new int[2];
        string place = null;
        Pair pair = new Pair();
        pair.A = 1;
        Console.WriteLine(Declared("a") + DeclaredFromField(node) + DeclaredConverted("a") + DeclaredWhenFalse(1) + Returned("a") + ReturnedFromField(node) + ReturnedFromCall()
            + WhenFalse(1) + WhenTrue(1) + Converted(1) + Cast(1L) + Assigned("a") + node.NameOrThrow());
        ByReference(ref place, "a");
        Discarded("a");
        Element(items, 1);
        Member(node, "a");
        Static("a");
        InFor("a");
        Console.WriteLine(Argument(1) + Nested("a", "b") + Struct(pair).A + Wide(1L) + Sum(1));
        if (items[0] > 5)
        {
            Whole();
            WholeVoid();
        }
    }
}
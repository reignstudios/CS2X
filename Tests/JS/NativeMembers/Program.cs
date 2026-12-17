using System;

// Extern properties and an extern constructor of a program's own on the JavaScript target.
// A property has its attribute on itself, for a property that is only read, or on each
// accessor: the value written is the last operand. A constructor makes what its attribute
// names, and its type has the attribute as well: it is a type of JavaScript, not one CS2X writes.
public static class Page
{
    [CS2X.Native("Math.PI")]
    public static extern double Pi { get; }

    public static extern int Counter
    {
        [CS2X.Native("globalThis.cs2xCounter")] get;
        [CS2X.Native("globalThis.cs2xCounter = $0")] set;
    }
}

[CS2X.Native("Map")]
public sealed class Table
{
    [CS2X.Native("new Map()")]
    public extern Table();

    [CS2X.Native("$0.size")]
    public extern int Count { get; }

    [CS2X.Native("$0.set($1, $2)")]
    public extern void Set(string key, int value);

    [CS2X.Native("$0.get($1)")]
    public extern int Get(string key);
}

public static class Program
{
    public static void Main()
    {
        Console.WriteLine(Page.Pi > 3.14);
        Page.Counter = 5;
        Page.Counter += 2;
        Console.WriteLine(Page.Counter);

        Table table = new Table();
        table.Set("one", 1);
        table.Set("two", 2);
        Console.WriteLine(table.Count);
        Console.WriteLine(table.Get("two"));
    }
}

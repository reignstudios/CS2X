using System;

// Extern properties and an extern constructor of a program's own on the Python target.
// A property has its attribute on itself, for a property that is only read, or on each
// accessor: the value written is the last operand. A constructor makes what its attribute
// names, and its type has the attribute as well: it is a type of Python, not one CS2X writes.
public static class Settings
{
    [CS2X.Native("(sys.maxsize > 0)")]
    public static extern bool HasLargest { get; }

    public static extern int Counter
    {
        [CS2X.Native("globals().get(\"cs2x_test_counter\", 0)")] get;
        [CS2X.Native("globals().__setitem__(\"cs2x_test_counter\", $0)")] set;
    }
}

[CS2X.Native("list")]
public sealed class Items
{
    [CS2X.Native("list")]
    public extern Items();

    [CS2X.Native("len")]
    public extern int Count { get; }

    [CS2X.Native("$0.append($1)")]
    public extern void Add(int value);

    [CS2X.Native("$0[$1]")]
    public extern int At(int index);
}

public static class Program
{
    public static void Main()
    {
        Console.WriteLine(Settings.HasLargest);
        Settings.Counter = 5;
        Settings.Counter += 2;
        Console.WriteLine(Settings.Counter);

        Items items = new Items();
        items.Add(10);
        items.Add(20);
        Console.WriteLine(items.Count);
        Console.WriteLine(items.At(1));
    }
}

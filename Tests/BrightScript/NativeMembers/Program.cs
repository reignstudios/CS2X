using System;

// Extern properties and an extern constructor of a program's own on the BrightScript target.
// A property has its attribute on itself, for a property that is only read, or on each
// accessor: the value written is the last operand. A constructor makes what its attribute
// names, and its type has the attribute as well: it is an object of BrightScript, not one
// CS2X writes.
public static class Settings
{
    [CS2X.Native("Chr(65)")]
    public static extern string Letter { get; }

    public static extern int Counter
    {
        [CS2X.Native("GetGlobalAA().cs2xTestCounter")] get;
        [CS2X.Native("GetGlobalAA().AddReplace(\"cs2xTestCounter\", $0)")] set;
    }
}

[CS2X.Native("roArray")]
public sealed class Items
{
    [CS2X.Native("CreateObject(\"roArray\", 4, true)")]
    public extern Items();

    [CS2X.Native("$0.Count()")]
    public extern int Count { get; }

    [CS2X.Native("$0.Push($1)")]
    public extern void Add(int value);

    [CS2X.Native("$0[$1]")]
    public extern int At(int index);
}

public static class Program
{
    public static void Main()
    {
        Console.WriteLine(Settings.Letter);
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

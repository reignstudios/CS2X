using System;

// An extern constructor of a class that CS2X writes itself: what the attribute names would
// not be a Table. The class needs [CS2X.Native] as well, or the constructor a body.
public sealed class Table
{
    [CS2X.Native("CreateObject(\"roArray\", 4, true)")]
    public extern Table();

    public int Count;
}

public static class Program
{
    public static void Main()
    {
        Table table = new Table();
        Console.WriteLine(table.Count);
    }
}

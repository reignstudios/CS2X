using System;

// When the static constructor of a type runs, next to the arguments of what makes it run.
//
// .NET runs it when the member is reached, which is after the arguments have been evaluated.
// CS2X runs it before the statement's arguments (DOCS.md, "Runtime differences from .NET").
// expected.txt is what CS2X prints; dotnet.txt is what .NET prints.

public static class Registry
{
    public static int Value;

    static Registry()
    {
        Console.WriteLine("static constructor of Registry");
    }

    public static int Add(int value)
    {
        Console.WriteLine("Registry.Add");
        return value + 1;
    }
}

public static class Settings
{
    public static int Value;

    static Settings()
    {
        Console.WriteLine("static constructor of Settings");
    }
}

public sealed class Item
{
    static Item()
    {
        Console.WriteLine("static constructor of Item");
    }

    public Item(int value)
    {
        Console.WriteLine("constructor of Item");
    }
}

public static class Program
{
    private static int Argument(string of)
    {
        Console.WriteLine("argument of " + of);
        return 1;
    }

    public static int Main()
    {
        Console.WriteLine("a call:");
        Registry.Add(Argument("Registry.Add"));

        Console.WriteLine("an assignment to a static field:");
        Settings.Value = Argument("Settings.Value");

        Console.WriteLine("a new object:");
        Item item = new Item(Argument("new Item"));
        return item == null ? 1 : 0;
    }
}
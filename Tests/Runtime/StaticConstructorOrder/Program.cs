using System;

// When static constructors run.
//
// .NET runs the static constructor of a type when the type is first used: what the program
// does decides their order, and the static constructor of a type that is never used never
// runs. CS2X runs every static constructor of the program once, before Main, in an order the
// text of the program decides (SPEC.md, "When a static constructor runs"):
//
//   1. the order in which the types are declared;
//   2. a type that the static constructor of another type uses runs before that one;
//   3. in a circle the type that is declared first runs last, and the others find its statics
//      as they are before it has run.
//
// expected.txt is what CS2X prints; dotnet.txt is what .NET prints.

public static class Trace
{
    public static int Note(string name, int value)
    {
        Console.WriteLine("static constructor of " + name);
        return value;
    }
}

public static class First
{
    public static int Value;

    static First()
    {
        Value = Trace.Note("First", 1);
    }
}

// Uses Later, which is declared after it: Later runs before it, in CS2X as in .NET.
public static class Needs
{
    public static int Value;

    static Needs()
    {
        Value = Later.Value + Trace.Note("Needs", 1);
    }
}

public static class Later
{
    public static int Value;

    static Later()
    {
        Value = Trace.Note("Later", 10);
    }
}

// Never used when the program runs: Main names it in a branch that is not taken.
public static class Unused
{
    public static int Value;

    static Unused()
    {
        Value = Trace.Note("Unused", 5);
    }
}

// A circle: each needs the other. The one that begins first finds the other's value, and the
// other finds 0. In .NET the one the program uses first begins first; in CS2X, the one that is
// declared first runs last.
public static class Left
{
    public static int Value;

    static Left()
    {
        Value = Right.Value + Trace.Note("Left", 1);
    }
}

public static class Right
{
    public static int Value;

    static Right()
    {
        Value = Left.Value + Trace.Note("Right", 10);
    }
}

public sealed class Item
{
    public static int Made;

    static Item()
    {
        Made = Trace.Note("Item", 100);
    }

    public Item()
    {
        Made++;
    }
}

public static class Program
{
    public static int Main()
    {
        Console.WriteLine("Main begins");
        Console.WriteLine("Right, then Left: " + Right.Value + " " + Left.Value);
        Item item = new Item();
        Console.WriteLine("Item: " + Item.Made);
        Console.WriteLine("Needs: " + Needs.Value);
        Console.WriteLine("First: " + First.Value);
        if (Item.Made > 1000) Console.WriteLine("Unused: " + Unused.Value);
        Console.WriteLine("Main ends");
        return item == null ? 1 : 0;
    }
}
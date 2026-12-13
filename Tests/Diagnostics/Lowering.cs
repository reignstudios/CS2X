using System;

// Constructs that pass the analyzer but that the IntermediateSyntax loader rejects (CS2X2xxx).
public struct Offset
{
    public int Amount;

    public int Add(int value)
    {
        return value + Amount;
    }
}

public class BagEnumerator
{
    public int Current
    {
        get { return 0; }
    }

    public bool MoveNext()
    {
        return false;
    }
}

public class Bag
{
}

// foreach calls the GetEnumerator() a collection declares itself: an extension method is not one.
public static class BagExtensions
{
    public static BagEnumerator GetEnumerator(this Bag bag)
    {
        return new BagEnumerator();
    }
}

// A property with [NativeFieldName] is the field its path names. The compiler follows the path,
// and the property has no storage, so it cannot be assigned, not even in a constructor.
public sealed class Shelf
{
    private int[] _items = new int[2];
    private string _name = "shelf";

    [CS2X.NativeFieldName("_items.Length")]
    public int Count { get; }

    [CS2X.NativeFieldName("_missing.Length")]
    public int Missing { get; }

    [CS2X.NativeFieldName("_name")]
    public int Wrong { get; }

    public Shelf(int count)
    {
        Count = count; // expect: CS2X2001
    }

    public string Name()
    {
        return _name;
    }
}

public static class Program
{
    private static void Hello()
    {
        Console.WriteLine("hello");
    }

    public static void Main()
    {
        Offset offset = new Offset();
        Func<int, int> add = offset.Add; // expect: CS2X2001
        Console.WriteLine(add(1));

        Action first = Hello;
        Action both = first + first; // expect: CS2X2001
        first += Hello; // expect: CS2X2001
        both();

        Shelf shelf = new Shelf(1);
        Console.WriteLine(shelf.Name() + shelf.Count);
        Console.WriteLine(shelf.Missing); // expect: CS2X2001
        Console.WriteLine(shelf.Wrong); // expect: CS2X2001

        Bag bag = new Bag();
        foreach (int item in bag) // expect: CS2X2001
        {
            Console.WriteLine(item);
        }
    }
}

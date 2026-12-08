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
    public BagEnumerator GetEnumerator()
    {
        return new BagEnumerator();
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

        Bag bag = new Bag();
        foreach (int item in bag) // expect: CS2X2001
        {
            Console.WriteLine(item);
        }
    }
}

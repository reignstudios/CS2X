using System;
using System.Collections;
using System.Collections.Generic;
using CS2X;

// Non-generic collections are not supported: naming a type of System.Collections is the error.
public sealed class Bag : IEnumerable // expect: CS2X1037
{
    public IEnumerator GetEnumerator() { return null; } // expect: CS2X1030 CS2X1037
}

public interface IMeasured
{
    [NativeFieldName("_items.Length")]
    int Count { get; } // expect: CS2X1038
}

// A property with [NativeFieldName] is another field under its own name, written "{ get; }".
public class Stack
{
    private int[] _items = new int[4];
    private static int[] _shared = new int[4];

    [NativeFieldName("_items.Length")]
    public int Count { get; }

    [NativeFieldName("_items.Length")]
    public int Settable { get; set; } // expect: CS2X1038

    [NativeFieldName("_items.Length")]
    public int Private { get; private set; } // expect: CS2X1038

    [NativeFieldName("_items.Length")]
    public int Computed { get { return _items.Length; } } // expect: CS2X1038

    [NativeFieldName("_items.Length")]
    public int Arrow => _items.Length; // expect: CS2X1038

    [NativeFieldName("_items.Length")]
    public int Initialized { get; } = 4; // expect: CS2X1038

    [NativeFieldName("_shared.Length")]
    public static int Shared { get; } // expect: CS2X1038

    [NativeFieldName("_items.Length")]
    public virtual int Virtual { get; } // expect: CS2X1038 CS2X1029

    [NativeFieldName("")]
    public int Nameless { get; } // expect: CS2X1038

    [NativeFieldName("_items.Length")]
    public int this[int index] { get { return _items[index]; } } // expect: CS2X1038
}

public static class Program
{
    private static int Count(System.Collections.IEnumerable items) // expect: CS2X1037
    {
        int count = 0;
        foreach (object item in items) count++;
        return count;
    }

    public static void Main()
    {
        // An interface is a type class as well, so most uses are two errors.
        IEnumerable held = "text"; // expect: CS2X1030 CS2X1037
        IEnumerator walker = null; // expect: CS2X1030 CS2X1037
        object any = walker ?? (object)new Bag();
        bool isOne = any is IEnumerable; // expect: CS2X1031 CS2X1037

        // The generic ones are the collections of CS2X.
        List<int> numbers = new List<int>();
        numbers.Add(1);
        int total = 0;
        foreach (int number in numbers) total += number;
        foreach (char letter in "text") total += letter;
        Stack stack = new Stack();
        Console.WriteLine(total + Count("text") + stack.Count);
    }
}

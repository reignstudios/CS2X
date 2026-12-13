using System;
using System.Collections.Generic;
using CS2X;

// What collections have in CS2X and not in .NET: GetBackingArray(), the array a list keeps its
// items in; [NativeFieldName], which makes a property another field under its own name; and
// IEnumerable<T> and IEnumerator<T> without their non-generic bases, so that a collection of a
// program implements them with two members and one. This program is not one .NET can build.

// A stack over an array that is always exactly as long as the stack, as List<T> is on the
// targets that can resize an array in place: Count is the length field of the array.
public sealed class Stack
{
    private int[] _items = new int[0];
    private readonly Inner _inner = new Inner();

    [NativeFieldName("_items.Length")]
    public int Count { get; }

    // A path of more than two parts, and one through a property that is a field.
    [NativeFieldName("_inner.Values.Length")]
    public int InnerCount { get; }

    [NativeFieldName("_inner.Name")]
    public string InnerName { get; }

    public void Push(int item)
    {
        int count = _items.Length;
        Array.Resize(ref _items, count + 1);
        _items[count] = item;
    }

    public int Pop()
    {
        int last = _items.Length - 1;
        int item = _items[last];
        Array.Resize(ref _items, last);
        return item;
    }
}

public sealed class Inner
{
    public long[] Values { get; set; } = new long[3];
    public string Name = "inner";
}

public struct Pair
{
    private int[] _both;

    public Pair(int first, int second)
    {
        _both = new int[] { first, second };
    }

    [NativeFieldName("_both.Length")]
    public int Count { get; }
}

// A collection of a program that is an IEnumerable<T>. foreach calls the public GetEnumerator();
// the one of the interface is there because C# asks for it and is never compiled.
public sealed class Ring<T> : IEnumerable<T>
{
    private readonly T[] _items;
    private readonly int _start;

    public Ring(T[] items, int start)
    {
        _items = items;
        _start = start;
    }

    public Turn GetEnumerator() { return new Turn(this); }

    IEnumerator<T> IEnumerable<T>.GetEnumerator() { return GetEnumerator(); }

    public struct Turn : IEnumerator<T>
    {
        private readonly Ring<T> _ring;
        private int _done;

        internal Turn(Ring<T> ring)
        {
            _ring = ring;
            _done = 0;
            Current = default(T);
        }

        public T Current { get; private set; }

        public bool MoveNext()
        {
            T[] items = _ring._items;
            if (_done == items.Length) return false;
            Current = items[(_ring._start + _done) % items.Length];
            _done++;
            return true;
        }
    }
}

public static class Program
{
    private static string Join<T>(IEnumerable<T> items)
    {
        string text = "";
        foreach (T item in items) text += item.ToString() + " ";
        return text;
    }

    private static int Count<TItems, T>(TItems items) where TItems : IEnumerable<T>
    {
        int count = 0;
        foreach (T item in items) count++;
        return count;
    }

    public static void Main()
    {
        List<int> numbers = new List<int>();
        for (int i = 1; i <= 5; i++) numbers.Add(i);

        // The array itself, not a copy: what is written into it is written into the list.
        int[] items = numbers.GetBackingArray();
        int total = 0;
        for (int i = 0; i < numbers.Count; i++) total += items[i];
        items[0] = 100;
        Console.WriteLine("backing array: " + total + " " + numbers[0] + " " + (items.Length >= numbers.Count));

        // Whether it has spare capacity is the target's: no spare item where an array is resized in place.
        Console.WriteLine("the array is as long as the list: " + (items.Length == numbers.Count));

        // It is the array of the list until the list is next changed: take it again.
        numbers.Add(6);
        items = numbers.GetBackingArray();
        items[5] += 60;
        Console.WriteLine("taken again: " + numbers[5] + " " + numbers.Count);

        List<string> names = new List<string>();
        names.Add("one");
        names.Add("two");
        string[] held = names.GetBackingArray();
        held[1] = "zwei";
        Console.WriteLine("references: " + names[0] + " " + names[1]);

        Stack stack = new Stack();
        stack.Push(7);
        stack.Push(8);
        stack.Push(9);
        Console.WriteLine("stack: " + stack.Count + " " + stack.Pop() + " " + stack.Count + " " + stack.InnerCount + " " + stack.InnerName);
        Pair pair = new Pair(1, 2);
        Console.WriteLine("pair: " + pair.Count);

        Ring<int> ring = new Ring<int>(new int[] { 1, 2, 3, 4 }, 2);
        int around = 0;
        foreach (int item in ring) around = around * 10 + item;
        Console.WriteLine("ring: " + around + " " + Join(ring) + Join(new Ring<string>(new string[] { "a", "b" }, 1)) + Join(numbers)
            + Count<Ring<int>, int>(ring) + " " + Count<List<string>, string>(names) + " " + Count<int[], int>(new int[] { 7, 8 }));

#if CS2X_ARGUMENT_CHECKS
        // An index outside the list is found with --argument-checks, as in .NET, and not without.
        try
        {
            Console.WriteLine(numbers[6]);
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("index 6 of 6 items: ArgumentOutOfRangeException");
        }
        try
        {
            numbers.Insert(8, 0);
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("insert at 8 of 6 items: ArgumentOutOfRangeException");
        }
        try
        {
            numbers.RemoveAt(-1);
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("remove at -1: ArgumentOutOfRangeException");
        }
        numbers.Insert(6, 7);
        Console.WriteLine("insert at the end: " + numbers[6] + " " + numbers.Count);
#endif
    }
}

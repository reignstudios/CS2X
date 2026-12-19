using System;
using System.Collections.Generic;

// List<T> of the Micro runtime. A list owns its array, and Dispose frees the array and the
// list. Items that are objects are the program's, which frees them before the list.

class Item
{
    public int Value;
    public Item(int value) { Value = value; }
}

struct Pair
{
    public int Left;
    public int Right;

    public Pair(int left, int right)
    {
        Left = left;
        Right = right;
    }

    public bool Equals(Pair other) { return Left == other.Left && Right == other.Right; }
    public override int GetHashCode() { return Left * 31 + Right; }
}

static class Program
{
    static int Sum(List<int> list)
    {
        int sum = 0;
        foreach (int value in list) sum += value;
        return sum;
    }

    static int CountOf(List<int> list) { return list.Count; }

    static void Main()
    {
        // Numbers: the list grows past its first array.
        List<int> numbers = new List<int>();
        for (int i = 0; i < 10; i++) numbers.Add(i * i);
        Console.WriteLine(numbers.Count);
        Console.WriteLine(Sum(numbers));
        numbers[2] = 100;
        numbers.RemoveAt(0);
        numbers.Insert(1, -5);
        Console.WriteLine(numbers[0] + " " + numbers[1] + " " + numbers[2]);
        Console.WriteLine(numbers.IndexOf(81) + " " + numbers.Contains(7) + " " + numbers.Remove(9));
        int[] copy = numbers.ToArray();
        Console.WriteLine(copy.Length + " " + copy[copy.Length - 1]);
        GC.Free(copy);
        Console.WriteLine(numbers.GetBackingArray().Length >= numbers.Count);
        numbers.Clear();
        Console.WriteLine(numbers.Count);
        numbers.Dispose();

        // A list in a using statement is gone when the statement ends.
        using (List<int> scoped = new List<int>(32))
        {
            scoped.Add(4);
            scoped.Add(5);
            Console.WriteLine(Sum(scoped));
        }

        // A list that nothing takes is not freed by the compiler: it is the program's.
        Console.WriteLine("live: " + GC.GetLiveObjectCount());

        // Strings: the list keeps what Add is given, and the program frees it.
        List<string> words = new List<string>();
        words.Add("literal");
        words.Add(String.Copy("copied"));
        words.Add("joined " + words.Count);
        foreach (string word in words) Console.WriteLine(word);
        Console.WriteLine(words.Contains("copied") + " " + words.IndexOf("missing"));
        for (int i = 0; i < words.Count; i++) GC.Free(words[i]);
        words.Dispose();

        // Objects.
        List<Item> items = new List<Item>();
        for (int i = 1; i <= 5; i++) items.Add(new Item(i));
        Item third = items[2];
        Console.WriteLine(items.IndexOf(third) + " " + items.Count);
        items[2] = new Item(30);
        GC.Free(third);
        int total = 0;
        foreach (Item item in items) total += item.Value;
        Console.WriteLine(total);
        foreach (Item item in items) GC.Free(item);
        items.Dispose();

        // Structs are compared with their Equals.
        List<Pair> pairs = new List<Pair>();
        pairs.Add(new Pair(1, 2));
        pairs.Add(new Pair(3, 4));
        Console.WriteLine(pairs.IndexOf(new Pair(3, 4)) + " " + pairs.Contains(new Pair(4, 3)));
        pairs.Dispose();

        Console.WriteLine("live at end: " + GC.GetLiveObjectCount());
    }
}

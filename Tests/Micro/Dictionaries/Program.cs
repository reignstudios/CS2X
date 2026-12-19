using System;
using System.Collections.Generic;

// Dictionary<TKey, TValue> of the Micro runtime. A dictionary owns its two arrays, and Dispose
// frees them and the dictionary. Keys and values that are objects are the program's.

class Item
{
    public int Value;
    public Item(int value) { Value = value; }
}

struct Point
{
    public int X;
    public int Y;

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    public bool Equals(Point other) { return X == other.X && Y == other.Y; }
    public override int GetHashCode() { return X * 31 + Y; }
}

enum Color { Red, Green, Blue }

static class Program
{
    static void Main()
    {
        // Numbers: the table grows several times.
        Dictionary<int, int> squares = new Dictionary<int, int>();
        for (int i = 0; i < 100; i++) squares.Add(i, i * i);
        Console.WriteLine(squares.Count + " " + squares[7] + " " + squares[99] + " " + squares.GetValueOrDefault(1000));
        Console.WriteLine(squares.ContainsKey(50) + " " + squares.ContainsKey(-1) + " " + squares.ContainsValue(81));
        int found;
        Console.WriteLine(squares.TryGetValue(12, out found) + " " + found);
        Console.WriteLine(squares.TryGetValue(-12, out found) + " " + found);
        squares[7] = -7;
        Console.WriteLine(squares.TryAdd(7, 0) + " " + squares.TryAdd(100, 10000) + " " + squares[7]);
        for (int i = 0; i < 100; i += 2) squares.Remove(i);
        Console.WriteLine(squares.Count + " " + squares.Remove(2) + " " + squares.GetValueOrDefault(2, -1));
        int sum = 0;
        foreach (KeyValuePair<int, int> pair in squares) sum += pair.Key;
        int keys = 0;
        foreach (int key in squares.Keys) keys += key;
        long values = 0;
        foreach (int value in squares.Values) values += value;
        Console.WriteLine(sum + " " + keys + " " + values + " " + squares.Keys.Count);
        squares.TrimExcess();
        squares.EnsureCapacity(300);
        Console.WriteLine(squares.Count + " " + squares[99]);
        squares.Clear();
        Console.WriteLine(squares.Count);
        squares.Dispose();
        Console.WriteLine("live: " + GC.GetLiveObjectCount());

        // Keys that are literals, and values that are objects the program frees.
        using (Dictionary<string, Item> items = new Dictionary<string, Item>())
        {
            items.Add("one", new Item(1));
            items.Add("two", new Item(2));
            items["three"] = new Item(3);
            Console.WriteLine(items["two"].Value + " " + items.ContainsKey("t" + "wo") + " " + (items.GetValueOrDefault("four") == null));

            // A key that is put together is lent for a lookup, and the compiler frees it.
            string t = String.Copy("t");
            Console.WriteLine(items[t + "hree"].Value + " " + items.ContainsKey(t + "en"));
            GC.Free(t);

            // A value that is replaced is the program's to free.
            Item old = items["one"];
            items["one"] = new Item(10);
            GC.Free(old);

            int total = 0;
            foreach (KeyValuePair<string, Item> pair in items) total += pair.Value.Value;
            Console.WriteLine(total);
            foreach (Item item in items.Values) GC.Free(item);
        }
        Console.WriteLine("live: " + GC.GetLiveObjectCount());

        // Keys the program made: the dictionary keeps them, and gives them back when they are removed.
        Dictionary<string, int> counts = new Dictionary<string, int>();
        for (int i = 0; i < 6; i++) counts.Add("key" + i, i);
        Console.WriteLine(counts.Count + " " + counts["key4"] + " live: " + GC.GetLiveObjectCount());
        string storedKey;
        int storedValue;
        Console.WriteLine(counts.Remove("key4", out storedKey, out storedValue) + " " + storedKey + " " + storedValue);
        GC.Free(storedKey);
        Console.WriteLine(counts.Remove("key4", out storedKey, out storedValue) + " " + (storedKey == null));

        // A key the dictionary has already is not taken: the program keeps it and frees it.
        string again = "key" + 1;
        if (!counts.TryAdd(again, 100)) GC.Free(again);
        Console.WriteLine(counts["key1"]);
        foreach (string key in counts.Keys) GC.Free(key);
        counts.Dispose();
        Console.WriteLine("live: " + GC.GetLiveObjectCount());

        // Structs and enums as keys, a tuple as a value.
        Dictionary<Point, (int, int)> points = new Dictionary<Point, (int, int)>();
        points.Add(new Point(1, 2), (3, 4));
        points[new Point(5, 6)] = (7, 8);
        (int a, int b) = points[new Point(5, 6)];
        Console.WriteLine(a + " " + b + " " + points.ContainsKey(new Point(2, 1)));
        points.Dispose();

        Dictionary<Color, string> names = new Dictionary<Color, string>(8);
        names[Color.Red] = "red";
        names[Color.Blue] = "blue";
        Console.WriteLine(names[Color.Blue] + " " + (names.GetValueOrDefault(Color.Green) == null) + " " + names.Count);
        names.Dispose();

        Console.WriteLine("live at end: " + GC.GetLiveObjectCount());
    }
}

using System;
using System.Collections.Generic;

// Dictionary<TKey, TValue>: keys that are numbers, strings, enums, structs, tuples and classes;
// adding, replacing, reading, removing; foreach over the pairs, the keys and the values. A key
// type is hashed and compared the way EqualityComparer<T>.Default says: a struct by the
// "bool Equals(T other)" and the GetHashCode() it declares, a class by Equals(object) and
// GetHashCode(). The pairs come in the order they were added as long as nothing was removed;
// after a removal the program asks for nothing about the order.
public enum Color
{
    Red,
    Green = 5,
    Blue = 9
}

public struct Point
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

    public override string ToString() { return "(" + X + ", " + Y + ")"; }
}

// A key that is one object: two of them with the same name are two keys.
public sealed class Named
{
    public readonly string Name;

    public Named(string name)
    {
        Name = name;
    }
}

// A key that is what it holds: two of them with the same text are one key.
public sealed class Word
{
    public readonly string Text;

    public Word(string text)
    {
        Text = text;
    }

    public override bool Equals(object other)
    {
        Word word = other as Word;
        return word != null && word.Text == Text;
    }

    public override int GetHashCode() { return Text.Length; }
}

public static class Program
{
    private static int Sum(IEnumerable<int> items)
    {
        int total = 0;
        foreach (int item in items) total += item;
        return total;
    }

    private static string Join<T>(IEnumerable<T> items)
    {
        string text = "";
        foreach (T item in items) text += "[" + item.ToString() + "]";
        return text;
    }

    private static string Pairs(Dictionary<string, int> items)
    {
        string text = "";
        foreach (KeyValuePair<string, int> pair in items) text += pair.Key + "=" + pair.Value + ";";
        return text;
    }

    private static int Total<TPairs>(TPairs pairs) where TPairs : IEnumerable<KeyValuePair<int, int>>
    {
        int total = 0;
        foreach (KeyValuePair<int, int> pair in pairs) total += pair.Key * pair.Value;
        return total;
    }

    private static void Numbers()
    {
        Console.WriteLine("Numbers:");
        Dictionary<int, int> squares = new Dictionary<int, int>();
        Console.WriteLine("  " + squares.Count + " " + squares.ContainsKey(0) + " " + Sum(squares.Keys));
        for (int i = 1; i <= 10; i++) squares.Add(i, i * i);
        squares[11] = 121;
        squares[3] = -9;
        Console.WriteLine("  " + squares.Count + " " + squares[1] + " " + squares[3] + " " + squares[11] + " " + squares.ContainsKey(7) + " " + squares.ContainsKey(12));

        int value;
        bool found = squares.TryGetValue(5, out value);
        Console.WriteLine("  " + found + " " + value);
        found = squares.TryGetValue(50, out value);
        Console.WriteLine("  " + found + " " + value);
        Console.WriteLine("  " + squares.TryAdd(12, 144) + " " + squares.TryAdd(12, 0) + " " + squares[12] + " " + squares.ContainsValue(144) + " " + squares.ContainsValue(145));

        Console.WriteLine("  " + Join(squares.Keys));
        Console.WriteLine("  " + Join(squares.Values));
        Console.WriteLine("  " + Sum(squares.Keys) + " " + Sum(squares.Values) + " " + squares.Keys.Count + " " + squares.Values.Count + " " + Total(squares));

        int total = 0;
        foreach (KeyValuePair<int, int> pair in squares)
        {
            if (pair.Key == 4) continue;
            if (pair.Key > 8) break;
            total += pair.Value;
        }
        foreach (var pair in squares) total += pair.Key;
        Console.WriteLine("  " + total);

        int removed;
        Console.WriteLine("  " + squares.Remove(4) + " " + squares.Remove(4) + " " + squares.Remove(9, out removed) + " " + removed + " " + squares.Remove(9, out removed) + " " + removed);
        Console.WriteLine("  " + squares.Count + " " + squares.ContainsKey(4) + " " + squares.ContainsKey(9) + " " + Sum(squares.Keys) + " " + Sum(squares.Values));
        squares.Add(9, 81);
        squares.Add(40, 1600);
        squares[41] = 1681;
        Console.WriteLine("  " + squares.Count + " " + squares[9] + " " + squares[40] + " " + Sum(squares.Keys) + " " + Sum(squares.Values));

        int[] keys = new int[squares.Count + 1];
        squares.Keys.CopyTo(keys, 1);
        int[] values = new int[squares.Count];
        squares.Values.CopyTo(values, 0);
        Console.WriteLine("  " + keys[0] + " " + Sum(keys) + " " + Sum(values));

        // Negative keys, zero, and keys that share their low bits.
        Dictionary<int, string> wide = new Dictionary<int, string>();
        wide[0] = "zero";
        wide[-1] = "minus one";
        wide[int.MinValue] = "least";
        wide[int.MaxValue] = "most";
        for (int i = 1; i <= 64; i++) wide[i * 65536] = "k" + i;
        Console.WriteLine("  " + wide.Count + " " + wide[0] + " " + wide[-1] + " " + wide[int.MinValue] + " " + wide[int.MaxValue] + " " + wide[65536] + " " + wide[64 * 65536] + " " + wide.ContainsKey(65 * 65536));

        squares.Clear();
        Console.WriteLine("  " + squares.Count + " " + squares.ContainsKey(1) + " " + Sum(squares.Values) + " " + Join(squares.Keys));
        squares.Add(7, 49);
        Console.WriteLine("  " + squares.Count + " " + squares[7]);
    }

    private static void Growth()
    {
        Console.WriteLine("Growth:");
        Dictionary<int, int> many = new Dictionary<int, int>(16);
        for (int i = 0; i < 20000; i++) many.Add(i * 7, i);
        long total = 0;
        foreach (KeyValuePair<int, int> pair in many) total += pair.Key + pair.Value;
        Console.WriteLine("  " + many.Count + " " + total + " " + many[7 * 19999] + " " + many.ContainsKey(1) + " " + many.ContainsKey(14));

        // Every other key goes, and others take the room.
        for (int i = 0; i < 20000; i += 2) many.Remove(i * 7);
        Console.WriteLine("  " + many.Count + " " + many.ContainsKey(0) + " " + many.ContainsKey(7) + " " + many[7 * 19999]);
        for (int i = 0; i < 5000; i++) many[-i - 1] = i;
        total = 0;
        foreach (int key in many.Keys) total += key;
        foreach (int value in many.Values) total += value;
        Console.WriteLine("  " + many.Count + " " + total + " " + many[-5000] + " " + many[-1]);
        for (int i = 0; i < 20000; i++) many.Remove(i * 7);
        for (int i = 0; i < 5000; i++) many.Remove(-i - 1);
        Console.WriteLine("  " + many.Count + " " + Sum(many.Keys));
        many[3] = 4;
        Console.WriteLine("  " + many.Count + " " + many[3]);

        Dictionary<long, long> wide = new Dictionary<long, long>();
        wide[5000000000L] = 1;
        wide[-5000000000L] = 2;
        wide[5] = 3;
        wide[5 + 4294967296L] = 4;
        long sum = 0;
        foreach (long key in wide.Keys) sum += key;
        Console.WriteLine("  " + wide.Count + " " + sum + " " + wide[5000000000L] + " " + wide[-5000000000L] + " " + wide[5] + " " + wide[4294967301L] + " " + wide.ContainsKey(4294967296L));

        Dictionary<double, string> reals = new Dictionary<double, string>();
        reals[0.5] = "half";
        reals[1.25] = "five quarters";
        reals[-2] = "minus two";
        Console.WriteLine("  " + reals.Count + " " + reals[0.5] + " " + reals[1.25] + " " + reals[-2.0] + " " + reals.ContainsKey(0.25));
    }

    private static void Strings()
    {
        Console.WriteLine("Strings:");
        Dictionary<string, int> ages = new Dictionary<string, int>();
        ages.Add("Ann", 31);
        ages.Add("Bob", 27);
        ages["Cy"] = 44;
        ages["ann"] = 1;
        ages[""] = -1;
        string name = "Bo";
        name += "b";
        Console.WriteLine("  " + ages.Count + " " + ages["Ann"] + " " + ages[name] + " " + ages["ann"] + " " + ages[""] + " " + ages.ContainsKey("Bob") + " " + ages.ContainsKey("bob") + " " + ages.ContainsKey("Bo"));
        Console.WriteLine("  " + Pairs(ages));
        ages[name] += 1;
        ages["Cy"]++;
        Console.WriteLine("  " + ages["Bob"] + " " + ages["Cy"] + " " + ages.Remove("ann") + " " + ages.Remove("ann") + " " + ages.Remove("") + " " + ages.Count);

        // Counting words: the value of a key that is not there yet starts at zero.
        string[] words = new string[] { "the", "cat", "and", "the", "dog", "and", "the", "bird" };
        Dictionary<string, int> counts = new Dictionary<string, int>();
        foreach (string word in words)
        {
            int count;
            counts.TryGetValue(word, out count);
            counts[word] = count + 1;
        }
        Console.WriteLine("  " + counts.Count + " " + Pairs(counts));

        Dictionary<string, string> texts = new Dictionary<string, string>();
        texts["a"] = "A";
        texts["b"] = null;
        string text;
        Console.WriteLine("  " + texts.TryGetValue("a", out text) + " " + text + " " + texts.TryGetValue("b", out text) + " " + (text == null) + " " + texts.TryGetValue("c", out text) + " " + (text == null)
            + " " + texts.ContainsValue(null) + " " + texts.ContainsValue("A") + " " + texts.ContainsValue("B"));

        // Many keys, some of them long.
        Dictionary<string, int> many = new Dictionary<string, int>();
        string longKey = "";
        for (int i = 0; i < 2000; i++)
        {
            many["key" + i] = i;
            if (i < 40) longKey += "x";
            many[longKey + i] = -i;
        }
        int sum = 0;
        for (int i = 0; i < 2000; i++) sum += many["key" + i];
        Console.WriteLine("  " + many.Count + " " + sum + " " + many["key1999"] + " " + many["x0"] + " " + many[longKey + 1999] + " " + many.ContainsKey("key2000") + " " + many.ContainsKey("KEY1"));

        Dictionary<char, int> letters = new Dictionary<char, int>();
        string hello = "hello world";
        for (int i = 0; i < hello.Length; i++)
        {
            char letter = hello[i];
            int count;
            letters.TryGetValue(letter, out count);
            letters[letter] = count + 1;
        }
        Console.WriteLine("  " + letters.Count + " " + letters['l'] + " " + letters['o'] + " " + letters[' '] + " " + letters.ContainsKey('z') + " " + Join(letters.Keys));

        Dictionary<bool, string> flags = new Dictionary<bool, string>();
        flags[true] = "yes";
        flags[false] = "no";
        Console.WriteLine("  " + flags.Count + " " + flags[true] + " " + flags[false]);
    }

    private static void Values()
    {
        Console.WriteLine("Values:");
        Dictionary<Color, string> names = new Dictionary<Color, string>();
        names[Color.Red] = "red";
        names[Color.Blue] = "blue";
        Console.WriteLine("  " + names.Count + " " + names[Color.Red] + " " + names[Color.Blue] + " " + names.ContainsKey(Color.Green) + " " + names.ContainsKey((Color)9));
        foreach (KeyValuePair<Color, string> pair in names) Console.WriteLine("  " + (int)pair.Key + "=" + pair.Value);

        // A struct as the key: two values with the same fields are one key.
        Dictionary<Point, string> places = new Dictionary<Point, string>();
        places.Add(new Point(1, 2), "a");
        places.Add(new Point(2, 1), "b");
        places[new Point(1, 2)] = "c";
        Point key = new Point(0, 33);
        places[key] = "d";
        key.X = 7;
        Console.WriteLine("  " + places.Count + " " + places[new Point(1, 2)] + " " + places[new Point(2, 1)] + " " + places[new Point(0, 33)] + " " + places.ContainsKey(key) + " " + places.ContainsKey(new Point(1, 3)));
        Console.WriteLine("  " + Join(places.Keys) + " " + places.Remove(new Point(2, 1)) + " " + places.Remove(new Point(2, 1)) + " " + places.Count);

        // A struct as the value: the dictionary holds its own copy.
        Dictionary<string, Point> points = new Dictionary<string, Point>();
        Point kept = new Point(5, 6);
        points["kept"] = kept;
        kept.X = 50;
        Point read = points["kept"];
        read.Y = 60;
        Point tried;
        bool found = points.TryGetValue("kept", out tried);
        Point missing;
        bool none = points.TryGetValue("none", out missing);
        Console.WriteLine("  " + points["kept"].ToString() + " " + kept.ToString() + " " + read.ToString() + " " + found + " " + tried.ToString() + " " + none + " " + missing.ToString());
        foreach (KeyValuePair<string, Point> pair in points)
        {
            Point copy = pair.Value;
            copy.X = 0;
            Console.WriteLine("  " + pair.Key + " " + pair.Value.X + " " + copy.X + " " + points["kept"].X);
        }

        // Tuples as keys and as values.
        Dictionary<(int x, int y), (string name, int size)> cells = new Dictionary<(int x, int y), (string name, int size)>();
        cells[(0, 0)] = ("origin", 1);
        cells[(3, -4)] = ("far", 5);
        cells[(0, 0)] = ("start", 2);
        Console.WriteLine("  " + cells.Count + " " + cells[(0, 0)].name + " " + cells[(3, -4)].size + " " + cells.ContainsKey((-4, 3)));
        foreach (var pair in cells) Console.WriteLine("  " + pair.Key.x + "," + pair.Key.y + " " + pair.Value.name + " " + pair.Value.size);

        Dictionary<int, long> wide = new Dictionary<int, long>();
        wide[1] = 5000000000L;
        wide[2] = -1;
        wide[1] += 5;
        long sum = 0;
        foreach (long value in wide.Values) sum += value;
        Console.WriteLine("  " + wide[1] + " " + sum + " " + wide.ContainsValue(-1) + " " + wide.ContainsValue(5000000000L));

        Dictionary<int, int?> maybe = new Dictionary<int, int?>();
        maybe[1] = 4;
        maybe[2] = null;
        int? got;
        Console.WriteLine("  " + maybe[1].Value + " " + (maybe[2] == null) + " " + maybe.TryGetValue(3, out got) + " " + (got == null));
    }

    private static void References()
    {
        Console.WriteLine("References:");
        Named first = new Named("first");
        Named second = new Named("second");
        Dictionary<Named, int> ranks = new Dictionary<Named, int>();
        ranks[first] = 1;
        ranks[second] = 2;
        ranks[first] = 10;
        Console.WriteLine("  " + ranks.Count + " " + ranks[first] + " " + ranks[second] + " " + ranks.ContainsKey(new Named("first")));
        foreach (Named named in ranks.Keys) Console.WriteLine("  " + named.Name);
        Console.WriteLine("  " + ranks.Remove(new Named("second")) + " " + ranks.Remove(second) + " " + ranks.Count);

        Dictionary<Word, int> lengths = new Dictionary<Word, int>();
        lengths[new Word("one")] = 1;
        lengths[new Word("two")] = 2;
        lengths[new Word("three")] = 3;
        lengths[new Word("one")] = 100;
        Console.WriteLine("  " + lengths.Count + " " + lengths[new Word("one")] + " " + lengths[new Word("two")] + " " + lengths[new Word("three")] + " " + lengths.ContainsKey(new Word("six")) + " " + lengths.Remove(new Word("two")) + " " + lengths.Count);

        // Dictionaries that hold collections, and a dictionary made from another.
        Dictionary<string, List<int>> groups = new Dictionary<string, List<int>>();
        for (int i = 0; i < 10; i++)
        {
            string group = i % 3 == 0 ? "threes" : i % 2 == 0 ? "evens" : "odds";
            List<int> list;
            if (!groups.TryGetValue(group, out list))
            {
                list = new List<int>();
                groups.Add(group, list);
            }
            list.Add(i);
        }
        foreach (KeyValuePair<string, List<int>> pair in groups) Console.WriteLine("  " + pair.Key + " " + pair.Value.Count + " " + Join(pair.Value));

        Dictionary<string, Dictionary<string, int>> nested = new Dictionary<string, Dictionary<string, int>>();
        nested["a"] = new Dictionary<string, int>();
        nested["a"]["x"] = 1;
        nested["a"]["y"] = 2;
        nested["b"] = new Dictionary<string, int>(nested["a"]);
        nested["b"]["x"] = 10;
        Console.WriteLine("  " + nested["a"]["x"] + " " + nested["b"]["x"] + " " + nested["b"]["y"] + " " + nested["b"].Count + " " + Pairs(nested["b"]));

        Dictionary<string, object> things = new Dictionary<string, object>();
        things["text"] = "abc";
        things["first"] = first;
        things["none"] = null;
        Console.WriteLine("  " + things.Count + " " + (things["text"] as string) + " " + ((Named)things["first"]).Name + " " + (things["none"] == null) + " " + things.ContainsValue(first) + " " + things.ContainsValue(second));
    }

    // Clearing is allowed while a foreach runs, and ends the loop.
    private static void Changes()
    {
        Console.WriteLine("Changes:");
        Dictionary<int, string> items = new Dictionary<int, string>();
        for (int i = 0; i < 12; i++) items[i] = "v" + i;
        int seen = 0;
        foreach (int key in items.Keys)
        {
            seen++;
            items.Clear();
        }
        Console.WriteLine("  " + seen + " " + items.Count);

        // Loops inside each other over one dictionary, each with its own enumerator.
        for (int i = 0; i < 4; i++) items[i] = "w" + i;
        int pairs = 0;
        foreach (int a in items.Keys)
        {
            foreach (KeyValuePair<int, string> b in items)
            {
                if (a < b.Key) pairs++;
            }
        }
        Console.WriteLine("  " + pairs + " " + Join(items.Values));

        Dictionary<int, int> sized = new Dictionary<int, int>(100);
        for (int i = 0; i < 300; i++) sized[i] = i;
        for (int i = 0; i < 290; i++) sized.Remove(i);
        sized.TrimExcess();
        Console.WriteLine("  " + sized.Count + " " + Sum(sized.Keys) + " " + sized[295] + " " + (sized.EnsureCapacity(50) >= 50) + " " + sized.Count + " " + sized[299]);
    }

    public static void Main()
    {
        Numbers();
        Growth();
        Strings();
        Values();
        References();
        Changes();
    }
}

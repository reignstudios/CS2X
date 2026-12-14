using System;
using System.Collections.Generic;

// HashSet<T>: items that are numbers, strings, enums, structs, tuples and classes; adding,
// asking, removing; foreach over the items; and the set operations, each with another set, a
// list, an array and the keys of a dictionary. An item type is hashed and compared the way
// EqualityComparer<T>.Default says: a struct by the "bool Equals(T other)" and the GetHashCode()
// it declares, a class by Equals(object) and GetHashCode(). The items come in the order they
// were added as long as nothing was removed; after a removal the program asks for nothing about
// the order.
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

// An item that is one object: two of them with the same name are two items.
public sealed class Named
{
    public readonly string Name;

    public Named(string name)
    {
        Name = name;
    }
}

// An item that is what it holds: two of them with the same text are one item.
public sealed class Word
{
    public readonly string Text;
    public readonly int Number;

    public Word(string text, int number)
    {
        Text = text;
        Number = number;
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

    // The items of a set of numbers from the least to the greatest, whatever order the set has them in.
    private static string Sorted(HashSet<int> items)
    {
        int[] sorted = new int[items.Count];
        items.CopyTo(sorted);
        for (int i = 1; i < sorted.Length; i++)
        {
            int item = sorted[i];
            int j = i - 1;
            while (j >= 0 && sorted[j] > item)
            {
                sorted[j + 1] = sorted[j];
                j--;
            }
            sorted[j + 1] = item;
        }
        string text = "";
        for (int i = 0; i < sorted.Length; i++) text += (i > 0 ? "," : "") + sorted[i];
        return "{" + text + "}";
    }

    private static HashSet<int> Of(int[] items)
    {
        return new HashSet<int>(items);
    }

    private static bool IsOdd(int number) { return number % 2 != 0; }

    private static bool IsShort(string text) { return text.Length < 4; }

    private static void Numbers()
    {
        Console.WriteLine("Numbers:");
        HashSet<int> numbers = new HashSet<int>();
        Console.WriteLine("  " + numbers.Count + " " + numbers.Contains(0) + " " + Sum(numbers));
        for (int i = 1; i <= 10; i++) numbers.Add(i * i);
        Console.WriteLine("  " + numbers.Add(200) + " " + numbers.Add(200) + " " + numbers.Add(4) + " " + numbers.Count + " " + numbers.Contains(49) + " " + numbers.Contains(50));
        Console.WriteLine("  " + Join(numbers) + " " + Sum(numbers));

        int total = 0;
        foreach (int number in numbers)
        {
            if (number == 16) continue;
            if (number > 60) break;
            total += number;
        }
        Console.WriteLine("  " + total);

        Console.WriteLine("  " + numbers.Remove(49) + " " + numbers.Remove(49) + " " + numbers.Count + " " + numbers.Contains(49) + " " + Sorted(numbers));
        numbers.Add(49);
        numbers.Add(-49);
        Console.WriteLine("  " + numbers.Count + " " + Sum(numbers) + " " + Sorted(numbers));
        Console.WriteLine("  " + numbers.RemoveWhere(IsOdd) + " " + numbers.RemoveWhere(IsOdd) + " " + Sorted(numbers));

        int actual;
        Console.WriteLine("  " + numbers.TryGetValue(64, out actual) + " " + actual + " " + numbers.TryGetValue(65, out actual) + " " + actual);

        int[] copy = new int[numbers.Count + 2];
        numbers.CopyTo(copy, 1);
        Console.WriteLine("  " + copy[0] + " " + copy[copy.Length - 1] + " " + Sum(copy));

        // Negative items, zero, and items that share their low bits.
        HashSet<int> wide = new HashSet<int>();
        wide.Add(0);
        wide.Add(-1);
        wide.Add(int.MinValue);
        wide.Add(int.MaxValue);
        for (int i = 1; i <= 64; i++) wide.Add(i * 65536);
        Console.WriteLine("  " + wide.Count + " " + wide.Contains(0) + " " + wide.Contains(-1) + " " + wide.Contains(int.MinValue) + " " + wide.Contains(int.MaxValue) + " " + wide.Contains(64 * 65536) + " " + wide.Contains(65 * 65536) + " " + wide.Contains(1));

        numbers.Clear();
        Console.WriteLine("  " + numbers.Count + " " + numbers.Contains(4) + " " + Sum(numbers) + " " + Join(numbers));
        numbers.Add(7);
        Console.WriteLine("  " + numbers.Count + " " + Join(numbers));
    }

    private static void Growth()
    {
        Console.WriteLine("Growth:");
        HashSet<int> many = new HashSet<int>(16);
        for (int i = 0; i < 20000; i++) many.Add(i * 7);
        for (int i = 0; i < 20000; i += 3) many.Add(i * 7);
        long total = 0;
        foreach (int item in many) total += item;
        Console.WriteLine("  " + many.Count + " " + total + " " + many.Contains(7 * 19999) + " " + many.Contains(1));

        // Every other item goes, and others take the room.
        for (int i = 0; i < 20000; i += 2) many.Remove(i * 7);
        Console.WriteLine("  " + many.Count + " " + many.Contains(0) + " " + many.Contains(7));
        for (int i = 0; i < 5000; i++) many.Add(-i - 1);
        total = 0;
        foreach (int item in many) total += item;
        Console.WriteLine("  " + many.Count + " " + total + " " + many.Contains(-5000) + " " + many.Contains(-5001));
        for (int i = 0; i < 20000; i++) many.Remove(i * 7);
        for (int i = 0; i < 5000; i++) many.Remove(-i - 1);
        Console.WriteLine("  " + many.Count + " " + Sum(many));
        many.Add(3);
        many.TrimExcess();
        Console.WriteLine("  " + many.Count + " " + Join(many) + " " + (many.EnsureCapacity(100) >= 100) + " " + many.Contains(3));

        HashSet<long> wide = new HashSet<long>();
        wide.Add(5000000000L);
        wide.Add(-5000000000L);
        wide.Add(5);
        wide.Add(5 + 4294967296L);
        wide.Add(5);
        long sum = 0;
        foreach (long item in wide) sum += item;
        Console.WriteLine("  " + wide.Count + " " + sum + " " + wide.Contains(5000000000L) + " " + wide.Contains(4294967301L) + " " + wide.Contains(4294967296L));

        HashSet<double> reals = new HashSet<double>();
        reals.Add(0.5);
        reals.Add(1.25);
        reals.Add(0.5);
        Console.WriteLine("  " + reals.Count + " " + reals.Contains(1.25) + " " + reals.Contains(0.25));
    }

    private static void References()
    {
        Console.WriteLine("References:");
        HashSet<string> names = new HashSet<string>();
        names.Add("one");
        names.Add("three");
        names.Add("two");
        names.Add("");
        string three = "thr";
        three += "ee";
        Console.WriteLine("  " + names.Add(three) + " " + names.Add("One") + " " + names.Count + " " + names.Contains(three) + " " + names.Contains("") + " " + names.Contains("four") + " " + names.Contains("ONE"));
        Console.WriteLine("  " + Join(names));
        Console.WriteLine("  " + names.RemoveWhere(IsShort) + " " + names.Count + " " + names.Contains("three") + " " + names.Contains("one") + " " + names.Remove("three") + " " + names.Count);

        // The items of a text, each once.
        string[] words = new string[] { "the", "cat", "and", "the", "dog", "and", "the", "bird" };
        HashSet<string> distinct = new HashSet<string>(words);
        Console.WriteLine("  " + distinct.Count + " " + Join(distinct));

        Named first = new Named("first");
        Named second = new Named("second");
        HashSet<Named> items = new HashSet<Named>();
        Console.WriteLine("  " + items.Add(first) + " " + items.Add(second) + " " + items.Add(first) + " " + items.Add(new Named("first")) + " " + items.Count + " " + items.Contains(second) + " " + items.Contains(new Named("second")));
        foreach (Named item in items) Console.WriteLine("  " + item.Name);
        Console.WriteLine("  " + items.Remove(new Named("second")) + " " + items.Remove(second) + " " + items.Count);

        HashSet<Word> texts = new HashSet<Word>();
        Word one = new Word("one", 1);
        texts.Add(one);
        texts.Add(new Word("two", 2));
        texts.Add(new Word("three", 3));
        Word found;
        bool has = texts.TryGetValue(new Word("one", 100), out found);
        Word none;
        bool hasNone = texts.TryGetValue(new Word("seven", 7), out none);
        Console.WriteLine("  " + texts.Add(new Word("one", 100)) + " " + texts.Count + " " + texts.Contains(new Word("two", 0)) + " " + texts.Contains(new Word("six", 6)) + " " + has + " " + found.Number + " " + (found == one) + " " + hasNone + " " + (none == null));

        HashSet<List<int>> lists = new HashSet<List<int>>();
        List<int> list = new List<int>();
        lists.Add(list);
        list.Add(1);
        Console.WriteLine("  " + lists.Contains(list) + " " + lists.Contains(new List<int>()) + " " + lists.Add(list) + " " + lists.Count);
    }

    private static void Values()
    {
        Console.WriteLine("Values:");
        HashSet<Color> colors = new HashSet<Color>();
        colors.Add(Color.Red);
        colors.Add(Color.Blue);
        colors.Add(Color.Red);
        Console.WriteLine("  " + colors.Count + " " + colors.Contains(Color.Red) + " " + colors.Contains(Color.Green) + " " + colors.Contains((Color)9));
        foreach (Color color in colors) Console.WriteLine("  " + (int)color);

        // A struct as the item: two values with the same fields are one item.
        HashSet<Point> points = new HashSet<Point>();
        Point kept = new Point(1, 2);
        Console.WriteLine("  " + points.Add(kept) + " " + points.Add(new Point(2, 1)) + " " + points.Add(new Point(1, 2)) + " " + points.Add(new Point(0, 33)) + " " + points.Count);
        kept.X = 9;
        Console.WriteLine("  " + points.Contains(kept) + " " + points.Contains(new Point(1, 2)) + " " + points.Contains(new Point(0, 33)) + " " + points.Contains(new Point(33, 0)) + " " + Join(points));
        foreach (Point point in points)
        {
            Point copy = point;
            copy.Y = 0;
            Console.WriteLine("  " + point.X + "," + point.Y + " " + copy.Y);
        }
        Console.WriteLine("  " + points.Remove(new Point(2, 1)) + " " + points.Remove(new Point(2, 1)) + " " + points.Count);

        HashSet<(int x, string name)> pairs = new HashSet<(int x, string name)>();
        pairs.Add((1, "one"));
        pairs.Add((2, "two"));
        Console.WriteLine("  " + pairs.Add((1, "one")) + " " + pairs.Add((1, "uno")) + " " + pairs.Count + " " + pairs.Contains((2, "two")) + " " + pairs.Contains((2, "one")));
        foreach (var (x, name) in pairs) Console.WriteLine("  " + x + "=" + name);

        HashSet<char> letters = new HashSet<char>();
        string hello = "hello world";
        for (int i = 0; i < hello.Length; i++) letters.Add(hello[i]);
        HashSet<bool> flags = new HashSet<bool>();
        flags.Add(true);
        flags.Add(true);
        Console.WriteLine("  " + letters.Count + " " + Join(letters) + " " + letters.Contains('w') + " " + letters.Contains('z') + " " + flags.Count + " " + flags.Contains(false));
    }

    private static void Operations()
    {
        Console.WriteLine("Operations:");
        HashSet<int> low = Of(new int[] { 1, 2, 3, 4, 5 });
        HashSet<int> high = Of(new int[] { 4, 5, 6, 7 });

        HashSet<int> set = new HashSet<int>(low);
        set.UnionWith(high);
        Console.WriteLine("  union " + Sorted(set) + " " + Sorted(low) + " " + Sorted(high));

        set = new HashSet<int>(low);
        set.IntersectWith(high);
        Console.WriteLine("  intersect " + Sorted(set));

        set = new HashSet<int>(low);
        set.ExceptWith(high);
        Console.WriteLine("  except " + Sorted(set));

        set = new HashSet<int>(low);
        set.SymmetricExceptWith(high);
        Console.WriteLine("  symmetric except " + Sorted(set));

        // With an array that has items more than once, a list, and the keys of a dictionary.
        int[] array = new int[] { 5, 9, 5, 1, 9 };
        List<int> list = new List<int>();
        list.Add(2);
        list.Add(2);
        list.Add(8);
        Dictionary<int, string> named = new Dictionary<int, string>();
        named[3] = "three";
        named[10] = "ten";

        set = new HashSet<int>(low);
        set.UnionWith(array);
        set.UnionWith(list);
        set.UnionWith(named.Keys);
        Console.WriteLine("  union " + Sorted(set));

        set = new HashSet<int>(low);
        set.IntersectWith(array);
        Console.WriteLine("  intersect " + Sorted(set));
        set = new HashSet<int>(low);
        set.IntersectWith(list);
        Console.WriteLine("  intersect " + Sorted(set));

        set = new HashSet<int>(low);
        set.ExceptWith(array);
        set.ExceptWith(list);
        set.ExceptWith(named.Keys);
        Console.WriteLine("  except " + Sorted(set));

        set = new HashSet<int>(low);
        set.SymmetricExceptWith(array);
        Console.WriteLine("  symmetric except " + Sorted(set));
        set.SymmetricExceptWith(list);
        Console.WriteLine("  symmetric except " + Sorted(set));

        // A set with itself, and with nothing.
        set = new HashSet<int>(low);
        set.UnionWith(set);
        set.IntersectWith(set);
        Console.WriteLine("  itself " + Sorted(set) + " " + set.SetEquals(set) + " " + set.IsSubsetOf(set) + " " + set.IsProperSubsetOf(set) + " " + set.IsSupersetOf(set) + " " + set.IsProperSupersetOf(set) + " " + set.Overlaps(set));
        set.SymmetricExceptWith(set);
        Console.WriteLine("  itself " + Sorted(set) + " " + set.Count);
        HashSet<int> empty = new HashSet<int>();
        set = new HashSet<int>(low);
        set.UnionWith(empty);
        set.ExceptWith(empty);
        set.SymmetricExceptWith(empty);
        Console.WriteLine("  nothing " + Sorted(set));
        set.IntersectWith(empty);
        Console.WriteLine("  nothing " + Sorted(set) + " " + set.Count);

        HashSet<int> small = Of(new int[] { 2, 3 });
        Console.WriteLine("  subset " + small.IsSubsetOf(low) + " " + low.IsSubsetOf(small) + " " + small.IsSubsetOf(high) + " " + empty.IsSubsetOf(low) + " " + low.IsSubsetOf(empty) + " " + empty.IsSubsetOf(empty)
            + " " + small.IsSubsetOf(new int[] { 3, 3, 2, 2 }) + " " + small.IsSubsetOf(new int[] { 3, 3, 3 }) + " " + small.IsSubsetOf(list));
        Console.WriteLine("  proper subset " + small.IsProperSubsetOf(low) + " " + low.IsProperSubsetOf(low) + " " + empty.IsProperSubsetOf(low) + " " + empty.IsProperSubsetOf(empty)
            + " " + small.IsProperSubsetOf(new int[] { 3, 2, 2 }) + " " + small.IsProperSubsetOf(new int[] { 3, 2, 2, 1 }));
        Console.WriteLine("  superset " + low.IsSupersetOf(small) + " " + small.IsSupersetOf(low) + " " + low.IsSupersetOf(empty) + " " + empty.IsSupersetOf(low) + " " + empty.IsSupersetOf(empty)
            + " " + low.IsSupersetOf(new int[] { 1, 1, 5 }) + " " + low.IsSupersetOf(array));
        Console.WriteLine("  proper superset " + low.IsProperSupersetOf(small) + " " + low.IsProperSupersetOf(low) + " " + low.IsProperSupersetOf(empty) + " " + empty.IsProperSupersetOf(empty)
            + " " + small.IsProperSupersetOf(new int[] { 3, 3 }) + " " + small.IsProperSupersetOf(new int[] { 3, 2, 3 }));
        Console.WriteLine("  overlaps " + low.Overlaps(high) + " " + small.Overlaps(high) + " " + low.Overlaps(empty) + " " + empty.Overlaps(empty) + " " + small.Overlaps(array) + " " + small.Overlaps(list));
        Console.WriteLine("  equals " + low.SetEquals(Of(new int[] { 5, 4, 3, 2, 1 })) + " " + low.SetEquals(high) + " " + low.SetEquals(small) + " " + small.SetEquals(low) + " " + empty.SetEquals(empty)
            + " " + small.SetEquals(new int[] { 3, 2, 3, 2 }) + " " + small.SetEquals(new int[] { 3, 3 }) + " " + small.SetEquals(new int[] { 3, 2, 1 }));

        // Sets of strings and of structs.
        HashSet<string> fruit = new HashSet<string>(new string[] { "apple", "pear", "plum" });
        HashSet<string> stone = new HashSet<string>(new string[] { "plum", "cherry" });
        fruit.IntersectWith(stone);
        stone.ExceptWith(fruit);
        Console.WriteLine("  " + Join(fruit) + " " + Join(stone) + " " + fruit.Overlaps(stone) + " " + fruit.IsSubsetOf(new string[] { "plum", "fig" }));

        HashSet<Point> corners = new HashSet<Point>(new Point[] { new Point(0, 0), new Point(0, 1), new Point(1, 0), new Point(1, 1) });
        HashSet<Point> diagonal = new HashSet<Point>(new Point[] { new Point(0, 0), new Point(1, 1), new Point(2, 2) });
        Console.WriteLine("  " + corners.Overlaps(diagonal) + " " + corners.IsSupersetOf(diagonal) + " " + diagonal.Remove(new Point(2, 2)) + " " + corners.IsProperSupersetOf(diagonal) + " " + diagonal.IsProperSubsetOf(corners));
        corners.ExceptWith(diagonal);
        Console.WriteLine("  " + corners.Count + " " + corners.Contains(new Point(0, 1)) + " " + corners.Contains(new Point(1, 0)) + " " + corners.Contains(new Point(1, 1)));
    }

    private static void Changes()
    {
        Console.WriteLine("Changes:");
        HashSet<int> items = new HashSet<int>();
        for (int i = 0; i < 12; i++) items.Add(i);
        // Clearing is allowed while a foreach runs, and ends the loop.
        int seen = 0;
        foreach (int item in items)
        {
            seen++;
            items.Clear();
        }
        Console.WriteLine("  " + seen + " " + items.Count);

        // Loops inside each other over one set, each with its own enumerator.
        for (int i = 0; i < 4; i++) items.Add(i);
        int pairs = 0;
        foreach (int a in items)
        {
            foreach (int b in items)
            {
                if (a < b) pairs++;
            }
        }
        Console.WriteLine("  " + pairs + " " + Join(items));
    }

    public static void Main()
    {
        Numbers();
        Growth();
        References();
        Values();
        Operations();
        Changes();
    }
}

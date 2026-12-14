using System;
using System.Collections.Generic;

// What Dictionary<TKey, TValue> and HashSet<T> do in CS2X and not in .NET (DOCS.md,
// "Dictionaries and sets"). This program is not one .NET can build: it uses the backing storage
// of the two collections, which every target has in its own form.
//   - Nothing is checked by default: reading a key a dictionary does not have gives the default
//     of the value type, and Add of a key it has replaces the value. With --argument-checks both
//     throw, as in .NET (expected.argument-checks.txt).
//   - A dictionary or a set may be removed from while a foreach walks it. The memory layout of
//     the C target (--collections memory) moves its last entry into the place of a removed one,
//     so there the removals are made after the loop.
//   - The backing storage: an array of entries on C, an array for each field of an entry on
//     the other targets.
public struct Cell
{
    public int Row;
    public int Column;

    public Cell(int row, int column)
    {
        Row = row;
        Column = column;
    }

    public bool Equals(Cell other)
    {
        return Row == other.Row && Column == other.Column;
    }

    // Every cell of a row has one hash code: the dictionary tells them apart with Equals.
    public override int GetHashCode()
    {
        return Row;
    }
}

public static class Program
{
    private static void Unchecked()
    {
        Dictionary<string, int> ages = new Dictionary<string, int>();
        ages.Add("ann", 31);
        ages.Add("bob", 27);

        try
        {
            Console.WriteLine("a key it does not have: " + ages["cy"]);
        }
        catch (KeyNotFoundException e)
        {
            Console.WriteLine("a key it does not have: KeyNotFoundException: " + e.Message);
        }

        try
        {
            ages.Add("ann", 32);
            Console.WriteLine("a key it has: " + ages["ann"] + " of " + ages.Count);
        }
        catch (ArgumentException e)
        {
            Console.WriteLine("a key it has: ArgumentException: " + e.Message + " " + ages["ann"] + " of " + ages.Count);
        }

        Dictionary<int, string> names = new Dictionary<int, string>();
        names.Add(1, "one");
        try
        {
            string missing = names[2];
            Console.WriteLine("a text it does not have: " + (missing == null ? "null" : missing));
        }
        catch (KeyNotFoundException e)
        {
            Console.WriteLine("a text it does not have: KeyNotFoundException: " + e.Message);
        }

        Dictionary<Cell, Cell> cells = new Dictionary<Cell, Cell>();
        cells.Add(new Cell(1, 1), new Cell(2, 2));
        try
        {
            Cell none = cells[new Cell(1, 2)];
            Console.WriteLine("a struct it does not have: " + none.Row + "," + none.Column);
        }
        catch (KeyNotFoundException e)
        {
            Console.WriteLine("a struct it does not have: KeyNotFoundException: " + e.Message);
        }

        // What never throws, with the checks or without them.
        int age;
        Console.WriteLine("asked for: " + ages.TryGetValue("cy", out age) + " " + age + " " + ages.GetValueOrDefault("cy") + " " + ages.GetValueOrDefault("cy", -1) + " " + ages.TryAdd("ann", 40) + " " + ages["ann"]);
        ages["ann"] = 33;
        Console.WriteLine("set: " + ages["ann"] + " of " + ages.Count + " " + ages.Remove("cy") + " " + ages.Remove("bob") + " " + ages.Count);
    }

    private static void RemovedWhileWalked()
    {
        Dictionary<int, string> numbers = new Dictionary<int, string>();
        for (int i = 1; i <= 8; i++) numbers.Add(i, "n" + i);
        string walked = "";
#if CS2X_COLLECTIONS_MEMORY
        List<int> even = new List<int>();
        foreach (KeyValuePair<int, string> pair in numbers)
        {
            walked += pair.Value + " ";
            if (pair.Key % 2 == 0) even.Add(pair.Key);
        }
        foreach (int key in even) numbers.Remove(key);
#else
        foreach (KeyValuePair<int, string> pair in numbers)
        {
            walked += pair.Value + " ";
            if (pair.Key % 2 == 0) numbers.Remove(pair.Key);
        }
#endif
        Console.WriteLine("dictionary removed from while walked: " + walked + "of " + numbers.Count);
        walked = "";
        foreach (int key in numbers.Keys) walked += key + " ";
        Console.WriteLine("left: " + walked);

        // An entry that was removed is the next one used: the new key is where the last removed one was.
        numbers.Add(10, "n10");
        walked = "";
        foreach (string value in numbers.Values) walked += value + " ";
        Console.WriteLine("with one more: " + walked + "of " + numbers.Count);

        HashSet<string> words = new HashSet<string>();
        words.Add("one");
        words.Add("two");
        words.Add("three");
        words.Add("four");
        walked = "";
#if CS2X_COLLECTIONS_MEMORY
        List<string> short3 = new List<string>();
        foreach (string word in words)
        {
            walked += word + " ";
            if (word.Length == 3) short3.Add(word);
        }
        foreach (string word in short3) words.Remove(word);
#else
        foreach (string word in words)
        {
            walked += word + " ";
            if (word.Length == 3) words.Remove(word);
        }
#endif
        Console.WriteLine("set removed from while walked: " + walked + "of " + words.Count);

        // Clear during a foreach ends the loop, in every layout.
        walked = "";
        foreach (string word in words)
        {
            walked += word + " ";
            words.Clear();
        }
        Console.WriteLine("set cleared while walked: " + walked + "of " + words.Count);
    }

    private static void BackingStorage()
    {
        Dictionary<int, int> squares = new Dictionary<int, int>();
        for (int i = 1; i <= 6; i++) squares.Add(i, i * i);
        squares.Remove(2);
        squares.Remove(5);

        int used = squares.GetBackingCount();
        int keys = 0;
        int values = 0;
        int inUse = 0;
#if CS2X_JS || CS2X_JAVA || CS2X_PYTHON || CS2X_BRIGHTSCRIPT
        // An array for each field of an entry. An entry whose "next" is below -1 is free.
        int[] backingKeys = squares.GetBackingKeys();
        int[] backingValues = squares.GetBackingValues();
        int[] next = squares.GetBackingNext();
        for (int i = 0; i < used; i++)
        {
            if (next[i] < -1) continue;
            inUse++;
            keys += backingKeys[i];
            values += backingValues[i];
            backingValues[i] = -backingValues[i];
        }
        Console.WriteLine("the arrays are the dictionary's own: " + (backingKeys == squares.GetBackingKeys()) + " " + (backingValues == squares.GetBackingValues()));
#else
        // An array of entries. In the speed layout an entry whose "next" is below -1 is free;
        // the memory layout has no free entries.
        Dictionary<int, int>.Entry[] entries = squares.GetBackingArray();
        for (int i = 0; i < used; i++)
        {
            if (entries[i].next < -1) continue;
            inUse++;
            keys += entries[i].key;
            values += entries[i].value;
            entries[i].value = -entries[i].value;
        }
        Console.WriteLine("the arrays are the dictionary's own: " + (entries == squares.GetBackingArray()) + " " + (entries == squares.GetBackingArray()));
#endif
        Console.WriteLine("entries in use: " + inUse + " of " + squares.Count + ", keys " + keys + ", values " + values);
        Console.WriteLine("free entries among them: " + (used - inUse));
        // A value written into the backing storage is the value of the dictionary.
        Console.WriteLine("written through: " + squares[1] + " " + squares[3] + " " + squares[4] + " " + squares[6]);

        HashSet<int> odd = new HashSet<int>();
        for (int i = 1; i <= 9; i += 2) odd.Add(i);
        odd.Remove(3);
        int sum = 0;
        inUse = 0;
        used = odd.GetBackingCount();
#if CS2X_JS || CS2X_JAVA || CS2X_PYTHON || CS2X_BRIGHTSCRIPT
        int[] items = odd.GetBackingArray();
        int[] itemNext = odd.GetBackingNext();
        for (int i = 0; i < used; i++)
        {
            if (itemNext[i] < -1) continue;
            inUse++;
            sum += items[i];
        }
#else
        HashSet<int>.Entry[] itemEntries = odd.GetBackingArray();
        for (int i = 0; i < used; i++)
        {
            if (itemEntries[i].next < -1) continue;
            inUse++;
            sum += itemEntries[i].value;
        }
#endif
        Console.WriteLine("items in use: " + inUse + " of " + odd.Count + ", sum " + sum);
    }

    private static void Keys()
    {
        // Keys with one hash code are told apart by Equals(T).
        Dictionary<Cell, string> cells = new Dictionary<Cell, string>();
        for (int row = 0; row < 3; row++)
        {
            for (int column = 0; column < 40; column++) cells[new Cell(row, column)] = row + ":" + column;
        }
        Console.WriteLine("cells: " + cells.Count + " " + cells[new Cell(1, 39)] + " " + cells.ContainsKey(new Cell(3, 0)) + " " + cells.Remove(new Cell(2, 20)) + " " + cells.Remove(new Cell(2, 20)) + " " + cells.Count);

        // null is a key like any other for a class.
        Dictionary<object, int> things = new Dictionary<object, int>();
        object thing = new object();
        things[thing] = 1;
        things[null] = 2;
        things[null] = 3;
        Console.WriteLine("a null key: " + things.Count + " " + things[null] + " " + things.ContainsKey(null) + " " + things.Remove(null) + " " + things.ContainsKey(null) + " " + things[thing]);

        HashSet<object> seen = new HashSet<object>();
        Console.WriteLine("a null item: " + seen.Add(null) + " " + seen.Add(null) + " " + seen.Add(thing) + " " + seen.Contains(null) + " " + seen.Remove(null) + " " + seen.Count);

#if !CS2X_BRIGHTSCRIPT
        // And for a string, where null and "" are two keys. Not on BrightScript: a string is the
        // key of an associative array there, which has no key that is invalid.
        Dictionary<string, int> texts = new Dictionary<string, int>();
        texts[null] = 1;
        texts[""] = 2;
        texts[null] += 10;
        HashSet<string> words = new HashSet<string>();
        Console.WriteLine("a null text: " + texts.Count + " " + texts[null] + " " + texts[""] + " " + texts.Remove(null) + " " + texts.ContainsKey(null) + " " + texts.Count
            + " " + words.Add(null) + " " + words.Add(null) + " " + words.Add("") + " " + words.Contains(null) + " " + words.Count);
#endif
    }

    public static void Main()
    {
        Unchecked();
        RemovedWhileWalked();
        BackingStorage();
        Keys();
    }
}

using System;

// What the Micro runtime refuses, next to what it allows. A line that must be an error ends with
// "// expect: <id>"; every other line must compile. MicroTests reads the expectations.

class Item
{
    public int Value;
    public Item Other;
    public Item() { }
    public Item(Item other) { Other = other; }
}

class Text
{
    public string Value;

    [CS2X.ReturnsNew]
    public static Text operator +(Text left, Text right)
    {
        Text result = new Text();
        return result;
    }
}

class Numbers
{
    public int[] Items = new int[4];
    public Item First = new Item();
    public static Item Shared = new Item();

    public NumbersEnumerator GetEnumerator() { return null; }
}

class NumbersEnumerator
{
    public int Current { get; private set; }
    public bool MoveNext() { return false; }
}

struct Counted
{
    public int[] Items;
    public CountedEnumerator GetEnumerator() { return new CountedEnumerator(); }
}

struct CountedEnumerator
{
    public int Current { get; private set; }
    public bool MoveNext() { return false; }
}

delegate void Callback();

static class Ownership
{
    static void Take(Item item) { }
    static void Take(string text) { }
    static void Take(int[] items) { }
    static void Call(Callback callback) { }
    static void Many(params int[] values) { }
    static void Work() { }

    [CS2X.ReturnsNew]
    static Item Make()
    {
        return new Item();
    }

    [CS2X.ReturnsNew]
    static Item MakeLater()
    {
        Item item = new Item();
        item.Value = 1;
        return item;
    }

    static Item Existing(Item item)
    {
        return item;
    }

    static Item Unmarked()
    {
        return new Item(); // expect: CS2X1060
    }

    static Item UnmarkedCall()
    {
        return Make(); // expect: CS2X1060
    }

    static Item UnmarkedArrow() => new Item(); // expect: CS2X1060

    static void Objects(bool flag, Item given)
    {
        Item stored = new Item();
        Item later;
        later = new Item();
        Item made = Make();
        Item chosen = flag ? new Item() : given;
        Item fallback = given ?? new Item();
        given ??= new Item();
        Item[] items = new Item[] { new Item(), Make() };
        Item initialized = new Item { Other = new Item() };
        items[0] = new Item();
        stored.Other = Make();
        Item same = Existing(stored);

        new Item(); // expect: CS2X1059
        Make(); // expect: CS2X1059
        Take(new Item()); // expect: CS2X1059
        Take(Make()); // expect: CS2X1059
        Take(new int[3]); // expect: CS2X1059
        Take(new[] { 1, 2 }); // expect: CS2X1059
        Item nested = new Item(new Item()); // expect: CS2X1059
        int value = new Item().Value; // expect: CS2X1059
        int length = Make().Value; // expect: CS2X1059
        Take(flag ? new Item() : given); // expect: CS2X1059
        if (Make() == null) { } // expect: CS2X1059

        Point point = new Point(1, 2);
        TakePoint(new Point(3, 4));
    }

    struct Point
    {
        public int X, Y;
        public Point(int x, int y) { X = x; Y = y; }
    }

    static void TakePoint(Point point) { }

    static void Strings(string a, string b, int number, char letter)
    {
        string joined = a + b;
        string constant = "a" + "b";
        string withNull = a + null;
        joined += b;
        string text = number.ToString();
        string copy = String.Copy(a);
        Take("literal");
        Take("a" + "b");

        Take(a + b); // expect: CS2X1059
        string three = a + b + a; // expect: CS2X1059
        Take(number.ToString()); // expect: CS2X1059
        Take(a.Substring(1)); // expect: CS2X1059
        int length = a.ToUpper().Length; // expect: CS2X1059
        string numbered = a + number; // expect: CS2X1061
        string lettered = letter + a; // expect: CS2X1061
        joined += number; // expect: CS2X1061
        joined += number.ToString(); // expect: CS2X1059
        string interpolated = $"{a} and {b}"; // expect: CS2X1062
        string plain = $"no holes";
    }

    static void Operators(Text a, Text b)
    {
        Text sum = a + b;
        Text three = a + b + a; // expect: CS2X1059
    }

    static void Delegates()
    {
        Callback callback = Work;
        Callback created = new Callback(Work);
        callback();
        Call(callback);

        Call(Work); // expect: CS2X1059
        Call(new Callback(Work)); // expect: CS2X1059
    }

    static void Params()
    {
        int[] values = new int[] { 1, 2, 3 };
        Many(values);

        Many(1, 2, 3); // expect: CS2X1063
        Many(); // expect: CS2X1063
    }

    static void LocalFunctions(int outer)
    {
        int local = 2;

        static int Plain(int value) { return value + 1; }
        int Unshared(int value) { return value * 2; }
        int Shared(int value) { return value + local; } // expect: CS2X1064
        int Parameter() { return outer; } // expect: CS2X1064

        Plain(1);
        Unshared(1);
        Shared(1);
        Parameter();
    }

    static void Exceptions()
    {
        try
        {
            throw new InvalidOperationException("thrown");
        }
        catch (InvalidOperationException e)
        {
            GC.Free(e);
        }

        try
        {
            Work();
        }
        catch // expect: CS2X1065
        {
        }

        try
        {
            Work();
        }
        catch (Exception) // expect: CS2X1065
        {
        }

        try
        {
            Work();
        }
        finally
        {
            Work();
        }
    }

    static void Loops(Numbers numbers, Counted counted, int[] array, string text)
    {
        foreach (int item in array) { }
        foreach (char c in text) { }
        foreach (int item in counted) { }
        foreach (int item in numbers) { } // expect: CS2X1066
    }

    static void Main()
    {
    }
}

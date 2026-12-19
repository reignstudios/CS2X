using System;

// Objects an expression makes and gives to no one: the compiler frees each of them once the
// expression has been evaluated. The program frees what it stores, and nothing is left at the end.

class Item
{
    public int Value;
    public string Name;

    public Item(int value)
    {
        Value = value;
    }

    public Item(int value, [CS2X.Keeps] string name)
    {
        Value = value;
        Name = name;
    }

    public int Twice() { return Value * 2; }

    public override string ToString()
    {
        string number = Value.ToString();
        string text = "Item " + number;
        GC.Free(number);
        return text;
    }
}

class Box
{
    public Item Kept;

    public void Keep([CS2X.Keeps] Item item)
    {
        Kept = item;
    }
}

delegate int Change(int value);

static class Program
{
    static int Length(string text) { return text.Length; }
    static bool IsLong(string text) { return text.Length > 3; }
    static int ValueOf(Item item) { return item.Value; }
    static int Apply(Change change, int value) { return change(value); }
    static int Double(int value) { return value * 2; }
    static int Mix(string first, string second) { return first.Length * 10 + second.Length; }

    static int Sum(params int[] values)
    {
        int sum = 0;
        for (int i = 0; i < values.Length; i++) sum += values[i];
        return sum;
    }

    static int Total(Item[] items)
    {
        int total = 0;
        for (int i = 0; i < items.Length; i++) total += items[i].Value;
        return total;
    }

    [CS2X.ReturnsNew]
    static string Repeat(string text, int count)
    {
        string result = String.Copy("");
        for (int i = 0; i < count; i++)
        {
            string longer = result + text;
            GC.Free(result);
            result = longer;
        }
        return result;
    }

    [CS2X.ReturnsNew]
    static string MakeOrNull(bool make)
    {
        if (make) return String.Copy("made");
        return null;
    }

    static int LengthOfJoin(string a, string b)
    {
        return Length(a + b);
    }

    [CS2X.ReturnsNew]
    static string Three(string a, string b, string c)
    {
        return a + b + c;
    }

    static void Fail(int number)
    {
        throw new InvalidOperationException("failed at " + number);
    }

    static void Main()
    {
        string a = String.Copy("ab");
        string b = String.Copy("cde");
        Item item = new Item(7);
        int live = GC.GetLiveObjectCount();

        // Strings that are joined: the string in the middle is the compiler's.
        string three = a + b + a;
        Console.WriteLine(three);
        GC.Free(three);
        Console.WriteLine(a + "-" + b);
        Console.WriteLine(Length(a + b));
        Console.WriteLine(LengthOfJoin(a, b));
        string made = Three(a, "+", b);
        Console.WriteLine(made);
        GC.Free(made);

        // A value that is joined to a string, and an interpolated string.
        int number = 42;
        bool flag = true;
        char letter = 'x';
        Console.WriteLine("number " + number);
        Console.WriteLine(number + " and " + flag + " and " + letter);
        Console.WriteLine("item: " + item);
        Console.WriteLine($"{a} has {a.Length} characters, {item}");
        string stored = $"{number}/{number + 1}";
        Console.WriteLine(stored);
        GC.Free(stored);
        Console.WriteLine("left after strings: " + (GC.GetLiveObjectCount() - live));

        // A new object as an argument and as a receiver is lent for the expression.
        Console.WriteLine(ValueOf(new Item(3)));
        Console.WriteLine(new Item(5).Twice());
        Console.WriteLine(new Item(6).ToString().Length);
        Console.WriteLine(Length(Repeat("xy", 3)));
        Console.WriteLine(Length(item.ToString()));
        Repeat("unused", 2);
        new Item(1);

        // A parameter that keeps what it is given.
        Box box = new Box();
        box.Keep(new Item(9));
        Console.WriteLine(box.Kept.Value);
        GC.Free(box.Kept);
        GC.Free(box);
        Item named = new Item(4, a + b);
        Console.WriteLine(named.Name);
        GC.Free(named.Name);
        GC.Free(named);

        // Arrays, the array of a params parameter, and delegates.
        Console.WriteLine(Sum(1, 2, 3));
        Console.WriteLine(Sum());
        Console.WriteLine(Sum(new int[] { 4, 5 }));
        Console.WriteLine(Total(new Item[] { new Item(1), new Item(2), new Item(3) }));
        Console.WriteLine(Apply(Double, 21));
        Console.WriteLine(Apply(new Change(Double), 4));
        Console.WriteLine("left after objects: " + (GC.GetLiveObjectCount() - live));

        // What is not always made.
        for (int round = 0; round < 2; round++)
        {
            bool on = round == 0;
            int chosen = on ? Length(a + b) : -1;
            bool both = on && IsLong(a + b);
            bool either = on || IsLong(a + a + a);
            Console.WriteLine(chosen + " " + both + " " + either);
        }

        // Conditions and loops.
        int rounds = 0;
        while (Length(Repeat("z", rounds)) < 3) rounds++;
        Console.WriteLine(rounds);
        int steps = 0;
        for (int i = 0; Length(a + b) > i; i += Length(Repeat("q", 2))) steps++;
        Console.WriteLine(steps);
        if (Length(a + b) == 5 && IsLong(b + b)) Console.WriteLine("both");
        do { rounds--; } while (IsLong(Repeat("w", rounds)));
        Console.WriteLine(rounds);

        // Arguments written in another order than the parameters.
        Console.WriteLine(Mix(second: a + b, first: Repeat("k", 2)));

        // Null tests.
        string fallback = MakeOrNull(false) ?? "none";
        Console.WriteLine(fallback);
        string found = MakeOrNull(true) ?? "none";
        Console.WriteLine(found);
        GC.Free(found);
        Console.WriteLine(MakeOrNull(true)?.Length ?? -1);
        Console.WriteLine(MakeOrNull(false)?.Length ?? -1);

        // An exception keeps its message, and a literal may be freed like any string.
        try
        {
            Fail(3);
        }
        catch (InvalidOperationException e)
        {
            Console.WriteLine(e.Message);
            GC.Free(e.Message);
            GC.Free(e);
        }
        try
        {
            throw new ArgumentException("a literal");
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            GC.Free(e.Message);
            GC.Free(e);
        }
        string literal = "static text";
        GC.Free(literal);
        GC.Free("another");
        Console.WriteLine(literal);

        GC.Free(item);
        GC.Free(a);
        GC.Free(b);
        Console.WriteLine("live at end: " + GC.GetLiveObjectCount());
    }
}

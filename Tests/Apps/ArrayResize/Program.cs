using System;

// Array.Resize. CS2X resizes the array through the garbage collector (C), or the way the target
// language resizes one, and the array stays the same object where that is possible; .NET always
// makes a new one. So this program only uses the variable it passed to Array.Resize afterwards,
// which is what both do the same.
public struct Point
{
    public int X;
    public int Y;

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }
}

public struct Named
{
    public string Name;
    public long Number;
}

public class Node
{
    public int Value;
    public Node Next;

    public Node(int value, Node next)
    {
        Value = value;
        Next = next;
    }
}

public class Holder
{
    public int[] Items = new int[0];
    public static string[] Names;

    public void Add(int item)
    {
        Array.Resize(ref Items, Items.Length + 1);
        Items[Items.Length - 1] = item;
    }
}

public static class Program
{
    private static string Text(int[] values)
    {
        string text = "[";
        for (int i = 0; i < values.Length; i++) text += (i > 0 ? " " : "") + values[i];
        return text + "]";
    }

    private static string Text(long[] values)
    {
        string text = "[";
        for (int i = 0; i < values.Length; i++) text += (i > 0 ? " " : "") + values[i];
        return text + "]";
    }

    private static string Text(string[] values)
    {
        string text = "[";
        for (int i = 0; i < values.Length; i++) text += (i > 0 ? " " : "") + (values[i] == null ? "null" : values[i]);
        return text + "]";
    }

    private static string Text(Point[] values)
    {
        string text = "[";
        for (int i = 0; i < values.Length; i++) text += (i > 0 ? " " : "") + values[i].X + "," + values[i].Y;
        return text + "]";
    }

    private static void Basics()
    {
        Console.WriteLine("-- grow and shrink");
        int[] numbers = { 1, 2, 3 };
        Array.Resize(ref numbers, 5);
        Console.WriteLine(numbers.Length + " " + Text(numbers));
        numbers[3] = 4;
        numbers[4] = 5;
        Array.Resize(ref numbers, 2);
        Console.WriteLine(numbers.Length + " " + Text(numbers));
        Array.Resize(ref numbers, 4);
        Console.WriteLine(numbers.Length + " " + Text(numbers));
        Array.Resize(ref numbers, 4);
        Console.WriteLine(numbers.Length + " " + Text(numbers));
        Array.Resize(ref numbers, 0);
        Console.WriteLine(numbers.Length + " " + Text(numbers));
        Array.Resize(ref numbers, 3);
        Console.WriteLine(numbers.Length + " " + Text(numbers));

        int[] none = null;
        Array.Resize(ref none, 2);
        Console.WriteLine(none.Length + " " + Text(none));
        int[] empty = new int[0];
        Array.Resize(ref empty, 1);
        empty[0] = 7;
        Console.WriteLine(empty.Length + " " + Text(empty));
    }

    private static void ElementTypes()
    {
        Console.WriteLine("-- element types");
        long[] wide = { 0x100000000L, -1L, long.MinValue };
        Array.Resize(ref wide, 5);
        wide[4] = long.MaxValue;
        Console.WriteLine(Text(wide));
        Array.Resize(ref wide, 2);
        Console.WriteLine(Text(wide));

        ulong[] unsigned = { ulong.MaxValue };
        Array.Resize(ref unsigned, 3);
        Console.WriteLine(unsigned[0] + " " + unsigned[1] + " " + unsigned[2]);

        byte[] bytes = { 250, 251 };
        Array.Resize(ref bytes, 4);
        bytes[3] = 255;
        Console.WriteLine(bytes[0] + " " + bytes[1] + " " + bytes[2] + " " + bytes[3]);

        char[] letters = { 'a', 'b', 'c', 'd' };
        Array.Resize(ref letters, 2);
        Console.WriteLine(letters.Length + " " + letters[0] + letters[1]);
        Array.Resize(ref letters, 3);
        Console.WriteLine((int)letters[2] + " " + letters.Length);

        bool[] flags = { true };
        Array.Resize(ref flags, 3);
        Console.WriteLine(flags[0] + " " + flags[1] + " " + flags[2]);

        double[] reals = { 1.5, 2.5 };
        Array.Resize(ref reals, 3);
        Console.WriteLine(reals[0] + " " + reals[1] + " " + reals[2]);

        float[] singles = { 0.5f };
        Array.Resize(ref singles, 2);
        Console.WriteLine(singles[0] + " " + singles[1]);

        short[] shorts = { -3, 3 };
        Array.Resize(ref shorts, 1);
        Console.WriteLine(shorts[0] + " " + shorts.Length);

        string[] words = { "one", "two" };
        Array.Resize(ref words, 4);
        Console.WriteLine(Text(words));
        words[3] = "four";
        Array.Resize(ref words, 5);
        Console.WriteLine(Text(words));
        Array.Resize(ref words, 1);
        Console.WriteLine(Text(words));

        Point[] points = { new Point(1, 2), new Point(3, 4) };
        Array.Resize(ref points, 4);
        Console.WriteLine(Text(points));
        points[2].X = 5;
        points[3] = new Point(7, 8);
        Console.WriteLine(Text(points));
        Array.Resize(ref points, 3);
        Console.WriteLine(Text(points));
        Point kept = points[0];
        points[0].X = 100;
        Console.WriteLine(kept.X + " " + points[0].X);

        Named[] named = new Named[1];
        named[0].Name = "first";
        named[0].Number = 1L << 40;
        Array.Resize(ref named, 3);
        named[2].Name = "third";
        Console.WriteLine(named[0].Name + " " + named[0].Number + " " + (named[1].Name == null) + " " + named[1].Number + " " + named[2].Name);

        int[][] rows = { new[] { 1 }, new[] { 2, 3 } };
        Array.Resize(ref rows, 3);
        rows[2] = new[] { 4, 5, 6 };
        Console.WriteLine(Text(rows[0]) + Text(rows[1]) + Text(rows[2]));
    }

    private static void Places()
    {
        Console.WriteLine("-- where the array is");
        Holder holder = new Holder();
        for (int i = 0; i < 6; i++) holder.Add(i * i);
        Console.WriteLine(Text(holder.Items));

        Holder.Names = new string[1];
        Holder.Names[0] = "static";
        Array.Resize(ref Holder.Names, 2);
        Holder.Names[1] = "field";
        Console.WriteLine(Text(Holder.Names));

        int[][] table = new int[2][];
        table[1] = new[] { 9 };
        Array.Resize(ref table[1], 3);
        Array.Resize(ref table[0], 1);
        Console.WriteLine(Text(table[0]) + Text(table[1]));
    }

    // One element at a time: through the sizes of small objects, of whole blocks of memory and
    // beyond, with other allocations in between so that the array cannot always grow where it is.
    private static void Appends()
    {
        Console.WriteLine("-- many appends");
        int[] numbers = new int[0];
        string[] words = new string[0];
        Node chain = null;
        long sum = 0;
        for (int i = 0; i < 20000; i++)
        {
            Array.Resize(ref numbers, numbers.Length + 1);
            numbers[i] = i * 3;
            if (i % 7 == 0)
            {
                Array.Resize(ref words, words.Length + 1);
                words[words.Length - 1] = "w" + i;
                chain = new Node(i, i % 1000 == 0 ? null : chain);
            }
        }
        bool same = true;
        for (int i = 0; i < numbers.Length; i++)
        {
            sum += numbers[i];
            if (numbers[i] != i * 3) same = false;
        }
        Console.WriteLine(numbers.Length + " " + sum + " " + same);
        bool sameWords = true;
        for (int i = 0; i < words.Length; i++)
        {
            if (words[i] != "w" + (i * 7)) sameWords = false;
        }
        Console.WriteLine(words.Length + " " + sameWords + " " + words[words.Length - 1] + " " + chain.Value);

        // Down again, in steps, and up once more: what is cut off is gone, what is new is zero.
        while (numbers.Length > 0)
        {
            Array.Resize(ref numbers, numbers.Length / 2);
            GC.Collect();
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] != i * 3) same = false;
            }
        }
        Array.Resize(ref numbers, 3000);
        long zero = 0;
        for (int i = 0; i < numbers.Length; i++) zero += numbers[i];
        Console.WriteLine(numbers.Length + " " + zero + " " + same);
    }

    // Large arrays, with a collection between the steps: the references in them keep their objects.
    private static void Large()
    {
        Console.WriteLine("-- large arrays");
        Node[] nodes = new Node[10];
        for (int i = 0; i < nodes.Length; i++) nodes[i] = new Node(i, null);
        int[] sizes = { 600, 100000, 5000, 5001, 300000, 40, 2000, 1 };
        for (int step = 0; step < sizes.Length; step++)
        {
            int before = nodes.Length;
            Array.Resize(ref nodes, sizes[step]);
            for (int i = before; i < nodes.Length; i++) nodes[i] = new Node(i, nodes[i - 1]);
            GC.Collect();
            long total = 0;
            bool empty = true;
            for (int i = 0; i < nodes.Length; i++)
            {
                if (nodes[i] == null) empty = false;
                else total += nodes[i].Value;
            }
            Console.WriteLine(nodes.Length + " " + total + " " + empty);
        }

        double[] reals = new double[1];
        reals[0] = 0.5;
        Array.Resize(ref reals, 200000);
        reals[199999] = 1.5;
        Array.Resize(ref reals, 400000);
        double all = 0;
        for (int i = 0; i < reals.Length; i++) all += reals[i];
        Console.WriteLine(reals.Length + " " + all);
    }

    public static void Main()
    {
        Basics();
        ElementTypes();
        Places();
        Appends();
        Large();
    }
}

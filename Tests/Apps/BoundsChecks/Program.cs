using System;

// Bounds checks (cs2x --bounds-checks): an index outside an array or a string raises
// IndexOutOfRangeException and leaves the program in a usable state. This program indexes out of
// range on purpose, so it is only ever built with bounds checks (see required-options.txt).
public static class Program
{
    private struct Point
    {
        public int X;
        public int Y;

        public void Move(int by)
        {
            X += by;
        }
    }

    private sealed class Table
    {
        private readonly int[] cells = new int[4];

        public int this[int index]
        {
            get { return cells[index]; }
            set { cells[index] = value; }
        }

        public int Sum()
        {
            int sum = 0;
            foreach (int cell in cells) sum += cell;
            return sum;
        }
    }

    private static int calls;

    private static int Next()
    {
        calls++;
        return calls;
    }

    private static void Bump(ref int value)
    {
        value++;
    }

    private static string Join(int[] values)
    {
        string text = "";
        for (int i = 0; i < values.Length; i++)
        {
            if (i > 0) text += ",";
            text += values[i];
        }
        return text;
    }

    private static string Read(int[] values, int index)
    {
        try
        {
            return values[index].ToString();
        }
        catch (IndexOutOfRangeException)
        {
            return "IndexOutOfRange";
        }
    }

    private static string Write(int[] values, int index, int value)
    {
        try
        {
            values[index] = value;
            return "stored";
        }
        catch (IndexOutOfRangeException)
        {
            return "IndexOutOfRange";
        }
    }

    private static string CharAt(string text, int index)
    {
        try
        {
            return text[index].ToString();
        }
        catch (IndexOutOfRangeException)
        {
            return "IndexOutOfRange";
        }
    }

    // A negative length of a new array is OverflowException in .NET, and a bounds check in CS2X.
    private static string Create(int length)
    {
        try
        {
            int[] created = new int[length];
            return "created " + created.Length;
        }
        catch (OverflowException)
        {
            return "Overflow";
        }
    }

    private static string Other(int test)
    {
        int[] values = new int[] { 10, 20, 30 };
        int[] empty = new int[0];
        int[][] grid = new int[][] { new int[] { 1, 2 }, new int[] { 3 } };
        Point[] points = new Point[2];
        string[] names = new string[] { "a", "b" };
        var table = new Table();
        int index = 3;
        try
        {
            switch (test)
            {
                case 0: values[index] += 5; break;
                case 1: values[index]++; break;
                case 2: --values[-1]; break;
                case 3: points[2].X = 1; break;
                case 4: points[index].Move(1); break;
                case 5: return grid[1][1].ToString();
                case 6: return grid[2][0].ToString();
                case 7: return empty[0].ToString();
                case 8: Bump(ref values[index]); break;
                case 9: return names[2];
                case 10: table[4] = 1; break;
                case 11: return table[-1].ToString();
                case 12: return values[values.Length].ToString();
                case 13: return values[values[2]].ToString();
                case 14: names[index - 5] = "c"; break;
            }
            return "no exception";
        }
        catch (IndexOutOfRangeException)
        {
            // Nothing was changed by the failed access.
            return "IndexOutOfRange " + Join(values) + " " + points[0].X + points[1].X + " " + table.Sum() + " " + names[0] + names[1];
        }
    }

    public static void Main()
    {
        int[] values = new int[] { 1, 2, 3, 4 };

        // The whole valid range works, and both ends of it are checked.
        Console.WriteLine(Read(values, 0));
        Console.WriteLine(Read(values, 3));
        Console.WriteLine(Read(values, 4));
        Console.WriteLine(Read(values, -1));
        Console.WriteLine(Read(values, int.MaxValue));
        Console.WriteLine(Read(values, int.MinValue));
        Console.WriteLine(Read(new int[0], 0));

        Console.WriteLine(Write(values, 0, 100));
        Console.WriteLine(Write(values, 3, 400));
        Console.WriteLine(Write(values, 4, 500));
        Console.WriteLine(Write(values, -1, 600));
        Console.WriteLine(Write(values, 1000000, 700));
        Console.WriteLine(Join(values));

        Console.WriteLine(CharAt("abc", 0));
        Console.WriteLine(CharAt("abc", 2));
        Console.WriteLine(CharAt("abc", 3));
        Console.WriteLine(CharAt("abc", -1));
        Console.WriteLine(CharAt("", 0));

        Console.WriteLine(Create(2));
        Console.WriteLine(Create(0));
        Console.WriteLine(Create(-1));
        Console.WriteLine(Create(int.MinValue));

        for (int test = 0; test <= 15; test++)
        {
            Console.WriteLine(test + ": " + Other(test));
        }

        // The index is evaluated once, even though it is checked.
        calls = 0;
        Console.WriteLine(Read(new int[] { 7, 8, 9 }, Next()));
        Console.WriteLine(Read(new int[] { 7, 8, 9 }, Next() + Next()));
        Console.WriteLine(calls);

        // An exception that nothing catches ends the program after the output so far.
        Console.WriteLine("last line");
        Console.WriteLine(values[values.Length]);
        Console.WriteLine("not reached");
    }
}

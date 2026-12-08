using System;

// Arrays: creation, initializers, element access, arrays of arrays, arrays of structs and references.
public static class Program
{
    private struct Point
    {
        public int X;
        public int Y;
    }

    private static void Sort(int[] values)
    {
        for (int i = 1; i < values.Length; i++)
        {
            int current = values[i];
            int j = i - 1;
            while (j >= 0 && values[j] > current)
            {
                values[j + 1] = values[j];
                j--;
            }
            values[j + 1] = current;
        }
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

    private static int Sum(params int[] values)
    {
        int sum = 0;
        foreach (int value in values) sum += value;
        return sum;
    }

    private static int[] Primes(int limit)
    {
        bool[] composite = new bool[limit + 1];
        int count = 0;
        for (int i = 2; i <= limit; i++)
        {
            if (composite[i]) continue;
            count++;
            for (int j = i * 2; j <= limit; j += i) composite[j] = true;
        }

        int[] primes = new int[count];
        int next = 0;
        for (int i = 2; i <= limit; i++)
        {
            if (!composite[i]) primes[next++] = i;
        }
        return primes;
    }

    private static int index;

    private static int NextIndex()
    {
        return index++;
    }

    public static void Main()
    {
        int[] values = new int[] { 5, 3, 9, 1, 7 };
        Console.WriteLine(values.Length);
        Sort(values);
        Console.WriteLine(Join(values));

        int[] zeros = new int[4];
        Console.WriteLine(Join(zeros));
        zeros[2] = 8;
        zeros[zeros.Length - 1] = zeros[2] * 2;
        zeros[0]++;
        zeros[1] += 5;
        zeros[1] *= 3;
        Console.WriteLine(Join(zeros));

        Console.WriteLine(Join(Primes(50)));
        Console.WriteLine(Sum());
        Console.WriteLine(Sum(1));
        Console.WriteLine(Sum(1, 2, 3, 4));
        Console.WriteLine(Sum(values));

        string[] words = { "delta", "alpha", "charlie", "bravo" };
        string longest = "";
        foreach (string word in words)
        {
            if (word.Length > longest.Length) longest = word;
        }
        Console.WriteLine(longest);
        string[] empty = new string[2];
        Console.WriteLine(empty[0] == null);

        int[][] triangle = new int[5][];
        for (int row = 0; row < triangle.Length; row++)
        {
            triangle[row] = new int[row + 1];
            triangle[row][0] = 1;
            triangle[row][row] = 1;
            for (int column = 1; column < row; column++)
            {
                triangle[row][column] = triangle[row - 1][column - 1] + triangle[row - 1][column];
            }
        }
        for (int row = 0; row < triangle.Length; row++) Console.WriteLine(Join(triangle[row]));

        Point[] points = new Point[3];
        for (int i = 0; i < points.Length; i++)
        {
            points[i].X = i;
            points[i].Y = i * i;
        }
        points[1].X += 10;
        Point copy = points[2];
        copy.X = 100;
        Console.WriteLine(points[1].X + points[1].Y);
        Console.WriteLine(points[2].X);
        Console.WriteLine(copy.X);

        long[] wide = { 1L << 40, -1, 3 };
        Console.WriteLine(wide[0] + wide[1] + wide[2]);
        double[] reals = { 0.5, 0.25 };
        Console.WriteLine(reals[0] + reals[1]);
        byte[] bytes = { 1, 2, 255 };
        bytes[2]++;
        Console.WriteLine(bytes[0] + bytes[1] + bytes[2]);
        char[] chars = { 'o', 'k' };
        Console.WriteLine(new string(chars, 0, 2));
        bool[] flags = new bool[3];
        flags[1] = true;
        Console.WriteLine(flags[0] || flags[1]);

        int[] source = { 1, 2, 3, 4, 5, 6 };
        int[] target = new int[6];
        Array.Copy(source, 2, target, 0, 4);
        Console.WriteLine(Join(target));
        Array.Copy(source, 0, source, 1, 5);
        Console.WriteLine(Join(source));

        // The index expression is evaluated once, before the right-hand side.
        int[] slots = new int[4];
        index = 0;
        slots[NextIndex()] = NextIndex() + 10;
        slots[NextIndex()] += NextIndex() + 20;
        slots[NextIndex() - 3]++;
        Console.WriteLine(Join(slots));
        Console.WriteLine(index);

        int[] alias = slots;
        alias[0] = 77;
        Console.WriteLine(slots[0]);
        Console.WriteLine(alias == slots);

        object boxedArray = values;
        int[] back = (int[])boxedArray;
        Console.WriteLine(back.Length);
        Console.WriteLine(boxedArray is int[]);
        Console.WriteLine(boxedArray is string[]);

        Array general = words;
        Console.WriteLine(general.Length);
        Console.WriteLine(new int[0].Length);
    }
}

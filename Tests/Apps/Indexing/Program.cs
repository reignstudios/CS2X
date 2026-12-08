using System;

// Indexing: every way an array element or a string character is read or written, always inside
// the valid range. The program must print the same output with and without bounds checks, so the
// tests build it both ways. At the end it indexes a null array once and expects
// NullReferenceException, so it needs null checks (required-options.txt).
public static class Program
{
    private struct Point
    {
        public int X;
        public int Y;

        public void Move(int by)
        {
            X += by;
            Y -= by;
        }

        public int Sum()
        {
            return X + Y;
        }
    }

    private sealed class Stack<T>
    {
        private T[] items = new T[2];
        private int count;

        public int Count { get { return count; } }

        public void Push(T item)
        {
            if (count == items.Length)
            {
                T[] grown = new T[items.Length * 2];
                Array.Copy(items, grown, count);
                items = grown;
            }
            items[count++] = item;
        }

        public T Pop()
        {
            return items[--count];
        }

        public T this[int index]
        {
            get { return items[index]; }
            set { items[index] = value; }
        }
    }

    private sealed class Matrix
    {
        private readonly double[] cells;
        private readonly int columns;

        public Matrix(int rows, int columns)
        {
            this.columns = columns;
            cells = new double[rows * columns];
        }

        public double this[int row, int column]
        {
            get { return cells[row * columns + column]; }
            set { cells[row * columns + column] = value; }
        }
    }

    private static readonly int[] table = new int[] { 3, 1, 4, 1, 5, 9, 2, 6 };
    private static int calls;

    private static int Next()
    {
        return calls++;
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

    private static void Swap(ref int left, ref int right)
    {
        int saved = left;
        left = right;
        right = saved;
    }

    private static void Fill(out int value, int with)
    {
        value = with;
    }

    private static void Sort(int[] values)
    {
        for (int i = 0; i < values.Length - 1; i++)
        {
            for (int j = 0; j < values.Length - 1 - i; j++)
            {
                if (values[j] > values[j + 1]) Swap(ref values[j], ref values[j + 1]);
            }
        }
    }

    private static string Reverse(string text)
    {
        char[] chars = new char[text.Length];
        for (int i = 0; i < text.Length; i++) chars[text.Length - 1 - i] = text[i];
        return new string(chars, 0, chars.Length);
    }

    private static int CountVowels(string text)
    {
        int count = 0;
        foreach (char c in text)
        {
            if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u') count++;
        }
        return count;
    }

    private static int SumWithCleanup(int[] values)
    {
        int sum = 0;
        int index = 0;
        try
        {
            while (index < values.Length)
            {
                sum += values[index];
                index++;
            }
        }
        finally
        {
            values[0] = -values[0];
        }
        return sum + values[0];
    }

    private static Func<int, int> Lookup(int[] values)
    {
        int Read(int index)
        {
            return values[index] * 2;
        }
        return Read;
    }

    public static void Main()
    {
        // Reads and writes, first and last element.
        int[] values = new int[5];
        for (int i = 0; i < values.Length; i++) values[i] = i * i;
        values[0] = 7;
        values[values.Length - 1] = values[0] + values[1];
        Console.WriteLine(Join(values));

        // Compound assignment and increments on elements.
        values[1] += 10;
        values[2] -= 1;
        values[3] *= values[2];
        values[4] <<= 1;
        values[0]++;
        --values[1];
        int before = values[2]++;
        int after = ++values[2];
        Console.WriteLine(Join(values) + " " + before + " " + after);

        // Index expressions with side effects are evaluated once, left to right.
        calls = 0;
        int[] order = new int[4];
        order[Next()] = Next() + 10;
        order[Next()] += Next();
        order[Next() - 1]++;
        int k = 0;
        order[k++] = k;
        order[k] = k++;
        Console.WriteLine(Join(order) + " " + calls + " " + k);

        // Elements passed by reference.
        Swap(ref values[0], ref values[4]);
        Fill(out values[2], 99);
        Sort(values);
        Console.WriteLine(Join(values));

        // Arrays of structs: fields and methods of an element work on the element itself.
        Point[] points = new Point[3];
        points[1].X = 4;
        points[1].Y = 6;
        points[1].Move(2);
        points[2] = points[1];
        points[2].X++;
        Point copy = points[1];
        copy.Move(100);
        Console.WriteLine(points[0].Sum() + " " + points[1].X + "," + points[1].Y + " " + points[2].X + "," + points[2].Y + " " + copy.X);

        // Arrays of arrays.
        int[][] triangle = new int[4][];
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
        triangle[3][1] += triangle[2][1];
        foreach (int[] row in triangle) Console.WriteLine(Join(row));

        // An element used as an index, and a static array.
        Console.WriteLine(table[table[0]] + " " + table[table[table[1]]] + " " + table[table.Length - 1]);

        // Arrays of references.
        string[] words = new string[] { "delta", "alpha", "charlie", "bravo" };
        string longest = words[0];
        foreach (string word in words)
        {
            if (word.Length > longest.Length) longest = word;
        }
        words[3] = words[3] + words[1][0];
        Console.WriteLine(longest + " " + words[3] + " " + words[2][words[2].Length - 1]);

        // Strings.
        string text = "the quick brown fox";
        Console.WriteLine(text[0].ToString() + text[text.Length - 1] + " " + Reverse(text) + " " + CountVowels(text));

        // Indexers of classes, and arrays inside generic classes.
        var stack = new Stack<int>();
        for (int i = 1; i <= 9; i++) stack.Push(i * 3);
        stack[0] = stack[8] + stack[1];
        int popped = stack.Pop() + stack.Pop();
        Console.WriteLine(stack.Count + " " + stack[0] + " " + popped);

        var names = new Stack<string>();
        names.Push("x");
        names.Push("y");
        names.Push("z");
        Console.WriteLine(names.Pop() + names[0] + names[1]);

        var matrix = new Matrix(2, 3);
        for (int row = 0; row < 2; row++)
        {
            for (int column = 0; column < 3; column++) matrix[row, column] = row * 10 + column + 0.5;
        }
        matrix[1, 2] += matrix[0, 0];
        Console.WriteLine(matrix[0, 2] + " " + matrix[1, 0] + " " + matrix[1, 2]);

        // Arrays in try/finally and in local functions.
        int[] numbers = new int[] { 5, 6, 7 };
        Console.WriteLine(SumWithCleanup(numbers) + " " + Join(numbers));
        Func<int, int> lookup = Lookup(numbers);
        Console.WriteLine(lookup(1) + lookup(2));

        // Other element types.
        bool[] flags = new bool[3];
        flags[1] = !flags[0];
        long[] big = new long[2];
        big[1] = 5000000000L;
        big[0] = big[1] / 2;
        byte[] bytes = new byte[] { 250, 5 };
        bytes[0] += bytes[1];
        char[] letters = "cab".ToCharArray();
        letters[0] = (char)(letters[0] + 1);
        Console.WriteLine(flags[0] + " " + flags[1] + " " + big[0] + " " + bytes[0] + " " + letters[0] + letters[1] + letters[2]);

        // A null array is still caught.
        int[] missing = null;
        try
        {
            Console.WriteLine(missing[0]);
        }
        catch (NullReferenceException)
        {
            Console.WriteLine("NullReference");
        }
    }
}

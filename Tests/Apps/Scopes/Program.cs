using System;

// Locals in the blocks the program declared them in: a target that has blocks declares each
// local there, and the others declare it for the function. What every target prints is what
// .NET prints. Blocks inside blocks, the same name in blocks side by side, the header of a
// "for", a declaration without a value, foreach, the sections of a switch, a block the program
// wrote between statements, goto past and after a declaration, try/catch/finally, using,
// a struct local, locals passed with "out", and 64-bit locals.

public struct Pair
{
    public int A;
    public int B;

    public Pair(int a, int b)
    {
        A = a;
        B = b;
    }
}

public sealed class Resource : IDisposable
{
    public static int Disposed;
    public int Size;

    public Resource(int size)
    {
        Size = size;
    }

    public void Dispose()
    {
        Disposed += Size;
    }
}

public static class Program
{
    private static int Sum(int[] items, int limit)
    {
        int total = 0;
        for (int i = 0; i < items.Length; i++)
        {
            int item = items[i];
            if (item > limit)
            {
                int over = item - limit;
                total += over * 2;
            }
            else
            {
                int under = limit - item;
                total -= under;
            }
        }
        while (total > 100)
        {
            int half = total / 2;
            total = half;
        }
        return total;
    }

    private static string Names(int count)
    {
        string text = "";
        for (int i = 0; i < count; i++)
        {
            string name = "n" + i;
            if (i > 0)
            {
                string joined = text + "," + name;
                text = joined;
            }
            else
            {
                text = name;
            }
        }
        {
            int extra = count * 2;
            text += extra;
        }
        return text;
    }

    // The same names in blocks that are side by side.
    private static int Siblings(int count)
    {
        int total = 0;
        for (int i = 0; i < count; i++)
        {
            int step = i * 2;
            total += step;
        }
        for (int i = count; i > 0; i--)
        {
            int step = i + 1;
            total -= step;
        }
        {
            int extra = total * 2;
            total += extra;
        }
        {
            int extra = total - 1;
            total = extra;
        }
        do
        {
            int step = total / 3;
            total -= step + 1;
        }
        while (total > 10);
        return total;
    }

    // Two variables in the header of a loop, and a loop whose variable is declared before it.
    private static int Headers(int[] items)
    {
        int total = 0;
        for (int i = 0, n = items.Length; i < n; i++)
        {
            total += items[i];
        }
        for (int i = items.Length - 1, last = 0; i >= 0; i--)
        {
            total += last;
            last = items[i];
        }
        int k;
        for (k = 0; k < 3; k++)
        {
            total += k;
        }
        return total + k;
    }

    // A declaration without a value.
    private static int Later(int value)
    {
        int result;
        if (value > 0)
        {
            int twice = value * 2;
            result = twice;
        }
        else
        {
            result = -value;
        }
        for (int i = 0; i < 3; i++)
        {
            int kept;
            if (i == 1)
            {
                kept = 100;
            }
            else
            {
                kept = i;
            }
            result += kept;
        }
        return result;
    }

    private static int Each(int[] items)
    {
        int total = 0;
        foreach (int item in items)
        {
            int square = item * item;
            total += square;
        }
        foreach (int item in items)
        {
            total -= item;
        }
        return total;
    }

    private static string Sections(int kind)
    {
        string text;
        switch (kind)
        {
            case 0:
                {
                    int zero = 10;
                    text = "zero" + zero;
                    break;
                }
            case 1:
                int one = 11;
                text = "one" + one;
                break;
            case 2:
                {
                    int two = 12;
                    text = "two" + two;
                }
                break;
            default:
                text = "other";
                break;
        }
        return text;
    }

    private static string WideSections(long kind)
    {
        string text = "";
        switch (kind)
        {
            case -1:
                int minus = 1;
                text += "minus" + minus;
                break;
            case 5000000000:
            case 6000000000:
                int big = 2;
                text += "big" + big;
                break;
            default:
                int other = 3;
                text += "other" + other;
                break;
        }
        return text;
    }

    // A goto past a declaration, and a declaration after a label.
    private static int Jumps(int value)
    {
        int result = 0;
        if (value < 0) goto negative;
        int positive = value * 3;
        result = positive;
        goto done;
    negative:
        int minus = -value;
        result = minus;
    done:
        return result;
    }

    private static int Again(int count)
    {
        int total = 0;
        int round = 0;
    again:
        int square = round * round;
        total += square;
        round++;
        if (round < count) goto again;
        return total;
    }

    private static int Guarded(int[] items, int index)
    {
        int result = 0;
        try
        {
            if (index >= items.Length) throw new Exception("out");
            int value = items[index];
            result = value * 2;
        }
        catch (Exception)
        {
            int fallback = -1;
            result = fallback;
        }
        finally
        {
            int count = items.Length;
            result += count;
        }
        return result;
    }

    private static int Used(int size)
    {
        int total = 0;
        using (Resource a = new Resource(size))
        {
            int twice = a.Size * 2;
            total += twice;
        }
        using (Resource a = new Resource(size + 1))
        {
            int twice = a.Size * 2;
            total += twice;
        }
        return total + Resource.Disposed;
    }

    private static int Structs(int count)
    {
        int total = 0;
        for (int i = 0; i < count; i++)
        {
            Pair pair = new Pair(i, i + 1);
            pair.A += 1;
            Pair copy = pair;
            copy.B += 10;
            total += pair.A + pair.B + copy.B;
        }
        return total;
    }

    private static void Split(int value, out int high, out int low)
    {
        high = value / 10;
        low = value % 10;
    }

    private static int Outs(int count)
    {
        int total = 0;
        for (int i = 0; i < count; i++)
        {
            int high;
            int low;
            Split(i * 37, out high, out low);
            total += high - low;
        }
        return total;
    }

    private static long Wide(int count)
    {
        long total = 0;
        for (int i = 0; i < count; i++)
        {
            long square = (long)i * i;
            long shifted = square << 20;
            total += shifted;
        }
        return total;
    }

    public static int Main()
    {
        int[] items = new int[] { 3, 50, 7, 200, 9 };
        Console.WriteLine(Sum(items, 8));
        Console.WriteLine(Names(3));
        Console.WriteLine(Siblings(6));
        Console.WriteLine(Headers(items));
        Console.WriteLine(Later(4));
        Console.WriteLine(Later(-4));
        Console.WriteLine(Each(items));
        for (int kind = 0; kind < 4; kind++)
        {
            Console.WriteLine(Sections(kind));
        }
        Console.WriteLine(WideSections(-1));
        Console.WriteLine(WideSections(6000000000));
        Console.WriteLine(WideSections(7));
        Console.WriteLine(Jumps(5));
        Console.WriteLine(Jumps(-5));
        Console.WriteLine(Again(4));
        Console.WriteLine(Guarded(items, 1));
        Console.WriteLine(Guarded(items, 9));
        Console.WriteLine(Used(5));
        Console.WriteLine(Structs(4));
        Console.WriteLine(Outs(5));
        Console.WriteLine(Wide(1000));
        return 0;
    }
}

using System;

// What the program wrote is what every target writes: a cast is written as the cast of the
// target, also where the target does not need it, and a conversion C# made is not written
// where the target makes the same one. "x++", "x += y", "x <<= 1", "for (i = 0; ...)", "+x",
// "x = y = z" and "continue" are the statements of the target where it has them.
// WrittenFormTests reads what each emitter writes for this program; every value stays in the
// range of its type.

public enum Color { Red, Green, Blue }

public class Node
{
    public int Count;
    public long Wide;
    public double Real;
    public Node Next;
}

public class Animal
{
    public string Name = "a";
    public virtual int Legs() => 4;
}

public class Bird : Animal
{
    public override int Legs() => 2;
}

public struct Point
{
    public int X;
    public int Y;
}

public static class Program
{
    private const int Limit = 10;

    private static int One(int hash, char c)
    {
        hash = (int)(hash * 31 + c);
        return hash;
    }

    private static int Two(int hash, char c)
    {
        hash = (int)((uint)hash * 31 + (uint)c);
        return hash;
    }

    private static int Three(int hash, char c)
    {
        hash = hash * 31 + c;
        return hash;
    }

    private static long Four(long lhash, char c)
    {
        lhash = (long)(lhash * 31 + c);
        return lhash;
    }

    private static long Five(int a, int b)
    {
        long total;
        total = (long)(a * b);
        return total;
    }

    private static int Chars(string text)
    {
        int digits = 0;
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (c >= '0' && c <= '9') digits = digits * 10 + (c - '0');
            if (c == 'x') digits++;
        }
        return digits;
    }

    private static long Literals(long wide, uint u, double d, float f, byte b)
    {
        long x = 5;
        x = wide + 1;
        x += 2;
        if (wide == 0) x = -1;
        uint v = u + 1;
        double e = d * 2;
        float g = f / 2;
        e = 1;
        int small = b + 1;
        x = x + small + v + (long)e + (long)g;
        return x;
    }

    private static int Statements(int a, int b, Node node)
    {
        int i = 0;
        i++;
        ++i;
        i--;
        i += 2;
        i -= a;
        i <<= 1;
        i = i + 1;
        node.Count++;
        node.Count += b;
        node.Wide += a;
        node.Real += a;
        bool both = a > 0 && b > 0;
        bool not = !(a > b);
        int pick = a > b ? a : b;
        int grouped = (a + b) * (a - b);
        int flat = a + b + i;
        int right = a + (b + i);
        int neg = -a;
        int twice = a * 2;
        int half = a / 2;
        int shifted = a << 3;
        if (a == b) i = 1; else i = 2;
        if (!both) i = 3;
        while (i < Limit) i++;
        do { i--; } while (i > 0);
        for (int k = 0; k < 3; k++) i += k;
        Color color = Color.Green;
        int code = (int)color;
        color = (Color)a;
        long widened = a;
        int back = (int)widened;
        return i + pick + grouped + flat + right + neg + twice + half + shifted + code + back + (not ? 1 : 0) + (int)color;
    }

    private static double Reals(int a, long wide, float f, double d)
    {
        double x = a;
        double y = a + d;
        double z = (double)a / 2;
        float g = a;
        double h = f;
        double k = wide;
        double m = (double)d;
        float n = (float)d;
        int back = (int)d;
        long far = (long)d;
        return x + y + z + g + h + k + m + n + back + far;
    }

    private static long Widths(int a, uint u, short s, byte b, char c, long wide)
    {
        long x = a;
        long y = u;
        long z = a + u;
        int w = s + b;
        int v = c;
        long t = wide + a;
        long r = wide * u;
        bool less = a < u;
        bool same = s == b;
        int q = (int)a;
        long p = (long)a;
        int o = (int)c;
        uint n = (uint)a;
        short m = (short)a;
        byte l = (byte)a;
        Take(a, b, c);
        return x + y + z + w + v + t + r + q + p + o + n + m + l + (less ? 1 : 0) + (same ? 1 : 0);
    }

    private static long Take(long first, int second, int third) => first + second + third;

    private static int Flow(int a, int b)
    {
        int r = 0;
        if (a > b) r = 1;
        else if (a == b) r = 2;
        else r = 3;
        while (true)
        {
            r++;
            if (r > 5) break;
            if (r == 4) continue;
        }
        int x, y;
        x = y = a;
        r += x + y;
        r = -(-r);
        r = +r;
        return r > 0 ? r : -r;
    }

    private static int Objects(Animal animal, string text)
    {
        int r = 0;
        if (animal == null) r = 1;
        if (animal != null && animal.Legs() == 2) r = 2;
        if (animal is Bird) r += 4;
        Bird bird = animal as Bird;
        if (bird != null) r += bird.Legs();
        Animal same = (Animal)animal;
        Animal up = (Animal)bird;
        Bird down = (Bird)animal;
        string s = (string)text;
        Point p = new Point();
        p.X = 3;
        p.Y += 4;
        p.X++;
        int[] items = new int[4];
        items[0] = 1;
        items[1] += 2;
        items[2]++;
        r += items[1] + items[2] + p.X + p.Y + same.Legs() + up.Legs() + down.Legs() + s.Length;
        return r;
    }

    private static double Mixed(int a, float f, double d, uint u, byte b, short s)
    {
        double r = 0;
        r += a;
        r += f;
        r -= u;
        r *= 2;
        r /= 4;
        b += 1;
        b <<= 1;
        s -= 2;
        u += 3;
        u >>= 1;
        u /= 2;
        a /= 2;
        a %= 3;
        a >>= 1;
        a &= 0xFF;
        a |= 1;
        a ^= 2;
        d++;
        ++d;
        u++;
        b++;
        return r + b + s + u + a + d;
    }

    public static int Main()
    {
        string text = "em";
        int hash = 17;
        long lhash = 17;
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            hash = One(hash, c) - Two(hash, c) + Three(hash, c);
            lhash = Four(lhash, c);
        }
        Console.WriteLine(hash);
        Console.WriteLine(lhash);
        Console.WriteLine(Five(text.Length, hash));
        Console.WriteLine(Chars("12x4"));
        Console.WriteLine(Literals(3, 4u, 1.5, 2.5f, 7));
        Console.WriteLine(Statements(5, 3, new Node()));
        Console.WriteLine(Reals(3, 4, 1.5f, 2.25));
        Console.WriteLine(Widths(3, 4u, 5, 6, 'a', 7));
        Console.WriteLine(Flow(1, 2));
        Console.WriteLine(Flow(3, 3));
        Console.WriteLine(Objects(new Bird(), "x"));
        Console.WriteLine(Mixed(7, 1.5f, 2.5, 9u, 3, 4));
        return 0;
    }
}

using System;

// What an operation reads when it is the operand of another one: every target writes it in
// parentheses, as the C# compiler groups it, so no target's own order of operations decides.
// Each line printed is a value that changes when two operations are grouped the other way.

public class Node
{
    public int Count;
    public Node Next;
    public int[] Items = new int[8];
}

public static class Program
{
    private static int Bit(bool value) => value ? 1 : 0;

    private static int Sums(int a, int b, int c)
    {
        Console.WriteLine(a - b - c);
        Console.WriteLine(a - (b - c));
        Console.WriteLine(a * b + c);
        Console.WriteLine(a + b * c);
        Console.WriteLine(a * (b + c));
        Console.WriteLine(a / b % c);
        Console.WriteLine(a / (b % c));
        Console.WriteLine(a % b * c);
        Console.WriteLine(a % (b * c));
        Console.WriteLine(-a * b);
        Console.WriteLine(-(a + b));
        Console.WriteLine(-(-a));
        Console.WriteLine(a + -b);
        Console.WriteLine(a - -b);
        Console.WriteLine(-a / b * c);
        Console.WriteLine(-a / (b * c));
        Console.WriteLine(-a % b - c);
        Console.WriteLine(a / -b + c);
        return a - b * c + a / b;
    }

    private static int Bits(int a, int b, int c)
    {
        Console.WriteLine(a << 2 + b);
        Console.WriteLine((a << 2) + b);
        Console.WriteLine(a & b | c);
        Console.WriteLine(a & (b | c));
        Console.WriteLine(a ^ b & ~c);
        Console.WriteLine((a ^ b) & ~c);
        Console.WriteLine(a | b ^ c);
        Console.WriteLine((a | b) ^ c);
        Console.WriteLine(~a + 1);
        Console.WriteLine(~(a + 1));
        Console.WriteLine(a >> 1 << 2);
        Console.WriteLine(a >> (1 << 2));
        Console.WriteLine(a + b >> 1);
        Console.WriteLine(a + (b >> 1));
        Console.WriteLine(a & b + c);
        Console.WriteLine((a & b) + c);
        return a << 1 | b & c ^ a;
    }

    private static int Tests(int a, int b, int c, bool f, bool g)
    {
        Console.WriteLine(Bit(f && g || !f));
        Console.WriteLine(Bit(f || g && !f));
        Console.WriteLine(Bit((f || g) && !f));
        Console.WriteLine(Bit(!(f && g)));
        Console.WriteLine(Bit(!f && g));
        Console.WriteLine(Bit(a < b == b < c));
        Console.WriteLine(Bit(a < b != (b > c)));
        Console.WriteLine(Bit(a + b > c && a - b < c));
        Console.WriteLine(Bit(f == g == false));
        Console.WriteLine(Bit(f == (g == false)));
        Console.WriteLine(Bit(f ^ g & f));
        Console.WriteLine(Bit((f ^ g) & f));
        Console.WriteLine(Bit(f | g & !f));
        Console.WriteLine(Bit((a & b) == c));
        Console.WriteLine(Bit(a == b + 1 || c != a - b));
        Console.WriteLine(Bit(!(a > b) == (c > b)));
        return Bit(a > b && b > c || f != g);
    }

    private static int Choices(int a, int b, bool f, bool g)
    {
        Console.WriteLine(a > b ? a - b : b - a);
        Console.WriteLine(f ? g ? 1 : 2 : 3);
        Console.WriteLine(f ? 1 : g ? 2 : 3);
        Console.WriteLine((f ? 1 : 2) + (g ? 3 : 4));
        Console.WriteLine(-(f ? a : b));
        Console.WriteLine((g ? a : b) * 2);
        Console.WriteLine(g ? a : b * 2);
        Console.WriteLine((f ? a : b) > (g ? a : b) ? 10 : 20);
        Console.WriteLine(f && g ? a + 1 : b - 1);
        Console.WriteLine(f || g ? a + 1 : b - 1);
        return (f ? a : b) - (g ? a : b);
    }

    private static long Wide(long wide, int a, int b)
    {
        Console.WriteLine(wide * 31 + a);
        Console.WriteLine(wide + a * b);
        Console.WriteLine(wide - (wide - 1));
        Console.WriteLine(wide - a - b);
        Console.WriteLine(wide - (a - b));
        Console.WriteLine(-wide * 2);
        Console.WriteLine(-(wide + 2));
        Console.WriteLine(wide / 3 % 5);
        Console.WriteLine(wide / (30 % 7));
        Console.WriteLine((wide << 3) | (wide >> 2));
        Console.WriteLine(wide << 3 + a);
        long mask = a;
        Console.WriteLine(wide & 12 | mask);
        Console.WriteLine(wide & (12 | mask));
        Console.WriteLine(Bit(wide < a + b));
        Console.WriteLine(Bit(wide - 1 == a * b || wide + 1 > 0));
        Console.WriteLine(wide > a ? wide - a : a - wide);
        return wide * (a + b) - wide / (a - b);
    }

    private static int Reals(double d, float f, int a)
    {
        Console.WriteLine((int)(d * 2 + a / 2));
        Console.WriteLine((int)((d + 1) / (d - 1) * 100));
        Console.WriteLine((int)(-d * d));
        Console.WriteLine((int)(d - (d - 1)));
        Console.WriteLine((int)(d - a - 1));
        Console.WriteLine((int)(f * 2 + d * 4));
        Console.WriteLine((int)(f * (2 + d) * 4));
        Console.WriteLine(Bit(d * 2 > a + 1 && f < d));
        return (int)(d / (a + 1) * 8) + (int)(d * a) % 7;
    }

    private static uint Unsigned(uint u, uint v)
    {
        Console.WriteLine(u * 3 + 1);
        Console.WriteLine(u * (3 + v));
        Console.WriteLine(u >> 2 | u << 3);
        Console.WriteLine(u >> (2 | 1) << 3);
        Console.WriteLine(u / 2 % 3);
        Console.WriteLine(u / (v % 4));
        Console.WriteLine(u - v - 1);
        Console.WriteLine(u - (v - 1));
        return u * v + u / v;
    }

    private static int Members(Node node, int a, int b)
    {
        node.Items[a * 2 + 1] = a + b * 2;
        node.Count = node.Count * 2 + 1;
        Console.WriteLine(node.Items[a * 2 + 1] + node.Count * 2);
        Console.WriteLine(Bit(node.Next == null || node.Next.Count == 0));
        Console.WriteLine(Bit(node != null && node.Count + 1 > node.Items[a + 1] - 1));
        Console.WriteLine(Math.Abs(a - b) + Math.Max(a + 1, b * 2));
        Console.WriteLine("a" + a + "b" + (a + b));
        Console.WriteLine("c" + a * b + (a > b ? "more" : "less"));

        int r = 1;
        r += a * b;
        r <<= a - 1;
        r -= a - b;
        r *= a + b;
        r /= b - 1;
        r %= a * b + 1;
        node.Count += r * 2 - 1;
        node.Items[a + 1] -= r - (a - b);
        Console.WriteLine(r);
        Console.WriteLine(node.Count - node.Items[a + 1]);
        return r;
    }

    private static int Statements(int a, int b, int c, bool f, bool g)
    {
        int r = 0;
        if (a + b > c || f && !g) r++;
        if (!(a + b > c) || f && g) r += 10;
        while (a * 2 < b + c && !g) a++;
        for (int i = 0; i < a + b; i += 2) r += i * 2 - 1;
        do
        {
            r -= a - b + 1;
        }
        while (r > a * b + c);
        switch (a - b + c)
        {
            case 1 + 2:
                r += 100;
                break;
            default:
                r += 1000;
                break;
        }
        return -r + a * (b - c);
    }

    public static int Main()
    {
        Console.WriteLine(Sums(17, 5, 3));
        Console.WriteLine(Bits(13, 6, 3));
        Console.WriteLine(Tests(1, 2, 3, true, false));
        Console.WriteLine(Tests(3, 2, 2, false, true));
        Console.WriteLine(Choices(7, 4, true, false));
        Console.WriteLine(Choices(2, 9, false, true));
        Console.WriteLine(Wide(5000000000, 7, 4));
        Console.WriteLine(Wide(29, 7, 4));
        Console.WriteLine(Reals(5.5, 1.25f, 3));
        Console.WriteLine(Unsigned(22, 6));
        Console.WriteLine(Members(new Node(), 3, 2));
        Console.WriteLine(Statements(1, 4, 3, true, false));
        Console.WriteLine(Statements(5, 2, 9, false, true));
        return 0;
    }
}

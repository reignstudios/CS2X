using System;

// Integer and floating point arithmetic: wrapping, narrowing, shifts, conversions and evaluation order.
public static class Program
{
    private static int counter;

    private static int Next()
    {
        counter++;
        return counter;
    }

    private static bool Trace(string name, bool result)
    {
        Console.Write(name);
        Console.Write(" ");
        return result;
    }

    private static void Integers()
    {
        int a = 17, b = 5;
        Console.WriteLine(a + b);
        Console.WriteLine(a - b);
        Console.WriteLine(a * b);
        Console.WriteLine(a / b);
        Console.WriteLine(a % b);
        Console.WriteLine(-a / b);
        Console.WriteLine(-a % b);
        Console.WriteLine(a / -b);
        Console.WriteLine(a % -b);

        // An int that leaves its range: by hand, on the unsigned type, which gives the bits C#
        // gives on every target. As it comes, a signed overflow is undefined behaviour in C
        // (DOCS.md, "Numbers on each target"; Tests/Runtime/Numbers prints both ways).
        int max = int.MaxValue;
        max = (int)((uint)max + 1);
        Console.WriteLine(max);
        int min = int.MinValue;
        min = (int)((uint)min - 1);
        Console.WriteLine(min);
        Console.WriteLine(unchecked(int.MaxValue * 2));
        Console.WriteLine(unchecked(-int.MinValue));
        Console.WriteLine((int)((uint)max * 2));
        Console.WriteLine((int)(0 - (uint)max));

        uint u = 0;
        u--;
        Console.WriteLine(u);
        Console.WriteLine(u / 3);
        Console.WriteLine(u % 1000);
        Console.WriteLine(u + 2);
    }

    private static void SmallTypes()
    {
        byte x = 250;
        x += 10;
        Console.WriteLine(x);
        x++;
        Console.WriteLine(x);
        x -= 6;
        Console.WriteLine(x);

        sbyte s = 127;
        s++;
        Console.WriteLine(s);

        short h = -32768;
        h--;
        Console.WriteLine(h);

        ushort w = 65535;
        w += 2;
        Console.WriteLine(w);

        char c = 'A';
        c++;
        Console.WriteLine(c);
        c = (char)(c + 2);
        Console.WriteLine(c);
        Console.WriteLine(c + 1);
        Console.WriteLine((char)('a' + 25));

        byte p = 200, q = 100;
        int sum = p + q;
        Console.WriteLine(sum);
        byte narrowed = (byte)(p + q);
        Console.WriteLine(narrowed);
    }

    private static void Wide()
    {
        long big = 1L << 40;
        Console.WriteLine(big);
        Console.WriteLine(big * 3 + 17);
        Console.WriteLine(-big / 7);
        Console.WriteLine(big % 1000);
        Console.WriteLine(long.MaxValue);
        Console.WriteLine(long.MinValue);
        Console.WriteLine(ulong.MaxValue);
        Console.WriteLine(ulong.MaxValue / 10);
        Console.WriteLine(0x123456789ABCDEFL);
        Console.WriteLine(1234567890123456789L + 1);

        long wrap = long.MaxValue;
        wrap = (long)((ulong)wrap + 1);
        Console.WriteLine(wrap);

        int i = 2000000000;
        long widened = i;
        Console.WriteLine(widened * 4);
        Console.WriteLine((long)i * i);
        Console.WriteLine((int)((uint)i * (uint)i));
    }

    private static void Bits()
    {
        int one = 1;
        int count = 33;
        Console.WriteLine(one << (count & 31));   // the count of C#, by hand: one outside the width is undefined behaviour in C
        Console.WriteLine(-8 >> 1);
        Console.WriteLine(-8 >> (count & 31));
        Console.WriteLine(0x80000000u >> 31);
        Console.WriteLine(1 << 31);
        Console.WriteLine(1L << 63);
        Console.WriteLine(1L << 65);
        Console.WriteLine(0xF0 & 0x3C);
        Console.WriteLine(0xF0 | 0x0F);
        Console.WriteLine(0xFF ^ 0x0F);
        Console.WriteLine(~5);
        Console.WriteLine(~0u);
        Console.WriteLine(~0L);

        int flags = 0;
        flags |= 4;
        flags |= 1;
        flags &= ~4;
        flags ^= 8;
        flags <<= 2;
        flags >>= 1;
        Console.WriteLine(flags);
    }

    private static void Conversions()
    {
        int big = 300;
        Console.WriteLine((byte)big);
        int twoHundred = 200;
        Console.WriteLine((sbyte)twoHundred);
        int seventy = 70000;
        Console.WriteLine((short)seventy);
        Console.WriteLine((ushort)seventy);
        uint threeBillion = 3000000000u;
        Console.WriteLine((int)threeBillion);
        int minusOne = -1;
        Console.WriteLine((uint)minusOne);
        Console.WriteLine((ulong)minusOne);
        Console.WriteLine((long)uint.MaxValue);
        long wide = 0x1FFFFFFFFL;
        Console.WriteLine((int)wide);
        Console.WriteLine((char)65);
        Console.WriteLine((int)'z');

        double d = 3.99;
        Console.WriteLine((int)d);
        Console.WriteLine((int)-d);
        Console.WriteLine((long)1e15);
        Console.WriteLine((double)7 / 2);
        Console.WriteLine(7 / 2);
        float f = 2.5f;
        Console.WriteLine((int)(f * 3));
    }

    private static void Floating()
    {
        double a = 1.5, b = 2.25;
        Console.WriteLine(a + b);
        Console.WriteLine(a - b);
        Console.WriteLine(a * b);
        Console.WriteLine(b / a);
        Console.WriteLine(10 % 3.5);
        Console.WriteLine(-a);
        Console.WriteLine(a < b);
        Console.WriteLine(a == 1.5);
        Console.WriteLine(Math.Sqrt(2.0) * Math.Sqrt(2.0) > 1.99);
        Console.WriteLine(Math.Floor(-2.5));
        Console.WriteLine(Math.Ceiling(2.1));
        Console.WriteLine(Math.Abs(-12.5));
        Console.WriteLine(Math.Max(3, 9));
        Console.WriteLine(Math.Min(3L, 9L));

        float f = 0.5f;
        f += 0.25f;
        Console.WriteLine(f);
        Console.WriteLine(f * 4);

        double zero = 0;
        double nan = zero / zero;
        Console.WriteLine(double.IsNaN(nan));
        Console.WriteLine(nan == nan);
        Console.WriteLine(1 / zero > double.MaxValue);
    }

    private static void Order()
    {
        counter = 0;
        Console.WriteLine(Next() - Next() * Next());
        Console.WriteLine(Next() + (Next() << Next()));

        int i = 5;
        int j = i++ + ++i;
        Console.WriteLine(i);
        Console.WriteLine(j);
        j = i-- - --i;
        Console.WriteLine(i);
        Console.WriteLine(j);

        int k = 10;
        k += k++ * 2;
        Console.WriteLine(k);

        Console.WriteLine(Trace("a", false) && Trace("b", true));
        Console.WriteLine(Trace("c", true) || Trace("d", true));
        Console.WriteLine(Trace("e", true) & Trace("f", false));
        Console.WriteLine(Trace("g", false) | Trace("h", false));
        Console.WriteLine(Trace("i", true) ^ Trace("j", true));
        Console.WriteLine(!Trace("k", true) ? Next() : -Next());
    }

    public static void Main()
    {
        Integers();
        SmallTypes();
        Wide();
        Bits();
        Conversions();
        Floating();
        Order();
    }
}

using System;
using System.Threading;

// 64-bit integers: every operation on long and ulong, with operands that carry between the two
// halves of a value, and every place a value can be in (local, field, static, array element,
// argument, result, box, tuple, enum). The JavaScript target has no 64-bit integer and prints
// the same as the C target.
//
// Where a signed number leaves its range the program computes with the unsigned type and casts
// the result ("(long)((ulong)a * (ulong)b)"), and it brings a shift count into the width of
// the type itself ("count & 63"): in C a signed overflow and a count outside the width are
// undefined behaviour, and no target is made to do what C# does there (DOCS.md, "Numbers on
// each target"). The unsigned form gives the bits C# gives, on every target.

public enum Size : long
{
    None = 0,
    Small = 1,
    Wide = 0x100000000L,
    Huge = 0x7000000000000001L,
    Negative = -5000000000L
}

[Flags]
public enum Bits : ulong
{
    Low = 1,
    Middle = 0x80000000UL,
    High = 0x8000000000000000UL
}

public struct Money
{
    public long Amount;
    public ulong Count;
    public int Tag;

    public Money(long amount, ulong count, int tag)
    {
        Amount = amount;
        Count = count;
        Tag = tag;
    }

    public long Total()
    {
        return Amount * (long)Count + Tag;
    }

    public static Money operator +(Money a, Money b)
    {
        return new Money(a.Amount + b.Amount, a.Count + b.Count, a.Tag + b.Tag);
    }
}

public class Account
{
    public static long Opened = 0x1FFFFFFFFL;
    public static ulong Mask = 0xFFFFFFFF00000000UL;
    public static long Shared;

    public long Balance;
    public ulong Visits;
    public Money Last;

    public Account(long balance)
    {
        Balance = balance;
    }

    public virtual long Fee(long amount)
    {
        return amount / 100;
    }

    public long Deposit(long amount)
    {
        Balance += amount - Fee(amount);
        Visits++;
        return Balance;
    }
}

public class Premium : Account
{
    public Premium(long balance) : base(balance)
    {
    }

    public override long Fee(long amount)
    {
        return amount >> 40;
    }
}

public class Holder<T>
{
    public T Value;
    public T[] Values;

    public Holder(T value, int count)
    {
        Value = value;
        Values = new T[count];
        for (int i = 0; i < count; i++) Values[i] = value;
    }

    public T Swap(T value)
    {
        T old = Value;
        Value = value;
        return old;
    }
}

public sealed class Adder
{
    private readonly Account account;

    public Adder(Account account)
    {
        this.account = account;
    }

    public long Add(long a, ulong b)
    {
        return account.Deposit(a) + (long)b;
    }
}

public sealed class Resource : IDisposable
{
    public long Uses;

    public void Dispose()
    {
        Account.Shared = Uses;
    }
}

public delegate long Combine(long a, ulong b);

public static class Program
{
    private static ulong state = 88172645463325252UL;
    private static int trace;

    private static ulong Next()
    {
        state ^= state << 13;
        state ^= state >> 7;
        state ^= state << 17;
        return state;
    }

    // Operands of every size: a random number of high bits is cleared, and some are small or negative.
    private static ulong Operand()
    {
        ulong value = Next();
        int kind = (int)(Next() & 7);
        if (kind == 0) return value;
        if (kind == 1) return value & 0xFFFFFFFFUL;
        if (kind == 2) return value | 0xFFFFFFFF00000000UL;
        if (kind == 3) return (ulong)(-(long)(value & 0xFFFF));
        return value >> (int)(Next() & 63);
    }

    private static int Note(string name, int value)
    {
        Console.Write(name);
        Console.Write(" ");
        trace++;
        return value;
    }

    private static void Arithmetic()
    {
        Console.WriteLine("-- arithmetic");
        long a = 0xFFFFFFFFL;
        long b = 1;
        long max = long.MaxValue;
        long min = long.MinValue;
        long root = 3037000500L;
        long zero = 0;
        Console.WriteLine(a + b);
        Console.WriteLine(a - (a + b));
        Console.WriteLine(-a - b);
        Console.WriteLine(a + b - 1);
        Console.WriteLine((long)((ulong)max + (ulong)b));
        Console.WriteLine((long)((ulong)min - (ulong)b));
        Console.WriteLine((long)(0 - (ulong)min));
        Console.WriteLine(-max);
        Console.WriteLine(-(a + b));
        Console.WriteLine(-zero);
        Console.WriteLine(~a);
        Console.WriteLine(~zero);
        Console.WriteLine((long)((ulong)a * (ulong)a));
        Console.WriteLine((long)((ulong)a * (ulong)(-a)));
        Console.WriteLine((long)((ulong)max * 2));
        Console.WriteLine((long)((ulong)min * ulong.MaxValue));
        Console.WriteLine((long)((ulong)root * (ulong)root));
        Console.WriteLine((root - 1) * (root - 1));
        Console.WriteLine((long)((ulong)max * (ulong)max));
        Console.WriteLine((long)((ulong)min * (ulong)min));
        Console.WriteLine((long)((ulong)max * (ulong)min));
        Console.WriteLine(zero - a - a - a);
        Console.WriteLine(zero + 0x80000000L + 0x80000000L);
        Console.WriteLine(zero - 0x80000000L - 0x80000000L - 1);

        ulong u = 0xFFFFFFFFUL;
        ulong one = 1;
        ulong umax = ulong.MaxValue;
        Console.WriteLine(u + one);
        Console.WriteLine(u * u);
        Console.WriteLine(umax + one);
        Console.WriteLine(one - 2);
        Console.WriteLine(umax * umax);
        Console.WriteLine(umax * 3);
        Console.WriteLine((u + 2) * (u + 2));
        Console.WriteLine(~u);

        Console.WriteLine(a & 0xF0F0F0F0F0L);
        Console.WriteLine(a | 0xF0F0F0F0F0L);
        Console.WriteLine(a ^ 0xF0F0F0F0F0L);
        Console.WriteLine(u & 0xF0F0F0F0F0F0F0F0UL);
        Console.WriteLine(u | 0xF0F0F0F0F0F0F0F0UL);
        Console.WriteLine(u ^ 0xF0F0F0F0F0F0F0F0UL);

        long i = 0xFFFFFFFFL;
        i++;
        Console.WriteLine(i);
        i--;
        Console.WriteLine(i);
        Console.WriteLine(i++);
        Console.WriteLine(++i);
        Console.WriteLine(i--);
        Console.WriteLine(--i);
        long m = -1;
        m++;
        Console.WriteLine(m);
        m--;
        Console.WriteLine(m);
        m = long.MaxValue;
        m = (long)((ulong)m + 1);
        Console.WriteLine(m);
        m = (long)((ulong)m - 1);
        Console.WriteLine(m);
        ulong z = 0;
        z--;
        Console.WriteLine(z);
        z++;
        Console.WriteLine(z);

        long c = 5;
        c += 0xFFFFFFFFL;
        c -= 10;
        c *= 3;
        c = (long)((ulong)c << 33);
        c >>= 2;
        c |= 0xFF;
        c &= ~0xFL;
        c ^= long.MinValue;
        c /= 7;
        c %= 1000000007;
        Console.WriteLine(c);
        ulong d = 5;
        d += 0xFFFFFFFFUL;
        d -= 10;
        d *= 0x100000003UL;
        d <<= 3;
        d >>= 1;
        d |= 0x8000000000000000UL;
        d ^= 0xFFFF0000FFFF0000UL;
        d /= 7;
        d %= 1000000007;
        Console.WriteLine(d);

        // int and uint operands become 64-bit first.
        int small = -3;
        uint big = 4000000000U;
        Console.WriteLine(a + small);
        Console.WriteLine(a * small);
        Console.WriteLine(a + big);
        Console.WriteLine(big * 4L);
        Console.WriteLine(small * 4000000000L);
        Console.WriteLine((long)small * small * small * 1000000000);
        Console.WriteLine(u + big);
        Console.WriteLine((ulong)big * big);
        Console.WriteLine(int.MaxValue + 1L);
        Console.WriteLine(int.MinValue - 1L);
        Console.WriteLine((long)int.MinValue * int.MinValue);
    }

    private static void Sums()
    {
        Console.WriteLine("-- sums");
        ulong add = 0, sub = 0, mul = 0, bits = 0, neg = 0;
        long sadd = 0, smul = 0;
        for (int i = 0; i < 20000; i++)
        {
            ulong a = Operand();
            ulong b = Operand();
            add = add * 31 + (a + b);
            sub = sub * 31 + (a - b);
            mul = mul * 31 + a * b;
            bits = bits * 31 + ((a & b) ^ (a | ~b));
            neg = neg * 31 + (ulong)(-(long)a) + ~b;
            sadd = (long)((ulong)sadd * 31 + (a + b) - (b - a));
            smul = (long)((ulong)smul * 31 + a * b);
        }
        Console.WriteLine(add);
        Console.WriteLine(sub);
        Console.WriteLine(mul);
        Console.WriteLine(bits);
        Console.WriteLine(neg);
        Console.WriteLine(sadd);
        Console.WriteLine(smul);
    }

    private static void Signed(long a, long b)
    {
        Console.Write(a / b);
        Console.Write(" ");
        Console.WriteLine(a % b);
    }

    private static void Unsigned(ulong a, ulong b)
    {
        Console.Write(a / b);
        Console.Write(" ");
        Console.WriteLine(a % b);
    }

    private static void Division()
    {
        Console.WriteLine("-- division");
        long a = 1000000000000L;
        long max = long.MaxValue;
        long min = long.MinValue;
        Signed(a, 7);
        Signed(-a, 7);
        Signed(a, -7);
        Signed(-a, -7);
        Signed(7, a);
        Signed(-7, a);
        Signed(0, -a);
        Signed(max, 1);
        Signed(max, -1);
        Signed(min, 1);
        Signed(min, 2);
        Signed(min, -2);
        Signed(min, 10);
        Signed(min, max);
        Signed(max, min);
        Signed(min, min);
        Signed(min + 1, -1);
        Signed(max, 0x100000000L);
        Signed(max, 0xFFFFFFFFL);
        Signed(max, 0x100000001L);
        Signed(max, 0x7FFFFFFFL);
        Signed(max, 0x80000000L);
        Signed(max, -0x80000000L);
        Signed(min, 0x80000000L);
        Signed(min, -0x80000000L);
        Signed(min, 3037000500L);
        Signed(min, -0x100000000L);
        Signed(9007199254740993L, 3);
        Signed(9007199254740993L, 9007199254740992L);
        Signed(-9007199254740993L, 9007199254740991L);
        Signed(9007199254740992L, -9007199254740993L);
        Signed(4503599627370497L, 4503599627370496L);
        Signed(4503599627370495L, 4503599627370496L);
        Signed(-4503599627370496L, 4503599627370495L);
        Signed(-4503599627370497L, 3);
        Signed(4503599627370496L, -1);
        Signed(0x7FFFFFFF00000000L, 0x7FFFFFFFL);
        Signed(0x7FFFFFFFFFFFFFFFL, 0x7FFFFFFF00000000L);
        Signed(-0x7FFFFFFFFFFFFFFFL, 0x100000000L);
        Signed(-1, 0x100000000L);
        Signed(-0x100000000L, -1);
        Signed(-0x100000000L, 0x100000000L);
        Signed(0x123456789ABCDEFL, 0x12345678L);
        Signed(0x123456789ABCDEFL, -0x123456789L);

        ulong u = ulong.MaxValue;
        Unsigned(u, 1);
        Unsigned(u, 2);
        Unsigned(u, 3);
        Unsigned(u, 10);
        Unsigned(u, 0xFFFFFFFFUL);
        Unsigned(u, 0x100000000UL);
        Unsigned(u, 0x100000001UL);
        Unsigned(u, 0x7FFFFFFFUL);
        Unsigned(u, 0x80000000UL);
        Unsigned(u, 0x80000001UL);
        Unsigned(u, 0x40000001UL);
        Unsigned(u, 0x40000000UL);
        Unsigned(u, 0x3FFFFFFFUL);
        Unsigned(u, 0xFFFFUL);
        Unsigned(u, 0x10000UL);
        Unsigned(u, 0x10001UL);
        Unsigned(u, 0x8000000000000000UL);
        Unsigned(u, 0x8000000000000001UL);
        Unsigned(u, 0x4000000000000000UL);
        Unsigned(u, 0x3FFFFFFFFFFFFFFFUL);
        Unsigned(u, 0x5555555555555555UL);
        Unsigned(u, 0x5555555555555556UL);
        Unsigned(u, 0x1FFFFFFFFUL);
        Unsigned(u, 0xFFFFFFFF00000000UL);
        Unsigned(u, 0xFFFFFFFFFFUL);
        Unsigned(u, u - 1);
        Unsigned(u, u);
        Unsigned(u - 1, u);
        Unsigned(0, u);
        Unsigned(0x8000000000000000UL, 0x100000001UL);
        Unsigned(0x8000000000000000UL, 0x7FFFFFFFFFFFFFFFUL);
        Unsigned(0x8000000000000000UL, 3);
        Unsigned(0xFFFFFFFF00000000UL, 0xFFFFFFFFUL);
        Unsigned(0xFFFFFFFEFFFFFFFFUL, 0xFFFFFFFFUL);
        Unsigned(0xFFFFFFFEFFFFFFFFUL, 0xFFFFFFFEUL);
        Unsigned(0x1FFFFFFFFFFFFFUL, 0x1FFFFFUL);
        Unsigned(0x20000000000000UL, 0x1FFFFFUL);
        Unsigned(0x20000000000001UL, 0x20000000000000UL);
        Unsigned(0x1FFFFFFFFFFFFFUL, 0x1FFFFFFFFFFFFFUL);
        Unsigned(0x1FFFFFFFFFFFFFUL, 0x20000000000000UL);
        Unsigned(0x7FFFFFFFFFFFFFFFUL, 0x80000000UL);
        Unsigned(0x00FFFFFFFFFFFFFFUL, 0x00000001FFFFFFFFUL);
        Unsigned(0xFFFFFFFFFFFF0000UL, 0x0000FFFFFFFFFFFFUL);
        Unsigned(0x123456789ABCDEF0UL, 0xFEDCBA987UL);
        ulong quotients = 0, remainders = 0;
        long signedQuotients = 0, signedRemainders = 0;
        int checkedPairs = 0;
        for (int i = 0; i < 30000; i++)
        {
            ulong a1 = Operand();
            ulong b1 = Operand();
            if (b1 == 0) b1 = 3;
            ulong q = a1 / b1;
            ulong r = a1 % b1;
            if (q * b1 + r == a1 && r < b1) checkedPairs++;
            quotients = quotients * 31 + q;
            remainders = remainders * 31 + r;

            long sa = (long)a1;
            long sb = (long)b1;
            if (sa == long.MinValue && sb == -1) sb = 1;
            long sq = sa / sb;
            long sr = sa % sb;
            if (sq * sb + sr == sa) checkedPairs++;
            signedQuotients = (long)((ulong)signedQuotients * 31 + (ulong)sq);
            signedRemainders = (long)((ulong)signedRemainders * 31 + (ulong)sr);
        }
        Console.WriteLine(quotients);
        Console.WriteLine(remainders);
        Console.WriteLine(signedQuotients);
        Console.WriteLine(signedRemainders);
        Console.WriteLine(checkedPairs);

        // Divisors that are int or uint, and small constants.
        ulong mixed = 0;
        for (int i = 0; i < 5000; i++)
        {
            ulong a2 = Operand();
            int divisor = (int)(Next() >> 33) + 1;
            uint wide = (uint)(Next() >> 32) | 1;
            mixed = mixed * 31 + a2 / 10 + a2 % 10 + a2 / 1000000000 + a2 % 1000000007;
            mixed = mixed * 31 + (ulong)((long)a2 / divisor) + (ulong)((long)a2 % divisor);
            mixed = mixed * 31 + a2 / wide + a2 % wide + (ulong)((long)a2 / wide) + (ulong)((long)a2 % -divisor);
            mixed = mixed * 31 + (ulong)((long)a2 / 3) + (ulong)((long)a2 % 3) + (ulong)((long)a2 / -1000) + (ulong)((long)a2 % 4096);
        }
        Console.WriteLine(mixed);
    }

    private static void Shifts()
    {
        Console.WriteLine("-- shifts");
        long a = 0x0123456789ABCDEFL;
        long n = unchecked((long)0xFEDCBA9876543210UL);
        ulong u = 0xFEDCBA9876543210UL;
        Console.WriteLine(a << 0);
        Console.WriteLine(a << 1);
        Console.WriteLine(a << 4);
        Console.WriteLine((long)((ulong)a << 31));
        Console.WriteLine((long)((ulong)a << 32));
        Console.WriteLine((long)((ulong)a << 33));
        Console.WriteLine((long)((ulong)a << 63));
        Console.WriteLine(a >> 1);
        Console.WriteLine(a >> 31);
        Console.WriteLine(a >> 32);
        Console.WriteLine(a >> 33);
        Console.WriteLine(a >> 63);
        Console.WriteLine(n >> 0);
        Console.WriteLine(n >> 1);
        Console.WriteLine(n >> 31);
        Console.WriteLine(n >> 32);
        Console.WriteLine(n >> 33);
        Console.WriteLine(n >> 63);
        Console.WriteLine(u >> 1);
        Console.WriteLine(u >> 31);
        Console.WriteLine(u >> 32);
        Console.WriteLine(u >> 33);
        Console.WriteLine(u >> 63);
        Console.WriteLine(u << 1);
        Console.WriteLine(u << 32);
        Console.WriteLine(u << 63);
        Console.WriteLine(1L << 62);
        Console.WriteLine(1L << 63);
        Console.WriteLine(1UL << 63);
        Console.WriteLine(-1L << 32);
        Console.WriteLine(-1L >> 32);

        // C# takes the count modulo 64, whatever its sign. The program does that by hand: a
        // count outside the width of the type is undefined behaviour in C.
        ulong left = 0, right = 0;
        long arithmetic = 0;
        for (int count = -70; count <= 140; count++)
        {
            left = left * 31 + (u << (count & 63));
            right = right * 31 + (u >> (count & 63));
            arithmetic = (long)((ulong)arithmetic * 31 + (ulong)(n >> (count & 63)) + ((ulong)a << (count & 63)));
        }
        Console.WriteLine(left);
        Console.WriteLine(right);
        Console.WriteLine(arithmetic);
        int by = 64;
        Console.WriteLine((long)((ulong)a << (by & 63)));
        Console.WriteLine(a >> ((by + 4) & 63));
        Console.WriteLine(u >> (by - 1));
        Console.WriteLine(n >> -1);

        ulong rotated = u;
        for (int i = 0; i < 200; i++)
        {
            int count = i & 63;
            rotated = (rotated << count) | (rotated >> ((64 - count) & 63));
            rotated += (ulong)i;
        }
        Console.WriteLine(rotated);
    }

    private static string Order(long a, long b)
    {
        string result = "";
        result += a < b ? "<" : "";
        result += a <= b ? "[" : "";
        result += a == b ? "=" : "";
        result += a != b ? "!" : "";
        result += a >= b ? "]" : "";
        result += a > b ? ">" : "";
        return result;
    }

    private static string Order(ulong a, ulong b)
    {
        string result = "";
        if (a < b) result += "<";
        if (a <= b) result += "[";
        if (a == b) result += "=";
        if (a != b) result += "!";
        if (a >= b) result += "]";
        if (a > b) result += ">";
        return result;
    }

    private static void Comparisons()
    {
        Console.WriteLine("-- comparisons");
        long[] values =
        {
            0, 1, -1, 0x7FFFFFFFL, 0x80000000L, 0xFFFFFFFFL, 0x100000000L, -0x80000000L, -0x80000001L, -0x100000000L,
            long.MaxValue, long.MinValue, 0x100000001L, 0x1FFFFFFFFL, -0xFFFFFFFFL
        };
        int signedCount = 0, unsignedCount = 0;
        string line = "";
        for (int i = 0; i < values.Length; i++)
        {
            for (int j = 0; j < values.Length; j++)
            {
                string signed = Order(values[i], values[j]);
                string unsigned = Order((ulong)values[i], (ulong)values[j]);
                signedCount = (int)((uint)signedCount * 7 + (uint)signed.Length + (signed[0] == '<' ? 3u : 0u));
                unsignedCount = (int)((uint)unsignedCount * 7 + (uint)unsigned.Length + (unsigned[0] == '<' ? 3u : 0u));
                if (j == i + 1) line += signed + unsigned + " ";
            }
        }
        Console.WriteLine(line);
        Console.WriteLine(signedCount);
        Console.WriteLine(unsignedCount);

        long x = 0x100000000L;
        int small = 5;
        uint big = 0xFFFFFFFFU;
        Console.WriteLine(x > small);
        Console.WriteLine(x > big);
        Console.WriteLine(big < x);
        Console.WriteLine(-x < big);
        Console.WriteLine(x == 0);
        Console.WriteLine(x != 0);
        Console.WriteLine((x & 0xFFFFFFFFL) == 0);
        Console.WriteLine(Math.Max(x, -x));
        Console.WriteLine(Math.Min(x, -x));
        Console.WriteLine(Math.Abs(-x - 1));
        Console.WriteLine(x.CompareTo(x + 1));
        Console.WriteLine(x.CompareTo(x - 1));
        Console.WriteLine(x.CompareTo(x));
        Console.WriteLine(x.Equals(x));
        Console.WriteLine(ulong.MaxValue.CompareTo(1UL));
        Console.WriteLine(1UL.CompareTo(ulong.MaxValue));
        Console.WriteLine(ulong.MaxValue.Equals(ulong.MaxValue - 1));

        bool both = x > 0 && -x < 0 || x == 5;
        Console.WriteLine(both);
        long chosen = both ? x + 1 : x - 1;
        Console.WriteLine(chosen);
        ulong other = !both ? 1UL : ulong.MaxValue - (ulong)small;
        Console.WriteLine(other);
        Console.WriteLine(x > small ? x : small);
        Console.WriteLine(small > 2 ? small : x);
    }

    private static double AsDouble(long value) { return value; }
    private static double AsDoubleU(ulong value) { return value; }
    private static float AsFloat(long value) { return value; }
    private static float AsFloatU(ulong value) { return value; }
    private static long AsLong(double value) { return (long)value; }
    private static ulong AsULong(double value) { return (ulong)value; }
    private static long AsLongF(float value) { return (long)value; }
    private static ulong AsULongF(float value) { return (ulong)value; }

    private static void Conversions()
    {
        Console.WriteLine("-- conversions");
        long a = unchecked((long)0xFEDCBA9876543210UL);
        Console.WriteLine((int)a);
        Console.WriteLine((uint)a);
        Console.WriteLine((short)a);
        Console.WriteLine((ushort)a);
        Console.WriteLine((sbyte)a);
        Console.WriteLine((byte)a);
        Console.WriteLine((int)(char)a);
        Console.WriteLine((ulong)a);
        Console.WriteLine((long)(ulong)a);
        Console.WriteLine((int)(a >> 32));
        Console.WriteLine((uint)(a >> 32));

        int i = -2;
        uint u = 0xFFFFFFFEU;
        short s = -3;
        ushort us = 65533;
        sbyte sb = -4;
        byte b = 252;
        char c = '\uFFFF';
        long fromInt = i;
        long fromUInt = u;
        long fromShort = s;
        long fromUShort = us;
        long fromSByte = sb;
        long fromByte = b;
        long fromChar = c;
        Console.WriteLine(fromInt);
        Console.WriteLine(fromUInt);
        Console.WriteLine(fromShort);
        Console.WriteLine(fromUShort);
        Console.WriteLine(fromSByte);
        Console.WriteLine(fromByte);
        Console.WriteLine(fromChar);
        Console.WriteLine((ulong)i);
        Console.WriteLine((ulong)u);
        Console.WriteLine((ulong)s);
        Console.WriteLine((ulong)sb);
        Console.WriteLine((ulong)c);
        ulong widened = u;
        Console.WriteLine(widened);

        // To and from double: exact below 2^53, rounded to even above. Tests/JS/LongRounding has the
        // conversions that not every C compiler rounds as .NET does.
        Console.WriteLine(AsDouble(1));
        Console.WriteLine(AsDouble(-1));
        Console.WriteLine(AsDouble(0x100000000L));
        Console.WriteLine(AsDouble(-0x100000000L));
        Console.WriteLine(AsDouble(4503599627370497L) == 4503599627370497.0);
        Console.WriteLine(AsDouble(9007199254740993L) == 9007199254740992.0);
        Console.WriteLine(AsDouble(9007199254740995L) == 9007199254740996.0);
        Console.WriteLine(AsDouble(-9007199254740993L) == -9007199254740992.0);
        Console.WriteLine(AsDouble(long.MaxValue) == 9223372036854775808.0);
        Console.WriteLine(AsDouble(long.MinValue) == -9223372036854775808.0);
        Console.WriteLine(AsDouble(long.MaxValue - 511) == 9223372036854775808.0);
        Console.WriteLine(AsDouble(long.MaxValue - 512) == 9223372036854774784.0);
        Console.WriteLine(AsDoubleU(ulong.MaxValue) == 18446744073709551616.0);
        Console.WriteLine(AsDoubleU(ulong.MaxValue - 1023) == 18446744073709551616.0);
        Console.WriteLine(AsDoubleU(ulong.MaxValue - 1024) == 18446744073709549568.0);
        Console.WriteLine(AsDoubleU(0x8000000000000000UL) == 9223372036854775808.0);
        Console.WriteLine(AsDoubleU(0x8000000000000400UL) == 9223372036854775808.0);
        Console.WriteLine(AsDoubleU(0xFFFFFFFFUL) == 4294967295.0);
        Console.WriteLine(AsLong(1e18));
        Console.WriteLine(AsLong(-1e18));
        Console.WriteLine(AsLong(123456789012.75));
        Console.WriteLine(AsLong(-123456789012.75));
        Console.WriteLine(AsLong(0.99));
        Console.WriteLine(AsLong(-0.99));
        Console.WriteLine(AsLong(2147483647.5));
        Console.WriteLine(AsLong(-2147483648.5));
        Console.WriteLine(AsLong(4294967295.5));
        Console.WriteLine(AsLong(4294967296.5));
        Console.WriteLine(AsLong(-4294967295.5));
        Console.WriteLine(AsLong(-4294967296.5));
        Console.WriteLine(AsLong(9007199254740993.0));
        Console.WriteLine(AsLong(9223372036854774784.0));
        Console.WriteLine(AsLong(-9223372036854775808.0));
        Console.WriteLine(AsULong(1e19));
        Console.WriteLine(AsULong(18446744073709549568.0));
        Console.WriteLine(AsULong(9223372036854775808.0));
        Console.WriteLine(AsULong(9223372036854775807.0));
        Console.WriteLine(AsULong(4294967295.9));
        Console.WriteLine(AsULong(4294967296.0));
        Console.WriteLine(AsULong(0.5));
        double half = 0.5;
        Console.WriteLine(a * half == AsDouble(a) / 2);
        Console.WriteLine(fromInt / 2 + fromUInt / 2.0);
        Console.WriteLine(fromInt + half);
        Console.WriteLine(widened * half);

        // To and from float: rounded once, to even, also where a double would round twice.
        Console.WriteLine(AsFloat(1));
        Console.WriteLine(AsFloat(-2));
        Console.WriteLine(AsFloat(16777217L) == 16777216f);
        Console.WriteLine(AsFloat(16777219L) == 16777220f);
        Console.WriteLine(AsFloat(-16777219L) == -16777220f);
        Console.WriteLine(AsLongF(AsFloat(0x4000008000000000L)));
        Console.WriteLine(AsLongF(AsFloat(0x4000008000000001L)));
        Console.WriteLine(AsLongF(AsFloat(0x4000007FFFFFFFFFL)));
        Console.WriteLine(AsLongF(AsFloat(0x4000018000000000L)));
        Console.WriteLine(AsLongF(AsFloat(0x400001FFFFFFFFFFL)));
        Console.WriteLine(AsLongF(AsFloat(0x20000020000001L)));
        Console.WriteLine(AsLongF(AsFloat(0x20000020000000L)));
        Console.WriteLine(AsLongF(AsFloat(0x2000001FFFFFFFL)));
        Console.WriteLine(AsLongF(AsFloat(-0x4000008000000001L)));
        Console.WriteLine(AsLongF(AsFloat(-0x4000008000000000L)));
        Console.WriteLine(AsLongF(AsFloat(0x7FFFFF4000000000L)));
        Console.WriteLine(AsLongF(AsFloat(0x1000001FFFFFFL)));
        Console.WriteLine(AsLongF(AsFloat(0x100000180000001L)));
        Console.WriteLine(AsFloat(long.MaxValue) == 9223372036854775808f);
        Console.WriteLine(AsFloat(long.MinValue) == -9223372036854775808f);
        Console.WriteLine(AsFloat(0x7FFFFF8000000000L) == 9223372036854775808f);
        Console.WriteLine(AsULongF(AsFloatU(0x8000008000000000UL)));
        Console.WriteLine(AsULongF(AsFloatU(0x8000018000000000UL)));
        Console.WriteLine(AsULongF(AsFloatU(0x20000020000001UL)));
        Console.WriteLine(AsFloatU(ulong.MaxValue) == 18446744073709551616f);
        Console.WriteLine(AsFloatU(0xFFFFFF8000000000UL) == 18446744073709551616f);
        Console.WriteLine(AsFloatU(0xFFFFFFFFUL) == 4294967296f);
        Console.WriteLine(AsLongF(1e10f));
        Console.WriteLine(AsLongF(-1.5f));
        Console.WriteLine(AsLongF(-4294967296f));
        Console.WriteLine(AsULongF(3e18f));
        Console.WriteLine(AsULongF(4294967296f));
        long doubles = 0, floats = 0;
        ulong unsignedDoubles = 0, unsignedFloats = 0;
        for (int k = 0; k < 20000; k++)
        {
            ulong raw = Operand();
            long signed = (long)raw >> 1;
            ulong unsigned = raw >> 1;
            doubles = (long)((ulong)doubles * 31 + (ulong)(long)((double)signed / 3.0));
            floats = (long)((ulong)floats * 31 + (ulong)(long)(float)signed);
            unsignedDoubles = unsignedDoubles * 31 + (ulong)((double)unsigned / 5.0);
            unsignedFloats = unsignedFloats * 31 + (ulong)(float)unsigned;
            double fraction = (double)(signed >> 11) / 1024.0;
            doubles = (long)((ulong)doubles * 31 + (ulong)(long)fraction + (ulong)(long)(fraction * 0.001));
            unsignedDoubles = unsignedDoubles * 31 + (ulong)((double)(unsigned >> 12) / 3.0);
        }
        Console.WriteLine(doubles);
        Console.WriteLine(floats);
        Console.WriteLine(unsignedDoubles);
        Console.WriteLine(unsignedFloats);
    }

    private static void Text()
    {
        Console.WriteLine("-- text");
        long[] values =
        {
            0, 1, -1, 9, 10, -10, 99, 100, 999999999, 1000000000, 4294967295, 4294967296, -4294967296,
            999999999999999999, 1000000000000000000, -1000000000000000000, 9007199254740991, 9007199254740992,
            9007199254740993, -9007199254740993, 1000000000000000001, 1234567890123456789, -1234567890123456789,
            long.MaxValue, long.MinValue, long.MinValue + 1, 100000000000000000, 10000000000, 9999999999
        };
        foreach (long value in values)
        {
            string text = value.ToString();
            Console.Write(text);
            Console.Write(long.Parse(text) == value ? " " : " (does not parse back) ");
            Console.WriteLine(((ulong)value).ToString());
        }
        Console.WriteLine(ulong.MaxValue.ToString());
        Console.WriteLine(10000000000000000000UL);
        Console.WriteLine(9999999999999999999UL);
        Console.WriteLine(18000000000000000000UL);
        Console.WriteLine(1000000000000000000UL);
        Console.WriteLine("" + 5000000000L + "|" + 18446744073709551615UL + "|" + -5000000000L);
        string joined = "sum: " + (values[11] + values[12]) + ", max: " + long.MaxValue;
        Console.WriteLine(joined);
        Console.Write(-9000000000L);
        Console.Write(' ');
        Console.Write(9000000000UL);
        Console.WriteLine();
        Console.WriteLine(long.Parse("-9223372036854775808"));
        Console.WriteLine(long.Parse("9223372036854775807"));
        Console.WriteLine(long.Parse("+42") + long.Parse("0000000000000000000017") + long.Parse("  -5 "));
        object boxed = 1234567890123L;
        Console.WriteLine(boxed.ToString());
        Console.WriteLine(boxed);

        ulong text2 = 0;
        for (int i = 0; i < 3000; i++)
        {
            ulong raw = Operand();
            string unsigned = raw.ToString();
            string signed = ((long)raw).ToString();
            text2 = text2 * 31 + (ulong)unsigned.Length * 100 + (ulong)signed.Length + (ulong)unsigned[unsigned.Length - 1] + (ulong)signed[signed.Length / 2];
            if (long.Parse(signed) != (long)raw) Console.WriteLine("does not parse back: " + signed);
        }
        Console.WriteLine(text2);
    }

    private static void Hashes()
    {
        Console.WriteLine("-- hashes");
        // A hash code is the one of its target and need not be the one of .NET: what counts is
        // that equal values have equal hash codes, wherever the value is, and that different
        // values mostly have different ones.
        long value = 0x123456789ABCDEFL;
        long same = 0x123456789ABCDEFL;
        Console.WriteLine(value.GetHashCode() == same.GetHashCode());
        Console.WriteLine(0L.GetHashCode() == (value - same).GetHashCode());
        long least = long.MinValue;
        Console.WriteLine(long.MinValue.GetHashCode() == least.GetHashCode());
        object boxed = value;
        Console.WriteLine(boxed.GetHashCode() == same.GetHashCode());
        ulong high = 0xFEDCBA9876543210UL;
        object unsigned = high;
        Console.WriteLine(unsigned.GetHashCode() == 0xFEDCBA9876543210UL.GetHashCode());
        Console.WriteLine(ulong.MaxValue.GetHashCode() == (high | ~high).GetHashCode());
        int equal = 0, different = 0;
        for (int i = 0; i < 2000; i++)
        {
            ulong raw = Operand();
            ulong copy = raw;
            object box = (long)raw;
            if (raw.GetHashCode() == copy.GetHashCode() && ((long)raw).GetHashCode() == box.GetHashCode()) equal++;
            if (raw.GetHashCode() != (raw + 1).GetHashCode()) different++;
        }
        Console.WriteLine(equal);
        Console.WriteLine(different > 1900);
    }

    private static long Pass(long value)
    {
        return value;
    }

    private static ulong Twice(ulong value)
    {
        return value + value;
    }

    private static long Many(int a, long b, string c, ulong d, long e, double f)
    {
        return a + b + c.Length + (long)d + e + (long)f;
    }

    private static void Change(ref long value, long by)
    {
        value += by;
        value = value * 3 - by;
    }

    private static void Make(out long low, out ulong high, long from)
    {
        low = from & 0xFFFFFFFFL;
        high = (ulong)from >> 32;
    }

    private static void Exchange(ref ulong a, ref ulong b)
    {
        ulong old = a;
        a = b;
        b = old;
    }

    private static long Factorial(int n)
    {
        return n <= 1 ? 1 : (long)((ulong)n * (ulong)Factorial(n - 1));
    }

    private static ulong Fibonacci(int n)
    {
        ulong a = 0, b = 1;
        for (int i = 0; i < n; i++)
        {
            ulong next = a + b;
            a = b;
            b = next;
        }
        return a;
    }

    private static long Collatz(long n, ref long highest)
    {
        long steps = 0;
        while (n != 1)
        {
            n = (n & 1) == 0 ? n >> 1 : n * 3 + 1;
            if (n > highest) highest = n;
            steps++;
        }
        return steps;
    }

    private static long Weigh(long a, ulong b)
    {
        return (long)((ulong)a * 3 + (b >> 1));
    }

    private static void Calls()
    {
        Console.WriteLine("-- calls");
        Console.WriteLine(Pass(-0x100000000L));
        Console.WriteLine((long)((ulong)Pass(Pass(long.MinValue)) + (ulong)Pass(-1)));
        Console.WriteLine(Twice(0x8000000000000001UL));
        Console.WriteLine(Twice(Twice(0x3FFFFFFFFFFFFFFFUL)) + Twice(1));
        Console.WriteLine(Pass(5) * Pass(0x100000000L) - Pass(7) / Pass(2));
        Console.WriteLine(Many(1, 0x100000000L, "four", ulong.MaxValue, -0x200000000L, 1e12));
        Console.WriteLine(Factorial(20));
        Console.WriteLine(Factorial(25));
        Console.WriteLine(Fibonacci(93));
        Console.WriteLine(Fibonacci(100));

        long local = 0xFFFFFFFFL;
        Change(ref local, 1);
        Console.WriteLine(local);
        Change(ref local, -local);
        Console.WriteLine(local);
        long low;
        ulong high;
        Make(out low, out high, unchecked((long)0xFEDCBA9876543210UL));
        Console.WriteLine(low);
        Console.WriteLine(high);
        ulong first = 1, second = ulong.MaxValue;
        Exchange(ref first, ref second);
        Console.WriteLine(first);
        Console.WriteLine(second);
        long highest = 0;
        Console.WriteLine(Collatz(837799, ref highest));
        Console.WriteLine(highest);
        highest = 0;
        Console.WriteLine(Collatz(670617279L, ref highest));
        Console.WriteLine(highest);

        Combine combine = Weigh;
        Console.WriteLine(combine(0x100000000L, ulong.MaxValue));
        Account account = new Premium(5);
        Combine method = new Combine(new Adder(account).Add);
        Console.WriteLine(method(1L << 45, 3));
        Console.WriteLine(account.Balance);
        Console.WriteLine(account.Visits);
    }


    private static void Places()
    {
        Console.WriteLine("-- places");
        Console.WriteLine(Account.Opened);
        Console.WriteLine(Account.Mask);
        Account.Opened += 1;
        Account.Mask >>= 4;
        Account.Shared = Account.Opened * 2 - (long)Account.Mask;
        Console.WriteLine(Account.Opened);
        Console.WriteLine(Account.Mask);
        Console.WriteLine(Account.Shared);
        Change(ref Account.Shared, 5);
        Console.WriteLine(Account.Shared);
        Account.Shared++;
        Console.WriteLine(Account.Shared--);
        Console.WriteLine(Account.Shared);

        Account account = new Account(0x7FFFFFFFL);
        Console.WriteLine(account.Balance);
        Console.WriteLine(account.Visits);
        Console.WriteLine(account.Deposit(0x100000000L));
        Console.WriteLine(account.Deposit(-1));
        account.Balance <<= 20;
        account.Visits -= 3;
        Console.WriteLine(account.Balance);
        Console.WriteLine(account.Visits);
        Change(ref account.Balance, 0x100000000L);
        Console.WriteLine(account.Balance);
        Exchange(ref account.Visits, ref Account.Mask);
        Console.WriteLine(account.Visits);
        Console.WriteLine(Account.Mask);
        Console.WriteLine(account.Balance++);
        Console.WriteLine(++account.Balance);
        Console.WriteLine(account.Visits--);
        Console.WriteLine(--account.Visits);
        Account premium = new Premium(1);
        Console.WriteLine(premium.Deposit(1L << 50));
        Console.WriteLine(premium.Fee(long.MaxValue));

        Money money = new Money(-0x100000000L, 3, 7);
        Console.WriteLine(money.Total());
        Money copy = money;
        copy.Amount--;
        copy.Count = ulong.MaxValue;
        Console.WriteLine(money.Amount);
        Console.WriteLine(copy.Amount);
        Console.WriteLine(copy.Total());
        Money sum = money + copy + new Money(1, 1, 1);
        Console.WriteLine(sum.Amount);
        Console.WriteLine(sum.Count);
        Console.WriteLine(sum.Tag);
        Change(ref money.Amount, 1);
        Console.WriteLine(money.Amount);
        account.Last = sum;
        account.Last.Amount *= 3;
        Change(ref account.Last.Amount, 2);
        Console.WriteLine(account.Last.Amount);
        Console.WriteLine(sum.Amount);
        Money none = default(Money);
        Console.WriteLine(none.Amount + (long)none.Count);
        Money[] wallet = new Money[3];
        wallet[1] = sum;
        wallet[2].Amount = wallet[1].Amount - 1;
        wallet[2].Count += 0x100000000UL;
        Change(ref wallet[2].Amount, 1);
        Console.WriteLine(wallet[0].Amount);
        Console.WriteLine(wallet[2].Amount);
        Console.WriteLine(wallet[2].Count);

        Holder<long> holder = new Holder<long>(-0x100000000L, 3);
        Console.WriteLine(holder.Swap(5));
        Console.WriteLine(holder.Value);
        Console.WriteLine(holder.Values[2]);
        Console.WriteLine(holder.Values.Length);
        Holder<ulong> unsigned = new Holder<ulong>(ulong.MaxValue, 2);
        unsigned.Values[1]++;
        unsigned.Value /= 3;
        Console.WriteLine(unsigned.Values[0]);
        Console.WriteLine(unsigned.Values[1]);
        Console.WriteLine(unsigned.Value);

        long defaulted = default(long);
        ulong zero = default(ulong);
        Console.WriteLine(defaulted + (long)zero);
    }

    private static long Total(long[] values)
    {
        long total = 0;
        foreach (long value in values) total += value;
        return total;
    }

    private static void Arrays()
    {
        Console.WriteLine("-- arrays");
        long[] values = new long[5];
        Console.WriteLine(values.Length);
        Console.WriteLine(values[4]);
        for (int i = 0; i < values.Length; i++) values[i] = (1L << (i * 15)) - i;
        Console.WriteLine(Total(values));
        values[1] += 0x100000000L;
        values[2]++;
        values[3] <<= 3;
        values[4] = -values[4];
        --values[0];
        Console.WriteLine(values[0]);
        Console.WriteLine(values[1]);
        Console.WriteLine(values[2]);
        Console.WriteLine(values[3]);
        Console.WriteLine(values[4]);
        Console.WriteLine(values[1]++);
        Console.WriteLine(values[1]--);
        Change(ref values[3], 7);
        Console.WriteLine(values[3]);
        int index = 0;
        values[index++] = values[index] + 1;
        values[index++] += index;
        Console.WriteLine(index);
        Console.WriteLine(values[0]);
        Console.WriteLine(values[1]);
        values[Note("index", 2)] += Note("value", 5) + values[Note("other", 3)];
        Console.WriteLine(values[2]);
        Console.WriteLine(trace);

        ulong[] masks = { 1, 0xFFFFFFFFUL, 0x100000000UL, ulong.MaxValue, 0x8000000000000000UL };
        ulong all = 0;
        foreach (ulong mask in masks) all ^= mask;
        Console.WriteLine(all);
        Console.WriteLine(masks.Length);
        Exchange(ref masks[0], ref masks[4]);
        Console.WriteLine(masks[0]);
        Console.WriteLine(masks[4]);
        long low;
        Make(out low, out masks[2], -2);
        Console.WriteLine(low);
        Console.WriteLine(masks[2]);

        long[] copy = new long[8];
        Array.Copy(values, copy, values.Length);
        Array.Copy(values, 1, copy, 5, 3);
        Console.WriteLine(Total(copy));
        Array.Copy(copy, 0, copy, 2, 5);
        Console.WriteLine(Total(copy));
        Console.WriteLine(copy[2] == values[0] && copy[6] == values[4]);
        Array untyped = copy;
        Console.WriteLine(untyped.Length);
        object asObject = masks;
        Console.WriteLine(((ulong[])asObject).Length);
        Console.WriteLine(asObject is ulong[]);
        Console.WriteLine((object)copy is long[]);

        long[][] rows = new long[3][];
        for (int i = 0; i < rows.Length; i++)
        {
            rows[i] = new long[i + 1];
            for (int j = 0; j <= i; j++) rows[i][j] = (long)((ulong)i << (j * 31));
        }
        rows[2][2] += rows[1][1];
        Console.WriteLine(rows[2][2]);
        Console.WriteLine(rows[2].Length + rows.Length);
        long[] empty = new long[0];
        Console.WriteLine(empty.Length + Total(empty));

        // A table that is searched and sorted.
        ulong[] table = new ulong[64];
        for (int i = 0; i < table.Length; i++) table[i] = Operand();
        for (int i = 1; i < table.Length; i++)
        {
            ulong value = table[i];
            int j = i - 1;
            while (j >= 0 && table[j] > value)
            {
                table[j + 1] = table[j];
                j--;
            }
            table[j + 1] = value;
        }
        bool sorted = true;
        ulong folded = 0;
        for (int i = 0; i < table.Length; i++)
        {
            if (i > 0 && table[i - 1] > table[i]) sorted = false;
            folded = folded * 31 + table[i];
        }
        Console.WriteLine(sorted);
        Console.WriteLine(folded);
        Console.WriteLine(table[0]);
        Console.WriteLine(table[63]);
    }

    private static string Name(long value)
    {
        switch (value)
        {
            case 0: return "zero";
            case 1: return "one";
            case -1: return "minus one";
            case 0x100000000L: return "two to the 32";
            case 0x100000001L: return "two to the 32 and one";
            case long.MaxValue: return "max";
            case long.MinValue: return "min";
            default: return "other";
        }
    }

    private static int Small(ulong value)
    {
        int result = 0;
        switch (value)
        {
            case 1:
            case 2:
                result = 12;
                break;
            case 3:
                result = 3;
                break;
            case 4000000000:
                result = 4;
                break;
            default:
                result = -1;
                break;
        }
        return result;
    }

    private static int Narrow(long value)
    {
        switch (value)
        {
            case 1: return 1;
            case -2: return 2;
            case 2147483647: return 3;
            case -2147483648: return 4;
        }
        return 0;
    }

    private static void Enumerations()
    {
        Console.WriteLine("-- switches and enumerations");
        Console.WriteLine(Name(0));
        Console.WriteLine(Name(1));
        Console.WriteLine(Name(-1));
        Console.WriteLine(Name(0x100000000L));
        Console.WriteLine(Name(0x100000001L));
        Console.WriteLine(Name(long.MaxValue));
        Console.WriteLine(Name(long.MinValue));
        Console.WriteLine(Name(0x200000000L));
        Console.WriteLine(Name(0x200000001L));
        Console.WriteLine(Name(-0x100000000L));
        Console.WriteLine(Small(1) + Small(2) + Small(3) + Small(4000000000));
        Console.WriteLine(Small(0x100000001UL) + Small(0x100000003UL) + Small(ulong.MaxValue));
        Console.WriteLine(Narrow(1) + Narrow(-2) * 10 + Narrow(2147483647) * 100 + Narrow(-2147483648) * 1000);
        Console.WriteLine(Narrow(0x100000001L) + Narrow(0xFFFFFFFEL) + Narrow(0x17FFFFFFFL) + Narrow(0x80000000L) + Narrow(-0x100000002L));

        Size size = Size.Wide;
        Console.WriteLine((long)size);
        Console.WriteLine((long)Size.Huge);
        Console.WriteLine((long)Size.Negative);
        Console.WriteLine(size == Size.Wide);
        Console.WriteLine(size != Size.Small);
        Console.WriteLine(size > Size.Small);
        Console.WriteLine(Size.Negative < Size.None);
        size = (Size)((long)size + 1);
        Console.WriteLine((long)size);
        size++;
        Console.WriteLine((long)size);
        size = (Size)(-5000000000L);
        Console.WriteLine(size == Size.Negative);
        switch (size)
        {
            case Size.Wide:
                Console.WriteLine("wide");
                break;
            case Size.Negative:
                Console.WriteLine("negative");
                break;
            default:
                Console.WriteLine("something else");
                break;
        }
        Size[] sizes = { Size.Huge, Size.None, Size.Negative };
        long total = 0;
        foreach (Size each in sizes) total += (long)each;
        Console.WriteLine(total);
        Console.WriteLine(sizes.Length);
        Console.WriteLine(unchecked((int)Size.Huge));

        Bits bits = Bits.Low | Bits.High;
        Console.WriteLine((ulong)bits);
        Console.WriteLine((bits & Bits.High) != 0);
        Console.WriteLine((bits & Bits.Middle) != 0);
        bits |= Bits.Middle;
        bits &= ~Bits.Low;
        Console.WriteLine((ulong)bits);
        bits ^= Bits.High;
        Console.WriteLine((ulong)bits);
        Console.WriteLine((ulong)~bits);
        object boxed = Size.Wide;
        Console.WriteLine((long)(Size)boxed);
        Console.WriteLine(boxed.Equals(Size.Wide));
        Console.WriteLine(boxed.Equals(Size.Small));
    }

    private static void Boxes()
    {
        Console.WriteLine("-- boxes");
        object a = 0x100000000L;
        object b = 0x100000000L;
        object c = 0x100000000UL;
        object d = 1L;
        Console.WriteLine((long)a + 1);
        Console.WriteLine((ulong)c - 1);
        Console.WriteLine(a.Equals(b));
        Console.WriteLine(a.Equals(c));
        Console.WriteLine(a.Equals(d));
        Console.WriteLine(a.Equals(1));
        Console.WriteLine(d.Equals(1L));
        Console.WriteLine(a == b);
        Console.WriteLine(a is long);
        Console.WriteLine(a is ulong);
        Console.WriteLine(c is ulong);
        Console.WriteLine(a is int);
        Console.WriteLine(a.ToString() + c.ToString());
        Console.WriteLine(a.GetHashCode() == 0x100000000L.GetHashCode());
        object[] mixed = { long.MinValue, ulong.MaxValue, 5, "text", 0x7FFFFFFFFFFFFFFFL };
        long total = 0;
        foreach (object each in mixed)
        {
            if (each is long) total += (long)each;
            else if (each is ulong) total += (long)((ulong)each >> 60);
            else if (each is int) total += (int)each;
        }
        Console.WriteLine(total);
        long value = 7;
        object boxed = value;
        value++;
        Console.WriteLine((long)boxed);
        Console.WriteLine(value);
    }

    private static (long quotient, long remainder) Divide(long a, long b)
    {
        return (a / b, a % b);
    }

    private static void Tuples()
    {
        Console.WriteLine("-- tuples");
        (long quotient, long remainder) result = Divide(long.MaxValue, 1000000007);
        Console.WriteLine(result.quotient);
        Console.WriteLine(result.remainder);
        (long q, long r) = Divide(-0x100000000L, 3);
        Console.WriteLine(q);
        Console.WriteLine(r);
        (ulong, long) pair = (ulong.MaxValue, long.MinValue);
        (ulong, long) same = (ulong.MaxValue, long.MinValue);
        Console.WriteLine(pair == same);
        same.Item2++;
        Console.WriteLine(pair != same);
        Console.WriteLine(same.Item2);
        (long, long) swapped = (1, 0x100000000L);
        (swapped.Item1, swapped.Item2) = (swapped.Item2, swapped.Item1);
        Console.WriteLine(swapped.Item1);
        Console.WriteLine(swapped.Item2);
        (int, long) widened = (5, 6);
        (long, long) wide = widened;
        Console.WriteLine(wide.Item1 << 40);
        long x = 1, y = 0x200000000L;
        (x, y) = (y, x);
        Console.WriteLine(x);
        Console.WriteLine(y);
    }

    private static long Guarded(long value, int mode)
    {
        try
        {
            if (mode == 1) throw new InvalidOperationException("thrown");
            if (mode == 2) return (long)((ulong)value * 3);
            value += 0x100000000L;
        }
        catch (InvalidOperationException)
        {
            return -value;
        }
        finally
        {
            Account.Shared = (long)((ulong)Account.Shared + (ulong)value);
        }
        return value;
    }

    private static ulong Finally(ulong value)
    {
        try
        {
            return value + Twice(value);
        }
        finally
        {
            Account.Shared = Pass(-1);
        }
    }

    private static long Nested(long value)
    {
        long result = 0;
        for (int i = 0; i < 4; i++)
        {
            try
            {
                try
                {
                    if (i == 1) continue;
                    if (i == 3) return result + value;
                    result += value << i;
                }
                finally
                {
                    result++;
                }
            }
            finally
            {
                result += 0x100000000L;
            }
        }
        return result;
    }


    private static long Used(long value)
    {
        using (Resource resource = new Resource())
        {
            resource.Uses = value + 1;
            return resource.Uses * 2;
        }
    }

    private static long Thrower(long value)
    {
        if (value > 0x100000000L) throw new ArgumentException("too wide");
        return value;
    }

    private static void Tries()
    {
        Console.WriteLine("-- try");
        Account.Shared = 0;
        Console.WriteLine(Guarded(5, 0));
        Console.WriteLine(Account.Shared);
        Console.WriteLine(Guarded(5, 1));
        Console.WriteLine(Account.Shared);
        Console.WriteLine(Guarded(0x7FFFFFFFFFFFFFFFL, 2));
        Console.WriteLine(Account.Shared);
        Console.WriteLine(Finally(0x5555555555555555UL));
        Console.WriteLine(Account.Shared);
        Console.WriteLine(Nested(0x10000000L));
        Console.WriteLine(Used(0xFFFFFFFFL));
        Console.WriteLine(Account.Shared);
        long kept = 0x123456789L;
        try
        {
            kept = Thrower(kept) + Thrower(kept * 2);
            Console.WriteLine("not reached");
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            kept++;
        }
        finally
        {
            kept <<= 4;
        }
        Console.WriteLine(kept);
    }

    private static void Atomic()
    {
        Console.WriteLine("-- interlocked");
        long value = 0xFFFFFFFFL;
        Console.WriteLine(Interlocked.Increment(ref value));
        Console.WriteLine(Interlocked.Decrement(ref value));
        Console.WriteLine(Interlocked.Add(ref value, 0x7FFFFFFF00000001L));
        Console.WriteLine(Interlocked.Add(ref value, 1));
        Console.WriteLine(Interlocked.Exchange(ref value, -5));
        Console.WriteLine(value);
        Console.WriteLine(Interlocked.CompareExchange(ref value, 0x100000000L, -5));
        Console.WriteLine(value);
        Console.WriteLine(Interlocked.CompareExchange(ref value, 1, -5));
        Console.WriteLine(value);
        Console.WriteLine(Interlocked.CompareExchange(ref value, 1, 0x200000000L));
        Console.WriteLine(Interlocked.Read(ref value));
        Account.Shared = long.MaxValue;
        Console.WriteLine(Interlocked.Increment(ref Account.Shared));
        Console.WriteLine(Account.Shared);
        Account account = new Account(-1);
        Console.WriteLine(Interlocked.Increment(ref account.Balance));
        Console.WriteLine(Interlocked.Decrement(ref account.Balance));
        Console.WriteLine(Interlocked.Add(ref account.Balance, -0x100000000L));
        long[] slots = new long[3];
        Console.WriteLine(Interlocked.Add(ref slots[1], 0x100000000L));
        Console.WriteLine(Interlocked.Exchange(ref slots[1], Interlocked.Decrement(ref slots[2])));
        Console.WriteLine(slots[0] + slots[1] + slots[2]);
    }

    public static void Main()
    {
        Arithmetic();
        Sums();
        Division();
        Shifts();
        Comparisons();
        Conversions();
        Text();
        Hashes();
        Calls();
        Places();
        Arrays();
        Enumerations();
        Boxes();
        Tuples();
        Tries();
        Atomic();
    }
}

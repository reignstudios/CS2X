using System;

// Conversions between 64-bit integers and floating point that must round as .NET does.
// They are not in Tests/Apps/Long, which every C compiler of every platform builds: two older
// Visual C++ compilers give other results for them (the one for win-xp-x64 rounds a ulong of
// 2^63 or more twice, the one for Windows 7 drops a conversion to double and back). DOCS.md has
// both under "Runtime differences from .NET".
public static class Program
{
    private static ulong state = 88172645463325252UL;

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

    // Functions, so that no conversion is done at compile time.
    private static double AsDouble(long value) => value;
    private static double AsDoubleU(ulong value) => value;
    private static float AsFloatU(ulong value) => value;
    private static long AsLong(double value) => (long)value;
    private static ulong AsULong(double value) => (ulong)value;
    private static ulong AsULongF(float value) => (ulong)value;

    public static int Main()
    {
        // A ulong of 2^63 or more to double: 53 bits are kept, and a half goes to the even neighbour.
        Console.WriteLine(AsDoubleU(0x8000000000000401UL) == 9223372036854777856.0);
        Console.WriteLine(AsDoubleU(0x8000000000000400UL) == 9223372036854775808.0);
        Console.WriteLine(AsDoubleU(0x8000000000000C00UL) == 9223372036854779904.0);
        Console.WriteLine(AsDoubleU(0x8000000000000BFFUL) == 9223372036854777856.0);
        Console.WriteLine(AsDoubleU(0xFFFFFFFFFFFFF401UL) == 18446744073709549568.0);
        Console.WriteLine(AsULong(AsDoubleU(0x8000000000000401UL)));
        Console.WriteLine(AsULong(AsDoubleU(0x8000000000000400UL)));
        Console.WriteLine(AsULong(AsDoubleU(0x8000000000000C00UL)));
        Console.WriteLine(AsULong(AsDoubleU(0xC000000000000201UL)));
        Console.WriteLine(AsULong(AsDoubleU(0xFFFFFFFFFFFFF3FFUL)));

        // To float: 24 bits are kept, rounded once and not by way of a double.
        Console.WriteLine(AsULongF(AsFloatU(0x8000008000000001UL)));
        Console.WriteLine(AsULongF(AsFloatU(0x8000008000000000UL)));
        Console.WriteLine(AsULongF(AsFloatU(0x8000007FFFFFFFFFUL)));
        Console.WriteLine(AsULongF(AsFloatU(0xFFFFFF7FFFFFFFFFUL)));
        Console.WriteLine(AsULongF(AsFloatU(0xFFFFFE8000000001UL)));
        Console.WriteLine(AsULongF(AsFloatU(0xC000004000000001UL)));

        // To double and straight back: what does not fit in 53 bits is rounded, not kept.
        Console.WriteLine(AsLong(AsDouble(9007199254740993L)));
        Console.WriteLine(AsLong(AsDouble(-9007199254740995L)));
        Console.WriteLine(AsLong(AsDouble(1145566865361604744L)));
        Console.WriteLine(AsULong(AsDoubleU(2675162430987752973UL)));
        long big = 1145566865361604744L;
        ulong bigUnsigned = 9223372036854773889UL;
        Console.WriteLine((long)(double)big);
        Console.WriteLine((ulong)(double)bigUnsigned);
        Console.WriteLine((long)(double)big == big);
        Console.WriteLine((ulong)(double)bigUnsigned == bigUnsigned);

        long doubles = 0;
        ulong unsignedDoubles = 0, highDoubles = 0, highFloats = 0;
        int same = 0;
        for (int k = 0; k < 20000; k++)
        {
            ulong raw = Operand();
            long signed = (long)raw >> 1;
            ulong unsigned = raw >> 1;
            ulong high = (raw >> 2) | 0x8000000000000000UL;
            doubles = doubles * 31 + (long)(double)signed;
            unsignedDoubles = unsignedDoubles * 31 + (ulong)(double)unsigned;
            highDoubles = highDoubles * 31 + (ulong)(double)high;
            highFloats = highFloats * 31 + (ulong)(float)high;
            if ((long)(double)signed == signed) same++;
            if ((ulong)(double)high == high) same++;
        }
        Console.WriteLine(doubles);
        Console.WriteLine(unsignedDoubles);
        Console.WriteLine(highDoubles);
        Console.WriteLine(highFloats);
        Console.WriteLine(same);
        return 0;
    }
}

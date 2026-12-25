using System;

// A 64-bit integer as a float is the float nearest to it, and of two that are equally near the
// even one: rounded once, also where a double in between would round a second time. Visual C++
// before Visual Studio 2022 rounds twice in places (cs2x_runtime.h, "A 64-bit integer as a
// float"), which is why the conversion is a function of the runtime there.
public static class Program
{
    private static float OfLong(long value) { return value; }
    private static float OfULong(ulong value) { return value; }
    private static long Back(float value) { return (long)value; }
    private static ulong BackU(float value) { return (ulong)value; }
    private static float Same(float value) { return value; }

    public static void Main()
    {
        // Numbers the C compiler knows: it may compute these itself.
        Console.WriteLine(Back(OfLong(0x20000020000001L)));
        Console.WriteLine(Back(OfLong(0x20000020000000L)));
        Console.WriteLine(Back(OfLong(0x2000001FFFFFFFL)));
        Console.WriteLine(Back(OfLong(0x20000060000000L)));
        Console.WriteLine(Back(OfLong(-0x20000020000001L)));
        Console.WriteLine(Back(OfLong(0x4000008000000001L)));
        Console.WriteLine(Back(OfLong(0x7FFFFF4000000000L)));
        Console.WriteLine(Back(OfLong(0x7FFFFFBFFFFFFFFFL)));
        Console.WriteLine(Back(OfLong(0x100000180000001L)));
        Console.WriteLine(Back(OfLong(16777217L)));
        Console.WriteLine(Back((float)0x20000020000001L + 0f));
        Console.WriteLine(BackU(OfULong(0x8000008000000001UL)));
        Console.WriteLine(BackU(OfULong(0x8000008000000000UL)));
        Console.WriteLine(BackU(OfULong(0x8000018000000000UL)));
        Console.WriteLine(BackU(OfULong(0xFFFFFF7FFFFFFFFFUL)));
        Console.WriteLine(BackU(OfULong(0xC000004000000001UL)));
        Console.WriteLine(BackU(OfULong(0xC00000C000000000UL)));
        Console.WriteLine(BackU(OfULong(0x20000020000001UL)));

        // The same numbers where it does not know them.
        long[] signed = new long[]
        {
            0x20000020000001L, 0x20000020000000L, 0x2000001FFFFFFFL, 0x20000060000000L, -0x20000020000001L,
            0x4000008000000001L, 0x7FFFFF4000000000L, 0x7FFFFFBFFFFFFFFFL, 0x100000180000001L, 16777217L
        };
        ulong[] unsigned = new ulong[]
        {
            0x8000008000000001UL, 0x8000008000000000UL, 0x8000018000000000UL, 0xFFFFFF7FFFFFFFFFUL,
            0xC000004000000001UL, 0xC00000C000000000UL, 0x20000020000001UL
        };
        for (int i = 0; i < signed.Length; i++) Console.WriteLine(Back(OfLong(signed[i])));
        for (int i = 0; i < unsigned.Length; i++) Console.WriteLine(BackU(OfULong(unsigned[i])));

        // And many numbers of every size, each as a signed, a negative and an unsigned one.
        ulong seed = 0x9E3779B97F4A7C15UL;
        ulong sum = 0;
        float[] cells = new float[1];
        for (int k = 0; k < 200000; k++)
        {
            seed = seed * 6364136223846793005UL + 1442695040888963407UL;
            for (int shift = 0; shift < 64; shift += 7)
            {
                ulong raw = (seed >> shift) & 0xFFFFFEFFFFFFFFFFUL;
                long half = (long)(raw >> 1);
                sum = sum * 31 + BackU(OfULong(raw));
                sum = sum * 31 + (ulong)Back(OfLong(half));
                sum = sum * 31 + (ulong)Back(OfLong(-half));
                sum = sum * 31 + (ulong)Back(1f * half + 0f);

                // Every place C# converts without a cast: a new variable, "+=", an element, an argument.
                float stored = half;
                float added = 0f;
                added += half;
                cells[0] = raw;
                sum = sum * 31 + (ulong)Back(stored);
                sum = sum * 31 + (ulong)Back(added);
                sum = sum * 31 + BackU(cells[0]);
                sum = sum * 31 + (ulong)Back(Same(-half));
            }
        }
        Console.WriteLine(sum);
    }
}

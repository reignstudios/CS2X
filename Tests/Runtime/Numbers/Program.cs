using System;

// What the numbers of a target do where a number of C# leaves the range of its type, and how a
// program asks for the value of C# by hand (SPEC.md, "Numbers on each target").
//
// No target makes its numbers overflow as those of C# do. Java has integers of the same
// sizes, so it prints what .NET prints (dotnet.txt, expected.txt). On the JavaScript target
// an int wraps around, because that is the fast form of a number there, and a uint, a byte,
// a short and a float are the number as it is (expected.js.txt). On the Python target every
// integer is the number as it is, and a float is a double (expected.python.txt). C has the
// integers of C# as well, but a signed integer that leaves its range and a shift count
// outside the width of its type are undefined behaviour there: the first part has no
// expected output on C, and the C tests build the program without it (BY_HAND_ONLY, the
// project Tests/Runtime/NumbersByHand).
//
// The first part prints the numbers as they come. The second part does each computation by
// hand: with the cast or the mask that brings the value into the range of its type, and a
// signed one on the unsigned type, which wraps around on every target. It prints the same on
// every target and on .NET. The third part does that for float, which every target but
// Python follows.
public sealed class Cell
{
    public byte Level = 250;
    public sbyte Small = 120;
    public short Depth = 32760;
    public ushort Word = 65530;
    public char Letter = (char)65530;
    public int Count = 2147483640;
    public uint Bits = 4294967290u;
    public long Wide = 9223372036854775800L;
    public ulong Mask = 18446744073709551610UL;
    public float Ratio = 0.1f;
}

public static class Program
{
    private static int one = 1;
    private static int ten = 10;
    private static float three = 3f;
    private static int[] numbers = { 3, 1, 4, 1, 5, 9, 2, 6, 5, 3, 5, 8, 9, 7, 9, 3 };

    private static void AsItIs()
    {
        Console.WriteLine("-- as it is");
        Cell cell = new Cell();

        Console.WriteLine("int");
        int max = int.MaxValue;
        int min = int.MinValue;
        Console.WriteLine(max + one);
        Console.WriteLine(min - one);
        Console.WriteLine(max * ten);
        Console.WriteLine(-min);
        cell.Count += ten;
        Console.WriteLine(cell.Count);
        max++;
        Console.WriteLine(max);

        Console.WriteLine("uint");
        uint none = 0;
        uint all = uint.MaxValue;
        Console.WriteLine(none - 1);
        Console.WriteLine(all + 1);
        Console.WriteLine(all * 3);
        cell.Bits += 10;
        Console.WriteLine(cell.Bits);
        none--;
        Console.WriteLine(none);
        Console.WriteLine(none / 2);

        Console.WriteLine("byte, sbyte, short, ushort, char");
        cell.Level += 10;
        Console.WriteLine(cell.Level);
        cell.Small += 10;
        Console.WriteLine(cell.Small);
        cell.Depth += 10;
        Console.WriteLine(cell.Depth);
        cell.Word += 10;
        Console.WriteLine(cell.Word);
        cell.Letter += (char)10;
        Console.WriteLine((int)cell.Letter);
        byte level = 255;
        level++;
        Console.WriteLine(level);
        short depth = -32768;
        depth--;
        Console.WriteLine(depth);

        Console.WriteLine("long, ulong");
        long most = long.MaxValue;
        long least = long.MinValue;
        Console.WriteLine(most + one);
        Console.WriteLine(least - one);
        Console.WriteLine(most * ten);
        cell.Wide += ten;
        Console.WriteLine(cell.Wide);
        ulong nothing = 0;
        Console.WriteLine(nothing - 1);
        cell.Mask += 10;
        Console.WriteLine(cell.Mask);

        Console.WriteLine("shifts");
        int bit = 1;
        int far = 40;
        long wideBit = 1;
        int further = 70;
        Console.WriteLine(bit << 31);
        Console.WriteLine(bit << far);
        Console.WriteLine(1024 >> far);
        Console.WriteLine(wideBit << 63);
        Console.WriteLine(wideBit << further);

        Console.WriteLine("float");
        float third = 1f / three;
        Console.WriteLine(third);
        Console.WriteLine((double)third);
        float sum = 0f;
        for (int i = 0; i < 10; i++) sum += cell.Ratio;
        Console.WriteLine(sum);
        Console.WriteLine(sum == 1f);
        float large = 16777216f;
        Console.WriteLine(large + 1f == large);
    }

    private static void ByHand()
    {
        Console.WriteLine("-- by hand");
        Cell cell = new Cell();

        Console.WriteLine("int");
        int max = int.MaxValue;
        int min = int.MinValue;
        Console.WriteLine((int)((uint)max + (uint)one));
        Console.WriteLine((int)((uint)min - (uint)one));
        Console.WriteLine((int)((uint)max * (uint)ten));
        Console.WriteLine((int)(0 - (uint)min));
        cell.Count = (int)((uint)cell.Count + (uint)ten);
        Console.WriteLine(cell.Count);
        max = (int)((uint)max + 1);
        Console.WriteLine(max);

        Console.WriteLine("uint");
        uint none = 0;
        uint all = uint.MaxValue;
        Console.WriteLine((uint)(none - 1));
        Console.WriteLine((uint)(all + 1));
        Console.WriteLine((uint)(all * 3));
        cell.Bits = (uint)(cell.Bits + 10);
        Console.WriteLine(cell.Bits);
        none = (uint)(none - 1);
        Console.WriteLine(none);
        Console.WriteLine(none / 2);

        Console.WriteLine("byte, sbyte, short, ushort, char");
        cell.Level = (byte)(cell.Level + 10);
        Console.WriteLine(cell.Level);
        cell.Small = (sbyte)(cell.Small + 10);
        Console.WriteLine(cell.Small);
        cell.Depth = (short)(cell.Depth + 10);
        Console.WriteLine(cell.Depth);
        cell.Word = (ushort)(cell.Word + 10);
        Console.WriteLine(cell.Word);
        cell.Letter = (char)(cell.Letter + 10);
        Console.WriteLine((int)cell.Letter);
        byte level = 255;
        level = (byte)(level + 1);
        Console.WriteLine(level);
        short depth = -32768;
        depth = (short)(depth - 1);
        Console.WriteLine(depth);

        Console.WriteLine("long, ulong");
        long most = long.MaxValue;
        long least = long.MinValue;
        Console.WriteLine((long)((ulong)most + (ulong)one));
        Console.WriteLine((long)((ulong)least - (ulong)one));
        Console.WriteLine((long)((ulong)most * (ulong)ten));
        cell.Wide = (long)((ulong)cell.Wide + (ulong)ten);
        Console.WriteLine(cell.Wide);
        ulong nothing = 0;
        Console.WriteLine((ulong)(nothing - 1));
        cell.Mask = (ulong)(cell.Mask + 10);
        Console.WriteLine(cell.Mask);

        Console.WriteLine("shifts");
        int bit = 1;
        int far = 40;
        long wideBit = 1;
        int further = 70;
        Console.WriteLine((int)((uint)bit << 31));
        Console.WriteLine((int)((uint)bit << (far & 31)));
        Console.WriteLine(1024 >> (far & 31));
        Console.WriteLine((long)((ulong)wideBit << 63));
        Console.WriteLine((long)((ulong)wideBit << (further & 63)));

        Console.WriteLine("masks");
        int total = 250;
        Console.WriteLine((total + ten) & 0xFF);
        uint high = 0xFFFFFFF0u;
        Console.WriteLine((high + 32u) & 0xFFFFFFFFu);
        ulong top = 0xFFFFFFFFFFFFFFF0UL;
        Console.WriteLine((top + 32UL) & 0xFFFFFFFFFFFFFFFFUL);

        // What relies on numbers that wrap around: on the unsigned type, with a cast in each
        // step, or one at the end of a sum of products (the low bits of +, - and * do not
        // depend on the bits above them).
        Console.WriteLine("hashes and random numbers");
        int hash = 17;
        uint fnv = 2166136261u;
        ulong state = 88172645463325252UL;
        long folded = 0;
        uint rotated = 0x9E3779B9u;
        for (int round = 0; round < 1000; round++)
        {
            for (int i = 0; i < numbers.Length; i++)
            {
                hash = (int)((uint)hash * 31 + (uint)numbers[i]);
                fnv = (uint)((fnv ^ (uint)numbers[i]) * 16777619u);
                state = (ulong)(state * 6364136223846793005UL + 1442695040888963407UL);
                folded = (long)((ulong)folded * 1000003UL + (state >> 33));
                rotated = (uint)((rotated << 7) | (rotated >> 25));
                rotated = (uint)(rotated + fnv);
            }
        }
        Console.WriteLine(hash);
        Console.WriteLine(fnv);
        Console.WriteLine(state);
        Console.WriteLine(folded);
        Console.WriteLine(rotated);

        // One cast at the end of a long sum: 16 products of numbers below 2^31.
        long exact = 0;
        uint wrapped = 0;
        for (int i = 0; i < numbers.Length; i++)
        {
            int factor = 2147483000 + i;
            exact += (long)factor * numbers[i];
            wrapped += (uint)factor * (uint)numbers[i];
        }
        Console.WriteLine((int)exact);
        Console.WriteLine((int)wrapped);
    }

    // A cast to float gives a number a float can hold on every target but Python, where a
    // float is a double and stays one.
    private static void FloatByHand()
    {
        Console.WriteLine("-- float by hand");
        Cell cell = new Cell();
        float third = (float)(1.0 / three);
        Console.WriteLine(third);
        Console.WriteLine((double)third);
        float sum = 0f;
        for (int i = 0; i < 10; i++) sum = (float)((double)sum + cell.Ratio);
        Console.WriteLine(sum);
        float large = 16777216f;
        Console.WriteLine((float)((double)large + 1.0) == large);
    }

    public static void Main()
    {
#if !BY_HAND_ONLY
        AsItIs();
#endif
        ByHand();
        FloatByHand();
    }
}
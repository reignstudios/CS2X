using System;

// Sums and differences of int and uint, in every place a value is read from: a local, an
// argument, a field, an element, the result of a call. expected.txt is what .NET 10 prints,
// and what Java prints, whose integers wrap around as those of C# do. The program is not run
// on the C target: a sum of int that leaves its range is undefined behaviour there, and that
// is what this program is about (TestEnvironment.NotForC).
//
// The JavaScript emitter writes what is read as a 32-bit integer ("x | 0") in a sum or a
// difference of int, which is what makes them fast in an engine (JSEmitter.Expressions.cs,
// Int32Operand); JSTargetTests looks at that form in the functions of this program. So an
// int wraps around there, and a uint does not (expected.js.txt). On the Python target no
// integer does (expected.python.txt). What the program carries from one round to the next
// (the random numbers and the totals) it casts by hand, so those stay in their range on every
// target (DOCS.md, "Numbers on each target").
public sealed class Counter
{
    public int Value;
    public uint Bits;
}

public static class Program
{
    private static uint state = 2463534242u;

    private static uint Next()
    {
        state = (uint)(state ^ (state << 13));
        state ^= state >> 17;
        state = (uint)(state ^ (state << 5));
        return state;
    }

    private static int Add(int a, int b)
    {
        return a + b;
    }

    private static int Subtract(int a, int b)
    {
        return a - b;
    }

    private static uint AddUnsigned(uint a, uint b)
    {
        return a + b;
    }

    private static uint SubtractUnsigned(uint a, uint b)
    {
        return a - b;
    }

    private static int Mixed(int a, int b)
    {
        return a * 31 + b - (a >> 3);
    }

    private static int Elements(int[] values, int at)
    {
        return values[at] + values[at + 1];
    }

    private static int Calls(int a)
    {
        return Add(a, a) + Subtract(a, 1);
    }

    private static void Step(Counter counter, int by)
    {
        counter.Value += by;
        counter.Value++;
        counter.Bits -= 5u;
        counter.Bits--;
    }

    private static int Count(int from)
    {
        int n = from;
        int before = n++;
        int after = --n;
        return before + after + n;
    }

    public static int Main()
    {
        // The ends of the ranges.
        Console.WriteLine(Add(int.MaxValue, 1));
        Console.WriteLine(Add(int.MinValue, int.MinValue));
        Console.WriteLine(Add(int.MaxValue, int.MaxValue));
        Console.WriteLine(Subtract(int.MinValue, 1));
        Console.WriteLine(Subtract(0, int.MinValue));
        Console.WriteLine(Subtract(int.MaxValue, int.MinValue));
        Console.WriteLine(AddUnsigned(uint.MaxValue, 1u));
        Console.WriteLine(AddUnsigned(uint.MaxValue, uint.MaxValue));
        Console.WriteLine(AddUnsigned(2147483648u, 2147483648u));
        Console.WriteLine(AddUnsigned(2147483647u, 1u));
        Console.WriteLine(SubtractUnsigned(0u, 1u));
        Console.WriteLine(SubtractUnsigned(1u, uint.MaxValue));
        Console.WriteLine(SubtractUnsigned(2147483648u, 1u));
        Console.WriteLine(Mixed(int.MaxValue, int.MaxValue));
        Console.WriteLine(Mixed(int.MinValue, -1));
        Console.WriteLine(Calls(int.MaxValue));
        Console.WriteLine(Calls(int.MinValue));
        Console.WriteLine(Count(int.MaxValue));
        Console.WriteLine(Count(int.MinValue));

        int[] values = { int.MaxValue, 1, int.MinValue, -1, 2147483600 };
        Console.WriteLine(Elements(values, 0));
        Console.WriteLine(Elements(values, 2));
        values[4] += 100;
        values[3] -= int.MaxValue;
        values[3] -= 2;
        Console.WriteLine(values[4]);
        Console.WriteLine(values[3]);

        Counter counter = new Counter();
        counter.Value = int.MaxValue - 3;
        counter.Bits = 3u;
        Step(counter, 3);
        Console.WriteLine(counter.Value);
        Console.WriteLine(counter.Bits);
        Step(counter, int.MinValue);
        Console.WriteLine(counter.Value);
        Console.WriteLine(counter.Bits);

        // Random operands of every size, in every place.
        int sum = 0, difference = 0, mixed = 0;
        uint unsignedSum = 0, unsignedDifference = 0;
        int[] cells = new int[8];
        for (int k = 0; k < 20000; k++)
        {
            uint raw = Next();
            int shift = (int)(Next() & 31u);
            int a = (int)raw >> shift;
            int b = (int)Next();
            uint ua = raw >> shift;
            uint ub = Next();
            sum = (int)(sum * 31 + Add(a, b));
            difference = (int)(difference * 31 + Subtract(a, b));
            mixed = (int)(Mixed(mixed, a) + Calls(b));
            unsignedSum = (uint)(unsignedSum * 31u + AddUnsigned(ua, ub));
            unsignedDifference = (uint)(unsignedDifference * 31u + SubtractUnsigned(ua, ub));
            cells[k & 7] += a;
            cells[(k + 3) & 7] -= b;
            counter.Value -= a;
            counter.Bits += ub;
            sum += Count(a);
        }
        Console.WriteLine(sum);
        Console.WriteLine(difference);
        Console.WriteLine(mixed);
        Console.WriteLine(unsignedSum);
        Console.WriteLine(unsignedDifference);
        Console.WriteLine(counter.Value);
        Console.WriteLine(counter.Bits);
        for (int k = 0; k < 7; k++) Console.WriteLine(Elements(cells, k));
        return 0;
    }
}

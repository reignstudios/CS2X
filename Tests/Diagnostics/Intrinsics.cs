using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

// The immediate operand of an instruction is part of the instruction, so the argument for it
// ([ConstantExpected] on the parameter of an intrinsics class) has to be a constant. .NET
// takes any value and picks the instruction while the program runs.
public static class Program
{
    private const byte Reversed = 27;

    private static Vector128<int> Shuffled(Vector128<int> value, byte control)
    {
        return Sse2.Shuffle(value, control); // expect: CS2X2001
    }

    public static void Main()
    {
        Vector128<int> value = Vector128.Create(new int[] { 1, 2, 3, 4 }, 0);
        if (!Sse2.IsSupported) return;

        Console.WriteLine(Sse2.Shuffle(value, 27).ToString());
        Console.WriteLine(Sse2.Shuffle(value, Reversed).ToString());
        Console.WriteLine(Sse2.Shuffle(value, (byte)(Reversed | 64)).ToString());
        Console.WriteLine(Shuffled(value, 27).ToString());

        byte bytes = 4;
        Console.WriteLine(Sse2.ShiftLeftLogical128BitLane(value, bytes).ToString()); // expect: CS2X2001
        Console.WriteLine(Sse2.ShiftLeftLogical128BitLane(value, 4).ToString());

        // The count of a shift of the elements is no part of the instruction: it is any value.
        byte count = 3;
        Console.WriteLine(Sse2.ShiftLeftLogical(value, count).ToString());
        Console.WriteLine(Sse2.ShiftLeftLogical(value, Vector128.Create(new int[] { count, 0, 0, 0 }, 0)).ToString());
    }
}

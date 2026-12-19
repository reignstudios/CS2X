using System;

// An exception nothing catches ends the program, as on every runtime: its text is reported,
// and what the program had allocated goes with the program.

static class Program
{
    static int Half(int value)
    {
        if ((value & 1) != 0) throw new ArgumentException("odd");
        return value / 2;
    }

    static void Main()
    {
        Console.WriteLine(Half(8));
        int[] kept = new int[8];
        kept[0] = Half(7);
        Console.WriteLine("not reached");
        GC.Free(kept);
    }
}

using System;

// The Micro runtime has no catch: a throw reports the exception and ends the program, and what
// the program had allocated goes with the program. The message is made for the exception,
// which keeps it.

static class Program
{
    static int Half(int value)
    {
        if ((value & 1) != 0) throw new ArgumentException("odd: " + value);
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

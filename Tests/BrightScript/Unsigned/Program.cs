using System;

// The unsigned integers of the BrightScript target (DOCS.md, "Numbers on each target").
// BrightScript has two integers, both signed: Integer (32 bits) and LongInteger (64 bits).
//
// A uint is a LongInteger. Every value of a uint fits, so it is compared, divided and printed
// as in .NET; it does not wrap around at 32 bits by itself, and a cast brings it back.
//
// A ulong is a LongInteger as well, and nothing wider exists. Its bits are those of .NET, so
// +, -, *, &, |, ^, <<, >> and == are right. A value from 2^63 up is a negative number to
// BrightScript: it prints as one, it compares below every smaller value, and it is divided
// and converted to a double as one.
//
// expected.txt is what the target prints, dotnet.txt what .NET prints.
static class Program
{
    static uint one = 1;
    static ulong two = 2;

    static void Main()
    {
        Console.WriteLine("uint");
        uint all = uint.MaxValue;
        uint none = 0;
        Console.WriteLine(all);
        Console.WriteLine(all > one);
        Console.WriteLine(all / 2);
        Console.WriteLine(all % 10);
        Console.WriteLine(all >> 4);
        Console.WriteLine((double)all);
        Console.WriteLine(all + one);
        Console.WriteLine((uint)(all + one));
        Console.WriteLine(none - one);
        Console.WriteLine((uint)(none - one));
        Console.WriteLine(all * all);
        Console.WriteLine((uint)(all * all));
        Console.WriteLine(all << 4);
        Console.WriteLine((uint)(all << 4));
        Console.WriteLine(~none);
        Console.WriteLine((all ^ one) & 0xFFu);

        Console.WriteLine("ulong below 2^63");
        ulong most = 0x7FFFFFFFFFFFFFFFUL;
        Console.WriteLine(most);
        Console.WriteLine(most > two);
        Console.WriteLine(most / 3);
        Console.WriteLine(most % 10);
        Console.WriteLine(most >> 60);

        Console.WriteLine("ulong from 2^63 up");
        ulong big = most + one;
        ulong max = ulong.MaxValue;
        Console.WriteLine(big);
        Console.WriteLine(max);
        Console.WriteLine(big > two);
        Console.WriteLine(max > big);
        Console.WriteLine(big == 0x8000000000000000UL);
        Console.WriteLine(big / two);
        Console.WriteLine(big % 10);
        Console.WriteLine(max / two);
        Console.WriteLine(big >> 1);
        Console.WriteLine(max >> 60);
        Console.WriteLine(big + big);
        Console.WriteLine(max + two);
        Console.WriteLine(max * two == max - 1);
        Console.WriteLine((max & 0xFF00UL) | 0xFUL);
        Console.WriteLine((double)big > 0.0);
        Console.WriteLine((long)max);
        Console.WriteLine((uint)max);
        Console.WriteLine((byte)big);
    }
}

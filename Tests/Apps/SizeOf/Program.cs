using System;

// "sizeof" of a primitive type is a constant of C#, so it is the same number on every target,
// also where the target keeps the value in something of another size (a char of JavaScript, an
// int of Python). It is a constant wherever C# asks for one: a const, the length of an array, a
// case label.

public static class Program
{
    private const int HeaderSize = sizeof(int) + sizeof(short) * 2 + sizeof(byte);

    private static string Name(int size)
    {
        switch (size)
        {
            case sizeof(byte): return "one byte";
            case sizeof(short): return "two bytes";
            case sizeof(int): return "four bytes";
            case sizeof(long): return "eight bytes";
            default: return "another size";
        }
    }

    private static int Bits(int size) => size * 8;

    public static void Main()
    {
        Console.WriteLine("bool " + sizeof(bool));
        Console.WriteLine("char " + sizeof(char));
        Console.WriteLine("sbyte " + sizeof(sbyte));
        Console.WriteLine("byte " + sizeof(byte));
        Console.WriteLine("short " + sizeof(short));
        Console.WriteLine("ushort " + sizeof(ushort));
        Console.WriteLine("int " + sizeof(int));
        Console.WriteLine("uint " + sizeof(uint));
        Console.WriteLine("long " + sizeof(long));
        Console.WriteLine("ulong " + sizeof(ulong));
        Console.WriteLine("float " + sizeof(float));
        Console.WriteLine("double " + sizeof(double));
        Console.WriteLine("Int32 " + sizeof(Int32) + " System.Double " + sizeof(System.Double));

        Console.WriteLine("header " + HeaderSize);
        int[] words = new int[sizeof(long)];
        Console.WriteLine("words " + words.Length);
        int size = sizeof(double);
        Console.WriteLine(Name(size) + ", " + Name(sizeof(ushort)) + ", " + Name(HeaderSize));
        Console.WriteLine("bits " + Bits(sizeof(long)) + " " + Bits(sizeof(char)));

        long total = 0;
        for (int i = 0; i < sizeof(int); i++) total += (long)sizeof(float) << (i * 8);
        Console.WriteLine("total " + total);
    }
}

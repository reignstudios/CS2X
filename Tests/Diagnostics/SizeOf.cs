using System;

// "sizeof" of a primitive type is a constant of C#, the same number on every target, and is
// allowed wherever it is written. Every other "sizeof" is refused: of an enum, which C# has as
// a constant as well, and of a struct or a pointer, which is unsafe code in C#.

public enum Mode : byte { Off, On }

public struct Pair
{
    public int First;
    public int Second;
}

public static class Program
{
    private const int Word = sizeof(int);
    private const int ModeSize = sizeof(Mode); // expect: CS2X1011

    private static int Primitives()
    {
        return sizeof(bool) + sizeof(char) + sizeof(sbyte) + sizeof(byte) + sizeof(short) + sizeof(ushort)
            + sizeof(int) + sizeof(uint) + sizeof(long) + sizeof(ulong) + sizeof(float) + sizeof(double)
            + sizeof(Int32) + sizeof(System.Double);
    }

    public static void Main()
    {
        int[] words = new int[sizeof(long)];
        Console.WriteLine(Primitives() + Word + ModeSize + words.Length);
        Console.WriteLine(sizeof(Mode)); // expect: CS2X1011
        Console.WriteLine(sizeof(Mode) * 2 + sizeof(int)); // expect: CS2X1011

        unsafe // expect: CS2X1011
        {
            Console.WriteLine(sizeof(Pair)); // expect: CS2X1011
            Console.WriteLine(sizeof(int*)); // expect: CS2X1011
        }
    }
}

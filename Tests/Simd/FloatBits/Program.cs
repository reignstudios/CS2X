using System;

// The operators on bits of vectors of float and double elements, for each vector type.

public static class Program
{
    public static void Main()
    {
        BitsT.Run();
        Bits64.Run();
        Bits128.Run();
        Bits256.Run();
        Bits512.Run();
        Console.WriteLine("done");
    }
}

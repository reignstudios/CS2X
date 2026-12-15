using System;
using System.Numerics;

// Vector<T> is native code, which exists for the primitive number types and for nothing else.
public struct Money
{
    public int Cents;
}

public static class Program
{
    private static Vector<T> Twice<T>(Vector<T> value) where T : struct
    {
        return value + value;
    }

    public static void Main()
    {
        Vector<float> fine = Twice(new Vector<float>(1.5f));
        Console.WriteLine(fine.ToString());

        Vector<bool> flags = default(Vector<bool>); // expect: CS2X2001
        Vector<char> letters = default(Vector<char>); // expect: CS2X2001
        Vector<Money> prices = default(Vector<Money>); // expect: CS2X2001
    }
}

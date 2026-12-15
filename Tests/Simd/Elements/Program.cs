using System;
using System.Numerics;
using System.Runtime.Intrinsics;

// The elements of a vector are of a primitive number type. A vector of anything else is an
// error where the program is built, on every target that has the vector types (CS2X2001):
// each line marked below must give one, and no other line.

public struct Money
{
    public int Cents;
}

public static class Program
{
    public static void Main()
    {
        Vector<float> fine = new Vector<float>(1.5f);
        Vector256<ulong> wide = Vector256.Create(7ul);
        Console.WriteLine(fine.ToString() + wide.ToString());

        Vector<bool> flags = default(Vector<bool>); // expect: CS2X2001
        Vector64<char> letters = default(Vector64<char>); // expect: CS2X2001
        Vector128<Money> prices = default(Vector128<Money>); // expect: CS2X2001
        Vector256<bool> more = default(Vector256<bool>); // expect: CS2X2001
        Vector512<char> most = default(Vector512<char>); // expect: CS2X2001
    }
}

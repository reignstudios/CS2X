using System;
using System.Numerics;
using System.Runtime.Intrinsics;

// Says what each vector type of this build is computed in: whether it is one SIMD register,
// and how wide a Vector<T> is. Every other program of this set prints the same whatever the
// build computes the vectors with; this one tells the builds apart (SimdTests).

public static class Program
{
    public static void Main()
    {
        Console.WriteLine("Vector<T>: " + Vector.IsHardwareAccelerated + ", " + (Vector<byte>.Count * 8) + " bits");
        Console.WriteLine("Vector64<T>: " + Vector64.IsHardwareAccelerated);
        Console.WriteLine("Vector128<T>: " + Vector128.IsHardwareAccelerated);
        Console.WriteLine("Vector256<T>: " + Vector256.IsHardwareAccelerated);
        Console.WriteLine("Vector512<T>: " + Vector512.IsHardwareAccelerated);

        // Something of each type, so that the program has them.
        Console.WriteLine(Vector.Sum(new Vector<int>(3)) / Vector<int>.Count + Vector64.Sum(Vector64.Create(1)) + Vector128.Sum(Vector128.Create(1))
            + Vector256.Sum(Vector256.Create(1)) + Vector512.Sum(Vector512.Create(1)));
    }
}

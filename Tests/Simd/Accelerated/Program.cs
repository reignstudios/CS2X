using System;
using System.Numerics;

// Says whether the vectors of this build are computed with SIMD: the one program of this set
// that prints something else with SIMD than without (SimdTests).

public static class Program
{
    public static void Main()
    {
        Vector4 vector = new Vector4(1, 2, 3, 4);
        Console.WriteLine("accelerated: " + Vector.IsHardwareAccelerated);
        Console.WriteLine("dot: " + Vector4.Dot(vector, vector));
    }
}

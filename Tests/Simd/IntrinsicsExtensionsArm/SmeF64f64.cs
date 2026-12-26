// Written by the generator of the intrinsics classes (see Extensions/Arm/*.cs of the core library).
using System;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.Extensions.Arm;

public static class SmeF64f64Tests
{
    public static void Run()
    {
        Check.Begin("SmeF64f64", SmeF64f64.IsSupported);
        if (SmeF64f64.IsSupported)
        {
            M251();
            M252();
            M253();
            M254();
        }
        Check.End(4);
    }

    private static float[] Singles(int count, int at)
    {
        float[] result = new float[count];
        for (int i = 0; i < count; i++) result[i] = (float)Data.I16[(at + i * 5) % Data.I16.Length] / 64.0F + (float)Data.I8[(at + i) % Data.I8.Length] / 4096.0F;
        return result;
    }

    private static double[] Doubles(int count, int at)
    {
        double[] result = new double[count];
        for (int i = 0; i < count; i++) result[i] = (double)Data.I32[(at + i * 5) % Data.I32.Length] / 4096.0 + (double)Data.I16[(at + i) % Data.I16.Length] / 1048576.0;
        return result;
    }

    private static void M251()
    {
        ulong hash = Hash.Start;
        double[] left0 = Doubles(35, 3);
        double[] right0 = Doubles(63, 17);
        double[] destination0 = Doubles(45, 29);
        SmeF64f64.MatrixMultiply(left0, right0, destination0, 5, 7, 9);
        hash = Hash.Add(hash, destination0);
        double[] left1 = Doubles(57, 4);
        double[] right1 = Doubles(111, 18);
        double[] destination1 = Doubles(703, 30);
        SmeF64f64.MatrixMultiply(left1, right1, destination1, 19, 3, 37);
        hash = Hash.Add(hash, destination1);
        Check.Result(251, "SmeF64f64.MatrixMultiply(double[], double[], double[], int, int, int)", hash);
    }

    private static void M252()
    {
        ulong hash = Hash.Start;
        double[] left0 = Doubles(35, 3);
        double[] right0 = Doubles(63, 17);
        double[] destination0 = Doubles(45, 29);
        SmeF64f64.MatrixMultiplyAdd(left0, right0, destination0, 5, 7, 9);
        hash = Hash.Add(hash, destination0);
        double[] left1 = Doubles(57, 4);
        double[] right1 = Doubles(111, 18);
        double[] destination1 = Doubles(703, 30);
        SmeF64f64.MatrixMultiplyAdd(left1, right1, destination1, 19, 3, 37);
        hash = Hash.Add(hash, destination1);
        Check.Result(252, "SmeF64f64.MatrixMultiplyAdd(double[], double[], double[], int, int, int)", hash);
    }

    private static void M253()
    {
        ulong hash = Hash.Start;
        double[] left0 = Doubles(6, 5);
        double[] right0 = Doubles(11, 19);
        double[] destination0 = Doubles(66, 31);
        SmeF64f64.AddOuterProduct(left0, right0, destination0);
        hash = Hash.Add(hash, destination0);
        double[] left1 = Doubles(21, 6);
        double[] right1 = Doubles(35, 20);
        double[] destination1 = Doubles(735, 32);
        SmeF64f64.AddOuterProduct(left1, right1, destination1);
        hash = Hash.Add(hash, destination1);
        Check.Result(253, "SmeF64f64.AddOuterProduct(double[], double[], double[])", hash);
    }

    private static void M254()
    {
        ulong hash = Hash.Start;
        double[] left0 = Doubles(6, 5);
        double[] right0 = Doubles(11, 19);
        double[] destination0 = Doubles(66, 31);
        SmeF64f64.SubtractOuterProduct(left0, right0, destination0);
        hash = Hash.Add(hash, destination0);
        double[] left1 = Doubles(21, 6);
        double[] right1 = Doubles(35, 20);
        double[] destination1 = Doubles(735, 32);
        SmeF64f64.SubtractOuterProduct(left1, right1, destination1);
        hash = Hash.Add(hash, destination1);
        Check.Result(254, "SmeF64f64.SubtractOuterProduct(double[], double[], double[])", hash);
    }
}

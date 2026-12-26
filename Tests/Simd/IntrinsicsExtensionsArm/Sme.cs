// Written by the generator of the intrinsics classes (see Extensions/Arm/*.cs of the core library).
using System;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.Extensions.Arm;

public static class SmeTests
{
    public static void Run()
    {
        Check.Begin("Sme", Sme.IsSupported);
        if (Sme.IsSupported)
        {
            M240();
            M241();
            M242();
            M243();
            M244();
            M245();
            M246();
            M247();
            M248();
            M249();
            M250();
        }
        Check.End(11);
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

    private static sbyte[] WholeI8(int count, int at)
    {
        sbyte[] result = new sbyte[count];
        for (int i = 0; i < count; i++) result[i] = Data.I8[(at + i * 5) % Data.I8.Length];
        return result;
    }

    private static byte[] WholeU8(int count, int at)
    {
        byte[] result = new byte[count];
        for (int i = 0; i < count; i++) result[i] = Data.U8[(at + i * 5) % Data.U8.Length];
        return result;
    }

    private static short[] WholeI16(int count, int at)
    {
        short[] result = new short[count];
        for (int i = 0; i < count; i++) result[i] = Data.I16[(at + i * 5) % Data.I16.Length];
        return result;
    }

    private static ushort[] WholeU16(int count, int at)
    {
        ushort[] result = new ushort[count];
        for (int i = 0; i < count; i++) result[i] = Data.U16[(at + i * 5) % Data.U16.Length];
        return result;
    }

    private static void M240()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sme.StreamingVectorBits >= 128 && Sme.StreamingVectorBits % 128 == 0);
        hash = Hash.Add(hash, Sme.StreamingVectorBits <= 2048);
        Check.Result(240, "Sme.StreamingVectorBits", hash);
    }

    private static void M241()
    {
        ulong hash = Hash.Start;
        float[] left0 = Singles(35, 3);
        float[] right0 = Singles(63, 17);
        float[] destination0 = Singles(45, 29);
        Sme.MatrixMultiply(left0, right0, destination0, 5, 7, 9);
        hash = Hash.Add(hash, destination0);
        float[] left1 = Singles(57, 4);
        float[] right1 = Singles(111, 18);
        float[] destination1 = Singles(703, 30);
        Sme.MatrixMultiply(left1, right1, destination1, 19, 3, 37);
        hash = Hash.Add(hash, destination1);
        Check.Result(241, "Sme.MatrixMultiply(float[], float[], float[], int, int, int)", hash);
    }

    private static void M242()
    {
        ulong hash = Hash.Start;
        float[] left0 = Singles(35, 3);
        float[] right0 = Singles(63, 17);
        float[] destination0 = Singles(45, 29);
        Sme.MatrixMultiplyAdd(left0, right0, destination0, 5, 7, 9);
        hash = Hash.Add(hash, destination0);
        float[] left1 = Singles(57, 4);
        float[] right1 = Singles(111, 18);
        float[] destination1 = Singles(703, 30);
        Sme.MatrixMultiplyAdd(left1, right1, destination1, 19, 3, 37);
        hash = Hash.Add(hash, destination1);
        Check.Result(242, "Sme.MatrixMultiplyAdd(float[], float[], float[], int, int, int)", hash);
    }

    private static void M243()
    {
        ulong hash = Hash.Start;
        float[] left0 = Singles(6, 5);
        float[] right0 = Singles(11, 19);
        float[] destination0 = Singles(66, 31);
        Sme.AddOuterProduct(left0, right0, destination0);
        hash = Hash.Add(hash, destination0);
        float[] left1 = Singles(21, 6);
        float[] right1 = Singles(35, 20);
        float[] destination1 = Singles(735, 32);
        Sme.AddOuterProduct(left1, right1, destination1);
        hash = Hash.Add(hash, destination1);
        Check.Result(243, "Sme.AddOuterProduct(float[], float[], float[])", hash);
    }

    private static void M244()
    {
        ulong hash = Hash.Start;
        float[] left0 = Singles(6, 5);
        float[] right0 = Singles(11, 19);
        float[] destination0 = Singles(66, 31);
        Sme.SubtractOuterProduct(left0, right0, destination0);
        hash = Hash.Add(hash, destination0);
        float[] left1 = Singles(21, 6);
        float[] right1 = Singles(35, 20);
        float[] destination1 = Singles(735, 32);
        Sme.SubtractOuterProduct(left1, right1, destination1);
        hash = Hash.Add(hash, destination1);
        Check.Result(244, "Sme.SubtractOuterProduct(float[], float[], float[])", hash);
    }

    private static void M245()
    {
        ulong hash = Hash.Start;
        float[] left0 = Singles(7, 7);
        float[] right0 = Singles(7, 23);
        hash = Hash.Add(hash, Sme.DotProduct(left0, right0));
        float[] left1 = Singles(203, 8);
        float[] right1 = Singles(203, 24);
        hash = Hash.Add(hash, Sme.DotProduct(left1, right1));
        Check.Result(245, "Sme.DotProduct(float[], float[])", hash);
    }

    private static void M246()
    {
        ulong hash = Hash.Start;
        double[] left0 = Doubles(7, 7);
        double[] right0 = Doubles(7, 23);
        hash = Hash.Add(hash, Sme.DotProduct(left0, right0));
        double[] left1 = Doubles(203, 8);
        double[] right1 = Doubles(203, 24);
        hash = Hash.Add(hash, Sme.DotProduct(left1, right1));
        Check.Result(246, "Sme.DotProduct(double[], double[])", hash);
    }

    private static void M247()
    {
        ulong hash = Hash.Start;
        sbyte[] left0 = WholeI8(7, 7);
        sbyte[] right0 = WholeI8(7, 23);
        hash = Hash.Add(hash, Sme.DotProduct(left0, right0));
        sbyte[] left1 = WholeI8(203, 8);
        sbyte[] right1 = WholeI8(203, 24);
        hash = Hash.Add(hash, Sme.DotProduct(left1, right1));
        Check.Result(247, "Sme.DotProduct(sbyte[], sbyte[])", hash);
    }

    private static void M248()
    {
        ulong hash = Hash.Start;
        byte[] left0 = WholeU8(7, 7);
        byte[] right0 = WholeU8(7, 23);
        hash = Hash.Add(hash, Sme.DotProduct(left0, right0));
        byte[] left1 = WholeU8(203, 8);
        byte[] right1 = WholeU8(203, 24);
        hash = Hash.Add(hash, Sme.DotProduct(left1, right1));
        Check.Result(248, "Sme.DotProduct(byte[], byte[])", hash);
    }

    private static void M249()
    {
        ulong hash = Hash.Start;
        short[] left0 = WholeI16(7, 7);
        short[] right0 = WholeI16(7, 23);
        hash = Hash.Add(hash, Sme.DotProduct(left0, right0));
        short[] left1 = WholeI16(203, 8);
        short[] right1 = WholeI16(203, 24);
        hash = Hash.Add(hash, Sme.DotProduct(left1, right1));
        Check.Result(249, "Sme.DotProduct(short[], short[])", hash);
    }

    private static void M250()
    {
        ulong hash = Hash.Start;
        ushort[] left0 = WholeU16(7, 7);
        ushort[] right0 = WholeU16(7, 23);
        hash = Hash.Add(hash, Sme.DotProduct(left0, right0));
        ushort[] left1 = WholeU16(203, 8);
        ushort[] right1 = WholeU16(203, 24);
        hash = Hash.Add(hash, Sme.DotProduct(left1, right1));
        Check.Result(250, "Sme.DotProduct(ushort[], ushort[])", hash);
    }
}

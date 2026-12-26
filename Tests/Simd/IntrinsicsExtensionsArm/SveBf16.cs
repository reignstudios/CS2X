// Written by the generator of the intrinsics classes (see Extensions/Arm/*.cs of the core library).
using System;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.Extensions.Arm;

public static class SveBf16Tests
{
    public static void Run()
    {
        Check.Begin("SveBf16", SveBf16.IsSupported);
        if (SveBf16.IsSupported)
        {
            M231();
            M232();
            M233();
            M234();
            M235();
            M236();
            M237();
            M238();
            M239();
        }
        Check.End(9);
    }

    private static void M231()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveBf16.DotProduct(In.VTf32(0), In.BT(7), In.BT(14)));
        hash = Hash.Add(hash, SveBf16.DotProduct(In.VTf32(11), In.BT(18), In.BT(25)));
        Check.Result(231, "SveBf16.DotProduct(Vector<float>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M232()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveBf16.DotProductBySelectedPair(In.VTf32(0), In.BT(7), In.BT(14), 3));
        hash = Hash.Add(hash, SveBf16.DotProductBySelectedPair(In.VTf32(11), In.BT(18), In.BT(25), 1));
        Check.Result(232, "SveBf16.DotProductBySelectedPair(Vector<float>, Vector<ushort>, Vector<ushort>, byte)", hash);
    }

    private static void M233()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveBf16.MatrixMultiplyAdd(In.VTf32(0), In.BT(7), In.BT(14)));
        hash = Hash.Add(hash, SveBf16.MatrixMultiplyAdd(In.VTf32(11), In.BT(18), In.BT(25)));
        Check.Result(233, "SveBf16.MatrixMultiplyAdd(Vector<float>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M234()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveBf16.MultiplyWideningEvenAndAdd(In.VTf32(0), In.BT(7), In.BT(14)));
        hash = Hash.Add(hash, SveBf16.MultiplyWideningEvenAndAdd(In.VTf32(11), In.BT(18), In.BT(25)));
        Check.Result(234, "SveBf16.MultiplyWideningEvenAndAdd(Vector<float>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M235()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveBf16.MultiplyWideningOddAndAdd(In.VTf32(0), In.BT(7), In.BT(14)));
        hash = Hash.Add(hash, SveBf16.MultiplyWideningOddAndAdd(In.VTf32(11), In.BT(18), In.BT(25)));
        Check.Result(235, "SveBf16.MultiplyWideningOddAndAdd(Vector<float>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M236()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveBf16.MultiplyWideningEvenBySelectedScalarAndAdd(In.VTf32(0), In.BT(7), In.BT(14), 7));
        hash = Hash.Add(hash, SveBf16.MultiplyWideningEvenBySelectedScalarAndAdd(In.VTf32(11), In.BT(18), In.BT(25), 1));
        Check.Result(236, "SveBf16.MultiplyWideningEvenBySelectedScalarAndAdd(Vector<float>, Vector<ushort>, Vector<ushort>, byte)", hash);
    }

    private static void M237()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveBf16.MultiplyWideningOddBySelectedScalarAndAdd(In.VTf32(0), In.BT(7), In.BT(14), 7));
        hash = Hash.Add(hash, SveBf16.MultiplyWideningOddBySelectedScalarAndAdd(In.VTf32(11), In.BT(18), In.BT(25), 1));
        Check.Result(237, "SveBf16.MultiplyWideningOddBySelectedScalarAndAdd(Vector<float>, Vector<ushort>, Vector<ushort>, byte)", hash);
    }

    private static void M238()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveBf16.ConvertToBFloat16Even(In.VTf32(0)));
        hash = Hash.Add(hash, SveBf16.ConvertToBFloat16Even(In.VTf32(11)));
        Check.Result(238, "SveBf16.ConvertToBFloat16Even(Vector<float>)", hash);
    }

    private static void M239()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveBf16.ConvertToBFloat16Odd(In.BT(0), In.VTf32(7)));
        hash = Hash.Add(hash, SveBf16.ConvertToBFloat16Odd(In.BT(11), In.VTf32(18)));
        Check.Result(239, "SveBf16.ConvertToBFloat16Odd(Vector<ushort>, Vector<float>)", hash);
    }
}

// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class Avx512VbmiTests
{
    public static void Run()
    {
        Check.Begin("Avx512Vbmi", Avx512Vbmi.IsSupported);
        if (Avx512Vbmi.IsSupported)
        {
            M1642();
            M1643();
            M1644();
            M1645();
            M1646();
            M1647();
        }
        Check.End(6);
        Check.Begin("Avx512Vbmi.VL", Avx512Vbmi.VL.IsSupported);
        if (Avx512Vbmi.VL.IsSupported)
        {
            M1648();
            M1649();
            M1650();
            M1651();
            M1652();
            M1653();
            M1654();
            M1655();
            M1656();
            M1657();
            M1658();
            M1659();
        }
        Check.End(12);
    }

    private static void M1642()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi.PermuteVar64x8(In.V512i8(0), In.V512i8(7)));
        hash = Hash.Add(hash, Avx512Vbmi.PermuteVar64x8(In.V512i8(11), In.V512i8(18)));
        Check.Result(1642, "Avx512Vbmi.PermuteVar64x8(Vector512<sbyte>, Vector512<sbyte>)", hash);
    }

    private static void M1643()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi.PermuteVar64x8(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Avx512Vbmi.PermuteVar64x8(In.V512u8(11), In.V512u8(18)));
        Check.Result(1643, "Avx512Vbmi.PermuteVar64x8(Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M1644()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi.PermuteVar64x8x2(In.V512i8(0), In.V512i8(7), In.V512i8(14)));
        hash = Hash.Add(hash, Avx512Vbmi.PermuteVar64x8x2(In.V512i8(11), In.V512i8(18), In.V512i8(25)));
        Check.Result(1644, "Avx512Vbmi.PermuteVar64x8x2(Vector512<sbyte>, Vector512<sbyte>, Vector512<sbyte>)", hash);
    }

    private static void M1645()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi.PermuteVar64x8x2(In.V512u8(0), In.V512u8(7), In.V512u8(14)));
        hash = Hash.Add(hash, Avx512Vbmi.PermuteVar64x8x2(In.V512u8(11), In.V512u8(18), In.V512u8(25)));
        Check.Result(1645, "Avx512Vbmi.PermuteVar64x8x2(Vector512<byte>, Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M1646()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi.MultiShift(In.V512u8(0), In.V512u64(7)));
        hash = Hash.Add(hash, Avx512Vbmi.MultiShift(In.V512u8(11), In.V512u64(18)));
        Check.Result(1646, "Avx512Vbmi.MultiShift(Vector512<byte>, Vector512<ulong>)", hash);
    }

    private static void M1647()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi.MultiShift(In.V512i8(0), In.V512i64(7)));
        hash = Hash.Add(hash, Avx512Vbmi.MultiShift(In.V512i8(11), In.V512i64(18)));
        Check.Result(1647, "Avx512Vbmi.MultiShift(Vector512<sbyte>, Vector512<long>)", hash);
    }

    private static void M1648()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi.VL.PermuteVar32x8(In.V256i8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx512Vbmi.VL.PermuteVar32x8(In.V256i8(11), In.V256i8(18)));
        Check.Result(1648, "Avx512Vbmi.VL.PermuteVar32x8(Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M1649()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi.VL.PermuteVar32x8(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx512Vbmi.VL.PermuteVar32x8(In.V256u8(11), In.V256u8(18)));
        Check.Result(1649, "Avx512Vbmi.VL.PermuteVar32x8(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M1650()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi.VL.PermuteVar32x8x2(In.V256i8(0), In.V256i8(7), In.V256i8(14)));
        hash = Hash.Add(hash, Avx512Vbmi.VL.PermuteVar32x8x2(In.V256i8(11), In.V256i8(18), In.V256i8(25)));
        Check.Result(1650, "Avx512Vbmi.VL.PermuteVar32x8x2(Vector256<sbyte>, Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M1651()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi.VL.PermuteVar32x8x2(In.V256u8(0), In.V256u8(7), In.V256u8(14)));
        hash = Hash.Add(hash, Avx512Vbmi.VL.PermuteVar32x8x2(In.V256u8(11), In.V256u8(18), In.V256u8(25)));
        Check.Result(1651, "Avx512Vbmi.VL.PermuteVar32x8x2(Vector256<byte>, Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M1652()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi.VL.PermuteVar16x8(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Avx512Vbmi.VL.PermuteVar16x8(In.V128i8(11), In.V128i8(18)));
        Check.Result(1652, "Avx512Vbmi.VL.PermuteVar16x8(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M1653()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi.VL.PermuteVar16x8(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Avx512Vbmi.VL.PermuteVar16x8(In.V128u8(11), In.V128u8(18)));
        Check.Result(1653, "Avx512Vbmi.VL.PermuteVar16x8(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M1654()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi.VL.PermuteVar16x8x2(In.V128i8(0), In.V128i8(7), In.V128i8(14)));
        hash = Hash.Add(hash, Avx512Vbmi.VL.PermuteVar16x8x2(In.V128i8(11), In.V128i8(18), In.V128i8(25)));
        Check.Result(1654, "Avx512Vbmi.VL.PermuteVar16x8x2(Vector128<sbyte>, Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M1655()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi.VL.PermuteVar16x8x2(In.V128u8(0), In.V128u8(7), In.V128u8(14)));
        hash = Hash.Add(hash, Avx512Vbmi.VL.PermuteVar16x8x2(In.V128u8(11), In.V128u8(18), In.V128u8(25)));
        Check.Result(1655, "Avx512Vbmi.VL.PermuteVar16x8x2(Vector128<byte>, Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M1656()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi.VL.MultiShift(In.V128u8(0), In.V128u64(7)));
        hash = Hash.Add(hash, Avx512Vbmi.VL.MultiShift(In.V128u8(11), In.V128u64(18)));
        Check.Result(1656, "Avx512Vbmi.VL.MultiShift(Vector128<byte>, Vector128<ulong>)", hash);
    }

    private static void M1657()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi.VL.MultiShift(In.V128i8(0), In.V128i64(7)));
        hash = Hash.Add(hash, Avx512Vbmi.VL.MultiShift(In.V128i8(11), In.V128i64(18)));
        Check.Result(1657, "Avx512Vbmi.VL.MultiShift(Vector128<sbyte>, Vector128<long>)", hash);
    }

    private static void M1658()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi.VL.MultiShift(In.V256u8(0), In.V256u64(7)));
        hash = Hash.Add(hash, Avx512Vbmi.VL.MultiShift(In.V256u8(11), In.V256u64(18)));
        Check.Result(1658, "Avx512Vbmi.VL.MultiShift(Vector256<byte>, Vector256<ulong>)", hash);
    }

    private static void M1659()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi.VL.MultiShift(In.V256i8(0), In.V256i64(7)));
        hash = Hash.Add(hash, Avx512Vbmi.VL.MultiShift(In.V256i8(11), In.V256i64(18)));
        Check.Result(1659, "Avx512Vbmi.VL.MultiShift(Vector256<sbyte>, Vector256<long>)", hash);
    }
}

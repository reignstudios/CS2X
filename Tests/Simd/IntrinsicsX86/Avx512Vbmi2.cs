// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class Avx512Vbmi2Tests
{
    public static void Run()
    {
        Check.Begin("Avx512Vbmi2", Avx512Vbmi2.IsSupported);
        if (Avx512Vbmi2.IsSupported)
        {
            M1660();
            M1661();
            M1662();
            M1663();
            M1664();
            M1665();
            M1666();
            M1667();
        }
        Check.End(8);
        Check.Begin("Avx512Vbmi2.VL", Avx512Vbmi2.VL.IsSupported);
        if (Avx512Vbmi2.VL.IsSupported)
        {
            M1668();
            M1669();
            M1670();
            M1671();
            M1672();
            M1673();
            M1674();
            M1675();
            M1676();
            M1677();
            M1678();
            M1679();
            M1680();
            M1681();
            M1682();
            M1683();
        }
        Check.End(16);
    }

    private static void M1660()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi2.Compress(In.V512u8(0), In.V512u8(7), In.V512u8(14)));
        hash = Hash.Add(hash, Avx512Vbmi2.Compress(In.V512u8(11), In.V512u8(18), In.V512u8(25)));
        Check.Result(1660, "Avx512Vbmi2.Compress(Vector512<byte>, Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M1661()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi2.Compress(In.V512i16(0), In.V512i16(7), In.V512i16(14)));
        hash = Hash.Add(hash, Avx512Vbmi2.Compress(In.V512i16(11), In.V512i16(18), In.V512i16(25)));
        Check.Result(1661, "Avx512Vbmi2.Compress(Vector512<short>, Vector512<short>, Vector512<short>)", hash);
    }

    private static void M1662()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi2.Compress(In.V512i8(0), In.V512i8(7), In.V512i8(14)));
        hash = Hash.Add(hash, Avx512Vbmi2.Compress(In.V512i8(11), In.V512i8(18), In.V512i8(25)));
        Check.Result(1662, "Avx512Vbmi2.Compress(Vector512<sbyte>, Vector512<sbyte>, Vector512<sbyte>)", hash);
    }

    private static void M1663()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi2.Compress(In.V512u16(0), In.V512u16(7), In.V512u16(14)));
        hash = Hash.Add(hash, Avx512Vbmi2.Compress(In.V512u16(11), In.V512u16(18), In.V512u16(25)));
        Check.Result(1663, "Avx512Vbmi2.Compress(Vector512<ushort>, Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M1664()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi2.Expand(In.V512u8(0), In.V512u8(7), In.V512u8(14)));
        hash = Hash.Add(hash, Avx512Vbmi2.Expand(In.V512u8(11), In.V512u8(18), In.V512u8(25)));
        Check.Result(1664, "Avx512Vbmi2.Expand(Vector512<byte>, Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M1665()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi2.Expand(In.V512i16(0), In.V512i16(7), In.V512i16(14)));
        hash = Hash.Add(hash, Avx512Vbmi2.Expand(In.V512i16(11), In.V512i16(18), In.V512i16(25)));
        Check.Result(1665, "Avx512Vbmi2.Expand(Vector512<short>, Vector512<short>, Vector512<short>)", hash);
    }

    private static void M1666()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi2.Expand(In.V512i8(0), In.V512i8(7), In.V512i8(14)));
        hash = Hash.Add(hash, Avx512Vbmi2.Expand(In.V512i8(11), In.V512i8(18), In.V512i8(25)));
        Check.Result(1666, "Avx512Vbmi2.Expand(Vector512<sbyte>, Vector512<sbyte>, Vector512<sbyte>)", hash);
    }

    private static void M1667()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi2.Expand(In.V512u16(0), In.V512u16(7), In.V512u16(14)));
        hash = Hash.Add(hash, Avx512Vbmi2.Expand(In.V512u16(11), In.V512u16(18), In.V512u16(25)));
        Check.Result(1667, "Avx512Vbmi2.Expand(Vector512<ushort>, Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M1668()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Compress(In.V128u8(0), In.V128u8(7), In.V128u8(14)));
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Compress(In.V128u8(11), In.V128u8(18), In.V128u8(25)));
        Check.Result(1668, "Avx512Vbmi2.VL.Compress(Vector128<byte>, Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M1669()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Compress(In.V128i16(0), In.V128i16(7), In.V128i16(14)));
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Compress(In.V128i16(11), In.V128i16(18), In.V128i16(25)));
        Check.Result(1669, "Avx512Vbmi2.VL.Compress(Vector128<short>, Vector128<short>, Vector128<short>)", hash);
    }

    private static void M1670()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Compress(In.V128i8(0), In.V128i8(7), In.V128i8(14)));
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Compress(In.V128i8(11), In.V128i8(18), In.V128i8(25)));
        Check.Result(1670, "Avx512Vbmi2.VL.Compress(Vector128<sbyte>, Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M1671()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Compress(In.V128u16(0), In.V128u16(7), In.V128u16(14)));
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Compress(In.V128u16(11), In.V128u16(18), In.V128u16(25)));
        Check.Result(1671, "Avx512Vbmi2.VL.Compress(Vector128<ushort>, Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M1672()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Expand(In.V128u8(0), In.V128u8(7), In.V128u8(14)));
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Expand(In.V128u8(11), In.V128u8(18), In.V128u8(25)));
        Check.Result(1672, "Avx512Vbmi2.VL.Expand(Vector128<byte>, Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M1673()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Expand(In.V128i16(0), In.V128i16(7), In.V128i16(14)));
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Expand(In.V128i16(11), In.V128i16(18), In.V128i16(25)));
        Check.Result(1673, "Avx512Vbmi2.VL.Expand(Vector128<short>, Vector128<short>, Vector128<short>)", hash);
    }

    private static void M1674()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Expand(In.V128i8(0), In.V128i8(7), In.V128i8(14)));
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Expand(In.V128i8(11), In.V128i8(18), In.V128i8(25)));
        Check.Result(1674, "Avx512Vbmi2.VL.Expand(Vector128<sbyte>, Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M1675()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Expand(In.V128u16(0), In.V128u16(7), In.V128u16(14)));
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Expand(In.V128u16(11), In.V128u16(18), In.V128u16(25)));
        Check.Result(1675, "Avx512Vbmi2.VL.Expand(Vector128<ushort>, Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M1676()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Compress(In.V256u8(0), In.V256u8(7), In.V256u8(14)));
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Compress(In.V256u8(11), In.V256u8(18), In.V256u8(25)));
        Check.Result(1676, "Avx512Vbmi2.VL.Compress(Vector256<byte>, Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M1677()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Compress(In.V256i16(0), In.V256i16(7), In.V256i16(14)));
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Compress(In.V256i16(11), In.V256i16(18), In.V256i16(25)));
        Check.Result(1677, "Avx512Vbmi2.VL.Compress(Vector256<short>, Vector256<short>, Vector256<short>)", hash);
    }

    private static void M1678()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Compress(In.V256i8(0), In.V256i8(7), In.V256i8(14)));
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Compress(In.V256i8(11), In.V256i8(18), In.V256i8(25)));
        Check.Result(1678, "Avx512Vbmi2.VL.Compress(Vector256<sbyte>, Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M1679()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Compress(In.V256u16(0), In.V256u16(7), In.V256u16(14)));
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Compress(In.V256u16(11), In.V256u16(18), In.V256u16(25)));
        Check.Result(1679, "Avx512Vbmi2.VL.Compress(Vector256<ushort>, Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M1680()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Expand(In.V256u8(0), In.V256u8(7), In.V256u8(14)));
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Expand(In.V256u8(11), In.V256u8(18), In.V256u8(25)));
        Check.Result(1680, "Avx512Vbmi2.VL.Expand(Vector256<byte>, Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M1681()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Expand(In.V256i16(0), In.V256i16(7), In.V256i16(14)));
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Expand(In.V256i16(11), In.V256i16(18), In.V256i16(25)));
        Check.Result(1681, "Avx512Vbmi2.VL.Expand(Vector256<short>, Vector256<short>, Vector256<short>)", hash);
    }

    private static void M1682()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Expand(In.V256i8(0), In.V256i8(7), In.V256i8(14)));
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Expand(In.V256i8(11), In.V256i8(18), In.V256i8(25)));
        Check.Result(1682, "Avx512Vbmi2.VL.Expand(Vector256<sbyte>, Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M1683()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Expand(In.V256u16(0), In.V256u16(7), In.V256u16(14)));
        hash = Hash.Add(hash, Avx512Vbmi2.VL.Expand(In.V256u16(11), In.V256u16(18), In.V256u16(25)));
        Check.Result(1683, "Avx512Vbmi2.VL.Expand(Vector256<ushort>, Vector256<ushort>, Vector256<ushort>)", hash);
    }
}

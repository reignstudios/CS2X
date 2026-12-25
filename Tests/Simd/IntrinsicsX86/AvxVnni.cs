// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class AvxVnniTests
{
    public static void Run()
    {
        Check.Begin("AvxVnni", AvxVnni.IsSupported);
        if (AvxVnni.IsSupported)
        {
            M1684();
            M1685();
            M1686();
            M1687();
            M1688();
            M1689();
            M1690();
            M1691();
        }
        Check.End(8);
        Check.Begin("AvxVnni.V512", AvxVnni.V512.IsSupported);
        if (AvxVnni.V512.IsSupported)
        {
            M1692();
            M1693();
            M1694();
            M1695();
        }
        Check.End(4);
    }

    private static void M1684()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnni.MultiplyWideningAndAdd(In.V128i32(0), In.V128u8(7), In.V128i8(14)));
        hash = Hash.Add(hash, AvxVnni.MultiplyWideningAndAdd(In.V128i32(11), In.V128u8(18), In.V128i8(25)));
        Check.Result(1684, "AvxVnni.MultiplyWideningAndAdd(Vector128<int>, Vector128<byte>, Vector128<sbyte>)", hash);
    }

    private static void M1685()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnni.MultiplyWideningAndAdd(In.V128i32(0), In.V128i16(7), In.V128i16(14)));
        hash = Hash.Add(hash, AvxVnni.MultiplyWideningAndAdd(In.V128i32(11), In.V128i16(18), In.V128i16(25)));
        Check.Result(1685, "AvxVnni.MultiplyWideningAndAdd(Vector128<int>, Vector128<short>, Vector128<short>)", hash);
    }

    private static void M1686()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnni.MultiplyWideningAndAdd(In.V256i32(0), In.V256u8(7), In.V256i8(14)));
        hash = Hash.Add(hash, AvxVnni.MultiplyWideningAndAdd(In.V256i32(11), In.V256u8(18), In.V256i8(25)));
        Check.Result(1686, "AvxVnni.MultiplyWideningAndAdd(Vector256<int>, Vector256<byte>, Vector256<sbyte>)", hash);
    }

    private static void M1687()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnni.MultiplyWideningAndAdd(In.V256i32(0), In.V256i16(7), In.V256i16(14)));
        hash = Hash.Add(hash, AvxVnni.MultiplyWideningAndAdd(In.V256i32(11), In.V256i16(18), In.V256i16(25)));
        Check.Result(1687, "AvxVnni.MultiplyWideningAndAdd(Vector256<int>, Vector256<short>, Vector256<short>)", hash);
    }

    private static void M1688()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnni.MultiplyWideningAndAddSaturate(In.V128i32(0), In.V128u8(7), In.V128i8(14)));
        hash = Hash.Add(hash, AvxVnni.MultiplyWideningAndAddSaturate(In.V128i32(11), In.V128u8(18), In.V128i8(25)));
        Check.Result(1688, "AvxVnni.MultiplyWideningAndAddSaturate(Vector128<int>, Vector128<byte>, Vector128<sbyte>)", hash);
    }

    private static void M1689()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnni.MultiplyWideningAndAddSaturate(In.V128i32(0), In.V128i16(7), In.V128i16(14)));
        hash = Hash.Add(hash, AvxVnni.MultiplyWideningAndAddSaturate(In.V128i32(11), In.V128i16(18), In.V128i16(25)));
        Check.Result(1689, "AvxVnni.MultiplyWideningAndAddSaturate(Vector128<int>, Vector128<short>, Vector128<short>)", hash);
    }

    private static void M1690()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnni.MultiplyWideningAndAddSaturate(In.V256i32(0), In.V256u8(7), In.V256i8(14)));
        hash = Hash.Add(hash, AvxVnni.MultiplyWideningAndAddSaturate(In.V256i32(11), In.V256u8(18), In.V256i8(25)));
        Check.Result(1690, "AvxVnni.MultiplyWideningAndAddSaturate(Vector256<int>, Vector256<byte>, Vector256<sbyte>)", hash);
    }

    private static void M1691()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnni.MultiplyWideningAndAddSaturate(In.V256i32(0), In.V256i16(7), In.V256i16(14)));
        hash = Hash.Add(hash, AvxVnni.MultiplyWideningAndAddSaturate(In.V256i32(11), In.V256i16(18), In.V256i16(25)));
        Check.Result(1691, "AvxVnni.MultiplyWideningAndAddSaturate(Vector256<int>, Vector256<short>, Vector256<short>)", hash);
    }

    private static void M1692()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnni.V512.MultiplyWideningAndAdd(In.V512i32(0), In.V512u8(7), In.V512i8(14)));
        hash = Hash.Add(hash, AvxVnni.V512.MultiplyWideningAndAdd(In.V512i32(11), In.V512u8(18), In.V512i8(25)));
        Check.Result(1692, "AvxVnni.V512.MultiplyWideningAndAdd(Vector512<int>, Vector512<byte>, Vector512<sbyte>)", hash);
    }

    private static void M1693()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnni.V512.MultiplyWideningAndAdd(In.V512i32(0), In.V512i16(7), In.V512i16(14)));
        hash = Hash.Add(hash, AvxVnni.V512.MultiplyWideningAndAdd(In.V512i32(11), In.V512i16(18), In.V512i16(25)));
        Check.Result(1693, "AvxVnni.V512.MultiplyWideningAndAdd(Vector512<int>, Vector512<short>, Vector512<short>)", hash);
    }

    private static void M1694()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnni.V512.MultiplyWideningAndAddSaturate(In.V512i32(0), In.V512u8(7), In.V512i8(14)));
        hash = Hash.Add(hash, AvxVnni.V512.MultiplyWideningAndAddSaturate(In.V512i32(11), In.V512u8(18), In.V512i8(25)));
        Check.Result(1694, "AvxVnni.V512.MultiplyWideningAndAddSaturate(Vector512<int>, Vector512<byte>, Vector512<sbyte>)", hash);
    }

    private static void M1695()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnni.V512.MultiplyWideningAndAddSaturate(In.V512i32(0), In.V512i16(7), In.V512i16(14)));
        hash = Hash.Add(hash, AvxVnni.V512.MultiplyWideningAndAddSaturate(In.V512i32(11), In.V512i16(18), In.V512i16(25)));
        Check.Result(1695, "AvxVnni.V512.MultiplyWideningAndAddSaturate(Vector512<int>, Vector512<short>, Vector512<short>)", hash);
    }
}

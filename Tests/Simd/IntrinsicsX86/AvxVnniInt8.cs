// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class AvxVnniInt8Tests
{
    public static void Run()
    {
        Check.Begin("AvxVnniInt8", AvxVnniInt8.IsSupported);
        if (AvxVnniInt8.IsSupported)
        {
            M1714();
            M1715();
            M1716();
            M1717();
            M1718();
            M1719();
            M1720();
            M1721();
            M1722();
            M1723();
            M1724();
            M1725();
        }
        Check.End(12);
        Check.Begin("AvxVnniInt8.V512", AvxVnniInt8.V512.IsSupported);
        if (AvxVnniInt8.V512.IsSupported)
        {
            M1726();
            M1727();
            M1728();
            M1729();
            M1730();
            M1731();
        }
        Check.End(6);
    }

    private static void M1714()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt8.MultiplyWideningAndAdd(In.V128i32(0), In.V128i8(7), In.V128u8(14)));
        hash = Hash.Add(hash, AvxVnniInt8.MultiplyWideningAndAdd(In.V128i32(11), In.V128i8(18), In.V128u8(25)));
        Check.Result(1714, "AvxVnniInt8.MultiplyWideningAndAdd(Vector128<int>, Vector128<sbyte>, Vector128<byte>)", hash);
    }

    private static void M1715()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt8.MultiplyWideningAndAdd(In.V128i32(0), In.V128i8(7), In.V128i8(14)));
        hash = Hash.Add(hash, AvxVnniInt8.MultiplyWideningAndAdd(In.V128i32(11), In.V128i8(18), In.V128i8(25)));
        Check.Result(1715, "AvxVnniInt8.MultiplyWideningAndAdd(Vector128<int>, Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M1716()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt8.MultiplyWideningAndAdd(In.V128u32(0), In.V128u8(7), In.V128u8(14)));
        hash = Hash.Add(hash, AvxVnniInt8.MultiplyWideningAndAdd(In.V128u32(11), In.V128u8(18), In.V128u8(25)));
        Check.Result(1716, "AvxVnniInt8.MultiplyWideningAndAdd(Vector128<uint>, Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M1717()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt8.MultiplyWideningAndAddSaturate(In.V128i32(0), In.V128i8(7), In.V128u8(14)));
        hash = Hash.Add(hash, AvxVnniInt8.MultiplyWideningAndAddSaturate(In.V128i32(11), In.V128i8(18), In.V128u8(25)));
        Check.Result(1717, "AvxVnniInt8.MultiplyWideningAndAddSaturate(Vector128<int>, Vector128<sbyte>, Vector128<byte>)", hash);
    }

    private static void M1718()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt8.MultiplyWideningAndAddSaturate(In.V128i32(0), In.V128i8(7), In.V128i8(14)));
        hash = Hash.Add(hash, AvxVnniInt8.MultiplyWideningAndAddSaturate(In.V128i32(11), In.V128i8(18), In.V128i8(25)));
        Check.Result(1718, "AvxVnniInt8.MultiplyWideningAndAddSaturate(Vector128<int>, Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M1719()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt8.MultiplyWideningAndAddSaturate(In.V128u32(0), In.V128u8(7), In.V128u8(14)));
        hash = Hash.Add(hash, AvxVnniInt8.MultiplyWideningAndAddSaturate(In.V128u32(11), In.V128u8(18), In.V128u8(25)));
        Check.Result(1719, "AvxVnniInt8.MultiplyWideningAndAddSaturate(Vector128<uint>, Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M1720()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt8.MultiplyWideningAndAdd(In.V256i32(0), In.V256i8(7), In.V256u8(14)));
        hash = Hash.Add(hash, AvxVnniInt8.MultiplyWideningAndAdd(In.V256i32(11), In.V256i8(18), In.V256u8(25)));
        Check.Result(1720, "AvxVnniInt8.MultiplyWideningAndAdd(Vector256<int>, Vector256<sbyte>, Vector256<byte>)", hash);
    }

    private static void M1721()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt8.MultiplyWideningAndAdd(In.V256i32(0), In.V256i8(7), In.V256i8(14)));
        hash = Hash.Add(hash, AvxVnniInt8.MultiplyWideningAndAdd(In.V256i32(11), In.V256i8(18), In.V256i8(25)));
        Check.Result(1721, "AvxVnniInt8.MultiplyWideningAndAdd(Vector256<int>, Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M1722()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt8.MultiplyWideningAndAdd(In.V256u32(0), In.V256u8(7), In.V256u8(14)));
        hash = Hash.Add(hash, AvxVnniInt8.MultiplyWideningAndAdd(In.V256u32(11), In.V256u8(18), In.V256u8(25)));
        Check.Result(1722, "AvxVnniInt8.MultiplyWideningAndAdd(Vector256<uint>, Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M1723()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt8.MultiplyWideningAndAddSaturate(In.V256i32(0), In.V256i8(7), In.V256u8(14)));
        hash = Hash.Add(hash, AvxVnniInt8.MultiplyWideningAndAddSaturate(In.V256i32(11), In.V256i8(18), In.V256u8(25)));
        Check.Result(1723, "AvxVnniInt8.MultiplyWideningAndAddSaturate(Vector256<int>, Vector256<sbyte>, Vector256<byte>)", hash);
    }

    private static void M1724()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt8.MultiplyWideningAndAddSaturate(In.V256i32(0), In.V256i8(7), In.V256i8(14)));
        hash = Hash.Add(hash, AvxVnniInt8.MultiplyWideningAndAddSaturate(In.V256i32(11), In.V256i8(18), In.V256i8(25)));
        Check.Result(1724, "AvxVnniInt8.MultiplyWideningAndAddSaturate(Vector256<int>, Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M1725()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt8.MultiplyWideningAndAddSaturate(In.V256u32(0), In.V256u8(7), In.V256u8(14)));
        hash = Hash.Add(hash, AvxVnniInt8.MultiplyWideningAndAddSaturate(In.V256u32(11), In.V256u8(18), In.V256u8(25)));
        Check.Result(1725, "AvxVnniInt8.MultiplyWideningAndAddSaturate(Vector256<uint>, Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M1726()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt8.V512.MultiplyWideningAndAdd(In.V512i32(0), In.V512i8(7), In.V512u8(14)));
        hash = Hash.Add(hash, AvxVnniInt8.V512.MultiplyWideningAndAdd(In.V512i32(11), In.V512i8(18), In.V512u8(25)));
        Check.Result(1726, "AvxVnniInt8.V512.MultiplyWideningAndAdd(Vector512<int>, Vector512<sbyte>, Vector512<byte>)", hash);
    }

    private static void M1727()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt8.V512.MultiplyWideningAndAdd(In.V512i32(0), In.V512i8(7), In.V512i8(14)));
        hash = Hash.Add(hash, AvxVnniInt8.V512.MultiplyWideningAndAdd(In.V512i32(11), In.V512i8(18), In.V512i8(25)));
        Check.Result(1727, "AvxVnniInt8.V512.MultiplyWideningAndAdd(Vector512<int>, Vector512<sbyte>, Vector512<sbyte>)", hash);
    }

    private static void M1728()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt8.V512.MultiplyWideningAndAdd(In.V512u32(0), In.V512u8(7), In.V512u8(14)));
        hash = Hash.Add(hash, AvxVnniInt8.V512.MultiplyWideningAndAdd(In.V512u32(11), In.V512u8(18), In.V512u8(25)));
        Check.Result(1728, "AvxVnniInt8.V512.MultiplyWideningAndAdd(Vector512<uint>, Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M1729()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt8.V512.MultiplyWideningAndAddSaturate(In.V512i32(0), In.V512i8(7), In.V512u8(14)));
        hash = Hash.Add(hash, AvxVnniInt8.V512.MultiplyWideningAndAddSaturate(In.V512i32(11), In.V512i8(18), In.V512u8(25)));
        Check.Result(1729, "AvxVnniInt8.V512.MultiplyWideningAndAddSaturate(Vector512<int>, Vector512<sbyte>, Vector512<byte>)", hash);
    }

    private static void M1730()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt8.V512.MultiplyWideningAndAddSaturate(In.V512i32(0), In.V512i8(7), In.V512i8(14)));
        hash = Hash.Add(hash, AvxVnniInt8.V512.MultiplyWideningAndAddSaturate(In.V512i32(11), In.V512i8(18), In.V512i8(25)));
        Check.Result(1730, "AvxVnniInt8.V512.MultiplyWideningAndAddSaturate(Vector512<int>, Vector512<sbyte>, Vector512<sbyte>)", hash);
    }

    private static void M1731()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt8.V512.MultiplyWideningAndAddSaturate(In.V512u32(0), In.V512u8(7), In.V512u8(14)));
        hash = Hash.Add(hash, AvxVnniInt8.V512.MultiplyWideningAndAddSaturate(In.V512u32(11), In.V512u8(18), In.V512u8(25)));
        Check.Result(1731, "AvxVnniInt8.V512.MultiplyWideningAndAddSaturate(Vector512<uint>, Vector512<byte>, Vector512<byte>)", hash);
    }
}

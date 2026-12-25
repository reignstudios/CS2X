// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class AvxVnniInt16Tests
{
    public static void Run()
    {
        Check.Begin("AvxVnniInt16", AvxVnniInt16.IsSupported);
        if (AvxVnniInt16.IsSupported)
        {
            M1696();
            M1697();
            M1698();
            M1699();
            M1700();
            M1701();
            M1702();
            M1703();
            M1704();
            M1705();
            M1706();
            M1707();
        }
        Check.End(12);
        Check.Begin("AvxVnniInt16.V512", AvxVnniInt16.V512.IsSupported);
        if (AvxVnniInt16.V512.IsSupported)
        {
            M1708();
            M1709();
            M1710();
            M1711();
            M1712();
            M1713();
        }
        Check.End(6);
    }

    private static void M1696()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt16.MultiplyWideningAndAdd(In.V128i32(0), In.V128i16(7), In.V128u16(14)));
        hash = Hash.Add(hash, AvxVnniInt16.MultiplyWideningAndAdd(In.V128i32(11), In.V128i16(18), In.V128u16(25)));
        Check.Result(1696, "AvxVnniInt16.MultiplyWideningAndAdd(Vector128<int>, Vector128<short>, Vector128<ushort>)", hash);
    }

    private static void M1697()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt16.MultiplyWideningAndAdd(In.V128i32(0), In.V128u16(7), In.V128i16(14)));
        hash = Hash.Add(hash, AvxVnniInt16.MultiplyWideningAndAdd(In.V128i32(11), In.V128u16(18), In.V128i16(25)));
        Check.Result(1697, "AvxVnniInt16.MultiplyWideningAndAdd(Vector128<int>, Vector128<ushort>, Vector128<short>)", hash);
    }

    private static void M1698()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt16.MultiplyWideningAndAdd(In.V128u32(0), In.V128u16(7), In.V128u16(14)));
        hash = Hash.Add(hash, AvxVnniInt16.MultiplyWideningAndAdd(In.V128u32(11), In.V128u16(18), In.V128u16(25)));
        Check.Result(1698, "AvxVnniInt16.MultiplyWideningAndAdd(Vector128<uint>, Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M1699()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt16.MultiplyWideningAndAddSaturate(In.V128i32(0), In.V128i16(7), In.V128u16(14)));
        hash = Hash.Add(hash, AvxVnniInt16.MultiplyWideningAndAddSaturate(In.V128i32(11), In.V128i16(18), In.V128u16(25)));
        Check.Result(1699, "AvxVnniInt16.MultiplyWideningAndAddSaturate(Vector128<int>, Vector128<short>, Vector128<ushort>)", hash);
    }

    private static void M1700()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt16.MultiplyWideningAndAddSaturate(In.V128i32(0), In.V128u16(7), In.V128i16(14)));
        hash = Hash.Add(hash, AvxVnniInt16.MultiplyWideningAndAddSaturate(In.V128i32(11), In.V128u16(18), In.V128i16(25)));
        Check.Result(1700, "AvxVnniInt16.MultiplyWideningAndAddSaturate(Vector128<int>, Vector128<ushort>, Vector128<short>)", hash);
    }

    private static void M1701()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt16.MultiplyWideningAndAddSaturate(In.V128u32(0), In.V128u16(7), In.V128u16(14)));
        hash = Hash.Add(hash, AvxVnniInt16.MultiplyWideningAndAddSaturate(In.V128u32(11), In.V128u16(18), In.V128u16(25)));
        Check.Result(1701, "AvxVnniInt16.MultiplyWideningAndAddSaturate(Vector128<uint>, Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M1702()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt16.MultiplyWideningAndAdd(In.V256i32(0), In.V256i16(7), In.V256u16(14)));
        hash = Hash.Add(hash, AvxVnniInt16.MultiplyWideningAndAdd(In.V256i32(11), In.V256i16(18), In.V256u16(25)));
        Check.Result(1702, "AvxVnniInt16.MultiplyWideningAndAdd(Vector256<int>, Vector256<short>, Vector256<ushort>)", hash);
    }

    private static void M1703()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt16.MultiplyWideningAndAdd(In.V256i32(0), In.V256u16(7), In.V256i16(14)));
        hash = Hash.Add(hash, AvxVnniInt16.MultiplyWideningAndAdd(In.V256i32(11), In.V256u16(18), In.V256i16(25)));
        Check.Result(1703, "AvxVnniInt16.MultiplyWideningAndAdd(Vector256<int>, Vector256<ushort>, Vector256<short>)", hash);
    }

    private static void M1704()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt16.MultiplyWideningAndAdd(In.V256u32(0), In.V256u16(7), In.V256u16(14)));
        hash = Hash.Add(hash, AvxVnniInt16.MultiplyWideningAndAdd(In.V256u32(11), In.V256u16(18), In.V256u16(25)));
        Check.Result(1704, "AvxVnniInt16.MultiplyWideningAndAdd(Vector256<uint>, Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M1705()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt16.MultiplyWideningAndAddSaturate(In.V256i32(0), In.V256i16(7), In.V256u16(14)));
        hash = Hash.Add(hash, AvxVnniInt16.MultiplyWideningAndAddSaturate(In.V256i32(11), In.V256i16(18), In.V256u16(25)));
        Check.Result(1705, "AvxVnniInt16.MultiplyWideningAndAddSaturate(Vector256<int>, Vector256<short>, Vector256<ushort>)", hash);
    }

    private static void M1706()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt16.MultiplyWideningAndAddSaturate(In.V256i32(0), In.V256u16(7), In.V256i16(14)));
        hash = Hash.Add(hash, AvxVnniInt16.MultiplyWideningAndAddSaturate(In.V256i32(11), In.V256u16(18), In.V256i16(25)));
        Check.Result(1706, "AvxVnniInt16.MultiplyWideningAndAddSaturate(Vector256<int>, Vector256<ushort>, Vector256<short>)", hash);
    }

    private static void M1707()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt16.MultiplyWideningAndAddSaturate(In.V256u32(0), In.V256u16(7), In.V256u16(14)));
        hash = Hash.Add(hash, AvxVnniInt16.MultiplyWideningAndAddSaturate(In.V256u32(11), In.V256u16(18), In.V256u16(25)));
        Check.Result(1707, "AvxVnniInt16.MultiplyWideningAndAddSaturate(Vector256<uint>, Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M1708()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt16.V512.MultiplyWideningAndAdd(In.V512i32(0), In.V512i16(7), In.V512u16(14)));
        hash = Hash.Add(hash, AvxVnniInt16.V512.MultiplyWideningAndAdd(In.V512i32(11), In.V512i16(18), In.V512u16(25)));
        Check.Result(1708, "AvxVnniInt16.V512.MultiplyWideningAndAdd(Vector512<int>, Vector512<short>, Vector512<ushort>)", hash);
    }

    private static void M1709()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt16.V512.MultiplyWideningAndAdd(In.V512i32(0), In.V512u16(7), In.V512i16(14)));
        hash = Hash.Add(hash, AvxVnniInt16.V512.MultiplyWideningAndAdd(In.V512i32(11), In.V512u16(18), In.V512i16(25)));
        Check.Result(1709, "AvxVnniInt16.V512.MultiplyWideningAndAdd(Vector512<int>, Vector512<ushort>, Vector512<short>)", hash);
    }

    private static void M1710()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt16.V512.MultiplyWideningAndAdd(In.V512u32(0), In.V512u16(7), In.V512u16(14)));
        hash = Hash.Add(hash, AvxVnniInt16.V512.MultiplyWideningAndAdd(In.V512u32(11), In.V512u16(18), In.V512u16(25)));
        Check.Result(1710, "AvxVnniInt16.V512.MultiplyWideningAndAdd(Vector512<uint>, Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M1711()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt16.V512.MultiplyWideningAndAddSaturate(In.V512i32(0), In.V512i16(7), In.V512u16(14)));
        hash = Hash.Add(hash, AvxVnniInt16.V512.MultiplyWideningAndAddSaturate(In.V512i32(11), In.V512i16(18), In.V512u16(25)));
        Check.Result(1711, "AvxVnniInt16.V512.MultiplyWideningAndAddSaturate(Vector512<int>, Vector512<short>, Vector512<ushort>)", hash);
    }

    private static void M1712()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt16.V512.MultiplyWideningAndAddSaturate(In.V512i32(0), In.V512u16(7), In.V512i16(14)));
        hash = Hash.Add(hash, AvxVnniInt16.V512.MultiplyWideningAndAddSaturate(In.V512i32(11), In.V512u16(18), In.V512i16(25)));
        Check.Result(1712, "AvxVnniInt16.V512.MultiplyWideningAndAddSaturate(Vector512<int>, Vector512<ushort>, Vector512<short>)", hash);
    }

    private static void M1713()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxVnniInt16.V512.MultiplyWideningAndAddSaturate(In.V512u32(0), In.V512u16(7), In.V512u16(14)));
        hash = Hash.Add(hash, AvxVnniInt16.V512.MultiplyWideningAndAddSaturate(In.V512u32(11), In.V512u16(18), In.V512u16(25)));
        Check.Result(1713, "AvxVnniInt16.V512.MultiplyWideningAndAddSaturate(Vector512<uint>, Vector512<ushort>, Vector512<ushort>)", hash);
    }
}

// Written by the generator of the intrinsics classes (see Extensions/X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using System.Runtime.Intrinsics.Extensions.X86;

public static class Avx512BitalgTests
{
    public static void Run()
    {
        Check.Begin("Avx512Bitalg", Avx512Bitalg.IsSupported);
        if (Avx512Bitalg.IsSupported)
        {
            M9();
            M10();
            M11();
            M12();
            M13();
        }
        Check.End(5);
        Check.Begin("Avx512Bitalg.VL", Avx512Bitalg.VL.IsSupported);
        if (Avx512Bitalg.VL.IsSupported)
        {
            M14();
            M15();
            M16();
            M17();
            M18();
            M19();
            M20();
            M21();
            M22();
            M23();
        }
        Check.End(10);
    }

    private static void M9()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Bitalg.PopCount(In.V512u8(0)));
        hash = Hash.Add(hash, Avx512Bitalg.PopCount(In.V512u8(11)));
        Check.Result(9, "Avx512Bitalg.PopCount(Vector512<byte>)", hash);
    }

    private static void M10()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Bitalg.PopCount(In.V512i8(0)));
        hash = Hash.Add(hash, Avx512Bitalg.PopCount(In.V512i8(11)));
        Check.Result(10, "Avx512Bitalg.PopCount(Vector512<sbyte>)", hash);
    }

    private static void M11()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Bitalg.PopCount(In.V512i16(0)));
        hash = Hash.Add(hash, Avx512Bitalg.PopCount(In.V512i16(11)));
        Check.Result(11, "Avx512Bitalg.PopCount(Vector512<short>)", hash);
    }

    private static void M12()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Bitalg.PopCount(In.V512u16(0)));
        hash = Hash.Add(hash, Avx512Bitalg.PopCount(In.V512u16(11)));
        Check.Result(12, "Avx512Bitalg.PopCount(Vector512<ushort>)", hash);
    }

    private static void M13()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Bitalg.ShuffleBits(In.V512u64(0), In.V512u8(7)));
        hash = Hash.Add(hash, Avx512Bitalg.ShuffleBits(In.V512u64(11), In.V512u8(18)));
        Check.Result(13, "Avx512Bitalg.ShuffleBits(Vector512<ulong>, Vector512<byte>)", hash);
    }

    private static void M14()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Bitalg.VL.PopCount(In.V128u8(0)));
        hash = Hash.Add(hash, Avx512Bitalg.VL.PopCount(In.V128u8(11)));
        Check.Result(14, "Avx512Bitalg.VL.PopCount(Vector128<byte>)", hash);
    }

    private static void M15()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Bitalg.VL.PopCount(In.V128i8(0)));
        hash = Hash.Add(hash, Avx512Bitalg.VL.PopCount(In.V128i8(11)));
        Check.Result(15, "Avx512Bitalg.VL.PopCount(Vector128<sbyte>)", hash);
    }

    private static void M16()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Bitalg.VL.PopCount(In.V128i16(0)));
        hash = Hash.Add(hash, Avx512Bitalg.VL.PopCount(In.V128i16(11)));
        Check.Result(16, "Avx512Bitalg.VL.PopCount(Vector128<short>)", hash);
    }

    private static void M17()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Bitalg.VL.PopCount(In.V128u16(0)));
        hash = Hash.Add(hash, Avx512Bitalg.VL.PopCount(In.V128u16(11)));
        Check.Result(17, "Avx512Bitalg.VL.PopCount(Vector128<ushort>)", hash);
    }

    private static void M18()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Bitalg.VL.ShuffleBits(In.V128u64(0), In.V128u8(7)));
        hash = Hash.Add(hash, Avx512Bitalg.VL.ShuffleBits(In.V128u64(11), In.V128u8(18)));
        Check.Result(18, "Avx512Bitalg.VL.ShuffleBits(Vector128<ulong>, Vector128<byte>)", hash);
    }

    private static void M19()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Bitalg.VL.PopCount(In.V256u8(0)));
        hash = Hash.Add(hash, Avx512Bitalg.VL.PopCount(In.V256u8(11)));
        Check.Result(19, "Avx512Bitalg.VL.PopCount(Vector256<byte>)", hash);
    }

    private static void M20()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Bitalg.VL.PopCount(In.V256i8(0)));
        hash = Hash.Add(hash, Avx512Bitalg.VL.PopCount(In.V256i8(11)));
        Check.Result(20, "Avx512Bitalg.VL.PopCount(Vector256<sbyte>)", hash);
    }

    private static void M21()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Bitalg.VL.PopCount(In.V256i16(0)));
        hash = Hash.Add(hash, Avx512Bitalg.VL.PopCount(In.V256i16(11)));
        Check.Result(21, "Avx512Bitalg.VL.PopCount(Vector256<short>)", hash);
    }

    private static void M22()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Bitalg.VL.PopCount(In.V256u16(0)));
        hash = Hash.Add(hash, Avx512Bitalg.VL.PopCount(In.V256u16(11)));
        Check.Result(22, "Avx512Bitalg.VL.PopCount(Vector256<ushort>)", hash);
    }

    private static void M23()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Bitalg.VL.ShuffleBits(In.V256u64(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx512Bitalg.VL.ShuffleBits(In.V256u64(11), In.V256u8(18)));
        Check.Result(23, "Avx512Bitalg.VL.ShuffleBits(Vector256<ulong>, Vector256<byte>)", hash);
    }
}

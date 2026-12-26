// Written by the generator of the intrinsics classes (see Extensions/X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using System.Runtime.Intrinsics.Extensions.X86;

public static class Avx512VpopcntdqTests
{
    public static void Run()
    {
        Check.Begin("Avx512Vpopcntdq", Avx512Vpopcntdq.IsSupported);
        if (Avx512Vpopcntdq.IsSupported)
        {
            M42();
            M43();
            M44();
            M45();
        }
        Check.End(4);
        Check.Begin("Avx512Vpopcntdq.VL", Avx512Vpopcntdq.VL.IsSupported);
        if (Avx512Vpopcntdq.VL.IsSupported)
        {
            M46();
            M47();
            M48();
            M49();
            M50();
            M51();
            M52();
            M53();
        }
        Check.End(8);
    }

    private static void M42()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vpopcntdq.PopCount(In.V512i32(0)));
        hash = Hash.Add(hash, Avx512Vpopcntdq.PopCount(In.V512i32(11)));
        Check.Result(42, "Avx512Vpopcntdq.PopCount(Vector512<int>)", hash);
    }

    private static void M43()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vpopcntdq.PopCount(In.V512u32(0)));
        hash = Hash.Add(hash, Avx512Vpopcntdq.PopCount(In.V512u32(11)));
        Check.Result(43, "Avx512Vpopcntdq.PopCount(Vector512<uint>)", hash);
    }

    private static void M44()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vpopcntdq.PopCount(In.V512i64(0)));
        hash = Hash.Add(hash, Avx512Vpopcntdq.PopCount(In.V512i64(11)));
        Check.Result(44, "Avx512Vpopcntdq.PopCount(Vector512<long>)", hash);
    }

    private static void M45()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vpopcntdq.PopCount(In.V512u64(0)));
        hash = Hash.Add(hash, Avx512Vpopcntdq.PopCount(In.V512u64(11)));
        Check.Result(45, "Avx512Vpopcntdq.PopCount(Vector512<ulong>)", hash);
    }

    private static void M46()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vpopcntdq.VL.PopCount(In.V128i32(0)));
        hash = Hash.Add(hash, Avx512Vpopcntdq.VL.PopCount(In.V128i32(11)));
        Check.Result(46, "Avx512Vpopcntdq.VL.PopCount(Vector128<int>)", hash);
    }

    private static void M47()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vpopcntdq.VL.PopCount(In.V128u32(0)));
        hash = Hash.Add(hash, Avx512Vpopcntdq.VL.PopCount(In.V128u32(11)));
        Check.Result(47, "Avx512Vpopcntdq.VL.PopCount(Vector128<uint>)", hash);
    }

    private static void M48()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vpopcntdq.VL.PopCount(In.V128i64(0)));
        hash = Hash.Add(hash, Avx512Vpopcntdq.VL.PopCount(In.V128i64(11)));
        Check.Result(48, "Avx512Vpopcntdq.VL.PopCount(Vector128<long>)", hash);
    }

    private static void M49()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vpopcntdq.VL.PopCount(In.V128u64(0)));
        hash = Hash.Add(hash, Avx512Vpopcntdq.VL.PopCount(In.V128u64(11)));
        Check.Result(49, "Avx512Vpopcntdq.VL.PopCount(Vector128<ulong>)", hash);
    }

    private static void M50()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vpopcntdq.VL.PopCount(In.V256i32(0)));
        hash = Hash.Add(hash, Avx512Vpopcntdq.VL.PopCount(In.V256i32(11)));
        Check.Result(50, "Avx512Vpopcntdq.VL.PopCount(Vector256<int>)", hash);
    }

    private static void M51()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vpopcntdq.VL.PopCount(In.V256u32(0)));
        hash = Hash.Add(hash, Avx512Vpopcntdq.VL.PopCount(In.V256u32(11)));
        Check.Result(51, "Avx512Vpopcntdq.VL.PopCount(Vector256<uint>)", hash);
    }

    private static void M52()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vpopcntdq.VL.PopCount(In.V256i64(0)));
        hash = Hash.Add(hash, Avx512Vpopcntdq.VL.PopCount(In.V256i64(11)));
        Check.Result(52, "Avx512Vpopcntdq.VL.PopCount(Vector256<long>)", hash);
    }

    private static void M53()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vpopcntdq.VL.PopCount(In.V256u64(0)));
        hash = Hash.Add(hash, Avx512Vpopcntdq.VL.PopCount(In.V256u64(11)));
        Check.Result(53, "Avx512Vpopcntdq.VL.PopCount(Vector256<ulong>)", hash);
    }
}

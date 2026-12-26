// Written by the generator of the intrinsics classes (see Extensions/X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using System.Runtime.Intrinsics.Extensions.X86;

public static class Avx512Vp2intersectTests
{
    public static void Run()
    {
        Check.Begin("Avx512Vp2intersect", Avx512Vp2intersect.IsSupported);
        if (Avx512Vp2intersect.IsSupported)
        {
            M30();
            M31();
            M32();
            M33();
        }
        Check.End(4);
        Check.Begin("Avx512Vp2intersect.VL", Avx512Vp2intersect.VL.IsSupported);
        if (Avx512Vp2intersect.VL.IsSupported)
        {
            M34();
            M35();
            M36();
            M37();
            M38();
            M39();
            M40();
            M41();
        }
        Check.End(8);
    }

    private static void M30()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vp2intersect.Intersect(In.V512i32(0), In.V512i32(7)).Left);
        hash = Hash.Add(hash, Avx512Vp2intersect.Intersect(In.V512i32(0), In.V512i32(7)).Right);
        hash = Hash.Add(hash, Avx512Vp2intersect.Intersect(In.V512i32(11), In.V512i32(18)).Left);
        hash = Hash.Add(hash, Avx512Vp2intersect.Intersect(In.V512i32(11), In.V512i32(18)).Right);
        Check.Result(30, "Avx512Vp2intersect.Intersect(Vector512<int>, Vector512<int>)", hash);
    }

    private static void M31()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vp2intersect.Intersect(In.V512u32(0), In.V512u32(7)).Left);
        hash = Hash.Add(hash, Avx512Vp2intersect.Intersect(In.V512u32(0), In.V512u32(7)).Right);
        hash = Hash.Add(hash, Avx512Vp2intersect.Intersect(In.V512u32(11), In.V512u32(18)).Left);
        hash = Hash.Add(hash, Avx512Vp2intersect.Intersect(In.V512u32(11), In.V512u32(18)).Right);
        Check.Result(31, "Avx512Vp2intersect.Intersect(Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M32()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vp2intersect.Intersect(In.V512i64(0), In.V512i64(7)).Left);
        hash = Hash.Add(hash, Avx512Vp2intersect.Intersect(In.V512i64(0), In.V512i64(7)).Right);
        hash = Hash.Add(hash, Avx512Vp2intersect.Intersect(In.V512i64(11), In.V512i64(18)).Left);
        hash = Hash.Add(hash, Avx512Vp2intersect.Intersect(In.V512i64(11), In.V512i64(18)).Right);
        Check.Result(32, "Avx512Vp2intersect.Intersect(Vector512<long>, Vector512<long>)", hash);
    }

    private static void M33()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vp2intersect.Intersect(In.V512u64(0), In.V512u64(7)).Left);
        hash = Hash.Add(hash, Avx512Vp2intersect.Intersect(In.V512u64(0), In.V512u64(7)).Right);
        hash = Hash.Add(hash, Avx512Vp2intersect.Intersect(In.V512u64(11), In.V512u64(18)).Left);
        hash = Hash.Add(hash, Avx512Vp2intersect.Intersect(In.V512u64(11), In.V512u64(18)).Right);
        Check.Result(33, "Avx512Vp2intersect.Intersect(Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M34()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V128i32(0), In.V128i32(7)).Left);
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V128i32(0), In.V128i32(7)).Right);
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V128i32(11), In.V128i32(18)).Left);
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V128i32(11), In.V128i32(18)).Right);
        Check.Result(34, "Avx512Vp2intersect.VL.Intersect(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M35()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V128u32(0), In.V128u32(7)).Left);
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V128u32(0), In.V128u32(7)).Right);
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V128u32(11), In.V128u32(18)).Left);
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V128u32(11), In.V128u32(18)).Right);
        Check.Result(35, "Avx512Vp2intersect.VL.Intersect(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M36()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V128i64(0), In.V128i64(7)).Left);
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V128i64(0), In.V128i64(7)).Right);
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V128i64(11), In.V128i64(18)).Left);
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V128i64(11), In.V128i64(18)).Right);
        Check.Result(36, "Avx512Vp2intersect.VL.Intersect(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M37()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V128u64(0), In.V128u64(7)).Left);
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V128u64(0), In.V128u64(7)).Right);
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V128u64(11), In.V128u64(18)).Left);
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V128u64(11), In.V128u64(18)).Right);
        Check.Result(37, "Avx512Vp2intersect.VL.Intersect(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M38()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V256i32(0), In.V256i32(7)).Left);
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V256i32(0), In.V256i32(7)).Right);
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V256i32(11), In.V256i32(18)).Left);
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V256i32(11), In.V256i32(18)).Right);
        Check.Result(38, "Avx512Vp2intersect.VL.Intersect(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M39()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V256u32(0), In.V256u32(7)).Left);
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V256u32(0), In.V256u32(7)).Right);
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V256u32(11), In.V256u32(18)).Left);
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V256u32(11), In.V256u32(18)).Right);
        Check.Result(39, "Avx512Vp2intersect.VL.Intersect(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M40()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V256i64(0), In.V256i64(7)).Left);
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V256i64(0), In.V256i64(7)).Right);
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V256i64(11), In.V256i64(18)).Left);
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V256i64(11), In.V256i64(18)).Right);
        Check.Result(40, "Avx512Vp2intersect.VL.Intersect(Vector256<long>, Vector256<long>)", hash);
    }

    private static void M41()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V256u64(0), In.V256u64(7)).Left);
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V256u64(0), In.V256u64(7)).Right);
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V256u64(11), In.V256u64(18)).Left);
        hash = Hash.Add(hash, Avx512Vp2intersect.VL.Intersect(In.V256u64(11), In.V256u64(18)).Right);
        Check.Result(41, "Avx512Vp2intersect.VL.Intersect(Vector256<ulong>, Vector256<ulong>)", hash);
    }
}

// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class Avx512CDTests
{
    public static void Run()
    {
        Check.Begin("Avx512CD", Avx512CD.IsSupported);
        if (Avx512CD.IsSupported)
        {
            M679();
            M680();
            M681();
            M682();
            M683();
            M684();
            M685();
            M686();
        }
        Check.End(8);
        Check.Begin("Avx512CD.VL", Avx512CD.VL.IsSupported);
        if (Avx512CD.VL.IsSupported)
        {
            M687();
            M688();
            M689();
            M690();
            M691();
            M692();
            M693();
            M694();
            M695();
            M696();
            M697();
            M698();
            M699();
            M700();
            M701();
            M702();
        }
        Check.End(16);
    }

    private static void M679()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512CD.LeadingZeroCount(In.V512i32(0)));
        hash = Hash.Add(hash, Avx512CD.LeadingZeroCount(In.V512i32(11)));
        Check.Result(679, "Avx512CD.LeadingZeroCount(Vector512<int>)", hash);
    }

    private static void M680()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512CD.LeadingZeroCount(In.V512u32(0)));
        hash = Hash.Add(hash, Avx512CD.LeadingZeroCount(In.V512u32(11)));
        Check.Result(680, "Avx512CD.LeadingZeroCount(Vector512<uint>)", hash);
    }

    private static void M681()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512CD.LeadingZeroCount(In.V512i64(0)));
        hash = Hash.Add(hash, Avx512CD.LeadingZeroCount(In.V512i64(11)));
        Check.Result(681, "Avx512CD.LeadingZeroCount(Vector512<long>)", hash);
    }

    private static void M682()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512CD.LeadingZeroCount(In.V512u64(0)));
        hash = Hash.Add(hash, Avx512CD.LeadingZeroCount(In.V512u64(11)));
        Check.Result(682, "Avx512CD.LeadingZeroCount(Vector512<ulong>)", hash);
    }

    private static void M683()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512CD.DetectConflicts(In.V512i32(0)));
        hash = Hash.Add(hash, Avx512CD.DetectConflicts(In.V512i32(11)));
        Check.Result(683, "Avx512CD.DetectConflicts(Vector512<int>)", hash);
    }

    private static void M684()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512CD.DetectConflicts(In.V512u32(0)));
        hash = Hash.Add(hash, Avx512CD.DetectConflicts(In.V512u32(11)));
        Check.Result(684, "Avx512CD.DetectConflicts(Vector512<uint>)", hash);
    }

    private static void M685()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512CD.DetectConflicts(In.V512i64(0)));
        hash = Hash.Add(hash, Avx512CD.DetectConflicts(In.V512i64(11)));
        Check.Result(685, "Avx512CD.DetectConflicts(Vector512<long>)", hash);
    }

    private static void M686()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512CD.DetectConflicts(In.V512u64(0)));
        hash = Hash.Add(hash, Avx512CD.DetectConflicts(In.V512u64(11)));
        Check.Result(686, "Avx512CD.DetectConflicts(Vector512<ulong>)", hash);
    }

    private static void M687()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512CD.VL.LeadingZeroCount(In.V256i32(0)));
        hash = Hash.Add(hash, Avx512CD.VL.LeadingZeroCount(In.V256i32(11)));
        Check.Result(687, "Avx512CD.VL.LeadingZeroCount(Vector256<int>)", hash);
    }

    private static void M688()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512CD.VL.LeadingZeroCount(In.V256u32(0)));
        hash = Hash.Add(hash, Avx512CD.VL.LeadingZeroCount(In.V256u32(11)));
        Check.Result(688, "Avx512CD.VL.LeadingZeroCount(Vector256<uint>)", hash);
    }

    private static void M689()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512CD.VL.LeadingZeroCount(In.V256i64(0)));
        hash = Hash.Add(hash, Avx512CD.VL.LeadingZeroCount(In.V256i64(11)));
        Check.Result(689, "Avx512CD.VL.LeadingZeroCount(Vector256<long>)", hash);
    }

    private static void M690()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512CD.VL.LeadingZeroCount(In.V256u64(0)));
        hash = Hash.Add(hash, Avx512CD.VL.LeadingZeroCount(In.V256u64(11)));
        Check.Result(690, "Avx512CD.VL.LeadingZeroCount(Vector256<ulong>)", hash);
    }

    private static void M691()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512CD.VL.DetectConflicts(In.V256i32(0)));
        hash = Hash.Add(hash, Avx512CD.VL.DetectConflicts(In.V256i32(11)));
        Check.Result(691, "Avx512CD.VL.DetectConflicts(Vector256<int>)", hash);
    }

    private static void M692()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512CD.VL.DetectConflicts(In.V256u32(0)));
        hash = Hash.Add(hash, Avx512CD.VL.DetectConflicts(In.V256u32(11)));
        Check.Result(692, "Avx512CD.VL.DetectConflicts(Vector256<uint>)", hash);
    }

    private static void M693()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512CD.VL.DetectConflicts(In.V256i64(0)));
        hash = Hash.Add(hash, Avx512CD.VL.DetectConflicts(In.V256i64(11)));
        Check.Result(693, "Avx512CD.VL.DetectConflicts(Vector256<long>)", hash);
    }

    private static void M694()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512CD.VL.DetectConflicts(In.V256u64(0)));
        hash = Hash.Add(hash, Avx512CD.VL.DetectConflicts(In.V256u64(11)));
        Check.Result(694, "Avx512CD.VL.DetectConflicts(Vector256<ulong>)", hash);
    }

    private static void M695()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512CD.VL.LeadingZeroCount(In.V128i32(0)));
        hash = Hash.Add(hash, Avx512CD.VL.LeadingZeroCount(In.V128i32(11)));
        Check.Result(695, "Avx512CD.VL.LeadingZeroCount(Vector128<int>)", hash);
    }

    private static void M696()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512CD.VL.LeadingZeroCount(In.V128u32(0)));
        hash = Hash.Add(hash, Avx512CD.VL.LeadingZeroCount(In.V128u32(11)));
        Check.Result(696, "Avx512CD.VL.LeadingZeroCount(Vector128<uint>)", hash);
    }

    private static void M697()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512CD.VL.LeadingZeroCount(In.V128i64(0)));
        hash = Hash.Add(hash, Avx512CD.VL.LeadingZeroCount(In.V128i64(11)));
        Check.Result(697, "Avx512CD.VL.LeadingZeroCount(Vector128<long>)", hash);
    }

    private static void M698()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512CD.VL.LeadingZeroCount(In.V128u64(0)));
        hash = Hash.Add(hash, Avx512CD.VL.LeadingZeroCount(In.V128u64(11)));
        Check.Result(698, "Avx512CD.VL.LeadingZeroCount(Vector128<ulong>)", hash);
    }

    private static void M699()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512CD.VL.DetectConflicts(In.V128i32(0)));
        hash = Hash.Add(hash, Avx512CD.VL.DetectConflicts(In.V128i32(11)));
        Check.Result(699, "Avx512CD.VL.DetectConflicts(Vector128<int>)", hash);
    }

    private static void M700()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512CD.VL.DetectConflicts(In.V128u32(0)));
        hash = Hash.Add(hash, Avx512CD.VL.DetectConflicts(In.V128u32(11)));
        Check.Result(700, "Avx512CD.VL.DetectConflicts(Vector128<uint>)", hash);
    }

    private static void M701()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512CD.VL.DetectConflicts(In.V128i64(0)));
        hash = Hash.Add(hash, Avx512CD.VL.DetectConflicts(In.V128i64(11)));
        Check.Result(701, "Avx512CD.VL.DetectConflicts(Vector128<long>)", hash);
    }

    private static void M702()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512CD.VL.DetectConflicts(In.V128u64(0)));
        hash = Hash.Add(hash, Avx512CD.VL.DetectConflicts(In.V128u64(11)));
        Check.Result(702, "Avx512CD.VL.DetectConflicts(Vector128<ulong>)", hash);
    }
}

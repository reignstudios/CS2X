// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class Ssse3Tests
{
    public static void Run()
    {
        Check.Begin("Ssse3", Ssse3.IsSupported);
        if (Ssse3.IsSupported)
        {
            M2260();
            M2261();
            M2262();
            M2263();
            M2264();
            M2265();
            M2266();
            M2267();
            M2268();
            M2269();
            M2270();
            M2271();
            M2272();
            M2273();
            M2274();
            M2275();
            M2276();
            M2277();
            M2278();
            M2279();
            M2280();
            M2281();
            M2282();
            M2283();
        }
        Check.End(24);
    }

    private static void M2260()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Ssse3.Abs(In.V128i8(0)));
        hash = Hash.Add(hash, Ssse3.Abs(In.V128i8(11)));
        Check.Result(2260, "Ssse3.Abs(Vector128<sbyte>)", hash);
    }

    private static void M2261()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Ssse3.Abs(In.V128i16(0)));
        hash = Hash.Add(hash, Ssse3.Abs(In.V128i16(11)));
        Check.Result(2261, "Ssse3.Abs(Vector128<short>)", hash);
    }

    private static void M2262()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Ssse3.Abs(In.V128i32(0)));
        hash = Hash.Add(hash, Ssse3.Abs(In.V128i32(11)));
        Check.Result(2262, "Ssse3.Abs(Vector128<int>)", hash);
    }

    private static void M2263()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Ssse3.AlignRight(In.V128i8(0), In.V128i8(7), 3));
        hash = Hash.Add(hash, Ssse3.AlignRight(In.V128i8(11), In.V128i8(18), 5));
        Check.Result(2263, "Ssse3.AlignRight(Vector128<sbyte>, Vector128<sbyte>, byte)", hash);
    }

    private static void M2264()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Ssse3.AlignRight(In.V128u8(0), In.V128u8(7), 3));
        hash = Hash.Add(hash, Ssse3.AlignRight(In.V128u8(11), In.V128u8(18), 5));
        Check.Result(2264, "Ssse3.AlignRight(Vector128<byte>, Vector128<byte>, byte)", hash);
    }

    private static void M2265()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Ssse3.AlignRight(In.V128i16(0), In.V128i16(7), 3));
        hash = Hash.Add(hash, Ssse3.AlignRight(In.V128i16(11), In.V128i16(18), 5));
        Check.Result(2265, "Ssse3.AlignRight(Vector128<short>, Vector128<short>, byte)", hash);
    }

    private static void M2266()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Ssse3.AlignRight(In.V128u16(0), In.V128u16(7), 3));
        hash = Hash.Add(hash, Ssse3.AlignRight(In.V128u16(11), In.V128u16(18), 5));
        Check.Result(2266, "Ssse3.AlignRight(Vector128<ushort>, Vector128<ushort>, byte)", hash);
    }

    private static void M2267()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Ssse3.AlignRight(In.V128i32(0), In.V128i32(7), 3));
        hash = Hash.Add(hash, Ssse3.AlignRight(In.V128i32(11), In.V128i32(18), 5));
        Check.Result(2267, "Ssse3.AlignRight(Vector128<int>, Vector128<int>, byte)", hash);
    }

    private static void M2268()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Ssse3.AlignRight(In.V128u32(0), In.V128u32(7), 3));
        hash = Hash.Add(hash, Ssse3.AlignRight(In.V128u32(11), In.V128u32(18), 5));
        Check.Result(2268, "Ssse3.AlignRight(Vector128<uint>, Vector128<uint>, byte)", hash);
    }

    private static void M2269()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Ssse3.AlignRight(In.V128i64(0), In.V128i64(7), 3));
        hash = Hash.Add(hash, Ssse3.AlignRight(In.V128i64(11), In.V128i64(18), 5));
        Check.Result(2269, "Ssse3.AlignRight(Vector128<long>, Vector128<long>, byte)", hash);
    }

    private static void M2270()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Ssse3.AlignRight(In.V128u64(0), In.V128u64(7), 3));
        hash = Hash.Add(hash, Ssse3.AlignRight(In.V128u64(11), In.V128u64(18), 5));
        Check.Result(2270, "Ssse3.AlignRight(Vector128<ulong>, Vector128<ulong>, byte)", hash);
    }

    private static void M2271()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Ssse3.HorizontalAdd(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Ssse3.HorizontalAdd(In.V128i16(11), In.V128i16(18)));
        Check.Result(2271, "Ssse3.HorizontalAdd(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2272()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Ssse3.HorizontalAdd(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Ssse3.HorizontalAdd(In.V128i32(11), In.V128i32(18)));
        Check.Result(2272, "Ssse3.HorizontalAdd(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M2273()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Ssse3.HorizontalAddSaturate(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Ssse3.HorizontalAddSaturate(In.V128i16(11), In.V128i16(18)));
        Check.Result(2273, "Ssse3.HorizontalAddSaturate(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2274()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Ssse3.HorizontalSubtract(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Ssse3.HorizontalSubtract(In.V128i16(11), In.V128i16(18)));
        Check.Result(2274, "Ssse3.HorizontalSubtract(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2275()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Ssse3.HorizontalSubtract(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Ssse3.HorizontalSubtract(In.V128i32(11), In.V128i32(18)));
        Check.Result(2275, "Ssse3.HorizontalSubtract(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M2276()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Ssse3.HorizontalSubtractSaturate(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Ssse3.HorizontalSubtractSaturate(In.V128i16(11), In.V128i16(18)));
        Check.Result(2276, "Ssse3.HorizontalSubtractSaturate(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2277()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Ssse3.MultiplyAddAdjacent(In.V128u8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Ssse3.MultiplyAddAdjacent(In.V128u8(11), In.V128i8(18)));
        Check.Result(2277, "Ssse3.MultiplyAddAdjacent(Vector128<byte>, Vector128<sbyte>)", hash);
    }

    private static void M2278()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Ssse3.MultiplyHighRoundScale(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Ssse3.MultiplyHighRoundScale(In.V128i16(11), In.V128i16(18)));
        Check.Result(2278, "Ssse3.MultiplyHighRoundScale(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2279()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Ssse3.Shuffle(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Ssse3.Shuffle(In.V128i8(11), In.V128i8(18)));
        Check.Result(2279, "Ssse3.Shuffle(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M2280()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Ssse3.Shuffle(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Ssse3.Shuffle(In.V128u8(11), In.V128u8(18)));
        Check.Result(2280, "Ssse3.Shuffle(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M2281()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Ssse3.Sign(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Ssse3.Sign(In.V128i8(11), In.V128i8(18)));
        Check.Result(2281, "Ssse3.Sign(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M2282()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Ssse3.Sign(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Ssse3.Sign(In.V128i16(11), In.V128i16(18)));
        Check.Result(2282, "Ssse3.Sign(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2283()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Ssse3.Sign(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Ssse3.Sign(In.V128i32(11), In.V128i32(18)));
        Check.Result(2283, "Ssse3.Sign(Vector128<int>, Vector128<int>)", hash);
    }
}

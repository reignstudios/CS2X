// Written by the generator of the intrinsics classes (see Arm/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;

public static class DpTests
{
    public static void Run()
    {
        Check.Begin("Dp", Dp.IsSupported);
        if (Dp.IsSupported)
        {
            M2117();
            M2118();
            M2119();
            M2120();
            M2121();
            M2122();
            M2123();
            M2124();
            M2125();
            M2126();
            M2127();
            M2128();
        }
        Check.End(12);
    }

    private static void M2117()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Dp.DotProduct(In.V128i32(0), In.V128i8(7), In.V128i8(14)));
        hash = Hash.Add(hash, Dp.DotProduct(In.V128i32(11), In.V128i8(18), In.V128i8(25)));
        Check.Result(2117, "Dp.DotProduct(Vector128<int>, Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M2118()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Dp.DotProduct(In.V128u32(0), In.V128u8(7), In.V128u8(14)));
        hash = Hash.Add(hash, Dp.DotProduct(In.V128u32(11), In.V128u8(18), In.V128u8(25)));
        Check.Result(2118, "Dp.DotProduct(Vector128<uint>, Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M2119()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Dp.DotProductBySelectedQuadruplet(In.V128i32(0), In.V128i8(7), In.V128i8(14), 3));
        hash = Hash.Add(hash, Dp.DotProductBySelectedQuadruplet(In.V128i32(11), In.V128i8(18), In.V128i8(25), 1));
        Check.Result(2119, "Dp.DotProductBySelectedQuadruplet(Vector128<int>, Vector128<sbyte>, Vector128<sbyte>, byte)", hash);
    }

    private static void M2120()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Dp.DotProductBySelectedQuadruplet(In.V128u32(0), In.V128u8(7), In.V128u8(14), 3));
        hash = Hash.Add(hash, Dp.DotProductBySelectedQuadruplet(In.V128u32(11), In.V128u8(18), In.V128u8(25), 1));
        Check.Result(2120, "Dp.DotProductBySelectedQuadruplet(Vector128<uint>, Vector128<byte>, Vector128<byte>, byte)", hash);
    }

    private static void M2121()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Dp.DotProduct(In.V64i32(0), In.V64i8(7), In.V64i8(14)));
        hash = Hash.Add(hash, Dp.DotProduct(In.V64i32(11), In.V64i8(18), In.V64i8(25)));
        Check.Result(2121, "Dp.DotProduct(Vector64<int>, Vector64<sbyte>, Vector64<sbyte>)", hash);
    }

    private static void M2122()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Dp.DotProduct(In.V64u32(0), In.V64u8(7), In.V64u8(14)));
        hash = Hash.Add(hash, Dp.DotProduct(In.V64u32(11), In.V64u8(18), In.V64u8(25)));
        Check.Result(2122, "Dp.DotProduct(Vector64<uint>, Vector64<byte>, Vector64<byte>)", hash);
    }

    private static void M2123()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Dp.DotProductBySelectedQuadruplet(In.V128i32(0), In.V128i8(7), In.V64i8(14), 1));
        hash = Hash.Add(hash, Dp.DotProductBySelectedQuadruplet(In.V128i32(11), In.V128i8(18), In.V64i8(25), 1));
        Check.Result(2123, "Dp.DotProductBySelectedQuadruplet(Vector128<int>, Vector128<sbyte>, Vector64<sbyte>, byte)", hash);
    }

    private static void M2124()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Dp.DotProductBySelectedQuadruplet(In.V128u32(0), In.V128u8(7), In.V64u8(14), 1));
        hash = Hash.Add(hash, Dp.DotProductBySelectedQuadruplet(In.V128u32(11), In.V128u8(18), In.V64u8(25), 1));
        Check.Result(2124, "Dp.DotProductBySelectedQuadruplet(Vector128<uint>, Vector128<byte>, Vector64<byte>, byte)", hash);
    }

    private static void M2125()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Dp.DotProductBySelectedQuadruplet(In.V64i32(0), In.V64i8(7), In.V128i8(14), 3));
        hash = Hash.Add(hash, Dp.DotProductBySelectedQuadruplet(In.V64i32(11), In.V64i8(18), In.V128i8(25), 1));
        Check.Result(2125, "Dp.DotProductBySelectedQuadruplet(Vector64<int>, Vector64<sbyte>, Vector128<sbyte>, byte)", hash);
    }

    private static void M2126()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Dp.DotProductBySelectedQuadruplet(In.V64i32(0), In.V64i8(7), In.V64i8(14), 1));
        hash = Hash.Add(hash, Dp.DotProductBySelectedQuadruplet(In.V64i32(11), In.V64i8(18), In.V64i8(25), 1));
        Check.Result(2126, "Dp.DotProductBySelectedQuadruplet(Vector64<int>, Vector64<sbyte>, Vector64<sbyte>, byte)", hash);
    }

    private static void M2127()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Dp.DotProductBySelectedQuadruplet(In.V64u32(0), In.V64u8(7), In.V128u8(14), 3));
        hash = Hash.Add(hash, Dp.DotProductBySelectedQuadruplet(In.V64u32(11), In.V64u8(18), In.V128u8(25), 1));
        Check.Result(2127, "Dp.DotProductBySelectedQuadruplet(Vector64<uint>, Vector64<byte>, Vector128<byte>, byte)", hash);
    }

    private static void M2128()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Dp.DotProductBySelectedQuadruplet(In.V64u32(0), In.V64u8(7), In.V64u8(14), 1));
        hash = Hash.Add(hash, Dp.DotProductBySelectedQuadruplet(In.V64u32(11), In.V64u8(18), In.V64u8(25), 1));
        Check.Result(2128, "Dp.DotProductBySelectedQuadruplet(Vector64<uint>, Vector64<byte>, Vector64<byte>, byte)", hash);
    }
}

// Written by the generator of the intrinsics classes (see Extensions/Arm/*.cs of the core library).
using System;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.Extensions.Arm;

public static class I8mmTests
{
    public static void Run()
    {
        Check.Begin("I8mm", I8mm.IsSupported);
        if (I8mm.IsSupported)
        {
            M125();
            M126();
            M127();
            M128();
            M129();
            M130();
            M131();
            M132();
            M133();
            M134();
            M135();
            M136();
            M137();
        }
        Check.End(13);
    }

    private static void M125()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, I8mm.DotProduct(In.V128i32(0), In.V128u8(7), In.V128i8(14)));
        hash = Hash.Add(hash, I8mm.DotProduct(In.V128i32(11), In.V128u8(18), In.V128i8(25)));
        Check.Result(125, "I8mm.DotProduct(Vector128<int>, Vector128<byte>, Vector128<sbyte>)", hash);
    }

    private static void M126()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, I8mm.DotProduct(In.V64i32(0), In.V64u8(7), In.V64i8(14)));
        hash = Hash.Add(hash, I8mm.DotProduct(In.V64i32(11), In.V64u8(18), In.V64i8(25)));
        Check.Result(126, "I8mm.DotProduct(Vector64<int>, Vector64<byte>, Vector64<sbyte>)", hash);
    }

    private static void M127()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, I8mm.DotProductBySelectedQuadruplet(In.V128i32(0), In.V128u8(7), In.V128i8(14), 3));
        hash = Hash.Add(hash, I8mm.DotProductBySelectedQuadruplet(In.V128i32(11), In.V128u8(18), In.V128i8(25), 1));
        Check.Result(127, "I8mm.DotProductBySelectedQuadruplet(Vector128<int>, Vector128<byte>, Vector128<sbyte>, byte)", hash);
    }

    private static void M128()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, I8mm.DotProductBySelectedQuadruplet(In.V128i32(0), In.V128u8(7), In.V64i8(14), 1));
        hash = Hash.Add(hash, I8mm.DotProductBySelectedQuadruplet(In.V128i32(11), In.V128u8(18), In.V64i8(25), 0));
        Check.Result(128, "I8mm.DotProductBySelectedQuadruplet(Vector128<int>, Vector128<byte>, Vector64<sbyte>, byte)", hash);
    }

    private static void M129()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, I8mm.DotProductBySelectedQuadruplet(In.V64i32(0), In.V64u8(7), In.V128i8(14), 3));
        hash = Hash.Add(hash, I8mm.DotProductBySelectedQuadruplet(In.V64i32(11), In.V64u8(18), In.V128i8(25), 1));
        Check.Result(129, "I8mm.DotProductBySelectedQuadruplet(Vector64<int>, Vector64<byte>, Vector128<sbyte>, byte)", hash);
    }

    private static void M130()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, I8mm.DotProductBySelectedQuadruplet(In.V64i32(0), In.V64u8(7), In.V64i8(14), 1));
        hash = Hash.Add(hash, I8mm.DotProductBySelectedQuadruplet(In.V64i32(11), In.V64u8(18), In.V64i8(25), 0));
        Check.Result(130, "I8mm.DotProductBySelectedQuadruplet(Vector64<int>, Vector64<byte>, Vector64<sbyte>, byte)", hash);
    }

    private static void M131()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, I8mm.DotProductBySelectedQuadruplet(In.V128i32(0), In.V128i8(7), In.V128u8(14), 3));
        hash = Hash.Add(hash, I8mm.DotProductBySelectedQuadruplet(In.V128i32(11), In.V128i8(18), In.V128u8(25), 1));
        Check.Result(131, "I8mm.DotProductBySelectedQuadruplet(Vector128<int>, Vector128<sbyte>, Vector128<byte>, byte)", hash);
    }

    private static void M132()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, I8mm.DotProductBySelectedQuadruplet(In.V128i32(0), In.V128i8(7), In.V64u8(14), 1));
        hash = Hash.Add(hash, I8mm.DotProductBySelectedQuadruplet(In.V128i32(11), In.V128i8(18), In.V64u8(25), 0));
        Check.Result(132, "I8mm.DotProductBySelectedQuadruplet(Vector128<int>, Vector128<sbyte>, Vector64<byte>, byte)", hash);
    }

    private static void M133()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, I8mm.DotProductBySelectedQuadruplet(In.V64i32(0), In.V64i8(7), In.V128u8(14), 3));
        hash = Hash.Add(hash, I8mm.DotProductBySelectedQuadruplet(In.V64i32(11), In.V64i8(18), In.V128u8(25), 1));
        Check.Result(133, "I8mm.DotProductBySelectedQuadruplet(Vector64<int>, Vector64<sbyte>, Vector128<byte>, byte)", hash);
    }

    private static void M134()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, I8mm.DotProductBySelectedQuadruplet(In.V64i32(0), In.V64i8(7), In.V64u8(14), 1));
        hash = Hash.Add(hash, I8mm.DotProductBySelectedQuadruplet(In.V64i32(11), In.V64i8(18), In.V64u8(25), 0));
        Check.Result(134, "I8mm.DotProductBySelectedQuadruplet(Vector64<int>, Vector64<sbyte>, Vector64<byte>, byte)", hash);
    }

    private static void M135()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, I8mm.MatrixMultiplyAdd(In.V128i32(0), In.V128i8(7), In.V128i8(14)));
        hash = Hash.Add(hash, I8mm.MatrixMultiplyAdd(In.V128i32(11), In.V128i8(18), In.V128i8(25)));
        Check.Result(135, "I8mm.MatrixMultiplyAdd(Vector128<int>, Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M136()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, I8mm.MatrixMultiplyAdd(In.V128u32(0), In.V128u8(7), In.V128u8(14)));
        hash = Hash.Add(hash, I8mm.MatrixMultiplyAdd(In.V128u32(11), In.V128u8(18), In.V128u8(25)));
        Check.Result(136, "I8mm.MatrixMultiplyAdd(Vector128<uint>, Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M137()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, I8mm.MatrixMultiplyAdd(In.V128i32(0), In.V128u8(7), In.V128i8(14)));
        hash = Hash.Add(hash, I8mm.MatrixMultiplyAdd(In.V128i32(11), In.V128u8(18), In.V128i8(25)));
        Check.Result(137, "I8mm.MatrixMultiplyAdd(Vector128<int>, Vector128<byte>, Vector128<sbyte>)", hash);
    }
}

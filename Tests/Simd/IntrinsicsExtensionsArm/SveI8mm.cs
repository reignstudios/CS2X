// Written by the generator of the intrinsics classes (see Extensions/Arm/*.cs of the core library).
using System;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.Extensions.Arm;

public static class SveI8mmTests
{
    public static void Run()
    {
        Check.Begin("SveI8mm", SveI8mm.IsSupported);
        if (SveI8mm.IsSupported)
        {
            M224();
            M225();
            M226();
            M227();
            M228();
            M229();
            M230();
        }
        Check.End(7);
    }

    private static void M224()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveI8mm.DotProduct(In.VTi32(0), In.VTu8(7), In.VTi8(14)));
        hash = Hash.Add(hash, SveI8mm.DotProduct(In.VTi32(11), In.VTu8(18), In.VTi8(25)));
        Check.Result(224, "SveI8mm.DotProduct(Vector<int>, Vector<byte>, Vector<sbyte>)", hash);
    }

    private static void M225()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveI8mm.DotProduct(In.VTi32(0), In.VTi8(7), In.VTu8(14)));
        hash = Hash.Add(hash, SveI8mm.DotProduct(In.VTi32(11), In.VTi8(18), In.VTu8(25)));
        Check.Result(225, "SveI8mm.DotProduct(Vector<int>, Vector<sbyte>, Vector<byte>)", hash);
    }

    private static void M226()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveI8mm.DotProductBySelectedQuadruplet(In.VTi32(0), In.VTu8(7), In.VTi8(14), 3));
        hash = Hash.Add(hash, SveI8mm.DotProductBySelectedQuadruplet(In.VTi32(11), In.VTu8(18), In.VTi8(25), 1));
        Check.Result(226, "SveI8mm.DotProductBySelectedQuadruplet(Vector<int>, Vector<byte>, Vector<sbyte>, byte)", hash);
    }

    private static void M227()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveI8mm.DotProductBySelectedQuadruplet(In.VTi32(0), In.VTi8(7), In.VTu8(14), 3));
        hash = Hash.Add(hash, SveI8mm.DotProductBySelectedQuadruplet(In.VTi32(11), In.VTi8(18), In.VTu8(25), 1));
        Check.Result(227, "SveI8mm.DotProductBySelectedQuadruplet(Vector<int>, Vector<sbyte>, Vector<byte>, byte)", hash);
    }

    private static void M228()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveI8mm.MatrixMultiplyAdd(In.VTi32(0), In.VTi8(7), In.VTi8(14)));
        hash = Hash.Add(hash, SveI8mm.MatrixMultiplyAdd(In.VTi32(11), In.VTi8(18), In.VTi8(25)));
        Check.Result(228, "SveI8mm.MatrixMultiplyAdd(Vector<int>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M229()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveI8mm.MatrixMultiplyAdd(In.VTu32(0), In.VTu8(7), In.VTu8(14)));
        hash = Hash.Add(hash, SveI8mm.MatrixMultiplyAdd(In.VTu32(11), In.VTu8(18), In.VTu8(25)));
        Check.Result(229, "SveI8mm.MatrixMultiplyAdd(Vector<uint>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M230()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveI8mm.MatrixMultiplyAdd(In.VTi32(0), In.VTu8(7), In.VTi8(14)));
        hash = Hash.Add(hash, SveI8mm.MatrixMultiplyAdd(In.VTi32(11), In.VTu8(18), In.VTi8(25)));
        Check.Result(230, "SveI8mm.MatrixMultiplyAdd(Vector<int>, Vector<byte>, Vector<sbyte>)", hash);
    }
}

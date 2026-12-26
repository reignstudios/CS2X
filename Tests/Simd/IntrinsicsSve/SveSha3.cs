// Written by the generator of the intrinsics classes (see Arm/Sve*.cs of the core library).
using System;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;

public static class SveSha3Tests
{
    public static void Run()
    {
        Check.Begin("SveSha3", SveSha3.IsSupported);
        if (SveSha3.IsSupported)
        {
            M1830();
            M1831();
        }
        Check.End(2);
    }

    private static void M1830()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveSha3.BitwiseRotateLeftBy1AndXor(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, SveSha3.BitwiseRotateLeftBy1AndXor(In.Vi64(11), In.Vi64(18)));
        Check.Result(1830, "SveSha3.BitwiseRotateLeftBy1AndXor(Vector<long>, Vector<long>)", hash);
    }

    private static void M1831()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveSha3.BitwiseRotateLeftBy1AndXor(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, SveSha3.BitwiseRotateLeftBy1AndXor(In.Vu64(11), In.Vu64(18)));
        Check.Result(1831, "SveSha3.BitwiseRotateLeftBy1AndXor(Vector<ulong>, Vector<ulong>)", hash);
    }
}

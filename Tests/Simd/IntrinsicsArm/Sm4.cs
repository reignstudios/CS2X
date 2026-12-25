// Written by the generator of the intrinsics classes (see Arm/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;

public static class Sm4Tests
{
    public static void Run()
    {
        Check.Begin("Sm4", Sm4.IsSupported);
        if (Sm4.IsSupported)
        {
            M2193();
            M2194();
        }
        Check.End(2);
    }

    private static void M2193()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sm4.Encode(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sm4.Encode(In.V128u32(11), In.V128u32(18)));
        Check.Result(2193, "Sm4.Encode(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M2194()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sm4.KeyUpdate(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sm4.KeyUpdate(In.V128u32(11), In.V128u32(18)));
        Check.Result(2194, "Sm4.KeyUpdate(Vector128<uint>, Vector128<uint>)", hash);
    }
}

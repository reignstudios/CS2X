// Written by the generator of the intrinsics classes (see Extensions/X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using System.Runtime.Intrinsics.Extensions.X86;

public static class Sm4Tests
{
    public static void Run()
    {
        Check.Begin("Sm4", Sm4.IsSupported);
        if (Sm4.IsSupported)
        {
            M89();
            M90();
            M91();
            M92();
        }
        Check.End(4);
    }

    private static void M89()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sm4.KeyExpansion(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sm4.KeyExpansion(In.V128u32(11), In.V128u32(18)));
        Check.Result(89, "Sm4.KeyExpansion(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M90()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sm4.KeyExpansion(In.V256u32(0), In.V256u32(7)));
        hash = Hash.Add(hash, Sm4.KeyExpansion(In.V256u32(11), In.V256u32(18)));
        Check.Result(90, "Sm4.KeyExpansion(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M91()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sm4.FourRounds(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sm4.FourRounds(In.V128u32(11), In.V128u32(18)));
        Check.Result(91, "Sm4.FourRounds(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M92()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sm4.FourRounds(In.V256u32(0), In.V256u32(7)));
        hash = Hash.Add(hash, Sm4.FourRounds(In.V256u32(11), In.V256u32(18)));
        Check.Result(92, "Sm4.FourRounds(Vector256<uint>, Vector256<uint>)", hash);
    }
}

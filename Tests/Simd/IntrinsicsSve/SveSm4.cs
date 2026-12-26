// Written by the generator of the intrinsics classes (see Arm/Sve*.cs of the core library).
using System;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;

public static class SveSm4Tests
{
    public static void Run()
    {
        Check.Begin("SveSm4", SveSm4.IsSupported);
        if (SveSm4.IsSupported)
        {
            M1832();
            M1833();
        }
        Check.End(2);
    }

    private static void M1832()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveSm4.Encode(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, SveSm4.Encode(In.Vu32(11), In.Vu32(18)));
        Check.Result(1832, "SveSm4.Encode(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1833()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveSm4.KeyUpdate(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, SveSm4.KeyUpdate(In.Vu32(11), In.Vu32(18)));
        Check.Result(1833, "SveSm4.KeyUpdate(Vector<uint>, Vector<uint>)", hash);
    }
}

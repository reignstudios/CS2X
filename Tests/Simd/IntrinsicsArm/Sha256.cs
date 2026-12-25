// Written by the generator of the intrinsics classes (see Arm/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;

public static class Sha256Tests
{
    public static void Run()
    {
        Check.Begin("Sha256", Sha256.IsSupported);
        if (Sha256.IsSupported)
        {
            M2171();
            M2172();
            M2173();
            M2174();
        }
        Check.End(4);
    }

    private static void M2171()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha256.HashUpdate1(In.V128u32(0), In.V128u32(7), In.V128u32(14)));
        hash = Hash.Add(hash, Sha256.HashUpdate1(In.V128u32(11), In.V128u32(18), In.V128u32(25)));
        Check.Result(2171, "Sha256.HashUpdate1(Vector128<uint>, Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M2172()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha256.HashUpdate2(In.V128u32(0), In.V128u32(7), In.V128u32(14)));
        hash = Hash.Add(hash, Sha256.HashUpdate2(In.V128u32(11), In.V128u32(18), In.V128u32(25)));
        Check.Result(2172, "Sha256.HashUpdate2(Vector128<uint>, Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M2173()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha256.ScheduleUpdate0(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sha256.ScheduleUpdate0(In.V128u32(11), In.V128u32(18)));
        Check.Result(2173, "Sha256.ScheduleUpdate0(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M2174()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha256.ScheduleUpdate1(In.V128u32(0), In.V128u32(7), In.V128u32(14)));
        hash = Hash.Add(hash, Sha256.ScheduleUpdate1(In.V128u32(11), In.V128u32(18), In.V128u32(25)));
        Check.Result(2174, "Sha256.ScheduleUpdate1(Vector128<uint>, Vector128<uint>, Vector128<uint>)", hash);
    }
}

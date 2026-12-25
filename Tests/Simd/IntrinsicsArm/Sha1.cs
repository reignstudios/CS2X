// Written by the generator of the intrinsics classes (see Arm/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;

public static class Sha1Tests
{
    public static void Run()
    {
        Check.Begin("Sha1", Sha1.IsSupported);
        if (Sha1.IsSupported)
        {
            M2165();
            M2166();
            M2167();
            M2168();
            M2169();
            M2170();
        }
        Check.End(6);
    }

    private static void M2165()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha1.ScheduleUpdate0(In.V128u32(0), In.V128u32(7), In.V128u32(14)));
        hash = Hash.Add(hash, Sha1.ScheduleUpdate0(In.V128u32(11), In.V128u32(18), In.V128u32(25)));
        Check.Result(2165, "Sha1.ScheduleUpdate0(Vector128<uint>, Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M2166()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha1.ScheduleUpdate1(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sha1.ScheduleUpdate1(In.V128u32(11), In.V128u32(18)));
        Check.Result(2166, "Sha1.ScheduleUpdate1(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M2167()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha1.FixedRotate(In.V64u32(0)));
        hash = Hash.Add(hash, Sha1.FixedRotate(In.V64u32(11)));
        Check.Result(2167, "Sha1.FixedRotate(Vector64<uint>)", hash);
    }

    private static void M2168()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha1.HashUpdateChoose(In.V128u32(0), In.V64u32(7), In.V128u32(14)));
        hash = Hash.Add(hash, Sha1.HashUpdateChoose(In.V128u32(11), In.V64u32(18), In.V128u32(25)));
        Check.Result(2168, "Sha1.HashUpdateChoose(Vector128<uint>, Vector64<uint>, Vector128<uint>)", hash);
    }

    private static void M2169()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha1.HashUpdateMajority(In.V128u32(0), In.V64u32(7), In.V128u32(14)));
        hash = Hash.Add(hash, Sha1.HashUpdateMajority(In.V128u32(11), In.V64u32(18), In.V128u32(25)));
        Check.Result(2169, "Sha1.HashUpdateMajority(Vector128<uint>, Vector64<uint>, Vector128<uint>)", hash);
    }

    private static void M2170()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha1.HashUpdateParity(In.V128u32(0), In.V64u32(7), In.V128u32(14)));
        hash = Hash.Add(hash, Sha1.HashUpdateParity(In.V128u32(11), In.V64u32(18), In.V128u32(25)));
        Check.Result(2170, "Sha1.HashUpdateParity(Vector128<uint>, Vector64<uint>, Vector128<uint>)", hash);
    }
}

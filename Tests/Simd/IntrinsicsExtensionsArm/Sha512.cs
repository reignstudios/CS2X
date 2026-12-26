// Written by the generator of the intrinsics classes (see Extensions/Arm/*.cs of the core library).
using System;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.Extensions.Arm;

public static class Sha512Tests
{
    public static void Run()
    {
        Check.Begin("Sha512", Sha512.IsSupported);
        if (Sha512.IsSupported)
        {
            M195();
            M196();
            M197();
            M198();
        }
        Check.End(4);
    }

    private static void M195()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha512.HashUpdate1(In.V128u64(0), In.V128u64(7), In.V128u64(14)));
        hash = Hash.Add(hash, Sha512.HashUpdate1(In.V128u64(11), In.V128u64(18), In.V128u64(25)));
        Check.Result(195, "Sha512.HashUpdate1(Vector128<ulong>, Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M196()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha512.HashUpdate2(In.V128u64(0), In.V128u64(7), In.V128u64(14)));
        hash = Hash.Add(hash, Sha512.HashUpdate2(In.V128u64(11), In.V128u64(18), In.V128u64(25)));
        Check.Result(196, "Sha512.HashUpdate2(Vector128<ulong>, Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M197()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha512.ScheduleUpdate0(In.V128u64(0), In.V128u64(7)));
        hash = Hash.Add(hash, Sha512.ScheduleUpdate0(In.V128u64(11), In.V128u64(18)));
        Check.Result(197, "Sha512.ScheduleUpdate0(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M198()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha512.ScheduleUpdate1(In.V128u64(0), In.V128u64(7), In.V128u64(14)));
        hash = Hash.Add(hash, Sha512.ScheduleUpdate1(In.V128u64(11), In.V128u64(18), In.V128u64(25)));
        Check.Result(198, "Sha512.ScheduleUpdate1(Vector128<ulong>, Vector128<ulong>, Vector128<ulong>)", hash);
    }
}

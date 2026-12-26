// Written by the generator of the intrinsics classes (see Extensions/Arm/*.cs of the core library).
using System;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.Extensions.Arm;

public static class Sm3Tests
{
    public static void Run()
    {
        Check.Begin("Sm3", Sm3.IsSupported);
        if (Sm3.IsSupported)
        {
            M199();
            M200();
            M201();
            M202();
            M203();
            M204();
            M205();
        }
        Check.End(7);
    }

    private static void M199()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sm3.Ss1(In.V128u32(0), In.V128u32(7), In.V128u32(14)));
        hash = Hash.Add(hash, Sm3.Ss1(In.V128u32(11), In.V128u32(18), In.V128u32(25)));
        Check.Result(199, "Sm3.Ss1(Vector128<uint>, Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M200()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sm3.Tt1A(In.V128u32(0), In.V128u32(7), In.V128u32(14), 3));
        hash = Hash.Add(hash, Sm3.Tt1A(In.V128u32(11), In.V128u32(18), In.V128u32(25), 1));
        Check.Result(200, "Sm3.Tt1A(Vector128<uint>, Vector128<uint>, Vector128<uint>, byte)", hash);
    }

    private static void M201()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sm3.Tt1B(In.V128u32(0), In.V128u32(7), In.V128u32(14), 3));
        hash = Hash.Add(hash, Sm3.Tt1B(In.V128u32(11), In.V128u32(18), In.V128u32(25), 1));
        Check.Result(201, "Sm3.Tt1B(Vector128<uint>, Vector128<uint>, Vector128<uint>, byte)", hash);
    }

    private static void M202()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sm3.Tt2A(In.V128u32(0), In.V128u32(7), In.V128u32(14), 3));
        hash = Hash.Add(hash, Sm3.Tt2A(In.V128u32(11), In.V128u32(18), In.V128u32(25), 1));
        Check.Result(202, "Sm3.Tt2A(Vector128<uint>, Vector128<uint>, Vector128<uint>, byte)", hash);
    }

    private static void M203()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sm3.Tt2B(In.V128u32(0), In.V128u32(7), In.V128u32(14), 3));
        hash = Hash.Add(hash, Sm3.Tt2B(In.V128u32(11), In.V128u32(18), In.V128u32(25), 1));
        Check.Result(203, "Sm3.Tt2B(Vector128<uint>, Vector128<uint>, Vector128<uint>, byte)", hash);
    }

    private static void M204()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sm3.ScheduleUpdate0(In.V128u32(0), In.V128u32(7), In.V128u32(14)));
        hash = Hash.Add(hash, Sm3.ScheduleUpdate0(In.V128u32(11), In.V128u32(18), In.V128u32(25)));
        Check.Result(204, "Sm3.ScheduleUpdate0(Vector128<uint>, Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M205()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sm3.ScheduleUpdate1(In.V128u32(0), In.V128u32(7), In.V128u32(14)));
        hash = Hash.Add(hash, Sm3.ScheduleUpdate1(In.V128u32(11), In.V128u32(18), In.V128u32(25)));
        Check.Result(205, "Sm3.ScheduleUpdate1(Vector128<uint>, Vector128<uint>, Vector128<uint>)", hash);
    }
}

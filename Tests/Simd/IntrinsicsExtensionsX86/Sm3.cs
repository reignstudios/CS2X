// Written by the generator of the intrinsics classes (see Extensions/X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using System.Runtime.Intrinsics.Extensions.X86;

public static class Sm3Tests
{
    public static void Run()
    {
        Check.Begin("Sm3", Sm3.IsSupported);
        if (Sm3.IsSupported)
        {
            M86();
            M87();
            M88();
        }
        Check.End(3);
    }

    private static void M86()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sm3.MessageSchedule1(In.V128u32(0), In.V128u32(7), In.V128u32(14)));
        hash = Hash.Add(hash, Sm3.MessageSchedule1(In.V128u32(11), In.V128u32(18), In.V128u32(25)));
        Check.Result(86, "Sm3.MessageSchedule1(Vector128<uint>, Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M87()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sm3.MessageSchedule2(In.V128u32(0), In.V128u32(7), In.V128u32(14)));
        hash = Hash.Add(hash, Sm3.MessageSchedule2(In.V128u32(11), In.V128u32(18), In.V128u32(25)));
        Check.Result(87, "Sm3.MessageSchedule2(Vector128<uint>, Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M88()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sm3.TwoRounds(In.V128u32(0), In.V128u32(7), In.V128u32(14), 62));
        hash = Hash.Add(hash, Sm3.TwoRounds(In.V128u32(11), In.V128u32(18), In.V128u32(25), 1));
        Check.Result(88, "Sm3.TwoRounds(Vector128<uint>, Vector128<uint>, Vector128<uint>, byte)", hash);
    }
}

// Written by the generator of the intrinsics classes (see Extensions/X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using System.Runtime.Intrinsics.Extensions.X86;

public static class ShaTests
{
    public static void Run()
    {
        Check.Begin("Sha", Sha.IsSupported);
        if (Sha.IsSupported)
        {
            M76();
            M77();
            M78();
            M79();
            M80();
            M81();
            M82();
        }
        Check.End(7);
    }

    private static void M76()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha.Sha1MessageSchedule1(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sha.Sha1MessageSchedule1(In.V128u32(11), In.V128u32(18)));
        Check.Result(76, "Sha.Sha1MessageSchedule1(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M77()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha.Sha1MessageSchedule2(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sha.Sha1MessageSchedule2(In.V128u32(11), In.V128u32(18)));
        Check.Result(77, "Sha.Sha1MessageSchedule2(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M78()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha.Sha1NextE(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sha.Sha1NextE(In.V128u32(11), In.V128u32(18)));
        Check.Result(78, "Sha.Sha1NextE(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M79()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha.Sha1FourRounds(In.V128u32(0), In.V128u32(7), 3));
        hash = Hash.Add(hash, Sha.Sha1FourRounds(In.V128u32(11), In.V128u32(18), 1));
        Check.Result(79, "Sha.Sha1FourRounds(Vector128<uint>, Vector128<uint>, byte)", hash);
    }

    private static void M80()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha.Sha256MessageSchedule1(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sha.Sha256MessageSchedule1(In.V128u32(11), In.V128u32(18)));
        Check.Result(80, "Sha.Sha256MessageSchedule1(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M81()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha.Sha256MessageSchedule2(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sha.Sha256MessageSchedule2(In.V128u32(11), In.V128u32(18)));
        Check.Result(81, "Sha.Sha256MessageSchedule2(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M82()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha.Sha256TwoRounds(In.V128u32(0), In.V128u32(7), In.V128u32(14)));
        hash = Hash.Add(hash, Sha.Sha256TwoRounds(In.V128u32(11), In.V128u32(18), In.V128u32(25)));
        Check.Result(82, "Sha.Sha256TwoRounds(Vector128<uint>, Vector128<uint>, Vector128<uint>)", hash);
    }
}

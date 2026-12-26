// Written by the generator of the intrinsics classes (see Extensions/X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using System.Runtime.Intrinsics.Extensions.X86;

public static class Sha512Tests
{
    public static void Run()
    {
        Check.Begin("Sha512", Sha512.IsSupported);
        if (Sha512.IsSupported)
        {
            M83();
            M84();
            M85();
        }
        Check.End(3);
    }

    private static void M83()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha512.MessageSchedule1(In.V256u64(0), In.V128u64(7)));
        hash = Hash.Add(hash, Sha512.MessageSchedule1(In.V256u64(11), In.V128u64(18)));
        Check.Result(83, "Sha512.MessageSchedule1(Vector256<ulong>, Vector128<ulong>)", hash);
    }

    private static void M84()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha512.MessageSchedule2(In.V256u64(0), In.V256u64(7)));
        hash = Hash.Add(hash, Sha512.MessageSchedule2(In.V256u64(11), In.V256u64(18)));
        Check.Result(84, "Sha512.MessageSchedule2(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M85()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha512.TwoRounds(In.V256u64(0), In.V256u64(7), In.V128u64(14)));
        hash = Hash.Add(hash, Sha512.TwoRounds(In.V256u64(11), In.V256u64(18), In.V128u64(25)));
        Check.Result(85, "Sha512.TwoRounds(Vector256<ulong>, Vector256<ulong>, Vector128<ulong>)", hash);
    }
}

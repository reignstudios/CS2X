// Written by the generator of the intrinsics classes (see Extensions/X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using System.Runtime.Intrinsics.Extensions.X86;

public static class AvxIfmaTests
{
    public static void Run()
    {
        Check.Begin("AvxIfma", AvxIfma.IsSupported);
        if (AvxIfma.IsSupported)
        {
            M54();
            M55();
            M56();
            M57();
        }
        Check.End(4);
    }

    private static void M54()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxIfma.MultiplyAdd52Low(In.V128u64(0), In.V128u64(7), In.V128u64(14)));
        hash = Hash.Add(hash, AvxIfma.MultiplyAdd52Low(In.V128u64(11), In.V128u64(18), In.V128u64(25)));
        Check.Result(54, "AvxIfma.MultiplyAdd52Low(Vector128<ulong>, Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M55()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxIfma.MultiplyAdd52High(In.V128u64(0), In.V128u64(7), In.V128u64(14)));
        hash = Hash.Add(hash, AvxIfma.MultiplyAdd52High(In.V128u64(11), In.V128u64(18), In.V128u64(25)));
        Check.Result(55, "AvxIfma.MultiplyAdd52High(Vector128<ulong>, Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M56()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxIfma.MultiplyAdd52Low(In.V256u64(0), In.V256u64(7), In.V256u64(14)));
        hash = Hash.Add(hash, AvxIfma.MultiplyAdd52Low(In.V256u64(11), In.V256u64(18), In.V256u64(25)));
        Check.Result(56, "AvxIfma.MultiplyAdd52Low(Vector256<ulong>, Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M57()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, AvxIfma.MultiplyAdd52High(In.V256u64(0), In.V256u64(7), In.V256u64(14)));
        hash = Hash.Add(hash, AvxIfma.MultiplyAdd52High(In.V256u64(11), In.V256u64(18), In.V256u64(25)));
        Check.Result(57, "AvxIfma.MultiplyAdd52High(Vector256<ulong>, Vector256<ulong>, Vector256<ulong>)", hash);
    }
}

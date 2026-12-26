// Written by the generator of the intrinsics classes (see Extensions/X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using System.Runtime.Intrinsics.Extensions.X86;

public static class Avx512IfmaTests
{
    public static void Run()
    {
        Check.Begin("Avx512Ifma", Avx512Ifma.IsSupported);
        if (Avx512Ifma.IsSupported)
        {
            M24();
            M25();
        }
        Check.End(2);
        Check.Begin("Avx512Ifma.VL", Avx512Ifma.VL.IsSupported);
        if (Avx512Ifma.VL.IsSupported)
        {
            M26();
            M27();
            M28();
            M29();
        }
        Check.End(4);
    }

    private static void M24()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Ifma.MultiplyAdd52Low(In.V512u64(0), In.V512u64(7), In.V512u64(14)));
        hash = Hash.Add(hash, Avx512Ifma.MultiplyAdd52Low(In.V512u64(11), In.V512u64(18), In.V512u64(25)));
        Check.Result(24, "Avx512Ifma.MultiplyAdd52Low(Vector512<ulong>, Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M25()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Ifma.MultiplyAdd52High(In.V512u64(0), In.V512u64(7), In.V512u64(14)));
        hash = Hash.Add(hash, Avx512Ifma.MultiplyAdd52High(In.V512u64(11), In.V512u64(18), In.V512u64(25)));
        Check.Result(25, "Avx512Ifma.MultiplyAdd52High(Vector512<ulong>, Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M26()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Ifma.VL.MultiplyAdd52Low(In.V128u64(0), In.V128u64(7), In.V128u64(14)));
        hash = Hash.Add(hash, Avx512Ifma.VL.MultiplyAdd52Low(In.V128u64(11), In.V128u64(18), In.V128u64(25)));
        Check.Result(26, "Avx512Ifma.VL.MultiplyAdd52Low(Vector128<ulong>, Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M27()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Ifma.VL.MultiplyAdd52High(In.V128u64(0), In.V128u64(7), In.V128u64(14)));
        hash = Hash.Add(hash, Avx512Ifma.VL.MultiplyAdd52High(In.V128u64(11), In.V128u64(18), In.V128u64(25)));
        Check.Result(27, "Avx512Ifma.VL.MultiplyAdd52High(Vector128<ulong>, Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M28()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Ifma.VL.MultiplyAdd52Low(In.V256u64(0), In.V256u64(7), In.V256u64(14)));
        hash = Hash.Add(hash, Avx512Ifma.VL.MultiplyAdd52Low(In.V256u64(11), In.V256u64(18), In.V256u64(25)));
        Check.Result(28, "Avx512Ifma.VL.MultiplyAdd52Low(Vector256<ulong>, Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M29()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Ifma.VL.MultiplyAdd52High(In.V256u64(0), In.V256u64(7), In.V256u64(14)));
        hash = Hash.Add(hash, Avx512Ifma.VL.MultiplyAdd52High(In.V256u64(11), In.V256u64(18), In.V256u64(25)));
        Check.Result(29, "Avx512Ifma.VL.MultiplyAdd52High(Vector256<ulong>, Vector256<ulong>, Vector256<ulong>)", hash);
    }
}

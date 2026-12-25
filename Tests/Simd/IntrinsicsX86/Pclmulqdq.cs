// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class PclmulqdqTests
{
    public static void Run()
    {
        Check.Begin("Pclmulqdq", Pclmulqdq.IsSupported);
        if (Pclmulqdq.IsSupported)
        {
            M1797();
            M1798();
        }
        Check.End(2);
        Check.Begin("Pclmulqdq.V256", Pclmulqdq.V256.IsSupported);
        if (Pclmulqdq.V256.IsSupported)
        {
            M1799();
            M1800();
        }
        Check.End(2);
        Check.Begin("Pclmulqdq.V512", Pclmulqdq.V512.IsSupported);
        if (Pclmulqdq.V512.IsSupported)
        {
            M1801();
            M1802();
        }
        Check.End(2);
    }

    private static void M1797()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Pclmulqdq.CarrylessMultiply(In.V128i64(0), In.V128i64(7), 179));
        hash = Hash.Add(hash, Pclmulqdq.CarrylessMultiply(In.V128i64(11), In.V128i64(18), 80));
        Check.Result(1797, "Pclmulqdq.CarrylessMultiply(Vector128<long>, Vector128<long>, byte)", hash);
    }

    private static void M1798()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Pclmulqdq.CarrylessMultiply(In.V128u64(0), In.V128u64(7), 179));
        hash = Hash.Add(hash, Pclmulqdq.CarrylessMultiply(In.V128u64(11), In.V128u64(18), 80));
        Check.Result(1798, "Pclmulqdq.CarrylessMultiply(Vector128<ulong>, Vector128<ulong>, byte)", hash);
    }

    private static void M1799()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Pclmulqdq.V256.CarrylessMultiply(In.V256i64(0), In.V256i64(7), 179));
        hash = Hash.Add(hash, Pclmulqdq.V256.CarrylessMultiply(In.V256i64(11), In.V256i64(18), 80));
        Check.Result(1799, "Pclmulqdq.V256.CarrylessMultiply(Vector256<long>, Vector256<long>, byte)", hash);
    }

    private static void M1800()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Pclmulqdq.V256.CarrylessMultiply(In.V256u64(0), In.V256u64(7), 179));
        hash = Hash.Add(hash, Pclmulqdq.V256.CarrylessMultiply(In.V256u64(11), In.V256u64(18), 80));
        Check.Result(1800, "Pclmulqdq.V256.CarrylessMultiply(Vector256<ulong>, Vector256<ulong>, byte)", hash);
    }

    private static void M1801()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Pclmulqdq.V512.CarrylessMultiply(In.V512i64(0), In.V512i64(7), 179));
        hash = Hash.Add(hash, Pclmulqdq.V512.CarrylessMultiply(In.V512i64(11), In.V512i64(18), 80));
        Check.Result(1801, "Pclmulqdq.V512.CarrylessMultiply(Vector512<long>, Vector512<long>, byte)", hash);
    }

    private static void M1802()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Pclmulqdq.V512.CarrylessMultiply(In.V512u64(0), In.V512u64(7), 179));
        hash = Hash.Add(hash, Pclmulqdq.V512.CarrylessMultiply(In.V512u64(11), In.V512u64(18), 80));
        Check.Result(1802, "Pclmulqdq.V512.CarrylessMultiply(Vector512<ulong>, Vector512<ulong>, byte)", hash);
    }
}

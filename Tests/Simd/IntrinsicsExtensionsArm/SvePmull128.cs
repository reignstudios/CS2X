// Written by the generator of the intrinsics classes (see Extensions/Arm/*.cs of the core library).
using System;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.Extensions.Arm;

public static class SvePmull128Tests
{
    public static void Run()
    {
        Check.Begin("SvePmull128", SvePmull128.IsSupported);
        if (SvePmull128.IsSupported)
        {
            M210();
            M211();
        }
        Check.End(2);
    }

    private static void M210()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SvePmull128.PolynomialMultiplyWideningEven(In.VTu64(0), In.VTu64(7)));
        hash = Hash.Add(hash, SvePmull128.PolynomialMultiplyWideningEven(In.VTu64(11), In.VTu64(18)));
        Check.Result(210, "SvePmull128.PolynomialMultiplyWideningEven(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M211()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SvePmull128.PolynomialMultiplyWideningOdd(In.VTu64(0), In.VTu64(7)));
        hash = Hash.Add(hash, SvePmull128.PolynomialMultiplyWideningOdd(In.VTu64(11), In.VTu64(18)));
        Check.Result(211, "SvePmull128.PolynomialMultiplyWideningOdd(Vector<ulong>, Vector<ulong>)", hash);
    }
}

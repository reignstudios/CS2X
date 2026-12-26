// Written by the generator of the intrinsics classes (see Extensions/Arm/*.cs of the core library).
using System;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.Extensions.Arm;

public static class FaminmaxTests
{
    public static void Run()
    {
        Check.Begin("Faminmax", Faminmax.IsSupported);
        if (Faminmax.IsSupported)
        {
            M189();
            M190();
            M191();
            M192();
            M193();
            M194();
        }
        Check.End(6);
    }

    private static void M189()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Faminmax.AbsoluteMax(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Faminmax.AbsoluteMax(In.V128f32(11), In.V128f32(18)));
        Check.Result(189, "Faminmax.AbsoluteMax(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M190()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Faminmax.AbsoluteMin(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Faminmax.AbsoluteMin(In.V128f32(11), In.V128f32(18)));
        Check.Result(190, "Faminmax.AbsoluteMin(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M191()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Faminmax.AbsoluteMax(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Faminmax.AbsoluteMax(In.V128f64(11), In.V128f64(18)));
        Check.Result(191, "Faminmax.AbsoluteMax(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M192()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Faminmax.AbsoluteMin(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Faminmax.AbsoluteMin(In.V128f64(11), In.V128f64(18)));
        Check.Result(192, "Faminmax.AbsoluteMin(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M193()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Faminmax.AbsoluteMax(In.V64f32(0), In.V64f32(7)));
        hash = Hash.Add(hash, Faminmax.AbsoluteMax(In.V64f32(11), In.V64f32(18)));
        Check.Result(193, "Faminmax.AbsoluteMax(Vector64<float>, Vector64<float>)", hash);
    }

    private static void M194()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Faminmax.AbsoluteMin(In.V64f32(0), In.V64f32(7)));
        hash = Hash.Add(hash, Faminmax.AbsoluteMin(In.V64f32(11), In.V64f32(18)));
        Check.Result(194, "Faminmax.AbsoluteMin(Vector64<float>, Vector64<float>)", hash);
    }
}

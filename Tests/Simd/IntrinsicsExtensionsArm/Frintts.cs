// Written by the generator of the intrinsics classes (see Extensions/Arm/*.cs of the core library).
using System;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.Extensions.Arm;

public static class FrinttsTests
{
    public static void Run()
    {
        Check.Begin("Frintts", Frintts.IsSupported);
        if (Frintts.IsSupported)
        {
            M161();
            M162();
            M163();
            M164();
            M165();
            M166();
            M167();
            M168();
            M169();
            M170();
            M171();
            M172();
            M173();
            M174();
            M175();
            M176();
            M177();
            M178();
            M179();
            M180();
        }
        Check.End(20);
    }

    private static void M161()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Frintts.RoundToInt32(In.V128f32(0)));
        hash = Hash.Add(hash, Frintts.RoundToInt32(In.V128f32(11)));
        Check.Result(161, "Frintts.RoundToInt32(Vector128<float>)", hash);
    }

    private static void M162()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Frintts.RoundToInt32(In.V128f64(0)));
        hash = Hash.Add(hash, Frintts.RoundToInt32(In.V128f64(11)));
        Check.Result(162, "Frintts.RoundToInt32(Vector128<double>)", hash);
    }

    private static void M163()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Frintts.RoundToInt32(In.V64f32(0)));
        hash = Hash.Add(hash, Frintts.RoundToInt32(In.V64f32(11)));
        Check.Result(163, "Frintts.RoundToInt32(Vector64<float>)", hash);
    }

    private static void M164()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Frintts.RoundToInt32(Data.F32[3]));
        hash = Hash.Add(hash, Frintts.RoundToInt32(Data.F32[14]));
        Check.Result(164, "Frintts.RoundToInt32(float)", hash);
    }

    private static void M165()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Frintts.RoundToInt32(Data.F64[3]));
        hash = Hash.Add(hash, Frintts.RoundToInt32(Data.F64[14]));
        Check.Result(165, "Frintts.RoundToInt32(double)", hash);
    }

    private static void M166()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Frintts.RoundToInt32TowardZero(In.V128f32(0)));
        hash = Hash.Add(hash, Frintts.RoundToInt32TowardZero(In.V128f32(11)));
        Check.Result(166, "Frintts.RoundToInt32TowardZero(Vector128<float>)", hash);
    }

    private static void M167()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Frintts.RoundToInt32TowardZero(In.V128f64(0)));
        hash = Hash.Add(hash, Frintts.RoundToInt32TowardZero(In.V128f64(11)));
        Check.Result(167, "Frintts.RoundToInt32TowardZero(Vector128<double>)", hash);
    }

    private static void M168()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Frintts.RoundToInt32TowardZero(In.V64f32(0)));
        hash = Hash.Add(hash, Frintts.RoundToInt32TowardZero(In.V64f32(11)));
        Check.Result(168, "Frintts.RoundToInt32TowardZero(Vector64<float>)", hash);
    }

    private static void M169()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Frintts.RoundToInt32TowardZero(Data.F32[3]));
        hash = Hash.Add(hash, Frintts.RoundToInt32TowardZero(Data.F32[14]));
        Check.Result(169, "Frintts.RoundToInt32TowardZero(float)", hash);
    }

    private static void M170()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Frintts.RoundToInt32TowardZero(Data.F64[3]));
        hash = Hash.Add(hash, Frintts.RoundToInt32TowardZero(Data.F64[14]));
        Check.Result(170, "Frintts.RoundToInt32TowardZero(double)", hash);
    }

    private static void M171()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Frintts.RoundToInt64(In.V128f32(0)));
        hash = Hash.Add(hash, Frintts.RoundToInt64(In.V128f32(11)));
        Check.Result(171, "Frintts.RoundToInt64(Vector128<float>)", hash);
    }

    private static void M172()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Frintts.RoundToInt64(In.V128f64(0)));
        hash = Hash.Add(hash, Frintts.RoundToInt64(In.V128f64(11)));
        Check.Result(172, "Frintts.RoundToInt64(Vector128<double>)", hash);
    }

    private static void M173()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Frintts.RoundToInt64(In.V64f32(0)));
        hash = Hash.Add(hash, Frintts.RoundToInt64(In.V64f32(11)));
        Check.Result(173, "Frintts.RoundToInt64(Vector64<float>)", hash);
    }

    private static void M174()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Frintts.RoundToInt64(Data.F32[3]));
        hash = Hash.Add(hash, Frintts.RoundToInt64(Data.F32[14]));
        Check.Result(174, "Frintts.RoundToInt64(float)", hash);
    }

    private static void M175()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Frintts.RoundToInt64(Data.F64[3]));
        hash = Hash.Add(hash, Frintts.RoundToInt64(Data.F64[14]));
        Check.Result(175, "Frintts.RoundToInt64(double)", hash);
    }

    private static void M176()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Frintts.RoundToInt64TowardZero(In.V128f32(0)));
        hash = Hash.Add(hash, Frintts.RoundToInt64TowardZero(In.V128f32(11)));
        Check.Result(176, "Frintts.RoundToInt64TowardZero(Vector128<float>)", hash);
    }

    private static void M177()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Frintts.RoundToInt64TowardZero(In.V128f64(0)));
        hash = Hash.Add(hash, Frintts.RoundToInt64TowardZero(In.V128f64(11)));
        Check.Result(177, "Frintts.RoundToInt64TowardZero(Vector128<double>)", hash);
    }

    private static void M178()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Frintts.RoundToInt64TowardZero(In.V64f32(0)));
        hash = Hash.Add(hash, Frintts.RoundToInt64TowardZero(In.V64f32(11)));
        Check.Result(178, "Frintts.RoundToInt64TowardZero(Vector64<float>)", hash);
    }

    private static void M179()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Frintts.RoundToInt64TowardZero(Data.F32[3]));
        hash = Hash.Add(hash, Frintts.RoundToInt64TowardZero(Data.F32[14]));
        Check.Result(179, "Frintts.RoundToInt64TowardZero(float)", hash);
    }

    private static void M180()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Frintts.RoundToInt64TowardZero(Data.F64[3]));
        hash = Hash.Add(hash, Frintts.RoundToInt64TowardZero(Data.F64[14]));
        Check.Result(180, "Frintts.RoundToInt64TowardZero(double)", hash);
    }
}

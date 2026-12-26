// Written by the generator of the intrinsics classes (see Extensions/Arm/*.cs of the core library).
using System;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.Extensions.Arm;

public static class FcmaTests
{
    public static void Run()
    {
        Check.Begin("Fcma", Fcma.IsSupported);
        if (Fcma.IsSupported)
        {
            M138();
            M139();
            M140();
            M141();
            M142();
            M143();
            M144();
            M145();
            M146();
            M147();
            M148();
            M149();
            M150();
            M151();
            M152();
            M153();
            M154();
            M155();
            M156();
            M157();
            M158();
            M159();
        }
        Check.End(22);
    }

    private static void M138()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fcma.AddRotate90(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Fcma.AddRotate90(In.V128f32(11), In.V128f32(18)));
        Check.Result(138, "Fcma.AddRotate90(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M139()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fcma.AddRotate270(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Fcma.AddRotate270(In.V128f32(11), In.V128f32(18)));
        Check.Result(139, "Fcma.AddRotate270(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M140()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fcma.MultiplyAdd(In.V128f32(0), In.V128f32(7), In.V128f32(14)));
        hash = Hash.Add(hash, Fcma.MultiplyAdd(In.V128f32(11), In.V128f32(18), In.V128f32(25)));
        Check.Result(140, "Fcma.MultiplyAdd(Vector128<float>, Vector128<float>, Vector128<float>)", hash);
    }

    private static void M141()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fcma.MultiplyAddRotate90(In.V128f32(0), In.V128f32(7), In.V128f32(14)));
        hash = Hash.Add(hash, Fcma.MultiplyAddRotate90(In.V128f32(11), In.V128f32(18), In.V128f32(25)));
        Check.Result(141, "Fcma.MultiplyAddRotate90(Vector128<float>, Vector128<float>, Vector128<float>)", hash);
    }

    private static void M142()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fcma.MultiplyAddRotate180(In.V128f32(0), In.V128f32(7), In.V128f32(14)));
        hash = Hash.Add(hash, Fcma.MultiplyAddRotate180(In.V128f32(11), In.V128f32(18), In.V128f32(25)));
        Check.Result(142, "Fcma.MultiplyAddRotate180(Vector128<float>, Vector128<float>, Vector128<float>)", hash);
    }

    private static void M143()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fcma.MultiplyAddRotate270(In.V128f32(0), In.V128f32(7), In.V128f32(14)));
        hash = Hash.Add(hash, Fcma.MultiplyAddRotate270(In.V128f32(11), In.V128f32(18), In.V128f32(25)));
        Check.Result(143, "Fcma.MultiplyAddRotate270(Vector128<float>, Vector128<float>, Vector128<float>)", hash);
    }

    private static void M144()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fcma.AddRotate90(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Fcma.AddRotate90(In.V128f64(11), In.V128f64(18)));
        Check.Result(144, "Fcma.AddRotate90(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M145()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fcma.AddRotate270(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Fcma.AddRotate270(In.V128f64(11), In.V128f64(18)));
        Check.Result(145, "Fcma.AddRotate270(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M146()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fcma.MultiplyAdd(In.V128f64(0), In.V128f64(7), In.V128f64(14)));
        hash = Hash.Add(hash, Fcma.MultiplyAdd(In.V128f64(11), In.V128f64(18), In.V128f64(25)));
        Check.Result(146, "Fcma.MultiplyAdd(Vector128<double>, Vector128<double>, Vector128<double>)", hash);
    }

    private static void M147()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fcma.MultiplyAddRotate90(In.V128f64(0), In.V128f64(7), In.V128f64(14)));
        hash = Hash.Add(hash, Fcma.MultiplyAddRotate90(In.V128f64(11), In.V128f64(18), In.V128f64(25)));
        Check.Result(147, "Fcma.MultiplyAddRotate90(Vector128<double>, Vector128<double>, Vector128<double>)", hash);
    }

    private static void M148()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fcma.MultiplyAddRotate180(In.V128f64(0), In.V128f64(7), In.V128f64(14)));
        hash = Hash.Add(hash, Fcma.MultiplyAddRotate180(In.V128f64(11), In.V128f64(18), In.V128f64(25)));
        Check.Result(148, "Fcma.MultiplyAddRotate180(Vector128<double>, Vector128<double>, Vector128<double>)", hash);
    }

    private static void M149()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fcma.MultiplyAddRotate270(In.V128f64(0), In.V128f64(7), In.V128f64(14)));
        hash = Hash.Add(hash, Fcma.MultiplyAddRotate270(In.V128f64(11), In.V128f64(18), In.V128f64(25)));
        Check.Result(149, "Fcma.MultiplyAddRotate270(Vector128<double>, Vector128<double>, Vector128<double>)", hash);
    }

    private static void M150()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fcma.AddRotate90(In.V64f32(0), In.V64f32(7)));
        hash = Hash.Add(hash, Fcma.AddRotate90(In.V64f32(11), In.V64f32(18)));
        Check.Result(150, "Fcma.AddRotate90(Vector64<float>, Vector64<float>)", hash);
    }

    private static void M151()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fcma.AddRotate270(In.V64f32(0), In.V64f32(7)));
        hash = Hash.Add(hash, Fcma.AddRotate270(In.V64f32(11), In.V64f32(18)));
        Check.Result(151, "Fcma.AddRotate270(Vector64<float>, Vector64<float>)", hash);
    }

    private static void M152()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fcma.MultiplyAdd(In.V64f32(0), In.V64f32(7), In.V64f32(14)));
        hash = Hash.Add(hash, Fcma.MultiplyAdd(In.V64f32(11), In.V64f32(18), In.V64f32(25)));
        Check.Result(152, "Fcma.MultiplyAdd(Vector64<float>, Vector64<float>, Vector64<float>)", hash);
    }

    private static void M153()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fcma.MultiplyAddRotate90(In.V64f32(0), In.V64f32(7), In.V64f32(14)));
        hash = Hash.Add(hash, Fcma.MultiplyAddRotate90(In.V64f32(11), In.V64f32(18), In.V64f32(25)));
        Check.Result(153, "Fcma.MultiplyAddRotate90(Vector64<float>, Vector64<float>, Vector64<float>)", hash);
    }

    private static void M154()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fcma.MultiplyAddRotate180(In.V64f32(0), In.V64f32(7), In.V64f32(14)));
        hash = Hash.Add(hash, Fcma.MultiplyAddRotate180(In.V64f32(11), In.V64f32(18), In.V64f32(25)));
        Check.Result(154, "Fcma.MultiplyAddRotate180(Vector64<float>, Vector64<float>, Vector64<float>)", hash);
    }

    private static void M155()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fcma.MultiplyAddRotate270(In.V64f32(0), In.V64f32(7), In.V64f32(14)));
        hash = Hash.Add(hash, Fcma.MultiplyAddRotate270(In.V64f32(11), In.V64f32(18), In.V64f32(25)));
        Check.Result(155, "Fcma.MultiplyAddRotate270(Vector64<float>, Vector64<float>, Vector64<float>)", hash);
    }

    private static void M156()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fcma.MultiplyAddBySelectedComplex(In.V128f32(0), In.V128f32(7), In.V128f32(14), 1));
        hash = Hash.Add(hash, Fcma.MultiplyAddBySelectedComplex(In.V128f32(11), In.V128f32(18), In.V128f32(25), 0));
        Check.Result(156, "Fcma.MultiplyAddBySelectedComplex(Vector128<float>, Vector128<float>, Vector128<float>, byte)", hash);
    }

    private static void M157()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fcma.MultiplyAddRotate90BySelectedComplex(In.V128f32(0), In.V128f32(7), In.V128f32(14), 1));
        hash = Hash.Add(hash, Fcma.MultiplyAddRotate90BySelectedComplex(In.V128f32(11), In.V128f32(18), In.V128f32(25), 0));
        Check.Result(157, "Fcma.MultiplyAddRotate90BySelectedComplex(Vector128<float>, Vector128<float>, Vector128<float>, byte)", hash);
    }

    private static void M158()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fcma.MultiplyAddRotate180BySelectedComplex(In.V128f32(0), In.V128f32(7), In.V128f32(14), 1));
        hash = Hash.Add(hash, Fcma.MultiplyAddRotate180BySelectedComplex(In.V128f32(11), In.V128f32(18), In.V128f32(25), 0));
        Check.Result(158, "Fcma.MultiplyAddRotate180BySelectedComplex(Vector128<float>, Vector128<float>, Vector128<float>, byte)", hash);
    }

    private static void M159()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fcma.MultiplyAddRotate270BySelectedComplex(In.V128f32(0), In.V128f32(7), In.V128f32(14), 1));
        hash = Hash.Add(hash, Fcma.MultiplyAddRotate270BySelectedComplex(In.V128f32(11), In.V128f32(18), In.V128f32(25), 0));
        Check.Result(159, "Fcma.MultiplyAddRotate270BySelectedComplex(Vector128<float>, Vector128<float>, Vector128<float>, byte)", hash);
    }
}

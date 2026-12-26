// Written by the generator of the intrinsics classes (see Extensions/Arm/*.cs of the core library).
using System;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.Extensions.Arm;

public static class Fp16FmlTests
{
    public static void Run()
    {
        Check.Begin("Fp16Fml", Fp16Fml.IsSupported);
        if (Fp16Fml.IsSupported)
        {
            M98();
            M99();
            M100();
            M101();
            M102();
            M103();
            M104();
            M105();
            M106();
            M107();
            M108();
            M109();
        }
        Check.End(12);
    }

    private static void M98()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fp16Fml.MultiplyWideningLowerAndAdd(In.V128f32(0), In.H128(7), In.H128(14)));
        hash = Hash.Add(hash, Fp16Fml.MultiplyWideningLowerAndAdd(In.V128f32(11), In.H128(18), In.H128(25)));
        Check.Result(98, "Fp16Fml.MultiplyWideningLowerAndAdd(Vector128<float>, Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M99()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fp16Fml.MultiplyWideningLowerAndSubtract(In.V128f32(0), In.H128(7), In.H128(14)));
        hash = Hash.Add(hash, Fp16Fml.MultiplyWideningLowerAndSubtract(In.V128f32(11), In.H128(18), In.H128(25)));
        Check.Result(99, "Fp16Fml.MultiplyWideningLowerAndSubtract(Vector128<float>, Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M100()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fp16Fml.MultiplyWideningUpperAndAdd(In.V128f32(0), In.H128(7), In.H128(14)));
        hash = Hash.Add(hash, Fp16Fml.MultiplyWideningUpperAndAdd(In.V128f32(11), In.H128(18), In.H128(25)));
        Check.Result(100, "Fp16Fml.MultiplyWideningUpperAndAdd(Vector128<float>, Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M101()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fp16Fml.MultiplyWideningUpperAndSubtract(In.V128f32(0), In.H128(7), In.H128(14)));
        hash = Hash.Add(hash, Fp16Fml.MultiplyWideningUpperAndSubtract(In.V128f32(11), In.H128(18), In.H128(25)));
        Check.Result(101, "Fp16Fml.MultiplyWideningUpperAndSubtract(Vector128<float>, Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M102()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fp16Fml.MultiplyWideningLowerAndAdd(In.V64f32(0), In.H64(7), In.H64(14)));
        hash = Hash.Add(hash, Fp16Fml.MultiplyWideningLowerAndAdd(In.V64f32(11), In.H64(18), In.H64(25)));
        Check.Result(102, "Fp16Fml.MultiplyWideningLowerAndAdd(Vector64<float>, Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M103()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fp16Fml.MultiplyWideningLowerAndSubtract(In.V64f32(0), In.H64(7), In.H64(14)));
        hash = Hash.Add(hash, Fp16Fml.MultiplyWideningLowerAndSubtract(In.V64f32(11), In.H64(18), In.H64(25)));
        Check.Result(103, "Fp16Fml.MultiplyWideningLowerAndSubtract(Vector64<float>, Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M104()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fp16Fml.MultiplyWideningUpperAndAdd(In.V64f32(0), In.H64(7), In.H64(14)));
        hash = Hash.Add(hash, Fp16Fml.MultiplyWideningUpperAndAdd(In.V64f32(11), In.H64(18), In.H64(25)));
        Check.Result(104, "Fp16Fml.MultiplyWideningUpperAndAdd(Vector64<float>, Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M105()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fp16Fml.MultiplyWideningUpperAndSubtract(In.V64f32(0), In.H64(7), In.H64(14)));
        hash = Hash.Add(hash, Fp16Fml.MultiplyWideningUpperAndSubtract(In.V64f32(11), In.H64(18), In.H64(25)));
        Check.Result(105, "Fp16Fml.MultiplyWideningUpperAndSubtract(Vector64<float>, Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M106()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fp16Fml.MultiplyWideningLowerBySelectedScalarAndAdd(In.V128f32(0), In.H128(7), In.H128(14), 7));
        hash = Hash.Add(hash, Fp16Fml.MultiplyWideningLowerBySelectedScalarAndAdd(In.V128f32(11), In.H128(18), In.H128(25), 1));
        Check.Result(106, "Fp16Fml.MultiplyWideningLowerBySelectedScalarAndAdd(Vector128<float>, Vector128<ushort>, Vector128<ushort>, byte)", hash);
    }

    private static void M107()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fp16Fml.MultiplyWideningLowerBySelectedScalarAndSubtract(In.V128f32(0), In.H128(7), In.H128(14), 7));
        hash = Hash.Add(hash, Fp16Fml.MultiplyWideningLowerBySelectedScalarAndSubtract(In.V128f32(11), In.H128(18), In.H128(25), 1));
        Check.Result(107, "Fp16Fml.MultiplyWideningLowerBySelectedScalarAndSubtract(Vector128<float>, Vector128<ushort>, Vector128<ushort>, byte)", hash);
    }

    private static void M108()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fp16Fml.MultiplyWideningUpperBySelectedScalarAndAdd(In.V128f32(0), In.H128(7), In.H128(14), 7));
        hash = Hash.Add(hash, Fp16Fml.MultiplyWideningUpperBySelectedScalarAndAdd(In.V128f32(11), In.H128(18), In.H128(25), 1));
        Check.Result(108, "Fp16Fml.MultiplyWideningUpperBySelectedScalarAndAdd(Vector128<float>, Vector128<ushort>, Vector128<ushort>, byte)", hash);
    }

    private static void M109()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fp16Fml.MultiplyWideningUpperBySelectedScalarAndSubtract(In.V128f32(0), In.H128(7), In.H128(14), 7));
        hash = Hash.Add(hash, Fp16Fml.MultiplyWideningUpperBySelectedScalarAndSubtract(In.V128f32(11), In.H128(18), In.H128(25), 1));
        Check.Result(109, "Fp16Fml.MultiplyWideningUpperBySelectedScalarAndSubtract(Vector128<float>, Vector128<ushort>, Vector128<ushort>, byte)", hash);
    }
}

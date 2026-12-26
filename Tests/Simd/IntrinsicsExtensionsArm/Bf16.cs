// Written by the generator of the intrinsics classes (see Extensions/Arm/*.cs of the core library).
using System;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.Extensions.Arm;

public static class Bf16Tests
{
    public static void Run()
    {
        Check.Begin("Bf16", Bf16.IsSupported);
        if (Bf16.IsSupported)
        {
            M110();
            M111();
            M112();
            M113();
            M114();
            M115();
            M116();
            M117();
            M118();
            M119();
            M120();
            M121();
            M122();
            M123();
            M124();
        }
        Check.End(15);
    }

    private static void M110()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bf16.DotProduct(In.V128f32(0), In.B128(7), In.B128(14)));
        hash = Hash.Add(hash, Bf16.DotProduct(In.V128f32(11), In.B128(18), In.B128(25)));
        Check.Result(110, "Bf16.DotProduct(Vector128<float>, Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M111()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bf16.DotProductBySelectedPair(In.V128f32(0), In.B128(7), In.B128(14), 3));
        hash = Hash.Add(hash, Bf16.DotProductBySelectedPair(In.V128f32(11), In.B128(18), In.B128(25), 1));
        Check.Result(111, "Bf16.DotProductBySelectedPair(Vector128<float>, Vector128<ushort>, Vector128<ushort>, byte)", hash);
    }

    private static void M112()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bf16.MatrixMultiplyAdd(In.V128f32(0), In.B128(7), In.B128(14)));
        hash = Hash.Add(hash, Bf16.MatrixMultiplyAdd(In.V128f32(11), In.B128(18), In.B128(25)));
        Check.Result(112, "Bf16.MatrixMultiplyAdd(Vector128<float>, Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M113()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bf16.MultiplyWideningEvenAndAdd(In.V128f32(0), In.B128(7), In.B128(14)));
        hash = Hash.Add(hash, Bf16.MultiplyWideningEvenAndAdd(In.V128f32(11), In.B128(18), In.B128(25)));
        Check.Result(113, "Bf16.MultiplyWideningEvenAndAdd(Vector128<float>, Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M114()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bf16.MultiplyWideningOddAndAdd(In.V128f32(0), In.B128(7), In.B128(14)));
        hash = Hash.Add(hash, Bf16.MultiplyWideningOddAndAdd(In.V128f32(11), In.B128(18), In.B128(25)));
        Check.Result(114, "Bf16.MultiplyWideningOddAndAdd(Vector128<float>, Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M115()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bf16.MultiplyWideningEvenBySelectedScalarAndAdd(In.V128f32(0), In.B128(7), In.B128(14), 7));
        hash = Hash.Add(hash, Bf16.MultiplyWideningEvenBySelectedScalarAndAdd(In.V128f32(11), In.B128(18), In.B128(25), 1));
        Check.Result(115, "Bf16.MultiplyWideningEvenBySelectedScalarAndAdd(Vector128<float>, Vector128<ushort>, Vector128<ushort>, byte)", hash);
    }

    private static void M116()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bf16.MultiplyWideningOddBySelectedScalarAndAdd(In.V128f32(0), In.B128(7), In.B128(14), 7));
        hash = Hash.Add(hash, Bf16.MultiplyWideningOddBySelectedScalarAndAdd(In.V128f32(11), In.B128(18), In.B128(25), 1));
        Check.Result(116, "Bf16.MultiplyWideningOddBySelectedScalarAndAdd(Vector128<float>, Vector128<ushort>, Vector128<ushort>, byte)", hash);
    }

    private static void M117()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bf16.ConvertToBFloat16(In.V128f32(0)));
        hash = Hash.Add(hash, Bf16.ConvertToBFloat16(In.V128f32(11)));
        Check.Result(117, "Bf16.ConvertToBFloat16(Vector128<float>)", hash);
    }

    private static void M118()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bf16.ConvertToBFloat16Lower(In.V128f32(0)));
        hash = Hash.Add(hash, Bf16.ConvertToBFloat16Lower(In.V128f32(11)));
        Check.Result(118, "Bf16.ConvertToBFloat16Lower(Vector128<float>)", hash);
    }

    private static void M119()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bf16.ConvertToBFloat16Upper(In.B128(0), In.V128f32(7)));
        hash = Hash.Add(hash, Bf16.ConvertToBFloat16Upper(In.B128(11), In.V128f32(18)));
        Check.Result(119, "Bf16.ConvertToBFloat16Upper(Vector128<ushort>, Vector128<float>)", hash);
    }

    private static void M120()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bf16.ConvertToSingle(In.B64(0)));
        hash = Hash.Add(hash, Bf16.ConvertToSingle(In.B64(11)));
        Check.Result(120, "Bf16.ConvertToSingle(Vector64<ushort>)", hash);
    }

    private static void M121()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bf16.ConvertToSingleLower(In.B128(0)));
        hash = Hash.Add(hash, Bf16.ConvertToSingleLower(In.B128(11)));
        Check.Result(121, "Bf16.ConvertToSingleLower(Vector128<ushort>)", hash);
    }

    private static void M122()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bf16.ConvertToSingleUpper(In.B128(0)));
        hash = Hash.Add(hash, Bf16.ConvertToSingleUpper(In.B128(11)));
        Check.Result(122, "Bf16.ConvertToSingleUpper(Vector128<ushort>)", hash);
    }

    private static void M123()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bf16.ConvertToBFloat16(Data.F32[3]));
        hash = Hash.Add(hash, Bf16.ConvertToBFloat16(Data.F32[14]));
        Check.Result(123, "Bf16.ConvertToBFloat16(float)", hash);
    }

    private static void M124()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bf16.ConvertToSingle(Data.B16[3]));
        hash = Hash.Add(hash, Bf16.ConvertToSingle(Data.B16[14]));
        Check.Result(124, "Bf16.ConvertToSingle(ushort)", hash);
    }
}

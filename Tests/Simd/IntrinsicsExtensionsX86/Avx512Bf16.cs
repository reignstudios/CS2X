// Written by the generator of the intrinsics classes (see Extensions/X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using System.Runtime.Intrinsics.Extensions.X86;

public static class Avx512Bf16Tests
{
    public static void Run()
    {
        Check.Begin("Avx512Bf16", Avx512Bf16.IsSupported);
        if (Avx512Bf16.IsSupported)
        {
            M0();
            M1();
            M2();
        }
        Check.End(3);
        Check.Begin("Avx512Bf16.VL", Avx512Bf16.VL.IsSupported);
        if (Avx512Bf16.VL.IsSupported)
        {
            M3();
            M4();
            M5();
            M6();
            M7();
            M8();
        }
        Check.End(6);
    }

    private static void M0()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Bf16.ConvertToBFloat16(In.V512f32(0)));
        hash = Hash.Add(hash, Avx512Bf16.ConvertToBFloat16(In.V512f32(11)));
        Check.Result(0, "Avx512Bf16.ConvertToBFloat16(Vector512<float>)", hash);
    }

    private static void M1()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Bf16.ConvertToBFloat16(In.V512f32(0), In.V512f32(7)));
        hash = Hash.Add(hash, Avx512Bf16.ConvertToBFloat16(In.V512f32(11), In.V512f32(18)));
        Check.Result(1, "Avx512Bf16.ConvertToBFloat16(Vector512<float>, Vector512<float>)", hash);
    }

    private static void M2()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Bf16.DotProduct(In.V512f32(0), In.V512u16(7), In.V512u16(14)));
        hash = Hash.Add(hash, Avx512Bf16.DotProduct(In.V512f32(11), In.V512u16(18), In.V512u16(25)));
        Check.Result(2, "Avx512Bf16.DotProduct(Vector512<float>, Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M3()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Bf16.VL.ConvertToBFloat16(In.V128f32(0)));
        hash = Hash.Add(hash, Avx512Bf16.VL.ConvertToBFloat16(In.V128f32(11)));
        Check.Result(3, "Avx512Bf16.VL.ConvertToBFloat16(Vector128<float>)", hash);
    }

    private static void M4()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Bf16.VL.ConvertToBFloat16(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Avx512Bf16.VL.ConvertToBFloat16(In.V128f32(11), In.V128f32(18)));
        Check.Result(4, "Avx512Bf16.VL.ConvertToBFloat16(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M5()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Bf16.VL.DotProduct(In.V128f32(0), In.V128u16(7), In.V128u16(14)));
        hash = Hash.Add(hash, Avx512Bf16.VL.DotProduct(In.V128f32(11), In.V128u16(18), In.V128u16(25)));
        Check.Result(5, "Avx512Bf16.VL.DotProduct(Vector128<float>, Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M6()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Bf16.VL.ConvertToBFloat16(In.V256f32(0)));
        hash = Hash.Add(hash, Avx512Bf16.VL.ConvertToBFloat16(In.V256f32(11)));
        Check.Result(6, "Avx512Bf16.VL.ConvertToBFloat16(Vector256<float>)", hash);
    }

    private static void M7()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Bf16.VL.ConvertToBFloat16(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx512Bf16.VL.ConvertToBFloat16(In.V256f32(11), In.V256f32(18)));
        Check.Result(7, "Avx512Bf16.VL.ConvertToBFloat16(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M8()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512Bf16.VL.DotProduct(In.V256f32(0), In.V256u16(7), In.V256u16(14)));
        hash = Hash.Add(hash, Avx512Bf16.VL.DotProduct(In.V256f32(11), In.V256u16(18), In.V256u16(25)));
        Check.Result(8, "Avx512Bf16.VL.DotProduct(Vector256<float>, Vector256<ushort>, Vector256<ushort>)", hash);
    }
}

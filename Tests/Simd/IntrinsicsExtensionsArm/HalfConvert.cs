// Written by the generator of the intrinsics classes (see Extensions/Arm/*.cs of the core library).
using System;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.Extensions.Arm;

public static class HalfConvertTests
{
    public static void Run()
    {
        Check.Begin("HalfConvert", HalfConvert.IsSupported);
        if (HalfConvert.IsSupported)
        {
            M0();
            M1();
            M2();
            M3();
            M4();
            M5();
        }
        Check.End(6);
    }

    private static void M0()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, HalfConvert.ConvertToSingle(In.H64(0)));
        hash = Hash.Add(hash, HalfConvert.ConvertToSingle(In.H64(11)));
        Check.Result(0, "HalfConvert.ConvertToSingle(Vector64<ushort>)", hash);
    }

    private static void M1()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, HalfConvert.ConvertToSingleUpper(In.H128(0)));
        hash = Hash.Add(hash, HalfConvert.ConvertToSingleUpper(In.H128(11)));
        Check.Result(1, "HalfConvert.ConvertToSingleUpper(Vector128<ushort>)", hash);
    }

    private static void M2()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, HalfConvert.ConvertToHalf(In.V128f32(0)));
        hash = Hash.AddHalf(hash, HalfConvert.ConvertToHalf(In.V128f32(11)));
        Check.Result(2, "HalfConvert.ConvertToHalf(Vector128<float>)", hash);
    }

    private static void M3()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, HalfConvert.ConvertToHalfUpper(In.H64(0), In.V128f32(7)));
        hash = Hash.AddHalf(hash, HalfConvert.ConvertToHalfUpper(In.H64(11), In.V128f32(18)));
        Check.Result(3, "HalfConvert.ConvertToHalfUpper(Vector64<ushort>, Vector128<float>)", hash);
    }

    private static void M4()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, HalfConvert.ConvertToSingle(Data.H16[3]));
        hash = Hash.Add(hash, HalfConvert.ConvertToSingle(Data.H16[14]));
        Check.Result(4, "HalfConvert.ConvertToSingle(ushort)", hash);
    }

    private static void M5()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, HalfConvert.ConvertToHalf(Data.F32[3]));
        hash = Hash.AddHalf(hash, HalfConvert.ConvertToHalf(Data.F32[14]));
        Check.Result(5, "HalfConvert.ConvertToHalf(float)", hash);
    }
}

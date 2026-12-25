// Written by the generator of the intrinsics classes (see Arm/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;

public static class ArmBaseTests
{
    public static void Run()
    {
        Check.Begin("ArmBase", ArmBase.IsSupported);
        if (ArmBase.IsSupported)
        {
            M0();
            M1();
            M2();
            M3();
            M4();
        }
        Check.End(5);
        Check.Begin("ArmBase.Arm64", ArmBase.Arm64.IsSupported);
        if (ArmBase.Arm64.IsSupported)
        {
            M5();
            M6();
            M7();
            M8();
            M9();
            M10();
            M11();
            M12();
        }
        Check.End(8);
    }

    private static void M0()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, ArmBase.LeadingZeroCount(Data.I32[3]));
        hash = Hash.Add(hash, ArmBase.LeadingZeroCount(Data.I32[14]));
        Check.Result(0, "ArmBase.LeadingZeroCount(int)", hash);
    }

    private static void M1()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, ArmBase.LeadingZeroCount(Data.U32[3]));
        hash = Hash.Add(hash, ArmBase.LeadingZeroCount(Data.U32[14]));
        Check.Result(1, "ArmBase.LeadingZeroCount(uint)", hash);
    }

    private static void M2()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, ArmBase.ReverseElementBits(Data.I32[3]));
        hash = Hash.Add(hash, ArmBase.ReverseElementBits(Data.I32[14]));
        Check.Result(2, "ArmBase.ReverseElementBits(int)", hash);
    }

    private static void M3()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, ArmBase.ReverseElementBits(Data.U32[3]));
        hash = Hash.Add(hash, ArmBase.ReverseElementBits(Data.U32[14]));
        Check.Result(3, "ArmBase.ReverseElementBits(uint)", hash);
    }

    private static void M4()
    {
        ulong hash = Hash.Start;
        ArmBase.Yield();
        hash = Hash.Mix(hash, 1UL);
        ArmBase.Yield();
        hash = Hash.Mix(hash, 1UL);
        Check.Result(4, "ArmBase.Yield()", hash);
    }

    private static void M5()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, ArmBase.Arm64.LeadingZeroCount(Data.I64[3]));
        hash = Hash.Add(hash, ArmBase.Arm64.LeadingZeroCount(Data.I64[14]));
        Check.Result(5, "ArmBase.Arm64.LeadingZeroCount(long)", hash);
    }

    private static void M6()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, ArmBase.Arm64.LeadingZeroCount(Data.U64[3]));
        hash = Hash.Add(hash, ArmBase.Arm64.LeadingZeroCount(Data.U64[14]));
        Check.Result(6, "ArmBase.Arm64.LeadingZeroCount(ulong)", hash);
    }

    private static void M7()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, ArmBase.Arm64.LeadingSignCount(Data.I32[3]));
        hash = Hash.Add(hash, ArmBase.Arm64.LeadingSignCount(Data.I32[14]));
        Check.Result(7, "ArmBase.Arm64.LeadingSignCount(int)", hash);
    }

    private static void M8()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, ArmBase.Arm64.LeadingSignCount(Data.I64[3]));
        hash = Hash.Add(hash, ArmBase.Arm64.LeadingSignCount(Data.I64[14]));
        Check.Result(8, "ArmBase.Arm64.LeadingSignCount(long)", hash);
    }

    private static void M9()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, ArmBase.Arm64.ReverseElementBits(Data.I64[3]));
        hash = Hash.Add(hash, ArmBase.Arm64.ReverseElementBits(Data.I64[14]));
        Check.Result(9, "ArmBase.Arm64.ReverseElementBits(long)", hash);
    }

    private static void M10()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, ArmBase.Arm64.ReverseElementBits(Data.U64[3]));
        hash = Hash.Add(hash, ArmBase.Arm64.ReverseElementBits(Data.U64[14]));
        Check.Result(10, "ArmBase.Arm64.ReverseElementBits(ulong)", hash);
    }

    private static void M11()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, ArmBase.Arm64.MultiplyHigh(Data.I64[3], Data.I64[10]));
        hash = Hash.Add(hash, ArmBase.Arm64.MultiplyHigh(Data.I64[14], Data.I64[21]));
        Check.Result(11, "ArmBase.Arm64.MultiplyHigh(long, long)", hash);
    }

    private static void M12()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, ArmBase.Arm64.MultiplyHigh(Data.U64[3], Data.U64[10]));
        hash = Hash.Add(hash, ArmBase.Arm64.MultiplyHigh(Data.U64[14], Data.U64[21]));
        Check.Result(12, "ArmBase.Arm64.MultiplyHigh(ulong, ulong)", hash);
    }
}

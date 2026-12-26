// Written by the generator of the intrinsics classes (see Extensions/Arm/*.cs of the core library).
using System;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.Extensions.Arm;

public static class Fp16Tests
{
    public static void Run()
    {
        Check.Begin("Fp16", Fp16.IsSupported);
        if (Fp16.IsSupported)
        {
            M6();
            M7();
            M8();
            M9();
            M10();
            M11();
            M12();
            M13();
            M14();
            M15();
            M16();
            M17();
            M18();
            M19();
            M20();
            M21();
            M22();
            M23();
            M24();
            M25();
            M26();
            M27();
            M28();
            M29();
            M30();
            M31();
            M32();
            M33();
            M34();
            M35();
            M36();
            M37();
            M38();
            M39();
            M40();
            M41();
            M42();
            M43();
            M44();
            M45();
            M46();
            M47();
            M48();
            M49();
            M50();
            M51();
            M52();
            M53();
            M54();
            M55();
            M56();
            M57();
            M58();
            M59();
            M60();
            M61();
            M62();
            M63();
            M64();
            M65();
            M66();
            M67();
            M68();
            M69();
            M70();
            M71();
            M72();
            M73();
            M74();
            M75();
            M76();
            M77();
            M78();
            M79();
            M80();
            M81();
            M82();
            M83();
            M84();
            M85();
            M86();
            M87();
            M88();
            M89();
            M90();
            M91();
            M92();
            M93();
            M94();
            M95();
            M96();
            M97();
        }
        Check.End(92);
    }

    private static void M6()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.Add(In.H128(0), In.H128(7)));
        hash = Hash.AddHalf(hash, Fp16.Add(In.H128(11), In.H128(18)));
        Check.Result(6, "Fp16.Add(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M7()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.Subtract(In.H128(0), In.H128(7)));
        hash = Hash.AddHalf(hash, Fp16.Subtract(In.H128(11), In.H128(18)));
        Check.Result(7, "Fp16.Subtract(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M8()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.Multiply(In.H128(0), In.H128(7)));
        hash = Hash.AddHalf(hash, Fp16.Multiply(In.H128(11), In.H128(18)));
        Check.Result(8, "Fp16.Multiply(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M9()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.Divide(In.H128(0), In.H128(7)));
        hash = Hash.AddHalf(hash, Fp16.Divide(In.H128(11), In.H128(18)));
        Check.Result(9, "Fp16.Divide(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M10()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.Max(In.H128(0), In.H128(7)));
        hash = Hash.AddHalf(hash, Fp16.Max(In.H128(11), In.H128(18)));
        Check.Result(10, "Fp16.Max(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M11()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.Min(In.H128(0), In.H128(7)));
        hash = Hash.AddHalf(hash, Fp16.Min(In.H128(11), In.H128(18)));
        Check.Result(11, "Fp16.Min(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M12()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.MaxNumber(In.H128(0), In.H128(7)));
        hash = Hash.AddHalf(hash, Fp16.MaxNumber(In.H128(11), In.H128(18)));
        Check.Result(12, "Fp16.MaxNumber(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M13()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.MinNumber(In.H128(0), In.H128(7)));
        hash = Hash.AddHalf(hash, Fp16.MinNumber(In.H128(11), In.H128(18)));
        Check.Result(13, "Fp16.MinNumber(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M14()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.AbsoluteDifference(In.H128(0), In.H128(7)));
        hash = Hash.AddHalf(hash, Fp16.AbsoluteDifference(In.H128(11), In.H128(18)));
        Check.Result(14, "Fp16.AbsoluteDifference(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M15()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.MultiplyExtended(In.H128(0), In.H128(7)));
        hash = Hash.AddHalf(hash, Fp16.MultiplyExtended(In.H128(11), In.H128(18)));
        Check.Result(15, "Fp16.MultiplyExtended(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M16()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.AddPairwise(In.H128(0), In.H128(7)));
        hash = Hash.AddHalf(hash, Fp16.AddPairwise(In.H128(11), In.H128(18)));
        Check.Result(16, "Fp16.AddPairwise(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M17()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.MaxPairwise(In.H128(0), In.H128(7)));
        hash = Hash.AddHalf(hash, Fp16.MaxPairwise(In.H128(11), In.H128(18)));
        Check.Result(17, "Fp16.MaxPairwise(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M18()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.MinPairwise(In.H128(0), In.H128(7)));
        hash = Hash.AddHalf(hash, Fp16.MinPairwise(In.H128(11), In.H128(18)));
        Check.Result(18, "Fp16.MinPairwise(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M19()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.MaxNumberPairwise(In.H128(0), In.H128(7)));
        hash = Hash.AddHalf(hash, Fp16.MaxNumberPairwise(In.H128(11), In.H128(18)));
        Check.Result(19, "Fp16.MaxNumberPairwise(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M20()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.MinNumberPairwise(In.H128(0), In.H128(7)));
        hash = Hash.AddHalf(hash, Fp16.MinNumberPairwise(In.H128(11), In.H128(18)));
        Check.Result(20, "Fp16.MinNumberPairwise(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M21()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.Abs(In.H128(0)));
        hash = Hash.AddHalf(hash, Fp16.Abs(In.H128(11)));
        Check.Result(21, "Fp16.Abs(Vector128<ushort>)", hash);
    }

    private static void M22()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.Negate(In.H128(0)));
        hash = Hash.AddHalf(hash, Fp16.Negate(In.H128(11)));
        Check.Result(22, "Fp16.Negate(Vector128<ushort>)", hash);
    }

    private static void M23()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.Sqrt(In.H128(0)));
        hash = Hash.AddHalf(hash, Fp16.Sqrt(In.H128(11)));
        Check.Result(23, "Fp16.Sqrt(Vector128<ushort>)", hash);
    }

    private static void M24()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.RoundToNearest(In.H128(0)));
        hash = Hash.AddHalf(hash, Fp16.RoundToNearest(In.H128(11)));
        Check.Result(24, "Fp16.RoundToNearest(Vector128<ushort>)", hash);
    }

    private static void M25()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.RoundAwayFromZero(In.H128(0)));
        hash = Hash.AddHalf(hash, Fp16.RoundAwayFromZero(In.H128(11)));
        Check.Result(25, "Fp16.RoundAwayFromZero(Vector128<ushort>)", hash);
    }

    private static void M26()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.RoundToNegativeInfinity(In.H128(0)));
        hash = Hash.AddHalf(hash, Fp16.RoundToNegativeInfinity(In.H128(11)));
        Check.Result(26, "Fp16.RoundToNegativeInfinity(Vector128<ushort>)", hash);
    }

    private static void M27()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.RoundToPositiveInfinity(In.H128(0)));
        hash = Hash.AddHalf(hash, Fp16.RoundToPositiveInfinity(In.H128(11)));
        Check.Result(27, "Fp16.RoundToPositiveInfinity(Vector128<ushort>)", hash);
    }

    private static void M28()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.RoundToZero(In.H128(0)));
        hash = Hash.AddHalf(hash, Fp16.RoundToZero(In.H128(11)));
        Check.Result(28, "Fp16.RoundToZero(Vector128<ushort>)", hash);
    }

    private static void M29()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.FusedMultiplyAdd(In.H128(0), In.H128(7), In.H128(14)));
        hash = Hash.AddHalf(hash, Fp16.FusedMultiplyAdd(In.H128(11), In.H128(18), In.H128(25)));
        Check.Result(29, "Fp16.FusedMultiplyAdd(Vector128<ushort>, Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M30()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.FusedMultiplySubtract(In.H128(0), In.H128(7), In.H128(14)));
        hash = Hash.AddHalf(hash, Fp16.FusedMultiplySubtract(In.H128(11), In.H128(18), In.H128(25)));
        Check.Result(30, "Fp16.FusedMultiplySubtract(Vector128<ushort>, Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M31()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.CompareEqual(In.H128(0), In.H128(7)));
        hash = Hash.AddHalf(hash, Fp16.CompareEqual(In.H128(11), In.H128(18)));
        Check.Result(31, "Fp16.CompareEqual(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M32()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.CompareGreaterThan(In.H128(0), In.H128(7)));
        hash = Hash.AddHalf(hash, Fp16.CompareGreaterThan(In.H128(11), In.H128(18)));
        Check.Result(32, "Fp16.CompareGreaterThan(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M33()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.CompareGreaterThanOrEqual(In.H128(0), In.H128(7)));
        hash = Hash.AddHalf(hash, Fp16.CompareGreaterThanOrEqual(In.H128(11), In.H128(18)));
        Check.Result(33, "Fp16.CompareGreaterThanOrEqual(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M34()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.CompareLessThan(In.H128(0), In.H128(7)));
        hash = Hash.AddHalf(hash, Fp16.CompareLessThan(In.H128(11), In.H128(18)));
        Check.Result(34, "Fp16.CompareLessThan(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M35()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.CompareLessThanOrEqual(In.H128(0), In.H128(7)));
        hash = Hash.AddHalf(hash, Fp16.CompareLessThanOrEqual(In.H128(11), In.H128(18)));
        Check.Result(35, "Fp16.CompareLessThanOrEqual(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M36()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.AbsoluteCompareGreaterThan(In.H128(0), In.H128(7)));
        hash = Hash.AddHalf(hash, Fp16.AbsoluteCompareGreaterThan(In.H128(11), In.H128(18)));
        Check.Result(36, "Fp16.AbsoluteCompareGreaterThan(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M37()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.AbsoluteCompareGreaterThanOrEqual(In.H128(0), In.H128(7)));
        hash = Hash.AddHalf(hash, Fp16.AbsoluteCompareGreaterThanOrEqual(In.H128(11), In.H128(18)));
        Check.Result(37, "Fp16.AbsoluteCompareGreaterThanOrEqual(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M38()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.AbsoluteCompareLessThan(In.H128(0), In.H128(7)));
        hash = Hash.AddHalf(hash, Fp16.AbsoluteCompareLessThan(In.H128(11), In.H128(18)));
        Check.Result(38, "Fp16.AbsoluteCompareLessThan(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M39()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.AbsoluteCompareLessThanOrEqual(In.H128(0), In.H128(7)));
        hash = Hash.AddHalf(hash, Fp16.AbsoluteCompareLessThanOrEqual(In.H128(11), In.H128(18)));
        Check.Result(39, "Fp16.AbsoluteCompareLessThanOrEqual(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M40()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fp16.ConvertToInt16RoundToZero(In.H128(0)));
        hash = Hash.Add(hash, Fp16.ConvertToInt16RoundToZero(In.H128(11)));
        Check.Result(40, "Fp16.ConvertToInt16RoundToZero(Vector128<ushort>)", hash);
    }

    private static void M41()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.ConvertToUInt16RoundToZero(In.H128(0)));
        hash = Hash.AddHalf(hash, Fp16.ConvertToUInt16RoundToZero(In.H128(11)));
        Check.Result(41, "Fp16.ConvertToUInt16RoundToZero(Vector128<ushort>)", hash);
    }

    private static void M42()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fp16.ConvertToInt16RoundToEven(In.H128(0)));
        hash = Hash.Add(hash, Fp16.ConvertToInt16RoundToEven(In.H128(11)));
        Check.Result(42, "Fp16.ConvertToInt16RoundToEven(Vector128<ushort>)", hash);
    }

    private static void M43()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.ConvertToUInt16RoundToEven(In.H128(0)));
        hash = Hash.AddHalf(hash, Fp16.ConvertToUInt16RoundToEven(In.H128(11)));
        Check.Result(43, "Fp16.ConvertToUInt16RoundToEven(Vector128<ushort>)", hash);
    }

    private static void M44()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fp16.ConvertToInt16RoundAwayFromZero(In.H128(0)));
        hash = Hash.Add(hash, Fp16.ConvertToInt16RoundAwayFromZero(In.H128(11)));
        Check.Result(44, "Fp16.ConvertToInt16RoundAwayFromZero(Vector128<ushort>)", hash);
    }

    private static void M45()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.ConvertToUInt16RoundAwayFromZero(In.H128(0)));
        hash = Hash.AddHalf(hash, Fp16.ConvertToUInt16RoundAwayFromZero(In.H128(11)));
        Check.Result(45, "Fp16.ConvertToUInt16RoundAwayFromZero(Vector128<ushort>)", hash);
    }

    private static void M46()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fp16.ConvertToInt16RoundToNegativeInfinity(In.H128(0)));
        hash = Hash.Add(hash, Fp16.ConvertToInt16RoundToNegativeInfinity(In.H128(11)));
        Check.Result(46, "Fp16.ConvertToInt16RoundToNegativeInfinity(Vector128<ushort>)", hash);
    }

    private static void M47()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.ConvertToUInt16RoundToNegativeInfinity(In.H128(0)));
        hash = Hash.AddHalf(hash, Fp16.ConvertToUInt16RoundToNegativeInfinity(In.H128(11)));
        Check.Result(47, "Fp16.ConvertToUInt16RoundToNegativeInfinity(Vector128<ushort>)", hash);
    }

    private static void M48()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fp16.ConvertToInt16RoundToPositiveInfinity(In.H128(0)));
        hash = Hash.Add(hash, Fp16.ConvertToInt16RoundToPositiveInfinity(In.H128(11)));
        Check.Result(48, "Fp16.ConvertToInt16RoundToPositiveInfinity(Vector128<ushort>)", hash);
    }

    private static void M49()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.ConvertToUInt16RoundToPositiveInfinity(In.H128(0)));
        hash = Hash.AddHalf(hash, Fp16.ConvertToUInt16RoundToPositiveInfinity(In.H128(11)));
        Check.Result(49, "Fp16.ConvertToUInt16RoundToPositiveInfinity(Vector128<ushort>)", hash);
    }

    private static void M50()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.ConvertToHalf(In.V128i16(0)));
        hash = Hash.AddHalf(hash, Fp16.ConvertToHalf(In.V128i16(11)));
        Check.Result(50, "Fp16.ConvertToHalf(Vector128<short>)", hash);
    }

    private static void M51()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.ConvertToHalfUnsigned(In.H128(0)));
        hash = Hash.AddHalf(hash, Fp16.ConvertToHalfUnsigned(In.H128(11)));
        Check.Result(51, "Fp16.ConvertToHalfUnsigned(Vector128<ushort>)", hash);
    }

    private static void M52()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.Add(In.H64(0), In.H64(7)));
        hash = Hash.AddHalf(hash, Fp16.Add(In.H64(11), In.H64(18)));
        Check.Result(52, "Fp16.Add(Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M53()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.Subtract(In.H64(0), In.H64(7)));
        hash = Hash.AddHalf(hash, Fp16.Subtract(In.H64(11), In.H64(18)));
        Check.Result(53, "Fp16.Subtract(Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M54()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.Multiply(In.H64(0), In.H64(7)));
        hash = Hash.AddHalf(hash, Fp16.Multiply(In.H64(11), In.H64(18)));
        Check.Result(54, "Fp16.Multiply(Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M55()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.Divide(In.H64(0), In.H64(7)));
        hash = Hash.AddHalf(hash, Fp16.Divide(In.H64(11), In.H64(18)));
        Check.Result(55, "Fp16.Divide(Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M56()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.Max(In.H64(0), In.H64(7)));
        hash = Hash.AddHalf(hash, Fp16.Max(In.H64(11), In.H64(18)));
        Check.Result(56, "Fp16.Max(Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M57()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.Min(In.H64(0), In.H64(7)));
        hash = Hash.AddHalf(hash, Fp16.Min(In.H64(11), In.H64(18)));
        Check.Result(57, "Fp16.Min(Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M58()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.MaxNumber(In.H64(0), In.H64(7)));
        hash = Hash.AddHalf(hash, Fp16.MaxNumber(In.H64(11), In.H64(18)));
        Check.Result(58, "Fp16.MaxNumber(Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M59()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.MinNumber(In.H64(0), In.H64(7)));
        hash = Hash.AddHalf(hash, Fp16.MinNumber(In.H64(11), In.H64(18)));
        Check.Result(59, "Fp16.MinNumber(Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M60()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.AbsoluteDifference(In.H64(0), In.H64(7)));
        hash = Hash.AddHalf(hash, Fp16.AbsoluteDifference(In.H64(11), In.H64(18)));
        Check.Result(60, "Fp16.AbsoluteDifference(Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M61()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.MultiplyExtended(In.H64(0), In.H64(7)));
        hash = Hash.AddHalf(hash, Fp16.MultiplyExtended(In.H64(11), In.H64(18)));
        Check.Result(61, "Fp16.MultiplyExtended(Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M62()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.AddPairwise(In.H64(0), In.H64(7)));
        hash = Hash.AddHalf(hash, Fp16.AddPairwise(In.H64(11), In.H64(18)));
        Check.Result(62, "Fp16.AddPairwise(Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M63()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.MaxPairwise(In.H64(0), In.H64(7)));
        hash = Hash.AddHalf(hash, Fp16.MaxPairwise(In.H64(11), In.H64(18)));
        Check.Result(63, "Fp16.MaxPairwise(Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M64()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.MinPairwise(In.H64(0), In.H64(7)));
        hash = Hash.AddHalf(hash, Fp16.MinPairwise(In.H64(11), In.H64(18)));
        Check.Result(64, "Fp16.MinPairwise(Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M65()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.MaxNumberPairwise(In.H64(0), In.H64(7)));
        hash = Hash.AddHalf(hash, Fp16.MaxNumberPairwise(In.H64(11), In.H64(18)));
        Check.Result(65, "Fp16.MaxNumberPairwise(Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M66()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.MinNumberPairwise(In.H64(0), In.H64(7)));
        hash = Hash.AddHalf(hash, Fp16.MinNumberPairwise(In.H64(11), In.H64(18)));
        Check.Result(66, "Fp16.MinNumberPairwise(Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M67()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.Abs(In.H64(0)));
        hash = Hash.AddHalf(hash, Fp16.Abs(In.H64(11)));
        Check.Result(67, "Fp16.Abs(Vector64<ushort>)", hash);
    }

    private static void M68()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.Negate(In.H64(0)));
        hash = Hash.AddHalf(hash, Fp16.Negate(In.H64(11)));
        Check.Result(68, "Fp16.Negate(Vector64<ushort>)", hash);
    }

    private static void M69()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.Sqrt(In.H64(0)));
        hash = Hash.AddHalf(hash, Fp16.Sqrt(In.H64(11)));
        Check.Result(69, "Fp16.Sqrt(Vector64<ushort>)", hash);
    }

    private static void M70()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.RoundToNearest(In.H64(0)));
        hash = Hash.AddHalf(hash, Fp16.RoundToNearest(In.H64(11)));
        Check.Result(70, "Fp16.RoundToNearest(Vector64<ushort>)", hash);
    }

    private static void M71()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.RoundAwayFromZero(In.H64(0)));
        hash = Hash.AddHalf(hash, Fp16.RoundAwayFromZero(In.H64(11)));
        Check.Result(71, "Fp16.RoundAwayFromZero(Vector64<ushort>)", hash);
    }

    private static void M72()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.RoundToNegativeInfinity(In.H64(0)));
        hash = Hash.AddHalf(hash, Fp16.RoundToNegativeInfinity(In.H64(11)));
        Check.Result(72, "Fp16.RoundToNegativeInfinity(Vector64<ushort>)", hash);
    }

    private static void M73()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.RoundToPositiveInfinity(In.H64(0)));
        hash = Hash.AddHalf(hash, Fp16.RoundToPositiveInfinity(In.H64(11)));
        Check.Result(73, "Fp16.RoundToPositiveInfinity(Vector64<ushort>)", hash);
    }

    private static void M74()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.RoundToZero(In.H64(0)));
        hash = Hash.AddHalf(hash, Fp16.RoundToZero(In.H64(11)));
        Check.Result(74, "Fp16.RoundToZero(Vector64<ushort>)", hash);
    }

    private static void M75()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.FusedMultiplyAdd(In.H64(0), In.H64(7), In.H64(14)));
        hash = Hash.AddHalf(hash, Fp16.FusedMultiplyAdd(In.H64(11), In.H64(18), In.H64(25)));
        Check.Result(75, "Fp16.FusedMultiplyAdd(Vector64<ushort>, Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M76()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.FusedMultiplySubtract(In.H64(0), In.H64(7), In.H64(14)));
        hash = Hash.AddHalf(hash, Fp16.FusedMultiplySubtract(In.H64(11), In.H64(18), In.H64(25)));
        Check.Result(76, "Fp16.FusedMultiplySubtract(Vector64<ushort>, Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M77()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.CompareEqual(In.H64(0), In.H64(7)));
        hash = Hash.AddHalf(hash, Fp16.CompareEqual(In.H64(11), In.H64(18)));
        Check.Result(77, "Fp16.CompareEqual(Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M78()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.CompareGreaterThan(In.H64(0), In.H64(7)));
        hash = Hash.AddHalf(hash, Fp16.CompareGreaterThan(In.H64(11), In.H64(18)));
        Check.Result(78, "Fp16.CompareGreaterThan(Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M79()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.CompareGreaterThanOrEqual(In.H64(0), In.H64(7)));
        hash = Hash.AddHalf(hash, Fp16.CompareGreaterThanOrEqual(In.H64(11), In.H64(18)));
        Check.Result(79, "Fp16.CompareGreaterThanOrEqual(Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M80()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.CompareLessThan(In.H64(0), In.H64(7)));
        hash = Hash.AddHalf(hash, Fp16.CompareLessThan(In.H64(11), In.H64(18)));
        Check.Result(80, "Fp16.CompareLessThan(Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M81()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.CompareLessThanOrEqual(In.H64(0), In.H64(7)));
        hash = Hash.AddHalf(hash, Fp16.CompareLessThanOrEqual(In.H64(11), In.H64(18)));
        Check.Result(81, "Fp16.CompareLessThanOrEqual(Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M82()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.AbsoluteCompareGreaterThan(In.H64(0), In.H64(7)));
        hash = Hash.AddHalf(hash, Fp16.AbsoluteCompareGreaterThan(In.H64(11), In.H64(18)));
        Check.Result(82, "Fp16.AbsoluteCompareGreaterThan(Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M83()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.AbsoluteCompareGreaterThanOrEqual(In.H64(0), In.H64(7)));
        hash = Hash.AddHalf(hash, Fp16.AbsoluteCompareGreaterThanOrEqual(In.H64(11), In.H64(18)));
        Check.Result(83, "Fp16.AbsoluteCompareGreaterThanOrEqual(Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M84()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.AbsoluteCompareLessThan(In.H64(0), In.H64(7)));
        hash = Hash.AddHalf(hash, Fp16.AbsoluteCompareLessThan(In.H64(11), In.H64(18)));
        Check.Result(84, "Fp16.AbsoluteCompareLessThan(Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M85()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.AbsoluteCompareLessThanOrEqual(In.H64(0), In.H64(7)));
        hash = Hash.AddHalf(hash, Fp16.AbsoluteCompareLessThanOrEqual(In.H64(11), In.H64(18)));
        Check.Result(85, "Fp16.AbsoluteCompareLessThanOrEqual(Vector64<ushort>, Vector64<ushort>)", hash);
    }

    private static void M86()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fp16.ConvertToInt16RoundToZero(In.H64(0)));
        hash = Hash.Add(hash, Fp16.ConvertToInt16RoundToZero(In.H64(11)));
        Check.Result(86, "Fp16.ConvertToInt16RoundToZero(Vector64<ushort>)", hash);
    }

    private static void M87()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.ConvertToUInt16RoundToZero(In.H64(0)));
        hash = Hash.AddHalf(hash, Fp16.ConvertToUInt16RoundToZero(In.H64(11)));
        Check.Result(87, "Fp16.ConvertToUInt16RoundToZero(Vector64<ushort>)", hash);
    }

    private static void M88()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fp16.ConvertToInt16RoundToEven(In.H64(0)));
        hash = Hash.Add(hash, Fp16.ConvertToInt16RoundToEven(In.H64(11)));
        Check.Result(88, "Fp16.ConvertToInt16RoundToEven(Vector64<ushort>)", hash);
    }

    private static void M89()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.ConvertToUInt16RoundToEven(In.H64(0)));
        hash = Hash.AddHalf(hash, Fp16.ConvertToUInt16RoundToEven(In.H64(11)));
        Check.Result(89, "Fp16.ConvertToUInt16RoundToEven(Vector64<ushort>)", hash);
    }

    private static void M90()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fp16.ConvertToInt16RoundAwayFromZero(In.H64(0)));
        hash = Hash.Add(hash, Fp16.ConvertToInt16RoundAwayFromZero(In.H64(11)));
        Check.Result(90, "Fp16.ConvertToInt16RoundAwayFromZero(Vector64<ushort>)", hash);
    }

    private static void M91()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.ConvertToUInt16RoundAwayFromZero(In.H64(0)));
        hash = Hash.AddHalf(hash, Fp16.ConvertToUInt16RoundAwayFromZero(In.H64(11)));
        Check.Result(91, "Fp16.ConvertToUInt16RoundAwayFromZero(Vector64<ushort>)", hash);
    }

    private static void M92()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fp16.ConvertToInt16RoundToNegativeInfinity(In.H64(0)));
        hash = Hash.Add(hash, Fp16.ConvertToInt16RoundToNegativeInfinity(In.H64(11)));
        Check.Result(92, "Fp16.ConvertToInt16RoundToNegativeInfinity(Vector64<ushort>)", hash);
    }

    private static void M93()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.ConvertToUInt16RoundToNegativeInfinity(In.H64(0)));
        hash = Hash.AddHalf(hash, Fp16.ConvertToUInt16RoundToNegativeInfinity(In.H64(11)));
        Check.Result(93, "Fp16.ConvertToUInt16RoundToNegativeInfinity(Vector64<ushort>)", hash);
    }

    private static void M94()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fp16.ConvertToInt16RoundToPositiveInfinity(In.H64(0)));
        hash = Hash.Add(hash, Fp16.ConvertToInt16RoundToPositiveInfinity(In.H64(11)));
        Check.Result(94, "Fp16.ConvertToInt16RoundToPositiveInfinity(Vector64<ushort>)", hash);
    }

    private static void M95()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.ConvertToUInt16RoundToPositiveInfinity(In.H64(0)));
        hash = Hash.AddHalf(hash, Fp16.ConvertToUInt16RoundToPositiveInfinity(In.H64(11)));
        Check.Result(95, "Fp16.ConvertToUInt16RoundToPositiveInfinity(Vector64<ushort>)", hash);
    }

    private static void M96()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.ConvertToHalf(In.V64i16(0)));
        hash = Hash.AddHalf(hash, Fp16.ConvertToHalf(In.V64i16(11)));
        Check.Result(96, "Fp16.ConvertToHalf(Vector64<short>)", hash);
    }

    private static void M97()
    {
        ulong hash = Hash.Start;
        hash = Hash.AddHalf(hash, Fp16.ConvertToHalfUnsigned(In.H64(0)));
        hash = Hash.AddHalf(hash, Fp16.ConvertToHalfUnsigned(In.H64(11)));
        Check.Result(97, "Fp16.ConvertToHalfUnsigned(Vector64<ushort>)", hash);
    }
}

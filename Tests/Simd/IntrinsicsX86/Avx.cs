// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class AvxTests
{
    public static void Run()
    {
        Check.Begin("Avx", Avx.IsSupported);
        if (Avx.IsSupported)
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
            M125();
            M126();
            M127();
            M128();
            M129();
            M130();
            M131();
            M132();
            M133();
            M134();
            M135();
            M136();
            M137();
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
            M160();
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
        }
        Check.End(172);
    }

    private static void M6()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Add(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.Add(In.V256f32(11), In.V256f32(18)));
        Check.Result(6, "Avx.Add(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M7()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Subtract(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.Subtract(In.V256f32(11), In.V256f32(18)));
        Check.Result(7, "Avx.Subtract(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M8()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Multiply(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.Multiply(In.V256f32(11), In.V256f32(18)));
        Check.Result(8, "Avx.Multiply(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M9()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Divide(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.Divide(In.V256f32(11), In.V256f32(18)));
        Check.Result(9, "Avx.Divide(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M10()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.And(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.And(In.V256f32(11), In.V256f32(18)));
        Check.Result(10, "Avx.And(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M11()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Or(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.Or(In.V256f32(11), In.V256f32(18)));
        Check.Result(11, "Avx.Or(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M12()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Xor(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.Xor(In.V256f32(11), In.V256f32(18)));
        Check.Result(12, "Avx.Xor(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M13()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.AndNot(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.AndNot(In.V256f32(11), In.V256f32(18)));
        Check.Result(13, "Avx.AndNot(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M14()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Min(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.Min(In.V256f32(11), In.V256f32(18)));
        Check.Result(14, "Avx.Min(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M15()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Max(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.Max(In.V256f32(11), In.V256f32(18)));
        Check.Result(15, "Avx.Max(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M16()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.AddSubtract(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.AddSubtract(In.V256f32(11), In.V256f32(18)));
        Check.Result(16, "Avx.AddSubtract(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M17()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.HorizontalAdd(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.HorizontalAdd(In.V256f32(11), In.V256f32(18)));
        Check.Result(17, "Avx.HorizontalAdd(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M18()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.HorizontalSubtract(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.HorizontalSubtract(In.V256f32(11), In.V256f32(18)));
        Check.Result(18, "Avx.HorizontalSubtract(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M19()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.UnpackHigh(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.UnpackHigh(In.V256f32(11), In.V256f32(18)));
        Check.Result(19, "Avx.UnpackHigh(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M20()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.UnpackLow(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.UnpackLow(In.V256f32(11), In.V256f32(18)));
        Check.Result(20, "Avx.UnpackLow(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M21()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Sqrt(In.V256f32(0)));
        hash = Hash.Add(hash, Avx.Sqrt(In.V256f32(11)));
        Check.Result(21, "Avx.Sqrt(Vector256<float>)", hash);
    }

    private static void M22()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Ceiling(In.V256f32(0)));
        hash = Hash.Add(hash, Avx.Ceiling(In.V256f32(11)));
        Check.Result(22, "Avx.Ceiling(Vector256<float>)", hash);
    }

    private static void M23()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Floor(In.V256f32(0)));
        hash = Hash.Add(hash, Avx.Floor(In.V256f32(11)));
        Check.Result(23, "Avx.Floor(Vector256<float>)", hash);
    }

    private static void M24()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Blend(In.V256f32(0), In.V256f32(7), 179));
        hash = Hash.Add(hash, Avx.Blend(In.V256f32(11), In.V256f32(18), 80));
        Check.Result(24, "Avx.Blend(Vector256<float>, Vector256<float>, byte)", hash);
    }

    private static void M25()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.BlendVariable(In.V256f32(0), In.V256f32(7), In.V256f32(14)));
        hash = Hash.Add(hash, Avx.BlendVariable(In.V256f32(11), In.V256f32(18), In.V256f32(25)));
        Check.Result(25, "Avx.BlendVariable(Vector256<float>, Vector256<float>, Vector256<float>)", hash);
    }

    private static void M26()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Compare(In.V256f32(0), In.V256f32(7), FloatComparisonMode.OrderedLessThanSignaling));
        hash = Hash.Add(hash, Avx.Compare(In.V256f32(11), In.V256f32(18), FloatComparisonMode.UnorderedNotEqualNonSignaling));
        Check.Result(26, "Avx.Compare(Vector256<float>, Vector256<float>, FloatComparisonMode)", hash);
    }

    private static void M27()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Compare(In.V128f32(0), In.V128f32(7), FloatComparisonMode.OrderedLessThanSignaling));
        hash = Hash.Add(hash, Avx.Compare(In.V128f32(11), In.V128f32(18), FloatComparisonMode.UnorderedNotEqualNonSignaling));
        Check.Result(27, "Avx.Compare(Vector128<float>, Vector128<float>, FloatComparisonMode)", hash);
    }

    private static void M28()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.CompareScalar(In.V128f32(0), In.V128f32(7), FloatComparisonMode.OrderedLessThanSignaling));
        hash = Hash.Add(hash, Avx.CompareScalar(In.V128f32(11), In.V128f32(18), FloatComparisonMode.UnorderedNotEqualNonSignaling));
        Check.Result(28, "Avx.CompareScalar(Vector128<float>, Vector128<float>, FloatComparisonMode)", hash);
    }

    private static void M29()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.MoveMask(In.V256f32(0)));
        hash = Hash.Add(hash, Avx.MoveMask(In.V256f32(11)));
        Check.Result(29, "Avx.MoveMask(Vector256<float>)", hash);
    }

    private static void M30()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Permute(In.V256f32(0), 178));
        hash = Hash.Add(hash, Avx.Permute(In.V256f32(11), 79));
        Check.Result(30, "Avx.Permute(Vector256<float>, byte)", hash);
    }

    private static void M31()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Permute(In.V128f32(0), 178));
        hash = Hash.Add(hash, Avx.Permute(In.V128f32(11), 79));
        Check.Result(31, "Avx.Permute(Vector128<float>, byte)", hash);
    }

    private static void M32()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Permute2x128(In.V256f32(0), In.V256f32(7), 179));
        hash = Hash.Add(hash, Avx.Permute2x128(In.V256f32(11), In.V256f32(18), 80));
        Check.Result(32, "Avx.Permute2x128(Vector256<float>, Vector256<float>, byte)", hash);
    }

    private static void M33()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Shuffle(In.V256f32(0), In.V256f32(7), 179));
        hash = Hash.Add(hash, Avx.Shuffle(In.V256f32(11), In.V256f32(18), 80));
        Check.Result(33, "Avx.Shuffle(Vector256<float>, Vector256<float>, byte)", hash);
    }

    private static void M34()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestZ(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.TestZ(In.V256f32(11), In.V256f32(18)));
        hash = Hash.Add(hash, Avx.TestZ(In.V256f32(5), In.V256f32(5)));
        Check.Result(34, "Avx.TestZ(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M35()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestZ(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Avx.TestZ(In.V128f32(11), In.V128f32(18)));
        hash = Hash.Add(hash, Avx.TestZ(In.V128f32(5), In.V128f32(5)));
        Check.Result(35, "Avx.TestZ(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M36()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestC(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.TestC(In.V256f32(11), In.V256f32(18)));
        hash = Hash.Add(hash, Avx.TestC(In.V256f32(5), In.V256f32(5)));
        Check.Result(36, "Avx.TestC(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M37()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestC(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Avx.TestC(In.V128f32(11), In.V128f32(18)));
        hash = Hash.Add(hash, Avx.TestC(In.V128f32(5), In.V128f32(5)));
        Check.Result(37, "Avx.TestC(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M38()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256f32(11), In.V256f32(18)));
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256f32(5), In.V256f32(5)));
        Check.Result(38, "Avx.TestNotZAndNotC(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M39()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V128f32(11), In.V128f32(18)));
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V128f32(5), In.V128f32(5)));
        Check.Result(39, "Avx.TestNotZAndNotC(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M40()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.ExtractVector128(In.V256f32(0), 1));
        hash = Hash.Add(hash, Avx.ExtractVector128(In.V256f32(11), 0));
        Check.Result(40, "Avx.ExtractVector128(Vector256<float>, byte)", hash);
    }

    private static void M41()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.InsertVector128(In.V256f32(0), In.V128f32(7), 1));
        hash = Hash.Add(hash, Avx.InsertVector128(In.V256f32(11), In.V128f32(18), 0));
        Check.Result(41, "Avx.InsertVector128(Vector256<float>, Vector128<float>, byte)", hash);
    }

    private static void M42()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Add(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.Add(In.V256f64(11), In.V256f64(18)));
        Check.Result(42, "Avx.Add(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M43()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Subtract(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.Subtract(In.V256f64(11), In.V256f64(18)));
        Check.Result(43, "Avx.Subtract(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M44()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Multiply(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.Multiply(In.V256f64(11), In.V256f64(18)));
        Check.Result(44, "Avx.Multiply(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M45()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Divide(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.Divide(In.V256f64(11), In.V256f64(18)));
        Check.Result(45, "Avx.Divide(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M46()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.And(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.And(In.V256f64(11), In.V256f64(18)));
        Check.Result(46, "Avx.And(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M47()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Or(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.Or(In.V256f64(11), In.V256f64(18)));
        Check.Result(47, "Avx.Or(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M48()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Xor(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.Xor(In.V256f64(11), In.V256f64(18)));
        Check.Result(48, "Avx.Xor(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M49()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.AndNot(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.AndNot(In.V256f64(11), In.V256f64(18)));
        Check.Result(49, "Avx.AndNot(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M50()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Min(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.Min(In.V256f64(11), In.V256f64(18)));
        Check.Result(50, "Avx.Min(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M51()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Max(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.Max(In.V256f64(11), In.V256f64(18)));
        Check.Result(51, "Avx.Max(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M52()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.AddSubtract(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.AddSubtract(In.V256f64(11), In.V256f64(18)));
        Check.Result(52, "Avx.AddSubtract(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M53()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.HorizontalAdd(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.HorizontalAdd(In.V256f64(11), In.V256f64(18)));
        Check.Result(53, "Avx.HorizontalAdd(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M54()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.HorizontalSubtract(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.HorizontalSubtract(In.V256f64(11), In.V256f64(18)));
        Check.Result(54, "Avx.HorizontalSubtract(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M55()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.UnpackHigh(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.UnpackHigh(In.V256f64(11), In.V256f64(18)));
        Check.Result(55, "Avx.UnpackHigh(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M56()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.UnpackLow(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.UnpackLow(In.V256f64(11), In.V256f64(18)));
        Check.Result(56, "Avx.UnpackLow(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M57()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Sqrt(In.V256f64(0)));
        hash = Hash.Add(hash, Avx.Sqrt(In.V256f64(11)));
        Check.Result(57, "Avx.Sqrt(Vector256<double>)", hash);
    }

    private static void M58()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Ceiling(In.V256f64(0)));
        hash = Hash.Add(hash, Avx.Ceiling(In.V256f64(11)));
        Check.Result(58, "Avx.Ceiling(Vector256<double>)", hash);
    }

    private static void M59()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Floor(In.V256f64(0)));
        hash = Hash.Add(hash, Avx.Floor(In.V256f64(11)));
        Check.Result(59, "Avx.Floor(Vector256<double>)", hash);
    }

    private static void M60()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Blend(In.V256f64(0), In.V256f64(7), 10));
        hash = Hash.Add(hash, Avx.Blend(In.V256f64(11), In.V256f64(18), 1));
        Check.Result(60, "Avx.Blend(Vector256<double>, Vector256<double>, byte)", hash);
    }

    private static void M61()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.BlendVariable(In.V256f64(0), In.V256f64(7), In.V256f64(14)));
        hash = Hash.Add(hash, Avx.BlendVariable(In.V256f64(11), In.V256f64(18), In.V256f64(25)));
        Check.Result(61, "Avx.BlendVariable(Vector256<double>, Vector256<double>, Vector256<double>)", hash);
    }

    private static void M62()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Compare(In.V256f64(0), In.V256f64(7), FloatComparisonMode.OrderedLessThanSignaling));
        hash = Hash.Add(hash, Avx.Compare(In.V256f64(11), In.V256f64(18), FloatComparisonMode.UnorderedNotEqualNonSignaling));
        Check.Result(62, "Avx.Compare(Vector256<double>, Vector256<double>, FloatComparisonMode)", hash);
    }

    private static void M63()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Compare(In.V128f64(0), In.V128f64(7), FloatComparisonMode.OrderedLessThanSignaling));
        hash = Hash.Add(hash, Avx.Compare(In.V128f64(11), In.V128f64(18), FloatComparisonMode.UnorderedNotEqualNonSignaling));
        Check.Result(63, "Avx.Compare(Vector128<double>, Vector128<double>, FloatComparisonMode)", hash);
    }

    private static void M64()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.CompareScalar(In.V128f64(0), In.V128f64(7), FloatComparisonMode.OrderedLessThanSignaling));
        hash = Hash.Add(hash, Avx.CompareScalar(In.V128f64(11), In.V128f64(18), FloatComparisonMode.UnorderedNotEqualNonSignaling));
        Check.Result(64, "Avx.CompareScalar(Vector128<double>, Vector128<double>, FloatComparisonMode)", hash);
    }

    private static void M65()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.MoveMask(In.V256f64(0)));
        hash = Hash.Add(hash, Avx.MoveMask(In.V256f64(11)));
        Check.Result(65, "Avx.MoveMask(Vector256<double>)", hash);
    }

    private static void M66()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Permute(In.V256f64(0), 10));
        hash = Hash.Add(hash, Avx.Permute(In.V256f64(11), 1));
        Check.Result(66, "Avx.Permute(Vector256<double>, byte)", hash);
    }

    private static void M67()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Permute(In.V128f64(0), 3));
        hash = Hash.Add(hash, Avx.Permute(In.V128f64(11), 1));
        Check.Result(67, "Avx.Permute(Vector128<double>, byte)", hash);
    }

    private static void M68()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Permute2x128(In.V256f64(0), In.V256f64(7), 179));
        hash = Hash.Add(hash, Avx.Permute2x128(In.V256f64(11), In.V256f64(18), 80));
        Check.Result(68, "Avx.Permute2x128(Vector256<double>, Vector256<double>, byte)", hash);
    }

    private static void M69()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Shuffle(In.V256f64(0), In.V256f64(7), 10));
        hash = Hash.Add(hash, Avx.Shuffle(In.V256f64(11), In.V256f64(18), 1));
        Check.Result(69, "Avx.Shuffle(Vector256<double>, Vector256<double>, byte)", hash);
    }

    private static void M70()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestZ(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.TestZ(In.V256f64(11), In.V256f64(18)));
        hash = Hash.Add(hash, Avx.TestZ(In.V256f64(5), In.V256f64(5)));
        Check.Result(70, "Avx.TestZ(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M71()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestZ(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Avx.TestZ(In.V128f64(11), In.V128f64(18)));
        hash = Hash.Add(hash, Avx.TestZ(In.V128f64(5), In.V128f64(5)));
        Check.Result(71, "Avx.TestZ(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M72()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestC(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.TestC(In.V256f64(11), In.V256f64(18)));
        hash = Hash.Add(hash, Avx.TestC(In.V256f64(5), In.V256f64(5)));
        Check.Result(72, "Avx.TestC(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M73()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestC(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Avx.TestC(In.V128f64(11), In.V128f64(18)));
        hash = Hash.Add(hash, Avx.TestC(In.V128f64(5), In.V128f64(5)));
        Check.Result(73, "Avx.TestC(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M74()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256f64(11), In.V256f64(18)));
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256f64(5), In.V256f64(5)));
        Check.Result(74, "Avx.TestNotZAndNotC(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M75()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V128f64(11), In.V128f64(18)));
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V128f64(5), In.V128f64(5)));
        Check.Result(75, "Avx.TestNotZAndNotC(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M76()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.ExtractVector128(In.V256f64(0), 1));
        hash = Hash.Add(hash, Avx.ExtractVector128(In.V256f64(11), 0));
        Check.Result(76, "Avx.ExtractVector128(Vector256<double>, byte)", hash);
    }

    private static void M77()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.InsertVector128(In.V256f64(0), In.V128f64(7), 1));
        hash = Hash.Add(hash, Avx.InsertVector128(In.V256f64(11), In.V128f64(18), 0));
        Check.Result(77, "Avx.InsertVector128(Vector256<double>, Vector128<double>, byte)", hash);
    }

    private static void M78()
    {
        ulong hash = Hash.Start;
        Avx.Reciprocal(In.V256f32(0));
        hash = Hash.Mix(hash, 1UL);
        Avx.Reciprocal(In.V256f32(11));
        hash = Hash.Mix(hash, 1UL);
        Check.Result(78, "Avx.Reciprocal(Vector256<float>)", hash);
    }

    private static void M79()
    {
        ulong hash = Hash.Start;
        Avx.ReciprocalSqrt(In.V256f32(0));
        hash = Hash.Mix(hash, 1UL);
        Avx.ReciprocalSqrt(In.V256f32(11));
        hash = Hash.Mix(hash, 1UL);
        Check.Result(79, "Avx.ReciprocalSqrt(Vector256<float>)", hash);
    }

    private static void M80()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.DotProduct(In.V256f32(0), In.V256f32(7), 179));
        hash = Hash.Add(hash, Avx.DotProduct(In.V256f32(11), In.V256f32(18), 80));
        Check.Result(80, "Avx.DotProduct(Vector256<float>, Vector256<float>, byte)", hash);
    }

    private static void M81()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.DuplicateEvenIndexed(In.V256f32(0)));
        hash = Hash.Add(hash, Avx.DuplicateEvenIndexed(In.V256f32(11)));
        Check.Result(81, "Avx.DuplicateEvenIndexed(Vector256<float>)", hash);
    }

    private static void M82()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.DuplicateEvenIndexed(In.V256f64(0)));
        hash = Hash.Add(hash, Avx.DuplicateEvenIndexed(In.V256f64(11)));
        Check.Result(82, "Avx.DuplicateEvenIndexed(Vector256<double>)", hash);
    }

    private static void M83()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.DuplicateOddIndexed(In.V256f32(0)));
        hash = Hash.Add(hash, Avx.DuplicateOddIndexed(In.V256f32(11)));
        Check.Result(83, "Avx.DuplicateOddIndexed(Vector256<float>)", hash);
    }

    private static void M84()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.ConvertToVector128Int32(In.V256f64(0)));
        hash = Hash.Add(hash, Avx.ConvertToVector128Int32(In.V256f64(11)));
        Check.Result(84, "Avx.ConvertToVector128Int32(Vector256<double>)", hash);
    }

    private static void M85()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.ConvertToVector128Single(In.V256f64(0)));
        hash = Hash.Add(hash, Avx.ConvertToVector128Single(In.V256f64(11)));
        Check.Result(85, "Avx.ConvertToVector128Single(Vector256<double>)", hash);
    }

    private static void M86()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.ConvertToVector256Int32(In.V256f32(0)));
        hash = Hash.Add(hash, Avx.ConvertToVector256Int32(In.V256f32(11)));
        Check.Result(86, "Avx.ConvertToVector256Int32(Vector256<float>)", hash);
    }

    private static void M87()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.ConvertToVector256Single(In.V256i32(0)));
        hash = Hash.Add(hash, Avx.ConvertToVector256Single(In.V256i32(11)));
        Check.Result(87, "Avx.ConvertToVector256Single(Vector256<int>)", hash);
    }

    private static void M88()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.ConvertToVector256Double(In.V128f32(0)));
        hash = Hash.Add(hash, Avx.ConvertToVector256Double(In.V128f32(11)));
        Check.Result(88, "Avx.ConvertToVector256Double(Vector128<float>)", hash);
    }

    private static void M89()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.ConvertToVector256Double(In.V128i32(0)));
        hash = Hash.Add(hash, Avx.ConvertToVector256Double(In.V128i32(11)));
        Check.Result(89, "Avx.ConvertToVector256Double(Vector128<int>)", hash);
    }

    private static void M90()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.ConvertToVector128Int32WithTruncation(In.V256f64(0)));
        hash = Hash.Add(hash, Avx.ConvertToVector128Int32WithTruncation(In.V256f64(11)));
        Check.Result(90, "Avx.ConvertToVector128Int32WithTruncation(Vector256<double>)", hash);
    }

    private static void M91()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.ConvertToVector256Int32WithTruncation(In.V256f32(0)));
        hash = Hash.Add(hash, Avx.ConvertToVector256Int32WithTruncation(In.V256f32(11)));
        Check.Result(91, "Avx.ConvertToVector256Int32WithTruncation(Vector256<float>)", hash);
    }

    private static void M92()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.PermuteVar(In.V256f32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx.PermuteVar(In.V256f32(11), In.V256i32(18)));
        Check.Result(92, "Avx.PermuteVar(Vector256<float>, Vector256<int>)", hash);
    }

    private static void M93()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.PermuteVar(In.V128f32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Avx.PermuteVar(In.V128f32(11), In.V128i32(18)));
        Check.Result(93, "Avx.PermuteVar(Vector128<float>, Vector128<int>)", hash);
    }

    private static void M94()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.PermuteVar(In.V256f64(0), In.V256i64(7)));
        hash = Hash.Add(hash, Avx.PermuteVar(In.V256f64(11), In.V256i64(18)));
        Check.Result(94, "Avx.PermuteVar(Vector256<double>, Vector256<long>)", hash);
    }

    private static void M95()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.PermuteVar(In.V128f64(0), In.V128i64(7)));
        hash = Hash.Add(hash, Avx.PermuteVar(In.V128f64(11), In.V128i64(18)));
        Check.Result(95, "Avx.PermuteVar(Vector128<double>, Vector128<long>)", hash);
    }

    private static void M96()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.ExtractVector128(In.V256i8(0), 1));
        hash = Hash.Add(hash, Avx.ExtractVector128(In.V256i8(11), 0));
        Check.Result(96, "Avx.ExtractVector128(Vector256<sbyte>, byte)", hash);
    }

    private static void M97()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.InsertVector128(In.V256i8(0), In.V128i8(7), 1));
        hash = Hash.Add(hash, Avx.InsertVector128(In.V256i8(11), In.V128i8(18), 0));
        Check.Result(97, "Avx.InsertVector128(Vector256<sbyte>, Vector128<sbyte>, byte)", hash);
    }

    private static void M98()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Permute2x128(In.V256i8(0), In.V256i8(7), 179));
        hash = Hash.Add(hash, Avx.Permute2x128(In.V256i8(11), In.V256i8(18), 80));
        Check.Result(98, "Avx.Permute2x128(Vector256<sbyte>, Vector256<sbyte>, byte)", hash);
    }

    private static void M99()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestZ(In.V256i8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx.TestZ(In.V256i8(11), In.V256i8(18)));
        hash = Hash.Add(hash, Avx.TestZ(In.V256i8(5), In.V256i8(5)));
        Check.Result(99, "Avx.TestZ(Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M100()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestC(In.V256i8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx.TestC(In.V256i8(11), In.V256i8(18)));
        hash = Hash.Add(hash, Avx.TestC(In.V256i8(5), In.V256i8(5)));
        Check.Result(100, "Avx.TestC(Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M101()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256i8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256i8(11), In.V256i8(18)));
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256i8(5), In.V256i8(5)));
        Check.Result(101, "Avx.TestNotZAndNotC(Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M102()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.ExtractVector128(In.V256u8(0), 1));
        hash = Hash.Add(hash, Avx.ExtractVector128(In.V256u8(11), 0));
        Check.Result(102, "Avx.ExtractVector128(Vector256<byte>, byte)", hash);
    }

    private static void M103()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.InsertVector128(In.V256u8(0), In.V128u8(7), 1));
        hash = Hash.Add(hash, Avx.InsertVector128(In.V256u8(11), In.V128u8(18), 0));
        Check.Result(103, "Avx.InsertVector128(Vector256<byte>, Vector128<byte>, byte)", hash);
    }

    private static void M104()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Permute2x128(In.V256u8(0), In.V256u8(7), 179));
        hash = Hash.Add(hash, Avx.Permute2x128(In.V256u8(11), In.V256u8(18), 80));
        Check.Result(104, "Avx.Permute2x128(Vector256<byte>, Vector256<byte>, byte)", hash);
    }

    private static void M105()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestZ(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx.TestZ(In.V256u8(11), In.V256u8(18)));
        hash = Hash.Add(hash, Avx.TestZ(In.V256u8(5), In.V256u8(5)));
        Check.Result(105, "Avx.TestZ(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M106()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestC(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx.TestC(In.V256u8(11), In.V256u8(18)));
        hash = Hash.Add(hash, Avx.TestC(In.V256u8(5), In.V256u8(5)));
        Check.Result(106, "Avx.TestC(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M107()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256u8(11), In.V256u8(18)));
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256u8(5), In.V256u8(5)));
        Check.Result(107, "Avx.TestNotZAndNotC(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M108()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.ExtractVector128(In.V256i16(0), 1));
        hash = Hash.Add(hash, Avx.ExtractVector128(In.V256i16(11), 0));
        Check.Result(108, "Avx.ExtractVector128(Vector256<short>, byte)", hash);
    }

    private static void M109()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.InsertVector128(In.V256i16(0), In.V128i16(7), 1));
        hash = Hash.Add(hash, Avx.InsertVector128(In.V256i16(11), In.V128i16(18), 0));
        Check.Result(109, "Avx.InsertVector128(Vector256<short>, Vector128<short>, byte)", hash);
    }

    private static void M110()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Permute2x128(In.V256i16(0), In.V256i16(7), 179));
        hash = Hash.Add(hash, Avx.Permute2x128(In.V256i16(11), In.V256i16(18), 80));
        Check.Result(110, "Avx.Permute2x128(Vector256<short>, Vector256<short>, byte)", hash);
    }

    private static void M111()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestZ(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx.TestZ(In.V256i16(11), In.V256i16(18)));
        hash = Hash.Add(hash, Avx.TestZ(In.V256i16(5), In.V256i16(5)));
        Check.Result(111, "Avx.TestZ(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M112()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestC(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx.TestC(In.V256i16(11), In.V256i16(18)));
        hash = Hash.Add(hash, Avx.TestC(In.V256i16(5), In.V256i16(5)));
        Check.Result(112, "Avx.TestC(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M113()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256i16(11), In.V256i16(18)));
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256i16(5), In.V256i16(5)));
        Check.Result(113, "Avx.TestNotZAndNotC(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M114()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.ExtractVector128(In.V256u16(0), 1));
        hash = Hash.Add(hash, Avx.ExtractVector128(In.V256u16(11), 0));
        Check.Result(114, "Avx.ExtractVector128(Vector256<ushort>, byte)", hash);
    }

    private static void M115()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.InsertVector128(In.V256u16(0), In.V128u16(7), 1));
        hash = Hash.Add(hash, Avx.InsertVector128(In.V256u16(11), In.V128u16(18), 0));
        Check.Result(115, "Avx.InsertVector128(Vector256<ushort>, Vector128<ushort>, byte)", hash);
    }

    private static void M116()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Permute2x128(In.V256u16(0), In.V256u16(7), 179));
        hash = Hash.Add(hash, Avx.Permute2x128(In.V256u16(11), In.V256u16(18), 80));
        Check.Result(116, "Avx.Permute2x128(Vector256<ushort>, Vector256<ushort>, byte)", hash);
    }

    private static void M117()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestZ(In.V256u16(0), In.V256u16(7)));
        hash = Hash.Add(hash, Avx.TestZ(In.V256u16(11), In.V256u16(18)));
        hash = Hash.Add(hash, Avx.TestZ(In.V256u16(5), In.V256u16(5)));
        Check.Result(117, "Avx.TestZ(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M118()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestC(In.V256u16(0), In.V256u16(7)));
        hash = Hash.Add(hash, Avx.TestC(In.V256u16(11), In.V256u16(18)));
        hash = Hash.Add(hash, Avx.TestC(In.V256u16(5), In.V256u16(5)));
        Check.Result(118, "Avx.TestC(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M119()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256u16(0), In.V256u16(7)));
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256u16(11), In.V256u16(18)));
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256u16(5), In.V256u16(5)));
        Check.Result(119, "Avx.TestNotZAndNotC(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M120()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.ExtractVector128(In.V256i32(0), 1));
        hash = Hash.Add(hash, Avx.ExtractVector128(In.V256i32(11), 0));
        Check.Result(120, "Avx.ExtractVector128(Vector256<int>, byte)", hash);
    }

    private static void M121()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.InsertVector128(In.V256i32(0), In.V128i32(7), 1));
        hash = Hash.Add(hash, Avx.InsertVector128(In.V256i32(11), In.V128i32(18), 0));
        Check.Result(121, "Avx.InsertVector128(Vector256<int>, Vector128<int>, byte)", hash);
    }

    private static void M122()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Permute2x128(In.V256i32(0), In.V256i32(7), 179));
        hash = Hash.Add(hash, Avx.Permute2x128(In.V256i32(11), In.V256i32(18), 80));
        Check.Result(122, "Avx.Permute2x128(Vector256<int>, Vector256<int>, byte)", hash);
    }

    private static void M123()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestZ(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx.TestZ(In.V256i32(11), In.V256i32(18)));
        hash = Hash.Add(hash, Avx.TestZ(In.V256i32(5), In.V256i32(5)));
        Check.Result(123, "Avx.TestZ(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M124()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestC(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx.TestC(In.V256i32(11), In.V256i32(18)));
        hash = Hash.Add(hash, Avx.TestC(In.V256i32(5), In.V256i32(5)));
        Check.Result(124, "Avx.TestC(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M125()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256i32(11), In.V256i32(18)));
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256i32(5), In.V256i32(5)));
        Check.Result(125, "Avx.TestNotZAndNotC(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M126()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.ExtractVector128(In.V256u32(0), 1));
        hash = Hash.Add(hash, Avx.ExtractVector128(In.V256u32(11), 0));
        Check.Result(126, "Avx.ExtractVector128(Vector256<uint>, byte)", hash);
    }

    private static void M127()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.InsertVector128(In.V256u32(0), In.V128u32(7), 1));
        hash = Hash.Add(hash, Avx.InsertVector128(In.V256u32(11), In.V128u32(18), 0));
        Check.Result(127, "Avx.InsertVector128(Vector256<uint>, Vector128<uint>, byte)", hash);
    }

    private static void M128()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Permute2x128(In.V256u32(0), In.V256u32(7), 179));
        hash = Hash.Add(hash, Avx.Permute2x128(In.V256u32(11), In.V256u32(18), 80));
        Check.Result(128, "Avx.Permute2x128(Vector256<uint>, Vector256<uint>, byte)", hash);
    }

    private static void M129()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestZ(In.V256u32(0), In.V256u32(7)));
        hash = Hash.Add(hash, Avx.TestZ(In.V256u32(11), In.V256u32(18)));
        hash = Hash.Add(hash, Avx.TestZ(In.V256u32(5), In.V256u32(5)));
        Check.Result(129, "Avx.TestZ(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M130()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestC(In.V256u32(0), In.V256u32(7)));
        hash = Hash.Add(hash, Avx.TestC(In.V256u32(11), In.V256u32(18)));
        hash = Hash.Add(hash, Avx.TestC(In.V256u32(5), In.V256u32(5)));
        Check.Result(130, "Avx.TestC(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M131()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256u32(0), In.V256u32(7)));
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256u32(11), In.V256u32(18)));
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256u32(5), In.V256u32(5)));
        Check.Result(131, "Avx.TestNotZAndNotC(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M132()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.ExtractVector128(In.V256i64(0), 1));
        hash = Hash.Add(hash, Avx.ExtractVector128(In.V256i64(11), 0));
        Check.Result(132, "Avx.ExtractVector128(Vector256<long>, byte)", hash);
    }

    private static void M133()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.InsertVector128(In.V256i64(0), In.V128i64(7), 1));
        hash = Hash.Add(hash, Avx.InsertVector128(In.V256i64(11), In.V128i64(18), 0));
        Check.Result(133, "Avx.InsertVector128(Vector256<long>, Vector128<long>, byte)", hash);
    }

    private static void M134()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Permute2x128(In.V256i64(0), In.V256i64(7), 179));
        hash = Hash.Add(hash, Avx.Permute2x128(In.V256i64(11), In.V256i64(18), 80));
        Check.Result(134, "Avx.Permute2x128(Vector256<long>, Vector256<long>, byte)", hash);
    }

    private static void M135()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestZ(In.V256i64(0), In.V256i64(7)));
        hash = Hash.Add(hash, Avx.TestZ(In.V256i64(11), In.V256i64(18)));
        hash = Hash.Add(hash, Avx.TestZ(In.V256i64(5), In.V256i64(5)));
        Check.Result(135, "Avx.TestZ(Vector256<long>, Vector256<long>)", hash);
    }

    private static void M136()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestC(In.V256i64(0), In.V256i64(7)));
        hash = Hash.Add(hash, Avx.TestC(In.V256i64(11), In.V256i64(18)));
        hash = Hash.Add(hash, Avx.TestC(In.V256i64(5), In.V256i64(5)));
        Check.Result(136, "Avx.TestC(Vector256<long>, Vector256<long>)", hash);
    }

    private static void M137()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256i64(0), In.V256i64(7)));
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256i64(11), In.V256i64(18)));
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256i64(5), In.V256i64(5)));
        Check.Result(137, "Avx.TestNotZAndNotC(Vector256<long>, Vector256<long>)", hash);
    }

    private static void M138()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.ExtractVector128(In.V256u64(0), 1));
        hash = Hash.Add(hash, Avx.ExtractVector128(In.V256u64(11), 0));
        Check.Result(138, "Avx.ExtractVector128(Vector256<ulong>, byte)", hash);
    }

    private static void M139()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.InsertVector128(In.V256u64(0), In.V128u64(7), 1));
        hash = Hash.Add(hash, Avx.InsertVector128(In.V256u64(11), In.V128u64(18), 0));
        Check.Result(139, "Avx.InsertVector128(Vector256<ulong>, Vector128<ulong>, byte)", hash);
    }

    private static void M140()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.Permute2x128(In.V256u64(0), In.V256u64(7), 179));
        hash = Hash.Add(hash, Avx.Permute2x128(In.V256u64(11), In.V256u64(18), 80));
        Check.Result(140, "Avx.Permute2x128(Vector256<ulong>, Vector256<ulong>, byte)", hash);
    }

    private static void M141()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestZ(In.V256u64(0), In.V256u64(7)));
        hash = Hash.Add(hash, Avx.TestZ(In.V256u64(11), In.V256u64(18)));
        hash = Hash.Add(hash, Avx.TestZ(In.V256u64(5), In.V256u64(5)));
        Check.Result(141, "Avx.TestZ(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M142()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestC(In.V256u64(0), In.V256u64(7)));
        hash = Hash.Add(hash, Avx.TestC(In.V256u64(11), In.V256u64(18)));
        hash = Hash.Add(hash, Avx.TestC(In.V256u64(5), In.V256u64(5)));
        Check.Result(142, "Avx.TestC(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M143()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256u64(0), In.V256u64(7)));
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256u64(11), In.V256u64(18)));
        hash = Hash.Add(hash, Avx.TestNotZAndNotC(In.V256u64(5), In.V256u64(5)));
        Check.Result(143, "Avx.TestNotZAndNotC(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M144()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.RoundToNearestInteger(In.V256f32(0)));
        hash = Hash.Add(hash, Avx.RoundToNearestInteger(In.V256f32(11)));
        Check.Result(144, "Avx.RoundToNearestInteger(Vector256<float>)", hash);
    }

    private static void M145()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.RoundToNegativeInfinity(In.V256f32(0)));
        hash = Hash.Add(hash, Avx.RoundToNegativeInfinity(In.V256f32(11)));
        Check.Result(145, "Avx.RoundToNegativeInfinity(Vector256<float>)", hash);
    }

    private static void M146()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.RoundToPositiveInfinity(In.V256f32(0)));
        hash = Hash.Add(hash, Avx.RoundToPositiveInfinity(In.V256f32(11)));
        Check.Result(146, "Avx.RoundToPositiveInfinity(Vector256<float>)", hash);
    }

    private static void M147()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.RoundToZero(In.V256f32(0)));
        hash = Hash.Add(hash, Avx.RoundToZero(In.V256f32(11)));
        Check.Result(147, "Avx.RoundToZero(Vector256<float>)", hash);
    }

    private static void M148()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.RoundCurrentDirection(In.V256f32(0)));
        hash = Hash.Add(hash, Avx.RoundCurrentDirection(In.V256f32(11)));
        Check.Result(148, "Avx.RoundCurrentDirection(Vector256<float>)", hash);
    }

    private static void M149()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.CompareEqual(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.CompareEqual(In.V256f32(11), In.V256f32(18)));
        Check.Result(149, "Avx.CompareEqual(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M150()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.CompareNotEqual(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.CompareNotEqual(In.V256f32(11), In.V256f32(18)));
        Check.Result(150, "Avx.CompareNotEqual(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M151()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.CompareLessThan(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.CompareLessThan(In.V256f32(11), In.V256f32(18)));
        Check.Result(151, "Avx.CompareLessThan(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M152()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.CompareLessThanOrEqual(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.CompareLessThanOrEqual(In.V256f32(11), In.V256f32(18)));
        Check.Result(152, "Avx.CompareLessThanOrEqual(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M153()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.CompareGreaterThan(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.CompareGreaterThan(In.V256f32(11), In.V256f32(18)));
        Check.Result(153, "Avx.CompareGreaterThan(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M154()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.CompareGreaterThanOrEqual(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.CompareGreaterThanOrEqual(In.V256f32(11), In.V256f32(18)));
        Check.Result(154, "Avx.CompareGreaterThanOrEqual(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M155()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.CompareNotLessThan(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.CompareNotLessThan(In.V256f32(11), In.V256f32(18)));
        Check.Result(155, "Avx.CompareNotLessThan(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M156()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.CompareNotLessThanOrEqual(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.CompareNotLessThanOrEqual(In.V256f32(11), In.V256f32(18)));
        Check.Result(156, "Avx.CompareNotLessThanOrEqual(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M157()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.CompareNotGreaterThan(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.CompareNotGreaterThan(In.V256f32(11), In.V256f32(18)));
        Check.Result(157, "Avx.CompareNotGreaterThan(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M158()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.CompareNotGreaterThanOrEqual(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.CompareNotGreaterThanOrEqual(In.V256f32(11), In.V256f32(18)));
        Check.Result(158, "Avx.CompareNotGreaterThanOrEqual(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M159()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.CompareOrdered(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.CompareOrdered(In.V256f32(11), In.V256f32(18)));
        Check.Result(159, "Avx.CompareOrdered(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M160()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.CompareUnordered(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx.CompareUnordered(In.V256f32(11), In.V256f32(18)));
        Check.Result(160, "Avx.CompareUnordered(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M161()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.RoundToNearestInteger(In.V256f64(0)));
        hash = Hash.Add(hash, Avx.RoundToNearestInteger(In.V256f64(11)));
        Check.Result(161, "Avx.RoundToNearestInteger(Vector256<double>)", hash);
    }

    private static void M162()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.RoundToNegativeInfinity(In.V256f64(0)));
        hash = Hash.Add(hash, Avx.RoundToNegativeInfinity(In.V256f64(11)));
        Check.Result(162, "Avx.RoundToNegativeInfinity(Vector256<double>)", hash);
    }

    private static void M163()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.RoundToPositiveInfinity(In.V256f64(0)));
        hash = Hash.Add(hash, Avx.RoundToPositiveInfinity(In.V256f64(11)));
        Check.Result(163, "Avx.RoundToPositiveInfinity(Vector256<double>)", hash);
    }

    private static void M164()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.RoundToZero(In.V256f64(0)));
        hash = Hash.Add(hash, Avx.RoundToZero(In.V256f64(11)));
        Check.Result(164, "Avx.RoundToZero(Vector256<double>)", hash);
    }

    private static void M165()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.RoundCurrentDirection(In.V256f64(0)));
        hash = Hash.Add(hash, Avx.RoundCurrentDirection(In.V256f64(11)));
        Check.Result(165, "Avx.RoundCurrentDirection(Vector256<double>)", hash);
    }

    private static void M166()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.CompareEqual(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.CompareEqual(In.V256f64(11), In.V256f64(18)));
        Check.Result(166, "Avx.CompareEqual(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M167()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.CompareNotEqual(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.CompareNotEqual(In.V256f64(11), In.V256f64(18)));
        Check.Result(167, "Avx.CompareNotEqual(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M168()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.CompareLessThan(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.CompareLessThan(In.V256f64(11), In.V256f64(18)));
        Check.Result(168, "Avx.CompareLessThan(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M169()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.CompareLessThanOrEqual(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.CompareLessThanOrEqual(In.V256f64(11), In.V256f64(18)));
        Check.Result(169, "Avx.CompareLessThanOrEqual(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M170()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.CompareGreaterThan(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.CompareGreaterThan(In.V256f64(11), In.V256f64(18)));
        Check.Result(170, "Avx.CompareGreaterThan(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M171()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.CompareGreaterThanOrEqual(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.CompareGreaterThanOrEqual(In.V256f64(11), In.V256f64(18)));
        Check.Result(171, "Avx.CompareGreaterThanOrEqual(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M172()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.CompareNotLessThan(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.CompareNotLessThan(In.V256f64(11), In.V256f64(18)));
        Check.Result(172, "Avx.CompareNotLessThan(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M173()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.CompareNotLessThanOrEqual(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.CompareNotLessThanOrEqual(In.V256f64(11), In.V256f64(18)));
        Check.Result(173, "Avx.CompareNotLessThanOrEqual(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M174()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.CompareNotGreaterThan(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.CompareNotGreaterThan(In.V256f64(11), In.V256f64(18)));
        Check.Result(174, "Avx.CompareNotGreaterThan(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M175()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.CompareNotGreaterThanOrEqual(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.CompareNotGreaterThanOrEqual(In.V256f64(11), In.V256f64(18)));
        Check.Result(175, "Avx.CompareNotGreaterThanOrEqual(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M176()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.CompareOrdered(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.CompareOrdered(In.V256f64(11), In.V256f64(18)));
        Check.Result(176, "Avx.CompareOrdered(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M177()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx.CompareUnordered(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx.CompareUnordered(In.V256f64(11), In.V256f64(18)));
        Check.Result(177, "Avx.CompareUnordered(Vector256<double>, Vector256<double>)", hash);
    }
}

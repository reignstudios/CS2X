// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class FmaTests
{
    public static void Run()
    {
        Check.Begin("Fma", Fma.IsSupported);
        if (Fma.IsSupported)
        {
            M1754();
            M1755();
            M1756();
            M1757();
            M1758();
            M1759();
            M1760();
            M1761();
            M1762();
            M1763();
            M1764();
            M1765();
            M1766();
            M1767();
            M1768();
            M1769();
            M1770();
            M1771();
            M1772();
            M1773();
            M1774();
            M1775();
            M1776();
            M1777();
            M1778();
            M1779();
            M1780();
            M1781();
            M1782();
            M1783();
            M1784();
            M1785();
        }
        Check.End(32);
    }

    private static void M1754()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplyAdd(In.V128f32(0), In.V128f32(7), In.V128f32(14)));
        hash = Hash.Add(hash, Fma.MultiplyAdd(In.V128f32(11), In.V128f32(18), In.V128f32(25)));
        Check.Result(1754, "Fma.MultiplyAdd(Vector128<float>, Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1755()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplyAdd(In.V256f32(0), In.V256f32(7), In.V256f32(14)));
        hash = Hash.Add(hash, Fma.MultiplyAdd(In.V256f32(11), In.V256f32(18), In.V256f32(25)));
        Check.Result(1755, "Fma.MultiplyAdd(Vector256<float>, Vector256<float>, Vector256<float>)", hash);
    }

    private static void M1756()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplyAdd(In.V128f64(0), In.V128f64(7), In.V128f64(14)));
        hash = Hash.Add(hash, Fma.MultiplyAdd(In.V128f64(11), In.V128f64(18), In.V128f64(25)));
        Check.Result(1756, "Fma.MultiplyAdd(Vector128<double>, Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1757()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplyAdd(In.V256f64(0), In.V256f64(7), In.V256f64(14)));
        hash = Hash.Add(hash, Fma.MultiplyAdd(In.V256f64(11), In.V256f64(18), In.V256f64(25)));
        Check.Result(1757, "Fma.MultiplyAdd(Vector256<double>, Vector256<double>, Vector256<double>)", hash);
    }

    private static void M1758()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplyAddScalar(In.V128f32(0), In.V128f32(7), In.V128f32(14)));
        hash = Hash.Add(hash, Fma.MultiplyAddScalar(In.V128f32(11), In.V128f32(18), In.V128f32(25)));
        Check.Result(1758, "Fma.MultiplyAddScalar(Vector128<float>, Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1759()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplyAddScalar(In.V128f64(0), In.V128f64(7), In.V128f64(14)));
        hash = Hash.Add(hash, Fma.MultiplyAddScalar(In.V128f64(11), In.V128f64(18), In.V128f64(25)));
        Check.Result(1759, "Fma.MultiplyAddScalar(Vector128<double>, Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1760()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplySubtract(In.V128f32(0), In.V128f32(7), In.V128f32(14)));
        hash = Hash.Add(hash, Fma.MultiplySubtract(In.V128f32(11), In.V128f32(18), In.V128f32(25)));
        Check.Result(1760, "Fma.MultiplySubtract(Vector128<float>, Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1761()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplySubtract(In.V256f32(0), In.V256f32(7), In.V256f32(14)));
        hash = Hash.Add(hash, Fma.MultiplySubtract(In.V256f32(11), In.V256f32(18), In.V256f32(25)));
        Check.Result(1761, "Fma.MultiplySubtract(Vector256<float>, Vector256<float>, Vector256<float>)", hash);
    }

    private static void M1762()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplySubtract(In.V128f64(0), In.V128f64(7), In.V128f64(14)));
        hash = Hash.Add(hash, Fma.MultiplySubtract(In.V128f64(11), In.V128f64(18), In.V128f64(25)));
        Check.Result(1762, "Fma.MultiplySubtract(Vector128<double>, Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1763()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplySubtract(In.V256f64(0), In.V256f64(7), In.V256f64(14)));
        hash = Hash.Add(hash, Fma.MultiplySubtract(In.V256f64(11), In.V256f64(18), In.V256f64(25)));
        Check.Result(1763, "Fma.MultiplySubtract(Vector256<double>, Vector256<double>, Vector256<double>)", hash);
    }

    private static void M1764()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplySubtractScalar(In.V128f32(0), In.V128f32(7), In.V128f32(14)));
        hash = Hash.Add(hash, Fma.MultiplySubtractScalar(In.V128f32(11), In.V128f32(18), In.V128f32(25)));
        Check.Result(1764, "Fma.MultiplySubtractScalar(Vector128<float>, Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1765()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplySubtractScalar(In.V128f64(0), In.V128f64(7), In.V128f64(14)));
        hash = Hash.Add(hash, Fma.MultiplySubtractScalar(In.V128f64(11), In.V128f64(18), In.V128f64(25)));
        Check.Result(1765, "Fma.MultiplySubtractScalar(Vector128<double>, Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1766()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplyAddNegated(In.V128f32(0), In.V128f32(7), In.V128f32(14)));
        hash = Hash.Add(hash, Fma.MultiplyAddNegated(In.V128f32(11), In.V128f32(18), In.V128f32(25)));
        Check.Result(1766, "Fma.MultiplyAddNegated(Vector128<float>, Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1767()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplyAddNegated(In.V256f32(0), In.V256f32(7), In.V256f32(14)));
        hash = Hash.Add(hash, Fma.MultiplyAddNegated(In.V256f32(11), In.V256f32(18), In.V256f32(25)));
        Check.Result(1767, "Fma.MultiplyAddNegated(Vector256<float>, Vector256<float>, Vector256<float>)", hash);
    }

    private static void M1768()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplyAddNegated(In.V128f64(0), In.V128f64(7), In.V128f64(14)));
        hash = Hash.Add(hash, Fma.MultiplyAddNegated(In.V128f64(11), In.V128f64(18), In.V128f64(25)));
        Check.Result(1768, "Fma.MultiplyAddNegated(Vector128<double>, Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1769()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplyAddNegated(In.V256f64(0), In.V256f64(7), In.V256f64(14)));
        hash = Hash.Add(hash, Fma.MultiplyAddNegated(In.V256f64(11), In.V256f64(18), In.V256f64(25)));
        Check.Result(1769, "Fma.MultiplyAddNegated(Vector256<double>, Vector256<double>, Vector256<double>)", hash);
    }

    private static void M1770()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplyAddNegatedScalar(In.V128f32(0), In.V128f32(7), In.V128f32(14)));
        hash = Hash.Add(hash, Fma.MultiplyAddNegatedScalar(In.V128f32(11), In.V128f32(18), In.V128f32(25)));
        Check.Result(1770, "Fma.MultiplyAddNegatedScalar(Vector128<float>, Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1771()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplyAddNegatedScalar(In.V128f64(0), In.V128f64(7), In.V128f64(14)));
        hash = Hash.Add(hash, Fma.MultiplyAddNegatedScalar(In.V128f64(11), In.V128f64(18), In.V128f64(25)));
        Check.Result(1771, "Fma.MultiplyAddNegatedScalar(Vector128<double>, Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1772()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplySubtractNegated(In.V128f32(0), In.V128f32(7), In.V128f32(14)));
        hash = Hash.Add(hash, Fma.MultiplySubtractNegated(In.V128f32(11), In.V128f32(18), In.V128f32(25)));
        Check.Result(1772, "Fma.MultiplySubtractNegated(Vector128<float>, Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1773()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplySubtractNegated(In.V256f32(0), In.V256f32(7), In.V256f32(14)));
        hash = Hash.Add(hash, Fma.MultiplySubtractNegated(In.V256f32(11), In.V256f32(18), In.V256f32(25)));
        Check.Result(1773, "Fma.MultiplySubtractNegated(Vector256<float>, Vector256<float>, Vector256<float>)", hash);
    }

    private static void M1774()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplySubtractNegated(In.V128f64(0), In.V128f64(7), In.V128f64(14)));
        hash = Hash.Add(hash, Fma.MultiplySubtractNegated(In.V128f64(11), In.V128f64(18), In.V128f64(25)));
        Check.Result(1774, "Fma.MultiplySubtractNegated(Vector128<double>, Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1775()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplySubtractNegated(In.V256f64(0), In.V256f64(7), In.V256f64(14)));
        hash = Hash.Add(hash, Fma.MultiplySubtractNegated(In.V256f64(11), In.V256f64(18), In.V256f64(25)));
        Check.Result(1775, "Fma.MultiplySubtractNegated(Vector256<double>, Vector256<double>, Vector256<double>)", hash);
    }

    private static void M1776()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplySubtractNegatedScalar(In.V128f32(0), In.V128f32(7), In.V128f32(14)));
        hash = Hash.Add(hash, Fma.MultiplySubtractNegatedScalar(In.V128f32(11), In.V128f32(18), In.V128f32(25)));
        Check.Result(1776, "Fma.MultiplySubtractNegatedScalar(Vector128<float>, Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1777()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplySubtractNegatedScalar(In.V128f64(0), In.V128f64(7), In.V128f64(14)));
        hash = Hash.Add(hash, Fma.MultiplySubtractNegatedScalar(In.V128f64(11), In.V128f64(18), In.V128f64(25)));
        Check.Result(1777, "Fma.MultiplySubtractNegatedScalar(Vector128<double>, Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1778()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplyAddSubtract(In.V128f32(0), In.V128f32(7), In.V128f32(14)));
        hash = Hash.Add(hash, Fma.MultiplyAddSubtract(In.V128f32(11), In.V128f32(18), In.V128f32(25)));
        Check.Result(1778, "Fma.MultiplyAddSubtract(Vector128<float>, Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1779()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplyAddSubtract(In.V256f32(0), In.V256f32(7), In.V256f32(14)));
        hash = Hash.Add(hash, Fma.MultiplyAddSubtract(In.V256f32(11), In.V256f32(18), In.V256f32(25)));
        Check.Result(1779, "Fma.MultiplyAddSubtract(Vector256<float>, Vector256<float>, Vector256<float>)", hash);
    }

    private static void M1780()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplyAddSubtract(In.V128f64(0), In.V128f64(7), In.V128f64(14)));
        hash = Hash.Add(hash, Fma.MultiplyAddSubtract(In.V128f64(11), In.V128f64(18), In.V128f64(25)));
        Check.Result(1780, "Fma.MultiplyAddSubtract(Vector128<double>, Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1781()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplyAddSubtract(In.V256f64(0), In.V256f64(7), In.V256f64(14)));
        hash = Hash.Add(hash, Fma.MultiplyAddSubtract(In.V256f64(11), In.V256f64(18), In.V256f64(25)));
        Check.Result(1781, "Fma.MultiplyAddSubtract(Vector256<double>, Vector256<double>, Vector256<double>)", hash);
    }

    private static void M1782()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplySubtractAdd(In.V128f32(0), In.V128f32(7), In.V128f32(14)));
        hash = Hash.Add(hash, Fma.MultiplySubtractAdd(In.V128f32(11), In.V128f32(18), In.V128f32(25)));
        Check.Result(1782, "Fma.MultiplySubtractAdd(Vector128<float>, Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1783()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplySubtractAdd(In.V256f32(0), In.V256f32(7), In.V256f32(14)));
        hash = Hash.Add(hash, Fma.MultiplySubtractAdd(In.V256f32(11), In.V256f32(18), In.V256f32(25)));
        Check.Result(1783, "Fma.MultiplySubtractAdd(Vector256<float>, Vector256<float>, Vector256<float>)", hash);
    }

    private static void M1784()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplySubtractAdd(In.V128f64(0), In.V128f64(7), In.V128f64(14)));
        hash = Hash.Add(hash, Fma.MultiplySubtractAdd(In.V128f64(11), In.V128f64(18), In.V128f64(25)));
        Check.Result(1784, "Fma.MultiplySubtractAdd(Vector128<double>, Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1785()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Fma.MultiplySubtractAdd(In.V256f64(0), In.V256f64(7), In.V256f64(14)));
        hash = Hash.Add(hash, Fma.MultiplySubtractAdd(In.V256f64(11), In.V256f64(18), In.V256f64(25)));
        Check.Result(1785, "Fma.MultiplySubtractAdd(Vector256<double>, Vector256<double>, Vector256<double>)", hash);
    }
}

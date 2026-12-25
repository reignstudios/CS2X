// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class SseTests
{
    public static void Run()
    {
        Check.Begin("Sse", Sse.IsSupported);
        if (Sse.IsSupported)
        {
            M1805();
            M1806();
            M1807();
            M1808();
            M1809();
            M1810();
            M1811();
            M1812();
            M1813();
            M1814();
            M1815();
            M1816();
            M1817();
            M1818();
            M1819();
            M1820();
            M1821();
            M1822();
            M1823();
            M1824();
            M1825();
            M1826();
            M1827();
            M1828();
            M1829();
            M1830();
            M1831();
            M1832();
            M1833();
            M1834();
            M1835();
            M1836();
            M1837();
            M1838();
            M1839();
            M1840();
            M1841();
            M1842();
            M1843();
            M1844();
            M1845();
            M1846();
            M1847();
            M1848();
            M1849();
            M1850();
            M1851();
            M1852();
            M1853();
            M1854();
            M1855();
            M1856();
            M1857();
            M1858();
            M1859();
            M1860();
            M1861();
            M1862();
            M1863();
            M1864();
            M1865();
            M1866();
            M1867();
            M1868();
            M1869();
            M1870();
            M1871();
            M1872();
            M1873();
            M1874();
            M1875();
            M1876();
        }
        Check.End(72);
        Check.Begin("Sse.X64", Sse.X64.IsSupported);
        if (Sse.X64.IsSupported)
        {
            M1877();
            M1878();
            M1879();
        }
        Check.End(3);
    }

    private static void M1805()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.Add(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.Add(In.V128f32(11), In.V128f32(18)));
        Check.Result(1805, "Sse.Add(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1806()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.Subtract(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.Subtract(In.V128f32(11), In.V128f32(18)));
        Check.Result(1806, "Sse.Subtract(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1807()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.Multiply(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.Multiply(In.V128f32(11), In.V128f32(18)));
        Check.Result(1807, "Sse.Multiply(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1808()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.Divide(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.Divide(In.V128f32(11), In.V128f32(18)));
        Check.Result(1808, "Sse.Divide(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1809()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.And(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.And(In.V128f32(11), In.V128f32(18)));
        Check.Result(1809, "Sse.And(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1810()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.Or(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.Or(In.V128f32(11), In.V128f32(18)));
        Check.Result(1810, "Sse.Or(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1811()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.Xor(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.Xor(In.V128f32(11), In.V128f32(18)));
        Check.Result(1811, "Sse.Xor(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1812()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.AndNot(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.AndNot(In.V128f32(11), In.V128f32(18)));
        Check.Result(1812, "Sse.AndNot(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1813()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.Min(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.Min(In.V128f32(11), In.V128f32(18)));
        Check.Result(1813, "Sse.Min(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1814()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.Max(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.Max(In.V128f32(11), In.V128f32(18)));
        Check.Result(1814, "Sse.Max(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1815()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.AddScalar(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.AddScalar(In.V128f32(11), In.V128f32(18)));
        Check.Result(1815, "Sse.AddScalar(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1816()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.SubtractScalar(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.SubtractScalar(In.V128f32(11), In.V128f32(18)));
        Check.Result(1816, "Sse.SubtractScalar(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1817()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.MultiplyScalar(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.MultiplyScalar(In.V128f32(11), In.V128f32(18)));
        Check.Result(1817, "Sse.MultiplyScalar(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1818()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.DivideScalar(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.DivideScalar(In.V128f32(11), In.V128f32(18)));
        Check.Result(1818, "Sse.DivideScalar(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1819()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.MinScalar(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.MinScalar(In.V128f32(11), In.V128f32(18)));
        Check.Result(1819, "Sse.MinScalar(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1820()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.MaxScalar(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.MaxScalar(In.V128f32(11), In.V128f32(18)));
        Check.Result(1820, "Sse.MaxScalar(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1821()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.Sqrt(In.V128f32(0)));
        hash = Hash.Add(hash, Sse.Sqrt(In.V128f32(11)));
        Check.Result(1821, "Sse.Sqrt(Vector128<float>)", hash);
    }

    private static void M1822()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.SqrtScalar(In.V128f32(0)));
        hash = Hash.Add(hash, Sse.SqrtScalar(In.V128f32(11)));
        Check.Result(1822, "Sse.SqrtScalar(Vector128<float>)", hash);
    }

    private static void M1823()
    {
        ulong hash = Hash.Start;
        Sse.Reciprocal(In.V128f32(0));
        hash = Hash.Mix(hash, 1UL);
        Sse.Reciprocal(In.V128f32(11));
        hash = Hash.Mix(hash, 1UL);
        Check.Result(1823, "Sse.Reciprocal(Vector128<float>)", hash);
    }

    private static void M1824()
    {
        ulong hash = Hash.Start;
        Sse.ReciprocalScalar(In.V128f32(0));
        hash = Hash.Mix(hash, 1UL);
        Sse.ReciprocalScalar(In.V128f32(11));
        hash = Hash.Mix(hash, 1UL);
        Check.Result(1824, "Sse.ReciprocalScalar(Vector128<float>)", hash);
    }

    private static void M1825()
    {
        ulong hash = Hash.Start;
        Sse.ReciprocalSqrt(In.V128f32(0));
        hash = Hash.Mix(hash, 1UL);
        Sse.ReciprocalSqrt(In.V128f32(11));
        hash = Hash.Mix(hash, 1UL);
        Check.Result(1825, "Sse.ReciprocalSqrt(Vector128<float>)", hash);
    }

    private static void M1826()
    {
        ulong hash = Hash.Start;
        Sse.ReciprocalSqrtScalar(In.V128f32(0));
        hash = Hash.Mix(hash, 1UL);
        Sse.ReciprocalSqrtScalar(In.V128f32(11));
        hash = Hash.Mix(hash, 1UL);
        Check.Result(1826, "Sse.ReciprocalSqrtScalar(Vector128<float>)", hash);
    }

    private static void M1827()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareEqual(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareEqual(In.V128f32(11), In.V128f32(18)));
        Check.Result(1827, "Sse.CompareEqual(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1828()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareNotEqual(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareNotEqual(In.V128f32(11), In.V128f32(18)));
        Check.Result(1828, "Sse.CompareNotEqual(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1829()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareLessThan(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareLessThan(In.V128f32(11), In.V128f32(18)));
        Check.Result(1829, "Sse.CompareLessThan(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1830()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareLessThanOrEqual(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareLessThanOrEqual(In.V128f32(11), In.V128f32(18)));
        Check.Result(1830, "Sse.CompareLessThanOrEqual(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1831()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareGreaterThan(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareGreaterThan(In.V128f32(11), In.V128f32(18)));
        Check.Result(1831, "Sse.CompareGreaterThan(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1832()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareGreaterThanOrEqual(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareGreaterThanOrEqual(In.V128f32(11), In.V128f32(18)));
        Check.Result(1832, "Sse.CompareGreaterThanOrEqual(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1833()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareNotLessThan(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareNotLessThan(In.V128f32(11), In.V128f32(18)));
        Check.Result(1833, "Sse.CompareNotLessThan(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1834()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareNotLessThanOrEqual(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareNotLessThanOrEqual(In.V128f32(11), In.V128f32(18)));
        Check.Result(1834, "Sse.CompareNotLessThanOrEqual(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1835()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareNotGreaterThan(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareNotGreaterThan(In.V128f32(11), In.V128f32(18)));
        Check.Result(1835, "Sse.CompareNotGreaterThan(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1836()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareNotGreaterThanOrEqual(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareNotGreaterThanOrEqual(In.V128f32(11), In.V128f32(18)));
        Check.Result(1836, "Sse.CompareNotGreaterThanOrEqual(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1837()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareOrdered(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareOrdered(In.V128f32(11), In.V128f32(18)));
        Check.Result(1837, "Sse.CompareOrdered(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1838()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareUnordered(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareUnordered(In.V128f32(11), In.V128f32(18)));
        Check.Result(1838, "Sse.CompareUnordered(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1839()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareScalarEqual(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareScalarEqual(In.V128f32(11), In.V128f32(18)));
        Check.Result(1839, "Sse.CompareScalarEqual(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1840()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareScalarNotEqual(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareScalarNotEqual(In.V128f32(11), In.V128f32(18)));
        Check.Result(1840, "Sse.CompareScalarNotEqual(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1841()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareScalarLessThan(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareScalarLessThan(In.V128f32(11), In.V128f32(18)));
        Check.Result(1841, "Sse.CompareScalarLessThan(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1842()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareScalarLessThanOrEqual(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareScalarLessThanOrEqual(In.V128f32(11), In.V128f32(18)));
        Check.Result(1842, "Sse.CompareScalarLessThanOrEqual(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1843()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareScalarGreaterThan(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareScalarGreaterThan(In.V128f32(11), In.V128f32(18)));
        Check.Result(1843, "Sse.CompareScalarGreaterThan(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1844()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareScalarGreaterThanOrEqual(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareScalarGreaterThanOrEqual(In.V128f32(11), In.V128f32(18)));
        Check.Result(1844, "Sse.CompareScalarGreaterThanOrEqual(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1845()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareScalarNotLessThan(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareScalarNotLessThan(In.V128f32(11), In.V128f32(18)));
        Check.Result(1845, "Sse.CompareScalarNotLessThan(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1846()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareScalarNotLessThanOrEqual(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareScalarNotLessThanOrEqual(In.V128f32(11), In.V128f32(18)));
        Check.Result(1846, "Sse.CompareScalarNotLessThanOrEqual(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1847()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareScalarNotGreaterThan(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareScalarNotGreaterThan(In.V128f32(11), In.V128f32(18)));
        Check.Result(1847, "Sse.CompareScalarNotGreaterThan(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1848()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareScalarNotGreaterThanOrEqual(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareScalarNotGreaterThanOrEqual(In.V128f32(11), In.V128f32(18)));
        Check.Result(1848, "Sse.CompareScalarNotGreaterThanOrEqual(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1849()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareScalarOrdered(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareScalarOrdered(In.V128f32(11), In.V128f32(18)));
        Check.Result(1849, "Sse.CompareScalarOrdered(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1850()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareScalarUnordered(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareScalarUnordered(In.V128f32(11), In.V128f32(18)));
        Check.Result(1850, "Sse.CompareScalarUnordered(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1851()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareScalarOrderedEqual(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareScalarOrderedEqual(In.V128f32(11), In.V128f32(18)));
        hash = Hash.Add(hash, Sse.CompareScalarOrderedEqual(In.V128f32(5), In.V128f32(5)));
        Check.Result(1851, "Sse.CompareScalarOrderedEqual(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1852()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareScalarOrderedNotEqual(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareScalarOrderedNotEqual(In.V128f32(11), In.V128f32(18)));
        hash = Hash.Add(hash, Sse.CompareScalarOrderedNotEqual(In.V128f32(5), In.V128f32(5)));
        Check.Result(1852, "Sse.CompareScalarOrderedNotEqual(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1853()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareScalarOrderedLessThan(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareScalarOrderedLessThan(In.V128f32(11), In.V128f32(18)));
        hash = Hash.Add(hash, Sse.CompareScalarOrderedLessThan(In.V128f32(5), In.V128f32(5)));
        Check.Result(1853, "Sse.CompareScalarOrderedLessThan(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1854()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareScalarOrderedLessThanOrEqual(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareScalarOrderedLessThanOrEqual(In.V128f32(11), In.V128f32(18)));
        hash = Hash.Add(hash, Sse.CompareScalarOrderedLessThanOrEqual(In.V128f32(5), In.V128f32(5)));
        Check.Result(1854, "Sse.CompareScalarOrderedLessThanOrEqual(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1855()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareScalarOrderedGreaterThan(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareScalarOrderedGreaterThan(In.V128f32(11), In.V128f32(18)));
        hash = Hash.Add(hash, Sse.CompareScalarOrderedGreaterThan(In.V128f32(5), In.V128f32(5)));
        Check.Result(1855, "Sse.CompareScalarOrderedGreaterThan(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1856()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareScalarOrderedGreaterThanOrEqual(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareScalarOrderedGreaterThanOrEqual(In.V128f32(11), In.V128f32(18)));
        hash = Hash.Add(hash, Sse.CompareScalarOrderedGreaterThanOrEqual(In.V128f32(5), In.V128f32(5)));
        Check.Result(1856, "Sse.CompareScalarOrderedGreaterThanOrEqual(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1857()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareScalarUnorderedEqual(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareScalarUnorderedEqual(In.V128f32(11), In.V128f32(18)));
        hash = Hash.Add(hash, Sse.CompareScalarUnorderedEqual(In.V128f32(5), In.V128f32(5)));
        Check.Result(1857, "Sse.CompareScalarUnorderedEqual(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1858()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareScalarUnorderedNotEqual(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareScalarUnorderedNotEqual(In.V128f32(11), In.V128f32(18)));
        hash = Hash.Add(hash, Sse.CompareScalarUnorderedNotEqual(In.V128f32(5), In.V128f32(5)));
        Check.Result(1858, "Sse.CompareScalarUnorderedNotEqual(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1859()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareScalarUnorderedLessThan(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareScalarUnorderedLessThan(In.V128f32(11), In.V128f32(18)));
        hash = Hash.Add(hash, Sse.CompareScalarUnorderedLessThan(In.V128f32(5), In.V128f32(5)));
        Check.Result(1859, "Sse.CompareScalarUnorderedLessThan(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1860()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareScalarUnorderedLessThanOrEqual(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareScalarUnorderedLessThanOrEqual(In.V128f32(11), In.V128f32(18)));
        hash = Hash.Add(hash, Sse.CompareScalarUnorderedLessThanOrEqual(In.V128f32(5), In.V128f32(5)));
        Check.Result(1860, "Sse.CompareScalarUnorderedLessThanOrEqual(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1861()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareScalarUnorderedGreaterThan(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareScalarUnorderedGreaterThan(In.V128f32(11), In.V128f32(18)));
        hash = Hash.Add(hash, Sse.CompareScalarUnorderedGreaterThan(In.V128f32(5), In.V128f32(5)));
        Check.Result(1861, "Sse.CompareScalarUnorderedGreaterThan(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1862()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.CompareScalarUnorderedGreaterThanOrEqual(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.CompareScalarUnorderedGreaterThanOrEqual(In.V128f32(11), In.V128f32(18)));
        hash = Hash.Add(hash, Sse.CompareScalarUnorderedGreaterThanOrEqual(In.V128f32(5), In.V128f32(5)));
        Check.Result(1862, "Sse.CompareScalarUnorderedGreaterThanOrEqual(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1863()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.ConvertToInt32(In.V128f32(0)));
        hash = Hash.Add(hash, Sse.ConvertToInt32(In.V128f32(11)));
        Check.Result(1863, "Sse.ConvertToInt32(Vector128<float>)", hash);
    }

    private static void M1864()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.ConvertToInt32WithTruncation(In.V128f32(0)));
        hash = Hash.Add(hash, Sse.ConvertToInt32WithTruncation(In.V128f32(11)));
        Check.Result(1864, "Sse.ConvertToInt32WithTruncation(Vector128<float>)", hash);
    }

    private static void M1865()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.ConvertScalarToVector128Single(In.V128f32(0), Data.I32[10]));
        hash = Hash.Add(hash, Sse.ConvertScalarToVector128Single(In.V128f32(11), Data.I32[21]));
        Check.Result(1865, "Sse.ConvertScalarToVector128Single(Vector128<float>, int)", hash);
    }

    private static void M1866()
    {
        ulong hash = Hash.Start;
        Sse.StoreFence();
        hash = Hash.Mix(hash, 1UL);
        Sse.StoreFence();
        hash = Hash.Mix(hash, 1UL);
        Check.Result(1866, "Sse.StoreFence()", hash);
    }

    private static void M1867()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.MoveHighToLow(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.MoveHighToLow(In.V128f32(11), In.V128f32(18)));
        Check.Result(1867, "Sse.MoveHighToLow(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1868()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.MoveLowToHigh(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.MoveLowToHigh(In.V128f32(11), In.V128f32(18)));
        Check.Result(1868, "Sse.MoveLowToHigh(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1869()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.MoveScalar(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.MoveScalar(In.V128f32(11), In.V128f32(18)));
        Check.Result(1869, "Sse.MoveScalar(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1870()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.MoveMask(In.V128f32(0)));
        hash = Hash.Add(hash, Sse.MoveMask(In.V128f32(11)));
        Check.Result(1870, "Sse.MoveMask(Vector128<float>)", hash);
    }

    private static void M1871()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.Shuffle(In.V128f32(0), In.V128f32(7), 179));
        hash = Hash.Add(hash, Sse.Shuffle(In.V128f32(11), In.V128f32(18), 80));
        Check.Result(1871, "Sse.Shuffle(Vector128<float>, Vector128<float>, byte)", hash);
    }

    private static void M1872()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.UnpackHigh(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.UnpackHigh(In.V128f32(11), In.V128f32(18)));
        Check.Result(1872, "Sse.UnpackHigh(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1873()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.UnpackLow(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.UnpackLow(In.V128f32(11), In.V128f32(18)));
        Check.Result(1873, "Sse.UnpackLow(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1874()
    {
        ulong hash = Hash.Start;
        Sse.ReciprocalScalar(In.V128f32(0), In.V128f32(7));
        hash = Hash.Mix(hash, 1UL);
        Sse.ReciprocalScalar(In.V128f32(11), In.V128f32(18));
        hash = Hash.Mix(hash, 1UL);
        Check.Result(1874, "Sse.ReciprocalScalar(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1875()
    {
        ulong hash = Hash.Start;
        Sse.ReciprocalSqrtScalar(In.V128f32(0), In.V128f32(7));
        hash = Hash.Mix(hash, 1UL);
        Sse.ReciprocalSqrtScalar(In.V128f32(11), In.V128f32(18));
        hash = Hash.Mix(hash, 1UL);
        Check.Result(1875, "Sse.ReciprocalSqrtScalar(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1876()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.SqrtScalar(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse.SqrtScalar(In.V128f32(11), In.V128f32(18)));
        Check.Result(1876, "Sse.SqrtScalar(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1877()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.X64.ConvertToInt64(In.V128f32(0)));
        hash = Hash.Add(hash, Sse.X64.ConvertToInt64(In.V128f32(11)));
        Check.Result(1877, "Sse.X64.ConvertToInt64(Vector128<float>)", hash);
    }

    private static void M1878()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.X64.ConvertToInt64WithTruncation(In.V128f32(0)));
        hash = Hash.Add(hash, Sse.X64.ConvertToInt64WithTruncation(In.V128f32(11)));
        Check.Result(1878, "Sse.X64.ConvertToInt64WithTruncation(Vector128<float>)", hash);
    }

    private static void M1879()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse.X64.ConvertScalarToVector128Single(In.V128f32(0), Data.I64[10]));
        hash = Hash.Add(hash, Sse.X64.ConvertScalarToVector128Single(In.V128f32(11), Data.I64[21]));
        Check.Result(1879, "Sse.X64.ConvertScalarToVector128Single(Vector128<float>, long)", hash);
    }
}

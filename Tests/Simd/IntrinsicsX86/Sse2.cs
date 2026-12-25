// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class Sse2Tests
{
    public static void Run()
    {
        Check.Begin("Sse2", Sse2.IsSupported);
        if (Sse2.IsSupported)
        {
            M1880();
            M1881();
            M1882();
            M1883();
            M1884();
            M1885();
            M1886();
            M1887();
            M1888();
            M1889();
            M1890();
            M1891();
            M1892();
            M1893();
            M1894();
            M1895();
            M1896();
            M1897();
            M1898();
            M1899();
            M1900();
            M1901();
            M1902();
            M1903();
            M1904();
            M1905();
            M1906();
            M1907();
            M1908();
            M1909();
            M1910();
            M1911();
            M1912();
            M1913();
            M1914();
            M1915();
            M1916();
            M1917();
            M1918();
            M1919();
            M1920();
            M1921();
            M1922();
            M1923();
            M1924();
            M1925();
            M1926();
            M1927();
            M1928();
            M1929();
            M1930();
            M1931();
            M1932();
            M1933();
            M1934();
            M1935();
            M1936();
            M1937();
            M1938();
            M1939();
            M1940();
            M1941();
            M1942();
            M1943();
            M1944();
            M1945();
            M1946();
            M1947();
            M1948();
            M1949();
            M1950();
            M1951();
            M1952();
            M1953();
            M1954();
            M1955();
            M1956();
            M1957();
            M1958();
            M1959();
            M1960();
            M1961();
            M1962();
            M1963();
            M1964();
            M1965();
            M1966();
            M1967();
            M1968();
            M1969();
            M1970();
            M1971();
            M1972();
            M1973();
            M1974();
            M1975();
            M1976();
            M1977();
            M1978();
            M1979();
            M1980();
            M1981();
            M1982();
            M1983();
            M1984();
            M1985();
            M1986();
            M1987();
            M1988();
            M1989();
            M1990();
            M1991();
            M1992();
            M1993();
            M1994();
            M1995();
            M1996();
            M1997();
            M1998();
            M1999();
            M2000();
            M2001();
            M2002();
            M2003();
            M2004();
            M2005();
            M2006();
            M2007();
            M2008();
            M2009();
            M2010();
            M2011();
            M2012();
            M2013();
            M2014();
            M2015();
            M2016();
            M2017();
            M2018();
            M2019();
            M2020();
            M2021();
            M2022();
            M2023();
            M2024();
            M2025();
            M2026();
            M2027();
            M2028();
            M2029();
            M2030();
            M2031();
            M2032();
            M2033();
            M2034();
            M2035();
            M2036();
            M2037();
            M2038();
            M2039();
            M2040();
            M2041();
            M2042();
            M2043();
            M2044();
            M2045();
            M2046();
            M2047();
            M2048();
            M2049();
            M2050();
            M2051();
            M2052();
            M2053();
            M2054();
            M2055();
            M2056();
            M2057();
            M2058();
            M2059();
            M2060();
            M2061();
            M2062();
            M2063();
            M2064();
            M2065();
            M2066();
            M2067();
            M2068();
            M2069();
            M2070();
            M2071();
            M2072();
            M2073();
            M2074();
            M2075();
            M2076();
            M2077();
            M2078();
            M2079();
            M2080();
            M2081();
            M2082();
            M2083();
            M2084();
            M2085();
            M2086();
            M2087();
            M2088();
            M2089();
            M2090();
            M2091();
            M2092();
            M2093();
            M2094();
            M2095();
            M2096();
            M2097();
            M2098();
            M2099();
            M2100();
            M2101();
            M2102();
            M2103();
            M2104();
            M2105();
            M2106();
            M2107();
            M2108();
            M2109();
            M2110();
            M2111();
            M2112();
            M2113();
            M2114();
            M2115();
        }
        Check.End(236);
        Check.Begin("Sse2.X64", Sse2.X64.IsSupported);
        if (Sse2.X64.IsSupported)
        {
            M2116();
            M2117();
            M2118();
            M2119();
            M2120();
            M2121();
            M2122();
        }
        Check.End(7);
    }

    private static void M1880()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Add(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.Add(In.V128f64(11), In.V128f64(18)));
        Check.Result(1880, "Sse2.Add(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1881()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Subtract(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.Subtract(In.V128f64(11), In.V128f64(18)));
        Check.Result(1881, "Sse2.Subtract(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1882()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Multiply(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.Multiply(In.V128f64(11), In.V128f64(18)));
        Check.Result(1882, "Sse2.Multiply(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1883()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Divide(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.Divide(In.V128f64(11), In.V128f64(18)));
        Check.Result(1883, "Sse2.Divide(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1884()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.And(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.And(In.V128f64(11), In.V128f64(18)));
        Check.Result(1884, "Sse2.And(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1885()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Or(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.Or(In.V128f64(11), In.V128f64(18)));
        Check.Result(1885, "Sse2.Or(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1886()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Xor(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.Xor(In.V128f64(11), In.V128f64(18)));
        Check.Result(1886, "Sse2.Xor(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1887()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.AndNot(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.AndNot(In.V128f64(11), In.V128f64(18)));
        Check.Result(1887, "Sse2.AndNot(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1888()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Min(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.Min(In.V128f64(11), In.V128f64(18)));
        Check.Result(1888, "Sse2.Min(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1889()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Max(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.Max(In.V128f64(11), In.V128f64(18)));
        Check.Result(1889, "Sse2.Max(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1890()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.AddScalar(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.AddScalar(In.V128f64(11), In.V128f64(18)));
        Check.Result(1890, "Sse2.AddScalar(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1891()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.SubtractScalar(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.SubtractScalar(In.V128f64(11), In.V128f64(18)));
        Check.Result(1891, "Sse2.SubtractScalar(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1892()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.MultiplyScalar(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.MultiplyScalar(In.V128f64(11), In.V128f64(18)));
        Check.Result(1892, "Sse2.MultiplyScalar(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1893()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.DivideScalar(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.DivideScalar(In.V128f64(11), In.V128f64(18)));
        Check.Result(1893, "Sse2.DivideScalar(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1894()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.MinScalar(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.MinScalar(In.V128f64(11), In.V128f64(18)));
        Check.Result(1894, "Sse2.MinScalar(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1895()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.MaxScalar(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.MaxScalar(In.V128f64(11), In.V128f64(18)));
        Check.Result(1895, "Sse2.MaxScalar(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1896()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Sqrt(In.V128f64(0)));
        hash = Hash.Add(hash, Sse2.Sqrt(In.V128f64(11)));
        Check.Result(1896, "Sse2.Sqrt(Vector128<double>)", hash);
    }

    private static void M1897()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.SqrtScalar(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.SqrtScalar(In.V128f64(11), In.V128f64(18)));
        Check.Result(1897, "Sse2.SqrtScalar(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1898()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareEqual(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareEqual(In.V128f64(11), In.V128f64(18)));
        Check.Result(1898, "Sse2.CompareEqual(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1899()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareNotEqual(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareNotEqual(In.V128f64(11), In.V128f64(18)));
        Check.Result(1899, "Sse2.CompareNotEqual(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1900()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareLessThan(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareLessThan(In.V128f64(11), In.V128f64(18)));
        Check.Result(1900, "Sse2.CompareLessThan(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1901()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareLessThanOrEqual(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareLessThanOrEqual(In.V128f64(11), In.V128f64(18)));
        Check.Result(1901, "Sse2.CompareLessThanOrEqual(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1902()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareGreaterThan(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareGreaterThan(In.V128f64(11), In.V128f64(18)));
        Check.Result(1902, "Sse2.CompareGreaterThan(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1903()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareGreaterThanOrEqual(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareGreaterThanOrEqual(In.V128f64(11), In.V128f64(18)));
        Check.Result(1903, "Sse2.CompareGreaterThanOrEqual(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1904()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareNotLessThan(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareNotLessThan(In.V128f64(11), In.V128f64(18)));
        Check.Result(1904, "Sse2.CompareNotLessThan(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1905()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareNotLessThanOrEqual(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareNotLessThanOrEqual(In.V128f64(11), In.V128f64(18)));
        Check.Result(1905, "Sse2.CompareNotLessThanOrEqual(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1906()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareNotGreaterThan(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareNotGreaterThan(In.V128f64(11), In.V128f64(18)));
        Check.Result(1906, "Sse2.CompareNotGreaterThan(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1907()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareNotGreaterThanOrEqual(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareNotGreaterThanOrEqual(In.V128f64(11), In.V128f64(18)));
        Check.Result(1907, "Sse2.CompareNotGreaterThanOrEqual(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1908()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareOrdered(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareOrdered(In.V128f64(11), In.V128f64(18)));
        Check.Result(1908, "Sse2.CompareOrdered(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1909()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareUnordered(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareUnordered(In.V128f64(11), In.V128f64(18)));
        Check.Result(1909, "Sse2.CompareUnordered(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1910()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareScalarEqual(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareScalarEqual(In.V128f64(11), In.V128f64(18)));
        Check.Result(1910, "Sse2.CompareScalarEqual(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1911()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareScalarNotEqual(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareScalarNotEqual(In.V128f64(11), In.V128f64(18)));
        Check.Result(1911, "Sse2.CompareScalarNotEqual(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1912()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareScalarLessThan(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareScalarLessThan(In.V128f64(11), In.V128f64(18)));
        Check.Result(1912, "Sse2.CompareScalarLessThan(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1913()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareScalarLessThanOrEqual(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareScalarLessThanOrEqual(In.V128f64(11), In.V128f64(18)));
        Check.Result(1913, "Sse2.CompareScalarLessThanOrEqual(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1914()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareScalarGreaterThan(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareScalarGreaterThan(In.V128f64(11), In.V128f64(18)));
        Check.Result(1914, "Sse2.CompareScalarGreaterThan(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1915()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareScalarGreaterThanOrEqual(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareScalarGreaterThanOrEqual(In.V128f64(11), In.V128f64(18)));
        Check.Result(1915, "Sse2.CompareScalarGreaterThanOrEqual(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1916()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareScalarNotLessThan(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareScalarNotLessThan(In.V128f64(11), In.V128f64(18)));
        Check.Result(1916, "Sse2.CompareScalarNotLessThan(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1917()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareScalarNotLessThanOrEqual(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareScalarNotLessThanOrEqual(In.V128f64(11), In.V128f64(18)));
        Check.Result(1917, "Sse2.CompareScalarNotLessThanOrEqual(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1918()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareScalarNotGreaterThan(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareScalarNotGreaterThan(In.V128f64(11), In.V128f64(18)));
        Check.Result(1918, "Sse2.CompareScalarNotGreaterThan(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1919()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareScalarNotGreaterThanOrEqual(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareScalarNotGreaterThanOrEqual(In.V128f64(11), In.V128f64(18)));
        Check.Result(1919, "Sse2.CompareScalarNotGreaterThanOrEqual(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1920()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareScalarOrdered(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareScalarOrdered(In.V128f64(11), In.V128f64(18)));
        Check.Result(1920, "Sse2.CompareScalarOrdered(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1921()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareScalarUnordered(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareScalarUnordered(In.V128f64(11), In.V128f64(18)));
        Check.Result(1921, "Sse2.CompareScalarUnordered(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1922()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareScalarOrderedEqual(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareScalarOrderedEqual(In.V128f64(11), In.V128f64(18)));
        hash = Hash.Add(hash, Sse2.CompareScalarOrderedEqual(In.V128f64(5), In.V128f64(5)));
        Check.Result(1922, "Sse2.CompareScalarOrderedEqual(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1923()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareScalarOrderedNotEqual(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareScalarOrderedNotEqual(In.V128f64(11), In.V128f64(18)));
        hash = Hash.Add(hash, Sse2.CompareScalarOrderedNotEqual(In.V128f64(5), In.V128f64(5)));
        Check.Result(1923, "Sse2.CompareScalarOrderedNotEqual(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1924()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareScalarOrderedLessThan(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareScalarOrderedLessThan(In.V128f64(11), In.V128f64(18)));
        hash = Hash.Add(hash, Sse2.CompareScalarOrderedLessThan(In.V128f64(5), In.V128f64(5)));
        Check.Result(1924, "Sse2.CompareScalarOrderedLessThan(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1925()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareScalarOrderedLessThanOrEqual(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareScalarOrderedLessThanOrEqual(In.V128f64(11), In.V128f64(18)));
        hash = Hash.Add(hash, Sse2.CompareScalarOrderedLessThanOrEqual(In.V128f64(5), In.V128f64(5)));
        Check.Result(1925, "Sse2.CompareScalarOrderedLessThanOrEqual(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1926()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareScalarOrderedGreaterThan(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareScalarOrderedGreaterThan(In.V128f64(11), In.V128f64(18)));
        hash = Hash.Add(hash, Sse2.CompareScalarOrderedGreaterThan(In.V128f64(5), In.V128f64(5)));
        Check.Result(1926, "Sse2.CompareScalarOrderedGreaterThan(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1927()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareScalarOrderedGreaterThanOrEqual(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareScalarOrderedGreaterThanOrEqual(In.V128f64(11), In.V128f64(18)));
        hash = Hash.Add(hash, Sse2.CompareScalarOrderedGreaterThanOrEqual(In.V128f64(5), In.V128f64(5)));
        Check.Result(1927, "Sse2.CompareScalarOrderedGreaterThanOrEqual(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1928()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareScalarUnorderedEqual(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareScalarUnorderedEqual(In.V128f64(11), In.V128f64(18)));
        hash = Hash.Add(hash, Sse2.CompareScalarUnorderedEqual(In.V128f64(5), In.V128f64(5)));
        Check.Result(1928, "Sse2.CompareScalarUnorderedEqual(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1929()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareScalarUnorderedNotEqual(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareScalarUnorderedNotEqual(In.V128f64(11), In.V128f64(18)));
        hash = Hash.Add(hash, Sse2.CompareScalarUnorderedNotEqual(In.V128f64(5), In.V128f64(5)));
        Check.Result(1929, "Sse2.CompareScalarUnorderedNotEqual(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1930()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareScalarUnorderedLessThan(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareScalarUnorderedLessThan(In.V128f64(11), In.V128f64(18)));
        hash = Hash.Add(hash, Sse2.CompareScalarUnorderedLessThan(In.V128f64(5), In.V128f64(5)));
        Check.Result(1930, "Sse2.CompareScalarUnorderedLessThan(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1931()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareScalarUnorderedLessThanOrEqual(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareScalarUnorderedLessThanOrEqual(In.V128f64(11), In.V128f64(18)));
        hash = Hash.Add(hash, Sse2.CompareScalarUnorderedLessThanOrEqual(In.V128f64(5), In.V128f64(5)));
        Check.Result(1931, "Sse2.CompareScalarUnorderedLessThanOrEqual(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1932()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareScalarUnorderedGreaterThan(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareScalarUnorderedGreaterThan(In.V128f64(11), In.V128f64(18)));
        hash = Hash.Add(hash, Sse2.CompareScalarUnorderedGreaterThan(In.V128f64(5), In.V128f64(5)));
        Check.Result(1932, "Sse2.CompareScalarUnorderedGreaterThan(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1933()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareScalarUnorderedGreaterThanOrEqual(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.CompareScalarUnorderedGreaterThanOrEqual(In.V128f64(11), In.V128f64(18)));
        hash = Hash.Add(hash, Sse2.CompareScalarUnorderedGreaterThanOrEqual(In.V128f64(5), In.V128f64(5)));
        Check.Result(1933, "Sse2.CompareScalarUnorderedGreaterThanOrEqual(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1934()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Add(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Sse2.Add(In.V128i8(11), In.V128i8(18)));
        Check.Result(1934, "Sse2.Add(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M1935()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Add(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Sse2.Add(In.V128u8(11), In.V128u8(18)));
        Check.Result(1935, "Sse2.Add(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M1936()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Add(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Sse2.Add(In.V128i16(11), In.V128i16(18)));
        Check.Result(1936, "Sse2.Add(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M1937()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Add(In.V128u16(0), In.V128u16(7)));
        hash = Hash.Add(hash, Sse2.Add(In.V128u16(11), In.V128u16(18)));
        Check.Result(1937, "Sse2.Add(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M1938()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Add(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Sse2.Add(In.V128i32(11), In.V128i32(18)));
        Check.Result(1938, "Sse2.Add(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M1939()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Add(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sse2.Add(In.V128u32(11), In.V128u32(18)));
        Check.Result(1939, "Sse2.Add(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M1940()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Add(In.V128i64(0), In.V128i64(7)));
        hash = Hash.Add(hash, Sse2.Add(In.V128i64(11), In.V128i64(18)));
        Check.Result(1940, "Sse2.Add(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M1941()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Add(In.V128u64(0), In.V128u64(7)));
        hash = Hash.Add(hash, Sse2.Add(In.V128u64(11), In.V128u64(18)));
        Check.Result(1941, "Sse2.Add(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M1942()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Subtract(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Sse2.Subtract(In.V128i8(11), In.V128i8(18)));
        Check.Result(1942, "Sse2.Subtract(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M1943()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Subtract(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Sse2.Subtract(In.V128u8(11), In.V128u8(18)));
        Check.Result(1943, "Sse2.Subtract(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M1944()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Subtract(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Sse2.Subtract(In.V128i16(11), In.V128i16(18)));
        Check.Result(1944, "Sse2.Subtract(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M1945()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Subtract(In.V128u16(0), In.V128u16(7)));
        hash = Hash.Add(hash, Sse2.Subtract(In.V128u16(11), In.V128u16(18)));
        Check.Result(1945, "Sse2.Subtract(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M1946()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Subtract(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Sse2.Subtract(In.V128i32(11), In.V128i32(18)));
        Check.Result(1946, "Sse2.Subtract(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M1947()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Subtract(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sse2.Subtract(In.V128u32(11), In.V128u32(18)));
        Check.Result(1947, "Sse2.Subtract(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M1948()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Subtract(In.V128i64(0), In.V128i64(7)));
        hash = Hash.Add(hash, Sse2.Subtract(In.V128i64(11), In.V128i64(18)));
        Check.Result(1948, "Sse2.Subtract(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M1949()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Subtract(In.V128u64(0), In.V128u64(7)));
        hash = Hash.Add(hash, Sse2.Subtract(In.V128u64(11), In.V128u64(18)));
        Check.Result(1949, "Sse2.Subtract(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M1950()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.AddSaturate(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Sse2.AddSaturate(In.V128i8(11), In.V128i8(18)));
        Check.Result(1950, "Sse2.AddSaturate(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M1951()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.AddSaturate(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Sse2.AddSaturate(In.V128u8(11), In.V128u8(18)));
        Check.Result(1951, "Sse2.AddSaturate(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M1952()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.AddSaturate(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Sse2.AddSaturate(In.V128i16(11), In.V128i16(18)));
        Check.Result(1952, "Sse2.AddSaturate(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M1953()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.AddSaturate(In.V128u16(0), In.V128u16(7)));
        hash = Hash.Add(hash, Sse2.AddSaturate(In.V128u16(11), In.V128u16(18)));
        Check.Result(1953, "Sse2.AddSaturate(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M1954()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.SubtractSaturate(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Sse2.SubtractSaturate(In.V128i8(11), In.V128i8(18)));
        Check.Result(1954, "Sse2.SubtractSaturate(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M1955()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.SubtractSaturate(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Sse2.SubtractSaturate(In.V128u8(11), In.V128u8(18)));
        Check.Result(1955, "Sse2.SubtractSaturate(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M1956()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.SubtractSaturate(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Sse2.SubtractSaturate(In.V128i16(11), In.V128i16(18)));
        Check.Result(1956, "Sse2.SubtractSaturate(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M1957()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.SubtractSaturate(In.V128u16(0), In.V128u16(7)));
        hash = Hash.Add(hash, Sse2.SubtractSaturate(In.V128u16(11), In.V128u16(18)));
        Check.Result(1957, "Sse2.SubtractSaturate(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M1958()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.And(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Sse2.And(In.V128i8(11), In.V128i8(18)));
        Check.Result(1958, "Sse2.And(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M1959()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.And(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Sse2.And(In.V128u8(11), In.V128u8(18)));
        Check.Result(1959, "Sse2.And(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M1960()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.And(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Sse2.And(In.V128i16(11), In.V128i16(18)));
        Check.Result(1960, "Sse2.And(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M1961()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.And(In.V128u16(0), In.V128u16(7)));
        hash = Hash.Add(hash, Sse2.And(In.V128u16(11), In.V128u16(18)));
        Check.Result(1961, "Sse2.And(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M1962()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.And(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Sse2.And(In.V128i32(11), In.V128i32(18)));
        Check.Result(1962, "Sse2.And(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M1963()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.And(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sse2.And(In.V128u32(11), In.V128u32(18)));
        Check.Result(1963, "Sse2.And(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M1964()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.And(In.V128i64(0), In.V128i64(7)));
        hash = Hash.Add(hash, Sse2.And(In.V128i64(11), In.V128i64(18)));
        Check.Result(1964, "Sse2.And(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M1965()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.And(In.V128u64(0), In.V128u64(7)));
        hash = Hash.Add(hash, Sse2.And(In.V128u64(11), In.V128u64(18)));
        Check.Result(1965, "Sse2.And(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M1966()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Or(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Sse2.Or(In.V128i8(11), In.V128i8(18)));
        Check.Result(1966, "Sse2.Or(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M1967()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Or(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Sse2.Or(In.V128u8(11), In.V128u8(18)));
        Check.Result(1967, "Sse2.Or(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M1968()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Or(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Sse2.Or(In.V128i16(11), In.V128i16(18)));
        Check.Result(1968, "Sse2.Or(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M1969()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Or(In.V128u16(0), In.V128u16(7)));
        hash = Hash.Add(hash, Sse2.Or(In.V128u16(11), In.V128u16(18)));
        Check.Result(1969, "Sse2.Or(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M1970()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Or(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Sse2.Or(In.V128i32(11), In.V128i32(18)));
        Check.Result(1970, "Sse2.Or(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M1971()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Or(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sse2.Or(In.V128u32(11), In.V128u32(18)));
        Check.Result(1971, "Sse2.Or(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M1972()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Or(In.V128i64(0), In.V128i64(7)));
        hash = Hash.Add(hash, Sse2.Or(In.V128i64(11), In.V128i64(18)));
        Check.Result(1972, "Sse2.Or(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M1973()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Or(In.V128u64(0), In.V128u64(7)));
        hash = Hash.Add(hash, Sse2.Or(In.V128u64(11), In.V128u64(18)));
        Check.Result(1973, "Sse2.Or(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M1974()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Xor(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Sse2.Xor(In.V128i8(11), In.V128i8(18)));
        Check.Result(1974, "Sse2.Xor(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M1975()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Xor(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Sse2.Xor(In.V128u8(11), In.V128u8(18)));
        Check.Result(1975, "Sse2.Xor(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M1976()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Xor(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Sse2.Xor(In.V128i16(11), In.V128i16(18)));
        Check.Result(1976, "Sse2.Xor(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M1977()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Xor(In.V128u16(0), In.V128u16(7)));
        hash = Hash.Add(hash, Sse2.Xor(In.V128u16(11), In.V128u16(18)));
        Check.Result(1977, "Sse2.Xor(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M1978()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Xor(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Sse2.Xor(In.V128i32(11), In.V128i32(18)));
        Check.Result(1978, "Sse2.Xor(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M1979()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Xor(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sse2.Xor(In.V128u32(11), In.V128u32(18)));
        Check.Result(1979, "Sse2.Xor(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M1980()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Xor(In.V128i64(0), In.V128i64(7)));
        hash = Hash.Add(hash, Sse2.Xor(In.V128i64(11), In.V128i64(18)));
        Check.Result(1980, "Sse2.Xor(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M1981()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Xor(In.V128u64(0), In.V128u64(7)));
        hash = Hash.Add(hash, Sse2.Xor(In.V128u64(11), In.V128u64(18)));
        Check.Result(1981, "Sse2.Xor(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M1982()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.AndNot(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Sse2.AndNot(In.V128i8(11), In.V128i8(18)));
        Check.Result(1982, "Sse2.AndNot(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M1983()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.AndNot(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Sse2.AndNot(In.V128u8(11), In.V128u8(18)));
        Check.Result(1983, "Sse2.AndNot(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M1984()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.AndNot(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Sse2.AndNot(In.V128i16(11), In.V128i16(18)));
        Check.Result(1984, "Sse2.AndNot(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M1985()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.AndNot(In.V128u16(0), In.V128u16(7)));
        hash = Hash.Add(hash, Sse2.AndNot(In.V128u16(11), In.V128u16(18)));
        Check.Result(1985, "Sse2.AndNot(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M1986()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.AndNot(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Sse2.AndNot(In.V128i32(11), In.V128i32(18)));
        Check.Result(1986, "Sse2.AndNot(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M1987()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.AndNot(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sse2.AndNot(In.V128u32(11), In.V128u32(18)));
        Check.Result(1987, "Sse2.AndNot(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M1988()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.AndNot(In.V128i64(0), In.V128i64(7)));
        hash = Hash.Add(hash, Sse2.AndNot(In.V128i64(11), In.V128i64(18)));
        Check.Result(1988, "Sse2.AndNot(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M1989()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.AndNot(In.V128u64(0), In.V128u64(7)));
        hash = Hash.Add(hash, Sse2.AndNot(In.V128u64(11), In.V128u64(18)));
        Check.Result(1989, "Sse2.AndNot(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M1990()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Average(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Sse2.Average(In.V128u8(11), In.V128u8(18)));
        Check.Result(1990, "Sse2.Average(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M1991()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Average(In.V128u16(0), In.V128u16(7)));
        hash = Hash.Add(hash, Sse2.Average(In.V128u16(11), In.V128u16(18)));
        Check.Result(1991, "Sse2.Average(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M1992()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareEqual(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Sse2.CompareEqual(In.V128i8(11), In.V128i8(18)));
        Check.Result(1992, "Sse2.CompareEqual(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M1993()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareEqual(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Sse2.CompareEqual(In.V128u8(11), In.V128u8(18)));
        Check.Result(1993, "Sse2.CompareEqual(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M1994()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareEqual(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Sse2.CompareEqual(In.V128i16(11), In.V128i16(18)));
        Check.Result(1994, "Sse2.CompareEqual(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M1995()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareEqual(In.V128u16(0), In.V128u16(7)));
        hash = Hash.Add(hash, Sse2.CompareEqual(In.V128u16(11), In.V128u16(18)));
        Check.Result(1995, "Sse2.CompareEqual(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M1996()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareEqual(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Sse2.CompareEqual(In.V128i32(11), In.V128i32(18)));
        Check.Result(1996, "Sse2.CompareEqual(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M1997()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareEqual(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sse2.CompareEqual(In.V128u32(11), In.V128u32(18)));
        Check.Result(1997, "Sse2.CompareEqual(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M1998()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareGreaterThan(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Sse2.CompareGreaterThan(In.V128i8(11), In.V128i8(18)));
        Check.Result(1998, "Sse2.CompareGreaterThan(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M1999()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareGreaterThan(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Sse2.CompareGreaterThan(In.V128i16(11), In.V128i16(18)));
        Check.Result(1999, "Sse2.CompareGreaterThan(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2000()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareGreaterThan(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Sse2.CompareGreaterThan(In.V128i32(11), In.V128i32(18)));
        Check.Result(2000, "Sse2.CompareGreaterThan(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M2001()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareLessThan(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Sse2.CompareLessThan(In.V128i8(11), In.V128i8(18)));
        Check.Result(2001, "Sse2.CompareLessThan(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M2002()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareLessThan(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Sse2.CompareLessThan(In.V128i16(11), In.V128i16(18)));
        Check.Result(2002, "Sse2.CompareLessThan(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2003()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.CompareLessThan(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Sse2.CompareLessThan(In.V128i32(11), In.V128i32(18)));
        Check.Result(2003, "Sse2.CompareLessThan(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M2004()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ConvertToInt32(In.V128f64(0)));
        hash = Hash.Add(hash, Sse2.ConvertToInt32(In.V128f64(11)));
        Check.Result(2004, "Sse2.ConvertToInt32(Vector128<double>)", hash);
    }

    private static void M2005()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ConvertToInt32(In.V128i32(0)));
        hash = Hash.Add(hash, Sse2.ConvertToInt32(In.V128i32(11)));
        Check.Result(2005, "Sse2.ConvertToInt32(Vector128<int>)", hash);
    }

    private static void M2006()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ConvertToUInt32(In.V128u32(0)));
        hash = Hash.Add(hash, Sse2.ConvertToUInt32(In.V128u32(11)));
        Check.Result(2006, "Sse2.ConvertToUInt32(Vector128<uint>)", hash);
    }

    private static void M2007()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ConvertToInt32WithTruncation(In.V128f64(0)));
        hash = Hash.Add(hash, Sse2.ConvertToInt32WithTruncation(In.V128f64(11)));
        Check.Result(2007, "Sse2.ConvertToInt32WithTruncation(Vector128<double>)", hash);
    }

    private static void M2008()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ConvertToVector128Int32(In.V128f32(0)));
        hash = Hash.Add(hash, Sse2.ConvertToVector128Int32(In.V128f32(11)));
        Check.Result(2008, "Sse2.ConvertToVector128Int32(Vector128<float>)", hash);
    }

    private static void M2009()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ConvertToVector128Int32(In.V128f64(0)));
        hash = Hash.Add(hash, Sse2.ConvertToVector128Int32(In.V128f64(11)));
        Check.Result(2009, "Sse2.ConvertToVector128Int32(Vector128<double>)", hash);
    }

    private static void M2010()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ConvertToVector128Int32WithTruncation(In.V128f32(0)));
        hash = Hash.Add(hash, Sse2.ConvertToVector128Int32WithTruncation(In.V128f32(11)));
        Check.Result(2010, "Sse2.ConvertToVector128Int32WithTruncation(Vector128<float>)", hash);
    }

    private static void M2011()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ConvertToVector128Int32WithTruncation(In.V128f64(0)));
        hash = Hash.Add(hash, Sse2.ConvertToVector128Int32WithTruncation(In.V128f64(11)));
        Check.Result(2011, "Sse2.ConvertToVector128Int32WithTruncation(Vector128<double>)", hash);
    }

    private static void M2012()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ConvertToVector128Single(In.V128i32(0)));
        hash = Hash.Add(hash, Sse2.ConvertToVector128Single(In.V128i32(11)));
        Check.Result(2012, "Sse2.ConvertToVector128Single(Vector128<int>)", hash);
    }

    private static void M2013()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ConvertToVector128Single(In.V128f64(0)));
        hash = Hash.Add(hash, Sse2.ConvertToVector128Single(In.V128f64(11)));
        Check.Result(2013, "Sse2.ConvertToVector128Single(Vector128<double>)", hash);
    }

    private static void M2014()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ConvertToVector128Double(In.V128i32(0)));
        hash = Hash.Add(hash, Sse2.ConvertToVector128Double(In.V128i32(11)));
        Check.Result(2014, "Sse2.ConvertToVector128Double(Vector128<int>)", hash);
    }

    private static void M2015()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ConvertToVector128Double(In.V128f32(0)));
        hash = Hash.Add(hash, Sse2.ConvertToVector128Double(In.V128f32(11)));
        Check.Result(2015, "Sse2.ConvertToVector128Double(Vector128<float>)", hash);
    }

    private static void M2016()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ConvertScalarToVector128Double(In.V128f64(0), Data.I32[10]));
        hash = Hash.Add(hash, Sse2.ConvertScalarToVector128Double(In.V128f64(11), Data.I32[21]));
        Check.Result(2016, "Sse2.ConvertScalarToVector128Double(Vector128<double>, int)", hash);
    }

    private static void M2017()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ConvertScalarToVector128Double(In.V128f64(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse2.ConvertScalarToVector128Double(In.V128f64(11), In.V128f32(18)));
        Check.Result(2017, "Sse2.ConvertScalarToVector128Double(Vector128<double>, Vector128<float>)", hash);
    }

    private static void M2018()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ConvertScalarToVector128Single(In.V128f32(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.ConvertScalarToVector128Single(In.V128f32(11), In.V128f64(18)));
        Check.Result(2018, "Sse2.ConvertScalarToVector128Single(Vector128<float>, Vector128<double>)", hash);
    }

    private static void M2019()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ConvertScalarToVector128Int32(Data.I32[3]));
        hash = Hash.Add(hash, Sse2.ConvertScalarToVector128Int32(Data.I32[14]));
        Check.Result(2019, "Sse2.ConvertScalarToVector128Int32(int)", hash);
    }

    private static void M2020()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ConvertScalarToVector128UInt32(Data.U32[3]));
        hash = Hash.Add(hash, Sse2.ConvertScalarToVector128UInt32(Data.U32[14]));
        Check.Result(2020, "Sse2.ConvertScalarToVector128UInt32(uint)", hash);
    }

    private static void M2021()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Extract(In.V128u16(0), 7));
        hash = Hash.Add(hash, Sse2.Extract(In.V128u16(11), 1));
        Check.Result(2021, "Sse2.Extract(Vector128<ushort>, byte)", hash);
    }

    private static void M2022()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Insert(In.V128i16(0), Data.I16[10], 7));
        hash = Hash.Add(hash, Sse2.Insert(In.V128i16(11), Data.I16[21], 1));
        Check.Result(2022, "Sse2.Insert(Vector128<short>, short, byte)", hash);
    }

    private static void M2023()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Insert(In.V128u16(0), Data.U16[10], 7));
        hash = Hash.Add(hash, Sse2.Insert(In.V128u16(11), Data.U16[21], 1));
        Check.Result(2023, "Sse2.Insert(Vector128<ushort>, ushort, byte)", hash);
    }

    private static void M2024()
    {
        ulong hash = Hash.Start;
        Sse2.LoadFence();
        hash = Hash.Mix(hash, 1UL);
        Sse2.LoadFence();
        hash = Hash.Mix(hash, 1UL);
        Check.Result(2024, "Sse2.LoadFence()", hash);
    }

    private static void M2025()
    {
        ulong hash = Hash.Start;
        Sse2.MemoryFence();
        hash = Hash.Mix(hash, 1UL);
        Sse2.MemoryFence();
        hash = Hash.Mix(hash, 1UL);
        Check.Result(2025, "Sse2.MemoryFence()", hash);
    }

    private static void M2026()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Max(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Sse2.Max(In.V128u8(11), In.V128u8(18)));
        Check.Result(2026, "Sse2.Max(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M2027()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Max(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Sse2.Max(In.V128i16(11), In.V128i16(18)));
        Check.Result(2027, "Sse2.Max(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2028()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Min(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Sse2.Min(In.V128u8(11), In.V128u8(18)));
        Check.Result(2028, "Sse2.Min(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M2029()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Min(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Sse2.Min(In.V128i16(11), In.V128i16(18)));
        Check.Result(2029, "Sse2.Min(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2030()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.MoveMask(In.V128i8(0)));
        hash = Hash.Add(hash, Sse2.MoveMask(In.V128i8(11)));
        Check.Result(2030, "Sse2.MoveMask(Vector128<sbyte>)", hash);
    }

    private static void M2031()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.MoveMask(In.V128u8(0)));
        hash = Hash.Add(hash, Sse2.MoveMask(In.V128u8(11)));
        Check.Result(2031, "Sse2.MoveMask(Vector128<byte>)", hash);
    }

    private static void M2032()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.MoveMask(In.V128f64(0)));
        hash = Hash.Add(hash, Sse2.MoveMask(In.V128f64(11)));
        Check.Result(2032, "Sse2.MoveMask(Vector128<double>)", hash);
    }

    private static void M2033()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.MoveScalar(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.MoveScalar(In.V128f64(11), In.V128f64(18)));
        Check.Result(2033, "Sse2.MoveScalar(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M2034()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.MoveScalar(In.V128i64(0)));
        hash = Hash.Add(hash, Sse2.MoveScalar(In.V128i64(11)));
        Check.Result(2034, "Sse2.MoveScalar(Vector128<long>)", hash);
    }

    private static void M2035()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.MoveScalar(In.V128u64(0)));
        hash = Hash.Add(hash, Sse2.MoveScalar(In.V128u64(11)));
        Check.Result(2035, "Sse2.MoveScalar(Vector128<ulong>)", hash);
    }

    private static void M2036()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Multiply(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sse2.Multiply(In.V128u32(11), In.V128u32(18)));
        Check.Result(2036, "Sse2.Multiply(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M2037()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.MultiplyHigh(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Sse2.MultiplyHigh(In.V128i16(11), In.V128i16(18)));
        Check.Result(2037, "Sse2.MultiplyHigh(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2038()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.MultiplyHigh(In.V128u16(0), In.V128u16(7)));
        hash = Hash.Add(hash, Sse2.MultiplyHigh(In.V128u16(11), In.V128u16(18)));
        Check.Result(2038, "Sse2.MultiplyHigh(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M2039()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.MultiplyLow(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Sse2.MultiplyLow(In.V128i16(11), In.V128i16(18)));
        Check.Result(2039, "Sse2.MultiplyLow(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2040()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.MultiplyLow(In.V128u16(0), In.V128u16(7)));
        hash = Hash.Add(hash, Sse2.MultiplyLow(In.V128u16(11), In.V128u16(18)));
        Check.Result(2040, "Sse2.MultiplyLow(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M2041()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.MultiplyAddAdjacent(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Sse2.MultiplyAddAdjacent(In.V128i16(11), In.V128i16(18)));
        Check.Result(2041, "Sse2.MultiplyAddAdjacent(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2042()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.PackSignedSaturate(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Sse2.PackSignedSaturate(In.V128i16(11), In.V128i16(18)));
        Check.Result(2042, "Sse2.PackSignedSaturate(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2043()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.PackSignedSaturate(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Sse2.PackSignedSaturate(In.V128i32(11), In.V128i32(18)));
        Check.Result(2043, "Sse2.PackSignedSaturate(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M2044()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.PackUnsignedSaturate(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Sse2.PackUnsignedSaturate(In.V128i16(11), In.V128i16(18)));
        Check.Result(2044, "Sse2.PackUnsignedSaturate(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2045()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical(In.V128i16(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical(In.V128i16(11), (byte)(Data.U8[21] & 31)));
        Check.Result(2045, "Sse2.ShiftLeftLogical(Vector128<short>, byte)", hash);
    }

    private static void M2046()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical(In.V128i16(0), In.Count128i16(0)));
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical(In.V128i16(11), In.Count128i16(1)));
        Check.Result(2046, "Sse2.ShiftLeftLogical(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2047()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical(In.V128u16(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical(In.V128u16(11), (byte)(Data.U8[21] & 31)));
        Check.Result(2047, "Sse2.ShiftLeftLogical(Vector128<ushort>, byte)", hash);
    }

    private static void M2048()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical(In.V128u16(0), In.Count128u16(0)));
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical(In.V128u16(11), In.Count128u16(1)));
        Check.Result(2048, "Sse2.ShiftLeftLogical(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M2049()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical(In.V128i32(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical(In.V128i32(11), (byte)(Data.U8[21] & 31)));
        Check.Result(2049, "Sse2.ShiftLeftLogical(Vector128<int>, byte)", hash);
    }

    private static void M2050()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical(In.V128i32(0), In.Count128i32(0)));
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical(In.V128i32(11), In.Count128i32(1)));
        Check.Result(2050, "Sse2.ShiftLeftLogical(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M2051()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical(In.V128u32(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical(In.V128u32(11), (byte)(Data.U8[21] & 31)));
        Check.Result(2051, "Sse2.ShiftLeftLogical(Vector128<uint>, byte)", hash);
    }

    private static void M2052()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical(In.V128u32(0), In.Count128u32(0)));
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical(In.V128u32(11), In.Count128u32(1)));
        Check.Result(2052, "Sse2.ShiftLeftLogical(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M2053()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical(In.V128i64(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical(In.V128i64(11), (byte)(Data.U8[21] & 31)));
        Check.Result(2053, "Sse2.ShiftLeftLogical(Vector128<long>, byte)", hash);
    }

    private static void M2054()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical(In.V128i64(0), In.Count128i64(0)));
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical(In.V128i64(11), In.Count128i64(1)));
        Check.Result(2054, "Sse2.ShiftLeftLogical(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M2055()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical(In.V128u64(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical(In.V128u64(11), (byte)(Data.U8[21] & 31)));
        Check.Result(2055, "Sse2.ShiftLeftLogical(Vector128<ulong>, byte)", hash);
    }

    private static void M2056()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical(In.V128u64(0), In.Count128u64(0)));
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical(In.V128u64(11), In.Count128u64(1)));
        Check.Result(2056, "Sse2.ShiftLeftLogical(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M2057()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftRightLogical(In.V128i16(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Sse2.ShiftRightLogical(In.V128i16(11), (byte)(Data.U8[21] & 31)));
        Check.Result(2057, "Sse2.ShiftRightLogical(Vector128<short>, byte)", hash);
    }

    private static void M2058()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftRightLogical(In.V128i16(0), In.Count128i16(0)));
        hash = Hash.Add(hash, Sse2.ShiftRightLogical(In.V128i16(11), In.Count128i16(1)));
        Check.Result(2058, "Sse2.ShiftRightLogical(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2059()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftRightLogical(In.V128u16(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Sse2.ShiftRightLogical(In.V128u16(11), (byte)(Data.U8[21] & 31)));
        Check.Result(2059, "Sse2.ShiftRightLogical(Vector128<ushort>, byte)", hash);
    }

    private static void M2060()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftRightLogical(In.V128u16(0), In.Count128u16(0)));
        hash = Hash.Add(hash, Sse2.ShiftRightLogical(In.V128u16(11), In.Count128u16(1)));
        Check.Result(2060, "Sse2.ShiftRightLogical(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M2061()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftRightLogical(In.V128i32(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Sse2.ShiftRightLogical(In.V128i32(11), (byte)(Data.U8[21] & 31)));
        Check.Result(2061, "Sse2.ShiftRightLogical(Vector128<int>, byte)", hash);
    }

    private static void M2062()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftRightLogical(In.V128i32(0), In.Count128i32(0)));
        hash = Hash.Add(hash, Sse2.ShiftRightLogical(In.V128i32(11), In.Count128i32(1)));
        Check.Result(2062, "Sse2.ShiftRightLogical(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M2063()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftRightLogical(In.V128u32(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Sse2.ShiftRightLogical(In.V128u32(11), (byte)(Data.U8[21] & 31)));
        Check.Result(2063, "Sse2.ShiftRightLogical(Vector128<uint>, byte)", hash);
    }

    private static void M2064()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftRightLogical(In.V128u32(0), In.Count128u32(0)));
        hash = Hash.Add(hash, Sse2.ShiftRightLogical(In.V128u32(11), In.Count128u32(1)));
        Check.Result(2064, "Sse2.ShiftRightLogical(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M2065()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftRightLogical(In.V128i64(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Sse2.ShiftRightLogical(In.V128i64(11), (byte)(Data.U8[21] & 31)));
        Check.Result(2065, "Sse2.ShiftRightLogical(Vector128<long>, byte)", hash);
    }

    private static void M2066()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftRightLogical(In.V128i64(0), In.Count128i64(0)));
        hash = Hash.Add(hash, Sse2.ShiftRightLogical(In.V128i64(11), In.Count128i64(1)));
        Check.Result(2066, "Sse2.ShiftRightLogical(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M2067()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftRightLogical(In.V128u64(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Sse2.ShiftRightLogical(In.V128u64(11), (byte)(Data.U8[21] & 31)));
        Check.Result(2067, "Sse2.ShiftRightLogical(Vector128<ulong>, byte)", hash);
    }

    private static void M2068()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftRightLogical(In.V128u64(0), In.Count128u64(0)));
        hash = Hash.Add(hash, Sse2.ShiftRightLogical(In.V128u64(11), In.Count128u64(1)));
        Check.Result(2068, "Sse2.ShiftRightLogical(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M2069()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftRightArithmetic(In.V128i16(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Sse2.ShiftRightArithmetic(In.V128i16(11), (byte)(Data.U8[21] & 31)));
        Check.Result(2069, "Sse2.ShiftRightArithmetic(Vector128<short>, byte)", hash);
    }

    private static void M2070()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftRightArithmetic(In.V128i16(0), In.Count128i16(0)));
        hash = Hash.Add(hash, Sse2.ShiftRightArithmetic(In.V128i16(11), In.Count128i16(1)));
        Check.Result(2070, "Sse2.ShiftRightArithmetic(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2071()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftRightArithmetic(In.V128i32(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Sse2.ShiftRightArithmetic(In.V128i32(11), (byte)(Data.U8[21] & 31)));
        Check.Result(2071, "Sse2.ShiftRightArithmetic(Vector128<int>, byte)", hash);
    }

    private static void M2072()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftRightArithmetic(In.V128i32(0), In.Count128i32(0)));
        hash = Hash.Add(hash, Sse2.ShiftRightArithmetic(In.V128i32(11), In.Count128i32(1)));
        Check.Result(2072, "Sse2.ShiftRightArithmetic(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M2073()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical128BitLane(In.V128i8(0), 3));
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical128BitLane(In.V128i8(11), 5));
        Check.Result(2073, "Sse2.ShiftLeftLogical128BitLane(Vector128<sbyte>, byte)", hash);
    }

    private static void M2074()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical128BitLane(In.V128u8(0), 3));
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical128BitLane(In.V128u8(11), 5));
        Check.Result(2074, "Sse2.ShiftLeftLogical128BitLane(Vector128<byte>, byte)", hash);
    }

    private static void M2075()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical128BitLane(In.V128i16(0), 3));
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical128BitLane(In.V128i16(11), 5));
        Check.Result(2075, "Sse2.ShiftLeftLogical128BitLane(Vector128<short>, byte)", hash);
    }

    private static void M2076()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical128BitLane(In.V128u16(0), 3));
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical128BitLane(In.V128u16(11), 5));
        Check.Result(2076, "Sse2.ShiftLeftLogical128BitLane(Vector128<ushort>, byte)", hash);
    }

    private static void M2077()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical128BitLane(In.V128i32(0), 3));
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical128BitLane(In.V128i32(11), 5));
        Check.Result(2077, "Sse2.ShiftLeftLogical128BitLane(Vector128<int>, byte)", hash);
    }

    private static void M2078()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical128BitLane(In.V128u32(0), 3));
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical128BitLane(In.V128u32(11), 5));
        Check.Result(2078, "Sse2.ShiftLeftLogical128BitLane(Vector128<uint>, byte)", hash);
    }

    private static void M2079()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical128BitLane(In.V128i64(0), 3));
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical128BitLane(In.V128i64(11), 5));
        Check.Result(2079, "Sse2.ShiftLeftLogical128BitLane(Vector128<long>, byte)", hash);
    }

    private static void M2080()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical128BitLane(In.V128u64(0), 3));
        hash = Hash.Add(hash, Sse2.ShiftLeftLogical128BitLane(In.V128u64(11), 5));
        Check.Result(2080, "Sse2.ShiftLeftLogical128BitLane(Vector128<ulong>, byte)", hash);
    }

    private static void M2081()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftRightLogical128BitLane(In.V128i8(0), 3));
        hash = Hash.Add(hash, Sse2.ShiftRightLogical128BitLane(In.V128i8(11), 5));
        Check.Result(2081, "Sse2.ShiftRightLogical128BitLane(Vector128<sbyte>, byte)", hash);
    }

    private static void M2082()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftRightLogical128BitLane(In.V128u8(0), 3));
        hash = Hash.Add(hash, Sse2.ShiftRightLogical128BitLane(In.V128u8(11), 5));
        Check.Result(2082, "Sse2.ShiftRightLogical128BitLane(Vector128<byte>, byte)", hash);
    }

    private static void M2083()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftRightLogical128BitLane(In.V128i16(0), 3));
        hash = Hash.Add(hash, Sse2.ShiftRightLogical128BitLane(In.V128i16(11), 5));
        Check.Result(2083, "Sse2.ShiftRightLogical128BitLane(Vector128<short>, byte)", hash);
    }

    private static void M2084()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftRightLogical128BitLane(In.V128u16(0), 3));
        hash = Hash.Add(hash, Sse2.ShiftRightLogical128BitLane(In.V128u16(11), 5));
        Check.Result(2084, "Sse2.ShiftRightLogical128BitLane(Vector128<ushort>, byte)", hash);
    }

    private static void M2085()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftRightLogical128BitLane(In.V128i32(0), 3));
        hash = Hash.Add(hash, Sse2.ShiftRightLogical128BitLane(In.V128i32(11), 5));
        Check.Result(2085, "Sse2.ShiftRightLogical128BitLane(Vector128<int>, byte)", hash);
    }

    private static void M2086()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftRightLogical128BitLane(In.V128u32(0), 3));
        hash = Hash.Add(hash, Sse2.ShiftRightLogical128BitLane(In.V128u32(11), 5));
        Check.Result(2086, "Sse2.ShiftRightLogical128BitLane(Vector128<uint>, byte)", hash);
    }

    private static void M2087()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftRightLogical128BitLane(In.V128i64(0), 3));
        hash = Hash.Add(hash, Sse2.ShiftRightLogical128BitLane(In.V128i64(11), 5));
        Check.Result(2087, "Sse2.ShiftRightLogical128BitLane(Vector128<long>, byte)", hash);
    }

    private static void M2088()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShiftRightLogical128BitLane(In.V128u64(0), 3));
        hash = Hash.Add(hash, Sse2.ShiftRightLogical128BitLane(In.V128u64(11), 5));
        Check.Result(2088, "Sse2.ShiftRightLogical128BitLane(Vector128<ulong>, byte)", hash);
    }

    private static void M2089()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Shuffle(In.V128i32(0), 178));
        hash = Hash.Add(hash, Sse2.Shuffle(In.V128i32(11), 79));
        Check.Result(2089, "Sse2.Shuffle(Vector128<int>, byte)", hash);
    }

    private static void M2090()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Shuffle(In.V128u32(0), 178));
        hash = Hash.Add(hash, Sse2.Shuffle(In.V128u32(11), 79));
        Check.Result(2090, "Sse2.Shuffle(Vector128<uint>, byte)", hash);
    }

    private static void M2091()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.Shuffle(In.V128f64(0), In.V128f64(7), 3));
        hash = Hash.Add(hash, Sse2.Shuffle(In.V128f64(11), In.V128f64(18), 1));
        Check.Result(2091, "Sse2.Shuffle(Vector128<double>, Vector128<double>, byte)", hash);
    }

    private static void M2092()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShuffleHigh(In.V128i16(0), 178));
        hash = Hash.Add(hash, Sse2.ShuffleHigh(In.V128i16(11), 79));
        Check.Result(2092, "Sse2.ShuffleHigh(Vector128<short>, byte)", hash);
    }

    private static void M2093()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShuffleHigh(In.V128u16(0), 178));
        hash = Hash.Add(hash, Sse2.ShuffleHigh(In.V128u16(11), 79));
        Check.Result(2093, "Sse2.ShuffleHigh(Vector128<ushort>, byte)", hash);
    }

    private static void M2094()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShuffleLow(In.V128i16(0), 178));
        hash = Hash.Add(hash, Sse2.ShuffleLow(In.V128i16(11), 79));
        Check.Result(2094, "Sse2.ShuffleLow(Vector128<short>, byte)", hash);
    }

    private static void M2095()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.ShuffleLow(In.V128u16(0), 178));
        hash = Hash.Add(hash, Sse2.ShuffleLow(In.V128u16(11), 79));
        Check.Result(2095, "Sse2.ShuffleLow(Vector128<ushort>, byte)", hash);
    }

    private static void M2096()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.SumAbsoluteDifferences(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Sse2.SumAbsoluteDifferences(In.V128u8(11), In.V128u8(18)));
        Check.Result(2096, "Sse2.SumAbsoluteDifferences(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M2097()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.UnpackHigh(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Sse2.UnpackHigh(In.V128i8(11), In.V128i8(18)));
        Check.Result(2097, "Sse2.UnpackHigh(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M2098()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.UnpackHigh(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Sse2.UnpackHigh(In.V128u8(11), In.V128u8(18)));
        Check.Result(2098, "Sse2.UnpackHigh(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M2099()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.UnpackHigh(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Sse2.UnpackHigh(In.V128i16(11), In.V128i16(18)));
        Check.Result(2099, "Sse2.UnpackHigh(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2100()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.UnpackHigh(In.V128u16(0), In.V128u16(7)));
        hash = Hash.Add(hash, Sse2.UnpackHigh(In.V128u16(11), In.V128u16(18)));
        Check.Result(2100, "Sse2.UnpackHigh(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M2101()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.UnpackHigh(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Sse2.UnpackHigh(In.V128i32(11), In.V128i32(18)));
        Check.Result(2101, "Sse2.UnpackHigh(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M2102()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.UnpackHigh(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sse2.UnpackHigh(In.V128u32(11), In.V128u32(18)));
        Check.Result(2102, "Sse2.UnpackHigh(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M2103()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.UnpackHigh(In.V128i64(0), In.V128i64(7)));
        hash = Hash.Add(hash, Sse2.UnpackHigh(In.V128i64(11), In.V128i64(18)));
        Check.Result(2103, "Sse2.UnpackHigh(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M2104()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.UnpackHigh(In.V128u64(0), In.V128u64(7)));
        hash = Hash.Add(hash, Sse2.UnpackHigh(In.V128u64(11), In.V128u64(18)));
        Check.Result(2104, "Sse2.UnpackHigh(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M2105()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.UnpackHigh(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.UnpackHigh(In.V128f64(11), In.V128f64(18)));
        Check.Result(2105, "Sse2.UnpackHigh(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M2106()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.UnpackLow(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Sse2.UnpackLow(In.V128i8(11), In.V128i8(18)));
        Check.Result(2106, "Sse2.UnpackLow(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M2107()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.UnpackLow(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Sse2.UnpackLow(In.V128u8(11), In.V128u8(18)));
        Check.Result(2107, "Sse2.UnpackLow(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M2108()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.UnpackLow(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Sse2.UnpackLow(In.V128i16(11), In.V128i16(18)));
        Check.Result(2108, "Sse2.UnpackLow(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2109()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.UnpackLow(In.V128u16(0), In.V128u16(7)));
        hash = Hash.Add(hash, Sse2.UnpackLow(In.V128u16(11), In.V128u16(18)));
        Check.Result(2109, "Sse2.UnpackLow(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M2110()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.UnpackLow(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Sse2.UnpackLow(In.V128i32(11), In.V128i32(18)));
        Check.Result(2110, "Sse2.UnpackLow(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M2111()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.UnpackLow(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sse2.UnpackLow(In.V128u32(11), In.V128u32(18)));
        Check.Result(2111, "Sse2.UnpackLow(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M2112()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.UnpackLow(In.V128i64(0), In.V128i64(7)));
        hash = Hash.Add(hash, Sse2.UnpackLow(In.V128i64(11), In.V128i64(18)));
        Check.Result(2112, "Sse2.UnpackLow(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M2113()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.UnpackLow(In.V128u64(0), In.V128u64(7)));
        hash = Hash.Add(hash, Sse2.UnpackLow(In.V128u64(11), In.V128u64(18)));
        Check.Result(2113, "Sse2.UnpackLow(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M2114()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.UnpackLow(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse2.UnpackLow(In.V128f64(11), In.V128f64(18)));
        Check.Result(2114, "Sse2.UnpackLow(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M2115()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.SqrtScalar(In.V128f64(0)));
        hash = Hash.Add(hash, Sse2.SqrtScalar(In.V128f64(11)));
        Check.Result(2115, "Sse2.SqrtScalar(Vector128<double>)", hash);
    }

    private static void M2116()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.X64.ConvertToInt64(In.V128f64(0)));
        hash = Hash.Add(hash, Sse2.X64.ConvertToInt64(In.V128f64(11)));
        Check.Result(2116, "Sse2.X64.ConvertToInt64(Vector128<double>)", hash);
    }

    private static void M2117()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.X64.ConvertToInt64(In.V128i64(0)));
        hash = Hash.Add(hash, Sse2.X64.ConvertToInt64(In.V128i64(11)));
        Check.Result(2117, "Sse2.X64.ConvertToInt64(Vector128<long>)", hash);
    }

    private static void M2118()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.X64.ConvertToUInt64(In.V128u64(0)));
        hash = Hash.Add(hash, Sse2.X64.ConvertToUInt64(In.V128u64(11)));
        Check.Result(2118, "Sse2.X64.ConvertToUInt64(Vector128<ulong>)", hash);
    }

    private static void M2119()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.X64.ConvertToInt64WithTruncation(In.V128f64(0)));
        hash = Hash.Add(hash, Sse2.X64.ConvertToInt64WithTruncation(In.V128f64(11)));
        Check.Result(2119, "Sse2.X64.ConvertToInt64WithTruncation(Vector128<double>)", hash);
    }

    private static void M2120()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.X64.ConvertScalarToVector128Double(In.V128f64(0), Data.I64[10]));
        hash = Hash.Add(hash, Sse2.X64.ConvertScalarToVector128Double(In.V128f64(11), Data.I64[21]));
        Check.Result(2120, "Sse2.X64.ConvertScalarToVector128Double(Vector128<double>, long)", hash);
    }

    private static void M2121()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.X64.ConvertScalarToVector128Int64(Data.I64[3]));
        hash = Hash.Add(hash, Sse2.X64.ConvertScalarToVector128Int64(Data.I64[14]));
        Check.Result(2121, "Sse2.X64.ConvertScalarToVector128Int64(long)", hash);
    }

    private static void M2122()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse2.X64.ConvertScalarToVector128UInt64(Data.U64[3]));
        hash = Hash.Add(hash, Sse2.X64.ConvertScalarToVector128UInt64(Data.U64[14]));
        Check.Result(2122, "Sse2.X64.ConvertScalarToVector128UInt64(ulong)", hash);
    }
}

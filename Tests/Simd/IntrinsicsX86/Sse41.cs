// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class Sse41Tests
{
    public static void Run()
    {
        Check.Begin("Sse41", Sse41.IsSupported);
        if (Sse41.IsSupported)
        {
            M2132();
            M2133();
            M2134();
            M2135();
            M2136();
            M2137();
            M2138();
            M2139();
            M2140();
            M2141();
            M2142();
            M2143();
            M2144();
            M2145();
            M2146();
            M2147();
            M2148();
            M2149();
            M2150();
            M2151();
            M2152();
            M2153();
            M2154();
            M2155();
            M2156();
            M2157();
            M2158();
            M2159();
            M2160();
            M2161();
            M2162();
            M2163();
            M2164();
            M2165();
            M2166();
            M2167();
            M2168();
            M2169();
            M2170();
            M2171();
            M2172();
            M2173();
            M2174();
            M2175();
            M2176();
            M2177();
            M2178();
            M2179();
            M2180();
            M2181();
            M2182();
            M2183();
            M2184();
            M2185();
            M2186();
            M2187();
            M2188();
            M2189();
            M2190();
            M2191();
            M2192();
            M2193();
            M2194();
            M2195();
            M2196();
            M2197();
            M2198();
            M2199();
            M2200();
            M2201();
            M2202();
            M2203();
            M2204();
            M2205();
            M2206();
            M2207();
            M2208();
            M2209();
            M2210();
            M2211();
            M2212();
            M2213();
            M2214();
            M2215();
            M2216();
            M2217();
            M2218();
            M2219();
            M2220();
            M2221();
            M2222();
            M2223();
            M2224();
            M2225();
            M2226();
            M2227();
            M2228();
            M2229();
            M2230();
            M2231();
            M2232();
            M2233();
            M2234();
            M2235();
            M2236();
            M2237();
            M2238();
            M2239();
            M2240();
            M2241();
            M2242();
            M2243();
            M2244();
            M2245();
            M2246();
            M2247();
            M2248();
            M2249();
            M2250();
        }
        Check.End(119);
        Check.Begin("Sse41.X64", Sse41.X64.IsSupported);
        if (Sse41.X64.IsSupported)
        {
            M2251();
            M2252();
            M2253();
            M2254();
        }
        Check.End(4);
    }

    private static void M2132()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.Blend(In.V128i16(0), In.V128i16(7), 179));
        hash = Hash.Add(hash, Sse41.Blend(In.V128i16(11), In.V128i16(18), 80));
        Check.Result(2132, "Sse41.Blend(Vector128<short>, Vector128<short>, byte)", hash);
    }

    private static void M2133()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.Blend(In.V128u16(0), In.V128u16(7), 179));
        hash = Hash.Add(hash, Sse41.Blend(In.V128u16(11), In.V128u16(18), 80));
        Check.Result(2133, "Sse41.Blend(Vector128<ushort>, Vector128<ushort>, byte)", hash);
    }

    private static void M2134()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.Blend(In.V128f32(0), In.V128f32(7), 10));
        hash = Hash.Add(hash, Sse41.Blend(In.V128f32(11), In.V128f32(18), 1));
        Check.Result(2134, "Sse41.Blend(Vector128<float>, Vector128<float>, byte)", hash);
    }

    private static void M2135()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.Blend(In.V128f64(0), In.V128f64(7), 3));
        hash = Hash.Add(hash, Sse41.Blend(In.V128f64(11), In.V128f64(18), 1));
        Check.Result(2135, "Sse41.Blend(Vector128<double>, Vector128<double>, byte)", hash);
    }

    private static void M2136()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.BlendVariable(In.V128f32(0), In.V128f32(7), In.V128f32(14)));
        hash = Hash.Add(hash, Sse41.BlendVariable(In.V128f32(11), In.V128f32(18), In.V128f32(25)));
        Check.Result(2136, "Sse41.BlendVariable(Vector128<float>, Vector128<float>, Vector128<float>)", hash);
    }

    private static void M2137()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.BlendVariable(In.V128f64(0), In.V128f64(7), In.V128f64(14)));
        hash = Hash.Add(hash, Sse41.BlendVariable(In.V128f64(11), In.V128f64(18), In.V128f64(25)));
        Check.Result(2137, "Sse41.BlendVariable(Vector128<double>, Vector128<double>, Vector128<double>)", hash);
    }

    private static void M2138()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.BlendVariable(In.V128i8(0), In.V128i8(7), In.V128i8(14)));
        hash = Hash.Add(hash, Sse41.BlendVariable(In.V128i8(11), In.V128i8(18), In.V128i8(25)));
        Check.Result(2138, "Sse41.BlendVariable(Vector128<sbyte>, Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M2139()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.BlendVariable(In.V128u8(0), In.V128u8(7), In.V128u8(14)));
        hash = Hash.Add(hash, Sse41.BlendVariable(In.V128u8(11), In.V128u8(18), In.V128u8(25)));
        Check.Result(2139, "Sse41.BlendVariable(Vector128<byte>, Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M2140()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.BlendVariable(In.V128i16(0), In.V128i16(7), In.V128i16(14)));
        hash = Hash.Add(hash, Sse41.BlendVariable(In.V128i16(11), In.V128i16(18), In.V128i16(25)));
        Check.Result(2140, "Sse41.BlendVariable(Vector128<short>, Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2141()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.BlendVariable(In.V128u16(0), In.V128u16(7), In.V128u16(14)));
        hash = Hash.Add(hash, Sse41.BlendVariable(In.V128u16(11), In.V128u16(18), In.V128u16(25)));
        Check.Result(2141, "Sse41.BlendVariable(Vector128<ushort>, Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M2142()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.BlendVariable(In.V128i32(0), In.V128i32(7), In.V128i32(14)));
        hash = Hash.Add(hash, Sse41.BlendVariable(In.V128i32(11), In.V128i32(18), In.V128i32(25)));
        Check.Result(2142, "Sse41.BlendVariable(Vector128<int>, Vector128<int>, Vector128<int>)", hash);
    }

    private static void M2143()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.BlendVariable(In.V128u32(0), In.V128u32(7), In.V128u32(14)));
        hash = Hash.Add(hash, Sse41.BlendVariable(In.V128u32(11), In.V128u32(18), In.V128u32(25)));
        Check.Result(2143, "Sse41.BlendVariable(Vector128<uint>, Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M2144()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.BlendVariable(In.V128i64(0), In.V128i64(7), In.V128i64(14)));
        hash = Hash.Add(hash, Sse41.BlendVariable(In.V128i64(11), In.V128i64(18), In.V128i64(25)));
        Check.Result(2144, "Sse41.BlendVariable(Vector128<long>, Vector128<long>, Vector128<long>)", hash);
    }

    private static void M2145()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.BlendVariable(In.V128u64(0), In.V128u64(7), In.V128u64(14)));
        hash = Hash.Add(hash, Sse41.BlendVariable(In.V128u64(11), In.V128u64(18), In.V128u64(25)));
        Check.Result(2145, "Sse41.BlendVariable(Vector128<ulong>, Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M2146()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.Ceiling(In.V128f32(0)));
        hash = Hash.Add(hash, Sse41.Ceiling(In.V128f32(11)));
        Check.Result(2146, "Sse41.Ceiling(Vector128<float>)", hash);
    }

    private static void M2147()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.Ceiling(In.V128f64(0)));
        hash = Hash.Add(hash, Sse41.Ceiling(In.V128f64(11)));
        Check.Result(2147, "Sse41.Ceiling(Vector128<double>)", hash);
    }

    private static void M2148()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.CeilingScalar(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse41.CeilingScalar(In.V128f32(11), In.V128f32(18)));
        Check.Result(2148, "Sse41.CeilingScalar(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M2149()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.CeilingScalar(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse41.CeilingScalar(In.V128f64(11), In.V128f64(18)));
        Check.Result(2149, "Sse41.CeilingScalar(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M2150()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.Floor(In.V128f32(0)));
        hash = Hash.Add(hash, Sse41.Floor(In.V128f32(11)));
        Check.Result(2150, "Sse41.Floor(Vector128<float>)", hash);
    }

    private static void M2151()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.Floor(In.V128f64(0)));
        hash = Hash.Add(hash, Sse41.Floor(In.V128f64(11)));
        Check.Result(2151, "Sse41.Floor(Vector128<double>)", hash);
    }

    private static void M2152()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.FloorScalar(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse41.FloorScalar(In.V128f32(11), In.V128f32(18)));
        Check.Result(2152, "Sse41.FloorScalar(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M2153()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.FloorScalar(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse41.FloorScalar(In.V128f64(11), In.V128f64(18)));
        Check.Result(2153, "Sse41.FloorScalar(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M2154()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.CompareEqual(In.V128i64(0), In.V128i64(7)));
        hash = Hash.Add(hash, Sse41.CompareEqual(In.V128i64(11), In.V128i64(18)));
        Check.Result(2154, "Sse41.CompareEqual(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M2155()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.CompareEqual(In.V128u64(0), In.V128u64(7)));
        hash = Hash.Add(hash, Sse41.CompareEqual(In.V128u64(11), In.V128u64(18)));
        Check.Result(2155, "Sse41.CompareEqual(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M2156()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.ConvertToVector128Int16(In.V128i8(0)));
        hash = Hash.Add(hash, Sse41.ConvertToVector128Int16(In.V128i8(11)));
        Check.Result(2156, "Sse41.ConvertToVector128Int16(Vector128<sbyte>)", hash);
    }

    private static void M2157()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.ConvertToVector128Int16(In.V128u8(0)));
        hash = Hash.Add(hash, Sse41.ConvertToVector128Int16(In.V128u8(11)));
        Check.Result(2157, "Sse41.ConvertToVector128Int16(Vector128<byte>)", hash);
    }

    private static void M2158()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.ConvertToVector128Int32(In.V128i8(0)));
        hash = Hash.Add(hash, Sse41.ConvertToVector128Int32(In.V128i8(11)));
        Check.Result(2158, "Sse41.ConvertToVector128Int32(Vector128<sbyte>)", hash);
    }

    private static void M2159()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.ConvertToVector128Int32(In.V128u8(0)));
        hash = Hash.Add(hash, Sse41.ConvertToVector128Int32(In.V128u8(11)));
        Check.Result(2159, "Sse41.ConvertToVector128Int32(Vector128<byte>)", hash);
    }

    private static void M2160()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.ConvertToVector128Int32(In.V128i16(0)));
        hash = Hash.Add(hash, Sse41.ConvertToVector128Int32(In.V128i16(11)));
        Check.Result(2160, "Sse41.ConvertToVector128Int32(Vector128<short>)", hash);
    }

    private static void M2161()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.ConvertToVector128Int32(In.V128u16(0)));
        hash = Hash.Add(hash, Sse41.ConvertToVector128Int32(In.V128u16(11)));
        Check.Result(2161, "Sse41.ConvertToVector128Int32(Vector128<ushort>)", hash);
    }

    private static void M2162()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.ConvertToVector128Int64(In.V128i8(0)));
        hash = Hash.Add(hash, Sse41.ConvertToVector128Int64(In.V128i8(11)));
        Check.Result(2162, "Sse41.ConvertToVector128Int64(Vector128<sbyte>)", hash);
    }

    private static void M2163()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.ConvertToVector128Int64(In.V128u8(0)));
        hash = Hash.Add(hash, Sse41.ConvertToVector128Int64(In.V128u8(11)));
        Check.Result(2163, "Sse41.ConvertToVector128Int64(Vector128<byte>)", hash);
    }

    private static void M2164()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.ConvertToVector128Int64(In.V128i16(0)));
        hash = Hash.Add(hash, Sse41.ConvertToVector128Int64(In.V128i16(11)));
        Check.Result(2164, "Sse41.ConvertToVector128Int64(Vector128<short>)", hash);
    }

    private static void M2165()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.ConvertToVector128Int64(In.V128u16(0)));
        hash = Hash.Add(hash, Sse41.ConvertToVector128Int64(In.V128u16(11)));
        Check.Result(2165, "Sse41.ConvertToVector128Int64(Vector128<ushort>)", hash);
    }

    private static void M2166()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.ConvertToVector128Int64(In.V128i32(0)));
        hash = Hash.Add(hash, Sse41.ConvertToVector128Int64(In.V128i32(11)));
        Check.Result(2166, "Sse41.ConvertToVector128Int64(Vector128<int>)", hash);
    }

    private static void M2167()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.ConvertToVector128Int64(In.V128u32(0)));
        hash = Hash.Add(hash, Sse41.ConvertToVector128Int64(In.V128u32(11)));
        Check.Result(2167, "Sse41.ConvertToVector128Int64(Vector128<uint>)", hash);
    }

    private static void M2168()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.DotProduct(In.V128f32(0), In.V128f32(7), 179));
        hash = Hash.Add(hash, Sse41.DotProduct(In.V128f32(11), In.V128f32(18), 80));
        Check.Result(2168, "Sse41.DotProduct(Vector128<float>, Vector128<float>, byte)", hash);
    }

    private static void M2169()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.DotProduct(In.V128f64(0), In.V128f64(7), 179));
        hash = Hash.Add(hash, Sse41.DotProduct(In.V128f64(11), In.V128f64(18), 80));
        Check.Result(2169, "Sse41.DotProduct(Vector128<double>, Vector128<double>, byte)", hash);
    }

    private static void M2170()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.Extract(In.V128u8(0), 10));
        hash = Hash.Add(hash, Sse41.Extract(In.V128u8(11), 1));
        Check.Result(2170, "Sse41.Extract(Vector128<byte>, byte)", hash);
    }

    private static void M2171()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.Extract(In.V128i32(0), 3));
        hash = Hash.Add(hash, Sse41.Extract(In.V128i32(11), 1));
        Check.Result(2171, "Sse41.Extract(Vector128<int>, byte)", hash);
    }

    private static void M2172()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.Extract(In.V128u32(0), 3));
        hash = Hash.Add(hash, Sse41.Extract(In.V128u32(11), 1));
        Check.Result(2172, "Sse41.Extract(Vector128<uint>, byte)", hash);
    }

    private static void M2173()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.Insert(In.V128i8(0), Data.I8[10], 10));
        hash = Hash.Add(hash, Sse41.Insert(In.V128i8(11), Data.I8[21], 1));
        Check.Result(2173, "Sse41.Insert(Vector128<sbyte>, sbyte, byte)", hash);
    }

    private static void M2174()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.Insert(In.V128u8(0), Data.U8[10], 10));
        hash = Hash.Add(hash, Sse41.Insert(In.V128u8(11), Data.U8[21], 1));
        Check.Result(2174, "Sse41.Insert(Vector128<byte>, byte, byte)", hash);
    }

    private static void M2175()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.Insert(In.V128i32(0), Data.I32[10], 3));
        hash = Hash.Add(hash, Sse41.Insert(In.V128i32(11), Data.I32[21], 1));
        Check.Result(2175, "Sse41.Insert(Vector128<int>, int, byte)", hash);
    }

    private static void M2176()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.Insert(In.V128u32(0), Data.U32[10], 3));
        hash = Hash.Add(hash, Sse41.Insert(In.V128u32(11), Data.U32[21], 1));
        Check.Result(2176, "Sse41.Insert(Vector128<uint>, uint, byte)", hash);
    }

    private static void M2177()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.Insert(In.V128f32(0), In.V128f32(7), 179));
        hash = Hash.Add(hash, Sse41.Insert(In.V128f32(11), In.V128f32(18), 80));
        Check.Result(2177, "Sse41.Insert(Vector128<float>, Vector128<float>, byte)", hash);
    }

    private static void M2178()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.Max(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Sse41.Max(In.V128i8(11), In.V128i8(18)));
        Check.Result(2178, "Sse41.Max(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M2179()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.Max(In.V128u16(0), In.V128u16(7)));
        hash = Hash.Add(hash, Sse41.Max(In.V128u16(11), In.V128u16(18)));
        Check.Result(2179, "Sse41.Max(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M2180()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.Max(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Sse41.Max(In.V128i32(11), In.V128i32(18)));
        Check.Result(2180, "Sse41.Max(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M2181()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.Max(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sse41.Max(In.V128u32(11), In.V128u32(18)));
        Check.Result(2181, "Sse41.Max(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M2182()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.Min(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Sse41.Min(In.V128i8(11), In.V128i8(18)));
        Check.Result(2182, "Sse41.Min(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M2183()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.Min(In.V128u16(0), In.V128u16(7)));
        hash = Hash.Add(hash, Sse41.Min(In.V128u16(11), In.V128u16(18)));
        Check.Result(2183, "Sse41.Min(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M2184()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.Min(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Sse41.Min(In.V128i32(11), In.V128i32(18)));
        Check.Result(2184, "Sse41.Min(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M2185()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.Min(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sse41.Min(In.V128u32(11), In.V128u32(18)));
        Check.Result(2185, "Sse41.Min(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M2186()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.MinHorizontal(In.V128u16(0)));
        hash = Hash.Add(hash, Sse41.MinHorizontal(In.V128u16(11)));
        Check.Result(2186, "Sse41.MinHorizontal(Vector128<ushort>)", hash);
    }

    private static void M2187()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.MultipleSumAbsoluteDifferences(In.V128u8(0), In.V128u8(7), 179));
        hash = Hash.Add(hash, Sse41.MultipleSumAbsoluteDifferences(In.V128u8(11), In.V128u8(18), 80));
        Check.Result(2187, "Sse41.MultipleSumAbsoluteDifferences(Vector128<byte>, Vector128<byte>, byte)", hash);
    }

    private static void M2188()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.Multiply(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Sse41.Multiply(In.V128i32(11), In.V128i32(18)));
        Check.Result(2188, "Sse41.Multiply(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M2189()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.MultiplyLow(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Sse41.MultiplyLow(In.V128i32(11), In.V128i32(18)));
        Check.Result(2189, "Sse41.MultiplyLow(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M2190()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.MultiplyLow(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sse41.MultiplyLow(In.V128u32(11), In.V128u32(18)));
        Check.Result(2190, "Sse41.MultiplyLow(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M2191()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.PackUnsignedSaturate(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Sse41.PackUnsignedSaturate(In.V128i32(11), In.V128i32(18)));
        Check.Result(2191, "Sse41.PackUnsignedSaturate(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M2192()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.TestZ(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Sse41.TestZ(In.V128i8(11), In.V128i8(18)));
        hash = Hash.Add(hash, Sse41.TestZ(In.V128i8(5), In.V128i8(5)));
        Check.Result(2192, "Sse41.TestZ(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M2193()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.TestZ(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Sse41.TestZ(In.V128u8(11), In.V128u8(18)));
        hash = Hash.Add(hash, Sse41.TestZ(In.V128u8(5), In.V128u8(5)));
        Check.Result(2193, "Sse41.TestZ(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M2194()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.TestZ(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Sse41.TestZ(In.V128i16(11), In.V128i16(18)));
        hash = Hash.Add(hash, Sse41.TestZ(In.V128i16(5), In.V128i16(5)));
        Check.Result(2194, "Sse41.TestZ(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2195()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.TestZ(In.V128u16(0), In.V128u16(7)));
        hash = Hash.Add(hash, Sse41.TestZ(In.V128u16(11), In.V128u16(18)));
        hash = Hash.Add(hash, Sse41.TestZ(In.V128u16(5), In.V128u16(5)));
        Check.Result(2195, "Sse41.TestZ(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M2196()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.TestZ(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Sse41.TestZ(In.V128i32(11), In.V128i32(18)));
        hash = Hash.Add(hash, Sse41.TestZ(In.V128i32(5), In.V128i32(5)));
        Check.Result(2196, "Sse41.TestZ(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M2197()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.TestZ(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sse41.TestZ(In.V128u32(11), In.V128u32(18)));
        hash = Hash.Add(hash, Sse41.TestZ(In.V128u32(5), In.V128u32(5)));
        Check.Result(2197, "Sse41.TestZ(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M2198()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.TestZ(In.V128i64(0), In.V128i64(7)));
        hash = Hash.Add(hash, Sse41.TestZ(In.V128i64(11), In.V128i64(18)));
        hash = Hash.Add(hash, Sse41.TestZ(In.V128i64(5), In.V128i64(5)));
        Check.Result(2198, "Sse41.TestZ(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M2199()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.TestZ(In.V128u64(0), In.V128u64(7)));
        hash = Hash.Add(hash, Sse41.TestZ(In.V128u64(11), In.V128u64(18)));
        hash = Hash.Add(hash, Sse41.TestZ(In.V128u64(5), In.V128u64(5)));
        Check.Result(2199, "Sse41.TestZ(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M2200()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.TestC(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Sse41.TestC(In.V128i8(11), In.V128i8(18)));
        hash = Hash.Add(hash, Sse41.TestC(In.V128i8(5), In.V128i8(5)));
        Check.Result(2200, "Sse41.TestC(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M2201()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.TestC(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Sse41.TestC(In.V128u8(11), In.V128u8(18)));
        hash = Hash.Add(hash, Sse41.TestC(In.V128u8(5), In.V128u8(5)));
        Check.Result(2201, "Sse41.TestC(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M2202()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.TestC(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Sse41.TestC(In.V128i16(11), In.V128i16(18)));
        hash = Hash.Add(hash, Sse41.TestC(In.V128i16(5), In.V128i16(5)));
        Check.Result(2202, "Sse41.TestC(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2203()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.TestC(In.V128u16(0), In.V128u16(7)));
        hash = Hash.Add(hash, Sse41.TestC(In.V128u16(11), In.V128u16(18)));
        hash = Hash.Add(hash, Sse41.TestC(In.V128u16(5), In.V128u16(5)));
        Check.Result(2203, "Sse41.TestC(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M2204()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.TestC(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Sse41.TestC(In.V128i32(11), In.V128i32(18)));
        hash = Hash.Add(hash, Sse41.TestC(In.V128i32(5), In.V128i32(5)));
        Check.Result(2204, "Sse41.TestC(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M2205()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.TestC(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sse41.TestC(In.V128u32(11), In.V128u32(18)));
        hash = Hash.Add(hash, Sse41.TestC(In.V128u32(5), In.V128u32(5)));
        Check.Result(2205, "Sse41.TestC(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M2206()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.TestC(In.V128i64(0), In.V128i64(7)));
        hash = Hash.Add(hash, Sse41.TestC(In.V128i64(11), In.V128i64(18)));
        hash = Hash.Add(hash, Sse41.TestC(In.V128i64(5), In.V128i64(5)));
        Check.Result(2206, "Sse41.TestC(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M2207()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.TestC(In.V128u64(0), In.V128u64(7)));
        hash = Hash.Add(hash, Sse41.TestC(In.V128u64(11), In.V128u64(18)));
        hash = Hash.Add(hash, Sse41.TestC(In.V128u64(5), In.V128u64(5)));
        Check.Result(2207, "Sse41.TestC(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M2208()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.TestNotZAndNotC(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Sse41.TestNotZAndNotC(In.V128i8(11), In.V128i8(18)));
        hash = Hash.Add(hash, Sse41.TestNotZAndNotC(In.V128i8(5), In.V128i8(5)));
        Check.Result(2208, "Sse41.TestNotZAndNotC(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M2209()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.TestNotZAndNotC(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Sse41.TestNotZAndNotC(In.V128u8(11), In.V128u8(18)));
        hash = Hash.Add(hash, Sse41.TestNotZAndNotC(In.V128u8(5), In.V128u8(5)));
        Check.Result(2209, "Sse41.TestNotZAndNotC(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M2210()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.TestNotZAndNotC(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Sse41.TestNotZAndNotC(In.V128i16(11), In.V128i16(18)));
        hash = Hash.Add(hash, Sse41.TestNotZAndNotC(In.V128i16(5), In.V128i16(5)));
        Check.Result(2210, "Sse41.TestNotZAndNotC(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2211()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.TestNotZAndNotC(In.V128u16(0), In.V128u16(7)));
        hash = Hash.Add(hash, Sse41.TestNotZAndNotC(In.V128u16(11), In.V128u16(18)));
        hash = Hash.Add(hash, Sse41.TestNotZAndNotC(In.V128u16(5), In.V128u16(5)));
        Check.Result(2211, "Sse41.TestNotZAndNotC(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M2212()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.TestNotZAndNotC(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Sse41.TestNotZAndNotC(In.V128i32(11), In.V128i32(18)));
        hash = Hash.Add(hash, Sse41.TestNotZAndNotC(In.V128i32(5), In.V128i32(5)));
        Check.Result(2212, "Sse41.TestNotZAndNotC(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M2213()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.TestNotZAndNotC(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Sse41.TestNotZAndNotC(In.V128u32(11), In.V128u32(18)));
        hash = Hash.Add(hash, Sse41.TestNotZAndNotC(In.V128u32(5), In.V128u32(5)));
        Check.Result(2213, "Sse41.TestNotZAndNotC(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M2214()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.TestNotZAndNotC(In.V128i64(0), In.V128i64(7)));
        hash = Hash.Add(hash, Sse41.TestNotZAndNotC(In.V128i64(11), In.V128i64(18)));
        hash = Hash.Add(hash, Sse41.TestNotZAndNotC(In.V128i64(5), In.V128i64(5)));
        Check.Result(2214, "Sse41.TestNotZAndNotC(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M2215()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.TestNotZAndNotC(In.V128u64(0), In.V128u64(7)));
        hash = Hash.Add(hash, Sse41.TestNotZAndNotC(In.V128u64(11), In.V128u64(18)));
        hash = Hash.Add(hash, Sse41.TestNotZAndNotC(In.V128u64(5), In.V128u64(5)));
        Check.Result(2215, "Sse41.TestNotZAndNotC(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M2216()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.Extract(In.V128f32(0), 3));
        hash = Hash.Add(hash, Sse41.Extract(In.V128f32(11), 1));
        Check.Result(2216, "Sse41.Extract(Vector128<float>, byte)", hash);
    }

    private static void M2217()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.CeilingScalar(In.V128f32(0)));
        hash = Hash.Add(hash, Sse41.CeilingScalar(In.V128f32(11)));
        Check.Result(2217, "Sse41.CeilingScalar(Vector128<float>)", hash);
    }

    private static void M2218()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.CeilingScalar(In.V128f64(0)));
        hash = Hash.Add(hash, Sse41.CeilingScalar(In.V128f64(11)));
        Check.Result(2218, "Sse41.CeilingScalar(Vector128<double>)", hash);
    }

    private static void M2219()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.FloorScalar(In.V128f32(0)));
        hash = Hash.Add(hash, Sse41.FloorScalar(In.V128f32(11)));
        Check.Result(2219, "Sse41.FloorScalar(Vector128<float>)", hash);
    }

    private static void M2220()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.FloorScalar(In.V128f64(0)));
        hash = Hash.Add(hash, Sse41.FloorScalar(In.V128f64(11)));
        Check.Result(2220, "Sse41.FloorScalar(Vector128<double>)", hash);
    }

    private static void M2221()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundToNearestInteger(In.V128f32(0)));
        hash = Hash.Add(hash, Sse41.RoundToNearestInteger(In.V128f32(11)));
        Check.Result(2221, "Sse41.RoundToNearestInteger(Vector128<float>)", hash);
    }

    private static void M2222()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundToNearestIntegerScalar(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse41.RoundToNearestIntegerScalar(In.V128f32(11), In.V128f32(18)));
        Check.Result(2222, "Sse41.RoundToNearestIntegerScalar(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M2223()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundToNearestIntegerScalar(In.V128f32(0)));
        hash = Hash.Add(hash, Sse41.RoundToNearestIntegerScalar(In.V128f32(11)));
        Check.Result(2223, "Sse41.RoundToNearestIntegerScalar(Vector128<float>)", hash);
    }

    private static void M2224()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundToNearestInteger(In.V128f64(0)));
        hash = Hash.Add(hash, Sse41.RoundToNearestInteger(In.V128f64(11)));
        Check.Result(2224, "Sse41.RoundToNearestInteger(Vector128<double>)", hash);
    }

    private static void M2225()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundToNearestIntegerScalar(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse41.RoundToNearestIntegerScalar(In.V128f64(11), In.V128f64(18)));
        Check.Result(2225, "Sse41.RoundToNearestIntegerScalar(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M2226()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundToNearestIntegerScalar(In.V128f64(0)));
        hash = Hash.Add(hash, Sse41.RoundToNearestIntegerScalar(In.V128f64(11)));
        Check.Result(2226, "Sse41.RoundToNearestIntegerScalar(Vector128<double>)", hash);
    }

    private static void M2227()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundToNegativeInfinity(In.V128f32(0)));
        hash = Hash.Add(hash, Sse41.RoundToNegativeInfinity(In.V128f32(11)));
        Check.Result(2227, "Sse41.RoundToNegativeInfinity(Vector128<float>)", hash);
    }

    private static void M2228()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundToNegativeInfinityScalar(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse41.RoundToNegativeInfinityScalar(In.V128f32(11), In.V128f32(18)));
        Check.Result(2228, "Sse41.RoundToNegativeInfinityScalar(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M2229()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundToNegativeInfinityScalar(In.V128f32(0)));
        hash = Hash.Add(hash, Sse41.RoundToNegativeInfinityScalar(In.V128f32(11)));
        Check.Result(2229, "Sse41.RoundToNegativeInfinityScalar(Vector128<float>)", hash);
    }

    private static void M2230()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundToNegativeInfinity(In.V128f64(0)));
        hash = Hash.Add(hash, Sse41.RoundToNegativeInfinity(In.V128f64(11)));
        Check.Result(2230, "Sse41.RoundToNegativeInfinity(Vector128<double>)", hash);
    }

    private static void M2231()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundToNegativeInfinityScalar(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse41.RoundToNegativeInfinityScalar(In.V128f64(11), In.V128f64(18)));
        Check.Result(2231, "Sse41.RoundToNegativeInfinityScalar(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M2232()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundToNegativeInfinityScalar(In.V128f64(0)));
        hash = Hash.Add(hash, Sse41.RoundToNegativeInfinityScalar(In.V128f64(11)));
        Check.Result(2232, "Sse41.RoundToNegativeInfinityScalar(Vector128<double>)", hash);
    }

    private static void M2233()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundToPositiveInfinity(In.V128f32(0)));
        hash = Hash.Add(hash, Sse41.RoundToPositiveInfinity(In.V128f32(11)));
        Check.Result(2233, "Sse41.RoundToPositiveInfinity(Vector128<float>)", hash);
    }

    private static void M2234()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundToPositiveInfinityScalar(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse41.RoundToPositiveInfinityScalar(In.V128f32(11), In.V128f32(18)));
        Check.Result(2234, "Sse41.RoundToPositiveInfinityScalar(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M2235()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundToPositiveInfinityScalar(In.V128f32(0)));
        hash = Hash.Add(hash, Sse41.RoundToPositiveInfinityScalar(In.V128f32(11)));
        Check.Result(2235, "Sse41.RoundToPositiveInfinityScalar(Vector128<float>)", hash);
    }

    private static void M2236()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundToPositiveInfinity(In.V128f64(0)));
        hash = Hash.Add(hash, Sse41.RoundToPositiveInfinity(In.V128f64(11)));
        Check.Result(2236, "Sse41.RoundToPositiveInfinity(Vector128<double>)", hash);
    }

    private static void M2237()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundToPositiveInfinityScalar(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse41.RoundToPositiveInfinityScalar(In.V128f64(11), In.V128f64(18)));
        Check.Result(2237, "Sse41.RoundToPositiveInfinityScalar(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M2238()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundToPositiveInfinityScalar(In.V128f64(0)));
        hash = Hash.Add(hash, Sse41.RoundToPositiveInfinityScalar(In.V128f64(11)));
        Check.Result(2238, "Sse41.RoundToPositiveInfinityScalar(Vector128<double>)", hash);
    }

    private static void M2239()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundToZero(In.V128f32(0)));
        hash = Hash.Add(hash, Sse41.RoundToZero(In.V128f32(11)));
        Check.Result(2239, "Sse41.RoundToZero(Vector128<float>)", hash);
    }

    private static void M2240()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundToZeroScalar(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse41.RoundToZeroScalar(In.V128f32(11), In.V128f32(18)));
        Check.Result(2240, "Sse41.RoundToZeroScalar(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M2241()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundToZeroScalar(In.V128f32(0)));
        hash = Hash.Add(hash, Sse41.RoundToZeroScalar(In.V128f32(11)));
        Check.Result(2241, "Sse41.RoundToZeroScalar(Vector128<float>)", hash);
    }

    private static void M2242()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundToZero(In.V128f64(0)));
        hash = Hash.Add(hash, Sse41.RoundToZero(In.V128f64(11)));
        Check.Result(2242, "Sse41.RoundToZero(Vector128<double>)", hash);
    }

    private static void M2243()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundToZeroScalar(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse41.RoundToZeroScalar(In.V128f64(11), In.V128f64(18)));
        Check.Result(2243, "Sse41.RoundToZeroScalar(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M2244()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundToZeroScalar(In.V128f64(0)));
        hash = Hash.Add(hash, Sse41.RoundToZeroScalar(In.V128f64(11)));
        Check.Result(2244, "Sse41.RoundToZeroScalar(Vector128<double>)", hash);
    }

    private static void M2245()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundCurrentDirection(In.V128f32(0)));
        hash = Hash.Add(hash, Sse41.RoundCurrentDirection(In.V128f32(11)));
        Check.Result(2245, "Sse41.RoundCurrentDirection(Vector128<float>)", hash);
    }

    private static void M2246()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundCurrentDirectionScalar(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse41.RoundCurrentDirectionScalar(In.V128f32(11), In.V128f32(18)));
        Check.Result(2246, "Sse41.RoundCurrentDirectionScalar(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M2247()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundCurrentDirectionScalar(In.V128f32(0)));
        hash = Hash.Add(hash, Sse41.RoundCurrentDirectionScalar(In.V128f32(11)));
        Check.Result(2247, "Sse41.RoundCurrentDirectionScalar(Vector128<float>)", hash);
    }

    private static void M2248()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundCurrentDirection(In.V128f64(0)));
        hash = Hash.Add(hash, Sse41.RoundCurrentDirection(In.V128f64(11)));
        Check.Result(2248, "Sse41.RoundCurrentDirection(Vector128<double>)", hash);
    }

    private static void M2249()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundCurrentDirectionScalar(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse41.RoundCurrentDirectionScalar(In.V128f64(11), In.V128f64(18)));
        Check.Result(2249, "Sse41.RoundCurrentDirectionScalar(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M2250()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.RoundCurrentDirectionScalar(In.V128f64(0)));
        hash = Hash.Add(hash, Sse41.RoundCurrentDirectionScalar(In.V128f64(11)));
        Check.Result(2250, "Sse41.RoundCurrentDirectionScalar(Vector128<double>)", hash);
    }

    private static void M2251()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.X64.Extract(In.V128i64(0), 1));
        hash = Hash.Add(hash, Sse41.X64.Extract(In.V128i64(11), 0));
        Check.Result(2251, "Sse41.X64.Extract(Vector128<long>, byte)", hash);
    }

    private static void M2252()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.X64.Extract(In.V128u64(0), 1));
        hash = Hash.Add(hash, Sse41.X64.Extract(In.V128u64(11), 0));
        Check.Result(2252, "Sse41.X64.Extract(Vector128<ulong>, byte)", hash);
    }

    private static void M2253()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.X64.Insert(In.V128i64(0), Data.I64[10], 1));
        hash = Hash.Add(hash, Sse41.X64.Insert(In.V128i64(11), Data.I64[21], 0));
        Check.Result(2253, "Sse41.X64.Insert(Vector128<long>, long, byte)", hash);
    }

    private static void M2254()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse41.X64.Insert(In.V128u64(0), Data.U64[10], 1));
        hash = Hash.Add(hash, Sse41.X64.Insert(In.V128u64(11), Data.U64[21], 0));
        Check.Result(2254, "Sse41.X64.Insert(Vector128<ulong>, ulong, byte)", hash);
    }
}

// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class Sse42Tests
{
    public static void Run()
    {
        Check.Begin("Sse42", Sse42.IsSupported);
        if (Sse42.IsSupported)
        {
            M2255();
            M2256();
            M2257();
            M2258();
        }
        Check.End(4);
        Check.Begin("Sse42.X64", Sse42.X64.IsSupported);
        if (Sse42.X64.IsSupported)
        {
            M2259();
        }
        Check.End(1);
    }

    private static void M2255()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse42.CompareGreaterThan(In.V128i64(0), In.V128i64(7)));
        hash = Hash.Add(hash, Sse42.CompareGreaterThan(In.V128i64(11), In.V128i64(18)));
        Check.Result(2255, "Sse42.CompareGreaterThan(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M2256()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse42.Crc32(Data.U32[3], Data.U8[10]));
        hash = Hash.Add(hash, Sse42.Crc32(Data.U32[14], Data.U8[21]));
        Check.Result(2256, "Sse42.Crc32(uint, byte)", hash);
    }

    private static void M2257()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse42.Crc32(Data.U32[3], Data.U16[10]));
        hash = Hash.Add(hash, Sse42.Crc32(Data.U32[14], Data.U16[21]));
        Check.Result(2257, "Sse42.Crc32(uint, ushort)", hash);
    }

    private static void M2258()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse42.Crc32(Data.U32[3], Data.U32[10]));
        hash = Hash.Add(hash, Sse42.Crc32(Data.U32[14], Data.U32[21]));
        Check.Result(2258, "Sse42.Crc32(uint, uint)", hash);
    }

    private static void M2259()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse42.X64.Crc32(Data.U64[3], Data.U64[10]));
        hash = Hash.Add(hash, Sse42.X64.Crc32(Data.U64[14], Data.U64[21]));
        Check.Result(2259, "Sse42.X64.Crc32(ulong, ulong)", hash);
    }
}

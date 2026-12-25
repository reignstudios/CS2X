// Written by the generator of the intrinsics classes (see Arm/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;

public static class Crc32Tests
{
    public static void Run()
    {
        Check.Begin("Crc32", Crc32.IsSupported);
        if (Crc32.IsSupported)
        {
            M2109();
            M2110();
            M2111();
            M2112();
            M2113();
            M2114();
        }
        Check.End(6);
        Check.Begin("Crc32.Arm64", Crc32.Arm64.IsSupported);
        if (Crc32.Arm64.IsSupported)
        {
            M2115();
            M2116();
        }
        Check.End(2);
    }

    private static void M2109()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Crc32.ComputeCrc32(Data.U32[3], Data.U8[10]));
        hash = Hash.Add(hash, Crc32.ComputeCrc32(Data.U32[14], Data.U8[21]));
        Check.Result(2109, "Crc32.ComputeCrc32(uint, byte)", hash);
    }

    private static void M2110()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Crc32.ComputeCrc32(Data.U32[3], Data.U16[10]));
        hash = Hash.Add(hash, Crc32.ComputeCrc32(Data.U32[14], Data.U16[21]));
        Check.Result(2110, "Crc32.ComputeCrc32(uint, ushort)", hash);
    }

    private static void M2111()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Crc32.ComputeCrc32(Data.U32[3], Data.U32[10]));
        hash = Hash.Add(hash, Crc32.ComputeCrc32(Data.U32[14], Data.U32[21]));
        Check.Result(2111, "Crc32.ComputeCrc32(uint, uint)", hash);
    }

    private static void M2112()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Crc32.ComputeCrc32C(Data.U32[3], Data.U8[10]));
        hash = Hash.Add(hash, Crc32.ComputeCrc32C(Data.U32[14], Data.U8[21]));
        Check.Result(2112, "Crc32.ComputeCrc32C(uint, byte)", hash);
    }

    private static void M2113()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Crc32.ComputeCrc32C(Data.U32[3], Data.U16[10]));
        hash = Hash.Add(hash, Crc32.ComputeCrc32C(Data.U32[14], Data.U16[21]));
        Check.Result(2113, "Crc32.ComputeCrc32C(uint, ushort)", hash);
    }

    private static void M2114()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Crc32.ComputeCrc32C(Data.U32[3], Data.U32[10]));
        hash = Hash.Add(hash, Crc32.ComputeCrc32C(Data.U32[14], Data.U32[21]));
        Check.Result(2114, "Crc32.ComputeCrc32C(uint, uint)", hash);
    }

    private static void M2115()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Crc32.Arm64.ComputeCrc32(Data.U32[3], Data.U64[10]));
        hash = Hash.Add(hash, Crc32.Arm64.ComputeCrc32(Data.U32[14], Data.U64[21]));
        Check.Result(2115, "Crc32.Arm64.ComputeCrc32(uint, ulong)", hash);
    }

    private static void M2116()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Crc32.Arm64.ComputeCrc32C(Data.U32[3], Data.U64[10]));
        hash = Hash.Add(hash, Crc32.Arm64.ComputeCrc32C(Data.U32[14], Data.U64[21]));
        Check.Result(2116, "Crc32.Arm64.ComputeCrc32C(uint, ulong)", hash);
    }
}

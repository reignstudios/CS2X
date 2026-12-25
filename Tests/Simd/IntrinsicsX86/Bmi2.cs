// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class Bmi2Tests
{
    public static void Run()
    {
        Check.Begin("Bmi2", Bmi2.IsSupported);
        if (Bmi2.IsSupported)
        {
            M1746();
            M1747();
            M1748();
            M1749();
        }
        Check.End(4);
        Check.Begin("Bmi2.X64", Bmi2.X64.IsSupported);
        if (Bmi2.X64.IsSupported)
        {
            M1750();
            M1751();
            M1752();
            M1753();
        }
        Check.End(4);
    }

    private static void M1746()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bmi2.ZeroHighBits(Data.U32[3], (uint)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Bmi2.ZeroHighBits(Data.U32[14], (uint)(Data.U8[21] & 31)));
        Check.Result(1746, "Bmi2.ZeroHighBits(uint, uint)", hash);
    }

    private static void M1747()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bmi2.ParallelBitDeposit(Data.U32[3], Data.U32[10]));
        hash = Hash.Add(hash, Bmi2.ParallelBitDeposit(Data.U32[14], Data.U32[21]));
        Check.Result(1747, "Bmi2.ParallelBitDeposit(uint, uint)", hash);
    }

    private static void M1748()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bmi2.ParallelBitExtract(Data.U32[3], Data.U32[10]));
        hash = Hash.Add(hash, Bmi2.ParallelBitExtract(Data.U32[14], Data.U32[21]));
        Check.Result(1748, "Bmi2.ParallelBitExtract(uint, uint)", hash);
    }

    private static void M1749()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bmi2.MultiplyNoFlags(Data.U32[3], Data.U32[10]));
        hash = Hash.Add(hash, Bmi2.MultiplyNoFlags(Data.U32[14], Data.U32[21]));
        Check.Result(1749, "Bmi2.MultiplyNoFlags(uint, uint)", hash);
    }

    private static void M1750()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bmi2.X64.ZeroHighBits(Data.U64[3], (ulong)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Bmi2.X64.ZeroHighBits(Data.U64[14], (ulong)(Data.U8[21] & 31)));
        Check.Result(1750, "Bmi2.X64.ZeroHighBits(ulong, ulong)", hash);
    }

    private static void M1751()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bmi2.X64.ParallelBitDeposit(Data.U64[3], Data.U64[10]));
        hash = Hash.Add(hash, Bmi2.X64.ParallelBitDeposit(Data.U64[14], Data.U64[21]));
        Check.Result(1751, "Bmi2.X64.ParallelBitDeposit(ulong, ulong)", hash);
    }

    private static void M1752()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bmi2.X64.ParallelBitExtract(Data.U64[3], Data.U64[10]));
        hash = Hash.Add(hash, Bmi2.X64.ParallelBitExtract(Data.U64[14], Data.U64[21]));
        Check.Result(1752, "Bmi2.X64.ParallelBitExtract(ulong, ulong)", hash);
    }

    private static void M1753()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bmi2.X64.MultiplyNoFlags(Data.U64[3], Data.U64[10]));
        hash = Hash.Add(hash, Bmi2.X64.MultiplyNoFlags(Data.U64[14], Data.U64[21]));
        Check.Result(1753, "Bmi2.X64.MultiplyNoFlags(ulong, ulong)", hash);
    }
}

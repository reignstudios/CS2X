// Written by the generator of the intrinsics classes (see Extensions/RiscV/*.cs of the core library).
using System;
using System.Runtime.Intrinsics.Extensions.RiscV;

public static class ZbcTests
{
    public static void Run()
    {
        Check.Begin("Zbc", Zbc.IsSupported);
        if (Zbc.IsSupported)
        {
            M30();
            M31();
            M32();
        }
        Check.End(3);
    }

    private static void M30()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbc.CarrylessMultiplyLow(Data.U64[3], Data.U64[10]));
        hash = Hash.Add(hash, Zbc.CarrylessMultiplyLow(Data.U64[14], Data.U64[21]));
        hash = Hash.Add(hash, Zbc.CarrylessMultiplyLow(Data.U64[25], Data.U64[32]));
        hash = Hash.Add(hash, Zbc.CarrylessMultiplyLow(Data.U64[36], Data.U64[43]));
        Check.Result(30, "Zbc.CarrylessMultiplyLow(ulong, ulong)", hash);
    }

    private static void M31()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbc.CarrylessMultiplyHigh(Data.U64[3], Data.U64[10]));
        hash = Hash.Add(hash, Zbc.CarrylessMultiplyHigh(Data.U64[14], Data.U64[21]));
        hash = Hash.Add(hash, Zbc.CarrylessMultiplyHigh(Data.U64[25], Data.U64[32]));
        hash = Hash.Add(hash, Zbc.CarrylessMultiplyHigh(Data.U64[36], Data.U64[43]));
        Check.Result(31, "Zbc.CarrylessMultiplyHigh(ulong, ulong)", hash);
    }

    private static void M32()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbc.CarrylessMultiplyReversed(Data.U64[3], Data.U64[10]));
        hash = Hash.Add(hash, Zbc.CarrylessMultiplyReversed(Data.U64[14], Data.U64[21]));
        hash = Hash.Add(hash, Zbc.CarrylessMultiplyReversed(Data.U64[25], Data.U64[32]));
        hash = Hash.Add(hash, Zbc.CarrylessMultiplyReversed(Data.U64[36], Data.U64[43]));
        Check.Result(32, "Zbc.CarrylessMultiplyReversed(ulong, ulong)", hash);
    }
}

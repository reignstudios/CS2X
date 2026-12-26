// Written by the generator of the intrinsics classes (see Extensions/RiscV/*.cs of the core library).
using System;
using System.Runtime.Intrinsics.Extensions.RiscV;

public static class ZbsTests
{
    public static void Run()
    {
        Check.Begin("Zbs", Zbs.IsSupported);
        if (Zbs.IsSupported)
        {
            M33();
            M34();
            M35();
            M36();
        }
        Check.End(4);
    }

    private static void M33()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbs.BitClear(Data.U64[3], Data.Count[3]));
        hash = Hash.Add(hash, Zbs.BitClear(Data.U64[14], Data.Count[8]));
        hash = Hash.Add(hash, Zbs.BitClear(Data.U64[25], Data.Count[13]));
        hash = Hash.Add(hash, Zbs.BitClear(Data.U64[36], Data.Count[0]));
        Check.Result(33, "Zbs.BitClear(ulong, int)", hash);
    }

    private static void M34()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbs.BitExtract(Data.U64[3], Data.Count[3]));
        hash = Hash.Add(hash, Zbs.BitExtract(Data.U64[14], Data.Count[8]));
        hash = Hash.Add(hash, Zbs.BitExtract(Data.U64[25], Data.Count[13]));
        hash = Hash.Add(hash, Zbs.BitExtract(Data.U64[36], Data.Count[0]));
        Check.Result(34, "Zbs.BitExtract(ulong, int)", hash);
    }

    private static void M35()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbs.BitInvert(Data.U64[3], Data.Count[3]));
        hash = Hash.Add(hash, Zbs.BitInvert(Data.U64[14], Data.Count[8]));
        hash = Hash.Add(hash, Zbs.BitInvert(Data.U64[25], Data.Count[13]));
        hash = Hash.Add(hash, Zbs.BitInvert(Data.U64[36], Data.Count[0]));
        Check.Result(35, "Zbs.BitInvert(ulong, int)", hash);
    }

    private static void M36()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbs.BitSet(Data.U64[3], Data.Count[3]));
        hash = Hash.Add(hash, Zbs.BitSet(Data.U64[14], Data.Count[8]));
        hash = Hash.Add(hash, Zbs.BitSet(Data.U64[25], Data.Count[13]));
        hash = Hash.Add(hash, Zbs.BitSet(Data.U64[36], Data.Count[0]));
        Check.Result(36, "Zbs.BitSet(ulong, int)", hash);
    }
}

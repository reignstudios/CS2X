// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class PopcntTests
{
    public static void Run()
    {
        Check.Begin("Popcnt", Popcnt.IsSupported);
        if (Popcnt.IsSupported)
        {
            M1803();
        }
        Check.End(1);
        Check.Begin("Popcnt.X64", Popcnt.X64.IsSupported);
        if (Popcnt.X64.IsSupported)
        {
            M1804();
        }
        Check.End(1);
    }

    private static void M1803()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Popcnt.PopCount(Data.U32[3]));
        hash = Hash.Add(hash, Popcnt.PopCount(Data.U32[14]));
        Check.Result(1803, "Popcnt.PopCount(uint)", hash);
    }

    private static void M1804()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Popcnt.X64.PopCount(Data.U64[3]));
        hash = Hash.Add(hash, Popcnt.X64.PopCount(Data.U64[14]));
        Check.Result(1804, "Popcnt.X64.PopCount(ulong)", hash);
    }
}

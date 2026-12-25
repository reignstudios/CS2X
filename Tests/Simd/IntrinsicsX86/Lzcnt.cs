// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class LzcntTests
{
    public static void Run()
    {
        Check.Begin("Lzcnt", Lzcnt.IsSupported);
        if (Lzcnt.IsSupported)
        {
            M1795();
        }
        Check.End(1);
        Check.Begin("Lzcnt.X64", Lzcnt.X64.IsSupported);
        if (Lzcnt.X64.IsSupported)
        {
            M1796();
        }
        Check.End(1);
    }

    private static void M1795()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Lzcnt.LeadingZeroCount(Data.U32[3]));
        hash = Hash.Add(hash, Lzcnt.LeadingZeroCount(Data.U32[14]));
        Check.Result(1795, "Lzcnt.LeadingZeroCount(uint)", hash);
    }

    private static void M1796()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Lzcnt.X64.LeadingZeroCount(Data.U64[3]));
        hash = Hash.Add(hash, Lzcnt.X64.LeadingZeroCount(Data.U64[14]));
        Check.Result(1796, "Lzcnt.X64.LeadingZeroCount(ulong)", hash);
    }
}

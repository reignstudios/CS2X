// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class X86BaseTests
{
    public static void Run()
    {
        Check.Begin("X86Base", X86Base.IsSupported);
        if (X86Base.IsSupported)
        {
            M2284();
            M2285();
        }
        Check.End(2);
    }

    private static void M2284()
    {
        ulong hash = Hash.Start;
        X86Base.Pause();
        hash = Hash.Mix(hash, 1UL);
        X86Base.Pause();
        hash = Hash.Mix(hash, 1UL);
        Check.Result(2284, "X86Base.Pause()", hash);
    }

    private static void M2285()
    {
        ulong hash = Hash.Start;
        X86Base.CpuId(Data.I32[3], Data.I32[10]);
        hash = Hash.Mix(hash, 1UL);
        X86Base.CpuId(Data.I32[14], Data.I32[21]);
        hash = Hash.Mix(hash, 1UL);
        Check.Result(2285, "X86Base.CpuId(int, int)", hash);
    }
}

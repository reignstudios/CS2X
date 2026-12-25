// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class X86SerializeTests
{
    public static void Run()
    {
        Check.Begin("X86Serialize", X86Serialize.IsSupported);
        if (X86Serialize.IsSupported)
        {
            M2286();
        }
        Check.End(1);
    }

    private static void M2286()
    {
        ulong hash = Hash.Start;
        X86Serialize.Serialize();
        hash = Hash.Mix(hash, 1UL);
        X86Serialize.Serialize();
        hash = Hash.Mix(hash, 1UL);
        Check.Result(2286, "X86Serialize.Serialize()", hash);
    }
}

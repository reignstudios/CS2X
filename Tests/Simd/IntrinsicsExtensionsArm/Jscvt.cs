// Written by the generator of the intrinsics classes (see Extensions/Arm/*.cs of the core library).
using System;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.Extensions.Arm;

public static class JscvtTests
{
    public static void Run()
    {
        Check.Begin("Jscvt", Jscvt.IsSupported);
        if (Jscvt.IsSupported)
        {
            M160();
        }
        Check.End(1);
    }

    private static void M160()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Jscvt.ConvertToInt32JavaScript(Data.F64[3]));
        hash = Hash.Add(hash, Jscvt.ConvertToInt32JavaScript(Data.F64[14]));
        Check.Result(160, "Jscvt.ConvertToInt32JavaScript(double)", hash);
    }
}

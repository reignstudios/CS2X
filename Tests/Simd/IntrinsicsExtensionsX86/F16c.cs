// Written by the generator of the intrinsics classes (see Extensions/X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using System.Runtime.Intrinsics.Extensions.X86;

public static class F16cTests
{
    public static void Run()
    {
        Check.Begin("F16c", F16c.IsSupported);
        if (F16c.IsSupported)
        {
            M72();
            M73();
            M74();
            M75();
        }
        Check.End(4);
    }

    private static void M72()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, F16c.ConvertToVector128Single(In.V128u16(0)));
        hash = Hash.Add(hash, F16c.ConvertToVector128Single(In.V128u16(11)));
        Check.Result(72, "F16c.ConvertToVector128Single(Vector128<ushort>)", hash);
    }

    private static void M73()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, F16c.ConvertToVector256Single(In.V128u16(0)));
        hash = Hash.Add(hash, F16c.ConvertToVector256Single(In.V128u16(11)));
        Check.Result(73, "F16c.ConvertToVector256Single(Vector128<ushort>)", hash);
    }

    private static void M74()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, F16c.ConvertToVector128Half(In.V128f32(0), 4));
        hash = Hash.Add(hash, F16c.ConvertToVector128Half(In.V128f32(11), 1));
        Check.Result(74, "F16c.ConvertToVector128Half(Vector128<float>, byte)", hash);
    }

    private static void M75()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, F16c.ConvertToVector128Half(In.V256f32(0), 4));
        hash = Hash.Add(hash, F16c.ConvertToVector128Half(In.V256f32(11), 1));
        Check.Result(75, "F16c.ConvertToVector128Half(Vector256<float>, byte)", hash);
    }
}

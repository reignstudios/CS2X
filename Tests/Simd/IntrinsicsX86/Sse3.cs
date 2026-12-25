// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class Sse3Tests
{
    public static void Run()
    {
        Check.Begin("Sse3", Sse3.IsSupported);
        if (Sse3.IsSupported)
        {
            M2123();
            M2124();
            M2125();
            M2126();
            M2127();
            M2128();
            M2129();
            M2130();
            M2131();
        }
        Check.End(9);
    }

    private static void M2123()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse3.AddSubtract(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse3.AddSubtract(In.V128f32(11), In.V128f32(18)));
        Check.Result(2123, "Sse3.AddSubtract(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M2124()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse3.AddSubtract(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse3.AddSubtract(In.V128f64(11), In.V128f64(18)));
        Check.Result(2124, "Sse3.AddSubtract(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M2125()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse3.HorizontalAdd(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse3.HorizontalAdd(In.V128f32(11), In.V128f32(18)));
        Check.Result(2125, "Sse3.HorizontalAdd(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M2126()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse3.HorizontalAdd(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse3.HorizontalAdd(In.V128f64(11), In.V128f64(18)));
        Check.Result(2126, "Sse3.HorizontalAdd(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M2127()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse3.HorizontalSubtract(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Sse3.HorizontalSubtract(In.V128f32(11), In.V128f32(18)));
        Check.Result(2127, "Sse3.HorizontalSubtract(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M2128()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse3.HorizontalSubtract(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Sse3.HorizontalSubtract(In.V128f64(11), In.V128f64(18)));
        Check.Result(2128, "Sse3.HorizontalSubtract(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M2129()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse3.MoveAndDuplicate(In.V128f64(0)));
        hash = Hash.Add(hash, Sse3.MoveAndDuplicate(In.V128f64(11)));
        Check.Result(2129, "Sse3.MoveAndDuplicate(Vector128<double>)", hash);
    }

    private static void M2130()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse3.MoveHighAndDuplicate(In.V128f32(0)));
        hash = Hash.Add(hash, Sse3.MoveHighAndDuplicate(In.V128f32(11)));
        Check.Result(2130, "Sse3.MoveHighAndDuplicate(Vector128<float>)", hash);
    }

    private static void M2131()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sse3.MoveLowAndDuplicate(In.V128f32(0)));
        hash = Hash.Add(hash, Sse3.MoveLowAndDuplicate(In.V128f32(11)));
        Check.Result(2131, "Sse3.MoveLowAndDuplicate(Vector128<float>)", hash);
    }
}

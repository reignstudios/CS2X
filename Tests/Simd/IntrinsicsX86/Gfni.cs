// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class GfniTests
{
    public static void Run()
    {
        Check.Begin("Gfni", Gfni.IsSupported);
        if (Gfni.IsSupported)
        {
            M1786();
            M1787();
            M1788();
        }
        Check.End(3);
        Check.Begin("Gfni.V256", Gfni.V256.IsSupported);
        if (Gfni.V256.IsSupported)
        {
            M1789();
            M1790();
            M1791();
        }
        Check.End(3);
        Check.Begin("Gfni.V512", Gfni.V512.IsSupported);
        if (Gfni.V512.IsSupported)
        {
            M1792();
            M1793();
            M1794();
        }
        Check.End(3);
    }

    private static void M1786()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Gfni.GaloisFieldAffineTransform(In.V128u8(0), In.V128u8(7), 179));
        hash = Hash.Add(hash, Gfni.GaloisFieldAffineTransform(In.V128u8(11), In.V128u8(18), 80));
        Check.Result(1786, "Gfni.GaloisFieldAffineTransform(Vector128<byte>, Vector128<byte>, byte)", hash);
    }

    private static void M1787()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Gfni.GaloisFieldAffineTransformInverse(In.V128u8(0), In.V128u8(7), 179));
        hash = Hash.Add(hash, Gfni.GaloisFieldAffineTransformInverse(In.V128u8(11), In.V128u8(18), 80));
        Check.Result(1787, "Gfni.GaloisFieldAffineTransformInverse(Vector128<byte>, Vector128<byte>, byte)", hash);
    }

    private static void M1788()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Gfni.GaloisFieldMultiply(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Gfni.GaloisFieldMultiply(In.V128u8(11), In.V128u8(18)));
        Check.Result(1788, "Gfni.GaloisFieldMultiply(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M1789()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Gfni.V256.GaloisFieldAffineTransform(In.V256u8(0), In.V256u8(7), 179));
        hash = Hash.Add(hash, Gfni.V256.GaloisFieldAffineTransform(In.V256u8(11), In.V256u8(18), 80));
        Check.Result(1789, "Gfni.V256.GaloisFieldAffineTransform(Vector256<byte>, Vector256<byte>, byte)", hash);
    }

    private static void M1790()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Gfni.V256.GaloisFieldAffineTransformInverse(In.V256u8(0), In.V256u8(7), 179));
        hash = Hash.Add(hash, Gfni.V256.GaloisFieldAffineTransformInverse(In.V256u8(11), In.V256u8(18), 80));
        Check.Result(1790, "Gfni.V256.GaloisFieldAffineTransformInverse(Vector256<byte>, Vector256<byte>, byte)", hash);
    }

    private static void M1791()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Gfni.V256.GaloisFieldMultiply(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Gfni.V256.GaloisFieldMultiply(In.V256u8(11), In.V256u8(18)));
        Check.Result(1791, "Gfni.V256.GaloisFieldMultiply(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M1792()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Gfni.V512.GaloisFieldAffineTransform(In.V512u8(0), In.V512u8(7), 179));
        hash = Hash.Add(hash, Gfni.V512.GaloisFieldAffineTransform(In.V512u8(11), In.V512u8(18), 80));
        Check.Result(1792, "Gfni.V512.GaloisFieldAffineTransform(Vector512<byte>, Vector512<byte>, byte)", hash);
    }

    private static void M1793()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Gfni.V512.GaloisFieldAffineTransformInverse(In.V512u8(0), In.V512u8(7), 179));
        hash = Hash.Add(hash, Gfni.V512.GaloisFieldAffineTransformInverse(In.V512u8(11), In.V512u8(18), 80));
        Check.Result(1793, "Gfni.V512.GaloisFieldAffineTransformInverse(Vector512<byte>, Vector512<byte>, byte)", hash);
    }

    private static void M1794()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Gfni.V512.GaloisFieldMultiply(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Gfni.V512.GaloisFieldMultiply(In.V512u8(11), In.V512u8(18)));
        Check.Result(1794, "Gfni.V512.GaloisFieldMultiply(Vector512<byte>, Vector512<byte>)", hash);
    }
}

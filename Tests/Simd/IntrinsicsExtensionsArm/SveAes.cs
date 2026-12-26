// Written by the generator of the intrinsics classes (see Extensions/Arm/*.cs of the core library).
using System;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.Extensions.Arm;

public static class SveAesTests
{
    public static void Run()
    {
        Check.Begin("SveAes", SveAes.IsSupported);
        if (SveAes.IsSupported)
        {
            M206();
            M207();
            M208();
            M209();
        }
        Check.End(4);
    }

    private static void M206()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveAes.Decrypt(In.VTu8(0), In.VTu8(7)));
        hash = Hash.Add(hash, SveAes.Decrypt(In.VTu8(11), In.VTu8(18)));
        Check.Result(206, "SveAes.Decrypt(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M207()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveAes.Encrypt(In.VTu8(0), In.VTu8(7)));
        hash = Hash.Add(hash, SveAes.Encrypt(In.VTu8(11), In.VTu8(18)));
        Check.Result(207, "SveAes.Encrypt(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M208()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveAes.InverseMixColumns(In.VTu8(0)));
        hash = Hash.Add(hash, SveAes.InverseMixColumns(In.VTu8(11)));
        Check.Result(208, "SveAes.InverseMixColumns(Vector<byte>)", hash);
    }

    private static void M209()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveAes.MixColumns(In.VTu8(0)));
        hash = Hash.Add(hash, SveAes.MixColumns(In.VTu8(11)));
        Check.Result(209, "SveAes.MixColumns(Vector<byte>)", hash);
    }
}

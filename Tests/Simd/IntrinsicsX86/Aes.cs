// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class AesTests
{
    public static void Run()
    {
        Check.Begin("Aes", Aes.IsSupported);
        if (Aes.IsSupported)
        {
            M0();
            M1();
            M2();
            M3();
            M4();
            M5();
        }
        Check.End(6);
    }

    private static void M0()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Aes.Decrypt(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Aes.Decrypt(In.V128u8(11), In.V128u8(18)));
        Check.Result(0, "Aes.Decrypt(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M1()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Aes.DecryptLast(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Aes.DecryptLast(In.V128u8(11), In.V128u8(18)));
        Check.Result(1, "Aes.DecryptLast(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M2()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Aes.Encrypt(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Aes.Encrypt(In.V128u8(11), In.V128u8(18)));
        Check.Result(2, "Aes.Encrypt(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M3()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Aes.EncryptLast(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Aes.EncryptLast(In.V128u8(11), In.V128u8(18)));
        Check.Result(3, "Aes.EncryptLast(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M4()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Aes.InverseMixColumns(In.V128u8(0)));
        hash = Hash.Add(hash, Aes.InverseMixColumns(In.V128u8(11)));
        Check.Result(4, "Aes.InverseMixColumns(Vector128<byte>)", hash);
    }

    private static void M5()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Aes.KeygenAssist(In.V128u8(0), 178));
        hash = Hash.Add(hash, Aes.KeygenAssist(In.V128u8(11), 79));
        Check.Result(5, "Aes.KeygenAssist(Vector128<byte>, byte)", hash);
    }
}

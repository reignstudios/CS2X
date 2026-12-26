// Written by the generator of the intrinsics classes (see Extensions/X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using System.Runtime.Intrinsics.Extensions.X86;

public static class VaesTests
{
    public static void Run()
    {
        Check.Begin("Vaes", Vaes.IsSupported);
        if (Vaes.IsSupported)
        {
            M93();
            M94();
            M95();
            M96();
        }
        Check.End(4);
        Check.Begin("Vaes.V512", Vaes.V512.IsSupported);
        if (Vaes.V512.IsSupported)
        {
            M97();
            M98();
            M99();
            M100();
        }
        Check.End(4);
    }

    private static void M93()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Vaes.Decrypt(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Vaes.Decrypt(In.V256u8(11), In.V256u8(18)));
        Check.Result(93, "Vaes.Decrypt(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M94()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Vaes.DecryptLast(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Vaes.DecryptLast(In.V256u8(11), In.V256u8(18)));
        Check.Result(94, "Vaes.DecryptLast(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M95()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Vaes.Encrypt(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Vaes.Encrypt(In.V256u8(11), In.V256u8(18)));
        Check.Result(95, "Vaes.Encrypt(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M96()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Vaes.EncryptLast(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Vaes.EncryptLast(In.V256u8(11), In.V256u8(18)));
        Check.Result(96, "Vaes.EncryptLast(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M97()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Vaes.V512.Decrypt(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Vaes.V512.Decrypt(In.V512u8(11), In.V512u8(18)));
        Check.Result(97, "Vaes.V512.Decrypt(Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M98()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Vaes.V512.DecryptLast(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Vaes.V512.DecryptLast(In.V512u8(11), In.V512u8(18)));
        Check.Result(98, "Vaes.V512.DecryptLast(Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M99()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Vaes.V512.Encrypt(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Vaes.V512.Encrypt(In.V512u8(11), In.V512u8(18)));
        Check.Result(99, "Vaes.V512.Encrypt(Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M100()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Vaes.V512.EncryptLast(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Vaes.V512.EncryptLast(In.V512u8(11), In.V512u8(18)));
        Check.Result(100, "Vaes.V512.EncryptLast(Vector512<byte>, Vector512<byte>)", hash);
    }
}

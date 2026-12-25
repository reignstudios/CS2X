// Written by the generator of the intrinsics classes (see Arm/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;

public static class AesTests
{
    public static void Run()
    {
        Check.Begin("Aes", Aes.IsSupported);
        if (Aes.IsSupported)
        {
            M2101();
            M2102();
            M2103();
            M2104();
            M2105();
            M2106();
            M2107();
            M2108();
        }
        Check.End(8);
    }

    private static void M2101()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Aes.Decrypt(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Aes.Decrypt(In.V128u8(11), In.V128u8(18)));
        Check.Result(2101, "Aes.Decrypt(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M2102()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Aes.Encrypt(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Aes.Encrypt(In.V128u8(11), In.V128u8(18)));
        Check.Result(2102, "Aes.Encrypt(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M2103()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Aes.InverseMixColumns(In.V128u8(0)));
        hash = Hash.Add(hash, Aes.InverseMixColumns(In.V128u8(11)));
        Check.Result(2103, "Aes.InverseMixColumns(Vector128<byte>)", hash);
    }

    private static void M2104()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Aes.MixColumns(In.V128u8(0)));
        hash = Hash.Add(hash, Aes.MixColumns(In.V128u8(11)));
        Check.Result(2104, "Aes.MixColumns(Vector128<byte>)", hash);
    }

    private static void M2105()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Aes.PolynomialMultiplyWideningUpper(In.V128i64(0), In.V128i64(7)));
        hash = Hash.Add(hash, Aes.PolynomialMultiplyWideningUpper(In.V128i64(11), In.V128i64(18)));
        Check.Result(2105, "Aes.PolynomialMultiplyWideningUpper(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M2106()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Aes.PolynomialMultiplyWideningUpper(In.V128u64(0), In.V128u64(7)));
        hash = Hash.Add(hash, Aes.PolynomialMultiplyWideningUpper(In.V128u64(11), In.V128u64(18)));
        Check.Result(2106, "Aes.PolynomialMultiplyWideningUpper(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M2107()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Aes.PolynomialMultiplyWideningLower(In.V64i64(0), In.V64i64(7)));
        hash = Hash.Add(hash, Aes.PolynomialMultiplyWideningLower(In.V64i64(11), In.V64i64(18)));
        Check.Result(2107, "Aes.PolynomialMultiplyWideningLower(Vector64<long>, Vector64<long>)", hash);
    }

    private static void M2108()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Aes.PolynomialMultiplyWideningLower(In.V64u64(0), In.V64u64(7)));
        hash = Hash.Add(hash, Aes.PolynomialMultiplyWideningLower(In.V64u64(11), In.V64u64(18)));
        Check.Result(2108, "Aes.PolynomialMultiplyWideningLower(Vector64<ulong>, Vector64<ulong>)", hash);
    }
}

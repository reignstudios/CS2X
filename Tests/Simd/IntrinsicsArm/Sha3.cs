// Written by the generator of the intrinsics classes (see Arm/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;

public static class Sha3Tests
{
    public static void Run()
    {
        Check.Begin("Sha3", Sha3.IsSupported);
        if (Sha3.IsSupported)
        {
            M2175();
            M2176();
            M2177();
            M2178();
            M2179();
            M2180();
            M2181();
            M2182();
            M2183();
            M2184();
            M2185();
            M2186();
            M2187();
            M2188();
            M2189();
            M2190();
            M2191();
            M2192();
        }
        Check.End(18);
    }

    private static void M2175()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha3.BitwiseClearXor(In.V128u8(0), In.V128u8(7), In.V128u8(14)));
        hash = Hash.Add(hash, Sha3.BitwiseClearXor(In.V128u8(11), In.V128u8(18), In.V128u8(25)));
        Check.Result(2175, "Sha3.BitwiseClearXor(Vector128<byte>, Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M2176()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha3.BitwiseClearXor(In.V128i16(0), In.V128i16(7), In.V128i16(14)));
        hash = Hash.Add(hash, Sha3.BitwiseClearXor(In.V128i16(11), In.V128i16(18), In.V128i16(25)));
        Check.Result(2176, "Sha3.BitwiseClearXor(Vector128<short>, Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2177()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha3.BitwiseClearXor(In.V128i32(0), In.V128i32(7), In.V128i32(14)));
        hash = Hash.Add(hash, Sha3.BitwiseClearXor(In.V128i32(11), In.V128i32(18), In.V128i32(25)));
        Check.Result(2177, "Sha3.BitwiseClearXor(Vector128<int>, Vector128<int>, Vector128<int>)", hash);
    }

    private static void M2178()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha3.BitwiseClearXor(In.V128i64(0), In.V128i64(7), In.V128i64(14)));
        hash = Hash.Add(hash, Sha3.BitwiseClearXor(In.V128i64(11), In.V128i64(18), In.V128i64(25)));
        Check.Result(2178, "Sha3.BitwiseClearXor(Vector128<long>, Vector128<long>, Vector128<long>)", hash);
    }

    private static void M2179()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha3.BitwiseClearXor(In.V128i8(0), In.V128i8(7), In.V128i8(14)));
        hash = Hash.Add(hash, Sha3.BitwiseClearXor(In.V128i8(11), In.V128i8(18), In.V128i8(25)));
        Check.Result(2179, "Sha3.BitwiseClearXor(Vector128<sbyte>, Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M2180()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha3.BitwiseClearXor(In.V128u16(0), In.V128u16(7), In.V128u16(14)));
        hash = Hash.Add(hash, Sha3.BitwiseClearXor(In.V128u16(11), In.V128u16(18), In.V128u16(25)));
        Check.Result(2180, "Sha3.BitwiseClearXor(Vector128<ushort>, Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M2181()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha3.BitwiseClearXor(In.V128u32(0), In.V128u32(7), In.V128u32(14)));
        hash = Hash.Add(hash, Sha3.BitwiseClearXor(In.V128u32(11), In.V128u32(18), In.V128u32(25)));
        Check.Result(2181, "Sha3.BitwiseClearXor(Vector128<uint>, Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M2182()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha3.BitwiseClearXor(In.V128u64(0), In.V128u64(7), In.V128u64(14)));
        hash = Hash.Add(hash, Sha3.BitwiseClearXor(In.V128u64(11), In.V128u64(18), In.V128u64(25)));
        Check.Result(2182, "Sha3.BitwiseClearXor(Vector128<ulong>, Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M2183()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha3.BitwiseRotateLeftBy1AndXor(In.V128u64(0), In.V128u64(7)));
        hash = Hash.Add(hash, Sha3.BitwiseRotateLeftBy1AndXor(In.V128u64(11), In.V128u64(18)));
        Check.Result(2183, "Sha3.BitwiseRotateLeftBy1AndXor(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M2184()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha3.Xor(In.V128u8(0), In.V128u8(7), In.V128u8(14)));
        hash = Hash.Add(hash, Sha3.Xor(In.V128u8(11), In.V128u8(18), In.V128u8(25)));
        Check.Result(2184, "Sha3.Xor(Vector128<byte>, Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M2185()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha3.Xor(In.V128i16(0), In.V128i16(7), In.V128i16(14)));
        hash = Hash.Add(hash, Sha3.Xor(In.V128i16(11), In.V128i16(18), In.V128i16(25)));
        Check.Result(2185, "Sha3.Xor(Vector128<short>, Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2186()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha3.Xor(In.V128i32(0), In.V128i32(7), In.V128i32(14)));
        hash = Hash.Add(hash, Sha3.Xor(In.V128i32(11), In.V128i32(18), In.V128i32(25)));
        Check.Result(2186, "Sha3.Xor(Vector128<int>, Vector128<int>, Vector128<int>)", hash);
    }

    private static void M2187()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha3.Xor(In.V128i64(0), In.V128i64(7), In.V128i64(14)));
        hash = Hash.Add(hash, Sha3.Xor(In.V128i64(11), In.V128i64(18), In.V128i64(25)));
        Check.Result(2187, "Sha3.Xor(Vector128<long>, Vector128<long>, Vector128<long>)", hash);
    }

    private static void M2188()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha3.Xor(In.V128i8(0), In.V128i8(7), In.V128i8(14)));
        hash = Hash.Add(hash, Sha3.Xor(In.V128i8(11), In.V128i8(18), In.V128i8(25)));
        Check.Result(2188, "Sha3.Xor(Vector128<sbyte>, Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M2189()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha3.Xor(In.V128u16(0), In.V128u16(7), In.V128u16(14)));
        hash = Hash.Add(hash, Sha3.Xor(In.V128u16(11), In.V128u16(18), In.V128u16(25)));
        Check.Result(2189, "Sha3.Xor(Vector128<ushort>, Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M2190()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha3.Xor(In.V128u32(0), In.V128u32(7), In.V128u32(14)));
        hash = Hash.Add(hash, Sha3.Xor(In.V128u32(11), In.V128u32(18), In.V128u32(25)));
        Check.Result(2190, "Sha3.Xor(Vector128<uint>, Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M2191()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha3.Xor(In.V128u64(0), In.V128u64(7), In.V128u64(14)));
        hash = Hash.Add(hash, Sha3.Xor(In.V128u64(11), In.V128u64(18), In.V128u64(25)));
        Check.Result(2191, "Sha3.Xor(Vector128<ulong>, Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M2192()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sha3.XorRotateRight(In.V128u64(0), In.V128u64(7), 45));
        hash = Hash.Add(hash, Sha3.XorRotateRight(In.V128u64(11), In.V128u64(18), 1));
        Check.Result(2192, "Sha3.XorRotateRight(Vector128<ulong>, Vector128<ulong>, byte)", hash);
    }
}

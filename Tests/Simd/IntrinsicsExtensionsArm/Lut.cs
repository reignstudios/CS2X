// Written by the generator of the intrinsics classes (see Extensions/Arm/*.cs of the core library).
using System;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.Extensions.Arm;

public static class LutTests
{
    public static void Run()
    {
        Check.Begin("Lut", Lut.IsSupported);
        if (Lut.IsSupported)
        {
            M181();
            M182();
            M183();
            M184();
            M185();
            M186();
            M187();
            M188();
        }
        Check.End(8);
    }

    private static void M181()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Lut.Lookup2Bit(In.V128u8(0), In.V128u8(7), 3));
        hash = Hash.Add(hash, Lut.Lookup2Bit(In.V128u8(11), In.V128u8(18), 1));
        Check.Result(181, "Lut.Lookup2Bit(Vector128<byte>, Vector128<byte>, byte)", hash);
    }

    private static void M182()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Lut.Lookup2Bit(In.V128i8(0), In.V128u8(7), 3));
        hash = Hash.Add(hash, Lut.Lookup2Bit(In.V128i8(11), In.V128u8(18), 1));
        Check.Result(182, "Lut.Lookup2Bit(Vector128<sbyte>, Vector128<byte>, byte)", hash);
    }

    private static void M183()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Lut.Lookup2Bit(In.V128u16(0), In.V128u8(7), 7));
        hash = Hash.Add(hash, Lut.Lookup2Bit(In.V128u16(11), In.V128u8(18), 1));
        Check.Result(183, "Lut.Lookup2Bit(Vector128<ushort>, Vector128<byte>, byte)", hash);
    }

    private static void M184()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Lut.Lookup2Bit(In.V128i16(0), In.V128u8(7), 7));
        hash = Hash.Add(hash, Lut.Lookup2Bit(In.V128i16(11), In.V128u8(18), 1));
        Check.Result(184, "Lut.Lookup2Bit(Vector128<short>, Vector128<byte>, byte)", hash);
    }

    private static void M185()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Lut.Lookup4Bit(In.V128u8(0), In.V128u8(7), 1));
        hash = Hash.Add(hash, Lut.Lookup4Bit(In.V128u8(11), In.V128u8(18), 0));
        Check.Result(185, "Lut.Lookup4Bit(Vector128<byte>, Vector128<byte>, byte)", hash);
    }

    private static void M186()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Lut.Lookup4Bit(In.V128i8(0), In.V128u8(7), 1));
        hash = Hash.Add(hash, Lut.Lookup4Bit(In.V128i8(11), In.V128u8(18), 0));
        Check.Result(186, "Lut.Lookup4Bit(Vector128<sbyte>, Vector128<byte>, byte)", hash);
    }

    private static void M187()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Lut.Lookup4Bit(In.V128u16(0), In.V128u16(7), In.V128u8(14), 3));
        hash = Hash.Add(hash, Lut.Lookup4Bit(In.V128u16(11), In.V128u16(18), In.V128u8(25), 1));
        Check.Result(187, "Lut.Lookup4Bit(Vector128<ushort>, Vector128<ushort>, Vector128<byte>, byte)", hash);
    }

    private static void M188()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Lut.Lookup4Bit(In.V128i16(0), In.V128i16(7), In.V128u8(14), 3));
        hash = Hash.Add(hash, Lut.Lookup4Bit(In.V128i16(11), In.V128i16(18), In.V128u8(25), 1));
        Check.Result(188, "Lut.Lookup4Bit(Vector128<short>, Vector128<short>, Vector128<byte>, byte)", hash);
    }
}

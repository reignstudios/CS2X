// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class Bmi1Tests
{
    public static void Run()
    {
        Check.Begin("Bmi1", Bmi1.IsSupported);
        if (Bmi1.IsSupported)
        {
            M1732();
            M1733();
            M1734();
            M1735();
            M1736();
            M1737();
            M1738();
        }
        Check.End(7);
        Check.Begin("Bmi1.X64", Bmi1.X64.IsSupported);
        if (Bmi1.X64.IsSupported)
        {
            M1739();
            M1740();
            M1741();
            M1742();
            M1743();
            M1744();
            M1745();
        }
        Check.End(7);
    }

    private static void M1732()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bmi1.AndNot(Data.U32[3], Data.U32[10]));
        hash = Hash.Add(hash, Bmi1.AndNot(Data.U32[14], Data.U32[21]));
        Check.Result(1732, "Bmi1.AndNot(uint, uint)", hash);
    }

    private static void M1733()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bmi1.BitFieldExtract(Data.U32[3], (byte)(Data.U8[10] & 31), (byte)(Data.U8[17] & 31)));
        hash = Hash.Add(hash, Bmi1.BitFieldExtract(Data.U32[14], (byte)(Data.U8[21] & 31), (byte)(Data.U8[28] & 31)));
        Check.Result(1733, "Bmi1.BitFieldExtract(uint, byte, byte)", hash);
    }

    private static void M1734()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bmi1.ExtractLowestSetBit(Data.U32[3]));
        hash = Hash.Add(hash, Bmi1.ExtractLowestSetBit(Data.U32[14]));
        Check.Result(1734, "Bmi1.ExtractLowestSetBit(uint)", hash);
    }

    private static void M1735()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bmi1.GetMaskUpToLowestSetBit(Data.U32[3]));
        hash = Hash.Add(hash, Bmi1.GetMaskUpToLowestSetBit(Data.U32[14]));
        Check.Result(1735, "Bmi1.GetMaskUpToLowestSetBit(uint)", hash);
    }

    private static void M1736()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bmi1.ResetLowestSetBit(Data.U32[3]));
        hash = Hash.Add(hash, Bmi1.ResetLowestSetBit(Data.U32[14]));
        Check.Result(1736, "Bmi1.ResetLowestSetBit(uint)", hash);
    }

    private static void M1737()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bmi1.TrailingZeroCount(Data.U32[3]));
        hash = Hash.Add(hash, Bmi1.TrailingZeroCount(Data.U32[14]));
        Check.Result(1737, "Bmi1.TrailingZeroCount(uint)", hash);
    }

    private static void M1738()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bmi1.BitFieldExtract(Data.U32[3], Data.U16[10]));
        hash = Hash.Add(hash, Bmi1.BitFieldExtract(Data.U32[14], Data.U16[21]));
        Check.Result(1738, "Bmi1.BitFieldExtract(uint, ushort)", hash);
    }

    private static void M1739()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bmi1.X64.AndNot(Data.U64[3], Data.U64[10]));
        hash = Hash.Add(hash, Bmi1.X64.AndNot(Data.U64[14], Data.U64[21]));
        Check.Result(1739, "Bmi1.X64.AndNot(ulong, ulong)", hash);
    }

    private static void M1740()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bmi1.X64.BitFieldExtract(Data.U64[3], (byte)(Data.U8[10] & 31), (byte)(Data.U8[17] & 31)));
        hash = Hash.Add(hash, Bmi1.X64.BitFieldExtract(Data.U64[14], (byte)(Data.U8[21] & 31), (byte)(Data.U8[28] & 31)));
        Check.Result(1740, "Bmi1.X64.BitFieldExtract(ulong, byte, byte)", hash);
    }

    private static void M1741()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bmi1.X64.ExtractLowestSetBit(Data.U64[3]));
        hash = Hash.Add(hash, Bmi1.X64.ExtractLowestSetBit(Data.U64[14]));
        Check.Result(1741, "Bmi1.X64.ExtractLowestSetBit(ulong)", hash);
    }

    private static void M1742()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bmi1.X64.GetMaskUpToLowestSetBit(Data.U64[3]));
        hash = Hash.Add(hash, Bmi1.X64.GetMaskUpToLowestSetBit(Data.U64[14]));
        Check.Result(1742, "Bmi1.X64.GetMaskUpToLowestSetBit(ulong)", hash);
    }

    private static void M1743()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bmi1.X64.ResetLowestSetBit(Data.U64[3]));
        hash = Hash.Add(hash, Bmi1.X64.ResetLowestSetBit(Data.U64[14]));
        Check.Result(1743, "Bmi1.X64.ResetLowestSetBit(ulong)", hash);
    }

    private static void M1744()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bmi1.X64.TrailingZeroCount(Data.U64[3]));
        hash = Hash.Add(hash, Bmi1.X64.TrailingZeroCount(Data.U64[14]));
        Check.Result(1744, "Bmi1.X64.TrailingZeroCount(ulong)", hash);
    }

    private static void M1745()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Bmi1.X64.BitFieldExtract(Data.U64[3], Data.U16[10]));
        hash = Hash.Add(hash, Bmi1.X64.BitFieldExtract(Data.U64[14], Data.U16[21]));
        Check.Result(1745, "Bmi1.X64.BitFieldExtract(ulong, ushort)", hash);
    }
}

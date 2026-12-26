// Written by the generator of the intrinsics classes (see Extensions/RiscV/*.cs of the core library).
using System;
using System.Runtime.Intrinsics.Extensions.RiscV;

public static class ZbbTests
{
    public static void Run()
    {
        Check.Begin("Zbb", Zbb.IsSupported);
        if (Zbb.IsSupported)
        {
            M8();
            M9();
            M10();
            M11();
            M12();
            M13();
            M14();
            M15();
            M16();
            M17();
            M18();
            M19();
            M20();
            M21();
            M22();
            M23();
            M24();
            M25();
            M26();
            M27();
            M28();
            M29();
        }
        Check.End(22);
    }

    private static void M8()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbb.AndNot(Data.U64[3], Data.U64[10]));
        hash = Hash.Add(hash, Zbb.AndNot(Data.U64[14], Data.U64[21]));
        hash = Hash.Add(hash, Zbb.AndNot(Data.U64[25], Data.U64[32]));
        hash = Hash.Add(hash, Zbb.AndNot(Data.U64[36], Data.U64[43]));
        Check.Result(8, "Zbb.AndNot(ulong, ulong)", hash);
    }

    private static void M9()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbb.OrNot(Data.U64[3], Data.U64[10]));
        hash = Hash.Add(hash, Zbb.OrNot(Data.U64[14], Data.U64[21]));
        hash = Hash.Add(hash, Zbb.OrNot(Data.U64[25], Data.U64[32]));
        hash = Hash.Add(hash, Zbb.OrNot(Data.U64[36], Data.U64[43]));
        Check.Result(9, "Zbb.OrNot(ulong, ulong)", hash);
    }

    private static void M10()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbb.XorNot(Data.U64[3], Data.U64[10]));
        hash = Hash.Add(hash, Zbb.XorNot(Data.U64[14], Data.U64[21]));
        hash = Hash.Add(hash, Zbb.XorNot(Data.U64[25], Data.U64[32]));
        hash = Hash.Add(hash, Zbb.XorNot(Data.U64[36], Data.U64[43]));
        Check.Result(10, "Zbb.XorNot(ulong, ulong)", hash);
    }

    private static void M11()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbb.LeadingZeroCount(Data.U64[3]));
        hash = Hash.Add(hash, Zbb.LeadingZeroCount(Data.U64[14]));
        hash = Hash.Add(hash, Zbb.LeadingZeroCount(Data.U64[25]));
        hash = Hash.Add(hash, Zbb.LeadingZeroCount(Data.U64[36]));
        Check.Result(11, "Zbb.LeadingZeroCount(ulong)", hash);
    }

    private static void M12()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbb.LeadingZeroCount(Data.U32[3]));
        hash = Hash.Add(hash, Zbb.LeadingZeroCount(Data.U32[14]));
        hash = Hash.Add(hash, Zbb.LeadingZeroCount(Data.U32[25]));
        hash = Hash.Add(hash, Zbb.LeadingZeroCount(Data.U32[36]));
        Check.Result(12, "Zbb.LeadingZeroCount(uint)", hash);
    }

    private static void M13()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbb.TrailingZeroCount(Data.U64[3]));
        hash = Hash.Add(hash, Zbb.TrailingZeroCount(Data.U64[14]));
        hash = Hash.Add(hash, Zbb.TrailingZeroCount(Data.U64[25]));
        hash = Hash.Add(hash, Zbb.TrailingZeroCount(Data.U64[36]));
        Check.Result(13, "Zbb.TrailingZeroCount(ulong)", hash);
    }

    private static void M14()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbb.TrailingZeroCount(Data.U32[3]));
        hash = Hash.Add(hash, Zbb.TrailingZeroCount(Data.U32[14]));
        hash = Hash.Add(hash, Zbb.TrailingZeroCount(Data.U32[25]));
        hash = Hash.Add(hash, Zbb.TrailingZeroCount(Data.U32[36]));
        Check.Result(14, "Zbb.TrailingZeroCount(uint)", hash);
    }

    private static void M15()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbb.PopCount(Data.U64[3]));
        hash = Hash.Add(hash, Zbb.PopCount(Data.U64[14]));
        hash = Hash.Add(hash, Zbb.PopCount(Data.U64[25]));
        hash = Hash.Add(hash, Zbb.PopCount(Data.U64[36]));
        Check.Result(15, "Zbb.PopCount(ulong)", hash);
    }

    private static void M16()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbb.PopCount(Data.U32[3]));
        hash = Hash.Add(hash, Zbb.PopCount(Data.U32[14]));
        hash = Hash.Add(hash, Zbb.PopCount(Data.U32[25]));
        hash = Hash.Add(hash, Zbb.PopCount(Data.U32[36]));
        Check.Result(16, "Zbb.PopCount(uint)", hash);
    }

    private static void M17()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbb.Max(Data.I64[3], Data.I64[10]));
        hash = Hash.Add(hash, Zbb.Max(Data.I64[14], Data.I64[21]));
        hash = Hash.Add(hash, Zbb.Max(Data.I64[25], Data.I64[32]));
        hash = Hash.Add(hash, Zbb.Max(Data.I64[36], Data.I64[43]));
        Check.Result(17, "Zbb.Max(long, long)", hash);
    }

    private static void M18()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbb.Max(Data.U64[3], Data.U64[10]));
        hash = Hash.Add(hash, Zbb.Max(Data.U64[14], Data.U64[21]));
        hash = Hash.Add(hash, Zbb.Max(Data.U64[25], Data.U64[32]));
        hash = Hash.Add(hash, Zbb.Max(Data.U64[36], Data.U64[43]));
        Check.Result(18, "Zbb.Max(ulong, ulong)", hash);
    }

    private static void M19()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbb.Min(Data.I64[3], Data.I64[10]));
        hash = Hash.Add(hash, Zbb.Min(Data.I64[14], Data.I64[21]));
        hash = Hash.Add(hash, Zbb.Min(Data.I64[25], Data.I64[32]));
        hash = Hash.Add(hash, Zbb.Min(Data.I64[36], Data.I64[43]));
        Check.Result(19, "Zbb.Min(long, long)", hash);
    }

    private static void M20()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbb.Min(Data.U64[3], Data.U64[10]));
        hash = Hash.Add(hash, Zbb.Min(Data.U64[14], Data.U64[21]));
        hash = Hash.Add(hash, Zbb.Min(Data.U64[25], Data.U64[32]));
        hash = Hash.Add(hash, Zbb.Min(Data.U64[36], Data.U64[43]));
        Check.Result(20, "Zbb.Min(ulong, ulong)", hash);
    }

    private static void M21()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbb.SignExtendByte(Data.U64[3]));
        hash = Hash.Add(hash, Zbb.SignExtendByte(Data.U64[14]));
        hash = Hash.Add(hash, Zbb.SignExtendByte(Data.U64[25]));
        hash = Hash.Add(hash, Zbb.SignExtendByte(Data.U64[36]));
        Check.Result(21, "Zbb.SignExtendByte(ulong)", hash);
    }

    private static void M22()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbb.SignExtendHalfword(Data.U64[3]));
        hash = Hash.Add(hash, Zbb.SignExtendHalfword(Data.U64[14]));
        hash = Hash.Add(hash, Zbb.SignExtendHalfword(Data.U64[25]));
        hash = Hash.Add(hash, Zbb.SignExtendHalfword(Data.U64[36]));
        Check.Result(22, "Zbb.SignExtendHalfword(ulong)", hash);
    }

    private static void M23()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbb.ZeroExtendHalfword(Data.U64[3]));
        hash = Hash.Add(hash, Zbb.ZeroExtendHalfword(Data.U64[14]));
        hash = Hash.Add(hash, Zbb.ZeroExtendHalfword(Data.U64[25]));
        hash = Hash.Add(hash, Zbb.ZeroExtendHalfword(Data.U64[36]));
        Check.Result(23, "Zbb.ZeroExtendHalfword(ulong)", hash);
    }

    private static void M24()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbb.RotateLeft(Data.U64[3], Data.Count[3]));
        hash = Hash.Add(hash, Zbb.RotateLeft(Data.U64[14], Data.Count[8]));
        hash = Hash.Add(hash, Zbb.RotateLeft(Data.U64[25], Data.Count[13]));
        hash = Hash.Add(hash, Zbb.RotateLeft(Data.U64[36], Data.Count[0]));
        Check.Result(24, "Zbb.RotateLeft(ulong, int)", hash);
    }

    private static void M25()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbb.RotateLeft(Data.U32[3], Data.Count[3]));
        hash = Hash.Add(hash, Zbb.RotateLeft(Data.U32[14], Data.Count[8]));
        hash = Hash.Add(hash, Zbb.RotateLeft(Data.U32[25], Data.Count[13]));
        hash = Hash.Add(hash, Zbb.RotateLeft(Data.U32[36], Data.Count[0]));
        Check.Result(25, "Zbb.RotateLeft(uint, int)", hash);
    }

    private static void M26()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbb.RotateRight(Data.U64[3], Data.Count[3]));
        hash = Hash.Add(hash, Zbb.RotateRight(Data.U64[14], Data.Count[8]));
        hash = Hash.Add(hash, Zbb.RotateRight(Data.U64[25], Data.Count[13]));
        hash = Hash.Add(hash, Zbb.RotateRight(Data.U64[36], Data.Count[0]));
        Check.Result(26, "Zbb.RotateRight(ulong, int)", hash);
    }

    private static void M27()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbb.RotateRight(Data.U32[3], Data.Count[3]));
        hash = Hash.Add(hash, Zbb.RotateRight(Data.U32[14], Data.Count[8]));
        hash = Hash.Add(hash, Zbb.RotateRight(Data.U32[25], Data.Count[13]));
        hash = Hash.Add(hash, Zbb.RotateRight(Data.U32[36], Data.Count[0]));
        Check.Result(27, "Zbb.RotateRight(uint, int)", hash);
    }

    private static void M28()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbb.OrCombineBytes(Data.U64[3]));
        hash = Hash.Add(hash, Zbb.OrCombineBytes(Data.U64[14]));
        hash = Hash.Add(hash, Zbb.OrCombineBytes(Data.U64[25]));
        hash = Hash.Add(hash, Zbb.OrCombineBytes(Data.U64[36]));
        Check.Result(28, "Zbb.OrCombineBytes(ulong)", hash);
    }

    private static void M29()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zbb.ReverseBytes(Data.U64[3]));
        hash = Hash.Add(hash, Zbb.ReverseBytes(Data.U64[14]));
        hash = Hash.Add(hash, Zbb.ReverseBytes(Data.U64[25]));
        hash = Hash.Add(hash, Zbb.ReverseBytes(Data.U64[36]));
        Check.Result(29, "Zbb.ReverseBytes(ulong)", hash);
    }
}

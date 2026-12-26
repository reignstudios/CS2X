// Written by the generator of the intrinsics classes (see Extensions/RiscV/*.cs of the core library).
using System;
using System.Runtime.Intrinsics.Extensions.RiscV;

public static class ZbaTests
{
    public static void Run()
    {
        Check.Begin("Zba", Zba.IsSupported);
        if (Zba.IsSupported)
        {
            M0();
            M1();
            M2();
            M3();
            M4();
            M5();
            M6();
            M7();
        }
        Check.End(8);
    }

    private static void M0()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zba.ShiftLeft1Add(Data.U64[3], Data.U64[10]));
        hash = Hash.Add(hash, Zba.ShiftLeft1Add(Data.U64[14], Data.U64[21]));
        hash = Hash.Add(hash, Zba.ShiftLeft1Add(Data.U64[25], Data.U64[32]));
        hash = Hash.Add(hash, Zba.ShiftLeft1Add(Data.U64[36], Data.U64[43]));
        Check.Result(0, "Zba.ShiftLeft1Add(ulong, ulong)", hash);
    }

    private static void M1()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zba.ShiftLeft2Add(Data.U64[3], Data.U64[10]));
        hash = Hash.Add(hash, Zba.ShiftLeft2Add(Data.U64[14], Data.U64[21]));
        hash = Hash.Add(hash, Zba.ShiftLeft2Add(Data.U64[25], Data.U64[32]));
        hash = Hash.Add(hash, Zba.ShiftLeft2Add(Data.U64[36], Data.U64[43]));
        Check.Result(1, "Zba.ShiftLeft2Add(ulong, ulong)", hash);
    }

    private static void M2()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zba.ShiftLeft3Add(Data.U64[3], Data.U64[10]));
        hash = Hash.Add(hash, Zba.ShiftLeft3Add(Data.U64[14], Data.U64[21]));
        hash = Hash.Add(hash, Zba.ShiftLeft3Add(Data.U64[25], Data.U64[32]));
        hash = Hash.Add(hash, Zba.ShiftLeft3Add(Data.U64[36], Data.U64[43]));
        Check.Result(2, "Zba.ShiftLeft3Add(ulong, ulong)", hash);
    }

    private static void M3()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zba.AddUnsignedWord(Data.U32[3], Data.U64[10]));
        hash = Hash.Add(hash, Zba.AddUnsignedWord(Data.U32[14], Data.U64[21]));
        hash = Hash.Add(hash, Zba.AddUnsignedWord(Data.U32[25], Data.U64[32]));
        hash = Hash.Add(hash, Zba.AddUnsignedWord(Data.U32[36], Data.U64[43]));
        Check.Result(3, "Zba.AddUnsignedWord(uint, ulong)", hash);
    }

    private static void M4()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zba.ShiftLeft1AddUnsignedWord(Data.U32[3], Data.U64[10]));
        hash = Hash.Add(hash, Zba.ShiftLeft1AddUnsignedWord(Data.U32[14], Data.U64[21]));
        hash = Hash.Add(hash, Zba.ShiftLeft1AddUnsignedWord(Data.U32[25], Data.U64[32]));
        hash = Hash.Add(hash, Zba.ShiftLeft1AddUnsignedWord(Data.U32[36], Data.U64[43]));
        Check.Result(4, "Zba.ShiftLeft1AddUnsignedWord(uint, ulong)", hash);
    }

    private static void M5()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zba.ShiftLeft2AddUnsignedWord(Data.U32[3], Data.U64[10]));
        hash = Hash.Add(hash, Zba.ShiftLeft2AddUnsignedWord(Data.U32[14], Data.U64[21]));
        hash = Hash.Add(hash, Zba.ShiftLeft2AddUnsignedWord(Data.U32[25], Data.U64[32]));
        hash = Hash.Add(hash, Zba.ShiftLeft2AddUnsignedWord(Data.U32[36], Data.U64[43]));
        Check.Result(5, "Zba.ShiftLeft2AddUnsignedWord(uint, ulong)", hash);
    }

    private static void M6()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zba.ShiftLeft3AddUnsignedWord(Data.U32[3], Data.U64[10]));
        hash = Hash.Add(hash, Zba.ShiftLeft3AddUnsignedWord(Data.U32[14], Data.U64[21]));
        hash = Hash.Add(hash, Zba.ShiftLeft3AddUnsignedWord(Data.U32[25], Data.U64[32]));
        hash = Hash.Add(hash, Zba.ShiftLeft3AddUnsignedWord(Data.U32[36], Data.U64[43]));
        Check.Result(6, "Zba.ShiftLeft3AddUnsignedWord(uint, ulong)", hash);
    }

    private static void M7()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Zba.ShiftLeftUnsignedWord(Data.U32[3], Data.Count[3]));
        hash = Hash.Add(hash, Zba.ShiftLeftUnsignedWord(Data.U32[14], Data.Count[8]));
        hash = Hash.Add(hash, Zba.ShiftLeftUnsignedWord(Data.U32[25], Data.Count[13]));
        hash = Hash.Add(hash, Zba.ShiftLeftUnsignedWord(Data.U32[36], Data.Count[0]));
        Check.Result(7, "Zba.ShiftLeftUnsignedWord(uint, int)", hash);
    }
}

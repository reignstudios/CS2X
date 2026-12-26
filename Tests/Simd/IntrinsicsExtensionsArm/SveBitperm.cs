// Written by the generator of the intrinsics classes (see Extensions/Arm/*.cs of the core library).
using System;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.Extensions.Arm;

public static class SveBitpermTests
{
    public static void Run()
    {
        Check.Begin("SveBitperm", SveBitperm.IsSupported);
        if (SveBitperm.IsSupported)
        {
            M212();
            M213();
            M214();
            M215();
            M216();
            M217();
            M218();
            M219();
            M220();
            M221();
            M222();
            M223();
        }
        Check.End(12);
    }

    private static void M212()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveBitperm.BitDeposit(In.VTu8(0), In.VTu8(7)));
        hash = Hash.Add(hash, SveBitperm.BitDeposit(In.VTu8(11), In.VTu8(18)));
        Check.Result(212, "SveBitperm.BitDeposit(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M213()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveBitperm.BitDeposit(In.VTu16(0), In.VTu16(7)));
        hash = Hash.Add(hash, SveBitperm.BitDeposit(In.VTu16(11), In.VTu16(18)));
        Check.Result(213, "SveBitperm.BitDeposit(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M214()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveBitperm.BitDeposit(In.VTu32(0), In.VTu32(7)));
        hash = Hash.Add(hash, SveBitperm.BitDeposit(In.VTu32(11), In.VTu32(18)));
        Check.Result(214, "SveBitperm.BitDeposit(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M215()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveBitperm.BitDeposit(In.VTu64(0), In.VTu64(7)));
        hash = Hash.Add(hash, SveBitperm.BitDeposit(In.VTu64(11), In.VTu64(18)));
        Check.Result(215, "SveBitperm.BitDeposit(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M216()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveBitperm.BitExtract(In.VTu8(0), In.VTu8(7)));
        hash = Hash.Add(hash, SveBitperm.BitExtract(In.VTu8(11), In.VTu8(18)));
        Check.Result(216, "SveBitperm.BitExtract(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M217()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveBitperm.BitExtract(In.VTu16(0), In.VTu16(7)));
        hash = Hash.Add(hash, SveBitperm.BitExtract(In.VTu16(11), In.VTu16(18)));
        Check.Result(217, "SveBitperm.BitExtract(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M218()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveBitperm.BitExtract(In.VTu32(0), In.VTu32(7)));
        hash = Hash.Add(hash, SveBitperm.BitExtract(In.VTu32(11), In.VTu32(18)));
        Check.Result(218, "SveBitperm.BitExtract(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M219()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveBitperm.BitExtract(In.VTu64(0), In.VTu64(7)));
        hash = Hash.Add(hash, SveBitperm.BitExtract(In.VTu64(11), In.VTu64(18)));
        Check.Result(219, "SveBitperm.BitExtract(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M220()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveBitperm.BitGroup(In.VTu8(0), In.VTu8(7)));
        hash = Hash.Add(hash, SveBitperm.BitGroup(In.VTu8(11), In.VTu8(18)));
        Check.Result(220, "SveBitperm.BitGroup(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M221()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveBitperm.BitGroup(In.VTu16(0), In.VTu16(7)));
        hash = Hash.Add(hash, SveBitperm.BitGroup(In.VTu16(11), In.VTu16(18)));
        Check.Result(221, "SveBitperm.BitGroup(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M222()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveBitperm.BitGroup(In.VTu32(0), In.VTu32(7)));
        hash = Hash.Add(hash, SveBitperm.BitGroup(In.VTu32(11), In.VTu32(18)));
        Check.Result(222, "SveBitperm.BitGroup(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M223()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, SveBitperm.BitGroup(In.VTu64(0), In.VTu64(7)));
        hash = Hash.Add(hash, SveBitperm.BitGroup(In.VTu64(11), In.VTu64(18)));
        Check.Result(223, "SveBitperm.BitGroup(Vector<ulong>, Vector<ulong>)", hash);
    }
}

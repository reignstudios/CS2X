// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class Avx512BWTests
{
    public static void Run()
    {
        Check.Begin("Avx512BW", Avx512BW.IsSupported);
        if (Avx512BW.IsSupported)
        {
            M463();
            M464();
            M465();
            M466();
            M467();
            M468();
            M469();
            M470();
            M471();
            M472();
            M473();
            M474();
            M475();
            M476();
            M477();
            M478();
            M479();
            M480();
            M481();
            M482();
            M483();
            M484();
            M485();
            M486();
            M487();
            M488();
            M489();
            M490();
            M491();
            M492();
            M493();
            M494();
            M495();
            M496();
            M497();
            M498();
            M499();
            M500();
            M501();
            M502();
            M503();
            M504();
            M505();
            M506();
            M507();
            M508();
            M509();
            M510();
            M511();
            M512();
            M513();
            M514();
            M515();
            M516();
            M517();
            M518();
            M519();
            M520();
            M521();
            M522();
            M523();
            M524();
            M525();
            M526();
            M527();
            M528();
            M529();
            M530();
            M531();
            M532();
            M533();
            M534();
            M535();
            M536();
            M537();
            M538();
            M539();
            M540();
            M541();
            M542();
            M543();
            M544();
            M545();
            M546();
            M547();
            M548();
            M549();
            M550();
            M551();
            M552();
            M553();
            M554();
            M555();
            M556();
            M557();
            M558();
            M559();
            M560();
            M561();
            M562();
            M563();
            M564();
            M565();
            M566();
            M567();
            M568();
            M569();
            M570();
            M571();
            M572();
            M573();
            M574();
            M575();
            M576();
            M577();
            M578();
            M579();
            M580();
            M581();
            M582();
            M583();
            M584();
            M585();
            M586();
            M587();
            M588();
            M589();
            M590();
        }
        Check.End(128);
        Check.Begin("Avx512BW.VL", Avx512BW.VL.IsSupported);
        if (Avx512BW.VL.IsSupported)
        {
            M591();
            M592();
            M593();
            M594();
            M595();
            M596();
            M597();
            M598();
            M599();
            M600();
            M601();
            M602();
            M603();
            M604();
            M605();
            M606();
            M607();
            M608();
            M609();
            M610();
            M611();
            M612();
            M613();
            M614();
            M615();
            M616();
            M617();
            M618();
            M619();
            M620();
            M621();
            M622();
            M623();
            M624();
            M625();
            M626();
            M627();
            M628();
            M629();
            M630();
            M631();
            M632();
            M633();
            M634();
            M635();
            M636();
            M637();
            M638();
            M639();
            M640();
            M641();
            M642();
            M643();
            M644();
            M645();
            M646();
            M647();
            M648();
            M649();
            M650();
            M651();
            M652();
            M653();
            M654();
            M655();
            M656();
            M657();
            M658();
            M659();
            M660();
            M661();
            M662();
            M663();
            M664();
            M665();
            M666();
            M667();
            M668();
            M669();
            M670();
            M671();
            M672();
            M673();
            M674();
            M675();
            M676();
            M677();
            M678();
        }
        Check.End(88);
    }

    private static void M463()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.Abs(In.V512i8(0)));
        hash = Hash.Add(hash, Avx512BW.Abs(In.V512i8(11)));
        Check.Result(463, "Avx512BW.Abs(Vector512<sbyte>)", hash);
    }

    private static void M464()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.Abs(In.V512i16(0)));
        hash = Hash.Add(hash, Avx512BW.Abs(In.V512i16(11)));
        Check.Result(464, "Avx512BW.Abs(Vector512<short>)", hash);
    }

    private static void M465()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.Add(In.V512i8(0), In.V512i8(7)));
        hash = Hash.Add(hash, Avx512BW.Add(In.V512i8(11), In.V512i8(18)));
        Check.Result(465, "Avx512BW.Add(Vector512<sbyte>, Vector512<sbyte>)", hash);
    }

    private static void M466()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.Add(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Avx512BW.Add(In.V512u8(11), In.V512u8(18)));
        Check.Result(466, "Avx512BW.Add(Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M467()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.Add(In.V512i16(0), In.V512i16(7)));
        hash = Hash.Add(hash, Avx512BW.Add(In.V512i16(11), In.V512i16(18)));
        Check.Result(467, "Avx512BW.Add(Vector512<short>, Vector512<short>)", hash);
    }

    private static void M468()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.Add(In.V512u16(0), In.V512u16(7)));
        hash = Hash.Add(hash, Avx512BW.Add(In.V512u16(11), In.V512u16(18)));
        Check.Result(468, "Avx512BW.Add(Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M469()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.Subtract(In.V512i8(0), In.V512i8(7)));
        hash = Hash.Add(hash, Avx512BW.Subtract(In.V512i8(11), In.V512i8(18)));
        Check.Result(469, "Avx512BW.Subtract(Vector512<sbyte>, Vector512<sbyte>)", hash);
    }

    private static void M470()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.Subtract(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Avx512BW.Subtract(In.V512u8(11), In.V512u8(18)));
        Check.Result(470, "Avx512BW.Subtract(Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M471()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.Subtract(In.V512i16(0), In.V512i16(7)));
        hash = Hash.Add(hash, Avx512BW.Subtract(In.V512i16(11), In.V512i16(18)));
        Check.Result(471, "Avx512BW.Subtract(Vector512<short>, Vector512<short>)", hash);
    }

    private static void M472()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.Subtract(In.V512u16(0), In.V512u16(7)));
        hash = Hash.Add(hash, Avx512BW.Subtract(In.V512u16(11), In.V512u16(18)));
        Check.Result(472, "Avx512BW.Subtract(Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M473()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.AddSaturate(In.V512i8(0), In.V512i8(7)));
        hash = Hash.Add(hash, Avx512BW.AddSaturate(In.V512i8(11), In.V512i8(18)));
        Check.Result(473, "Avx512BW.AddSaturate(Vector512<sbyte>, Vector512<sbyte>)", hash);
    }

    private static void M474()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.AddSaturate(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Avx512BW.AddSaturate(In.V512u8(11), In.V512u8(18)));
        Check.Result(474, "Avx512BW.AddSaturate(Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M475()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.AddSaturate(In.V512i16(0), In.V512i16(7)));
        hash = Hash.Add(hash, Avx512BW.AddSaturate(In.V512i16(11), In.V512i16(18)));
        Check.Result(475, "Avx512BW.AddSaturate(Vector512<short>, Vector512<short>)", hash);
    }

    private static void M476()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.AddSaturate(In.V512u16(0), In.V512u16(7)));
        hash = Hash.Add(hash, Avx512BW.AddSaturate(In.V512u16(11), In.V512u16(18)));
        Check.Result(476, "Avx512BW.AddSaturate(Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M477()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.SubtractSaturate(In.V512i8(0), In.V512i8(7)));
        hash = Hash.Add(hash, Avx512BW.SubtractSaturate(In.V512i8(11), In.V512i8(18)));
        Check.Result(477, "Avx512BW.SubtractSaturate(Vector512<sbyte>, Vector512<sbyte>)", hash);
    }

    private static void M478()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.SubtractSaturate(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Avx512BW.SubtractSaturate(In.V512u8(11), In.V512u8(18)));
        Check.Result(478, "Avx512BW.SubtractSaturate(Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M479()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.SubtractSaturate(In.V512i16(0), In.V512i16(7)));
        hash = Hash.Add(hash, Avx512BW.SubtractSaturate(In.V512i16(11), In.V512i16(18)));
        Check.Result(479, "Avx512BW.SubtractSaturate(Vector512<short>, Vector512<short>)", hash);
    }

    private static void M480()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.SubtractSaturate(In.V512u16(0), In.V512u16(7)));
        hash = Hash.Add(hash, Avx512BW.SubtractSaturate(In.V512u16(11), In.V512u16(18)));
        Check.Result(480, "Avx512BW.SubtractSaturate(Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M481()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.Max(In.V512i8(0), In.V512i8(7)));
        hash = Hash.Add(hash, Avx512BW.Max(In.V512i8(11), In.V512i8(18)));
        Check.Result(481, "Avx512BW.Max(Vector512<sbyte>, Vector512<sbyte>)", hash);
    }

    private static void M482()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.Max(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Avx512BW.Max(In.V512u8(11), In.V512u8(18)));
        Check.Result(482, "Avx512BW.Max(Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M483()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.Max(In.V512i16(0), In.V512i16(7)));
        hash = Hash.Add(hash, Avx512BW.Max(In.V512i16(11), In.V512i16(18)));
        Check.Result(483, "Avx512BW.Max(Vector512<short>, Vector512<short>)", hash);
    }

    private static void M484()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.Max(In.V512u16(0), In.V512u16(7)));
        hash = Hash.Add(hash, Avx512BW.Max(In.V512u16(11), In.V512u16(18)));
        Check.Result(484, "Avx512BW.Max(Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M485()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.Min(In.V512i8(0), In.V512i8(7)));
        hash = Hash.Add(hash, Avx512BW.Min(In.V512i8(11), In.V512i8(18)));
        Check.Result(485, "Avx512BW.Min(Vector512<sbyte>, Vector512<sbyte>)", hash);
    }

    private static void M486()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.Min(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Avx512BW.Min(In.V512u8(11), In.V512u8(18)));
        Check.Result(486, "Avx512BW.Min(Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M487()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.Min(In.V512i16(0), In.V512i16(7)));
        hash = Hash.Add(hash, Avx512BW.Min(In.V512i16(11), In.V512i16(18)));
        Check.Result(487, "Avx512BW.Min(Vector512<short>, Vector512<short>)", hash);
    }

    private static void M488()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.Min(In.V512u16(0), In.V512u16(7)));
        hash = Hash.Add(hash, Avx512BW.Min(In.V512u16(11), In.V512u16(18)));
        Check.Result(488, "Avx512BW.Min(Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M489()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.Average(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Avx512BW.Average(In.V512u8(11), In.V512u8(18)));
        Check.Result(489, "Avx512BW.Average(Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M490()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.Average(In.V512u16(0), In.V512u16(7)));
        hash = Hash.Add(hash, Avx512BW.Average(In.V512u16(11), In.V512u16(18)));
        Check.Result(490, "Avx512BW.Average(Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M491()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.MultiplyHigh(In.V512i16(0), In.V512i16(7)));
        hash = Hash.Add(hash, Avx512BW.MultiplyHigh(In.V512i16(11), In.V512i16(18)));
        Check.Result(491, "Avx512BW.MultiplyHigh(Vector512<short>, Vector512<short>)", hash);
    }

    private static void M492()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.MultiplyHigh(In.V512u16(0), In.V512u16(7)));
        hash = Hash.Add(hash, Avx512BW.MultiplyHigh(In.V512u16(11), In.V512u16(18)));
        Check.Result(492, "Avx512BW.MultiplyHigh(Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M493()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.MultiplyHighRoundScale(In.V512i16(0), In.V512i16(7)));
        hash = Hash.Add(hash, Avx512BW.MultiplyHighRoundScale(In.V512i16(11), In.V512i16(18)));
        Check.Result(493, "Avx512BW.MultiplyHighRoundScale(Vector512<short>, Vector512<short>)", hash);
    }

    private static void M494()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.MultiplyLow(In.V512i16(0), In.V512i16(7)));
        hash = Hash.Add(hash, Avx512BW.MultiplyLow(In.V512i16(11), In.V512i16(18)));
        Check.Result(494, "Avx512BW.MultiplyLow(Vector512<short>, Vector512<short>)", hash);
    }

    private static void M495()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.MultiplyLow(In.V512u16(0), In.V512u16(7)));
        hash = Hash.Add(hash, Avx512BW.MultiplyLow(In.V512u16(11), In.V512u16(18)));
        Check.Result(495, "Avx512BW.MultiplyLow(Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M496()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.MultiplyAddAdjacent(In.V512i16(0), In.V512i16(7)));
        hash = Hash.Add(hash, Avx512BW.MultiplyAddAdjacent(In.V512i16(11), In.V512i16(18)));
        Check.Result(496, "Avx512BW.MultiplyAddAdjacent(Vector512<short>, Vector512<short>)", hash);
    }

    private static void M497()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.MultiplyAddAdjacent(In.V512u8(0), In.V512i8(7)));
        hash = Hash.Add(hash, Avx512BW.MultiplyAddAdjacent(In.V512u8(11), In.V512i8(18)));
        Check.Result(497, "Avx512BW.MultiplyAddAdjacent(Vector512<byte>, Vector512<sbyte>)", hash);
    }

    private static void M498()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.PackSignedSaturate(In.V512i16(0), In.V512i16(7)));
        hash = Hash.Add(hash, Avx512BW.PackSignedSaturate(In.V512i16(11), In.V512i16(18)));
        Check.Result(498, "Avx512BW.PackSignedSaturate(Vector512<short>, Vector512<short>)", hash);
    }

    private static void M499()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.PackSignedSaturate(In.V512i32(0), In.V512i32(7)));
        hash = Hash.Add(hash, Avx512BW.PackSignedSaturate(In.V512i32(11), In.V512i32(18)));
        Check.Result(499, "Avx512BW.PackSignedSaturate(Vector512<int>, Vector512<int>)", hash);
    }

    private static void M500()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.PackUnsignedSaturate(In.V512i16(0), In.V512i16(7)));
        hash = Hash.Add(hash, Avx512BW.PackUnsignedSaturate(In.V512i16(11), In.V512i16(18)));
        Check.Result(500, "Avx512BW.PackUnsignedSaturate(Vector512<short>, Vector512<short>)", hash);
    }

    private static void M501()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.PackUnsignedSaturate(In.V512i32(0), In.V512i32(7)));
        hash = Hash.Add(hash, Avx512BW.PackUnsignedSaturate(In.V512i32(11), In.V512i32(18)));
        Check.Result(501, "Avx512BW.PackUnsignedSaturate(Vector512<int>, Vector512<int>)", hash);
    }

    private static void M502()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.CompareEqual(In.V512i8(0), In.V512i8(7)));
        hash = Hash.Add(hash, Avx512BW.CompareEqual(In.V512i8(11), In.V512i8(18)));
        Check.Result(502, "Avx512BW.CompareEqual(Vector512<sbyte>, Vector512<sbyte>)", hash);
    }

    private static void M503()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.CompareEqual(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Avx512BW.CompareEqual(In.V512u8(11), In.V512u8(18)));
        Check.Result(503, "Avx512BW.CompareEqual(Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M504()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.CompareEqual(In.V512i16(0), In.V512i16(7)));
        hash = Hash.Add(hash, Avx512BW.CompareEqual(In.V512i16(11), In.V512i16(18)));
        Check.Result(504, "Avx512BW.CompareEqual(Vector512<short>, Vector512<short>)", hash);
    }

    private static void M505()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.CompareEqual(In.V512u16(0), In.V512u16(7)));
        hash = Hash.Add(hash, Avx512BW.CompareEqual(In.V512u16(11), In.V512u16(18)));
        Check.Result(505, "Avx512BW.CompareEqual(Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M506()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.CompareGreaterThan(In.V512i8(0), In.V512i8(7)));
        hash = Hash.Add(hash, Avx512BW.CompareGreaterThan(In.V512i8(11), In.V512i8(18)));
        Check.Result(506, "Avx512BW.CompareGreaterThan(Vector512<sbyte>, Vector512<sbyte>)", hash);
    }

    private static void M507()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.CompareGreaterThan(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Avx512BW.CompareGreaterThan(In.V512u8(11), In.V512u8(18)));
        Check.Result(507, "Avx512BW.CompareGreaterThan(Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M508()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.CompareGreaterThan(In.V512i16(0), In.V512i16(7)));
        hash = Hash.Add(hash, Avx512BW.CompareGreaterThan(In.V512i16(11), In.V512i16(18)));
        Check.Result(508, "Avx512BW.CompareGreaterThan(Vector512<short>, Vector512<short>)", hash);
    }

    private static void M509()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.CompareGreaterThan(In.V512u16(0), In.V512u16(7)));
        hash = Hash.Add(hash, Avx512BW.CompareGreaterThan(In.V512u16(11), In.V512u16(18)));
        Check.Result(509, "Avx512BW.CompareGreaterThan(Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M510()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.CompareGreaterThanOrEqual(In.V512i8(0), In.V512i8(7)));
        hash = Hash.Add(hash, Avx512BW.CompareGreaterThanOrEqual(In.V512i8(11), In.V512i8(18)));
        Check.Result(510, "Avx512BW.CompareGreaterThanOrEqual(Vector512<sbyte>, Vector512<sbyte>)", hash);
    }

    private static void M511()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.CompareGreaterThanOrEqual(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Avx512BW.CompareGreaterThanOrEqual(In.V512u8(11), In.V512u8(18)));
        Check.Result(511, "Avx512BW.CompareGreaterThanOrEqual(Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M512()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.CompareGreaterThanOrEqual(In.V512i16(0), In.V512i16(7)));
        hash = Hash.Add(hash, Avx512BW.CompareGreaterThanOrEqual(In.V512i16(11), In.V512i16(18)));
        Check.Result(512, "Avx512BW.CompareGreaterThanOrEqual(Vector512<short>, Vector512<short>)", hash);
    }

    private static void M513()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.CompareGreaterThanOrEqual(In.V512u16(0), In.V512u16(7)));
        hash = Hash.Add(hash, Avx512BW.CompareGreaterThanOrEqual(In.V512u16(11), In.V512u16(18)));
        Check.Result(513, "Avx512BW.CompareGreaterThanOrEqual(Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M514()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.CompareLessThan(In.V512i8(0), In.V512i8(7)));
        hash = Hash.Add(hash, Avx512BW.CompareLessThan(In.V512i8(11), In.V512i8(18)));
        Check.Result(514, "Avx512BW.CompareLessThan(Vector512<sbyte>, Vector512<sbyte>)", hash);
    }

    private static void M515()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.CompareLessThan(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Avx512BW.CompareLessThan(In.V512u8(11), In.V512u8(18)));
        Check.Result(515, "Avx512BW.CompareLessThan(Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M516()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.CompareLessThan(In.V512i16(0), In.V512i16(7)));
        hash = Hash.Add(hash, Avx512BW.CompareLessThan(In.V512i16(11), In.V512i16(18)));
        Check.Result(516, "Avx512BW.CompareLessThan(Vector512<short>, Vector512<short>)", hash);
    }

    private static void M517()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.CompareLessThan(In.V512u16(0), In.V512u16(7)));
        hash = Hash.Add(hash, Avx512BW.CompareLessThan(In.V512u16(11), In.V512u16(18)));
        Check.Result(517, "Avx512BW.CompareLessThan(Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M518()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.CompareLessThanOrEqual(In.V512i8(0), In.V512i8(7)));
        hash = Hash.Add(hash, Avx512BW.CompareLessThanOrEqual(In.V512i8(11), In.V512i8(18)));
        Check.Result(518, "Avx512BW.CompareLessThanOrEqual(Vector512<sbyte>, Vector512<sbyte>)", hash);
    }

    private static void M519()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.CompareLessThanOrEqual(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Avx512BW.CompareLessThanOrEqual(In.V512u8(11), In.V512u8(18)));
        Check.Result(519, "Avx512BW.CompareLessThanOrEqual(Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M520()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.CompareLessThanOrEqual(In.V512i16(0), In.V512i16(7)));
        hash = Hash.Add(hash, Avx512BW.CompareLessThanOrEqual(In.V512i16(11), In.V512i16(18)));
        Check.Result(520, "Avx512BW.CompareLessThanOrEqual(Vector512<short>, Vector512<short>)", hash);
    }

    private static void M521()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.CompareLessThanOrEqual(In.V512u16(0), In.V512u16(7)));
        hash = Hash.Add(hash, Avx512BW.CompareLessThanOrEqual(In.V512u16(11), In.V512u16(18)));
        Check.Result(521, "Avx512BW.CompareLessThanOrEqual(Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M522()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.CompareNotEqual(In.V512i8(0), In.V512i8(7)));
        hash = Hash.Add(hash, Avx512BW.CompareNotEqual(In.V512i8(11), In.V512i8(18)));
        Check.Result(522, "Avx512BW.CompareNotEqual(Vector512<sbyte>, Vector512<sbyte>)", hash);
    }

    private static void M523()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.CompareNotEqual(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Avx512BW.CompareNotEqual(In.V512u8(11), In.V512u8(18)));
        Check.Result(523, "Avx512BW.CompareNotEqual(Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M524()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.CompareNotEqual(In.V512i16(0), In.V512i16(7)));
        hash = Hash.Add(hash, Avx512BW.CompareNotEqual(In.V512i16(11), In.V512i16(18)));
        Check.Result(524, "Avx512BW.CompareNotEqual(Vector512<short>, Vector512<short>)", hash);
    }

    private static void M525()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.CompareNotEqual(In.V512u16(0), In.V512u16(7)));
        hash = Hash.Add(hash, Avx512BW.CompareNotEqual(In.V512u16(11), In.V512u16(18)));
        Check.Result(525, "Avx512BW.CompareNotEqual(Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M526()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.BlendVariable(In.V512i8(0), In.V512i8(7), In.V512i8(14)));
        hash = Hash.Add(hash, Avx512BW.BlendVariable(In.V512i8(11), In.V512i8(18), In.V512i8(25)));
        Check.Result(526, "Avx512BW.BlendVariable(Vector512<sbyte>, Vector512<sbyte>, Vector512<sbyte>)", hash);
    }

    private static void M527()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.BlendVariable(In.V512u8(0), In.V512u8(7), In.V512u8(14)));
        hash = Hash.Add(hash, Avx512BW.BlendVariable(In.V512u8(11), In.V512u8(18), In.V512u8(25)));
        Check.Result(527, "Avx512BW.BlendVariable(Vector512<byte>, Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M528()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.BlendVariable(In.V512i16(0), In.V512i16(7), In.V512i16(14)));
        hash = Hash.Add(hash, Avx512BW.BlendVariable(In.V512i16(11), In.V512i16(18), In.V512i16(25)));
        Check.Result(528, "Avx512BW.BlendVariable(Vector512<short>, Vector512<short>, Vector512<short>)", hash);
    }

    private static void M529()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.BlendVariable(In.V512u16(0), In.V512u16(7), In.V512u16(14)));
        hash = Hash.Add(hash, Avx512BW.BlendVariable(In.V512u16(11), In.V512u16(18), In.V512u16(25)));
        Check.Result(529, "Avx512BW.BlendVariable(Vector512<ushort>, Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M530()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ShiftLeftLogical(In.V512i16(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx512BW.ShiftLeftLogical(In.V512i16(11), (byte)(Data.U8[21] & 31)));
        Check.Result(530, "Avx512BW.ShiftLeftLogical(Vector512<short>, byte)", hash);
    }

    private static void M531()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ShiftLeftLogical(In.V512i16(0), In.Count128i16(0)));
        hash = Hash.Add(hash, Avx512BW.ShiftLeftLogical(In.V512i16(11), In.Count128i16(1)));
        Check.Result(531, "Avx512BW.ShiftLeftLogical(Vector512<short>, Vector128<short>)", hash);
    }

    private static void M532()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ShiftLeftLogicalVariable(In.V512i16(0), In.Count512u16(0)));
        hash = Hash.Add(hash, Avx512BW.ShiftLeftLogicalVariable(In.V512i16(11), In.Count512u16(1)));
        Check.Result(532, "Avx512BW.ShiftLeftLogicalVariable(Vector512<short>, Vector512<ushort>)", hash);
    }

    private static void M533()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ShiftLeftLogical(In.V512u16(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx512BW.ShiftLeftLogical(In.V512u16(11), (byte)(Data.U8[21] & 31)));
        Check.Result(533, "Avx512BW.ShiftLeftLogical(Vector512<ushort>, byte)", hash);
    }

    private static void M534()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ShiftLeftLogical(In.V512u16(0), In.Count128u16(0)));
        hash = Hash.Add(hash, Avx512BW.ShiftLeftLogical(In.V512u16(11), In.Count128u16(1)));
        Check.Result(534, "Avx512BW.ShiftLeftLogical(Vector512<ushort>, Vector128<ushort>)", hash);
    }

    private static void M535()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ShiftLeftLogicalVariable(In.V512u16(0), In.Count512u16(0)));
        hash = Hash.Add(hash, Avx512BW.ShiftLeftLogicalVariable(In.V512u16(11), In.Count512u16(1)));
        Check.Result(535, "Avx512BW.ShiftLeftLogicalVariable(Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M536()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ShiftRightLogical(In.V512i16(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx512BW.ShiftRightLogical(In.V512i16(11), (byte)(Data.U8[21] & 31)));
        Check.Result(536, "Avx512BW.ShiftRightLogical(Vector512<short>, byte)", hash);
    }

    private static void M537()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ShiftRightLogical(In.V512i16(0), In.Count128i16(0)));
        hash = Hash.Add(hash, Avx512BW.ShiftRightLogical(In.V512i16(11), In.Count128i16(1)));
        Check.Result(537, "Avx512BW.ShiftRightLogical(Vector512<short>, Vector128<short>)", hash);
    }

    private static void M538()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ShiftRightLogicalVariable(In.V512i16(0), In.Count512u16(0)));
        hash = Hash.Add(hash, Avx512BW.ShiftRightLogicalVariable(In.V512i16(11), In.Count512u16(1)));
        Check.Result(538, "Avx512BW.ShiftRightLogicalVariable(Vector512<short>, Vector512<ushort>)", hash);
    }

    private static void M539()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ShiftRightLogical(In.V512u16(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx512BW.ShiftRightLogical(In.V512u16(11), (byte)(Data.U8[21] & 31)));
        Check.Result(539, "Avx512BW.ShiftRightLogical(Vector512<ushort>, byte)", hash);
    }

    private static void M540()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ShiftRightLogical(In.V512u16(0), In.Count128u16(0)));
        hash = Hash.Add(hash, Avx512BW.ShiftRightLogical(In.V512u16(11), In.Count128u16(1)));
        Check.Result(540, "Avx512BW.ShiftRightLogical(Vector512<ushort>, Vector128<ushort>)", hash);
    }

    private static void M541()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ShiftRightLogicalVariable(In.V512u16(0), In.Count512u16(0)));
        hash = Hash.Add(hash, Avx512BW.ShiftRightLogicalVariable(In.V512u16(11), In.Count512u16(1)));
        Check.Result(541, "Avx512BW.ShiftRightLogicalVariable(Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M542()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ShiftRightArithmetic(In.V512i16(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx512BW.ShiftRightArithmetic(In.V512i16(11), (byte)(Data.U8[21] & 31)));
        Check.Result(542, "Avx512BW.ShiftRightArithmetic(Vector512<short>, byte)", hash);
    }

    private static void M543()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ShiftRightArithmetic(In.V512i16(0), In.Count128i16(0)));
        hash = Hash.Add(hash, Avx512BW.ShiftRightArithmetic(In.V512i16(11), In.Count128i16(1)));
        Check.Result(543, "Avx512BW.ShiftRightArithmetic(Vector512<short>, Vector128<short>)", hash);
    }

    private static void M544()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ShiftRightArithmeticVariable(In.V512i16(0), In.Count512u16(0)));
        hash = Hash.Add(hash, Avx512BW.ShiftRightArithmeticVariable(In.V512i16(11), In.Count512u16(1)));
        Check.Result(544, "Avx512BW.ShiftRightArithmeticVariable(Vector512<short>, Vector512<ushort>)", hash);
    }

    private static void M545()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ShiftLeftLogical128BitLane(In.V512i8(0), 3));
        hash = Hash.Add(hash, Avx512BW.ShiftLeftLogical128BitLane(In.V512i8(11), 5));
        Check.Result(545, "Avx512BW.ShiftLeftLogical128BitLane(Vector512<sbyte>, byte)", hash);
    }

    private static void M546()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ShiftRightLogical128BitLane(In.V512i8(0), 3));
        hash = Hash.Add(hash, Avx512BW.ShiftRightLogical128BitLane(In.V512i8(11), 5));
        Check.Result(546, "Avx512BW.ShiftRightLogical128BitLane(Vector512<sbyte>, byte)", hash);
    }

    private static void M547()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.Shuffle(In.V512i8(0), In.V512i8(7)));
        hash = Hash.Add(hash, Avx512BW.Shuffle(In.V512i8(11), In.V512i8(18)));
        Check.Result(547, "Avx512BW.Shuffle(Vector512<sbyte>, Vector512<sbyte>)", hash);
    }

    private static void M548()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.AlignRight(In.V512i8(0), In.V512i8(7), 3));
        hash = Hash.Add(hash, Avx512BW.AlignRight(In.V512i8(11), In.V512i8(18), 5));
        Check.Result(548, "Avx512BW.AlignRight(Vector512<sbyte>, Vector512<sbyte>, byte)", hash);
    }

    private static void M549()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ShiftLeftLogical128BitLane(In.V512u8(0), 3));
        hash = Hash.Add(hash, Avx512BW.ShiftLeftLogical128BitLane(In.V512u8(11), 5));
        Check.Result(549, "Avx512BW.ShiftLeftLogical128BitLane(Vector512<byte>, byte)", hash);
    }

    private static void M550()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ShiftRightLogical128BitLane(In.V512u8(0), 3));
        hash = Hash.Add(hash, Avx512BW.ShiftRightLogical128BitLane(In.V512u8(11), 5));
        Check.Result(550, "Avx512BW.ShiftRightLogical128BitLane(Vector512<byte>, byte)", hash);
    }

    private static void M551()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.Shuffle(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Avx512BW.Shuffle(In.V512u8(11), In.V512u8(18)));
        Check.Result(551, "Avx512BW.Shuffle(Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M552()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.AlignRight(In.V512u8(0), In.V512u8(7), 3));
        hash = Hash.Add(hash, Avx512BW.AlignRight(In.V512u8(11), In.V512u8(18), 5));
        Check.Result(552, "Avx512BW.AlignRight(Vector512<byte>, Vector512<byte>, byte)", hash);
    }

    private static void M553()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ShuffleHigh(In.V512i16(0), 178));
        hash = Hash.Add(hash, Avx512BW.ShuffleHigh(In.V512i16(11), 79));
        Check.Result(553, "Avx512BW.ShuffleHigh(Vector512<short>, byte)", hash);
    }

    private static void M554()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ShuffleLow(In.V512i16(0), 178));
        hash = Hash.Add(hash, Avx512BW.ShuffleLow(In.V512i16(11), 79));
        Check.Result(554, "Avx512BW.ShuffleLow(Vector512<short>, byte)", hash);
    }

    private static void M555()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ShuffleHigh(In.V512u16(0), 178));
        hash = Hash.Add(hash, Avx512BW.ShuffleHigh(In.V512u16(11), 79));
        Check.Result(555, "Avx512BW.ShuffleHigh(Vector512<ushort>, byte)", hash);
    }

    private static void M556()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ShuffleLow(In.V512u16(0), 178));
        hash = Hash.Add(hash, Avx512BW.ShuffleLow(In.V512u16(11), 79));
        Check.Result(556, "Avx512BW.ShuffleLow(Vector512<ushort>, byte)", hash);
    }

    private static void M557()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.SumAbsoluteDifferences(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Avx512BW.SumAbsoluteDifferences(In.V512u8(11), In.V512u8(18)));
        Check.Result(557, "Avx512BW.SumAbsoluteDifferences(Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M558()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.UnpackHigh(In.V512i8(0), In.V512i8(7)));
        hash = Hash.Add(hash, Avx512BW.UnpackHigh(In.V512i8(11), In.V512i8(18)));
        Check.Result(558, "Avx512BW.UnpackHigh(Vector512<sbyte>, Vector512<sbyte>)", hash);
    }

    private static void M559()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.UnpackHigh(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Avx512BW.UnpackHigh(In.V512u8(11), In.V512u8(18)));
        Check.Result(559, "Avx512BW.UnpackHigh(Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M560()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.UnpackHigh(In.V512i16(0), In.V512i16(7)));
        hash = Hash.Add(hash, Avx512BW.UnpackHigh(In.V512i16(11), In.V512i16(18)));
        Check.Result(560, "Avx512BW.UnpackHigh(Vector512<short>, Vector512<short>)", hash);
    }

    private static void M561()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.UnpackHigh(In.V512u16(0), In.V512u16(7)));
        hash = Hash.Add(hash, Avx512BW.UnpackHigh(In.V512u16(11), In.V512u16(18)));
        Check.Result(561, "Avx512BW.UnpackHigh(Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M562()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.UnpackLow(In.V512i8(0), In.V512i8(7)));
        hash = Hash.Add(hash, Avx512BW.UnpackLow(In.V512i8(11), In.V512i8(18)));
        Check.Result(562, "Avx512BW.UnpackLow(Vector512<sbyte>, Vector512<sbyte>)", hash);
    }

    private static void M563()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.UnpackLow(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Avx512BW.UnpackLow(In.V512u8(11), In.V512u8(18)));
        Check.Result(563, "Avx512BW.UnpackLow(Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M564()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.UnpackLow(In.V512i16(0), In.V512i16(7)));
        hash = Hash.Add(hash, Avx512BW.UnpackLow(In.V512i16(11), In.V512i16(18)));
        Check.Result(564, "Avx512BW.UnpackLow(Vector512<short>, Vector512<short>)", hash);
    }

    private static void M565()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.UnpackLow(In.V512u16(0), In.V512u16(7)));
        hash = Hash.Add(hash, Avx512BW.UnpackLow(In.V512u16(11), In.V512u16(18)));
        Check.Result(565, "Avx512BW.UnpackLow(Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M566()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.BroadcastScalarToVector512(In.V128i8(0)));
        hash = Hash.Add(hash, Avx512BW.BroadcastScalarToVector512(In.V128i8(11)));
        Check.Result(566, "Avx512BW.BroadcastScalarToVector512(Vector128<sbyte>)", hash);
    }

    private static void M567()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.BroadcastScalarToVector512(In.V128u8(0)));
        hash = Hash.Add(hash, Avx512BW.BroadcastScalarToVector512(In.V128u8(11)));
        Check.Result(567, "Avx512BW.BroadcastScalarToVector512(Vector128<byte>)", hash);
    }

    private static void M568()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.BroadcastScalarToVector512(In.V128i16(0)));
        hash = Hash.Add(hash, Avx512BW.BroadcastScalarToVector512(In.V128i16(11)));
        Check.Result(568, "Avx512BW.BroadcastScalarToVector512(Vector128<short>)", hash);
    }

    private static void M569()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.BroadcastScalarToVector512(In.V128u16(0)));
        hash = Hash.Add(hash, Avx512BW.BroadcastScalarToVector512(In.V128u16(11)));
        Check.Result(569, "Avx512BW.BroadcastScalarToVector512(Vector128<ushort>)", hash);
    }

    private static void M570()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ConvertToVector512Int16(In.V256i8(0)));
        hash = Hash.Add(hash, Avx512BW.ConvertToVector512Int16(In.V256i8(11)));
        Check.Result(570, "Avx512BW.ConvertToVector512Int16(Vector256<sbyte>)", hash);
    }

    private static void M571()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ConvertToVector512Int16(In.V256u8(0)));
        hash = Hash.Add(hash, Avx512BW.ConvertToVector512Int16(In.V256u8(11)));
        Check.Result(571, "Avx512BW.ConvertToVector512Int16(Vector256<byte>)", hash);
    }

    private static void M572()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ConvertToVector512UInt16(In.V256i8(0)));
        hash = Hash.Add(hash, Avx512BW.ConvertToVector512UInt16(In.V256i8(11)));
        Check.Result(572, "Avx512BW.ConvertToVector512UInt16(Vector256<sbyte>)", hash);
    }

    private static void M573()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ConvertToVector512UInt16(In.V256u8(0)));
        hash = Hash.Add(hash, Avx512BW.ConvertToVector512UInt16(In.V256u8(11)));
        Check.Result(573, "Avx512BW.ConvertToVector512UInt16(Vector256<byte>)", hash);
    }

    private static void M574()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ConvertToVector256Byte(In.V512i16(0)));
        hash = Hash.Add(hash, Avx512BW.ConvertToVector256Byte(In.V512i16(11)));
        Check.Result(574, "Avx512BW.ConvertToVector256Byte(Vector512<short>)", hash);
    }

    private static void M575()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ConvertToVector256Byte(In.V512u16(0)));
        hash = Hash.Add(hash, Avx512BW.ConvertToVector256Byte(In.V512u16(11)));
        Check.Result(575, "Avx512BW.ConvertToVector256Byte(Vector512<ushort>)", hash);
    }

    private static void M576()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ConvertToVector256SByte(In.V512i16(0)));
        hash = Hash.Add(hash, Avx512BW.ConvertToVector256SByte(In.V512i16(11)));
        Check.Result(576, "Avx512BW.ConvertToVector256SByte(Vector512<short>)", hash);
    }

    private static void M577()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ConvertToVector256SByte(In.V512u16(0)));
        hash = Hash.Add(hash, Avx512BW.ConvertToVector256SByte(In.V512u16(11)));
        Check.Result(577, "Avx512BW.ConvertToVector256SByte(Vector512<ushort>)", hash);
    }

    private static void M578()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ConvertToVector256SByteWithSaturation(In.V512i16(0)));
        hash = Hash.Add(hash, Avx512BW.ConvertToVector256SByteWithSaturation(In.V512i16(11)));
        Check.Result(578, "Avx512BW.ConvertToVector256SByteWithSaturation(Vector512<short>)", hash);
    }

    private static void M579()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.ConvertToVector256ByteWithSaturation(In.V512u16(0)));
        hash = Hash.Add(hash, Avx512BW.ConvertToVector256ByteWithSaturation(In.V512u16(11)));
        Check.Result(579, "Avx512BW.ConvertToVector256ByteWithSaturation(Vector512<ushort>)", hash);
    }

    private static void M580()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.PermuteVar32x16(In.V512i16(0), In.V512i16(7)));
        hash = Hash.Add(hash, Avx512BW.PermuteVar32x16(In.V512i16(11), In.V512i16(18)));
        Check.Result(580, "Avx512BW.PermuteVar32x16(Vector512<short>, Vector512<short>)", hash);
    }

    private static void M581()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.PermuteVar32x16(In.V512u16(0), In.V512u16(7)));
        hash = Hash.Add(hash, Avx512BW.PermuteVar32x16(In.V512u16(11), In.V512u16(18)));
        Check.Result(581, "Avx512BW.PermuteVar32x16(Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M582()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.PermuteVar32x16x2(In.V512i16(0), In.V512i16(7), In.V512i16(14)));
        hash = Hash.Add(hash, Avx512BW.PermuteVar32x16x2(In.V512i16(11), In.V512i16(18), In.V512i16(25)));
        Check.Result(582, "Avx512BW.PermuteVar32x16x2(Vector512<short>, Vector512<short>, Vector512<short>)", hash);
    }

    private static void M583()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.PermuteVar32x16x2(In.V512u16(0), In.V512u16(7), In.V512u16(14)));
        hash = Hash.Add(hash, Avx512BW.PermuteVar32x16x2(In.V512u16(11), In.V512u16(18), In.V512u16(25)));
        Check.Result(583, "Avx512BW.PermuteVar32x16x2(Vector512<ushort>, Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M584()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.MoveMask(In.V256u8(0)));
        hash = Hash.Add(hash, Avx512BW.MoveMask(In.V256u8(11)));
        Check.Result(584, "Avx512BW.MoveMask(Vector256<byte>)", hash);
    }

    private static void M585()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.MoveMask(In.V256i8(0)));
        hash = Hash.Add(hash, Avx512BW.MoveMask(In.V256i8(11)));
        Check.Result(585, "Avx512BW.MoveMask(Vector256<sbyte>)", hash);
    }

    private static void M586()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.MoveMask(In.V512u8(0)));
        hash = Hash.Add(hash, Avx512BW.MoveMask(In.V512u8(11)));
        Check.Result(586, "Avx512BW.MoveMask(Vector512<byte>)", hash);
    }

    private static void M587()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.MoveMask(In.V512i16(0)));
        hash = Hash.Add(hash, Avx512BW.MoveMask(In.V512i16(11)));
        Check.Result(587, "Avx512BW.MoveMask(Vector512<short>)", hash);
    }

    private static void M588()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.MoveMask(In.V512i8(0)));
        hash = Hash.Add(hash, Avx512BW.MoveMask(In.V512i8(11)));
        Check.Result(588, "Avx512BW.MoveMask(Vector512<sbyte>)", hash);
    }

    private static void M589()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.MoveMask(In.V512u16(0)));
        hash = Hash.Add(hash, Avx512BW.MoveMask(In.V512u16(11)));
        Check.Result(589, "Avx512BW.MoveMask(Vector512<ushort>)", hash);
    }

    private static void M590()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.SumAbsoluteDifferencesInBlock32(In.V512u8(0), In.V512u8(7), 179));
        hash = Hash.Add(hash, Avx512BW.SumAbsoluteDifferencesInBlock32(In.V512u8(11), In.V512u8(18), 80));
        Check.Result(590, "Avx512BW.SumAbsoluteDifferencesInBlock32(Vector512<byte>, Vector512<byte>, byte)", hash);
    }

    private static void M591()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareEqual(In.V256i8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareEqual(In.V256i8(11), In.V256i8(18)));
        Check.Result(591, "Avx512BW.VL.CompareEqual(Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M592()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareEqual(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareEqual(In.V256u8(11), In.V256u8(18)));
        Check.Result(592, "Avx512BW.VL.CompareEqual(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M593()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareEqual(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareEqual(In.V256i16(11), In.V256i16(18)));
        Check.Result(593, "Avx512BW.VL.CompareEqual(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M594()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareEqual(In.V256u16(0), In.V256u16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareEqual(In.V256u16(11), In.V256u16(18)));
        Check.Result(594, "Avx512BW.VL.CompareEqual(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M595()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThan(In.V256i8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThan(In.V256i8(11), In.V256i8(18)));
        Check.Result(595, "Avx512BW.VL.CompareGreaterThan(Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M596()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThan(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThan(In.V256u8(11), In.V256u8(18)));
        Check.Result(596, "Avx512BW.VL.CompareGreaterThan(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M597()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThan(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThan(In.V256i16(11), In.V256i16(18)));
        Check.Result(597, "Avx512BW.VL.CompareGreaterThan(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M598()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThan(In.V256u16(0), In.V256u16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThan(In.V256u16(11), In.V256u16(18)));
        Check.Result(598, "Avx512BW.VL.CompareGreaterThan(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M599()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThanOrEqual(In.V256i8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThanOrEqual(In.V256i8(11), In.V256i8(18)));
        Check.Result(599, "Avx512BW.VL.CompareGreaterThanOrEqual(Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M600()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThanOrEqual(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThanOrEqual(In.V256u8(11), In.V256u8(18)));
        Check.Result(600, "Avx512BW.VL.CompareGreaterThanOrEqual(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M601()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThanOrEqual(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThanOrEqual(In.V256i16(11), In.V256i16(18)));
        Check.Result(601, "Avx512BW.VL.CompareGreaterThanOrEqual(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M602()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThanOrEqual(In.V256u16(0), In.V256u16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThanOrEqual(In.V256u16(11), In.V256u16(18)));
        Check.Result(602, "Avx512BW.VL.CompareGreaterThanOrEqual(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M603()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThan(In.V256i8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThan(In.V256i8(11), In.V256i8(18)));
        Check.Result(603, "Avx512BW.VL.CompareLessThan(Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M604()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThan(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThan(In.V256u8(11), In.V256u8(18)));
        Check.Result(604, "Avx512BW.VL.CompareLessThan(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M605()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThan(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThan(In.V256i16(11), In.V256i16(18)));
        Check.Result(605, "Avx512BW.VL.CompareLessThan(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M606()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThan(In.V256u16(0), In.V256u16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThan(In.V256u16(11), In.V256u16(18)));
        Check.Result(606, "Avx512BW.VL.CompareLessThan(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M607()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThanOrEqual(In.V256i8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThanOrEqual(In.V256i8(11), In.V256i8(18)));
        Check.Result(607, "Avx512BW.VL.CompareLessThanOrEqual(Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M608()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThanOrEqual(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThanOrEqual(In.V256u8(11), In.V256u8(18)));
        Check.Result(608, "Avx512BW.VL.CompareLessThanOrEqual(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M609()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThanOrEqual(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThanOrEqual(In.V256i16(11), In.V256i16(18)));
        Check.Result(609, "Avx512BW.VL.CompareLessThanOrEqual(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M610()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThanOrEqual(In.V256u16(0), In.V256u16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThanOrEqual(In.V256u16(11), In.V256u16(18)));
        Check.Result(610, "Avx512BW.VL.CompareLessThanOrEqual(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M611()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareNotEqual(In.V256i8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareNotEqual(In.V256i8(11), In.V256i8(18)));
        Check.Result(611, "Avx512BW.VL.CompareNotEqual(Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M612()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareNotEqual(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareNotEqual(In.V256u8(11), In.V256u8(18)));
        Check.Result(612, "Avx512BW.VL.CompareNotEqual(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M613()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareNotEqual(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareNotEqual(In.V256i16(11), In.V256i16(18)));
        Check.Result(613, "Avx512BW.VL.CompareNotEqual(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M614()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareNotEqual(In.V256u16(0), In.V256u16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareNotEqual(In.V256u16(11), In.V256u16(18)));
        Check.Result(614, "Avx512BW.VL.CompareNotEqual(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M615()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.ShiftLeftLogicalVariable(In.V256i16(0), In.Count256u16(0)));
        hash = Hash.Add(hash, Avx512BW.VL.ShiftLeftLogicalVariable(In.V256i16(11), In.Count256u16(1)));
        Check.Result(615, "Avx512BW.VL.ShiftLeftLogicalVariable(Vector256<short>, Vector256<ushort>)", hash);
    }

    private static void M616()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.ShiftLeftLogicalVariable(In.V256u16(0), In.Count256u16(0)));
        hash = Hash.Add(hash, Avx512BW.VL.ShiftLeftLogicalVariable(In.V256u16(11), In.Count256u16(1)));
        Check.Result(616, "Avx512BW.VL.ShiftLeftLogicalVariable(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M617()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.ShiftRightLogicalVariable(In.V256i16(0), In.Count256u16(0)));
        hash = Hash.Add(hash, Avx512BW.VL.ShiftRightLogicalVariable(In.V256i16(11), In.Count256u16(1)));
        Check.Result(617, "Avx512BW.VL.ShiftRightLogicalVariable(Vector256<short>, Vector256<ushort>)", hash);
    }

    private static void M618()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.ShiftRightLogicalVariable(In.V256u16(0), In.Count256u16(0)));
        hash = Hash.Add(hash, Avx512BW.VL.ShiftRightLogicalVariable(In.V256u16(11), In.Count256u16(1)));
        Check.Result(618, "Avx512BW.VL.ShiftRightLogicalVariable(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M619()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.ShiftRightArithmeticVariable(In.V256i16(0), In.Count256u16(0)));
        hash = Hash.Add(hash, Avx512BW.VL.ShiftRightArithmeticVariable(In.V256i16(11), In.Count256u16(1)));
        Check.Result(619, "Avx512BW.VL.ShiftRightArithmeticVariable(Vector256<short>, Vector256<ushort>)", hash);
    }

    private static void M620()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.PermuteVar16x16(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.PermuteVar16x16(In.V256i16(11), In.V256i16(18)));
        Check.Result(620, "Avx512BW.VL.PermuteVar16x16(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M621()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.PermuteVar16x16(In.V256u16(0), In.V256u16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.PermuteVar16x16(In.V256u16(11), In.V256u16(18)));
        Check.Result(621, "Avx512BW.VL.PermuteVar16x16(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M622()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.PermuteVar16x16x2(In.V256i16(0), In.V256i16(7), In.V256i16(14)));
        hash = Hash.Add(hash, Avx512BW.VL.PermuteVar16x16x2(In.V256i16(11), In.V256i16(18), In.V256i16(25)));
        Check.Result(622, "Avx512BW.VL.PermuteVar16x16x2(Vector256<short>, Vector256<short>, Vector256<short>)", hash);
    }

    private static void M623()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.PermuteVar16x16x2(In.V256u16(0), In.V256u16(7), In.V256u16(14)));
        hash = Hash.Add(hash, Avx512BW.VL.PermuteVar16x16x2(In.V256u16(11), In.V256u16(18), In.V256u16(25)));
        Check.Result(623, "Avx512BW.VL.PermuteVar16x16x2(Vector256<ushort>, Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M624()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.ConvertToVector128Byte(In.V256i16(0)));
        hash = Hash.Add(hash, Avx512BW.VL.ConvertToVector128Byte(In.V256i16(11)));
        Check.Result(624, "Avx512BW.VL.ConvertToVector128Byte(Vector256<short>)", hash);
    }

    private static void M625()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.ConvertToVector128Byte(In.V256u16(0)));
        hash = Hash.Add(hash, Avx512BW.VL.ConvertToVector128Byte(In.V256u16(11)));
        Check.Result(625, "Avx512BW.VL.ConvertToVector128Byte(Vector256<ushort>)", hash);
    }

    private static void M626()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.ConvertToVector128SByte(In.V256i16(0)));
        hash = Hash.Add(hash, Avx512BW.VL.ConvertToVector128SByte(In.V256i16(11)));
        Check.Result(626, "Avx512BW.VL.ConvertToVector128SByte(Vector256<short>)", hash);
    }

    private static void M627()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.ConvertToVector128ByteWithSaturation(In.V256u16(0)));
        hash = Hash.Add(hash, Avx512BW.VL.ConvertToVector128ByteWithSaturation(In.V256u16(11)));
        Check.Result(627, "Avx512BW.VL.ConvertToVector128ByteWithSaturation(Vector256<ushort>)", hash);
    }

    private static void M628()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.ConvertToVector128SByteWithSaturation(In.V256i16(0)));
        hash = Hash.Add(hash, Avx512BW.VL.ConvertToVector128SByteWithSaturation(In.V256i16(11)));
        Check.Result(628, "Avx512BW.VL.ConvertToVector128SByteWithSaturation(Vector256<short>)", hash);
    }

    private static void M629()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareEqual(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareEqual(In.V128i8(11), In.V128i8(18)));
        Check.Result(629, "Avx512BW.VL.CompareEqual(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M630()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareEqual(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareEqual(In.V128u8(11), In.V128u8(18)));
        Check.Result(630, "Avx512BW.VL.CompareEqual(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M631()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareEqual(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareEqual(In.V128i16(11), In.V128i16(18)));
        Check.Result(631, "Avx512BW.VL.CompareEqual(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M632()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareEqual(In.V128u16(0), In.V128u16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareEqual(In.V128u16(11), In.V128u16(18)));
        Check.Result(632, "Avx512BW.VL.CompareEqual(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M633()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThan(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThan(In.V128i8(11), In.V128i8(18)));
        Check.Result(633, "Avx512BW.VL.CompareGreaterThan(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M634()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThan(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThan(In.V128u8(11), In.V128u8(18)));
        Check.Result(634, "Avx512BW.VL.CompareGreaterThan(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M635()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThan(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThan(In.V128i16(11), In.V128i16(18)));
        Check.Result(635, "Avx512BW.VL.CompareGreaterThan(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M636()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThan(In.V128u16(0), In.V128u16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThan(In.V128u16(11), In.V128u16(18)));
        Check.Result(636, "Avx512BW.VL.CompareGreaterThan(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M637()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThanOrEqual(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThanOrEqual(In.V128i8(11), In.V128i8(18)));
        Check.Result(637, "Avx512BW.VL.CompareGreaterThanOrEqual(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M638()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThanOrEqual(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThanOrEqual(In.V128u8(11), In.V128u8(18)));
        Check.Result(638, "Avx512BW.VL.CompareGreaterThanOrEqual(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M639()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThanOrEqual(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThanOrEqual(In.V128i16(11), In.V128i16(18)));
        Check.Result(639, "Avx512BW.VL.CompareGreaterThanOrEqual(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M640()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThanOrEqual(In.V128u16(0), In.V128u16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareGreaterThanOrEqual(In.V128u16(11), In.V128u16(18)));
        Check.Result(640, "Avx512BW.VL.CompareGreaterThanOrEqual(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M641()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThan(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThan(In.V128i8(11), In.V128i8(18)));
        Check.Result(641, "Avx512BW.VL.CompareLessThan(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M642()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThan(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThan(In.V128u8(11), In.V128u8(18)));
        Check.Result(642, "Avx512BW.VL.CompareLessThan(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M643()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThan(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThan(In.V128i16(11), In.V128i16(18)));
        Check.Result(643, "Avx512BW.VL.CompareLessThan(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M644()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThan(In.V128u16(0), In.V128u16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThan(In.V128u16(11), In.V128u16(18)));
        Check.Result(644, "Avx512BW.VL.CompareLessThan(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M645()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThanOrEqual(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThanOrEqual(In.V128i8(11), In.V128i8(18)));
        Check.Result(645, "Avx512BW.VL.CompareLessThanOrEqual(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M646()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThanOrEqual(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThanOrEqual(In.V128u8(11), In.V128u8(18)));
        Check.Result(646, "Avx512BW.VL.CompareLessThanOrEqual(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M647()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThanOrEqual(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThanOrEqual(In.V128i16(11), In.V128i16(18)));
        Check.Result(647, "Avx512BW.VL.CompareLessThanOrEqual(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M648()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThanOrEqual(In.V128u16(0), In.V128u16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareLessThanOrEqual(In.V128u16(11), In.V128u16(18)));
        Check.Result(648, "Avx512BW.VL.CompareLessThanOrEqual(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M649()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareNotEqual(In.V128i8(0), In.V128i8(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareNotEqual(In.V128i8(11), In.V128i8(18)));
        Check.Result(649, "Avx512BW.VL.CompareNotEqual(Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M650()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareNotEqual(In.V128u8(0), In.V128u8(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareNotEqual(In.V128u8(11), In.V128u8(18)));
        Check.Result(650, "Avx512BW.VL.CompareNotEqual(Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M651()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareNotEqual(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareNotEqual(In.V128i16(11), In.V128i16(18)));
        Check.Result(651, "Avx512BW.VL.CompareNotEqual(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M652()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.CompareNotEqual(In.V128u16(0), In.V128u16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.CompareNotEqual(In.V128u16(11), In.V128u16(18)));
        Check.Result(652, "Avx512BW.VL.CompareNotEqual(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M653()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.ShiftLeftLogicalVariable(In.V128i16(0), In.Count128u16(0)));
        hash = Hash.Add(hash, Avx512BW.VL.ShiftLeftLogicalVariable(In.V128i16(11), In.Count128u16(1)));
        Check.Result(653, "Avx512BW.VL.ShiftLeftLogicalVariable(Vector128<short>, Vector128<ushort>)", hash);
    }

    private static void M654()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.ShiftLeftLogicalVariable(In.V128u16(0), In.Count128u16(0)));
        hash = Hash.Add(hash, Avx512BW.VL.ShiftLeftLogicalVariable(In.V128u16(11), In.Count128u16(1)));
        Check.Result(654, "Avx512BW.VL.ShiftLeftLogicalVariable(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M655()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.ShiftRightLogicalVariable(In.V128i16(0), In.Count128u16(0)));
        hash = Hash.Add(hash, Avx512BW.VL.ShiftRightLogicalVariable(In.V128i16(11), In.Count128u16(1)));
        Check.Result(655, "Avx512BW.VL.ShiftRightLogicalVariable(Vector128<short>, Vector128<ushort>)", hash);
    }

    private static void M656()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.ShiftRightLogicalVariable(In.V128u16(0), In.Count128u16(0)));
        hash = Hash.Add(hash, Avx512BW.VL.ShiftRightLogicalVariable(In.V128u16(11), In.Count128u16(1)));
        Check.Result(656, "Avx512BW.VL.ShiftRightLogicalVariable(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M657()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.ShiftRightArithmeticVariable(In.V128i16(0), In.Count128u16(0)));
        hash = Hash.Add(hash, Avx512BW.VL.ShiftRightArithmeticVariable(In.V128i16(11), In.Count128u16(1)));
        Check.Result(657, "Avx512BW.VL.ShiftRightArithmeticVariable(Vector128<short>, Vector128<ushort>)", hash);
    }

    private static void M658()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.PermuteVar8x16(In.V128i16(0), In.V128i16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.PermuteVar8x16(In.V128i16(11), In.V128i16(18)));
        Check.Result(658, "Avx512BW.VL.PermuteVar8x16(Vector128<short>, Vector128<short>)", hash);
    }

    private static void M659()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.PermuteVar8x16(In.V128u16(0), In.V128u16(7)));
        hash = Hash.Add(hash, Avx512BW.VL.PermuteVar8x16(In.V128u16(11), In.V128u16(18)));
        Check.Result(659, "Avx512BW.VL.PermuteVar8x16(Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M660()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.PermuteVar8x16x2(In.V128i16(0), In.V128i16(7), In.V128i16(14)));
        hash = Hash.Add(hash, Avx512BW.VL.PermuteVar8x16x2(In.V128i16(11), In.V128i16(18), In.V128i16(25)));
        Check.Result(660, "Avx512BW.VL.PermuteVar8x16x2(Vector128<short>, Vector128<short>, Vector128<short>)", hash);
    }

    private static void M661()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.PermuteVar8x16x2(In.V128u16(0), In.V128u16(7), In.V128u16(14)));
        hash = Hash.Add(hash, Avx512BW.VL.PermuteVar8x16x2(In.V128u16(11), In.V128u16(18), In.V128u16(25)));
        Check.Result(661, "Avx512BW.VL.PermuteVar8x16x2(Vector128<ushort>, Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M662()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.ConvertToVector128Byte(In.V128i16(0)));
        hash = Hash.Add(hash, Avx512BW.VL.ConvertToVector128Byte(In.V128i16(11)));
        Check.Result(662, "Avx512BW.VL.ConvertToVector128Byte(Vector128<short>)", hash);
    }

    private static void M663()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.ConvertToVector128Byte(In.V128u16(0)));
        hash = Hash.Add(hash, Avx512BW.VL.ConvertToVector128Byte(In.V128u16(11)));
        Check.Result(663, "Avx512BW.VL.ConvertToVector128Byte(Vector128<ushort>)", hash);
    }

    private static void M664()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.ConvertToVector128SByte(In.V128i16(0)));
        hash = Hash.Add(hash, Avx512BW.VL.ConvertToVector128SByte(In.V128i16(11)));
        Check.Result(664, "Avx512BW.VL.ConvertToVector128SByte(Vector128<short>)", hash);
    }

    private static void M665()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.ConvertToVector128ByteWithSaturation(In.V128u16(0)));
        hash = Hash.Add(hash, Avx512BW.VL.ConvertToVector128ByteWithSaturation(In.V128u16(11)));
        Check.Result(665, "Avx512BW.VL.ConvertToVector128ByteWithSaturation(Vector128<ushort>)", hash);
    }

    private static void M666()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.ConvertToVector128SByteWithSaturation(In.V128i16(0)));
        hash = Hash.Add(hash, Avx512BW.VL.ConvertToVector128SByteWithSaturation(In.V128i16(11)));
        Check.Result(666, "Avx512BW.VL.ConvertToVector128SByteWithSaturation(Vector128<short>)", hash);
    }

    private static void M667()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.BlendVariable(In.V128u8(0), In.V128u8(7), In.V128u8(14)));
        hash = Hash.Add(hash, Avx512BW.VL.BlendVariable(In.V128u8(11), In.V128u8(18), In.V128u8(25)));
        Check.Result(667, "Avx512BW.VL.BlendVariable(Vector128<byte>, Vector128<byte>, Vector128<byte>)", hash);
    }

    private static void M668()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.BlendVariable(In.V128i16(0), In.V128i16(7), In.V128i16(14)));
        hash = Hash.Add(hash, Avx512BW.VL.BlendVariable(In.V128i16(11), In.V128i16(18), In.V128i16(25)));
        Check.Result(668, "Avx512BW.VL.BlendVariable(Vector128<short>, Vector128<short>, Vector128<short>)", hash);
    }

    private static void M669()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.BlendVariable(In.V128i8(0), In.V128i8(7), In.V128i8(14)));
        hash = Hash.Add(hash, Avx512BW.VL.BlendVariable(In.V128i8(11), In.V128i8(18), In.V128i8(25)));
        Check.Result(669, "Avx512BW.VL.BlendVariable(Vector128<sbyte>, Vector128<sbyte>, Vector128<sbyte>)", hash);
    }

    private static void M670()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.BlendVariable(In.V128u16(0), In.V128u16(7), In.V128u16(14)));
        hash = Hash.Add(hash, Avx512BW.VL.BlendVariable(In.V128u16(11), In.V128u16(18), In.V128u16(25)));
        Check.Result(670, "Avx512BW.VL.BlendVariable(Vector128<ushort>, Vector128<ushort>, Vector128<ushort>)", hash);
    }

    private static void M671()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.BlendVariable(In.V256u8(0), In.V256u8(7), In.V256u8(14)));
        hash = Hash.Add(hash, Avx512BW.VL.BlendVariable(In.V256u8(11), In.V256u8(18), In.V256u8(25)));
        Check.Result(671, "Avx512BW.VL.BlendVariable(Vector256<byte>, Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M672()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.BlendVariable(In.V256i16(0), In.V256i16(7), In.V256i16(14)));
        hash = Hash.Add(hash, Avx512BW.VL.BlendVariable(In.V256i16(11), In.V256i16(18), In.V256i16(25)));
        Check.Result(672, "Avx512BW.VL.BlendVariable(Vector256<short>, Vector256<short>, Vector256<short>)", hash);
    }

    private static void M673()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.BlendVariable(In.V256i8(0), In.V256i8(7), In.V256i8(14)));
        hash = Hash.Add(hash, Avx512BW.VL.BlendVariable(In.V256i8(11), In.V256i8(18), In.V256i8(25)));
        Check.Result(673, "Avx512BW.VL.BlendVariable(Vector256<sbyte>, Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M674()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.BlendVariable(In.V256u16(0), In.V256u16(7), In.V256u16(14)));
        hash = Hash.Add(hash, Avx512BW.VL.BlendVariable(In.V256u16(11), In.V256u16(18), In.V256u16(25)));
        Check.Result(674, "Avx512BW.VL.BlendVariable(Vector256<ushort>, Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M675()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.SumAbsoluteDifferencesInBlock32(In.V128u8(0), In.V128u8(7), 179));
        hash = Hash.Add(hash, Avx512BW.VL.SumAbsoluteDifferencesInBlock32(In.V128u8(11), In.V128u8(18), 80));
        Check.Result(675, "Avx512BW.VL.SumAbsoluteDifferencesInBlock32(Vector128<byte>, Vector128<byte>, byte)", hash);
    }

    private static void M676()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.SumAbsoluteDifferencesInBlock32(In.V256u8(0), In.V256u8(7), 179));
        hash = Hash.Add(hash, Avx512BW.VL.SumAbsoluteDifferencesInBlock32(In.V256u8(11), In.V256u8(18), 80));
        Check.Result(676, "Avx512BW.VL.SumAbsoluteDifferencesInBlock32(Vector256<byte>, Vector256<byte>, byte)", hash);
    }

    private static void M677()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.ConvertToVector128SByte(In.V128u16(0)));
        hash = Hash.Add(hash, Avx512BW.VL.ConvertToVector128SByte(In.V128u16(11)));
        Check.Result(677, "Avx512BW.VL.ConvertToVector128SByte(Vector128<ushort>)", hash);
    }

    private static void M678()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512BW.VL.ConvertToVector128SByte(In.V256u16(0)));
        hash = Hash.Add(hash, Avx512BW.VL.ConvertToVector128SByte(In.V256u16(11)));
        Check.Result(678, "Avx512BW.VL.ConvertToVector128SByte(Vector256<ushort>)", hash);
    }
}

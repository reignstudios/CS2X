// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class Avx2Tests
{
    public static void Run()
    {
        Check.Begin("Avx2", Avx2.IsSupported);
        if (Avx2.IsSupported)
        {
            M178();
            M179();
            M180();
            M181();
            M182();
            M183();
            M184();
            M185();
            M186();
            M187();
            M188();
            M189();
            M190();
            M191();
            M192();
            M193();
            M194();
            M195();
            M196();
            M197();
            M198();
            M199();
            M200();
            M201();
            M202();
            M203();
            M204();
            M205();
            M206();
            M207();
            M208();
            M209();
            M210();
            M211();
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
            M224();
            M225();
            M226();
            M227();
            M228();
            M229();
            M230();
            M231();
            M232();
            M233();
            M234();
            M235();
            M236();
            M237();
            M238();
            M239();
            M240();
            M241();
            M242();
            M243();
            M244();
            M245();
            M246();
            M247();
            M248();
            M249();
            M250();
            M251();
            M252();
            M253();
            M254();
            M255();
            M256();
            M257();
            M258();
            M259();
            M260();
            M261();
            M262();
            M263();
            M264();
            M265();
            M266();
            M267();
            M268();
            M269();
            M270();
            M271();
            M272();
            M273();
            M274();
            M275();
            M276();
            M277();
            M278();
            M279();
            M280();
            M281();
            M282();
            M283();
            M284();
            M285();
            M286();
            M287();
            M288();
            M289();
            M290();
            M291();
            M292();
            M293();
            M294();
            M295();
            M296();
            M297();
            M298();
            M299();
            M300();
            M301();
            M302();
            M303();
            M304();
            M305();
            M306();
            M307();
            M308();
            M309();
            M310();
            M311();
            M312();
            M313();
            M314();
            M315();
            M316();
            M317();
            M318();
            M319();
            M320();
            M321();
            M322();
            M323();
            M324();
            M325();
            M326();
            M327();
            M328();
            M329();
            M330();
            M331();
            M332();
            M333();
            M334();
            M335();
            M336();
            M337();
            M338();
            M339();
            M340();
            M341();
            M342();
            M343();
            M344();
            M345();
            M346();
            M347();
            M348();
            M349();
            M350();
            M351();
            M352();
            M353();
            M354();
            M355();
            M356();
            M357();
            M358();
            M359();
            M360();
            M361();
            M362();
            M363();
            M364();
            M365();
            M366();
            M367();
            M368();
            M369();
            M370();
            M371();
            M372();
            M373();
            M374();
            M375();
            M376();
            M377();
            M378();
            M379();
            M380();
            M381();
            M382();
            M383();
            M384();
            M385();
            M386();
            M387();
            M388();
            M389();
            M390();
            M391();
            M392();
            M393();
            M394();
            M395();
            M396();
            M397();
            M398();
            M399();
            M400();
            M401();
            M402();
            M403();
            M404();
            M405();
            M406();
            M407();
            M408();
            M409();
            M410();
            M411();
            M412();
            M413();
            M414();
            M415();
            M416();
            M417();
            M418();
            M419();
            M420();
            M421();
            M422();
            M423();
            M424();
            M425();
            M426();
            M427();
            M428();
            M429();
            M430();
            M431();
            M432();
            M433();
            M434();
            M435();
            M436();
            M437();
            M438();
            M439();
            M440();
            M441();
            M442();
            M443();
            M444();
            M445();
            M446();
            M447();
            M448();
            M449();
            M450();
            M451();
            M452();
            M453();
            M454();
            M455();
            M456();
            M457();
            M458();
            M459();
            M460();
            M461();
            M462();
        }
        Check.End(285);
    }

    private static void M178()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Abs(In.V256i8(0)));
        hash = Hash.Add(hash, Avx2.Abs(In.V256i8(11)));
        Check.Result(178, "Avx2.Abs(Vector256<sbyte>)", hash);
    }

    private static void M179()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Abs(In.V256i16(0)));
        hash = Hash.Add(hash, Avx2.Abs(In.V256i16(11)));
        Check.Result(179, "Avx2.Abs(Vector256<short>)", hash);
    }

    private static void M180()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Abs(In.V256i32(0)));
        hash = Hash.Add(hash, Avx2.Abs(In.V256i32(11)));
        Check.Result(180, "Avx2.Abs(Vector256<int>)", hash);
    }

    private static void M181()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Add(In.V256i8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx2.Add(In.V256i8(11), In.V256i8(18)));
        Check.Result(181, "Avx2.Add(Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M182()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Add(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx2.Add(In.V256u8(11), In.V256u8(18)));
        Check.Result(182, "Avx2.Add(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M183()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Add(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx2.Add(In.V256i16(11), In.V256i16(18)));
        Check.Result(183, "Avx2.Add(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M184()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Add(In.V256u16(0), In.V256u16(7)));
        hash = Hash.Add(hash, Avx2.Add(In.V256u16(11), In.V256u16(18)));
        Check.Result(184, "Avx2.Add(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M185()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Add(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx2.Add(In.V256i32(11), In.V256i32(18)));
        Check.Result(185, "Avx2.Add(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M186()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Add(In.V256u32(0), In.V256u32(7)));
        hash = Hash.Add(hash, Avx2.Add(In.V256u32(11), In.V256u32(18)));
        Check.Result(186, "Avx2.Add(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M187()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Add(In.V256i64(0), In.V256i64(7)));
        hash = Hash.Add(hash, Avx2.Add(In.V256i64(11), In.V256i64(18)));
        Check.Result(187, "Avx2.Add(Vector256<long>, Vector256<long>)", hash);
    }

    private static void M188()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Add(In.V256u64(0), In.V256u64(7)));
        hash = Hash.Add(hash, Avx2.Add(In.V256u64(11), In.V256u64(18)));
        Check.Result(188, "Avx2.Add(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M189()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Subtract(In.V256i8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx2.Subtract(In.V256i8(11), In.V256i8(18)));
        Check.Result(189, "Avx2.Subtract(Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M190()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Subtract(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx2.Subtract(In.V256u8(11), In.V256u8(18)));
        Check.Result(190, "Avx2.Subtract(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M191()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Subtract(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx2.Subtract(In.V256i16(11), In.V256i16(18)));
        Check.Result(191, "Avx2.Subtract(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M192()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Subtract(In.V256u16(0), In.V256u16(7)));
        hash = Hash.Add(hash, Avx2.Subtract(In.V256u16(11), In.V256u16(18)));
        Check.Result(192, "Avx2.Subtract(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M193()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Subtract(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx2.Subtract(In.V256i32(11), In.V256i32(18)));
        Check.Result(193, "Avx2.Subtract(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M194()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Subtract(In.V256u32(0), In.V256u32(7)));
        hash = Hash.Add(hash, Avx2.Subtract(In.V256u32(11), In.V256u32(18)));
        Check.Result(194, "Avx2.Subtract(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M195()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Subtract(In.V256i64(0), In.V256i64(7)));
        hash = Hash.Add(hash, Avx2.Subtract(In.V256i64(11), In.V256i64(18)));
        Check.Result(195, "Avx2.Subtract(Vector256<long>, Vector256<long>)", hash);
    }

    private static void M196()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Subtract(In.V256u64(0), In.V256u64(7)));
        hash = Hash.Add(hash, Avx2.Subtract(In.V256u64(11), In.V256u64(18)));
        Check.Result(196, "Avx2.Subtract(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M197()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.AddSaturate(In.V256i8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx2.AddSaturate(In.V256i8(11), In.V256i8(18)));
        Check.Result(197, "Avx2.AddSaturate(Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M198()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.AddSaturate(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx2.AddSaturate(In.V256u8(11), In.V256u8(18)));
        Check.Result(198, "Avx2.AddSaturate(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M199()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.AddSaturate(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx2.AddSaturate(In.V256i16(11), In.V256i16(18)));
        Check.Result(199, "Avx2.AddSaturate(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M200()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.AddSaturate(In.V256u16(0), In.V256u16(7)));
        hash = Hash.Add(hash, Avx2.AddSaturate(In.V256u16(11), In.V256u16(18)));
        Check.Result(200, "Avx2.AddSaturate(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M201()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.SubtractSaturate(In.V256i8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx2.SubtractSaturate(In.V256i8(11), In.V256i8(18)));
        Check.Result(201, "Avx2.SubtractSaturate(Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M202()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.SubtractSaturate(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx2.SubtractSaturate(In.V256u8(11), In.V256u8(18)));
        Check.Result(202, "Avx2.SubtractSaturate(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M203()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.SubtractSaturate(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx2.SubtractSaturate(In.V256i16(11), In.V256i16(18)));
        Check.Result(203, "Avx2.SubtractSaturate(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M204()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.SubtractSaturate(In.V256u16(0), In.V256u16(7)));
        hash = Hash.Add(hash, Avx2.SubtractSaturate(In.V256u16(11), In.V256u16(18)));
        Check.Result(204, "Avx2.SubtractSaturate(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M205()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.AlignRight(In.V256i8(0), In.V256i8(7), 3));
        hash = Hash.Add(hash, Avx2.AlignRight(In.V256i8(11), In.V256i8(18), 5));
        Check.Result(205, "Avx2.AlignRight(Vector256<sbyte>, Vector256<sbyte>, byte)", hash);
    }

    private static void M206()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.AlignRight(In.V256u8(0), In.V256u8(7), 3));
        hash = Hash.Add(hash, Avx2.AlignRight(In.V256u8(11), In.V256u8(18), 5));
        Check.Result(206, "Avx2.AlignRight(Vector256<byte>, Vector256<byte>, byte)", hash);
    }

    private static void M207()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.AlignRight(In.V256i16(0), In.V256i16(7), 3));
        hash = Hash.Add(hash, Avx2.AlignRight(In.V256i16(11), In.V256i16(18), 5));
        Check.Result(207, "Avx2.AlignRight(Vector256<short>, Vector256<short>, byte)", hash);
    }

    private static void M208()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.AlignRight(In.V256u16(0), In.V256u16(7), 3));
        hash = Hash.Add(hash, Avx2.AlignRight(In.V256u16(11), In.V256u16(18), 5));
        Check.Result(208, "Avx2.AlignRight(Vector256<ushort>, Vector256<ushort>, byte)", hash);
    }

    private static void M209()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.AlignRight(In.V256i32(0), In.V256i32(7), 3));
        hash = Hash.Add(hash, Avx2.AlignRight(In.V256i32(11), In.V256i32(18), 5));
        Check.Result(209, "Avx2.AlignRight(Vector256<int>, Vector256<int>, byte)", hash);
    }

    private static void M210()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.AlignRight(In.V256u32(0), In.V256u32(7), 3));
        hash = Hash.Add(hash, Avx2.AlignRight(In.V256u32(11), In.V256u32(18), 5));
        Check.Result(210, "Avx2.AlignRight(Vector256<uint>, Vector256<uint>, byte)", hash);
    }

    private static void M211()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.AlignRight(In.V256i64(0), In.V256i64(7), 3));
        hash = Hash.Add(hash, Avx2.AlignRight(In.V256i64(11), In.V256i64(18), 5));
        Check.Result(211, "Avx2.AlignRight(Vector256<long>, Vector256<long>, byte)", hash);
    }

    private static void M212()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.AlignRight(In.V256u64(0), In.V256u64(7), 3));
        hash = Hash.Add(hash, Avx2.AlignRight(In.V256u64(11), In.V256u64(18), 5));
        Check.Result(212, "Avx2.AlignRight(Vector256<ulong>, Vector256<ulong>, byte)", hash);
    }

    private static void M213()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.And(In.V256i8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx2.And(In.V256i8(11), In.V256i8(18)));
        Check.Result(213, "Avx2.And(Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M214()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.And(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx2.And(In.V256u8(11), In.V256u8(18)));
        Check.Result(214, "Avx2.And(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M215()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.And(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx2.And(In.V256i16(11), In.V256i16(18)));
        Check.Result(215, "Avx2.And(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M216()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.And(In.V256u16(0), In.V256u16(7)));
        hash = Hash.Add(hash, Avx2.And(In.V256u16(11), In.V256u16(18)));
        Check.Result(216, "Avx2.And(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M217()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.And(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx2.And(In.V256i32(11), In.V256i32(18)));
        Check.Result(217, "Avx2.And(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M218()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.And(In.V256u32(0), In.V256u32(7)));
        hash = Hash.Add(hash, Avx2.And(In.V256u32(11), In.V256u32(18)));
        Check.Result(218, "Avx2.And(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M219()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.And(In.V256i64(0), In.V256i64(7)));
        hash = Hash.Add(hash, Avx2.And(In.V256i64(11), In.V256i64(18)));
        Check.Result(219, "Avx2.And(Vector256<long>, Vector256<long>)", hash);
    }

    private static void M220()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.And(In.V256u64(0), In.V256u64(7)));
        hash = Hash.Add(hash, Avx2.And(In.V256u64(11), In.V256u64(18)));
        Check.Result(220, "Avx2.And(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M221()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Or(In.V256i8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx2.Or(In.V256i8(11), In.V256i8(18)));
        Check.Result(221, "Avx2.Or(Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M222()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Or(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx2.Or(In.V256u8(11), In.V256u8(18)));
        Check.Result(222, "Avx2.Or(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M223()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Or(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx2.Or(In.V256i16(11), In.V256i16(18)));
        Check.Result(223, "Avx2.Or(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M224()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Or(In.V256u16(0), In.V256u16(7)));
        hash = Hash.Add(hash, Avx2.Or(In.V256u16(11), In.V256u16(18)));
        Check.Result(224, "Avx2.Or(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M225()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Or(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx2.Or(In.V256i32(11), In.V256i32(18)));
        Check.Result(225, "Avx2.Or(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M226()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Or(In.V256u32(0), In.V256u32(7)));
        hash = Hash.Add(hash, Avx2.Or(In.V256u32(11), In.V256u32(18)));
        Check.Result(226, "Avx2.Or(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M227()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Or(In.V256i64(0), In.V256i64(7)));
        hash = Hash.Add(hash, Avx2.Or(In.V256i64(11), In.V256i64(18)));
        Check.Result(227, "Avx2.Or(Vector256<long>, Vector256<long>)", hash);
    }

    private static void M228()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Or(In.V256u64(0), In.V256u64(7)));
        hash = Hash.Add(hash, Avx2.Or(In.V256u64(11), In.V256u64(18)));
        Check.Result(228, "Avx2.Or(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M229()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Xor(In.V256i8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx2.Xor(In.V256i8(11), In.V256i8(18)));
        Check.Result(229, "Avx2.Xor(Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M230()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Xor(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx2.Xor(In.V256u8(11), In.V256u8(18)));
        Check.Result(230, "Avx2.Xor(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M231()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Xor(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx2.Xor(In.V256i16(11), In.V256i16(18)));
        Check.Result(231, "Avx2.Xor(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M232()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Xor(In.V256u16(0), In.V256u16(7)));
        hash = Hash.Add(hash, Avx2.Xor(In.V256u16(11), In.V256u16(18)));
        Check.Result(232, "Avx2.Xor(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M233()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Xor(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx2.Xor(In.V256i32(11), In.V256i32(18)));
        Check.Result(233, "Avx2.Xor(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M234()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Xor(In.V256u32(0), In.V256u32(7)));
        hash = Hash.Add(hash, Avx2.Xor(In.V256u32(11), In.V256u32(18)));
        Check.Result(234, "Avx2.Xor(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M235()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Xor(In.V256i64(0), In.V256i64(7)));
        hash = Hash.Add(hash, Avx2.Xor(In.V256i64(11), In.V256i64(18)));
        Check.Result(235, "Avx2.Xor(Vector256<long>, Vector256<long>)", hash);
    }

    private static void M236()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Xor(In.V256u64(0), In.V256u64(7)));
        hash = Hash.Add(hash, Avx2.Xor(In.V256u64(11), In.V256u64(18)));
        Check.Result(236, "Avx2.Xor(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M237()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.AndNot(In.V256i8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx2.AndNot(In.V256i8(11), In.V256i8(18)));
        Check.Result(237, "Avx2.AndNot(Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M238()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.AndNot(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx2.AndNot(In.V256u8(11), In.V256u8(18)));
        Check.Result(238, "Avx2.AndNot(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M239()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.AndNot(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx2.AndNot(In.V256i16(11), In.V256i16(18)));
        Check.Result(239, "Avx2.AndNot(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M240()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.AndNot(In.V256u16(0), In.V256u16(7)));
        hash = Hash.Add(hash, Avx2.AndNot(In.V256u16(11), In.V256u16(18)));
        Check.Result(240, "Avx2.AndNot(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M241()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.AndNot(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx2.AndNot(In.V256i32(11), In.V256i32(18)));
        Check.Result(241, "Avx2.AndNot(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M242()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.AndNot(In.V256u32(0), In.V256u32(7)));
        hash = Hash.Add(hash, Avx2.AndNot(In.V256u32(11), In.V256u32(18)));
        Check.Result(242, "Avx2.AndNot(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M243()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.AndNot(In.V256i64(0), In.V256i64(7)));
        hash = Hash.Add(hash, Avx2.AndNot(In.V256i64(11), In.V256i64(18)));
        Check.Result(243, "Avx2.AndNot(Vector256<long>, Vector256<long>)", hash);
    }

    private static void M244()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.AndNot(In.V256u64(0), In.V256u64(7)));
        hash = Hash.Add(hash, Avx2.AndNot(In.V256u64(11), In.V256u64(18)));
        Check.Result(244, "Avx2.AndNot(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M245()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Average(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx2.Average(In.V256u8(11), In.V256u8(18)));
        Check.Result(245, "Avx2.Average(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M246()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Average(In.V256u16(0), In.V256u16(7)));
        hash = Hash.Add(hash, Avx2.Average(In.V256u16(11), In.V256u16(18)));
        Check.Result(246, "Avx2.Average(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M247()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Blend(In.V256i16(0), In.V256i16(7), 179));
        hash = Hash.Add(hash, Avx2.Blend(In.V256i16(11), In.V256i16(18), 80));
        Check.Result(247, "Avx2.Blend(Vector256<short>, Vector256<short>, byte)", hash);
    }

    private static void M248()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Blend(In.V256u16(0), In.V256u16(7), 179));
        hash = Hash.Add(hash, Avx2.Blend(In.V256u16(11), In.V256u16(18), 80));
        Check.Result(248, "Avx2.Blend(Vector256<ushort>, Vector256<ushort>, byte)", hash);
    }

    private static void M249()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Blend(In.V256i32(0), In.V256i32(7), 179));
        hash = Hash.Add(hash, Avx2.Blend(In.V256i32(11), In.V256i32(18), 80));
        Check.Result(249, "Avx2.Blend(Vector256<int>, Vector256<int>, byte)", hash);
    }

    private static void M250()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Blend(In.V256u32(0), In.V256u32(7), 179));
        hash = Hash.Add(hash, Avx2.Blend(In.V256u32(11), In.V256u32(18), 80));
        Check.Result(250, "Avx2.Blend(Vector256<uint>, Vector256<uint>, byte)", hash);
    }

    private static void M251()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Blend(In.V128i32(0), In.V128i32(7), 10));
        hash = Hash.Add(hash, Avx2.Blend(In.V128i32(11), In.V128i32(18), 1));
        Check.Result(251, "Avx2.Blend(Vector128<int>, Vector128<int>, byte)", hash);
    }

    private static void M252()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Blend(In.V128u32(0), In.V128u32(7), 10));
        hash = Hash.Add(hash, Avx2.Blend(In.V128u32(11), In.V128u32(18), 1));
        Check.Result(252, "Avx2.Blend(Vector128<uint>, Vector128<uint>, byte)", hash);
    }

    private static void M253()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BlendVariable(In.V256i8(0), In.V256i8(7), In.V256i8(14)));
        hash = Hash.Add(hash, Avx2.BlendVariable(In.V256i8(11), In.V256i8(18), In.V256i8(25)));
        Check.Result(253, "Avx2.BlendVariable(Vector256<sbyte>, Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M254()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BlendVariable(In.V256u8(0), In.V256u8(7), In.V256u8(14)));
        hash = Hash.Add(hash, Avx2.BlendVariable(In.V256u8(11), In.V256u8(18), In.V256u8(25)));
        Check.Result(254, "Avx2.BlendVariable(Vector256<byte>, Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M255()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BlendVariable(In.V256i16(0), In.V256i16(7), In.V256i16(14)));
        hash = Hash.Add(hash, Avx2.BlendVariable(In.V256i16(11), In.V256i16(18), In.V256i16(25)));
        Check.Result(255, "Avx2.BlendVariable(Vector256<short>, Vector256<short>, Vector256<short>)", hash);
    }

    private static void M256()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BlendVariable(In.V256u16(0), In.V256u16(7), In.V256u16(14)));
        hash = Hash.Add(hash, Avx2.BlendVariable(In.V256u16(11), In.V256u16(18), In.V256u16(25)));
        Check.Result(256, "Avx2.BlendVariable(Vector256<ushort>, Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M257()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BlendVariable(In.V256i32(0), In.V256i32(7), In.V256i32(14)));
        hash = Hash.Add(hash, Avx2.BlendVariable(In.V256i32(11), In.V256i32(18), In.V256i32(25)));
        Check.Result(257, "Avx2.BlendVariable(Vector256<int>, Vector256<int>, Vector256<int>)", hash);
    }

    private static void M258()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BlendVariable(In.V256u32(0), In.V256u32(7), In.V256u32(14)));
        hash = Hash.Add(hash, Avx2.BlendVariable(In.V256u32(11), In.V256u32(18), In.V256u32(25)));
        Check.Result(258, "Avx2.BlendVariable(Vector256<uint>, Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M259()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BlendVariable(In.V256i64(0), In.V256i64(7), In.V256i64(14)));
        hash = Hash.Add(hash, Avx2.BlendVariable(In.V256i64(11), In.V256i64(18), In.V256i64(25)));
        Check.Result(259, "Avx2.BlendVariable(Vector256<long>, Vector256<long>, Vector256<long>)", hash);
    }

    private static void M260()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BlendVariable(In.V256u64(0), In.V256u64(7), In.V256u64(14)));
        hash = Hash.Add(hash, Avx2.BlendVariable(In.V256u64(11), In.V256u64(18), In.V256u64(25)));
        Check.Result(260, "Avx2.BlendVariable(Vector256<ulong>, Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M261()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector128(In.V128i8(0)));
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector128(In.V128i8(11)));
        Check.Result(261, "Avx2.BroadcastScalarToVector128(Vector128<sbyte>)", hash);
    }

    private static void M262()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector128(In.V128u8(0)));
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector128(In.V128u8(11)));
        Check.Result(262, "Avx2.BroadcastScalarToVector128(Vector128<byte>)", hash);
    }

    private static void M263()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector128(In.V128i16(0)));
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector128(In.V128i16(11)));
        Check.Result(263, "Avx2.BroadcastScalarToVector128(Vector128<short>)", hash);
    }

    private static void M264()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector128(In.V128u16(0)));
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector128(In.V128u16(11)));
        Check.Result(264, "Avx2.BroadcastScalarToVector128(Vector128<ushort>)", hash);
    }

    private static void M265()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector128(In.V128i32(0)));
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector128(In.V128i32(11)));
        Check.Result(265, "Avx2.BroadcastScalarToVector128(Vector128<int>)", hash);
    }

    private static void M266()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector128(In.V128u32(0)));
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector128(In.V128u32(11)));
        Check.Result(266, "Avx2.BroadcastScalarToVector128(Vector128<uint>)", hash);
    }

    private static void M267()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector128(In.V128i64(0)));
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector128(In.V128i64(11)));
        Check.Result(267, "Avx2.BroadcastScalarToVector128(Vector128<long>)", hash);
    }

    private static void M268()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector128(In.V128u64(0)));
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector128(In.V128u64(11)));
        Check.Result(268, "Avx2.BroadcastScalarToVector128(Vector128<ulong>)", hash);
    }

    private static void M269()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector128(In.V128f32(0)));
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector128(In.V128f32(11)));
        Check.Result(269, "Avx2.BroadcastScalarToVector128(Vector128<float>)", hash);
    }

    private static void M270()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector128(In.V128f64(0)));
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector128(In.V128f64(11)));
        Check.Result(270, "Avx2.BroadcastScalarToVector128(Vector128<double>)", hash);
    }

    private static void M271()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector256(In.V128i8(0)));
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector256(In.V128i8(11)));
        Check.Result(271, "Avx2.BroadcastScalarToVector256(Vector128<sbyte>)", hash);
    }

    private static void M272()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector256(In.V128u8(0)));
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector256(In.V128u8(11)));
        Check.Result(272, "Avx2.BroadcastScalarToVector256(Vector128<byte>)", hash);
    }

    private static void M273()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector256(In.V128i16(0)));
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector256(In.V128i16(11)));
        Check.Result(273, "Avx2.BroadcastScalarToVector256(Vector128<short>)", hash);
    }

    private static void M274()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector256(In.V128u16(0)));
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector256(In.V128u16(11)));
        Check.Result(274, "Avx2.BroadcastScalarToVector256(Vector128<ushort>)", hash);
    }

    private static void M275()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector256(In.V128i32(0)));
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector256(In.V128i32(11)));
        Check.Result(275, "Avx2.BroadcastScalarToVector256(Vector128<int>)", hash);
    }

    private static void M276()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector256(In.V128u32(0)));
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector256(In.V128u32(11)));
        Check.Result(276, "Avx2.BroadcastScalarToVector256(Vector128<uint>)", hash);
    }

    private static void M277()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector256(In.V128i64(0)));
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector256(In.V128i64(11)));
        Check.Result(277, "Avx2.BroadcastScalarToVector256(Vector128<long>)", hash);
    }

    private static void M278()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector256(In.V128u64(0)));
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector256(In.V128u64(11)));
        Check.Result(278, "Avx2.BroadcastScalarToVector256(Vector128<ulong>)", hash);
    }

    private static void M279()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector256(In.V128f32(0)));
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector256(In.V128f32(11)));
        Check.Result(279, "Avx2.BroadcastScalarToVector256(Vector128<float>)", hash);
    }

    private static void M280()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector256(In.V128f64(0)));
        hash = Hash.Add(hash, Avx2.BroadcastScalarToVector256(In.V128f64(11)));
        Check.Result(280, "Avx2.BroadcastScalarToVector256(Vector128<double>)", hash);
    }

    private static void M281()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.CompareEqual(In.V256i8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx2.CompareEqual(In.V256i8(11), In.V256i8(18)));
        Check.Result(281, "Avx2.CompareEqual(Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M282()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.CompareEqual(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx2.CompareEqual(In.V256u8(11), In.V256u8(18)));
        Check.Result(282, "Avx2.CompareEqual(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M283()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.CompareEqual(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx2.CompareEqual(In.V256i16(11), In.V256i16(18)));
        Check.Result(283, "Avx2.CompareEqual(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M284()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.CompareEqual(In.V256u16(0), In.V256u16(7)));
        hash = Hash.Add(hash, Avx2.CompareEqual(In.V256u16(11), In.V256u16(18)));
        Check.Result(284, "Avx2.CompareEqual(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M285()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.CompareEqual(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx2.CompareEqual(In.V256i32(11), In.V256i32(18)));
        Check.Result(285, "Avx2.CompareEqual(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M286()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.CompareEqual(In.V256u32(0), In.V256u32(7)));
        hash = Hash.Add(hash, Avx2.CompareEqual(In.V256u32(11), In.V256u32(18)));
        Check.Result(286, "Avx2.CompareEqual(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M287()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.CompareEqual(In.V256i64(0), In.V256i64(7)));
        hash = Hash.Add(hash, Avx2.CompareEqual(In.V256i64(11), In.V256i64(18)));
        Check.Result(287, "Avx2.CompareEqual(Vector256<long>, Vector256<long>)", hash);
    }

    private static void M288()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.CompareEqual(In.V256u64(0), In.V256u64(7)));
        hash = Hash.Add(hash, Avx2.CompareEqual(In.V256u64(11), In.V256u64(18)));
        Check.Result(288, "Avx2.CompareEqual(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M289()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.CompareGreaterThan(In.V256i8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx2.CompareGreaterThan(In.V256i8(11), In.V256i8(18)));
        Check.Result(289, "Avx2.CompareGreaterThan(Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M290()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.CompareGreaterThan(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx2.CompareGreaterThan(In.V256i16(11), In.V256i16(18)));
        Check.Result(290, "Avx2.CompareGreaterThan(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M291()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.CompareGreaterThan(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx2.CompareGreaterThan(In.V256i32(11), In.V256i32(18)));
        Check.Result(291, "Avx2.CompareGreaterThan(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M292()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.CompareGreaterThan(In.V256i64(0), In.V256i64(7)));
        hash = Hash.Add(hash, Avx2.CompareGreaterThan(In.V256i64(11), In.V256i64(18)));
        Check.Result(292, "Avx2.CompareGreaterThan(Vector256<long>, Vector256<long>)", hash);
    }

    private static void M293()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ConvertToVector256Int16(In.V128i8(0)));
        hash = Hash.Add(hash, Avx2.ConvertToVector256Int16(In.V128i8(11)));
        Check.Result(293, "Avx2.ConvertToVector256Int16(Vector128<sbyte>)", hash);
    }

    private static void M294()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ConvertToVector256Int16(In.V128u8(0)));
        hash = Hash.Add(hash, Avx2.ConvertToVector256Int16(In.V128u8(11)));
        Check.Result(294, "Avx2.ConvertToVector256Int16(Vector128<byte>)", hash);
    }

    private static void M295()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ConvertToVector256Int32(In.V128i8(0)));
        hash = Hash.Add(hash, Avx2.ConvertToVector256Int32(In.V128i8(11)));
        Check.Result(295, "Avx2.ConvertToVector256Int32(Vector128<sbyte>)", hash);
    }

    private static void M296()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ConvertToVector256Int32(In.V128u8(0)));
        hash = Hash.Add(hash, Avx2.ConvertToVector256Int32(In.V128u8(11)));
        Check.Result(296, "Avx2.ConvertToVector256Int32(Vector128<byte>)", hash);
    }

    private static void M297()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ConvertToVector256Int32(In.V128i16(0)));
        hash = Hash.Add(hash, Avx2.ConvertToVector256Int32(In.V128i16(11)));
        Check.Result(297, "Avx2.ConvertToVector256Int32(Vector128<short>)", hash);
    }

    private static void M298()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ConvertToVector256Int32(In.V128u16(0)));
        hash = Hash.Add(hash, Avx2.ConvertToVector256Int32(In.V128u16(11)));
        Check.Result(298, "Avx2.ConvertToVector256Int32(Vector128<ushort>)", hash);
    }

    private static void M299()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ConvertToVector256Int64(In.V128i8(0)));
        hash = Hash.Add(hash, Avx2.ConvertToVector256Int64(In.V128i8(11)));
        Check.Result(299, "Avx2.ConvertToVector256Int64(Vector128<sbyte>)", hash);
    }

    private static void M300()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ConvertToVector256Int64(In.V128u8(0)));
        hash = Hash.Add(hash, Avx2.ConvertToVector256Int64(In.V128u8(11)));
        Check.Result(300, "Avx2.ConvertToVector256Int64(Vector128<byte>)", hash);
    }

    private static void M301()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ConvertToVector256Int64(In.V128i16(0)));
        hash = Hash.Add(hash, Avx2.ConvertToVector256Int64(In.V128i16(11)));
        Check.Result(301, "Avx2.ConvertToVector256Int64(Vector128<short>)", hash);
    }

    private static void M302()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ConvertToVector256Int64(In.V128u16(0)));
        hash = Hash.Add(hash, Avx2.ConvertToVector256Int64(In.V128u16(11)));
        Check.Result(302, "Avx2.ConvertToVector256Int64(Vector128<ushort>)", hash);
    }

    private static void M303()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ConvertToVector256Int64(In.V128i32(0)));
        hash = Hash.Add(hash, Avx2.ConvertToVector256Int64(In.V128i32(11)));
        Check.Result(303, "Avx2.ConvertToVector256Int64(Vector128<int>)", hash);
    }

    private static void M304()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ConvertToVector256Int64(In.V128u32(0)));
        hash = Hash.Add(hash, Avx2.ConvertToVector256Int64(In.V128u32(11)));
        Check.Result(304, "Avx2.ConvertToVector256Int64(Vector128<uint>)", hash);
    }

    private static void M305()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ExtractVector128(In.V256i8(0), 1));
        hash = Hash.Add(hash, Avx2.ExtractVector128(In.V256i8(11), 0));
        Check.Result(305, "Avx2.ExtractVector128(Vector256<sbyte>, byte)", hash);
    }

    private static void M306()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ExtractVector128(In.V256u8(0), 1));
        hash = Hash.Add(hash, Avx2.ExtractVector128(In.V256u8(11), 0));
        Check.Result(306, "Avx2.ExtractVector128(Vector256<byte>, byte)", hash);
    }

    private static void M307()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ExtractVector128(In.V256i16(0), 1));
        hash = Hash.Add(hash, Avx2.ExtractVector128(In.V256i16(11), 0));
        Check.Result(307, "Avx2.ExtractVector128(Vector256<short>, byte)", hash);
    }

    private static void M308()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ExtractVector128(In.V256u16(0), 1));
        hash = Hash.Add(hash, Avx2.ExtractVector128(In.V256u16(11), 0));
        Check.Result(308, "Avx2.ExtractVector128(Vector256<ushort>, byte)", hash);
    }

    private static void M309()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ExtractVector128(In.V256i32(0), 1));
        hash = Hash.Add(hash, Avx2.ExtractVector128(In.V256i32(11), 0));
        Check.Result(309, "Avx2.ExtractVector128(Vector256<int>, byte)", hash);
    }

    private static void M310()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ExtractVector128(In.V256u32(0), 1));
        hash = Hash.Add(hash, Avx2.ExtractVector128(In.V256u32(11), 0));
        Check.Result(310, "Avx2.ExtractVector128(Vector256<uint>, byte)", hash);
    }

    private static void M311()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ExtractVector128(In.V256i64(0), 1));
        hash = Hash.Add(hash, Avx2.ExtractVector128(In.V256i64(11), 0));
        Check.Result(311, "Avx2.ExtractVector128(Vector256<long>, byte)", hash);
    }

    private static void M312()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ExtractVector128(In.V256u64(0), 1));
        hash = Hash.Add(hash, Avx2.ExtractVector128(In.V256u64(11), 0));
        Check.Result(312, "Avx2.ExtractVector128(Vector256<ulong>, byte)", hash);
    }

    private static void M313()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.InsertVector128(In.V256i8(0), In.V128i8(7), 1));
        hash = Hash.Add(hash, Avx2.InsertVector128(In.V256i8(11), In.V128i8(18), 0));
        Check.Result(313, "Avx2.InsertVector128(Vector256<sbyte>, Vector128<sbyte>, byte)", hash);
    }

    private static void M314()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.InsertVector128(In.V256u8(0), In.V128u8(7), 1));
        hash = Hash.Add(hash, Avx2.InsertVector128(In.V256u8(11), In.V128u8(18), 0));
        Check.Result(314, "Avx2.InsertVector128(Vector256<byte>, Vector128<byte>, byte)", hash);
    }

    private static void M315()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.InsertVector128(In.V256i16(0), In.V128i16(7), 1));
        hash = Hash.Add(hash, Avx2.InsertVector128(In.V256i16(11), In.V128i16(18), 0));
        Check.Result(315, "Avx2.InsertVector128(Vector256<short>, Vector128<short>, byte)", hash);
    }

    private static void M316()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.InsertVector128(In.V256u16(0), In.V128u16(7), 1));
        hash = Hash.Add(hash, Avx2.InsertVector128(In.V256u16(11), In.V128u16(18), 0));
        Check.Result(316, "Avx2.InsertVector128(Vector256<ushort>, Vector128<ushort>, byte)", hash);
    }

    private static void M317()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.InsertVector128(In.V256i32(0), In.V128i32(7), 1));
        hash = Hash.Add(hash, Avx2.InsertVector128(In.V256i32(11), In.V128i32(18), 0));
        Check.Result(317, "Avx2.InsertVector128(Vector256<int>, Vector128<int>, byte)", hash);
    }

    private static void M318()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.InsertVector128(In.V256u32(0), In.V128u32(7), 1));
        hash = Hash.Add(hash, Avx2.InsertVector128(In.V256u32(11), In.V128u32(18), 0));
        Check.Result(318, "Avx2.InsertVector128(Vector256<uint>, Vector128<uint>, byte)", hash);
    }

    private static void M319()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.InsertVector128(In.V256i64(0), In.V128i64(7), 1));
        hash = Hash.Add(hash, Avx2.InsertVector128(In.V256i64(11), In.V128i64(18), 0));
        Check.Result(319, "Avx2.InsertVector128(Vector256<long>, Vector128<long>, byte)", hash);
    }

    private static void M320()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.InsertVector128(In.V256u64(0), In.V128u64(7), 1));
        hash = Hash.Add(hash, Avx2.InsertVector128(In.V256u64(11), In.V128u64(18), 0));
        Check.Result(320, "Avx2.InsertVector128(Vector256<ulong>, Vector128<ulong>, byte)", hash);
    }

    private static void M321()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.HorizontalAdd(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx2.HorizontalAdd(In.V256i16(11), In.V256i16(18)));
        Check.Result(321, "Avx2.HorizontalAdd(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M322()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.HorizontalAdd(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx2.HorizontalAdd(In.V256i32(11), In.V256i32(18)));
        Check.Result(322, "Avx2.HorizontalAdd(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M323()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.HorizontalAddSaturate(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx2.HorizontalAddSaturate(In.V256i16(11), In.V256i16(18)));
        Check.Result(323, "Avx2.HorizontalAddSaturate(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M324()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.HorizontalSubtract(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx2.HorizontalSubtract(In.V256i16(11), In.V256i16(18)));
        Check.Result(324, "Avx2.HorizontalSubtract(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M325()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.HorizontalSubtract(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx2.HorizontalSubtract(In.V256i32(11), In.V256i32(18)));
        Check.Result(325, "Avx2.HorizontalSubtract(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M326()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.HorizontalSubtractSaturate(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx2.HorizontalSubtractSaturate(In.V256i16(11), In.V256i16(18)));
        Check.Result(326, "Avx2.HorizontalSubtractSaturate(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M327()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Max(In.V256i8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx2.Max(In.V256i8(11), In.V256i8(18)));
        Check.Result(327, "Avx2.Max(Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M328()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Max(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx2.Max(In.V256u8(11), In.V256u8(18)));
        Check.Result(328, "Avx2.Max(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M329()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Max(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx2.Max(In.V256i16(11), In.V256i16(18)));
        Check.Result(329, "Avx2.Max(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M330()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Max(In.V256u16(0), In.V256u16(7)));
        hash = Hash.Add(hash, Avx2.Max(In.V256u16(11), In.V256u16(18)));
        Check.Result(330, "Avx2.Max(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M331()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Max(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx2.Max(In.V256i32(11), In.V256i32(18)));
        Check.Result(331, "Avx2.Max(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M332()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Max(In.V256u32(0), In.V256u32(7)));
        hash = Hash.Add(hash, Avx2.Max(In.V256u32(11), In.V256u32(18)));
        Check.Result(332, "Avx2.Max(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M333()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Min(In.V256i8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx2.Min(In.V256i8(11), In.V256i8(18)));
        Check.Result(333, "Avx2.Min(Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M334()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Min(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx2.Min(In.V256u8(11), In.V256u8(18)));
        Check.Result(334, "Avx2.Min(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M335()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Min(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx2.Min(In.V256i16(11), In.V256i16(18)));
        Check.Result(335, "Avx2.Min(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M336()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Min(In.V256u16(0), In.V256u16(7)));
        hash = Hash.Add(hash, Avx2.Min(In.V256u16(11), In.V256u16(18)));
        Check.Result(336, "Avx2.Min(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M337()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Min(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx2.Min(In.V256i32(11), In.V256i32(18)));
        Check.Result(337, "Avx2.Min(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M338()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Min(In.V256u32(0), In.V256u32(7)));
        hash = Hash.Add(hash, Avx2.Min(In.V256u32(11), In.V256u32(18)));
        Check.Result(338, "Avx2.Min(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M339()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.MoveMask(In.V256i8(0)));
        hash = Hash.Add(hash, Avx2.MoveMask(In.V256i8(11)));
        Check.Result(339, "Avx2.MoveMask(Vector256<sbyte>)", hash);
    }

    private static void M340()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.MoveMask(In.V256u8(0)));
        hash = Hash.Add(hash, Avx2.MoveMask(In.V256u8(11)));
        Check.Result(340, "Avx2.MoveMask(Vector256<byte>)", hash);
    }

    private static void M341()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Multiply(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx2.Multiply(In.V256i32(11), In.V256i32(18)));
        Check.Result(341, "Avx2.Multiply(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M342()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Multiply(In.V256u32(0), In.V256u32(7)));
        hash = Hash.Add(hash, Avx2.Multiply(In.V256u32(11), In.V256u32(18)));
        Check.Result(342, "Avx2.Multiply(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M343()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.MultiplyHigh(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx2.MultiplyHigh(In.V256i16(11), In.V256i16(18)));
        Check.Result(343, "Avx2.MultiplyHigh(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M344()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.MultiplyHigh(In.V256u16(0), In.V256u16(7)));
        hash = Hash.Add(hash, Avx2.MultiplyHigh(In.V256u16(11), In.V256u16(18)));
        Check.Result(344, "Avx2.MultiplyHigh(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M345()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.MultiplyHighRoundScale(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx2.MultiplyHighRoundScale(In.V256i16(11), In.V256i16(18)));
        Check.Result(345, "Avx2.MultiplyHighRoundScale(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M346()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.MultiplyLow(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx2.MultiplyLow(In.V256i16(11), In.V256i16(18)));
        Check.Result(346, "Avx2.MultiplyLow(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M347()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.MultiplyLow(In.V256u16(0), In.V256u16(7)));
        hash = Hash.Add(hash, Avx2.MultiplyLow(In.V256u16(11), In.V256u16(18)));
        Check.Result(347, "Avx2.MultiplyLow(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M348()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.MultiplyLow(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx2.MultiplyLow(In.V256i32(11), In.V256i32(18)));
        Check.Result(348, "Avx2.MultiplyLow(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M349()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.MultiplyLow(In.V256u32(0), In.V256u32(7)));
        hash = Hash.Add(hash, Avx2.MultiplyLow(In.V256u32(11), In.V256u32(18)));
        Check.Result(349, "Avx2.MultiplyLow(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M350()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.MultiplyAddAdjacent(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx2.MultiplyAddAdjacent(In.V256i16(11), In.V256i16(18)));
        Check.Result(350, "Avx2.MultiplyAddAdjacent(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M351()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.MultiplyAddAdjacent(In.V256u8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx2.MultiplyAddAdjacent(In.V256u8(11), In.V256i8(18)));
        Check.Result(351, "Avx2.MultiplyAddAdjacent(Vector256<byte>, Vector256<sbyte>)", hash);
    }

    private static void M352()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.PackSignedSaturate(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx2.PackSignedSaturate(In.V256i16(11), In.V256i16(18)));
        Check.Result(352, "Avx2.PackSignedSaturate(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M353()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.PackSignedSaturate(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx2.PackSignedSaturate(In.V256i32(11), In.V256i32(18)));
        Check.Result(353, "Avx2.PackSignedSaturate(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M354()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.PackUnsignedSaturate(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx2.PackUnsignedSaturate(In.V256i16(11), In.V256i16(18)));
        Check.Result(354, "Avx2.PackUnsignedSaturate(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M355()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.PackUnsignedSaturate(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx2.PackUnsignedSaturate(In.V256i32(11), In.V256i32(18)));
        Check.Result(355, "Avx2.PackUnsignedSaturate(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M356()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Permute2x128(In.V256i8(0), In.V256i8(7), 179));
        hash = Hash.Add(hash, Avx2.Permute2x128(In.V256i8(11), In.V256i8(18), 80));
        Check.Result(356, "Avx2.Permute2x128(Vector256<sbyte>, Vector256<sbyte>, byte)", hash);
    }

    private static void M357()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Permute2x128(In.V256u8(0), In.V256u8(7), 179));
        hash = Hash.Add(hash, Avx2.Permute2x128(In.V256u8(11), In.V256u8(18), 80));
        Check.Result(357, "Avx2.Permute2x128(Vector256<byte>, Vector256<byte>, byte)", hash);
    }

    private static void M358()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Permute2x128(In.V256i16(0), In.V256i16(7), 179));
        hash = Hash.Add(hash, Avx2.Permute2x128(In.V256i16(11), In.V256i16(18), 80));
        Check.Result(358, "Avx2.Permute2x128(Vector256<short>, Vector256<short>, byte)", hash);
    }

    private static void M359()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Permute2x128(In.V256u16(0), In.V256u16(7), 179));
        hash = Hash.Add(hash, Avx2.Permute2x128(In.V256u16(11), In.V256u16(18), 80));
        Check.Result(359, "Avx2.Permute2x128(Vector256<ushort>, Vector256<ushort>, byte)", hash);
    }

    private static void M360()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Permute2x128(In.V256i32(0), In.V256i32(7), 179));
        hash = Hash.Add(hash, Avx2.Permute2x128(In.V256i32(11), In.V256i32(18), 80));
        Check.Result(360, "Avx2.Permute2x128(Vector256<int>, Vector256<int>, byte)", hash);
    }

    private static void M361()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Permute2x128(In.V256u32(0), In.V256u32(7), 179));
        hash = Hash.Add(hash, Avx2.Permute2x128(In.V256u32(11), In.V256u32(18), 80));
        Check.Result(361, "Avx2.Permute2x128(Vector256<uint>, Vector256<uint>, byte)", hash);
    }

    private static void M362()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Permute2x128(In.V256i64(0), In.V256i64(7), 179));
        hash = Hash.Add(hash, Avx2.Permute2x128(In.V256i64(11), In.V256i64(18), 80));
        Check.Result(362, "Avx2.Permute2x128(Vector256<long>, Vector256<long>, byte)", hash);
    }

    private static void M363()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Permute2x128(In.V256u64(0), In.V256u64(7), 179));
        hash = Hash.Add(hash, Avx2.Permute2x128(In.V256u64(11), In.V256u64(18), 80));
        Check.Result(363, "Avx2.Permute2x128(Vector256<ulong>, Vector256<ulong>, byte)", hash);
    }

    private static void M364()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Permute4x64(In.V256i64(0), 178));
        hash = Hash.Add(hash, Avx2.Permute4x64(In.V256i64(11), 79));
        Check.Result(364, "Avx2.Permute4x64(Vector256<long>, byte)", hash);
    }

    private static void M365()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Permute4x64(In.V256u64(0), 178));
        hash = Hash.Add(hash, Avx2.Permute4x64(In.V256u64(11), 79));
        Check.Result(365, "Avx2.Permute4x64(Vector256<ulong>, byte)", hash);
    }

    private static void M366()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Permute4x64(In.V256f64(0), 178));
        hash = Hash.Add(hash, Avx2.Permute4x64(In.V256f64(11), 79));
        Check.Result(366, "Avx2.Permute4x64(Vector256<double>, byte)", hash);
    }

    private static void M367()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.PermuteVar8x32(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx2.PermuteVar8x32(In.V256i32(11), In.V256i32(18)));
        Check.Result(367, "Avx2.PermuteVar8x32(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M368()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.PermuteVar8x32(In.V256u32(0), In.V256u32(7)));
        hash = Hash.Add(hash, Avx2.PermuteVar8x32(In.V256u32(11), In.V256u32(18)));
        Check.Result(368, "Avx2.PermuteVar8x32(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M369()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.PermuteVar8x32(In.V256f32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx2.PermuteVar8x32(In.V256f32(11), In.V256i32(18)));
        Check.Result(369, "Avx2.PermuteVar8x32(Vector256<float>, Vector256<int>)", hash);
    }

    private static void M370()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical(In.V256i16(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical(In.V256i16(11), (byte)(Data.U8[21] & 31)));
        Check.Result(370, "Avx2.ShiftLeftLogical(Vector256<short>, byte)", hash);
    }

    private static void M371()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical(In.V256i16(0), In.Count128i16(0)));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical(In.V256i16(11), In.Count128i16(1)));
        Check.Result(371, "Avx2.ShiftLeftLogical(Vector256<short>, Vector128<short>)", hash);
    }

    private static void M372()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical(In.V256u16(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical(In.V256u16(11), (byte)(Data.U8[21] & 31)));
        Check.Result(372, "Avx2.ShiftLeftLogical(Vector256<ushort>, byte)", hash);
    }

    private static void M373()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical(In.V256u16(0), In.Count128u16(0)));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical(In.V256u16(11), In.Count128u16(1)));
        Check.Result(373, "Avx2.ShiftLeftLogical(Vector256<ushort>, Vector128<ushort>)", hash);
    }

    private static void M374()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical(In.V256i32(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical(In.V256i32(11), (byte)(Data.U8[21] & 31)));
        Check.Result(374, "Avx2.ShiftLeftLogical(Vector256<int>, byte)", hash);
    }

    private static void M375()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical(In.V256i32(0), In.Count128i32(0)));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical(In.V256i32(11), In.Count128i32(1)));
        Check.Result(375, "Avx2.ShiftLeftLogical(Vector256<int>, Vector128<int>)", hash);
    }

    private static void M376()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical(In.V256u32(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical(In.V256u32(11), (byte)(Data.U8[21] & 31)));
        Check.Result(376, "Avx2.ShiftLeftLogical(Vector256<uint>, byte)", hash);
    }

    private static void M377()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical(In.V256u32(0), In.Count128u32(0)));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical(In.V256u32(11), In.Count128u32(1)));
        Check.Result(377, "Avx2.ShiftLeftLogical(Vector256<uint>, Vector128<uint>)", hash);
    }

    private static void M378()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical(In.V256i64(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical(In.V256i64(11), (byte)(Data.U8[21] & 31)));
        Check.Result(378, "Avx2.ShiftLeftLogical(Vector256<long>, byte)", hash);
    }

    private static void M379()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical(In.V256i64(0), In.Count128i64(0)));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical(In.V256i64(11), In.Count128i64(1)));
        Check.Result(379, "Avx2.ShiftLeftLogical(Vector256<long>, Vector128<long>)", hash);
    }

    private static void M380()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical(In.V256u64(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical(In.V256u64(11), (byte)(Data.U8[21] & 31)));
        Check.Result(380, "Avx2.ShiftLeftLogical(Vector256<ulong>, byte)", hash);
    }

    private static void M381()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical(In.V256u64(0), In.Count128u64(0)));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical(In.V256u64(11), In.Count128u64(1)));
        Check.Result(381, "Avx2.ShiftLeftLogical(Vector256<ulong>, Vector128<ulong>)", hash);
    }

    private static void M382()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogical(In.V256i16(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx2.ShiftRightLogical(In.V256i16(11), (byte)(Data.U8[21] & 31)));
        Check.Result(382, "Avx2.ShiftRightLogical(Vector256<short>, byte)", hash);
    }

    private static void M383()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogical(In.V256i16(0), In.Count128i16(0)));
        hash = Hash.Add(hash, Avx2.ShiftRightLogical(In.V256i16(11), In.Count128i16(1)));
        Check.Result(383, "Avx2.ShiftRightLogical(Vector256<short>, Vector128<short>)", hash);
    }

    private static void M384()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogical(In.V256u16(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx2.ShiftRightLogical(In.V256u16(11), (byte)(Data.U8[21] & 31)));
        Check.Result(384, "Avx2.ShiftRightLogical(Vector256<ushort>, byte)", hash);
    }

    private static void M385()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogical(In.V256u16(0), In.Count128u16(0)));
        hash = Hash.Add(hash, Avx2.ShiftRightLogical(In.V256u16(11), In.Count128u16(1)));
        Check.Result(385, "Avx2.ShiftRightLogical(Vector256<ushort>, Vector128<ushort>)", hash);
    }

    private static void M386()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogical(In.V256i32(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx2.ShiftRightLogical(In.V256i32(11), (byte)(Data.U8[21] & 31)));
        Check.Result(386, "Avx2.ShiftRightLogical(Vector256<int>, byte)", hash);
    }

    private static void M387()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogical(In.V256i32(0), In.Count128i32(0)));
        hash = Hash.Add(hash, Avx2.ShiftRightLogical(In.V256i32(11), In.Count128i32(1)));
        Check.Result(387, "Avx2.ShiftRightLogical(Vector256<int>, Vector128<int>)", hash);
    }

    private static void M388()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogical(In.V256u32(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx2.ShiftRightLogical(In.V256u32(11), (byte)(Data.U8[21] & 31)));
        Check.Result(388, "Avx2.ShiftRightLogical(Vector256<uint>, byte)", hash);
    }

    private static void M389()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogical(In.V256u32(0), In.Count128u32(0)));
        hash = Hash.Add(hash, Avx2.ShiftRightLogical(In.V256u32(11), In.Count128u32(1)));
        Check.Result(389, "Avx2.ShiftRightLogical(Vector256<uint>, Vector128<uint>)", hash);
    }

    private static void M390()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogical(In.V256i64(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx2.ShiftRightLogical(In.V256i64(11), (byte)(Data.U8[21] & 31)));
        Check.Result(390, "Avx2.ShiftRightLogical(Vector256<long>, byte)", hash);
    }

    private static void M391()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogical(In.V256i64(0), In.Count128i64(0)));
        hash = Hash.Add(hash, Avx2.ShiftRightLogical(In.V256i64(11), In.Count128i64(1)));
        Check.Result(391, "Avx2.ShiftRightLogical(Vector256<long>, Vector128<long>)", hash);
    }

    private static void M392()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogical(In.V256u64(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx2.ShiftRightLogical(In.V256u64(11), (byte)(Data.U8[21] & 31)));
        Check.Result(392, "Avx2.ShiftRightLogical(Vector256<ulong>, byte)", hash);
    }

    private static void M393()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogical(In.V256u64(0), In.Count128u64(0)));
        hash = Hash.Add(hash, Avx2.ShiftRightLogical(In.V256u64(11), In.Count128u64(1)));
        Check.Result(393, "Avx2.ShiftRightLogical(Vector256<ulong>, Vector128<ulong>)", hash);
    }

    private static void M394()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightArithmetic(In.V256i16(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx2.ShiftRightArithmetic(In.V256i16(11), (byte)(Data.U8[21] & 31)));
        Check.Result(394, "Avx2.ShiftRightArithmetic(Vector256<short>, byte)", hash);
    }

    private static void M395()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightArithmetic(In.V256i16(0), In.Count128i16(0)));
        hash = Hash.Add(hash, Avx2.ShiftRightArithmetic(In.V256i16(11), In.Count128i16(1)));
        Check.Result(395, "Avx2.ShiftRightArithmetic(Vector256<short>, Vector128<short>)", hash);
    }

    private static void M396()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightArithmetic(In.V256i32(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx2.ShiftRightArithmetic(In.V256i32(11), (byte)(Data.U8[21] & 31)));
        Check.Result(396, "Avx2.ShiftRightArithmetic(Vector256<int>, byte)", hash);
    }

    private static void M397()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightArithmetic(In.V256i32(0), In.Count128i32(0)));
        hash = Hash.Add(hash, Avx2.ShiftRightArithmetic(In.V256i32(11), In.Count128i32(1)));
        Check.Result(397, "Avx2.ShiftRightArithmetic(Vector256<int>, Vector128<int>)", hash);
    }

    private static void M398()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical128BitLane(In.V256i8(0), 3));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical128BitLane(In.V256i8(11), 5));
        Check.Result(398, "Avx2.ShiftLeftLogical128BitLane(Vector256<sbyte>, byte)", hash);
    }

    private static void M399()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical128BitLane(In.V256u8(0), 3));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical128BitLane(In.V256u8(11), 5));
        Check.Result(399, "Avx2.ShiftLeftLogical128BitLane(Vector256<byte>, byte)", hash);
    }

    private static void M400()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical128BitLane(In.V256i16(0), 3));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical128BitLane(In.V256i16(11), 5));
        Check.Result(400, "Avx2.ShiftLeftLogical128BitLane(Vector256<short>, byte)", hash);
    }

    private static void M401()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical128BitLane(In.V256u16(0), 3));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical128BitLane(In.V256u16(11), 5));
        Check.Result(401, "Avx2.ShiftLeftLogical128BitLane(Vector256<ushort>, byte)", hash);
    }

    private static void M402()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical128BitLane(In.V256i32(0), 3));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical128BitLane(In.V256i32(11), 5));
        Check.Result(402, "Avx2.ShiftLeftLogical128BitLane(Vector256<int>, byte)", hash);
    }

    private static void M403()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical128BitLane(In.V256u32(0), 3));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical128BitLane(In.V256u32(11), 5));
        Check.Result(403, "Avx2.ShiftLeftLogical128BitLane(Vector256<uint>, byte)", hash);
    }

    private static void M404()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical128BitLane(In.V256i64(0), 3));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical128BitLane(In.V256i64(11), 5));
        Check.Result(404, "Avx2.ShiftLeftLogical128BitLane(Vector256<long>, byte)", hash);
    }

    private static void M405()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical128BitLane(In.V256u64(0), 3));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogical128BitLane(In.V256u64(11), 5));
        Check.Result(405, "Avx2.ShiftLeftLogical128BitLane(Vector256<ulong>, byte)", hash);
    }

    private static void M406()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogical128BitLane(In.V256i8(0), 3));
        hash = Hash.Add(hash, Avx2.ShiftRightLogical128BitLane(In.V256i8(11), 5));
        Check.Result(406, "Avx2.ShiftRightLogical128BitLane(Vector256<sbyte>, byte)", hash);
    }

    private static void M407()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogical128BitLane(In.V256u8(0), 3));
        hash = Hash.Add(hash, Avx2.ShiftRightLogical128BitLane(In.V256u8(11), 5));
        Check.Result(407, "Avx2.ShiftRightLogical128BitLane(Vector256<byte>, byte)", hash);
    }

    private static void M408()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogical128BitLane(In.V256i16(0), 3));
        hash = Hash.Add(hash, Avx2.ShiftRightLogical128BitLane(In.V256i16(11), 5));
        Check.Result(408, "Avx2.ShiftRightLogical128BitLane(Vector256<short>, byte)", hash);
    }

    private static void M409()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogical128BitLane(In.V256u16(0), 3));
        hash = Hash.Add(hash, Avx2.ShiftRightLogical128BitLane(In.V256u16(11), 5));
        Check.Result(409, "Avx2.ShiftRightLogical128BitLane(Vector256<ushort>, byte)", hash);
    }

    private static void M410()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogical128BitLane(In.V256i32(0), 3));
        hash = Hash.Add(hash, Avx2.ShiftRightLogical128BitLane(In.V256i32(11), 5));
        Check.Result(410, "Avx2.ShiftRightLogical128BitLane(Vector256<int>, byte)", hash);
    }

    private static void M411()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogical128BitLane(In.V256u32(0), 3));
        hash = Hash.Add(hash, Avx2.ShiftRightLogical128BitLane(In.V256u32(11), 5));
        Check.Result(411, "Avx2.ShiftRightLogical128BitLane(Vector256<uint>, byte)", hash);
    }

    private static void M412()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogical128BitLane(In.V256i64(0), 3));
        hash = Hash.Add(hash, Avx2.ShiftRightLogical128BitLane(In.V256i64(11), 5));
        Check.Result(412, "Avx2.ShiftRightLogical128BitLane(Vector256<long>, byte)", hash);
    }

    private static void M413()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogical128BitLane(In.V256u64(0), 3));
        hash = Hash.Add(hash, Avx2.ShiftRightLogical128BitLane(In.V256u64(11), 5));
        Check.Result(413, "Avx2.ShiftRightLogical128BitLane(Vector256<ulong>, byte)", hash);
    }

    private static void M414()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogicalVariable(In.V256i32(0), In.Count256u32(0)));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogicalVariable(In.V256i32(11), In.Count256u32(1)));
        Check.Result(414, "Avx2.ShiftLeftLogicalVariable(Vector256<int>, Vector256<uint>)", hash);
    }

    private static void M415()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogicalVariable(In.V128i32(0), In.Count128u32(0)));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogicalVariable(In.V128i32(11), In.Count128u32(1)));
        Check.Result(415, "Avx2.ShiftLeftLogicalVariable(Vector128<int>, Vector128<uint>)", hash);
    }

    private static void M416()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogicalVariable(In.V256u32(0), In.Count256u32(0)));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogicalVariable(In.V256u32(11), In.Count256u32(1)));
        Check.Result(416, "Avx2.ShiftLeftLogicalVariable(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M417()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogicalVariable(In.V128u32(0), In.Count128u32(0)));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogicalVariable(In.V128u32(11), In.Count128u32(1)));
        Check.Result(417, "Avx2.ShiftLeftLogicalVariable(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M418()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogicalVariable(In.V256i64(0), In.Count256u64(0)));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogicalVariable(In.V256i64(11), In.Count256u64(1)));
        Check.Result(418, "Avx2.ShiftLeftLogicalVariable(Vector256<long>, Vector256<ulong>)", hash);
    }

    private static void M419()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogicalVariable(In.V128i64(0), In.Count128u64(0)));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogicalVariable(In.V128i64(11), In.Count128u64(1)));
        Check.Result(419, "Avx2.ShiftLeftLogicalVariable(Vector128<long>, Vector128<ulong>)", hash);
    }

    private static void M420()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogicalVariable(In.V256u64(0), In.Count256u64(0)));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogicalVariable(In.V256u64(11), In.Count256u64(1)));
        Check.Result(420, "Avx2.ShiftLeftLogicalVariable(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M421()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftLeftLogicalVariable(In.V128u64(0), In.Count128u64(0)));
        hash = Hash.Add(hash, Avx2.ShiftLeftLogicalVariable(In.V128u64(11), In.Count128u64(1)));
        Check.Result(421, "Avx2.ShiftLeftLogicalVariable(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M422()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogicalVariable(In.V256i32(0), In.Count256u32(0)));
        hash = Hash.Add(hash, Avx2.ShiftRightLogicalVariable(In.V256i32(11), In.Count256u32(1)));
        Check.Result(422, "Avx2.ShiftRightLogicalVariable(Vector256<int>, Vector256<uint>)", hash);
    }

    private static void M423()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogicalVariable(In.V128i32(0), In.Count128u32(0)));
        hash = Hash.Add(hash, Avx2.ShiftRightLogicalVariable(In.V128i32(11), In.Count128u32(1)));
        Check.Result(423, "Avx2.ShiftRightLogicalVariable(Vector128<int>, Vector128<uint>)", hash);
    }

    private static void M424()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogicalVariable(In.V256u32(0), In.Count256u32(0)));
        hash = Hash.Add(hash, Avx2.ShiftRightLogicalVariable(In.V256u32(11), In.Count256u32(1)));
        Check.Result(424, "Avx2.ShiftRightLogicalVariable(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M425()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogicalVariable(In.V128u32(0), In.Count128u32(0)));
        hash = Hash.Add(hash, Avx2.ShiftRightLogicalVariable(In.V128u32(11), In.Count128u32(1)));
        Check.Result(425, "Avx2.ShiftRightLogicalVariable(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M426()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogicalVariable(In.V256i64(0), In.Count256u64(0)));
        hash = Hash.Add(hash, Avx2.ShiftRightLogicalVariable(In.V256i64(11), In.Count256u64(1)));
        Check.Result(426, "Avx2.ShiftRightLogicalVariable(Vector256<long>, Vector256<ulong>)", hash);
    }

    private static void M427()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogicalVariable(In.V128i64(0), In.Count128u64(0)));
        hash = Hash.Add(hash, Avx2.ShiftRightLogicalVariable(In.V128i64(11), In.Count128u64(1)));
        Check.Result(427, "Avx2.ShiftRightLogicalVariable(Vector128<long>, Vector128<ulong>)", hash);
    }

    private static void M428()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogicalVariable(In.V256u64(0), In.Count256u64(0)));
        hash = Hash.Add(hash, Avx2.ShiftRightLogicalVariable(In.V256u64(11), In.Count256u64(1)));
        Check.Result(428, "Avx2.ShiftRightLogicalVariable(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M429()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightLogicalVariable(In.V128u64(0), In.Count128u64(0)));
        hash = Hash.Add(hash, Avx2.ShiftRightLogicalVariable(In.V128u64(11), In.Count128u64(1)));
        Check.Result(429, "Avx2.ShiftRightLogicalVariable(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M430()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightArithmeticVariable(In.V256i32(0), In.Count256u32(0)));
        hash = Hash.Add(hash, Avx2.ShiftRightArithmeticVariable(In.V256i32(11), In.Count256u32(1)));
        Check.Result(430, "Avx2.ShiftRightArithmeticVariable(Vector256<int>, Vector256<uint>)", hash);
    }

    private static void M431()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShiftRightArithmeticVariable(In.V128i32(0), In.Count128u32(0)));
        hash = Hash.Add(hash, Avx2.ShiftRightArithmeticVariable(In.V128i32(11), In.Count128u32(1)));
        Check.Result(431, "Avx2.ShiftRightArithmeticVariable(Vector128<int>, Vector128<uint>)", hash);
    }

    private static void M432()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Shuffle(In.V256i8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx2.Shuffle(In.V256i8(11), In.V256i8(18)));
        Check.Result(432, "Avx2.Shuffle(Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M433()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Shuffle(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx2.Shuffle(In.V256u8(11), In.V256u8(18)));
        Check.Result(433, "Avx2.Shuffle(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M434()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Shuffle(In.V256i32(0), 178));
        hash = Hash.Add(hash, Avx2.Shuffle(In.V256i32(11), 79));
        Check.Result(434, "Avx2.Shuffle(Vector256<int>, byte)", hash);
    }

    private static void M435()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Shuffle(In.V256u32(0), 178));
        hash = Hash.Add(hash, Avx2.Shuffle(In.V256u32(11), 79));
        Check.Result(435, "Avx2.Shuffle(Vector256<uint>, byte)", hash);
    }

    private static void M436()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShuffleHigh(In.V256i16(0), 178));
        hash = Hash.Add(hash, Avx2.ShuffleHigh(In.V256i16(11), 79));
        Check.Result(436, "Avx2.ShuffleHigh(Vector256<short>, byte)", hash);
    }

    private static void M437()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShuffleHigh(In.V256u16(0), 178));
        hash = Hash.Add(hash, Avx2.ShuffleHigh(In.V256u16(11), 79));
        Check.Result(437, "Avx2.ShuffleHigh(Vector256<ushort>, byte)", hash);
    }

    private static void M438()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShuffleLow(In.V256i16(0), 178));
        hash = Hash.Add(hash, Avx2.ShuffleLow(In.V256i16(11), 79));
        Check.Result(438, "Avx2.ShuffleLow(Vector256<short>, byte)", hash);
    }

    private static void M439()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ShuffleLow(In.V256u16(0), 178));
        hash = Hash.Add(hash, Avx2.ShuffleLow(In.V256u16(11), 79));
        Check.Result(439, "Avx2.ShuffleLow(Vector256<ushort>, byte)", hash);
    }

    private static void M440()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Sign(In.V256i8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx2.Sign(In.V256i8(11), In.V256i8(18)));
        Check.Result(440, "Avx2.Sign(Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M441()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Sign(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx2.Sign(In.V256i16(11), In.V256i16(18)));
        Check.Result(441, "Avx2.Sign(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M442()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.Sign(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx2.Sign(In.V256i32(11), In.V256i32(18)));
        Check.Result(442, "Avx2.Sign(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M443()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.SumAbsoluteDifferences(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx2.SumAbsoluteDifferences(In.V256u8(11), In.V256u8(18)));
        Check.Result(443, "Avx2.SumAbsoluteDifferences(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M444()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.UnpackHigh(In.V256i8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx2.UnpackHigh(In.V256i8(11), In.V256i8(18)));
        Check.Result(444, "Avx2.UnpackHigh(Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M445()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.UnpackHigh(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx2.UnpackHigh(In.V256u8(11), In.V256u8(18)));
        Check.Result(445, "Avx2.UnpackHigh(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M446()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.UnpackHigh(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx2.UnpackHigh(In.V256i16(11), In.V256i16(18)));
        Check.Result(446, "Avx2.UnpackHigh(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M447()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.UnpackHigh(In.V256u16(0), In.V256u16(7)));
        hash = Hash.Add(hash, Avx2.UnpackHigh(In.V256u16(11), In.V256u16(18)));
        Check.Result(447, "Avx2.UnpackHigh(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M448()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.UnpackHigh(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx2.UnpackHigh(In.V256i32(11), In.V256i32(18)));
        Check.Result(448, "Avx2.UnpackHigh(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M449()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.UnpackHigh(In.V256u32(0), In.V256u32(7)));
        hash = Hash.Add(hash, Avx2.UnpackHigh(In.V256u32(11), In.V256u32(18)));
        Check.Result(449, "Avx2.UnpackHigh(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M450()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.UnpackHigh(In.V256i64(0), In.V256i64(7)));
        hash = Hash.Add(hash, Avx2.UnpackHigh(In.V256i64(11), In.V256i64(18)));
        Check.Result(450, "Avx2.UnpackHigh(Vector256<long>, Vector256<long>)", hash);
    }

    private static void M451()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.UnpackHigh(In.V256u64(0), In.V256u64(7)));
        hash = Hash.Add(hash, Avx2.UnpackHigh(In.V256u64(11), In.V256u64(18)));
        Check.Result(451, "Avx2.UnpackHigh(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M452()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.UnpackLow(In.V256i8(0), In.V256i8(7)));
        hash = Hash.Add(hash, Avx2.UnpackLow(In.V256i8(11), In.V256i8(18)));
        Check.Result(452, "Avx2.UnpackLow(Vector256<sbyte>, Vector256<sbyte>)", hash);
    }

    private static void M453()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.UnpackLow(In.V256u8(0), In.V256u8(7)));
        hash = Hash.Add(hash, Avx2.UnpackLow(In.V256u8(11), In.V256u8(18)));
        Check.Result(453, "Avx2.UnpackLow(Vector256<byte>, Vector256<byte>)", hash);
    }

    private static void M454()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.UnpackLow(In.V256i16(0), In.V256i16(7)));
        hash = Hash.Add(hash, Avx2.UnpackLow(In.V256i16(11), In.V256i16(18)));
        Check.Result(454, "Avx2.UnpackLow(Vector256<short>, Vector256<short>)", hash);
    }

    private static void M455()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.UnpackLow(In.V256u16(0), In.V256u16(7)));
        hash = Hash.Add(hash, Avx2.UnpackLow(In.V256u16(11), In.V256u16(18)));
        Check.Result(455, "Avx2.UnpackLow(Vector256<ushort>, Vector256<ushort>)", hash);
    }

    private static void M456()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.UnpackLow(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx2.UnpackLow(In.V256i32(11), In.V256i32(18)));
        Check.Result(456, "Avx2.UnpackLow(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M457()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.UnpackLow(In.V256u32(0), In.V256u32(7)));
        hash = Hash.Add(hash, Avx2.UnpackLow(In.V256u32(11), In.V256u32(18)));
        Check.Result(457, "Avx2.UnpackLow(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M458()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.UnpackLow(In.V256i64(0), In.V256i64(7)));
        hash = Hash.Add(hash, Avx2.UnpackLow(In.V256i64(11), In.V256i64(18)));
        Check.Result(458, "Avx2.UnpackLow(Vector256<long>, Vector256<long>)", hash);
    }

    private static void M459()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.UnpackLow(In.V256u64(0), In.V256u64(7)));
        hash = Hash.Add(hash, Avx2.UnpackLow(In.V256u64(11), In.V256u64(18)));
        Check.Result(459, "Avx2.UnpackLow(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M460()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ConvertToInt32(In.V256i32(0)));
        hash = Hash.Add(hash, Avx2.ConvertToInt32(In.V256i32(11)));
        Check.Result(460, "Avx2.ConvertToInt32(Vector256<int>)", hash);
    }

    private static void M461()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.ConvertToUInt32(In.V256u32(0)));
        hash = Hash.Add(hash, Avx2.ConvertToUInt32(In.V256u32(11)));
        Check.Result(461, "Avx2.ConvertToUInt32(Vector256<uint>)", hash);
    }

    private static void M462()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx2.MultipleSumAbsoluteDifferences(In.V256u8(0), In.V256u8(7), 179));
        hash = Hash.Add(hash, Avx2.MultipleSumAbsoluteDifferences(In.V256u8(11), In.V256u8(18), 80));
        Check.Result(462, "Avx2.MultipleSumAbsoluteDifferences(Vector256<byte>, Vector256<byte>, byte)", hash);
    }
}

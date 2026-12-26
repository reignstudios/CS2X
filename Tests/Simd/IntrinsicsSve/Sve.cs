// Written by the generator of the intrinsics classes (see Arm/Sve*.cs of the core library).
using System;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;

public static class SveTests
{
    public static void Run()
    {
        Check.Begin("Sve", Sve.IsSupported);
        if (Sve.IsSupported)
        {
            M0();
            M1();
            M2();
            M3();
            M4();
            M5();
            M6();
            M7();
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
            M30();
            M31();
            M32();
            M33();
            M34();
            M35();
            M36();
            M37();
            M38();
            M39();
            M40();
            M41();
            M42();
            M43();
            M44();
            M45();
            M46();
            M47();
            M48();
            M49();
            M50();
            M51();
            M52();
            M53();
            M54();
            M55();
            M56();
            M57();
            M58();
            M59();
            M60();
            M61();
            M62();
            M63();
            M64();
            M65();
            M66();
            M67();
            M68();
            M69();
            M70();
            M71();
            M72();
            M73();
            M74();
            M75();
            M76();
            M77();
            M78();
            M79();
            M80();
            M81();
            M82();
            M83();
            M84();
            M85();
            M86();
            M87();
            M88();
            M89();
            M90();
            M91();
            M92();
            M93();
            M94();
            M95();
            M96();
            M97();
            M98();
            M99();
            M100();
            M101();
            M102();
            M103();
            M104();
            M105();
            M106();
            M107();
            M108();
            M109();
            M110();
            M111();
            M112();
            M113();
            M114();
            M115();
            M116();
            M117();
            M118();
            M119();
            M120();
            M121();
            M122();
            M123();
            M124();
            M125();
            M126();
            M127();
            M128();
            M129();
            M130();
            M131();
            M132();
            M133();
            M134();
            M135();
            M136();
            M137();
            M138();
            M139();
            M140();
            M141();
            M142();
            M143();
            M144();
            M145();
            M146();
            M147();
            M148();
            M149();
            M150();
            M151();
            M152();
            M153();
            M154();
            M155();
            M156();
            M157();
            M158();
            M159();
            M160();
            M161();
            M162();
            M163();
            M164();
            M165();
            M166();
            M167();
            M168();
            M169();
            M170();
            M171();
            M172();
            M173();
            M174();
            M175();
            M176();
            M177();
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
            M679();
            M680();
            M681();
            M682();
            M683();
            M684();
            M685();
            M686();
            M687();
            M688();
            M689();
            M690();
            M691();
            M692();
            M693();
            M694();
            M695();
            M696();
            M697();
            M698();
            M699();
            M700();
            M701();
            M702();
            M703();
            M704();
            M705();
            M706();
            M707();
            M708();
            M709();
            M710();
            M711();
            M712();
            M713();
            M714();
            M715();
            M716();
            M717();
            M718();
            M719();
            M720();
            M721();
            M722();
            M723();
            M724();
            M725();
            M726();
            M727();
            M728();
            M729();
            M730();
            M731();
            M732();
            M733();
            M734();
            M735();
            M736();
            M737();
            M738();
            M739();
            M740();
            M741();
            M742();
            M743();
            M744();
            M745();
            M746();
            M747();
            M748();
            M749();
            M750();
            M751();
            M752();
            M753();
            M754();
            M755();
            M756();
            M757();
            M758();
            M759();
            M760();
            M761();
            M762();
            M763();
            M764();
            M765();
            M766();
            M767();
            M768();
            M769();
            M770();
            M771();
            M772();
            M773();
            M774();
            M775();
            M776();
            M777();
            M778();
            M779();
            M780();
            M781();
            M782();
            M783();
            M784();
            M785();
            M786();
            M787();
            M788();
            M789();
            M790();
            M791();
            M792();
            M793();
            M794();
            M795();
            M796();
            M797();
            M798();
            M799();
            M800();
            M801();
            M802();
            M803();
            M804();
            M805();
            M806();
            M807();
            M808();
            M809();
            M810();
            M811();
            M812();
            M813();
            M814();
            M815();
            M816();
            M817();
            M818();
            M819();
            M820();
            M821();
            M822();
            M823();
            M824();
            M825();
            M826();
            M827();
            M828();
            M829();
            M830();
            M831();
            M832();
            M833();
            M834();
            M835();
            M836();
            M837();
            M838();
            M839();
            M840();
            M841();
            M842();
            M843();
            M844();
            M845();
            M846();
            M847();
            M848();
            M849();
            M850();
            M851();
            M852();
            M853();
            M854();
            M855();
            M856();
            M857();
            M858();
            M859();
            M860();
            M861();
            M862();
            M863();
            M864();
            M865();
            M866();
            M867();
            M868();
            M869();
            M870();
            M871();
            M872();
            M873();
            M874();
            M875();
            M876();
            M877();
            M878();
            M879();
            M880();
            M881();
            M882();
            M883();
            M884();
            M885();
            M886();
            M887();
            M888();
            M889();
            M890();
            M891();
            M892();
            M893();
            M894();
            M895();
            M896();
            M897();
            M898();
            M899();
            M900();
            M901();
            M902();
            M903();
            M904();
            M905();
            M906();
            M907();
            M908();
            M909();
            M910();
            M911();
            M912();
            M913();
            M914();
            M915();
            M916();
            M917();
            M918();
            M919();
            M920();
            M921();
            M922();
            M923();
            M924();
            M925();
            M926();
            M927();
            M928();
            M929();
            M930();
            M931();
            M932();
            M933();
            M934();
            M935();
            M936();
            M937();
            M938();
            M939();
            M940();
            M941();
            M942();
            M943();
            M944();
            M945();
            M946();
            M947();
            M948();
            M949();
            M950();
            M951();
            M952();
            M953();
            M954();
            M955();
            M956();
            M957();
            M958();
            M959();
            M960();
            M961();
            M962();
            M963();
            M964();
            M965();
            M966();
            M967();
            M968();
            M969();
            M970();
            M971();
            M972();
            M973();
            M974();
            M975();
            M976();
            M977();
            M978();
            M979();
            M980();
            M981();
            M982();
            M983();
            M984();
            M985();
            M986();
            M987();
            M988();
            M989();
            M990();
            M991();
            M992();
            M993();
            M994();
            M995();
            M996();
            M997();
            M998();
            M999();
            M1000();
            M1001();
            M1002();
            M1003();
            M1004();
            M1005();
            M1006();
            M1007();
            M1008();
            M1009();
            M1010();
            M1011();
            M1012();
            M1013();
            M1014();
            M1015();
            M1016();
            M1017();
            M1018();
            M1019();
            M1020();
            M1021();
            M1022();
            M1023();
            M1024();
            M1025();
            M1026();
            M1027();
            M1028();
            M1029();
            M1030();
            M1031();
            M1032();
            M1033();
            M1034();
            M1035();
            M1036();
            M1037();
            M1038();
            M1039();
            M1040();
            M1041();
            M1042();
            M1043();
            M1044();
            M1045();
            M1046();
            M1047();
            M1048();
            M1049();
            M1050();
            M1051();
            M1052();
            M1053();
            M1054();
            M1055();
            M1056();
            M1057();
            M1058();
            M1059();
            M1060();
            M1061();
            M1062();
        }
        Check.End(1063);
    }

    private static void M0()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AbsoluteCompareGreaterThan(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.AbsoluteCompareGreaterThan(In.Vf64(11), In.Vf64(18)));
        Check.Result(0, "Sve.AbsoluteCompareGreaterThan(Vector<double>, Vector<double>)", hash);
    }

    private static void M1()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AbsoluteCompareGreaterThan(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.AbsoluteCompareGreaterThan(In.Vf32(11), In.Vf32(18)));
        Check.Result(1, "Sve.AbsoluteCompareGreaterThan(Vector<float>, Vector<float>)", hash);
    }

    private static void M2()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AbsoluteCompareGreaterThanOrEqual(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.AbsoluteCompareGreaterThanOrEqual(In.Vf64(11), In.Vf64(18)));
        Check.Result(2, "Sve.AbsoluteCompareGreaterThanOrEqual(Vector<double>, Vector<double>)", hash);
    }

    private static void M3()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AbsoluteCompareGreaterThanOrEqual(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.AbsoluteCompareGreaterThanOrEqual(In.Vf32(11), In.Vf32(18)));
        Check.Result(3, "Sve.AbsoluteCompareGreaterThanOrEqual(Vector<float>, Vector<float>)", hash);
    }

    private static void M4()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AbsoluteCompareLessThan(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.AbsoluteCompareLessThan(In.Vf64(11), In.Vf64(18)));
        Check.Result(4, "Sve.AbsoluteCompareLessThan(Vector<double>, Vector<double>)", hash);
    }

    private static void M5()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AbsoluteCompareLessThan(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.AbsoluteCompareLessThan(In.Vf32(11), In.Vf32(18)));
        Check.Result(5, "Sve.AbsoluteCompareLessThan(Vector<float>, Vector<float>)", hash);
    }

    private static void M6()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AbsoluteCompareLessThanOrEqual(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.AbsoluteCompareLessThanOrEqual(In.Vf64(11), In.Vf64(18)));
        Check.Result(6, "Sve.AbsoluteCompareLessThanOrEqual(Vector<double>, Vector<double>)", hash);
    }

    private static void M7()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AbsoluteCompareLessThanOrEqual(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.AbsoluteCompareLessThanOrEqual(In.Vf32(11), In.Vf32(18)));
        Check.Result(7, "Sve.AbsoluteCompareLessThanOrEqual(Vector<float>, Vector<float>)", hash);
    }

    private static void M8()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AddRotateComplex(In.Vf64(0), In.Vf64(7), 1));
        hash = Hash.Add(hash, Sve.AddRotateComplex(In.Vf64(11), In.Vf64(18), 1));
        Check.Result(8, "Sve.AddRotateComplex(Vector<double>, Vector<double>, byte)", hash);
    }

    private static void M9()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AddRotateComplex(In.Vf32(0), In.Vf32(7), 1));
        hash = Hash.Add(hash, Sve.AddRotateComplex(In.Vf32(11), In.Vf32(18), 1));
        Check.Result(9, "Sve.AddRotateComplex(Vector<float>, Vector<float>, byte)", hash);
    }

    private static void M10()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.BooleanNot(In.Vu8(0)));
        hash = Hash.Add(hash, Sve.BooleanNot(In.Vu8(11)));
        Check.Result(10, "Sve.BooleanNot(Vector<byte>)", hash);
    }

    private static void M11()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.BooleanNot(In.Vi32(0)));
        hash = Hash.Add(hash, Sve.BooleanNot(In.Vi32(11)));
        Check.Result(11, "Sve.BooleanNot(Vector<int>)", hash);
    }

    private static void M12()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.BooleanNot(In.Vi64(0)));
        hash = Hash.Add(hash, Sve.BooleanNot(In.Vi64(11)));
        Check.Result(12, "Sve.BooleanNot(Vector<long>)", hash);
    }

    private static void M13()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.BooleanNot(In.Vi8(0)));
        hash = Hash.Add(hash, Sve.BooleanNot(In.Vi8(11)));
        Check.Result(13, "Sve.BooleanNot(Vector<sbyte>)", hash);
    }

    private static void M14()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.BooleanNot(In.Vi16(0)));
        hash = Hash.Add(hash, Sve.BooleanNot(In.Vi16(11)));
        Check.Result(14, "Sve.BooleanNot(Vector<short>)", hash);
    }

    private static void M15()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.BooleanNot(In.Vu32(0)));
        hash = Hash.Add(hash, Sve.BooleanNot(In.Vu32(11)));
        Check.Result(15, "Sve.BooleanNot(Vector<uint>)", hash);
    }

    private static void M16()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.BooleanNot(In.Vu64(0)));
        hash = Hash.Add(hash, Sve.BooleanNot(In.Vu64(11)));
        Check.Result(16, "Sve.BooleanNot(Vector<ulong>)", hash);
    }

    private static void M17()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.BooleanNot(In.Vu16(0)));
        hash = Hash.Add(hash, Sve.BooleanNot(In.Vu16(11)));
        Check.Result(17, "Sve.BooleanNot(Vector<ushort>)", hash);
    }

    private static void M18()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Compute16BitAddresses(In.Vu32(0), In.Counti32(1)));
        hash = Hash.Add(hash, Sve.Compute16BitAddresses(In.Vu32(11), In.Counti32(17)));
        Check.Result(18, "Sve.Compute16BitAddresses(Vector<uint>, Vector<int>)", hash);
    }

    private static void M19()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Compute16BitAddresses(In.Vu32(0), In.Countu32(1)));
        hash = Hash.Add(hash, Sve.Compute16BitAddresses(In.Vu32(11), In.Countu32(17)));
        Check.Result(19, "Sve.Compute16BitAddresses(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M20()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Compute16BitAddresses(In.Vu64(0), In.Counti64(1)));
        hash = Hash.Add(hash, Sve.Compute16BitAddresses(In.Vu64(11), In.Counti64(17)));
        Check.Result(20, "Sve.Compute16BitAddresses(Vector<ulong>, Vector<long>)", hash);
    }

    private static void M21()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Compute16BitAddresses(In.Vu64(0), In.Countu64(1)));
        hash = Hash.Add(hash, Sve.Compute16BitAddresses(In.Vu64(11), In.Countu64(17)));
        Check.Result(21, "Sve.Compute16BitAddresses(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M22()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Compute32BitAddresses(In.Vu32(0), In.Counti32(1)));
        hash = Hash.Add(hash, Sve.Compute32BitAddresses(In.Vu32(11), In.Counti32(17)));
        Check.Result(22, "Sve.Compute32BitAddresses(Vector<uint>, Vector<int>)", hash);
    }

    private static void M23()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Compute32BitAddresses(In.Vu32(0), In.Countu32(1)));
        hash = Hash.Add(hash, Sve.Compute32BitAddresses(In.Vu32(11), In.Countu32(17)));
        Check.Result(23, "Sve.Compute32BitAddresses(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M24()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Compute32BitAddresses(In.Vu64(0), In.Counti64(1)));
        hash = Hash.Add(hash, Sve.Compute32BitAddresses(In.Vu64(11), In.Counti64(17)));
        Check.Result(24, "Sve.Compute32BitAddresses(Vector<ulong>, Vector<long>)", hash);
    }

    private static void M25()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Compute32BitAddresses(In.Vu64(0), In.Countu64(1)));
        hash = Hash.Add(hash, Sve.Compute32BitAddresses(In.Vu64(11), In.Countu64(17)));
        Check.Result(25, "Sve.Compute32BitAddresses(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M26()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Compute64BitAddresses(In.Vu32(0), In.Counti32(1)));
        hash = Hash.Add(hash, Sve.Compute64BitAddresses(In.Vu32(11), In.Counti32(17)));
        Check.Result(26, "Sve.Compute64BitAddresses(Vector<uint>, Vector<int>)", hash);
    }

    private static void M27()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Compute64BitAddresses(In.Vu32(0), In.Countu32(1)));
        hash = Hash.Add(hash, Sve.Compute64BitAddresses(In.Vu32(11), In.Countu32(17)));
        Check.Result(27, "Sve.Compute64BitAddresses(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M28()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Compute64BitAddresses(In.Vu64(0), In.Counti64(1)));
        hash = Hash.Add(hash, Sve.Compute64BitAddresses(In.Vu64(11), In.Counti64(17)));
        Check.Result(28, "Sve.Compute64BitAddresses(Vector<ulong>, Vector<long>)", hash);
    }

    private static void M29()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Compute64BitAddresses(In.Vu64(0), In.Countu64(1)));
        hash = Hash.Add(hash, Sve.Compute64BitAddresses(In.Vu64(11), In.Countu64(17)));
        Check.Result(29, "Sve.Compute64BitAddresses(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M30()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Compute8BitAddresses(In.Vu32(0), In.Counti32(1)));
        hash = Hash.Add(hash, Sve.Compute8BitAddresses(In.Vu32(11), In.Counti32(17)));
        Check.Result(30, "Sve.Compute8BitAddresses(Vector<uint>, Vector<int>)", hash);
    }

    private static void M31()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Compute8BitAddresses(In.Vu32(0), In.Countu32(1)));
        hash = Hash.Add(hash, Sve.Compute8BitAddresses(In.Vu32(11), In.Countu32(17)));
        Check.Result(31, "Sve.Compute8BitAddresses(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M32()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Compute8BitAddresses(In.Vu64(0), In.Counti64(1)));
        hash = Hash.Add(hash, Sve.Compute8BitAddresses(In.Vu64(11), In.Counti64(17)));
        Check.Result(32, "Sve.Compute8BitAddresses(Vector<ulong>, Vector<long>)", hash);
    }

    private static void M33()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Compute8BitAddresses(In.Vu64(0), In.Countu64(1)));
        hash = Hash.Add(hash, Sve.Compute8BitAddresses(In.Vu64(11), In.Countu64(17)));
        Check.Result(33, "Sve.Compute8BitAddresses(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M34()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Masku8(0), In.Vu8(7), In.Vu8(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Masku8(16), In.Vu8(18), In.Vu8(25)));
        Check.Result(34, "Sve.ConditionalExtractAfterLastActiveElement(Vector<byte>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M35()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Masku8(0), Data.U8[10], In.Vu8(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Masku8(16), Data.U8[21], In.Vu8(25)));
        Check.Result(35, "Sve.ConditionalExtractAfterLastActiveElement(Vector<byte>, byte, Vector<byte>)", hash);
    }

    private static void M36()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Maskf64(0), In.Vf64(7), In.Vf64(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Maskf64(16), In.Vf64(18), In.Vf64(25)));
        Check.Result(36, "Sve.ConditionalExtractAfterLastActiveElement(Vector<double>, Vector<double>, Vector<double>)", hash);
    }

    private static void M37()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Maskf64(0), Data.F64[10], In.Vf64(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Maskf64(16), Data.F64[21], In.Vf64(25)));
        Check.Result(37, "Sve.ConditionalExtractAfterLastActiveElement(Vector<double>, double, Vector<double>)", hash);
    }

    private static void M38()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Maskf32(0), In.Vf32(7), In.Vf32(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Maskf32(16), In.Vf32(18), In.Vf32(25)));
        Check.Result(38, "Sve.ConditionalExtractAfterLastActiveElement(Vector<float>, Vector<float>, Vector<float>)", hash);
    }

    private static void M39()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Maskf32(0), Data.F32[10], In.Vf32(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Maskf32(16), Data.F32[21], In.Vf32(25)));
        Check.Result(39, "Sve.ConditionalExtractAfterLastActiveElement(Vector<float>, float, Vector<float>)", hash);
    }

    private static void M40()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Maski32(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Maski32(16), In.Vi32(18), In.Vi32(25)));
        Check.Result(40, "Sve.ConditionalExtractAfterLastActiveElement(Vector<int>, Vector<int>, Vector<int>)", hash);
    }

    private static void M41()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Maski32(0), Data.I32[10], In.Vi32(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Maski32(16), Data.I32[21], In.Vi32(25)));
        Check.Result(41, "Sve.ConditionalExtractAfterLastActiveElement(Vector<int>, int, Vector<int>)", hash);
    }

    private static void M42()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Maski64(0), In.Vi64(7), In.Vi64(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Maski64(16), In.Vi64(18), In.Vi64(25)));
        Check.Result(42, "Sve.ConditionalExtractAfterLastActiveElement(Vector<long>, Vector<long>, Vector<long>)", hash);
    }

    private static void M43()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Maski64(0), Data.I64[10], In.Vi64(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Maski64(16), Data.I64[21], In.Vi64(25)));
        Check.Result(43, "Sve.ConditionalExtractAfterLastActiveElement(Vector<long>, long, Vector<long>)", hash);
    }

    private static void M44()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Maski8(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Maski8(16), In.Vi8(18), In.Vi8(25)));
        Check.Result(44, "Sve.ConditionalExtractAfterLastActiveElement(Vector<sbyte>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M45()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Maski8(0), Data.I8[10], In.Vi8(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Maski8(16), Data.I8[21], In.Vi8(25)));
        Check.Result(45, "Sve.ConditionalExtractAfterLastActiveElement(Vector<sbyte>, sbyte, Vector<sbyte>)", hash);
    }

    private static void M46()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Maski16(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Maski16(16), In.Vi16(18), In.Vi16(25)));
        Check.Result(46, "Sve.ConditionalExtractAfterLastActiveElement(Vector<short>, Vector<short>, Vector<short>)", hash);
    }

    private static void M47()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Maski16(0), Data.I16[10], In.Vi16(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Maski16(16), Data.I16[21], In.Vi16(25)));
        Check.Result(47, "Sve.ConditionalExtractAfterLastActiveElement(Vector<short>, short, Vector<short>)", hash);
    }

    private static void M48()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Masku32(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Masku32(16), In.Vu32(18), In.Vu32(25)));
        Check.Result(48, "Sve.ConditionalExtractAfterLastActiveElement(Vector<uint>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M49()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Masku32(0), Data.U32[10], In.Vu32(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Masku32(16), Data.U32[21], In.Vu32(25)));
        Check.Result(49, "Sve.ConditionalExtractAfterLastActiveElement(Vector<uint>, uint, Vector<uint>)", hash);
    }

    private static void M50()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Masku64(0), In.Vu64(7), In.Vu64(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Masku64(16), In.Vu64(18), In.Vu64(25)));
        Check.Result(50, "Sve.ConditionalExtractAfterLastActiveElement(Vector<ulong>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M51()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Masku64(0), Data.U64[10], In.Vu64(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Masku64(16), Data.U64[21], In.Vu64(25)));
        Check.Result(51, "Sve.ConditionalExtractAfterLastActiveElement(Vector<ulong>, ulong, Vector<ulong>)", hash);
    }

    private static void M52()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Masku16(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Masku16(16), In.Vu16(18), In.Vu16(25)));
        Check.Result(52, "Sve.ConditionalExtractAfterLastActiveElement(Vector<ushort>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M53()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Masku16(0), Data.U16[10], In.Vu16(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElement(In.Masku16(16), Data.U16[21], In.Vu16(25)));
        Check.Result(53, "Sve.ConditionalExtractAfterLastActiveElement(Vector<ushort>, ushort, Vector<ushort>)", hash);
    }

    private static void M54()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElementAndReplicate(In.Masku8(0), In.Vu8(7), In.Vu8(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElementAndReplicate(In.Masku8(16), In.Vu8(18), In.Vu8(25)));
        Check.Result(54, "Sve.ConditionalExtractAfterLastActiveElementAndReplicate(Vector<byte>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M55()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElementAndReplicate(In.Maskf64(0), In.Vf64(7), In.Vf64(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElementAndReplicate(In.Maskf64(16), In.Vf64(18), In.Vf64(25)));
        Check.Result(55, "Sve.ConditionalExtractAfterLastActiveElementAndReplicate(Vector<double>, Vector<double>, Vector<double>)", hash);
    }

    private static void M56()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElementAndReplicate(In.Maskf32(0), In.Vf32(7), In.Vf32(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElementAndReplicate(In.Maskf32(16), In.Vf32(18), In.Vf32(25)));
        Check.Result(56, "Sve.ConditionalExtractAfterLastActiveElementAndReplicate(Vector<float>, Vector<float>, Vector<float>)", hash);
    }

    private static void M57()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElementAndReplicate(In.Maski32(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElementAndReplicate(In.Maski32(16), In.Vi32(18), In.Vi32(25)));
        Check.Result(57, "Sve.ConditionalExtractAfterLastActiveElementAndReplicate(Vector<int>, Vector<int>, Vector<int>)", hash);
    }

    private static void M58()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElementAndReplicate(In.Maski64(0), In.Vi64(7), In.Vi64(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElementAndReplicate(In.Maski64(16), In.Vi64(18), In.Vi64(25)));
        Check.Result(58, "Sve.ConditionalExtractAfterLastActiveElementAndReplicate(Vector<long>, Vector<long>, Vector<long>)", hash);
    }

    private static void M59()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElementAndReplicate(In.Maski8(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElementAndReplicate(In.Maski8(16), In.Vi8(18), In.Vi8(25)));
        Check.Result(59, "Sve.ConditionalExtractAfterLastActiveElementAndReplicate(Vector<sbyte>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M60()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElementAndReplicate(In.Maski16(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElementAndReplicate(In.Maski16(16), In.Vi16(18), In.Vi16(25)));
        Check.Result(60, "Sve.ConditionalExtractAfterLastActiveElementAndReplicate(Vector<short>, Vector<short>, Vector<short>)", hash);
    }

    private static void M61()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElementAndReplicate(In.Masku32(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElementAndReplicate(In.Masku32(16), In.Vu32(18), In.Vu32(25)));
        Check.Result(61, "Sve.ConditionalExtractAfterLastActiveElementAndReplicate(Vector<uint>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M62()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElementAndReplicate(In.Masku64(0), In.Vu64(7), In.Vu64(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElementAndReplicate(In.Masku64(16), In.Vu64(18), In.Vu64(25)));
        Check.Result(62, "Sve.ConditionalExtractAfterLastActiveElementAndReplicate(Vector<ulong>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M63()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElementAndReplicate(In.Masku16(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractAfterLastActiveElementAndReplicate(In.Masku16(16), In.Vu16(18), In.Vu16(25)));
        Check.Result(63, "Sve.ConditionalExtractAfterLastActiveElementAndReplicate(Vector<ushort>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M64()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Masku8(0), In.Vu8(7), In.Vu8(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Masku8(16), In.Vu8(18), In.Vu8(25)));
        Check.Result(64, "Sve.ConditionalExtractLastActiveElement(Vector<byte>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M65()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Masku8(0), Data.U8[10], In.Vu8(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Masku8(16), Data.U8[21], In.Vu8(25)));
        Check.Result(65, "Sve.ConditionalExtractLastActiveElement(Vector<byte>, byte, Vector<byte>)", hash);
    }

    private static void M66()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Maskf64(0), In.Vf64(7), In.Vf64(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Maskf64(16), In.Vf64(18), In.Vf64(25)));
        Check.Result(66, "Sve.ConditionalExtractLastActiveElement(Vector<double>, Vector<double>, Vector<double>)", hash);
    }

    private static void M67()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Maskf64(0), Data.F64[10], In.Vf64(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Maskf64(16), Data.F64[21], In.Vf64(25)));
        Check.Result(67, "Sve.ConditionalExtractLastActiveElement(Vector<double>, double, Vector<double>)", hash);
    }

    private static void M68()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Maskf32(0), In.Vf32(7), In.Vf32(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Maskf32(16), In.Vf32(18), In.Vf32(25)));
        Check.Result(68, "Sve.ConditionalExtractLastActiveElement(Vector<float>, Vector<float>, Vector<float>)", hash);
    }

    private static void M69()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Maskf32(0), Data.F32[10], In.Vf32(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Maskf32(16), Data.F32[21], In.Vf32(25)));
        Check.Result(69, "Sve.ConditionalExtractLastActiveElement(Vector<float>, float, Vector<float>)", hash);
    }

    private static void M70()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Maski32(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Maski32(16), In.Vi32(18), In.Vi32(25)));
        Check.Result(70, "Sve.ConditionalExtractLastActiveElement(Vector<int>, Vector<int>, Vector<int>)", hash);
    }

    private static void M71()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Maski32(0), Data.I32[10], In.Vi32(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Maski32(16), Data.I32[21], In.Vi32(25)));
        Check.Result(71, "Sve.ConditionalExtractLastActiveElement(Vector<int>, int, Vector<int>)", hash);
    }

    private static void M72()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Maski64(0), In.Vi64(7), In.Vi64(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Maski64(16), In.Vi64(18), In.Vi64(25)));
        Check.Result(72, "Sve.ConditionalExtractLastActiveElement(Vector<long>, Vector<long>, Vector<long>)", hash);
    }

    private static void M73()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Maski64(0), Data.I64[10], In.Vi64(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Maski64(16), Data.I64[21], In.Vi64(25)));
        Check.Result(73, "Sve.ConditionalExtractLastActiveElement(Vector<long>, long, Vector<long>)", hash);
    }

    private static void M74()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Maski8(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Maski8(16), In.Vi8(18), In.Vi8(25)));
        Check.Result(74, "Sve.ConditionalExtractLastActiveElement(Vector<sbyte>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M75()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Maski8(0), Data.I8[10], In.Vi8(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Maski8(16), Data.I8[21], In.Vi8(25)));
        Check.Result(75, "Sve.ConditionalExtractLastActiveElement(Vector<sbyte>, sbyte, Vector<sbyte>)", hash);
    }

    private static void M76()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Maski16(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Maski16(16), In.Vi16(18), In.Vi16(25)));
        Check.Result(76, "Sve.ConditionalExtractLastActiveElement(Vector<short>, Vector<short>, Vector<short>)", hash);
    }

    private static void M77()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Maski16(0), Data.I16[10], In.Vi16(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Maski16(16), Data.I16[21], In.Vi16(25)));
        Check.Result(77, "Sve.ConditionalExtractLastActiveElement(Vector<short>, short, Vector<short>)", hash);
    }

    private static void M78()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Masku32(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Masku32(16), In.Vu32(18), In.Vu32(25)));
        Check.Result(78, "Sve.ConditionalExtractLastActiveElement(Vector<uint>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M79()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Masku32(0), Data.U32[10], In.Vu32(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Masku32(16), Data.U32[21], In.Vu32(25)));
        Check.Result(79, "Sve.ConditionalExtractLastActiveElement(Vector<uint>, uint, Vector<uint>)", hash);
    }

    private static void M80()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Masku64(0), In.Vu64(7), In.Vu64(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Masku64(16), In.Vu64(18), In.Vu64(25)));
        Check.Result(80, "Sve.ConditionalExtractLastActiveElement(Vector<ulong>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M81()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Masku64(0), Data.U64[10], In.Vu64(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Masku64(16), Data.U64[21], In.Vu64(25)));
        Check.Result(81, "Sve.ConditionalExtractLastActiveElement(Vector<ulong>, ulong, Vector<ulong>)", hash);
    }

    private static void M82()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Masku16(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Masku16(16), In.Vu16(18), In.Vu16(25)));
        Check.Result(82, "Sve.ConditionalExtractLastActiveElement(Vector<ushort>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M83()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Masku16(0), Data.U16[10], In.Vu16(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElement(In.Masku16(16), Data.U16[21], In.Vu16(25)));
        Check.Result(83, "Sve.ConditionalExtractLastActiveElement(Vector<ushort>, ushort, Vector<ushort>)", hash);
    }

    private static void M84()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElementAndReplicate(In.Masku8(0), In.Vu8(7), In.Vu8(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElementAndReplicate(In.Masku8(16), In.Vu8(18), In.Vu8(25)));
        Check.Result(84, "Sve.ConditionalExtractLastActiveElementAndReplicate(Vector<byte>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M85()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElementAndReplicate(In.Maskf64(0), In.Vf64(7), In.Vf64(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElementAndReplicate(In.Maskf64(16), In.Vf64(18), In.Vf64(25)));
        Check.Result(85, "Sve.ConditionalExtractLastActiveElementAndReplicate(Vector<double>, Vector<double>, Vector<double>)", hash);
    }

    private static void M86()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElementAndReplicate(In.Maskf32(0), In.Vf32(7), In.Vf32(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElementAndReplicate(In.Maskf32(16), In.Vf32(18), In.Vf32(25)));
        Check.Result(86, "Sve.ConditionalExtractLastActiveElementAndReplicate(Vector<float>, Vector<float>, Vector<float>)", hash);
    }

    private static void M87()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElementAndReplicate(In.Maski32(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElementAndReplicate(In.Maski32(16), In.Vi32(18), In.Vi32(25)));
        Check.Result(87, "Sve.ConditionalExtractLastActiveElementAndReplicate(Vector<int>, Vector<int>, Vector<int>)", hash);
    }

    private static void M88()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElementAndReplicate(In.Maski64(0), In.Vi64(7), In.Vi64(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElementAndReplicate(In.Maski64(16), In.Vi64(18), In.Vi64(25)));
        Check.Result(88, "Sve.ConditionalExtractLastActiveElementAndReplicate(Vector<long>, Vector<long>, Vector<long>)", hash);
    }

    private static void M89()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElementAndReplicate(In.Maski8(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElementAndReplicate(In.Maski8(16), In.Vi8(18), In.Vi8(25)));
        Check.Result(89, "Sve.ConditionalExtractLastActiveElementAndReplicate(Vector<sbyte>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M90()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElementAndReplicate(In.Maski16(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElementAndReplicate(In.Maski16(16), In.Vi16(18), In.Vi16(25)));
        Check.Result(90, "Sve.ConditionalExtractLastActiveElementAndReplicate(Vector<short>, Vector<short>, Vector<short>)", hash);
    }

    private static void M91()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElementAndReplicate(In.Masku32(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElementAndReplicate(In.Masku32(16), In.Vu32(18), In.Vu32(25)));
        Check.Result(91, "Sve.ConditionalExtractLastActiveElementAndReplicate(Vector<uint>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M92()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElementAndReplicate(In.Masku64(0), In.Vu64(7), In.Vu64(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElementAndReplicate(In.Masku64(16), In.Vu64(18), In.Vu64(25)));
        Check.Result(92, "Sve.ConditionalExtractLastActiveElementAndReplicate(Vector<ulong>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M93()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElementAndReplicate(In.Masku16(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve.ConditionalExtractLastActiveElementAndReplicate(In.Masku16(16), In.Vu16(18), In.Vu16(25)));
        Check.Result(93, "Sve.ConditionalExtractLastActiveElementAndReplicate(Vector<ushort>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M94()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConvertToDouble(In.Vf32(0)));
        hash = Hash.Add(hash, Sve.ConvertToDouble(In.Vf32(11)));
        Check.Result(94, "Sve.ConvertToDouble(Vector<float>)", hash);
    }

    private static void M95()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConvertToDouble(In.Vi32(0)));
        hash = Hash.Add(hash, Sve.ConvertToDouble(In.Vi32(11)));
        Check.Result(95, "Sve.ConvertToDouble(Vector<int>)", hash);
    }

    private static void M96()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConvertToDouble(In.Vi64(0)));
        hash = Hash.Add(hash, Sve.ConvertToDouble(In.Vi64(11)));
        Check.Result(96, "Sve.ConvertToDouble(Vector<long>)", hash);
    }

    private static void M97()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConvertToDouble(In.Vu32(0)));
        hash = Hash.Add(hash, Sve.ConvertToDouble(In.Vu32(11)));
        Check.Result(97, "Sve.ConvertToDouble(Vector<uint>)", hash);
    }

    private static void M98()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConvertToDouble(In.Vu64(0)));
        hash = Hash.Add(hash, Sve.ConvertToDouble(In.Vu64(11)));
        Check.Result(98, "Sve.ConvertToDouble(Vector<ulong>)", hash);
    }

    private static void M99()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConvertToInt32(In.Vf64(0)));
        hash = Hash.Add(hash, Sve.ConvertToInt32(In.Vf64(11)));
        Check.Result(99, "Sve.ConvertToInt32(Vector<double>)", hash);
    }

    private static void M100()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConvertToInt32(In.Vf32(0)));
        hash = Hash.Add(hash, Sve.ConvertToInt32(In.Vf32(11)));
        Check.Result(100, "Sve.ConvertToInt32(Vector<float>)", hash);
    }

    private static void M101()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConvertToInt64(In.Vf64(0)));
        hash = Hash.Add(hash, Sve.ConvertToInt64(In.Vf64(11)));
        Check.Result(101, "Sve.ConvertToInt64(Vector<double>)", hash);
    }

    private static void M102()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConvertToInt64(In.Vf32(0)));
        hash = Hash.Add(hash, Sve.ConvertToInt64(In.Vf32(11)));
        Check.Result(102, "Sve.ConvertToInt64(Vector<float>)", hash);
    }

    private static void M103()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConvertToSingle(In.Vf64(0)));
        hash = Hash.Add(hash, Sve.ConvertToSingle(In.Vf64(11)));
        Check.Result(103, "Sve.ConvertToSingle(Vector<double>)", hash);
    }

    private static void M104()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConvertToSingle(In.Vi32(0)));
        hash = Hash.Add(hash, Sve.ConvertToSingle(In.Vi32(11)));
        Check.Result(104, "Sve.ConvertToSingle(Vector<int>)", hash);
    }

    private static void M105()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConvertToSingle(In.Vi64(0)));
        hash = Hash.Add(hash, Sve.ConvertToSingle(In.Vi64(11)));
        Check.Result(105, "Sve.ConvertToSingle(Vector<long>)", hash);
    }

    private static void M106()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConvertToSingle(In.Vu32(0)));
        hash = Hash.Add(hash, Sve.ConvertToSingle(In.Vu32(11)));
        Check.Result(106, "Sve.ConvertToSingle(Vector<uint>)", hash);
    }

    private static void M107()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConvertToSingle(In.Vu64(0)));
        hash = Hash.Add(hash, Sve.ConvertToSingle(In.Vu64(11)));
        Check.Result(107, "Sve.ConvertToSingle(Vector<ulong>)", hash);
    }

    private static void M108()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConvertToUInt32(In.Vf64(0)));
        hash = Hash.Add(hash, Sve.ConvertToUInt32(In.Vf64(11)));
        Check.Result(108, "Sve.ConvertToUInt32(Vector<double>)", hash);
    }

    private static void M109()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConvertToUInt32(In.Vf32(0)));
        hash = Hash.Add(hash, Sve.ConvertToUInt32(In.Vf32(11)));
        Check.Result(109, "Sve.ConvertToUInt32(Vector<float>)", hash);
    }

    private static void M110()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConvertToUInt64(In.Vf64(0)));
        hash = Hash.Add(hash, Sve.ConvertToUInt64(In.Vf64(11)));
        Check.Result(110, "Sve.ConvertToUInt64(Vector<double>)", hash);
    }

    private static void M111()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConvertToUInt64(In.Vf32(0)));
        hash = Hash.Add(hash, Sve.ConvertToUInt64(In.Vf32(11)));
        Check.Result(111, "Sve.ConvertToUInt64(Vector<float>)", hash);
    }

    private static void M112()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakAfterMask(In.Masku8(0), In.Masku8(5)));
        hash = Hash.Add(hash, Sve.CreateBreakAfterMask(In.Masku8(16), In.Masku8(21)));
        Check.Result(112, "Sve.CreateBreakAfterMask(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M113()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakAfterMask(In.Maskf64(0), In.Maskf64(5)));
        hash = Hash.Add(hash, Sve.CreateBreakAfterMask(In.Maskf64(16), In.Maskf64(21)));
        Check.Result(113, "Sve.CreateBreakAfterMask(Vector<double>, Vector<double>)", hash);
    }

    private static void M114()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakAfterMask(In.Maskf32(0), In.Maskf32(5)));
        hash = Hash.Add(hash, Sve.CreateBreakAfterMask(In.Maskf32(16), In.Maskf32(21)));
        Check.Result(114, "Sve.CreateBreakAfterMask(Vector<float>, Vector<float>)", hash);
    }

    private static void M115()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakAfterMask(In.Maski32(0), In.Maski32(5)));
        hash = Hash.Add(hash, Sve.CreateBreakAfterMask(In.Maski32(16), In.Maski32(21)));
        Check.Result(115, "Sve.CreateBreakAfterMask(Vector<int>, Vector<int>)", hash);
    }

    private static void M116()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakAfterMask(In.Maski64(0), In.Maski64(5)));
        hash = Hash.Add(hash, Sve.CreateBreakAfterMask(In.Maski64(16), In.Maski64(21)));
        Check.Result(116, "Sve.CreateBreakAfterMask(Vector<long>, Vector<long>)", hash);
    }

    private static void M117()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakAfterMask(In.Maski8(0), In.Maski8(5)));
        hash = Hash.Add(hash, Sve.CreateBreakAfterMask(In.Maski8(16), In.Maski8(21)));
        Check.Result(117, "Sve.CreateBreakAfterMask(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M118()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakAfterMask(In.Maski16(0), In.Maski16(5)));
        hash = Hash.Add(hash, Sve.CreateBreakAfterMask(In.Maski16(16), In.Maski16(21)));
        Check.Result(118, "Sve.CreateBreakAfterMask(Vector<short>, Vector<short>)", hash);
    }

    private static void M119()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakAfterMask(In.Masku32(0), In.Masku32(5)));
        hash = Hash.Add(hash, Sve.CreateBreakAfterMask(In.Masku32(16), In.Masku32(21)));
        Check.Result(119, "Sve.CreateBreakAfterMask(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M120()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakAfterMask(In.Masku64(0), In.Masku64(5)));
        hash = Hash.Add(hash, Sve.CreateBreakAfterMask(In.Masku64(16), In.Masku64(21)));
        Check.Result(120, "Sve.CreateBreakAfterMask(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M121()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakAfterMask(In.Masku16(0), In.Masku16(5)));
        hash = Hash.Add(hash, Sve.CreateBreakAfterMask(In.Masku16(16), In.Masku16(21)));
        Check.Result(121, "Sve.CreateBreakAfterMask(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M122()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakAfterPropagateMask(In.Masku8(0), In.Vu8(7), In.Vu8(14)));
        hash = Hash.Add(hash, Sve.CreateBreakAfterPropagateMask(In.Masku8(16), In.Vu8(18), In.Vu8(25)));
        Check.Result(122, "Sve.CreateBreakAfterPropagateMask(Vector<byte>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M123()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakAfterPropagateMask(In.Maskf64(0), In.Vf64(7), In.Vf64(14)));
        hash = Hash.Add(hash, Sve.CreateBreakAfterPropagateMask(In.Maskf64(16), In.Vf64(18), In.Vf64(25)));
        Check.Result(123, "Sve.CreateBreakAfterPropagateMask(Vector<double>, Vector<double>, Vector<double>)", hash);
    }

    private static void M124()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakAfterPropagateMask(In.Maskf32(0), In.Vf32(7), In.Vf32(14)));
        hash = Hash.Add(hash, Sve.CreateBreakAfterPropagateMask(In.Maskf32(16), In.Vf32(18), In.Vf32(25)));
        Check.Result(124, "Sve.CreateBreakAfterPropagateMask(Vector<float>, Vector<float>, Vector<float>)", hash);
    }

    private static void M125()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakAfterPropagateMask(In.Maski32(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve.CreateBreakAfterPropagateMask(In.Maski32(16), In.Vi32(18), In.Vi32(25)));
        Check.Result(125, "Sve.CreateBreakAfterPropagateMask(Vector<int>, Vector<int>, Vector<int>)", hash);
    }

    private static void M126()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakAfterPropagateMask(In.Maski64(0), In.Vi64(7), In.Vi64(14)));
        hash = Hash.Add(hash, Sve.CreateBreakAfterPropagateMask(In.Maski64(16), In.Vi64(18), In.Vi64(25)));
        Check.Result(126, "Sve.CreateBreakAfterPropagateMask(Vector<long>, Vector<long>, Vector<long>)", hash);
    }

    private static void M127()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakAfterPropagateMask(In.Maski8(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve.CreateBreakAfterPropagateMask(In.Maski8(16), In.Vi8(18), In.Vi8(25)));
        Check.Result(127, "Sve.CreateBreakAfterPropagateMask(Vector<sbyte>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M128()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakAfterPropagateMask(In.Maski16(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve.CreateBreakAfterPropagateMask(In.Maski16(16), In.Vi16(18), In.Vi16(25)));
        Check.Result(128, "Sve.CreateBreakAfterPropagateMask(Vector<short>, Vector<short>, Vector<short>)", hash);
    }

    private static void M129()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakAfterPropagateMask(In.Masku32(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve.CreateBreakAfterPropagateMask(In.Masku32(16), In.Vu32(18), In.Vu32(25)));
        Check.Result(129, "Sve.CreateBreakAfterPropagateMask(Vector<uint>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M130()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakAfterPropagateMask(In.Masku64(0), In.Vu64(7), In.Vu64(14)));
        hash = Hash.Add(hash, Sve.CreateBreakAfterPropagateMask(In.Masku64(16), In.Vu64(18), In.Vu64(25)));
        Check.Result(130, "Sve.CreateBreakAfterPropagateMask(Vector<ulong>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M131()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakAfterPropagateMask(In.Masku16(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve.CreateBreakAfterPropagateMask(In.Masku16(16), In.Vu16(18), In.Vu16(25)));
        Check.Result(131, "Sve.CreateBreakAfterPropagateMask(Vector<ushort>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M132()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakBeforeMask(In.Masku8(0), In.Masku8(5)));
        hash = Hash.Add(hash, Sve.CreateBreakBeforeMask(In.Masku8(16), In.Masku8(21)));
        Check.Result(132, "Sve.CreateBreakBeforeMask(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M133()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakBeforeMask(In.Maskf64(0), In.Maskf64(5)));
        hash = Hash.Add(hash, Sve.CreateBreakBeforeMask(In.Maskf64(16), In.Maskf64(21)));
        Check.Result(133, "Sve.CreateBreakBeforeMask(Vector<double>, Vector<double>)", hash);
    }

    private static void M134()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakBeforeMask(In.Maskf32(0), In.Maskf32(5)));
        hash = Hash.Add(hash, Sve.CreateBreakBeforeMask(In.Maskf32(16), In.Maskf32(21)));
        Check.Result(134, "Sve.CreateBreakBeforeMask(Vector<float>, Vector<float>)", hash);
    }

    private static void M135()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakBeforeMask(In.Maski32(0), In.Maski32(5)));
        hash = Hash.Add(hash, Sve.CreateBreakBeforeMask(In.Maski32(16), In.Maski32(21)));
        Check.Result(135, "Sve.CreateBreakBeforeMask(Vector<int>, Vector<int>)", hash);
    }

    private static void M136()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakBeforeMask(In.Maski64(0), In.Maski64(5)));
        hash = Hash.Add(hash, Sve.CreateBreakBeforeMask(In.Maski64(16), In.Maski64(21)));
        Check.Result(136, "Sve.CreateBreakBeforeMask(Vector<long>, Vector<long>)", hash);
    }

    private static void M137()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakBeforeMask(In.Maski8(0), In.Maski8(5)));
        hash = Hash.Add(hash, Sve.CreateBreakBeforeMask(In.Maski8(16), In.Maski8(21)));
        Check.Result(137, "Sve.CreateBreakBeforeMask(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M138()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakBeforeMask(In.Maski16(0), In.Maski16(5)));
        hash = Hash.Add(hash, Sve.CreateBreakBeforeMask(In.Maski16(16), In.Maski16(21)));
        Check.Result(138, "Sve.CreateBreakBeforeMask(Vector<short>, Vector<short>)", hash);
    }

    private static void M139()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakBeforeMask(In.Masku32(0), In.Masku32(5)));
        hash = Hash.Add(hash, Sve.CreateBreakBeforeMask(In.Masku32(16), In.Masku32(21)));
        Check.Result(139, "Sve.CreateBreakBeforeMask(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M140()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakBeforeMask(In.Masku64(0), In.Masku64(5)));
        hash = Hash.Add(hash, Sve.CreateBreakBeforeMask(In.Masku64(16), In.Masku64(21)));
        Check.Result(140, "Sve.CreateBreakBeforeMask(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M141()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakBeforeMask(In.Masku16(0), In.Masku16(5)));
        hash = Hash.Add(hash, Sve.CreateBreakBeforeMask(In.Masku16(16), In.Masku16(21)));
        Check.Result(141, "Sve.CreateBreakBeforeMask(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M142()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakBeforePropagateMask(In.Masku8(0), In.Vu8(7), In.Vu8(14)));
        hash = Hash.Add(hash, Sve.CreateBreakBeforePropagateMask(In.Masku8(16), In.Vu8(18), In.Vu8(25)));
        Check.Result(142, "Sve.CreateBreakBeforePropagateMask(Vector<byte>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M143()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakBeforePropagateMask(In.Maskf64(0), In.Vf64(7), In.Vf64(14)));
        hash = Hash.Add(hash, Sve.CreateBreakBeforePropagateMask(In.Maskf64(16), In.Vf64(18), In.Vf64(25)));
        Check.Result(143, "Sve.CreateBreakBeforePropagateMask(Vector<double>, Vector<double>, Vector<double>)", hash);
    }

    private static void M144()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakBeforePropagateMask(In.Maskf32(0), In.Vf32(7), In.Vf32(14)));
        hash = Hash.Add(hash, Sve.CreateBreakBeforePropagateMask(In.Maskf32(16), In.Vf32(18), In.Vf32(25)));
        Check.Result(144, "Sve.CreateBreakBeforePropagateMask(Vector<float>, Vector<float>, Vector<float>)", hash);
    }

    private static void M145()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakBeforePropagateMask(In.Maski32(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve.CreateBreakBeforePropagateMask(In.Maski32(16), In.Vi32(18), In.Vi32(25)));
        Check.Result(145, "Sve.CreateBreakBeforePropagateMask(Vector<int>, Vector<int>, Vector<int>)", hash);
    }

    private static void M146()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakBeforePropagateMask(In.Maski64(0), In.Vi64(7), In.Vi64(14)));
        hash = Hash.Add(hash, Sve.CreateBreakBeforePropagateMask(In.Maski64(16), In.Vi64(18), In.Vi64(25)));
        Check.Result(146, "Sve.CreateBreakBeforePropagateMask(Vector<long>, Vector<long>, Vector<long>)", hash);
    }

    private static void M147()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakBeforePropagateMask(In.Maski8(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve.CreateBreakBeforePropagateMask(In.Maski8(16), In.Vi8(18), In.Vi8(25)));
        Check.Result(147, "Sve.CreateBreakBeforePropagateMask(Vector<sbyte>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M148()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakBeforePropagateMask(In.Maski16(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve.CreateBreakBeforePropagateMask(In.Maski16(16), In.Vi16(18), In.Vi16(25)));
        Check.Result(148, "Sve.CreateBreakBeforePropagateMask(Vector<short>, Vector<short>, Vector<short>)", hash);
    }

    private static void M149()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakBeforePropagateMask(In.Masku32(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve.CreateBreakBeforePropagateMask(In.Masku32(16), In.Vu32(18), In.Vu32(25)));
        Check.Result(149, "Sve.CreateBreakBeforePropagateMask(Vector<uint>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M150()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakBeforePropagateMask(In.Masku64(0), In.Vu64(7), In.Vu64(14)));
        hash = Hash.Add(hash, Sve.CreateBreakBeforePropagateMask(In.Masku64(16), In.Vu64(18), In.Vu64(25)));
        Check.Result(150, "Sve.CreateBreakBeforePropagateMask(Vector<ulong>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M151()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakBeforePropagateMask(In.Masku16(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve.CreateBreakBeforePropagateMask(In.Masku16(16), In.Vu16(18), In.Vu16(25)));
        Check.Result(151, "Sve.CreateBreakBeforePropagateMask(Vector<ushort>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M152()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakPropagateMask(In.Masku8(0), In.Masku8(5)));
        hash = Hash.Add(hash, Sve.CreateBreakPropagateMask(In.Masku8(16), In.Masku8(21)));
        Check.Result(152, "Sve.CreateBreakPropagateMask(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M153()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakPropagateMask(In.Maskf64(0), In.Maskf64(5)));
        hash = Hash.Add(hash, Sve.CreateBreakPropagateMask(In.Maskf64(16), In.Maskf64(21)));
        Check.Result(153, "Sve.CreateBreakPropagateMask(Vector<double>, Vector<double>)", hash);
    }

    private static void M154()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakPropagateMask(In.Maskf32(0), In.Maskf32(5)));
        hash = Hash.Add(hash, Sve.CreateBreakPropagateMask(In.Maskf32(16), In.Maskf32(21)));
        Check.Result(154, "Sve.CreateBreakPropagateMask(Vector<float>, Vector<float>)", hash);
    }

    private static void M155()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakPropagateMask(In.Maski32(0), In.Maski32(5)));
        hash = Hash.Add(hash, Sve.CreateBreakPropagateMask(In.Maski32(16), In.Maski32(21)));
        Check.Result(155, "Sve.CreateBreakPropagateMask(Vector<int>, Vector<int>)", hash);
    }

    private static void M156()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakPropagateMask(In.Maski64(0), In.Maski64(5)));
        hash = Hash.Add(hash, Sve.CreateBreakPropagateMask(In.Maski64(16), In.Maski64(21)));
        Check.Result(156, "Sve.CreateBreakPropagateMask(Vector<long>, Vector<long>)", hash);
    }

    private static void M157()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakPropagateMask(In.Maski8(0), In.Maski8(5)));
        hash = Hash.Add(hash, Sve.CreateBreakPropagateMask(In.Maski8(16), In.Maski8(21)));
        Check.Result(157, "Sve.CreateBreakPropagateMask(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M158()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakPropagateMask(In.Maski16(0), In.Maski16(5)));
        hash = Hash.Add(hash, Sve.CreateBreakPropagateMask(In.Maski16(16), In.Maski16(21)));
        Check.Result(158, "Sve.CreateBreakPropagateMask(Vector<short>, Vector<short>)", hash);
    }

    private static void M159()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakPropagateMask(In.Masku32(0), In.Masku32(5)));
        hash = Hash.Add(hash, Sve.CreateBreakPropagateMask(In.Masku32(16), In.Masku32(21)));
        Check.Result(159, "Sve.CreateBreakPropagateMask(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M160()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakPropagateMask(In.Masku64(0), In.Masku64(5)));
        hash = Hash.Add(hash, Sve.CreateBreakPropagateMask(In.Masku64(16), In.Masku64(21)));
        Check.Result(160, "Sve.CreateBreakPropagateMask(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M161()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateBreakPropagateMask(In.Masku16(0), In.Masku16(5)));
        hash = Hash.Add(hash, Sve.CreateBreakPropagateMask(In.Masku16(16), In.Masku16(21)));
        Check.Result(161, "Sve.CreateBreakPropagateMask(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M162()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateMaskForFirstActiveElement(In.Masku8(0), In.Masku8(5)));
        hash = Hash.Add(hash, Sve.CreateMaskForFirstActiveElement(In.Masku8(16), In.Masku8(21)));
        Check.Result(162, "Sve.CreateMaskForFirstActiveElement(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M163()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateMaskForFirstActiveElement(In.Maskf64(0), In.Maskf64(5)));
        hash = Hash.Add(hash, Sve.CreateMaskForFirstActiveElement(In.Maskf64(16), In.Maskf64(21)));
        Check.Result(163, "Sve.CreateMaskForFirstActiveElement(Vector<double>, Vector<double>)", hash);
    }

    private static void M164()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateMaskForFirstActiveElement(In.Maskf32(0), In.Maskf32(5)));
        hash = Hash.Add(hash, Sve.CreateMaskForFirstActiveElement(In.Maskf32(16), In.Maskf32(21)));
        Check.Result(164, "Sve.CreateMaskForFirstActiveElement(Vector<float>, Vector<float>)", hash);
    }

    private static void M165()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateMaskForFirstActiveElement(In.Maski32(0), In.Maski32(5)));
        hash = Hash.Add(hash, Sve.CreateMaskForFirstActiveElement(In.Maski32(16), In.Maski32(21)));
        Check.Result(165, "Sve.CreateMaskForFirstActiveElement(Vector<int>, Vector<int>)", hash);
    }

    private static void M166()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateMaskForFirstActiveElement(In.Maski64(0), In.Maski64(5)));
        hash = Hash.Add(hash, Sve.CreateMaskForFirstActiveElement(In.Maski64(16), In.Maski64(21)));
        Check.Result(166, "Sve.CreateMaskForFirstActiveElement(Vector<long>, Vector<long>)", hash);
    }

    private static void M167()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateMaskForFirstActiveElement(In.Maski8(0), In.Maski8(5)));
        hash = Hash.Add(hash, Sve.CreateMaskForFirstActiveElement(In.Maski8(16), In.Maski8(21)));
        Check.Result(167, "Sve.CreateMaskForFirstActiveElement(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M168()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateMaskForFirstActiveElement(In.Maski16(0), In.Maski16(5)));
        hash = Hash.Add(hash, Sve.CreateMaskForFirstActiveElement(In.Maski16(16), In.Maski16(21)));
        Check.Result(168, "Sve.CreateMaskForFirstActiveElement(Vector<short>, Vector<short>)", hash);
    }

    private static void M169()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateMaskForFirstActiveElement(In.Masku32(0), In.Masku32(5)));
        hash = Hash.Add(hash, Sve.CreateMaskForFirstActiveElement(In.Masku32(16), In.Masku32(21)));
        Check.Result(169, "Sve.CreateMaskForFirstActiveElement(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M170()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateMaskForFirstActiveElement(In.Masku64(0), In.Masku64(5)));
        hash = Hash.Add(hash, Sve.CreateMaskForFirstActiveElement(In.Masku64(16), In.Masku64(21)));
        Check.Result(170, "Sve.CreateMaskForFirstActiveElement(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M171()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateMaskForFirstActiveElement(In.Masku16(0), In.Masku16(5)));
        hash = Hash.Add(hash, Sve.CreateMaskForFirstActiveElement(In.Masku16(16), In.Masku16(21)));
        Check.Result(171, "Sve.CreateMaskForFirstActiveElement(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M172()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateMaskForNextActiveElement(In.Masku8(0), In.Masku8(5)));
        hash = Hash.Add(hash, Sve.CreateMaskForNextActiveElement(In.Masku8(16), In.Masku8(21)));
        Check.Result(172, "Sve.CreateMaskForNextActiveElement(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M173()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateMaskForNextActiveElement(In.Masku32(0), In.Masku32(5)));
        hash = Hash.Add(hash, Sve.CreateMaskForNextActiveElement(In.Masku32(16), In.Masku32(21)));
        Check.Result(173, "Sve.CreateMaskForNextActiveElement(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M174()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateMaskForNextActiveElement(In.Masku64(0), In.Masku64(5)));
        hash = Hash.Add(hash, Sve.CreateMaskForNextActiveElement(In.Masku64(16), In.Masku64(21)));
        Check.Result(174, "Sve.CreateMaskForNextActiveElement(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M175()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateMaskForNextActiveElement(In.Masku16(0), In.Masku16(5)));
        hash = Hash.Add(hash, Sve.CreateMaskForNextActiveElement(In.Masku16(16), In.Masku16(21)));
        Check.Result(175, "Sve.CreateMaskForNextActiveElement(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M176()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.DotProduct(In.Vi32(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve.DotProduct(In.Vi32(11), In.Vi8(18), In.Vi8(25)));
        Check.Result(176, "Sve.DotProduct(Vector<int>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M177()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.DotProduct(In.Vi64(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve.DotProduct(In.Vi64(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(177, "Sve.DotProduct(Vector<long>, Vector<short>, Vector<short>)", hash);
    }

    private static void M178()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.DotProduct(In.Vu32(0), In.Vu8(7), In.Vu8(14)));
        hash = Hash.Add(hash, Sve.DotProduct(In.Vu32(11), In.Vu8(18), In.Vu8(25)));
        Check.Result(178, "Sve.DotProduct(Vector<uint>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M179()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.DotProduct(In.Vu64(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve.DotProduct(In.Vu64(11), In.Vu16(18), In.Vu16(25)));
        Check.Result(179, "Sve.DotProduct(Vector<ulong>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M180()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.DotProductBySelectedScalar(In.Vi32(0), In.Vi8(7), In.Vi8(14), 3));
        hash = Hash.Add(hash, Sve.DotProductBySelectedScalar(In.Vi32(11), In.Vi8(18), In.Vi8(25), 1));
        Check.Result(180, "Sve.DotProductBySelectedScalar(Vector<int>, Vector<sbyte>, Vector<sbyte>, byte)", hash);
    }

    private static void M181()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.DotProductBySelectedScalar(In.Vi64(0), In.Vi16(7), In.Vi16(14), 1));
        hash = Hash.Add(hash, Sve.DotProductBySelectedScalar(In.Vi64(11), In.Vi16(18), In.Vi16(25), 1));
        Check.Result(181, "Sve.DotProductBySelectedScalar(Vector<long>, Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M182()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.DotProductBySelectedScalar(In.Vu32(0), In.Vu8(7), In.Vu8(14), 3));
        hash = Hash.Add(hash, Sve.DotProductBySelectedScalar(In.Vu32(11), In.Vu8(18), In.Vu8(25), 1));
        Check.Result(182, "Sve.DotProductBySelectedScalar(Vector<uint>, Vector<byte>, Vector<byte>, byte)", hash);
    }

    private static void M183()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.DotProductBySelectedScalar(In.Vu64(0), In.Vu16(7), In.Vu16(14), 1));
        hash = Hash.Add(hash, Sve.DotProductBySelectedScalar(In.Vu64(11), In.Vu16(18), In.Vu16(25), 1));
        Check.Result(183, "Sve.DotProductBySelectedScalar(Vector<ulong>, Vector<ushort>, Vector<ushort>, byte)", hash);
    }

    private static void M184()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.DuplicateSelectedScalarToVector(In.Vu8(0), 45));
        hash = Hash.Add(hash, Sve.DuplicateSelectedScalarToVector(In.Vu8(11), 1));
        Check.Result(184, "Sve.DuplicateSelectedScalarToVector(Vector<byte>, byte)", hash);
    }

    private static void M185()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.DuplicateSelectedScalarToVector(In.Vf64(0), 7));
        hash = Hash.Add(hash, Sve.DuplicateSelectedScalarToVector(In.Vf64(11), 1));
        Check.Result(185, "Sve.DuplicateSelectedScalarToVector(Vector<double>, byte)", hash);
    }

    private static void M186()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.DuplicateSelectedScalarToVector(In.Vf32(0), 10));
        hash = Hash.Add(hash, Sve.DuplicateSelectedScalarToVector(In.Vf32(11), 1));
        Check.Result(186, "Sve.DuplicateSelectedScalarToVector(Vector<float>, byte)", hash);
    }

    private static void M187()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.DuplicateSelectedScalarToVector(In.Vi32(0), 10));
        hash = Hash.Add(hash, Sve.DuplicateSelectedScalarToVector(In.Vi32(11), 1));
        Check.Result(187, "Sve.DuplicateSelectedScalarToVector(Vector<int>, byte)", hash);
    }

    private static void M188()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.DuplicateSelectedScalarToVector(In.Vi64(0), 7));
        hash = Hash.Add(hash, Sve.DuplicateSelectedScalarToVector(In.Vi64(11), 1));
        Check.Result(188, "Sve.DuplicateSelectedScalarToVector(Vector<long>, byte)", hash);
    }

    private static void M189()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.DuplicateSelectedScalarToVector(In.Vi8(0), 45));
        hash = Hash.Add(hash, Sve.DuplicateSelectedScalarToVector(In.Vi8(11), 1));
        Check.Result(189, "Sve.DuplicateSelectedScalarToVector(Vector<sbyte>, byte)", hash);
    }

    private static void M190()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.DuplicateSelectedScalarToVector(In.Vi16(0), 22));
        hash = Hash.Add(hash, Sve.DuplicateSelectedScalarToVector(In.Vi16(11), 1));
        Check.Result(190, "Sve.DuplicateSelectedScalarToVector(Vector<short>, byte)", hash);
    }

    private static void M191()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.DuplicateSelectedScalarToVector(In.Vu32(0), 10));
        hash = Hash.Add(hash, Sve.DuplicateSelectedScalarToVector(In.Vu32(11), 1));
        Check.Result(191, "Sve.DuplicateSelectedScalarToVector(Vector<uint>, byte)", hash);
    }

    private static void M192()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.DuplicateSelectedScalarToVector(In.Vu64(0), 7));
        hash = Hash.Add(hash, Sve.DuplicateSelectedScalarToVector(In.Vu64(11), 1));
        Check.Result(192, "Sve.DuplicateSelectedScalarToVector(Vector<ulong>, byte)", hash);
    }

    private static void M193()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.DuplicateSelectedScalarToVector(In.Vu16(0), 22));
        hash = Hash.Add(hash, Sve.DuplicateSelectedScalarToVector(In.Vu16(11), 1));
        Check.Result(193, "Sve.DuplicateSelectedScalarToVector(Vector<ushort>, byte)", hash);
    }

    private static void M194()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElement(In.Masku8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElement(In.Masku8(16), In.Vu8(18)));
        Check.Result(194, "Sve.ExtractAfterLastActiveElement(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M195()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElement(In.Maskf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElement(In.Maskf64(16), In.Vf64(18)));
        Check.Result(195, "Sve.ExtractAfterLastActiveElement(Vector<double>, Vector<double>)", hash);
    }

    private static void M196()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElement(In.Maskf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElement(In.Maskf32(16), In.Vf32(18)));
        Check.Result(196, "Sve.ExtractAfterLastActiveElement(Vector<float>, Vector<float>)", hash);
    }

    private static void M197()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElement(In.Maski32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElement(In.Maski32(16), In.Vi32(18)));
        Check.Result(197, "Sve.ExtractAfterLastActiveElement(Vector<int>, Vector<int>)", hash);
    }

    private static void M198()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElement(In.Maski64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElement(In.Maski64(16), In.Vi64(18)));
        Check.Result(198, "Sve.ExtractAfterLastActiveElement(Vector<long>, Vector<long>)", hash);
    }

    private static void M199()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElement(In.Maski8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElement(In.Maski8(16), In.Vi8(18)));
        Check.Result(199, "Sve.ExtractAfterLastActiveElement(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M200()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElement(In.Maski16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElement(In.Maski16(16), In.Vi16(18)));
        Check.Result(200, "Sve.ExtractAfterLastActiveElement(Vector<short>, Vector<short>)", hash);
    }

    private static void M201()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElement(In.Masku32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElement(In.Masku32(16), In.Vu32(18)));
        Check.Result(201, "Sve.ExtractAfterLastActiveElement(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M202()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElement(In.Masku64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElement(In.Masku64(16), In.Vu64(18)));
        Check.Result(202, "Sve.ExtractAfterLastActiveElement(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M203()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElement(In.Masku16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElement(In.Masku16(16), In.Vu16(18)));
        Check.Result(203, "Sve.ExtractAfterLastActiveElement(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M204()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElementScalar(In.Masku8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElementScalar(In.Masku8(16), In.Vu8(18)));
        Check.Result(204, "Sve.ExtractAfterLastActiveElementScalar(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M205()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElementScalar(In.Maskf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElementScalar(In.Maskf64(16), In.Vf64(18)));
        Check.Result(205, "Sve.ExtractAfterLastActiveElementScalar(Vector<double>, Vector<double>)", hash);
    }

    private static void M206()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElementScalar(In.Maskf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElementScalar(In.Maskf32(16), In.Vf32(18)));
        Check.Result(206, "Sve.ExtractAfterLastActiveElementScalar(Vector<float>, Vector<float>)", hash);
    }

    private static void M207()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElementScalar(In.Maski32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElementScalar(In.Maski32(16), In.Vi32(18)));
        Check.Result(207, "Sve.ExtractAfterLastActiveElementScalar(Vector<int>, Vector<int>)", hash);
    }

    private static void M208()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElementScalar(In.Maski64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElementScalar(In.Maski64(16), In.Vi64(18)));
        Check.Result(208, "Sve.ExtractAfterLastActiveElementScalar(Vector<long>, Vector<long>)", hash);
    }

    private static void M209()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElementScalar(In.Maski8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElementScalar(In.Maski8(16), In.Vi8(18)));
        Check.Result(209, "Sve.ExtractAfterLastActiveElementScalar(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M210()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElementScalar(In.Maski16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElementScalar(In.Maski16(16), In.Vi16(18)));
        Check.Result(210, "Sve.ExtractAfterLastActiveElementScalar(Vector<short>, Vector<short>)", hash);
    }

    private static void M211()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElementScalar(In.Masku32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElementScalar(In.Masku32(16), In.Vu32(18)));
        Check.Result(211, "Sve.ExtractAfterLastActiveElementScalar(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M212()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElementScalar(In.Masku64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElementScalar(In.Masku64(16), In.Vu64(18)));
        Check.Result(212, "Sve.ExtractAfterLastActiveElementScalar(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M213()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElementScalar(In.Masku16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.ExtractAfterLastActiveElementScalar(In.Masku16(16), In.Vu16(18)));
        Check.Result(213, "Sve.ExtractAfterLastActiveElementScalar(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M214()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractLastActiveElement(In.Masku8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.ExtractLastActiveElement(In.Masku8(16), In.Vu8(18)));
        Check.Result(214, "Sve.ExtractLastActiveElement(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M215()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractLastActiveElement(In.Maskf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.ExtractLastActiveElement(In.Maskf64(16), In.Vf64(18)));
        Check.Result(215, "Sve.ExtractLastActiveElement(Vector<double>, Vector<double>)", hash);
    }

    private static void M216()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractLastActiveElement(In.Maskf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.ExtractLastActiveElement(In.Maskf32(16), In.Vf32(18)));
        Check.Result(216, "Sve.ExtractLastActiveElement(Vector<float>, Vector<float>)", hash);
    }

    private static void M217()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractLastActiveElement(In.Maski32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.ExtractLastActiveElement(In.Maski32(16), In.Vi32(18)));
        Check.Result(217, "Sve.ExtractLastActiveElement(Vector<int>, Vector<int>)", hash);
    }

    private static void M218()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractLastActiveElement(In.Maski64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.ExtractLastActiveElement(In.Maski64(16), In.Vi64(18)));
        Check.Result(218, "Sve.ExtractLastActiveElement(Vector<long>, Vector<long>)", hash);
    }

    private static void M219()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractLastActiveElement(In.Maski8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.ExtractLastActiveElement(In.Maski8(16), In.Vi8(18)));
        Check.Result(219, "Sve.ExtractLastActiveElement(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M220()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractLastActiveElement(In.Maski16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.ExtractLastActiveElement(In.Maski16(16), In.Vi16(18)));
        Check.Result(220, "Sve.ExtractLastActiveElement(Vector<short>, Vector<short>)", hash);
    }

    private static void M221()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractLastActiveElement(In.Masku32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.ExtractLastActiveElement(In.Masku32(16), In.Vu32(18)));
        Check.Result(221, "Sve.ExtractLastActiveElement(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M222()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractLastActiveElement(In.Masku64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.ExtractLastActiveElement(In.Masku64(16), In.Vu64(18)));
        Check.Result(222, "Sve.ExtractLastActiveElement(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M223()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractLastActiveElement(In.Masku16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.ExtractLastActiveElement(In.Masku16(16), In.Vu16(18)));
        Check.Result(223, "Sve.ExtractLastActiveElement(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M224()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractLastActiveElementScalar(In.Masku8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.ExtractLastActiveElementScalar(In.Masku8(16), In.Vu8(18)));
        Check.Result(224, "Sve.ExtractLastActiveElementScalar(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M225()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractLastActiveElementScalar(In.Maskf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.ExtractLastActiveElementScalar(In.Maskf64(16), In.Vf64(18)));
        Check.Result(225, "Sve.ExtractLastActiveElementScalar(Vector<double>, Vector<double>)", hash);
    }

    private static void M226()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractLastActiveElementScalar(In.Maskf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.ExtractLastActiveElementScalar(In.Maskf32(16), In.Vf32(18)));
        Check.Result(226, "Sve.ExtractLastActiveElementScalar(Vector<float>, Vector<float>)", hash);
    }

    private static void M227()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractLastActiveElementScalar(In.Maski32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.ExtractLastActiveElementScalar(In.Maski32(16), In.Vi32(18)));
        Check.Result(227, "Sve.ExtractLastActiveElementScalar(Vector<int>, Vector<int>)", hash);
    }

    private static void M228()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractLastActiveElementScalar(In.Maski64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.ExtractLastActiveElementScalar(In.Maski64(16), In.Vi64(18)));
        Check.Result(228, "Sve.ExtractLastActiveElementScalar(Vector<long>, Vector<long>)", hash);
    }

    private static void M229()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractLastActiveElementScalar(In.Maski8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.ExtractLastActiveElementScalar(In.Maski8(16), In.Vi8(18)));
        Check.Result(229, "Sve.ExtractLastActiveElementScalar(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M230()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractLastActiveElementScalar(In.Maski16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.ExtractLastActiveElementScalar(In.Maski16(16), In.Vi16(18)));
        Check.Result(230, "Sve.ExtractLastActiveElementScalar(Vector<short>, Vector<short>)", hash);
    }

    private static void M231()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractLastActiveElementScalar(In.Masku32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.ExtractLastActiveElementScalar(In.Masku32(16), In.Vu32(18)));
        Check.Result(231, "Sve.ExtractLastActiveElementScalar(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M232()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractLastActiveElementScalar(In.Masku64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.ExtractLastActiveElementScalar(In.Masku64(16), In.Vu64(18)));
        Check.Result(232, "Sve.ExtractLastActiveElementScalar(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M233()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractLastActiveElementScalar(In.Masku16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.ExtractLastActiveElementScalar(In.Masku16(16), In.Vu16(18)));
        Check.Result(233, "Sve.ExtractLastActiveElementScalar(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M234()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractVector(In.Vu8(0), In.Vu8(7), 10));
        hash = Hash.Add(hash, Sve.ExtractVector(In.Vu8(11), In.Vu8(18), 1));
        Check.Result(234, "Sve.ExtractVector(Vector<byte>, Vector<byte>, byte)", hash);
    }

    private static void M235()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractVector(In.Vf64(0), In.Vf64(7), 1));
        hash = Hash.Add(hash, Sve.ExtractVector(In.Vf64(11), In.Vf64(18), 1));
        Check.Result(235, "Sve.ExtractVector(Vector<double>, Vector<double>, byte)", hash);
    }

    private static void M236()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractVector(In.Vf32(0), In.Vf32(7), 3));
        hash = Hash.Add(hash, Sve.ExtractVector(In.Vf32(11), In.Vf32(18), 1));
        Check.Result(236, "Sve.ExtractVector(Vector<float>, Vector<float>, byte)", hash);
    }

    private static void M237()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractVector(In.Vi32(0), In.Vi32(7), 3));
        hash = Hash.Add(hash, Sve.ExtractVector(In.Vi32(11), In.Vi32(18), 1));
        Check.Result(237, "Sve.ExtractVector(Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M238()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractVector(In.Vi64(0), In.Vi64(7), 1));
        hash = Hash.Add(hash, Sve.ExtractVector(In.Vi64(11), In.Vi64(18), 1));
        Check.Result(238, "Sve.ExtractVector(Vector<long>, Vector<long>, byte)", hash);
    }

    private static void M239()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractVector(In.Vi8(0), In.Vi8(7), 10));
        hash = Hash.Add(hash, Sve.ExtractVector(In.Vi8(11), In.Vi8(18), 1));
        Check.Result(239, "Sve.ExtractVector(Vector<sbyte>, Vector<sbyte>, byte)", hash);
    }

    private static void M240()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractVector(In.Vi16(0), In.Vi16(7), 7));
        hash = Hash.Add(hash, Sve.ExtractVector(In.Vi16(11), In.Vi16(18), 1));
        Check.Result(240, "Sve.ExtractVector(Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M241()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractVector(In.Vu32(0), In.Vu32(7), 3));
        hash = Hash.Add(hash, Sve.ExtractVector(In.Vu32(11), In.Vu32(18), 1));
        Check.Result(241, "Sve.ExtractVector(Vector<uint>, Vector<uint>, byte)", hash);
    }

    private static void M242()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractVector(In.Vu64(0), In.Vu64(7), 1));
        hash = Hash.Add(hash, Sve.ExtractVector(In.Vu64(11), In.Vu64(18), 1));
        Check.Result(242, "Sve.ExtractVector(Vector<ulong>, Vector<ulong>, byte)", hash);
    }

    private static void M243()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ExtractVector(In.Vu16(0), In.Vu16(7), 7));
        hash = Hash.Add(hash, Sve.ExtractVector(In.Vu16(11), In.Vu16(18), 1));
        Check.Result(243, "Sve.ExtractVector(Vector<ushort>, Vector<ushort>, byte)", hash);
    }

    private static void M244()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.FloatingPointExponentialAccelerator(In.Vu32(0)));
        hash = Hash.Add(hash, Sve.FloatingPointExponentialAccelerator(In.Vu32(11)));
        Check.Result(244, "Sve.FloatingPointExponentialAccelerator(Vector<uint>)", hash);
    }

    private static void M245()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.FloatingPointExponentialAccelerator(In.Vu64(0)));
        hash = Hash.Add(hash, Sve.FloatingPointExponentialAccelerator(In.Vu64(11)));
        Check.Result(245, "Sve.FloatingPointExponentialAccelerator(Vector<ulong>)", hash);
    }

    private static void M246()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.FusedMultiplyAddBySelectedScalar(In.Vf64(0), In.Vf64(7), In.Vf64(14), 1));
        hash = Hash.Add(hash, Sve.FusedMultiplyAddBySelectedScalar(In.Vf64(11), In.Vf64(18), In.Vf64(25), 1));
        Check.Result(246, "Sve.FusedMultiplyAddBySelectedScalar(Vector<double>, Vector<double>, Vector<double>, byte)", hash);
    }

    private static void M247()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.FusedMultiplyAddBySelectedScalar(In.Vf32(0), In.Vf32(7), In.Vf32(14), 3));
        hash = Hash.Add(hash, Sve.FusedMultiplyAddBySelectedScalar(In.Vf32(11), In.Vf32(18), In.Vf32(25), 1));
        Check.Result(247, "Sve.FusedMultiplyAddBySelectedScalar(Vector<float>, Vector<float>, Vector<float>, byte)", hash);
    }

    private static void M248()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.FusedMultiplyAddNegated(In.Vf64(0), In.Vf64(7), In.Vf64(14)));
        hash = Hash.Add(hash, Sve.FusedMultiplyAddNegated(In.Vf64(11), In.Vf64(18), In.Vf64(25)));
        Check.Result(248, "Sve.FusedMultiplyAddNegated(Vector<double>, Vector<double>, Vector<double>)", hash);
    }

    private static void M249()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.FusedMultiplyAddNegated(In.Vf32(0), In.Vf32(7), In.Vf32(14)));
        hash = Hash.Add(hash, Sve.FusedMultiplyAddNegated(In.Vf32(11), In.Vf32(18), In.Vf32(25)));
        Check.Result(249, "Sve.FusedMultiplyAddNegated(Vector<float>, Vector<float>, Vector<float>)", hash);
    }

    private static void M250()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.FusedMultiplySubtractBySelectedScalar(In.Vf64(0), In.Vf64(7), In.Vf64(14), 1));
        hash = Hash.Add(hash, Sve.FusedMultiplySubtractBySelectedScalar(In.Vf64(11), In.Vf64(18), In.Vf64(25), 1));
        Check.Result(250, "Sve.FusedMultiplySubtractBySelectedScalar(Vector<double>, Vector<double>, Vector<double>, byte)", hash);
    }

    private static void M251()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.FusedMultiplySubtractBySelectedScalar(In.Vf32(0), In.Vf32(7), In.Vf32(14), 3));
        hash = Hash.Add(hash, Sve.FusedMultiplySubtractBySelectedScalar(In.Vf32(11), In.Vf32(18), In.Vf32(25), 1));
        Check.Result(251, "Sve.FusedMultiplySubtractBySelectedScalar(Vector<float>, Vector<float>, Vector<float>, byte)", hash);
    }

    private static void M252()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.FusedMultiplySubtractNegated(In.Vf64(0), In.Vf64(7), In.Vf64(14)));
        hash = Hash.Add(hash, Sve.FusedMultiplySubtractNegated(In.Vf64(11), In.Vf64(18), In.Vf64(25)));
        Check.Result(252, "Sve.FusedMultiplySubtractNegated(Vector<double>, Vector<double>, Vector<double>)", hash);
    }

    private static void M253()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.FusedMultiplySubtractNegated(In.Vf32(0), In.Vf32(7), In.Vf32(14)));
        hash = Hash.Add(hash, Sve.FusedMultiplySubtractNegated(In.Vf32(11), In.Vf32(18), In.Vf32(25)));
        Check.Result(253, "Sve.FusedMultiplySubtractNegated(Vector<float>, Vector<float>, Vector<float>)", hash);
    }

    private static void M254()
    {
        ulong hash = Hash.Start;
        Sve.SetFfr(Sve.CreateWhileLessThanMaskByte(0, 5));
        hash = Hash.Add(hash, Sve.GetFfrByte());
        Sve.SetFfr(Sve.CreateWhileLessThanMaskByte(0, 12));
        hash = Hash.Add(hash, Sve.GetFfrByte());
        Check.Result(254, "Sve.GetFfrByte()", hash);
    }

    private static void M255()
    {
        ulong hash = Hash.Start;
        Sve.SetFfr(Sve.CreateWhileLessThanMaskByte(0, 5));
        hash = Hash.Add(hash, Sve.GetFfrDouble());
        Sve.SetFfr(Sve.CreateWhileLessThanMaskByte(0, 12));
        hash = Hash.Add(hash, Sve.GetFfrDouble());
        Check.Result(255, "Sve.GetFfrDouble()", hash);
    }

    private static void M256()
    {
        ulong hash = Hash.Start;
        Sve.SetFfr(Sve.CreateWhileLessThanMaskByte(0, 5));
        hash = Hash.Add(hash, Sve.GetFfrInt16());
        Sve.SetFfr(Sve.CreateWhileLessThanMaskByte(0, 12));
        hash = Hash.Add(hash, Sve.GetFfrInt16());
        Check.Result(256, "Sve.GetFfrInt16()", hash);
    }

    private static void M257()
    {
        ulong hash = Hash.Start;
        Sve.SetFfr(Sve.CreateWhileLessThanMaskByte(0, 5));
        hash = Hash.Add(hash, Sve.GetFfrInt32());
        Sve.SetFfr(Sve.CreateWhileLessThanMaskByte(0, 12));
        hash = Hash.Add(hash, Sve.GetFfrInt32());
        Check.Result(257, "Sve.GetFfrInt32()", hash);
    }

    private static void M258()
    {
        ulong hash = Hash.Start;
        Sve.SetFfr(Sve.CreateWhileLessThanMaskByte(0, 5));
        hash = Hash.Add(hash, Sve.GetFfrInt64());
        Sve.SetFfr(Sve.CreateWhileLessThanMaskByte(0, 12));
        hash = Hash.Add(hash, Sve.GetFfrInt64());
        Check.Result(258, "Sve.GetFfrInt64()", hash);
    }

    private static void M259()
    {
        ulong hash = Hash.Start;
        Sve.SetFfr(Sve.CreateWhileLessThanMaskByte(0, 5));
        hash = Hash.Add(hash, Sve.GetFfrSByte());
        Sve.SetFfr(Sve.CreateWhileLessThanMaskByte(0, 12));
        hash = Hash.Add(hash, Sve.GetFfrSByte());
        Check.Result(259, "Sve.GetFfrSByte()", hash);
    }

    private static void M260()
    {
        ulong hash = Hash.Start;
        Sve.SetFfr(Sve.CreateWhileLessThanMaskByte(0, 5));
        hash = Hash.Add(hash, Sve.GetFfrSingle());
        Sve.SetFfr(Sve.CreateWhileLessThanMaskByte(0, 12));
        hash = Hash.Add(hash, Sve.GetFfrSingle());
        Check.Result(260, "Sve.GetFfrSingle()", hash);
    }

    private static void M261()
    {
        ulong hash = Hash.Start;
        Sve.SetFfr(Sve.CreateWhileLessThanMaskByte(0, 5));
        hash = Hash.Add(hash, Sve.GetFfrUInt16());
        Sve.SetFfr(Sve.CreateWhileLessThanMaskByte(0, 12));
        hash = Hash.Add(hash, Sve.GetFfrUInt16());
        Check.Result(261, "Sve.GetFfrUInt16()", hash);
    }

    private static void M262()
    {
        ulong hash = Hash.Start;
        Sve.SetFfr(Sve.CreateWhileLessThanMaskByte(0, 5));
        hash = Hash.Add(hash, Sve.GetFfrUInt32());
        Sve.SetFfr(Sve.CreateWhileLessThanMaskByte(0, 12));
        hash = Hash.Add(hash, Sve.GetFfrUInt32());
        Check.Result(262, "Sve.GetFfrUInt32()", hash);
    }

    private static void M263()
    {
        ulong hash = Hash.Start;
        Sve.SetFfr(Sve.CreateWhileLessThanMaskByte(0, 5));
        hash = Hash.Add(hash, Sve.GetFfrUInt64());
        Sve.SetFfr(Sve.CreateWhileLessThanMaskByte(0, 12));
        hash = Hash.Add(hash, Sve.GetFfrUInt64());
        Check.Result(263, "Sve.GetFfrUInt64()", hash);
    }

    private static void M264()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.InsertIntoShiftedVector(In.Vu8(0), Data.U8[10]));
        hash = Hash.Add(hash, Sve.InsertIntoShiftedVector(In.Vu8(11), Data.U8[21]));
        Check.Result(264, "Sve.InsertIntoShiftedVector(Vector<byte>, byte)", hash);
    }

    private static void M265()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.InsertIntoShiftedVector(In.Vf64(0), Data.F64[10]));
        hash = Hash.Add(hash, Sve.InsertIntoShiftedVector(In.Vf64(11), Data.F64[21]));
        Check.Result(265, "Sve.InsertIntoShiftedVector(Vector<double>, double)", hash);
    }

    private static void M266()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.InsertIntoShiftedVector(In.Vf32(0), Data.F32[10]));
        hash = Hash.Add(hash, Sve.InsertIntoShiftedVector(In.Vf32(11), Data.F32[21]));
        Check.Result(266, "Sve.InsertIntoShiftedVector(Vector<float>, float)", hash);
    }

    private static void M267()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.InsertIntoShiftedVector(In.Vi32(0), Data.I32[10]));
        hash = Hash.Add(hash, Sve.InsertIntoShiftedVector(In.Vi32(11), Data.I32[21]));
        Check.Result(267, "Sve.InsertIntoShiftedVector(Vector<int>, int)", hash);
    }

    private static void M268()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.InsertIntoShiftedVector(In.Vi64(0), Data.I64[10]));
        hash = Hash.Add(hash, Sve.InsertIntoShiftedVector(In.Vi64(11), Data.I64[21]));
        Check.Result(268, "Sve.InsertIntoShiftedVector(Vector<long>, long)", hash);
    }

    private static void M269()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.InsertIntoShiftedVector(In.Vi8(0), Data.I8[10]));
        hash = Hash.Add(hash, Sve.InsertIntoShiftedVector(In.Vi8(11), Data.I8[21]));
        Check.Result(269, "Sve.InsertIntoShiftedVector(Vector<sbyte>, sbyte)", hash);
    }

    private static void M270()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.InsertIntoShiftedVector(In.Vi16(0), Data.I16[10]));
        hash = Hash.Add(hash, Sve.InsertIntoShiftedVector(In.Vi16(11), Data.I16[21]));
        Check.Result(270, "Sve.InsertIntoShiftedVector(Vector<short>, short)", hash);
    }

    private static void M271()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.InsertIntoShiftedVector(In.Vu32(0), Data.U32[10]));
        hash = Hash.Add(hash, Sve.InsertIntoShiftedVector(In.Vu32(11), Data.U32[21]));
        Check.Result(271, "Sve.InsertIntoShiftedVector(Vector<uint>, uint)", hash);
    }

    private static void M272()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.InsertIntoShiftedVector(In.Vu64(0), Data.U64[10]));
        hash = Hash.Add(hash, Sve.InsertIntoShiftedVector(In.Vu64(11), Data.U64[21]));
        Check.Result(272, "Sve.InsertIntoShiftedVector(Vector<ulong>, ulong)", hash);
    }

    private static void M273()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.InsertIntoShiftedVector(In.Vu16(0), Data.U16[10]));
        hash = Hash.Add(hash, Sve.InsertIntoShiftedVector(In.Vu16(11), Data.U16[21]));
        Check.Result(273, "Sve.InsertIntoShiftedVector(Vector<ushort>, ushort)", hash);
    }

    private static void M274()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.LeadingSignCount(In.Vi32(0)));
        hash = Hash.Add(hash, Sve.LeadingSignCount(In.Vi32(11)));
        Check.Result(274, "Sve.LeadingSignCount(Vector<int>)", hash);
    }

    private static void M275()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.LeadingSignCount(In.Vi64(0)));
        hash = Hash.Add(hash, Sve.LeadingSignCount(In.Vi64(11)));
        Check.Result(275, "Sve.LeadingSignCount(Vector<long>)", hash);
    }

    private static void M276()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.LeadingSignCount(In.Vi8(0)));
        hash = Hash.Add(hash, Sve.LeadingSignCount(In.Vi8(11)));
        Check.Result(276, "Sve.LeadingSignCount(Vector<sbyte>)", hash);
    }

    private static void M277()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.LeadingSignCount(In.Vi16(0)));
        hash = Hash.Add(hash, Sve.LeadingSignCount(In.Vi16(11)));
        Check.Result(277, "Sve.LeadingSignCount(Vector<short>)", hash);
    }

    private static void M278()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.LeadingZeroCount(In.Vu8(0)));
        hash = Hash.Add(hash, Sve.LeadingZeroCount(In.Vu8(11)));
        Check.Result(278, "Sve.LeadingZeroCount(Vector<byte>)", hash);
    }

    private static void M279()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.LeadingZeroCount(In.Vi32(0)));
        hash = Hash.Add(hash, Sve.LeadingZeroCount(In.Vi32(11)));
        Check.Result(279, "Sve.LeadingZeroCount(Vector<int>)", hash);
    }

    private static void M280()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.LeadingZeroCount(In.Vi64(0)));
        hash = Hash.Add(hash, Sve.LeadingZeroCount(In.Vi64(11)));
        Check.Result(280, "Sve.LeadingZeroCount(Vector<long>)", hash);
    }

    private static void M281()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.LeadingZeroCount(In.Vi8(0)));
        hash = Hash.Add(hash, Sve.LeadingZeroCount(In.Vi8(11)));
        Check.Result(281, "Sve.LeadingZeroCount(Vector<sbyte>)", hash);
    }

    private static void M282()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.LeadingZeroCount(In.Vi16(0)));
        hash = Hash.Add(hash, Sve.LeadingZeroCount(In.Vi16(11)));
        Check.Result(282, "Sve.LeadingZeroCount(Vector<short>)", hash);
    }

    private static void M283()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.LeadingZeroCount(In.Vu32(0)));
        hash = Hash.Add(hash, Sve.LeadingZeroCount(In.Vu32(11)));
        Check.Result(283, "Sve.LeadingZeroCount(Vector<uint>)", hash);
    }

    private static void M284()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.LeadingZeroCount(In.Vu64(0)));
        hash = Hash.Add(hash, Sve.LeadingZeroCount(In.Vu64(11)));
        Check.Result(284, "Sve.LeadingZeroCount(Vector<ulong>)", hash);
    }

    private static void M285()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.LeadingZeroCount(In.Vu16(0)));
        hash = Hash.Add(hash, Sve.LeadingZeroCount(In.Vu16(11)));
        Check.Result(285, "Sve.LeadingZeroCount(Vector<ushort>)", hash);
    }

    private static void M286()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MultiplyAddRotateComplex(In.Vf64(0), In.Vf64(7), In.Vf64(14), 3));
        hash = Hash.Add(hash, Sve.MultiplyAddRotateComplex(In.Vf64(11), In.Vf64(18), In.Vf64(25), 1));
        Check.Result(286, "Sve.MultiplyAddRotateComplex(Vector<double>, Vector<double>, Vector<double>, byte)", hash);
    }

    private static void M287()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MultiplyAddRotateComplex(In.Vf32(0), In.Vf32(7), In.Vf32(14), 3));
        hash = Hash.Add(hash, Sve.MultiplyAddRotateComplex(In.Vf32(11), In.Vf32(18), In.Vf32(25), 1));
        Check.Result(287, "Sve.MultiplyAddRotateComplex(Vector<float>, Vector<float>, Vector<float>, byte)", hash);
    }

    private static void M288()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MultiplyAddRotateComplexBySelectedScalar(In.Vf32(0), In.Vf32(7), In.Vf32(14), 1, 3));
        hash = Hash.Add(hash, Sve.MultiplyAddRotateComplexBySelectedScalar(In.Vf32(11), In.Vf32(18), In.Vf32(25), 1, 1));
        Check.Result(288, "Sve.MultiplyAddRotateComplexBySelectedScalar(Vector<float>, Vector<float>, Vector<float>, byte, byte)", hash);
    }

    private static void M289()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MultiplyBySelectedScalar(In.Vf64(0), In.Vf64(7), 1));
        hash = Hash.Add(hash, Sve.MultiplyBySelectedScalar(In.Vf64(11), In.Vf64(18), 1));
        Check.Result(289, "Sve.MultiplyBySelectedScalar(Vector<double>, Vector<double>, byte)", hash);
    }

    private static void M290()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MultiplyBySelectedScalar(In.Vf32(0), In.Vf32(7), 3));
        hash = Hash.Add(hash, Sve.MultiplyBySelectedScalar(In.Vf32(11), In.Vf32(18), 1));
        Check.Result(290, "Sve.MultiplyBySelectedScalar(Vector<float>, Vector<float>, byte)", hash);
    }

    private static void M291()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MultiplyExtended(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.MultiplyExtended(In.Vf64(11), In.Vf64(18)));
        Check.Result(291, "Sve.MultiplyExtended(Vector<double>, Vector<double>)", hash);
    }

    private static void M292()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MultiplyExtended(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.MultiplyExtended(In.Vf32(11), In.Vf32(18)));
        Check.Result(292, "Sve.MultiplyExtended(Vector<float>, Vector<float>)", hash);
    }

    private static void M293()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.PopCount(In.Vu8(0)));
        hash = Hash.Add(hash, Sve.PopCount(In.Vu8(11)));
        Check.Result(293, "Sve.PopCount(Vector<byte>)", hash);
    }

    private static void M294()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.PopCount(In.Vf64(0)));
        hash = Hash.Add(hash, Sve.PopCount(In.Vf64(11)));
        Check.Result(294, "Sve.PopCount(Vector<double>)", hash);
    }

    private static void M295()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.PopCount(In.Vf32(0)));
        hash = Hash.Add(hash, Sve.PopCount(In.Vf32(11)));
        Check.Result(295, "Sve.PopCount(Vector<float>)", hash);
    }

    private static void M296()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.PopCount(In.Vi32(0)));
        hash = Hash.Add(hash, Sve.PopCount(In.Vi32(11)));
        Check.Result(296, "Sve.PopCount(Vector<int>)", hash);
    }

    private static void M297()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.PopCount(In.Vi64(0)));
        hash = Hash.Add(hash, Sve.PopCount(In.Vi64(11)));
        Check.Result(297, "Sve.PopCount(Vector<long>)", hash);
    }

    private static void M298()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.PopCount(In.Vi8(0)));
        hash = Hash.Add(hash, Sve.PopCount(In.Vi8(11)));
        Check.Result(298, "Sve.PopCount(Vector<sbyte>)", hash);
    }

    private static void M299()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.PopCount(In.Vi16(0)));
        hash = Hash.Add(hash, Sve.PopCount(In.Vi16(11)));
        Check.Result(299, "Sve.PopCount(Vector<short>)", hash);
    }

    private static void M300()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.PopCount(In.Vu32(0)));
        hash = Hash.Add(hash, Sve.PopCount(In.Vu32(11)));
        Check.Result(300, "Sve.PopCount(Vector<uint>)", hash);
    }

    private static void M301()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.PopCount(In.Vu64(0)));
        hash = Hash.Add(hash, Sve.PopCount(In.Vu64(11)));
        Check.Result(301, "Sve.PopCount(Vector<ulong>)", hash);
    }

    private static void M302()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.PopCount(In.Vu16(0)));
        hash = Hash.Add(hash, Sve.PopCount(In.Vu16(11)));
        Check.Result(302, "Sve.PopCount(Vector<ushort>)", hash);
    }

    private static void M303()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReciprocalEstimate(In.Vf64(0)));
        hash = Hash.Add(hash, Sve.ReciprocalEstimate(In.Vf64(11)));
        Check.Result(303, "Sve.ReciprocalEstimate(Vector<double>)", hash);
    }

    private static void M304()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReciprocalEstimate(In.Vf32(0)));
        hash = Hash.Add(hash, Sve.ReciprocalEstimate(In.Vf32(11)));
        Check.Result(304, "Sve.ReciprocalEstimate(Vector<float>)", hash);
    }

    private static void M305()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReciprocalExponent(In.Vf64(0)));
        hash = Hash.Add(hash, Sve.ReciprocalExponent(In.Vf64(11)));
        Check.Result(305, "Sve.ReciprocalExponent(Vector<double>)", hash);
    }

    private static void M306()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReciprocalExponent(In.Vf32(0)));
        hash = Hash.Add(hash, Sve.ReciprocalExponent(In.Vf32(11)));
        Check.Result(306, "Sve.ReciprocalExponent(Vector<float>)", hash);
    }

    private static void M307()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReciprocalSqrtEstimate(In.Vf64(0)));
        hash = Hash.Add(hash, Sve.ReciprocalSqrtEstimate(In.Vf64(11)));
        Check.Result(307, "Sve.ReciprocalSqrtEstimate(Vector<double>)", hash);
    }

    private static void M308()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReciprocalSqrtEstimate(In.Vf32(0)));
        hash = Hash.Add(hash, Sve.ReciprocalSqrtEstimate(In.Vf32(11)));
        Check.Result(308, "Sve.ReciprocalSqrtEstimate(Vector<float>)", hash);
    }

    private static void M309()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReciprocalSqrtStep(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.ReciprocalSqrtStep(In.Vf64(11), In.Vf64(18)));
        Check.Result(309, "Sve.ReciprocalSqrtStep(Vector<double>, Vector<double>)", hash);
    }

    private static void M310()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReciprocalSqrtStep(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.ReciprocalSqrtStep(In.Vf32(11), In.Vf32(18)));
        Check.Result(310, "Sve.ReciprocalSqrtStep(Vector<float>, Vector<float>)", hash);
    }

    private static void M311()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReciprocalStep(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.ReciprocalStep(In.Vf64(11), In.Vf64(18)));
        Check.Result(311, "Sve.ReciprocalStep(Vector<double>, Vector<double>)", hash);
    }

    private static void M312()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReciprocalStep(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.ReciprocalStep(In.Vf32(11), In.Vf32(18)));
        Check.Result(312, "Sve.ReciprocalStep(Vector<float>, Vector<float>)", hash);
    }

    private static void M313()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseBits(In.Vu8(0)));
        hash = Hash.Add(hash, Sve.ReverseBits(In.Vu8(11)));
        Check.Result(313, "Sve.ReverseBits(Vector<byte>)", hash);
    }

    private static void M314()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseBits(In.Vi32(0)));
        hash = Hash.Add(hash, Sve.ReverseBits(In.Vi32(11)));
        Check.Result(314, "Sve.ReverseBits(Vector<int>)", hash);
    }

    private static void M315()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseBits(In.Vi64(0)));
        hash = Hash.Add(hash, Sve.ReverseBits(In.Vi64(11)));
        Check.Result(315, "Sve.ReverseBits(Vector<long>)", hash);
    }

    private static void M316()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseBits(In.Vi8(0)));
        hash = Hash.Add(hash, Sve.ReverseBits(In.Vi8(11)));
        Check.Result(316, "Sve.ReverseBits(Vector<sbyte>)", hash);
    }

    private static void M317()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseBits(In.Vi16(0)));
        hash = Hash.Add(hash, Sve.ReverseBits(In.Vi16(11)));
        Check.Result(317, "Sve.ReverseBits(Vector<short>)", hash);
    }

    private static void M318()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseBits(In.Vu32(0)));
        hash = Hash.Add(hash, Sve.ReverseBits(In.Vu32(11)));
        Check.Result(318, "Sve.ReverseBits(Vector<uint>)", hash);
    }

    private static void M319()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseBits(In.Vu64(0)));
        hash = Hash.Add(hash, Sve.ReverseBits(In.Vu64(11)));
        Check.Result(319, "Sve.ReverseBits(Vector<ulong>)", hash);
    }

    private static void M320()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseBits(In.Vu16(0)));
        hash = Hash.Add(hash, Sve.ReverseBits(In.Vu16(11)));
        Check.Result(320, "Sve.ReverseBits(Vector<ushort>)", hash);
    }

    private static void M321()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseElement(In.Vu8(0)));
        hash = Hash.Add(hash, Sve.ReverseElement(In.Vu8(11)));
        Check.Result(321, "Sve.ReverseElement(Vector<byte>)", hash);
    }

    private static void M322()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseElement(In.Vf64(0)));
        hash = Hash.Add(hash, Sve.ReverseElement(In.Vf64(11)));
        Check.Result(322, "Sve.ReverseElement(Vector<double>)", hash);
    }

    private static void M323()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseElement(In.Vf32(0)));
        hash = Hash.Add(hash, Sve.ReverseElement(In.Vf32(11)));
        Check.Result(323, "Sve.ReverseElement(Vector<float>)", hash);
    }

    private static void M324()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseElement(In.Vi32(0)));
        hash = Hash.Add(hash, Sve.ReverseElement(In.Vi32(11)));
        Check.Result(324, "Sve.ReverseElement(Vector<int>)", hash);
    }

    private static void M325()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseElement(In.Vi64(0)));
        hash = Hash.Add(hash, Sve.ReverseElement(In.Vi64(11)));
        Check.Result(325, "Sve.ReverseElement(Vector<long>)", hash);
    }

    private static void M326()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseElement(In.Vi8(0)));
        hash = Hash.Add(hash, Sve.ReverseElement(In.Vi8(11)));
        Check.Result(326, "Sve.ReverseElement(Vector<sbyte>)", hash);
    }

    private static void M327()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseElement(In.Vi16(0)));
        hash = Hash.Add(hash, Sve.ReverseElement(In.Vi16(11)));
        Check.Result(327, "Sve.ReverseElement(Vector<short>)", hash);
    }

    private static void M328()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseElement(In.Vu32(0)));
        hash = Hash.Add(hash, Sve.ReverseElement(In.Vu32(11)));
        Check.Result(328, "Sve.ReverseElement(Vector<uint>)", hash);
    }

    private static void M329()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseElement(In.Vu64(0)));
        hash = Hash.Add(hash, Sve.ReverseElement(In.Vu64(11)));
        Check.Result(329, "Sve.ReverseElement(Vector<ulong>)", hash);
    }

    private static void M330()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseElement(In.Vu16(0)));
        hash = Hash.Add(hash, Sve.ReverseElement(In.Vu16(11)));
        Check.Result(330, "Sve.ReverseElement(Vector<ushort>)", hash);
    }

    private static void M331()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseElement16(In.Vi32(0)));
        hash = Hash.Add(hash, Sve.ReverseElement16(In.Vi32(11)));
        Check.Result(331, "Sve.ReverseElement16(Vector<int>)", hash);
    }

    private static void M332()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseElement16(In.Vi64(0)));
        hash = Hash.Add(hash, Sve.ReverseElement16(In.Vi64(11)));
        Check.Result(332, "Sve.ReverseElement16(Vector<long>)", hash);
    }

    private static void M333()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseElement16(In.Vu32(0)));
        hash = Hash.Add(hash, Sve.ReverseElement16(In.Vu32(11)));
        Check.Result(333, "Sve.ReverseElement16(Vector<uint>)", hash);
    }

    private static void M334()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseElement16(In.Vu64(0)));
        hash = Hash.Add(hash, Sve.ReverseElement16(In.Vu64(11)));
        Check.Result(334, "Sve.ReverseElement16(Vector<ulong>)", hash);
    }

    private static void M335()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseElement32(In.Vi64(0)));
        hash = Hash.Add(hash, Sve.ReverseElement32(In.Vi64(11)));
        Check.Result(335, "Sve.ReverseElement32(Vector<long>)", hash);
    }

    private static void M336()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseElement32(In.Vu64(0)));
        hash = Hash.Add(hash, Sve.ReverseElement32(In.Vu64(11)));
        Check.Result(336, "Sve.ReverseElement32(Vector<ulong>)", hash);
    }

    private static void M337()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseElement8(In.Vi32(0)));
        hash = Hash.Add(hash, Sve.ReverseElement8(In.Vi32(11)));
        Check.Result(337, "Sve.ReverseElement8(Vector<int>)", hash);
    }

    private static void M338()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseElement8(In.Vi64(0)));
        hash = Hash.Add(hash, Sve.ReverseElement8(In.Vi64(11)));
        Check.Result(338, "Sve.ReverseElement8(Vector<long>)", hash);
    }

    private static void M339()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseElement8(In.Vi16(0)));
        hash = Hash.Add(hash, Sve.ReverseElement8(In.Vi16(11)));
        Check.Result(339, "Sve.ReverseElement8(Vector<short>)", hash);
    }

    private static void M340()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseElement8(In.Vu32(0)));
        hash = Hash.Add(hash, Sve.ReverseElement8(In.Vu32(11)));
        Check.Result(340, "Sve.ReverseElement8(Vector<uint>)", hash);
    }

    private static void M341()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseElement8(In.Vu64(0)));
        hash = Hash.Add(hash, Sve.ReverseElement8(In.Vu64(11)));
        Check.Result(341, "Sve.ReverseElement8(Vector<ulong>)", hash);
    }

    private static void M342()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ReverseElement8(In.Vu16(0)));
        hash = Hash.Add(hash, Sve.ReverseElement8(In.Vu16(11)));
        Check.Result(342, "Sve.ReverseElement8(Vector<ushort>)", hash);
    }

    private static void M343()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.RoundAwayFromZero(In.Vf64(0)));
        hash = Hash.Add(hash, Sve.RoundAwayFromZero(In.Vf64(11)));
        Check.Result(343, "Sve.RoundAwayFromZero(Vector<double>)", hash);
    }

    private static void M344()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.RoundAwayFromZero(In.Vf32(0)));
        hash = Hash.Add(hash, Sve.RoundAwayFromZero(In.Vf32(11)));
        Check.Result(344, "Sve.RoundAwayFromZero(Vector<float>)", hash);
    }

    private static void M345()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.RoundToNearest(In.Vf64(0)));
        hash = Hash.Add(hash, Sve.RoundToNearest(In.Vf64(11)));
        Check.Result(345, "Sve.RoundToNearest(Vector<double>)", hash);
    }

    private static void M346()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.RoundToNearest(In.Vf32(0)));
        hash = Hash.Add(hash, Sve.RoundToNearest(In.Vf32(11)));
        Check.Result(346, "Sve.RoundToNearest(Vector<float>)", hash);
    }

    private static void M347()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.RoundToNegativeInfinity(In.Vf64(0)));
        hash = Hash.Add(hash, Sve.RoundToNegativeInfinity(In.Vf64(11)));
        Check.Result(347, "Sve.RoundToNegativeInfinity(Vector<double>)", hash);
    }

    private static void M348()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.RoundToNegativeInfinity(In.Vf32(0)));
        hash = Hash.Add(hash, Sve.RoundToNegativeInfinity(In.Vf32(11)));
        Check.Result(348, "Sve.RoundToNegativeInfinity(Vector<float>)", hash);
    }

    private static void M349()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.RoundToPositiveInfinity(In.Vf64(0)));
        hash = Hash.Add(hash, Sve.RoundToPositiveInfinity(In.Vf64(11)));
        Check.Result(349, "Sve.RoundToPositiveInfinity(Vector<double>)", hash);
    }

    private static void M350()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.RoundToPositiveInfinity(In.Vf32(0)));
        hash = Hash.Add(hash, Sve.RoundToPositiveInfinity(In.Vf32(11)));
        Check.Result(350, "Sve.RoundToPositiveInfinity(Vector<float>)", hash);
    }

    private static void M351()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.RoundToZero(In.Vf64(0)));
        hash = Hash.Add(hash, Sve.RoundToZero(In.Vf64(11)));
        Check.Result(351, "Sve.RoundToZero(Vector<double>)", hash);
    }

    private static void M352()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.RoundToZero(In.Vf32(0)));
        hash = Hash.Add(hash, Sve.RoundToZero(In.Vf32(11)));
        Check.Result(352, "Sve.RoundToZero(Vector<float>)", hash);
    }

    private static void M353()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy16BitElementCount(In.Vi16(0), 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy16BitElementCount(In.Vi16(11), 2, SveMaskPattern.VectorCount2));
        Check.Result(353, "Sve.SaturatingDecrementBy16BitElementCount(Vector<short>, byte, SveMaskPattern)", hash);
    }

    private static void M354()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy16BitElementCount(In.Vu16(0), 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy16BitElementCount(In.Vu16(11), 2, SveMaskPattern.VectorCount2));
        Check.Result(354, "Sve.SaturatingDecrementBy16BitElementCount(Vector<ushort>, byte, SveMaskPattern)", hash);
    }

    private static void M355()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy16BitElementCount(Data.I32[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy16BitElementCount(Data.I32[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(355, "Sve.SaturatingDecrementBy16BitElementCount(int, byte, SveMaskPattern)", hash);
    }

    private static void M356()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy16BitElementCount(Data.I64[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy16BitElementCount(Data.I64[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(356, "Sve.SaturatingDecrementBy16BitElementCount(long, byte, SveMaskPattern)", hash);
    }

    private static void M357()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy16BitElementCount(Data.U32[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy16BitElementCount(Data.U32[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(357, "Sve.SaturatingDecrementBy16BitElementCount(uint, byte, SveMaskPattern)", hash);
    }

    private static void M358()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy16BitElementCount(Data.U64[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy16BitElementCount(Data.U64[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(358, "Sve.SaturatingDecrementBy16BitElementCount(ulong, byte, SveMaskPattern)", hash);
    }

    private static void M359()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy32BitElementCount(In.Vi32(0), 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy32BitElementCount(In.Vi32(11), 2, SveMaskPattern.VectorCount2));
        Check.Result(359, "Sve.SaturatingDecrementBy32BitElementCount(Vector<int>, byte, SveMaskPattern)", hash);
    }

    private static void M360()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy32BitElementCount(In.Vu32(0), 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy32BitElementCount(In.Vu32(11), 2, SveMaskPattern.VectorCount2));
        Check.Result(360, "Sve.SaturatingDecrementBy32BitElementCount(Vector<uint>, byte, SveMaskPattern)", hash);
    }

    private static void M361()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy32BitElementCount(Data.I32[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy32BitElementCount(Data.I32[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(361, "Sve.SaturatingDecrementBy32BitElementCount(int, byte, SveMaskPattern)", hash);
    }

    private static void M362()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy32BitElementCount(Data.I64[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy32BitElementCount(Data.I64[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(362, "Sve.SaturatingDecrementBy32BitElementCount(long, byte, SveMaskPattern)", hash);
    }

    private static void M363()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy32BitElementCount(Data.U32[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy32BitElementCount(Data.U32[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(363, "Sve.SaturatingDecrementBy32BitElementCount(uint, byte, SveMaskPattern)", hash);
    }

    private static void M364()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy32BitElementCount(Data.U64[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy32BitElementCount(Data.U64[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(364, "Sve.SaturatingDecrementBy32BitElementCount(ulong, byte, SveMaskPattern)", hash);
    }

    private static void M365()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy64BitElementCount(In.Vi64(0), 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy64BitElementCount(In.Vi64(11), 2, SveMaskPattern.VectorCount2));
        Check.Result(365, "Sve.SaturatingDecrementBy64BitElementCount(Vector<long>, byte, SveMaskPattern)", hash);
    }

    private static void M366()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy64BitElementCount(In.Vu64(0), 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy64BitElementCount(In.Vu64(11), 2, SveMaskPattern.VectorCount2));
        Check.Result(366, "Sve.SaturatingDecrementBy64BitElementCount(Vector<ulong>, byte, SveMaskPattern)", hash);
    }

    private static void M367()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy64BitElementCount(Data.I32[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy64BitElementCount(Data.I32[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(367, "Sve.SaturatingDecrementBy64BitElementCount(int, byte, SveMaskPattern)", hash);
    }

    private static void M368()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy64BitElementCount(Data.I64[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy64BitElementCount(Data.I64[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(368, "Sve.SaturatingDecrementBy64BitElementCount(long, byte, SveMaskPattern)", hash);
    }

    private static void M369()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy64BitElementCount(Data.U32[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy64BitElementCount(Data.U32[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(369, "Sve.SaturatingDecrementBy64BitElementCount(uint, byte, SveMaskPattern)", hash);
    }

    private static void M370()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy64BitElementCount(Data.U64[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy64BitElementCount(Data.U64[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(370, "Sve.SaturatingDecrementBy64BitElementCount(ulong, byte, SveMaskPattern)", hash);
    }

    private static void M371()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy8BitElementCount(Data.I32[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy8BitElementCount(Data.I32[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(371, "Sve.SaturatingDecrementBy8BitElementCount(int, byte, SveMaskPattern)", hash);
    }

    private static void M372()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy8BitElementCount(Data.I64[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy8BitElementCount(Data.I64[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(372, "Sve.SaturatingDecrementBy8BitElementCount(long, byte, SveMaskPattern)", hash);
    }

    private static void M373()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy8BitElementCount(Data.U32[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy8BitElementCount(Data.U32[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(373, "Sve.SaturatingDecrementBy8BitElementCount(uint, byte, SveMaskPattern)", hash);
    }

    private static void M374()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy8BitElementCount(Data.U64[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingDecrementBy8BitElementCount(Data.U64[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(374, "Sve.SaturatingDecrementBy8BitElementCount(ulong, byte, SveMaskPattern)", hash);
    }

    private static void M375()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(In.Vi32(0), In.Maski32(5)));
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(In.Vi32(11), In.Maski32(21)));
        Check.Result(375, "Sve.SaturatingDecrementByActiveElementCount(Vector<int>, Vector<int>)", hash);
    }

    private static void M376()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(In.Vi64(0), In.Maski64(5)));
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(In.Vi64(11), In.Maski64(21)));
        Check.Result(376, "Sve.SaturatingDecrementByActiveElementCount(Vector<long>, Vector<long>)", hash);
    }

    private static void M377()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(In.Vi16(0), In.Maski16(5)));
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(In.Vi16(11), In.Maski16(21)));
        Check.Result(377, "Sve.SaturatingDecrementByActiveElementCount(Vector<short>, Vector<short>)", hash);
    }

    private static void M378()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(In.Vu32(0), In.Masku32(5)));
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(In.Vu32(11), In.Masku32(21)));
        Check.Result(378, "Sve.SaturatingDecrementByActiveElementCount(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M379()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(In.Vu64(0), In.Masku64(5)));
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(In.Vu64(11), In.Masku64(21)));
        Check.Result(379, "Sve.SaturatingDecrementByActiveElementCount(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M380()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(In.Vu16(0), In.Masku16(5)));
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(In.Vu16(11), In.Masku16(21)));
        Check.Result(380, "Sve.SaturatingDecrementByActiveElementCount(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M381()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.I32[3], In.Masku8(5)));
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.I32[14], In.Masku8(21)));
        Check.Result(381, "Sve.SaturatingDecrementByActiveElementCount(int, Vector<byte>)", hash);
    }

    private static void M382()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.I32[3], In.Masku32(5)));
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.I32[14], In.Masku32(21)));
        Check.Result(382, "Sve.SaturatingDecrementByActiveElementCount(int, Vector<uint>)", hash);
    }

    private static void M383()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.I32[3], In.Masku64(5)));
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.I32[14], In.Masku64(21)));
        Check.Result(383, "Sve.SaturatingDecrementByActiveElementCount(int, Vector<ulong>)", hash);
    }

    private static void M384()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.I32[3], In.Masku16(5)));
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.I32[14], In.Masku16(21)));
        Check.Result(384, "Sve.SaturatingDecrementByActiveElementCount(int, Vector<ushort>)", hash);
    }

    private static void M385()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.I64[3], In.Masku8(5)));
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.I64[14], In.Masku8(21)));
        Check.Result(385, "Sve.SaturatingDecrementByActiveElementCount(long, Vector<byte>)", hash);
    }

    private static void M386()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.I64[3], In.Masku32(5)));
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.I64[14], In.Masku32(21)));
        Check.Result(386, "Sve.SaturatingDecrementByActiveElementCount(long, Vector<uint>)", hash);
    }

    private static void M387()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.I64[3], In.Masku64(5)));
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.I64[14], In.Masku64(21)));
        Check.Result(387, "Sve.SaturatingDecrementByActiveElementCount(long, Vector<ulong>)", hash);
    }

    private static void M388()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.I64[3], In.Masku16(5)));
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.I64[14], In.Masku16(21)));
        Check.Result(388, "Sve.SaturatingDecrementByActiveElementCount(long, Vector<ushort>)", hash);
    }

    private static void M389()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.U32[3], In.Masku8(5)));
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.U32[14], In.Masku8(21)));
        Check.Result(389, "Sve.SaturatingDecrementByActiveElementCount(uint, Vector<byte>)", hash);
    }

    private static void M390()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.U32[3], In.Masku32(5)));
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.U32[14], In.Masku32(21)));
        Check.Result(390, "Sve.SaturatingDecrementByActiveElementCount(uint, Vector<uint>)", hash);
    }

    private static void M391()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.U32[3], In.Masku64(5)));
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.U32[14], In.Masku64(21)));
        Check.Result(391, "Sve.SaturatingDecrementByActiveElementCount(uint, Vector<ulong>)", hash);
    }

    private static void M392()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.U32[3], In.Masku16(5)));
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.U32[14], In.Masku16(21)));
        Check.Result(392, "Sve.SaturatingDecrementByActiveElementCount(uint, Vector<ushort>)", hash);
    }

    private static void M393()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.U64[3], In.Masku8(5)));
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.U64[14], In.Masku8(21)));
        Check.Result(393, "Sve.SaturatingDecrementByActiveElementCount(ulong, Vector<byte>)", hash);
    }

    private static void M394()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.U64[3], In.Masku32(5)));
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.U64[14], In.Masku32(21)));
        Check.Result(394, "Sve.SaturatingDecrementByActiveElementCount(ulong, Vector<uint>)", hash);
    }

    private static void M395()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.U64[3], In.Masku64(5)));
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.U64[14], In.Masku64(21)));
        Check.Result(395, "Sve.SaturatingDecrementByActiveElementCount(ulong, Vector<ulong>)", hash);
    }

    private static void M396()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.U64[3], In.Masku16(5)));
        hash = Hash.Add(hash, Sve.SaturatingDecrementByActiveElementCount(Data.U64[14], In.Masku16(21)));
        Check.Result(396, "Sve.SaturatingDecrementByActiveElementCount(ulong, Vector<ushort>)", hash);
    }

    private static void M397()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy16BitElementCount(In.Vi16(0), 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy16BitElementCount(In.Vi16(11), 2, SveMaskPattern.VectorCount2));
        Check.Result(397, "Sve.SaturatingIncrementBy16BitElementCount(Vector<short>, byte, SveMaskPattern)", hash);
    }

    private static void M398()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy16BitElementCount(In.Vu16(0), 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy16BitElementCount(In.Vu16(11), 2, SveMaskPattern.VectorCount2));
        Check.Result(398, "Sve.SaturatingIncrementBy16BitElementCount(Vector<ushort>, byte, SveMaskPattern)", hash);
    }

    private static void M399()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy16BitElementCount(Data.I32[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy16BitElementCount(Data.I32[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(399, "Sve.SaturatingIncrementBy16BitElementCount(int, byte, SveMaskPattern)", hash);
    }

    private static void M400()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy16BitElementCount(Data.I64[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy16BitElementCount(Data.I64[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(400, "Sve.SaturatingIncrementBy16BitElementCount(long, byte, SveMaskPattern)", hash);
    }

    private static void M401()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy16BitElementCount(Data.U32[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy16BitElementCount(Data.U32[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(401, "Sve.SaturatingIncrementBy16BitElementCount(uint, byte, SveMaskPattern)", hash);
    }

    private static void M402()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy16BitElementCount(Data.U64[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy16BitElementCount(Data.U64[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(402, "Sve.SaturatingIncrementBy16BitElementCount(ulong, byte, SveMaskPattern)", hash);
    }

    private static void M403()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy32BitElementCount(In.Vi32(0), 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy32BitElementCount(In.Vi32(11), 2, SveMaskPattern.VectorCount2));
        Check.Result(403, "Sve.SaturatingIncrementBy32BitElementCount(Vector<int>, byte, SveMaskPattern)", hash);
    }

    private static void M404()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy32BitElementCount(In.Vu32(0), 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy32BitElementCount(In.Vu32(11), 2, SveMaskPattern.VectorCount2));
        Check.Result(404, "Sve.SaturatingIncrementBy32BitElementCount(Vector<uint>, byte, SveMaskPattern)", hash);
    }

    private static void M405()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy32BitElementCount(Data.I32[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy32BitElementCount(Data.I32[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(405, "Sve.SaturatingIncrementBy32BitElementCount(int, byte, SveMaskPattern)", hash);
    }

    private static void M406()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy32BitElementCount(Data.I64[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy32BitElementCount(Data.I64[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(406, "Sve.SaturatingIncrementBy32BitElementCount(long, byte, SveMaskPattern)", hash);
    }

    private static void M407()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy32BitElementCount(Data.U32[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy32BitElementCount(Data.U32[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(407, "Sve.SaturatingIncrementBy32BitElementCount(uint, byte, SveMaskPattern)", hash);
    }

    private static void M408()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy32BitElementCount(Data.U64[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy32BitElementCount(Data.U64[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(408, "Sve.SaturatingIncrementBy32BitElementCount(ulong, byte, SveMaskPattern)", hash);
    }

    private static void M409()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy64BitElementCount(In.Vi64(0), 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy64BitElementCount(In.Vi64(11), 2, SveMaskPattern.VectorCount2));
        Check.Result(409, "Sve.SaturatingIncrementBy64BitElementCount(Vector<long>, byte, SveMaskPattern)", hash);
    }

    private static void M410()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy64BitElementCount(In.Vu64(0), 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy64BitElementCount(In.Vu64(11), 2, SveMaskPattern.VectorCount2));
        Check.Result(410, "Sve.SaturatingIncrementBy64BitElementCount(Vector<ulong>, byte, SveMaskPattern)", hash);
    }

    private static void M411()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy64BitElementCount(Data.I32[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy64BitElementCount(Data.I32[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(411, "Sve.SaturatingIncrementBy64BitElementCount(int, byte, SveMaskPattern)", hash);
    }

    private static void M412()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy64BitElementCount(Data.I64[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy64BitElementCount(Data.I64[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(412, "Sve.SaturatingIncrementBy64BitElementCount(long, byte, SveMaskPattern)", hash);
    }

    private static void M413()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy64BitElementCount(Data.U32[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy64BitElementCount(Data.U32[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(413, "Sve.SaturatingIncrementBy64BitElementCount(uint, byte, SveMaskPattern)", hash);
    }

    private static void M414()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy64BitElementCount(Data.U64[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy64BitElementCount(Data.U64[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(414, "Sve.SaturatingIncrementBy64BitElementCount(ulong, byte, SveMaskPattern)", hash);
    }

    private static void M415()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy8BitElementCount(Data.I32[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy8BitElementCount(Data.I32[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(415, "Sve.SaturatingIncrementBy8BitElementCount(int, byte, SveMaskPattern)", hash);
    }

    private static void M416()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy8BitElementCount(Data.I64[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy8BitElementCount(Data.I64[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(416, "Sve.SaturatingIncrementBy8BitElementCount(long, byte, SveMaskPattern)", hash);
    }

    private static void M417()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy8BitElementCount(Data.U32[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy8BitElementCount(Data.U32[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(417, "Sve.SaturatingIncrementBy8BitElementCount(uint, byte, SveMaskPattern)", hash);
    }

    private static void M418()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy8BitElementCount(Data.U64[3], 11, SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.SaturatingIncrementBy8BitElementCount(Data.U64[14], 2, SveMaskPattern.VectorCount2));
        Check.Result(418, "Sve.SaturatingIncrementBy8BitElementCount(ulong, byte, SveMaskPattern)", hash);
    }

    private static void M419()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(In.Vi32(0), In.Maski32(5)));
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(In.Vi32(11), In.Maski32(21)));
        Check.Result(419, "Sve.SaturatingIncrementByActiveElementCount(Vector<int>, Vector<int>)", hash);
    }

    private static void M420()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(In.Vi64(0), In.Maski64(5)));
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(In.Vi64(11), In.Maski64(21)));
        Check.Result(420, "Sve.SaturatingIncrementByActiveElementCount(Vector<long>, Vector<long>)", hash);
    }

    private static void M421()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(In.Vi16(0), In.Maski16(5)));
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(In.Vi16(11), In.Maski16(21)));
        Check.Result(421, "Sve.SaturatingIncrementByActiveElementCount(Vector<short>, Vector<short>)", hash);
    }

    private static void M422()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(In.Vu32(0), In.Masku32(5)));
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(In.Vu32(11), In.Masku32(21)));
        Check.Result(422, "Sve.SaturatingIncrementByActiveElementCount(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M423()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(In.Vu64(0), In.Masku64(5)));
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(In.Vu64(11), In.Masku64(21)));
        Check.Result(423, "Sve.SaturatingIncrementByActiveElementCount(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M424()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(In.Vu16(0), In.Masku16(5)));
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(In.Vu16(11), In.Masku16(21)));
        Check.Result(424, "Sve.SaturatingIncrementByActiveElementCount(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M425()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.I32[3], In.Masku8(5)));
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.I32[14], In.Masku8(21)));
        Check.Result(425, "Sve.SaturatingIncrementByActiveElementCount(int, Vector<byte>)", hash);
    }

    private static void M426()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.I32[3], In.Masku32(5)));
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.I32[14], In.Masku32(21)));
        Check.Result(426, "Sve.SaturatingIncrementByActiveElementCount(int, Vector<uint>)", hash);
    }

    private static void M427()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.I32[3], In.Masku64(5)));
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.I32[14], In.Masku64(21)));
        Check.Result(427, "Sve.SaturatingIncrementByActiveElementCount(int, Vector<ulong>)", hash);
    }

    private static void M428()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.I32[3], In.Masku16(5)));
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.I32[14], In.Masku16(21)));
        Check.Result(428, "Sve.SaturatingIncrementByActiveElementCount(int, Vector<ushort>)", hash);
    }

    private static void M429()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.I64[3], In.Masku8(5)));
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.I64[14], In.Masku8(21)));
        Check.Result(429, "Sve.SaturatingIncrementByActiveElementCount(long, Vector<byte>)", hash);
    }

    private static void M430()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.I64[3], In.Masku32(5)));
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.I64[14], In.Masku32(21)));
        Check.Result(430, "Sve.SaturatingIncrementByActiveElementCount(long, Vector<uint>)", hash);
    }

    private static void M431()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.I64[3], In.Masku64(5)));
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.I64[14], In.Masku64(21)));
        Check.Result(431, "Sve.SaturatingIncrementByActiveElementCount(long, Vector<ulong>)", hash);
    }

    private static void M432()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.I64[3], In.Masku16(5)));
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.I64[14], In.Masku16(21)));
        Check.Result(432, "Sve.SaturatingIncrementByActiveElementCount(long, Vector<ushort>)", hash);
    }

    private static void M433()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.U32[3], In.Masku8(5)));
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.U32[14], In.Masku8(21)));
        Check.Result(433, "Sve.SaturatingIncrementByActiveElementCount(uint, Vector<byte>)", hash);
    }

    private static void M434()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.U32[3], In.Masku32(5)));
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.U32[14], In.Masku32(21)));
        Check.Result(434, "Sve.SaturatingIncrementByActiveElementCount(uint, Vector<uint>)", hash);
    }

    private static void M435()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.U32[3], In.Masku64(5)));
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.U32[14], In.Masku64(21)));
        Check.Result(435, "Sve.SaturatingIncrementByActiveElementCount(uint, Vector<ulong>)", hash);
    }

    private static void M436()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.U32[3], In.Masku16(5)));
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.U32[14], In.Masku16(21)));
        Check.Result(436, "Sve.SaturatingIncrementByActiveElementCount(uint, Vector<ushort>)", hash);
    }

    private static void M437()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.U64[3], In.Masku8(5)));
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.U64[14], In.Masku8(21)));
        Check.Result(437, "Sve.SaturatingIncrementByActiveElementCount(ulong, Vector<byte>)", hash);
    }

    private static void M438()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.U64[3], In.Masku32(5)));
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.U64[14], In.Masku32(21)));
        Check.Result(438, "Sve.SaturatingIncrementByActiveElementCount(ulong, Vector<uint>)", hash);
    }

    private static void M439()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.U64[3], In.Masku64(5)));
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.U64[14], In.Masku64(21)));
        Check.Result(439, "Sve.SaturatingIncrementByActiveElementCount(ulong, Vector<ulong>)", hash);
    }

    private static void M440()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.U64[3], In.Masku16(5)));
        hash = Hash.Add(hash, Sve.SaturatingIncrementByActiveElementCount(Data.U64[14], In.Masku16(21)));
        Check.Result(440, "Sve.SaturatingIncrementByActiveElementCount(ulong, Vector<ushort>)", hash);
    }

    private static void M441()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Scale(In.Vf64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.Scale(In.Vf64(11), In.Vi64(18)));
        Check.Result(441, "Sve.Scale(Vector<double>, Vector<long>)", hash);
    }

    private static void M442()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Scale(In.Vf32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.Scale(In.Vf32(11), In.Vi32(18)));
        Check.Result(442, "Sve.Scale(Vector<float>, Vector<int>)", hash);
    }

    private static void M443()
    {
        ulong hash = Hash.Start;
        Sve.SetFfr(Sve.CreateWhileLessThanMaskByte(0, 3));
        hash = Hash.Add(hash, Sve.GetFfrByte());
        Sve.SetFfr(Sve.CreateWhileLessThanMaskByte(0, 1));
        hash = Hash.Add(hash, Sve.GetFfrByte());
        Check.Result(443, "Sve.SetFfr(Vector<byte>)", hash);
    }

    private static void M444()
    {
        ulong hash = Hash.Start;
        Sve.SetFfr(Sve.CreateWhileLessThanMaskDouble(0, 1));
        hash = Hash.Add(hash, Sve.GetFfrByte());
        Sve.SetFfr(Sve.CreateWhileLessThanMaskDouble(0, 0));
        hash = Hash.Add(hash, Sve.GetFfrByte());
        Check.Result(444, "Sve.SetFfr(Vector<double>)", hash);
    }

    private static void M445()
    {
        ulong hash = Hash.Start;
        Sve.SetFfr(Sve.CreateWhileLessThanMaskSingle(0, 1));
        hash = Hash.Add(hash, Sve.GetFfrByte());
        Sve.SetFfr(Sve.CreateWhileLessThanMaskSingle(0, 0));
        hash = Hash.Add(hash, Sve.GetFfrByte());
        Check.Result(445, "Sve.SetFfr(Vector<float>)", hash);
    }

    private static void M446()
    {
        ulong hash = Hash.Start;
        Sve.SetFfr(Sve.CreateWhileLessThanMaskInt32(0, 1));
        hash = Hash.Add(hash, Sve.GetFfrByte());
        Sve.SetFfr(Sve.CreateWhileLessThanMaskInt32(0, 0));
        hash = Hash.Add(hash, Sve.GetFfrByte());
        Check.Result(446, "Sve.SetFfr(Vector<int>)", hash);
    }

    private static void M447()
    {
        ulong hash = Hash.Start;
        Sve.SetFfr(Sve.CreateWhileLessThanMaskInt64(0, 1));
        hash = Hash.Add(hash, Sve.GetFfrByte());
        Sve.SetFfr(Sve.CreateWhileLessThanMaskInt64(0, 0));
        hash = Hash.Add(hash, Sve.GetFfrByte());
        Check.Result(447, "Sve.SetFfr(Vector<long>)", hash);
    }

    private static void M448()
    {
        ulong hash = Hash.Start;
        Sve.SetFfr(Sve.CreateWhileLessThanMaskSByte(0, 3));
        hash = Hash.Add(hash, Sve.GetFfrByte());
        Sve.SetFfr(Sve.CreateWhileLessThanMaskSByte(0, 1));
        hash = Hash.Add(hash, Sve.GetFfrByte());
        Check.Result(448, "Sve.SetFfr(Vector<sbyte>)", hash);
    }

    private static void M449()
    {
        ulong hash = Hash.Start;
        Sve.SetFfr(Sve.CreateWhileLessThanMaskInt16(0, 1));
        hash = Hash.Add(hash, Sve.GetFfrByte());
        Sve.SetFfr(Sve.CreateWhileLessThanMaskInt16(0, 0));
        hash = Hash.Add(hash, Sve.GetFfrByte());
        Check.Result(449, "Sve.SetFfr(Vector<short>)", hash);
    }

    private static void M450()
    {
        ulong hash = Hash.Start;
        Sve.SetFfr(Sve.CreateWhileLessThanMaskUInt32(0, 1));
        hash = Hash.Add(hash, Sve.GetFfrByte());
        Sve.SetFfr(Sve.CreateWhileLessThanMaskUInt32(0, 0));
        hash = Hash.Add(hash, Sve.GetFfrByte());
        Check.Result(450, "Sve.SetFfr(Vector<uint>)", hash);
    }

    private static void M451()
    {
        ulong hash = Hash.Start;
        Sve.SetFfr(Sve.CreateWhileLessThanMaskUInt64(0, 1));
        hash = Hash.Add(hash, Sve.GetFfrByte());
        Sve.SetFfr(Sve.CreateWhileLessThanMaskUInt64(0, 0));
        hash = Hash.Add(hash, Sve.GetFfrByte());
        Check.Result(451, "Sve.SetFfr(Vector<ulong>)", hash);
    }

    private static void M452()
    {
        ulong hash = Hash.Start;
        Sve.SetFfr(Sve.CreateWhileLessThanMaskUInt16(0, 1));
        hash = Hash.Add(hash, Sve.GetFfrByte());
        Sve.SetFfr(Sve.CreateWhileLessThanMaskUInt16(0, 0));
        hash = Hash.Add(hash, Sve.GetFfrByte());
        Check.Result(452, "Sve.SetFfr(Vector<ushort>)", hash);
    }

    private static void M453()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftRightArithmeticForDivide(In.Vi32(0), 22));
        hash = Hash.Add(hash, Sve.ShiftRightArithmeticForDivide(In.Vi32(11), 2));
        Check.Result(453, "Sve.ShiftRightArithmeticForDivide(Vector<int>, byte)", hash);
    }

    private static void M454()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftRightArithmeticForDivide(In.Vi64(0), 45));
        hash = Hash.Add(hash, Sve.ShiftRightArithmeticForDivide(In.Vi64(11), 2));
        Check.Result(454, "Sve.ShiftRightArithmeticForDivide(Vector<long>, byte)", hash);
    }

    private static void M455()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftRightArithmeticForDivide(In.Vi8(0), 5));
        hash = Hash.Add(hash, Sve.ShiftRightArithmeticForDivide(In.Vi8(11), 2));
        Check.Result(455, "Sve.ShiftRightArithmeticForDivide(Vector<sbyte>, byte)", hash);
    }

    private static void M456()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftRightArithmeticForDivide(In.Vi16(0), 11));
        hash = Hash.Add(hash, Sve.ShiftRightArithmeticForDivide(In.Vi16(11), 2));
        Check.Result(456, "Sve.ShiftRightArithmeticForDivide(Vector<short>, byte)", hash);
    }

    private static void M457()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SignExtend16(In.Vi32(0)));
        hash = Hash.Add(hash, Sve.SignExtend16(In.Vi32(11)));
        Check.Result(457, "Sve.SignExtend16(Vector<int>)", hash);
    }

    private static void M458()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SignExtend16(In.Vi64(0)));
        hash = Hash.Add(hash, Sve.SignExtend16(In.Vi64(11)));
        Check.Result(458, "Sve.SignExtend16(Vector<long>)", hash);
    }

    private static void M459()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SignExtend32(In.Vi64(0)));
        hash = Hash.Add(hash, Sve.SignExtend32(In.Vi64(11)));
        Check.Result(459, "Sve.SignExtend32(Vector<long>)", hash);
    }

    private static void M460()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SignExtend8(In.Vi32(0)));
        hash = Hash.Add(hash, Sve.SignExtend8(In.Vi32(11)));
        Check.Result(460, "Sve.SignExtend8(Vector<int>)", hash);
    }

    private static void M461()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SignExtend8(In.Vi64(0)));
        hash = Hash.Add(hash, Sve.SignExtend8(In.Vi64(11)));
        Check.Result(461, "Sve.SignExtend8(Vector<long>)", hash);
    }

    private static void M462()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SignExtend8(In.Vi16(0)));
        hash = Hash.Add(hash, Sve.SignExtend8(In.Vi16(11)));
        Check.Result(462, "Sve.SignExtend8(Vector<short>)", hash);
    }

    private static void M463()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SignExtendWideningLower(In.Vi32(0)));
        hash = Hash.Add(hash, Sve.SignExtendWideningLower(In.Vi32(11)));
        Check.Result(463, "Sve.SignExtendWideningLower(Vector<int>)", hash);
    }

    private static void M464()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SignExtendWideningLower(In.Vi8(0)));
        hash = Hash.Add(hash, Sve.SignExtendWideningLower(In.Vi8(11)));
        Check.Result(464, "Sve.SignExtendWideningLower(Vector<sbyte>)", hash);
    }

    private static void M465()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SignExtendWideningLower(In.Vi16(0)));
        hash = Hash.Add(hash, Sve.SignExtendWideningLower(In.Vi16(11)));
        Check.Result(465, "Sve.SignExtendWideningLower(Vector<short>)", hash);
    }

    private static void M466()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SignExtendWideningUpper(In.Vi32(0)));
        hash = Hash.Add(hash, Sve.SignExtendWideningUpper(In.Vi32(11)));
        Check.Result(466, "Sve.SignExtendWideningUpper(Vector<int>)", hash);
    }

    private static void M467()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SignExtendWideningUpper(In.Vi8(0)));
        hash = Hash.Add(hash, Sve.SignExtendWideningUpper(In.Vi8(11)));
        Check.Result(467, "Sve.SignExtendWideningUpper(Vector<sbyte>)", hash);
    }

    private static void M468()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SignExtendWideningUpper(In.Vi16(0)));
        hash = Hash.Add(hash, Sve.SignExtendWideningUpper(In.Vi16(11)));
        Check.Result(468, "Sve.SignExtendWideningUpper(Vector<short>)", hash);
    }

    private static void M469()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Splice(In.Masku8(0), In.Vu8(7), In.Vu8(14)));
        hash = Hash.Add(hash, Sve.Splice(In.Masku8(16), In.Vu8(18), In.Vu8(25)));
        Check.Result(469, "Sve.Splice(Vector<byte>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M470()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Splice(In.Maskf64(0), In.Vf64(7), In.Vf64(14)));
        hash = Hash.Add(hash, Sve.Splice(In.Maskf64(16), In.Vf64(18), In.Vf64(25)));
        Check.Result(470, "Sve.Splice(Vector<double>, Vector<double>, Vector<double>)", hash);
    }

    private static void M471()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Splice(In.Maskf32(0), In.Vf32(7), In.Vf32(14)));
        hash = Hash.Add(hash, Sve.Splice(In.Maskf32(16), In.Vf32(18), In.Vf32(25)));
        Check.Result(471, "Sve.Splice(Vector<float>, Vector<float>, Vector<float>)", hash);
    }

    private static void M472()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Splice(In.Maski32(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve.Splice(In.Maski32(16), In.Vi32(18), In.Vi32(25)));
        Check.Result(472, "Sve.Splice(Vector<int>, Vector<int>, Vector<int>)", hash);
    }

    private static void M473()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Splice(In.Maski64(0), In.Vi64(7), In.Vi64(14)));
        hash = Hash.Add(hash, Sve.Splice(In.Maski64(16), In.Vi64(18), In.Vi64(25)));
        Check.Result(473, "Sve.Splice(Vector<long>, Vector<long>, Vector<long>)", hash);
    }

    private static void M474()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Splice(In.Maski8(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve.Splice(In.Maski8(16), In.Vi8(18), In.Vi8(25)));
        Check.Result(474, "Sve.Splice(Vector<sbyte>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M475()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Splice(In.Maski16(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve.Splice(In.Maski16(16), In.Vi16(18), In.Vi16(25)));
        Check.Result(475, "Sve.Splice(Vector<short>, Vector<short>, Vector<short>)", hash);
    }

    private static void M476()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Splice(In.Masku32(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve.Splice(In.Masku32(16), In.Vu32(18), In.Vu32(25)));
        Check.Result(476, "Sve.Splice(Vector<uint>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M477()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Splice(In.Masku64(0), In.Vu64(7), In.Vu64(14)));
        hash = Hash.Add(hash, Sve.Splice(In.Masku64(16), In.Vu64(18), In.Vu64(25)));
        Check.Result(477, "Sve.Splice(Vector<ulong>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M478()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Splice(In.Masku16(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve.Splice(In.Masku16(16), In.Vu16(18), In.Vu16(25)));
        Check.Result(478, "Sve.Splice(Vector<ushort>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M479()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TransposeEven(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.TransposeEven(In.Vu8(11), In.Vu8(18)));
        Check.Result(479, "Sve.TransposeEven(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M480()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TransposeEven(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.TransposeEven(In.Vf64(11), In.Vf64(18)));
        Check.Result(480, "Sve.TransposeEven(Vector<double>, Vector<double>)", hash);
    }

    private static void M481()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TransposeEven(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.TransposeEven(In.Vf32(11), In.Vf32(18)));
        Check.Result(481, "Sve.TransposeEven(Vector<float>, Vector<float>)", hash);
    }

    private static void M482()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TransposeEven(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.TransposeEven(In.Vi32(11), In.Vi32(18)));
        Check.Result(482, "Sve.TransposeEven(Vector<int>, Vector<int>)", hash);
    }

    private static void M483()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TransposeEven(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.TransposeEven(In.Vi64(11), In.Vi64(18)));
        Check.Result(483, "Sve.TransposeEven(Vector<long>, Vector<long>)", hash);
    }

    private static void M484()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TransposeEven(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.TransposeEven(In.Vi8(11), In.Vi8(18)));
        Check.Result(484, "Sve.TransposeEven(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M485()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TransposeEven(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.TransposeEven(In.Vi16(11), In.Vi16(18)));
        Check.Result(485, "Sve.TransposeEven(Vector<short>, Vector<short>)", hash);
    }

    private static void M486()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TransposeEven(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.TransposeEven(In.Vu32(11), In.Vu32(18)));
        Check.Result(486, "Sve.TransposeEven(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M487()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TransposeEven(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.TransposeEven(In.Vu64(11), In.Vu64(18)));
        Check.Result(487, "Sve.TransposeEven(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M488()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TransposeEven(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.TransposeEven(In.Vu16(11), In.Vu16(18)));
        Check.Result(488, "Sve.TransposeEven(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M489()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TransposeOdd(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.TransposeOdd(In.Vu8(11), In.Vu8(18)));
        Check.Result(489, "Sve.TransposeOdd(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M490()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TransposeOdd(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.TransposeOdd(In.Vf64(11), In.Vf64(18)));
        Check.Result(490, "Sve.TransposeOdd(Vector<double>, Vector<double>)", hash);
    }

    private static void M491()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TransposeOdd(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.TransposeOdd(In.Vf32(11), In.Vf32(18)));
        Check.Result(491, "Sve.TransposeOdd(Vector<float>, Vector<float>)", hash);
    }

    private static void M492()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TransposeOdd(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.TransposeOdd(In.Vi32(11), In.Vi32(18)));
        Check.Result(492, "Sve.TransposeOdd(Vector<int>, Vector<int>)", hash);
    }

    private static void M493()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TransposeOdd(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.TransposeOdd(In.Vi64(11), In.Vi64(18)));
        Check.Result(493, "Sve.TransposeOdd(Vector<long>, Vector<long>)", hash);
    }

    private static void M494()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TransposeOdd(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.TransposeOdd(In.Vi8(11), In.Vi8(18)));
        Check.Result(494, "Sve.TransposeOdd(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M495()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TransposeOdd(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.TransposeOdd(In.Vi16(11), In.Vi16(18)));
        Check.Result(495, "Sve.TransposeOdd(Vector<short>, Vector<short>)", hash);
    }

    private static void M496()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TransposeOdd(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.TransposeOdd(In.Vu32(11), In.Vu32(18)));
        Check.Result(496, "Sve.TransposeOdd(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M497()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TransposeOdd(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.TransposeOdd(In.Vu64(11), In.Vu64(18)));
        Check.Result(497, "Sve.TransposeOdd(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M498()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TransposeOdd(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.TransposeOdd(In.Vu16(11), In.Vu16(18)));
        Check.Result(498, "Sve.TransposeOdd(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M499()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TrigonometricMultiplyAddCoefficient(In.Vf64(0), In.Vf64(7), 7));
        hash = Hash.Add(hash, Sve.TrigonometricMultiplyAddCoefficient(In.Vf64(11), In.Vf64(18), 1));
        Check.Result(499, "Sve.TrigonometricMultiplyAddCoefficient(Vector<double>, Vector<double>, byte)", hash);
    }

    private static void M500()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TrigonometricMultiplyAddCoefficient(In.Vf32(0), In.Vf32(7), 7));
        hash = Hash.Add(hash, Sve.TrigonometricMultiplyAddCoefficient(In.Vf32(11), In.Vf32(18), 1));
        Check.Result(500, "Sve.TrigonometricMultiplyAddCoefficient(Vector<float>, Vector<float>, byte)", hash);
    }

    private static void M501()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TrigonometricSelectCoefficient(In.Vf64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.TrigonometricSelectCoefficient(In.Vf64(11), In.Vu64(18)));
        Check.Result(501, "Sve.TrigonometricSelectCoefficient(Vector<double>, Vector<ulong>)", hash);
    }

    private static void M502()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TrigonometricSelectCoefficient(In.Vf32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.TrigonometricSelectCoefficient(In.Vf32(11), In.Vu32(18)));
        Check.Result(502, "Sve.TrigonometricSelectCoefficient(Vector<float>, Vector<uint>)", hash);
    }

    private static void M503()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TrigonometricStartingValue(In.Vf64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.TrigonometricStartingValue(In.Vf64(11), In.Vu64(18)));
        Check.Result(503, "Sve.TrigonometricStartingValue(Vector<double>, Vector<ulong>)", hash);
    }

    private static void M504()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TrigonometricStartingValue(In.Vf32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.TrigonometricStartingValue(In.Vf32(11), In.Vu32(18)));
        Check.Result(504, "Sve.TrigonometricStartingValue(Vector<float>, Vector<uint>)", hash);
    }

    private static void M505()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.UnzipEven(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.UnzipEven(In.Vu8(11), In.Vu8(18)));
        Check.Result(505, "Sve.UnzipEven(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M506()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.UnzipEven(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.UnzipEven(In.Vf64(11), In.Vf64(18)));
        Check.Result(506, "Sve.UnzipEven(Vector<double>, Vector<double>)", hash);
    }

    private static void M507()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.UnzipEven(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.UnzipEven(In.Vf32(11), In.Vf32(18)));
        Check.Result(507, "Sve.UnzipEven(Vector<float>, Vector<float>)", hash);
    }

    private static void M508()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.UnzipEven(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.UnzipEven(In.Vi32(11), In.Vi32(18)));
        Check.Result(508, "Sve.UnzipEven(Vector<int>, Vector<int>)", hash);
    }

    private static void M509()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.UnzipEven(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.UnzipEven(In.Vi64(11), In.Vi64(18)));
        Check.Result(509, "Sve.UnzipEven(Vector<long>, Vector<long>)", hash);
    }

    private static void M510()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.UnzipEven(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.UnzipEven(In.Vi8(11), In.Vi8(18)));
        Check.Result(510, "Sve.UnzipEven(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M511()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.UnzipEven(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.UnzipEven(In.Vi16(11), In.Vi16(18)));
        Check.Result(511, "Sve.UnzipEven(Vector<short>, Vector<short>)", hash);
    }

    private static void M512()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.UnzipEven(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.UnzipEven(In.Vu32(11), In.Vu32(18)));
        Check.Result(512, "Sve.UnzipEven(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M513()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.UnzipEven(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.UnzipEven(In.Vu64(11), In.Vu64(18)));
        Check.Result(513, "Sve.UnzipEven(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M514()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.UnzipEven(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.UnzipEven(In.Vu16(11), In.Vu16(18)));
        Check.Result(514, "Sve.UnzipEven(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M515()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.UnzipOdd(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.UnzipOdd(In.Vu8(11), In.Vu8(18)));
        Check.Result(515, "Sve.UnzipOdd(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M516()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.UnzipOdd(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.UnzipOdd(In.Vf64(11), In.Vf64(18)));
        Check.Result(516, "Sve.UnzipOdd(Vector<double>, Vector<double>)", hash);
    }

    private static void M517()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.UnzipOdd(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.UnzipOdd(In.Vf32(11), In.Vf32(18)));
        Check.Result(517, "Sve.UnzipOdd(Vector<float>, Vector<float>)", hash);
    }

    private static void M518()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.UnzipOdd(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.UnzipOdd(In.Vi32(11), In.Vi32(18)));
        Check.Result(518, "Sve.UnzipOdd(Vector<int>, Vector<int>)", hash);
    }

    private static void M519()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.UnzipOdd(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.UnzipOdd(In.Vi64(11), In.Vi64(18)));
        Check.Result(519, "Sve.UnzipOdd(Vector<long>, Vector<long>)", hash);
    }

    private static void M520()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.UnzipOdd(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.UnzipOdd(In.Vi8(11), In.Vi8(18)));
        Check.Result(520, "Sve.UnzipOdd(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M521()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.UnzipOdd(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.UnzipOdd(In.Vi16(11), In.Vi16(18)));
        Check.Result(521, "Sve.UnzipOdd(Vector<short>, Vector<short>)", hash);
    }

    private static void M522()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.UnzipOdd(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.UnzipOdd(In.Vu32(11), In.Vu32(18)));
        Check.Result(522, "Sve.UnzipOdd(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M523()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.UnzipOdd(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.UnzipOdd(In.Vu64(11), In.Vu64(18)));
        Check.Result(523, "Sve.UnzipOdd(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M524()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.UnzipOdd(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.UnzipOdd(In.Vu16(11), In.Vu16(18)));
        Check.Result(524, "Sve.UnzipOdd(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M525()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.VectorTableLookup(In.Vu8(0), In.Countu8(1)));
        hash = Hash.Add(hash, Sve.VectorTableLookup(In.Vu8(11), In.Countu8(17)));
        Check.Result(525, "Sve.VectorTableLookup(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M526()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.VectorTableLookup(In.Vf64(0), In.Countu64(1)));
        hash = Hash.Add(hash, Sve.VectorTableLookup(In.Vf64(11), In.Countu64(17)));
        Check.Result(526, "Sve.VectorTableLookup(Vector<double>, Vector<ulong>)", hash);
    }

    private static void M527()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.VectorTableLookup(In.Vf32(0), In.Countu32(1)));
        hash = Hash.Add(hash, Sve.VectorTableLookup(In.Vf32(11), In.Countu32(17)));
        Check.Result(527, "Sve.VectorTableLookup(Vector<float>, Vector<uint>)", hash);
    }

    private static void M528()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.VectorTableLookup(In.Vi32(0), In.Countu32(1)));
        hash = Hash.Add(hash, Sve.VectorTableLookup(In.Vi32(11), In.Countu32(17)));
        Check.Result(528, "Sve.VectorTableLookup(Vector<int>, Vector<uint>)", hash);
    }

    private static void M529()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.VectorTableLookup(In.Vi64(0), In.Countu64(1)));
        hash = Hash.Add(hash, Sve.VectorTableLookup(In.Vi64(11), In.Countu64(17)));
        Check.Result(529, "Sve.VectorTableLookup(Vector<long>, Vector<ulong>)", hash);
    }

    private static void M530()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.VectorTableLookup(In.Vi8(0), In.Countu8(1)));
        hash = Hash.Add(hash, Sve.VectorTableLookup(In.Vi8(11), In.Countu8(17)));
        Check.Result(530, "Sve.VectorTableLookup(Vector<sbyte>, Vector<byte>)", hash);
    }

    private static void M531()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.VectorTableLookup(In.Vi16(0), In.Countu16(1)));
        hash = Hash.Add(hash, Sve.VectorTableLookup(In.Vi16(11), In.Countu16(17)));
        Check.Result(531, "Sve.VectorTableLookup(Vector<short>, Vector<ushort>)", hash);
    }

    private static void M532()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.VectorTableLookup(In.Vu32(0), In.Countu32(1)));
        hash = Hash.Add(hash, Sve.VectorTableLookup(In.Vu32(11), In.Countu32(17)));
        Check.Result(532, "Sve.VectorTableLookup(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M533()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.VectorTableLookup(In.Vu64(0), In.Countu64(1)));
        hash = Hash.Add(hash, Sve.VectorTableLookup(In.Vu64(11), In.Countu64(17)));
        Check.Result(533, "Sve.VectorTableLookup(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M534()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.VectorTableLookup(In.Vu16(0), In.Countu16(1)));
        hash = Hash.Add(hash, Sve.VectorTableLookup(In.Vu16(11), In.Countu16(17)));
        Check.Result(534, "Sve.VectorTableLookup(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M535()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZeroExtend16(In.Vu32(0)));
        hash = Hash.Add(hash, Sve.ZeroExtend16(In.Vu32(11)));
        Check.Result(535, "Sve.ZeroExtend16(Vector<uint>)", hash);
    }

    private static void M536()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZeroExtend16(In.Vu64(0)));
        hash = Hash.Add(hash, Sve.ZeroExtend16(In.Vu64(11)));
        Check.Result(536, "Sve.ZeroExtend16(Vector<ulong>)", hash);
    }

    private static void M537()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZeroExtend32(In.Vu64(0)));
        hash = Hash.Add(hash, Sve.ZeroExtend32(In.Vu64(11)));
        Check.Result(537, "Sve.ZeroExtend32(Vector<ulong>)", hash);
    }

    private static void M538()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZeroExtend8(In.Vu32(0)));
        hash = Hash.Add(hash, Sve.ZeroExtend8(In.Vu32(11)));
        Check.Result(538, "Sve.ZeroExtend8(Vector<uint>)", hash);
    }

    private static void M539()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZeroExtend8(In.Vu64(0)));
        hash = Hash.Add(hash, Sve.ZeroExtend8(In.Vu64(11)));
        Check.Result(539, "Sve.ZeroExtend8(Vector<ulong>)", hash);
    }

    private static void M540()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZeroExtend8(In.Vu16(0)));
        hash = Hash.Add(hash, Sve.ZeroExtend8(In.Vu16(11)));
        Check.Result(540, "Sve.ZeroExtend8(Vector<ushort>)", hash);
    }

    private static void M541()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZeroExtendWideningLower(In.Vu8(0)));
        hash = Hash.Add(hash, Sve.ZeroExtendWideningLower(In.Vu8(11)));
        Check.Result(541, "Sve.ZeroExtendWideningLower(Vector<byte>)", hash);
    }

    private static void M542()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZeroExtendWideningLower(In.Vu32(0)));
        hash = Hash.Add(hash, Sve.ZeroExtendWideningLower(In.Vu32(11)));
        Check.Result(542, "Sve.ZeroExtendWideningLower(Vector<uint>)", hash);
    }

    private static void M543()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZeroExtendWideningLower(In.Vu16(0)));
        hash = Hash.Add(hash, Sve.ZeroExtendWideningLower(In.Vu16(11)));
        Check.Result(543, "Sve.ZeroExtendWideningLower(Vector<ushort>)", hash);
    }

    private static void M544()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZeroExtendWideningUpper(In.Vu8(0)));
        hash = Hash.Add(hash, Sve.ZeroExtendWideningUpper(In.Vu8(11)));
        Check.Result(544, "Sve.ZeroExtendWideningUpper(Vector<byte>)", hash);
    }

    private static void M545()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZeroExtendWideningUpper(In.Vu32(0)));
        hash = Hash.Add(hash, Sve.ZeroExtendWideningUpper(In.Vu32(11)));
        Check.Result(545, "Sve.ZeroExtendWideningUpper(Vector<uint>)", hash);
    }

    private static void M546()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZeroExtendWideningUpper(In.Vu16(0)));
        hash = Hash.Add(hash, Sve.ZeroExtendWideningUpper(In.Vu16(11)));
        Check.Result(546, "Sve.ZeroExtendWideningUpper(Vector<ushort>)", hash);
    }

    private static void M547()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZipHigh(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.ZipHigh(In.Vu8(11), In.Vu8(18)));
        Check.Result(547, "Sve.ZipHigh(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M548()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZipHigh(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.ZipHigh(In.Vf64(11), In.Vf64(18)));
        Check.Result(548, "Sve.ZipHigh(Vector<double>, Vector<double>)", hash);
    }

    private static void M549()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZipHigh(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.ZipHigh(In.Vf32(11), In.Vf32(18)));
        Check.Result(549, "Sve.ZipHigh(Vector<float>, Vector<float>)", hash);
    }

    private static void M550()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZipHigh(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.ZipHigh(In.Vi32(11), In.Vi32(18)));
        Check.Result(550, "Sve.ZipHigh(Vector<int>, Vector<int>)", hash);
    }

    private static void M551()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZipHigh(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.ZipHigh(In.Vi64(11), In.Vi64(18)));
        Check.Result(551, "Sve.ZipHigh(Vector<long>, Vector<long>)", hash);
    }

    private static void M552()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZipHigh(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.ZipHigh(In.Vi8(11), In.Vi8(18)));
        Check.Result(552, "Sve.ZipHigh(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M553()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZipHigh(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.ZipHigh(In.Vi16(11), In.Vi16(18)));
        Check.Result(553, "Sve.ZipHigh(Vector<short>, Vector<short>)", hash);
    }

    private static void M554()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZipHigh(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.ZipHigh(In.Vu32(11), In.Vu32(18)));
        Check.Result(554, "Sve.ZipHigh(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M555()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZipHigh(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.ZipHigh(In.Vu64(11), In.Vu64(18)));
        Check.Result(555, "Sve.ZipHigh(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M556()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZipHigh(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.ZipHigh(In.Vu16(11), In.Vu16(18)));
        Check.Result(556, "Sve.ZipHigh(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M557()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZipLow(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.ZipLow(In.Vu8(11), In.Vu8(18)));
        Check.Result(557, "Sve.ZipLow(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M558()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZipLow(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.ZipLow(In.Vf64(11), In.Vf64(18)));
        Check.Result(558, "Sve.ZipLow(Vector<double>, Vector<double>)", hash);
    }

    private static void M559()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZipLow(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.ZipLow(In.Vf32(11), In.Vf32(18)));
        Check.Result(559, "Sve.ZipLow(Vector<float>, Vector<float>)", hash);
    }

    private static void M560()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZipLow(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.ZipLow(In.Vi32(11), In.Vi32(18)));
        Check.Result(560, "Sve.ZipLow(Vector<int>, Vector<int>)", hash);
    }

    private static void M561()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZipLow(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.ZipLow(In.Vi64(11), In.Vi64(18)));
        Check.Result(561, "Sve.ZipLow(Vector<long>, Vector<long>)", hash);
    }

    private static void M562()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZipLow(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.ZipLow(In.Vi8(11), In.Vi8(18)));
        Check.Result(562, "Sve.ZipLow(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M563()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZipLow(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.ZipLow(In.Vi16(11), In.Vi16(18)));
        Check.Result(563, "Sve.ZipLow(Vector<short>, Vector<short>)", hash);
    }

    private static void M564()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZipLow(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.ZipLow(In.Vu32(11), In.Vu32(18)));
        Check.Result(564, "Sve.ZipLow(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M565()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZipLow(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.ZipLow(In.Vu64(11), In.Vu64(18)));
        Check.Result(565, "Sve.ZipLow(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M566()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ZipLow(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.ZipLow(In.Vu16(11), In.Vu16(18)));
        Check.Result(566, "Sve.ZipLow(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M567()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Abs(In.Vi8(0)));
        hash = Hash.Add(hash, Sve.Abs(In.Vi8(11)));
        Check.Result(567, "Sve.Abs(Vector<sbyte>)", hash);
    }

    private static void M568()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Abs(In.Vi16(0)));
        hash = Hash.Add(hash, Sve.Abs(In.Vi16(11)));
        Check.Result(568, "Sve.Abs(Vector<short>)", hash);
    }

    private static void M569()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Abs(In.Vi32(0)));
        hash = Hash.Add(hash, Sve.Abs(In.Vi32(11)));
        Check.Result(569, "Sve.Abs(Vector<int>)", hash);
    }

    private static void M570()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Abs(In.Vi64(0)));
        hash = Hash.Add(hash, Sve.Abs(In.Vi64(11)));
        Check.Result(570, "Sve.Abs(Vector<long>)", hash);
    }

    private static void M571()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Abs(In.Vf32(0)));
        hash = Hash.Add(hash, Sve.Abs(In.Vf32(11)));
        Check.Result(571, "Sve.Abs(Vector<float>)", hash);
    }

    private static void M572()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Abs(In.Vf64(0)));
        hash = Hash.Add(hash, Sve.Abs(In.Vf64(11)));
        Check.Result(572, "Sve.Abs(Vector<double>)", hash);
    }

    private static void M573()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AbsoluteDifference(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.AbsoluteDifference(In.Vi8(11), In.Vi8(18)));
        Check.Result(573, "Sve.AbsoluteDifference(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M574()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AbsoluteDifference(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.AbsoluteDifference(In.Vu8(11), In.Vu8(18)));
        Check.Result(574, "Sve.AbsoluteDifference(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M575()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AbsoluteDifference(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.AbsoluteDifference(In.Vi16(11), In.Vi16(18)));
        Check.Result(575, "Sve.AbsoluteDifference(Vector<short>, Vector<short>)", hash);
    }

    private static void M576()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AbsoluteDifference(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.AbsoluteDifference(In.Vu16(11), In.Vu16(18)));
        Check.Result(576, "Sve.AbsoluteDifference(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M577()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AbsoluteDifference(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.AbsoluteDifference(In.Vi32(11), In.Vi32(18)));
        Check.Result(577, "Sve.AbsoluteDifference(Vector<int>, Vector<int>)", hash);
    }

    private static void M578()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AbsoluteDifference(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.AbsoluteDifference(In.Vu32(11), In.Vu32(18)));
        Check.Result(578, "Sve.AbsoluteDifference(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M579()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AbsoluteDifference(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.AbsoluteDifference(In.Vi64(11), In.Vi64(18)));
        Check.Result(579, "Sve.AbsoluteDifference(Vector<long>, Vector<long>)", hash);
    }

    private static void M580()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AbsoluteDifference(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.AbsoluteDifference(In.Vu64(11), In.Vu64(18)));
        Check.Result(580, "Sve.AbsoluteDifference(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M581()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AbsoluteDifference(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.AbsoluteDifference(In.Vf32(11), In.Vf32(18)));
        Check.Result(581, "Sve.AbsoluteDifference(Vector<float>, Vector<float>)", hash);
    }

    private static void M582()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AbsoluteDifference(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.AbsoluteDifference(In.Vf64(11), In.Vf64(18)));
        Check.Result(582, "Sve.AbsoluteDifference(Vector<double>, Vector<double>)", hash);
    }

    private static void M583()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Add(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.Add(In.Vi8(11), In.Vi8(18)));
        Check.Result(583, "Sve.Add(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M584()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Add(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.Add(In.Vu8(11), In.Vu8(18)));
        Check.Result(584, "Sve.Add(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M585()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Add(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.Add(In.Vi16(11), In.Vi16(18)));
        Check.Result(585, "Sve.Add(Vector<short>, Vector<short>)", hash);
    }

    private static void M586()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Add(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.Add(In.Vu16(11), In.Vu16(18)));
        Check.Result(586, "Sve.Add(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M587()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Add(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.Add(In.Vi32(11), In.Vi32(18)));
        Check.Result(587, "Sve.Add(Vector<int>, Vector<int>)", hash);
    }

    private static void M588()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Add(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.Add(In.Vu32(11), In.Vu32(18)));
        Check.Result(588, "Sve.Add(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M589()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Add(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.Add(In.Vi64(11), In.Vi64(18)));
        Check.Result(589, "Sve.Add(Vector<long>, Vector<long>)", hash);
    }

    private static void M590()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Add(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.Add(In.Vu64(11), In.Vu64(18)));
        Check.Result(590, "Sve.Add(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M591()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Add(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.Add(In.Vf32(11), In.Vf32(18)));
        Check.Result(591, "Sve.Add(Vector<float>, Vector<float>)", hash);
    }

    private static void M592()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Add(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.Add(In.Vf64(11), In.Vf64(18)));
        Check.Result(592, "Sve.Add(Vector<double>, Vector<double>)", hash);
    }

    private static void M593()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AddSaturate(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.AddSaturate(In.Vi8(11), In.Vi8(18)));
        Check.Result(593, "Sve.AddSaturate(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M594()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AddSaturate(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.AddSaturate(In.Vu8(11), In.Vu8(18)));
        Check.Result(594, "Sve.AddSaturate(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M595()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AddSaturate(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.AddSaturate(In.Vi16(11), In.Vi16(18)));
        Check.Result(595, "Sve.AddSaturate(Vector<short>, Vector<short>)", hash);
    }

    private static void M596()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AddSaturate(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.AddSaturate(In.Vu16(11), In.Vu16(18)));
        Check.Result(596, "Sve.AddSaturate(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M597()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AddSaturate(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.AddSaturate(In.Vi32(11), In.Vi32(18)));
        Check.Result(597, "Sve.AddSaturate(Vector<int>, Vector<int>)", hash);
    }

    private static void M598()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AddSaturate(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.AddSaturate(In.Vu32(11), In.Vu32(18)));
        Check.Result(598, "Sve.AddSaturate(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M599()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AddSaturate(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.AddSaturate(In.Vi64(11), In.Vi64(18)));
        Check.Result(599, "Sve.AddSaturate(Vector<long>, Vector<long>)", hash);
    }

    private static void M600()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AddSaturate(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.AddSaturate(In.Vu64(11), In.Vu64(18)));
        Check.Result(600, "Sve.AddSaturate(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M601()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Divide(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.Divide(In.Vf32(11), In.Vf32(18)));
        Check.Result(601, "Sve.Divide(Vector<float>, Vector<float>)", hash);
    }

    private static void M602()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Divide(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.Divide(In.Vf64(11), In.Vf64(18)));
        Check.Result(602, "Sve.Divide(Vector<double>, Vector<double>)", hash);
    }

    private static void M603()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.FusedMultiplyAdd(In.Vf32(0), In.Vf32(7), In.Vf32(14)));
        hash = Hash.Add(hash, Sve.FusedMultiplyAdd(In.Vf32(11), In.Vf32(18), In.Vf32(25)));
        Check.Result(603, "Sve.FusedMultiplyAdd(Vector<float>, Vector<float>, Vector<float>)", hash);
    }

    private static void M604()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.FusedMultiplyAdd(In.Vf64(0), In.Vf64(7), In.Vf64(14)));
        hash = Hash.Add(hash, Sve.FusedMultiplyAdd(In.Vf64(11), In.Vf64(18), In.Vf64(25)));
        Check.Result(604, "Sve.FusedMultiplyAdd(Vector<double>, Vector<double>, Vector<double>)", hash);
    }

    private static void M605()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.FusedMultiplySubtract(In.Vf32(0), In.Vf32(7), In.Vf32(14)));
        hash = Hash.Add(hash, Sve.FusedMultiplySubtract(In.Vf32(11), In.Vf32(18), In.Vf32(25)));
        Check.Result(605, "Sve.FusedMultiplySubtract(Vector<float>, Vector<float>, Vector<float>)", hash);
    }

    private static void M606()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.FusedMultiplySubtract(In.Vf64(0), In.Vf64(7), In.Vf64(14)));
        hash = Hash.Add(hash, Sve.FusedMultiplySubtract(In.Vf64(11), In.Vf64(18), In.Vf64(25)));
        Check.Result(606, "Sve.FusedMultiplySubtract(Vector<double>, Vector<double>, Vector<double>)", hash);
    }

    private static void M607()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Max(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.Max(In.Vi8(11), In.Vi8(18)));
        Check.Result(607, "Sve.Max(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M608()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Max(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.Max(In.Vu8(11), In.Vu8(18)));
        Check.Result(608, "Sve.Max(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M609()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Max(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.Max(In.Vi16(11), In.Vi16(18)));
        Check.Result(609, "Sve.Max(Vector<short>, Vector<short>)", hash);
    }

    private static void M610()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Max(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.Max(In.Vu16(11), In.Vu16(18)));
        Check.Result(610, "Sve.Max(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M611()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Max(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.Max(In.Vi32(11), In.Vi32(18)));
        Check.Result(611, "Sve.Max(Vector<int>, Vector<int>)", hash);
    }

    private static void M612()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Max(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.Max(In.Vu32(11), In.Vu32(18)));
        Check.Result(612, "Sve.Max(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M613()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Max(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.Max(In.Vi64(11), In.Vi64(18)));
        Check.Result(613, "Sve.Max(Vector<long>, Vector<long>)", hash);
    }

    private static void M614()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Max(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.Max(In.Vu64(11), In.Vu64(18)));
        Check.Result(614, "Sve.Max(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M615()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Max(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.Max(In.Vf32(11), In.Vf32(18)));
        Check.Result(615, "Sve.Max(Vector<float>, Vector<float>)", hash);
    }

    private static void M616()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Max(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.Max(In.Vf64(11), In.Vf64(18)));
        Check.Result(616, "Sve.Max(Vector<double>, Vector<double>)", hash);
    }

    private static void M617()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MaxNumber(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.MaxNumber(In.Vf32(11), In.Vf32(18)));
        Check.Result(617, "Sve.MaxNumber(Vector<float>, Vector<float>)", hash);
    }

    private static void M618()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MaxNumber(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.MaxNumber(In.Vf64(11), In.Vf64(18)));
        Check.Result(618, "Sve.MaxNumber(Vector<double>, Vector<double>)", hash);
    }

    private static void M619()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Min(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.Min(In.Vi8(11), In.Vi8(18)));
        Check.Result(619, "Sve.Min(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M620()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Min(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.Min(In.Vu8(11), In.Vu8(18)));
        Check.Result(620, "Sve.Min(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M621()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Min(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.Min(In.Vi16(11), In.Vi16(18)));
        Check.Result(621, "Sve.Min(Vector<short>, Vector<short>)", hash);
    }

    private static void M622()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Min(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.Min(In.Vu16(11), In.Vu16(18)));
        Check.Result(622, "Sve.Min(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M623()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Min(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.Min(In.Vi32(11), In.Vi32(18)));
        Check.Result(623, "Sve.Min(Vector<int>, Vector<int>)", hash);
    }

    private static void M624()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Min(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.Min(In.Vu32(11), In.Vu32(18)));
        Check.Result(624, "Sve.Min(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M625()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Min(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.Min(In.Vi64(11), In.Vi64(18)));
        Check.Result(625, "Sve.Min(Vector<long>, Vector<long>)", hash);
    }

    private static void M626()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Min(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.Min(In.Vu64(11), In.Vu64(18)));
        Check.Result(626, "Sve.Min(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M627()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Min(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.Min(In.Vf32(11), In.Vf32(18)));
        Check.Result(627, "Sve.Min(Vector<float>, Vector<float>)", hash);
    }

    private static void M628()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Min(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.Min(In.Vf64(11), In.Vf64(18)));
        Check.Result(628, "Sve.Min(Vector<double>, Vector<double>)", hash);
    }

    private static void M629()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MinNumber(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.MinNumber(In.Vf32(11), In.Vf32(18)));
        Check.Result(629, "Sve.MinNumber(Vector<float>, Vector<float>)", hash);
    }

    private static void M630()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MinNumber(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.MinNumber(In.Vf64(11), In.Vf64(18)));
        Check.Result(630, "Sve.MinNumber(Vector<double>, Vector<double>)", hash);
    }

    private static void M631()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Multiply(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.Multiply(In.Vi8(11), In.Vi8(18)));
        Check.Result(631, "Sve.Multiply(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M632()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Multiply(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.Multiply(In.Vu8(11), In.Vu8(18)));
        Check.Result(632, "Sve.Multiply(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M633()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Multiply(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.Multiply(In.Vi16(11), In.Vi16(18)));
        Check.Result(633, "Sve.Multiply(Vector<short>, Vector<short>)", hash);
    }

    private static void M634()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Multiply(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.Multiply(In.Vu16(11), In.Vu16(18)));
        Check.Result(634, "Sve.Multiply(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M635()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Multiply(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.Multiply(In.Vi32(11), In.Vi32(18)));
        Check.Result(635, "Sve.Multiply(Vector<int>, Vector<int>)", hash);
    }

    private static void M636()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Multiply(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.Multiply(In.Vu32(11), In.Vu32(18)));
        Check.Result(636, "Sve.Multiply(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M637()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Multiply(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.Multiply(In.Vi64(11), In.Vi64(18)));
        Check.Result(637, "Sve.Multiply(Vector<long>, Vector<long>)", hash);
    }

    private static void M638()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Multiply(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.Multiply(In.Vu64(11), In.Vu64(18)));
        Check.Result(638, "Sve.Multiply(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M639()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Multiply(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.Multiply(In.Vf32(11), In.Vf32(18)));
        Check.Result(639, "Sve.Multiply(Vector<float>, Vector<float>)", hash);
    }

    private static void M640()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Multiply(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.Multiply(In.Vf64(11), In.Vf64(18)));
        Check.Result(640, "Sve.Multiply(Vector<double>, Vector<double>)", hash);
    }

    private static void M641()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MultiplyAdd(In.Vi8(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve.MultiplyAdd(In.Vi8(11), In.Vi8(18), In.Vi8(25)));
        Check.Result(641, "Sve.MultiplyAdd(Vector<sbyte>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M642()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MultiplyAdd(In.Vu8(0), In.Vu8(7), In.Vu8(14)));
        hash = Hash.Add(hash, Sve.MultiplyAdd(In.Vu8(11), In.Vu8(18), In.Vu8(25)));
        Check.Result(642, "Sve.MultiplyAdd(Vector<byte>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M643()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MultiplyAdd(In.Vi16(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve.MultiplyAdd(In.Vi16(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(643, "Sve.MultiplyAdd(Vector<short>, Vector<short>, Vector<short>)", hash);
    }

    private static void M644()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MultiplyAdd(In.Vu16(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve.MultiplyAdd(In.Vu16(11), In.Vu16(18), In.Vu16(25)));
        Check.Result(644, "Sve.MultiplyAdd(Vector<ushort>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M645()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MultiplyAdd(In.Vi32(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve.MultiplyAdd(In.Vi32(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(645, "Sve.MultiplyAdd(Vector<int>, Vector<int>, Vector<int>)", hash);
    }

    private static void M646()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MultiplyAdd(In.Vu32(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve.MultiplyAdd(In.Vu32(11), In.Vu32(18), In.Vu32(25)));
        Check.Result(646, "Sve.MultiplyAdd(Vector<uint>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M647()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MultiplyAdd(In.Vi64(0), In.Vi64(7), In.Vi64(14)));
        hash = Hash.Add(hash, Sve.MultiplyAdd(In.Vi64(11), In.Vi64(18), In.Vi64(25)));
        Check.Result(647, "Sve.MultiplyAdd(Vector<long>, Vector<long>, Vector<long>)", hash);
    }

    private static void M648()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MultiplyAdd(In.Vu64(0), In.Vu64(7), In.Vu64(14)));
        hash = Hash.Add(hash, Sve.MultiplyAdd(In.Vu64(11), In.Vu64(18), In.Vu64(25)));
        Check.Result(648, "Sve.MultiplyAdd(Vector<ulong>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M649()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MultiplySubtract(In.Vi8(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve.MultiplySubtract(In.Vi8(11), In.Vi8(18), In.Vi8(25)));
        Check.Result(649, "Sve.MultiplySubtract(Vector<sbyte>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M650()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MultiplySubtract(In.Vu8(0), In.Vu8(7), In.Vu8(14)));
        hash = Hash.Add(hash, Sve.MultiplySubtract(In.Vu8(11), In.Vu8(18), In.Vu8(25)));
        Check.Result(650, "Sve.MultiplySubtract(Vector<byte>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M651()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MultiplySubtract(In.Vi16(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve.MultiplySubtract(In.Vi16(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(651, "Sve.MultiplySubtract(Vector<short>, Vector<short>, Vector<short>)", hash);
    }

    private static void M652()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MultiplySubtract(In.Vu16(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve.MultiplySubtract(In.Vu16(11), In.Vu16(18), In.Vu16(25)));
        Check.Result(652, "Sve.MultiplySubtract(Vector<ushort>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M653()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MultiplySubtract(In.Vi32(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve.MultiplySubtract(In.Vi32(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(653, "Sve.MultiplySubtract(Vector<int>, Vector<int>, Vector<int>)", hash);
    }

    private static void M654()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MultiplySubtract(In.Vu32(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve.MultiplySubtract(In.Vu32(11), In.Vu32(18), In.Vu32(25)));
        Check.Result(654, "Sve.MultiplySubtract(Vector<uint>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M655()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MultiplySubtract(In.Vi64(0), In.Vi64(7), In.Vi64(14)));
        hash = Hash.Add(hash, Sve.MultiplySubtract(In.Vi64(11), In.Vi64(18), In.Vi64(25)));
        Check.Result(655, "Sve.MultiplySubtract(Vector<long>, Vector<long>, Vector<long>)", hash);
    }

    private static void M656()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MultiplySubtract(In.Vu64(0), In.Vu64(7), In.Vu64(14)));
        hash = Hash.Add(hash, Sve.MultiplySubtract(In.Vu64(11), In.Vu64(18), In.Vu64(25)));
        Check.Result(656, "Sve.MultiplySubtract(Vector<ulong>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M657()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Negate(In.Vi8(0)));
        hash = Hash.Add(hash, Sve.Negate(In.Vi8(11)));
        Check.Result(657, "Sve.Negate(Vector<sbyte>)", hash);
    }

    private static void M658()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Negate(In.Vi16(0)));
        hash = Hash.Add(hash, Sve.Negate(In.Vi16(11)));
        Check.Result(658, "Sve.Negate(Vector<short>)", hash);
    }

    private static void M659()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Negate(In.Vi32(0)));
        hash = Hash.Add(hash, Sve.Negate(In.Vi32(11)));
        Check.Result(659, "Sve.Negate(Vector<int>)", hash);
    }

    private static void M660()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Negate(In.Vi64(0)));
        hash = Hash.Add(hash, Sve.Negate(In.Vi64(11)));
        Check.Result(660, "Sve.Negate(Vector<long>)", hash);
    }

    private static void M661()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Negate(In.Vf32(0)));
        hash = Hash.Add(hash, Sve.Negate(In.Vf32(11)));
        Check.Result(661, "Sve.Negate(Vector<float>)", hash);
    }

    private static void M662()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Negate(In.Vf64(0)));
        hash = Hash.Add(hash, Sve.Negate(In.Vf64(11)));
        Check.Result(662, "Sve.Negate(Vector<double>)", hash);
    }

    private static void M663()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Sqrt(In.Vf32(0)));
        hash = Hash.Add(hash, Sve.Sqrt(In.Vf32(11)));
        Check.Result(663, "Sve.Sqrt(Vector<float>)", hash);
    }

    private static void M664()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Sqrt(In.Vf64(0)));
        hash = Hash.Add(hash, Sve.Sqrt(In.Vf64(11)));
        Check.Result(664, "Sve.Sqrt(Vector<double>)", hash);
    }

    private static void M665()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Subtract(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.Subtract(In.Vi8(11), In.Vi8(18)));
        Check.Result(665, "Sve.Subtract(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M666()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Subtract(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.Subtract(In.Vu8(11), In.Vu8(18)));
        Check.Result(666, "Sve.Subtract(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M667()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Subtract(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.Subtract(In.Vi16(11), In.Vi16(18)));
        Check.Result(667, "Sve.Subtract(Vector<short>, Vector<short>)", hash);
    }

    private static void M668()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Subtract(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.Subtract(In.Vu16(11), In.Vu16(18)));
        Check.Result(668, "Sve.Subtract(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M669()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Subtract(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.Subtract(In.Vi32(11), In.Vi32(18)));
        Check.Result(669, "Sve.Subtract(Vector<int>, Vector<int>)", hash);
    }

    private static void M670()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Subtract(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.Subtract(In.Vu32(11), In.Vu32(18)));
        Check.Result(670, "Sve.Subtract(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M671()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Subtract(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.Subtract(In.Vi64(11), In.Vi64(18)));
        Check.Result(671, "Sve.Subtract(Vector<long>, Vector<long>)", hash);
    }

    private static void M672()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Subtract(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.Subtract(In.Vu64(11), In.Vu64(18)));
        Check.Result(672, "Sve.Subtract(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M673()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Subtract(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.Subtract(In.Vf32(11), In.Vf32(18)));
        Check.Result(673, "Sve.Subtract(Vector<float>, Vector<float>)", hash);
    }

    private static void M674()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Subtract(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.Subtract(In.Vf64(11), In.Vf64(18)));
        Check.Result(674, "Sve.Subtract(Vector<double>, Vector<double>)", hash);
    }

    private static void M675()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SubtractSaturate(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.SubtractSaturate(In.Vi8(11), In.Vi8(18)));
        Check.Result(675, "Sve.SubtractSaturate(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M676()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SubtractSaturate(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.SubtractSaturate(In.Vu8(11), In.Vu8(18)));
        Check.Result(676, "Sve.SubtractSaturate(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M677()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SubtractSaturate(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.SubtractSaturate(In.Vi16(11), In.Vi16(18)));
        Check.Result(677, "Sve.SubtractSaturate(Vector<short>, Vector<short>)", hash);
    }

    private static void M678()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SubtractSaturate(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.SubtractSaturate(In.Vu16(11), In.Vu16(18)));
        Check.Result(678, "Sve.SubtractSaturate(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M679()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SubtractSaturate(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.SubtractSaturate(In.Vi32(11), In.Vi32(18)));
        Check.Result(679, "Sve.SubtractSaturate(Vector<int>, Vector<int>)", hash);
    }

    private static void M680()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SubtractSaturate(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.SubtractSaturate(In.Vu32(11), In.Vu32(18)));
        Check.Result(680, "Sve.SubtractSaturate(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M681()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SubtractSaturate(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.SubtractSaturate(In.Vi64(11), In.Vi64(18)));
        Check.Result(681, "Sve.SubtractSaturate(Vector<long>, Vector<long>)", hash);
    }

    private static void M682()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.SubtractSaturate(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.SubtractSaturate(In.Vu64(11), In.Vu64(18)));
        Check.Result(682, "Sve.SubtractSaturate(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M683()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.And(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.And(In.Vi8(11), In.Vi8(18)));
        Check.Result(683, "Sve.And(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M684()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.And(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.And(In.Vu8(11), In.Vu8(18)));
        Check.Result(684, "Sve.And(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M685()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.And(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.And(In.Vi16(11), In.Vi16(18)));
        Check.Result(685, "Sve.And(Vector<short>, Vector<short>)", hash);
    }

    private static void M686()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.And(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.And(In.Vu16(11), In.Vu16(18)));
        Check.Result(686, "Sve.And(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M687()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.And(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.And(In.Vi32(11), In.Vi32(18)));
        Check.Result(687, "Sve.And(Vector<int>, Vector<int>)", hash);
    }

    private static void M688()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.And(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.And(In.Vu32(11), In.Vu32(18)));
        Check.Result(688, "Sve.And(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M689()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.And(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.And(In.Vi64(11), In.Vi64(18)));
        Check.Result(689, "Sve.And(Vector<long>, Vector<long>)", hash);
    }

    private static void M690()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.And(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.And(In.Vu64(11), In.Vu64(18)));
        Check.Result(690, "Sve.And(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M691()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.BitwiseClear(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.BitwiseClear(In.Vi8(11), In.Vi8(18)));
        Check.Result(691, "Sve.BitwiseClear(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M692()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.BitwiseClear(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.BitwiseClear(In.Vu8(11), In.Vu8(18)));
        Check.Result(692, "Sve.BitwiseClear(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M693()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.BitwiseClear(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.BitwiseClear(In.Vi16(11), In.Vi16(18)));
        Check.Result(693, "Sve.BitwiseClear(Vector<short>, Vector<short>)", hash);
    }

    private static void M694()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.BitwiseClear(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.BitwiseClear(In.Vu16(11), In.Vu16(18)));
        Check.Result(694, "Sve.BitwiseClear(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M695()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.BitwiseClear(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.BitwiseClear(In.Vi32(11), In.Vi32(18)));
        Check.Result(695, "Sve.BitwiseClear(Vector<int>, Vector<int>)", hash);
    }

    private static void M696()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.BitwiseClear(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.BitwiseClear(In.Vu32(11), In.Vu32(18)));
        Check.Result(696, "Sve.BitwiseClear(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M697()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.BitwiseClear(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.BitwiseClear(In.Vi64(11), In.Vi64(18)));
        Check.Result(697, "Sve.BitwiseClear(Vector<long>, Vector<long>)", hash);
    }

    private static void M698()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.BitwiseClear(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.BitwiseClear(In.Vu64(11), In.Vu64(18)));
        Check.Result(698, "Sve.BitwiseClear(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M699()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Not(In.Vi8(0)));
        hash = Hash.Add(hash, Sve.Not(In.Vi8(11)));
        Check.Result(699, "Sve.Not(Vector<sbyte>)", hash);
    }

    private static void M700()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Not(In.Vu8(0)));
        hash = Hash.Add(hash, Sve.Not(In.Vu8(11)));
        Check.Result(700, "Sve.Not(Vector<byte>)", hash);
    }

    private static void M701()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Not(In.Vi16(0)));
        hash = Hash.Add(hash, Sve.Not(In.Vi16(11)));
        Check.Result(701, "Sve.Not(Vector<short>)", hash);
    }

    private static void M702()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Not(In.Vu16(0)));
        hash = Hash.Add(hash, Sve.Not(In.Vu16(11)));
        Check.Result(702, "Sve.Not(Vector<ushort>)", hash);
    }

    private static void M703()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Not(In.Vi32(0)));
        hash = Hash.Add(hash, Sve.Not(In.Vi32(11)));
        Check.Result(703, "Sve.Not(Vector<int>)", hash);
    }

    private static void M704()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Not(In.Vu32(0)));
        hash = Hash.Add(hash, Sve.Not(In.Vu32(11)));
        Check.Result(704, "Sve.Not(Vector<uint>)", hash);
    }

    private static void M705()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Not(In.Vi64(0)));
        hash = Hash.Add(hash, Sve.Not(In.Vi64(11)));
        Check.Result(705, "Sve.Not(Vector<long>)", hash);
    }

    private static void M706()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Not(In.Vu64(0)));
        hash = Hash.Add(hash, Sve.Not(In.Vu64(11)));
        Check.Result(706, "Sve.Not(Vector<ulong>)", hash);
    }

    private static void M707()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Or(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.Or(In.Vi8(11), In.Vi8(18)));
        Check.Result(707, "Sve.Or(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M708()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Or(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.Or(In.Vu8(11), In.Vu8(18)));
        Check.Result(708, "Sve.Or(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M709()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Or(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.Or(In.Vi16(11), In.Vi16(18)));
        Check.Result(709, "Sve.Or(Vector<short>, Vector<short>)", hash);
    }

    private static void M710()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Or(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.Or(In.Vu16(11), In.Vu16(18)));
        Check.Result(710, "Sve.Or(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M711()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Or(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.Or(In.Vi32(11), In.Vi32(18)));
        Check.Result(711, "Sve.Or(Vector<int>, Vector<int>)", hash);
    }

    private static void M712()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Or(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.Or(In.Vu32(11), In.Vu32(18)));
        Check.Result(712, "Sve.Or(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M713()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Or(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.Or(In.Vi64(11), In.Vi64(18)));
        Check.Result(713, "Sve.Or(Vector<long>, Vector<long>)", hash);
    }

    private static void M714()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Or(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.Or(In.Vu64(11), In.Vu64(18)));
        Check.Result(714, "Sve.Or(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M715()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Xor(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.Xor(In.Vi8(11), In.Vi8(18)));
        Check.Result(715, "Sve.Xor(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M716()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Xor(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.Xor(In.Vu8(11), In.Vu8(18)));
        Check.Result(716, "Sve.Xor(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M717()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Xor(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.Xor(In.Vi16(11), In.Vi16(18)));
        Check.Result(717, "Sve.Xor(Vector<short>, Vector<short>)", hash);
    }

    private static void M718()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Xor(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.Xor(In.Vu16(11), In.Vu16(18)));
        Check.Result(718, "Sve.Xor(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M719()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Xor(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.Xor(In.Vi32(11), In.Vi32(18)));
        Check.Result(719, "Sve.Xor(Vector<int>, Vector<int>)", hash);
    }

    private static void M720()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Xor(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.Xor(In.Vu32(11), In.Vu32(18)));
        Check.Result(720, "Sve.Xor(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M721()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Xor(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.Xor(In.Vi64(11), In.Vi64(18)));
        Check.Result(721, "Sve.Xor(Vector<long>, Vector<long>)", hash);
    }

    private static void M722()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Xor(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.Xor(In.Vu64(11), In.Vu64(18)));
        Check.Result(722, "Sve.Xor(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M723()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vi8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vi8(11), In.Vu8(18)));
        Check.Result(723, "Sve.ShiftLeftLogical(Vector<sbyte>, Vector<byte>)", hash);
    }

    private static void M724()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vu8(11), In.Vu8(18)));
        Check.Result(724, "Sve.ShiftLeftLogical(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M725()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vi16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vi16(11), In.Vu16(18)));
        Check.Result(725, "Sve.ShiftLeftLogical(Vector<short>, Vector<ushort>)", hash);
    }

    private static void M726()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vu16(11), In.Vu16(18)));
        Check.Result(726, "Sve.ShiftLeftLogical(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M727()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vi32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vi32(11), In.Vu32(18)));
        Check.Result(727, "Sve.ShiftLeftLogical(Vector<int>, Vector<uint>)", hash);
    }

    private static void M728()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vu32(11), In.Vu32(18)));
        Check.Result(728, "Sve.ShiftLeftLogical(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M729()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vi64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vi64(11), In.Vu64(18)));
        Check.Result(729, "Sve.ShiftLeftLogical(Vector<long>, Vector<ulong>)", hash);
    }

    private static void M730()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vu64(11), In.Vu64(18)));
        Check.Result(730, "Sve.ShiftLeftLogical(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M731()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vi8(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vi8(11), In.Vu64(18)));
        Check.Result(731, "Sve.ShiftLeftLogical(Vector<sbyte>, Vector<ulong>)", hash);
    }

    private static void M732()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vu8(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vu8(11), In.Vu64(18)));
        Check.Result(732, "Sve.ShiftLeftLogical(Vector<byte>, Vector<ulong>)", hash);
    }

    private static void M733()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vi16(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vi16(11), In.Vu64(18)));
        Check.Result(733, "Sve.ShiftLeftLogical(Vector<short>, Vector<ulong>)", hash);
    }

    private static void M734()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vu16(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vu16(11), In.Vu64(18)));
        Check.Result(734, "Sve.ShiftLeftLogical(Vector<ushort>, Vector<ulong>)", hash);
    }

    private static void M735()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vi32(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vi32(11), In.Vu64(18)));
        Check.Result(735, "Sve.ShiftLeftLogical(Vector<int>, Vector<ulong>)", hash);
    }

    private static void M736()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vu32(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.ShiftLeftLogical(In.Vu32(11), In.Vu64(18)));
        Check.Result(736, "Sve.ShiftLeftLogical(Vector<uint>, Vector<ulong>)", hash);
    }

    private static void M737()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftRightArithmetic(In.Vi8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.ShiftRightArithmetic(In.Vi8(11), In.Vu8(18)));
        Check.Result(737, "Sve.ShiftRightArithmetic(Vector<sbyte>, Vector<byte>)", hash);
    }

    private static void M738()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftRightArithmetic(In.Vi16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.ShiftRightArithmetic(In.Vi16(11), In.Vu16(18)));
        Check.Result(738, "Sve.ShiftRightArithmetic(Vector<short>, Vector<ushort>)", hash);
    }

    private static void M739()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftRightArithmetic(In.Vi32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.ShiftRightArithmetic(In.Vi32(11), In.Vu32(18)));
        Check.Result(739, "Sve.ShiftRightArithmetic(Vector<int>, Vector<uint>)", hash);
    }

    private static void M740()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftRightArithmetic(In.Vi64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.ShiftRightArithmetic(In.Vi64(11), In.Vu64(18)));
        Check.Result(740, "Sve.ShiftRightArithmetic(Vector<long>, Vector<ulong>)", hash);
    }

    private static void M741()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftRightArithmetic(In.Vi8(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.ShiftRightArithmetic(In.Vi8(11), In.Vu64(18)));
        Check.Result(741, "Sve.ShiftRightArithmetic(Vector<sbyte>, Vector<ulong>)", hash);
    }

    private static void M742()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftRightArithmetic(In.Vi16(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.ShiftRightArithmetic(In.Vi16(11), In.Vu64(18)));
        Check.Result(742, "Sve.ShiftRightArithmetic(Vector<short>, Vector<ulong>)", hash);
    }

    private static void M743()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftRightArithmetic(In.Vi32(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.ShiftRightArithmetic(In.Vi32(11), In.Vu64(18)));
        Check.Result(743, "Sve.ShiftRightArithmetic(Vector<int>, Vector<ulong>)", hash);
    }

    private static void M744()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftRightLogical(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.ShiftRightLogical(In.Vu8(11), In.Vu8(18)));
        Check.Result(744, "Sve.ShiftRightLogical(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M745()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftRightLogical(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.ShiftRightLogical(In.Vu16(11), In.Vu16(18)));
        Check.Result(745, "Sve.ShiftRightLogical(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M746()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftRightLogical(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.ShiftRightLogical(In.Vu32(11), In.Vu32(18)));
        Check.Result(746, "Sve.ShiftRightLogical(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M747()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftRightLogical(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.ShiftRightLogical(In.Vu64(11), In.Vu64(18)));
        Check.Result(747, "Sve.ShiftRightLogical(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M748()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftRightLogical(In.Vu8(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.ShiftRightLogical(In.Vu8(11), In.Vu64(18)));
        Check.Result(748, "Sve.ShiftRightLogical(Vector<byte>, Vector<ulong>)", hash);
    }

    private static void M749()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftRightLogical(In.Vu16(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.ShiftRightLogical(In.Vu16(11), In.Vu64(18)));
        Check.Result(749, "Sve.ShiftRightLogical(Vector<ushort>, Vector<ulong>)", hash);
    }

    private static void M750()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ShiftRightLogical(In.Vu32(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.ShiftRightLogical(In.Vu32(11), In.Vu64(18)));
        Check.Result(750, "Sve.ShiftRightLogical(Vector<uint>, Vector<ulong>)", hash);
    }

    private static void M751()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareEqual(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.CompareEqual(In.Vi8(11), In.Vi8(18)));
        Check.Result(751, "Sve.CompareEqual(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M752()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareEqual(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.CompareEqual(In.Vu8(11), In.Vu8(18)));
        Check.Result(752, "Sve.CompareEqual(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M753()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareEqual(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.CompareEqual(In.Vi16(11), In.Vi16(18)));
        Check.Result(753, "Sve.CompareEqual(Vector<short>, Vector<short>)", hash);
    }

    private static void M754()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareEqual(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.CompareEqual(In.Vu16(11), In.Vu16(18)));
        Check.Result(754, "Sve.CompareEqual(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M755()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareEqual(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.CompareEqual(In.Vi32(11), In.Vi32(18)));
        Check.Result(755, "Sve.CompareEqual(Vector<int>, Vector<int>)", hash);
    }

    private static void M756()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareEqual(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.CompareEqual(In.Vu32(11), In.Vu32(18)));
        Check.Result(756, "Sve.CompareEqual(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M757()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareEqual(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.CompareEqual(In.Vi64(11), In.Vi64(18)));
        Check.Result(757, "Sve.CompareEqual(Vector<long>, Vector<long>)", hash);
    }

    private static void M758()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareEqual(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.CompareEqual(In.Vu64(11), In.Vu64(18)));
        Check.Result(758, "Sve.CompareEqual(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M759()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareEqual(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.CompareEqual(In.Vf32(11), In.Vf32(18)));
        Check.Result(759, "Sve.CompareEqual(Vector<float>, Vector<float>)", hash);
    }

    private static void M760()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareEqual(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.CompareEqual(In.Vf64(11), In.Vf64(18)));
        Check.Result(760, "Sve.CompareEqual(Vector<double>, Vector<double>)", hash);
    }

    private static void M761()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareEqual(In.Vi8(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.CompareEqual(In.Vi8(11), In.Vi64(18)));
        Check.Result(761, "Sve.CompareEqual(Vector<sbyte>, Vector<long>)", hash);
    }

    private static void M762()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareEqual(In.Vi16(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.CompareEqual(In.Vi16(11), In.Vi64(18)));
        Check.Result(762, "Sve.CompareEqual(Vector<short>, Vector<long>)", hash);
    }

    private static void M763()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareEqual(In.Vi32(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.CompareEqual(In.Vi32(11), In.Vi64(18)));
        Check.Result(763, "Sve.CompareEqual(Vector<int>, Vector<long>)", hash);
    }

    private static void M764()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vi8(11), In.Vi8(18)));
        Check.Result(764, "Sve.CompareGreaterThan(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M765()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vu8(11), In.Vu8(18)));
        Check.Result(765, "Sve.CompareGreaterThan(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M766()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vi16(11), In.Vi16(18)));
        Check.Result(766, "Sve.CompareGreaterThan(Vector<short>, Vector<short>)", hash);
    }

    private static void M767()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vu16(11), In.Vu16(18)));
        Check.Result(767, "Sve.CompareGreaterThan(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M768()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vi32(11), In.Vi32(18)));
        Check.Result(768, "Sve.CompareGreaterThan(Vector<int>, Vector<int>)", hash);
    }

    private static void M769()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vu32(11), In.Vu32(18)));
        Check.Result(769, "Sve.CompareGreaterThan(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M770()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vi64(11), In.Vi64(18)));
        Check.Result(770, "Sve.CompareGreaterThan(Vector<long>, Vector<long>)", hash);
    }

    private static void M771()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vu64(11), In.Vu64(18)));
        Check.Result(771, "Sve.CompareGreaterThan(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M772()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vf32(11), In.Vf32(18)));
        Check.Result(772, "Sve.CompareGreaterThan(Vector<float>, Vector<float>)", hash);
    }

    private static void M773()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vf64(11), In.Vf64(18)));
        Check.Result(773, "Sve.CompareGreaterThan(Vector<double>, Vector<double>)", hash);
    }

    private static void M774()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vi8(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vi8(11), In.Vi64(18)));
        Check.Result(774, "Sve.CompareGreaterThan(Vector<sbyte>, Vector<long>)", hash);
    }

    private static void M775()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vu8(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vu8(11), In.Vu64(18)));
        Check.Result(775, "Sve.CompareGreaterThan(Vector<byte>, Vector<ulong>)", hash);
    }

    private static void M776()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vi16(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vi16(11), In.Vi64(18)));
        Check.Result(776, "Sve.CompareGreaterThan(Vector<short>, Vector<long>)", hash);
    }

    private static void M777()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vu16(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vu16(11), In.Vu64(18)));
        Check.Result(777, "Sve.CompareGreaterThan(Vector<ushort>, Vector<ulong>)", hash);
    }

    private static void M778()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vi32(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vi32(11), In.Vi64(18)));
        Check.Result(778, "Sve.CompareGreaterThan(Vector<int>, Vector<long>)", hash);
    }

    private static void M779()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vu32(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThan(In.Vu32(11), In.Vu64(18)));
        Check.Result(779, "Sve.CompareGreaterThan(Vector<uint>, Vector<ulong>)", hash);
    }

    private static void M780()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vi8(11), In.Vi8(18)));
        Check.Result(780, "Sve.CompareGreaterThanOrEqual(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M781()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vu8(11), In.Vu8(18)));
        Check.Result(781, "Sve.CompareGreaterThanOrEqual(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M782()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vi16(11), In.Vi16(18)));
        Check.Result(782, "Sve.CompareGreaterThanOrEqual(Vector<short>, Vector<short>)", hash);
    }

    private static void M783()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vu16(11), In.Vu16(18)));
        Check.Result(783, "Sve.CompareGreaterThanOrEqual(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M784()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vi32(11), In.Vi32(18)));
        Check.Result(784, "Sve.CompareGreaterThanOrEqual(Vector<int>, Vector<int>)", hash);
    }

    private static void M785()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vu32(11), In.Vu32(18)));
        Check.Result(785, "Sve.CompareGreaterThanOrEqual(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M786()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vi64(11), In.Vi64(18)));
        Check.Result(786, "Sve.CompareGreaterThanOrEqual(Vector<long>, Vector<long>)", hash);
    }

    private static void M787()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vu64(11), In.Vu64(18)));
        Check.Result(787, "Sve.CompareGreaterThanOrEqual(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M788()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vf32(11), In.Vf32(18)));
        Check.Result(788, "Sve.CompareGreaterThanOrEqual(Vector<float>, Vector<float>)", hash);
    }

    private static void M789()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vf64(11), In.Vf64(18)));
        Check.Result(789, "Sve.CompareGreaterThanOrEqual(Vector<double>, Vector<double>)", hash);
    }

    private static void M790()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vi8(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vi8(11), In.Vi64(18)));
        Check.Result(790, "Sve.CompareGreaterThanOrEqual(Vector<sbyte>, Vector<long>)", hash);
    }

    private static void M791()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vu8(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vu8(11), In.Vu64(18)));
        Check.Result(791, "Sve.CompareGreaterThanOrEqual(Vector<byte>, Vector<ulong>)", hash);
    }

    private static void M792()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vi16(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vi16(11), In.Vi64(18)));
        Check.Result(792, "Sve.CompareGreaterThanOrEqual(Vector<short>, Vector<long>)", hash);
    }

    private static void M793()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vu16(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vu16(11), In.Vu64(18)));
        Check.Result(793, "Sve.CompareGreaterThanOrEqual(Vector<ushort>, Vector<ulong>)", hash);
    }

    private static void M794()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vi32(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vi32(11), In.Vi64(18)));
        Check.Result(794, "Sve.CompareGreaterThanOrEqual(Vector<int>, Vector<long>)", hash);
    }

    private static void M795()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vu32(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.CompareGreaterThanOrEqual(In.Vu32(11), In.Vu64(18)));
        Check.Result(795, "Sve.CompareGreaterThanOrEqual(Vector<uint>, Vector<ulong>)", hash);
    }

    private static void M796()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vi8(11), In.Vi8(18)));
        Check.Result(796, "Sve.CompareLessThan(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M797()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vu8(11), In.Vu8(18)));
        Check.Result(797, "Sve.CompareLessThan(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M798()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vi16(11), In.Vi16(18)));
        Check.Result(798, "Sve.CompareLessThan(Vector<short>, Vector<short>)", hash);
    }

    private static void M799()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vu16(11), In.Vu16(18)));
        Check.Result(799, "Sve.CompareLessThan(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M800()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vi32(11), In.Vi32(18)));
        Check.Result(800, "Sve.CompareLessThan(Vector<int>, Vector<int>)", hash);
    }

    private static void M801()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vu32(11), In.Vu32(18)));
        Check.Result(801, "Sve.CompareLessThan(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M802()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vi64(11), In.Vi64(18)));
        Check.Result(802, "Sve.CompareLessThan(Vector<long>, Vector<long>)", hash);
    }

    private static void M803()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vu64(11), In.Vu64(18)));
        Check.Result(803, "Sve.CompareLessThan(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M804()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vf32(11), In.Vf32(18)));
        Check.Result(804, "Sve.CompareLessThan(Vector<float>, Vector<float>)", hash);
    }

    private static void M805()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vf64(11), In.Vf64(18)));
        Check.Result(805, "Sve.CompareLessThan(Vector<double>, Vector<double>)", hash);
    }

    private static void M806()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vi8(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vi8(11), In.Vi64(18)));
        Check.Result(806, "Sve.CompareLessThan(Vector<sbyte>, Vector<long>)", hash);
    }

    private static void M807()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vu8(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vu8(11), In.Vu64(18)));
        Check.Result(807, "Sve.CompareLessThan(Vector<byte>, Vector<ulong>)", hash);
    }

    private static void M808()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vi16(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vi16(11), In.Vi64(18)));
        Check.Result(808, "Sve.CompareLessThan(Vector<short>, Vector<long>)", hash);
    }

    private static void M809()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vu16(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vu16(11), In.Vu64(18)));
        Check.Result(809, "Sve.CompareLessThan(Vector<ushort>, Vector<ulong>)", hash);
    }

    private static void M810()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vi32(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vi32(11), In.Vi64(18)));
        Check.Result(810, "Sve.CompareLessThan(Vector<int>, Vector<long>)", hash);
    }

    private static void M811()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vu32(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.CompareLessThan(In.Vu32(11), In.Vu64(18)));
        Check.Result(811, "Sve.CompareLessThan(Vector<uint>, Vector<ulong>)", hash);
    }

    private static void M812()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vi8(11), In.Vi8(18)));
        Check.Result(812, "Sve.CompareLessThanOrEqual(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M813()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vu8(11), In.Vu8(18)));
        Check.Result(813, "Sve.CompareLessThanOrEqual(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M814()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vi16(11), In.Vi16(18)));
        Check.Result(814, "Sve.CompareLessThanOrEqual(Vector<short>, Vector<short>)", hash);
    }

    private static void M815()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vu16(11), In.Vu16(18)));
        Check.Result(815, "Sve.CompareLessThanOrEqual(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M816()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vi32(11), In.Vi32(18)));
        Check.Result(816, "Sve.CompareLessThanOrEqual(Vector<int>, Vector<int>)", hash);
    }

    private static void M817()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vu32(11), In.Vu32(18)));
        Check.Result(817, "Sve.CompareLessThanOrEqual(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M818()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vi64(11), In.Vi64(18)));
        Check.Result(818, "Sve.CompareLessThanOrEqual(Vector<long>, Vector<long>)", hash);
    }

    private static void M819()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vu64(11), In.Vu64(18)));
        Check.Result(819, "Sve.CompareLessThanOrEqual(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M820()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vf32(11), In.Vf32(18)));
        Check.Result(820, "Sve.CompareLessThanOrEqual(Vector<float>, Vector<float>)", hash);
    }

    private static void M821()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vf64(11), In.Vf64(18)));
        Check.Result(821, "Sve.CompareLessThanOrEqual(Vector<double>, Vector<double>)", hash);
    }

    private static void M822()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vi8(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vi8(11), In.Vi64(18)));
        Check.Result(822, "Sve.CompareLessThanOrEqual(Vector<sbyte>, Vector<long>)", hash);
    }

    private static void M823()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vu8(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vu8(11), In.Vu64(18)));
        Check.Result(823, "Sve.CompareLessThanOrEqual(Vector<byte>, Vector<ulong>)", hash);
    }

    private static void M824()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vi16(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vi16(11), In.Vi64(18)));
        Check.Result(824, "Sve.CompareLessThanOrEqual(Vector<short>, Vector<long>)", hash);
    }

    private static void M825()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vu16(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vu16(11), In.Vu64(18)));
        Check.Result(825, "Sve.CompareLessThanOrEqual(Vector<ushort>, Vector<ulong>)", hash);
    }

    private static void M826()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vi32(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vi32(11), In.Vi64(18)));
        Check.Result(826, "Sve.CompareLessThanOrEqual(Vector<int>, Vector<long>)", hash);
    }

    private static void M827()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vu32(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.CompareLessThanOrEqual(In.Vu32(11), In.Vu64(18)));
        Check.Result(827, "Sve.CompareLessThanOrEqual(Vector<uint>, Vector<ulong>)", hash);
    }

    private static void M828()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareNotEqualTo(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve.CompareNotEqualTo(In.Vi8(11), In.Vi8(18)));
        Check.Result(828, "Sve.CompareNotEqualTo(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M829()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareNotEqualTo(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve.CompareNotEqualTo(In.Vu8(11), In.Vu8(18)));
        Check.Result(829, "Sve.CompareNotEqualTo(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M830()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareNotEqualTo(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve.CompareNotEqualTo(In.Vi16(11), In.Vi16(18)));
        Check.Result(830, "Sve.CompareNotEqualTo(Vector<short>, Vector<short>)", hash);
    }

    private static void M831()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareNotEqualTo(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve.CompareNotEqualTo(In.Vu16(11), In.Vu16(18)));
        Check.Result(831, "Sve.CompareNotEqualTo(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M832()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareNotEqualTo(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.CompareNotEqualTo(In.Vi32(11), In.Vi32(18)));
        Check.Result(832, "Sve.CompareNotEqualTo(Vector<int>, Vector<int>)", hash);
    }

    private static void M833()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareNotEqualTo(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.CompareNotEqualTo(In.Vu32(11), In.Vu32(18)));
        Check.Result(833, "Sve.CompareNotEqualTo(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M834()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareNotEqualTo(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.CompareNotEqualTo(In.Vi64(11), In.Vi64(18)));
        Check.Result(834, "Sve.CompareNotEqualTo(Vector<long>, Vector<long>)", hash);
    }

    private static void M835()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareNotEqualTo(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.CompareNotEqualTo(In.Vu64(11), In.Vu64(18)));
        Check.Result(835, "Sve.CompareNotEqualTo(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M836()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareNotEqualTo(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.CompareNotEqualTo(In.Vf32(11), In.Vf32(18)));
        Check.Result(836, "Sve.CompareNotEqualTo(Vector<float>, Vector<float>)", hash);
    }

    private static void M837()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareNotEqualTo(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.CompareNotEqualTo(In.Vf64(11), In.Vf64(18)));
        Check.Result(837, "Sve.CompareNotEqualTo(Vector<double>, Vector<double>)", hash);
    }

    private static void M838()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareNotEqualTo(In.Vi8(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.CompareNotEqualTo(In.Vi8(11), In.Vi64(18)));
        Check.Result(838, "Sve.CompareNotEqualTo(Vector<sbyte>, Vector<long>)", hash);
    }

    private static void M839()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareNotEqualTo(In.Vi16(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.CompareNotEqualTo(In.Vi16(11), In.Vi64(18)));
        Check.Result(839, "Sve.CompareNotEqualTo(Vector<short>, Vector<long>)", hash);
    }

    private static void M840()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareNotEqualTo(In.Vi32(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.CompareNotEqualTo(In.Vi32(11), In.Vi64(18)));
        Check.Result(840, "Sve.CompareNotEqualTo(Vector<int>, Vector<long>)", hash);
    }

    private static void M841()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareUnordered(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.CompareUnordered(In.Vf32(11), In.Vf32(18)));
        Check.Result(841, "Sve.CompareUnordered(Vector<float>, Vector<float>)", hash);
    }

    private static void M842()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CompareUnordered(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.CompareUnordered(In.Vf64(11), In.Vf64(18)));
        Check.Result(842, "Sve.CompareUnordered(Vector<double>, Vector<double>)", hash);
    }

    private static void M843()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Count8BitElements(SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.Count8BitElements(SveMaskPattern.VectorCount2));
        Check.Result(843, "Sve.Count8BitElements(SveMaskPattern)", hash);
    }

    private static void M844()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Count16BitElements(SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.Count16BitElements(SveMaskPattern.VectorCount2));
        Check.Result(844, "Sve.Count16BitElements(SveMaskPattern)", hash);
    }

    private static void M845()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Count32BitElements(SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.Count32BitElements(SveMaskPattern.VectorCount2));
        Check.Result(845, "Sve.Count32BitElements(SveMaskPattern)", hash);
    }

    private static void M846()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Count64BitElements(SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.Count64BitElements(SveMaskPattern.VectorCount2));
        Check.Result(846, "Sve.Count64BitElements(SveMaskPattern)", hash);
    }

    private static void M847()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateFalseMaskSByte());
        hash = Hash.Add(hash, Sve.CreateFalseMaskSByte());
        Check.Result(847, "Sve.CreateFalseMaskSByte()", hash);
    }

    private static void M848()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateFalseMaskByte());
        hash = Hash.Add(hash, Sve.CreateFalseMaskByte());
        Check.Result(848, "Sve.CreateFalseMaskByte()", hash);
    }

    private static void M849()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateFalseMaskInt16());
        hash = Hash.Add(hash, Sve.CreateFalseMaskInt16());
        Check.Result(849, "Sve.CreateFalseMaskInt16()", hash);
    }

    private static void M850()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateFalseMaskUInt16());
        hash = Hash.Add(hash, Sve.CreateFalseMaskUInt16());
        Check.Result(850, "Sve.CreateFalseMaskUInt16()", hash);
    }

    private static void M851()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateFalseMaskInt32());
        hash = Hash.Add(hash, Sve.CreateFalseMaskInt32());
        Check.Result(851, "Sve.CreateFalseMaskInt32()", hash);
    }

    private static void M852()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateFalseMaskUInt32());
        hash = Hash.Add(hash, Sve.CreateFalseMaskUInt32());
        Check.Result(852, "Sve.CreateFalseMaskUInt32()", hash);
    }

    private static void M853()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateFalseMaskInt64());
        hash = Hash.Add(hash, Sve.CreateFalseMaskInt64());
        Check.Result(853, "Sve.CreateFalseMaskInt64()", hash);
    }

    private static void M854()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateFalseMaskUInt64());
        hash = Hash.Add(hash, Sve.CreateFalseMaskUInt64());
        Check.Result(854, "Sve.CreateFalseMaskUInt64()", hash);
    }

    private static void M855()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateFalseMaskSingle());
        hash = Hash.Add(hash, Sve.CreateFalseMaskSingle());
        Check.Result(855, "Sve.CreateFalseMaskSingle()", hash);
    }

    private static void M856()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateFalseMaskDouble());
        hash = Hash.Add(hash, Sve.CreateFalseMaskDouble());
        Check.Result(856, "Sve.CreateFalseMaskDouble()", hash);
    }

    private static void M857()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateTrueMaskSByte(SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.CreateTrueMaskSByte(SveMaskPattern.VectorCount2));
        Check.Result(857, "Sve.CreateTrueMaskSByte(SveMaskPattern)", hash);
    }

    private static void M858()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateTrueMaskByte(SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.CreateTrueMaskByte(SveMaskPattern.VectorCount2));
        Check.Result(858, "Sve.CreateTrueMaskByte(SveMaskPattern)", hash);
    }

    private static void M859()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateTrueMaskInt16(SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.CreateTrueMaskInt16(SveMaskPattern.VectorCount2));
        Check.Result(859, "Sve.CreateTrueMaskInt16(SveMaskPattern)", hash);
    }

    private static void M860()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateTrueMaskUInt16(SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.CreateTrueMaskUInt16(SveMaskPattern.VectorCount2));
        Check.Result(860, "Sve.CreateTrueMaskUInt16(SveMaskPattern)", hash);
    }

    private static void M861()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateTrueMaskInt32(SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.CreateTrueMaskInt32(SveMaskPattern.VectorCount2));
        Check.Result(861, "Sve.CreateTrueMaskInt32(SveMaskPattern)", hash);
    }

    private static void M862()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateTrueMaskUInt32(SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.CreateTrueMaskUInt32(SveMaskPattern.VectorCount2));
        Check.Result(862, "Sve.CreateTrueMaskUInt32(SveMaskPattern)", hash);
    }

    private static void M863()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateTrueMaskInt64(SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.CreateTrueMaskInt64(SveMaskPattern.VectorCount2));
        Check.Result(863, "Sve.CreateTrueMaskInt64(SveMaskPattern)", hash);
    }

    private static void M864()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateTrueMaskUInt64(SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.CreateTrueMaskUInt64(SveMaskPattern.VectorCount2));
        Check.Result(864, "Sve.CreateTrueMaskUInt64(SveMaskPattern)", hash);
    }

    private static void M865()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateTrueMaskSingle(SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.CreateTrueMaskSingle(SveMaskPattern.VectorCount2));
        Check.Result(865, "Sve.CreateTrueMaskSingle(SveMaskPattern)", hash);
    }

    private static void M866()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateTrueMaskDouble(SveMaskPattern.All));
        hash = Hash.Add(hash, Sve.CreateTrueMaskDouble(SveMaskPattern.VectorCount2));
        Check.Result(866, "Sve.CreateTrueMaskDouble(SveMaskPattern)", hash);
    }

    private static void M867()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskSByte(3, 9));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskSByte(12, 5));
        Check.Result(867, "Sve.CreateWhileLessThanMaskSByte(int, int)", hash);
    }

    private static void M868()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskSByte(3U, 9U));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskSByte(12U, 5U));
        Check.Result(868, "Sve.CreateWhileLessThanMaskSByte(uint, uint)", hash);
    }

    private static void M869()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskSByte(3L, 9L));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskSByte(12L, 5L));
        Check.Result(869, "Sve.CreateWhileLessThanMaskSByte(long, long)", hash);
    }

    private static void M870()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskSByte(3UL, 9UL));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskSByte(12UL, 5UL));
        Check.Result(870, "Sve.CreateWhileLessThanMaskSByte(ulong, ulong)", hash);
    }

    private static void M871()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskByte(3, 9));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskByte(12, 5));
        Check.Result(871, "Sve.CreateWhileLessThanMaskByte(int, int)", hash);
    }

    private static void M872()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskByte(3U, 9U));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskByte(12U, 5U));
        Check.Result(872, "Sve.CreateWhileLessThanMaskByte(uint, uint)", hash);
    }

    private static void M873()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskByte(3L, 9L));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskByte(12L, 5L));
        Check.Result(873, "Sve.CreateWhileLessThanMaskByte(long, long)", hash);
    }

    private static void M874()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskByte(3UL, 9UL));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskByte(12UL, 5UL));
        Check.Result(874, "Sve.CreateWhileLessThanMaskByte(ulong, ulong)", hash);
    }

    private static void M875()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskInt16(3, 9));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskInt16(12, 5));
        Check.Result(875, "Sve.CreateWhileLessThanMaskInt16(int, int)", hash);
    }

    private static void M876()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskInt16(3U, 9U));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskInt16(12U, 5U));
        Check.Result(876, "Sve.CreateWhileLessThanMaskInt16(uint, uint)", hash);
    }

    private static void M877()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskInt16(3L, 9L));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskInt16(12L, 5L));
        Check.Result(877, "Sve.CreateWhileLessThanMaskInt16(long, long)", hash);
    }

    private static void M878()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskInt16(3UL, 9UL));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskInt16(12UL, 5UL));
        Check.Result(878, "Sve.CreateWhileLessThanMaskInt16(ulong, ulong)", hash);
    }

    private static void M879()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskUInt16(3, 9));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskUInt16(12, 5));
        Check.Result(879, "Sve.CreateWhileLessThanMaskUInt16(int, int)", hash);
    }

    private static void M880()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskUInt16(3U, 9U));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskUInt16(12U, 5U));
        Check.Result(880, "Sve.CreateWhileLessThanMaskUInt16(uint, uint)", hash);
    }

    private static void M881()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskUInt16(3L, 9L));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskUInt16(12L, 5L));
        Check.Result(881, "Sve.CreateWhileLessThanMaskUInt16(long, long)", hash);
    }

    private static void M882()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskUInt16(3UL, 9UL));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskUInt16(12UL, 5UL));
        Check.Result(882, "Sve.CreateWhileLessThanMaskUInt16(ulong, ulong)", hash);
    }

    private static void M883()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskInt32(3, 9));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskInt32(12, 5));
        Check.Result(883, "Sve.CreateWhileLessThanMaskInt32(int, int)", hash);
    }

    private static void M884()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskInt32(3U, 9U));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskInt32(12U, 5U));
        Check.Result(884, "Sve.CreateWhileLessThanMaskInt32(uint, uint)", hash);
    }

    private static void M885()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskInt32(3L, 9L));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskInt32(12L, 5L));
        Check.Result(885, "Sve.CreateWhileLessThanMaskInt32(long, long)", hash);
    }

    private static void M886()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskInt32(3UL, 9UL));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskInt32(12UL, 5UL));
        Check.Result(886, "Sve.CreateWhileLessThanMaskInt32(ulong, ulong)", hash);
    }

    private static void M887()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskUInt32(3, 9));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskUInt32(12, 5));
        Check.Result(887, "Sve.CreateWhileLessThanMaskUInt32(int, int)", hash);
    }

    private static void M888()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskUInt32(3U, 9U));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskUInt32(12U, 5U));
        Check.Result(888, "Sve.CreateWhileLessThanMaskUInt32(uint, uint)", hash);
    }

    private static void M889()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskUInt32(3L, 9L));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskUInt32(12L, 5L));
        Check.Result(889, "Sve.CreateWhileLessThanMaskUInt32(long, long)", hash);
    }

    private static void M890()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskUInt32(3UL, 9UL));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskUInt32(12UL, 5UL));
        Check.Result(890, "Sve.CreateWhileLessThanMaskUInt32(ulong, ulong)", hash);
    }

    private static void M891()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskInt64(3, 9));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskInt64(12, 5));
        Check.Result(891, "Sve.CreateWhileLessThanMaskInt64(int, int)", hash);
    }

    private static void M892()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskInt64(3U, 9U));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskInt64(12U, 5U));
        Check.Result(892, "Sve.CreateWhileLessThanMaskInt64(uint, uint)", hash);
    }

    private static void M893()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskInt64(3L, 9L));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskInt64(12L, 5L));
        Check.Result(893, "Sve.CreateWhileLessThanMaskInt64(long, long)", hash);
    }

    private static void M894()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskInt64(3UL, 9UL));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskInt64(12UL, 5UL));
        Check.Result(894, "Sve.CreateWhileLessThanMaskInt64(ulong, ulong)", hash);
    }

    private static void M895()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskUInt64(3, 9));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskUInt64(12, 5));
        Check.Result(895, "Sve.CreateWhileLessThanMaskUInt64(int, int)", hash);
    }

    private static void M896()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskUInt64(3U, 9U));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskUInt64(12U, 5U));
        Check.Result(896, "Sve.CreateWhileLessThanMaskUInt64(uint, uint)", hash);
    }

    private static void M897()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskUInt64(3L, 9L));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskUInt64(12L, 5L));
        Check.Result(897, "Sve.CreateWhileLessThanMaskUInt64(long, long)", hash);
    }

    private static void M898()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskUInt64(3UL, 9UL));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskUInt64(12UL, 5UL));
        Check.Result(898, "Sve.CreateWhileLessThanMaskUInt64(ulong, ulong)", hash);
    }

    private static void M899()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskSingle(3, 9));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskSingle(12, 5));
        Check.Result(899, "Sve.CreateWhileLessThanMaskSingle(int, int)", hash);
    }

    private static void M900()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskSingle(3U, 9U));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskSingle(12U, 5U));
        Check.Result(900, "Sve.CreateWhileLessThanMaskSingle(uint, uint)", hash);
    }

    private static void M901()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskSingle(3L, 9L));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskSingle(12L, 5L));
        Check.Result(901, "Sve.CreateWhileLessThanMaskSingle(long, long)", hash);
    }

    private static void M902()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskSingle(3UL, 9UL));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskSingle(12UL, 5UL));
        Check.Result(902, "Sve.CreateWhileLessThanMaskSingle(ulong, ulong)", hash);
    }

    private static void M903()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskDouble(3, 9));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskDouble(12, 5));
        Check.Result(903, "Sve.CreateWhileLessThanMaskDouble(int, int)", hash);
    }

    private static void M904()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskDouble(3U, 9U));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskDouble(12U, 5U));
        Check.Result(904, "Sve.CreateWhileLessThanMaskDouble(uint, uint)", hash);
    }

    private static void M905()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskDouble(3L, 9L));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskDouble(12L, 5L));
        Check.Result(905, "Sve.CreateWhileLessThanMaskDouble(long, long)", hash);
    }

    private static void M906()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskDouble(3UL, 9UL));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanMaskDouble(12UL, 5UL));
        Check.Result(906, "Sve.CreateWhileLessThanMaskDouble(ulong, ulong)", hash);
    }

    private static void M907()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskSByte(3, 9));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskSByte(12, 5));
        Check.Result(907, "Sve.CreateWhileLessThanOrEqualMaskSByte(int, int)", hash);
    }

    private static void M908()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskSByte(3U, 9U));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskSByte(12U, 5U));
        Check.Result(908, "Sve.CreateWhileLessThanOrEqualMaskSByte(uint, uint)", hash);
    }

    private static void M909()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskSByte(3L, 9L));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskSByte(12L, 5L));
        Check.Result(909, "Sve.CreateWhileLessThanOrEqualMaskSByte(long, long)", hash);
    }

    private static void M910()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskSByte(3UL, 9UL));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskSByte(12UL, 5UL));
        Check.Result(910, "Sve.CreateWhileLessThanOrEqualMaskSByte(ulong, ulong)", hash);
    }

    private static void M911()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskByte(3, 9));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskByte(12, 5));
        Check.Result(911, "Sve.CreateWhileLessThanOrEqualMaskByte(int, int)", hash);
    }

    private static void M912()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskByte(3U, 9U));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskByte(12U, 5U));
        Check.Result(912, "Sve.CreateWhileLessThanOrEqualMaskByte(uint, uint)", hash);
    }

    private static void M913()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskByte(3L, 9L));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskByte(12L, 5L));
        Check.Result(913, "Sve.CreateWhileLessThanOrEqualMaskByte(long, long)", hash);
    }

    private static void M914()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskByte(3UL, 9UL));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskByte(12UL, 5UL));
        Check.Result(914, "Sve.CreateWhileLessThanOrEqualMaskByte(ulong, ulong)", hash);
    }

    private static void M915()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskInt16(3, 9));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskInt16(12, 5));
        Check.Result(915, "Sve.CreateWhileLessThanOrEqualMaskInt16(int, int)", hash);
    }

    private static void M916()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskInt16(3U, 9U));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskInt16(12U, 5U));
        Check.Result(916, "Sve.CreateWhileLessThanOrEqualMaskInt16(uint, uint)", hash);
    }

    private static void M917()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskInt16(3L, 9L));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskInt16(12L, 5L));
        Check.Result(917, "Sve.CreateWhileLessThanOrEqualMaskInt16(long, long)", hash);
    }

    private static void M918()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskInt16(3UL, 9UL));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskInt16(12UL, 5UL));
        Check.Result(918, "Sve.CreateWhileLessThanOrEqualMaskInt16(ulong, ulong)", hash);
    }

    private static void M919()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskUInt16(3, 9));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskUInt16(12, 5));
        Check.Result(919, "Sve.CreateWhileLessThanOrEqualMaskUInt16(int, int)", hash);
    }

    private static void M920()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskUInt16(3U, 9U));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskUInt16(12U, 5U));
        Check.Result(920, "Sve.CreateWhileLessThanOrEqualMaskUInt16(uint, uint)", hash);
    }

    private static void M921()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskUInt16(3L, 9L));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskUInt16(12L, 5L));
        Check.Result(921, "Sve.CreateWhileLessThanOrEqualMaskUInt16(long, long)", hash);
    }

    private static void M922()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskUInt16(3UL, 9UL));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskUInt16(12UL, 5UL));
        Check.Result(922, "Sve.CreateWhileLessThanOrEqualMaskUInt16(ulong, ulong)", hash);
    }

    private static void M923()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskInt32(3, 9));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskInt32(12, 5));
        Check.Result(923, "Sve.CreateWhileLessThanOrEqualMaskInt32(int, int)", hash);
    }

    private static void M924()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskInt32(3U, 9U));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskInt32(12U, 5U));
        Check.Result(924, "Sve.CreateWhileLessThanOrEqualMaskInt32(uint, uint)", hash);
    }

    private static void M925()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskInt32(3L, 9L));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskInt32(12L, 5L));
        Check.Result(925, "Sve.CreateWhileLessThanOrEqualMaskInt32(long, long)", hash);
    }

    private static void M926()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskInt32(3UL, 9UL));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskInt32(12UL, 5UL));
        Check.Result(926, "Sve.CreateWhileLessThanOrEqualMaskInt32(ulong, ulong)", hash);
    }

    private static void M927()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskUInt32(3, 9));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskUInt32(12, 5));
        Check.Result(927, "Sve.CreateWhileLessThanOrEqualMaskUInt32(int, int)", hash);
    }

    private static void M928()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskUInt32(3U, 9U));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskUInt32(12U, 5U));
        Check.Result(928, "Sve.CreateWhileLessThanOrEqualMaskUInt32(uint, uint)", hash);
    }

    private static void M929()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskUInt32(3L, 9L));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskUInt32(12L, 5L));
        Check.Result(929, "Sve.CreateWhileLessThanOrEqualMaskUInt32(long, long)", hash);
    }

    private static void M930()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskUInt32(3UL, 9UL));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskUInt32(12UL, 5UL));
        Check.Result(930, "Sve.CreateWhileLessThanOrEqualMaskUInt32(ulong, ulong)", hash);
    }

    private static void M931()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskInt64(3, 9));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskInt64(12, 5));
        Check.Result(931, "Sve.CreateWhileLessThanOrEqualMaskInt64(int, int)", hash);
    }

    private static void M932()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskInt64(3U, 9U));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskInt64(12U, 5U));
        Check.Result(932, "Sve.CreateWhileLessThanOrEqualMaskInt64(uint, uint)", hash);
    }

    private static void M933()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskInt64(3L, 9L));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskInt64(12L, 5L));
        Check.Result(933, "Sve.CreateWhileLessThanOrEqualMaskInt64(long, long)", hash);
    }

    private static void M934()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskInt64(3UL, 9UL));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskInt64(12UL, 5UL));
        Check.Result(934, "Sve.CreateWhileLessThanOrEqualMaskInt64(ulong, ulong)", hash);
    }

    private static void M935()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskUInt64(3, 9));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskUInt64(12, 5));
        Check.Result(935, "Sve.CreateWhileLessThanOrEqualMaskUInt64(int, int)", hash);
    }

    private static void M936()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskUInt64(3U, 9U));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskUInt64(12U, 5U));
        Check.Result(936, "Sve.CreateWhileLessThanOrEqualMaskUInt64(uint, uint)", hash);
    }

    private static void M937()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskUInt64(3L, 9L));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskUInt64(12L, 5L));
        Check.Result(937, "Sve.CreateWhileLessThanOrEqualMaskUInt64(long, long)", hash);
    }

    private static void M938()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskUInt64(3UL, 9UL));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskUInt64(12UL, 5UL));
        Check.Result(938, "Sve.CreateWhileLessThanOrEqualMaskUInt64(ulong, ulong)", hash);
    }

    private static void M939()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskSingle(3, 9));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskSingle(12, 5));
        Check.Result(939, "Sve.CreateWhileLessThanOrEqualMaskSingle(int, int)", hash);
    }

    private static void M940()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskSingle(3U, 9U));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskSingle(12U, 5U));
        Check.Result(940, "Sve.CreateWhileLessThanOrEqualMaskSingle(uint, uint)", hash);
    }

    private static void M941()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskSingle(3L, 9L));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskSingle(12L, 5L));
        Check.Result(941, "Sve.CreateWhileLessThanOrEqualMaskSingle(long, long)", hash);
    }

    private static void M942()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskSingle(3UL, 9UL));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskSingle(12UL, 5UL));
        Check.Result(942, "Sve.CreateWhileLessThanOrEqualMaskSingle(ulong, ulong)", hash);
    }

    private static void M943()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskDouble(3, 9));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskDouble(12, 5));
        Check.Result(943, "Sve.CreateWhileLessThanOrEqualMaskDouble(int, int)", hash);
    }

    private static void M944()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskDouble(3U, 9U));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskDouble(12U, 5U));
        Check.Result(944, "Sve.CreateWhileLessThanOrEqualMaskDouble(uint, uint)", hash);
    }

    private static void M945()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskDouble(3L, 9L));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskDouble(12L, 5L));
        Check.Result(945, "Sve.CreateWhileLessThanOrEqualMaskDouble(long, long)", hash);
    }

    private static void M946()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskDouble(3UL, 9UL));
        hash = Hash.Add(hash, Sve.CreateWhileLessThanOrEqualMaskDouble(12UL, 5UL));
        Check.Result(946, "Sve.CreateWhileLessThanOrEqualMaskDouble(ulong, ulong)", hash);
    }

    private static void M947()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalSelect(In.Maski8(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve.ConditionalSelect(In.Maski8(16), In.Vi8(18), In.Vi8(25)));
        Check.Result(947, "Sve.ConditionalSelect(Vector<sbyte>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M948()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalSelect(In.Masku8(0), In.Vu8(7), In.Vu8(14)));
        hash = Hash.Add(hash, Sve.ConditionalSelect(In.Masku8(16), In.Vu8(18), In.Vu8(25)));
        Check.Result(948, "Sve.ConditionalSelect(Vector<byte>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M949()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalSelect(In.Maski16(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve.ConditionalSelect(In.Maski16(16), In.Vi16(18), In.Vi16(25)));
        Check.Result(949, "Sve.ConditionalSelect(Vector<short>, Vector<short>, Vector<short>)", hash);
    }

    private static void M950()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalSelect(In.Masku16(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve.ConditionalSelect(In.Masku16(16), In.Vu16(18), In.Vu16(25)));
        Check.Result(950, "Sve.ConditionalSelect(Vector<ushort>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M951()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalSelect(In.Maski32(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve.ConditionalSelect(In.Maski32(16), In.Vi32(18), In.Vi32(25)));
        Check.Result(951, "Sve.ConditionalSelect(Vector<int>, Vector<int>, Vector<int>)", hash);
    }

    private static void M952()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalSelect(In.Masku32(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve.ConditionalSelect(In.Masku32(16), In.Vu32(18), In.Vu32(25)));
        Check.Result(952, "Sve.ConditionalSelect(Vector<uint>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M953()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalSelect(In.Maski64(0), In.Vi64(7), In.Vi64(14)));
        hash = Hash.Add(hash, Sve.ConditionalSelect(In.Maski64(16), In.Vi64(18), In.Vi64(25)));
        Check.Result(953, "Sve.ConditionalSelect(Vector<long>, Vector<long>, Vector<long>)", hash);
    }

    private static void M954()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalSelect(In.Masku64(0), In.Vu64(7), In.Vu64(14)));
        hash = Hash.Add(hash, Sve.ConditionalSelect(In.Masku64(16), In.Vu64(18), In.Vu64(25)));
        Check.Result(954, "Sve.ConditionalSelect(Vector<ulong>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M955()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalSelect(In.Maskf32(0), In.Vf32(7), In.Vf32(14)));
        hash = Hash.Add(hash, Sve.ConditionalSelect(In.Maskf32(16), In.Vf32(18), In.Vf32(25)));
        Check.Result(955, "Sve.ConditionalSelect(Vector<float>, Vector<float>, Vector<float>)", hash);
    }

    private static void M956()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.ConditionalSelect(In.Maskf64(0), In.Vf64(7), In.Vf64(14)));
        hash = Hash.Add(hash, Sve.ConditionalSelect(In.Maskf64(16), In.Vf64(18), In.Vf64(25)));
        Check.Result(956, "Sve.ConditionalSelect(Vector<double>, Vector<double>, Vector<double>)", hash);
    }

    private static void M957()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Compact(In.Maski32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve.Compact(In.Maski32(16), In.Vi32(18)));
        Check.Result(957, "Sve.Compact(Vector<int>, Vector<int>)", hash);
    }

    private static void M958()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Compact(In.Masku32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve.Compact(In.Masku32(16), In.Vu32(18)));
        Check.Result(958, "Sve.Compact(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M959()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Compact(In.Maski64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve.Compact(In.Maski64(16), In.Vi64(18)));
        Check.Result(959, "Sve.Compact(Vector<long>, Vector<long>)", hash);
    }

    private static void M960()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Compact(In.Masku64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve.Compact(In.Masku64(16), In.Vu64(18)));
        Check.Result(960, "Sve.Compact(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M961()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Compact(In.Maskf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.Compact(In.Maskf32(16), In.Vf32(18)));
        Check.Result(961, "Sve.Compact(Vector<float>, Vector<float>)", hash);
    }

    private static void M962()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.Compact(In.Maskf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.Compact(In.Maskf64(16), In.Vf64(18)));
        Check.Result(962, "Sve.Compact(Vector<double>, Vector<double>)", hash);
    }

    private static void M963()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.GetActiveElementCount(In.Maski8(0), In.Maski8(5)));
        hash = Hash.Add(hash, Sve.GetActiveElementCount(In.Maski8(16), In.Maski8(21)));
        Check.Result(963, "Sve.GetActiveElementCount(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M964()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.GetActiveElementCount(In.Masku8(0), In.Masku8(5)));
        hash = Hash.Add(hash, Sve.GetActiveElementCount(In.Masku8(16), In.Masku8(21)));
        Check.Result(964, "Sve.GetActiveElementCount(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M965()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.GetActiveElementCount(In.Maski16(0), In.Maski16(5)));
        hash = Hash.Add(hash, Sve.GetActiveElementCount(In.Maski16(16), In.Maski16(21)));
        Check.Result(965, "Sve.GetActiveElementCount(Vector<short>, Vector<short>)", hash);
    }

    private static void M966()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.GetActiveElementCount(In.Masku16(0), In.Masku16(5)));
        hash = Hash.Add(hash, Sve.GetActiveElementCount(In.Masku16(16), In.Masku16(21)));
        Check.Result(966, "Sve.GetActiveElementCount(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M967()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.GetActiveElementCount(In.Maski32(0), In.Maski32(5)));
        hash = Hash.Add(hash, Sve.GetActiveElementCount(In.Maski32(16), In.Maski32(21)));
        Check.Result(967, "Sve.GetActiveElementCount(Vector<int>, Vector<int>)", hash);
    }

    private static void M968()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.GetActiveElementCount(In.Masku32(0), In.Masku32(5)));
        hash = Hash.Add(hash, Sve.GetActiveElementCount(In.Masku32(16), In.Masku32(21)));
        Check.Result(968, "Sve.GetActiveElementCount(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M969()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.GetActiveElementCount(In.Maski64(0), In.Maski64(5)));
        hash = Hash.Add(hash, Sve.GetActiveElementCount(In.Maski64(16), In.Maski64(21)));
        Check.Result(969, "Sve.GetActiveElementCount(Vector<long>, Vector<long>)", hash);
    }

    private static void M970()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.GetActiveElementCount(In.Masku64(0), In.Masku64(5)));
        hash = Hash.Add(hash, Sve.GetActiveElementCount(In.Masku64(16), In.Masku64(21)));
        Check.Result(970, "Sve.GetActiveElementCount(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M971()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.GetActiveElementCount(In.Maskf32(0), In.Maskf32(5)));
        hash = Hash.Add(hash, Sve.GetActiveElementCount(In.Maskf32(16), In.Maskf32(21)));
        Check.Result(971, "Sve.GetActiveElementCount(Vector<float>, Vector<float>)", hash);
    }

    private static void M972()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.GetActiveElementCount(In.Maskf64(0), In.Maskf64(5)));
        hash = Hash.Add(hash, Sve.GetActiveElementCount(In.Maskf64(16), In.Maskf64(21)));
        Check.Result(972, "Sve.GetActiveElementCount(Vector<double>, Vector<double>)", hash);
    }

    private static void M973()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Maski8(0), In.Maski8(5)));
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Maski8(16), In.Maski8(21)));
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Maski8(0), In.Maski8(5)));
        Check.Result(973, "Sve.TestAnyTrue(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M974()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Masku8(0), In.Masku8(5)));
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Masku8(16), In.Masku8(21)));
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Masku8(0), In.Masku8(5)));
        Check.Result(974, "Sve.TestAnyTrue(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M975()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Maski16(0), In.Maski16(5)));
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Maski16(16), In.Maski16(21)));
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Maski16(0), In.Maski16(5)));
        Check.Result(975, "Sve.TestAnyTrue(Vector<short>, Vector<short>)", hash);
    }

    private static void M976()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Masku16(0), In.Masku16(5)));
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Masku16(16), In.Masku16(21)));
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Masku16(0), In.Masku16(5)));
        Check.Result(976, "Sve.TestAnyTrue(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M977()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Maski32(0), In.Maski32(5)));
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Maski32(16), In.Maski32(21)));
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Maski32(0), In.Maski32(5)));
        Check.Result(977, "Sve.TestAnyTrue(Vector<int>, Vector<int>)", hash);
    }

    private static void M978()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Masku32(0), In.Masku32(5)));
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Masku32(16), In.Masku32(21)));
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Masku32(0), In.Masku32(5)));
        Check.Result(978, "Sve.TestAnyTrue(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M979()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Maski64(0), In.Maski64(5)));
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Maski64(16), In.Maski64(21)));
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Maski64(0), In.Maski64(5)));
        Check.Result(979, "Sve.TestAnyTrue(Vector<long>, Vector<long>)", hash);
    }

    private static void M980()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Masku64(0), In.Masku64(5)));
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Masku64(16), In.Masku64(21)));
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Masku64(0), In.Masku64(5)));
        Check.Result(980, "Sve.TestAnyTrue(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M981()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Maskf32(0), In.Maskf32(5)));
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Maskf32(16), In.Maskf32(21)));
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Maskf32(0), In.Maskf32(5)));
        Check.Result(981, "Sve.TestAnyTrue(Vector<float>, Vector<float>)", hash);
    }

    private static void M982()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Maskf64(0), In.Maskf64(5)));
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Maskf64(16), In.Maskf64(21)));
        hash = Hash.Add(hash, Sve.TestAnyTrue(In.Maskf64(0), In.Maskf64(5)));
        Check.Result(982, "Sve.TestAnyTrue(Vector<double>, Vector<double>)", hash);
    }

    private static void M983()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Maski8(0), In.Maski8(5)));
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Maski8(16), In.Maski8(21)));
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Maski8(0), In.Maski8(5)));
        Check.Result(983, "Sve.TestFirstTrue(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M984()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Masku8(0), In.Masku8(5)));
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Masku8(16), In.Masku8(21)));
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Masku8(0), In.Masku8(5)));
        Check.Result(984, "Sve.TestFirstTrue(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M985()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Maski16(0), In.Maski16(5)));
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Maski16(16), In.Maski16(21)));
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Maski16(0), In.Maski16(5)));
        Check.Result(985, "Sve.TestFirstTrue(Vector<short>, Vector<short>)", hash);
    }

    private static void M986()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Masku16(0), In.Masku16(5)));
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Masku16(16), In.Masku16(21)));
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Masku16(0), In.Masku16(5)));
        Check.Result(986, "Sve.TestFirstTrue(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M987()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Maski32(0), In.Maski32(5)));
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Maski32(16), In.Maski32(21)));
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Maski32(0), In.Maski32(5)));
        Check.Result(987, "Sve.TestFirstTrue(Vector<int>, Vector<int>)", hash);
    }

    private static void M988()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Masku32(0), In.Masku32(5)));
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Masku32(16), In.Masku32(21)));
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Masku32(0), In.Masku32(5)));
        Check.Result(988, "Sve.TestFirstTrue(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M989()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Maski64(0), In.Maski64(5)));
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Maski64(16), In.Maski64(21)));
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Maski64(0), In.Maski64(5)));
        Check.Result(989, "Sve.TestFirstTrue(Vector<long>, Vector<long>)", hash);
    }

    private static void M990()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Masku64(0), In.Masku64(5)));
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Masku64(16), In.Masku64(21)));
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Masku64(0), In.Masku64(5)));
        Check.Result(990, "Sve.TestFirstTrue(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M991()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Maskf32(0), In.Maskf32(5)));
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Maskf32(16), In.Maskf32(21)));
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Maskf32(0), In.Maskf32(5)));
        Check.Result(991, "Sve.TestFirstTrue(Vector<float>, Vector<float>)", hash);
    }

    private static void M992()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Maskf64(0), In.Maskf64(5)));
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Maskf64(16), In.Maskf64(21)));
        hash = Hash.Add(hash, Sve.TestFirstTrue(In.Maskf64(0), In.Maskf64(5)));
        Check.Result(992, "Sve.TestFirstTrue(Vector<double>, Vector<double>)", hash);
    }

    private static void M993()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Maski8(0), In.Maski8(5)));
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Maski8(16), In.Maski8(21)));
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Maski8(0), In.Maski8(5)));
        Check.Result(993, "Sve.TestLastTrue(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M994()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Masku8(0), In.Masku8(5)));
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Masku8(16), In.Masku8(21)));
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Masku8(0), In.Masku8(5)));
        Check.Result(994, "Sve.TestLastTrue(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M995()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Maski16(0), In.Maski16(5)));
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Maski16(16), In.Maski16(21)));
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Maski16(0), In.Maski16(5)));
        Check.Result(995, "Sve.TestLastTrue(Vector<short>, Vector<short>)", hash);
    }

    private static void M996()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Masku16(0), In.Masku16(5)));
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Masku16(16), In.Masku16(21)));
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Masku16(0), In.Masku16(5)));
        Check.Result(996, "Sve.TestLastTrue(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M997()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Maski32(0), In.Maski32(5)));
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Maski32(16), In.Maski32(21)));
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Maski32(0), In.Maski32(5)));
        Check.Result(997, "Sve.TestLastTrue(Vector<int>, Vector<int>)", hash);
    }

    private static void M998()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Masku32(0), In.Masku32(5)));
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Masku32(16), In.Masku32(21)));
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Masku32(0), In.Masku32(5)));
        Check.Result(998, "Sve.TestLastTrue(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M999()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Maski64(0), In.Maski64(5)));
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Maski64(16), In.Maski64(21)));
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Maski64(0), In.Maski64(5)));
        Check.Result(999, "Sve.TestLastTrue(Vector<long>, Vector<long>)", hash);
    }

    private static void M1000()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Masku64(0), In.Masku64(5)));
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Masku64(16), In.Masku64(21)));
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Masku64(0), In.Masku64(5)));
        Check.Result(1000, "Sve.TestLastTrue(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1001()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Maskf32(0), In.Maskf32(5)));
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Maskf32(16), In.Maskf32(21)));
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Maskf32(0), In.Maskf32(5)));
        Check.Result(1001, "Sve.TestLastTrue(Vector<float>, Vector<float>)", hash);
    }

    private static void M1002()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Maskf64(0), In.Maskf64(5)));
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Maskf64(16), In.Maskf64(21)));
        hash = Hash.Add(hash, Sve.TestLastTrue(In.Maskf64(0), In.Maskf64(5)));
        Check.Result(1002, "Sve.TestLastTrue(Vector<double>, Vector<double>)", hash);
    }

    private static void M1003()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AddAcross(In.Vi8(0)));
        hash = Hash.Add(hash, Sve.AddAcross(In.Vi8(11)));
        Check.Result(1003, "Sve.AddAcross(Vector<sbyte>)", hash);
    }

    private static void M1004()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AddAcross(In.Vu8(0)));
        hash = Hash.Add(hash, Sve.AddAcross(In.Vu8(11)));
        Check.Result(1004, "Sve.AddAcross(Vector<byte>)", hash);
    }

    private static void M1005()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AddAcross(In.Vi16(0)));
        hash = Hash.Add(hash, Sve.AddAcross(In.Vi16(11)));
        Check.Result(1005, "Sve.AddAcross(Vector<short>)", hash);
    }

    private static void M1006()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AddAcross(In.Vu16(0)));
        hash = Hash.Add(hash, Sve.AddAcross(In.Vu16(11)));
        Check.Result(1006, "Sve.AddAcross(Vector<ushort>)", hash);
    }

    private static void M1007()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AddAcross(In.Vi32(0)));
        hash = Hash.Add(hash, Sve.AddAcross(In.Vi32(11)));
        Check.Result(1007, "Sve.AddAcross(Vector<int>)", hash);
    }

    private static void M1008()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AddAcross(In.Vu32(0)));
        hash = Hash.Add(hash, Sve.AddAcross(In.Vu32(11)));
        Check.Result(1008, "Sve.AddAcross(Vector<uint>)", hash);
    }

    private static void M1009()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AddAcross(In.Vi64(0)));
        hash = Hash.Add(hash, Sve.AddAcross(In.Vi64(11)));
        Check.Result(1009, "Sve.AddAcross(Vector<long>)", hash);
    }

    private static void M1010()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AddAcross(In.Vu64(0)));
        hash = Hash.Add(hash, Sve.AddAcross(In.Vu64(11)));
        Check.Result(1010, "Sve.AddAcross(Vector<ulong>)", hash);
    }

    private static void M1011()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AddAcross(In.Vf32(0)));
        hash = Hash.Add(hash, Sve.AddAcross(In.Vf32(11)));
        Check.Result(1011, "Sve.AddAcross(Vector<float>)", hash);
    }

    private static void M1012()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AddAcross(In.Vf64(0)));
        hash = Hash.Add(hash, Sve.AddAcross(In.Vf64(11)));
        Check.Result(1012, "Sve.AddAcross(Vector<double>)", hash);
    }

    private static void M1013()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AddSequentialAcross(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve.AddSequentialAcross(In.Vf32(11), In.Vf32(18)));
        Check.Result(1013, "Sve.AddSequentialAcross(Vector<float>, Vector<float>)", hash);
    }

    private static void M1014()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AddSequentialAcross(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve.AddSequentialAcross(In.Vf64(11), In.Vf64(18)));
        Check.Result(1014, "Sve.AddSequentialAcross(Vector<double>, Vector<double>)", hash);
    }

    private static void M1015()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AndAcross(In.Vi8(0)));
        hash = Hash.Add(hash, Sve.AndAcross(In.Vi8(11)));
        Check.Result(1015, "Sve.AndAcross(Vector<sbyte>)", hash);
    }

    private static void M1016()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AndAcross(In.Vu8(0)));
        hash = Hash.Add(hash, Sve.AndAcross(In.Vu8(11)));
        Check.Result(1016, "Sve.AndAcross(Vector<byte>)", hash);
    }

    private static void M1017()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AndAcross(In.Vi16(0)));
        hash = Hash.Add(hash, Sve.AndAcross(In.Vi16(11)));
        Check.Result(1017, "Sve.AndAcross(Vector<short>)", hash);
    }

    private static void M1018()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AndAcross(In.Vu16(0)));
        hash = Hash.Add(hash, Sve.AndAcross(In.Vu16(11)));
        Check.Result(1018, "Sve.AndAcross(Vector<ushort>)", hash);
    }

    private static void M1019()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AndAcross(In.Vi32(0)));
        hash = Hash.Add(hash, Sve.AndAcross(In.Vi32(11)));
        Check.Result(1019, "Sve.AndAcross(Vector<int>)", hash);
    }

    private static void M1020()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AndAcross(In.Vu32(0)));
        hash = Hash.Add(hash, Sve.AndAcross(In.Vu32(11)));
        Check.Result(1020, "Sve.AndAcross(Vector<uint>)", hash);
    }

    private static void M1021()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AndAcross(In.Vi64(0)));
        hash = Hash.Add(hash, Sve.AndAcross(In.Vi64(11)));
        Check.Result(1021, "Sve.AndAcross(Vector<long>)", hash);
    }

    private static void M1022()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.AndAcross(In.Vu64(0)));
        hash = Hash.Add(hash, Sve.AndAcross(In.Vu64(11)));
        Check.Result(1022, "Sve.AndAcross(Vector<ulong>)", hash);
    }

    private static void M1023()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MaxAcross(In.Vi8(0)));
        hash = Hash.Add(hash, Sve.MaxAcross(In.Vi8(11)));
        Check.Result(1023, "Sve.MaxAcross(Vector<sbyte>)", hash);
    }

    private static void M1024()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MaxAcross(In.Vu8(0)));
        hash = Hash.Add(hash, Sve.MaxAcross(In.Vu8(11)));
        Check.Result(1024, "Sve.MaxAcross(Vector<byte>)", hash);
    }

    private static void M1025()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MaxAcross(In.Vi16(0)));
        hash = Hash.Add(hash, Sve.MaxAcross(In.Vi16(11)));
        Check.Result(1025, "Sve.MaxAcross(Vector<short>)", hash);
    }

    private static void M1026()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MaxAcross(In.Vu16(0)));
        hash = Hash.Add(hash, Sve.MaxAcross(In.Vu16(11)));
        Check.Result(1026, "Sve.MaxAcross(Vector<ushort>)", hash);
    }

    private static void M1027()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MaxAcross(In.Vi32(0)));
        hash = Hash.Add(hash, Sve.MaxAcross(In.Vi32(11)));
        Check.Result(1027, "Sve.MaxAcross(Vector<int>)", hash);
    }

    private static void M1028()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MaxAcross(In.Vu32(0)));
        hash = Hash.Add(hash, Sve.MaxAcross(In.Vu32(11)));
        Check.Result(1028, "Sve.MaxAcross(Vector<uint>)", hash);
    }

    private static void M1029()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MaxAcross(In.Vi64(0)));
        hash = Hash.Add(hash, Sve.MaxAcross(In.Vi64(11)));
        Check.Result(1029, "Sve.MaxAcross(Vector<long>)", hash);
    }

    private static void M1030()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MaxAcross(In.Vu64(0)));
        hash = Hash.Add(hash, Sve.MaxAcross(In.Vu64(11)));
        Check.Result(1030, "Sve.MaxAcross(Vector<ulong>)", hash);
    }

    private static void M1031()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MaxAcross(In.Vf32(0)));
        hash = Hash.Add(hash, Sve.MaxAcross(In.Vf32(11)));
        Check.Result(1031, "Sve.MaxAcross(Vector<float>)", hash);
    }

    private static void M1032()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MaxAcross(In.Vf64(0)));
        hash = Hash.Add(hash, Sve.MaxAcross(In.Vf64(11)));
        Check.Result(1032, "Sve.MaxAcross(Vector<double>)", hash);
    }

    private static void M1033()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MaxNumberAcross(In.Vf32(0)));
        hash = Hash.Add(hash, Sve.MaxNumberAcross(In.Vf32(11)));
        Check.Result(1033, "Sve.MaxNumberAcross(Vector<float>)", hash);
    }

    private static void M1034()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MaxNumberAcross(In.Vf64(0)));
        hash = Hash.Add(hash, Sve.MaxNumberAcross(In.Vf64(11)));
        Check.Result(1034, "Sve.MaxNumberAcross(Vector<double>)", hash);
    }

    private static void M1035()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MinAcross(In.Vi8(0)));
        hash = Hash.Add(hash, Sve.MinAcross(In.Vi8(11)));
        Check.Result(1035, "Sve.MinAcross(Vector<sbyte>)", hash);
    }

    private static void M1036()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MinAcross(In.Vu8(0)));
        hash = Hash.Add(hash, Sve.MinAcross(In.Vu8(11)));
        Check.Result(1036, "Sve.MinAcross(Vector<byte>)", hash);
    }

    private static void M1037()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MinAcross(In.Vi16(0)));
        hash = Hash.Add(hash, Sve.MinAcross(In.Vi16(11)));
        Check.Result(1037, "Sve.MinAcross(Vector<short>)", hash);
    }

    private static void M1038()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MinAcross(In.Vu16(0)));
        hash = Hash.Add(hash, Sve.MinAcross(In.Vu16(11)));
        Check.Result(1038, "Sve.MinAcross(Vector<ushort>)", hash);
    }

    private static void M1039()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MinAcross(In.Vi32(0)));
        hash = Hash.Add(hash, Sve.MinAcross(In.Vi32(11)));
        Check.Result(1039, "Sve.MinAcross(Vector<int>)", hash);
    }

    private static void M1040()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MinAcross(In.Vu32(0)));
        hash = Hash.Add(hash, Sve.MinAcross(In.Vu32(11)));
        Check.Result(1040, "Sve.MinAcross(Vector<uint>)", hash);
    }

    private static void M1041()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MinAcross(In.Vi64(0)));
        hash = Hash.Add(hash, Sve.MinAcross(In.Vi64(11)));
        Check.Result(1041, "Sve.MinAcross(Vector<long>)", hash);
    }

    private static void M1042()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MinAcross(In.Vu64(0)));
        hash = Hash.Add(hash, Sve.MinAcross(In.Vu64(11)));
        Check.Result(1042, "Sve.MinAcross(Vector<ulong>)", hash);
    }

    private static void M1043()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MinAcross(In.Vf32(0)));
        hash = Hash.Add(hash, Sve.MinAcross(In.Vf32(11)));
        Check.Result(1043, "Sve.MinAcross(Vector<float>)", hash);
    }

    private static void M1044()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MinAcross(In.Vf64(0)));
        hash = Hash.Add(hash, Sve.MinAcross(In.Vf64(11)));
        Check.Result(1044, "Sve.MinAcross(Vector<double>)", hash);
    }

    private static void M1045()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MinNumberAcross(In.Vf32(0)));
        hash = Hash.Add(hash, Sve.MinNumberAcross(In.Vf32(11)));
        Check.Result(1045, "Sve.MinNumberAcross(Vector<float>)", hash);
    }

    private static void M1046()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.MinNumberAcross(In.Vf64(0)));
        hash = Hash.Add(hash, Sve.MinNumberAcross(In.Vf64(11)));
        Check.Result(1046, "Sve.MinNumberAcross(Vector<double>)", hash);
    }

    private static void M1047()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.OrAcross(In.Vi8(0)));
        hash = Hash.Add(hash, Sve.OrAcross(In.Vi8(11)));
        Check.Result(1047, "Sve.OrAcross(Vector<sbyte>)", hash);
    }

    private static void M1048()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.OrAcross(In.Vu8(0)));
        hash = Hash.Add(hash, Sve.OrAcross(In.Vu8(11)));
        Check.Result(1048, "Sve.OrAcross(Vector<byte>)", hash);
    }

    private static void M1049()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.OrAcross(In.Vi16(0)));
        hash = Hash.Add(hash, Sve.OrAcross(In.Vi16(11)));
        Check.Result(1049, "Sve.OrAcross(Vector<short>)", hash);
    }

    private static void M1050()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.OrAcross(In.Vu16(0)));
        hash = Hash.Add(hash, Sve.OrAcross(In.Vu16(11)));
        Check.Result(1050, "Sve.OrAcross(Vector<ushort>)", hash);
    }

    private static void M1051()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.OrAcross(In.Vi32(0)));
        hash = Hash.Add(hash, Sve.OrAcross(In.Vi32(11)));
        Check.Result(1051, "Sve.OrAcross(Vector<int>)", hash);
    }

    private static void M1052()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.OrAcross(In.Vu32(0)));
        hash = Hash.Add(hash, Sve.OrAcross(In.Vu32(11)));
        Check.Result(1052, "Sve.OrAcross(Vector<uint>)", hash);
    }

    private static void M1053()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.OrAcross(In.Vi64(0)));
        hash = Hash.Add(hash, Sve.OrAcross(In.Vi64(11)));
        Check.Result(1053, "Sve.OrAcross(Vector<long>)", hash);
    }

    private static void M1054()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.OrAcross(In.Vu64(0)));
        hash = Hash.Add(hash, Sve.OrAcross(In.Vu64(11)));
        Check.Result(1054, "Sve.OrAcross(Vector<ulong>)", hash);
    }

    private static void M1055()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.XorAcross(In.Vi8(0)));
        hash = Hash.Add(hash, Sve.XorAcross(In.Vi8(11)));
        Check.Result(1055, "Sve.XorAcross(Vector<sbyte>)", hash);
    }

    private static void M1056()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.XorAcross(In.Vu8(0)));
        hash = Hash.Add(hash, Sve.XorAcross(In.Vu8(11)));
        Check.Result(1056, "Sve.XorAcross(Vector<byte>)", hash);
    }

    private static void M1057()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.XorAcross(In.Vi16(0)));
        hash = Hash.Add(hash, Sve.XorAcross(In.Vi16(11)));
        Check.Result(1057, "Sve.XorAcross(Vector<short>)", hash);
    }

    private static void M1058()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.XorAcross(In.Vu16(0)));
        hash = Hash.Add(hash, Sve.XorAcross(In.Vu16(11)));
        Check.Result(1058, "Sve.XorAcross(Vector<ushort>)", hash);
    }

    private static void M1059()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.XorAcross(In.Vi32(0)));
        hash = Hash.Add(hash, Sve.XorAcross(In.Vi32(11)));
        Check.Result(1059, "Sve.XorAcross(Vector<int>)", hash);
    }

    private static void M1060()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.XorAcross(In.Vu32(0)));
        hash = Hash.Add(hash, Sve.XorAcross(In.Vu32(11)));
        Check.Result(1060, "Sve.XorAcross(Vector<uint>)", hash);
    }

    private static void M1061()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.XorAcross(In.Vi64(0)));
        hash = Hash.Add(hash, Sve.XorAcross(In.Vi64(11)));
        Check.Result(1061, "Sve.XorAcross(Vector<long>)", hash);
    }

    private static void M1062()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve.XorAcross(In.Vu64(0)));
        hash = Hash.Add(hash, Sve.XorAcross(In.Vu64(11)));
        Check.Result(1062, "Sve.XorAcross(Vector<ulong>)", hash);
    }
}

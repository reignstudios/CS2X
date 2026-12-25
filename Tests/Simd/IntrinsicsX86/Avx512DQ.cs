// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class Avx512DQTests
{
    public static void Run()
    {
        Check.Begin("Avx512DQ", Avx512DQ.IsSupported);
        if (Avx512DQ.IsSupported)
        {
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
        }
        Check.End(76);
        Check.Begin("Avx512DQ.VL", Avx512DQ.VL.IsSupported);
        if (Avx512DQ.VL.IsSupported)
        {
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
        }
        Check.End(45);
    }

    private static void M703()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.And(In.V512f32(0), In.V512f32(7)));
        hash = Hash.Add(hash, Avx512DQ.And(In.V512f32(11), In.V512f32(18)));
        Check.Result(703, "Avx512DQ.And(Vector512<float>, Vector512<float>)", hash);
    }

    private static void M704()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.Or(In.V512f32(0), In.V512f32(7)));
        hash = Hash.Add(hash, Avx512DQ.Or(In.V512f32(11), In.V512f32(18)));
        Check.Result(704, "Avx512DQ.Or(Vector512<float>, Vector512<float>)", hash);
    }

    private static void M705()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.Xor(In.V512f32(0), In.V512f32(7)));
        hash = Hash.Add(hash, Avx512DQ.Xor(In.V512f32(11), In.V512f32(18)));
        Check.Result(705, "Avx512DQ.Xor(Vector512<float>, Vector512<float>)", hash);
    }

    private static void M706()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.AndNot(In.V512f32(0), In.V512f32(7)));
        hash = Hash.Add(hash, Avx512DQ.AndNot(In.V512f32(11), In.V512f32(18)));
        Check.Result(706, "Avx512DQ.AndNot(Vector512<float>, Vector512<float>)", hash);
    }

    private static void M707()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.Range(In.V512f32(0), In.V512f32(7), 10));
        hash = Hash.Add(hash, Avx512DQ.Range(In.V512f32(11), In.V512f32(18), 1));
        Check.Result(707, "Avx512DQ.Range(Vector512<float>, Vector512<float>, byte)", hash);
    }

    private static void M708()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.Reduce(In.V512f32(0), 178));
        hash = Hash.Add(hash, Avx512DQ.Reduce(In.V512f32(11), 79));
        Check.Result(708, "Avx512DQ.Reduce(Vector512<float>, byte)", hash);
    }

    private static void M709()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.And(In.V512f64(0), In.V512f64(7)));
        hash = Hash.Add(hash, Avx512DQ.And(In.V512f64(11), In.V512f64(18)));
        Check.Result(709, "Avx512DQ.And(Vector512<double>, Vector512<double>)", hash);
    }

    private static void M710()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.Or(In.V512f64(0), In.V512f64(7)));
        hash = Hash.Add(hash, Avx512DQ.Or(In.V512f64(11), In.V512f64(18)));
        Check.Result(710, "Avx512DQ.Or(Vector512<double>, Vector512<double>)", hash);
    }

    private static void M711()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.Xor(In.V512f64(0), In.V512f64(7)));
        hash = Hash.Add(hash, Avx512DQ.Xor(In.V512f64(11), In.V512f64(18)));
        Check.Result(711, "Avx512DQ.Xor(Vector512<double>, Vector512<double>)", hash);
    }

    private static void M712()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.AndNot(In.V512f64(0), In.V512f64(7)));
        hash = Hash.Add(hash, Avx512DQ.AndNot(In.V512f64(11), In.V512f64(18)));
        Check.Result(712, "Avx512DQ.AndNot(Vector512<double>, Vector512<double>)", hash);
    }

    private static void M713()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.Range(In.V512f64(0), In.V512f64(7), 10));
        hash = Hash.Add(hash, Avx512DQ.Range(In.V512f64(11), In.V512f64(18), 1));
        Check.Result(713, "Avx512DQ.Range(Vector512<double>, Vector512<double>, byte)", hash);
    }

    private static void M714()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.Reduce(In.V512f64(0), 178));
        hash = Hash.Add(hash, Avx512DQ.Reduce(In.V512f64(11), 79));
        Check.Result(714, "Avx512DQ.Reduce(Vector512<double>, byte)", hash);
    }

    private static void M715()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.MultiplyLow(In.V512i64(0), In.V512i64(7)));
        hash = Hash.Add(hash, Avx512DQ.MultiplyLow(In.V512i64(11), In.V512i64(18)));
        Check.Result(715, "Avx512DQ.MultiplyLow(Vector512<long>, Vector512<long>)", hash);
    }

    private static void M716()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.MultiplyLow(In.V512u64(0), In.V512u64(7)));
        hash = Hash.Add(hash, Avx512DQ.MultiplyLow(In.V512u64(11), In.V512u64(18)));
        Check.Result(716, "Avx512DQ.MultiplyLow(Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M717()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512Int64(In.V512f64(0)));
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512Int64(In.V512f64(11)));
        Check.Result(717, "Avx512DQ.ConvertToVector512Int64(Vector512<double>)", hash);
    }

    private static void M718()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512Int64(In.V256f32(0)));
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512Int64(In.V256f32(11)));
        Check.Result(718, "Avx512DQ.ConvertToVector512Int64(Vector256<float>)", hash);
    }

    private static void M719()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512Int64WithTruncation(In.V512f64(0)));
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512Int64WithTruncation(In.V512f64(11)));
        Check.Result(719, "Avx512DQ.ConvertToVector512Int64WithTruncation(Vector512<double>)", hash);
    }

    private static void M720()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512Int64WithTruncation(In.V256f32(0)));
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512Int64WithTruncation(In.V256f32(11)));
        Check.Result(720, "Avx512DQ.ConvertToVector512Int64WithTruncation(Vector256<float>)", hash);
    }

    private static void M721()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512UInt64(In.V512f64(0)));
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512UInt64(In.V512f64(11)));
        Check.Result(721, "Avx512DQ.ConvertToVector512UInt64(Vector512<double>)", hash);
    }

    private static void M722()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512UInt64(In.V256f32(0)));
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512UInt64(In.V256f32(11)));
        Check.Result(722, "Avx512DQ.ConvertToVector512UInt64(Vector256<float>)", hash);
    }

    private static void M723()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512UInt64WithTruncation(In.V512f64(0)));
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512UInt64WithTruncation(In.V512f64(11)));
        Check.Result(723, "Avx512DQ.ConvertToVector512UInt64WithTruncation(Vector512<double>)", hash);
    }

    private static void M724()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512UInt64WithTruncation(In.V256f32(0)));
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512UInt64WithTruncation(In.V256f32(11)));
        Check.Result(724, "Avx512DQ.ConvertToVector512UInt64WithTruncation(Vector256<float>)", hash);
    }

    private static void M725()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512Double(In.V512i64(0)));
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512Double(In.V512i64(11)));
        Check.Result(725, "Avx512DQ.ConvertToVector512Double(Vector512<long>)", hash);
    }

    private static void M726()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512Double(In.V512u64(0)));
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512Double(In.V512u64(11)));
        Check.Result(726, "Avx512DQ.ConvertToVector512Double(Vector512<ulong>)", hash);
    }

    private static void M727()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector256Single(In.V512i64(0)));
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector256Single(In.V512i64(11)));
        Check.Result(727, "Avx512DQ.ConvertToVector256Single(Vector512<long>)", hash);
    }

    private static void M728()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector256Single(In.V512u64(0)));
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector256Single(In.V512u64(11)));
        Check.Result(728, "Avx512DQ.ConvertToVector256Single(Vector512<ulong>)", hash);
    }

    private static void M729()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ExtractVector128(In.V512f64(0), 3));
        hash = Hash.Add(hash, Avx512DQ.ExtractVector128(In.V512f64(11), 1));
        Check.Result(729, "Avx512DQ.ExtractVector128(Vector512<double>, byte)", hash);
    }

    private static void M730()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ExtractVector128(In.V512i64(0), 3));
        hash = Hash.Add(hash, Avx512DQ.ExtractVector128(In.V512i64(11), 1));
        Check.Result(730, "Avx512DQ.ExtractVector128(Vector512<long>, byte)", hash);
    }

    private static void M731()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ExtractVector128(In.V512u64(0), 3));
        hash = Hash.Add(hash, Avx512DQ.ExtractVector128(In.V512u64(11), 1));
        Check.Result(731, "Avx512DQ.ExtractVector128(Vector512<ulong>, byte)", hash);
    }

    private static void M732()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ExtractVector256(In.V512f32(0), 1));
        hash = Hash.Add(hash, Avx512DQ.ExtractVector256(In.V512f32(11), 0));
        Check.Result(732, "Avx512DQ.ExtractVector256(Vector512<float>, byte)", hash);
    }

    private static void M733()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ExtractVector256(In.V512i32(0), 1));
        hash = Hash.Add(hash, Avx512DQ.ExtractVector256(In.V512i32(11), 0));
        Check.Result(733, "Avx512DQ.ExtractVector256(Vector512<int>, byte)", hash);
    }

    private static void M734()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ExtractVector256(In.V512u32(0), 1));
        hash = Hash.Add(hash, Avx512DQ.ExtractVector256(In.V512u32(11), 0));
        Check.Result(734, "Avx512DQ.ExtractVector256(Vector512<uint>, byte)", hash);
    }

    private static void M735()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.InsertVector128(In.V512f64(0), In.V128f64(7), 3));
        hash = Hash.Add(hash, Avx512DQ.InsertVector128(In.V512f64(11), In.V128f64(18), 1));
        Check.Result(735, "Avx512DQ.InsertVector128(Vector512<double>, Vector128<double>, byte)", hash);
    }

    private static void M736()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.InsertVector128(In.V512i64(0), In.V128i64(7), 3));
        hash = Hash.Add(hash, Avx512DQ.InsertVector128(In.V512i64(11), In.V128i64(18), 1));
        Check.Result(736, "Avx512DQ.InsertVector128(Vector512<long>, Vector128<long>, byte)", hash);
    }

    private static void M737()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.InsertVector128(In.V512u64(0), In.V128u64(7), 3));
        hash = Hash.Add(hash, Avx512DQ.InsertVector128(In.V512u64(11), In.V128u64(18), 1));
        Check.Result(737, "Avx512DQ.InsertVector128(Vector512<ulong>, Vector128<ulong>, byte)", hash);
    }

    private static void M738()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.InsertVector256(In.V512f32(0), In.V256f32(7), 1));
        hash = Hash.Add(hash, Avx512DQ.InsertVector256(In.V512f32(11), In.V256f32(18), 0));
        Check.Result(738, "Avx512DQ.InsertVector256(Vector512<float>, Vector256<float>, byte)", hash);
    }

    private static void M739()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.InsertVector256(In.V512i32(0), In.V256i32(7), 1));
        hash = Hash.Add(hash, Avx512DQ.InsertVector256(In.V512i32(11), In.V256i32(18), 0));
        Check.Result(739, "Avx512DQ.InsertVector256(Vector512<int>, Vector256<int>, byte)", hash);
    }

    private static void M740()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.InsertVector256(In.V512u32(0), In.V256u32(7), 1));
        hash = Hash.Add(hash, Avx512DQ.InsertVector256(In.V512u32(11), In.V256u32(18), 0));
        Check.Result(740, "Avx512DQ.InsertVector256(Vector512<uint>, Vector256<uint>, byte)", hash);
    }

    private static void M741()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.BroadcastPairScalarToVector512(In.V128i32(0)));
        hash = Hash.Add(hash, Avx512DQ.BroadcastPairScalarToVector512(In.V128i32(11)));
        Check.Result(741, "Avx512DQ.BroadcastPairScalarToVector512(Vector128<int>)", hash);
    }

    private static void M742()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.BroadcastPairScalarToVector512(In.V128u32(0)));
        hash = Hash.Add(hash, Avx512DQ.BroadcastPairScalarToVector512(In.V128u32(11)));
        Check.Result(742, "Avx512DQ.BroadcastPairScalarToVector512(Vector128<uint>)", hash);
    }

    private static void M743()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.BroadcastPairScalarToVector512(In.V128f32(0)));
        hash = Hash.Add(hash, Avx512DQ.BroadcastPairScalarToVector512(In.V128f32(11)));
        Check.Result(743, "Avx512DQ.BroadcastPairScalarToVector512(Vector128<float>)", hash);
    }

    private static void M744()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V128f64(0)));
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V128f64(11)));
        Check.Result(744, "Avx512DQ.MoveMask(Vector128<double>)", hash);
    }

    private static void M745()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V128i16(0)));
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V128i16(11)));
        Check.Result(745, "Avx512DQ.MoveMask(Vector128<short>)", hash);
    }

    private static void M746()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V128i32(0)));
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V128i32(11)));
        Check.Result(746, "Avx512DQ.MoveMask(Vector128<int>)", hash);
    }

    private static void M747()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V128i64(0)));
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V128i64(11)));
        Check.Result(747, "Avx512DQ.MoveMask(Vector128<long>)", hash);
    }

    private static void M748()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V128f32(0)));
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V128f32(11)));
        Check.Result(748, "Avx512DQ.MoveMask(Vector128<float>)", hash);
    }

    private static void M749()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V128u16(0)));
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V128u16(11)));
        Check.Result(749, "Avx512DQ.MoveMask(Vector128<ushort>)", hash);
    }

    private static void M750()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V128u32(0)));
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V128u32(11)));
        Check.Result(750, "Avx512DQ.MoveMask(Vector128<uint>)", hash);
    }

    private static void M751()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V128u64(0)));
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V128u64(11)));
        Check.Result(751, "Avx512DQ.MoveMask(Vector128<ulong>)", hash);
    }

    private static void M752()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V256f64(0)));
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V256f64(11)));
        Check.Result(752, "Avx512DQ.MoveMask(Vector256<double>)", hash);
    }

    private static void M753()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V256i32(0)));
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V256i32(11)));
        Check.Result(753, "Avx512DQ.MoveMask(Vector256<int>)", hash);
    }

    private static void M754()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V256i64(0)));
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V256i64(11)));
        Check.Result(754, "Avx512DQ.MoveMask(Vector256<long>)", hash);
    }

    private static void M755()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V256f32(0)));
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V256f32(11)));
        Check.Result(755, "Avx512DQ.MoveMask(Vector256<float>)", hash);
    }

    private static void M756()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V256u32(0)));
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V256u32(11)));
        Check.Result(756, "Avx512DQ.MoveMask(Vector256<uint>)", hash);
    }

    private static void M757()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V256u64(0)));
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V256u64(11)));
        Check.Result(757, "Avx512DQ.MoveMask(Vector256<ulong>)", hash);
    }

    private static void M758()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V512f64(0)));
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V512f64(11)));
        Check.Result(758, "Avx512DQ.MoveMask(Vector512<double>)", hash);
    }

    private static void M759()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V512i64(0)));
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V512i64(11)));
        Check.Result(759, "Avx512DQ.MoveMask(Vector512<long>)", hash);
    }

    private static void M760()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V512u64(0)));
        hash = Hash.Add(hash, Avx512DQ.MoveMask(In.V512u64(11)));
        Check.Result(760, "Avx512DQ.MoveMask(Vector512<ulong>)", hash);
    }

    private static void M761()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.Classify(In.V512f64(0), 178));
        hash = Hash.Add(hash, Avx512DQ.Classify(In.V512f64(11), 79));
        Check.Result(761, "Avx512DQ.Classify(Vector512<double>, byte)", hash);
    }

    private static void M762()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.Classify(In.V512f32(0), 178));
        hash = Hash.Add(hash, Avx512DQ.Classify(In.V512f32(11), 79));
        Check.Result(762, "Avx512DQ.Classify(Vector512<float>, byte)", hash);
    }

    private static void M763()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ClassifyScalar(In.V128f64(0), 178));
        hash = Hash.Add(hash, Avx512DQ.ClassifyScalar(In.V128f64(11), 79));
        Check.Result(763, "Avx512DQ.ClassifyScalar(Vector128<double>, byte)", hash);
    }

    private static void M764()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ClassifyScalar(In.V128f32(0), 178));
        hash = Hash.Add(hash, Avx512DQ.ClassifyScalar(In.V128f32(11), 79));
        Check.Result(764, "Avx512DQ.ClassifyScalar(Vector128<float>, byte)", hash);
    }

    private static void M765()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector256Single(In.V512i64(0), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector256Single(In.V512i64(11), FloatRoundingMode.ToZero));
        Check.Result(765, "Avx512DQ.ConvertToVector256Single(Vector512<long>, FloatRoundingMode)", hash);
    }

    private static void M766()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector256Single(In.V512u64(0), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector256Single(In.V512u64(11), FloatRoundingMode.ToZero));
        Check.Result(766, "Avx512DQ.ConvertToVector256Single(Vector512<ulong>, FloatRoundingMode)", hash);
    }

    private static void M767()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512Double(In.V512i64(0), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512Double(In.V512i64(11), FloatRoundingMode.ToZero));
        Check.Result(767, "Avx512DQ.ConvertToVector512Double(Vector512<long>, FloatRoundingMode)", hash);
    }

    private static void M768()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512Double(In.V512u64(0), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512Double(In.V512u64(11), FloatRoundingMode.ToZero));
        Check.Result(768, "Avx512DQ.ConvertToVector512Double(Vector512<ulong>, FloatRoundingMode)", hash);
    }

    private static void M769()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512Int64(In.V256f32(0), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512Int64(In.V256f32(11), FloatRoundingMode.ToZero));
        Check.Result(769, "Avx512DQ.ConvertToVector512Int64(Vector256<float>, FloatRoundingMode)", hash);
    }

    private static void M770()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512Int64(In.V512f64(0), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512Int64(In.V512f64(11), FloatRoundingMode.ToZero));
        Check.Result(770, "Avx512DQ.ConvertToVector512Int64(Vector512<double>, FloatRoundingMode)", hash);
    }

    private static void M771()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512UInt64(In.V256f32(0), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512UInt64(In.V256f32(11), FloatRoundingMode.ToZero));
        Check.Result(771, "Avx512DQ.ConvertToVector512UInt64(Vector256<float>, FloatRoundingMode)", hash);
    }

    private static void M772()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512UInt64(In.V512f64(0), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512DQ.ConvertToVector512UInt64(In.V512f64(11), FloatRoundingMode.ToZero));
        Check.Result(772, "Avx512DQ.ConvertToVector512UInt64(Vector512<double>, FloatRoundingMode)", hash);
    }

    private static void M773()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.RangeScalar(In.V128f64(0), In.V128f64(7), 10));
        hash = Hash.Add(hash, Avx512DQ.RangeScalar(In.V128f64(11), In.V128f64(18), 1));
        Check.Result(773, "Avx512DQ.RangeScalar(Vector128<double>, Vector128<double>, byte)", hash);
    }

    private static void M774()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.RangeScalar(In.V128f32(0), In.V128f32(7), 10));
        hash = Hash.Add(hash, Avx512DQ.RangeScalar(In.V128f32(11), In.V128f32(18), 1));
        Check.Result(774, "Avx512DQ.RangeScalar(Vector128<float>, Vector128<float>, byte)", hash);
    }

    private static void M775()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ReduceScalar(In.V128f64(0), 178));
        hash = Hash.Add(hash, Avx512DQ.ReduceScalar(In.V128f64(11), 79));
        Check.Result(775, "Avx512DQ.ReduceScalar(Vector128<double>, byte)", hash);
    }

    private static void M776()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ReduceScalar(In.V128f64(0), In.V128f64(7), 179));
        hash = Hash.Add(hash, Avx512DQ.ReduceScalar(In.V128f64(11), In.V128f64(18), 80));
        Check.Result(776, "Avx512DQ.ReduceScalar(Vector128<double>, Vector128<double>, byte)", hash);
    }

    private static void M777()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ReduceScalar(In.V128f32(0), 178));
        hash = Hash.Add(hash, Avx512DQ.ReduceScalar(In.V128f32(11), 79));
        Check.Result(777, "Avx512DQ.ReduceScalar(Vector128<float>, byte)", hash);
    }

    private static void M778()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.ReduceScalar(In.V128f32(0), In.V128f32(7), 179));
        hash = Hash.Add(hash, Avx512DQ.ReduceScalar(In.V128f32(11), In.V128f32(18), 80));
        Check.Result(778, "Avx512DQ.ReduceScalar(Vector128<float>, Vector128<float>, byte)", hash);
    }

    private static void M779()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.MultiplyLow(In.V256i64(0), In.V256i64(7)));
        hash = Hash.Add(hash, Avx512DQ.VL.MultiplyLow(In.V256i64(11), In.V256i64(18)));
        Check.Result(779, "Avx512DQ.VL.MultiplyLow(Vector256<long>, Vector256<long>)", hash);
    }

    private static void M780()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.MultiplyLow(In.V256u64(0), In.V256u64(7)));
        hash = Hash.Add(hash, Avx512DQ.VL.MultiplyLow(In.V256u64(11), In.V256u64(18)));
        Check.Result(780, "Avx512DQ.VL.MultiplyLow(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M781()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector256Double(In.V256i64(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector256Double(In.V256i64(11)));
        Check.Result(781, "Avx512DQ.VL.ConvertToVector256Double(Vector256<long>)", hash);
    }

    private static void M782()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector256Double(In.V256u64(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector256Double(In.V256u64(11)));
        Check.Result(782, "Avx512DQ.VL.ConvertToVector256Double(Vector256<ulong>)", hash);
    }

    private static void M783()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector256Int64(In.V256f64(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector256Int64(In.V256f64(11)));
        Check.Result(783, "Avx512DQ.VL.ConvertToVector256Int64(Vector256<double>)", hash);
    }

    private static void M784()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector256Int64WithTruncation(In.V256f64(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector256Int64WithTruncation(In.V256f64(11)));
        Check.Result(784, "Avx512DQ.VL.ConvertToVector256Int64WithTruncation(Vector256<double>)", hash);
    }

    private static void M785()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector256UInt64(In.V256f64(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector256UInt64(In.V256f64(11)));
        Check.Result(785, "Avx512DQ.VL.ConvertToVector256UInt64(Vector256<double>)", hash);
    }

    private static void M786()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector256UInt64WithTruncation(In.V256f64(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector256UInt64WithTruncation(In.V256f64(11)));
        Check.Result(786, "Avx512DQ.VL.ConvertToVector256UInt64WithTruncation(Vector256<double>)", hash);
    }

    private static void M787()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector256Int64(In.V128f32(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector256Int64(In.V128f32(11)));
        Check.Result(787, "Avx512DQ.VL.ConvertToVector256Int64(Vector128<float>)", hash);
    }

    private static void M788()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector256Int64WithTruncation(In.V128f32(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector256Int64WithTruncation(In.V128f32(11)));
        Check.Result(788, "Avx512DQ.VL.ConvertToVector256Int64WithTruncation(Vector128<float>)", hash);
    }

    private static void M789()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector256UInt64(In.V128f32(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector256UInt64(In.V128f32(11)));
        Check.Result(789, "Avx512DQ.VL.ConvertToVector256UInt64(Vector128<float>)", hash);
    }

    private static void M790()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector256UInt64WithTruncation(In.V128f32(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector256UInt64WithTruncation(In.V128f32(11)));
        Check.Result(790, "Avx512DQ.VL.ConvertToVector256UInt64WithTruncation(Vector128<float>)", hash);
    }

    private static void M791()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128Single(In.V256i64(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128Single(In.V256i64(11)));
        Check.Result(791, "Avx512DQ.VL.ConvertToVector128Single(Vector256<long>)", hash);
    }

    private static void M792()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128Single(In.V256u64(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128Single(In.V256u64(11)));
        Check.Result(792, "Avx512DQ.VL.ConvertToVector128Single(Vector256<ulong>)", hash);
    }

    private static void M793()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.Range(In.V256f32(0), In.V256f32(7), 10));
        hash = Hash.Add(hash, Avx512DQ.VL.Range(In.V256f32(11), In.V256f32(18), 1));
        Check.Result(793, "Avx512DQ.VL.Range(Vector256<float>, Vector256<float>, byte)", hash);
    }

    private static void M794()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.Reduce(In.V256f32(0), 178));
        hash = Hash.Add(hash, Avx512DQ.VL.Reduce(In.V256f32(11), 79));
        Check.Result(794, "Avx512DQ.VL.Reduce(Vector256<float>, byte)", hash);
    }

    private static void M795()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.Range(In.V256f64(0), In.V256f64(7), 10));
        hash = Hash.Add(hash, Avx512DQ.VL.Range(In.V256f64(11), In.V256f64(18), 1));
        Check.Result(795, "Avx512DQ.VL.Range(Vector256<double>, Vector256<double>, byte)", hash);
    }

    private static void M796()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.Reduce(In.V256f64(0), 178));
        hash = Hash.Add(hash, Avx512DQ.VL.Reduce(In.V256f64(11), 79));
        Check.Result(796, "Avx512DQ.VL.Reduce(Vector256<double>, byte)", hash);
    }

    private static void M797()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.MultiplyLow(In.V128i64(0), In.V128i64(7)));
        hash = Hash.Add(hash, Avx512DQ.VL.MultiplyLow(In.V128i64(11), In.V128i64(18)));
        Check.Result(797, "Avx512DQ.VL.MultiplyLow(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M798()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.MultiplyLow(In.V128u64(0), In.V128u64(7)));
        hash = Hash.Add(hash, Avx512DQ.VL.MultiplyLow(In.V128u64(11), In.V128u64(18)));
        Check.Result(798, "Avx512DQ.VL.MultiplyLow(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M799()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128Double(In.V128i64(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128Double(In.V128i64(11)));
        Check.Result(799, "Avx512DQ.VL.ConvertToVector128Double(Vector128<long>)", hash);
    }

    private static void M800()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128Double(In.V128u64(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128Double(In.V128u64(11)));
        Check.Result(800, "Avx512DQ.VL.ConvertToVector128Double(Vector128<ulong>)", hash);
    }

    private static void M801()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128Int64(In.V128f64(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128Int64(In.V128f64(11)));
        Check.Result(801, "Avx512DQ.VL.ConvertToVector128Int64(Vector128<double>)", hash);
    }

    private static void M802()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128Int64WithTruncation(In.V128f64(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128Int64WithTruncation(In.V128f64(11)));
        Check.Result(802, "Avx512DQ.VL.ConvertToVector128Int64WithTruncation(Vector128<double>)", hash);
    }

    private static void M803()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128UInt64(In.V128f64(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128UInt64(In.V128f64(11)));
        Check.Result(803, "Avx512DQ.VL.ConvertToVector128UInt64(Vector128<double>)", hash);
    }

    private static void M804()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128UInt64WithTruncation(In.V128f64(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128UInt64WithTruncation(In.V128f64(11)));
        Check.Result(804, "Avx512DQ.VL.ConvertToVector128UInt64WithTruncation(Vector128<double>)", hash);
    }

    private static void M805()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128Int64(In.V128f32(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128Int64(In.V128f32(11)));
        Check.Result(805, "Avx512DQ.VL.ConvertToVector128Int64(Vector128<float>)", hash);
    }

    private static void M806()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128Int64WithTruncation(In.V128f32(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128Int64WithTruncation(In.V128f32(11)));
        Check.Result(806, "Avx512DQ.VL.ConvertToVector128Int64WithTruncation(Vector128<float>)", hash);
    }

    private static void M807()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128UInt64(In.V128f32(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128UInt64(In.V128f32(11)));
        Check.Result(807, "Avx512DQ.VL.ConvertToVector128UInt64(Vector128<float>)", hash);
    }

    private static void M808()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128UInt64WithTruncation(In.V128f32(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128UInt64WithTruncation(In.V128f32(11)));
        Check.Result(808, "Avx512DQ.VL.ConvertToVector128UInt64WithTruncation(Vector128<float>)", hash);
    }

    private static void M809()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128Single(In.V128i64(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128Single(In.V128i64(11)));
        Check.Result(809, "Avx512DQ.VL.ConvertToVector128Single(Vector128<long>)", hash);
    }

    private static void M810()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128Single(In.V128u64(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.ConvertToVector128Single(In.V128u64(11)));
        Check.Result(810, "Avx512DQ.VL.ConvertToVector128Single(Vector128<ulong>)", hash);
    }

    private static void M811()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.Range(In.V128f32(0), In.V128f32(7), 10));
        hash = Hash.Add(hash, Avx512DQ.VL.Range(In.V128f32(11), In.V128f32(18), 1));
        Check.Result(811, "Avx512DQ.VL.Range(Vector128<float>, Vector128<float>, byte)", hash);
    }

    private static void M812()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.Reduce(In.V128f32(0), 178));
        hash = Hash.Add(hash, Avx512DQ.VL.Reduce(In.V128f32(11), 79));
        Check.Result(812, "Avx512DQ.VL.Reduce(Vector128<float>, byte)", hash);
    }

    private static void M813()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.Range(In.V128f64(0), In.V128f64(7), 10));
        hash = Hash.Add(hash, Avx512DQ.VL.Range(In.V128f64(11), In.V128f64(18), 1));
        Check.Result(813, "Avx512DQ.VL.Range(Vector128<double>, Vector128<double>, byte)", hash);
    }

    private static void M814()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.Reduce(In.V128f64(0), 178));
        hash = Hash.Add(hash, Avx512DQ.VL.Reduce(In.V128f64(11), 79));
        Check.Result(814, "Avx512DQ.VL.Reduce(Vector128<double>, byte)", hash);
    }

    private static void M815()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.Classify(In.V128f64(0), 178));
        hash = Hash.Add(hash, Avx512DQ.VL.Classify(In.V128f64(11), 79));
        Check.Result(815, "Avx512DQ.VL.Classify(Vector128<double>, byte)", hash);
    }

    private static void M816()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.Classify(In.V128f32(0), 178));
        hash = Hash.Add(hash, Avx512DQ.VL.Classify(In.V128f32(11), 79));
        Check.Result(816, "Avx512DQ.VL.Classify(Vector128<float>, byte)", hash);
    }

    private static void M817()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.Classify(In.V256f64(0), 178));
        hash = Hash.Add(hash, Avx512DQ.VL.Classify(In.V256f64(11), 79));
        Check.Result(817, "Avx512DQ.VL.Classify(Vector256<double>, byte)", hash);
    }

    private static void M818()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.Classify(In.V256f32(0), 178));
        hash = Hash.Add(hash, Avx512DQ.VL.Classify(In.V256f32(11), 79));
        Check.Result(818, "Avx512DQ.VL.Classify(Vector256<float>, byte)", hash);
    }

    private static void M819()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.BroadcastPairScalarToVector128(In.V128i32(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.BroadcastPairScalarToVector128(In.V128i32(11)));
        Check.Result(819, "Avx512DQ.VL.BroadcastPairScalarToVector128(Vector128<int>)", hash);
    }

    private static void M820()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.BroadcastPairScalarToVector128(In.V128u32(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.BroadcastPairScalarToVector128(In.V128u32(11)));
        Check.Result(820, "Avx512DQ.VL.BroadcastPairScalarToVector128(Vector128<uint>)", hash);
    }

    private static void M821()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.BroadcastPairScalarToVector256(In.V128i32(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.BroadcastPairScalarToVector256(In.V128i32(11)));
        Check.Result(821, "Avx512DQ.VL.BroadcastPairScalarToVector256(Vector128<int>)", hash);
    }

    private static void M822()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.BroadcastPairScalarToVector256(In.V128f32(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.BroadcastPairScalarToVector256(In.V128f32(11)));
        Check.Result(822, "Avx512DQ.VL.BroadcastPairScalarToVector256(Vector128<float>)", hash);
    }

    private static void M823()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512DQ.VL.BroadcastPairScalarToVector256(In.V128u32(0)));
        hash = Hash.Add(hash, Avx512DQ.VL.BroadcastPairScalarToVector256(In.V128u32(11)));
        Check.Result(823, "Avx512DQ.VL.BroadcastPairScalarToVector256(Vector128<uint>)", hash);
    }
}

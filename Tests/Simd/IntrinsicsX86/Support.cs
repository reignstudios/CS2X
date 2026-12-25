// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

/// <summary>The numbers the methods are called with: the same on every machine and under .NET.</summary>
public static class Data
{
    public static readonly sbyte[] I8 = new sbyte[]
    {
        -83, -41, -42, 16, -128, 102, -82, -83,
        10, -29, 16, -9, 23, -82, -83, -1,
        -29, 8, 23, -42, -82, -83, 57, -8,
        8, 7, -42, 26, -83, 57, -8, 8,
        7, -25, 15, 79, 57, 8, 86, 12,
        27, 15, -23, -27, 8, 16, 12, 27,
        15, -23, 63, 21, -80, 12, -120, -16,
        -23, 91, 21, -80, 32, -62, -16, 3,
        91, 21, 31, -22, -77, 39, 3, -96,
        9, -30, -22, 8, 108, 64, -96, 9,
        -30, 76, 7, 63, 64, -96, 9, -30,
        -59, 36, -30, 38, -96, 9, -30, -59
    };

    public static readonly byte[] U8 = new byte[]
    {
        29, 8, 168, 64, 30, 62, 38, 117,
        8, 1, 64, 32, 62, 27, 117, 31,
        1, 0, 32, 62, 7, 117, 31, 1,
        0, 14, 62, 7, 117, 246, 215, 0,
        14, 62, 100, 3, 246, 85, 0, 35,
        62, 202, 3, 246, 85, 192, 75, 108,
        20, 3, 40, 2, 192, 75, 108, 220,
        127, 40, 2, 192, 216, 50, 176, 23,
        54, 188, 192, 216, 50, 176, 63, 63,
        109, 16, 216, 127, 1, 213, 63, 109,
        10, 216, 154, 1, 213, 63, 1, 10,
        239, 154, 1, 23, 63, 31, 10, 93
    };

    public static readonly short[] I16 = new short[]
    {
        -10, 31, -25040, 100, 30296, -15447, 29952, -10,
        20, -25040, 100, 30296, -15447, -7, -10, 20,
        1, -100, -1, 3, -7, -10, 5596, 1,
        31, -1, 3, -7, 34, 32766, 15, 31,
        127, 3, 23541, 34, 32766, 20385, -21, -30866,
        17951, 5, 34, 32766, -1199, -21, -30866, 17951,
        -13007, 34, -3126, -1199, 3323, -30866, -7, -38,
        64, -7, -1199, 3323, -9, -7, 5480, 5,
        -7, 32766, 3323, -9, -21, 14796, -100, -7,
        32766, 3323, 15, -29663, -10465, -100, -31425, 32766,
        3323, 3795, -29663, -32767, 100, -31425, 7, -8348,
        3795, -29663, -32767, 24, -2859, 7, -8348, 1
    };

    public static readonly ushort[] U16 = new ushort[]
    {
        30, 61957, 289, 3, 40983, 15, 32, 30,
        61957, 289, 3, 56001, 18528, 4320, 30, 61957,
        289, 3, 56001, 18528, 18660, 30, 61957, 289,
        53718, 11465, 18528, 65053, 2918, 61957, 289, 65534,
        11465, 18528, 42402, 2918, 32, 13, 65534, 5,
        41771, 42402, 48322, 40688, 13, 65534, 5, 41771,
        31, 48322, 31, 64, 3439, 5124, 41771, 27989,
        14, 31, 12507, 64, 5124, 32, 27989, 9,
        24, 12507, 64, 5124, 0, 27989, 127, 32,
        4469, 41041, 5124, 33289, 27989, 127, 53169, 4469,
        41041, 5124, 33289, 30, 127, 32678, 4469, 41041,
        5124, 62188, 30, 127, 32678, 4469, 282, 5124
    };

    public static readonly int[] I32 = new int[]
    {
        -8, 15, -32, 739725512, 11, -100, 860167807, 2099181740,
        -20, 15, -1168350726, 11, -40, 860167807, 2099181740, -20,
        -7, -1165453024, 11, 26, 860167807, 63916762, 2079846714, 64,
        -1165453024, 355143056, 26, -1015466517, 1016673413, 2079846714, 63, -6,
        -24624093, -295572685, -1015466517, 1016673413, 2079846714, 63, -6, 6,
        1, 2, 1016673413, 2079846714, 7, 63, 6, -4,
        2, 202502361, 2079846714, 36, 63, 543960816, -4, 2,
        -1, 2079846714, 36, 63, 6, -4, 2, -1,
        127, 36, 626453911, -546678680, -4, -1066847096, -1, 1427298628,
        36, 626453911, -546678680, -4, -1066847096, 861022381, 1427298628, 2147483647,
        1930171592, 127, 156683620, -1066847096, 861022381, -1809567395, -1632074487, 1930171592,
        127, 28, -1066847096, 861022381, 40, -1632074487, 1930171592, 1365641167
    };

    public static readonly uint[] U32 = new uint[]
    {
        1966732061U, 1016983221U, 64U, 8U, 8U, 0U, 1343567152U, 1945547916U,
        1016983221U, 8U, 0U, 8U, 0U, 1343567152U, 4209728585U, 1016983221U,
        8U, 0U, 8U, 0U, 1343567152U, 4209728585U, 1016983221U, 2559842514U,
        0U, 8U, 4194568929U, 2457721134U, 4209728585U, 4170153370U, 3268662357U, 2218734847U,
        8U, 5U, 32U, 2U, 4170153370U, 1U, 1376947637U, 8U,
        63U, 8U, 1112518428U, 3441821231U, 2905109226U, 1376947637U, 8U, 355709515U,
        8U, 1112518428U, 16U, 2649391763U, 1376947637U, 1614513356U, 260292062U, 8U,
        3091510871U, 16U, 2649391763U, 16U, 1614513356U, 1480992073U, 8U, 3091510871U,
        2456418672U, 16U, 111022077U, 1614513356U, 16U, 15U, 2U, 1825509759U,
        16U, 1960140407U, 0U, 11U, 15U, 2U, 1825509759U, 3206051980U,
        1U, 0U, 11U, 15U, 2U, 3584870840U, 4U, 1U,
        0U, 11U, 15U, 2U, 21U, 4U, 797928230U, 6U
    };

    public static readonly long[] I64 = new long[]
    {
        9223372036854775806L, 2038378701580164800L, 32L, -2438902863877917069L, -4068378021534762808L, 25L, 64L, 2458940661319183322L,
        2038378701580164800L, 32L, -14L, 2677235454788233455L, 25L, -3878917220844946148L, long.MinValue, 2038378701580164800L,
        -7549788981730986447L, -6071188850489233435L, 2677235454788233455L, 25L, 4518478871014322521L, 1747619394163628038L, 2038378701580164800L, -7L,
        5962375039556486523L, 34L, 127L, 5630200565920361349L, 1747619394163628038L, 1298423591665529735L, 5165462438850619485L, long.MinValue,
        -3681107820076845015L, -20L, 5326557095281655577L, 1747619394163628038L, -3372578055600886027L, 5165462438850619485L, long.MinValue, -4963708927602278330L,
        4241602291605445423L, 127L, 4660694408218519265L, -3372578055600886027L, 5165462438850619485L, long.MinValue, -38L, 4241602291605445423L,
        127L, 4660694408218519265L, -3372578055600886027L, 64L, -36L, 22L, 4241602291605445423L, -941717265225134102L,
        4660694408218519265L, -35L, -32L, 7343935753183897511L, 22L, 2L, -9149438895625254883L, 18L,
        4926567549892766653L, -32L, 5512390594003149881L, 64L, 2L, 10L, 4226950053803985693L, 4783338786471074192L,
        15L, 21L, 1504546892652156645L, 2L, 15L, 4226950053803985693L, -4130650363966894747L, 15L,
        0L, 13L, -7L, -545038686499064793L, 4226950053803985693L, -4130650363966894747L, -1617445556967453897L, 0L,
        13L, 2L, -545038686499064793L, 4226950053803985693L, -4130650363966894747L, -147630233087152092L, 0L, 16L
    };

    public static readonly ulong[] U64 = new ulong[]
    {
        2419131882495368021UL, 64UL, 5036877062230518507UL, 5581997842437120414UL, 2689215625381752946UL, 6693998714919538933UL, 10120138524804209417UL, 2419131882495368021UL,
        7812482067535335478UL, 11626241142772337557UL, 0UL, 12763275922823186196UL, 6693998714919538933UL, 12205450198226546287UL, 2419131882495368021UL, 581212018300548001UL,
        10291478323699742113UL, 31UL, 10517527689730664777UL, 4729807085037389576UL, 12205450198226546287UL, 15716732652252652649UL, 7UL, 10291478323699742113UL,
        31UL, 13629721890496886689UL, 17026107043188474392UL, 12205450198226546287UL, 7UL, 7UL, 8UL, 31UL,
        23UL, 17026107043188474392UL, 12205450198226546287UL, 3UL, 32UL, 63UL, 18404603736905042898UL, 23UL,
        17026107043188474392UL, 2UL, 14722393367315840643UL, 14382493334255112680UL, 63UL, 5UL, 12UL, 17026107043188474392UL,
        1UL, 14722393367315840643UL, 14382493334255112680UL, 63UL, 12780990545133309973UL, 12UL, 16213856652427194399UL, 1UL,
        14722393367315840643UL, 14382493334255112680UL, 8UL, 12780990545133309973UL, 12UL, 12UL, 16087369911016351957UL, 14722393367315840643UL,
        14382493334255112680UL, 5235911625132380525UL, 12780990545133309973UL, 12UL, 12UL, 2107225701353677358UL, 28UL, 14382493334255112680UL,
        32UL, 12780990545133309973UL, 12UL, 28UL, 16219292939409430679UL, 2864690291071388124UL, 14382493334255112680UL, 13299723435517696058UL,
        12780990545133309973UL, 39UL, 28UL, 16219292939409430679UL, 2864690291071388124UL, 16465040212236728626UL, 39UL, 12780990545133309973UL,
        39UL, 12533031801179403671UL, 16219292939409430679UL, 2864690291071388124UL, 2149189515859849110UL, 39UL, 12780990545133309973UL, 39UL
    };

    public static readonly float[] F32 = new float[]
    {
        -100.25F, 100.25F, -120.5F, 32767.0F, 474.451171875F, -268.375F, 366.75F, 71.625F,
        100.25F, -120.5F, 32767.0F, 38.0F, -494.5F, -68.0F, 71.625F, 100.25F,
        1E+19F, -804.9052734375F, -724.0888671875F, 330.25F, float.MaxValue, 71.625F, 100.25F, -268.6875F,
        -70.0F, -0.5F, 321.375F, float.MaxValue, -227.4111328125F, 100.25F, 128.0F, -1.0F,
        -0.5F, 321.375F, 127.0F, 100.25F, 47.0F, 403.0F, -1.0F, -0.5F,
        321.375F, 0.75F, 100.25F, 1E+19F, 32767.0F, -65536.0F, -0.5F, 321.375F,
        0.75F, 100.25F, 446.2197265625F, -222.0F, -587.896484375F, -783.84765625F, -float.Epsilon, -100.0F,
        100.25F, -557.611328125F, -94.875F, 268.25F, 0F, -float.Epsilon, -100.0F, 100.25F,
        -557.611328125F, 36.0F, 268.25F, 0F, 516.5F, -100.0F, 100.25F, 193.375F,
        -186.1904296875F, 0F, 0F, 516.5F, -100.0F, -487.75F, -1.0F, -186.1904296875F,
        32767.0F, 0F, 516.5F, 259.5947265625F, -487.75F, -1.0F, -32769.0F, 32767.0F,
        360.625F, 516.5F, 259.5947265625F, 2.5F, -1.0F, -2.5F, 32767.0F, 360.625F
    };

    public static readonly double[] F64 = new double[]
    {
        723.517578125, 1E-10, -423.875, 453.033203125, -0.5, 3.75, -40.0, double.Epsilon,
        1E-10, -423.875, 453.033203125, -100.25, 3.75, -333.75, double.Epsilon, 1E-10,
        0.0, 508.7724609375, -100.25, -80.0, -333.75, 32767.0, 1E-10, -91.0,
        340.25, 338.5, -352.7470703125, -62.0, 0.25, 1E-10, -91.0, 318.478515625,
        338.5, 0.25, -118.134765625, 0.25, 1E-10, -742.96484375, 33.0, 338.5,
        0.25, -118.134765625, 0.25, -389.625, -742.96484375, 33.0, 338.5, 0.25,
        0.75, 9.5, 32768.0, 187.138671875, -31.875, 338.5, 1024.0, 0.75,
        -32769.0, 32768.0, -499.7646484375, 1.0, 338.5, 1024.0, 56.0, -32769.0,
        255.0, -499.7646484375, 129.6728515625, -453.5, 1024.0, 66.0, -1E+19, 0.001,
        32.0, 129.6728515625, 0.001, 1024.0, 296.0, -1E+19, -5.0, 32.0,
        322.625, 0.001, 1024.0, -493.625, -1E+19, -5.0, -2.5, -0.75,
        69.75, 1024.0, 20.5205078125, 3.75, -5.0, -2.5, -0.75, 69.75
    };

    public static readonly sbyte[] CountI8 = new sbyte[]
    {
        3, 0, 0, 0, 0, 0, 0, 0, 2, 6, 0, 1, 8, 1, 5, 9,
        0, 8, 3, 0, 1, 6, 6, 1, 3, 1, 8, 6, 0, 9, 1, 3,
        9, 0, 9, 9, 6, 0, 3, 0, 8, 2, 4, 6, 2, 8, 1, 9,
        4, 8, 2, 1, 9, 9, 3, 5, 1, 8, 1, 9, 0, 9, 3, 7,
        6, 0, 0, 0, 0, 0, 0, 0, 8, 6, 5, 7, 9, 7, 5, 4,
        3, 2, 3, 1, 9, 4, 8, 7, 5, 7, 4, 9, 1, 1, 8, 6,
        2, 5, 2, 7, 6, 0, 1, 8, 9, 5, 5, 5, 9, 7, 9, 7,
        1, 1, 4, 7, 1, 0, 4, 9, 7, 4, 6, 5, 0, 7, 5, 2
    };

    public static readonly byte[] CountU8 = new byte[]
    {
        5, 0, 0, 0, 0, 0, 0, 0, 1, 7, 0, 3, 4, 2, 3, 6,
        6, 7, 1, 2, 7, 6, 8, 4, 2, 6, 8, 4, 6, 5, 6, 3,
        2, 1, 2, 2, 3, 3, 0, 7, 9, 2, 4, 4, 0, 2, 6, 8,
        5, 9, 9, 5, 2, 8, 9, 0, 7, 8, 6, 6, 6, 6, 1, 7,
        6, 0, 0, 0, 0, 0, 0, 0, 6, 0, 3, 1, 3, 7, 2, 1,
        5, 9, 0, 1, 0, 9, 2, 8, 1, 5, 9, 0, 1, 3, 9, 6,
        2, 4, 5, 9, 5, 7, 1, 1, 7, 7, 7, 7, 4, 1, 2, 1,
        5, 4, 7, 2, 8, 0, 3, 8, 5, 2, 8, 0, 8, 4, 1, 4
    };

    public static readonly short[] CountI16 = new short[]
    {
        9, 0, 0, 0, 11, 5, 11, 7, 17, 17, 16, 10, 7, 6, 7, 12,
        7, 6, 16, 15, 11, 0, 0, 8, 15, 8, 6, 11, 14, 11, 11, 2,
        7, 3, 7, 15, 6, 10, 6, 15, 0, 15, 11, 2, 3, 12, 6, 15,
        5, 13, 10, 2, 12, 14, 12, 2, 5, 5, 4, 0, 4, 14, 4, 15,
        11, 0, 0, 0, 11, 4, 17, 17, 4, 0, 0, 3, 16, 4, 13, 6,
        6, 0, 8, 6, 9, 16, 7, 10, 8, 17, 13, 4, 1, 11, 14, 16,
        13, 16, 4, 17, 4, 16, 16, 0, 14, 5, 0, 4, 5, 4, 15, 3,
        17, 1, 10, 16, 16, 17, 15, 3, 17, 1, 7, 6, 8, 1, 3, 16
    };

    public static readonly ushort[] CountU16 = new ushort[]
    {
        8, 0, 0, 0, 17, 0, 2, 14, 10, 16, 16, 6, 8, 14, 16, 17,
        15, 16, 7, 16, 8, 17, 6, 14, 4, 13, 3, 12, 14, 10, 2, 7,
        13, 2, 6, 9, 3, 4, 11, 4, 8, 4, 14, 7, 3, 12, 15, 5,
        7, 5, 13, 16, 12, 10, 13, 6, 11, 10, 2, 11, 0, 10, 17, 14,
        8, 0, 0, 0, 0, 12, 10, 16, 9, 16, 2, 3, 7, 3, 2, 8,
        8, 1, 5, 8, 4, 13, 8, 12, 4, 17, 16, 15, 10, 2, 8, 1,
        5, 13, 2, 8, 0, 2, 8, 2, 7, 2, 8, 3, 14, 0, 10, 17,
        13, 8, 4, 1, 16, 7, 3, 5, 8, 1, 5, 6, 9, 9, 16, 6
    };

    public static readonly int[] CountI32 = new int[]
    {
        10, 0, 28, 32, 11, 17, 22, 1, 16, 2, 0, 1, 32, 12, 32, 30,
        15, 28, 6, 27, 31, 25, 32, 19, 13, 14, 21, 12, 8, 25, 22, 3,
        8, 0, 4, 16, 27, 10, 3, 5, 24, 32, 18, 15, 18, 2, 29, 11,
        10, 17, 28, 0, 16, 23, 21, 20, 15, 2, 19, 13, 22, 11, 0, 21,
        13, 0, 5, 30, 17, 32, 12, 15, 32, 0, 5, 16, 5, 9, 25, 2,
        25, 1, 19, 19, 14, 5, 33, 9, 24, 20, 31, 9, 18, 9, 2, 32,
        27, 32, 8, 33, 32, 1, 14, 5, 1, 2, 8, 23, 6, 24, 28, 3,
        1, 15, 31, 16, 0, 29, 4, 32, 5, 33, 4, 30, 16, 4, 16, 15
    };

    public static readonly uint[] CountU32 = new uint[]
    {
        24U, 0U, 13U, 14U, 29U, 31U, 24U, 4U, 30U, 18U, 2U, 12U, 4U, 9U, 21U, 16U,
        19U, 8U, 0U, 30U, 3U, 31U, 17U, 6U, 13U, 31U, 18U, 33U, 18U, 29U, 29U, 29U,
        7U, 12U, 19U, 5U, 30U, 1U, 18U, 29U, 4U, 32U, 28U, 17U, 24U, 13U, 13U, 4U,
        5U, 9U, 33U, 16U, 23U, 8U, 32U, 17U, 7U, 23U, 14U, 31U, 31U, 25U, 1U, 10U,
        1U, 0U, 31U, 28U, 25U, 19U, 9U, 26U, 22U, 24U, 20U, 7U, 21U, 0U, 20U, 21U,
        25U, 7U, 12U, 0U, 18U, 16U, 23U, 4U, 25U, 24U, 4U, 23U, 27U, 17U, 3U, 17U,
        6U, 3U, 18U, 9U, 15U, 17U, 27U, 32U, 20U, 12U, 23U, 27U, 1U, 25U, 13U, 5U,
        3U, 26U, 28U, 8U, 18U, 31U, 3U, 8U, 10U, 30U, 26U, 21U, 18U, 19U, 16U, 16U
    };

    public static readonly long[] CountI64 = new long[]
    {
        26L, 30L, 38L, 61L, 50L, 15L, 21L, 20L, 9L, 26L, 64L, 63L, 28L, 57L, 42L, 57L,
        54L, 17L, 24L, 31L, 11L, 22L, 43L, 11L, 40L, 30L, 47L, 33L, 25L, 2L, 52L, 49L,
        52L, 26L, 48L, 34L, 43L, 7L, 63L, 35L, 46L, 16L, 64L, 27L, 11L, 34L, 31L, 49L,
        51L, 57L, 55L, 39L, 2L, 16L, 4L, 54L, 60L, 62L, 0L, 9L, 50L, 59L, 57L, 31L,
        51L, 13L, 28L, 19L, 19L, 13L, 58L, 10L, 5L, 0L, 16L, 29L, 4L, 38L, 16L, 32L,
        55L, 14L, 12L, 9L, 38L, 24L, 49L, 33L, 28L, 0L, 1L, 38L, 58L, 35L, 40L, 31L,
        60L, 30L, 31L, 3L, 52L, 39L, 7L, 2L, 24L, 63L, 53L, 10L, 32L, 29L, 54L, 47L,
        29L, 63L, 4L, 43L, 53L, 46L, 50L, 25L, 0L, 37L, 64L, 8L, 26L, 63L, 25L, 39L
    };

    public static readonly ulong[] CountU64 = new ulong[]
    {
        50UL, 24UL, 29UL, 59UL, 28UL, 33UL, 37UL, 13UL, 63UL, 23UL, 28UL, 62UL, 53UL, 7UL, 18UL, 50UL,
        6UL, 27UL, 3UL, 18UL, 53UL, 6UL, 7UL, 23UL, 50UL, 57UL, 40UL, 14UL, 10UL, 21UL, 42UL, 24UL,
        23UL, 59UL, 4UL, 39UL, 48UL, 47UL, 42UL, 56UL, 21UL, 13UL, 0UL, 10UL, 35UL, 10UL, 44UL, 53UL,
        15UL, 26UL, 48UL, 45UL, 39UL, 55UL, 11UL, 6UL, 60UL, 25UL, 47UL, 57UL, 24UL, 41UL, 46UL, 60UL,
        2UL, 52UL, 31UL, 51UL, 5UL, 48UL, 4UL, 59UL, 8UL, 7UL, 32UL, 24UL, 8UL, 43UL, 46UL, 34UL,
        42UL, 5UL, 33UL, 40UL, 35UL, 38UL, 0UL, 8UL, 3UL, 29UL, 13UL, 60UL, 59UL, 49UL, 32UL, 55UL,
        63UL, 16UL, 63UL, 23UL, 1UL, 38UL, 19UL, 30UL, 41UL, 40UL, 58UL, 46UL, 10UL, 65UL, 25UL, 50UL,
        20UL, 31UL, 52UL, 8UL, 4UL, 61UL, 41UL, 20UL, 54UL, 13UL, 9UL, 33UL, 10UL, 26UL, 12UL, 53UL
    };

    private static float zeroSingle;
    private static double zeroDouble;

    /// <summary>
    /// Puts the numbers that are no numbers and the infinite ones into the arrays. A NaN is the one a comparison
    /// of SSE makes (all bits set), so that its bits are the same in every build and under .NET: a NaN that
    /// the C compiler computes itself has another sign than one the processor computes.
    /// </summary>
    public static void Init()
    {
        Vector128<float> oneSingle = Vector128.Create(1.0F);
        Vector128<double> oneDouble = Vector128.Create(1.0);
        float nanSingle = Sse.CompareEqual(oneSingle, oneSingle)[0];
        double nanDouble = Sse2.CompareEqual(oneDouble, oneDouble)[0];
        float infiniteSingle = 1.0F / zeroSingle;
        double infiniteDouble = 1.0 / zeroDouble;
        F32[60] = nanSingle;
        F32[67] = nanSingle;
        F32[73] = -infiniteSingle;
        F32[74] = nanSingle;
        F32[81] = nanSingle;
        F64[16] = nanDouble;
    }
}

/// <summary>The arguments of a call: "at" is where in the arrays they begin.</summary>
public static class In
{
    public static Vector128<sbyte> V128i8(int at) { return Vector128.Create(Data.I8, at); }
    public static Vector128<sbyte> Count128i8(int block) { return Vector128.Create(Data.CountI8, block * 64); }
    public static Vector128<byte> V128u8(int at) { return Vector128.Create(Data.U8, at); }
    public static Vector128<byte> Count128u8(int block) { return Vector128.Create(Data.CountU8, block * 64); }
    public static Vector128<short> V128i16(int at) { return Vector128.Create(Data.I16, at); }
    public static Vector128<short> Count128i16(int block) { return Vector128.Create(Data.CountI16, block * 64); }
    public static Vector128<ushort> V128u16(int at) { return Vector128.Create(Data.U16, at); }
    public static Vector128<ushort> Count128u16(int block) { return Vector128.Create(Data.CountU16, block * 64); }
    public static Vector128<int> V128i32(int at) { return Vector128.Create(Data.I32, at); }
    public static Vector128<int> Count128i32(int block) { return Vector128.Create(Data.CountI32, block * 64); }
    public static Vector128<uint> V128u32(int at) { return Vector128.Create(Data.U32, at); }
    public static Vector128<uint> Count128u32(int block) { return Vector128.Create(Data.CountU32, block * 64); }
    public static Vector128<long> V128i64(int at) { return Vector128.Create(Data.I64, at); }
    public static Vector128<long> Count128i64(int block) { return Vector128.Create(Data.CountI64, block * 64); }
    public static Vector128<ulong> V128u64(int at) { return Vector128.Create(Data.U64, at); }
    public static Vector128<ulong> Count128u64(int block) { return Vector128.Create(Data.CountU64, block * 64); }
    public static Vector128<float> V128f32(int at) { return Vector128.Create(Data.F32, at); }
    public static Vector128<double> V128f64(int at) { return Vector128.Create(Data.F64, at); }
    public static Vector256<sbyte> V256i8(int at) { return Vector256.Create(Data.I8, at); }
    public static Vector256<sbyte> Count256i8(int block) { return Vector256.Create(Data.CountI8, block * 64); }
    public static Vector256<byte> V256u8(int at) { return Vector256.Create(Data.U8, at); }
    public static Vector256<byte> Count256u8(int block) { return Vector256.Create(Data.CountU8, block * 64); }
    public static Vector256<short> V256i16(int at) { return Vector256.Create(Data.I16, at); }
    public static Vector256<short> Count256i16(int block) { return Vector256.Create(Data.CountI16, block * 64); }
    public static Vector256<ushort> V256u16(int at) { return Vector256.Create(Data.U16, at); }
    public static Vector256<ushort> Count256u16(int block) { return Vector256.Create(Data.CountU16, block * 64); }
    public static Vector256<int> V256i32(int at) { return Vector256.Create(Data.I32, at); }
    public static Vector256<int> Count256i32(int block) { return Vector256.Create(Data.CountI32, block * 64); }
    public static Vector256<uint> V256u32(int at) { return Vector256.Create(Data.U32, at); }
    public static Vector256<uint> Count256u32(int block) { return Vector256.Create(Data.CountU32, block * 64); }
    public static Vector256<long> V256i64(int at) { return Vector256.Create(Data.I64, at); }
    public static Vector256<long> Count256i64(int block) { return Vector256.Create(Data.CountI64, block * 64); }
    public static Vector256<ulong> V256u64(int at) { return Vector256.Create(Data.U64, at); }
    public static Vector256<ulong> Count256u64(int block) { return Vector256.Create(Data.CountU64, block * 64); }
    public static Vector256<float> V256f32(int at) { return Vector256.Create(Data.F32, at); }
    public static Vector256<double> V256f64(int at) { return Vector256.Create(Data.F64, at); }
    public static Vector512<sbyte> V512i8(int at) { return Vector512.Create(Data.I8, at); }
    public static Vector512<sbyte> Count512i8(int block) { return Vector512.Create(Data.CountI8, block * 64); }
    public static Vector512<byte> V512u8(int at) { return Vector512.Create(Data.U8, at); }
    public static Vector512<byte> Count512u8(int block) { return Vector512.Create(Data.CountU8, block * 64); }
    public static Vector512<short> V512i16(int at) { return Vector512.Create(Data.I16, at); }
    public static Vector512<short> Count512i16(int block) { return Vector512.Create(Data.CountI16, block * 64); }
    public static Vector512<ushort> V512u16(int at) { return Vector512.Create(Data.U16, at); }
    public static Vector512<ushort> Count512u16(int block) { return Vector512.Create(Data.CountU16, block * 64); }
    public static Vector512<int> V512i32(int at) { return Vector512.Create(Data.I32, at); }
    public static Vector512<int> Count512i32(int block) { return Vector512.Create(Data.CountI32, block * 64); }
    public static Vector512<uint> V512u32(int at) { return Vector512.Create(Data.U32, at); }
    public static Vector512<uint> Count512u32(int block) { return Vector512.Create(Data.CountU32, block * 64); }
    public static Vector512<long> V512i64(int at) { return Vector512.Create(Data.I64, at); }
    public static Vector512<long> Count512i64(int block) { return Vector512.Create(Data.CountI64, block * 64); }
    public static Vector512<ulong> V512u64(int at) { return Vector512.Create(Data.U64, at); }
    public static Vector512<ulong> Count512u64(int block) { return Vector512.Create(Data.CountU64, block * 64); }
    public static Vector512<float> V512f32(int at) { return Vector512.Create(Data.F32, at); }
    public static Vector512<double> V512f64(int at) { return Vector512.Create(Data.F64, at); }
}

/// <summary>The bits of a floating point number, by arithmetic: CS2X has no BitConverter. Every NaN counts as the same number.</summary>
public static class Bits
{
    public static ulong Of(double value)
    {
        if (value != value) return 0x7FF8000000000000UL;
        ulong sign = 0;
        if (value < 0.0 || (value == 0.0 && 1.0 / value < 0.0))
        {
            sign = 0x8000000000000000UL;
            value = -value;
        }
        if (value == 0.0) return sign;
        if (value > double.MaxValue) return sign | 0x7FF0000000000000UL;
        int exponent = 0;
        while (value >= 2.0) { value = value / 2.0; exponent++; }
        while (value < 1.0) { value = value * 2.0; exponent--; }
        ulong fraction = (ulong)((value - 1.0) * 4503599627370496.0);
        if (exponent < -1022) return sign | ((0x0010000000000000UL | fraction) >> (-1022 - exponent));
        return sign | ((ulong)(exponent + 1023) << 52) | fraction;
    }

    public static ulong Of(float value)
    {
        ulong bits = Of((double)value);
        if (value != value) return 0x7FC00000UL;
        ulong sign = (bits >> 63) << 31;
        ulong rest = bits & 0x7FFFFFFFFFFFFFFFUL;
        if (rest == 0) return sign;
        if (rest == 0x7FF0000000000000UL) return sign | 0x7F800000UL;
        int exponent = (int)(rest >> 52) - 1023;
        ulong fraction = (rest & 0x000FFFFFFFFFFFFFUL) >> 29;
        if (exponent < -126) return sign | ((0x00800000UL | fraction) >> (-126 - exponent));
        return sign | ((ulong)(exponent + 127) << 23) | fraction;
    }
}

/// <summary>One number of the results of a method.</summary>
public static class Hash
{
    public const ulong Start = 14695981039346656037UL;

    public static ulong Mix(ulong hash, ulong value) { return (hash ^ value) * 1099511628211UL + 1UL; }

    public static ulong Add(ulong hash, sbyte value) { return Mix(hash, (ulong)(long)value); }
    public static ulong Add(ulong hash, byte value) { return Mix(hash, (ulong)value); }
    public static ulong Add(ulong hash, short value) { return Mix(hash, (ulong)(long)value); }
    public static ulong Add(ulong hash, ushort value) { return Mix(hash, (ulong)value); }
    public static ulong Add(ulong hash, int value) { return Mix(hash, (ulong)(long)value); }
    public static ulong Add(ulong hash, uint value) { return Mix(hash, (ulong)value); }
    public static ulong Add(ulong hash, long value) { return Mix(hash, (ulong)(long)value); }
    public static ulong Add(ulong hash, ulong value) { return Mix(hash, (ulong)value); }
    public static ulong Add(ulong hash, float value) { return Mix(hash, Bits.Of(value)); }
    public static ulong Add(ulong hash, double value) { return Mix(hash, Bits.Of(value)); }
    public static ulong Add(ulong hash, bool value) { return Mix(hash, value ? 1UL : 2UL); }
    public static ulong Add(ulong hash, Vector128<sbyte> value) { for (int i = 0; i < 16; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector128<byte> value) { for (int i = 0; i < 16; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector128<short> value) { for (int i = 0; i < 8; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector128<ushort> value) { for (int i = 0; i < 8; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector128<int> value) { for (int i = 0; i < 4; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector128<uint> value) { for (int i = 0; i < 4; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector128<long> value) { for (int i = 0; i < 2; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector128<ulong> value) { for (int i = 0; i < 2; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector128<float> value) { for (int i = 0; i < 4; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector128<double> value) { for (int i = 0; i < 2; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector256<sbyte> value) { for (int i = 0; i < 32; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector256<byte> value) { for (int i = 0; i < 32; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector256<short> value) { for (int i = 0; i < 16; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector256<ushort> value) { for (int i = 0; i < 16; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector256<int> value) { for (int i = 0; i < 8; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector256<uint> value) { for (int i = 0; i < 8; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector256<long> value) { for (int i = 0; i < 4; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector256<ulong> value) { for (int i = 0; i < 4; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector256<float> value) { for (int i = 0; i < 8; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector256<double> value) { for (int i = 0; i < 4; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector512<sbyte> value) { for (int i = 0; i < 64; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector512<byte> value) { for (int i = 0; i < 64; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector512<short> value) { for (int i = 0; i < 32; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector512<ushort> value) { for (int i = 0; i < 32; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector512<int> value) { for (int i = 0; i < 16; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector512<uint> value) { for (int i = 0; i < 16; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector512<long> value) { for (int i = 0; i < 8; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector512<ulong> value) { for (int i = 0; i < 8; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector512<float> value) { for (int i = 0; i < 16; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector512<double> value) { for (int i = 0; i < 8; i++) hash = Add(hash, value[i]); return hash; }
}

/// <summary>What the program prints: a line for each class, and a line for each method whose number is not the one of .NET.</summary>
public static class Check
{
    private static string name;
    private static bool supported;
    private static int same;
    private static int different;
    private static int unknown;
    public static int Failed;

    public static void Begin(string className, bool isSupported)
    {
        name = className;
        supported = isSupported;
        same = 0;
        different = 0;
        unknown = 0;
    }

    public static void Result(int index, string method, ulong hash)
    {
#if RECORD
        Console.WriteLine(index.ToString() + " " + hash.ToString() + " " + method);
#else
        ulong expected = Expected.Values[index];
        if (expected == 0UL) unknown++;
        else if (expected == hash) same++;
        else
        {
            different++;
            Console.WriteLine("  not the result of .NET: " + method);
        }
#endif
    }

    public static void End(int methods)
    {
#if !RECORD
        if (!supported)
        {
            Console.WriteLine(name + ": not supported");
            return;
        }
        string line = name + ": " + methods.ToString() + " methods, " + same.ToString() + " as .NET";
        if (different != 0) line = line + ", " + different.ToString() + " NOT as .NET";
        if (unknown != 0) line = line + ", " + unknown.ToString() + " without a result of .NET";
        if (same + different + unknown != methods) line = line + ", NOT ALL RUN";
        Console.WriteLine(line);
        Failed += different;
#endif
    }
}

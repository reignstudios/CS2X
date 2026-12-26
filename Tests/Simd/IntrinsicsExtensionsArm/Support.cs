// Written by the generator of the intrinsics classes (see Extensions/Arm/*.cs of the core library).
using System;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;

/// <summary>The numbers the methods are called with: the same on every machine.</summary>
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
        8, 5, -4, -4, 8, -5, -1, -1, 5, -9, 0, 1, -9, 1, 9, 7,
        0, -9, 8, 4, -8, 1, 7, -9, -1, 8, 7, -7, -8, 1, -8, 3,
        4, -1, -1, -7, 1, 8, 1, -6, 0, 6, 8, 5, -5, 3, 8, -3,
        7, -9, -4, 9, 0, -3, -1, -1, 0, -7, 0, 9, -9, 2, -5, 9
    };

    public static readonly byte[] CountU8 = new byte[]
    {
        6, 2, 3, 3, 8, 6, 9, 8, 0, 0, 3, 4, 9, 4, 1, 3,
        8, 7, 3, 0, 6, 3, 0, 4, 8, 1, 2, 5, 9, 0, 5, 0,
        0, 1, 5, 1, 8, 0, 5, 1, 1, 0, 9, 8, 9, 0, 0, 7,
        5, 9, 7, 8, 0, 9, 8, 1, 8, 4, 7, 2, 8, 5, 7, 5
    };

    public static readonly short[] CountI16 = new short[]
    {
        -1, 10, -4, -3, -4, -9, 5, -16, 15, -10, 13, -4, 7, 3, 3, 0,
        -15, 5, -16, 8, -5, 15, -8, -16, 16, -16, -13, -5, -1, -17, 17, 1,
        0, 17, 8, -12, 7, 11, -5, 16, 12, -4, -16, 1, 7, 15, -1, 15,
        0, 4, 0, -16, -13, -15, 17, -9, -8, 14, 1, 16, -7, 2, -4, -8
    };

    public static readonly ushort[] CountU16 = new ushort[]
    {
        15, 13, 0, 0, 16, 16, 1, 16, 12, 7, 15, 10, 15, 3, 13, 15,
        0, 1, 7, 15, 11, 15, 16, 15, 16, 0, 13, 17, 17, 16, 17, 7,
        5, 10, 6, 3, 7, 2, 12, 16, 17, 6, 0, 1, 11, 15, 2, 3,
        0, 4, 5, 1, 5, 3, 1, 2, 15, 14, 16, 13, 11, 0, 5, 14
    };

    public static readonly int[] CountI32 = new int[]
    {
        14, -9, -21, 31, -32, -9, 0, -19, 18, 9, 22, 18, -10, 31, 27, 0,
        -27, 1, 10, 18, -24, 32, -6, 32, 0, -32, -1, 18, 1, -32, 31, 2,
        32, 33, -32, -24, 32, 16, -12, -26, 30, 3, 6, 3, 1, 4, 0, -28,
        19, -27, 17, -1, -24, 21, -1, -28, -32, -15, -19, -1, 25, 1, 31, -18
    };

    public static readonly uint[] CountU32 = new uint[]
    {
        28U, 26U, 16U, 23U, 18U, 15U, 7U, 32U, 17U, 12U, 15U, 15U, 2U, 0U, 16U, 1U,
        0U, 17U, 0U, 15U, 30U, 22U, 21U, 31U, 4U, 32U, 28U, 16U, 9U, 9U, 18U, 27U,
        6U, 20U, 0U, 31U, 19U, 0U, 13U, 31U, 20U, 9U, 22U, 23U, 31U, 17U, 33U, 29U,
        14U, 33U, 5U, 23U, 31U, 24U, 23U, 9U, 11U, 32U, 1U, 33U, 1U, 1U, 4U, 5U
    };

    public static readonly long[] CountI64 = new long[]
    {
        -45L, -39L, -44L, -64L, -41L, -3L, 60L, 52L, 24L, 20L, 61L, -47L, 64L, -65L, -43L, -59L,
        -63L, 64L, -28L, -24L, -23L, -13L, 43L, 5L, 64L, -36L, -26L, -50L, -61L, -56L, -38L, -18L,
        -10L, 55L, 48L, 6L, -21L, 57L, 59L, 22L, 64L, 37L, 1L, 33L, -51L, -63L, 30L, -2L,
        -25L, -25L, -28L, -32L, -52L, -20L, 1L, -33L, 63L, -41L, 54L, -64L, -61L, 41L, -42L, -12L
    };

    public static readonly ulong[] CountU64 = new ulong[]
    {
        64UL, 20UL, 40UL, 51UL, 63UL, 8UL, 9UL, 13UL, 59UL, 64UL, 64UL, 30UL, 14UL, 1UL, 19UL, 48UL,
        43UL, 11UL, 24UL, 48UL, 63UL, 35UL, 42UL, 48UL, 0UL, 12UL, 22UL, 24UL, 4UL, 11UL, 1UL, 1UL,
        64UL, 9UL, 54UL, 26UL, 49UL, 42UL, 1UL, 40UL, 2UL, 42UL, 43UL, 56UL, 64UL, 65UL, 37UL, 1UL,
        38UL, 45UL, 25UL, 3UL, 10UL, 31UL, 53UL, 42UL, 63UL, 59UL, 64UL, 30UL, 63UL, 42UL, 15UL, 63UL
    };

    /// <summary>Half precision numbers, each as its 16 bits.</summary>
    public static readonly ushort[] H16 = new ushort[]
    {
        15590, 43096, 9690, 0, 10307, 10713, 49996, 32768, 17598, 9017, 44453, 31744, 47851, 11708, 50298, 64512,
        21872, 43425, 22274, 32256, 10114, 12149, 44709, 1, 15444, 46680, 50987, 32769, 51847, 19651, 55657, 1023,
        42339, 8959, 19249, 1024, 55921, 10147, 21163, 31743, 47203, 12490, 11675, 64511, 43319, 41980, 55034, 15360,
        51277, 15642, 54322, 48128, 49090, 44054, 14914, 15361, 43100, 9318, 20875, 16384, 52600, 49974, 16782, 14336
    };

    /// <summary>BFloat16 numbers, each as its 16 bits.</summary>
    public static readonly ushort[] B16 = new ushort[]
    {
        18185, 50459, 49248, 0, 50468, 14825, 18505, 32768, 50397, 18358, 47362, 32640, 18268, 15878, 49704, 65408,
        14135, 48717, 16453, 32704, 17956, 16268, 50458, 1, 16317, 17697, 49671, 32769, 15248, 18238, 50694, 127,
        18507, 15772, 17538, 128, 49041, 15915, 50512, 32639, 15639, 47159, 17791, 65407, 49034, 16513, 50951, 16256,
        50488, 49716, 47839, 49024, 47474, 14792, 47229, 16257, 14416, 47613, 15326, 16384, 15400, 16659, 14918, 16128
    };

    private static float zeroSingle;
    private static double zeroDouble;

    /// <summary>
    /// Puts the numbers that are no numbers and the infinite ones into the arrays. A NaN is the one a comparison
    /// of NEON makes (all bits set), so that its bits are the same in every build: a NaN that the C compiler
    /// computes itself can have another sign than one the processor computes.
    /// </summary>
    public static void Init()
    {
        Vector128<float> oneSingle = Vector128.Create(1.0F);
        Vector128<double> oneDouble = Vector128.Create(1.0);
        float nanSingle = AdvSimd.CompareEqual(oneSingle, oneSingle)[0];
        double nanDouble = AdvSimd.Arm64.CompareEqual(oneDouble, oneDouble)[0];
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
    public static Vector64<sbyte> V64i8(int at) { return Vector64.Create(Data.I8, at); }
    public static Vector64<sbyte> Count64i8(int at) { return Vector64.Create(Data.CountI8, at); }
    public static Vector64<byte> V64u8(int at) { return Vector64.Create(Data.U8, at); }
    public static Vector64<byte> Count64u8(int at) { return Vector64.Create(Data.CountU8, at); }
    public static Vector64<short> V64i16(int at) { return Vector64.Create(Data.I16, at); }
    public static Vector64<short> Count64i16(int at) { return Vector64.Create(Data.CountI16, at); }
    public static Vector64<ushort> V64u16(int at) { return Vector64.Create(Data.U16, at); }
    public static Vector64<ushort> Count64u16(int at) { return Vector64.Create(Data.CountU16, at); }
    public static Vector64<int> V64i32(int at) { return Vector64.Create(Data.I32, at); }
    public static Vector64<int> Count64i32(int at) { return Vector64.Create(Data.CountI32, at); }
    public static Vector64<uint> V64u32(int at) { return Vector64.Create(Data.U32, at); }
    public static Vector64<uint> Count64u32(int at) { return Vector64.Create(Data.CountU32, at); }
    public static Vector64<long> V64i64(int at) { return Vector64.Create(Data.I64, at); }
    public static Vector64<long> Count64i64(int at) { return Vector64.Create(Data.CountI64, at); }
    public static Vector64<ulong> V64u64(int at) { return Vector64.Create(Data.U64, at); }
    public static Vector64<ulong> Count64u64(int at) { return Vector64.Create(Data.CountU64, at); }
    public static Vector64<float> V64f32(int at) { return Vector64.Create(Data.F32, at); }
    public static Vector64<double> V64f64(int at) { return Vector64.Create(Data.F64, at); }
    public static Vector64<ushort> H64(int at) { return Vector64.Create(Data.H16, at); }
    public static Vector64<ushort> B64(int at) { return Vector64.Create(Data.B16, at); }
    public static Vector128<sbyte> V128i8(int at) { return Vector128.Create(Data.I8, at); }
    public static Vector128<sbyte> Count128i8(int at) { return Vector128.Create(Data.CountI8, at); }
    public static Vector128<byte> V128u8(int at) { return Vector128.Create(Data.U8, at); }
    public static Vector128<byte> Count128u8(int at) { return Vector128.Create(Data.CountU8, at); }
    public static Vector128<short> V128i16(int at) { return Vector128.Create(Data.I16, at); }
    public static Vector128<short> Count128i16(int at) { return Vector128.Create(Data.CountI16, at); }
    public static Vector128<ushort> V128u16(int at) { return Vector128.Create(Data.U16, at); }
    public static Vector128<ushort> Count128u16(int at) { return Vector128.Create(Data.CountU16, at); }
    public static Vector128<int> V128i32(int at) { return Vector128.Create(Data.I32, at); }
    public static Vector128<int> Count128i32(int at) { return Vector128.Create(Data.CountI32, at); }
    public static Vector128<uint> V128u32(int at) { return Vector128.Create(Data.U32, at); }
    public static Vector128<uint> Count128u32(int at) { return Vector128.Create(Data.CountU32, at); }
    public static Vector128<long> V128i64(int at) { return Vector128.Create(Data.I64, at); }
    public static Vector128<long> Count128i64(int at) { return Vector128.Create(Data.CountI64, at); }
    public static Vector128<ulong> V128u64(int at) { return Vector128.Create(Data.U64, at); }
    public static Vector128<ulong> Count128u64(int at) { return Vector128.Create(Data.CountU64, at); }
    public static Vector128<float> V128f32(int at) { return Vector128.Create(Data.F32, at); }
    public static Vector128<double> V128f64(int at) { return Vector128.Create(Data.F64, at); }
    public static Vector128<ushort> H128(int at) { return Vector128.Create(Data.H16, at); }
    public static Vector128<ushort> B128(int at) { return Vector128.Create(Data.B16, at); }
    public static Vector<sbyte> VTi8(int at) { return new Vector<sbyte>(Data.I8, at); }
    public static Vector<byte> VTu8(int at) { return new Vector<byte>(Data.U8, at); }
    public static Vector<short> VTi16(int at) { return new Vector<short>(Data.I16, at); }
    public static Vector<ushort> VTu16(int at) { return new Vector<ushort>(Data.U16, at); }
    public static Vector<int> VTi32(int at) { return new Vector<int>(Data.I32, at); }
    public static Vector<uint> VTu32(int at) { return new Vector<uint>(Data.U32, at); }
    public static Vector<long> VTi64(int at) { return new Vector<long>(Data.I64, at); }
    public static Vector<ulong> VTu64(int at) { return new Vector<ulong>(Data.U64, at); }
    public static Vector<float> VTf32(int at) { return new Vector<float>(Data.F32, at); }
    public static Vector<double> VTf64(int at) { return new Vector<double>(Data.F64, at); }
    public static Vector<ushort> BT(int at) { return new Vector<ushort>(Data.B16, at); }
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
    public static ulong Add(ulong hash, Vector64<sbyte> value) { for (int i = 0; i < 8; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector64<byte> value) { for (int i = 0; i < 8; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector64<short> value) { for (int i = 0; i < 4; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector64<ushort> value) { for (int i = 0; i < 4; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector64<int> value) { for (int i = 0; i < 2; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector64<uint> value) { for (int i = 0; i < 2; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector64<long> value) { for (int i = 0; i < 1; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector64<ulong> value) { for (int i = 0; i < 1; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector64<float> value) { for (int i = 0; i < 2; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector64<double> value) { for (int i = 0; i < 1; i++) hash = Add(hash, value[i]); return hash; }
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
    public static ulong Add(ulong hash, Vector<sbyte> value) { for (int i = 0; i < 16; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector<byte> value) { for (int i = 0; i < 16; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector<short> value) { for (int i = 0; i < 8; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector<ushort> value) { for (int i = 0; i < 8; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector<int> value) { for (int i = 0; i < 4; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector<uint> value) { for (int i = 0; i < 4; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector<long> value) { for (int i = 0; i < 2; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector<ulong> value) { for (int i = 0; i < 2; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector<float> value) { for (int i = 0; i < 4; i++) hash = Add(hash, value[i]); return hash; }
    public static ulong Add(ulong hash, Vector<double> value) { for (int i = 0; i < 2; i++) hash = Add(hash, value[i]); return hash; }

    /// <summary>
    /// A half precision number, as its 16 bits: every NaN counts as the same number. Which of two NaNs an
    /// instruction with a negated operand returns depends on the order the C compiler gives it the factors in.
    /// </summary>
    public static ulong AddHalf(ulong hash, ushort value) { return Mix(hash, (value & 0x7C00) == 0x7C00 && (value & 0x03FF) != 0 ? 0x7E00UL : (ulong)value); }
    public static ulong AddHalf(ulong hash, Vector64<ushort> value) { for (int i = 0; i < 4; i++) hash = AddHalf(hash, value[i]); return hash; }
    public static ulong AddHalf(ulong hash, Vector128<ushort> value) { for (int i = 0; i < 8; i++) hash = AddHalf(hash, value[i]); return hash; }

    public static ulong Add(ulong hash, float[] values) { for (int i = 0; i < values.Length; i++) hash = Add(hash, values[i]); return hash; }
    public static ulong Add(ulong hash, double[] values) { for (int i = 0; i < values.Length; i++) hash = Add(hash, values[i]); return hash; }
}

/// <summary>What the program prints: a line for each class, and a line for each method whose number is not the recorded one.</summary>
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
            Console.WriteLine("  not the recorded result: " + method);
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
        string line = name + ": " + methods.ToString() + " methods, " + same.ToString() + " as recorded";
        if (different != 0) line = line + ", " + different.ToString() + " NOT as recorded";
        if (unknown != 0) line = line + ", " + unknown.ToString() + " without a recorded result";
        if (same + different + unknown != methods) line = line + ", NOT ALL RUN";
        Console.WriteLine(line);
        Failed += different;
#endif
    }
}

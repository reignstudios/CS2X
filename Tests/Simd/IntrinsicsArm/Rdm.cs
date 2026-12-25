// Written by the generator of the intrinsics classes (see Arm/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;

public static class RdmTests
{
    public static void Run()
    {
        Check.Begin("Rdm", Rdm.IsSupported);
        if (Rdm.IsSupported)
        {
            M2129();
            M2130();
            M2131();
            M2132();
            M2133();
            M2134();
            M2135();
            M2136();
            M2137();
            M2138();
            M2139();
            M2140();
            M2141();
            M2142();
            M2143();
            M2144();
            M2145();
            M2146();
            M2147();
            M2148();
            M2149();
            M2150();
            M2151();
            M2152();
        }
        Check.End(24);
        Check.Begin("Rdm.Arm64", Rdm.Arm64.IsSupported);
        if (Rdm.Arm64.IsSupported)
        {
            M2153();
            M2154();
            M2155();
            M2156();
            M2157();
            M2158();
            M2159();
            M2160();
            M2161();
            M2162();
            M2163();
            M2164();
        }
        Check.End(12);
    }

    private static void M2129()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingAndAddSaturateHigh(In.V128i16(0), In.V128i16(7), In.V128i16(14)));
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingAndAddSaturateHigh(In.V128i16(11), In.V128i16(18), In.V128i16(25)));
        Check.Result(2129, "Rdm.MultiplyRoundedDoublingAndAddSaturateHigh(Vector128<short>, Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2130()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingAndAddSaturateHigh(In.V128i32(0), In.V128i32(7), In.V128i32(14)));
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingAndAddSaturateHigh(In.V128i32(11), In.V128i32(18), In.V128i32(25)));
        Check.Result(2130, "Rdm.MultiplyRoundedDoublingAndAddSaturateHigh(Vector128<int>, Vector128<int>, Vector128<int>)", hash);
    }

    private static void M2131()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingAndAddSaturateHigh(In.V64i16(0), In.V64i16(7), In.V64i16(14)));
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingAndAddSaturateHigh(In.V64i16(11), In.V64i16(18), In.V64i16(25)));
        Check.Result(2131, "Rdm.MultiplyRoundedDoublingAndAddSaturateHigh(Vector64<short>, Vector64<short>, Vector64<short>)", hash);
    }

    private static void M2132()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingAndAddSaturateHigh(In.V64i32(0), In.V64i32(7), In.V64i32(14)));
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingAndAddSaturateHigh(In.V64i32(11), In.V64i32(18), In.V64i32(25)));
        Check.Result(2132, "Rdm.MultiplyRoundedDoublingAndAddSaturateHigh(Vector64<int>, Vector64<int>, Vector64<int>)", hash);
    }

    private static void M2133()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingAndSubtractSaturateHigh(In.V128i16(0), In.V128i16(7), In.V128i16(14)));
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingAndSubtractSaturateHigh(In.V128i16(11), In.V128i16(18), In.V128i16(25)));
        Check.Result(2133, "Rdm.MultiplyRoundedDoublingAndSubtractSaturateHigh(Vector128<short>, Vector128<short>, Vector128<short>)", hash);
    }

    private static void M2134()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingAndSubtractSaturateHigh(In.V128i32(0), In.V128i32(7), In.V128i32(14)));
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingAndSubtractSaturateHigh(In.V128i32(11), In.V128i32(18), In.V128i32(25)));
        Check.Result(2134, "Rdm.MultiplyRoundedDoublingAndSubtractSaturateHigh(Vector128<int>, Vector128<int>, Vector128<int>)", hash);
    }

    private static void M2135()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingAndSubtractSaturateHigh(In.V64i16(0), In.V64i16(7), In.V64i16(14)));
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingAndSubtractSaturateHigh(In.V64i16(11), In.V64i16(18), In.V64i16(25)));
        Check.Result(2135, "Rdm.MultiplyRoundedDoublingAndSubtractSaturateHigh(Vector64<short>, Vector64<short>, Vector64<short>)", hash);
    }

    private static void M2136()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingAndSubtractSaturateHigh(In.V64i32(0), In.V64i32(7), In.V64i32(14)));
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingAndSubtractSaturateHigh(In.V64i32(11), In.V64i32(18), In.V64i32(25)));
        Check.Result(2136, "Rdm.MultiplyRoundedDoublingAndSubtractSaturateHigh(Vector64<int>, Vector64<int>, Vector64<int>)", hash);
    }

    private static void M2137()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(In.V128i16(0), In.V128i16(7), In.V128i16(14), 7));
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(In.V128i16(11), In.V128i16(18), In.V128i16(25), 1));
        Check.Result(2137, "Rdm.MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(Vector128<short>, Vector128<short>, Vector128<short>, byte)", hash);
    }

    private static void M2138()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(In.V128i16(0), In.V128i16(7), In.V64i16(14), 3));
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(In.V128i16(11), In.V128i16(18), In.V64i16(25), 1));
        Check.Result(2138, "Rdm.MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(Vector128<short>, Vector128<short>, Vector64<short>, byte)", hash);
    }

    private static void M2139()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(In.V128i32(0), In.V128i32(7), In.V128i32(14), 3));
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(In.V128i32(11), In.V128i32(18), In.V128i32(25), 1));
        Check.Result(2139, "Rdm.MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(Vector128<int>, Vector128<int>, Vector128<int>, byte)", hash);
    }

    private static void M2140()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(In.V128i32(0), In.V128i32(7), In.V64i32(14), 1));
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(In.V128i32(11), In.V128i32(18), In.V64i32(25), 1));
        Check.Result(2140, "Rdm.MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(Vector128<int>, Vector128<int>, Vector64<int>, byte)", hash);
    }

    private static void M2141()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(In.V64i16(0), In.V64i16(7), In.V128i16(14), 7));
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(In.V64i16(11), In.V64i16(18), In.V128i16(25), 1));
        Check.Result(2141, "Rdm.MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(Vector64<short>, Vector64<short>, Vector128<short>, byte)", hash);
    }

    private static void M2142()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(In.V64i16(0), In.V64i16(7), In.V64i16(14), 3));
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(In.V64i16(11), In.V64i16(18), In.V64i16(25), 1));
        Check.Result(2142, "Rdm.MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(Vector64<short>, Vector64<short>, Vector64<short>, byte)", hash);
    }

    private static void M2143()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(In.V64i32(0), In.V64i32(7), In.V128i32(14), 3));
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(In.V64i32(11), In.V64i32(18), In.V128i32(25), 1));
        Check.Result(2143, "Rdm.MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(Vector64<int>, Vector64<int>, Vector128<int>, byte)", hash);
    }

    private static void M2144()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(In.V64i32(0), In.V64i32(7), In.V64i32(14), 1));
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(In.V64i32(11), In.V64i32(18), In.V64i32(25), 1));
        Check.Result(2144, "Rdm.MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(Vector64<int>, Vector64<int>, Vector64<int>, byte)", hash);
    }

    private static void M2145()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(In.V128i16(0), In.V128i16(7), In.V128i16(14), 7));
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(In.V128i16(11), In.V128i16(18), In.V128i16(25), 1));
        Check.Result(2145, "Rdm.MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(Vector128<short>, Vector128<short>, Vector128<short>, byte)", hash);
    }

    private static void M2146()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(In.V128i16(0), In.V128i16(7), In.V64i16(14), 3));
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(In.V128i16(11), In.V128i16(18), In.V64i16(25), 1));
        Check.Result(2146, "Rdm.MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(Vector128<short>, Vector128<short>, Vector64<short>, byte)", hash);
    }

    private static void M2147()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(In.V128i32(0), In.V128i32(7), In.V128i32(14), 3));
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(In.V128i32(11), In.V128i32(18), In.V128i32(25), 1));
        Check.Result(2147, "Rdm.MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(Vector128<int>, Vector128<int>, Vector128<int>, byte)", hash);
    }

    private static void M2148()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(In.V128i32(0), In.V128i32(7), In.V64i32(14), 1));
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(In.V128i32(11), In.V128i32(18), In.V64i32(25), 1));
        Check.Result(2148, "Rdm.MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(Vector128<int>, Vector128<int>, Vector64<int>, byte)", hash);
    }

    private static void M2149()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(In.V64i16(0), In.V64i16(7), In.V128i16(14), 7));
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(In.V64i16(11), In.V64i16(18), In.V128i16(25), 1));
        Check.Result(2149, "Rdm.MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(Vector64<short>, Vector64<short>, Vector128<short>, byte)", hash);
    }

    private static void M2150()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(In.V64i16(0), In.V64i16(7), In.V64i16(14), 3));
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(In.V64i16(11), In.V64i16(18), In.V64i16(25), 1));
        Check.Result(2150, "Rdm.MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(Vector64<short>, Vector64<short>, Vector64<short>, byte)", hash);
    }

    private static void M2151()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(In.V64i32(0), In.V64i32(7), In.V128i32(14), 3));
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(In.V64i32(11), In.V64i32(18), In.V128i32(25), 1));
        Check.Result(2151, "Rdm.MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(Vector64<int>, Vector64<int>, Vector128<int>, byte)", hash);
    }

    private static void M2152()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(In.V64i32(0), In.V64i32(7), In.V64i32(14), 1));
        hash = Hash.Add(hash, Rdm.MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(In.V64i32(11), In.V64i32(18), In.V64i32(25), 1));
        Check.Result(2152, "Rdm.MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(Vector64<int>, Vector64<int>, Vector64<int>, byte)", hash);
    }

    private static void M2153()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.Arm64.MultiplyRoundedDoublingAndAddSaturateHighScalar(In.V64i16(0), In.V64i16(7), In.V64i16(14)));
        hash = Hash.Add(hash, Rdm.Arm64.MultiplyRoundedDoublingAndAddSaturateHighScalar(In.V64i16(11), In.V64i16(18), In.V64i16(25)));
        Check.Result(2153, "Rdm.Arm64.MultiplyRoundedDoublingAndAddSaturateHighScalar(Vector64<short>, Vector64<short>, Vector64<short>)", hash);
    }

    private static void M2154()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.Arm64.MultiplyRoundedDoublingAndAddSaturateHighScalar(In.V64i32(0), In.V64i32(7), In.V64i32(14)));
        hash = Hash.Add(hash, Rdm.Arm64.MultiplyRoundedDoublingAndAddSaturateHighScalar(In.V64i32(11), In.V64i32(18), In.V64i32(25)));
        Check.Result(2154, "Rdm.Arm64.MultiplyRoundedDoublingAndAddSaturateHighScalar(Vector64<int>, Vector64<int>, Vector64<int>)", hash);
    }

    private static void M2155()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.Arm64.MultiplyRoundedDoublingAndSubtractSaturateHighScalar(In.V64i16(0), In.V64i16(7), In.V64i16(14)));
        hash = Hash.Add(hash, Rdm.Arm64.MultiplyRoundedDoublingAndSubtractSaturateHighScalar(In.V64i16(11), In.V64i16(18), In.V64i16(25)));
        Check.Result(2155, "Rdm.Arm64.MultiplyRoundedDoublingAndSubtractSaturateHighScalar(Vector64<short>, Vector64<short>, Vector64<short>)", hash);
    }

    private static void M2156()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.Arm64.MultiplyRoundedDoublingAndSubtractSaturateHighScalar(In.V64i32(0), In.V64i32(7), In.V64i32(14)));
        hash = Hash.Add(hash, Rdm.Arm64.MultiplyRoundedDoublingAndSubtractSaturateHighScalar(In.V64i32(11), In.V64i32(18), In.V64i32(25)));
        Check.Result(2156, "Rdm.Arm64.MultiplyRoundedDoublingAndSubtractSaturateHighScalar(Vector64<int>, Vector64<int>, Vector64<int>)", hash);
    }

    private static void M2157()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.Arm64.MultiplyRoundedDoublingScalarBySelectedScalarAndAddSaturateHigh(In.V64i16(0), In.V64i16(7), In.V128i16(14), 7));
        hash = Hash.Add(hash, Rdm.Arm64.MultiplyRoundedDoublingScalarBySelectedScalarAndAddSaturateHigh(In.V64i16(11), In.V64i16(18), In.V128i16(25), 1));
        Check.Result(2157, "Rdm.Arm64.MultiplyRoundedDoublingScalarBySelectedScalarAndAddSaturateHigh(Vector64<short>, Vector64<short>, Vector128<short>, byte)", hash);
    }

    private static void M2158()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.Arm64.MultiplyRoundedDoublingScalarBySelectedScalarAndAddSaturateHigh(In.V64i16(0), In.V64i16(7), In.V64i16(14), 3));
        hash = Hash.Add(hash, Rdm.Arm64.MultiplyRoundedDoublingScalarBySelectedScalarAndAddSaturateHigh(In.V64i16(11), In.V64i16(18), In.V64i16(25), 1));
        Check.Result(2158, "Rdm.Arm64.MultiplyRoundedDoublingScalarBySelectedScalarAndAddSaturateHigh(Vector64<short>, Vector64<short>, Vector64<short>, byte)", hash);
    }

    private static void M2159()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.Arm64.MultiplyRoundedDoublingScalarBySelectedScalarAndAddSaturateHigh(In.V64i32(0), In.V64i32(7), In.V128i32(14), 3));
        hash = Hash.Add(hash, Rdm.Arm64.MultiplyRoundedDoublingScalarBySelectedScalarAndAddSaturateHigh(In.V64i32(11), In.V64i32(18), In.V128i32(25), 1));
        Check.Result(2159, "Rdm.Arm64.MultiplyRoundedDoublingScalarBySelectedScalarAndAddSaturateHigh(Vector64<int>, Vector64<int>, Vector128<int>, byte)", hash);
    }

    private static void M2160()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.Arm64.MultiplyRoundedDoublingScalarBySelectedScalarAndAddSaturateHigh(In.V64i32(0), In.V64i32(7), In.V64i32(14), 1));
        hash = Hash.Add(hash, Rdm.Arm64.MultiplyRoundedDoublingScalarBySelectedScalarAndAddSaturateHigh(In.V64i32(11), In.V64i32(18), In.V64i32(25), 1));
        Check.Result(2160, "Rdm.Arm64.MultiplyRoundedDoublingScalarBySelectedScalarAndAddSaturateHigh(Vector64<int>, Vector64<int>, Vector64<int>, byte)", hash);
    }

    private static void M2161()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.Arm64.MultiplyRoundedDoublingScalarBySelectedScalarAndSubtractSaturateHigh(In.V64i16(0), In.V64i16(7), In.V128i16(14), 7));
        hash = Hash.Add(hash, Rdm.Arm64.MultiplyRoundedDoublingScalarBySelectedScalarAndSubtractSaturateHigh(In.V64i16(11), In.V64i16(18), In.V128i16(25), 1));
        Check.Result(2161, "Rdm.Arm64.MultiplyRoundedDoublingScalarBySelectedScalarAndSubtractSaturateHigh(Vector64<short>, Vector64<short>, Vector128<short>, byte)", hash);
    }

    private static void M2162()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.Arm64.MultiplyRoundedDoublingScalarBySelectedScalarAndSubtractSaturateHigh(In.V64i16(0), In.V64i16(7), In.V64i16(14), 3));
        hash = Hash.Add(hash, Rdm.Arm64.MultiplyRoundedDoublingScalarBySelectedScalarAndSubtractSaturateHigh(In.V64i16(11), In.V64i16(18), In.V64i16(25), 1));
        Check.Result(2162, "Rdm.Arm64.MultiplyRoundedDoublingScalarBySelectedScalarAndSubtractSaturateHigh(Vector64<short>, Vector64<short>, Vector64<short>, byte)", hash);
    }

    private static void M2163()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.Arm64.MultiplyRoundedDoublingScalarBySelectedScalarAndSubtractSaturateHigh(In.V64i32(0), In.V64i32(7), In.V128i32(14), 3));
        hash = Hash.Add(hash, Rdm.Arm64.MultiplyRoundedDoublingScalarBySelectedScalarAndSubtractSaturateHigh(In.V64i32(11), In.V64i32(18), In.V128i32(25), 1));
        Check.Result(2163, "Rdm.Arm64.MultiplyRoundedDoublingScalarBySelectedScalarAndSubtractSaturateHigh(Vector64<int>, Vector64<int>, Vector128<int>, byte)", hash);
    }

    private static void M2164()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Rdm.Arm64.MultiplyRoundedDoublingScalarBySelectedScalarAndSubtractSaturateHigh(In.V64i32(0), In.V64i32(7), In.V64i32(14), 1));
        hash = Hash.Add(hash, Rdm.Arm64.MultiplyRoundedDoublingScalarBySelectedScalarAndSubtractSaturateHigh(In.V64i32(11), In.V64i32(18), In.V64i32(25), 1));
        Check.Result(2164, "Rdm.Arm64.MultiplyRoundedDoublingScalarBySelectedScalarAndSubtractSaturateHigh(Vector64<int>, Vector64<int>, Vector64<int>, byte)", hash);
    }
}

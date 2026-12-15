using CS2X.Core.Platforms;

namespace CS2X.Emitter.C;

// The instruction sets of the vector types.
//
// Each of the five vector types of the core library has an instruction set of x64 processors
// it is computed with (CEmitterOptions.SimdVector and the four after it, "cs2x --simd-vector256
// avx2"): none, which is plain C and the default, SSE2, SSE4.2, AVX2 or AVX-512. The set is a
// number from 0 to 4, and the native runtime (cs2x_vectors.h) reads the number of each type
// from a macro (CS2X_SIMD_VECTOR256=3 for Vector256<T> on AVX2).
//
// A level of x64 processors ("cs2x --simd-level x86-64-v3") is a preset for those five: it is
// the set of every type that was not given one of its own, and nothing else. "cs2x --no-simd"
// is the master switch that takes the level and every set away. Both are done when the
// options are complete (CEmitterOptions.ApplyNoSimd and ApplySimdLevel), and nothing here knows
// of either: what comes after sees the five sets.
//
// The C compiler may use the instructions of the highest set a vector type of the program has,
// for the whole program (CBuilder.SimdSetOptions). Nothing checks that the processor a program
// runs on has them: a program runs on the processors it was built for.
//
// The generated C does not change with any of this: it names the vector types and calls their
// functions. The macros are defined for the vector types the program uses that have a set, and
// a build without an option defines none: a type without a macro is plain C (cs2x_vectors.h).
public sealed partial class CEmitter
{
    public const string SimdLevelOption = "--simd-level";

    /// <summary>The name of a level, as "cs2x --simd-level" takes it.</summary>
    public static string SimdLevelName(CSimdLevel level) => level == CSimdLevel.None ? "none" : "x86-64-v" + ((int)level).ToString(System.Globalization.CultureInfo.InvariantCulture);

    public static IReadOnlyList<string> SimdLevelNames { get; } = Enum.GetValues<CSimdLevel>().Select(SimdLevelName).ToArray();

    public static CSimdLevel? ParseSimdLevel(string name)
    {
        foreach (CSimdLevel level in Enum.GetValues<CSimdLevel>())
        {
            if (string.Equals(name, SimdLevelName(level), StringComparison.OrdinalIgnoreCase)) return level;
        }
        return null;
    }

    /// <summary>The name of an instruction set, as "cs2x --simd-vector" and the options named after it take it.</summary>
    public static string SimdSetName(CSimdSet set) => set switch
    {
        CSimdSet.None => "none",
        CSimdSet.Sse2 => "sse2",
        CSimdSet.Sse42 => "sse4.2",
        CSimdSet.Avx2 => "avx2",
        _ => "avx512"
    };

    /// <summary>The name of an instruction set as its maker writes it, for a comment.</summary>
    private static string SimdSetTitle(CSimdSet set) => set switch
    {
        CSimdSet.None => "plain C",
        CSimdSet.Sse2 => "SSE2",
        CSimdSet.Sse42 => "SSE4.2",
        CSimdSet.Avx2 => "AVX2",
        _ => "AVX-512"
    };

    public static IReadOnlyList<string> SimdSetNames { get; } = Enum.GetValues<CSimdSet>().Select(SimdSetName).ToArray();

    public static CSimdSet? ParseSimdSet(string name)
    {
        foreach (CSimdSet set in Enum.GetValues<CSimdSet>())
        {
            if (string.Equals(name, SimdSetName(set), StringComparison.OrdinalIgnoreCase)) return set;
        }
        return null;
    }

    /// <summary>
    /// A vector type that can be given an instruction set: the option of cs2x for it, the type
    /// as C# names it, the native feature a program that uses the type has (CS2X.CoreLib.C.csproj),
    /// the macro cs2x_vectors.h reads the number of its set from, and the set of the type in
    /// the options (null where the type has the one of the level, until the level is applied).
    /// </summary>
    public sealed record SimdVectorType(string Option, string Name, string Feature, string Define, Func<CEmitterOptions, CSimdSet?> Given, Action<CEmitterOptions, CSimdSet> Give);

    public static IReadOnlyList<SimdVectorType> SimdVectorTypes { get; } = new[]
    {
        new SimdVectorType("--simd-vector", "Vector<T>", "vectors-t", "CS2X_SIMD_VECTOR", options => options.SimdVector, (options, set) => options.SimdVector = set),
        new SimdVectorType("--simd-vector64", "Vector64<T>", "vectors-64", "CS2X_SIMD_VECTOR64", options => options.SimdVector64, (options, set) => options.SimdVector64 = set),
        new SimdVectorType("--simd-vector128", "Vector128<T>", "vectors-128", "CS2X_SIMD_VECTOR128", options => options.SimdVector128, (options, set) => options.SimdVector128 = set),
        new SimdVectorType("--simd-vector256", "Vector256<T>", "vectors-256", "CS2X_SIMD_VECTOR256", options => options.SimdVector256, (options, set) => options.SimdVector256 = set),
        new SimdVectorType("--simd-vector512", "Vector512<T>", "vectors-512", "CS2X_SIMD_VECTOR512", options => options.SimdVector512, (options, set) => options.SimdVector512 = set)
    };

    /// <summary>
    /// Why the level and the instruction sets of the options cannot be built for the platform,
    /// or null when they can. They are a matter of x64 processors, so a level or a set that
    /// asks for SIMD is an error for another processor and for a hosted platform; "none" asks
    /// for nothing and is no error anywhere. It holds before and after the level is applied.
    /// </summary>
    public static string? SimdProblem(CEmitterOptions options, Platform platform)
    {
        // The message names what was asked for: the level where there is one, and the first type with a set without it.
        if (options.SimdLevel != CSimdLevel.None) return NotForX64(SimdLevelOption, platform);
        SimdVectorType? asked = SimdVectorTypes.FirstOrDefault(type => (type.Given(options) ?? CSimdSet.None) != CSimdSet.None);
        return asked == null ? null : NotForX64(asked.Option, platform);
    }

    /// <summary>Why an option for x64 processors ("--simd-level", "--simd-vector256") is not one of the platform, or null when it is.</summary>
    private static string? NotForX64(string option, Platform platform)
    {
        if (platform is NativePlatform { Architecture: CpuArchitecture.X64 }) return null;
        string what = option == SimdLevelOption ? "sets the level of x64 processors a program is built for" : "gives a vector type the SIMD instructions of x64 processors";
        string where = platform is NativePlatform
            ? "is for another kind of processor"
            : "is a hosted platform, whose host decides what a program may contain";
        return $"Option '{option}' {what}, and platform '{platform.Name}' {where}. Leave the option out, or build for an x64 platform (--platform).";
    }

    /// <summary>
    /// Gives the build the instruction sets of the vector types the program uses: the macros
    /// for cs2x_vectors.h, and the highest of the sets, which is what CBuilder gives the C
    /// compiler the options for. A type that is plain C has no macro, and a set for a vector
    /// type the program does not use changes nothing.
    /// </summary>
    private void AddSimdSettings(CEmitResult result)
    {
        foreach (SimdVectorType type in SimdVectorTypes)
        {
            if (!_nativeFeatures.Contains(type.Feature)) continue;
            CSimdSet set = type.Given(_options) ?? CSimdSet.None;
            if (set == CSimdSet.None) continue;
            result.Defines.Add(type.Define + "=" + ((int)set).ToString(System.Globalization.CultureInfo.InvariantCulture));
            if (set > result.SimdSet) result.SimdSet = set;
        }
    }

    /// <summary>The instruction sets of the vector types of the program, for the comment at the top of the generated C: what was turned on, as for the other options.</summary>
    private IEnumerable<string> SimdComment()
    {
        foreach (SimdVectorType type in SimdVectorTypes)
        {
            if (type.Given(_options) is CSimdSet set && set != CSimdSet.None && _nativeFeatures.Contains(type.Feature)) yield return $"{type.Name} computed with {SimdSetTitle(set)}";
        }
    }
}

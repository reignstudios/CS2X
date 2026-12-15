using CS2X.Core.Platforms;

namespace CS2X.Emitter.C;

// The CPU level of a build and the instruction sets of the vector types.
//
// A program for an x64 platform is built for a level of x64 processors (CEmitterOptions.CpuLevel,
// "cs2x --cpu-level"). Without the option the level is "none": the program is built for
// x86-64-v1, which every x64 processor is, and no vector type is computed with SIMD. A level
// does three things.
//
//   The C compiler may use the instructions of the level for the whole program (CBuilder.LevelOptions).
//   Every vector type of the core library is computed with the SIMD instructions of the level:
//   the level is a number from 1 to 4, and the native runtime (cs2x_vectors.h) reads that number
//   for each type from a macro (CS2X_SIMD_VECTOR256=3 for Vector256<T> on AVX2).
//   The program checks at its start that the processor has the instructions and ends with a
//   message where it does not (cs2x_runtime.c, the part of the feature "cpu-level").
//
// The level is where a build starts. A vector type can be given another set than the one of the
// level (CEmitterOptions.SimdVector and the four after it, "cs2x --simd-vector256 avx2"), and
// that set is the one of the type whatever the level is. A set above the level adds its SIMD
// instructions to what the C compiler may use, and to what the program checks for. The level
// "none" gives no vector type a set: the program is built for x86-64-v1, and its vector types
// are plain C except those that were given a set.
//
// "cs2x --no-simd" turns all of it off for the vector types, the sets of single types included:
// they are plain C, no set adds instructions, and only the level is left, which is about the
// whole program. How wide a Vector<T> is still follows its set, so that a program prints the
// same with and without the option.
//
// The generated C does not change with any of this: it names the vector types and calls their
// functions. The macros are defined for the vector types the program uses that have a set, and
// a build at the default level "none" without an option for a type defines none: a type
// without a macro is plain C (cs2x_vectors.h).
public sealed partial class CEmitter
{
    public const string CpuLevelOption = "--cpu-level";

    /// <summary>Defined as the number of the level (2, 3 or 4) in a build above x86-64-v1, for the check at the start of the program.</summary>
    public const string CpuLevelDefine = "CS2X_CPU_LEVEL";

    /// <summary>Defined as the number of the highest instruction set a vector type of the program was given above the level, for the same check.</summary>
    public const string CpuSimdDefine = "CS2X_CPU_SIMD";

    /// <summary>The part of cs2x_runtime.c that checks the processor at the start of a program built above x86-64-v1.</summary>
    private const string CpuLevelFeature = "cpu-level";

    /// <summary>The name of a level, as "cs2x --cpu-level" takes it.</summary>
    public static string CpuLevelName(CCpuLevel level) => level == CCpuLevel.None ? "none" : "x86-64-v" + ((int)level).ToString(System.Globalization.CultureInfo.InvariantCulture);

    public static IReadOnlyList<string> CpuLevelNames { get; } = Enum.GetValues<CCpuLevel>().Select(CpuLevelName).ToArray();

    public static CCpuLevel? ParseCpuLevel(string name)
    {
        foreach (CCpuLevel level in Enum.GetValues<CCpuLevel>())
        {
            if (string.Equals(name, CpuLevelName(level), StringComparison.OrdinalIgnoreCase)) return level;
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
    /// the macro cs2x_vectors.h reads the number of its set from, and the set the options give
    /// the type where it is not the one of the level.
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
    /// or null when they can. They are a matter of x64 processors, so anything but the defaults
    /// is an error for another processor and for a hosted platform.
    /// </summary>
    public static string? CpuProblem(CEmitterOptions options, Platform platform)
    {
        SimdVectorType? given = SimdVectorTypes.FirstOrDefault(type => type.Given(options) != null);
        if (options.CpuLevel == CCpuLevel.None && given == null) return null;
        return NotForX64(options.CpuLevel != CCpuLevel.None ? CpuLevelOption : given!.Option, platform);
    }

    /// <summary>Why an option for x64 processors ("--cpu-level", "--simd-vector256") is not one of the platform, or null when it is.</summary>
    public static string? NotForX64(string option, Platform platform)
    {
        if (platform is NativePlatform { Architecture: CpuArchitecture.X64 }) return null;
        string what = option == CpuLevelOption ? "sets the level of x64 processors a program is built for" : "gives a vector type the SIMD instructions of x64 processors";
        string where = platform is NativePlatform
            ? "is for another kind of processor"
            : "is a hosted platform, whose host decides what a program may contain";
        return $"Option '{option}' {what}, and platform '{platform.Name}' {where}. Leave the option out, or build for an x64 platform (--platform).";
    }

    /// <summary>
    /// Gives the build its level and the instruction sets of the vector types the program uses:
    /// the macros for cs2x_vectors.h, the ones for the check at the start of the program, and
    /// what CBuilder gives the C compiler. The set of a type is the one it was given, and the
    /// one of the level without that. An option for a vector type the program does not use
    /// changes nothing, and neither does one in a build without SIMD, except that a Vector&lt;T&gt;
    /// stays as wide as its set makes it.
    /// </summary>
    private void AddCpuSettings(CEmitResult result)
    {
        int level = (int)_options.CpuLevel;

        // What the processor must have: every x64 processor has SSE2, so the level "none" is x86-64-v1 here.
        int processor = Math.Max(level, (int)CCpuLevel.V1);
        int highest = processor;
        foreach (SimdVectorType type in SimdVectorTypes)
        {
            if (!_nativeFeatures.Contains(type.Feature)) continue;
            int set = (int)(type.Given(_options) ?? (CSimdSet)level);
            if (_options.Simd) highest = Math.Max(highest, set);

            // A type without a macro is plain C. Without SIMD the set only says how wide a Vector<T> is
            // (wider than 128 bits from AVX2 on); the other types have nothing that reads it.
            bool read = _options.Simd || (type.Feature == "vectors-t" && set >= (int)CSimdSet.Avx2);
            if (set != (int)CSimdSet.None && read) result.Defines.Add(type.Define + "=" + Digit(set));
        }

        result.CpuLevel = _options.CpuLevel;
        if (processor > 1) result.Defines.Add(CpuLevelDefine + "=" + Digit(processor));
        if (highest > processor)
        {
            result.SimdSet = (CSimdSet)highest;
            result.Defines.Add(CpuSimdDefine + "=" + Digit(highest));
        }
        if (highest > 1) _nativeFeatures.Add(CpuLevelFeature);
    }

    private static string Digit(int number) => number.ToString(System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>The level and the instruction sets the options ask for, for the comment at the top of the generated C: what was turned on, as for the other options.</summary>
    private IEnumerable<string> CpuComment()
    {
        if (_options.CpuLevel != CCpuLevel.None) yield return "the CPU level " + CpuLevelName(_options.CpuLevel);
        if (!_options.Simd) yield break;
        foreach (SimdVectorType type in SimdVectorTypes)
        {
            if (type.Given(_options) is CSimdSet set && _nativeFeatures.Contains(type.Feature)) yield return $"{type.Name} computed with {SimdSetTitle(set)}";
        }
    }
}

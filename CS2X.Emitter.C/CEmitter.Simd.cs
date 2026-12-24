using CS2X.Core.Platforms;

namespace CS2X.Emitter.C;

// The instruction sets of the vector types.
//
// Each of the five vector types of the core library has an instruction set it is computed
// with (CEmitterOptions.SimdVector and the four after it, "cs2x --simd-vector256 avx2"): none,
// which is plain C and the default, SSE2, SSE4.2, AVX2 or AVX-512 of x64 processors, NEON of
// ARM64, the vector extension of 64-bit RISC-V (RVV, and RVV with registers of 256 bits), or
// SVE2 of ARM64 (the registers of NEON with the instructions of SVE).
// The set is a number from 0 to 8, and the native runtime (cs2x_vectors.h) reads the number
// of each type from a macro (CS2X_SIMD_VECTOR256=3 for Vector256<T> on AVX2). A set is one of
// a kind of processor, and a build has sets of the processor of its platform only.
//
// A level of processors ("cs2x --simd-level x86-64-v3") is a preset for those five: it is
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
    public static string SimdLevelName(CSimdLevel level) => level switch
    {
        CSimdLevel.None => "none",
        CSimdLevel.ArmV8A => "armv8-a",
        CSimdLevel.ArmV9A => "armv9-a",
        CSimdLevel.Rv64Gcv => "rv64gcv",
        CSimdLevel.Rv64GcvZvl256b => "rv64gcv_zvl256b",
        _ => "x86-64-v" + ((int)level).ToString(System.Globalization.CultureInfo.InvariantCulture)
    };

    /// <summary>The set a level gives every vector type that has none of its own: the one of its number.</summary>
    public static CSimdSet SimdLevelSet(CSimdLevel level) => (CSimdSet)(int)level;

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
        CSimdSet.Avx512 => "avx512",
        CSimdSet.Neon => "neon",
        CSimdSet.Rvv => "rvv",
        CSimdSet.Rvv256 => "rvv256",
        _ => "sve2"
    };

    /// <summary>The name of an instruction set as its maker writes it, for a comment.</summary>
    private static string SimdSetTitle(CSimdSet set) => set switch
    {
        CSimdSet.None => "plain C",
        CSimdSet.Sse2 => "SSE2",
        CSimdSet.Sse42 => "SSE4.2",
        CSimdSet.Avx2 => "AVX2",
        CSimdSet.Avx512 => "AVX-512",
        CSimdSet.Neon => "NEON",
        CSimdSet.Rvv => "RVV",
        CSimdSet.Rvv256 => "RVV of 256 bits",
        _ => "SVE2"
    };

    /// <summary>The kind of processor a set is of, or null for "none", which every processor has.</summary>
    public static CpuArchitecture? SimdSetProcessor(CSimdSet set) => set switch
    {
        CSimdSet.None => null,
        CSimdSet.Neon or CSimdSet.Sve2 => CpuArchitecture.Arm64,
        CSimdSet.Rvv or CSimdSet.Rvv256 => CpuArchitecture.RiscV64,
        _ => CpuArchitecture.X64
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
    /// or null when they can. Each is a matter of one kind of processor (x64, ARM64 or 64-bit
    /// RISC-V), so a level or a set that asks for SIMD is an error for a platform with another
    /// processor and for a hosted platform; "none" asks for nothing and is no error anywhere.
    /// It holds before and after the level is applied.
    /// </summary>
    public static string? SimdProblem(CEmitterOptions options, Platform platform)
    {
        // The message names what was asked for: the level first, and then the first type with a set that is not for the platform.
        if (NotForPlatform(SimdLevelOption, SimdLevelSet(options.SimdLevel), platform) is string level) return level;
        foreach (SimdVectorType type in SimdVectorTypes)
        {
            if (NotForPlatform(type.Option, type.Given(options) ?? CSimdSet.None, platform) is string problem) return problem;
        }
        return null;
    }

    /// <summary>Why an option with a set of one kind of processor ("--simd-level", "--simd-vector256") is not one of the platform, or null when it is.</summary>
    private static string? NotForPlatform(string option, CSimdSet set, Platform platform)
    {
        if (SimdSetProcessor(set) is not CpuArchitecture processor) return null;
        if (platform is NativePlatform native && native.Architecture == processor) return null;
        (string kind, string other) = processor switch
        {
            CpuArchitecture.Arm64 => ("ARM64", "an ARM64 platform (--platform)"),
            CpuArchitecture.RiscV64 => ("64-bit RISC-V", "a 64-bit RISC-V platform, which so far is a Linux machine with such a processor"),
            _ => ("x64", "an x64 platform (--platform)")
        };
        string what = option == SimdLevelOption ? $"sets the level of {kind} processors a program is built for" : $"gives a vector type the SIMD instructions of {kind} processors";
        string where = platform is NativePlatform
            ? "is for another kind of processor"
            : "is a hosted platform, whose host decides what a program may contain";
        return $"Option '{option}' {what}, and platform '{platform.Name}' {where}. Leave the option out, or build for {other}.";
    }

    /// <summary>
    /// Gives the build the instruction sets of the vector types the program uses: the macros
    /// for cs2x_vectors.h, and the highest of the sets, which is what CBuilder gives the C
    /// compiler the options for (the sets of a build are of one processor, and among those of
    /// one processor a higher number has the instructions of the lower ones). A type that is
    /// plain C has no macro, and a set for a vector type the program does not use changes nothing.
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

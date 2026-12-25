using CS2X.Core.Platforms;

namespace CS2X.Emitter.C;

// The SIMD options: a level, the instruction sets of the vector types, and the extensions.
// They have the names and the meaning of the options of IL2X, so that one command line builds
// with both.
//
// A level of processors ("cs2x --simd-level x86-64-v3") is the instructions the whole program is
// built for: four of x64, two of ARM64 and one of 64-bit RISC-V, under the names the C compilers
// have for them. A level has only what its specification requires of every processor of the
// level. What a processor of the level may lack is an extension
// ("cs2x --simd-extension aes,pclmulqdq"): it is on only when it is named, it needs its level
// in the build and never raises it, and the C compiler may then use its instructions as well
// (SimdExtensions is the table).
//
// Each of the five vector types of the core library has an instruction set it is computed with
// ("cs2x --simd-vector vector256=avx2"): software, which is plain C, SSE2, SSE4.2, AVX2 or
// AVX-512 of x64 processors, NEON of ARM64, or the vector extension of 64-bit RISC-V (RVV, and
// RVV with registers of 256 bits in a build with the extension "zvl256b"). A type that is not
// named has what the level gives it (CEmitterOptions.ApplySimdLevel). A set that is named above
// the level raises the level the program is built for (CEmitterOptions.SimdBuildLevel), and a
// set below it takes instructions from that type alone. The set is a number from 0 to 7, and
// the native runtime (cs2x_vectors.h) reads the number of each type from a macro
// (CS2X_SIMD_VECTOR256=3 for Vector256<T> on AVX2).
//
// "cs2x --no-simd" is the master switch that takes the level, every set and every extension
// away (CEmitterOptions.ApplyNoSimd).
//
// The C compiler is given the instructions of the build level and of the extensions for the
// whole program (CBuilder.SimdOptions), whether the program has vector types or not: a program
// runs on the processors it was built for. Two things a processor of the level cannot be
// trusted with are asked of it when the program starts (cs2x_runtime.c): the width of the
// registers of SVE and of the vector extension of RISC-V.
//
// The generated C does not change with any of this: it names the vector types and calls their
// functions. The macros are defined for the vector types the program uses that have a set, and
// a build without an option defines none: a type without a macro is plain C (cs2x_vectors.h).
public sealed partial class CEmitter
{
    public const string SimdLevelOption = "--simd-level";
    public const string SimdVectorOption = "--simd-vector";
    public const string SimdExtensionOption = "--simd-extension";

    /// <summary>The name of a level, as "cs2x --simd-level" takes it.</summary>
    public static string SimdLevelName(CSimdLevel level) => level switch
    {
        CSimdLevel.None => "none",
        CSimdLevel.ArmV8A => "armv8-a",
        CSimdLevel.ArmV9A => "armv9-a",
        CSimdLevel.Rv64Gcv => "rv64gcv",
        _ => "x86-64-v" + ((int)level).ToString(System.Globalization.CultureInfo.InvariantCulture)
    };

    /// <summary>The kind of processor a level is of, or null for "none", which every processor has.</summary>
    public static CpuArchitecture? SimdLevelProcessor(CSimdLevel level) => level switch
    {
        CSimdLevel.None => null,
        CSimdLevel.ArmV8A or CSimdLevel.ArmV9A => CpuArchitecture.Arm64,
        CSimdLevel.Rv64Gcv => CpuArchitecture.RiscV64,
        _ => CpuArchitecture.X64
    };

    public static IReadOnlyList<string> SimdLevelNames { get; } = Enum.GetValues<CSimdLevel>().Select(SimdLevelName).ToArray();

    public static CSimdLevel? ParseSimdLevel(string name)
    {
        foreach (CSimdLevel level in Enum.GetValues<CSimdLevel>())
        {
            if (string.Equals(name, SimdLevelName(level), StringComparison.OrdinalIgnoreCase)) return level;
        }
        return null;
    }

    /// <summary>The name of an instruction set, as "cs2x --simd-vector" takes it behind the type.</summary>
    public static string SimdSetName(CSimdSet set) => set switch
    {
        CSimdSet.Software => "software",
        CSimdSet.Sse2 => "sse2",
        CSimdSet.Sse42 => "sse4.2",
        CSimdSet.Avx2 => "avx2",
        CSimdSet.Avx512 => "avx512",
        CSimdSet.Neon => "neon",
        CSimdSet.Rvv => "rvv",
        _ => "rvv256"
    };

    /// <summary>The name of an instruction set as its maker writes it, for a comment.</summary>
    private static string SimdSetTitle(CSimdSet set) => set switch
    {
        CSimdSet.Software => "plain C",
        CSimdSet.Sse2 => "SSE2",
        CSimdSet.Sse42 => "SSE4.2",
        CSimdSet.Avx2 => "AVX2",
        CSimdSet.Avx512 => "AVX-512",
        CSimdSet.Neon => "NEON",
        CSimdSet.Rvv => "RVV",
        _ => "RVV of 256 bits"
    };

    /// <summary>The kind of processor a set is of, or null for "software", which every processor has.</summary>
    public static CpuArchitecture? SimdSetProcessor(CSimdSet set) => set switch
    {
        CSimdSet.Software => null,
        CSimdSet.Neon => CpuArchitecture.Arm64,
        CSimdSet.Rvv or CSimdSet.Rvv256 => CpuArchitecture.RiscV64,
        _ => CpuArchitecture.X64
    };

    /// <summary>The lowest level that has a set: the one a build is raised to when a vector type is put on the set (CEmitterOptions.SimdBuildLevel).</summary>
    public static CSimdLevel SimdSetLevel(CSimdSet set) => set switch
    {
        CSimdSet.Software => CSimdLevel.None,
        CSimdSet.Sse2 => CSimdLevel.V1,
        CSimdSet.Sse42 => CSimdLevel.V2,
        CSimdSet.Avx2 => CSimdLevel.V3,
        CSimdSet.Avx512 => CSimdLevel.V4,
        CSimdSet.Neon => CSimdLevel.ArmV8A,
        _ => CSimdLevel.Rv64Gcv
    };

    /// <summary>How wide the registers of a set are, in bits; 0 for "software".</summary>
    public static int SimdSetBits(CSimdSet set) => set switch
    {
        CSimdSet.Software => 0,
        CSimdSet.Avx2 or CSimdSet.Rvv256 => 256,
        CSimdSet.Avx512 => 512,
        _ => 128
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
    /// A vector type that can be put on an instruction set: its name in "cs2x --simd-vector"
    /// ("vector256"), the type as C# names it, how wide the widest registers are that it can
    /// be computed with, the native feature a program that uses the type has
    /// (CS2X.CoreLib.C.csproj), the macro cs2x_vectors.h reads the number of its set from, and
    /// the set of the type in the options (null where the type has what the level gives it,
    /// until the level is applied).
    /// </summary>
    public sealed record SimdVectorType(string Key, string Name, int Bits, string Feature, string Define, Func<CEmitterOptions, CSimdSet?> Given, Action<CEmitterOptions, CSimdSet> Give);

    /// <summary>
    /// The five vector types, in the order of their macros in a build. A Vector64 and a Vector128
    /// are computed with registers of 128 bits, a Vector256 with ones of up to 256, and a
    /// Vector512 and a Vector&lt;T&gt; with ones of up to 512 (a Vector&lt;T&gt; is as wide as the
    /// registers of its set).
    /// </summary>
    public static IReadOnlyList<SimdVectorType> SimdVectorTypes { get; } = new[]
    {
        new SimdVectorType("vector", "Vector<T>", 512, "vectors-t", "CS2X_SIMD_VECTOR", options => options.SimdVector, (options, set) => options.SimdVector = set),
        new SimdVectorType("vector64", "Vector64<T>", 128, "vectors-64", "CS2X_SIMD_VECTOR64", options => options.SimdVector64, (options, set) => options.SimdVector64 = set),
        new SimdVectorType("vector128", "Vector128<T>", 128, "vectors-128", "CS2X_SIMD_VECTOR128", options => options.SimdVector128, (options, set) => options.SimdVector128 = set),
        new SimdVectorType("vector256", "Vector256<T>", 256, "vectors-256", "CS2X_SIMD_VECTOR256", options => options.SimdVector256, (options, set) => options.SimdVector256 = set),
        new SimdVectorType("vector512", "Vector512<T>", 512, "vectors-512", "CS2X_SIMD_VECTOR512", options => options.SimdVector512, (options, set) => options.SimdVector512 = set)
    };

    /// <summary>The names of the vector types as "cs2x --simd-vector" takes them, in the order the help and the messages list them.</summary>
    public static IReadOnlyList<string> SimdVectorTypeNames { get; } = new[] { "vector64", "vector128", "vector256", "vector512", "vector" };

    public static SimdVectorType? ParseSimdVectorType(string name)
    {
        return SimdVectorTypes.FirstOrDefault(type => string.Equals(name, type.Key, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>The sets a vector type takes: every set whose registers are no wider than the widest the type is computed with.</summary>
    public static IReadOnlyList<CSimdSet> SimdSetsOf(SimdVectorType type)
    {
        return Enum.GetValues<CSimdSet>().Where(set => SimdSetBits(set) <= type.Bits).ToArray();
    }

    /// <summary>
    /// Reads the value of "cs2x --simd-vector": one or more "type=set", with commas between
    /// them ("vector256=avx2,vector128=sse2"). Null with the problem for a value that is not
    /// of that form, for a type or a set that does not exist, and for a set whose registers
    /// are wider than the type. Whether the platform has the set is for
    /// <see cref="SimdProblem"/> to say, and whether a type was named before for the caller.
    /// </summary>
    public static IReadOnlyList<(SimdVectorType Type, CSimdSet Set)>? ParseSimdVectorChoices(string text, out string? problem)
    {
        var choices = new List<(SimdVectorType, CSimdSet)>();
        problem = null;
        foreach (string part in text.Split(','))
        {
            string entry = part.Trim();
            int separator = entry.IndexOf('=');
            if (separator <= 0 || separator == entry.Length - 1)
            {
                problem = $"'{entry}' does not put a vector type on an instruction set. It is {SimdVectorOption} <type>=<set>[,<type>=<set>...], with the types {string.Join(", ", SimdVectorTypeNames)} and the sets {string.Join(", ", SimdSetNames)}.";
                return null;
            }
            string typeName = entry.Substring(0, separator).Trim(), setName = entry.Substring(separator + 1).Trim();
            if (ParseSimdVectorType(typeName) is not SimdVectorType type)
            {
                problem = $"Unknown vector type '{typeName}'. It is {SimdVectorOption} <type>=<set> with the type {string.Join(", ", SimdVectorTypeNames)}.";
                return null;
            }
            if (ParseSimdSet(setName) is not CSimdSet set)
            {
                problem = $"Unknown instruction set '{setName}'. It is {SimdVectorOption} <type>=<set> with the set {string.Join(", ", SimdSetNames)}.";
                return null;
            }
            if (TooWide(type, set) is string wide)
            {
                problem = wide;
                return null;
            }
            choices.Add((type, set));
        }
        return choices;
    }

    /// <summary>Why a vector type cannot be put on a set whose registers are wider than the type is computed with, or null.</summary>
    private static string? TooWide(SimdVectorType type, CSimdSet set)
    {
        if (SimdSetBits(set) <= type.Bits) return null;
        CpuArchitecture? processor = SimdSetProcessor(set);
        string[] takes = SimdSetsOf(type).Where(other => other == CSimdSet.Software || SimdSetProcessor(other) == processor).Select(SimdSetName).ToArray();
        string list = takes.Length == 1 ? takes[0] : string.Join(", ", takes.Take(takes.Length - 1)) + " or " + takes[takes.Length - 1];
        return $"'{type.Key}={SimdSetName(set)}': the registers of {SimdSetName(set)} are wider than {type.Name} is computed with, which takes {list}.";
    }

    /// <summary>
    /// An extension ("cs2x --simd-extension"): its name, the kind of processor it is of, the
    /// level it needs in the build, and the extensions a build with it has as well, because
    /// every processor with the one has the others and the C compilers switch them on with it.
    /// </summary>
    public sealed record SimdExtension(string Name, CpuArchitecture Processor, CSimdLevel Level, params string[] Brings);

    /// <summary>
    /// The extensions, under the names IL2X has for them. A name can be one of two kinds of
    /// processor ("aes", "sha", "sm4"): the platform of the build says which it is.
    ///
    /// So far an extension lets the C compiler use its instructions in the whole program and
    /// nothing else, because the core library has no intrinsics classes yet. Two change what a
    /// program does: "zvl256b" puts Vector256 and Vector&lt;T&gt; on registers of 256 bits
    /// (CEmitterOptions.ApplySimdLevel), and an extension with SVE gives the vector types the
    /// division of integers of SVE (cs2x_vectors.h).
    /// </summary>
    public static IReadOnlyList<SimdExtension> SimdExtensions { get; } = new[]
    {
        // x64
        new SimdExtension("aes", CpuArchitecture.X64, CSimdLevel.V1),
        new SimdExtension("pclmulqdq", CpuArchitecture.X64, CSimdLevel.V1),
        new SimdExtension("gfni", CpuArchitecture.X64, CSimdLevel.V2),
        new SimdExtension("avxvnni", CpuArchitecture.X64, CSimdLevel.V3),
        new SimdExtension("vpclmulqdq", CpuArchitecture.X64, CSimdLevel.V3, "pclmulqdq"),
        new SimdExtension("avx512vbmi", CpuArchitecture.X64, CSimdLevel.V4),
        new SimdExtension("avx512vbmi2", CpuArchitecture.X64, CSimdLevel.V4, "avx512vbmi"),
        new SimdExtension("avx512vnni", CpuArchitecture.X64, CSimdLevel.V4),
        new SimdExtension("avxvnniint8", CpuArchitecture.X64, CSimdLevel.V3),
        new SimdExtension("avxvnniint16", CpuArchitecture.X64, CSimdLevel.V3),
        new SimdExtension("serialize", CpuArchitecture.X64, CSimdLevel.V1),
        new SimdExtension("sha", CpuArchitecture.X64, CSimdLevel.V1),
        new SimdExtension("vaes", CpuArchitecture.X64, CSimdLevel.V3, "aes"),
        new SimdExtension("avx512ifma", CpuArchitecture.X64, CSimdLevel.V4),
        new SimdExtension("avx512bitalg", CpuArchitecture.X64, CSimdLevel.V4),
        new SimdExtension("avx512vpopcntdq", CpuArchitecture.X64, CSimdLevel.V4),
        new SimdExtension("avx512vp2intersect", CpuArchitecture.X64, CSimdLevel.V4),
        new SimdExtension("avx512bf16", CpuArchitecture.X64, CSimdLevel.V4),
        new SimdExtension("avxifma", CpuArchitecture.X64, CSimdLevel.V3),
        new SimdExtension("avxneconvert", CpuArchitecture.X64, CSimdLevel.V3),
        new SimdExtension("sha512", CpuArchitecture.X64, CSimdLevel.V3),
        new SimdExtension("sm3", CpuArchitecture.X64, CSimdLevel.V3),
        new SimdExtension("sm4", CpuArchitecture.X64, CSimdLevel.V3),

        // ARM64
        new SimdExtension("aes", CpuArchitecture.Arm64, CSimdLevel.ArmV8A),
        new SimdExtension("crc32", CpuArchitecture.Arm64, CSimdLevel.ArmV8A),
        new SimdExtension("dp", CpuArchitecture.Arm64, CSimdLevel.ArmV8A),
        new SimdExtension("sha", CpuArchitecture.Arm64, CSimdLevel.ArmV8A),
        new SimdExtension("rdm", CpuArchitecture.Arm64, CSimdLevel.ArmV8A),
        new SimdExtension("sha3", CpuArchitecture.Arm64, CSimdLevel.ArmV8A),
        new SimdExtension("sm4", CpuArchitecture.Arm64, CSimdLevel.ArmV8A),
        new SimdExtension("sve", CpuArchitecture.Arm64, CSimdLevel.ArmV8A),
        new SimdExtension("sve2", CpuArchitecture.Arm64, CSimdLevel.ArmV8A, "sve"),
        new SimdExtension("svesha3", CpuArchitecture.Arm64, CSimdLevel.ArmV8A, "sve", "sve2"),
        new SimdExtension("svesm4", CpuArchitecture.Arm64, CSimdLevel.ArmV8A, "sve", "sve2"),
        new SimdExtension("i8mm", CpuArchitecture.Arm64, CSimdLevel.ArmV8A),
        new SimdExtension("bf16", CpuArchitecture.Arm64, CSimdLevel.ArmV8A),
        new SimdExtension("fcma", CpuArchitecture.Arm64, CSimdLevel.ArmV8A),
        new SimdExtension("jscvt", CpuArchitecture.Arm64, CSimdLevel.ArmV8A),
        new SimdExtension("frintts", CpuArchitecture.Arm64, CSimdLevel.ArmV8A),
        new SimdExtension("lut", CpuArchitecture.Arm64, CSimdLevel.ArmV8A),
        new SimdExtension("faminmax", CpuArchitecture.Arm64, CSimdLevel.ArmV8A),
        new SimdExtension("sveaes", CpuArchitecture.Arm64, CSimdLevel.ArmV8A, "sve", "sve2"),
        new SimdExtension("svepmull128", CpuArchitecture.Arm64, CSimdLevel.ArmV8A, "sve", "sve2", "sveaes"),
        new SimdExtension("svebitperm", CpuArchitecture.Arm64, CSimdLevel.ArmV8A, "sve", "sve2"),
        new SimdExtension("sme2", CpuArchitecture.Arm64, CSimdLevel.ArmV8A),
        new SimdExtension("smef64f64", CpuArchitecture.Arm64, CSimdLevel.ArmV8A, "sme2"),
        new SimdExtension("fp16", CpuArchitecture.Arm64, CSimdLevel.ArmV8A),
        new SimdExtension("fp16fml", CpuArchitecture.Arm64, CSimdLevel.ArmV8A, "fp16"),

        // 64-bit RISC-V
        new SimdExtension("zba", CpuArchitecture.RiscV64, CSimdLevel.Rv64Gcv),
        new SimdExtension("zbb", CpuArchitecture.RiscV64, CSimdLevel.Rv64Gcv),
        new SimdExtension("zbc", CpuArchitecture.RiscV64, CSimdLevel.Rv64Gcv),
        new SimdExtension("zbs", CpuArchitecture.RiscV64, CSimdLevel.Rv64Gcv),
        new SimdExtension("zvl256b", CpuArchitecture.RiscV64, CSimdLevel.Rv64Gcv)
    };

    /// <summary>The names of the extensions, each once, in the order of the table.</summary>
    public static IReadOnlyList<string> SimdExtensionNames { get; } = SimdExtensions.Select(extension => extension.Name).Distinct().ToArray();

    /// <summary>The extension of a name for a kind of processor, or null.</summary>
    public static SimdExtension? FindSimdExtension(string name, CpuArchitecture processor)
    {
        return SimdExtensions.FirstOrDefault(extension => extension.Processor == processor && string.Equals(extension.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Reads the value of "cs2x --simd-extension": one or more names with commas between them,
    /// in lower case. Null with the problem for an empty name and for one that is no extension
    /// of any processor. Whether the build can have an extension is for <see cref="SimdProblem"/>
    /// to say.
    /// </summary>
    public static IReadOnlyList<string>? ParseSimdExtensions(string text, out string? problem)
    {
        var names = new List<string>();
        problem = null;
        foreach (string part in text.Split(','))
        {
            string name = part.Trim().ToLowerInvariant();
            if (name.Length == 0 || !SimdExtensionNames.Contains(name))
            {
                string hint = ParseSimdLevel(name) != null ? $" '{name}' is a SIMD level, which {SimdLevelOption} takes." : "";
                problem = $"Unknown SIMD extension '{part.Trim()}'.{hint} It is {SimdExtensionOption} <name>[,<name>...] with the names {string.Join(", ", SimdExtensionNames)}.";
                return null;
            }
            names.Add(name);
        }
        return names;
    }

    /// <summary>
    /// The extensions a build for a kind of processor has: the ones that were named and the
    /// ones those bring, each once, in the order of the table. Names that are no extension of
    /// the processor are left out (<see cref="SimdProblem"/> refuses them).
    /// </summary>
    public static IReadOnlyList<string> SimdExtensionsOf(IEnumerable<string> named, CpuArchitecture processor)
    {
        var has = new HashSet<string>(StringComparer.Ordinal);
        void Add(string name)
        {
            if (FindSimdExtension(name, processor) is not SimdExtension extension || !has.Add(extension.Name)) return;
            foreach (string other in extension.Brings) Add(other);
        }
        foreach (string name in named) Add(name);
        return SimdExtensions.Where(extension => extension.Processor == processor && has.Contains(extension.Name)).Select(extension => extension.Name).ToArray();
    }

    /// <summary>What a kind of processor is called in a message, and the platforms that have it.</summary>
    private static (string Kind, string Platforms) SimdProcessorWords(CpuArchitecture processor) => processor switch
    {
        CpuArchitecture.Arm64 => ("ARM64", "a platform on ARM64 (--arch arm64)"),
        CpuArchitecture.RiscV64 => ("64-bit RISC-V", "a platform on 64-bit RISC-V (--arch riscv64), which so far is Linux"),
        _ => ("x64", "a platform on x64 (--arch x64)")
    };

    /// <summary>
    /// Why the level, the instruction sets and the extensions of the options cannot be built
    /// for the platform, or null when they can. Each is a matter of one kind of processor (x64,
    /// ARM64 or 64-bit RISC-V), so a level, a set or an extension is an error for a platform
    /// with another processor and for a hosted platform; "none" and "software" ask for nothing
    /// and are no error anywhere. A set has to fit its vector type, the 256 bits of RISC-V are
    /// a build with the extension "zvl256b", and an extension needs its level in the build
    /// level, is named once, and is for the systems that can run it. A build with AVX is not
    /// for a Windows before Windows 7. It holds before and after the level is applied.
    /// </summary>
    public static string? SimdProblem(CEmitterOptions options, Platform platform)
    {
        // The message names what was asked for: the level first, and then the first type with a set that is not for the platform.
        if (SimdLevelProcessor(options.SimdLevel) is CpuArchitecture ofLevel && NotForPlatform(SimdLevelOption, ofLevel, platform) is string level) return level;
        foreach (SimdVectorType type in SimdVectorTypes)
        {
            CSimdSet set = type.Given(options) ?? CSimdSet.Software;
            if (SimdSetProcessor(set) is CpuArchitecture ofSet && NotForPlatform(SimdVectorOption, ofSet, platform) is string problem) return problem;
            if (TooWide(type, set) is string wide) return wide;
            if (set == CSimdSet.Rvv256 && !options.HasSimdExtension("zvl256b"))
            {
                return $"'{type.Key}=rvv256' needs {SimdExtensionOption} zvl256b: registers of 256 bits are an option of the vector extension of RISC-V, and a program is built for them only when the extension is named.";
            }
        }

        CSimdLevel build = options.SimdBuildLevel;

        // AVX needs a system that keeps the wider registers of a thread. Windows does from Windows 7 with Service Pack 1 on
        // (Microsoft: "Working with XState Context"): on an older one the instructions are refused by the processor
        // itself, and the collector of a program for it reads no such registers (cs2x_gc_portable_threads.c).
        if (build is CSimdLevel.V3 or CSimdLevel.V4 && platform is NativePlatform { OperatingSystem: OperatingSystemFamily.Windows } windows && windows.OperatingSystemVersion < new Version(6, 1))
        {
            return $"A program built for the SIMD level {SimdLevelName(build)} has AVX instructions, and platform '{platform.FullName}' is a Windows that does not keep the AVX registers of a thread: " +
                $"Windows 7 with Service Pack 1 is the first that does. Build for the level {SimdLevelName(CSimdLevel.V2)}, or for a later Windows (--platform win-7).";
        }
        var named = new HashSet<string>(StringComparer.Ordinal);
        foreach (string given in options.SimdExtensions)
        {
            string name = given.ToLowerInvariant();
            SimdExtension[] rows = SimdExtensions.Where(row => row.Name == name).ToArray();
            if (rows.Length == 0) return $"Unknown SIMD extension '{given}'. It is {SimdExtensionOption} <name>[,<name>...] with the names {string.Join(", ", SimdExtensionNames)}.";
            SimdExtension? extension = platform is NativePlatform native ? rows.FirstOrDefault(row => row.Processor == native.Architecture) : null;
            if (extension == null)
            {
                string kinds = string.Join(" and ", rows.Select(row => SimdProcessorWords(row.Processor).Kind));
                string where = platform is NativePlatform ? "is for another kind of processor" : "is a hosted platform, whose host decides what a program may contain";
                return $"The SIMD extension '{name}' ({SimdExtensionOption}) is one of {kinds} processors, and platform '{platform.FullName}' {where}. Leave it out, or build for {SimdProcessorWords(rows[0].Processor).Platforms}.";
            }
            if (!named.Add(name)) return $"The SIMD extension '{name}' is named more than once ({SimdExtensionOption}).";
            if (SimdLevelProcessor(build) != extension.Processor || build < extension.Level)
            {
                return $"The SIMD extension '{name}' needs the level {SimdLevelName(extension.Level)}, and the program is built for the level {SimdLevelName(build)}. Name the level ({SimdLevelOption} {SimdLevelName(extension.Level)}): an extension never raises it.";
            }
        }

        if (platform is NativePlatform { Architecture: CpuArchitecture.Arm64 } arm)
        {
            IReadOnlyList<string> has = SimdExtensionsOf(named, CpuArchitecture.Arm64);
            bool sve = has.Contains("sve"), sme = has.Contains("sme2");
            if (sve && arm.OperatingSystem is not (OperatingSystemFamily.Linux or OperatingSystemFamily.Windows))
            {
                return $"SVE (the SIMD extensions sve, sve2, svesha3, svesm4, sveaes, svepmull128 and svebitperm) is for Linux and Windows, and platform '{platform.FullName}' is neither: no processor of Apple has SVE.";
            }
            if (has.Contains("sm4") && arm.OperatingSystem == OperatingSystemFamily.MacOS)
            {
                return $"The SIMD extension 'sm4' is not for platform '{platform.FullName}': no processor of Apple has the SM4 instructions.";
            }
            if (sme && arm.OperatingSystem == OperatingSystemFamily.Windows)
            {
                return $"SME (the SIMD extensions sme2 and smef64f64) is for macOS and Linux, and platform '{platform.FullName}' is neither.";
            }
            if (sme && sve)
            {
                return "SME (the SIMD extensions sme2 and smef64f64) is not for a build with SVE: a build with SVE is one for registers of 128 bits, and the registers of the streaming mode of SME have a width of their own.";
            }
        }
        return null;
    }

    /// <summary>Why an option for one kind of processor ("--simd-level", "--simd-vector") is not one of the platform, or null when it is.</summary>
    private static string? NotForPlatform(string option, CpuArchitecture processor, Platform platform)
    {
        if (platform is NativePlatform native && native.Architecture == processor) return null;
        (string kind, string other) = SimdProcessorWords(processor);
        string what = option == SimdLevelOption ? $"sets the level of {kind} processors a program is built for" : $"gives a vector type the SIMD instructions of {kind} processors";
        string where = platform is NativePlatform
            ? "is for another kind of processor"
            : "is a hosted platform, whose host decides what a program may contain";
        return $"Option '{option}' {what}, and platform '{platform.FullName}' {where}. Leave the option out, or build for {other}.";
    }

    /// <summary>The native features of the intrinsics classes begin with this (CS2X.CoreLib.C.csproj).</summary>
    private const string IntrinsicsFeaturePrefix = "intrinsics-";

    /// <summary>The macro the headers of the intrinsics classes read the level of the build from: the number of its CSimdLevel.</summary>
    private const string SimdLevelDefine = "CS2X_SIMD_LEVEL";

    /// <summary>The macro of an extension of the build, for the headers of the intrinsics classes: this and the name in capitals.</summary>
    private const string SimdExtensionDefinePrefix = "CS2X_SIMD_EXTENSION_";

    /// <summary>
    /// Gives the build its SIMD settings: the level the program is built for and its
    /// extensions, which is what CBuilder gives the C compiler the options for, and the macros
    /// of the vector types the program uses for cs2x_vectors.h. A type that is plain C has no
    /// macro, and a set for a vector type the program does not use is no macro either (it
    /// still counts for the build level: the option says what the program is built for).
    /// </summary>
    private void AddSimdSettings(CEmitResult result)
    {
        result.SimdLevel = _options.SimdBuildLevel;
        if (_settings.Platform is NativePlatform native) result.SimdExtensions.AddRange(SimdExtensionsOf(_options.SimdExtensions, native.Architecture));
        if (_nativeFeatures.Any(feature => feature.StartsWith(IntrinsicsFeaturePrefix, StringComparison.OrdinalIgnoreCase)))
        {
            if (result.SimdLevel != CSimdLevel.None) result.Defines.Add(SimdLevelDefine + "=" + ((int)result.SimdLevel).ToString(System.Globalization.CultureInfo.InvariantCulture));
            foreach (string extension in result.SimdExtensions) result.Defines.Add(SimdExtensionDefinePrefix + extension.ToUpperInvariant());
        }
        foreach (SimdVectorType type in SimdVectorTypes)
        {
            if (!_nativeFeatures.Contains(type.Feature)) continue;
            CSimdSet set = type.Given(_options) ?? CSimdSet.Software;
            if (set == CSimdSet.Software) continue;
            result.Defines.Add(type.Define + "=" + ((int)set).ToString(System.Globalization.CultureInfo.InvariantCulture));
        }
    }

    /// <summary>
    /// The SIMD settings of the program, for the comment at the top of the generated C: the
    /// level it is built for with its extensions, and the instruction sets of the vector types
    /// it uses. Only what was turned on, as for the other options.
    /// </summary>
    private IEnumerable<string> SimdComment()
    {
        CSimdLevel build = _options.SimdBuildLevel;
        if (build != CSimdLevel.None)
        {
            IReadOnlyList<string> extensions = _settings.Platform is NativePlatform native ? SimdExtensionsOf(_options.SimdExtensions, native.Architecture) : Array.Empty<string>();
            yield return "the SIMD level " + SimdLevelName(build) + (extensions.Count == 0 ? "" : " with " + string.Join(" and ", extensions));
        }
        foreach (SimdVectorType type in SimdVectorTypes)
        {
            if (type.Given(_options) is CSimdSet set && set != CSimdSet.Software && _nativeFeatures.Contains(type.Feature)) yield return $"{type.Name} computed with {SimdSetTitle(set)}";
        }
    }
}

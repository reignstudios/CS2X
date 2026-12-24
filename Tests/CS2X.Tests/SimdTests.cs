using CS2X.Core.Platforms;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// One way of building a program of Tests/Simd (<see cref="SimdTests"/>): what cs2x is asked for
/// (no SIMD, a SIMD level, instruction sets for vector types), and what the test does to the C
/// that no option of cs2x does.
/// </summary>
public sealed class SimdBuild
{
    public SimdBuild(string name) => Name = name;

    public string Name { get; }

    /// <summary>False is "cs2x --no-simd": cs2x is given the level and the sets of the build next to it, and nothing is left of them.</summary>
    public bool Simd { get; init; } = true;

    /// <summary>"cs2x --simd-level": "none" without it, as in cs2x, so a build that tests SIMD names its level.</summary>
    public CSimdLevel Level { get; init; } = CSimdLevel.None;

    /// <summary>"cs2x --simd-vector" and the four options after it, in the order of CEmitter.SimdVectorTypes; null where the type has the set of the level.</summary>
    public CSimdSet?[] Sets { get; init; } = new CSimdSet?[5];

    /// <summary>The default C compiled as strict C89 (CBuildOptions.Standard).</summary>
    public bool C89 { get; init; }

    /// <summary>CS2X_SIMD_TEST_INTRINSICS: GCC and Clang take the side of Visual C++.</summary>
    public bool Intrinsics { get; init; }

    /// <summary>
    /// CS2X_SIMD_TEST_GNU: a GCC older than 14 takes the side of the vector types of the compiler
    /// for RISC-V, where it otherwise gets plain C. It changes nothing for another compiler.
    /// </summary>
    public bool Gnu { get; init; }

    /// <summary>PortableGC collecting at every allocation and overwriting what it frees.</summary>
    public bool Stress { get; init; }

    /// <summary>
    /// Not something cs2x does: the test gives Vector&lt;T&gt;, Vector256&lt;T&gt; and Vector512&lt;T&gt; the
    /// set of AVX-512 by their macros, without the options of the C compiler for it. The source
    /// a build for x86-64-v4 has is then compiled for the instructions of the level of the
    /// build, and can run on this machine.
    /// </summary>
    public bool Lowered512 { get; init; }

    /// <summary>The set of each vector type as the native header sees it: none with "cs2x --no-simd", whatever the build asks for.</summary>
    public int SetOf(int type) => Lowered512 && type is 0 or 3 or 4 ? 4 : !Simd ? 0 : (int)(Sets[type] ?? (CSimdSet)(int)Level);

    /// <summary>
    /// The highest set cs2x gives a vector type in this build: the set of the level for a type
    /// without one of its own. The C compiler is given the instructions of no higher set than
    /// this (of a lower one where the program does not use the type), and a processor must have
    /// them to run the program. None with "cs2x --no-simd", whatever the level and the sets are.
    /// </summary>
    public int Requires => Simd ? Sets.Max(set => (int)(set ?? (CSimdSet)(int)Level)) : 0;

    /// <summary>True for a build every platform has: one without a level and without a set. The others are for one kind of processor only.</summary>
    public bool Everywhere => Level == CSimdLevel.None && Sets.All(set => set == null) && !Lowered512;

    /// <summary>
    /// The kind of processor the level and the sets of the build are of, or null where it names
    /// none. cs2x refuses them for a platform of another processor (also next to "--no-simd"
    /// here: the tests give a build to the machines its level is for).
    /// </summary>
    public CpuArchitecture? Processor
    {
        get
        {
            if (Lowered512) return CpuArchitecture.X64;
            foreach (CSimdSet? set in Sets.Append((CSimdSet)(int)Level))
            {
                if (set is CSimdSet given && CEmitter.SimdSetProcessor(given) is CpuArchitecture processor) return processor;
            }
            return null;
        }
    }

    /// <summary>How many bits a Vector&lt;T&gt; has in this build: as many as the registers of its set, which the number of the set says on every processor and in plain C.</summary>
    public int VectorBits => (CSimdSet)SetOf(0) switch
    {
        CSimdSet.Avx512 => 512,
        CSimdSet.Avx2 or CSimdSet.Rvv256 => 256,
        _ => 128
    };

    /// <summary>How many bits the vector type of that place in CEmitter.SimdVectorTypes has.</summary>
    public int BitsOf(int type) => type == 0 ? VectorBits : 32 << type;

    /// <summary>
    /// The bits of the registers a vector type of this build is computed in when the C is
    /// compiled with a compiler, or 0 for plain C: what cs2x_vectors.h decides
    /// (CS2X_VECTOR_REGISTER), written out a second time. The type is one SIMD register, and
    /// IsHardwareAccelerated true, when this is how wide the type is.
    ///   x64      registers of 128 bits (SSE2, SSE4.2), 256 (AVX2) or 512 (AVX-512); the
    ///            intrinsics of Visual C++ are used up to 256 bits; a Vector64&lt;T&gt; is half a
    ///            register for GCC and Clang and plain C for Visual C++.
    ///   ARM64    NEON has registers of 128 and of 64 bits; Visual C++ has no side there.
    ///   RISC-V   the compiler computes a type of any width as one vector, in a group of
    ///            registers where one is not enough; a GCC older than 14 gets plain C.
    /// </summary>
    public int Register(int type, CToolchain toolchain)
    {
        int bits = BitsOf(type);
        int set = SetOf(type);
        if (C89 || set == 0) return 0;
        bool msvc = toolchain.Kind == CCompilerKind.Msvc;
        switch (CEmitter.SimdSetProcessor((CSimdSet)set))
        {
            case CpuArchitecture.X64:
                bool intrinsics = Intrinsics || msvc;
                if (bits == 64) return intrinsics ? 0 : 64;
                return Math.Min(bits, Math.Min(intrinsics ? 256 : 512, set == 4 ? 512 : set == 3 ? 256 : 128));
            case CpuArchitecture.Arm64:
                return msvc ? 0 : Math.Min(bits, 128);
            case CpuArchitecture.RiscV64:
                return toolchain.Kind == CCompilerKind.Clang || Gnu || GccVersion(toolchain) >= 14 ? bits : 0;
            default:
                return 0;
        }
    }

    /// <summary>The first number of the version of a GCC, from the line it prints ("gcc (Ubuntu 13.2.0-23ubuntu4) 13.2.0"), or 0.</summary>
    public static int GccVersion(CToolchain toolchain)
    {
        return toolchain.Kind == CCompilerKind.Gcc ? CBuilder.GccVersion(toolchain) : 0;
    }

    public void Apply(CEmitterOptions options)
    {
        options.SimdLevel = Level;
        for (int type = 0; type < Sets.Length; type++)
        {
            if (Sets[type] is CSimdSet set) CEmitter.SimdVectorTypes[type].Give(options, set);
        }
    }

    /// <summary>True for a build that gives the C compiler macros no option of cs2x does (<see cref="Prepare"/>).</summary>
    public bool ChangesDefines => Intrinsics || Gnu || Lowered512;

    /// <summary>
    /// What the test does to the C of the build that no option of cs2x does: the macros of the
    /// tests, and the set of AVX-512 for three types without its instructions. It is done to
    /// the C once, when it is generated (TestEnvironment.Transpile): the tests of every compiler
    /// build from the same C at the same time, and none of them changes it.
    /// </summary>
    public void Prepare(CEmitResult emit)
    {
        if (Intrinsics) emit.Defines.Add(SimdTests.TestIntrinsicsDefine);
        if (Gnu) emit.Defines.Add(SimdTests.TestGnuDefine);
        if (Lowered512)
        {
            foreach (int type in new[] { 0, 3, 4 })
            {
                string define = CEmitter.SimdVectorTypes[type].Define;
                emit.Defines.RemoveAll(other => other.StartsWith(define + "=", StringComparison.Ordinal));
                emit.Defines.Add(define + "=4");
            }
        }
    }

    public override string ToString() => Name;
}

/// <summary>
/// End-to-end tests of the vector types of System.Numerics and System.Runtime.Intrinsics
/// (DOCS.md, "Vectors and SIMD"): the programs under Tests/Simd are transpiled, built with one
/// C compiler and the garbage collector of the test run, run, and their output compared with
/// expected.txt.
///
/// What a vector is in C is decided by the native header (cs2x_vectors.h), which has three
/// sides and, for each vector type, the instruction sets of the processor: five on x64 (none,
/// SSE2, SSE4.2, AVX2, AVX-512), NEON on ARM64, and the vector extension on 64-bit RISC-V
/// (RVV, and RVV of 256 bits). Every program is built in each way that takes a different part
/// of it, and must print the same in all of them:
///   none         the default build, which is "cs2x --simd-level none": every vector type in
///                plain C, on every processor. SIMD is something a build asks for, so every
///                build below that tests it names a level or a set.
///   simd         "cs2x --simd-level x86-64-v1". GCC and Clang take the side of their vector
///                types and Visual C++ the side of the intrinsics, both with SSE2.
///   no-simd      "cs2x --no-simd": the same build as "none", the plain side compiled as the C
///                standard of the platform.
///   c89          the default C compiled as strict C89 (CBuildOptions.Standard), which a legacy
///                platform is: the plain side, with its functions as ordinary functions.
///   intrinsics   the C of "simd" with CS2X_SIMD_TEST_INTRINSICS defined, which makes GCC and
///                Clang take the side of Visual C++: that side is compiled and run on a machine
///                without Visual C++.
///   stress       "simd" with PortableGC collecting at every allocation and overwriting what it
///                frees: a vector the collector moved, freed or put where a SIMD register
///                cannot be loaded from fails the test.
///   v2, v3, v4   "cs2x --simd-level x86-64-v2" and so on, alone and together with the ways above
///                (v3-no-simd, v3-c89, v3-intrinsics, v3-stress).
///   forced-...   a level with "cs2x --simd-vector256 avx2" and the like: types on a set above
///                the level (forced-up), below it (forced-down), on AVX-512 (forced-avx512), on
///                a set at the level "none" (none-forced).
///   ...-no-simd  a level or sets with "cs2x --no-simd", the master switch that leaves nothing
///                of them (v3-no-simd, v4-no-simd, forced-up-no-simd): the build "none" again,
///                which starts on every x64 processor and has a Vector&lt;T&gt; of 128 bits.
///   ...-512      the test gives the types the set of AVX-512 without its instructions
///                (SimdBuild.Lowered512), so that two things a build for x86-64-v4 has are run
///                on a machine without AVX-512: a Vector&lt;T&gt; of 512 bits in plain C, which
///                a build for x86-64-v4 has where the C is C89 (c89-512), and the halves of AVX2 that Visual C++ computes 512 bits with
///                (v3-512-intrinsics). What GCC and Clang compute 512 bits with needs the
///                instructions, so it only runs where the processor has them (v4).
///   neon...      ARM64: "cs2x --simd-level armv8-a", which is NEON for every type, alone and
///                with the ways above (neon-no-simd, neon-c89, neon-stress), with types taken
///                off it (neon-forced-down), and NEON for two types at the level "none"
///                (none-forced-neon). A Vector64&lt;T&gt; and a Vector128&lt;T&gt; are one register; a
///                Vector256&lt;T&gt; is two and a Vector512&lt;T&gt; four.
///   sve2...      ARM64 of ARMv9: "cs2x --simd-level armv9-a", which is SVE2 for every type (the
///                registers of NEON, in a program the C compiler may use SVE for), alone, with
///                "--no-simd" and the stress mode, with types on NEON or on none
///                (sve2-forced-down), and SVE2 for two types at the level "none"
///                (none-forced-sve2). Run where the processor has SVE2
///                (TestEnvironment.MachineHasSve2); built and skipped on every other ARM64
///                machine.
///   rvv...       64-bit RISC-V: "cs2x --simd-level rv64gcv" (rvv) and "rv64gcv_zvl256b"
///                (rvv256), alone, with "--no-simd" and the stress mode, with types on the
///                other set or on none (rvv-forced-up, rvv256-forced-down), and sets at the
///                level "none" (none-forced-rvv). A GCC older than 14 gets plain C from all of
///                them; rvv-gnu and rvv256-gnu make it take the side of the vector types
///                (SimdBuild.Gnu), which it computes without the instructions.
/// A build with a level or a set is for one kind of processor (SimdBuild.Processor): on another
/// it is not part of the test run, which has "none", "no-simd" and "c89" everywhere. Nothing
/// checks the processor when a program starts, so a build for more than the processor of this
/// machine has (TestEnvironment.MachineHas) is built and not run: on x64 it would crash at an
/// instruction the processor does not have, and a build for RVV of 256 bits would compute
/// wrong values in registers of 128. Its test reports as skipped once the build has
/// succeeded, never as passed; on a processor that has the instructions, the program must
/// print the same as every other build.
///
/// A Vector&lt;T&gt; is 128 bits wide, and 256 or 512 in a build that gives it AVX2 or RVV of 256
/// bits, or AVX-512 (also where the C is C89 and the type is plain C; not with "--no-simd"). A program that prints whole vectors of that type prints more of them
/// then, and has an expected-256.txt and an expected-512.txt for it (Vectors). The other
/// programs print the same at every width.
///
/// The programs are Vectors (Vector&lt;T&gt; with every element type), Fixed (Vector64&lt;T&gt;,
/// Vector128&lt;T&gt;, Vector256&lt;T&gt; and Vector512&lt;T&gt; with every element type), Geometry (Vector2,
/// Vector3, Vector4, Quaternion and Matrix4x4) and Checks (the checks of a build in the native
/// code: it fails them on purpose, so it is built with the options of its required-options.txt,
/// as the applications of Tests/Apps are). Accelerated and Registers have no expected.txt:
/// they say what a build computes its vectors with, which is what differs between the builds.
///
/// A compiler that is not installed makes its tests report as skipped, never as passed.
/// </summary>
public abstract class SimdTests
{
    public const string TestIntrinsicsDefine = "CS2X_SIMD_TEST_INTRINSICS";
    public const string TestGnuDefine = "CS2X_SIMD_TEST_GNU";

    protected abstract string Compiler { get; }

    /// <summary>True when the tests of the class are part of this test run (TheoryWhen): the tests of GCC are not on Windows.</summary>
    public static bool InThisRun => true;

    protected virtual COutputMode OutputMode => COutputMode.SingleFile;

    private static CSimdSet?[] Sets(CSimdSet? vector = null, CSimdSet? vector64 = null, CSimdSet? vector128 = null, CSimdSet? vector256 = null, CSimdSet? vector512 = null)
    {
        return new[] { vector, vector64, vector128, vector256, vector512 };
    }

    public static readonly SimdBuild[] AllBuilds =
    {
        new("none"),
        new("simd") { Level = CSimdLevel.V1 },
        new("no-simd") { Simd = false },
        new("c89") { C89 = true },
        new("intrinsics") { Level = CSimdLevel.V1, Intrinsics = true },
        new("stress") { Level = CSimdLevel.V1, Stress = true },
        new("v2") { Level = CSimdLevel.V2 },
        new("v2-intrinsics") { Level = CSimdLevel.V2, Intrinsics = true },
        new("v3") { Level = CSimdLevel.V3 },
        new("v3-no-simd") { Level = CSimdLevel.V3, Simd = false },
        new("v3-c89") { Level = CSimdLevel.V3, C89 = true },
        new("v3-intrinsics") { Level = CSimdLevel.V3, Intrinsics = true },
        new("v3-stress") { Level = CSimdLevel.V3, Stress = true },
        new("v4") { Level = CSimdLevel.V4 },
        new("v4-no-simd") { Level = CSimdLevel.V4, Simd = false },
        new("v4-intrinsics") { Level = CSimdLevel.V4, Intrinsics = true },
        new("forced-up") { Level = CSimdLevel.V1, Sets = Sets(CSimdSet.Avx2, CSimdSet.None, CSimdSet.Sse42, CSimdSet.Avx2, CSimdSet.Avx2) },
        new("forced-up-intrinsics") { Level = CSimdLevel.V1, Sets = Sets(CSimdSet.Avx2, CSimdSet.None, CSimdSet.Sse42, CSimdSet.Avx2, CSimdSet.Avx2), Intrinsics = true },
        new("forced-down") { Level = CSimdLevel.V3, Sets = Sets(CSimdSet.Sse2, CSimdSet.Sse2, CSimdSet.None, CSimdSet.Sse42, CSimdSet.Sse2) },
        new("forced-down-intrinsics") { Level = CSimdLevel.V3, Sets = Sets(CSimdSet.Sse2, CSimdSet.Sse2, CSimdSet.None, CSimdSet.Sse42, CSimdSet.Sse2), Intrinsics = true },
        new("forced-up-no-simd") { Level = CSimdLevel.V1, Sets = Sets(CSimdSet.Avx2, CSimdSet.None, CSimdSet.Sse42, CSimdSet.Avx2, CSimdSet.Avx2), Simd = false },
        new("none-forced") { Sets = Sets(null, null, CSimdSet.Sse2, CSimdSet.Avx2, null) },
        new("forced-avx512") { Level = CSimdLevel.V2, Sets = Sets(CSimdSet.Avx512, null, null, CSimdSet.Avx512, CSimdSet.Avx512) },
        new("c89-512") { Level = CSimdLevel.V1, Lowered512 = true, C89 = true },
        new("v3-512-intrinsics") { Level = CSimdLevel.V3, Lowered512 = true, Intrinsics = true },

        // ARM64.
        new("neon") { Level = CSimdLevel.ArmV8A },
        new("neon-no-simd") { Level = CSimdLevel.ArmV8A, Simd = false },
        new("neon-c89") { Level = CSimdLevel.ArmV8A, C89 = true },
        new("neon-stress") { Level = CSimdLevel.ArmV8A, Stress = true },
        new("neon-forced-down") { Level = CSimdLevel.ArmV8A, Sets = Sets(CSimdSet.None, CSimdSet.None, null, CSimdSet.None, null) },
        new("none-forced-neon") { Sets = Sets(CSimdSet.Neon, null, null, CSimdSet.Neon, null) },
        new("sve2") { Level = CSimdLevel.ArmV9A },
        new("sve2-no-simd") { Level = CSimdLevel.ArmV9A, Simd = false },
        new("sve2-stress") { Level = CSimdLevel.ArmV9A, Stress = true },
        new("sve2-forced-down") { Level = CSimdLevel.ArmV9A, Sets = Sets(CSimdSet.Neon, CSimdSet.None, null, CSimdSet.Neon, null) },
        new("none-forced-sve2") { Sets = Sets(CSimdSet.Sve2, null, null, CSimdSet.Sve2, null) },

        // 64-bit RISC-V.
        new("rvv") { Level = CSimdLevel.Rv64Gcv },
        new("rvv-no-simd") { Level = CSimdLevel.Rv64Gcv, Simd = false },
        new("rvv-gnu") { Level = CSimdLevel.Rv64Gcv, Gnu = true },
        new("rvv-stress") { Level = CSimdLevel.Rv64Gcv, Stress = true },
        new("rvv256") { Level = CSimdLevel.Rv64GcvZvl256b },
        new("rvv256-no-simd") { Level = CSimdLevel.Rv64GcvZvl256b, Simd = false },
        new("rvv256-gnu") { Level = CSimdLevel.Rv64GcvZvl256b, Gnu = true },
        new("rvv-forced-up") { Level = CSimdLevel.Rv64Gcv, Sets = Sets(CSimdSet.Rvv256, CSimdSet.None, null, CSimdSet.Rvv256, null) },
        new("rvv256-forced-down") { Level = CSimdLevel.Rv64GcvZvl256b, Sets = Sets(CSimdSet.Rvv, CSimdSet.Rvv, CSimdSet.None, null, CSimdSet.Rvv) },
        new("none-forced-rvv") { Sets = Sets(null, null, CSimdSet.Rvv, CSimdSet.Rvv256, null) }
    };

    /// <summary>True for a build that is part of a test run on a machine with that kind of processor: one for every platform, or one whose level and sets are of the processor.</summary>
    public static bool IsFor(SimdBuild build, CpuArchitecture? processor) => build.Everywhere || build.Processor == processor;

    /// <summary>The builds of this test run, by name: those of a level or a set only on a processor of its kind.</summary>
    public static IEnumerable<string> Builds => AllBuilds
        .Where(build => IsFor(build, TestEnvironment.MachineProcessor))
        .Select(build => build.Name);

    /// <summary>
    /// The builds that are also made as one C file per type ("cs2x --multi-file"): the ones that
    /// take another part of the native code there (its functions are ordinary functions of
    /// cs2x_vectors.c in C89, and each file of the program compiles the header), and one of each
    /// kind of the others. A level and a set change nothing in how the files are written.
    /// </summary>
    public static IEnumerable<string> MultiFileBuilds => Builds.Where(IsMultiFile);

    public static bool IsMultiFile(string name) => name is "none" or "simd" or "no-simd" or "c89" or "intrinsics" or "stress" or "v3" or "v3-c89" or "forced-up" or "none-forced"
        or "neon" or "neon-c89" or "neon-stress" or "none-forced-neon" or "sve2"
        or "rvv" or "rvv-gnu" or "rvv-stress" or "rvv256" or "none-forced-rvv";

    public static SimdBuild Build(string name) => AllBuilds.Single(build => build.Name == name);

    /// <summary>The programs that say what a build computes its vectors with. They have no expected.txt.</summary>
    private const string Accelerated = "Simd/Accelerated";
    private const string Registers = "Simd/Registers";

    /// <summary>
    /// The programs every target runs (SoftwareVectorTests). They print whole vectors of every
    /// type and have one expected output, so the C target runs them where a Vector&lt;T&gt; is
    /// 128 bits wide: as the default build, with the SIMD of the processor, and with "--no-simd": what the other builds do is tested with the programs
    /// of <see cref="SimdPrograms"/>, which compute the same and more.
    /// </summary>
    internal static readonly string[] ProgramsOfEveryTarget = { "Simd/FloatBits", "Simd/Portable" };

    internal static IEnumerable<string> SimdPrograms()
    {
        foreach (string directory in Directory.GetDirectories(TestEnvironment.SimdDirectory).OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
        {
            string program = "Simd/" + Path.GetFileName(directory);
            if (File.Exists(Path.Combine(directory, "expected.txt")) && !ProgramsOfEveryTarget.Contains(program)) yield return program;
        }
    }

    protected static IEnumerable<TheoryDataRow<string, string>> ProgramsOf(IEnumerable<string> builds)
    {
        foreach (string program in SimdPrograms())
        {
            foreach (string build in builds) yield return new TheoryDataRow<string, string>(program, build);
        }
    }

    /// <summary>The rows of the theories. A class with fewer builds has members of the same names (MultiFileSimdTests).</summary>
    public static IEnumerable<TheoryDataRow<string, string>> Programs() => ProgramsOf(Builds);

    public static IEnumerable<TheoryDataRow<string>> BuildNames() => Builds.Select(build => new TheoryDataRow<string>(build));

    /// <summary>What a program prints in a build: expected.txt, or the file for the width of a Vector&lt;T&gt; where the program has one.</summary>
    public static string Expected(string program, SimdBuild build)
    {
        string wide = Path.Combine(TestEnvironment.ProgramDirectory(program), "expected-" + build.VectorBits + ".txt");
        if (build.VectorBits != 128 && File.Exists(wide)) return TestEnvironment.NormalizeNewlines(File.ReadAllText(wide));
        return TestEnvironment.ExpectedOutput(program, TestEnvironment.RequiredOptions(program));
    }

    /// <summary>
    /// The one place where a compiler prints other digits than C#, and is left to. GCC 14 to 16
    /// multiply and add float vectors in one instruction that rounds once in a program for the
    /// vector extension of RISC-V (<see cref="CBuilder.GccRiscVVectorFuses"/>), so the lines of
    /// the programs that print "d * d - d" for 0.1 have the number of the fused instruction
    /// there. A line that starts with "Line" may have "Fused" where C# prints "Exact".
    /// </summary>
    public static readonly (string Line, string Fused, string Exact)[] FusedDigits =
    {
        ("d * d - d = ", "-0.09000000000000001", "-0.09"),
    };

    /// <summary>True when the lines of <see cref="FusedDigits"/> may have the fused digits: the compiler is one that fuses, and the program was built for the vector extension of RISC-V ("set" is its highest set).</summary>
    public static bool Fuses(CToolchain toolchain, CSimdSet set) => CBuilder.GccRiscVVectorFuses(toolchain) && CEmitter.SimdSetProcessor(set) == CpuArchitecture.RiscV64;

    /// <summary>
    /// What a program printed, for the comparison with what C# prints: as it is, and for a
    /// compiler that fuses (<see cref="Fuses"/>) with the digits of C# in the lines of
    /// <see cref="FusedDigits"/>. Nothing else of the output is touched, and nothing for any
    /// other compiler, processor or build.
    /// </summary>
    public static string Printed(string output, CToolchain toolchain, CSimdSet set)
    {
        output = TestEnvironment.NormalizeNewlines(output);
        if (!Fuses(toolchain, set)) return output;
        string[] lines = output.Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            foreach ((string line, string fused, string exact) in FusedDigits)
            {
                if (lines[i].StartsWith(line, StringComparison.Ordinal)) lines[i] = lines[i].Replace(fused, exact);
            }
        }
        return string.Join("\n", lines);
    }

    private ProcessResult BuildAndRun(string program, string name, CToolchain toolchain) => BuildAndRun(program, name, toolchain, out _);

    /// <summary>
    /// Transpiles, builds and runs a program in one of the ways of <see cref="AllBuilds"/>; each
    /// has a copy of the C of its own. A program that was built for more than the processor of
    /// this machine has is built, and the test is then reported as skipped: it is not run.
    /// "set" is the highest set a vector type of the program has, which is what the C compiler
    /// was given the instructions of.
    /// </summary>
    private ProcessResult BuildAndRun(string program, string name, CToolchain toolchain, out CSimdSet set)
    {
        set = CSimdSet.None;
        SimdBuild build = Build(name);
        Assert.SkipWhen(!IsFor(build, TestEnvironment.MachineProcessor),
            $"The build '{name}' asks for the SIMD instructions of another kind of processor than the one of this machine.");

        // The default build and the one with "--no-simd" are the copies every test has; the others are copies of their own.
        string? variant = name is "none" or "no-simd" ? null : name;
        CCompileResult compiled = TestEnvironment.Transpile(program, OutputMode, TestEnvironment.RequiredOptions(program), variant,
            simd: build.Simd, configure: build.Everywhere ? null : build.Apply, stress: build.Stress, prepare: build.ChangesDefines ? build.Prepare : null);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        // The C compiler is given the instructions of the highest set a vector type of the program has: no more than the build asked for,
        // and nothing with "--no-simd", which leaves nothing of the level and the sets.
        set = compiled.Emit!.SimdSet;
        int requires = (int)set;
        Assert.True(requires <= build.Requires, $"The program is built for the set {requires} and the build asked for {build.Requires}.");
        Assert.DoesNotContain(compiled.Emit.Defines, define => define.StartsWith("CS2X_CPU_", StringComparison.Ordinal));
        if (!build.Simd) Assert.DoesNotContain(compiled.Emit.Defines, define => define.StartsWith("CS2X_SIMD_", StringComparison.Ordinal));
        Assert.Equal(build.Intrinsics, compiled.Emit.Defines.Contains(TestIntrinsicsDefine));
        Assert.Equal(build.Gnu, compiled.Emit.Defines.Contains(TestGnuDefine));

        CBuildResult built = CBuilder.Build(compiled.Emit, toolchain, build.C89 ? new CBuildOptions { Standard = CStandard.C89 } : null);
        Assert.True(built.Success, $"Building with {Compiler} ({name}) failed:\n{built.Log}");
        if (build.C89) Assert.Contains(toolchain.Kind == CCompilerKind.Msvc ? " /Za " : " -std=c89 -pedantic-errors ", built.Log);
        TestEnvironment.AssertNoUninitializedRead(built);

        // Nothing checks the processor at the start of a program, so one for more than this machine has is not run.
        Assert.SkipWhen(!TestEnvironment.MachineHas(compiled.Emit.SimdSet),
            $"The build '{name}' was built with {Compiler} for the instructions of {CEmitter.SimdSetName(compiled.Emit.SimdSet)}, which the processor of this machine does not have: the program was not run.");

        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
        Assert.True(run.ExitCode == 0, $"Exit code {run.ExitCode}.\nStandard error:\n{run.StandardError}");
        return run;
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Programs))]
    public void Prints_the_same_with_and_without_SIMD(string program, string build)
    {
        CToolchain? toolchain = CToolchainLocator.Find(Compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{Compiler}' was not found on this machine.");

        ProcessResult run = BuildAndRun(program, build, toolchain!, out CSimdSet set);
        Assert.Equal(Expected(program, Build(build)), Printed(run.StandardOutput, toolchain!, set));
    }

    [TheoryWhen(nameof(InThisRun))]
    [InlineData("Simd/FloatBits", "none")]
    [InlineData("Simd/FloatBits", "simd")]
    [InlineData("Simd/FloatBits", "neon")]
    [InlineData("Simd/FloatBits", "sve2")]
    [InlineData("Simd/FloatBits", "rvv")]
    [InlineData("Simd/FloatBits", "no-simd")]
    [InlineData("Simd/Portable", "none")]
    [InlineData("Simd/Portable", "simd")]
    [InlineData("Simd/Portable", "neon")]
    [InlineData("Simd/Portable", "sve2")]
    [InlineData("Simd/Portable", "rvv")]
    [InlineData("Simd/Portable", "no-simd")]
    public void The_programs_of_every_target_print_the_same_with_and_without_SIMD(string program, string build)
    {
        CToolchain? toolchain = CToolchainLocator.Find(Compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{Compiler}' was not found on this machine.");

        ProcessResult run = BuildAndRun(program, build, toolchain!, out CSimdSet set);
        Assert.Equal(Expected(program, Build(build)), Printed(run.StandardOutput, toolchain!, set));
    }

    /// <summary>
    /// The builds above print the same, so they cannot tell which side of the header a build
    /// took. This program says it (Vector.IsHardwareAccelerated): SIMD is used by a build that
    /// asks for it with a level of the processor, and is neither "cs2x --no-simd" nor strict
    /// C89, and nowhere else. The default build does not ask for it. (A GCC older than 14 has
    /// no SIMD on RISC-V, whatever a build asks for: rvv-gnu is the test of its side. Visual
    /// C++ has none on ARM64.)
    /// </summary>
    [TheoryWhen(nameof(InThisRun))]
    [InlineData("none", false)]
    [InlineData("simd", true)]
    [InlineData("no-simd", false)]
    [InlineData("c89", false)]
    [InlineData("intrinsics", true)]
    [InlineData("stress", true)]
    [InlineData("neon", true)]
    [InlineData("neon-no-simd", false)]
    [InlineData("neon-c89", false)]
    [InlineData("neon-stress", true)]
    [InlineData("sve2", true)]
    [InlineData("sve2-no-simd", false)]
    [InlineData("sve2-stress", true)]
    [InlineData("rvv", true)]
    [InlineData("rvv-no-simd", false)]
    [InlineData("rvv-gnu", true)]
    [InlineData("rvv-stress", true)]
    [InlineData("rvv256", true)]
    public void Uses_SIMD_where_a_build_asks_for_it_unless_it_is_turned_off_or_the_C_is_C89(string build, bool asks)
    {
        CToolchain? toolchain = CToolchainLocator.Find(Compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{Compiler}' was not found on this machine.");

        ProcessResult run = BuildAndRun(Accelerated, build, toolchain!);
        Assert.Equal($"accelerated: {Accelerates(Build(build), toolchain!, asks)}\ndot: 30\n", TestEnvironment.NormalizeNewlines(run.StandardOutput));
    }

    /// <summary>
    /// What Vector.IsHardwareAccelerated is in a build that asks for SIMD or does not: true where
    /// it asks, but for a compiler that has no SIMD there: a GCC before 14 on RISC-V, and Visual
    /// C++ on ARM64, which gets plain C at every level.
    /// </summary>
    public static bool Accelerates(SimdBuild build, CToolchain toolchain, bool asks)
    {
        bool plainGcc = build.Processor == CpuArchitecture.RiscV64 && toolchain.Kind == CCompilerKind.Gcc && !build.Gnu && SimdBuild.GccVersion(toolchain) < 14;
        bool plainMsvc = build.Processor == CpuArchitecture.Arm64 && toolchain.Kind == CCompilerKind.Msvc;
        bool accelerated = asks && !plainGcc && !plainMsvc;
        Assert.Equal(accelerated, build.Register(0, toolchain) == build.VectorBits);
        return accelerated;
    }

    /// <summary>
    /// What each vector type is computed in, in every build: one SIMD register as wide as the
    /// type or not (IsHardwareAccelerated), and how wide a Vector&lt;T&gt; is. This is what the level
    /// and the options for the vector types decide (DOCS.md, "Vectors and SIMD"):
    ///   a set has registers of 128 bits (SSE2, SSE4.2, NEON), 256 (AVX2) or 512 (AVX-512), and
    ///   none without SIMD; the intrinsics of Visual C++ are used up to 256 bits;
    ///   a type is one register when the registers of its set are at least as wide as it; a
    ///   Vector64&lt;T&gt; is half a register for GCC and Clang and plain C for Visual C++ on x64,
    ///   and a register of 64 bits with NEON;
    ///   with the vector extension of RISC-V every type is one vector, whatever its width;
    ///   a Vector&lt;T&gt; is as wide as the registers of its set, and 128 bits without one
    /// (SimdBuild.Register).
    /// </summary>
    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(BuildNames))]
    public void Each_vector_type_is_computed_with_the_set_of_the_build(string name)
    {
        CToolchain? toolchain = CToolchainLocator.Find(Compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{Compiler}' was not found on this machine.");

        ProcessResult run = BuildAndRun(Registers, name, toolchain!);

        Assert.Equal(ExpectedRegisters(Build(name), toolchain!), TestEnvironment.NormalizeNewlines(run.StandardOutput));
    }

    /// <summary>What the program Registers prints in a build compiled with a compiler.</summary>
    public static string ExpectedRegisters(SimdBuild build, CToolchain toolchain)
    {
        bool One(int type) => build.Register(type, toolchain) == build.BitsOf(type);
        return $"Vector<T>: {One(0)}, {build.VectorBits} bits\n" +
            $"Vector64<T>: {One(1)}\n" +
            $"Vector128<T>: {One(2)}\n" +
            $"Vector256<T>: {One(3)}\n" +
            $"Vector512<T>: {One(4)}\n" +
            "33\n";
    }
}

public sealed class ClangSimdTests : SimdTests
{
    protected override string Compiler => "clang";
}

public sealed class MsvcSimdTests : SimdTests
{
    protected override string Compiler => "msvc";
}

public sealed class GccSimdTests : SimdTests
{
    public static new bool InThisRun => TestEnvironment.GccInThisRun;
    protected override string Compiler => "gcc";
}

/// <summary>The same tests with one C file per type, for the builds of <see cref="SimdTests.MultiFileBuilds"/>.</summary>
public abstract class MultiFileSimdTests : SimdTests
{
    protected override COutputMode OutputMode => COutputMode.MultipleFiles;

    public static new IEnumerable<TheoryDataRow<string, string>> Programs() => ProgramsOf(MultiFileBuilds);

    public static new IEnumerable<TheoryDataRow<string>> BuildNames() => MultiFileBuilds.Select(build => new TheoryDataRow<string>(build));
}

public sealed class ClangMultiFileSimdTests : MultiFileSimdTests
{
    protected override string Compiler => "clang";
}

public sealed class MsvcMultiFileSimdTests : MultiFileSimdTests
{
    protected override string Compiler => "msvc";
}

public sealed class GccMultiFileSimdTests : MultiFileSimdTests
{
    public static new bool InThisRun => TestEnvironment.GccInThisRun;
    protected override string Compiler => "gcc";
}

/// <summary>
/// What the vector types and "cs2x --no-simd" change in the C that is written, and what they
/// leave as it was: these tests read the C and build nothing.
/// </summary>
public sealed class SimdEmitTests
{
    private const string Vectors = "Simd/Vectors";
    private const string Accelerated = "Simd/Accelerated";
    private const string Plain = "Apps/HelloWorld";

    private static string Source(CCompileResult compiled)
    {
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(compiled.Emit!.SourceFiles)));
    }

    [Fact]
    public void Only_GCC_14_to_16_for_the_vector_extension_of_RISC_V_may_print_the_digits_of_a_fused_multiply_and_add()
    {
        static CToolchain Compiler(CCompilerKind kind, string banner) => new(kind, kind == CCompilerKind.Gcc ? "gcc" : "clang", banner, null);
        CToolchain fusing = Compiler(CCompilerKind.Gcc, "riscv64-linux-gnu-gcc-14 (Bianbu 14.2.0-4ubuntu2~24.04bb1) 14.2.0");
        const string exact = "d * d = <4, 0.010000000000000002>\nd * d - d = <2, -0.09, 2, -0.09>\nsum = -0.09000000000000001\n";
        const string fused = "d * d = <4, 0.010000000000000002>\nd * d - d = <2, -0.09000000000000001, 2, -0.09000000000000001>\nsum = -0.09000000000000001\n";

        // The line of the fused digits is read as C# prints it, and only that line: the same digits anywhere else stay.
        foreach (CSimdSet set in new[] { CSimdSet.Rvv, CSimdSet.Rvv256 })
        {
            Assert.True(SimdTests.Fuses(fusing, set));
            Assert.Equal(exact, SimdTests.Printed(fused, fusing, set));
            Assert.Equal(exact, SimdTests.Printed(exact, fusing, set));
            Assert.Equal(exact, SimdTests.Printed(fused.Replace("\n", "\r\n"), fusing, set));
        }

        // A program of that compiler without the vector extension, and every other compiler, must print what C# prints.
        Assert.Equal(fused, SimdTests.Printed(fused, fusing, CSimdSet.None));
        foreach (CSimdSet set in Enum.GetValues<CSimdSet>())
        {
            if (CEmitter.SimdSetProcessor(set) != CpuArchitecture.RiscV64) Assert.Equal(fused, SimdTests.Printed(fused, fusing, set));
            Assert.Equal(fused, SimdTests.Printed(fused, Compiler(CCompilerKind.Gcc, "gcc (Ubuntu 13.2.0-23ubuntu4bb2) 13.2.0"), set));
            Assert.Equal(fused, SimdTests.Printed(fused, Compiler(CCompilerKind.Gcc, "gcc (GCC) 17.1.0"), set));
            Assert.Equal(fused, SimdTests.Printed(fused, Compiler(CCompilerKind.Gcc, "test"), set));
            Assert.Equal(fused, SimdTests.Printed(fused, Compiler(CCompilerKind.Clang, "Bianbu clang version 18.1.8 (11bb1)"), set));
            Assert.Equal(fused, SimdTests.Printed(fused, Compiler(CCompilerKind.Clang, "clang version 23.1.6 (Fedora 23.1.6-1.fc45)"), set));
        }
    }

    [Fact]
    public void SIMD_is_allowed_unless_the_option_turns_it_off_and_no_build_has_it_without_asking()
    {
        Assert.True(new CEmitterOptions().Simd);
        Assert.Equal(CSimdLevel.None, new CEmitterOptions().SimdLevel);

        // "--no-simd" is the master switch: it takes the level and every set away, in one place, and that is all it is.
        var off = new CEmitterOptions { Simd = false, SimdLevel = CSimdLevel.V4 };
        foreach (CEmitter.SimdVectorType type in CEmitter.SimdVectorTypes) type.Give(off, CSimdSet.Avx512);
        off.ApplyNoSimd();
        Assert.Equal(CSimdLevel.None, off.SimdLevel);
        Assert.All(CEmitter.SimdVectorTypes, type => Assert.Null(type.Given(off)));
        Assert.DoesNotContain("CS2X_NO_SIMD", CEmitter.BuildSymbols(off).Keys);

        // Without it the options are what they were given.
        var on = new CEmitterOptions { SimdLevel = CSimdLevel.V3, SimdVector256 = CSimdSet.Sse2 };
        on.ApplyNoSimd();
        Assert.Equal(CSimdLevel.V3, on.SimdLevel);
        Assert.Equal(CSimdSet.Sse2, on.SimdVector256);
    }

    [Fact]
    public void A_program_without_vectors_has_nothing_of_them()
    {
        string simd = Source(TestEnvironment.Transpile(Plain, COutputMode.SingleFile, BuildOptions.Default));
        string plain = Source(TestEnvironment.Transpile(Plain, COutputMode.SingleFile, BuildOptions.Default, simd: false));
        Assert.DoesNotContain("cs2x_vector", simd);
        Assert.DoesNotContain("cs2x_matrix4x4", simd);
        Assert.DoesNotContain("emmintrin", simd);
        Assert.Equal(simd, plain);

        CCompileResult files = TestEnvironment.Transpile(Plain, COutputMode.MultipleFiles, BuildOptions.Default);
        Assert.True(files.Success, "Transpiling failed:\n" + string.Join("\n", files.Diagnostics));
        Assert.DoesNotContain(files.Emit!.HeaderFiles.Concat(files.Emit.SourceFiles), file => Path.GetFileName(file).StartsWith("cs2x_vectors", StringComparison.Ordinal));
    }

    [Fact]
    public void The_generated_C_is_the_same_with_and_without_SIMD()
    {
        // "--no-simd" is the build without a level and without a set, and a build without options is that already.
        CCompileResult simd = TestEnvironment.Transpile(Vectors, COutputMode.SingleFile, BuildOptions.Default);
        CCompileResult plain = TestEnvironment.Transpile(Vectors, COutputMode.SingleFile, BuildOptions.Default, simd: false);
        Assert.Equal(simd.Emit!.Defines, plain.Emit!.Defines);
        Assert.Equal(Source(simd), Source(plain));

        // A vector is a value of the native type and an operation is a call of the native function.
        string source = Source(simd);
        Assert.Contains("static void System_Numerics_Vector_System_SByte__ctor__SByte_Array(cs2x_vector_sbyte* self, System_SByte_Array* values)\n{\n    (*self) = cs2x_vector_sbyte_from_array((cs2x_array*)values, 0);\n}\n", source);
        Assert.Contains("        sum = cs2x_vector_single_add(t3, cs2x_vector_single_create(1.0f));\n", source);
        Assert.Contains("    cs2x_vector_single Floats;\n", source);
        Assert.DoesNotContain("typedef struct cs2x_vector_single cs2x_vector_single;", source);
    }

    [Fact]
    public void The_native_files_are_part_of_a_program_that_uses_a_vector_type()
    {
        CCompileResult files = TestEnvironment.Transpile(Accelerated, COutputMode.MultipleFiles, BuildOptions.Default);
        Assert.True(files.Success, "Transpiling failed:\n" + string.Join("\n", files.Diagnostics));
        Assert.Contains(files.Emit!.HeaderFiles, file => Path.GetFileName(file) == "cs2x_vectors.h");
        Assert.Contains(files.Emit.SourceFiles, file => Path.GetFileName(file) == "cs2x_vectors.c");

        // Only what the program uses is in it: Vector4 here, and no other vector type (DOCS.md, "What a build does").
        string[] types = files.Emit.SourceFiles.Select(file => Path.GetFileName(file)).Where(name => name.StartsWith("System_Numerics_", StringComparison.Ordinal)).ToArray();
        Assert.Equal(new[] { "System_Numerics_Vector4.c" }, types);
    }

    [Fact]
    public void The_command_line_takes_the_option_for_the_C_target()
    {
        static string Written(string name, params string[] options)
        {
            string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "simd", name);
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
            var arguments = new List<string> { TestEnvironment.ProgramDirectory(Accelerated), "-o", directory, "-q" };
            arguments.AddRange(options);
            TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(arguments.ToArray());
            Assert.True(written.ExitCode == 0, written.Error);
            return TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "Accelerated.c")));
        }

        // The option gives the build without a level and without a set, which a command line without options is.
        string plain = Written("cli-simd");
        Assert.DoesNotContain("CS2X_NO_SIMD", plain);
        Assert.Equal(plain, Written("cli-no-simd", "--no-simd"));

        // It is the master switch: a level and sets next to it are ignored, before it and after it, and are no error.
        Assert.Equal(plain, Written("cli-no-simd-level", "--simd-level", "x86-64-v3", "--no-simd", "--simd-vector", "avx512", "--simd-vector128", "avx2"));
    }

    [Fact]
    public void The_help_names_the_option()
    {
        TestEnvironment.CommandLineResult help = TestEnvironment.CommandLine("--help");
        Assert.Equal(0, help.ExitCode);
        Assert.Contains("--no-simd", help.Output);
        Assert.DoesNotContain("CS2X_NO_SIMD", help.Output);
        Assert.Contains("--simd-level <" + string.Join("|", CEmitter.SimdLevelNames) + ">", help.Output);
        Assert.Contains("--simd-vector <" + string.Join("|", CEmitter.SimdSetNames) + ">", help.Output);
        foreach (CEmitter.SimdVectorType type in CEmitter.SimdVectorTypes) Assert.Contains(type.Option + " <", help.Output);
    }

    // ---- The SIMD level and the instruction sets of the vector types ------------------------------

    private const string Fixed = "Simd/Fixed";

    /// <summary>
    /// A level and a set are those of one kind of processor, and cs2x refuses them for a platform
    /// of another. These tests read the C and build nothing, so they name the platform the C is
    /// for, and are the same tests on every machine: an x64 platform where nothing else is said.
    /// </summary>
    private static readonly Platform X64 = PlatformCatalog.Find("linux-standard-x64")!;
    private static readonly Platform Arm64 = PlatformCatalog.Find("win-11-arm64")!;
    private static readonly Platform RiscV = PlatformCatalog.ForHost(OperatingSystemFamily.Linux, new Version(6, 6), CpuArchitecture.RiscV64, 64, Endianness.Little);

    private static CCompileResult With(string program, string variant, Action<CEmitterOptions> configure, bool simd = true, Platform? platform = null)
    {
        CCompileResult compiled = TestEnvironment.Transpile(program, COutputMode.SingleFile, BuildOptions.Default, "emit-" + variant, platform ?? X64, simd: simd, configure: configure);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        return compiled;
    }

    /// <summary>The build without options for the platform the builds of <see cref="With"/> are for.</summary>
    private static CCompileResult Default(string program, Platform? platform = null)
    {
        return TestEnvironment.Transpile(program, COutputMode.SingleFile, BuildOptions.Default, platform: platform ?? X64);
    }

    /// <summary>The macros of the sets of the vector types, and what would be left of the check of the processor a program once had (CS2X_CPU_...): nothing.</summary>
    private static string[] SetDefines(CCompileResult compiled)
    {
        return compiled.Emit!.Defines.Where(define => define.StartsWith("CS2X_SIMD_", StringComparison.Ordinal) || define.StartsWith("CS2X_CPU_", StringComparison.Ordinal)).ToArray();
    }

    /// <summary>The C without the comment at its top and the macros of the build, which is where a level and a set show.</summary>
    private static string Code(CCompileResult compiled)
    {
        string source = Source(compiled);
        return source.Substring(source.IndexOf("#include", StringComparison.Ordinal));
    }

    [Fact]
    public void The_names_of_the_levels_and_the_sets()
    {
        Assert.Equal(new[] { "none", "x86-64-v1", "x86-64-v2", "x86-64-v3", "x86-64-v4", "armv8-a", "rv64gcv", "rv64gcv_zvl256b", "armv9-a" }, CEmitter.SimdLevelNames);
        Assert.Equal(new[] { "none", "sse2", "sse4.2", "avx2", "avx512", "neon", "rvv", "rvv256", "sve2" }, CEmitter.SimdSetNames);
        Assert.Equal(CSimdLevel.ArmV9A, CEmitter.ParseSimdLevel("ARMv9-A"));
        Assert.Equal(CSimdSet.Sve2, CEmitter.ParseSimdSet("sve2"));
        Assert.Null(CEmitter.ParseSimdSet("sve"));
        Assert.Equal(CSimdLevel.ArmV8A, CEmitter.ParseSimdLevel("armv8-a"));
        Assert.Equal(CSimdLevel.Rv64Gcv, CEmitter.ParseSimdLevel("RV64GCV"));
        Assert.Equal(CSimdLevel.Rv64GcvZvl256b, CEmitter.ParseSimdLevel("rv64gcv_zvl256b"));
        Assert.Null(CEmitter.ParseSimdLevel("neon"));
        Assert.Null(CEmitter.ParseSimdLevel("rv64gc"));
        Assert.Equal(CSimdSet.Neon, CEmitter.ParseSimdSet("neon"));
        Assert.Equal(CSimdSet.Rvv, CEmitter.ParseSimdSet("rvv"));
        Assert.Equal(CSimdSet.Rvv256, CEmitter.ParseSimdSet("RVV256"));
        Assert.Null(CEmitter.ParseSimdSet("sve"));
        Assert.Null(CEmitter.ParseSimdSet("armv8-a"));

        // A set is one of a kind of processor, and a level is the set of its number.
        Assert.Null(CEmitter.SimdSetProcessor(CSimdSet.None));
        foreach (CSimdSet set in new[] { CSimdSet.Sse2, CSimdSet.Sse42, CSimdSet.Avx2, CSimdSet.Avx512 }) Assert.Equal(CpuArchitecture.X64, CEmitter.SimdSetProcessor(set));
        Assert.Equal(CpuArchitecture.Arm64, CEmitter.SimdSetProcessor(CSimdSet.Neon));
        Assert.Equal(CpuArchitecture.Arm64, CEmitter.SimdSetProcessor(CSimdSet.Sve2));
        Assert.Equal(CpuArchitecture.RiscV64, CEmitter.SimdSetProcessor(CSimdSet.Rvv));
        Assert.Equal(CpuArchitecture.RiscV64, CEmitter.SimdSetProcessor(CSimdSet.Rvv256));
        foreach (CSimdLevel level in Enum.GetValues<CSimdLevel>()) Assert.Equal((int)level, (int)CEmitter.SimdLevelSet(level));
        Assert.Equal(CSimdLevel.None, new CEmitterOptions().SimdLevel);
        Assert.Equal(CSimdLevel.V1, CEmitter.ParseSimdLevel("x86-64-v1"));
        Assert.Equal(CSimdLevel.V3, CEmitter.ParseSimdLevel("X86-64-V3"));
        Assert.Equal(CSimdLevel.None, CEmitter.ParseSimdLevel("none"));
        Assert.Null(CEmitter.ParseSimdLevel("x86-64-v5"));
        Assert.Null(CEmitter.ParseSimdLevel("avx2"));
        Assert.Equal(CSimdSet.Sse42, CEmitter.ParseSimdSet("sse4.2"));
        Assert.Null(CEmitter.ParseSimdSet("sse4"));
        Assert.Equal(new[] { "--simd-vector", "--simd-vector64", "--simd-vector128", "--simd-vector256", "--simd-vector512" }, CEmitter.SimdVectorTypes.Select(type => type.Option));
        foreach (CEmitter.SimdVectorType type in CEmitter.SimdVectorTypes) Assert.Null(type.Given(new CEmitterOptions()));
    }

    [Fact]
    public void A_level_is_a_preset_for_the_sets_of_the_vector_types()
    {
        static CSimdSet?[] SetsOf(CEmitterOptions options) => CEmitter.SimdVectorTypes.Select(type => type.Given(options)).ToArray();

        // The level is the set of every type that was not given one, and a set that was given stays.
        var options = new CEmitterOptions { SimdLevel = CSimdLevel.V3, SimdVector128 = CSimdSet.None, SimdVector512 = CSimdSet.Sse2 };
        options.ApplySimdLevel();
        Assert.Equal(new CSimdSet?[] { CSimdSet.Avx2, CSimdSet.Avx2, CSimdSet.None, CSimdSet.Avx2, CSimdSet.Sse2 }, SetsOf(options));
        options.ApplySimdLevel();
        Assert.Equal(new CSimdSet?[] { CSimdSet.Avx2, CSimdSet.Avx2, CSimdSet.None, CSimdSet.Avx2, CSimdSet.Sse2 }, SetsOf(options));

        // Without a level that is plain C for every type, and each level is the set of its number.
        var plain = new CEmitterOptions();
        plain.ApplySimdLevel();
        Assert.All(SetsOf(plain), set => Assert.Equal(CSimdSet.None, set));
        foreach ((CSimdLevel level, CSimdSet set) in new[]
        {
            (CSimdLevel.V1, CSimdSet.Sse2), (CSimdLevel.V2, CSimdSet.Sse42), (CSimdLevel.V3, CSimdSet.Avx2), (CSimdLevel.V4, CSimdSet.Avx512),
            (CSimdLevel.ArmV8A, CSimdSet.Neon), (CSimdLevel.Rv64Gcv, CSimdSet.Rvv), (CSimdLevel.Rv64GcvZvl256b, CSimdSet.Rvv256),
            (CSimdLevel.ArmV9A, CSimdSet.Sve2)
        })
        {
            var leveled = new CEmitterOptions { SimdLevel = level };
            leveled.ApplySimdLevel();
            Assert.All(SetsOf(leveled), given => Assert.Equal(set, given));
        }

        // So a level is the same build as the five options with its set: the same C, macros and instructions for the C compiler.
        CCompileResult v3 = With(Fixed, "v3", leveled => leveled.SimdLevel = CSimdLevel.V3);
        CCompileResult five = With(Fixed, "five-avx2", given =>
        {
            foreach (CEmitter.SimdVectorType type in CEmitter.SimdVectorTypes) type.Give(given, CSimdSet.Avx2);
        });
        Assert.Equal(v3.Emit!.Defines, five.Emit!.Defines);
        Assert.Equal(v3.Emit.SimdSet, five.Emit.SimdSet);
        Assert.Equal(Source(v3), Source(five));
    }

    [Fact]
    public void The_levels_of_ARM64_and_RISC_V_give_the_types_the_sets_of_those_processors()
    {
        // ARM64: NEON for every type the program has, which is part of every such processor.
        CCompileResult neon = With(Fixed, "neon", options => options.SimdLevel = CSimdLevel.ArmV8A, platform: Arm64);
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR64=5", "CS2X_SIMD_VECTOR128=5", "CS2X_SIMD_VECTOR256=5", "CS2X_SIMD_VECTOR512=5" }, SetDefines(neon));
        Assert.Equal(CSimdSet.Neon, neon.Emit!.SimdSet);
        Assert.Contains(" * Built with: Vector64<T> computed with NEON, Vector128<T> computed with NEON, Vector256<T> computed with NEON, Vector512<T> computed with NEON.\n", Source(neon));
        Assert.Equal(Code(Default(Fixed, Arm64)), Code(neon));

        CCompileResult some = With(Fixed, "none-64-neon-256-neon", options =>
        {
            options.SimdVector64 = CSimdSet.Neon;
            options.SimdVector256 = CSimdSet.Neon;
        }, platform: Arm64);
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR64=5", "CS2X_SIMD_VECTOR256=5" }, SetDefines(some));
        Assert.Equal(CSimdSet.Neon, some.Emit!.SimdSet);

        // ARM64 of ARMv9: SVE2 for every type, which is the registers of NEON in a program the C compiler may use SVE for.
        CCompileResult sve2 = With(Fixed, "sve2", options => options.SimdLevel = CSimdLevel.ArmV9A, platform: Arm64);
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR64=8", "CS2X_SIMD_VECTOR128=8", "CS2X_SIMD_VECTOR256=8", "CS2X_SIMD_VECTOR512=8" }, SetDefines(sve2));
        Assert.Equal(CSimdSet.Sve2, sve2.Emit!.SimdSet);
        Assert.Contains(" * Built with: Vector64<T> computed with SVE2, Vector128<T> computed with SVE2, Vector256<T> computed with SVE2, Vector512<T> computed with SVE2.\n", Source(sve2));
        Assert.Equal(Code(neon), Code(sve2));

        // One type on SVE2 next to the level of NEON: the program is one for ARMv9.
        CCompileResult one128 = With(Fixed, "neon-128-sve2", options =>
        {
            options.SimdLevel = CSimdLevel.ArmV8A;
            options.SimdVector128 = CSimdSet.Sve2;
        }, platform: Arm64);
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR64=5", "CS2X_SIMD_VECTOR128=8", "CS2X_SIMD_VECTOR256=5", "CS2X_SIMD_VECTOR512=5" }, SetDefines(one128));
        Assert.Equal(CSimdSet.Sve2, one128.Emit!.SimdSet);

        // RISC-V: the vector extension, and the one with registers of 256 bits, which is how wide a Vector<T> is then.
        CCompileResult rvv = With(Vectors, "rvv", options => options.SimdLevel = CSimdLevel.Rv64Gcv, platform: RiscV);
        CCompileResult rvv256 = With(Vectors, "rvv256", options => options.SimdLevel = CSimdLevel.Rv64GcvZvl256b, platform: RiscV);
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR=6" }, SetDefines(rvv));
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR=7" }, SetDefines(rvv256));
        Assert.Equal(CSimdSet.Rvv, rvv.Emit!.SimdSet);
        Assert.Equal(CSimdSet.Rvv256, rvv256.Emit!.SimdSet);
        Assert.Contains(" * Built with: Vector<T> computed with RVV.\n", Source(rvv));
        Assert.Contains(" * Built with: Vector<T> computed with RVV of 256 bits.\n", Source(rvv256));
        string code = Code(Default(Vectors, RiscV));
        Assert.Equal(code, Code(rvv));
        Assert.Equal(code, Code(rvv256));

        // A set for a type replaces the one of the level, and the highest of them is the one for the C compiler.
        CCompileResult mixed = With(Fixed, "rvv-64-none-256-rvv256", options =>
        {
            options.SimdLevel = CSimdLevel.Rv64Gcv;
            options.SimdVector64 = CSimdSet.None;
            options.SimdVector256 = CSimdSet.Rvv256;
        }, platform: RiscV);
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR128=6", "CS2X_SIMD_VECTOR256=7", "CS2X_SIMD_VECTOR512=6" }, SetDefines(mixed));
        Assert.Equal(CSimdSet.Rvv256, mixed.Emit!.SimdSet);

        // "--no-simd" leaves nothing of them, as on x64.
        foreach ((Platform platform, CSimdLevel level, string name) in new[] { (Arm64, CSimdLevel.ArmV8A, "neon"), (RiscV, CSimdLevel.Rv64GcvZvl256b, "rvv256") })
        {
            CCompileResult off = With(Fixed, "no-simd-" + name, options => options.SimdLevel = level, simd: false, platform: platform);
            Assert.Empty(SetDefines(off));
            Assert.Equal(CSimdSet.None, off.Emit!.SimdSet);
            Assert.Equal(Source(Default(Fixed, platform)), Source(off));
        }
    }

    [Fact]
    public void A_build_without_a_level_has_nothing_of_one()
    {
        foreach (string program in new[] { Vectors, Fixed, Accelerated, Plain })
        {
            CCompileResult compiled = TestEnvironment.Transpile(program, COutputMode.SingleFile, BuildOptions.Default);
            Assert.Empty(SetDefines(compiled));
            Assert.Equal(CSimdSet.None, compiled.Emit!.SimdSet);
            string source = Source(compiled);
            Assert.DoesNotContain("cs2x_require_cpu_level", source);
            Assert.DoesNotContain("CS2X_CPU_", source);
            Assert.DoesNotContain("<T> computed with ", source);
        }
    }

    [Fact]
    public void A_level_is_the_macros_of_the_vector_types_and_nothing_else()
    {
        CCompileResult plain = Default(Vectors);
        CCompileResult v2 = With(Vectors, "v2", options => options.SimdLevel = CSimdLevel.V2);
        CCompileResult v3 = With(Vectors, "v3", options => options.SimdLevel = CSimdLevel.V3);
        CCompileResult v4 = With(Vectors, "v4", options => options.SimdLevel = CSimdLevel.V4);

        // Vector<T> is the one vector type of the program, so it is the one that gets its set.
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR=2" }, SetDefines(v2));
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR=3" }, SetDefines(v3));
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR=4" }, SetDefines(v4));
        Assert.Equal(CSimdSet.Sse42, v2.Emit!.SimdSet);
        Assert.Equal(CSimdSet.Avx2, v3.Emit!.SimdSet);
        Assert.Equal(CSimdSet.Avx512, v4.Emit!.SimdSet);

        string source = Source(v3);
        Assert.Contains(" * Built with: Vector<T> computed with AVX2.\n", source);
        Assert.Contains("#ifndef CS2X_SIMD_VECTOR\n#define CS2X_SIMD_VECTOR 3\n#endif\n", source);

        // Nothing else: the C of the program is the same at every level, and no program checks the processor it runs on.
        string code = Code(plain);
        foreach (CCompileResult level in new[] { v2, v3, v4 })
        {
            Assert.Equal(code, Code(level));
            Assert.DoesNotContain("cs2x_require_cpu_level", Source(level));
            Assert.DoesNotContain("CS2X_CPU_", Source(level));
            Assert.DoesNotContain("cpuid", Source(level));
        }

        // A program without vector types has nothing of a level: it is the build without one.
        CCompileResult hello = With(Plain, "v3", options => options.SimdLevel = CSimdLevel.V3);
        Assert.Empty(SetDefines(hello));
        Assert.Equal(CSimdSet.None, hello.Emit!.SimdSet);
        Assert.Equal(Source(Default(Plain)), Source(hello));
    }

    [Fact]
    public void A_set_for_a_vector_type_replaces_the_one_of_the_level()
    {
        // Without a level: the type with a set is the one that has SIMD, and its set is what the C compiler is given.
        CCompileResult up = With(Fixed, "256-avx2", options => options.SimdVector256 = CSimdSet.Avx2);
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR256=3" }, SetDefines(up));
        Assert.Equal(CSimdSet.Avx2, up.Emit!.SimdSet);
        Assert.Contains(" * Built with: Vector256<T> computed with AVX2.\n", Source(up));

        // With a level: the types with a set of their own have it, the others the one of the level.
        CCompileResult down = With(Fixed, "v3-128-none-512-sse2", options =>
        {
            options.SimdLevel = CSimdLevel.V3;
            options.SimdVector128 = CSimdSet.None;
            options.SimdVector512 = CSimdSet.Sse2;
        });
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR64=3", "CS2X_SIMD_VECTOR256=3", "CS2X_SIMD_VECTOR512=1" }, SetDefines(down));
        Assert.Equal(CSimdSet.Avx2, down.Emit!.SimdSet);
        Assert.Contains(" * Built with: Vector64<T> computed with AVX2, Vector256<T> computed with AVX2, Vector512<T> computed with SSE2.\n", Source(down));

        // The level x86-64-v1: every type has SSE2, which is part of every x64 processor, so the C compiler is given nothing.
        CCompileResult v1 = With(Fixed, "v1", options => options.SimdLevel = CSimdLevel.V1);
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR64=1", "CS2X_SIMD_VECTOR128=1", "CS2X_SIMD_VECTOR256=1", "CS2X_SIMD_VECTOR512=1" }, SetDefines(v1));
        Assert.Equal(CSimdSet.Sse2, v1.Emit!.SimdSet);
        Assert.Contains(" * Built with: Vector64<T> computed with SSE2, Vector128<T> computed with SSE2, Vector256<T> computed with SSE2, Vector512<T> computed with SSE2.\n", Source(v1));

        // The level "none" written out is the build without a level: every type is plain C, and a type without a macro is that.
        CCompileResult none = With(Fixed, "none", options => options.SimdLevel = CSimdLevel.None);
        Assert.Empty(SetDefines(none));
        Assert.Equal(CSimdSet.None, none.Emit!.SimdSet);
        Assert.Equal(Source(Default(Fixed)), Source(none));

        // Without a level every type is plain C but the ones with a set, and the highest of those is the one for the C compiler.
        CCompileResult one = With(Fixed, "none-128-sse2-256-avx2", options =>
        {
            options.SimdVector128 = CSimdSet.Sse2;
            options.SimdVector256 = CSimdSet.Avx2;
        });
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR128=1", "CS2X_SIMD_VECTOR256=3" }, SetDefines(one));
        Assert.Equal(CSimdSet.Avx2, one.Emit!.SimdSet);

        CCompileResult sse2 = With(Fixed, "none-128-sse2", options => options.SimdVector128 = CSimdSet.Sse2);
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR128=1" }, SetDefines(sse2));
        Assert.Equal(CSimdSet.Sse2, sse2.Emit!.SimdSet);
        Assert.Contains(" * Built with: Vector128<T> computed with SSE2.\n", Source(sse2));

        // A set for a type the program does not use changes nothing: this program has Vector4, and Vector for its IsHardwareAccelerated.
        CCompileResult unused = With(Accelerated, "512-avx512", options =>
        {
            options.SimdVector512 = CSimdSet.Avx512;
            options.SimdVector256 = CSimdSet.Avx2;
            options.SimdVector64 = CSimdSet.None;
        });
        Assert.Empty(SetDefines(unused));
        Assert.Equal(CSimdSet.None, unused.Emit!.SimdSet);
        Assert.Equal(Source(Default(Accelerated)), Source(unused));
    }

    [Fact]
    public void No_SIMD_turns_the_level_and_the_sets_of_the_types_off()
    {
        // The build is the one without a level and without a set, whatever they are: the same C, and nothing for the C compiler.
        static void IsTheBuildWithoutOptions(string program, CCompileResult off)
        {
            CCompileResult plain = Default(program);
            Assert.Empty(SetDefines(off));
            Assert.Equal(CSimdSet.None, off.Emit!.SimdSet);
            Assert.Equal(plain.Emit!.Defines, off.Emit.Defines);
            Assert.Equal(Source(plain), Source(off));
        }

        // A set for a type.
        IsTheBuildWithoutOptions(Fixed, With(Fixed, "no-simd-256-avx2", options => options.SimdVector256 = CSimdSet.Avx2, simd: false));

        // The set of Vector<T> is how wide it is, and nothing is left of that either: 128 bits.
        IsTheBuildWithoutOptions(Vectors, With(Vectors, "no-simd-avx2", options => options.SimdVector = CSimdSet.Avx2, simd: false));

        // The level, which is about the whole program.
        IsTheBuildWithoutOptions(Vectors, With(Vectors, "no-simd-v3", options => options.SimdLevel = CSimdLevel.V3, simd: false));

        // All of it at once.
        IsTheBuildWithoutOptions(Fixed, With(Fixed, "no-simd-v4-all", options =>
        {
            options.SimdLevel = CSimdLevel.V4;
            foreach (CEmitter.SimdVectorType type in CEmitter.SimdVectorTypes) type.Give(options, CSimdSet.Avx512);
        }, simd: false));
    }

    [Fact]
    public void A_program_has_the_native_code_of_the_vector_types_it_uses()
    {
        static string Part(string features) => "/* cs2x-feature: " + features + " */";

        // Vector4 is the vector of 128 bits of floats. The program asks Vector.IsHardwareAccelerated too, which is of Vector<T>.
        string four = Source(TestEnvironment.Transpile(Accelerated, COutputMode.SingleFile, BuildOptions.Default));
        Assert.Contains("CS2X_VECTOR_REGISTER_128(cs2x_vector128_, CS2X_SIMD_VECTOR128)\n", four);
        Assert.Contains("typedef cs2x_vector128_single cs2x_vector4;\n", four);
        foreach (string part in new[] { "vectors-128", "vectors-t", "vectors-t, vectors-128" }) Assert.Contains(Part(part), four);
        foreach (string other in new[] { "vectors-64", "vectors-256", "vectors-512", "vectors-128, vectors-64", "vectors-256, vectors-128" }) Assert.DoesNotContain(Part(other), four);

        string flexible = Source(TestEnvironment.Transpile(Vectors, COutputMode.SingleFile, BuildOptions.Default));
        Assert.Contains("CS2X_VECTOR_REGISTER_128(cs2x_vector_, CS2X_SIMD_VECTOR)\n", flexible);
        Assert.Contains(Part("vectors-t"), flexible);
        foreach (string other in new[] { "vectors-64", "vectors-128", "vectors-256", "vectors-512", "vectors-t, vectors-128" }) Assert.DoesNotContain(Part(other), flexible);
        Assert.DoesNotContain("typedef cs2x_vector128_single cs2x_vector4;", flexible);

        // The halves of a type are for a program that has the type of half the width as well.
        string all = Source(TestEnvironment.Transpile(Fixed, COutputMode.SingleFile, BuildOptions.Default));
        foreach (string part in new[] { "vectors-64", "vectors-128", "vectors-256", "vectors-512", "vectors-128, vectors-64", "vectors-256, vectors-128", "vectors-512, vectors-256" }) Assert.Contains(Part(part), all);
        foreach (string other in new[] { "vectors-t", "vectors-t, vectors-128" }) Assert.DoesNotContain(Part(other), all);

        // And a program without vectors has none of it.
        Assert.DoesNotContain("cs2x-feature: vectors", Source(TestEnvironment.Transpile(Plain, COutputMode.SingleFile, BuildOptions.Default)));
    }

    [Fact]
    public void The_command_line_takes_the_level_and_the_sets_for_the_C_target()
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "simd", "cli-level");
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(
            TestEnvironment.ProgramDirectory(Fixed), "-o", directory, "-q", "--platform", "linux-standard-x64", "--simd-level", "x86-64-v2", "--simd-vector256", "avx2", "--simd-vector64", "none", "--simd-vector", "avx512");
        Assert.True(written.ExitCode == 0, written.Error);
        string source = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "Fixed.c")));
        Assert.Contains(" * Built with: Vector128<T> computed with SSE4.2, Vector256<T> computed with AVX2, Vector512<T> computed with SSE4.2.\n", source);
        Assert.DoesNotContain("#define CS2X_CPU_", source);
        foreach (string define in new[] { "CS2X_SIMD_VECTOR128 2", "CS2X_SIMD_VECTOR256 3", "CS2X_SIMD_VECTOR512 2" })
        {
            Assert.Contains("#define " + define + "\n", source);
        }
        Assert.DoesNotContain("#define CS2X_SIMD_VECTOR64 2\n", source); // "none" for the type: it has no macro, and a type without one is plain C
        Assert.DoesNotContain("#define CS2X_SIMD_VECTOR 4\n", source); // the program has no Vector<T>

        // "--no-simd" with a level and a set for a type is no error: it turns them off, and the C is the one without them.
        // That is so for a platform that has no level and no sets as well, where they are refused without it.
        foreach (string platform in new[] { "linux-standard-x64", "win-10-arm64" })
        {
            string plain = Path.Combine(TestEnvironment.ArtifactsDirectory, "simd", "cli-level-plain-" + platform);
            string off = Path.Combine(TestEnvironment.ArtifactsDirectory, "simd", "cli-level-no-simd-" + platform);
            foreach (string folder in new[] { plain, off })
            {
                if (Directory.Exists(folder)) Directory.Delete(folder, recursive: true);
            }
            written = TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory(Fixed), "-o", plain, "-q", "--platform", platform);
            Assert.True(written.ExitCode == 0, written.Error);
            written = TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory(Fixed), "-o", off, "-q", "--platform", platform, "--simd-level", "x86-64-v3", "--no-simd", "--simd-vector256", "avx2");
            Assert.True(written.ExitCode == 0, written.Error);
            source = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(off, "Fixed.c")));
            Assert.DoesNotContain("CS2X_SIMD_VECTOR256 3", source);
            Assert.DoesNotContain("#define CS2X_CPU_", source);
            Assert.Equal(TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(plain, "Fixed.c"))), source);

            // The level "none" and the set "none" ask for nothing: they are the build without options, on every platform.
            if (Directory.Exists(off)) Directory.Delete(off, recursive: true);
            written = TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory(Fixed), "-o", off, "-q", "--platform", platform, "--simd-level", "none", "--simd-vector512", "none");
            Assert.True(written.ExitCode == 0, written.Error);
            Assert.Equal(TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(plain, "Fixed.c"))), TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(off, "Fixed.c"))));
        }
    }

    [Theory]
    [InlineData("--simd-level", "x86-64-v5", null, "cs2x: unknown SIMD level 'x86-64-v5'. It is --simd-level none, x86-64-v1, x86-64-v2, x86-64-v3, x86-64-v4, armv8-a, rv64gcv, rv64gcv_zvl256b, armv9-a.\n")]
    [InlineData("--simd-level", "avx2", null, "cs2x: unknown SIMD level 'avx2'. It is --simd-level none, x86-64-v1, x86-64-v2, x86-64-v3, x86-64-v4, armv8-a, rv64gcv, rv64gcv_zvl256b, armv9-a.\n")]
    [InlineData("--simd-vector256", "avx", null, "cs2x: unknown instruction set 'avx'. It is --simd-vector256 none, sse2, sse4.2, avx2, avx512, neon, rvv, rvv256, sve2.\n")]
    [InlineData("--simd-vector", "x86-64-v3", null, "cs2x: unknown instruction set 'x86-64-v3'. It is --simd-vector none, sse2, sse4.2, avx2, avx512, neon, rvv, rvv256, sve2.\n")]
    [InlineData("--simd-level", "armv8-a", "win-11-x64",
        "cs2x: option '--simd-level' sets the level of ARM64 processors a program is built for, and platform 'win-11-x64' is for another kind of processor. Leave the option out, or build for an ARM64 platform (--platform).\n")]
    [InlineData("--simd-vector128", "neon", "linux-standard-x64",
        "cs2x: option '--simd-vector128' gives a vector type the SIMD instructions of ARM64 processors, and platform 'linux-standard-x64' is for another kind of processor. Leave the option out, or build for an ARM64 platform (--platform).\n")]
    [InlineData("--simd-level", "rv64gcv", "win-11-arm64",
        "cs2x: option '--simd-level' sets the level of 64-bit RISC-V processors a program is built for, and platform 'win-11-arm64' is for another kind of processor. Leave the option out, or build for a 64-bit RISC-V platform, which so far is a Linux machine with such a processor.\n")]
    [InlineData("--simd-vector", "rvv256", "wasm-2.0",
        "cs2x: option '--simd-vector' gives a vector type the SIMD instructions of 64-bit RISC-V processors, and platform 'wasm-2.0' is a hosted platform, whose host decides what a program may contain. Leave the option out, or build for a 64-bit RISC-V platform, which so far is a Linux machine with such a processor.\n")]
    [InlineData("--simd-level", "x86-64-v3", "win-10-arm64",
        "cs2x: option '--simd-level' sets the level of x64 processors a program is built for, and platform 'win-10-arm64' is for another kind of processor. Leave the option out, or build for an x64 platform (--platform).\n")]
    [InlineData("--simd-level", "x86-64-v1", "win-10-x86",
        "cs2x: option '--simd-level' sets the level of x64 processors a program is built for, and platform 'win-10-x86' is for another kind of processor. Leave the option out, or build for an x64 platform (--platform).\n")]
    [InlineData("--simd-vector128", "sse4.2", "wasm-2.0",
        "cs2x: option '--simd-vector128' gives a vector type the SIMD instructions of x64 processors, and platform 'wasm-2.0' is a hosted platform, whose host decides what a program may contain. Leave the option out, or build for an x64 platform (--platform).\n")]
    [InlineData("--simd-vector512", "sse2", "asmjs",
        "cs2x: option '--simd-vector512' gives a vector type the SIMD instructions of x64 processors, and platform 'asmjs' is a hosted platform, whose host decides what a program may contain. Leave the option out, or build for an x64 platform (--platform).\n")]
    public void The_command_line_refuses_a_level_or_a_set_it_cannot_build(string option, string value, string? platform, string message)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "simd", "cli-refused-" + option.TrimStart('-') + "-" + value + (platform == null ? "" : "-" + platform));
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        var arguments = new List<string> { TestEnvironment.ProgramDirectory(Accelerated), "-o", directory, "-q", option, value };
        if (platform != null) arguments.AddRange(new[] { "--platform", platform });
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal(message, refused.Error);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }
}

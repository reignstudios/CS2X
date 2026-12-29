using CS2X.Core.Platforms;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// One way of building a program of Tests/Simd (<see cref="SimdTests"/>): what cs2x is asked for
/// (no SIMD, a SIMD level, instruction sets for vector types, extensions), and what the test does
/// to the C that no option of cs2x does.
/// </summary>
public sealed class SimdBuild
{
    public SimdBuild(string name) => Name = name;

    public string Name { get; }

    /// <summary>False is "cs2x --no-simd": cs2x is given the level and the sets of the build next to it, and nothing is left of them.</summary>
    public bool Simd { get; init; } = true;

    /// <summary>"cs2x --simd-level": "none" without it, as in cs2x, so a build that tests SIMD names its level.</summary>
    public CSimdLevel Level { get; init; } = CSimdLevel.None;

    /// <summary>"cs2x --simd-vector type=set", in the order of CEmitter.SimdVectorTypes; null where the type has what the level gives it.</summary>
    public CSimdSet?[] Sets { get; init; } = new CSimdSet?[5];

    /// <summary>"cs2x --simd-extension": the names as they are written, without the ones they bring.</summary>
    public string[] Extensions { get; init; } = Array.Empty<string>();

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

    /// <summary>A build only the tests of the intrinsics classes make: it differs from another one in nothing a vector type shows.</summary>
    public bool OfIntrinsics { get; init; }

    /// <summary>
    /// Not something cs2x does: the test gives Vector&lt;T&gt;, Vector256&lt;T&gt; and Vector512&lt;T&gt; the
    /// set of AVX-512 by their macros, without the options of the C compiler for it. The source
    /// a build for x86-64-v4 has is then compiled for the instructions of the level of the
    /// build, and can run on this machine.
    /// </summary>
    public bool Lowered512 { get; init; }

    /// <summary>
    /// The options of the build as cs2x has them when it has read its command line: nothing of
    /// the level, the sets and the extensions with "cs2x --no-simd", and every type on the set
    /// the level gives it where it has none of its own (CEmitterOptions.ApplySimdLevel, which
    /// SimdEmitTests has the tests of).
    /// </summary>
    public CEmitterOptions Options()
    {
        var options = new CEmitterOptions { Simd = Simd };
        Apply(options);
        options.ApplyNoSimd();
        options.ApplySimdLevel();
        return options;
    }

    /// <summary>The set of each vector type as the native header sees it: software with "cs2x --no-simd", whatever the build asks for.</summary>
    public int SetOf(int type) => Lowered512 && type is 0 or 3 or 4 ? 4 : (int)(CEmitter.SimdVectorTypes[type].Given(Options()) ?? CSimdSet.Software);

    /// <summary>
    /// The level the program is built for: the one the build names, or the level of the highest
    /// set a vector type was put on. The C compiler is given its instructions for the whole
    /// program, and a processor must have them to run it. None with "cs2x --no-simd".
    /// </summary>
    public CSimdLevel BuildLevel => Options().SimdBuildLevel;

    /// <summary>True for a build every platform has: one without a level, a set or an extension. The others are for one kind of processor only.</summary>
    public bool Everywhere => Level == CSimdLevel.None && Sets.All(set => set == null) && Extensions.Length == 0 && !Lowered512;

    /// <summary>True for a build with SVE, which is for Linux and Windows and not for Visual C++.</summary>
    public bool HasSve => Extensions.Any(name => name.StartsWith("sve", StringComparison.Ordinal));

    /// <summary>True for a build with an extension that is refused for macOS: SVE, and SM4, which no processor of Apple has.</summary>
    public bool NotForMacOS => HasSve || Extensions.Contains("sm4");

    /// <summary>True for a build with SME, which is for macOS and Linux and is refused for Windows.</summary>
    public bool NotForWindows => Extensions.Contains("sme2") || Extensions.Contains("smef64f64");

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
            if (CEmitter.SimdLevelProcessor(Level) is CpuArchitecture ofLevel) return ofLevel;
            foreach (CSimdSet? set in Sets)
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
        options.SimdExtensions.AddRange(Extensions);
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
/// sides and, for each vector type, the instruction sets of the processor: five on x64
/// (software, SSE2, SSE4.2, AVX2, AVX-512), NEON on ARM64, and the vector extension on 64-bit
/// RISC-V (RVV, and RVV of 256 bits). Every program is built in each way that takes a different
/// part of it, and must print the same in all of them:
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
///                (v3-no-simd, v3-c89, v3-intrinsics, v3-stress). At x86-64-v4 a Vector&lt;T&gt;
///                stays at 256 bits; v4-vector-512 puts it on AVX-512.
///   forced-...   a level with "cs2x --simd-vector vector256=avx2" and the like: types on a set
///                above the level (forced-up), below it (forced-down), on AVX-512
///                (forced-avx512), on a set at the level "none" (none-forced).
///   ...-no-simd  a level or sets with "cs2x --no-simd", the master switch that leaves nothing
///                of them (v3-no-simd, v4-no-simd, forced-up-no-simd): the build "none" again,
///                which starts on every x64 processor and has a Vector&lt;T&gt; of 128 bits.
///   ...-512      the test gives the types the set of AVX-512 without its instructions
///                (SimdBuild.Lowered512), so that two things a build with AVX-512 has are run
///                on a machine without AVX-512: a Vector&lt;T&gt; of 512 bits in plain C, which
///                such a build has where the C is C89 (c89-512), and the halves of AVX2 that Visual C++ computes 512 bits with
///                (v3-512-intrinsics). What GCC and Clang compute 512 bits with needs the
///                instructions, so it only runs where the processor has them (v4).
///   ...-extensions  a level with "cs2x --simd-extension": the C compiler may use more
///                instructions in the whole program, and the vector types are what they are
///                without them (v2-extensions, v3-extensions, v4-extensions, neon-extensions,
///                rvv-zb).
///   neon...      ARM64: "cs2x --simd-level armv8-a", which is NEON for every type, alone and
///                with the ways above (neon-no-simd, neon-c89, neon-stress), with types taken
///                off it (neon-forced-down), and NEON for two types at the level "none"
///                (none-forced-neon). A Vector64&lt;T&gt; and a Vector128&lt;T&gt; are one register; a
///                Vector256&lt;T&gt; is two and a Vector512&lt;T&gt; four.
///   armv9...     ARM64 of ARMv9: "cs2x --simd-level armv9-a", which is NEON for every type in
///                a program built for what ARMv9.0-A requires, without SVE (armv9,
///                armv9-no-simd, armv9-stress, armv9-forced-down).
///   sve, sve2... "cs2x --simd-extension sve" at armv8-a and "sve2" at armv9-a: the registers of
///                NEON in a program the C compiler may use SVE for (Clang divides integers in
///                a register with it), which asks for registers of 128 bits when it starts.
///                For Linux and Windows, and not for Visual C++, which refuses the build.
///   rvv...       64-bit RISC-V: "cs2x --simd-level rv64gcv" (rvv), and the same with
///                "--simd-extension zvl256b" (rvv256), alone, with "--no-simd" and the stress
///                mode, with types on the other set or on software (rvv256-mixed,
///                rvv256-forced-down), and sets at the level "none" (none-forced-rvv). A GCC
///                older than 14 gets plain C from all of them; rvv-gnu and rvv256-gnu make it
///                take the side of the vector types (SimdBuild.Gnu), which it computes without
///                the instructions.
///   ...-more, neon-bf16, neon-lut, sme, sve-pmull
///                builds with the extensions the classes of the Extensions namespaces need
///                (v3-more, v4-more, neon-more, sve-more and the others): for the programs of
///                those classes and of the classes of .NET.
/// A build with a level, a set or an extension is for one kind of processor
/// (SimdBuild.Processor): on another it is not part of the test run, which has "none",
/// "no-simd" and "c89" everywhere. Nothing checks that the processor has the instructions of a
/// level or an extension when a program starts (a program with SVE or zvl256b only asks for the
/// width of the registers), so a build for more than the processor of this machine has
/// (TestEnvironment.MachineHas) is built and not run: it would crash at an instruction the
/// processor does not have. Its test reports as skipped once the build has succeeded, never as
/// passed; on a processor that has the instructions, the program must print the same as every
/// other build.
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
/// A compiler that is not installed makes its tests report as skipped, never as passed. So does
/// a compiler that is older than an extension of a build and says that it does not know the
/// option for it (UnknownOption: Clang 14 and "lut"); any other error of a build is a failure.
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
        new("v4-vector-512") { Level = CSimdLevel.V4, Sets = Sets(CSimdSet.Avx512) },
        new("forced-up") { Level = CSimdLevel.V1, Sets = Sets(CSimdSet.Avx2, CSimdSet.Software, CSimdSet.Sse42, CSimdSet.Avx2, CSimdSet.Avx2) },
        new("forced-up-intrinsics") { Level = CSimdLevel.V1, Sets = Sets(CSimdSet.Avx2, CSimdSet.Software, CSimdSet.Sse42, CSimdSet.Avx2, CSimdSet.Avx2), Intrinsics = true },
        new("forced-down") { Level = CSimdLevel.V3, Sets = Sets(CSimdSet.Sse2, CSimdSet.Sse2, CSimdSet.Software, CSimdSet.Sse42, CSimdSet.Sse2) },
        new("forced-down-intrinsics") { Level = CSimdLevel.V3, Sets = Sets(CSimdSet.Sse2, CSimdSet.Sse2, CSimdSet.Software, CSimdSet.Sse42, CSimdSet.Sse2), Intrinsics = true },
        new("forced-up-no-simd") { Level = CSimdLevel.V1, Sets = Sets(CSimdSet.Avx2, CSimdSet.Software, CSimdSet.Sse42, CSimdSet.Avx2, CSimdSet.Avx2), Simd = false },
        new("none-forced") { Sets = Sets(null, null, CSimdSet.Sse2, CSimdSet.Avx2, null) },
        new("forced-avx512") { Level = CSimdLevel.V2, Sets = Sets(CSimdSet.Avx512, null, null, CSimdSet.Avx2, CSimdSet.Avx512) },
        new("c89-512") { Level = CSimdLevel.V1, Lowered512 = true, C89 = true },
        new("v3-512-intrinsics") { Level = CSimdLevel.V3, Lowered512 = true, Intrinsics = true },
        new("v2-extensions") { Level = CSimdLevel.V2, Extensions = new[] { "aes", "pclmulqdq", "sha", "gfni" } },
        new("v3-extensions") { Level = CSimdLevel.V3, Extensions = new[] { "aes", "sha", "gfni", "avxvnni", "vaes", "vpclmulqdq" } },
        new("v4-extensions") { Level = CSimdLevel.V4, Extensions = new[] { "gfni", "vaes", "vpclmulqdq", "avx512vbmi2", "avx512vnni", "avx512ifma", "avx512bitalg", "avx512vpopcntdq", "avx512bf16" } },
        new("v1-extensions") { Level = CSimdLevel.V1, Extensions = new[] { "aes", "pclmulqdq" }, OfIntrinsics = true },
        new("v3-newer") { Level = CSimdLevel.V3, Extensions = new[] { "pclmulqdq", "avxvnni", "avxvnniint8", "avxvnniint16", "serialize" }, OfIntrinsics = true },
        new("v3-more") { Level = CSimdLevel.V3, Extensions = new[] { "sha", "vaes", "avxifma", "avxneconvert", "sha512", "sm3", "sm4" }, OfIntrinsics = true },
        new("v4-more") { Level = CSimdLevel.V4, Extensions = new[] { "sha", "vaes", "avx512ifma", "avx512bitalg", "avx512vpopcntdq", "avx512vp2intersect", "avx512bf16" }, OfIntrinsics = true },

        // ARM64.
        new("neon") { Level = CSimdLevel.ArmV8A },
        new("neon-no-simd") { Level = CSimdLevel.ArmV8A, Simd = false },
        new("neon-c89") { Level = CSimdLevel.ArmV8A, C89 = true },
        new("neon-stress") { Level = CSimdLevel.ArmV8A, Stress = true },
        new("neon-forced-down") { Level = CSimdLevel.ArmV8A, Sets = Sets(CSimdSet.Software, CSimdSet.Software, null, CSimdSet.Software, null) },
        new("none-forced-neon") { Sets = Sets(CSimdSet.Neon, null, null, CSimdSet.Neon, null) },
        new("neon-extensions") { Level = CSimdLevel.ArmV8A, Extensions = new[] { "aes", "crc32", "sha", "dp", "rdm" } },
        new("neon-newer") { Level = CSimdLevel.ArmV8A, Extensions = new[] { "aes", "sha3" }, OfIntrinsics = true },
        new("neon-sm4") { Level = CSimdLevel.ArmV8A, Extensions = new[] { "sm4" }, OfIntrinsics = true }, // not for macOS: no processor of Apple has SM4
        new("neon-more") { Level = CSimdLevel.ArmV8A, Extensions = new[] { "i8mm", "fcma", "jscvt", "frintts", "fp16fml" }, OfIntrinsics = true },
        new("neon-bf16") { Level = CSimdLevel.ArmV8A, Extensions = new[] { "bf16" }, OfIntrinsics = true }, // not for Visual C++, which has no BFloat16
        new("neon-lut") { Level = CSimdLevel.ArmV8A, Extensions = new[] { "lut", "faminmax" }, OfIntrinsics = true },
        new("sme") { Level = CSimdLevel.ArmV8A, Extensions = new[] { "smef64f64" }, OfIntrinsics = true }, // not for Windows
        new("armv9") { Level = CSimdLevel.ArmV9A },
        new("armv9-no-simd") { Level = CSimdLevel.ArmV9A, Simd = false },
        new("armv9-stress") { Level = CSimdLevel.ArmV9A, Stress = true },
        new("armv9-forced-down") { Level = CSimdLevel.ArmV9A, Sets = Sets(CSimdSet.Software, CSimdSet.Software, null, CSimdSet.Neon, null) },
        new("sve") { Level = CSimdLevel.ArmV8A, Extensions = new[] { "sve" } },
        new("sve2") { Level = CSimdLevel.ArmV9A, Extensions = new[] { "sve2" } },
        new("sve2-no-simd") { Level = CSimdLevel.ArmV9A, Extensions = new[] { "sve2" }, Simd = false },
        new("sve2-stress") { Level = CSimdLevel.ArmV9A, Extensions = new[] { "sve2" }, Stress = true },
        new("sve-newer") { Level = CSimdLevel.ArmV8A, Extensions = new[] { "svesha3", "svesm4" }, OfIntrinsics = true },
        new("sve-more") { Level = CSimdLevel.ArmV8A, Extensions = new[] { "sveaes", "svebitperm", "i8mm", "bf16" }, OfIntrinsics = true },
        new("sve-pmull") { Level = CSimdLevel.ArmV8A, Extensions = new[] { "svepmull128" }, OfIntrinsics = true },

        // 64-bit RISC-V.
        new("rvv") { Level = CSimdLevel.Rv64Gcv },
        new("rvv-no-simd") { Level = CSimdLevel.Rv64Gcv, Simd = false },
        new("rvv-gnu") { Level = CSimdLevel.Rv64Gcv, Gnu = true },
        new("rvv-stress") { Level = CSimdLevel.Rv64Gcv, Stress = true },
        new("rvv-zb") { Level = CSimdLevel.Rv64Gcv, Extensions = new[] { "zba", "zbb", "zbc", "zbs" } },
        new("rvv256") { Level = CSimdLevel.Rv64Gcv, Extensions = new[] { "zvl256b" } },
        new("rvv256-no-simd") { Level = CSimdLevel.Rv64Gcv, Extensions = new[] { "zvl256b" }, Simd = false },
        new("rvv256-gnu") { Level = CSimdLevel.Rv64Gcv, Extensions = new[] { "zvl256b" }, Gnu = true },
        new("rvv256-mixed") { Level = CSimdLevel.Rv64Gcv, Extensions = new[] { "zvl256b" }, Sets = Sets(null, CSimdSet.Software, null, null, CSimdSet.Rvv) },
        new("rvv256-forced-down") { Level = CSimdLevel.Rv64Gcv, Extensions = new[] { "zvl256b" }, Sets = Sets(CSimdSet.Rvv, CSimdSet.Rvv, CSimdSet.Software, null, CSimdSet.Rvv) },
        new("none-forced-rvv") { Extensions = new[] { "zvl256b" }, Sets = Sets(null, null, CSimdSet.Rvv, CSimdSet.Rvv256, null) }
    };

    /// <summary>
    /// True for a build that is part of a test run on a machine with that kind of processor: one
    /// for every platform, or one whose level and sets are of the processor. A build with SVE
    /// is not part of a test run on a Mac, where cs2x refuses it, and one with SME not of a
    /// test run on Windows.
    /// </summary>
    public static bool IsFor(SimdBuild build, CpuArchitecture? processor) => build.Everywhere
        || (build.Processor == processor && !(build.NotForMacOS && OperatingSystem.IsMacOS()) && !(build.NotForWindows && OperatingSystem.IsWindows()));

    /// <summary>The builds of this test run, by name: those of a level or a set only on a processor of its kind.</summary>
    public static IEnumerable<string> Builds => AllBuilds
        .Where(build => IsFor(build, TestEnvironment.MachineProcessor) && !build.OfIntrinsics)
        .Select(build => build.Name);

    /// <summary>
    /// The builds that are also made as one C file per type ("cs2x --multi-file"): the ones that
    /// take another part of the native code there (its functions are ordinary functions of
    /// cs2x_vectors.c in C89, and each file of the program compiles the header), and one of each
    /// kind of the others. A level and a set change nothing in how the files are written.
    /// </summary>
    public static IEnumerable<string> MultiFileBuilds => Builds.Where(IsMultiFile);

    public static bool IsMultiFile(string name) => name is "none" or "simd" or "no-simd" or "c89" or "intrinsics" or "stress" or "v3" or "v3-c89" or "forced-up" or "none-forced"
        or "v3-extensions" or "neon" or "neon-c89" or "neon-stress" or "none-forced-neon" or "armv9" or "sve2"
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

    /// <summary>True when the lines of <see cref="FusedDigits"/> may have the fused digits: the compiler is one that fuses, and the program was built for the vector extension of RISC-V ("level" is the level it was built for).</summary>
    public static bool Fuses(CToolchain toolchain, CSimdLevel level) => CBuilder.GccRiscVVectorFuses(toolchain) && level == CSimdLevel.Rv64Gcv;

    /// <summary>
    /// What a program printed, for the comparison with what C# prints: as it is, and for a
    /// compiler that fuses (<see cref="Fuses"/>) with the digits of C# in the lines of
    /// <see cref="FusedDigits"/>. Nothing else of the output is touched, and nothing for any
    /// other compiler, processor or build.
    /// </summary>
    public static string Printed(string output, CToolchain toolchain, CSimdLevel level)
    {
        output = TestEnvironment.NormalizeNewlines(output);
        if (!Fuses(toolchain, level)) return output;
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
    /// "level" is the level the program was built for, which is what the C compiler was given
    /// the instructions of.
    /// </summary>
    private ProcessResult BuildAndRun(string program, string name, CToolchain toolchain, out CSimdLevel level)
    {
        level = CSimdLevel.None;
        SimdBuild build = Build(name);
        Assert.SkipWhen(!IsFor(build, TestEnvironment.MachineProcessor),
            $"The build '{name}' is not for this machine: it asks for the SIMD instructions of another kind of processor, or for an extension its system has none of (SVE or SM4 on macOS, SME on Windows).");

        // The default build and the one with "--no-simd" are the copies every test has; the others are copies of their own.
        string? variant = name is "none" or "no-simd" ? null : name;
        CCompileResult compiled = TestEnvironment.Transpile(program, OutputMode, TestEnvironment.RequiredOptions(program), variant,
            simd: build.Simd, configure: build.Everywhere ? null : build.Apply, stress: build.Stress, prepare: build.ChangesDefines ? build.Prepare : null);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        // The C compiler is given the instructions of the level the build is for and of its extensions,
        // and nothing with "--no-simd", which leaves nothing of the level, the sets and the extensions.
        level = compiled.Emit!.SimdLevel;
        Assert.Equal(build.BuildLevel, level);
        if (build.Simd) Assert.All(build.Extensions, extension => Assert.Contains(extension, compiled.Emit.SimdExtensions));
        else Assert.Empty(compiled.Emit.SimdExtensions);
        Assert.DoesNotContain(compiled.Emit.Defines, define => define.StartsWith("CS2X_CPU_", StringComparison.Ordinal));
        if (!build.Simd) Assert.DoesNotContain(compiled.Emit.Defines, define => define.StartsWith("CS2X_SIMD_", StringComparison.Ordinal));
        Assert.Equal(build.Intrinsics, compiled.Emit.Defines.Contains(TestIntrinsicsDefine));
        Assert.Equal(build.Gnu, compiled.Emit.Defines.Contains(TestGnuDefine));

        // Visual C++ has no SVE vectors and no BFloat16: it refuses the build, and says so.
        if (CBuilder.SimdRefusal(toolchain, compiled.Emit.SimdExtensions) is string refusal)
        {
            CBuildResult refused = CBuilder.Build(compiled.Emit, toolchain);
            Assert.False(refused.Success);
            Assert.Equal(refusal + "\n", refused.Log);
            Assert.Skip($"The build '{name}' is not one for {Compiler}: {refusal}");
        }

        CBuildResult built = CBuilder.Build(compiled.Emit, toolchain, build.C89 ? new CBuildOptions { Standard = CStandard.C89 } : null);

        // A compiler that is older than an extension does not know its option, and says so: nothing can be built with it.
        if (!built.Success && build.Extensions.Length > 0 && UnknownOption(built.Log) is string unknown)
        {
            Assert.Skip($"The {Compiler} of this machine does not know an extension of the build '{name}': {unknown}");
        }
        Assert.True(built.Success, $"Building with {Compiler} ({name}) failed:\n{built.Log}");
        if (build.C89) Assert.Contains(toolchain.Kind == CCompilerKind.Msvc ? " /Za " : " -std=c89 -pedantic-errors ", built.Log);
        TestEnvironment.AssertNoUninitializedRead(built);

        // Nothing checks that the processor has the instructions at the start of a program, so one for more than this machine has is not run.
        Assert.SkipWhen(!TestEnvironment.MachineHas(compiled.Emit.SimdLevel, compiled.Emit.SimdExtensions),
            $"The build '{name}' was built with {Compiler} for the level {CEmitter.SimdLevelName(compiled.Emit.SimdLevel)}" +
            (compiled.Emit.SimdExtensions.Count == 0 ? "" : " with " + string.Join(", ", compiled.Emit.SimdExtensions)) +
            ", which the processor of this machine does not have all of: the program was not run.");

        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
        Assert.True(run.ExitCode == 0, $"Exit code {run.ExitCode}.\nStandard error:\n{run.StandardError}");
        return run;
    }

    // ---- The intrinsics classes ----------------------------------------------------------------

    /// <summary>
    /// The line of a build log in which GCC or Clang says that it does not know an option it was
    /// given for an instruction set (-march=armv8-a+lut with Clang 14, -msm3 with GCC 13), or
    /// null when the log has none: any other error is a failure of the test.
    /// </summary>
    internal static string? UnknownOption(string log)
    {
        foreach (string line in log.Split('\n'))
        {
            // GCC puts the option into typographic quotes where the system has UTF-8, so no quote is looked for.
            string text = line.Trim();
            if (!text.Contains("-m", StringComparison.Ordinal) || text.StartsWith(">", StringComparison.Ordinal)) continue;
            if (text.Contains("the clang compiler does not support", StringComparison.Ordinal)
                || text.Contains("unknown argument", StringComparison.Ordinal)
                || text.Contains("unsupported argument", StringComparison.Ordinal)
                || text.Contains("unrecognized command-line option", StringComparison.Ordinal)
                || text.Contains("invalid feature modifier", StringComparison.Ordinal))
            {
                return text;
            }
        }
        return null;
    }

    internal const string IntrinsicsX86 = "Simd/IntrinsicsX86";
    internal const string IntrinsicsArm = "Simd/IntrinsicsArm";
    internal const string IntrinsicsSve = "Simd/IntrinsicsSve";
    internal const string IntrinsicsExtensionsX86 = "Simd/IntrinsicsExtensionsX86";
    internal const string IntrinsicsExtensionsArm = "Simd/IntrinsicsExtensionsArm";
    internal const string IntrinsicsExtensionsRiscV = "Simd/IntrinsicsExtensionsRiscV";

    /// <summary>
    /// The builds of the test of the intrinsics classes: every level of x64 with and without
    /// extensions, the builds that have no class (no level, "--no-simd", C89), and one of each
    /// other kind of processor, where every method is the call that ends the program.
    /// </summary>
    protected static IEnumerable<TheoryDataRow<string>> IntrinsicsBuildsOf(params string[] names)
    {
        return names.Where(name => IsFor(Build(name), TestEnvironment.MachineProcessor)).Select(name => new TheoryDataRow<string>(name));
    }

    public static IEnumerable<TheoryDataRow<string>> IntrinsicsBuilds() => IntrinsicsBuildsOf("none", "no-simd", "c89", "simd", "v1-extensions", "v2", "v2-extensions",
        "v3", "v3-no-simd", "v3-c89", "v3-extensions", "v3-newer", "v4", "v4-extensions", "neon", "armv9", "rvv");

    /// <summary>The same for the classes of ARM64: both levels, with and without extensions.</summary>
    public static IEnumerable<TheoryDataRow<string>> ArmIntrinsicsBuilds() => IntrinsicsBuildsOf("none", "no-simd", "c89", "neon", "neon-no-simd", "neon-c89", "neon-extensions",
        "neon-newer", "neon-sm4", "armv9", "armv9-no-simd", "simd", "v3", "rvv");

    /// <summary>The same for the SVE classes: the builds with SVE, and those that have none of the classes.</summary>
    public static IEnumerable<TheoryDataRow<string>> SveIntrinsicsBuilds() => IntrinsicsBuildsOf("none", "c89", "neon", "neon-extensions", "armv9", "sve", "sve2", "sve2-no-simd",
        "sve-newer", "simd", "v3", "rvv");

    /// <summary>The same for the classes of System.Runtime.Intrinsics.Extensions.X86: the builds with their extensions, and those that have none of the classes.</summary>
    public static IEnumerable<TheoryDataRow<string>> X64ExtensionsBuilds() => IntrinsicsBuildsOf("none", "no-simd", "c89", "simd", "v2-extensions", "v3", "v3-c89", "v3-extensions",
        "v3-more", "v4", "v4-extensions", "v4-more", "neon", "rvv");

    /// <summary>The same for the classes of System.Runtime.Intrinsics.Extensions.Arm.</summary>
    public static IEnumerable<TheoryDataRow<string>> ArmExtensionsBuilds() => IntrinsicsBuildsOf("none", "no-simd", "c89", "neon", "neon-c89", "neon-newer", "neon-sm4", "neon-more",
        "neon-bf16", "neon-lut", "sme", "armv9", "armv9-no-simd", "sve2", "sve-more", "sve-pmull", "v3", "rvv");

    /// <summary>The same for the classes of System.Runtime.Intrinsics.Extensions.RiscV.</summary>
    public static IEnumerable<TheoryDataRow<string>> RiscVExtensionsBuilds() => IntrinsicsBuildsOf("none", "no-simd", "c89", "rvv", "rvv-no-simd", "rvv-zb", "rvv256", "v3", "neon");

    /// <summary>The kind of processor the classes of an intrinsics test program are of.</summary>
    private static CpuArchitecture ProcessorOfIntrinsics(string program) => program switch
    {
        IntrinsicsX86 or IntrinsicsExtensionsX86 => CpuArchitecture.X64,
        IntrinsicsExtensionsRiscV => CpuArchitecture.RiscV64,
        _ => CpuArchitecture.Arm64
    };

    /// <summary>
    /// True for the programs of the classes .NET does not have (System.Runtime.Intrinsics.Extensions):
    /// their numbers were recorded on processors that have the instructions, and they say "as recorded".
    /// </summary>
    private static bool IsRecorded(string program) => program is IntrinsicsExtensionsX86 or IntrinsicsExtensionsArm or IntrinsicsExtensionsRiscV;

    /// <summary>
    /// What Tests/Simd/IntrinsicsX86, Tests/Simd/IntrinsicsArm and Tests/Simd/IntrinsicsSve print in a build: a line for
    /// each class of System.Runtime.Intrinsics.X86 or System.Runtime.Intrinsics.Arm, in the
    /// order of classes.txt of the program, which has for each class the level (the number of
    /// its CSimdLevel) and the extension it needs, how many methods the program calls, for how
    /// many of them Expected.cs has the number of .NET (all but the forms of AVX10.2, which no
    /// processor has) and, for some, the level that has the class without its extension
    /// (armv9-a has the CRC32 instructions). A class is supported in a build for a level of its
    /// kind of processor that is at least the one of the class and has its extension, and in no
    /// other: not without a level, not with "--no-simd", not in C89 and not on another kind of
    /// processor. A class that needs two extensions names both with a comma (SveI8mm: "sve,i8mm").
    /// The programs of the classes of System.Runtime.Intrinsics.Extensions print the same
    /// lines with "as recorded" (<see cref="IsRecorded"/>).
    /// </summary>
    internal static string ExpectedOfIntrinsics(string program, SimdBuild build)
    {
        CpuArchitecture processor = ProcessorOfIntrinsics(program);
        bool recorded = IsRecorded(program);
        CEmitterOptions options = build.Options();
        int level = !build.C89 && CEmitter.SimdLevelProcessor(options.SimdBuildLevel) == processor ? (int)options.SimdBuildLevel : 0;
        IReadOnlyList<string> extensions = level == 0 ? Array.Empty<string>() : CEmitter.SimdExtensionsOf(options.SimdExtensions, processor);
        var lines = new List<string>();
        foreach (string line in File.ReadAllLines(Path.Combine(TestEnvironment.ProgramDirectory(program), "classes.txt")))
        {
            string[] parts = line.Split(' ');
            int methods = int.Parse(parts[3], System.Globalization.CultureInfo.InvariantCulture);
            int known = int.Parse(parts[4], System.Globalization.CultureInfo.InvariantCulture);
            bool supported = level >= int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture)
                && (parts[2] == "-" || parts[2].Split(',').All(extensions.Contains) || (parts.Length > 5 && level >= int.Parse(parts[5], System.Globalization.CultureInfo.InvariantCulture)));
            if (!supported) lines.Add(parts[0] + ": not supported");
            else if (recorded) lines.Add($"{parts[0]}: {methods} methods, {known} as recorded" + (known == methods ? "" : $", {methods - known} without a recorded result"));
            else lines.Add($"{parts[0]}: {methods} methods, {known} as .NET" + (known == methods ? "" : $", {methods - known} without a result of .NET"));
        }
        lines.Add("done");
        return string.Join("\n", lines) + "\n";
    }

    /// <summary>
    /// Every method of the x64 intrinsics classes computes what .NET computes: the program calls
    /// each one and compares a number made of the results with the one .NET 11 printed for the
    /// same calls (Tests/Simd/IntrinsicsX86.Record). A class is called in the builds that have
    /// it, so a method is held to .NET on a machine whose processor has its instruction set, and
    /// every build compiles every method: one of a class the build does not have is the call
    /// that ends the program. Which classes a build has is part of what the program prints.
    /// </summary>
    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(IntrinsicsBuilds))]
    public void The_x64_intrinsics_classes_compute_what_NET_computes(string build)
    {
        CToolchain? toolchain = CToolchainLocator.Find(Compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{Compiler}' was not found on this machine.");

        ProcessResult run = BuildAndRun(IntrinsicsX86, build, toolchain!);
        Assert.Equal(ExpectedOfIntrinsics(IntrinsicsX86, Build(build)), TestEnvironment.NormalizeNewlines(run.StandardOutput));
    }

    /// <summary>
    /// The same for the ARM64 classes without SVE (Tests/Simd/IntrinsicsArm, recorded with
    /// Tests/Simd/IntrinsicsArm.Record on a processor that has every one of them).
    /// </summary>
    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(ArmIntrinsicsBuilds))]
    public void The_ARM64_intrinsics_classes_compute_what_NET_computes(string build)
    {
        CToolchain? toolchain = CToolchainLocator.Find(Compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{Compiler}' was not found on this machine.");

        ProcessResult run = BuildAndRun(IntrinsicsArm, build, toolchain!);
        Assert.Equal(ExpectedOfIntrinsics(IntrinsicsArm, Build(build)), TestEnvironment.NormalizeNewlines(run.StandardOutput));
    }

    /// <summary>
    /// The same for the SVE classes (Sve, Sve2, SveSha3 and SveSm4; Tests/Simd/IntrinsicsSve,
    /// recorded with Tests/Simd/IntrinsicsSve.Record on a processor that has every one of
    /// them). A build with SVE is for Linux and Windows and not for Visual C++, so those builds
    /// are not there on macOS, and Visual C++ is told that it cannot build them.
    /// </summary>
    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(SveIntrinsicsBuilds))]
    public void The_SVE_intrinsics_classes_compute_what_NET_computes(string build)
    {
        CToolchain? toolchain = CToolchainLocator.Find(Compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{Compiler}' was not found on this machine.");

        ProcessResult run = BuildAndRun(IntrinsicsSve, build, toolchain!);
        Assert.Equal(ExpectedOfIntrinsics(IntrinsicsSve, Build(build)), TestEnvironment.NormalizeNewlines(run.StandardOutput));
    }

    /// <summary>
    /// The classes of System.Runtime.Intrinsics.Extensions.X86, which .NET does not have: each
    /// method computes what was recorded for the same calls on processors that have its
    /// instructions (Tests/Simd/IntrinsicsExtensionsX86; AGENTS.md, "Vectors and SIMD", says
    /// how the numbers are recorded). As with the classes of .NET, a class is called in the
    /// builds that have it, and every build compiles every method.
    /// </summary>
    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(X64ExtensionsBuilds))]
    public void The_x64_extension_classes_compute_what_was_recorded(string build)
    {
        CToolchain? toolchain = CToolchainLocator.Find(Compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{Compiler}' was not found on this machine.");

        ProcessResult run = BuildAndRun(IntrinsicsExtensionsX86, build, toolchain!);
        Assert.Equal(ExpectedOfIntrinsics(IntrinsicsExtensionsX86, Build(build)), TestEnvironment.NormalizeNewlines(run.StandardOutput));
    }

    /// <summary>The same for the classes of System.Runtime.Intrinsics.Extensions.Arm (Tests/Simd/IntrinsicsExtensionsArm).</summary>
    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(ArmExtensionsBuilds))]
    public void The_ARM64_extension_classes_compute_what_was_recorded(string build)
    {
        CToolchain? toolchain = CToolchainLocator.Find(Compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{Compiler}' was not found on this machine.");

        ProcessResult run = BuildAndRun(IntrinsicsExtensionsArm, build, toolchain!);
        Assert.Equal(ExpectedOfIntrinsics(IntrinsicsExtensionsArm, Build(build)), TestEnvironment.NormalizeNewlines(run.StandardOutput));
    }

    /// <summary>
    /// The same for the classes of System.Runtime.Intrinsics.Extensions.RiscV
    /// (Tests/Simd/IntrinsicsExtensionsRiscV). On a machine of another processor the program
    /// is the one that has no class; the builds for RISC-V are made and run by
    /// Tests/CS2X.Tests.RiscV.
    /// </summary>
    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(RiscVExtensionsBuilds))]
    public void The_RISC_V_extension_classes_compute_what_was_recorded(string build)
    {
        CToolchain? toolchain = CToolchainLocator.Find(Compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{Compiler}' was not found on this machine.");

        ProcessResult run = BuildAndRun(IntrinsicsExtensionsRiscV, build, toolchain!);
        Assert.Equal(ExpectedOfIntrinsics(IntrinsicsExtensionsRiscV, Build(build)), TestEnvironment.NormalizeNewlines(run.StandardOutput));
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Programs))]
    public void Prints_the_same_with_and_without_SIMD(string program, string build)
    {
        CToolchain? toolchain = CToolchainLocator.Find(Compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{Compiler}' was not found on this machine.");

        ProcessResult run = BuildAndRun(program, build, toolchain!, out CSimdLevel level);
        Assert.Equal(Expected(program, Build(build)), Printed(run.StandardOutput, toolchain!, level));
    }

    [TheoryWhen(nameof(InThisRun))]
    [InlineData("Simd/FloatBits", "none")]
    [InlineData("Simd/FloatBits", "simd")]
    [InlineData("Simd/FloatBits", "neon")]
    [InlineData("Simd/FloatBits", "armv9")]
    [InlineData("Simd/FloatBits", "sve2")]
    [InlineData("Simd/FloatBits", "rvv")]
    [InlineData("Simd/FloatBits", "no-simd")]
    [InlineData("Simd/Portable", "none")]
    [InlineData("Simd/Portable", "simd")]
    [InlineData("Simd/Portable", "neon")]
    [InlineData("Simd/Portable", "armv9")]
    [InlineData("Simd/Portable", "sve2")]
    [InlineData("Simd/Portable", "rvv")]
    [InlineData("Simd/Portable", "no-simd")]
    public void The_programs_of_every_target_print_the_same_with_and_without_SIMD(string program, string build)
    {
        CToolchain? toolchain = CToolchainLocator.Find(Compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{Compiler}' was not found on this machine.");

        ProcessResult run = BuildAndRun(program, build, toolchain!, out CSimdLevel level);
        Assert.Equal(Expected(program, Build(build)), Printed(run.StandardOutput, toolchain!, level));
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
    [InlineData("v3-extensions", true)]
    [InlineData("neon-extensions", true)]
    [InlineData("armv9", true)]
    [InlineData("armv9-no-simd", false)]
    [InlineData("armv9-stress", true)]
    [InlineData("sve", true)]
    [InlineData("sve2", true)]
    [InlineData("sve2-no-simd", false)]
    [InlineData("sve2-stress", true)]
    [InlineData("rvv-zb", true)]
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

    public static new IEnumerable<TheoryDataRow<string>> IntrinsicsBuilds() => IntrinsicsBuildsOf("none", "c89", "v3", "neon", "rvv");

    public static new IEnumerable<TheoryDataRow<string>> ArmIntrinsicsBuilds() => IntrinsicsBuildsOf("none", "c89", "neon", "v3", "rvv");

    public static new IEnumerable<TheoryDataRow<string>> X64ExtensionsBuilds() => IntrinsicsBuildsOf("none", "c89", "v3", "neon", "rvv");

    public static new IEnumerable<TheoryDataRow<string>> ArmExtensionsBuilds() => IntrinsicsBuildsOf("none", "c89", "neon", "v3", "rvv");

    public static new IEnumerable<TheoryDataRow<string>> RiscVExtensionsBuilds() => IntrinsicsBuildsOf("none", "rvv", "v3", "neon");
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
        Assert.True(SimdTests.Fuses(fusing, CSimdLevel.Rv64Gcv));
        Assert.Equal(exact, SimdTests.Printed(fused, fusing, CSimdLevel.Rv64Gcv));
        Assert.Equal(exact, SimdTests.Printed(exact, fusing, CSimdLevel.Rv64Gcv));
        Assert.Equal(exact, SimdTests.Printed(fused.Replace("\n", "\r\n"), fusing, CSimdLevel.Rv64Gcv));

        // A program of that compiler without the vector extension, and every other compiler, must print what C# prints.
        Assert.Equal(fused, SimdTests.Printed(fused, fusing, CSimdLevel.None));
        foreach (CSimdLevel set in Enum.GetValues<CSimdLevel>())
        {
            if (CEmitter.SimdLevelProcessor(set) != CpuArchitecture.RiscV64) Assert.Equal(fused, SimdTests.Printed(fused, fusing, set));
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

        // "--no-simd" is the master switch: it takes the level, every set and every extension away, in one place, and that is all it is.
        var off = new CEmitterOptions { Simd = false, SimdLevel = CSimdLevel.V4 };
        foreach (CEmitter.SimdVectorType type in CEmitter.SimdVectorTypes) type.Give(off, CSimdSet.Sse2);
        off.SimdExtensions.Add("avx512vnni");
        off.ApplyNoSimd();
        Assert.Equal(CSimdLevel.None, off.SimdLevel);
        Assert.Equal(CSimdLevel.None, off.SimdBuildLevel);
        Assert.All(CEmitter.SimdVectorTypes, type => Assert.Null(type.Given(off)));
        Assert.Empty(off.SimdExtensions);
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
            var arguments = new List<string> { TestEnvironment.ProgramDirectory(Accelerated), "-o", directory, "--output-type", "exe-source", "-q" };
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
        Assert.Equal(plain, Written("cli-no-simd-level", "--simd-level", "x86-64-v3", "--no-simd", "--simd-vector", "vector=avx512,vector128=sse2", "--simd-extension", "aes"));
    }

    [Fact]
    public void The_help_names_the_options()
    {
        TestEnvironment.CommandLineResult help = TestEnvironment.CommandLine("--help");
        Assert.Equal(0, help.ExitCode);
        Assert.Contains("--no-simd", help.Output);
        Assert.DoesNotContain("CS2X_NO_SIMD", help.Output);
        Assert.Contains("--simd-level <" + string.Join("|", CEmitter.SimdLevelNames) + ">", help.Output);
        Assert.Contains("--simd-vector <type>=<set>[,<type>=<set>...]", help.Output);
        Assert.Contains(string.Join("|", CEmitter.SimdSetNames), help.Output);
        Assert.Contains("--simd-extension <name>[,<name>...]", help.Output);

        // Every type and every extension is named there.
        string[] words = help.Output.Split(new[] { ' ', '\n', '\r', ',', '.', ';', ':', '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string type in CEmitter.SimdVectorTypeNames) Assert.Contains(type, words);
        foreach (string extension in CEmitter.SimdExtensionNames) Assert.Contains(extension, words);
    }

    // ---- The SIMD level and the instruction sets of the vector types ------------------------------

    private const string Fixed = "Simd/Fixed";

    /// <summary>
    /// A level and a set are those of one kind of processor, and cs2x refuses them for a platform
    /// of another. These tests read the C and build nothing, so they name the platform the C is
    /// for, and are the same tests on every machine: an x64 platform where nothing else is said.
    /// </summary>
    private static readonly Platform X64 = TestEnvironment.FindPlatform("linux-standard-6 x64")!;
    private static readonly Platform Arm64 = TestEnvironment.FindPlatform("win-11 arm64")!;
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

    // ---- The intrinsics classes ----------------------------------------------------------------

    /// <summary>What a class of a build is, written out by hand for some: the table of the program is the generator's.</summary>
    [Theory]
    [InlineData("none", "Sse2: not supported")]
    [InlineData("no-simd", "Sse2: not supported")]
    [InlineData("c89", "X86Base: not supported")]
    [InlineData("v3-c89", "Avx2: not supported")]
    [InlineData("v3-no-simd", "Sse: not supported")]
    [InlineData("neon", "Sse2: not supported")]
    [InlineData("rvv", "Sse2: not supported")]
    [InlineData("simd", "Sse2: 236 methods, 236 as .NET")]
    [InlineData("simd", "Sse2.X64: 7 methods, 7 as .NET")]
    [InlineData("simd", "Sse3: not supported")]
    [InlineData("simd", "Aes: not supported")]
    [InlineData("v1-extensions", "Aes: 6 methods, 6 as .NET")]
    [InlineData("v1-extensions", "Pclmulqdq: 2 methods, 2 as .NET")]
    [InlineData("v1-extensions", "Pclmulqdq.V256: not supported")]
    [InlineData("v2", "Sse42: 4 methods, 4 as .NET")]
    [InlineData("v2", "Popcnt.X64: 1 methods, 1 as .NET")]
    [InlineData("v2", "Avx: not supported")]
    [InlineData("v2", "Gfni: not supported")]
    [InlineData("v2-extensions", "Gfni: 3 methods, 3 as .NET")]
    [InlineData("v2-extensions", "Gfni.V256: not supported")]
    [InlineData("v3", "Avx2: 285 methods, 285 as .NET")]
    [InlineData("v3", "Bmi2.X64: 4 methods, 4 as .NET")]
    [InlineData("v3", "Fma: 32 methods, 32 as .NET")]
    [InlineData("v3", "AvxVnni: not supported")]
    [InlineData("v3", "Avx512F: not supported")]
    [InlineData("v3-extensions", "AvxVnni: 8 methods, 8 as .NET")]
    [InlineData("v3-extensions", "Gfni.V256: 3 methods, 3 as .NET")]
    [InlineData("v3-extensions", "Gfni.V512: not supported")]
    [InlineData("v3-extensions", "Pclmulqdq: 2 methods, 2 as .NET")] // vpclmulqdq brings pclmulqdq
    [InlineData("v3-extensions", "Pclmulqdq.V256: 2 methods, 2 as .NET")]
    [InlineData("v3-extensions", "Aes: 6 methods, 6 as .NET")]
    [InlineData("v3-extensions", "AvxVnniInt8: not supported")]
    [InlineData("v3-newer", "AvxVnniInt8: 12 methods, 12 as .NET")]
    [InlineData("v3-newer", "AvxVnniInt16: 12 methods, 12 as .NET")]
    [InlineData("v3-newer", "AvxVnniInt8.V512: not supported")]
    [InlineData("v3-newer", "X86Serialize: 1 methods, 1 as .NET")]
    [InlineData("v3-newer", "Pclmulqdq.V256: not supported")]
    [InlineData("v4", "Avx512F: 471 methods, 471 as .NET")]
    [InlineData("v4", "Avx512F.VL: 333 methods, 333 as .NET")]
    [InlineData("v4", "Avx512BW.VL: 88 methods, 88 as .NET")]
    [InlineData("v4", "Avx512Vbmi: not supported")]
    [InlineData("v4", "AvxVnni.V512: not supported")]
    [InlineData("v4-extensions", "Avx512Vbmi: 6 methods, 6 as .NET")] // avx512vbmi2 brings avx512vbmi
    [InlineData("v4-extensions", "Avx512Vbmi2.VL: 16 methods, 16 as .NET")]
    [InlineData("v4-extensions", "AvxVnni.V512: 4 methods, 4 as .NET")] // the class of AVX-512 VNNI
    [InlineData("v4-extensions", "AvxVnni: not supported")]
    [InlineData("v4-extensions", "Gfni.V512: 3 methods, 3 as .NET")]
    [InlineData("v4-extensions", "Pclmulqdq.V512: 2 methods, 2 as .NET")]
    [InlineData("v4-extensions", "AvxVnniInt8.V512: not supported")] // AVX10.2: no build has it
    public void A_build_has_the_intrinsics_classes_of_its_level_and_its_extensions(string build, string line)
    {
        Assert.Contains(line + "\n", SimdTests.ExpectedOfIntrinsics(SimdTests.IntrinsicsX86, SimdTests.Build(build)));
    }

    [Theory]
    [InlineData("none", "AdvSimd: not supported")]
    [InlineData("no-simd", "ArmBase: not supported")]
    [InlineData("c89", "AdvSimd: not supported")]
    [InlineData("neon-c89", "AdvSimd: not supported")]
    [InlineData("neon-no-simd", "AdvSimd.Arm64: not supported")]
    [InlineData("simd", "AdvSimd: not supported")]
    [InlineData("v3", "ArmBase: not supported")]
    [InlineData("rvv", "AdvSimd: not supported")]
    [InlineData("neon", "ArmBase: 5 methods, 5 as .NET")]
    [InlineData("neon", "ArmBase.Arm64: 8 methods, 8 as .NET")]
    [InlineData("neon", "AdvSimd: 1536 methods, 1536 as .NET")]
    [InlineData("neon", "AdvSimd.Arm64: 552 methods, 552 as .NET")]
    [InlineData("neon", "Aes: not supported")]
    [InlineData("neon", "Crc32: not supported")]
    [InlineData("neon", "Rdm.Arm64: not supported")]
    [InlineData("neon-extensions", "Aes: 8 methods, 8 as .NET")]
    [InlineData("neon-extensions", "Crc32: 6 methods, 6 as .NET")]
    [InlineData("neon-extensions", "Crc32.Arm64: 2 methods, 2 as .NET")]
    [InlineData("neon-extensions", "Dp: 12 methods, 12 as .NET")]
    [InlineData("neon-extensions", "Rdm: 24 methods, 24 as .NET")]
    [InlineData("neon-extensions", "Sha1: 6 methods, 6 as .NET")] // "sha" is SHA-1 and SHA-256
    [InlineData("neon-extensions", "Sha256: 4 methods, 4 as .NET")]
    [InlineData("neon-extensions", "Sha3: not supported")]
    [InlineData("neon-newer", "Sha3: 18 methods, 18 as .NET")]
    [InlineData("neon-sm4", "Sm4: 2 methods, 2 as .NET")]
    [InlineData("neon-sm4", "Sha3: not supported")]
    [InlineData("neon-newer", "Sm4: not supported")]
    [InlineData("neon-newer", "Sha1: not supported")]
    [InlineData("neon-newer", "Crc32: not supported")]
    [InlineData("armv9", "Crc32: 6 methods, 6 as .NET")] // ARMv9.0-A requires what ARMv8.5-A has
    [InlineData("armv9", "Dp: 12 methods, 12 as .NET")]
    [InlineData("armv9", "Rdm.Arm64: 12 methods, 12 as .NET")]
    [InlineData("armv9", "Aes: not supported")] // an option of every architecture
    [InlineData("armv9", "Sha256: not supported")]
    [InlineData("armv9-no-simd", "Crc32: not supported")]
    public void A_build_has_the_ARM64_intrinsics_classes_of_its_level_and_its_extensions(string build, string line)
    {
        Assert.Contains(line + "\n", SimdTests.ExpectedOfIntrinsics(SimdTests.IntrinsicsArm, SimdTests.Build(build)));
    }

    /// <summary>
    /// The SVE classes: each in a build with its extension, which brings the ones it builds on,
    /// and none without one. The methods without a result of .NET are the ones that do what the
    /// instruction does where .NET 11 does not (DOCS.md, "The intrinsics classes").
    /// </summary>
    [Theory]
    [InlineData("none", "Sve: not supported")]
    [InlineData("c89", "Sve2: not supported")]
    [InlineData("neon", "Sve: not supported")]
    [InlineData("neon-extensions", "SveSha3: not supported")]
    [InlineData("armv9", "Sve: not supported")] // ARMv9.0-A does not require SVE
    [InlineData("armv9", "Sve2: not supported")]
    [InlineData("v3", "Sve: not supported")]
    [InlineData("rvv", "SveSm4: not supported")]
    [InlineData("sve", "Sve: 1063 methods, 1029 as .NET, 34 without a result of .NET")]
    [InlineData("sve", "Sve2: not supported")]
    [InlineData("sve2", "Sve: 1063 methods, 1029 as .NET, 34 without a result of .NET")]
    [InlineData("sve2", "Sve2: 767 methods, 763 as .NET, 4 without a result of .NET")]
    [InlineData("sve2", "SveSha3: not supported")]
    [InlineData("sve2", "SveSm4: not supported")]
    [InlineData("sve2-no-simd", "Sve: not supported")]
    [InlineData("sve-newer", "Sve: 1063 methods, 1029 as .NET, 34 without a result of .NET")]
    [InlineData("sve-newer", "Sve2: 767 methods, 763 as .NET, 4 without a result of .NET")]
    [InlineData("sve-newer", "SveSha3: 2 methods, 2 as .NET")]
    [InlineData("sve-newer", "SveSm4: 2 methods, 2 as .NET")]
    public void A_build_has_the_SVE_intrinsics_classes_of_its_extensions(string build, string line)
    {
        Assert.Contains(line + "\n", SimdTests.ExpectedOfIntrinsics(SimdTests.IntrinsicsSve, SimdTests.Build(build)));
    }

    /// <summary>
    /// The classes of System.Runtime.Intrinsics.Extensions (the instruction sets .NET has no
    /// class for): each in a build with its extension, or at the level that has its
    /// instructions (F16c: x86-64-v3; HalfConvert: armv8-a; Fcma, Jscvt and Frintts: armv9-a),
    /// and none without one. Sha512 and Sm3 of ARM64 go by sha3 and sm4, which a processor has
    /// them with, and SveI8mm and SveBf16 by SVE and the extension of the same instructions on
    /// NEON registers.
    /// </summary>
    [Theory]
    [InlineData("x86", "none", "Sha: not supported")]
    [InlineData("x86", "v3-c89", "F16c: not supported")]
    [InlineData("x86", "neon", "Vaes: not supported")]
    [InlineData("x86", "simd", "Sha: not supported")]
    [InlineData("x86", "v2-extensions", "Sha: 7 methods, 7 as recorded")] // SHA is an extension of every level
    [InlineData("x86", "v2-extensions", "F16c: not supported")]
    [InlineData("x86", "v3", "F16c: 4 methods, 4 as recorded")] // the psABI puts F16C into x86-64-v3
    [InlineData("x86", "v3", "Vaes: not supported")]
    [InlineData("x86", "v3-extensions", "Vaes: 4 methods, 4 as recorded")]
    [InlineData("x86", "v3-extensions", "Vaes.V512: not supported")]
    [InlineData("x86", "v3-more", "AvxIfma: 4 methods, 4 as recorded")]
    [InlineData("x86", "v3-more", "AvxNeConvert: 14 methods, 14 as recorded")]
    [InlineData("x86", "v3-more", "Sha512: 3 methods, 3 as recorded")]
    [InlineData("x86", "v3-more", "Sm3: 3 methods, 3 as recorded")]
    [InlineData("x86", "v3-more", "Sm4: 4 methods, 4 as recorded")]
    [InlineData("x86", "v3-more", "Avx512Ifma: not supported")]
    [InlineData("x86", "v4", "Avx512Bitalg: not supported")]
    [InlineData("x86", "v4-more", "Vaes.V512: 4 methods, 4 as recorded")]
    [InlineData("x86", "v4-more", "Avx512Bf16.VL: 6 methods, 6 as recorded")]
    [InlineData("x86", "v4-more", "Avx512Vp2intersect.VL: 8 methods, 8 as recorded")]
    [InlineData("x86", "v4-more", "Avx512Vpopcntdq: 4 methods, 4 as recorded")]
    [InlineData("x86", "v4-more", "AvxIfma: not supported")] // the class of the instructions without AVX-512
    [InlineData("arm", "none", "HalfConvert: not supported")]
    [InlineData("arm", "neon-c89", "HalfConvert: not supported")]
    [InlineData("arm", "v3", "Fp16: not supported")]
    [InlineData("arm", "neon", "HalfConvert: 6 methods, 6 as recorded")] // instructions of ARMv8.0-A
    [InlineData("arm", "neon", "Fp16: not supported")]
    [InlineData("arm", "neon", "Fcma: not supported")]
    [InlineData("arm", "armv9", "Fcma: 22 methods, 22 as recorded")] // ARMv9.0-A requires what ARMv8.5-A has
    [InlineData("arm", "armv9", "Jscvt: 1 methods, 1 as recorded")]
    [InlineData("arm", "armv9", "Frintts: 20 methods, 20 as recorded")]
    [InlineData("arm", "armv9", "Fp16: not supported")] // an option of every architecture
    [InlineData("arm", "armv9", "I8mm: not supported")]
    [InlineData("arm", "armv9-no-simd", "Fcma: not supported")]
    [InlineData("arm", "neon-more", "Fp16: 92 methods, 92 as recorded")] // fp16fml brings fp16
    [InlineData("arm", "neon-more", "Fp16Fml: 12 methods, 12 as recorded")]
    [InlineData("arm", "neon-more", "I8mm: 13 methods, 13 as recorded")]
    [InlineData("arm", "neon-more", "Fcma: 22 methods, 22 as recorded")]
    [InlineData("arm", "neon-more", "Bf16: not supported")]
    [InlineData("arm", "neon-bf16", "Bf16: 15 methods, 15 as recorded")]
    [InlineData("arm", "neon-bf16", "SveBf16: not supported")] // needs SVE too
    [InlineData("arm", "neon-lut", "Lut: 8 methods, 8 as recorded")]
    [InlineData("arm", "neon-lut", "Faminmax: 6 methods, 6 as recorded")]
    [InlineData("arm", "neon-newer", "Sha512: 4 methods, 4 as recorded")] // goes by sha3
    [InlineData("arm", "neon-newer", "Sm3: not supported")]
    [InlineData("arm", "neon-sm4", "Sm3: 7 methods, 7 as recorded")] // goes by sm4
    [InlineData("arm", "sme", "Sme: 11 methods, 11 as recorded")] // smef64f64 brings sme2
    [InlineData("arm", "sme", "SmeF64f64: 4 methods, 4 as recorded")]
    [InlineData("arm", "sve2", "SveAes: not supported")]
    [InlineData("arm", "sve2", "SveI8mm: not supported")]
    [InlineData("arm", "sve-more", "SveAes: 4 methods, 4 as recorded")]
    [InlineData("arm", "sve-more", "SveBitperm: 12 methods, 12 as recorded")]
    [InlineData("arm", "sve-more", "SveI8mm: 7 methods, 7 as recorded")]
    [InlineData("arm", "sve-more", "SveBf16: 9 methods, 9 as recorded")]
    [InlineData("arm", "sve-more", "SvePmull128: not supported")] // a processor can have the AES instructions without the product of 64 bits
    [InlineData("arm", "sve-pmull", "SvePmull128: 2 methods, 2 as recorded")]
    [InlineData("arm", "sve-pmull", "SveAes: 4 methods, 4 as recorded")] // svepmull128 brings sveaes
    [InlineData("riscv", "none", "Zba: not supported")]
    [InlineData("riscv", "v3", "Zbb: not supported")]
    [InlineData("riscv", "rvv", "Zba: not supported")]
    [InlineData("riscv", "rvv256", "Zbs: not supported")]
    [InlineData("riscv", "rvv-zb", "Zba: 8 methods, 8 as recorded")]
    [InlineData("riscv", "rvv-zb", "Zbb: 22 methods, 22 as recorded")]
    [InlineData("riscv", "rvv-zb", "Zbc: 3 methods, 3 as recorded")]
    [InlineData("riscv", "rvv-zb", "Zbs: 4 methods, 4 as recorded")]
    public void A_build_has_the_classes_of_the_Extensions_namespaces_of_its_level_and_its_extensions(string processor, string build, string line)
    {
        string program = processor == "x86" ? SimdTests.IntrinsicsExtensionsX86 : processor == "arm" ? SimdTests.IntrinsicsExtensionsArm : SimdTests.IntrinsicsExtensionsRiscV;
        Assert.Contains("\n" + line + "\n", "\n" + SimdTests.ExpectedOfIntrinsics(program, SimdTests.Build(build)));
    }

    /// <summary>
    /// What a compiler that is older than an extension says of its option: a build with an
    /// extension that fails that way is reported as skipped with that line (SimdTests.BuildAndRun),
    /// and every other error of a build is a failure.
    /// </summary>
    [Theory]
    [InlineData("> /usr/bin/clang -march=armv8-a+lut+faminmax a.c\nclang: error: the clang compiler does not support '-march=armv8-a+lut+faminmax'\nExit code 1\n", true)]
    [InlineData("clang: error: unknown argument: '-mavxifma'\n", true)]
    [InlineData("clang: error: unsupported argument 'armv8-a+sme2' to option '-march='\n", true)]
    [InlineData("gcc: error: unrecognized command-line option '-msm3'\n", true)]
    [InlineData("cc1: error: invalid feature modifier 'lut' in '-march=armv8-a+lut'\n", true)]
    [InlineData("cc1: error: invalid feature modifier \u2018sme2\u2019 in \u2018-march=armv8-a+sme2+sme-f64f64\u2019\n", true)]
    [InlineData("> gcc -march=armv8-a+lut a.c\na.c:1:1: error: unknown argument to a macro\n", false)]
    [InlineData("> gcc -march=armv8-a+sha3 a.c\na.c:12:5: error: unknown type name 'float16x8_t'\n", false)]
    [InlineData("a.c:3:1: error: call to undeclared function 'vdotq_s32'\n", false)]
    [InlineData("", false)]
    public void A_compiler_says_in_one_of_these_ways_that_it_does_not_know_an_option(string log, bool unknown)
    {
        Assert.Equal(unknown, SimdTests.UnknownOption(log) != null);
    }

    /// <summary>
    /// The macros the native header of the classes reads the build from are there only in a
    /// program that uses a class: the level, and each extension with the ones it brings.
    /// </summary>
    [Fact]
    public void The_level_and_the_extensions_are_macros_of_a_program_with_an_intrinsics_class()
    {
        static string[] Of(CCompileResult compiled) => compiled.Emit!.Defines.Where(define => define.StartsWith("CS2X_SIMD_LEVEL", StringComparison.Ordinal) || define.StartsWith("CS2X_SIMD_EXTENSION_", StringComparison.Ordinal)).ToArray();

        Assert.Equal(new[] { "CS2X_SIMD_LEVEL=3", "CS2X_SIMD_EXTENSION_AES", "CS2X_SIMD_EXTENSION_PCLMULQDQ", "CS2X_SIMD_EXTENSION_VPCLMULQDQ" },
            Of(With(SimdTests.IntrinsicsX86, "v3-two", options => { options.SimdLevel = CSimdLevel.V3; options.SimdExtensions.Add("aes"); options.SimdExtensions.Add("vpclmulqdq"); options.ApplySimdLevel(); })));
        Assert.Equal(new[] { "CS2X_SIMD_LEVEL=1" }, Of(With(SimdTests.IntrinsicsX86, "v1", options => { options.SimdLevel = CSimdLevel.V1; options.ApplySimdLevel(); })));
        Assert.Empty(Of(Default(SimdTests.IntrinsicsX86)));
        Assert.Empty(Of(With(SimdTests.IntrinsicsX86, "v3-off", options => { options.SimdLevel = CSimdLevel.V3; options.ApplyNoSimd(); options.ApplySimdLevel(); }, simd: false)));

        Assert.Equal(new[] { "CS2X_SIMD_LEVEL=6", "CS2X_SIMD_EXTENSION_AES" },
            Of(With(SimdTests.IntrinsicsArm, "armv9-aes", options => { options.SimdLevel = CSimdLevel.ArmV9A; options.SimdExtensions.Add("aes"); options.ApplySimdLevel(); }, platform: Arm64)));

        // A program without a class has none of them.
        Assert.Empty(Of(With(Fixed, "v3-two", options => { options.SimdLevel = CSimdLevel.V3; options.SimdExtensions.Add("aes"); options.ApplySimdLevel(); })));
    }

    [Fact]
    public void The_names_of_the_levels_the_sets_and_the_types()
    {
        Assert.Equal(new[] { "none", "x86-64-v1", "x86-64-v2", "x86-64-v3", "x86-64-v4", "armv8-a", "armv9-a", "rv64gcv" }, CEmitter.SimdLevelNames);
        Assert.Equal(new[] { "software", "sse2", "sse4.2", "avx2", "avx512", "neon", "rvv", "rvv256" }, CEmitter.SimdSetNames);
        Assert.Equal(new[] { "vector64", "vector128", "vector256", "vector512", "vector" }, CEmitter.SimdVectorTypeNames);
        Assert.Equal(CSimdLevel.ArmV9A, CEmitter.ParseSimdLevel("ARMv9-A"));
        Assert.Equal(CSimdLevel.ArmV8A, CEmitter.ParseSimdLevel("armv8-a"));
        Assert.Equal(CSimdLevel.Rv64Gcv, CEmitter.ParseSimdLevel("RV64GCV"));
        Assert.Null(CEmitter.ParseSimdLevel("rv64gcv_zvl256b")); // registers of 256 bits are an extension
        Assert.Null(CEmitter.ParseSimdLevel("armv7-a")); // no platform is for a 32-bit ARM processor
        Assert.Null(CEmitter.ParseSimdLevel("neon"));
        Assert.Null(CEmitter.ParseSimdLevel("rv64gc"));
        Assert.Equal(CSimdSet.Software, CEmitter.ParseSimdSet("software"));
        Assert.Null(CEmitter.ParseSimdSet("none"));
        Assert.Equal(CSimdSet.Neon, CEmitter.ParseSimdSet("neon"));
        Assert.Equal(CSimdSet.Rvv, CEmitter.ParseSimdSet("rvv"));
        Assert.Equal(CSimdSet.Rvv256, CEmitter.ParseSimdSet("RVV256"));
        Assert.Null(CEmitter.ParseSimdSet("sve"));
        Assert.Null(CEmitter.ParseSimdSet("sve2")); // SVE is an extension: it gives no vector type other registers
        Assert.Null(CEmitter.ParseSimdSet("armv8-a"));

        // A level and a set are each of one kind of processor, and a set needs a level.
        Assert.Null(CEmitter.SimdSetProcessor(CSimdSet.Software));
        foreach (CSimdSet set in new[] { CSimdSet.Sse2, CSimdSet.Sse42, CSimdSet.Avx2, CSimdSet.Avx512 }) Assert.Equal(CpuArchitecture.X64, CEmitter.SimdSetProcessor(set));
        Assert.Equal(CpuArchitecture.Arm64, CEmitter.SimdSetProcessor(CSimdSet.Neon));
        Assert.Equal(CpuArchitecture.RiscV64, CEmitter.SimdSetProcessor(CSimdSet.Rvv));
        Assert.Equal(CpuArchitecture.RiscV64, CEmitter.SimdSetProcessor(CSimdSet.Rvv256));
        Assert.Null(CEmitter.SimdLevelProcessor(CSimdLevel.None));
        foreach (CSimdLevel level in new[] { CSimdLevel.V1, CSimdLevel.V2, CSimdLevel.V3, CSimdLevel.V4 }) Assert.Equal(CpuArchitecture.X64, CEmitter.SimdLevelProcessor(level));
        foreach (CSimdLevel level in new[] { CSimdLevel.ArmV8A, CSimdLevel.ArmV9A }) Assert.Equal(CpuArchitecture.Arm64, CEmitter.SimdLevelProcessor(level));
        Assert.Equal(CpuArchitecture.RiscV64, CEmitter.SimdLevelProcessor(CSimdLevel.Rv64Gcv));
        foreach ((CSimdSet set, CSimdLevel level) in new[]
        {
            (CSimdSet.Software, CSimdLevel.None), (CSimdSet.Sse2, CSimdLevel.V1), (CSimdSet.Sse42, CSimdLevel.V2), (CSimdSet.Avx2, CSimdLevel.V3), (CSimdSet.Avx512, CSimdLevel.V4),
            (CSimdSet.Neon, CSimdLevel.ArmV8A), (CSimdSet.Rvv, CSimdLevel.Rv64Gcv), (CSimdSet.Rvv256, CSimdLevel.Rv64Gcv)
        })
        {
            Assert.Equal(level, CEmitter.SimdSetLevel(set));
            Assert.Equal(CEmitter.SimdSetProcessor(set), CEmitter.SimdLevelProcessor(level));
        }
        Assert.Equal(CSimdLevel.None, new CEmitterOptions().SimdLevel);
        Assert.Equal(CSimdLevel.V1, CEmitter.ParseSimdLevel("x86-64-v1"));
        Assert.Equal(CSimdLevel.V3, CEmitter.ParseSimdLevel("X86-64-V3"));
        Assert.Equal(CSimdLevel.None, CEmitter.ParseSimdLevel("none"));
        Assert.Null(CEmitter.ParseSimdLevel("x86-64-v5"));
        Assert.Null(CEmitter.ParseSimdLevel("avx2"));
        Assert.Equal(CSimdSet.Sse42, CEmitter.ParseSimdSet("sse4.2"));
        Assert.Null(CEmitter.ParseSimdSet("sse4"));
        Assert.Equal(new[] { "vector", "vector64", "vector128", "vector256", "vector512" }, CEmitter.SimdVectorTypes.Select(type => type.Key));
        foreach (CEmitter.SimdVectorType type in CEmitter.SimdVectorTypes) Assert.Null(type.Given(new CEmitterOptions()));
    }

    [Fact]
    public void A_vector_type_is_put_on_a_set_with_its_name_and_the_name_of_the_set()
    {
        IReadOnlyList<(CEmitter.SimdVectorType Type, CSimdSet Set)>? choices = CEmitter.ParseSimdVectorChoices("vector256=avx2, Vector128 = SSE4.2,vector=software", out string? problem);
        Assert.Null(problem);
        Assert.Equal(new[] { ("vector256", CSimdSet.Avx2), ("vector128", CSimdSet.Sse42), ("vector", CSimdSet.Software) }, choices!.Select(choice => (choice.Type.Key, choice.Set)));

        // A type is as wide as it is: a set with wider registers is no set for it. A Vector64<T> is half a register of 128 bits, and a Vector<T> takes any.
        foreach (string wide in new[] { "vector128=avx2", "vector128=avx512", "vector256=avx512", "vector64=avx2", "vector128=rvv256", "vector64=rvv256" })
        {
            Assert.Null(CEmitter.ParseSimdVectorChoices(wide, out problem));
            Assert.StartsWith($"'{wide}': the registers of ", problem);
        }
        Assert.Null(CEmitter.ParseSimdVectorChoices("vector128=avx2", out problem));
        Assert.Equal("'vector128=avx2': the registers of avx2 are wider than Vector128<T> is computed with, which takes software, sse2 or sse4.2.", problem);
        foreach (string fits in new[] { "vector64=sse2", "vector64=neon", "vector128=sse4.2", "vector256=avx2", "vector256=sse2", "vector512=avx512", "vector512=neon", "vector=avx512", "vector=rvv256", "vector256=rvv256", "vector512=rvv256" })
        {
            Assert.NotNull(CEmitter.ParseSimdVectorChoices(fits, out problem));
            Assert.Null(problem);
        }

        foreach (string wrong in new[] { "avx2", "vector256", "vector256=", "=avx2", "vector256=avx2,", "" })
        {
            Assert.Null(CEmitter.ParseSimdVectorChoices(wrong, out problem));
            Assert.Contains(" does not put a vector type on an instruction set. It is --simd-vector <type>=<set>[,<type>=<set>...], with the types vector64, vector128, vector256, vector512, vector and the sets software, sse2, sse4.2, avx2, avx512, neon, rvv, rvv256.", problem);
        }
        Assert.Null(CEmitter.ParseSimdVectorChoices("vector1024=avx2", out problem));
        Assert.Equal("Unknown vector type 'vector1024'. It is --simd-vector <type>=<set> with the type vector64, vector128, vector256, vector512, vector.", problem);
        Assert.Null(CEmitter.ParseSimdVectorChoices("vector256=none", out problem));
        Assert.Equal("Unknown instruction set 'none'. It is --simd-vector <type>=<set> with the set software, sse2, sse4.2, avx2, avx512, neon, rvv, rvv256.", problem);
    }

    [Fact]
    public void A_level_gives_each_vector_type_the_set_it_has_for_it()
    {
        static CSimdSet?[] SetsOf(CEmitterOptions options) => CEmitter.SimdVectorTypes.Select(type => type.Given(options)).ToArray();
        static CSimdSet?[] Five(CSimdSet vector, CSimdSet vector64, CSimdSet vector128, CSimdSet vector256, CSimdSet vector512) => new CSimdSet?[] { vector, vector64, vector128, vector256, vector512 };
        static CSimdSet?[] All(CSimdSet set) => Five(set, set, set, set, set);

        // A type that was put on a set stays on it, and the others get what the level gives them. Doing it twice changes nothing.
        var options = new CEmitterOptions { SimdLevel = CSimdLevel.V3, SimdVector128 = CSimdSet.Software, SimdVector512 = CSimdSet.Sse2 };
        options.ApplySimdLevel();
        Assert.Equal(Five(CSimdSet.Avx2, CSimdSet.Sse42, CSimdSet.Software, CSimdSet.Avx2, CSimdSet.Sse2), SetsOf(options));
        options.ApplySimdLevel();
        Assert.Equal(Five(CSimdSet.Avx2, CSimdSet.Sse42, CSimdSet.Software, CSimdSet.Avx2, CSimdSet.Sse2), SetsOf(options));
        Assert.Equal(CSimdLevel.V3, options.SimdBuildLevel);

        // Without a level every type is plain C. A level gives a type the widest registers it has that are not wider than the type,
        // and a Vector<T> registers of 256 bits where it has them: at x86-64-v4 it stays at 256 bits.
        foreach ((CSimdLevel level, string? extension, CSimdSet?[] sets) in new[]
        {
            (CSimdLevel.None, null, All(CSimdSet.Software)),
            (CSimdLevel.V1, null, All(CSimdSet.Sse2)),
            (CSimdLevel.V2, null, All(CSimdSet.Sse42)),
            (CSimdLevel.V3, null, Five(CSimdSet.Avx2, CSimdSet.Sse42, CSimdSet.Sse42, CSimdSet.Avx2, CSimdSet.Avx2)),
            (CSimdLevel.V4, null, Five(CSimdSet.Avx2, CSimdSet.Sse42, CSimdSet.Sse42, CSimdSet.Avx2, CSimdSet.Avx512)),
            (CSimdLevel.ArmV8A, null, All(CSimdSet.Neon)),
            (CSimdLevel.ArmV9A, null, All(CSimdSet.Neon)),
            (CSimdLevel.ArmV9A, "sve2", All(CSimdSet.Neon)),
            (CSimdLevel.Rv64Gcv, null, All(CSimdSet.Rvv)),
            (CSimdLevel.Rv64Gcv, "zba", All(CSimdSet.Rvv)),
            (CSimdLevel.Rv64Gcv, "zvl256b", Five(CSimdSet.Rvv256, CSimdSet.Rvv, CSimdSet.Rvv, CSimdSet.Rvv256, CSimdSet.Rvv256))
        })
        {
            var leveled = new CEmitterOptions { SimdLevel = level };
            if (extension != null) leveled.SimdExtensions.Add(extension);
            leveled.ApplySimdLevel();
            Assert.Equal(sets, SetsOf(leveled));
            Assert.Equal(level, leveled.SimdBuildLevel);
        }

        // A set above the level raises the level the program is built for, and the level that was asked for is what the other
        // types go by: without one they are plain C, but a type without instructions of its own width goes with the next narrower type.
        var raised = new CEmitterOptions { SimdVector256 = CSimdSet.Avx2 };
        Assert.Equal(CSimdLevel.V3, raised.SimdBuildLevel);
        raised.ApplySimdLevel();
        Assert.Equal(Five(CSimdSet.Software, CSimdSet.Software, CSimdSet.Software, CSimdSet.Avx2, CSimdSet.Avx2), SetsOf(raised));
        Assert.Equal(CSimdLevel.V3, raised.SimdBuildLevel);

        var narrow = new CEmitterOptions { SimdVector128 = CSimdSet.Sse2 };
        narrow.ApplySimdLevel();
        Assert.Equal(Five(CSimdSet.Sse2, CSimdSet.Software, CSimdSet.Sse2, CSimdSet.Sse2, CSimdSet.Sse2), SetsOf(narrow));
        Assert.Equal(CSimdLevel.V1, narrow.SimdBuildLevel);

        // Which of the two sets of 128 bits a level of x64 gives goes by the level the program is built for.
        var wider = new CEmitterOptions { SimdLevel = CSimdLevel.V1, SimdVector512 = CSimdSet.Avx512 };
        wider.ApplySimdLevel();
        Assert.Equal(Five(CSimdSet.Sse42, CSimdSet.Sse42, CSimdSet.Sse42, CSimdSet.Sse42, CSimdSet.Avx512), SetsOf(wider));
        Assert.Equal(CSimdLevel.V4, wider.SimdBuildLevel);

        // So a level is the same build as its sets written out: the same C, macros and instructions for the C compiler.
        CCompileResult v3 = With(Fixed, "v3", leveled => leveled.SimdLevel = CSimdLevel.V3);
        CCompileResult five = With(Fixed, "five-v3", given =>
        {
            given.SimdVector = CSimdSet.Avx2;
            given.SimdVector64 = CSimdSet.Sse42;
            given.SimdVector128 = CSimdSet.Sse42;
            given.SimdVector256 = CSimdSet.Avx2;
            given.SimdVector512 = CSimdSet.Avx2;
        });
        Assert.Equal(v3.Emit!.Defines, five.Emit!.Defines);
        Assert.Equal(v3.Emit.SimdLevel, five.Emit.SimdLevel);
        Assert.Equal(Source(v3), Source(five));
    }

    [Fact]
    public void An_extension_is_named_and_needs_its_level()
    {
        // The names are those of IL2X: one table, each with the kind of processor, the level it needs and what it brings.
        Assert.Equal(new[] { "aes", "pclmulqdq", "gfni", "avxvnni", "vpclmulqdq", "avx512vbmi", "avx512vbmi2", "avx512vnni", "avxvnniint8", "avxvnniint16", "serialize",
            "sha", "vaes", "avx512ifma", "avx512bitalg", "avx512vpopcntdq", "avx512vp2intersect", "avx512bf16", "avxifma", "avxneconvert", "sha512", "sm3", "sm4" },
            CEmitter.SimdExtensions.Where(extension => extension.Processor == CpuArchitecture.X64).Select(extension => extension.Name));
        Assert.Equal(new[] { "aes", "crc32", "dp", "sha", "rdm", "sha3", "sm4", "sve", "sve2", "svesha3", "svesm4", "i8mm", "bf16", "fcma", "jscvt", "frintts", "lut", "faminmax",
            "sveaes", "svepmull128", "svebitperm", "sme2", "smef64f64", "fp16", "fp16fml" },
            CEmitter.SimdExtensions.Where(extension => extension.Processor == CpuArchitecture.Arm64).Select(extension => extension.Name));
        Assert.Equal(new[] { "zba", "zbb", "zbc", "zbs", "zvl256b" },
            CEmitter.SimdExtensions.Where(extension => extension.Processor == CpuArchitecture.RiscV64).Select(extension => extension.Name));
        Assert.All(CEmitter.SimdExtensions, extension => Assert.Equal(extension.Processor, CEmitter.SimdLevelProcessor(extension.Level)));
        Assert.All(CEmitter.SimdExtensions, extension => Assert.All(extension.Brings, brought => Assert.NotNull(CEmitter.FindSimdExtension(brought, extension.Processor))));
        Assert.Equal(CSimdLevel.V1, CEmitter.FindSimdExtension("aes", CpuArchitecture.X64)!.Level);
        Assert.Equal(CSimdLevel.V2, CEmitter.FindSimdExtension("gfni", CpuArchitecture.X64)!.Level);
        Assert.Equal(CSimdLevel.V3, CEmitter.FindSimdExtension("avxvnni", CpuArchitecture.X64)!.Level);
        Assert.Equal(CSimdLevel.V4, CEmitter.FindSimdExtension("avx512vnni", CpuArchitecture.X64)!.Level);
        Assert.All(CEmitter.SimdExtensions.Where(extension => extension.Processor == CpuArchitecture.Arm64), extension => Assert.Equal(CSimdLevel.ArmV8A, extension.Level));
        Assert.Null(CEmitter.FindSimdExtension("neon", CpuArchitecture.Arm64)); // part of the level armv8-a: every such processor has it
        Assert.Null(CEmitter.FindSimdExtension("sve", CpuArchitecture.X64));

        // The option takes a list, and the names as they are written.
        Assert.Equal(new[] { "aes", "sha" }, CEmitter.ParseSimdExtensions("AES, sha", out string? problem));
        Assert.Null(problem);
        Assert.Null(CEmitter.ParseSimdExtensions("aes,avx", out problem));
        Assert.Equal("Unknown SIMD extension 'avx'. It is --simd-extension <name>[,<name>...] with the names " + string.Join(", ", CEmitter.SimdExtensionNames) + ".", problem);
        Assert.Null(CEmitter.ParseSimdExtensions("armv9-a", out problem));
        Assert.StartsWith("Unknown SIMD extension 'armv9-a'. 'armv9-a' is a SIMD level, which --simd-level takes. It is --simd-extension ", problem);

        // What a build has is what was named and what that brings, in the order of the table.
        Assert.Equal(new[] { "aes", "pclmulqdq", "vpclmulqdq", "vaes" }, CEmitter.SimdExtensionsOf(new[] { "vaes", "vpclmulqdq" }, CpuArchitecture.X64));
        Assert.Equal(new[] { "avx512vbmi", "avx512vbmi2" }, CEmitter.SimdExtensionsOf(new[] { "avx512vbmi2" }, CpuArchitecture.X64));
        Assert.Equal(new[] { "sve", "sve2", "sveaes", "svepmull128" }, CEmitter.SimdExtensionsOf(new[] { "svepmull128" }, CpuArchitecture.Arm64));
        Assert.Equal(new[] { "sme2", "smef64f64" }, CEmitter.SimdExtensionsOf(new[] { "smef64f64" }, CpuArchitecture.Arm64));
        Assert.Equal(new[] { "fp16", "fp16fml" }, CEmitter.SimdExtensionsOf(new[] { "fp16fml" }, CpuArchitecture.Arm64));
        Assert.Equal(new[] { "aes" }, CEmitter.SimdExtensionsOf(new[] { "aes" }, CpuArchitecture.Arm64));
        Assert.Empty(CEmitter.SimdExtensionsOf(Array.Empty<string>(), CpuArchitecture.X64));

        NativePlatform linuxArm64 = PlatformCatalog.ForHost(OperatingSystemFamily.Linux, new Version(6, 6), CpuArchitecture.Arm64, 64, Endianness.Little);
        NativePlatform macArm64 = PlatformCatalog.ForHost(OperatingSystemFamily.MacOS, new Version(15, 0), CpuArchitecture.Arm64, 64, Endianness.Little);
        static CEmitterOptions Asked(CSimdLevel level, params string[] extensions)
        {
            var options = new CEmitterOptions { SimdLevel = level };
            options.SimdExtensions.AddRange(extensions);
            return options;
        }

        // An extension needs its level in the level the program is built for, and never raises it.
        Assert.Null(CEmitter.SimdProblem(Asked(CSimdLevel.V1, "aes", "pclmulqdq", "sha", "serialize"), X64));
        Assert.Null(CEmitter.SimdProblem(Asked(CSimdLevel.V4, "aes", "gfni", "avxvnni", "avx512vnni"), X64));
        Assert.Equal("The SIMD extension 'aes' needs the level x86-64-v1, and the program is built for the level none. Name the level (--simd-level x86-64-v1): an extension never raises it.",
            CEmitter.SimdProblem(Asked(CSimdLevel.None, "aes"), X64));
        Assert.Equal("The SIMD extension 'avxvnni' needs the level x86-64-v3, and the program is built for the level x86-64-v2. Name the level (--simd-level x86-64-v3): an extension never raises it.",
            CEmitter.SimdProblem(Asked(CSimdLevel.V2, "gfni", "avxvnni"), X64));
        Assert.Equal("The SIMD extension 'avx512vbmi2' needs the level x86-64-v4, and the program is built for the level x86-64-v3. Name the level (--simd-level x86-64-v4): an extension never raises it.",
            CEmitter.SimdProblem(Asked(CSimdLevel.V3, "avx512vbmi2"), X64));
        // A set that raised the level counts: the level the program is built for is what an extension needs.
        var raised = Asked(CSimdLevel.V1, "avxvnni");
        raised.SimdVector256 = CSimdSet.Avx2;
        Assert.Null(CEmitter.SimdProblem(raised, X64));

        // An extension is one of a kind of processor, and a name is given once.
        Assert.Equal("The SIMD extension 'sve' (--simd-extension) is one of ARM64 processors, and platform 'linux-standard-6 x64' is for another kind of processor. Leave it out, or build for a platform on ARM64 (--arch arm64).",
            CEmitter.SimdProblem(Asked(CSimdLevel.V3, "sve"), X64));
        Assert.Equal("The SIMD extension 'gfni' (--simd-extension) is one of x64 processors, and platform 'win-11 arm64' is for another kind of processor. Leave it out, or build for a platform on x64 (--arch x64).",
            CEmitter.SimdProblem(Asked(CSimdLevel.ArmV8A, "gfni"), Arm64));
        Assert.Equal("The SIMD extension 'aes' is named more than once (--simd-extension).", CEmitter.SimdProblem(Asked(CSimdLevel.V3, "aes", "sha", "aes"), X64));
        Assert.Null(CEmitter.SimdProblem(Asked(CSimdLevel.V3, "aes", "vaes"), X64)); // "vaes" brings "aes", which is not naming it twice
        Assert.StartsWith("Unknown SIMD extension 'avx'. It is --simd-extension ", CEmitter.SimdProblem(Asked(CSimdLevel.V3, "avx"), X64));

        // The same name is an extension of two kinds of processor, each with its own level.
        Assert.Null(CEmitter.SimdProblem(Asked(CSimdLevel.ArmV8A, "aes", "sha", "sm4"), Arm64));
        Assert.Null(CEmitter.SimdProblem(Asked(CSimdLevel.V3, "aes", "sha", "sm4"), X64));
        Assert.Equal("The SIMD extension 'aes' needs the level armv8-a, and the program is built for the level none. Name the level (--simd-level armv8-a): an extension never raises it.",
            CEmitter.SimdProblem(Asked(CSimdLevel.None, "aes"), Arm64));

        // SVE is for Linux and Windows, SM4 is not for macOS, and SME is not for Windows and not for a build with SVE.
        Assert.Null(CEmitter.SimdProblem(Asked(CSimdLevel.ArmV8A, "sve"), linuxArm64));
        Assert.Null(CEmitter.SimdProblem(Asked(CSimdLevel.ArmV9A, "sve2", "svebitperm"), Arm64));
        Assert.Equal("SVE (the SIMD extensions sve, sve2, svesha3, svesm4, sveaes, svepmull128 and svebitperm) is for Linux and Windows, and platform '" + macArm64.FullName + "' is neither: no processor of Apple has SVE.",
            CEmitter.SimdProblem(Asked(CSimdLevel.ArmV8A, "svesha3"), macArm64));
        Assert.Equal("The SIMD extension 'sm4' is not for platform '" + macArm64.FullName + "': no processor of Apple has the SM4 instructions.", CEmitter.SimdProblem(Asked(CSimdLevel.ArmV8A, "sm4"), macArm64));
        Assert.Null(CEmitter.SimdProblem(Asked(CSimdLevel.ArmV8A, "sme2", "i8mm", "bf16", "fp16"), macArm64));
        Assert.Null(CEmitter.SimdProblem(Asked(CSimdLevel.ArmV8A, "smef64f64"), linuxArm64));
        Assert.Equal("SME (the SIMD extensions sme2 and smef64f64) is for macOS and Linux, and platform 'win-11 arm64' is neither.", CEmitter.SimdProblem(Asked(CSimdLevel.ArmV8A, "sme2"), Arm64));
        Assert.Equal("SME (the SIMD extensions sme2 and smef64f64) is not for a build with SVE: a build with SVE is one for registers of 128 bits, and the registers of the streaming mode of SME have a width of their own.",
            CEmitter.SimdProblem(Asked(CSimdLevel.ArmV8A, "sme2", "sve"), linuxArm64));

        // The registers of 256 bits of RISC-V are an extension: the set of them needs it, and with it the level gives it to the wide types.
        Assert.Null(CEmitter.SimdProblem(Asked(CSimdLevel.Rv64Gcv, "zba", "zbb", "zbc", "zbs", "zvl256b"), RiscV));
        var wide = Asked(CSimdLevel.Rv64Gcv);
        wide.SimdVector256 = CSimdSet.Rvv256;
        Assert.Equal("'vector256=rvv256' needs --simd-extension zvl256b: registers of 256 bits are an option of the vector extension of RISC-V, and a program is built for them only when the extension is named.",
            CEmitter.SimdProblem(wide, RiscV));
        wide.SimdExtensions.Add("zvl256b");
        Assert.Null(CEmitter.SimdProblem(wide, RiscV));

        // "--no-simd" leaves nothing of them to refuse.
        var off = Asked(CSimdLevel.None, "aes", "aes", "sve");
        off.Simd = false;
        off.ApplyNoSimd();
        Assert.Null(CEmitter.SimdProblem(off, X64));
    }

    [Fact]
    public void The_levels_of_ARM64_and_RISC_V_give_the_types_the_sets_of_those_processors()
    {
        // ARM64: NEON for every type the program has, which is part of every such processor.
        CCompileResult neon = With(Fixed, "neon", options => options.SimdLevel = CSimdLevel.ArmV8A, platform: Arm64);
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR64=5", "CS2X_SIMD_VECTOR128=5", "CS2X_SIMD_VECTOR256=5", "CS2X_SIMD_VECTOR512=5" }, SetDefines(neon));
        Assert.Equal(CSimdLevel.ArmV8A, neon.Emit!.SimdLevel);
        Assert.Empty(neon.Emit.SimdExtensions);
        Assert.Contains(" * Built with: the SIMD level armv8-a, Vector64<T> computed with NEON, Vector128<T> computed with NEON, Vector256<T> computed with NEON, Vector512<T> computed with NEON.\n", Source(neon));
        Assert.Equal(Code(Default(Fixed, Arm64)), Code(neon));

        // A type that is put on NEON without a level: the wider type without a set of its own goes with it.
        CCompileResult some = With(Fixed, "none-64-neon-256-neon", options =>
        {
            options.SimdVector64 = CSimdSet.Neon;
            options.SimdVector256 = CSimdSet.Neon;
        }, platform: Arm64);
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR64=5", "CS2X_SIMD_VECTOR256=5", "CS2X_SIMD_VECTOR512=5" }, SetDefines(some));
        Assert.Equal(CSimdLevel.ArmV8A, some.Emit!.SimdLevel);

        // ARM64 of ARMv9: the types are on NEON, in a program that is built for what ARMv9.0-A requires. SVE is not part of that.
        CCompileResult armv9 = With(Fixed, "armv9", options => options.SimdLevel = CSimdLevel.ArmV9A, platform: Arm64);
        Assert.Equal(SetDefines(neon), SetDefines(armv9));
        Assert.Equal(CSimdLevel.ArmV9A, armv9.Emit!.SimdLevel);
        Assert.Empty(armv9.Emit.SimdExtensions);
        Assert.Contains(" * Built with: the SIMD level armv9-a, Vector64<T> computed with NEON, Vector128<T> computed with NEON, Vector256<T> computed with NEON, Vector512<T> computed with NEON.\n", Source(armv9));
        Assert.Equal(Code(neon), Code(armv9));

        // SVE2 is an extension: the types stay on NEON, and the build has what the extension brings.
        CCompileResult sve2 = With(Fixed, "sve2", options =>
        {
            options.SimdLevel = CSimdLevel.ArmV9A;
            options.SimdExtensions.Add("sve2");
        }, platform: Arm64);
        Assert.Equal(SetDefines(neon), SetDefines(sve2));
        Assert.Equal(CSimdLevel.ArmV9A, sve2.Emit!.SimdLevel);
        Assert.Equal(new[] { "sve", "sve2" }, sve2.Emit.SimdExtensions);
        Assert.Contains(" * Built with: the SIMD level armv9-a with sve and sve2, Vector64<T> computed with NEON, ", Source(sve2));
        Assert.Equal(Code(neon), Code(sve2));

        // RISC-V: the vector extension, and with the extension for registers of 256 bits that is how wide a Vector<T> is.
        CCompileResult rvv = With(Vectors, "rvv", options => options.SimdLevel = CSimdLevel.Rv64Gcv, platform: RiscV);
        CCompileResult rvv256 = With(Vectors, "rvv256", options =>
        {
            options.SimdLevel = CSimdLevel.Rv64Gcv;
            options.SimdExtensions.Add("zvl256b");
        }, platform: RiscV);
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR=6" }, SetDefines(rvv));
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR=7" }, SetDefines(rvv256));
        Assert.Equal(CSimdLevel.Rv64Gcv, rvv.Emit!.SimdLevel);
        Assert.Equal(CSimdLevel.Rv64Gcv, rvv256.Emit!.SimdLevel);
        Assert.Empty(rvv.Emit.SimdExtensions);
        Assert.Equal(new[] { "zvl256b" }, rvv256.Emit.SimdExtensions);
        Assert.Contains(" * Built with: the SIMD level rv64gcv, Vector<T> computed with RVV.\n", Source(rvv));
        Assert.Contains(" * Built with: the SIMD level rv64gcv with zvl256b, Vector<T> computed with RVV of 256 bits.\n", Source(rvv256));
        string code = Code(Default(Vectors, RiscV));
        Assert.Equal(code, Code(rvv));
        Assert.Equal(code, Code(rvv256));

        // A set for a type replaces the one of the level.
        CCompileResult mixed = With(Fixed, "rvv256-64-software-512-rvv", options =>
        {
            options.SimdLevel = CSimdLevel.Rv64Gcv;
            options.SimdExtensions.Add("zvl256b");
            options.SimdVector64 = CSimdSet.Software;
            options.SimdVector512 = CSimdSet.Rvv;
        }, platform: RiscV);
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR128=6", "CS2X_SIMD_VECTOR256=7", "CS2X_SIMD_VECTOR512=6" }, SetDefines(mixed));
        Assert.Equal(CSimdLevel.Rv64Gcv, mixed.Emit!.SimdLevel);

        // "--no-simd" leaves nothing of them, as on x64.
        foreach ((Platform platform, CSimdLevel level, string extension, string name) in new[] { (Arm64, CSimdLevel.ArmV9A, "sve2", "sve2"), (RiscV, CSimdLevel.Rv64Gcv, "zvl256b", "rvv256") })
        {
            CCompileResult off = With(Fixed, "no-simd-" + name, options =>
            {
                options.SimdLevel = level;
                options.SimdExtensions.Add(extension);
            }, simd: false, platform: platform);
            Assert.Empty(SetDefines(off));
            Assert.Equal(CSimdLevel.None, off.Emit!.SimdLevel);
            Assert.Empty(off.Emit.SimdExtensions);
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
            Assert.Equal(CSimdLevel.None, compiled.Emit!.SimdLevel);
            Assert.Empty(compiled.Emit.SimdExtensions);
            string source = Source(compiled);
            Assert.DoesNotContain("cs2x_require_cpu_level", source);
            Assert.DoesNotContain("CS2X_CPU_", source);
            Assert.DoesNotContain("<T> computed with ", source);
            Assert.DoesNotContain("the SIMD level", source);
        }
    }

    [Fact]
    public void A_level_is_the_macros_of_the_vector_types_and_the_instructions_for_the_C_compiler()
    {
        CCompileResult plain = Default(Vectors);
        CCompileResult v2 = With(Vectors, "v2", options => options.SimdLevel = CSimdLevel.V2);
        CCompileResult v3 = With(Vectors, "v3", options => options.SimdLevel = CSimdLevel.V3);
        CCompileResult v4 = With(Vectors, "v4", options => options.SimdLevel = CSimdLevel.V4);
        CCompileResult wide = With(Vectors, "v4-vector-512", options =>
        {
            options.SimdLevel = CSimdLevel.V4;
            options.SimdVector = CSimdSet.Avx512;
        });

        // Vector<T> is the one vector type of the program, so it is the one that gets its set. At x86-64-v4 it stays at
        // 256 bits unless it is put on AVX-512.
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR=2" }, SetDefines(v2));
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR=3" }, SetDefines(v3));
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR=3" }, SetDefines(v4));
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR=4" }, SetDefines(wide));
        Assert.Equal(CSimdLevel.V2, v2.Emit!.SimdLevel);
        Assert.Equal(CSimdLevel.V3, v3.Emit!.SimdLevel);
        Assert.Equal(CSimdLevel.V4, v4.Emit!.SimdLevel);
        Assert.Equal(CSimdLevel.V4, wide.Emit!.SimdLevel);

        string source = Source(v3);
        Assert.Contains(" * Built with: the SIMD level x86-64-v3, Vector<T> computed with AVX2.\n", source);
        Assert.Contains("#ifndef CS2X_SIMD_VECTOR\n#define CS2X_SIMD_VECTOR 3\n#endif\n", source);
        Assert.Contains(" * Built with: the SIMD level x86-64-v4, Vector<T> computed with AVX2.\n", Source(v4));
        Assert.Contains(" * Built with: the SIMD level x86-64-v4, Vector<T> computed with AVX-512.\n", Source(wide));

        // Nothing else: the C of the program is the same at every level, and no program checks that the processor has the instructions.
        string code = Code(plain);
        foreach (CCompileResult level in new[] { v2, v3, v4, wide })
        {
            Assert.Equal(code, Code(level));
            Assert.DoesNotContain("cs2x_require_cpu_level", Source(level));
            Assert.DoesNotContain("CS2X_CPU_", Source(level));
            Assert.DoesNotContain("cpuid", Source(level));
        }

        // A level is about the whole program: one without vector types is built for it too, with the same C and no macro.
        CCompileResult hello = With(Plain, "v3", options => options.SimdLevel = CSimdLevel.V3);
        Assert.Empty(SetDefines(hello));
        Assert.Equal(CSimdLevel.V3, hello.Emit!.SimdLevel);
        Assert.Contains(" * Built with: the SIMD level x86-64-v3.\n", Source(hello));
        Assert.Equal(Code(Default(Plain)), Code(hello));

        // An extension is one more thing the C compiler may use: the build has it and what it brings, and the C is the same.
        CCompileResult extended = With(Vectors, "v3-vaes-sha", options =>
        {
            options.SimdLevel = CSimdLevel.V3;
            options.SimdExtensions.AddRange(new[] { "vaes", "sha" });
        });
        Assert.Equal(SetDefines(v3), SetDefines(extended));
        Assert.Equal(CSimdLevel.V3, extended.Emit!.SimdLevel);
        Assert.Equal(new[] { "aes", "sha", "vaes" }, extended.Emit.SimdExtensions);
        Assert.Contains(" * Built with: the SIMD level x86-64-v3 with aes and sha and vaes, Vector<T> computed with AVX2.\n", Source(extended));
        Assert.Equal(code, Code(extended));
        Assert.Empty(v3.Emit.SimdExtensions);
    }

    [Fact]
    public void A_program_asks_for_the_width_of_the_registers_where_the_C_compiler_cannot_know_it()
    {
        // The two things a build trusts the processor with that an instruction would not fail on: the width of the registers
        // of SVE and of the vector extension of RISC-V. They are asked for when the program starts, in the native runtime,
        // behind the macros the C compiler has for a build with them, so the C is the same in every build.
        string source = Source(Default(Plain));
        Assert.Contains("static void cs2x_require_sve_width(void)", source);
        Assert.Contains("static void cs2x_require_rvv_width(void)", source);
        Assert.Contains("defined(__ARM_FEATURE_SVE)", source);
        Assert.Contains("defined(__riscv_zvl256b)", source);
        int start = source.IndexOf("void cs2x_runtime_init(const cs2x_type* string_type)\n{", StringComparison.Ordinal);
        Assert.True(start >= 0);
        string init = source.Substring(start, source.IndexOf("\n}\n", start, StringComparison.Ordinal) - start);
        int own = init.IndexOf("cs2x_require_own_processor();", StringComparison.Ordinal);
        int sve = init.IndexOf("cs2x_require_sve_width();", StringComparison.Ordinal);
        int rvv = init.IndexOf("cs2x_require_rvv_width();", StringComparison.Ordinal);
        Assert.True(own >= 0 && sve > own && rvv > sve, init);
    }

    [Fact]
    public void A_set_for_a_vector_type_replaces_the_one_of_the_level()
    {
        // Without a level: the type with a set has SIMD, a wider type without instructions of its own width goes with it,
        // and the program is built for the level of the set.
        CCompileResult up = With(Fixed, "256-avx2", options => options.SimdVector256 = CSimdSet.Avx2);
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR256=3", "CS2X_SIMD_VECTOR512=3" }, SetDefines(up));
        Assert.Equal(CSimdLevel.V3, up.Emit!.SimdLevel);
        Assert.Contains(" * Built with: the SIMD level x86-64-v3, Vector256<T> computed with AVX2, Vector512<T> computed with AVX2.\n", Source(up));

        // With a level: the types with a set of their own have it, the others what the level gives them.
        CCompileResult down = With(Fixed, "v3-128-software-512-sse2", options =>
        {
            options.SimdLevel = CSimdLevel.V3;
            options.SimdVector128 = CSimdSet.Software;
            options.SimdVector512 = CSimdSet.Sse2;
        });
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR64=2", "CS2X_SIMD_VECTOR256=3", "CS2X_SIMD_VECTOR512=1" }, SetDefines(down));
        Assert.Equal(CSimdLevel.V3, down.Emit!.SimdLevel);
        Assert.Contains(" * Built with: the SIMD level x86-64-v3, Vector64<T> computed with SSE4.2, Vector256<T> computed with AVX2, Vector512<T> computed with SSE2.\n", Source(down));

        // The level x86-64-v1: every type has SSE2, which is part of every x64 processor.
        CCompileResult v1 = With(Fixed, "v1", options => options.SimdLevel = CSimdLevel.V1);
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR64=1", "CS2X_SIMD_VECTOR128=1", "CS2X_SIMD_VECTOR256=1", "CS2X_SIMD_VECTOR512=1" }, SetDefines(v1));
        Assert.Equal(CSimdLevel.V1, v1.Emit!.SimdLevel);
        Assert.Contains(" * Built with: the SIMD level x86-64-v1, Vector64<T> computed with SSE2, Vector128<T> computed with SSE2, Vector256<T> computed with SSE2, Vector512<T> computed with SSE2.\n", Source(v1));

        // The level "none" written out is the build without a level: every type is plain C, and a type without a macro is that.
        CCompileResult none = With(Fixed, "none", options => options.SimdLevel = CSimdLevel.None);
        Assert.Empty(SetDefines(none));
        Assert.Equal(CSimdLevel.None, none.Emit!.SimdLevel);
        Assert.Equal(Source(Default(Fixed)), Source(none));

        // Without a level the types that are narrower than every type with a set are plain C.
        CCompileResult one = With(Fixed, "none-128-sse2-256-avx2", options =>
        {
            options.SimdVector128 = CSimdSet.Sse2;
            options.SimdVector256 = CSimdSet.Avx2;
        });
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR128=1", "CS2X_SIMD_VECTOR256=3", "CS2X_SIMD_VECTOR512=3" }, SetDefines(one));
        Assert.Equal(CSimdLevel.V3, one.Emit!.SimdLevel);

        CCompileResult sse2 = With(Fixed, "none-128-sse2", options => options.SimdVector128 = CSimdSet.Sse2);
        Assert.Equal(new[] { "CS2X_SIMD_VECTOR128=1", "CS2X_SIMD_VECTOR256=1", "CS2X_SIMD_VECTOR512=1" }, SetDefines(sse2));
        Assert.Equal(CSimdLevel.V1, sse2.Emit!.SimdLevel);
        Assert.Contains(" * Built with: the SIMD level x86-64-v1, Vector128<T> computed with SSE2, Vector256<T> computed with SSE2, Vector512<T> computed with SSE2.\n", Source(sse2));

        // A set for a type the program does not use gives it no macro, and still raises the level the whole program is built for:
        // this program has Vector4, and Vector for its IsHardwareAccelerated.
        CCompileResult unused = With(Accelerated, "512-avx512", options =>
        {
            options.SimdVector512 = CSimdSet.Avx512;
            options.SimdVector256 = CSimdSet.Avx2;
            options.SimdVector64 = CSimdSet.Software;
        });
        Assert.Empty(SetDefines(unused));
        Assert.Equal(CSimdLevel.V4, unused.Emit!.SimdLevel);
        Assert.Contains(" * Built with: the SIMD level x86-64-v4.\n", Source(unused));
        Assert.Equal(Code(Default(Accelerated)), Code(unused));
    }

    [Fact]
    public void No_SIMD_turns_the_level_the_sets_of_the_types_and_the_extensions_off()
    {
        // The build is the one without a level, a set and an extension, whatever they are: the same C, and nothing for the C compiler.
        static void IsTheBuildWithoutOptions(string program, CCompileResult off)
        {
            CCompileResult plain = Default(program);
            Assert.Empty(SetDefines(off));
            Assert.Equal(CSimdLevel.None, off.Emit!.SimdLevel);
            Assert.Empty(off.Emit.SimdExtensions);
            Assert.Equal(plain.Emit!.Defines, off.Emit.Defines);
            Assert.Equal(Source(plain), Source(off));
        }

        // A set for a type.
        IsTheBuildWithoutOptions(Fixed, With(Fixed, "no-simd-256-avx2", options => options.SimdVector256 = CSimdSet.Avx2, simd: false));

        // The set of Vector<T> is how wide it is, and nothing is left of that either: 128 bits.
        IsTheBuildWithoutOptions(Vectors, With(Vectors, "no-simd-avx2", options => options.SimdVector = CSimdSet.Avx2, simd: false));

        // The level, which is about the whole program.
        IsTheBuildWithoutOptions(Vectors, With(Vectors, "no-simd-v3", options => options.SimdLevel = CSimdLevel.V3, simd: false));
        IsTheBuildWithoutOptions(Plain, With(Plain, "no-simd-v3", options => options.SimdLevel = CSimdLevel.V3, simd: false));

        // All of it at once.
        IsTheBuildWithoutOptions(Fixed, With(Fixed, "no-simd-v4-all", options =>
        {
            options.SimdLevel = CSimdLevel.V4;
            foreach (CEmitter.SimdVectorType type in CEmitter.SimdVectorTypes) type.Give(options, CSimdSet.Sse2);
            options.SimdExtensions.AddRange(new[] { "aes", "avx512vnni" });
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
    public void The_command_line_takes_the_level_the_sets_and_the_extensions_for_the_C_target()
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "simd", "cli-level");
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(
            TestEnvironment.ProgramDirectory(Fixed), "-o", directory, "--output-type", "exe-source", "-q", "--platform", "linux-standard-6 x64", "--simd-level", "x86-64-v2",
            "--simd-vector", "vector256=avx2,vector64=software", "--simd-extension", "aes,sha", "--simd-vector", "vector512=sse4.2", "--simd-extension", "gfni");
        Assert.True(written.ExitCode == 0, written.Error);
        string source = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "Fixed.c")));
        Assert.Contains(" * Built with: the SIMD level x86-64-v3 with aes and gfni and sha, Vector128<T> computed with SSE4.2, Vector256<T> computed with AVX2, Vector512<T> computed with SSE4.2.\n", source);
        Assert.DoesNotContain("#define CS2X_CPU_", source);
        foreach (string define in new[] { "CS2X_SIMD_VECTOR128 2", "CS2X_SIMD_VECTOR256 3", "CS2X_SIMD_VECTOR512 2" })
        {
            Assert.Contains("#define " + define + "\n", source);
        }
        Assert.DoesNotContain("#define CS2X_SIMD_VECTOR64 2\n", source); // "software" for the type: it has no macro, and a type without one is plain C
        Assert.DoesNotContain("#define CS2X_SIMD_VECTOR 2\n", source); // the program has no Vector<T>

        // "--no-simd" with a level, a set for a type and an extension is no error: it turns them off, and the C is the one without them.
        // That is so for a platform that has no such level, sets and extensions as well, where they are refused without it.
        foreach (string platform in new[] { "linux-standard-6 x64", "win-10 arm64" })
        {
            string plain = Path.Combine(TestEnvironment.ArtifactsDirectory, "simd", "cli-level-plain-" + TestEnvironment.PathName(platform));
            string off = Path.Combine(TestEnvironment.ArtifactsDirectory, "simd", "cli-level-no-simd-" + TestEnvironment.PathName(platform));
            foreach (string folder in new[] { plain, off })
            {
                if (Directory.Exists(folder)) Directory.Delete(folder, recursive: true);
            }
            written = TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory(Fixed), "-o", plain, "--output-type", "exe-source", "-q", "--platform", platform);
            Assert.True(written.ExitCode == 0, written.Error);
            written = TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory(Fixed), "-o", off, "--output-type", "exe-source", "-q", "--platform", platform,
                "--simd-level", "x86-64-v3", "--no-simd", "--simd-vector", "vector256=avx2", "--simd-extension", "avxvnni,gfni");
            Assert.True(written.ExitCode == 0, written.Error);
            source = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(off, "Fixed.c")));
            Assert.DoesNotContain("CS2X_SIMD_VECTOR256 3", source);
            Assert.DoesNotContain("#define CS2X_CPU_", source);
            Assert.Equal(TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(plain, "Fixed.c"))), source);

            // The level "none" and the set "software" ask for nothing: they are the build without options, on every platform.
            if (Directory.Exists(off)) Directory.Delete(off, recursive: true);
            written = TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory(Fixed), "-o", off, "--output-type", "exe-source", "-q", "--platform", platform, "--simd-level", "none", "--simd-vector", "vector512=software");
            Assert.True(written.ExitCode == 0, written.Error);
            Assert.Equal(TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(plain, "Fixed.c"))), TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(off, "Fixed.c"))));
        }
    }

    private const string LevelNames = "none, x86-64-v1, x86-64-v2, x86-64-v3, x86-64-v4, armv8-a, armv9-a, rv64gcv";
    private const string SetNames = "software, sse2, sse4.2, avx2, avx512, neon, rvv, rvv256";

    [Theory]
    [InlineData("--simd-level", "x86-64-v5", null, "cs2x: unknown SIMD level 'x86-64-v5'. It is --simd-level " + LevelNames + ".\n")]
    [InlineData("--simd-level", "avx2", null, "cs2x: unknown SIMD level 'avx2'. It is --simd-level " + LevelNames + ".\n")]
    [InlineData("--simd-level", "rv64gcv_zvl256b", null, "cs2x: unknown SIMD level 'rv64gcv_zvl256b'. It is --simd-level " + LevelNames + ".\n")]
    [InlineData("--simd-vector", "avx2", null, "cs2x: 'avx2' does not put a vector type on an instruction set. It is --simd-vector <type>=<set>[,<type>=<set>...], with the types vector64, vector128, vector256, vector512, vector and the sets " + SetNames + ".\n")]
    [InlineData("--simd-vector", "vector256=avx", null, "cs2x: unknown instruction set 'avx'. It is --simd-vector <type>=<set> with the set " + SetNames + ".\n")]
    [InlineData("--simd-vector", "vector256=none", null, "cs2x: unknown instruction set 'none'. It is --simd-vector <type>=<set> with the set " + SetNames + ".\n")]
    [InlineData("--simd-vector", "vector=x86-64-v3", null, "cs2x: unknown instruction set 'x86-64-v3'. It is --simd-vector <type>=<set> with the set " + SetNames + ".\n")]
    [InlineData("--simd-vector", "vector1024=avx2", null, "cs2x: unknown vector type 'vector1024'. It is --simd-vector <type>=<set> with the type vector64, vector128, vector256, vector512, vector.\n")]
    [InlineData("--simd-vector", "vector128=avx2", null, "cs2x: 'vector128=avx2': the registers of avx2 are wider than Vector128<T> is computed with, which takes software, sse2 or sse4.2.\n")]
    [InlineData("--simd-vector", "vector256=avx2,vector256=sse2", null, "cs2x: vector256 is put on an instruction set more than once (--simd-vector).\n")]
    [InlineData("--simd-level", "armv8-a", "win-11 x64",
        "cs2x: option '--simd-level' sets the level of ARM64 processors a program is built for, and platform 'win-11 x64' is for another kind of processor. Leave the option out, or build for a platform on ARM64 (--arch arm64).\n")]
    [InlineData("--simd-vector", "vector128=neon", "linux-standard-6 x64",
        "cs2x: option '--simd-vector' gives a vector type the SIMD instructions of ARM64 processors, and platform 'linux-standard-6 x64' is for another kind of processor. Leave the option out, or build for a platform on ARM64 (--arch arm64).\n")]
    [InlineData("--simd-level", "rv64gcv", "win-11 arm64",
        "cs2x: option '--simd-level' sets the level of 64-bit RISC-V processors a program is built for, and platform 'win-11 arm64' is for another kind of processor. Leave the option out, or build for a platform on 64-bit RISC-V (--arch riscv64), which so far is Linux.\n")]
    [InlineData("--simd-vector", "vector=rvv256", "wasm-2.0",
        "cs2x: option '--simd-vector' gives a vector type the SIMD instructions of 64-bit RISC-V processors, and platform 'wasm-2.0' is a hosted platform, whose host decides what a program may contain. Leave the option out, or build for a platform on 64-bit RISC-V (--arch riscv64), which so far is Linux.\n")]
    [InlineData("--simd-level", "x86-64-v3", "win-10 arm64",
        "cs2x: option '--simd-level' sets the level of x64 processors a program is built for, and platform 'win-10 arm64' is for another kind of processor. Leave the option out, or build for a platform on x64 (--arch x64).\n")]
    [InlineData("--simd-level", "x86-64-v1", "win-10 x86",
        "cs2x: option '--simd-level' sets the level of x64 processors a program is built for, and platform 'win-10 x86' is for another kind of processor. Leave the option out, or build for a platform on x64 (--arch x64).\n")]
    [InlineData("--simd-vector", "vector128=sse4.2", "wasm-2.0",
        "cs2x: option '--simd-vector' gives a vector type the SIMD instructions of x64 processors, and platform 'wasm-2.0' is a hosted platform, whose host decides what a program may contain. Leave the option out, or build for a platform on x64 (--arch x64).\n")]
    [InlineData("--simd-vector", "vector512=sse2", "asmjs",
        "cs2x: option '--simd-vector' gives a vector type the SIMD instructions of x64 processors, and platform 'asmjs' is a hosted platform, whose host decides what a program may contain. Leave the option out, or build for a platform on x64 (--arch x64).\n")]
    [InlineData("--simd-extension", "aes", "linux-standard-6 x64",
        "cs2x: the SIMD extension 'aes' needs the level x86-64-v1, and the program is built for the level none. Name the level (--simd-level x86-64-v1): an extension never raises it.\n")]
    [InlineData("--simd-extension", "sve2", "win-11 x64",
        "cs2x: the SIMD extension 'sve2' (--simd-extension) is one of ARM64 processors, and platform 'win-11 x64' is for another kind of processor. Leave it out, or build for a platform on ARM64 (--arch arm64).\n")]
    [InlineData("--simd-extension", "aes", "wasm-2.0",
        "cs2x: the SIMD extension 'aes' (--simd-extension) is one of x64 and ARM64 processors, and platform 'wasm-2.0' is a hosted platform, whose host decides what a program may contain. Leave it out, or build for a platform on x64 (--arch x64).\n")]
    public void The_command_line_refuses_a_level_a_set_or_an_extension_it_cannot_build(string option, string value, string? platform, string message)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "simd", "cli-refused-" + option.TrimStart('-') + "-" + value.Replace('=', '-').Replace(',', '-') + (platform == null ? "" : "-" + TestEnvironment.PathName(platform)));
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        var arguments = new List<string> { TestEnvironment.ProgramDirectory(Accelerated), "-o", directory, "-q", option, value };
        if (platform != null) arguments.AddRange(new[] { "--platform", platform });
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal(message, refused.Error);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    [Fact]
    public void The_command_line_says_which_names_an_extension_has()
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "simd", "cli-refused-extension-names");
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory(Accelerated), "-o", directory, "-q", "--simd-extension", "avx");
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal("cs2x: unknown SIMD extension 'avx'. It is --simd-extension <name>[,<name>...] with the names " + string.Join(", ", CEmitter.SimdExtensionNames) + ".\n", refused.Error);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");

        // A name is given once, whether in one option or in two.
        foreach (string[] twice in new[] { new[] { "--simd-extension", "aes,sha,aes" }, new[] { "--simd-extension", "aes", "--simd-extension", "aes" } })
        {
            var arguments = new List<string> { TestEnvironment.ProgramDirectory(Accelerated), "-o", directory, "-q", "--platform", "linux-standard-6 x64", "--simd-level", "x86-64-v3" };
            arguments.AddRange(twice);
            refused = TestEnvironment.CommandLine(arguments.ToArray());
            Assert.Equal(2, refused.ExitCode);
            Assert.Equal("cs2x: the SIMD extension 'aes' is named more than once (--simd-extension).\n", refused.Error);
            Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
        }

        // A type is put on a set once, also across two options.
        refused = TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory(Accelerated), "-o", directory, "-q", "--platform", "linux-standard-6 x64",
            "--simd-vector", "vector256=avx2", "--simd-vector", "vector128=sse2,vector256=avx2");
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal("cs2x: vector256 is put on an instruction set more than once (--simd-vector).\n", refused.Error);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }
}

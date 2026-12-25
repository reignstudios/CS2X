using CS2X.Core.Platforms;

namespace CS2X.Emitter.C.Toolchain;

/// <summary>
/// Visual C++ versions whose optimizer compiles correct C wrongly, and what an optimized build
/// with them is given in place of /O2.
/// </summary>
public sealed class MsvcOptimizerFault
{
    internal MsvcOptimizerFault(int first, int last, CpuArchitecture? architecture, string versions, string turnedOff, IReadOnlyList<string> optimizeOptions, string tested, string fault)
    {
        FirstCompilerVersion = first;
        LastCompilerVersion = last;
        Architecture = architecture;
        Versions = versions;
        TurnedOff = turnedOff;
        OptimizeOptions = optimizeOptions;
        Tested = tested;
        Fault = fault;
    }

    /// <summary>The first compiler version that is affected, as <see cref="CToolchain.MsvcVersion"/> has it: 1910 for cl 19.10.</summary>
    public int FirstCompilerVersion { get; }

    /// <summary>The last compiler version that is affected.</summary>
    public int LastCompilerVersion { get; }

    /// <summary>
    /// The processor the compiler builds for where it has the fault, or null when it has it for
    /// every one. Visual C++ is one compiler for each processor it builds for, and a fault in
    /// how the code of one is made is not in the others.
    /// </summary>
    public CpuArchitecture? Architecture { get; }

    /// <summary>The versions, for people: "Visual C++ 14.10 to 14.16 (Visual Studio 2017)".</summary>
    public string Versions { get; }

    /// <summary>The optimization that is turned off, as the compiler names it: "/Og", or several: "/d2slp-reductions, /d2loop-reroller and /d2ssa-bit-track-opt".</summary>
    public string TurnedOff { get; }

    /// <summary>What an optimized build is given in place of /O2.</summary>
    public IReadOnlyList<string> OptimizeOptions { get; }

    /// <summary>The versions the fault was seen with.</summary>
    public string Tested { get; }

    /// <summary>What goes wrong, in one sentence.</summary>
    public string Fault { get; }

    public bool Covers(int compilerVersion) => compilerVersion >= FirstCompilerVersion && compilerVersion <= LastCompilerVersion;

    /// <summary>True for a compiler of that version that builds for that processor.</summary>
    public bool Covers(int compilerVersion, CpuArchitecture architecture) => Covers(compilerVersion) && (Architecture == null || Architecture == architecture);
}

/// <summary>
/// The one list of Visual C++ versions that are used without a part of their optimizer, and of
/// what is turned off for each.
///
/// The rule: a compiler whose optimizer compiles correct C wrongly is never given that
/// optimization, whatever platform it builds for. Its programs run slower, and they are right.
/// The generated C is the same for every compiler; nothing in the emitter knows this list.
/// The rule goes by the version of the compiler (<see cref="CToolchain.MsvcVersion"/>), so it
/// holds for the Windows XP setup, for a newer Windows built by the same compiler (a machine
/// whose only Visual Studio is 2017, or CS2X_VCVARS), and for BoehmGC, which is C that the same
/// compiler would compile with the same fault. <see cref="CBuilder.OptimizeOptions"/> is the one
/// reader.
///
/// Visual C++ is one compiler for each processor it builds for (x86, x64, ARM64), with its own
/// code generator. An entry whose fault is in the code of one processor names it
/// (<see cref="MsvcOptimizerFault.Architecture"/>), and the compilers of that version for the
/// other processors keep /O2: they are other compilers, which do not have the fault.
///
/// To add a version: run artifacts\named\repro\cases.c with it (run-cases.ps1 compares every
/// set of options with /Od), and add an entry with the versions it stands for and with the
/// narrowest set of options that is right in every case.
///
/// 14.10 to 14.16 (Visual Studio 2017, cl 19.10 to 19.16): without /Og, the "global
/// optimizations". With the address of an object in a local and a field of it known to hold a
/// constant, the second of two post-increments of that field gives the value after the
/// increment:
///
///     holder->Number = 1;
///     self = holder;
///     to = self->Number++;                /* 1 */
///     Rotate(self, self->Number++, to);   /* passes 3; 2 is right */
///
/// The same happens with two decrements, with three increments, and with both values stored
/// in locals before the call. /O1, /O2 and /Ox all contain /Og, and /Og alone shows it; each
/// of them without /Og is right in all twenty cases that were tried around the pattern.
/// Nothing narrower is the cause. Turning inlining off (/Ob0, /Ob1) hides it where a call had
/// to be inlined for the two increments to meet and does not where they are in one function
/// already. /d2SSAOptimizer-, which turns one part of the optimizer off, makes those cases
/// right and makes another one wrong that /O2 gets right ("to = ++self->Number" followed by
/// the same call passes 3 as well).
///
/// /O2 is /Og /Oi /Ot /Oy /Ob2 /GF /Gy. The others are passed by name, which is /O2 /Og-
/// without the compiler's warning that /Og- is deprecated. Measured for win-xp on x64: 1.5 to 3.3
/// times the time of /O2, and about 70 times in a program that does little but copy structs.
///
/// Seen with 14.16.27023 (cl 19.16.27054), x64 and x86, which is the one 14.1x there was to
/// test, for Windows XP and for Windows 7 and 11. The entry is the whole 14.1x family: the
/// fault is taken to be in every one of them.
///
/// Right with /O2 in all twenty cases, and so not in the list: 14.29.30133 (Visual Studio
/// 2019), 14.44.35207 (Visual Studio 2022) and 14.52.37025 (Visual Studio 2026). Visual C++
/// before 14.10 was not tested.
///
/// 14.52 for ARM64 (Visual Studio 2026, cl 19.52 "for ARM64"): without three parts of its
/// optimizer, one for each of three faults. All three are in arithmetic on a few elements
/// that are next to each other in memory, which is what the vector types are in plain C
/// (cs2x_vectors.h writes every element out, and Visual C++ for ARM64 gets plain C at every
/// SIMD level). The compiler makes NEON instructions of such code itself, and that is where it
/// goes wrong:
///
/// 1. /d2slp-reductions. A sum of eight shorts or sixteen sbytes is added in one NEON
///    instruction (addv) and taken out of the register without its sign (umov where smov is
///    right), so a negative sum that is used as a wider number is a positive one:
///
///        int Sum(const short* items)   /* 30000, 12817, 0, 0, 0, 0, 0, 0 */
///        {
///            short sum = (short)(items[0] + items[1] + items[2] + items[3] + items[4] + items[5] + items[6] + items[7]);
///            return sum;                 /* 42817; -22719 is right */
///        }
///
///    In a program it is the sum and the dot product of a Vector&lt;short&gt;
///    ("dot(a, b) = -42817" for -22719 in Tests\Simd\Vectors, Fixed and Portable), and any
///    eight shorts or sixteen sbytes a program adds up itself. /O1, /O2 and /Ox have it, and
///    /Og alone has it in the function above. The switch turns off the sums of the SLP
///    vectorizer (the part that makes one NEON instruction of neighbouring scalar ones); the
///    rest of that vectorizer stays.
///
/// 2. /d2loop-reroller. Vector256.Abs(a - b) of eight floats gives 0 for an element that is
///    not 0 ("&lt;1.5, 0, 0, 64.125, ...&gt;" for "&lt;1.5, 0, 305.5, 64.125, ...&gt;" in
///    Tests\Simd\Fixed and Portable). The compiler makes a loop of the eight statements that
///    are written out (that is the re-roller), makes NEON instructions of the loop, and reads
///    the upper half of a register (dup v16.2s, v18.s[2]) before the instruction that loads
///    it. It is in the whole program and not in a small one that does the same. Loops that a
///    program writes itself are made into NEON instructions as before.
///
/// 3. /d2ssa-bit-track-opt. Vector64&lt;sbyte&gt; and Vector64&lt;short&gt; divided by a vector
///    whose first element is 3 give 86 and 21846 for 1 / 3 ("a / (b | 1) = &lt;86, 0, 1, ...&gt;"
///    in Tests\Simd\Portable). Those are the low bits of the multiplication by 86 or 21846
///    that stands for the division by 3; the high ones are the quotient. The part that is
///    turned off keeps track of which bits of a value are used. This one too is in the whole
///    program and not in a small one.
///
/// What is given is /O2 and the three switches with a minus, which leaves the rest of /O2 as
/// it is. Each fault has other switches that hide it (the second one more than a dozen, which
/// only move the code around); these three are the ones that name what goes wrong.
///
/// What is wider and was tried:
///  - /O2 /d2SSAOptimizer- (without the newer of the two optimizers behind /Og, the switch
///    Microsoft named for it) is right in all of Tests\Simd and wrong elsewhere: the tests of
///    Tests\Apps\Arithmetic with arithmetic checks and of Tests\Apps\Long in several files
///    fail with it and pass with /O2 ("-3" is printed as 4294967293).
///  - /O1 has the first fault in the function above.
///  - /O2 without /Og (what 14.1x is given) is right, and so is /Od; both take 11 to 53 times
///    the time of /O2 in the five programs below, because the written-out vector types are
///    function calls without the optimizer.
///  - Each of the 339 switches the code generator of 14.52 has was tried alone with
///    Tests\Simd\Fixed. No single one but /d2SSAOptimizer- and /d2ssa-all- is right, and a few
///    make more lines wrong than /O2 has (/d2ssa-patterns-load-store-, /d2ssa-patterns-minmax-,
///    /d2aliased-copy-prop-, /d2inlsort-), so this compiler is taken to have more faults than
///    the three, in places the tests do not reach.
///
/// The /d2 switches are switches of the code generator that are not in the documentation, and
/// a code generator that does not know a switch stops with an error (C1007), which is one
/// more reason the entry is one version.
///
/// Measured on two machines with Windows 11 for ARM64, five programs that do arithmetic in
/// loops: one takes 1.2 times the time of /O2 on one machine and 1.5 times on the other
/// (Vector&lt;float&gt; in arrays, from the second switch), the other four the same time
/// within 4%.
///
/// Seen with 14.52.37025 (cl 19.52.37032) for ARM64, on two machines with Windows 11 for
/// ARM64. Right with what is given: every program of Tests\Simd against /Od, 252 sums and
/// other foldings of small arrays of every integer type (3 of which /O2 gets wrong), and the
/// tests of the C target. The same compiler for x64 makes SSE2 instructions of the sum of the
/// first fault and keeps the sign (cwde), so the entry is for ARM64 alone. Other versions for
/// ARM64 were not tested: only the latest Visual C++ is.
/// </summary>
public static class MsvcOptimizerFaults
{
    private static readonly string[] WithoutGlobalOptimizations = { "/Oi", "/Ot", "/Oy", "/Ob2", "/GF", "/Gy" };
    private static readonly string[] WithoutThreePartsForArm64 = { "/O2", "/d2slp-reductions-", "/d2loop-reroller-", "/d2ssa-bit-track-opt-" };

    public static readonly IReadOnlyList<MsvcOptimizerFault> All = new[]
    {
        new MsvcOptimizerFault(
            1910, 1919, null,
            "Visual C++ 14.10 to 14.16 (Visual Studio 2017)",
            "/Og",
            WithoutGlobalOptimizations,
            "14.16.27023 (cl 19.16.27054), x64 and x86",
            "the second of two increments or decrements of one field in a statement gives the value after it"),
        new MsvcOptimizerFault(
            1952, 1952, CpuArchitecture.Arm64,
            "Visual C++ 14.52 (Visual Studio 2026) for ARM64",
            "/d2slp-reductions, /d2loop-reroller and /d2ssa-bit-track-opt",
            WithoutThreePartsForArm64,
            "14.52.37025 (cl 19.52.37032), ARM64",
            "a negative sum of eight shorts that are next to each other in memory is taken for a positive number, and two more faults in arithmetic on such elements")
    };

    /// <summary>
    /// The entry for a compiler version (<see cref="CToolchain.MsvcVersion"/>) that builds for a
    /// processor, or null when it has none.
    /// </summary>
    public static MsvcOptimizerFault? Of(int compilerVersion, CpuArchitecture architecture)
    {
        foreach (MsvcOptimizerFault fault in All)
        {
            if (fault.Covers(compilerVersion, architecture)) return fault;
        }
        return null;
    }

    /// <summary>The entry for a compiler, or null. Only Visual C++ itself has one: Clang with the Microsoft libraries has its own optimizer.</summary>
    public static MsvcOptimizerFault? Of(CToolchain toolchain)
    {
        return toolchain.Kind == CCompilerKind.Msvc ? Of(toolchain.MsvcVersion, toolchain.Architecture) : null;
    }
}

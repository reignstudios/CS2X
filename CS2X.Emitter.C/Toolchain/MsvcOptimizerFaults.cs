namespace CS2X.Emitter.C.Toolchain;

/// <summary>
/// Visual C++ versions whose optimizer compiles correct C wrongly, and what an optimized build
/// with them is given in place of /O2.
/// </summary>
public sealed class MsvcOptimizerFault
{
    internal MsvcOptimizerFault(int first, int last, string versions, string turnedOff, IReadOnlyList<string> optimizeOptions, string tested, string fault)
    {
        FirstCompilerVersion = first;
        LastCompilerVersion = last;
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

    /// <summary>The versions, for people: "Visual C++ 14.10 to 14.16 (Visual Studio 2017)".</summary>
    public string Versions { get; }

    /// <summary>The optimization that is turned off: "/Og".</summary>
    public string TurnedOff { get; }

    /// <summary>What an optimized build is given in place of /O2.</summary>
    public IReadOnlyList<string> OptimizeOptions { get; }

    /// <summary>The versions the fault was seen with.</summary>
    public string Tested { get; }

    /// <summary>What goes wrong, in one sentence.</summary>
    public string Fault { get; }

    public bool Covers(int compilerVersion) => compilerVersion >= FirstCompilerVersion && compilerVersion <= LastCompilerVersion;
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
/// without the compiler's warning that /Og- is deprecated. Measured for win-xp-x64: 1.5 to 3.3
/// times the time of /O2, and about 70 times in a program that does little but copy structs.
///
/// Seen with 14.16.27023 (cl 19.16.27054), x64 and x86, which is the one 14.1x there was to
/// test, for Windows XP and for Windows 7 and 11. The entry is the whole 14.1x family: the
/// fault is taken to be in every one of them.
///
/// Right with /O2 in all twenty cases, and so not in the list: 14.29.30133 (Visual Studio
/// 2019), 14.44.35207 (Visual Studio 2022) and 14.52.37025 (Visual Studio 2026). Visual C++
/// before 14.10 was not tested.
/// </summary>
public static class MsvcOptimizerFaults
{
    private static readonly string[] WithoutGlobalOptimizations = { "/Oi", "/Ot", "/Oy", "/Ob2", "/GF", "/Gy" };

    public static readonly IReadOnlyList<MsvcOptimizerFault> All = new[]
    {
        new MsvcOptimizerFault(
            1910, 1919,
            "Visual C++ 14.10 to 14.16 (Visual Studio 2017)",
            "/Og",
            WithoutGlobalOptimizations,
            "14.16.27023 (cl 19.16.27054), x64 and x86",
            "the second of two increments or decrements of one field in a statement gives the value after it")
    };

    /// <summary>The entry for a compiler version (<see cref="CToolchain.MsvcVersion"/>), or null when it has none.</summary>
    public static MsvcOptimizerFault? Of(int compilerVersion)
    {
        foreach (MsvcOptimizerFault fault in All)
        {
            if (fault.Covers(compilerVersion)) return fault;
        }
        return null;
    }

    /// <summary>The entry for a compiler, or null. Only Visual C++ itself has one: Clang with the Microsoft libraries has its own optimizer.</summary>
    public static MsvcOptimizerFault? Of(CToolchain toolchain)
    {
        return toolchain.Kind == CCompilerKind.Msvc ? Of(toolchain.MsvcVersion) : null;
    }
}

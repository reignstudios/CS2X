using System.Globalization;
using CS2X.Core.Platforms;

namespace CS2X.Emitter.C;

/// <summary>A C standard, by the year in its name.</summary>
public enum CStandard
{
    C89 = 1989,
    C99 = 1999,
    C11 = 2011,
    C17 = 2017
}

/// <summary>
/// What the C target decides for a platform. The platform (CS2X.Core.Platforms) only states the
/// facts of an operating system and a CPU; everything about C is decided here, in one place,
/// from those facts.
///
/// C standard. C89 is the baseline: the generated C and the native runtime compile as strict C89
/// for every platform, always. A newer standard is something the runtime header may additionally
/// use, through macros that fall back to C89 (see "C standard" in cs2x_runtime.h, which also has
/// what each use was measured to gain). The C compiler is then asked for that standard. The rule:
///
///   platform                                     C standard   why
///   Windows 7 and later                          C11          the compilers CS2X builds with for these systems
///                                                             have it (MSVC from Visual Studio 2019 16.8, GCC
///                                                             from 4.9, Clang from 3.1)
///   Linux, macOS (the host, without a profile)   C11          the same compilers
///   WebAssembly, asm.js, Portable Native Client  C11          their compilers are Clang (Emscripten; the PNaCl
///                                                             toolchain of Pepper 37 is Clang 3.4)
///   Native Client                                C99          its compiler in the SDK of Pepper 37 is GCC 4.4.3,
///                                                             which has no C11 mode
///   anything else: Windows XP and Vista,         C89          legacy and unknown platforms get only what every C
///   classic Mac OS, ...                                       compiler has. The Visual C++ that builds for Windows
///                                                             XP (Visual Studio 2017, 19.16) has no C11 mode:
///                                                             /std:c11 came with 19.28
///
/// C11 and not C99 or C17: the runtime uses one feature of C99 (inline) and one of C11
/// (_Noreturn), and C17 added nothing to the language. Nothing is lost when a compiler for one of
/// these systems is older: the same C still compiles as C89 (CBuildOptions.Standard).
///
/// So a legacy platform needs no entry here to be pinned to C89: C89 is what a platform gets
/// unless this table says it has more.
///
/// Windows. The oldest system the program must run on is given to the Windows headers
/// (_WIN32_WINNT, WINVER, NTDDI_VERSION) and written into the executable as its subsystem
/// version, so an older system refuses to start the program instead of failing inside it. The
/// native runtime itself only uses the C library; these matter to BoehmGC and to native code a
/// program adds.
///
///   platform     _WIN32_WINNT   NTDDI_VERSION   subsystem version
///   win-xp       0x0501         0x05010000      5.01
///   win-xp-x64   0x0502         0x05020000      5.02    (Windows XP Professional x64 Edition is version 5.2)
///   win-7        0x0601         0x06010000      6.01
///   win-10       0x0A00         0x0A000000      10.00
///   win-11       0x0A00         0x0A00000B      10.00   (Windows 11 is version 10.0 to both; only NTDDI_VERSION tells it apart)
///
/// The linker's own minimum for these two fields is 5.01 on x86 and 5.02 on x64 (/SUBSYSTEM in
/// Microsoft's linker reference), which is exactly what the two Windows XP platforms ask for.
///
/// Identifiers. C89 only guarantees 31 significant characters in an internal name and 6 in an
/// external one; C99 guarantees 63 and 31. Generated names are longer than that and are not
/// shortened yet. The limit is recorded here so that the first legacy platform finds it.
/// </summary>
public sealed class CPlatformSettings
{
    private CPlatformSettings(Platform platform, CStandard standard, IReadOnlyList<string> defines, Version? subsystemVersion, int significantIdentifierLength)
    {
        Platform = platform;
        Native = platform as NativePlatform;
        Hosted = platform as HostedPlatform;
        Standard = standard;
        Defines = defines;
        SubsystemVersion = subsystemVersion;
        SignificantIdentifierLength = significantIdentifierLength;
    }

    /// <summary>The C emitter produces programs for native platforms and for hosted platforms, and for nothing else (CCompiler.Target).</summary>
    public static bool Supports(Platform platform) => platform is NativePlatform or HostedPlatform;

    public Platform Platform { get; }

    /// <summary>The platform when it is an operating system on a CPU, or null.</summary>
    public NativePlatform? Native { get; }

    /// <summary>The platform when its programs run inside a host (WebAssembly, asm.js, Native Client), or null.</summary>
    public HostedPlatform? Hosted { get; }

    /// <summary>What the platform has for threads.</summary>
    public ThreadSupport Threads => Native?.Threads ?? Hosted?.Threads ?? ThreadSupport.None;

    private bool IsWindows => Native?.OperatingSystem == OperatingSystemFamily.Windows;

    /// <summary>The newest C standard the native runtime may use for this platform, and the one the C compiler is asked for.</summary>
    public CStandard Standard { get; }

    /// <summary>Macros every translation unit is compiled with for this platform, as NAME=value.</summary>
    public IReadOnlyList<string> Defines { get; }

    /// <summary>The subsystem version written into a Windows executable, or null on other systems.</summary>
    public Version? SubsystemVersion { get; }

    /// <summary>
    /// How many characters of an internal identifier the C standard of this platform guarantees to
    /// be significant (an external one: 6 in C89, 31 since C99). Not enforced yet.
    /// </summary>
    public int SignificantIdentifierLength { get; }

    /// <summary>
    /// True when the C runtime has a way to give every emulated thread a stack of its own on this
    /// platform, which thread emulation with a stack per thread needs (CThreadModel.Stackful).
    /// On Windows that is fibers, which every Windows version with a profile has (CreateFiber,
    /// SwitchToFiber: Windows XP and later, per Microsoft's documentation of those functions).
    /// Other platforms get an entry here when the runtime gets a stack switch for them; until
    /// then their threads can only be emulated without one (CThreadModel.Nested). No hosted
    /// platform has one: a WebAssembly or asm.js program cannot reach its own stack, and Native
    /// Client has no call for it.
    /// </summary>
    public bool HasStackSwitch => IsWindows;

    /// <summary>
    /// True when the C runtime can run the threads of a program as threads of the system on this
    /// platform (CThreadModel.Native): the platform has them, and cs2x_threads_native.c and the
    /// collector's adapter have a part for it. That is Windows, with functions every Windows
    /// version with a profile has (Windows XP and later, per Microsoft's documentation of each),
    /// and the hosted platforms that have threads, which all have POSIX threads: WebAssembly
    /// (Emscripten's pthreads, each thread a worker of the host), Native Client and Portable
    /// Native Client. Any other platform with POSIX threads gets an entry here when it is tested.
    /// </summary>
    public bool HasNativeThreads => Threads == ThreadSupport.Preemptive && (IsWindows || Hosted != null);

    /// <summary>
    /// True when the system of this platform can stop a thread wherever it is and hand out its
    /// registers, which is how PortableGC stops the threads of a program for a collection
    /// (Windows: SuspendThread, GetThreadContext). No hosted platform can: a WebAssembly thread
    /// is a worker of its host, and Native Client has no call for it. There the threads stop
    /// when the collector asks them to (cs2x_gc_portable.h, "Real threads that stop when they
    /// are asked"), which costs a poll in every loop.
    /// </summary>
    public bool HasThreadSuspend => IsWindows;

    /// <summary>
    /// True when PortableGC can find what running code holds by reading the registers and the
    /// stack of the program on this platform (register scanning): cs2x_gc_portable.c knows how
    /// to find the ends of a stack there, and cs2x_gc_portable_threads.c how to stop a thread
    /// and read its registers. So far that is Windows on x86, x64 and ARM64, and Native Client
    /// and Portable Native Client, whose programs are machine code with a stack and registers
    /// like any other (measured there: equal to a shadow stack or faster, up to 1.3 times in
    /// code that allocates and many times in recursion).
    ///
    /// A platform has one way, and this says which: the stack is read wherever it can be, and
    /// a shadow stack (CEmitter.Collector.cs) is only for a platform that cannot run without
    /// one. No option of a build changes it. A platform that is added gets its part of the
    /// collector for reading its stack and an entry here; until it has, it is built with a
    /// shadow stack, which needs nothing from the platform.
    ///
    /// WebAssembly and asm.js have a shadow stack. A function there keeps its locals where no
    /// code of the program can read them. Binaryen can store them in memory before each call
    /// (its pass "spill-pointers"), but only locals that are one pointer wide: two references
    /// that the C compiler copies as one 64-bit value are not stored, and the collector frees
    /// what they refer to. So reading the stack is not offered there.
    /// </summary>
    public bool HasStackScan => IsWindows
        ? Native!.Architecture is CpuArchitecture.X86 or CpuArchitecture.X64 or CpuArchitecture.Arm64
        : Hosted is { Code: HostedCode.NativeClient or HostedCode.PortableNativeClient };

    /// <summary>
    /// Why a program for this platform cannot be built with BoehmGC, or null when it can.
    /// BoehmGC is used as it is (AGENTS.md: it is changed only for a bug that blocks
    /// something), so a platform it has no port for has PortableGC only:
    ///
    ///   asm.js                    the compiler of asm.js programs (Emscripten 1.x, "fastcomp")
    ///                             takes no inline assembly, and BoehmGC's gc.h uses it for
    ///                             every GCC and Clang (GC_reachable_here); the link fails
    ///   Portable Native Client    the bitcode format forbids what BoehmGC's Native Client
    ///                             port finds the static data and the stack with (the symbol
    ///                             _end, __builtin_frame_address); the link fails
    ///
    /// WebAssembly and Native Client have a port, and a program there is built with a shadow
    /// stack or without one as the platform says (HasStackScan), with either collector.
    /// </summary>
    public string? BoehmUnavailable => Hosted?.Code switch
    {
        HostedCode.AsmJs => "it does not compile with the compiler of asm.js programs (Emscripten 1.x), which takes no inline assembly",
        HostedCode.PortableNativeClient => "it has no port for Portable Native Client, whose bitcode forbids what it finds the static data and the stack of a program with",
        _ => null
    };

    /// <summary>
    /// True when BoehmGC can stop the real threads of a program on this platform. On no hosted
    /// platform as it is: its Emscripten port refuses a build for threads, and its Native Client
    /// port stops a thread only around a system call that blocks and at a call the program has
    /// to make itself (__nacl_suspend_thread_if_needed), which generated code does not make:
    /// one way to stop threads per platform, and there it is PortableGC's. A program that
    /// starts threads there is built with PortableGC, or with thread emulation.
    /// </summary>
    public bool BoehmHasThreads => Hosted == null;

    /// <summary>
    /// True when the main function of a program tells PortableGC where the stack it runs on
    /// ends (register scanning only). Windows tells the collector where a stack ends; nothing
    /// else does in a way every platform has, so there the program's main is two functions: the
    /// outer one takes the address of a local variable of its own as the end and calls the
    /// inner one, which is the program. Everything the program holds is then below that end.
    /// </summary>
    public bool MarksStackInMain => !IsWindows;

    /// <summary>
    /// The exit code of a program that ends, when it starts, because the processor of the machine
    /// is not the kind it was built for (AGENTS.md, "Targets and Platforms": a program runs on
    /// the kind of processor it was built for and on no other). Every program has the check
    /// (cs2x_require_own_processor in cs2x_runtime.c), no option turns it off, and building for
    /// another processor is never refused. The check asks the system, so a platform with a
    /// system the runtime does not know yet needs its part there when it is added
    /// (<see cref="ChecksProcessorAtStart"/>).
    /// </summary>
    public const int WrongSystemExitCode = 70;

    /// <summary>
    /// True when cs2x_runtime.c knows how to ask the system of this platform for the processor of
    /// the machine. So far that is Windows. A hosted program has no such check, and needs none:
    /// what it runs on is its host, and the host decides. WebAssembly, asm.js and Portable Native
    /// Client programs have no processor of their own, so there is none to be wrong; the host
    /// runs them on whatever it runs on. A Native Client program is machine code, and the Native
    /// Client loader starts only one made for the processor it runs on itself.
    /// </summary>
    public bool ChecksProcessorAtStart => IsWindows
        && Native!.Architecture is CpuArchitecture.X86 or CpuArchitecture.X64 or CpuArchitecture.Arm64;

    /// <summary>
    /// The least a program allocates between two collections, in bytes, or null for the
    /// collector's own rule. It is a property of the platform because it trades memory for speed,
    /// and what is nothing on one platform is all there is on another.
    ///
    /// BoehmGC's own rule is a share of the live data it would have to scan, with no lower bound:
    /// a program with little live data collects about every 130 KB (measured: 40 million small
    /// objects that die at once, 9,850 collections, 700 ms). With a lower bound of 1 MB the same
    /// program collects 1,110 times and takes 170 ms; strings and small arrays gain a factor of
    /// 2.3 to 2.4, and four threads allocating at once a factor of 3. The price is memory: such a
    /// program holds up to 1 MB more garbage (measured: working set and commit 0.9 to 1.0 MB
    /// larger; a program that allocates a few hundred KB in all, 0.5 MB). More than 1 MB gains
    /// little with one thread (measured in C alone: 4 MB and 16 MB are within 7 % of 1 MB). A
    /// program with much live data is not changed: there the collector's rule already gives more.
    ///
    ///   platform                    least allocation between collections
    ///   Windows, every version      1 MB
    ///   anything else               the collector's rule (not measured on any other system,
    ///                               and a small platform must not pay 1 MB)
    ///
    /// It is a setting of the collector's build (CBuilder.BuildBoehm) and not of the program:
    /// the generated C is the same with any value.
    /// </summary>
    public long? CollectorMinimumAllocation => IsWindows ? 1024 * 1024 : null;

    /// <summary>The settings for a platform, or a <see cref="CEmitException"/> when the C emitter does not support it.</summary>
    public static CPlatformSettings For(Platform of)
    {
        if (of is HostedPlatform hosted)
        {
            CStandard hostedStandard = hosted.Code == HostedCode.NativeClient ? CStandard.C99 : CStandard.C11;
            return new CPlatformSettings(hosted, hostedStandard, Array.Empty<string>(), null, 63);
        }
        if (of is not NativePlatform platform) throw new CEmitException(CCompiler.Target.CannotBuildFor(of) ?? "");

        CStandard standard = platform.OperatingSystem switch
        {
            OperatingSystemFamily.Windows when platform.OperatingSystemVersion >= new Version(6, 1) => CStandard.C11,
            OperatingSystemFamily.Linux or OperatingSystemFamily.MacOS => CStandard.C11,
            _ => CStandard.C89
        };

        var defines = new List<string>();
        Version? subsystem = null;
        if (platform.OperatingSystem == OperatingSystemFamily.Windows)
        {
            Version version = platform.OperatingSystemVersion;
            string windows = "0x" + ((version.Major << 8) | version.Minor).ToString("X4", CultureInfo.InvariantCulture);
            defines.Add("_WIN32_WINNT=" + windows);
            defines.Add("WINVER=" + windows);
            defines.Add("NTDDI_VERSION=" + NtddiVersion(version));
            subsystem = new Version(version.Major, version.Minor);
        }

        return new CPlatformSettings(platform, standard, defines, subsystem, standard >= CStandard.C99 ? 63 : 31);
    }

    /// <summary>
    /// NTDDI_VERSION for a Windows version: 0xMMmmSSss, major, minor, service pack, and for
    /// Windows 10 and later the number of the release. Windows 11 (build 22000) is NTDDI_WIN10_CO,
    /// 0x0A00000B, in the Windows SDK's sdkddkver.h; the first Windows 10 is NTDDI_WIN10, 0x0A000000.
    /// </summary>
    private static string NtddiVersion(Version version)
    {
        int release = version.Major == 10 && version.Build >= 22000 ? 0x0B : 0;
        return "0x" + ((version.Major << 24) | (version.Minor << 16) | release).ToString("X8", CultureInfo.InvariantCulture);
    }
}

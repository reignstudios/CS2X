using System.Runtime.InteropServices;

namespace CS2X.Core.Platforms;

/// <summary>
/// The platforms CS2X knows by name. Adding a platform is adding an entry here (and, where an emitter
/// needs to treat it specially, an entry in that emitter's own mapping); nothing else changes.
///
/// Windows profiles. Each fact is from Microsoft's documentation, named in the entry:
///
///   name       version      architectures                          CPU baseline beyond the architecture
///   win-xp     5.1.2600     x86; x64 is version 5.2.3790           none
///   win-vista  6.0          x64, x86                                none
///   win-7      6.1          x64, x86                                none
///   win-8      6.2          x64, x86                                SSE2
///   win-10     10.0.10240   x64, x86, arm64                         x86: SSE2. x64: CMPXCHG16b, LAHF/SAHF, PrefetchW
///   win-11     10.0.22000   x64, arm64                              x64: SSE4.1, CMPXCHG16b, LAHF/SAHF, PrefetchW.
///                                                                   arm64: ARMv8.1 atomics
///
/// Every Windows from XP to 11 is a platform (a decision of the owner): a version is there for
/// what differs between the systems, and a program for one of them calls the functions that
/// version has and does not look at run time for newer ones (cs2x_runtime.h, "The Windows of a
/// build"). A Windows between two of them is the older one: Windows 8.1 is "win-8". Windows 8
/// and Windows 10 were also made for 32-bit ARM devices; those editions are no profiles.
///
/// A name is a system and says nothing of the processor, on every system: "win-10" is Windows
/// 10 on x64, on 32-bit x86 and on ARM64, each a profile of its own here, and the processor is
/// named beside the platform ("cs2x --arch", <see cref="FindArchitecture"/>), as in IL2X.
/// Without it a program is for the processor of the machine that builds it. A name and a
/// processor that no profile has are an error (<see cref="Find(string, CpuArchitecture?)"/>):
/// Windows 11 has no 32-bit x86 edition. Windows XP for x64 (Windows XP Professional x64
/// Edition) is a different system version, 5.2, the one of Windows Server 2003; it is the
/// profile of "win-xp" for x64.
///
/// Windows XP names no instruction set: its requirement is a Pentium at 233 MHz, so a program for
/// Windows XP may not even use SSE. Microsoft's own C libraries for Windows XP (Visual Studio 2017)
/// need Service Pack 3 on x86 and Service Pack 2 on x64; that is a fact about that compiler, kept
/// with the compiler (MsvcSetup in CS2X.Emitter.C), not about the system.
///
/// What is deliberately not claimed: Windows 11 version 24H2 does not start on a CPU without
/// SSE4.2 and POPCNT, but Microsoft's published minimum for Windows 11 is SSE4.1, and a profile of
/// Windows 11 covers every Windows 11 version, so the baseline stays at SSE4.1.
///
/// Linux profiles. A Linux platform is named by the kind of system (<see cref="SystemKind"/>)
/// and by the major version of its kernel (a decision of the owner: the kernel is the one thing
/// every Linux has a version of, whatever its distribution and its C library are). The version
/// is the oldest kernel the program starts on, as the version of a Windows or a macOS platform
/// is; the program says so and ends on an older one (cs2x_runtime.c). There is no name without
/// a version.
///
///   name                     kind       kernel   what a program may rely on
///   linux-standard-6         standard   6.0      a kernel with its common features and a full C
///   linux-standard-7         standard   7.0      library: threads, signals, mapped memory
///   linux-embedded-6         embedded   6.0      the same today; a program may be built with what
///   linux-embedded-7         embedded   7.0      stands in for a feature (emulated threads)
///
/// The versions are those of the kernels programs are tested on (6.6 and 7.3); an older or a
/// newer one is one more row for each kind. A program is built against the C library of the
/// machine that builds it, and nothing it uses today differs between the two kernels: the
/// version is there for the day something does.
///
/// The kinds are about what the system has and have nothing to do with processors: each kind
/// is a profile for every processor a Linux program is built and tested for (x64, ARM64 and
/// 64-bit RISC-V), and a processor that is added gets both. A Linux machine is the standard
/// profile of its processor and of the newest listed kernel that is not newer than its own
/// (kernel 6.6: linux-standard-6; kernel 8: linux-standard-7), and one with a processor or a
/// kernel that has no profile describes itself (linux-6.6 for x86, linux-5.15 for x64), as a
/// standard system. Nothing tells a device from a PC, so no machine is ever taken for an
/// embedded one: a program for a device is built by naming the embedded platform of its
/// processor. None names an instruction set beyond the architecture.
///
/// macOS profiles. macOS is named by a version, as Windows is: the oldest macOS the program
/// starts on, which the compiler writes into the executable.
///
///   name       version   architectures   CPU baseline beyond the architecture
///   macos-11   11.0      x64, arm64      none
///   macos-12   12.0      x64, arm64      none
///   macos-13   13.0      x64, arm64      none
///   macos-14   14.0      x64, arm64      none
///   macos-15   15.0      x64, arm64      none
///   macos-26   26.0      x64, arm64      none
///   macos-27   27.0      arm64           none
///
/// macOS 11 (Big Sur) is the first macOS for both processors a Mac has had since: Intel (x64)
/// and Apple silicon (ARM64), the two profiles of each name up to "macos-26". Apple went from
/// version 15 to version 26, and macOS 26 is the last one for a Mac with an Intel processor:
/// macOS 27 is for Apple silicon only. A Mac is the profile for its own processor of the newest
/// listed macOS that is not newer than its own. Apple names no instruction
/// set for either processor, so none is claimed: the Clang of Apple's build tools, the only
/// compiler for macOS, builds for what every Mac of that processor has (x64: a Core 2, the
/// first 64-bit processor of a Mac; ARM64: the M1, the first Apple silicon of a Mac). Nothing a
/// program uses today is newer than macOS 11: the later versions are there for the day
/// something is, and each is the oldest macOS its programs start on.
///
/// Hosted platforms (<see cref="HostedPlatform"/>): a program for one of them runs inside a host.
///
///   name          what a program is                          pointers   threads
///   wasm-2.0      a WebAssembly 2.0 module with JavaScript   32 bits    yes (the threads feature:
///                                                                       shared memory and atomics)
///   asmjs         JavaScript in the asm.js subset            32 bits    no
///   nacl-37       Native Client machine code, Pepper 37,     32 bits    yes
///                 for x64 and for 32-bit x86
///   pnacl-37      Portable Native Client bitcode, Pepper 37  32 bits    yes
///
/// WebAssembly is named by the version of its specification, because that is what tells what a
/// module may contain. 2.0 is what today's engines all run and what today's compilers produce
/// unless told otherwise. Threads are not part of any version of the specification; a program
/// that starts threads needs a host with the threads feature, which today's hosts have.
/// asm.js never came in versions. Native Client is named by its Pepper version, which is also
/// the oldest Chrome that runs the program, the way a Windows version is the oldest Windows.
/// Native Client on x64 has 32-bit pointers: the sandbox is 4 GB of addresses. A hosted
/// platform whose program is machine code has a profile for each processor, as every native
/// platform has; one whose program is for no processor (WebAssembly, asm.js, the bitcode of
/// Portable Native Client) has one profile and takes no "--arch".
///
/// JavaScript platforms (<see cref="JavaScriptPlatform"/>): a program for one of them is
/// JavaScript source, which a JavaScript engine runs.
///
///   name          runs in                                      kind
///   es-2015       any engine that has the features below       general: a language level
///   chrome-41     Chrome 41 and later, and no other engine     engine-specific
///   firefox-40    Firefox 40 and later                         engine-specific
///   safari-9     Safari 9 and later                          engine-specific
///   node-4       node.js 4 and later                         engine-specific
///
/// All five have the same features, and each engine version is the oldest that has all of them
/// (the first version with each, from the engines' compatibility tables):
///
///   feature                                    Chrome   Firefox   Safari   node.js
///   typed arrays                               7        4         5.1      0.10
///   Math.imul                                  28       20        7        0.12
///   Math.fround                                38       26        8        0.12
///   Math.trunc                                 38       25        8        0.12
///   WeakMap                                    36       6         8        0.12
///   ArrayBuffer.isView                         32       29        7        4
///   String repeat, startsWith and endsWith     41       24        9        4
///   String includes                            41       40        9        4
///
/// Nothing a program uses is newer than ECMAScript 2015: a long is two 32-bit numbers and not a
/// BigInt (JSEmitter.Wide.cs in CS2X.Emitter.JS). A bare engine name is its platform: "chrome"
/// is "chrome-41". Lower language levels and older engines would be more entries, each without
/// some of the features; none exists yet.
///
/// Java platforms (<see cref="JavaPlatform"/>): a program for one of them is Java classes, which
/// a Java virtual machine runs.
///
///   name          runs in
///   java-25       a Java virtual machine of Java SE 25 or later, on a PC
///
/// The name is the Java SE release: the language and the library a program may use, and the
/// version of its class files (69 for Java 25). Older releases would be more entries, each
/// without what it lacks; none exists yet.
///
/// Python platforms (<see cref="PythonPlatform"/>): a program for one of them is Python source,
/// which a Python interpreter runs.
///
///   name          runs in
///   python-3.4    Python 3, version 3.4 or later (CPython), on a PC
///   python-2.7    Python 2.7 (CPython), on a PC
///
/// Python 2 and Python 3 are different languages to a program, so each is a platform of its
/// own and a program for one refuses to start on the other. Within a major version the name is
/// a minimum, as everywhere. 3.4 has everything the runtime of a program uses (the newest is
/// gc.get_stats, of 3.4; the "u" prefix of a string literal came back in 3.3); 2.7 is the last
/// Python 2, and the one that shares enough syntax with Python 3 for one emitter.
///
/// Roku platforms (<see cref="RokuPlatform"/>): a program for one of them is BrightScript
/// source in a channel, which a Roku device compiles and runs.
///
///   name          runs on
///   roku-11.5     Roku OS 11.5 or later, on a Roku streaming player or television
///   roku-9.4      Roku OS 9.4 or later
///   roku-7.1      Roku OS 7.1 or later
///
/// The name is a minimum, as everywhere, and a program is written with what the BrightScript of
/// that Roku OS has. 11.5 is the first Roku OS with everything a program can be written with:
/// "continue while" is the newest of it. 9.4 is the first with try, catch and throw: a program
/// for it has no "continue". 7.1 is the oldest Roku OS the target supports: the first with
/// "++", "--" and the assignments "+=" to ">>=", which a program is written with, after 7.0
/// brought the 64-bit integer, which every program needs. A program for it has no try, catch
/// or throw either, so nothing it throws is caught.
/// Which statement is of which Roku OS is not a field here (the model has no fields of an
/// emitter): the version is, and the BrightScript emitter knows what follows from it.
///
/// HLSL platforms (<see cref="HlslPlatform"/>): a program for one of them is a set of shaders,
/// HLSL source that the HLSL compiler of that version compiles and graphics hardware runs.
///
///   name          shaders of                         written for
///   hlsl-6.0      vs_6_0 and ps_6_0                  Direct3D 12
///   hlsl-5.1      vs_5_1 and ps_5_1                  Direct3D 12 and 11.3
///   hlsl-5.0      vs_5_0 and ps_5_0                  Direct3D 11
///   hlsl-4.1      vs_4_1 and ps_4_1                  Direct3D 10.1
///   hlsl-4.0      vs_4_0 and ps_4_0                  Direct3D 10
///   hlsl-3.0      vs_3_0 and ps_3_0                  Direct3D 9.0c
///   hlsl-2.0      vs_2_0 and ps_2_0                  Direct3D 9
///   hlsl-1.4      vs_1_1 and ps_1_4                  Direct3D 8.1
///   hlsl-1.3      vs_1_1 and ps_1_3                  Direct3D 8.1
///   hlsl-1.2      vs_1_1 and ps_1_2                  Direct3D 8.1
///   hlsl-1.1      vs_1_1 and ps_1_1                  Direct3D 8
///
/// The version is the shader model, and the name is that version exactly: a shader is compiled
/// for one shader model, and hardware of a later one runs it. What a version has (bitwise
/// operators and unsigned integers from 4.0, constant buffers from 4.0, a 64-bit integer from
/// 6.0, hardly anything in a pixel shader before 2.0) is not a field here: the HLSL analyzer
/// and the HLSL emitter know what follows from the version.
/// </summary>
public static class PlatformCatalog
{
    private const string WindowsXPRequirements = "System requirements for Windows XP operating systems (Microsoft, KB314865): Pentium 233 MHz processor or faster; no instruction set is named. Operating System Version (Microsoft): Windows XP is 5.1";
    private const string WindowsXP64Requirements = "Operating System Version (Microsoft): Windows XP 64-Bit Edition is 5.2. Supported Platforms (Microsoft C++): Windows XP is supported for x86 and x64. No instruction set beyond x64 is named";
    private const string WindowsVistaRequirements = "Windows Vista system requirements (Microsoft, KB919183): 800 MHz 32-bit (x86) or 64-bit (x64) processor; no instruction set is named. Operating System Version (Microsoft): Windows Vista is 6.0";
    private const string Windows8Requirements = "Windows 8 system requirements (Microsoft): 1 GHz or faster processor with support for PAE, NX and SSE2. Operating System Version (Microsoft): Windows 8 is 6.2";
    private const string Windows7Requirements = "Windows 7 system requirements (Microsoft): 1 GHz or faster 32-bit (x86) or 64-bit (x64) processor; no instruction set is named";
    private const string Windows10Requirements = "Minimum Hardware Requirements for Windows 10 (Microsoft), section 3.1: x86 or x64, PAE, NX and SSE2; CMPXCHG16b, LAHF/SAHF and PrefetchW for 64-bit";
    private const string Windows11Requirements = "Minimum Hardware Requirements for Windows 11 (Microsoft, June 2021), section 3.5: x64 or ARM64, SSE4.1, CMPXCHG16b, LAHF/SAHF, PrefetchW; ARMv8.1 atomic instructions on ARM64";

    private const string WindowsOnArm = "Windows on Arm documentation (Microsoft): Windows 10 and Windows 11 run on Arm64 devices";

    private const string LinuxDocumentation = "The Linux man-pages project (man7.org): pthreads(7), signal(7), mmap(2), clock_gettime(2), makecontext(3) and uname(2) are what a program uses of the system. No instruction set is named. ";

    /// <summary>The Linux system the programs for a processor are tested on.</summary>
    private static string LinuxTestedOn(CpuArchitecture architecture) => architecture switch
    {
        CpuArchitecture.Arm64 => "Programs are tested on Debian 12 (kernel 6.6, glibc 2.36), ARM64",
        CpuArchitecture.RiscV64 => "Programs are tested on Ubuntu 24.04 (kernel 6.6, glibc 2.39), 64-bit RISC-V",
        _ => "Programs are tested on Fedora 45 (kernel 7.3, glibc 2.44), x64"
    };

    private const string MacOSDocumentation = "macOS Big Sur 11 release notes and \"macOS Big Sur is compatible with these computers\" (Apple): macOS 11 runs on Macs with an Intel processor (x64) and is the first macOS for Macs with Apple silicon (ARM64). \"macOS Tahoe 26 is compatible with these computers\" and \"macOS 27 is compatible with these computers\" (Apple): macOS 26 is the last macOS for a Mac with an Intel processor. No instruction set is named. The manual pages of macOS: pthread(3), sigaction(2), pthread_kill(2), sem_open(2), mmap(2), clock_gettime(3), uname(3) and sysctlbyname(3) are what a program uses of the system. Programs are built with the Clang of Xcode 26.1 and tested on macOS 26.7 (x64) and macOS 27.2 (ARM64)";

    private const string WebAssemblySpecification = "WebAssembly Core Specification, version 2.0 (W3C): 32-bit linear memory. Threads are a separate proposal (shared memory and atomic instructions), which Emscripten's pthreads use";
    private const string AsmJsSpecification = "asm.js, Working Draft of 18 August 2014 (asmjs.org), the last one: a typed-array heap of a fixed size, one thread. Programs are tested in the asm.js compiler of Firefox 147 and run in nothing else";
    private const string NativeClientDocumentation = "Native Client SDK, pepper_37 (Google): programs are built per architecture (x86-32, x86-64, ARM) or as portable bitcode, use ILP32 on every architecture, and have POSIX threads";

    private const string JavaScriptCompatibility = "MDN browser compatibility data (developer.mozilla.org): String.prototype.repeat, startsWith and endsWith in Chrome 41, Firefox 24, Safari 9, node.js 4; String.prototype.includes in Firefox 40; Math.imul, Math.fround, Math.trunc, WeakMap and ArrayBuffer.isView in older versions of each. ECMAScript 2015 (ECMA-262, 6th edition) is the edition that has them all";

    private const string JavaSpecification = "The Java Language Specification and The Java Virtual Machine Specification, Java SE 25 Edition (Oracle): class files of version 69, which an older virtual machine refuses to load";

    private const string Python3Documentation = "The Python Language Reference and The Python Standard Library, version 3.4 (python.org): gc.get_stats, the newest thing a program uses, is new in 3.4; threading.get_ident and the u prefix of a string literal are of 3.3. Programs are tested on CPython 3.7 and 3.14";
    private const string Python2Documentation = "The Python Language Reference and The Python Standard Library, version 2.7 (python.org): the last release of Python 2, with the syntax Python 3 shares (except ... as, class decorators, the b and u prefixes of literals). Programs are tested on CPython 2.7.18";

    private const string RokuDocumentation = "BrightScript Language Reference and Roku OS release notes (developer.roku.com): TRY, CATCH and THROW are of Roku OS 9.4 (September 2020), CONTINUE FOR and CONTINUE WHILE of Roku OS 11.5 (September 2022), the LongInteger type of Roku OS 7.0 (November 2015), the operators ++ and -- and the assignments += to >>= of Roku OS 7.1 (April 2016), the oldest Roku OS a program can be built for; the call stack is 1024 calls deep before Roku OS 16.0 and 8192 from it on. Programs are tested in the BrightScript Simulation Engine (brs-node), which simulates Roku OS 16.0 and has the whole language whatever the platform is, and not on a device";

    private const string HlslDocumentation = "Direct3D shader models and HLSL reference (Microsoft, learn.microsoft.com/windows/win32/direct3dhlsl): shader model 1 is of Direct3D 8 and 8.1 (vertex shaders 1.1, pixel shaders 1.1 to 1.4), 2 and 3 of Direct3D 9, 4.0 of Direct3D 10, 4.1 of Direct3D 10.1, 5.0 of Direct3D 11, 5.1 of Direct3D 12 and 11.3, 6.0 of Direct3D 12. Shaders are compiled with fxc of the Windows SDK (shader models 2 to 5.1, and vertex shaders 1.1), with dxc of the Windows SDK (6.0), and pixel shaders 1.1 to 1.4 with fxc of the DirectX SDK of June 2010 (fxc /LD), the last compiler that has them";

    /// <summary>What every JavaScript platform so far has.</summary>
    private static readonly string[] JavaScript2015 =
    {
        JavaScriptFeature.TypedArrays, JavaScriptFeature.MathImul, JavaScriptFeature.MathFround,
        JavaScriptFeature.Library2015
    };

    private static readonly string[] None = Array.Empty<string>();

    /// <summary>Every platform that has a name.</summary>
    public static IReadOnlyList<Platform> All { get; } = new Platform[]
    {
        Windows("xp", "Windows XP", new Version(5, 1, 2600), CpuArchitecture.X86, None, WindowsXPRequirements),
        Windows("xp", "Windows XP Professional x64 Edition", new Version(5, 2, 3790), CpuArchitecture.X64, None, WindowsXP64Requirements),

        Windows("vista", "Windows Vista", new Version(6, 0), CpuArchitecture.X64, None, WindowsVistaRequirements),
        Windows("vista", "Windows Vista", new Version(6, 0), CpuArchitecture.X86, None, WindowsVistaRequirements),

        Windows("7", "Windows 7", new Version(6, 1), CpuArchitecture.X64, None, Windows7Requirements),
        Windows("7", "Windows 7", new Version(6, 1), CpuArchitecture.X86, None, Windows7Requirements),

        Windows("8", "Windows 8", new Version(6, 2), CpuArchitecture.X64, new[] { CpuFeature.Sse2 }, Windows8Requirements),
        Windows("8", "Windows 8", new Version(6, 2), CpuArchitecture.X86, new[] { CpuFeature.Sse2 }, Windows8Requirements),

        Windows("10", "Windows 10", new Version(10, 0, 10240), CpuArchitecture.X64,
            new[] { CpuFeature.Sse2, CpuFeature.Cmpxchg16b, CpuFeature.LahfSahf, CpuFeature.PrefetchW }, Windows10Requirements),
        Windows("10", "Windows 10", new Version(10, 0, 10240), CpuArchitecture.X86, new[] { CpuFeature.Sse2 }, Windows10Requirements),
        Windows("10", "Windows 10", new Version(10, 0, 10240), CpuArchitecture.Arm64, None, WindowsOnArm),

        Windows("11", "Windows 11", new Version(10, 0, 22000), CpuArchitecture.X64,
            new[] { CpuFeature.Sse2, CpuFeature.Sse41, CpuFeature.Cmpxchg16b, CpuFeature.LahfSahf, CpuFeature.PrefetchW }, Windows11Requirements),
        Windows("11", "Windows 11", new Version(10, 0, 22000), CpuArchitecture.Arm64, new[] { CpuFeature.ArmV81Atomics }, Windows11Requirements),

        Linux(SystemKind.Standard, 6, CpuArchitecture.X64),
        Linux(SystemKind.Standard, 6, CpuArchitecture.Arm64),
        Linux(SystemKind.Standard, 6, CpuArchitecture.RiscV64),
        Linux(SystemKind.Standard, 7, CpuArchitecture.X64),
        Linux(SystemKind.Standard, 7, CpuArchitecture.Arm64),
        Linux(SystemKind.Standard, 7, CpuArchitecture.RiscV64),
        Linux(SystemKind.Embedded, 6, CpuArchitecture.X64),
        Linux(SystemKind.Embedded, 6, CpuArchitecture.Arm64),
        Linux(SystemKind.Embedded, 6, CpuArchitecture.RiscV64),
        Linux(SystemKind.Embedded, 7, CpuArchitecture.X64),
        Linux(SystemKind.Embedded, 7, CpuArchitecture.Arm64),
        Linux(SystemKind.Embedded, 7, CpuArchitecture.RiscV64),

        MacOS(11, CpuArchitecture.X64),
        MacOS(11, CpuArchitecture.Arm64),
        MacOS(12, CpuArchitecture.X64),
        MacOS(12, CpuArchitecture.Arm64),
        MacOS(13, CpuArchitecture.X64),
        MacOS(13, CpuArchitecture.Arm64),
        MacOS(14, CpuArchitecture.X64),
        MacOS(14, CpuArchitecture.Arm64),
        MacOS(15, CpuArchitecture.X64),
        MacOS(15, CpuArchitecture.Arm64),
        MacOS(26, CpuArchitecture.X64),
        MacOS(26, CpuArchitecture.Arm64),
        MacOS(27, CpuArchitecture.Arm64),

        new HostedPlatform("wasm", "2.0", null, "WebAssembly 2.0, in a browser or node.js",
            HostedCode.WebAssembly, null, 32, ThreadSupport.Preemptive, new[] { WebAssemblySpecification }),
        new HostedPlatform("asmjs", "", null, "asm.js, in a browser that compiles asm.js (Firefox)",
            HostedCode.AsmJs, null, 32, ThreadSupport.None, new[] { AsmJsSpecification }),
        new HostedPlatform("nacl", "37", "x64", "Native Client with Pepper 37 (Chrome 37 and later), x64",
            HostedCode.NativeClient, CpuArchitecture.X64, 32, ThreadSupport.Preemptive, new[] { NativeClientDocumentation }),
        new HostedPlatform("nacl", "37", "x86", "Native Client with Pepper 37 (Chrome 37 and later), x86",
            HostedCode.NativeClient, CpuArchitecture.X86, 32, ThreadSupport.Preemptive, new[] { NativeClientDocumentation }),
        new HostedPlatform("pnacl", "37", null, "Portable Native Client with Pepper 37 (Chrome 37 and later)",
            HostedCode.PortableNativeClient, null, 32, ThreadSupport.Preemptive, new[] { NativeClientDocumentation }),

        new JavaScriptLanguagePlatform(2015, "JavaScript ES2015, in any browser or node.js that has it", JavaScript2015, new[] { JavaScriptCompatibility }),
        new JavaScriptEnginePlatform(JavaScriptEngine.Chrome, 41, "JavaScript for Chrome 41 and later only", JavaScript2015, new[] { JavaScriptCompatibility }),
        new JavaScriptEnginePlatform(JavaScriptEngine.Firefox, 40, "JavaScript for Firefox 40 and later only", JavaScript2015, new[] { JavaScriptCompatibility }),
        new JavaScriptEnginePlatform(JavaScriptEngine.Safari, 9, "JavaScript for Safari 9 and later only", JavaScript2015, new[] { JavaScriptCompatibility }),
        new JavaScriptEnginePlatform(JavaScriptEngine.Node, 4, "JavaScript for node.js 4 and later only", JavaScript2015, new[] { JavaScriptCompatibility }),

        new JavaPlatform(25, "Java SE 25 and later, on a PC (Windows, Linux, macOS)", new[] { JavaSpecification }),

        new PythonPlatform(3, 4, "Python 3, version 3.4 and later, on a PC (Windows, Linux, macOS)", new[] { Python3Documentation }),
        new PythonPlatform(2, 7, "Python 2.7, on a PC (Windows, Linux, macOS)", new[] { Python2Documentation }),

        new RokuPlatform(11, 5, "Roku OS 11.5 and later, on a Roku streaming player or television", new[] { RokuDocumentation }),
        new RokuPlatform(9, 4, "Roku OS 9.4 and later: BrightScript without continue", new[] { RokuDocumentation }),
        new RokuPlatform(7, 1, "Roku OS 7.1 and later, the oldest Roku OS: BrightScript without continue and without try, catch and throw", new[] { RokuDocumentation }),

        new HlslPlatform(6, 0, "HLSL 6.0: shader model 6.0, Direct3D 12", new[] { HlslDocumentation }),
        new HlslPlatform(5, 1, "HLSL 5.1: shader model 5.1, Direct3D 12 and 11.3", new[] { HlslDocumentation }),
        new HlslPlatform(5, 0, "HLSL 5.0: shader model 5.0, Direct3D 11", new[] { HlslDocumentation }),
        new HlslPlatform(4, 1, "HLSL 4.1: shader model 4.1, Direct3D 10.1", new[] { HlslDocumentation }),
        new HlslPlatform(4, 0, "HLSL 4.0: shader model 4.0, Direct3D 10", new[] { HlslDocumentation }),
        new HlslPlatform(3, 0, "HLSL 3.0: shader model 3.0, Direct3D 9.0c: no bitwise operators, no unsigned integers, no constant buffers", new[] { HlslDocumentation }),
        new HlslPlatform(2, 0, "HLSL 2.0: shader model 2.0, Direct3D 9", new[] { HlslDocumentation }),
        new HlslPlatform(1, 4, "HLSL 1.4: vertex shaders 1.1 and pixel shaders 1.4, Direct3D 8.1", new[] { HlslDocumentation }),
        new HlslPlatform(1, 3, "HLSL 1.3: vertex shaders 1.1 and pixel shaders 1.3, Direct3D 8.1", new[] { HlslDocumentation }),
        new HlslPlatform(1, 2, "HLSL 1.2: vertex shaders 1.1 and pixel shaders 1.2, Direct3D 8.1", new[] { HlslDocumentation }),
        new HlslPlatform(1, 1, "HLSL 1.1: vertex shaders 1.1 and pixel shaders 1.1, Direct3D 8, the oldest HLSL", new[] { HlslDocumentation })
    };

    /// <summary>The names "cs2x --platform" accepts, in catalog order, each once: a name with several processors has several profiles.</summary>
    public static IReadOnlyList<string> Names { get; } = All.Select(platform => platform.Name).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();

    /// <summary>What "cs2x --platform" takes for the platform of the machine that builds, which is also what a command line without the option means.</summary>
    public const string AutoName = "auto";

    /// <summary>The processors "cs2x --arch" names, in the order a message lists them.</summary>
    public static IReadOnlyList<CpuArchitecture> Architectures { get; } = new[] { CpuArchitecture.X64, CpuArchitecture.X86, CpuArchitecture.Arm64, CpuArchitecture.RiscV64 };

    /// <summary>
    /// The processor a value of "cs2x --arch" names, or null. The names and the other spellings
    /// are those IL2X takes: x64 (amd64, x86-64, x86_64), x86 (i386, i686, win32),
    /// arm64 (aarch64), riscv64 (rv64). Case does not matter. IL2X also has "arm" for 32-bit
    /// ARM, which no platform here has.
    /// </summary>
    public static CpuArchitecture? FindArchitecture(string name) => name.ToLowerInvariant() switch
    {
        "x64" or "amd64" or "x86-64" or "x86_64" => CpuArchitecture.X64,
        "x86" or "i386" or "i686" or "win32" => CpuArchitecture.X86,
        "arm64" or "aarch64" => CpuArchitecture.Arm64,
        "riscv64" or "rv64" => CpuArchitecture.RiscV64,
        _ => null
    };

    /// <summary>The processor of the machine CS2X runs on (of its system, not of the .NET process), which a program is built for when no "--arch" is given.</summary>
    public static CpuArchitecture HostArchitecture { get; } = RuntimeInformation.OSArchitecture switch
    {
        Architecture.X64 => CpuArchitecture.X64,
        Architecture.X86 => CpuArchitecture.X86,
        Architecture.Arm64 => CpuArchitecture.Arm64,
        Architecture.RiscV64 => CpuArchitecture.RiscV64,
        _ => CpuArchitecture.Other
    };

    /// <summary>True for a name "cs2x --platform" accepts (<see cref="Names"/>, or a JavaScript engine without its version). Case does not matter.</summary>
    public static bool IsName(string name) => Profiles(name).Count > 0;

    /// <summary>Every profile of a name: one for each processor it has, or the one of a platform without a processor. Empty for no name.</summary>
    public static IReadOnlyList<Platform> Profiles(string name)
    {
        var profiles = All.Where(platform => string.Equals(platform.Name, name, StringComparison.OrdinalIgnoreCase)).ToList();
        if (profiles.Count == 0) profiles = All.Where(platform => platform is JavaScriptEnginePlatform && string.Equals(platform.Family, name, StringComparison.OrdinalIgnoreCase)).ToList();
        return profiles;
    }

    /// <summary>The processor of a profile, or null for a platform whose programs are for no processor.</summary>
    public static CpuArchitecture? ArchitectureOf(Platform platform) => platform switch
    {
        NativePlatform native => native.Architecture,
        HostedPlatform hosted => hosted.Architecture,
        _ => null
    };

    /// <summary>The processors a name has profiles for, in catalog order. Empty for no name and for a platform without a processor.</summary>
    public static IReadOnlyList<CpuArchitecture> ArchitecturesOf(string name) =>
        Profiles(name).Select(ArchitectureOf).Where(architecture => architecture != null).Select(architecture => architecture!.Value).ToArray();

    /// <summary>
    /// The platforms a program may be built with BoehmGC for ("--gc boehm"): the PC, which is
    /// Windows, Linux and macOS, every version and architecture. This is the one list of them,
    /// and it is a list of what is allowed: a platform that is not on it has PortableGC only.
    /// No hosted platform is on it (wasm-2.0, asmjs, nacl-37, pnacl-37), nor a
    /// machine with any other system, nor any platform that is added, until a rule puts it here
    /// (AGENTS.md, "PortableGC", BoehmGC platforms). BoehmGC is built and tested for these and
    /// for nothing else.
    /// </summary>
    public static bool AllowsBoehm(Platform platform) =>
        platform is NativePlatform { OperatingSystem: OperatingSystemFamily.Windows or OperatingSystemFamily.Linux or OperatingSystemFamily.MacOS };

    /// <summary>The list of <see cref="AllowsBoehm"/> in words, for a message.</summary>
    public const string BoehmPlatforms = "Windows, Linux and macOS";

    /// <summary>
    /// The profile of this name for this processor, or null. Case does not matter. A JavaScript
    /// engine may be named without its version: "chrome" is "chrome-41".
    ///
    /// Without a processor it is the profile for the processor of the machine CS2X runs on
    /// (<see cref="HostArchitecture"/>), as "cs2x --platform win-11" without "--arch" is; null
    /// when the name has no profile for that processor. A platform without a processor is
    /// found by its name alone, and never with a processor.
    /// </summary>
    public static Platform? Find(string name, CpuArchitecture? architecture = null)
    {
        IReadOnlyList<Platform> profiles = Profiles(name);
        if (profiles.Count == 0) return null;
        if (ArchitectureOf(profiles[0]) == null) return architecture == null ? profiles[0] : null;
        CpuArchitecture wanted = architecture ?? HostArchitecture;
        return profiles.FirstOrDefault(profile => ArchitectureOf(profile) == wanted);
    }

    /// <summary>
    /// The platform of "cs2x --platform auto", which is also the one of a command line without
    /// "--platform": the profile of the machine CS2X runs on, for the processor that is named
    /// or for its own. Null when the machine has no profile for that processor (a system that
    /// is none of the catalog, a version older than every profile of it, a processor the system
    /// has no profile for): the platform then has to be named.
    /// </summary>
    public static NativePlatform? Auto(CpuArchitecture? architecture, out NativePlatform machine)
    {
        NativePlatform host = Host();
        machine = architecture == null || architecture == host.Architecture
            ? host
            : ForHost(host.OperatingSystem, Environment.OSVersion.Version, architecture.Value, architecture == CpuArchitecture.X86 ? 32 : 64, host.Endianness);
        return All.Contains(machine) ? machine : null;
    }

    /// <summary>A system at its version and a processor in words, for a message about a machine without a profile: "Windows 6.1 for x64".</summary>
    public static string MachineWords(NativePlatform machine) =>
        $"{SystemName(machine.OperatingSystem)} {machine.OperatingSystemVersion.Major}.{Math.Max(0, machine.OperatingSystemVersion.Minor)} for {ArchitectureName(machine.Architecture)}";

    /// <summary>
    /// The platform used when none is named: the machine CS2X runs on.
    ///
    /// The host maps to the newest profile that is not newer than its operating system, for its own
    /// CPU architecture: Windows 11 (build 22000 or later) is win-11, any other Windows 10 is win-10,
    /// Windows 8 and 8.1 are win-8, Windows 7 is win-7, Windows Vista is win-vista and Windows XP
    /// is win-xp. Only the operating system version is looked at, never the CPU model: the
    /// program runs on every machine that can run that system, not just this one.
    /// A Linux machine is the standard Linux of its processor and of its kernel (kernel 6.6:
    /// linux-standard-6; a kernel newer than every listed one: the newest listed): a machine is
    /// never taken for an embedded device, with any processor.
    /// A Mac is the macOS of its version, for an Intel processor (x64) or Apple silicon (arm64):
    /// macOS 26.7 is macos-26, and a macOS newer than every listed one is the newest listed.
    /// A host without a profile (Linux on a processor that has none or with a kernel before 6,
    /// a Mac with a macOS before 11) gets a description of itself with no CPU features.
    /// </summary>
    public static NativePlatform Host()
    {
        OperatingSystemFamily family =
            RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? OperatingSystemFamily.Windows :
            RuntimeInformation.IsOSPlatform(OSPlatform.Linux) ? OperatingSystemFamily.Linux :
            RuntimeInformation.IsOSPlatform(OSPlatform.OSX) ? OperatingSystemFamily.MacOS :
            OperatingSystemFamily.Other;

        return ForHost(family, Environment.OSVersion.Version, HostArchitecture, IntPtr.Size * 8, BitConverter.IsLittleEndian ? Endianness.Little : Endianness.Big);
    }

    /// <summary>The mapping of <see cref="Host"/>, for a host described by the caller.</summary>
    public static NativePlatform ForHost(OperatingSystemFamily family, Version version, CpuArchitecture architecture, int pointerBits, Endianness endianness)
    {
        NativePlatform? best = null;
        foreach (NativePlatform profile in All.OfType<NativePlatform>())
        {
            if (profile.OperatingSystem != family || profile.Architecture != architecture) continue;
            if (profile.SystemKind != SystemKind.Standard) continue;
            if (profile.OperatingSystemVersion > Normalize(version)) continue;
            if (best == null || profile.OperatingSystemVersion > best.OperatingSystemVersion) best = profile;
        }
        if (best != null) return best;

        string name = family switch
        {
            OperatingSystemFamily.Windows => "win",
            OperatingSystemFamily.Linux => "linux",
            OperatingSystemFamily.MacOS => "macos",
            OperatingSystemFamily.ClassicMacOS => "classic_mac",
            _ => "host"
        };
        ExecutableFormat format = family switch
        {
            OperatingSystemFamily.Windows => ExecutableFormat.PE,
            OperatingSystemFamily.Linux => ExecutableFormat.Elf,
            OperatingSystemFamily.MacOS => ExecutableFormat.MachO,
            _ => ExecutableFormat.Other
        };
        string versionText = version.Major + "." + Math.Max(0, version.Minor);
        return new NativePlatform(
            name, versionText, ArchitectureName(architecture),
            $"this machine ({SystemName(family)} {versionText}, {ArchitectureName(architecture)}); CS2X has no profile for it",
            family, version, architecture, pointerBits, endianness, None, format);
    }

    /// <summary>The name of a system as its maker writes it.</summary>
    public static string SystemName(OperatingSystemFamily family) => family == OperatingSystemFamily.MacOS ? "macOS" : family.ToString();

    public static string ArchitectureName(CpuArchitecture architecture) => architecture switch
    {
        CpuArchitecture.X86 => "x86",
        CpuArchitecture.X64 => "x64",
        CpuArchitecture.Arm64 => "arm64",
        CpuArchitecture.PowerPC => "ppc",
        CpuArchitecture.RiscV64 => "riscv64",
        _ => "other"
    };

    /// <summary>System.Version compares a missing build number as less than zero; make it zero.</summary>
    private static Version Normalize(Version version)
    {
        return new Version(version.Major, Math.Max(0, version.Minor), Math.Max(0, version.Build));
    }

    /// <summary>
    /// The profile of the same system, version and architecture as <paramref name="platform"/>
    /// that is for an embedded device, or null: what a message names for an option only such a
    /// platform has. A machine without a profile of its version gets the oldest listed one.
    /// </summary>
    public static NativePlatform? EmbeddedLike(NativePlatform platform)
    {
        NativePlatform[] embedded = All.OfType<NativePlatform>().Where(profile =>
            profile.SystemKind == SystemKind.Embedded && profile.OperatingSystem == platform.OperatingSystem && profile.Architecture == platform.Architecture).ToArray();
        return embedded.FirstOrDefault(profile => profile.OperatingSystemVersion.Major == platform.OperatingSystemVersion.Major)
            ?? embedded.OrderBy(profile => profile.OperatingSystemVersion).FirstOrDefault();
    }

    private static NativePlatform Linux(SystemKind kind, int kernel, CpuArchitecture architecture)
    {
        string product = (kind == SystemKind.Embedded ? "Linux on an embedded device" : "Linux with a standard kernel and C library, as on a PC") + ", kernel " + kernel + " and later";
        return new NativePlatform(
            "linux", kernel.ToString(System.Globalization.CultureInfo.InvariantCulture), ArchitectureName(architecture),
            product + ", " + ArchitectureName(architecture),
            OperatingSystemFamily.Linux, new Version(kernel, 0, 0),
            architecture, architecture == CpuArchitecture.X86 ? 32 : 64, Endianness.Little,
            None, ExecutableFormat.Elf, new[] { LinuxDocumentation + LinuxTestedOn(architecture) })
        {
            SystemKind = kind,
            Edition = kind == SystemKind.Embedded ? "embedded" : "standard"
        };
    }

    private static NativePlatform MacOS(int version, CpuArchitecture architecture)
    {
        return new NativePlatform(
            "macos", version.ToString(System.Globalization.CultureInfo.InvariantCulture), ArchitectureName(architecture),
            "macOS " + version + ", " + ArchitectureName(architecture),
            OperatingSystemFamily.MacOS, new Version(version, 0, 0),
            architecture, 64, Endianness.Little,
            None, ExecutableFormat.MachO, new[] { MacOSDocumentation });
    }

    private static NativePlatform Windows(
        string version, string product, Version systemVersion, CpuArchitecture architecture, string[] cpuFeatures, string source)
    {
        return new NativePlatform(
            "win", version, ArchitectureName(architecture), product + ", " + ArchitectureName(architecture),
            OperatingSystemFamily.Windows, Normalize(systemVersion),
            architecture, architecture == CpuArchitecture.X86 ? 32 : 64, Endianness.Little,
            cpuFeatures, ExecutableFormat.PE, new[] { source });
    }
}

namespace CS2X.Core.Platforms;

/// <summary>
/// What a program runs on: what "cs2x --platform" names. The user names the platform, and the
/// target (the output, "cs2x --target": CS2X.Core.Targets.Target) decides for itself what is best
/// for it (language level, flags, API use, ...).
///
/// A platform is a name, a version and a kind, and nothing here belongs to one target. A kind is
/// a subclass with the facts of that kind: an operating system exists for native platforms only
/// (<see cref="NativePlatform"/>); a hosted platform (<see cref="HostedPlatform"/>) has a host
/// instead, a program that runs its programs, and a CPU only where its programs are machine
/// code. A JavaScript platform (<see cref="JavaScriptPlatform"/>) is what a program written as
/// JavaScript runs in: any engine of a language level, or one engine from a version on. A Java
/// platform (<see cref="JavaPlatform"/>) is a release of Java SE, whose virtual machines run a
/// program written as Java. A Python platform (<see cref="PythonPlatform"/>) is a major version
/// of Python from a minor version on, whose interpreters run a program written as Python. A
/// Roku platform (<see cref="RokuPlatform"/>) is a version of Roku OS, whose devices run a
/// program written as BrightScript. An HLSL platform (<see cref="HlslPlatform"/>) is a version
/// of HLSL, the shader model of the graphics hardware that runs a program written as shaders.
/// Another kind of platform is another subclass, and a target says which platforms it supports.
///
/// Names have the form family-version. A name says what system or host the program is for and
/// never for which processor: where programs are machine code, the processor is named beside the
/// platform ("cs2x --arch", <see cref="CpuArchitecture"/>), as in IL2X, and one name stands
/// for the platform on every processor it has (<see cref="FullName"/> is the two together).
///   win-11, win-10         Windows 11 (x64, arm64); Windows 10 (x64, x86, arm64)
///   linux-standard-6, linux-embedded-6
///                          Linux as a PC has it; Linux on a device (x64, arm64, riscv64), kernel 6 and later
///   macos-11               macOS 11 and later (x64: an Intel Mac; arm64: Apple silicon)
///   wasm-2.0, nacl-37      WebAssembly 2.0; Native Client with Pepper 37 (x64, x86)
///   es-2015, chrome-41     JavaScript ES2015 in any engine; Chrome 41 and later only
///   java-25                Java SE 25 and later
///   python-3.4, python-2.7 Python 3 from 3.4 on; Python 2.7
///   roku-11.5              Roku OS 11.5 and later
///   hlsl-5.0               HLSL 5.0: shader model 5.0
///   classic_mac-os9        (future example) Mac OS 9
/// The family may contain "_" but no "-". A platform that never came in versions has none, and
/// its name is the family alone: asmjs.
///
/// A language is not a platform: C, JavaScript and HLSL are targets. A version of a language
/// that says what the program runs on is one: es-2015 for the target js, hlsl-5.0 for the
/// target hlsl.
/// </summary>
public abstract class Platform
{
    protected Platform(string family, string version, string description, string? variant = null)
    {
        if (family.Length == 0 || family.Contains('-')) throw new ArgumentException("A platform family is not empty and has no '-'.", nameof(family));
        if (version.Contains('-')) throw new ArgumentException("A platform version has no '-'.", nameof(version));
        if (variant != null && (variant.Length == 0 || variant.Contains('-'))) throw new ArgumentException("A platform variant is not empty and has no '-'.", nameof(variant));

        Family = family;
        Version = version;
        Variant = variant;
        Description = description;
    }

    /// <summary>The platform without its version: "win", "classic_mac".</summary>
    public string Family { get; }

    /// <summary>The version as it is written in the name: "11", "os9". Empty for a platform that never came in versions.</summary>
    public string Version { get; }

    /// <summary>
    /// What kind of system of its family the platform is, where the family has kinds that a
    /// version does not tell apart: "standard" and "embedded" for Linux. It stands between the
    /// family and the version in the name ("linux-standard-6"). Null for every other platform.
    /// </summary>
    public string? Edition { get; init; }

    /// <summary>
    /// The processor the programs of this platform are machine code for, as "cs2x --arch" names
    /// it ("x64", "arm64"), or null for a platform whose programs are the same on every machine.
    /// It is not part of the name: one name has a profile for each of its processors.
    /// </summary>
    public string? Variant { get; }

    /// <summary>One line for people: "Windows 11, x64".</summary>
    public string Description { get; }

    /// <summary>The name the user gives to "cs2x --platform": "win-11", "linux-standard-6". The processor is no part of it.</summary>
    public string Name => Family + (Edition == null ? "" : "-" + Edition) + (Version.Length == 0 ? "" : "-" + Version);

    /// <summary>
    /// The name and the processor, which together are one profile: "win-11 arm64". The name
    /// alone for a platform without a processor ("wasm-2.0"). For lists and for messages where
    /// the processor is the point; a command line gives the two apart ("--platform win-11 --arch arm64").
    /// </summary>
    public string FullName => Variant == null ? Name : Name + " " + Variant;

    /// <summary>The kind in words, for messages: "native platform".</summary>
    public abstract string KindName { get; }

    public override string ToString() => FullName;
}

public enum OperatingSystemFamily
{
    Windows,
    Linux,
    MacOS,

    /// <summary>Mac OS 9 and earlier. No profile yet; a legacy platform the model must be able to describe.</summary>
    ClassicMacOS,
    Other
}

public enum CpuArchitecture
{
    X86,
    X64,
    Arm64,
    PowerPC,

    /// <summary>64-bit RISC-V (RV64GC), as Linux has it.</summary>
    RiscV64,
    Other
}

public enum Endianness
{
    Little,
    Big
}

public enum ExecutableFormat
{
    /// <summary>Portable Executable: Windows.</summary>
    PE,
    Elf,
    MachO,

    /// <summary>Preferred Executable Format: classic Mac OS on PowerPC.</summary>
    Pef,
    Other
}

/// <summary>
/// Instruction-set features a platform guarantees beyond the base of its CPU architecture, named as
/// the platform's own documentation names them. An emitter may use a feature only when the platform
/// lists it: the baseline is never raised above what the platform guarantees.
/// </summary>
public static class CpuFeature
{
    public const string Sse2 = "sse2";
    public const string Sse41 = "sse4.1";
    public const string Cmpxchg16b = "cmpxchg16b";
    public const string LahfSahf = "lahf-sahf";
    public const string PrefetchW = "prefetchw";

    /// <summary>The atomic instructions of ARMv8.1 (Large System Extensions).</summary>
    public const string ArmV81Atomics = "armv8.1-atomics";
}

/// <summary>What a platform offers for running several threads of one program.</summary>
public enum ThreadSupport
{
    /// <summary>No threads of any kind: a program has one flow of control.</summary>
    None,

    /// <summary>
    /// Threads that only hand over where the program lets them (cooperative), such as the Thread
    /// Manager of classic Mac OS: nothing runs at the same time and nothing is interrupted.
    /// </summary>
    Cooperative,

    /// <summary>Threads the system schedules and may run at the same time on several processors.</summary>
    Preemptive
}

/// <summary>
/// What kind of system a native platform is, where one operating system comes in kinds that a
/// program has to be built differently for. Linux does: the same kernel runs a PC and a device.
/// </summary>
public enum SystemKind
{
    /// <summary>
    /// A system with everything a PC or a server has: a kernel with all its common features and
    /// a full C library. A program may rely on them. Every platform is this unless it says otherwise.
    /// </summary>
    Standard,

    /// <summary>
    /// A system made for one device, where a feature of the kernel or of the C library may be
    /// missing. A program for it may be built with what stands in for such a feature.
    /// </summary>
    Embedded
}

/// <summary>
/// An operating system at a version on a CPU architecture: the facts about the platform itself.
/// Nothing here says how any emitter uses them.
/// </summary>
public sealed class NativePlatform : Platform
{
    public NativePlatform(
        string family, string version, string? variant, string description,
        OperatingSystemFamily operatingSystem, Version operatingSystemVersion,
        CpuArchitecture architecture, int pointerBits, Endianness endianness,
        IReadOnlyList<string> cpuFeatures, ExecutableFormat executableFormat,
        IReadOnlyList<string>? sources = null)
        : base(family, version, description, variant)
    {
        OperatingSystem = operatingSystem;
        OperatingSystemVersion = operatingSystemVersion;
        Architecture = architecture;
        PointerBits = pointerBits;
        Endianness = endianness;
        CpuFeatures = cpuFeatures;
        ExecutableFormat = executableFormat;
        Sources = sources ?? Array.Empty<string>();
        Threads = operatingSystem switch
        {
            OperatingSystemFamily.Windows or OperatingSystemFamily.Linux or OperatingSystemFamily.MacOS => ThreadSupport.Preemptive,
            OperatingSystemFamily.ClassicMacOS => ThreadSupport.Cooperative,
            _ => ThreadSupport.None
        };
    }

    public override string KindName => "native platform";

    /// <summary>
    /// What the platform has for threads. It follows from the operating system unless a profile
    /// says otherwise: Windows (every version CS2X has a profile for), Linux and macOS schedule
    /// threads themselves. An emitter decides what a program's threads become on the platform;
    /// where the platform has none that run at the same time, they have to be emulated.
    /// </summary>
    public ThreadSupport Threads { get; init; }

    /// <summary>The kind of system; see <see cref="SystemKind"/>.</summary>
    public SystemKind SystemKind { get; init; }

    public OperatingSystemFamily OperatingSystem { get; }

    /// <summary>
    /// The oldest version of the operating system the program must run on, as the system numbers
    /// itself: 6.1 for Windows 7, 10.0.22000 for Windows 11.
    /// </summary>
    public Version OperatingSystemVersion { get; }

    public CpuArchitecture Architecture { get; }

    /// <summary>The size of a pointer, in bits: 32 or 64.</summary>
    public int PointerBits { get; }

    public Endianness Endianness { get; }

    /// <summary>
    /// The CPU baseline: what every machine that runs this operating system version has beyond the
    /// base of the architecture (<see cref="CpuFeature"/>). Empty means the base only.
    /// </summary>
    public IReadOnlyList<string> CpuFeatures { get; }

    public ExecutableFormat ExecutableFormat { get; }

    /// <summary>Where the facts of this profile come from.</summary>
    public IReadOnlyList<string> Sources { get; }

    public bool Has(string cpuFeature) => CpuFeatures.Contains(cpuFeature);
}

/// <summary>What the programs of a hosted platform are made of.</summary>
public enum HostedCode
{
    /// <summary>A WebAssembly module, and the JavaScript that loads it and gives it a system.</summary>
    WebAssembly,

    /// <summary>JavaScript in the asm.js subset, which a JavaScript engine can compile ahead of time.</summary>
    AsmJs,

    /// <summary>Machine code of one CPU architecture that runs inside the Native Client sandbox (a .nexe).</summary>
    NativeClient,

    /// <summary>Portable Native Client: bitcode the host translates to the machine code of its CPU (a .pexe).</summary>
    PortableNativeClient
}

/// <summary>
/// A platform whose programs do not run on an operating system but inside a host: a browser, or
/// a program that stands in for one (node.js for WebAssembly, the loader of the Native Client
/// SDK; an asm.js program has the browser only). The host is
/// what starts the program, gives it memory and a console, and decides which machines it runs
/// on; the program never sees the operating system.
///
/// So there is no operating system here and, with one exception, no CPU: WebAssembly, asm.js
/// and Portable Native Client programs are the same on every machine. A Native Client program
/// is machine code and has the CPU architecture it was built for.
///
/// The version is the one of the platform's own specification: of WebAssembly for WebAssembly,
/// of the Pepper interface (which is also the oldest Chrome) for Native Client.
/// </summary>
public sealed class HostedPlatform : Platform
{
    public HostedPlatform(
        string family, string version, string? variant, string description,
        HostedCode code, CpuArchitecture? architecture, int pointerBits, ThreadSupport threads,
        IReadOnlyList<string>? sources = null)
        : base(family, version, description, variant)
    {
        Code = code;
        Architecture = architecture;
        PointerBits = pointerBits;
        Threads = threads;
        Sources = sources ?? Array.Empty<string>();
    }

    public override string KindName => "hosted platform";

    public HostedCode Code { get; }

    /// <summary>The CPU architecture of the program's machine code, or null for a program that is the same on every machine.</summary>
    public CpuArchitecture? Architecture { get; }

    /// <summary>The size of a pointer, in bits. 32 on every hosted platform so far, also for Native Client on x64.</summary>
    public int PointerBits { get; }

    /// <summary>What the platform has for threads; see <see cref="NativePlatform.Threads"/>.</summary>
    public ThreadSupport Threads { get; }

    /// <summary>Where the facts of this profile come from.</summary>
    public IReadOnlyList<string> Sources { get; }
}

/// <summary>
/// What a JavaScript engine has beyond the language of ECMAScript 5, named after the thing itself.
/// An emitter may use a feature only when the platform lists it, and a program checks for each
/// one it uses when it is loaded.
/// </summary>
public static class JavaScriptFeature
{
    /// <summary>Int8Array to Float64Array, ArrayBuffer.</summary>
    public const string TypedArrays = "typed-arrays";
    public const string MathImul = "Math.imul";
    public const string MathFround = "Math.fround";

    /// <summary>
    /// The library of ECMAScript 2015 that programs use: String.prototype.repeat, includes, startsWith
    /// and endsWith, Math.trunc, WeakMap, ArrayBuffer.isView.
    /// </summary>
    public const string Library2015 = "es2015-library";
}

/// <summary>The JavaScript engines that have a platform of their own.</summary>
public enum JavaScriptEngine
{
    Chrome,
    Firefox,
    Safari,
    Node
}

/// <summary>
/// A platform whose programs are JavaScript source: what runs them is a JavaScript engine, in a
/// browser, in node.js or inside another program. There is no operating system, no CPU and no
/// pointer size here. There are two kinds:
///
///   general             a language level (<see cref="JavaScriptLanguagePlatform"/>): es-2015.
///                       The program runs in every engine that has the features of that level.
///   engine-specific     one engine from a version on (<see cref="JavaScriptEnginePlatform"/>):
///                       chrome-41. The program runs in that engine, at that version or a later
///                       one, and in no other.
///
/// Either way the platform is a minimum: a newer engine runs a program built for an older one.
/// </summary>
public abstract class JavaScriptPlatform : Platform
{
    protected JavaScriptPlatform(string family, string version, string description, IReadOnlyList<string> features, IReadOnlyList<string>? sources)
        : base(family, version, description)
    {
        Features = features;
        Sources = sources ?? Array.Empty<string>();
    }

    /// <summary>What every engine of this platform has beyond ECMAScript 5 (<see cref="JavaScriptFeature"/>).</summary>
    public IReadOnlyList<string> Features { get; }

    /// <summary>A JavaScript program has one thread; workers share no objects with it.</summary>
    public ThreadSupport Threads => ThreadSupport.None;

    /// <summary>Where the facts of this profile come from.</summary>
    public IReadOnlyList<string> Sources { get; }

    public bool Has(string feature) => Features.Contains(feature);
}

/// <summary>The general JavaScript platform of a language level: any engine that has its features.</summary>
public sealed class JavaScriptLanguagePlatform : JavaScriptPlatform
{
    public JavaScriptLanguagePlatform(int year, string description, IReadOnlyList<string> features, IReadOnlyList<string>? sources = null)
        : base("es", year.ToString(System.Globalization.CultureInfo.InvariantCulture), description, features, sources)
    {
        Year = year;
    }

    public override string KindName => "general JavaScript platform";

    /// <summary>The edition of ECMAScript, by its year: 2015.</summary>
    public int Year { get; }

    /// <summary>The level as people write it: "ES2015".</summary>
    public string LevelName => "ES" + Version;
}

/// <summary>One JavaScript engine from a version on: the programs of this platform run in no other engine.</summary>
public sealed class JavaScriptEnginePlatform : JavaScriptPlatform
{
    public JavaScriptEnginePlatform(JavaScriptEngine engine, int minimumVersion, string description, IReadOnlyList<string> features, IReadOnlyList<string>? sources = null)
        : base(FamilyOf(engine), minimumVersion.ToString(System.Globalization.CultureInfo.InvariantCulture), description, features, sources)
    {
        Engine = engine;
        MinimumVersion = minimumVersion;
    }

    public override string KindName => "JavaScript engine platform";

    public JavaScriptEngine Engine { get; }

    /// <summary>The oldest major version of the engine that runs the program.</summary>
    public int MinimumVersion { get; }

    /// <summary>The engine as people write it: "Chrome", "node.js".</summary>
    public string EngineName => NameOf(Engine);

    /// <summary>The first part of the platform name: "chrome".</summary>
    public static string FamilyOf(JavaScriptEngine engine) => engine switch
    {
        JavaScriptEngine.Chrome => "chrome",
        JavaScriptEngine.Firefox => "firefox",
        JavaScriptEngine.Safari => "safari",
        _ => "node"
    };

    public static string NameOf(JavaScriptEngine engine) => engine switch
    {
        JavaScriptEngine.Chrome => "Chrome",
        JavaScriptEngine.Firefox => "Firefox",
        JavaScriptEngine.Safari => "Safari",
        _ => "node.js"
    };
}

/// <summary>
/// A platform whose programs are Java classes: what runs them is a Java virtual machine of a
/// Java SE release or a later one. There is no operating system and no CPU here: the same
/// classes run on every machine that has such a virtual machine. The name is the release:
/// java-25. So far the machine is a PC (Windows, Linux, macOS); a Java platform that is not
/// (Android) would be another kind.
/// </summary>
public sealed class JavaPlatform : Platform
{
    public JavaPlatform(int release, string description, IReadOnlyList<string>? sources = null)
        : base("java", release.ToString(System.Globalization.CultureInfo.InvariantCulture), description)
    {
        Release = release;
        Sources = sources ?? Array.Empty<string>();
    }

    public override string KindName => "Java platform";

    /// <summary>The Java SE release whose language and library a program may use, and the oldest that runs it: 25.</summary>
    public int Release { get; }

    /// <summary>A Java virtual machine has threads of its own on every machine.</summary>
    public ThreadSupport Threads => ThreadSupport.Preemptive;

    /// <summary>Where the facts of this profile come from.</summary>
    public IReadOnlyList<string> Sources { get; }
}

/// <summary>
/// A platform whose programs are Python source: what runs them is a Python interpreter of one
/// major version, at a minor version or a later one. Python 2 and Python 3 are two languages
/// to a program (text, integers, the library), so each is a platform and a program for one
/// does not run on the other: python-3.4 is Python 3 from 3.4 on, python-2.7 is Python 2.7.
/// There is no operating system and no CPU here: the same file runs on every machine that has
/// such an interpreter. So far the machine is a PC (Windows, Linux, macOS).
/// </summary>
public sealed class PythonPlatform : Platform
{
    public PythonPlatform(int major, int minor, string description, IReadOnlyList<string>? sources = null)
        : base("python", major.ToString(System.Globalization.CultureInfo.InvariantCulture) + "." + minor.ToString(System.Globalization.CultureInfo.InvariantCulture), description)
    {
        Major = major;
        Minor = minor;
        Sources = sources ?? Array.Empty<string>();
    }

    public override string KindName => "Python platform";

    /// <summary>The major version of the language, which is the only one that runs the program: 2 or 3.</summary>
    public int Major { get; }

    /// <summary>The oldest minor version of that major version that runs the program: 7 for Python 2, 4 for Python 3.</summary>
    public int Minor { get; }

    /// <summary>The version as people write it: "Python 3.4".</summary>
    public string VersionName => "Python " + Version;

    /// <summary>
    /// A Python interpreter has threads of the system on every machine. One of them runs Python
    /// code at a time (the interpreter lock), so they behave like threads and add no speed.
    /// </summary>
    public ThreadSupport Threads => ThreadSupport.Preemptive;

    /// <summary>Where the facts of this profile come from.</summary>
    public IReadOnlyList<string> Sources { get; }
}

/// <summary>
/// A platform whose programs are BrightScript source: what runs them is a Roku device, a
/// streaming player or a television, with Roku OS at a version or a later one. The program is
/// a channel, a folder with a manifest and the source, which the device compiles itself when
/// the channel starts. There is no operating system the program can reach and no CPU that
/// matters to it: the same channel runs on every Roku device that has the Roku OS version.
/// </summary>
public sealed class RokuPlatform : Platform
{
    public RokuPlatform(int major, int minor, string description, IReadOnlyList<string>? sources = null)
        : base("roku", major.ToString(System.Globalization.CultureInfo.InvariantCulture) + "." + minor.ToString(System.Globalization.CultureInfo.InvariantCulture), description)
    {
        Major = major;
        Minor = minor;
        Sources = sources ?? Array.Empty<string>();
    }

    public override string KindName => "Roku platform";

    /// <summary>The major version of the oldest Roku OS that runs the program: 11.</summary>
    public int Major { get; }

    /// <summary>The minor version of that Roku OS: 5.</summary>
    public int Minor { get; }

    /// <summary>The version as people write it: "Roku OS 11.5".</summary>
    public string VersionName => "Roku OS " + Version;

    /// <summary>
    /// BrightScript has no threads a program can start: the code of a channel's source folder
    /// runs on one thread. (A SceneGraph Task node is another thing: a component with a script
    /// of its own and no memory in common with this one.) The BrightScript target emulates
    /// the threads of a program on that one thread.
    /// </summary>
    public ThreadSupport Threads => ThreadSupport.None;

    /// <summary>Where the facts of this profile come from.</summary>
    public IReadOnlyList<string> Sources { get; }
}
/// <summary>
/// A platform whose programs are HLSL shaders: what runs them is graphics hardware, through a
/// Direct3D that has the shader model of this version or a later one. The version of HLSL is
/// the shader model: HLSL 5.0 is what a vs_5_0 and a ps_5_0 shader are written in. There is no
/// operating system and no CPU a shader can reach, no memory it allocates and nothing it runs
/// by itself: a program draws with it.
/// </summary>
public sealed class HlslPlatform : Platform
{
    public HlslPlatform(int major, int minor, string description, IReadOnlyList<string>? sources = null)
        : base("hlsl", major.ToString(System.Globalization.CultureInfo.InvariantCulture) + "." + minor.ToString(System.Globalization.CultureInfo.InvariantCulture), description)
    {
        Major = major;
        Minor = minor;
        Sources = sources ?? Array.Empty<string>();
    }

    public override string KindName => "platform of HLSL";

    /// <summary>The major version of the shader model: 5.</summary>
    public int Major { get; }

    /// <summary>The minor version of the shader model: 0.</summary>
    public int Minor { get; }

    /// <summary>The version as people write it: "HLSL 5.0".</summary>
    public string VersionName => "HLSL " + Version;

    /// <summary>True when the version is this one or a later one.</summary>
    public bool IsAtLeast(int major, int minor) => Major > major || (Major == major && Minor >= minor);

    /// <summary>A shader has no threads.</summary>
    public ThreadSupport Threads => ThreadSupport.None;

    /// <summary>Where the facts of this profile come from.</summary>
    public IReadOnlyList<string> Sources { get; }
}

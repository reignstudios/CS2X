using CS2X.Core.Platforms;

namespace CS2X.Core.Targets;

/// <summary>
/// The version of the language a target writes a program in: a release of Java, a version of
/// Python, a shader model of HLSL, a version of GLSL or of GLSL ES.
///
/// A standard is not a platform. The platform ("cs2x --platform", <see cref="Platform"/>) is the
/// system or the host a program runs on, such as win-11 or roku-9.4, and it is the same kind of
/// thing for every target; the standard is what the output is written in, and each target has
/// its own (a decision of the owner: "--platform" is never a version of a language or of a
/// runtime). No option of its own names a standard either: it is part of the name of the
/// compiler, where a compiler is of one version, or of the architecture, where one compiler
/// takes several (<see cref="Target.StandardIn"/>, <see cref="Target.WordOf"/>):
///   --compiler javac-25                      Java SE 25 and later
///   --compiler cpython-3.4, cpython-2.7      Python 3 from 3.4 on; Python 2.7
///   --arch hlsl-5.0                          HLSL 5.0: shader model 5.0
///   --arch glsl-3.30, glsl-es-3.00           GLSL 3.30; GLSL ES 3.00
/// The name without a version (javac, cpython, hlsl, glsl) is the standard of a program that
/// names none (<see cref="Target.DefaultStandard"/>).
///
/// <see cref="Name"/> is the language and the version (java-25, python-3.4, hlsl-5.0): what
/// generated files and messages call the standard by, whatever the option that names it. A
/// target without standards has none to name: C, whose dialect its platform and its compiler
/// decide, JavaScript, whose level is its platform (es6), and BrightScript, whose language is
/// the one of the Roku OS that is its platform.
/// </summary>
public abstract class LanguageStandard
{
    protected LanguageStandard(string family, string version, string description, IReadOnlyList<string>? sources)
    {
        if (family.Length == 0 || family.Contains('-')) throw new ArgumentException("The family of a standard is not empty and has no '-'.", nameof(family));
        // A version may have a '-': "es-3.00" of GLSL ES, whose name is glsl-es-3.00. No word of a command line is cut at one.
        if (version.Length == 0) throw new ArgumentException("The version of a standard is not empty.", nameof(version));

        Family = family;
        Version = version;
        Description = description;
        Sources = sources ?? Array.Empty<string>();
    }

    /// <summary>The standard without its version: "java", "python", "hlsl".</summary>
    public string Family { get; }

    /// <summary>The version as it is written in the name: "25", "3.4", "5.0", "es-3.00".</summary>
    public string Version { get; }

    /// <summary>The language and the version: "java-25". Not what a command line names it by: that is <see cref="Target.WordOf"/>.</summary>
    public string Name => Family + "-" + Version;

    /// <summary>One line for people: "Java SE 25 and later".</summary>
    public string Description { get; }

    /// <summary>The kind in words, for messages: "release of Java".</summary>
    public abstract string KindName { get; }

    /// <summary>Where the facts of this standard come from.</summary>
    public IReadOnlyList<string> Sources { get; }

    public override string ToString() => Name;
}

/// <summary>
/// A release of Java SE: the language and the library a program of the target java may use, and
/// the oldest Java virtual machine that runs it ("javac --release").
/// </summary>
public sealed class JavaStandard : LanguageStandard
{
    public JavaStandard(int release, string description, IReadOnlyList<string>? sources = null)
        : base("java", release.ToString(System.Globalization.CultureInfo.InvariantCulture), description, sources)
    {
        Release = release;
    }

    public override string KindName => "release of Java";

    /// <summary>The release as a number: 25.</summary>
    public int Release { get; }

    /// <summary>The release as people write it: "Java SE 25".</summary>
    public string VersionName => "Java SE " + Version;
}

/// <summary>
/// A version of Python: a major version of the language from a minor version on. Python 2 and
/// Python 3 are two languages to a program (text, integers, the library), so each is a standard
/// and a program written for one does not run on the other: python-3.4 is Python 3 from 3.4 on,
/// python-2.7 is Python 2.7.
/// </summary>
public sealed class PythonStandard : LanguageStandard
{
    public PythonStandard(int major, int minor, string description, IReadOnlyList<string>? sources = null)
        : base("python", major.ToString(System.Globalization.CultureInfo.InvariantCulture) + "." + minor.ToString(System.Globalization.CultureInfo.InvariantCulture), description, sources)
    {
        Major = major;
        Minor = minor;
    }

    public override string KindName => "version of Python";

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
}

/// <summary>
/// A version of HLSL: the shader model the shaders of the target hlsl are written and compiled
/// for. HLSL 5.0 is what a vs_5_0 and a ps_5_0 shader are written in; graphics hardware with
/// that shader model or a later one runs them.
///
/// Shader model 2 has two more versions, which are named by a letter as their profiles are:
/// hlsl-2.a (vs_2_a and ps_2_a, the hardware of NVIDIA of that time) and hlsl-2.b (vs_2_0 and
/// ps_2_b, the hardware of ATI: there is no vs_2_b). Both are HLSL 2.0 with longer programs,
/// and 2.a also has the derivatives in a pixel function. To a shader they count in the order
/// 2.0, 2.b, 2.a, 3.0 (<see cref="Step"/>): what the language of one has, the next has too.
/// </summary>
public sealed class HlslStandard : LanguageStandard
{
    public HlslStandard(int major, int minor, string description, IReadOnlyList<string>? sources = null, string letter = "")
        : base("hlsl", major.ToString(System.Globalization.CultureInfo.InvariantCulture) + "." + (letter.Length > 0 ? letter : minor.ToString(System.Globalization.CultureInfo.InvariantCulture)), description, sources)
    {
        if (letter.Length > 0 && (minor != 0 || StepOf(letter) == 0)) throw new ArgumentException("The letter of a version of HLSL is a or b, and its minor version is 0.", nameof(letter));
        Major = major;
        Minor = minor;
        Letter = letter;
    }

    /// <summary>The letter of hlsl-2.a and hlsl-2.b: "a", "b". Empty for every other version.</summary>
    public string Letter { get; }

    /// <summary>Where a version with a letter stands among those of its number: 0 without a letter, 1 for b, 2 for a.</summary>
    public int Step => StepOf(Letter);

    /// <summary>The step of a letter: 1 for "b", 2 for "a", 0 for anything else.</summary>
    public static int StepOf(string letter) => letter switch { "b" or "B" => 1, "a" or "A" => 2, _ => 0 };

    public override string KindName => "version of HLSL";

    /// <summary>The major version of the shader model: 5.</summary>
    public int Major { get; }

    /// <summary>The minor version of the shader model: 0.</summary>
    public int Minor { get; }

    /// <summary>The version as people write it: "HLSL 5.0".</summary>
    public string VersionName => "HLSL " + Version;

    /// <summary>True when the version is this one or a later one.</summary>
    public bool IsAtLeast(int major, int minor) => Major > major || (Major == major && Minor >= minor);

    /// <summary>The same for a version that may have a letter: 2.a is at least 2.b, and 3.0 is at least both.</summary>
    public bool IsAtLeast(HlslStandard other) => Major > other.Major || (Major == other.Major && (Minor > other.Minor || (Minor == other.Minor && Step >= other.Step)));

    /// <summary>A shader has no threads.</summary>
    public ThreadSupport Threads => ThreadSupport.None;
}

/// <summary>
/// A version of GLSL or of GLSL ES: what the shaders of the target glsl are written in. The two
/// are different languages, each with version numbers of its own (GLSL 3.30 is the language of
/// OpenGL 3.3, GLSL ES 3.00 the one of OpenGL ES 3.0), so the name of a version says which it
/// is: glsl-3.30, glsl-es-3.00 (a decision of the owner). There is no glsl-3.00.
/// </summary>
public sealed class GlslStandard : LanguageStandard
{
    public GlslStandard(bool es, int major, int minor, string description, IReadOnlyList<string>? sources = null)
        : base("glsl", (es ? "es-" : "") + major.ToString(System.Globalization.CultureInfo.InvariantCulture) + "." + minor.ToString("00", System.Globalization.CultureInfo.InvariantCulture), description, sources)
    {
        Es = es;
        Major = major;
        Minor = minor;
    }

    public override string KindName => Es ? "version of GLSL ES" : "version of GLSL";

    /// <summary>True for GLSL ES, the language of OpenGL ES.</summary>
    public bool Es { get; }

    /// <summary>The major version: 3.</summary>
    public int Major { get; }

    /// <summary>The minor version, as the two digits a version of GLSL has: 30.</summary>
    public int Minor { get; }

    /// <summary>The version as people write it: "GLSL 3.30", "GLSL ES 3.00".</summary>
    public string VersionName => (Es ? "GLSL ES " : "GLSL ") + Major.ToString(System.Globalization.CultureInfo.InvariantCulture) + "." + Minor.ToString("00", System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>A shader has no threads.</summary>
    public ThreadSupport Threads => ThreadSupport.None;
}

/// <summary>
/// A version of the Metal Shading Language (MSL): what the shaders of a program for Metal are
/// written in. The name is the version exactly, as for HLSL and GLSL ("msl-2.4"): a shader is
/// compiled as one version of the language, and a Metal of that version or a later one runs it.
/// The version of the language and the version of Metal have one number: MSL 2.4 came with
/// the Metal of macOS 12, and the graphics API of that name ("--target metal-2.4") takes MSL
/// 1.1 to 2.4.
///
/// MSL 1.0 is not here: it is of iOS alone (MTLLanguageVersion1_0 is not available on macOS),
/// and CS2X has no platform of iOS.
/// </summary>
public sealed class MslStandard : LanguageStandard
{
    public MslStandard(int major, int minor, string firstSystem, string description, IReadOnlyList<string>? sources = null)
        : base("msl", major.ToString(System.Globalization.CultureInfo.InvariantCulture) + "." + minor.ToString(System.Globalization.CultureInfo.InvariantCulture), description, sources)
    {
        Major = major;
        Minor = minor;
        FirstMacOS = System.Version.Parse(firstSystem);
    }

    public override string KindName => "version of the Metal Shading Language";

    /// <summary>The major version: 2.</summary>
    public int Major { get; }

    /// <summary>The minor version: 4.</summary>
    public int Minor { get; }

    /// <summary>The first macOS whose Metal compiles this version of the language (MTLLanguageVersion in MTLLibrary.h): 12.0 for MSL 2.4.</summary>
    public System.Version FirstMacOS { get; }

    /// <summary>The version as people write it: "MSL 2.4".</summary>
    public string VersionName => "MSL " + Version;

    /// <summary>True for this version and every later one.</summary>
    public bool IsAtLeast(int major, int minor) => Major > major || (Major == major && Minor >= minor);

    /// <summary>A shader has no threads.</summary>
    public ThreadSupport Threads => ThreadSupport.None;
}

/// <summary>
/// Every standard that has a name, for all targets: the one place that knows them, as
/// <see cref="PlatformCatalog"/> is for platforms. A target takes the ones of its language
/// (<see cref="Target.Standards"/>).
///
/// Java (<see cref="JavaStandard"/>):
///
///   name          written for
///   java-25       Java SE 25 and later: the JDK that compiles the program is 25 or later
///
/// The name is a minimum, as everywhere: a newer Java virtual machine runs the program. 25 is
/// the release the sources are written for and so far the only one.
///
/// Python (<see cref="PythonStandard"/>):
///
///   name          written for
///   python-3.4    Python 3, version 3.4 or later (CPython)
///   python-2.7    Python 2.7 (CPython)
///
/// Python 2 and Python 3 are different languages to a program, so each is a standard of its own
/// and a program for one refuses to start on the other. Within a major version the name is a
/// minimum, as everywhere. 3.4 has everything the runtime of a program uses (the newest is
/// gc.get_stats, of 3.4; the "u" prefix of a string literal came back in 3.3); 2.7 is the last
/// Python 2, and the one that shares enough syntax with Python 3 for one emitter.
///
/// HLSL (<see cref="HlslStandard"/>):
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
///
/// GLSL (<see cref="GlslStandard"/>):
///
///   name            first line of a shader     the language of
///   glsl-4.60       #version 460 core          OpenGL 4.6
///   glsl-4.50       #version 450 core          OpenGL 4.5
///   glsl-4.40       #version 440 core          OpenGL 4.4
///   glsl-4.30       #version 430 core          OpenGL 4.3
///   glsl-4.20       #version 420 core          OpenGL 4.2
///   glsl-4.10       #version 410 core          OpenGL 4.1
///   glsl-4.00       #version 400 core          OpenGL 4.0
///   glsl-3.30       #version 330 core          OpenGL 3.3
///   glsl-1.50       #version 150 core          OpenGL 3.2
///   glsl-1.40       #version 140               OpenGL 3.1
///   glsl-1.30       #version 130               OpenGL 3.0
///   glsl-1.20       #version 120               OpenGL 2.1
///   glsl-1.10       #version 110               OpenGL 2.0
///   glsl-es-3.20    #version 320 es            OpenGL ES 3.2
///   glsl-es-3.10    #version 310 es            OpenGL ES 3.1
///   glsl-es-3.00    #version 300 es            OpenGL ES 3.0 and WebGL 2
///   glsl-es-1.00    #version 100               OpenGL ES 2.0 and WebGL 1
///
/// The name is that version exactly, as for HLSL, and every version of both languages is
/// there (a decision of the owner: GLSL from 1.10 on and GLSL ES from 1.00 on, each by its
/// specification, without extensions). GLSL 3.30 and GLSL ES 3.00 are the first of each
/// language whose specification has all a shader of CS2X can be written with (uniform blocks,
/// numbered inputs and outputs, integers with bits, switch). An older version is written with
/// what it has, and the analyzer refuses what it has nothing for. What a version has, and
/// which versions are compiled for Vulkan, the GLSL emitter knows (GlslVersion).
///
/// The Metal Shading Language (<see cref="MslStandard"/>):
///
///   name        compiled as (-std=)     the language of
///   msl-4.1     metal4.1                Metal 4.1: macOS 27
///   msl-4.0     metal4.0                Metal 4: macOS 26
///   msl-3.2     metal3.2                Metal 3.2: macOS 15
///   msl-3.1     metal3.1                Metal 3.1: macOS 14
///   msl-3.0     metal3.0                Metal 3: macOS 13
///   msl-2.4     macos-metal2.4          Metal 2.4: macOS 12
///   msl-2.3     macos-metal2.3          Metal 2.3: macOS 11
///   msl-2.2     macos-metal2.2          Metal 2.2: macOS 10.15
///   msl-2.1     macos-metal2.1          Metal 2.1: macOS 10.14
///   msl-2.0     macos-metal2.0          Metal 2: macOS 10.13
///   msl-1.2     macos-metal1.2          Metal 1.2: macOS 10.12
///   msl-1.1     macos-metal1.1          Metal 1.1: OS X 10.11
///
/// The name is that version exactly. The versions and the macOS of each are those of
/// MTLLanguageVersion in MTLLibrary.h of the macOS SDK; MSL 1.0 is of iOS alone and is no
/// version here. What a version has, the Metal emitter knows (MetalVersion).
/// </summary>
public static class LanguageStandards
{
    private const string JavaSpecification = "The Java Language Specification and the Java SE API Specification, Java SE 25 (Oracle, docs.oracle.com/javase/specs): the release the sources of a program are written for (\"javac --release 25\"). Programs are compiled and run with the JDK 25 of Eclipse Temurin";

    private const string Python3Documentation = "The Python Language Reference and The Python Standard Library, version 3.4 (python.org): gc.get_stats, the newest thing a program uses, is new in 3.4; threading.get_ident and the u prefix of a string literal are of 3.3. Programs are tested on CPython 3.7 and 3.14";
    private const string Python2Documentation = "The Python Language Reference and The Python Standard Library, version 2.7 (python.org): the last release of Python 2, with the syntax Python 3 shares (except ... as, class decorators, the b and u prefixes of literals). Programs are tested on CPython 2.7.18";

    private const string HlslDocumentation = "Direct3D shader models and HLSL reference (Microsoft, learn.microsoft.com/windows/win32/direct3dhlsl): shader model 1 is of Direct3D 8 and 8.1 (vertex shaders 1.1, pixel shaders 1.1 to 1.4), 2 and 3 of Direct3D 9, 4.0 of Direct3D 10, 4.1 of Direct3D 10.1, 5.0 of Direct3D 11, 5.1 of Direct3D 12 and 11.3, 6.0 of Direct3D 12. Shaders are compiled with fxc of the Windows SDK (shader models 2 to 5.1, and vertex shaders 1.1), with dxc of the Windows SDK (6.0), and pixel shaders 1.1 to 1.4 with fxc of the DirectX SDK of June 2010 (fxc /LD), the last compiler that has them";

    private const string GlslSpecification = "The OpenGL Shading Language, versions 1.10 to 4.60, and The OpenGL ES Shading Language, versions 1.00 to 3.20 (Khronos, registry.khronos.org/OpenGL): the specification of each version, core profile where the version has profiles, without extensions. Shaders are checked with glslang, the reference compiler of Khronos, compiled for Vulkan with glslc, both of the Vulkan SDK, and compiled for OpenGL and OpenGL ES by the driver of an NVIDIA GeForce RTX 3060";

    private const string MslSpecification = "Metal Shading Language Specification (Apple, developer.apple.com/metal) and MTLLanguageVersion in MTLLibrary.h of the macOS SDK, which names the versions and the first macOS of each. Shaders are compiled with Apple's metal compiler (xcrun metal, Xcode 26.1) for MSL 1.1 to 4.0, and by Metal itself when a program loads them";

    /// <summary>Every standard that has a name, the ones of a language together and its newest first.</summary>
    public static IReadOnlyList<LanguageStandard> All { get; } = new LanguageStandard[]
    {
        new JavaStandard(25, "Java SE 25 and later", new[] { JavaSpecification }),

        new PythonStandard(3, 4, "Python 3, version 3.4 and later", new[] { Python3Documentation }),
        new PythonStandard(2, 7, "Python 2.7", new[] { Python2Documentation }),

        new HlslStandard(6, 9, "HLSL 6.9: shader model 6.9, Direct3D 12, the newest HLSL", new[] { HlslDocumentation }),
        new HlslStandard(6, 8, "HLSL 6.8: shader model 6.8, Direct3D 12", new[] { HlslDocumentation }),
        new HlslStandard(6, 7, "HLSL 6.7: shader model 6.7, Direct3D 12", new[] { HlslDocumentation }),
        new HlslStandard(6, 6, "HLSL 6.6: shader model 6.6, Direct3D 12", new[] { HlslDocumentation }),
        new HlslStandard(6, 5, "HLSL 6.5: shader model 6.5, Direct3D 12", new[] { HlslDocumentation }),
        new HlslStandard(6, 4, "HLSL 6.4: shader model 6.4, Direct3D 12", new[] { HlslDocumentation }),
        new HlslStandard(6, 3, "HLSL 6.3: shader model 6.3, Direct3D 12", new[] { HlslDocumentation }),
        new HlslStandard(6, 2, "HLSL 6.2: shader model 6.2, Direct3D 12", new[] { HlslDocumentation }),
        new HlslStandard(6, 1, "HLSL 6.1: shader model 6.1, Direct3D 12", new[] { HlslDocumentation }),
        new HlslStandard(6, 0, "HLSL 6.0: shader model 6.0, Direct3D 12", new[] { HlslDocumentation }),
        new HlslStandard(5, 1, "HLSL 5.1: shader model 5.1, Direct3D 12 and 11.3", new[] { HlslDocumentation }),
        new HlslStandard(5, 0, "HLSL 5.0: shader model 5.0, Direct3D 11", new[] { HlslDocumentation }),
        new HlslStandard(4, 1, "HLSL 4.1: shader model 4.1, Direct3D 10.1", new[] { HlslDocumentation }),
        new HlslStandard(4, 0, "HLSL 4.0: shader model 4.0, Direct3D 10", new[] { HlslDocumentation }),
        new HlslStandard(3, 0, "HLSL 3.0: shader model 3.0, Direct3D 9.0c: no bitwise operators, no unsigned integers, no constant buffers", new[] { HlslDocumentation }),
        new HlslStandard(2, 0, "HLSL 2.a: shader model 2.0 with the longer programs and the derivatives of vs_2_a and ps_2_a, Direct3D 9.0b", new[] { HlslDocumentation }, "a"),
        new HlslStandard(2, 0, "HLSL 2.b: shader model 2.0 with the longer pixel programs of ps_2_b (the vertex shaders are vs_2_0), Direct3D 9.0b", new[] { HlslDocumentation }, "b"),
        new HlslStandard(2, 0, "HLSL 2.0: shader model 2.0, Direct3D 9", new[] { HlslDocumentation }),
        new HlslStandard(1, 4, "HLSL 1.4: vertex shaders 1.1 and pixel shaders 1.4, Direct3D 8.1", new[] { HlslDocumentation }),
        new HlslStandard(1, 3, "HLSL 1.3: vertex shaders 1.1 and pixel shaders 1.3, Direct3D 8.1", new[] { HlslDocumentation }),
        new HlslStandard(1, 2, "HLSL 1.2: vertex shaders 1.1 and pixel shaders 1.2, Direct3D 8.1", new[] { HlslDocumentation }),
        new HlslStandard(1, 1, "HLSL 1.1: vertex shaders 1.1 and pixel shaders 1.1, Direct3D 8, the oldest HLSL", new[] { HlslDocumentation }),

        new GlslStandard(false, 4, 60, "GLSL 4.60: OpenGL 4.6", new[] { GlslSpecification }),
        new GlslStandard(false, 4, 50, "GLSL 4.50: OpenGL 4.5, and what a shader for Vulkan is written in that names no version", new[] { GlslSpecification }),
        new GlslStandard(false, 4, 40, "GLSL 4.40: OpenGL 4.4", new[] { GlslSpecification }),
        new GlslStandard(false, 4, 30, "GLSL 4.30: OpenGL 4.3", new[] { GlslSpecification }),
        new GlslStandard(false, 4, 20, "GLSL 4.20: OpenGL 4.2, the first GLSL that is compiled for Vulkan", new[] { GlslSpecification }),
        new GlslStandard(false, 4, 10, "GLSL 4.10: OpenGL 4.1", new[] { GlslSpecification }),
        new GlslStandard(false, 4, 0, "GLSL 4.00: OpenGL 4.0", new[] { GlslSpecification }),
        new GlslStandard(false, 3, 30, "GLSL 3.30: OpenGL 3.3, and what a shader for OpenGL is written in that names no version", new[] { GlslSpecification }),
        new GlslStandard(false, 1, 50, "GLSL 1.50: OpenGL 3.2: no numbers for inputs and outputs in the source", new[] { GlslSpecification }),
        new GlslStandard(false, 1, 40, "GLSL 1.40: OpenGL 3.1: the first GLSL with uniform blocks", new[] { GlslSpecification }),
        new GlslStandard(false, 1, 30, "GLSL 1.30: OpenGL 3.0: the first GLSL with unsigned integers, bitwise operators and a switch; no uniform blocks", new[] { GlslSpecification }),
        new GlslStandard(false, 1, 20, "GLSL 1.20: OpenGL 2.1: no unsigned integers, no bitwise operators, no uniform blocks", new[] { GlslSpecification }),
        new GlslStandard(false, 1, 10, "GLSL 1.10: OpenGL 2.0, the oldest GLSL: as GLSL 1.20, and no arrays as values, only square matrices", new[] { GlslSpecification }),
        new GlslStandard(true, 3, 20, "GLSL ES 3.20: OpenGL ES 3.2", new[] { GlslSpecification }),
        new GlslStandard(true, 3, 10, "GLSL ES 3.10: OpenGL ES 3.1, the first GLSL ES that is compiled for Vulkan", new[] { GlslSpecification }),
        new GlslStandard(true, 3, 0, "GLSL ES 3.00: OpenGL ES 3.0 and WebGL 2", new[] { GlslSpecification }),
        new GlslStandard(true, 1, 0, "GLSL ES 1.00: OpenGL ES 2.0 and WebGL 1, the oldest GLSL ES: no unsigned integers, no bitwise operators, no uniform blocks, one color a pixel function writes", new[] { GlslSpecification }),

        new MslStandard(4, 1, "27.0", "MSL 4.1: Metal 4.1, macOS 27, the newest Metal Shading Language", new[] { MslSpecification }),
        new MslStandard(4, 0, "26.0", "MSL 4.0: Metal 4, macOS 26", new[] { MslSpecification }),
        new MslStandard(3, 2, "15.0", "MSL 3.2: Metal 3.2, macOS 15", new[] { MslSpecification }),
        new MslStandard(3, 1, "14.0", "MSL 3.1: Metal 3.1, macOS 14", new[] { MslSpecification }),
        new MslStandard(3, 0, "13.0", "MSL 3.0: Metal 3, macOS 13", new[] { MslSpecification }),
        new MslStandard(2, 4, "12.0", "MSL 2.4: Metal 2.4, macOS 12", new[] { MslSpecification }),
        new MslStandard(2, 3, "11.0", "MSL 2.3: Metal 2.3, macOS 11, and what a shader for Metal is written in that names no version: the first with long and ulong", new[] { MslSpecification }),
        new MslStandard(2, 2, "10.15", "MSL 2.2: Metal 2.2, macOS 10.15", new[] { MslSpecification }),
        new MslStandard(2, 1, "10.14", "MSL 2.1: Metal 2.1, macOS 10.14", new[] { MslSpecification }),
        new MslStandard(2, 0, "10.13", "MSL 2.0: Metal 2, macOS 10.13", new[] { MslSpecification }),
        new MslStandard(1, 2, "10.12", "MSL 1.2: Metal 1.2, macOS 10.12", new[] { MslSpecification }),
        new MslStandard(1, 1, "10.11", "MSL 1.1: Metal 1.1, OS X 10.11, the oldest Metal Shading Language of macOS", new[] { MslSpecification })
    };

    /// <summary>The names of the standards, in the order of <see cref="All"/>.</summary>
    public static IReadOnlyList<string> Names { get; } = All.Select(standard => standard.Name).ToArray();

    /// <summary>The standard with this name, or null. Case does not matter.</summary>
    public static LanguageStandard? Find(string name) => All.FirstOrDefault(standard => string.Equals(standard.Name, name, StringComparison.OrdinalIgnoreCase));

    /// <summary>True when the word is the name of a standard.</summary>
    public static bool IsName(string name) => Find(name) != null;
}

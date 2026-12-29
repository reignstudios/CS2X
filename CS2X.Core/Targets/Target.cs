using CS2X.Core.Platforms;

namespace CS2X.Core.Targets;

/// <summary>
/// What a program is transpiled to: the output. A target belongs to the emitter that produces
/// it, and the emitter describes it here so that CS2X can list the targets, find the one of a
/// compiler and say whether it can produce a program for a platform.
///
/// No option names the target (a decision of the owner; "cs2x --target" is the graphics API of
/// a shader build and nothing else): the compiler does, since a compiler takes one language. "--compiler javac" is a Java program,
/// "--compiler fxc" a shader, and a command line without a compiler, or with a C compiler, is
/// a C program (<see cref="BuildSelection.TargetOf"/>). The name of a target is still what
/// messages, "cs2x targets" and a project file (the property CS2XTarget) call it by.
///
/// Three options say what a program is built for, and each means the same for every target (a
/// decision of the owner):
///
///   --platform   what the program runs on: a system (win-11, macos-26) or a host that stands
///                in for one (wasm-2.0, nacl-37, es6, roku-9.4), and "auto", which is also
///                what no option means: the machine that builds, where the target is for
///                systems (<see cref="DefaultPlatform"/> otherwise).
///   --arch       what the output is made for: a processor (x64; for the targets c and java),
///                "none" where there is none (a platform without one, and every platform of a
///                target whose output no processor runs: python), or the architecture of a
///                target whose output is for something else (<see cref="Architecture"/>: "hlsl").
///   --compiler   the tool that takes the output (<see cref="Compilers"/>), which is also what
///                says which output it is: clang, msvc, gcc, javac, cpython, fxc, dxc, and the
///                name of the language where no tool of another name takes it: js,
///                brightscript. With "--output-type exe-source" the output is written and the tool is
///                not run.
///
/// The version of the language the output is written in (<see cref="Standards"/>) has no
/// option of its own: it is part of the name of the compiler (javac-25, cpython-3.4) or, where
/// one compiler takes several versions, of the architecture (hlsl-5.0), as
/// <see cref="StandardIn"/> says. The name without a version is the version of a program that
/// names none (<see cref="DefaultStandard"/>).
///
/// The version of the tool itself is another thing, and is part of the name of the compiler
/// where a machine has several of one name to choose from (<see cref="CompilersHaveVersions"/>:
/// gcc-14, clang-20, msvc-14.29; <see cref="CompilerVersion"/>). Such a word is the compiler
/// of its name, and says which one of this machine builds.
///
/// A target is not a platform. There are six targets: C, which is the default, JavaScript,
/// Java, Python, BrightScript and HLSL. A target is named after its language, in lower case:
/// "c", "js", "java". No name of a target is the name of a platform, and no compiler is one of
/// two targets, so the command line can say what a word is.
/// </summary>
public sealed class Target
{
    private readonly Func<Platform, bool> _supports;

    public Target(string name, string description, string supportedPlatforms, Func<Platform, bool> supports, Platform? defaultPlatform = null)
    {
        if (name.Length == 0 || name != name.ToLowerInvariant() || name.Contains(' ')) throw new ArgumentException("A target name is lower case, not empty and has no space.", nameof(name));

        Name = name;
        Description = description;
        SupportedPlatforms = supportedPlatforms;
        _supports = supports;
        DefaultPlatform = defaultPlatform;
    }

    /// <summary>
    /// What every target has that is written as source for something a system runs (Java,
    /// Python, HLSL): the systems, as the C target has them, and nothing else.
    /// </summary>
    public const string Systems = "native platforms (an operating system on a CPU)";

    /// <summary>True for the platforms of <see cref="Systems"/>.</summary>
    public static bool IsSystem(Platform platform) => platform is NativePlatform;

    /// <summary>
    /// The platform of a program that names none ("cs2x" without "--platform", and "--platform
    /// auto"), or null when that is the machine CS2X runs on (<see cref="PlatformCatalog.Host"/>),
    /// which it is for every target that is for systems. Only a target whose platforms are no
    /// systems a machine that builds could be has one: BrightScript, whose programs run on a
    /// Roku device.
    /// </summary>
    public Platform? DefaultPlatform { get; }

    /// <summary>
    /// The name of the project of the core library of the target: "CS2X.CoreLib.C". A project is a
    /// program of the target when it references that library, or one whose name goes on with "."
    /// after it (CS2X.CoreLib.C.Micro), which is how the program of a solution is found
    /// (<see cref="Projects.ProjectLoader.ResolveProgram"/>).
    /// </summary>
    public string CoreLibrary { get; init; } = "";

    /// <summary>False for a target whose programs have no Main (HLSL): a program is then a library.</summary>
    public bool StartsAtMain { get; init; } = true;

    /// <summary>
    /// What a run of the target can write ("--output-type"), the first being what it writes
    /// without the option: the four of a program (<see cref="OutputSelection.OfPrograms"/>), or
    /// the two of a shader build (<see cref="OutputSelection.OfShaders"/>).
    /// </summary>
    public IReadOnlyList<OutputType> OutputTypes { get; init; } = OutputSelection.OfPrograms;

    /// <summary>
    /// Why the target does not write an output type of <see cref="OutputTypes"/>, for the
    /// platform of the build (null where it is not known yet), or null when it does: a library
    /// for a platform or a target that has the source of one alone. The message is an error of
    /// the command line and names what is written in its place.
    /// </summary>
    public Func<OutputType, Platform?, string?>? CannotWrite { get; init; }

    /// <summary>
    /// The kinds of library the target has for a platform ("--output-library"), the first being
    /// what a library is without the option. Null, or an empty list, for a target whose library
    /// has one form and no option for it.
    /// </summary>
    public Func<Platform?, IReadOnlyList<LibraryKind>>? LibraryKindsOf { get; init; }

    /// <summary>
    /// What a library of the target is where "--output-library" is refused, as the end of a
    /// sentence: "a library of the target java is its Java source".
    /// </summary>
    public string LibraryKindWords { get; init; } = "a library of the target has one form";

    /// <summary>
    /// The versions of its language a program of the target can be written in
    /// (<see cref="LanguageStandard"/>): Java SE 25 for the target java. Empty for a target
    /// without them (C, JavaScript, BrightScript).
    /// </summary>
    public IReadOnlyList<LanguageStandard> Standards { get; init; } = Array.Empty<LanguageStandard>();

    /// <summary>The standard of a program that names none ("--compiler javac", "--arch hlsl"), or null for a target without standards.</summary>
    public LanguageStandard? DefaultStandard { get; init; }

    /// <summary>
    /// Which option names a standard of this target: the compiler ("--compiler javac-25",
    /// cpython-3.4), where a compiler is of one version, or the architecture ("--arch hlsl-5.0"),
    /// where one compiler takes several. The one place that says so for a target: to move the
    /// versions of a target to the other option is to change this.
    /// </summary>
    public StandardPlace StandardIn { get; init; }

    /// <summary>The word that names a standard of this target on a command line: "javac-25" (with the first compiler of the target, or the one given), "hlsl-5.0".</summary>
    public string WordOf(LanguageStandard standard, string? compiler = null)
    {
        return (StandardIn == StandardPlace.Architecture ? Architecture : compiler ?? Compilers[0]) + "-" + standard.Version;
    }

    /// <summary>The same with its option, for a message: "--compiler javac-25", "--arch hlsl-5.0".</summary>
    public string OptionOf(LanguageStandard standard) => (StandardIn == StandardPlace.Architecture ? "--arch " : "--compiler ") + WordOf(standard);

    /// <summary>
    /// True for a target whose compilers are named with the version of the tool behind their
    /// name ("--compiler gcc-14", "msvc-14.29": <see cref="CompilerVersion"/>), because a
    /// machine can have several of one name: the targets c and hlsl (fxc-10.0.22621, dxc-1.9).
    /// The version says which compiler of this machine builds, and nothing about the output. A
    /// target whose compiler names carry the version of the language
    /// (<see cref="StandardPlace.Compiler"/>) has none of this.
    /// </summary>
    public bool CompilersHaveVersions { get; init; }

    /// <summary>
    /// What "cs2x targets" says about the versions of the compilers of this target, as
    /// sentences, where they are not the C compilers: which number is meant and which compiler
    /// of the machine a version names. Null: the sentences of the C compilers.
    /// </summary>
    public string? CompilerVersionWords { get; init; }

    /// <summary>
    /// What a word of "--compiler" is for this target: the compiler as <see cref="Compilers"/>
    /// has it, and the standard the word names with it (javac-25), or null for the compiler
    /// alone. False for a word that is no compiler of the target. Case does not matter.
    /// </summary>
    public bool TakesCompiler(string word, out string compiler, out LanguageStandard? standard)
    {
        return TakesCompiler(word, out compiler, out standard, out _);
    }

    /// <summary>
    /// The same, with the version of the tool the word names behind the compiler (gcc-14: gcc
    /// and 14), or null for a word without one. This is the one place that takes such a word
    /// apart: the name is one of <see cref="Compilers"/>, then "-", then a version
    /// (<see cref="CompilerVersion.Parse"/>), and anything else is no compiler of the target
    /// (gcc-14x, gcc-, x86_64-linux-gnu-gcc-14).
    /// </summary>
    public bool TakesCompiler(string word, out string compiler, out LanguageStandard? standard, out CompilerVersion? version)
    {
        standard = null;
        version = null;
        foreach (string each in Compilers)
        {
            compiler = each;
            if (string.Equals(each, word, StringComparison.OrdinalIgnoreCase)) return true;
            if (CompilersHaveVersions && word.Length > each.Length + 1 && word[each.Length] == '-' && word.StartsWith(each, StringComparison.OrdinalIgnoreCase))
            {
                version = CompilerVersion.Parse(word.Substring(each.Length + 1));
                if (version != null) return true;
            }
            if (StandardIn != StandardPlace.Compiler) continue;
            foreach (LanguageStandard candidate in Standards)
            {
                if (!string.Equals(WordOf(candidate, each), word, StringComparison.OrdinalIgnoreCase)) continue;
                standard = candidate;
                return true;
            }
        }
        compiler = "";
        return false;
    }

    /// <summary>True for a word that begins as a compiler of this target does and goes on with "-": a version or a variant the target does not have (javac-17, js-ie6).</summary>
    public bool IsOfCompiler(string word) => Compilers.Any(each => word.StartsWith(each + "-", StringComparison.OrdinalIgnoreCase));

    /// <summary>What a word of "--arch" is for this target, where it has an architecture of its own: true for the architecture (hlsl) and for a standard named with it (hlsl-5.0).</summary>
    public bool TakesArchitecture(string word, out LanguageStandard? standard)
    {
        standard = null;
        if (Architecture == null) return false;
        if (string.Equals(Architecture, word, StringComparison.OrdinalIgnoreCase)) return true;
        if (StandardIn != StandardPlace.Architecture) return false;
        standard = Standards.FirstOrDefault(each => string.Equals(WordOf(each), word, StringComparison.OrdinalIgnoreCase));
        return standard != null;
    }

    /// <summary>
    /// The words that were platforms of this target once and are something else now, each with
    /// what it is given as today, for the message that refuses it ("es-2015": "--platform es6").
    /// The standards of the target are such words without being listed: java-25 was a platform.
    /// </summary>
    public IReadOnlyDictionary<string, string> FormerPlatforms { get; init; } = new Dictionary<string, string>();

    /// <summary>What a word that was a platform of this target is given as today, or null.</summary>
    public string? FormerPlatform(string word)
    {
        foreach (KeyValuePair<string, string> former in FormerPlatforms)
        {
            if (string.Equals(former.Key, word, StringComparison.OrdinalIgnoreCase)) return former.Value;
        }
        LanguageStandard? standard = Standards.FirstOrDefault(each => string.Equals(each.Name, word, StringComparison.OrdinalIgnoreCase));
        return standard == null ? null : OptionOf(standard);
    }

    /// <summary>
    /// What "cs2x --arch" is for this target on every platform, where that is not the processor
    /// of the platform: "none" for a target whose output no processor runs (python: a Python
    /// does), and a word of its own where the output is made for something else: "hlsl" for the
    /// target hlsl, whose shaders graphics hardware runs. Null for every target whose "--arch"
    /// is the processor of its platform, or none where the platform has no processor: c, and
    /// java, which takes the processors of a system as C does (a decision of the owner).
    /// </summary>
    public string? Architecture { get; init; }

    /// <summary>What <see cref="Architecture"/> is, for a message: "a shader is made for graphics hardware that runs HLSL, not for a processor". Empty without one.</summary>
    public string ArchitectureWords { get; init; } = "";

    /// <summary>
    /// The names "cs2x --compiler" takes for this target, besides "auto": the tools that take
    /// its output. For the C target the compilers of a native platform; a hosted platform of C
    /// has one compiler of its own, which is "auto".
    /// </summary>
    public IReadOnlyList<string> Compilers { get; init; } = Array.Empty<string>();

    /// <summary>What the compiler of this target is, for a message: "a Java program is compiled by the Java compiler of a JDK".</summary>
    public string CompilerWords { get; init; } = "";

    /// <summary>
    /// How a command line asks for this target, for a message: "--compiler javac", "--compiler fxc
    /// or dxc". The C target, which is also what a command line without a compiler gets, says so
    /// itself.
    /// </summary>
    public string NamedBy
    {
        get => _namedBy ?? "--compiler " + string.Join(" or ", Compilers);
        init => _namedBy = value;
    }

    private readonly string? _namedBy;

    /// <summary>
    /// The graphics APIs a shader of this target is compiled for, which "cs2x --target" names,
    /// each in one of its versions ("--target d3d-9", "--target opengl-3.3"): a table, oldest
    /// first within an API, the ones that are built today and the ones that are only known by
    /// name (<see cref="GraphicsApi.Supported"/>). Each row says which versions of the language
    /// that version of the API takes (<see cref="GraphicsApi.Standards"/>). Empty for a target
    /// whose output is no shader: "--target" is an error with it. Another API or another
    /// version is another row.
    /// </summary>
    public IReadOnlyList<GraphicsApi> GraphicsApis { get; init; } = Array.Empty<GraphicsApi>();

    /// <summary>
    /// What the target writes only when the command line names it ("--target-extension
    /// gles-while-loop"), each off without its name. None for a target that has no such thing.
    /// </summary>
    public IReadOnlyList<TargetExtension> Extensions { get; init; } = Array.Empty<TargetExtension>();

    /// <summary>
    /// What to say about a word of "--arch" that begins as the architecture of this target and
    /// is none of its versions, where the target knows what was meant ("glsl-3.00": that is a
    /// version of GLSL ES, glsl-es-3.00); null where it does not. Without the function nothing
    /// is added to the message.
    /// </summary>
    public Func<string, string?>? ArchitectureHint { get; init; }

    /// <summary>
    /// The graphics API of a command line without "--target", with the default compiler and the
    /// default version of the language: the oldest one that takes that version
    /// (<see cref="DefaultGraphicsApiOf(string?, LanguageStandard?)"/>). Null for a target without any.
    /// </summary>
    public GraphicsApi? DefaultGraphicsApi => DefaultGraphicsApiOf(null, null);

    /// <summary>
    /// The compilers this target takes besides <see cref="Compilers"/>, each for one of its
    /// platforms alone (c: emcc for wasm-2.0), so that a word of "--compiler" that is none of
    /// either is known to be no compiler at all (<see cref="BuildSelection.UnknownCompiler"/>).
    /// </summary>
    public IReadOnlyList<string> PlatformCompilers { get; init; } = Array.Empty<string>();

    /// <summary>
    /// What to say about a word of "--compiler" that is no compiler of any target, where this
    /// target knows what was meant ("riscv64-linux-gnu-gcc": a GCC of another name, which a variable names);
    /// null where it does not. Without the function nothing is added to the message.
    /// </summary>
    public Func<string, string?>? CompilerHint { get; init; }

    /// <summary>
    /// The graphics APIs of each compiler, by their names without a version
    /// (<see cref="GraphicsApi.Family"/>), for a target each of whose compilers compiles for
    /// some APIs alone (glsl: the driver for opengl and gles, glslc for vulkan). A command line
    /// without "--target" then has an API of its compiler, and one that names another is
    /// refused. Empty for a target whose compilers are not tied to an API here (hlsl, whose
    /// toolchain says which compiler compiles what).
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> CompilerGraphicsApis { get; init; } = new Dictionary<string, IReadOnlyList<string>>(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// The standard of a command line that names none, for a compiler that has another one
    /// than the target (glsl: glslc has glsl-4.50, where the target has glsl-3.30).
    /// </summary>
    public IReadOnlyDictionary<string, LanguageStandard> CompilerDefaultStandards { get; init; } = new Dictionary<string, LanguageStandard>(StringComparer.OrdinalIgnoreCase);

    /// <summary>The standard of a command line that names none: the one of its compiler where that has one of its own, or the one of the target.</summary>
    public LanguageStandard? DefaultStandardOf(string? compiler)
    {
        return compiler != null && CompilerDefaultStandards.TryGetValue(compiler, out LanguageStandard? own) ? own : DefaultStandard;
    }

    /// <summary>The graphics APIs a compiler compiles for, in the order of the table: all that are built, or those of its APIs where the compiler is tied to some.</summary>
    public IEnumerable<GraphicsApi> GraphicsApisOf(string? compiler)
    {
        IReadOnlyList<string>? families = compiler != null && CompilerGraphicsApis.TryGetValue(compiler, out IReadOnlyList<string>? own) ? own : null;
        return GraphicsApis.Where(api => api.Supported && (families == null || families.Contains(api.Family)));
    }

    /// <summary>
    /// The graphics API a command line with this compiler and this version of the language has
    /// without "--target": the first one of the table, among those of the compiler, that takes
    /// the version, which is the oldest version of the API that runs the shader, but for an
    /// API a command line has to name (<see cref="GraphicsApi.OnlyWhenNamed"/>). Without a
    /// version it is the one of the compiler. Where no API of the compiler takes the version,
    /// the first API of the compiler: what the version lacks for it is for the target to say.
    /// </summary>
    public GraphicsApi? DefaultGraphicsApiOf(string? compiler, LanguageStandard? standard = null)
    {
        standard ??= DefaultStandardOf(compiler);
        GraphicsApi[] unnamed = GraphicsApisOf(compiler).Where(api => !api.OnlyWhenNamed).ToArray();
        return unnamed.FirstOrDefault(api => standard != null && api.Takes(standard)) ?? unnamed.FirstOrDefault();
    }

    /// <summary>
    /// The version of the language a command line has that names a graphics API and no
    /// version: the one its compiler has of its own where the API takes it (glslc: GLSL 4.50),
    /// and otherwise the one of the API (<see cref="GraphicsApi.DefaultStandard"/>:
    /// "--target d3d-9" is HLSL 3.0, "--target opengl-2.1" is GLSL 1.20), which may be another
    /// for a compiler that does not compile that one (Direct3D 12 with fxc: HLSL 5.0).
    /// </summary>
    public LanguageStandard? StandardOf(GraphicsApi api, string? compiler)
    {
        if (compiler != null && CompilerDefaultStandards.TryGetValue(compiler, out LanguageStandard? own) && api.Takes(own)) return own;
        string? name = compiler != null && api.CompilerDefaultStandards.TryGetValue(compiler, out string? ofCompiler) ? ofCompiler
            : api.DefaultStandard ?? (api.Standards.Count > 0 ? api.Standards[api.Standards.Count - 1] : null);
        return Standards.FirstOrDefault(standard => standard.Name == name) ?? DefaultStandardOf(compiler);
    }

    /// <summary>The name of the target, as messages and "cs2x targets" have it and a project file tests it (CS2XTarget): "c".</summary>
    public string Name { get; }

    /// <summary>One line for people: what is written, and what becomes of it.</summary>
    public string Description { get; }

    /// <summary>The platforms it supports, in words: "native platforms".</summary>
    public string SupportedPlatforms { get; }

    public bool Supports(Platform platform) => _supports(platform);

    /// <summary>Why this target cannot produce a program for the platform, in a form fit for the user, or null when it can.</summary>
    public string? CannotBuildFor(Platform platform)
    {
        return Supports(platform)
            ? null
            : $"Target '{Name}' does not support platform '{(Architecture == null ? platform.FullName : platform.Name)}', which is a {platform.KindName}. It supports {SupportedPlatforms} only.";
    }

    /// <summary>The target with this name among those given, or null. Case does not matter.</summary>
    public static Target? Find(IEnumerable<Target> targets, string name)
    {
        foreach (Target target in targets)
        {
            if (string.Equals(target.Name, name, StringComparison.OrdinalIgnoreCase)) return target;
        }
        return null;
    }

    public override string ToString() => Name;
}

/// <summary>Which option of a command line names the standard of a target (<see cref="Target.StandardIn"/>).</summary>
public enum StandardPlace
{
    /// <summary>The target has no standards, or one that is never named.</summary>
    None,

    /// <summary>The compiler: "--compiler javac-25".</summary>
    Compiler,

    /// <summary>The architecture: "--arch hlsl-5.0".</summary>
    Architecture
}

/// <summary>
/// What a command line asked a program to be built for, made of the words of "--platform",
/// "--arch" and "--compiler": the one place that reads them, for every target, so that
/// each means the same whatever the target is. A word that does not fit is refused with a
/// message for the user (without the "cs2x: " in front of it).
/// </summary>
public sealed class BuildSelection
{
    /// <summary>What "cs2x --arch" takes for a platform without a processor.</summary>
    public const string NoArchitectureName = "none";

    private BuildSelection(Platform platform, LanguageStandard? standard, string? compiler)
    {
        Platform = platform;
        Standard = standard;
        Compiler = compiler;
    }

    /// <summary>The platform: the one that was named, or the one a program gets that names none.</summary>
    public Platform Platform { get; }

    /// <summary>The standard: the one the compiler or the architecture named, or the one of the target. Null for a target without standards.</summary>
    public LanguageStandard? Standard { get; }

    /// <summary>The compiler as the target names it ("javac", also for "javac-25"; "gcc", also for "gcc-14"), "auto", or null when the command line named none.</summary>
    public string? Compiler { get; }

    /// <summary>The version of the tool the word of the compiler named behind its name (gcc-14), or null.</summary>
    public CompilerVersion? CompilerVersion { get; private init; }

    private static string Names(IEnumerable<CpuArchitecture> processors) => string.Join(", ", processors.Select(PlatformCatalog.ArchitectureName));

    private static bool IsNone(string? word) => string.Equals(word, NoArchitectureName, StringComparison.OrdinalIgnoreCase);

    /// <summary>The words "cs2x --arch" takes, for a message: the processors, none, and the architectures of targets that have one.</summary>
    public static string ArchitectureWords(IEnumerable<Target> targets)
    {
        string[] without = targets.Where(target => IsNone(target.Architecture)).Select(target => target.Name).ToArray();
        string none = without.Length == 0 ? "" : $", and so has every platform of the target{(without.Length == 1 ? "" : "s")} {string.Join(", ", without)}";
        string own = string.Join("", targets.Where(target => target.Architecture != null && !IsNone(target.Architecture)).Select(target =>
            $" The target {target.Name} has {target.Architecture}{(target.StandardIn == StandardPlace.Architecture ? $", or one version of it ({string.Join(", ", target.Standards.Select(standard => target.WordOf(standard)))})" : "")}."));
        return $"The processors are: {Names(PlatformCatalog.Architectures)}. A platform without a processor has {NoArchitectureName}{none}.{own}";
    }

    /// <summary>True for a word "cs2x --arch" takes for some platform or target: a processor, none, or the architecture of a target (hlsl, hlsl-5.0, and hlsl-7.0, which its target then refuses).</summary>
    public static bool IsArchitectureWord(IEnumerable<Target> targets, string word)
    {
        return IsNone(word) || PlatformCatalog.FindArchitecture(word) != null || ArchitectureOwner(targets, word) != null;
    }

    /// <summary>The target whose architecture a word is or begins as ("hlsl", "hlsl-5.0", "hlsl-7.0"), or null.</summary>
    private static Target? ArchitectureOwner(IEnumerable<Target> targets, string word)
    {
        return targets.FirstOrDefault(each => each.Architecture != null && !IsNone(each.Architecture)
            && (string.Equals(each.Architecture, word, StringComparison.OrdinalIgnoreCase) || word.StartsWith(each.Architecture + "-", StringComparison.OrdinalIgnoreCase)));
    }

    /// <summary>What the architecture of a target with one of its own is, for a message: "--arch none", "--arch hlsl (which is hlsl-5.0), or one version of it: hlsl-6.0, ...".</summary>
    private static string OwnArchitecture(Target target)
    {
        if (target.StandardIn != StandardPlace.Architecture) return $"--arch {target.Architecture}, which is also what it has without the option";
        string others = string.Join("", target.CompilerDefaultStandards.Select(each => $" ({target.WordOf(each.Value)} with --compiler {each.Key})"));
        return $"--arch {target.Architecture}, which is also what it has without the option and is {target.WordOf(target.DefaultStandard!)}{others}, or one version of it: {string.Join(", ", target.Standards.Select(standard => target.WordOf(standard)))}";
    }

    /// <summary>
    /// The platform of a command line. <paramref name="platformName"/> is a name of the catalog,
    /// or null for "auto" and for no option; <paramref name="architecture"/> is the word of
    /// "--arch", or null for none. <paramref name="standard"/> is the standard the architecture
    /// names (hlsl-5.0), or null.
    /// </summary>
    public static Platform? ResolvePlatform(Target target, IReadOnlyList<Target> targets, string? platformName, string? architecture, out LanguageStandard? standard, out string? error)
    {
        error = null;
        standard = null;
        string platformNames = string.Join(", ", PlatformCatalog.Names);

        // What the word of --arch is: nothing, none, the architecture of a target, or a processor.
        bool none = IsNone(architecture);
        Target? ownerOfWord = architecture == null || none ? null : ArchitectureOwner(targets, architecture);
        CpuArchitecture? processor = architecture == null || none || ownerOfWord != null ? null : PlatformCatalog.FindArchitecture(architecture);
        if (architecture != null && !none && ownerOfWord == null && processor == null)
        {
            error = $"unknown processor '{architecture}' (--arch). {ArchitectureWords(targets)}";
            return null;
        }
        if (ownerOfWord != null && !ReferenceEquals(ownerOfWord, target))
        {
            error = $"option '--arch {architecture}' is for the target {ownerOfWord.Name} ({ownerOfWord.NamedBy}), not for the target '{target.Name}'. {ArchitectureWords(targets)}";
            return null;
        }

        // A target whose output no processor runs: its architecture is its own, on every platform.
        if (target.Architecture != null)
        {
            bool fits = architecture == null || (IsNone(target.Architecture) ? none : target.TakesArchitecture(architecture, out standard));
            if (!fits)
            {
                string hint = ownerOfWord != null && target.ArchitectureHint?.Invoke(architecture!) is string said ? said + " " : "";
                error = ownerOfWord != null
                    ? $"unknown architecture '{architecture}' (--arch) of the target {target.Name}. {hint}Its architecture is {OwnArchitecture(target)}."
                    : $"option '--arch {architecture}' is not for the target '{target.Name}': {target.ArchitectureWords}. Its architecture is {OwnArchitecture(target)}.";
                return null;
            }
            if (platformName == null)
            {
                if (target.DefaultPlatform != null) return target.DefaultPlatform;
                return PlatformCatalog.Auto(null, out NativePlatform here) ?? here;
            }
            IReadOnlyList<Platform> profiles = PlatformCatalog.Profiles(platformName);
            return profiles.FirstOrDefault(profile => PlatformCatalog.ArchitectureOf(profile) == PlatformCatalog.HostArchitecture) ?? profiles[0];
        }

        if (platformName != null)
        {
            IReadOnlyList<CpuArchitecture> processors = PlatformCatalog.ArchitecturesOf(platformName);
            if (processors.Count == 0)
            {
                if (processor != null)
                {
                    error = $"option '--arch {architecture}' is not for platform '{platformName}': its programs are for no processor, and are the same on every machine. Leave the option out, or give --arch {NoArchitectureName}.";
                    return null;
                }
                return PlatformCatalog.Find(platformName);
            }
            if (none)
            {
                error = $"option '--arch {NoArchitectureName}' is not for platform '{platformName}': its programs are for a processor. It is for {Names(processors)}; without the option it is the processor of this machine.";
                return null;
            }
            Platform? found = PlatformCatalog.Find(platformName, processor);
            if (found == null)
            {
                error = processor != null
                    ? $"platform '{platformName}' is not for {PlatformCatalog.ArchitectureName(processor.Value)} (--arch). It is for {Names(processors)}."
                    : $"platform '{platformName}' is not for {PlatformCatalog.ArchitectureName(PlatformCatalog.HostArchitecture)}, the processor of this machine. It is for {Names(processors)}: name one with --arch.";
            }
            return found;
        }

        // No name, and "auto": the platform the target has for that, or this machine.
        if (target.DefaultPlatform != null)
        {
            if (processor != null)
            {
                error = $"option '--arch {architecture}' is not for platform '{target.DefaultPlatform.Name}', which a program of the target {target.Name} is for without --platform: its programs are for no processor, and are the same on every machine. Leave the option out, or give --arch {NoArchitectureName}.";
                return null;
            }
            return target.DefaultPlatform;
        }
        if (none)
        {
            bool hasOneWithout = PlatformCatalog.All.Any(each => target.Supports(each) && PlatformCatalog.ArchitectureOf(each) == null);
            error = $"option '--arch {NoArchitectureName}' is not for the platform of this machine (--platform {PlatformCatalog.AutoName}), whose programs are for a processor. {(hasOneWithout ? "Name a platform without one with --platform, or leave the option out." : "Leave the option out.")}";
            return null;
        }
        Platform? auto = PlatformCatalog.Auto(processor, out NativePlatform machine);
        if (auto == null)
        {
            error = $"the platform cannot be told from this machine (--platform {PlatformCatalog.AutoName}): no platform is {PlatformCatalog.MachineWords(machine)}. " +
                $"Name the platform with --platform{(processor == null ? " and its processor with --arch" : "")}. The platforms are: {platformNames}. Run 'cs2x platforms' for what each one is.";
        }
        return auto;
    }

    /// <summary>Whether a command line names its platform: no option and "--platform auto" do not, and are this machine.</summary>
    public static bool NamesPlatform(string? platformName)
    {
        return platformName != null && !string.Equals(platformName, PlatformCatalog.AutoName, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Why a shader build is not for the platform its command line names: the system of the
    /// platform does not have the graphics API ("--platform linux-standard-6 --target d3d-11"),
    /// with the graphics APIs of the compiler that the platform has. Null where it has it.
    /// Options that do not go together are an error (a decision of the owner), also where the
    /// API is the one the build has without "--target". Only a platform that is named is held
    /// to this (<see cref="NamesPlatform"/>): a build without "--platform" is on this machine
    /// and for no system in particular, since the compilers of shaders build for the graphics
    /// hardware and not for the machine they run on (dxc on Linux builds for Direct3D 12).
    /// </summary>
    public static string? ApiNotOnPlatform(Target target, GraphicsApi api, bool apiNamed, string? compiler, Platform platform)
    {
        if (!target.Supports(platform) || api.IsOn(platform)) return null;
        bool tied = compiler != null && target.CompilerGraphicsApis.ContainsKey(compiler);
        string[] has = target.GraphicsApisOf(compiler).Where(each => each.IsOn(platform)).Select(each => each.Name).ToArray();
        string builder = tied ? $"--compiler {compiler}" : $"the target {target.Name}";
        string what = apiNamed
            ? $"option '{GraphicsApiOption} {api.Name}' is not for the platform '{platform.Name}'"
            : $"the graphics API '{api.Name}', which the build has without {GraphicsApiOption}, is not for the platform '{platform.Name}'";
        return $"{what} ({platform.SystemDescription}): {api.Description} is for {api.SystemsDescription}. " +
            (has.Length > 0
                ? $"For {platform.Name}, {builder} builds: {string.Join(", ", has)}. "
                : $"No graphics API of {builder} is for {platform.Name}. ") +
            "Without --platform a shader build is held to no system.";
    }

    /// <summary>What a word given to "--platform" is when it is no platform, for the message that refuses it.</summary>
    public static string NotAPlatform(IReadOnlyList<Target> targets, string word)
    {
        string platformNames = string.Join(", ", PlatformCatalog.Names);
        if (Target.Find(targets, word) is Target named)
        {
            return $"'{word}' is a target, not a platform. The compiler names the target: {named.NamedBy}. --platform names what the program runs on; the platforms are: {platformNames}.";
        }
        foreach (Target each in targets)
        {
            if (each.FormerPlatform(word) is string now)
            {
                return $"'{word}' is not a platform: for the target {each.Name} it is given as {now}. --platform names what the program runs on, a system or a host; the platforms are: {platformNames}.";
            }
        }
        return $"unknown platform '{word}'. The platforms are: {platformNames}. Run 'cs2x platforms' for what each one is.";
    }

    /// <summary>
    /// The target of a command line, which its compiler names: the target that has a compiler
    /// of that name (javac, javac-25), then the one a compiler of which the word begins as
    /// (javac-17, which that target refuses), and the first target (C) for no compiler, for
    /// "auto" and for every other name: a C compiler, with the version of the tool or without
    /// (gcc, gcc-14), or a word that is no compiler at all, which <see cref="UnknownCompiler"/> says.
    /// </summary>
    public static Target TargetOf(IReadOnlyList<Target> targets, string? compilerName)
    {
        if (compilerName == null) return targets[0];
        return targets.FirstOrDefault(target => target.TakesCompiler(compilerName, out _, out _))
            ?? targets.Skip(1).FirstOrDefault(target => target.IsOfCompiler(compilerName))
            ?? targets[0];
    }

    /// <summary>
    /// What to say about a word of "--compiler" that no target takes, or null for a word that
    /// is a compiler: one of a target, with its version or without (javac, javac-25; gcc,
    /// gcc-14), one a target has for one platform (emcc), "auto", or no word at all. A word that begins as a
    /// compiler with a version (javac-17) is left to its target, which says which versions it
    /// has. The name of a target is answered with the compiler that names the target.
    /// </summary>
    public static string? UnknownCompiler(IReadOnlyList<Target> targets, string? word)
    {
        if (word == null || string.Equals(word, "auto", StringComparison.OrdinalIgnoreCase)) return null;
        if (targets.Any(target => target.TakesCompiler(word, out _, out _) || target.PlatformCompilers.Contains(word, StringComparer.OrdinalIgnoreCase))) return null;
        if (targets.Skip(1).Any(target => target.IsOfCompiler(word))) return null;

        // The name of a target: the compiler that names the target is what was meant.
        if (Target.Find(targets, word) is Target named) return $"'{word}' is a target, not a compiler. The compiler names the target: {named.NamedBy}.";
        string known = string.Join("; ", targets.Select(target =>
            $"{CompilerNames(target)}{(target.PlatformCompilers.Count > 0 ? $", and for one platform each {string.Join(", ", target.PlatformCompilers)}" : "")} (the target {target.Name})"));
        string hint = targets.Select(target => target.CompilerHint?.Invoke(word)).FirstOrDefault(said => said != null) is string said ? said + " " : "";
        return $"unknown compiler '{word}' (--compiler). {hint}The compilers are: {known}; and auto, the compiler found for the platform. Run 'cs2x targets' for what each target is.";
    }

    /// <summary>The name of the option that names the graphics API of a shader build.</summary>
    public const string GraphicsApiOption = "--target";

    /// <summary>The name of the option that turns extensions of the target on.</summary>
    public const string ExtensionOption = "--target-extension";

    /// <summary>
    /// The extensions a command line names ("--target-extension gles-dynamic-loop,gles-while-loop",
    /// and the option any number of times), each once and in the order of the target. Null with
    /// an <paramref name="error"/> for a name that is none, for one of another target, for a
    /// target that has no extensions, and for one that is for another version of the language
    /// than the build has (<paramref name="standard"/>): an extension that could change nothing
    /// is not taken and dropped, the command line is refused.
    /// </summary>
    public static IReadOnlyList<TargetExtension>? ResolveExtensions(Target target, IReadOnlyList<Target> targets, IReadOnlyList<string> words, LanguageStandard? standard, GraphicsApi? api, out string? error)
    {
        error = null;
        var named = new List<TargetExtension>();
        foreach (string word in words)
        {
            foreach (string part in word.Split(','))
            {
                string name = part.Trim();
                TargetExtension? extension = target.Extensions.FirstOrDefault(each => string.Equals(each.Name, name, StringComparison.OrdinalIgnoreCase));
                if (extension == null)
                {
                    error = UnknownExtension(target, targets, name);
                    return null;
                }
                if (WrongExtension(target, extension, standard, api) is string wrong)
                {
                    error = wrong;
                    return null;
                }
                if (!named.Contains(extension)) named.Add(extension);
            }
        }
        return target.Extensions.Where(named.Contains).ToArray();
    }

    private static string UnknownExtension(Target target, IReadOnlyList<Target> targets, string name)
    {
        string all = "The targets with extensions are: " + string.Join("; ", targets.Where(each => each.Extensions.Count > 0).Select(each => $"{each.Name} ({each.NamedBy}) with {string.Join(", ", each.Extensions.Select(its => its.Name))}")) + ".";
        string form = $"It is {ExtensionOption} <name>[,<name>...].";
        if (target.Extensions.Count == 0)
        {
            return $"option '{ExtensionOption}{(name.Length > 0 ? " " + name : "")}' is not for the target '{target.Name}', which has no extensions. {all}";
        }
        string known = $"The extensions of the target {target.Name} are: {string.Join(", ", target.Extensions.Select(each => each.Name))}.";
        if (name.Length == 0) return $"option '{ExtensionOption}' has a name that is empty. {form} {known}";
        Target? other = targets.FirstOrDefault(each => !ReferenceEquals(each, target) && each.Extensions.Any(its => string.Equals(its.Name, name, StringComparison.OrdinalIgnoreCase)));
        if (other != null) return $"extension '{name.ToLowerInvariant()}' ({ExtensionOption}) is one of the target {other.Name} ({other.NamedBy}), not of the target {target.Name}. {known}";
        return $"unknown extension '{name}' ({ExtensionOption}). {form} {known}";
    }

    /// <summary>
    /// Why an extension cannot be named in a build for a version of the language, or null where
    /// it can: an extension is for the versions that leave something off (<see cref="TargetExtension.Standards"/>),
    /// and every other version has that always or never. The same for the graphics API of the
    /// build (<see cref="TargetExtension.Apis"/>): a feature of one API is none of another.
    /// </summary>
    public static string? WrongExtension(Target target, TargetExtension extension, LanguageStandard? standard, GraphicsApi? api = null)
    {
        string allows = $"It allows {extension.Description}{(extension.Elsewhere != null ? ": " + extension.Elsewhere : "")}.";
        if (api != null && extension.Apis.Count > 0 && !extension.Apis.Contains(api.Family, StringComparer.OrdinalIgnoreCase))
        {
            string[] families = extension.Apis.Select(family => target.GraphicsApis.FirstOrDefault(each => string.Equals(each.Family, family, StringComparison.OrdinalIgnoreCase)) is GraphicsApi found && found.FamilyDescription.Length > 0 ? found.FamilyDescription : family).ToArray();
            return $"extension '{extension.Name}' ({ExtensionOption}) is for {Words(families)} alone, and the build is for {api.Name} ({api.Description}). {allows}";
        }
        if (standard == null || extension.Standards.Count == 0 || extension.Standards.Contains(standard.Name)) return null;
        string[] its = extension.Standards.Select(name => target.Standards.FirstOrDefault(each => each.Name == name) is LanguageStandard found ? target.WordOf(found) : name).ToArray();
        return $"extension '{extension.Name}' ({ExtensionOption}) is for {extension.StandardsText ?? Words(its)} alone, and the build is for {target.WordOf(standard)}. {allows}";
    }

    /// <summary>
    /// The graphics API of a command line and the version of the language that goes with it:
    /// what "--target" names for a target whose output is shaders ("--target d3d-9"), always
    /// with its version, and without the option the oldest API of the compiler that takes the
    /// version of the language. The version of the language is the one "--arch" names
    /// (<paramref name="given"/>), and without it the one that follows from the API
    /// (<see cref="Target.StandardOf"/>). Null with an <paramref name="error"/> for a word that
    /// is none, for an API without its version, for an API that is not built yet, for a
    /// version of the language the API does not take, and for the option with any other
    /// target: it named the output once, which the compiler does now, so the name of a target
    /// there is refused with the compiler that stands in its place. Null without an error for a
    /// target without graphics APIs and no option.
    /// </summary>
    public static GraphicsApi? ResolveGraphicsApi(Target target, IReadOnlyList<Target> targets, string? word, string? compiler, LanguageStandard? given, out LanguageStandard? standard, out string? error)
    {
        return Resolve(target, targets, word, compiler, given, out standard, out error);
    }

    /// <summary>The same for a command line that names no version of the language.</summary>
    public static GraphicsApi? ResolveGraphicsApi(Target target, IReadOnlyList<Target> targets, string? word, string? compiler, out string? error)
    {
        return Resolve(target, targets, word, compiler, null, out _, out error);
    }

    /// <summary>The same for a command line that names no compiler and no version of the language.</summary>
    public static GraphicsApi? ResolveGraphicsApi(Target target, IReadOnlyList<Target> targets, string? word, out string? error)
    {
        return Resolve(target, targets, word, null, null, out _, out error);
    }

    private static GraphicsApi? Resolve(Target target, IReadOnlyList<Target> targets, string? word, string? compiler, LanguageStandard? given, out LanguageStandard? standard, out string? error)
    {
        error = null;
        standard = given;
        if (word == null)
        {
            if (target.GraphicsApis.Count == 0) return null;
            standard ??= target.DefaultStandardOf(compiler);
            return target.DefaultGraphicsApiOf(compiler, standard);
        }

        string shaders = string.Join("; ", targets.Where(each => each.GraphicsApis.Count > 0).Select(each => $"{each.NamedBy}: {GraphicsApiNames(each)}"));
        // The name of a target: what the option took once, whatever the target of this command line is. A word that is
        // also a graphics API (metal is the target and the API) is the API here, which this option is for.
        bool isApi = targets.Any(each => each.GraphicsApis.Any(its => string.Equals(its.Family, word, StringComparison.OrdinalIgnoreCase) || string.Equals(its.Name, word, StringComparison.OrdinalIgnoreCase)));
        if (!isApi && Target.Find(targets, word) is Target named)
        {
            error = $"option '{GraphicsApiOption} {named.Name}' does not name the output: the compiler does. In place of {GraphicsApiOption} {named.Name}: {named.NamedBy}. " +
                $"{GraphicsApiOption} is for a shader build alone, where it names the graphics API the shaders are compiled for, with its version ({shaders}).";
            return null;
        }
        if (target.GraphicsApis.Count == 0)
        {
            error = $"option '{GraphicsApiOption} {word}' is not for the target '{target.Name}': it is for a shader build alone, where it names the graphics API the shaders are compiled for, with its version ({shaders}). " +
                "The output is named by the compiler; run 'cs2x targets'.";
            return null;
        }
        GraphicsApi? api = target.GraphicsApis.FirstOrDefault(each => string.Equals(each.Name, word, StringComparison.OrdinalIgnoreCase));
        string known = $"The graphics APIs of the target {target.Name} are: {GraphicsApiNames(target)}.";
        if (api == null)
        {
            // An API without its version: the versions it has are what the command line needs.
            GraphicsApi[] versions = target.GraphicsApis.Where(each => each.Supported && string.Equals(each.Family, word, StringComparison.OrdinalIgnoreCase)).ToArray();
            if (versions.Length > 0)
            {
                error = $"graphics API '{versions[0].Family}' ({GraphicsApiOption}) has no version: {GraphicsApiOption} names {versions[0].FamilyDescription} in one of its versions, which says what the shaders may be written in. " +
                    $"The versions are: {string.Join(", ", versions.Select(each => each.Name))}.";
                return null;
            }
            // An API of another shader target, with or without its version: the compilers of that target are what the command line needs.
            // Vulkan is the API of two targets, and both are named.
            Target[] others = targets.Where(each => !ReferenceEquals(each, target)
                && each.GraphicsApis.Any(its => its.Supported && (string.Equals(its.Name, word, StringComparison.OrdinalIgnoreCase) || string.Equals(its.Family, word, StringComparison.OrdinalIgnoreCase)))).ToArray();
            if (others.Length > 0)
            {
                GraphicsApi its = others[0].GraphicsApis.First(each => each.Supported && (string.Equals(each.Name, word, StringComparison.OrdinalIgnoreCase) || string.Equals(each.Family, word, StringComparison.OrdinalIgnoreCase)));
                bool whole = string.Equals(its.Name, word, StringComparison.OrdinalIgnoreCase);
                string compiledFor = others.Length == 1
                    ? $"the target {others[0].Name} is ({others[0].NamedBy})"
                    : $"the targets {string.Join(" and ", others.Select(each => $"{each.Name} ({each.NamedBy})"))} are";
                error = $"graphics API '{(whole ? its.Name : its.Family)}' ({GraphicsApiOption}), which is {(whole ? its.Description : its.FamilyDescription)}, is not one the target {target.Name} is compiled for: {compiledFor}. {known}";
                return null;
            }
            error = $"unknown graphics API '{word}' ({GraphicsApiOption}). {known}";
            return null;
        }
        if (!api.Supported)
        {
            if (api.NotBuiltBecause is string reason)
            {
                // A version the target cannot be built for: the versions of the same API it is built for, and the target that is built for this one.
                string[] built = target.GraphicsApis.Where(each => each.Supported && each.Family == api.Family).Select(each => each.Name).ToArray();
                Target? builder = targets.FirstOrDefault(each => !ReferenceEquals(each, target) && each.GraphicsApis.Any(its => its.Supported && string.Equals(its.Name, api.Name, StringComparison.OrdinalIgnoreCase)));
                error = $"graphics API '{api.Name}' ({GraphicsApiOption}), which is {api.Description}, is not one the target {target.Name} can be built for: {reason}. " +
                    (built.Length > 0 ? $"The target {target.Name} is built for {Words(built)}. " : "") +
                    (builder != null ? $"The target {builder.Name} is built for {api.Name} ({CompilersFor(builder, api)})." : "");
                error = error.TrimEnd();
                return null;
            }
            error = $"graphics API '{api.Name}' ({GraphicsApiOption}), which is {api.Description}, is not supported by the target {target.Name} yet. {known}";
            return null;
        }
        if (compiler != null && target.CompilerGraphicsApis.TryGetValue(compiler, out IReadOnlyList<string>? ofCompiler) && !ofCompiler.Contains(api.Family))
        {
            string own = string.Join(" and ", ofCompiler.Select(family => $"{target.GraphicsApis.First(each => each.Family == family).FamilyDescription} ({GraphicsApiOption} {family}-...)"));
            string fitting = string.Join(" or ", target.CompilerGraphicsApis.Where(each => each.Value.Contains(api.Family)).Select(each => each.Key));
            error = $"--compiler {target.Compilers.First(each => string.Equals(each, compiler, StringComparison.OrdinalIgnoreCase))} compiles the target {target.Name} for {own}, not for {api.FamilyDescription}" +
                (fitting.Length > 0 ? $": for {api.FamilyDescription} it is --compiler {fitting} {GraphicsApiOption} {api.Name}." : ".") + $" {known}";
            return null;
        }
        if (given == null)
        {
            standard = target.StandardOf(api, compiler);
            return api;
        }
        if (WrongVersion(target, api, given, "--arch") is string wrong)
        {
            error = wrong;
            return null;
        }
        return api;
    }

    /// <summary>
    /// Why a version of the language does not go with a graphics API, or null when it does:
    /// the versions the API takes, and the APIs the version is for. <paramref name="option"/>
    /// is the option that named the version ("--arch").
    /// </summary>
    public static string? WrongVersion(Target target, GraphicsApi api, LanguageStandard standard, string option)
    {
        if (api.Takes(standard)) return null;
        string taken = Words(api.Standards.Select(name => target.Standards.FirstOrDefault(each => each.Name == name) is LanguageStandard each ? target.WordOf(each) : name).ToArray());
        GraphicsApi[] takers = target.GraphicsApis.Where(each => each.Supported && each.Takes(standard)).ToArray();
        string home = takers.Length == 0 ? "" : $" {target.WordOf(standard)} is for {Words(takers.Select(each => each.Name).ToArray())}.";
        return $"option '{option} {target.WordOf(standard)}' does not go with '{GraphicsApiOption} {api.Name}': {api.Description} takes {taken}.{home}";
    }

    /// <summary>How a command line names a target for one graphics API: "--compiler glslc", the compilers of the target that compile for that API.</summary>
    private static string CompilersFor(Target target, GraphicsApi api)
    {
        string[] compilers = target.CompilerGraphicsApis.Where(each => each.Value.Contains(api.Family)).Select(each => each.Key).ToArray();
        return compilers.Length == 0 ? target.NamedBy : "--compiler " + string.Join(" or ", compilers);
    }

    /// <summary>"a", "a and b", "a, b and c".</summary>
    private static string Words(IReadOnlyList<string> words)
    {
        if (words.Count <= 1) return string.Join("", words);
        return string.Join(", ", words.Take(words.Count - 1)) + " and " + words[words.Count - 1];
    }

    /// <summary>
    /// The graphics APIs a target is built for, for a message: each API with its versions,
    /// "d3d-9, d3d-10, d3d-10.1, d3d-11, d3d-12 (Direct3D)", and what a command line has without the option.
    /// </summary>
    public static string GraphicsApiNames(Target target)
    {
        var families = new List<string>();
        foreach (GraphicsApi api in target.GraphicsApis.Where(api => api.Supported))
        {
            if (!families.Contains(api.Family)) families.Add(api.Family);
        }
        bool tied = target.CompilerGraphicsApis.Count > 0;
        return string.Join("; ", families.Select(family =>
            {
                GraphicsApi[] versions = target.GraphicsApis.Where(api => api.Supported && api.Family == family).ToArray();
                string compilers = tied ? $", with --compiler {string.Join(" or ", target.CompilerGraphicsApis.Where(each => each.Value.Contains(family)).Select(each => each.Key))}" : "";
                return $"{string.Join(", ", versions.Select(api => api.Name))} ({versions[0].FamilyDescription}{compilers})";
            }))
            + (tied ? "; without the option it is the oldest one of the compiler that takes the version of the language" : "; without the option it is the oldest one that takes the version of the language")
            + (target.GraphicsApis.Where(api => api.Supported && api.OnlyWhenNamed).Select(api => api.Name).ToArray() is { Length: > 0 } named ? $", and never {string.Join(" or ", named)}" : "");
    }

    /// <summary>The words "cs2x --compiler" takes for a target, for a message: "javac (which is javac-25), javac-25".</summary>
    public static string CompilerNames(Target target)
    {
        if (target.StandardIn != StandardPlace.Compiler) return string.Join(", ", target.Compilers);
        return string.Join(", ", target.Compilers.Select(compiler =>
            $"{compiler} (which is {target.WordOf(target.DefaultStandard!, compiler)}), {string.Join(", ", target.Standards.Select(standard => target.WordOf(standard, compiler)))}"));
    }

    /// <summary>
    /// The compiler of a command line as the target names it, "auto", or null for none, and the
    /// standard its name carries (javac-25), or null. An error for a name that is no compiler of
    /// the target. For the C target every name passes: which compilers build for a platform is
    /// a matter of the platform and the machine, and the C toolchain says so.
    /// </summary>
    public static string? ResolveCompiler(Target target, string? name, bool namesAreOpen, out LanguageStandard? standard, out string? error)
    {
        return ResolveCompiler(target, name, namesAreOpen, out standard, out _, out error);
    }

    /// <summary>
    /// The same, with the version of the tool the name carries (gcc-14: "gcc" comes back, and
    /// 14 as <paramref name="version"/>), or null. "auto" and a name the target does not have
    /// in <see cref="Target.Compilers"/> (the compiler of a hosted platform) have none.
    /// </summary>
    public static string? ResolveCompiler(Target target, string? name, bool namesAreOpen, out LanguageStandard? standard, out CompilerVersion? version, out string? error)
    {
        error = null;
        standard = null;
        version = null;
        if (name == null) return null;
        if (string.Equals(name, "auto", StringComparison.OrdinalIgnoreCase)) return "auto";
        if (target.TakesCompiler(name, out string found, out standard, out version)) return found;
        if (namesAreOpen) return name;
        error = $"compiler '{name}' is not for target '{target.Name}': {target.CompilerWords}. It is --compiler {CompilerNames(target)}.";
        return null;
    }

    /// <summary>All of it: the platform, the standard and the compiler of a command line, or null and the first error.</summary>
    public static BuildSelection? Resolve(Target target, IReadOnlyList<Target> targets, string? platformName, string? architecture, string? compilerName, bool compilerNamesAreOpen, out string? error)
    {
        string? compiler = ResolveCompiler(target, compilerName, compilerNamesAreOpen, out LanguageStandard? byCompiler, out CompilerVersion? version, out error);
        if (error != null) return null;
        Platform? platform = ResolvePlatform(target, targets, platformName, architecture, out LanguageStandard? byArchitecture, out error);
        if (platform == null) return null;
        return new BuildSelection(platform, byCompiler ?? byArchitecture ?? target.DefaultStandard, compiler) { CompilerVersion = version };
    }
}

/// <summary>
/// Something a target writes only when the command line names it ("--target-extension
/// gles-while-loop"): a part of a language or of a graphics API that its specification lets an
/// implementation leave out, so that a build without the name runs wherever the target does.
/// Every extension is off until it is named (a decision of the owner). The code analyzers do
/// not report what an extension allows, because the same C# is built for versions that have
/// it always: the build reports it, with the name of the extension that allows it.
/// </summary>
/// <param name="Name">The word of the command line, lower case: "gles-while-loop".</param>
/// <param name="Description">What it allows, as the end of a sentence: "'while' and 'do' loops".</param>
public sealed record TargetExtension(string Name, string Description)
{
    /// <summary>The versions of the language the extension is for, by name ("glsl-es-1.00"). None: every version of the target.</summary>
    public IReadOnlyList<string> Standards { get; init; } = Array.Empty<string>();

    /// <summary>The same versions in words, where a list of them would be long ("hlsl-5.0 and later"). Null: the list.</summary>
    public string? StandardsText { get; init; }

    /// <summary>The graphics APIs the extension is for, each without its version ("vulkan": <see cref="GraphicsApi.Family"/>). None: every API of the target.</summary>
    public IReadOnlyList<string> Apis { get; init; } = Array.Empty<string>();

    /// <summary>What the other versions and the other graphics APIs make of it, as a sentence without its full stop: said where the extension is named for one of them.</summary>
    public string? Elsewhere { get; init; }
}

/// <summary>
/// A graphics API a shader is compiled for, which "cs2x --target" names for a target whose
/// output is shaders: "d3d". It is not the output (the compiler names that), not what the
/// program runs on (the platform) and not the version of the shading language (the
/// architecture, "--arch hlsl-5.0"): one compiler can compile the same shader for several
/// APIs (dxc: Direct3D, and Vulkan as SPIR-V), so the compiler has to be told.
///
/// An API is always named in one of its versions ("d3d-9", "vulkan-1.2", "opengl-3.3",
/// "gles-2.0": a decision of the owner), because the version of the API decides which versions
/// of the shading language it takes (<see cref="Standards"/>): the table of what goes with what.
/// </summary>
/// <param name="Name">The word of the command line, lower case: "d3d-9".</param>
/// <param name="Family">The API without its version, which is how the name begins: "d3d".</param>
/// <param name="Major">The major version of the API: 9.</param>
/// <param name="Minor">The minor version of the API: 0.</param>
/// <param name="Description">What it is, for people: "Direct3D 9".</param>
/// <param name="Supported">Whether the target builds for it today. An API that is only known by name is refused as not supported yet.</param>
public sealed record GraphicsApi(string Name, string Family, int Major, int Minor, string Description, bool Supported)
{
    /// <summary>The API without its version, for people: "Direct3D".</summary>
    public string FamilyDescription { get; init; } = "";

    /// <summary>
    /// The versions of the language this version of the API takes, by the names of the
    /// standards ("hlsl-3.0"), oldest first.
    /// </summary>
    public IReadOnlyList<string> Standards { get; init; } = Array.Empty<string>();

    /// <summary>
    /// The version of the language a command line has that names this API and no version
    /// ("--target d3d-9" without "--arch": "hlsl-3.0"), one of <see cref="Standards"/>. Null
    /// is the last of them.
    /// </summary>
    public string? DefaultStandard { get; init; }

    /// <summary>
    /// The same for a compiler that does not compile <see cref="DefaultStandard"/>: Direct3D 12
    /// is HLSL 6.0 without a version, which dxc compiles, and HLSL 5.0 with fxc.
    /// </summary>
    public IReadOnlyDictionary<string, string> CompilerDefaultStandards { get; init; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Whether a command line has this API only when it names it: no command line without
    /// "--target" is for it, whatever its version of the language (Direct3D 8: a shader of
    /// HLSL 1.1 without "--target" is one for Direct3D 9, whose program is what the compiler
    /// wrote, where the one for Direct3D 8 is changed).
    /// </summary>
    public bool OnlyWhenNamed { get; init; }

    /// <summary>
    /// For a version of the API the target knows and cannot be built for
    /// (<see cref="Supported"/> is false): why, as the middle of a sentence ("dxc writes
    /// SPIR-V for no Vulkan after 1.3"). A command line that names such a version is an error
    /// that says this and names the versions that are built: it is never built for another
    /// version in its place.
    /// </summary>
    public string? NotBuiltBecause { get; init; }

    /// <summary>Whether this version of the API takes a version of the language.</summary>
    public bool Takes(LanguageStandard standard) => Standards.Contains(standard.Name);

    /// <summary>
    /// The systems that have this version of the API, in the order they are said. A command
    /// line that names a platform ("--platform linux-standard-6") and an API its system does
    /// not have ("--target d3d-11") is refused (a decision of the owner: options that do not
    /// go together are an error; <see cref="BuildSelection.ApiNotOnPlatform"/>). None: the
    /// API is held to no system.
    /// </summary>
    public IReadOnlyList<ApiSystem> Systems { get; init; } = Array.Empty<ApiSystem>();

    /// <summary>Whether the system of a platform has this version of the API.</summary>
    public bool IsOn(Platform platform) => Systems.Count == 0 || Systems.Any(system => system.Is(platform));

    /// <summary>The systems in words: "Windows 7 and later, Linux and macOS (with MoltenVK, which a program brings)".</summary>
    public string SystemsDescription
    {
        get
        {
            string[] names = Systems.Select(system => system.Description).ToArray();
            return names.Length <= 1 ? string.Concat(names) : string.Join(", ", names[..^1]) + " and " + names[^1];
        }
    }
}

/// <summary>
/// A system that has a graphics API: an operating system, from one of its versions on where
/// the API came with a later one. What counts is that a program of the system can use the API
/// there: in the system itself, in the drivers of its graphics hardware, or in a library that
/// is made for the system and that a program brings (MoltenVK, which is Vulkan on macOS).
/// </summary>
/// <param name="Family">The operating system.</param>
/// <param name="Description">The system in words, as a message names it: "Windows Vista and later".</param>
public sealed record ApiSystem(OperatingSystemFamily Family, string Description)
{
    /// <summary>The first version of the system that has the API, as the system numbers itself (Windows 7: 6.1). Null: every version.</summary>
    public Version? From { get; init; }

    public bool Is(Platform platform)
    {
        return platform is NativePlatform native && native.OperatingSystem == Family && (From == null || native.OperatingSystemVersion >= From);
    }

    public static ApiSystem Windows { get; } = new(OperatingSystemFamily.Windows, "Windows");
    public static ApiSystem WindowsVista { get; } = new(OperatingSystemFamily.Windows, "Windows Vista and later") { From = new Version(6, 0) };
    public static ApiSystem Windows7 { get; } = new(OperatingSystemFamily.Windows, "Windows 7 and later") { From = new Version(6, 1) };
    public static ApiSystem Windows10 { get; } = new(OperatingSystemFamily.Windows, "Windows 10 and later") { From = new Version(10, 0) };
    public static ApiSystem Linux { get; } = new(OperatingSystemFamily.Linux, "Linux");
    public static ApiSystem MacOS { get; } = new(OperatingSystemFamily.MacOS, "macOS");

    /// <summary>macOS, which has the API through a library a program brings and not of its own.</summary>
    public static ApiSystem MacOSWith(string library) => new(OperatingSystemFamily.MacOS, $"macOS (with {library}, which a program brings)");

    /// <summary>
    /// The systems with Vulkan, for every target that builds for it: Windows from 7 on (no
    /// driver has it for an older one), Linux, and macOS, where it is MoltenVK, a library a
    /// program brings that runs Vulkan on Metal.
    /// </summary>
    public static IReadOnlyList<ApiSystem> OfVulkan { get; } = new[] { Windows7, Linux, MacOSWith("MoltenVK") };
}

using CS2X.Core.Platforms;

namespace CS2X.Core.Targets;

/// <summary>
/// What a program is transpiled to: the output, which "cs2x --target" names. A target belongs to
/// the emitter that produces it, and the emitter describes it here so that CS2X can list the
/// targets, find one by name and say whether it can produce a program for a platform.
///
/// A target is not a platform. The platform ("cs2x --platform", <see cref="Platform"/>) is what
/// the program runs on, such as win-11; the target is what is written for it, such as C. There
/// are six targets: C, which is the default, JavaScript, Java, Python, BrightScript and HLSL.
///
/// A target also says which platform a program gets when none is named: for C the machine CS2X
/// runs on, for JavaScript its general platform, for Java its release of Java SE.
///
/// Names. A target is named after its language, in lower case: "c", "js", "java". A language that comes in
/// versions keeps its one name, and its versions are its platforms: the target "hlsl" has the
/// platforms "hlsl-1.1" to "hlsl-6.0", and its emitter tells them apart. No name of a target is
/// the name of a platform, so the command line can say which of the two a word is.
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
    /// The platform of a program that names none ("cs2x" without "--platform"), or null when that
    /// is the machine CS2X runs on (<see cref="PlatformCatalog.Host"/>).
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

    /// <summary>The name the user gives to "cs2x --target": "c".</summary>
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
            : $"Target '{Name}' does not support platform '{platform.FullName}', which is a {platform.KindName}. It supports {SupportedPlatforms} only.";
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

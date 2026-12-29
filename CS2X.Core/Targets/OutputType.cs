using CS2X.Core.Platforms;

namespace CS2X.Core.Targets;

/// <summary>
/// What a run writes ("--output-type"): a program, a library a host application loads, the
/// source of either without the compiler of the target being run, or, for a shader build, the
/// built shaders or their sources alone.
///
/// The names and their meaning are those of IL2X (a decision of the owner), so that one build
/// script is for both compilers: exe, library, exe-source, library-source. The two of a shader
/// build, binary and source, are CS2X's own: IL2X has no shader targets.
/// </summary>
public enum OutputType
{
    /// <summary>"exe": a program that starts at Main. What a build has without the option.</summary>
    Executable,

    /// <summary>"library": the program as a library a host loads and starts with CS2X_Main.</summary>
    Library,

    /// <summary>"exe-source": the source of the program, and no compiler is run.</summary>
    ExecutableSource,

    /// <summary>"library-source": the source of the library, and no compiler is run.</summary>
    LibrarySource,

    /// <summary>"binary": the shaders of a shader build, compiled. What a shader build has without the option.</summary>
    ShaderBinary,

    /// <summary>"source": the sources of the shaders alone.</summary>
    ShaderSource
}

/// <summary>The kind of a library ("--output-library"): one a host loads when it runs, or one that is linked into it.</summary>
public enum LibraryKind
{
    /// <summary>"dynamic": .dll, .so or .dylib. What a library is without the option.</summary>
    Dynamic,

    /// <summary>"static": .lib on Windows, .a elsewhere.</summary>
    Static
}

/// <summary>
/// What a run writes, as the command line named it and the target takes it
/// (<see cref="Resolve"/>): the one place that reads "--output-type" and "--output-library" for
/// every target, so that each means the same whatever the target is.
/// </summary>
public sealed class OutputSelection
{
    /// <summary>The option that says what a run writes.</summary>
    public const string TypeOption = "--output-type";

    /// <summary>The option that says the kind of a library.</summary>
    public const string LibraryOption = "--output-library";

    /// <summary>The output types of a program, in the order a message lists them.</summary>
    public static IReadOnlyList<OutputType> OfPrograms { get; } = new[] { OutputType.Executable, OutputType.Library, OutputType.ExecutableSource, OutputType.LibrarySource };

    /// <summary>The output types of a shader build.</summary>
    public static IReadOnlyList<OutputType> OfShaders { get; } = new[] { OutputType.ShaderBinary, OutputType.ShaderSource };

    /// <summary>Every output type with the word that names it. A type that is added is a row here.</summary>
    private static readonly (OutputType Type, string Name)[] Names =
    {
        (OutputType.Executable, "exe"),
        (OutputType.Library, "library"),
        (OutputType.ExecutableSource, "exe-source"),
        (OutputType.LibrarySource, "library-source"),
        (OutputType.ShaderBinary, "binary"),
        (OutputType.ShaderSource, "source")
    };

    private OutputSelection(OutputType type, LibraryKind kind)
    {
        Type = type;
        Kind = kind;
    }

    /// <summary>What the run writes.</summary>
    public OutputType Type { get; }

    /// <summary>The kind of the library, for a library and for the source of one; it says nothing for any other type.</summary>
    public LibraryKind Kind { get; }

    /// <summary>True when the output is written and the compiler of the target is not run: exe-source, library-source and source.</summary>
    public bool IsSource => Type is OutputType.ExecutableSource or OutputType.LibrarySource or OutputType.ShaderSource;

    /// <summary>True for a library and for the source of one.</summary>
    public bool IsLibrary => Type is OutputType.Library or OutputType.LibrarySource;

    /// <summary>The word of the output type: "exe-source".</summary>
    public string Name => NameOf(Type);

    /// <summary>The option with its word, for a message: "--output-type exe-source".</summary>
    public string Option => TypeOption + " " + Name;

    /// <summary>The word that names an output type: "exe", "library-source", "binary".</summary>
    public static string NameOf(OutputType type) => Names.First(each => each.Type == type).Name;

    /// <summary>The word that names a kind of library: "dynamic", "static".</summary>
    public static string NameOf(LibraryKind kind) => kind == LibraryKind.Static ? "static" : "dynamic";

    /// <summary>The words of some output types, for a message: "exe, library, exe-source or library-source".</summary>
    public static string NamesOf(IReadOnlyList<OutputType> types)
    {
        string[] names = types.Select(NameOf).ToArray();
        return names.Length <= 1 ? string.Concat(names) : string.Join(", ", names.Take(names.Length - 1)) + " or " + names[^1];
    }

    /// <summary>The output of a build that names none: a program, or the built shaders of a shader target.</summary>
    public static OutputSelection DefaultOf(Target target) => new(target.OutputTypes[0], LibraryKind.Dynamic);

    /// <summary>
    /// What a run writes, or null and why not. <paramref name="typeWord"/> and
    /// <paramref name="libraryWord"/> are what "--output-type" and "--output-library" name, as
    /// they were written, or null without the option. The platform is the one of the build, or
    /// null where it is not known, which leaves out what depends on it.
    ///
    /// A command line is built as it is written or not at all: a word that is no output type,
    /// a type the target does not have, a kind for something that is no library and a kind the
    /// target or the platform does not have are errors, and nothing is replaced.
    /// </summary>
    public static OutputSelection? Resolve(Target target, string? typeWord, string? libraryWord, Platform? platform, out string? error)
    {
        error = null;
        OutputType type = target.OutputTypes[0];
        if (typeWord != null)
        {
            int found = Array.FindIndex(Names, each => string.Equals(each.Name, typeWord, StringComparison.OrdinalIgnoreCase));
            if (found < 0)
            {
                error = $"unknown output type '{typeWord}' ({TypeOption}). {TypeWords(target)}";
                return null;
            }
            type = Names[found].Type;
            if (!target.OutputTypes.Contains(type))
            {
                // The words of a program for a shader build, or those of a shader build for a program.
                error = OfShaders.Contains(type)
                    ? $"output type '{NameOf(type)}' ({TypeOption}) is for a shader build, and the target '{target.Name}' writes a program. {TypeWords(target)}"
                    : $"output type '{NameOf(type)}' ({TypeOption}) is for a program, and the target '{target.Name}' writes shaders, which are no program and no library. {TypeWords(target)}";
                return null;
            }
        }

        bool library = type is OutputType.Library or OutputType.LibrarySource;
        if (libraryWord != null && !library)
        {
            error = $"option '{LibraryOption}' is for a library ({TypeOption} {NameOf(OutputType.Library)} or {NameOf(OutputType.LibrarySource)}): it says whether the library is one a host loads ({NameOf(LibraryKind.Dynamic)}) or one that is linked into it ({NameOf(LibraryKind.Static)}). " +
                $"This build writes {(typeWord == null ? "what a build writes without " + TypeOption : "'" + NameOf(type) + "'")}.";
            return null;
        }

        // What the target, or its platform, has no such output for: a library where a program is loaded by a host of its own.
        if (target.CannotWrite?.Invoke(type, platform) is string cannot)
        {
            error = cannot;
            return null;
        }

        LibraryKind kind = LibraryKind.Dynamic;
        if (library)
        {
            IReadOnlyList<LibraryKind> kinds = target.LibraryKindsOf?.Invoke(platform) ?? Array.Empty<LibraryKind>();
            if (libraryWord != null)
            {
                if (string.Equals(libraryWord, NameOf(LibraryKind.Dynamic), StringComparison.OrdinalIgnoreCase)) kind = LibraryKind.Dynamic;
                else if (string.Equals(libraryWord, NameOf(LibraryKind.Static), StringComparison.OrdinalIgnoreCase)) kind = LibraryKind.Static;
                else
                {
                    error = $"unknown kind of library '{libraryWord}' ({LibraryOption}). It is {LibraryOption} {NameOf(LibraryKind.Dynamic)}, which a library is without the option, or {LibraryOption} {NameOf(LibraryKind.Static)}.";
                    return null;
                }
                if (kinds.Count == 0)
                {
                    error = $"option '{LibraryOption}' is not for the target '{target.Name}': {target.LibraryKindWords}.";
                    return null;
                }
                if (!kinds.Contains(kind))
                {
                    error = $"a library of the kind '{NameOf(kind)}' ({LibraryOption}) is not for platform '{platform!.FullName}': {target.LibraryKindWords}.";
                    return null;
                }
            }
            else if (kinds.Count > 0)
            {
                kind = kinds[0];
            }
        }
        return new OutputSelection(type, kind);
    }

    /// <summary>The output types a target takes, as a sentence: "It is --output-type exe, which a build is without the option, library, exe-source or library-source."</summary>
    public static string TypeWords(Target target)
    {
        IReadOnlyList<OutputType> types = target.OutputTypes;
        string rest = NamesOf(types.Skip(1).ToArray());
        return $"For the target '{target.Name}' it is {TypeOption} {NameOf(types[0])}, which a build is without the option, {(types.Count > 2 ? rest : "or " + rest)}.";
    }
}

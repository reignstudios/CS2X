using System.Globalization;

namespace CS2X.Core.Targets;

/// <summary>
/// The version of a compiler, as a word of "cs2x --compiler" names it behind the name of the
/// compiler: the 14 of "gcc-14", the 14.29 of "msvc-14.29". It is the version of the tool, and
/// has nothing to do with the version of a language (<see cref="LanguageStandard"/>): the
/// compilers of a target that takes one are those of <see cref="Target.CompilersHaveVersions"/>
/// (the C compilers gcc, clang and msvc).
///
/// A version is one number or several with a point between them, and names a compiler by as
/// many numbers as it has (a decision of the owner: "msvc-14 just needs to pick latest", and
/// msvc-14.29 is any 14.29, since the last number changes with every update of a system):
///   msvc-14           any 14.x; of several, the newest
///   msvc-14.29        any 14.29.x; of several, the newest
///   msvc-14.29.30133  that one
///   msvc-14.2         14.2.x alone, not 14.20 to 14.29: a number is a number, not the start of one
/// The numbers are compared with the version the compiler itself says it has
/// (<see cref="Matches"/>), never with the name of a file.
/// </summary>
public sealed class CompilerVersion
{
    private CompilerVersion(string text, IReadOnlyList<int> parts)
    {
        Text = text;
        Parts = parts;
    }

    /// <summary>The version as it was written: "14.29".</summary>
    public string Text { get; }

    /// <summary>Its numbers, in their order: 14, 29.</summary>
    public IReadOnlyList<int> Parts { get; }

    /// <summary>
    /// The version a text is, or null for a text that is none: one number or several, each of
    /// digits alone, with one point between two ("14", "14.29.30133"; not "", "14.", "14x",
    /// "v14", "14..2").
    /// </summary>
    public static CompilerVersion? Parse(string text)
    {
        IReadOnlyList<int>? parts = PartsOf(text);
        return parts == null ? null : new CompilerVersion(text, parts);
    }

    /// <summary>The numbers of a version that is written with points ("14.44.35207"), or null for a text that is no such version.</summary>
    public static IReadOnlyList<int>? PartsOf(string text)
    {
        if (text.Length == 0) return null;
        var parts = new List<int>();
        foreach (string part in text.Split('.'))
        {
            if (part.Length == 0 || part.Length > 9 || !part.All(char.IsAsciiDigit)) return null;
            parts.Add(int.Parse(part, NumberStyles.None, CultureInfo.InvariantCulture));
        }
        return parts;
    }

    /// <summary>
    /// True when a compiler that says it has the version <paramref name="reported"/> is one this
    /// version names: each number that was given is the number in the same place of what the
    /// compiler says. What the compiler says beyond the numbers given does not matter; a
    /// compiler that says fewer numbers than were given is not named.
    /// </summary>
    public bool Matches(IReadOnlyList<int> reported)
    {
        if (reported.Count < Parts.Count) return false;
        for (int index = 0; index < Parts.Count; index++)
        {
            if (reported[index] != Parts[index]) return false;
        }
        return true;
    }

    /// <summary>Which of two versions a compiler says it has is the newer one: more than 0 when the first is, less when the second is, 0 for the same version.</summary>
    public static int Compare(IReadOnlyList<int> first, IReadOnlyList<int> second)
    {
        for (int index = 0; index < Math.Max(first.Count, second.Count); index++)
        {
            int difference = (index < first.Count ? first[index] : 0).CompareTo(index < second.Count ? second[index] : 0);
            if (difference != 0) return difference;
        }
        return 0;
    }

    /// <summary>The numbers of a version with points between them: "14.44.35207". Empty for no numbers.</summary>
    public static string TextOf(IReadOnlyList<int> parts) => string.Join(".", parts.Select(part => part.ToString(CultureInfo.InvariantCulture)));

    public override string ToString() => Text;
}

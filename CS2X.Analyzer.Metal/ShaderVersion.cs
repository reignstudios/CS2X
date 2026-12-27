using System;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace CS2X.Analyzer.Metal;

/// <summary>
/// The version of the Metal Shading Language a project is built for, as the analyzer knows it:
/// CS2X defines a symbol for it in every project of a build (CS2X_METAL_2_3 for MSL 2.3). A
/// project that is only opened in an IDE has no such symbol; it is then checked against the
/// newest version, so that nothing is refused that some version has.
/// </summary>
internal readonly struct ShaderVersion
{
    private const string Prefix = "CS2X_METAL_";

    public ShaderVersion(int major, int minor)
    {
        Major = major;
        Minor = minor;
    }

    public int Major { get; }
    public int Minor { get; }

    public static ShaderVersion Newest => new ShaderVersion(int.MaxValue, 0);

    public bool IsAtLeast(int major, int minor) => Major > major || (Major == major && Minor >= minor);

    public override string ToString() => Major == int.MaxValue ? "MSL (the newest)" : Needed(Major, Minor);

    /// <summary>What needs a version is named in a message as: "MSL 2.3".</summary>
    public static string Needed(int major, int minor)
    {
        return "MSL " + major.ToString(CultureInfo.InvariantCulture) + "." + minor.ToString(CultureInfo.InvariantCulture);
    }

    public static ShaderVersion Of(Compilation compilation)
    {
        SyntaxTree? tree = compilation.SyntaxTrees.FirstOrDefault();
        if (tree?.Options is not CSharpParseOptions options) return Newest;
        foreach (string symbol in options.PreprocessorSymbolNames)
        {
            // CS2X_METAL_2_3 is the version; CS2X_METAL_2_1_OR_GREATER is not.
            if (!symbol.StartsWith(Prefix, StringComparison.Ordinal)) continue;
            string[] parts = symbol.Substring(Prefix.Length).Split('_');
            if (parts.Length == 2
                && int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out int major)
                && int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int minor))
            {
                return new ShaderVersion(major, minor);
            }
        }
        return Newest;
    }
}

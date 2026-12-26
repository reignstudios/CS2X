using System;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace CS2X.Analyzer.GLSL;

/// <summary>
/// The version of GLSL a project is built for, as the analyzer knows it: CS2X defines a symbol
/// for it in every project of a build (CS2X_GLSL_3_30 for GLSL 3.30, CS2X_GLSL_ES_3_00 for
/// GLSL ES 3.00). GLSL and GLSL ES are two languages with version numbers of their own, so what
/// needs a version names one of each (<see cref="IsAtLeast"/>). A project that is only opened
/// in an IDE has no such symbol; it is then checked against the newest version of GLSL, so that
/// nothing is refused that some version has.
/// </summary>
internal readonly struct ShaderVersion
{
    private const string Prefix = "CS2X_GLSL_";
    private const string EsPrefix = "CS2X_GLSL_ES_";

    public ShaderVersion(bool es, int number)
    {
        Es = es;
        Number = number;
    }

    /// <summary>True for GLSL ES, the language of OpenGL ES.</summary>
    public bool Es { get; }

    /// <summary>The version as its "#version" line has it: 330 for 3.30.</summary>
    public int Number { get; }

    public static ShaderVersion Newest => new ShaderVersion(false, int.MaxValue);

    /// <summary>
    /// True where this version has what GLSL has from <paramref name="desktop"/> on and GLSL ES
    /// from <paramref name="es"/> on, each as the number of its "#version" line; 0 is a
    /// language no version of which has it.
    /// </summary>
    public bool IsAtLeast(int desktop, int es)
    {
        int needed = Es ? es : desktop;
        return needed != 0 && Number >= needed;
    }

    public override string ToString() => (Es ? "GLSL ES " : "GLSL ") + Text(Number);

    /// <summary>What needs the versions is named in a message as: "GLSL 4.00 or GLSL ES 3.10".</summary>
    public static string Needed(int desktop, int es)
    {
        if (desktop == 0 && es == 0) return "a version of GLSL that does not exist";
        if (es == 0) return "GLSL " + Text(desktop) + " (no version of GLSL ES has it)";
        if (desktop == 0) return "GLSL ES " + Text(es) + " (no version of GLSL has it)";
        return "GLSL " + Text(desktop) + " or GLSL ES " + Text(es);
    }

    private static string Text(int number)
    {
        if (number == int.MaxValue) return "(the newest)";
        return (number / 100).ToString(CultureInfo.InvariantCulture) + "." + (number % 100).ToString("00", CultureInfo.InvariantCulture);
    }

    public static ShaderVersion Of(Compilation compilation)
    {
        SyntaxTree? tree = compilation.SyntaxTrees.FirstOrDefault();
        if (tree?.Options is not CSharpParseOptions options) return Newest;
        foreach (string symbol in options.PreprocessorSymbolNames)
        {
            if (!symbol.StartsWith(Prefix, StringComparison.Ordinal)) continue;
            bool es = symbol.StartsWith(EsPrefix, StringComparison.Ordinal);
            string[] parts = symbol.Substring(es ? EsPrefix.Length : Prefix.Length).Split('_');
            if (parts.Length == 2
                && int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out int major)
                && int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int minor))
            {
                return new ShaderVersion(es, major * 100 + minor);
            }
        }
        return Newest;
    }
}

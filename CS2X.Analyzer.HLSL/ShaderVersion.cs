using System;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace CS2X.Analyzer.HLSL;

/// <summary>
/// One version of HLSL: 3.0, or 2.a and 2.b, which stand between 2.0 and 3.0 in the order
/// 2.0, 2.b, 2.a (<see cref="Step"/>: 0 without a letter, 1 for b, 2 for a).
/// </summary>
internal readonly struct ShaderLevel
{
    public ShaderLevel(int major, int minor, int step = 0)
    {
        Major = major;
        Minor = minor;
        Step = step;
    }

    public int Major { get; }
    public int Minor { get; }
    public int Step { get; }

    public bool IsAtLeast(int major, int minor, int step = 0) => Major > major || (Major == major && (Minor > minor || (Minor == minor && Step >= step)));

    public bool IsAtLeast(ShaderLevel other) => IsAtLeast(other.Major, other.Minor, other.Step);

    public override string ToString() => Text(Major, Minor, Step);

    public static string Text(int major, int minor, int step)
    {
        return major.ToString(CultureInfo.InvariantCulture) + "." + (step == 2 ? "a" : step == 1 ? "b" : minor.ToString(CultureInfo.InvariantCulture));
    }

    /// <summary>"3_0", "2_A": the version as a symbol has it, or null for anything else.</summary>
    public static ShaderLevel? Parse(string first, string second)
    {
        if (!int.TryParse(first, NumberStyles.None, CultureInfo.InvariantCulture, out int major)) return null;
        if (second == "A") return new ShaderLevel(major, 0, 2);
        if (second == "B") return new ShaderLevel(major, 0, 1);
        return int.TryParse(second, NumberStyles.None, CultureInfo.InvariantCulture, out int minor) ? new ShaderLevel(major, minor) : null;
    }
}

/// <summary>
/// The version of HLSL a project is built for, as the analyzer knows it: CS2X defines a symbol
/// for it in every project of a build (CS2X_HLSL_5_0). A project that is only opened in an
/// IDE has no such symbol; it is then checked against the newest version, so that nothing is
/// refused that some version has.
///
/// A build for Direct3D 9 may have one version for its vertex functions and another for its
/// pixel functions ("cs2x --arch-vs hlsl-3.0 --arch-ps hlsl-2.0"). It then has a symbol for
/// each (CS2X_HLSL_VS_3_0, CS2X_HLSL_PS_2_0), and the symbol without a stage is the lower of
/// the two: what both stages have.
/// </summary>
internal readonly struct ShaderVersion
{
    private const string Prefix = "CS2X_HLSL_";

    public ShaderVersion(ShaderLevel vertex, ShaderLevel pixel)
    {
        Vertex = vertex;
        Pixel = pixel;
    }

    /// <summary>The version of the vertex functions.</summary>
    public ShaderLevel Vertex { get; }

    /// <summary>The version of the pixel functions.</summary>
    public ShaderLevel Pixel { get; }

    /// <summary>The lower of the two: what every function of the shaders has.</summary>
    public ShaderLevel Lower => Vertex.IsAtLeast(Pixel) ? Pixel : Vertex;

    /// <summary>The higher of the two: what no function of the shaders goes beyond.</summary>
    public ShaderLevel Higher => Vertex.IsAtLeast(Pixel) ? Vertex : Pixel;

    /// <summary>Whether the two stages are built for different versions.</summary>
    public bool IsMixed => !(Vertex.IsAtLeast(Pixel) && Pixel.IsAtLeast(Vertex));

    public int Major => Lower.Major;
    public int Minor => Lower.Minor;

    public static ShaderVersion Newest => new ShaderVersion(new ShaderLevel(int.MaxValue, 0), new ShaderLevel(int.MaxValue, 0));

    /// <summary>Whether every function of the shaders has what a version has.</summary>
    public bool IsAtLeast(int major, int minor, int step = 0) => Lower.IsAtLeast(major, minor, step);

    /// <summary>The version for a message: "3.0", and for two versions "3.0 in vertex functions and 2.0 in pixel functions".</summary>
    public override string ToString() => IsMixed ? Vertex + " in vertex functions and " + Pixel + " in pixel functions" : Lower.ToString();

    public static ShaderVersion Of(Compilation compilation)
    {
        SyntaxTree? tree = compilation.SyntaxTrees.FirstOrDefault();
        if (tree?.Options is not CSharpParseOptions options) return Newest;
        ShaderLevel? both = null, vertex = null, pixel = null;
        foreach (string symbol in options.PreprocessorSymbolNames)
        {
            if (!symbol.StartsWith(Prefix, StringComparison.Ordinal)) continue;
            string[] parts = symbol.Substring(Prefix.Length).Split('_');
            if (parts.Length == 2) both ??= ShaderLevel.Parse(parts[0], parts[1]);
            else if (parts.Length == 3 && parts[0] == "VS") vertex ??= ShaderLevel.Parse(parts[1], parts[2]);
            else if (parts.Length == 3 && parts[0] == "PS") pixel ??= ShaderLevel.Parse(parts[1], parts[2]);
        }
        if (both == null && vertex == null && pixel == null) return Newest;
        ShaderLevel fallback = both ?? vertex ?? pixel!.Value;
        return new ShaderVersion(vertex ?? fallback, pixel ?? fallback);
    }
}

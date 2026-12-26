using System.Globalization;

namespace CS2X.Emitter.GLSL;

/// <summary>
/// A version of GLSL a shader is written for, and what follows from it. GLSL and GLSL ES are
/// two languages, each with version numbers of its own: GLSL 3.30 is the language of OpenGL
/// 3.3, GLSL ES 3.00 the one of OpenGL ES 3.0 and of WebGL 2. A version is named "glsl-3.30"
/// or "glsl-es-3.00", with the two digits behind the point its "#version" line has (330, 300 es).
///
/// The versions are those that have what a shader of CS2X is written with: uniform blocks,
/// numbered vertex inputs and pixel outputs, unsigned integers and a switch. GLSL 3.30 and
/// GLSL ES 3.00 are the first of each language that have all of it.
/// </summary>
public sealed class GlslVersion
{
    private GlslVersion(bool es, int number, string api)
    {
        Es = es;
        Number = number;
        Api = api;
    }

    /// <summary>Every version there is, GLSL before GLSL ES, each in rising order.</summary>
    public static IReadOnlyList<GlslVersion> All { get; } = new[]
    {
        new GlslVersion(false, 330, "OpenGL 3.3"),
        new GlslVersion(false, 400, "OpenGL 4.0"),
        new GlslVersion(false, 410, "OpenGL 4.1"),
        new GlslVersion(false, 420, "OpenGL 4.2"),
        new GlslVersion(false, 430, "OpenGL 4.3"),
        new GlslVersion(false, 440, "OpenGL 4.4"),
        new GlslVersion(false, 450, "OpenGL 4.5"),
        new GlslVersion(false, 460, "OpenGL 4.6"),
        new GlslVersion(true, 300, "OpenGL ES 3.0 and WebGL 2"),
        new GlslVersion(true, 310, "OpenGL ES 3.1"),
        new GlslVersion(true, 320, "OpenGL ES 3.2")
    };

    /// <summary>The version of a build that names none, for OpenGL: GLSL 3.30.</summary>
    public static GlslVersion Default => All[0];

    /// <summary>The version of a build for Vulkan that names none: GLSL 4.50, the one the rules of GLSL for Vulkan were written for.</summary>
    public static GlslVersion DefaultForVulkan => All.First(version => !version.Es && version.Number == 450);

    /// <summary>True for GLSL ES, the language of OpenGL ES.</summary>
    public bool Es { get; }

    /// <summary>The version as its "#version" line has it: 330 for 3.30.</summary>
    public int Number { get; }

    /// <summary>The graphics API the version is the language of, in words: "OpenGL 3.3".</summary>
    public string Api { get; }

    public int Major => Number / 100;
    public int Minor => Number % 100;

    /// <summary>"3.30".</summary>
    public string Text => Major.ToString(CultureInfo.InvariantCulture) + "." + Minor.ToString("00", CultureInfo.InvariantCulture);

    /// <summary>The language as the metadata of a shader names it: "glsl" or "glsl-es".</summary>
    public string Language => Es ? "glsl-es" : "glsl";

    /// <summary>"glsl-3.30" or "glsl-es-3.00": what a command line names the version by.</summary>
    public string Name => Language + "-" + Text;

    /// <summary>"GLSL 3.30" or "GLSL ES 3.00".</summary>
    public string DisplayName => (Es ? "GLSL ES " : "GLSL ") + Text;

    /// <summary>What stands behind "#version": "330 core" or "300 es".</summary>
    public string Directive => Number.ToString(CultureInfo.InvariantCulture) + (Es ? " es" : " core");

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

    /// <summary>
    /// "layout(binding = n)" on a uniform block and on a texture: GLSL 4.20 and GLSL ES 3.10.
    /// Before them a program gives each its number itself, once the shader is linked
    /// (glUniformBlockBinding, glUniform1i), from the metadata.
    /// </summary>
    public bool HasBindingQualifiers => IsAtLeast(420, 310);

    /// <summary>The type double: GLSL 4.00. GLSL ES has none.</summary>
    public bool HasDouble => IsAtLeast(400, 0);

    /// <summary>
    /// The versions that are compiled for Vulkan: GLSL from 4.20 and GLSL ES from 3.10 on. For
    /// Vulkan the source says where everything is bound, and these are the first versions
    /// whose specification has the words for it ("layout(binding = n)"). An older version
    /// has them as an extension only, which CS2X does not write.
    /// </summary>
    public bool IsForVulkan => HasBindingQualifiers;

    /// <summary>The conditional compilation symbol of the version: CS2X_GLSL_3_30, CS2X_GLSL_ES_3_00.</summary>
    public string Symbol => (Es ? "CS2X_GLSL_ES_" : "CS2X_GLSL_") + Major.ToString(CultureInfo.InvariantCulture) + "_" + Minor.ToString("00", CultureInfo.InvariantCulture);

    /// <summary>The version with this name ("glsl-3.30", "glsl-es-3.00"), or null. Case does not matter.</summary>
    public static GlslVersion? Find(string name)
    {
        foreach (GlslVersion version in All)
        {
            if (string.Equals(version.Name, name, StringComparison.OrdinalIgnoreCase)) return version;
        }
        return null;
    }

    /// <summary>
    /// Why a name is no version, in a form fit for the user. A number that only GLSL ES has
    /// ("glsl-3.00") names the version of GLSL ES it is: the two languages count apart, and a
    /// shader of one is not one of the other.
    /// </summary>
    public static string Unknown(string name)
    {
        string names = string.Join(", ", All.Select(version => version.Name));
        if (name.StartsWith("glsl-", StringComparison.OrdinalIgnoreCase) && !name.StartsWith("glsl-es-", StringComparison.OrdinalIgnoreCase))
        {
            string number = name.Substring(5);
            GlslVersion? es = All.FirstOrDefault(version => version.Es && version.Text == number);
            if (es != null)
            {
                return $"'{name}' is no version of GLSL: {number} is a version of GLSL ES, the language of {es.Api}, which is named '{es.Name}'. The versions of GLSL are counted apart from those of GLSL ES. The versions are: {names}.";
            }
        }
        return $"'{name}' is no version of GLSL that CS2X writes. The versions are: {names}.";
    }

    public override string ToString() => Name;
}

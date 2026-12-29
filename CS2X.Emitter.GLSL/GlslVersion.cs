using System.Globalization;

namespace CS2X.Emitter.GLSL;

/// <summary>
/// A version of GLSL a shader is written for, and what follows from it. GLSL and GLSL ES are
/// two languages, each with version numbers of its own: GLSL 3.30 is the language of OpenGL
/// 3.3, GLSL ES 3.00 the one of OpenGL ES 3.0 and of WebGL 2. A version is named "glsl-3.30"
/// or "glsl-es-3.00", with the two digits behind the point its "#version" line has (330, 300 es).
///
/// Every version of both languages is there, from GLSL 1.10 (OpenGL 2.0) and GLSL ES 1.00
/// (OpenGL ES 2.0 and WebGL 1) on. GLSL 3.30 and GLSL ES 3.00 are the first of each language
/// that have all a shader of CS2X can be written with: uniform blocks, numbered vertex inputs
/// and pixel outputs, unsigned integers and a switch. A version before them is written with
/// what it has (the properties below say what that is), and what it has nothing for is
/// refused by the analyzer.
/// </summary>
public sealed class GlslVersion
{
    private GlslVersion(bool es, int number, int apiMajor, int apiMinor, string? also = null)
    {
        Es = es;
        Number = number;
        ApiMajor = apiMajor;
        ApiMinor = apiMinor;
        Api = (es ? "OpenGL ES " : "OpenGL ") + apiMajor.ToString(CultureInfo.InvariantCulture) + "." + apiMinor.ToString(CultureInfo.InvariantCulture) + (also != null ? " and " + also : "");
    }

    /// <summary>Every version there is, GLSL before GLSL ES, each in rising order.</summary>
    public static IReadOnlyList<GlslVersion> All { get; } = new[]
    {
        new GlslVersion(false, 110, 2, 0),
        new GlslVersion(false, 120, 2, 1),
        new GlslVersion(false, 130, 3, 0),
        new GlslVersion(false, 140, 3, 1),
        new GlslVersion(false, 150, 3, 2),
        new GlslVersion(false, 330, 3, 3),
        new GlslVersion(false, 400, 4, 0),
        new GlslVersion(false, 410, 4, 1),
        new GlslVersion(false, 420, 4, 2),
        new GlslVersion(false, 430, 4, 3),
        new GlslVersion(false, 440, 4, 4),
        new GlslVersion(false, 450, 4, 5),
        new GlslVersion(false, 460, 4, 6),
        new GlslVersion(true, 100, 2, 0, "WebGL 1"),
        new GlslVersion(true, 300, 3, 0, "WebGL 2"),
        new GlslVersion(true, 310, 3, 1),
        new GlslVersion(true, 320, 3, 2)
    };

    /// <summary>The version of a build that names none, for OpenGL: GLSL 3.30.</summary>
    public static GlslVersion Default => All.First(version => !version.Es && version.Number == 330);

    /// <summary>The version of a build for Vulkan that names none: GLSL 4.50, the one the rules of GLSL for Vulkan were written for.</summary>
    public static GlslVersion DefaultForVulkan => All.First(version => !version.Es && version.Number == 450);

    /// <summary>True for GLSL ES, the language of OpenGL ES.</summary>
    public bool Es { get; }

    /// <summary>The version as its "#version" line has it: 330 for 3.30.</summary>
    public int Number { get; }

    /// <summary>The graphics API the version is the language of, in words: "OpenGL 3.3", "OpenGL ES 2.0 and WebGL 1".</summary>
    public string Api { get; }

    /// <summary>The version of OpenGL, or of OpenGL ES, the version is the language of: 3 and 3 for GLSL 3.30, 2 and 0 for GLSL 1.10 and for GLSL ES 1.00.</summary>
    public int ApiMajor { get; }

    public int ApiMinor { get; }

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

    /// <summary>
    /// What stands behind "#version": "330 core" or "300 es". GLSL has the word for its profile
    /// from 1.50 on, the version that has profiles, and GLSL ES 1.00 is "100" alone: the word
    /// "es" came with GLSL ES 3.00.
    /// </summary>
    public string Directive => Number.ToString(CultureInfo.InvariantCulture) + (Es ? (Number >= 300 ? " es" : "") : (Number >= 150 ? " core" : ""));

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

    /// <summary>Shader storage blocks ("buffer"), which a buffer of elements is: GLSL from 4.30 on and GLSL ES from 3.10 on.</summary>
    public bool HasStorageBlocks => IsAtLeast(430, 310);

    /// <summary>Geometry shaders: GLSL from 1.50 on and GLSL ES from 3.20 on. GLSL ES 3.10 has them by an extension (GL_EXT_geometry_shader).</summary>
    public bool HasGeometry => IsAtLeast(150, 320);

    /// <summary>Tessellation shaders: GLSL from 4.00 on and GLSL ES from 3.20 on. GLSL ES 3.10 has them by an extension (GL_EXT_tessellation_shader).</summary>
    public bool HasTessellation => IsAtLeast(400, 320);

    /// <summary>Mesh shaders, by the extension GL_EXT_mesh_shader: GLSL from 4.50 on. glslang has none of it for GLSL ES.</summary>
    public bool HasMesh => !Es && Number >= 450;

    /// <summary>Ray queries, by the extension GL_EXT_ray_query: GLSL 4.60. glslang has none of it for an earlier GLSL or for GLSL ES.</summary>
    public bool HasRayQuery => !Es && Number >= 460;

    /// <summary>The stages of ray tracing, by the extension GL_EXT_ray_tracing: GLSL 4.60. glslang has none of it for an earlier GLSL or for GLSL ES.</summary>
    public bool HasRayTracing => !Es && Number >= 460;

    /// <summary>Compute shaders: GLSL from 4.30 on and GLSL ES from 3.10 on.</summary>
    public bool HasCompute => IsAtLeast(430, 310);

    /// <summary>Images, which a texture that a shader writes is (image2D, imageStore): GLSL from 4.20 on and GLSL ES from 3.10 on.</summary>
    public bool HasImages => IsAtLeast(420, 310);

    /// <summary>The type double: GLSL 4.00. GLSL ES has none.</summary>
    public bool HasDouble => IsAtLeast(400, 0);

    /// <summary>
    /// "in" and "out" for what a stage reads and writes, and colors a pixel function writes
    /// under names of its own: GLSL 1.30 and GLSL ES 3.00. Before them a vertex is read from
    /// "attribute" variables, a value goes from the vertex function to the pixel function in a
    /// "varying", and a color is written to gl_FragColor or gl_FragData[n].
    /// </summary>
    public bool HasInAndOut => IsAtLeast(130, 300);

    /// <summary>
    /// "layout(location = n)" on what the vertex function reads and the pixel function writes:
    /// GLSL 3.30 and GLSL ES 3.00. GLSL 1.30 to 1.50 have "in" and "out" without it: a program
    /// gives each its number before it links the shader (glBindAttribLocation,
    /// glBindFragDataLocation), from the metadata. GLSL 1.10, 1.20 and GLSL ES 1.00 need that
    /// for what the vertex function reads only.
    /// </summary>
    public bool HasLocations => IsAtLeast(330, 300);

    /// <summary>
    /// Uniform blocks: GLSL 1.40 and GLSL ES 3.00. Before them every constant is a uniform by
    /// itself, which a program sets by its name (glGetUniformLocation, glUniform).
    /// </summary>
    public bool HasUniformBlocks => IsAtLeast(140, 300);

    /// <summary>
    /// Unsigned integers, the operators on the bits of an integer, "%", a switch, integers
    /// that go from the vertex function to the pixel function ("flat") and the functions
    /// trunc and round: GLSL 1.30 and GLSL ES 3.00. Before them an integer is a number without
    /// bits, of 16 bits at least.
    /// </summary>
    public bool HasIntegersWithBits => IsAtLeast(130, 300);

    /// <summary>A switch: GLSL 1.30 and GLSL ES 3.00. Before them it is written as a chain of tests.</summary>
    public bool HasSwitch => HasIntegersWithBits;

    /// <summary>
    /// An array as a value, made by a constructor ("float[3](a, b, c)"), stored and returned:
    /// GLSL 1.20 and GLSL ES 3.00. Before them an array is only its elements.
    /// </summary>
    public bool HasArrayValues => IsAtLeast(120, 300);

    /// <summary>floatBitsToInt and the functions like it: GLSL 3.30 and GLSL ES 3.00. A number that is none (NaN, infinity) is written with them.</summary>
    public bool HasBitsOfFloats => IsAtLeast(330, 300);

    /// <summary>gl_VertexID: GLSL 1.30 and GLSL ES 3.00.</summary>
    public bool HasVertexId => IsAtLeast(130, 300);

    /// <summary>gl_InstanceID: GLSL 1.40 and GLSL ES 3.00.</summary>
    public bool HasInstanceId => IsAtLeast(140, 300);

    /// <summary>
    /// gl_FragDepth and more than one color a pixel function writes: every GLSL, and GLSL ES
    /// from 3.00 on. GLSL ES 1.00 has both as extensions only, which CS2X does not write.
    /// </summary>
    public bool HasDepthAndSeveralTargets => IsAtLeast(110, 300);

    /// <summary>
    /// GLSL ES 1.00: a pixel function computes with the highest precision only where the
    /// graphics hardware has it (GL_FRAGMENT_PRECISION_HIGH), and its loops are those every
    /// OpenGL ES 2.0 has to run: "for" loops (a "while" is not promised).
    /// </summary>
    public bool IsEs100 => Es && Number < 300;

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

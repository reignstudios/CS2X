using CS2X.Core.Platforms;
using CS2X.Core.Targets;
using CS2X.Shaders;

namespace CS2X.Emitter.GLSL;

public sealed class GlslEmitterOptions
{
    /// <summary>
    /// The platform the shaders are built for ("cs2x --platform"): a system. Null means
    /// the machine that builds. Nothing of a shader depends on it so far.
    /// </summary>
    public Platform? Platform { get; set; }

    /// <summary>
    /// The version of GLSL the shaders are written for ("cs2x --arch glsl-3.30", "glsl-es-3.00";
    /// <see cref="GlslCompiler.VersionOf"/>). Null means the default of the graphics API: GLSL
    /// 3.30 for OpenGL (<see cref="GlslVersion.Default"/>), GLSL 4.50 for Vulkan.
    /// </summary>
    public GlslVersion? Version { get; set; }

    /// <summary>
    /// The graphics API the shaders are written for ("cs2x --target opengl-3.3", "gles-3.0" or "vulkan-1.0";
    /// <see cref="GlslCompiler.ApiOf"/>): OpenGL, which is OpenGL ES here too, whose driver compiles the GLSL
    /// when a program runs, or Vulkan, for which glslc compiles each stage to SPIR-V. The two
    /// are not the same GLSL: for Vulkan a texture and its sampler are two things and
    /// everything is bound by a set and a binding, for OpenGL a texture is read through one
    /// sampler and is bound by its unit.
    /// </summary>
    public ShaderApi Api { get; set; } = ShaderApi.OpenGL;

    /// <summary>
    /// That API in the version the shaders are built for ("cs2x --target opengl-3.3",
    /// "gles-3.0", "vulkan-1.2"), one of <see cref="GlslCompiler.GraphicsApis"/>. Null means
    /// the oldest version of the API that takes the version of GLSL
    /// (<see cref="GlslCompiler.GraphicsApiOf"/>). The version is in the file of each shader,
    /// and for Vulkan it is what glslc is told to write SPIR-V for.
    /// </summary>
    public GraphicsApi? ApiVersion
    {
        get => _apiVersion;
        set
        {
            _apiVersion = value;
            if (value != null) Api = GlslCompiler.ApiOf(value);
        }
    }

    private GraphicsApi? _apiVersion;

    /// <summary>
    /// A debug build ("cs2x --debug"). For Vulkan the stages are compiled without optimization
    /// and with debug information; the GLSL that is written is the same.
    /// </summary>
    public bool Debug { get; set; }

    /// <summary>
    /// The extensions that are on, by name (<see cref="GlslExtensions"/>): what "--target-extension"
    /// names. Without one a build has only what every implementation of its version has to take.
    /// </summary>
    public ISet<string> Extensions { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// The version of these options: the one named, or the one of the graphics API where its
    /// version is named ("--target gles-3.0": GLSL ES 3.00), or the default of the graphics API.
    /// </summary>
    public GlslVersion VersionOrDefault
    {
        get
        {
            if (Version != null) return Version;
            if (ApiVersion != null && GlslCompiler.Target.StandardOf(ApiVersion, null) is LanguageStandard ofApi && GlslVersion.Find(ofApi.Name) is GlslVersion found) return found;
            return Api == ShaderApi.Vulkan ? GlslVersion.DefaultForVulkan : GlslVersion.Default;
        }
    }
}

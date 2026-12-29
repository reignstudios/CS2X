using System;

namespace CS2X.Analyzer.GLSL;

/// <summary>
/// The extensions of the target glsl that give a version of the language something it does
/// not have by itself ("cs2x --target-extension gles-derivatives"): the names, and which
/// versions each is for. The analyzer reports nothing an extension gives the version of the
/// build, whether the build names the extension or not: the same C# is then built with the
/// extension, and a build without it refuses the use where it would be written, with the name
/// of the extension (the emitter of GLSL). A member of the core library says which extensions
/// give it with [GlslExtension].
/// </summary>
public static class ShaderExtensions
{
    /// <summary>Ddx, Ddy and Fwidth in GLSL ES 1.00 (GL_OES_standard_derivatives).</summary>
    public const string GlesDerivatives = "gles-derivatives";

    /// <summary>SampleLevel in a pixel function and SampleGrad in GLSL ES 1.00 (GL_EXT_shader_texture_lod).</summary>
    public const string GlesTextureLod = "gles-texture-lod";

    /// <summary>The depth a pixel function writes in GLSL ES 1.00 (GL_EXT_frag_depth).</summary>
    public const string GlesFragDepth = "gles-frag-depth";

    /// <summary>More than one color a pixel function writes in GLSL ES 1.00 (GL_EXT_draw_buffers).</summary>
    public const string GlesDrawBuffers = "gles-draw-buffers";

    /// <summary>Texture3D in GLSL ES 1.00 (GL_OES_texture_3D).</summary>
    public const string GlesTexture3D = "gles-texture-3d";

    /// <summary>SampleLevel in a pixel function and SampleGrad in GLSL 1.10 and 1.20 (GL_ARB_shader_texture_lod).</summary>
    public const string OpenGLTextureLod = "opengl-texture-lod";

    /// <summary>The operators on the bits of an integer, the numbers of the vertex and of the instance, and Load in GLSL 1.10 and 1.20 (GL_EXT_gpu_shader4).</summary>
    public const string OpenGLGpuShader4 = "opengl-gpu-shader4";

    /// <summary>Geometry functions in GLSL ES 3.10 (GL_EXT_geometry_shader).</summary>
    public const string GlesGeometry = "gles-geometry";

    /// <summary>Hull and domain functions in GLSL ES 3.10 (GL_EXT_tessellation_shader).</summary>
    public const string GlesTessellation = "gles-tessellation";

    /// <summary>
    /// True where an extension is for a version of the language, given as the analyzer and the
    /// emitter both know it: GLSL ES or not, and the number of the "#version" line.
    /// </summary>
    public static bool IsFor(string extension, bool es, int number)
    {
        switch (extension)
        {
            case GlesDerivatives:
            case GlesTextureLod:
            case GlesFragDepth:
            case GlesDrawBuffers:
            case GlesTexture3D:
                return es && number == 100;
            case OpenGLTextureLod:
            case OpenGLGpuShader4:
                return !es && number < 130;
            case GlesGeometry:
            case GlesTessellation:
                return es && number == 310;
            default:
                return false;
        }
    }
}

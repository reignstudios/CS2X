using CS2X.Analyzer.GLSL;
using CS2X.Core.Targets;

namespace CS2X.Emitter.GLSL;

/// <summary>
/// The extensions of the target glsl ("--target-extension"): what a build writes only when the
/// command line names it. There are three kinds.
///
/// The extensions of GLSL itself that give an old version something later versions have
/// always (GL_OES_standard_derivatives in GLSL ES 1.00, GL_ARB_shader_texture_lod in GLSL 1.10
/// and 1.20). A build that names one writes its "#extension ... : require" line into each
/// stage that uses it, so a driver without the extension refuses the shader when it is loaded.
///
/// A feature of Vulkan a device may lack (doubles): the shader says nothing of it, and the
/// program has to ask the device.
///
/// And the limits of GLSL ES 1.00, which no "#extension" line stands for. Appendix A of its
/// specification ("Limitations for ES 2.0") lists what OpenGL ES 2.0 hardware may refuse of the
/// language, and says that hardware may take more "without the use of an extension": whether a
/// shader runs is then a matter of the hardware. A build for GLSL ES 1.00 therefore has only
/// what every OpenGL ES 2.0 has to run, and each thing the appendix makes optional is an
/// extension of CS2X that is off until it is named (a decision of the owner). Every other
/// version of GLSL and of GLSL ES has all of it always, so an extension named for one of them
/// is an error (<see cref="BuildSelection.WrongExtension"/>).
///
/// The code analyzers report none of this (<see cref="ShaderExtensions"/>): the same C# is
/// built for versions that have it always. The build does (<see cref="GlslShaderWriter"/>),
/// with the name of the extension.
/// </summary>
public static class GlslExtensions
{
    /// <summary>The version the limits are of.</summary>
    private const string Es100 = "glsl-es-1.00";

    private const string ElsewhereText = "only the specification of GLSL ES 1.00 lets graphics hardware refuse that (its appendix A), and every other version of GLSL and of GLSL ES has it without an extension";

    /// <summary>
    /// A "for" loop of any form. Without it a loop is the one appendix A (section 4) makes every
    /// hardware run: one counter of the type int or float, declared in the header with a
    /// constant, compared there with a constant (&lt;, &lt;=, &gt;, &gt;=, ==, !=), stepped there by ++, --,
    /// += constant or -= constant, and not changed in the body.
    /// </summary>
    public const string DynamicLoop = "gles-dynamic-loop";

    /// <summary>"while" and "do" loops, which appendix A (section 4) does not make hardware run at all.</summary>
    public const string WhileLoop = "gles-while-loop";

    /// <summary>
    /// An index of an array, a vector or a matrix that is more than constants and counters of
    /// loops (appendix A, section 5). Without it only a constant of the shader (a uniform) may
    /// have such an index, and only in what the vertex function runs.
    /// </summary>
    public const string DynamicIndex = "gles-dynamic-index";

    /// <summary>Ddx, Ddy and Fwidth in GLSL ES 1.00: GL_OES_standard_derivatives.</summary>
    public const string GlesDerivatives = ShaderExtensions.GlesDerivatives;

    /// <summary>SampleLevel in a pixel function and SampleGrad in GLSL ES 1.00, of a Texture2D and a TextureCube: GL_EXT_shader_texture_lod.</summary>
    public const string GlesTextureLod = ShaderExtensions.GlesTextureLod;

    /// <summary>The depth a pixel function writes (SV_Depth) in GLSL ES 1.00: GL_EXT_frag_depth.</summary>
    public const string GlesFragDepth = ShaderExtensions.GlesFragDepth;

    /// <summary>More than one color a pixel function writes in GLSL ES 1.00: GL_EXT_draw_buffers.</summary>
    public const string GlesDrawBuffers = ShaderExtensions.GlesDrawBuffers;

    /// <summary>Texture3D in GLSL ES 1.00, with SampleLevel in a vertex function: GL_OES_texture_3D.</summary>
    public const string GlesTexture3D = ShaderExtensions.GlesTexture3D;

    /// <summary>SampleLevel in a pixel function and SampleGrad in GLSL 1.10 and 1.20: GL_ARB_shader_texture_lod.</summary>
    public const string OpenGLTextureLod = ShaderExtensions.OpenGLTextureLod;

    /// <summary>
    /// The operators on the bits of an integer, SV_VertexID, SV_InstanceID and Load in GLSL 1.10
    /// and 1.20: GL_EXT_gpu_shader4. Not its unsigned integers: the extension has no
    /// conversion between "unsigned int" and any other type (its issue 6 leaves that for
    /// later), so a cast of C# could not be written.
    /// </summary>
    public const string OpenGLGpuShader4 = ShaderExtensions.OpenGLGpuShader4;

    /// <summary>A geometry function in GLSL ES 3.10: GL_EXT_geometry_shader. GLSL ES 3.20 has geometry shaders always.</summary>
    public const string GlesGeometry = ShaderExtensions.GlesGeometry;

    /// <summary>A hull and a domain function in GLSL ES 3.10: GL_EXT_tessellation_shader. GLSL ES 3.20 has tessellation shaders always.</summary>
    public const string GlesTessellation = ShaderExtensions.GlesTessellation;

    /// <summary>A hull and a domain function in a shader for Vulkan: the feature tessellationShader of a device. OpenGL 4.0 and later tessellate always.</summary>
    public const string VulkanTessellation = "vulkan-tessellation";

    /// <summary>A mesh and an amplification function in a shader for Vulkan: the extension VK_EXT_mesh_shader of a device. OpenGL and OpenGL ES have none.</summary>
    public const string VulkanMeshShader = "vulkan-mesh-shader";

    /// <summary>A ray a function traces itself (RayQuery) in a shader for Vulkan: the extensions VK_KHR_ray_query and VK_KHR_acceleration_structure of a device. OpenGL and OpenGL ES trace no rays.</summary>
    public const string VulkanRayQuery = "vulkan-ray-query";

    /// <summary>The stages of ray tracing in a shader for Vulkan: the extensions VK_KHR_ray_tracing_pipeline and VK_KHR_acceleration_structure of a device. OpenGL and OpenGL ES trace no rays.</summary>
    public const string VulkanRayTracing = "vulkan-ray-tracing";

    /// <summary>A geometry function in a shader for Vulkan: the feature geometryShader of a device. OpenGL 3.2 and later run one always.</summary>
    public const string VulkanGeometry = "vulkan-geometry";

    /// <summary>double in a shader for Vulkan: the feature shaderFloat64 of a device. OpenGL 4.0 and later have doubles always.</summary>
    public const string VulkanDouble = "vulkan-double";

    /// <summary>A vertex, a hull, a domain or a geometry function that uses a buffer or a texture the shader writes, in a shader for Vulkan: the feature vertexPipelineStoresAndAtomics of a device.</summary>
    public const string VulkanVertexStores = "vulkan-vertex-stores";

    /// <summary>A pixel function that uses a buffer or a texture the shader writes, in a shader for Vulkan: the feature fragmentStoresAndAtomics of a device.</summary>
    public const string VulkanFragmentStores = "vulkan-fragment-stores";

    /// <summary>
    /// A vertex, a hull, a domain or a geometry function that uses a buffer of elements or a
    /// texture the shader writes, in a shader for OpenGL. It is no extension of OpenGL: the least
    /// a device may have of shader storage blocks and of image uniforms in those functions is 0
    /// (GL_MAX_VERTEX_SHADER_STORAGE_BLOCKS, GL_MAX_VERTEX_IMAGE_UNIFORMS and those of the other
    /// three stages), so a program asks the device.
    /// </summary>
    public const string OpenGLVertexStorage = "opengl-vertex-storage";

    private static readonly string[] Old = { "glsl-1.10", "glsl-1.20" };

    private const string GlesElsewhere = "GLSL ES has it without an extension from 3.00 on, and GLSL has it always";

    private const string OldElsewhere = "GLSL has it without an extension from 1.30 on";

    /// <summary>Every extension of the target, in the order they are listed in.</summary>
    public static IReadOnlyList<TargetExtension> All { get; } = new[]
    {
        new TargetExtension(DynamicLoop, "a 'for' loop that is not one counter, declared in its header with a constant, compared with a constant and stepped by a constant") { Standards = new[] { Es100 }, Elsewhere = ElsewhereText },
        new TargetExtension(WhileLoop, "'while' and 'do' loops") { Standards = new[] { Es100 }, Elsewhere = ElsewhereText },
        new TargetExtension(DynamicIndex, "an index of an array, a vector or a matrix that is made of more than constants and counters of 'for' loops") { Standards = new[] { Es100 }, Elsewhere = ElsewhereText },
        new TargetExtension(GlesDerivatives, "Ddx, Ddy and Fwidth, by GL_OES_standard_derivatives") { Standards = new[] { Es100 }, Elsewhere = GlesElsewhere },
        new TargetExtension(GlesTextureLod, "SampleLevel in a pixel function and SampleGrad, by GL_EXT_shader_texture_lod") { Standards = new[] { Es100 }, Elsewhere = "GLSL ES has it without an extension from 3.00 on, and the extension of GLSL 1.10 and 1.20 is opengl-texture-lod" },
        new TargetExtension(GlesFragDepth, "a pixel function that writes the depth (SV_Depth), by GL_EXT_frag_depth") { Standards = new[] { Es100 }, Elsewhere = GlesElsewhere },
        new TargetExtension(GlesDrawBuffers, "a pixel function that writes more than one color, by GL_EXT_draw_buffers") { Standards = new[] { Es100 }, Elsewhere = GlesElsewhere },
        new TargetExtension(GlesTexture3D, "Texture3D, by GL_OES_texture_3D") { Standards = new[] { Es100 }, Elsewhere = GlesElsewhere },
        new TargetExtension(GlesGeometry, "a geometry function ([Geometry]), by GL_EXT_geometry_shader") { Standards = new[] { "glsl-es-3.10" }, Apis = new[] { "gles" }, Elsewhere = "GLSL ES has geometry shaders without an extension from 3.20 on, and GLSL from 1.50 on" },
        new TargetExtension(GlesTessellation, "a hull function and a domain function ([Hull], [Domain]), by GL_EXT_tessellation_shader") { Standards = new[] { "glsl-es-3.10" }, Apis = new[] { "gles" }, Elsewhere = "GLSL ES has tessellation shaders without an extension from 3.20 on, and GLSL from 4.00 on" },
        new TargetExtension(OpenGLTextureLod, "SampleLevel in a pixel function and SampleGrad, by GL_ARB_shader_texture_lod") { Standards = Old, Elsewhere = OldElsewhere + ", and the extension of GLSL ES 1.00 is gles-texture-lod" },
        new TargetExtension(OpenGLGpuShader4, "the operators on the bits of an integer, SV_VertexID, SV_InstanceID and Load, by GL_EXT_gpu_shader4") { Standards = Old, Elsewhere = OldElsewhere + " (SV_InstanceID from 1.40 on), and GLSL ES from 3.00 on" },
        new TargetExtension(VulkanDouble, "'double', which a Vulkan device computes with only where it has the feature shaderFloat64") { Apis = new[] { "vulkan" }, Elsewhere = "OpenGL 4.0 and later compute with doubles always, and no version of OpenGL ES does" },
        new TargetExtension(VulkanGeometry, "a geometry function ([Geometry]), which a Vulkan device runs only where it has the feature geometryShader") { Apis = new[] { "vulkan" }, Elsewhere = "OpenGL 3.2 and later and OpenGL ES 3.2 run a geometry function always" },
        new TargetExtension(VulkanTessellation, "a hull function and a domain function ([Hull], [Domain]), which a Vulkan device runs only where it has the feature tessellationShader") { Apis = new[] { "vulkan" }, Elsewhere = "OpenGL 4.0 and later and OpenGL ES 3.2 run a hull and a domain function always" },
        new TargetExtension(VulkanMeshShader, "a mesh function and an amplification function ([Mesh], [Amplification]), which a Vulkan device runs only where it has the extension VK_EXT_mesh_shader") { Standards = MeshStandards, StandardsText = "glsl-4.50 and glsl-4.60", Apis = new[] { "vulkan" }, Elsewhere = "GLSL has mesh functions from 4.50 on and GLSL ES has none, and CS2X writes none for OpenGL and OpenGL ES" },
        new TargetExtension(VulkanRayQuery, "a ray a function traces itself (RayQuery, RaytracingAccelerationStructure), which a Vulkan device does only where it has the extensions VK_KHR_ray_query and VK_KHR_acceleration_structure") { Standards = new[] { "glsl-4.60" }, StandardsText = "glsl-4.60", Apis = new[] { "vulkan" }, Elsewhere = "GLSL has ray queries in 4.60 and GLSL ES has none, and OpenGL and OpenGL ES trace no rays" },
        new TargetExtension(VulkanRayTracing, "the stages of ray tracing ([RayGeneration], [Miss], [ClosestHit], [AnyHit], [Intersection], [Callable]), which a Vulkan device runs only where it has the extensions VK_KHR_ray_tracing_pipeline and VK_KHR_acceleration_structure") { Standards = new[] { "glsl-4.60" }, StandardsText = "glsl-4.60", Apis = new[] { "vulkan" }, Elsewhere = "GLSL has the stages of ray tracing in 4.60 and GLSL ES has none, and OpenGL and OpenGL ES trace no rays" },
        new TargetExtension(VulkanVertexStores, "a vertex, a hull, a domain or a geometry function that uses a buffer or a texture the shader writes, which a Vulkan device takes only where it has the feature vertexPipelineStoresAndAtomics") { Apis = new[] { "vulkan" }, Elsewhere = "the name for OpenGL is " + OpenGLVertexStorage + ", and OpenGL ES has none" },
        new TargetExtension(VulkanFragmentStores, "a pixel function that uses a buffer or a texture the shader writes, which a Vulkan device takes only where it has the feature fragmentStoresAndAtomics") { Apis = new[] { "vulkan" }, Elsewhere = "OpenGL 4.3 and later let a pixel function use them always, and OpenGL ES has no name for it" },
        new TargetExtension(OpenGLVertexStorage, "a vertex, a hull, a domain or a geometry function that uses a buffer of elements or a texture the shader writes, which an OpenGL device takes only where it has some for that function (GL_MAX_VERTEX_SHADER_STORAGE_BLOCKS, GL_MAX_VERTEX_IMAGE_UNIFORMS and those of the other stages may be 0)") { Apis = new[] { "opengl" }, Elsewhere = "the name for Vulkan is " + VulkanVertexStores + ", and OpenGL ES has none" },
    };

    private static string[] MeshStandards => new[] { "glsl-4.50", "glsl-4.60" };

    /// <summary>The extension of a name, or null.</summary>
    public static TargetExtension? Find(string name) => All.FirstOrDefault(each => string.Equals(each.Name, name, StringComparison.OrdinalIgnoreCase));

    /// <summary>How a message ends that refuses something for want of an extension: "..., or add '--target-extension x', ...".</summary>
    public static string Hint(string extension)
    {
        return $"add '{BuildSelection.ExtensionOption} {extension}', which builds it as it is, for the hardware that takes it.";
    }

    /// <summary>The same for something an extension of GLSL gives: the shader then asks for that extension.</summary>
    public static string HintWith(string extension, string glName)
    {
        return $"add '{BuildSelection.ExtensionOption} {extension}', which writes it with '#extension {glName} : require', for the hardware that has the extension.";
    }

    /// <summary>The same for a feature of a device that a shader does not ask for in its source.</summary>
    public static string HintFeature(string extension)
    {
        return $"add '{BuildSelection.ExtensionOption} {extension}', which builds it for the devices that have the feature: the program has to ask the device for it.";
    }
}

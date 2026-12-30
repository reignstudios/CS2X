using CS2X.Core.Targets;

namespace CS2X.Emitter.HLSL;

/// <summary>
/// The extensions of the target hlsl ("--target-extension"): what a build writes only when the
/// command line names it. They are the types of HLSL that a graphics API computes with only
/// on a device that has a feature for them: a shader with one of them is compiled by fxc and
/// dxc without a word, and then not created by a device without the feature. So a build has
/// such a type only when it asks for it (a decision of the owner: nothing optional is used
/// unless it is wanted), and the program has to ask the device before it loads the shader.
///
/// A feature has a name for each graphics API, because each API has its own question for it.
/// Nothing in the HLSL differs: the compiler notes the feature in what it writes.
///
/// The code analyzer reports none of this. The build does (<see cref="HlslShaderWriter"/>),
/// with the name of the extension.
/// </summary>
public static class HlslExtensions
{
    /// <summary>double for Direct3D 11 and 12: the feature "double precision float shader ops" of a device.</summary>
    public const string Direct3DDouble = "d3d-double";

    /// <summary>long and ulong for Direct3D 12: the feature "Int64ShaderOps" of a device.</summary>
    public const string Direct3DInt64 = "d3d-int64";

    /// <summary>double for Vulkan: the feature shaderFloat64 of a device.</summary>
    public const string VulkanDouble = "vulkan-double";

    /// <summary>long and ulong for Vulkan: the feature shaderInt64 of a device.</summary>
    public const string VulkanInt64 = "vulkan-int64";

    /// <summary>A geometry function for Vulkan: the feature geometryShader of a device. Direct3D 10 and later run one always.</summary>
    public const string VulkanGeometry = "vulkan-geometry";

    /// <summary>A hull and a domain function for Vulkan: the feature tessellationShader of a device. Direct3D 11 and later tessellate always.</summary>
    public const string VulkanTessellation = "vulkan-tessellation";

    /// <summary>A mesh and an amplification function for Direct3D 12: the mesh shaders of a device (MeshShaderTier).</summary>
    public const string Direct3DMeshShader = "d3d-mesh-shader";

    /// <summary>A mesh and an amplification function for Vulkan: the extension VK_EXT_mesh_shader of a device.</summary>
    public const string VulkanMeshShader = "vulkan-mesh-shader";

    /// <summary>The stages of ray tracing, and a ray a function traces itself (RayQuery), for Direct3D 12: DirectX Raytracing of a device (RaytracingTier: 1.0 for the stages, 1.1 for a ray query).</summary>
    public const string Direct3DRayTracing = "d3d-ray-tracing";

    /// <summary>The stages of ray tracing for Vulkan: the extensions VK_KHR_ray_tracing_pipeline and VK_KHR_acceleration_structure of a device.</summary>
    public const string VulkanRayTracing = "vulkan-ray-tracing";

    /// <summary>A ray a function traces itself (RayQuery) for Vulkan: the extensions VK_KHR_ray_query and VK_KHR_acceleration_structure of a device.</summary>
    public const string VulkanRayQuery = "vulkan-ray-query";

    /// <summary>The nodes of a work graph for Direct3D 12: the work graphs of a device (WorkGraphsTier).</summary>
    public const string Direct3DWorkGraphs = "d3d-work-graphs";

    /// <summary>A vertex, a hull, a domain or a geometry function that uses a buffer or a texture the shader writes, for Vulkan: the feature vertexPipelineStoresAndAtomics of a device. Direct3D 12 lets them write always.</summary>
    public const string VulkanVertexStores = "vulkan-vertex-stores";

    /// <summary>A pixel function that uses a buffer or a texture the shader writes, for Vulkan: the feature fragmentStoresAndAtomics of a device. Direct3D 11 and later let it write always.</summary>
    public const string VulkanFragmentStores = "vulkan-fragment-stores";

    private static string[] From(int major) => LanguageStandards.All.OfType<HlslStandard>().Where(each => each.Major >= major).Select(each => each.Name).ToArray();

    private static string[] FromVersion(int major, int minor) => LanguageStandards.All.OfType<HlslStandard>().Where(each => each.Major > major || (each.Major == major && each.Minor >= minor)).Select(each => each.Name).ToArray();

    /// <summary>Every extension of the target, in the order they are listed in.</summary>
    public static IReadOnlyList<TargetExtension> All { get; } = new[]
    {
        new TargetExtension(Direct3DDouble, "'double', which a Direct3D device computes with only where it has the feature for doubles (D3D11_FEATURE_DOUBLES, DoublePrecisionFloatShaderOps)")
        {
            Apis = new[] { "d3d" }, Standards = From(5), StandardsText = "hlsl-5.0 and later", Elsewhere = "HLSL has no double before 5.0, and the name for Vulkan is " + VulkanDouble
        },
        new TargetExtension(Direct3DInt64, "'long' and 'ulong', which a Direct3D 12 device computes with only where it has the feature Int64ShaderOps")
        {
            Apis = new[] { "d3d" }, Standards = From(6), StandardsText = "hlsl-6.0 and later", Elsewhere = "HLSL has no integer of 64 bits before 6.0, and the name for Vulkan is " + VulkanInt64
        },
        new TargetExtension(VulkanDouble, "'double', which a Vulkan device computes with only where it has the feature shaderFloat64")
        {
            Apis = new[] { "vulkan" }, Elsewhere = "the name for Direct3D is " + Direct3DDouble
        },
        new TargetExtension(VulkanInt64, "'long' and 'ulong', which a Vulkan device computes with only where it has the feature shaderInt64")
        {
            Apis = new[] { "vulkan" }, Elsewhere = "the name for Direct3D is " + Direct3DInt64
        },
        new TargetExtension(VulkanGeometry, "a geometry function ([Geometry]), which a Vulkan device runs only where it has the feature geometryShader")
        {
            Apis = new[] { "vulkan" }, Elsewhere = "Direct3D 10 and later run a geometry function always"
        },
        new TargetExtension(VulkanTessellation, "a hull function and a domain function ([Hull], [Domain]), which a Vulkan device runs only where it has the feature tessellationShader")
        {
            Apis = new[] { "vulkan" }, Elsewhere = "Direct3D 11 and later run a hull and a domain function always"
        },
        new TargetExtension(Direct3DMeshShader, "a mesh function and an amplification function ([Mesh], [Amplification]), which a Direct3D 12 device runs only where it has mesh shaders (MeshShaderTier)")
        {
            Apis = new[] { "d3d" }, Standards = FromVersion(6, 5), StandardsText = "hlsl-6.5 and later", Elsewhere = "HLSL has no mesh function before 6.5, and the name for Vulkan is " + VulkanMeshShader
        },
        new TargetExtension(VulkanMeshShader, "a mesh function and an amplification function ([Mesh], [Amplification]), which a Vulkan device runs only where it has the extension VK_EXT_mesh_shader")
        {
            Apis = new[] { "vulkan" }, Standards = FromVersion(6, 5), StandardsText = "hlsl-6.5 and later", Elsewhere = "HLSL has no mesh function before 6.5, and the name for Direct3D is " + Direct3DMeshShader
        },
        new TargetExtension(Direct3DRayTracing, "the stages of ray tracing ([RayGeneration], [Miss], [ClosestHit], [AnyHit], [Intersection], [Callable]) and, from hlsl-6.5 on, a ray a function traces itself (RayQuery), which a Direct3D 12 device does only where it has DirectX Raytracing (RaytracingTier: 1.0 for the stages, 1.1 for a ray query)")
        {
            Apis = new[] { "d3d" }, Standards = FromVersion(6, 3), StandardsText = "hlsl-6.3 and later", Elsewhere = "HLSL traces no rays before 6.3, and the names for Vulkan are " + VulkanRayTracing + " and " + VulkanRayQuery
        },
        new TargetExtension(VulkanRayQuery, "a ray a function traces itself (RayQuery, from hlsl-6.5 on), and every scene of the stages of ray tracing, in whose SPIR-V dxc names ray queries; a Vulkan device takes either only where it has the extensions VK_KHR_ray_query and VK_KHR_acceleration_structure")
        {
            Apis = new[] { "vulkan" }, Standards = FromVersion(6, 3), StandardsText = "hlsl-6.3 and later", Elsewhere = "HLSL traces no rays before 6.3, and the name for Direct3D is " + Direct3DRayTracing
        },
        new TargetExtension(VulkanRayTracing, "the stages of ray tracing ([RayGeneration], [Miss], [ClosestHit], [AnyHit], [Intersection], [Callable]), which a Vulkan device runs only where it has the extensions VK_KHR_ray_tracing_pipeline and VK_KHR_acceleration_structure")
        {
            Apis = new[] { "vulkan" }, Standards = FromVersion(6, 3), StandardsText = "hlsl-6.3 and later", Elsewhere = "HLSL has no stages of ray tracing before 6.3, and the name for Direct3D is " + Direct3DRayTracing
        },
        new TargetExtension(Direct3DWorkGraphs, "the nodes of a work graph ([Node]), which a Direct3D 12 device runs only where it has work graphs (WorkGraphsTier)")
        {
            Apis = new[] { "d3d" }, Standards = FromVersion(6, 8), StandardsText = "hlsl-6.8 and later", Elsewhere = "HLSL has no work graphs before 6.8, and Vulkan has none"
        },
        new TargetExtension(VulkanVertexStores, "a vertex, a hull, a domain or a geometry function that uses a buffer or a texture the shader writes, which a Vulkan device takes only where it has the feature vertexPipelineStoresAndAtomics")
        {
            Apis = new[] { "vulkan" }, Elsewhere = "Direct3D 12 lets those functions write always, and Direct3D 11 never"
        },
        new TargetExtension(VulkanFragmentStores, "a pixel function that uses a buffer or a texture the shader writes, which a Vulkan device takes only where it has the feature fragmentStoresAndAtomics")
        {
            Apis = new[] { "vulkan" }, Elsewhere = "Direct3D 11 and later let a pixel function write always"
        }
    };

    /// <summary>The extension of a name, or null.</summary>
    public static TargetExtension? Find(string name) => All.FirstOrDefault(each => string.Equals(each.Name, name, StringComparison.OrdinalIgnoreCase));

    /// <summary>How a message ends that refuses a type for want of an extension.</summary>
    public static string Hint(string extension)
    {
        return $"add '{BuildSelection.ExtensionOption} {extension}', which builds it for the devices that have the feature: the program has to ask the device for it.";
    }
}

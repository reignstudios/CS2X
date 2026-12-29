using CS2X.Core.Platforms;
using CS2X.Core.Targets;

namespace CS2X.Emitter.HLSL;

/// <summary>
/// What follows from the version of HLSL a shader is written for. The standard has only
/// the version (<see cref="HlslStandard"/>); what the language of that version has is known here.
/// </summary>
public sealed class HlslVersion
{
    /// <param name="platform">The version of the shader.</param>
    /// <param name="vertex">The version of its vertex function where it is another ("cs2x --arch-vs"), or null.</param>
    /// <param name="pixel">The version of its pixel function where it is another ("cs2x --arch-ps"), or null.</param>
    public HlslVersion(HlslStandard platform, HlslStandard? vertex = null, HlslStandard? pixel = null)
    {
        VertexStandard = vertex ?? platform;
        PixelStandard = pixel ?? platform;
        // What both functions have is the lower of the two.
        Standard = vertex == null && pixel == null ? platform : VertexStandard.IsAtLeast(PixelStandard) ? PixelStandard : VertexStandard;
        Major = Standard.Major;
        Minor = Standard.Minor;
    }

    /// <summary>The version of the shader: the one of both functions, or the lower one where they differ, which is what both have.</summary>
    public HlslStandard Standard { get; }

    /// <summary>The version the vertex function is written and compiled for.</summary>
    public HlslStandard VertexStandard { get; }

    /// <summary>The version the pixel function is written and compiled for.</summary>
    public HlslStandard PixelStandard { get; }

    /// <summary>
    /// Whether the two functions are built for different versions ("cs2x --arch-vs hlsl-3.0
    /// --arch-ps hlsl-2.0"), which Direct3D 9 alone runs. They differ only in what each may
    /// call and in the profile it is compiled for: every version before HLSL 4.0 is written
    /// the same way.
    /// </summary>
    public bool IsMixed => VertexStandard.Name != PixelStandard.Name;

    /// <summary>"5.0", and "3.0 in the vertex function and 2.0 in the pixel function" for different versions.</summary>
    public string Words => IsMixed ? $"{VertexStandard.Version} in the vertex function and {PixelStandard.Version} in the pixel function" : Name;
    public int Major { get; }
    public int Minor { get; }

    public bool IsAtLeast(int major, int minor) => Major > major || (Major == major && Minor >= minor);

    /// <summary>"5.0".</summary>
    public string Name => Standard.Version;

    /// <summary>
    /// HLSL 4.0 and later: constant buffers, textures apart from samplers, system-value
    /// semantics (SV_Position, SV_Target). Before it a constant is set by register, a texture
    /// is its sampler, and the semantics are those of Direct3D 9 (POSITION, COLOR).
    /// </summary>
    public bool HasConstantBuffers => Major >= 4;

    /// <summary>HLSL 4.0 and later has a switch over an integer. Before it a switch is written as a chain of tests.</summary>
    public bool HasSwitch => Major >= 4;

    /// <summary>
    /// The profile the vertex function is compiled for. Every HLSL 1.x has the vertex shaders
    /// of 1.1: Direct3D 8 changed only its pixel shaders from 1.1 to 1.4.
    /// </summary>
    public string VertexProfile => ProfileOf(VertexStandard, vertex: true);

    /// <summary>The profile the pixel function is compiled for.</summary>
    public string PixelProfile => ProfileOf(PixelStandard, vertex: false);

    /// <summary>The profile the geometry function is compiled for: gs_4_0. HLSL 4.0 is the first with one.</summary>
    public string GeometryProfile => $"gs_{Standard.Major}_{Standard.Minor}";

    /// <summary>The profile the hull function is compiled for: hs_5_0. HLSL 5.0 is the first with one.</summary>
    public string HullProfile => $"hs_{Standard.Major}_{Standard.Minor}";

    /// <summary>The profile the domain function is compiled for: ds_5_0. HLSL 5.0 is the first with one.</summary>
    public string DomainProfile => $"ds_{Standard.Major}_{Standard.Minor}";

    /// <summary>The profile the mesh function is compiled for: ms_6_5. HLSL 6.5 is the first with one.</summary>
    public string MeshProfile => $"ms_{Standard.Major}_{Standard.Minor}";

    /// <summary>The profile the amplification function is compiled for: as_6_5. HLSL 6.5 is the first with one.</summary>
    public string AmplificationProfile => $"as_{Standard.Major}_{Standard.Minor}";

    /// <summary>The profile the compute function is compiled for: cs_5_0. HLSL 5.0 is the first with one.</summary>
    public string ComputeProfile => $"cs_{Standard.Major}_{Standard.Minor}";

    /// <summary>The profile of a library, which is what a shader with the stages of ray tracing is compiled as: "lib_6_3".</summary>
    public string LibraryProfile => $"lib_{Standard.Major}_{Standard.Minor}";

    /// <summary>
    /// The profile of a stage in a version: vs_5_0, ps_5_0. Every HLSL 1.x has the vertex
    /// shaders of 1.1. HLSL 2.a is vs_2_a and ps_2_a; HLSL 2.b is ps_2_b with vs_2_0, because
    /// no compiler has a vs_2_b.
    /// </summary>
    public static string ProfileOf(HlslStandard standard, bool vertex)
    {
        if (vertex && standard.Major == 1) return "vs_1_1";
        if (standard.Letter.Length > 0 && !(vertex && standard.Letter == "b")) return $"{(vertex ? "vs" : "ps")}_{standard.Major}_{standard.Letter}";
        return $"{(vertex ? "vs" : "ps")}_{standard.Major}_{standard.Minor}";
    }

    /// <summary>HLSL 6.0 and later is compiled by dxc; every version before it by fxc.</summary>
    public bool UsesDxc => Major >= 6;

    /// <summary>
    /// Whether the value a constant starts with is written in the HLSL ("float Density = 0.5;").
    /// fxc keeps it as the default of the constant. dxc ignores it and warns, so HLSL 6.0 has
    /// the declaration alone; the metadata has the value for every version, and a program sets
    /// it from there.
    /// </summary>
    public bool HasConstantInitializers => !UsesDxc;

    /// <summary>
    /// The pixel shaders of HLSL 1.1 to 1.4, which only the fxc of the DirectX SDK of June 2010
    /// still compiles (fxc /LD). Their vertex shaders are compiled by the fxc of the Windows SDK.
    /// </summary>
    public bool HasLegacyPixelShaders => PixelStandard.Major == 1;
}

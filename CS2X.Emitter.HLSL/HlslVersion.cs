using CS2X.Core.Platforms;
using CS2X.Core.Targets;

namespace CS2X.Emitter.HLSL;

/// <summary>
/// What follows from the version of HLSL a shader is written for. The standard has only
/// the version (<see cref="HlslStandard"/>); what the language of that version has is known here.
/// </summary>
public sealed class HlslVersion
{
    public HlslVersion(HlslStandard platform)
    {
        Standard = platform;
        Major = platform.Major;
        Minor = platform.Minor;
    }

    public HlslStandard Standard { get; }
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
    public string VertexProfile => Major == 1 ? "vs_1_1" : $"vs_{Major}_{Minor}";

    /// <summary>The profile the pixel function is compiled for.</summary>
    public string PixelProfile => $"ps_{Major}_{Minor}";

    /// <summary>HLSL 6.0 is compiled by dxc; every version before it by fxc.</summary>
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
    public bool HasLegacyPixelShaders => Major == 1;
}

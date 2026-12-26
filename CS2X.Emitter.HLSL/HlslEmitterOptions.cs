using CS2X.Core.Platforms;
using CS2X.Core.Targets;

namespace CS2X.Emitter.HLSL;

/// <summary>Which compiler compiles the stages of a shader ("cs2x --compiler").</summary>
public enum HlslCompilerChoice
{
    /// <summary>The compiler of the version: fxc up to HLSL 5.1, dxc for HLSL 6.0.</summary>
    Auto,

    /// <summary>fxc, which compiles HLSL 1.1 to 5.1.</summary>
    Fxc,

    /// <summary>dxc, which compiles HLSL 6.0.</summary>
    Dxc
}

public sealed class HlslEmitterOptions
{
    /// <summary>
    /// The platform the shaders are built for ("cs2x --platform"): a system, or "hosted" for any
    /// system. Null means the machine that builds (<see cref="PlatformCatalog.Host"/>), as for
    /// the C target. Nothing of a shader depends on it so far.
    /// </summary>
    public Platform? Platform { get; set; }

    /// <summary>
    /// The version of HLSL the shaders are written for ("cs2x --arch hlsl-3.0"). Null means the one of the
    /// HLSL target (<see cref="HlslCompiler.DefaultStandard"/>): HLSL 5.0.
    /// </summary>
    public HlslStandard? Standard { get; set; }

    /// <summary>
    /// The graphics API the shaders are compiled for ("cs2x --target d3d"). Null means the one
    /// of the HLSL target (<see cref="HlslCompiler.DefaultGraphicsApi"/>): Direct3D, the only one
    /// that is built so far, so nothing of a shader depends on it yet.
    /// </summary>
    public GraphicsApi? Api { get; set; }

    /// <summary>The compiler that compiles the stages ("cs2x --compiler fxc" or "dxc").</summary>
    public HlslCompilerChoice Compiler { get; set; } = HlslCompilerChoice.Auto;

    /// <summary>
    /// A debug build ("cs2x --debug"): the stages are compiled without optimization and with
    /// debug information. The HLSL that is written is the same.
    /// </summary>
    public bool Debug { get; set; }
}

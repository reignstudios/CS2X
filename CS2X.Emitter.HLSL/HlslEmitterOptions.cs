using CS2X.Core.Platforms;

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
    /// The version of HLSL the shaders are written for ("cs2x --platform"). Null means the
    /// default platform of the HLSL target (<see cref="HlslCompiler.DefaultPlatform"/>): HLSL 5.0.
    /// </summary>
    public Platform? Platform { get; set; }

    /// <summary>The compiler that compiles the stages ("cs2x --compiler fxc" or "dxc").</summary>
    public HlslCompilerChoice Compiler { get; set; } = HlslCompilerChoice.Auto;

    /// <summary>
    /// A debug build ("cs2x --debug"): the stages are compiled without optimization and with
    /// debug information. The HLSL that is written is the same.
    /// </summary>
    public bool Debug { get; set; }
}

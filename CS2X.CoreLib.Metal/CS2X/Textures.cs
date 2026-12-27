// Written by Generate.ps1. Do not edit: change the script and run it.

namespace CS2X
{
    // Textures and samplers are written as they are in CS2X.CoreLib.HLSL: a texture, and a
    // sampler that says how it is read. A field of a shader with one of these types is a texture
    // or a sampler the program is given. MSL has both as well: a texture is read with its
    // function "sample", which takes the sampler, and one texel is read with "read". How a
    // texture is read beside its place (a level, a bias, slopes) is an argument of its own in
    // MSL: "level(2.0f)", "bias(0.5f)", "gradient2d(dx, dy)".

    /// <summary>How a texture is read: filtering and addressing.</summary>
    [Native("sampler")]
    public struct SamplerState
    {
    }

    /// <summary>In MSL a texture2d&lt;float&gt;.</summary>
    [Native("texture2d<float>")]
    public struct Texture2D
    {
#if CS2X_METAL
        [Native("$t.sample($1, $2)")] public extern Float4 Sample(SamplerState sampler, Float2 location);
#else
        public Float4 Sample(SamplerState sampler, Float2 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_METAL
        [Native("$t.sample($1, $2, level($3))")] public extern Float4 SampleLevel(SamplerState sampler, Float2 location, float lod);
#else
        public Float4 SampleLevel(SamplerState sampler, Float2 location, float lod) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_METAL
        [Native("$t.sample($1, $2, bias($3))")] public extern Float4 SampleBias(SamplerState sampler, Float2 location, float bias);
#else
        public Float4 SampleBias(SamplerState sampler, Float2 location, float bias) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_METAL
        [Native("$t.sample($1, $2, gradient2d($3, $4))")] public extern Float4 SampleGrad(SamplerState sampler, Float2 location, Float2 ddx, Float2 ddy);
#else
        public Float4 SampleGrad(SamplerState sampler, Float2 location, Float2 ddx, Float2 ddy) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif

        /// <summary>Reads one texel without a sampler: x, y and the mip level.</summary>
#if CS2X_METAL
        [Native("$t.read(uint2($1.xy), uint($1.z))")] public extern Float4 Load(Int3 location);
#else
        public Float4 Load(Int3 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
    }

    /// <summary>In MSL a texture3d&lt;float&gt;.</summary>
    [Native("texture3d<float>")]
    public struct Texture3D
    {
#if CS2X_METAL
        [Native("$t.sample($1, $2)")] public extern Float4 Sample(SamplerState sampler, Float3 location);
#else
        public Float4 Sample(SamplerState sampler, Float3 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_METAL
        [Native("$t.sample($1, $2, level($3))")] public extern Float4 SampleLevel(SamplerState sampler, Float3 location, float lod);
#else
        public Float4 SampleLevel(SamplerState sampler, Float3 location, float lod) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_METAL
        [Native("$t.sample($1, $2, bias($3))")] public extern Float4 SampleBias(SamplerState sampler, Float3 location, float bias);
#else
        public Float4 SampleBias(SamplerState sampler, Float3 location, float bias) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_METAL
        [Native("$t.sample($1, $2, gradient3d($3, $4))")] public extern Float4 SampleGrad(SamplerState sampler, Float3 location, Float3 ddx, Float3 ddy);
#else
        public Float4 SampleGrad(SamplerState sampler, Float3 location, Float3 ddx, Float3 ddy) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif

        /// <summary>Reads one texel without a sampler: x, y, z and the mip level.</summary>
#if CS2X_METAL
        [Native("$t.read(uint3($1.xyz), uint($1.w))")] public extern Float4 Load(Int4 location);
#else
        public Float4 Load(Int4 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
    }

    /// <summary>Textures of one size that are one texture: in MSL a texture2d_array&lt;float&gt;. The place that is read is x, y and the number of the texture.</summary>
    [Native("texture2d_array<float>")]
    public struct Texture2DArray
    {
#if CS2X_METAL
        [Native("$t.sample($1, $2.xy, uint(max(rint($2.z), 0.0f)))")] public extern Float4 Sample(SamplerState sampler, Float3 location);
#else
        public Float4 Sample(SamplerState sampler, Float3 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_METAL
        [Native("$t.sample($1, $2.xy, uint(max(rint($2.z), 0.0f)), level($3))")] public extern Float4 SampleLevel(SamplerState sampler, Float3 location, float lod);
#else
        public Float4 SampleLevel(SamplerState sampler, Float3 location, float lod) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_METAL
        [Native("$t.sample($1, $2.xy, uint(max(rint($2.z), 0.0f)), bias($3))")] public extern Float4 SampleBias(SamplerState sampler, Float3 location, float bias);
#else
        public Float4 SampleBias(SamplerState sampler, Float3 location, float bias) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif

        /// <summary>The slopes are those of x and y: the number of the texture has none.</summary>
#if CS2X_METAL
        [Native("$t.sample($1, $2.xy, uint(max(rint($2.z), 0.0f)), gradient2d($3, $4))")] public extern Float4 SampleGrad(SamplerState sampler, Float3 location, Float2 ddx, Float2 ddy);
#else
        public Float4 SampleGrad(SamplerState sampler, Float3 location, Float2 ddx, Float2 ddy) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif

        /// <summary>Reads one texel without a sampler: x, y, the number of the texture and the mip level.</summary>
#if CS2X_METAL
        [Native("$t.read(uint2($1.xy), uint($1.z), uint($1.w))")] public extern Float4 Load(Int4 location);
#else
        public Float4 Load(Int4 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
    }

    /// <summary>In MSL a texturecube&lt;float&gt;.</summary>
    [Native("texturecube<float>")]
    public struct TextureCube
    {
#if CS2X_METAL
        [Native("$t.sample($1, $2)")] public extern Float4 Sample(SamplerState sampler, Float3 location);
#else
        public Float4 Sample(SamplerState sampler, Float3 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_METAL
        [Native("$t.sample($1, $2, level($3))")] public extern Float4 SampleLevel(SamplerState sampler, Float3 location, float lod);
#else
        public Float4 SampleLevel(SamplerState sampler, Float3 location, float lod) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_METAL
        [Native("$t.sample($1, $2, bias($3))")] public extern Float4 SampleBias(SamplerState sampler, Float3 location, float bias);
#else
        public Float4 SampleBias(SamplerState sampler, Float3 location, float bias) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_METAL
        [Native("$t.sample($1, $2, gradientcube($3, $4))")] public extern Float4 SampleGrad(SamplerState sampler, Float3 location, Float3 ddx, Float3 ddy);
#else
        public Float4 SampleGrad(SamplerState sampler, Float3 location, Float3 ddx, Float3 ddy) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
    }
}

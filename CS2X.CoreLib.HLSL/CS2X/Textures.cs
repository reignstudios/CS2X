namespace CS2X
{
    // Textures and samplers are written as HLSL 4.0 and later has them: a texture, and a sampler
    // that says how it is read. A field of a shader with one of these types is a texture or a
    // sampler the program is given. HLSL before 4.0 has one sampler for each texture: there the
    // emitter writes the texture as that sampler (sampler2D) and the read as tex2D, and the
    // sampler field is only a name in the metadata.

    /// <summary>How a texture is read: filtering and addressing. The HLSL type SamplerState.</summary>
    [Native("SamplerState")]
    public struct SamplerState
    {
    }

    /// <summary>The HLSL type Texture2D.</summary>
    [Native("Texture2D")]
    public struct Texture2D
    {
#if CS2X_HLSL
        [Native("Sample")] public extern Float4 Sample(SamplerState sampler, Float2 location);
#else
        public Float4 Sample(SamplerState sampler, Float2 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_HLSL
        [Native("SampleLevel"), ShaderModel(3, 0)] public extern Float4 SampleLevel(SamplerState sampler, Float2 location, float lod);
#else
        public Float4 SampleLevel(SamplerState sampler, Float2 location, float lod) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_HLSL
        [Native("SampleBias")] public extern Float4 SampleBias(SamplerState sampler, Float2 location, float bias);
#else
        public Float4 SampleBias(SamplerState sampler, Float2 location, float bias) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_HLSL
        [Native("SampleGrad"), PixelShaderModel(2, 0, "a"), VertexShaderModel(4, 0)] public extern Float4 SampleGrad(SamplerState sampler, Float2 location, Float2 ddx, Float2 ddy);
#else
        public Float4 SampleGrad(SamplerState sampler, Float2 location, Float2 ddx, Float2 ddy) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif

        /// <summary>Reads one texel without a sampler: x, y and the mip level.</summary>
#if CS2X_HLSL
        [Native("Load"), ShaderModel(4, 0)] public extern Float4 Load(Int3 location);
#else
        public Float4 Load(Int3 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
    }

    /// <summary>The HLSL type Texture3D.</summary>
    [Native("Texture3D")]
    public struct Texture3D
    {
#if CS2X_HLSL
        [Native("Sample")] public extern Float4 Sample(SamplerState sampler, Float3 location);
#else
        public Float4 Sample(SamplerState sampler, Float3 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_HLSL
        [Native("SampleLevel"), ShaderModel(3, 0)] public extern Float4 SampleLevel(SamplerState sampler, Float3 location, float lod);
#else
        public Float4 SampleLevel(SamplerState sampler, Float3 location, float lod) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_HLSL
        [Native("SampleBias")] public extern Float4 SampleBias(SamplerState sampler, Float3 location, float bias);
#else
        public Float4 SampleBias(SamplerState sampler, Float3 location, float bias) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_HLSL
        [Native("SampleGrad"), PixelShaderModel(2, 0, "a"), VertexShaderModel(4, 0)] public extern Float4 SampleGrad(SamplerState sampler, Float3 location, Float3 ddx, Float3 ddy);
#else
        public Float4 SampleGrad(SamplerState sampler, Float3 location, Float3 ddx, Float3 ddy) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif

        /// <summary>Reads one texel without a sampler: x, y, z and the mip level.</summary>
#if CS2X_HLSL
        [Native("Load"), ShaderModel(4, 0)] public extern Float4 Load(Int4 location);
#else
        public Float4 Load(Int4 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
    }

    /// <summary>
    /// The HLSL type Texture2DArray, which HLSL has from 4.0 on: textures of one size that are
    /// one texture. The place that is read is x, y and the number of the texture.
    /// </summary>
    [Native("Texture2DArray"), ShaderModel(4, 0)]
    public struct Texture2DArray
    {
#if CS2X_HLSL
        [Native("Sample")] public extern Float4 Sample(SamplerState sampler, Float3 location);
#else
        public Float4 Sample(SamplerState sampler, Float3 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_HLSL
        [Native("SampleLevel")] public extern Float4 SampleLevel(SamplerState sampler, Float3 location, float lod);
#else
        public Float4 SampleLevel(SamplerState sampler, Float3 location, float lod) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_HLSL
        [Native("SampleBias")] public extern Float4 SampleBias(SamplerState sampler, Float3 location, float bias);
#else
        public Float4 SampleBias(SamplerState sampler, Float3 location, float bias) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif

        /// <summary>The slopes are those of x and y: the number of the texture has none.</summary>
#if CS2X_HLSL
        [Native("SampleGrad")] public extern Float4 SampleGrad(SamplerState sampler, Float3 location, Float2 ddx, Float2 ddy);
#else
        public Float4 SampleGrad(SamplerState sampler, Float3 location, Float2 ddx, Float2 ddy) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif

        /// <summary>Reads one texel without a sampler: x, y, the number of the texture and the mip level.</summary>
#if CS2X_HLSL
        [Native("Load")] public extern Float4 Load(Int4 location);
#else
        public Float4 Load(Int4 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
    }

    /// <summary>The HLSL type TextureCube.</summary>
    [Native("TextureCube")]
    public struct TextureCube
    {
#if CS2X_HLSL
        [Native("Sample")] public extern Float4 Sample(SamplerState sampler, Float3 location);
#else
        public Float4 Sample(SamplerState sampler, Float3 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_HLSL
        [Native("SampleLevel"), ShaderModel(3, 0)] public extern Float4 SampleLevel(SamplerState sampler, Float3 location, float lod);
#else
        public Float4 SampleLevel(SamplerState sampler, Float3 location, float lod) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_HLSL
        [Native("SampleBias")] public extern Float4 SampleBias(SamplerState sampler, Float3 location, float bias);
#else
        public Float4 SampleBias(SamplerState sampler, Float3 location, float bias) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_HLSL
        [Native("SampleGrad"), PixelShaderModel(2, 0, "a"), VertexShaderModel(4, 0)] public extern Float4 SampleGrad(SamplerState sampler, Float3 location, Float3 ddx, Float3 ddy);
#else
        public Float4 SampleGrad(SamplerState sampler, Float3 location, Float3 ddx, Float3 ddy) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
    }
}

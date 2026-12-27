namespace CS2X
{
    // Textures and samplers are written as they are in CS2X.CoreLib.HLSL: a texture, and a
    // sampler that says how it is read. A field of a shader with one of these types is a texture
    // or a sampler the program is given. GLSL for OpenGL has one thing for both, a sampler2D: there
    // the emitter writes the texture as that, and the sampler field is only a name in the
    // metadata, which says which texture it belongs to. GLSL for Vulkan has both apart
    // (texture2D and sampler).
    //
    // GLSL has one function for every kind of texture from 1.30 on, and GLSL ES from 3.00 on
    // ("texture"). Before them each kind has its own ("texture2D", "textureCube"), and a pixel
    // function reads neither a level it names nor with slopes it gives, nor one texel by its
    // number; a texture of layers is not there, and GLSL ES 1.00 has none of three dimensions.
    // Some of that an extension of the target gives those versions ([GlslExtension]).

    /// <summary>How a texture is read: filtering and addressing.</summary>
    [Native("sampler")]
    public struct SamplerState
    {
    }

    /// <summary>In GLSL a sampler2D.</summary>
    [Native("sampler2D")]
    public struct Texture2D
    {
#if CS2X_GLSL
        [Native("texture($s, $2)"), NativeBefore(130, 300, "texture2D($s, $2)")] public extern Float4 Sample(SamplerState sampler, Float2 location);
#else
        public Float4 Sample(SamplerState sampler, Float2 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_GLSL
        [Native("textureLod($s, $2, $3)"), GlslVersion(130, 300), GlslExtension("gles-texture-lod"), GlslExtension("opengl-texture-lod")] public extern Float4 SampleLevel(SamplerState sampler, Float2 location, float lod);
#else
        public Float4 SampleLevel(SamplerState sampler, Float2 location, float lod) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_GLSL
        [Native("texture($s, $2, $3)"), NativeBefore(130, 300, "texture2D($s, $2, $3)")] public extern Float4 SampleBias(SamplerState sampler, Float2 location, float bias);
#else
        public Float4 SampleBias(SamplerState sampler, Float2 location, float bias) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_GLSL
        [Native("textureGrad($s, $2, $3, $4)"), GlslVersion(130, 300), GlslExtension("gles-texture-lod"), GlslExtension("opengl-texture-lod")] public extern Float4 SampleGrad(SamplerState sampler, Float2 location, Float2 ddx, Float2 ddy);
#else
        public Float4 SampleGrad(SamplerState sampler, Float2 location, Float2 ddx, Float2 ddy) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif

        /// <summary>Reads one texel without a sampler: x, y and the mip level.</summary>
#if CS2X_GLSL
        [Native("texelFetch($t, $1.xy, $1.z)"), GlslVersion(130, 300), GlslExtension("opengl-gpu-shader4")] public extern Float4 Load(Int3 location);
#else
        public Float4 Load(Int3 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
    }

    /// <summary>In GLSL a sampler3D. GLSL ES has it from 3.00 on.</summary>
    [Native("sampler3D"), GlslVersion(110, 300), GlslExtension("gles-texture-3d")]
    public struct Texture3D
    {
#if CS2X_GLSL
        [Native("texture($s, $2)"), NativeBefore(130, 300, "texture3D($s, $2)")] public extern Float4 Sample(SamplerState sampler, Float3 location);
#else
        public Float4 Sample(SamplerState sampler, Float3 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_GLSL
        [Native("textureLod($s, $2, $3)"), GlslVersion(130, 300), GlslExtension("gles-texture-3d"), GlslExtension("opengl-texture-lod")] public extern Float4 SampleLevel(SamplerState sampler, Float3 location, float lod);
#else
        public Float4 SampleLevel(SamplerState sampler, Float3 location, float lod) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_GLSL
        [Native("texture($s, $2, $3)"), NativeBefore(130, 300, "texture3D($s, $2, $3)")] public extern Float4 SampleBias(SamplerState sampler, Float3 location, float bias);
#else
        public Float4 SampleBias(SamplerState sampler, Float3 location, float bias) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_GLSL
        [Native("textureGrad($s, $2, $3, $4)"), GlslVersion(130, 300), GlslExtension("opengl-texture-lod")] public extern Float4 SampleGrad(SamplerState sampler, Float3 location, Float3 ddx, Float3 ddy);
#else
        public Float4 SampleGrad(SamplerState sampler, Float3 location, Float3 ddx, Float3 ddy) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif

        /// <summary>Reads one texel without a sampler: x, y, z and the mip level.</summary>
#if CS2X_GLSL
        [Native("texelFetch($t, $1.xyz, $1.w)"), GlslVersion(130, 300), GlslExtension("opengl-gpu-shader4")] public extern Float4 Load(Int4 location);
#else
        public Float4 Load(Int4 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
    }

    /// <summary>
    /// Textures of one size that are one texture: in GLSL a sampler2DArray. The place that is
    /// read is x, y and the number of the texture. It is of GLSL 1.30 and GLSL ES 3.00.
    /// </summary>
    [Native("sampler2DArray"), GlslVersion(130, 300)]
    public struct Texture2DArray
    {
#if CS2X_GLSL
        [Native("texture($s, $2)")] public extern Float4 Sample(SamplerState sampler, Float3 location);
#else
        public Float4 Sample(SamplerState sampler, Float3 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_GLSL
        [Native("textureLod($s, $2, $3)"), GlslVersion(130, 300)] public extern Float4 SampleLevel(SamplerState sampler, Float3 location, float lod);
#else
        public Float4 SampleLevel(SamplerState sampler, Float3 location, float lod) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_GLSL
        [Native("texture($s, $2, $3)")] public extern Float4 SampleBias(SamplerState sampler, Float3 location, float bias);
#else
        public Float4 SampleBias(SamplerState sampler, Float3 location, float bias) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif

        /// <summary>The slopes are those of x and y: the number of the texture has none.</summary>
#if CS2X_GLSL
        [Native("textureGrad($s, $2, $3, $4)"), GlslVersion(130, 300)] public extern Float4 SampleGrad(SamplerState sampler, Float3 location, Float2 ddx, Float2 ddy);
#else
        public Float4 SampleGrad(SamplerState sampler, Float3 location, Float2 ddx, Float2 ddy) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif

        /// <summary>Reads one texel without a sampler: x, y, the number of the texture and the mip level.</summary>
#if CS2X_GLSL
        [Native("texelFetch($t, $1.xyz, $1.w)"), GlslVersion(130, 300)] public extern Float4 Load(Int4 location);
#else
        public Float4 Load(Int4 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
    }

    /// <summary>In GLSL a samplerCube.</summary>
    [Native("samplerCube")]
    public struct TextureCube
    {
#if CS2X_GLSL
        [Native("texture($s, $2)"), NativeBefore(130, 300, "textureCube($s, $2)")] public extern Float4 Sample(SamplerState sampler, Float3 location);
#else
        public Float4 Sample(SamplerState sampler, Float3 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_GLSL
        [Native("textureLod($s, $2, $3)"), GlslVersion(130, 300), GlslExtension("gles-texture-lod"), GlslExtension("opengl-texture-lod")] public extern Float4 SampleLevel(SamplerState sampler, Float3 location, float lod);
#else
        public Float4 SampleLevel(SamplerState sampler, Float3 location, float lod) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_GLSL
        [Native("texture($s, $2, $3)"), NativeBefore(130, 300, "textureCube($s, $2, $3)")] public extern Float4 SampleBias(SamplerState sampler, Float3 location, float bias);
#else
        public Float4 SampleBias(SamplerState sampler, Float3 location, float bias) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_GLSL
        [Native("textureGrad($s, $2, $3, $4)"), GlslVersion(130, 300), GlslExtension("gles-texture-lod"), GlslExtension("opengl-texture-lod")] public extern Float4 SampleGrad(SamplerState sampler, Float3 location, Float3 ddx, Float3 ddy);
#else
        public Float4 SampleGrad(SamplerState sampler, Float3 location, Float3 ddx, Float3 ddy) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
    }
}

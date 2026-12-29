// Written by Generate.ps1. Do not edit: change the script and run it.

namespace CS2X
{
    // Textures and samplers are written as HLSL 4.0 and later has them: a texture, and a sampler
    // that says how it is read. A field of a shader with one of these types is a texture or a
    // sampler the program is given. What a method of a texture is in each language its attributes
    // say, as everywhere in this library.
    //
    // HLSL: the method of the texture ("Sample"). HLSL before 4.0 has one sampler for each texture:
    // there the emitter writes the texture as that sampler (sampler2D) and the read as tex2D, and
    // the sampler field is only a name in the metadata.
    //
    // GLSL: an expression in which $s is the texture read with the sampler that is the first
    // argument, and $t the texture alone. GLSL for OpenGL has one thing for both, a sampler2D:
    // there the emitter writes the texture as that, and the sampler field is only a name in the
    // metadata, which says which texture it belongs to. GLSL for Vulkan has both apart (texture2D
    // and sampler). GLSL has one function for every kind of texture from 1.30 on, and GLSL ES
    // from 3.00 on ("texture"). Before them each kind has its own ("texture2D", "textureCube"),
    // and a pixel function reads neither a level it names nor with slopes it gives, nor one texel
    // by its number; a texture of layers is not there, and GLSL ES 1.00 has none of three
    // dimensions. Some of that an extension of the target gives those versions ([GlslExtension]).
    //
    // MSL: an expression in which $t is the texture; the sampler is the first argument. A texture
    // is read with its function "sample", which takes the sampler, and one texel with "read". How
    // a texture is read beside its place (a level, a bias, slopes) is an argument of its own in
    // MSL: "level(2.0f)", "bias(0.5f)", "gradient2d(dx, dy)".

    /// <summary>How a texture is read: filtering and addressing. SamplerState in HLSL, sampler in GLSL and in MSL.</summary>
    [Hlsl("SamplerState"), Glsl("sampler"), Msl("sampler")]
    public struct SamplerState
    {
    }

    /// <summary>A texture of two dimensions: Texture2D in HLSL, sampler2D in GLSL, texture2d&lt;float&gt; in MSL.</summary>
    [Hlsl("Texture2D"), Glsl("sampler2D"), Msl("texture2d<float>")]
    public struct Texture2D
    {
#if CS2X_SHADER
        [Hlsl("Sample"), Glsl("texture($s, $2)"), Msl("$t.sample($1, $2)"), GlslBefore(130, 300, "texture2D($s, $2)")] public extern Float4 Sample(SamplerState sampler, Float2 location);
#else
        public Float4 Sample(SamplerState sampler, Float2 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_SHADER
        [Hlsl("SampleLevel"), Glsl("textureLod($s, $2, $3)"), Msl("$t.sample($1, $2, level($3))"), ShaderModel(3, 0), GlslVersion(130, 300), GlslExtension("gles-texture-lod"), GlslExtension("opengl-texture-lod")] public extern Float4 SampleLevel(SamplerState sampler, Float2 location, float lod);
#else
        public Float4 SampleLevel(SamplerState sampler, Float2 location, float lod) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_SHADER
        [Hlsl("SampleBias"), Glsl("texture($s, $2, $3)"), Msl("$t.sample($1, $2, bias($3))"), GlslBefore(130, 300, "texture2D($s, $2, $3)")] public extern Float4 SampleBias(SamplerState sampler, Float2 location, float bias);
#else
        public Float4 SampleBias(SamplerState sampler, Float2 location, float bias) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_SHADER
        [Hlsl("SampleGrad"), Glsl("textureGrad($s, $2, $3, $4)"), Msl("$t.sample($1, $2, gradient2d($3, $4))"), PixelShaderModel(2, 0, "a"), VertexShaderModel(4, 0), GlslVersion(130, 300), GlslExtension("gles-texture-lod"), GlslExtension("opengl-texture-lod")] public extern Float4 SampleGrad(SamplerState sampler, Float2 location, Float2 ddx, Float2 ddy);
#else
        public Float4 SampleGrad(SamplerState sampler, Float2 location, Float2 ddx, Float2 ddy) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif

        /// <summary>Reads one texel without a sampler: x, y and the mip level.</summary>
#if CS2X_SHADER
        [Hlsl("Load"), Glsl("texelFetch($t, $1.xy, $1.z)"), Msl("$t.read(uint2($1.xy), uint($1.z))"), ShaderModel(4, 0), GlslVersion(130, 300), GlslExtension("opengl-gpu-shader4")] public extern Float4 Load(Int3 location);
#else
        public Float4 Load(Int3 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
    }

    /// <summary>A texture of three dimensions: Texture3D in HLSL, sampler3D in GLSL, which GLSL ES has from 3.00 on, texture3d&lt;float&gt; in MSL.</summary>
    [Hlsl("Texture3D"), Glsl("sampler3D"), Msl("texture3d<float>"), GlslVersion(110, 300), GlslExtension("gles-texture-3d")]
    public struct Texture3D
    {
#if CS2X_SHADER
        [Hlsl("Sample"), Glsl("texture($s, $2)"), Msl("$t.sample($1, $2)"), GlslBefore(130, 300, "texture3D($s, $2)")] public extern Float4 Sample(SamplerState sampler, Float3 location);
#else
        public Float4 Sample(SamplerState sampler, Float3 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_SHADER
        [Hlsl("SampleLevel"), Glsl("textureLod($s, $2, $3)"), Msl("$t.sample($1, $2, level($3))"), ShaderModel(3, 0), GlslVersion(130, 300), GlslExtension("gles-texture-3d"), GlslExtension("opengl-texture-lod")] public extern Float4 SampleLevel(SamplerState sampler, Float3 location, float lod);
#else
        public Float4 SampleLevel(SamplerState sampler, Float3 location, float lod) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_SHADER
        [Hlsl("SampleBias"), Glsl("texture($s, $2, $3)"), Msl("$t.sample($1, $2, bias($3))"), GlslBefore(130, 300, "texture3D($s, $2, $3)")] public extern Float4 SampleBias(SamplerState sampler, Float3 location, float bias);
#else
        public Float4 SampleBias(SamplerState sampler, Float3 location, float bias) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_SHADER
        [Hlsl("SampleGrad"), Glsl("textureGrad($s, $2, $3, $4)"), Msl("$t.sample($1, $2, gradient3d($3, $4))"), PixelShaderModel(2, 0, "a"), VertexShaderModel(4, 0), GlslVersion(130, 300), GlslExtension("opengl-texture-lod")] public extern Float4 SampleGrad(SamplerState sampler, Float3 location, Float3 ddx, Float3 ddy);
#else
        public Float4 SampleGrad(SamplerState sampler, Float3 location, Float3 ddx, Float3 ddy) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif

        /// <summary>Reads one texel without a sampler: x, y, z and the mip level.</summary>
#if CS2X_SHADER
        [Hlsl("Load"), Glsl("texelFetch($t, $1.xyz, $1.w)"), Msl("$t.read(uint3($1.xyz), uint($1.w))"), ShaderModel(4, 0), GlslVersion(130, 300), GlslExtension("opengl-gpu-shader4")] public extern Float4 Load(Int4 location);
#else
        public Float4 Load(Int4 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
    }

    /// <summary>Textures of one size that are one texture. The place that is read is x, y and the number of the texture. Texture2DArray in HLSL, which has it from 4.0 on, sampler2DArray in GLSL, which is of GLSL 1.30 and GLSL ES 3.00, texture2d_array&lt;float&gt; in MSL.</summary>
    [Hlsl("Texture2DArray"), Glsl("sampler2DArray"), Msl("texture2d_array<float>"), ShaderModel(4, 0), GlslVersion(130, 300)]
    public struct Texture2DArray
    {
#if CS2X_SHADER
        [Hlsl("Sample"), Glsl("texture($s, $2)"), Msl("$t.sample($1, $2.xy, uint(max(rint($2.z), 0.0f)))")] public extern Float4 Sample(SamplerState sampler, Float3 location);
#else
        public Float4 Sample(SamplerState sampler, Float3 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_SHADER
        [Hlsl("SampleLevel"), Glsl("textureLod($s, $2, $3)"), Msl("$t.sample($1, $2.xy, uint(max(rint($2.z), 0.0f)), level($3))"), GlslVersion(130, 300)] public extern Float4 SampleLevel(SamplerState sampler, Float3 location, float lod);
#else
        public Float4 SampleLevel(SamplerState sampler, Float3 location, float lod) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_SHADER
        [Hlsl("SampleBias"), Glsl("texture($s, $2, $3)"), Msl("$t.sample($1, $2.xy, uint(max(rint($2.z), 0.0f)), bias($3))")] public extern Float4 SampleBias(SamplerState sampler, Float3 location, float bias);
#else
        public Float4 SampleBias(SamplerState sampler, Float3 location, float bias) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif

        /// <summary>The slopes are those of x and y: the number of the texture has none.</summary>
#if CS2X_SHADER
        [Hlsl("SampleGrad"), Glsl("textureGrad($s, $2, $3, $4)"), Msl("$t.sample($1, $2.xy, uint(max(rint($2.z), 0.0f)), gradient2d($3, $4))"), GlslVersion(130, 300)] public extern Float4 SampleGrad(SamplerState sampler, Float3 location, Float2 ddx, Float2 ddy);
#else
        public Float4 SampleGrad(SamplerState sampler, Float3 location, Float2 ddx, Float2 ddy) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif

        /// <summary>Reads one texel without a sampler: x, y, the number of the texture and the mip level.</summary>
#if CS2X_SHADER
        [Hlsl("Load"), Glsl("texelFetch($t, $1.xyz, $1.w)"), Msl("$t.read(uint2($1.xy), uint($1.z), uint($1.w))"), GlslVersion(130, 300)] public extern Float4 Load(Int4 location);
#else
        public Float4 Load(Int4 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
    }

    /// <summary>The six sides of a cube: TextureCube in HLSL, samplerCube in GLSL, texturecube&lt;float&gt; in MSL.</summary>
    [Hlsl("TextureCube"), Glsl("samplerCube"), Msl("texturecube<float>")]
    public struct TextureCube
    {
#if CS2X_SHADER
        [Hlsl("Sample"), Glsl("texture($s, $2)"), Msl("$t.sample($1, $2)"), GlslBefore(130, 300, "textureCube($s, $2)")] public extern Float4 Sample(SamplerState sampler, Float3 location);
#else
        public Float4 Sample(SamplerState sampler, Float3 location) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_SHADER
        [Hlsl("SampleLevel"), Glsl("textureLod($s, $2, $3)"), Msl("$t.sample($1, $2, level($3))"), ShaderModel(3, 0), GlslVersion(130, 300), GlslExtension("gles-texture-lod"), GlslExtension("opengl-texture-lod")] public extern Float4 SampleLevel(SamplerState sampler, Float3 location, float lod);
#else
        public Float4 SampleLevel(SamplerState sampler, Float3 location, float lod) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_SHADER
        [Hlsl("SampleBias"), Glsl("texture($s, $2, $3)"), Msl("$t.sample($1, $2, bias($3))"), GlslBefore(130, 300, "textureCube($s, $2, $3)")] public extern Float4 SampleBias(SamplerState sampler, Float3 location, float bias);
#else
        public Float4 SampleBias(SamplerState sampler, Float3 location, float bias) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
#if CS2X_SHADER
        [Hlsl("SampleGrad"), Glsl("textureGrad($s, $2, $3, $4)"), Msl("$t.sample($1, $2, gradientcube($3, $4))"), PixelShaderModel(2, 0, "a"), VertexShaderModel(4, 0), GlslVersion(130, 300), GlslExtension("gles-texture-lod"), GlslExtension("opengl-texture-lod")] public extern Float4 SampleGrad(SamplerState sampler, Float3 location, Float3 ddx, Float3 ddy);
#else
        public Float4 SampleGrad(SamplerState sampler, Float3 location, Float3 ddx, Float3 ddy) { throw new System.NotSupportedException("A texture cannot be read on the CPU."); }
#endif
    }
}

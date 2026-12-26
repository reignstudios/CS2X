using System;

namespace CS2X
{
    /// <summary>
    /// Says what a declaration of this library is in HLSL.
    ///  - On a struct: the HLSL type it is ("float4", "Texture2D").
    ///  - On a field of such a struct: the member of that type ("x").
    ///  - On an extern static method: the HLSL function it is ("lerp").
    ///  - On an extern constructor: the HLSL constructor ("float4"), or a cast when the name is
    ///    in parentheses ("(float3)").
    ///  - On an extern operator: the HLSL operator ("*"), or a cast for a conversion ("(int3)").
    ///  - On an extern property: the members it reads and writes ("xyz"); on an extern indexer "[]".
    ///  - On an extern method of a struct: the HLSL method of that type ("Sample").
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Constructor
        | AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class NativeAttribute : Attribute
    {
        public NativeAttribute(string name)
        {
        }
    }

    /// <summary>
    /// On a type or a member of this library: the first HLSL version that has it. A program
    /// built for an older version that uses it is refused by the analyzer.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Constructor
        | AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class ShaderModelAttribute : Attribute
    {
        public ShaderModelAttribute(int major, int minor)
        {
        }
    }

    /// <summary>
    /// On a member of this library that every version has in a vertex function: the first HLSL
    /// version whose pixel functions have it. The pixel shaders of HLSL 1.1 to 1.4 are much
    /// smaller than its vertex shaders (no sin, no sqrt, no division by a value). A function a
    /// [Pixel] method reaches that uses the member is refused by the analyzer for an older version.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Constructor | AttributeTargets.Property)]
    public sealed class PixelShaderModelAttribute : Attribute
    {
        public PixelShaderModelAttribute(int major, int minor)
        {
        }

        /// <summary>The same for a version with a letter: (2, 0, "a") is HLSL 2.a, whose pixel functions have the derivatives.</summary>
        public PixelShaderModelAttribute(int major, int minor, string letter)
        {
        }
    }

    /// <summary>
    /// On a member of this library that the pixel functions have before the vertex functions do:
    /// the first HLSL version whose vertex functions have it (reading a texture with its
    /// derivatives, which a vertex function has from 4.0 on). A function a [Vertex] method
    /// reaches that uses the member is refused by the analyzer for an older version.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Constructor | AttributeTargets.Property)]
    public sealed class VertexShaderModelAttribute : Attribute
    {
        public VertexShaderModelAttribute(int major, int minor)
        {
        }
    }

    // ---- Shaders -----------------------------------------------------------------------------------

    /// <summary>
    /// On a class that derives from Shader: the class is a shader program that is written out.
    /// A class without it is only what other shaders derive from, abstract or not: nothing is
    /// written for it by itself.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public sealed class ShaderEmitAttribute : Attribute
    {
    }

    // ---- Methods of a shader ---------------------------------------------------------------------

    /// <summary>On a method of a shader: the function of its vertex stage. A shader has at most one.</summary>
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class VertexAttribute : Attribute
    {
    }

    /// <summary>On a method of a shader: the function of its pixel stage. A shader has at most one.</summary>
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class PixelAttribute : Attribute
    {
    }

    // ---- Structs -----------------------------------------------------------------------------------

    /// <summary>On a struct: it can be what the vertex function reads, one vertex of the vertex stream.</summary>
    [AttributeUsage(AttributeTargets.Struct)]
    public sealed class VertexInAttribute : Attribute
    {
    }

    /// <summary>On a struct: it can be what the vertex function returns and what the pixel function reads.</summary>
    [AttributeUsage(AttributeTargets.Struct)]
    public sealed class VertexOutPixelInAttribute : Attribute
    {
    }

    /// <summary>On a struct: it can be what the pixel function returns.</summary>
    [AttributeUsage(AttributeTargets.Struct)]
    public sealed class PixelOutAttribute : Attribute
    {
    }

    /// <summary>
    /// On a struct: a field of a shader with this type is a constant buffer, with the fields of
    /// the struct as its constants. The slot is the register of the buffer; without one the
    /// buffers of a shader are numbered in the order they are declared. Every other field of a
    /// shader that is a value is a constant that stands for itself, in no constant buffer.
    /// </summary>
    [AttributeUsage(AttributeTargets.Struct)]
    public sealed class ConstantBufferAttribute : Attribute
    {
        public ConstantBufferAttribute()
        {
        }

        public ConstantBufferAttribute(int slot)
        {
        }
    }

    // ---- Fields of a struct a stage reads or writes ---------------------------------------------

    /// <summary>The position of a vertex. In what the vertex function returns it is the position on the screen.</summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class PositionAttribute : Attribute
    {
        public PositionAttribute()
        {
        }

        public PositionAttribute(int index)
        {
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class NormalAttribute : Attribute
    {
        public NormalAttribute()
        {
        }

        public NormalAttribute(int index)
        {
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class TangentAttribute : Attribute
    {
        public TangentAttribute()
        {
        }

        public TangentAttribute(int index)
        {
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class BinormalAttribute : Attribute
    {
        public BinormalAttribute()
        {
        }

        public BinormalAttribute(int index)
        {
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class TexCoordAttribute : Attribute
    {
        public TexCoordAttribute()
        {
        }

        public TexCoordAttribute(int index)
        {
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class ColorAttribute : Attribute
    {
        public ColorAttribute()
        {
        }

        public ColorAttribute(int index)
        {
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class BlendWeightAttribute : Attribute
    {
        public BlendWeightAttribute()
        {
        }

        public BlendWeightAttribute(int index)
        {
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class BlendIndicesAttribute : Attribute
    {
        public BlendIndicesAttribute()
        {
        }

        public BlendIndicesAttribute(int index)
        {
        }
    }

    /// <summary>In what the pixel function returns: the color written to a render target.</summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class TargetAttribute : Attribute
    {
        public TargetAttribute()
        {
        }

        public TargetAttribute(int index)
        {
        }
    }

    /// <summary>In what the pixel function returns: the depth written for the pixel.</summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class DepthAttribute : Attribute
    {
    }

    /// <summary>Any other semantic, by its HLSL name and index: [Semantic("SV_VertexID")], [Semantic("PSIZE")].</summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SemanticAttribute : Attribute
    {
        public SemanticAttribute(string name)
        {
        }

        public SemanticAttribute(string name, int index)
        {
        }
    }

    /// <summary>
    /// On a field of a [VertexIn] struct: the stream (the vertex buffer slot) the field is read
    /// from. Without it the stream is 0. HLSL has no word for it; it is saved in the metadata of
    /// the shader, for the program that binds the vertex buffers.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class StreamAttribute : Attribute
    {
        public StreamAttribute(int slot)
        {
        }
    }

    // ---- Fields of a shader ------------------------------------------------------------------------

    /// <summary>
    /// On a field of a shader that is a texture or a sampler: the slot (the register) it is
    /// bound to. Without it the slots are numbered in the order of declaration.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SlotAttribute : Attribute
    {
        public SlotAttribute(int slot)
        {
        }
    }

    /// <summary>On a field that is an array: the number of its elements. HLSL has no array without one.</summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class ArrayLengthAttribute : Attribute
    {
        public ArrayLengthAttribute(int length)
        {
        }
    }
}

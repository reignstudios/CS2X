using System;

namespace CS2X
{
    /// <summary>
    /// Says what a declaration of this library is in the Metal Shading Language (MSL).
    ///  - On a struct: the MSL type it is ("float4", "texture2d&lt;float&gt;").
    ///  - On a field of such a struct: the member of that type ("x"), or for a cell of a matrix
    ///    what finds it, its column and then its row ("[1][0]").
    ///  - On an extern static method: the MSL function it is ("mix"). Where MSL has no such
    ///    function, an expression of the arguments, which are $1, $2 and so on
    ///    ("($1 * exp2($2))"), or, for a method that returns nothing, statements, each
    ///    ending with ";" ("$2 = sin($1); $3 = cos($1);"). An expression that names an argument
    ///    more than once, and statements, are written as a function of the shader, so that an
    ///    argument is computed once. A text has no braces: in them CS2X reads the name of a
    ///    type parameter.
    ///  - On an extern constructor: the MSL constructor ("float4"), or such an expression.
    ///  - On an extern operator: the MSL operator ("*"), the function it is in MSL ("fmod"),
    ///    the constructor for a conversion ("int3"), or such an expression.
    ///  - On an extern property: the members it reads and writes ("xyz"); on an extern indexer
    ///    "[]", and on the indexer of a matrix "row": a matrix of MSL is its columns, and a row
    ///    is put together of them.
    ///  - On an extern method of a texture: an expression in which $t is the texture; the
    ///    sampler is the first argument ("$t.sample($1, $2)", "$t.read(uint2($1.xy), uint($1.z))").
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
    /// On a type or a member of this library that not every version of the Metal Shading
    /// Language has: the first version that has it ([MetalVersion(2, 1)] is MSL 2.1). A program
    /// built for an older version that uses it is refused by the analyzer.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Constructor
        | AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class MetalVersionAttribute : Attribute
    {
        public MetalVersionAttribute(int major, int minor)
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
    /// the struct as its constants: a buffer of Metal, which the function of a stage takes as
    /// an argument. The slot is the index Metal binds the buffer by; without one the buffers
    /// of a shader are numbered in the order they are declared. Every other field of a shader
    /// that is a value is a constant that stands for itself: all of those are one more buffer,
    /// at the first index no constant buffer asks for.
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

    /// <summary>
    /// Any other semantic, by its name and index: [Semantic("FOG")]. MSL has no semantics: the
    /// name is what the vertex function and the pixel function hand a value over by, and it is in
    /// the metadata of the shader. A value the graphics API keeps itself is named as HLSL names
    /// it: [Semantic("SV_VertexID")] is the value MSL marks [[vertex_id]].
    /// </summary>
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
    /// from. Without it the stream is 0. MSL has no word for it; it is saved in the metadata of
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
    /// On a field of a shader that is a texture or a sampler: the slot it is bound to: the
    /// index Metal binds a texture or a sampler by, each counted for itself. Without it the
    /// slots are numbered in the order of declaration.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SlotAttribute : Attribute
    {
        public SlotAttribute(int slot)
        {
        }
    }

    /// <summary>On a field that is an array: the number of its elements. An array of a shader has one.</summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class ArrayLengthAttribute : Attribute
    {
        public ArrayLengthAttribute(int length)
        {
        }
    }
}

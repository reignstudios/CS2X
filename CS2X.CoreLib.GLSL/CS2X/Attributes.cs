using System;

namespace CS2X
{
    /// <summary>
    /// Says what a declaration of this library is in GLSL.
    ///  - On a struct: the GLSL type it is ("vec4", "sampler2D").
    ///  - On a field of such a struct: the member of that type ("x"), or for a cell of a matrix
    ///    what finds it ("[0][1]").
    ///  - On an extern static method: the GLSL function it is ("mix"). Where GLSL has no such
    ///    function, an expression of the arguments, which are $1, $2 and so on
    ///    ("clamp($1, 0.0, 1.0)"), or, for a method that returns nothing, statements, each
    ///    ending with ";" ("$2 = sin($1); $3 = cos($1);"). An expression that names an argument
    ///    more than once, and statements, are written as a function of the shader, so that an
    ///    argument is computed once. A text has no braces: in them CS2X reads the name of a
    ///    type parameter.
    ///  - On an extern constructor: the GLSL constructor ("vec4"), or such an expression.
    ///  - On an extern operator: the GLSL operator ("*"), the function it is in GLSL
    ///    ("lessThan"), the constructor for a conversion ("ivec3"), or such an expression.
    ///  - On an extern property: the members it reads and writes ("xyz"); on an extern indexer "[]".
    ///  - On an extern method of a texture: an expression in which $s is the texture read with
    ///    the sampler that is the first argument, and $t the texture alone
    ///    ("texture($s, $2)", "texelFetch($t, $1.xy, $1.z)").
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
    /// On a type or a member of this library that not every version of GLSL has: the first
    /// version of GLSL and the first of GLSL ES that have it, each as the number of its
    /// "#version" line (400 is GLSL 4.00, 310 is GLSL ES 3.10), and 0 for a language no version
    /// of which has it. A program built for an older version that uses it is refused by the analyzer.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Constructor
        | AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class GlslVersionAttribute : Attribute
    {
        public GlslVersionAttribute(int desktop, int es)
        {
        }
    }

    /// <summary>
    /// On a type or an extern member of this library that has [GlslVersion]: an extension of the
    /// target ("cs2x --target-extension gles-derivatives") that gives it to the versions the
    /// extension is for, which do not have it by themselves. The analyzer then says nothing of
    /// a use, and a build that does not name the extension refuses the use with its name.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Constructor
        | AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = true)]
    public sealed class GlslExtensionAttribute : Attribute
    {
        public GlslExtensionAttribute(string name)
        {
        }
    }

    /// <summary>
    /// On an extern member of this library, beside its [Native] attribute: what the member is in
    /// the versions of GLSL before <paramref name="desktop"/> and of GLSL ES before
    /// <paramref name="es"/>, each as the number of its "#version" line, where the old versions
    /// have another name or another way for it ("texture2D($s, $2)" where "texture" came with
    /// GLSL 1.30). The text has the forms of [Native]. 0 is a language all of whose versions
    /// have the member this way.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Constructor | AttributeTargets.Property)]
    public sealed class NativeBeforeAttribute : Attribute
    {
        public NativeBeforeAttribute(int desktop, int es, string name)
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
    /// the struct as its constants: a uniform block of GLSL. The slot is the binding point of
    /// the block; without one the buffers of a shader are numbered in the order they are
    /// declared. Every other field of a shader that is a value is a constant that stands for
    /// itself: all of those are one more uniform block, the first.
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
    /// Any other semantic, by its name and index: [Semantic("FOG")]. GLSL has no semantics: the
    /// name is what the vertex function and the pixel function hand a value over by, and it is in
    /// the metadata of the shader. A value the graphics API keeps itself is named as HLSL names
    /// it: [Semantic("SV_VertexID")] is gl_VertexID.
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
    /// from. Without it the stream is 0. GLSL has no word for it; it is saved in the metadata of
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
    /// On a field of a shader that is a texture or a sampler: the slot it is bound to (for
    /// OpenGL the texture unit). Without it the slots are numbered in the order of declaration.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SlotAttribute : Attribute
    {
        public SlotAttribute(int slot)
        {
        }
    }

    /// <summary>On a field that is an array: the number of its elements. GLSL has no array of a shader without one.</summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class ArrayLengthAttribute : Attribute
    {
        public ArrayLengthAttribute(int length)
        {
        }
    }
}

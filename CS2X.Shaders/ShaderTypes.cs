using System;

namespace CS2X.Shaders
{
    /// <summary>A stage of a shader program.</summary>
    public enum ShaderStage : byte
    {
        Vertex = 0,
        Pixel = 1
    }

    /// <summary>The stages that use something (a constant buffer, a texture, a sampler).</summary>
    [Flags]
    public enum ShaderStages : byte
    {
        None = 0,
        Vertex = 1,
        Pixel = 2,
        All = Vertex | Pixel
    }

    /// <summary>The kind of number a value is made of.</summary>
    public enum ShaderScalarType : byte
    {
        Bool = 0,
        Int = 1,
        UInt = 2,
        Float = 3,
        Double = 4
    }

    public enum ShaderTextureKind : byte
    {
        Texture1D = 0,
        Texture2D = 1,
        Texture3D = 2,
        TextureCube = 3
    }

    /// <summary>
    /// The type of a value of a shader: a scalar (1 by 1), a vector (1 row) or a matrix, of one
    /// kind of number. A float4 is Float, 1 row, 4 columns; a float4x4 is Float, 4 rows, 4 columns.
    /// </summary>
    public struct ShaderValueType : IEquatable<ShaderValueType>
    {
        public ShaderScalarType Scalar;
        public byte Rows;
        public byte Columns;

        public ShaderValueType(ShaderScalarType scalar, int rows, int columns)
        {
            Scalar = scalar;
            Rows = (byte)rows;
            Columns = (byte)columns;
        }

        public static ShaderValueType ScalarOf(ShaderScalarType scalar) => new ShaderValueType(scalar, 1, 1);
        public static ShaderValueType Vector(ShaderScalarType scalar, int components) => new ShaderValueType(scalar, 1, components);
        public static ShaderValueType Matrix(ShaderScalarType scalar, int rows, int columns) => new ShaderValueType(scalar, rows, columns);

        /// <summary>The number of scalars in a value.</summary>
        public int ComponentCount => Rows * Columns;

        public bool IsScalar => Rows == 1 && Columns == 1;
        public bool IsVector => Rows == 1 && Columns > 1;
        public bool IsMatrix => Rows > 1;

        public bool Equals(ShaderValueType other) => Scalar == other.Scalar && Rows == other.Rows && Columns == other.Columns;
        public override bool Equals(object obj) => obj is ShaderValueType other && Equals(other);
        public override int GetHashCode() => ((int)Scalar << 16) | (Rows << 8) | Columns;
        public static bool operator ==(ShaderValueType left, ShaderValueType right) => left.Equals(right);
        public static bool operator !=(ShaderValueType left, ShaderValueType right) => !left.Equals(right);

        /// <summary>The type as shader languages write it: "float", "float4", "int2", "float4x4".</summary>
        public override string ToString()
        {
            string name = Scalar switch
            {
                ShaderScalarType.Bool => "bool",
                ShaderScalarType.Int => "int",
                ShaderScalarType.UInt => "uint",
                ShaderScalarType.Double => "double",
                _ => "float"
            };
            if (IsScalar) return name;
            return IsVector ? name + Columns : name + Rows + "x" + Columns;
        }
    }

    /// <summary>One stage of a shader: the function it starts in and the files it was written to.</summary>
    public struct ShaderStageInfo
    {
        public ShaderStage Stage;

        /// <summary>The name of the function of the stage in the shader source.</summary>
        public string EntryPoint;

        /// <summary>What the stage was compiled for, in the words of its language: "vs_5_0". Empty when the language has none.</summary>
        public string Profile;

        /// <summary>The file with the source of the stage, relative to the metadata file. Empty when there is none.</summary>
        public string SourceFile;

        /// <summary>The file with the compiled stage, relative to the metadata file. Empty when the stage was not compiled.</summary>
        public string CompiledFile;
    }

    /// <summary>
    /// One value a stage reads or writes: an element of the vertex stream, a value the vertex stage
    /// hands to the pixel stage, or an output of the pixel stage.
    /// </summary>
    public struct ShaderElement
    {
        /// <summary>The name of the field in the shader.</summary>
        public string Name;

        /// <summary>What the value is, without its index: "POSITION", "TEXCOORD", "COLOR", "SV_Target".</summary>
        public string Semantic;

        public int SemanticIndex;
        public ShaderValueType Type;

        /// <summary>The stream (the vertex buffer slot) an element of the vertex stream is read from. 0 for every other element.</summary>
        public int Stream;

        /// <summary>The offset of the element in bytes, among the elements of its stream in the order they are declared.</summary>
        public int Offset;
    }

    /// <summary>One value of a constant buffer.</summary>
    public struct ShaderConstant
    {
        public string Name;
        public ShaderValueType Type;

        /// <summary>Where the value starts in its buffer, in bytes.</summary>
        public int Offset;

        /// <summary>The bytes the value takes in its buffer; for an array, all of its elements.</summary>
        public int Size;

        /// <summary>The number of elements when the value is an array, or 0.</summary>
        public int ArrayLength;

        /// <summary>
        /// The value the shader source gives the constant, as the bytes the buffer holds for it
        /// (<see cref="Size"/> bytes, little-endian), or an empty array when it gives none.
        /// </summary>
        public byte[] DefaultValue;
    }

    /// <summary>A block of constants that is given to the shader as one piece of memory.</summary>
    public struct ShaderConstantBuffer
    {
        public string Name;

        /// <summary>The slot (the register) the buffer is bound to.</summary>
        public int Slot;

        /// <summary>The size of the buffer in bytes.</summary>
        public int Size;

        public ShaderStages Stages;
        public ShaderConstant[] Constants;
    }

    public struct ShaderTextureInfo
    {
        public string Name;
        public ShaderTextureKind Kind;

        /// <summary>The slot (the register) the texture is bound to.</summary>
        public int Slot;

        public ShaderStages Stages;
    }

    public struct ShaderSamplerInfo
    {
        public string Name;

        /// <summary>The slot (the register) the sampler is bound to.</summary>
        public int Slot;

        public ShaderStages Stages;

        /// <summary>
        /// The texture the sampler belongs to, where the language of the shader has one sampler
        /// for each texture and both are bound together. Empty where a sampler stands for itself.
        /// </summary>
        public string Texture;
    }
}

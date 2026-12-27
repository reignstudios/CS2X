using System;

namespace CS2X.Shaders
{
    /// <summary>
    /// The graphics API a shader was built for: what takes the programs of its file to create
    /// the stages, and what its slots, bindings and locations are numbers of.
    /// </summary>
    public enum ShaderApi : byte
    {
        /// <summary>Direct3D. A program is what fxc or dxc wrote for the stage.</summary>
        Direct3D = 0,

        /// <summary>Vulkan. A program is the SPIR-V module of the stage.</summary>
        Vulkan = 1,

        /// <summary>OpenGL. A program is the GLSL source of the stage as UTF-8 text, which the driver compiles.</summary>
        OpenGL = 2,

        /// <summary>OpenGL ES, and WebGL, which is OpenGL ES in a browser. A program is the GLSL ES source of the stage as UTF-8 text, which the driver compiles.</summary>
        OpenGLES = 3,

        /// <summary>
        /// Metal. A program is the library of the stage: one metallib compiled (the bytes begin
        /// with "MTLB", for newLibraryWithData), or the Metal Shading Language source of the
        /// stage as UTF-8 text, which Metal compiles when a program loads it
        /// (newLibraryWithSource, with the language version of the stage).
        /// </summary>
        Metal = 4
    }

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
        Double = 4,

        /// <summary>A signed integer of 64 bits (HLSL: int64_t).</summary>
        Int64 = 5,

        /// <summary>An unsigned integer of 64 bits (HLSL: uint64_t).</summary>
        UInt64 = 6
    }

    public enum ShaderTextureKind : byte
    {
        Texture1D = 0,
        Texture2D = 1,
        Texture3D = 2,
        TextureCube = 3,

        /// <summary>Textures of one size that are one texture, read at x, y and the number of the texture (HLSL: Texture2DArray).</summary>
        Texture2DArray = 4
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

        public static ShaderValueType ScalarOf(ShaderScalarType scalar)
        {
            return new ShaderValueType(scalar, 1, 1);
        }

        public static ShaderValueType Vector(ShaderScalarType scalar, int components)
        {
            return new ShaderValueType(scalar, 1, components);
        }

        public static ShaderValueType Matrix(ShaderScalarType scalar, int rows, int columns)
        {
            return new ShaderValueType(scalar, rows, columns);
        }

        /// <summary>The number of scalars in a value.</summary>
        public int ComponentCount
        {
            get { return Rows * Columns; }
        }

        public bool IsScalar
        {
            get { return Rows == 1 && Columns == 1; }
        }

        public bool IsVector
        {
            get { return Rows == 1 && Columns > 1; }
        }

        public bool IsMatrix
        {
            get { return Rows > 1; }
        }

        public bool Equals(ShaderValueType other)
        {
            return Scalar == other.Scalar && Rows == other.Rows && Columns == other.Columns;
        }

        public override bool Equals(object obj)
        {
            return obj is ShaderValueType && Equals((ShaderValueType)obj);
        }

        public override int GetHashCode()
        {
            return ((int)Scalar << 16) | (Rows << 8) | Columns;
        }

        public static bool operator ==(ShaderValueType left, ShaderValueType right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(ShaderValueType left, ShaderValueType right)
        {
            return !left.Equals(right);
        }

        /// <summary>The bytes one scalar of the value takes: 8 for a double and a 64-bit integer, 4 for every other.</summary>
        public int ScalarSize
        {
            get { return Scalar == ShaderScalarType.Double || Scalar == ShaderScalarType.Int64 || Scalar == ShaderScalarType.UInt64 ? 8 : 4; }
        }

        /// <summary>The type as shader languages write it: "float", "float4", "int2", "float4x4", "int64_t".</summary>
        public override string ToString()
        {
            string name;
            switch (Scalar)
            {
                case ShaderScalarType.Bool: name = "bool"; break;
                case ShaderScalarType.Int: name = "int"; break;
                case ShaderScalarType.UInt: name = "uint"; break;
                case ShaderScalarType.Double: name = "double"; break;
                case ShaderScalarType.Int64: name = "int64_t"; break;
                case ShaderScalarType.UInt64: name = "uint64_t"; break;
                default: name = "float"; break;
            }
            if (IsScalar) return name;
            string columns = Columns.ToString(System.Globalization.CultureInfo.InvariantCulture);
            if (IsVector) return name + columns;
            return name + Rows.ToString(System.Globalization.CultureInfo.InvariantCulture) + "x" + columns;
        }
    }

    /// <summary>
    /// One stage of a shader: the function it starts in and what it was compiled for. Its
    /// compiled program is in the same file, apart from the metadata (<see cref="ShaderBinary.Programs"/>).
    /// </summary>
    public struct ShaderStageInfo
    {
        public ShaderStage Stage;

        /// <summary>The name of the function of the stage in the shader source.</summary>
        public string EntryPoint;

        /// <summary>What the stage was compiled for, in the words of its language: "vs_5_0". Empty when the language has none.</summary>
        public string Profile;

        /// <summary>
        /// The version of the language the stage was written in: "3.0". It is the one of the
        /// shader (<see cref="ShaderMetadata.LanguageVersion"/>) but in a shader for Direct3D 9
        /// whose stages were built for different versions (a vertex stage of 3.0 with a pixel
        /// stage of 2.0).
        /// </summary>
        public string LanguageVersion;

        /// <summary>
        /// The numbers the code of the stage reads from constant registers and does not set
        /// itself, so the program has to put them there. Only the vertex stage of a shader
        /// for Direct3D 8 has any (<see cref="ShaderLiteral"/>); empty for every other stage.
        /// </summary>
        public ShaderLiteral[] Literals;
    }

    /// <summary>
    /// A number the code of a stage needs in a constant register, which is no constant of the
    /// shader: the compiler made it of a number in the source ("1.0"). Where the graphics API
    /// lets the code of a shader set such a register itself, the code does, and the metadata
    /// has no literals. A vertex shader of Direct3D 8 cannot: there the program gives the
    /// four numbers, once, in the vertex declaration the shader is created with
    /// (D3DVSD_CONST) or with SetVertexShaderConstant. The register is one no constant of the
    /// shader has in that stage. A constant that only the other stage reads can have the
    /// same number, since each stage has registers of its own.
    /// </summary>
    public struct ShaderLiteral
    {
        /// <summary>The float constant register of the stage the numbers go to.</summary>
        public int Register;

        public float X;
        public float Y;
        public float Z;
        public float W;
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

        /// <summary>
        /// The location of the element, where the graphics API numbers what a stage reads and
        /// writes (Vulkan, and OpenGL where its shader language can say so): the number a
        /// vertex attribute is described with, and the number of the color attachment a pixel
        /// output is written to. A matrix takes one location for each of its rows from this one
        /// on. -1 where the API has no such number (Direct3D from 9 on, which goes by
        /// <see cref="Semantic"/>) and for a value the API keeps itself (the position the
        /// vertex stage writes, the depth).
        ///
        /// In a shader for Direct3D 8 the location of an element of the vertex stream is the
        /// input register (0 to 15) the code of the vertex stage reads it from, which is what
        /// the vertex declaration of the program names for it (D3DVSD_REG), and -1 for an
        /// element the code does not read. Every other element of such a shader has -1.
        /// </summary>
        public int Location;
    }

    /// <summary>
    /// One constant: a value a program gives the shader. It is either a value of a constant
    /// buffer (<see cref="ShaderConstantBuffer.Constants"/>) or a constant that stands for
    /// itself (<see cref="ShaderMetadataDesc.Constants"/>), which a program sets one by one.
    /// </summary>
    public struct ShaderConstant
    {
        /// <summary>The name of the constant. A value inside a structure is named with the path to it: "Light.Color".</summary>
        public string Name;

        public ShaderValueType Type;

        /// <summary>
        /// Where the value starts, in bytes: in its constant buffer, or, for a constant that
        /// stands for itself, in the memory that holds those constants where the platform has one
        /// (<see cref="ShaderMetadataDesc.ConstantsSlot"/>).
        /// </summary>
        public int Offset;

        /// <summary>The bytes the value takes; for an array, all of its elements.</summary>
        public int Size;

        /// <summary>The number of elements when the value is an array, or 0.</summary>
        public int ArrayLength;

        /// <summary>
        /// The first register the value is set at, where the platform sets constants by register
        /// and has no buffers (Direct3D 9: the float constant registers), or -1.
        /// </summary>
        public int Register;

        /// <summary>The number of registers the value takes from <see cref="Register"/> on, or 0.</summary>
        public int RegisterCount;

        /// <summary>The stages whose code reads the constant.</summary>
        public ShaderStages Stages;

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

        /// <summary>
        /// The slot the buffer is bound to, or -1 where the platform has no buffers
        /// (<see cref="Register"/>). For OpenGL it is the binding point of the uniform block
        /// of this name (glBindBufferBase). A shader of GLSL before 4.20, or of GLSL ES before
        /// 3.10, cannot say it in its source: a program sets it once the shader is linked
        /// (glUniformBlockBinding).
        /// </summary>
        public int Slot;

        /// <summary>
        /// Where the platform has no buffers and sets constants by register (Direct3D 9), the
        /// first register of the values of the buffer, which follow each other from there; -1
        /// where the buffer is bound to a slot.
        /// </summary>
        public int Register;

        /// <summary>The size of the buffer in bytes.</summary>
        public int Size;

        public ShaderStages Stages;

        /// <summary>The descriptor set of the buffer, where the graphics API has them (Vulkan), or -1.</summary>
        public int Set;

        /// <summary>The binding of the buffer in <see cref="Set"/>, where the graphics API has them (Vulkan), or -1.</summary>
        public int Binding;

        public ShaderConstant[] Constants;
    }

    public struct ShaderTextureInfo
    {
        public string Name;
        public ShaderTextureKind Kind;

        /// <summary>
        /// The slot (the register) the texture is bound to. For OpenGL it is the texture unit
        /// (glActiveTexture), which a program gives the uniform of this name once the shader
        /// is linked (glUniform1i) where the source cannot say it: GLSL before 4.20 and GLSL
        /// ES before 3.10.
        /// </summary>
        public int Slot;

        public ShaderStages Stages;

        /// <summary>The descriptor set of the texture, where the graphics API has them (Vulkan), or -1.</summary>
        public int Set;

        /// <summary>The binding of the texture in <see cref="Set"/>, where the graphics API has them (Vulkan), or -1.</summary>
        public int Binding;
    }

    public struct ShaderSamplerInfo
    {
        public string Name;

        /// <summary>
        /// The slot (the register) the sampler is bound to. For OpenGL it is the texture unit
        /// of <see cref="Texture"/>, which the sampler object is bound to (glBindSampler).
        /// </summary>
        public int Slot;

        public ShaderStages Stages;

        /// <summary>
        /// The texture the sampler belongs to, where the language of the shader has one sampler
        /// for each texture and both are bound together (HLSL before 4.0, GLSL for OpenGL). A
        /// sampler that several textures are read with is then listed once for each. Empty
        /// where a sampler stands for itself.
        /// </summary>
        public string Texture;

        /// <summary>The descriptor set of the sampler, where the graphics API has them (Vulkan), or -1.</summary>
        public int Set;

        /// <summary>The binding of the sampler in <see cref="Set"/>, where the graphics API has them (Vulkan), or -1.</summary>
        public int Binding;
    }
}

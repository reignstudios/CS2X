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

    /// <summary>
    /// A stage of a shader program. The names are those of Direct3D; a comment says what the
    /// other graphics APIs call a stage where they have another word for it.
    /// </summary>
    public enum ShaderStage : byte
    {
        Vertex = 0,

        /// <summary>The fragment stage of Vulkan, OpenGL and Metal.</summary>
        Pixel = 1,

        /// <summary>A function that draws nothing: it runs for each thread of the groups a program dispatches.</summary>
        Compute = 2,

        Geometry = 3,

        /// <summary>The tessellation control stage of Vulkan and OpenGL.</summary>
        Hull = 4,

        /// <summary>The tessellation evaluation stage of Vulkan and OpenGL, and the vertex function of a patch of Metal.</summary>
        Domain = 5,

        Mesh = 6,

        /// <summary>The task stage of Vulkan, and the object stage of Metal.</summary>
        Amplification = 7,

        RayGeneration = 8,
        Intersection = 9,
        AnyHit = 10,
        ClosestHit = 11,
        Miss = 12,
        Callable = 13,

        /// <summary>A node of a work graph of Direct3D 12.</summary>
        Node = 14
    }

    /// <summary>
    /// The stages that use something (a constant buffer, a texture, a sampler, a buffer). The
    /// flag of a stage is 1 shifted left by its number in <see cref="ShaderStage"/>.
    /// </summary>
    [Flags]
    public enum ShaderStages : uint
    {
        None = 0,
        Vertex = 1,
        Pixel = 2,
        Compute = 4,
        Geometry = 8,
        Hull = 16,
        Domain = 32,
        Mesh = 64,
        Amplification = 128,
        RayGeneration = 256,
        Intersection = 512,
        AnyHit = 1024,
        ClosestHit = 2048,
        Miss = 4096,
        Callable = 8192,
        Node = 16384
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

    /// <summary>What the code of a shader does with a texture or a buffer a program gives it.</summary>
    public enum ShaderAccess : byte
    {
        /// <summary>The shader reads it. A program binds it as something that is read (Direct3D: a shader resource view).</summary>
        Read = 0,

        /// <summary>The shader reads and writes it. A program binds it as something that is written (Direct3D: an unordered access view).</summary>
        ReadWrite = 1,

        /// <summary>The shader writes it and never reads it. A program binds it as <see cref="ReadWrite"/> is bound.</summary>
        Write = 2
    }

    /// <summary>
    /// What one texel of a texture is, for a texture the shader writes: the graphics APIs want
    /// to know it where the shader is compiled, and a program has to make the texture with it.
    /// </summary>
    public enum ShaderTextureFormat : byte
    {
        /// <summary>The shader does not say: whatever the program made the texture with. Every texture that is only read.</summary>
        Unknown = 0,

        /// <summary>Four floats of 32 bits.</summary>
        Rgba32Float = 1,

        /// <summary>Four floats of 16 bits.</summary>
        Rgba16Float = 2,

        /// <summary>One float of 32 bits.</summary>
        R32Float = 3,

        /// <summary>Four bytes that are read as numbers from 0 to 1.</summary>
        Rgba8Unorm = 4,

        /// <summary>Four bytes that are read as numbers from -1 to 1.</summary>
        Rgba8Snorm = 5,

        /// <summary>Four signed integers of 32 bits.</summary>
        Rgba32Int = 6,

        /// <summary>Four signed integers of 16 bits.</summary>
        Rgba16Int = 7,

        /// <summary>Four signed integers of 8 bits.</summary>
        Rgba8Int = 8,

        /// <summary>One signed integer of 32 bits.</summary>
        R32Int = 9,

        /// <summary>Four unsigned integers of 32 bits.</summary>
        Rgba32UInt = 10,

        /// <summary>Four unsigned integers of 16 bits.</summary>
        Rgba16UInt = 11,

        /// <summary>Four unsigned integers of 8 bits.</summary>
        Rgba8UInt = 12,

        /// <summary>One unsigned integer of 32 bits.</summary>
        R32UInt = 13
    }

    /// <summary>What a stage reads or writes one of at a time: a point, a line, a triangle.</summary>
    public enum ShaderPrimitive : byte
    {
        /// <summary>The stage has no such thing.</summary>
        None = 0,

        Points = 1,
        Lines = 2,
        Triangles = 3,

        /// <summary>A line with the point before it and the point after it.</summary>
        LinesAdjacency = 4,

        /// <summary>A triangle with the three triangles next to it.</summary>
        TrianglesAdjacency = 5,

        /// <summary>Lines that each begin where the one before ended.</summary>
        LineStrip = 6,

        /// <summary>Triangles that each share two points with the one before.</summary>
        TriangleStrip = 7,

        /// <summary>Patches of control points, which the tessellation stages read.</summary>
        Patches = 8
    }

    /// <summary>The shape a patch is tessellated as.</summary>
    public enum ShaderPatchDomain : byte
    {
        /// <summary>The stage tessellates nothing.</summary>
        None = 0,

        Triangle = 1,
        Quad = 2,
        Isoline = 3
    }

    /// <summary>How the edges of a patch are divided.</summary>
    public enum ShaderPartitioning : byte
    {
        /// <summary>The stage tessellates nothing.</summary>
        None = 0,

        Integer = 1,
        FractionalEven = 2,
        FractionalOdd = 3,

        /// <summary>A power of two (Direct3D alone has it).</summary>
        Pow2 = 4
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
    /// compiled program is in the same file, apart from the metadata (<see cref="ShaderBinary.Programs"/>,
    /// at <see cref="Program"/>). A shader has one stage of a kind, but for the stages of ray
    /// tracing and the nodes of a work graph, of which it can have several.
    /// </summary>
    public struct ShaderStageInfo
    {
        public ShaderStage Stage;

        /// <summary>
        /// Which program of the file is the compiled program of the stage: its index in
        /// <see cref="ShaderBinary.Programs"/>, or -1 when the file has no program for the
        /// stage. Several stages can have one program, which then holds the function of each
        /// under its <see cref="EntryPoint"/> (a library of Direct3D 12 with the stages of
        /// ray tracing).
        /// </summary>
        public int Program;

        /// <summary>The name of the function of the stage in the shader source.</summary>
        public string EntryPoint;

        /// <summary>
        /// The name of the method of the stage in the C# of the shader. It tells the stages of
        /// one kind apart where the source of each has the same entry point (the miss
        /// functions of a shader in GLSL, each a module that starts at "main").
        /// </summary>
        public string Name;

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

        /// <summary>
        /// The threads of one group, in each of three directions: of a compute stage, and of
        /// a mesh and an amplification stage. 0 for every other stage.
        /// </summary>
        public int GroupSizeX;

        public int GroupSizeY;
        public int GroupSizeZ;

        /// <summary>The most vertices one run of the stage writes: of a geometry and a mesh stage. 0 for every other stage.</summary>
        public int MaxVertices;

        /// <summary>The most primitives one run of the stage writes: of a mesh stage. 0 for every other stage.</summary>
        public int MaxPrimitives;

        /// <summary>The control points of a patch the stage reads: of a hull and a domain stage. 0 for every other stage.</summary>
        public int InputControlPoints;

        /// <summary>The control points of a patch the stage writes: of a hull stage. 0 for every other stage.</summary>
        public int OutputControlPoints;

        /// <summary>What the stage reads one of at a time: of a geometry stage, and <see cref="ShaderPrimitive.Patches"/> for a hull and a domain stage. None for every other stage.</summary>
        public ShaderPrimitive InputPrimitive;

        /// <summary>
        /// What the stage writes: of a geometry stage (points, a line strip, a triangle
        /// strip), of a mesh stage (lines, triangles), and of a hull and a domain stage what
        /// the patch is tessellated into (points, lines, triangles). None for every other stage.
        /// </summary>
        public ShaderPrimitive OutputPrimitive;

        /// <summary>The shape a patch is tessellated as: of a hull and a domain stage. None for every other stage.</summary>
        public ShaderPatchDomain PatchDomain;

        /// <summary>How the edges of a patch are divided: of a hull and a domain stage. None for every other stage.</summary>
        public ShaderPartitioning Partitioning;

        /// <summary>True when the triangles a patch is tessellated into are clockwise: of a hull and a domain stage.</summary>
        public bool Clockwise;
    }

    /// <summary>
    /// The stages of ray tracing that together say what happens where a ray meets one kind of
    /// geometry. A program gives each geometry of a scene one of the hit groups of the shader.
    /// </summary>
    public struct ShaderHitGroup
    {
        public string Name;

        /// <summary>The index of the closest hit stage of the group in <see cref="ShaderMetadata.Stages"/>, or -1 when it has none.</summary>
        public int ClosestHit;

        /// <summary>The index of the any hit stage of the group in <see cref="ShaderMetadata.Stages"/>, or -1 when it has none.</summary>
        public int AnyHit;

        /// <summary>
        /// The index of the intersection stage of the group in <see cref="ShaderMetadata.Stages"/>,
        /// or -1 when it has none: the geometry of the group is then triangles, which the
        /// graphics API intersects itself.
        /// </summary>
        public int Intersection;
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
        /// What the shader does with the texture. A texture that is written is bound another
        /// way than one that is read, and its slots are counted apart where the graphics API
        /// counts them apart (<see cref="Slot"/>).
        /// </summary>
        public ShaderAccess Access;

        /// <summary>What a texel of a texture that is written is. Unknown for a texture that is read.</summary>
        public ShaderTextureFormat Format;

        /// <summary>
        /// The slot (the register) the texture is bound to. For OpenGL it is the texture unit
        /// (glActiveTexture), which a program gives the uniform of this name once the shader
        /// is linked (glUniform1i) where the source cannot say it: GLSL before 4.20 and GLSL
        /// ES before 3.10.
        ///
        /// A texture that is written (<see cref="Access"/>) is counted with what else is
        /// written: for Direct3D the slot is its u register, which the buffers that are
        /// written share; for OpenGL it is the image unit (glBindImageTexture). Metal counts
        /// all textures together.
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

    /// <summary>
    /// A buffer of values that all have one type, which the shader reads, and writes where
    /// <see cref="Access"/> says so, element by element (HLSL: StructuredBuffer and
    /// RWStructuredBuffer; GLSL: a shader storage block; Metal: a buffer). How many elements
    /// it has is the program's.
    /// </summary>
    public struct ShaderBufferInfo
    {
        public string Name;

        public ShaderAccess Access;

        /// <summary>The bytes from the start of one element to the start of the next.</summary>
        public int Stride;

        /// <summary>
        /// The slot the buffer is bound to. For Direct3D it is the t register of a buffer
        /// that is read, which the textures that are read share, and the u register of one
        /// that is written, which the textures that are written share. For OpenGL it is the
        /// binding point of the shader storage block of this name (glBindBufferBase with
        /// GL_SHADER_STORAGE_BUFFER). For Metal it is the index of the buffer, which the
        /// constant buffers share.
        /// </summary>
        public int Slot;

        public ShaderStages Stages;

        /// <summary>The descriptor set of the buffer, where the graphics API has them (Vulkan), or -1.</summary>
        public int Set;

        /// <summary>The binding of the buffer in <see cref="Set"/>, where the graphics API has them (Vulkan), or -1.</summary>
        public int Binding;

        /// <summary>
        /// The values one element is made of, each with its offset in the element. The name
        /// of a value is the path to it in the struct of the element ("Position",
        /// "Light.Color"), and empty for an element that is one number, vector or matrix.
        /// </summary>
        public ShaderConstant[] Fields;
    }

    /// <summary>The scene a shader traces rays in, which a program gives it (an acceleration structure).</summary>
    public struct ShaderAccelerationStructureInfo
    {
        public string Name;

        /// <summary>The slot the scene is bound to. For Direct3D it is a t register, which the textures and buffers that are read share.</summary>
        public int Slot;

        public ShaderStages Stages;

        /// <summary>The descriptor set of the scene, where the graphics API has them (Vulkan), or -1.</summary>
        public int Set;

        /// <summary>The binding of the scene in <see cref="Set"/>, where the graphics API has them (Vulkan), or -1.</summary>
        public int Binding;
    }
}

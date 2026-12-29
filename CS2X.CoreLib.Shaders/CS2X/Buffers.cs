namespace CS2X
{
    // What a shader reads and writes beside its constants and its textures: buffers of elements
    // that all have one type, and textures it writes. A field of a shader with one of these types
    // is a buffer or a texture the program gives it, with [Slot(n)] as a texture has it. The
    // types are those of HLSL, under its names; what each is in the other languages the emitters
    // write, since neither GLSL nor MSL has a type for it:
    //
    // A buffer of elements. HLSL: StructuredBuffer<T> and RWStructuredBuffer<T>. GLSL: a shader
    // storage block with one array without a length ("readonly buffer", "buffer"), from GLSL 4.30
    // and GLSL ES 3.10 on. MSL: a pointer to the elements in the device address space
    // ("const device T*", "device T*").
    //
    // A texture that is written. HLSL: RWTexture2D<T>. GLSL: an image (image2D, iimage2D,
    // uimage2D) with the format of its texels, read with imageLoad and written with imageStore,
    // from GLSL 4.20 and GLSL ES 3.10 on. MSL: a texture with an access of its own
    // (texture2d<float, access::write>), read with "read" and written with "write".
    //
    // How many elements a buffer has and how large a texture is is the program's: a shader that
    // needs the number is given it as a constant.

    /// <summary>
    /// A buffer of elements of one type that a shader reads: a number, a vector, a matrix or
    /// a struct of those. An element is read by its index. StructuredBuffer in HLSL.
    /// </summary>
    [Hlsl("StructuredBuffer"), Glsl("readonly buffer"), Msl("const device"), ShaderModel(5, 0), GlslVersion(430, 310)]
    public struct StructuredBuffer<T> where T : struct
    {
#if CS2X_SHADER
        [Native("[]")] public extern T this[int index] { get; }
        [Native("[]")] public extern T this[uint index] { get; }
#else
        /// <summary>The elements, for a shader that runs on the CPU.</summary>
        public T[] Elements;

        public T this[int index] { get { return Elements[index]; } }
        public T this[uint index] { get { return Elements[index]; } }
#endif
    }

    /// <summary>
    /// A buffer of elements of one type that a shader reads and writes. An element is read and
    /// written whole, by its index. RWStructuredBuffer in HLSL.
    /// </summary>
    [Hlsl("RWStructuredBuffer"), Glsl("buffer"), Msl("device"), ShaderModel(5, 0), GlslVersion(430, 310)]
    public struct RWStructuredBuffer<T> where T : struct
    {
#if CS2X_SHADER
        [Native("[]")] public extern T this[int index] { get; set; }
        [Native("[]")] public extern T this[uint index] { get; set; }
#else
        /// <summary>The elements, for a shader that runs on the CPU.</summary>
        public T[] Elements;

        public T this[int index] { get { return Elements[index]; } set { Elements[index] = value; } }
        public T this[uint index] { get { return Elements[index]; } set { Elements[index] = value; } }
#endif
    }

    /// <summary>
    /// A texture of two dimensions that a shader writes, texel by texel, at x and y. T is what
    /// a texel is to the shader: Float4, Int4 or UInt4, or float, int or uint for a texture
    /// of one number. Only a texture of one number of 32 bits is also read. RWTexture2D in HLSL.
    /// </summary>
    [Hlsl("RWTexture2D"), Glsl("image2D"), Msl("texture2d"), ShaderModel(5, 0), GlslVersion(420, 310)]
    public struct RWTexture2D<T> where T : struct
    {
#if CS2X_SHADER
        [Native("[]")] public extern T this[Int2 location] { get; set; }
        [Native("[]")] public extern T this[UInt2 location] { get; set; }
#else
        /// <summary>The texels row by row, and how many a row has, for a shader that runs on the CPU.</summary>
        public T[] Texels;

        public int Width;

        public T this[Int2 location] { get { return Texels[location.Y * Width + location.X]; } set { Texels[location.Y * Width + location.X] = value; } }
        public T this[UInt2 location] { get { return Texels[location.Y * (uint)Width + location.X]; } set { Texels[location.Y * (uint)Width + location.X] = value; } }
#endif
    }

    /// <summary>
    /// A texture of three dimensions that a shader writes, texel by texel, at x, y and z.
    /// RWTexture3D in HLSL; see <see cref="RWTexture2D{T}"/>.
    /// </summary>
    [Hlsl("RWTexture3D"), Glsl("image3D"), Msl("texture3d"), ShaderModel(5, 0), GlslVersion(420, 310)]
    public struct RWTexture3D<T> where T : struct
    {
#if CS2X_SHADER
        [Native("[]")] public extern T this[Int3 location] { get; set; }
        [Native("[]")] public extern T this[UInt3 location] { get; set; }
#else
        /// <summary>The texels row by row and layer by layer, how many a row has and how many rows a layer, for a shader that runs on the CPU.</summary>
        public T[] Texels;

        public int Width;
        public int Height;

        public T this[Int3 location] { get { return Texels[(location.Z * Height + location.Y) * Width + location.X]; } set { Texels[(location.Z * Height + location.Y) * Width + location.X] = value; } }
        public T this[UInt3 location] { get { return Texels[(location.Z * (uint)Height + location.Y) * (uint)Width + location.X]; } set { Texels[(location.Z * (uint)Height + location.Y) * (uint)Width + location.X] = value; } }
#endif
    }

    /// <summary>
    /// Textures of one size that are one texture, which a shader writes texel by texel, at x,
    /// y and the number of the texture. RWTexture2DArray in HLSL; see <see cref="RWTexture2D{T}"/>.
    /// </summary>
    [Hlsl("RWTexture2DArray"), Glsl("image2DArray"), Msl("texture2d_array"), ShaderModel(5, 0), GlslVersion(420, 310)]
    public struct RWTexture2DArray<T> where T : struct
    {
#if CS2X_SHADER
        [Native("[]")] public extern T this[Int3 location] { get; set; }
        [Native("[]")] public extern T this[UInt3 location] { get; set; }
#else
        /// <summary>The texels row by row and texture by texture, how many a row has and how many rows a texture, for a shader that runs on the CPU.</summary>
        public T[] Texels;

        public int Width;
        public int Height;

        public T this[Int3 location] { get { return Texels[(location.Z * Height + location.Y) * Width + location.X]; } set { Texels[(location.Z * Height + location.Y) * Width + location.X] = value; } }
        public T this[UInt3 location] { get { return Texels[(location.Z * (uint)Height + location.Y) * (uint)Width + location.X]; } set { Texels[(location.Z * (uint)Height + location.Y) * (uint)Width + location.X] = value; } }
#endif
    }
}

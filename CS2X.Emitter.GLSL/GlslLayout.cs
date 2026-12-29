using CS2X.IntermediateSyntax;
using CS2X.Shaders;

namespace CS2X.Emitter.GLSL;

/// <summary>
/// One number of the value a constant starts with. An integer is kept as it is; a real number
/// is a double.
/// </summary>
internal readonly record struct GlslNumber(double Value, long Bits, bool IsInteger)
{
    public static GlslNumber Real(double value) => new(value, 0, false);

    public static GlslNumber Integer(long bits) => new(bits, bits, true);

    public GlslNumber Negated() => IsInteger ? new GlslNumber(-Value, unchecked(-Bits), true) : Real(-Value);
}

/// <summary>
/// Where a constant lies in a uniform block. Every block CS2X writes is "std140", the one
/// layout of GLSL that is the same for every driver, so the metadata of a shader says where
/// each value lies without a driver being asked; the tests compare it with what a driver and
/// the compilers of the Vulkan SDK say.
///
/// std140: a scalar starts at a multiple of its size, a vector of two at a multiple of two
/// scalars, one of three or four at a multiple of four. A matrix is kept as the columns of the
/// matrix of C# (the block is "row_major", and the matrix of GLSL has the rows of the one of C#
/// as its columns), an array as its elements, and each of those starts at a multiple of 16
/// bytes and is filled up to the next. A struct starts at a multiple of 16 bytes, or of what
/// its members need where that is more, and is filled up likewise. Nothing is packed into what
/// is left of an array, a matrix or a struct.
///
/// It is the layout a shader of HLSL has that is built for Vulkan, so a program fills the
/// buffers of a shader the same way for OpenGL and for Vulkan, whichever language it was written as.
/// </summary>
internal static class GlslLayout
{
    /// <summary>What a column of a matrix, an element of an array and a struct start at a multiple of.</summary>
    public const int VectorSize = 16;

    public static int RoundUp(int offset, int alignment) => (offset + alignment - 1) / alignment * alignment;

    /// <summary>The value type of a primitive, an enum or a vector or matrix of the core library; false for everything else.</summary>
    public static bool TryValueType(IRType type, out ShaderValueType value)
    {
        value = default;
        switch (type.Kind)
        {
            case IRTypeKind.Enum:
                value = ShaderValueType.ScalarOf(type.EnumUnderlyingType?.Primitive == IRPrimitive.UInt32 ? ShaderScalarType.UInt : ShaderScalarType.Int);
                return true;
            case IRTypeKind.Primitive:
                switch (type.Primitive)
                {
                    case IRPrimitive.Boolean: value = ShaderValueType.ScalarOf(ShaderScalarType.Bool); return true;
                    case IRPrimitive.Int32: value = ShaderValueType.ScalarOf(ShaderScalarType.Int); return true;
                    case IRPrimitive.UInt32: value = ShaderValueType.ScalarOf(ShaderScalarType.UInt); return true;
                    case IRPrimitive.Single: value = ShaderValueType.ScalarOf(ShaderScalarType.Float); return true;
                    case IRPrimitive.Double: value = ShaderValueType.ScalarOf(ShaderScalarType.Double); return true;
                    default: return false;
                }
            case IRTypeKind.Struct:
                return type.NativeName != null && TryParse(type.NativeName, out value);
            default:
                return false;
        }
    }

    /// <summary>
    /// "vec4", "ivec2", "mat4", "mat2x3". A matrix of GLSL is named by its columns, and those
    /// are the rows of the matrix of C#: "mat2x3" is Float2x3, two rows of three numbers.
    /// </summary>
    public static bool TryParse(string name, out ShaderValueType value)
    {
        value = default;
        if (name.StartsWith("mat", StringComparison.Ordinal))
        {
            string shape = name.Substring(3);
            if (shape.Length == 1 && shape[0] >= '2' && shape[0] <= '4')
            {
                value = ShaderValueType.Matrix(ShaderScalarType.Float, shape[0] - '0', shape[0] - '0');
                return true;
            }
            if (shape.Length == 3 && shape[1] == 'x' && shape[0] >= '2' && shape[0] <= '4' && shape[2] >= '2' && shape[2] <= '4')
            {
                value = ShaderValueType.Matrix(ShaderScalarType.Float, shape[0] - '0', shape[2] - '0');
                return true;
            }
            return false;
        }

        ShaderScalarType scalar;
        int at;
        if (name.StartsWith("vec", StringComparison.Ordinal)) { scalar = ShaderScalarType.Float; at = 3; }
        else if (name.StartsWith("ivec", StringComparison.Ordinal)) { scalar = ShaderScalarType.Int; at = 4; }
        else if (name.StartsWith("uvec", StringComparison.Ordinal)) { scalar = ShaderScalarType.UInt; at = 4; }
        else if (name.StartsWith("bvec", StringComparison.Ordinal)) { scalar = ShaderScalarType.Bool; at = 4; }
        else if (name.StartsWith("dvec", StringComparison.Ordinal)) { scalar = ShaderScalarType.Double; at = 4; }
        else return false;
        if (name.Length != at + 1 || name[at] < '2' || name[at] > '4') return false;
        value = ShaderValueType.Vector(scalar, name[at] - '0');
        return true;
    }

    /// <summary>
    /// What the start of a value is a multiple of: of its size for a scalar, of two scalars for
    /// a vector of two, of four for one of three or four. A matrix is aligned as its columns
    /// are, and a column and an element of an array at 16 bytes at least.
    /// </summary>
    /// <param name="std430">
    /// True in a shader storage block, which a buffer of elements is: its layout is std430,
    /// which is std140 without the 16 bytes a column and an element of an array are filled up
    /// to there.
    /// </param>
    public static int Alignment(ShaderValueType type, bool inArray, bool std430 = false)
    {
        int scalar = type.ScalarSize;

        // A matrix is kept by the columns of the matrix of C#: each is a vector of as many numbers as that matrix has rows.
        int components = type.IsMatrix ? type.Rows : type.Columns;
        int alignment = components == 1 ? scalar : components == 2 ? 2 * scalar : 4 * scalar;
        return (type.IsMatrix || inArray) && !std430 ? RoundUp(alignment, VectorSize) : alignment;
    }

    /// <summary>
    /// Puts a value, or an array of them, into a block from <paramref name="offset"/> on:
    /// returns where it starts, and moves the offset behind it.
    /// </summary>
    /// <param name="std430">True in a shader storage block (std430).</param>
    public static int Place(ShaderValueType type, int arrayLength, ref int offset, out int size, bool std430 = false)
    {
        int alignment = Alignment(type, arrayLength > 0, std430);

        // An element of an array takes its size filled up to its alignment: 16 bytes for three floats, and in std140 16 bytes at least.
        int one = type.IsMatrix ? type.Columns * alignment : arrayLength > 0 ? RoundUp(type.Columns * type.ScalarSize, alignment) : type.Columns * type.ScalarSize;
        size = one * Math.Max(1, arrayLength);
        int start = RoundUp(offset, alignment);
        offset = start + size;
        return start;
    }

    /// <summary>
    /// The bytes of a value as a block holds it, from its components in the order they are
    /// written (a matrix by rows), <paramref name="size"/> bytes of them.
    /// </summary>
    public static byte[] Bytes(ShaderValueType type, IReadOnlyList<GlslNumber> components, int size)
    {
        int scalar = type.ScalarSize;
        int stride = type.IsMatrix ? Alignment(type, false) : 0;
        var bytes = new byte[size];
        for (int row = 0; row < type.Rows; row++)
        {
            for (int column = 0; column < type.Columns; column++)
            {
                GlslNumber number = components[(row * type.Columns) + column];
                double component = number.Value;

                // A vector is one row; a matrix has a vector for each of its columns.
                int at = type.IsMatrix ? (column * stride) + (row * scalar) : column * scalar;
                switch (type.Scalar)
                {
                    case ShaderScalarType.Float:
                        BitConverter.TryWriteBytes(new Span<byte>(bytes, at, 4), (float)component);
                        break;
                    case ShaderScalarType.Double:
                        BitConverter.TryWriteBytes(new Span<byte>(bytes, at, 8), component);
                        break;
                    case ShaderScalarType.UInt:
                        BitConverter.TryWriteBytes(new Span<byte>(bytes, at, 4), (uint)component);
                        break;
                    case ShaderScalarType.Bool:
                        // A bool of a block is a number of four bytes, and true is 1.
                        BitConverter.TryWriteBytes(new Span<byte>(bytes, at, 4), component != 0 ? 1 : 0);
                        break;
                    default:
                        BitConverter.TryWriteBytes(new Span<byte>(bytes, at, 4), (int)component);
                        break;
                }
            }
        }
        if (!BitConverter.IsLittleEndian)
        {
            for (int i = 0; i + scalar <= bytes.Length; i += scalar) Array.Reverse(bytes, i, scalar);
        }
        return bytes;
    }
}

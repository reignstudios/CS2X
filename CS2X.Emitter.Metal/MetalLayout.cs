using CS2X.IntermediateSyntax;
using CS2X.Shaders;

namespace CS2X.Emitter.Metal;

/// <summary>
/// One number of the value a constant starts with. An integer is kept as it is; a real number
/// is a double.
/// </summary>
internal readonly record struct MetalNumber(double Value, long Bits, bool IsInteger)
{
    public static MetalNumber Real(double value) => new(value, 0, false);

    public static MetalNumber Integer(long bits) => new(bits, bits, true);

    public MetalNumber Negated() => IsInteger ? new MetalNumber(-Value, unchecked(-Bits), true) : Real(-Value);
}

/// <summary>
/// Where a constant lies in a buffer. A buffer of a shader of Metal is a struct of the Metal
/// Shading Language, and it lies as that language lays out a struct, which its specification
/// says (the tables of the sizes and alignments of its types): the layout of C++ with these types.
///
///   A scalar starts at a multiple of its size: a bool is one byte, an int, a uint and a float
///   four, an integer of 64 bits eight.
///   A vector of two is two scalars and starts at a multiple of that; a vector of three and
///   one of four are both four scalars and start at a multiple of that. So a Float3 takes 16
///   bytes, and nothing is packed into its last four.
///   A matrix is its columns, each a vector of as many numbers as the matrix has rows, one
///   after the other: a Float3x3 is three vectors of three, 48 bytes.
///   An array is its elements one after the other, each as large as it is alone.
///   A struct starts at a multiple of what its members need, the most of them, and is filled
///   up to a multiple of that.
///
/// This is not std140, the layout the shaders of GLSL and of HLSL for Vulkan have: there an
/// element of an array and a struct start at a multiple of 16 bytes and a bool is four bytes.
/// Metal has no word that would give a struct another layout than its own, so the metadata
/// says where each value lies, and the tests compare it with what Metal itself reports for
/// the compiled shader.
/// </summary>
internal static class MetalLayout
{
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
                    case IRPrimitive.Int64: value = ShaderValueType.ScalarOf(ShaderScalarType.Int64); return true;
                    case IRPrimitive.UInt64: value = ShaderValueType.ScalarOf(ShaderScalarType.UInt64); return true;
                    default: return false;
                }
            case IRTypeKind.Struct:
                return type.NativeName != null && TryParse(type.NativeName, out value);
            default:
                return false;
        }
    }

    /// <summary>
    /// "float4", "int2", "float4x4", "float2x3". A matrix of the Metal Shading Language is
    /// named by its columns and then its rows: "float2x3", two columns of three numbers, is
    /// Float3x2, three rows of two.
    /// </summary>
    public static bool TryParse(string name, out ShaderValueType value)
    {
        value = default;
        ShaderScalarType scalar;
        int at;
        if (name.StartsWith("float", StringComparison.Ordinal)) { scalar = ShaderScalarType.Float; at = 5; }
        else if (name.StartsWith("int", StringComparison.Ordinal)) { scalar = ShaderScalarType.Int; at = 3; }
        else if (name.StartsWith("uint", StringComparison.Ordinal)) { scalar = ShaderScalarType.UInt; at = 4; }
        else if (name.StartsWith("bool", StringComparison.Ordinal)) { scalar = ShaderScalarType.Bool; at = 4; }
        else return false;

        string shape = name.Substring(at);
        if (shape.Length == 1 && shape[0] >= '2' && shape[0] <= '4')
        {
            value = ShaderValueType.Vector(scalar, shape[0] - '0');
            return true;
        }
        if (scalar == ShaderScalarType.Float && shape.Length == 3 && shape[1] == 'x' && shape[0] >= '2' && shape[0] <= '4' && shape[2] >= '2' && shape[2] <= '4')
        {
            value = ShaderValueType.Matrix(scalar, shape[2] - '0', shape[0] - '0');
            return true;
        }
        return false;
    }

    /// <summary>The bytes of one scalar: one for a bool, eight for an integer of 64 bits, four for every other.</summary>
    public static int ScalarSize(ShaderScalarType scalar)
    {
        return scalar == ShaderScalarType.Bool ? 1 : scalar is ShaderScalarType.Int64 or ShaderScalarType.UInt64 or ShaderScalarType.Double ? 8 : 4;
    }

    /// <summary>The bytes of a vector of so many scalars: a vector of three is as large as one of four.</summary>
    private static int VectorSize(ShaderScalarType scalar, int components)
    {
        return ScalarSize(scalar) * (components == 3 ? 4 : components);
    }

    /// <summary>
    /// What the start of a value is a multiple of: its size for a scalar and for a vector, and
    /// for a matrix the size of one of its columns.
    /// </summary>
    public static int Alignment(ShaderValueType type)
    {
        return VectorSize(type.Scalar, type.IsMatrix ? type.Rows : type.Columns);
    }

    /// <summary>The bytes of one value: of a matrix its columns, each as large as it is aligned.</summary>
    public static int Size(ShaderValueType type)
    {
        return type.IsMatrix ? type.Columns * Alignment(type) : Alignment(type);
    }

    /// <summary>
    /// Puts a value, or an array of them, into a struct from <paramref name="offset"/> on:
    /// returns where it starts, and moves the offset behind it.
    /// </summary>
    public static int Place(ShaderValueType type, int arrayLength, ref int offset, out int size)
    {
        size = Size(type) * Math.Max(1, arrayLength);
        int start = RoundUp(offset, Alignment(type));
        offset = start + size;
        return start;
    }

    /// <summary>
    /// The bytes of a value as a buffer holds it, from its components in the order they are
    /// written (a matrix by rows), <paramref name="size"/> bytes of them.
    /// </summary>
    public static byte[] Bytes(ShaderValueType type, IReadOnlyList<MetalNumber> components, int size)
    {
        int scalar = ScalarSize(type.Scalar);
        int stride = type.IsMatrix ? Alignment(type) : 0;
        var bytes = new byte[size];
        for (int row = 0; row < type.Rows; row++)
        {
            for (int column = 0; column < type.Columns; column++)
            {
                MetalNumber number = components[(row * type.Columns) + column];
                double component = number.Value;

                // A vector is one row; a matrix has a vector for each of its columns.
                int at = type.IsMatrix ? (column * stride) + (row * scalar) : column * scalar;
                var target = new Span<byte>(bytes, at, scalar);
                switch (type.Scalar)
                {
                    case ShaderScalarType.Float:
                        BitConverter.TryWriteBytes(target, (float)component);
                        break;
                    case ShaderScalarType.UInt:
                        BitConverter.TryWriteBytes(target, (uint)component);
                        break;
                    case ShaderScalarType.Bool:
                        // A bool is one byte, and true is 1.
                        target[0] = component != 0 ? (byte)1 : (byte)0;
                        break;
                    case ShaderScalarType.Int64:
                        BitConverter.TryWriteBytes(target, number.IsInteger ? number.Bits : (long)component);
                        break;
                    case ShaderScalarType.UInt64:
                        BitConverter.TryWriteBytes(target, number.IsInteger ? unchecked((ulong)number.Bits) : (ulong)component);
                        break;
                    default:
                        BitConverter.TryWriteBytes(target, (int)component);
                        break;
                }
            }
        }
        if (!BitConverter.IsLittleEndian && scalar > 1)
        {
            for (int i = 0; i + scalar <= bytes.Length; i += scalar) Array.Reverse(bytes, i, scalar);
        }
        return bytes;
    }
}

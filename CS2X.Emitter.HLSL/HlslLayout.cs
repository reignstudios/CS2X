using CS2X.IntermediateSyntax;
using CS2X.Shaders;

namespace CS2X.Emitter.HLSL;

/// <summary>
/// Where the compilers of HLSL put a constant: the same rules the compilers have, so that the
/// metadata of a shader says where each value lies without a compiled shader being read back.
/// The tests compare it with the listings of the compilers.
///
/// HLSL 4.0 and later, in a constant buffer (and in "$Globals", the buffer of the constants
/// that are in none): a scalar is 4 bytes and a vector 4 for each component, and neither lies
/// across a 16-byte boundary: it moves to the next one where it would. A double and a 64-bit
/// integer are 8 bytes and start at a multiple of 8. A matrix of R rows and
/// C columns is kept by columns: it starts on a 16-byte boundary, each column on its own, and
/// its last column is only R scalars long. A struct starts on a 16-byte boundary and its
/// members follow these rules; an array starts on one, and so does each of its elements, the
/// last of which is not padded. What follows a struct or an array is packed straight after it.
///
/// For Vulkan the buffers have the layout every device of Vulkan takes, std140 of OpenGL, which
/// dxc is told to use (<see cref="HlslVulkanBindings"/>): a scalar starts at a multiple of its
/// size, a vector of two at a multiple of two scalars, one of three or four at a multiple of
/// four. A matrix is its columns, an array its elements, and each of those starts at a multiple
/// of 16 bytes (32 for vectors of three or four 64-bit numbers) and is filled up to the next.
/// A struct starts at a multiple of 16 bytes, or of what its members need where that is more,
/// and is filled up likewise. Nothing is packed into what is left of an array, a matrix or a
/// struct, which is where the layout differs from the one of Direct3D.
///
/// The element of a buffer of elements (StructuredBuffer, RWStructuredBuffer). For Direct3D
/// it is packed as a struct of C is: a number starts at a multiple of its size (4 bytes, 8
/// for a double and a 64-bit integer), a vector and a matrix are their numbers one after the
/// other, a matrix by columns, an array is its elements one after the other, and a struct
/// starts at a multiple of the largest number in it and is filled up to one. Nothing moves to
/// a 16-byte boundary. For Vulkan the element has the layout std430, which is std140 without
/// the 16 bytes an array, a matrix and a struct are filled up to there: an element of an array
/// and a column of a matrix start at a multiple of what a vector of that size is aligned to,
/// and a struct at a multiple of what its members need.
///
/// HLSL before 4.0, in the constant registers: a register is four floats. A scalar or a vector
/// takes one, a matrix one for each column, an array those of its elements, a struct those of
/// its members. The offset of a value is its first register times 16.
/// </summary>
/// <summary>
/// One number of the value a constant starts with. An integer is kept as it is, so that a
/// 64-bit value keeps every bit; a real number is a double.
/// </summary>
internal readonly record struct HlslNumber(double Value, long Bits, bool IsInteger)
{
    public static HlslNumber Real(double value) => new(value, 0, false);

    public static HlslNumber Integer(long bits) => new(bits, bits, true);

    /// <summary>A ulong: its bits, and its value as a number.</summary>
    public static HlslNumber Unsigned(ulong bits) => new(bits, unchecked((long)bits), true);

    public HlslNumber Negated() => IsInteger ? new HlslNumber(-Value, unchecked(-Bits), true) : Real(-Value);

    /// <summary>The 64 bits of the number as an integer.</summary>
    public long AsBits() => IsInteger ? Bits : (long)Value;
}

internal static class HlslLayout
{
    public const int RegisterSize = 16;

    public static int Align(int offset) => (offset + 15) & ~15;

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

    /// <summary>"float4", "int2", "float4x3" (4 rows, 3 columns).</summary>
    public static bool TryParse(string name, out ShaderValueType value)
    {
        value = default;
        ShaderScalarType scalar;
        int at;
        if (name.StartsWith("float", StringComparison.Ordinal)) { scalar = ShaderScalarType.Float; at = 5; }
        else if (name.StartsWith("uint", StringComparison.Ordinal)) { scalar = ShaderScalarType.UInt; at = 4; }
        else if (name.StartsWith("int", StringComparison.Ordinal)) { scalar = ShaderScalarType.Int; at = 3; }
        else if (name.StartsWith("bool", StringComparison.Ordinal)) { scalar = ShaderScalarType.Bool; at = 4; }
        else if (name.StartsWith("double", StringComparison.Ordinal)) { scalar = ShaderScalarType.Double; at = 6; }
        else return false;

        string rest = name.Substring(at);
        if (rest.Length == 1 && rest[0] >= '2' && rest[0] <= '4')
        {
            value = ShaderValueType.Vector(scalar, rest[0] - '0');
            return true;
        }
        if (rest.Length == 3 && rest[1] == 'x' && rest[0] >= '1' && rest[0] <= '4' && rest[2] >= '1' && rest[2] <= '4')
        {
            value = ShaderValueType.Matrix(scalar, rest[0] - '0', rest[2] - '0');
            return true;
        }
        return false;
    }

    private static int ScalarSize(ShaderValueType type) => type.ScalarSize;

    /// <summary>The bytes one value takes in a constant buffer.</summary>
    public static int BufferSize(ShaderValueType type)
    {
        int scalar = ScalarSize(type);
        return type.IsMatrix ? ((type.Columns - 1) * RegisterSize) + (type.Rows * scalar) : type.Columns * scalar;
    }

    /// <summary>
    /// Puts a value, or an array of them, into a constant buffer from <paramref name="offset"/>
    /// on: returns where it starts, and moves the offset behind it.
    /// </summary>
    public static int PlaceInBuffer(ShaderValueType type, int arrayLength, ref int offset, out int size)
    {
        int one = BufferSize(type);
        int start;
        if (arrayLength > 0)
        {
            start = Align(offset);
            size = ((arrayLength - 1) * Align(one)) + one;
        }
        else if (type.IsMatrix)
        {
            start = Align(offset);
            size = one;
        }
        else
        {
            // A double and a 64-bit integer start at a multiple of 8, as fxc and dxc place them.
            int scalar = ScalarSize(type);
            int aligned = (offset + scalar - 1) / scalar * scalar;
            start = (aligned % RegisterSize) + one > RegisterSize ? Align(aligned) : aligned;
            size = one;
        }
        offset = start + size;
        return start;
    }

    public static int RoundUp(int offset, int alignment) => (offset + alignment - 1) / alignment * alignment;

    /// <summary>
    /// What the start of a value is a multiple of in a buffer for Vulkan (std140): of its size
    /// for a scalar, of two scalars for a vector of two, of four for one of three or four. A
    /// matrix is aligned as its columns are, and a column and an element of an array at 16
    /// bytes at least.
    /// </summary>
    /// <param name="std430">True in the element of a buffer of elements: nothing is filled up to 16 bytes there.</param>
    public static int BlockAlignment(ShaderValueType type, bool inArray, bool std430 = false)
    {
        int scalar = ScalarSize(type);

        // A matrix is kept by columns: each is a vector of as many numbers as the matrix has rows.
        int components = type.IsMatrix ? type.Rows : type.Columns;
        int alignment = components == 1 ? scalar : components == 2 ? 2 * scalar : 4 * scalar;
        return (type.IsMatrix || inArray) && !std430 ? RoundUp(alignment, RegisterSize) : alignment;
    }

    /// <summary>
    /// Puts a value, or an array of them, into a buffer for Vulkan (std140) from
    /// <paramref name="offset"/> on: returns where it starts, and moves the offset behind it.
    /// </summary>
    /// <param name="std430">True in the element of a buffer of elements (std430).</param>
    public static int PlaceInBlock(ShaderValueType type, int arrayLength, ref int offset, out int size, bool std430 = false)
    {
        int alignment = BlockAlignment(type, arrayLength > 0, std430);

        // An element of an array takes its size filled up to its alignment: 16 bytes for three floats, and in std140 16 bytes at least.
        int one = type.IsMatrix ? type.Columns * alignment : arrayLength > 0 ? RoundUp(type.Columns * ScalarSize(type), alignment) : type.Columns * ScalarSize(type);
        size = one * Math.Max(1, arrayLength);
        int start = RoundUp(offset, alignment);
        offset = start + size;
        return start;
    }

    /// <summary>
    /// Puts a value, or an array of them, into the element of a buffer of elements of Direct3D
    /// from <paramref name="offset"/> on: returns where it starts, and moves the offset behind
    /// it. A value starts at a multiple of the size of its numbers and takes those numbers and
    /// nothing else (fxc and dxc agree).
    /// </summary>
    public static int PlaceInElement(ShaderValueType type, int arrayLength, ref int offset, out int size)
    {
        int scalar = ScalarSize(type);
        size = type.ComponentCount * scalar * Math.Max(1, arrayLength);
        int start = RoundUp(offset, scalar);
        offset = start + size;
        return start;
    }

    /// <summary>The registers one value takes before HLSL 4.0.</summary>
    public static int Registers(ShaderValueType type) => type.IsMatrix ? type.Columns : 1;

    /// <summary>
    /// The bytes of a value as a constant buffer or the registers hold it, from its components
    /// in the order they are written (a matrix by rows).
    /// </summary>
    /// <param name="registers">True before HLSL 4.0: every register holds floats, whatever the type of the value.</param>
    public static byte[] Bytes(ShaderValueType type, IReadOnlyList<HlslNumber> components, bool registers)
    {
        int scalar = registers ? 4 : ScalarSize(type);
        int size = registers ? Registers(type) * RegisterSize : BufferSize(type);
        var bytes = new byte[size];
        for (int row = 0; row < type.Rows; row++)
        {
            for (int column = 0; column < type.Columns; column++)
            {
                HlslNumber number = components[(row * type.Columns) + column];
                double component = number.Value;

                // A vector is one row, in one register; a matrix has a register for each column.
                int at = type.IsMatrix ? (column * RegisterSize) + (row * scalar) : column * scalar;
                ShaderScalarType kind = registers ? ShaderScalarType.Float : type.Scalar;
                switch (kind)
                {
                    case ShaderScalarType.Float:
                        BitConverter.TryWriteBytes(new Span<byte>(bytes, at, 4), (float)component);
                        break;
                    case ShaderScalarType.Double:
                        BitConverter.TryWriteBytes(new Span<byte>(bytes, at, 8), component);
                        break;
                    case ShaderScalarType.Int64:
                    case ShaderScalarType.UInt64:
                        BitConverter.TryWriteBytes(new Span<byte>(bytes, at, 8), number.AsBits());
                        break;
                    case ShaderScalarType.UInt:
                        BitConverter.TryWriteBytes(new Span<byte>(bytes, at, 4), (uint)component);
                        break;
                    case ShaderScalarType.Bool:
                        // True is every bit set: what fxc itself stores for "bool Enabled = true;".
                        BitConverter.TryWriteBytes(new Span<byte>(bytes, at, 4), component != 0 ? -1 : 0);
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

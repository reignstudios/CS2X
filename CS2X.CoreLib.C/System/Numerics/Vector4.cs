#pragma warning disable CS0660 // == and != without Equals(object): a value type is no object in CS2X

namespace System.Numerics
{
    // Four floats. Native code (Native/cs2x_vectors.h): a Vector4 is the same C type as a
    // Vector128<float> of System.Runtime.Intrinsics, a SIMD register on x64 and a struct of four
    // floats everywhere else and with "cs2x --no-simd", and its operations on all four floats
    // are the functions of Vector128<float>.
    //
    // X, Y, Z and W are properties here (fields in .NET): a C compiler keeps a SIMD register as
    // a whole, so an element is read and written through a function. "ref vector.X" and
    // "out vector.X" therefore do not exist.
    //
    // A value type and no object, so it has no Equals(object).

    [CS2X.Native("cs2x_vector4")]
    [CS2X.NativeFeature("vectors-128")]
    public struct Vector4
    {
        [CS2X.Native("cs2x_vector4_create")]
        public extern Vector4(float x, float y, float z, float w);

        [CS2X.Native("cs2x_vector128_single_create")]
        public extern Vector4(float value);

        public Vector4(Vector3 value, float w)
        {
            this = new Vector4(value.X, value.Y, value.Z, w);
        }

        public Vector4(Vector2 value, float z, float w)
        {
            this = new Vector4(value.X, value.Y, z, w);
        }

        public extern float X { [CS2X.Native("cs2x_vector4_get_x")] get; [CS2X.Native("cs2x_vector4_set_x")] set; }
        public extern float Y { [CS2X.Native("cs2x_vector4_get_y")] get; [CS2X.Native("cs2x_vector4_set_y")] set; }
        public extern float Z { [CS2X.Native("cs2x_vector4_get_z")] get; [CS2X.Native("cs2x_vector4_set_z")] set; }
        public extern float W { [CS2X.Native("cs2x_vector4_get_w")] get; [CS2X.Native("cs2x_vector4_set_w")] set; }

        public static Vector4 Zero { get { return new Vector4(0); } }
        public static Vector4 One { get { return new Vector4(1); } }
        public static Vector4 UnitX { get { return new Vector4(1, 0, 0, 0); } }
        public static Vector4 UnitY { get { return new Vector4(0, 1, 0, 0); } }
        public static Vector4 UnitZ { get { return new Vector4(0, 0, 1, 0); } }
        public static Vector4 UnitW { get { return new Vector4(0, 0, 0, 1); } }

        [CS2X.Native("cs2x_vector128_single_add")]
        public static extern Vector4 operator +(Vector4 left, Vector4 right);

        [CS2X.Native("cs2x_vector128_single_subtract")]
        public static extern Vector4 operator -(Vector4 left, Vector4 right);

        [CS2X.Native("cs2x_vector128_single_multiply")]
        public static extern Vector4 operator *(Vector4 left, Vector4 right);

        public static Vector4 operator *(Vector4 left, float right) { return left * new Vector4(right); }
        public static Vector4 operator *(float left, Vector4 right) { return new Vector4(left) * right; }

        [CS2X.Native("cs2x_vector128_single_divide")]
        public static extern Vector4 operator /(Vector4 left, Vector4 right);

        public static Vector4 operator /(Vector4 left, float right) { return left / new Vector4(right); }

        [CS2X.Native("cs2x_vector128_single_negate")]
        public static extern Vector4 operator -(Vector4 value);

        [CS2X.Native("cs2x_vector128_single_equals_all")]
        public static extern bool operator ==(Vector4 left, Vector4 right);

        public static bool operator !=(Vector4 left, Vector4 right) { return !(left == right); }

        public static Vector4 Add(Vector4 left, Vector4 right) { return left + right; }
        public static Vector4 Subtract(Vector4 left, Vector4 right) { return left - right; }
        public static Vector4 Multiply(Vector4 left, Vector4 right) { return left * right; }
        public static Vector4 Multiply(Vector4 left, float right) { return left * right; }
        public static Vector4 Multiply(float left, Vector4 right) { return left * right; }
        public static Vector4 Divide(Vector4 left, Vector4 right) { return left / right; }
        public static Vector4 Divide(Vector4 left, float right) { return left / right; }
        public static Vector4 Negate(Vector4 value) { return -value; }

        /// <summary>X * X + Y * Y + Z * Z + W * W of the two vectors, added in that order.</summary>
        [CS2X.Native("cs2x_vector128_single_dot")]
        public static extern float Dot(Vector4 left, Vector4 right);

        public float LengthSquared() { return Dot(this, this); }
        public float Length() { return MathF.Sqrt(LengthSquared()); }

        public static float DistanceSquared(Vector4 left, Vector4 right) { return (left - right).LengthSquared(); }
        public static float Distance(Vector4 left, Vector4 right) { return (left - right).Length(); }

        public static Vector4 Normalize(Vector4 value) { return value / value.Length(); }

        /// <summary>For each element "left &lt; right ? left : right".</summary>
        [CS2X.Native("cs2x_vector128_single_min")]
        public static extern Vector4 Min(Vector4 left, Vector4 right);

        /// <summary>For each element "left &gt; right ? left : right".</summary>
        [CS2X.Native("cs2x_vector128_single_max")]
        public static extern Vector4 Max(Vector4 left, Vector4 right);

        [CS2X.Native("cs2x_vector128_single_abs")]
        public static extern Vector4 Abs(Vector4 value);

        [CS2X.Native("cs2x_vector128_single_square_root")]
        public static extern Vector4 SquareRoot(Vector4 value);

        public static Vector4 Clamp(Vector4 value, Vector4 min, Vector4 max) { return Min(Max(value, min), max); }

        /// <summary>The point between two values: left for amount 0 and right for amount 1.</summary>
        public static Vector4 Lerp(Vector4 left, Vector4 right, float amount) { return left + (right - left) * amount; }

        /// <summary>The row vector times the matrix.</summary>
        [CS2X.Native("cs2x_vector4_transform")]
        public static extern Vector4 Transform(Vector4 vector, Matrix4x4 matrix);

        /// <summary>The position (X, Y, Z, 1) times the matrix.</summary>
        public static Vector4 Transform(Vector3 position, Matrix4x4 matrix)
        {
            return Transform(new Vector4(position.X, position.Y, position.Z, 1), matrix);
        }

        /// <summary>The position (X, Y, 0, 1) times the matrix.</summary>
        public static Vector4 Transform(Vector2 position, Matrix4x4 matrix)
        {
            return Transform(new Vector4(position.X, position.Y, 0, 1), matrix);
        }

        [CS2X.Native("cs2x_vector128_single_copy_to")]
        public extern void CopyTo(float[] array, int index);

        public void CopyTo(float[] array)
        {
            CopyTo(array, 0);
        }

        public bool Equals(Vector4 other)
        {
            return this == other;
        }

        public override int GetHashCode()
        {
            return (int)((((uint)X.GetHashCode() * 31 + (uint)Y.GetHashCode()) * 31 + (uint)Z.GetHashCode()) * 31 + (uint)W.GetHashCode());
        }

        public override string ToString()
        {
            return "<" + X + ", " + Y + ", " + Z + ", " + W + ">";
        }
    }
}

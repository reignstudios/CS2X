#pragma warning disable CS0660 // == and != without Equals(object): a value type is no object in CS2X

namespace System.Numerics
{
    // Three floats. A plain struct on every platform: a SIMD register holds four floats, so a
    // Vector3 in one would be 16 bytes where it is 12 now (arrays of them a third larger) or
    // would have to be loaded and stored around every operation, which costs more than the
    // operation saves.
    //
    // A value type and no object, so it has no Equals(object).
    public struct Vector3
    {
        public float X;
        public float Y;
        public float Z;

        public Vector3(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public Vector3(float value)
        {
            X = value;
            Y = value;
            Z = value;
        }

        public Vector3(Vector2 value, float z)
        {
            X = value.X;
            Y = value.Y;
            Z = z;
        }

        public static Vector3 Zero { get { return new Vector3(0, 0, 0); } }
        public static Vector3 One { get { return new Vector3(1, 1, 1); } }
        public static Vector3 UnitX { get { return new Vector3(1, 0, 0); } }
        public static Vector3 UnitY { get { return new Vector3(0, 1, 0); } }
        public static Vector3 UnitZ { get { return new Vector3(0, 0, 1); } }

        public static Vector3 operator +(Vector3 left, Vector3 right) { return new Vector3(left.X + right.X, left.Y + right.Y, left.Z + right.Z); }
        public static Vector3 operator -(Vector3 left, Vector3 right) { return new Vector3(left.X - right.X, left.Y - right.Y, left.Z - right.Z); }
        public static Vector3 operator *(Vector3 left, Vector3 right) { return new Vector3(left.X * right.X, left.Y * right.Y, left.Z * right.Z); }
        public static Vector3 operator *(Vector3 left, float right) { return new Vector3(left.X * right, left.Y * right, left.Z * right); }
        public static Vector3 operator *(float left, Vector3 right) { return new Vector3(left * right.X, left * right.Y, left * right.Z); }
        public static Vector3 operator /(Vector3 left, Vector3 right) { return new Vector3(left.X / right.X, left.Y / right.Y, left.Z / right.Z); }
        public static Vector3 operator /(Vector3 left, float right) { return new Vector3(left.X / right, left.Y / right, left.Z / right); }
        public static Vector3 operator -(Vector3 value) { return new Vector3(-value.X, -value.Y, -value.Z); }
        public static bool operator ==(Vector3 left, Vector3 right) { return left.X == right.X && left.Y == right.Y && left.Z == right.Z; }
        public static bool operator !=(Vector3 left, Vector3 right) { return !(left == right); }

        public static Vector3 Add(Vector3 left, Vector3 right) { return left + right; }
        public static Vector3 Subtract(Vector3 left, Vector3 right) { return left - right; }
        public static Vector3 Multiply(Vector3 left, Vector3 right) { return left * right; }
        public static Vector3 Multiply(Vector3 left, float right) { return left * right; }
        public static Vector3 Multiply(float left, Vector3 right) { return left * right; }
        public static Vector3 Divide(Vector3 left, Vector3 right) { return left / right; }
        public static Vector3 Divide(Vector3 left, float right) { return left / right; }
        public static Vector3 Negate(Vector3 value) { return -value; }

        public static float Dot(Vector3 left, Vector3 right) { return left.X * right.X + left.Y * right.Y + left.Z * right.Z; }

        public static Vector3 Cross(Vector3 left, Vector3 right)
        {
            return new Vector3(
                left.Y * right.Z - left.Z * right.Y,
                left.Z * right.X - left.X * right.Z,
                left.X * right.Y - left.Y * right.X);
        }

        public float LengthSquared() { return Dot(this, this); }
        public float Length() { return MathF.Sqrt(LengthSquared()); }

        public static float DistanceSquared(Vector3 left, Vector3 right) { return (left - right).LengthSquared(); }
        public static float Distance(Vector3 left, Vector3 right) { return (left - right).Length(); }

        public static Vector3 Normalize(Vector3 value) { return value / value.Length(); }

        public static Vector3 Min(Vector3 left, Vector3 right) { return new Vector3(MathF.Min(left.X, right.X), MathF.Min(left.Y, right.Y), MathF.Min(left.Z, right.Z)); }
        public static Vector3 Max(Vector3 left, Vector3 right) { return new Vector3(MathF.Max(left.X, right.X), MathF.Max(left.Y, right.Y), MathF.Max(left.Z, right.Z)); }
        public static Vector3 Abs(Vector3 value) { return new Vector3(MathF.Abs(value.X), MathF.Abs(value.Y), MathF.Abs(value.Z)); }
        public static Vector3 SquareRoot(Vector3 value) { return new Vector3(MathF.Sqrt(value.X), MathF.Sqrt(value.Y), MathF.Sqrt(value.Z)); }
        public static Vector3 Clamp(Vector3 value, Vector3 min, Vector3 max) { return Min(Max(value, min), max); }

        /// <summary>The point between two values: left for amount 0 and right for amount 1.</summary>
        public static Vector3 Lerp(Vector3 left, Vector3 right, float amount) { return left + (right - left) * amount; }

        /// <summary>The vector mirrored at a surface with the given normal.</summary>
        public static Vector3 Reflect(Vector3 vector, Vector3 normal) { return vector - normal * (2 * Dot(vector, normal)); }

        /// <summary>The position moved by a matrix (the position is the row vector (X, Y, Z, 1)).</summary>
        public static Vector3 Transform(Vector3 position, Matrix4x4 matrix)
        {
            Vector4 result = Vector4.Transform(new Vector4(position.X, position.Y, position.Z, 1), matrix);
            return new Vector3(result.X, result.Y, result.Z);
        }

        /// <summary>The direction turned by a matrix (the direction is the row vector (X, Y, Z, 0), so it is not moved).</summary>
        public static Vector3 TransformNormal(Vector3 normal, Matrix4x4 matrix)
        {
            Vector4 result = Vector4.Transform(new Vector4(normal.X, normal.Y, normal.Z, 0), matrix);
            return new Vector3(result.X, result.Y, result.Z);
        }

        /// <summary>The vector turned by a rotation.</summary>
        public static Vector3 Transform(Vector3 value, Quaternion rotation)
        {
            Vector3 axis = new Vector3(rotation.X, rotation.Y, rotation.Z);
            Vector3 once = Cross(axis, value);
            Vector3 twice = Cross(axis, once);
            return value + (once * rotation.W + twice) * 2;
        }

        public void CopyTo(float[] array)
        {
            CopyTo(array, 0);
        }

        public void CopyTo(float[] array, int index)
        {
            array[index] = X;
            array[index + 1] = Y;
            array[index + 2] = Z;
        }

        public bool Equals(Vector3 other)
        {
            return this == other;
        }

        public override int GetHashCode()
        {
            return (int)(((uint)X.GetHashCode() * 31 + (uint)Y.GetHashCode()) * 31 + (uint)Z.GetHashCode());
        }

        public override string ToString()
        {
            return "<" + X + ", " + Y + ", " + Z + ">";
        }
    }
}

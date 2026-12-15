#pragma warning disable CS0660 // == and != without Equals(object): a value type is no object in CS2X

namespace System.Numerics
{
    // Four floats, computed in C#: this target has no SIMD instructions. X, Y, Z and W are
    // fields, as in .NET.
    //
    // A value type and no object, so it has no Equals(object).
    public struct Vector4
    {
        public float X;
        public float Y;
        public float Z;
        public float W;

        public Vector4(float x, float y, float z, float w)
        {
            X = x;
            Y = y;
            Z = z;
            W = w;
        }

        public Vector4(float value)
        {
            X = value;
            Y = value;
            Z = value;
            W = value;
        }

        public Vector4(Vector3 value, float w)
        {
            X = value.X;
            Y = value.Y;
            Z = value.Z;
            W = w;
        }

        public Vector4(Vector2 value, float z, float w)
        {
            X = value.X;
            Y = value.Y;
            Z = z;
            W = w;
        }

        public static Vector4 Zero { get { return new Vector4(0); } }
        public static Vector4 One { get { return new Vector4(1); } }
        public static Vector4 UnitX { get { return new Vector4(1, 0, 0, 0); } }
        public static Vector4 UnitY { get { return new Vector4(0, 1, 0, 0); } }
        public static Vector4 UnitZ { get { return new Vector4(0, 0, 1, 0); } }
        public static Vector4 UnitW { get { return new Vector4(0, 0, 0, 1); } }

        public static Vector4 operator +(Vector4 left, Vector4 right) { return new Vector4(left.X + right.X, left.Y + right.Y, left.Z + right.Z, left.W + right.W); }
        public static Vector4 operator -(Vector4 left, Vector4 right) { return new Vector4(left.X - right.X, left.Y - right.Y, left.Z - right.Z, left.W - right.W); }
        public static Vector4 operator *(Vector4 left, Vector4 right) { return new Vector4(left.X * right.X, left.Y * right.Y, left.Z * right.Z, left.W * right.W); }
        public static Vector4 operator *(Vector4 left, float right) { return new Vector4(left.X * right, left.Y * right, left.Z * right, left.W * right); }
        public static Vector4 operator *(float left, Vector4 right) { return new Vector4(left * right.X, left * right.Y, left * right.Z, left * right.W); }
        public static Vector4 operator /(Vector4 left, Vector4 right) { return new Vector4(left.X / right.X, left.Y / right.Y, left.Z / right.Z, left.W / right.W); }
        public static Vector4 operator /(Vector4 left, float right) { return new Vector4(left.X / right, left.Y / right, left.Z / right, left.W / right); }
        public static Vector4 operator -(Vector4 value) { return new Vector4(-value.X, -value.Y, -value.Z, -value.W); }

        public static bool operator ==(Vector4 left, Vector4 right) { return left.X == right.X && left.Y == right.Y && left.Z == right.Z && left.W == right.W; }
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
        public static float Dot(Vector4 left, Vector4 right) { return left.X * right.X + left.Y * right.Y + left.Z * right.Z + left.W * right.W; }

        public float LengthSquared() { return Dot(this, this); }
        public float Length() { return MathF.Sqrt(LengthSquared()); }

        public static float DistanceSquared(Vector4 left, Vector4 right) { return (left - right).LengthSquared(); }
        public static float Distance(Vector4 left, Vector4 right) { return (left - right).Length(); }

        public static Vector4 Normalize(Vector4 value) { return value / value.Length(); }

        /// <summary>For each element "left &lt; right ? left : right".</summary>
        public static Vector4 Min(Vector4 left, Vector4 right)
        {
            return new Vector4(left.X < right.X ? left.X : right.X, left.Y < right.Y ? left.Y : right.Y, left.Z < right.Z ? left.Z : right.Z, left.W < right.W ? left.W : right.W);
        }

        /// <summary>For each element "left &gt; right ? left : right".</summary>
        public static Vector4 Max(Vector4 left, Vector4 right)
        {
            return new Vector4(left.X > right.X ? left.X : right.X, left.Y > right.Y ? left.Y : right.Y, left.Z > right.Z ? left.Z : right.Z, left.W > right.W ? left.W : right.W);
        }

        public static Vector4 Abs(Vector4 value) { return new Vector4(Magnitude(value.X), Magnitude(value.Y), Magnitude(value.Z), Magnitude(value.W)); }

        // "+ 0" makes the 0 of a -0, which has no sign to lose in a comparison.
        private static float Magnitude(float value) { return value < 0 ? -value : value + 0; }

        public static Vector4 SquareRoot(Vector4 value) { return new Vector4(MathF.Sqrt(value.X), MathF.Sqrt(value.Y), MathF.Sqrt(value.Z), MathF.Sqrt(value.W)); }

        public static Vector4 Clamp(Vector4 value, Vector4 min, Vector4 max) { return Min(Max(value, min), max); }

        /// <summary>The point between two values: left for amount 0 and right for amount 1.</summary>
        public static Vector4 Lerp(Vector4 left, Vector4 right, float amount) { return left + (right - left) * amount; }

        /// <summary>The row vector times the matrix: X * row 1 + Y * row 2 + Z * row 3 + W * row 4, added in that order.</summary>
        public static Vector4 Transform(Vector4 vector, Matrix4x4 matrix)
        {
            return new Vector4(
                vector.X * matrix.M11 + vector.Y * matrix.M21 + vector.Z * matrix.M31 + vector.W * matrix.M41,
                vector.X * matrix.M12 + vector.Y * matrix.M22 + vector.Z * matrix.M32 + vector.W * matrix.M42,
                vector.X * matrix.M13 + vector.Y * matrix.M23 + vector.Z * matrix.M33 + vector.W * matrix.M43,
                vector.X * matrix.M14 + vector.Y * matrix.M24 + vector.Z * matrix.M34 + vector.W * matrix.M44);
        }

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

        public void CopyTo(float[] array, int index)
        {
            array[index] = X;
            array[index + 1] = Y;
            array[index + 2] = Z;
            array[index + 3] = W;
        }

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

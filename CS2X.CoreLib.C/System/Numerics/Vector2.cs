#pragma warning disable CS0660 // == and != without Equals(object): a value type is no object in CS2X

namespace System.Numerics
{
    // Two floats. A plain struct on every platform: two floats are half a SIMD register, and
    // code that keeps them in one is slower than code that computes with the two floats.
    //
    // A value type and no object, so it has no Equals(object).
    public struct Vector2
    {
        public float X;
        public float Y;

        public Vector2(float x, float y)
        {
            X = x;
            Y = y;
        }

        public Vector2(float value)
        {
            X = value;
            Y = value;
        }

        public static Vector2 Zero { get { return new Vector2(0, 0); } }
        public static Vector2 One { get { return new Vector2(1, 1); } }
        public static Vector2 UnitX { get { return new Vector2(1, 0); } }
        public static Vector2 UnitY { get { return new Vector2(0, 1); } }

        public static Vector2 operator +(Vector2 left, Vector2 right) { return new Vector2(left.X + right.X, left.Y + right.Y); }
        public static Vector2 operator -(Vector2 left, Vector2 right) { return new Vector2(left.X - right.X, left.Y - right.Y); }
        public static Vector2 operator *(Vector2 left, Vector2 right) { return new Vector2(left.X * right.X, left.Y * right.Y); }
        public static Vector2 operator *(Vector2 left, float right) { return new Vector2(left.X * right, left.Y * right); }
        public static Vector2 operator *(float left, Vector2 right) { return new Vector2(left * right.X, left * right.Y); }
        public static Vector2 operator /(Vector2 left, Vector2 right) { return new Vector2(left.X / right.X, left.Y / right.Y); }
        public static Vector2 operator /(Vector2 left, float right) { return new Vector2(left.X / right, left.Y / right); }
        public static Vector2 operator -(Vector2 value) { return new Vector2(-value.X, -value.Y); }
        public static bool operator ==(Vector2 left, Vector2 right) { return left.X == right.X && left.Y == right.Y; }
        public static bool operator !=(Vector2 left, Vector2 right) { return !(left == right); }

        public static Vector2 Add(Vector2 left, Vector2 right) { return left + right; }
        public static Vector2 Subtract(Vector2 left, Vector2 right) { return left - right; }
        public static Vector2 Multiply(Vector2 left, Vector2 right) { return left * right; }
        public static Vector2 Multiply(Vector2 left, float right) { return left * right; }
        public static Vector2 Multiply(float left, Vector2 right) { return left * right; }
        public static Vector2 Divide(Vector2 left, Vector2 right) { return left / right; }
        public static Vector2 Divide(Vector2 left, float right) { return left / right; }
        public static Vector2 Negate(Vector2 value) { return -value; }

        public static float Dot(Vector2 left, Vector2 right) { return left.X * right.X + left.Y * right.Y; }

        public float LengthSquared() { return Dot(this, this); }
        public float Length() { return MathF.Sqrt(LengthSquared()); }

        public static float DistanceSquared(Vector2 left, Vector2 right) { return (left - right).LengthSquared(); }
        public static float Distance(Vector2 left, Vector2 right) { return (left - right).Length(); }

        public static Vector2 Normalize(Vector2 value) { return value / value.Length(); }

        public static Vector2 Min(Vector2 left, Vector2 right) { return new Vector2(MathF.Min(left.X, right.X), MathF.Min(left.Y, right.Y)); }
        public static Vector2 Max(Vector2 left, Vector2 right) { return new Vector2(MathF.Max(left.X, right.X), MathF.Max(left.Y, right.Y)); }
        public static Vector2 Abs(Vector2 value) { return new Vector2(MathF.Abs(value.X), MathF.Abs(value.Y)); }
        public static Vector2 SquareRoot(Vector2 value) { return new Vector2(MathF.Sqrt(value.X), MathF.Sqrt(value.Y)); }
        public static Vector2 Clamp(Vector2 value, Vector2 min, Vector2 max) { return Min(Max(value, min), max); }

        /// <summary>The point between two values: left for amount 0 and right for amount 1.</summary>
        public static Vector2 Lerp(Vector2 left, Vector2 right, float amount) { return left + (right - left) * amount; }

        /// <summary>The vector mirrored at a surface with the given normal.</summary>
        public static Vector2 Reflect(Vector2 vector, Vector2 normal) { return vector - normal * (2 * Dot(vector, normal)); }

        public void CopyTo(float[] array)
        {
            CopyTo(array, 0);
        }

        public void CopyTo(float[] array, int index)
        {
            array[index] = X;
            array[index + 1] = Y;
        }

        public bool Equals(Vector2 other)
        {
            return this == other;
        }

        public override int GetHashCode()
        {
            return (int)((uint)X.GetHashCode() * 31 + (uint)Y.GetHashCode());
        }

        public override string ToString()
        {
            return "<" + X + ", " + Y + ">";
        }
    }
}

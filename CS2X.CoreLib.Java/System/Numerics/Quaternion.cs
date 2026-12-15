#pragma warning disable CS0660 // == and != without Equals(object): a value type is no object in CS2X

namespace System.Numerics
{
    // A rotation as four floats, computed in C#: this target has no SIMD instructions. X, Y, Z
    // and W are fields, as in .NET.
    //
    // A value type and no object, so it has no Equals(object).
    public struct Quaternion
    {
        public float X;
        public float Y;
        public float Z;
        public float W;

        public Quaternion(float x, float y, float z, float w)
        {
            X = x;
            Y = y;
            Z = z;
            W = w;
        }

        /// <summary>No rotation.</summary>
        public static Quaternion Identity { get { return new Quaternion(0, 0, 0, 1); } }

        public bool IsIdentity { get { return this == Identity; } }

        public static Quaternion operator +(Quaternion left, Quaternion right) { return new Quaternion(left.X + right.X, left.Y + right.Y, left.Z + right.Z, left.W + right.W); }

        public static Quaternion operator -(Quaternion left, Quaternion right) { return new Quaternion(left.X - right.X, left.Y - right.Y, left.Z - right.Z, left.W - right.W); }

        public static Quaternion operator -(Quaternion value) { return new Quaternion(-value.X, -value.Y, -value.Z, -value.W); }

        public static Quaternion operator *(Quaternion left, float right) { return new Quaternion(left.X * right, left.Y * right, left.Z * right, left.W * right); }

        /// <summary>The rotation "right" followed by the rotation "left".</summary>
        public static Quaternion operator *(Quaternion left, Quaternion right)
        {
            float lx = left.X, ly = left.Y, lz = left.Z, lw = left.W;
            float rx = right.X, ry = right.Y, rz = right.Z, rw = right.W;
            return new Quaternion(
                lx * rw + rx * lw + (ly * rz - lz * ry),
                ly * rw + ry * lw + (lz * rx - lx * rz),
                lz * rw + rz * lw + (lx * ry - ly * rx),
                lw * rw - (lx * rx + ly * ry + lz * rz));
        }

        public static bool operator ==(Quaternion left, Quaternion right) { return left.X == right.X && left.Y == right.Y && left.Z == right.Z && left.W == right.W; }

        public static bool operator !=(Quaternion left, Quaternion right) { return !(left == right); }

        public static Quaternion Add(Quaternion left, Quaternion right) { return left + right; }
        public static Quaternion Subtract(Quaternion left, Quaternion right) { return left - right; }
        public static Quaternion Negate(Quaternion value) { return -value; }
        public static Quaternion Multiply(Quaternion left, Quaternion right) { return left * right; }
        public static Quaternion Multiply(Quaternion left, float right) { return left * right; }

        /// <summary>The rotation "left" followed by the rotation "right".</summary>
        public static Quaternion Concatenate(Quaternion left, Quaternion right) { return right * left; }

        /// <summary>X * X + Y * Y + Z * Z + W * W of the two rotations, added in that order.</summary>
        public static float Dot(Quaternion left, Quaternion right) { return left.X * right.X + left.Y * right.Y + left.Z * right.Z + left.W * right.W; }

        public float LengthSquared() { return Dot(this, this); }
        public float Length() { return MathF.Sqrt(LengthSquared()); }

        public static Quaternion Normalize(Quaternion value) { return value * (1 / value.Length()); }

        /// <summary>The opposite rotation of a rotation of length 1.</summary>
        public static Quaternion Conjugate(Quaternion value) { return new Quaternion(-value.X, -value.Y, -value.Z, value.W); }

        /// <summary>The opposite rotation.</summary>
        public static Quaternion Inverse(Quaternion value) { return Conjugate(value) * (1 / value.LengthSquared()); }

        /// <summary>The rotation by an angle (in radians) around an axis of length 1.</summary>
        public static Quaternion CreateFromAxisAngle(Vector3 axis, float angle)
        {
            float sin = MathF.Sin(angle * 0.5f);
            return new Quaternion(axis.X * sin, axis.Y * sin, axis.Z * sin, MathF.Cos(angle * 0.5f));
        }

        /// <summary>The rotation by roll around the Z axis, then pitch around the X axis, then yaw around the Y axis (in radians).</summary>
        public static Quaternion CreateFromYawPitchRoll(float yaw, float pitch, float roll)
        {
            float sr = MathF.Sin(roll * 0.5f), cr = MathF.Cos(roll * 0.5f);
            float sp = MathF.Sin(pitch * 0.5f), cp = MathF.Cos(pitch * 0.5f);
            float sy = MathF.Sin(yaw * 0.5f), cy = MathF.Cos(yaw * 0.5f);
            return new Quaternion(
                cy * sp * cr + sy * cp * sr,
                sy * cp * cr - cy * sp * sr,
                cy * cp * sr - sy * sp * cr,
                cy * cp * cr + sy * sp * sr);
        }

        public bool Equals(Quaternion other)
        {
            return this == other;
        }

        public override int GetHashCode()
        {
            return (int)((((uint)X.GetHashCode() * 31 + (uint)Y.GetHashCode()) * 31 + (uint)Z.GetHashCode()) * 31 + (uint)W.GetHashCode());
        }

        public override string ToString()
        {
            return "{X:" + X + " Y:" + Y + " Z:" + Z + " W:" + W + "}";
        }
    }
}

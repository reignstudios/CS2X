#pragma warning disable CS0660 // == and != without Equals(object): a value type is no object in CS2X

namespace System.Numerics
{
    // A rotation as four floats. Native code like Vector4 (Native/cs2x_vectors.h) and the same C
    // type: adding, scaling, the dot product and the length compute with all four floats at
    // once, the product of two rotations with the single floats.
    //
    // X, Y, Z and W are properties here (fields in .NET), as for Vector4.
    //
    // A value type and no object, so it has no Equals(object).

    [CS2X.Native("cs2x_quaternion")]
    [CS2X.NativeFeature("vectors-128")]
    public struct Quaternion
    {
        [CS2X.Native("cs2x_vector4_create")]
        public extern Quaternion(float x, float y, float z, float w);

        public extern float X { [CS2X.Native("cs2x_vector4_get_x")] get; [CS2X.Native("cs2x_vector4_set_x")] set; }
        public extern float Y { [CS2X.Native("cs2x_vector4_get_y")] get; [CS2X.Native("cs2x_vector4_set_y")] set; }
        public extern float Z { [CS2X.Native("cs2x_vector4_get_z")] get; [CS2X.Native("cs2x_vector4_set_z")] set; }
        public extern float W { [CS2X.Native("cs2x_vector4_get_w")] get; [CS2X.Native("cs2x_vector4_set_w")] set; }

        /// <summary>No rotation.</summary>
        public static Quaternion Identity { get { return new Quaternion(0, 0, 0, 1); } }

        public bool IsIdentity { get { return this == Identity; } }

        [CS2X.Native("cs2x_vector128_single_add")]
        public static extern Quaternion operator +(Quaternion left, Quaternion right);

        [CS2X.Native("cs2x_vector128_single_subtract")]
        public static extern Quaternion operator -(Quaternion left, Quaternion right);

        [CS2X.Native("cs2x_vector128_single_negate")]
        public static extern Quaternion operator -(Quaternion value);

        [CS2X.Native("cs2x_vector128_single_multiply")]
        private static extern Quaternion Scale(Quaternion left, Quaternion right);

        public static Quaternion operator *(Quaternion left, float right) { return Scale(left, new Quaternion(right, right, right, right)); }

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

        [CS2X.Native("cs2x_vector128_single_equals_all")]
        public static extern bool operator ==(Quaternion left, Quaternion right);

        public static bool operator !=(Quaternion left, Quaternion right) { return !(left == right); }

        public static Quaternion Add(Quaternion left, Quaternion right) { return left + right; }
        public static Quaternion Subtract(Quaternion left, Quaternion right) { return left - right; }
        public static Quaternion Negate(Quaternion value) { return -value; }
        public static Quaternion Multiply(Quaternion left, Quaternion right) { return left * right; }
        public static Quaternion Multiply(Quaternion left, float right) { return left * right; }

        /// <summary>The rotation "left" followed by the rotation "right".</summary>
        public static Quaternion Concatenate(Quaternion left, Quaternion right) { return right * left; }

        [CS2X.Native("cs2x_vector128_single_dot")]
        public static extern float Dot(Quaternion left, Quaternion right);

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

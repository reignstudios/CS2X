#pragma warning disable CS0660 // == and != without Equals(object): a value type is no object in CS2X

namespace System.Numerics
{
    // A matrix of four rows and four columns of floats, for moving, turning and scaling points
    // in space. A point is a row vector and is multiplied from the left ("vector * matrix"), so
    // the translation is the fourth row, and "a * b" does a first and then b. This is what .NET
    // does.
    //
    // Sixteen fields, and all of it is the C# here: this target has no SIMD instructions.
    //
    // A value type and no object, so it has no Equals(object).
    public struct Matrix4x4
    {
        public float M11;
        public float M12;
        public float M13;
        public float M14;
        public float M21;
        public float M22;
        public float M23;
        public float M24;
        public float M31;
        public float M32;
        public float M33;
        public float M34;
        public float M41;
        public float M42;
        public float M43;
        public float M44;

        public Matrix4x4(
            float m11, float m12, float m13, float m14,
            float m21, float m22, float m23, float m24,
            float m31, float m32, float m33, float m34,
            float m41, float m42, float m43, float m44)
        {
            M11 = m11; M12 = m12; M13 = m13; M14 = m14;
            M21 = m21; M22 = m22; M23 = m23; M24 = m24;
            M31 = m31; M32 = m32; M33 = m33; M34 = m34;
            M41 = m41; M42 = m42; M43 = m43; M44 = m44;
        }

        /// <summary>The matrix that changes nothing.</summary>
        public static Matrix4x4 Identity
        {
            get { return new Matrix4x4(1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1); }
        }

        public bool IsIdentity { get { return this == Identity; } }

        /// <summary>How far the matrix moves a point: its fourth row.</summary>
        public Vector3 Translation
        {
            get { return new Vector3(M41, M42, M43); }
            set
            {
                M41 = value.X;
                M42 = value.Y;
                M43 = value.Z;
            }
        }

        /// <summary>The matrix that does "left" first and then "right".</summary>
        public static Matrix4x4 operator *(Matrix4x4 left, Matrix4x4 right)
        {
            // Each row of the result is the row of "left" times the matrix "right", added in the order of the columns.
            return new Matrix4x4(
                left.M11 * right.M11 + left.M12 * right.M21 + left.M13 * right.M31 + left.M14 * right.M41,
                left.M11 * right.M12 + left.M12 * right.M22 + left.M13 * right.M32 + left.M14 * right.M42,
                left.M11 * right.M13 + left.M12 * right.M23 + left.M13 * right.M33 + left.M14 * right.M43,
                left.M11 * right.M14 + left.M12 * right.M24 + left.M13 * right.M34 + left.M14 * right.M44,
                left.M21 * right.M11 + left.M22 * right.M21 + left.M23 * right.M31 + left.M24 * right.M41,
                left.M21 * right.M12 + left.M22 * right.M22 + left.M23 * right.M32 + left.M24 * right.M42,
                left.M21 * right.M13 + left.M22 * right.M23 + left.M23 * right.M33 + left.M24 * right.M43,
                left.M21 * right.M14 + left.M22 * right.M24 + left.M23 * right.M34 + left.M24 * right.M44,
                left.M31 * right.M11 + left.M32 * right.M21 + left.M33 * right.M31 + left.M34 * right.M41,
                left.M31 * right.M12 + left.M32 * right.M22 + left.M33 * right.M32 + left.M34 * right.M42,
                left.M31 * right.M13 + left.M32 * right.M23 + left.M33 * right.M33 + left.M34 * right.M43,
                left.M31 * right.M14 + left.M32 * right.M24 + left.M33 * right.M34 + left.M34 * right.M44,
                left.M41 * right.M11 + left.M42 * right.M21 + left.M43 * right.M31 + left.M44 * right.M41,
                left.M41 * right.M12 + left.M42 * right.M22 + left.M43 * right.M32 + left.M44 * right.M42,
                left.M41 * right.M13 + left.M42 * right.M23 + left.M43 * right.M33 + left.M44 * right.M43,
                left.M41 * right.M14 + left.M42 * right.M24 + left.M43 * right.M34 + left.M44 * right.M44);
        }

        public static Matrix4x4 operator *(Matrix4x4 left, float right)
        {
            return new Matrix4x4(
                left.M11 * right, left.M12 * right, left.M13 * right, left.M14 * right,
                left.M21 * right, left.M22 * right, left.M23 * right, left.M24 * right,
                left.M31 * right, left.M32 * right, left.M33 * right, left.M34 * right,
                left.M41 * right, left.M42 * right, left.M43 * right, left.M44 * right);
        }

        public static Matrix4x4 operator +(Matrix4x4 left, Matrix4x4 right)
        {
            return new Matrix4x4(
                left.M11 + right.M11, left.M12 + right.M12, left.M13 + right.M13, left.M14 + right.M14,
                left.M21 + right.M21, left.M22 + right.M22, left.M23 + right.M23, left.M24 + right.M24,
                left.M31 + right.M31, left.M32 + right.M32, left.M33 + right.M33, left.M34 + right.M34,
                left.M41 + right.M41, left.M42 + right.M42, left.M43 + right.M43, left.M44 + right.M44);
        }

        public static Matrix4x4 operator -(Matrix4x4 left, Matrix4x4 right)
        {
            return new Matrix4x4(
                left.M11 - right.M11, left.M12 - right.M12, left.M13 - right.M13, left.M14 - right.M14,
                left.M21 - right.M21, left.M22 - right.M22, left.M23 - right.M23, left.M24 - right.M24,
                left.M31 - right.M31, left.M32 - right.M32, left.M33 - right.M33, left.M34 - right.M34,
                left.M41 - right.M41, left.M42 - right.M42, left.M43 - right.M43, left.M44 - right.M44);
        }

        public static Matrix4x4 operator -(Matrix4x4 value)
        {
            return new Matrix4x4(
                -value.M11, -value.M12, -value.M13, -value.M14,
                -value.M21, -value.M22, -value.M23, -value.M24,
                -value.M31, -value.M32, -value.M33, -value.M34,
                -value.M41, -value.M42, -value.M43, -value.M44);
        }

        public static bool operator ==(Matrix4x4 left, Matrix4x4 right)
        {
            return left.M11 == right.M11 && left.M12 == right.M12 && left.M13 == right.M13 && left.M14 == right.M14
                && left.M21 == right.M21 && left.M22 == right.M22 && left.M23 == right.M23 && left.M24 == right.M24
                && left.M31 == right.M31 && left.M32 == right.M32 && left.M33 == right.M33 && left.M34 == right.M34
                && left.M41 == right.M41 && left.M42 == right.M42 && left.M43 == right.M43 && left.M44 == right.M44;
        }

        public static bool operator !=(Matrix4x4 left, Matrix4x4 right) { return !(left == right); }

        public static Matrix4x4 Multiply(Matrix4x4 left, Matrix4x4 right) { return left * right; }
        public static Matrix4x4 Multiply(Matrix4x4 left, float right) { return left * right; }
        public static Matrix4x4 Add(Matrix4x4 left, Matrix4x4 right) { return left + right; }
        public static Matrix4x4 Subtract(Matrix4x4 left, Matrix4x4 right) { return left - right; }
        public static Matrix4x4 Negate(Matrix4x4 value) { return -value; }

        /// <summary>The matrix with its rows as columns.</summary>
        public static Matrix4x4 Transpose(Matrix4x4 matrix)
        {
            return new Matrix4x4(
                matrix.M11, matrix.M21, matrix.M31, matrix.M41,
                matrix.M12, matrix.M22, matrix.M32, matrix.M42,
                matrix.M13, matrix.M23, matrix.M33, matrix.M43,
                matrix.M14, matrix.M24, matrix.M34, matrix.M44);
        }

        public static Matrix4x4 CreateTranslation(float x, float y, float z)
        {
            return new Matrix4x4(1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, x, y, z, 1);
        }

        public static Matrix4x4 CreateTranslation(Vector3 position)
        {
            return CreateTranslation(position.X, position.Y, position.Z);
        }

        public static Matrix4x4 CreateScale(float x, float y, float z)
        {
            return new Matrix4x4(x, 0, 0, 0, 0, y, 0, 0, 0, 0, z, 0, 0, 0, 0, 1);
        }

        public static Matrix4x4 CreateScale(Vector3 scales)
        {
            return CreateScale(scales.X, scales.Y, scales.Z);
        }

        public static Matrix4x4 CreateScale(float scale)
        {
            return CreateScale(scale, scale, scale);
        }

        /// <summary>The rotation around the X axis by an angle in radians.</summary>
        public static Matrix4x4 CreateRotationX(float radians)
        {
            float c = MathF.Cos(radians), s = MathF.Sin(radians);
            return new Matrix4x4(1, 0, 0, 0, 0, c, s, 0, 0, -s, c, 0, 0, 0, 0, 1);
        }

        /// <summary>The rotation around the Y axis by an angle in radians.</summary>
        public static Matrix4x4 CreateRotationY(float radians)
        {
            float c = MathF.Cos(radians), s = MathF.Sin(radians);
            return new Matrix4x4(c, 0, -s, 0, 0, 1, 0, 0, s, 0, c, 0, 0, 0, 0, 1);
        }

        /// <summary>The rotation around the Z axis by an angle in radians.</summary>
        public static Matrix4x4 CreateRotationZ(float radians)
        {
            float c = MathF.Cos(radians), s = MathF.Sin(radians);
            return new Matrix4x4(c, s, 0, 0, -s, c, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1);
        }

        public static Matrix4x4 CreateFromQuaternion(Quaternion rotation)
        {
            float x = rotation.X, y = rotation.Y, z = rotation.Z, w = rotation.W;
            float xx = x * x, yy = y * y, zz = z * z;
            float xy = x * y, wz = z * w, xz = z * x, wy = y * w, yz = y * z, wx = x * w;
            return new Matrix4x4(
                1 - 2 * (yy + zz), 2 * (xy + wz), 2 * (xz - wy), 0,
                2 * (xy - wz), 1 - 2 * (zz + xx), 2 * (yz + wx), 0,
                2 * (xz + wy), 2 * (yz - wx), 1 - 2 * (yy + xx), 0,
                0, 0, 0, 1);
        }

        /// <summary>The view of a camera at a position that looks at a target.</summary>
        public static Matrix4x4 CreateLookAt(Vector3 cameraPosition, Vector3 cameraTarget, Vector3 cameraUpVector)
        {
            Vector3 z = Vector3.Normalize(cameraPosition - cameraTarget);
            Vector3 x = Vector3.Normalize(Vector3.Cross(cameraUpVector, z));
            Vector3 y = Vector3.Cross(z, x);
            return new Matrix4x4(
                x.X, y.X, z.X, 0,
                x.Y, y.Y, z.Y, 0,
                x.Z, y.Z, z.Z, 0,
                -Vector3.Dot(x, cameraPosition), -Vector3.Dot(y, cameraPosition), -Vector3.Dot(z, cameraPosition), 1);
        }

        /// <summary>A perspective projection with a field of view (in radians, from top to bottom).</summary>
        public static Matrix4x4 CreatePerspectiveFieldOfView(float fieldOfView, float aspectRatio, float nearPlaneDistance, float farPlaneDistance)
        {
            float yScale = MathF.Cos(fieldOfView * 0.5f) / MathF.Sin(fieldOfView * 0.5f);
            float xScale = yScale / aspectRatio;
            float range = farPlaneDistance / (nearPlaneDistance - farPlaneDistance);
            return new Matrix4x4(
                xScale, 0, 0, 0,
                0, yScale, 0, 0,
                0, 0, range, -1,
                0, 0, nearPlaneDistance * range, 0);
        }

        /// <summary>A projection without perspective of a box of the given width and height.</summary>
        public static Matrix4x4 CreateOrthographic(float width, float height, float zNearPlane, float zFarPlane)
        {
            float range = 1 / (zNearPlane - zFarPlane);
            return new Matrix4x4(
                2 / width, 0, 0, 0,
                0, 2 / height, 0, 0,
                0, 0, range, 0,
                0, 0, zNearPlane * range, 1);
        }

        public float GetDeterminant()
        {
            float a = M11, b = M12, c = M13, d = M14;
            float e = M21, f = M22, g = M23, h = M24;
            float i = M31, j = M32, k = M33, l = M34;
            float m = M41, n = M42, o = M43, p = M44;

            float kp_lo = k * p - l * o, jp_ln = j * p - l * n, jo_kn = j * o - k * n;
            float ip_lm = i * p - l * m, io_km = i * o - k * m, in_jm = i * n - j * m;

            return a * (f * kp_lo - g * jp_ln + h * jo_kn)
                - b * (e * kp_lo - g * ip_lm + h * io_km)
                + c * (e * jp_ln - f * ip_lm + h * in_jm)
                - d * (e * jo_kn - f * io_km + g * in_jm);
        }

        /// <summary>
        /// The matrix that undoes the matrix. False, and a result of all zero, when there is none
        /// (the determinant is zero). (.NET gives a result of all NaN.)
        /// </summary>
        public static bool Invert(Matrix4x4 matrix, out Matrix4x4 result)
        {
            float a = matrix.M11, b = matrix.M12, c = matrix.M13, d = matrix.M14;
            float e = matrix.M21, f = matrix.M22, g = matrix.M23, h = matrix.M24;
            float i = matrix.M31, j = matrix.M32, k = matrix.M33, l = matrix.M34;
            float m = matrix.M41, n = matrix.M42, o = matrix.M43, p = matrix.M44;

            float kp_lo = k * p - l * o, jp_ln = j * p - l * n, jo_kn = j * o - k * n;
            float ip_lm = i * p - l * m, io_km = i * o - k * m, in_jm = i * n - j * m;

            float a11 = f * kp_lo - g * jp_ln + h * jo_kn;
            float a12 = -(e * kp_lo - g * ip_lm + h * io_km);
            float a13 = e * jp_ln - f * ip_lm + h * in_jm;
            float a14 = -(e * jo_kn - f * io_km + g * in_jm);

            float determinant = a * a11 + b * a12 + c * a13 + d * a14;
            if (MathF.Abs(determinant) < float.Epsilon)
            {
                result = default(Matrix4x4);
                return false;
            }

            float scale = 1 / determinant;

            float gp_ho = g * p - h * o, fp_hn = f * p - h * n, fo_gn = f * o - g * n;
            float ep_hm = e * p - h * m, eo_gm = e * o - g * m, en_fm = e * n - f * m;

            float gl_hk = g * l - h * k, fl_hj = f * l - h * j, fk_gj = f * k - g * j;
            float el_hi = e * l - h * i, ek_gi = e * k - g * i, ej_fi = e * j - f * i;

            result = new Matrix4x4(
                a11 * scale,
                -(b * kp_lo - c * jp_ln + d * jo_kn) * scale,
                (b * gp_ho - c * fp_hn + d * fo_gn) * scale,
                -(b * gl_hk - c * fl_hj + d * fk_gj) * scale,

                a12 * scale,
                (a * kp_lo - c * ip_lm + d * io_km) * scale,
                -(a * gp_ho - c * ep_hm + d * eo_gm) * scale,
                (a * gl_hk - c * el_hi + d * ek_gi) * scale,

                a13 * scale,
                -(a * jp_ln - b * ip_lm + d * in_jm) * scale,
                (a * fp_hn - b * ep_hm + d * en_fm) * scale,
                -(a * fl_hj - b * el_hi + d * ej_fi) * scale,

                a14 * scale,
                (a * jo_kn - b * io_km + c * in_jm) * scale,
                -(a * fo_gn - b * eo_gm + c * en_fm) * scale,
                (a * fk_gj - b * ek_gi + c * ej_fi) * scale);
            return true;
        }

        public bool Equals(Matrix4x4 other)
        {
            return this == other;
        }

        public override int GetHashCode()
        {
            uint hash = (uint)M11.GetHashCode();
            hash = hash * 31 + (uint)M12.GetHashCode();
            hash = hash * 31 + (uint)M13.GetHashCode();
            hash = hash * 31 + (uint)M14.GetHashCode();
            hash = hash * 31 + (uint)M21.GetHashCode();
            hash = hash * 31 + (uint)M22.GetHashCode();
            hash = hash * 31 + (uint)M23.GetHashCode();
            hash = hash * 31 + (uint)M24.GetHashCode();
            hash = hash * 31 + (uint)M31.GetHashCode();
            hash = hash * 31 + (uint)M32.GetHashCode();
            hash = hash * 31 + (uint)M33.GetHashCode();
            hash = hash * 31 + (uint)M34.GetHashCode();
            hash = hash * 31 + (uint)M41.GetHashCode();
            hash = hash * 31 + (uint)M42.GetHashCode();
            hash = hash * 31 + (uint)M43.GetHashCode();
            hash = hash * 31 + (uint)M44.GetHashCode();
            return (int)hash;
        }

        public override string ToString()
        {
            return "{ {M11:" + M11 + " M12:" + M12 + " M13:" + M13 + " M14:" + M14 + "} "
                + "{M21:" + M21 + " M22:" + M22 + " M23:" + M23 + " M24:" + M24 + "} "
                + "{M31:" + M31 + " M32:" + M32 + " M33:" + M33 + " M34:" + M34 + "} "
                + "{M41:" + M41 + " M42:" + M42 + " M43:" + M43 + " M44:" + M44 + "} }";
        }
    }
}

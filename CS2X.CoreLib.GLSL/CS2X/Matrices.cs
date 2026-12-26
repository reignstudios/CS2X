// Written by Generate.ps1. Do not edit: change the script and run it.
//
// CS2X_GLSL is defined in every build CS2X makes: the members are then extern and stand for
// what GLSL has. Without it (a build with real .NET, to run a shader on the CPU) the same
// members have C# bodies.

using System;

#pragma warning disable CS0660, CS0661 // == and != without Equals: these types compare component by component

namespace CS2X
{
    /// <summary>
    /// 2 rows of 2 numbers. In GLSL it is the type mat2, whose 2 columns are these rows:
    /// GLSL counts a matrix by columns, and written that way a row, a cell and a list of all
    /// numbers are in GLSL what they are here (m[1], the second row, is m[1] there).
    /// </summary>
    [Native("mat2")]
    public struct Float2x2
    {
        [Native("[0][0]")] public float M11; [Native("[0][1]")] public float M12;
        [Native("[1][0]")] public float M21; [Native("[1][1]")] public float M22;

#if CS2X_GLSL
        [Native("mat2")] public extern Float2x2(float m11, float m12, float m21, float m22);
        /// <summary>The matrix with these rows.</summary>
        [Native("mat2")] public extern Float2x2(Float2 row1, Float2 row2);
        /// <summary>Every number of the matrix is the value.</summary>
        [Native("mat2(vec2($1), vec2($1))")] public extern Float2x2(float value);

        /// <summary>The first 2 rows and 2 columns of the matrix.</summary>
        [Native("mat2"), GlslVersion(120, 100)] public static extern explicit operator Float2x2(Float2x3 value);
        /// <summary>The first 2 rows and 2 columns of the matrix.</summary>
        [Native("mat2"), GlslVersion(120, 100)] public static extern explicit operator Float2x2(Float2x4 value);
        /// <summary>The first 2 rows and 2 columns of the matrix.</summary>
        [Native("mat2"), GlslVersion(120, 100)] public static extern explicit operator Float2x2(Float3x2 value);
        /// <summary>The first 2 rows and 2 columns of the matrix.</summary>
        [Native("mat2"), GlslVersion(120, 100)] public static extern explicit operator Float2x2(Float3x3 value);
        /// <summary>The first 2 rows and 2 columns of the matrix.</summary>
        [Native("mat2"), GlslVersion(120, 100)] public static extern explicit operator Float2x2(Float3x4 value);
        /// <summary>The first 2 rows and 2 columns of the matrix.</summary>
        [Native("mat2"), GlslVersion(120, 100)] public static extern explicit operator Float2x2(Float4x2 value);
        /// <summary>The first 2 rows and 2 columns of the matrix.</summary>
        [Native("mat2"), GlslVersion(120, 100)] public static extern explicit operator Float2x2(Float4x3 value);
        /// <summary>The first 2 rows and 2 columns of the matrix.</summary>
        [Native("mat2"), GlslVersion(120, 100)] public static extern explicit operator Float2x2(Float4x4 value);
        /// <summary>A row of the matrix.</summary>
        [Native("[]")] public extern Float2 this[int row] { get; set; }

        [Native("+")] public static extern Float2x2 operator +(Float2x2 left, Float2x2 right);
        [Native("+")] public static extern Float2x2 operator +(Float2x2 left, float right);
        [Native("+")] public static extern Float2x2 operator +(float left, Float2x2 right);
        [Native("-")] public static extern Float2x2 operator -(Float2x2 left, Float2x2 right);
        [Native("-")] public static extern Float2x2 operator -(Float2x2 left, float right);
        [Native("-")] public static extern Float2x2 operator -(float left, Float2x2 right);
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        [Native("matrixCompMult")] public static extern Float2x2 operator *(Float2x2 left, Float2x2 right);
        [Native("*")] public static extern Float2x2 operator *(Float2x2 left, float right);
        [Native("*")] public static extern Float2x2 operator *(float left, Float2x2 right);
        [Native("/")] public static extern Float2x2 operator /(Float2x2 left, Float2x2 right);
        [Native("/")] public static extern Float2x2 operator /(Float2x2 left, float right);
        [Native("/")] public static extern Float2x2 operator /(float left, Float2x2 right);
        [Native("-")] public static extern Float2x2 operator -(Float2x2 value);
#else
        public Float2x2(float m11, float m12, float m21, float m22) { M11 = m11; M12 = m12; M21 = m21; M22 = m22; }
        /// <summary>The matrix with these rows.</summary>
        public Float2x2(Float2 row1, Float2 row2) { M11 = row1.X; M12 = row1.Y; M21 = row2.X; M22 = row2.Y; }
        /// <summary>Every number of the matrix is the value.</summary>
        public Float2x2(float value) { M11 = value; M12 = value; M21 = value; M22 = value; }

        /// <summary>The first 2 rows and 2 columns of the matrix.</summary>
        public static explicit operator Float2x2(Float2x3 value) { return new Float2x2(value.M11, value.M12, value.M21, value.M22); }
        /// <summary>The first 2 rows and 2 columns of the matrix.</summary>
        public static explicit operator Float2x2(Float2x4 value) { return new Float2x2(value.M11, value.M12, value.M21, value.M22); }
        /// <summary>The first 2 rows and 2 columns of the matrix.</summary>
        public static explicit operator Float2x2(Float3x2 value) { return new Float2x2(value.M11, value.M12, value.M21, value.M22); }
        /// <summary>The first 2 rows and 2 columns of the matrix.</summary>
        public static explicit operator Float2x2(Float3x3 value) { return new Float2x2(value.M11, value.M12, value.M21, value.M22); }
        /// <summary>The first 2 rows and 2 columns of the matrix.</summary>
        public static explicit operator Float2x2(Float3x4 value) { return new Float2x2(value.M11, value.M12, value.M21, value.M22); }
        /// <summary>The first 2 rows and 2 columns of the matrix.</summary>
        public static explicit operator Float2x2(Float4x2 value) { return new Float2x2(value.M11, value.M12, value.M21, value.M22); }
        /// <summary>The first 2 rows and 2 columns of the matrix.</summary>
        public static explicit operator Float2x2(Float4x3 value) { return new Float2x2(value.M11, value.M12, value.M21, value.M22); }
        /// <summary>The first 2 rows and 2 columns of the matrix.</summary>
        public static explicit operator Float2x2(Float4x4 value) { return new Float2x2(value.M11, value.M12, value.M21, value.M22); }
        /// <summary>A row of the matrix.</summary>
        public Float2 this[int row]
        {
            get { switch (row) { case 0: return new Float2(M11, M12); case 1: return new Float2(M21, M22); default: throw new IndexOutOfRangeException(); } }
            set { switch (row) { case 0: M11 = value.X; M12 = value.Y; break; case 1: M21 = value.X; M22 = value.Y; break; default: throw new IndexOutOfRangeException(); } }
        }

        public static Float2x2 operator +(Float2x2 left, Float2x2 right) { return new Float2x2(left.M11 + right.M11, left.M12 + right.M12, left.M21 + right.M21, left.M22 + right.M22); }
        public static Float2x2 operator +(Float2x2 left, float right) { return new Float2x2(left.M11 + right, left.M12 + right, left.M21 + right, left.M22 + right); }
        public static Float2x2 operator +(float left, Float2x2 right) { return new Float2x2(left + right.M11, left + right.M12, left + right.M21, left + right.M22); }
        public static Float2x2 operator -(Float2x2 left, Float2x2 right) { return new Float2x2(left.M11 - right.M11, left.M12 - right.M12, left.M21 - right.M21, left.M22 - right.M22); }
        public static Float2x2 operator -(Float2x2 left, float right) { return new Float2x2(left.M11 - right, left.M12 - right, left.M21 - right, left.M22 - right); }
        public static Float2x2 operator -(float left, Float2x2 right) { return new Float2x2(left - right.M11, left - right.M12, left - right.M21, left - right.M22); }
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        public static Float2x2 operator *(Float2x2 left, Float2x2 right) { return new Float2x2(left.M11 * right.M11, left.M12 * right.M12, left.M21 * right.M21, left.M22 * right.M22); }
        public static Float2x2 operator *(Float2x2 left, float right) { return new Float2x2(left.M11 * right, left.M12 * right, left.M21 * right, left.M22 * right); }
        public static Float2x2 operator *(float left, Float2x2 right) { return new Float2x2(left * right.M11, left * right.M12, left * right.M21, left * right.M22); }
        public static Float2x2 operator /(Float2x2 left, Float2x2 right) { return new Float2x2(left.M11 / right.M11, left.M12 / right.M12, left.M21 / right.M21, left.M22 / right.M22); }
        public static Float2x2 operator /(Float2x2 left, float right) { return new Float2x2(left.M11 / right, left.M12 / right, left.M21 / right, left.M22 / right); }
        public static Float2x2 operator /(float left, Float2x2 right) { return new Float2x2(left / right.M11, left / right.M12, left / right.M21, left / right.M22); }
        public static Float2x2 operator -(Float2x2 value) { return new Float2x2(-value.M11, -value.M12, -value.M21, -value.M22); }
#endif
    }

    /// <summary>
    /// 2 rows of 3 numbers. In GLSL it is the type mat2x3, whose 2 columns are these rows:
    /// GLSL counts a matrix by columns, and written that way a row, a cell and a list of all
    /// numbers are in GLSL what they are here (m[1], the second row, is m[1] there).
    /// </summary>
    [Native("mat2x3"), GlslVersion(120, 300)]
    public struct Float2x3
    {
        [Native("[0][0]")] public float M11; [Native("[0][1]")] public float M12; [Native("[0][2]")] public float M13;
        [Native("[1][0]")] public float M21; [Native("[1][1]")] public float M22; [Native("[1][2]")] public float M23;

#if CS2X_GLSL
        [Native("mat2x3")] public extern Float2x3(float m11, float m12, float m13, float m21, float m22, float m23);
        /// <summary>The matrix with these rows.</summary>
        [Native("mat2x3")] public extern Float2x3(Float3 row1, Float3 row2);
        /// <summary>Every number of the matrix is the value.</summary>
        [Native("mat2x3(vec3($1), vec3($1))")] public extern Float2x3(float value);

        /// <summary>The first 2 rows and 3 columns of the matrix.</summary>
        [Native("mat2x3"), GlslVersion(120, 100)] public static extern explicit operator Float2x3(Float2x4 value);
        /// <summary>The first 2 rows and 3 columns of the matrix.</summary>
        [Native("mat2x3"), GlslVersion(120, 100)] public static extern explicit operator Float2x3(Float3x3 value);
        /// <summary>The first 2 rows and 3 columns of the matrix.</summary>
        [Native("mat2x3"), GlslVersion(120, 100)] public static extern explicit operator Float2x3(Float3x4 value);
        /// <summary>The first 2 rows and 3 columns of the matrix.</summary>
        [Native("mat2x3"), GlslVersion(120, 100)] public static extern explicit operator Float2x3(Float4x3 value);
        /// <summary>The first 2 rows and 3 columns of the matrix.</summary>
        [Native("mat2x3"), GlslVersion(120, 100)] public static extern explicit operator Float2x3(Float4x4 value);
        /// <summary>A row of the matrix.</summary>
        [Native("[]")] public extern Float3 this[int row] { get; set; }

        [Native("+")] public static extern Float2x3 operator +(Float2x3 left, Float2x3 right);
        [Native("+")] public static extern Float2x3 operator +(Float2x3 left, float right);
        [Native("+")] public static extern Float2x3 operator +(float left, Float2x3 right);
        [Native("-")] public static extern Float2x3 operator -(Float2x3 left, Float2x3 right);
        [Native("-")] public static extern Float2x3 operator -(Float2x3 left, float right);
        [Native("-")] public static extern Float2x3 operator -(float left, Float2x3 right);
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        [Native("matrixCompMult")] public static extern Float2x3 operator *(Float2x3 left, Float2x3 right);
        [Native("*")] public static extern Float2x3 operator *(Float2x3 left, float right);
        [Native("*")] public static extern Float2x3 operator *(float left, Float2x3 right);
        [Native("/")] public static extern Float2x3 operator /(Float2x3 left, Float2x3 right);
        [Native("/")] public static extern Float2x3 operator /(Float2x3 left, float right);
        [Native("/")] public static extern Float2x3 operator /(float left, Float2x3 right);
        [Native("-")] public static extern Float2x3 operator -(Float2x3 value);
#else
        public Float2x3(float m11, float m12, float m13, float m21, float m22, float m23) { M11 = m11; M12 = m12; M13 = m13; M21 = m21; M22 = m22; M23 = m23; }
        /// <summary>The matrix with these rows.</summary>
        public Float2x3(Float3 row1, Float3 row2) { M11 = row1.X; M12 = row1.Y; M13 = row1.Z; M21 = row2.X; M22 = row2.Y; M23 = row2.Z; }
        /// <summary>Every number of the matrix is the value.</summary>
        public Float2x3(float value) { M11 = value; M12 = value; M13 = value; M21 = value; M22 = value; M23 = value; }

        /// <summary>The first 2 rows and 3 columns of the matrix.</summary>
        public static explicit operator Float2x3(Float2x4 value) { return new Float2x3(value.M11, value.M12, value.M13, value.M21, value.M22, value.M23); }
        /// <summary>The first 2 rows and 3 columns of the matrix.</summary>
        public static explicit operator Float2x3(Float3x3 value) { return new Float2x3(value.M11, value.M12, value.M13, value.M21, value.M22, value.M23); }
        /// <summary>The first 2 rows and 3 columns of the matrix.</summary>
        public static explicit operator Float2x3(Float3x4 value) { return new Float2x3(value.M11, value.M12, value.M13, value.M21, value.M22, value.M23); }
        /// <summary>The first 2 rows and 3 columns of the matrix.</summary>
        public static explicit operator Float2x3(Float4x3 value) { return new Float2x3(value.M11, value.M12, value.M13, value.M21, value.M22, value.M23); }
        /// <summary>The first 2 rows and 3 columns of the matrix.</summary>
        public static explicit operator Float2x3(Float4x4 value) { return new Float2x3(value.M11, value.M12, value.M13, value.M21, value.M22, value.M23); }
        /// <summary>A row of the matrix.</summary>
        public Float3 this[int row]
        {
            get { switch (row) { case 0: return new Float3(M11, M12, M13); case 1: return new Float3(M21, M22, M23); default: throw new IndexOutOfRangeException(); } }
            set { switch (row) { case 0: M11 = value.X; M12 = value.Y; M13 = value.Z; break; case 1: M21 = value.X; M22 = value.Y; M23 = value.Z; break; default: throw new IndexOutOfRangeException(); } }
        }

        public static Float2x3 operator +(Float2x3 left, Float2x3 right) { return new Float2x3(left.M11 + right.M11, left.M12 + right.M12, left.M13 + right.M13, left.M21 + right.M21, left.M22 + right.M22, left.M23 + right.M23); }
        public static Float2x3 operator +(Float2x3 left, float right) { return new Float2x3(left.M11 + right, left.M12 + right, left.M13 + right, left.M21 + right, left.M22 + right, left.M23 + right); }
        public static Float2x3 operator +(float left, Float2x3 right) { return new Float2x3(left + right.M11, left + right.M12, left + right.M13, left + right.M21, left + right.M22, left + right.M23); }
        public static Float2x3 operator -(Float2x3 left, Float2x3 right) { return new Float2x3(left.M11 - right.M11, left.M12 - right.M12, left.M13 - right.M13, left.M21 - right.M21, left.M22 - right.M22, left.M23 - right.M23); }
        public static Float2x3 operator -(Float2x3 left, float right) { return new Float2x3(left.M11 - right, left.M12 - right, left.M13 - right, left.M21 - right, left.M22 - right, left.M23 - right); }
        public static Float2x3 operator -(float left, Float2x3 right) { return new Float2x3(left - right.M11, left - right.M12, left - right.M13, left - right.M21, left - right.M22, left - right.M23); }
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        public static Float2x3 operator *(Float2x3 left, Float2x3 right) { return new Float2x3(left.M11 * right.M11, left.M12 * right.M12, left.M13 * right.M13, left.M21 * right.M21, left.M22 * right.M22, left.M23 * right.M23); }
        public static Float2x3 operator *(Float2x3 left, float right) { return new Float2x3(left.M11 * right, left.M12 * right, left.M13 * right, left.M21 * right, left.M22 * right, left.M23 * right); }
        public static Float2x3 operator *(float left, Float2x3 right) { return new Float2x3(left * right.M11, left * right.M12, left * right.M13, left * right.M21, left * right.M22, left * right.M23); }
        public static Float2x3 operator /(Float2x3 left, Float2x3 right) { return new Float2x3(left.M11 / right.M11, left.M12 / right.M12, left.M13 / right.M13, left.M21 / right.M21, left.M22 / right.M22, left.M23 / right.M23); }
        public static Float2x3 operator /(Float2x3 left, float right) { return new Float2x3(left.M11 / right, left.M12 / right, left.M13 / right, left.M21 / right, left.M22 / right, left.M23 / right); }
        public static Float2x3 operator /(float left, Float2x3 right) { return new Float2x3(left / right.M11, left / right.M12, left / right.M13, left / right.M21, left / right.M22, left / right.M23); }
        public static Float2x3 operator -(Float2x3 value) { return new Float2x3(-value.M11, -value.M12, -value.M13, -value.M21, -value.M22, -value.M23); }
#endif
    }

    /// <summary>
    /// 2 rows of 4 numbers. In GLSL it is the type mat2x4, whose 2 columns are these rows:
    /// GLSL counts a matrix by columns, and written that way a row, a cell and a list of all
    /// numbers are in GLSL what they are here (m[1], the second row, is m[1] there).
    /// </summary>
    [Native("mat2x4"), GlslVersion(120, 300)]
    public struct Float2x4
    {
        [Native("[0][0]")] public float M11; [Native("[0][1]")] public float M12; [Native("[0][2]")] public float M13; [Native("[0][3]")] public float M14;
        [Native("[1][0]")] public float M21; [Native("[1][1]")] public float M22; [Native("[1][2]")] public float M23; [Native("[1][3]")] public float M24;

#if CS2X_GLSL
        [Native("mat2x4")] public extern Float2x4(float m11, float m12, float m13, float m14, float m21, float m22, float m23, float m24);
        /// <summary>The matrix with these rows.</summary>
        [Native("mat2x4")] public extern Float2x4(Float4 row1, Float4 row2);
        /// <summary>Every number of the matrix is the value.</summary>
        [Native("mat2x4(vec4($1), vec4($1))")] public extern Float2x4(float value);

        /// <summary>The first 2 rows and 4 columns of the matrix.</summary>
        [Native("mat2x4"), GlslVersion(120, 100)] public static extern explicit operator Float2x4(Float3x4 value);
        /// <summary>The first 2 rows and 4 columns of the matrix.</summary>
        [Native("mat2x4"), GlslVersion(120, 100)] public static extern explicit operator Float2x4(Float4x4 value);
        /// <summary>A row of the matrix.</summary>
        [Native("[]")] public extern Float4 this[int row] { get; set; }

        [Native("+")] public static extern Float2x4 operator +(Float2x4 left, Float2x4 right);
        [Native("+")] public static extern Float2x4 operator +(Float2x4 left, float right);
        [Native("+")] public static extern Float2x4 operator +(float left, Float2x4 right);
        [Native("-")] public static extern Float2x4 operator -(Float2x4 left, Float2x4 right);
        [Native("-")] public static extern Float2x4 operator -(Float2x4 left, float right);
        [Native("-")] public static extern Float2x4 operator -(float left, Float2x4 right);
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        [Native("matrixCompMult")] public static extern Float2x4 operator *(Float2x4 left, Float2x4 right);
        [Native("*")] public static extern Float2x4 operator *(Float2x4 left, float right);
        [Native("*")] public static extern Float2x4 operator *(float left, Float2x4 right);
        [Native("/")] public static extern Float2x4 operator /(Float2x4 left, Float2x4 right);
        [Native("/")] public static extern Float2x4 operator /(Float2x4 left, float right);
        [Native("/")] public static extern Float2x4 operator /(float left, Float2x4 right);
        [Native("-")] public static extern Float2x4 operator -(Float2x4 value);
#else
        public Float2x4(float m11, float m12, float m13, float m14, float m21, float m22, float m23, float m24) { M11 = m11; M12 = m12; M13 = m13; M14 = m14; M21 = m21; M22 = m22; M23 = m23; M24 = m24; }
        /// <summary>The matrix with these rows.</summary>
        public Float2x4(Float4 row1, Float4 row2) { M11 = row1.X; M12 = row1.Y; M13 = row1.Z; M14 = row1.W; M21 = row2.X; M22 = row2.Y; M23 = row2.Z; M24 = row2.W; }
        /// <summary>Every number of the matrix is the value.</summary>
        public Float2x4(float value) { M11 = value; M12 = value; M13 = value; M14 = value; M21 = value; M22 = value; M23 = value; M24 = value; }

        /// <summary>The first 2 rows and 4 columns of the matrix.</summary>
        public static explicit operator Float2x4(Float3x4 value) { return new Float2x4(value.M11, value.M12, value.M13, value.M14, value.M21, value.M22, value.M23, value.M24); }
        /// <summary>The first 2 rows and 4 columns of the matrix.</summary>
        public static explicit operator Float2x4(Float4x4 value) { return new Float2x4(value.M11, value.M12, value.M13, value.M14, value.M21, value.M22, value.M23, value.M24); }
        /// <summary>A row of the matrix.</summary>
        public Float4 this[int row]
        {
            get { switch (row) { case 0: return new Float4(M11, M12, M13, M14); case 1: return new Float4(M21, M22, M23, M24); default: throw new IndexOutOfRangeException(); } }
            set { switch (row) { case 0: M11 = value.X; M12 = value.Y; M13 = value.Z; M14 = value.W; break; case 1: M21 = value.X; M22 = value.Y; M23 = value.Z; M24 = value.W; break; default: throw new IndexOutOfRangeException(); } }
        }

        public static Float2x4 operator +(Float2x4 left, Float2x4 right) { return new Float2x4(left.M11 + right.M11, left.M12 + right.M12, left.M13 + right.M13, left.M14 + right.M14, left.M21 + right.M21, left.M22 + right.M22, left.M23 + right.M23, left.M24 + right.M24); }
        public static Float2x4 operator +(Float2x4 left, float right) { return new Float2x4(left.M11 + right, left.M12 + right, left.M13 + right, left.M14 + right, left.M21 + right, left.M22 + right, left.M23 + right, left.M24 + right); }
        public static Float2x4 operator +(float left, Float2x4 right) { return new Float2x4(left + right.M11, left + right.M12, left + right.M13, left + right.M14, left + right.M21, left + right.M22, left + right.M23, left + right.M24); }
        public static Float2x4 operator -(Float2x4 left, Float2x4 right) { return new Float2x4(left.M11 - right.M11, left.M12 - right.M12, left.M13 - right.M13, left.M14 - right.M14, left.M21 - right.M21, left.M22 - right.M22, left.M23 - right.M23, left.M24 - right.M24); }
        public static Float2x4 operator -(Float2x4 left, float right) { return new Float2x4(left.M11 - right, left.M12 - right, left.M13 - right, left.M14 - right, left.M21 - right, left.M22 - right, left.M23 - right, left.M24 - right); }
        public static Float2x4 operator -(float left, Float2x4 right) { return new Float2x4(left - right.M11, left - right.M12, left - right.M13, left - right.M14, left - right.M21, left - right.M22, left - right.M23, left - right.M24); }
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        public static Float2x4 operator *(Float2x4 left, Float2x4 right) { return new Float2x4(left.M11 * right.M11, left.M12 * right.M12, left.M13 * right.M13, left.M14 * right.M14, left.M21 * right.M21, left.M22 * right.M22, left.M23 * right.M23, left.M24 * right.M24); }
        public static Float2x4 operator *(Float2x4 left, float right) { return new Float2x4(left.M11 * right, left.M12 * right, left.M13 * right, left.M14 * right, left.M21 * right, left.M22 * right, left.M23 * right, left.M24 * right); }
        public static Float2x4 operator *(float left, Float2x4 right) { return new Float2x4(left * right.M11, left * right.M12, left * right.M13, left * right.M14, left * right.M21, left * right.M22, left * right.M23, left * right.M24); }
        public static Float2x4 operator /(Float2x4 left, Float2x4 right) { return new Float2x4(left.M11 / right.M11, left.M12 / right.M12, left.M13 / right.M13, left.M14 / right.M14, left.M21 / right.M21, left.M22 / right.M22, left.M23 / right.M23, left.M24 / right.M24); }
        public static Float2x4 operator /(Float2x4 left, float right) { return new Float2x4(left.M11 / right, left.M12 / right, left.M13 / right, left.M14 / right, left.M21 / right, left.M22 / right, left.M23 / right, left.M24 / right); }
        public static Float2x4 operator /(float left, Float2x4 right) { return new Float2x4(left / right.M11, left / right.M12, left / right.M13, left / right.M14, left / right.M21, left / right.M22, left / right.M23, left / right.M24); }
        public static Float2x4 operator -(Float2x4 value) { return new Float2x4(-value.M11, -value.M12, -value.M13, -value.M14, -value.M21, -value.M22, -value.M23, -value.M24); }
#endif
    }

    /// <summary>
    /// 3 rows of 2 numbers. In GLSL it is the type mat3x2, whose 3 columns are these rows:
    /// GLSL counts a matrix by columns, and written that way a row, a cell and a list of all
    /// numbers are in GLSL what they are here (m[1], the second row, is m[1] there).
    /// </summary>
    [Native("mat3x2"), GlslVersion(120, 300)]
    public struct Float3x2
    {
        [Native("[0][0]")] public float M11; [Native("[0][1]")] public float M12;
        [Native("[1][0]")] public float M21; [Native("[1][1]")] public float M22;
        [Native("[2][0]")] public float M31; [Native("[2][1]")] public float M32;

#if CS2X_GLSL
        [Native("mat3x2")] public extern Float3x2(float m11, float m12, float m21, float m22, float m31, float m32);
        /// <summary>The matrix with these rows.</summary>
        [Native("mat3x2")] public extern Float3x2(Float2 row1, Float2 row2, Float2 row3);
        /// <summary>Every number of the matrix is the value.</summary>
        [Native("mat3x2(vec2($1), vec2($1), vec2($1))")] public extern Float3x2(float value);

        /// <summary>The first 3 rows and 2 columns of the matrix.</summary>
        [Native("mat3x2"), GlslVersion(120, 100)] public static extern explicit operator Float3x2(Float3x3 value);
        /// <summary>The first 3 rows and 2 columns of the matrix.</summary>
        [Native("mat3x2"), GlslVersion(120, 100)] public static extern explicit operator Float3x2(Float3x4 value);
        /// <summary>The first 3 rows and 2 columns of the matrix.</summary>
        [Native("mat3x2"), GlslVersion(120, 100)] public static extern explicit operator Float3x2(Float4x2 value);
        /// <summary>The first 3 rows and 2 columns of the matrix.</summary>
        [Native("mat3x2"), GlslVersion(120, 100)] public static extern explicit operator Float3x2(Float4x3 value);
        /// <summary>The first 3 rows and 2 columns of the matrix.</summary>
        [Native("mat3x2"), GlslVersion(120, 100)] public static extern explicit operator Float3x2(Float4x4 value);
        /// <summary>A row of the matrix.</summary>
        [Native("[]")] public extern Float2 this[int row] { get; set; }

        [Native("+")] public static extern Float3x2 operator +(Float3x2 left, Float3x2 right);
        [Native("+")] public static extern Float3x2 operator +(Float3x2 left, float right);
        [Native("+")] public static extern Float3x2 operator +(float left, Float3x2 right);
        [Native("-")] public static extern Float3x2 operator -(Float3x2 left, Float3x2 right);
        [Native("-")] public static extern Float3x2 operator -(Float3x2 left, float right);
        [Native("-")] public static extern Float3x2 operator -(float left, Float3x2 right);
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        [Native("matrixCompMult")] public static extern Float3x2 operator *(Float3x2 left, Float3x2 right);
        [Native("*")] public static extern Float3x2 operator *(Float3x2 left, float right);
        [Native("*")] public static extern Float3x2 operator *(float left, Float3x2 right);
        [Native("/")] public static extern Float3x2 operator /(Float3x2 left, Float3x2 right);
        [Native("/")] public static extern Float3x2 operator /(Float3x2 left, float right);
        [Native("/")] public static extern Float3x2 operator /(float left, Float3x2 right);
        [Native("-")] public static extern Float3x2 operator -(Float3x2 value);
#else
        public Float3x2(float m11, float m12, float m21, float m22, float m31, float m32) { M11 = m11; M12 = m12; M21 = m21; M22 = m22; M31 = m31; M32 = m32; }
        /// <summary>The matrix with these rows.</summary>
        public Float3x2(Float2 row1, Float2 row2, Float2 row3) { M11 = row1.X; M12 = row1.Y; M21 = row2.X; M22 = row2.Y; M31 = row3.X; M32 = row3.Y; }
        /// <summary>Every number of the matrix is the value.</summary>
        public Float3x2(float value) { M11 = value; M12 = value; M21 = value; M22 = value; M31 = value; M32 = value; }

        /// <summary>The first 3 rows and 2 columns of the matrix.</summary>
        public static explicit operator Float3x2(Float3x3 value) { return new Float3x2(value.M11, value.M12, value.M21, value.M22, value.M31, value.M32); }
        /// <summary>The first 3 rows and 2 columns of the matrix.</summary>
        public static explicit operator Float3x2(Float3x4 value) { return new Float3x2(value.M11, value.M12, value.M21, value.M22, value.M31, value.M32); }
        /// <summary>The first 3 rows and 2 columns of the matrix.</summary>
        public static explicit operator Float3x2(Float4x2 value) { return new Float3x2(value.M11, value.M12, value.M21, value.M22, value.M31, value.M32); }
        /// <summary>The first 3 rows and 2 columns of the matrix.</summary>
        public static explicit operator Float3x2(Float4x3 value) { return new Float3x2(value.M11, value.M12, value.M21, value.M22, value.M31, value.M32); }
        /// <summary>The first 3 rows and 2 columns of the matrix.</summary>
        public static explicit operator Float3x2(Float4x4 value) { return new Float3x2(value.M11, value.M12, value.M21, value.M22, value.M31, value.M32); }
        /// <summary>A row of the matrix.</summary>
        public Float2 this[int row]
        {
            get { switch (row) { case 0: return new Float2(M11, M12); case 1: return new Float2(M21, M22); case 2: return new Float2(M31, M32); default: throw new IndexOutOfRangeException(); } }
            set { switch (row) { case 0: M11 = value.X; M12 = value.Y; break; case 1: M21 = value.X; M22 = value.Y; break; case 2: M31 = value.X; M32 = value.Y; break; default: throw new IndexOutOfRangeException(); } }
        }

        public static Float3x2 operator +(Float3x2 left, Float3x2 right) { return new Float3x2(left.M11 + right.M11, left.M12 + right.M12, left.M21 + right.M21, left.M22 + right.M22, left.M31 + right.M31, left.M32 + right.M32); }
        public static Float3x2 operator +(Float3x2 left, float right) { return new Float3x2(left.M11 + right, left.M12 + right, left.M21 + right, left.M22 + right, left.M31 + right, left.M32 + right); }
        public static Float3x2 operator +(float left, Float3x2 right) { return new Float3x2(left + right.M11, left + right.M12, left + right.M21, left + right.M22, left + right.M31, left + right.M32); }
        public static Float3x2 operator -(Float3x2 left, Float3x2 right) { return new Float3x2(left.M11 - right.M11, left.M12 - right.M12, left.M21 - right.M21, left.M22 - right.M22, left.M31 - right.M31, left.M32 - right.M32); }
        public static Float3x2 operator -(Float3x2 left, float right) { return new Float3x2(left.M11 - right, left.M12 - right, left.M21 - right, left.M22 - right, left.M31 - right, left.M32 - right); }
        public static Float3x2 operator -(float left, Float3x2 right) { return new Float3x2(left - right.M11, left - right.M12, left - right.M21, left - right.M22, left - right.M31, left - right.M32); }
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        public static Float3x2 operator *(Float3x2 left, Float3x2 right) { return new Float3x2(left.M11 * right.M11, left.M12 * right.M12, left.M21 * right.M21, left.M22 * right.M22, left.M31 * right.M31, left.M32 * right.M32); }
        public static Float3x2 operator *(Float3x2 left, float right) { return new Float3x2(left.M11 * right, left.M12 * right, left.M21 * right, left.M22 * right, left.M31 * right, left.M32 * right); }
        public static Float3x2 operator *(float left, Float3x2 right) { return new Float3x2(left * right.M11, left * right.M12, left * right.M21, left * right.M22, left * right.M31, left * right.M32); }
        public static Float3x2 operator /(Float3x2 left, Float3x2 right) { return new Float3x2(left.M11 / right.M11, left.M12 / right.M12, left.M21 / right.M21, left.M22 / right.M22, left.M31 / right.M31, left.M32 / right.M32); }
        public static Float3x2 operator /(Float3x2 left, float right) { return new Float3x2(left.M11 / right, left.M12 / right, left.M21 / right, left.M22 / right, left.M31 / right, left.M32 / right); }
        public static Float3x2 operator /(float left, Float3x2 right) { return new Float3x2(left / right.M11, left / right.M12, left / right.M21, left / right.M22, left / right.M31, left / right.M32); }
        public static Float3x2 operator -(Float3x2 value) { return new Float3x2(-value.M11, -value.M12, -value.M21, -value.M22, -value.M31, -value.M32); }
#endif
    }

    /// <summary>
    /// 3 rows of 3 numbers. In GLSL it is the type mat3, whose 3 columns are these rows:
    /// GLSL counts a matrix by columns, and written that way a row, a cell and a list of all
    /// numbers are in GLSL what they are here (m[1], the second row, is m[1] there).
    /// </summary>
    [Native("mat3")]
    public struct Float3x3
    {
        [Native("[0][0]")] public float M11; [Native("[0][1]")] public float M12; [Native("[0][2]")] public float M13;
        [Native("[1][0]")] public float M21; [Native("[1][1]")] public float M22; [Native("[1][2]")] public float M23;
        [Native("[2][0]")] public float M31; [Native("[2][1]")] public float M32; [Native("[2][2]")] public float M33;

#if CS2X_GLSL
        [Native("mat3")] public extern Float3x3(float m11, float m12, float m13, float m21, float m22, float m23, float m31, float m32, float m33);
        /// <summary>The matrix with these rows.</summary>
        [Native("mat3")] public extern Float3x3(Float3 row1, Float3 row2, Float3 row3);
        /// <summary>Every number of the matrix is the value.</summary>
        [Native("mat3(vec3($1), vec3($1), vec3($1))")] public extern Float3x3(float value);

        /// <summary>The first 3 rows and 3 columns of the matrix.</summary>
        [Native("mat3"), GlslVersion(120, 100)] public static extern explicit operator Float3x3(Float3x4 value);
        /// <summary>The first 3 rows and 3 columns of the matrix.</summary>
        [Native("mat3"), GlslVersion(120, 100)] public static extern explicit operator Float3x3(Float4x3 value);
        /// <summary>The first 3 rows and 3 columns of the matrix.</summary>
        [Native("mat3"), GlslVersion(120, 100)] public static extern explicit operator Float3x3(Float4x4 value);
        /// <summary>A row of the matrix.</summary>
        [Native("[]")] public extern Float3 this[int row] { get; set; }

        [Native("+")] public static extern Float3x3 operator +(Float3x3 left, Float3x3 right);
        [Native("+")] public static extern Float3x3 operator +(Float3x3 left, float right);
        [Native("+")] public static extern Float3x3 operator +(float left, Float3x3 right);
        [Native("-")] public static extern Float3x3 operator -(Float3x3 left, Float3x3 right);
        [Native("-")] public static extern Float3x3 operator -(Float3x3 left, float right);
        [Native("-")] public static extern Float3x3 operator -(float left, Float3x3 right);
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        [Native("matrixCompMult")] public static extern Float3x3 operator *(Float3x3 left, Float3x3 right);
        [Native("*")] public static extern Float3x3 operator *(Float3x3 left, float right);
        [Native("*")] public static extern Float3x3 operator *(float left, Float3x3 right);
        [Native("/")] public static extern Float3x3 operator /(Float3x3 left, Float3x3 right);
        [Native("/")] public static extern Float3x3 operator /(Float3x3 left, float right);
        [Native("/")] public static extern Float3x3 operator /(float left, Float3x3 right);
        [Native("-")] public static extern Float3x3 operator -(Float3x3 value);
#else
        public Float3x3(float m11, float m12, float m13, float m21, float m22, float m23, float m31, float m32, float m33) { M11 = m11; M12 = m12; M13 = m13; M21 = m21; M22 = m22; M23 = m23; M31 = m31; M32 = m32; M33 = m33; }
        /// <summary>The matrix with these rows.</summary>
        public Float3x3(Float3 row1, Float3 row2, Float3 row3) { M11 = row1.X; M12 = row1.Y; M13 = row1.Z; M21 = row2.X; M22 = row2.Y; M23 = row2.Z; M31 = row3.X; M32 = row3.Y; M33 = row3.Z; }
        /// <summary>Every number of the matrix is the value.</summary>
        public Float3x3(float value) { M11 = value; M12 = value; M13 = value; M21 = value; M22 = value; M23 = value; M31 = value; M32 = value; M33 = value; }

        /// <summary>The first 3 rows and 3 columns of the matrix.</summary>
        public static explicit operator Float3x3(Float3x4 value) { return new Float3x3(value.M11, value.M12, value.M13, value.M21, value.M22, value.M23, value.M31, value.M32, value.M33); }
        /// <summary>The first 3 rows and 3 columns of the matrix.</summary>
        public static explicit operator Float3x3(Float4x3 value) { return new Float3x3(value.M11, value.M12, value.M13, value.M21, value.M22, value.M23, value.M31, value.M32, value.M33); }
        /// <summary>The first 3 rows and 3 columns of the matrix.</summary>
        public static explicit operator Float3x3(Float4x4 value) { return new Float3x3(value.M11, value.M12, value.M13, value.M21, value.M22, value.M23, value.M31, value.M32, value.M33); }
        /// <summary>A row of the matrix.</summary>
        public Float3 this[int row]
        {
            get { switch (row) { case 0: return new Float3(M11, M12, M13); case 1: return new Float3(M21, M22, M23); case 2: return new Float3(M31, M32, M33); default: throw new IndexOutOfRangeException(); } }
            set { switch (row) { case 0: M11 = value.X; M12 = value.Y; M13 = value.Z; break; case 1: M21 = value.X; M22 = value.Y; M23 = value.Z; break; case 2: M31 = value.X; M32 = value.Y; M33 = value.Z; break; default: throw new IndexOutOfRangeException(); } }
        }

        public static Float3x3 operator +(Float3x3 left, Float3x3 right) { return new Float3x3(left.M11 + right.M11, left.M12 + right.M12, left.M13 + right.M13, left.M21 + right.M21, left.M22 + right.M22, left.M23 + right.M23, left.M31 + right.M31, left.M32 + right.M32, left.M33 + right.M33); }
        public static Float3x3 operator +(Float3x3 left, float right) { return new Float3x3(left.M11 + right, left.M12 + right, left.M13 + right, left.M21 + right, left.M22 + right, left.M23 + right, left.M31 + right, left.M32 + right, left.M33 + right); }
        public static Float3x3 operator +(float left, Float3x3 right) { return new Float3x3(left + right.M11, left + right.M12, left + right.M13, left + right.M21, left + right.M22, left + right.M23, left + right.M31, left + right.M32, left + right.M33); }
        public static Float3x3 operator -(Float3x3 left, Float3x3 right) { return new Float3x3(left.M11 - right.M11, left.M12 - right.M12, left.M13 - right.M13, left.M21 - right.M21, left.M22 - right.M22, left.M23 - right.M23, left.M31 - right.M31, left.M32 - right.M32, left.M33 - right.M33); }
        public static Float3x3 operator -(Float3x3 left, float right) { return new Float3x3(left.M11 - right, left.M12 - right, left.M13 - right, left.M21 - right, left.M22 - right, left.M23 - right, left.M31 - right, left.M32 - right, left.M33 - right); }
        public static Float3x3 operator -(float left, Float3x3 right) { return new Float3x3(left - right.M11, left - right.M12, left - right.M13, left - right.M21, left - right.M22, left - right.M23, left - right.M31, left - right.M32, left - right.M33); }
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        public static Float3x3 operator *(Float3x3 left, Float3x3 right) { return new Float3x3(left.M11 * right.M11, left.M12 * right.M12, left.M13 * right.M13, left.M21 * right.M21, left.M22 * right.M22, left.M23 * right.M23, left.M31 * right.M31, left.M32 * right.M32, left.M33 * right.M33); }
        public static Float3x3 operator *(Float3x3 left, float right) { return new Float3x3(left.M11 * right, left.M12 * right, left.M13 * right, left.M21 * right, left.M22 * right, left.M23 * right, left.M31 * right, left.M32 * right, left.M33 * right); }
        public static Float3x3 operator *(float left, Float3x3 right) { return new Float3x3(left * right.M11, left * right.M12, left * right.M13, left * right.M21, left * right.M22, left * right.M23, left * right.M31, left * right.M32, left * right.M33); }
        public static Float3x3 operator /(Float3x3 left, Float3x3 right) { return new Float3x3(left.M11 / right.M11, left.M12 / right.M12, left.M13 / right.M13, left.M21 / right.M21, left.M22 / right.M22, left.M23 / right.M23, left.M31 / right.M31, left.M32 / right.M32, left.M33 / right.M33); }
        public static Float3x3 operator /(Float3x3 left, float right) { return new Float3x3(left.M11 / right, left.M12 / right, left.M13 / right, left.M21 / right, left.M22 / right, left.M23 / right, left.M31 / right, left.M32 / right, left.M33 / right); }
        public static Float3x3 operator /(float left, Float3x3 right) { return new Float3x3(left / right.M11, left / right.M12, left / right.M13, left / right.M21, left / right.M22, left / right.M23, left / right.M31, left / right.M32, left / right.M33); }
        public static Float3x3 operator -(Float3x3 value) { return new Float3x3(-value.M11, -value.M12, -value.M13, -value.M21, -value.M22, -value.M23, -value.M31, -value.M32, -value.M33); }
#endif
    }

    /// <summary>
    /// 3 rows of 4 numbers. In GLSL it is the type mat3x4, whose 3 columns are these rows:
    /// GLSL counts a matrix by columns, and written that way a row, a cell and a list of all
    /// numbers are in GLSL what they are here (m[1], the second row, is m[1] there).
    /// </summary>
    [Native("mat3x4"), GlslVersion(120, 300)]
    public struct Float3x4
    {
        [Native("[0][0]")] public float M11; [Native("[0][1]")] public float M12; [Native("[0][2]")] public float M13; [Native("[0][3]")] public float M14;
        [Native("[1][0]")] public float M21; [Native("[1][1]")] public float M22; [Native("[1][2]")] public float M23; [Native("[1][3]")] public float M24;
        [Native("[2][0]")] public float M31; [Native("[2][1]")] public float M32; [Native("[2][2]")] public float M33; [Native("[2][3]")] public float M34;

#if CS2X_GLSL
        [Native("mat3x4")] public extern Float3x4(float m11, float m12, float m13, float m14, float m21, float m22, float m23, float m24, float m31, float m32, float m33, float m34);
        /// <summary>The matrix with these rows.</summary>
        [Native("mat3x4")] public extern Float3x4(Float4 row1, Float4 row2, Float4 row3);
        /// <summary>Every number of the matrix is the value.</summary>
        [Native("mat3x4(vec4($1), vec4($1), vec4($1))")] public extern Float3x4(float value);

        /// <summary>The first 3 rows and 4 columns of the matrix.</summary>
        [Native("mat3x4"), GlslVersion(120, 100)] public static extern explicit operator Float3x4(Float4x4 value);
        /// <summary>A row of the matrix.</summary>
        [Native("[]")] public extern Float4 this[int row] { get; set; }

        [Native("+")] public static extern Float3x4 operator +(Float3x4 left, Float3x4 right);
        [Native("+")] public static extern Float3x4 operator +(Float3x4 left, float right);
        [Native("+")] public static extern Float3x4 operator +(float left, Float3x4 right);
        [Native("-")] public static extern Float3x4 operator -(Float3x4 left, Float3x4 right);
        [Native("-")] public static extern Float3x4 operator -(Float3x4 left, float right);
        [Native("-")] public static extern Float3x4 operator -(float left, Float3x4 right);
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        [Native("matrixCompMult")] public static extern Float3x4 operator *(Float3x4 left, Float3x4 right);
        [Native("*")] public static extern Float3x4 operator *(Float3x4 left, float right);
        [Native("*")] public static extern Float3x4 operator *(float left, Float3x4 right);
        [Native("/")] public static extern Float3x4 operator /(Float3x4 left, Float3x4 right);
        [Native("/")] public static extern Float3x4 operator /(Float3x4 left, float right);
        [Native("/")] public static extern Float3x4 operator /(float left, Float3x4 right);
        [Native("-")] public static extern Float3x4 operator -(Float3x4 value);
#else
        public Float3x4(float m11, float m12, float m13, float m14, float m21, float m22, float m23, float m24, float m31, float m32, float m33, float m34) { M11 = m11; M12 = m12; M13 = m13; M14 = m14; M21 = m21; M22 = m22; M23 = m23; M24 = m24; M31 = m31; M32 = m32; M33 = m33; M34 = m34; }
        /// <summary>The matrix with these rows.</summary>
        public Float3x4(Float4 row1, Float4 row2, Float4 row3) { M11 = row1.X; M12 = row1.Y; M13 = row1.Z; M14 = row1.W; M21 = row2.X; M22 = row2.Y; M23 = row2.Z; M24 = row2.W; M31 = row3.X; M32 = row3.Y; M33 = row3.Z; M34 = row3.W; }
        /// <summary>Every number of the matrix is the value.</summary>
        public Float3x4(float value) { M11 = value; M12 = value; M13 = value; M14 = value; M21 = value; M22 = value; M23 = value; M24 = value; M31 = value; M32 = value; M33 = value; M34 = value; }

        /// <summary>The first 3 rows and 4 columns of the matrix.</summary>
        public static explicit operator Float3x4(Float4x4 value) { return new Float3x4(value.M11, value.M12, value.M13, value.M14, value.M21, value.M22, value.M23, value.M24, value.M31, value.M32, value.M33, value.M34); }
        /// <summary>A row of the matrix.</summary>
        public Float4 this[int row]
        {
            get { switch (row) { case 0: return new Float4(M11, M12, M13, M14); case 1: return new Float4(M21, M22, M23, M24); case 2: return new Float4(M31, M32, M33, M34); default: throw new IndexOutOfRangeException(); } }
            set { switch (row) { case 0: M11 = value.X; M12 = value.Y; M13 = value.Z; M14 = value.W; break; case 1: M21 = value.X; M22 = value.Y; M23 = value.Z; M24 = value.W; break; case 2: M31 = value.X; M32 = value.Y; M33 = value.Z; M34 = value.W; break; default: throw new IndexOutOfRangeException(); } }
        }

        public static Float3x4 operator +(Float3x4 left, Float3x4 right) { return new Float3x4(left.M11 + right.M11, left.M12 + right.M12, left.M13 + right.M13, left.M14 + right.M14, left.M21 + right.M21, left.M22 + right.M22, left.M23 + right.M23, left.M24 + right.M24, left.M31 + right.M31, left.M32 + right.M32, left.M33 + right.M33, left.M34 + right.M34); }
        public static Float3x4 operator +(Float3x4 left, float right) { return new Float3x4(left.M11 + right, left.M12 + right, left.M13 + right, left.M14 + right, left.M21 + right, left.M22 + right, left.M23 + right, left.M24 + right, left.M31 + right, left.M32 + right, left.M33 + right, left.M34 + right); }
        public static Float3x4 operator +(float left, Float3x4 right) { return new Float3x4(left + right.M11, left + right.M12, left + right.M13, left + right.M14, left + right.M21, left + right.M22, left + right.M23, left + right.M24, left + right.M31, left + right.M32, left + right.M33, left + right.M34); }
        public static Float3x4 operator -(Float3x4 left, Float3x4 right) { return new Float3x4(left.M11 - right.M11, left.M12 - right.M12, left.M13 - right.M13, left.M14 - right.M14, left.M21 - right.M21, left.M22 - right.M22, left.M23 - right.M23, left.M24 - right.M24, left.M31 - right.M31, left.M32 - right.M32, left.M33 - right.M33, left.M34 - right.M34); }
        public static Float3x4 operator -(Float3x4 left, float right) { return new Float3x4(left.M11 - right, left.M12 - right, left.M13 - right, left.M14 - right, left.M21 - right, left.M22 - right, left.M23 - right, left.M24 - right, left.M31 - right, left.M32 - right, left.M33 - right, left.M34 - right); }
        public static Float3x4 operator -(float left, Float3x4 right) { return new Float3x4(left - right.M11, left - right.M12, left - right.M13, left - right.M14, left - right.M21, left - right.M22, left - right.M23, left - right.M24, left - right.M31, left - right.M32, left - right.M33, left - right.M34); }
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        public static Float3x4 operator *(Float3x4 left, Float3x4 right) { return new Float3x4(left.M11 * right.M11, left.M12 * right.M12, left.M13 * right.M13, left.M14 * right.M14, left.M21 * right.M21, left.M22 * right.M22, left.M23 * right.M23, left.M24 * right.M24, left.M31 * right.M31, left.M32 * right.M32, left.M33 * right.M33, left.M34 * right.M34); }
        public static Float3x4 operator *(Float3x4 left, float right) { return new Float3x4(left.M11 * right, left.M12 * right, left.M13 * right, left.M14 * right, left.M21 * right, left.M22 * right, left.M23 * right, left.M24 * right, left.M31 * right, left.M32 * right, left.M33 * right, left.M34 * right); }
        public static Float3x4 operator *(float left, Float3x4 right) { return new Float3x4(left * right.M11, left * right.M12, left * right.M13, left * right.M14, left * right.M21, left * right.M22, left * right.M23, left * right.M24, left * right.M31, left * right.M32, left * right.M33, left * right.M34); }
        public static Float3x4 operator /(Float3x4 left, Float3x4 right) { return new Float3x4(left.M11 / right.M11, left.M12 / right.M12, left.M13 / right.M13, left.M14 / right.M14, left.M21 / right.M21, left.M22 / right.M22, left.M23 / right.M23, left.M24 / right.M24, left.M31 / right.M31, left.M32 / right.M32, left.M33 / right.M33, left.M34 / right.M34); }
        public static Float3x4 operator /(Float3x4 left, float right) { return new Float3x4(left.M11 / right, left.M12 / right, left.M13 / right, left.M14 / right, left.M21 / right, left.M22 / right, left.M23 / right, left.M24 / right, left.M31 / right, left.M32 / right, left.M33 / right, left.M34 / right); }
        public static Float3x4 operator /(float left, Float3x4 right) { return new Float3x4(left / right.M11, left / right.M12, left / right.M13, left / right.M14, left / right.M21, left / right.M22, left / right.M23, left / right.M24, left / right.M31, left / right.M32, left / right.M33, left / right.M34); }
        public static Float3x4 operator -(Float3x4 value) { return new Float3x4(-value.M11, -value.M12, -value.M13, -value.M14, -value.M21, -value.M22, -value.M23, -value.M24, -value.M31, -value.M32, -value.M33, -value.M34); }
#endif
    }

    /// <summary>
    /// 4 rows of 2 numbers. In GLSL it is the type mat4x2, whose 4 columns are these rows:
    /// GLSL counts a matrix by columns, and written that way a row, a cell and a list of all
    /// numbers are in GLSL what they are here (m[1], the second row, is m[1] there).
    /// </summary>
    [Native("mat4x2"), GlslVersion(120, 300)]
    public struct Float4x2
    {
        [Native("[0][0]")] public float M11; [Native("[0][1]")] public float M12;
        [Native("[1][0]")] public float M21; [Native("[1][1]")] public float M22;
        [Native("[2][0]")] public float M31; [Native("[2][1]")] public float M32;
        [Native("[3][0]")] public float M41; [Native("[3][1]")] public float M42;

#if CS2X_GLSL
        [Native("mat4x2")] public extern Float4x2(float m11, float m12, float m21, float m22, float m31, float m32, float m41, float m42);
        /// <summary>The matrix with these rows.</summary>
        [Native("mat4x2")] public extern Float4x2(Float2 row1, Float2 row2, Float2 row3, Float2 row4);
        /// <summary>Every number of the matrix is the value.</summary>
        [Native("mat4x2(vec2($1), vec2($1), vec2($1), vec2($1))")] public extern Float4x2(float value);

        /// <summary>The first 4 rows and 2 columns of the matrix.</summary>
        [Native("mat4x2"), GlslVersion(120, 100)] public static extern explicit operator Float4x2(Float4x3 value);
        /// <summary>The first 4 rows and 2 columns of the matrix.</summary>
        [Native("mat4x2"), GlslVersion(120, 100)] public static extern explicit operator Float4x2(Float4x4 value);
        /// <summary>A row of the matrix.</summary>
        [Native("[]")] public extern Float2 this[int row] { get; set; }

        [Native("+")] public static extern Float4x2 operator +(Float4x2 left, Float4x2 right);
        [Native("+")] public static extern Float4x2 operator +(Float4x2 left, float right);
        [Native("+")] public static extern Float4x2 operator +(float left, Float4x2 right);
        [Native("-")] public static extern Float4x2 operator -(Float4x2 left, Float4x2 right);
        [Native("-")] public static extern Float4x2 operator -(Float4x2 left, float right);
        [Native("-")] public static extern Float4x2 operator -(float left, Float4x2 right);
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        [Native("matrixCompMult")] public static extern Float4x2 operator *(Float4x2 left, Float4x2 right);
        [Native("*")] public static extern Float4x2 operator *(Float4x2 left, float right);
        [Native("*")] public static extern Float4x2 operator *(float left, Float4x2 right);
        [Native("/")] public static extern Float4x2 operator /(Float4x2 left, Float4x2 right);
        [Native("/")] public static extern Float4x2 operator /(Float4x2 left, float right);
        [Native("/")] public static extern Float4x2 operator /(float left, Float4x2 right);
        [Native("-")] public static extern Float4x2 operator -(Float4x2 value);
#else
        public Float4x2(float m11, float m12, float m21, float m22, float m31, float m32, float m41, float m42) { M11 = m11; M12 = m12; M21 = m21; M22 = m22; M31 = m31; M32 = m32; M41 = m41; M42 = m42; }
        /// <summary>The matrix with these rows.</summary>
        public Float4x2(Float2 row1, Float2 row2, Float2 row3, Float2 row4) { M11 = row1.X; M12 = row1.Y; M21 = row2.X; M22 = row2.Y; M31 = row3.X; M32 = row3.Y; M41 = row4.X; M42 = row4.Y; }
        /// <summary>Every number of the matrix is the value.</summary>
        public Float4x2(float value) { M11 = value; M12 = value; M21 = value; M22 = value; M31 = value; M32 = value; M41 = value; M42 = value; }

        /// <summary>The first 4 rows and 2 columns of the matrix.</summary>
        public static explicit operator Float4x2(Float4x3 value) { return new Float4x2(value.M11, value.M12, value.M21, value.M22, value.M31, value.M32, value.M41, value.M42); }
        /// <summary>The first 4 rows and 2 columns of the matrix.</summary>
        public static explicit operator Float4x2(Float4x4 value) { return new Float4x2(value.M11, value.M12, value.M21, value.M22, value.M31, value.M32, value.M41, value.M42); }
        /// <summary>A row of the matrix.</summary>
        public Float2 this[int row]
        {
            get { switch (row) { case 0: return new Float2(M11, M12); case 1: return new Float2(M21, M22); case 2: return new Float2(M31, M32); case 3: return new Float2(M41, M42); default: throw new IndexOutOfRangeException(); } }
            set { switch (row) { case 0: M11 = value.X; M12 = value.Y; break; case 1: M21 = value.X; M22 = value.Y; break; case 2: M31 = value.X; M32 = value.Y; break; case 3: M41 = value.X; M42 = value.Y; break; default: throw new IndexOutOfRangeException(); } }
        }

        public static Float4x2 operator +(Float4x2 left, Float4x2 right) { return new Float4x2(left.M11 + right.M11, left.M12 + right.M12, left.M21 + right.M21, left.M22 + right.M22, left.M31 + right.M31, left.M32 + right.M32, left.M41 + right.M41, left.M42 + right.M42); }
        public static Float4x2 operator +(Float4x2 left, float right) { return new Float4x2(left.M11 + right, left.M12 + right, left.M21 + right, left.M22 + right, left.M31 + right, left.M32 + right, left.M41 + right, left.M42 + right); }
        public static Float4x2 operator +(float left, Float4x2 right) { return new Float4x2(left + right.M11, left + right.M12, left + right.M21, left + right.M22, left + right.M31, left + right.M32, left + right.M41, left + right.M42); }
        public static Float4x2 operator -(Float4x2 left, Float4x2 right) { return new Float4x2(left.M11 - right.M11, left.M12 - right.M12, left.M21 - right.M21, left.M22 - right.M22, left.M31 - right.M31, left.M32 - right.M32, left.M41 - right.M41, left.M42 - right.M42); }
        public static Float4x2 operator -(Float4x2 left, float right) { return new Float4x2(left.M11 - right, left.M12 - right, left.M21 - right, left.M22 - right, left.M31 - right, left.M32 - right, left.M41 - right, left.M42 - right); }
        public static Float4x2 operator -(float left, Float4x2 right) { return new Float4x2(left - right.M11, left - right.M12, left - right.M21, left - right.M22, left - right.M31, left - right.M32, left - right.M41, left - right.M42); }
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        public static Float4x2 operator *(Float4x2 left, Float4x2 right) { return new Float4x2(left.M11 * right.M11, left.M12 * right.M12, left.M21 * right.M21, left.M22 * right.M22, left.M31 * right.M31, left.M32 * right.M32, left.M41 * right.M41, left.M42 * right.M42); }
        public static Float4x2 operator *(Float4x2 left, float right) { return new Float4x2(left.M11 * right, left.M12 * right, left.M21 * right, left.M22 * right, left.M31 * right, left.M32 * right, left.M41 * right, left.M42 * right); }
        public static Float4x2 operator *(float left, Float4x2 right) { return new Float4x2(left * right.M11, left * right.M12, left * right.M21, left * right.M22, left * right.M31, left * right.M32, left * right.M41, left * right.M42); }
        public static Float4x2 operator /(Float4x2 left, Float4x2 right) { return new Float4x2(left.M11 / right.M11, left.M12 / right.M12, left.M21 / right.M21, left.M22 / right.M22, left.M31 / right.M31, left.M32 / right.M32, left.M41 / right.M41, left.M42 / right.M42); }
        public static Float4x2 operator /(Float4x2 left, float right) { return new Float4x2(left.M11 / right, left.M12 / right, left.M21 / right, left.M22 / right, left.M31 / right, left.M32 / right, left.M41 / right, left.M42 / right); }
        public static Float4x2 operator /(float left, Float4x2 right) { return new Float4x2(left / right.M11, left / right.M12, left / right.M21, left / right.M22, left / right.M31, left / right.M32, left / right.M41, left / right.M42); }
        public static Float4x2 operator -(Float4x2 value) { return new Float4x2(-value.M11, -value.M12, -value.M21, -value.M22, -value.M31, -value.M32, -value.M41, -value.M42); }
#endif
    }

    /// <summary>
    /// 4 rows of 3 numbers. In GLSL it is the type mat4x3, whose 4 columns are these rows:
    /// GLSL counts a matrix by columns, and written that way a row, a cell and a list of all
    /// numbers are in GLSL what they are here (m[1], the second row, is m[1] there).
    /// </summary>
    [Native("mat4x3"), GlslVersion(120, 300)]
    public struct Float4x3
    {
        [Native("[0][0]")] public float M11; [Native("[0][1]")] public float M12; [Native("[0][2]")] public float M13;
        [Native("[1][0]")] public float M21; [Native("[1][1]")] public float M22; [Native("[1][2]")] public float M23;
        [Native("[2][0]")] public float M31; [Native("[2][1]")] public float M32; [Native("[2][2]")] public float M33;
        [Native("[3][0]")] public float M41; [Native("[3][1]")] public float M42; [Native("[3][2]")] public float M43;

#if CS2X_GLSL
        [Native("mat4x3")] public extern Float4x3(float m11, float m12, float m13, float m21, float m22, float m23, float m31, float m32, float m33, float m41, float m42, float m43);
        /// <summary>The matrix with these rows.</summary>
        [Native("mat4x3")] public extern Float4x3(Float3 row1, Float3 row2, Float3 row3, Float3 row4);
        /// <summary>Every number of the matrix is the value.</summary>
        [Native("mat4x3(vec3($1), vec3($1), vec3($1), vec3($1))")] public extern Float4x3(float value);

        /// <summary>The first 4 rows and 3 columns of the matrix.</summary>
        [Native("mat4x3"), GlslVersion(120, 100)] public static extern explicit operator Float4x3(Float4x4 value);
        /// <summary>A row of the matrix.</summary>
        [Native("[]")] public extern Float3 this[int row] { get; set; }

        [Native("+")] public static extern Float4x3 operator +(Float4x3 left, Float4x3 right);
        [Native("+")] public static extern Float4x3 operator +(Float4x3 left, float right);
        [Native("+")] public static extern Float4x3 operator +(float left, Float4x3 right);
        [Native("-")] public static extern Float4x3 operator -(Float4x3 left, Float4x3 right);
        [Native("-")] public static extern Float4x3 operator -(Float4x3 left, float right);
        [Native("-")] public static extern Float4x3 operator -(float left, Float4x3 right);
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        [Native("matrixCompMult")] public static extern Float4x3 operator *(Float4x3 left, Float4x3 right);
        [Native("*")] public static extern Float4x3 operator *(Float4x3 left, float right);
        [Native("*")] public static extern Float4x3 operator *(float left, Float4x3 right);
        [Native("/")] public static extern Float4x3 operator /(Float4x3 left, Float4x3 right);
        [Native("/")] public static extern Float4x3 operator /(Float4x3 left, float right);
        [Native("/")] public static extern Float4x3 operator /(float left, Float4x3 right);
        [Native("-")] public static extern Float4x3 operator -(Float4x3 value);
#else
        public Float4x3(float m11, float m12, float m13, float m21, float m22, float m23, float m31, float m32, float m33, float m41, float m42, float m43) { M11 = m11; M12 = m12; M13 = m13; M21 = m21; M22 = m22; M23 = m23; M31 = m31; M32 = m32; M33 = m33; M41 = m41; M42 = m42; M43 = m43; }
        /// <summary>The matrix with these rows.</summary>
        public Float4x3(Float3 row1, Float3 row2, Float3 row3, Float3 row4) { M11 = row1.X; M12 = row1.Y; M13 = row1.Z; M21 = row2.X; M22 = row2.Y; M23 = row2.Z; M31 = row3.X; M32 = row3.Y; M33 = row3.Z; M41 = row4.X; M42 = row4.Y; M43 = row4.Z; }
        /// <summary>Every number of the matrix is the value.</summary>
        public Float4x3(float value) { M11 = value; M12 = value; M13 = value; M21 = value; M22 = value; M23 = value; M31 = value; M32 = value; M33 = value; M41 = value; M42 = value; M43 = value; }

        /// <summary>The first 4 rows and 3 columns of the matrix.</summary>
        public static explicit operator Float4x3(Float4x4 value) { return new Float4x3(value.M11, value.M12, value.M13, value.M21, value.M22, value.M23, value.M31, value.M32, value.M33, value.M41, value.M42, value.M43); }
        /// <summary>A row of the matrix.</summary>
        public Float3 this[int row]
        {
            get { switch (row) { case 0: return new Float3(M11, M12, M13); case 1: return new Float3(M21, M22, M23); case 2: return new Float3(M31, M32, M33); case 3: return new Float3(M41, M42, M43); default: throw new IndexOutOfRangeException(); } }
            set { switch (row) { case 0: M11 = value.X; M12 = value.Y; M13 = value.Z; break; case 1: M21 = value.X; M22 = value.Y; M23 = value.Z; break; case 2: M31 = value.X; M32 = value.Y; M33 = value.Z; break; case 3: M41 = value.X; M42 = value.Y; M43 = value.Z; break; default: throw new IndexOutOfRangeException(); } }
        }

        public static Float4x3 operator +(Float4x3 left, Float4x3 right) { return new Float4x3(left.M11 + right.M11, left.M12 + right.M12, left.M13 + right.M13, left.M21 + right.M21, left.M22 + right.M22, left.M23 + right.M23, left.M31 + right.M31, left.M32 + right.M32, left.M33 + right.M33, left.M41 + right.M41, left.M42 + right.M42, left.M43 + right.M43); }
        public static Float4x3 operator +(Float4x3 left, float right) { return new Float4x3(left.M11 + right, left.M12 + right, left.M13 + right, left.M21 + right, left.M22 + right, left.M23 + right, left.M31 + right, left.M32 + right, left.M33 + right, left.M41 + right, left.M42 + right, left.M43 + right); }
        public static Float4x3 operator +(float left, Float4x3 right) { return new Float4x3(left + right.M11, left + right.M12, left + right.M13, left + right.M21, left + right.M22, left + right.M23, left + right.M31, left + right.M32, left + right.M33, left + right.M41, left + right.M42, left + right.M43); }
        public static Float4x3 operator -(Float4x3 left, Float4x3 right) { return new Float4x3(left.M11 - right.M11, left.M12 - right.M12, left.M13 - right.M13, left.M21 - right.M21, left.M22 - right.M22, left.M23 - right.M23, left.M31 - right.M31, left.M32 - right.M32, left.M33 - right.M33, left.M41 - right.M41, left.M42 - right.M42, left.M43 - right.M43); }
        public static Float4x3 operator -(Float4x3 left, float right) { return new Float4x3(left.M11 - right, left.M12 - right, left.M13 - right, left.M21 - right, left.M22 - right, left.M23 - right, left.M31 - right, left.M32 - right, left.M33 - right, left.M41 - right, left.M42 - right, left.M43 - right); }
        public static Float4x3 operator -(float left, Float4x3 right) { return new Float4x3(left - right.M11, left - right.M12, left - right.M13, left - right.M21, left - right.M22, left - right.M23, left - right.M31, left - right.M32, left - right.M33, left - right.M41, left - right.M42, left - right.M43); }
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        public static Float4x3 operator *(Float4x3 left, Float4x3 right) { return new Float4x3(left.M11 * right.M11, left.M12 * right.M12, left.M13 * right.M13, left.M21 * right.M21, left.M22 * right.M22, left.M23 * right.M23, left.M31 * right.M31, left.M32 * right.M32, left.M33 * right.M33, left.M41 * right.M41, left.M42 * right.M42, left.M43 * right.M43); }
        public static Float4x3 operator *(Float4x3 left, float right) { return new Float4x3(left.M11 * right, left.M12 * right, left.M13 * right, left.M21 * right, left.M22 * right, left.M23 * right, left.M31 * right, left.M32 * right, left.M33 * right, left.M41 * right, left.M42 * right, left.M43 * right); }
        public static Float4x3 operator *(float left, Float4x3 right) { return new Float4x3(left * right.M11, left * right.M12, left * right.M13, left * right.M21, left * right.M22, left * right.M23, left * right.M31, left * right.M32, left * right.M33, left * right.M41, left * right.M42, left * right.M43); }
        public static Float4x3 operator /(Float4x3 left, Float4x3 right) { return new Float4x3(left.M11 / right.M11, left.M12 / right.M12, left.M13 / right.M13, left.M21 / right.M21, left.M22 / right.M22, left.M23 / right.M23, left.M31 / right.M31, left.M32 / right.M32, left.M33 / right.M33, left.M41 / right.M41, left.M42 / right.M42, left.M43 / right.M43); }
        public static Float4x3 operator /(Float4x3 left, float right) { return new Float4x3(left.M11 / right, left.M12 / right, left.M13 / right, left.M21 / right, left.M22 / right, left.M23 / right, left.M31 / right, left.M32 / right, left.M33 / right, left.M41 / right, left.M42 / right, left.M43 / right); }
        public static Float4x3 operator /(float left, Float4x3 right) { return new Float4x3(left / right.M11, left / right.M12, left / right.M13, left / right.M21, left / right.M22, left / right.M23, left / right.M31, left / right.M32, left / right.M33, left / right.M41, left / right.M42, left / right.M43); }
        public static Float4x3 operator -(Float4x3 value) { return new Float4x3(-value.M11, -value.M12, -value.M13, -value.M21, -value.M22, -value.M23, -value.M31, -value.M32, -value.M33, -value.M41, -value.M42, -value.M43); }
#endif
    }

    /// <summary>
    /// 4 rows of 4 numbers. In GLSL it is the type mat4, whose 4 columns are these rows:
    /// GLSL counts a matrix by columns, and written that way a row, a cell and a list of all
    /// numbers are in GLSL what they are here (m[1], the second row, is m[1] there).
    /// </summary>
    [Native("mat4")]
    public struct Float4x4
    {
        [Native("[0][0]")] public float M11; [Native("[0][1]")] public float M12; [Native("[0][2]")] public float M13; [Native("[0][3]")] public float M14;
        [Native("[1][0]")] public float M21; [Native("[1][1]")] public float M22; [Native("[1][2]")] public float M23; [Native("[1][3]")] public float M24;
        [Native("[2][0]")] public float M31; [Native("[2][1]")] public float M32; [Native("[2][2]")] public float M33; [Native("[2][3]")] public float M34;
        [Native("[3][0]")] public float M41; [Native("[3][1]")] public float M42; [Native("[3][2]")] public float M43; [Native("[3][3]")] public float M44;

#if CS2X_GLSL
        [Native("mat4")] public extern Float4x4(float m11, float m12, float m13, float m14, float m21, float m22, float m23, float m24, float m31, float m32, float m33, float m34, float m41, float m42, float m43, float m44);
        /// <summary>The matrix with these rows.</summary>
        [Native("mat4")] public extern Float4x4(Float4 row1, Float4 row2, Float4 row3, Float4 row4);
        /// <summary>Every number of the matrix is the value.</summary>
        [Native("mat4(vec4($1), vec4($1), vec4($1), vec4($1))")] public extern Float4x4(float value);

        /// <summary>A row of the matrix.</summary>
        [Native("[]")] public extern Float4 this[int row] { get; set; }

        [Native("+")] public static extern Float4x4 operator +(Float4x4 left, Float4x4 right);
        [Native("+")] public static extern Float4x4 operator +(Float4x4 left, float right);
        [Native("+")] public static extern Float4x4 operator +(float left, Float4x4 right);
        [Native("-")] public static extern Float4x4 operator -(Float4x4 left, Float4x4 right);
        [Native("-")] public static extern Float4x4 operator -(Float4x4 left, float right);
        [Native("-")] public static extern Float4x4 operator -(float left, Float4x4 right);
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        [Native("matrixCompMult")] public static extern Float4x4 operator *(Float4x4 left, Float4x4 right);
        [Native("*")] public static extern Float4x4 operator *(Float4x4 left, float right);
        [Native("*")] public static extern Float4x4 operator *(float left, Float4x4 right);
        [Native("/")] public static extern Float4x4 operator /(Float4x4 left, Float4x4 right);
        [Native("/")] public static extern Float4x4 operator /(Float4x4 left, float right);
        [Native("/")] public static extern Float4x4 operator /(float left, Float4x4 right);
        [Native("-")] public static extern Float4x4 operator -(Float4x4 value);
#else
        public Float4x4(float m11, float m12, float m13, float m14, float m21, float m22, float m23, float m24, float m31, float m32, float m33, float m34, float m41, float m42, float m43, float m44) { M11 = m11; M12 = m12; M13 = m13; M14 = m14; M21 = m21; M22 = m22; M23 = m23; M24 = m24; M31 = m31; M32 = m32; M33 = m33; M34 = m34; M41 = m41; M42 = m42; M43 = m43; M44 = m44; }
        /// <summary>The matrix with these rows.</summary>
        public Float4x4(Float4 row1, Float4 row2, Float4 row3, Float4 row4) { M11 = row1.X; M12 = row1.Y; M13 = row1.Z; M14 = row1.W; M21 = row2.X; M22 = row2.Y; M23 = row2.Z; M24 = row2.W; M31 = row3.X; M32 = row3.Y; M33 = row3.Z; M34 = row3.W; M41 = row4.X; M42 = row4.Y; M43 = row4.Z; M44 = row4.W; }
        /// <summary>Every number of the matrix is the value.</summary>
        public Float4x4(float value) { M11 = value; M12 = value; M13 = value; M14 = value; M21 = value; M22 = value; M23 = value; M24 = value; M31 = value; M32 = value; M33 = value; M34 = value; M41 = value; M42 = value; M43 = value; M44 = value; }

        /// <summary>A row of the matrix.</summary>
        public Float4 this[int row]
        {
            get { switch (row) { case 0: return new Float4(M11, M12, M13, M14); case 1: return new Float4(M21, M22, M23, M24); case 2: return new Float4(M31, M32, M33, M34); case 3: return new Float4(M41, M42, M43, M44); default: throw new IndexOutOfRangeException(); } }
            set { switch (row) { case 0: M11 = value.X; M12 = value.Y; M13 = value.Z; M14 = value.W; break; case 1: M21 = value.X; M22 = value.Y; M23 = value.Z; M24 = value.W; break; case 2: M31 = value.X; M32 = value.Y; M33 = value.Z; M34 = value.W; break; case 3: M41 = value.X; M42 = value.Y; M43 = value.Z; M44 = value.W; break; default: throw new IndexOutOfRangeException(); } }
        }

        public static Float4x4 operator +(Float4x4 left, Float4x4 right) { return new Float4x4(left.M11 + right.M11, left.M12 + right.M12, left.M13 + right.M13, left.M14 + right.M14, left.M21 + right.M21, left.M22 + right.M22, left.M23 + right.M23, left.M24 + right.M24, left.M31 + right.M31, left.M32 + right.M32, left.M33 + right.M33, left.M34 + right.M34, left.M41 + right.M41, left.M42 + right.M42, left.M43 + right.M43, left.M44 + right.M44); }
        public static Float4x4 operator +(Float4x4 left, float right) { return new Float4x4(left.M11 + right, left.M12 + right, left.M13 + right, left.M14 + right, left.M21 + right, left.M22 + right, left.M23 + right, left.M24 + right, left.M31 + right, left.M32 + right, left.M33 + right, left.M34 + right, left.M41 + right, left.M42 + right, left.M43 + right, left.M44 + right); }
        public static Float4x4 operator +(float left, Float4x4 right) { return new Float4x4(left + right.M11, left + right.M12, left + right.M13, left + right.M14, left + right.M21, left + right.M22, left + right.M23, left + right.M24, left + right.M31, left + right.M32, left + right.M33, left + right.M34, left + right.M41, left + right.M42, left + right.M43, left + right.M44); }
        public static Float4x4 operator -(Float4x4 left, Float4x4 right) { return new Float4x4(left.M11 - right.M11, left.M12 - right.M12, left.M13 - right.M13, left.M14 - right.M14, left.M21 - right.M21, left.M22 - right.M22, left.M23 - right.M23, left.M24 - right.M24, left.M31 - right.M31, left.M32 - right.M32, left.M33 - right.M33, left.M34 - right.M34, left.M41 - right.M41, left.M42 - right.M42, left.M43 - right.M43, left.M44 - right.M44); }
        public static Float4x4 operator -(Float4x4 left, float right) { return new Float4x4(left.M11 - right, left.M12 - right, left.M13 - right, left.M14 - right, left.M21 - right, left.M22 - right, left.M23 - right, left.M24 - right, left.M31 - right, left.M32 - right, left.M33 - right, left.M34 - right, left.M41 - right, left.M42 - right, left.M43 - right, left.M44 - right); }
        public static Float4x4 operator -(float left, Float4x4 right) { return new Float4x4(left - right.M11, left - right.M12, left - right.M13, left - right.M14, left - right.M21, left - right.M22, left - right.M23, left - right.M24, left - right.M31, left - right.M32, left - right.M33, left - right.M34, left - right.M41, left - right.M42, left - right.M43, left - right.M44); }
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        public static Float4x4 operator *(Float4x4 left, Float4x4 right) { return new Float4x4(left.M11 * right.M11, left.M12 * right.M12, left.M13 * right.M13, left.M14 * right.M14, left.M21 * right.M21, left.M22 * right.M22, left.M23 * right.M23, left.M24 * right.M24, left.M31 * right.M31, left.M32 * right.M32, left.M33 * right.M33, left.M34 * right.M34, left.M41 * right.M41, left.M42 * right.M42, left.M43 * right.M43, left.M44 * right.M44); }
        public static Float4x4 operator *(Float4x4 left, float right) { return new Float4x4(left.M11 * right, left.M12 * right, left.M13 * right, left.M14 * right, left.M21 * right, left.M22 * right, left.M23 * right, left.M24 * right, left.M31 * right, left.M32 * right, left.M33 * right, left.M34 * right, left.M41 * right, left.M42 * right, left.M43 * right, left.M44 * right); }
        public static Float4x4 operator *(float left, Float4x4 right) { return new Float4x4(left * right.M11, left * right.M12, left * right.M13, left * right.M14, left * right.M21, left * right.M22, left * right.M23, left * right.M24, left * right.M31, left * right.M32, left * right.M33, left * right.M34, left * right.M41, left * right.M42, left * right.M43, left * right.M44); }
        public static Float4x4 operator /(Float4x4 left, Float4x4 right) { return new Float4x4(left.M11 / right.M11, left.M12 / right.M12, left.M13 / right.M13, left.M14 / right.M14, left.M21 / right.M21, left.M22 / right.M22, left.M23 / right.M23, left.M24 / right.M24, left.M31 / right.M31, left.M32 / right.M32, left.M33 / right.M33, left.M34 / right.M34, left.M41 / right.M41, left.M42 / right.M42, left.M43 / right.M43, left.M44 / right.M44); }
        public static Float4x4 operator /(Float4x4 left, float right) { return new Float4x4(left.M11 / right, left.M12 / right, left.M13 / right, left.M14 / right, left.M21 / right, left.M22 / right, left.M23 / right, left.M24 / right, left.M31 / right, left.M32 / right, left.M33 / right, left.M34 / right, left.M41 / right, left.M42 / right, left.M43 / right, left.M44 / right); }
        public static Float4x4 operator /(float left, Float4x4 right) { return new Float4x4(left / right.M11, left / right.M12, left / right.M13, left / right.M14, left / right.M21, left / right.M22, left / right.M23, left / right.M24, left / right.M31, left / right.M32, left / right.M33, left / right.M34, left / right.M41, left / right.M42, left / right.M43, left / right.M44); }
        public static Float4x4 operator -(Float4x4 value) { return new Float4x4(-value.M11, -value.M12, -value.M13, -value.M14, -value.M21, -value.M22, -value.M23, -value.M24, -value.M31, -value.M32, -value.M33, -value.M34, -value.M41, -value.M42, -value.M43, -value.M44); }
#endif
    }
}

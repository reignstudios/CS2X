// Written by Generate.ps1. Do not edit: change the script and run it.
//
// CS2X_SHADER is defined by every shader core library project (CS2X.CoreLib.HLSL, CS2X.CoreLib.GLSL,
// CS2X.CoreLib.Metal), which all compile this file: the members are then extern and stand for
// what the shader language of the build has, which their attributes say for each language.
// Without it (a build with real .NET, to run a shader on the CPU) the same members have C# bodies.

using System;

#pragma warning disable CS0660, CS0661 // == and != without Equals: these types compare component by component

namespace CS2X
{
    /// <summary>
    /// 2 rows of 2 numbers.
    ///  - In HLSL it is the type float2x2.
    ///  - In GLSL it is the type mat2, whose 2 columns are these rows: GLSL counts a matrix by
    ///    columns, and written that way a row, a cell and a list of all numbers are in GLSL what
    ///    they are here (m[1], the second row, is m[1] there).
    ///  - In MSL it is the type float2x2: the same matrix, which MSL names by its 2 columns of 2
    ///    numbers. A matrix of MSL is its columns (m[1] is the second column there), so a row, and
    ///    a list of all numbers row by row, are written out for MSL.
    /// </summary>
    [Hlsl("float2x2"), Glsl("mat2"), Msl("float2x2")]
    public struct Float2x2
    {
        [Hlsl("_11"), Glsl("[0][0]"), Msl("[0][0]")] public float M11;
        [Hlsl("_12"), Glsl("[0][1]"), Msl("[1][0]")] public float M12;
        [Hlsl("_21"), Glsl("[1][0]"), Msl("[0][1]")] public float M21;
        [Hlsl("_22"), Glsl("[1][1]"), Msl("[1][1]")] public float M22;

#if CS2X_SHADER
        [Hlsl("float2x2"), Glsl("mat2"), Msl("float2x2(float2($1, $3), float2($2, $4))")] public extern Float2x2(float m11, float m12, float m21, float m22);
        /// <summary>The matrix with these rows.</summary>
        [Hlsl("float2x2"), Glsl("mat2"), Msl("transpose(float2x2($1, $2))")] public extern Float2x2(Float2 row1, Float2 row2);
        /// <summary>Every number of the matrix is the value.</summary>
        [Hlsl("(float2x2)"), Glsl("mat2(vec2($1), vec2($1))"), Msl("float2x2(float2($1), float2($1))")] public extern Float2x2(float value);

        /// <summary>The first 2 rows and 2 columns of the matrix.</summary>
        [Hlsl("(float2x2)"), Glsl("mat2"), Msl("float2x2($1[0], $1[1])"), GlslVersion(120, 100)] public static extern explicit operator Float2x2(Float2x3 value);
        /// <summary>The first 2 rows and 2 columns of the matrix.</summary>
        [Hlsl("(float2x2)"), Glsl("mat2"), Msl("float2x2($1[0], $1[1])"), GlslVersion(120, 100)] public static extern explicit operator Float2x2(Float2x4 value);
        /// <summary>The first 2 rows and 2 columns of the matrix.</summary>
        [Hlsl("(float2x2)"), Glsl("mat2"), Msl("float2x2($1[0].xy, $1[1].xy)"), GlslVersion(120, 100)] public static extern explicit operator Float2x2(Float3x2 value);
        /// <summary>The first 2 rows and 2 columns of the matrix.</summary>
        [Hlsl("(float2x2)"), Glsl("mat2"), Msl("float2x2($1[0].xy, $1[1].xy)"), GlslVersion(120, 100)] public static extern explicit operator Float2x2(Float3x3 value);
        /// <summary>The first 2 rows and 2 columns of the matrix.</summary>
        [Hlsl("(float2x2)"), Glsl("mat2"), Msl("float2x2($1[0].xy, $1[1].xy)"), GlslVersion(120, 100)] public static extern explicit operator Float2x2(Float3x4 value);
        /// <summary>The first 2 rows and 2 columns of the matrix.</summary>
        [Hlsl("(float2x2)"), Glsl("mat2"), Msl("float2x2($1[0].xy, $1[1].xy)"), GlslVersion(120, 100)] public static extern explicit operator Float2x2(Float4x2 value);
        /// <summary>The first 2 rows and 2 columns of the matrix.</summary>
        [Hlsl("(float2x2)"), Glsl("mat2"), Msl("float2x2($1[0].xy, $1[1].xy)"), GlslVersion(120, 100)] public static extern explicit operator Float2x2(Float4x3 value);
        /// <summary>The first 2 rows and 2 columns of the matrix.</summary>
        [Hlsl("(float2x2)"), Glsl("mat2"), Msl("float2x2($1[0].xy, $1[1].xy)"), GlslVersion(120, 100)] public static extern explicit operator Float2x2(Float4x4 value);
        /// <summary>A row of the matrix.</summary>
        [Hlsl("[]"), Glsl("[]"), Msl("row")] public extern Float2 this[int row] { get; set; }

        [Native("+")] public static extern Float2x2 operator +(Float2x2 left, Float2x2 right);
        [Hlsl("+"), Glsl("+"), Msl("float2x2($1[0] + $2, $1[1] + $2)")] public static extern Float2x2 operator +(Float2x2 left, float right);
        [Hlsl("+"), Glsl("+"), Msl("float2x2($1 + $2[0], $1 + $2[1])")] public static extern Float2x2 operator +(float left, Float2x2 right);
        [Native("-")] public static extern Float2x2 operator -(Float2x2 left, Float2x2 right);
        [Hlsl("-"), Glsl("-"), Msl("float2x2($1[0] - $2, $1[1] - $2)")] public static extern Float2x2 operator -(Float2x2 left, float right);
        [Hlsl("-"), Glsl("-"), Msl("float2x2($1 - $2[0], $1 - $2[1])")] public static extern Float2x2 operator -(float left, Float2x2 right);
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        [Hlsl("*"), Glsl("matrixCompMult"), Msl("float2x2($1[0] * $2[0], $1[1] * $2[1])")] public static extern Float2x2 operator *(Float2x2 left, Float2x2 right);
        [Native("*")] public static extern Float2x2 operator *(Float2x2 left, float right);
        [Native("*")] public static extern Float2x2 operator *(float left, Float2x2 right);
        [Hlsl("/"), Glsl("/"), Msl("float2x2($1[0] / $2[0], $1[1] / $2[1])")] public static extern Float2x2 operator /(Float2x2 left, Float2x2 right);
        [Hlsl("/"), Glsl("/"), Msl("float2x2($1[0] / $2, $1[1] / $2)")] public static extern Float2x2 operator /(Float2x2 left, float right);
        [Hlsl("/"), Glsl("/"), Msl("float2x2($1 / $2[0], $1 / $2[1])")] public static extern Float2x2 operator /(float left, Float2x2 right);
        [Hlsl("-"), Glsl("-"), Msl("float2x2(-$1[0], -$1[1])")] public static extern Float2x2 operator -(Float2x2 value);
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
    /// 2 rows of 3 numbers.
    ///  - In HLSL it is the type float2x3.
    ///  - In GLSL it is the type mat2x3, whose 2 columns are these rows: GLSL counts a matrix by
    ///    columns, and written that way a row, a cell and a list of all numbers are in GLSL what
    ///    they are here (m[1], the second row, is m[1] there).
    ///  - In MSL it is the type float3x2: the same matrix, which MSL names by its 3 columns of 2
    ///    numbers. A matrix of MSL is its columns (m[1] is the second column there), so a row, and
    ///    a list of all numbers row by row, are written out for MSL.
    /// </summary>
    [Hlsl("float2x3"), Glsl("mat2x3"), Msl("float3x2"), GlslVersion(120, 300)]
    public struct Float2x3
    {
        [Hlsl("_11"), Glsl("[0][0]"), Msl("[0][0]")] public float M11;
        [Hlsl("_12"), Glsl("[0][1]"), Msl("[1][0]")] public float M12;
        [Hlsl("_13"), Glsl("[0][2]"), Msl("[2][0]")] public float M13;
        [Hlsl("_21"), Glsl("[1][0]"), Msl("[0][1]")] public float M21;
        [Hlsl("_22"), Glsl("[1][1]"), Msl("[1][1]")] public float M22;
        [Hlsl("_23"), Glsl("[1][2]"), Msl("[2][1]")] public float M23;

#if CS2X_SHADER
        [Hlsl("float2x3"), Glsl("mat2x3"), Msl("float3x2(float2($1, $4), float2($2, $5), float2($3, $6))")] public extern Float2x3(float m11, float m12, float m13, float m21, float m22, float m23);
        /// <summary>The matrix with these rows.</summary>
        [Hlsl("float2x3"), Glsl("mat2x3"), Msl("transpose(float2x3($1, $2))")] public extern Float2x3(Float3 row1, Float3 row2);
        /// <summary>Every number of the matrix is the value.</summary>
        [Hlsl("(float2x3)"), Glsl("mat2x3(vec3($1), vec3($1))"), Msl("float3x2(float2($1), float2($1), float2($1))")] public extern Float2x3(float value);

        /// <summary>The first 2 rows and 3 columns of the matrix.</summary>
        [Hlsl("(float2x3)"), Glsl("mat2x3"), Msl("float3x2($1[0], $1[1], $1[2])"), GlslVersion(120, 100)] public static extern explicit operator Float2x3(Float2x4 value);
        /// <summary>The first 2 rows and 3 columns of the matrix.</summary>
        [Hlsl("(float2x3)"), Glsl("mat2x3"), Msl("float3x2($1[0].xy, $1[1].xy, $1[2].xy)"), GlslVersion(120, 100)] public static extern explicit operator Float2x3(Float3x3 value);
        /// <summary>The first 2 rows and 3 columns of the matrix.</summary>
        [Hlsl("(float2x3)"), Glsl("mat2x3"), Msl("float3x2($1[0].xy, $1[1].xy, $1[2].xy)"), GlslVersion(120, 100)] public static extern explicit operator Float2x3(Float3x4 value);
        /// <summary>The first 2 rows and 3 columns of the matrix.</summary>
        [Hlsl("(float2x3)"), Glsl("mat2x3"), Msl("float3x2($1[0].xy, $1[1].xy, $1[2].xy)"), GlslVersion(120, 100)] public static extern explicit operator Float2x3(Float4x3 value);
        /// <summary>The first 2 rows and 3 columns of the matrix.</summary>
        [Hlsl("(float2x3)"), Glsl("mat2x3"), Msl("float3x2($1[0].xy, $1[1].xy, $1[2].xy)"), GlslVersion(120, 100)] public static extern explicit operator Float2x3(Float4x4 value);
        /// <summary>A row of the matrix.</summary>
        [Hlsl("[]"), Glsl("[]"), Msl("row")] public extern Float3 this[int row] { get; set; }

        [Native("+")] public static extern Float2x3 operator +(Float2x3 left, Float2x3 right);
        [Hlsl("+"), Glsl("+"), Msl("float3x2($1[0] + $2, $1[1] + $2, $1[2] + $2)")] public static extern Float2x3 operator +(Float2x3 left, float right);
        [Hlsl("+"), Glsl("+"), Msl("float3x2($1 + $2[0], $1 + $2[1], $1 + $2[2])")] public static extern Float2x3 operator +(float left, Float2x3 right);
        [Native("-")] public static extern Float2x3 operator -(Float2x3 left, Float2x3 right);
        [Hlsl("-"), Glsl("-"), Msl("float3x2($1[0] - $2, $1[1] - $2, $1[2] - $2)")] public static extern Float2x3 operator -(Float2x3 left, float right);
        [Hlsl("-"), Glsl("-"), Msl("float3x2($1 - $2[0], $1 - $2[1], $1 - $2[2])")] public static extern Float2x3 operator -(float left, Float2x3 right);
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        [Hlsl("*"), Glsl("matrixCompMult"), Msl("float3x2($1[0] * $2[0], $1[1] * $2[1], $1[2] * $2[2])")] public static extern Float2x3 operator *(Float2x3 left, Float2x3 right);
        [Native("*")] public static extern Float2x3 operator *(Float2x3 left, float right);
        [Native("*")] public static extern Float2x3 operator *(float left, Float2x3 right);
        [Hlsl("/"), Glsl("/"), Msl("float3x2($1[0] / $2[0], $1[1] / $2[1], $1[2] / $2[2])")] public static extern Float2x3 operator /(Float2x3 left, Float2x3 right);
        [Hlsl("/"), Glsl("/"), Msl("float3x2($1[0] / $2, $1[1] / $2, $1[2] / $2)")] public static extern Float2x3 operator /(Float2x3 left, float right);
        [Hlsl("/"), Glsl("/"), Msl("float3x2($1 / $2[0], $1 / $2[1], $1 / $2[2])")] public static extern Float2x3 operator /(float left, Float2x3 right);
        [Hlsl("-"), Glsl("-"), Msl("float3x2(-$1[0], -$1[1], -$1[2])")] public static extern Float2x3 operator -(Float2x3 value);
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
    /// 2 rows of 4 numbers.
    ///  - In HLSL it is the type float2x4.
    ///  - In GLSL it is the type mat2x4, whose 2 columns are these rows: GLSL counts a matrix by
    ///    columns, and written that way a row, a cell and a list of all numbers are in GLSL what
    ///    they are here (m[1], the second row, is m[1] there).
    ///  - In MSL it is the type float4x2: the same matrix, which MSL names by its 4 columns of 2
    ///    numbers. A matrix of MSL is its columns (m[1] is the second column there), so a row, and
    ///    a list of all numbers row by row, are written out for MSL.
    /// </summary>
    [Hlsl("float2x4"), Glsl("mat2x4"), Msl("float4x2"), GlslVersion(120, 300)]
    public struct Float2x4
    {
        [Hlsl("_11"), Glsl("[0][0]"), Msl("[0][0]")] public float M11;
        [Hlsl("_12"), Glsl("[0][1]"), Msl("[1][0]")] public float M12;
        [Hlsl("_13"), Glsl("[0][2]"), Msl("[2][0]")] public float M13;
        [Hlsl("_14"), Glsl("[0][3]"), Msl("[3][0]")] public float M14;
        [Hlsl("_21"), Glsl("[1][0]"), Msl("[0][1]")] public float M21;
        [Hlsl("_22"), Glsl("[1][1]"), Msl("[1][1]")] public float M22;
        [Hlsl("_23"), Glsl("[1][2]"), Msl("[2][1]")] public float M23;
        [Hlsl("_24"), Glsl("[1][3]"), Msl("[3][1]")] public float M24;

#if CS2X_SHADER
        [Hlsl("float2x4"), Glsl("mat2x4"), Msl("float4x2(float2($1, $5), float2($2, $6), float2($3, $7), float2($4, $8))")] public extern Float2x4(float m11, float m12, float m13, float m14, float m21, float m22, float m23, float m24);
        /// <summary>The matrix with these rows.</summary>
        [Hlsl("float2x4"), Glsl("mat2x4"), Msl("transpose(float2x4($1, $2))")] public extern Float2x4(Float4 row1, Float4 row2);
        /// <summary>Every number of the matrix is the value.</summary>
        [Hlsl("(float2x4)"), Glsl("mat2x4(vec4($1), vec4($1))"), Msl("float4x2(float2($1), float2($1), float2($1), float2($1))")] public extern Float2x4(float value);

        /// <summary>The first 2 rows and 4 columns of the matrix.</summary>
        [Hlsl("(float2x4)"), Glsl("mat2x4"), Msl("float4x2($1[0].xy, $1[1].xy, $1[2].xy, $1[3].xy)"), GlslVersion(120, 100)] public static extern explicit operator Float2x4(Float3x4 value);
        /// <summary>The first 2 rows and 4 columns of the matrix.</summary>
        [Hlsl("(float2x4)"), Glsl("mat2x4"), Msl("float4x2($1[0].xy, $1[1].xy, $1[2].xy, $1[3].xy)"), GlslVersion(120, 100)] public static extern explicit operator Float2x4(Float4x4 value);
        /// <summary>A row of the matrix.</summary>
        [Hlsl("[]"), Glsl("[]"), Msl("row")] public extern Float4 this[int row] { get; set; }

        [Native("+")] public static extern Float2x4 operator +(Float2x4 left, Float2x4 right);
        [Hlsl("+"), Glsl("+"), Msl("float4x2($1[0] + $2, $1[1] + $2, $1[2] + $2, $1[3] + $2)")] public static extern Float2x4 operator +(Float2x4 left, float right);
        [Hlsl("+"), Glsl("+"), Msl("float4x2($1 + $2[0], $1 + $2[1], $1 + $2[2], $1 + $2[3])")] public static extern Float2x4 operator +(float left, Float2x4 right);
        [Native("-")] public static extern Float2x4 operator -(Float2x4 left, Float2x4 right);
        [Hlsl("-"), Glsl("-"), Msl("float4x2($1[0] - $2, $1[1] - $2, $1[2] - $2, $1[3] - $2)")] public static extern Float2x4 operator -(Float2x4 left, float right);
        [Hlsl("-"), Glsl("-"), Msl("float4x2($1 - $2[0], $1 - $2[1], $1 - $2[2], $1 - $2[3])")] public static extern Float2x4 operator -(float left, Float2x4 right);
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        [Hlsl("*"), Glsl("matrixCompMult"), Msl("float4x2($1[0] * $2[0], $1[1] * $2[1], $1[2] * $2[2], $1[3] * $2[3])")] public static extern Float2x4 operator *(Float2x4 left, Float2x4 right);
        [Native("*")] public static extern Float2x4 operator *(Float2x4 left, float right);
        [Native("*")] public static extern Float2x4 operator *(float left, Float2x4 right);
        [Hlsl("/"), Glsl("/"), Msl("float4x2($1[0] / $2[0], $1[1] / $2[1], $1[2] / $2[2], $1[3] / $2[3])")] public static extern Float2x4 operator /(Float2x4 left, Float2x4 right);
        [Hlsl("/"), Glsl("/"), Msl("float4x2($1[0] / $2, $1[1] / $2, $1[2] / $2, $1[3] / $2)")] public static extern Float2x4 operator /(Float2x4 left, float right);
        [Hlsl("/"), Glsl("/"), Msl("float4x2($1 / $2[0], $1 / $2[1], $1 / $2[2], $1 / $2[3])")] public static extern Float2x4 operator /(float left, Float2x4 right);
        [Hlsl("-"), Glsl("-"), Msl("float4x2(-$1[0], -$1[1], -$1[2], -$1[3])")] public static extern Float2x4 operator -(Float2x4 value);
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
    /// 3 rows of 2 numbers.
    ///  - In HLSL it is the type float3x2.
    ///  - In GLSL it is the type mat3x2, whose 3 columns are these rows: GLSL counts a matrix by
    ///    columns, and written that way a row, a cell and a list of all numbers are in GLSL what
    ///    they are here (m[1], the second row, is m[1] there).
    ///  - In MSL it is the type float2x3: the same matrix, which MSL names by its 2 columns of 3
    ///    numbers. A matrix of MSL is its columns (m[1] is the second column there), so a row, and
    ///    a list of all numbers row by row, are written out for MSL.
    /// </summary>
    [Hlsl("float3x2"), Glsl("mat3x2"), Msl("float2x3"), GlslVersion(120, 300)]
    public struct Float3x2
    {
        [Hlsl("_11"), Glsl("[0][0]"), Msl("[0][0]")] public float M11;
        [Hlsl("_12"), Glsl("[0][1]"), Msl("[1][0]")] public float M12;
        [Hlsl("_21"), Glsl("[1][0]"), Msl("[0][1]")] public float M21;
        [Hlsl("_22"), Glsl("[1][1]"), Msl("[1][1]")] public float M22;
        [Hlsl("_31"), Glsl("[2][0]"), Msl("[0][2]")] public float M31;
        [Hlsl("_32"), Glsl("[2][1]"), Msl("[1][2]")] public float M32;

#if CS2X_SHADER
        [Hlsl("float3x2"), Glsl("mat3x2"), Msl("float2x3(float3($1, $3, $5), float3($2, $4, $6))")] public extern Float3x2(float m11, float m12, float m21, float m22, float m31, float m32);
        /// <summary>The matrix with these rows.</summary>
        [Hlsl("float3x2"), Glsl("mat3x2"), Msl("transpose(float3x2($1, $2, $3))")] public extern Float3x2(Float2 row1, Float2 row2, Float2 row3);
        /// <summary>Every number of the matrix is the value.</summary>
        [Hlsl("(float3x2)"), Glsl("mat3x2(vec2($1), vec2($1), vec2($1))"), Msl("float2x3(float3($1), float3($1))")] public extern Float3x2(float value);

        /// <summary>The first 3 rows and 2 columns of the matrix.</summary>
        [Hlsl("(float3x2)"), Glsl("mat3x2"), Msl("float2x3($1[0], $1[1])"), GlslVersion(120, 100)] public static extern explicit operator Float3x2(Float3x3 value);
        /// <summary>The first 3 rows and 2 columns of the matrix.</summary>
        [Hlsl("(float3x2)"), Glsl("mat3x2"), Msl("float2x3($1[0], $1[1])"), GlslVersion(120, 100)] public static extern explicit operator Float3x2(Float3x4 value);
        /// <summary>The first 3 rows and 2 columns of the matrix.</summary>
        [Hlsl("(float3x2)"), Glsl("mat3x2"), Msl("float2x3($1[0].xyz, $1[1].xyz)"), GlslVersion(120, 100)] public static extern explicit operator Float3x2(Float4x2 value);
        /// <summary>The first 3 rows and 2 columns of the matrix.</summary>
        [Hlsl("(float3x2)"), Glsl("mat3x2"), Msl("float2x3($1[0].xyz, $1[1].xyz)"), GlslVersion(120, 100)] public static extern explicit operator Float3x2(Float4x3 value);
        /// <summary>The first 3 rows and 2 columns of the matrix.</summary>
        [Hlsl("(float3x2)"), Glsl("mat3x2"), Msl("float2x3($1[0].xyz, $1[1].xyz)"), GlslVersion(120, 100)] public static extern explicit operator Float3x2(Float4x4 value);
        /// <summary>A row of the matrix.</summary>
        [Hlsl("[]"), Glsl("[]"), Msl("row")] public extern Float2 this[int row] { get; set; }

        [Native("+")] public static extern Float3x2 operator +(Float3x2 left, Float3x2 right);
        [Hlsl("+"), Glsl("+"), Msl("float2x3($1[0] + $2, $1[1] + $2)")] public static extern Float3x2 operator +(Float3x2 left, float right);
        [Hlsl("+"), Glsl("+"), Msl("float2x3($1 + $2[0], $1 + $2[1])")] public static extern Float3x2 operator +(float left, Float3x2 right);
        [Native("-")] public static extern Float3x2 operator -(Float3x2 left, Float3x2 right);
        [Hlsl("-"), Glsl("-"), Msl("float2x3($1[0] - $2, $1[1] - $2)")] public static extern Float3x2 operator -(Float3x2 left, float right);
        [Hlsl("-"), Glsl("-"), Msl("float2x3($1 - $2[0], $1 - $2[1])")] public static extern Float3x2 operator -(float left, Float3x2 right);
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        [Hlsl("*"), Glsl("matrixCompMult"), Msl("float2x3($1[0] * $2[0], $1[1] * $2[1])")] public static extern Float3x2 operator *(Float3x2 left, Float3x2 right);
        [Native("*")] public static extern Float3x2 operator *(Float3x2 left, float right);
        [Native("*")] public static extern Float3x2 operator *(float left, Float3x2 right);
        [Hlsl("/"), Glsl("/"), Msl("float2x3($1[0] / $2[0], $1[1] / $2[1])")] public static extern Float3x2 operator /(Float3x2 left, Float3x2 right);
        [Hlsl("/"), Glsl("/"), Msl("float2x3($1[0] / $2, $1[1] / $2)")] public static extern Float3x2 operator /(Float3x2 left, float right);
        [Hlsl("/"), Glsl("/"), Msl("float2x3($1 / $2[0], $1 / $2[1])")] public static extern Float3x2 operator /(float left, Float3x2 right);
        [Hlsl("-"), Glsl("-"), Msl("float2x3(-$1[0], -$1[1])")] public static extern Float3x2 operator -(Float3x2 value);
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
    /// 3 rows of 3 numbers.
    ///  - In HLSL it is the type float3x3.
    ///  - In GLSL it is the type mat3, whose 3 columns are these rows: GLSL counts a matrix by
    ///    columns, and written that way a row, a cell and a list of all numbers are in GLSL what
    ///    they are here (m[1], the second row, is m[1] there).
    ///  - In MSL it is the type float3x3: the same matrix, which MSL names by its 3 columns of 3
    ///    numbers. A matrix of MSL is its columns (m[1] is the second column there), so a row, and
    ///    a list of all numbers row by row, are written out for MSL.
    /// </summary>
    [Hlsl("float3x3"), Glsl("mat3"), Msl("float3x3")]
    public struct Float3x3
    {
        [Hlsl("_11"), Glsl("[0][0]"), Msl("[0][0]")] public float M11;
        [Hlsl("_12"), Glsl("[0][1]"), Msl("[1][0]")] public float M12;
        [Hlsl("_13"), Glsl("[0][2]"), Msl("[2][0]")] public float M13;
        [Hlsl("_21"), Glsl("[1][0]"), Msl("[0][1]")] public float M21;
        [Hlsl("_22"), Glsl("[1][1]"), Msl("[1][1]")] public float M22;
        [Hlsl("_23"), Glsl("[1][2]"), Msl("[2][1]")] public float M23;
        [Hlsl("_31"), Glsl("[2][0]"), Msl("[0][2]")] public float M31;
        [Hlsl("_32"), Glsl("[2][1]"), Msl("[1][2]")] public float M32;
        [Hlsl("_33"), Glsl("[2][2]"), Msl("[2][2]")] public float M33;

#if CS2X_SHADER
        [Hlsl("float3x3"), Glsl("mat3"), Msl("float3x3(float3($1, $4, $7), float3($2, $5, $8), float3($3, $6, $9))")] public extern Float3x3(float m11, float m12, float m13, float m21, float m22, float m23, float m31, float m32, float m33);
        /// <summary>The matrix with these rows.</summary>
        [Hlsl("float3x3"), Glsl("mat3"), Msl("transpose(float3x3($1, $2, $3))")] public extern Float3x3(Float3 row1, Float3 row2, Float3 row3);
        /// <summary>Every number of the matrix is the value.</summary>
        [Hlsl("(float3x3)"), Glsl("mat3(vec3($1), vec3($1), vec3($1))"), Msl("float3x3(float3($1), float3($1), float3($1))")] public extern Float3x3(float value);

        /// <summary>The first 3 rows and 3 columns of the matrix.</summary>
        [Hlsl("(float3x3)"), Glsl("mat3"), Msl("float3x3($1[0], $1[1], $1[2])"), GlslVersion(120, 100)] public static extern explicit operator Float3x3(Float3x4 value);
        /// <summary>The first 3 rows and 3 columns of the matrix.</summary>
        [Hlsl("(float3x3)"), Glsl("mat3"), Msl("float3x3($1[0].xyz, $1[1].xyz, $1[2].xyz)"), GlslVersion(120, 100)] public static extern explicit operator Float3x3(Float4x3 value);
        /// <summary>The first 3 rows and 3 columns of the matrix.</summary>
        [Hlsl("(float3x3)"), Glsl("mat3"), Msl("float3x3($1[0].xyz, $1[1].xyz, $1[2].xyz)"), GlslVersion(120, 100)] public static extern explicit operator Float3x3(Float4x4 value);
        /// <summary>A row of the matrix.</summary>
        [Hlsl("[]"), Glsl("[]"), Msl("row")] public extern Float3 this[int row] { get; set; }

        [Native("+")] public static extern Float3x3 operator +(Float3x3 left, Float3x3 right);
        [Hlsl("+"), Glsl("+"), Msl("float3x3($1[0] + $2, $1[1] + $2, $1[2] + $2)")] public static extern Float3x3 operator +(Float3x3 left, float right);
        [Hlsl("+"), Glsl("+"), Msl("float3x3($1 + $2[0], $1 + $2[1], $1 + $2[2])")] public static extern Float3x3 operator +(float left, Float3x3 right);
        [Native("-")] public static extern Float3x3 operator -(Float3x3 left, Float3x3 right);
        [Hlsl("-"), Glsl("-"), Msl("float3x3($1[0] - $2, $1[1] - $2, $1[2] - $2)")] public static extern Float3x3 operator -(Float3x3 left, float right);
        [Hlsl("-"), Glsl("-"), Msl("float3x3($1 - $2[0], $1 - $2[1], $1 - $2[2])")] public static extern Float3x3 operator -(float left, Float3x3 right);
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        [Hlsl("*"), Glsl("matrixCompMult"), Msl("float3x3($1[0] * $2[0], $1[1] * $2[1], $1[2] * $2[2])")] public static extern Float3x3 operator *(Float3x3 left, Float3x3 right);
        [Native("*")] public static extern Float3x3 operator *(Float3x3 left, float right);
        [Native("*")] public static extern Float3x3 operator *(float left, Float3x3 right);
        [Hlsl("/"), Glsl("/"), Msl("float3x3($1[0] / $2[0], $1[1] / $2[1], $1[2] / $2[2])")] public static extern Float3x3 operator /(Float3x3 left, Float3x3 right);
        [Hlsl("/"), Glsl("/"), Msl("float3x3($1[0] / $2, $1[1] / $2, $1[2] / $2)")] public static extern Float3x3 operator /(Float3x3 left, float right);
        [Hlsl("/"), Glsl("/"), Msl("float3x3($1 / $2[0], $1 / $2[1], $1 / $2[2])")] public static extern Float3x3 operator /(float left, Float3x3 right);
        [Hlsl("-"), Glsl("-"), Msl("float3x3(-$1[0], -$1[1], -$1[2])")] public static extern Float3x3 operator -(Float3x3 value);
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
    /// 3 rows of 4 numbers.
    ///  - In HLSL it is the type float3x4.
    ///  - In GLSL it is the type mat3x4, whose 3 columns are these rows: GLSL counts a matrix by
    ///    columns, and written that way a row, a cell and a list of all numbers are in GLSL what
    ///    they are here (m[1], the second row, is m[1] there).
    ///  - In MSL it is the type float4x3: the same matrix, which MSL names by its 4 columns of 3
    ///    numbers. A matrix of MSL is its columns (m[1] is the second column there), so a row, and
    ///    a list of all numbers row by row, are written out for MSL.
    /// </summary>
    [Hlsl("float3x4"), Glsl("mat3x4"), Msl("float4x3"), GlslVersion(120, 300)]
    public struct Float3x4
    {
        [Hlsl("_11"), Glsl("[0][0]"), Msl("[0][0]")] public float M11;
        [Hlsl("_12"), Glsl("[0][1]"), Msl("[1][0]")] public float M12;
        [Hlsl("_13"), Glsl("[0][2]"), Msl("[2][0]")] public float M13;
        [Hlsl("_14"), Glsl("[0][3]"), Msl("[3][0]")] public float M14;
        [Hlsl("_21"), Glsl("[1][0]"), Msl("[0][1]")] public float M21;
        [Hlsl("_22"), Glsl("[1][1]"), Msl("[1][1]")] public float M22;
        [Hlsl("_23"), Glsl("[1][2]"), Msl("[2][1]")] public float M23;
        [Hlsl("_24"), Glsl("[1][3]"), Msl("[3][1]")] public float M24;
        [Hlsl("_31"), Glsl("[2][0]"), Msl("[0][2]")] public float M31;
        [Hlsl("_32"), Glsl("[2][1]"), Msl("[1][2]")] public float M32;
        [Hlsl("_33"), Glsl("[2][2]"), Msl("[2][2]")] public float M33;
        [Hlsl("_34"), Glsl("[2][3]"), Msl("[3][2]")] public float M34;

#if CS2X_SHADER
        [Hlsl("float3x4"), Glsl("mat3x4"), Msl("float4x3(float3($1, $5, $9), float3($2, $6, $10), float3($3, $7, $11), float3($4, $8, $12))")] public extern Float3x4(float m11, float m12, float m13, float m14, float m21, float m22, float m23, float m24, float m31, float m32, float m33, float m34);
        /// <summary>The matrix with these rows.</summary>
        [Hlsl("float3x4"), Glsl("mat3x4"), Msl("transpose(float3x4($1, $2, $3))")] public extern Float3x4(Float4 row1, Float4 row2, Float4 row3);
        /// <summary>Every number of the matrix is the value.</summary>
        [Hlsl("(float3x4)"), Glsl("mat3x4(vec4($1), vec4($1), vec4($1))"), Msl("float4x3(float3($1), float3($1), float3($1), float3($1))")] public extern Float3x4(float value);

        /// <summary>The first 3 rows and 4 columns of the matrix.</summary>
        [Hlsl("(float3x4)"), Glsl("mat3x4"), Msl("float4x3($1[0].xyz, $1[1].xyz, $1[2].xyz, $1[3].xyz)"), GlslVersion(120, 100)] public static extern explicit operator Float3x4(Float4x4 value);
        /// <summary>A row of the matrix.</summary>
        [Hlsl("[]"), Glsl("[]"), Msl("row")] public extern Float4 this[int row] { get; set; }

        [Native("+")] public static extern Float3x4 operator +(Float3x4 left, Float3x4 right);
        [Hlsl("+"), Glsl("+"), Msl("float4x3($1[0] + $2, $1[1] + $2, $1[2] + $2, $1[3] + $2)")] public static extern Float3x4 operator +(Float3x4 left, float right);
        [Hlsl("+"), Glsl("+"), Msl("float4x3($1 + $2[0], $1 + $2[1], $1 + $2[2], $1 + $2[3])")] public static extern Float3x4 operator +(float left, Float3x4 right);
        [Native("-")] public static extern Float3x4 operator -(Float3x4 left, Float3x4 right);
        [Hlsl("-"), Glsl("-"), Msl("float4x3($1[0] - $2, $1[1] - $2, $1[2] - $2, $1[3] - $2)")] public static extern Float3x4 operator -(Float3x4 left, float right);
        [Hlsl("-"), Glsl("-"), Msl("float4x3($1 - $2[0], $1 - $2[1], $1 - $2[2], $1 - $2[3])")] public static extern Float3x4 operator -(float left, Float3x4 right);
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        [Hlsl("*"), Glsl("matrixCompMult"), Msl("float4x3($1[0] * $2[0], $1[1] * $2[1], $1[2] * $2[2], $1[3] * $2[3])")] public static extern Float3x4 operator *(Float3x4 left, Float3x4 right);
        [Native("*")] public static extern Float3x4 operator *(Float3x4 left, float right);
        [Native("*")] public static extern Float3x4 operator *(float left, Float3x4 right);
        [Hlsl("/"), Glsl("/"), Msl("float4x3($1[0] / $2[0], $1[1] / $2[1], $1[2] / $2[2], $1[3] / $2[3])")] public static extern Float3x4 operator /(Float3x4 left, Float3x4 right);
        [Hlsl("/"), Glsl("/"), Msl("float4x3($1[0] / $2, $1[1] / $2, $1[2] / $2, $1[3] / $2)")] public static extern Float3x4 operator /(Float3x4 left, float right);
        [Hlsl("/"), Glsl("/"), Msl("float4x3($1 / $2[0], $1 / $2[1], $1 / $2[2], $1 / $2[3])")] public static extern Float3x4 operator /(float left, Float3x4 right);
        [Hlsl("-"), Glsl("-"), Msl("float4x3(-$1[0], -$1[1], -$1[2], -$1[3])")] public static extern Float3x4 operator -(Float3x4 value);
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
    /// 4 rows of 2 numbers.
    ///  - In HLSL it is the type float4x2.
    ///  - In GLSL it is the type mat4x2, whose 4 columns are these rows: GLSL counts a matrix by
    ///    columns, and written that way a row, a cell and a list of all numbers are in GLSL what
    ///    they are here (m[1], the second row, is m[1] there).
    ///  - In MSL it is the type float2x4: the same matrix, which MSL names by its 2 columns of 4
    ///    numbers. A matrix of MSL is its columns (m[1] is the second column there), so a row, and
    ///    a list of all numbers row by row, are written out for MSL.
    /// </summary>
    [Hlsl("float4x2"), Glsl("mat4x2"), Msl("float2x4"), GlslVersion(120, 300)]
    public struct Float4x2
    {
        [Hlsl("_11"), Glsl("[0][0]"), Msl("[0][0]")] public float M11;
        [Hlsl("_12"), Glsl("[0][1]"), Msl("[1][0]")] public float M12;
        [Hlsl("_21"), Glsl("[1][0]"), Msl("[0][1]")] public float M21;
        [Hlsl("_22"), Glsl("[1][1]"), Msl("[1][1]")] public float M22;
        [Hlsl("_31"), Glsl("[2][0]"), Msl("[0][2]")] public float M31;
        [Hlsl("_32"), Glsl("[2][1]"), Msl("[1][2]")] public float M32;
        [Hlsl("_41"), Glsl("[3][0]"), Msl("[0][3]")] public float M41;
        [Hlsl("_42"), Glsl("[3][1]"), Msl("[1][3]")] public float M42;

#if CS2X_SHADER
        [Hlsl("float4x2"), Glsl("mat4x2"), Msl("float2x4(float4($1, $3, $5, $7), float4($2, $4, $6, $8))")] public extern Float4x2(float m11, float m12, float m21, float m22, float m31, float m32, float m41, float m42);
        /// <summary>The matrix with these rows.</summary>
        [Hlsl("float4x2"), Glsl("mat4x2"), Msl("transpose(float4x2($1, $2, $3, $4))")] public extern Float4x2(Float2 row1, Float2 row2, Float2 row3, Float2 row4);
        /// <summary>Every number of the matrix is the value.</summary>
        [Hlsl("(float4x2)"), Glsl("mat4x2(vec2($1), vec2($1), vec2($1), vec2($1))"), Msl("float2x4(float4($1), float4($1))")] public extern Float4x2(float value);

        /// <summary>The first 4 rows and 2 columns of the matrix.</summary>
        [Hlsl("(float4x2)"), Glsl("mat4x2"), Msl("float2x4($1[0], $1[1])"), GlslVersion(120, 100)] public static extern explicit operator Float4x2(Float4x3 value);
        /// <summary>The first 4 rows and 2 columns of the matrix.</summary>
        [Hlsl("(float4x2)"), Glsl("mat4x2"), Msl("float2x4($1[0], $1[1])"), GlslVersion(120, 100)] public static extern explicit operator Float4x2(Float4x4 value);
        /// <summary>A row of the matrix.</summary>
        [Hlsl("[]"), Glsl("[]"), Msl("row")] public extern Float2 this[int row] { get; set; }

        [Native("+")] public static extern Float4x2 operator +(Float4x2 left, Float4x2 right);
        [Hlsl("+"), Glsl("+"), Msl("float2x4($1[0] + $2, $1[1] + $2)")] public static extern Float4x2 operator +(Float4x2 left, float right);
        [Hlsl("+"), Glsl("+"), Msl("float2x4($1 + $2[0], $1 + $2[1])")] public static extern Float4x2 operator +(float left, Float4x2 right);
        [Native("-")] public static extern Float4x2 operator -(Float4x2 left, Float4x2 right);
        [Hlsl("-"), Glsl("-"), Msl("float2x4($1[0] - $2, $1[1] - $2)")] public static extern Float4x2 operator -(Float4x2 left, float right);
        [Hlsl("-"), Glsl("-"), Msl("float2x4($1 - $2[0], $1 - $2[1])")] public static extern Float4x2 operator -(float left, Float4x2 right);
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        [Hlsl("*"), Glsl("matrixCompMult"), Msl("float2x4($1[0] * $2[0], $1[1] * $2[1])")] public static extern Float4x2 operator *(Float4x2 left, Float4x2 right);
        [Native("*")] public static extern Float4x2 operator *(Float4x2 left, float right);
        [Native("*")] public static extern Float4x2 operator *(float left, Float4x2 right);
        [Hlsl("/"), Glsl("/"), Msl("float2x4($1[0] / $2[0], $1[1] / $2[1])")] public static extern Float4x2 operator /(Float4x2 left, Float4x2 right);
        [Hlsl("/"), Glsl("/"), Msl("float2x4($1[0] / $2, $1[1] / $2)")] public static extern Float4x2 operator /(Float4x2 left, float right);
        [Hlsl("/"), Glsl("/"), Msl("float2x4($1 / $2[0], $1 / $2[1])")] public static extern Float4x2 operator /(float left, Float4x2 right);
        [Hlsl("-"), Glsl("-"), Msl("float2x4(-$1[0], -$1[1])")] public static extern Float4x2 operator -(Float4x2 value);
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
    /// 4 rows of 3 numbers.
    ///  - In HLSL it is the type float4x3.
    ///  - In GLSL it is the type mat4x3, whose 4 columns are these rows: GLSL counts a matrix by
    ///    columns, and written that way a row, a cell and a list of all numbers are in GLSL what
    ///    they are here (m[1], the second row, is m[1] there).
    ///  - In MSL it is the type float3x4: the same matrix, which MSL names by its 3 columns of 4
    ///    numbers. A matrix of MSL is its columns (m[1] is the second column there), so a row, and
    ///    a list of all numbers row by row, are written out for MSL.
    /// </summary>
    [Hlsl("float4x3"), Glsl("mat4x3"), Msl("float3x4"), GlslVersion(120, 300)]
    public struct Float4x3
    {
        [Hlsl("_11"), Glsl("[0][0]"), Msl("[0][0]")] public float M11;
        [Hlsl("_12"), Glsl("[0][1]"), Msl("[1][0]")] public float M12;
        [Hlsl("_13"), Glsl("[0][2]"), Msl("[2][0]")] public float M13;
        [Hlsl("_21"), Glsl("[1][0]"), Msl("[0][1]")] public float M21;
        [Hlsl("_22"), Glsl("[1][1]"), Msl("[1][1]")] public float M22;
        [Hlsl("_23"), Glsl("[1][2]"), Msl("[2][1]")] public float M23;
        [Hlsl("_31"), Glsl("[2][0]"), Msl("[0][2]")] public float M31;
        [Hlsl("_32"), Glsl("[2][1]"), Msl("[1][2]")] public float M32;
        [Hlsl("_33"), Glsl("[2][2]"), Msl("[2][2]")] public float M33;
        [Hlsl("_41"), Glsl("[3][0]"), Msl("[0][3]")] public float M41;
        [Hlsl("_42"), Glsl("[3][1]"), Msl("[1][3]")] public float M42;
        [Hlsl("_43"), Glsl("[3][2]"), Msl("[2][3]")] public float M43;

#if CS2X_SHADER
        [Hlsl("float4x3"), Glsl("mat4x3"), Msl("float3x4(float4($1, $4, $7, $10), float4($2, $5, $8, $11), float4($3, $6, $9, $12))")] public extern Float4x3(float m11, float m12, float m13, float m21, float m22, float m23, float m31, float m32, float m33, float m41, float m42, float m43);
        /// <summary>The matrix with these rows.</summary>
        [Hlsl("float4x3"), Glsl("mat4x3"), Msl("transpose(float4x3($1, $2, $3, $4))")] public extern Float4x3(Float3 row1, Float3 row2, Float3 row3, Float3 row4);
        /// <summary>Every number of the matrix is the value.</summary>
        [Hlsl("(float4x3)"), Glsl("mat4x3(vec3($1), vec3($1), vec3($1), vec3($1))"), Msl("float3x4(float4($1), float4($1), float4($1))")] public extern Float4x3(float value);

        /// <summary>The first 4 rows and 3 columns of the matrix.</summary>
        [Hlsl("(float4x3)"), Glsl("mat4x3"), Msl("float3x4($1[0], $1[1], $1[2])"), GlslVersion(120, 100)] public static extern explicit operator Float4x3(Float4x4 value);
        /// <summary>A row of the matrix.</summary>
        [Hlsl("[]"), Glsl("[]"), Msl("row")] public extern Float3 this[int row] { get; set; }

        [Native("+")] public static extern Float4x3 operator +(Float4x3 left, Float4x3 right);
        [Hlsl("+"), Glsl("+"), Msl("float3x4($1[0] + $2, $1[1] + $2, $1[2] + $2)")] public static extern Float4x3 operator +(Float4x3 left, float right);
        [Hlsl("+"), Glsl("+"), Msl("float3x4($1 + $2[0], $1 + $2[1], $1 + $2[2])")] public static extern Float4x3 operator +(float left, Float4x3 right);
        [Native("-")] public static extern Float4x3 operator -(Float4x3 left, Float4x3 right);
        [Hlsl("-"), Glsl("-"), Msl("float3x4($1[0] - $2, $1[1] - $2, $1[2] - $2)")] public static extern Float4x3 operator -(Float4x3 left, float right);
        [Hlsl("-"), Glsl("-"), Msl("float3x4($1 - $2[0], $1 - $2[1], $1 - $2[2])")] public static extern Float4x3 operator -(float left, Float4x3 right);
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        [Hlsl("*"), Glsl("matrixCompMult"), Msl("float3x4($1[0] * $2[0], $1[1] * $2[1], $1[2] * $2[2])")] public static extern Float4x3 operator *(Float4x3 left, Float4x3 right);
        [Native("*")] public static extern Float4x3 operator *(Float4x3 left, float right);
        [Native("*")] public static extern Float4x3 operator *(float left, Float4x3 right);
        [Hlsl("/"), Glsl("/"), Msl("float3x4($1[0] / $2[0], $1[1] / $2[1], $1[2] / $2[2])")] public static extern Float4x3 operator /(Float4x3 left, Float4x3 right);
        [Hlsl("/"), Glsl("/"), Msl("float3x4($1[0] / $2, $1[1] / $2, $1[2] / $2)")] public static extern Float4x3 operator /(Float4x3 left, float right);
        [Hlsl("/"), Glsl("/"), Msl("float3x4($1 / $2[0], $1 / $2[1], $1 / $2[2])")] public static extern Float4x3 operator /(float left, Float4x3 right);
        [Hlsl("-"), Glsl("-"), Msl("float3x4(-$1[0], -$1[1], -$1[2])")] public static extern Float4x3 operator -(Float4x3 value);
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
    /// 4 rows of 4 numbers.
    ///  - In HLSL it is the type float4x4.
    ///  - In GLSL it is the type mat4, whose 4 columns are these rows: GLSL counts a matrix by
    ///    columns, and written that way a row, a cell and a list of all numbers are in GLSL what
    ///    they are here (m[1], the second row, is m[1] there).
    ///  - In MSL it is the type float4x4: the same matrix, which MSL names by its 4 columns of 4
    ///    numbers. A matrix of MSL is its columns (m[1] is the second column there), so a row, and
    ///    a list of all numbers row by row, are written out for MSL.
    /// </summary>
    [Hlsl("float4x4"), Glsl("mat4"), Msl("float4x4")]
    public struct Float4x4
    {
        [Hlsl("_11"), Glsl("[0][0]"), Msl("[0][0]")] public float M11;
        [Hlsl("_12"), Glsl("[0][1]"), Msl("[1][0]")] public float M12;
        [Hlsl("_13"), Glsl("[0][2]"), Msl("[2][0]")] public float M13;
        [Hlsl("_14"), Glsl("[0][3]"), Msl("[3][0]")] public float M14;
        [Hlsl("_21"), Glsl("[1][0]"), Msl("[0][1]")] public float M21;
        [Hlsl("_22"), Glsl("[1][1]"), Msl("[1][1]")] public float M22;
        [Hlsl("_23"), Glsl("[1][2]"), Msl("[2][1]")] public float M23;
        [Hlsl("_24"), Glsl("[1][3]"), Msl("[3][1]")] public float M24;
        [Hlsl("_31"), Glsl("[2][0]"), Msl("[0][2]")] public float M31;
        [Hlsl("_32"), Glsl("[2][1]"), Msl("[1][2]")] public float M32;
        [Hlsl("_33"), Glsl("[2][2]"), Msl("[2][2]")] public float M33;
        [Hlsl("_34"), Glsl("[2][3]"), Msl("[3][2]")] public float M34;
        [Hlsl("_41"), Glsl("[3][0]"), Msl("[0][3]")] public float M41;
        [Hlsl("_42"), Glsl("[3][1]"), Msl("[1][3]")] public float M42;
        [Hlsl("_43"), Glsl("[3][2]"), Msl("[2][3]")] public float M43;
        [Hlsl("_44"), Glsl("[3][3]"), Msl("[3][3]")] public float M44;

#if CS2X_SHADER
        [Hlsl("float4x4"), Glsl("mat4"), Msl("float4x4(float4($1, $5, $9, $13), float4($2, $6, $10, $14), float4($3, $7, $11, $15), float4($4, $8, $12, $16))")] public extern Float4x4(float m11, float m12, float m13, float m14, float m21, float m22, float m23, float m24, float m31, float m32, float m33, float m34, float m41, float m42, float m43, float m44);
        /// <summary>The matrix with these rows.</summary>
        [Hlsl("float4x4"), Glsl("mat4"), Msl("transpose(float4x4($1, $2, $3, $4))")] public extern Float4x4(Float4 row1, Float4 row2, Float4 row3, Float4 row4);
        /// <summary>Every number of the matrix is the value.</summary>
        [Hlsl("(float4x4)"), Glsl("mat4(vec4($1), vec4($1), vec4($1), vec4($1))"), Msl("float4x4(float4($1), float4($1), float4($1), float4($1))")] public extern Float4x4(float value);

        /// <summary>A row of the matrix.</summary>
        [Hlsl("[]"), Glsl("[]"), Msl("row")] public extern Float4 this[int row] { get; set; }

        [Native("+")] public static extern Float4x4 operator +(Float4x4 left, Float4x4 right);
        [Hlsl("+"), Glsl("+"), Msl("float4x4($1[0] + $2, $1[1] + $2, $1[2] + $2, $1[3] + $2)")] public static extern Float4x4 operator +(Float4x4 left, float right);
        [Hlsl("+"), Glsl("+"), Msl("float4x4($1 + $2[0], $1 + $2[1], $1 + $2[2], $1 + $2[3])")] public static extern Float4x4 operator +(float left, Float4x4 right);
        [Native("-")] public static extern Float4x4 operator -(Float4x4 left, Float4x4 right);
        [Hlsl("-"), Glsl("-"), Msl("float4x4($1[0] - $2, $1[1] - $2, $1[2] - $2, $1[3] - $2)")] public static extern Float4x4 operator -(Float4x4 left, float right);
        [Hlsl("-"), Glsl("-"), Msl("float4x4($1 - $2[0], $1 - $2[1], $1 - $2[2], $1 - $2[3])")] public static extern Float4x4 operator -(float left, Float4x4 right);
        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>
        [Hlsl("*"), Glsl("matrixCompMult"), Msl("float4x4($1[0] * $2[0], $1[1] * $2[1], $1[2] * $2[2], $1[3] * $2[3])")] public static extern Float4x4 operator *(Float4x4 left, Float4x4 right);
        [Native("*")] public static extern Float4x4 operator *(Float4x4 left, float right);
        [Native("*")] public static extern Float4x4 operator *(float left, Float4x4 right);
        [Hlsl("/"), Glsl("/"), Msl("float4x4($1[0] / $2[0], $1[1] / $2[1], $1[2] / $2[2], $1[3] / $2[3])")] public static extern Float4x4 operator /(Float4x4 left, Float4x4 right);
        [Hlsl("/"), Glsl("/"), Msl("float4x4($1[0] / $2, $1[1] / $2, $1[2] / $2, $1[3] / $2)")] public static extern Float4x4 operator /(Float4x4 left, float right);
        [Hlsl("/"), Glsl("/"), Msl("float4x4($1 / $2[0], $1 / $2[1], $1 / $2[2], $1 / $2[3])")] public static extern Float4x4 operator /(float left, Float4x4 right);
        [Hlsl("-"), Glsl("-"), Msl("float4x4(-$1[0], -$1[1], -$1[2], -$1[3])")] public static extern Float4x4 operator -(Float4x4 value);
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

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
    /// <summary>2 values of the type float: in HLSL and in MSL the type float2, in GLSL vec2.</summary>
    [Hlsl("float2"), Glsl("vec2"), Msl("float2")]
    public struct Float2
    {
        [Native("x")] public float X;
        [Native("y")] public float Y;

#if CS2X_SHADER
        [Hlsl("float2"), Glsl("vec2"), Msl("float2")] public extern Float2(float x, float y);
        /// <summary>Every component is the value.</summary>
        [Hlsl("(float2)"), Glsl("vec2"), Msl("float2")] public extern Float2(float value);

        [Hlsl("(float2)"), Glsl("vec2"), Msl("float2")] public static extern explicit operator Float2(Int2 value);
        [Hlsl("(float2)"), Glsl("vec2"), Msl("float2"), ShaderModel(4, 0)] public static extern explicit operator Float2(UInt2 value);
        [Hlsl("(float2)"), Glsl("vec2"), Msl("select(float2(0.0f), float2(1.0f), $1)")] public static extern explicit operator Float2(Bool2 value);

        [Native("[]")] public extern float this[int index] { get; set; }

        [Native("+")] public static extern Float2 operator +(Float2 left, Float2 right);
        [Native("+")] public static extern Float2 operator +(Float2 left, float right);
        [Native("+")] public static extern Float2 operator +(float left, Float2 right);
        [Native("-")] public static extern Float2 operator -(Float2 left, Float2 right);
        [Native("-")] public static extern Float2 operator -(Float2 left, float right);
        [Native("-")] public static extern Float2 operator -(float left, Float2 right);
        [Native("*")] public static extern Float2 operator *(Float2 left, Float2 right);
        [Native("*")] public static extern Float2 operator *(Float2 left, float right);
        [Native("*")] public static extern Float2 operator *(float left, Float2 right);
        [Native("/")] public static extern Float2 operator /(Float2 left, Float2 right);
        [Native("/")] public static extern Float2 operator /(Float2 left, float right);
        [Native("/")] public static extern Float2 operator /(float left, Float2 right);
        [Hlsl("%"), Glsl("($1 - $2 * trunc($1 / $2))"), Msl("fmod"), GlslBefore(130, 300, "($1 - $2 * (sign($1 / $2) * floor(abs($1 / $2))))")] public static extern Float2 operator %(Float2 left, Float2 right);
        [Hlsl("%"), Glsl("($1 - $2 * trunc($1 / $2))"), Msl("fmod($1, float2($2))"), GlslBefore(130, 300, "($1 - $2 * (sign($1 / $2) * floor(abs($1 / $2))))")] public static extern Float2 operator %(Float2 left, float right);
        [Hlsl("%"), Glsl("($1 - $2 * trunc($1 / $2))"), Msl("fmod(float2($1), $2)"), GlslBefore(130, 300, "($1 - $2 * (sign($1 / $2) * floor(abs($1 / $2))))")] public static extern Float2 operator %(float left, Float2 right);
        [Native("-")] public static extern Float2 operator -(Float2 value);
        [Hlsl("<"), Glsl("lessThan"), Msl("<")] public static extern Bool2 operator <(Float2 left, Float2 right);
        [Hlsl("<"), Glsl("lessThan($1, vec2($2))"), Msl("($1 < float2($2))")] public static extern Bool2 operator <(Float2 left, float right);
        [Hlsl("<"), Glsl("lessThan(vec2($1), $2)"), Msl("(float2($1) < $2)")] public static extern Bool2 operator <(float left, Float2 right);
        [Hlsl(">"), Glsl("greaterThan"), Msl(">")] public static extern Bool2 operator >(Float2 left, Float2 right);
        [Hlsl(">"), Glsl("greaterThan($1, vec2($2))"), Msl("($1 > float2($2))")] public static extern Bool2 operator >(Float2 left, float right);
        [Hlsl(">"), Glsl("greaterThan(vec2($1), $2)"), Msl("(float2($1) > $2)")] public static extern Bool2 operator >(float left, Float2 right);
        [Hlsl("<="), Glsl("lessThanEqual"), Msl("<=")] public static extern Bool2 operator <=(Float2 left, Float2 right);
        [Hlsl("<="), Glsl("lessThanEqual($1, vec2($2))"), Msl("($1 <= float2($2))")] public static extern Bool2 operator <=(Float2 left, float right);
        [Hlsl("<="), Glsl("lessThanEqual(vec2($1), $2)"), Msl("(float2($1) <= $2)")] public static extern Bool2 operator <=(float left, Float2 right);
        [Hlsl(">="), Glsl("greaterThanEqual"), Msl(">=")] public static extern Bool2 operator >=(Float2 left, Float2 right);
        [Hlsl(">="), Glsl("greaterThanEqual($1, vec2($2))"), Msl("($1 >= float2($2))")] public static extern Bool2 operator >=(Float2 left, float right);
        [Hlsl(">="), Glsl("greaterThanEqual(vec2($1), $2)"), Msl("(float2($1) >= $2)")] public static extern Bool2 operator >=(float left, Float2 right);
        [Hlsl("=="), Glsl("equal"), Msl("==")] public static extern Bool2 operator ==(Float2 left, Float2 right);
        [Hlsl("=="), Glsl("equal($1, vec2($2))"), Msl("($1 == float2($2))")] public static extern Bool2 operator ==(Float2 left, float right);
        [Hlsl("=="), Glsl("equal(vec2($1), $2)"), Msl("(float2($1) == $2)")] public static extern Bool2 operator ==(float left, Float2 right);
        [Hlsl("!="), Glsl("notEqual"), Msl("!=")] public static extern Bool2 operator !=(Float2 left, Float2 right);
        [Hlsl("!="), Glsl("notEqual($1, vec2($2))"), Msl("($1 != float2($2))")] public static extern Bool2 operator !=(Float2 left, float right);
        [Hlsl("!="), Glsl("notEqual(vec2($1), $2)"), Msl("(float2($1) != $2)")] public static extern Bool2 operator !=(float left, Float2 right);

        [Native("xx")] public extern Float2 XX { get; }
        [Native("xy")] public extern Float2 XY { get; set; }
        [Native("yx")] public extern Float2 YX { get; set; }
        [Native("yy")] public extern Float2 YY { get; }
        [Native("xxx")] public extern Float3 XXX { get; }
        [Native("xxy")] public extern Float3 XXY { get; }
        [Native("xyx")] public extern Float3 XYX { get; }
        [Native("xyy")] public extern Float3 XYY { get; }
        [Native("yxx")] public extern Float3 YXX { get; }
        [Native("yxy")] public extern Float3 YXY { get; }
        [Native("yyx")] public extern Float3 YYX { get; }
        [Native("yyy")] public extern Float3 YYY { get; }
        [Native("xxxx")] public extern Float4 XXXX { get; }
        [Native("xxxy")] public extern Float4 XXXY { get; }
        [Native("xxyx")] public extern Float4 XXYX { get; }
        [Native("xxyy")] public extern Float4 XXYY { get; }
        [Native("xyxx")] public extern Float4 XYXX { get; }
        [Native("xyxy")] public extern Float4 XYXY { get; }
        [Native("xyyx")] public extern Float4 XYYX { get; }
        [Native("xyyy")] public extern Float4 XYYY { get; }
        [Native("yxxx")] public extern Float4 YXXX { get; }
        [Native("yxxy")] public extern Float4 YXXY { get; }
        [Native("yxyx")] public extern Float4 YXYX { get; }
        [Native("yxyy")] public extern Float4 YXYY { get; }
        [Native("yyxx")] public extern Float4 YYXX { get; }
        [Native("yyxy")] public extern Float4 YYXY { get; }
        [Native("yyyx")] public extern Float4 YYYX { get; }
        [Native("yyyy")] public extern Float4 YYYY { get; }
#else
        public Float2(float x, float y) { X = x; Y = y; }
        /// <summary>Every component is the value.</summary>
        public Float2(float value) { X = value; Y = value; }

        public static explicit operator Float2(Int2 value) { return new Float2((float)value.X, (float)value.Y); }
        public static explicit operator Float2(UInt2 value) { return new Float2((float)value.X, (float)value.Y); }
        public static explicit operator Float2(Bool2 value) { return new Float2(value.X ? 1f : 0f, value.Y ? 1f : 0f); }

        public float this[int index]
        {
            get { switch (index) { case 0: return X; case 1: return Y; default: throw new IndexOutOfRangeException(); } }
            set { switch (index) { case 0: X = value; break; case 1: Y = value; break; default: throw new IndexOutOfRangeException(); } }
        }

        public static Float2 operator +(Float2 left, Float2 right) { return new Float2(left.X + right.X, left.Y + right.Y); }
        public static Float2 operator +(Float2 left, float right) { return new Float2(left.X + right, left.Y + right); }
        public static Float2 operator +(float left, Float2 right) { return new Float2(left + right.X, left + right.Y); }
        public static Float2 operator -(Float2 left, Float2 right) { return new Float2(left.X - right.X, left.Y - right.Y); }
        public static Float2 operator -(Float2 left, float right) { return new Float2(left.X - right, left.Y - right); }
        public static Float2 operator -(float left, Float2 right) { return new Float2(left - right.X, left - right.Y); }
        public static Float2 operator *(Float2 left, Float2 right) { return new Float2(left.X * right.X, left.Y * right.Y); }
        public static Float2 operator *(Float2 left, float right) { return new Float2(left.X * right, left.Y * right); }
        public static Float2 operator *(float left, Float2 right) { return new Float2(left * right.X, left * right.Y); }
        public static Float2 operator /(Float2 left, Float2 right) { return new Float2(left.X / right.X, left.Y / right.Y); }
        public static Float2 operator /(Float2 left, float right) { return new Float2(left.X / right, left.Y / right); }
        public static Float2 operator /(float left, Float2 right) { return new Float2(left / right.X, left / right.Y); }
        public static Float2 operator %(Float2 left, Float2 right) { return new Float2(left.X % right.X, left.Y % right.Y); }
        public static Float2 operator %(Float2 left, float right) { return new Float2(left.X % right, left.Y % right); }
        public static Float2 operator %(float left, Float2 right) { return new Float2(left % right.X, left % right.Y); }
        public static Float2 operator -(Float2 value) { return new Float2(-value.X, -value.Y); }
        public static Bool2 operator <(Float2 left, Float2 right) { return new Bool2(left.X < right.X, left.Y < right.Y); }
        public static Bool2 operator <(Float2 left, float right) { return new Bool2(left.X < right, left.Y < right); }
        public static Bool2 operator <(float left, Float2 right) { return new Bool2(left < right.X, left < right.Y); }
        public static Bool2 operator >(Float2 left, Float2 right) { return new Bool2(left.X > right.X, left.Y > right.Y); }
        public static Bool2 operator >(Float2 left, float right) { return new Bool2(left.X > right, left.Y > right); }
        public static Bool2 operator >(float left, Float2 right) { return new Bool2(left > right.X, left > right.Y); }
        public static Bool2 operator <=(Float2 left, Float2 right) { return new Bool2(left.X <= right.X, left.Y <= right.Y); }
        public static Bool2 operator <=(Float2 left, float right) { return new Bool2(left.X <= right, left.Y <= right); }
        public static Bool2 operator <=(float left, Float2 right) { return new Bool2(left <= right.X, left <= right.Y); }
        public static Bool2 operator >=(Float2 left, Float2 right) { return new Bool2(left.X >= right.X, left.Y >= right.Y); }
        public static Bool2 operator >=(Float2 left, float right) { return new Bool2(left.X >= right, left.Y >= right); }
        public static Bool2 operator >=(float left, Float2 right) { return new Bool2(left >= right.X, left >= right.Y); }
        public static Bool2 operator ==(Float2 left, Float2 right) { return new Bool2(left.X == right.X, left.Y == right.Y); }
        public static Bool2 operator ==(Float2 left, float right) { return new Bool2(left.X == right, left.Y == right); }
        public static Bool2 operator ==(float left, Float2 right) { return new Bool2(left == right.X, left == right.Y); }
        public static Bool2 operator !=(Float2 left, Float2 right) { return new Bool2(left.X != right.X, left.Y != right.Y); }
        public static Bool2 operator !=(Float2 left, float right) { return new Bool2(left.X != right, left.Y != right); }
        public static Bool2 operator !=(float left, Float2 right) { return new Bool2(left != right.X, left != right.Y); }

        public Float2 XX { get { return new Float2(X, X); } }
        public Float2 XY { get { return new Float2(X, Y); } set { X = value.X; Y = value.Y; } }
        public Float2 YX { get { return new Float2(Y, X); } set { Y = value.X; X = value.Y; } }
        public Float2 YY { get { return new Float2(Y, Y); } }
        public Float3 XXX { get { return new Float3(X, X, X); } }
        public Float3 XXY { get { return new Float3(X, X, Y); } }
        public Float3 XYX { get { return new Float3(X, Y, X); } }
        public Float3 XYY { get { return new Float3(X, Y, Y); } }
        public Float3 YXX { get { return new Float3(Y, X, X); } }
        public Float3 YXY { get { return new Float3(Y, X, Y); } }
        public Float3 YYX { get { return new Float3(Y, Y, X); } }
        public Float3 YYY { get { return new Float3(Y, Y, Y); } }
        public Float4 XXXX { get { return new Float4(X, X, X, X); } }
        public Float4 XXXY { get { return new Float4(X, X, X, Y); } }
        public Float4 XXYX { get { return new Float4(X, X, Y, X); } }
        public Float4 XXYY { get { return new Float4(X, X, Y, Y); } }
        public Float4 XYXX { get { return new Float4(X, Y, X, X); } }
        public Float4 XYXY { get { return new Float4(X, Y, X, Y); } }
        public Float4 XYYX { get { return new Float4(X, Y, Y, X); } }
        public Float4 XYYY { get { return new Float4(X, Y, Y, Y); } }
        public Float4 YXXX { get { return new Float4(Y, X, X, X); } }
        public Float4 YXXY { get { return new Float4(Y, X, X, Y); } }
        public Float4 YXYX { get { return new Float4(Y, X, Y, X); } }
        public Float4 YXYY { get { return new Float4(Y, X, Y, Y); } }
        public Float4 YYXX { get { return new Float4(Y, Y, X, X); } }
        public Float4 YYXY { get { return new Float4(Y, Y, X, Y); } }
        public Float4 YYYX { get { return new Float4(Y, Y, Y, X); } }
        public Float4 YYYY { get { return new Float4(Y, Y, Y, Y); } }
#endif
    }

    /// <summary>3 values of the type float: in HLSL and in MSL the type float3, in GLSL vec3.</summary>
    [Hlsl("float3"), Glsl("vec3"), Msl("float3")]
    public struct Float3
    {
        [Native("x")] public float X;
        [Native("y")] public float Y;
        [Native("z")] public float Z;

#if CS2X_SHADER
        [Hlsl("float3"), Glsl("vec3"), Msl("float3")] public extern Float3(float x, float y, float z);
        /// <summary>Every component is the value.</summary>
        [Hlsl("(float3)"), Glsl("vec3"), Msl("float3")] public extern Float3(float value);
        [Hlsl("float3"), Glsl("vec3"), Msl("float3")] public extern Float3(Float2 xy, float z);
        [Hlsl("float3"), Glsl("vec3"), Msl("float3")] public extern Float3(float x, Float2 yz);

        [Hlsl("(float3)"), Glsl("vec3"), Msl("float3")] public static extern explicit operator Float3(Int3 value);
        [Hlsl("(float3)"), Glsl("vec3"), Msl("float3"), ShaderModel(4, 0)] public static extern explicit operator Float3(UInt3 value);
        [Hlsl("(float3)"), Glsl("vec3"), Msl("select(float3(0.0f), float3(1.0f), $1)")] public static extern explicit operator Float3(Bool3 value);

        [Native("[]")] public extern float this[int index] { get; set; }

        [Native("+")] public static extern Float3 operator +(Float3 left, Float3 right);
        [Native("+")] public static extern Float3 operator +(Float3 left, float right);
        [Native("+")] public static extern Float3 operator +(float left, Float3 right);
        [Native("-")] public static extern Float3 operator -(Float3 left, Float3 right);
        [Native("-")] public static extern Float3 operator -(Float3 left, float right);
        [Native("-")] public static extern Float3 operator -(float left, Float3 right);
        [Native("*")] public static extern Float3 operator *(Float3 left, Float3 right);
        [Native("*")] public static extern Float3 operator *(Float3 left, float right);
        [Native("*")] public static extern Float3 operator *(float left, Float3 right);
        [Native("/")] public static extern Float3 operator /(Float3 left, Float3 right);
        [Native("/")] public static extern Float3 operator /(Float3 left, float right);
        [Native("/")] public static extern Float3 operator /(float left, Float3 right);
        [Hlsl("%"), Glsl("($1 - $2 * trunc($1 / $2))"), Msl("fmod"), GlslBefore(130, 300, "($1 - $2 * (sign($1 / $2) * floor(abs($1 / $2))))")] public static extern Float3 operator %(Float3 left, Float3 right);
        [Hlsl("%"), Glsl("($1 - $2 * trunc($1 / $2))"), Msl("fmod($1, float3($2))"), GlslBefore(130, 300, "($1 - $2 * (sign($1 / $2) * floor(abs($1 / $2))))")] public static extern Float3 operator %(Float3 left, float right);
        [Hlsl("%"), Glsl("($1 - $2 * trunc($1 / $2))"), Msl("fmod(float3($1), $2)"), GlslBefore(130, 300, "($1 - $2 * (sign($1 / $2) * floor(abs($1 / $2))))")] public static extern Float3 operator %(float left, Float3 right);
        [Native("-")] public static extern Float3 operator -(Float3 value);
        [Hlsl("<"), Glsl("lessThan"), Msl("<")] public static extern Bool3 operator <(Float3 left, Float3 right);
        [Hlsl("<"), Glsl("lessThan($1, vec3($2))"), Msl("($1 < float3($2))")] public static extern Bool3 operator <(Float3 left, float right);
        [Hlsl("<"), Glsl("lessThan(vec3($1), $2)"), Msl("(float3($1) < $2)")] public static extern Bool3 operator <(float left, Float3 right);
        [Hlsl(">"), Glsl("greaterThan"), Msl(">")] public static extern Bool3 operator >(Float3 left, Float3 right);
        [Hlsl(">"), Glsl("greaterThan($1, vec3($2))"), Msl("($1 > float3($2))")] public static extern Bool3 operator >(Float3 left, float right);
        [Hlsl(">"), Glsl("greaterThan(vec3($1), $2)"), Msl("(float3($1) > $2)")] public static extern Bool3 operator >(float left, Float3 right);
        [Hlsl("<="), Glsl("lessThanEqual"), Msl("<=")] public static extern Bool3 operator <=(Float3 left, Float3 right);
        [Hlsl("<="), Glsl("lessThanEqual($1, vec3($2))"), Msl("($1 <= float3($2))")] public static extern Bool3 operator <=(Float3 left, float right);
        [Hlsl("<="), Glsl("lessThanEqual(vec3($1), $2)"), Msl("(float3($1) <= $2)")] public static extern Bool3 operator <=(float left, Float3 right);
        [Hlsl(">="), Glsl("greaterThanEqual"), Msl(">=")] public static extern Bool3 operator >=(Float3 left, Float3 right);
        [Hlsl(">="), Glsl("greaterThanEqual($1, vec3($2))"), Msl("($1 >= float3($2))")] public static extern Bool3 operator >=(Float3 left, float right);
        [Hlsl(">="), Glsl("greaterThanEqual(vec3($1), $2)"), Msl("(float3($1) >= $2)")] public static extern Bool3 operator >=(float left, Float3 right);
        [Hlsl("=="), Glsl("equal"), Msl("==")] public static extern Bool3 operator ==(Float3 left, Float3 right);
        [Hlsl("=="), Glsl("equal($1, vec3($2))"), Msl("($1 == float3($2))")] public static extern Bool3 operator ==(Float3 left, float right);
        [Hlsl("=="), Glsl("equal(vec3($1), $2)"), Msl("(float3($1) == $2)")] public static extern Bool3 operator ==(float left, Float3 right);
        [Hlsl("!="), Glsl("notEqual"), Msl("!=")] public static extern Bool3 operator !=(Float3 left, Float3 right);
        [Hlsl("!="), Glsl("notEqual($1, vec3($2))"), Msl("($1 != float3($2))")] public static extern Bool3 operator !=(Float3 left, float right);
        [Hlsl("!="), Glsl("notEqual(vec3($1), $2)"), Msl("(float3($1) != $2)")] public static extern Bool3 operator !=(float left, Float3 right);

        [Native("xx")] public extern Float2 XX { get; }
        [Native("xy")] public extern Float2 XY { get; set; }
        [Native("xz")] public extern Float2 XZ { get; set; }
        [Native("yx")] public extern Float2 YX { get; set; }
        [Native("yy")] public extern Float2 YY { get; }
        [Native("yz")] public extern Float2 YZ { get; set; }
        [Native("zx")] public extern Float2 ZX { get; set; }
        [Native("zy")] public extern Float2 ZY { get; set; }
        [Native("zz")] public extern Float2 ZZ { get; }
        [Native("xxx")] public extern Float3 XXX { get; }
        [Native("xxy")] public extern Float3 XXY { get; }
        [Native("xxz")] public extern Float3 XXZ { get; }
        [Native("xyx")] public extern Float3 XYX { get; }
        [Native("xyy")] public extern Float3 XYY { get; }
        [Native("xyz")] public extern Float3 XYZ { get; set; }
        [Native("xzx")] public extern Float3 XZX { get; }
        [Native("xzy")] public extern Float3 XZY { get; set; }
        [Native("xzz")] public extern Float3 XZZ { get; }
        [Native("yxx")] public extern Float3 YXX { get; }
        [Native("yxy")] public extern Float3 YXY { get; }
        [Native("yxz")] public extern Float3 YXZ { get; set; }
        [Native("yyx")] public extern Float3 YYX { get; }
        [Native("yyy")] public extern Float3 YYY { get; }
        [Native("yyz")] public extern Float3 YYZ { get; }
        [Native("yzx")] public extern Float3 YZX { get; set; }
        [Native("yzy")] public extern Float3 YZY { get; }
        [Native("yzz")] public extern Float3 YZZ { get; }
        [Native("zxx")] public extern Float3 ZXX { get; }
        [Native("zxy")] public extern Float3 ZXY { get; set; }
        [Native("zxz")] public extern Float3 ZXZ { get; }
        [Native("zyx")] public extern Float3 ZYX { get; set; }
        [Native("zyy")] public extern Float3 ZYY { get; }
        [Native("zyz")] public extern Float3 ZYZ { get; }
        [Native("zzx")] public extern Float3 ZZX { get; }
        [Native("zzy")] public extern Float3 ZZY { get; }
        [Native("zzz")] public extern Float3 ZZZ { get; }
        [Native("xxxx")] public extern Float4 XXXX { get; }
        [Native("xxxy")] public extern Float4 XXXY { get; }
        [Native("xxxz")] public extern Float4 XXXZ { get; }
        [Native("xxyx")] public extern Float4 XXYX { get; }
        [Native("xxyy")] public extern Float4 XXYY { get; }
        [Native("xxyz")] public extern Float4 XXYZ { get; }
        [Native("xxzx")] public extern Float4 XXZX { get; }
        [Native("xxzy")] public extern Float4 XXZY { get; }
        [Native("xxzz")] public extern Float4 XXZZ { get; }
        [Native("xyxx")] public extern Float4 XYXX { get; }
        [Native("xyxy")] public extern Float4 XYXY { get; }
        [Native("xyxz")] public extern Float4 XYXZ { get; }
        [Native("xyyx")] public extern Float4 XYYX { get; }
        [Native("xyyy")] public extern Float4 XYYY { get; }
        [Native("xyyz")] public extern Float4 XYYZ { get; }
        [Native("xyzx")] public extern Float4 XYZX { get; }
        [Native("xyzy")] public extern Float4 XYZY { get; }
        [Native("xyzz")] public extern Float4 XYZZ { get; }
        [Native("xzxx")] public extern Float4 XZXX { get; }
        [Native("xzxy")] public extern Float4 XZXY { get; }
        [Native("xzxz")] public extern Float4 XZXZ { get; }
        [Native("xzyx")] public extern Float4 XZYX { get; }
        [Native("xzyy")] public extern Float4 XZYY { get; }
        [Native("xzyz")] public extern Float4 XZYZ { get; }
        [Native("xzzx")] public extern Float4 XZZX { get; }
        [Native("xzzy")] public extern Float4 XZZY { get; }
        [Native("xzzz")] public extern Float4 XZZZ { get; }
        [Native("yxxx")] public extern Float4 YXXX { get; }
        [Native("yxxy")] public extern Float4 YXXY { get; }
        [Native("yxxz")] public extern Float4 YXXZ { get; }
        [Native("yxyx")] public extern Float4 YXYX { get; }
        [Native("yxyy")] public extern Float4 YXYY { get; }
        [Native("yxyz")] public extern Float4 YXYZ { get; }
        [Native("yxzx")] public extern Float4 YXZX { get; }
        [Native("yxzy")] public extern Float4 YXZY { get; }
        [Native("yxzz")] public extern Float4 YXZZ { get; }
        [Native("yyxx")] public extern Float4 YYXX { get; }
        [Native("yyxy")] public extern Float4 YYXY { get; }
        [Native("yyxz")] public extern Float4 YYXZ { get; }
        [Native("yyyx")] public extern Float4 YYYX { get; }
        [Native("yyyy")] public extern Float4 YYYY { get; }
        [Native("yyyz")] public extern Float4 YYYZ { get; }
        [Native("yyzx")] public extern Float4 YYZX { get; }
        [Native("yyzy")] public extern Float4 YYZY { get; }
        [Native("yyzz")] public extern Float4 YYZZ { get; }
        [Native("yzxx")] public extern Float4 YZXX { get; }
        [Native("yzxy")] public extern Float4 YZXY { get; }
        [Native("yzxz")] public extern Float4 YZXZ { get; }
        [Native("yzyx")] public extern Float4 YZYX { get; }
        [Native("yzyy")] public extern Float4 YZYY { get; }
        [Native("yzyz")] public extern Float4 YZYZ { get; }
        [Native("yzzx")] public extern Float4 YZZX { get; }
        [Native("yzzy")] public extern Float4 YZZY { get; }
        [Native("yzzz")] public extern Float4 YZZZ { get; }
        [Native("zxxx")] public extern Float4 ZXXX { get; }
        [Native("zxxy")] public extern Float4 ZXXY { get; }
        [Native("zxxz")] public extern Float4 ZXXZ { get; }
        [Native("zxyx")] public extern Float4 ZXYX { get; }
        [Native("zxyy")] public extern Float4 ZXYY { get; }
        [Native("zxyz")] public extern Float4 ZXYZ { get; }
        [Native("zxzx")] public extern Float4 ZXZX { get; }
        [Native("zxzy")] public extern Float4 ZXZY { get; }
        [Native("zxzz")] public extern Float4 ZXZZ { get; }
        [Native("zyxx")] public extern Float4 ZYXX { get; }
        [Native("zyxy")] public extern Float4 ZYXY { get; }
        [Native("zyxz")] public extern Float4 ZYXZ { get; }
        [Native("zyyx")] public extern Float4 ZYYX { get; }
        [Native("zyyy")] public extern Float4 ZYYY { get; }
        [Native("zyyz")] public extern Float4 ZYYZ { get; }
        [Native("zyzx")] public extern Float4 ZYZX { get; }
        [Native("zyzy")] public extern Float4 ZYZY { get; }
        [Native("zyzz")] public extern Float4 ZYZZ { get; }
        [Native("zzxx")] public extern Float4 ZZXX { get; }
        [Native("zzxy")] public extern Float4 ZZXY { get; }
        [Native("zzxz")] public extern Float4 ZZXZ { get; }
        [Native("zzyx")] public extern Float4 ZZYX { get; }
        [Native("zzyy")] public extern Float4 ZZYY { get; }
        [Native("zzyz")] public extern Float4 ZZYZ { get; }
        [Native("zzzx")] public extern Float4 ZZZX { get; }
        [Native("zzzy")] public extern Float4 ZZZY { get; }
        [Native("zzzz")] public extern Float4 ZZZZ { get; }
#else
        public Float3(float x, float y, float z) { X = x; Y = y; Z = z; }
        /// <summary>Every component is the value.</summary>
        public Float3(float value) { X = value; Y = value; Z = value; }
        public Float3(Float2 xy, float z) { X = xy.X; Y = xy.Y; Z = z; }
        public Float3(float x, Float2 yz) { X = x; Y = yz.X; Z = yz.Y; }

        public static explicit operator Float3(Int3 value) { return new Float3((float)value.X, (float)value.Y, (float)value.Z); }
        public static explicit operator Float3(UInt3 value) { return new Float3((float)value.X, (float)value.Y, (float)value.Z); }
        public static explicit operator Float3(Bool3 value) { return new Float3(value.X ? 1f : 0f, value.Y ? 1f : 0f, value.Z ? 1f : 0f); }

        public float this[int index]
        {
            get { switch (index) { case 0: return X; case 1: return Y; case 2: return Z; default: throw new IndexOutOfRangeException(); } }
            set { switch (index) { case 0: X = value; break; case 1: Y = value; break; case 2: Z = value; break; default: throw new IndexOutOfRangeException(); } }
        }

        public static Float3 operator +(Float3 left, Float3 right) { return new Float3(left.X + right.X, left.Y + right.Y, left.Z + right.Z); }
        public static Float3 operator +(Float3 left, float right) { return new Float3(left.X + right, left.Y + right, left.Z + right); }
        public static Float3 operator +(float left, Float3 right) { return new Float3(left + right.X, left + right.Y, left + right.Z); }
        public static Float3 operator -(Float3 left, Float3 right) { return new Float3(left.X - right.X, left.Y - right.Y, left.Z - right.Z); }
        public static Float3 operator -(Float3 left, float right) { return new Float3(left.X - right, left.Y - right, left.Z - right); }
        public static Float3 operator -(float left, Float3 right) { return new Float3(left - right.X, left - right.Y, left - right.Z); }
        public static Float3 operator *(Float3 left, Float3 right) { return new Float3(left.X * right.X, left.Y * right.Y, left.Z * right.Z); }
        public static Float3 operator *(Float3 left, float right) { return new Float3(left.X * right, left.Y * right, left.Z * right); }
        public static Float3 operator *(float left, Float3 right) { return new Float3(left * right.X, left * right.Y, left * right.Z); }
        public static Float3 operator /(Float3 left, Float3 right) { return new Float3(left.X / right.X, left.Y / right.Y, left.Z / right.Z); }
        public static Float3 operator /(Float3 left, float right) { return new Float3(left.X / right, left.Y / right, left.Z / right); }
        public static Float3 operator /(float left, Float3 right) { return new Float3(left / right.X, left / right.Y, left / right.Z); }
        public static Float3 operator %(Float3 left, Float3 right) { return new Float3(left.X % right.X, left.Y % right.Y, left.Z % right.Z); }
        public static Float3 operator %(Float3 left, float right) { return new Float3(left.X % right, left.Y % right, left.Z % right); }
        public static Float3 operator %(float left, Float3 right) { return new Float3(left % right.X, left % right.Y, left % right.Z); }
        public static Float3 operator -(Float3 value) { return new Float3(-value.X, -value.Y, -value.Z); }
        public static Bool3 operator <(Float3 left, Float3 right) { return new Bool3(left.X < right.X, left.Y < right.Y, left.Z < right.Z); }
        public static Bool3 operator <(Float3 left, float right) { return new Bool3(left.X < right, left.Y < right, left.Z < right); }
        public static Bool3 operator <(float left, Float3 right) { return new Bool3(left < right.X, left < right.Y, left < right.Z); }
        public static Bool3 operator >(Float3 left, Float3 right) { return new Bool3(left.X > right.X, left.Y > right.Y, left.Z > right.Z); }
        public static Bool3 operator >(Float3 left, float right) { return new Bool3(left.X > right, left.Y > right, left.Z > right); }
        public static Bool3 operator >(float left, Float3 right) { return new Bool3(left > right.X, left > right.Y, left > right.Z); }
        public static Bool3 operator <=(Float3 left, Float3 right) { return new Bool3(left.X <= right.X, left.Y <= right.Y, left.Z <= right.Z); }
        public static Bool3 operator <=(Float3 left, float right) { return new Bool3(left.X <= right, left.Y <= right, left.Z <= right); }
        public static Bool3 operator <=(float left, Float3 right) { return new Bool3(left <= right.X, left <= right.Y, left <= right.Z); }
        public static Bool3 operator >=(Float3 left, Float3 right) { return new Bool3(left.X >= right.X, left.Y >= right.Y, left.Z >= right.Z); }
        public static Bool3 operator >=(Float3 left, float right) { return new Bool3(left.X >= right, left.Y >= right, left.Z >= right); }
        public static Bool3 operator >=(float left, Float3 right) { return new Bool3(left >= right.X, left >= right.Y, left >= right.Z); }
        public static Bool3 operator ==(Float3 left, Float3 right) { return new Bool3(left.X == right.X, left.Y == right.Y, left.Z == right.Z); }
        public static Bool3 operator ==(Float3 left, float right) { return new Bool3(left.X == right, left.Y == right, left.Z == right); }
        public static Bool3 operator ==(float left, Float3 right) { return new Bool3(left == right.X, left == right.Y, left == right.Z); }
        public static Bool3 operator !=(Float3 left, Float3 right) { return new Bool3(left.X != right.X, left.Y != right.Y, left.Z != right.Z); }
        public static Bool3 operator !=(Float3 left, float right) { return new Bool3(left.X != right, left.Y != right, left.Z != right); }
        public static Bool3 operator !=(float left, Float3 right) { return new Bool3(left != right.X, left != right.Y, left != right.Z); }

        public Float2 XX { get { return new Float2(X, X); } }
        public Float2 XY { get { return new Float2(X, Y); } set { X = value.X; Y = value.Y; } }
        public Float2 XZ { get { return new Float2(X, Z); } set { X = value.X; Z = value.Y; } }
        public Float2 YX { get { return new Float2(Y, X); } set { Y = value.X; X = value.Y; } }
        public Float2 YY { get { return new Float2(Y, Y); } }
        public Float2 YZ { get { return new Float2(Y, Z); } set { Y = value.X; Z = value.Y; } }
        public Float2 ZX { get { return new Float2(Z, X); } set { Z = value.X; X = value.Y; } }
        public Float2 ZY { get { return new Float2(Z, Y); } set { Z = value.X; Y = value.Y; } }
        public Float2 ZZ { get { return new Float2(Z, Z); } }
        public Float3 XXX { get { return new Float3(X, X, X); } }
        public Float3 XXY { get { return new Float3(X, X, Y); } }
        public Float3 XXZ { get { return new Float3(X, X, Z); } }
        public Float3 XYX { get { return new Float3(X, Y, X); } }
        public Float3 XYY { get { return new Float3(X, Y, Y); } }
        public Float3 XYZ { get { return new Float3(X, Y, Z); } set { X = value.X; Y = value.Y; Z = value.Z; } }
        public Float3 XZX { get { return new Float3(X, Z, X); } }
        public Float3 XZY { get { return new Float3(X, Z, Y); } set { X = value.X; Z = value.Y; Y = value.Z; } }
        public Float3 XZZ { get { return new Float3(X, Z, Z); } }
        public Float3 YXX { get { return new Float3(Y, X, X); } }
        public Float3 YXY { get { return new Float3(Y, X, Y); } }
        public Float3 YXZ { get { return new Float3(Y, X, Z); } set { Y = value.X; X = value.Y; Z = value.Z; } }
        public Float3 YYX { get { return new Float3(Y, Y, X); } }
        public Float3 YYY { get { return new Float3(Y, Y, Y); } }
        public Float3 YYZ { get { return new Float3(Y, Y, Z); } }
        public Float3 YZX { get { return new Float3(Y, Z, X); } set { Y = value.X; Z = value.Y; X = value.Z; } }
        public Float3 YZY { get { return new Float3(Y, Z, Y); } }
        public Float3 YZZ { get { return new Float3(Y, Z, Z); } }
        public Float3 ZXX { get { return new Float3(Z, X, X); } }
        public Float3 ZXY { get { return new Float3(Z, X, Y); } set { Z = value.X; X = value.Y; Y = value.Z; } }
        public Float3 ZXZ { get { return new Float3(Z, X, Z); } }
        public Float3 ZYX { get { return new Float3(Z, Y, X); } set { Z = value.X; Y = value.Y; X = value.Z; } }
        public Float3 ZYY { get { return new Float3(Z, Y, Y); } }
        public Float3 ZYZ { get { return new Float3(Z, Y, Z); } }
        public Float3 ZZX { get { return new Float3(Z, Z, X); } }
        public Float3 ZZY { get { return new Float3(Z, Z, Y); } }
        public Float3 ZZZ { get { return new Float3(Z, Z, Z); } }
        public Float4 XXXX { get { return new Float4(X, X, X, X); } }
        public Float4 XXXY { get { return new Float4(X, X, X, Y); } }
        public Float4 XXXZ { get { return new Float4(X, X, X, Z); } }
        public Float4 XXYX { get { return new Float4(X, X, Y, X); } }
        public Float4 XXYY { get { return new Float4(X, X, Y, Y); } }
        public Float4 XXYZ { get { return new Float4(X, X, Y, Z); } }
        public Float4 XXZX { get { return new Float4(X, X, Z, X); } }
        public Float4 XXZY { get { return new Float4(X, X, Z, Y); } }
        public Float4 XXZZ { get { return new Float4(X, X, Z, Z); } }
        public Float4 XYXX { get { return new Float4(X, Y, X, X); } }
        public Float4 XYXY { get { return new Float4(X, Y, X, Y); } }
        public Float4 XYXZ { get { return new Float4(X, Y, X, Z); } }
        public Float4 XYYX { get { return new Float4(X, Y, Y, X); } }
        public Float4 XYYY { get { return new Float4(X, Y, Y, Y); } }
        public Float4 XYYZ { get { return new Float4(X, Y, Y, Z); } }
        public Float4 XYZX { get { return new Float4(X, Y, Z, X); } }
        public Float4 XYZY { get { return new Float4(X, Y, Z, Y); } }
        public Float4 XYZZ { get { return new Float4(X, Y, Z, Z); } }
        public Float4 XZXX { get { return new Float4(X, Z, X, X); } }
        public Float4 XZXY { get { return new Float4(X, Z, X, Y); } }
        public Float4 XZXZ { get { return new Float4(X, Z, X, Z); } }
        public Float4 XZYX { get { return new Float4(X, Z, Y, X); } }
        public Float4 XZYY { get { return new Float4(X, Z, Y, Y); } }
        public Float4 XZYZ { get { return new Float4(X, Z, Y, Z); } }
        public Float4 XZZX { get { return new Float4(X, Z, Z, X); } }
        public Float4 XZZY { get { return new Float4(X, Z, Z, Y); } }
        public Float4 XZZZ { get { return new Float4(X, Z, Z, Z); } }
        public Float4 YXXX { get { return new Float4(Y, X, X, X); } }
        public Float4 YXXY { get { return new Float4(Y, X, X, Y); } }
        public Float4 YXXZ { get { return new Float4(Y, X, X, Z); } }
        public Float4 YXYX { get { return new Float4(Y, X, Y, X); } }
        public Float4 YXYY { get { return new Float4(Y, X, Y, Y); } }
        public Float4 YXYZ { get { return new Float4(Y, X, Y, Z); } }
        public Float4 YXZX { get { return new Float4(Y, X, Z, X); } }
        public Float4 YXZY { get { return new Float4(Y, X, Z, Y); } }
        public Float4 YXZZ { get { return new Float4(Y, X, Z, Z); } }
        public Float4 YYXX { get { return new Float4(Y, Y, X, X); } }
        public Float4 YYXY { get { return new Float4(Y, Y, X, Y); } }
        public Float4 YYXZ { get { return new Float4(Y, Y, X, Z); } }
        public Float4 YYYX { get { return new Float4(Y, Y, Y, X); } }
        public Float4 YYYY { get { return new Float4(Y, Y, Y, Y); } }
        public Float4 YYYZ { get { return new Float4(Y, Y, Y, Z); } }
        public Float4 YYZX { get { return new Float4(Y, Y, Z, X); } }
        public Float4 YYZY { get { return new Float4(Y, Y, Z, Y); } }
        public Float4 YYZZ { get { return new Float4(Y, Y, Z, Z); } }
        public Float4 YZXX { get { return new Float4(Y, Z, X, X); } }
        public Float4 YZXY { get { return new Float4(Y, Z, X, Y); } }
        public Float4 YZXZ { get { return new Float4(Y, Z, X, Z); } }
        public Float4 YZYX { get { return new Float4(Y, Z, Y, X); } }
        public Float4 YZYY { get { return new Float4(Y, Z, Y, Y); } }
        public Float4 YZYZ { get { return new Float4(Y, Z, Y, Z); } }
        public Float4 YZZX { get { return new Float4(Y, Z, Z, X); } }
        public Float4 YZZY { get { return new Float4(Y, Z, Z, Y); } }
        public Float4 YZZZ { get { return new Float4(Y, Z, Z, Z); } }
        public Float4 ZXXX { get { return new Float4(Z, X, X, X); } }
        public Float4 ZXXY { get { return new Float4(Z, X, X, Y); } }
        public Float4 ZXXZ { get { return new Float4(Z, X, X, Z); } }
        public Float4 ZXYX { get { return new Float4(Z, X, Y, X); } }
        public Float4 ZXYY { get { return new Float4(Z, X, Y, Y); } }
        public Float4 ZXYZ { get { return new Float4(Z, X, Y, Z); } }
        public Float4 ZXZX { get { return new Float4(Z, X, Z, X); } }
        public Float4 ZXZY { get { return new Float4(Z, X, Z, Y); } }
        public Float4 ZXZZ { get { return new Float4(Z, X, Z, Z); } }
        public Float4 ZYXX { get { return new Float4(Z, Y, X, X); } }
        public Float4 ZYXY { get { return new Float4(Z, Y, X, Y); } }
        public Float4 ZYXZ { get { return new Float4(Z, Y, X, Z); } }
        public Float4 ZYYX { get { return new Float4(Z, Y, Y, X); } }
        public Float4 ZYYY { get { return new Float4(Z, Y, Y, Y); } }
        public Float4 ZYYZ { get { return new Float4(Z, Y, Y, Z); } }
        public Float4 ZYZX { get { return new Float4(Z, Y, Z, X); } }
        public Float4 ZYZY { get { return new Float4(Z, Y, Z, Y); } }
        public Float4 ZYZZ { get { return new Float4(Z, Y, Z, Z); } }
        public Float4 ZZXX { get { return new Float4(Z, Z, X, X); } }
        public Float4 ZZXY { get { return new Float4(Z, Z, X, Y); } }
        public Float4 ZZXZ { get { return new Float4(Z, Z, X, Z); } }
        public Float4 ZZYX { get { return new Float4(Z, Z, Y, X); } }
        public Float4 ZZYY { get { return new Float4(Z, Z, Y, Y); } }
        public Float4 ZZYZ { get { return new Float4(Z, Z, Y, Z); } }
        public Float4 ZZZX { get { return new Float4(Z, Z, Z, X); } }
        public Float4 ZZZY { get { return new Float4(Z, Z, Z, Y); } }
        public Float4 ZZZZ { get { return new Float4(Z, Z, Z, Z); } }
#endif
    }

    /// <summary>4 values of the type float: in HLSL and in MSL the type float4, in GLSL vec4.</summary>
    [Hlsl("float4"), Glsl("vec4"), Msl("float4")]
    public struct Float4
    {
        [Native("x")] public float X;
        [Native("y")] public float Y;
        [Native("z")] public float Z;
        [Native("w")] public float W;

#if CS2X_SHADER
        [Hlsl("float4"), Glsl("vec4"), Msl("float4")] public extern Float4(float x, float y, float z, float w);
        /// <summary>Every component is the value.</summary>
        [Hlsl("(float4)"), Glsl("vec4"), Msl("float4")] public extern Float4(float value);
        [Hlsl("float4"), Glsl("vec4"), Msl("float4")] public extern Float4(Float3 xyz, float w);
        [Hlsl("float4"), Glsl("vec4"), Msl("float4")] public extern Float4(float x, Float3 yzw);
        [Hlsl("float4"), Glsl("vec4"), Msl("float4")] public extern Float4(Float2 xy, Float2 zw);
        [Hlsl("float4"), Glsl("vec4"), Msl("float4")] public extern Float4(Float2 xy, float z, float w);
        [Hlsl("float4"), Glsl("vec4"), Msl("float4")] public extern Float4(float x, Float2 yz, float w);
        [Hlsl("float4"), Glsl("vec4"), Msl("float4")] public extern Float4(float x, float y, Float2 zw);

        [Hlsl("(float4)"), Glsl("vec4"), Msl("float4")] public static extern explicit operator Float4(Int4 value);
        [Hlsl("(float4)"), Glsl("vec4"), Msl("float4"), ShaderModel(4, 0)] public static extern explicit operator Float4(UInt4 value);
        [Hlsl("(float4)"), Glsl("vec4"), Msl("select(float4(0.0f), float4(1.0f), $1)")] public static extern explicit operator Float4(Bool4 value);

        [Native("[]")] public extern float this[int index] { get; set; }

        [Native("+")] public static extern Float4 operator +(Float4 left, Float4 right);
        [Native("+")] public static extern Float4 operator +(Float4 left, float right);
        [Native("+")] public static extern Float4 operator +(float left, Float4 right);
        [Native("-")] public static extern Float4 operator -(Float4 left, Float4 right);
        [Native("-")] public static extern Float4 operator -(Float4 left, float right);
        [Native("-")] public static extern Float4 operator -(float left, Float4 right);
        [Native("*")] public static extern Float4 operator *(Float4 left, Float4 right);
        [Native("*")] public static extern Float4 operator *(Float4 left, float right);
        [Native("*")] public static extern Float4 operator *(float left, Float4 right);
        [Native("/")] public static extern Float4 operator /(Float4 left, Float4 right);
        [Native("/")] public static extern Float4 operator /(Float4 left, float right);
        [Native("/")] public static extern Float4 operator /(float left, Float4 right);
        [Hlsl("%"), Glsl("($1 - $2 * trunc($1 / $2))"), Msl("fmod"), GlslBefore(130, 300, "($1 - $2 * (sign($1 / $2) * floor(abs($1 / $2))))")] public static extern Float4 operator %(Float4 left, Float4 right);
        [Hlsl("%"), Glsl("($1 - $2 * trunc($1 / $2))"), Msl("fmod($1, float4($2))"), GlslBefore(130, 300, "($1 - $2 * (sign($1 / $2) * floor(abs($1 / $2))))")] public static extern Float4 operator %(Float4 left, float right);
        [Hlsl("%"), Glsl("($1 - $2 * trunc($1 / $2))"), Msl("fmod(float4($1), $2)"), GlslBefore(130, 300, "($1 - $2 * (sign($1 / $2) * floor(abs($1 / $2))))")] public static extern Float4 operator %(float left, Float4 right);
        [Native("-")] public static extern Float4 operator -(Float4 value);
        [Hlsl("<"), Glsl("lessThan"), Msl("<")] public static extern Bool4 operator <(Float4 left, Float4 right);
        [Hlsl("<"), Glsl("lessThan($1, vec4($2))"), Msl("($1 < float4($2))")] public static extern Bool4 operator <(Float4 left, float right);
        [Hlsl("<"), Glsl("lessThan(vec4($1), $2)"), Msl("(float4($1) < $2)")] public static extern Bool4 operator <(float left, Float4 right);
        [Hlsl(">"), Glsl("greaterThan"), Msl(">")] public static extern Bool4 operator >(Float4 left, Float4 right);
        [Hlsl(">"), Glsl("greaterThan($1, vec4($2))"), Msl("($1 > float4($2))")] public static extern Bool4 operator >(Float4 left, float right);
        [Hlsl(">"), Glsl("greaterThan(vec4($1), $2)"), Msl("(float4($1) > $2)")] public static extern Bool4 operator >(float left, Float4 right);
        [Hlsl("<="), Glsl("lessThanEqual"), Msl("<=")] public static extern Bool4 operator <=(Float4 left, Float4 right);
        [Hlsl("<="), Glsl("lessThanEqual($1, vec4($2))"), Msl("($1 <= float4($2))")] public static extern Bool4 operator <=(Float4 left, float right);
        [Hlsl("<="), Glsl("lessThanEqual(vec4($1), $2)"), Msl("(float4($1) <= $2)")] public static extern Bool4 operator <=(float left, Float4 right);
        [Hlsl(">="), Glsl("greaterThanEqual"), Msl(">=")] public static extern Bool4 operator >=(Float4 left, Float4 right);
        [Hlsl(">="), Glsl("greaterThanEqual($1, vec4($2))"), Msl("($1 >= float4($2))")] public static extern Bool4 operator >=(Float4 left, float right);
        [Hlsl(">="), Glsl("greaterThanEqual(vec4($1), $2)"), Msl("(float4($1) >= $2)")] public static extern Bool4 operator >=(float left, Float4 right);
        [Hlsl("=="), Glsl("equal"), Msl("==")] public static extern Bool4 operator ==(Float4 left, Float4 right);
        [Hlsl("=="), Glsl("equal($1, vec4($2))"), Msl("($1 == float4($2))")] public static extern Bool4 operator ==(Float4 left, float right);
        [Hlsl("=="), Glsl("equal(vec4($1), $2)"), Msl("(float4($1) == $2)")] public static extern Bool4 operator ==(float left, Float4 right);
        [Hlsl("!="), Glsl("notEqual"), Msl("!=")] public static extern Bool4 operator !=(Float4 left, Float4 right);
        [Hlsl("!="), Glsl("notEqual($1, vec4($2))"), Msl("($1 != float4($2))")] public static extern Bool4 operator !=(Float4 left, float right);
        [Hlsl("!="), Glsl("notEqual(vec4($1), $2)"), Msl("(float4($1) != $2)")] public static extern Bool4 operator !=(float left, Float4 right);

        [Native("xx")] public extern Float2 XX { get; }
        [Native("xy")] public extern Float2 XY { get; set; }
        [Native("xz")] public extern Float2 XZ { get; set; }
        [Native("xw")] public extern Float2 XW { get; set; }
        [Native("yx")] public extern Float2 YX { get; set; }
        [Native("yy")] public extern Float2 YY { get; }
        [Native("yz")] public extern Float2 YZ { get; set; }
        [Native("yw")] public extern Float2 YW { get; set; }
        [Native("zx")] public extern Float2 ZX { get; set; }
        [Native("zy")] public extern Float2 ZY { get; set; }
        [Native("zz")] public extern Float2 ZZ { get; }
        [Native("zw")] public extern Float2 ZW { get; set; }
        [Native("wx")] public extern Float2 WX { get; set; }
        [Native("wy")] public extern Float2 WY { get; set; }
        [Native("wz")] public extern Float2 WZ { get; set; }
        [Native("ww")] public extern Float2 WW { get; }
        [Native("xxx")] public extern Float3 XXX { get; }
        [Native("xxy")] public extern Float3 XXY { get; }
        [Native("xxz")] public extern Float3 XXZ { get; }
        [Native("xxw")] public extern Float3 XXW { get; }
        [Native("xyx")] public extern Float3 XYX { get; }
        [Native("xyy")] public extern Float3 XYY { get; }
        [Native("xyz")] public extern Float3 XYZ { get; set; }
        [Native("xyw")] public extern Float3 XYW { get; set; }
        [Native("xzx")] public extern Float3 XZX { get; }
        [Native("xzy")] public extern Float3 XZY { get; set; }
        [Native("xzz")] public extern Float3 XZZ { get; }
        [Native("xzw")] public extern Float3 XZW { get; set; }
        [Native("xwx")] public extern Float3 XWX { get; }
        [Native("xwy")] public extern Float3 XWY { get; set; }
        [Native("xwz")] public extern Float3 XWZ { get; set; }
        [Native("xww")] public extern Float3 XWW { get; }
        [Native("yxx")] public extern Float3 YXX { get; }
        [Native("yxy")] public extern Float3 YXY { get; }
        [Native("yxz")] public extern Float3 YXZ { get; set; }
        [Native("yxw")] public extern Float3 YXW { get; set; }
        [Native("yyx")] public extern Float3 YYX { get; }
        [Native("yyy")] public extern Float3 YYY { get; }
        [Native("yyz")] public extern Float3 YYZ { get; }
        [Native("yyw")] public extern Float3 YYW { get; }
        [Native("yzx")] public extern Float3 YZX { get; set; }
        [Native("yzy")] public extern Float3 YZY { get; }
        [Native("yzz")] public extern Float3 YZZ { get; }
        [Native("yzw")] public extern Float3 YZW { get; set; }
        [Native("ywx")] public extern Float3 YWX { get; set; }
        [Native("ywy")] public extern Float3 YWY { get; }
        [Native("ywz")] public extern Float3 YWZ { get; set; }
        [Native("yww")] public extern Float3 YWW { get; }
        [Native("zxx")] public extern Float3 ZXX { get; }
        [Native("zxy")] public extern Float3 ZXY { get; set; }
        [Native("zxz")] public extern Float3 ZXZ { get; }
        [Native("zxw")] public extern Float3 ZXW { get; set; }
        [Native("zyx")] public extern Float3 ZYX { get; set; }
        [Native("zyy")] public extern Float3 ZYY { get; }
        [Native("zyz")] public extern Float3 ZYZ { get; }
        [Native("zyw")] public extern Float3 ZYW { get; set; }
        [Native("zzx")] public extern Float3 ZZX { get; }
        [Native("zzy")] public extern Float3 ZZY { get; }
        [Native("zzz")] public extern Float3 ZZZ { get; }
        [Native("zzw")] public extern Float3 ZZW { get; }
        [Native("zwx")] public extern Float3 ZWX { get; set; }
        [Native("zwy")] public extern Float3 ZWY { get; set; }
        [Native("zwz")] public extern Float3 ZWZ { get; }
        [Native("zww")] public extern Float3 ZWW { get; }
        [Native("wxx")] public extern Float3 WXX { get; }
        [Native("wxy")] public extern Float3 WXY { get; set; }
        [Native("wxz")] public extern Float3 WXZ { get; set; }
        [Native("wxw")] public extern Float3 WXW { get; }
        [Native("wyx")] public extern Float3 WYX { get; set; }
        [Native("wyy")] public extern Float3 WYY { get; }
        [Native("wyz")] public extern Float3 WYZ { get; set; }
        [Native("wyw")] public extern Float3 WYW { get; }
        [Native("wzx")] public extern Float3 WZX { get; set; }
        [Native("wzy")] public extern Float3 WZY { get; set; }
        [Native("wzz")] public extern Float3 WZZ { get; }
        [Native("wzw")] public extern Float3 WZW { get; }
        [Native("wwx")] public extern Float3 WWX { get; }
        [Native("wwy")] public extern Float3 WWY { get; }
        [Native("wwz")] public extern Float3 WWZ { get; }
        [Native("www")] public extern Float3 WWW { get; }
        [Native("xxxx")] public extern Float4 XXXX { get; }
        [Native("xxxy")] public extern Float4 XXXY { get; }
        [Native("xxxz")] public extern Float4 XXXZ { get; }
        [Native("xxxw")] public extern Float4 XXXW { get; }
        [Native("xxyx")] public extern Float4 XXYX { get; }
        [Native("xxyy")] public extern Float4 XXYY { get; }
        [Native("xxyz")] public extern Float4 XXYZ { get; }
        [Native("xxyw")] public extern Float4 XXYW { get; }
        [Native("xxzx")] public extern Float4 XXZX { get; }
        [Native("xxzy")] public extern Float4 XXZY { get; }
        [Native("xxzz")] public extern Float4 XXZZ { get; }
        [Native("xxzw")] public extern Float4 XXZW { get; }
        [Native("xxwx")] public extern Float4 XXWX { get; }
        [Native("xxwy")] public extern Float4 XXWY { get; }
        [Native("xxwz")] public extern Float4 XXWZ { get; }
        [Native("xxww")] public extern Float4 XXWW { get; }
        [Native("xyxx")] public extern Float4 XYXX { get; }
        [Native("xyxy")] public extern Float4 XYXY { get; }
        [Native("xyxz")] public extern Float4 XYXZ { get; }
        [Native("xyxw")] public extern Float4 XYXW { get; }
        [Native("xyyx")] public extern Float4 XYYX { get; }
        [Native("xyyy")] public extern Float4 XYYY { get; }
        [Native("xyyz")] public extern Float4 XYYZ { get; }
        [Native("xyyw")] public extern Float4 XYYW { get; }
        [Native("xyzx")] public extern Float4 XYZX { get; }
        [Native("xyzy")] public extern Float4 XYZY { get; }
        [Native("xyzz")] public extern Float4 XYZZ { get; }
        [Native("xyzw")] public extern Float4 XYZW { get; set; }
        [Native("xywx")] public extern Float4 XYWX { get; }
        [Native("xywy")] public extern Float4 XYWY { get; }
        [Native("xywz")] public extern Float4 XYWZ { get; set; }
        [Native("xyww")] public extern Float4 XYWW { get; }
        [Native("xzxx")] public extern Float4 XZXX { get; }
        [Native("xzxy")] public extern Float4 XZXY { get; }
        [Native("xzxz")] public extern Float4 XZXZ { get; }
        [Native("xzxw")] public extern Float4 XZXW { get; }
        [Native("xzyx")] public extern Float4 XZYX { get; }
        [Native("xzyy")] public extern Float4 XZYY { get; }
        [Native("xzyz")] public extern Float4 XZYZ { get; }
        [Native("xzyw")] public extern Float4 XZYW { get; set; }
        [Native("xzzx")] public extern Float4 XZZX { get; }
        [Native("xzzy")] public extern Float4 XZZY { get; }
        [Native("xzzz")] public extern Float4 XZZZ { get; }
        [Native("xzzw")] public extern Float4 XZZW { get; }
        [Native("xzwx")] public extern Float4 XZWX { get; }
        [Native("xzwy")] public extern Float4 XZWY { get; set; }
        [Native("xzwz")] public extern Float4 XZWZ { get; }
        [Native("xzww")] public extern Float4 XZWW { get; }
        [Native("xwxx")] public extern Float4 XWXX { get; }
        [Native("xwxy")] public extern Float4 XWXY { get; }
        [Native("xwxz")] public extern Float4 XWXZ { get; }
        [Native("xwxw")] public extern Float4 XWXW { get; }
        [Native("xwyx")] public extern Float4 XWYX { get; }
        [Native("xwyy")] public extern Float4 XWYY { get; }
        [Native("xwyz")] public extern Float4 XWYZ { get; set; }
        [Native("xwyw")] public extern Float4 XWYW { get; }
        [Native("xwzx")] public extern Float4 XWZX { get; }
        [Native("xwzy")] public extern Float4 XWZY { get; set; }
        [Native("xwzz")] public extern Float4 XWZZ { get; }
        [Native("xwzw")] public extern Float4 XWZW { get; }
        [Native("xwwx")] public extern Float4 XWWX { get; }
        [Native("xwwy")] public extern Float4 XWWY { get; }
        [Native("xwwz")] public extern Float4 XWWZ { get; }
        [Native("xwww")] public extern Float4 XWWW { get; }
        [Native("yxxx")] public extern Float4 YXXX { get; }
        [Native("yxxy")] public extern Float4 YXXY { get; }
        [Native("yxxz")] public extern Float4 YXXZ { get; }
        [Native("yxxw")] public extern Float4 YXXW { get; }
        [Native("yxyx")] public extern Float4 YXYX { get; }
        [Native("yxyy")] public extern Float4 YXYY { get; }
        [Native("yxyz")] public extern Float4 YXYZ { get; }
        [Native("yxyw")] public extern Float4 YXYW { get; }
        [Native("yxzx")] public extern Float4 YXZX { get; }
        [Native("yxzy")] public extern Float4 YXZY { get; }
        [Native("yxzz")] public extern Float4 YXZZ { get; }
        [Native("yxzw")] public extern Float4 YXZW { get; set; }
        [Native("yxwx")] public extern Float4 YXWX { get; }
        [Native("yxwy")] public extern Float4 YXWY { get; }
        [Native("yxwz")] public extern Float4 YXWZ { get; set; }
        [Native("yxww")] public extern Float4 YXWW { get; }
        [Native("yyxx")] public extern Float4 YYXX { get; }
        [Native("yyxy")] public extern Float4 YYXY { get; }
        [Native("yyxz")] public extern Float4 YYXZ { get; }
        [Native("yyxw")] public extern Float4 YYXW { get; }
        [Native("yyyx")] public extern Float4 YYYX { get; }
        [Native("yyyy")] public extern Float4 YYYY { get; }
        [Native("yyyz")] public extern Float4 YYYZ { get; }
        [Native("yyyw")] public extern Float4 YYYW { get; }
        [Native("yyzx")] public extern Float4 YYZX { get; }
        [Native("yyzy")] public extern Float4 YYZY { get; }
        [Native("yyzz")] public extern Float4 YYZZ { get; }
        [Native("yyzw")] public extern Float4 YYZW { get; }
        [Native("yywx")] public extern Float4 YYWX { get; }
        [Native("yywy")] public extern Float4 YYWY { get; }
        [Native("yywz")] public extern Float4 YYWZ { get; }
        [Native("yyww")] public extern Float4 YYWW { get; }
        [Native("yzxx")] public extern Float4 YZXX { get; }
        [Native("yzxy")] public extern Float4 YZXY { get; }
        [Native("yzxz")] public extern Float4 YZXZ { get; }
        [Native("yzxw")] public extern Float4 YZXW { get; set; }
        [Native("yzyx")] public extern Float4 YZYX { get; }
        [Native("yzyy")] public extern Float4 YZYY { get; }
        [Native("yzyz")] public extern Float4 YZYZ { get; }
        [Native("yzyw")] public extern Float4 YZYW { get; }
        [Native("yzzx")] public extern Float4 YZZX { get; }
        [Native("yzzy")] public extern Float4 YZZY { get; }
        [Native("yzzz")] public extern Float4 YZZZ { get; }
        [Native("yzzw")] public extern Float4 YZZW { get; }
        [Native("yzwx")] public extern Float4 YZWX { get; set; }
        [Native("yzwy")] public extern Float4 YZWY { get; }
        [Native("yzwz")] public extern Float4 YZWZ { get; }
        [Native("yzww")] public extern Float4 YZWW { get; }
        [Native("ywxx")] public extern Float4 YWXX { get; }
        [Native("ywxy")] public extern Float4 YWXY { get; }
        [Native("ywxz")] public extern Float4 YWXZ { get; set; }
        [Native("ywxw")] public extern Float4 YWXW { get; }
        [Native("ywyx")] public extern Float4 YWYX { get; }
        [Native("ywyy")] public extern Float4 YWYY { get; }
        [Native("ywyz")] public extern Float4 YWYZ { get; }
        [Native("ywyw")] public extern Float4 YWYW { get; }
        [Native("ywzx")] public extern Float4 YWZX { get; set; }
        [Native("ywzy")] public extern Float4 YWZY { get; }
        [Native("ywzz")] public extern Float4 YWZZ { get; }
        [Native("ywzw")] public extern Float4 YWZW { get; }
        [Native("ywwx")] public extern Float4 YWWX { get; }
        [Native("ywwy")] public extern Float4 YWWY { get; }
        [Native("ywwz")] public extern Float4 YWWZ { get; }
        [Native("ywww")] public extern Float4 YWWW { get; }
        [Native("zxxx")] public extern Float4 ZXXX { get; }
        [Native("zxxy")] public extern Float4 ZXXY { get; }
        [Native("zxxz")] public extern Float4 ZXXZ { get; }
        [Native("zxxw")] public extern Float4 ZXXW { get; }
        [Native("zxyx")] public extern Float4 ZXYX { get; }
        [Native("zxyy")] public extern Float4 ZXYY { get; }
        [Native("zxyz")] public extern Float4 ZXYZ { get; }
        [Native("zxyw")] public extern Float4 ZXYW { get; set; }
        [Native("zxzx")] public extern Float4 ZXZX { get; }
        [Native("zxzy")] public extern Float4 ZXZY { get; }
        [Native("zxzz")] public extern Float4 ZXZZ { get; }
        [Native("zxzw")] public extern Float4 ZXZW { get; }
        [Native("zxwx")] public extern Float4 ZXWX { get; }
        [Native("zxwy")] public extern Float4 ZXWY { get; set; }
        [Native("zxwz")] public extern Float4 ZXWZ { get; }
        [Native("zxww")] public extern Float4 ZXWW { get; }
        [Native("zyxx")] public extern Float4 ZYXX { get; }
        [Native("zyxy")] public extern Float4 ZYXY { get; }
        [Native("zyxz")] public extern Float4 ZYXZ { get; }
        [Native("zyxw")] public extern Float4 ZYXW { get; set; }
        [Native("zyyx")] public extern Float4 ZYYX { get; }
        [Native("zyyy")] public extern Float4 ZYYY { get; }
        [Native("zyyz")] public extern Float4 ZYYZ { get; }
        [Native("zyyw")] public extern Float4 ZYYW { get; }
        [Native("zyzx")] public extern Float4 ZYZX { get; }
        [Native("zyzy")] public extern Float4 ZYZY { get; }
        [Native("zyzz")] public extern Float4 ZYZZ { get; }
        [Native("zyzw")] public extern Float4 ZYZW { get; }
        [Native("zywx")] public extern Float4 ZYWX { get; set; }
        [Native("zywy")] public extern Float4 ZYWY { get; }
        [Native("zywz")] public extern Float4 ZYWZ { get; }
        [Native("zyww")] public extern Float4 ZYWW { get; }
        [Native("zzxx")] public extern Float4 ZZXX { get; }
        [Native("zzxy")] public extern Float4 ZZXY { get; }
        [Native("zzxz")] public extern Float4 ZZXZ { get; }
        [Native("zzxw")] public extern Float4 ZZXW { get; }
        [Native("zzyx")] public extern Float4 ZZYX { get; }
        [Native("zzyy")] public extern Float4 ZZYY { get; }
        [Native("zzyz")] public extern Float4 ZZYZ { get; }
        [Native("zzyw")] public extern Float4 ZZYW { get; }
        [Native("zzzx")] public extern Float4 ZZZX { get; }
        [Native("zzzy")] public extern Float4 ZZZY { get; }
        [Native("zzzz")] public extern Float4 ZZZZ { get; }
        [Native("zzzw")] public extern Float4 ZZZW { get; }
        [Native("zzwx")] public extern Float4 ZZWX { get; }
        [Native("zzwy")] public extern Float4 ZZWY { get; }
        [Native("zzwz")] public extern Float4 ZZWZ { get; }
        [Native("zzww")] public extern Float4 ZZWW { get; }
        [Native("zwxx")] public extern Float4 ZWXX { get; }
        [Native("zwxy")] public extern Float4 ZWXY { get; set; }
        [Native("zwxz")] public extern Float4 ZWXZ { get; }
        [Native("zwxw")] public extern Float4 ZWXW { get; }
        [Native("zwyx")] public extern Float4 ZWYX { get; set; }
        [Native("zwyy")] public extern Float4 ZWYY { get; }
        [Native("zwyz")] public extern Float4 ZWYZ { get; }
        [Native("zwyw")] public extern Float4 ZWYW { get; }
        [Native("zwzx")] public extern Float4 ZWZX { get; }
        [Native("zwzy")] public extern Float4 ZWZY { get; }
        [Native("zwzz")] public extern Float4 ZWZZ { get; }
        [Native("zwzw")] public extern Float4 ZWZW { get; }
        [Native("zwwx")] public extern Float4 ZWWX { get; }
        [Native("zwwy")] public extern Float4 ZWWY { get; }
        [Native("zwwz")] public extern Float4 ZWWZ { get; }
        [Native("zwww")] public extern Float4 ZWWW { get; }
        [Native("wxxx")] public extern Float4 WXXX { get; }
        [Native("wxxy")] public extern Float4 WXXY { get; }
        [Native("wxxz")] public extern Float4 WXXZ { get; }
        [Native("wxxw")] public extern Float4 WXXW { get; }
        [Native("wxyx")] public extern Float4 WXYX { get; }
        [Native("wxyy")] public extern Float4 WXYY { get; }
        [Native("wxyz")] public extern Float4 WXYZ { get; set; }
        [Native("wxyw")] public extern Float4 WXYW { get; }
        [Native("wxzx")] public extern Float4 WXZX { get; }
        [Native("wxzy")] public extern Float4 WXZY { get; set; }
        [Native("wxzz")] public extern Float4 WXZZ { get; }
        [Native("wxzw")] public extern Float4 WXZW { get; }
        [Native("wxwx")] public extern Float4 WXWX { get; }
        [Native("wxwy")] public extern Float4 WXWY { get; }
        [Native("wxwz")] public extern Float4 WXWZ { get; }
        [Native("wxww")] public extern Float4 WXWW { get; }
        [Native("wyxx")] public extern Float4 WYXX { get; }
        [Native("wyxy")] public extern Float4 WYXY { get; }
        [Native("wyxz")] public extern Float4 WYXZ { get; set; }
        [Native("wyxw")] public extern Float4 WYXW { get; }
        [Native("wyyx")] public extern Float4 WYYX { get; }
        [Native("wyyy")] public extern Float4 WYYY { get; }
        [Native("wyyz")] public extern Float4 WYYZ { get; }
        [Native("wyyw")] public extern Float4 WYYW { get; }
        [Native("wyzx")] public extern Float4 WYZX { get; set; }
        [Native("wyzy")] public extern Float4 WYZY { get; }
        [Native("wyzz")] public extern Float4 WYZZ { get; }
        [Native("wyzw")] public extern Float4 WYZW { get; }
        [Native("wywx")] public extern Float4 WYWX { get; }
        [Native("wywy")] public extern Float4 WYWY { get; }
        [Native("wywz")] public extern Float4 WYWZ { get; }
        [Native("wyww")] public extern Float4 WYWW { get; }
        [Native("wzxx")] public extern Float4 WZXX { get; }
        [Native("wzxy")] public extern Float4 WZXY { get; set; }
        [Native("wzxz")] public extern Float4 WZXZ { get; }
        [Native("wzxw")] public extern Float4 WZXW { get; }
        [Native("wzyx")] public extern Float4 WZYX { get; set; }
        [Native("wzyy")] public extern Float4 WZYY { get; }
        [Native("wzyz")] public extern Float4 WZYZ { get; }
        [Native("wzyw")] public extern Float4 WZYW { get; }
        [Native("wzzx")] public extern Float4 WZZX { get; }
        [Native("wzzy")] public extern Float4 WZZY { get; }
        [Native("wzzz")] public extern Float4 WZZZ { get; }
        [Native("wzzw")] public extern Float4 WZZW { get; }
        [Native("wzwx")] public extern Float4 WZWX { get; }
        [Native("wzwy")] public extern Float4 WZWY { get; }
        [Native("wzwz")] public extern Float4 WZWZ { get; }
        [Native("wzww")] public extern Float4 WZWW { get; }
        [Native("wwxx")] public extern Float4 WWXX { get; }
        [Native("wwxy")] public extern Float4 WWXY { get; }
        [Native("wwxz")] public extern Float4 WWXZ { get; }
        [Native("wwxw")] public extern Float4 WWXW { get; }
        [Native("wwyx")] public extern Float4 WWYX { get; }
        [Native("wwyy")] public extern Float4 WWYY { get; }
        [Native("wwyz")] public extern Float4 WWYZ { get; }
        [Native("wwyw")] public extern Float4 WWYW { get; }
        [Native("wwzx")] public extern Float4 WWZX { get; }
        [Native("wwzy")] public extern Float4 WWZY { get; }
        [Native("wwzz")] public extern Float4 WWZZ { get; }
        [Native("wwzw")] public extern Float4 WWZW { get; }
        [Native("wwwx")] public extern Float4 WWWX { get; }
        [Native("wwwy")] public extern Float4 WWWY { get; }
        [Native("wwwz")] public extern Float4 WWWZ { get; }
        [Native("wwww")] public extern Float4 WWWW { get; }
#else
        public Float4(float x, float y, float z, float w) { X = x; Y = y; Z = z; W = w; }
        /// <summary>Every component is the value.</summary>
        public Float4(float value) { X = value; Y = value; Z = value; W = value; }
        public Float4(Float3 xyz, float w) { X = xyz.X; Y = xyz.Y; Z = xyz.Z; W = w; }
        public Float4(float x, Float3 yzw) { X = x; Y = yzw.X; Z = yzw.Y; W = yzw.Z; }
        public Float4(Float2 xy, Float2 zw) { X = xy.X; Y = xy.Y; Z = zw.X; W = zw.Y; }
        public Float4(Float2 xy, float z, float w) { X = xy.X; Y = xy.Y; Z = z; W = w; }
        public Float4(float x, Float2 yz, float w) { X = x; Y = yz.X; Z = yz.Y; W = w; }
        public Float4(float x, float y, Float2 zw) { X = x; Y = y; Z = zw.X; W = zw.Y; }

        public static explicit operator Float4(Int4 value) { return new Float4((float)value.X, (float)value.Y, (float)value.Z, (float)value.W); }
        public static explicit operator Float4(UInt4 value) { return new Float4((float)value.X, (float)value.Y, (float)value.Z, (float)value.W); }
        public static explicit operator Float4(Bool4 value) { return new Float4(value.X ? 1f : 0f, value.Y ? 1f : 0f, value.Z ? 1f : 0f, value.W ? 1f : 0f); }

        public float this[int index]
        {
            get { switch (index) { case 0: return X; case 1: return Y; case 2: return Z; case 3: return W; default: throw new IndexOutOfRangeException(); } }
            set { switch (index) { case 0: X = value; break; case 1: Y = value; break; case 2: Z = value; break; case 3: W = value; break; default: throw new IndexOutOfRangeException(); } }
        }

        public static Float4 operator +(Float4 left, Float4 right) { return new Float4(left.X + right.X, left.Y + right.Y, left.Z + right.Z, left.W + right.W); }
        public static Float4 operator +(Float4 left, float right) { return new Float4(left.X + right, left.Y + right, left.Z + right, left.W + right); }
        public static Float4 operator +(float left, Float4 right) { return new Float4(left + right.X, left + right.Y, left + right.Z, left + right.W); }
        public static Float4 operator -(Float4 left, Float4 right) { return new Float4(left.X - right.X, left.Y - right.Y, left.Z - right.Z, left.W - right.W); }
        public static Float4 operator -(Float4 left, float right) { return new Float4(left.X - right, left.Y - right, left.Z - right, left.W - right); }
        public static Float4 operator -(float left, Float4 right) { return new Float4(left - right.X, left - right.Y, left - right.Z, left - right.W); }
        public static Float4 operator *(Float4 left, Float4 right) { return new Float4(left.X * right.X, left.Y * right.Y, left.Z * right.Z, left.W * right.W); }
        public static Float4 operator *(Float4 left, float right) { return new Float4(left.X * right, left.Y * right, left.Z * right, left.W * right); }
        public static Float4 operator *(float left, Float4 right) { return new Float4(left * right.X, left * right.Y, left * right.Z, left * right.W); }
        public static Float4 operator /(Float4 left, Float4 right) { return new Float4(left.X / right.X, left.Y / right.Y, left.Z / right.Z, left.W / right.W); }
        public static Float4 operator /(Float4 left, float right) { return new Float4(left.X / right, left.Y / right, left.Z / right, left.W / right); }
        public static Float4 operator /(float left, Float4 right) { return new Float4(left / right.X, left / right.Y, left / right.Z, left / right.W); }
        public static Float4 operator %(Float4 left, Float4 right) { return new Float4(left.X % right.X, left.Y % right.Y, left.Z % right.Z, left.W % right.W); }
        public static Float4 operator %(Float4 left, float right) { return new Float4(left.X % right, left.Y % right, left.Z % right, left.W % right); }
        public static Float4 operator %(float left, Float4 right) { return new Float4(left % right.X, left % right.Y, left % right.Z, left % right.W); }
        public static Float4 operator -(Float4 value) { return new Float4(-value.X, -value.Y, -value.Z, -value.W); }
        public static Bool4 operator <(Float4 left, Float4 right) { return new Bool4(left.X < right.X, left.Y < right.Y, left.Z < right.Z, left.W < right.W); }
        public static Bool4 operator <(Float4 left, float right) { return new Bool4(left.X < right, left.Y < right, left.Z < right, left.W < right); }
        public static Bool4 operator <(float left, Float4 right) { return new Bool4(left < right.X, left < right.Y, left < right.Z, left < right.W); }
        public static Bool4 operator >(Float4 left, Float4 right) { return new Bool4(left.X > right.X, left.Y > right.Y, left.Z > right.Z, left.W > right.W); }
        public static Bool4 operator >(Float4 left, float right) { return new Bool4(left.X > right, left.Y > right, left.Z > right, left.W > right); }
        public static Bool4 operator >(float left, Float4 right) { return new Bool4(left > right.X, left > right.Y, left > right.Z, left > right.W); }
        public static Bool4 operator <=(Float4 left, Float4 right) { return new Bool4(left.X <= right.X, left.Y <= right.Y, left.Z <= right.Z, left.W <= right.W); }
        public static Bool4 operator <=(Float4 left, float right) { return new Bool4(left.X <= right, left.Y <= right, left.Z <= right, left.W <= right); }
        public static Bool4 operator <=(float left, Float4 right) { return new Bool4(left <= right.X, left <= right.Y, left <= right.Z, left <= right.W); }
        public static Bool4 operator >=(Float4 left, Float4 right) { return new Bool4(left.X >= right.X, left.Y >= right.Y, left.Z >= right.Z, left.W >= right.W); }
        public static Bool4 operator >=(Float4 left, float right) { return new Bool4(left.X >= right, left.Y >= right, left.Z >= right, left.W >= right); }
        public static Bool4 operator >=(float left, Float4 right) { return new Bool4(left >= right.X, left >= right.Y, left >= right.Z, left >= right.W); }
        public static Bool4 operator ==(Float4 left, Float4 right) { return new Bool4(left.X == right.X, left.Y == right.Y, left.Z == right.Z, left.W == right.W); }
        public static Bool4 operator ==(Float4 left, float right) { return new Bool4(left.X == right, left.Y == right, left.Z == right, left.W == right); }
        public static Bool4 operator ==(float left, Float4 right) { return new Bool4(left == right.X, left == right.Y, left == right.Z, left == right.W); }
        public static Bool4 operator !=(Float4 left, Float4 right) { return new Bool4(left.X != right.X, left.Y != right.Y, left.Z != right.Z, left.W != right.W); }
        public static Bool4 operator !=(Float4 left, float right) { return new Bool4(left.X != right, left.Y != right, left.Z != right, left.W != right); }
        public static Bool4 operator !=(float left, Float4 right) { return new Bool4(left != right.X, left != right.Y, left != right.Z, left != right.W); }

        public Float2 XX { get { return new Float2(X, X); } }
        public Float2 XY { get { return new Float2(X, Y); } set { X = value.X; Y = value.Y; } }
        public Float2 XZ { get { return new Float2(X, Z); } set { X = value.X; Z = value.Y; } }
        public Float2 XW { get { return new Float2(X, W); } set { X = value.X; W = value.Y; } }
        public Float2 YX { get { return new Float2(Y, X); } set { Y = value.X; X = value.Y; } }
        public Float2 YY { get { return new Float2(Y, Y); } }
        public Float2 YZ { get { return new Float2(Y, Z); } set { Y = value.X; Z = value.Y; } }
        public Float2 YW { get { return new Float2(Y, W); } set { Y = value.X; W = value.Y; } }
        public Float2 ZX { get { return new Float2(Z, X); } set { Z = value.X; X = value.Y; } }
        public Float2 ZY { get { return new Float2(Z, Y); } set { Z = value.X; Y = value.Y; } }
        public Float2 ZZ { get { return new Float2(Z, Z); } }
        public Float2 ZW { get { return new Float2(Z, W); } set { Z = value.X; W = value.Y; } }
        public Float2 WX { get { return new Float2(W, X); } set { W = value.X; X = value.Y; } }
        public Float2 WY { get { return new Float2(W, Y); } set { W = value.X; Y = value.Y; } }
        public Float2 WZ { get { return new Float2(W, Z); } set { W = value.X; Z = value.Y; } }
        public Float2 WW { get { return new Float2(W, W); } }
        public Float3 XXX { get { return new Float3(X, X, X); } }
        public Float3 XXY { get { return new Float3(X, X, Y); } }
        public Float3 XXZ { get { return new Float3(X, X, Z); } }
        public Float3 XXW { get { return new Float3(X, X, W); } }
        public Float3 XYX { get { return new Float3(X, Y, X); } }
        public Float3 XYY { get { return new Float3(X, Y, Y); } }
        public Float3 XYZ { get { return new Float3(X, Y, Z); } set { X = value.X; Y = value.Y; Z = value.Z; } }
        public Float3 XYW { get { return new Float3(X, Y, W); } set { X = value.X; Y = value.Y; W = value.Z; } }
        public Float3 XZX { get { return new Float3(X, Z, X); } }
        public Float3 XZY { get { return new Float3(X, Z, Y); } set { X = value.X; Z = value.Y; Y = value.Z; } }
        public Float3 XZZ { get { return new Float3(X, Z, Z); } }
        public Float3 XZW { get { return new Float3(X, Z, W); } set { X = value.X; Z = value.Y; W = value.Z; } }
        public Float3 XWX { get { return new Float3(X, W, X); } }
        public Float3 XWY { get { return new Float3(X, W, Y); } set { X = value.X; W = value.Y; Y = value.Z; } }
        public Float3 XWZ { get { return new Float3(X, W, Z); } set { X = value.X; W = value.Y; Z = value.Z; } }
        public Float3 XWW { get { return new Float3(X, W, W); } }
        public Float3 YXX { get { return new Float3(Y, X, X); } }
        public Float3 YXY { get { return new Float3(Y, X, Y); } }
        public Float3 YXZ { get { return new Float3(Y, X, Z); } set { Y = value.X; X = value.Y; Z = value.Z; } }
        public Float3 YXW { get { return new Float3(Y, X, W); } set { Y = value.X; X = value.Y; W = value.Z; } }
        public Float3 YYX { get { return new Float3(Y, Y, X); } }
        public Float3 YYY { get { return new Float3(Y, Y, Y); } }
        public Float3 YYZ { get { return new Float3(Y, Y, Z); } }
        public Float3 YYW { get { return new Float3(Y, Y, W); } }
        public Float3 YZX { get { return new Float3(Y, Z, X); } set { Y = value.X; Z = value.Y; X = value.Z; } }
        public Float3 YZY { get { return new Float3(Y, Z, Y); } }
        public Float3 YZZ { get { return new Float3(Y, Z, Z); } }
        public Float3 YZW { get { return new Float3(Y, Z, W); } set { Y = value.X; Z = value.Y; W = value.Z; } }
        public Float3 YWX { get { return new Float3(Y, W, X); } set { Y = value.X; W = value.Y; X = value.Z; } }
        public Float3 YWY { get { return new Float3(Y, W, Y); } }
        public Float3 YWZ { get { return new Float3(Y, W, Z); } set { Y = value.X; W = value.Y; Z = value.Z; } }
        public Float3 YWW { get { return new Float3(Y, W, W); } }
        public Float3 ZXX { get { return new Float3(Z, X, X); } }
        public Float3 ZXY { get { return new Float3(Z, X, Y); } set { Z = value.X; X = value.Y; Y = value.Z; } }
        public Float3 ZXZ { get { return new Float3(Z, X, Z); } }
        public Float3 ZXW { get { return new Float3(Z, X, W); } set { Z = value.X; X = value.Y; W = value.Z; } }
        public Float3 ZYX { get { return new Float3(Z, Y, X); } set { Z = value.X; Y = value.Y; X = value.Z; } }
        public Float3 ZYY { get { return new Float3(Z, Y, Y); } }
        public Float3 ZYZ { get { return new Float3(Z, Y, Z); } }
        public Float3 ZYW { get { return new Float3(Z, Y, W); } set { Z = value.X; Y = value.Y; W = value.Z; } }
        public Float3 ZZX { get { return new Float3(Z, Z, X); } }
        public Float3 ZZY { get { return new Float3(Z, Z, Y); } }
        public Float3 ZZZ { get { return new Float3(Z, Z, Z); } }
        public Float3 ZZW { get { return new Float3(Z, Z, W); } }
        public Float3 ZWX { get { return new Float3(Z, W, X); } set { Z = value.X; W = value.Y; X = value.Z; } }
        public Float3 ZWY { get { return new Float3(Z, W, Y); } set { Z = value.X; W = value.Y; Y = value.Z; } }
        public Float3 ZWZ { get { return new Float3(Z, W, Z); } }
        public Float3 ZWW { get { return new Float3(Z, W, W); } }
        public Float3 WXX { get { return new Float3(W, X, X); } }
        public Float3 WXY { get { return new Float3(W, X, Y); } set { W = value.X; X = value.Y; Y = value.Z; } }
        public Float3 WXZ { get { return new Float3(W, X, Z); } set { W = value.X; X = value.Y; Z = value.Z; } }
        public Float3 WXW { get { return new Float3(W, X, W); } }
        public Float3 WYX { get { return new Float3(W, Y, X); } set { W = value.X; Y = value.Y; X = value.Z; } }
        public Float3 WYY { get { return new Float3(W, Y, Y); } }
        public Float3 WYZ { get { return new Float3(W, Y, Z); } set { W = value.X; Y = value.Y; Z = value.Z; } }
        public Float3 WYW { get { return new Float3(W, Y, W); } }
        public Float3 WZX { get { return new Float3(W, Z, X); } set { W = value.X; Z = value.Y; X = value.Z; } }
        public Float3 WZY { get { return new Float3(W, Z, Y); } set { W = value.X; Z = value.Y; Y = value.Z; } }
        public Float3 WZZ { get { return new Float3(W, Z, Z); } }
        public Float3 WZW { get { return new Float3(W, Z, W); } }
        public Float3 WWX { get { return new Float3(W, W, X); } }
        public Float3 WWY { get { return new Float3(W, W, Y); } }
        public Float3 WWZ { get { return new Float3(W, W, Z); } }
        public Float3 WWW { get { return new Float3(W, W, W); } }
        public Float4 XXXX { get { return new Float4(X, X, X, X); } }
        public Float4 XXXY { get { return new Float4(X, X, X, Y); } }
        public Float4 XXXZ { get { return new Float4(X, X, X, Z); } }
        public Float4 XXXW { get { return new Float4(X, X, X, W); } }
        public Float4 XXYX { get { return new Float4(X, X, Y, X); } }
        public Float4 XXYY { get { return new Float4(X, X, Y, Y); } }
        public Float4 XXYZ { get { return new Float4(X, X, Y, Z); } }
        public Float4 XXYW { get { return new Float4(X, X, Y, W); } }
        public Float4 XXZX { get { return new Float4(X, X, Z, X); } }
        public Float4 XXZY { get { return new Float4(X, X, Z, Y); } }
        public Float4 XXZZ { get { return new Float4(X, X, Z, Z); } }
        public Float4 XXZW { get { return new Float4(X, X, Z, W); } }
        public Float4 XXWX { get { return new Float4(X, X, W, X); } }
        public Float4 XXWY { get { return new Float4(X, X, W, Y); } }
        public Float4 XXWZ { get { return new Float4(X, X, W, Z); } }
        public Float4 XXWW { get { return new Float4(X, X, W, W); } }
        public Float4 XYXX { get { return new Float4(X, Y, X, X); } }
        public Float4 XYXY { get { return new Float4(X, Y, X, Y); } }
        public Float4 XYXZ { get { return new Float4(X, Y, X, Z); } }
        public Float4 XYXW { get { return new Float4(X, Y, X, W); } }
        public Float4 XYYX { get { return new Float4(X, Y, Y, X); } }
        public Float4 XYYY { get { return new Float4(X, Y, Y, Y); } }
        public Float4 XYYZ { get { return new Float4(X, Y, Y, Z); } }
        public Float4 XYYW { get { return new Float4(X, Y, Y, W); } }
        public Float4 XYZX { get { return new Float4(X, Y, Z, X); } }
        public Float4 XYZY { get { return new Float4(X, Y, Z, Y); } }
        public Float4 XYZZ { get { return new Float4(X, Y, Z, Z); } }
        public Float4 XYZW { get { return new Float4(X, Y, Z, W); } set { X = value.X; Y = value.Y; Z = value.Z; W = value.W; } }
        public Float4 XYWX { get { return new Float4(X, Y, W, X); } }
        public Float4 XYWY { get { return new Float4(X, Y, W, Y); } }
        public Float4 XYWZ { get { return new Float4(X, Y, W, Z); } set { X = value.X; Y = value.Y; W = value.Z; Z = value.W; } }
        public Float4 XYWW { get { return new Float4(X, Y, W, W); } }
        public Float4 XZXX { get { return new Float4(X, Z, X, X); } }
        public Float4 XZXY { get { return new Float4(X, Z, X, Y); } }
        public Float4 XZXZ { get { return new Float4(X, Z, X, Z); } }
        public Float4 XZXW { get { return new Float4(X, Z, X, W); } }
        public Float4 XZYX { get { return new Float4(X, Z, Y, X); } }
        public Float4 XZYY { get { return new Float4(X, Z, Y, Y); } }
        public Float4 XZYZ { get { return new Float4(X, Z, Y, Z); } }
        public Float4 XZYW { get { return new Float4(X, Z, Y, W); } set { X = value.X; Z = value.Y; Y = value.Z; W = value.W; } }
        public Float4 XZZX { get { return new Float4(X, Z, Z, X); } }
        public Float4 XZZY { get { return new Float4(X, Z, Z, Y); } }
        public Float4 XZZZ { get { return new Float4(X, Z, Z, Z); } }
        public Float4 XZZW { get { return new Float4(X, Z, Z, W); } }
        public Float4 XZWX { get { return new Float4(X, Z, W, X); } }
        public Float4 XZWY { get { return new Float4(X, Z, W, Y); } set { X = value.X; Z = value.Y; W = value.Z; Y = value.W; } }
        public Float4 XZWZ { get { return new Float4(X, Z, W, Z); } }
        public Float4 XZWW { get { return new Float4(X, Z, W, W); } }
        public Float4 XWXX { get { return new Float4(X, W, X, X); } }
        public Float4 XWXY { get { return new Float4(X, W, X, Y); } }
        public Float4 XWXZ { get { return new Float4(X, W, X, Z); } }
        public Float4 XWXW { get { return new Float4(X, W, X, W); } }
        public Float4 XWYX { get { return new Float4(X, W, Y, X); } }
        public Float4 XWYY { get { return new Float4(X, W, Y, Y); } }
        public Float4 XWYZ { get { return new Float4(X, W, Y, Z); } set { X = value.X; W = value.Y; Y = value.Z; Z = value.W; } }
        public Float4 XWYW { get { return new Float4(X, W, Y, W); } }
        public Float4 XWZX { get { return new Float4(X, W, Z, X); } }
        public Float4 XWZY { get { return new Float4(X, W, Z, Y); } set { X = value.X; W = value.Y; Z = value.Z; Y = value.W; } }
        public Float4 XWZZ { get { return new Float4(X, W, Z, Z); } }
        public Float4 XWZW { get { return new Float4(X, W, Z, W); } }
        public Float4 XWWX { get { return new Float4(X, W, W, X); } }
        public Float4 XWWY { get { return new Float4(X, W, W, Y); } }
        public Float4 XWWZ { get { return new Float4(X, W, W, Z); } }
        public Float4 XWWW { get { return new Float4(X, W, W, W); } }
        public Float4 YXXX { get { return new Float4(Y, X, X, X); } }
        public Float4 YXXY { get { return new Float4(Y, X, X, Y); } }
        public Float4 YXXZ { get { return new Float4(Y, X, X, Z); } }
        public Float4 YXXW { get { return new Float4(Y, X, X, W); } }
        public Float4 YXYX { get { return new Float4(Y, X, Y, X); } }
        public Float4 YXYY { get { return new Float4(Y, X, Y, Y); } }
        public Float4 YXYZ { get { return new Float4(Y, X, Y, Z); } }
        public Float4 YXYW { get { return new Float4(Y, X, Y, W); } }
        public Float4 YXZX { get { return new Float4(Y, X, Z, X); } }
        public Float4 YXZY { get { return new Float4(Y, X, Z, Y); } }
        public Float4 YXZZ { get { return new Float4(Y, X, Z, Z); } }
        public Float4 YXZW { get { return new Float4(Y, X, Z, W); } set { Y = value.X; X = value.Y; Z = value.Z; W = value.W; } }
        public Float4 YXWX { get { return new Float4(Y, X, W, X); } }
        public Float4 YXWY { get { return new Float4(Y, X, W, Y); } }
        public Float4 YXWZ { get { return new Float4(Y, X, W, Z); } set { Y = value.X; X = value.Y; W = value.Z; Z = value.W; } }
        public Float4 YXWW { get { return new Float4(Y, X, W, W); } }
        public Float4 YYXX { get { return new Float4(Y, Y, X, X); } }
        public Float4 YYXY { get { return new Float4(Y, Y, X, Y); } }
        public Float4 YYXZ { get { return new Float4(Y, Y, X, Z); } }
        public Float4 YYXW { get { return new Float4(Y, Y, X, W); } }
        public Float4 YYYX { get { return new Float4(Y, Y, Y, X); } }
        public Float4 YYYY { get { return new Float4(Y, Y, Y, Y); } }
        public Float4 YYYZ { get { return new Float4(Y, Y, Y, Z); } }
        public Float4 YYYW { get { return new Float4(Y, Y, Y, W); } }
        public Float4 YYZX { get { return new Float4(Y, Y, Z, X); } }
        public Float4 YYZY { get { return new Float4(Y, Y, Z, Y); } }
        public Float4 YYZZ { get { return new Float4(Y, Y, Z, Z); } }
        public Float4 YYZW { get { return new Float4(Y, Y, Z, W); } }
        public Float4 YYWX { get { return new Float4(Y, Y, W, X); } }
        public Float4 YYWY { get { return new Float4(Y, Y, W, Y); } }
        public Float4 YYWZ { get { return new Float4(Y, Y, W, Z); } }
        public Float4 YYWW { get { return new Float4(Y, Y, W, W); } }
        public Float4 YZXX { get { return new Float4(Y, Z, X, X); } }
        public Float4 YZXY { get { return new Float4(Y, Z, X, Y); } }
        public Float4 YZXZ { get { return new Float4(Y, Z, X, Z); } }
        public Float4 YZXW { get { return new Float4(Y, Z, X, W); } set { Y = value.X; Z = value.Y; X = value.Z; W = value.W; } }
        public Float4 YZYX { get { return new Float4(Y, Z, Y, X); } }
        public Float4 YZYY { get { return new Float4(Y, Z, Y, Y); } }
        public Float4 YZYZ { get { return new Float4(Y, Z, Y, Z); } }
        public Float4 YZYW { get { return new Float4(Y, Z, Y, W); } }
        public Float4 YZZX { get { return new Float4(Y, Z, Z, X); } }
        public Float4 YZZY { get { return new Float4(Y, Z, Z, Y); } }
        public Float4 YZZZ { get { return new Float4(Y, Z, Z, Z); } }
        public Float4 YZZW { get { return new Float4(Y, Z, Z, W); } }
        public Float4 YZWX { get { return new Float4(Y, Z, W, X); } set { Y = value.X; Z = value.Y; W = value.Z; X = value.W; } }
        public Float4 YZWY { get { return new Float4(Y, Z, W, Y); } }
        public Float4 YZWZ { get { return new Float4(Y, Z, W, Z); } }
        public Float4 YZWW { get { return new Float4(Y, Z, W, W); } }
        public Float4 YWXX { get { return new Float4(Y, W, X, X); } }
        public Float4 YWXY { get { return new Float4(Y, W, X, Y); } }
        public Float4 YWXZ { get { return new Float4(Y, W, X, Z); } set { Y = value.X; W = value.Y; X = value.Z; Z = value.W; } }
        public Float4 YWXW { get { return new Float4(Y, W, X, W); } }
        public Float4 YWYX { get { return new Float4(Y, W, Y, X); } }
        public Float4 YWYY { get { return new Float4(Y, W, Y, Y); } }
        public Float4 YWYZ { get { return new Float4(Y, W, Y, Z); } }
        public Float4 YWYW { get { return new Float4(Y, W, Y, W); } }
        public Float4 YWZX { get { return new Float4(Y, W, Z, X); } set { Y = value.X; W = value.Y; Z = value.Z; X = value.W; } }
        public Float4 YWZY { get { return new Float4(Y, W, Z, Y); } }
        public Float4 YWZZ { get { return new Float4(Y, W, Z, Z); } }
        public Float4 YWZW { get { return new Float4(Y, W, Z, W); } }
        public Float4 YWWX { get { return new Float4(Y, W, W, X); } }
        public Float4 YWWY { get { return new Float4(Y, W, W, Y); } }
        public Float4 YWWZ { get { return new Float4(Y, W, W, Z); } }
        public Float4 YWWW { get { return new Float4(Y, W, W, W); } }
        public Float4 ZXXX { get { return new Float4(Z, X, X, X); } }
        public Float4 ZXXY { get { return new Float4(Z, X, X, Y); } }
        public Float4 ZXXZ { get { return new Float4(Z, X, X, Z); } }
        public Float4 ZXXW { get { return new Float4(Z, X, X, W); } }
        public Float4 ZXYX { get { return new Float4(Z, X, Y, X); } }
        public Float4 ZXYY { get { return new Float4(Z, X, Y, Y); } }
        public Float4 ZXYZ { get { return new Float4(Z, X, Y, Z); } }
        public Float4 ZXYW { get { return new Float4(Z, X, Y, W); } set { Z = value.X; X = value.Y; Y = value.Z; W = value.W; } }
        public Float4 ZXZX { get { return new Float4(Z, X, Z, X); } }
        public Float4 ZXZY { get { return new Float4(Z, X, Z, Y); } }
        public Float4 ZXZZ { get { return new Float4(Z, X, Z, Z); } }
        public Float4 ZXZW { get { return new Float4(Z, X, Z, W); } }
        public Float4 ZXWX { get { return new Float4(Z, X, W, X); } }
        public Float4 ZXWY { get { return new Float4(Z, X, W, Y); } set { Z = value.X; X = value.Y; W = value.Z; Y = value.W; } }
        public Float4 ZXWZ { get { return new Float4(Z, X, W, Z); } }
        public Float4 ZXWW { get { return new Float4(Z, X, W, W); } }
        public Float4 ZYXX { get { return new Float4(Z, Y, X, X); } }
        public Float4 ZYXY { get { return new Float4(Z, Y, X, Y); } }
        public Float4 ZYXZ { get { return new Float4(Z, Y, X, Z); } }
        public Float4 ZYXW { get { return new Float4(Z, Y, X, W); } set { Z = value.X; Y = value.Y; X = value.Z; W = value.W; } }
        public Float4 ZYYX { get { return new Float4(Z, Y, Y, X); } }
        public Float4 ZYYY { get { return new Float4(Z, Y, Y, Y); } }
        public Float4 ZYYZ { get { return new Float4(Z, Y, Y, Z); } }
        public Float4 ZYYW { get { return new Float4(Z, Y, Y, W); } }
        public Float4 ZYZX { get { return new Float4(Z, Y, Z, X); } }
        public Float4 ZYZY { get { return new Float4(Z, Y, Z, Y); } }
        public Float4 ZYZZ { get { return new Float4(Z, Y, Z, Z); } }
        public Float4 ZYZW { get { return new Float4(Z, Y, Z, W); } }
        public Float4 ZYWX { get { return new Float4(Z, Y, W, X); } set { Z = value.X; Y = value.Y; W = value.Z; X = value.W; } }
        public Float4 ZYWY { get { return new Float4(Z, Y, W, Y); } }
        public Float4 ZYWZ { get { return new Float4(Z, Y, W, Z); } }
        public Float4 ZYWW { get { return new Float4(Z, Y, W, W); } }
        public Float4 ZZXX { get { return new Float4(Z, Z, X, X); } }
        public Float4 ZZXY { get { return new Float4(Z, Z, X, Y); } }
        public Float4 ZZXZ { get { return new Float4(Z, Z, X, Z); } }
        public Float4 ZZXW { get { return new Float4(Z, Z, X, W); } }
        public Float4 ZZYX { get { return new Float4(Z, Z, Y, X); } }
        public Float4 ZZYY { get { return new Float4(Z, Z, Y, Y); } }
        public Float4 ZZYZ { get { return new Float4(Z, Z, Y, Z); } }
        public Float4 ZZYW { get { return new Float4(Z, Z, Y, W); } }
        public Float4 ZZZX { get { return new Float4(Z, Z, Z, X); } }
        public Float4 ZZZY { get { return new Float4(Z, Z, Z, Y); } }
        public Float4 ZZZZ { get { return new Float4(Z, Z, Z, Z); } }
        public Float4 ZZZW { get { return new Float4(Z, Z, Z, W); } }
        public Float4 ZZWX { get { return new Float4(Z, Z, W, X); } }
        public Float4 ZZWY { get { return new Float4(Z, Z, W, Y); } }
        public Float4 ZZWZ { get { return new Float4(Z, Z, W, Z); } }
        public Float4 ZZWW { get { return new Float4(Z, Z, W, W); } }
        public Float4 ZWXX { get { return new Float4(Z, W, X, X); } }
        public Float4 ZWXY { get { return new Float4(Z, W, X, Y); } set { Z = value.X; W = value.Y; X = value.Z; Y = value.W; } }
        public Float4 ZWXZ { get { return new Float4(Z, W, X, Z); } }
        public Float4 ZWXW { get { return new Float4(Z, W, X, W); } }
        public Float4 ZWYX { get { return new Float4(Z, W, Y, X); } set { Z = value.X; W = value.Y; Y = value.Z; X = value.W; } }
        public Float4 ZWYY { get { return new Float4(Z, W, Y, Y); } }
        public Float4 ZWYZ { get { return new Float4(Z, W, Y, Z); } }
        public Float4 ZWYW { get { return new Float4(Z, W, Y, W); } }
        public Float4 ZWZX { get { return new Float4(Z, W, Z, X); } }
        public Float4 ZWZY { get { return new Float4(Z, W, Z, Y); } }
        public Float4 ZWZZ { get { return new Float4(Z, W, Z, Z); } }
        public Float4 ZWZW { get { return new Float4(Z, W, Z, W); } }
        public Float4 ZWWX { get { return new Float4(Z, W, W, X); } }
        public Float4 ZWWY { get { return new Float4(Z, W, W, Y); } }
        public Float4 ZWWZ { get { return new Float4(Z, W, W, Z); } }
        public Float4 ZWWW { get { return new Float4(Z, W, W, W); } }
        public Float4 WXXX { get { return new Float4(W, X, X, X); } }
        public Float4 WXXY { get { return new Float4(W, X, X, Y); } }
        public Float4 WXXZ { get { return new Float4(W, X, X, Z); } }
        public Float4 WXXW { get { return new Float4(W, X, X, W); } }
        public Float4 WXYX { get { return new Float4(W, X, Y, X); } }
        public Float4 WXYY { get { return new Float4(W, X, Y, Y); } }
        public Float4 WXYZ { get { return new Float4(W, X, Y, Z); } set { W = value.X; X = value.Y; Y = value.Z; Z = value.W; } }
        public Float4 WXYW { get { return new Float4(W, X, Y, W); } }
        public Float4 WXZX { get { return new Float4(W, X, Z, X); } }
        public Float4 WXZY { get { return new Float4(W, X, Z, Y); } set { W = value.X; X = value.Y; Z = value.Z; Y = value.W; } }
        public Float4 WXZZ { get { return new Float4(W, X, Z, Z); } }
        public Float4 WXZW { get { return new Float4(W, X, Z, W); } }
        public Float4 WXWX { get { return new Float4(W, X, W, X); } }
        public Float4 WXWY { get { return new Float4(W, X, W, Y); } }
        public Float4 WXWZ { get { return new Float4(W, X, W, Z); } }
        public Float4 WXWW { get { return new Float4(W, X, W, W); } }
        public Float4 WYXX { get { return new Float4(W, Y, X, X); } }
        public Float4 WYXY { get { return new Float4(W, Y, X, Y); } }
        public Float4 WYXZ { get { return new Float4(W, Y, X, Z); } set { W = value.X; Y = value.Y; X = value.Z; Z = value.W; } }
        public Float4 WYXW { get { return new Float4(W, Y, X, W); } }
        public Float4 WYYX { get { return new Float4(W, Y, Y, X); } }
        public Float4 WYYY { get { return new Float4(W, Y, Y, Y); } }
        public Float4 WYYZ { get { return new Float4(W, Y, Y, Z); } }
        public Float4 WYYW { get { return new Float4(W, Y, Y, W); } }
        public Float4 WYZX { get { return new Float4(W, Y, Z, X); } set { W = value.X; Y = value.Y; Z = value.Z; X = value.W; } }
        public Float4 WYZY { get { return new Float4(W, Y, Z, Y); } }
        public Float4 WYZZ { get { return new Float4(W, Y, Z, Z); } }
        public Float4 WYZW { get { return new Float4(W, Y, Z, W); } }
        public Float4 WYWX { get { return new Float4(W, Y, W, X); } }
        public Float4 WYWY { get { return new Float4(W, Y, W, Y); } }
        public Float4 WYWZ { get { return new Float4(W, Y, W, Z); } }
        public Float4 WYWW { get { return new Float4(W, Y, W, W); } }
        public Float4 WZXX { get { return new Float4(W, Z, X, X); } }
        public Float4 WZXY { get { return new Float4(W, Z, X, Y); } set { W = value.X; Z = value.Y; X = value.Z; Y = value.W; } }
        public Float4 WZXZ { get { return new Float4(W, Z, X, Z); } }
        public Float4 WZXW { get { return new Float4(W, Z, X, W); } }
        public Float4 WZYX { get { return new Float4(W, Z, Y, X); } set { W = value.X; Z = value.Y; Y = value.Z; X = value.W; } }
        public Float4 WZYY { get { return new Float4(W, Z, Y, Y); } }
        public Float4 WZYZ { get { return new Float4(W, Z, Y, Z); } }
        public Float4 WZYW { get { return new Float4(W, Z, Y, W); } }
        public Float4 WZZX { get { return new Float4(W, Z, Z, X); } }
        public Float4 WZZY { get { return new Float4(W, Z, Z, Y); } }
        public Float4 WZZZ { get { return new Float4(W, Z, Z, Z); } }
        public Float4 WZZW { get { return new Float4(W, Z, Z, W); } }
        public Float4 WZWX { get { return new Float4(W, Z, W, X); } }
        public Float4 WZWY { get { return new Float4(W, Z, W, Y); } }
        public Float4 WZWZ { get { return new Float4(W, Z, W, Z); } }
        public Float4 WZWW { get { return new Float4(W, Z, W, W); } }
        public Float4 WWXX { get { return new Float4(W, W, X, X); } }
        public Float4 WWXY { get { return new Float4(W, W, X, Y); } }
        public Float4 WWXZ { get { return new Float4(W, W, X, Z); } }
        public Float4 WWXW { get { return new Float4(W, W, X, W); } }
        public Float4 WWYX { get { return new Float4(W, W, Y, X); } }
        public Float4 WWYY { get { return new Float4(W, W, Y, Y); } }
        public Float4 WWYZ { get { return new Float4(W, W, Y, Z); } }
        public Float4 WWYW { get { return new Float4(W, W, Y, W); } }
        public Float4 WWZX { get { return new Float4(W, W, Z, X); } }
        public Float4 WWZY { get { return new Float4(W, W, Z, Y); } }
        public Float4 WWZZ { get { return new Float4(W, W, Z, Z); } }
        public Float4 WWZW { get { return new Float4(W, W, Z, W); } }
        public Float4 WWWX { get { return new Float4(W, W, W, X); } }
        public Float4 WWWY { get { return new Float4(W, W, W, Y); } }
        public Float4 WWWZ { get { return new Float4(W, W, W, Z); } }
        public Float4 WWWW { get { return new Float4(W, W, W, W); } }
#endif
    }

    /// <summary>2 values of the type int: in HLSL and in MSL the type int2, in GLSL ivec2.</summary>
    [Hlsl("int2"), Glsl("ivec2"), Msl("int2")]
    public struct Int2
    {
        [Native("x")] public int X;
        [Native("y")] public int Y;

#if CS2X_SHADER
        [Hlsl("int2"), Glsl("ivec2"), Msl("int2")] public extern Int2(int x, int y);
        /// <summary>Every component is the value.</summary>
        [Hlsl("(int2)"), Glsl("ivec2"), Msl("int2")] public extern Int2(int value);

        [Hlsl("(int2)"), Glsl("ivec2"), Msl("int2")] public static extern explicit operator Int2(Float2 value);
        [Hlsl("(int2)"), Glsl("ivec2"), Msl("int2"), ShaderModel(4, 0)] public static extern explicit operator Int2(UInt2 value);
        [Hlsl("(int2)"), Glsl("ivec2"), Msl("select(int2(0), int2(1), $1)")] public static extern explicit operator Int2(Bool2 value);

        [Native("[]")] public extern int this[int index] { get; set; }

        [Native("+")] public static extern Int2 operator +(Int2 left, Int2 right);
        [Native("+")] public static extern Int2 operator +(Int2 left, int right);
        [Native("+")] public static extern Int2 operator +(int left, Int2 right);
        [Native("-")] public static extern Int2 operator -(Int2 left, Int2 right);
        [Native("-")] public static extern Int2 operator -(Int2 left, int right);
        [Native("-")] public static extern Int2 operator -(int left, Int2 right);
        [Native("*")] public static extern Int2 operator *(Int2 left, Int2 right);
        [Native("*")] public static extern Int2 operator *(Int2 left, int right);
        [Native("*")] public static extern Int2 operator *(int left, Int2 right);
        [Native("/")] public static extern Int2 operator /(Int2 left, Int2 right);
        [Native("/")] public static extern Int2 operator /(Int2 left, int right);
        [Native("/")] public static extern Int2 operator /(int left, Int2 right);
        [Hlsl("%"), Glsl("($1 - $2 * ($1 / $2))"), Msl("($1 - $2 * ($1 / $2))")] public static extern Int2 operator %(Int2 left, Int2 right);
        [Hlsl("%"), Glsl("($1 - $2 * ($1 / $2))"), Msl("($1 - $2 * ($1 / $2))")] public static extern Int2 operator %(Int2 left, int right);
        [Hlsl("%"), Glsl("($1 - $2 * ($1 / $2))"), Msl("($1 - $2 * ($1 / $2))")] public static extern Int2 operator %(int left, Int2 right);
        [Native("-")] public static extern Int2 operator -(Int2 value);
        [Native("&"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int2 operator &(Int2 left, Int2 right);
        [Native("&"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int2 operator &(Int2 left, int right);
        [Native("&"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int2 operator &(int left, Int2 right);
        [Native("|"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int2 operator |(Int2 left, Int2 right);
        [Native("|"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int2 operator |(Int2 left, int right);
        [Native("|"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int2 operator |(int left, Int2 right);
        [Native("^"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int2 operator ^(Int2 left, Int2 right);
        [Native("^"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int2 operator ^(Int2 left, int right);
        [Native("^"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int2 operator ^(int left, Int2 right);
        [Native("~"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int2 operator ~(Int2 value);
        [Native("<<"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int2 operator <<(Int2 left, Int2 right);
        [Native("<<"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int2 operator <<(Int2 left, int right);
        [Native(">>"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int2 operator >>(Int2 left, Int2 right);
        [Native(">>"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int2 operator >>(Int2 left, int right);
        [Hlsl("<"), Glsl("lessThan"), Msl("<")] public static extern Bool2 operator <(Int2 left, Int2 right);
        [Hlsl("<"), Glsl("lessThan($1, ivec2($2))"), Msl("($1 < int2($2))")] public static extern Bool2 operator <(Int2 left, int right);
        [Hlsl("<"), Glsl("lessThan(ivec2($1), $2)"), Msl("(int2($1) < $2)")] public static extern Bool2 operator <(int left, Int2 right);
        [Hlsl(">"), Glsl("greaterThan"), Msl(">")] public static extern Bool2 operator >(Int2 left, Int2 right);
        [Hlsl(">"), Glsl("greaterThan($1, ivec2($2))"), Msl("($1 > int2($2))")] public static extern Bool2 operator >(Int2 left, int right);
        [Hlsl(">"), Glsl("greaterThan(ivec2($1), $2)"), Msl("(int2($1) > $2)")] public static extern Bool2 operator >(int left, Int2 right);
        [Hlsl("<="), Glsl("lessThanEqual"), Msl("<=")] public static extern Bool2 operator <=(Int2 left, Int2 right);
        [Hlsl("<="), Glsl("lessThanEqual($1, ivec2($2))"), Msl("($1 <= int2($2))")] public static extern Bool2 operator <=(Int2 left, int right);
        [Hlsl("<="), Glsl("lessThanEqual(ivec2($1), $2)"), Msl("(int2($1) <= $2)")] public static extern Bool2 operator <=(int left, Int2 right);
        [Hlsl(">="), Glsl("greaterThanEqual"), Msl(">=")] public static extern Bool2 operator >=(Int2 left, Int2 right);
        [Hlsl(">="), Glsl("greaterThanEqual($1, ivec2($2))"), Msl("($1 >= int2($2))")] public static extern Bool2 operator >=(Int2 left, int right);
        [Hlsl(">="), Glsl("greaterThanEqual(ivec2($1), $2)"), Msl("(int2($1) >= $2)")] public static extern Bool2 operator >=(int left, Int2 right);
        [Hlsl("=="), Glsl("equal"), Msl("==")] public static extern Bool2 operator ==(Int2 left, Int2 right);
        [Hlsl("=="), Glsl("equal($1, ivec2($2))"), Msl("($1 == int2($2))")] public static extern Bool2 operator ==(Int2 left, int right);
        [Hlsl("=="), Glsl("equal(ivec2($1), $2)"), Msl("(int2($1) == $2)")] public static extern Bool2 operator ==(int left, Int2 right);
        [Hlsl("!="), Glsl("notEqual"), Msl("!=")] public static extern Bool2 operator !=(Int2 left, Int2 right);
        [Hlsl("!="), Glsl("notEqual($1, ivec2($2))"), Msl("($1 != int2($2))")] public static extern Bool2 operator !=(Int2 left, int right);
        [Hlsl("!="), Glsl("notEqual(ivec2($1), $2)"), Msl("(int2($1) != $2)")] public static extern Bool2 operator !=(int left, Int2 right);

        [Native("xx")] public extern Int2 XX { get; }
        [Native("xy")] public extern Int2 XY { get; set; }
        [Native("yx")] public extern Int2 YX { get; set; }
        [Native("yy")] public extern Int2 YY { get; }
        [Native("xxx")] public extern Int3 XXX { get; }
        [Native("xxy")] public extern Int3 XXY { get; }
        [Native("xyx")] public extern Int3 XYX { get; }
        [Native("xyy")] public extern Int3 XYY { get; }
        [Native("yxx")] public extern Int3 YXX { get; }
        [Native("yxy")] public extern Int3 YXY { get; }
        [Native("yyx")] public extern Int3 YYX { get; }
        [Native("yyy")] public extern Int3 YYY { get; }
        [Native("xxxx")] public extern Int4 XXXX { get; }
        [Native("xxxy")] public extern Int4 XXXY { get; }
        [Native("xxyx")] public extern Int4 XXYX { get; }
        [Native("xxyy")] public extern Int4 XXYY { get; }
        [Native("xyxx")] public extern Int4 XYXX { get; }
        [Native("xyxy")] public extern Int4 XYXY { get; }
        [Native("xyyx")] public extern Int4 XYYX { get; }
        [Native("xyyy")] public extern Int4 XYYY { get; }
        [Native("yxxx")] public extern Int4 YXXX { get; }
        [Native("yxxy")] public extern Int4 YXXY { get; }
        [Native("yxyx")] public extern Int4 YXYX { get; }
        [Native("yxyy")] public extern Int4 YXYY { get; }
        [Native("yyxx")] public extern Int4 YYXX { get; }
        [Native("yyxy")] public extern Int4 YYXY { get; }
        [Native("yyyx")] public extern Int4 YYYX { get; }
        [Native("yyyy")] public extern Int4 YYYY { get; }
#else
        public Int2(int x, int y) { X = x; Y = y; }
        /// <summary>Every component is the value.</summary>
        public Int2(int value) { X = value; Y = value; }

        public static explicit operator Int2(Float2 value) { return new Int2((int)value.X, (int)value.Y); }
        public static explicit operator Int2(UInt2 value) { return new Int2((int)value.X, (int)value.Y); }
        public static explicit operator Int2(Bool2 value) { return new Int2(value.X ? 1 : 0, value.Y ? 1 : 0); }

        public int this[int index]
        {
            get { switch (index) { case 0: return X; case 1: return Y; default: throw new IndexOutOfRangeException(); } }
            set { switch (index) { case 0: X = value; break; case 1: Y = value; break; default: throw new IndexOutOfRangeException(); } }
        }

        public static Int2 operator +(Int2 left, Int2 right) { return new Int2(left.X + right.X, left.Y + right.Y); }
        public static Int2 operator +(Int2 left, int right) { return new Int2(left.X + right, left.Y + right); }
        public static Int2 operator +(int left, Int2 right) { return new Int2(left + right.X, left + right.Y); }
        public static Int2 operator -(Int2 left, Int2 right) { return new Int2(left.X - right.X, left.Y - right.Y); }
        public static Int2 operator -(Int2 left, int right) { return new Int2(left.X - right, left.Y - right); }
        public static Int2 operator -(int left, Int2 right) { return new Int2(left - right.X, left - right.Y); }
        public static Int2 operator *(Int2 left, Int2 right) { return new Int2(left.X * right.X, left.Y * right.Y); }
        public static Int2 operator *(Int2 left, int right) { return new Int2(left.X * right, left.Y * right); }
        public static Int2 operator *(int left, Int2 right) { return new Int2(left * right.X, left * right.Y); }
        public static Int2 operator /(Int2 left, Int2 right) { return new Int2(left.X / right.X, left.Y / right.Y); }
        public static Int2 operator /(Int2 left, int right) { return new Int2(left.X / right, left.Y / right); }
        public static Int2 operator /(int left, Int2 right) { return new Int2(left / right.X, left / right.Y); }
        public static Int2 operator %(Int2 left, Int2 right) { return new Int2(left.X % right.X, left.Y % right.Y); }
        public static Int2 operator %(Int2 left, int right) { return new Int2(left.X % right, left.Y % right); }
        public static Int2 operator %(int left, Int2 right) { return new Int2(left % right.X, left % right.Y); }
        public static Int2 operator -(Int2 value) { return new Int2(-value.X, -value.Y); }
        public static Int2 operator &(Int2 left, Int2 right) { return new Int2(left.X & right.X, left.Y & right.Y); }
        public static Int2 operator &(Int2 left, int right) { return new Int2(left.X & right, left.Y & right); }
        public static Int2 operator &(int left, Int2 right) { return new Int2(left & right.X, left & right.Y); }
        public static Int2 operator |(Int2 left, Int2 right) { return new Int2(left.X | right.X, left.Y | right.Y); }
        public static Int2 operator |(Int2 left, int right) { return new Int2(left.X | right, left.Y | right); }
        public static Int2 operator |(int left, Int2 right) { return new Int2(left | right.X, left | right.Y); }
        public static Int2 operator ^(Int2 left, Int2 right) { return new Int2(left.X ^ right.X, left.Y ^ right.Y); }
        public static Int2 operator ^(Int2 left, int right) { return new Int2(left.X ^ right, left.Y ^ right); }
        public static Int2 operator ^(int left, Int2 right) { return new Int2(left ^ right.X, left ^ right.Y); }
        public static Int2 operator ~(Int2 value) { return new Int2(~value.X, ~value.Y); }
        public static Int2 operator <<(Int2 left, Int2 right) { return new Int2(left.X << right.X, left.Y << right.Y); }
        public static Int2 operator <<(Int2 left, int right) { return new Int2(left.X << right, left.Y << right); }
        public static Int2 operator >>(Int2 left, Int2 right) { return new Int2(left.X >> right.X, left.Y >> right.Y); }
        public static Int2 operator >>(Int2 left, int right) { return new Int2(left.X >> right, left.Y >> right); }
        public static Bool2 operator <(Int2 left, Int2 right) { return new Bool2(left.X < right.X, left.Y < right.Y); }
        public static Bool2 operator <(Int2 left, int right) { return new Bool2(left.X < right, left.Y < right); }
        public static Bool2 operator <(int left, Int2 right) { return new Bool2(left < right.X, left < right.Y); }
        public static Bool2 operator >(Int2 left, Int2 right) { return new Bool2(left.X > right.X, left.Y > right.Y); }
        public static Bool2 operator >(Int2 left, int right) { return new Bool2(left.X > right, left.Y > right); }
        public static Bool2 operator >(int left, Int2 right) { return new Bool2(left > right.X, left > right.Y); }
        public static Bool2 operator <=(Int2 left, Int2 right) { return new Bool2(left.X <= right.X, left.Y <= right.Y); }
        public static Bool2 operator <=(Int2 left, int right) { return new Bool2(left.X <= right, left.Y <= right); }
        public static Bool2 operator <=(int left, Int2 right) { return new Bool2(left <= right.X, left <= right.Y); }
        public static Bool2 operator >=(Int2 left, Int2 right) { return new Bool2(left.X >= right.X, left.Y >= right.Y); }
        public static Bool2 operator >=(Int2 left, int right) { return new Bool2(left.X >= right, left.Y >= right); }
        public static Bool2 operator >=(int left, Int2 right) { return new Bool2(left >= right.X, left >= right.Y); }
        public static Bool2 operator ==(Int2 left, Int2 right) { return new Bool2(left.X == right.X, left.Y == right.Y); }
        public static Bool2 operator ==(Int2 left, int right) { return new Bool2(left.X == right, left.Y == right); }
        public static Bool2 operator ==(int left, Int2 right) { return new Bool2(left == right.X, left == right.Y); }
        public static Bool2 operator !=(Int2 left, Int2 right) { return new Bool2(left.X != right.X, left.Y != right.Y); }
        public static Bool2 operator !=(Int2 left, int right) { return new Bool2(left.X != right, left.Y != right); }
        public static Bool2 operator !=(int left, Int2 right) { return new Bool2(left != right.X, left != right.Y); }

        public Int2 XX { get { return new Int2(X, X); } }
        public Int2 XY { get { return new Int2(X, Y); } set { X = value.X; Y = value.Y; } }
        public Int2 YX { get { return new Int2(Y, X); } set { Y = value.X; X = value.Y; } }
        public Int2 YY { get { return new Int2(Y, Y); } }
        public Int3 XXX { get { return new Int3(X, X, X); } }
        public Int3 XXY { get { return new Int3(X, X, Y); } }
        public Int3 XYX { get { return new Int3(X, Y, X); } }
        public Int3 XYY { get { return new Int3(X, Y, Y); } }
        public Int3 YXX { get { return new Int3(Y, X, X); } }
        public Int3 YXY { get { return new Int3(Y, X, Y); } }
        public Int3 YYX { get { return new Int3(Y, Y, X); } }
        public Int3 YYY { get { return new Int3(Y, Y, Y); } }
        public Int4 XXXX { get { return new Int4(X, X, X, X); } }
        public Int4 XXXY { get { return new Int4(X, X, X, Y); } }
        public Int4 XXYX { get { return new Int4(X, X, Y, X); } }
        public Int4 XXYY { get { return new Int4(X, X, Y, Y); } }
        public Int4 XYXX { get { return new Int4(X, Y, X, X); } }
        public Int4 XYXY { get { return new Int4(X, Y, X, Y); } }
        public Int4 XYYX { get { return new Int4(X, Y, Y, X); } }
        public Int4 XYYY { get { return new Int4(X, Y, Y, Y); } }
        public Int4 YXXX { get { return new Int4(Y, X, X, X); } }
        public Int4 YXXY { get { return new Int4(Y, X, X, Y); } }
        public Int4 YXYX { get { return new Int4(Y, X, Y, X); } }
        public Int4 YXYY { get { return new Int4(Y, X, Y, Y); } }
        public Int4 YYXX { get { return new Int4(Y, Y, X, X); } }
        public Int4 YYXY { get { return new Int4(Y, Y, X, Y); } }
        public Int4 YYYX { get { return new Int4(Y, Y, Y, X); } }
        public Int4 YYYY { get { return new Int4(Y, Y, Y, Y); } }
#endif
    }

    /// <summary>3 values of the type int: in HLSL and in MSL the type int3, in GLSL ivec3.</summary>
    [Hlsl("int3"), Glsl("ivec3"), Msl("int3")]
    public struct Int3
    {
        [Native("x")] public int X;
        [Native("y")] public int Y;
        [Native("z")] public int Z;

#if CS2X_SHADER
        [Hlsl("int3"), Glsl("ivec3"), Msl("int3")] public extern Int3(int x, int y, int z);
        /// <summary>Every component is the value.</summary>
        [Hlsl("(int3)"), Glsl("ivec3"), Msl("int3")] public extern Int3(int value);
        [Hlsl("int3"), Glsl("ivec3"), Msl("int3")] public extern Int3(Int2 xy, int z);
        [Hlsl("int3"), Glsl("ivec3"), Msl("int3")] public extern Int3(int x, Int2 yz);

        [Hlsl("(int3)"), Glsl("ivec3"), Msl("int3")] public static extern explicit operator Int3(Float3 value);
        [Hlsl("(int3)"), Glsl("ivec3"), Msl("int3"), ShaderModel(4, 0)] public static extern explicit operator Int3(UInt3 value);
        [Hlsl("(int3)"), Glsl("ivec3"), Msl("select(int3(0), int3(1), $1)")] public static extern explicit operator Int3(Bool3 value);

        [Native("[]")] public extern int this[int index] { get; set; }

        [Native("+")] public static extern Int3 operator +(Int3 left, Int3 right);
        [Native("+")] public static extern Int3 operator +(Int3 left, int right);
        [Native("+")] public static extern Int3 operator +(int left, Int3 right);
        [Native("-")] public static extern Int3 operator -(Int3 left, Int3 right);
        [Native("-")] public static extern Int3 operator -(Int3 left, int right);
        [Native("-")] public static extern Int3 operator -(int left, Int3 right);
        [Native("*")] public static extern Int3 operator *(Int3 left, Int3 right);
        [Native("*")] public static extern Int3 operator *(Int3 left, int right);
        [Native("*")] public static extern Int3 operator *(int left, Int3 right);
        [Native("/")] public static extern Int3 operator /(Int3 left, Int3 right);
        [Native("/")] public static extern Int3 operator /(Int3 left, int right);
        [Native("/")] public static extern Int3 operator /(int left, Int3 right);
        [Hlsl("%"), Glsl("($1 - $2 * ($1 / $2))"), Msl("($1 - $2 * ($1 / $2))")] public static extern Int3 operator %(Int3 left, Int3 right);
        [Hlsl("%"), Glsl("($1 - $2 * ($1 / $2))"), Msl("($1 - $2 * ($1 / $2))")] public static extern Int3 operator %(Int3 left, int right);
        [Hlsl("%"), Glsl("($1 - $2 * ($1 / $2))"), Msl("($1 - $2 * ($1 / $2))")] public static extern Int3 operator %(int left, Int3 right);
        [Native("-")] public static extern Int3 operator -(Int3 value);
        [Native("&"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int3 operator &(Int3 left, Int3 right);
        [Native("&"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int3 operator &(Int3 left, int right);
        [Native("&"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int3 operator &(int left, Int3 right);
        [Native("|"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int3 operator |(Int3 left, Int3 right);
        [Native("|"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int3 operator |(Int3 left, int right);
        [Native("|"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int3 operator |(int left, Int3 right);
        [Native("^"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int3 operator ^(Int3 left, Int3 right);
        [Native("^"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int3 operator ^(Int3 left, int right);
        [Native("^"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int3 operator ^(int left, Int3 right);
        [Native("~"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int3 operator ~(Int3 value);
        [Native("<<"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int3 operator <<(Int3 left, Int3 right);
        [Native("<<"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int3 operator <<(Int3 left, int right);
        [Native(">>"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int3 operator >>(Int3 left, Int3 right);
        [Native(">>"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int3 operator >>(Int3 left, int right);
        [Hlsl("<"), Glsl("lessThan"), Msl("<")] public static extern Bool3 operator <(Int3 left, Int3 right);
        [Hlsl("<"), Glsl("lessThan($1, ivec3($2))"), Msl("($1 < int3($2))")] public static extern Bool3 operator <(Int3 left, int right);
        [Hlsl("<"), Glsl("lessThan(ivec3($1), $2)"), Msl("(int3($1) < $2)")] public static extern Bool3 operator <(int left, Int3 right);
        [Hlsl(">"), Glsl("greaterThan"), Msl(">")] public static extern Bool3 operator >(Int3 left, Int3 right);
        [Hlsl(">"), Glsl("greaterThan($1, ivec3($2))"), Msl("($1 > int3($2))")] public static extern Bool3 operator >(Int3 left, int right);
        [Hlsl(">"), Glsl("greaterThan(ivec3($1), $2)"), Msl("(int3($1) > $2)")] public static extern Bool3 operator >(int left, Int3 right);
        [Hlsl("<="), Glsl("lessThanEqual"), Msl("<=")] public static extern Bool3 operator <=(Int3 left, Int3 right);
        [Hlsl("<="), Glsl("lessThanEqual($1, ivec3($2))"), Msl("($1 <= int3($2))")] public static extern Bool3 operator <=(Int3 left, int right);
        [Hlsl("<="), Glsl("lessThanEqual(ivec3($1), $2)"), Msl("(int3($1) <= $2)")] public static extern Bool3 operator <=(int left, Int3 right);
        [Hlsl(">="), Glsl("greaterThanEqual"), Msl(">=")] public static extern Bool3 operator >=(Int3 left, Int3 right);
        [Hlsl(">="), Glsl("greaterThanEqual($1, ivec3($2))"), Msl("($1 >= int3($2))")] public static extern Bool3 operator >=(Int3 left, int right);
        [Hlsl(">="), Glsl("greaterThanEqual(ivec3($1), $2)"), Msl("(int3($1) >= $2)")] public static extern Bool3 operator >=(int left, Int3 right);
        [Hlsl("=="), Glsl("equal"), Msl("==")] public static extern Bool3 operator ==(Int3 left, Int3 right);
        [Hlsl("=="), Glsl("equal($1, ivec3($2))"), Msl("($1 == int3($2))")] public static extern Bool3 operator ==(Int3 left, int right);
        [Hlsl("=="), Glsl("equal(ivec3($1), $2)"), Msl("(int3($1) == $2)")] public static extern Bool3 operator ==(int left, Int3 right);
        [Hlsl("!="), Glsl("notEqual"), Msl("!=")] public static extern Bool3 operator !=(Int3 left, Int3 right);
        [Hlsl("!="), Glsl("notEqual($1, ivec3($2))"), Msl("($1 != int3($2))")] public static extern Bool3 operator !=(Int3 left, int right);
        [Hlsl("!="), Glsl("notEqual(ivec3($1), $2)"), Msl("(int3($1) != $2)")] public static extern Bool3 operator !=(int left, Int3 right);

        [Native("xx")] public extern Int2 XX { get; }
        [Native("xy")] public extern Int2 XY { get; set; }
        [Native("xz")] public extern Int2 XZ { get; set; }
        [Native("yx")] public extern Int2 YX { get; set; }
        [Native("yy")] public extern Int2 YY { get; }
        [Native("yz")] public extern Int2 YZ { get; set; }
        [Native("zx")] public extern Int2 ZX { get; set; }
        [Native("zy")] public extern Int2 ZY { get; set; }
        [Native("zz")] public extern Int2 ZZ { get; }
        [Native("xxx")] public extern Int3 XXX { get; }
        [Native("xxy")] public extern Int3 XXY { get; }
        [Native("xxz")] public extern Int3 XXZ { get; }
        [Native("xyx")] public extern Int3 XYX { get; }
        [Native("xyy")] public extern Int3 XYY { get; }
        [Native("xyz")] public extern Int3 XYZ { get; set; }
        [Native("xzx")] public extern Int3 XZX { get; }
        [Native("xzy")] public extern Int3 XZY { get; set; }
        [Native("xzz")] public extern Int3 XZZ { get; }
        [Native("yxx")] public extern Int3 YXX { get; }
        [Native("yxy")] public extern Int3 YXY { get; }
        [Native("yxz")] public extern Int3 YXZ { get; set; }
        [Native("yyx")] public extern Int3 YYX { get; }
        [Native("yyy")] public extern Int3 YYY { get; }
        [Native("yyz")] public extern Int3 YYZ { get; }
        [Native("yzx")] public extern Int3 YZX { get; set; }
        [Native("yzy")] public extern Int3 YZY { get; }
        [Native("yzz")] public extern Int3 YZZ { get; }
        [Native("zxx")] public extern Int3 ZXX { get; }
        [Native("zxy")] public extern Int3 ZXY { get; set; }
        [Native("zxz")] public extern Int3 ZXZ { get; }
        [Native("zyx")] public extern Int3 ZYX { get; set; }
        [Native("zyy")] public extern Int3 ZYY { get; }
        [Native("zyz")] public extern Int3 ZYZ { get; }
        [Native("zzx")] public extern Int3 ZZX { get; }
        [Native("zzy")] public extern Int3 ZZY { get; }
        [Native("zzz")] public extern Int3 ZZZ { get; }
        [Native("xxxx")] public extern Int4 XXXX { get; }
        [Native("xxxy")] public extern Int4 XXXY { get; }
        [Native("xxxz")] public extern Int4 XXXZ { get; }
        [Native("xxyx")] public extern Int4 XXYX { get; }
        [Native("xxyy")] public extern Int4 XXYY { get; }
        [Native("xxyz")] public extern Int4 XXYZ { get; }
        [Native("xxzx")] public extern Int4 XXZX { get; }
        [Native("xxzy")] public extern Int4 XXZY { get; }
        [Native("xxzz")] public extern Int4 XXZZ { get; }
        [Native("xyxx")] public extern Int4 XYXX { get; }
        [Native("xyxy")] public extern Int4 XYXY { get; }
        [Native("xyxz")] public extern Int4 XYXZ { get; }
        [Native("xyyx")] public extern Int4 XYYX { get; }
        [Native("xyyy")] public extern Int4 XYYY { get; }
        [Native("xyyz")] public extern Int4 XYYZ { get; }
        [Native("xyzx")] public extern Int4 XYZX { get; }
        [Native("xyzy")] public extern Int4 XYZY { get; }
        [Native("xyzz")] public extern Int4 XYZZ { get; }
        [Native("xzxx")] public extern Int4 XZXX { get; }
        [Native("xzxy")] public extern Int4 XZXY { get; }
        [Native("xzxz")] public extern Int4 XZXZ { get; }
        [Native("xzyx")] public extern Int4 XZYX { get; }
        [Native("xzyy")] public extern Int4 XZYY { get; }
        [Native("xzyz")] public extern Int4 XZYZ { get; }
        [Native("xzzx")] public extern Int4 XZZX { get; }
        [Native("xzzy")] public extern Int4 XZZY { get; }
        [Native("xzzz")] public extern Int4 XZZZ { get; }
        [Native("yxxx")] public extern Int4 YXXX { get; }
        [Native("yxxy")] public extern Int4 YXXY { get; }
        [Native("yxxz")] public extern Int4 YXXZ { get; }
        [Native("yxyx")] public extern Int4 YXYX { get; }
        [Native("yxyy")] public extern Int4 YXYY { get; }
        [Native("yxyz")] public extern Int4 YXYZ { get; }
        [Native("yxzx")] public extern Int4 YXZX { get; }
        [Native("yxzy")] public extern Int4 YXZY { get; }
        [Native("yxzz")] public extern Int4 YXZZ { get; }
        [Native("yyxx")] public extern Int4 YYXX { get; }
        [Native("yyxy")] public extern Int4 YYXY { get; }
        [Native("yyxz")] public extern Int4 YYXZ { get; }
        [Native("yyyx")] public extern Int4 YYYX { get; }
        [Native("yyyy")] public extern Int4 YYYY { get; }
        [Native("yyyz")] public extern Int4 YYYZ { get; }
        [Native("yyzx")] public extern Int4 YYZX { get; }
        [Native("yyzy")] public extern Int4 YYZY { get; }
        [Native("yyzz")] public extern Int4 YYZZ { get; }
        [Native("yzxx")] public extern Int4 YZXX { get; }
        [Native("yzxy")] public extern Int4 YZXY { get; }
        [Native("yzxz")] public extern Int4 YZXZ { get; }
        [Native("yzyx")] public extern Int4 YZYX { get; }
        [Native("yzyy")] public extern Int4 YZYY { get; }
        [Native("yzyz")] public extern Int4 YZYZ { get; }
        [Native("yzzx")] public extern Int4 YZZX { get; }
        [Native("yzzy")] public extern Int4 YZZY { get; }
        [Native("yzzz")] public extern Int4 YZZZ { get; }
        [Native("zxxx")] public extern Int4 ZXXX { get; }
        [Native("zxxy")] public extern Int4 ZXXY { get; }
        [Native("zxxz")] public extern Int4 ZXXZ { get; }
        [Native("zxyx")] public extern Int4 ZXYX { get; }
        [Native("zxyy")] public extern Int4 ZXYY { get; }
        [Native("zxyz")] public extern Int4 ZXYZ { get; }
        [Native("zxzx")] public extern Int4 ZXZX { get; }
        [Native("zxzy")] public extern Int4 ZXZY { get; }
        [Native("zxzz")] public extern Int4 ZXZZ { get; }
        [Native("zyxx")] public extern Int4 ZYXX { get; }
        [Native("zyxy")] public extern Int4 ZYXY { get; }
        [Native("zyxz")] public extern Int4 ZYXZ { get; }
        [Native("zyyx")] public extern Int4 ZYYX { get; }
        [Native("zyyy")] public extern Int4 ZYYY { get; }
        [Native("zyyz")] public extern Int4 ZYYZ { get; }
        [Native("zyzx")] public extern Int4 ZYZX { get; }
        [Native("zyzy")] public extern Int4 ZYZY { get; }
        [Native("zyzz")] public extern Int4 ZYZZ { get; }
        [Native("zzxx")] public extern Int4 ZZXX { get; }
        [Native("zzxy")] public extern Int4 ZZXY { get; }
        [Native("zzxz")] public extern Int4 ZZXZ { get; }
        [Native("zzyx")] public extern Int4 ZZYX { get; }
        [Native("zzyy")] public extern Int4 ZZYY { get; }
        [Native("zzyz")] public extern Int4 ZZYZ { get; }
        [Native("zzzx")] public extern Int4 ZZZX { get; }
        [Native("zzzy")] public extern Int4 ZZZY { get; }
        [Native("zzzz")] public extern Int4 ZZZZ { get; }
#else
        public Int3(int x, int y, int z) { X = x; Y = y; Z = z; }
        /// <summary>Every component is the value.</summary>
        public Int3(int value) { X = value; Y = value; Z = value; }
        public Int3(Int2 xy, int z) { X = xy.X; Y = xy.Y; Z = z; }
        public Int3(int x, Int2 yz) { X = x; Y = yz.X; Z = yz.Y; }

        public static explicit operator Int3(Float3 value) { return new Int3((int)value.X, (int)value.Y, (int)value.Z); }
        public static explicit operator Int3(UInt3 value) { return new Int3((int)value.X, (int)value.Y, (int)value.Z); }
        public static explicit operator Int3(Bool3 value) { return new Int3(value.X ? 1 : 0, value.Y ? 1 : 0, value.Z ? 1 : 0); }

        public int this[int index]
        {
            get { switch (index) { case 0: return X; case 1: return Y; case 2: return Z; default: throw new IndexOutOfRangeException(); } }
            set { switch (index) { case 0: X = value; break; case 1: Y = value; break; case 2: Z = value; break; default: throw new IndexOutOfRangeException(); } }
        }

        public static Int3 operator +(Int3 left, Int3 right) { return new Int3(left.X + right.X, left.Y + right.Y, left.Z + right.Z); }
        public static Int3 operator +(Int3 left, int right) { return new Int3(left.X + right, left.Y + right, left.Z + right); }
        public static Int3 operator +(int left, Int3 right) { return new Int3(left + right.X, left + right.Y, left + right.Z); }
        public static Int3 operator -(Int3 left, Int3 right) { return new Int3(left.X - right.X, left.Y - right.Y, left.Z - right.Z); }
        public static Int3 operator -(Int3 left, int right) { return new Int3(left.X - right, left.Y - right, left.Z - right); }
        public static Int3 operator -(int left, Int3 right) { return new Int3(left - right.X, left - right.Y, left - right.Z); }
        public static Int3 operator *(Int3 left, Int3 right) { return new Int3(left.X * right.X, left.Y * right.Y, left.Z * right.Z); }
        public static Int3 operator *(Int3 left, int right) { return new Int3(left.X * right, left.Y * right, left.Z * right); }
        public static Int3 operator *(int left, Int3 right) { return new Int3(left * right.X, left * right.Y, left * right.Z); }
        public static Int3 operator /(Int3 left, Int3 right) { return new Int3(left.X / right.X, left.Y / right.Y, left.Z / right.Z); }
        public static Int3 operator /(Int3 left, int right) { return new Int3(left.X / right, left.Y / right, left.Z / right); }
        public static Int3 operator /(int left, Int3 right) { return new Int3(left / right.X, left / right.Y, left / right.Z); }
        public static Int3 operator %(Int3 left, Int3 right) { return new Int3(left.X % right.X, left.Y % right.Y, left.Z % right.Z); }
        public static Int3 operator %(Int3 left, int right) { return new Int3(left.X % right, left.Y % right, left.Z % right); }
        public static Int3 operator %(int left, Int3 right) { return new Int3(left % right.X, left % right.Y, left % right.Z); }
        public static Int3 operator -(Int3 value) { return new Int3(-value.X, -value.Y, -value.Z); }
        public static Int3 operator &(Int3 left, Int3 right) { return new Int3(left.X & right.X, left.Y & right.Y, left.Z & right.Z); }
        public static Int3 operator &(Int3 left, int right) { return new Int3(left.X & right, left.Y & right, left.Z & right); }
        public static Int3 operator &(int left, Int3 right) { return new Int3(left & right.X, left & right.Y, left & right.Z); }
        public static Int3 operator |(Int3 left, Int3 right) { return new Int3(left.X | right.X, left.Y | right.Y, left.Z | right.Z); }
        public static Int3 operator |(Int3 left, int right) { return new Int3(left.X | right, left.Y | right, left.Z | right); }
        public static Int3 operator |(int left, Int3 right) { return new Int3(left | right.X, left | right.Y, left | right.Z); }
        public static Int3 operator ^(Int3 left, Int3 right) { return new Int3(left.X ^ right.X, left.Y ^ right.Y, left.Z ^ right.Z); }
        public static Int3 operator ^(Int3 left, int right) { return new Int3(left.X ^ right, left.Y ^ right, left.Z ^ right); }
        public static Int3 operator ^(int left, Int3 right) { return new Int3(left ^ right.X, left ^ right.Y, left ^ right.Z); }
        public static Int3 operator ~(Int3 value) { return new Int3(~value.X, ~value.Y, ~value.Z); }
        public static Int3 operator <<(Int3 left, Int3 right) { return new Int3(left.X << right.X, left.Y << right.Y, left.Z << right.Z); }
        public static Int3 operator <<(Int3 left, int right) { return new Int3(left.X << right, left.Y << right, left.Z << right); }
        public static Int3 operator >>(Int3 left, Int3 right) { return new Int3(left.X >> right.X, left.Y >> right.Y, left.Z >> right.Z); }
        public static Int3 operator >>(Int3 left, int right) { return new Int3(left.X >> right, left.Y >> right, left.Z >> right); }
        public static Bool3 operator <(Int3 left, Int3 right) { return new Bool3(left.X < right.X, left.Y < right.Y, left.Z < right.Z); }
        public static Bool3 operator <(Int3 left, int right) { return new Bool3(left.X < right, left.Y < right, left.Z < right); }
        public static Bool3 operator <(int left, Int3 right) { return new Bool3(left < right.X, left < right.Y, left < right.Z); }
        public static Bool3 operator >(Int3 left, Int3 right) { return new Bool3(left.X > right.X, left.Y > right.Y, left.Z > right.Z); }
        public static Bool3 operator >(Int3 left, int right) { return new Bool3(left.X > right, left.Y > right, left.Z > right); }
        public static Bool3 operator >(int left, Int3 right) { return new Bool3(left > right.X, left > right.Y, left > right.Z); }
        public static Bool3 operator <=(Int3 left, Int3 right) { return new Bool3(left.X <= right.X, left.Y <= right.Y, left.Z <= right.Z); }
        public static Bool3 operator <=(Int3 left, int right) { return new Bool3(left.X <= right, left.Y <= right, left.Z <= right); }
        public static Bool3 operator <=(int left, Int3 right) { return new Bool3(left <= right.X, left <= right.Y, left <= right.Z); }
        public static Bool3 operator >=(Int3 left, Int3 right) { return new Bool3(left.X >= right.X, left.Y >= right.Y, left.Z >= right.Z); }
        public static Bool3 operator >=(Int3 left, int right) { return new Bool3(left.X >= right, left.Y >= right, left.Z >= right); }
        public static Bool3 operator >=(int left, Int3 right) { return new Bool3(left >= right.X, left >= right.Y, left >= right.Z); }
        public static Bool3 operator ==(Int3 left, Int3 right) { return new Bool3(left.X == right.X, left.Y == right.Y, left.Z == right.Z); }
        public static Bool3 operator ==(Int3 left, int right) { return new Bool3(left.X == right, left.Y == right, left.Z == right); }
        public static Bool3 operator ==(int left, Int3 right) { return new Bool3(left == right.X, left == right.Y, left == right.Z); }
        public static Bool3 operator !=(Int3 left, Int3 right) { return new Bool3(left.X != right.X, left.Y != right.Y, left.Z != right.Z); }
        public static Bool3 operator !=(Int3 left, int right) { return new Bool3(left.X != right, left.Y != right, left.Z != right); }
        public static Bool3 operator !=(int left, Int3 right) { return new Bool3(left != right.X, left != right.Y, left != right.Z); }

        public Int2 XX { get { return new Int2(X, X); } }
        public Int2 XY { get { return new Int2(X, Y); } set { X = value.X; Y = value.Y; } }
        public Int2 XZ { get { return new Int2(X, Z); } set { X = value.X; Z = value.Y; } }
        public Int2 YX { get { return new Int2(Y, X); } set { Y = value.X; X = value.Y; } }
        public Int2 YY { get { return new Int2(Y, Y); } }
        public Int2 YZ { get { return new Int2(Y, Z); } set { Y = value.X; Z = value.Y; } }
        public Int2 ZX { get { return new Int2(Z, X); } set { Z = value.X; X = value.Y; } }
        public Int2 ZY { get { return new Int2(Z, Y); } set { Z = value.X; Y = value.Y; } }
        public Int2 ZZ { get { return new Int2(Z, Z); } }
        public Int3 XXX { get { return new Int3(X, X, X); } }
        public Int3 XXY { get { return new Int3(X, X, Y); } }
        public Int3 XXZ { get { return new Int3(X, X, Z); } }
        public Int3 XYX { get { return new Int3(X, Y, X); } }
        public Int3 XYY { get { return new Int3(X, Y, Y); } }
        public Int3 XYZ { get { return new Int3(X, Y, Z); } set { X = value.X; Y = value.Y; Z = value.Z; } }
        public Int3 XZX { get { return new Int3(X, Z, X); } }
        public Int3 XZY { get { return new Int3(X, Z, Y); } set { X = value.X; Z = value.Y; Y = value.Z; } }
        public Int3 XZZ { get { return new Int3(X, Z, Z); } }
        public Int3 YXX { get { return new Int3(Y, X, X); } }
        public Int3 YXY { get { return new Int3(Y, X, Y); } }
        public Int3 YXZ { get { return new Int3(Y, X, Z); } set { Y = value.X; X = value.Y; Z = value.Z; } }
        public Int3 YYX { get { return new Int3(Y, Y, X); } }
        public Int3 YYY { get { return new Int3(Y, Y, Y); } }
        public Int3 YYZ { get { return new Int3(Y, Y, Z); } }
        public Int3 YZX { get { return new Int3(Y, Z, X); } set { Y = value.X; Z = value.Y; X = value.Z; } }
        public Int3 YZY { get { return new Int3(Y, Z, Y); } }
        public Int3 YZZ { get { return new Int3(Y, Z, Z); } }
        public Int3 ZXX { get { return new Int3(Z, X, X); } }
        public Int3 ZXY { get { return new Int3(Z, X, Y); } set { Z = value.X; X = value.Y; Y = value.Z; } }
        public Int3 ZXZ { get { return new Int3(Z, X, Z); } }
        public Int3 ZYX { get { return new Int3(Z, Y, X); } set { Z = value.X; Y = value.Y; X = value.Z; } }
        public Int3 ZYY { get { return new Int3(Z, Y, Y); } }
        public Int3 ZYZ { get { return new Int3(Z, Y, Z); } }
        public Int3 ZZX { get { return new Int3(Z, Z, X); } }
        public Int3 ZZY { get { return new Int3(Z, Z, Y); } }
        public Int3 ZZZ { get { return new Int3(Z, Z, Z); } }
        public Int4 XXXX { get { return new Int4(X, X, X, X); } }
        public Int4 XXXY { get { return new Int4(X, X, X, Y); } }
        public Int4 XXXZ { get { return new Int4(X, X, X, Z); } }
        public Int4 XXYX { get { return new Int4(X, X, Y, X); } }
        public Int4 XXYY { get { return new Int4(X, X, Y, Y); } }
        public Int4 XXYZ { get { return new Int4(X, X, Y, Z); } }
        public Int4 XXZX { get { return new Int4(X, X, Z, X); } }
        public Int4 XXZY { get { return new Int4(X, X, Z, Y); } }
        public Int4 XXZZ { get { return new Int4(X, X, Z, Z); } }
        public Int4 XYXX { get { return new Int4(X, Y, X, X); } }
        public Int4 XYXY { get { return new Int4(X, Y, X, Y); } }
        public Int4 XYXZ { get { return new Int4(X, Y, X, Z); } }
        public Int4 XYYX { get { return new Int4(X, Y, Y, X); } }
        public Int4 XYYY { get { return new Int4(X, Y, Y, Y); } }
        public Int4 XYYZ { get { return new Int4(X, Y, Y, Z); } }
        public Int4 XYZX { get { return new Int4(X, Y, Z, X); } }
        public Int4 XYZY { get { return new Int4(X, Y, Z, Y); } }
        public Int4 XYZZ { get { return new Int4(X, Y, Z, Z); } }
        public Int4 XZXX { get { return new Int4(X, Z, X, X); } }
        public Int4 XZXY { get { return new Int4(X, Z, X, Y); } }
        public Int4 XZXZ { get { return new Int4(X, Z, X, Z); } }
        public Int4 XZYX { get { return new Int4(X, Z, Y, X); } }
        public Int4 XZYY { get { return new Int4(X, Z, Y, Y); } }
        public Int4 XZYZ { get { return new Int4(X, Z, Y, Z); } }
        public Int4 XZZX { get { return new Int4(X, Z, Z, X); } }
        public Int4 XZZY { get { return new Int4(X, Z, Z, Y); } }
        public Int4 XZZZ { get { return new Int4(X, Z, Z, Z); } }
        public Int4 YXXX { get { return new Int4(Y, X, X, X); } }
        public Int4 YXXY { get { return new Int4(Y, X, X, Y); } }
        public Int4 YXXZ { get { return new Int4(Y, X, X, Z); } }
        public Int4 YXYX { get { return new Int4(Y, X, Y, X); } }
        public Int4 YXYY { get { return new Int4(Y, X, Y, Y); } }
        public Int4 YXYZ { get { return new Int4(Y, X, Y, Z); } }
        public Int4 YXZX { get { return new Int4(Y, X, Z, X); } }
        public Int4 YXZY { get { return new Int4(Y, X, Z, Y); } }
        public Int4 YXZZ { get { return new Int4(Y, X, Z, Z); } }
        public Int4 YYXX { get { return new Int4(Y, Y, X, X); } }
        public Int4 YYXY { get { return new Int4(Y, Y, X, Y); } }
        public Int4 YYXZ { get { return new Int4(Y, Y, X, Z); } }
        public Int4 YYYX { get { return new Int4(Y, Y, Y, X); } }
        public Int4 YYYY { get { return new Int4(Y, Y, Y, Y); } }
        public Int4 YYYZ { get { return new Int4(Y, Y, Y, Z); } }
        public Int4 YYZX { get { return new Int4(Y, Y, Z, X); } }
        public Int4 YYZY { get { return new Int4(Y, Y, Z, Y); } }
        public Int4 YYZZ { get { return new Int4(Y, Y, Z, Z); } }
        public Int4 YZXX { get { return new Int4(Y, Z, X, X); } }
        public Int4 YZXY { get { return new Int4(Y, Z, X, Y); } }
        public Int4 YZXZ { get { return new Int4(Y, Z, X, Z); } }
        public Int4 YZYX { get { return new Int4(Y, Z, Y, X); } }
        public Int4 YZYY { get { return new Int4(Y, Z, Y, Y); } }
        public Int4 YZYZ { get { return new Int4(Y, Z, Y, Z); } }
        public Int4 YZZX { get { return new Int4(Y, Z, Z, X); } }
        public Int4 YZZY { get { return new Int4(Y, Z, Z, Y); } }
        public Int4 YZZZ { get { return new Int4(Y, Z, Z, Z); } }
        public Int4 ZXXX { get { return new Int4(Z, X, X, X); } }
        public Int4 ZXXY { get { return new Int4(Z, X, X, Y); } }
        public Int4 ZXXZ { get { return new Int4(Z, X, X, Z); } }
        public Int4 ZXYX { get { return new Int4(Z, X, Y, X); } }
        public Int4 ZXYY { get { return new Int4(Z, X, Y, Y); } }
        public Int4 ZXYZ { get { return new Int4(Z, X, Y, Z); } }
        public Int4 ZXZX { get { return new Int4(Z, X, Z, X); } }
        public Int4 ZXZY { get { return new Int4(Z, X, Z, Y); } }
        public Int4 ZXZZ { get { return new Int4(Z, X, Z, Z); } }
        public Int4 ZYXX { get { return new Int4(Z, Y, X, X); } }
        public Int4 ZYXY { get { return new Int4(Z, Y, X, Y); } }
        public Int4 ZYXZ { get { return new Int4(Z, Y, X, Z); } }
        public Int4 ZYYX { get { return new Int4(Z, Y, Y, X); } }
        public Int4 ZYYY { get { return new Int4(Z, Y, Y, Y); } }
        public Int4 ZYYZ { get { return new Int4(Z, Y, Y, Z); } }
        public Int4 ZYZX { get { return new Int4(Z, Y, Z, X); } }
        public Int4 ZYZY { get { return new Int4(Z, Y, Z, Y); } }
        public Int4 ZYZZ { get { return new Int4(Z, Y, Z, Z); } }
        public Int4 ZZXX { get { return new Int4(Z, Z, X, X); } }
        public Int4 ZZXY { get { return new Int4(Z, Z, X, Y); } }
        public Int4 ZZXZ { get { return new Int4(Z, Z, X, Z); } }
        public Int4 ZZYX { get { return new Int4(Z, Z, Y, X); } }
        public Int4 ZZYY { get { return new Int4(Z, Z, Y, Y); } }
        public Int4 ZZYZ { get { return new Int4(Z, Z, Y, Z); } }
        public Int4 ZZZX { get { return new Int4(Z, Z, Z, X); } }
        public Int4 ZZZY { get { return new Int4(Z, Z, Z, Y); } }
        public Int4 ZZZZ { get { return new Int4(Z, Z, Z, Z); } }
#endif
    }

    /// <summary>4 values of the type int: in HLSL and in MSL the type int4, in GLSL ivec4.</summary>
    [Hlsl("int4"), Glsl("ivec4"), Msl("int4")]
    public struct Int4
    {
        [Native("x")] public int X;
        [Native("y")] public int Y;
        [Native("z")] public int Z;
        [Native("w")] public int W;

#if CS2X_SHADER
        [Hlsl("int4"), Glsl("ivec4"), Msl("int4")] public extern Int4(int x, int y, int z, int w);
        /// <summary>Every component is the value.</summary>
        [Hlsl("(int4)"), Glsl("ivec4"), Msl("int4")] public extern Int4(int value);
        [Hlsl("int4"), Glsl("ivec4"), Msl("int4")] public extern Int4(Int3 xyz, int w);
        [Hlsl("int4"), Glsl("ivec4"), Msl("int4")] public extern Int4(int x, Int3 yzw);
        [Hlsl("int4"), Glsl("ivec4"), Msl("int4")] public extern Int4(Int2 xy, Int2 zw);
        [Hlsl("int4"), Glsl("ivec4"), Msl("int4")] public extern Int4(Int2 xy, int z, int w);
        [Hlsl("int4"), Glsl("ivec4"), Msl("int4")] public extern Int4(int x, Int2 yz, int w);
        [Hlsl("int4"), Glsl("ivec4"), Msl("int4")] public extern Int4(int x, int y, Int2 zw);

        [Hlsl("(int4)"), Glsl("ivec4"), Msl("int4")] public static extern explicit operator Int4(Float4 value);
        [Hlsl("(int4)"), Glsl("ivec4"), Msl("int4"), ShaderModel(4, 0)] public static extern explicit operator Int4(UInt4 value);
        [Hlsl("(int4)"), Glsl("ivec4"), Msl("select(int4(0), int4(1), $1)")] public static extern explicit operator Int4(Bool4 value);

        [Native("[]")] public extern int this[int index] { get; set; }

        [Native("+")] public static extern Int4 operator +(Int4 left, Int4 right);
        [Native("+")] public static extern Int4 operator +(Int4 left, int right);
        [Native("+")] public static extern Int4 operator +(int left, Int4 right);
        [Native("-")] public static extern Int4 operator -(Int4 left, Int4 right);
        [Native("-")] public static extern Int4 operator -(Int4 left, int right);
        [Native("-")] public static extern Int4 operator -(int left, Int4 right);
        [Native("*")] public static extern Int4 operator *(Int4 left, Int4 right);
        [Native("*")] public static extern Int4 operator *(Int4 left, int right);
        [Native("*")] public static extern Int4 operator *(int left, Int4 right);
        [Native("/")] public static extern Int4 operator /(Int4 left, Int4 right);
        [Native("/")] public static extern Int4 operator /(Int4 left, int right);
        [Native("/")] public static extern Int4 operator /(int left, Int4 right);
        [Hlsl("%"), Glsl("($1 - $2 * ($1 / $2))"), Msl("($1 - $2 * ($1 / $2))")] public static extern Int4 operator %(Int4 left, Int4 right);
        [Hlsl("%"), Glsl("($1 - $2 * ($1 / $2))"), Msl("($1 - $2 * ($1 / $2))")] public static extern Int4 operator %(Int4 left, int right);
        [Hlsl("%"), Glsl("($1 - $2 * ($1 / $2))"), Msl("($1 - $2 * ($1 / $2))")] public static extern Int4 operator %(int left, Int4 right);
        [Native("-")] public static extern Int4 operator -(Int4 value);
        [Native("&"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int4 operator &(Int4 left, Int4 right);
        [Native("&"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int4 operator &(Int4 left, int right);
        [Native("&"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int4 operator &(int left, Int4 right);
        [Native("|"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int4 operator |(Int4 left, Int4 right);
        [Native("|"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int4 operator |(Int4 left, int right);
        [Native("|"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int4 operator |(int left, Int4 right);
        [Native("^"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int4 operator ^(Int4 left, Int4 right);
        [Native("^"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int4 operator ^(Int4 left, int right);
        [Native("^"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int4 operator ^(int left, Int4 right);
        [Native("~"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int4 operator ~(Int4 value);
        [Native("<<"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int4 operator <<(Int4 left, Int4 right);
        [Native("<<"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int4 operator <<(Int4 left, int right);
        [Native(">>"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int4 operator >>(Int4 left, Int4 right);
        [Native(">>"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int4 operator >>(Int4 left, int right);
        [Hlsl("<"), Glsl("lessThan"), Msl("<")] public static extern Bool4 operator <(Int4 left, Int4 right);
        [Hlsl("<"), Glsl("lessThan($1, ivec4($2))"), Msl("($1 < int4($2))")] public static extern Bool4 operator <(Int4 left, int right);
        [Hlsl("<"), Glsl("lessThan(ivec4($1), $2)"), Msl("(int4($1) < $2)")] public static extern Bool4 operator <(int left, Int4 right);
        [Hlsl(">"), Glsl("greaterThan"), Msl(">")] public static extern Bool4 operator >(Int4 left, Int4 right);
        [Hlsl(">"), Glsl("greaterThan($1, ivec4($2))"), Msl("($1 > int4($2))")] public static extern Bool4 operator >(Int4 left, int right);
        [Hlsl(">"), Glsl("greaterThan(ivec4($1), $2)"), Msl("(int4($1) > $2)")] public static extern Bool4 operator >(int left, Int4 right);
        [Hlsl("<="), Glsl("lessThanEqual"), Msl("<=")] public static extern Bool4 operator <=(Int4 left, Int4 right);
        [Hlsl("<="), Glsl("lessThanEqual($1, ivec4($2))"), Msl("($1 <= int4($2))")] public static extern Bool4 operator <=(Int4 left, int right);
        [Hlsl("<="), Glsl("lessThanEqual(ivec4($1), $2)"), Msl("(int4($1) <= $2)")] public static extern Bool4 operator <=(int left, Int4 right);
        [Hlsl(">="), Glsl("greaterThanEqual"), Msl(">=")] public static extern Bool4 operator >=(Int4 left, Int4 right);
        [Hlsl(">="), Glsl("greaterThanEqual($1, ivec4($2))"), Msl("($1 >= int4($2))")] public static extern Bool4 operator >=(Int4 left, int right);
        [Hlsl(">="), Glsl("greaterThanEqual(ivec4($1), $2)"), Msl("(int4($1) >= $2)")] public static extern Bool4 operator >=(int left, Int4 right);
        [Hlsl("=="), Glsl("equal"), Msl("==")] public static extern Bool4 operator ==(Int4 left, Int4 right);
        [Hlsl("=="), Glsl("equal($1, ivec4($2))"), Msl("($1 == int4($2))")] public static extern Bool4 operator ==(Int4 left, int right);
        [Hlsl("=="), Glsl("equal(ivec4($1), $2)"), Msl("(int4($1) == $2)")] public static extern Bool4 operator ==(int left, Int4 right);
        [Hlsl("!="), Glsl("notEqual"), Msl("!=")] public static extern Bool4 operator !=(Int4 left, Int4 right);
        [Hlsl("!="), Glsl("notEqual($1, ivec4($2))"), Msl("($1 != int4($2))")] public static extern Bool4 operator !=(Int4 left, int right);
        [Hlsl("!="), Glsl("notEqual(ivec4($1), $2)"), Msl("(int4($1) != $2)")] public static extern Bool4 operator !=(int left, Int4 right);

        [Native("xx")] public extern Int2 XX { get; }
        [Native("xy")] public extern Int2 XY { get; set; }
        [Native("xz")] public extern Int2 XZ { get; set; }
        [Native("xw")] public extern Int2 XW { get; set; }
        [Native("yx")] public extern Int2 YX { get; set; }
        [Native("yy")] public extern Int2 YY { get; }
        [Native("yz")] public extern Int2 YZ { get; set; }
        [Native("yw")] public extern Int2 YW { get; set; }
        [Native("zx")] public extern Int2 ZX { get; set; }
        [Native("zy")] public extern Int2 ZY { get; set; }
        [Native("zz")] public extern Int2 ZZ { get; }
        [Native("zw")] public extern Int2 ZW { get; set; }
        [Native("wx")] public extern Int2 WX { get; set; }
        [Native("wy")] public extern Int2 WY { get; set; }
        [Native("wz")] public extern Int2 WZ { get; set; }
        [Native("ww")] public extern Int2 WW { get; }
        [Native("xxx")] public extern Int3 XXX { get; }
        [Native("xxy")] public extern Int3 XXY { get; }
        [Native("xxz")] public extern Int3 XXZ { get; }
        [Native("xxw")] public extern Int3 XXW { get; }
        [Native("xyx")] public extern Int3 XYX { get; }
        [Native("xyy")] public extern Int3 XYY { get; }
        [Native("xyz")] public extern Int3 XYZ { get; set; }
        [Native("xyw")] public extern Int3 XYW { get; set; }
        [Native("xzx")] public extern Int3 XZX { get; }
        [Native("xzy")] public extern Int3 XZY { get; set; }
        [Native("xzz")] public extern Int3 XZZ { get; }
        [Native("xzw")] public extern Int3 XZW { get; set; }
        [Native("xwx")] public extern Int3 XWX { get; }
        [Native("xwy")] public extern Int3 XWY { get; set; }
        [Native("xwz")] public extern Int3 XWZ { get; set; }
        [Native("xww")] public extern Int3 XWW { get; }
        [Native("yxx")] public extern Int3 YXX { get; }
        [Native("yxy")] public extern Int3 YXY { get; }
        [Native("yxz")] public extern Int3 YXZ { get; set; }
        [Native("yxw")] public extern Int3 YXW { get; set; }
        [Native("yyx")] public extern Int3 YYX { get; }
        [Native("yyy")] public extern Int3 YYY { get; }
        [Native("yyz")] public extern Int3 YYZ { get; }
        [Native("yyw")] public extern Int3 YYW { get; }
        [Native("yzx")] public extern Int3 YZX { get; set; }
        [Native("yzy")] public extern Int3 YZY { get; }
        [Native("yzz")] public extern Int3 YZZ { get; }
        [Native("yzw")] public extern Int3 YZW { get; set; }
        [Native("ywx")] public extern Int3 YWX { get; set; }
        [Native("ywy")] public extern Int3 YWY { get; }
        [Native("ywz")] public extern Int3 YWZ { get; set; }
        [Native("yww")] public extern Int3 YWW { get; }
        [Native("zxx")] public extern Int3 ZXX { get; }
        [Native("zxy")] public extern Int3 ZXY { get; set; }
        [Native("zxz")] public extern Int3 ZXZ { get; }
        [Native("zxw")] public extern Int3 ZXW { get; set; }
        [Native("zyx")] public extern Int3 ZYX { get; set; }
        [Native("zyy")] public extern Int3 ZYY { get; }
        [Native("zyz")] public extern Int3 ZYZ { get; }
        [Native("zyw")] public extern Int3 ZYW { get; set; }
        [Native("zzx")] public extern Int3 ZZX { get; }
        [Native("zzy")] public extern Int3 ZZY { get; }
        [Native("zzz")] public extern Int3 ZZZ { get; }
        [Native("zzw")] public extern Int3 ZZW { get; }
        [Native("zwx")] public extern Int3 ZWX { get; set; }
        [Native("zwy")] public extern Int3 ZWY { get; set; }
        [Native("zwz")] public extern Int3 ZWZ { get; }
        [Native("zww")] public extern Int3 ZWW { get; }
        [Native("wxx")] public extern Int3 WXX { get; }
        [Native("wxy")] public extern Int3 WXY { get; set; }
        [Native("wxz")] public extern Int3 WXZ { get; set; }
        [Native("wxw")] public extern Int3 WXW { get; }
        [Native("wyx")] public extern Int3 WYX { get; set; }
        [Native("wyy")] public extern Int3 WYY { get; }
        [Native("wyz")] public extern Int3 WYZ { get; set; }
        [Native("wyw")] public extern Int3 WYW { get; }
        [Native("wzx")] public extern Int3 WZX { get; set; }
        [Native("wzy")] public extern Int3 WZY { get; set; }
        [Native("wzz")] public extern Int3 WZZ { get; }
        [Native("wzw")] public extern Int3 WZW { get; }
        [Native("wwx")] public extern Int3 WWX { get; }
        [Native("wwy")] public extern Int3 WWY { get; }
        [Native("wwz")] public extern Int3 WWZ { get; }
        [Native("www")] public extern Int3 WWW { get; }
        [Native("xxxx")] public extern Int4 XXXX { get; }
        [Native("xxxy")] public extern Int4 XXXY { get; }
        [Native("xxxz")] public extern Int4 XXXZ { get; }
        [Native("xxxw")] public extern Int4 XXXW { get; }
        [Native("xxyx")] public extern Int4 XXYX { get; }
        [Native("xxyy")] public extern Int4 XXYY { get; }
        [Native("xxyz")] public extern Int4 XXYZ { get; }
        [Native("xxyw")] public extern Int4 XXYW { get; }
        [Native("xxzx")] public extern Int4 XXZX { get; }
        [Native("xxzy")] public extern Int4 XXZY { get; }
        [Native("xxzz")] public extern Int4 XXZZ { get; }
        [Native("xxzw")] public extern Int4 XXZW { get; }
        [Native("xxwx")] public extern Int4 XXWX { get; }
        [Native("xxwy")] public extern Int4 XXWY { get; }
        [Native("xxwz")] public extern Int4 XXWZ { get; }
        [Native("xxww")] public extern Int4 XXWW { get; }
        [Native("xyxx")] public extern Int4 XYXX { get; }
        [Native("xyxy")] public extern Int4 XYXY { get; }
        [Native("xyxz")] public extern Int4 XYXZ { get; }
        [Native("xyxw")] public extern Int4 XYXW { get; }
        [Native("xyyx")] public extern Int4 XYYX { get; }
        [Native("xyyy")] public extern Int4 XYYY { get; }
        [Native("xyyz")] public extern Int4 XYYZ { get; }
        [Native("xyyw")] public extern Int4 XYYW { get; }
        [Native("xyzx")] public extern Int4 XYZX { get; }
        [Native("xyzy")] public extern Int4 XYZY { get; }
        [Native("xyzz")] public extern Int4 XYZZ { get; }
        [Native("xyzw")] public extern Int4 XYZW { get; set; }
        [Native("xywx")] public extern Int4 XYWX { get; }
        [Native("xywy")] public extern Int4 XYWY { get; }
        [Native("xywz")] public extern Int4 XYWZ { get; set; }
        [Native("xyww")] public extern Int4 XYWW { get; }
        [Native("xzxx")] public extern Int4 XZXX { get; }
        [Native("xzxy")] public extern Int4 XZXY { get; }
        [Native("xzxz")] public extern Int4 XZXZ { get; }
        [Native("xzxw")] public extern Int4 XZXW { get; }
        [Native("xzyx")] public extern Int4 XZYX { get; }
        [Native("xzyy")] public extern Int4 XZYY { get; }
        [Native("xzyz")] public extern Int4 XZYZ { get; }
        [Native("xzyw")] public extern Int4 XZYW { get; set; }
        [Native("xzzx")] public extern Int4 XZZX { get; }
        [Native("xzzy")] public extern Int4 XZZY { get; }
        [Native("xzzz")] public extern Int4 XZZZ { get; }
        [Native("xzzw")] public extern Int4 XZZW { get; }
        [Native("xzwx")] public extern Int4 XZWX { get; }
        [Native("xzwy")] public extern Int4 XZWY { get; set; }
        [Native("xzwz")] public extern Int4 XZWZ { get; }
        [Native("xzww")] public extern Int4 XZWW { get; }
        [Native("xwxx")] public extern Int4 XWXX { get; }
        [Native("xwxy")] public extern Int4 XWXY { get; }
        [Native("xwxz")] public extern Int4 XWXZ { get; }
        [Native("xwxw")] public extern Int4 XWXW { get; }
        [Native("xwyx")] public extern Int4 XWYX { get; }
        [Native("xwyy")] public extern Int4 XWYY { get; }
        [Native("xwyz")] public extern Int4 XWYZ { get; set; }
        [Native("xwyw")] public extern Int4 XWYW { get; }
        [Native("xwzx")] public extern Int4 XWZX { get; }
        [Native("xwzy")] public extern Int4 XWZY { get; set; }
        [Native("xwzz")] public extern Int4 XWZZ { get; }
        [Native("xwzw")] public extern Int4 XWZW { get; }
        [Native("xwwx")] public extern Int4 XWWX { get; }
        [Native("xwwy")] public extern Int4 XWWY { get; }
        [Native("xwwz")] public extern Int4 XWWZ { get; }
        [Native("xwww")] public extern Int4 XWWW { get; }
        [Native("yxxx")] public extern Int4 YXXX { get; }
        [Native("yxxy")] public extern Int4 YXXY { get; }
        [Native("yxxz")] public extern Int4 YXXZ { get; }
        [Native("yxxw")] public extern Int4 YXXW { get; }
        [Native("yxyx")] public extern Int4 YXYX { get; }
        [Native("yxyy")] public extern Int4 YXYY { get; }
        [Native("yxyz")] public extern Int4 YXYZ { get; }
        [Native("yxyw")] public extern Int4 YXYW { get; }
        [Native("yxzx")] public extern Int4 YXZX { get; }
        [Native("yxzy")] public extern Int4 YXZY { get; }
        [Native("yxzz")] public extern Int4 YXZZ { get; }
        [Native("yxzw")] public extern Int4 YXZW { get; set; }
        [Native("yxwx")] public extern Int4 YXWX { get; }
        [Native("yxwy")] public extern Int4 YXWY { get; }
        [Native("yxwz")] public extern Int4 YXWZ { get; set; }
        [Native("yxww")] public extern Int4 YXWW { get; }
        [Native("yyxx")] public extern Int4 YYXX { get; }
        [Native("yyxy")] public extern Int4 YYXY { get; }
        [Native("yyxz")] public extern Int4 YYXZ { get; }
        [Native("yyxw")] public extern Int4 YYXW { get; }
        [Native("yyyx")] public extern Int4 YYYX { get; }
        [Native("yyyy")] public extern Int4 YYYY { get; }
        [Native("yyyz")] public extern Int4 YYYZ { get; }
        [Native("yyyw")] public extern Int4 YYYW { get; }
        [Native("yyzx")] public extern Int4 YYZX { get; }
        [Native("yyzy")] public extern Int4 YYZY { get; }
        [Native("yyzz")] public extern Int4 YYZZ { get; }
        [Native("yyzw")] public extern Int4 YYZW { get; }
        [Native("yywx")] public extern Int4 YYWX { get; }
        [Native("yywy")] public extern Int4 YYWY { get; }
        [Native("yywz")] public extern Int4 YYWZ { get; }
        [Native("yyww")] public extern Int4 YYWW { get; }
        [Native("yzxx")] public extern Int4 YZXX { get; }
        [Native("yzxy")] public extern Int4 YZXY { get; }
        [Native("yzxz")] public extern Int4 YZXZ { get; }
        [Native("yzxw")] public extern Int4 YZXW { get; set; }
        [Native("yzyx")] public extern Int4 YZYX { get; }
        [Native("yzyy")] public extern Int4 YZYY { get; }
        [Native("yzyz")] public extern Int4 YZYZ { get; }
        [Native("yzyw")] public extern Int4 YZYW { get; }
        [Native("yzzx")] public extern Int4 YZZX { get; }
        [Native("yzzy")] public extern Int4 YZZY { get; }
        [Native("yzzz")] public extern Int4 YZZZ { get; }
        [Native("yzzw")] public extern Int4 YZZW { get; }
        [Native("yzwx")] public extern Int4 YZWX { get; set; }
        [Native("yzwy")] public extern Int4 YZWY { get; }
        [Native("yzwz")] public extern Int4 YZWZ { get; }
        [Native("yzww")] public extern Int4 YZWW { get; }
        [Native("ywxx")] public extern Int4 YWXX { get; }
        [Native("ywxy")] public extern Int4 YWXY { get; }
        [Native("ywxz")] public extern Int4 YWXZ { get; set; }
        [Native("ywxw")] public extern Int4 YWXW { get; }
        [Native("ywyx")] public extern Int4 YWYX { get; }
        [Native("ywyy")] public extern Int4 YWYY { get; }
        [Native("ywyz")] public extern Int4 YWYZ { get; }
        [Native("ywyw")] public extern Int4 YWYW { get; }
        [Native("ywzx")] public extern Int4 YWZX { get; set; }
        [Native("ywzy")] public extern Int4 YWZY { get; }
        [Native("ywzz")] public extern Int4 YWZZ { get; }
        [Native("ywzw")] public extern Int4 YWZW { get; }
        [Native("ywwx")] public extern Int4 YWWX { get; }
        [Native("ywwy")] public extern Int4 YWWY { get; }
        [Native("ywwz")] public extern Int4 YWWZ { get; }
        [Native("ywww")] public extern Int4 YWWW { get; }
        [Native("zxxx")] public extern Int4 ZXXX { get; }
        [Native("zxxy")] public extern Int4 ZXXY { get; }
        [Native("zxxz")] public extern Int4 ZXXZ { get; }
        [Native("zxxw")] public extern Int4 ZXXW { get; }
        [Native("zxyx")] public extern Int4 ZXYX { get; }
        [Native("zxyy")] public extern Int4 ZXYY { get; }
        [Native("zxyz")] public extern Int4 ZXYZ { get; }
        [Native("zxyw")] public extern Int4 ZXYW { get; set; }
        [Native("zxzx")] public extern Int4 ZXZX { get; }
        [Native("zxzy")] public extern Int4 ZXZY { get; }
        [Native("zxzz")] public extern Int4 ZXZZ { get; }
        [Native("zxzw")] public extern Int4 ZXZW { get; }
        [Native("zxwx")] public extern Int4 ZXWX { get; }
        [Native("zxwy")] public extern Int4 ZXWY { get; set; }
        [Native("zxwz")] public extern Int4 ZXWZ { get; }
        [Native("zxww")] public extern Int4 ZXWW { get; }
        [Native("zyxx")] public extern Int4 ZYXX { get; }
        [Native("zyxy")] public extern Int4 ZYXY { get; }
        [Native("zyxz")] public extern Int4 ZYXZ { get; }
        [Native("zyxw")] public extern Int4 ZYXW { get; set; }
        [Native("zyyx")] public extern Int4 ZYYX { get; }
        [Native("zyyy")] public extern Int4 ZYYY { get; }
        [Native("zyyz")] public extern Int4 ZYYZ { get; }
        [Native("zyyw")] public extern Int4 ZYYW { get; }
        [Native("zyzx")] public extern Int4 ZYZX { get; }
        [Native("zyzy")] public extern Int4 ZYZY { get; }
        [Native("zyzz")] public extern Int4 ZYZZ { get; }
        [Native("zyzw")] public extern Int4 ZYZW { get; }
        [Native("zywx")] public extern Int4 ZYWX { get; set; }
        [Native("zywy")] public extern Int4 ZYWY { get; }
        [Native("zywz")] public extern Int4 ZYWZ { get; }
        [Native("zyww")] public extern Int4 ZYWW { get; }
        [Native("zzxx")] public extern Int4 ZZXX { get; }
        [Native("zzxy")] public extern Int4 ZZXY { get; }
        [Native("zzxz")] public extern Int4 ZZXZ { get; }
        [Native("zzxw")] public extern Int4 ZZXW { get; }
        [Native("zzyx")] public extern Int4 ZZYX { get; }
        [Native("zzyy")] public extern Int4 ZZYY { get; }
        [Native("zzyz")] public extern Int4 ZZYZ { get; }
        [Native("zzyw")] public extern Int4 ZZYW { get; }
        [Native("zzzx")] public extern Int4 ZZZX { get; }
        [Native("zzzy")] public extern Int4 ZZZY { get; }
        [Native("zzzz")] public extern Int4 ZZZZ { get; }
        [Native("zzzw")] public extern Int4 ZZZW { get; }
        [Native("zzwx")] public extern Int4 ZZWX { get; }
        [Native("zzwy")] public extern Int4 ZZWY { get; }
        [Native("zzwz")] public extern Int4 ZZWZ { get; }
        [Native("zzww")] public extern Int4 ZZWW { get; }
        [Native("zwxx")] public extern Int4 ZWXX { get; }
        [Native("zwxy")] public extern Int4 ZWXY { get; set; }
        [Native("zwxz")] public extern Int4 ZWXZ { get; }
        [Native("zwxw")] public extern Int4 ZWXW { get; }
        [Native("zwyx")] public extern Int4 ZWYX { get; set; }
        [Native("zwyy")] public extern Int4 ZWYY { get; }
        [Native("zwyz")] public extern Int4 ZWYZ { get; }
        [Native("zwyw")] public extern Int4 ZWYW { get; }
        [Native("zwzx")] public extern Int4 ZWZX { get; }
        [Native("zwzy")] public extern Int4 ZWZY { get; }
        [Native("zwzz")] public extern Int4 ZWZZ { get; }
        [Native("zwzw")] public extern Int4 ZWZW { get; }
        [Native("zwwx")] public extern Int4 ZWWX { get; }
        [Native("zwwy")] public extern Int4 ZWWY { get; }
        [Native("zwwz")] public extern Int4 ZWWZ { get; }
        [Native("zwww")] public extern Int4 ZWWW { get; }
        [Native("wxxx")] public extern Int4 WXXX { get; }
        [Native("wxxy")] public extern Int4 WXXY { get; }
        [Native("wxxz")] public extern Int4 WXXZ { get; }
        [Native("wxxw")] public extern Int4 WXXW { get; }
        [Native("wxyx")] public extern Int4 WXYX { get; }
        [Native("wxyy")] public extern Int4 WXYY { get; }
        [Native("wxyz")] public extern Int4 WXYZ { get; set; }
        [Native("wxyw")] public extern Int4 WXYW { get; }
        [Native("wxzx")] public extern Int4 WXZX { get; }
        [Native("wxzy")] public extern Int4 WXZY { get; set; }
        [Native("wxzz")] public extern Int4 WXZZ { get; }
        [Native("wxzw")] public extern Int4 WXZW { get; }
        [Native("wxwx")] public extern Int4 WXWX { get; }
        [Native("wxwy")] public extern Int4 WXWY { get; }
        [Native("wxwz")] public extern Int4 WXWZ { get; }
        [Native("wxww")] public extern Int4 WXWW { get; }
        [Native("wyxx")] public extern Int4 WYXX { get; }
        [Native("wyxy")] public extern Int4 WYXY { get; }
        [Native("wyxz")] public extern Int4 WYXZ { get; set; }
        [Native("wyxw")] public extern Int4 WYXW { get; }
        [Native("wyyx")] public extern Int4 WYYX { get; }
        [Native("wyyy")] public extern Int4 WYYY { get; }
        [Native("wyyz")] public extern Int4 WYYZ { get; }
        [Native("wyyw")] public extern Int4 WYYW { get; }
        [Native("wyzx")] public extern Int4 WYZX { get; set; }
        [Native("wyzy")] public extern Int4 WYZY { get; }
        [Native("wyzz")] public extern Int4 WYZZ { get; }
        [Native("wyzw")] public extern Int4 WYZW { get; }
        [Native("wywx")] public extern Int4 WYWX { get; }
        [Native("wywy")] public extern Int4 WYWY { get; }
        [Native("wywz")] public extern Int4 WYWZ { get; }
        [Native("wyww")] public extern Int4 WYWW { get; }
        [Native("wzxx")] public extern Int4 WZXX { get; }
        [Native("wzxy")] public extern Int4 WZXY { get; set; }
        [Native("wzxz")] public extern Int4 WZXZ { get; }
        [Native("wzxw")] public extern Int4 WZXW { get; }
        [Native("wzyx")] public extern Int4 WZYX { get; set; }
        [Native("wzyy")] public extern Int4 WZYY { get; }
        [Native("wzyz")] public extern Int4 WZYZ { get; }
        [Native("wzyw")] public extern Int4 WZYW { get; }
        [Native("wzzx")] public extern Int4 WZZX { get; }
        [Native("wzzy")] public extern Int4 WZZY { get; }
        [Native("wzzz")] public extern Int4 WZZZ { get; }
        [Native("wzzw")] public extern Int4 WZZW { get; }
        [Native("wzwx")] public extern Int4 WZWX { get; }
        [Native("wzwy")] public extern Int4 WZWY { get; }
        [Native("wzwz")] public extern Int4 WZWZ { get; }
        [Native("wzww")] public extern Int4 WZWW { get; }
        [Native("wwxx")] public extern Int4 WWXX { get; }
        [Native("wwxy")] public extern Int4 WWXY { get; }
        [Native("wwxz")] public extern Int4 WWXZ { get; }
        [Native("wwxw")] public extern Int4 WWXW { get; }
        [Native("wwyx")] public extern Int4 WWYX { get; }
        [Native("wwyy")] public extern Int4 WWYY { get; }
        [Native("wwyz")] public extern Int4 WWYZ { get; }
        [Native("wwyw")] public extern Int4 WWYW { get; }
        [Native("wwzx")] public extern Int4 WWZX { get; }
        [Native("wwzy")] public extern Int4 WWZY { get; }
        [Native("wwzz")] public extern Int4 WWZZ { get; }
        [Native("wwzw")] public extern Int4 WWZW { get; }
        [Native("wwwx")] public extern Int4 WWWX { get; }
        [Native("wwwy")] public extern Int4 WWWY { get; }
        [Native("wwwz")] public extern Int4 WWWZ { get; }
        [Native("wwww")] public extern Int4 WWWW { get; }
#else
        public Int4(int x, int y, int z, int w) { X = x; Y = y; Z = z; W = w; }
        /// <summary>Every component is the value.</summary>
        public Int4(int value) { X = value; Y = value; Z = value; W = value; }
        public Int4(Int3 xyz, int w) { X = xyz.X; Y = xyz.Y; Z = xyz.Z; W = w; }
        public Int4(int x, Int3 yzw) { X = x; Y = yzw.X; Z = yzw.Y; W = yzw.Z; }
        public Int4(Int2 xy, Int2 zw) { X = xy.X; Y = xy.Y; Z = zw.X; W = zw.Y; }
        public Int4(Int2 xy, int z, int w) { X = xy.X; Y = xy.Y; Z = z; W = w; }
        public Int4(int x, Int2 yz, int w) { X = x; Y = yz.X; Z = yz.Y; W = w; }
        public Int4(int x, int y, Int2 zw) { X = x; Y = y; Z = zw.X; W = zw.Y; }

        public static explicit operator Int4(Float4 value) { return new Int4((int)value.X, (int)value.Y, (int)value.Z, (int)value.W); }
        public static explicit operator Int4(UInt4 value) { return new Int4((int)value.X, (int)value.Y, (int)value.Z, (int)value.W); }
        public static explicit operator Int4(Bool4 value) { return new Int4(value.X ? 1 : 0, value.Y ? 1 : 0, value.Z ? 1 : 0, value.W ? 1 : 0); }

        public int this[int index]
        {
            get { switch (index) { case 0: return X; case 1: return Y; case 2: return Z; case 3: return W; default: throw new IndexOutOfRangeException(); } }
            set { switch (index) { case 0: X = value; break; case 1: Y = value; break; case 2: Z = value; break; case 3: W = value; break; default: throw new IndexOutOfRangeException(); } }
        }

        public static Int4 operator +(Int4 left, Int4 right) { return new Int4(left.X + right.X, left.Y + right.Y, left.Z + right.Z, left.W + right.W); }
        public static Int4 operator +(Int4 left, int right) { return new Int4(left.X + right, left.Y + right, left.Z + right, left.W + right); }
        public static Int4 operator +(int left, Int4 right) { return new Int4(left + right.X, left + right.Y, left + right.Z, left + right.W); }
        public static Int4 operator -(Int4 left, Int4 right) { return new Int4(left.X - right.X, left.Y - right.Y, left.Z - right.Z, left.W - right.W); }
        public static Int4 operator -(Int4 left, int right) { return new Int4(left.X - right, left.Y - right, left.Z - right, left.W - right); }
        public static Int4 operator -(int left, Int4 right) { return new Int4(left - right.X, left - right.Y, left - right.Z, left - right.W); }
        public static Int4 operator *(Int4 left, Int4 right) { return new Int4(left.X * right.X, left.Y * right.Y, left.Z * right.Z, left.W * right.W); }
        public static Int4 operator *(Int4 left, int right) { return new Int4(left.X * right, left.Y * right, left.Z * right, left.W * right); }
        public static Int4 operator *(int left, Int4 right) { return new Int4(left * right.X, left * right.Y, left * right.Z, left * right.W); }
        public static Int4 operator /(Int4 left, Int4 right) { return new Int4(left.X / right.X, left.Y / right.Y, left.Z / right.Z, left.W / right.W); }
        public static Int4 operator /(Int4 left, int right) { return new Int4(left.X / right, left.Y / right, left.Z / right, left.W / right); }
        public static Int4 operator /(int left, Int4 right) { return new Int4(left / right.X, left / right.Y, left / right.Z, left / right.W); }
        public static Int4 operator %(Int4 left, Int4 right) { return new Int4(left.X % right.X, left.Y % right.Y, left.Z % right.Z, left.W % right.W); }
        public static Int4 operator %(Int4 left, int right) { return new Int4(left.X % right, left.Y % right, left.Z % right, left.W % right); }
        public static Int4 operator %(int left, Int4 right) { return new Int4(left % right.X, left % right.Y, left % right.Z, left % right.W); }
        public static Int4 operator -(Int4 value) { return new Int4(-value.X, -value.Y, -value.Z, -value.W); }
        public static Int4 operator &(Int4 left, Int4 right) { return new Int4(left.X & right.X, left.Y & right.Y, left.Z & right.Z, left.W & right.W); }
        public static Int4 operator &(Int4 left, int right) { return new Int4(left.X & right, left.Y & right, left.Z & right, left.W & right); }
        public static Int4 operator &(int left, Int4 right) { return new Int4(left & right.X, left & right.Y, left & right.Z, left & right.W); }
        public static Int4 operator |(Int4 left, Int4 right) { return new Int4(left.X | right.X, left.Y | right.Y, left.Z | right.Z, left.W | right.W); }
        public static Int4 operator |(Int4 left, int right) { return new Int4(left.X | right, left.Y | right, left.Z | right, left.W | right); }
        public static Int4 operator |(int left, Int4 right) { return new Int4(left | right.X, left | right.Y, left | right.Z, left | right.W); }
        public static Int4 operator ^(Int4 left, Int4 right) { return new Int4(left.X ^ right.X, left.Y ^ right.Y, left.Z ^ right.Z, left.W ^ right.W); }
        public static Int4 operator ^(Int4 left, int right) { return new Int4(left.X ^ right, left.Y ^ right, left.Z ^ right, left.W ^ right); }
        public static Int4 operator ^(int left, Int4 right) { return new Int4(left ^ right.X, left ^ right.Y, left ^ right.Z, left ^ right.W); }
        public static Int4 operator ~(Int4 value) { return new Int4(~value.X, ~value.Y, ~value.Z, ~value.W); }
        public static Int4 operator <<(Int4 left, Int4 right) { return new Int4(left.X << right.X, left.Y << right.Y, left.Z << right.Z, left.W << right.W); }
        public static Int4 operator <<(Int4 left, int right) { return new Int4(left.X << right, left.Y << right, left.Z << right, left.W << right); }
        public static Int4 operator >>(Int4 left, Int4 right) { return new Int4(left.X >> right.X, left.Y >> right.Y, left.Z >> right.Z, left.W >> right.W); }
        public static Int4 operator >>(Int4 left, int right) { return new Int4(left.X >> right, left.Y >> right, left.Z >> right, left.W >> right); }
        public static Bool4 operator <(Int4 left, Int4 right) { return new Bool4(left.X < right.X, left.Y < right.Y, left.Z < right.Z, left.W < right.W); }
        public static Bool4 operator <(Int4 left, int right) { return new Bool4(left.X < right, left.Y < right, left.Z < right, left.W < right); }
        public static Bool4 operator <(int left, Int4 right) { return new Bool4(left < right.X, left < right.Y, left < right.Z, left < right.W); }
        public static Bool4 operator >(Int4 left, Int4 right) { return new Bool4(left.X > right.X, left.Y > right.Y, left.Z > right.Z, left.W > right.W); }
        public static Bool4 operator >(Int4 left, int right) { return new Bool4(left.X > right, left.Y > right, left.Z > right, left.W > right); }
        public static Bool4 operator >(int left, Int4 right) { return new Bool4(left > right.X, left > right.Y, left > right.Z, left > right.W); }
        public static Bool4 operator <=(Int4 left, Int4 right) { return new Bool4(left.X <= right.X, left.Y <= right.Y, left.Z <= right.Z, left.W <= right.W); }
        public static Bool4 operator <=(Int4 left, int right) { return new Bool4(left.X <= right, left.Y <= right, left.Z <= right, left.W <= right); }
        public static Bool4 operator <=(int left, Int4 right) { return new Bool4(left <= right.X, left <= right.Y, left <= right.Z, left <= right.W); }
        public static Bool4 operator >=(Int4 left, Int4 right) { return new Bool4(left.X >= right.X, left.Y >= right.Y, left.Z >= right.Z, left.W >= right.W); }
        public static Bool4 operator >=(Int4 left, int right) { return new Bool4(left.X >= right, left.Y >= right, left.Z >= right, left.W >= right); }
        public static Bool4 operator >=(int left, Int4 right) { return new Bool4(left >= right.X, left >= right.Y, left >= right.Z, left >= right.W); }
        public static Bool4 operator ==(Int4 left, Int4 right) { return new Bool4(left.X == right.X, left.Y == right.Y, left.Z == right.Z, left.W == right.W); }
        public static Bool4 operator ==(Int4 left, int right) { return new Bool4(left.X == right, left.Y == right, left.Z == right, left.W == right); }
        public static Bool4 operator ==(int left, Int4 right) { return new Bool4(left == right.X, left == right.Y, left == right.Z, left == right.W); }
        public static Bool4 operator !=(Int4 left, Int4 right) { return new Bool4(left.X != right.X, left.Y != right.Y, left.Z != right.Z, left.W != right.W); }
        public static Bool4 operator !=(Int4 left, int right) { return new Bool4(left.X != right, left.Y != right, left.Z != right, left.W != right); }
        public static Bool4 operator !=(int left, Int4 right) { return new Bool4(left != right.X, left != right.Y, left != right.Z, left != right.W); }

        public Int2 XX { get { return new Int2(X, X); } }
        public Int2 XY { get { return new Int2(X, Y); } set { X = value.X; Y = value.Y; } }
        public Int2 XZ { get { return new Int2(X, Z); } set { X = value.X; Z = value.Y; } }
        public Int2 XW { get { return new Int2(X, W); } set { X = value.X; W = value.Y; } }
        public Int2 YX { get { return new Int2(Y, X); } set { Y = value.X; X = value.Y; } }
        public Int2 YY { get { return new Int2(Y, Y); } }
        public Int2 YZ { get { return new Int2(Y, Z); } set { Y = value.X; Z = value.Y; } }
        public Int2 YW { get { return new Int2(Y, W); } set { Y = value.X; W = value.Y; } }
        public Int2 ZX { get { return new Int2(Z, X); } set { Z = value.X; X = value.Y; } }
        public Int2 ZY { get { return new Int2(Z, Y); } set { Z = value.X; Y = value.Y; } }
        public Int2 ZZ { get { return new Int2(Z, Z); } }
        public Int2 ZW { get { return new Int2(Z, W); } set { Z = value.X; W = value.Y; } }
        public Int2 WX { get { return new Int2(W, X); } set { W = value.X; X = value.Y; } }
        public Int2 WY { get { return new Int2(W, Y); } set { W = value.X; Y = value.Y; } }
        public Int2 WZ { get { return new Int2(W, Z); } set { W = value.X; Z = value.Y; } }
        public Int2 WW { get { return new Int2(W, W); } }
        public Int3 XXX { get { return new Int3(X, X, X); } }
        public Int3 XXY { get { return new Int3(X, X, Y); } }
        public Int3 XXZ { get { return new Int3(X, X, Z); } }
        public Int3 XXW { get { return new Int3(X, X, W); } }
        public Int3 XYX { get { return new Int3(X, Y, X); } }
        public Int3 XYY { get { return new Int3(X, Y, Y); } }
        public Int3 XYZ { get { return new Int3(X, Y, Z); } set { X = value.X; Y = value.Y; Z = value.Z; } }
        public Int3 XYW { get { return new Int3(X, Y, W); } set { X = value.X; Y = value.Y; W = value.Z; } }
        public Int3 XZX { get { return new Int3(X, Z, X); } }
        public Int3 XZY { get { return new Int3(X, Z, Y); } set { X = value.X; Z = value.Y; Y = value.Z; } }
        public Int3 XZZ { get { return new Int3(X, Z, Z); } }
        public Int3 XZW { get { return new Int3(X, Z, W); } set { X = value.X; Z = value.Y; W = value.Z; } }
        public Int3 XWX { get { return new Int3(X, W, X); } }
        public Int3 XWY { get { return new Int3(X, W, Y); } set { X = value.X; W = value.Y; Y = value.Z; } }
        public Int3 XWZ { get { return new Int3(X, W, Z); } set { X = value.X; W = value.Y; Z = value.Z; } }
        public Int3 XWW { get { return new Int3(X, W, W); } }
        public Int3 YXX { get { return new Int3(Y, X, X); } }
        public Int3 YXY { get { return new Int3(Y, X, Y); } }
        public Int3 YXZ { get { return new Int3(Y, X, Z); } set { Y = value.X; X = value.Y; Z = value.Z; } }
        public Int3 YXW { get { return new Int3(Y, X, W); } set { Y = value.X; X = value.Y; W = value.Z; } }
        public Int3 YYX { get { return new Int3(Y, Y, X); } }
        public Int3 YYY { get { return new Int3(Y, Y, Y); } }
        public Int3 YYZ { get { return new Int3(Y, Y, Z); } }
        public Int3 YYW { get { return new Int3(Y, Y, W); } }
        public Int3 YZX { get { return new Int3(Y, Z, X); } set { Y = value.X; Z = value.Y; X = value.Z; } }
        public Int3 YZY { get { return new Int3(Y, Z, Y); } }
        public Int3 YZZ { get { return new Int3(Y, Z, Z); } }
        public Int3 YZW { get { return new Int3(Y, Z, W); } set { Y = value.X; Z = value.Y; W = value.Z; } }
        public Int3 YWX { get { return new Int3(Y, W, X); } set { Y = value.X; W = value.Y; X = value.Z; } }
        public Int3 YWY { get { return new Int3(Y, W, Y); } }
        public Int3 YWZ { get { return new Int3(Y, W, Z); } set { Y = value.X; W = value.Y; Z = value.Z; } }
        public Int3 YWW { get { return new Int3(Y, W, W); } }
        public Int3 ZXX { get { return new Int3(Z, X, X); } }
        public Int3 ZXY { get { return new Int3(Z, X, Y); } set { Z = value.X; X = value.Y; Y = value.Z; } }
        public Int3 ZXZ { get { return new Int3(Z, X, Z); } }
        public Int3 ZXW { get { return new Int3(Z, X, W); } set { Z = value.X; X = value.Y; W = value.Z; } }
        public Int3 ZYX { get { return new Int3(Z, Y, X); } set { Z = value.X; Y = value.Y; X = value.Z; } }
        public Int3 ZYY { get { return new Int3(Z, Y, Y); } }
        public Int3 ZYZ { get { return new Int3(Z, Y, Z); } }
        public Int3 ZYW { get { return new Int3(Z, Y, W); } set { Z = value.X; Y = value.Y; W = value.Z; } }
        public Int3 ZZX { get { return new Int3(Z, Z, X); } }
        public Int3 ZZY { get { return new Int3(Z, Z, Y); } }
        public Int3 ZZZ { get { return new Int3(Z, Z, Z); } }
        public Int3 ZZW { get { return new Int3(Z, Z, W); } }
        public Int3 ZWX { get { return new Int3(Z, W, X); } set { Z = value.X; W = value.Y; X = value.Z; } }
        public Int3 ZWY { get { return new Int3(Z, W, Y); } set { Z = value.X; W = value.Y; Y = value.Z; } }
        public Int3 ZWZ { get { return new Int3(Z, W, Z); } }
        public Int3 ZWW { get { return new Int3(Z, W, W); } }
        public Int3 WXX { get { return new Int3(W, X, X); } }
        public Int3 WXY { get { return new Int3(W, X, Y); } set { W = value.X; X = value.Y; Y = value.Z; } }
        public Int3 WXZ { get { return new Int3(W, X, Z); } set { W = value.X; X = value.Y; Z = value.Z; } }
        public Int3 WXW { get { return new Int3(W, X, W); } }
        public Int3 WYX { get { return new Int3(W, Y, X); } set { W = value.X; Y = value.Y; X = value.Z; } }
        public Int3 WYY { get { return new Int3(W, Y, Y); } }
        public Int3 WYZ { get { return new Int3(W, Y, Z); } set { W = value.X; Y = value.Y; Z = value.Z; } }
        public Int3 WYW { get { return new Int3(W, Y, W); } }
        public Int3 WZX { get { return new Int3(W, Z, X); } set { W = value.X; Z = value.Y; X = value.Z; } }
        public Int3 WZY { get { return new Int3(W, Z, Y); } set { W = value.X; Z = value.Y; Y = value.Z; } }
        public Int3 WZZ { get { return new Int3(W, Z, Z); } }
        public Int3 WZW { get { return new Int3(W, Z, W); } }
        public Int3 WWX { get { return new Int3(W, W, X); } }
        public Int3 WWY { get { return new Int3(W, W, Y); } }
        public Int3 WWZ { get { return new Int3(W, W, Z); } }
        public Int3 WWW { get { return new Int3(W, W, W); } }
        public Int4 XXXX { get { return new Int4(X, X, X, X); } }
        public Int4 XXXY { get { return new Int4(X, X, X, Y); } }
        public Int4 XXXZ { get { return new Int4(X, X, X, Z); } }
        public Int4 XXXW { get { return new Int4(X, X, X, W); } }
        public Int4 XXYX { get { return new Int4(X, X, Y, X); } }
        public Int4 XXYY { get { return new Int4(X, X, Y, Y); } }
        public Int4 XXYZ { get { return new Int4(X, X, Y, Z); } }
        public Int4 XXYW { get { return new Int4(X, X, Y, W); } }
        public Int4 XXZX { get { return new Int4(X, X, Z, X); } }
        public Int4 XXZY { get { return new Int4(X, X, Z, Y); } }
        public Int4 XXZZ { get { return new Int4(X, X, Z, Z); } }
        public Int4 XXZW { get { return new Int4(X, X, Z, W); } }
        public Int4 XXWX { get { return new Int4(X, X, W, X); } }
        public Int4 XXWY { get { return new Int4(X, X, W, Y); } }
        public Int4 XXWZ { get { return new Int4(X, X, W, Z); } }
        public Int4 XXWW { get { return new Int4(X, X, W, W); } }
        public Int4 XYXX { get { return new Int4(X, Y, X, X); } }
        public Int4 XYXY { get { return new Int4(X, Y, X, Y); } }
        public Int4 XYXZ { get { return new Int4(X, Y, X, Z); } }
        public Int4 XYXW { get { return new Int4(X, Y, X, W); } }
        public Int4 XYYX { get { return new Int4(X, Y, Y, X); } }
        public Int4 XYYY { get { return new Int4(X, Y, Y, Y); } }
        public Int4 XYYZ { get { return new Int4(X, Y, Y, Z); } }
        public Int4 XYYW { get { return new Int4(X, Y, Y, W); } }
        public Int4 XYZX { get { return new Int4(X, Y, Z, X); } }
        public Int4 XYZY { get { return new Int4(X, Y, Z, Y); } }
        public Int4 XYZZ { get { return new Int4(X, Y, Z, Z); } }
        public Int4 XYZW { get { return new Int4(X, Y, Z, W); } set { X = value.X; Y = value.Y; Z = value.Z; W = value.W; } }
        public Int4 XYWX { get { return new Int4(X, Y, W, X); } }
        public Int4 XYWY { get { return new Int4(X, Y, W, Y); } }
        public Int4 XYWZ { get { return new Int4(X, Y, W, Z); } set { X = value.X; Y = value.Y; W = value.Z; Z = value.W; } }
        public Int4 XYWW { get { return new Int4(X, Y, W, W); } }
        public Int4 XZXX { get { return new Int4(X, Z, X, X); } }
        public Int4 XZXY { get { return new Int4(X, Z, X, Y); } }
        public Int4 XZXZ { get { return new Int4(X, Z, X, Z); } }
        public Int4 XZXW { get { return new Int4(X, Z, X, W); } }
        public Int4 XZYX { get { return new Int4(X, Z, Y, X); } }
        public Int4 XZYY { get { return new Int4(X, Z, Y, Y); } }
        public Int4 XZYZ { get { return new Int4(X, Z, Y, Z); } }
        public Int4 XZYW { get { return new Int4(X, Z, Y, W); } set { X = value.X; Z = value.Y; Y = value.Z; W = value.W; } }
        public Int4 XZZX { get { return new Int4(X, Z, Z, X); } }
        public Int4 XZZY { get { return new Int4(X, Z, Z, Y); } }
        public Int4 XZZZ { get { return new Int4(X, Z, Z, Z); } }
        public Int4 XZZW { get { return new Int4(X, Z, Z, W); } }
        public Int4 XZWX { get { return new Int4(X, Z, W, X); } }
        public Int4 XZWY { get { return new Int4(X, Z, W, Y); } set { X = value.X; Z = value.Y; W = value.Z; Y = value.W; } }
        public Int4 XZWZ { get { return new Int4(X, Z, W, Z); } }
        public Int4 XZWW { get { return new Int4(X, Z, W, W); } }
        public Int4 XWXX { get { return new Int4(X, W, X, X); } }
        public Int4 XWXY { get { return new Int4(X, W, X, Y); } }
        public Int4 XWXZ { get { return new Int4(X, W, X, Z); } }
        public Int4 XWXW { get { return new Int4(X, W, X, W); } }
        public Int4 XWYX { get { return new Int4(X, W, Y, X); } }
        public Int4 XWYY { get { return new Int4(X, W, Y, Y); } }
        public Int4 XWYZ { get { return new Int4(X, W, Y, Z); } set { X = value.X; W = value.Y; Y = value.Z; Z = value.W; } }
        public Int4 XWYW { get { return new Int4(X, W, Y, W); } }
        public Int4 XWZX { get { return new Int4(X, W, Z, X); } }
        public Int4 XWZY { get { return new Int4(X, W, Z, Y); } set { X = value.X; W = value.Y; Z = value.Z; Y = value.W; } }
        public Int4 XWZZ { get { return new Int4(X, W, Z, Z); } }
        public Int4 XWZW { get { return new Int4(X, W, Z, W); } }
        public Int4 XWWX { get { return new Int4(X, W, W, X); } }
        public Int4 XWWY { get { return new Int4(X, W, W, Y); } }
        public Int4 XWWZ { get { return new Int4(X, W, W, Z); } }
        public Int4 XWWW { get { return new Int4(X, W, W, W); } }
        public Int4 YXXX { get { return new Int4(Y, X, X, X); } }
        public Int4 YXXY { get { return new Int4(Y, X, X, Y); } }
        public Int4 YXXZ { get { return new Int4(Y, X, X, Z); } }
        public Int4 YXXW { get { return new Int4(Y, X, X, W); } }
        public Int4 YXYX { get { return new Int4(Y, X, Y, X); } }
        public Int4 YXYY { get { return new Int4(Y, X, Y, Y); } }
        public Int4 YXYZ { get { return new Int4(Y, X, Y, Z); } }
        public Int4 YXYW { get { return new Int4(Y, X, Y, W); } }
        public Int4 YXZX { get { return new Int4(Y, X, Z, X); } }
        public Int4 YXZY { get { return new Int4(Y, X, Z, Y); } }
        public Int4 YXZZ { get { return new Int4(Y, X, Z, Z); } }
        public Int4 YXZW { get { return new Int4(Y, X, Z, W); } set { Y = value.X; X = value.Y; Z = value.Z; W = value.W; } }
        public Int4 YXWX { get { return new Int4(Y, X, W, X); } }
        public Int4 YXWY { get { return new Int4(Y, X, W, Y); } }
        public Int4 YXWZ { get { return new Int4(Y, X, W, Z); } set { Y = value.X; X = value.Y; W = value.Z; Z = value.W; } }
        public Int4 YXWW { get { return new Int4(Y, X, W, W); } }
        public Int4 YYXX { get { return new Int4(Y, Y, X, X); } }
        public Int4 YYXY { get { return new Int4(Y, Y, X, Y); } }
        public Int4 YYXZ { get { return new Int4(Y, Y, X, Z); } }
        public Int4 YYXW { get { return new Int4(Y, Y, X, W); } }
        public Int4 YYYX { get { return new Int4(Y, Y, Y, X); } }
        public Int4 YYYY { get { return new Int4(Y, Y, Y, Y); } }
        public Int4 YYYZ { get { return new Int4(Y, Y, Y, Z); } }
        public Int4 YYYW { get { return new Int4(Y, Y, Y, W); } }
        public Int4 YYZX { get { return new Int4(Y, Y, Z, X); } }
        public Int4 YYZY { get { return new Int4(Y, Y, Z, Y); } }
        public Int4 YYZZ { get { return new Int4(Y, Y, Z, Z); } }
        public Int4 YYZW { get { return new Int4(Y, Y, Z, W); } }
        public Int4 YYWX { get { return new Int4(Y, Y, W, X); } }
        public Int4 YYWY { get { return new Int4(Y, Y, W, Y); } }
        public Int4 YYWZ { get { return new Int4(Y, Y, W, Z); } }
        public Int4 YYWW { get { return new Int4(Y, Y, W, W); } }
        public Int4 YZXX { get { return new Int4(Y, Z, X, X); } }
        public Int4 YZXY { get { return new Int4(Y, Z, X, Y); } }
        public Int4 YZXZ { get { return new Int4(Y, Z, X, Z); } }
        public Int4 YZXW { get { return new Int4(Y, Z, X, W); } set { Y = value.X; Z = value.Y; X = value.Z; W = value.W; } }
        public Int4 YZYX { get { return new Int4(Y, Z, Y, X); } }
        public Int4 YZYY { get { return new Int4(Y, Z, Y, Y); } }
        public Int4 YZYZ { get { return new Int4(Y, Z, Y, Z); } }
        public Int4 YZYW { get { return new Int4(Y, Z, Y, W); } }
        public Int4 YZZX { get { return new Int4(Y, Z, Z, X); } }
        public Int4 YZZY { get { return new Int4(Y, Z, Z, Y); } }
        public Int4 YZZZ { get { return new Int4(Y, Z, Z, Z); } }
        public Int4 YZZW { get { return new Int4(Y, Z, Z, W); } }
        public Int4 YZWX { get { return new Int4(Y, Z, W, X); } set { Y = value.X; Z = value.Y; W = value.Z; X = value.W; } }
        public Int4 YZWY { get { return new Int4(Y, Z, W, Y); } }
        public Int4 YZWZ { get { return new Int4(Y, Z, W, Z); } }
        public Int4 YZWW { get { return new Int4(Y, Z, W, W); } }
        public Int4 YWXX { get { return new Int4(Y, W, X, X); } }
        public Int4 YWXY { get { return new Int4(Y, W, X, Y); } }
        public Int4 YWXZ { get { return new Int4(Y, W, X, Z); } set { Y = value.X; W = value.Y; X = value.Z; Z = value.W; } }
        public Int4 YWXW { get { return new Int4(Y, W, X, W); } }
        public Int4 YWYX { get { return new Int4(Y, W, Y, X); } }
        public Int4 YWYY { get { return new Int4(Y, W, Y, Y); } }
        public Int4 YWYZ { get { return new Int4(Y, W, Y, Z); } }
        public Int4 YWYW { get { return new Int4(Y, W, Y, W); } }
        public Int4 YWZX { get { return new Int4(Y, W, Z, X); } set { Y = value.X; W = value.Y; Z = value.Z; X = value.W; } }
        public Int4 YWZY { get { return new Int4(Y, W, Z, Y); } }
        public Int4 YWZZ { get { return new Int4(Y, W, Z, Z); } }
        public Int4 YWZW { get { return new Int4(Y, W, Z, W); } }
        public Int4 YWWX { get { return new Int4(Y, W, W, X); } }
        public Int4 YWWY { get { return new Int4(Y, W, W, Y); } }
        public Int4 YWWZ { get { return new Int4(Y, W, W, Z); } }
        public Int4 YWWW { get { return new Int4(Y, W, W, W); } }
        public Int4 ZXXX { get { return new Int4(Z, X, X, X); } }
        public Int4 ZXXY { get { return new Int4(Z, X, X, Y); } }
        public Int4 ZXXZ { get { return new Int4(Z, X, X, Z); } }
        public Int4 ZXXW { get { return new Int4(Z, X, X, W); } }
        public Int4 ZXYX { get { return new Int4(Z, X, Y, X); } }
        public Int4 ZXYY { get { return new Int4(Z, X, Y, Y); } }
        public Int4 ZXYZ { get { return new Int4(Z, X, Y, Z); } }
        public Int4 ZXYW { get { return new Int4(Z, X, Y, W); } set { Z = value.X; X = value.Y; Y = value.Z; W = value.W; } }
        public Int4 ZXZX { get { return new Int4(Z, X, Z, X); } }
        public Int4 ZXZY { get { return new Int4(Z, X, Z, Y); } }
        public Int4 ZXZZ { get { return new Int4(Z, X, Z, Z); } }
        public Int4 ZXZW { get { return new Int4(Z, X, Z, W); } }
        public Int4 ZXWX { get { return new Int4(Z, X, W, X); } }
        public Int4 ZXWY { get { return new Int4(Z, X, W, Y); } set { Z = value.X; X = value.Y; W = value.Z; Y = value.W; } }
        public Int4 ZXWZ { get { return new Int4(Z, X, W, Z); } }
        public Int4 ZXWW { get { return new Int4(Z, X, W, W); } }
        public Int4 ZYXX { get { return new Int4(Z, Y, X, X); } }
        public Int4 ZYXY { get { return new Int4(Z, Y, X, Y); } }
        public Int4 ZYXZ { get { return new Int4(Z, Y, X, Z); } }
        public Int4 ZYXW { get { return new Int4(Z, Y, X, W); } set { Z = value.X; Y = value.Y; X = value.Z; W = value.W; } }
        public Int4 ZYYX { get { return new Int4(Z, Y, Y, X); } }
        public Int4 ZYYY { get { return new Int4(Z, Y, Y, Y); } }
        public Int4 ZYYZ { get { return new Int4(Z, Y, Y, Z); } }
        public Int4 ZYYW { get { return new Int4(Z, Y, Y, W); } }
        public Int4 ZYZX { get { return new Int4(Z, Y, Z, X); } }
        public Int4 ZYZY { get { return new Int4(Z, Y, Z, Y); } }
        public Int4 ZYZZ { get { return new Int4(Z, Y, Z, Z); } }
        public Int4 ZYZW { get { return new Int4(Z, Y, Z, W); } }
        public Int4 ZYWX { get { return new Int4(Z, Y, W, X); } set { Z = value.X; Y = value.Y; W = value.Z; X = value.W; } }
        public Int4 ZYWY { get { return new Int4(Z, Y, W, Y); } }
        public Int4 ZYWZ { get { return new Int4(Z, Y, W, Z); } }
        public Int4 ZYWW { get { return new Int4(Z, Y, W, W); } }
        public Int4 ZZXX { get { return new Int4(Z, Z, X, X); } }
        public Int4 ZZXY { get { return new Int4(Z, Z, X, Y); } }
        public Int4 ZZXZ { get { return new Int4(Z, Z, X, Z); } }
        public Int4 ZZXW { get { return new Int4(Z, Z, X, W); } }
        public Int4 ZZYX { get { return new Int4(Z, Z, Y, X); } }
        public Int4 ZZYY { get { return new Int4(Z, Z, Y, Y); } }
        public Int4 ZZYZ { get { return new Int4(Z, Z, Y, Z); } }
        public Int4 ZZYW { get { return new Int4(Z, Z, Y, W); } }
        public Int4 ZZZX { get { return new Int4(Z, Z, Z, X); } }
        public Int4 ZZZY { get { return new Int4(Z, Z, Z, Y); } }
        public Int4 ZZZZ { get { return new Int4(Z, Z, Z, Z); } }
        public Int4 ZZZW { get { return new Int4(Z, Z, Z, W); } }
        public Int4 ZZWX { get { return new Int4(Z, Z, W, X); } }
        public Int4 ZZWY { get { return new Int4(Z, Z, W, Y); } }
        public Int4 ZZWZ { get { return new Int4(Z, Z, W, Z); } }
        public Int4 ZZWW { get { return new Int4(Z, Z, W, W); } }
        public Int4 ZWXX { get { return new Int4(Z, W, X, X); } }
        public Int4 ZWXY { get { return new Int4(Z, W, X, Y); } set { Z = value.X; W = value.Y; X = value.Z; Y = value.W; } }
        public Int4 ZWXZ { get { return new Int4(Z, W, X, Z); } }
        public Int4 ZWXW { get { return new Int4(Z, W, X, W); } }
        public Int4 ZWYX { get { return new Int4(Z, W, Y, X); } set { Z = value.X; W = value.Y; Y = value.Z; X = value.W; } }
        public Int4 ZWYY { get { return new Int4(Z, W, Y, Y); } }
        public Int4 ZWYZ { get { return new Int4(Z, W, Y, Z); } }
        public Int4 ZWYW { get { return new Int4(Z, W, Y, W); } }
        public Int4 ZWZX { get { return new Int4(Z, W, Z, X); } }
        public Int4 ZWZY { get { return new Int4(Z, W, Z, Y); } }
        public Int4 ZWZZ { get { return new Int4(Z, W, Z, Z); } }
        public Int4 ZWZW { get { return new Int4(Z, W, Z, W); } }
        public Int4 ZWWX { get { return new Int4(Z, W, W, X); } }
        public Int4 ZWWY { get { return new Int4(Z, W, W, Y); } }
        public Int4 ZWWZ { get { return new Int4(Z, W, W, Z); } }
        public Int4 ZWWW { get { return new Int4(Z, W, W, W); } }
        public Int4 WXXX { get { return new Int4(W, X, X, X); } }
        public Int4 WXXY { get { return new Int4(W, X, X, Y); } }
        public Int4 WXXZ { get { return new Int4(W, X, X, Z); } }
        public Int4 WXXW { get { return new Int4(W, X, X, W); } }
        public Int4 WXYX { get { return new Int4(W, X, Y, X); } }
        public Int4 WXYY { get { return new Int4(W, X, Y, Y); } }
        public Int4 WXYZ { get { return new Int4(W, X, Y, Z); } set { W = value.X; X = value.Y; Y = value.Z; Z = value.W; } }
        public Int4 WXYW { get { return new Int4(W, X, Y, W); } }
        public Int4 WXZX { get { return new Int4(W, X, Z, X); } }
        public Int4 WXZY { get { return new Int4(W, X, Z, Y); } set { W = value.X; X = value.Y; Z = value.Z; Y = value.W; } }
        public Int4 WXZZ { get { return new Int4(W, X, Z, Z); } }
        public Int4 WXZW { get { return new Int4(W, X, Z, W); } }
        public Int4 WXWX { get { return new Int4(W, X, W, X); } }
        public Int4 WXWY { get { return new Int4(W, X, W, Y); } }
        public Int4 WXWZ { get { return new Int4(W, X, W, Z); } }
        public Int4 WXWW { get { return new Int4(W, X, W, W); } }
        public Int4 WYXX { get { return new Int4(W, Y, X, X); } }
        public Int4 WYXY { get { return new Int4(W, Y, X, Y); } }
        public Int4 WYXZ { get { return new Int4(W, Y, X, Z); } set { W = value.X; Y = value.Y; X = value.Z; Z = value.W; } }
        public Int4 WYXW { get { return new Int4(W, Y, X, W); } }
        public Int4 WYYX { get { return new Int4(W, Y, Y, X); } }
        public Int4 WYYY { get { return new Int4(W, Y, Y, Y); } }
        public Int4 WYYZ { get { return new Int4(W, Y, Y, Z); } }
        public Int4 WYYW { get { return new Int4(W, Y, Y, W); } }
        public Int4 WYZX { get { return new Int4(W, Y, Z, X); } set { W = value.X; Y = value.Y; Z = value.Z; X = value.W; } }
        public Int4 WYZY { get { return new Int4(W, Y, Z, Y); } }
        public Int4 WYZZ { get { return new Int4(W, Y, Z, Z); } }
        public Int4 WYZW { get { return new Int4(W, Y, Z, W); } }
        public Int4 WYWX { get { return new Int4(W, Y, W, X); } }
        public Int4 WYWY { get { return new Int4(W, Y, W, Y); } }
        public Int4 WYWZ { get { return new Int4(W, Y, W, Z); } }
        public Int4 WYWW { get { return new Int4(W, Y, W, W); } }
        public Int4 WZXX { get { return new Int4(W, Z, X, X); } }
        public Int4 WZXY { get { return new Int4(W, Z, X, Y); } set { W = value.X; Z = value.Y; X = value.Z; Y = value.W; } }
        public Int4 WZXZ { get { return new Int4(W, Z, X, Z); } }
        public Int4 WZXW { get { return new Int4(W, Z, X, W); } }
        public Int4 WZYX { get { return new Int4(W, Z, Y, X); } set { W = value.X; Z = value.Y; Y = value.Z; X = value.W; } }
        public Int4 WZYY { get { return new Int4(W, Z, Y, Y); } }
        public Int4 WZYZ { get { return new Int4(W, Z, Y, Z); } }
        public Int4 WZYW { get { return new Int4(W, Z, Y, W); } }
        public Int4 WZZX { get { return new Int4(W, Z, Z, X); } }
        public Int4 WZZY { get { return new Int4(W, Z, Z, Y); } }
        public Int4 WZZZ { get { return new Int4(W, Z, Z, Z); } }
        public Int4 WZZW { get { return new Int4(W, Z, Z, W); } }
        public Int4 WZWX { get { return new Int4(W, Z, W, X); } }
        public Int4 WZWY { get { return new Int4(W, Z, W, Y); } }
        public Int4 WZWZ { get { return new Int4(W, Z, W, Z); } }
        public Int4 WZWW { get { return new Int4(W, Z, W, W); } }
        public Int4 WWXX { get { return new Int4(W, W, X, X); } }
        public Int4 WWXY { get { return new Int4(W, W, X, Y); } }
        public Int4 WWXZ { get { return new Int4(W, W, X, Z); } }
        public Int4 WWXW { get { return new Int4(W, W, X, W); } }
        public Int4 WWYX { get { return new Int4(W, W, Y, X); } }
        public Int4 WWYY { get { return new Int4(W, W, Y, Y); } }
        public Int4 WWYZ { get { return new Int4(W, W, Y, Z); } }
        public Int4 WWYW { get { return new Int4(W, W, Y, W); } }
        public Int4 WWZX { get { return new Int4(W, W, Z, X); } }
        public Int4 WWZY { get { return new Int4(W, W, Z, Y); } }
        public Int4 WWZZ { get { return new Int4(W, W, Z, Z); } }
        public Int4 WWZW { get { return new Int4(W, W, Z, W); } }
        public Int4 WWWX { get { return new Int4(W, W, W, X); } }
        public Int4 WWWY { get { return new Int4(W, W, W, Y); } }
        public Int4 WWWZ { get { return new Int4(W, W, W, Z); } }
        public Int4 WWWW { get { return new Int4(W, W, W, W); } }
#endif
    }

    /// <summary>2 values of the type uint: in HLSL and in MSL the type uint2, in GLSL uvec2.</summary>
    [Hlsl("uint2"), Glsl("uvec2"), Msl("uint2"), ShaderModel(4, 0), GlslVersion(130, 300)]
    public struct UInt2
    {
        [Native("x")] public uint X;
        [Native("y")] public uint Y;

#if CS2X_SHADER
        [Hlsl("uint2"), Glsl("uvec2"), Msl("uint2")] public extern UInt2(uint x, uint y);
        /// <summary>Every component is the value.</summary>
        [Hlsl("(uint2)"), Glsl("uvec2"), Msl("uint2")] public extern UInt2(uint value);

        [Hlsl("(uint2)"), Glsl("uvec2"), Msl("uint2")] public static extern explicit operator UInt2(Float2 value);
        [Hlsl("(uint2)"), Glsl("uvec2"), Msl("uint2")] public static extern explicit operator UInt2(Int2 value);
        [Hlsl("(uint2)"), Glsl("uvec2"), Msl("select(uint2(0u), uint2(1u), $1)")] public static extern explicit operator UInt2(Bool2 value);

        [Native("[]")] public extern uint this[int index] { get; set; }

        [Native("+")] public static extern UInt2 operator +(UInt2 left, UInt2 right);
        [Native("+")] public static extern UInt2 operator +(UInt2 left, uint right);
        [Native("+")] public static extern UInt2 operator +(uint left, UInt2 right);
        [Native("-")] public static extern UInt2 operator -(UInt2 left, UInt2 right);
        [Native("-")] public static extern UInt2 operator -(UInt2 left, uint right);
        [Native("-")] public static extern UInt2 operator -(uint left, UInt2 right);
        [Native("*")] public static extern UInt2 operator *(UInt2 left, UInt2 right);
        [Native("*")] public static extern UInt2 operator *(UInt2 left, uint right);
        [Native("*")] public static extern UInt2 operator *(uint left, UInt2 right);
        [Native("/")] public static extern UInt2 operator /(UInt2 left, UInt2 right);
        [Native("/")] public static extern UInt2 operator /(UInt2 left, uint right);
        [Native("/")] public static extern UInt2 operator /(uint left, UInt2 right);
        [Native("%")] public static extern UInt2 operator %(UInt2 left, UInt2 right);
        [Native("%")] public static extern UInt2 operator %(UInt2 left, uint right);
        [Native("%")] public static extern UInt2 operator %(uint left, UInt2 right);
        [Native("&"), GlslVersion(130, 300)] public static extern UInt2 operator &(UInt2 left, UInt2 right);
        [Native("&"), GlslVersion(130, 300)] public static extern UInt2 operator &(UInt2 left, uint right);
        [Native("&"), GlslVersion(130, 300)] public static extern UInt2 operator &(uint left, UInt2 right);
        [Native("|"), GlslVersion(130, 300)] public static extern UInt2 operator |(UInt2 left, UInt2 right);
        [Native("|"), GlslVersion(130, 300)] public static extern UInt2 operator |(UInt2 left, uint right);
        [Native("|"), GlslVersion(130, 300)] public static extern UInt2 operator |(uint left, UInt2 right);
        [Native("^"), GlslVersion(130, 300)] public static extern UInt2 operator ^(UInt2 left, UInt2 right);
        [Native("^"), GlslVersion(130, 300)] public static extern UInt2 operator ^(UInt2 left, uint right);
        [Native("^"), GlslVersion(130, 300)] public static extern UInt2 operator ^(uint left, UInt2 right);
        [Native("~"), GlslVersion(130, 300)] public static extern UInt2 operator ~(UInt2 value);
        [Native("<<"), GlslVersion(130, 300)] public static extern UInt2 operator <<(UInt2 left, UInt2 right);
        [Native("<<"), GlslVersion(130, 300)] public static extern UInt2 operator <<(UInt2 left, int right);
        [Native(">>"), GlslVersion(130, 300)] public static extern UInt2 operator >>(UInt2 left, UInt2 right);
        [Native(">>"), GlslVersion(130, 300)] public static extern UInt2 operator >>(UInt2 left, int right);
        [Hlsl("<"), Glsl("lessThan"), Msl("<")] public static extern Bool2 operator <(UInt2 left, UInt2 right);
        [Hlsl("<"), Glsl("lessThan($1, uvec2($2))"), Msl("($1 < uint2($2))")] public static extern Bool2 operator <(UInt2 left, uint right);
        [Hlsl("<"), Glsl("lessThan(uvec2($1), $2)"), Msl("(uint2($1) < $2)")] public static extern Bool2 operator <(uint left, UInt2 right);
        [Hlsl(">"), Glsl("greaterThan"), Msl(">")] public static extern Bool2 operator >(UInt2 left, UInt2 right);
        [Hlsl(">"), Glsl("greaterThan($1, uvec2($2))"), Msl("($1 > uint2($2))")] public static extern Bool2 operator >(UInt2 left, uint right);
        [Hlsl(">"), Glsl("greaterThan(uvec2($1), $2)"), Msl("(uint2($1) > $2)")] public static extern Bool2 operator >(uint left, UInt2 right);
        [Hlsl("<="), Glsl("lessThanEqual"), Msl("<=")] public static extern Bool2 operator <=(UInt2 left, UInt2 right);
        [Hlsl("<="), Glsl("lessThanEqual($1, uvec2($2))"), Msl("($1 <= uint2($2))")] public static extern Bool2 operator <=(UInt2 left, uint right);
        [Hlsl("<="), Glsl("lessThanEqual(uvec2($1), $2)"), Msl("(uint2($1) <= $2)")] public static extern Bool2 operator <=(uint left, UInt2 right);
        [Hlsl(">="), Glsl("greaterThanEqual"), Msl(">=")] public static extern Bool2 operator >=(UInt2 left, UInt2 right);
        [Hlsl(">="), Glsl("greaterThanEqual($1, uvec2($2))"), Msl("($1 >= uint2($2))")] public static extern Bool2 operator >=(UInt2 left, uint right);
        [Hlsl(">="), Glsl("greaterThanEqual(uvec2($1), $2)"), Msl("(uint2($1) >= $2)")] public static extern Bool2 operator >=(uint left, UInt2 right);
        [Hlsl("=="), Glsl("equal"), Msl("==")] public static extern Bool2 operator ==(UInt2 left, UInt2 right);
        [Hlsl("=="), Glsl("equal($1, uvec2($2))"), Msl("($1 == uint2($2))")] public static extern Bool2 operator ==(UInt2 left, uint right);
        [Hlsl("=="), Glsl("equal(uvec2($1), $2)"), Msl("(uint2($1) == $2)")] public static extern Bool2 operator ==(uint left, UInt2 right);
        [Hlsl("!="), Glsl("notEqual"), Msl("!=")] public static extern Bool2 operator !=(UInt2 left, UInt2 right);
        [Hlsl("!="), Glsl("notEqual($1, uvec2($2))"), Msl("($1 != uint2($2))")] public static extern Bool2 operator !=(UInt2 left, uint right);
        [Hlsl("!="), Glsl("notEqual(uvec2($1), $2)"), Msl("(uint2($1) != $2)")] public static extern Bool2 operator !=(uint left, UInt2 right);

        [Native("xx")] public extern UInt2 XX { get; }
        [Native("xy")] public extern UInt2 XY { get; set; }
        [Native("yx")] public extern UInt2 YX { get; set; }
        [Native("yy")] public extern UInt2 YY { get; }
        [Native("xxx")] public extern UInt3 XXX { get; }
        [Native("xxy")] public extern UInt3 XXY { get; }
        [Native("xyx")] public extern UInt3 XYX { get; }
        [Native("xyy")] public extern UInt3 XYY { get; }
        [Native("yxx")] public extern UInt3 YXX { get; }
        [Native("yxy")] public extern UInt3 YXY { get; }
        [Native("yyx")] public extern UInt3 YYX { get; }
        [Native("yyy")] public extern UInt3 YYY { get; }
        [Native("xxxx")] public extern UInt4 XXXX { get; }
        [Native("xxxy")] public extern UInt4 XXXY { get; }
        [Native("xxyx")] public extern UInt4 XXYX { get; }
        [Native("xxyy")] public extern UInt4 XXYY { get; }
        [Native("xyxx")] public extern UInt4 XYXX { get; }
        [Native("xyxy")] public extern UInt4 XYXY { get; }
        [Native("xyyx")] public extern UInt4 XYYX { get; }
        [Native("xyyy")] public extern UInt4 XYYY { get; }
        [Native("yxxx")] public extern UInt4 YXXX { get; }
        [Native("yxxy")] public extern UInt4 YXXY { get; }
        [Native("yxyx")] public extern UInt4 YXYX { get; }
        [Native("yxyy")] public extern UInt4 YXYY { get; }
        [Native("yyxx")] public extern UInt4 YYXX { get; }
        [Native("yyxy")] public extern UInt4 YYXY { get; }
        [Native("yyyx")] public extern UInt4 YYYX { get; }
        [Native("yyyy")] public extern UInt4 YYYY { get; }
#else
        public UInt2(uint x, uint y) { X = x; Y = y; }
        /// <summary>Every component is the value.</summary>
        public UInt2(uint value) { X = value; Y = value; }

        public static explicit operator UInt2(Float2 value) { return new UInt2((uint)value.X, (uint)value.Y); }
        public static explicit operator UInt2(Int2 value) { return new UInt2((uint)value.X, (uint)value.Y); }
        public static explicit operator UInt2(Bool2 value) { return new UInt2(value.X ? 1u : 0u, value.Y ? 1u : 0u); }

        public uint this[int index]
        {
            get { switch (index) { case 0: return X; case 1: return Y; default: throw new IndexOutOfRangeException(); } }
            set { switch (index) { case 0: X = value; break; case 1: Y = value; break; default: throw new IndexOutOfRangeException(); } }
        }

        public static UInt2 operator +(UInt2 left, UInt2 right) { return new UInt2(left.X + right.X, left.Y + right.Y); }
        public static UInt2 operator +(UInt2 left, uint right) { return new UInt2(left.X + right, left.Y + right); }
        public static UInt2 operator +(uint left, UInt2 right) { return new UInt2(left + right.X, left + right.Y); }
        public static UInt2 operator -(UInt2 left, UInt2 right) { return new UInt2(left.X - right.X, left.Y - right.Y); }
        public static UInt2 operator -(UInt2 left, uint right) { return new UInt2(left.X - right, left.Y - right); }
        public static UInt2 operator -(uint left, UInt2 right) { return new UInt2(left - right.X, left - right.Y); }
        public static UInt2 operator *(UInt2 left, UInt2 right) { return new UInt2(left.X * right.X, left.Y * right.Y); }
        public static UInt2 operator *(UInt2 left, uint right) { return new UInt2(left.X * right, left.Y * right); }
        public static UInt2 operator *(uint left, UInt2 right) { return new UInt2(left * right.X, left * right.Y); }
        public static UInt2 operator /(UInt2 left, UInt2 right) { return new UInt2(left.X / right.X, left.Y / right.Y); }
        public static UInt2 operator /(UInt2 left, uint right) { return new UInt2(left.X / right, left.Y / right); }
        public static UInt2 operator /(uint left, UInt2 right) { return new UInt2(left / right.X, left / right.Y); }
        public static UInt2 operator %(UInt2 left, UInt2 right) { return new UInt2(left.X % right.X, left.Y % right.Y); }
        public static UInt2 operator %(UInt2 left, uint right) { return new UInt2(left.X % right, left.Y % right); }
        public static UInt2 operator %(uint left, UInt2 right) { return new UInt2(left % right.X, left % right.Y); }
        public static UInt2 operator &(UInt2 left, UInt2 right) { return new UInt2(left.X & right.X, left.Y & right.Y); }
        public static UInt2 operator &(UInt2 left, uint right) { return new UInt2(left.X & right, left.Y & right); }
        public static UInt2 operator &(uint left, UInt2 right) { return new UInt2(left & right.X, left & right.Y); }
        public static UInt2 operator |(UInt2 left, UInt2 right) { return new UInt2(left.X | right.X, left.Y | right.Y); }
        public static UInt2 operator |(UInt2 left, uint right) { return new UInt2(left.X | right, left.Y | right); }
        public static UInt2 operator |(uint left, UInt2 right) { return new UInt2(left | right.X, left | right.Y); }
        public static UInt2 operator ^(UInt2 left, UInt2 right) { return new UInt2(left.X ^ right.X, left.Y ^ right.Y); }
        public static UInt2 operator ^(UInt2 left, uint right) { return new UInt2(left.X ^ right, left.Y ^ right); }
        public static UInt2 operator ^(uint left, UInt2 right) { return new UInt2(left ^ right.X, left ^ right.Y); }
        public static UInt2 operator ~(UInt2 value) { return new UInt2(~value.X, ~value.Y); }
        public static UInt2 operator <<(UInt2 left, UInt2 right) { return new UInt2(left.X << (int)right.X, left.Y << (int)right.Y); }
        public static UInt2 operator <<(UInt2 left, int right) { return new UInt2(left.X << right, left.Y << right); }
        public static UInt2 operator >>(UInt2 left, UInt2 right) { return new UInt2(left.X >> (int)right.X, left.Y >> (int)right.Y); }
        public static UInt2 operator >>(UInt2 left, int right) { return new UInt2(left.X >> right, left.Y >> right); }
        public static Bool2 operator <(UInt2 left, UInt2 right) { return new Bool2(left.X < right.X, left.Y < right.Y); }
        public static Bool2 operator <(UInt2 left, uint right) { return new Bool2(left.X < right, left.Y < right); }
        public static Bool2 operator <(uint left, UInt2 right) { return new Bool2(left < right.X, left < right.Y); }
        public static Bool2 operator >(UInt2 left, UInt2 right) { return new Bool2(left.X > right.X, left.Y > right.Y); }
        public static Bool2 operator >(UInt2 left, uint right) { return new Bool2(left.X > right, left.Y > right); }
        public static Bool2 operator >(uint left, UInt2 right) { return new Bool2(left > right.X, left > right.Y); }
        public static Bool2 operator <=(UInt2 left, UInt2 right) { return new Bool2(left.X <= right.X, left.Y <= right.Y); }
        public static Bool2 operator <=(UInt2 left, uint right) { return new Bool2(left.X <= right, left.Y <= right); }
        public static Bool2 operator <=(uint left, UInt2 right) { return new Bool2(left <= right.X, left <= right.Y); }
        public static Bool2 operator >=(UInt2 left, UInt2 right) { return new Bool2(left.X >= right.X, left.Y >= right.Y); }
        public static Bool2 operator >=(UInt2 left, uint right) { return new Bool2(left.X >= right, left.Y >= right); }
        public static Bool2 operator >=(uint left, UInt2 right) { return new Bool2(left >= right.X, left >= right.Y); }
        public static Bool2 operator ==(UInt2 left, UInt2 right) { return new Bool2(left.X == right.X, left.Y == right.Y); }
        public static Bool2 operator ==(UInt2 left, uint right) { return new Bool2(left.X == right, left.Y == right); }
        public static Bool2 operator ==(uint left, UInt2 right) { return new Bool2(left == right.X, left == right.Y); }
        public static Bool2 operator !=(UInt2 left, UInt2 right) { return new Bool2(left.X != right.X, left.Y != right.Y); }
        public static Bool2 operator !=(UInt2 left, uint right) { return new Bool2(left.X != right, left.Y != right); }
        public static Bool2 operator !=(uint left, UInt2 right) { return new Bool2(left != right.X, left != right.Y); }

        public UInt2 XX { get { return new UInt2(X, X); } }
        public UInt2 XY { get { return new UInt2(X, Y); } set { X = value.X; Y = value.Y; } }
        public UInt2 YX { get { return new UInt2(Y, X); } set { Y = value.X; X = value.Y; } }
        public UInt2 YY { get { return new UInt2(Y, Y); } }
        public UInt3 XXX { get { return new UInt3(X, X, X); } }
        public UInt3 XXY { get { return new UInt3(X, X, Y); } }
        public UInt3 XYX { get { return new UInt3(X, Y, X); } }
        public UInt3 XYY { get { return new UInt3(X, Y, Y); } }
        public UInt3 YXX { get { return new UInt3(Y, X, X); } }
        public UInt3 YXY { get { return new UInt3(Y, X, Y); } }
        public UInt3 YYX { get { return new UInt3(Y, Y, X); } }
        public UInt3 YYY { get { return new UInt3(Y, Y, Y); } }
        public UInt4 XXXX { get { return new UInt4(X, X, X, X); } }
        public UInt4 XXXY { get { return new UInt4(X, X, X, Y); } }
        public UInt4 XXYX { get { return new UInt4(X, X, Y, X); } }
        public UInt4 XXYY { get { return new UInt4(X, X, Y, Y); } }
        public UInt4 XYXX { get { return new UInt4(X, Y, X, X); } }
        public UInt4 XYXY { get { return new UInt4(X, Y, X, Y); } }
        public UInt4 XYYX { get { return new UInt4(X, Y, Y, X); } }
        public UInt4 XYYY { get { return new UInt4(X, Y, Y, Y); } }
        public UInt4 YXXX { get { return new UInt4(Y, X, X, X); } }
        public UInt4 YXXY { get { return new UInt4(Y, X, X, Y); } }
        public UInt4 YXYX { get { return new UInt4(Y, X, Y, X); } }
        public UInt4 YXYY { get { return new UInt4(Y, X, Y, Y); } }
        public UInt4 YYXX { get { return new UInt4(Y, Y, X, X); } }
        public UInt4 YYXY { get { return new UInt4(Y, Y, X, Y); } }
        public UInt4 YYYX { get { return new UInt4(Y, Y, Y, X); } }
        public UInt4 YYYY { get { return new UInt4(Y, Y, Y, Y); } }
#endif
    }

    /// <summary>3 values of the type uint: in HLSL and in MSL the type uint3, in GLSL uvec3.</summary>
    [Hlsl("uint3"), Glsl("uvec3"), Msl("uint3"), ShaderModel(4, 0), GlslVersion(130, 300)]
    public struct UInt3
    {
        [Native("x")] public uint X;
        [Native("y")] public uint Y;
        [Native("z")] public uint Z;

#if CS2X_SHADER
        [Hlsl("uint3"), Glsl("uvec3"), Msl("uint3")] public extern UInt3(uint x, uint y, uint z);
        /// <summary>Every component is the value.</summary>
        [Hlsl("(uint3)"), Glsl("uvec3"), Msl("uint3")] public extern UInt3(uint value);
        [Hlsl("uint3"), Glsl("uvec3"), Msl("uint3")] public extern UInt3(UInt2 xy, uint z);
        [Hlsl("uint3"), Glsl("uvec3"), Msl("uint3")] public extern UInt3(uint x, UInt2 yz);

        [Hlsl("(uint3)"), Glsl("uvec3"), Msl("uint3")] public static extern explicit operator UInt3(Float3 value);
        [Hlsl("(uint3)"), Glsl("uvec3"), Msl("uint3")] public static extern explicit operator UInt3(Int3 value);
        [Hlsl("(uint3)"), Glsl("uvec3"), Msl("select(uint3(0u), uint3(1u), $1)")] public static extern explicit operator UInt3(Bool3 value);

        [Native("[]")] public extern uint this[int index] { get; set; }

        [Native("+")] public static extern UInt3 operator +(UInt3 left, UInt3 right);
        [Native("+")] public static extern UInt3 operator +(UInt3 left, uint right);
        [Native("+")] public static extern UInt3 operator +(uint left, UInt3 right);
        [Native("-")] public static extern UInt3 operator -(UInt3 left, UInt3 right);
        [Native("-")] public static extern UInt3 operator -(UInt3 left, uint right);
        [Native("-")] public static extern UInt3 operator -(uint left, UInt3 right);
        [Native("*")] public static extern UInt3 operator *(UInt3 left, UInt3 right);
        [Native("*")] public static extern UInt3 operator *(UInt3 left, uint right);
        [Native("*")] public static extern UInt3 operator *(uint left, UInt3 right);
        [Native("/")] public static extern UInt3 operator /(UInt3 left, UInt3 right);
        [Native("/")] public static extern UInt3 operator /(UInt3 left, uint right);
        [Native("/")] public static extern UInt3 operator /(uint left, UInt3 right);
        [Native("%")] public static extern UInt3 operator %(UInt3 left, UInt3 right);
        [Native("%")] public static extern UInt3 operator %(UInt3 left, uint right);
        [Native("%")] public static extern UInt3 operator %(uint left, UInt3 right);
        [Native("&"), GlslVersion(130, 300)] public static extern UInt3 operator &(UInt3 left, UInt3 right);
        [Native("&"), GlslVersion(130, 300)] public static extern UInt3 operator &(UInt3 left, uint right);
        [Native("&"), GlslVersion(130, 300)] public static extern UInt3 operator &(uint left, UInt3 right);
        [Native("|"), GlslVersion(130, 300)] public static extern UInt3 operator |(UInt3 left, UInt3 right);
        [Native("|"), GlslVersion(130, 300)] public static extern UInt3 operator |(UInt3 left, uint right);
        [Native("|"), GlslVersion(130, 300)] public static extern UInt3 operator |(uint left, UInt3 right);
        [Native("^"), GlslVersion(130, 300)] public static extern UInt3 operator ^(UInt3 left, UInt3 right);
        [Native("^"), GlslVersion(130, 300)] public static extern UInt3 operator ^(UInt3 left, uint right);
        [Native("^"), GlslVersion(130, 300)] public static extern UInt3 operator ^(uint left, UInt3 right);
        [Native("~"), GlslVersion(130, 300)] public static extern UInt3 operator ~(UInt3 value);
        [Native("<<"), GlslVersion(130, 300)] public static extern UInt3 operator <<(UInt3 left, UInt3 right);
        [Native("<<"), GlslVersion(130, 300)] public static extern UInt3 operator <<(UInt3 left, int right);
        [Native(">>"), GlslVersion(130, 300)] public static extern UInt3 operator >>(UInt3 left, UInt3 right);
        [Native(">>"), GlslVersion(130, 300)] public static extern UInt3 operator >>(UInt3 left, int right);
        [Hlsl("<"), Glsl("lessThan"), Msl("<")] public static extern Bool3 operator <(UInt3 left, UInt3 right);
        [Hlsl("<"), Glsl("lessThan($1, uvec3($2))"), Msl("($1 < uint3($2))")] public static extern Bool3 operator <(UInt3 left, uint right);
        [Hlsl("<"), Glsl("lessThan(uvec3($1), $2)"), Msl("(uint3($1) < $2)")] public static extern Bool3 operator <(uint left, UInt3 right);
        [Hlsl(">"), Glsl("greaterThan"), Msl(">")] public static extern Bool3 operator >(UInt3 left, UInt3 right);
        [Hlsl(">"), Glsl("greaterThan($1, uvec3($2))"), Msl("($1 > uint3($2))")] public static extern Bool3 operator >(UInt3 left, uint right);
        [Hlsl(">"), Glsl("greaterThan(uvec3($1), $2)"), Msl("(uint3($1) > $2)")] public static extern Bool3 operator >(uint left, UInt3 right);
        [Hlsl("<="), Glsl("lessThanEqual"), Msl("<=")] public static extern Bool3 operator <=(UInt3 left, UInt3 right);
        [Hlsl("<="), Glsl("lessThanEqual($1, uvec3($2))"), Msl("($1 <= uint3($2))")] public static extern Bool3 operator <=(UInt3 left, uint right);
        [Hlsl("<="), Glsl("lessThanEqual(uvec3($1), $2)"), Msl("(uint3($1) <= $2)")] public static extern Bool3 operator <=(uint left, UInt3 right);
        [Hlsl(">="), Glsl("greaterThanEqual"), Msl(">=")] public static extern Bool3 operator >=(UInt3 left, UInt3 right);
        [Hlsl(">="), Glsl("greaterThanEqual($1, uvec3($2))"), Msl("($1 >= uint3($2))")] public static extern Bool3 operator >=(UInt3 left, uint right);
        [Hlsl(">="), Glsl("greaterThanEqual(uvec3($1), $2)"), Msl("(uint3($1) >= $2)")] public static extern Bool3 operator >=(uint left, UInt3 right);
        [Hlsl("=="), Glsl("equal"), Msl("==")] public static extern Bool3 operator ==(UInt3 left, UInt3 right);
        [Hlsl("=="), Glsl("equal($1, uvec3($2))"), Msl("($1 == uint3($2))")] public static extern Bool3 operator ==(UInt3 left, uint right);
        [Hlsl("=="), Glsl("equal(uvec3($1), $2)"), Msl("(uint3($1) == $2)")] public static extern Bool3 operator ==(uint left, UInt3 right);
        [Hlsl("!="), Glsl("notEqual"), Msl("!=")] public static extern Bool3 operator !=(UInt3 left, UInt3 right);
        [Hlsl("!="), Glsl("notEqual($1, uvec3($2))"), Msl("($1 != uint3($2))")] public static extern Bool3 operator !=(UInt3 left, uint right);
        [Hlsl("!="), Glsl("notEqual(uvec3($1), $2)"), Msl("(uint3($1) != $2)")] public static extern Bool3 operator !=(uint left, UInt3 right);

        [Native("xx")] public extern UInt2 XX { get; }
        [Native("xy")] public extern UInt2 XY { get; set; }
        [Native("xz")] public extern UInt2 XZ { get; set; }
        [Native("yx")] public extern UInt2 YX { get; set; }
        [Native("yy")] public extern UInt2 YY { get; }
        [Native("yz")] public extern UInt2 YZ { get; set; }
        [Native("zx")] public extern UInt2 ZX { get; set; }
        [Native("zy")] public extern UInt2 ZY { get; set; }
        [Native("zz")] public extern UInt2 ZZ { get; }
        [Native("xxx")] public extern UInt3 XXX { get; }
        [Native("xxy")] public extern UInt3 XXY { get; }
        [Native("xxz")] public extern UInt3 XXZ { get; }
        [Native("xyx")] public extern UInt3 XYX { get; }
        [Native("xyy")] public extern UInt3 XYY { get; }
        [Native("xyz")] public extern UInt3 XYZ { get; set; }
        [Native("xzx")] public extern UInt3 XZX { get; }
        [Native("xzy")] public extern UInt3 XZY { get; set; }
        [Native("xzz")] public extern UInt3 XZZ { get; }
        [Native("yxx")] public extern UInt3 YXX { get; }
        [Native("yxy")] public extern UInt3 YXY { get; }
        [Native("yxz")] public extern UInt3 YXZ { get; set; }
        [Native("yyx")] public extern UInt3 YYX { get; }
        [Native("yyy")] public extern UInt3 YYY { get; }
        [Native("yyz")] public extern UInt3 YYZ { get; }
        [Native("yzx")] public extern UInt3 YZX { get; set; }
        [Native("yzy")] public extern UInt3 YZY { get; }
        [Native("yzz")] public extern UInt3 YZZ { get; }
        [Native("zxx")] public extern UInt3 ZXX { get; }
        [Native("zxy")] public extern UInt3 ZXY { get; set; }
        [Native("zxz")] public extern UInt3 ZXZ { get; }
        [Native("zyx")] public extern UInt3 ZYX { get; set; }
        [Native("zyy")] public extern UInt3 ZYY { get; }
        [Native("zyz")] public extern UInt3 ZYZ { get; }
        [Native("zzx")] public extern UInt3 ZZX { get; }
        [Native("zzy")] public extern UInt3 ZZY { get; }
        [Native("zzz")] public extern UInt3 ZZZ { get; }
        [Native("xxxx")] public extern UInt4 XXXX { get; }
        [Native("xxxy")] public extern UInt4 XXXY { get; }
        [Native("xxxz")] public extern UInt4 XXXZ { get; }
        [Native("xxyx")] public extern UInt4 XXYX { get; }
        [Native("xxyy")] public extern UInt4 XXYY { get; }
        [Native("xxyz")] public extern UInt4 XXYZ { get; }
        [Native("xxzx")] public extern UInt4 XXZX { get; }
        [Native("xxzy")] public extern UInt4 XXZY { get; }
        [Native("xxzz")] public extern UInt4 XXZZ { get; }
        [Native("xyxx")] public extern UInt4 XYXX { get; }
        [Native("xyxy")] public extern UInt4 XYXY { get; }
        [Native("xyxz")] public extern UInt4 XYXZ { get; }
        [Native("xyyx")] public extern UInt4 XYYX { get; }
        [Native("xyyy")] public extern UInt4 XYYY { get; }
        [Native("xyyz")] public extern UInt4 XYYZ { get; }
        [Native("xyzx")] public extern UInt4 XYZX { get; }
        [Native("xyzy")] public extern UInt4 XYZY { get; }
        [Native("xyzz")] public extern UInt4 XYZZ { get; }
        [Native("xzxx")] public extern UInt4 XZXX { get; }
        [Native("xzxy")] public extern UInt4 XZXY { get; }
        [Native("xzxz")] public extern UInt4 XZXZ { get; }
        [Native("xzyx")] public extern UInt4 XZYX { get; }
        [Native("xzyy")] public extern UInt4 XZYY { get; }
        [Native("xzyz")] public extern UInt4 XZYZ { get; }
        [Native("xzzx")] public extern UInt4 XZZX { get; }
        [Native("xzzy")] public extern UInt4 XZZY { get; }
        [Native("xzzz")] public extern UInt4 XZZZ { get; }
        [Native("yxxx")] public extern UInt4 YXXX { get; }
        [Native("yxxy")] public extern UInt4 YXXY { get; }
        [Native("yxxz")] public extern UInt4 YXXZ { get; }
        [Native("yxyx")] public extern UInt4 YXYX { get; }
        [Native("yxyy")] public extern UInt4 YXYY { get; }
        [Native("yxyz")] public extern UInt4 YXYZ { get; }
        [Native("yxzx")] public extern UInt4 YXZX { get; }
        [Native("yxzy")] public extern UInt4 YXZY { get; }
        [Native("yxzz")] public extern UInt4 YXZZ { get; }
        [Native("yyxx")] public extern UInt4 YYXX { get; }
        [Native("yyxy")] public extern UInt4 YYXY { get; }
        [Native("yyxz")] public extern UInt4 YYXZ { get; }
        [Native("yyyx")] public extern UInt4 YYYX { get; }
        [Native("yyyy")] public extern UInt4 YYYY { get; }
        [Native("yyyz")] public extern UInt4 YYYZ { get; }
        [Native("yyzx")] public extern UInt4 YYZX { get; }
        [Native("yyzy")] public extern UInt4 YYZY { get; }
        [Native("yyzz")] public extern UInt4 YYZZ { get; }
        [Native("yzxx")] public extern UInt4 YZXX { get; }
        [Native("yzxy")] public extern UInt4 YZXY { get; }
        [Native("yzxz")] public extern UInt4 YZXZ { get; }
        [Native("yzyx")] public extern UInt4 YZYX { get; }
        [Native("yzyy")] public extern UInt4 YZYY { get; }
        [Native("yzyz")] public extern UInt4 YZYZ { get; }
        [Native("yzzx")] public extern UInt4 YZZX { get; }
        [Native("yzzy")] public extern UInt4 YZZY { get; }
        [Native("yzzz")] public extern UInt4 YZZZ { get; }
        [Native("zxxx")] public extern UInt4 ZXXX { get; }
        [Native("zxxy")] public extern UInt4 ZXXY { get; }
        [Native("zxxz")] public extern UInt4 ZXXZ { get; }
        [Native("zxyx")] public extern UInt4 ZXYX { get; }
        [Native("zxyy")] public extern UInt4 ZXYY { get; }
        [Native("zxyz")] public extern UInt4 ZXYZ { get; }
        [Native("zxzx")] public extern UInt4 ZXZX { get; }
        [Native("zxzy")] public extern UInt4 ZXZY { get; }
        [Native("zxzz")] public extern UInt4 ZXZZ { get; }
        [Native("zyxx")] public extern UInt4 ZYXX { get; }
        [Native("zyxy")] public extern UInt4 ZYXY { get; }
        [Native("zyxz")] public extern UInt4 ZYXZ { get; }
        [Native("zyyx")] public extern UInt4 ZYYX { get; }
        [Native("zyyy")] public extern UInt4 ZYYY { get; }
        [Native("zyyz")] public extern UInt4 ZYYZ { get; }
        [Native("zyzx")] public extern UInt4 ZYZX { get; }
        [Native("zyzy")] public extern UInt4 ZYZY { get; }
        [Native("zyzz")] public extern UInt4 ZYZZ { get; }
        [Native("zzxx")] public extern UInt4 ZZXX { get; }
        [Native("zzxy")] public extern UInt4 ZZXY { get; }
        [Native("zzxz")] public extern UInt4 ZZXZ { get; }
        [Native("zzyx")] public extern UInt4 ZZYX { get; }
        [Native("zzyy")] public extern UInt4 ZZYY { get; }
        [Native("zzyz")] public extern UInt4 ZZYZ { get; }
        [Native("zzzx")] public extern UInt4 ZZZX { get; }
        [Native("zzzy")] public extern UInt4 ZZZY { get; }
        [Native("zzzz")] public extern UInt4 ZZZZ { get; }
#else
        public UInt3(uint x, uint y, uint z) { X = x; Y = y; Z = z; }
        /// <summary>Every component is the value.</summary>
        public UInt3(uint value) { X = value; Y = value; Z = value; }
        public UInt3(UInt2 xy, uint z) { X = xy.X; Y = xy.Y; Z = z; }
        public UInt3(uint x, UInt2 yz) { X = x; Y = yz.X; Z = yz.Y; }

        public static explicit operator UInt3(Float3 value) { return new UInt3((uint)value.X, (uint)value.Y, (uint)value.Z); }
        public static explicit operator UInt3(Int3 value) { return new UInt3((uint)value.X, (uint)value.Y, (uint)value.Z); }
        public static explicit operator UInt3(Bool3 value) { return new UInt3(value.X ? 1u : 0u, value.Y ? 1u : 0u, value.Z ? 1u : 0u); }

        public uint this[int index]
        {
            get { switch (index) { case 0: return X; case 1: return Y; case 2: return Z; default: throw new IndexOutOfRangeException(); } }
            set { switch (index) { case 0: X = value; break; case 1: Y = value; break; case 2: Z = value; break; default: throw new IndexOutOfRangeException(); } }
        }

        public static UInt3 operator +(UInt3 left, UInt3 right) { return new UInt3(left.X + right.X, left.Y + right.Y, left.Z + right.Z); }
        public static UInt3 operator +(UInt3 left, uint right) { return new UInt3(left.X + right, left.Y + right, left.Z + right); }
        public static UInt3 operator +(uint left, UInt3 right) { return new UInt3(left + right.X, left + right.Y, left + right.Z); }
        public static UInt3 operator -(UInt3 left, UInt3 right) { return new UInt3(left.X - right.X, left.Y - right.Y, left.Z - right.Z); }
        public static UInt3 operator -(UInt3 left, uint right) { return new UInt3(left.X - right, left.Y - right, left.Z - right); }
        public static UInt3 operator -(uint left, UInt3 right) { return new UInt3(left - right.X, left - right.Y, left - right.Z); }
        public static UInt3 operator *(UInt3 left, UInt3 right) { return new UInt3(left.X * right.X, left.Y * right.Y, left.Z * right.Z); }
        public static UInt3 operator *(UInt3 left, uint right) { return new UInt3(left.X * right, left.Y * right, left.Z * right); }
        public static UInt3 operator *(uint left, UInt3 right) { return new UInt3(left * right.X, left * right.Y, left * right.Z); }
        public static UInt3 operator /(UInt3 left, UInt3 right) { return new UInt3(left.X / right.X, left.Y / right.Y, left.Z / right.Z); }
        public static UInt3 operator /(UInt3 left, uint right) { return new UInt3(left.X / right, left.Y / right, left.Z / right); }
        public static UInt3 operator /(uint left, UInt3 right) { return new UInt3(left / right.X, left / right.Y, left / right.Z); }
        public static UInt3 operator %(UInt3 left, UInt3 right) { return new UInt3(left.X % right.X, left.Y % right.Y, left.Z % right.Z); }
        public static UInt3 operator %(UInt3 left, uint right) { return new UInt3(left.X % right, left.Y % right, left.Z % right); }
        public static UInt3 operator %(uint left, UInt3 right) { return new UInt3(left % right.X, left % right.Y, left % right.Z); }
        public static UInt3 operator &(UInt3 left, UInt3 right) { return new UInt3(left.X & right.X, left.Y & right.Y, left.Z & right.Z); }
        public static UInt3 operator &(UInt3 left, uint right) { return new UInt3(left.X & right, left.Y & right, left.Z & right); }
        public static UInt3 operator &(uint left, UInt3 right) { return new UInt3(left & right.X, left & right.Y, left & right.Z); }
        public static UInt3 operator |(UInt3 left, UInt3 right) { return new UInt3(left.X | right.X, left.Y | right.Y, left.Z | right.Z); }
        public static UInt3 operator |(UInt3 left, uint right) { return new UInt3(left.X | right, left.Y | right, left.Z | right); }
        public static UInt3 operator |(uint left, UInt3 right) { return new UInt3(left | right.X, left | right.Y, left | right.Z); }
        public static UInt3 operator ^(UInt3 left, UInt3 right) { return new UInt3(left.X ^ right.X, left.Y ^ right.Y, left.Z ^ right.Z); }
        public static UInt3 operator ^(UInt3 left, uint right) { return new UInt3(left.X ^ right, left.Y ^ right, left.Z ^ right); }
        public static UInt3 operator ^(uint left, UInt3 right) { return new UInt3(left ^ right.X, left ^ right.Y, left ^ right.Z); }
        public static UInt3 operator ~(UInt3 value) { return new UInt3(~value.X, ~value.Y, ~value.Z); }
        public static UInt3 operator <<(UInt3 left, UInt3 right) { return new UInt3(left.X << (int)right.X, left.Y << (int)right.Y, left.Z << (int)right.Z); }
        public static UInt3 operator <<(UInt3 left, int right) { return new UInt3(left.X << right, left.Y << right, left.Z << right); }
        public static UInt3 operator >>(UInt3 left, UInt3 right) { return new UInt3(left.X >> (int)right.X, left.Y >> (int)right.Y, left.Z >> (int)right.Z); }
        public static UInt3 operator >>(UInt3 left, int right) { return new UInt3(left.X >> right, left.Y >> right, left.Z >> right); }
        public static Bool3 operator <(UInt3 left, UInt3 right) { return new Bool3(left.X < right.X, left.Y < right.Y, left.Z < right.Z); }
        public static Bool3 operator <(UInt3 left, uint right) { return new Bool3(left.X < right, left.Y < right, left.Z < right); }
        public static Bool3 operator <(uint left, UInt3 right) { return new Bool3(left < right.X, left < right.Y, left < right.Z); }
        public static Bool3 operator >(UInt3 left, UInt3 right) { return new Bool3(left.X > right.X, left.Y > right.Y, left.Z > right.Z); }
        public static Bool3 operator >(UInt3 left, uint right) { return new Bool3(left.X > right, left.Y > right, left.Z > right); }
        public static Bool3 operator >(uint left, UInt3 right) { return new Bool3(left > right.X, left > right.Y, left > right.Z); }
        public static Bool3 operator <=(UInt3 left, UInt3 right) { return new Bool3(left.X <= right.X, left.Y <= right.Y, left.Z <= right.Z); }
        public static Bool3 operator <=(UInt3 left, uint right) { return new Bool3(left.X <= right, left.Y <= right, left.Z <= right); }
        public static Bool3 operator <=(uint left, UInt3 right) { return new Bool3(left <= right.X, left <= right.Y, left <= right.Z); }
        public static Bool3 operator >=(UInt3 left, UInt3 right) { return new Bool3(left.X >= right.X, left.Y >= right.Y, left.Z >= right.Z); }
        public static Bool3 operator >=(UInt3 left, uint right) { return new Bool3(left.X >= right, left.Y >= right, left.Z >= right); }
        public static Bool3 operator >=(uint left, UInt3 right) { return new Bool3(left >= right.X, left >= right.Y, left >= right.Z); }
        public static Bool3 operator ==(UInt3 left, UInt3 right) { return new Bool3(left.X == right.X, left.Y == right.Y, left.Z == right.Z); }
        public static Bool3 operator ==(UInt3 left, uint right) { return new Bool3(left.X == right, left.Y == right, left.Z == right); }
        public static Bool3 operator ==(uint left, UInt3 right) { return new Bool3(left == right.X, left == right.Y, left == right.Z); }
        public static Bool3 operator !=(UInt3 left, UInt3 right) { return new Bool3(left.X != right.X, left.Y != right.Y, left.Z != right.Z); }
        public static Bool3 operator !=(UInt3 left, uint right) { return new Bool3(left.X != right, left.Y != right, left.Z != right); }
        public static Bool3 operator !=(uint left, UInt3 right) { return new Bool3(left != right.X, left != right.Y, left != right.Z); }

        public UInt2 XX { get { return new UInt2(X, X); } }
        public UInt2 XY { get { return new UInt2(X, Y); } set { X = value.X; Y = value.Y; } }
        public UInt2 XZ { get { return new UInt2(X, Z); } set { X = value.X; Z = value.Y; } }
        public UInt2 YX { get { return new UInt2(Y, X); } set { Y = value.X; X = value.Y; } }
        public UInt2 YY { get { return new UInt2(Y, Y); } }
        public UInt2 YZ { get { return new UInt2(Y, Z); } set { Y = value.X; Z = value.Y; } }
        public UInt2 ZX { get { return new UInt2(Z, X); } set { Z = value.X; X = value.Y; } }
        public UInt2 ZY { get { return new UInt2(Z, Y); } set { Z = value.X; Y = value.Y; } }
        public UInt2 ZZ { get { return new UInt2(Z, Z); } }
        public UInt3 XXX { get { return new UInt3(X, X, X); } }
        public UInt3 XXY { get { return new UInt3(X, X, Y); } }
        public UInt3 XXZ { get { return new UInt3(X, X, Z); } }
        public UInt3 XYX { get { return new UInt3(X, Y, X); } }
        public UInt3 XYY { get { return new UInt3(X, Y, Y); } }
        public UInt3 XYZ { get { return new UInt3(X, Y, Z); } set { X = value.X; Y = value.Y; Z = value.Z; } }
        public UInt3 XZX { get { return new UInt3(X, Z, X); } }
        public UInt3 XZY { get { return new UInt3(X, Z, Y); } set { X = value.X; Z = value.Y; Y = value.Z; } }
        public UInt3 XZZ { get { return new UInt3(X, Z, Z); } }
        public UInt3 YXX { get { return new UInt3(Y, X, X); } }
        public UInt3 YXY { get { return new UInt3(Y, X, Y); } }
        public UInt3 YXZ { get { return new UInt3(Y, X, Z); } set { Y = value.X; X = value.Y; Z = value.Z; } }
        public UInt3 YYX { get { return new UInt3(Y, Y, X); } }
        public UInt3 YYY { get { return new UInt3(Y, Y, Y); } }
        public UInt3 YYZ { get { return new UInt3(Y, Y, Z); } }
        public UInt3 YZX { get { return new UInt3(Y, Z, X); } set { Y = value.X; Z = value.Y; X = value.Z; } }
        public UInt3 YZY { get { return new UInt3(Y, Z, Y); } }
        public UInt3 YZZ { get { return new UInt3(Y, Z, Z); } }
        public UInt3 ZXX { get { return new UInt3(Z, X, X); } }
        public UInt3 ZXY { get { return new UInt3(Z, X, Y); } set { Z = value.X; X = value.Y; Y = value.Z; } }
        public UInt3 ZXZ { get { return new UInt3(Z, X, Z); } }
        public UInt3 ZYX { get { return new UInt3(Z, Y, X); } set { Z = value.X; Y = value.Y; X = value.Z; } }
        public UInt3 ZYY { get { return new UInt3(Z, Y, Y); } }
        public UInt3 ZYZ { get { return new UInt3(Z, Y, Z); } }
        public UInt3 ZZX { get { return new UInt3(Z, Z, X); } }
        public UInt3 ZZY { get { return new UInt3(Z, Z, Y); } }
        public UInt3 ZZZ { get { return new UInt3(Z, Z, Z); } }
        public UInt4 XXXX { get { return new UInt4(X, X, X, X); } }
        public UInt4 XXXY { get { return new UInt4(X, X, X, Y); } }
        public UInt4 XXXZ { get { return new UInt4(X, X, X, Z); } }
        public UInt4 XXYX { get { return new UInt4(X, X, Y, X); } }
        public UInt4 XXYY { get { return new UInt4(X, X, Y, Y); } }
        public UInt4 XXYZ { get { return new UInt4(X, X, Y, Z); } }
        public UInt4 XXZX { get { return new UInt4(X, X, Z, X); } }
        public UInt4 XXZY { get { return new UInt4(X, X, Z, Y); } }
        public UInt4 XXZZ { get { return new UInt4(X, X, Z, Z); } }
        public UInt4 XYXX { get { return new UInt4(X, Y, X, X); } }
        public UInt4 XYXY { get { return new UInt4(X, Y, X, Y); } }
        public UInt4 XYXZ { get { return new UInt4(X, Y, X, Z); } }
        public UInt4 XYYX { get { return new UInt4(X, Y, Y, X); } }
        public UInt4 XYYY { get { return new UInt4(X, Y, Y, Y); } }
        public UInt4 XYYZ { get { return new UInt4(X, Y, Y, Z); } }
        public UInt4 XYZX { get { return new UInt4(X, Y, Z, X); } }
        public UInt4 XYZY { get { return new UInt4(X, Y, Z, Y); } }
        public UInt4 XYZZ { get { return new UInt4(X, Y, Z, Z); } }
        public UInt4 XZXX { get { return new UInt4(X, Z, X, X); } }
        public UInt4 XZXY { get { return new UInt4(X, Z, X, Y); } }
        public UInt4 XZXZ { get { return new UInt4(X, Z, X, Z); } }
        public UInt4 XZYX { get { return new UInt4(X, Z, Y, X); } }
        public UInt4 XZYY { get { return new UInt4(X, Z, Y, Y); } }
        public UInt4 XZYZ { get { return new UInt4(X, Z, Y, Z); } }
        public UInt4 XZZX { get { return new UInt4(X, Z, Z, X); } }
        public UInt4 XZZY { get { return new UInt4(X, Z, Z, Y); } }
        public UInt4 XZZZ { get { return new UInt4(X, Z, Z, Z); } }
        public UInt4 YXXX { get { return new UInt4(Y, X, X, X); } }
        public UInt4 YXXY { get { return new UInt4(Y, X, X, Y); } }
        public UInt4 YXXZ { get { return new UInt4(Y, X, X, Z); } }
        public UInt4 YXYX { get { return new UInt4(Y, X, Y, X); } }
        public UInt4 YXYY { get { return new UInt4(Y, X, Y, Y); } }
        public UInt4 YXYZ { get { return new UInt4(Y, X, Y, Z); } }
        public UInt4 YXZX { get { return new UInt4(Y, X, Z, X); } }
        public UInt4 YXZY { get { return new UInt4(Y, X, Z, Y); } }
        public UInt4 YXZZ { get { return new UInt4(Y, X, Z, Z); } }
        public UInt4 YYXX { get { return new UInt4(Y, Y, X, X); } }
        public UInt4 YYXY { get { return new UInt4(Y, Y, X, Y); } }
        public UInt4 YYXZ { get { return new UInt4(Y, Y, X, Z); } }
        public UInt4 YYYX { get { return new UInt4(Y, Y, Y, X); } }
        public UInt4 YYYY { get { return new UInt4(Y, Y, Y, Y); } }
        public UInt4 YYYZ { get { return new UInt4(Y, Y, Y, Z); } }
        public UInt4 YYZX { get { return new UInt4(Y, Y, Z, X); } }
        public UInt4 YYZY { get { return new UInt4(Y, Y, Z, Y); } }
        public UInt4 YYZZ { get { return new UInt4(Y, Y, Z, Z); } }
        public UInt4 YZXX { get { return new UInt4(Y, Z, X, X); } }
        public UInt4 YZXY { get { return new UInt4(Y, Z, X, Y); } }
        public UInt4 YZXZ { get { return new UInt4(Y, Z, X, Z); } }
        public UInt4 YZYX { get { return new UInt4(Y, Z, Y, X); } }
        public UInt4 YZYY { get { return new UInt4(Y, Z, Y, Y); } }
        public UInt4 YZYZ { get { return new UInt4(Y, Z, Y, Z); } }
        public UInt4 YZZX { get { return new UInt4(Y, Z, Z, X); } }
        public UInt4 YZZY { get { return new UInt4(Y, Z, Z, Y); } }
        public UInt4 YZZZ { get { return new UInt4(Y, Z, Z, Z); } }
        public UInt4 ZXXX { get { return new UInt4(Z, X, X, X); } }
        public UInt4 ZXXY { get { return new UInt4(Z, X, X, Y); } }
        public UInt4 ZXXZ { get { return new UInt4(Z, X, X, Z); } }
        public UInt4 ZXYX { get { return new UInt4(Z, X, Y, X); } }
        public UInt4 ZXYY { get { return new UInt4(Z, X, Y, Y); } }
        public UInt4 ZXYZ { get { return new UInt4(Z, X, Y, Z); } }
        public UInt4 ZXZX { get { return new UInt4(Z, X, Z, X); } }
        public UInt4 ZXZY { get { return new UInt4(Z, X, Z, Y); } }
        public UInt4 ZXZZ { get { return new UInt4(Z, X, Z, Z); } }
        public UInt4 ZYXX { get { return new UInt4(Z, Y, X, X); } }
        public UInt4 ZYXY { get { return new UInt4(Z, Y, X, Y); } }
        public UInt4 ZYXZ { get { return new UInt4(Z, Y, X, Z); } }
        public UInt4 ZYYX { get { return new UInt4(Z, Y, Y, X); } }
        public UInt4 ZYYY { get { return new UInt4(Z, Y, Y, Y); } }
        public UInt4 ZYYZ { get { return new UInt4(Z, Y, Y, Z); } }
        public UInt4 ZYZX { get { return new UInt4(Z, Y, Z, X); } }
        public UInt4 ZYZY { get { return new UInt4(Z, Y, Z, Y); } }
        public UInt4 ZYZZ { get { return new UInt4(Z, Y, Z, Z); } }
        public UInt4 ZZXX { get { return new UInt4(Z, Z, X, X); } }
        public UInt4 ZZXY { get { return new UInt4(Z, Z, X, Y); } }
        public UInt4 ZZXZ { get { return new UInt4(Z, Z, X, Z); } }
        public UInt4 ZZYX { get { return new UInt4(Z, Z, Y, X); } }
        public UInt4 ZZYY { get { return new UInt4(Z, Z, Y, Y); } }
        public UInt4 ZZYZ { get { return new UInt4(Z, Z, Y, Z); } }
        public UInt4 ZZZX { get { return new UInt4(Z, Z, Z, X); } }
        public UInt4 ZZZY { get { return new UInt4(Z, Z, Z, Y); } }
        public UInt4 ZZZZ { get { return new UInt4(Z, Z, Z, Z); } }
#endif
    }

    /// <summary>4 values of the type uint: in HLSL and in MSL the type uint4, in GLSL uvec4.</summary>
    [Hlsl("uint4"), Glsl("uvec4"), Msl("uint4"), ShaderModel(4, 0), GlslVersion(130, 300)]
    public struct UInt4
    {
        [Native("x")] public uint X;
        [Native("y")] public uint Y;
        [Native("z")] public uint Z;
        [Native("w")] public uint W;

#if CS2X_SHADER
        [Hlsl("uint4"), Glsl("uvec4"), Msl("uint4")] public extern UInt4(uint x, uint y, uint z, uint w);
        /// <summary>Every component is the value.</summary>
        [Hlsl("(uint4)"), Glsl("uvec4"), Msl("uint4")] public extern UInt4(uint value);
        [Hlsl("uint4"), Glsl("uvec4"), Msl("uint4")] public extern UInt4(UInt3 xyz, uint w);
        [Hlsl("uint4"), Glsl("uvec4"), Msl("uint4")] public extern UInt4(uint x, UInt3 yzw);
        [Hlsl("uint4"), Glsl("uvec4"), Msl("uint4")] public extern UInt4(UInt2 xy, UInt2 zw);
        [Hlsl("uint4"), Glsl("uvec4"), Msl("uint4")] public extern UInt4(UInt2 xy, uint z, uint w);
        [Hlsl("uint4"), Glsl("uvec4"), Msl("uint4")] public extern UInt4(uint x, UInt2 yz, uint w);
        [Hlsl("uint4"), Glsl("uvec4"), Msl("uint4")] public extern UInt4(uint x, uint y, UInt2 zw);

        [Hlsl("(uint4)"), Glsl("uvec4"), Msl("uint4")] public static extern explicit operator UInt4(Float4 value);
        [Hlsl("(uint4)"), Glsl("uvec4"), Msl("uint4")] public static extern explicit operator UInt4(Int4 value);
        [Hlsl("(uint4)"), Glsl("uvec4"), Msl("select(uint4(0u), uint4(1u), $1)")] public static extern explicit operator UInt4(Bool4 value);

        [Native("[]")] public extern uint this[int index] { get; set; }

        [Native("+")] public static extern UInt4 operator +(UInt4 left, UInt4 right);
        [Native("+")] public static extern UInt4 operator +(UInt4 left, uint right);
        [Native("+")] public static extern UInt4 operator +(uint left, UInt4 right);
        [Native("-")] public static extern UInt4 operator -(UInt4 left, UInt4 right);
        [Native("-")] public static extern UInt4 operator -(UInt4 left, uint right);
        [Native("-")] public static extern UInt4 operator -(uint left, UInt4 right);
        [Native("*")] public static extern UInt4 operator *(UInt4 left, UInt4 right);
        [Native("*")] public static extern UInt4 operator *(UInt4 left, uint right);
        [Native("*")] public static extern UInt4 operator *(uint left, UInt4 right);
        [Native("/")] public static extern UInt4 operator /(UInt4 left, UInt4 right);
        [Native("/")] public static extern UInt4 operator /(UInt4 left, uint right);
        [Native("/")] public static extern UInt4 operator /(uint left, UInt4 right);
        [Native("%")] public static extern UInt4 operator %(UInt4 left, UInt4 right);
        [Native("%")] public static extern UInt4 operator %(UInt4 left, uint right);
        [Native("%")] public static extern UInt4 operator %(uint left, UInt4 right);
        [Native("&"), GlslVersion(130, 300)] public static extern UInt4 operator &(UInt4 left, UInt4 right);
        [Native("&"), GlslVersion(130, 300)] public static extern UInt4 operator &(UInt4 left, uint right);
        [Native("&"), GlslVersion(130, 300)] public static extern UInt4 operator &(uint left, UInt4 right);
        [Native("|"), GlslVersion(130, 300)] public static extern UInt4 operator |(UInt4 left, UInt4 right);
        [Native("|"), GlslVersion(130, 300)] public static extern UInt4 operator |(UInt4 left, uint right);
        [Native("|"), GlslVersion(130, 300)] public static extern UInt4 operator |(uint left, UInt4 right);
        [Native("^"), GlslVersion(130, 300)] public static extern UInt4 operator ^(UInt4 left, UInt4 right);
        [Native("^"), GlslVersion(130, 300)] public static extern UInt4 operator ^(UInt4 left, uint right);
        [Native("^"), GlslVersion(130, 300)] public static extern UInt4 operator ^(uint left, UInt4 right);
        [Native("~"), GlslVersion(130, 300)] public static extern UInt4 operator ~(UInt4 value);
        [Native("<<"), GlslVersion(130, 300)] public static extern UInt4 operator <<(UInt4 left, UInt4 right);
        [Native("<<"), GlslVersion(130, 300)] public static extern UInt4 operator <<(UInt4 left, int right);
        [Native(">>"), GlslVersion(130, 300)] public static extern UInt4 operator >>(UInt4 left, UInt4 right);
        [Native(">>"), GlslVersion(130, 300)] public static extern UInt4 operator >>(UInt4 left, int right);
        [Hlsl("<"), Glsl("lessThan"), Msl("<")] public static extern Bool4 operator <(UInt4 left, UInt4 right);
        [Hlsl("<"), Glsl("lessThan($1, uvec4($2))"), Msl("($1 < uint4($2))")] public static extern Bool4 operator <(UInt4 left, uint right);
        [Hlsl("<"), Glsl("lessThan(uvec4($1), $2)"), Msl("(uint4($1) < $2)")] public static extern Bool4 operator <(uint left, UInt4 right);
        [Hlsl(">"), Glsl("greaterThan"), Msl(">")] public static extern Bool4 operator >(UInt4 left, UInt4 right);
        [Hlsl(">"), Glsl("greaterThan($1, uvec4($2))"), Msl("($1 > uint4($2))")] public static extern Bool4 operator >(UInt4 left, uint right);
        [Hlsl(">"), Glsl("greaterThan(uvec4($1), $2)"), Msl("(uint4($1) > $2)")] public static extern Bool4 operator >(uint left, UInt4 right);
        [Hlsl("<="), Glsl("lessThanEqual"), Msl("<=")] public static extern Bool4 operator <=(UInt4 left, UInt4 right);
        [Hlsl("<="), Glsl("lessThanEqual($1, uvec4($2))"), Msl("($1 <= uint4($2))")] public static extern Bool4 operator <=(UInt4 left, uint right);
        [Hlsl("<="), Glsl("lessThanEqual(uvec4($1), $2)"), Msl("(uint4($1) <= $2)")] public static extern Bool4 operator <=(uint left, UInt4 right);
        [Hlsl(">="), Glsl("greaterThanEqual"), Msl(">=")] public static extern Bool4 operator >=(UInt4 left, UInt4 right);
        [Hlsl(">="), Glsl("greaterThanEqual($1, uvec4($2))"), Msl("($1 >= uint4($2))")] public static extern Bool4 operator >=(UInt4 left, uint right);
        [Hlsl(">="), Glsl("greaterThanEqual(uvec4($1), $2)"), Msl("(uint4($1) >= $2)")] public static extern Bool4 operator >=(uint left, UInt4 right);
        [Hlsl("=="), Glsl("equal"), Msl("==")] public static extern Bool4 operator ==(UInt4 left, UInt4 right);
        [Hlsl("=="), Glsl("equal($1, uvec4($2))"), Msl("($1 == uint4($2))")] public static extern Bool4 operator ==(UInt4 left, uint right);
        [Hlsl("=="), Glsl("equal(uvec4($1), $2)"), Msl("(uint4($1) == $2)")] public static extern Bool4 operator ==(uint left, UInt4 right);
        [Hlsl("!="), Glsl("notEqual"), Msl("!=")] public static extern Bool4 operator !=(UInt4 left, UInt4 right);
        [Hlsl("!="), Glsl("notEqual($1, uvec4($2))"), Msl("($1 != uint4($2))")] public static extern Bool4 operator !=(UInt4 left, uint right);
        [Hlsl("!="), Glsl("notEqual(uvec4($1), $2)"), Msl("(uint4($1) != $2)")] public static extern Bool4 operator !=(uint left, UInt4 right);

        [Native("xx")] public extern UInt2 XX { get; }
        [Native("xy")] public extern UInt2 XY { get; set; }
        [Native("xz")] public extern UInt2 XZ { get; set; }
        [Native("xw")] public extern UInt2 XW { get; set; }
        [Native("yx")] public extern UInt2 YX { get; set; }
        [Native("yy")] public extern UInt2 YY { get; }
        [Native("yz")] public extern UInt2 YZ { get; set; }
        [Native("yw")] public extern UInt2 YW { get; set; }
        [Native("zx")] public extern UInt2 ZX { get; set; }
        [Native("zy")] public extern UInt2 ZY { get; set; }
        [Native("zz")] public extern UInt2 ZZ { get; }
        [Native("zw")] public extern UInt2 ZW { get; set; }
        [Native("wx")] public extern UInt2 WX { get; set; }
        [Native("wy")] public extern UInt2 WY { get; set; }
        [Native("wz")] public extern UInt2 WZ { get; set; }
        [Native("ww")] public extern UInt2 WW { get; }
        [Native("xxx")] public extern UInt3 XXX { get; }
        [Native("xxy")] public extern UInt3 XXY { get; }
        [Native("xxz")] public extern UInt3 XXZ { get; }
        [Native("xxw")] public extern UInt3 XXW { get; }
        [Native("xyx")] public extern UInt3 XYX { get; }
        [Native("xyy")] public extern UInt3 XYY { get; }
        [Native("xyz")] public extern UInt3 XYZ { get; set; }
        [Native("xyw")] public extern UInt3 XYW { get; set; }
        [Native("xzx")] public extern UInt3 XZX { get; }
        [Native("xzy")] public extern UInt3 XZY { get; set; }
        [Native("xzz")] public extern UInt3 XZZ { get; }
        [Native("xzw")] public extern UInt3 XZW { get; set; }
        [Native("xwx")] public extern UInt3 XWX { get; }
        [Native("xwy")] public extern UInt3 XWY { get; set; }
        [Native("xwz")] public extern UInt3 XWZ { get; set; }
        [Native("xww")] public extern UInt3 XWW { get; }
        [Native("yxx")] public extern UInt3 YXX { get; }
        [Native("yxy")] public extern UInt3 YXY { get; }
        [Native("yxz")] public extern UInt3 YXZ { get; set; }
        [Native("yxw")] public extern UInt3 YXW { get; set; }
        [Native("yyx")] public extern UInt3 YYX { get; }
        [Native("yyy")] public extern UInt3 YYY { get; }
        [Native("yyz")] public extern UInt3 YYZ { get; }
        [Native("yyw")] public extern UInt3 YYW { get; }
        [Native("yzx")] public extern UInt3 YZX { get; set; }
        [Native("yzy")] public extern UInt3 YZY { get; }
        [Native("yzz")] public extern UInt3 YZZ { get; }
        [Native("yzw")] public extern UInt3 YZW { get; set; }
        [Native("ywx")] public extern UInt3 YWX { get; set; }
        [Native("ywy")] public extern UInt3 YWY { get; }
        [Native("ywz")] public extern UInt3 YWZ { get; set; }
        [Native("yww")] public extern UInt3 YWW { get; }
        [Native("zxx")] public extern UInt3 ZXX { get; }
        [Native("zxy")] public extern UInt3 ZXY { get; set; }
        [Native("zxz")] public extern UInt3 ZXZ { get; }
        [Native("zxw")] public extern UInt3 ZXW { get; set; }
        [Native("zyx")] public extern UInt3 ZYX { get; set; }
        [Native("zyy")] public extern UInt3 ZYY { get; }
        [Native("zyz")] public extern UInt3 ZYZ { get; }
        [Native("zyw")] public extern UInt3 ZYW { get; set; }
        [Native("zzx")] public extern UInt3 ZZX { get; }
        [Native("zzy")] public extern UInt3 ZZY { get; }
        [Native("zzz")] public extern UInt3 ZZZ { get; }
        [Native("zzw")] public extern UInt3 ZZW { get; }
        [Native("zwx")] public extern UInt3 ZWX { get; set; }
        [Native("zwy")] public extern UInt3 ZWY { get; set; }
        [Native("zwz")] public extern UInt3 ZWZ { get; }
        [Native("zww")] public extern UInt3 ZWW { get; }
        [Native("wxx")] public extern UInt3 WXX { get; }
        [Native("wxy")] public extern UInt3 WXY { get; set; }
        [Native("wxz")] public extern UInt3 WXZ { get; set; }
        [Native("wxw")] public extern UInt3 WXW { get; }
        [Native("wyx")] public extern UInt3 WYX { get; set; }
        [Native("wyy")] public extern UInt3 WYY { get; }
        [Native("wyz")] public extern UInt3 WYZ { get; set; }
        [Native("wyw")] public extern UInt3 WYW { get; }
        [Native("wzx")] public extern UInt3 WZX { get; set; }
        [Native("wzy")] public extern UInt3 WZY { get; set; }
        [Native("wzz")] public extern UInt3 WZZ { get; }
        [Native("wzw")] public extern UInt3 WZW { get; }
        [Native("wwx")] public extern UInt3 WWX { get; }
        [Native("wwy")] public extern UInt3 WWY { get; }
        [Native("wwz")] public extern UInt3 WWZ { get; }
        [Native("www")] public extern UInt3 WWW { get; }
        [Native("xxxx")] public extern UInt4 XXXX { get; }
        [Native("xxxy")] public extern UInt4 XXXY { get; }
        [Native("xxxz")] public extern UInt4 XXXZ { get; }
        [Native("xxxw")] public extern UInt4 XXXW { get; }
        [Native("xxyx")] public extern UInt4 XXYX { get; }
        [Native("xxyy")] public extern UInt4 XXYY { get; }
        [Native("xxyz")] public extern UInt4 XXYZ { get; }
        [Native("xxyw")] public extern UInt4 XXYW { get; }
        [Native("xxzx")] public extern UInt4 XXZX { get; }
        [Native("xxzy")] public extern UInt4 XXZY { get; }
        [Native("xxzz")] public extern UInt4 XXZZ { get; }
        [Native("xxzw")] public extern UInt4 XXZW { get; }
        [Native("xxwx")] public extern UInt4 XXWX { get; }
        [Native("xxwy")] public extern UInt4 XXWY { get; }
        [Native("xxwz")] public extern UInt4 XXWZ { get; }
        [Native("xxww")] public extern UInt4 XXWW { get; }
        [Native("xyxx")] public extern UInt4 XYXX { get; }
        [Native("xyxy")] public extern UInt4 XYXY { get; }
        [Native("xyxz")] public extern UInt4 XYXZ { get; }
        [Native("xyxw")] public extern UInt4 XYXW { get; }
        [Native("xyyx")] public extern UInt4 XYYX { get; }
        [Native("xyyy")] public extern UInt4 XYYY { get; }
        [Native("xyyz")] public extern UInt4 XYYZ { get; }
        [Native("xyyw")] public extern UInt4 XYYW { get; }
        [Native("xyzx")] public extern UInt4 XYZX { get; }
        [Native("xyzy")] public extern UInt4 XYZY { get; }
        [Native("xyzz")] public extern UInt4 XYZZ { get; }
        [Native("xyzw")] public extern UInt4 XYZW { get; set; }
        [Native("xywx")] public extern UInt4 XYWX { get; }
        [Native("xywy")] public extern UInt4 XYWY { get; }
        [Native("xywz")] public extern UInt4 XYWZ { get; set; }
        [Native("xyww")] public extern UInt4 XYWW { get; }
        [Native("xzxx")] public extern UInt4 XZXX { get; }
        [Native("xzxy")] public extern UInt4 XZXY { get; }
        [Native("xzxz")] public extern UInt4 XZXZ { get; }
        [Native("xzxw")] public extern UInt4 XZXW { get; }
        [Native("xzyx")] public extern UInt4 XZYX { get; }
        [Native("xzyy")] public extern UInt4 XZYY { get; }
        [Native("xzyz")] public extern UInt4 XZYZ { get; }
        [Native("xzyw")] public extern UInt4 XZYW { get; set; }
        [Native("xzzx")] public extern UInt4 XZZX { get; }
        [Native("xzzy")] public extern UInt4 XZZY { get; }
        [Native("xzzz")] public extern UInt4 XZZZ { get; }
        [Native("xzzw")] public extern UInt4 XZZW { get; }
        [Native("xzwx")] public extern UInt4 XZWX { get; }
        [Native("xzwy")] public extern UInt4 XZWY { get; set; }
        [Native("xzwz")] public extern UInt4 XZWZ { get; }
        [Native("xzww")] public extern UInt4 XZWW { get; }
        [Native("xwxx")] public extern UInt4 XWXX { get; }
        [Native("xwxy")] public extern UInt4 XWXY { get; }
        [Native("xwxz")] public extern UInt4 XWXZ { get; }
        [Native("xwxw")] public extern UInt4 XWXW { get; }
        [Native("xwyx")] public extern UInt4 XWYX { get; }
        [Native("xwyy")] public extern UInt4 XWYY { get; }
        [Native("xwyz")] public extern UInt4 XWYZ { get; set; }
        [Native("xwyw")] public extern UInt4 XWYW { get; }
        [Native("xwzx")] public extern UInt4 XWZX { get; }
        [Native("xwzy")] public extern UInt4 XWZY { get; set; }
        [Native("xwzz")] public extern UInt4 XWZZ { get; }
        [Native("xwzw")] public extern UInt4 XWZW { get; }
        [Native("xwwx")] public extern UInt4 XWWX { get; }
        [Native("xwwy")] public extern UInt4 XWWY { get; }
        [Native("xwwz")] public extern UInt4 XWWZ { get; }
        [Native("xwww")] public extern UInt4 XWWW { get; }
        [Native("yxxx")] public extern UInt4 YXXX { get; }
        [Native("yxxy")] public extern UInt4 YXXY { get; }
        [Native("yxxz")] public extern UInt4 YXXZ { get; }
        [Native("yxxw")] public extern UInt4 YXXW { get; }
        [Native("yxyx")] public extern UInt4 YXYX { get; }
        [Native("yxyy")] public extern UInt4 YXYY { get; }
        [Native("yxyz")] public extern UInt4 YXYZ { get; }
        [Native("yxyw")] public extern UInt4 YXYW { get; }
        [Native("yxzx")] public extern UInt4 YXZX { get; }
        [Native("yxzy")] public extern UInt4 YXZY { get; }
        [Native("yxzz")] public extern UInt4 YXZZ { get; }
        [Native("yxzw")] public extern UInt4 YXZW { get; set; }
        [Native("yxwx")] public extern UInt4 YXWX { get; }
        [Native("yxwy")] public extern UInt4 YXWY { get; }
        [Native("yxwz")] public extern UInt4 YXWZ { get; set; }
        [Native("yxww")] public extern UInt4 YXWW { get; }
        [Native("yyxx")] public extern UInt4 YYXX { get; }
        [Native("yyxy")] public extern UInt4 YYXY { get; }
        [Native("yyxz")] public extern UInt4 YYXZ { get; }
        [Native("yyxw")] public extern UInt4 YYXW { get; }
        [Native("yyyx")] public extern UInt4 YYYX { get; }
        [Native("yyyy")] public extern UInt4 YYYY { get; }
        [Native("yyyz")] public extern UInt4 YYYZ { get; }
        [Native("yyyw")] public extern UInt4 YYYW { get; }
        [Native("yyzx")] public extern UInt4 YYZX { get; }
        [Native("yyzy")] public extern UInt4 YYZY { get; }
        [Native("yyzz")] public extern UInt4 YYZZ { get; }
        [Native("yyzw")] public extern UInt4 YYZW { get; }
        [Native("yywx")] public extern UInt4 YYWX { get; }
        [Native("yywy")] public extern UInt4 YYWY { get; }
        [Native("yywz")] public extern UInt4 YYWZ { get; }
        [Native("yyww")] public extern UInt4 YYWW { get; }
        [Native("yzxx")] public extern UInt4 YZXX { get; }
        [Native("yzxy")] public extern UInt4 YZXY { get; }
        [Native("yzxz")] public extern UInt4 YZXZ { get; }
        [Native("yzxw")] public extern UInt4 YZXW { get; set; }
        [Native("yzyx")] public extern UInt4 YZYX { get; }
        [Native("yzyy")] public extern UInt4 YZYY { get; }
        [Native("yzyz")] public extern UInt4 YZYZ { get; }
        [Native("yzyw")] public extern UInt4 YZYW { get; }
        [Native("yzzx")] public extern UInt4 YZZX { get; }
        [Native("yzzy")] public extern UInt4 YZZY { get; }
        [Native("yzzz")] public extern UInt4 YZZZ { get; }
        [Native("yzzw")] public extern UInt4 YZZW { get; }
        [Native("yzwx")] public extern UInt4 YZWX { get; set; }
        [Native("yzwy")] public extern UInt4 YZWY { get; }
        [Native("yzwz")] public extern UInt4 YZWZ { get; }
        [Native("yzww")] public extern UInt4 YZWW { get; }
        [Native("ywxx")] public extern UInt4 YWXX { get; }
        [Native("ywxy")] public extern UInt4 YWXY { get; }
        [Native("ywxz")] public extern UInt4 YWXZ { get; set; }
        [Native("ywxw")] public extern UInt4 YWXW { get; }
        [Native("ywyx")] public extern UInt4 YWYX { get; }
        [Native("ywyy")] public extern UInt4 YWYY { get; }
        [Native("ywyz")] public extern UInt4 YWYZ { get; }
        [Native("ywyw")] public extern UInt4 YWYW { get; }
        [Native("ywzx")] public extern UInt4 YWZX { get; set; }
        [Native("ywzy")] public extern UInt4 YWZY { get; }
        [Native("ywzz")] public extern UInt4 YWZZ { get; }
        [Native("ywzw")] public extern UInt4 YWZW { get; }
        [Native("ywwx")] public extern UInt4 YWWX { get; }
        [Native("ywwy")] public extern UInt4 YWWY { get; }
        [Native("ywwz")] public extern UInt4 YWWZ { get; }
        [Native("ywww")] public extern UInt4 YWWW { get; }
        [Native("zxxx")] public extern UInt4 ZXXX { get; }
        [Native("zxxy")] public extern UInt4 ZXXY { get; }
        [Native("zxxz")] public extern UInt4 ZXXZ { get; }
        [Native("zxxw")] public extern UInt4 ZXXW { get; }
        [Native("zxyx")] public extern UInt4 ZXYX { get; }
        [Native("zxyy")] public extern UInt4 ZXYY { get; }
        [Native("zxyz")] public extern UInt4 ZXYZ { get; }
        [Native("zxyw")] public extern UInt4 ZXYW { get; set; }
        [Native("zxzx")] public extern UInt4 ZXZX { get; }
        [Native("zxzy")] public extern UInt4 ZXZY { get; }
        [Native("zxzz")] public extern UInt4 ZXZZ { get; }
        [Native("zxzw")] public extern UInt4 ZXZW { get; }
        [Native("zxwx")] public extern UInt4 ZXWX { get; }
        [Native("zxwy")] public extern UInt4 ZXWY { get; set; }
        [Native("zxwz")] public extern UInt4 ZXWZ { get; }
        [Native("zxww")] public extern UInt4 ZXWW { get; }
        [Native("zyxx")] public extern UInt4 ZYXX { get; }
        [Native("zyxy")] public extern UInt4 ZYXY { get; }
        [Native("zyxz")] public extern UInt4 ZYXZ { get; }
        [Native("zyxw")] public extern UInt4 ZYXW { get; set; }
        [Native("zyyx")] public extern UInt4 ZYYX { get; }
        [Native("zyyy")] public extern UInt4 ZYYY { get; }
        [Native("zyyz")] public extern UInt4 ZYYZ { get; }
        [Native("zyyw")] public extern UInt4 ZYYW { get; }
        [Native("zyzx")] public extern UInt4 ZYZX { get; }
        [Native("zyzy")] public extern UInt4 ZYZY { get; }
        [Native("zyzz")] public extern UInt4 ZYZZ { get; }
        [Native("zyzw")] public extern UInt4 ZYZW { get; }
        [Native("zywx")] public extern UInt4 ZYWX { get; set; }
        [Native("zywy")] public extern UInt4 ZYWY { get; }
        [Native("zywz")] public extern UInt4 ZYWZ { get; }
        [Native("zyww")] public extern UInt4 ZYWW { get; }
        [Native("zzxx")] public extern UInt4 ZZXX { get; }
        [Native("zzxy")] public extern UInt4 ZZXY { get; }
        [Native("zzxz")] public extern UInt4 ZZXZ { get; }
        [Native("zzxw")] public extern UInt4 ZZXW { get; }
        [Native("zzyx")] public extern UInt4 ZZYX { get; }
        [Native("zzyy")] public extern UInt4 ZZYY { get; }
        [Native("zzyz")] public extern UInt4 ZZYZ { get; }
        [Native("zzyw")] public extern UInt4 ZZYW { get; }
        [Native("zzzx")] public extern UInt4 ZZZX { get; }
        [Native("zzzy")] public extern UInt4 ZZZY { get; }
        [Native("zzzz")] public extern UInt4 ZZZZ { get; }
        [Native("zzzw")] public extern UInt4 ZZZW { get; }
        [Native("zzwx")] public extern UInt4 ZZWX { get; }
        [Native("zzwy")] public extern UInt4 ZZWY { get; }
        [Native("zzwz")] public extern UInt4 ZZWZ { get; }
        [Native("zzww")] public extern UInt4 ZZWW { get; }
        [Native("zwxx")] public extern UInt4 ZWXX { get; }
        [Native("zwxy")] public extern UInt4 ZWXY { get; set; }
        [Native("zwxz")] public extern UInt4 ZWXZ { get; }
        [Native("zwxw")] public extern UInt4 ZWXW { get; }
        [Native("zwyx")] public extern UInt4 ZWYX { get; set; }
        [Native("zwyy")] public extern UInt4 ZWYY { get; }
        [Native("zwyz")] public extern UInt4 ZWYZ { get; }
        [Native("zwyw")] public extern UInt4 ZWYW { get; }
        [Native("zwzx")] public extern UInt4 ZWZX { get; }
        [Native("zwzy")] public extern UInt4 ZWZY { get; }
        [Native("zwzz")] public extern UInt4 ZWZZ { get; }
        [Native("zwzw")] public extern UInt4 ZWZW { get; }
        [Native("zwwx")] public extern UInt4 ZWWX { get; }
        [Native("zwwy")] public extern UInt4 ZWWY { get; }
        [Native("zwwz")] public extern UInt4 ZWWZ { get; }
        [Native("zwww")] public extern UInt4 ZWWW { get; }
        [Native("wxxx")] public extern UInt4 WXXX { get; }
        [Native("wxxy")] public extern UInt4 WXXY { get; }
        [Native("wxxz")] public extern UInt4 WXXZ { get; }
        [Native("wxxw")] public extern UInt4 WXXW { get; }
        [Native("wxyx")] public extern UInt4 WXYX { get; }
        [Native("wxyy")] public extern UInt4 WXYY { get; }
        [Native("wxyz")] public extern UInt4 WXYZ { get; set; }
        [Native("wxyw")] public extern UInt4 WXYW { get; }
        [Native("wxzx")] public extern UInt4 WXZX { get; }
        [Native("wxzy")] public extern UInt4 WXZY { get; set; }
        [Native("wxzz")] public extern UInt4 WXZZ { get; }
        [Native("wxzw")] public extern UInt4 WXZW { get; }
        [Native("wxwx")] public extern UInt4 WXWX { get; }
        [Native("wxwy")] public extern UInt4 WXWY { get; }
        [Native("wxwz")] public extern UInt4 WXWZ { get; }
        [Native("wxww")] public extern UInt4 WXWW { get; }
        [Native("wyxx")] public extern UInt4 WYXX { get; }
        [Native("wyxy")] public extern UInt4 WYXY { get; }
        [Native("wyxz")] public extern UInt4 WYXZ { get; set; }
        [Native("wyxw")] public extern UInt4 WYXW { get; }
        [Native("wyyx")] public extern UInt4 WYYX { get; }
        [Native("wyyy")] public extern UInt4 WYYY { get; }
        [Native("wyyz")] public extern UInt4 WYYZ { get; }
        [Native("wyyw")] public extern UInt4 WYYW { get; }
        [Native("wyzx")] public extern UInt4 WYZX { get; set; }
        [Native("wyzy")] public extern UInt4 WYZY { get; }
        [Native("wyzz")] public extern UInt4 WYZZ { get; }
        [Native("wyzw")] public extern UInt4 WYZW { get; }
        [Native("wywx")] public extern UInt4 WYWX { get; }
        [Native("wywy")] public extern UInt4 WYWY { get; }
        [Native("wywz")] public extern UInt4 WYWZ { get; }
        [Native("wyww")] public extern UInt4 WYWW { get; }
        [Native("wzxx")] public extern UInt4 WZXX { get; }
        [Native("wzxy")] public extern UInt4 WZXY { get; set; }
        [Native("wzxz")] public extern UInt4 WZXZ { get; }
        [Native("wzxw")] public extern UInt4 WZXW { get; }
        [Native("wzyx")] public extern UInt4 WZYX { get; set; }
        [Native("wzyy")] public extern UInt4 WZYY { get; }
        [Native("wzyz")] public extern UInt4 WZYZ { get; }
        [Native("wzyw")] public extern UInt4 WZYW { get; }
        [Native("wzzx")] public extern UInt4 WZZX { get; }
        [Native("wzzy")] public extern UInt4 WZZY { get; }
        [Native("wzzz")] public extern UInt4 WZZZ { get; }
        [Native("wzzw")] public extern UInt4 WZZW { get; }
        [Native("wzwx")] public extern UInt4 WZWX { get; }
        [Native("wzwy")] public extern UInt4 WZWY { get; }
        [Native("wzwz")] public extern UInt4 WZWZ { get; }
        [Native("wzww")] public extern UInt4 WZWW { get; }
        [Native("wwxx")] public extern UInt4 WWXX { get; }
        [Native("wwxy")] public extern UInt4 WWXY { get; }
        [Native("wwxz")] public extern UInt4 WWXZ { get; }
        [Native("wwxw")] public extern UInt4 WWXW { get; }
        [Native("wwyx")] public extern UInt4 WWYX { get; }
        [Native("wwyy")] public extern UInt4 WWYY { get; }
        [Native("wwyz")] public extern UInt4 WWYZ { get; }
        [Native("wwyw")] public extern UInt4 WWYW { get; }
        [Native("wwzx")] public extern UInt4 WWZX { get; }
        [Native("wwzy")] public extern UInt4 WWZY { get; }
        [Native("wwzz")] public extern UInt4 WWZZ { get; }
        [Native("wwzw")] public extern UInt4 WWZW { get; }
        [Native("wwwx")] public extern UInt4 WWWX { get; }
        [Native("wwwy")] public extern UInt4 WWWY { get; }
        [Native("wwwz")] public extern UInt4 WWWZ { get; }
        [Native("wwww")] public extern UInt4 WWWW { get; }
#else
        public UInt4(uint x, uint y, uint z, uint w) { X = x; Y = y; Z = z; W = w; }
        /// <summary>Every component is the value.</summary>
        public UInt4(uint value) { X = value; Y = value; Z = value; W = value; }
        public UInt4(UInt3 xyz, uint w) { X = xyz.X; Y = xyz.Y; Z = xyz.Z; W = w; }
        public UInt4(uint x, UInt3 yzw) { X = x; Y = yzw.X; Z = yzw.Y; W = yzw.Z; }
        public UInt4(UInt2 xy, UInt2 zw) { X = xy.X; Y = xy.Y; Z = zw.X; W = zw.Y; }
        public UInt4(UInt2 xy, uint z, uint w) { X = xy.X; Y = xy.Y; Z = z; W = w; }
        public UInt4(uint x, UInt2 yz, uint w) { X = x; Y = yz.X; Z = yz.Y; W = w; }
        public UInt4(uint x, uint y, UInt2 zw) { X = x; Y = y; Z = zw.X; W = zw.Y; }

        public static explicit operator UInt4(Float4 value) { return new UInt4((uint)value.X, (uint)value.Y, (uint)value.Z, (uint)value.W); }
        public static explicit operator UInt4(Int4 value) { return new UInt4((uint)value.X, (uint)value.Y, (uint)value.Z, (uint)value.W); }
        public static explicit operator UInt4(Bool4 value) { return new UInt4(value.X ? 1u : 0u, value.Y ? 1u : 0u, value.Z ? 1u : 0u, value.W ? 1u : 0u); }

        public uint this[int index]
        {
            get { switch (index) { case 0: return X; case 1: return Y; case 2: return Z; case 3: return W; default: throw new IndexOutOfRangeException(); } }
            set { switch (index) { case 0: X = value; break; case 1: Y = value; break; case 2: Z = value; break; case 3: W = value; break; default: throw new IndexOutOfRangeException(); } }
        }

        public static UInt4 operator +(UInt4 left, UInt4 right) { return new UInt4(left.X + right.X, left.Y + right.Y, left.Z + right.Z, left.W + right.W); }
        public static UInt4 operator +(UInt4 left, uint right) { return new UInt4(left.X + right, left.Y + right, left.Z + right, left.W + right); }
        public static UInt4 operator +(uint left, UInt4 right) { return new UInt4(left + right.X, left + right.Y, left + right.Z, left + right.W); }
        public static UInt4 operator -(UInt4 left, UInt4 right) { return new UInt4(left.X - right.X, left.Y - right.Y, left.Z - right.Z, left.W - right.W); }
        public static UInt4 operator -(UInt4 left, uint right) { return new UInt4(left.X - right, left.Y - right, left.Z - right, left.W - right); }
        public static UInt4 operator -(uint left, UInt4 right) { return new UInt4(left - right.X, left - right.Y, left - right.Z, left - right.W); }
        public static UInt4 operator *(UInt4 left, UInt4 right) { return new UInt4(left.X * right.X, left.Y * right.Y, left.Z * right.Z, left.W * right.W); }
        public static UInt4 operator *(UInt4 left, uint right) { return new UInt4(left.X * right, left.Y * right, left.Z * right, left.W * right); }
        public static UInt4 operator *(uint left, UInt4 right) { return new UInt4(left * right.X, left * right.Y, left * right.Z, left * right.W); }
        public static UInt4 operator /(UInt4 left, UInt4 right) { return new UInt4(left.X / right.X, left.Y / right.Y, left.Z / right.Z, left.W / right.W); }
        public static UInt4 operator /(UInt4 left, uint right) { return new UInt4(left.X / right, left.Y / right, left.Z / right, left.W / right); }
        public static UInt4 operator /(uint left, UInt4 right) { return new UInt4(left / right.X, left / right.Y, left / right.Z, left / right.W); }
        public static UInt4 operator %(UInt4 left, UInt4 right) { return new UInt4(left.X % right.X, left.Y % right.Y, left.Z % right.Z, left.W % right.W); }
        public static UInt4 operator %(UInt4 left, uint right) { return new UInt4(left.X % right, left.Y % right, left.Z % right, left.W % right); }
        public static UInt4 operator %(uint left, UInt4 right) { return new UInt4(left % right.X, left % right.Y, left % right.Z, left % right.W); }
        public static UInt4 operator &(UInt4 left, UInt4 right) { return new UInt4(left.X & right.X, left.Y & right.Y, left.Z & right.Z, left.W & right.W); }
        public static UInt4 operator &(UInt4 left, uint right) { return new UInt4(left.X & right, left.Y & right, left.Z & right, left.W & right); }
        public static UInt4 operator &(uint left, UInt4 right) { return new UInt4(left & right.X, left & right.Y, left & right.Z, left & right.W); }
        public static UInt4 operator |(UInt4 left, UInt4 right) { return new UInt4(left.X | right.X, left.Y | right.Y, left.Z | right.Z, left.W | right.W); }
        public static UInt4 operator |(UInt4 left, uint right) { return new UInt4(left.X | right, left.Y | right, left.Z | right, left.W | right); }
        public static UInt4 operator |(uint left, UInt4 right) { return new UInt4(left | right.X, left | right.Y, left | right.Z, left | right.W); }
        public static UInt4 operator ^(UInt4 left, UInt4 right) { return new UInt4(left.X ^ right.X, left.Y ^ right.Y, left.Z ^ right.Z, left.W ^ right.W); }
        public static UInt4 operator ^(UInt4 left, uint right) { return new UInt4(left.X ^ right, left.Y ^ right, left.Z ^ right, left.W ^ right); }
        public static UInt4 operator ^(uint left, UInt4 right) { return new UInt4(left ^ right.X, left ^ right.Y, left ^ right.Z, left ^ right.W); }
        public static UInt4 operator ~(UInt4 value) { return new UInt4(~value.X, ~value.Y, ~value.Z, ~value.W); }
        public static UInt4 operator <<(UInt4 left, UInt4 right) { return new UInt4(left.X << (int)right.X, left.Y << (int)right.Y, left.Z << (int)right.Z, left.W << (int)right.W); }
        public static UInt4 operator <<(UInt4 left, int right) { return new UInt4(left.X << right, left.Y << right, left.Z << right, left.W << right); }
        public static UInt4 operator >>(UInt4 left, UInt4 right) { return new UInt4(left.X >> (int)right.X, left.Y >> (int)right.Y, left.Z >> (int)right.Z, left.W >> (int)right.W); }
        public static UInt4 operator >>(UInt4 left, int right) { return new UInt4(left.X >> right, left.Y >> right, left.Z >> right, left.W >> right); }
        public static Bool4 operator <(UInt4 left, UInt4 right) { return new Bool4(left.X < right.X, left.Y < right.Y, left.Z < right.Z, left.W < right.W); }
        public static Bool4 operator <(UInt4 left, uint right) { return new Bool4(left.X < right, left.Y < right, left.Z < right, left.W < right); }
        public static Bool4 operator <(uint left, UInt4 right) { return new Bool4(left < right.X, left < right.Y, left < right.Z, left < right.W); }
        public static Bool4 operator >(UInt4 left, UInt4 right) { return new Bool4(left.X > right.X, left.Y > right.Y, left.Z > right.Z, left.W > right.W); }
        public static Bool4 operator >(UInt4 left, uint right) { return new Bool4(left.X > right, left.Y > right, left.Z > right, left.W > right); }
        public static Bool4 operator >(uint left, UInt4 right) { return new Bool4(left > right.X, left > right.Y, left > right.Z, left > right.W); }
        public static Bool4 operator <=(UInt4 left, UInt4 right) { return new Bool4(left.X <= right.X, left.Y <= right.Y, left.Z <= right.Z, left.W <= right.W); }
        public static Bool4 operator <=(UInt4 left, uint right) { return new Bool4(left.X <= right, left.Y <= right, left.Z <= right, left.W <= right); }
        public static Bool4 operator <=(uint left, UInt4 right) { return new Bool4(left <= right.X, left <= right.Y, left <= right.Z, left <= right.W); }
        public static Bool4 operator >=(UInt4 left, UInt4 right) { return new Bool4(left.X >= right.X, left.Y >= right.Y, left.Z >= right.Z, left.W >= right.W); }
        public static Bool4 operator >=(UInt4 left, uint right) { return new Bool4(left.X >= right, left.Y >= right, left.Z >= right, left.W >= right); }
        public static Bool4 operator >=(uint left, UInt4 right) { return new Bool4(left >= right.X, left >= right.Y, left >= right.Z, left >= right.W); }
        public static Bool4 operator ==(UInt4 left, UInt4 right) { return new Bool4(left.X == right.X, left.Y == right.Y, left.Z == right.Z, left.W == right.W); }
        public static Bool4 operator ==(UInt4 left, uint right) { return new Bool4(left.X == right, left.Y == right, left.Z == right, left.W == right); }
        public static Bool4 operator ==(uint left, UInt4 right) { return new Bool4(left == right.X, left == right.Y, left == right.Z, left == right.W); }
        public static Bool4 operator !=(UInt4 left, UInt4 right) { return new Bool4(left.X != right.X, left.Y != right.Y, left.Z != right.Z, left.W != right.W); }
        public static Bool4 operator !=(UInt4 left, uint right) { return new Bool4(left.X != right, left.Y != right, left.Z != right, left.W != right); }
        public static Bool4 operator !=(uint left, UInt4 right) { return new Bool4(left != right.X, left != right.Y, left != right.Z, left != right.W); }

        public UInt2 XX { get { return new UInt2(X, X); } }
        public UInt2 XY { get { return new UInt2(X, Y); } set { X = value.X; Y = value.Y; } }
        public UInt2 XZ { get { return new UInt2(X, Z); } set { X = value.X; Z = value.Y; } }
        public UInt2 XW { get { return new UInt2(X, W); } set { X = value.X; W = value.Y; } }
        public UInt2 YX { get { return new UInt2(Y, X); } set { Y = value.X; X = value.Y; } }
        public UInt2 YY { get { return new UInt2(Y, Y); } }
        public UInt2 YZ { get { return new UInt2(Y, Z); } set { Y = value.X; Z = value.Y; } }
        public UInt2 YW { get { return new UInt2(Y, W); } set { Y = value.X; W = value.Y; } }
        public UInt2 ZX { get { return new UInt2(Z, X); } set { Z = value.X; X = value.Y; } }
        public UInt2 ZY { get { return new UInt2(Z, Y); } set { Z = value.X; Y = value.Y; } }
        public UInt2 ZZ { get { return new UInt2(Z, Z); } }
        public UInt2 ZW { get { return new UInt2(Z, W); } set { Z = value.X; W = value.Y; } }
        public UInt2 WX { get { return new UInt2(W, X); } set { W = value.X; X = value.Y; } }
        public UInt2 WY { get { return new UInt2(W, Y); } set { W = value.X; Y = value.Y; } }
        public UInt2 WZ { get { return new UInt2(W, Z); } set { W = value.X; Z = value.Y; } }
        public UInt2 WW { get { return new UInt2(W, W); } }
        public UInt3 XXX { get { return new UInt3(X, X, X); } }
        public UInt3 XXY { get { return new UInt3(X, X, Y); } }
        public UInt3 XXZ { get { return new UInt3(X, X, Z); } }
        public UInt3 XXW { get { return new UInt3(X, X, W); } }
        public UInt3 XYX { get { return new UInt3(X, Y, X); } }
        public UInt3 XYY { get { return new UInt3(X, Y, Y); } }
        public UInt3 XYZ { get { return new UInt3(X, Y, Z); } set { X = value.X; Y = value.Y; Z = value.Z; } }
        public UInt3 XYW { get { return new UInt3(X, Y, W); } set { X = value.X; Y = value.Y; W = value.Z; } }
        public UInt3 XZX { get { return new UInt3(X, Z, X); } }
        public UInt3 XZY { get { return new UInt3(X, Z, Y); } set { X = value.X; Z = value.Y; Y = value.Z; } }
        public UInt3 XZZ { get { return new UInt3(X, Z, Z); } }
        public UInt3 XZW { get { return new UInt3(X, Z, W); } set { X = value.X; Z = value.Y; W = value.Z; } }
        public UInt3 XWX { get { return new UInt3(X, W, X); } }
        public UInt3 XWY { get { return new UInt3(X, W, Y); } set { X = value.X; W = value.Y; Y = value.Z; } }
        public UInt3 XWZ { get { return new UInt3(X, W, Z); } set { X = value.X; W = value.Y; Z = value.Z; } }
        public UInt3 XWW { get { return new UInt3(X, W, W); } }
        public UInt3 YXX { get { return new UInt3(Y, X, X); } }
        public UInt3 YXY { get { return new UInt3(Y, X, Y); } }
        public UInt3 YXZ { get { return new UInt3(Y, X, Z); } set { Y = value.X; X = value.Y; Z = value.Z; } }
        public UInt3 YXW { get { return new UInt3(Y, X, W); } set { Y = value.X; X = value.Y; W = value.Z; } }
        public UInt3 YYX { get { return new UInt3(Y, Y, X); } }
        public UInt3 YYY { get { return new UInt3(Y, Y, Y); } }
        public UInt3 YYZ { get { return new UInt3(Y, Y, Z); } }
        public UInt3 YYW { get { return new UInt3(Y, Y, W); } }
        public UInt3 YZX { get { return new UInt3(Y, Z, X); } set { Y = value.X; Z = value.Y; X = value.Z; } }
        public UInt3 YZY { get { return new UInt3(Y, Z, Y); } }
        public UInt3 YZZ { get { return new UInt3(Y, Z, Z); } }
        public UInt3 YZW { get { return new UInt3(Y, Z, W); } set { Y = value.X; Z = value.Y; W = value.Z; } }
        public UInt3 YWX { get { return new UInt3(Y, W, X); } set { Y = value.X; W = value.Y; X = value.Z; } }
        public UInt3 YWY { get { return new UInt3(Y, W, Y); } }
        public UInt3 YWZ { get { return new UInt3(Y, W, Z); } set { Y = value.X; W = value.Y; Z = value.Z; } }
        public UInt3 YWW { get { return new UInt3(Y, W, W); } }
        public UInt3 ZXX { get { return new UInt3(Z, X, X); } }
        public UInt3 ZXY { get { return new UInt3(Z, X, Y); } set { Z = value.X; X = value.Y; Y = value.Z; } }
        public UInt3 ZXZ { get { return new UInt3(Z, X, Z); } }
        public UInt3 ZXW { get { return new UInt3(Z, X, W); } set { Z = value.X; X = value.Y; W = value.Z; } }
        public UInt3 ZYX { get { return new UInt3(Z, Y, X); } set { Z = value.X; Y = value.Y; X = value.Z; } }
        public UInt3 ZYY { get { return new UInt3(Z, Y, Y); } }
        public UInt3 ZYZ { get { return new UInt3(Z, Y, Z); } }
        public UInt3 ZYW { get { return new UInt3(Z, Y, W); } set { Z = value.X; Y = value.Y; W = value.Z; } }
        public UInt3 ZZX { get { return new UInt3(Z, Z, X); } }
        public UInt3 ZZY { get { return new UInt3(Z, Z, Y); } }
        public UInt3 ZZZ { get { return new UInt3(Z, Z, Z); } }
        public UInt3 ZZW { get { return new UInt3(Z, Z, W); } }
        public UInt3 ZWX { get { return new UInt3(Z, W, X); } set { Z = value.X; W = value.Y; X = value.Z; } }
        public UInt3 ZWY { get { return new UInt3(Z, W, Y); } set { Z = value.X; W = value.Y; Y = value.Z; } }
        public UInt3 ZWZ { get { return new UInt3(Z, W, Z); } }
        public UInt3 ZWW { get { return new UInt3(Z, W, W); } }
        public UInt3 WXX { get { return new UInt3(W, X, X); } }
        public UInt3 WXY { get { return new UInt3(W, X, Y); } set { W = value.X; X = value.Y; Y = value.Z; } }
        public UInt3 WXZ { get { return new UInt3(W, X, Z); } set { W = value.X; X = value.Y; Z = value.Z; } }
        public UInt3 WXW { get { return new UInt3(W, X, W); } }
        public UInt3 WYX { get { return new UInt3(W, Y, X); } set { W = value.X; Y = value.Y; X = value.Z; } }
        public UInt3 WYY { get { return new UInt3(W, Y, Y); } }
        public UInt3 WYZ { get { return new UInt3(W, Y, Z); } set { W = value.X; Y = value.Y; Z = value.Z; } }
        public UInt3 WYW { get { return new UInt3(W, Y, W); } }
        public UInt3 WZX { get { return new UInt3(W, Z, X); } set { W = value.X; Z = value.Y; X = value.Z; } }
        public UInt3 WZY { get { return new UInt3(W, Z, Y); } set { W = value.X; Z = value.Y; Y = value.Z; } }
        public UInt3 WZZ { get { return new UInt3(W, Z, Z); } }
        public UInt3 WZW { get { return new UInt3(W, Z, W); } }
        public UInt3 WWX { get { return new UInt3(W, W, X); } }
        public UInt3 WWY { get { return new UInt3(W, W, Y); } }
        public UInt3 WWZ { get { return new UInt3(W, W, Z); } }
        public UInt3 WWW { get { return new UInt3(W, W, W); } }
        public UInt4 XXXX { get { return new UInt4(X, X, X, X); } }
        public UInt4 XXXY { get { return new UInt4(X, X, X, Y); } }
        public UInt4 XXXZ { get { return new UInt4(X, X, X, Z); } }
        public UInt4 XXXW { get { return new UInt4(X, X, X, W); } }
        public UInt4 XXYX { get { return new UInt4(X, X, Y, X); } }
        public UInt4 XXYY { get { return new UInt4(X, X, Y, Y); } }
        public UInt4 XXYZ { get { return new UInt4(X, X, Y, Z); } }
        public UInt4 XXYW { get { return new UInt4(X, X, Y, W); } }
        public UInt4 XXZX { get { return new UInt4(X, X, Z, X); } }
        public UInt4 XXZY { get { return new UInt4(X, X, Z, Y); } }
        public UInt4 XXZZ { get { return new UInt4(X, X, Z, Z); } }
        public UInt4 XXZW { get { return new UInt4(X, X, Z, W); } }
        public UInt4 XXWX { get { return new UInt4(X, X, W, X); } }
        public UInt4 XXWY { get { return new UInt4(X, X, W, Y); } }
        public UInt4 XXWZ { get { return new UInt4(X, X, W, Z); } }
        public UInt4 XXWW { get { return new UInt4(X, X, W, W); } }
        public UInt4 XYXX { get { return new UInt4(X, Y, X, X); } }
        public UInt4 XYXY { get { return new UInt4(X, Y, X, Y); } }
        public UInt4 XYXZ { get { return new UInt4(X, Y, X, Z); } }
        public UInt4 XYXW { get { return new UInt4(X, Y, X, W); } }
        public UInt4 XYYX { get { return new UInt4(X, Y, Y, X); } }
        public UInt4 XYYY { get { return new UInt4(X, Y, Y, Y); } }
        public UInt4 XYYZ { get { return new UInt4(X, Y, Y, Z); } }
        public UInt4 XYYW { get { return new UInt4(X, Y, Y, W); } }
        public UInt4 XYZX { get { return new UInt4(X, Y, Z, X); } }
        public UInt4 XYZY { get { return new UInt4(X, Y, Z, Y); } }
        public UInt4 XYZZ { get { return new UInt4(X, Y, Z, Z); } }
        public UInt4 XYZW { get { return new UInt4(X, Y, Z, W); } set { X = value.X; Y = value.Y; Z = value.Z; W = value.W; } }
        public UInt4 XYWX { get { return new UInt4(X, Y, W, X); } }
        public UInt4 XYWY { get { return new UInt4(X, Y, W, Y); } }
        public UInt4 XYWZ { get { return new UInt4(X, Y, W, Z); } set { X = value.X; Y = value.Y; W = value.Z; Z = value.W; } }
        public UInt4 XYWW { get { return new UInt4(X, Y, W, W); } }
        public UInt4 XZXX { get { return new UInt4(X, Z, X, X); } }
        public UInt4 XZXY { get { return new UInt4(X, Z, X, Y); } }
        public UInt4 XZXZ { get { return new UInt4(X, Z, X, Z); } }
        public UInt4 XZXW { get { return new UInt4(X, Z, X, W); } }
        public UInt4 XZYX { get { return new UInt4(X, Z, Y, X); } }
        public UInt4 XZYY { get { return new UInt4(X, Z, Y, Y); } }
        public UInt4 XZYZ { get { return new UInt4(X, Z, Y, Z); } }
        public UInt4 XZYW { get { return new UInt4(X, Z, Y, W); } set { X = value.X; Z = value.Y; Y = value.Z; W = value.W; } }
        public UInt4 XZZX { get { return new UInt4(X, Z, Z, X); } }
        public UInt4 XZZY { get { return new UInt4(X, Z, Z, Y); } }
        public UInt4 XZZZ { get { return new UInt4(X, Z, Z, Z); } }
        public UInt4 XZZW { get { return new UInt4(X, Z, Z, W); } }
        public UInt4 XZWX { get { return new UInt4(X, Z, W, X); } }
        public UInt4 XZWY { get { return new UInt4(X, Z, W, Y); } set { X = value.X; Z = value.Y; W = value.Z; Y = value.W; } }
        public UInt4 XZWZ { get { return new UInt4(X, Z, W, Z); } }
        public UInt4 XZWW { get { return new UInt4(X, Z, W, W); } }
        public UInt4 XWXX { get { return new UInt4(X, W, X, X); } }
        public UInt4 XWXY { get { return new UInt4(X, W, X, Y); } }
        public UInt4 XWXZ { get { return new UInt4(X, W, X, Z); } }
        public UInt4 XWXW { get { return new UInt4(X, W, X, W); } }
        public UInt4 XWYX { get { return new UInt4(X, W, Y, X); } }
        public UInt4 XWYY { get { return new UInt4(X, W, Y, Y); } }
        public UInt4 XWYZ { get { return new UInt4(X, W, Y, Z); } set { X = value.X; W = value.Y; Y = value.Z; Z = value.W; } }
        public UInt4 XWYW { get { return new UInt4(X, W, Y, W); } }
        public UInt4 XWZX { get { return new UInt4(X, W, Z, X); } }
        public UInt4 XWZY { get { return new UInt4(X, W, Z, Y); } set { X = value.X; W = value.Y; Z = value.Z; Y = value.W; } }
        public UInt4 XWZZ { get { return new UInt4(X, W, Z, Z); } }
        public UInt4 XWZW { get { return new UInt4(X, W, Z, W); } }
        public UInt4 XWWX { get { return new UInt4(X, W, W, X); } }
        public UInt4 XWWY { get { return new UInt4(X, W, W, Y); } }
        public UInt4 XWWZ { get { return new UInt4(X, W, W, Z); } }
        public UInt4 XWWW { get { return new UInt4(X, W, W, W); } }
        public UInt4 YXXX { get { return new UInt4(Y, X, X, X); } }
        public UInt4 YXXY { get { return new UInt4(Y, X, X, Y); } }
        public UInt4 YXXZ { get { return new UInt4(Y, X, X, Z); } }
        public UInt4 YXXW { get { return new UInt4(Y, X, X, W); } }
        public UInt4 YXYX { get { return new UInt4(Y, X, Y, X); } }
        public UInt4 YXYY { get { return new UInt4(Y, X, Y, Y); } }
        public UInt4 YXYZ { get { return new UInt4(Y, X, Y, Z); } }
        public UInt4 YXYW { get { return new UInt4(Y, X, Y, W); } }
        public UInt4 YXZX { get { return new UInt4(Y, X, Z, X); } }
        public UInt4 YXZY { get { return new UInt4(Y, X, Z, Y); } }
        public UInt4 YXZZ { get { return new UInt4(Y, X, Z, Z); } }
        public UInt4 YXZW { get { return new UInt4(Y, X, Z, W); } set { Y = value.X; X = value.Y; Z = value.Z; W = value.W; } }
        public UInt4 YXWX { get { return new UInt4(Y, X, W, X); } }
        public UInt4 YXWY { get { return new UInt4(Y, X, W, Y); } }
        public UInt4 YXWZ { get { return new UInt4(Y, X, W, Z); } set { Y = value.X; X = value.Y; W = value.Z; Z = value.W; } }
        public UInt4 YXWW { get { return new UInt4(Y, X, W, W); } }
        public UInt4 YYXX { get { return new UInt4(Y, Y, X, X); } }
        public UInt4 YYXY { get { return new UInt4(Y, Y, X, Y); } }
        public UInt4 YYXZ { get { return new UInt4(Y, Y, X, Z); } }
        public UInt4 YYXW { get { return new UInt4(Y, Y, X, W); } }
        public UInt4 YYYX { get { return new UInt4(Y, Y, Y, X); } }
        public UInt4 YYYY { get { return new UInt4(Y, Y, Y, Y); } }
        public UInt4 YYYZ { get { return new UInt4(Y, Y, Y, Z); } }
        public UInt4 YYYW { get { return new UInt4(Y, Y, Y, W); } }
        public UInt4 YYZX { get { return new UInt4(Y, Y, Z, X); } }
        public UInt4 YYZY { get { return new UInt4(Y, Y, Z, Y); } }
        public UInt4 YYZZ { get { return new UInt4(Y, Y, Z, Z); } }
        public UInt4 YYZW { get { return new UInt4(Y, Y, Z, W); } }
        public UInt4 YYWX { get { return new UInt4(Y, Y, W, X); } }
        public UInt4 YYWY { get { return new UInt4(Y, Y, W, Y); } }
        public UInt4 YYWZ { get { return new UInt4(Y, Y, W, Z); } }
        public UInt4 YYWW { get { return new UInt4(Y, Y, W, W); } }
        public UInt4 YZXX { get { return new UInt4(Y, Z, X, X); } }
        public UInt4 YZXY { get { return new UInt4(Y, Z, X, Y); } }
        public UInt4 YZXZ { get { return new UInt4(Y, Z, X, Z); } }
        public UInt4 YZXW { get { return new UInt4(Y, Z, X, W); } set { Y = value.X; Z = value.Y; X = value.Z; W = value.W; } }
        public UInt4 YZYX { get { return new UInt4(Y, Z, Y, X); } }
        public UInt4 YZYY { get { return new UInt4(Y, Z, Y, Y); } }
        public UInt4 YZYZ { get { return new UInt4(Y, Z, Y, Z); } }
        public UInt4 YZYW { get { return new UInt4(Y, Z, Y, W); } }
        public UInt4 YZZX { get { return new UInt4(Y, Z, Z, X); } }
        public UInt4 YZZY { get { return new UInt4(Y, Z, Z, Y); } }
        public UInt4 YZZZ { get { return new UInt4(Y, Z, Z, Z); } }
        public UInt4 YZZW { get { return new UInt4(Y, Z, Z, W); } }
        public UInt4 YZWX { get { return new UInt4(Y, Z, W, X); } set { Y = value.X; Z = value.Y; W = value.Z; X = value.W; } }
        public UInt4 YZWY { get { return new UInt4(Y, Z, W, Y); } }
        public UInt4 YZWZ { get { return new UInt4(Y, Z, W, Z); } }
        public UInt4 YZWW { get { return new UInt4(Y, Z, W, W); } }
        public UInt4 YWXX { get { return new UInt4(Y, W, X, X); } }
        public UInt4 YWXY { get { return new UInt4(Y, W, X, Y); } }
        public UInt4 YWXZ { get { return new UInt4(Y, W, X, Z); } set { Y = value.X; W = value.Y; X = value.Z; Z = value.W; } }
        public UInt4 YWXW { get { return new UInt4(Y, W, X, W); } }
        public UInt4 YWYX { get { return new UInt4(Y, W, Y, X); } }
        public UInt4 YWYY { get { return new UInt4(Y, W, Y, Y); } }
        public UInt4 YWYZ { get { return new UInt4(Y, W, Y, Z); } }
        public UInt4 YWYW { get { return new UInt4(Y, W, Y, W); } }
        public UInt4 YWZX { get { return new UInt4(Y, W, Z, X); } set { Y = value.X; W = value.Y; Z = value.Z; X = value.W; } }
        public UInt4 YWZY { get { return new UInt4(Y, W, Z, Y); } }
        public UInt4 YWZZ { get { return new UInt4(Y, W, Z, Z); } }
        public UInt4 YWZW { get { return new UInt4(Y, W, Z, W); } }
        public UInt4 YWWX { get { return new UInt4(Y, W, W, X); } }
        public UInt4 YWWY { get { return new UInt4(Y, W, W, Y); } }
        public UInt4 YWWZ { get { return new UInt4(Y, W, W, Z); } }
        public UInt4 YWWW { get { return new UInt4(Y, W, W, W); } }
        public UInt4 ZXXX { get { return new UInt4(Z, X, X, X); } }
        public UInt4 ZXXY { get { return new UInt4(Z, X, X, Y); } }
        public UInt4 ZXXZ { get { return new UInt4(Z, X, X, Z); } }
        public UInt4 ZXXW { get { return new UInt4(Z, X, X, W); } }
        public UInt4 ZXYX { get { return new UInt4(Z, X, Y, X); } }
        public UInt4 ZXYY { get { return new UInt4(Z, X, Y, Y); } }
        public UInt4 ZXYZ { get { return new UInt4(Z, X, Y, Z); } }
        public UInt4 ZXYW { get { return new UInt4(Z, X, Y, W); } set { Z = value.X; X = value.Y; Y = value.Z; W = value.W; } }
        public UInt4 ZXZX { get { return new UInt4(Z, X, Z, X); } }
        public UInt4 ZXZY { get { return new UInt4(Z, X, Z, Y); } }
        public UInt4 ZXZZ { get { return new UInt4(Z, X, Z, Z); } }
        public UInt4 ZXZW { get { return new UInt4(Z, X, Z, W); } }
        public UInt4 ZXWX { get { return new UInt4(Z, X, W, X); } }
        public UInt4 ZXWY { get { return new UInt4(Z, X, W, Y); } set { Z = value.X; X = value.Y; W = value.Z; Y = value.W; } }
        public UInt4 ZXWZ { get { return new UInt4(Z, X, W, Z); } }
        public UInt4 ZXWW { get { return new UInt4(Z, X, W, W); } }
        public UInt4 ZYXX { get { return new UInt4(Z, Y, X, X); } }
        public UInt4 ZYXY { get { return new UInt4(Z, Y, X, Y); } }
        public UInt4 ZYXZ { get { return new UInt4(Z, Y, X, Z); } }
        public UInt4 ZYXW { get { return new UInt4(Z, Y, X, W); } set { Z = value.X; Y = value.Y; X = value.Z; W = value.W; } }
        public UInt4 ZYYX { get { return new UInt4(Z, Y, Y, X); } }
        public UInt4 ZYYY { get { return new UInt4(Z, Y, Y, Y); } }
        public UInt4 ZYYZ { get { return new UInt4(Z, Y, Y, Z); } }
        public UInt4 ZYYW { get { return new UInt4(Z, Y, Y, W); } }
        public UInt4 ZYZX { get { return new UInt4(Z, Y, Z, X); } }
        public UInt4 ZYZY { get { return new UInt4(Z, Y, Z, Y); } }
        public UInt4 ZYZZ { get { return new UInt4(Z, Y, Z, Z); } }
        public UInt4 ZYZW { get { return new UInt4(Z, Y, Z, W); } }
        public UInt4 ZYWX { get { return new UInt4(Z, Y, W, X); } set { Z = value.X; Y = value.Y; W = value.Z; X = value.W; } }
        public UInt4 ZYWY { get { return new UInt4(Z, Y, W, Y); } }
        public UInt4 ZYWZ { get { return new UInt4(Z, Y, W, Z); } }
        public UInt4 ZYWW { get { return new UInt4(Z, Y, W, W); } }
        public UInt4 ZZXX { get { return new UInt4(Z, Z, X, X); } }
        public UInt4 ZZXY { get { return new UInt4(Z, Z, X, Y); } }
        public UInt4 ZZXZ { get { return new UInt4(Z, Z, X, Z); } }
        public UInt4 ZZXW { get { return new UInt4(Z, Z, X, W); } }
        public UInt4 ZZYX { get { return new UInt4(Z, Z, Y, X); } }
        public UInt4 ZZYY { get { return new UInt4(Z, Z, Y, Y); } }
        public UInt4 ZZYZ { get { return new UInt4(Z, Z, Y, Z); } }
        public UInt4 ZZYW { get { return new UInt4(Z, Z, Y, W); } }
        public UInt4 ZZZX { get { return new UInt4(Z, Z, Z, X); } }
        public UInt4 ZZZY { get { return new UInt4(Z, Z, Z, Y); } }
        public UInt4 ZZZZ { get { return new UInt4(Z, Z, Z, Z); } }
        public UInt4 ZZZW { get { return new UInt4(Z, Z, Z, W); } }
        public UInt4 ZZWX { get { return new UInt4(Z, Z, W, X); } }
        public UInt4 ZZWY { get { return new UInt4(Z, Z, W, Y); } }
        public UInt4 ZZWZ { get { return new UInt4(Z, Z, W, Z); } }
        public UInt4 ZZWW { get { return new UInt4(Z, Z, W, W); } }
        public UInt4 ZWXX { get { return new UInt4(Z, W, X, X); } }
        public UInt4 ZWXY { get { return new UInt4(Z, W, X, Y); } set { Z = value.X; W = value.Y; X = value.Z; Y = value.W; } }
        public UInt4 ZWXZ { get { return new UInt4(Z, W, X, Z); } }
        public UInt4 ZWXW { get { return new UInt4(Z, W, X, W); } }
        public UInt4 ZWYX { get { return new UInt4(Z, W, Y, X); } set { Z = value.X; W = value.Y; Y = value.Z; X = value.W; } }
        public UInt4 ZWYY { get { return new UInt4(Z, W, Y, Y); } }
        public UInt4 ZWYZ { get { return new UInt4(Z, W, Y, Z); } }
        public UInt4 ZWYW { get { return new UInt4(Z, W, Y, W); } }
        public UInt4 ZWZX { get { return new UInt4(Z, W, Z, X); } }
        public UInt4 ZWZY { get { return new UInt4(Z, W, Z, Y); } }
        public UInt4 ZWZZ { get { return new UInt4(Z, W, Z, Z); } }
        public UInt4 ZWZW { get { return new UInt4(Z, W, Z, W); } }
        public UInt4 ZWWX { get { return new UInt4(Z, W, W, X); } }
        public UInt4 ZWWY { get { return new UInt4(Z, W, W, Y); } }
        public UInt4 ZWWZ { get { return new UInt4(Z, W, W, Z); } }
        public UInt4 ZWWW { get { return new UInt4(Z, W, W, W); } }
        public UInt4 WXXX { get { return new UInt4(W, X, X, X); } }
        public UInt4 WXXY { get { return new UInt4(W, X, X, Y); } }
        public UInt4 WXXZ { get { return new UInt4(W, X, X, Z); } }
        public UInt4 WXXW { get { return new UInt4(W, X, X, W); } }
        public UInt4 WXYX { get { return new UInt4(W, X, Y, X); } }
        public UInt4 WXYY { get { return new UInt4(W, X, Y, Y); } }
        public UInt4 WXYZ { get { return new UInt4(W, X, Y, Z); } set { W = value.X; X = value.Y; Y = value.Z; Z = value.W; } }
        public UInt4 WXYW { get { return new UInt4(W, X, Y, W); } }
        public UInt4 WXZX { get { return new UInt4(W, X, Z, X); } }
        public UInt4 WXZY { get { return new UInt4(W, X, Z, Y); } set { W = value.X; X = value.Y; Z = value.Z; Y = value.W; } }
        public UInt4 WXZZ { get { return new UInt4(W, X, Z, Z); } }
        public UInt4 WXZW { get { return new UInt4(W, X, Z, W); } }
        public UInt4 WXWX { get { return new UInt4(W, X, W, X); } }
        public UInt4 WXWY { get { return new UInt4(W, X, W, Y); } }
        public UInt4 WXWZ { get { return new UInt4(W, X, W, Z); } }
        public UInt4 WXWW { get { return new UInt4(W, X, W, W); } }
        public UInt4 WYXX { get { return new UInt4(W, Y, X, X); } }
        public UInt4 WYXY { get { return new UInt4(W, Y, X, Y); } }
        public UInt4 WYXZ { get { return new UInt4(W, Y, X, Z); } set { W = value.X; Y = value.Y; X = value.Z; Z = value.W; } }
        public UInt4 WYXW { get { return new UInt4(W, Y, X, W); } }
        public UInt4 WYYX { get { return new UInt4(W, Y, Y, X); } }
        public UInt4 WYYY { get { return new UInt4(W, Y, Y, Y); } }
        public UInt4 WYYZ { get { return new UInt4(W, Y, Y, Z); } }
        public UInt4 WYYW { get { return new UInt4(W, Y, Y, W); } }
        public UInt4 WYZX { get { return new UInt4(W, Y, Z, X); } set { W = value.X; Y = value.Y; Z = value.Z; X = value.W; } }
        public UInt4 WYZY { get { return new UInt4(W, Y, Z, Y); } }
        public UInt4 WYZZ { get { return new UInt4(W, Y, Z, Z); } }
        public UInt4 WYZW { get { return new UInt4(W, Y, Z, W); } }
        public UInt4 WYWX { get { return new UInt4(W, Y, W, X); } }
        public UInt4 WYWY { get { return new UInt4(W, Y, W, Y); } }
        public UInt4 WYWZ { get { return new UInt4(W, Y, W, Z); } }
        public UInt4 WYWW { get { return new UInt4(W, Y, W, W); } }
        public UInt4 WZXX { get { return new UInt4(W, Z, X, X); } }
        public UInt4 WZXY { get { return new UInt4(W, Z, X, Y); } set { W = value.X; Z = value.Y; X = value.Z; Y = value.W; } }
        public UInt4 WZXZ { get { return new UInt4(W, Z, X, Z); } }
        public UInt4 WZXW { get { return new UInt4(W, Z, X, W); } }
        public UInt4 WZYX { get { return new UInt4(W, Z, Y, X); } set { W = value.X; Z = value.Y; Y = value.Z; X = value.W; } }
        public UInt4 WZYY { get { return new UInt4(W, Z, Y, Y); } }
        public UInt4 WZYZ { get { return new UInt4(W, Z, Y, Z); } }
        public UInt4 WZYW { get { return new UInt4(W, Z, Y, W); } }
        public UInt4 WZZX { get { return new UInt4(W, Z, Z, X); } }
        public UInt4 WZZY { get { return new UInt4(W, Z, Z, Y); } }
        public UInt4 WZZZ { get { return new UInt4(W, Z, Z, Z); } }
        public UInt4 WZZW { get { return new UInt4(W, Z, Z, W); } }
        public UInt4 WZWX { get { return new UInt4(W, Z, W, X); } }
        public UInt4 WZWY { get { return new UInt4(W, Z, W, Y); } }
        public UInt4 WZWZ { get { return new UInt4(W, Z, W, Z); } }
        public UInt4 WZWW { get { return new UInt4(W, Z, W, W); } }
        public UInt4 WWXX { get { return new UInt4(W, W, X, X); } }
        public UInt4 WWXY { get { return new UInt4(W, W, X, Y); } }
        public UInt4 WWXZ { get { return new UInt4(W, W, X, Z); } }
        public UInt4 WWXW { get { return new UInt4(W, W, X, W); } }
        public UInt4 WWYX { get { return new UInt4(W, W, Y, X); } }
        public UInt4 WWYY { get { return new UInt4(W, W, Y, Y); } }
        public UInt4 WWYZ { get { return new UInt4(W, W, Y, Z); } }
        public UInt4 WWYW { get { return new UInt4(W, W, Y, W); } }
        public UInt4 WWZX { get { return new UInt4(W, W, Z, X); } }
        public UInt4 WWZY { get { return new UInt4(W, W, Z, Y); } }
        public UInt4 WWZZ { get { return new UInt4(W, W, Z, Z); } }
        public UInt4 WWZW { get { return new UInt4(W, W, Z, W); } }
        public UInt4 WWWX { get { return new UInt4(W, W, W, X); } }
        public UInt4 WWWY { get { return new UInt4(W, W, W, Y); } }
        public UInt4 WWWZ { get { return new UInt4(W, W, W, Z); } }
        public UInt4 WWWW { get { return new UInt4(W, W, W, W); } }
#endif
    }

    /// <summary>2 values of the type bool: in HLSL and in MSL the type bool2, in GLSL bvec2.</summary>
    [Hlsl("bool2"), Glsl("bvec2"), Msl("bool2")]
    public struct Bool2
    {
        [Native("x")] public bool X;
        [Native("y")] public bool Y;

#if CS2X_SHADER
        [Hlsl("bool2"), Glsl("bvec2"), Msl("bool2")] public extern Bool2(bool x, bool y);
        /// <summary>Every component is the value.</summary>
        [Hlsl("(bool2)"), Glsl("bvec2"), Msl("bool2")] public extern Bool2(bool value);

        [Hlsl("(bool2)"), Glsl("bvec2"), Msl("($1 != float2(0.0f))")] public static extern explicit operator Bool2(Float2 value);
        [Hlsl("(bool2)"), Glsl("bvec2"), Msl("($1 != int2(0))")] public static extern explicit operator Bool2(Int2 value);
        [Hlsl("(bool2)"), Glsl("bvec2"), Msl("($1 != uint2(0u))"), ShaderModel(4, 0)] public static extern explicit operator Bool2(UInt2 value);

        [Native("[]")] public extern bool this[int index] { get; set; }

        [Hlsl("=="), Glsl("equal"), Msl("==")] public static extern Bool2 operator ==(Bool2 left, Bool2 right);
        [Hlsl("!="), Glsl("notEqual"), Msl("!=")] public static extern Bool2 operator !=(Bool2 left, Bool2 right);
        [Hlsl("!"), Glsl("not"), Msl("!")] public static extern Bool2 operator !(Bool2 value);
        /// <summary>Each component of one and the same of the other. Both sides are computed.</summary>
        [Hlsl("&&"), Glsl("bvec2($1.x && $2.x, $1.y && $2.y)"), Msl("&&")] public static extern Bool2 operator &(Bool2 left, Bool2 right);
        /// <summary>Each component of one or the same of the other. Both sides are computed.</summary>
        [Hlsl("||"), Glsl("bvec2($1.x || $2.x, $1.y || $2.y)"), Msl("||")] public static extern Bool2 operator |(Bool2 left, Bool2 right);

        [Native("xx")] public extern Bool2 XX { get; }
        [Native("xy")] public extern Bool2 XY { get; set; }
        [Native("yx")] public extern Bool2 YX { get; set; }
        [Native("yy")] public extern Bool2 YY { get; }
        [Native("xxx")] public extern Bool3 XXX { get; }
        [Native("xxy")] public extern Bool3 XXY { get; }
        [Native("xyx")] public extern Bool3 XYX { get; }
        [Native("xyy")] public extern Bool3 XYY { get; }
        [Native("yxx")] public extern Bool3 YXX { get; }
        [Native("yxy")] public extern Bool3 YXY { get; }
        [Native("yyx")] public extern Bool3 YYX { get; }
        [Native("yyy")] public extern Bool3 YYY { get; }
        [Native("xxxx")] public extern Bool4 XXXX { get; }
        [Native("xxxy")] public extern Bool4 XXXY { get; }
        [Native("xxyx")] public extern Bool4 XXYX { get; }
        [Native("xxyy")] public extern Bool4 XXYY { get; }
        [Native("xyxx")] public extern Bool4 XYXX { get; }
        [Native("xyxy")] public extern Bool4 XYXY { get; }
        [Native("xyyx")] public extern Bool4 XYYX { get; }
        [Native("xyyy")] public extern Bool4 XYYY { get; }
        [Native("yxxx")] public extern Bool4 YXXX { get; }
        [Native("yxxy")] public extern Bool4 YXXY { get; }
        [Native("yxyx")] public extern Bool4 YXYX { get; }
        [Native("yxyy")] public extern Bool4 YXYY { get; }
        [Native("yyxx")] public extern Bool4 YYXX { get; }
        [Native("yyxy")] public extern Bool4 YYXY { get; }
        [Native("yyyx")] public extern Bool4 YYYX { get; }
        [Native("yyyy")] public extern Bool4 YYYY { get; }
#else
        public Bool2(bool x, bool y) { X = x; Y = y; }
        /// <summary>Every component is the value.</summary>
        public Bool2(bool value) { X = value; Y = value; }

        public static explicit operator Bool2(Float2 value) { return new Bool2(value.X != 0f, value.Y != 0f); }
        public static explicit operator Bool2(Int2 value) { return new Bool2(value.X != 0, value.Y != 0); }
        public static explicit operator Bool2(UInt2 value) { return new Bool2(value.X != 0u, value.Y != 0u); }

        public bool this[int index]
        {
            get { switch (index) { case 0: return X; case 1: return Y; default: throw new IndexOutOfRangeException(); } }
            set { switch (index) { case 0: X = value; break; case 1: Y = value; break; default: throw new IndexOutOfRangeException(); } }
        }

        public static Bool2 operator ==(Bool2 left, Bool2 right) { return new Bool2(left.X == right.X, left.Y == right.Y); }
        public static Bool2 operator !=(Bool2 left, Bool2 right) { return new Bool2(left.X != right.X, left.Y != right.Y); }
        public static Bool2 operator !(Bool2 value) { return new Bool2(!value.X, !value.Y); }
        /// <summary>Each component of one and the same of the other. Both sides are computed.</summary>
        public static Bool2 operator &(Bool2 left, Bool2 right) { return new Bool2(left.X && right.X, left.Y && right.Y); }
        /// <summary>Each component of one or the same of the other. Both sides are computed.</summary>
        public static Bool2 operator |(Bool2 left, Bool2 right) { return new Bool2(left.X || right.X, left.Y || right.Y); }

        public Bool2 XX { get { return new Bool2(X, X); } }
        public Bool2 XY { get { return new Bool2(X, Y); } set { X = value.X; Y = value.Y; } }
        public Bool2 YX { get { return new Bool2(Y, X); } set { Y = value.X; X = value.Y; } }
        public Bool2 YY { get { return new Bool2(Y, Y); } }
        public Bool3 XXX { get { return new Bool3(X, X, X); } }
        public Bool3 XXY { get { return new Bool3(X, X, Y); } }
        public Bool3 XYX { get { return new Bool3(X, Y, X); } }
        public Bool3 XYY { get { return new Bool3(X, Y, Y); } }
        public Bool3 YXX { get { return new Bool3(Y, X, X); } }
        public Bool3 YXY { get { return new Bool3(Y, X, Y); } }
        public Bool3 YYX { get { return new Bool3(Y, Y, X); } }
        public Bool3 YYY { get { return new Bool3(Y, Y, Y); } }
        public Bool4 XXXX { get { return new Bool4(X, X, X, X); } }
        public Bool4 XXXY { get { return new Bool4(X, X, X, Y); } }
        public Bool4 XXYX { get { return new Bool4(X, X, Y, X); } }
        public Bool4 XXYY { get { return new Bool4(X, X, Y, Y); } }
        public Bool4 XYXX { get { return new Bool4(X, Y, X, X); } }
        public Bool4 XYXY { get { return new Bool4(X, Y, X, Y); } }
        public Bool4 XYYX { get { return new Bool4(X, Y, Y, X); } }
        public Bool4 XYYY { get { return new Bool4(X, Y, Y, Y); } }
        public Bool4 YXXX { get { return new Bool4(Y, X, X, X); } }
        public Bool4 YXXY { get { return new Bool4(Y, X, X, Y); } }
        public Bool4 YXYX { get { return new Bool4(Y, X, Y, X); } }
        public Bool4 YXYY { get { return new Bool4(Y, X, Y, Y); } }
        public Bool4 YYXX { get { return new Bool4(Y, Y, X, X); } }
        public Bool4 YYXY { get { return new Bool4(Y, Y, X, Y); } }
        public Bool4 YYYX { get { return new Bool4(Y, Y, Y, X); } }
        public Bool4 YYYY { get { return new Bool4(Y, Y, Y, Y); } }
#endif
    }

    /// <summary>3 values of the type bool: in HLSL and in MSL the type bool3, in GLSL bvec3.</summary>
    [Hlsl("bool3"), Glsl("bvec3"), Msl("bool3")]
    public struct Bool3
    {
        [Native("x")] public bool X;
        [Native("y")] public bool Y;
        [Native("z")] public bool Z;

#if CS2X_SHADER
        [Hlsl("bool3"), Glsl("bvec3"), Msl("bool3")] public extern Bool3(bool x, bool y, bool z);
        /// <summary>Every component is the value.</summary>
        [Hlsl("(bool3)"), Glsl("bvec3"), Msl("bool3")] public extern Bool3(bool value);
        [Hlsl("bool3"), Glsl("bvec3"), Msl("bool3")] public extern Bool3(Bool2 xy, bool z);
        [Hlsl("bool3"), Glsl("bvec3"), Msl("bool3")] public extern Bool3(bool x, Bool2 yz);

        [Hlsl("(bool3)"), Glsl("bvec3"), Msl("($1 != float3(0.0f))")] public static extern explicit operator Bool3(Float3 value);
        [Hlsl("(bool3)"), Glsl("bvec3"), Msl("($1 != int3(0))")] public static extern explicit operator Bool3(Int3 value);
        [Hlsl("(bool3)"), Glsl("bvec3"), Msl("($1 != uint3(0u))"), ShaderModel(4, 0)] public static extern explicit operator Bool3(UInt3 value);

        [Native("[]")] public extern bool this[int index] { get; set; }

        [Hlsl("=="), Glsl("equal"), Msl("==")] public static extern Bool3 operator ==(Bool3 left, Bool3 right);
        [Hlsl("!="), Glsl("notEqual"), Msl("!=")] public static extern Bool3 operator !=(Bool3 left, Bool3 right);
        [Hlsl("!"), Glsl("not"), Msl("!")] public static extern Bool3 operator !(Bool3 value);
        /// <summary>Each component of one and the same of the other. Both sides are computed.</summary>
        [Hlsl("&&"), Glsl("bvec3($1.x && $2.x, $1.y && $2.y, $1.z && $2.z)"), Msl("&&")] public static extern Bool3 operator &(Bool3 left, Bool3 right);
        /// <summary>Each component of one or the same of the other. Both sides are computed.</summary>
        [Hlsl("||"), Glsl("bvec3($1.x || $2.x, $1.y || $2.y, $1.z || $2.z)"), Msl("||")] public static extern Bool3 operator |(Bool3 left, Bool3 right);

        [Native("xx")] public extern Bool2 XX { get; }
        [Native("xy")] public extern Bool2 XY { get; set; }
        [Native("xz")] public extern Bool2 XZ { get; set; }
        [Native("yx")] public extern Bool2 YX { get; set; }
        [Native("yy")] public extern Bool2 YY { get; }
        [Native("yz")] public extern Bool2 YZ { get; set; }
        [Native("zx")] public extern Bool2 ZX { get; set; }
        [Native("zy")] public extern Bool2 ZY { get; set; }
        [Native("zz")] public extern Bool2 ZZ { get; }
        [Native("xxx")] public extern Bool3 XXX { get; }
        [Native("xxy")] public extern Bool3 XXY { get; }
        [Native("xxz")] public extern Bool3 XXZ { get; }
        [Native("xyx")] public extern Bool3 XYX { get; }
        [Native("xyy")] public extern Bool3 XYY { get; }
        [Native("xyz")] public extern Bool3 XYZ { get; set; }
        [Native("xzx")] public extern Bool3 XZX { get; }
        [Native("xzy")] public extern Bool3 XZY { get; set; }
        [Native("xzz")] public extern Bool3 XZZ { get; }
        [Native("yxx")] public extern Bool3 YXX { get; }
        [Native("yxy")] public extern Bool3 YXY { get; }
        [Native("yxz")] public extern Bool3 YXZ { get; set; }
        [Native("yyx")] public extern Bool3 YYX { get; }
        [Native("yyy")] public extern Bool3 YYY { get; }
        [Native("yyz")] public extern Bool3 YYZ { get; }
        [Native("yzx")] public extern Bool3 YZX { get; set; }
        [Native("yzy")] public extern Bool3 YZY { get; }
        [Native("yzz")] public extern Bool3 YZZ { get; }
        [Native("zxx")] public extern Bool3 ZXX { get; }
        [Native("zxy")] public extern Bool3 ZXY { get; set; }
        [Native("zxz")] public extern Bool3 ZXZ { get; }
        [Native("zyx")] public extern Bool3 ZYX { get; set; }
        [Native("zyy")] public extern Bool3 ZYY { get; }
        [Native("zyz")] public extern Bool3 ZYZ { get; }
        [Native("zzx")] public extern Bool3 ZZX { get; }
        [Native("zzy")] public extern Bool3 ZZY { get; }
        [Native("zzz")] public extern Bool3 ZZZ { get; }
        [Native("xxxx")] public extern Bool4 XXXX { get; }
        [Native("xxxy")] public extern Bool4 XXXY { get; }
        [Native("xxxz")] public extern Bool4 XXXZ { get; }
        [Native("xxyx")] public extern Bool4 XXYX { get; }
        [Native("xxyy")] public extern Bool4 XXYY { get; }
        [Native("xxyz")] public extern Bool4 XXYZ { get; }
        [Native("xxzx")] public extern Bool4 XXZX { get; }
        [Native("xxzy")] public extern Bool4 XXZY { get; }
        [Native("xxzz")] public extern Bool4 XXZZ { get; }
        [Native("xyxx")] public extern Bool4 XYXX { get; }
        [Native("xyxy")] public extern Bool4 XYXY { get; }
        [Native("xyxz")] public extern Bool4 XYXZ { get; }
        [Native("xyyx")] public extern Bool4 XYYX { get; }
        [Native("xyyy")] public extern Bool4 XYYY { get; }
        [Native("xyyz")] public extern Bool4 XYYZ { get; }
        [Native("xyzx")] public extern Bool4 XYZX { get; }
        [Native("xyzy")] public extern Bool4 XYZY { get; }
        [Native("xyzz")] public extern Bool4 XYZZ { get; }
        [Native("xzxx")] public extern Bool4 XZXX { get; }
        [Native("xzxy")] public extern Bool4 XZXY { get; }
        [Native("xzxz")] public extern Bool4 XZXZ { get; }
        [Native("xzyx")] public extern Bool4 XZYX { get; }
        [Native("xzyy")] public extern Bool4 XZYY { get; }
        [Native("xzyz")] public extern Bool4 XZYZ { get; }
        [Native("xzzx")] public extern Bool4 XZZX { get; }
        [Native("xzzy")] public extern Bool4 XZZY { get; }
        [Native("xzzz")] public extern Bool4 XZZZ { get; }
        [Native("yxxx")] public extern Bool4 YXXX { get; }
        [Native("yxxy")] public extern Bool4 YXXY { get; }
        [Native("yxxz")] public extern Bool4 YXXZ { get; }
        [Native("yxyx")] public extern Bool4 YXYX { get; }
        [Native("yxyy")] public extern Bool4 YXYY { get; }
        [Native("yxyz")] public extern Bool4 YXYZ { get; }
        [Native("yxzx")] public extern Bool4 YXZX { get; }
        [Native("yxzy")] public extern Bool4 YXZY { get; }
        [Native("yxzz")] public extern Bool4 YXZZ { get; }
        [Native("yyxx")] public extern Bool4 YYXX { get; }
        [Native("yyxy")] public extern Bool4 YYXY { get; }
        [Native("yyxz")] public extern Bool4 YYXZ { get; }
        [Native("yyyx")] public extern Bool4 YYYX { get; }
        [Native("yyyy")] public extern Bool4 YYYY { get; }
        [Native("yyyz")] public extern Bool4 YYYZ { get; }
        [Native("yyzx")] public extern Bool4 YYZX { get; }
        [Native("yyzy")] public extern Bool4 YYZY { get; }
        [Native("yyzz")] public extern Bool4 YYZZ { get; }
        [Native("yzxx")] public extern Bool4 YZXX { get; }
        [Native("yzxy")] public extern Bool4 YZXY { get; }
        [Native("yzxz")] public extern Bool4 YZXZ { get; }
        [Native("yzyx")] public extern Bool4 YZYX { get; }
        [Native("yzyy")] public extern Bool4 YZYY { get; }
        [Native("yzyz")] public extern Bool4 YZYZ { get; }
        [Native("yzzx")] public extern Bool4 YZZX { get; }
        [Native("yzzy")] public extern Bool4 YZZY { get; }
        [Native("yzzz")] public extern Bool4 YZZZ { get; }
        [Native("zxxx")] public extern Bool4 ZXXX { get; }
        [Native("zxxy")] public extern Bool4 ZXXY { get; }
        [Native("zxxz")] public extern Bool4 ZXXZ { get; }
        [Native("zxyx")] public extern Bool4 ZXYX { get; }
        [Native("zxyy")] public extern Bool4 ZXYY { get; }
        [Native("zxyz")] public extern Bool4 ZXYZ { get; }
        [Native("zxzx")] public extern Bool4 ZXZX { get; }
        [Native("zxzy")] public extern Bool4 ZXZY { get; }
        [Native("zxzz")] public extern Bool4 ZXZZ { get; }
        [Native("zyxx")] public extern Bool4 ZYXX { get; }
        [Native("zyxy")] public extern Bool4 ZYXY { get; }
        [Native("zyxz")] public extern Bool4 ZYXZ { get; }
        [Native("zyyx")] public extern Bool4 ZYYX { get; }
        [Native("zyyy")] public extern Bool4 ZYYY { get; }
        [Native("zyyz")] public extern Bool4 ZYYZ { get; }
        [Native("zyzx")] public extern Bool4 ZYZX { get; }
        [Native("zyzy")] public extern Bool4 ZYZY { get; }
        [Native("zyzz")] public extern Bool4 ZYZZ { get; }
        [Native("zzxx")] public extern Bool4 ZZXX { get; }
        [Native("zzxy")] public extern Bool4 ZZXY { get; }
        [Native("zzxz")] public extern Bool4 ZZXZ { get; }
        [Native("zzyx")] public extern Bool4 ZZYX { get; }
        [Native("zzyy")] public extern Bool4 ZZYY { get; }
        [Native("zzyz")] public extern Bool4 ZZYZ { get; }
        [Native("zzzx")] public extern Bool4 ZZZX { get; }
        [Native("zzzy")] public extern Bool4 ZZZY { get; }
        [Native("zzzz")] public extern Bool4 ZZZZ { get; }
#else
        public Bool3(bool x, bool y, bool z) { X = x; Y = y; Z = z; }
        /// <summary>Every component is the value.</summary>
        public Bool3(bool value) { X = value; Y = value; Z = value; }
        public Bool3(Bool2 xy, bool z) { X = xy.X; Y = xy.Y; Z = z; }
        public Bool3(bool x, Bool2 yz) { X = x; Y = yz.X; Z = yz.Y; }

        public static explicit operator Bool3(Float3 value) { return new Bool3(value.X != 0f, value.Y != 0f, value.Z != 0f); }
        public static explicit operator Bool3(Int3 value) { return new Bool3(value.X != 0, value.Y != 0, value.Z != 0); }
        public static explicit operator Bool3(UInt3 value) { return new Bool3(value.X != 0u, value.Y != 0u, value.Z != 0u); }

        public bool this[int index]
        {
            get { switch (index) { case 0: return X; case 1: return Y; case 2: return Z; default: throw new IndexOutOfRangeException(); } }
            set { switch (index) { case 0: X = value; break; case 1: Y = value; break; case 2: Z = value; break; default: throw new IndexOutOfRangeException(); } }
        }

        public static Bool3 operator ==(Bool3 left, Bool3 right) { return new Bool3(left.X == right.X, left.Y == right.Y, left.Z == right.Z); }
        public static Bool3 operator !=(Bool3 left, Bool3 right) { return new Bool3(left.X != right.X, left.Y != right.Y, left.Z != right.Z); }
        public static Bool3 operator !(Bool3 value) { return new Bool3(!value.X, !value.Y, !value.Z); }
        /// <summary>Each component of one and the same of the other. Both sides are computed.</summary>
        public static Bool3 operator &(Bool3 left, Bool3 right) { return new Bool3(left.X && right.X, left.Y && right.Y, left.Z && right.Z); }
        /// <summary>Each component of one or the same of the other. Both sides are computed.</summary>
        public static Bool3 operator |(Bool3 left, Bool3 right) { return new Bool3(left.X || right.X, left.Y || right.Y, left.Z || right.Z); }

        public Bool2 XX { get { return new Bool2(X, X); } }
        public Bool2 XY { get { return new Bool2(X, Y); } set { X = value.X; Y = value.Y; } }
        public Bool2 XZ { get { return new Bool2(X, Z); } set { X = value.X; Z = value.Y; } }
        public Bool2 YX { get { return new Bool2(Y, X); } set { Y = value.X; X = value.Y; } }
        public Bool2 YY { get { return new Bool2(Y, Y); } }
        public Bool2 YZ { get { return new Bool2(Y, Z); } set { Y = value.X; Z = value.Y; } }
        public Bool2 ZX { get { return new Bool2(Z, X); } set { Z = value.X; X = value.Y; } }
        public Bool2 ZY { get { return new Bool2(Z, Y); } set { Z = value.X; Y = value.Y; } }
        public Bool2 ZZ { get { return new Bool2(Z, Z); } }
        public Bool3 XXX { get { return new Bool3(X, X, X); } }
        public Bool3 XXY { get { return new Bool3(X, X, Y); } }
        public Bool3 XXZ { get { return new Bool3(X, X, Z); } }
        public Bool3 XYX { get { return new Bool3(X, Y, X); } }
        public Bool3 XYY { get { return new Bool3(X, Y, Y); } }
        public Bool3 XYZ { get { return new Bool3(X, Y, Z); } set { X = value.X; Y = value.Y; Z = value.Z; } }
        public Bool3 XZX { get { return new Bool3(X, Z, X); } }
        public Bool3 XZY { get { return new Bool3(X, Z, Y); } set { X = value.X; Z = value.Y; Y = value.Z; } }
        public Bool3 XZZ { get { return new Bool3(X, Z, Z); } }
        public Bool3 YXX { get { return new Bool3(Y, X, X); } }
        public Bool3 YXY { get { return new Bool3(Y, X, Y); } }
        public Bool3 YXZ { get { return new Bool3(Y, X, Z); } set { Y = value.X; X = value.Y; Z = value.Z; } }
        public Bool3 YYX { get { return new Bool3(Y, Y, X); } }
        public Bool3 YYY { get { return new Bool3(Y, Y, Y); } }
        public Bool3 YYZ { get { return new Bool3(Y, Y, Z); } }
        public Bool3 YZX { get { return new Bool3(Y, Z, X); } set { Y = value.X; Z = value.Y; X = value.Z; } }
        public Bool3 YZY { get { return new Bool3(Y, Z, Y); } }
        public Bool3 YZZ { get { return new Bool3(Y, Z, Z); } }
        public Bool3 ZXX { get { return new Bool3(Z, X, X); } }
        public Bool3 ZXY { get { return new Bool3(Z, X, Y); } set { Z = value.X; X = value.Y; Y = value.Z; } }
        public Bool3 ZXZ { get { return new Bool3(Z, X, Z); } }
        public Bool3 ZYX { get { return new Bool3(Z, Y, X); } set { Z = value.X; Y = value.Y; X = value.Z; } }
        public Bool3 ZYY { get { return new Bool3(Z, Y, Y); } }
        public Bool3 ZYZ { get { return new Bool3(Z, Y, Z); } }
        public Bool3 ZZX { get { return new Bool3(Z, Z, X); } }
        public Bool3 ZZY { get { return new Bool3(Z, Z, Y); } }
        public Bool3 ZZZ { get { return new Bool3(Z, Z, Z); } }
        public Bool4 XXXX { get { return new Bool4(X, X, X, X); } }
        public Bool4 XXXY { get { return new Bool4(X, X, X, Y); } }
        public Bool4 XXXZ { get { return new Bool4(X, X, X, Z); } }
        public Bool4 XXYX { get { return new Bool4(X, X, Y, X); } }
        public Bool4 XXYY { get { return new Bool4(X, X, Y, Y); } }
        public Bool4 XXYZ { get { return new Bool4(X, X, Y, Z); } }
        public Bool4 XXZX { get { return new Bool4(X, X, Z, X); } }
        public Bool4 XXZY { get { return new Bool4(X, X, Z, Y); } }
        public Bool4 XXZZ { get { return new Bool4(X, X, Z, Z); } }
        public Bool4 XYXX { get { return new Bool4(X, Y, X, X); } }
        public Bool4 XYXY { get { return new Bool4(X, Y, X, Y); } }
        public Bool4 XYXZ { get { return new Bool4(X, Y, X, Z); } }
        public Bool4 XYYX { get { return new Bool4(X, Y, Y, X); } }
        public Bool4 XYYY { get { return new Bool4(X, Y, Y, Y); } }
        public Bool4 XYYZ { get { return new Bool4(X, Y, Y, Z); } }
        public Bool4 XYZX { get { return new Bool4(X, Y, Z, X); } }
        public Bool4 XYZY { get { return new Bool4(X, Y, Z, Y); } }
        public Bool4 XYZZ { get { return new Bool4(X, Y, Z, Z); } }
        public Bool4 XZXX { get { return new Bool4(X, Z, X, X); } }
        public Bool4 XZXY { get { return new Bool4(X, Z, X, Y); } }
        public Bool4 XZXZ { get { return new Bool4(X, Z, X, Z); } }
        public Bool4 XZYX { get { return new Bool4(X, Z, Y, X); } }
        public Bool4 XZYY { get { return new Bool4(X, Z, Y, Y); } }
        public Bool4 XZYZ { get { return new Bool4(X, Z, Y, Z); } }
        public Bool4 XZZX { get { return new Bool4(X, Z, Z, X); } }
        public Bool4 XZZY { get { return new Bool4(X, Z, Z, Y); } }
        public Bool4 XZZZ { get { return new Bool4(X, Z, Z, Z); } }
        public Bool4 YXXX { get { return new Bool4(Y, X, X, X); } }
        public Bool4 YXXY { get { return new Bool4(Y, X, X, Y); } }
        public Bool4 YXXZ { get { return new Bool4(Y, X, X, Z); } }
        public Bool4 YXYX { get { return new Bool4(Y, X, Y, X); } }
        public Bool4 YXYY { get { return new Bool4(Y, X, Y, Y); } }
        public Bool4 YXYZ { get { return new Bool4(Y, X, Y, Z); } }
        public Bool4 YXZX { get { return new Bool4(Y, X, Z, X); } }
        public Bool4 YXZY { get { return new Bool4(Y, X, Z, Y); } }
        public Bool4 YXZZ { get { return new Bool4(Y, X, Z, Z); } }
        public Bool4 YYXX { get { return new Bool4(Y, Y, X, X); } }
        public Bool4 YYXY { get { return new Bool4(Y, Y, X, Y); } }
        public Bool4 YYXZ { get { return new Bool4(Y, Y, X, Z); } }
        public Bool4 YYYX { get { return new Bool4(Y, Y, Y, X); } }
        public Bool4 YYYY { get { return new Bool4(Y, Y, Y, Y); } }
        public Bool4 YYYZ { get { return new Bool4(Y, Y, Y, Z); } }
        public Bool4 YYZX { get { return new Bool4(Y, Y, Z, X); } }
        public Bool4 YYZY { get { return new Bool4(Y, Y, Z, Y); } }
        public Bool4 YYZZ { get { return new Bool4(Y, Y, Z, Z); } }
        public Bool4 YZXX { get { return new Bool4(Y, Z, X, X); } }
        public Bool4 YZXY { get { return new Bool4(Y, Z, X, Y); } }
        public Bool4 YZXZ { get { return new Bool4(Y, Z, X, Z); } }
        public Bool4 YZYX { get { return new Bool4(Y, Z, Y, X); } }
        public Bool4 YZYY { get { return new Bool4(Y, Z, Y, Y); } }
        public Bool4 YZYZ { get { return new Bool4(Y, Z, Y, Z); } }
        public Bool4 YZZX { get { return new Bool4(Y, Z, Z, X); } }
        public Bool4 YZZY { get { return new Bool4(Y, Z, Z, Y); } }
        public Bool4 YZZZ { get { return new Bool4(Y, Z, Z, Z); } }
        public Bool4 ZXXX { get { return new Bool4(Z, X, X, X); } }
        public Bool4 ZXXY { get { return new Bool4(Z, X, X, Y); } }
        public Bool4 ZXXZ { get { return new Bool4(Z, X, X, Z); } }
        public Bool4 ZXYX { get { return new Bool4(Z, X, Y, X); } }
        public Bool4 ZXYY { get { return new Bool4(Z, X, Y, Y); } }
        public Bool4 ZXYZ { get { return new Bool4(Z, X, Y, Z); } }
        public Bool4 ZXZX { get { return new Bool4(Z, X, Z, X); } }
        public Bool4 ZXZY { get { return new Bool4(Z, X, Z, Y); } }
        public Bool4 ZXZZ { get { return new Bool4(Z, X, Z, Z); } }
        public Bool4 ZYXX { get { return new Bool4(Z, Y, X, X); } }
        public Bool4 ZYXY { get { return new Bool4(Z, Y, X, Y); } }
        public Bool4 ZYXZ { get { return new Bool4(Z, Y, X, Z); } }
        public Bool4 ZYYX { get { return new Bool4(Z, Y, Y, X); } }
        public Bool4 ZYYY { get { return new Bool4(Z, Y, Y, Y); } }
        public Bool4 ZYYZ { get { return new Bool4(Z, Y, Y, Z); } }
        public Bool4 ZYZX { get { return new Bool4(Z, Y, Z, X); } }
        public Bool4 ZYZY { get { return new Bool4(Z, Y, Z, Y); } }
        public Bool4 ZYZZ { get { return new Bool4(Z, Y, Z, Z); } }
        public Bool4 ZZXX { get { return new Bool4(Z, Z, X, X); } }
        public Bool4 ZZXY { get { return new Bool4(Z, Z, X, Y); } }
        public Bool4 ZZXZ { get { return new Bool4(Z, Z, X, Z); } }
        public Bool4 ZZYX { get { return new Bool4(Z, Z, Y, X); } }
        public Bool4 ZZYY { get { return new Bool4(Z, Z, Y, Y); } }
        public Bool4 ZZYZ { get { return new Bool4(Z, Z, Y, Z); } }
        public Bool4 ZZZX { get { return new Bool4(Z, Z, Z, X); } }
        public Bool4 ZZZY { get { return new Bool4(Z, Z, Z, Y); } }
        public Bool4 ZZZZ { get { return new Bool4(Z, Z, Z, Z); } }
#endif
    }

    /// <summary>4 values of the type bool: in HLSL and in MSL the type bool4, in GLSL bvec4.</summary>
    [Hlsl("bool4"), Glsl("bvec4"), Msl("bool4")]
    public struct Bool4
    {
        [Native("x")] public bool X;
        [Native("y")] public bool Y;
        [Native("z")] public bool Z;
        [Native("w")] public bool W;

#if CS2X_SHADER
        [Hlsl("bool4"), Glsl("bvec4"), Msl("bool4")] public extern Bool4(bool x, bool y, bool z, bool w);
        /// <summary>Every component is the value.</summary>
        [Hlsl("(bool4)"), Glsl("bvec4"), Msl("bool4")] public extern Bool4(bool value);
        [Hlsl("bool4"), Glsl("bvec4"), Msl("bool4")] public extern Bool4(Bool3 xyz, bool w);
        [Hlsl("bool4"), Glsl("bvec4"), Msl("bool4")] public extern Bool4(bool x, Bool3 yzw);
        [Hlsl("bool4"), Glsl("bvec4"), Msl("bool4")] public extern Bool4(Bool2 xy, Bool2 zw);
        [Hlsl("bool4"), Glsl("bvec4"), Msl("bool4")] public extern Bool4(Bool2 xy, bool z, bool w);
        [Hlsl("bool4"), Glsl("bvec4"), Msl("bool4")] public extern Bool4(bool x, Bool2 yz, bool w);
        [Hlsl("bool4"), Glsl("bvec4"), Msl("bool4")] public extern Bool4(bool x, bool y, Bool2 zw);

        [Hlsl("(bool4)"), Glsl("bvec4"), Msl("($1 != float4(0.0f))")] public static extern explicit operator Bool4(Float4 value);
        [Hlsl("(bool4)"), Glsl("bvec4"), Msl("($1 != int4(0))")] public static extern explicit operator Bool4(Int4 value);
        [Hlsl("(bool4)"), Glsl("bvec4"), Msl("($1 != uint4(0u))"), ShaderModel(4, 0)] public static extern explicit operator Bool4(UInt4 value);

        [Native("[]")] public extern bool this[int index] { get; set; }

        [Hlsl("=="), Glsl("equal"), Msl("==")] public static extern Bool4 operator ==(Bool4 left, Bool4 right);
        [Hlsl("!="), Glsl("notEqual"), Msl("!=")] public static extern Bool4 operator !=(Bool4 left, Bool4 right);
        [Hlsl("!"), Glsl("not"), Msl("!")] public static extern Bool4 operator !(Bool4 value);
        /// <summary>Each component of one and the same of the other. Both sides are computed.</summary>
        [Hlsl("&&"), Glsl("bvec4($1.x && $2.x, $1.y && $2.y, $1.z && $2.z, $1.w && $2.w)"), Msl("&&")] public static extern Bool4 operator &(Bool4 left, Bool4 right);
        /// <summary>Each component of one or the same of the other. Both sides are computed.</summary>
        [Hlsl("||"), Glsl("bvec4($1.x || $2.x, $1.y || $2.y, $1.z || $2.z, $1.w || $2.w)"), Msl("||")] public static extern Bool4 operator |(Bool4 left, Bool4 right);

        [Native("xx")] public extern Bool2 XX { get; }
        [Native("xy")] public extern Bool2 XY { get; set; }
        [Native("xz")] public extern Bool2 XZ { get; set; }
        [Native("xw")] public extern Bool2 XW { get; set; }
        [Native("yx")] public extern Bool2 YX { get; set; }
        [Native("yy")] public extern Bool2 YY { get; }
        [Native("yz")] public extern Bool2 YZ { get; set; }
        [Native("yw")] public extern Bool2 YW { get; set; }
        [Native("zx")] public extern Bool2 ZX { get; set; }
        [Native("zy")] public extern Bool2 ZY { get; set; }
        [Native("zz")] public extern Bool2 ZZ { get; }
        [Native("zw")] public extern Bool2 ZW { get; set; }
        [Native("wx")] public extern Bool2 WX { get; set; }
        [Native("wy")] public extern Bool2 WY { get; set; }
        [Native("wz")] public extern Bool2 WZ { get; set; }
        [Native("ww")] public extern Bool2 WW { get; }
        [Native("xxx")] public extern Bool3 XXX { get; }
        [Native("xxy")] public extern Bool3 XXY { get; }
        [Native("xxz")] public extern Bool3 XXZ { get; }
        [Native("xxw")] public extern Bool3 XXW { get; }
        [Native("xyx")] public extern Bool3 XYX { get; }
        [Native("xyy")] public extern Bool3 XYY { get; }
        [Native("xyz")] public extern Bool3 XYZ { get; set; }
        [Native("xyw")] public extern Bool3 XYW { get; set; }
        [Native("xzx")] public extern Bool3 XZX { get; }
        [Native("xzy")] public extern Bool3 XZY { get; set; }
        [Native("xzz")] public extern Bool3 XZZ { get; }
        [Native("xzw")] public extern Bool3 XZW { get; set; }
        [Native("xwx")] public extern Bool3 XWX { get; }
        [Native("xwy")] public extern Bool3 XWY { get; set; }
        [Native("xwz")] public extern Bool3 XWZ { get; set; }
        [Native("xww")] public extern Bool3 XWW { get; }
        [Native("yxx")] public extern Bool3 YXX { get; }
        [Native("yxy")] public extern Bool3 YXY { get; }
        [Native("yxz")] public extern Bool3 YXZ { get; set; }
        [Native("yxw")] public extern Bool3 YXW { get; set; }
        [Native("yyx")] public extern Bool3 YYX { get; }
        [Native("yyy")] public extern Bool3 YYY { get; }
        [Native("yyz")] public extern Bool3 YYZ { get; }
        [Native("yyw")] public extern Bool3 YYW { get; }
        [Native("yzx")] public extern Bool3 YZX { get; set; }
        [Native("yzy")] public extern Bool3 YZY { get; }
        [Native("yzz")] public extern Bool3 YZZ { get; }
        [Native("yzw")] public extern Bool3 YZW { get; set; }
        [Native("ywx")] public extern Bool3 YWX { get; set; }
        [Native("ywy")] public extern Bool3 YWY { get; }
        [Native("ywz")] public extern Bool3 YWZ { get; set; }
        [Native("yww")] public extern Bool3 YWW { get; }
        [Native("zxx")] public extern Bool3 ZXX { get; }
        [Native("zxy")] public extern Bool3 ZXY { get; set; }
        [Native("zxz")] public extern Bool3 ZXZ { get; }
        [Native("zxw")] public extern Bool3 ZXW { get; set; }
        [Native("zyx")] public extern Bool3 ZYX { get; set; }
        [Native("zyy")] public extern Bool3 ZYY { get; }
        [Native("zyz")] public extern Bool3 ZYZ { get; }
        [Native("zyw")] public extern Bool3 ZYW { get; set; }
        [Native("zzx")] public extern Bool3 ZZX { get; }
        [Native("zzy")] public extern Bool3 ZZY { get; }
        [Native("zzz")] public extern Bool3 ZZZ { get; }
        [Native("zzw")] public extern Bool3 ZZW { get; }
        [Native("zwx")] public extern Bool3 ZWX { get; set; }
        [Native("zwy")] public extern Bool3 ZWY { get; set; }
        [Native("zwz")] public extern Bool3 ZWZ { get; }
        [Native("zww")] public extern Bool3 ZWW { get; }
        [Native("wxx")] public extern Bool3 WXX { get; }
        [Native("wxy")] public extern Bool3 WXY { get; set; }
        [Native("wxz")] public extern Bool3 WXZ { get; set; }
        [Native("wxw")] public extern Bool3 WXW { get; }
        [Native("wyx")] public extern Bool3 WYX { get; set; }
        [Native("wyy")] public extern Bool3 WYY { get; }
        [Native("wyz")] public extern Bool3 WYZ { get; set; }
        [Native("wyw")] public extern Bool3 WYW { get; }
        [Native("wzx")] public extern Bool3 WZX { get; set; }
        [Native("wzy")] public extern Bool3 WZY { get; set; }
        [Native("wzz")] public extern Bool3 WZZ { get; }
        [Native("wzw")] public extern Bool3 WZW { get; }
        [Native("wwx")] public extern Bool3 WWX { get; }
        [Native("wwy")] public extern Bool3 WWY { get; }
        [Native("wwz")] public extern Bool3 WWZ { get; }
        [Native("www")] public extern Bool3 WWW { get; }
        [Native("xxxx")] public extern Bool4 XXXX { get; }
        [Native("xxxy")] public extern Bool4 XXXY { get; }
        [Native("xxxz")] public extern Bool4 XXXZ { get; }
        [Native("xxxw")] public extern Bool4 XXXW { get; }
        [Native("xxyx")] public extern Bool4 XXYX { get; }
        [Native("xxyy")] public extern Bool4 XXYY { get; }
        [Native("xxyz")] public extern Bool4 XXYZ { get; }
        [Native("xxyw")] public extern Bool4 XXYW { get; }
        [Native("xxzx")] public extern Bool4 XXZX { get; }
        [Native("xxzy")] public extern Bool4 XXZY { get; }
        [Native("xxzz")] public extern Bool4 XXZZ { get; }
        [Native("xxzw")] public extern Bool4 XXZW { get; }
        [Native("xxwx")] public extern Bool4 XXWX { get; }
        [Native("xxwy")] public extern Bool4 XXWY { get; }
        [Native("xxwz")] public extern Bool4 XXWZ { get; }
        [Native("xxww")] public extern Bool4 XXWW { get; }
        [Native("xyxx")] public extern Bool4 XYXX { get; }
        [Native("xyxy")] public extern Bool4 XYXY { get; }
        [Native("xyxz")] public extern Bool4 XYXZ { get; }
        [Native("xyxw")] public extern Bool4 XYXW { get; }
        [Native("xyyx")] public extern Bool4 XYYX { get; }
        [Native("xyyy")] public extern Bool4 XYYY { get; }
        [Native("xyyz")] public extern Bool4 XYYZ { get; }
        [Native("xyyw")] public extern Bool4 XYYW { get; }
        [Native("xyzx")] public extern Bool4 XYZX { get; }
        [Native("xyzy")] public extern Bool4 XYZY { get; }
        [Native("xyzz")] public extern Bool4 XYZZ { get; }
        [Native("xyzw")] public extern Bool4 XYZW { get; set; }
        [Native("xywx")] public extern Bool4 XYWX { get; }
        [Native("xywy")] public extern Bool4 XYWY { get; }
        [Native("xywz")] public extern Bool4 XYWZ { get; set; }
        [Native("xyww")] public extern Bool4 XYWW { get; }
        [Native("xzxx")] public extern Bool4 XZXX { get; }
        [Native("xzxy")] public extern Bool4 XZXY { get; }
        [Native("xzxz")] public extern Bool4 XZXZ { get; }
        [Native("xzxw")] public extern Bool4 XZXW { get; }
        [Native("xzyx")] public extern Bool4 XZYX { get; }
        [Native("xzyy")] public extern Bool4 XZYY { get; }
        [Native("xzyz")] public extern Bool4 XZYZ { get; }
        [Native("xzyw")] public extern Bool4 XZYW { get; set; }
        [Native("xzzx")] public extern Bool4 XZZX { get; }
        [Native("xzzy")] public extern Bool4 XZZY { get; }
        [Native("xzzz")] public extern Bool4 XZZZ { get; }
        [Native("xzzw")] public extern Bool4 XZZW { get; }
        [Native("xzwx")] public extern Bool4 XZWX { get; }
        [Native("xzwy")] public extern Bool4 XZWY { get; set; }
        [Native("xzwz")] public extern Bool4 XZWZ { get; }
        [Native("xzww")] public extern Bool4 XZWW { get; }
        [Native("xwxx")] public extern Bool4 XWXX { get; }
        [Native("xwxy")] public extern Bool4 XWXY { get; }
        [Native("xwxz")] public extern Bool4 XWXZ { get; }
        [Native("xwxw")] public extern Bool4 XWXW { get; }
        [Native("xwyx")] public extern Bool4 XWYX { get; }
        [Native("xwyy")] public extern Bool4 XWYY { get; }
        [Native("xwyz")] public extern Bool4 XWYZ { get; set; }
        [Native("xwyw")] public extern Bool4 XWYW { get; }
        [Native("xwzx")] public extern Bool4 XWZX { get; }
        [Native("xwzy")] public extern Bool4 XWZY { get; set; }
        [Native("xwzz")] public extern Bool4 XWZZ { get; }
        [Native("xwzw")] public extern Bool4 XWZW { get; }
        [Native("xwwx")] public extern Bool4 XWWX { get; }
        [Native("xwwy")] public extern Bool4 XWWY { get; }
        [Native("xwwz")] public extern Bool4 XWWZ { get; }
        [Native("xwww")] public extern Bool4 XWWW { get; }
        [Native("yxxx")] public extern Bool4 YXXX { get; }
        [Native("yxxy")] public extern Bool4 YXXY { get; }
        [Native("yxxz")] public extern Bool4 YXXZ { get; }
        [Native("yxxw")] public extern Bool4 YXXW { get; }
        [Native("yxyx")] public extern Bool4 YXYX { get; }
        [Native("yxyy")] public extern Bool4 YXYY { get; }
        [Native("yxyz")] public extern Bool4 YXYZ { get; }
        [Native("yxyw")] public extern Bool4 YXYW { get; }
        [Native("yxzx")] public extern Bool4 YXZX { get; }
        [Native("yxzy")] public extern Bool4 YXZY { get; }
        [Native("yxzz")] public extern Bool4 YXZZ { get; }
        [Native("yxzw")] public extern Bool4 YXZW { get; set; }
        [Native("yxwx")] public extern Bool4 YXWX { get; }
        [Native("yxwy")] public extern Bool4 YXWY { get; }
        [Native("yxwz")] public extern Bool4 YXWZ { get; set; }
        [Native("yxww")] public extern Bool4 YXWW { get; }
        [Native("yyxx")] public extern Bool4 YYXX { get; }
        [Native("yyxy")] public extern Bool4 YYXY { get; }
        [Native("yyxz")] public extern Bool4 YYXZ { get; }
        [Native("yyxw")] public extern Bool4 YYXW { get; }
        [Native("yyyx")] public extern Bool4 YYYX { get; }
        [Native("yyyy")] public extern Bool4 YYYY { get; }
        [Native("yyyz")] public extern Bool4 YYYZ { get; }
        [Native("yyyw")] public extern Bool4 YYYW { get; }
        [Native("yyzx")] public extern Bool4 YYZX { get; }
        [Native("yyzy")] public extern Bool4 YYZY { get; }
        [Native("yyzz")] public extern Bool4 YYZZ { get; }
        [Native("yyzw")] public extern Bool4 YYZW { get; }
        [Native("yywx")] public extern Bool4 YYWX { get; }
        [Native("yywy")] public extern Bool4 YYWY { get; }
        [Native("yywz")] public extern Bool4 YYWZ { get; }
        [Native("yyww")] public extern Bool4 YYWW { get; }
        [Native("yzxx")] public extern Bool4 YZXX { get; }
        [Native("yzxy")] public extern Bool4 YZXY { get; }
        [Native("yzxz")] public extern Bool4 YZXZ { get; }
        [Native("yzxw")] public extern Bool4 YZXW { get; set; }
        [Native("yzyx")] public extern Bool4 YZYX { get; }
        [Native("yzyy")] public extern Bool4 YZYY { get; }
        [Native("yzyz")] public extern Bool4 YZYZ { get; }
        [Native("yzyw")] public extern Bool4 YZYW { get; }
        [Native("yzzx")] public extern Bool4 YZZX { get; }
        [Native("yzzy")] public extern Bool4 YZZY { get; }
        [Native("yzzz")] public extern Bool4 YZZZ { get; }
        [Native("yzzw")] public extern Bool4 YZZW { get; }
        [Native("yzwx")] public extern Bool4 YZWX { get; set; }
        [Native("yzwy")] public extern Bool4 YZWY { get; }
        [Native("yzwz")] public extern Bool4 YZWZ { get; }
        [Native("yzww")] public extern Bool4 YZWW { get; }
        [Native("ywxx")] public extern Bool4 YWXX { get; }
        [Native("ywxy")] public extern Bool4 YWXY { get; }
        [Native("ywxz")] public extern Bool4 YWXZ { get; set; }
        [Native("ywxw")] public extern Bool4 YWXW { get; }
        [Native("ywyx")] public extern Bool4 YWYX { get; }
        [Native("ywyy")] public extern Bool4 YWYY { get; }
        [Native("ywyz")] public extern Bool4 YWYZ { get; }
        [Native("ywyw")] public extern Bool4 YWYW { get; }
        [Native("ywzx")] public extern Bool4 YWZX { get; set; }
        [Native("ywzy")] public extern Bool4 YWZY { get; }
        [Native("ywzz")] public extern Bool4 YWZZ { get; }
        [Native("ywzw")] public extern Bool4 YWZW { get; }
        [Native("ywwx")] public extern Bool4 YWWX { get; }
        [Native("ywwy")] public extern Bool4 YWWY { get; }
        [Native("ywwz")] public extern Bool4 YWWZ { get; }
        [Native("ywww")] public extern Bool4 YWWW { get; }
        [Native("zxxx")] public extern Bool4 ZXXX { get; }
        [Native("zxxy")] public extern Bool4 ZXXY { get; }
        [Native("zxxz")] public extern Bool4 ZXXZ { get; }
        [Native("zxxw")] public extern Bool4 ZXXW { get; }
        [Native("zxyx")] public extern Bool4 ZXYX { get; }
        [Native("zxyy")] public extern Bool4 ZXYY { get; }
        [Native("zxyz")] public extern Bool4 ZXYZ { get; }
        [Native("zxyw")] public extern Bool4 ZXYW { get; set; }
        [Native("zxzx")] public extern Bool4 ZXZX { get; }
        [Native("zxzy")] public extern Bool4 ZXZY { get; }
        [Native("zxzz")] public extern Bool4 ZXZZ { get; }
        [Native("zxzw")] public extern Bool4 ZXZW { get; }
        [Native("zxwx")] public extern Bool4 ZXWX { get; }
        [Native("zxwy")] public extern Bool4 ZXWY { get; set; }
        [Native("zxwz")] public extern Bool4 ZXWZ { get; }
        [Native("zxww")] public extern Bool4 ZXWW { get; }
        [Native("zyxx")] public extern Bool4 ZYXX { get; }
        [Native("zyxy")] public extern Bool4 ZYXY { get; }
        [Native("zyxz")] public extern Bool4 ZYXZ { get; }
        [Native("zyxw")] public extern Bool4 ZYXW { get; set; }
        [Native("zyyx")] public extern Bool4 ZYYX { get; }
        [Native("zyyy")] public extern Bool4 ZYYY { get; }
        [Native("zyyz")] public extern Bool4 ZYYZ { get; }
        [Native("zyyw")] public extern Bool4 ZYYW { get; }
        [Native("zyzx")] public extern Bool4 ZYZX { get; }
        [Native("zyzy")] public extern Bool4 ZYZY { get; }
        [Native("zyzz")] public extern Bool4 ZYZZ { get; }
        [Native("zyzw")] public extern Bool4 ZYZW { get; }
        [Native("zywx")] public extern Bool4 ZYWX { get; set; }
        [Native("zywy")] public extern Bool4 ZYWY { get; }
        [Native("zywz")] public extern Bool4 ZYWZ { get; }
        [Native("zyww")] public extern Bool4 ZYWW { get; }
        [Native("zzxx")] public extern Bool4 ZZXX { get; }
        [Native("zzxy")] public extern Bool4 ZZXY { get; }
        [Native("zzxz")] public extern Bool4 ZZXZ { get; }
        [Native("zzxw")] public extern Bool4 ZZXW { get; }
        [Native("zzyx")] public extern Bool4 ZZYX { get; }
        [Native("zzyy")] public extern Bool4 ZZYY { get; }
        [Native("zzyz")] public extern Bool4 ZZYZ { get; }
        [Native("zzyw")] public extern Bool4 ZZYW { get; }
        [Native("zzzx")] public extern Bool4 ZZZX { get; }
        [Native("zzzy")] public extern Bool4 ZZZY { get; }
        [Native("zzzz")] public extern Bool4 ZZZZ { get; }
        [Native("zzzw")] public extern Bool4 ZZZW { get; }
        [Native("zzwx")] public extern Bool4 ZZWX { get; }
        [Native("zzwy")] public extern Bool4 ZZWY { get; }
        [Native("zzwz")] public extern Bool4 ZZWZ { get; }
        [Native("zzww")] public extern Bool4 ZZWW { get; }
        [Native("zwxx")] public extern Bool4 ZWXX { get; }
        [Native("zwxy")] public extern Bool4 ZWXY { get; set; }
        [Native("zwxz")] public extern Bool4 ZWXZ { get; }
        [Native("zwxw")] public extern Bool4 ZWXW { get; }
        [Native("zwyx")] public extern Bool4 ZWYX { get; set; }
        [Native("zwyy")] public extern Bool4 ZWYY { get; }
        [Native("zwyz")] public extern Bool4 ZWYZ { get; }
        [Native("zwyw")] public extern Bool4 ZWYW { get; }
        [Native("zwzx")] public extern Bool4 ZWZX { get; }
        [Native("zwzy")] public extern Bool4 ZWZY { get; }
        [Native("zwzz")] public extern Bool4 ZWZZ { get; }
        [Native("zwzw")] public extern Bool4 ZWZW { get; }
        [Native("zwwx")] public extern Bool4 ZWWX { get; }
        [Native("zwwy")] public extern Bool4 ZWWY { get; }
        [Native("zwwz")] public extern Bool4 ZWWZ { get; }
        [Native("zwww")] public extern Bool4 ZWWW { get; }
        [Native("wxxx")] public extern Bool4 WXXX { get; }
        [Native("wxxy")] public extern Bool4 WXXY { get; }
        [Native("wxxz")] public extern Bool4 WXXZ { get; }
        [Native("wxxw")] public extern Bool4 WXXW { get; }
        [Native("wxyx")] public extern Bool4 WXYX { get; }
        [Native("wxyy")] public extern Bool4 WXYY { get; }
        [Native("wxyz")] public extern Bool4 WXYZ { get; set; }
        [Native("wxyw")] public extern Bool4 WXYW { get; }
        [Native("wxzx")] public extern Bool4 WXZX { get; }
        [Native("wxzy")] public extern Bool4 WXZY { get; set; }
        [Native("wxzz")] public extern Bool4 WXZZ { get; }
        [Native("wxzw")] public extern Bool4 WXZW { get; }
        [Native("wxwx")] public extern Bool4 WXWX { get; }
        [Native("wxwy")] public extern Bool4 WXWY { get; }
        [Native("wxwz")] public extern Bool4 WXWZ { get; }
        [Native("wxww")] public extern Bool4 WXWW { get; }
        [Native("wyxx")] public extern Bool4 WYXX { get; }
        [Native("wyxy")] public extern Bool4 WYXY { get; }
        [Native("wyxz")] public extern Bool4 WYXZ { get; set; }
        [Native("wyxw")] public extern Bool4 WYXW { get; }
        [Native("wyyx")] public extern Bool4 WYYX { get; }
        [Native("wyyy")] public extern Bool4 WYYY { get; }
        [Native("wyyz")] public extern Bool4 WYYZ { get; }
        [Native("wyyw")] public extern Bool4 WYYW { get; }
        [Native("wyzx")] public extern Bool4 WYZX { get; set; }
        [Native("wyzy")] public extern Bool4 WYZY { get; }
        [Native("wyzz")] public extern Bool4 WYZZ { get; }
        [Native("wyzw")] public extern Bool4 WYZW { get; }
        [Native("wywx")] public extern Bool4 WYWX { get; }
        [Native("wywy")] public extern Bool4 WYWY { get; }
        [Native("wywz")] public extern Bool4 WYWZ { get; }
        [Native("wyww")] public extern Bool4 WYWW { get; }
        [Native("wzxx")] public extern Bool4 WZXX { get; }
        [Native("wzxy")] public extern Bool4 WZXY { get; set; }
        [Native("wzxz")] public extern Bool4 WZXZ { get; }
        [Native("wzxw")] public extern Bool4 WZXW { get; }
        [Native("wzyx")] public extern Bool4 WZYX { get; set; }
        [Native("wzyy")] public extern Bool4 WZYY { get; }
        [Native("wzyz")] public extern Bool4 WZYZ { get; }
        [Native("wzyw")] public extern Bool4 WZYW { get; }
        [Native("wzzx")] public extern Bool4 WZZX { get; }
        [Native("wzzy")] public extern Bool4 WZZY { get; }
        [Native("wzzz")] public extern Bool4 WZZZ { get; }
        [Native("wzzw")] public extern Bool4 WZZW { get; }
        [Native("wzwx")] public extern Bool4 WZWX { get; }
        [Native("wzwy")] public extern Bool4 WZWY { get; }
        [Native("wzwz")] public extern Bool4 WZWZ { get; }
        [Native("wzww")] public extern Bool4 WZWW { get; }
        [Native("wwxx")] public extern Bool4 WWXX { get; }
        [Native("wwxy")] public extern Bool4 WWXY { get; }
        [Native("wwxz")] public extern Bool4 WWXZ { get; }
        [Native("wwxw")] public extern Bool4 WWXW { get; }
        [Native("wwyx")] public extern Bool4 WWYX { get; }
        [Native("wwyy")] public extern Bool4 WWYY { get; }
        [Native("wwyz")] public extern Bool4 WWYZ { get; }
        [Native("wwyw")] public extern Bool4 WWYW { get; }
        [Native("wwzx")] public extern Bool4 WWZX { get; }
        [Native("wwzy")] public extern Bool4 WWZY { get; }
        [Native("wwzz")] public extern Bool4 WWZZ { get; }
        [Native("wwzw")] public extern Bool4 WWZW { get; }
        [Native("wwwx")] public extern Bool4 WWWX { get; }
        [Native("wwwy")] public extern Bool4 WWWY { get; }
        [Native("wwwz")] public extern Bool4 WWWZ { get; }
        [Native("wwww")] public extern Bool4 WWWW { get; }
#else
        public Bool4(bool x, bool y, bool z, bool w) { X = x; Y = y; Z = z; W = w; }
        /// <summary>Every component is the value.</summary>
        public Bool4(bool value) { X = value; Y = value; Z = value; W = value; }
        public Bool4(Bool3 xyz, bool w) { X = xyz.X; Y = xyz.Y; Z = xyz.Z; W = w; }
        public Bool4(bool x, Bool3 yzw) { X = x; Y = yzw.X; Z = yzw.Y; W = yzw.Z; }
        public Bool4(Bool2 xy, Bool2 zw) { X = xy.X; Y = xy.Y; Z = zw.X; W = zw.Y; }
        public Bool4(Bool2 xy, bool z, bool w) { X = xy.X; Y = xy.Y; Z = z; W = w; }
        public Bool4(bool x, Bool2 yz, bool w) { X = x; Y = yz.X; Z = yz.Y; W = w; }
        public Bool4(bool x, bool y, Bool2 zw) { X = x; Y = y; Z = zw.X; W = zw.Y; }

        public static explicit operator Bool4(Float4 value) { return new Bool4(value.X != 0f, value.Y != 0f, value.Z != 0f, value.W != 0f); }
        public static explicit operator Bool4(Int4 value) { return new Bool4(value.X != 0, value.Y != 0, value.Z != 0, value.W != 0); }
        public static explicit operator Bool4(UInt4 value) { return new Bool4(value.X != 0u, value.Y != 0u, value.Z != 0u, value.W != 0u); }

        public bool this[int index]
        {
            get { switch (index) { case 0: return X; case 1: return Y; case 2: return Z; case 3: return W; default: throw new IndexOutOfRangeException(); } }
            set { switch (index) { case 0: X = value; break; case 1: Y = value; break; case 2: Z = value; break; case 3: W = value; break; default: throw new IndexOutOfRangeException(); } }
        }

        public static Bool4 operator ==(Bool4 left, Bool4 right) { return new Bool4(left.X == right.X, left.Y == right.Y, left.Z == right.Z, left.W == right.W); }
        public static Bool4 operator !=(Bool4 left, Bool4 right) { return new Bool4(left.X != right.X, left.Y != right.Y, left.Z != right.Z, left.W != right.W); }
        public static Bool4 operator !(Bool4 value) { return new Bool4(!value.X, !value.Y, !value.Z, !value.W); }
        /// <summary>Each component of one and the same of the other. Both sides are computed.</summary>
        public static Bool4 operator &(Bool4 left, Bool4 right) { return new Bool4(left.X && right.X, left.Y && right.Y, left.Z && right.Z, left.W && right.W); }
        /// <summary>Each component of one or the same of the other. Both sides are computed.</summary>
        public static Bool4 operator |(Bool4 left, Bool4 right) { return new Bool4(left.X || right.X, left.Y || right.Y, left.Z || right.Z, left.W || right.W); }

        public Bool2 XX { get { return new Bool2(X, X); } }
        public Bool2 XY { get { return new Bool2(X, Y); } set { X = value.X; Y = value.Y; } }
        public Bool2 XZ { get { return new Bool2(X, Z); } set { X = value.X; Z = value.Y; } }
        public Bool2 XW { get { return new Bool2(X, W); } set { X = value.X; W = value.Y; } }
        public Bool2 YX { get { return new Bool2(Y, X); } set { Y = value.X; X = value.Y; } }
        public Bool2 YY { get { return new Bool2(Y, Y); } }
        public Bool2 YZ { get { return new Bool2(Y, Z); } set { Y = value.X; Z = value.Y; } }
        public Bool2 YW { get { return new Bool2(Y, W); } set { Y = value.X; W = value.Y; } }
        public Bool2 ZX { get { return new Bool2(Z, X); } set { Z = value.X; X = value.Y; } }
        public Bool2 ZY { get { return new Bool2(Z, Y); } set { Z = value.X; Y = value.Y; } }
        public Bool2 ZZ { get { return new Bool2(Z, Z); } }
        public Bool2 ZW { get { return new Bool2(Z, W); } set { Z = value.X; W = value.Y; } }
        public Bool2 WX { get { return new Bool2(W, X); } set { W = value.X; X = value.Y; } }
        public Bool2 WY { get { return new Bool2(W, Y); } set { W = value.X; Y = value.Y; } }
        public Bool2 WZ { get { return new Bool2(W, Z); } set { W = value.X; Z = value.Y; } }
        public Bool2 WW { get { return new Bool2(W, W); } }
        public Bool3 XXX { get { return new Bool3(X, X, X); } }
        public Bool3 XXY { get { return new Bool3(X, X, Y); } }
        public Bool3 XXZ { get { return new Bool3(X, X, Z); } }
        public Bool3 XXW { get { return new Bool3(X, X, W); } }
        public Bool3 XYX { get { return new Bool3(X, Y, X); } }
        public Bool3 XYY { get { return new Bool3(X, Y, Y); } }
        public Bool3 XYZ { get { return new Bool3(X, Y, Z); } set { X = value.X; Y = value.Y; Z = value.Z; } }
        public Bool3 XYW { get { return new Bool3(X, Y, W); } set { X = value.X; Y = value.Y; W = value.Z; } }
        public Bool3 XZX { get { return new Bool3(X, Z, X); } }
        public Bool3 XZY { get { return new Bool3(X, Z, Y); } set { X = value.X; Z = value.Y; Y = value.Z; } }
        public Bool3 XZZ { get { return new Bool3(X, Z, Z); } }
        public Bool3 XZW { get { return new Bool3(X, Z, W); } set { X = value.X; Z = value.Y; W = value.Z; } }
        public Bool3 XWX { get { return new Bool3(X, W, X); } }
        public Bool3 XWY { get { return new Bool3(X, W, Y); } set { X = value.X; W = value.Y; Y = value.Z; } }
        public Bool3 XWZ { get { return new Bool3(X, W, Z); } set { X = value.X; W = value.Y; Z = value.Z; } }
        public Bool3 XWW { get { return new Bool3(X, W, W); } }
        public Bool3 YXX { get { return new Bool3(Y, X, X); } }
        public Bool3 YXY { get { return new Bool3(Y, X, Y); } }
        public Bool3 YXZ { get { return new Bool3(Y, X, Z); } set { Y = value.X; X = value.Y; Z = value.Z; } }
        public Bool3 YXW { get { return new Bool3(Y, X, W); } set { Y = value.X; X = value.Y; W = value.Z; } }
        public Bool3 YYX { get { return new Bool3(Y, Y, X); } }
        public Bool3 YYY { get { return new Bool3(Y, Y, Y); } }
        public Bool3 YYZ { get { return new Bool3(Y, Y, Z); } }
        public Bool3 YYW { get { return new Bool3(Y, Y, W); } }
        public Bool3 YZX { get { return new Bool3(Y, Z, X); } set { Y = value.X; Z = value.Y; X = value.Z; } }
        public Bool3 YZY { get { return new Bool3(Y, Z, Y); } }
        public Bool3 YZZ { get { return new Bool3(Y, Z, Z); } }
        public Bool3 YZW { get { return new Bool3(Y, Z, W); } set { Y = value.X; Z = value.Y; W = value.Z; } }
        public Bool3 YWX { get { return new Bool3(Y, W, X); } set { Y = value.X; W = value.Y; X = value.Z; } }
        public Bool3 YWY { get { return new Bool3(Y, W, Y); } }
        public Bool3 YWZ { get { return new Bool3(Y, W, Z); } set { Y = value.X; W = value.Y; Z = value.Z; } }
        public Bool3 YWW { get { return new Bool3(Y, W, W); } }
        public Bool3 ZXX { get { return new Bool3(Z, X, X); } }
        public Bool3 ZXY { get { return new Bool3(Z, X, Y); } set { Z = value.X; X = value.Y; Y = value.Z; } }
        public Bool3 ZXZ { get { return new Bool3(Z, X, Z); } }
        public Bool3 ZXW { get { return new Bool3(Z, X, W); } set { Z = value.X; X = value.Y; W = value.Z; } }
        public Bool3 ZYX { get { return new Bool3(Z, Y, X); } set { Z = value.X; Y = value.Y; X = value.Z; } }
        public Bool3 ZYY { get { return new Bool3(Z, Y, Y); } }
        public Bool3 ZYZ { get { return new Bool3(Z, Y, Z); } }
        public Bool3 ZYW { get { return new Bool3(Z, Y, W); } set { Z = value.X; Y = value.Y; W = value.Z; } }
        public Bool3 ZZX { get { return new Bool3(Z, Z, X); } }
        public Bool3 ZZY { get { return new Bool3(Z, Z, Y); } }
        public Bool3 ZZZ { get { return new Bool3(Z, Z, Z); } }
        public Bool3 ZZW { get { return new Bool3(Z, Z, W); } }
        public Bool3 ZWX { get { return new Bool3(Z, W, X); } set { Z = value.X; W = value.Y; X = value.Z; } }
        public Bool3 ZWY { get { return new Bool3(Z, W, Y); } set { Z = value.X; W = value.Y; Y = value.Z; } }
        public Bool3 ZWZ { get { return new Bool3(Z, W, Z); } }
        public Bool3 ZWW { get { return new Bool3(Z, W, W); } }
        public Bool3 WXX { get { return new Bool3(W, X, X); } }
        public Bool3 WXY { get { return new Bool3(W, X, Y); } set { W = value.X; X = value.Y; Y = value.Z; } }
        public Bool3 WXZ { get { return new Bool3(W, X, Z); } set { W = value.X; X = value.Y; Z = value.Z; } }
        public Bool3 WXW { get { return new Bool3(W, X, W); } }
        public Bool3 WYX { get { return new Bool3(W, Y, X); } set { W = value.X; Y = value.Y; X = value.Z; } }
        public Bool3 WYY { get { return new Bool3(W, Y, Y); } }
        public Bool3 WYZ { get { return new Bool3(W, Y, Z); } set { W = value.X; Y = value.Y; Z = value.Z; } }
        public Bool3 WYW { get { return new Bool3(W, Y, W); } }
        public Bool3 WZX { get { return new Bool3(W, Z, X); } set { W = value.X; Z = value.Y; X = value.Z; } }
        public Bool3 WZY { get { return new Bool3(W, Z, Y); } set { W = value.X; Z = value.Y; Y = value.Z; } }
        public Bool3 WZZ { get { return new Bool3(W, Z, Z); } }
        public Bool3 WZW { get { return new Bool3(W, Z, W); } }
        public Bool3 WWX { get { return new Bool3(W, W, X); } }
        public Bool3 WWY { get { return new Bool3(W, W, Y); } }
        public Bool3 WWZ { get { return new Bool3(W, W, Z); } }
        public Bool3 WWW { get { return new Bool3(W, W, W); } }
        public Bool4 XXXX { get { return new Bool4(X, X, X, X); } }
        public Bool4 XXXY { get { return new Bool4(X, X, X, Y); } }
        public Bool4 XXXZ { get { return new Bool4(X, X, X, Z); } }
        public Bool4 XXXW { get { return new Bool4(X, X, X, W); } }
        public Bool4 XXYX { get { return new Bool4(X, X, Y, X); } }
        public Bool4 XXYY { get { return new Bool4(X, X, Y, Y); } }
        public Bool4 XXYZ { get { return new Bool4(X, X, Y, Z); } }
        public Bool4 XXYW { get { return new Bool4(X, X, Y, W); } }
        public Bool4 XXZX { get { return new Bool4(X, X, Z, X); } }
        public Bool4 XXZY { get { return new Bool4(X, X, Z, Y); } }
        public Bool4 XXZZ { get { return new Bool4(X, X, Z, Z); } }
        public Bool4 XXZW { get { return new Bool4(X, X, Z, W); } }
        public Bool4 XXWX { get { return new Bool4(X, X, W, X); } }
        public Bool4 XXWY { get { return new Bool4(X, X, W, Y); } }
        public Bool4 XXWZ { get { return new Bool4(X, X, W, Z); } }
        public Bool4 XXWW { get { return new Bool4(X, X, W, W); } }
        public Bool4 XYXX { get { return new Bool4(X, Y, X, X); } }
        public Bool4 XYXY { get { return new Bool4(X, Y, X, Y); } }
        public Bool4 XYXZ { get { return new Bool4(X, Y, X, Z); } }
        public Bool4 XYXW { get { return new Bool4(X, Y, X, W); } }
        public Bool4 XYYX { get { return new Bool4(X, Y, Y, X); } }
        public Bool4 XYYY { get { return new Bool4(X, Y, Y, Y); } }
        public Bool4 XYYZ { get { return new Bool4(X, Y, Y, Z); } }
        public Bool4 XYYW { get { return new Bool4(X, Y, Y, W); } }
        public Bool4 XYZX { get { return new Bool4(X, Y, Z, X); } }
        public Bool4 XYZY { get { return new Bool4(X, Y, Z, Y); } }
        public Bool4 XYZZ { get { return new Bool4(X, Y, Z, Z); } }
        public Bool4 XYZW { get { return new Bool4(X, Y, Z, W); } set { X = value.X; Y = value.Y; Z = value.Z; W = value.W; } }
        public Bool4 XYWX { get { return new Bool4(X, Y, W, X); } }
        public Bool4 XYWY { get { return new Bool4(X, Y, W, Y); } }
        public Bool4 XYWZ { get { return new Bool4(X, Y, W, Z); } set { X = value.X; Y = value.Y; W = value.Z; Z = value.W; } }
        public Bool4 XYWW { get { return new Bool4(X, Y, W, W); } }
        public Bool4 XZXX { get { return new Bool4(X, Z, X, X); } }
        public Bool4 XZXY { get { return new Bool4(X, Z, X, Y); } }
        public Bool4 XZXZ { get { return new Bool4(X, Z, X, Z); } }
        public Bool4 XZXW { get { return new Bool4(X, Z, X, W); } }
        public Bool4 XZYX { get { return new Bool4(X, Z, Y, X); } }
        public Bool4 XZYY { get { return new Bool4(X, Z, Y, Y); } }
        public Bool4 XZYZ { get { return new Bool4(X, Z, Y, Z); } }
        public Bool4 XZYW { get { return new Bool4(X, Z, Y, W); } set { X = value.X; Z = value.Y; Y = value.Z; W = value.W; } }
        public Bool4 XZZX { get { return new Bool4(X, Z, Z, X); } }
        public Bool4 XZZY { get { return new Bool4(X, Z, Z, Y); } }
        public Bool4 XZZZ { get { return new Bool4(X, Z, Z, Z); } }
        public Bool4 XZZW { get { return new Bool4(X, Z, Z, W); } }
        public Bool4 XZWX { get { return new Bool4(X, Z, W, X); } }
        public Bool4 XZWY { get { return new Bool4(X, Z, W, Y); } set { X = value.X; Z = value.Y; W = value.Z; Y = value.W; } }
        public Bool4 XZWZ { get { return new Bool4(X, Z, W, Z); } }
        public Bool4 XZWW { get { return new Bool4(X, Z, W, W); } }
        public Bool4 XWXX { get { return new Bool4(X, W, X, X); } }
        public Bool4 XWXY { get { return new Bool4(X, W, X, Y); } }
        public Bool4 XWXZ { get { return new Bool4(X, W, X, Z); } }
        public Bool4 XWXW { get { return new Bool4(X, W, X, W); } }
        public Bool4 XWYX { get { return new Bool4(X, W, Y, X); } }
        public Bool4 XWYY { get { return new Bool4(X, W, Y, Y); } }
        public Bool4 XWYZ { get { return new Bool4(X, W, Y, Z); } set { X = value.X; W = value.Y; Y = value.Z; Z = value.W; } }
        public Bool4 XWYW { get { return new Bool4(X, W, Y, W); } }
        public Bool4 XWZX { get { return new Bool4(X, W, Z, X); } }
        public Bool4 XWZY { get { return new Bool4(X, W, Z, Y); } set { X = value.X; W = value.Y; Z = value.Z; Y = value.W; } }
        public Bool4 XWZZ { get { return new Bool4(X, W, Z, Z); } }
        public Bool4 XWZW { get { return new Bool4(X, W, Z, W); } }
        public Bool4 XWWX { get { return new Bool4(X, W, W, X); } }
        public Bool4 XWWY { get { return new Bool4(X, W, W, Y); } }
        public Bool4 XWWZ { get { return new Bool4(X, W, W, Z); } }
        public Bool4 XWWW { get { return new Bool4(X, W, W, W); } }
        public Bool4 YXXX { get { return new Bool4(Y, X, X, X); } }
        public Bool4 YXXY { get { return new Bool4(Y, X, X, Y); } }
        public Bool4 YXXZ { get { return new Bool4(Y, X, X, Z); } }
        public Bool4 YXXW { get { return new Bool4(Y, X, X, W); } }
        public Bool4 YXYX { get { return new Bool4(Y, X, Y, X); } }
        public Bool4 YXYY { get { return new Bool4(Y, X, Y, Y); } }
        public Bool4 YXYZ { get { return new Bool4(Y, X, Y, Z); } }
        public Bool4 YXYW { get { return new Bool4(Y, X, Y, W); } }
        public Bool4 YXZX { get { return new Bool4(Y, X, Z, X); } }
        public Bool4 YXZY { get { return new Bool4(Y, X, Z, Y); } }
        public Bool4 YXZZ { get { return new Bool4(Y, X, Z, Z); } }
        public Bool4 YXZW { get { return new Bool4(Y, X, Z, W); } set { Y = value.X; X = value.Y; Z = value.Z; W = value.W; } }
        public Bool4 YXWX { get { return new Bool4(Y, X, W, X); } }
        public Bool4 YXWY { get { return new Bool4(Y, X, W, Y); } }
        public Bool4 YXWZ { get { return new Bool4(Y, X, W, Z); } set { Y = value.X; X = value.Y; W = value.Z; Z = value.W; } }
        public Bool4 YXWW { get { return new Bool4(Y, X, W, W); } }
        public Bool4 YYXX { get { return new Bool4(Y, Y, X, X); } }
        public Bool4 YYXY { get { return new Bool4(Y, Y, X, Y); } }
        public Bool4 YYXZ { get { return new Bool4(Y, Y, X, Z); } }
        public Bool4 YYXW { get { return new Bool4(Y, Y, X, W); } }
        public Bool4 YYYX { get { return new Bool4(Y, Y, Y, X); } }
        public Bool4 YYYY { get { return new Bool4(Y, Y, Y, Y); } }
        public Bool4 YYYZ { get { return new Bool4(Y, Y, Y, Z); } }
        public Bool4 YYYW { get { return new Bool4(Y, Y, Y, W); } }
        public Bool4 YYZX { get { return new Bool4(Y, Y, Z, X); } }
        public Bool4 YYZY { get { return new Bool4(Y, Y, Z, Y); } }
        public Bool4 YYZZ { get { return new Bool4(Y, Y, Z, Z); } }
        public Bool4 YYZW { get { return new Bool4(Y, Y, Z, W); } }
        public Bool4 YYWX { get { return new Bool4(Y, Y, W, X); } }
        public Bool4 YYWY { get { return new Bool4(Y, Y, W, Y); } }
        public Bool4 YYWZ { get { return new Bool4(Y, Y, W, Z); } }
        public Bool4 YYWW { get { return new Bool4(Y, Y, W, W); } }
        public Bool4 YZXX { get { return new Bool4(Y, Z, X, X); } }
        public Bool4 YZXY { get { return new Bool4(Y, Z, X, Y); } }
        public Bool4 YZXZ { get { return new Bool4(Y, Z, X, Z); } }
        public Bool4 YZXW { get { return new Bool4(Y, Z, X, W); } set { Y = value.X; Z = value.Y; X = value.Z; W = value.W; } }
        public Bool4 YZYX { get { return new Bool4(Y, Z, Y, X); } }
        public Bool4 YZYY { get { return new Bool4(Y, Z, Y, Y); } }
        public Bool4 YZYZ { get { return new Bool4(Y, Z, Y, Z); } }
        public Bool4 YZYW { get { return new Bool4(Y, Z, Y, W); } }
        public Bool4 YZZX { get { return new Bool4(Y, Z, Z, X); } }
        public Bool4 YZZY { get { return new Bool4(Y, Z, Z, Y); } }
        public Bool4 YZZZ { get { return new Bool4(Y, Z, Z, Z); } }
        public Bool4 YZZW { get { return new Bool4(Y, Z, Z, W); } }
        public Bool4 YZWX { get { return new Bool4(Y, Z, W, X); } set { Y = value.X; Z = value.Y; W = value.Z; X = value.W; } }
        public Bool4 YZWY { get { return new Bool4(Y, Z, W, Y); } }
        public Bool4 YZWZ { get { return new Bool4(Y, Z, W, Z); } }
        public Bool4 YZWW { get { return new Bool4(Y, Z, W, W); } }
        public Bool4 YWXX { get { return new Bool4(Y, W, X, X); } }
        public Bool4 YWXY { get { return new Bool4(Y, W, X, Y); } }
        public Bool4 YWXZ { get { return new Bool4(Y, W, X, Z); } set { Y = value.X; W = value.Y; X = value.Z; Z = value.W; } }
        public Bool4 YWXW { get { return new Bool4(Y, W, X, W); } }
        public Bool4 YWYX { get { return new Bool4(Y, W, Y, X); } }
        public Bool4 YWYY { get { return new Bool4(Y, W, Y, Y); } }
        public Bool4 YWYZ { get { return new Bool4(Y, W, Y, Z); } }
        public Bool4 YWYW { get { return new Bool4(Y, W, Y, W); } }
        public Bool4 YWZX { get { return new Bool4(Y, W, Z, X); } set { Y = value.X; W = value.Y; Z = value.Z; X = value.W; } }
        public Bool4 YWZY { get { return new Bool4(Y, W, Z, Y); } }
        public Bool4 YWZZ { get { return new Bool4(Y, W, Z, Z); } }
        public Bool4 YWZW { get { return new Bool4(Y, W, Z, W); } }
        public Bool4 YWWX { get { return new Bool4(Y, W, W, X); } }
        public Bool4 YWWY { get { return new Bool4(Y, W, W, Y); } }
        public Bool4 YWWZ { get { return new Bool4(Y, W, W, Z); } }
        public Bool4 YWWW { get { return new Bool4(Y, W, W, W); } }
        public Bool4 ZXXX { get { return new Bool4(Z, X, X, X); } }
        public Bool4 ZXXY { get { return new Bool4(Z, X, X, Y); } }
        public Bool4 ZXXZ { get { return new Bool4(Z, X, X, Z); } }
        public Bool4 ZXXW { get { return new Bool4(Z, X, X, W); } }
        public Bool4 ZXYX { get { return new Bool4(Z, X, Y, X); } }
        public Bool4 ZXYY { get { return new Bool4(Z, X, Y, Y); } }
        public Bool4 ZXYZ { get { return new Bool4(Z, X, Y, Z); } }
        public Bool4 ZXYW { get { return new Bool4(Z, X, Y, W); } set { Z = value.X; X = value.Y; Y = value.Z; W = value.W; } }
        public Bool4 ZXZX { get { return new Bool4(Z, X, Z, X); } }
        public Bool4 ZXZY { get { return new Bool4(Z, X, Z, Y); } }
        public Bool4 ZXZZ { get { return new Bool4(Z, X, Z, Z); } }
        public Bool4 ZXZW { get { return new Bool4(Z, X, Z, W); } }
        public Bool4 ZXWX { get { return new Bool4(Z, X, W, X); } }
        public Bool4 ZXWY { get { return new Bool4(Z, X, W, Y); } set { Z = value.X; X = value.Y; W = value.Z; Y = value.W; } }
        public Bool4 ZXWZ { get { return new Bool4(Z, X, W, Z); } }
        public Bool4 ZXWW { get { return new Bool4(Z, X, W, W); } }
        public Bool4 ZYXX { get { return new Bool4(Z, Y, X, X); } }
        public Bool4 ZYXY { get { return new Bool4(Z, Y, X, Y); } }
        public Bool4 ZYXZ { get { return new Bool4(Z, Y, X, Z); } }
        public Bool4 ZYXW { get { return new Bool4(Z, Y, X, W); } set { Z = value.X; Y = value.Y; X = value.Z; W = value.W; } }
        public Bool4 ZYYX { get { return new Bool4(Z, Y, Y, X); } }
        public Bool4 ZYYY { get { return new Bool4(Z, Y, Y, Y); } }
        public Bool4 ZYYZ { get { return new Bool4(Z, Y, Y, Z); } }
        public Bool4 ZYYW { get { return new Bool4(Z, Y, Y, W); } }
        public Bool4 ZYZX { get { return new Bool4(Z, Y, Z, X); } }
        public Bool4 ZYZY { get { return new Bool4(Z, Y, Z, Y); } }
        public Bool4 ZYZZ { get { return new Bool4(Z, Y, Z, Z); } }
        public Bool4 ZYZW { get { return new Bool4(Z, Y, Z, W); } }
        public Bool4 ZYWX { get { return new Bool4(Z, Y, W, X); } set { Z = value.X; Y = value.Y; W = value.Z; X = value.W; } }
        public Bool4 ZYWY { get { return new Bool4(Z, Y, W, Y); } }
        public Bool4 ZYWZ { get { return new Bool4(Z, Y, W, Z); } }
        public Bool4 ZYWW { get { return new Bool4(Z, Y, W, W); } }
        public Bool4 ZZXX { get { return new Bool4(Z, Z, X, X); } }
        public Bool4 ZZXY { get { return new Bool4(Z, Z, X, Y); } }
        public Bool4 ZZXZ { get { return new Bool4(Z, Z, X, Z); } }
        public Bool4 ZZXW { get { return new Bool4(Z, Z, X, W); } }
        public Bool4 ZZYX { get { return new Bool4(Z, Z, Y, X); } }
        public Bool4 ZZYY { get { return new Bool4(Z, Z, Y, Y); } }
        public Bool4 ZZYZ { get { return new Bool4(Z, Z, Y, Z); } }
        public Bool4 ZZYW { get { return new Bool4(Z, Z, Y, W); } }
        public Bool4 ZZZX { get { return new Bool4(Z, Z, Z, X); } }
        public Bool4 ZZZY { get { return new Bool4(Z, Z, Z, Y); } }
        public Bool4 ZZZZ { get { return new Bool4(Z, Z, Z, Z); } }
        public Bool4 ZZZW { get { return new Bool4(Z, Z, Z, W); } }
        public Bool4 ZZWX { get { return new Bool4(Z, Z, W, X); } }
        public Bool4 ZZWY { get { return new Bool4(Z, Z, W, Y); } }
        public Bool4 ZZWZ { get { return new Bool4(Z, Z, W, Z); } }
        public Bool4 ZZWW { get { return new Bool4(Z, Z, W, W); } }
        public Bool4 ZWXX { get { return new Bool4(Z, W, X, X); } }
        public Bool4 ZWXY { get { return new Bool4(Z, W, X, Y); } set { Z = value.X; W = value.Y; X = value.Z; Y = value.W; } }
        public Bool4 ZWXZ { get { return new Bool4(Z, W, X, Z); } }
        public Bool4 ZWXW { get { return new Bool4(Z, W, X, W); } }
        public Bool4 ZWYX { get { return new Bool4(Z, W, Y, X); } set { Z = value.X; W = value.Y; Y = value.Z; X = value.W; } }
        public Bool4 ZWYY { get { return new Bool4(Z, W, Y, Y); } }
        public Bool4 ZWYZ { get { return new Bool4(Z, W, Y, Z); } }
        public Bool4 ZWYW { get { return new Bool4(Z, W, Y, W); } }
        public Bool4 ZWZX { get { return new Bool4(Z, W, Z, X); } }
        public Bool4 ZWZY { get { return new Bool4(Z, W, Z, Y); } }
        public Bool4 ZWZZ { get { return new Bool4(Z, W, Z, Z); } }
        public Bool4 ZWZW { get { return new Bool4(Z, W, Z, W); } }
        public Bool4 ZWWX { get { return new Bool4(Z, W, W, X); } }
        public Bool4 ZWWY { get { return new Bool4(Z, W, W, Y); } }
        public Bool4 ZWWZ { get { return new Bool4(Z, W, W, Z); } }
        public Bool4 ZWWW { get { return new Bool4(Z, W, W, W); } }
        public Bool4 WXXX { get { return new Bool4(W, X, X, X); } }
        public Bool4 WXXY { get { return new Bool4(W, X, X, Y); } }
        public Bool4 WXXZ { get { return new Bool4(W, X, X, Z); } }
        public Bool4 WXXW { get { return new Bool4(W, X, X, W); } }
        public Bool4 WXYX { get { return new Bool4(W, X, Y, X); } }
        public Bool4 WXYY { get { return new Bool4(W, X, Y, Y); } }
        public Bool4 WXYZ { get { return new Bool4(W, X, Y, Z); } set { W = value.X; X = value.Y; Y = value.Z; Z = value.W; } }
        public Bool4 WXYW { get { return new Bool4(W, X, Y, W); } }
        public Bool4 WXZX { get { return new Bool4(W, X, Z, X); } }
        public Bool4 WXZY { get { return new Bool4(W, X, Z, Y); } set { W = value.X; X = value.Y; Z = value.Z; Y = value.W; } }
        public Bool4 WXZZ { get { return new Bool4(W, X, Z, Z); } }
        public Bool4 WXZW { get { return new Bool4(W, X, Z, W); } }
        public Bool4 WXWX { get { return new Bool4(W, X, W, X); } }
        public Bool4 WXWY { get { return new Bool4(W, X, W, Y); } }
        public Bool4 WXWZ { get { return new Bool4(W, X, W, Z); } }
        public Bool4 WXWW { get { return new Bool4(W, X, W, W); } }
        public Bool4 WYXX { get { return new Bool4(W, Y, X, X); } }
        public Bool4 WYXY { get { return new Bool4(W, Y, X, Y); } }
        public Bool4 WYXZ { get { return new Bool4(W, Y, X, Z); } set { W = value.X; Y = value.Y; X = value.Z; Z = value.W; } }
        public Bool4 WYXW { get { return new Bool4(W, Y, X, W); } }
        public Bool4 WYYX { get { return new Bool4(W, Y, Y, X); } }
        public Bool4 WYYY { get { return new Bool4(W, Y, Y, Y); } }
        public Bool4 WYYZ { get { return new Bool4(W, Y, Y, Z); } }
        public Bool4 WYYW { get { return new Bool4(W, Y, Y, W); } }
        public Bool4 WYZX { get { return new Bool4(W, Y, Z, X); } set { W = value.X; Y = value.Y; Z = value.Z; X = value.W; } }
        public Bool4 WYZY { get { return new Bool4(W, Y, Z, Y); } }
        public Bool4 WYZZ { get { return new Bool4(W, Y, Z, Z); } }
        public Bool4 WYZW { get { return new Bool4(W, Y, Z, W); } }
        public Bool4 WYWX { get { return new Bool4(W, Y, W, X); } }
        public Bool4 WYWY { get { return new Bool4(W, Y, W, Y); } }
        public Bool4 WYWZ { get { return new Bool4(W, Y, W, Z); } }
        public Bool4 WYWW { get { return new Bool4(W, Y, W, W); } }
        public Bool4 WZXX { get { return new Bool4(W, Z, X, X); } }
        public Bool4 WZXY { get { return new Bool4(W, Z, X, Y); } set { W = value.X; Z = value.Y; X = value.Z; Y = value.W; } }
        public Bool4 WZXZ { get { return new Bool4(W, Z, X, Z); } }
        public Bool4 WZXW { get { return new Bool4(W, Z, X, W); } }
        public Bool4 WZYX { get { return new Bool4(W, Z, Y, X); } set { W = value.X; Z = value.Y; Y = value.Z; X = value.W; } }
        public Bool4 WZYY { get { return new Bool4(W, Z, Y, Y); } }
        public Bool4 WZYZ { get { return new Bool4(W, Z, Y, Z); } }
        public Bool4 WZYW { get { return new Bool4(W, Z, Y, W); } }
        public Bool4 WZZX { get { return new Bool4(W, Z, Z, X); } }
        public Bool4 WZZY { get { return new Bool4(W, Z, Z, Y); } }
        public Bool4 WZZZ { get { return new Bool4(W, Z, Z, Z); } }
        public Bool4 WZZW { get { return new Bool4(W, Z, Z, W); } }
        public Bool4 WZWX { get { return new Bool4(W, Z, W, X); } }
        public Bool4 WZWY { get { return new Bool4(W, Z, W, Y); } }
        public Bool4 WZWZ { get { return new Bool4(W, Z, W, Z); } }
        public Bool4 WZWW { get { return new Bool4(W, Z, W, W); } }
        public Bool4 WWXX { get { return new Bool4(W, W, X, X); } }
        public Bool4 WWXY { get { return new Bool4(W, W, X, Y); } }
        public Bool4 WWXZ { get { return new Bool4(W, W, X, Z); } }
        public Bool4 WWXW { get { return new Bool4(W, W, X, W); } }
        public Bool4 WWYX { get { return new Bool4(W, W, Y, X); } }
        public Bool4 WWYY { get { return new Bool4(W, W, Y, Y); } }
        public Bool4 WWYZ { get { return new Bool4(W, W, Y, Z); } }
        public Bool4 WWYW { get { return new Bool4(W, W, Y, W); } }
        public Bool4 WWZX { get { return new Bool4(W, W, Z, X); } }
        public Bool4 WWZY { get { return new Bool4(W, W, Z, Y); } }
        public Bool4 WWZZ { get { return new Bool4(W, W, Z, Z); } }
        public Bool4 WWZW { get { return new Bool4(W, W, Z, W); } }
        public Bool4 WWWX { get { return new Bool4(W, W, W, X); } }
        public Bool4 WWWY { get { return new Bool4(W, W, W, Y); } }
        public Bool4 WWWZ { get { return new Bool4(W, W, W, Z); } }
        public Bool4 WWWW { get { return new Bool4(W, W, W, W); } }
#endif
    }
}

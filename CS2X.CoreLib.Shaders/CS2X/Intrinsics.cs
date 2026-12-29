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
    public abstract partial class Shader
    {
#if CS2X_SHADER
        [Hlsl("abs"), Glsl("abs"), Msl("fabs")] public static extern float Abs(float x);
        [Hlsl("abs"), Glsl("abs"), Msl("fabs")] public static extern Float2 Abs(Float2 x);
        [Hlsl("abs"), Glsl("abs"), Msl("fabs")] public static extern Float3 Abs(Float3 x);
        [Hlsl("abs"), Glsl("abs"), Msl("fabs")] public static extern Float4 Abs(Float4 x);
        [Native("acos"), PixelShaderModel(2, 0)] public static extern float Acos(float x);
        [Native("acos"), PixelShaderModel(2, 0)] public static extern Float2 Acos(Float2 x);
        [Native("acos"), PixelShaderModel(2, 0)] public static extern Float3 Acos(Float3 x);
        [Native("acos"), PixelShaderModel(2, 0)] public static extern Float4 Acos(Float4 x);
        [Native("asin"), PixelShaderModel(2, 0)] public static extern float Asin(float x);
        [Native("asin"), PixelShaderModel(2, 0)] public static extern Float2 Asin(Float2 x);
        [Native("asin"), PixelShaderModel(2, 0)] public static extern Float3 Asin(Float3 x);
        [Native("asin"), PixelShaderModel(2, 0)] public static extern Float4 Asin(Float4 x);
        [Native("atan"), PixelShaderModel(2, 0)] public static extern float Atan(float x);
        [Native("atan"), PixelShaderModel(2, 0)] public static extern Float2 Atan(Float2 x);
        [Native("atan"), PixelShaderModel(2, 0)] public static extern Float3 Atan(Float3 x);
        [Native("atan"), PixelShaderModel(2, 0)] public static extern Float4 Atan(Float4 x);
        [Native("ceil"), PixelShaderModel(2, 0)] public static extern float Ceil(float x);
        [Native("ceil"), PixelShaderModel(2, 0)] public static extern Float2 Ceil(Float2 x);
        [Native("ceil"), PixelShaderModel(2, 0)] public static extern Float3 Ceil(Float3 x);
        [Native("ceil"), PixelShaderModel(2, 0)] public static extern Float4 Ceil(Float4 x);
        [Native("cos"), PixelShaderModel(2, 0)] public static extern float Cos(float x);
        [Native("cos"), PixelShaderModel(2, 0)] public static extern Float2 Cos(Float2 x);
        [Native("cos"), PixelShaderModel(2, 0)] public static extern Float3 Cos(Float3 x);
        [Native("cos"), PixelShaderModel(2, 0)] public static extern Float4 Cos(Float4 x);
        [Native("cosh"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern float Cosh(float x);
        [Native("cosh"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern Float2 Cosh(Float2 x);
        [Native("cosh"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern Float3 Cosh(Float3 x);
        [Native("cosh"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern Float4 Cosh(Float4 x);
        [Hlsl("ddx"), Glsl("dFdx"), Msl("dfdx"), PixelShaderModel(2, 0, "a"), GlslVersion(110, 300), GlslExtension("gles-derivatives")] public static extern float Ddx(float x);
        [Hlsl("ddx"), Glsl("dFdx"), Msl("dfdx"), PixelShaderModel(2, 0, "a"), GlslVersion(110, 300), GlslExtension("gles-derivatives")] public static extern Float2 Ddx(Float2 x);
        [Hlsl("ddx"), Glsl("dFdx"), Msl("dfdx"), PixelShaderModel(2, 0, "a"), GlslVersion(110, 300), GlslExtension("gles-derivatives")] public static extern Float3 Ddx(Float3 x);
        [Hlsl("ddx"), Glsl("dFdx"), Msl("dfdx"), PixelShaderModel(2, 0, "a"), GlslVersion(110, 300), GlslExtension("gles-derivatives")] public static extern Float4 Ddx(Float4 x);
        [Hlsl("ddy"), Glsl("dFdy"), Msl("dfdy"), PixelShaderModel(2, 0, "a"), GlslVersion(110, 300), GlslExtension("gles-derivatives")] public static extern float Ddy(float x);
        [Hlsl("ddy"), Glsl("dFdy"), Msl("dfdy"), PixelShaderModel(2, 0, "a"), GlslVersion(110, 300), GlslExtension("gles-derivatives")] public static extern Float2 Ddy(Float2 x);
        [Hlsl("ddy"), Glsl("dFdy"), Msl("dfdy"), PixelShaderModel(2, 0, "a"), GlslVersion(110, 300), GlslExtension("gles-derivatives")] public static extern Float3 Ddy(Float3 x);
        [Hlsl("ddy"), Glsl("dFdy"), Msl("dfdy"), PixelShaderModel(2, 0, "a"), GlslVersion(110, 300), GlslExtension("gles-derivatives")] public static extern Float4 Ddy(Float4 x);
        [Hlsl("degrees"), Glsl("degrees"), Msl("($1 * 57.29577951308232f)"), PixelShaderModel(2, 0)] public static extern float Degrees(float x);
        [Hlsl("degrees"), Glsl("degrees"), Msl("($1 * 57.29577951308232f)"), PixelShaderModel(2, 0)] public static extern Float2 Degrees(Float2 x);
        [Hlsl("degrees"), Glsl("degrees"), Msl("($1 * 57.29577951308232f)"), PixelShaderModel(2, 0)] public static extern Float3 Degrees(Float3 x);
        [Hlsl("degrees"), Glsl("degrees"), Msl("($1 * 57.29577951308232f)"), PixelShaderModel(2, 0)] public static extern Float4 Degrees(Float4 x);
        [Native("exp"), PixelShaderModel(2, 0)] public static extern float Exp(float x);
        [Native("exp"), PixelShaderModel(2, 0)] public static extern Float2 Exp(Float2 x);
        [Native("exp"), PixelShaderModel(2, 0)] public static extern Float3 Exp(Float3 x);
        [Native("exp"), PixelShaderModel(2, 0)] public static extern Float4 Exp(Float4 x);
        [Native("exp2"), PixelShaderModel(2, 0)] public static extern float Exp2(float x);
        [Native("exp2"), PixelShaderModel(2, 0)] public static extern Float2 Exp2(Float2 x);
        [Native("exp2"), PixelShaderModel(2, 0)] public static extern Float3 Exp2(Float3 x);
        [Native("exp2"), PixelShaderModel(2, 0)] public static extern Float4 Exp2(Float4 x);
        [Native("floor"), PixelShaderModel(2, 0)] public static extern float Floor(float x);
        [Native("floor"), PixelShaderModel(2, 0)] public static extern Float2 Floor(Float2 x);
        [Native("floor"), PixelShaderModel(2, 0)] public static extern Float3 Floor(Float3 x);
        [Native("floor"), PixelShaderModel(2, 0)] public static extern Float4 Floor(Float4 x);
        [Hlsl("frac"), Glsl("fract"), Msl("fract"), PixelShaderModel(2, 0)] public static extern float Frac(float x);
        [Hlsl("frac"), Glsl("fract"), Msl("fract"), PixelShaderModel(2, 0)] public static extern Float2 Frac(Float2 x);
        [Hlsl("frac"), Glsl("fract"), Msl("fract"), PixelShaderModel(2, 0)] public static extern Float3 Frac(Float3 x);
        [Hlsl("frac"), Glsl("fract"), Msl("fract"), PixelShaderModel(2, 0)] public static extern Float4 Frac(Float4 x);
        [Native("fwidth"), PixelShaderModel(2, 0, "a"), GlslVersion(110, 300), GlslExtension("gles-derivatives")] public static extern float Fwidth(float x);
        [Native("fwidth"), PixelShaderModel(2, 0, "a"), GlslVersion(110, 300), GlslExtension("gles-derivatives")] public static extern Float2 Fwidth(Float2 x);
        [Native("fwidth"), PixelShaderModel(2, 0, "a"), GlslVersion(110, 300), GlslExtension("gles-derivatives")] public static extern Float3 Fwidth(Float3 x);
        [Native("fwidth"), PixelShaderModel(2, 0, "a"), GlslVersion(110, 300), GlslExtension("gles-derivatives")] public static extern Float4 Fwidth(Float4 x);
        [Native("log"), PixelShaderModel(2, 0)] public static extern float Log(float x);
        [Native("log"), PixelShaderModel(2, 0)] public static extern Float2 Log(Float2 x);
        [Native("log"), PixelShaderModel(2, 0)] public static extern Float3 Log(Float3 x);
        [Native("log"), PixelShaderModel(2, 0)] public static extern Float4 Log(Float4 x);
        [Hlsl("log10"), Glsl("(log($1) * 0.4342944819032518)"), Msl("log10"), PixelShaderModel(2, 0)] public static extern float Log10(float x);
        [Hlsl("log10"), Glsl("(log($1) * 0.4342944819032518)"), Msl("log10"), PixelShaderModel(2, 0)] public static extern Float2 Log10(Float2 x);
        [Hlsl("log10"), Glsl("(log($1) * 0.4342944819032518)"), Msl("log10"), PixelShaderModel(2, 0)] public static extern Float3 Log10(Float3 x);
        [Hlsl("log10"), Glsl("(log($1) * 0.4342944819032518)"), Msl("log10"), PixelShaderModel(2, 0)] public static extern Float4 Log10(Float4 x);
        [Native("log2"), PixelShaderModel(2, 0)] public static extern float Log2(float x);
        [Native("log2"), PixelShaderModel(2, 0)] public static extern Float2 Log2(Float2 x);
        [Native("log2"), PixelShaderModel(2, 0)] public static extern Float3 Log2(Float3 x);
        [Native("log2"), PixelShaderModel(2, 0)] public static extern Float4 Log2(Float4 x);
        [Native("normalize"), PixelShaderModel(2, 0)] public static extern Float2 Normalize(Float2 x);
        [Native("normalize"), PixelShaderModel(2, 0)] public static extern Float3 Normalize(Float3 x);
        [Native("normalize"), PixelShaderModel(2, 0)] public static extern Float4 Normalize(Float4 x);
        [Hlsl("radians"), Glsl("radians"), Msl("($1 * 0.017453292519943295f)"), PixelShaderModel(2, 0)] public static extern float Radians(float x);
        [Hlsl("radians"), Glsl("radians"), Msl("($1 * 0.017453292519943295f)"), PixelShaderModel(2, 0)] public static extern Float2 Radians(Float2 x);
        [Hlsl("radians"), Glsl("radians"), Msl("($1 * 0.017453292519943295f)"), PixelShaderModel(2, 0)] public static extern Float3 Radians(Float3 x);
        [Hlsl("radians"), Glsl("radians"), Msl("($1 * 0.017453292519943295f)"), PixelShaderModel(2, 0)] public static extern Float4 Radians(Float4 x);
        [Hlsl("round"), Glsl("round"), Msl("rint"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern float Round(float x);
        [Hlsl("round"), Glsl("round"), Msl("rint"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern Float2 Round(Float2 x);
        [Hlsl("round"), Glsl("round"), Msl("rint"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern Float3 Round(Float3 x);
        [Hlsl("round"), Glsl("round"), Msl("rint"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern Float4 Round(Float4 x);
        [Hlsl("rsqrt"), Glsl("inversesqrt"), Msl("rsqrt"), PixelShaderModel(2, 0)] public static extern float Rsqrt(float x);
        [Hlsl("rsqrt"), Glsl("inversesqrt"), Msl("rsqrt"), PixelShaderModel(2, 0)] public static extern Float2 Rsqrt(Float2 x);
        [Hlsl("rsqrt"), Glsl("inversesqrt"), Msl("rsqrt"), PixelShaderModel(2, 0)] public static extern Float3 Rsqrt(Float3 x);
        [Hlsl("rsqrt"), Glsl("inversesqrt"), Msl("rsqrt"), PixelShaderModel(2, 0)] public static extern Float4 Rsqrt(Float4 x);
        [Hlsl("saturate"), Glsl("clamp($1, 0.0, 1.0)"), Msl("saturate")] public static extern float Saturate(float x);
        [Hlsl("saturate"), Glsl("clamp($1, 0.0, 1.0)"), Msl("saturate")] public static extern Float2 Saturate(Float2 x);
        [Hlsl("saturate"), Glsl("clamp($1, 0.0, 1.0)"), Msl("saturate")] public static extern Float3 Saturate(Float3 x);
        [Hlsl("saturate"), Glsl("clamp($1, 0.0, 1.0)"), Msl("saturate")] public static extern Float4 Saturate(Float4 x);
        [Native("sign"), PixelShaderModel(1, 4)] public static extern float Sign(float x);
        [Native("sign"), PixelShaderModel(1, 4)] public static extern Float2 Sign(Float2 x);
        [Native("sign"), PixelShaderModel(1, 4)] public static extern Float3 Sign(Float3 x);
        [Native("sign"), PixelShaderModel(1, 4)] public static extern Float4 Sign(Float4 x);
        [Native("sin"), PixelShaderModel(2, 0)] public static extern float Sin(float x);
        [Native("sin"), PixelShaderModel(2, 0)] public static extern Float2 Sin(Float2 x);
        [Native("sin"), PixelShaderModel(2, 0)] public static extern Float3 Sin(Float3 x);
        [Native("sin"), PixelShaderModel(2, 0)] public static extern Float4 Sin(Float4 x);
        [Native("sinh"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern float Sinh(float x);
        [Native("sinh"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern Float2 Sinh(Float2 x);
        [Native("sinh"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern Float3 Sinh(Float3 x);
        [Native("sinh"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern Float4 Sinh(Float4 x);
        [Native("sqrt"), PixelShaderModel(2, 0)] public static extern float Sqrt(float x);
        [Native("sqrt"), PixelShaderModel(2, 0)] public static extern Float2 Sqrt(Float2 x);
        [Native("sqrt"), PixelShaderModel(2, 0)] public static extern Float3 Sqrt(Float3 x);
        [Native("sqrt"), PixelShaderModel(2, 0)] public static extern Float4 Sqrt(Float4 x);
        [Native("tan"), PixelShaderModel(2, 0)] public static extern float Tan(float x);
        [Native("tan"), PixelShaderModel(2, 0)] public static extern Float2 Tan(Float2 x);
        [Native("tan"), PixelShaderModel(2, 0)] public static extern Float3 Tan(Float3 x);
        [Native("tan"), PixelShaderModel(2, 0)] public static extern Float4 Tan(Float4 x);
        [Native("tanh"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern float Tanh(float x);
        [Native("tanh"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern Float2 Tanh(Float2 x);
        [Native("tanh"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern Float3 Tanh(Float3 x);
        [Native("tanh"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern Float4 Tanh(Float4 x);
        [Native("trunc"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern float Trunc(float x);
        [Native("trunc"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern Float2 Trunc(Float2 x);
        [Native("trunc"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern Float3 Trunc(Float3 x);
        [Native("trunc"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern Float4 Trunc(Float4 x);
        [Hlsl("rcp"), Glsl("(1.0 / $1)"), Msl("(1.0f / $1)"), ShaderModel(5, 0)] public static extern float Rcp(float x);
        [Hlsl("rcp"), Glsl("(1.0 / $1)"), Msl("(1.0f / $1)"), ShaderModel(5, 0)] public static extern Float2 Rcp(Float2 x);
        [Hlsl("rcp"), Glsl("(1.0 / $1)"), Msl("(1.0f / $1)"), ShaderModel(5, 0)] public static extern Float3 Rcp(Float3 x);
        [Hlsl("rcp"), Glsl("(1.0 / $1)"), Msl("(1.0f / $1)"), ShaderModel(5, 0)] public static extern Float4 Rcp(Float4 x);
        [Native("abs"), GlslVersion(130, 300)] public static extern int Abs(int x);
        [Native("abs"), GlslVersion(130, 300)] public static extern Int2 Abs(Int2 x);
        [Native("abs"), GlslVersion(130, 300)] public static extern Int3 Abs(Int3 x);
        [Native("abs"), GlslVersion(130, 300)] public static extern Int4 Abs(Int4 x);
        [Hlsl("sign"), Glsl("sign"), Msl("clamp($1, -1, 1)"), PixelShaderModel(1, 4), GlslVersion(130, 300)] public static extern int Sign(int x);
        [Hlsl("sign"), Glsl("sign"), Msl("clamp($1, int2(-1), int2(1))"), PixelShaderModel(1, 4), GlslVersion(130, 300)] public static extern Int2 Sign(Int2 x);
        [Hlsl("sign"), Glsl("sign"), Msl("clamp($1, int3(-1), int3(1))"), PixelShaderModel(1, 4), GlslVersion(130, 300)] public static extern Int3 Sign(Int3 x);
        [Hlsl("sign"), Glsl("sign"), Msl("clamp($1, int4(-1), int4(1))"), PixelShaderModel(1, 4), GlslVersion(130, 300)] public static extern Int4 Sign(Int4 x);
        [Hlsl("atan2"), Glsl("atan($1, $2)"), Msl("atan2"), PixelShaderModel(2, 0)] public static extern float Atan2(float y, float x);
        [Hlsl("atan2"), Glsl("atan($1, $2)"), Msl("atan2"), PixelShaderModel(2, 0)] public static extern Float2 Atan2(Float2 y, Float2 x);
        [Hlsl("atan2"), Glsl("atan($1, $2)"), Msl("atan2"), PixelShaderModel(2, 0)] public static extern Float3 Atan2(Float3 y, Float3 x);
        [Hlsl("atan2"), Glsl("atan($1, $2)"), Msl("atan2"), PixelShaderModel(2, 0)] public static extern Float4 Atan2(Float4 y, Float4 x);
        [Hlsl("fmod"), Glsl("($1 - $2 * trunc($1 / $2))"), Msl("fmod"), PixelShaderModel(2, 0), GlslBefore(130, 300, "($1 - $2 * (sign($1 / $2) * floor(abs($1 / $2))))")] public static extern float Fmod(float x, float y);
        [Hlsl("fmod"), Glsl("($1 - $2 * trunc($1 / $2))"), Msl("fmod"), PixelShaderModel(2, 0), GlslBefore(130, 300, "($1 - $2 * (sign($1 / $2) * floor(abs($1 / $2))))")] public static extern Float2 Fmod(Float2 x, Float2 y);
        [Hlsl("fmod"), Glsl("($1 - $2 * trunc($1 / $2))"), Msl("fmod"), PixelShaderModel(2, 0), GlslBefore(130, 300, "($1 - $2 * (sign($1 / $2) * floor(abs($1 / $2))))")] public static extern Float3 Fmod(Float3 x, Float3 y);
        [Hlsl("fmod"), Glsl("($1 - $2 * trunc($1 / $2))"), Msl("fmod"), PixelShaderModel(2, 0), GlslBefore(130, 300, "($1 - $2 * (sign($1 / $2) * floor(abs($1 / $2))))")] public static extern Float4 Fmod(Float4 x, Float4 y);
        [Hlsl("ldexp"), Glsl("($1 * exp2($2))"), Msl("($1 * exp2($2))"), PixelShaderModel(2, 0)] public static extern float Ldexp(float x, float exponent);
        [Hlsl("ldexp"), Glsl("($1 * exp2($2))"), Msl("($1 * exp2($2))"), PixelShaderModel(2, 0)] public static extern Float2 Ldexp(Float2 x, Float2 exponent);
        [Hlsl("ldexp"), Glsl("($1 * exp2($2))"), Msl("($1 * exp2($2))"), PixelShaderModel(2, 0)] public static extern Float3 Ldexp(Float3 x, Float3 exponent);
        [Hlsl("ldexp"), Glsl("($1 * exp2($2))"), Msl("($1 * exp2($2))"), PixelShaderModel(2, 0)] public static extern Float4 Ldexp(Float4 x, Float4 exponent);
        [Native("max"), PixelShaderModel(1, 4)] public static extern float Max(float x, float y);
        [Native("max"), PixelShaderModel(1, 4)] public static extern Float2 Max(Float2 x, Float2 y);
        [Native("max"), PixelShaderModel(1, 4)] public static extern Float3 Max(Float3 x, Float3 y);
        [Native("max"), PixelShaderModel(1, 4)] public static extern Float4 Max(Float4 x, Float4 y);
        [Native("min"), PixelShaderModel(1, 4)] public static extern float Min(float x, float y);
        [Native("min"), PixelShaderModel(1, 4)] public static extern Float2 Min(Float2 x, Float2 y);
        [Native("min"), PixelShaderModel(1, 4)] public static extern Float3 Min(Float3 x, Float3 y);
        [Native("min"), PixelShaderModel(1, 4)] public static extern Float4 Min(Float4 x, Float4 y);
        [Native("pow"), PixelShaderModel(2, 0)] public static extern float Pow(float x, float y);
        [Native("pow"), PixelShaderModel(2, 0)] public static extern Float2 Pow(Float2 x, Float2 y);
        [Native("pow"), PixelShaderModel(2, 0)] public static extern Float3 Pow(Float3 x, Float3 y);
        [Native("pow"), PixelShaderModel(2, 0)] public static extern Float4 Pow(Float4 x, Float4 y);
        [Native("step"), PixelShaderModel(1, 4)] public static extern float Step(float y, float x);
        [Native("step"), PixelShaderModel(1, 4)] public static extern Float2 Step(Float2 y, Float2 x);
        [Native("step"), PixelShaderModel(1, 4)] public static extern Float3 Step(Float3 y, Float3 x);
        [Native("step"), PixelShaderModel(1, 4)] public static extern Float4 Step(Float4 y, Float4 x);
        [Hlsl("fmod"), Glsl("($1 - $2 * trunc($1 / $2))"), Msl("fmod($1, float2($2))"), PixelShaderModel(2, 0), GlslBefore(130, 300, "($1 - $2 * (sign($1 / $2) * floor(abs($1 / $2))))")] public static extern Float2 Fmod(Float2 x, float y);
        [Hlsl("max"), Glsl("max"), Msl("max($1, float2($2))"), PixelShaderModel(1, 4)] public static extern Float2 Max(Float2 x, float y);
        [Hlsl("min"), Glsl("min"), Msl("min($1, float2($2))"), PixelShaderModel(1, 4)] public static extern Float2 Min(Float2 x, float y);
        [Hlsl("pow"), Glsl("pow($1, vec2($2))"), Msl("pow($1, float2($2))"), PixelShaderModel(2, 0)] public static extern Float2 Pow(Float2 x, float y);
        [Hlsl("step"), Glsl("step"), Msl("step(float2($1), $2)"), PixelShaderModel(1, 4)] public static extern Float2 Step(float y, Float2 x);
        [Hlsl("fmod"), Glsl("($1 - $2 * trunc($1 / $2))"), Msl("fmod($1, float3($2))"), PixelShaderModel(2, 0), GlslBefore(130, 300, "($1 - $2 * (sign($1 / $2) * floor(abs($1 / $2))))")] public static extern Float3 Fmod(Float3 x, float y);
        [Hlsl("max"), Glsl("max"), Msl("max($1, float3($2))"), PixelShaderModel(1, 4)] public static extern Float3 Max(Float3 x, float y);
        [Hlsl("min"), Glsl("min"), Msl("min($1, float3($2))"), PixelShaderModel(1, 4)] public static extern Float3 Min(Float3 x, float y);
        [Hlsl("pow"), Glsl("pow($1, vec3($2))"), Msl("pow($1, float3($2))"), PixelShaderModel(2, 0)] public static extern Float3 Pow(Float3 x, float y);
        [Hlsl("step"), Glsl("step"), Msl("step(float3($1), $2)"), PixelShaderModel(1, 4)] public static extern Float3 Step(float y, Float3 x);
        [Hlsl("fmod"), Glsl("($1 - $2 * trunc($1 / $2))"), Msl("fmod($1, float4($2))"), PixelShaderModel(2, 0), GlslBefore(130, 300, "($1 - $2 * (sign($1 / $2) * floor(abs($1 / $2))))")] public static extern Float4 Fmod(Float4 x, float y);
        [Hlsl("max"), Glsl("max"), Msl("max($1, float4($2))"), PixelShaderModel(1, 4)] public static extern Float4 Max(Float4 x, float y);
        [Hlsl("min"), Glsl("min"), Msl("min($1, float4($2))"), PixelShaderModel(1, 4)] public static extern Float4 Min(Float4 x, float y);
        [Hlsl("pow"), Glsl("pow($1, vec4($2))"), Msl("pow($1, float4($2))"), PixelShaderModel(2, 0)] public static extern Float4 Pow(Float4 x, float y);
        [Hlsl("step"), Glsl("step"), Msl("step(float4($1), $2)"), PixelShaderModel(1, 4)] public static extern Float4 Step(float y, Float4 x);
        [Native("max"), PixelShaderModel(1, 4), GlslVersion(130, 300)] public static extern int Max(int x, int y);
        [Native("min"), PixelShaderModel(1, 4), GlslVersion(130, 300)] public static extern int Min(int x, int y);
        [Native("max"), PixelShaderModel(1, 4), GlslVersion(130, 300)] public static extern Int2 Max(Int2 x, Int2 y);
        [Native("min"), PixelShaderModel(1, 4), GlslVersion(130, 300)] public static extern Int2 Min(Int2 x, Int2 y);
        [Native("max"), PixelShaderModel(1, 4), GlslVersion(130, 300)] public static extern Int3 Max(Int3 x, Int3 y);
        [Native("min"), PixelShaderModel(1, 4), GlslVersion(130, 300)] public static extern Int3 Min(Int3 x, Int3 y);
        [Native("max"), PixelShaderModel(1, 4), GlslVersion(130, 300)] public static extern Int4 Max(Int4 x, Int4 y);
        [Native("min"), PixelShaderModel(1, 4), GlslVersion(130, 300)] public static extern Int4 Min(Int4 x, Int4 y);
        [Native("max"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern uint Max(uint x, uint y);
        [Native("min"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern uint Min(uint x, uint y);
        [Native("max"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern UInt2 Max(UInt2 x, UInt2 y);
        [Native("min"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern UInt2 Min(UInt2 x, UInt2 y);
        [Native("max"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern UInt3 Max(UInt3 x, UInt3 y);
        [Native("min"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern UInt3 Min(UInt3 x, UInt3 y);
        [Native("max"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern UInt4 Max(UInt4 x, UInt4 y);
        [Native("min"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern UInt4 Min(UInt4 x, UInt4 y);
        [Native("reflect")] public static extern Float2 Reflect(Float2 incident, Float2 normal);
        [Native("reflect")] public static extern Float3 Reflect(Float3 incident, Float3 normal);
        [Native("reflect")] public static extern Float4 Reflect(Float4 incident, Float4 normal);
        [Native("refract"), PixelShaderModel(2, 0)] public static extern Float2 Refract(Float2 incident, Float2 normal, float index);
        [Native("refract"), PixelShaderModel(2, 0)] public static extern Float3 Refract(Float3 incident, Float3 normal, float index);
        [Native("refract"), PixelShaderModel(2, 0)] public static extern Float4 Refract(Float4 incident, Float4 normal, float index);
        [Native("cross")] public static extern Float3 Cross(Float3 x, Float3 y);
        [Native("clamp"), PixelShaderModel(1, 4)] public static extern float Clamp(float x, float min, float max);
        [Native("clamp"), PixelShaderModel(1, 4)] public static extern Float2 Clamp(Float2 x, Float2 min, Float2 max);
        [Native("clamp"), PixelShaderModel(1, 4)] public static extern Float3 Clamp(Float3 x, Float3 min, Float3 max);
        [Native("clamp"), PixelShaderModel(1, 4)] public static extern Float4 Clamp(Float4 x, Float4 min, Float4 max);
        [Hlsl("clamp"), Glsl("clamp"), Msl("clamp($1, float2($2), float2($3))"), PixelShaderModel(1, 4)] public static extern Float2 Clamp(Float2 x, float min, float max);
        [Hlsl("clamp"), Glsl("clamp"), Msl("clamp($1, float3($2), float3($3))"), PixelShaderModel(1, 4)] public static extern Float3 Clamp(Float3 x, float min, float max);
        [Hlsl("clamp"), Glsl("clamp"), Msl("clamp($1, float4($2), float4($3))"), PixelShaderModel(1, 4)] public static extern Float4 Clamp(Float4 x, float min, float max);
        [Native("clamp"), PixelShaderModel(1, 4), GlslVersion(130, 300)] public static extern int Clamp(int x, int min, int max);
        [Native("clamp"), PixelShaderModel(1, 4), GlslVersion(130, 300)] public static extern Int2 Clamp(Int2 x, Int2 min, Int2 max);
        [Native("clamp"), PixelShaderModel(1, 4), GlslVersion(130, 300)] public static extern Int3 Clamp(Int3 x, Int3 min, Int3 max);
        [Native("clamp"), PixelShaderModel(1, 4), GlslVersion(130, 300)] public static extern Int4 Clamp(Int4 x, Int4 min, Int4 max);
        [Native("clamp"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern uint Clamp(uint x, uint min, uint max);
        [Native("clamp"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern UInt2 Clamp(UInt2 x, UInt2 min, UInt2 max);
        [Native("clamp"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern UInt3 Clamp(UInt3 x, UInt3 min, UInt3 max);
        [Native("clamp"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern UInt4 Clamp(UInt4 x, UInt4 min, UInt4 max);
        [Hlsl("lerp"), Glsl("mix"), Msl("mix")] public static extern float Lerp(float x, float y, float s);
        [Hlsl("lerp"), Glsl("mix"), Msl("mix")] public static extern Float2 Lerp(Float2 x, Float2 y, Float2 s);
        [Hlsl("lerp"), Glsl("mix"), Msl("mix")] public static extern Float3 Lerp(Float3 x, Float3 y, Float3 s);
        [Hlsl("lerp"), Glsl("mix"), Msl("mix")] public static extern Float4 Lerp(Float4 x, Float4 y, Float4 s);
        [Hlsl("lerp"), Glsl("mix"), Msl("mix($1, $2, float2($3))")] public static extern Float2 Lerp(Float2 x, Float2 y, float s);
        [Hlsl("lerp"), Glsl("mix"), Msl("mix($1, $2, float3($3))")] public static extern Float3 Lerp(Float3 x, Float3 y, float s);
        [Hlsl("lerp"), Glsl("mix"), Msl("mix($1, $2, float4($3))")] public static extern Float4 Lerp(Float4 x, Float4 y, float s);
        [Native("smoothstep")] public static extern float SmoothStep(float min, float max, float x);
        [Native("smoothstep")] public static extern Float2 SmoothStep(Float2 min, Float2 max, Float2 x);
        [Native("smoothstep")] public static extern Float3 SmoothStep(Float3 min, Float3 max, Float3 x);
        [Native("smoothstep")] public static extern Float4 SmoothStep(Float4 min, Float4 max, Float4 x);
        [Hlsl("smoothstep"), Glsl("smoothstep"), Msl("smoothstep(float2($1), float2($2), $3)")] public static extern Float2 SmoothStep(float min, float max, Float2 x);
        [Hlsl("smoothstep"), Glsl("smoothstep"), Msl("smoothstep(float3($1), float3($2), $3)")] public static extern Float3 SmoothStep(float min, float max, Float3 x);
        [Hlsl("smoothstep"), Glsl("smoothstep"), Msl("smoothstep(float4($1), float4($2), $3)")] public static extern Float4 SmoothStep(float min, float max, Float4 x);
        [Hlsl("mad"), Glsl("($1 * $2 + $3)"), Msl("($1 * $2 + $3)"), ShaderModel(5, 0)] public static extern float Mad(float m, float a, float b);
        [Hlsl("mad"), Glsl("($1 * $2 + $3)"), Msl("($1 * $2 + $3)"), ShaderModel(5, 0)] public static extern Float2 Mad(Float2 m, Float2 a, Float2 b);
        [Hlsl("mad"), Glsl("($1 * $2 + $3)"), Msl("($1 * $2 + $3)"), ShaderModel(5, 0)] public static extern Float3 Mad(Float3 m, Float3 a, Float3 b);
        [Hlsl("mad"), Glsl("($1 * $2 + $3)"), Msl("($1 * $2 + $3)"), ShaderModel(5, 0)] public static extern Float4 Mad(Float4 m, Float4 a, Float4 b);
        [Native("faceforward")] public static extern Float2 FaceForward(Float2 normal, Float2 incident, Float2 geometryNormal);
        [Native("faceforward")] public static extern Float3 FaceForward(Float3 normal, Float3 incident, Float3 geometryNormal);
        [Native("faceforward")] public static extern Float4 FaceForward(Float4 normal, Float4 incident, Float4 geometryNormal);
        [Hlsl("lit"), Glsl("vec4(1.0, max(0.0, $1), ($1 < 0.0 || $2 < 0.0) ? 0.0 : pow($2, $3), 1.0)"), Msl("float4(1.0f, max(0.0f, $1), (($1 < 0.0f) || ($2 < 0.0f)) ? 0.0f : pow($2, $3), 1.0f)"), PixelShaderModel(2, 0)] public static extern Float4 Lit(float nDotL, float nDotH, float m);
        [Hlsl("length"), Glsl("length"), Msl("fabs"), PixelShaderModel(2, 0)] public static extern float Length(float x);
        [Native("length"), PixelShaderModel(2, 0)] public static extern float Length(Float2 x);
        [Native("length"), PixelShaderModel(2, 0)] public static extern float Length(Float3 x);
        [Native("length"), PixelShaderModel(2, 0)] public static extern float Length(Float4 x);
        [Hlsl("distance"), Glsl("distance"), Msl("fabs($1 - $2)"), PixelShaderModel(2, 0)] public static extern float Distance(float x, float y);
        [Native("distance"), PixelShaderModel(2, 0)] public static extern float Distance(Float2 x, Float2 y);
        [Native("distance"), PixelShaderModel(2, 0)] public static extern float Distance(Float3 x, Float3 y);
        [Native("distance"), PixelShaderModel(2, 0)] public static extern float Distance(Float4 x, Float4 y);
        [Hlsl("dot"), Glsl("dot"), Msl("($1 * $2)")] public static extern float Dot(float x, float y);
        [Native("dot")] public static extern float Dot(Float2 x, Float2 y);
        [Native("dot")] public static extern float Dot(Float3 x, Float3 y);
        [Native("dot")] public static extern float Dot(Float4 x, Float4 y);
        [Hlsl("dot"), Glsl("($1.x * $2.x + $1.y * $2.y)"), Msl("($1.x * $2.x + $1.y * $2.y)")] public static extern int Dot(Int2 x, Int2 y);
        [Hlsl("dot"), Glsl("($1.x * $2.x + $1.y * $2.y + $1.z * $2.z)"), Msl("($1.x * $2.x + $1.y * $2.y + $1.z * $2.z)")] public static extern int Dot(Int3 x, Int3 y);
        [Hlsl("dot"), Glsl("($1.x * $2.x + $1.y * $2.y + $1.z * $2.z + $1.w * $2.w)"), Msl("($1.x * $2.x + $1.y * $2.y + $1.z * $2.z + $1.w * $2.w)")] public static extern int Dot(Int4 x, Int4 y);
        [Hlsl("all"), Glsl("($1 != 0.0)"), Msl("($1 != 0.0f)")] public static extern bool All(float x);
        [Hlsl("any"), Glsl("($1 != 0.0)"), Msl("($1 != 0.0f)")] public static extern bool Any(float x);
        [Hlsl("all"), Glsl("all(notEqual($1, vec2(0.0)))"), Msl("all($1 != float2(0.0f))")] public static extern bool All(Float2 x);
        [Hlsl("any"), Glsl("any(notEqual($1, vec2(0.0)))"), Msl("any($1 != float2(0.0f))")] public static extern bool Any(Float2 x);
        [Hlsl("all"), Glsl("all(notEqual($1, vec3(0.0)))"), Msl("all($1 != float3(0.0f))")] public static extern bool All(Float3 x);
        [Hlsl("any"), Glsl("any(notEqual($1, vec3(0.0)))"), Msl("any($1 != float3(0.0f))")] public static extern bool Any(Float3 x);
        [Hlsl("all"), Glsl("all(notEqual($1, vec4(0.0)))"), Msl("all($1 != float4(0.0f))")] public static extern bool All(Float4 x);
        [Hlsl("any"), Glsl("any(notEqual($1, vec4(0.0)))"), Msl("any($1 != float4(0.0f))")] public static extern bool Any(Float4 x);
        [Hlsl("all"), Glsl("($1 != 0)"), Msl("($1 != 0)")] public static extern bool All(int x);
        [Hlsl("any"), Glsl("($1 != 0)"), Msl("($1 != 0)")] public static extern bool Any(int x);
        [Hlsl("all"), Glsl("all(notEqual($1, ivec2(0)))"), Msl("all($1 != int2(0))")] public static extern bool All(Int2 x);
        [Hlsl("any"), Glsl("any(notEqual($1, ivec2(0)))"), Msl("any($1 != int2(0))")] public static extern bool Any(Int2 x);
        [Hlsl("all"), Glsl("all(notEqual($1, ivec3(0)))"), Msl("all($1 != int3(0))")] public static extern bool All(Int3 x);
        [Hlsl("any"), Glsl("any(notEqual($1, ivec3(0)))"), Msl("any($1 != int3(0))")] public static extern bool Any(Int3 x);
        [Hlsl("all"), Glsl("all(notEqual($1, ivec4(0)))"), Msl("all($1 != int4(0))")] public static extern bool All(Int4 x);
        [Hlsl("any"), Glsl("any(notEqual($1, ivec4(0)))"), Msl("any($1 != int4(0))")] public static extern bool Any(Int4 x);
        [Hlsl("all"), Glsl("$1"), Msl("$1")] public static extern bool All(bool x);
        [Hlsl("any"), Glsl("$1"), Msl("$1")] public static extern bool Any(bool x);
        [Native("all")] public static extern bool All(Bool2 x);
        [Native("any")] public static extern bool Any(Bool2 x);
        [Native("all")] public static extern bool All(Bool3 x);
        [Native("any")] public static extern bool Any(Bool3 x);
        [Native("all")] public static extern bool All(Bool4 x);
        [Native("any")] public static extern bool Any(Bool4 x);
        [Native("isnan"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern bool IsNan(float x);
        [Native("isinf"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern bool IsInf(float x);
        [Native("isnan"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern Bool2 IsNan(Float2 x);
        [Native("isinf"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern Bool2 IsInf(Float2 x);
        [Native("isnan"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern Bool3 IsNan(Float3 x);
        [Native("isinf"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern Bool3 IsInf(Float3 x);
        [Native("isnan"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern Bool4 IsNan(Float4 x);
        [Native("isinf"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern Bool4 IsInf(Float4 x);
        [Hlsl("clip"), Glsl("if ($1 < 0.0) discard"), Msl("if ($1 < 0.0f) discard_fragment()")] public static extern void Clip(float x);
        [Hlsl("clip"), Glsl("if (any(lessThan($1, vec2(0.0)))) discard"), Msl("if (any($1 < float2(0.0f))) discard_fragment()")] public static extern void Clip(Float2 x);
        [Hlsl("clip"), Glsl("if (any(lessThan($1, vec3(0.0)))) discard"), Msl("if (any($1 < float3(0.0f))) discard_fragment()")] public static extern void Clip(Float3 x);
        [Hlsl("clip"), Glsl("if (any(lessThan($1, vec4(0.0)))) discard"), Msl("if (any($1 < float4(0.0f))) discard_fragment()")] public static extern void Clip(Float4 x);
        [Hlsl("sincos"), Glsl("$2 = sin($1); $3 = cos($1);"), Msl("$2 = sin($1); $3 = cos($1);"), PixelShaderModel(2, 0)] public static extern void SinCos(float x, out float s, out float c);
        [Hlsl("sincos"), Glsl("$2 = sin($1); $3 = cos($1);"), Msl("$2 = sin($1); $3 = cos($1);"), PixelShaderModel(2, 0)] public static extern void SinCos(Float2 x, out Float2 s, out Float2 c);
        [Hlsl("sincos"), Glsl("$2 = sin($1); $3 = cos($1);"), Msl("$2 = sin($1); $3 = cos($1);"), PixelShaderModel(2, 0)] public static extern void SinCos(Float3 x, out Float3 s, out Float3 c);
        [Hlsl("sincos"), Glsl("$2 = sin($1); $3 = cos($1);"), Msl("$2 = sin($1); $3 = cos($1);"), PixelShaderModel(2, 0)] public static extern void SinCos(Float4 x, out Float4 s, out Float4 c);
        [Native("modf"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern float Modf(float x, out float integer);
        [Native("modf"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern Float2 Modf(Float2 x, out Float2 integer);
        [Native("modf"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern Float3 Modf(Float3 x, out Float3 integer);
        [Native("modf"), PixelShaderModel(2, 0), GlslVersion(130, 300)] public static extern Float4 Modf(Float4 x, out Float4 integer);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float2 Mul(Float2 x, Float2x2 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float2 Mul(Float2x2 x, Float2 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float2x2 Mul(Float2x2 x, Float2x2 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float2x3 Mul(Float2x2 x, Float2x3 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float2x4 Mul(Float2x2 x, Float2x4 y);
        [Native("transpose"), GlslVersion(120, 300)] public static extern Float2x2 Transpose(Float2x2 x);
        [Native("determinant"), PixelShaderModel(2, 0), GlslVersion(150, 300)] public static extern float Determinant(Float2x2 x);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float3 Mul(Float2 x, Float2x3 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float2 Mul(Float2x3 x, Float3 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float2x2 Mul(Float2x3 x, Float3x2 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float2x3 Mul(Float2x3 x, Float3x3 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float2x4 Mul(Float2x3 x, Float3x4 y);
        [Native("transpose"), GlslVersion(120, 300)] public static extern Float3x2 Transpose(Float2x3 x);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float4 Mul(Float2 x, Float2x4 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float2 Mul(Float2x4 x, Float4 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float2x2 Mul(Float2x4 x, Float4x2 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float2x3 Mul(Float2x4 x, Float4x3 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float2x4 Mul(Float2x4 x, Float4x4 y);
        [Native("transpose"), GlslVersion(120, 300)] public static extern Float4x2 Transpose(Float2x4 x);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float2 Mul(Float3 x, Float3x2 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float3 Mul(Float3x2 x, Float2 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float3x2 Mul(Float3x2 x, Float2x2 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float3x3 Mul(Float3x2 x, Float2x3 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float3x4 Mul(Float3x2 x, Float2x4 y);
        [Native("transpose"), GlslVersion(120, 300)] public static extern Float2x3 Transpose(Float3x2 x);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float3 Mul(Float3 x, Float3x3 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float3 Mul(Float3x3 x, Float3 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float3x2 Mul(Float3x3 x, Float3x2 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float3x3 Mul(Float3x3 x, Float3x3 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float3x4 Mul(Float3x3 x, Float3x4 y);
        [Native("transpose"), GlslVersion(120, 300)] public static extern Float3x3 Transpose(Float3x3 x);
        [Native("determinant"), PixelShaderModel(2, 0), GlslVersion(150, 300)] public static extern float Determinant(Float3x3 x);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float4 Mul(Float3 x, Float3x4 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float3 Mul(Float3x4 x, Float4 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float3x2 Mul(Float3x4 x, Float4x2 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float3x3 Mul(Float3x4 x, Float4x3 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float3x4 Mul(Float3x4 x, Float4x4 y);
        [Native("transpose"), GlslVersion(120, 300)] public static extern Float4x3 Transpose(Float3x4 x);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float2 Mul(Float4 x, Float4x2 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float4 Mul(Float4x2 x, Float2 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float4x2 Mul(Float4x2 x, Float2x2 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float4x3 Mul(Float4x2 x, Float2x3 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float4x4 Mul(Float4x2 x, Float2x4 y);
        [Native("transpose"), GlslVersion(120, 300)] public static extern Float2x4 Transpose(Float4x2 x);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float3 Mul(Float4 x, Float4x3 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float4 Mul(Float4x3 x, Float3 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float4x2 Mul(Float4x3 x, Float3x2 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float4x3 Mul(Float4x3 x, Float3x3 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float4x4 Mul(Float4x3 x, Float3x4 y);
        [Native("transpose"), GlslVersion(120, 300)] public static extern Float3x4 Transpose(Float4x3 x);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float4 Mul(Float4 x, Float4x4 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float4 Mul(Float4x4 x, Float4 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float4x2 Mul(Float4x4 x, Float4x2 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float4x3 Mul(Float4x4 x, Float4x3 y);
        [Hlsl("mul"), Glsl("($2 * $1)"), Msl("($1 * $2)")] public static extern Float4x4 Mul(Float4x4 x, Float4x4 y);
        [Native("transpose"), GlslVersion(120, 300)] public static extern Float4x4 Transpose(Float4x4 x);
        [Native("determinant"), PixelShaderModel(2, 0), GlslVersion(150, 300)] public static extern float Determinant(Float4x4 x);
        [Hlsl("asfloat"), Glsl("intBitsToFloat"), Msl("as_type<float>"), ShaderModel(4, 0), GlslVersion(330, 300)] public static extern float AsFloat(int x);
        [Hlsl("asfloat"), Glsl("uintBitsToFloat"), Msl("as_type<float>"), ShaderModel(4, 0), GlslVersion(330, 300)] public static extern float AsFloat(uint x);
        [Hlsl("asint"), Glsl("floatBitsToInt"), Msl("as_type<int>"), ShaderModel(4, 0), GlslVersion(330, 300)] public static extern int AsInt(float x);
        [Hlsl("asint"), Glsl("int"), Msl("as_type<int>"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern int AsInt(uint x);
        [Hlsl("asuint"), Glsl("floatBitsToUint"), Msl("as_type<uint>"), ShaderModel(4, 0), GlslVersion(330, 300)] public static extern uint AsUInt(float x);
        [Hlsl("asuint"), Glsl("uint"), Msl("as_type<uint>"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern uint AsUInt(int x);
        [Hlsl("asfloat"), Glsl("intBitsToFloat"), Msl("as_type<float2>"), ShaderModel(4, 0), GlslVersion(330, 300)] public static extern Float2 AsFloat(Int2 x);
        [Hlsl("asfloat"), Glsl("uintBitsToFloat"), Msl("as_type<float2>"), ShaderModel(4, 0), GlslVersion(330, 300)] public static extern Float2 AsFloat(UInt2 x);
        [Hlsl("asint"), Glsl("floatBitsToInt"), Msl("as_type<int2>"), ShaderModel(4, 0), GlslVersion(330, 300)] public static extern Int2 AsInt(Float2 x);
        [Hlsl("asint"), Glsl("ivec2"), Msl("as_type<int2>"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int2 AsInt(UInt2 x);
        [Hlsl("asuint"), Glsl("floatBitsToUint"), Msl("as_type<uint2>"), ShaderModel(4, 0), GlslVersion(330, 300)] public static extern UInt2 AsUInt(Float2 x);
        [Hlsl("asuint"), Glsl("uvec2"), Msl("as_type<uint2>"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern UInt2 AsUInt(Int2 x);
        [Hlsl("asfloat"), Glsl("intBitsToFloat"), Msl("as_type<float3>"), ShaderModel(4, 0), GlslVersion(330, 300)] public static extern Float3 AsFloat(Int3 x);
        [Hlsl("asfloat"), Glsl("uintBitsToFloat"), Msl("as_type<float3>"), ShaderModel(4, 0), GlslVersion(330, 300)] public static extern Float3 AsFloat(UInt3 x);
        [Hlsl("asint"), Glsl("floatBitsToInt"), Msl("as_type<int3>"), ShaderModel(4, 0), GlslVersion(330, 300)] public static extern Int3 AsInt(Float3 x);
        [Hlsl("asint"), Glsl("ivec3"), Msl("as_type<int3>"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int3 AsInt(UInt3 x);
        [Hlsl("asuint"), Glsl("floatBitsToUint"), Msl("as_type<uint3>"), ShaderModel(4, 0), GlslVersion(330, 300)] public static extern UInt3 AsUInt(Float3 x);
        [Hlsl("asuint"), Glsl("uvec3"), Msl("as_type<uint3>"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern UInt3 AsUInt(Int3 x);
        [Hlsl("asfloat"), Glsl("intBitsToFloat"), Msl("as_type<float4>"), ShaderModel(4, 0), GlslVersion(330, 300)] public static extern Float4 AsFloat(Int4 x);
        [Hlsl("asfloat"), Glsl("uintBitsToFloat"), Msl("as_type<float4>"), ShaderModel(4, 0), GlslVersion(330, 300)] public static extern Float4 AsFloat(UInt4 x);
        [Hlsl("asint"), Glsl("floatBitsToInt"), Msl("as_type<int4>"), ShaderModel(4, 0), GlslVersion(330, 300)] public static extern Int4 AsInt(Float4 x);
        [Hlsl("asint"), Glsl("ivec4"), Msl("as_type<int4>"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern Int4 AsInt(UInt4 x);
        [Hlsl("asuint"), Glsl("floatBitsToUint"), Msl("as_type<uint4>"), ShaderModel(4, 0), GlslVersion(330, 300)] public static extern UInt4 AsUInt(Float4 x);
        [Hlsl("asuint"), Glsl("uvec4"), Msl("as_type<uint4>"), ShaderModel(4, 0), GlslVersion(130, 300)] public static extern UInt4 AsUInt(Int4 x);
        [Hlsl("countbits"), Glsl("uint(bitCount($1))"), Msl("popcount"), ShaderModel(5, 0), GlslVersion(400, 310)] public static extern uint CountBits(uint x);
        [Hlsl("reversebits"), Glsl("bitfieldReverse"), Msl("reverse_bits"), ShaderModel(5, 0), GlslVersion(400, 310), MetalVersion(2, 1)] public static extern uint ReverseBits(uint x);
        [Hlsl("firstbithigh"), Glsl("uint(findMSB($1))"), Msl("(31u - clz($1))"), ShaderModel(5, 0), GlslVersion(400, 310)] public static extern uint FirstBitHigh(uint x);
        [Hlsl("firstbitlow"), Glsl("uint(findLSB($1))"), Msl("(($1 == 0u) ? 4294967295u : ctz($1))"), ShaderModel(5, 0), GlslVersion(400, 310)] public static extern uint FirstBitLow(uint x);
        [Hlsl("countbits"), Glsl("uvec2(bitCount($1))"), Msl("popcount"), ShaderModel(5, 0), GlslVersion(400, 310)] public static extern UInt2 CountBits(UInt2 x);
        [Hlsl("reversebits"), Glsl("bitfieldReverse"), Msl("reverse_bits"), ShaderModel(5, 0), GlslVersion(400, 310), MetalVersion(2, 1)] public static extern UInt2 ReverseBits(UInt2 x);
        [Hlsl("firstbithigh"), Glsl("uvec2(findMSB($1))"), Msl("(uint2(31u) - clz($1))"), ShaderModel(5, 0), GlslVersion(400, 310)] public static extern UInt2 FirstBitHigh(UInt2 x);
        [Hlsl("firstbitlow"), Glsl("uvec2(findLSB($1))"), Msl("select(ctz($1), uint2(4294967295u), $1 == uint2(0u))"), ShaderModel(5, 0), GlslVersion(400, 310)] public static extern UInt2 FirstBitLow(UInt2 x);
        [Hlsl("countbits"), Glsl("uvec3(bitCount($1))"), Msl("popcount"), ShaderModel(5, 0), GlslVersion(400, 310)] public static extern UInt3 CountBits(UInt3 x);
        [Hlsl("reversebits"), Glsl("bitfieldReverse"), Msl("reverse_bits"), ShaderModel(5, 0), GlslVersion(400, 310), MetalVersion(2, 1)] public static extern UInt3 ReverseBits(UInt3 x);
        [Hlsl("firstbithigh"), Glsl("uvec3(findMSB($1))"), Msl("(uint3(31u) - clz($1))"), ShaderModel(5, 0), GlslVersion(400, 310)] public static extern UInt3 FirstBitHigh(UInt3 x);
        [Hlsl("firstbitlow"), Glsl("uvec3(findLSB($1))"), Msl("select(ctz($1), uint3(4294967295u), $1 == uint3(0u))"), ShaderModel(5, 0), GlslVersion(400, 310)] public static extern UInt3 FirstBitLow(UInt3 x);
        [Hlsl("countbits"), Glsl("uvec4(bitCount($1))"), Msl("popcount"), ShaderModel(5, 0), GlslVersion(400, 310)] public static extern UInt4 CountBits(UInt4 x);
        [Hlsl("reversebits"), Glsl("bitfieldReverse"), Msl("reverse_bits"), ShaderModel(5, 0), GlslVersion(400, 310), MetalVersion(2, 1)] public static extern UInt4 ReverseBits(UInt4 x);
        [Hlsl("firstbithigh"), Glsl("uvec4(findMSB($1))"), Msl("(uint4(31u) - clz($1))"), ShaderModel(5, 0), GlslVersion(400, 310)] public static extern UInt4 FirstBitHigh(UInt4 x);
        [Hlsl("firstbitlow"), Glsl("uvec4(findLSB($1))"), Msl("select(ctz($1), uint4(4294967295u), $1 == uint4(0u))"), ShaderModel(5, 0), GlslVersion(400, 310)] public static extern UInt4 FirstBitLow(UInt4 x);
        [Hlsl("firstbithigh"), Glsl("findMSB"), Msl("(31 - clz(($1 < 0) ? (~$1) : $1))"), ShaderModel(5, 0), GlslVersion(400, 310)] public static extern int FirstBitHigh(int x);
        [Hlsl("firstbithigh"), Glsl("findMSB"), Msl("(int2(31) - clz(select($1, ~$1, $1 < int2(0))))"), ShaderModel(5, 0), GlslVersion(400, 310)] public static extern Int2 FirstBitHigh(Int2 x);
        [Hlsl("firstbithigh"), Glsl("findMSB"), Msl("(int3(31) - clz(select($1, ~$1, $1 < int3(0))))"), ShaderModel(5, 0), GlslVersion(400, 310)] public static extern Int3 FirstBitHigh(Int3 x);
        [Hlsl("firstbithigh"), Glsl("findMSB"), Msl("(int4(31) - clz(select($1, ~$1, $1 < int4(0))))"), ShaderModel(5, 0), GlslVersion(400, 310)] public static extern Int4 FirstBitHigh(Int4 x);
#if !CS2X_GLSL
        [Hlsl("abs"), Msl("(($1 < 0L) ? (-$1) : $1)"), ShaderModel(6, 0), MetalVersion(2, 3)] public static extern long Abs(long x);
        [Hlsl("sign"), Msl("(int($1 > 0L) - int($1 < 0L))"), ShaderModel(6, 0), MetalVersion(2, 3)] public static extern int Sign(long x);
        [Hlsl("max"), Msl("(($1 > $2) ? $1 : $2)"), ShaderModel(6, 0), MetalVersion(2, 3)] public static extern long Max(long x, long y);
        [Hlsl("min"), Msl("(($1 < $2) ? $1 : $2)"), ShaderModel(6, 0), MetalVersion(2, 3)] public static extern long Min(long x, long y);
        [Hlsl("clamp"), Msl("(($1 < $2) ? $2 : (($1 > $3) ? $3 : $1))"), ShaderModel(6, 0), MetalVersion(2, 3)] public static extern long Clamp(long x, long min, long max);
        [Hlsl("max"), Msl("(($1 > $2) ? $1 : $2)"), ShaderModel(6, 0), MetalVersion(2, 3)] public static extern ulong Max(ulong x, ulong y);
        [Hlsl("min"), Msl("(($1 < $2) ? $1 : $2)"), ShaderModel(6, 0), MetalVersion(2, 3)] public static extern ulong Min(ulong x, ulong y);
        [Hlsl("clamp"), Msl("(($1 < $2) ? $2 : (($1 > $3) ? $3 : $1))"), ShaderModel(6, 0), MetalVersion(2, 3)] public static extern ulong Clamp(ulong x, ulong min, ulong max);
#endif
#else
        public static float Abs(float x) { return MathF.Abs(x); }
        public static Float2 Abs(Float2 x) { return new Float2(MathF.Abs(x.X), MathF.Abs(x.Y)); }
        public static Float3 Abs(Float3 x) { return new Float3(MathF.Abs(x.X), MathF.Abs(x.Y), MathF.Abs(x.Z)); }
        public static Float4 Abs(Float4 x) { return new Float4(MathF.Abs(x.X), MathF.Abs(x.Y), MathF.Abs(x.Z), MathF.Abs(x.W)); }
        public static float Acos(float x) { return MathF.Acos(x); }
        public static Float2 Acos(Float2 x) { return new Float2(MathF.Acos(x.X), MathF.Acos(x.Y)); }
        public static Float3 Acos(Float3 x) { return new Float3(MathF.Acos(x.X), MathF.Acos(x.Y), MathF.Acos(x.Z)); }
        public static Float4 Acos(Float4 x) { return new Float4(MathF.Acos(x.X), MathF.Acos(x.Y), MathF.Acos(x.Z), MathF.Acos(x.W)); }
        public static float Asin(float x) { return MathF.Asin(x); }
        public static Float2 Asin(Float2 x) { return new Float2(MathF.Asin(x.X), MathF.Asin(x.Y)); }
        public static Float3 Asin(Float3 x) { return new Float3(MathF.Asin(x.X), MathF.Asin(x.Y), MathF.Asin(x.Z)); }
        public static Float4 Asin(Float4 x) { return new Float4(MathF.Asin(x.X), MathF.Asin(x.Y), MathF.Asin(x.Z), MathF.Asin(x.W)); }
        public static float Atan(float x) { return MathF.Atan(x); }
        public static Float2 Atan(Float2 x) { return new Float2(MathF.Atan(x.X), MathF.Atan(x.Y)); }
        public static Float3 Atan(Float3 x) { return new Float3(MathF.Atan(x.X), MathF.Atan(x.Y), MathF.Atan(x.Z)); }
        public static Float4 Atan(Float4 x) { return new Float4(MathF.Atan(x.X), MathF.Atan(x.Y), MathF.Atan(x.Z), MathF.Atan(x.W)); }
        public static float Ceil(float x) { return MathF.Ceiling(x); }
        public static Float2 Ceil(Float2 x) { return new Float2(MathF.Ceiling(x.X), MathF.Ceiling(x.Y)); }
        public static Float3 Ceil(Float3 x) { return new Float3(MathF.Ceiling(x.X), MathF.Ceiling(x.Y), MathF.Ceiling(x.Z)); }
        public static Float4 Ceil(Float4 x) { return new Float4(MathF.Ceiling(x.X), MathF.Ceiling(x.Y), MathF.Ceiling(x.Z), MathF.Ceiling(x.W)); }
        public static float Cos(float x) { return MathF.Cos(x); }
        public static Float2 Cos(Float2 x) { return new Float2(MathF.Cos(x.X), MathF.Cos(x.Y)); }
        public static Float3 Cos(Float3 x) { return new Float3(MathF.Cos(x.X), MathF.Cos(x.Y), MathF.Cos(x.Z)); }
        public static Float4 Cos(Float4 x) { return new Float4(MathF.Cos(x.X), MathF.Cos(x.Y), MathF.Cos(x.Z), MathF.Cos(x.W)); }
        public static float Cosh(float x) { return MathF.Cosh(x); }
        public static Float2 Cosh(Float2 x) { return new Float2(MathF.Cosh(x.X), MathF.Cosh(x.Y)); }
        public static Float3 Cosh(Float3 x) { return new Float3(MathF.Cosh(x.X), MathF.Cosh(x.Y), MathF.Cosh(x.Z)); }
        public static Float4 Cosh(Float4 x) { return new Float4(MathF.Cosh(x.X), MathF.Cosh(x.Y), MathF.Cosh(x.Z), MathF.Cosh(x.W)); }
        public static float Ddx(float x) { throw new NotSupportedException("Shader.Ddx cannot run on the CPU."); }
        public static Float2 Ddx(Float2 x) { throw new NotSupportedException("Shader.Ddx cannot run on the CPU."); }
        public static Float3 Ddx(Float3 x) { throw new NotSupportedException("Shader.Ddx cannot run on the CPU."); }
        public static Float4 Ddx(Float4 x) { throw new NotSupportedException("Shader.Ddx cannot run on the CPU."); }
        public static float Ddy(float x) { throw new NotSupportedException("Shader.Ddy cannot run on the CPU."); }
        public static Float2 Ddy(Float2 x) { throw new NotSupportedException("Shader.Ddy cannot run on the CPU."); }
        public static Float3 Ddy(Float3 x) { throw new NotSupportedException("Shader.Ddy cannot run on the CPU."); }
        public static Float4 Ddy(Float4 x) { throw new NotSupportedException("Shader.Ddy cannot run on the CPU."); }
        public static float Degrees(float x) { return x * (180f / MathF.PI); }
        public static Float2 Degrees(Float2 x) { return new Float2(x.X * (180f / MathF.PI), x.Y * (180f / MathF.PI)); }
        public static Float3 Degrees(Float3 x) { return new Float3(x.X * (180f / MathF.PI), x.Y * (180f / MathF.PI), x.Z * (180f / MathF.PI)); }
        public static Float4 Degrees(Float4 x) { return new Float4(x.X * (180f / MathF.PI), x.Y * (180f / MathF.PI), x.Z * (180f / MathF.PI), x.W * (180f / MathF.PI)); }
        public static float Exp(float x) { return MathF.Exp(x); }
        public static Float2 Exp(Float2 x) { return new Float2(MathF.Exp(x.X), MathF.Exp(x.Y)); }
        public static Float3 Exp(Float3 x) { return new Float3(MathF.Exp(x.X), MathF.Exp(x.Y), MathF.Exp(x.Z)); }
        public static Float4 Exp(Float4 x) { return new Float4(MathF.Exp(x.X), MathF.Exp(x.Y), MathF.Exp(x.Z), MathF.Exp(x.W)); }
        public static float Exp2(float x) { return MathF.Pow(2f, x); }
        public static Float2 Exp2(Float2 x) { return new Float2(MathF.Pow(2f, x.X), MathF.Pow(2f, x.Y)); }
        public static Float3 Exp2(Float3 x) { return new Float3(MathF.Pow(2f, x.X), MathF.Pow(2f, x.Y), MathF.Pow(2f, x.Z)); }
        public static Float4 Exp2(Float4 x) { return new Float4(MathF.Pow(2f, x.X), MathF.Pow(2f, x.Y), MathF.Pow(2f, x.Z), MathF.Pow(2f, x.W)); }
        public static float Floor(float x) { return MathF.Floor(x); }
        public static Float2 Floor(Float2 x) { return new Float2(MathF.Floor(x.X), MathF.Floor(x.Y)); }
        public static Float3 Floor(Float3 x) { return new Float3(MathF.Floor(x.X), MathF.Floor(x.Y), MathF.Floor(x.Z)); }
        public static Float4 Floor(Float4 x) { return new Float4(MathF.Floor(x.X), MathF.Floor(x.Y), MathF.Floor(x.Z), MathF.Floor(x.W)); }
        public static float Frac(float x) { return x - MathF.Floor(x); }
        public static Float2 Frac(Float2 x) { return new Float2(x.X - MathF.Floor(x.X), x.Y - MathF.Floor(x.Y)); }
        public static Float3 Frac(Float3 x) { return new Float3(x.X - MathF.Floor(x.X), x.Y - MathF.Floor(x.Y), x.Z - MathF.Floor(x.Z)); }
        public static Float4 Frac(Float4 x) { return new Float4(x.X - MathF.Floor(x.X), x.Y - MathF.Floor(x.Y), x.Z - MathF.Floor(x.Z), x.W - MathF.Floor(x.W)); }
        public static float Fwidth(float x) { throw new NotSupportedException("Shader.Fwidth cannot run on the CPU."); }
        public static Float2 Fwidth(Float2 x) { throw new NotSupportedException("Shader.Fwidth cannot run on the CPU."); }
        public static Float3 Fwidth(Float3 x) { throw new NotSupportedException("Shader.Fwidth cannot run on the CPU."); }
        public static Float4 Fwidth(Float4 x) { throw new NotSupportedException("Shader.Fwidth cannot run on the CPU."); }
        public static float Log(float x) { return MathF.Log(x); }
        public static Float2 Log(Float2 x) { return new Float2(MathF.Log(x.X), MathF.Log(x.Y)); }
        public static Float3 Log(Float3 x) { return new Float3(MathF.Log(x.X), MathF.Log(x.Y), MathF.Log(x.Z)); }
        public static Float4 Log(Float4 x) { return new Float4(MathF.Log(x.X), MathF.Log(x.Y), MathF.Log(x.Z), MathF.Log(x.W)); }
        public static float Log10(float x) { return MathF.Log10(x); }
        public static Float2 Log10(Float2 x) { return new Float2(MathF.Log10(x.X), MathF.Log10(x.Y)); }
        public static Float3 Log10(Float3 x) { return new Float3(MathF.Log10(x.X), MathF.Log10(x.Y), MathF.Log10(x.Z)); }
        public static Float4 Log10(Float4 x) { return new Float4(MathF.Log10(x.X), MathF.Log10(x.Y), MathF.Log10(x.Z), MathF.Log10(x.W)); }
        public static float Log2(float x) { return MathF.Log2(x); }
        public static Float2 Log2(Float2 x) { return new Float2(MathF.Log2(x.X), MathF.Log2(x.Y)); }
        public static Float3 Log2(Float3 x) { return new Float3(MathF.Log2(x.X), MathF.Log2(x.Y), MathF.Log2(x.Z)); }
        public static Float4 Log2(Float4 x) { return new Float4(MathF.Log2(x.X), MathF.Log2(x.Y), MathF.Log2(x.Z), MathF.Log2(x.W)); }
        public static Float2 Normalize(Float2 x) { return x / Length(x); }
        public static Float3 Normalize(Float3 x) { return x / Length(x); }
        public static Float4 Normalize(Float4 x) { return x / Length(x); }
        public static float Radians(float x) { return x * (MathF.PI / 180f); }
        public static Float2 Radians(Float2 x) { return new Float2(x.X * (MathF.PI / 180f), x.Y * (MathF.PI / 180f)); }
        public static Float3 Radians(Float3 x) { return new Float3(x.X * (MathF.PI / 180f), x.Y * (MathF.PI / 180f), x.Z * (MathF.PI / 180f)); }
        public static Float4 Radians(Float4 x) { return new Float4(x.X * (MathF.PI / 180f), x.Y * (MathF.PI / 180f), x.Z * (MathF.PI / 180f), x.W * (MathF.PI / 180f)); }
        public static float Round(float x) { return MathF.Round(x); }
        public static Float2 Round(Float2 x) { return new Float2(MathF.Round(x.X), MathF.Round(x.Y)); }
        public static Float3 Round(Float3 x) { return new Float3(MathF.Round(x.X), MathF.Round(x.Y), MathF.Round(x.Z)); }
        public static Float4 Round(Float4 x) { return new Float4(MathF.Round(x.X), MathF.Round(x.Y), MathF.Round(x.Z), MathF.Round(x.W)); }
        public static float Rsqrt(float x) { return 1f / MathF.Sqrt(x); }
        public static Float2 Rsqrt(Float2 x) { return new Float2(1f / MathF.Sqrt(x.X), 1f / MathF.Sqrt(x.Y)); }
        public static Float3 Rsqrt(Float3 x) { return new Float3(1f / MathF.Sqrt(x.X), 1f / MathF.Sqrt(x.Y), 1f / MathF.Sqrt(x.Z)); }
        public static Float4 Rsqrt(Float4 x) { return new Float4(1f / MathF.Sqrt(x.X), 1f / MathF.Sqrt(x.Y), 1f / MathF.Sqrt(x.Z), 1f / MathF.Sqrt(x.W)); }
        public static float Saturate(float x) { return MathF.Min(MathF.Max(x, 0f), 1f); }
        public static Float2 Saturate(Float2 x) { return new Float2(MathF.Min(MathF.Max(x.X, 0f), 1f), MathF.Min(MathF.Max(x.Y, 0f), 1f)); }
        public static Float3 Saturate(Float3 x) { return new Float3(MathF.Min(MathF.Max(x.X, 0f), 1f), MathF.Min(MathF.Max(x.Y, 0f), 1f), MathF.Min(MathF.Max(x.Z, 0f), 1f)); }
        public static Float4 Saturate(Float4 x) { return new Float4(MathF.Min(MathF.Max(x.X, 0f), 1f), MathF.Min(MathF.Max(x.Y, 0f), 1f), MathF.Min(MathF.Max(x.Z, 0f), 1f), MathF.Min(MathF.Max(x.W, 0f), 1f)); }
        public static float Sign(float x) { return x > 0f ? 1f : (x < 0f ? -1f : 0f); }
        public static Float2 Sign(Float2 x) { return new Float2(x.X > 0f ? 1f : (x.X < 0f ? -1f : 0f), x.Y > 0f ? 1f : (x.Y < 0f ? -1f : 0f)); }
        public static Float3 Sign(Float3 x) { return new Float3(x.X > 0f ? 1f : (x.X < 0f ? -1f : 0f), x.Y > 0f ? 1f : (x.Y < 0f ? -1f : 0f), x.Z > 0f ? 1f : (x.Z < 0f ? -1f : 0f)); }
        public static Float4 Sign(Float4 x) { return new Float4(x.X > 0f ? 1f : (x.X < 0f ? -1f : 0f), x.Y > 0f ? 1f : (x.Y < 0f ? -1f : 0f), x.Z > 0f ? 1f : (x.Z < 0f ? -1f : 0f), x.W > 0f ? 1f : (x.W < 0f ? -1f : 0f)); }
        public static float Sin(float x) { return MathF.Sin(x); }
        public static Float2 Sin(Float2 x) { return new Float2(MathF.Sin(x.X), MathF.Sin(x.Y)); }
        public static Float3 Sin(Float3 x) { return new Float3(MathF.Sin(x.X), MathF.Sin(x.Y), MathF.Sin(x.Z)); }
        public static Float4 Sin(Float4 x) { return new Float4(MathF.Sin(x.X), MathF.Sin(x.Y), MathF.Sin(x.Z), MathF.Sin(x.W)); }
        public static float Sinh(float x) { return MathF.Sinh(x); }
        public static Float2 Sinh(Float2 x) { return new Float2(MathF.Sinh(x.X), MathF.Sinh(x.Y)); }
        public static Float3 Sinh(Float3 x) { return new Float3(MathF.Sinh(x.X), MathF.Sinh(x.Y), MathF.Sinh(x.Z)); }
        public static Float4 Sinh(Float4 x) { return new Float4(MathF.Sinh(x.X), MathF.Sinh(x.Y), MathF.Sinh(x.Z), MathF.Sinh(x.W)); }
        public static float Sqrt(float x) { return MathF.Sqrt(x); }
        public static Float2 Sqrt(Float2 x) { return new Float2(MathF.Sqrt(x.X), MathF.Sqrt(x.Y)); }
        public static Float3 Sqrt(Float3 x) { return new Float3(MathF.Sqrt(x.X), MathF.Sqrt(x.Y), MathF.Sqrt(x.Z)); }
        public static Float4 Sqrt(Float4 x) { return new Float4(MathF.Sqrt(x.X), MathF.Sqrt(x.Y), MathF.Sqrt(x.Z), MathF.Sqrt(x.W)); }
        public static float Tan(float x) { return MathF.Tan(x); }
        public static Float2 Tan(Float2 x) { return new Float2(MathF.Tan(x.X), MathF.Tan(x.Y)); }
        public static Float3 Tan(Float3 x) { return new Float3(MathF.Tan(x.X), MathF.Tan(x.Y), MathF.Tan(x.Z)); }
        public static Float4 Tan(Float4 x) { return new Float4(MathF.Tan(x.X), MathF.Tan(x.Y), MathF.Tan(x.Z), MathF.Tan(x.W)); }
        public static float Tanh(float x) { return MathF.Tanh(x); }
        public static Float2 Tanh(Float2 x) { return new Float2(MathF.Tanh(x.X), MathF.Tanh(x.Y)); }
        public static Float3 Tanh(Float3 x) { return new Float3(MathF.Tanh(x.X), MathF.Tanh(x.Y), MathF.Tanh(x.Z)); }
        public static Float4 Tanh(Float4 x) { return new Float4(MathF.Tanh(x.X), MathF.Tanh(x.Y), MathF.Tanh(x.Z), MathF.Tanh(x.W)); }
        public static float Trunc(float x) { return MathF.Truncate(x); }
        public static Float2 Trunc(Float2 x) { return new Float2(MathF.Truncate(x.X), MathF.Truncate(x.Y)); }
        public static Float3 Trunc(Float3 x) { return new Float3(MathF.Truncate(x.X), MathF.Truncate(x.Y), MathF.Truncate(x.Z)); }
        public static Float4 Trunc(Float4 x) { return new Float4(MathF.Truncate(x.X), MathF.Truncate(x.Y), MathF.Truncate(x.Z), MathF.Truncate(x.W)); }
        public static float Rcp(float x) { return 1f / x; }
        public static Float2 Rcp(Float2 x) { return new Float2(1f / x.X, 1f / x.Y); }
        public static Float3 Rcp(Float3 x) { return new Float3(1f / x.X, 1f / x.Y, 1f / x.Z); }
        public static Float4 Rcp(Float4 x) { return new Float4(1f / x.X, 1f / x.Y, 1f / x.Z, 1f / x.W); }
        public static int Abs(int x) { return Math.Abs(x); }
        public static Int2 Abs(Int2 x) { return new Int2(Math.Abs(x.X), Math.Abs(x.Y)); }
        public static Int3 Abs(Int3 x) { return new Int3(Math.Abs(x.X), Math.Abs(x.Y), Math.Abs(x.Z)); }
        public static Int4 Abs(Int4 x) { return new Int4(Math.Abs(x.X), Math.Abs(x.Y), Math.Abs(x.Z), Math.Abs(x.W)); }
        public static int Sign(int x) { return Math.Sign(x); }
        public static Int2 Sign(Int2 x) { return new Int2(Math.Sign(x.X), Math.Sign(x.Y)); }
        public static Int3 Sign(Int3 x) { return new Int3(Math.Sign(x.X), Math.Sign(x.Y), Math.Sign(x.Z)); }
        public static Int4 Sign(Int4 x) { return new Int4(Math.Sign(x.X), Math.Sign(x.Y), Math.Sign(x.Z), Math.Sign(x.W)); }
        public static float Atan2(float y, float x) { return MathF.Atan2(y, x); }
        public static Float2 Atan2(Float2 y, Float2 x) { return new Float2(MathF.Atan2(y.X, x.X), MathF.Atan2(y.Y, x.Y)); }
        public static Float3 Atan2(Float3 y, Float3 x) { return new Float3(MathF.Atan2(y.X, x.X), MathF.Atan2(y.Y, x.Y), MathF.Atan2(y.Z, x.Z)); }
        public static Float4 Atan2(Float4 y, Float4 x) { return new Float4(MathF.Atan2(y.X, x.X), MathF.Atan2(y.Y, x.Y), MathF.Atan2(y.Z, x.Z), MathF.Atan2(y.W, x.W)); }
        public static float Fmod(float x, float y) { return x % y; }
        public static Float2 Fmod(Float2 x, Float2 y) { return new Float2(x.X % y.X, x.Y % y.Y); }
        public static Float3 Fmod(Float3 x, Float3 y) { return new Float3(x.X % y.X, x.Y % y.Y, x.Z % y.Z); }
        public static Float4 Fmod(Float4 x, Float4 y) { return new Float4(x.X % y.X, x.Y % y.Y, x.Z % y.Z, x.W % y.W); }
        public static float Ldexp(float x, float exponent) { return x * MathF.Pow(2f, exponent); }
        public static Float2 Ldexp(Float2 x, Float2 exponent) { return new Float2(x.X * MathF.Pow(2f, exponent.X), x.Y * MathF.Pow(2f, exponent.Y)); }
        public static Float3 Ldexp(Float3 x, Float3 exponent) { return new Float3(x.X * MathF.Pow(2f, exponent.X), x.Y * MathF.Pow(2f, exponent.Y), x.Z * MathF.Pow(2f, exponent.Z)); }
        public static Float4 Ldexp(Float4 x, Float4 exponent) { return new Float4(x.X * MathF.Pow(2f, exponent.X), x.Y * MathF.Pow(2f, exponent.Y), x.Z * MathF.Pow(2f, exponent.Z), x.W * MathF.Pow(2f, exponent.W)); }
        public static float Max(float x, float y) { return MathF.Max(x, y); }
        public static Float2 Max(Float2 x, Float2 y) { return new Float2(MathF.Max(x.X, y.X), MathF.Max(x.Y, y.Y)); }
        public static Float3 Max(Float3 x, Float3 y) { return new Float3(MathF.Max(x.X, y.X), MathF.Max(x.Y, y.Y), MathF.Max(x.Z, y.Z)); }
        public static Float4 Max(Float4 x, Float4 y) { return new Float4(MathF.Max(x.X, y.X), MathF.Max(x.Y, y.Y), MathF.Max(x.Z, y.Z), MathF.Max(x.W, y.W)); }
        public static float Min(float x, float y) { return MathF.Min(x, y); }
        public static Float2 Min(Float2 x, Float2 y) { return new Float2(MathF.Min(x.X, y.X), MathF.Min(x.Y, y.Y)); }
        public static Float3 Min(Float3 x, Float3 y) { return new Float3(MathF.Min(x.X, y.X), MathF.Min(x.Y, y.Y), MathF.Min(x.Z, y.Z)); }
        public static Float4 Min(Float4 x, Float4 y) { return new Float4(MathF.Min(x.X, y.X), MathF.Min(x.Y, y.Y), MathF.Min(x.Z, y.Z), MathF.Min(x.W, y.W)); }
        public static float Pow(float x, float y) { return MathF.Pow(x, y); }
        public static Float2 Pow(Float2 x, Float2 y) { return new Float2(MathF.Pow(x.X, y.X), MathF.Pow(x.Y, y.Y)); }
        public static Float3 Pow(Float3 x, Float3 y) { return new Float3(MathF.Pow(x.X, y.X), MathF.Pow(x.Y, y.Y), MathF.Pow(x.Z, y.Z)); }
        public static Float4 Pow(Float4 x, Float4 y) { return new Float4(MathF.Pow(x.X, y.X), MathF.Pow(x.Y, y.Y), MathF.Pow(x.Z, y.Z), MathF.Pow(x.W, y.W)); }
        public static float Step(float y, float x) { return x >= y ? 1f : 0f; }
        public static Float2 Step(Float2 y, Float2 x) { return new Float2(x.X >= y.X ? 1f : 0f, x.Y >= y.Y ? 1f : 0f); }
        public static Float3 Step(Float3 y, Float3 x) { return new Float3(x.X >= y.X ? 1f : 0f, x.Y >= y.Y ? 1f : 0f, x.Z >= y.Z ? 1f : 0f); }
        public static Float4 Step(Float4 y, Float4 x) { return new Float4(x.X >= y.X ? 1f : 0f, x.Y >= y.Y ? 1f : 0f, x.Z >= y.Z ? 1f : 0f, x.W >= y.W ? 1f : 0f); }
        public static Float2 Fmod(Float2 x, float y) { return new Float2(x.X % y, x.Y % y); }
        public static Float2 Max(Float2 x, float y) { return new Float2(MathF.Max(x.X, y), MathF.Max(x.Y, y)); }
        public static Float2 Min(Float2 x, float y) { return new Float2(MathF.Min(x.X, y), MathF.Min(x.Y, y)); }
        public static Float2 Pow(Float2 x, float y) { return new Float2(MathF.Pow(x.X, y), MathF.Pow(x.Y, y)); }
        public static Float2 Step(float y, Float2 x) { return new Float2(x.X >= y ? 1f : 0f, x.Y >= y ? 1f : 0f); }
        public static Float3 Fmod(Float3 x, float y) { return new Float3(x.X % y, x.Y % y, x.Z % y); }
        public static Float3 Max(Float3 x, float y) { return new Float3(MathF.Max(x.X, y), MathF.Max(x.Y, y), MathF.Max(x.Z, y)); }
        public static Float3 Min(Float3 x, float y) { return new Float3(MathF.Min(x.X, y), MathF.Min(x.Y, y), MathF.Min(x.Z, y)); }
        public static Float3 Pow(Float3 x, float y) { return new Float3(MathF.Pow(x.X, y), MathF.Pow(x.Y, y), MathF.Pow(x.Z, y)); }
        public static Float3 Step(float y, Float3 x) { return new Float3(x.X >= y ? 1f : 0f, x.Y >= y ? 1f : 0f, x.Z >= y ? 1f : 0f); }
        public static Float4 Fmod(Float4 x, float y) { return new Float4(x.X % y, x.Y % y, x.Z % y, x.W % y); }
        public static Float4 Max(Float4 x, float y) { return new Float4(MathF.Max(x.X, y), MathF.Max(x.Y, y), MathF.Max(x.Z, y), MathF.Max(x.W, y)); }
        public static Float4 Min(Float4 x, float y) { return new Float4(MathF.Min(x.X, y), MathF.Min(x.Y, y), MathF.Min(x.Z, y), MathF.Min(x.W, y)); }
        public static Float4 Pow(Float4 x, float y) { return new Float4(MathF.Pow(x.X, y), MathF.Pow(x.Y, y), MathF.Pow(x.Z, y), MathF.Pow(x.W, y)); }
        public static Float4 Step(float y, Float4 x) { return new Float4(x.X >= y ? 1f : 0f, x.Y >= y ? 1f : 0f, x.Z >= y ? 1f : 0f, x.W >= y ? 1f : 0f); }
        public static int Max(int x, int y) { return Math.Max(x, y); }
        public static int Min(int x, int y) { return Math.Min(x, y); }
        public static Int2 Max(Int2 x, Int2 y) { return new Int2(Math.Max(x.X, y.X), Math.Max(x.Y, y.Y)); }
        public static Int2 Min(Int2 x, Int2 y) { return new Int2(Math.Min(x.X, y.X), Math.Min(x.Y, y.Y)); }
        public static Int3 Max(Int3 x, Int3 y) { return new Int3(Math.Max(x.X, y.X), Math.Max(x.Y, y.Y), Math.Max(x.Z, y.Z)); }
        public static Int3 Min(Int3 x, Int3 y) { return new Int3(Math.Min(x.X, y.X), Math.Min(x.Y, y.Y), Math.Min(x.Z, y.Z)); }
        public static Int4 Max(Int4 x, Int4 y) { return new Int4(Math.Max(x.X, y.X), Math.Max(x.Y, y.Y), Math.Max(x.Z, y.Z), Math.Max(x.W, y.W)); }
        public static Int4 Min(Int4 x, Int4 y) { return new Int4(Math.Min(x.X, y.X), Math.Min(x.Y, y.Y), Math.Min(x.Z, y.Z), Math.Min(x.W, y.W)); }
        public static uint Max(uint x, uint y) { return Math.Max(x, y); }
        public static uint Min(uint x, uint y) { return Math.Min(x, y); }
        public static UInt2 Max(UInt2 x, UInt2 y) { return new UInt2(Math.Max(x.X, y.X), Math.Max(x.Y, y.Y)); }
        public static UInt2 Min(UInt2 x, UInt2 y) { return new UInt2(Math.Min(x.X, y.X), Math.Min(x.Y, y.Y)); }
        public static UInt3 Max(UInt3 x, UInt3 y) { return new UInt3(Math.Max(x.X, y.X), Math.Max(x.Y, y.Y), Math.Max(x.Z, y.Z)); }
        public static UInt3 Min(UInt3 x, UInt3 y) { return new UInt3(Math.Min(x.X, y.X), Math.Min(x.Y, y.Y), Math.Min(x.Z, y.Z)); }
        public static UInt4 Max(UInt4 x, UInt4 y) { return new UInt4(Math.Max(x.X, y.X), Math.Max(x.Y, y.Y), Math.Max(x.Z, y.Z), Math.Max(x.W, y.W)); }
        public static UInt4 Min(UInt4 x, UInt4 y) { return new UInt4(Math.Min(x.X, y.X), Math.Min(x.Y, y.Y), Math.Min(x.Z, y.Z), Math.Min(x.W, y.W)); }
        public static Float2 Reflect(Float2 incident, Float2 normal) { return incident - normal * (2f * Dot(incident, normal)); }
        public static Float3 Reflect(Float3 incident, Float3 normal) { return incident - normal * (2f * Dot(incident, normal)); }
        public static Float4 Reflect(Float4 incident, Float4 normal) { return incident - normal * (2f * Dot(incident, normal)); }
        public static Float2 Refract(Float2 incident, Float2 normal, float index) { float d = Dot(normal, incident); float k = 1f - index * index * (1f - d * d); return k < 0f ? new Float2(0f) : incident * index - normal * (index * d + MathF.Sqrt(k)); }
        public static Float3 Refract(Float3 incident, Float3 normal, float index) { float d = Dot(normal, incident); float k = 1f - index * index * (1f - d * d); return k < 0f ? new Float3(0f) : incident * index - normal * (index * d + MathF.Sqrt(k)); }
        public static Float4 Refract(Float4 incident, Float4 normal, float index) { float d = Dot(normal, incident); float k = 1f - index * index * (1f - d * d); return k < 0f ? new Float4(0f) : incident * index - normal * (index * d + MathF.Sqrt(k)); }
        public static Float3 Cross(Float3 x, Float3 y) { return new Float3(x.Y * y.Z - x.Z * y.Y, x.Z * y.X - x.X * y.Z, x.X * y.Y - x.Y * y.X); }
        public static float Clamp(float x, float min, float max) { return MathF.Min(MathF.Max(x, min), max); }
        public static Float2 Clamp(Float2 x, Float2 min, Float2 max) { return new Float2(MathF.Min(MathF.Max(x.X, min.X), max.X), MathF.Min(MathF.Max(x.Y, min.Y), max.Y)); }
        public static Float3 Clamp(Float3 x, Float3 min, Float3 max) { return new Float3(MathF.Min(MathF.Max(x.X, min.X), max.X), MathF.Min(MathF.Max(x.Y, min.Y), max.Y), MathF.Min(MathF.Max(x.Z, min.Z), max.Z)); }
        public static Float4 Clamp(Float4 x, Float4 min, Float4 max) { return new Float4(MathF.Min(MathF.Max(x.X, min.X), max.X), MathF.Min(MathF.Max(x.Y, min.Y), max.Y), MathF.Min(MathF.Max(x.Z, min.Z), max.Z), MathF.Min(MathF.Max(x.W, min.W), max.W)); }
        public static Float2 Clamp(Float2 x, float min, float max) { return new Float2(MathF.Min(MathF.Max(x.X, min), max), MathF.Min(MathF.Max(x.Y, min), max)); }
        public static Float3 Clamp(Float3 x, float min, float max) { return new Float3(MathF.Min(MathF.Max(x.X, min), max), MathF.Min(MathF.Max(x.Y, min), max), MathF.Min(MathF.Max(x.Z, min), max)); }
        public static Float4 Clamp(Float4 x, float min, float max) { return new Float4(MathF.Min(MathF.Max(x.X, min), max), MathF.Min(MathF.Max(x.Y, min), max), MathF.Min(MathF.Max(x.Z, min), max), MathF.Min(MathF.Max(x.W, min), max)); }
        public static int Clamp(int x, int min, int max) { return Math.Min(Math.Max(x, min), max); }
        public static Int2 Clamp(Int2 x, Int2 min, Int2 max) { return new Int2(Math.Min(Math.Max(x.X, min.X), max.X), Math.Min(Math.Max(x.Y, min.Y), max.Y)); }
        public static Int3 Clamp(Int3 x, Int3 min, Int3 max) { return new Int3(Math.Min(Math.Max(x.X, min.X), max.X), Math.Min(Math.Max(x.Y, min.Y), max.Y), Math.Min(Math.Max(x.Z, min.Z), max.Z)); }
        public static Int4 Clamp(Int4 x, Int4 min, Int4 max) { return new Int4(Math.Min(Math.Max(x.X, min.X), max.X), Math.Min(Math.Max(x.Y, min.Y), max.Y), Math.Min(Math.Max(x.Z, min.Z), max.Z), Math.Min(Math.Max(x.W, min.W), max.W)); }
        public static uint Clamp(uint x, uint min, uint max) { return Math.Min(Math.Max(x, min), max); }
        public static UInt2 Clamp(UInt2 x, UInt2 min, UInt2 max) { return new UInt2(Math.Min(Math.Max(x.X, min.X), max.X), Math.Min(Math.Max(x.Y, min.Y), max.Y)); }
        public static UInt3 Clamp(UInt3 x, UInt3 min, UInt3 max) { return new UInt3(Math.Min(Math.Max(x.X, min.X), max.X), Math.Min(Math.Max(x.Y, min.Y), max.Y), Math.Min(Math.Max(x.Z, min.Z), max.Z)); }
        public static UInt4 Clamp(UInt4 x, UInt4 min, UInt4 max) { return new UInt4(Math.Min(Math.Max(x.X, min.X), max.X), Math.Min(Math.Max(x.Y, min.Y), max.Y), Math.Min(Math.Max(x.Z, min.Z), max.Z), Math.Min(Math.Max(x.W, min.W), max.W)); }
        public static float Lerp(float x, float y, float s) { return x + (y - x) * s; }
        public static Float2 Lerp(Float2 x, Float2 y, Float2 s) { return new Float2(x.X + (y.X - x.X) * s.X, x.Y + (y.Y - x.Y) * s.Y); }
        public static Float3 Lerp(Float3 x, Float3 y, Float3 s) { return new Float3(x.X + (y.X - x.X) * s.X, x.Y + (y.Y - x.Y) * s.Y, x.Z + (y.Z - x.Z) * s.Z); }
        public static Float4 Lerp(Float4 x, Float4 y, Float4 s) { return new Float4(x.X + (y.X - x.X) * s.X, x.Y + (y.Y - x.Y) * s.Y, x.Z + (y.Z - x.Z) * s.Z, x.W + (y.W - x.W) * s.W); }
        public static Float2 Lerp(Float2 x, Float2 y, float s) { return new Float2(x.X + (y.X - x.X) * s, x.Y + (y.Y - x.Y) * s); }
        public static Float3 Lerp(Float3 x, Float3 y, float s) { return new Float3(x.X + (y.X - x.X) * s, x.Y + (y.Y - x.Y) * s, x.Z + (y.Z - x.Z) * s); }
        public static Float4 Lerp(Float4 x, Float4 y, float s) { return new Float4(x.X + (y.X - x.X) * s, x.Y + (y.Y - x.Y) * s, x.Z + (y.Z - x.Z) * s, x.W + (y.W - x.W) * s); }
        public static float SmoothStep(float min, float max, float x) { return SmoothStepOf(min, max, x); }
        public static Float2 SmoothStep(Float2 min, Float2 max, Float2 x) { return new Float2(SmoothStepOf(min.X, max.X, x.X), SmoothStepOf(min.Y, max.Y, x.Y)); }
        public static Float3 SmoothStep(Float3 min, Float3 max, Float3 x) { return new Float3(SmoothStepOf(min.X, max.X, x.X), SmoothStepOf(min.Y, max.Y, x.Y), SmoothStepOf(min.Z, max.Z, x.Z)); }
        public static Float4 SmoothStep(Float4 min, Float4 max, Float4 x) { return new Float4(SmoothStepOf(min.X, max.X, x.X), SmoothStepOf(min.Y, max.Y, x.Y), SmoothStepOf(min.Z, max.Z, x.Z), SmoothStepOf(min.W, max.W, x.W)); }
        public static Float2 SmoothStep(float min, float max, Float2 x) { return new Float2(SmoothStepOf(min, max, x.X), SmoothStepOf(min, max, x.Y)); }
        public static Float3 SmoothStep(float min, float max, Float3 x) { return new Float3(SmoothStepOf(min, max, x.X), SmoothStepOf(min, max, x.Y), SmoothStepOf(min, max, x.Z)); }
        public static Float4 SmoothStep(float min, float max, Float4 x) { return new Float4(SmoothStepOf(min, max, x.X), SmoothStepOf(min, max, x.Y), SmoothStepOf(min, max, x.Z), SmoothStepOf(min, max, x.W)); }
        public static float Mad(float m, float a, float b) { return m * a + b; }
        public static Float2 Mad(Float2 m, Float2 a, Float2 b) { return new Float2(m.X * a.X + b.X, m.Y * a.Y + b.Y); }
        public static Float3 Mad(Float3 m, Float3 a, Float3 b) { return new Float3(m.X * a.X + b.X, m.Y * a.Y + b.Y, m.Z * a.Z + b.Z); }
        public static Float4 Mad(Float4 m, Float4 a, Float4 b) { return new Float4(m.X * a.X + b.X, m.Y * a.Y + b.Y, m.Z * a.Z + b.Z, m.W * a.W + b.W); }
        public static Float2 FaceForward(Float2 normal, Float2 incident, Float2 geometryNormal) { return Dot(incident, geometryNormal) < 0f ? normal : -normal; }
        public static Float3 FaceForward(Float3 normal, Float3 incident, Float3 geometryNormal) { return Dot(incident, geometryNormal) < 0f ? normal : -normal; }
        public static Float4 FaceForward(Float4 normal, Float4 incident, Float4 geometryNormal) { return Dot(incident, geometryNormal) < 0f ? normal : -normal; }
        public static Float4 Lit(float nDotL, float nDotH, float m) { return new Float4(1f, MathF.Max(0f, nDotL), (nDotL < 0f || nDotH < 0f) ? 0f : MathF.Pow(nDotH, m), 1f); }
        public static float Length(float x) { return MathF.Abs(x); }
        public static float Length(Float2 x) { return MathF.Sqrt(Dot(x, x)); }
        public static float Length(Float3 x) { return MathF.Sqrt(Dot(x, x)); }
        public static float Length(Float4 x) { return MathF.Sqrt(Dot(x, x)); }
        public static float Distance(float x, float y) { return Length(x - y); }
        public static float Distance(Float2 x, Float2 y) { return Length(x - y); }
        public static float Distance(Float3 x, Float3 y) { return Length(x - y); }
        public static float Distance(Float4 x, Float4 y) { return Length(x - y); }
        public static float Dot(float x, float y) { return x * y; }
        public static float Dot(Float2 x, Float2 y) { return x.X * y.X + x.Y * y.Y; }
        public static float Dot(Float3 x, Float3 y) { return x.X * y.X + x.Y * y.Y + x.Z * y.Z; }
        public static float Dot(Float4 x, Float4 y) { return x.X * y.X + x.Y * y.Y + x.Z * y.Z + x.W * y.W; }
        public static int Dot(Int2 x, Int2 y) { return x.X * y.X + x.Y * y.Y; }
        public static int Dot(Int3 x, Int3 y) { return x.X * y.X + x.Y * y.Y + x.Z * y.Z; }
        public static int Dot(Int4 x, Int4 y) { return x.X * y.X + x.Y * y.Y + x.Z * y.Z + x.W * y.W; }
        public static bool All(float x) { return x != 0f; }
        public static bool Any(float x) { return x != 0f; }
        public static bool All(Float2 x) { return x.X != 0f && x.Y != 0f; }
        public static bool Any(Float2 x) { return x.X != 0f || x.Y != 0f; }
        public static bool All(Float3 x) { return x.X != 0f && x.Y != 0f && x.Z != 0f; }
        public static bool Any(Float3 x) { return x.X != 0f || x.Y != 0f || x.Z != 0f; }
        public static bool All(Float4 x) { return x.X != 0f && x.Y != 0f && x.Z != 0f && x.W != 0f; }
        public static bool Any(Float4 x) { return x.X != 0f || x.Y != 0f || x.Z != 0f || x.W != 0f; }
        public static bool All(int x) { return x != 0; }
        public static bool Any(int x) { return x != 0; }
        public static bool All(Int2 x) { return x.X != 0 && x.Y != 0; }
        public static bool Any(Int2 x) { return x.X != 0 || x.Y != 0; }
        public static bool All(Int3 x) { return x.X != 0 && x.Y != 0 && x.Z != 0; }
        public static bool Any(Int3 x) { return x.X != 0 || x.Y != 0 || x.Z != 0; }
        public static bool All(Int4 x) { return x.X != 0 && x.Y != 0 && x.Z != 0 && x.W != 0; }
        public static bool Any(Int4 x) { return x.X != 0 || x.Y != 0 || x.Z != 0 || x.W != 0; }
        public static bool All(bool x) { return x; }
        public static bool Any(bool x) { return x; }
        public static bool All(Bool2 x) { return x.X && x.Y; }
        public static bool Any(Bool2 x) { return x.X || x.Y; }
        public static bool All(Bool3 x) { return x.X && x.Y && x.Z; }
        public static bool Any(Bool3 x) { return x.X || x.Y || x.Z; }
        public static bool All(Bool4 x) { return x.X && x.Y && x.Z && x.W; }
        public static bool Any(Bool4 x) { return x.X || x.Y || x.Z || x.W; }
        public static bool IsNan(float x) { return float.IsNaN(x); }
        public static bool IsInf(float x) { return float.IsInfinity(x); }
        public static Bool2 IsNan(Float2 x) { return new Bool2(float.IsNaN(x.X), float.IsNaN(x.Y)); }
        public static Bool2 IsInf(Float2 x) { return new Bool2(float.IsInfinity(x.X), float.IsInfinity(x.Y)); }
        public static Bool3 IsNan(Float3 x) { return new Bool3(float.IsNaN(x.X), float.IsNaN(x.Y), float.IsNaN(x.Z)); }
        public static Bool3 IsInf(Float3 x) { return new Bool3(float.IsInfinity(x.X), float.IsInfinity(x.Y), float.IsInfinity(x.Z)); }
        public static Bool4 IsNan(Float4 x) { return new Bool4(float.IsNaN(x.X), float.IsNaN(x.Y), float.IsNaN(x.Z), float.IsNaN(x.W)); }
        public static Bool4 IsInf(Float4 x) { return new Bool4(float.IsInfinity(x.X), float.IsInfinity(x.Y), float.IsInfinity(x.Z), float.IsInfinity(x.W)); }
        public static void Clip(float x) { throw new NotSupportedException("Shader.Clip cannot run on the CPU."); }
        public static void Clip(Float2 x) { throw new NotSupportedException("Shader.Clip cannot run on the CPU."); }
        public static void Clip(Float3 x) { throw new NotSupportedException("Shader.Clip cannot run on the CPU."); }
        public static void Clip(Float4 x) { throw new NotSupportedException("Shader.Clip cannot run on the CPU."); }
        public static void SinCos(float x, out float s, out float c) { s = Sin(x); c = Cos(x); }
        public static void SinCos(Float2 x, out Float2 s, out Float2 c) { s = Sin(x); c = Cos(x); }
        public static void SinCos(Float3 x, out Float3 s, out Float3 c) { s = Sin(x); c = Cos(x); }
        public static void SinCos(Float4 x, out Float4 s, out Float4 c) { s = Sin(x); c = Cos(x); }
        public static float Modf(float x, out float integer) { integer = Trunc(x); return x - integer; }
        public static Float2 Modf(Float2 x, out Float2 integer) { integer = Trunc(x); return x - integer; }
        public static Float3 Modf(Float3 x, out Float3 integer) { integer = Trunc(x); return x - integer; }
        public static Float4 Modf(Float4 x, out Float4 integer) { integer = Trunc(x); return x - integer; }
        public static Float2 Mul(Float2 x, Float2x2 y) { return new Float2(x.X * y.M11 + x.Y * y.M21, x.X * y.M12 + x.Y * y.M22); }
        public static Float2 Mul(Float2x2 x, Float2 y) { return new Float2(x.M11 * y.X + x.M12 * y.Y, x.M21 * y.X + x.M22 * y.Y); }
        public static Float2x2 Mul(Float2x2 x, Float2x2 y) { return new Float2x2(x.M11 * y.M11 + x.M12 * y.M21, x.M11 * y.M12 + x.M12 * y.M22, x.M21 * y.M11 + x.M22 * y.M21, x.M21 * y.M12 + x.M22 * y.M22); }
        public static Float2x3 Mul(Float2x2 x, Float2x3 y) { return new Float2x3(x.M11 * y.M11 + x.M12 * y.M21, x.M11 * y.M12 + x.M12 * y.M22, x.M11 * y.M13 + x.M12 * y.M23, x.M21 * y.M11 + x.M22 * y.M21, x.M21 * y.M12 + x.M22 * y.M22, x.M21 * y.M13 + x.M22 * y.M23); }
        public static Float2x4 Mul(Float2x2 x, Float2x4 y) { return new Float2x4(x.M11 * y.M11 + x.M12 * y.M21, x.M11 * y.M12 + x.M12 * y.M22, x.M11 * y.M13 + x.M12 * y.M23, x.M11 * y.M14 + x.M12 * y.M24, x.M21 * y.M11 + x.M22 * y.M21, x.M21 * y.M12 + x.M22 * y.M22, x.M21 * y.M13 + x.M22 * y.M23, x.M21 * y.M14 + x.M22 * y.M24); }
        public static Float2x2 Transpose(Float2x2 x) { return new Float2x2(x.M11, x.M21, x.M12, x.M22); }
        public static float Determinant(Float2x2 x) { return x.M11 * x.M22 - x.M12 * x.M21; }
        public static Float3 Mul(Float2 x, Float2x3 y) { return new Float3(x.X * y.M11 + x.Y * y.M21, x.X * y.M12 + x.Y * y.M22, x.X * y.M13 + x.Y * y.M23); }
        public static Float2 Mul(Float2x3 x, Float3 y) { return new Float2(x.M11 * y.X + x.M12 * y.Y + x.M13 * y.Z, x.M21 * y.X + x.M22 * y.Y + x.M23 * y.Z); }
        public static Float2x2 Mul(Float2x3 x, Float3x2 y) { return new Float2x2(x.M11 * y.M11 + x.M12 * y.M21 + x.M13 * y.M31, x.M11 * y.M12 + x.M12 * y.M22 + x.M13 * y.M32, x.M21 * y.M11 + x.M22 * y.M21 + x.M23 * y.M31, x.M21 * y.M12 + x.M22 * y.M22 + x.M23 * y.M32); }
        public static Float2x3 Mul(Float2x3 x, Float3x3 y) { return new Float2x3(x.M11 * y.M11 + x.M12 * y.M21 + x.M13 * y.M31, x.M11 * y.M12 + x.M12 * y.M22 + x.M13 * y.M32, x.M11 * y.M13 + x.M12 * y.M23 + x.M13 * y.M33, x.M21 * y.M11 + x.M22 * y.M21 + x.M23 * y.M31, x.M21 * y.M12 + x.M22 * y.M22 + x.M23 * y.M32, x.M21 * y.M13 + x.M22 * y.M23 + x.M23 * y.M33); }
        public static Float2x4 Mul(Float2x3 x, Float3x4 y) { return new Float2x4(x.M11 * y.M11 + x.M12 * y.M21 + x.M13 * y.M31, x.M11 * y.M12 + x.M12 * y.M22 + x.M13 * y.M32, x.M11 * y.M13 + x.M12 * y.M23 + x.M13 * y.M33, x.M11 * y.M14 + x.M12 * y.M24 + x.M13 * y.M34, x.M21 * y.M11 + x.M22 * y.M21 + x.M23 * y.M31, x.M21 * y.M12 + x.M22 * y.M22 + x.M23 * y.M32, x.M21 * y.M13 + x.M22 * y.M23 + x.M23 * y.M33, x.M21 * y.M14 + x.M22 * y.M24 + x.M23 * y.M34); }
        public static Float3x2 Transpose(Float2x3 x) { return new Float3x2(x.M11, x.M21, x.M12, x.M22, x.M13, x.M23); }
        public static Float4 Mul(Float2 x, Float2x4 y) { return new Float4(x.X * y.M11 + x.Y * y.M21, x.X * y.M12 + x.Y * y.M22, x.X * y.M13 + x.Y * y.M23, x.X * y.M14 + x.Y * y.M24); }
        public static Float2 Mul(Float2x4 x, Float4 y) { return new Float2(x.M11 * y.X + x.M12 * y.Y + x.M13 * y.Z + x.M14 * y.W, x.M21 * y.X + x.M22 * y.Y + x.M23 * y.Z + x.M24 * y.W); }
        public static Float2x2 Mul(Float2x4 x, Float4x2 y) { return new Float2x2(x.M11 * y.M11 + x.M12 * y.M21 + x.M13 * y.M31 + x.M14 * y.M41, x.M11 * y.M12 + x.M12 * y.M22 + x.M13 * y.M32 + x.M14 * y.M42, x.M21 * y.M11 + x.M22 * y.M21 + x.M23 * y.M31 + x.M24 * y.M41, x.M21 * y.M12 + x.M22 * y.M22 + x.M23 * y.M32 + x.M24 * y.M42); }
        public static Float2x3 Mul(Float2x4 x, Float4x3 y) { return new Float2x3(x.M11 * y.M11 + x.M12 * y.M21 + x.M13 * y.M31 + x.M14 * y.M41, x.M11 * y.M12 + x.M12 * y.M22 + x.M13 * y.M32 + x.M14 * y.M42, x.M11 * y.M13 + x.M12 * y.M23 + x.M13 * y.M33 + x.M14 * y.M43, x.M21 * y.M11 + x.M22 * y.M21 + x.M23 * y.M31 + x.M24 * y.M41, x.M21 * y.M12 + x.M22 * y.M22 + x.M23 * y.M32 + x.M24 * y.M42, x.M21 * y.M13 + x.M22 * y.M23 + x.M23 * y.M33 + x.M24 * y.M43); }
        public static Float2x4 Mul(Float2x4 x, Float4x4 y) { return new Float2x4(x.M11 * y.M11 + x.M12 * y.M21 + x.M13 * y.M31 + x.M14 * y.M41, x.M11 * y.M12 + x.M12 * y.M22 + x.M13 * y.M32 + x.M14 * y.M42, x.M11 * y.M13 + x.M12 * y.M23 + x.M13 * y.M33 + x.M14 * y.M43, x.M11 * y.M14 + x.M12 * y.M24 + x.M13 * y.M34 + x.M14 * y.M44, x.M21 * y.M11 + x.M22 * y.M21 + x.M23 * y.M31 + x.M24 * y.M41, x.M21 * y.M12 + x.M22 * y.M22 + x.M23 * y.M32 + x.M24 * y.M42, x.M21 * y.M13 + x.M22 * y.M23 + x.M23 * y.M33 + x.M24 * y.M43, x.M21 * y.M14 + x.M22 * y.M24 + x.M23 * y.M34 + x.M24 * y.M44); }
        public static Float4x2 Transpose(Float2x4 x) { return new Float4x2(x.M11, x.M21, x.M12, x.M22, x.M13, x.M23, x.M14, x.M24); }
        public static Float2 Mul(Float3 x, Float3x2 y) { return new Float2(x.X * y.M11 + x.Y * y.M21 + x.Z * y.M31, x.X * y.M12 + x.Y * y.M22 + x.Z * y.M32); }
        public static Float3 Mul(Float3x2 x, Float2 y) { return new Float3(x.M11 * y.X + x.M12 * y.Y, x.M21 * y.X + x.M22 * y.Y, x.M31 * y.X + x.M32 * y.Y); }
        public static Float3x2 Mul(Float3x2 x, Float2x2 y) { return new Float3x2(x.M11 * y.M11 + x.M12 * y.M21, x.M11 * y.M12 + x.M12 * y.M22, x.M21 * y.M11 + x.M22 * y.M21, x.M21 * y.M12 + x.M22 * y.M22, x.M31 * y.M11 + x.M32 * y.M21, x.M31 * y.M12 + x.M32 * y.M22); }
        public static Float3x3 Mul(Float3x2 x, Float2x3 y) { return new Float3x3(x.M11 * y.M11 + x.M12 * y.M21, x.M11 * y.M12 + x.M12 * y.M22, x.M11 * y.M13 + x.M12 * y.M23, x.M21 * y.M11 + x.M22 * y.M21, x.M21 * y.M12 + x.M22 * y.M22, x.M21 * y.M13 + x.M22 * y.M23, x.M31 * y.M11 + x.M32 * y.M21, x.M31 * y.M12 + x.M32 * y.M22, x.M31 * y.M13 + x.M32 * y.M23); }
        public static Float3x4 Mul(Float3x2 x, Float2x4 y) { return new Float3x4(x.M11 * y.M11 + x.M12 * y.M21, x.M11 * y.M12 + x.M12 * y.M22, x.M11 * y.M13 + x.M12 * y.M23, x.M11 * y.M14 + x.M12 * y.M24, x.M21 * y.M11 + x.M22 * y.M21, x.M21 * y.M12 + x.M22 * y.M22, x.M21 * y.M13 + x.M22 * y.M23, x.M21 * y.M14 + x.M22 * y.M24, x.M31 * y.M11 + x.M32 * y.M21, x.M31 * y.M12 + x.M32 * y.M22, x.M31 * y.M13 + x.M32 * y.M23, x.M31 * y.M14 + x.M32 * y.M24); }
        public static Float2x3 Transpose(Float3x2 x) { return new Float2x3(x.M11, x.M21, x.M31, x.M12, x.M22, x.M32); }
        public static Float3 Mul(Float3 x, Float3x3 y) { return new Float3(x.X * y.M11 + x.Y * y.M21 + x.Z * y.M31, x.X * y.M12 + x.Y * y.M22 + x.Z * y.M32, x.X * y.M13 + x.Y * y.M23 + x.Z * y.M33); }
        public static Float3 Mul(Float3x3 x, Float3 y) { return new Float3(x.M11 * y.X + x.M12 * y.Y + x.M13 * y.Z, x.M21 * y.X + x.M22 * y.Y + x.M23 * y.Z, x.M31 * y.X + x.M32 * y.Y + x.M33 * y.Z); }
        public static Float3x2 Mul(Float3x3 x, Float3x2 y) { return new Float3x2(x.M11 * y.M11 + x.M12 * y.M21 + x.M13 * y.M31, x.M11 * y.M12 + x.M12 * y.M22 + x.M13 * y.M32, x.M21 * y.M11 + x.M22 * y.M21 + x.M23 * y.M31, x.M21 * y.M12 + x.M22 * y.M22 + x.M23 * y.M32, x.M31 * y.M11 + x.M32 * y.M21 + x.M33 * y.M31, x.M31 * y.M12 + x.M32 * y.M22 + x.M33 * y.M32); }
        public static Float3x3 Mul(Float3x3 x, Float3x3 y) { return new Float3x3(x.M11 * y.M11 + x.M12 * y.M21 + x.M13 * y.M31, x.M11 * y.M12 + x.M12 * y.M22 + x.M13 * y.M32, x.M11 * y.M13 + x.M12 * y.M23 + x.M13 * y.M33, x.M21 * y.M11 + x.M22 * y.M21 + x.M23 * y.M31, x.M21 * y.M12 + x.M22 * y.M22 + x.M23 * y.M32, x.M21 * y.M13 + x.M22 * y.M23 + x.M23 * y.M33, x.M31 * y.M11 + x.M32 * y.M21 + x.M33 * y.M31, x.M31 * y.M12 + x.M32 * y.M22 + x.M33 * y.M32, x.M31 * y.M13 + x.M32 * y.M23 + x.M33 * y.M33); }
        public static Float3x4 Mul(Float3x3 x, Float3x4 y) { return new Float3x4(x.M11 * y.M11 + x.M12 * y.M21 + x.M13 * y.M31, x.M11 * y.M12 + x.M12 * y.M22 + x.M13 * y.M32, x.M11 * y.M13 + x.M12 * y.M23 + x.M13 * y.M33, x.M11 * y.M14 + x.M12 * y.M24 + x.M13 * y.M34, x.M21 * y.M11 + x.M22 * y.M21 + x.M23 * y.M31, x.M21 * y.M12 + x.M22 * y.M22 + x.M23 * y.M32, x.M21 * y.M13 + x.M22 * y.M23 + x.M23 * y.M33, x.M21 * y.M14 + x.M22 * y.M24 + x.M23 * y.M34, x.M31 * y.M11 + x.M32 * y.M21 + x.M33 * y.M31, x.M31 * y.M12 + x.M32 * y.M22 + x.M33 * y.M32, x.M31 * y.M13 + x.M32 * y.M23 + x.M33 * y.M33, x.M31 * y.M14 + x.M32 * y.M24 + x.M33 * y.M34); }
        public static Float3x3 Transpose(Float3x3 x) { return new Float3x3(x.M11, x.M21, x.M31, x.M12, x.M22, x.M32, x.M13, x.M23, x.M33); }
        public static float Determinant(Float3x3 x) { return x.M11 * (x.M22 * x.M33 - x.M23 * x.M32) - x.M12 * (x.M21 * x.M33 - x.M23 * x.M31) + x.M13 * (x.M21 * x.M32 - x.M22 * x.M31); }
        public static Float4 Mul(Float3 x, Float3x4 y) { return new Float4(x.X * y.M11 + x.Y * y.M21 + x.Z * y.M31, x.X * y.M12 + x.Y * y.M22 + x.Z * y.M32, x.X * y.M13 + x.Y * y.M23 + x.Z * y.M33, x.X * y.M14 + x.Y * y.M24 + x.Z * y.M34); }
        public static Float3 Mul(Float3x4 x, Float4 y) { return new Float3(x.M11 * y.X + x.M12 * y.Y + x.M13 * y.Z + x.M14 * y.W, x.M21 * y.X + x.M22 * y.Y + x.M23 * y.Z + x.M24 * y.W, x.M31 * y.X + x.M32 * y.Y + x.M33 * y.Z + x.M34 * y.W); }
        public static Float3x2 Mul(Float3x4 x, Float4x2 y) { return new Float3x2(x.M11 * y.M11 + x.M12 * y.M21 + x.M13 * y.M31 + x.M14 * y.M41, x.M11 * y.M12 + x.M12 * y.M22 + x.M13 * y.M32 + x.M14 * y.M42, x.M21 * y.M11 + x.M22 * y.M21 + x.M23 * y.M31 + x.M24 * y.M41, x.M21 * y.M12 + x.M22 * y.M22 + x.M23 * y.M32 + x.M24 * y.M42, x.M31 * y.M11 + x.M32 * y.M21 + x.M33 * y.M31 + x.M34 * y.M41, x.M31 * y.M12 + x.M32 * y.M22 + x.M33 * y.M32 + x.M34 * y.M42); }
        public static Float3x3 Mul(Float3x4 x, Float4x3 y) { return new Float3x3(x.M11 * y.M11 + x.M12 * y.M21 + x.M13 * y.M31 + x.M14 * y.M41, x.M11 * y.M12 + x.M12 * y.M22 + x.M13 * y.M32 + x.M14 * y.M42, x.M11 * y.M13 + x.M12 * y.M23 + x.M13 * y.M33 + x.M14 * y.M43, x.M21 * y.M11 + x.M22 * y.M21 + x.M23 * y.M31 + x.M24 * y.M41, x.M21 * y.M12 + x.M22 * y.M22 + x.M23 * y.M32 + x.M24 * y.M42, x.M21 * y.M13 + x.M22 * y.M23 + x.M23 * y.M33 + x.M24 * y.M43, x.M31 * y.M11 + x.M32 * y.M21 + x.M33 * y.M31 + x.M34 * y.M41, x.M31 * y.M12 + x.M32 * y.M22 + x.M33 * y.M32 + x.M34 * y.M42, x.M31 * y.M13 + x.M32 * y.M23 + x.M33 * y.M33 + x.M34 * y.M43); }
        public static Float3x4 Mul(Float3x4 x, Float4x4 y) { return new Float3x4(x.M11 * y.M11 + x.M12 * y.M21 + x.M13 * y.M31 + x.M14 * y.M41, x.M11 * y.M12 + x.M12 * y.M22 + x.M13 * y.M32 + x.M14 * y.M42, x.M11 * y.M13 + x.M12 * y.M23 + x.M13 * y.M33 + x.M14 * y.M43, x.M11 * y.M14 + x.M12 * y.M24 + x.M13 * y.M34 + x.M14 * y.M44, x.M21 * y.M11 + x.M22 * y.M21 + x.M23 * y.M31 + x.M24 * y.M41, x.M21 * y.M12 + x.M22 * y.M22 + x.M23 * y.M32 + x.M24 * y.M42, x.M21 * y.M13 + x.M22 * y.M23 + x.M23 * y.M33 + x.M24 * y.M43, x.M21 * y.M14 + x.M22 * y.M24 + x.M23 * y.M34 + x.M24 * y.M44, x.M31 * y.M11 + x.M32 * y.M21 + x.M33 * y.M31 + x.M34 * y.M41, x.M31 * y.M12 + x.M32 * y.M22 + x.M33 * y.M32 + x.M34 * y.M42, x.M31 * y.M13 + x.M32 * y.M23 + x.M33 * y.M33 + x.M34 * y.M43, x.M31 * y.M14 + x.M32 * y.M24 + x.M33 * y.M34 + x.M34 * y.M44); }
        public static Float4x3 Transpose(Float3x4 x) { return new Float4x3(x.M11, x.M21, x.M31, x.M12, x.M22, x.M32, x.M13, x.M23, x.M33, x.M14, x.M24, x.M34); }
        public static Float2 Mul(Float4 x, Float4x2 y) { return new Float2(x.X * y.M11 + x.Y * y.M21 + x.Z * y.M31 + x.W * y.M41, x.X * y.M12 + x.Y * y.M22 + x.Z * y.M32 + x.W * y.M42); }
        public static Float4 Mul(Float4x2 x, Float2 y) { return new Float4(x.M11 * y.X + x.M12 * y.Y, x.M21 * y.X + x.M22 * y.Y, x.M31 * y.X + x.M32 * y.Y, x.M41 * y.X + x.M42 * y.Y); }
        public static Float4x2 Mul(Float4x2 x, Float2x2 y) { return new Float4x2(x.M11 * y.M11 + x.M12 * y.M21, x.M11 * y.M12 + x.M12 * y.M22, x.M21 * y.M11 + x.M22 * y.M21, x.M21 * y.M12 + x.M22 * y.M22, x.M31 * y.M11 + x.M32 * y.M21, x.M31 * y.M12 + x.M32 * y.M22, x.M41 * y.M11 + x.M42 * y.M21, x.M41 * y.M12 + x.M42 * y.M22); }
        public static Float4x3 Mul(Float4x2 x, Float2x3 y) { return new Float4x3(x.M11 * y.M11 + x.M12 * y.M21, x.M11 * y.M12 + x.M12 * y.M22, x.M11 * y.M13 + x.M12 * y.M23, x.M21 * y.M11 + x.M22 * y.M21, x.M21 * y.M12 + x.M22 * y.M22, x.M21 * y.M13 + x.M22 * y.M23, x.M31 * y.M11 + x.M32 * y.M21, x.M31 * y.M12 + x.M32 * y.M22, x.M31 * y.M13 + x.M32 * y.M23, x.M41 * y.M11 + x.M42 * y.M21, x.M41 * y.M12 + x.M42 * y.M22, x.M41 * y.M13 + x.M42 * y.M23); }
        public static Float4x4 Mul(Float4x2 x, Float2x4 y) { return new Float4x4(x.M11 * y.M11 + x.M12 * y.M21, x.M11 * y.M12 + x.M12 * y.M22, x.M11 * y.M13 + x.M12 * y.M23, x.M11 * y.M14 + x.M12 * y.M24, x.M21 * y.M11 + x.M22 * y.M21, x.M21 * y.M12 + x.M22 * y.M22, x.M21 * y.M13 + x.M22 * y.M23, x.M21 * y.M14 + x.M22 * y.M24, x.M31 * y.M11 + x.M32 * y.M21, x.M31 * y.M12 + x.M32 * y.M22, x.M31 * y.M13 + x.M32 * y.M23, x.M31 * y.M14 + x.M32 * y.M24, x.M41 * y.M11 + x.M42 * y.M21, x.M41 * y.M12 + x.M42 * y.M22, x.M41 * y.M13 + x.M42 * y.M23, x.M41 * y.M14 + x.M42 * y.M24); }
        public static Float2x4 Transpose(Float4x2 x) { return new Float2x4(x.M11, x.M21, x.M31, x.M41, x.M12, x.M22, x.M32, x.M42); }
        public static Float3 Mul(Float4 x, Float4x3 y) { return new Float3(x.X * y.M11 + x.Y * y.M21 + x.Z * y.M31 + x.W * y.M41, x.X * y.M12 + x.Y * y.M22 + x.Z * y.M32 + x.W * y.M42, x.X * y.M13 + x.Y * y.M23 + x.Z * y.M33 + x.W * y.M43); }
        public static Float4 Mul(Float4x3 x, Float3 y) { return new Float4(x.M11 * y.X + x.M12 * y.Y + x.M13 * y.Z, x.M21 * y.X + x.M22 * y.Y + x.M23 * y.Z, x.M31 * y.X + x.M32 * y.Y + x.M33 * y.Z, x.M41 * y.X + x.M42 * y.Y + x.M43 * y.Z); }
        public static Float4x2 Mul(Float4x3 x, Float3x2 y) { return new Float4x2(x.M11 * y.M11 + x.M12 * y.M21 + x.M13 * y.M31, x.M11 * y.M12 + x.M12 * y.M22 + x.M13 * y.M32, x.M21 * y.M11 + x.M22 * y.M21 + x.M23 * y.M31, x.M21 * y.M12 + x.M22 * y.M22 + x.M23 * y.M32, x.M31 * y.M11 + x.M32 * y.M21 + x.M33 * y.M31, x.M31 * y.M12 + x.M32 * y.M22 + x.M33 * y.M32, x.M41 * y.M11 + x.M42 * y.M21 + x.M43 * y.M31, x.M41 * y.M12 + x.M42 * y.M22 + x.M43 * y.M32); }
        public static Float4x3 Mul(Float4x3 x, Float3x3 y) { return new Float4x3(x.M11 * y.M11 + x.M12 * y.M21 + x.M13 * y.M31, x.M11 * y.M12 + x.M12 * y.M22 + x.M13 * y.M32, x.M11 * y.M13 + x.M12 * y.M23 + x.M13 * y.M33, x.M21 * y.M11 + x.M22 * y.M21 + x.M23 * y.M31, x.M21 * y.M12 + x.M22 * y.M22 + x.M23 * y.M32, x.M21 * y.M13 + x.M22 * y.M23 + x.M23 * y.M33, x.M31 * y.M11 + x.M32 * y.M21 + x.M33 * y.M31, x.M31 * y.M12 + x.M32 * y.M22 + x.M33 * y.M32, x.M31 * y.M13 + x.M32 * y.M23 + x.M33 * y.M33, x.M41 * y.M11 + x.M42 * y.M21 + x.M43 * y.M31, x.M41 * y.M12 + x.M42 * y.M22 + x.M43 * y.M32, x.M41 * y.M13 + x.M42 * y.M23 + x.M43 * y.M33); }
        public static Float4x4 Mul(Float4x3 x, Float3x4 y) { return new Float4x4(x.M11 * y.M11 + x.M12 * y.M21 + x.M13 * y.M31, x.M11 * y.M12 + x.M12 * y.M22 + x.M13 * y.M32, x.M11 * y.M13 + x.M12 * y.M23 + x.M13 * y.M33, x.M11 * y.M14 + x.M12 * y.M24 + x.M13 * y.M34, x.M21 * y.M11 + x.M22 * y.M21 + x.M23 * y.M31, x.M21 * y.M12 + x.M22 * y.M22 + x.M23 * y.M32, x.M21 * y.M13 + x.M22 * y.M23 + x.M23 * y.M33, x.M21 * y.M14 + x.M22 * y.M24 + x.M23 * y.M34, x.M31 * y.M11 + x.M32 * y.M21 + x.M33 * y.M31, x.M31 * y.M12 + x.M32 * y.M22 + x.M33 * y.M32, x.M31 * y.M13 + x.M32 * y.M23 + x.M33 * y.M33, x.M31 * y.M14 + x.M32 * y.M24 + x.M33 * y.M34, x.M41 * y.M11 + x.M42 * y.M21 + x.M43 * y.M31, x.M41 * y.M12 + x.M42 * y.M22 + x.M43 * y.M32, x.M41 * y.M13 + x.M42 * y.M23 + x.M43 * y.M33, x.M41 * y.M14 + x.M42 * y.M24 + x.M43 * y.M34); }
        public static Float3x4 Transpose(Float4x3 x) { return new Float3x4(x.M11, x.M21, x.M31, x.M41, x.M12, x.M22, x.M32, x.M42, x.M13, x.M23, x.M33, x.M43); }
        public static Float4 Mul(Float4 x, Float4x4 y) { return new Float4(x.X * y.M11 + x.Y * y.M21 + x.Z * y.M31 + x.W * y.M41, x.X * y.M12 + x.Y * y.M22 + x.Z * y.M32 + x.W * y.M42, x.X * y.M13 + x.Y * y.M23 + x.Z * y.M33 + x.W * y.M43, x.X * y.M14 + x.Y * y.M24 + x.Z * y.M34 + x.W * y.M44); }
        public static Float4 Mul(Float4x4 x, Float4 y) { return new Float4(x.M11 * y.X + x.M12 * y.Y + x.M13 * y.Z + x.M14 * y.W, x.M21 * y.X + x.M22 * y.Y + x.M23 * y.Z + x.M24 * y.W, x.M31 * y.X + x.M32 * y.Y + x.M33 * y.Z + x.M34 * y.W, x.M41 * y.X + x.M42 * y.Y + x.M43 * y.Z + x.M44 * y.W); }
        public static Float4x2 Mul(Float4x4 x, Float4x2 y) { return new Float4x2(x.M11 * y.M11 + x.M12 * y.M21 + x.M13 * y.M31 + x.M14 * y.M41, x.M11 * y.M12 + x.M12 * y.M22 + x.M13 * y.M32 + x.M14 * y.M42, x.M21 * y.M11 + x.M22 * y.M21 + x.M23 * y.M31 + x.M24 * y.M41, x.M21 * y.M12 + x.M22 * y.M22 + x.M23 * y.M32 + x.M24 * y.M42, x.M31 * y.M11 + x.M32 * y.M21 + x.M33 * y.M31 + x.M34 * y.M41, x.M31 * y.M12 + x.M32 * y.M22 + x.M33 * y.M32 + x.M34 * y.M42, x.M41 * y.M11 + x.M42 * y.M21 + x.M43 * y.M31 + x.M44 * y.M41, x.M41 * y.M12 + x.M42 * y.M22 + x.M43 * y.M32 + x.M44 * y.M42); }
        public static Float4x3 Mul(Float4x4 x, Float4x3 y) { return new Float4x3(x.M11 * y.M11 + x.M12 * y.M21 + x.M13 * y.M31 + x.M14 * y.M41, x.M11 * y.M12 + x.M12 * y.M22 + x.M13 * y.M32 + x.M14 * y.M42, x.M11 * y.M13 + x.M12 * y.M23 + x.M13 * y.M33 + x.M14 * y.M43, x.M21 * y.M11 + x.M22 * y.M21 + x.M23 * y.M31 + x.M24 * y.M41, x.M21 * y.M12 + x.M22 * y.M22 + x.M23 * y.M32 + x.M24 * y.M42, x.M21 * y.M13 + x.M22 * y.M23 + x.M23 * y.M33 + x.M24 * y.M43, x.M31 * y.M11 + x.M32 * y.M21 + x.M33 * y.M31 + x.M34 * y.M41, x.M31 * y.M12 + x.M32 * y.M22 + x.M33 * y.M32 + x.M34 * y.M42, x.M31 * y.M13 + x.M32 * y.M23 + x.M33 * y.M33 + x.M34 * y.M43, x.M41 * y.M11 + x.M42 * y.M21 + x.M43 * y.M31 + x.M44 * y.M41, x.M41 * y.M12 + x.M42 * y.M22 + x.M43 * y.M32 + x.M44 * y.M42, x.M41 * y.M13 + x.M42 * y.M23 + x.M43 * y.M33 + x.M44 * y.M43); }
        public static Float4x4 Mul(Float4x4 x, Float4x4 y) { return new Float4x4(x.M11 * y.M11 + x.M12 * y.M21 + x.M13 * y.M31 + x.M14 * y.M41, x.M11 * y.M12 + x.M12 * y.M22 + x.M13 * y.M32 + x.M14 * y.M42, x.M11 * y.M13 + x.M12 * y.M23 + x.M13 * y.M33 + x.M14 * y.M43, x.M11 * y.M14 + x.M12 * y.M24 + x.M13 * y.M34 + x.M14 * y.M44, x.M21 * y.M11 + x.M22 * y.M21 + x.M23 * y.M31 + x.M24 * y.M41, x.M21 * y.M12 + x.M22 * y.M22 + x.M23 * y.M32 + x.M24 * y.M42, x.M21 * y.M13 + x.M22 * y.M23 + x.M23 * y.M33 + x.M24 * y.M43, x.M21 * y.M14 + x.M22 * y.M24 + x.M23 * y.M34 + x.M24 * y.M44, x.M31 * y.M11 + x.M32 * y.M21 + x.M33 * y.M31 + x.M34 * y.M41, x.M31 * y.M12 + x.M32 * y.M22 + x.M33 * y.M32 + x.M34 * y.M42, x.M31 * y.M13 + x.M32 * y.M23 + x.M33 * y.M33 + x.M34 * y.M43, x.M31 * y.M14 + x.M32 * y.M24 + x.M33 * y.M34 + x.M34 * y.M44, x.M41 * y.M11 + x.M42 * y.M21 + x.M43 * y.M31 + x.M44 * y.M41, x.M41 * y.M12 + x.M42 * y.M22 + x.M43 * y.M32 + x.M44 * y.M42, x.M41 * y.M13 + x.M42 * y.M23 + x.M43 * y.M33 + x.M44 * y.M43, x.M41 * y.M14 + x.M42 * y.M24 + x.M43 * y.M34 + x.M44 * y.M44); }
        public static Float4x4 Transpose(Float4x4 x) { return new Float4x4(x.M11, x.M21, x.M31, x.M41, x.M12, x.M22, x.M32, x.M42, x.M13, x.M23, x.M33, x.M43, x.M14, x.M24, x.M34, x.M44); }
        public static float Determinant(Float4x4 x) { return x.M11 * (x.M22 * (x.M33 * x.M44 - x.M34 * x.M43) - x.M23 * (x.M32 * x.M44 - x.M34 * x.M42) + x.M24 * (x.M32 * x.M43 - x.M33 * x.M42)) - x.M12 * (x.M21 * (x.M33 * x.M44 - x.M34 * x.M43) - x.M23 * (x.M31 * x.M44 - x.M34 * x.M41) + x.M24 * (x.M31 * x.M43 - x.M33 * x.M41)) + x.M13 * (x.M21 * (x.M32 * x.M44 - x.M34 * x.M42) - x.M22 * (x.M31 * x.M44 - x.M34 * x.M41) + x.M24 * (x.M31 * x.M42 - x.M32 * x.M41)) - x.M14 * (x.M21 * (x.M32 * x.M43 - x.M33 * x.M42) - x.M22 * (x.M31 * x.M43 - x.M33 * x.M41) + x.M23 * (x.M31 * x.M42 - x.M32 * x.M41)); }
        public static float AsFloat(int x) { return BitConverter.Int32BitsToSingle(x); }
        public static float AsFloat(uint x) { return BitConverter.UInt32BitsToSingle(x); }
        public static int AsInt(float x) { return BitConverter.SingleToInt32Bits(x); }
        public static int AsInt(uint x) { return unchecked((int)x); }
        public static uint AsUInt(float x) { return BitConverter.SingleToUInt32Bits(x); }
        public static uint AsUInt(int x) { return unchecked((uint)x); }
        public static Float2 AsFloat(Int2 x) { return new Float2(BitConverter.Int32BitsToSingle(x.X), BitConverter.Int32BitsToSingle(x.Y)); }
        public static Float2 AsFloat(UInt2 x) { return new Float2(BitConverter.UInt32BitsToSingle(x.X), BitConverter.UInt32BitsToSingle(x.Y)); }
        public static Int2 AsInt(Float2 x) { return new Int2(BitConverter.SingleToInt32Bits(x.X), BitConverter.SingleToInt32Bits(x.Y)); }
        public static Int2 AsInt(UInt2 x) { return new Int2(unchecked((int)x.X), unchecked((int)x.Y)); }
        public static UInt2 AsUInt(Float2 x) { return new UInt2(BitConverter.SingleToUInt32Bits(x.X), BitConverter.SingleToUInt32Bits(x.Y)); }
        public static UInt2 AsUInt(Int2 x) { return new UInt2(unchecked((uint)x.X), unchecked((uint)x.Y)); }
        public static Float3 AsFloat(Int3 x) { return new Float3(BitConverter.Int32BitsToSingle(x.X), BitConverter.Int32BitsToSingle(x.Y), BitConverter.Int32BitsToSingle(x.Z)); }
        public static Float3 AsFloat(UInt3 x) { return new Float3(BitConverter.UInt32BitsToSingle(x.X), BitConverter.UInt32BitsToSingle(x.Y), BitConverter.UInt32BitsToSingle(x.Z)); }
        public static Int3 AsInt(Float3 x) { return new Int3(BitConverter.SingleToInt32Bits(x.X), BitConverter.SingleToInt32Bits(x.Y), BitConverter.SingleToInt32Bits(x.Z)); }
        public static Int3 AsInt(UInt3 x) { return new Int3(unchecked((int)x.X), unchecked((int)x.Y), unchecked((int)x.Z)); }
        public static UInt3 AsUInt(Float3 x) { return new UInt3(BitConverter.SingleToUInt32Bits(x.X), BitConverter.SingleToUInt32Bits(x.Y), BitConverter.SingleToUInt32Bits(x.Z)); }
        public static UInt3 AsUInt(Int3 x) { return new UInt3(unchecked((uint)x.X), unchecked((uint)x.Y), unchecked((uint)x.Z)); }
        public static Float4 AsFloat(Int4 x) { return new Float4(BitConverter.Int32BitsToSingle(x.X), BitConverter.Int32BitsToSingle(x.Y), BitConverter.Int32BitsToSingle(x.Z), BitConverter.Int32BitsToSingle(x.W)); }
        public static Float4 AsFloat(UInt4 x) { return new Float4(BitConverter.UInt32BitsToSingle(x.X), BitConverter.UInt32BitsToSingle(x.Y), BitConverter.UInt32BitsToSingle(x.Z), BitConverter.UInt32BitsToSingle(x.W)); }
        public static Int4 AsInt(Float4 x) { return new Int4(BitConverter.SingleToInt32Bits(x.X), BitConverter.SingleToInt32Bits(x.Y), BitConverter.SingleToInt32Bits(x.Z), BitConverter.SingleToInt32Bits(x.W)); }
        public static Int4 AsInt(UInt4 x) { return new Int4(unchecked((int)x.X), unchecked((int)x.Y), unchecked((int)x.Z), unchecked((int)x.W)); }
        public static UInt4 AsUInt(Float4 x) { return new UInt4(BitConverter.SingleToUInt32Bits(x.X), BitConverter.SingleToUInt32Bits(x.Y), BitConverter.SingleToUInt32Bits(x.Z), BitConverter.SingleToUInt32Bits(x.W)); }
        public static UInt4 AsUInt(Int4 x) { return new UInt4(unchecked((uint)x.X), unchecked((uint)x.Y), unchecked((uint)x.Z), unchecked((uint)x.W)); }
        public static uint CountBits(uint x) { return (uint)System.Numerics.BitOperations.PopCount(x); }
        public static uint ReverseBits(uint x) { throw new NotSupportedException("Shader.ReverseBits cannot run on the CPU."); }
        public static uint FirstBitHigh(uint x) { throw new NotSupportedException("Shader.FirstBitHigh cannot run on the CPU."); }
        public static uint FirstBitLow(uint x) { throw new NotSupportedException("Shader.FirstBitLow cannot run on the CPU."); }
        public static UInt2 CountBits(UInt2 x) { return new UInt2((uint)System.Numerics.BitOperations.PopCount(x.X), (uint)System.Numerics.BitOperations.PopCount(x.Y)); }
        public static UInt2 ReverseBits(UInt2 x) { throw new NotSupportedException("Shader.ReverseBits cannot run on the CPU."); }
        public static UInt2 FirstBitHigh(UInt2 x) { throw new NotSupportedException("Shader.FirstBitHigh cannot run on the CPU."); }
        public static UInt2 FirstBitLow(UInt2 x) { throw new NotSupportedException("Shader.FirstBitLow cannot run on the CPU."); }
        public static UInt3 CountBits(UInt3 x) { return new UInt3((uint)System.Numerics.BitOperations.PopCount(x.X), (uint)System.Numerics.BitOperations.PopCount(x.Y), (uint)System.Numerics.BitOperations.PopCount(x.Z)); }
        public static UInt3 ReverseBits(UInt3 x) { throw new NotSupportedException("Shader.ReverseBits cannot run on the CPU."); }
        public static UInt3 FirstBitHigh(UInt3 x) { throw new NotSupportedException("Shader.FirstBitHigh cannot run on the CPU."); }
        public static UInt3 FirstBitLow(UInt3 x) { throw new NotSupportedException("Shader.FirstBitLow cannot run on the CPU."); }
        public static UInt4 CountBits(UInt4 x) { return new UInt4((uint)System.Numerics.BitOperations.PopCount(x.X), (uint)System.Numerics.BitOperations.PopCount(x.Y), (uint)System.Numerics.BitOperations.PopCount(x.Z), (uint)System.Numerics.BitOperations.PopCount(x.W)); }
        public static UInt4 ReverseBits(UInt4 x) { throw new NotSupportedException("Shader.ReverseBits cannot run on the CPU."); }
        public static UInt4 FirstBitHigh(UInt4 x) { throw new NotSupportedException("Shader.FirstBitHigh cannot run on the CPU."); }
        public static UInt4 FirstBitLow(UInt4 x) { throw new NotSupportedException("Shader.FirstBitLow cannot run on the CPU."); }
        public static int FirstBitHigh(int x) { throw new NotSupportedException("Shader.FirstBitHigh cannot run on the CPU."); }
        public static Int2 FirstBitHigh(Int2 x) { throw new NotSupportedException("Shader.FirstBitHigh cannot run on the CPU."); }
        public static Int3 FirstBitHigh(Int3 x) { throw new NotSupportedException("Shader.FirstBitHigh cannot run on the CPU."); }
        public static Int4 FirstBitHigh(Int4 x) { throw new NotSupportedException("Shader.FirstBitHigh cannot run on the CPU."); }
        public static long Abs(long x) { return Math.Abs(x); }
        public static int Sign(long x) { return Math.Sign(x); }
        public static long Max(long x, long y) { return Math.Max(x, y); }
        public static long Min(long x, long y) { return Math.Min(x, y); }
        public static long Clamp(long x, long min, long max) { return Math.Min(Math.Max(x, min), max); }
        public static ulong Max(ulong x, ulong y) { return Math.Max(x, y); }
        public static ulong Min(ulong x, ulong y) { return Math.Min(x, y); }
        public static ulong Clamp(ulong x, ulong min, ulong max) { return Math.Min(Math.Max(x, min), max); }

        private static float SmoothStepOf(float min, float max, float x)
        {
            float t = MathF.Min(MathF.Max((x - min) / (max - min), 0f), 1f);
            return t * t * (3f - 2f * t);
        }
#endif
    }
}

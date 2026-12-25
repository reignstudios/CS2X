// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_x86.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.X86
{
    /// <summary>SSE4.1. IsSupported is true in a build with "--simd-level x86-64-v2" and up.</summary>
    [CS2X.NativeFeature("intrinsics-x86-sse41")]
    public abstract class Sse41 : Ssse3
    {
        internal Sse41() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Sse41_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Sse41_Blend_v128i16_v128i16_u8")]
        public static extern Vector128<short> Blend(Vector128<short> left, Vector128<short> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Sse41_Blend_v128u16_v128u16_u8")]
        public static extern Vector128<ushort> Blend(Vector128<ushort> left, Vector128<ushort> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Sse41_Blend_v128f32_v128f32_u8")]
        public static extern Vector128<float> Blend(Vector128<float> left, Vector128<float> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Sse41_Blend_v128f64_v128f64_u8")]
        public static extern Vector128<double> Blend(Vector128<double> left, Vector128<double> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Sse41_BlendVariable_v128f32_v128f32_v128f32")]
        public static extern Vector128<float> BlendVariable(Vector128<float> left, Vector128<float> right, Vector128<float> mask);

        [CS2X.Native("cs2x_x86_Sse41_BlendVariable_v128f64_v128f64_v128f64")]
        public static extern Vector128<double> BlendVariable(Vector128<double> left, Vector128<double> right, Vector128<double> mask);

        [CS2X.Native("cs2x_x86_Sse41_BlendVariable_v128i8_v128i8_v128i8")]
        public static extern Vector128<sbyte> BlendVariable(Vector128<sbyte> left, Vector128<sbyte> right, Vector128<sbyte> mask);

        [CS2X.Native("cs2x_x86_Sse41_BlendVariable_v128u8_v128u8_v128u8")]
        public static extern Vector128<byte> BlendVariable(Vector128<byte> left, Vector128<byte> right, Vector128<byte> mask);

        [CS2X.Native("cs2x_x86_Sse41_BlendVariable_v128i16_v128i16_v128i16")]
        public static extern Vector128<short> BlendVariable(Vector128<short> left, Vector128<short> right, Vector128<short> mask);

        [CS2X.Native("cs2x_x86_Sse41_BlendVariable_v128u16_v128u16_v128u16")]
        public static extern Vector128<ushort> BlendVariable(Vector128<ushort> left, Vector128<ushort> right, Vector128<ushort> mask);

        [CS2X.Native("cs2x_x86_Sse41_BlendVariable_v128i32_v128i32_v128i32")]
        public static extern Vector128<int> BlendVariable(Vector128<int> left, Vector128<int> right, Vector128<int> mask);

        [CS2X.Native("cs2x_x86_Sse41_BlendVariable_v128u32_v128u32_v128u32")]
        public static extern Vector128<uint> BlendVariable(Vector128<uint> left, Vector128<uint> right, Vector128<uint> mask);

        [CS2X.Native("cs2x_x86_Sse41_BlendVariable_v128i64_v128i64_v128i64")]
        public static extern Vector128<long> BlendVariable(Vector128<long> left, Vector128<long> right, Vector128<long> mask);

        [CS2X.Native("cs2x_x86_Sse41_BlendVariable_v128u64_v128u64_v128u64")]
        public static extern Vector128<ulong> BlendVariable(Vector128<ulong> left, Vector128<ulong> right, Vector128<ulong> mask);

        [CS2X.Native("cs2x_x86_Sse41_Ceiling_v128f32")]
        public static extern Vector128<float> Ceiling(Vector128<float> value);

        [CS2X.Native("cs2x_x86_Sse41_Ceiling_v128f64")]
        public static extern Vector128<double> Ceiling(Vector128<double> value);

        [CS2X.Native("cs2x_x86_Sse41_CeilingScalar_v128f32_v128f32")]
        public static extern Vector128<float> CeilingScalar(Vector128<float> upper, Vector128<float> value);

        [CS2X.Native("cs2x_x86_Sse41_CeilingScalar_v128f64_v128f64")]
        public static extern Vector128<double> CeilingScalar(Vector128<double> upper, Vector128<double> value);

        [CS2X.Native("cs2x_x86_Sse41_Floor_v128f32")]
        public static extern Vector128<float> Floor(Vector128<float> value);

        [CS2X.Native("cs2x_x86_Sse41_Floor_v128f64")]
        public static extern Vector128<double> Floor(Vector128<double> value);

        [CS2X.Native("cs2x_x86_Sse41_FloorScalar_v128f32_v128f32")]
        public static extern Vector128<float> FloorScalar(Vector128<float> upper, Vector128<float> value);

        [CS2X.Native("cs2x_x86_Sse41_FloorScalar_v128f64_v128f64")]
        public static extern Vector128<double> FloorScalar(Vector128<double> upper, Vector128<double> value);

        [CS2X.Native("cs2x_x86_Sse41_Round_v128f32_u8")]
        internal static extern Vector128<float> Round(Vector128<float> value, [ConstantExpected] byte mode);

        [CS2X.Native("cs2x_x86_Sse41_Round_v128f64_u8")]
        internal static extern Vector128<double> Round(Vector128<double> value, [ConstantExpected] byte mode);

        [CS2X.Native("cs2x_x86_Sse41_RoundScalar_v128f32_v128f32_u8")]
        internal static extern Vector128<float> RoundScalar(Vector128<float> upper, Vector128<float> value, [ConstantExpected] byte mode);

        [CS2X.Native("cs2x_x86_Sse41_RoundScalar_v128f64_v128f64_u8")]
        internal static extern Vector128<double> RoundScalar(Vector128<double> upper, Vector128<double> value, [ConstantExpected] byte mode);

        [CS2X.Native("cs2x_x86_Sse41_CompareEqual_v128i64_v128i64")]
        public static extern Vector128<long> CompareEqual(Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_x86_Sse41_CompareEqual_v128u64_v128u64")]
        public static extern Vector128<ulong> CompareEqual(Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_x86_Sse41_ConvertToVector128Int16_v128i8")]
        public static extern Vector128<short> ConvertToVector128Int16(Vector128<sbyte> value);

        [CS2X.Native("cs2x_x86_Sse41_ConvertToVector128Int16_v128u8")]
        public static extern Vector128<short> ConvertToVector128Int16(Vector128<byte> value);

        [CS2X.Native("cs2x_x86_Sse41_ConvertToVector128Int32_v128i8")]
        public static extern Vector128<int> ConvertToVector128Int32(Vector128<sbyte> value);

        [CS2X.Native("cs2x_x86_Sse41_ConvertToVector128Int32_v128u8")]
        public static extern Vector128<int> ConvertToVector128Int32(Vector128<byte> value);

        [CS2X.Native("cs2x_x86_Sse41_ConvertToVector128Int32_v128i16")]
        public static extern Vector128<int> ConvertToVector128Int32(Vector128<short> value);

        [CS2X.Native("cs2x_x86_Sse41_ConvertToVector128Int32_v128u16")]
        public static extern Vector128<int> ConvertToVector128Int32(Vector128<ushort> value);

        [CS2X.Native("cs2x_x86_Sse41_ConvertToVector128Int64_v128i8")]
        public static extern Vector128<long> ConvertToVector128Int64(Vector128<sbyte> value);

        [CS2X.Native("cs2x_x86_Sse41_ConvertToVector128Int64_v128u8")]
        public static extern Vector128<long> ConvertToVector128Int64(Vector128<byte> value);

        [CS2X.Native("cs2x_x86_Sse41_ConvertToVector128Int64_v128i16")]
        public static extern Vector128<long> ConvertToVector128Int64(Vector128<short> value);

        [CS2X.Native("cs2x_x86_Sse41_ConvertToVector128Int64_v128u16")]
        public static extern Vector128<long> ConvertToVector128Int64(Vector128<ushort> value);

        [CS2X.Native("cs2x_x86_Sse41_ConvertToVector128Int64_v128i32")]
        public static extern Vector128<long> ConvertToVector128Int64(Vector128<int> value);

        [CS2X.Native("cs2x_x86_Sse41_ConvertToVector128Int64_v128u32")]
        public static extern Vector128<long> ConvertToVector128Int64(Vector128<uint> value);

        [CS2X.Native("cs2x_x86_Sse41_DotProduct_v128f32_v128f32_u8")]
        public static extern Vector128<float> DotProduct(Vector128<float> left, Vector128<float> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Sse41_DotProduct_v128f64_v128f64_u8")]
        public static extern Vector128<double> DotProduct(Vector128<double> left, Vector128<double> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Sse41_Extract_v128u8_u8")]
        public static extern byte Extract(Vector128<byte> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Sse41_Extract_v128i32_u8")]
        public static extern int Extract(Vector128<int> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Sse41_Extract_v128u32_u8")]
        public static extern uint Extract(Vector128<uint> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Sse41_Insert_v128i8_i8_u8")]
        public static extern Vector128<sbyte> Insert(Vector128<sbyte> value, sbyte data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Sse41_Insert_v128u8_u8_u8")]
        public static extern Vector128<byte> Insert(Vector128<byte> value, byte data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Sse41_Insert_v128i32_i32_u8")]
        public static extern Vector128<int> Insert(Vector128<int> value, int data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Sse41_Insert_v128u32_u32_u8")]
        public static extern Vector128<uint> Insert(Vector128<uint> value, uint data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Sse41_Insert_v128f32_v128f32_u8")]
        public static extern Vector128<float> Insert(Vector128<float> value, Vector128<float> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Sse41_Max_v128i8_v128i8")]
        public static extern Vector128<sbyte> Max(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_x86_Sse41_Max_v128u16_v128u16")]
        public static extern Vector128<ushort> Max(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_x86_Sse41_Max_v128i32_v128i32")]
        public static extern Vector128<int> Max(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_x86_Sse41_Max_v128u32_v128u32")]
        public static extern Vector128<uint> Max(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_x86_Sse41_Min_v128i8_v128i8")]
        public static extern Vector128<sbyte> Min(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_x86_Sse41_Min_v128u16_v128u16")]
        public static extern Vector128<ushort> Min(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_x86_Sse41_Min_v128i32_v128i32")]
        public static extern Vector128<int> Min(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_x86_Sse41_Min_v128u32_v128u32")]
        public static extern Vector128<uint> Min(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_x86_Sse41_MinHorizontal_v128u16")]
        public static extern Vector128<ushort> MinHorizontal(Vector128<ushort> value);

        [CS2X.Native("cs2x_x86_Sse41_MultipleSumAbsoluteDifferences_v128u8_v128u8_u8")]
        public static extern Vector128<ushort> MultipleSumAbsoluteDifferences(Vector128<byte> left, Vector128<byte> right, [ConstantExpected] byte mask);

        [CS2X.Native("cs2x_x86_Sse41_Multiply_v128i32_v128i32")]
        public static extern Vector128<long> Multiply(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_x86_Sse41_MultiplyLow_v128i32_v128i32")]
        public static extern Vector128<int> MultiplyLow(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_x86_Sse41_MultiplyLow_v128u32_v128u32")]
        public static extern Vector128<uint> MultiplyLow(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_x86_Sse41_PackUnsignedSaturate_v128i32_v128i32")]
        public static extern Vector128<ushort> PackUnsignedSaturate(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_x86_Sse41_TestZ_v128i8_v128i8")]
        public static extern bool TestZ(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_x86_Sse41_TestZ_v128u8_v128u8")]
        public static extern bool TestZ(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_x86_Sse41_TestZ_v128i16_v128i16")]
        public static extern bool TestZ(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Sse41_TestZ_v128u16_v128u16")]
        public static extern bool TestZ(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_x86_Sse41_TestZ_v128i32_v128i32")]
        public static extern bool TestZ(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_x86_Sse41_TestZ_v128u32_v128u32")]
        public static extern bool TestZ(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_x86_Sse41_TestZ_v128i64_v128i64")]
        public static extern bool TestZ(Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_x86_Sse41_TestZ_v128u64_v128u64")]
        public static extern bool TestZ(Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_x86_Sse41_TestC_v128i8_v128i8")]
        public static extern bool TestC(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_x86_Sse41_TestC_v128u8_v128u8")]
        public static extern bool TestC(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_x86_Sse41_TestC_v128i16_v128i16")]
        public static extern bool TestC(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Sse41_TestC_v128u16_v128u16")]
        public static extern bool TestC(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_x86_Sse41_TestC_v128i32_v128i32")]
        public static extern bool TestC(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_x86_Sse41_TestC_v128u32_v128u32")]
        public static extern bool TestC(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_x86_Sse41_TestC_v128i64_v128i64")]
        public static extern bool TestC(Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_x86_Sse41_TestC_v128u64_v128u64")]
        public static extern bool TestC(Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_x86_Sse41_TestNotZAndNotC_v128i8_v128i8")]
        public static extern bool TestNotZAndNotC(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_x86_Sse41_TestNotZAndNotC_v128u8_v128u8")]
        public static extern bool TestNotZAndNotC(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_x86_Sse41_TestNotZAndNotC_v128i16_v128i16")]
        public static extern bool TestNotZAndNotC(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Sse41_TestNotZAndNotC_v128u16_v128u16")]
        public static extern bool TestNotZAndNotC(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_x86_Sse41_TestNotZAndNotC_v128i32_v128i32")]
        public static extern bool TestNotZAndNotC(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_x86_Sse41_TestNotZAndNotC_v128u32_v128u32")]
        public static extern bool TestNotZAndNotC(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_x86_Sse41_TestNotZAndNotC_v128i64_v128i64")]
        public static extern bool TestNotZAndNotC(Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_x86_Sse41_TestNotZAndNotC_v128u64_v128u64")]
        public static extern bool TestNotZAndNotC(Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_x86_Sse41_Extract_v128f32_u8")]
        public static extern float Extract(Vector128<float> value, [ConstantExpected] byte index);

        public static Vector128<float> CeilingScalar(Vector128<float> value)
        {
            return CeilingScalar(value, value);
        }

        public static Vector128<double> CeilingScalar(Vector128<double> value)
        {
            return CeilingScalar(value, value);
        }

        public static Vector128<float> FloorScalar(Vector128<float> value)
        {
            return FloorScalar(value, value);
        }

        public static Vector128<double> FloorScalar(Vector128<double> value)
        {
            return FloorScalar(value, value);
        }

        public static Vector128<float> RoundToNearestInteger(Vector128<float> value)
        {
            return Round(value, 8);
        }

        public static Vector128<float> RoundToNearestIntegerScalar(Vector128<float> upper, Vector128<float> value)
        {
            return RoundScalar(upper, value, 8);
        }

        public static Vector128<float> RoundToNearestIntegerScalar(Vector128<float> value)
        {
            return RoundScalar(value, value, 8);
        }

        public static Vector128<double> RoundToNearestInteger(Vector128<double> value)
        {
            return Round(value, 8);
        }

        public static Vector128<double> RoundToNearestIntegerScalar(Vector128<double> upper, Vector128<double> value)
        {
            return RoundScalar(upper, value, 8);
        }

        public static Vector128<double> RoundToNearestIntegerScalar(Vector128<double> value)
        {
            return RoundScalar(value, value, 8);
        }

        public static Vector128<float> RoundToNegativeInfinity(Vector128<float> value)
        {
            return Round(value, 9);
        }

        public static Vector128<float> RoundToNegativeInfinityScalar(Vector128<float> upper, Vector128<float> value)
        {
            return RoundScalar(upper, value, 9);
        }

        public static Vector128<float> RoundToNegativeInfinityScalar(Vector128<float> value)
        {
            return RoundScalar(value, value, 9);
        }

        public static Vector128<double> RoundToNegativeInfinity(Vector128<double> value)
        {
            return Round(value, 9);
        }

        public static Vector128<double> RoundToNegativeInfinityScalar(Vector128<double> upper, Vector128<double> value)
        {
            return RoundScalar(upper, value, 9);
        }

        public static Vector128<double> RoundToNegativeInfinityScalar(Vector128<double> value)
        {
            return RoundScalar(value, value, 9);
        }

        public static Vector128<float> RoundToPositiveInfinity(Vector128<float> value)
        {
            return Round(value, 10);
        }

        public static Vector128<float> RoundToPositiveInfinityScalar(Vector128<float> upper, Vector128<float> value)
        {
            return RoundScalar(upper, value, 10);
        }

        public static Vector128<float> RoundToPositiveInfinityScalar(Vector128<float> value)
        {
            return RoundScalar(value, value, 10);
        }

        public static Vector128<double> RoundToPositiveInfinity(Vector128<double> value)
        {
            return Round(value, 10);
        }

        public static Vector128<double> RoundToPositiveInfinityScalar(Vector128<double> upper, Vector128<double> value)
        {
            return RoundScalar(upper, value, 10);
        }

        public static Vector128<double> RoundToPositiveInfinityScalar(Vector128<double> value)
        {
            return RoundScalar(value, value, 10);
        }

        public static Vector128<float> RoundToZero(Vector128<float> value)
        {
            return Round(value, 11);
        }

        public static Vector128<float> RoundToZeroScalar(Vector128<float> upper, Vector128<float> value)
        {
            return RoundScalar(upper, value, 11);
        }

        public static Vector128<float> RoundToZeroScalar(Vector128<float> value)
        {
            return RoundScalar(value, value, 11);
        }

        public static Vector128<double> RoundToZero(Vector128<double> value)
        {
            return Round(value, 11);
        }

        public static Vector128<double> RoundToZeroScalar(Vector128<double> upper, Vector128<double> value)
        {
            return RoundScalar(upper, value, 11);
        }

        public static Vector128<double> RoundToZeroScalar(Vector128<double> value)
        {
            return RoundScalar(value, value, 11);
        }

        public static Vector128<float> RoundCurrentDirection(Vector128<float> value)
        {
            return Round(value, 4);
        }

        public static Vector128<float> RoundCurrentDirectionScalar(Vector128<float> upper, Vector128<float> value)
        {
            return RoundScalar(upper, value, 4);
        }

        public static Vector128<float> RoundCurrentDirectionScalar(Vector128<float> value)
        {
            return RoundScalar(value, value, 4);
        }

        public static Vector128<double> RoundCurrentDirection(Vector128<double> value)
        {
            return Round(value, 4);
        }

        public static Vector128<double> RoundCurrentDirectionScalar(Vector128<double> upper, Vector128<double> value)
        {
            return RoundScalar(upper, value, 4);
        }

        public static Vector128<double> RoundCurrentDirectionScalar(Vector128<double> value)
        {
            return RoundScalar(value, value, 4);
        }

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-level x86-64-v2" and up.</summary>
        [CS2X.NativeFeature("intrinsics-x86-sse41")]
        public new abstract class X64 : Ssse3.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Sse41_X64_IsSupported")] get; }

            [CS2X.Native("cs2x_x86_Sse41_X64_Extract_v128i64_u8")]
            public static extern long Extract(Vector128<long> value, [ConstantExpected] byte index);

            [CS2X.Native("cs2x_x86_Sse41_X64_Extract_v128u64_u8")]
            public static extern ulong Extract(Vector128<ulong> value, [ConstantExpected] byte index);

            [CS2X.Native("cs2x_x86_Sse41_X64_Insert_v128i64_i64_u8")]
            public static extern Vector128<long> Insert(Vector128<long> value, long data, [ConstantExpected] byte index);

            [CS2X.Native("cs2x_x86_Sse41_X64_Insert_v128u64_u64_u8")]
            public static extern Vector128<ulong> Insert(Vector128<ulong> value, ulong data, [ConstantExpected] byte index);
        }
    }
}

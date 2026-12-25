// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_x86.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.X86
{
    /// <summary>AVX. IsSupported is true in a build with "--simd-level x86-64-v3" and up.</summary>
    [CS2X.NativeFeature("intrinsics-x86-avx")]
    public abstract class Avx : Sse42
    {
        internal Avx() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Avx_Add_v256f32_v256f32")]
        public static extern Vector256<float> Add(Vector256<float> left, Vector256<float> right);

        [CS2X.Native("cs2x_x86_Avx_Subtract_v256f32_v256f32")]
        public static extern Vector256<float> Subtract(Vector256<float> left, Vector256<float> right);

        [CS2X.Native("cs2x_x86_Avx_Multiply_v256f32_v256f32")]
        public static extern Vector256<float> Multiply(Vector256<float> left, Vector256<float> right);

        [CS2X.Native("cs2x_x86_Avx_Divide_v256f32_v256f32")]
        public static extern Vector256<float> Divide(Vector256<float> left, Vector256<float> right);

        [CS2X.Native("cs2x_x86_Avx_And_v256f32_v256f32")]
        public static extern Vector256<float> And(Vector256<float> left, Vector256<float> right);

        [CS2X.Native("cs2x_x86_Avx_Or_v256f32_v256f32")]
        public static extern Vector256<float> Or(Vector256<float> left, Vector256<float> right);

        [CS2X.Native("cs2x_x86_Avx_Xor_v256f32_v256f32")]
        public static extern Vector256<float> Xor(Vector256<float> left, Vector256<float> right);

        [CS2X.Native("cs2x_x86_Avx_AndNot_v256f32_v256f32")]
        public static extern Vector256<float> AndNot(Vector256<float> left, Vector256<float> right);

        [CS2X.Native("cs2x_x86_Avx_Min_v256f32_v256f32")]
        public static extern Vector256<float> Min(Vector256<float> left, Vector256<float> right);

        [CS2X.Native("cs2x_x86_Avx_Max_v256f32_v256f32")]
        public static extern Vector256<float> Max(Vector256<float> left, Vector256<float> right);

        [CS2X.Native("cs2x_x86_Avx_AddSubtract_v256f32_v256f32")]
        public static extern Vector256<float> AddSubtract(Vector256<float> left, Vector256<float> right);

        [CS2X.Native("cs2x_x86_Avx_HorizontalAdd_v256f32_v256f32")]
        public static extern Vector256<float> HorizontalAdd(Vector256<float> left, Vector256<float> right);

        [CS2X.Native("cs2x_x86_Avx_HorizontalSubtract_v256f32_v256f32")]
        public static extern Vector256<float> HorizontalSubtract(Vector256<float> left, Vector256<float> right);

        [CS2X.Native("cs2x_x86_Avx_UnpackHigh_v256f32_v256f32")]
        public static extern Vector256<float> UnpackHigh(Vector256<float> left, Vector256<float> right);

        [CS2X.Native("cs2x_x86_Avx_UnpackLow_v256f32_v256f32")]
        public static extern Vector256<float> UnpackLow(Vector256<float> left, Vector256<float> right);

        [CS2X.Native("cs2x_x86_Avx_Sqrt_v256f32")]
        public static extern Vector256<float> Sqrt(Vector256<float> value);

        [CS2X.Native("cs2x_x86_Avx_Ceiling_v256f32")]
        public static extern Vector256<float> Ceiling(Vector256<float> value);

        [CS2X.Native("cs2x_x86_Avx_Floor_v256f32")]
        public static extern Vector256<float> Floor(Vector256<float> value);

        [CS2X.Native("cs2x_x86_Avx_Round_v256f32_u8")]
        internal static extern Vector256<float> Round(Vector256<float> value, [ConstantExpected] byte mode);

        [CS2X.Native("cs2x_x86_Avx_Blend_v256f32_v256f32_u8")]
        public static extern Vector256<float> Blend(Vector256<float> left, Vector256<float> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx_BlendVariable_v256f32_v256f32_v256f32")]
        public static extern Vector256<float> BlendVariable(Vector256<float> left, Vector256<float> right, Vector256<float> mask);

        [CS2X.Native("cs2x_x86_Avx_Compare_v256f32_v256f32_cm")]
        public static extern Vector256<float> Compare(Vector256<float> left, Vector256<float> right, [ConstantExpected] FloatComparisonMode mode);

        [CS2X.Native("cs2x_x86_Avx_Compare_v128f32_v128f32_cm")]
        public static extern Vector128<float> Compare(Vector128<float> left, Vector128<float> right, [ConstantExpected] FloatComparisonMode mode);

        [CS2X.Native("cs2x_x86_Avx_CompareScalar_v128f32_v128f32_cm")]
        public static extern Vector128<float> CompareScalar(Vector128<float> left, Vector128<float> right, [ConstantExpected] FloatComparisonMode mode);

        [CS2X.Native("cs2x_x86_Avx_MoveMask_v256f32")]
        public static extern int MoveMask(Vector256<float> value);

        [CS2X.Native("cs2x_x86_Avx_Permute_v256f32_u8")]
        public static extern Vector256<float> Permute(Vector256<float> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx_Permute_v128f32_u8")]
        public static extern Vector128<float> Permute(Vector128<float> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx_Permute2x128_v256f32_v256f32_u8")]
        public static extern Vector256<float> Permute2x128(Vector256<float> left, Vector256<float> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx_Shuffle_v256f32_v256f32_u8")]
        public static extern Vector256<float> Shuffle(Vector256<float> left, Vector256<float> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx_TestZ_v256f32_v256f32")]
        public static extern bool TestZ(Vector256<float> left, Vector256<float> right);

        [CS2X.Native("cs2x_x86_Avx_TestZ_v128f32_v128f32")]
        public static extern bool TestZ(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Avx_TestC_v256f32_v256f32")]
        public static extern bool TestC(Vector256<float> left, Vector256<float> right);

        [CS2X.Native("cs2x_x86_Avx_TestC_v128f32_v128f32")]
        public static extern bool TestC(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Avx_TestNotZAndNotC_v256f32_v256f32")]
        public static extern bool TestNotZAndNotC(Vector256<float> left, Vector256<float> right);

        [CS2X.Native("cs2x_x86_Avx_TestNotZAndNotC_v128f32_v128f32")]
        public static extern bool TestNotZAndNotC(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Avx_ExtractVector128_v256f32_u8")]
        public static extern Vector128<float> ExtractVector128(Vector256<float> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx_InsertVector128_v256f32_v128f32_u8")]
        public static extern Vector256<float> InsertVector128(Vector256<float> value, Vector128<float> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx_Add_v256f64_v256f64")]
        public static extern Vector256<double> Add(Vector256<double> left, Vector256<double> right);

        [CS2X.Native("cs2x_x86_Avx_Subtract_v256f64_v256f64")]
        public static extern Vector256<double> Subtract(Vector256<double> left, Vector256<double> right);

        [CS2X.Native("cs2x_x86_Avx_Multiply_v256f64_v256f64")]
        public static extern Vector256<double> Multiply(Vector256<double> left, Vector256<double> right);

        [CS2X.Native("cs2x_x86_Avx_Divide_v256f64_v256f64")]
        public static extern Vector256<double> Divide(Vector256<double> left, Vector256<double> right);

        [CS2X.Native("cs2x_x86_Avx_And_v256f64_v256f64")]
        public static extern Vector256<double> And(Vector256<double> left, Vector256<double> right);

        [CS2X.Native("cs2x_x86_Avx_Or_v256f64_v256f64")]
        public static extern Vector256<double> Or(Vector256<double> left, Vector256<double> right);

        [CS2X.Native("cs2x_x86_Avx_Xor_v256f64_v256f64")]
        public static extern Vector256<double> Xor(Vector256<double> left, Vector256<double> right);

        [CS2X.Native("cs2x_x86_Avx_AndNot_v256f64_v256f64")]
        public static extern Vector256<double> AndNot(Vector256<double> left, Vector256<double> right);

        [CS2X.Native("cs2x_x86_Avx_Min_v256f64_v256f64")]
        public static extern Vector256<double> Min(Vector256<double> left, Vector256<double> right);

        [CS2X.Native("cs2x_x86_Avx_Max_v256f64_v256f64")]
        public static extern Vector256<double> Max(Vector256<double> left, Vector256<double> right);

        [CS2X.Native("cs2x_x86_Avx_AddSubtract_v256f64_v256f64")]
        public static extern Vector256<double> AddSubtract(Vector256<double> left, Vector256<double> right);

        [CS2X.Native("cs2x_x86_Avx_HorizontalAdd_v256f64_v256f64")]
        public static extern Vector256<double> HorizontalAdd(Vector256<double> left, Vector256<double> right);

        [CS2X.Native("cs2x_x86_Avx_HorizontalSubtract_v256f64_v256f64")]
        public static extern Vector256<double> HorizontalSubtract(Vector256<double> left, Vector256<double> right);

        [CS2X.Native("cs2x_x86_Avx_UnpackHigh_v256f64_v256f64")]
        public static extern Vector256<double> UnpackHigh(Vector256<double> left, Vector256<double> right);

        [CS2X.Native("cs2x_x86_Avx_UnpackLow_v256f64_v256f64")]
        public static extern Vector256<double> UnpackLow(Vector256<double> left, Vector256<double> right);

        [CS2X.Native("cs2x_x86_Avx_Sqrt_v256f64")]
        public static extern Vector256<double> Sqrt(Vector256<double> value);

        [CS2X.Native("cs2x_x86_Avx_Ceiling_v256f64")]
        public static extern Vector256<double> Ceiling(Vector256<double> value);

        [CS2X.Native("cs2x_x86_Avx_Floor_v256f64")]
        public static extern Vector256<double> Floor(Vector256<double> value);

        [CS2X.Native("cs2x_x86_Avx_Round_v256f64_u8")]
        internal static extern Vector256<double> Round(Vector256<double> value, [ConstantExpected] byte mode);

        [CS2X.Native("cs2x_x86_Avx_Blend_v256f64_v256f64_u8")]
        public static extern Vector256<double> Blend(Vector256<double> left, Vector256<double> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx_BlendVariable_v256f64_v256f64_v256f64")]
        public static extern Vector256<double> BlendVariable(Vector256<double> left, Vector256<double> right, Vector256<double> mask);

        [CS2X.Native("cs2x_x86_Avx_Compare_v256f64_v256f64_cm")]
        public static extern Vector256<double> Compare(Vector256<double> left, Vector256<double> right, [ConstantExpected] FloatComparisonMode mode);

        [CS2X.Native("cs2x_x86_Avx_Compare_v128f64_v128f64_cm")]
        public static extern Vector128<double> Compare(Vector128<double> left, Vector128<double> right, [ConstantExpected] FloatComparisonMode mode);

        [CS2X.Native("cs2x_x86_Avx_CompareScalar_v128f64_v128f64_cm")]
        public static extern Vector128<double> CompareScalar(Vector128<double> left, Vector128<double> right, [ConstantExpected] FloatComparisonMode mode);

        [CS2X.Native("cs2x_x86_Avx_MoveMask_v256f64")]
        public static extern int MoveMask(Vector256<double> value);

        [CS2X.Native("cs2x_x86_Avx_Permute_v256f64_u8")]
        public static extern Vector256<double> Permute(Vector256<double> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx_Permute_v128f64_u8")]
        public static extern Vector128<double> Permute(Vector128<double> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx_Permute2x128_v256f64_v256f64_u8")]
        public static extern Vector256<double> Permute2x128(Vector256<double> left, Vector256<double> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx_Shuffle_v256f64_v256f64_u8")]
        public static extern Vector256<double> Shuffle(Vector256<double> left, Vector256<double> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx_TestZ_v256f64_v256f64")]
        public static extern bool TestZ(Vector256<double> left, Vector256<double> right);

        [CS2X.Native("cs2x_x86_Avx_TestZ_v128f64_v128f64")]
        public static extern bool TestZ(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Avx_TestC_v256f64_v256f64")]
        public static extern bool TestC(Vector256<double> left, Vector256<double> right);

        [CS2X.Native("cs2x_x86_Avx_TestC_v128f64_v128f64")]
        public static extern bool TestC(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Avx_TestNotZAndNotC_v256f64_v256f64")]
        public static extern bool TestNotZAndNotC(Vector256<double> left, Vector256<double> right);

        [CS2X.Native("cs2x_x86_Avx_TestNotZAndNotC_v128f64_v128f64")]
        public static extern bool TestNotZAndNotC(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Avx_ExtractVector128_v256f64_u8")]
        public static extern Vector128<double> ExtractVector128(Vector256<double> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx_InsertVector128_v256f64_v128f64_u8")]
        public static extern Vector256<double> InsertVector128(Vector256<double> value, Vector128<double> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx_Reciprocal_v256f32")]
        public static extern Vector256<float> Reciprocal(Vector256<float> value);

        [CS2X.Native("cs2x_x86_Avx_ReciprocalSqrt_v256f32")]
        public static extern Vector256<float> ReciprocalSqrt(Vector256<float> value);

        [CS2X.Native("cs2x_x86_Avx_DotProduct_v256f32_v256f32_u8")]
        public static extern Vector256<float> DotProduct(Vector256<float> left, Vector256<float> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx_DuplicateEvenIndexed_v256f32")]
        public static extern Vector256<float> DuplicateEvenIndexed(Vector256<float> value);

        [CS2X.Native("cs2x_x86_Avx_DuplicateEvenIndexed_v256f64")]
        public static extern Vector256<double> DuplicateEvenIndexed(Vector256<double> value);

        [CS2X.Native("cs2x_x86_Avx_DuplicateOddIndexed_v256f32")]
        public static extern Vector256<float> DuplicateOddIndexed(Vector256<float> value);

        [CS2X.Native("cs2x_x86_Avx_ConvertToVector128Int32_v256f64")]
        public static extern Vector128<int> ConvertToVector128Int32(Vector256<double> value);

        [CS2X.Native("cs2x_x86_Avx_ConvertToVector128Single_v256f64")]
        public static extern Vector128<float> ConvertToVector128Single(Vector256<double> value);

        [CS2X.Native("cs2x_x86_Avx_ConvertToVector256Int32_v256f32")]
        public static extern Vector256<int> ConvertToVector256Int32(Vector256<float> value);

        [CS2X.Native("cs2x_x86_Avx_ConvertToVector256Single_v256i32")]
        public static extern Vector256<float> ConvertToVector256Single(Vector256<int> value);

        [CS2X.Native("cs2x_x86_Avx_ConvertToVector256Double_v128f32")]
        public static extern Vector256<double> ConvertToVector256Double(Vector128<float> value);

        [CS2X.Native("cs2x_x86_Avx_ConvertToVector256Double_v128i32")]
        public static extern Vector256<double> ConvertToVector256Double(Vector128<int> value);

        [CS2X.Native("cs2x_x86_Avx_ConvertToVector128Int32WithTruncation_v256f64")]
        public static extern Vector128<int> ConvertToVector128Int32WithTruncation(Vector256<double> value);

        [CS2X.Native("cs2x_x86_Avx_ConvertToVector256Int32WithTruncation_v256f32")]
        public static extern Vector256<int> ConvertToVector256Int32WithTruncation(Vector256<float> value);

        [CS2X.Native("cs2x_x86_Avx_PermuteVar_v256f32_v256i32")]
        public static extern Vector256<float> PermuteVar(Vector256<float> left, Vector256<int> control);

        [CS2X.Native("cs2x_x86_Avx_PermuteVar_v128f32_v128i32")]
        public static extern Vector128<float> PermuteVar(Vector128<float> left, Vector128<int> control);

        [CS2X.Native("cs2x_x86_Avx_PermuteVar_v256f64_v256i64")]
        public static extern Vector256<double> PermuteVar(Vector256<double> left, Vector256<long> control);

        [CS2X.Native("cs2x_x86_Avx_PermuteVar_v128f64_v128i64")]
        public static extern Vector128<double> PermuteVar(Vector128<double> left, Vector128<long> control);

        [CS2X.Native("cs2x_x86_Avx_ExtractVector128_v256i8_u8")]
        public static extern Vector128<sbyte> ExtractVector128(Vector256<sbyte> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx_InsertVector128_v256i8_v128i8_u8")]
        public static extern Vector256<sbyte> InsertVector128(Vector256<sbyte> value, Vector128<sbyte> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx_Permute2x128_v256i8_v256i8_u8")]
        public static extern Vector256<sbyte> Permute2x128(Vector256<sbyte> left, Vector256<sbyte> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx_TestZ_v256i8_v256i8")]
        public static extern bool TestZ(Vector256<sbyte> left, Vector256<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx_TestC_v256i8_v256i8")]
        public static extern bool TestC(Vector256<sbyte> left, Vector256<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx_TestNotZAndNotC_v256i8_v256i8")]
        public static extern bool TestNotZAndNotC(Vector256<sbyte> left, Vector256<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx_ExtractVector128_v256u8_u8")]
        public static extern Vector128<byte> ExtractVector128(Vector256<byte> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx_InsertVector128_v256u8_v128u8_u8")]
        public static extern Vector256<byte> InsertVector128(Vector256<byte> value, Vector128<byte> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx_Permute2x128_v256u8_v256u8_u8")]
        public static extern Vector256<byte> Permute2x128(Vector256<byte> left, Vector256<byte> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx_TestZ_v256u8_v256u8")]
        public static extern bool TestZ(Vector256<byte> left, Vector256<byte> right);

        [CS2X.Native("cs2x_x86_Avx_TestC_v256u8_v256u8")]
        public static extern bool TestC(Vector256<byte> left, Vector256<byte> right);

        [CS2X.Native("cs2x_x86_Avx_TestNotZAndNotC_v256u8_v256u8")]
        public static extern bool TestNotZAndNotC(Vector256<byte> left, Vector256<byte> right);

        [CS2X.Native("cs2x_x86_Avx_ExtractVector128_v256i16_u8")]
        public static extern Vector128<short> ExtractVector128(Vector256<short> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx_InsertVector128_v256i16_v128i16_u8")]
        public static extern Vector256<short> InsertVector128(Vector256<short> value, Vector128<short> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx_Permute2x128_v256i16_v256i16_u8")]
        public static extern Vector256<short> Permute2x128(Vector256<short> left, Vector256<short> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx_TestZ_v256i16_v256i16")]
        public static extern bool TestZ(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx_TestC_v256i16_v256i16")]
        public static extern bool TestC(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx_TestNotZAndNotC_v256i16_v256i16")]
        public static extern bool TestNotZAndNotC(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx_ExtractVector128_v256u16_u8")]
        public static extern Vector128<ushort> ExtractVector128(Vector256<ushort> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx_InsertVector128_v256u16_v128u16_u8")]
        public static extern Vector256<ushort> InsertVector128(Vector256<ushort> value, Vector128<ushort> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx_Permute2x128_v256u16_v256u16_u8")]
        public static extern Vector256<ushort> Permute2x128(Vector256<ushort> left, Vector256<ushort> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx_TestZ_v256u16_v256u16")]
        public static extern bool TestZ(Vector256<ushort> left, Vector256<ushort> right);

        [CS2X.Native("cs2x_x86_Avx_TestC_v256u16_v256u16")]
        public static extern bool TestC(Vector256<ushort> left, Vector256<ushort> right);

        [CS2X.Native("cs2x_x86_Avx_TestNotZAndNotC_v256u16_v256u16")]
        public static extern bool TestNotZAndNotC(Vector256<ushort> left, Vector256<ushort> right);

        [CS2X.Native("cs2x_x86_Avx_ExtractVector128_v256i32_u8")]
        public static extern Vector128<int> ExtractVector128(Vector256<int> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx_InsertVector128_v256i32_v128i32_u8")]
        public static extern Vector256<int> InsertVector128(Vector256<int> value, Vector128<int> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx_Permute2x128_v256i32_v256i32_u8")]
        public static extern Vector256<int> Permute2x128(Vector256<int> left, Vector256<int> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx_TestZ_v256i32_v256i32")]
        public static extern bool TestZ(Vector256<int> left, Vector256<int> right);

        [CS2X.Native("cs2x_x86_Avx_TestC_v256i32_v256i32")]
        public static extern bool TestC(Vector256<int> left, Vector256<int> right);

        [CS2X.Native("cs2x_x86_Avx_TestNotZAndNotC_v256i32_v256i32")]
        public static extern bool TestNotZAndNotC(Vector256<int> left, Vector256<int> right);

        [CS2X.Native("cs2x_x86_Avx_ExtractVector128_v256u32_u8")]
        public static extern Vector128<uint> ExtractVector128(Vector256<uint> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx_InsertVector128_v256u32_v128u32_u8")]
        public static extern Vector256<uint> InsertVector128(Vector256<uint> value, Vector128<uint> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx_Permute2x128_v256u32_v256u32_u8")]
        public static extern Vector256<uint> Permute2x128(Vector256<uint> left, Vector256<uint> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx_TestZ_v256u32_v256u32")]
        public static extern bool TestZ(Vector256<uint> left, Vector256<uint> right);

        [CS2X.Native("cs2x_x86_Avx_TestC_v256u32_v256u32")]
        public static extern bool TestC(Vector256<uint> left, Vector256<uint> right);

        [CS2X.Native("cs2x_x86_Avx_TestNotZAndNotC_v256u32_v256u32")]
        public static extern bool TestNotZAndNotC(Vector256<uint> left, Vector256<uint> right);

        [CS2X.Native("cs2x_x86_Avx_ExtractVector128_v256i64_u8")]
        public static extern Vector128<long> ExtractVector128(Vector256<long> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx_InsertVector128_v256i64_v128i64_u8")]
        public static extern Vector256<long> InsertVector128(Vector256<long> value, Vector128<long> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx_Permute2x128_v256i64_v256i64_u8")]
        public static extern Vector256<long> Permute2x128(Vector256<long> left, Vector256<long> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx_TestZ_v256i64_v256i64")]
        public static extern bool TestZ(Vector256<long> left, Vector256<long> right);

        [CS2X.Native("cs2x_x86_Avx_TestC_v256i64_v256i64")]
        public static extern bool TestC(Vector256<long> left, Vector256<long> right);

        [CS2X.Native("cs2x_x86_Avx_TestNotZAndNotC_v256i64_v256i64")]
        public static extern bool TestNotZAndNotC(Vector256<long> left, Vector256<long> right);

        [CS2X.Native("cs2x_x86_Avx_ExtractVector128_v256u64_u8")]
        public static extern Vector128<ulong> ExtractVector128(Vector256<ulong> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx_InsertVector128_v256u64_v128u64_u8")]
        public static extern Vector256<ulong> InsertVector128(Vector256<ulong> value, Vector128<ulong> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx_Permute2x128_v256u64_v256u64_u8")]
        public static extern Vector256<ulong> Permute2x128(Vector256<ulong> left, Vector256<ulong> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx_TestZ_v256u64_v256u64")]
        public static extern bool TestZ(Vector256<ulong> left, Vector256<ulong> right);

        [CS2X.Native("cs2x_x86_Avx_TestC_v256u64_v256u64")]
        public static extern bool TestC(Vector256<ulong> left, Vector256<ulong> right);

        [CS2X.Native("cs2x_x86_Avx_TestNotZAndNotC_v256u64_v256u64")]
        public static extern bool TestNotZAndNotC(Vector256<ulong> left, Vector256<ulong> right);

        public static Vector256<float> RoundToNearestInteger(Vector256<float> value)
        {
            return Round(value, 8);
        }

        public static Vector256<float> RoundToNegativeInfinity(Vector256<float> value)
        {
            return Round(value, 9);
        }

        public static Vector256<float> RoundToPositiveInfinity(Vector256<float> value)
        {
            return Round(value, 10);
        }

        public static Vector256<float> RoundToZero(Vector256<float> value)
        {
            return Round(value, 11);
        }

        public static Vector256<float> RoundCurrentDirection(Vector256<float> value)
        {
            return Round(value, 4);
        }

        public static Vector256<float> CompareEqual(Vector256<float> left, Vector256<float> right)
        {
            return Compare(left, right, FloatComparisonMode.OrderedEqualNonSignaling);
        }

        public static Vector256<float> CompareNotEqual(Vector256<float> left, Vector256<float> right)
        {
            return Compare(left, right, FloatComparisonMode.UnorderedNotEqualNonSignaling);
        }

        public static Vector256<float> CompareLessThan(Vector256<float> left, Vector256<float> right)
        {
            return Compare(left, right, FloatComparisonMode.OrderedLessThanSignaling);
        }

        public static Vector256<float> CompareLessThanOrEqual(Vector256<float> left, Vector256<float> right)
        {
            return Compare(left, right, FloatComparisonMode.OrderedLessThanOrEqualSignaling);
        }

        public static Vector256<float> CompareGreaterThan(Vector256<float> left, Vector256<float> right)
        {
            return Compare(left, right, FloatComparisonMode.OrderedGreaterThanSignaling);
        }

        public static Vector256<float> CompareGreaterThanOrEqual(Vector256<float> left, Vector256<float> right)
        {
            return Compare(left, right, FloatComparisonMode.OrderedGreaterThanOrEqualSignaling);
        }

        public static Vector256<float> CompareNotLessThan(Vector256<float> left, Vector256<float> right)
        {
            return Compare(left, right, FloatComparisonMode.UnorderedNotLessThanSignaling);
        }

        public static Vector256<float> CompareNotLessThanOrEqual(Vector256<float> left, Vector256<float> right)
        {
            return Compare(left, right, FloatComparisonMode.UnorderedNotLessThanOrEqualSignaling);
        }

        public static Vector256<float> CompareNotGreaterThan(Vector256<float> left, Vector256<float> right)
        {
            return Compare(left, right, FloatComparisonMode.UnorderedNotGreaterThanSignaling);
        }

        public static Vector256<float> CompareNotGreaterThanOrEqual(Vector256<float> left, Vector256<float> right)
        {
            return Compare(left, right, FloatComparisonMode.UnorderedNotGreaterThanOrEqualSignaling);
        }

        public static Vector256<float> CompareOrdered(Vector256<float> left, Vector256<float> right)
        {
            return Compare(left, right, FloatComparisonMode.OrderedNonSignaling);
        }

        public static Vector256<float> CompareUnordered(Vector256<float> left, Vector256<float> right)
        {
            return Compare(left, right, FloatComparisonMode.UnorderedNonSignaling);
        }

        public static Vector256<double> RoundToNearestInteger(Vector256<double> value)
        {
            return Round(value, 8);
        }

        public static Vector256<double> RoundToNegativeInfinity(Vector256<double> value)
        {
            return Round(value, 9);
        }

        public static Vector256<double> RoundToPositiveInfinity(Vector256<double> value)
        {
            return Round(value, 10);
        }

        public static Vector256<double> RoundToZero(Vector256<double> value)
        {
            return Round(value, 11);
        }

        public static Vector256<double> RoundCurrentDirection(Vector256<double> value)
        {
            return Round(value, 4);
        }

        public static Vector256<double> CompareEqual(Vector256<double> left, Vector256<double> right)
        {
            return Compare(left, right, FloatComparisonMode.OrderedEqualNonSignaling);
        }

        public static Vector256<double> CompareNotEqual(Vector256<double> left, Vector256<double> right)
        {
            return Compare(left, right, FloatComparisonMode.UnorderedNotEqualNonSignaling);
        }

        public static Vector256<double> CompareLessThan(Vector256<double> left, Vector256<double> right)
        {
            return Compare(left, right, FloatComparisonMode.OrderedLessThanSignaling);
        }

        public static Vector256<double> CompareLessThanOrEqual(Vector256<double> left, Vector256<double> right)
        {
            return Compare(left, right, FloatComparisonMode.OrderedLessThanOrEqualSignaling);
        }

        public static Vector256<double> CompareGreaterThan(Vector256<double> left, Vector256<double> right)
        {
            return Compare(left, right, FloatComparisonMode.OrderedGreaterThanSignaling);
        }

        public static Vector256<double> CompareGreaterThanOrEqual(Vector256<double> left, Vector256<double> right)
        {
            return Compare(left, right, FloatComparisonMode.OrderedGreaterThanOrEqualSignaling);
        }

        public static Vector256<double> CompareNotLessThan(Vector256<double> left, Vector256<double> right)
        {
            return Compare(left, right, FloatComparisonMode.UnorderedNotLessThanSignaling);
        }

        public static Vector256<double> CompareNotLessThanOrEqual(Vector256<double> left, Vector256<double> right)
        {
            return Compare(left, right, FloatComparisonMode.UnorderedNotLessThanOrEqualSignaling);
        }

        public static Vector256<double> CompareNotGreaterThan(Vector256<double> left, Vector256<double> right)
        {
            return Compare(left, right, FloatComparisonMode.UnorderedNotGreaterThanSignaling);
        }

        public static Vector256<double> CompareNotGreaterThanOrEqual(Vector256<double> left, Vector256<double> right)
        {
            return Compare(left, right, FloatComparisonMode.UnorderedNotGreaterThanOrEqualSignaling);
        }

        public static Vector256<double> CompareOrdered(Vector256<double> left, Vector256<double> right)
        {
            return Compare(left, right, FloatComparisonMode.OrderedNonSignaling);
        }

        public static Vector256<double> CompareUnordered(Vector256<double> left, Vector256<double> right)
        {
            return Compare(left, right, FloatComparisonMode.UnorderedNonSignaling);
        }

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-level x86-64-v3" and up.</summary>
        [CS2X.NativeFeature("intrinsics-x86-avx")]
        public new abstract class X64 : Sse42.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx_X64_IsSupported")] get; }
        }
    }
}

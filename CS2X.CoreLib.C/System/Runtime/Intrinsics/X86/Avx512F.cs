// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_x86.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.X86
{
    /// <summary>AVX-512 F. IsSupported is true in a build with "--simd-level x86-64-v4" and up.</summary>
    [CS2X.NativeFeature("intrinsics-x86-avx512f")]
    public abstract class Avx512F : Avx2
    {
        internal Avx512F() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512F_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Avx512F_Add_v512f32_v512f32")]
        public static extern Vector512<float> Add(Vector512<float> left, Vector512<float> right);

        [CS2X.Native("cs2x_x86_Avx512F_Subtract_v512f32_v512f32")]
        public static extern Vector512<float> Subtract(Vector512<float> left, Vector512<float> right);

        [CS2X.Native("cs2x_x86_Avx512F_Multiply_v512f32_v512f32")]
        public static extern Vector512<float> Multiply(Vector512<float> left, Vector512<float> right);

        [CS2X.Native("cs2x_x86_Avx512F_Divide_v512f32_v512f32")]
        public static extern Vector512<float> Divide(Vector512<float> left, Vector512<float> right);

        [CS2X.Native("cs2x_x86_Avx512F_Min_v512f32_v512f32")]
        public static extern Vector512<float> Min(Vector512<float> left, Vector512<float> right);

        [CS2X.Native("cs2x_x86_Avx512F_Max_v512f32_v512f32")]
        public static extern Vector512<float> Max(Vector512<float> left, Vector512<float> right);

        [CS2X.Native("cs2x_x86_Avx512F_UnpackHigh_v512f32_v512f32")]
        public static extern Vector512<float> UnpackHigh(Vector512<float> left, Vector512<float> right);

        [CS2X.Native("cs2x_x86_Avx512F_UnpackLow_v512f32_v512f32")]
        public static extern Vector512<float> UnpackLow(Vector512<float> left, Vector512<float> right);

        [CS2X.Native("cs2x_x86_Avx512F_Scale_v512f32_v512f32")]
        public static extern Vector512<float> Scale(Vector512<float> left, Vector512<float> right);

        [CS2X.Native("cs2x_x86_Avx512F_Sqrt_v512f32")]
        public static extern Vector512<float> Sqrt(Vector512<float> value);

        [CS2X.Native("cs2x_x86_Avx512F_Reciprocal14_v512f32")]
        public static extern Vector512<float> Reciprocal14(Vector512<float> value);

        [CS2X.Native("cs2x_x86_Avx512F_ReciprocalSqrt14_v512f32")]
        public static extern Vector512<float> ReciprocalSqrt14(Vector512<float> value);

        [CS2X.Native("cs2x_x86_Avx512F_GetExponent_v512f32")]
        public static extern Vector512<float> GetExponent(Vector512<float> value);

        [CS2X.Native("cs2x_x86_Avx512F_RoundScale_v512f32_u8")]
        public static extern Vector512<float> RoundScale(Vector512<float> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplyAdd_v512f32_v512f32_v512f32")]
        public static extern Vector512<float> FusedMultiplyAdd(Vector512<float> a, Vector512<float> b, Vector512<float> c);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplySubtract_v512f32_v512f32_v512f32")]
        public static extern Vector512<float> FusedMultiplySubtract(Vector512<float> a, Vector512<float> b, Vector512<float> c);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplyAddNegated_v512f32_v512f32_v512f32")]
        public static extern Vector512<float> FusedMultiplyAddNegated(Vector512<float> a, Vector512<float> b, Vector512<float> c);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplySubtractNegated_v512f32_v512f32_v512f32")]
        public static extern Vector512<float> FusedMultiplySubtractNegated(Vector512<float> a, Vector512<float> b, Vector512<float> c);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplyAddSubtract_v512f32_v512f32_v512f32")]
        public static extern Vector512<float> FusedMultiplyAddSubtract(Vector512<float> a, Vector512<float> b, Vector512<float> c);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplySubtractAdd_v512f32_v512f32_v512f32")]
        public static extern Vector512<float> FusedMultiplySubtractAdd(Vector512<float> a, Vector512<float> b, Vector512<float> c);

        [CS2X.Native("cs2x_x86_Avx512F_Compare_v512f32_v512f32_cm")]
        public static extern Vector512<float> Compare(Vector512<float> left, Vector512<float> right, [ConstantExpected] FloatComparisonMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_BlendVariable_v512f32_v512f32_v512f32")]
        public static extern Vector512<float> BlendVariable(Vector512<float> left, Vector512<float> right, Vector512<float> mask);

        [CS2X.Native("cs2x_x86_Avx512F_Shuffle_v512f32_v512f32_u8")]
        public static extern Vector512<float> Shuffle(Vector512<float> left, Vector512<float> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_Shuffle4x128_v512f32_v512f32_u8")]
        public static extern Vector512<float> Shuffle4x128(Vector512<float> left, Vector512<float> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_BroadcastScalarToVector512_v128f32")]
        public static extern Vector512<float> BroadcastScalarToVector512(Vector128<float> value);

        [CS2X.Native("cs2x_x86_Avx512F_Add_v512f64_v512f64")]
        public static extern Vector512<double> Add(Vector512<double> left, Vector512<double> right);

        [CS2X.Native("cs2x_x86_Avx512F_Subtract_v512f64_v512f64")]
        public static extern Vector512<double> Subtract(Vector512<double> left, Vector512<double> right);

        [CS2X.Native("cs2x_x86_Avx512F_Multiply_v512f64_v512f64")]
        public static extern Vector512<double> Multiply(Vector512<double> left, Vector512<double> right);

        [CS2X.Native("cs2x_x86_Avx512F_Divide_v512f64_v512f64")]
        public static extern Vector512<double> Divide(Vector512<double> left, Vector512<double> right);

        [CS2X.Native("cs2x_x86_Avx512F_Min_v512f64_v512f64")]
        public static extern Vector512<double> Min(Vector512<double> left, Vector512<double> right);

        [CS2X.Native("cs2x_x86_Avx512F_Max_v512f64_v512f64")]
        public static extern Vector512<double> Max(Vector512<double> left, Vector512<double> right);

        [CS2X.Native("cs2x_x86_Avx512F_UnpackHigh_v512f64_v512f64")]
        public static extern Vector512<double> UnpackHigh(Vector512<double> left, Vector512<double> right);

        [CS2X.Native("cs2x_x86_Avx512F_UnpackLow_v512f64_v512f64")]
        public static extern Vector512<double> UnpackLow(Vector512<double> left, Vector512<double> right);

        [CS2X.Native("cs2x_x86_Avx512F_Scale_v512f64_v512f64")]
        public static extern Vector512<double> Scale(Vector512<double> left, Vector512<double> right);

        [CS2X.Native("cs2x_x86_Avx512F_Sqrt_v512f64")]
        public static extern Vector512<double> Sqrt(Vector512<double> value);

        [CS2X.Native("cs2x_x86_Avx512F_Reciprocal14_v512f64")]
        public static extern Vector512<double> Reciprocal14(Vector512<double> value);

        [CS2X.Native("cs2x_x86_Avx512F_ReciprocalSqrt14_v512f64")]
        public static extern Vector512<double> ReciprocalSqrt14(Vector512<double> value);

        [CS2X.Native("cs2x_x86_Avx512F_GetExponent_v512f64")]
        public static extern Vector512<double> GetExponent(Vector512<double> value);

        [CS2X.Native("cs2x_x86_Avx512F_RoundScale_v512f64_u8")]
        public static extern Vector512<double> RoundScale(Vector512<double> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplyAdd_v512f64_v512f64_v512f64")]
        public static extern Vector512<double> FusedMultiplyAdd(Vector512<double> a, Vector512<double> b, Vector512<double> c);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplySubtract_v512f64_v512f64_v512f64")]
        public static extern Vector512<double> FusedMultiplySubtract(Vector512<double> a, Vector512<double> b, Vector512<double> c);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplyAddNegated_v512f64_v512f64_v512f64")]
        public static extern Vector512<double> FusedMultiplyAddNegated(Vector512<double> a, Vector512<double> b, Vector512<double> c);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplySubtractNegated_v512f64_v512f64_v512f64")]
        public static extern Vector512<double> FusedMultiplySubtractNegated(Vector512<double> a, Vector512<double> b, Vector512<double> c);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplyAddSubtract_v512f64_v512f64_v512f64")]
        public static extern Vector512<double> FusedMultiplyAddSubtract(Vector512<double> a, Vector512<double> b, Vector512<double> c);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplySubtractAdd_v512f64_v512f64_v512f64")]
        public static extern Vector512<double> FusedMultiplySubtractAdd(Vector512<double> a, Vector512<double> b, Vector512<double> c);

        [CS2X.Native("cs2x_x86_Avx512F_Compare_v512f64_v512f64_cm")]
        public static extern Vector512<double> Compare(Vector512<double> left, Vector512<double> right, [ConstantExpected] FloatComparisonMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_BlendVariable_v512f64_v512f64_v512f64")]
        public static extern Vector512<double> BlendVariable(Vector512<double> left, Vector512<double> right, Vector512<double> mask);

        [CS2X.Native("cs2x_x86_Avx512F_Shuffle_v512f64_v512f64_u8")]
        public static extern Vector512<double> Shuffle(Vector512<double> left, Vector512<double> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_Shuffle4x128_v512f64_v512f64_u8")]
        public static extern Vector512<double> Shuffle4x128(Vector512<double> left, Vector512<double> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_BroadcastScalarToVector512_v128f64")]
        public static extern Vector512<double> BroadcastScalarToVector512(Vector128<double> value);

        [CS2X.Native("cs2x_x86_Avx512F_Permute4x32_v512f32_u8")]
        public static extern Vector512<float> Permute4x32(Vector512<float> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_Permute2x64_v512f64_u8")]
        public static extern Vector512<double> Permute2x64(Vector512<double> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_Permute4x64_v512f64_u8")]
        public static extern Vector512<double> Permute4x64(Vector512<double> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_Permute4x64_v512i64_u8")]
        public static extern Vector512<long> Permute4x64(Vector512<long> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_Permute4x64_v512u64_u8")]
        public static extern Vector512<ulong> Permute4x64(Vector512<ulong> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_PermuteVar4x32_v512f32_v512i32")]
        public static extern Vector512<float> PermuteVar4x32(Vector512<float> left, Vector512<int> control);

        [CS2X.Native("cs2x_x86_Avx512F_PermuteVar2x64_v512f64_v512i64")]
        public static extern Vector512<double> PermuteVar2x64(Vector512<double> left, Vector512<long> control);

        [CS2X.Native("cs2x_x86_Avx512F_PermuteVar16x32_v512i32_v512i32")]
        public static extern Vector512<int> PermuteVar16x32(Vector512<int> left, Vector512<int> control);

        [CS2X.Native("cs2x_x86_Avx512F_PermuteVar16x32_v512u32_v512u32")]
        public static extern Vector512<uint> PermuteVar16x32(Vector512<uint> left, Vector512<uint> control);

        [CS2X.Native("cs2x_x86_Avx512F_PermuteVar16x32_v512f32_v512i32")]
        public static extern Vector512<float> PermuteVar16x32(Vector512<float> left, Vector512<int> control);

        [CS2X.Native("cs2x_x86_Avx512F_PermuteVar8x64_v512i64_v512i64")]
        public static extern Vector512<long> PermuteVar8x64(Vector512<long> value, Vector512<long> control);

        [CS2X.Native("cs2x_x86_Avx512F_PermuteVar8x64_v512u64_v512u64")]
        public static extern Vector512<ulong> PermuteVar8x64(Vector512<ulong> value, Vector512<ulong> control);

        [CS2X.Native("cs2x_x86_Avx512F_PermuteVar8x64_v512f64_v512i64")]
        public static extern Vector512<double> PermuteVar8x64(Vector512<double> value, Vector512<long> control);

        [CS2X.Native("cs2x_x86_Avx512F_PermuteVar16x32x2_v512i32_v512i32_v512i32")]
        public static extern Vector512<int> PermuteVar16x32x2(Vector512<int> lower, Vector512<int> indices, Vector512<int> upper);

        [CS2X.Native("cs2x_x86_Avx512F_PermuteVar16x32x2_v512u32_v512u32_v512u32")]
        public static extern Vector512<uint> PermuteVar16x32x2(Vector512<uint> lower, Vector512<uint> indices, Vector512<uint> upper);

        [CS2X.Native("cs2x_x86_Avx512F_PermuteVar16x32x2_v512f32_v512i32_v512f32")]
        public static extern Vector512<float> PermuteVar16x32x2(Vector512<float> lower, Vector512<int> indices, Vector512<float> upper);

        [CS2X.Native("cs2x_x86_Avx512F_PermuteVar8x64x2_v512i64_v512i64_v512i64")]
        public static extern Vector512<long> PermuteVar8x64x2(Vector512<long> lower, Vector512<long> indices, Vector512<long> upper);

        [CS2X.Native("cs2x_x86_Avx512F_PermuteVar8x64x2_v512u64_v512u64_v512u64")]
        public static extern Vector512<ulong> PermuteVar8x64x2(Vector512<ulong> lower, Vector512<ulong> indices, Vector512<ulong> upper);

        [CS2X.Native("cs2x_x86_Avx512F_PermuteVar8x64x2_v512f64_v512i64_v512f64")]
        public static extern Vector512<double> PermuteVar8x64x2(Vector512<double> lower, Vector512<long> indices, Vector512<double> upper);

        [CS2X.Native("cs2x_x86_Avx512F_DuplicateEvenIndexed_v512f32")]
        public static extern Vector512<float> DuplicateEvenIndexed(Vector512<float> value);

        [CS2X.Native("cs2x_x86_Avx512F_DuplicateEvenIndexed_v512f64")]
        public static extern Vector512<double> DuplicateEvenIndexed(Vector512<double> value);

        [CS2X.Native("cs2x_x86_Avx512F_DuplicateOddIndexed_v512f32")]
        public static extern Vector512<float> DuplicateOddIndexed(Vector512<float> value);

        [CS2X.Native("cs2x_x86_Avx512F_Add_v512i32_v512i32")]
        public static extern Vector512<int> Add(Vector512<int> left, Vector512<int> right);

        [CS2X.Native("cs2x_x86_Avx512F_Add_v512u32_v512u32")]
        public static extern Vector512<uint> Add(Vector512<uint> left, Vector512<uint> right);

        [CS2X.Native("cs2x_x86_Avx512F_Add_v512i64_v512i64")]
        public static extern Vector512<long> Add(Vector512<long> left, Vector512<long> right);

        [CS2X.Native("cs2x_x86_Avx512F_Add_v512u64_v512u64")]
        public static extern Vector512<ulong> Add(Vector512<ulong> left, Vector512<ulong> right);

        [CS2X.Native("cs2x_x86_Avx512F_Subtract_v512i32_v512i32")]
        public static extern Vector512<int> Subtract(Vector512<int> left, Vector512<int> right);

        [CS2X.Native("cs2x_x86_Avx512F_Subtract_v512u32_v512u32")]
        public static extern Vector512<uint> Subtract(Vector512<uint> left, Vector512<uint> right);

        [CS2X.Native("cs2x_x86_Avx512F_Subtract_v512i64_v512i64")]
        public static extern Vector512<long> Subtract(Vector512<long> left, Vector512<long> right);

        [CS2X.Native("cs2x_x86_Avx512F_Subtract_v512u64_v512u64")]
        public static extern Vector512<ulong> Subtract(Vector512<ulong> left, Vector512<ulong> right);

        [CS2X.Native("cs2x_x86_Avx512F_And_v512i8_v512i8")]
        public static extern Vector512<sbyte> And(Vector512<sbyte> left, Vector512<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx512F_And_v512u8_v512u8")]
        public static extern Vector512<byte> And(Vector512<byte> left, Vector512<byte> right);

        [CS2X.Native("cs2x_x86_Avx512F_And_v512i16_v512i16")]
        public static extern Vector512<short> And(Vector512<short> left, Vector512<short> right);

        [CS2X.Native("cs2x_x86_Avx512F_And_v512u16_v512u16")]
        public static extern Vector512<ushort> And(Vector512<ushort> left, Vector512<ushort> right);

        [CS2X.Native("cs2x_x86_Avx512F_And_v512i32_v512i32")]
        public static extern Vector512<int> And(Vector512<int> left, Vector512<int> right);

        [CS2X.Native("cs2x_x86_Avx512F_And_v512u32_v512u32")]
        public static extern Vector512<uint> And(Vector512<uint> left, Vector512<uint> right);

        [CS2X.Native("cs2x_x86_Avx512F_And_v512i64_v512i64")]
        public static extern Vector512<long> And(Vector512<long> left, Vector512<long> right);

        [CS2X.Native("cs2x_x86_Avx512F_And_v512u64_v512u64")]
        public static extern Vector512<ulong> And(Vector512<ulong> left, Vector512<ulong> right);

        [CS2X.Native("cs2x_x86_Avx512F_Or_v512i8_v512i8")]
        public static extern Vector512<sbyte> Or(Vector512<sbyte> left, Vector512<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx512F_Or_v512u8_v512u8")]
        public static extern Vector512<byte> Or(Vector512<byte> left, Vector512<byte> right);

        [CS2X.Native("cs2x_x86_Avx512F_Or_v512i16_v512i16")]
        public static extern Vector512<short> Or(Vector512<short> left, Vector512<short> right);

        [CS2X.Native("cs2x_x86_Avx512F_Or_v512u16_v512u16")]
        public static extern Vector512<ushort> Or(Vector512<ushort> left, Vector512<ushort> right);

        [CS2X.Native("cs2x_x86_Avx512F_Or_v512i32_v512i32")]
        public static extern Vector512<int> Or(Vector512<int> left, Vector512<int> right);

        [CS2X.Native("cs2x_x86_Avx512F_Or_v512u32_v512u32")]
        public static extern Vector512<uint> Or(Vector512<uint> left, Vector512<uint> right);

        [CS2X.Native("cs2x_x86_Avx512F_Or_v512i64_v512i64")]
        public static extern Vector512<long> Or(Vector512<long> left, Vector512<long> right);

        [CS2X.Native("cs2x_x86_Avx512F_Or_v512u64_v512u64")]
        public static extern Vector512<ulong> Or(Vector512<ulong> left, Vector512<ulong> right);

        [CS2X.Native("cs2x_x86_Avx512F_Xor_v512i8_v512i8")]
        public static extern Vector512<sbyte> Xor(Vector512<sbyte> left, Vector512<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx512F_Xor_v512u8_v512u8")]
        public static extern Vector512<byte> Xor(Vector512<byte> left, Vector512<byte> right);

        [CS2X.Native("cs2x_x86_Avx512F_Xor_v512i16_v512i16")]
        public static extern Vector512<short> Xor(Vector512<short> left, Vector512<short> right);

        [CS2X.Native("cs2x_x86_Avx512F_Xor_v512u16_v512u16")]
        public static extern Vector512<ushort> Xor(Vector512<ushort> left, Vector512<ushort> right);

        [CS2X.Native("cs2x_x86_Avx512F_Xor_v512i32_v512i32")]
        public static extern Vector512<int> Xor(Vector512<int> left, Vector512<int> right);

        [CS2X.Native("cs2x_x86_Avx512F_Xor_v512u32_v512u32")]
        public static extern Vector512<uint> Xor(Vector512<uint> left, Vector512<uint> right);

        [CS2X.Native("cs2x_x86_Avx512F_Xor_v512i64_v512i64")]
        public static extern Vector512<long> Xor(Vector512<long> left, Vector512<long> right);

        [CS2X.Native("cs2x_x86_Avx512F_Xor_v512u64_v512u64")]
        public static extern Vector512<ulong> Xor(Vector512<ulong> left, Vector512<ulong> right);

        [CS2X.Native("cs2x_x86_Avx512F_AndNot_v512i8_v512i8")]
        public static extern Vector512<sbyte> AndNot(Vector512<sbyte> left, Vector512<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx512F_AndNot_v512u8_v512u8")]
        public static extern Vector512<byte> AndNot(Vector512<byte> left, Vector512<byte> right);

        [CS2X.Native("cs2x_x86_Avx512F_AndNot_v512i16_v512i16")]
        public static extern Vector512<short> AndNot(Vector512<short> left, Vector512<short> right);

        [CS2X.Native("cs2x_x86_Avx512F_AndNot_v512u16_v512u16")]
        public static extern Vector512<ushort> AndNot(Vector512<ushort> left, Vector512<ushort> right);

        [CS2X.Native("cs2x_x86_Avx512F_AndNot_v512i32_v512i32")]
        public static extern Vector512<int> AndNot(Vector512<int> left, Vector512<int> right);

        [CS2X.Native("cs2x_x86_Avx512F_AndNot_v512u32_v512u32")]
        public static extern Vector512<uint> AndNot(Vector512<uint> left, Vector512<uint> right);

        [CS2X.Native("cs2x_x86_Avx512F_AndNot_v512i64_v512i64")]
        public static extern Vector512<long> AndNot(Vector512<long> left, Vector512<long> right);

        [CS2X.Native("cs2x_x86_Avx512F_AndNot_v512u64_v512u64")]
        public static extern Vector512<ulong> AndNot(Vector512<ulong> left, Vector512<ulong> right);

        [CS2X.Native("cs2x_x86_Avx512F_Abs_v512i32")]
        public static extern Vector512<uint> Abs(Vector512<int> value);

        [CS2X.Native("cs2x_x86_Avx512F_Abs_v512i64")]
        public static extern Vector512<ulong> Abs(Vector512<long> value);

        [CS2X.Native("cs2x_x86_Avx512F_Max_v512i32_v512i32")]
        public static extern Vector512<int> Max(Vector512<int> left, Vector512<int> right);

        [CS2X.Native("cs2x_x86_Avx512F_Max_v512u32_v512u32")]
        public static extern Vector512<uint> Max(Vector512<uint> left, Vector512<uint> right);

        [CS2X.Native("cs2x_x86_Avx512F_Max_v512i64_v512i64")]
        public static extern Vector512<long> Max(Vector512<long> left, Vector512<long> right);

        [CS2X.Native("cs2x_x86_Avx512F_Max_v512u64_v512u64")]
        public static extern Vector512<ulong> Max(Vector512<ulong> left, Vector512<ulong> right);

        [CS2X.Native("cs2x_x86_Avx512F_Min_v512i32_v512i32")]
        public static extern Vector512<int> Min(Vector512<int> left, Vector512<int> right);

        [CS2X.Native("cs2x_x86_Avx512F_Min_v512u32_v512u32")]
        public static extern Vector512<uint> Min(Vector512<uint> left, Vector512<uint> right);

        [CS2X.Native("cs2x_x86_Avx512F_Min_v512i64_v512i64")]
        public static extern Vector512<long> Min(Vector512<long> left, Vector512<long> right);

        [CS2X.Native("cs2x_x86_Avx512F_Min_v512u64_v512u64")]
        public static extern Vector512<ulong> Min(Vector512<ulong> left, Vector512<ulong> right);

        [CS2X.Native("cs2x_x86_Avx512F_MultiplyLow_v512i32_v512i32")]
        public static extern Vector512<int> MultiplyLow(Vector512<int> left, Vector512<int> right);

        [CS2X.Native("cs2x_x86_Avx512F_MultiplyLow_v512u32_v512u32")]
        public static extern Vector512<uint> MultiplyLow(Vector512<uint> left, Vector512<uint> right);

        [CS2X.Native("cs2x_x86_Avx512F_Multiply_v512i32_v512i32")]
        public static extern Vector512<long> Multiply(Vector512<int> left, Vector512<int> right);

        [CS2X.Native("cs2x_x86_Avx512F_Multiply_v512u32_v512u32")]
        public static extern Vector512<ulong> Multiply(Vector512<uint> left, Vector512<uint> right);

        [CS2X.Native("cs2x_x86_Avx512F_CompareEqual_v512i32_v512i32")]
        public static extern Vector512<int> CompareEqual(Vector512<int> left, Vector512<int> right);

        [CS2X.Native("cs2x_x86_Avx512F_CompareEqual_v512u32_v512u32")]
        public static extern Vector512<uint> CompareEqual(Vector512<uint> left, Vector512<uint> right);

        [CS2X.Native("cs2x_x86_Avx512F_CompareEqual_v512i64_v512i64")]
        public static extern Vector512<long> CompareEqual(Vector512<long> left, Vector512<long> right);

        [CS2X.Native("cs2x_x86_Avx512F_CompareEqual_v512u64_v512u64")]
        public static extern Vector512<ulong> CompareEqual(Vector512<ulong> left, Vector512<ulong> right);

        [CS2X.Native("cs2x_x86_Avx512F_CompareGreaterThan_v512i32_v512i32")]
        public static extern Vector512<int> CompareGreaterThan(Vector512<int> left, Vector512<int> right);

        [CS2X.Native("cs2x_x86_Avx512F_CompareGreaterThan_v512u32_v512u32")]
        public static extern Vector512<uint> CompareGreaterThan(Vector512<uint> left, Vector512<uint> right);

        [CS2X.Native("cs2x_x86_Avx512F_CompareGreaterThan_v512i64_v512i64")]
        public static extern Vector512<long> CompareGreaterThan(Vector512<long> left, Vector512<long> right);

        [CS2X.Native("cs2x_x86_Avx512F_CompareGreaterThan_v512u64_v512u64")]
        public static extern Vector512<ulong> CompareGreaterThan(Vector512<ulong> left, Vector512<ulong> right);

        [CS2X.Native("cs2x_x86_Avx512F_CompareGreaterThanOrEqual_v512i32_v512i32")]
        public static extern Vector512<int> CompareGreaterThanOrEqual(Vector512<int> left, Vector512<int> right);

        [CS2X.Native("cs2x_x86_Avx512F_CompareGreaterThanOrEqual_v512u32_v512u32")]
        public static extern Vector512<uint> CompareGreaterThanOrEqual(Vector512<uint> left, Vector512<uint> right);

        [CS2X.Native("cs2x_x86_Avx512F_CompareGreaterThanOrEqual_v512i64_v512i64")]
        public static extern Vector512<long> CompareGreaterThanOrEqual(Vector512<long> left, Vector512<long> right);

        [CS2X.Native("cs2x_x86_Avx512F_CompareGreaterThanOrEqual_v512u64_v512u64")]
        public static extern Vector512<ulong> CompareGreaterThanOrEqual(Vector512<ulong> left, Vector512<ulong> right);

        [CS2X.Native("cs2x_x86_Avx512F_CompareLessThan_v512i32_v512i32")]
        public static extern Vector512<int> CompareLessThan(Vector512<int> left, Vector512<int> right);

        [CS2X.Native("cs2x_x86_Avx512F_CompareLessThan_v512u32_v512u32")]
        public static extern Vector512<uint> CompareLessThan(Vector512<uint> left, Vector512<uint> right);

        [CS2X.Native("cs2x_x86_Avx512F_CompareLessThan_v512i64_v512i64")]
        public static extern Vector512<long> CompareLessThan(Vector512<long> left, Vector512<long> right);

        [CS2X.Native("cs2x_x86_Avx512F_CompareLessThan_v512u64_v512u64")]
        public static extern Vector512<ulong> CompareLessThan(Vector512<ulong> left, Vector512<ulong> right);

        [CS2X.Native("cs2x_x86_Avx512F_CompareLessThanOrEqual_v512i32_v512i32")]
        public static extern Vector512<int> CompareLessThanOrEqual(Vector512<int> left, Vector512<int> right);

        [CS2X.Native("cs2x_x86_Avx512F_CompareLessThanOrEqual_v512u32_v512u32")]
        public static extern Vector512<uint> CompareLessThanOrEqual(Vector512<uint> left, Vector512<uint> right);

        [CS2X.Native("cs2x_x86_Avx512F_CompareLessThanOrEqual_v512i64_v512i64")]
        public static extern Vector512<long> CompareLessThanOrEqual(Vector512<long> left, Vector512<long> right);

        [CS2X.Native("cs2x_x86_Avx512F_CompareLessThanOrEqual_v512u64_v512u64")]
        public static extern Vector512<ulong> CompareLessThanOrEqual(Vector512<ulong> left, Vector512<ulong> right);

        [CS2X.Native("cs2x_x86_Avx512F_CompareNotEqual_v512i32_v512i32")]
        public static extern Vector512<int> CompareNotEqual(Vector512<int> left, Vector512<int> right);

        [CS2X.Native("cs2x_x86_Avx512F_CompareNotEqual_v512u32_v512u32")]
        public static extern Vector512<uint> CompareNotEqual(Vector512<uint> left, Vector512<uint> right);

        [CS2X.Native("cs2x_x86_Avx512F_CompareNotEqual_v512i64_v512i64")]
        public static extern Vector512<long> CompareNotEqual(Vector512<long> left, Vector512<long> right);

        [CS2X.Native("cs2x_x86_Avx512F_CompareNotEqual_v512u64_v512u64")]
        public static extern Vector512<ulong> CompareNotEqual(Vector512<ulong> left, Vector512<ulong> right);

        [CS2X.Native("cs2x_x86_Avx512F_BlendVariable_v512i32_v512i32_v512i32")]
        public static extern Vector512<int> BlendVariable(Vector512<int> left, Vector512<int> right, Vector512<int> mask);

        [CS2X.Native("cs2x_x86_Avx512F_BlendVariable_v512u32_v512u32_v512u32")]
        public static extern Vector512<uint> BlendVariable(Vector512<uint> left, Vector512<uint> right, Vector512<uint> mask);

        [CS2X.Native("cs2x_x86_Avx512F_BlendVariable_v512i64_v512i64_v512i64")]
        public static extern Vector512<long> BlendVariable(Vector512<long> left, Vector512<long> right, Vector512<long> mask);

        [CS2X.Native("cs2x_x86_Avx512F_BlendVariable_v512u64_v512u64_v512u64")]
        public static extern Vector512<ulong> BlendVariable(Vector512<ulong> left, Vector512<ulong> right, Vector512<ulong> mask);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftLeftLogical_v512i32_u8")]
        public static extern Vector512<int> ShiftLeftLogical(Vector512<int> value, byte count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftLeftLogical_v512i32_v128i32")]
        public static extern Vector512<int> ShiftLeftLogical(Vector512<int> value, Vector128<int> count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftLeftLogical_v512u32_u8")]
        public static extern Vector512<uint> ShiftLeftLogical(Vector512<uint> value, byte count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftLeftLogical_v512u32_v128u32")]
        public static extern Vector512<uint> ShiftLeftLogical(Vector512<uint> value, Vector128<uint> count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftLeftLogical_v512i64_u8")]
        public static extern Vector512<long> ShiftLeftLogical(Vector512<long> value, byte count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftLeftLogical_v512i64_v128i64")]
        public static extern Vector512<long> ShiftLeftLogical(Vector512<long> value, Vector128<long> count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftLeftLogical_v512u64_u8")]
        public static extern Vector512<ulong> ShiftLeftLogical(Vector512<ulong> value, byte count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftLeftLogical_v512u64_v128u64")]
        public static extern Vector512<ulong> ShiftLeftLogical(Vector512<ulong> value, Vector128<ulong> count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftRightLogical_v512i32_u8")]
        public static extern Vector512<int> ShiftRightLogical(Vector512<int> value, byte count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftRightLogical_v512i32_v128i32")]
        public static extern Vector512<int> ShiftRightLogical(Vector512<int> value, Vector128<int> count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftRightLogical_v512u32_u8")]
        public static extern Vector512<uint> ShiftRightLogical(Vector512<uint> value, byte count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftRightLogical_v512u32_v128u32")]
        public static extern Vector512<uint> ShiftRightLogical(Vector512<uint> value, Vector128<uint> count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftRightLogical_v512i64_u8")]
        public static extern Vector512<long> ShiftRightLogical(Vector512<long> value, byte count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftRightLogical_v512i64_v128i64")]
        public static extern Vector512<long> ShiftRightLogical(Vector512<long> value, Vector128<long> count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftRightLogical_v512u64_u8")]
        public static extern Vector512<ulong> ShiftRightLogical(Vector512<ulong> value, byte count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftRightLogical_v512u64_v128u64")]
        public static extern Vector512<ulong> ShiftRightLogical(Vector512<ulong> value, Vector128<ulong> count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftRightArithmetic_v512i32_u8")]
        public static extern Vector512<int> ShiftRightArithmetic(Vector512<int> value, byte count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftRightArithmetic_v512i32_v128i32")]
        public static extern Vector512<int> ShiftRightArithmetic(Vector512<int> value, Vector128<int> count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftRightArithmetic_v512i64_u8")]
        public static extern Vector512<long> ShiftRightArithmetic(Vector512<long> value, byte count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftRightArithmetic_v512i64_v128i64")]
        public static extern Vector512<long> ShiftRightArithmetic(Vector512<long> value, Vector128<long> count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftLeftLogicalVariable_v512i32_v512u32")]
        public static extern Vector512<int> ShiftLeftLogicalVariable(Vector512<int> value, Vector512<uint> count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftLeftLogicalVariable_v512u32_v512u32")]
        public static extern Vector512<uint> ShiftLeftLogicalVariable(Vector512<uint> value, Vector512<uint> count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftLeftLogicalVariable_v512i64_v512u64")]
        public static extern Vector512<long> ShiftLeftLogicalVariable(Vector512<long> value, Vector512<ulong> count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftLeftLogicalVariable_v512u64_v512u64")]
        public static extern Vector512<ulong> ShiftLeftLogicalVariable(Vector512<ulong> value, Vector512<ulong> count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftRightLogicalVariable_v512i32_v512u32")]
        public static extern Vector512<int> ShiftRightLogicalVariable(Vector512<int> value, Vector512<uint> count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftRightLogicalVariable_v512u32_v512u32")]
        public static extern Vector512<uint> ShiftRightLogicalVariable(Vector512<uint> value, Vector512<uint> count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftRightLogicalVariable_v512i64_v512u64")]
        public static extern Vector512<long> ShiftRightLogicalVariable(Vector512<long> value, Vector512<ulong> count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftRightLogicalVariable_v512u64_v512u64")]
        public static extern Vector512<ulong> ShiftRightLogicalVariable(Vector512<ulong> value, Vector512<ulong> count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftRightArithmeticVariable_v512i32_v512u32")]
        public static extern Vector512<int> ShiftRightArithmeticVariable(Vector512<int> value, Vector512<uint> count);

        [CS2X.Native("cs2x_x86_Avx512F_ShiftRightArithmeticVariable_v512i64_v512u64")]
        public static extern Vector512<long> ShiftRightArithmeticVariable(Vector512<long> value, Vector512<ulong> count);

        [CS2X.Native("cs2x_x86_Avx512F_RotateLeft_v512i32_u8")]
        public static extern Vector512<int> RotateLeft(Vector512<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_x86_Avx512F_RotateLeft_v512u32_u8")]
        public static extern Vector512<uint> RotateLeft(Vector512<uint> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_x86_Avx512F_RotateLeft_v512i64_u8")]
        public static extern Vector512<long> RotateLeft(Vector512<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_x86_Avx512F_RotateLeft_v512u64_u8")]
        public static extern Vector512<ulong> RotateLeft(Vector512<ulong> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_x86_Avx512F_RotateLeftVariable_v512i32_v512u32")]
        public static extern Vector512<int> RotateLeftVariable(Vector512<int> value, Vector512<uint> count);

        [CS2X.Native("cs2x_x86_Avx512F_RotateLeftVariable_v512u32_v512u32")]
        public static extern Vector512<uint> RotateLeftVariable(Vector512<uint> value, Vector512<uint> count);

        [CS2X.Native("cs2x_x86_Avx512F_RotateLeftVariable_v512i64_v512u64")]
        public static extern Vector512<long> RotateLeftVariable(Vector512<long> value, Vector512<ulong> count);

        [CS2X.Native("cs2x_x86_Avx512F_RotateLeftVariable_v512u64_v512u64")]
        public static extern Vector512<ulong> RotateLeftVariable(Vector512<ulong> value, Vector512<ulong> count);

        [CS2X.Native("cs2x_x86_Avx512F_RotateRight_v512i32_u8")]
        public static extern Vector512<int> RotateRight(Vector512<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_x86_Avx512F_RotateRight_v512u32_u8")]
        public static extern Vector512<uint> RotateRight(Vector512<uint> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_x86_Avx512F_RotateRight_v512i64_u8")]
        public static extern Vector512<long> RotateRight(Vector512<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_x86_Avx512F_RotateRight_v512u64_u8")]
        public static extern Vector512<ulong> RotateRight(Vector512<ulong> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_x86_Avx512F_RotateRightVariable_v512i32_v512u32")]
        public static extern Vector512<int> RotateRightVariable(Vector512<int> value, Vector512<uint> count);

        [CS2X.Native("cs2x_x86_Avx512F_RotateRightVariable_v512u32_v512u32")]
        public static extern Vector512<uint> RotateRightVariable(Vector512<uint> value, Vector512<uint> count);

        [CS2X.Native("cs2x_x86_Avx512F_RotateRightVariable_v512i64_v512u64")]
        public static extern Vector512<long> RotateRightVariable(Vector512<long> value, Vector512<ulong> count);

        [CS2X.Native("cs2x_x86_Avx512F_RotateRightVariable_v512u64_v512u64")]
        public static extern Vector512<ulong> RotateRightVariable(Vector512<ulong> value, Vector512<ulong> count);

        [CS2X.Native("cs2x_x86_Avx512F_Shuffle_v512i32_u8")]
        public static extern Vector512<int> Shuffle(Vector512<int> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_Shuffle_v512u32_u8")]
        public static extern Vector512<uint> Shuffle(Vector512<uint> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_Shuffle4x128_v512i32_v512i32_u8")]
        public static extern Vector512<int> Shuffle4x128(Vector512<int> left, Vector512<int> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_Shuffle4x128_v512u32_v512u32_u8")]
        public static extern Vector512<uint> Shuffle4x128(Vector512<uint> left, Vector512<uint> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_Shuffle4x128_v512i64_v512i64_u8")]
        public static extern Vector512<long> Shuffle4x128(Vector512<long> left, Vector512<long> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_Shuffle4x128_v512u64_v512u64_u8")]
        public static extern Vector512<ulong> Shuffle4x128(Vector512<ulong> left, Vector512<ulong> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_TernaryLogic_v512i8_v512i8_v512i8_u8")]
        public static extern Vector512<sbyte> TernaryLogic(Vector512<sbyte> a, Vector512<sbyte> b, Vector512<sbyte> c, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_TernaryLogic_v512u8_v512u8_v512u8_u8")]
        public static extern Vector512<byte> TernaryLogic(Vector512<byte> a, Vector512<byte> b, Vector512<byte> c, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_TernaryLogic_v512i16_v512i16_v512i16_u8")]
        public static extern Vector512<short> TernaryLogic(Vector512<short> a, Vector512<short> b, Vector512<short> c, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_TernaryLogic_v512u16_v512u16_v512u16_u8")]
        public static extern Vector512<ushort> TernaryLogic(Vector512<ushort> a, Vector512<ushort> b, Vector512<ushort> c, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_TernaryLogic_v512i32_v512i32_v512i32_u8")]
        public static extern Vector512<int> TernaryLogic(Vector512<int> a, Vector512<int> b, Vector512<int> c, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_TernaryLogic_v512u32_v512u32_v512u32_u8")]
        public static extern Vector512<uint> TernaryLogic(Vector512<uint> a, Vector512<uint> b, Vector512<uint> c, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_TernaryLogic_v512i64_v512i64_v512i64_u8")]
        public static extern Vector512<long> TernaryLogic(Vector512<long> a, Vector512<long> b, Vector512<long> c, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_TernaryLogic_v512u64_v512u64_v512u64_u8")]
        public static extern Vector512<ulong> TernaryLogic(Vector512<ulong> a, Vector512<ulong> b, Vector512<ulong> c, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_AlignRight32_v512i32_v512i32_u8")]
        public static extern Vector512<int> AlignRight32(Vector512<int> left, Vector512<int> right, [ConstantExpected] byte mask);

        [CS2X.Native("cs2x_x86_Avx512F_AlignRight32_v512u32_v512u32_u8")]
        public static extern Vector512<uint> AlignRight32(Vector512<uint> left, Vector512<uint> right, [ConstantExpected] byte mask);

        [CS2X.Native("cs2x_x86_Avx512F_AlignRight64_v512i64_v512i64_u8")]
        public static extern Vector512<long> AlignRight64(Vector512<long> left, Vector512<long> right, [ConstantExpected] byte mask);

        [CS2X.Native("cs2x_x86_Avx512F_AlignRight64_v512u64_v512u64_u8")]
        public static extern Vector512<ulong> AlignRight64(Vector512<ulong> left, Vector512<ulong> right, [ConstantExpected] byte mask);

        [CS2X.Native("cs2x_x86_Avx512F_UnpackHigh_v512i32_v512i32")]
        public static extern Vector512<int> UnpackHigh(Vector512<int> left, Vector512<int> right);

        [CS2X.Native("cs2x_x86_Avx512F_UnpackHigh_v512u32_v512u32")]
        public static extern Vector512<uint> UnpackHigh(Vector512<uint> left, Vector512<uint> right);

        [CS2X.Native("cs2x_x86_Avx512F_UnpackHigh_v512i64_v512i64")]
        public static extern Vector512<long> UnpackHigh(Vector512<long> left, Vector512<long> right);

        [CS2X.Native("cs2x_x86_Avx512F_UnpackHigh_v512u64_v512u64")]
        public static extern Vector512<ulong> UnpackHigh(Vector512<ulong> left, Vector512<ulong> right);

        [CS2X.Native("cs2x_x86_Avx512F_UnpackLow_v512i32_v512i32")]
        public static extern Vector512<int> UnpackLow(Vector512<int> left, Vector512<int> right);

        [CS2X.Native("cs2x_x86_Avx512F_UnpackLow_v512u32_v512u32")]
        public static extern Vector512<uint> UnpackLow(Vector512<uint> left, Vector512<uint> right);

        [CS2X.Native("cs2x_x86_Avx512F_UnpackLow_v512i64_v512i64")]
        public static extern Vector512<long> UnpackLow(Vector512<long> left, Vector512<long> right);

        [CS2X.Native("cs2x_x86_Avx512F_UnpackLow_v512u64_v512u64")]
        public static extern Vector512<ulong> UnpackLow(Vector512<ulong> left, Vector512<ulong> right);

        [CS2X.Native("cs2x_x86_Avx512F_BroadcastScalarToVector512_v128i32")]
        public static extern Vector512<int> BroadcastScalarToVector512(Vector128<int> value);

        [CS2X.Native("cs2x_x86_Avx512F_BroadcastScalarToVector512_v128u32")]
        public static extern Vector512<uint> BroadcastScalarToVector512(Vector128<uint> value);

        [CS2X.Native("cs2x_x86_Avx512F_BroadcastScalarToVector512_v128i64")]
        public static extern Vector512<long> BroadcastScalarToVector512(Vector128<long> value);

        [CS2X.Native("cs2x_x86_Avx512F_BroadcastScalarToVector512_v128u64")]
        public static extern Vector512<ulong> BroadcastScalarToVector512(Vector128<ulong> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512Single_v512i32")]
        public static extern Vector512<float> ConvertToVector512Single(Vector512<int> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512Single_v512u32")]
        public static extern Vector512<float> ConvertToVector512Single(Vector512<uint> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512Int32_v512f32")]
        public static extern Vector512<int> ConvertToVector512Int32(Vector512<float> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512Int32WithTruncation_v512f32")]
        public static extern Vector512<int> ConvertToVector512Int32WithTruncation(Vector512<float> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512UInt32_v512f32")]
        public static extern Vector512<uint> ConvertToVector512UInt32(Vector512<float> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512UInt32WithTruncation_v512f32")]
        public static extern Vector512<uint> ConvertToVector512UInt32WithTruncation(Vector512<float> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512Double_v256f32")]
        public static extern Vector512<double> ConvertToVector512Double(Vector256<float> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512Double_v256i32")]
        public static extern Vector512<double> ConvertToVector512Double(Vector256<int> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512Double_v256u32")]
        public static extern Vector512<double> ConvertToVector512Double(Vector256<uint> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector256Single_v512f64")]
        public static extern Vector256<float> ConvertToVector256Single(Vector512<double> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector256Int32_v512f64")]
        public static extern Vector256<int> ConvertToVector256Int32(Vector512<double> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector256Int32WithTruncation_v512f64")]
        public static extern Vector256<int> ConvertToVector256Int32WithTruncation(Vector512<double> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector256UInt32_v512f64")]
        public static extern Vector256<uint> ConvertToVector256UInt32(Vector512<double> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector256UInt32WithTruncation_v512f64")]
        public static extern Vector256<uint> ConvertToVector256UInt32WithTruncation(Vector512<double> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512Int32_v128i8")]
        public static extern Vector512<int> ConvertToVector512Int32(Vector128<sbyte> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512Int32_v128u8")]
        public static extern Vector512<int> ConvertToVector512Int32(Vector128<byte> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512Int32_v256i16")]
        public static extern Vector512<int> ConvertToVector512Int32(Vector256<short> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512Int32_v256u16")]
        public static extern Vector512<int> ConvertToVector512Int32(Vector256<ushort> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512UInt32_v128i8")]
        public static extern Vector512<uint> ConvertToVector512UInt32(Vector128<sbyte> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512UInt32_v128u8")]
        public static extern Vector512<uint> ConvertToVector512UInt32(Vector128<byte> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512UInt32_v256i16")]
        public static extern Vector512<uint> ConvertToVector512UInt32(Vector256<short> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512UInt32_v256u16")]
        public static extern Vector512<uint> ConvertToVector512UInt32(Vector256<ushort> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512Int64_v128i8")]
        public static extern Vector512<long> ConvertToVector512Int64(Vector128<sbyte> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512Int64_v128u8")]
        public static extern Vector512<long> ConvertToVector512Int64(Vector128<byte> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512Int64_v128i16")]
        public static extern Vector512<long> ConvertToVector512Int64(Vector128<short> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512Int64_v128u16")]
        public static extern Vector512<long> ConvertToVector512Int64(Vector128<ushort> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512Int64_v256i32")]
        public static extern Vector512<long> ConvertToVector512Int64(Vector256<int> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512Int64_v256u32")]
        public static extern Vector512<long> ConvertToVector512Int64(Vector256<uint> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512UInt64_v128i8")]
        public static extern Vector512<ulong> ConvertToVector512UInt64(Vector128<sbyte> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512UInt64_v128u8")]
        public static extern Vector512<ulong> ConvertToVector512UInt64(Vector128<byte> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512UInt64_v128i16")]
        public static extern Vector512<ulong> ConvertToVector512UInt64(Vector128<short> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512UInt64_v128u16")]
        public static extern Vector512<ulong> ConvertToVector512UInt64(Vector128<ushort> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512UInt64_v256i32")]
        public static extern Vector512<ulong> ConvertToVector512UInt64(Vector256<int> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512UInt64_v256u32")]
        public static extern Vector512<ulong> ConvertToVector512UInt64(Vector256<uint> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector256Int32_v512i64")]
        public static extern Vector256<int> ConvertToVector256Int32(Vector512<long> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector256Int32_v512u64")]
        public static extern Vector256<int> ConvertToVector256Int32(Vector512<ulong> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector256UInt32_v512i64")]
        public static extern Vector256<uint> ConvertToVector256UInt32(Vector512<long> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector256UInt32_v512u64")]
        public static extern Vector256<uint> ConvertToVector256UInt32(Vector512<ulong> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector256Int32WithSaturation_v512i64")]
        public static extern Vector256<int> ConvertToVector256Int32WithSaturation(Vector512<long> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector256UInt32WithSaturation_v512u64")]
        public static extern Vector256<uint> ConvertToVector256UInt32WithSaturation(Vector512<ulong> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector256Int16_v512i32")]
        public static extern Vector256<short> ConvertToVector256Int16(Vector512<int> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector256Int16_v512u32")]
        public static extern Vector256<short> ConvertToVector256Int16(Vector512<uint> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector256UInt16_v512i32")]
        public static extern Vector256<ushort> ConvertToVector256UInt16(Vector512<int> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector256UInt16_v512u32")]
        public static extern Vector256<ushort> ConvertToVector256UInt16(Vector512<uint> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector256Int16WithSaturation_v512i32")]
        public static extern Vector256<short> ConvertToVector256Int16WithSaturation(Vector512<int> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector256UInt16WithSaturation_v512u32")]
        public static extern Vector256<ushort> ConvertToVector256UInt16WithSaturation(Vector512<uint> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector128Byte_v512i32")]
        public static extern Vector128<byte> ConvertToVector128Byte(Vector512<int> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector128Byte_v512u32")]
        public static extern Vector128<byte> ConvertToVector128Byte(Vector512<uint> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector128Byte_v512i64")]
        public static extern Vector128<byte> ConvertToVector128Byte(Vector512<long> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector128Byte_v512u64")]
        public static extern Vector128<byte> ConvertToVector128Byte(Vector512<ulong> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector128SByte_v512i32")]
        public static extern Vector128<sbyte> ConvertToVector128SByte(Vector512<int> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector128SByte_v512i64")]
        public static extern Vector128<sbyte> ConvertToVector128SByte(Vector512<long> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector128Int16_v512i64")]
        public static extern Vector128<short> ConvertToVector128Int16(Vector512<long> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector128UInt16_v512u64")]
        public static extern Vector128<ushort> ConvertToVector128UInt16(Vector512<ulong> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector128ByteWithSaturation_v512u32")]
        public static extern Vector128<byte> ConvertToVector128ByteWithSaturation(Vector512<uint> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector128SByteWithSaturation_v512i32")]
        public static extern Vector128<sbyte> ConvertToVector128SByteWithSaturation(Vector512<int> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector128ByteWithSaturation_v512u64")]
        public static extern Vector128<byte> ConvertToVector128ByteWithSaturation(Vector512<ulong> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector128SByteWithSaturation_v512i64")]
        public static extern Vector128<sbyte> ConvertToVector128SByteWithSaturation(Vector512<long> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector128Int16WithSaturation_v512i64")]
        public static extern Vector128<short> ConvertToVector128Int16WithSaturation(Vector512<long> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector128UInt16WithSaturation_v512u64")]
        public static extern Vector128<ushort> ConvertToVector128UInt16WithSaturation(Vector512<ulong> value);

        [CS2X.Native("cs2x_x86_Avx512F_ExtractVector256_v512i8_u8")]
        public static extern Vector256<sbyte> ExtractVector256(Vector512<sbyte> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_InsertVector256_v512i8_v256i8_u8")]
        public static extern Vector512<sbyte> InsertVector256(Vector512<sbyte> value, Vector256<sbyte> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_ExtractVector128_v512i8_u8")]
        public static extern Vector128<sbyte> ExtractVector128(Vector512<sbyte> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_InsertVector128_v512i8_v128i8_u8")]
        public static extern Vector512<sbyte> InsertVector128(Vector512<sbyte> value, Vector128<sbyte> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_ExtractVector256_v512u8_u8")]
        public static extern Vector256<byte> ExtractVector256(Vector512<byte> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_InsertVector256_v512u8_v256u8_u8")]
        public static extern Vector512<byte> InsertVector256(Vector512<byte> value, Vector256<byte> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_ExtractVector128_v512u8_u8")]
        public static extern Vector128<byte> ExtractVector128(Vector512<byte> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_InsertVector128_v512u8_v128u8_u8")]
        public static extern Vector512<byte> InsertVector128(Vector512<byte> value, Vector128<byte> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_ExtractVector256_v512i16_u8")]
        public static extern Vector256<short> ExtractVector256(Vector512<short> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_InsertVector256_v512i16_v256i16_u8")]
        public static extern Vector512<short> InsertVector256(Vector512<short> value, Vector256<short> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_ExtractVector128_v512i16_u8")]
        public static extern Vector128<short> ExtractVector128(Vector512<short> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_InsertVector128_v512i16_v128i16_u8")]
        public static extern Vector512<short> InsertVector128(Vector512<short> value, Vector128<short> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_ExtractVector256_v512u16_u8")]
        public static extern Vector256<ushort> ExtractVector256(Vector512<ushort> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_InsertVector256_v512u16_v256u16_u8")]
        public static extern Vector512<ushort> InsertVector256(Vector512<ushort> value, Vector256<ushort> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_ExtractVector128_v512u16_u8")]
        public static extern Vector128<ushort> ExtractVector128(Vector512<ushort> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_InsertVector128_v512u16_v128u16_u8")]
        public static extern Vector512<ushort> InsertVector128(Vector512<ushort> value, Vector128<ushort> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_ExtractVector256_v512i32_u8")]
        public static extern Vector256<int> ExtractVector256(Vector512<int> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_InsertVector256_v512i32_v256i32_u8")]
        public static extern Vector512<int> InsertVector256(Vector512<int> value, Vector256<int> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_ExtractVector128_v512i32_u8")]
        public static extern Vector128<int> ExtractVector128(Vector512<int> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_InsertVector128_v512i32_v128i32_u8")]
        public static extern Vector512<int> InsertVector128(Vector512<int> value, Vector128<int> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_ExtractVector256_v512u32_u8")]
        public static extern Vector256<uint> ExtractVector256(Vector512<uint> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_InsertVector256_v512u32_v256u32_u8")]
        public static extern Vector512<uint> InsertVector256(Vector512<uint> value, Vector256<uint> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_ExtractVector128_v512u32_u8")]
        public static extern Vector128<uint> ExtractVector128(Vector512<uint> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_InsertVector128_v512u32_v128u32_u8")]
        public static extern Vector512<uint> InsertVector128(Vector512<uint> value, Vector128<uint> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_ExtractVector256_v512i64_u8")]
        public static extern Vector256<long> ExtractVector256(Vector512<long> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_InsertVector256_v512i64_v256i64_u8")]
        public static extern Vector512<long> InsertVector256(Vector512<long> value, Vector256<long> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_ExtractVector128_v512i64_u8")]
        public static extern Vector128<long> ExtractVector128(Vector512<long> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_InsertVector128_v512i64_v128i64_u8")]
        public static extern Vector512<long> InsertVector128(Vector512<long> value, Vector128<long> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_ExtractVector256_v512u64_u8")]
        public static extern Vector256<ulong> ExtractVector256(Vector512<ulong> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_InsertVector256_v512u64_v256u64_u8")]
        public static extern Vector512<ulong> InsertVector256(Vector512<ulong> value, Vector256<ulong> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_ExtractVector128_v512u64_u8")]
        public static extern Vector128<ulong> ExtractVector128(Vector512<ulong> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_InsertVector128_v512u64_v128u64_u8")]
        public static extern Vector512<ulong> InsertVector128(Vector512<ulong> value, Vector128<ulong> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_ExtractVector256_v512f64_u8")]
        public static extern Vector256<double> ExtractVector256(Vector512<double> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_InsertVector256_v512f64_v256f64_u8")]
        public static extern Vector512<double> InsertVector256(Vector512<double> value, Vector256<double> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_ExtractVector128_v512f32_u8")]
        public static extern Vector128<float> ExtractVector128(Vector512<float> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_InsertVector128_v512f32_v128f32_u8")]
        public static extern Vector512<float> InsertVector128(Vector512<float> value, Vector128<float> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_ExtractVector256_v512f32_u8")]
        public static extern Vector256<float> ExtractVector256(Vector512<float> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_InsertVector256_v512f32_v256f32_u8")]
        public static extern Vector512<float> InsertVector256(Vector512<float> value, Vector256<float> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_ExtractVector128_v512f64_u8")]
        public static extern Vector128<double> ExtractVector128(Vector512<double> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_InsertVector128_v512f64_v128f64_u8")]
        public static extern Vector512<double> InsertVector128(Vector512<double> value, Vector128<double> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToUInt32_v128f32")]
        public static extern uint ConvertToUInt32(Vector128<float> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToUInt32_v128f64")]
        public static extern uint ConvertToUInt32(Vector128<double> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToUInt32WithTruncation_v128f32")]
        public static extern uint ConvertToUInt32WithTruncation(Vector128<float> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToUInt32WithTruncation_v128f64")]
        public static extern uint ConvertToUInt32WithTruncation(Vector128<double> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertScalarToVector128Single_v128f32_u32")]
        public static extern Vector128<float> ConvertScalarToVector128Single(Vector128<float> upper, uint value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertScalarToVector128Double_v128f64_u32")]
        public static extern Vector128<double> ConvertScalarToVector128Double(Vector128<double> upper, uint value);

        [CS2X.Native("cs2x_x86_Avx512F_Compress_v512f64_v512f64_v512f64")]
        public static extern Vector512<double> Compress(Vector512<double> merge, Vector512<double> mask, Vector512<double> value);

        [CS2X.Native("cs2x_x86_Avx512F_Compress_v512i32_v512i32_v512i32")]
        public static extern Vector512<int> Compress(Vector512<int> merge, Vector512<int> mask, Vector512<int> value);

        [CS2X.Native("cs2x_x86_Avx512F_Compress_v512i64_v512i64_v512i64")]
        public static extern Vector512<long> Compress(Vector512<long> merge, Vector512<long> mask, Vector512<long> value);

        [CS2X.Native("cs2x_x86_Avx512F_Compress_v512f32_v512f32_v512f32")]
        public static extern Vector512<float> Compress(Vector512<float> merge, Vector512<float> mask, Vector512<float> value);

        [CS2X.Native("cs2x_x86_Avx512F_Compress_v512u32_v512u32_v512u32")]
        public static extern Vector512<uint> Compress(Vector512<uint> merge, Vector512<uint> mask, Vector512<uint> value);

        [CS2X.Native("cs2x_x86_Avx512F_Compress_v512u64_v512u64_v512u64")]
        public static extern Vector512<ulong> Compress(Vector512<ulong> merge, Vector512<ulong> mask, Vector512<ulong> value);

        [CS2X.Native("cs2x_x86_Avx512F_Expand_v512f64_v512f64_v512f64")]
        public static extern Vector512<double> Expand(Vector512<double> merge, Vector512<double> mask, Vector512<double> value);

        [CS2X.Native("cs2x_x86_Avx512F_Expand_v512i32_v512i32_v512i32")]
        public static extern Vector512<int> Expand(Vector512<int> merge, Vector512<int> mask, Vector512<int> value);

        [CS2X.Native("cs2x_x86_Avx512F_Expand_v512i64_v512i64_v512i64")]
        public static extern Vector512<long> Expand(Vector512<long> merge, Vector512<long> mask, Vector512<long> value);

        [CS2X.Native("cs2x_x86_Avx512F_Expand_v512f32_v512f32_v512f32")]
        public static extern Vector512<float> Expand(Vector512<float> merge, Vector512<float> mask, Vector512<float> value);

        [CS2X.Native("cs2x_x86_Avx512F_Expand_v512u32_v512u32_v512u32")]
        public static extern Vector512<uint> Expand(Vector512<uint> merge, Vector512<uint> mask, Vector512<uint> value);

        [CS2X.Native("cs2x_x86_Avx512F_Expand_v512u64_v512u64_v512u64")]
        public static extern Vector512<ulong> Expand(Vector512<ulong> merge, Vector512<ulong> mask, Vector512<ulong> value);

        [CS2X.Native("cs2x_x86_Avx512F_MoveMask_v128u8")]
        public static new extern int MoveMask(Vector128<byte> value);

        [CS2X.Native("cs2x_x86_Avx512F_MoveMask_v128i8")]
        public static new extern int MoveMask(Vector128<sbyte> value);

        [CS2X.Native("cs2x_x86_Avx512F_MoveMask_v256i16")]
        public static extern int MoveMask(Vector256<short> value);

        [CS2X.Native("cs2x_x86_Avx512F_MoveMask_v256u16")]
        public static extern int MoveMask(Vector256<ushort> value);

        [CS2X.Native("cs2x_x86_Avx512F_MoveMask_v512i32")]
        public static extern int MoveMask(Vector512<int> value);

        [CS2X.Native("cs2x_x86_Avx512F_MoveMask_v512f32")]
        public static extern int MoveMask(Vector512<float> value);

        [CS2X.Native("cs2x_x86_Avx512F_MoveMask_v512u32")]
        public static extern int MoveMask(Vector512<uint> value);

        [CS2X.Native("cs2x_x86_Avx512F_Fixup_v512f64_v512f64_v512i64_u8")]
        public static extern Vector512<double> Fixup(Vector512<double> left, Vector512<double> right, Vector512<long> table, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_Fixup_v512f32_v512f32_v512i32_u8")]
        public static extern Vector512<float> Fixup(Vector512<float> left, Vector512<float> right, Vector512<int> table, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_GetMantissa_v512f64_u8")]
        public static extern Vector512<double> GetMantissa(Vector512<double> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_GetMantissa_v512f32_u8")]
        public static extern Vector512<float> GetMantissa(Vector512<float> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_TernaryLogic_v512f64_v512f64_v512f64_u8")]
        public static extern Vector512<double> TernaryLogic(Vector512<double> a, Vector512<double> b, Vector512<double> c, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_TernaryLogic_v512f32_v512f32_v512f32_u8")]
        public static extern Vector512<float> TernaryLogic(Vector512<float> a, Vector512<float> b, Vector512<float> c, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_Add_v512f64_v512f64_rm")]
        public static extern Vector512<double> Add(Vector512<double> left, Vector512<double> right, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_Add_v512f32_v512f32_rm")]
        public static extern Vector512<float> Add(Vector512<float> left, Vector512<float> right, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_AddScalar_v128f64_v128f64_rm")]
        public static extern Vector128<double> AddScalar(Vector128<double> left, Vector128<double> right, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_AddScalar_v128f32_v128f32_rm")]
        public static extern Vector128<float> AddScalar(Vector128<float> left, Vector128<float> right, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertScalarToVector128Single_v128f32_i32_rm")]
        public static extern Vector128<float> ConvertScalarToVector128Single(Vector128<float> upper, int value, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertScalarToVector128Single_v128f32_v128f64_rm")]
        public static extern Vector128<float> ConvertScalarToVector128Single(Vector128<float> upper, Vector128<double> value, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertScalarToVector128Single_v128f32_u32_rm")]
        public static extern Vector128<float> ConvertScalarToVector128Single(Vector128<float> upper, uint value, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToInt32_v128f64_rm")]
        public static extern int ConvertToInt32(Vector128<double> value, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToInt32_v128f32_rm")]
        public static extern int ConvertToInt32(Vector128<float> value, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToUInt32_v128f64_rm")]
        public static extern uint ConvertToUInt32(Vector128<double> value, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToUInt32_v128f32_rm")]
        public static extern uint ConvertToUInt32(Vector128<float> value, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector128Int16_v512u64")]
        public static extern Vector128<short> ConvertToVector128Int16(Vector512<ulong> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector128SByte_v512u32")]
        public static extern Vector128<sbyte> ConvertToVector128SByte(Vector512<uint> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector128SByte_v512u64")]
        public static extern Vector128<sbyte> ConvertToVector128SByte(Vector512<ulong> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector128UInt16_v512i64")]
        public static extern Vector128<ushort> ConvertToVector128UInt16(Vector512<long> value);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector256Int32_v512f64_rm")]
        public static extern Vector256<int> ConvertToVector256Int32(Vector512<double> value, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector256Single_v512f64_rm")]
        public static extern Vector256<float> ConvertToVector256Single(Vector512<double> value, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector256UInt32_v512f64_rm")]
        public static extern Vector256<uint> ConvertToVector256UInt32(Vector512<double> value, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512Int32_v512f32_rm")]
        public static extern Vector512<int> ConvertToVector512Int32(Vector512<float> value, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512Single_v512i32_rm")]
        public static extern Vector512<float> ConvertToVector512Single(Vector512<int> value, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512Single_v512u32_rm")]
        public static extern Vector512<float> ConvertToVector512Single(Vector512<uint> value, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_ConvertToVector512UInt32_v512f32_rm")]
        public static extern Vector512<uint> ConvertToVector512UInt32(Vector512<float> value, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_Divide_v512f64_v512f64_rm")]
        public static extern Vector512<double> Divide(Vector512<double> left, Vector512<double> right, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_Divide_v512f32_v512f32_rm")]
        public static extern Vector512<float> Divide(Vector512<float> left, Vector512<float> right, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_DivideScalar_v128f64_v128f64_rm")]
        public static extern Vector128<double> DivideScalar(Vector128<double> left, Vector128<double> right, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_DivideScalar_v128f32_v128f32_rm")]
        public static extern Vector128<float> DivideScalar(Vector128<float> left, Vector128<float> right, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_FixupScalar_v128f64_v128f64_v128i64_u8")]
        public static extern Vector128<double> FixupScalar(Vector128<double> left, Vector128<double> right, Vector128<long> table, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_FixupScalar_v128f32_v128f32_v128i32_u8")]
        public static extern Vector128<float> FixupScalar(Vector128<float> left, Vector128<float> right, Vector128<int> table, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplyAdd_v512f64_v512f64_v512f64_rm")]
        public static extern Vector512<double> FusedMultiplyAdd(Vector512<double> a, Vector512<double> b, Vector512<double> c, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplyAdd_v512f32_v512f32_v512f32_rm")]
        public static extern Vector512<float> FusedMultiplyAdd(Vector512<float> a, Vector512<float> b, Vector512<float> c, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplyAddNegated_v512f64_v512f64_v512f64_rm")]
        public static extern Vector512<double> FusedMultiplyAddNegated(Vector512<double> a, Vector512<double> b, Vector512<double> c, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplyAddNegated_v512f32_v512f32_v512f32_rm")]
        public static extern Vector512<float> FusedMultiplyAddNegated(Vector512<float> a, Vector512<float> b, Vector512<float> c, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplyAddNegatedScalar_v128f64_v128f64_v128f64_rm")]
        public static extern Vector128<double> FusedMultiplyAddNegatedScalar(Vector128<double> a, Vector128<double> b, Vector128<double> c, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplyAddNegatedScalar_v128f32_v128f32_v128f32_rm")]
        public static extern Vector128<float> FusedMultiplyAddNegatedScalar(Vector128<float> a, Vector128<float> b, Vector128<float> c, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplyAddScalar_v128f64_v128f64_v128f64_rm")]
        public static extern Vector128<double> FusedMultiplyAddScalar(Vector128<double> a, Vector128<double> b, Vector128<double> c, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplyAddScalar_v128f32_v128f32_v128f32_rm")]
        public static extern Vector128<float> FusedMultiplyAddScalar(Vector128<float> a, Vector128<float> b, Vector128<float> c, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplyAddSubtract_v512f64_v512f64_v512f64_rm")]
        public static extern Vector512<double> FusedMultiplyAddSubtract(Vector512<double> a, Vector512<double> b, Vector512<double> c, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplyAddSubtract_v512f32_v512f32_v512f32_rm")]
        public static extern Vector512<float> FusedMultiplyAddSubtract(Vector512<float> a, Vector512<float> b, Vector512<float> c, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplySubtract_v512f64_v512f64_v512f64_rm")]
        public static extern Vector512<double> FusedMultiplySubtract(Vector512<double> a, Vector512<double> b, Vector512<double> c, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplySubtract_v512f32_v512f32_v512f32_rm")]
        public static extern Vector512<float> FusedMultiplySubtract(Vector512<float> a, Vector512<float> b, Vector512<float> c, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplySubtractAdd_v512f64_v512f64_v512f64_rm")]
        public static extern Vector512<double> FusedMultiplySubtractAdd(Vector512<double> a, Vector512<double> b, Vector512<double> c, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplySubtractAdd_v512f32_v512f32_v512f32_rm")]
        public static extern Vector512<float> FusedMultiplySubtractAdd(Vector512<float> a, Vector512<float> b, Vector512<float> c, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplySubtractNegated_v512f64_v512f64_v512f64_rm")]
        public static extern Vector512<double> FusedMultiplySubtractNegated(Vector512<double> a, Vector512<double> b, Vector512<double> c, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplySubtractNegated_v512f32_v512f32_v512f32_rm")]
        public static extern Vector512<float> FusedMultiplySubtractNegated(Vector512<float> a, Vector512<float> b, Vector512<float> c, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplySubtractNegatedScalar_v128f64_v128f64_v128f64_rm")]
        public static extern Vector128<double> FusedMultiplySubtractNegatedScalar(Vector128<double> a, Vector128<double> b, Vector128<double> c, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplySubtractNegatedScalar_v128f32_v128f32_v128f32_rm")]
        public static extern Vector128<float> FusedMultiplySubtractNegatedScalar(Vector128<float> a, Vector128<float> b, Vector128<float> c, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplySubtractScalar_v128f64_v128f64_v128f64_rm")]
        public static extern Vector128<double> FusedMultiplySubtractScalar(Vector128<double> a, Vector128<double> b, Vector128<double> c, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_FusedMultiplySubtractScalar_v128f32_v128f32_v128f32_rm")]
        public static extern Vector128<float> FusedMultiplySubtractScalar(Vector128<float> a, Vector128<float> b, Vector128<float> c, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_GetExponentScalar_v128f64")]
        public static extern Vector128<double> GetExponentScalar(Vector128<double> value);

        [CS2X.Native("cs2x_x86_Avx512F_GetExponentScalar_v128f64_v128f64")]
        public static extern Vector128<double> GetExponentScalar(Vector128<double> upper, Vector128<double> value);

        [CS2X.Native("cs2x_x86_Avx512F_GetExponentScalar_v128f32")]
        public static extern Vector128<float> GetExponentScalar(Vector128<float> value);

        [CS2X.Native("cs2x_x86_Avx512F_GetExponentScalar_v128f32_v128f32")]
        public static extern Vector128<float> GetExponentScalar(Vector128<float> upper, Vector128<float> value);

        [CS2X.Native("cs2x_x86_Avx512F_GetMantissaScalar_v128f64_u8")]
        public static extern Vector128<double> GetMantissaScalar(Vector128<double> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_GetMantissaScalar_v128f64_v128f64_u8")]
        public static extern Vector128<double> GetMantissaScalar(Vector128<double> upper, Vector128<double> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_GetMantissaScalar_v128f32_u8")]
        public static extern Vector128<float> GetMantissaScalar(Vector128<float> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_GetMantissaScalar_v128f32_v128f32_u8")]
        public static extern Vector128<float> GetMantissaScalar(Vector128<float> upper, Vector128<float> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_Multiply_v512f64_v512f64_rm")]
        public static extern Vector512<double> Multiply(Vector512<double> left, Vector512<double> right, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_Multiply_v512f32_v512f32_rm")]
        public static extern Vector512<float> Multiply(Vector512<float> left, Vector512<float> right, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_MultiplyScalar_v128f64_v128f64_rm")]
        public static extern Vector128<double> MultiplyScalar(Vector128<double> left, Vector128<double> right, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_MultiplyScalar_v128f32_v128f32_rm")]
        public static extern Vector128<float> MultiplyScalar(Vector128<float> left, Vector128<float> right, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_Reciprocal14Scalar_v128f64")]
        public static extern Vector128<double> Reciprocal14Scalar(Vector128<double> value);

        [CS2X.Native("cs2x_x86_Avx512F_Reciprocal14Scalar_v128f64_v128f64")]
        public static extern Vector128<double> Reciprocal14Scalar(Vector128<double> upper, Vector128<double> value);

        [CS2X.Native("cs2x_x86_Avx512F_Reciprocal14Scalar_v128f32")]
        public static extern Vector128<float> Reciprocal14Scalar(Vector128<float> value);

        [CS2X.Native("cs2x_x86_Avx512F_Reciprocal14Scalar_v128f32_v128f32")]
        public static extern Vector128<float> Reciprocal14Scalar(Vector128<float> upper, Vector128<float> value);

        [CS2X.Native("cs2x_x86_Avx512F_ReciprocalSqrt14Scalar_v128f64")]
        public static extern Vector128<double> ReciprocalSqrt14Scalar(Vector128<double> value);

        [CS2X.Native("cs2x_x86_Avx512F_ReciprocalSqrt14Scalar_v128f64_v128f64")]
        public static extern Vector128<double> ReciprocalSqrt14Scalar(Vector128<double> upper, Vector128<double> value);

        [CS2X.Native("cs2x_x86_Avx512F_ReciprocalSqrt14Scalar_v128f32")]
        public static extern Vector128<float> ReciprocalSqrt14Scalar(Vector128<float> value);

        [CS2X.Native("cs2x_x86_Avx512F_ReciprocalSqrt14Scalar_v128f32_v128f32")]
        public static extern Vector128<float> ReciprocalSqrt14Scalar(Vector128<float> upper, Vector128<float> value);

        [CS2X.Native("cs2x_x86_Avx512F_RoundScaleScalar_v128f64_u8")]
        public static extern Vector128<double> RoundScaleScalar(Vector128<double> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_RoundScaleScalar_v128f64_v128f64_u8")]
        public static extern Vector128<double> RoundScaleScalar(Vector128<double> upper, Vector128<double> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_RoundScaleScalar_v128f32_u8")]
        public static extern Vector128<float> RoundScaleScalar(Vector128<float> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_RoundScaleScalar_v128f32_v128f32_u8")]
        public static extern Vector128<float> RoundScaleScalar(Vector128<float> upper, Vector128<float> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512F_Scale_v512f64_v512f64_rm")]
        public static extern Vector512<double> Scale(Vector512<double> left, Vector512<double> right, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_Scale_v512f32_v512f32_rm")]
        public static extern Vector512<float> Scale(Vector512<float> left, Vector512<float> right, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_ScaleScalar_v128f64_v128f64")]
        public static extern Vector128<double> ScaleScalar(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Avx512F_ScaleScalar_v128f64_v128f64_rm")]
        public static extern Vector128<double> ScaleScalar(Vector128<double> left, Vector128<double> right, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_ScaleScalar_v128f32_v128f32")]
        public static extern Vector128<float> ScaleScalar(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Avx512F_ScaleScalar_v128f32_v128f32_rm")]
        public static extern Vector128<float> ScaleScalar(Vector128<float> left, Vector128<float> right, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_Sqrt_v512f64_rm")]
        public static extern Vector512<double> Sqrt(Vector512<double> value, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_Sqrt_v512f32_rm")]
        public static extern Vector512<float> Sqrt(Vector512<float> value, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_SqrtScalar_v128f64_v128f64_rm")]
        public static extern Vector128<double> SqrtScalar(Vector128<double> upper, Vector128<double> value, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_SqrtScalar_v128f32_v128f32_rm")]
        public static extern Vector128<float> SqrtScalar(Vector128<float> upper, Vector128<float> value, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_Subtract_v512f64_v512f64_rm")]
        public static extern Vector512<double> Subtract(Vector512<double> left, Vector512<double> right, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_Subtract_v512f32_v512f32_rm")]
        public static extern Vector512<float> Subtract(Vector512<float> left, Vector512<float> right, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_SubtractScalar_v128f64_v128f64_rm")]
        public static extern Vector128<double> SubtractScalar(Vector128<double> left, Vector128<double> right, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512F_SubtractScalar_v128f32_v128f32_rm")]
        public static extern Vector128<float> SubtractScalar(Vector128<float> left, Vector128<float> right, [ConstantExpected] FloatRoundingMode mode);

        public static Vector512<float> CompareEqual(Vector512<float> left, Vector512<float> right)
        {
            return Compare(left, right, FloatComparisonMode.OrderedEqualNonSignaling);
        }

        public static Vector512<float> CompareNotEqual(Vector512<float> left, Vector512<float> right)
        {
            return Compare(left, right, FloatComparisonMode.UnorderedNotEqualNonSignaling);
        }

        public static Vector512<float> CompareLessThan(Vector512<float> left, Vector512<float> right)
        {
            return Compare(left, right, FloatComparisonMode.OrderedLessThanSignaling);
        }

        public static Vector512<float> CompareLessThanOrEqual(Vector512<float> left, Vector512<float> right)
        {
            return Compare(left, right, FloatComparisonMode.OrderedLessThanOrEqualSignaling);
        }

        public static Vector512<float> CompareGreaterThan(Vector512<float> left, Vector512<float> right)
        {
            return Compare(left, right, FloatComparisonMode.OrderedGreaterThanSignaling);
        }

        public static Vector512<float> CompareGreaterThanOrEqual(Vector512<float> left, Vector512<float> right)
        {
            return Compare(left, right, FloatComparisonMode.OrderedGreaterThanOrEqualSignaling);
        }

        public static Vector512<float> CompareNotLessThan(Vector512<float> left, Vector512<float> right)
        {
            return Compare(left, right, FloatComparisonMode.UnorderedNotLessThanSignaling);
        }

        public static Vector512<float> CompareNotLessThanOrEqual(Vector512<float> left, Vector512<float> right)
        {
            return Compare(left, right, FloatComparisonMode.UnorderedNotLessThanOrEqualSignaling);
        }

        public static Vector512<float> CompareNotGreaterThan(Vector512<float> left, Vector512<float> right)
        {
            return Compare(left, right, FloatComparisonMode.UnorderedNotGreaterThanSignaling);
        }

        public static Vector512<float> CompareNotGreaterThanOrEqual(Vector512<float> left, Vector512<float> right)
        {
            return Compare(left, right, FloatComparisonMode.UnorderedNotGreaterThanOrEqualSignaling);
        }

        public static Vector512<float> CompareOrdered(Vector512<float> left, Vector512<float> right)
        {
            return Compare(left, right, FloatComparisonMode.OrderedNonSignaling);
        }

        public static Vector512<float> CompareUnordered(Vector512<float> left, Vector512<float> right)
        {
            return Compare(left, right, FloatComparisonMode.UnorderedNonSignaling);
        }

        public static Vector512<double> CompareEqual(Vector512<double> left, Vector512<double> right)
        {
            return Compare(left, right, FloatComparisonMode.OrderedEqualNonSignaling);
        }

        public static Vector512<double> CompareNotEqual(Vector512<double> left, Vector512<double> right)
        {
            return Compare(left, right, FloatComparisonMode.UnorderedNotEqualNonSignaling);
        }

        public static Vector512<double> CompareLessThan(Vector512<double> left, Vector512<double> right)
        {
            return Compare(left, right, FloatComparisonMode.OrderedLessThanSignaling);
        }

        public static Vector512<double> CompareLessThanOrEqual(Vector512<double> left, Vector512<double> right)
        {
            return Compare(left, right, FloatComparisonMode.OrderedLessThanOrEqualSignaling);
        }

        public static Vector512<double> CompareGreaterThan(Vector512<double> left, Vector512<double> right)
        {
            return Compare(left, right, FloatComparisonMode.OrderedGreaterThanSignaling);
        }

        public static Vector512<double> CompareGreaterThanOrEqual(Vector512<double> left, Vector512<double> right)
        {
            return Compare(left, right, FloatComparisonMode.OrderedGreaterThanOrEqualSignaling);
        }

        public static Vector512<double> CompareNotLessThan(Vector512<double> left, Vector512<double> right)
        {
            return Compare(left, right, FloatComparisonMode.UnorderedNotLessThanSignaling);
        }

        public static Vector512<double> CompareNotLessThanOrEqual(Vector512<double> left, Vector512<double> right)
        {
            return Compare(left, right, FloatComparisonMode.UnorderedNotLessThanOrEqualSignaling);
        }

        public static Vector512<double> CompareNotGreaterThan(Vector512<double> left, Vector512<double> right)
        {
            return Compare(left, right, FloatComparisonMode.UnorderedNotGreaterThanSignaling);
        }

        public static Vector512<double> CompareNotGreaterThanOrEqual(Vector512<double> left, Vector512<double> right)
        {
            return Compare(left, right, FloatComparisonMode.UnorderedNotGreaterThanOrEqualSignaling);
        }

        public static Vector512<double> CompareOrdered(Vector512<double> left, Vector512<double> right)
        {
            return Compare(left, right, FloatComparisonMode.OrderedNonSignaling);
        }

        public static Vector512<double> CompareUnordered(Vector512<double> left, Vector512<double> right)
        {
            return Compare(left, right, FloatComparisonMode.UnorderedNonSignaling);
        }

        /// <summary>The same instructions on vectors of 128 and of 256 bits (AVX-512 VL). IsSupported is true in a build with "--simd-level x86-64-v4" and up.</summary>
        [CS2X.NativeFeature("intrinsics-x86-avx512f")]
        public abstract class VL
        {
            internal VL() { }

            public static extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512F_VL_IsSupported")] get; }

            [CS2X.Native("cs2x_x86_Avx512F_VL_Abs_v256i64")]
            public static extern Vector256<ulong> Abs(Vector256<long> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Max_v256i64_v256i64")]
            public static extern Vector256<long> Max(Vector256<long> left, Vector256<long> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Max_v256u64_v256u64")]
            public static extern Vector256<ulong> Max(Vector256<ulong> left, Vector256<ulong> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Min_v256i64_v256i64")]
            public static extern Vector256<long> Min(Vector256<long> left, Vector256<long> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Min_v256u64_v256u64")]
            public static extern Vector256<ulong> Min(Vector256<ulong> left, Vector256<ulong> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ShiftRightArithmetic_v256i64_u8")]
            public static extern Vector256<long> ShiftRightArithmetic(Vector256<long> value, byte count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ShiftRightArithmetic_v256i64_v128i64")]
            public static extern Vector256<long> ShiftRightArithmetic(Vector256<long> value, Vector128<long> count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ShiftRightArithmeticVariable_v256i64_v256u64")]
            public static extern Vector256<long> ShiftRightArithmeticVariable(Vector256<long> value, Vector256<ulong> count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateLeft_v256i32_u8")]
            public static extern Vector256<int> RotateLeft(Vector256<int> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateLeft_v256u32_u8")]
            public static extern Vector256<uint> RotateLeft(Vector256<uint> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateLeft_v256i64_u8")]
            public static extern Vector256<long> RotateLeft(Vector256<long> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateLeft_v256u64_u8")]
            public static extern Vector256<ulong> RotateLeft(Vector256<ulong> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateLeftVariable_v256i32_v256u32")]
            public static extern Vector256<int> RotateLeftVariable(Vector256<int> value, Vector256<uint> count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateLeftVariable_v256u32_v256u32")]
            public static extern Vector256<uint> RotateLeftVariable(Vector256<uint> value, Vector256<uint> count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateLeftVariable_v256i64_v256u64")]
            public static extern Vector256<long> RotateLeftVariable(Vector256<long> value, Vector256<ulong> count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateLeftVariable_v256u64_v256u64")]
            public static extern Vector256<ulong> RotateLeftVariable(Vector256<ulong> value, Vector256<ulong> count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateRight_v256i32_u8")]
            public static extern Vector256<int> RotateRight(Vector256<int> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateRight_v256u32_u8")]
            public static extern Vector256<uint> RotateRight(Vector256<uint> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateRight_v256i64_u8")]
            public static extern Vector256<long> RotateRight(Vector256<long> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateRight_v256u64_u8")]
            public static extern Vector256<ulong> RotateRight(Vector256<ulong> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateRightVariable_v256i32_v256u32")]
            public static extern Vector256<int> RotateRightVariable(Vector256<int> value, Vector256<uint> count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateRightVariable_v256u32_v256u32")]
            public static extern Vector256<uint> RotateRightVariable(Vector256<uint> value, Vector256<uint> count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateRightVariable_v256i64_v256u64")]
            public static extern Vector256<long> RotateRightVariable(Vector256<long> value, Vector256<ulong> count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateRightVariable_v256u64_v256u64")]
            public static extern Vector256<ulong> RotateRightVariable(Vector256<ulong> value, Vector256<ulong> count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_TernaryLogic_v256i8_v256i8_v256i8_u8")]
            public static extern Vector256<sbyte> TernaryLogic(Vector256<sbyte> a, Vector256<sbyte> b, Vector256<sbyte> c, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_TernaryLogic_v256u8_v256u8_v256u8_u8")]
            public static extern Vector256<byte> TernaryLogic(Vector256<byte> a, Vector256<byte> b, Vector256<byte> c, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_TernaryLogic_v256i16_v256i16_v256i16_u8")]
            public static extern Vector256<short> TernaryLogic(Vector256<short> a, Vector256<short> b, Vector256<short> c, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_TernaryLogic_v256u16_v256u16_v256u16_u8")]
            public static extern Vector256<ushort> TernaryLogic(Vector256<ushort> a, Vector256<ushort> b, Vector256<ushort> c, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_TernaryLogic_v256i32_v256i32_v256i32_u8")]
            public static extern Vector256<int> TernaryLogic(Vector256<int> a, Vector256<int> b, Vector256<int> c, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_TernaryLogic_v256u32_v256u32_v256u32_u8")]
            public static extern Vector256<uint> TernaryLogic(Vector256<uint> a, Vector256<uint> b, Vector256<uint> c, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_TernaryLogic_v256i64_v256i64_v256i64_u8")]
            public static extern Vector256<long> TernaryLogic(Vector256<long> a, Vector256<long> b, Vector256<long> c, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_TernaryLogic_v256u64_v256u64_v256u64_u8")]
            public static extern Vector256<ulong> TernaryLogic(Vector256<ulong> a, Vector256<ulong> b, Vector256<ulong> c, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareEqual_v256i32_v256i32")]
            public static extern Vector256<int> CompareEqual(Vector256<int> left, Vector256<int> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareEqual_v256u32_v256u32")]
            public static extern Vector256<uint> CompareEqual(Vector256<uint> left, Vector256<uint> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareEqual_v256i64_v256i64")]
            public static extern Vector256<long> CompareEqual(Vector256<long> left, Vector256<long> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareEqual_v256u64_v256u64")]
            public static extern Vector256<ulong> CompareEqual(Vector256<ulong> left, Vector256<ulong> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareGreaterThan_v256i32_v256i32")]
            public static extern Vector256<int> CompareGreaterThan(Vector256<int> left, Vector256<int> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareGreaterThan_v256u32_v256u32")]
            public static extern Vector256<uint> CompareGreaterThan(Vector256<uint> left, Vector256<uint> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareGreaterThan_v256i64_v256i64")]
            public static extern Vector256<long> CompareGreaterThan(Vector256<long> left, Vector256<long> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareGreaterThan_v256u64_v256u64")]
            public static extern Vector256<ulong> CompareGreaterThan(Vector256<ulong> left, Vector256<ulong> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareGreaterThanOrEqual_v256i32_v256i32")]
            public static extern Vector256<int> CompareGreaterThanOrEqual(Vector256<int> left, Vector256<int> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareGreaterThanOrEqual_v256u32_v256u32")]
            public static extern Vector256<uint> CompareGreaterThanOrEqual(Vector256<uint> left, Vector256<uint> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareGreaterThanOrEqual_v256i64_v256i64")]
            public static extern Vector256<long> CompareGreaterThanOrEqual(Vector256<long> left, Vector256<long> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareGreaterThanOrEqual_v256u64_v256u64")]
            public static extern Vector256<ulong> CompareGreaterThanOrEqual(Vector256<ulong> left, Vector256<ulong> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareLessThan_v256i32_v256i32")]
            public static extern Vector256<int> CompareLessThan(Vector256<int> left, Vector256<int> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareLessThan_v256u32_v256u32")]
            public static extern Vector256<uint> CompareLessThan(Vector256<uint> left, Vector256<uint> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareLessThan_v256i64_v256i64")]
            public static extern Vector256<long> CompareLessThan(Vector256<long> left, Vector256<long> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareLessThan_v256u64_v256u64")]
            public static extern Vector256<ulong> CompareLessThan(Vector256<ulong> left, Vector256<ulong> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareLessThanOrEqual_v256i32_v256i32")]
            public static extern Vector256<int> CompareLessThanOrEqual(Vector256<int> left, Vector256<int> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareLessThanOrEqual_v256u32_v256u32")]
            public static extern Vector256<uint> CompareLessThanOrEqual(Vector256<uint> left, Vector256<uint> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareLessThanOrEqual_v256i64_v256i64")]
            public static extern Vector256<long> CompareLessThanOrEqual(Vector256<long> left, Vector256<long> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareLessThanOrEqual_v256u64_v256u64")]
            public static extern Vector256<ulong> CompareLessThanOrEqual(Vector256<ulong> left, Vector256<ulong> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareNotEqual_v256i32_v256i32")]
            public static extern Vector256<int> CompareNotEqual(Vector256<int> left, Vector256<int> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareNotEqual_v256u32_v256u32")]
            public static extern Vector256<uint> CompareNotEqual(Vector256<uint> left, Vector256<uint> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareNotEqual_v256i64_v256i64")]
            public static extern Vector256<long> CompareNotEqual(Vector256<long> left, Vector256<long> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareNotEqual_v256u64_v256u64")]
            public static extern Vector256<ulong> CompareNotEqual(Vector256<ulong> left, Vector256<ulong> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector256Single_v256u32")]
            public static extern Vector256<float> ConvertToVector256Single(Vector256<uint> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector256UInt32_v256f32")]
            public static extern Vector256<uint> ConvertToVector256UInt32(Vector256<float> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector256UInt32WithTruncation_v256f32")]
            public static extern Vector256<uint> ConvertToVector256UInt32WithTruncation(Vector256<float> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector256Double_v128u32")]
            public static extern Vector256<double> ConvertToVector256Double(Vector128<uint> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_PermuteVar8x32x2_v256i32_v256i32_v256i32")]
            public static extern Vector256<int> PermuteVar8x32x2(Vector256<int> lower, Vector256<int> indices, Vector256<int> upper);

            [CS2X.Native("cs2x_x86_Avx512F_VL_PermuteVar8x32x2_v256u32_v256u32_v256u32")]
            public static extern Vector256<uint> PermuteVar8x32x2(Vector256<uint> lower, Vector256<uint> indices, Vector256<uint> upper);

            [CS2X.Native("cs2x_x86_Avx512F_VL_PermuteVar4x64x2_v256i64_v256i64_v256i64")]
            public static extern Vector256<long> PermuteVar4x64x2(Vector256<long> lower, Vector256<long> indices, Vector256<long> upper);

            [CS2X.Native("cs2x_x86_Avx512F_VL_PermuteVar4x64x2_v256u64_v256u64_v256u64")]
            public static extern Vector256<ulong> PermuteVar4x64x2(Vector256<ulong> lower, Vector256<ulong> indices, Vector256<ulong> upper);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Abs_v128i64")]
            public static extern Vector128<ulong> Abs(Vector128<long> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Max_v128i64_v128i64")]
            public static extern Vector128<long> Max(Vector128<long> left, Vector128<long> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Max_v128u64_v128u64")]
            public static extern Vector128<ulong> Max(Vector128<ulong> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Min_v128i64_v128i64")]
            public static extern Vector128<long> Min(Vector128<long> left, Vector128<long> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Min_v128u64_v128u64")]
            public static extern Vector128<ulong> Min(Vector128<ulong> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ShiftRightArithmetic_v128i64_u8")]
            public static extern Vector128<long> ShiftRightArithmetic(Vector128<long> value, byte count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ShiftRightArithmetic_v128i64_v128i64")]
            public static extern Vector128<long> ShiftRightArithmetic(Vector128<long> value, Vector128<long> count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ShiftRightArithmeticVariable_v128i64_v128u64")]
            public static extern Vector128<long> ShiftRightArithmeticVariable(Vector128<long> value, Vector128<ulong> count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateLeft_v128i32_u8")]
            public static extern Vector128<int> RotateLeft(Vector128<int> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateLeft_v128u32_u8")]
            public static extern Vector128<uint> RotateLeft(Vector128<uint> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateLeft_v128i64_u8")]
            public static extern Vector128<long> RotateLeft(Vector128<long> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateLeft_v128u64_u8")]
            public static extern Vector128<ulong> RotateLeft(Vector128<ulong> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateLeftVariable_v128i32_v128u32")]
            public static extern Vector128<int> RotateLeftVariable(Vector128<int> value, Vector128<uint> count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateLeftVariable_v128u32_v128u32")]
            public static extern Vector128<uint> RotateLeftVariable(Vector128<uint> value, Vector128<uint> count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateLeftVariable_v128i64_v128u64")]
            public static extern Vector128<long> RotateLeftVariable(Vector128<long> value, Vector128<ulong> count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateLeftVariable_v128u64_v128u64")]
            public static extern Vector128<ulong> RotateLeftVariable(Vector128<ulong> value, Vector128<ulong> count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateRight_v128i32_u8")]
            public static extern Vector128<int> RotateRight(Vector128<int> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateRight_v128u32_u8")]
            public static extern Vector128<uint> RotateRight(Vector128<uint> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateRight_v128i64_u8")]
            public static extern Vector128<long> RotateRight(Vector128<long> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateRight_v128u64_u8")]
            public static extern Vector128<ulong> RotateRight(Vector128<ulong> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateRightVariable_v128i32_v128u32")]
            public static extern Vector128<int> RotateRightVariable(Vector128<int> value, Vector128<uint> count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateRightVariable_v128u32_v128u32")]
            public static extern Vector128<uint> RotateRightVariable(Vector128<uint> value, Vector128<uint> count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateRightVariable_v128i64_v128u64")]
            public static extern Vector128<long> RotateRightVariable(Vector128<long> value, Vector128<ulong> count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RotateRightVariable_v128u64_v128u64")]
            public static extern Vector128<ulong> RotateRightVariable(Vector128<ulong> value, Vector128<ulong> count);

            [CS2X.Native("cs2x_x86_Avx512F_VL_TernaryLogic_v128i8_v128i8_v128i8_u8")]
            public static extern Vector128<sbyte> TernaryLogic(Vector128<sbyte> a, Vector128<sbyte> b, Vector128<sbyte> c, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_TernaryLogic_v128u8_v128u8_v128u8_u8")]
            public static extern Vector128<byte> TernaryLogic(Vector128<byte> a, Vector128<byte> b, Vector128<byte> c, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_TernaryLogic_v128i16_v128i16_v128i16_u8")]
            public static extern Vector128<short> TernaryLogic(Vector128<short> a, Vector128<short> b, Vector128<short> c, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_TernaryLogic_v128u16_v128u16_v128u16_u8")]
            public static extern Vector128<ushort> TernaryLogic(Vector128<ushort> a, Vector128<ushort> b, Vector128<ushort> c, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_TernaryLogic_v128i32_v128i32_v128i32_u8")]
            public static extern Vector128<int> TernaryLogic(Vector128<int> a, Vector128<int> b, Vector128<int> c, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_TernaryLogic_v128u32_v128u32_v128u32_u8")]
            public static extern Vector128<uint> TernaryLogic(Vector128<uint> a, Vector128<uint> b, Vector128<uint> c, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_TernaryLogic_v128i64_v128i64_v128i64_u8")]
            public static extern Vector128<long> TernaryLogic(Vector128<long> a, Vector128<long> b, Vector128<long> c, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_TernaryLogic_v128u64_v128u64_v128u64_u8")]
            public static extern Vector128<ulong> TernaryLogic(Vector128<ulong> a, Vector128<ulong> b, Vector128<ulong> c, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareEqual_v128i32_v128i32")]
            public static extern Vector128<int> CompareEqual(Vector128<int> left, Vector128<int> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareEqual_v128u32_v128u32")]
            public static extern Vector128<uint> CompareEqual(Vector128<uint> left, Vector128<uint> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareEqual_v128i64_v128i64")]
            public static extern Vector128<long> CompareEqual(Vector128<long> left, Vector128<long> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareEqual_v128u64_v128u64")]
            public static extern Vector128<ulong> CompareEqual(Vector128<ulong> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareGreaterThan_v128i32_v128i32")]
            public static extern Vector128<int> CompareGreaterThan(Vector128<int> left, Vector128<int> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareGreaterThan_v128u32_v128u32")]
            public static extern Vector128<uint> CompareGreaterThan(Vector128<uint> left, Vector128<uint> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareGreaterThan_v128i64_v128i64")]
            public static extern Vector128<long> CompareGreaterThan(Vector128<long> left, Vector128<long> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareGreaterThan_v128u64_v128u64")]
            public static extern Vector128<ulong> CompareGreaterThan(Vector128<ulong> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareGreaterThanOrEqual_v128i32_v128i32")]
            public static extern Vector128<int> CompareGreaterThanOrEqual(Vector128<int> left, Vector128<int> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareGreaterThanOrEqual_v128u32_v128u32")]
            public static extern Vector128<uint> CompareGreaterThanOrEqual(Vector128<uint> left, Vector128<uint> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareGreaterThanOrEqual_v128i64_v128i64")]
            public static extern Vector128<long> CompareGreaterThanOrEqual(Vector128<long> left, Vector128<long> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareGreaterThanOrEqual_v128u64_v128u64")]
            public static extern Vector128<ulong> CompareGreaterThanOrEqual(Vector128<ulong> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareLessThan_v128i32_v128i32")]
            public static extern Vector128<int> CompareLessThan(Vector128<int> left, Vector128<int> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareLessThan_v128u32_v128u32")]
            public static extern Vector128<uint> CompareLessThan(Vector128<uint> left, Vector128<uint> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareLessThan_v128i64_v128i64")]
            public static extern Vector128<long> CompareLessThan(Vector128<long> left, Vector128<long> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareLessThan_v128u64_v128u64")]
            public static extern Vector128<ulong> CompareLessThan(Vector128<ulong> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareLessThanOrEqual_v128i32_v128i32")]
            public static extern Vector128<int> CompareLessThanOrEqual(Vector128<int> left, Vector128<int> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareLessThanOrEqual_v128u32_v128u32")]
            public static extern Vector128<uint> CompareLessThanOrEqual(Vector128<uint> left, Vector128<uint> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareLessThanOrEqual_v128i64_v128i64")]
            public static extern Vector128<long> CompareLessThanOrEqual(Vector128<long> left, Vector128<long> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareLessThanOrEqual_v128u64_v128u64")]
            public static extern Vector128<ulong> CompareLessThanOrEqual(Vector128<ulong> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareNotEqual_v128i32_v128i32")]
            public static extern Vector128<int> CompareNotEqual(Vector128<int> left, Vector128<int> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareNotEqual_v128u32_v128u32")]
            public static extern Vector128<uint> CompareNotEqual(Vector128<uint> left, Vector128<uint> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareNotEqual_v128i64_v128i64")]
            public static extern Vector128<long> CompareNotEqual(Vector128<long> left, Vector128<long> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_CompareNotEqual_v128u64_v128u64")]
            public static extern Vector128<ulong> CompareNotEqual(Vector128<ulong> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Single_v128u32")]
            public static extern Vector128<float> ConvertToVector128Single(Vector128<uint> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128UInt32_v128f32")]
            public static extern Vector128<uint> ConvertToVector128UInt32(Vector128<float> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128UInt32WithTruncation_v128f32")]
            public static extern Vector128<uint> ConvertToVector128UInt32WithTruncation(Vector128<float> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Double_v128u32")]
            public static extern Vector128<double> ConvertToVector128Double(Vector128<uint> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_PermuteVar4x32x2_v128i32_v128i32_v128i32")]
            public static extern Vector128<int> PermuteVar4x32x2(Vector128<int> lower, Vector128<int> indices, Vector128<int> upper);

            [CS2X.Native("cs2x_x86_Avx512F_VL_PermuteVar4x32x2_v128u32_v128u32_v128u32")]
            public static extern Vector128<uint> PermuteVar4x32x2(Vector128<uint> lower, Vector128<uint> indices, Vector128<uint> upper);

            [CS2X.Native("cs2x_x86_Avx512F_VL_PermuteVar2x64x2_v128i64_v128i64_v128i64")]
            public static extern Vector128<long> PermuteVar2x64x2(Vector128<long> lower, Vector128<long> indices, Vector128<long> upper);

            [CS2X.Native("cs2x_x86_Avx512F_VL_PermuteVar2x64x2_v128u64_v128u64_v128u64")]
            public static extern Vector128<ulong> PermuteVar2x64x2(Vector128<ulong> lower, Vector128<ulong> indices, Vector128<ulong> upper);

            [CS2X.Native("cs2x_x86_Avx512F_VL_PermuteVar4x64_v256i64_v256i64")]
            public static extern Vector256<long> PermuteVar4x64(Vector256<long> value, Vector256<long> control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_PermuteVar4x64_v256u64_v256u64")]
            public static extern Vector256<ulong> PermuteVar4x64(Vector256<ulong> value, Vector256<ulong> control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_PermuteVar4x64_v256f64_v256i64")]
            public static extern Vector256<double> PermuteVar4x64(Vector256<double> value, Vector256<long> control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Scale_v256f32_v256f32")]
            public static extern Vector256<float> Scale(Vector256<float> left, Vector256<float> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Reciprocal14_v256f32")]
            public static extern Vector256<float> Reciprocal14(Vector256<float> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ReciprocalSqrt14_v256f32")]
            public static extern Vector256<float> ReciprocalSqrt14(Vector256<float> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_GetExponent_v256f32")]
            public static extern Vector256<float> GetExponent(Vector256<float> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RoundScale_v256f32_u8")]
            public static extern Vector256<float> RoundScale(Vector256<float> value, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Scale_v256f64_v256f64")]
            public static extern Vector256<double> Scale(Vector256<double> left, Vector256<double> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Reciprocal14_v256f64")]
            public static extern Vector256<double> Reciprocal14(Vector256<double> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ReciprocalSqrt14_v256f64")]
            public static extern Vector256<double> ReciprocalSqrt14(Vector256<double> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_GetExponent_v256f64")]
            public static extern Vector256<double> GetExponent(Vector256<double> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RoundScale_v256f64_u8")]
            public static extern Vector256<double> RoundScale(Vector256<double> value, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_AlignRight32_v256i32_v256i32_u8")]
            public static extern Vector256<int> AlignRight32(Vector256<int> left, Vector256<int> right, [ConstantExpected] byte mask);

            [CS2X.Native("cs2x_x86_Avx512F_VL_AlignRight32_v256u32_v256u32_u8")]
            public static extern Vector256<uint> AlignRight32(Vector256<uint> left, Vector256<uint> right, [ConstantExpected] byte mask);

            [CS2X.Native("cs2x_x86_Avx512F_VL_AlignRight64_v256i64_v256i64_u8")]
            public static extern Vector256<long> AlignRight64(Vector256<long> left, Vector256<long> right, [ConstantExpected] byte mask);

            [CS2X.Native("cs2x_x86_Avx512F_VL_AlignRight64_v256u64_v256u64_u8")]
            public static extern Vector256<ulong> AlignRight64(Vector256<ulong> left, Vector256<ulong> right, [ConstantExpected] byte mask);

            [CS2X.Native("cs2x_x86_Avx512F_VL_PermuteVar8x32x2_v256f32_v256i32_v256f32")]
            public static extern Vector256<float> PermuteVar8x32x2(Vector256<float> lower, Vector256<int> indices, Vector256<float> upper);

            [CS2X.Native("cs2x_x86_Avx512F_VL_PermuteVar4x64x2_v256f64_v256i64_v256f64")]
            public static extern Vector256<double> PermuteVar4x64x2(Vector256<double> lower, Vector256<long> indices, Vector256<double> upper);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128UInt32_v256f64")]
            public static extern Vector128<uint> ConvertToVector128UInt32(Vector256<double> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128UInt32WithTruncation_v256f64")]
            public static extern Vector128<uint> ConvertToVector128UInt32WithTruncation(Vector256<double> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Byte_v256i32")]
            public static extern Vector128<byte> ConvertToVector128Byte(Vector256<int> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Byte_v256u32")]
            public static extern Vector128<byte> ConvertToVector128Byte(Vector256<uint> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128SByte_v256i32")]
            public static extern Vector128<sbyte> ConvertToVector128SByte(Vector256<int> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128ByteWithSaturation_v256u32")]
            public static extern Vector128<byte> ConvertToVector128ByteWithSaturation(Vector256<uint> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128SByteWithSaturation_v256i32")]
            public static extern Vector128<sbyte> ConvertToVector128SByteWithSaturation(Vector256<int> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128UInt16_v256u32")]
            public static extern Vector128<ushort> ConvertToVector128UInt16(Vector256<uint> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Int16_v256i32")]
            public static extern Vector128<short> ConvertToVector128Int16(Vector256<int> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128UInt16WithSaturation_v256u32")]
            public static extern Vector128<ushort> ConvertToVector128UInt16WithSaturation(Vector256<uint> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Int16WithSaturation_v256i32")]
            public static extern Vector128<short> ConvertToVector128Int16WithSaturation(Vector256<int> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Byte_v256i64")]
            public static extern Vector128<byte> ConvertToVector128Byte(Vector256<long> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Byte_v256u64")]
            public static extern Vector128<byte> ConvertToVector128Byte(Vector256<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128SByte_v256i64")]
            public static extern Vector128<sbyte> ConvertToVector128SByte(Vector256<long> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128ByteWithSaturation_v256u64")]
            public static extern Vector128<byte> ConvertToVector128ByteWithSaturation(Vector256<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128SByteWithSaturation_v256i64")]
            public static extern Vector128<sbyte> ConvertToVector128SByteWithSaturation(Vector256<long> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128UInt16_v256u64")]
            public static extern Vector128<ushort> ConvertToVector128UInt16(Vector256<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Int16_v256i64")]
            public static extern Vector128<short> ConvertToVector128Int16(Vector256<long> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128UInt16WithSaturation_v256u64")]
            public static extern Vector128<ushort> ConvertToVector128UInt16WithSaturation(Vector256<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Int16WithSaturation_v256i64")]
            public static extern Vector128<short> ConvertToVector128Int16WithSaturation(Vector256<long> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128UInt32_v256u64")]
            public static extern Vector128<uint> ConvertToVector128UInt32(Vector256<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Int32_v256i64")]
            public static extern Vector128<int> ConvertToVector128Int32(Vector256<long> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128UInt32WithSaturation_v256u64")]
            public static extern Vector128<uint> ConvertToVector128UInt32WithSaturation(Vector256<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Int32WithSaturation_v256i64")]
            public static extern Vector128<int> ConvertToVector128Int32WithSaturation(Vector256<long> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Scale_v128f32_v128f32")]
            public static extern Vector128<float> Scale(Vector128<float> left, Vector128<float> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Reciprocal14_v128f32")]
            public static extern Vector128<float> Reciprocal14(Vector128<float> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ReciprocalSqrt14_v128f32")]
            public static extern Vector128<float> ReciprocalSqrt14(Vector128<float> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_GetExponent_v128f32")]
            public static extern Vector128<float> GetExponent(Vector128<float> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RoundScale_v128f32_u8")]
            public static extern Vector128<float> RoundScale(Vector128<float> value, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Scale_v128f64_v128f64")]
            public static extern Vector128<double> Scale(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Reciprocal14_v128f64")]
            public static extern Vector128<double> Reciprocal14(Vector128<double> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ReciprocalSqrt14_v128f64")]
            public static extern Vector128<double> ReciprocalSqrt14(Vector128<double> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_GetExponent_v128f64")]
            public static extern Vector128<double> GetExponent(Vector128<double> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_RoundScale_v128f64_u8")]
            public static extern Vector128<double> RoundScale(Vector128<double> value, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_AlignRight32_v128i32_v128i32_u8")]
            public static extern Vector128<int> AlignRight32(Vector128<int> left, Vector128<int> right, [ConstantExpected] byte mask);

            [CS2X.Native("cs2x_x86_Avx512F_VL_AlignRight32_v128u32_v128u32_u8")]
            public static extern Vector128<uint> AlignRight32(Vector128<uint> left, Vector128<uint> right, [ConstantExpected] byte mask);

            [CS2X.Native("cs2x_x86_Avx512F_VL_AlignRight64_v128i64_v128i64_u8")]
            public static extern Vector128<long> AlignRight64(Vector128<long> left, Vector128<long> right, [ConstantExpected] byte mask);

            [CS2X.Native("cs2x_x86_Avx512F_VL_AlignRight64_v128u64_v128u64_u8")]
            public static extern Vector128<ulong> AlignRight64(Vector128<ulong> left, Vector128<ulong> right, [ConstantExpected] byte mask);

            [CS2X.Native("cs2x_x86_Avx512F_VL_PermuteVar4x32x2_v128f32_v128i32_v128f32")]
            public static extern Vector128<float> PermuteVar4x32x2(Vector128<float> lower, Vector128<int> indices, Vector128<float> upper);

            [CS2X.Native("cs2x_x86_Avx512F_VL_PermuteVar2x64x2_v128f64_v128i64_v128f64")]
            public static extern Vector128<double> PermuteVar2x64x2(Vector128<double> lower, Vector128<long> indices, Vector128<double> upper);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128UInt32_v128f64")]
            public static extern Vector128<uint> ConvertToVector128UInt32(Vector128<double> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128UInt32WithTruncation_v128f64")]
            public static extern Vector128<uint> ConvertToVector128UInt32WithTruncation(Vector128<double> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Byte_v128i32")]
            public static extern Vector128<byte> ConvertToVector128Byte(Vector128<int> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Byte_v128u32")]
            public static extern Vector128<byte> ConvertToVector128Byte(Vector128<uint> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128SByte_v128i32")]
            public static extern Vector128<sbyte> ConvertToVector128SByte(Vector128<int> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128ByteWithSaturation_v128u32")]
            public static extern Vector128<byte> ConvertToVector128ByteWithSaturation(Vector128<uint> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128SByteWithSaturation_v128i32")]
            public static extern Vector128<sbyte> ConvertToVector128SByteWithSaturation(Vector128<int> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128UInt16_v128u32")]
            public static extern Vector128<ushort> ConvertToVector128UInt16(Vector128<uint> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Int16_v128i32")]
            public static extern Vector128<short> ConvertToVector128Int16(Vector128<int> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128UInt16WithSaturation_v128u32")]
            public static extern Vector128<ushort> ConvertToVector128UInt16WithSaturation(Vector128<uint> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Int16WithSaturation_v128i32")]
            public static extern Vector128<short> ConvertToVector128Int16WithSaturation(Vector128<int> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Byte_v128i64")]
            public static extern Vector128<byte> ConvertToVector128Byte(Vector128<long> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Byte_v128u64")]
            public static extern Vector128<byte> ConvertToVector128Byte(Vector128<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128SByte_v128i64")]
            public static extern Vector128<sbyte> ConvertToVector128SByte(Vector128<long> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128ByteWithSaturation_v128u64")]
            public static extern Vector128<byte> ConvertToVector128ByteWithSaturation(Vector128<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128SByteWithSaturation_v128i64")]
            public static extern Vector128<sbyte> ConvertToVector128SByteWithSaturation(Vector128<long> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128UInt16_v128u64")]
            public static extern Vector128<ushort> ConvertToVector128UInt16(Vector128<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Int16_v128i64")]
            public static extern Vector128<short> ConvertToVector128Int16(Vector128<long> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128UInt16WithSaturation_v128u64")]
            public static extern Vector128<ushort> ConvertToVector128UInt16WithSaturation(Vector128<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Int16WithSaturation_v128i64")]
            public static extern Vector128<short> ConvertToVector128Int16WithSaturation(Vector128<long> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128UInt32_v128u64")]
            public static extern Vector128<uint> ConvertToVector128UInt32(Vector128<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Int32_v128i64")]
            public static extern Vector128<int> ConvertToVector128Int32(Vector128<long> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128UInt32WithSaturation_v128u64")]
            public static extern Vector128<uint> ConvertToVector128UInt32WithSaturation(Vector128<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Int32WithSaturation_v128i64")]
            public static extern Vector128<int> ConvertToVector128Int32WithSaturation(Vector128<long> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Shuffle2x128_v256i32_v256i32_u8")]
            public static extern Vector256<int> Shuffle2x128(Vector256<int> left, Vector256<int> right, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Shuffle2x128_v256u32_v256u32_u8")]
            public static extern Vector256<uint> Shuffle2x128(Vector256<uint> left, Vector256<uint> right, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Shuffle2x128_v256i64_v256i64_u8")]
            public static extern Vector256<long> Shuffle2x128(Vector256<long> left, Vector256<long> right, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Shuffle2x128_v256u64_v256u64_u8")]
            public static extern Vector256<ulong> Shuffle2x128(Vector256<ulong> left, Vector256<ulong> right, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Shuffle2x128_v256f32_v256f32_u8")]
            public static extern Vector256<float> Shuffle2x128(Vector256<float> left, Vector256<float> right, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Shuffle2x128_v256f64_v256f64_u8")]
            public static extern Vector256<double> Shuffle2x128(Vector256<double> left, Vector256<double> right, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_BlendVariable_v128f64_v128f64_v128f64")]
            public static extern Vector128<double> BlendVariable(Vector128<double> left, Vector128<double> right, Vector128<double> mask);

            [CS2X.Native("cs2x_x86_Avx512F_VL_BlendVariable_v128i32_v128i32_v128i32")]
            public static extern Vector128<int> BlendVariable(Vector128<int> left, Vector128<int> right, Vector128<int> mask);

            [CS2X.Native("cs2x_x86_Avx512F_VL_BlendVariable_v128i64_v128i64_v128i64")]
            public static extern Vector128<long> BlendVariable(Vector128<long> left, Vector128<long> right, Vector128<long> mask);

            [CS2X.Native("cs2x_x86_Avx512F_VL_BlendVariable_v128f32_v128f32_v128f32")]
            public static extern Vector128<float> BlendVariable(Vector128<float> left, Vector128<float> right, Vector128<float> mask);

            [CS2X.Native("cs2x_x86_Avx512F_VL_BlendVariable_v128u32_v128u32_v128u32")]
            public static extern Vector128<uint> BlendVariable(Vector128<uint> left, Vector128<uint> right, Vector128<uint> mask);

            [CS2X.Native("cs2x_x86_Avx512F_VL_BlendVariable_v128u64_v128u64_v128u64")]
            public static extern Vector128<ulong> BlendVariable(Vector128<ulong> left, Vector128<ulong> right, Vector128<ulong> mask);

            [CS2X.Native("cs2x_x86_Avx512F_VL_BlendVariable_v256f64_v256f64_v256f64")]
            public static extern Vector256<double> BlendVariable(Vector256<double> left, Vector256<double> right, Vector256<double> mask);

            [CS2X.Native("cs2x_x86_Avx512F_VL_BlendVariable_v256i32_v256i32_v256i32")]
            public static extern Vector256<int> BlendVariable(Vector256<int> left, Vector256<int> right, Vector256<int> mask);

            [CS2X.Native("cs2x_x86_Avx512F_VL_BlendVariable_v256i64_v256i64_v256i64")]
            public static extern Vector256<long> BlendVariable(Vector256<long> left, Vector256<long> right, Vector256<long> mask);

            [CS2X.Native("cs2x_x86_Avx512F_VL_BlendVariable_v256f32_v256f32_v256f32")]
            public static extern Vector256<float> BlendVariable(Vector256<float> left, Vector256<float> right, Vector256<float> mask);

            [CS2X.Native("cs2x_x86_Avx512F_VL_BlendVariable_v256u32_v256u32_v256u32")]
            public static extern Vector256<uint> BlendVariable(Vector256<uint> left, Vector256<uint> right, Vector256<uint> mask);

            [CS2X.Native("cs2x_x86_Avx512F_VL_BlendVariable_v256u64_v256u64_v256u64")]
            public static extern Vector256<ulong> BlendVariable(Vector256<ulong> left, Vector256<ulong> right, Vector256<ulong> mask);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Compress_v128f64_v128f64_v128f64")]
            public static extern Vector128<double> Compress(Vector128<double> merge, Vector128<double> mask, Vector128<double> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Compress_v128i32_v128i32_v128i32")]
            public static extern Vector128<int> Compress(Vector128<int> merge, Vector128<int> mask, Vector128<int> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Compress_v128i64_v128i64_v128i64")]
            public static extern Vector128<long> Compress(Vector128<long> merge, Vector128<long> mask, Vector128<long> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Compress_v128f32_v128f32_v128f32")]
            public static extern Vector128<float> Compress(Vector128<float> merge, Vector128<float> mask, Vector128<float> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Compress_v128u32_v128u32_v128u32")]
            public static extern Vector128<uint> Compress(Vector128<uint> merge, Vector128<uint> mask, Vector128<uint> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Compress_v128u64_v128u64_v128u64")]
            public static extern Vector128<ulong> Compress(Vector128<ulong> merge, Vector128<ulong> mask, Vector128<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Compress_v256f64_v256f64_v256f64")]
            public static extern Vector256<double> Compress(Vector256<double> merge, Vector256<double> mask, Vector256<double> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Compress_v256i32_v256i32_v256i32")]
            public static extern Vector256<int> Compress(Vector256<int> merge, Vector256<int> mask, Vector256<int> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Compress_v256i64_v256i64_v256i64")]
            public static extern Vector256<long> Compress(Vector256<long> merge, Vector256<long> mask, Vector256<long> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Compress_v256f32_v256f32_v256f32")]
            public static extern Vector256<float> Compress(Vector256<float> merge, Vector256<float> mask, Vector256<float> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Compress_v256u32_v256u32_v256u32")]
            public static extern Vector256<uint> Compress(Vector256<uint> merge, Vector256<uint> mask, Vector256<uint> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Compress_v256u64_v256u64_v256u64")]
            public static extern Vector256<ulong> Compress(Vector256<ulong> merge, Vector256<ulong> mask, Vector256<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Expand_v128f64_v128f64_v128f64")]
            public static extern Vector128<double> Expand(Vector128<double> merge, Vector128<double> mask, Vector128<double> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Expand_v128i32_v128i32_v128i32")]
            public static extern Vector128<int> Expand(Vector128<int> merge, Vector128<int> mask, Vector128<int> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Expand_v128i64_v128i64_v128i64")]
            public static extern Vector128<long> Expand(Vector128<long> merge, Vector128<long> mask, Vector128<long> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Expand_v128f32_v128f32_v128f32")]
            public static extern Vector128<float> Expand(Vector128<float> merge, Vector128<float> mask, Vector128<float> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Expand_v128u32_v128u32_v128u32")]
            public static extern Vector128<uint> Expand(Vector128<uint> merge, Vector128<uint> mask, Vector128<uint> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Expand_v128u64_v128u64_v128u64")]
            public static extern Vector128<ulong> Expand(Vector128<ulong> merge, Vector128<ulong> mask, Vector128<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Expand_v256f64_v256f64_v256f64")]
            public static extern Vector256<double> Expand(Vector256<double> merge, Vector256<double> mask, Vector256<double> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Expand_v256i32_v256i32_v256i32")]
            public static extern Vector256<int> Expand(Vector256<int> merge, Vector256<int> mask, Vector256<int> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Expand_v256i64_v256i64_v256i64")]
            public static extern Vector256<long> Expand(Vector256<long> merge, Vector256<long> mask, Vector256<long> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Expand_v256f32_v256f32_v256f32")]
            public static extern Vector256<float> Expand(Vector256<float> merge, Vector256<float> mask, Vector256<float> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Expand_v256u32_v256u32_v256u32")]
            public static extern Vector256<uint> Expand(Vector256<uint> merge, Vector256<uint> mask, Vector256<uint> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Expand_v256u64_v256u64_v256u64")]
            public static extern Vector256<ulong> Expand(Vector256<ulong> merge, Vector256<ulong> mask, Vector256<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Compare_v128f64_v128f64_cm")]
            public static extern Vector128<double> Compare(Vector128<double> left, Vector128<double> right, [ConstantExpected] FloatComparisonMode mode);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Compare_v128f32_v128f32_cm")]
            public static extern Vector128<float> Compare(Vector128<float> left, Vector128<float> right, [ConstantExpected] FloatComparisonMode mode);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Compare_v256f64_v256f64_cm")]
            public static extern Vector256<double> Compare(Vector256<double> left, Vector256<double> right, [ConstantExpected] FloatComparisonMode mode);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Compare_v256f32_v256f32_cm")]
            public static extern Vector256<float> Compare(Vector256<float> left, Vector256<float> right, [ConstantExpected] FloatComparisonMode mode);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Fixup_v128f64_v128f64_v128i64_u8")]
            public static extern Vector128<double> Fixup(Vector128<double> left, Vector128<double> right, Vector128<long> table, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Fixup_v128f32_v128f32_v128i32_u8")]
            public static extern Vector128<float> Fixup(Vector128<float> left, Vector128<float> right, Vector128<int> table, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Fixup_v256f64_v256f64_v256i64_u8")]
            public static extern Vector256<double> Fixup(Vector256<double> left, Vector256<double> right, Vector256<long> table, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_Fixup_v256f32_v256f32_v256i32_u8")]
            public static extern Vector256<float> Fixup(Vector256<float> left, Vector256<float> right, Vector256<int> table, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_GetMantissa_v128f64_u8")]
            public static extern Vector128<double> GetMantissa(Vector128<double> value, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_GetMantissa_v128f32_u8")]
            public static extern Vector128<float> GetMantissa(Vector128<float> value, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_GetMantissa_v256f64_u8")]
            public static extern Vector256<double> GetMantissa(Vector256<double> value, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_GetMantissa_v256f32_u8")]
            public static extern Vector256<float> GetMantissa(Vector256<float> value, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_TernaryLogic_v128f64_v128f64_v128f64_u8")]
            public static extern Vector128<double> TernaryLogic(Vector128<double> a, Vector128<double> b, Vector128<double> c, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_TernaryLogic_v128f32_v128f32_v128f32_u8")]
            public static extern Vector128<float> TernaryLogic(Vector128<float> a, Vector128<float> b, Vector128<float> c, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_TernaryLogic_v256f64_v256f64_v256f64_u8")]
            public static extern Vector256<double> TernaryLogic(Vector256<double> a, Vector256<double> b, Vector256<double> c, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_TernaryLogic_v256f32_v256f32_v256f32_u8")]
            public static extern Vector256<float> TernaryLogic(Vector256<float> a, Vector256<float> b, Vector256<float> c, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Int16_v128u32")]
            public static extern Vector128<short> ConvertToVector128Int16(Vector128<uint> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Int16_v128u64")]
            public static extern Vector128<short> ConvertToVector128Int16(Vector128<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Int16_v256u32")]
            public static extern Vector128<short> ConvertToVector128Int16(Vector256<uint> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Int16_v256u64")]
            public static extern Vector128<short> ConvertToVector128Int16(Vector256<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Int32_v128u64")]
            public static extern Vector128<int> ConvertToVector128Int32(Vector128<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128Int32_v256u64")]
            public static extern Vector128<int> ConvertToVector128Int32(Vector256<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128SByte_v128u32")]
            public static extern Vector128<sbyte> ConvertToVector128SByte(Vector128<uint> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128SByte_v128u64")]
            public static extern Vector128<sbyte> ConvertToVector128SByte(Vector128<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128SByte_v256u32")]
            public static extern Vector128<sbyte> ConvertToVector128SByte(Vector256<uint> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128SByte_v256u64")]
            public static extern Vector128<sbyte> ConvertToVector128SByte(Vector256<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128UInt16_v128i32")]
            public static extern Vector128<ushort> ConvertToVector128UInt16(Vector128<int> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128UInt16_v128i64")]
            public static extern Vector128<ushort> ConvertToVector128UInt16(Vector128<long> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128UInt16_v256i32")]
            public static extern Vector128<ushort> ConvertToVector128UInt16(Vector256<int> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128UInt16_v256i64")]
            public static extern Vector128<ushort> ConvertToVector128UInt16(Vector256<long> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128UInt32_v128i64")]
            public static extern Vector128<uint> ConvertToVector128UInt32(Vector128<long> value);

            [CS2X.Native("cs2x_x86_Avx512F_VL_ConvertToVector128UInt32_v256i64")]
            public static extern Vector128<uint> ConvertToVector128UInt32(Vector256<long> value);

            public static Vector128<double> CompareEqual(Vector128<double> left, Vector128<double> right)
            {
                return Compare(left, right, FloatComparisonMode.OrderedEqualNonSignaling);
            }

            public static Vector128<float> CompareEqual(Vector128<float> left, Vector128<float> right)
            {
                return Compare(left, right, FloatComparisonMode.OrderedEqualNonSignaling);
            }

            public static Vector256<double> CompareEqual(Vector256<double> left, Vector256<double> right)
            {
                return Compare(left, right, FloatComparisonMode.OrderedEqualNonSignaling);
            }

            public static Vector256<float> CompareEqual(Vector256<float> left, Vector256<float> right)
            {
                return Compare(left, right, FloatComparisonMode.OrderedEqualNonSignaling);
            }

            public static Vector128<double> CompareGreaterThan(Vector128<double> left, Vector128<double> right)
            {
                return Compare(left, right, FloatComparisonMode.OrderedGreaterThanSignaling);
            }

            public static Vector128<float> CompareGreaterThan(Vector128<float> left, Vector128<float> right)
            {
                return Compare(left, right, FloatComparisonMode.OrderedGreaterThanSignaling);
            }

            public static Vector256<double> CompareGreaterThan(Vector256<double> left, Vector256<double> right)
            {
                return Compare(left, right, FloatComparisonMode.OrderedGreaterThanSignaling);
            }

            public static Vector256<float> CompareGreaterThan(Vector256<float> left, Vector256<float> right)
            {
                return Compare(left, right, FloatComparisonMode.OrderedGreaterThanSignaling);
            }

            public static Vector128<double> CompareGreaterThanOrEqual(Vector128<double> left, Vector128<double> right)
            {
                return Compare(left, right, FloatComparisonMode.OrderedGreaterThanOrEqualSignaling);
            }

            public static Vector128<float> CompareGreaterThanOrEqual(Vector128<float> left, Vector128<float> right)
            {
                return Compare(left, right, FloatComparisonMode.OrderedGreaterThanOrEqualSignaling);
            }

            public static Vector256<double> CompareGreaterThanOrEqual(Vector256<double> left, Vector256<double> right)
            {
                return Compare(left, right, FloatComparisonMode.OrderedGreaterThanOrEqualSignaling);
            }

            public static Vector256<float> CompareGreaterThanOrEqual(Vector256<float> left, Vector256<float> right)
            {
                return Compare(left, right, FloatComparisonMode.OrderedGreaterThanOrEqualSignaling);
            }

            public static Vector128<double> CompareLessThan(Vector128<double> left, Vector128<double> right)
            {
                return Compare(left, right, FloatComparisonMode.OrderedLessThanSignaling);
            }

            public static Vector128<float> CompareLessThan(Vector128<float> left, Vector128<float> right)
            {
                return Compare(left, right, FloatComparisonMode.OrderedLessThanSignaling);
            }

            public static Vector256<double> CompareLessThan(Vector256<double> left, Vector256<double> right)
            {
                return Compare(left, right, FloatComparisonMode.OrderedLessThanSignaling);
            }

            public static Vector256<float> CompareLessThan(Vector256<float> left, Vector256<float> right)
            {
                return Compare(left, right, FloatComparisonMode.OrderedLessThanSignaling);
            }

            public static Vector128<double> CompareLessThanOrEqual(Vector128<double> left, Vector128<double> right)
            {
                return Compare(left, right, FloatComparisonMode.OrderedLessThanOrEqualSignaling);
            }

            public static Vector128<float> CompareLessThanOrEqual(Vector128<float> left, Vector128<float> right)
            {
                return Compare(left, right, FloatComparisonMode.OrderedLessThanOrEqualSignaling);
            }

            public static Vector256<double> CompareLessThanOrEqual(Vector256<double> left, Vector256<double> right)
            {
                return Compare(left, right, FloatComparisonMode.OrderedLessThanOrEqualSignaling);
            }

            public static Vector256<float> CompareLessThanOrEqual(Vector256<float> left, Vector256<float> right)
            {
                return Compare(left, right, FloatComparisonMode.OrderedLessThanOrEqualSignaling);
            }

            public static Vector128<double> CompareNotEqual(Vector128<double> left, Vector128<double> right)
            {
                return Compare(left, right, FloatComparisonMode.UnorderedNotEqualNonSignaling);
            }

            public static Vector128<float> CompareNotEqual(Vector128<float> left, Vector128<float> right)
            {
                return Compare(left, right, FloatComparisonMode.UnorderedNotEqualNonSignaling);
            }

            public static Vector256<double> CompareNotEqual(Vector256<double> left, Vector256<double> right)
            {
                return Compare(left, right, FloatComparisonMode.UnorderedNotEqualNonSignaling);
            }

            public static Vector256<float> CompareNotEqual(Vector256<float> left, Vector256<float> right)
            {
                return Compare(left, right, FloatComparisonMode.UnorderedNotEqualNonSignaling);
            }

            public static Vector128<double> CompareNotGreaterThan(Vector128<double> left, Vector128<double> right)
            {
                return Compare(left, right, FloatComparisonMode.UnorderedNotGreaterThanSignaling);
            }

            public static Vector128<float> CompareNotGreaterThan(Vector128<float> left, Vector128<float> right)
            {
                return Compare(left, right, FloatComparisonMode.UnorderedNotGreaterThanSignaling);
            }

            public static Vector256<double> CompareNotGreaterThan(Vector256<double> left, Vector256<double> right)
            {
                return Compare(left, right, FloatComparisonMode.UnorderedNotGreaterThanSignaling);
            }

            public static Vector256<float> CompareNotGreaterThan(Vector256<float> left, Vector256<float> right)
            {
                return Compare(left, right, FloatComparisonMode.UnorderedNotGreaterThanSignaling);
            }

            public static Vector128<double> CompareNotGreaterThanOrEqual(Vector128<double> left, Vector128<double> right)
            {
                return Compare(left, right, FloatComparisonMode.UnorderedNotGreaterThanOrEqualSignaling);
            }

            public static Vector128<float> CompareNotGreaterThanOrEqual(Vector128<float> left, Vector128<float> right)
            {
                return Compare(left, right, FloatComparisonMode.UnorderedNotGreaterThanOrEqualSignaling);
            }

            public static Vector256<double> CompareNotGreaterThanOrEqual(Vector256<double> left, Vector256<double> right)
            {
                return Compare(left, right, FloatComparisonMode.UnorderedNotGreaterThanOrEqualSignaling);
            }

            public static Vector256<float> CompareNotGreaterThanOrEqual(Vector256<float> left, Vector256<float> right)
            {
                return Compare(left, right, FloatComparisonMode.UnorderedNotGreaterThanOrEqualSignaling);
            }

            public static Vector128<double> CompareNotLessThan(Vector128<double> left, Vector128<double> right)
            {
                return Compare(left, right, FloatComparisonMode.UnorderedNotLessThanSignaling);
            }

            public static Vector128<float> CompareNotLessThan(Vector128<float> left, Vector128<float> right)
            {
                return Compare(left, right, FloatComparisonMode.UnorderedNotLessThanSignaling);
            }

            public static Vector256<double> CompareNotLessThan(Vector256<double> left, Vector256<double> right)
            {
                return Compare(left, right, FloatComparisonMode.UnorderedNotLessThanSignaling);
            }

            public static Vector256<float> CompareNotLessThan(Vector256<float> left, Vector256<float> right)
            {
                return Compare(left, right, FloatComparisonMode.UnorderedNotLessThanSignaling);
            }

            public static Vector128<double> CompareNotLessThanOrEqual(Vector128<double> left, Vector128<double> right)
            {
                return Compare(left, right, FloatComparisonMode.UnorderedNotLessThanOrEqualSignaling);
            }

            public static Vector128<float> CompareNotLessThanOrEqual(Vector128<float> left, Vector128<float> right)
            {
                return Compare(left, right, FloatComparisonMode.UnorderedNotLessThanOrEqualSignaling);
            }

            public static Vector256<double> CompareNotLessThanOrEqual(Vector256<double> left, Vector256<double> right)
            {
                return Compare(left, right, FloatComparisonMode.UnorderedNotLessThanOrEqualSignaling);
            }

            public static Vector256<float> CompareNotLessThanOrEqual(Vector256<float> left, Vector256<float> right)
            {
                return Compare(left, right, FloatComparisonMode.UnorderedNotLessThanOrEqualSignaling);
            }

            public static Vector128<double> CompareOrdered(Vector128<double> left, Vector128<double> right)
            {
                return Compare(left, right, FloatComparisonMode.OrderedNonSignaling);
            }

            public static Vector128<float> CompareOrdered(Vector128<float> left, Vector128<float> right)
            {
                return Compare(left, right, FloatComparisonMode.OrderedNonSignaling);
            }

            public static Vector256<double> CompareOrdered(Vector256<double> left, Vector256<double> right)
            {
                return Compare(left, right, FloatComparisonMode.OrderedNonSignaling);
            }

            public static Vector256<float> CompareOrdered(Vector256<float> left, Vector256<float> right)
            {
                return Compare(left, right, FloatComparisonMode.OrderedNonSignaling);
            }

            public static Vector128<double> CompareUnordered(Vector128<double> left, Vector128<double> right)
            {
                return Compare(left, right, FloatComparisonMode.UnorderedNonSignaling);
            }

            public static Vector128<float> CompareUnordered(Vector128<float> left, Vector128<float> right)
            {
                return Compare(left, right, FloatComparisonMode.UnorderedNonSignaling);
            }

            public static Vector256<double> CompareUnordered(Vector256<double> left, Vector256<double> right)
            {
                return Compare(left, right, FloatComparisonMode.UnorderedNonSignaling);
            }

            public static Vector256<float> CompareUnordered(Vector256<float> left, Vector256<float> right)
            {
                return Compare(left, right, FloatComparisonMode.UnorderedNonSignaling);
            }
        }

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-level x86-64-v4" and up.</summary>
        [CS2X.NativeFeature("intrinsics-x86-avx512f")]
        public new abstract class X64 : Avx2.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512F_X64_IsSupported")] get; }

            [CS2X.Native("cs2x_x86_Avx512F_X64_ConvertToUInt64_v128f32")]
            public static extern ulong ConvertToUInt64(Vector128<float> value);

            [CS2X.Native("cs2x_x86_Avx512F_X64_ConvertToUInt64_v128f64")]
            public static extern ulong ConvertToUInt64(Vector128<double> value);

            [CS2X.Native("cs2x_x86_Avx512F_X64_ConvertToUInt64WithTruncation_v128f32")]
            public static extern ulong ConvertToUInt64WithTruncation(Vector128<float> value);

            [CS2X.Native("cs2x_x86_Avx512F_X64_ConvertToUInt64WithTruncation_v128f64")]
            public static extern ulong ConvertToUInt64WithTruncation(Vector128<double> value);

            [CS2X.Native("cs2x_x86_Avx512F_X64_ConvertScalarToVector128Single_v128f32_u64")]
            public static extern Vector128<float> ConvertScalarToVector128Single(Vector128<float> upper, ulong value);

            [CS2X.Native("cs2x_x86_Avx512F_X64_ConvertScalarToVector128Double_v128f64_u64")]
            public static extern Vector128<double> ConvertScalarToVector128Double(Vector128<double> upper, ulong value);

            [CS2X.Native("cs2x_x86_Avx512F_X64_ConvertScalarToVector128Double_v128f64_i64_rm")]
            public static extern Vector128<double> ConvertScalarToVector128Double(Vector128<double> upper, long value, [ConstantExpected] FloatRoundingMode mode);

            [CS2X.Native("cs2x_x86_Avx512F_X64_ConvertScalarToVector128Double_v128f64_u64_rm")]
            public static extern Vector128<double> ConvertScalarToVector128Double(Vector128<double> upper, ulong value, [ConstantExpected] FloatRoundingMode mode);

            [CS2X.Native("cs2x_x86_Avx512F_X64_ConvertScalarToVector128Single_v128f32_i64_rm")]
            public static extern Vector128<float> ConvertScalarToVector128Single(Vector128<float> upper, long value, [ConstantExpected] FloatRoundingMode mode);

            [CS2X.Native("cs2x_x86_Avx512F_X64_ConvertScalarToVector128Single_v128f32_u64_rm")]
            public static extern Vector128<float> ConvertScalarToVector128Single(Vector128<float> upper, ulong value, [ConstantExpected] FloatRoundingMode mode);

            [CS2X.Native("cs2x_x86_Avx512F_X64_ConvertToInt64_v128f64_rm")]
            public static extern long ConvertToInt64(Vector128<double> value, [ConstantExpected] FloatRoundingMode mode);

            [CS2X.Native("cs2x_x86_Avx512F_X64_ConvertToInt64_v128f32_rm")]
            public static extern long ConvertToInt64(Vector128<float> value, [ConstantExpected] FloatRoundingMode mode);

            [CS2X.Native("cs2x_x86_Avx512F_X64_ConvertToUInt64_v128f64_rm")]
            public static extern ulong ConvertToUInt64(Vector128<double> value, [ConstantExpected] FloatRoundingMode mode);

            [CS2X.Native("cs2x_x86_Avx512F_X64_ConvertToUInt64_v128f32_rm")]
            public static extern ulong ConvertToUInt64(Vector128<float> value, [ConstantExpected] FloatRoundingMode mode);
        }
    }
}

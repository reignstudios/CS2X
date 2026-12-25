// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_x86.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.X86
{
    /// <summary>AVX2. IsSupported is true in a build with "--simd-level x86-64-v3" and up.</summary>
    [CS2X.NativeFeature("intrinsics-x86-avx2")]
    public abstract class Avx2 : Avx
    {
        internal Avx2() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx2_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Avx2_Abs_v256i8")]
        public static extern Vector256<byte> Abs(Vector256<sbyte> value);

        [CS2X.Native("cs2x_x86_Avx2_Abs_v256i16")]
        public static extern Vector256<ushort> Abs(Vector256<short> value);

        [CS2X.Native("cs2x_x86_Avx2_Abs_v256i32")]
        public static extern Vector256<uint> Abs(Vector256<int> value);

        [CS2X.Native("cs2x_x86_Avx2_Add_v256i8_v256i8")]
        public static extern Vector256<sbyte> Add(Vector256<sbyte> left, Vector256<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx2_Add_v256u8_v256u8")]
        public static extern Vector256<byte> Add(Vector256<byte> left, Vector256<byte> right);

        [CS2X.Native("cs2x_x86_Avx2_Add_v256i16_v256i16")]
        public static extern Vector256<short> Add(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx2_Add_v256u16_v256u16")]
        public static extern Vector256<ushort> Add(Vector256<ushort> left, Vector256<ushort> right);

        [CS2X.Native("cs2x_x86_Avx2_Add_v256i32_v256i32")]
        public static extern Vector256<int> Add(Vector256<int> left, Vector256<int> right);

        [CS2X.Native("cs2x_x86_Avx2_Add_v256u32_v256u32")]
        public static extern Vector256<uint> Add(Vector256<uint> left, Vector256<uint> right);

        [CS2X.Native("cs2x_x86_Avx2_Add_v256i64_v256i64")]
        public static extern Vector256<long> Add(Vector256<long> left, Vector256<long> right);

        [CS2X.Native("cs2x_x86_Avx2_Add_v256u64_v256u64")]
        public static extern Vector256<ulong> Add(Vector256<ulong> left, Vector256<ulong> right);

        [CS2X.Native("cs2x_x86_Avx2_Subtract_v256i8_v256i8")]
        public static extern Vector256<sbyte> Subtract(Vector256<sbyte> left, Vector256<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx2_Subtract_v256u8_v256u8")]
        public static extern Vector256<byte> Subtract(Vector256<byte> left, Vector256<byte> right);

        [CS2X.Native("cs2x_x86_Avx2_Subtract_v256i16_v256i16")]
        public static extern Vector256<short> Subtract(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx2_Subtract_v256u16_v256u16")]
        public static extern Vector256<ushort> Subtract(Vector256<ushort> left, Vector256<ushort> right);

        [CS2X.Native("cs2x_x86_Avx2_Subtract_v256i32_v256i32")]
        public static extern Vector256<int> Subtract(Vector256<int> left, Vector256<int> right);

        [CS2X.Native("cs2x_x86_Avx2_Subtract_v256u32_v256u32")]
        public static extern Vector256<uint> Subtract(Vector256<uint> left, Vector256<uint> right);

        [CS2X.Native("cs2x_x86_Avx2_Subtract_v256i64_v256i64")]
        public static extern Vector256<long> Subtract(Vector256<long> left, Vector256<long> right);

        [CS2X.Native("cs2x_x86_Avx2_Subtract_v256u64_v256u64")]
        public static extern Vector256<ulong> Subtract(Vector256<ulong> left, Vector256<ulong> right);

        [CS2X.Native("cs2x_x86_Avx2_AddSaturate_v256i8_v256i8")]
        public static extern Vector256<sbyte> AddSaturate(Vector256<sbyte> left, Vector256<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx2_AddSaturate_v256u8_v256u8")]
        public static extern Vector256<byte> AddSaturate(Vector256<byte> left, Vector256<byte> right);

        [CS2X.Native("cs2x_x86_Avx2_AddSaturate_v256i16_v256i16")]
        public static extern Vector256<short> AddSaturate(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx2_AddSaturate_v256u16_v256u16")]
        public static extern Vector256<ushort> AddSaturate(Vector256<ushort> left, Vector256<ushort> right);

        [CS2X.Native("cs2x_x86_Avx2_SubtractSaturate_v256i8_v256i8")]
        public static extern Vector256<sbyte> SubtractSaturate(Vector256<sbyte> left, Vector256<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx2_SubtractSaturate_v256u8_v256u8")]
        public static extern Vector256<byte> SubtractSaturate(Vector256<byte> left, Vector256<byte> right);

        [CS2X.Native("cs2x_x86_Avx2_SubtractSaturate_v256i16_v256i16")]
        public static extern Vector256<short> SubtractSaturate(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx2_SubtractSaturate_v256u16_v256u16")]
        public static extern Vector256<ushort> SubtractSaturate(Vector256<ushort> left, Vector256<ushort> right);

        [CS2X.Native("cs2x_x86_Avx2_AlignRight_v256i8_v256i8_u8")]
        public static extern Vector256<sbyte> AlignRight(Vector256<sbyte> left, Vector256<sbyte> right, [ConstantExpected] byte mask);

        [CS2X.Native("cs2x_x86_Avx2_AlignRight_v256u8_v256u8_u8")]
        public static extern Vector256<byte> AlignRight(Vector256<byte> left, Vector256<byte> right, [ConstantExpected] byte mask);

        [CS2X.Native("cs2x_x86_Avx2_AlignRight_v256i16_v256i16_u8")]
        public static extern Vector256<short> AlignRight(Vector256<short> left, Vector256<short> right, [ConstantExpected] byte mask);

        [CS2X.Native("cs2x_x86_Avx2_AlignRight_v256u16_v256u16_u8")]
        public static extern Vector256<ushort> AlignRight(Vector256<ushort> left, Vector256<ushort> right, [ConstantExpected] byte mask);

        [CS2X.Native("cs2x_x86_Avx2_AlignRight_v256i32_v256i32_u8")]
        public static extern Vector256<int> AlignRight(Vector256<int> left, Vector256<int> right, [ConstantExpected] byte mask);

        [CS2X.Native("cs2x_x86_Avx2_AlignRight_v256u32_v256u32_u8")]
        public static extern Vector256<uint> AlignRight(Vector256<uint> left, Vector256<uint> right, [ConstantExpected] byte mask);

        [CS2X.Native("cs2x_x86_Avx2_AlignRight_v256i64_v256i64_u8")]
        public static extern Vector256<long> AlignRight(Vector256<long> left, Vector256<long> right, [ConstantExpected] byte mask);

        [CS2X.Native("cs2x_x86_Avx2_AlignRight_v256u64_v256u64_u8")]
        public static extern Vector256<ulong> AlignRight(Vector256<ulong> left, Vector256<ulong> right, [ConstantExpected] byte mask);

        [CS2X.Native("cs2x_x86_Avx2_And_v256i8_v256i8")]
        public static extern Vector256<sbyte> And(Vector256<sbyte> left, Vector256<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx2_And_v256u8_v256u8")]
        public static extern Vector256<byte> And(Vector256<byte> left, Vector256<byte> right);

        [CS2X.Native("cs2x_x86_Avx2_And_v256i16_v256i16")]
        public static extern Vector256<short> And(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx2_And_v256u16_v256u16")]
        public static extern Vector256<ushort> And(Vector256<ushort> left, Vector256<ushort> right);

        [CS2X.Native("cs2x_x86_Avx2_And_v256i32_v256i32")]
        public static extern Vector256<int> And(Vector256<int> left, Vector256<int> right);

        [CS2X.Native("cs2x_x86_Avx2_And_v256u32_v256u32")]
        public static extern Vector256<uint> And(Vector256<uint> left, Vector256<uint> right);

        [CS2X.Native("cs2x_x86_Avx2_And_v256i64_v256i64")]
        public static extern Vector256<long> And(Vector256<long> left, Vector256<long> right);

        [CS2X.Native("cs2x_x86_Avx2_And_v256u64_v256u64")]
        public static extern Vector256<ulong> And(Vector256<ulong> left, Vector256<ulong> right);

        [CS2X.Native("cs2x_x86_Avx2_Or_v256i8_v256i8")]
        public static extern Vector256<sbyte> Or(Vector256<sbyte> left, Vector256<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx2_Or_v256u8_v256u8")]
        public static extern Vector256<byte> Or(Vector256<byte> left, Vector256<byte> right);

        [CS2X.Native("cs2x_x86_Avx2_Or_v256i16_v256i16")]
        public static extern Vector256<short> Or(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx2_Or_v256u16_v256u16")]
        public static extern Vector256<ushort> Or(Vector256<ushort> left, Vector256<ushort> right);

        [CS2X.Native("cs2x_x86_Avx2_Or_v256i32_v256i32")]
        public static extern Vector256<int> Or(Vector256<int> left, Vector256<int> right);

        [CS2X.Native("cs2x_x86_Avx2_Or_v256u32_v256u32")]
        public static extern Vector256<uint> Or(Vector256<uint> left, Vector256<uint> right);

        [CS2X.Native("cs2x_x86_Avx2_Or_v256i64_v256i64")]
        public static extern Vector256<long> Or(Vector256<long> left, Vector256<long> right);

        [CS2X.Native("cs2x_x86_Avx2_Or_v256u64_v256u64")]
        public static extern Vector256<ulong> Or(Vector256<ulong> left, Vector256<ulong> right);

        [CS2X.Native("cs2x_x86_Avx2_Xor_v256i8_v256i8")]
        public static extern Vector256<sbyte> Xor(Vector256<sbyte> left, Vector256<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx2_Xor_v256u8_v256u8")]
        public static extern Vector256<byte> Xor(Vector256<byte> left, Vector256<byte> right);

        [CS2X.Native("cs2x_x86_Avx2_Xor_v256i16_v256i16")]
        public static extern Vector256<short> Xor(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx2_Xor_v256u16_v256u16")]
        public static extern Vector256<ushort> Xor(Vector256<ushort> left, Vector256<ushort> right);

        [CS2X.Native("cs2x_x86_Avx2_Xor_v256i32_v256i32")]
        public static extern Vector256<int> Xor(Vector256<int> left, Vector256<int> right);

        [CS2X.Native("cs2x_x86_Avx2_Xor_v256u32_v256u32")]
        public static extern Vector256<uint> Xor(Vector256<uint> left, Vector256<uint> right);

        [CS2X.Native("cs2x_x86_Avx2_Xor_v256i64_v256i64")]
        public static extern Vector256<long> Xor(Vector256<long> left, Vector256<long> right);

        [CS2X.Native("cs2x_x86_Avx2_Xor_v256u64_v256u64")]
        public static extern Vector256<ulong> Xor(Vector256<ulong> left, Vector256<ulong> right);

        [CS2X.Native("cs2x_x86_Avx2_AndNot_v256i8_v256i8")]
        public static extern Vector256<sbyte> AndNot(Vector256<sbyte> left, Vector256<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx2_AndNot_v256u8_v256u8")]
        public static extern Vector256<byte> AndNot(Vector256<byte> left, Vector256<byte> right);

        [CS2X.Native("cs2x_x86_Avx2_AndNot_v256i16_v256i16")]
        public static extern Vector256<short> AndNot(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx2_AndNot_v256u16_v256u16")]
        public static extern Vector256<ushort> AndNot(Vector256<ushort> left, Vector256<ushort> right);

        [CS2X.Native("cs2x_x86_Avx2_AndNot_v256i32_v256i32")]
        public static extern Vector256<int> AndNot(Vector256<int> left, Vector256<int> right);

        [CS2X.Native("cs2x_x86_Avx2_AndNot_v256u32_v256u32")]
        public static extern Vector256<uint> AndNot(Vector256<uint> left, Vector256<uint> right);

        [CS2X.Native("cs2x_x86_Avx2_AndNot_v256i64_v256i64")]
        public static extern Vector256<long> AndNot(Vector256<long> left, Vector256<long> right);

        [CS2X.Native("cs2x_x86_Avx2_AndNot_v256u64_v256u64")]
        public static extern Vector256<ulong> AndNot(Vector256<ulong> left, Vector256<ulong> right);

        [CS2X.Native("cs2x_x86_Avx2_Average_v256u8_v256u8")]
        public static extern Vector256<byte> Average(Vector256<byte> left, Vector256<byte> right);

        [CS2X.Native("cs2x_x86_Avx2_Average_v256u16_v256u16")]
        public static extern Vector256<ushort> Average(Vector256<ushort> left, Vector256<ushort> right);

        [CS2X.Native("cs2x_x86_Avx2_Blend_v256i16_v256i16_u8")]
        public static extern Vector256<short> Blend(Vector256<short> left, Vector256<short> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx2_Blend_v256u16_v256u16_u8")]
        public static extern Vector256<ushort> Blend(Vector256<ushort> left, Vector256<ushort> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx2_Blend_v256i32_v256i32_u8")]
        public static extern Vector256<int> Blend(Vector256<int> left, Vector256<int> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx2_Blend_v256u32_v256u32_u8")]
        public static extern Vector256<uint> Blend(Vector256<uint> left, Vector256<uint> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx2_Blend_v128i32_v128i32_u8")]
        public static extern Vector128<int> Blend(Vector128<int> left, Vector128<int> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx2_Blend_v128u32_v128u32_u8")]
        public static extern Vector128<uint> Blend(Vector128<uint> left, Vector128<uint> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx2_BlendVariable_v256i8_v256i8_v256i8")]
        public static extern Vector256<sbyte> BlendVariable(Vector256<sbyte> left, Vector256<sbyte> right, Vector256<sbyte> mask);

        [CS2X.Native("cs2x_x86_Avx2_BlendVariable_v256u8_v256u8_v256u8")]
        public static extern Vector256<byte> BlendVariable(Vector256<byte> left, Vector256<byte> right, Vector256<byte> mask);

        [CS2X.Native("cs2x_x86_Avx2_BlendVariable_v256i16_v256i16_v256i16")]
        public static extern Vector256<short> BlendVariable(Vector256<short> left, Vector256<short> right, Vector256<short> mask);

        [CS2X.Native("cs2x_x86_Avx2_BlendVariable_v256u16_v256u16_v256u16")]
        public static extern Vector256<ushort> BlendVariable(Vector256<ushort> left, Vector256<ushort> right, Vector256<ushort> mask);

        [CS2X.Native("cs2x_x86_Avx2_BlendVariable_v256i32_v256i32_v256i32")]
        public static extern Vector256<int> BlendVariable(Vector256<int> left, Vector256<int> right, Vector256<int> mask);

        [CS2X.Native("cs2x_x86_Avx2_BlendVariable_v256u32_v256u32_v256u32")]
        public static extern Vector256<uint> BlendVariable(Vector256<uint> left, Vector256<uint> right, Vector256<uint> mask);

        [CS2X.Native("cs2x_x86_Avx2_BlendVariable_v256i64_v256i64_v256i64")]
        public static extern Vector256<long> BlendVariable(Vector256<long> left, Vector256<long> right, Vector256<long> mask);

        [CS2X.Native("cs2x_x86_Avx2_BlendVariable_v256u64_v256u64_v256u64")]
        public static extern Vector256<ulong> BlendVariable(Vector256<ulong> left, Vector256<ulong> right, Vector256<ulong> mask);

        [CS2X.Native("cs2x_x86_Avx2_BroadcastScalarToVector128_v128i8")]
        public static extern Vector128<sbyte> BroadcastScalarToVector128(Vector128<sbyte> value);

        [CS2X.Native("cs2x_x86_Avx2_BroadcastScalarToVector128_v128u8")]
        public static extern Vector128<byte> BroadcastScalarToVector128(Vector128<byte> value);

        [CS2X.Native("cs2x_x86_Avx2_BroadcastScalarToVector128_v128i16")]
        public static extern Vector128<short> BroadcastScalarToVector128(Vector128<short> value);

        [CS2X.Native("cs2x_x86_Avx2_BroadcastScalarToVector128_v128u16")]
        public static extern Vector128<ushort> BroadcastScalarToVector128(Vector128<ushort> value);

        [CS2X.Native("cs2x_x86_Avx2_BroadcastScalarToVector128_v128i32")]
        public static extern Vector128<int> BroadcastScalarToVector128(Vector128<int> value);

        [CS2X.Native("cs2x_x86_Avx2_BroadcastScalarToVector128_v128u32")]
        public static extern Vector128<uint> BroadcastScalarToVector128(Vector128<uint> value);

        [CS2X.Native("cs2x_x86_Avx2_BroadcastScalarToVector128_v128i64")]
        public static extern Vector128<long> BroadcastScalarToVector128(Vector128<long> value);

        [CS2X.Native("cs2x_x86_Avx2_BroadcastScalarToVector128_v128u64")]
        public static extern Vector128<ulong> BroadcastScalarToVector128(Vector128<ulong> value);

        [CS2X.Native("cs2x_x86_Avx2_BroadcastScalarToVector128_v128f32")]
        public static extern Vector128<float> BroadcastScalarToVector128(Vector128<float> value);

        [CS2X.Native("cs2x_x86_Avx2_BroadcastScalarToVector128_v128f64")]
        public static extern Vector128<double> BroadcastScalarToVector128(Vector128<double> value);

        [CS2X.Native("cs2x_x86_Avx2_BroadcastScalarToVector256_v128i8")]
        public static extern Vector256<sbyte> BroadcastScalarToVector256(Vector128<sbyte> value);

        [CS2X.Native("cs2x_x86_Avx2_BroadcastScalarToVector256_v128u8")]
        public static extern Vector256<byte> BroadcastScalarToVector256(Vector128<byte> value);

        [CS2X.Native("cs2x_x86_Avx2_BroadcastScalarToVector256_v128i16")]
        public static extern Vector256<short> BroadcastScalarToVector256(Vector128<short> value);

        [CS2X.Native("cs2x_x86_Avx2_BroadcastScalarToVector256_v128u16")]
        public static extern Vector256<ushort> BroadcastScalarToVector256(Vector128<ushort> value);

        [CS2X.Native("cs2x_x86_Avx2_BroadcastScalarToVector256_v128i32")]
        public static extern Vector256<int> BroadcastScalarToVector256(Vector128<int> value);

        [CS2X.Native("cs2x_x86_Avx2_BroadcastScalarToVector256_v128u32")]
        public static extern Vector256<uint> BroadcastScalarToVector256(Vector128<uint> value);

        [CS2X.Native("cs2x_x86_Avx2_BroadcastScalarToVector256_v128i64")]
        public static extern Vector256<long> BroadcastScalarToVector256(Vector128<long> value);

        [CS2X.Native("cs2x_x86_Avx2_BroadcastScalarToVector256_v128u64")]
        public static extern Vector256<ulong> BroadcastScalarToVector256(Vector128<ulong> value);

        [CS2X.Native("cs2x_x86_Avx2_BroadcastScalarToVector256_v128f32")]
        public static extern Vector256<float> BroadcastScalarToVector256(Vector128<float> value);

        [CS2X.Native("cs2x_x86_Avx2_BroadcastScalarToVector256_v128f64")]
        public static extern Vector256<double> BroadcastScalarToVector256(Vector128<double> value);

        [CS2X.Native("cs2x_x86_Avx2_CompareEqual_v256i8_v256i8")]
        public static extern Vector256<sbyte> CompareEqual(Vector256<sbyte> left, Vector256<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx2_CompareEqual_v256u8_v256u8")]
        public static extern Vector256<byte> CompareEqual(Vector256<byte> left, Vector256<byte> right);

        [CS2X.Native("cs2x_x86_Avx2_CompareEqual_v256i16_v256i16")]
        public static extern Vector256<short> CompareEqual(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx2_CompareEqual_v256u16_v256u16")]
        public static extern Vector256<ushort> CompareEqual(Vector256<ushort> left, Vector256<ushort> right);

        [CS2X.Native("cs2x_x86_Avx2_CompareEqual_v256i32_v256i32")]
        public static extern Vector256<int> CompareEqual(Vector256<int> left, Vector256<int> right);

        [CS2X.Native("cs2x_x86_Avx2_CompareEqual_v256u32_v256u32")]
        public static extern Vector256<uint> CompareEqual(Vector256<uint> left, Vector256<uint> right);

        [CS2X.Native("cs2x_x86_Avx2_CompareEqual_v256i64_v256i64")]
        public static extern Vector256<long> CompareEqual(Vector256<long> left, Vector256<long> right);

        [CS2X.Native("cs2x_x86_Avx2_CompareEqual_v256u64_v256u64")]
        public static extern Vector256<ulong> CompareEqual(Vector256<ulong> left, Vector256<ulong> right);

        [CS2X.Native("cs2x_x86_Avx2_CompareGreaterThan_v256i8_v256i8")]
        public static extern Vector256<sbyte> CompareGreaterThan(Vector256<sbyte> left, Vector256<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx2_CompareGreaterThan_v256i16_v256i16")]
        public static extern Vector256<short> CompareGreaterThan(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx2_CompareGreaterThan_v256i32_v256i32")]
        public static extern Vector256<int> CompareGreaterThan(Vector256<int> left, Vector256<int> right);

        [CS2X.Native("cs2x_x86_Avx2_CompareGreaterThan_v256i64_v256i64")]
        public static extern Vector256<long> CompareGreaterThan(Vector256<long> left, Vector256<long> right);

        [CS2X.Native("cs2x_x86_Avx2_ConvertToVector256Int16_v128i8")]
        public static extern Vector256<short> ConvertToVector256Int16(Vector128<sbyte> value);

        [CS2X.Native("cs2x_x86_Avx2_ConvertToVector256Int16_v128u8")]
        public static extern Vector256<short> ConvertToVector256Int16(Vector128<byte> value);

        [CS2X.Native("cs2x_x86_Avx2_ConvertToVector256Int32_v128i8")]
        public static extern Vector256<int> ConvertToVector256Int32(Vector128<sbyte> value);

        [CS2X.Native("cs2x_x86_Avx2_ConvertToVector256Int32_v128u8")]
        public static extern Vector256<int> ConvertToVector256Int32(Vector128<byte> value);

        [CS2X.Native("cs2x_x86_Avx2_ConvertToVector256Int32_v128i16")]
        public static extern Vector256<int> ConvertToVector256Int32(Vector128<short> value);

        [CS2X.Native("cs2x_x86_Avx2_ConvertToVector256Int32_v128u16")]
        public static extern Vector256<int> ConvertToVector256Int32(Vector128<ushort> value);

        [CS2X.Native("cs2x_x86_Avx2_ConvertToVector256Int64_v128i8")]
        public static extern Vector256<long> ConvertToVector256Int64(Vector128<sbyte> value);

        [CS2X.Native("cs2x_x86_Avx2_ConvertToVector256Int64_v128u8")]
        public static extern Vector256<long> ConvertToVector256Int64(Vector128<byte> value);

        [CS2X.Native("cs2x_x86_Avx2_ConvertToVector256Int64_v128i16")]
        public static extern Vector256<long> ConvertToVector256Int64(Vector128<short> value);

        [CS2X.Native("cs2x_x86_Avx2_ConvertToVector256Int64_v128u16")]
        public static extern Vector256<long> ConvertToVector256Int64(Vector128<ushort> value);

        [CS2X.Native("cs2x_x86_Avx2_ConvertToVector256Int64_v128i32")]
        public static extern Vector256<long> ConvertToVector256Int64(Vector128<int> value);

        [CS2X.Native("cs2x_x86_Avx2_ConvertToVector256Int64_v128u32")]
        public static extern Vector256<long> ConvertToVector256Int64(Vector128<uint> value);

        [CS2X.Native("cs2x_x86_Avx2_ExtractVector128_v256i8_u8")]
        public static new extern Vector128<sbyte> ExtractVector128(Vector256<sbyte> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx2_ExtractVector128_v256u8_u8")]
        public static new extern Vector128<byte> ExtractVector128(Vector256<byte> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx2_ExtractVector128_v256i16_u8")]
        public static new extern Vector128<short> ExtractVector128(Vector256<short> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx2_ExtractVector128_v256u16_u8")]
        public static new extern Vector128<ushort> ExtractVector128(Vector256<ushort> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx2_ExtractVector128_v256i32_u8")]
        public static new extern Vector128<int> ExtractVector128(Vector256<int> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx2_ExtractVector128_v256u32_u8")]
        public static new extern Vector128<uint> ExtractVector128(Vector256<uint> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx2_ExtractVector128_v256i64_u8")]
        public static new extern Vector128<long> ExtractVector128(Vector256<long> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx2_ExtractVector128_v256u64_u8")]
        public static new extern Vector128<ulong> ExtractVector128(Vector256<ulong> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx2_InsertVector128_v256i8_v128i8_u8")]
        public static new extern Vector256<sbyte> InsertVector128(Vector256<sbyte> value, Vector128<sbyte> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx2_InsertVector128_v256u8_v128u8_u8")]
        public static new extern Vector256<byte> InsertVector128(Vector256<byte> value, Vector128<byte> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx2_InsertVector128_v256i16_v128i16_u8")]
        public static new extern Vector256<short> InsertVector128(Vector256<short> value, Vector128<short> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx2_InsertVector128_v256u16_v128u16_u8")]
        public static new extern Vector256<ushort> InsertVector128(Vector256<ushort> value, Vector128<ushort> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx2_InsertVector128_v256i32_v128i32_u8")]
        public static new extern Vector256<int> InsertVector128(Vector256<int> value, Vector128<int> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx2_InsertVector128_v256u32_v128u32_u8")]
        public static new extern Vector256<uint> InsertVector128(Vector256<uint> value, Vector128<uint> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx2_InsertVector128_v256i64_v128i64_u8")]
        public static new extern Vector256<long> InsertVector128(Vector256<long> value, Vector128<long> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx2_InsertVector128_v256u64_v128u64_u8")]
        public static new extern Vector256<ulong> InsertVector128(Vector256<ulong> value, Vector128<ulong> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx2_HorizontalAdd_v256i16_v256i16")]
        public static extern Vector256<short> HorizontalAdd(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx2_HorizontalAdd_v256i32_v256i32")]
        public static extern Vector256<int> HorizontalAdd(Vector256<int> left, Vector256<int> right);

        [CS2X.Native("cs2x_x86_Avx2_HorizontalAddSaturate_v256i16_v256i16")]
        public static extern Vector256<short> HorizontalAddSaturate(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx2_HorizontalSubtract_v256i16_v256i16")]
        public static extern Vector256<short> HorizontalSubtract(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx2_HorizontalSubtract_v256i32_v256i32")]
        public static extern Vector256<int> HorizontalSubtract(Vector256<int> left, Vector256<int> right);

        [CS2X.Native("cs2x_x86_Avx2_HorizontalSubtractSaturate_v256i16_v256i16")]
        public static extern Vector256<short> HorizontalSubtractSaturate(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx2_Max_v256i8_v256i8")]
        public static extern Vector256<sbyte> Max(Vector256<sbyte> left, Vector256<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx2_Max_v256u8_v256u8")]
        public static extern Vector256<byte> Max(Vector256<byte> left, Vector256<byte> right);

        [CS2X.Native("cs2x_x86_Avx2_Max_v256i16_v256i16")]
        public static extern Vector256<short> Max(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx2_Max_v256u16_v256u16")]
        public static extern Vector256<ushort> Max(Vector256<ushort> left, Vector256<ushort> right);

        [CS2X.Native("cs2x_x86_Avx2_Max_v256i32_v256i32")]
        public static extern Vector256<int> Max(Vector256<int> left, Vector256<int> right);

        [CS2X.Native("cs2x_x86_Avx2_Max_v256u32_v256u32")]
        public static extern Vector256<uint> Max(Vector256<uint> left, Vector256<uint> right);

        [CS2X.Native("cs2x_x86_Avx2_Min_v256i8_v256i8")]
        public static extern Vector256<sbyte> Min(Vector256<sbyte> left, Vector256<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx2_Min_v256u8_v256u8")]
        public static extern Vector256<byte> Min(Vector256<byte> left, Vector256<byte> right);

        [CS2X.Native("cs2x_x86_Avx2_Min_v256i16_v256i16")]
        public static extern Vector256<short> Min(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx2_Min_v256u16_v256u16")]
        public static extern Vector256<ushort> Min(Vector256<ushort> left, Vector256<ushort> right);

        [CS2X.Native("cs2x_x86_Avx2_Min_v256i32_v256i32")]
        public static extern Vector256<int> Min(Vector256<int> left, Vector256<int> right);

        [CS2X.Native("cs2x_x86_Avx2_Min_v256u32_v256u32")]
        public static extern Vector256<uint> Min(Vector256<uint> left, Vector256<uint> right);

        [CS2X.Native("cs2x_x86_Avx2_MoveMask_v256i8")]
        public static extern int MoveMask(Vector256<sbyte> value);

        [CS2X.Native("cs2x_x86_Avx2_MoveMask_v256u8")]
        public static extern int MoveMask(Vector256<byte> value);

        [CS2X.Native("cs2x_x86_Avx2_Multiply_v256i32_v256i32")]
        public static extern Vector256<long> Multiply(Vector256<int> left, Vector256<int> right);

        [CS2X.Native("cs2x_x86_Avx2_Multiply_v256u32_v256u32")]
        public static extern Vector256<ulong> Multiply(Vector256<uint> left, Vector256<uint> right);

        [CS2X.Native("cs2x_x86_Avx2_MultiplyHigh_v256i16_v256i16")]
        public static extern Vector256<short> MultiplyHigh(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx2_MultiplyHigh_v256u16_v256u16")]
        public static extern Vector256<ushort> MultiplyHigh(Vector256<ushort> left, Vector256<ushort> right);

        [CS2X.Native("cs2x_x86_Avx2_MultiplyHighRoundScale_v256i16_v256i16")]
        public static extern Vector256<short> MultiplyHighRoundScale(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx2_MultiplyLow_v256i16_v256i16")]
        public static extern Vector256<short> MultiplyLow(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx2_MultiplyLow_v256u16_v256u16")]
        public static extern Vector256<ushort> MultiplyLow(Vector256<ushort> left, Vector256<ushort> right);

        [CS2X.Native("cs2x_x86_Avx2_MultiplyLow_v256i32_v256i32")]
        public static extern Vector256<int> MultiplyLow(Vector256<int> left, Vector256<int> right);

        [CS2X.Native("cs2x_x86_Avx2_MultiplyLow_v256u32_v256u32")]
        public static extern Vector256<uint> MultiplyLow(Vector256<uint> left, Vector256<uint> right);

        [CS2X.Native("cs2x_x86_Avx2_MultiplyAddAdjacent_v256i16_v256i16")]
        public static extern Vector256<int> MultiplyAddAdjacent(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx2_MultiplyAddAdjacent_v256u8_v256i8")]
        public static extern Vector256<short> MultiplyAddAdjacent(Vector256<byte> left, Vector256<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx2_PackSignedSaturate_v256i16_v256i16")]
        public static extern Vector256<sbyte> PackSignedSaturate(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx2_PackSignedSaturate_v256i32_v256i32")]
        public static extern Vector256<short> PackSignedSaturate(Vector256<int> left, Vector256<int> right);

        [CS2X.Native("cs2x_x86_Avx2_PackUnsignedSaturate_v256i16_v256i16")]
        public static extern Vector256<byte> PackUnsignedSaturate(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx2_PackUnsignedSaturate_v256i32_v256i32")]
        public static extern Vector256<ushort> PackUnsignedSaturate(Vector256<int> left, Vector256<int> right);

        [CS2X.Native("cs2x_x86_Avx2_Permute2x128_v256i8_v256i8_u8")]
        public static new extern Vector256<sbyte> Permute2x128(Vector256<sbyte> left, Vector256<sbyte> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx2_Permute2x128_v256u8_v256u8_u8")]
        public static new extern Vector256<byte> Permute2x128(Vector256<byte> left, Vector256<byte> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx2_Permute2x128_v256i16_v256i16_u8")]
        public static new extern Vector256<short> Permute2x128(Vector256<short> left, Vector256<short> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx2_Permute2x128_v256u16_v256u16_u8")]
        public static new extern Vector256<ushort> Permute2x128(Vector256<ushort> left, Vector256<ushort> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx2_Permute2x128_v256i32_v256i32_u8")]
        public static new extern Vector256<int> Permute2x128(Vector256<int> left, Vector256<int> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx2_Permute2x128_v256u32_v256u32_u8")]
        public static new extern Vector256<uint> Permute2x128(Vector256<uint> left, Vector256<uint> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx2_Permute2x128_v256i64_v256i64_u8")]
        public static new extern Vector256<long> Permute2x128(Vector256<long> left, Vector256<long> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx2_Permute2x128_v256u64_v256u64_u8")]
        public static new extern Vector256<ulong> Permute2x128(Vector256<ulong> left, Vector256<ulong> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx2_Permute4x64_v256i64_u8")]
        public static extern Vector256<long> Permute4x64(Vector256<long> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx2_Permute4x64_v256u64_u8")]
        public static extern Vector256<ulong> Permute4x64(Vector256<ulong> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx2_Permute4x64_v256f64_u8")]
        public static extern Vector256<double> Permute4x64(Vector256<double> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx2_PermuteVar8x32_v256i32_v256i32")]
        public static extern Vector256<int> PermuteVar8x32(Vector256<int> left, Vector256<int> control);

        [CS2X.Native("cs2x_x86_Avx2_PermuteVar8x32_v256u32_v256u32")]
        public static extern Vector256<uint> PermuteVar8x32(Vector256<uint> left, Vector256<uint> control);

        [CS2X.Native("cs2x_x86_Avx2_PermuteVar8x32_v256f32_v256i32")]
        public static extern Vector256<float> PermuteVar8x32(Vector256<float> left, Vector256<int> control);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogical_v256i16_u8")]
        public static extern Vector256<short> ShiftLeftLogical(Vector256<short> value, byte count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogical_v256i16_v128i16")]
        public static extern Vector256<short> ShiftLeftLogical(Vector256<short> value, Vector128<short> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogical_v256u16_u8")]
        public static extern Vector256<ushort> ShiftLeftLogical(Vector256<ushort> value, byte count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogical_v256u16_v128u16")]
        public static extern Vector256<ushort> ShiftLeftLogical(Vector256<ushort> value, Vector128<ushort> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogical_v256i32_u8")]
        public static extern Vector256<int> ShiftLeftLogical(Vector256<int> value, byte count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogical_v256i32_v128i32")]
        public static extern Vector256<int> ShiftLeftLogical(Vector256<int> value, Vector128<int> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogical_v256u32_u8")]
        public static extern Vector256<uint> ShiftLeftLogical(Vector256<uint> value, byte count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogical_v256u32_v128u32")]
        public static extern Vector256<uint> ShiftLeftLogical(Vector256<uint> value, Vector128<uint> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogical_v256i64_u8")]
        public static extern Vector256<long> ShiftLeftLogical(Vector256<long> value, byte count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogical_v256i64_v128i64")]
        public static extern Vector256<long> ShiftLeftLogical(Vector256<long> value, Vector128<long> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogical_v256u64_u8")]
        public static extern Vector256<ulong> ShiftLeftLogical(Vector256<ulong> value, byte count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogical_v256u64_v128u64")]
        public static extern Vector256<ulong> ShiftLeftLogical(Vector256<ulong> value, Vector128<ulong> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogical_v256i16_u8")]
        public static extern Vector256<short> ShiftRightLogical(Vector256<short> value, byte count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogical_v256i16_v128i16")]
        public static extern Vector256<short> ShiftRightLogical(Vector256<short> value, Vector128<short> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogical_v256u16_u8")]
        public static extern Vector256<ushort> ShiftRightLogical(Vector256<ushort> value, byte count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogical_v256u16_v128u16")]
        public static extern Vector256<ushort> ShiftRightLogical(Vector256<ushort> value, Vector128<ushort> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogical_v256i32_u8")]
        public static extern Vector256<int> ShiftRightLogical(Vector256<int> value, byte count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogical_v256i32_v128i32")]
        public static extern Vector256<int> ShiftRightLogical(Vector256<int> value, Vector128<int> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogical_v256u32_u8")]
        public static extern Vector256<uint> ShiftRightLogical(Vector256<uint> value, byte count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogical_v256u32_v128u32")]
        public static extern Vector256<uint> ShiftRightLogical(Vector256<uint> value, Vector128<uint> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogical_v256i64_u8")]
        public static extern Vector256<long> ShiftRightLogical(Vector256<long> value, byte count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogical_v256i64_v128i64")]
        public static extern Vector256<long> ShiftRightLogical(Vector256<long> value, Vector128<long> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogical_v256u64_u8")]
        public static extern Vector256<ulong> ShiftRightLogical(Vector256<ulong> value, byte count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogical_v256u64_v128u64")]
        public static extern Vector256<ulong> ShiftRightLogical(Vector256<ulong> value, Vector128<ulong> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightArithmetic_v256i16_u8")]
        public static extern Vector256<short> ShiftRightArithmetic(Vector256<short> value, byte count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightArithmetic_v256i16_v128i16")]
        public static extern Vector256<short> ShiftRightArithmetic(Vector256<short> value, Vector128<short> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightArithmetic_v256i32_u8")]
        public static extern Vector256<int> ShiftRightArithmetic(Vector256<int> value, byte count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightArithmetic_v256i32_v128i32")]
        public static extern Vector256<int> ShiftRightArithmetic(Vector256<int> value, Vector128<int> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogical128BitLane_v256i8_u8")]
        public static extern Vector256<sbyte> ShiftLeftLogical128BitLane(Vector256<sbyte> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogical128BitLane_v256u8_u8")]
        public static extern Vector256<byte> ShiftLeftLogical128BitLane(Vector256<byte> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogical128BitLane_v256i16_u8")]
        public static extern Vector256<short> ShiftLeftLogical128BitLane(Vector256<short> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogical128BitLane_v256u16_u8")]
        public static extern Vector256<ushort> ShiftLeftLogical128BitLane(Vector256<ushort> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogical128BitLane_v256i32_u8")]
        public static extern Vector256<int> ShiftLeftLogical128BitLane(Vector256<int> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogical128BitLane_v256u32_u8")]
        public static extern Vector256<uint> ShiftLeftLogical128BitLane(Vector256<uint> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogical128BitLane_v256i64_u8")]
        public static extern Vector256<long> ShiftLeftLogical128BitLane(Vector256<long> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogical128BitLane_v256u64_u8")]
        public static extern Vector256<ulong> ShiftLeftLogical128BitLane(Vector256<ulong> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogical128BitLane_v256i8_u8")]
        public static extern Vector256<sbyte> ShiftRightLogical128BitLane(Vector256<sbyte> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogical128BitLane_v256u8_u8")]
        public static extern Vector256<byte> ShiftRightLogical128BitLane(Vector256<byte> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogical128BitLane_v256i16_u8")]
        public static extern Vector256<short> ShiftRightLogical128BitLane(Vector256<short> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogical128BitLane_v256u16_u8")]
        public static extern Vector256<ushort> ShiftRightLogical128BitLane(Vector256<ushort> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogical128BitLane_v256i32_u8")]
        public static extern Vector256<int> ShiftRightLogical128BitLane(Vector256<int> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogical128BitLane_v256u32_u8")]
        public static extern Vector256<uint> ShiftRightLogical128BitLane(Vector256<uint> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogical128BitLane_v256i64_u8")]
        public static extern Vector256<long> ShiftRightLogical128BitLane(Vector256<long> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogical128BitLane_v256u64_u8")]
        public static extern Vector256<ulong> ShiftRightLogical128BitLane(Vector256<ulong> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogicalVariable_v256i32_v256u32")]
        public static extern Vector256<int> ShiftLeftLogicalVariable(Vector256<int> value, Vector256<uint> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogicalVariable_v128i32_v128u32")]
        public static extern Vector128<int> ShiftLeftLogicalVariable(Vector128<int> value, Vector128<uint> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogicalVariable_v256u32_v256u32")]
        public static extern Vector256<uint> ShiftLeftLogicalVariable(Vector256<uint> value, Vector256<uint> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogicalVariable_v128u32_v128u32")]
        public static extern Vector128<uint> ShiftLeftLogicalVariable(Vector128<uint> value, Vector128<uint> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogicalVariable_v256i64_v256u64")]
        public static extern Vector256<long> ShiftLeftLogicalVariable(Vector256<long> value, Vector256<ulong> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogicalVariable_v128i64_v128u64")]
        public static extern Vector128<long> ShiftLeftLogicalVariable(Vector128<long> value, Vector128<ulong> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogicalVariable_v256u64_v256u64")]
        public static extern Vector256<ulong> ShiftLeftLogicalVariable(Vector256<ulong> value, Vector256<ulong> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftLeftLogicalVariable_v128u64_v128u64")]
        public static extern Vector128<ulong> ShiftLeftLogicalVariable(Vector128<ulong> value, Vector128<ulong> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogicalVariable_v256i32_v256u32")]
        public static extern Vector256<int> ShiftRightLogicalVariable(Vector256<int> value, Vector256<uint> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogicalVariable_v128i32_v128u32")]
        public static extern Vector128<int> ShiftRightLogicalVariable(Vector128<int> value, Vector128<uint> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogicalVariable_v256u32_v256u32")]
        public static extern Vector256<uint> ShiftRightLogicalVariable(Vector256<uint> value, Vector256<uint> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogicalVariable_v128u32_v128u32")]
        public static extern Vector128<uint> ShiftRightLogicalVariable(Vector128<uint> value, Vector128<uint> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogicalVariable_v256i64_v256u64")]
        public static extern Vector256<long> ShiftRightLogicalVariable(Vector256<long> value, Vector256<ulong> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogicalVariable_v128i64_v128u64")]
        public static extern Vector128<long> ShiftRightLogicalVariable(Vector128<long> value, Vector128<ulong> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogicalVariable_v256u64_v256u64")]
        public static extern Vector256<ulong> ShiftRightLogicalVariable(Vector256<ulong> value, Vector256<ulong> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightLogicalVariable_v128u64_v128u64")]
        public static extern Vector128<ulong> ShiftRightLogicalVariable(Vector128<ulong> value, Vector128<ulong> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightArithmeticVariable_v256i32_v256u32")]
        public static extern Vector256<int> ShiftRightArithmeticVariable(Vector256<int> value, Vector256<uint> count);

        [CS2X.Native("cs2x_x86_Avx2_ShiftRightArithmeticVariable_v128i32_v128u32")]
        public static extern Vector128<int> ShiftRightArithmeticVariable(Vector128<int> value, Vector128<uint> count);

        [CS2X.Native("cs2x_x86_Avx2_Shuffle_v256i8_v256i8")]
        public static extern Vector256<sbyte> Shuffle(Vector256<sbyte> value, Vector256<sbyte> mask);

        [CS2X.Native("cs2x_x86_Avx2_Shuffle_v256u8_v256u8")]
        public static extern Vector256<byte> Shuffle(Vector256<byte> value, Vector256<byte> mask);

        [CS2X.Native("cs2x_x86_Avx2_Shuffle_v256i32_u8")]
        public static extern Vector256<int> Shuffle(Vector256<int> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx2_Shuffle_v256u32_u8")]
        public static extern Vector256<uint> Shuffle(Vector256<uint> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx2_ShuffleHigh_v256i16_u8")]
        public static extern Vector256<short> ShuffleHigh(Vector256<short> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx2_ShuffleHigh_v256u16_u8")]
        public static extern Vector256<ushort> ShuffleHigh(Vector256<ushort> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx2_ShuffleLow_v256i16_u8")]
        public static extern Vector256<short> ShuffleLow(Vector256<short> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx2_ShuffleLow_v256u16_u8")]
        public static extern Vector256<ushort> ShuffleLow(Vector256<ushort> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx2_Sign_v256i8_v256i8")]
        public static extern Vector256<sbyte> Sign(Vector256<sbyte> left, Vector256<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx2_Sign_v256i16_v256i16")]
        public static extern Vector256<short> Sign(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx2_Sign_v256i32_v256i32")]
        public static extern Vector256<int> Sign(Vector256<int> left, Vector256<int> right);

        [CS2X.Native("cs2x_x86_Avx2_SumAbsoluteDifferences_v256u8_v256u8")]
        public static extern Vector256<ushort> SumAbsoluteDifferences(Vector256<byte> left, Vector256<byte> right);

        [CS2X.Native("cs2x_x86_Avx2_UnpackHigh_v256i8_v256i8")]
        public static extern Vector256<sbyte> UnpackHigh(Vector256<sbyte> left, Vector256<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx2_UnpackHigh_v256u8_v256u8")]
        public static extern Vector256<byte> UnpackHigh(Vector256<byte> left, Vector256<byte> right);

        [CS2X.Native("cs2x_x86_Avx2_UnpackHigh_v256i16_v256i16")]
        public static extern Vector256<short> UnpackHigh(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx2_UnpackHigh_v256u16_v256u16")]
        public static extern Vector256<ushort> UnpackHigh(Vector256<ushort> left, Vector256<ushort> right);

        [CS2X.Native("cs2x_x86_Avx2_UnpackHigh_v256i32_v256i32")]
        public static extern Vector256<int> UnpackHigh(Vector256<int> left, Vector256<int> right);

        [CS2X.Native("cs2x_x86_Avx2_UnpackHigh_v256u32_v256u32")]
        public static extern Vector256<uint> UnpackHigh(Vector256<uint> left, Vector256<uint> right);

        [CS2X.Native("cs2x_x86_Avx2_UnpackHigh_v256i64_v256i64")]
        public static extern Vector256<long> UnpackHigh(Vector256<long> left, Vector256<long> right);

        [CS2X.Native("cs2x_x86_Avx2_UnpackHigh_v256u64_v256u64")]
        public static extern Vector256<ulong> UnpackHigh(Vector256<ulong> left, Vector256<ulong> right);

        [CS2X.Native("cs2x_x86_Avx2_UnpackLow_v256i8_v256i8")]
        public static extern Vector256<sbyte> UnpackLow(Vector256<sbyte> left, Vector256<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx2_UnpackLow_v256u8_v256u8")]
        public static extern Vector256<byte> UnpackLow(Vector256<byte> left, Vector256<byte> right);

        [CS2X.Native("cs2x_x86_Avx2_UnpackLow_v256i16_v256i16")]
        public static extern Vector256<short> UnpackLow(Vector256<short> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_Avx2_UnpackLow_v256u16_v256u16")]
        public static extern Vector256<ushort> UnpackLow(Vector256<ushort> left, Vector256<ushort> right);

        [CS2X.Native("cs2x_x86_Avx2_UnpackLow_v256i32_v256i32")]
        public static extern Vector256<int> UnpackLow(Vector256<int> left, Vector256<int> right);

        [CS2X.Native("cs2x_x86_Avx2_UnpackLow_v256u32_v256u32")]
        public static extern Vector256<uint> UnpackLow(Vector256<uint> left, Vector256<uint> right);

        [CS2X.Native("cs2x_x86_Avx2_UnpackLow_v256i64_v256i64")]
        public static extern Vector256<long> UnpackLow(Vector256<long> left, Vector256<long> right);

        [CS2X.Native("cs2x_x86_Avx2_UnpackLow_v256u64_v256u64")]
        public static extern Vector256<ulong> UnpackLow(Vector256<ulong> left, Vector256<ulong> right);

        [CS2X.Native("cs2x_x86_Avx2_ConvertToInt32_v256i32")]
        public static extern int ConvertToInt32(Vector256<int> value);

        [CS2X.Native("cs2x_x86_Avx2_ConvertToUInt32_v256u32")]
        public static extern uint ConvertToUInt32(Vector256<uint> value);

        [CS2X.Native("cs2x_x86_Avx2_MultipleSumAbsoluteDifferences_v256u8_v256u8_u8")]
        public static extern Vector256<ushort> MultipleSumAbsoluteDifferences(Vector256<byte> left, Vector256<byte> right, [ConstantExpected] byte mask);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-level x86-64-v3" and up.</summary>
        [CS2X.NativeFeature("intrinsics-x86-avx2")]
        public new abstract class X64 : Avx.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx2_X64_IsSupported")] get; }
        }
    }
}

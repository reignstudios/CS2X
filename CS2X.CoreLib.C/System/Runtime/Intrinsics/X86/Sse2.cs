// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_x86.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.X86
{
    /// <summary>SSE2. IsSupported is true in a build with "--simd-level x86-64-v1" and up.</summary>
    [CS2X.NativeFeature("intrinsics-x86-sse2")]
    public abstract class Sse2 : Sse
    {
        internal Sse2() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Sse2_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Sse2_Add_v128f64_v128f64")]
        public static extern Vector128<double> Add(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_Subtract_v128f64_v128f64")]
        public static extern Vector128<double> Subtract(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_Multiply_v128f64_v128f64")]
        public static extern Vector128<double> Multiply(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_Divide_v128f64_v128f64")]
        public static extern Vector128<double> Divide(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_And_v128f64_v128f64")]
        public static extern Vector128<double> And(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_Or_v128f64_v128f64")]
        public static extern Vector128<double> Or(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_Xor_v128f64_v128f64")]
        public static extern Vector128<double> Xor(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_AndNot_v128f64_v128f64")]
        public static extern Vector128<double> AndNot(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_Min_v128f64_v128f64")]
        public static extern Vector128<double> Min(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_Max_v128f64_v128f64")]
        public static extern Vector128<double> Max(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_AddScalar_v128f64_v128f64")]
        public static extern Vector128<double> AddScalar(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_SubtractScalar_v128f64_v128f64")]
        public static extern Vector128<double> SubtractScalar(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_MultiplyScalar_v128f64_v128f64")]
        public static extern Vector128<double> MultiplyScalar(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_DivideScalar_v128f64_v128f64")]
        public static extern Vector128<double> DivideScalar(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_MinScalar_v128f64_v128f64")]
        public static extern Vector128<double> MinScalar(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_MaxScalar_v128f64_v128f64")]
        public static extern Vector128<double> MaxScalar(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_Sqrt_v128f64")]
        public static extern Vector128<double> Sqrt(Vector128<double> value);

        [CS2X.Native("cs2x_x86_Sse2_SqrtScalar_v128f64_v128f64")]
        public static extern Vector128<double> SqrtScalar(Vector128<double> upper, Vector128<double> value);

        [CS2X.Native("cs2x_x86_Sse2_CompareEqual_v128f64_v128f64")]
        public static extern Vector128<double> CompareEqual(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareNotEqual_v128f64_v128f64")]
        public static extern Vector128<double> CompareNotEqual(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareLessThan_v128f64_v128f64")]
        public static extern Vector128<double> CompareLessThan(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareLessThanOrEqual_v128f64_v128f64")]
        public static extern Vector128<double> CompareLessThanOrEqual(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareGreaterThan_v128f64_v128f64")]
        public static extern Vector128<double> CompareGreaterThan(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareGreaterThanOrEqual_v128f64_v128f64")]
        public static extern Vector128<double> CompareGreaterThanOrEqual(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareNotLessThan_v128f64_v128f64")]
        public static extern Vector128<double> CompareNotLessThan(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareNotLessThanOrEqual_v128f64_v128f64")]
        public static extern Vector128<double> CompareNotLessThanOrEqual(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareNotGreaterThan_v128f64_v128f64")]
        public static extern Vector128<double> CompareNotGreaterThan(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareNotGreaterThanOrEqual_v128f64_v128f64")]
        public static extern Vector128<double> CompareNotGreaterThanOrEqual(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareOrdered_v128f64_v128f64")]
        public static extern Vector128<double> CompareOrdered(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareUnordered_v128f64_v128f64")]
        public static extern Vector128<double> CompareUnordered(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareScalarEqual_v128f64_v128f64")]
        public static extern Vector128<double> CompareScalarEqual(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareScalarNotEqual_v128f64_v128f64")]
        public static extern Vector128<double> CompareScalarNotEqual(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareScalarLessThan_v128f64_v128f64")]
        public static extern Vector128<double> CompareScalarLessThan(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareScalarLessThanOrEqual_v128f64_v128f64")]
        public static extern Vector128<double> CompareScalarLessThanOrEqual(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareScalarGreaterThan_v128f64_v128f64")]
        public static extern Vector128<double> CompareScalarGreaterThan(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareScalarGreaterThanOrEqual_v128f64_v128f64")]
        public static extern Vector128<double> CompareScalarGreaterThanOrEqual(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareScalarNotLessThan_v128f64_v128f64")]
        public static extern Vector128<double> CompareScalarNotLessThan(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareScalarNotLessThanOrEqual_v128f64_v128f64")]
        public static extern Vector128<double> CompareScalarNotLessThanOrEqual(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareScalarNotGreaterThan_v128f64_v128f64")]
        public static extern Vector128<double> CompareScalarNotGreaterThan(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareScalarNotGreaterThanOrEqual_v128f64_v128f64")]
        public static extern Vector128<double> CompareScalarNotGreaterThanOrEqual(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareScalarOrdered_v128f64_v128f64")]
        public static extern Vector128<double> CompareScalarOrdered(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareScalarUnordered_v128f64_v128f64")]
        public static extern Vector128<double> CompareScalarUnordered(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareScalarOrderedEqual_v128f64_v128f64")]
        public static extern bool CompareScalarOrderedEqual(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareScalarOrderedNotEqual_v128f64_v128f64")]
        public static extern bool CompareScalarOrderedNotEqual(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareScalarOrderedLessThan_v128f64_v128f64")]
        public static extern bool CompareScalarOrderedLessThan(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareScalarOrderedLessThanOrEqual_v128f64_v128f64")]
        public static extern bool CompareScalarOrderedLessThanOrEqual(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareScalarOrderedGreaterThan_v128f64_v128f64")]
        public static extern bool CompareScalarOrderedGreaterThan(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareScalarOrderedGreaterThanOrEqual_v128f64_v128f64")]
        public static extern bool CompareScalarOrderedGreaterThanOrEqual(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareScalarUnorderedEqual_v128f64_v128f64")]
        public static extern bool CompareScalarUnorderedEqual(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareScalarUnorderedNotEqual_v128f64_v128f64")]
        public static extern bool CompareScalarUnorderedNotEqual(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareScalarUnorderedLessThan_v128f64_v128f64")]
        public static extern bool CompareScalarUnorderedLessThan(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareScalarUnorderedLessThanOrEqual_v128f64_v128f64")]
        public static extern bool CompareScalarUnorderedLessThanOrEqual(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareScalarUnorderedGreaterThan_v128f64_v128f64")]
        public static extern bool CompareScalarUnorderedGreaterThan(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareScalarUnorderedGreaterThanOrEqual_v128f64_v128f64")]
        public static extern bool CompareScalarUnorderedGreaterThanOrEqual(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_Add_v128i8_v128i8")]
        public static extern Vector128<sbyte> Add(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_x86_Sse2_Add_v128u8_v128u8")]
        public static extern Vector128<byte> Add(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_x86_Sse2_Add_v128i16_v128i16")]
        public static extern Vector128<short> Add(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Sse2_Add_v128u16_v128u16")]
        public static extern Vector128<ushort> Add(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_x86_Sse2_Add_v128i32_v128i32")]
        public static extern Vector128<int> Add(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_x86_Sse2_Add_v128u32_v128u32")]
        public static extern Vector128<uint> Add(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_x86_Sse2_Add_v128i64_v128i64")]
        public static extern Vector128<long> Add(Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_x86_Sse2_Add_v128u64_v128u64")]
        public static extern Vector128<ulong> Add(Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_x86_Sse2_Subtract_v128i8_v128i8")]
        public static extern Vector128<sbyte> Subtract(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_x86_Sse2_Subtract_v128u8_v128u8")]
        public static extern Vector128<byte> Subtract(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_x86_Sse2_Subtract_v128i16_v128i16")]
        public static extern Vector128<short> Subtract(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Sse2_Subtract_v128u16_v128u16")]
        public static extern Vector128<ushort> Subtract(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_x86_Sse2_Subtract_v128i32_v128i32")]
        public static extern Vector128<int> Subtract(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_x86_Sse2_Subtract_v128u32_v128u32")]
        public static extern Vector128<uint> Subtract(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_x86_Sse2_Subtract_v128i64_v128i64")]
        public static extern Vector128<long> Subtract(Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_x86_Sse2_Subtract_v128u64_v128u64")]
        public static extern Vector128<ulong> Subtract(Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_x86_Sse2_AddSaturate_v128i8_v128i8")]
        public static extern Vector128<sbyte> AddSaturate(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_x86_Sse2_AddSaturate_v128u8_v128u8")]
        public static extern Vector128<byte> AddSaturate(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_x86_Sse2_AddSaturate_v128i16_v128i16")]
        public static extern Vector128<short> AddSaturate(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Sse2_AddSaturate_v128u16_v128u16")]
        public static extern Vector128<ushort> AddSaturate(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_x86_Sse2_SubtractSaturate_v128i8_v128i8")]
        public static extern Vector128<sbyte> SubtractSaturate(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_x86_Sse2_SubtractSaturate_v128u8_v128u8")]
        public static extern Vector128<byte> SubtractSaturate(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_x86_Sse2_SubtractSaturate_v128i16_v128i16")]
        public static extern Vector128<short> SubtractSaturate(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Sse2_SubtractSaturate_v128u16_v128u16")]
        public static extern Vector128<ushort> SubtractSaturate(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_x86_Sse2_And_v128i8_v128i8")]
        public static extern Vector128<sbyte> And(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_x86_Sse2_And_v128u8_v128u8")]
        public static extern Vector128<byte> And(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_x86_Sse2_And_v128i16_v128i16")]
        public static extern Vector128<short> And(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Sse2_And_v128u16_v128u16")]
        public static extern Vector128<ushort> And(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_x86_Sse2_And_v128i32_v128i32")]
        public static extern Vector128<int> And(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_x86_Sse2_And_v128u32_v128u32")]
        public static extern Vector128<uint> And(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_x86_Sse2_And_v128i64_v128i64")]
        public static extern Vector128<long> And(Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_x86_Sse2_And_v128u64_v128u64")]
        public static extern Vector128<ulong> And(Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_x86_Sse2_Or_v128i8_v128i8")]
        public static extern Vector128<sbyte> Or(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_x86_Sse2_Or_v128u8_v128u8")]
        public static extern Vector128<byte> Or(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_x86_Sse2_Or_v128i16_v128i16")]
        public static extern Vector128<short> Or(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Sse2_Or_v128u16_v128u16")]
        public static extern Vector128<ushort> Or(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_x86_Sse2_Or_v128i32_v128i32")]
        public static extern Vector128<int> Or(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_x86_Sse2_Or_v128u32_v128u32")]
        public static extern Vector128<uint> Or(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_x86_Sse2_Or_v128i64_v128i64")]
        public static extern Vector128<long> Or(Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_x86_Sse2_Or_v128u64_v128u64")]
        public static extern Vector128<ulong> Or(Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_x86_Sse2_Xor_v128i8_v128i8")]
        public static extern Vector128<sbyte> Xor(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_x86_Sse2_Xor_v128u8_v128u8")]
        public static extern Vector128<byte> Xor(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_x86_Sse2_Xor_v128i16_v128i16")]
        public static extern Vector128<short> Xor(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Sse2_Xor_v128u16_v128u16")]
        public static extern Vector128<ushort> Xor(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_x86_Sse2_Xor_v128i32_v128i32")]
        public static extern Vector128<int> Xor(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_x86_Sse2_Xor_v128u32_v128u32")]
        public static extern Vector128<uint> Xor(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_x86_Sse2_Xor_v128i64_v128i64")]
        public static extern Vector128<long> Xor(Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_x86_Sse2_Xor_v128u64_v128u64")]
        public static extern Vector128<ulong> Xor(Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_x86_Sse2_AndNot_v128i8_v128i8")]
        public static extern Vector128<sbyte> AndNot(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_x86_Sse2_AndNot_v128u8_v128u8")]
        public static extern Vector128<byte> AndNot(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_x86_Sse2_AndNot_v128i16_v128i16")]
        public static extern Vector128<short> AndNot(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Sse2_AndNot_v128u16_v128u16")]
        public static extern Vector128<ushort> AndNot(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_x86_Sse2_AndNot_v128i32_v128i32")]
        public static extern Vector128<int> AndNot(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_x86_Sse2_AndNot_v128u32_v128u32")]
        public static extern Vector128<uint> AndNot(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_x86_Sse2_AndNot_v128i64_v128i64")]
        public static extern Vector128<long> AndNot(Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_x86_Sse2_AndNot_v128u64_v128u64")]
        public static extern Vector128<ulong> AndNot(Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_x86_Sse2_Average_v128u8_v128u8")]
        public static extern Vector128<byte> Average(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_x86_Sse2_Average_v128u16_v128u16")]
        public static extern Vector128<ushort> Average(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareEqual_v128i8_v128i8")]
        public static extern Vector128<sbyte> CompareEqual(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareEqual_v128u8_v128u8")]
        public static extern Vector128<byte> CompareEqual(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareEqual_v128i16_v128i16")]
        public static extern Vector128<short> CompareEqual(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareEqual_v128u16_v128u16")]
        public static extern Vector128<ushort> CompareEqual(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareEqual_v128i32_v128i32")]
        public static extern Vector128<int> CompareEqual(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareEqual_v128u32_v128u32")]
        public static extern Vector128<uint> CompareEqual(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareGreaterThan_v128i8_v128i8")]
        public static extern Vector128<sbyte> CompareGreaterThan(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareGreaterThan_v128i16_v128i16")]
        public static extern Vector128<short> CompareGreaterThan(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareGreaterThan_v128i32_v128i32")]
        public static extern Vector128<int> CompareGreaterThan(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareLessThan_v128i8_v128i8")]
        public static extern Vector128<sbyte> CompareLessThan(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareLessThan_v128i16_v128i16")]
        public static extern Vector128<short> CompareLessThan(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Sse2_CompareLessThan_v128i32_v128i32")]
        public static extern Vector128<int> CompareLessThan(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_x86_Sse2_ConvertToInt32_v128f64")]
        public static extern int ConvertToInt32(Vector128<double> value);

        [CS2X.Native("cs2x_x86_Sse2_ConvertToInt32_v128i32")]
        public static extern int ConvertToInt32(Vector128<int> value);

        [CS2X.Native("cs2x_x86_Sse2_ConvertToUInt32_v128u32")]
        public static extern uint ConvertToUInt32(Vector128<uint> value);

        [CS2X.Native("cs2x_x86_Sse2_ConvertToInt32WithTruncation_v128f64")]
        public static extern int ConvertToInt32WithTruncation(Vector128<double> value);

        [CS2X.Native("cs2x_x86_Sse2_ConvertToVector128Int32_v128f32")]
        public static extern Vector128<int> ConvertToVector128Int32(Vector128<float> value);

        [CS2X.Native("cs2x_x86_Sse2_ConvertToVector128Int32_v128f64")]
        public static extern Vector128<int> ConvertToVector128Int32(Vector128<double> value);

        [CS2X.Native("cs2x_x86_Sse2_ConvertToVector128Int32WithTruncation_v128f32")]
        public static extern Vector128<int> ConvertToVector128Int32WithTruncation(Vector128<float> value);

        [CS2X.Native("cs2x_x86_Sse2_ConvertToVector128Int32WithTruncation_v128f64")]
        public static extern Vector128<int> ConvertToVector128Int32WithTruncation(Vector128<double> value);

        [CS2X.Native("cs2x_x86_Sse2_ConvertToVector128Single_v128i32")]
        public static extern Vector128<float> ConvertToVector128Single(Vector128<int> value);

        [CS2X.Native("cs2x_x86_Sse2_ConvertToVector128Single_v128f64")]
        public static extern Vector128<float> ConvertToVector128Single(Vector128<double> value);

        [CS2X.Native("cs2x_x86_Sse2_ConvertToVector128Double_v128i32")]
        public static extern Vector128<double> ConvertToVector128Double(Vector128<int> value);

        [CS2X.Native("cs2x_x86_Sse2_ConvertToVector128Double_v128f32")]
        public static extern Vector128<double> ConvertToVector128Double(Vector128<float> value);

        [CS2X.Native("cs2x_x86_Sse2_ConvertScalarToVector128Double_v128f64_i32")]
        public static extern Vector128<double> ConvertScalarToVector128Double(Vector128<double> upper, int value);

        [CS2X.Native("cs2x_x86_Sse2_ConvertScalarToVector128Double_v128f64_v128f32")]
        public static extern Vector128<double> ConvertScalarToVector128Double(Vector128<double> upper, Vector128<float> value);

        [CS2X.Native("cs2x_x86_Sse2_ConvertScalarToVector128Single_v128f32_v128f64")]
        public static extern Vector128<float> ConvertScalarToVector128Single(Vector128<float> upper, Vector128<double> value);

        [CS2X.Native("cs2x_x86_Sse2_ConvertScalarToVector128Int32_i32")]
        public static extern Vector128<int> ConvertScalarToVector128Int32(int value);

        [CS2X.Native("cs2x_x86_Sse2_ConvertScalarToVector128UInt32_u32")]
        public static extern Vector128<uint> ConvertScalarToVector128UInt32(uint value);

        [CS2X.Native("cs2x_x86_Sse2_Extract_v128u16_u8")]
        public static extern ushort Extract(Vector128<ushort> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Sse2_Insert_v128i16_i16_u8")]
        public static extern Vector128<short> Insert(Vector128<short> value, short data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Sse2_Insert_v128u16_u16_u8")]
        public static extern Vector128<ushort> Insert(Vector128<ushort> value, ushort data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Sse2_LoadFence")]
        public static extern void LoadFence();

        [CS2X.Native("cs2x_x86_Sse2_MemoryFence")]
        public static extern void MemoryFence();

        [CS2X.Native("cs2x_x86_Sse2_Max_v128u8_v128u8")]
        public static extern Vector128<byte> Max(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_x86_Sse2_Max_v128i16_v128i16")]
        public static extern Vector128<short> Max(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Sse2_Min_v128u8_v128u8")]
        public static extern Vector128<byte> Min(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_x86_Sse2_Min_v128i16_v128i16")]
        public static extern Vector128<short> Min(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Sse2_MoveMask_v128i8")]
        public static extern int MoveMask(Vector128<sbyte> value);

        [CS2X.Native("cs2x_x86_Sse2_MoveMask_v128u8")]
        public static extern int MoveMask(Vector128<byte> value);

        [CS2X.Native("cs2x_x86_Sse2_MoveMask_v128f64")]
        public static extern int MoveMask(Vector128<double> value);

        [CS2X.Native("cs2x_x86_Sse2_MoveScalar_v128f64_v128f64")]
        public static extern Vector128<double> MoveScalar(Vector128<double> upper, Vector128<double> value);

        [CS2X.Native("cs2x_x86_Sse2_MoveScalar_v128i64")]
        public static extern Vector128<long> MoveScalar(Vector128<long> value);

        [CS2X.Native("cs2x_x86_Sse2_MoveScalar_v128u64")]
        public static extern Vector128<ulong> MoveScalar(Vector128<ulong> value);

        [CS2X.Native("cs2x_x86_Sse2_Multiply_v128u32_v128u32")]
        public static extern Vector128<ulong> Multiply(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_x86_Sse2_MultiplyHigh_v128i16_v128i16")]
        public static extern Vector128<short> MultiplyHigh(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Sse2_MultiplyHigh_v128u16_v128u16")]
        public static extern Vector128<ushort> MultiplyHigh(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_x86_Sse2_MultiplyLow_v128i16_v128i16")]
        public static extern Vector128<short> MultiplyLow(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Sse2_MultiplyLow_v128u16_v128u16")]
        public static extern Vector128<ushort> MultiplyLow(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_x86_Sse2_MultiplyAddAdjacent_v128i16_v128i16")]
        public static extern Vector128<int> MultiplyAddAdjacent(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Sse2_PackSignedSaturate_v128i16_v128i16")]
        public static extern Vector128<sbyte> PackSignedSaturate(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Sse2_PackSignedSaturate_v128i32_v128i32")]
        public static extern Vector128<short> PackSignedSaturate(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_x86_Sse2_PackUnsignedSaturate_v128i16_v128i16")]
        public static extern Vector128<byte> PackUnsignedSaturate(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Sse2_ShiftLeftLogical_v128i16_u8")]
        public static extern Vector128<short> ShiftLeftLogical(Vector128<short> value, byte count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftLeftLogical_v128i16_v128i16")]
        public static extern Vector128<short> ShiftLeftLogical(Vector128<short> value, Vector128<short> count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftLeftLogical_v128u16_u8")]
        public static extern Vector128<ushort> ShiftLeftLogical(Vector128<ushort> value, byte count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftLeftLogical_v128u16_v128u16")]
        public static extern Vector128<ushort> ShiftLeftLogical(Vector128<ushort> value, Vector128<ushort> count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftLeftLogical_v128i32_u8")]
        public static extern Vector128<int> ShiftLeftLogical(Vector128<int> value, byte count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftLeftLogical_v128i32_v128i32")]
        public static extern Vector128<int> ShiftLeftLogical(Vector128<int> value, Vector128<int> count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftLeftLogical_v128u32_u8")]
        public static extern Vector128<uint> ShiftLeftLogical(Vector128<uint> value, byte count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftLeftLogical_v128u32_v128u32")]
        public static extern Vector128<uint> ShiftLeftLogical(Vector128<uint> value, Vector128<uint> count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftLeftLogical_v128i64_u8")]
        public static extern Vector128<long> ShiftLeftLogical(Vector128<long> value, byte count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftLeftLogical_v128i64_v128i64")]
        public static extern Vector128<long> ShiftLeftLogical(Vector128<long> value, Vector128<long> count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftLeftLogical_v128u64_u8")]
        public static extern Vector128<ulong> ShiftLeftLogical(Vector128<ulong> value, byte count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftLeftLogical_v128u64_v128u64")]
        public static extern Vector128<ulong> ShiftLeftLogical(Vector128<ulong> value, Vector128<ulong> count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftRightLogical_v128i16_u8")]
        public static extern Vector128<short> ShiftRightLogical(Vector128<short> value, byte count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftRightLogical_v128i16_v128i16")]
        public static extern Vector128<short> ShiftRightLogical(Vector128<short> value, Vector128<short> count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftRightLogical_v128u16_u8")]
        public static extern Vector128<ushort> ShiftRightLogical(Vector128<ushort> value, byte count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftRightLogical_v128u16_v128u16")]
        public static extern Vector128<ushort> ShiftRightLogical(Vector128<ushort> value, Vector128<ushort> count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftRightLogical_v128i32_u8")]
        public static extern Vector128<int> ShiftRightLogical(Vector128<int> value, byte count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftRightLogical_v128i32_v128i32")]
        public static extern Vector128<int> ShiftRightLogical(Vector128<int> value, Vector128<int> count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftRightLogical_v128u32_u8")]
        public static extern Vector128<uint> ShiftRightLogical(Vector128<uint> value, byte count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftRightLogical_v128u32_v128u32")]
        public static extern Vector128<uint> ShiftRightLogical(Vector128<uint> value, Vector128<uint> count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftRightLogical_v128i64_u8")]
        public static extern Vector128<long> ShiftRightLogical(Vector128<long> value, byte count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftRightLogical_v128i64_v128i64")]
        public static extern Vector128<long> ShiftRightLogical(Vector128<long> value, Vector128<long> count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftRightLogical_v128u64_u8")]
        public static extern Vector128<ulong> ShiftRightLogical(Vector128<ulong> value, byte count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftRightLogical_v128u64_v128u64")]
        public static extern Vector128<ulong> ShiftRightLogical(Vector128<ulong> value, Vector128<ulong> count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftRightArithmetic_v128i16_u8")]
        public static extern Vector128<short> ShiftRightArithmetic(Vector128<short> value, byte count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftRightArithmetic_v128i16_v128i16")]
        public static extern Vector128<short> ShiftRightArithmetic(Vector128<short> value, Vector128<short> count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftRightArithmetic_v128i32_u8")]
        public static extern Vector128<int> ShiftRightArithmetic(Vector128<int> value, byte count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftRightArithmetic_v128i32_v128i32")]
        public static extern Vector128<int> ShiftRightArithmetic(Vector128<int> value, Vector128<int> count);

        [CS2X.Native("cs2x_x86_Sse2_ShiftLeftLogical128BitLane_v128i8_u8")]
        public static extern Vector128<sbyte> ShiftLeftLogical128BitLane(Vector128<sbyte> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Sse2_ShiftLeftLogical128BitLane_v128u8_u8")]
        public static extern Vector128<byte> ShiftLeftLogical128BitLane(Vector128<byte> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Sse2_ShiftLeftLogical128BitLane_v128i16_u8")]
        public static extern Vector128<short> ShiftLeftLogical128BitLane(Vector128<short> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Sse2_ShiftLeftLogical128BitLane_v128u16_u8")]
        public static extern Vector128<ushort> ShiftLeftLogical128BitLane(Vector128<ushort> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Sse2_ShiftLeftLogical128BitLane_v128i32_u8")]
        public static extern Vector128<int> ShiftLeftLogical128BitLane(Vector128<int> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Sse2_ShiftLeftLogical128BitLane_v128u32_u8")]
        public static extern Vector128<uint> ShiftLeftLogical128BitLane(Vector128<uint> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Sse2_ShiftLeftLogical128BitLane_v128i64_u8")]
        public static extern Vector128<long> ShiftLeftLogical128BitLane(Vector128<long> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Sse2_ShiftLeftLogical128BitLane_v128u64_u8")]
        public static extern Vector128<ulong> ShiftLeftLogical128BitLane(Vector128<ulong> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Sse2_ShiftRightLogical128BitLane_v128i8_u8")]
        public static extern Vector128<sbyte> ShiftRightLogical128BitLane(Vector128<sbyte> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Sse2_ShiftRightLogical128BitLane_v128u8_u8")]
        public static extern Vector128<byte> ShiftRightLogical128BitLane(Vector128<byte> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Sse2_ShiftRightLogical128BitLane_v128i16_u8")]
        public static extern Vector128<short> ShiftRightLogical128BitLane(Vector128<short> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Sse2_ShiftRightLogical128BitLane_v128u16_u8")]
        public static extern Vector128<ushort> ShiftRightLogical128BitLane(Vector128<ushort> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Sse2_ShiftRightLogical128BitLane_v128i32_u8")]
        public static extern Vector128<int> ShiftRightLogical128BitLane(Vector128<int> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Sse2_ShiftRightLogical128BitLane_v128u32_u8")]
        public static extern Vector128<uint> ShiftRightLogical128BitLane(Vector128<uint> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Sse2_ShiftRightLogical128BitLane_v128i64_u8")]
        public static extern Vector128<long> ShiftRightLogical128BitLane(Vector128<long> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Sse2_ShiftRightLogical128BitLane_v128u64_u8")]
        public static extern Vector128<ulong> ShiftRightLogical128BitLane(Vector128<ulong> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Sse2_Shuffle_v128i32_u8")]
        public static extern Vector128<int> Shuffle(Vector128<int> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Sse2_Shuffle_v128u32_u8")]
        public static extern Vector128<uint> Shuffle(Vector128<uint> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Sse2_Shuffle_v128f64_v128f64_u8")]
        public static extern Vector128<double> Shuffle(Vector128<double> left, Vector128<double> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Sse2_ShuffleHigh_v128i16_u8")]
        public static extern Vector128<short> ShuffleHigh(Vector128<short> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Sse2_ShuffleHigh_v128u16_u8")]
        public static extern Vector128<ushort> ShuffleHigh(Vector128<ushort> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Sse2_ShuffleLow_v128i16_u8")]
        public static extern Vector128<short> ShuffleLow(Vector128<short> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Sse2_ShuffleLow_v128u16_u8")]
        public static extern Vector128<ushort> ShuffleLow(Vector128<ushort> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Sse2_SumAbsoluteDifferences_v128u8_v128u8")]
        public static extern Vector128<ushort> SumAbsoluteDifferences(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_x86_Sse2_UnpackHigh_v128i8_v128i8")]
        public static extern Vector128<sbyte> UnpackHigh(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_x86_Sse2_UnpackHigh_v128u8_v128u8")]
        public static extern Vector128<byte> UnpackHigh(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_x86_Sse2_UnpackHigh_v128i16_v128i16")]
        public static extern Vector128<short> UnpackHigh(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Sse2_UnpackHigh_v128u16_v128u16")]
        public static extern Vector128<ushort> UnpackHigh(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_x86_Sse2_UnpackHigh_v128i32_v128i32")]
        public static extern Vector128<int> UnpackHigh(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_x86_Sse2_UnpackHigh_v128u32_v128u32")]
        public static extern Vector128<uint> UnpackHigh(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_x86_Sse2_UnpackHigh_v128i64_v128i64")]
        public static extern Vector128<long> UnpackHigh(Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_x86_Sse2_UnpackHigh_v128u64_v128u64")]
        public static extern Vector128<ulong> UnpackHigh(Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_x86_Sse2_UnpackHigh_v128f64_v128f64")]
        public static extern Vector128<double> UnpackHigh(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse2_UnpackLow_v128i8_v128i8")]
        public static extern Vector128<sbyte> UnpackLow(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_x86_Sse2_UnpackLow_v128u8_v128u8")]
        public static extern Vector128<byte> UnpackLow(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_x86_Sse2_UnpackLow_v128i16_v128i16")]
        public static extern Vector128<short> UnpackLow(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Sse2_UnpackLow_v128u16_v128u16")]
        public static extern Vector128<ushort> UnpackLow(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_x86_Sse2_UnpackLow_v128i32_v128i32")]
        public static extern Vector128<int> UnpackLow(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_x86_Sse2_UnpackLow_v128u32_v128u32")]
        public static extern Vector128<uint> UnpackLow(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_x86_Sse2_UnpackLow_v128i64_v128i64")]
        public static extern Vector128<long> UnpackLow(Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_x86_Sse2_UnpackLow_v128u64_v128u64")]
        public static extern Vector128<ulong> UnpackLow(Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_x86_Sse2_UnpackLow_v128f64_v128f64")]
        public static extern Vector128<double> UnpackLow(Vector128<double> left, Vector128<double> right);

        public static Vector128<double> SqrtScalar(Vector128<double> value)
        {
            return SqrtScalar(value, value);
        }

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-level x86-64-v1" and up.</summary>
        [CS2X.NativeFeature("intrinsics-x86-sse2")]
        public new abstract class X64 : Sse.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Sse2_X64_IsSupported")] get; }

            [CS2X.Native("cs2x_x86_Sse2_X64_ConvertToInt64_v128f64")]
            public static extern long ConvertToInt64(Vector128<double> value);

            [CS2X.Native("cs2x_x86_Sse2_X64_ConvertToInt64_v128i64")]
            public static extern long ConvertToInt64(Vector128<long> value);

            [CS2X.Native("cs2x_x86_Sse2_X64_ConvertToUInt64_v128u64")]
            public static extern ulong ConvertToUInt64(Vector128<ulong> value);

            [CS2X.Native("cs2x_x86_Sse2_X64_ConvertToInt64WithTruncation_v128f64")]
            public static extern long ConvertToInt64WithTruncation(Vector128<double> value);

            [CS2X.Native("cs2x_x86_Sse2_X64_ConvertScalarToVector128Double_v128f64_i64")]
            public static extern Vector128<double> ConvertScalarToVector128Double(Vector128<double> upper, long value);

            [CS2X.Native("cs2x_x86_Sse2_X64_ConvertScalarToVector128Int64_i64")]
            public static extern Vector128<long> ConvertScalarToVector128Int64(long value);

            [CS2X.Native("cs2x_x86_Sse2_X64_ConvertScalarToVector128UInt64_u64")]
            public static extern Vector128<ulong> ConvertScalarToVector128UInt64(ulong value);
        }
    }
}
